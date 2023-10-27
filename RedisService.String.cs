using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MuTian.Sky.Redis.Enum.RedisEnum;

namespace MuTian.Sky.Redis
{
    public partial class RedisService
    {
        #region String
        /// <summary>
        /// 添加单个
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="expireSecond">过期时间，单位：秒，-1表示不过期</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public bool StringSet(string key, string value, int expireSecond = 600, RedisDBEnum db = RedisDBEnum.Default)
        {
            if (expireSecond == -1)
            {
                return Manager.GetDatabase(GetOperationDB(db)).StringSet(key, value);
            }
            else
            {
                return Manager.GetDatabase(GetOperationDB(db)).StringSet(key, value, TimeSpan.FromSeconds(expireSecond));
            }
        }

        /// <summary>
        /// 批量添加
        /// </summary>
        /// <param name="keysStr">键</param>
        /// <param name="valuesStr">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public bool StringSet(string[] keysStr, string[] valuesStr, RedisDBEnum db = RedisDBEnum.Default)
        {

            var count = keysStr.Length;
            var keyValuePair = new KeyValuePair<RedisKey, RedisValue>[count];
            for (int i = 0; i < count; i++)
            {
                keyValuePair[i] = new KeyValuePair<RedisKey, RedisValue>(keysStr[i], valuesStr[i]);
            }
            return Manager.GetDatabase(GetOperationDB(db)).StringSet(keyValuePair);
        }

        /// <summary>
        /// 添加对象
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="obj">值</param>
        /// <param name="expireSecond">过期时间，单位：秒，-1表示不过期</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public bool StringSet<T>(string key, T obj, int expireSecond = 600, RedisDBEnum db = RedisDBEnum.Default)
        {

            if (expireSecond == -1)
            {
                return Manager.GetDatabase(GetOperationDB(db)).StringSet(key, ConvertJson(obj));
            }
            else
            {
                return Manager.GetDatabase(GetOperationDB(db)).StringSet(key, ConvertJson(obj), TimeSpan.FromSeconds(expireSecond));
            }
        }

        /// <summary>
        /// 获取单个
        /// </summary>
        /// <param name="key">键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public string StringGet(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).StringGet(key);
        }

        /// <summary>
        /// 获取多个
        /// </summary>
        /// <param name="keys">键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<RedisValue[]> StringGet(List<string> keys, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).StringGetAsync(keys.Select(redisKey => (RedisKey)redisKey).ToArray());
        }

        /// <summary>
        /// 获取对象
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public T StringGet<T>(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            string value = Manager.GetDatabase(GetOperationDB(db)).StringGet(key);

            return ConvertObj<T>(value);
        }

        #endregion

        #region String Async
        /// <summary>
        /// 添加对象
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="obj">值</param>
        /// <param name="expireSecond">过期时间，单位：秒，-1表示不过期</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<bool> StringSetAsync<T>(string key, T obj, int expireSecond = 600, bool isSilding = false, RedisDBEnum db = RedisDBEnum.Default)
        {
            return await StringSetAsync(key, ConvertJson(obj), expireSecond, isSilding, db);
        }

        /// <summary>
        /// 添加单个
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="expireSecond">过期时间，单位：秒，-1表示不过期</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<bool> StringSetAsync(string key, string value, int expireSecond = 600, bool isSilding = false, RedisDBEnum db = RedisDBEnum.Default)
        {
            bool res;
            var dateNow = DateTime.Now;
            if (expireSecond == -1)
            {
                res = await Manager.GetDatabase(GetOperationDB(db)).StringSetAsync(key, value);
            }
            else
            {
                res = await Manager.GetDatabase(GetOperationDB(db)).StringSetAsync(key, value, TimeSpan.FromSeconds(expireSecond));
            }
            return res;
        }

        /// <summary>
        /// 批量添加
        /// </summary>
        /// <param name="keysStr">键</param>
        /// <param name="valuesStr">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<bool> StringSetAsync(string[] keysStr, string[] valuesStr, RedisDBEnum db = RedisDBEnum.Default)
        {
            var count = keysStr.Length;
            var keyValuePair = new KeyValuePair<RedisKey, RedisValue>[count];
            for (int i = 0; i < count; i++)
            {
                keyValuePair[i] = new KeyValuePair<RedisKey, RedisValue>(keysStr[i], valuesStr[i]);
            }
            return await Manager.GetDatabase(GetOperationDB(db)).StringSetAsync(keyValuePair);
        }



        /// <summary>
        /// 获取单个
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<string> StringGetAsync(string key, RedisDBEnum db = RedisDBEnum.Default)
        {
            var result = await Manager.GetDatabase(GetOperationDB(db)).StringGetAsync(key);
            return result;
        }



        /// <summary>
        /// 获取对象
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<T> StringGetAsync<T>(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            string value = await Manager.GetDatabase(GetOperationDB(db)).StringGetAsync(key);
            return ConvertObj<T>(value);
        }

        /// <summary>
        /// 获取多个
        /// </summary>
        /// <param name="keys">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<RedisValue[]> StringGetValuesAsync(List<string> keys, RedisDBEnum db = RedisDBEnum.Default)
        {
            return await Manager.GetDatabase(GetOperationDB(db)).StringGetAsync(keys.Select(redisKey => (RedisKey)redisKey).ToArray());
        }
        #endregion
    }
}
