using HelloDotnet;
using System.Runtime.InteropServices;

var version = typeof(Program).Assembly.GetName().Version?.ToString(3) ?? "0.1.0";

Console.WriteLine($"hello-dotnet version {version}");
Console.WriteLine("Hello from .NET! 🚀📦");
Console.WriteLine("Now with version 1.1.0!");
Console.WriteLine($"OS: {RuntimeInformation.OSDescription}");
Console.WriteLine($"Arch: {RuntimeInformation.OSArchitecture}");
Console.WriteLine($"Framework: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine(Greeting.Greet("GitHub"));
Console.WriteLine($"Sum 1..10 = {Greeting.SumRange(1, 10)}");

if (args.Length > 0)
{
    Console.WriteLine("Аргументы:");
    for (int i = 0; i < args.Length; i++)
    {
        Console.WriteLine($"  {i + 1}: {args[i]}");
    }
}

return 0;
