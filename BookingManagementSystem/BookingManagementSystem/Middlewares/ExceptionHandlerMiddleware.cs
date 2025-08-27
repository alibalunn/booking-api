using BookingManagementSystem.WebApi.Models;
using System.Text.Json;
using System.Threading;
using System;
using BookingManagementSystem.Domain.Constants;
using BookingManagementSystem.Domain.Exceptions;

namespace BookingManagementSystem.WebApi.Middlewares
{
    public class ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger, RequestDelegate next)
    {
        private string GetErrorCode(Exception exception)
        {
            return exception switch
            {
                UnauthorizedAccessException => ErrorCodes.UnauthorizedAccess,
                InvalidUserException => ErrorCodes.InvalidUser,
                WrongUsernameOrPasswordException => ErrorCodes.WrongUsernameOrPassword,
                _ => "UNHANDLED_ERROR"
            };
        }

        private int GetStatusCode(Exception exception)
        {
            return exception switch
            {
                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                InvalidUserException => StatusCodes.Status400BadRequest,
                AppException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };
        }

        public async Task InvokeAsync(HttpContext context)
        {

            try
            {
                await next(context);

                if (context.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    var failure = new ApiFailureResult(
                        message: "An error occurred",
                        code: ErrorCodes.NotFound
                    );

                    await context.Response.WriteAsJsonAsync(failure);
                }
            }
            catch (DomainValidationException exception)
            {
                logger.LogError(exception, exception.Message);

                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                var failure = new ApiFailureResult(
                    exception.Message != null ? exception.Message : "An error occurred",
                    exception.ErrorCode
                );

                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(failure);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, exception.Message);

                context.Response.StatusCode = GetStatusCode(exception);
                var errorCode = GetErrorCode(exception);

                var failure = new ApiFailureResult(
                    exception.Message != null ? exception.Message : "An error occurred", // it will only look "An error occured" in the production
                    errorCode
                );

                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(failure);
            }
        }
    }
}
