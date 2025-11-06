using NModbus;

namespace ToolExpand.ModbusTest;

public class ModbusLogger(ILogShow logShow) : IModbusLogger
{
    public void Log(LoggingLevel level, string message)
    {
        switch (level)
        {
            case LoggingLevel.Trace:
            case LoggingLevel.Debug:
            case LoggingLevel.Information:
                logShow.LogInfo(message); 
                break;
            case LoggingLevel.Warning:
                logShow.LogWarning(message); 
                break;
            case LoggingLevel.Error:
            case LoggingLevel.Critical:
            default:
               logShow.LogError(message); 
                break;
        }
    }

    public bool ShouldLog(LoggingLevel level)
    {
        return level switch
        {
            LoggingLevel.Trace => false,
            LoggingLevel.Debug or LoggingLevel.Information or LoggingLevel.Warning or LoggingLevel.Error or  LoggingLevel.Critical => true,
            _ => false
        };
    }
}