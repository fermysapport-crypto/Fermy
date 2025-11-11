using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Fermy_BackEnd.Models.Data;

namespace Fermy_BackEnd.Services
{
    public class CleanupExpiredTokensService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CleanupExpiredTokensService> _logger;
        private static readonly TimeSpan Interval = TimeSpan.FromDays(2);

        public CleanupExpiredTokensService(IServiceProvider serviceProvider, ILogger<CleanupExpiredTokensService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Token Cleanup Background Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<DbEntity>();

                        var expiredTokens = await dbContext.Tokens
                            .Where(t => t.ExpiryDate < DateTime.UtcNow)
                            .ToListAsync(stoppingToken);

                        if (expiredTokens.Any())
                        {
                            dbContext.Tokens.RemoveRange(expiredTokens);
                            await dbContext.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation($"Deleted {expiredTokens.Count} expired tokens at {DateTime.UtcNow}.");
                        }
                        else
                        {
                            _logger.LogInformation(" No expired tokens found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, " Error occurred while cleaning up expired tokens.");
                }
                await Task.Delay(Interval, stoppingToken);
            }
        }
    }
}
