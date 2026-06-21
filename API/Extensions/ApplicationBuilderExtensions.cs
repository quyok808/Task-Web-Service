using API.Middlewares;

namespace API.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static WebApplication UseApplicationPipeline(
            this WebApplication app)
        {
            app.UseHttpsRedirection();

            app.UseMiddleware<ExceptionMiddleware>();

            // Phải đặt trước app.UseAuthorization()
            app.UseCors("CorsPolicy");

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseScalarDocumentation();

            app.MapControllers();

            return app;
        }
    }
}
