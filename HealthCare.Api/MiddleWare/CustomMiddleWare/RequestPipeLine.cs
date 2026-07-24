using HealthCare.Api.Hubs;
using HealthCare.Api.MiddleWare.ResultResponseMiddleWare;

namespace HealthCare.Api.MiddleWare.CustomMiddleWare
{
    public static class RequestPipeLine
    {
        public static WebApplication UseCustomMiddleWare(this WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseCors("ReactPolicy");
            app.UseStaticFiles();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();
            app.MapHub<NotificationHub>("/notificationHub");
            app.MapHub<ChatHub>("/chatHub");
            app.UseResultResponseMiddleware();

            app.Run();

            return app;
        }
    }
}
