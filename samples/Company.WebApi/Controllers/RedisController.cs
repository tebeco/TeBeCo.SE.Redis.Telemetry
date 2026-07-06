using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;

namespace Company.WebApi.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/1.0/redis")]
[AllowAnonymous]
public class RedisController(IDistributedCache distributedCache) : ControllerBase
{
    [HttpGet("{key}")]
    public async Task<Ok<string>> Get(string key)
        => TypedResults.Ok(await distributedCache.GetAsync<string>(key));

    [HttpGet("{key}/value/{value}")]
    public async Task<NoContent> Set(string key, string value)
    {
        await distributedCache.SetAsync(key, value, TimeSpan.FromSeconds(10));

        return TypedResults.NoContent();
    }
}
