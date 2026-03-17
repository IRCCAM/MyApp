using FastEndpoints.Swagger;

namespace Application.Services.Config
{
    public static class SwaggerConfig
    {
        public static IServiceCollection AddSwaggerDocs(this IServiceCollection services)
        {
            services.SwaggerDocument(o =>
            {
                o.DocumentSettings = s =>
                {
                    s.Title = "MyApp API";
                    s.Version = "v1";
                };
            });

            return services;
        }
    }
}
