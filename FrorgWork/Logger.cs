using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Logging;

namespace FrorgWork;

/// <summary>
/// Allows writing logs to a specified text writer.
/// </summary>
/// <param name="writer">Writer to write logs to.</param>
/// <param name="enabledLogLevels">Levels that this logger will show logs for.</param>
public class FrorgLogger(TextWriter writer, params ReadOnlySpan<LogLevel> enabledLogLevels)
    : ILogger
{
    private readonly HashSet<LogLevel> _enabledLogLevels = [.. enabledLogLevels];
    private int _indent;

    public IDisposable BeginScope<TState>(TState state) where TState : notnull
    {
        _indent += 1;
        return new ScopeEnder(this);
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return _enabledLogLevels.Contains(logLevel);
    }

    public virtual void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception,
        Func<TState, Exception, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;
        writer.WriteLine($"{Stringify(logLevel)} {formatter(state, exception)}");
    }

    protected static string Stringify(LogLevel logLevel)
    {
        return logLevel switch
        {
            LogLevel.Trace => "[TRACE]",
            LogLevel.Debug => "[DEBUG]",
            LogLevel.Information => "[INFO]",
            LogLevel.Warning => "[WARN]",
            LogLevel.Error => "[ERROR]",
            LogLevel.Critical => "[CRITICAL]",
            _ => throw new ArgumentOutOfRangeException(nameof(logLevel), logLevel, null),
        };
    }

    private class ScopeEnder(FrorgLogger logger) : IDisposable
    {
        public void Dispose() => logger._indent -= 1;
    }
}

/// <summary>
/// A logger that writes its output to the console.
/// </summary>
/// <param name="enabledLogLevels"></param>
public class ConsoleLogger(params ReadOnlySpan<LogLevel> enabledLogLevels) : FrorgLogger(Console.Out, enabledLogLevels)
{
    public override void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
    {
        Console.ForegroundColor = logLevel switch
        {
            LogLevel.Trace => ConsoleColor.Gray,
            LogLevel.Debug => ConsoleColor.DarkCyan,
            LogLevel.Information => ConsoleColor.White,
            LogLevel.Warning => ConsoleColor.Yellow,
            LogLevel.Error => ConsoleColor.Red,
            LogLevel.Critical => ConsoleColor.Red,
            LogLevel.None => ConsoleColor.White,
            _ => throw new ArgumentOutOfRangeException(nameof(logLevel), logLevel, null),
        };
        Console.Write(Stringify(logLevel));
        Console.ResetColor();
        Console.Write($" {formatter(state, exception)}");
        Console.WriteLine();
    }
}