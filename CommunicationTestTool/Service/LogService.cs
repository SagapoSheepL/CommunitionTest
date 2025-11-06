using System.Collections.ObjectModel;
using Avalonia.Media;
using Avalonia.Threading;
using CommunicationTestTool.Model;
using Microsoft.Extensions.Logging;

namespace CommunicationTestTool.Service;

public class LogService(ILogger<LogService> logger) : ToolExpand.ILogShow
{
    private ObservableCollection<LogModel>? _logger;

    public void SetCollection(ObservableCollection<LogModel> logs)
    {
        _logger = logs;
    }
    
    public void LogInfo(string message)
    {
        logger.LogInformation("{message}", message);
        Dispatcher.UIThread.Post(() =>
        {
            if (_logger is not null && _logger.Count > 1000)
                _logger.RemoveAt(_logger.Count - 1);
            _logger?.Add( new LogModel($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] : {message}", Brushes.LimeGreen));
        });
    }

    public void LogWarning(string message)
    {
        logger.LogWarning("{message}", message);
        Dispatcher.UIThread.Post(() =>
        {
            if (_logger is not null && _logger.Count > 1000)
                _logger.RemoveAt(_logger.Count - 1);
            _logger?.Add( new LogModel($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] : {message}", Brushes.Gray));
        });
    }

    public void LogError(string message)
    {
        logger.LogError("{message}", message);
        Dispatcher.UIThread.Post(() =>
        {
            if (_logger is not null && _logger.Count > 1000)
                _logger.RemoveAt(_logger.Count - 1);
            _logger?.Add( new LogModel($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] : {message}", Brushes.Red));
        });
    }
}