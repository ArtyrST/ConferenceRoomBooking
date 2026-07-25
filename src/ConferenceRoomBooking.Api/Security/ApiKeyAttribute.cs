using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Cryptography;
using System.Text;

namespace ConferenceRoomBooking.Api.Security;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class ApiKeyAttribute : Attribute, IAsyncActionFilter
{
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var configured = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>()["Security:ApiKey"];
        var supplied = context.HttpContext.Request.Headers["X-API-Key"].ToString();

        if (string.IsNullOrWhiteSpace(configured) || !FixedTimeEquals(configured, supplied))
        {
            context.Result = new UnauthorizedObjectResult(new ProblemDetails { Status = 401, Title = "Invalid API key." });
            return Task.CompletedTask;
        }

        return ContinueAsync(next);
    }

    private static async Task ContinueAsync(ActionExecutionDelegate next) => await next();

    private static bool FixedTimeEquals(string expected, string actual)
    {
        var left = Encoding.UTF8.GetBytes(expected);
        var right = Encoding.UTF8.GetBytes(actual);
        return left.Length == right.Length && CryptographicOperations.FixedTimeEquals(left, right);
    }
}
