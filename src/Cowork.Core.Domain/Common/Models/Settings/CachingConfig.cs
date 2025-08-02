namespace CoWork.Core.Domain.Common.Models.Settings;

public class CachingConfig
{
    public bool UseRedis { get; set; }
    public RedisConfig RedisConfig { get; set; }
}