namespace Company.Redis;

public class DistributedCacheOptions
{
    public const string SectionName = "RedisCache";

    public required string Prefix { get; set; } = "samples.";

    public required string ConnectionString { get; set; } = "";
}
