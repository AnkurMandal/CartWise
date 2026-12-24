using CartWise.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CartWise.Api.Middleware;

/// <summary>Catches every exception in one place, so controllers do not need try/catch blocks.</summary>
public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var (status, message) = ex switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, ex.Message),
                BadRequestException => (StatusCodes.Status400BadRequest, ex.Message),
                UnauthorizedException => (StatusCodes.Status401Unauthorized, ex.Message),
                ConflictException => (StatusCodes.Status409Conflict, ex.Message),
                DbUpdateException { InnerException: SqlException sql } when IsDuplicateKey(sql) =>
                    (StatusCodes.Status409Conflict, "This record already exists."),
                // Never send internal details to the client. The full error goes to the log.
                _ => (StatusCodes.Status500InternalServerError, "Something went wrong. Please try again later.")
            };

            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(ex, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(
                new ProblemDetails { Status = status, Title = message },
                options: null,
                contentType: "application/problem+json");
        }
    }

    // SQL Server error codes for breaking a unique index or unique constraint.
    // This covers two requests saving the same record at the same moment.
    private static bool IsDuplicateKey(SqlException ex) => ex.Number is 2601 or 2627;
}
