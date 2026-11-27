using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSE.Services.Documents.Southend.Services.PAS
{
    public class CEDPASWebAPI : PASWebAPI
    {
        private readonly ILogging<ILog> _logger;

        public CEDPASWebAPI(
            ILogging<ILog> logger,
            string apiBaseAddress,
            string apiBaseRoute,
            string pasServiceDomain,
            string pasServiceAccount,
            string pasServicePassword)
            : base(logger, apiBaseAddress, apiBaseRoute, pasServiceDomain, pasServiceAccount, pasServicePassword)
        {
            _logger = logger;
        }
    }
}
