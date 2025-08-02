using CoWork.Framework.Events.Contracts;

namespace CoWork.Infrastructure.Persistence.Notifications.Processors;
public class RecordEventStrategyFactory
{
    private readonly IEnumerable<IRecordEventStrategy> _strategies;

    public RecordEventStrategyFactory(IEnumerable<IRecordEventStrategy> strategies)
    {
        _strategies = strategies;
    }

    public IRecordEventStrategy GetStrategy(string entityName)
    {
        var strategy = _strategies.FirstOrDefault(s => s.CanHandle(entityName));
        return strategy ?? throw new NotSupportedException($"No strategy found for entity: {entityName}");
    }
}