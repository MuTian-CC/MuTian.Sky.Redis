using Microsoft.Extensions.Configuration;
using MuTian.Sky.Redis.Interfaces;
using StackExchange.Redis;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using static MuTian.Sky.Redis.Enum.RedisEnum;

namespace MuTian.Sky.Redis
{
    public partial class RedisService : IRedisService
    {
        /// <summary>
        /// 连接实例（单例）
        /// </summary>
        private ConnectionMultiplexer _redis;
        /// <summary>
        /// 连接锁
        /// </summary>
        static readonly object _locker = new object();

        private readonly IConfiguration _configuration;

        private RedisDBEnum _defaultRedisDBEnum;

        public RedisService(IConfiguration configuration)
        {
            _defaultRedisDBEnum = System.Enum.Parse<RedisDBEnum>(configuration["RedisOptions:Database"]);
            _configuration = configuration;
        }

        #region 单例模式
        private ConnectionMultiplexer Manager
        {
            get
            {
                if (_redis == null || !_redis.IsConnected)
                {
                    lock (_locker)
                    {
                        if (_redis == null || !_redis.IsConnected)
                        {
                            _redis = ConnectionMultiplexer.Connect(_configuration["RedisOptions:ConnectionString"]);
                        }
                    }
                }
                return _redis;
            }
        }
        #endregion

        #region 辅助方法
        /// <summary>
        /// 获取要操作的库
        /// </summary>
        /// <param name="db">库，0和-1都是第一个库，1是第二个库...</param>
        /// <returns></returns>
        private int GetOperationDB(RedisDBEnum db)
        {
            if (db == RedisDBEnum.Default)
            {
                return (int)_defaultRedisDBEnum;
            }
            return (int)db;
        }

        /// <summary>
        /// 字符串/对象转字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        private string ConvertJson<T>(T value)
        {
            string result = value is string ? value.ToString() : JsonSerializer.Serialize(value);
            return result;
        }

        /// <summary>
        /// 字符串转对象/字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        private T ConvertObj<T>(RedisValue value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return default;
            }
            else
            {
                if (typeof(T) == typeof(string))
                {
                    return (T)Convert.ChangeType(value.ToString(), typeof(T));
                }
                else
                {
                    return JsonSerializer.Deserialize<T>(value);
                }
            }
        }

        /// <summary>
        /// 批量转换对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="values"></param>
        /// <returns></returns>
        private List<T> ConvetList<T>(RedisValue[] values)
        {
            List<T> result = new List<T>();
            foreach (var item in values)
            {
                var model = ConvertObj<T>(item);
                if (model != null)
                    result.Add(model);
            }
            return result;
        }

        #endregion

        
    }
}
