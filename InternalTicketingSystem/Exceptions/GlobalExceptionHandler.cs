using InternalTicketingSystem.Models;
using Microsoft.AspNetCore.Diagnostics;
using System.ComponentModel.DataAnnotations;

namespace InternalTicketingSystem.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,
        Exception exception, CancellationToken cancellationToken)
        {
            var response = new ErrorResponse();

            if (exception is ValidationException || exception is ArgumentException || exception is InvalidOperationException ||
                exception is DivideByZeroException || exception is KeyNotFoundException 
                )
            {
                response.StatusCode = StatusCodes.Status400BadRequest;
                response.Title = "Bad Request";
                response.ErrorMessage =
                    !string.IsNullOrWhiteSpace(exception.Message)
                                    ? exception.Message
                                    : "Sorry, your request could not be processed due to invalid input or access.";
                                    
            }
            else if (exception is EntityNotFoundException)
            {
                response.StatusCode = StatusCodes.Status404NotFound;
                response.Title = "Not Found";
                response.ErrorMessage = exception.Message ?? "Requested entity was not found.";
            }

            else
            {
                response.StatusCode = StatusCodes.Status500InternalServerError;
                response.ErrorMessage = exception.Message;
                response.Title = "Something went wrong!";
            }
            httpContext.Response.StatusCode = response.StatusCode;
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
            return true;
        }
    }
}