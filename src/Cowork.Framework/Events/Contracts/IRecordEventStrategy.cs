using CoWork.Framework.Events.Models;

namespace CoWork.Framework.Events.Contracts;
public interface IRecordEventStrategy
{
    bool CanHandle(string entityName);
    Task ProcessAsync(RecordEvent recordEvent);
}
