using System.Runtime.CompilerServices;

namespace ConvertPdfFilesToImage.Logging;

public static class Logger
{
	public static void Log(string message,
		[CallerMemberName] string memberName = "",
		[CallerFilePath] string sourceFilePath = "",
		[CallerLineNumber] int sourceLineNumber = 0)
	{
		var className = Path.GetFileNameWithoutExtension(sourceFilePath);
		Console.WriteLine($"{className}.{memberName} (line {sourceLineNumber}): {message}");
	}
}