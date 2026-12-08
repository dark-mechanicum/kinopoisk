using System;
using System.Globalization;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Jellyfin.Plugin.Kinopoisk.Tests.Fakes;

/// <summary>
/// Writes the plugin's log into the output of the running test, so a failed live test shows which request
/// failed and what Kinopoisk answered.
/// </summary>
public sealed class TestOutputLoggerProvider : ILoggerProvider, ILogger
{
    public ILogger CreateLogger(string categoryName) => this;

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
        => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        var time = DateTime.UtcNow.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
        var details = exception is null ? string.Empty : Environment.NewLine + exception;
        TestContext.Current.TestOutputHelper?.WriteLine($"{time} {logLevel}: {formatter(state, exception)}{details}");
    }

    public void Dispose()
    {
    }
}
