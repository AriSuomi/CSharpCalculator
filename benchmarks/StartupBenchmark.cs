// Measures how long the calculator takes to start, from outside the process, so
// the WinForms and Avalonia builds are timed the same way and need no changes.
//
//   dotnet run benchmarks/StartupBenchmark.cs -- [options] <name>=<exe> <name>=<exe> ...
//
//   --runs N          measured starts per app (default 15)
//   --warmup N        unmeasured starts per app before that (default 2)
//   --first-launch    give every start an empty extraction folder, like the first
//                     start of a single-file app after installing or updating it
//   --csv FILE        write every measured start to FILE
//   --frames DIR      save each distinct frame of the last start per app as .bmp
//
// On Windows the project builds the WinForms app. To get the Avalonia app instead,
// publish with UseWindowsForms off, and keep its build files apart:
//
//   dotnet publish Calculator -c Release -r win-x64 --artifacts-path DIR1 -o OUT1
//   dotnet publish Calculator -c Release -r win-x64 --artifacts-path DIR2 -o OUT2 -p:UseWindowsForms=false
//
// Two times are measured from just before the process is created:
//   shown     the main window becomes visible (it may still be blank)
//   painted   the window's contents match, and keep matching, their final look
//
// Windows only. Leave the PC alone while it runs: windows keep opening, and other
// work skews the times. The apps are killed, not closed, so settings aren't saved.

using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

const string TitlePrefix = "C# Calculator";
// Lets the caret blink and the WinForms text box underline fade in (just over 1% of
// the pixels) without counting as a repaint.
const double SameFrameTolerance = 0.02;
const int SettleMs = 500;
const int TimeoutMs = 30_000;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int runs = 15, warmup = 2;
bool firstLaunch = false;
string? csvPath = null, framesDir = null;
var apps = new List<(string Name, string Exe)>();

for (int i = 0; i < args.Length; i++)
{
	switch (args[i])
	{
		case "--runs": runs = int.Parse(args[++i]); break;
		case "--warmup": warmup = int.Parse(args[++i]); break;
		case "--first-launch": firstLaunch = true; break;
		case "--csv": csvPath = args[++i]; break;
		case "--frames": framesDir = args[++i]; break;
		default:
			string[] parts = args[i].Split('=', 2);
			if (parts.Length != 2 || !File.Exists(parts[1]))
			{
				Console.Error.WriteLine($"Not an option or an existing <name>=<exe>: {args[i]}");
				return 1;
			}
			apps.Add((parts[0], Path.GetFullPath(parts[1])));
			break;
	}
}

if (apps.Count == 0 || runs < 1)
{
	Console.Error.WriteLine("Usage: dotnet run StartupBenchmark.cs -- [options] <name>=<exe> ...");
	return 1;
}

// Real pixels instead of scaled ones, and 1 ms sleeps instead of ~15 ms.
Native.SetProcessDpiAwarenessContext(-4);
Native.timeBeginPeriod(1);

var random = new Random(1);
var samples = apps.ToDictionary(app => app.Name, _ => new List<Sample>());

for (int run = -warmup; run < runs; run++)
{
	// A new random order each round, so slow drifts affect every app equally.
	foreach (var app in apps.OrderBy(_ => random.Next()).ToList())
	{
		Sample sample = Measure(app.Exe, run == runs - 1 && framesDir != null ? Path.Combine(framesDir, app.Name) : null);
		if (run >= 0)
		{
			samples[app.Name].Add(sample);
		}
		Console.Error.WriteLine($"{(run < 0 ? "warmup" : $"{run + 1}/{runs}"),-8}{app.Name,-14} shown {sample.Shown,7:F1}  painted {sample.Painted,7:F1} ms");
		Thread.Sleep(200);
	}
}

if (csvPath != null)
{
	File.WriteAllLines(csvPath, new[] { "app,run,shown_ms,painted_ms,capture_ms" }.Concat(
		samples.SelectMany(app => app.Value.Select((s, i) => $"{app.Key},{i + 1},{s.Shown:F2},{s.Painted:F2},{s.CaptureMs:F2}"))));
}

Console.WriteLine();
Console.WriteLine($"{runs} starts per app, times in milliseconds{(firstLaunch ? ", first launch" : "")}");
Console.WriteLine($"{"",-16}{"median",8}{"mean",8}{"min",8}{"p90",8}{"max",8}");
foreach (var (metric, pick) in new (string, Func<Sample, double>)[] { ("shown", s => s.Shown), ("painted", s => s.Painted) })
{
	Console.WriteLine(metric);
	foreach (var app in apps)
	{
		double[] v = samples[app.Name].Select(pick).Order().ToArray();
		Console.WriteLine($"  {app.Name,-14}{Quantile(v, .5),8:F0}{v.Average(),8:F0}{v[0],8:F0}{Quantile(v, .9),8:F0}{v[^1],8:F0}");
	}

	double[] baseline = samples[apps[0].Name].Select(pick).ToArray();
	foreach (var app in apps.Skip(1))
	{
		double[] other = samples[app.Name].Select(pick).ToArray();
		var (low, high) = MedianDifferenceInterval(baseline, other);
		double difference = Median(other) - Median(baseline);
		Console.WriteLine($"  {app.Name} - {apps[0].Name}: {difference:+0;-0} ms (95% CI {low:+0;-0} to {high:+0;-0}), {Median(other) / Median(baseline):F2}x");
	}
}

return 0;

Sample Measure(string exe, string? saveFramesTo)
{
	string? extractDir = null;
	var startInfo = new ProcessStartInfo(exe) { UseShellExecute = false };
	if (firstLaunch)
	{
		extractDir = Directory.CreateTempSubdirectory("startup-benchmark-").FullName;
		startInfo.Environment["DOTNET_BUNDLE_EXTRACT_BASE_DIR"] = extractDir;
	}

	long start = Stopwatch.GetTimestamp();
	using Process process = Process.Start(startInfo)!;
	try
	{
		nint window;
		while ((window = FindMainWindow(process.Id)) == 0)
		{
			if (process.HasExited || Ms(start) > TimeoutMs)
			{
				throw new InvalidOperationException($"{exe} showed no window titled \"{TitlePrefix}...\".");
			}
			Thread.Sleep(1);
		}
		double shown = Ms(start);

		// Keep each frame that differs from the one before, until nothing noticeable
		// has changed for a while. The last frame is the final look.
		var frames = new List<(double Time, Frame Frame)>();
		double lastChange = shown, captureMs = 0;
		int captures = 0;
		while (Ms(start) - lastChange < SettleMs)
		{
			long captureStart = Stopwatch.GetTimestamp();
			Frame? frame = Capture(window);
			captureMs += Ms(captureStart);
			captures++;
			double time = Ms(start);
			if (time > TimeoutMs)
			{
				throw new InvalidOperationException($"{exe} never stopped repainting.");
			}
			if (frame != null && (frames.Count == 0 || Difference(frames[^1].Frame, frame) > 0))
			{
				if (frames.Count == 0 || Difference(frames[^1].Frame, frame) > SameFrameTolerance)
				{
					lastChange = time;
				}
				frames.Add((time, frame));
			}
			Thread.Sleep(1);
		}

		if (frames.Count == 0)
		{
			throw new InvalidOperationException($"Could not capture the window of {exe}.");
		}

		Frame final = frames[^1].Frame;
		int first = frames.Count - 1;
		while (first > 0 && Difference(frames[first - 1].Frame, final) <= SameFrameTolerance)
		{
			first--;
		}

		// A blank window has to be clearly different from the final look.
		if (final.ContentShare < 2 * SameFrameTolerance)
		{
			throw new InvalidOperationException($"The window of {exe} was blank or nearly blank after settling ({final.ContentShare:P1} content).");
		}

		if (saveFramesTo != null)
		{
			Directory.CreateDirectory(saveFramesTo);
			for (int i = 0; i < frames.Count; i++)
			{
				string mark = i == first ? "-painted" : "";
				frames[i].Frame.SaveBmp(Path.Combine(saveFramesTo, $"{i:D3}-{frames[i].Time:F0}ms{mark}.bmp"));
			}
		}

		return new Sample(shown, frames[first].Time, captureMs / captures);
	}
	finally
	{
		if (!process.HasExited)
		{
			process.Kill();
		}
		process.WaitForExit();
		if (extractDir != null)
		{
			DeleteWithRetry(extractDir);
		}
	}
}

static double Ms(long since) => Stopwatch.GetElapsedTime(since).TotalMilliseconds;

static nint FindMainWindow(int processId)
{
	nint found = 0;
	var title = new StringBuilder(128);
	Native.EnumWindows((window, _) =>
	{
		Native.GetWindowThreadProcessId(window, out int owner);
		if (owner != processId || !Native.IsWindowVisible(window))
		{
			return true;
		}
		Native.GetWindowText(window, title, title.Capacity);
		if (!title.ToString().StartsWith(TitlePrefix, StringComparison.Ordinal))
		{
			return true;
		}
		found = window;
		return false;
	}, 0);
	return found;
}

// PrintWindow reads what the window has rendered, even if another window covers
// it, and without the opening animation. Null if there is nothing to read yet.
static Frame? Capture(nint window)
{
	const uint ClientOnly = 1, RenderFullContent = 2;
	if (!Native.GetClientRect(window, out Native.Rect rect) || rect.Right <= 0 || rect.Bottom <= 0)
	{
		return null;
	}

	var header = new Native.BitmapInfoHeader
	{
		Size = Marshal.SizeOf<Native.BitmapInfoHeader>(),
		Width = rect.Right,
		Height = -rect.Bottom, // top-down
		Planes = 1,
		BitCount = 32,
	};
	nint dc = Native.CreateCompatibleDC(0);
	nint bitmap = Native.CreateDIBSection(dc, ref header, 0, out nint bits, 0, 0);
	nint previous = Native.SelectObject(dc, bitmap);
	try
	{
		if (!Native.PrintWindow(window, dc, ClientOnly | RenderFullContent))
		{
			return null;
		}
		Native.GdiFlush();
		var pixels = new int[rect.Right * rect.Bottom];
		Marshal.Copy(bits, pixels, 0, pixels.Length);
		return new Frame(rect.Right, rect.Bottom, pixels);
	}
	finally
	{
		Native.SelectObject(dc, previous);
		Native.DeleteObject(bitmap);
		Native.DeleteDC(dc);
	}
}

// The share of pixels that differ, ignoring alpha.
static double Difference(Frame a, Frame b)
{
	if (a.Width != b.Width || a.Height != b.Height)
	{
		return 1;
	}
	int different = 0;
	for (int i = 0; i < a.Pixels.Length; i++)
	{
		if (((a.Pixels[i] ^ b.Pixels[i]) & 0xFFFFFF) != 0)
		{
			different++;
		}
	}
	return (double)different / a.Pixels.Length;
}

static double Quantile(double[] sorted, double q)
{
	double position = q * (sorted.Length - 1);
	int below = (int)position;
	int above = Math.Min(below + 1, sorted.Length - 1);
	return sorted[below] + (sorted[above] - sorted[below]) * (position - below);
}

static double Median(double[] values) => Quantile(values.Order().ToArray(), .5);

// Bootstrap: resample both apps many times and see how much the difference moves.
static (double Low, double High) MedianDifferenceInterval(double[] a, double[] b)
{
	var random = new Random(1);
	double[] Resample(double[] from) => from.Select(_ => from[random.Next(from.Length)]).ToArray();
	double[] differences = Enumerable.Range(0, 5000).Select(_ => Median(Resample(b)) - Median(Resample(a))).Order().ToArray();
	return (Quantile(differences, .025), Quantile(differences, .975));
}

// Windows can hold on to a killed process's DLLs for a moment.
static void DeleteWithRetry(string directory)
{
	for (int attempt = 0; ; attempt++)
	{
		try
		{
			Directory.Delete(directory, recursive: true);
			return;
		}
		catch (Exception e) when (attempt < 20 && e is IOException or UnauthorizedAccessException)
		{
			Thread.Sleep(100);
		}
	}
}

record Sample(double Shown, double Painted, double CaptureMs);

record Frame(int Width, int Height, int[] Pixels)
{
	/// <summary>The share of pixels that aren't the most common color.</summary>
	public double ContentShare => 1 - (double)Pixels.CountBy(p => p & 0xFFFFFF).Max(color => color.Value) / Pixels.Length;

	public void SaveBmp(string path)
	{
		using var writer = new BinaryWriter(File.Create(path));
		writer.Write((byte)'B');
		writer.Write((byte)'M');
		writer.Write(54 + Pixels.Length * 4);
		writer.Write(0);
		writer.Write(54);
		writer.Write(40);
		writer.Write(Width);
		writer.Write(-Height);
		writer.Write((short)1);
		writer.Write((short)32);
		writer.Write(new byte[24]);
		writer.Write(MemoryMarshal.AsBytes<int>(Pixels));
	}
}

static class Native
{
	public delegate bool EnumWindowsCallback(nint window, nint parameter);

	[StructLayout(LayoutKind.Sequential)]
	public struct Rect
	{
		public int Left, Top, Right, Bottom;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct BitmapInfoHeader
	{
		public int Size, Width, Height;
		public short Planes, BitCount;
		public int Compression, SizeImage, XPelsPerMeter, YPelsPerMeter, ClrUsed, ClrImportant;
	}

	[DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(nint value);
	[DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsCallback callback, nint parameter);
	[DllImport("user32.dll")] public static extern int GetWindowThreadProcessId(nint window, out int processId);
	[DllImport("user32.dll")] public static extern bool IsWindowVisible(nint window);
	[DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(nint window, StringBuilder text, int capacity);
	[DllImport("user32.dll")] public static extern bool GetClientRect(nint window, out Rect rect);
	[DllImport("user32.dll")] public static extern bool PrintWindow(nint window, nint dc, uint flags);
	[DllImport("gdi32.dll")] public static extern nint CreateCompatibleDC(nint dc);
	[DllImport("gdi32.dll")] public static extern nint CreateDIBSection(nint dc, ref BitmapInfoHeader info, uint usage, out nint bits, nint section, uint offset);
	[DllImport("gdi32.dll")] public static extern nint SelectObject(nint dc, nint item);
	[DllImport("gdi32.dll")] public static extern bool DeleteObject(nint item);
	[DllImport("gdi32.dll")] public static extern bool DeleteDC(nint dc);
	[DllImport("gdi32.dll")] public static extern bool GdiFlush();
	[DllImport("winmm.dll")] public static extern uint timeBeginPeriod(uint milliseconds);
}
