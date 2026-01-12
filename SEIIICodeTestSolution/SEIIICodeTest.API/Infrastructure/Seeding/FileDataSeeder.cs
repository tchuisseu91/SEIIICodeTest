using SEIIICodeTest.API.Domain.Models;
using SEIIICodeTest.API.Infrastructure.Context;
using SEIIICodeTest.API.Infrastructure.Seeding.Contracts;
using System.Text.Json;

namespace SEIIICodeTest.API.Infrastructure.Seeding
{
    public class FileDataSeeder : ISeeder
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FileDataSeeder> _logger;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public FileDataSeeder(IWebHostEnvironment env, ILogger<FileDataSeeder> logger)
        {
            _env = env ?? throw new ArgumentNullException(nameof(env));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Seed(AppContextInMemory context)
        {
            ArgumentNullException.ThrowIfNull(context);

            var dataDir = Path.Combine(_env.ContentRootPath, "Data");
            SeedUsers(context, Path.Combine(dataDir, "users.json"));
            SeedCbsaRankings(context, Path.Combine(dataDir, "cbsa-rankings.json"));
        }

        private void SeedUsers(AppContextInMemory context, string usersFile)
        {
            try
            {
                if (!File.Exists(usersFile))
                {
                    _logger.LogWarning("Users data file not found at {Path}", usersFile);
                    return;
                }

                var usersJson = File.ReadAllText(usersFile);
                var users = JsonSerializer.Deserialize<List<User>>(usersJson, _jsonOptions);
                if (users == null) return;

                foreach (var user in users)
                {
                    context.AddOrUpdateUser(user);
                }

                _logger.LogInformation("Seeded {Count} users from {Path}", users.Count, usersFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to seed users from {Path}", usersFile);
            }
        }

        private void SeedCbsaRankings(AppContextInMemory context, string cbsaFile)
        {
            try
            {
                if (!File.Exists(cbsaFile))
                {
                    _logger.LogWarning("CBSA rankings data file not found at {Path}", cbsaFile);
                    return;
                }

                var cbsaJson = File.ReadAllText(cbsaFile);
                var ranks = JsonSerializer.Deserialize<List<CbsaRanking>>(cbsaJson, _jsonOptions);
                if (ranks == null) return;

                foreach (var rank in ranks)
                {
                    context.AddOrUpdateCbsaRanking(rank);
                }

                _logger.LogInformation("Seeded {Count} CBSA rankings from {Path}", ranks.Count, cbsaFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to seed CBSA rankings from {Path}", cbsaFile);
            }
        }
    }
}
