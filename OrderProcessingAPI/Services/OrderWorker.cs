using OrderProcessingAPI.Data;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Repositories;
using Microsoft.EntityFrameworkCore;

namespace OrderProcessingAPI.Services
{
    public class OrderWorker : BackgroundService
    {
         private readonly IServiceScopeFactory _scopeFactory;
         private readonly ILogger<OrderWorker> _logger;

         public OrderWorker(IServiceScopeFactory scopeFactory,ILogger<OrderWorker> logger)
         {
             _scopeFactory = scopeFactory;
             _logger = logger;
         }

            protected override async Task ExecuteAsync(
                CancellationToken stoppingToken)
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    using var scope = _scopeFactory.CreateScope();

                    var context =
                        scope.ServiceProvider
                            .GetRequiredService<ApplicationDbContext>();

                    var order = await context.Orders
                        .Where(o => o.Status == OrderStatus.Pending)
                        .OrderBy(o => o.CreatedAt)
                        .FirstOrDefaultAsync(stoppingToken);

                    if (order != null)
                    {
                        try
                        {
                            order.Status = OrderStatus.Processing;

                            await context.SaveChangesAsync();

                            _logger.LogInformation(
                                "Processing Order {OrderId}",
                                order.Id);

                            await Task.Delay(10000, stoppingToken);

                            order.Status = OrderStatus.Completed;

                            order.CompletedAt = DateTime.UtcNow;

                            order.Result =
                                $"Order for {order.ProductName} completed.";

                            await context.SaveChangesAsync();

                            _logger.LogInformation(
                                "Completed Order {OrderId}",
                                order.Id);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(
                                ex,
                                "Error processing order");
                        }
                    }

                    await Task.Delay(2000, stoppingToken);
                }
            }
    }
}
