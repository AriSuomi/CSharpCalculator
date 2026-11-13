using System;
using System.IO;
using System.Text.Json;

namespace Calculator
{
	/// <summary>
	/// User settings, stored as JSON in the user's local application data
	/// folder:
	///   Windows: %LOCALAPPDATA%\CSharpCalculator\settings.json
	///   macOS:   ~/Library/Application Support/CSharpCalculator/settings.json
	///   Linux:   ~/.local/share/CSharpCalculator/settings.json
	/// </summary>
	public class AppSettings
	{
		/// <summary>Accept decimal commas ("1,5") in expressions.</summary>
		public bool UseComma { get; set; }

		/// <summary>Keep the window above other windows.</summary>
		public bool AlwaysOnTop { get; set; }

		private static string FilePath
		{
			get
			{
				return Path.Combine(
					Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
					"CSharpCalculator",
					"settings.json");
			}
		}

		/// <summary>
		/// Load the saved settings, or the defaults if there are none or the
		/// file can't be read.
		/// </summary>
		public static AppSettings Load()
		{
			try
			{
				if (File.Exists(FilePath))
				{
					return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
				}
			}
			catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is JsonException)
			{
				// Fall back to the defaults.
			}

			return new AppSettings();
		}

		/// <summary>
		/// Save the settings. Failing to save isn't worth bothering the user
		/// about, so errors are ignored.
		/// </summary>
		public void Save()
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
				File.WriteAllText(FilePath,
					JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
			}
			catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
			{
			}
		}
	}
}
