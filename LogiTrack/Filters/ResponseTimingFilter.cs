using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LogiTrack.Filters;

public sealed class ResponseTimingFilter : IActionFilter
{
    private const string TimestampKey = "action_start";

    public void OnActionExecuting(ActionExecutingContext context) =>
        context.HttpContext.Items[TimestampKey] = Stopwatch.GetTimestamp();

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.HttpContext.Items.TryGetValue(TimestampKey, out var stamp) && stamp is long start)
        {
            var ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            context.HttpContext.Response.Headers["X-Response-Time-Ms"] = ms.ToString("F2");
        }
    }
}
