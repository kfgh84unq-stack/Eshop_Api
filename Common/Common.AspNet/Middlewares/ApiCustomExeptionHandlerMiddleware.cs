using Common.Application.Validation;
using Common.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Common.AspNet.Middlewares
{
    public class ApiCustomExeptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHostEnvironment _environment;
        private readonly ILogger<ApiCustomExeptionHandlerMiddleware> _logger;

        // Constructor injection - DI provides dependencies
        public ApiCustomExeptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<ApiCustomExeptionHandlerMiddleware> logger,
            IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }
        string message = null;
        HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError;
        AppStatusCode appStatusCode = AppStatusCode.ServerError;


        // Required method signature
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // Continue pipeline
            }
            catch (InvalidDomainDataException exception)
            {
                _logger.LogError(exception, exception.Message);
                appStatusCode = AppStatusCode.LogicError;
                SetErrorMessage(exception);
                await WriteToResponseAsync();
            }
            catch (InvalidCommandException exception)
            {
                _logger.LogError(exception, exception.Message);
                httpStatusCode = HttpStatusCode.BadRequest;
                SetErrorMessage(exception);
                await WriteToResponseAsync();
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);

                SetErrorMessage(exception);
                await WriteToResponseAsync();
            }

            void SetErrorMessage(Exception exception)
            {
                message = exception.Message;
                if (_environment.IsDevelopment())
                {
                    var dic = new Dictionary<string, string>
                    {
                        ["Exception"] = exception.Message,
                        ["StackTrace"] = exception.StackTrace,
                    };
                    if (exception.InnerException != null)
                    {
                        dic.Add("InnerException.Exception", exception.InnerException.Message);
                        dic.Add("InnerException.StackTrace", exception.InnerException.StackTrace);
                    }

                    message = JsonConvert.SerializeObject(dic);
                }
            }
            async Task WriteToResponseAsync()
            {
                if (context.Response.HasStarted)
                    throw new InvalidOperationException("The response has already started, the http status code middleware will not be executed.");

                var result = new ApiResult()
                {
                    IsSuccess = false,
                    MetaData = new()
                    {
                        AppStatusCode = appStatusCode,
                        Message = message
                    }
                };
                var json = JsonConvert.SerializeObject(result);

                context.Response.StatusCode = (int)httpStatusCode;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(json);
            }

        }
    }
}
