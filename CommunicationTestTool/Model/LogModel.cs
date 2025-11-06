using Avalonia.Media;
using ReactiveUI;

namespace CommunicationTestTool.Model;

public class LogModel(string message, IBrush level) : ReactiveObject
{
    public string Message { get; } = message;
    public IBrush Level { get; } = level;
}