using LogiTrack.Middleware;
using Serilog;

namespace LogiTrack.Configuration;

public static class AppConfig
{
    public static IApplicationBuilder Configure(this WebApplication app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseSerilogRequestLogging();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        return app;
    }
}
