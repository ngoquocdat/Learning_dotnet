using Kanban.Domain.Kanban.Exceptions;
using Kanban.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Web.Middleware;

public sealed class ExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DomainValidationException ex)
        {
            await Results.Problem(title: "Invalid domain input", detail: ex.Message, statusCode: 400).ExecuteAsync(context);
        }
        catch (InvalidTaskTransitionException ex)
        {
            await Results.Problem(title: "Invalid task transition", detail: ex.Message, statusCode: 409).ExecuteAsync(context);
        }
        catch (DbUpdateConcurrencyException)
        {
            await Results.Problem(title: "Concurrent update", detail: "The task changed. Refresh and retry.", statusCode: 409).ExecuteAsync(context);
        }
        catch (IdempotencyConflictException ex)
        {
            await Results.Problem(title: "Idempotency key conflict", detail: ex.Message, statusCode: 409).ExecuteAsync(context);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode is 5 or 6)
        {
            // Concurrent SQLite writers can report BUSY/LOCKED; caller may retry with the SAME key.
            context.Response.Headers["Retry-After"] = "1";
            await Results.Problem(title: "Database is busy", statusCode: 503).ExecuteAsync(context);
        }
    }
}
