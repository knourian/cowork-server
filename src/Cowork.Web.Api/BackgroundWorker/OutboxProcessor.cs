using CoWork.Core.Domain.Notifications.Contracts;
using CoWork.Core.Domain.Notifications.Entities;

namespace CoWork.Web.Api.BackgroundWorker;

internal class OutboxProcessor : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxProcessor> _logger;
    private readonly TimeSpan _pollingInterval = TimeSpan.FromMinutes(10); // Adjust polling interval
    private readonly int _maxBatchSize = 100; // Adjust max batch size

    public OutboxProcessor(IServiceProvider serviceProvider, ILogger<OutboxProcessor> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox Processor started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var outboxRepository = scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
                var eventProcessorFactory = scope.ServiceProvider.GetRequiredService<IEventProcessorFactory>();

                List<OutboxEvent> unprocessedEvents = await outboxRepository.GetPendingEventsAsync(_maxBatchSize);

                foreach (var outboxEvent in unprocessedEvents)
                {
                    try
                    {
                        var processor = eventProcessorFactory.GetProcessor(outboxEvent.Type);
                        await processor.ProcessEventAsync(outboxEvent);
                        await outboxRepository.MarkAsProcessedAsync(outboxEvent.Id);

                        _logger.LogInformation("Processed Outbox event {EventId}", outboxEvent.Id);
                    }
                    catch (Exception ex)
                    {
                        await outboxRepository.MarkAsFailedAsync(outboxEvent.Id, ex);
                        _logger.LogError(ex, "Failed to process Outbox event {EventId}", outboxEvent.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in OutboxProcessor.");
            }

            await Task.Delay(_pollingInterval, stoppingToken); // Delay before next poll
        }

        _logger.LogInformation("OutboxProcessor stopping.");
    }
}