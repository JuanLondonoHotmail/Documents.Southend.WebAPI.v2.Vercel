using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSE.Services.Documents.Southend.Services.Logging;
using System.Collections.Generic;

namespace MSB.ACP.Portal.Infrastructure.Logging
{
    /// <summary>
    /// Generic Logger to be used to log any noteable events.
    /// </summary>
    public class GenericLogger : ILogging<ILog>
    {

        ILoggingService _loggingService;
        private readonly List<string> _logTypes;

        public GenericLogger(ILoggingService loggingService, List<string> logTypes)
        {
            _logTypes = logTypes;
            _loggingService = loggingService;
        }

        public void WriteLog(string title, string description,string username, LogType logType)
        {
            if (_logTypes.Contains(logType.ToString()))
            {
                _loggingService.WriteLog(title, description, username, logType);
            }
        }

        public void WriteLog(ILog obj, string title, string description, string username, LogType logType)
        {
            if (_logTypes.Contains(logType.ToString()))
            {
                _loggingService.WriteLog(title, description, username, logType);
            }
        }
    }
}
