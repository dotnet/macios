using System.Collections.Generic;

#if BGENERATOR
using ProductException = BindingException;
#endif

using Xamarin.Utils;

namespace Xamarin.Bundler;

#if !BGENERATOR
public sealed class MSBuildWarningConfiguration {
	public string Prefix = "MT";
	public HashSet<int> NoWarn = new ();
	public HashSet<int> WarningsAsErrors = new ();
	public HashSet<int> WarningsNotAsErrors = new ();
	public bool TreatWarningsAsErrors;
}
#endif

public interface IToolLog {
	int Verbosity { get; }
	ApplePlatform Platform { get; }
#if !BGENERATOR
	Dictionary<int, ErrorHelper.WarningLevel>? WarningLevels { get; set; }
	MSBuildWarningConfiguration? MSBuildWarnings { get; set; }
#endif
	void Log (string message);
	void LogError (string message);
	// Log an error we raise ourselves (through an exception)
	void LogError (ProductException exception);
	void LogWarning (ProductException exception);
	// Log an unexpected exception
	void LogException (Exception exception);
}

public static class IToolLogExtensions {
	public static void Log (this IToolLog log, string format, params object? [] args)
	{
		log.Log (string.Format (format, args));
	}

	public static void Log (this IToolLog log, int min_verbosity, string message)
	{
		if (min_verbosity > log.Verbosity)
			return;

		log.Log (message);
	}

	public static void Log (this IToolLog log, int min_verbosity, string format, params object? [] args)
	{
		if (min_verbosity > log.Verbosity)
			return;

		Log (log, format, args);
	}
}

#if !MSBUILD_TASKS
public class ConsoleLog : IToolLog {
	public readonly static IToolLog Instance = new ConsoleLog ();

	readonly IToolLog? diagnosticContext;

	public ConsoleLog (IToolLog? diagnosticContext = null)
	{
		this.diagnosticContext = diagnosticContext;
	}

#if TESTS
	int verbosity = 0;
#elif BGENERATOR
	int verbosity = Driver.GetDefaultVerbosity ();
#else
	int verbosity = Driver.GetDefaultVerbosity (Driver.NAME);
#endif

	public int Verbosity { get => verbosity; }

	public ApplePlatform Platform => diagnosticContext?.Platform ?? ApplePlatform.None;

#if !BGENERATOR
	public Dictionary<int, ErrorHelper.WarningLevel>? WarningLevels { get; set; }
	public MSBuildWarningConfiguration? MSBuildWarnings { get; set; }
#endif

	public void Log (string message)
	{
		Console.WriteLine (message);
	}

	public void LogError (string message)
	{
		Console.Error.WriteLine (message);
	}

	public void LogError (ProductException exception)
	{
#if BGENERATOR
		Console.Error.WriteLine (exception);
#else
		if (exception.GetWarningLevel (diagnosticContext ?? this) == ErrorHelper.WarningLevel.Disable)
			return;
		Console.Error.WriteLine (exception.ToString (diagnosticContext ?? this));
#endif
	}

	public void LogWarning (ProductException exception)
	{
#if BGENERATOR
		Console.WriteLine (exception);
#else
		if (exception.GetWarningLevel (diagnosticContext ?? this) == ErrorHelper.WarningLevel.Disable)
			return;
		Console.WriteLine (exception.ToString (diagnosticContext ?? this));
#endif
	}

	public void LogException (Exception exception)
	{
		if (exception is AggregateException aggregate) {
			foreach (var inner in aggregate.Flatten ().InnerExceptions)
				LogException (inner);
			return;
		}
		Console.Error.WriteLine (exception);
	}
}
#endif // !MSBUILD_TASKS
