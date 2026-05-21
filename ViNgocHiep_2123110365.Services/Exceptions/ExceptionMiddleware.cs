using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using ViNgocHiep_2123110365.Services.Exceptions;

namespace ViNgocHiep_2123110365.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new
            {
                StatusCode = 500,
                Message = "Đã xảy ra lỗi hệ thống cục bộ.",
                Error = exception.Message
            };

            switch (exception)
            {
                case BadRequestException badRequestException:
                    context.Response.StatusCode = 400;
                    response = new { StatusCode = 400, Message = badRequestException.Message, Error = "" };
                    break;
                case NotFoundException notFoundException:
                    context.Response.StatusCode = 404;
                    response = new { StatusCode = 404, Message = notFoundException.Message, Error = "" };
                    break;
                case UnauthorizedException unauthorizedException:
                    context.Response.StatusCode = 401;
                    response = new { StatusCode = 401, Message = unauthorizedException.Message, Error = "" };
                    break;
                case ForbiddenException forbiddenException:
                    context.Response.StatusCode = 403;
                    response = new { StatusCode = 403, Message = forbiddenException.Message, Error = "" };
                    break;
                default:
                    _logger.LogError(exception, "Lỗi HTTP 500: Phát hiện ngoại lệ chưa được xử lý tại {Path}", context.Request.Path);
                    context.Response.StatusCode = 500;
                    break;
            }

            var result = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(result);
        }
    }
}