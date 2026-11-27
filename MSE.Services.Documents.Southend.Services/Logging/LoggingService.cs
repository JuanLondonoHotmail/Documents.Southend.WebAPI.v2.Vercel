using MSB.Common.Services.Logging.Models;
using System;
using System.Linq;

namespace MSE.Services.Documents.Southend.Services.Logging
{
    public class LoggingService : ILoggingService
    {
        public LoggingService()
        {
        }

        public int LogCount(DateTime from, DateTime to)
        {
            return -1;
        }

        public void WriteLog(string title, string description, string username, LogType logType)
        {
            var logEntry = new { Title = title, Username = username, Description = description, Created = DateTime.Now, LogType = logType };

            switch (logType)
            {
                case LogType.TRACE:
                    Serilog.Log.Verbose("{@LogEntry}", logEntry);

                    break;
                case LogType.DEBUG:
                    Serilog.Log.Debug("{@LogEntry}", logEntry);

                    break;
                case LogType.INFO:
                    Serilog.Log.Information("{@LogEntry}", logEntry);

                    break;
                case LogType.WARN:
                    Serilog.Log.Warning("{@LogEntry}", logEntry);

                    break;
                case LogType.ERROR:
                    Serilog.Log.Error("{@LogEntry}", logEntry);

                    break;
                case LogType.FATAL:
                    Serilog.Log.Fatal("{@LogEntry}", logEntry);

                    break;
                default:
                    break;
            }
        }
    }
}
