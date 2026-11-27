using MSB.Common.Services.Logging.Models;
using System;

namespace MSE.Services.Documents.Southend.Services.Logging
{
    public interface ILoggingService
    {
        void WriteLog(string title, string description, string username, LogType logType);

        int LogCount(DateTime from, DateTime to);
    }
}
