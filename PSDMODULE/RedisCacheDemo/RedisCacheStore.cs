using StackExchange.Redis;
namespace RedisCacheDemo
{
    public class RedisCacheStore
    {

        private string _Hostname = "localhost";
        private int _Port = 6379;
        public RedisCacheStore()
        {
            //Redis configuration of gcp set here like port and host//
            _Hostname = Environment.GetEnvironmentVariable("GCP_REDIS_HOSTNAME");
            _Port = Int32.Parse(Environment.GetEnvironmentVariable("GCP_REDIS_PORT"));
        }
        public string Get(string KeyName, string value)
        {
            //configuration settings and redis set method use to fetch the valuse in cache//


            ConfigurationOptions options = new ConfigurationOptions()
            {
                EndPoints = { { _Hostname, _Port } },
                AllowAdmin = true,
                ConnectTimeout = 5 * 1000,
                //AbortOnConnectFail = false,
                //ResponseTimeout = 60000,

            };

            using (var redis = ConnectionMultiplexer.Connect(options))
            {
                //connectionmultiplexer is used to store the redis//

                IDatabase db = redis.GetDatabase();
                if (db.KeyExists(KeyName))
                {
                    value = db.StringGet(KeyName);
                }
                else
                {
                    value = null;
                }
            }
            return value;
        }
       

        public bool DeleteKey(string key)
        {
            //delete key used to delete the key values frlm cache store//
            bool result;
            ConfigurationOptions options = new ConfigurationOptions()
            {
                EndPoints = { { _Hostname, _Port } },
                AllowAdmin = true,
                ConnectTimeout = 5 * 1000,
                //AbortOnConnectFail = false,
                //ResponseTimeout = 60000,

            };

            using (var redis = ConnectionMultiplexer.Connect(options))
            {
                IDatabase db = redis.GetDatabase();
                result = db.KeyDelete(key);
            }

            return result;
        }

        
        public bool Expire(string key)
        {
            //expiration of seted values here//
            bool result;
            ConfigurationOptions options = new ConfigurationOptions()
            {
                EndPoints = { { _Hostname, _Port } },
                AllowAdmin = true,
                ConnectTimeout = 5 * 1000,
                //AbortOnConnectFail = false,
                //ResponseTimeout = 60000,

            };

            using (var redis = ConnectionMultiplexer.Connect(options))
            {
                //connection with multiplexer

                IDatabase db = redis.GetDatabase();
                if (db.KeyExists(key))
                {
                    result = db.KeyExpire(key, DateTime.UtcNow.AddSeconds(3));
                }
                else
                {
                    result = false;
                }

            }

            return result;
        }
        

        public bool Set(string KeyName, string Value)
        {
            //set values in the redis using set function//

            bool result;

            RedisValue KeyValue = new RedisValue(Value);

            ConfigurationOptions options = new ConfigurationOptions()
            {
                EndPoints = { { _Hostname, _Port } },
                AllowAdmin = true,
                ConnectTimeout = 5 * 1000,
                AbortOnConnectFail = false,
                //ResponseTimeout = 60000,

            };

            using (var redis = ConnectionMultiplexer.Connect(options))
            {
                ///set values in the redis using set function//
                IDatabase db = redis.GetDatabase();

                result = db.StringSet(KeyName, KeyValue);
            }

            return result;


        }
        public class RedisRun
        {



            public static void Set(string key, string value)
            {
                //redis class is the class that can be implemented in base api to set the values //

                RedisCacheStore session = new RedisCacheStore();
                //51.38.74.188
                session.Set(key, value);



            }
            //Retrieves a value from the Redis cache using the specified key and value.
            public static string Get(String key, string value)
            {
                // Create a new instance of RedisCacheStore to interact with the Redis cache.
                RedisCacheStore session = new RedisCacheStore();

                // Retrieve the value from the cache using the provided key and fallback value.

                return session.Get(key, value);
            }
          
          
        }
    }
}

