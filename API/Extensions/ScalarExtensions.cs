using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace API.Extensions
{
	public static class ScalarExtensions
	{
		public static IServiceCollection AddScalarDocumentation(
			this IServiceCollection services)
		{
			services.AddOpenApi(options =>
			{
				options.AddDocumentTransformer((document, context, cancellationToken) =>
				{
					document.Info = new OpenApiInfo
					{
						Title = "TODO API",
						Version = "v1",
						Description = "Todo app api"
					};

					return Task.CompletedTask;
				});
			});

			return services;
		}

		public static WebApplication UseScalarDocumentation(
			this WebApplication app)
		{
			app.MapOpenApi();

			app.MapScalarApiReference(options =>
			{
				options
					.WithTitle("TODO API")
					.WithTheme(ScalarTheme.Default);
			});

			return app;
		}
	}
}
