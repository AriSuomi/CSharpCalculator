# C# Calculator

A desktop calculator that evaluates C# expressions and shows the result alongside its .NET type. For supported values, it also displays hexadecimal, binary, and character representations.

The app uses Windows Forms on Windows and Avalonia on macOS and Linux. Both interfaces use the same Roslyn-based calculation engine.

## Run from source

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then run this command from the repository root.

```sh
dotnet run --project Calculator
```

## Try an expression

Enter an expression and click **Calculate**. The calculator compiles and runs C# code, so only use expressions and variable values you trust.

| Expression | Result | What it demonstrates |
| --- | --- | --- |
| `7 / 2` | `3` | Integer division |
| `7 / 2.0` | `3.5` | Floating-point division |
| `Math.Sqrt(144)` | `12` | Methods from `System.Math` |
| `Enumerable.Range(1, 5).Sum()` | `15` | LINQ |
| `b("1010")` | `10` | The built-in binary conversion helper |

Use **Up** and **Down** in the expression editor to browse previous calculations. Moving past the newest entry restores your draft.

## Reuse values with variables

Add a row in the variables grid with type `double`, name `radius`, and value `5`. Calculate `Math.PI * radius * radius` to find the area of a circle. Change the value of `radius` to try another size.

Variable values use C# syntax, so enclose strings in double quotes. Enable **Use comma** to enter decimal values such as `2,5` in expressions and variable values.

## Build and test

```sh
dotnet build Calculator.sln
dotnet test Calculator.Core.Tests
```

The [core library](Calculator.Core/) handles evaluation, result formatting, and expression history. Its [xUnit tests](Calculator.Core.Tests/) run independently of the [desktop app](Calculator/).

## Publish

To create a single executable for 64-bit Windows, run

```sh
dotnet publish Calculator -c Release -r win-x64
```

Use `linux-x64` for 64-bit x86 Linux or `osx-arm64` for Apple silicon Macs. The executable requires the .NET 10 Desktop Runtime on Windows or the .NET 10 Runtime on Linux and macOS.

See the [changelog](CHANGELOG.md) for release history.
