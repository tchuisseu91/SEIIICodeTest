using SEIIICodeTest.API.Infrastructure.Context;
using SEIIICodeTest.API.Infrastructure.Seeding;
using SEIIICodeTest.API.Infrastructure.Seeding.Contracts;

namespace SEIIICodeTest.API.Infrastructure.Extensions
{
    public static class AppContextServiceCollectionExtensions
    {
        public static IServiceCollection AddAppContextInMemoryFromData(this IServiceCollection services)
        {
            // Register the seeder so it can be unit tested independently
            services.AddSingleton<ISeeder, FileDataSeeder>();

          // Register the in-memory context and invoke the seeder to populate it
            services.AddSingleton(provider =>
            {
                var context = new AppContextInMemory();

                try
                {
                    var seeder = provider.GetRequiredService<ISeeder>();
                    seeder.Seed(context);
                }
                catch
                {
                    // seeder logs errors; swallow to avoid preventing app startup
                }

                return context;
            });

            return services;
        }
    }
}
