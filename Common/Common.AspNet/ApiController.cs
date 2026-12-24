using Common.Application;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;


namespace Common.AspNet;

[Route("api/[controller]")]
[ApiController]
public class ApiController : ControllerBase
{
    protected ApiResult CommandResult (OperationResult result)
    {
        return new ApiResult
        {
            IsSuccess = result.Status == OperationResultStatus.Success,
            MetaData = new MetaData
            {
                Message = result.Message,
                AppStatusCode = result.Status.MapOperationStatus()
            }
        };
    }

    protected ApiResult<Tdata> CommandResult<Tdata>(OperationResult<Tdata> result, HttpStatusCode statusCode = HttpStatusCode.OK, string locationUrl = null)
    {
        bool IsSuccess = result.Status == OperationResultStatus.Success;

        if (IsSuccess)
        {
            HttpContext.Response.StatusCode =(int) statusCode;
            if (!string.IsNullOrWhiteSpace(locationUrl))
            {
                HttpContext.Response.Headers.Add("location", locationUrl);
            }
        }

        return new ApiResult<Tdata>
        {
            IsSuccess = IsSuccess,
            Data = IsSuccess ? result.Data : default,
            MetaData = new MetaData
            {
                Message = result.Message,
                AppStatusCode = result.Status.MapOperationStatus()
            }
        };
    }
    protected ApiResult<Tdata> QueryResult<Tdata>(Tdata result)
    {
        return new ApiResult<Tdata>
        {
            IsSuccess = true,
            Data = result,
            MetaData = new MetaData
            {
                Message ="عملیات با موفقیت انجام شد.",
                AppStatusCode = AppStatusCode.Success
            }
        };
    }
}
public static class EnumHelper
{
    public static AppStatusCode MapOperationStatus(this OperationResultStatus status)
    {
        switch (status)
        {
            case OperationResultStatus.Success:
                return AppStatusCode.Success;

            case OperationResultStatus.NotFound:
                return AppStatusCode.NotFound;

            case OperationResultStatus.Error:
                return AppStatusCode.LogicError;

        }
        return AppStatusCode.LogicError;
    }
}
