using System;
using Microsoft.AspNetCore.Mvc;
using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;

namespace MSE.Services.Documents.Southend.WebAPI.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    private readonly ILogging<ILog> _logger;

    protected BaseApiController(ILogging<ILog> logger)
    {
        _logger = logger;
    }

    protected ObjectResult CreateErrorResponse(Exception exception)
    {
        _logger?.WriteLog("Document API request failed", exception.ToString(), GetType().Name, LogType.ERROR);
        return Problem(
            statusCode: 500,
            title: "The request could not be completed.",
            detail: "An unexpected server error occurred.");
    }
}
