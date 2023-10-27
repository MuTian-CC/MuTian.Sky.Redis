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
        #region Hash
        /// <summary>
        /// 添加
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="dataKey">元素的键</param>
        /// <param name="t">实体</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public bool HashSet<T>(string key, string dataKey, T t, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).HashSet(key, dataKey, ConvertJson(t));
        }

        /// <summary>
        /// 获取特定
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="dataKey">元素的键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public T HashGet<T>(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default)
        {

            string value = Manager.GetDatabase(GetOperationDB(db)).HashGet(key, dataKey);
            return ConvertObj<T>(value);
        }

        /// <summary>
        /// 批量获取
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="dataKeys">元素的键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public List<T> HashGet<T>(string key, RedisValue[] dataKeys, RedisDBEnum db = RedisDBEnum.Default)
        {

            var value = Manager.GetDatabase(GetOperationDB(db)).HashGet(key, dataKeys);
            return ConvetList<T>(value);
        }

        /// <summary>
        /// 获取所有
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public HashEntry[] HashGetAll<T>(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).HashGetAll(key);
        }

        /// <summary>
        /// 删除特定
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="dataKey">元素的键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public bool HashDelete(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).HashDelete(key, dataKey);
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="dataKeys">元素的键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long HashDelete(string key, List<RedisValue> dataKeys, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).HashDelete(key, dataKeys.ToArray());
        }

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="dataKey">元素的键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public bool HashExists(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).HashExists(key, dataKey);
        }
        #endregion

        #region Hash Async
        /// <summary>
        /// 添加
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="dataKey">元素的键</param>
        /// <param name="t">实体</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<bool> HashSetAsync<T>(string key, string dataKey, T t, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).HashSetAsync(key, dataKey, ConvertJson(t));
        }

        /// <summary>
        /// 获取特定
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="dataKey">元素的键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<T> HashGetAsync<T>(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default)
        {

            string value = await Manager.GetDatabase(GetOperationDB(db)).HashGetAsync(key, dataKey);
            return ConvertObj<T>(value);
        }

        /// <summary>
        /// 批量获取
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="dataKeys">元素的键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<List<T>> HashGetAsync<T>(string key, RedisValue[] dataKeys, RedisDBEnum db = RedisDBEnum.Default)
        {

            var value = await Manager.GetDatabase(GetOperationDB(db)).HashGetAsync(key, dataKeys);
            return ConvetList<T>(value);
        }

        /// <summary>
        /// 获取所有
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<HashEntry[]> HashGetAllAsync<T>(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).HashGetAllAsync(key);
        }

        /// <summary>
        /// 删除特定
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="dataKey">元素的键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<bool> HashDeleteAsync(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).HashDeleteAsync(key, dataKey);
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="dataKeys">元素的键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> HashDeleteAsync(string key, List<RedisValue> dataKeys, RedisDBEnum db = RedisDBEnum.Default)
        {
            return await Manager.GetDatabase(GetOperationDB(db)).HashDeleteAsync(key, dataKeys.ToArray());
        }

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="dataKey">元素的键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<bool> HashExistsAsync(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default)
        {
            return await Manager.GetDatabase(GetOperationDB(db)).HashExistsAsync(key, dataKey);
        }
        #endregion
    }
}
