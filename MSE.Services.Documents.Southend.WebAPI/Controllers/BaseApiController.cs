using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace MSE.Services.Documents.Southend.WebAPI.Controllers
{
    public class BaseApiController : ApiController
    {
        protected readonly ILogging<ILog> _logger = null;

        public BaseApiController() { }

        public BaseApiController(
            ILogging<ILog> logger
            )
        {
            _logger = logger;
        }

        protected HttpResponseMessage GenerateErrorResponse(Exception ex)
        {
            HttpResponseMessage msg = new HttpResponseMessage(HttpStatusCode.InternalServerError);

            msg.Content = new StringContent(ex.ToString());

            try
            {
                // does not support new lines.
                msg.ReasonPhrase = ex?.Message?.Replace(Environment.NewLine, " ");
            }
            catch (Exception uex)
            {
                _logger.WriteLog("Unexpected error generating Http Error Response", uex.Message, string.Empty, LogType.ERROR);
            }

            return msg;
        }
    }
}