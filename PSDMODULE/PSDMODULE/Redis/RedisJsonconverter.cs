using System.Text.Json;
using static RedisCacheDemo.RedisCacheStore;

namespace PSDMODULE.Redis
{
    public class RedisJsonconverter
    {
        public static void RedisCacheSet(string key, Redis.CacheData value)
        {
            //setting value to redis

            RedisRun.Set(key, JsonSerializer.Serialize<CacheData>(value));
        }
        public static CacheData RedisCacheGet(string key, string value)
        {
            //get the value from redis

            return JsonSerializer.Deserialize<CacheData>(RedisRun.Get(key, value));
        }
    }
}
