
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProjectManagement.Application.Common.Interfaces;


namespace ProjectManagement.Infrastructure.Services;


/// <summary>
/// Development email service that logs emails to the console and to logs/emails.log.
/// Replace with a real SMTP implementation for production.
/// </summary>
public class LogEmailService : IEmailService
{
    private readonly ILogger<LogEmailService> _logger;
    private readonly string _logFilePath;
    private static readonly SemaphoreSlim _fileLock = new(1, 1);


    public LogEmailService(ILogger<LogEmailService> logger, IHostEnvironment env)
    {
        _logger = logger;
        var logsDir = Path.Combine(env.ContentRootPath, "logs");
        Directory.CreateDirectory(logsDir);
        _logFilePath = Path.Combine(logsDir, "emails.log");
    }


    public async Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "=== EMAIL ===\nTo: {To}\nSubject: {Subject}\n\n{Body}\n=============",
            to, subject, body);


        var entry = $"""
            [{DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm:ss} UTC]
            To:      {to}
            Subject: {subject}


            {body}
            ----------------------------------------


            """;


        await _fileLock.WaitAsync(cancellationToken);
        try
        {
            await File.AppendAllTextAsync(_logFilePath, entry, cancellationToken);
        }
        finally
        {
            _fileLock.Release();
        }
    }
}
