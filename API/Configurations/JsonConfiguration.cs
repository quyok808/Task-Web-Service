using System.Text.Json.Serialization;

namespace API.Configurations
{
	public static class JsonConfiguration
	{
		public static IServiceCollection AddJsonConfiguration(
			this IServiceCollection services)
		{
			services
				.AddControllers()
				.AddJsonOptions(options =>
				{
					// By default, System.Text.Json uses camelCase naming for JSON properties. Setting the PropertyNamingPolicy to null will preserve the original property names
					// as defined in your C# classes.
					options.JsonSerializerOptions.PropertyNamingPolicy = null;

					/* This is optional, but it can be useful to ignore null values in the JSON output.
					options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
					*/

					// This is optional, but it can be useful to format the JSON output with indentation for better readability.
					options.JsonSerializerOptions.WriteIndented = true;

					/* This is optional, but it can be useful to convert enum values to their string representation in JSON instead of their numeric value.
					options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
					*/
				});

			return services;
		}
	}
}
