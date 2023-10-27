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
        #region Zset
        /// <summary>
        /// 添加
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="score">排序列</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public bool SortedSetAdd<T>(string key, T value, double score, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).SortedSetAdd(key, ConvertJson(value), score);
        }

        /// <summary>
        /// 获取
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="start">索引开始</param>
        /// <param name="stop">索引结束</param>
        /// <param name="order">排序方式</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public List<T> SortedSetRangeByRank<T>(string key, long start = 0, long stop = -1, Order order = Order.Ascending, RedisDBEnum db = RedisDBEnum.Default)
        {

            var values = Manager.GetDatabase(GetOperationDB(db)).SortedSetRangeByRank(key, start, stop, order);
            return ConvetList<T>(values);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public bool SortedSetRemove<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).SortedSetRemove(key, ConvertJson(value));
        }

        /// <summary>
        /// 批量删除（根据对象）
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="values">对象</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long SortedSetRemove<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default)
        {

            var redisValues = values.Select(m => (RedisValue)ConvertJson(m)).ToArray();
            return Manager.GetDatabase(GetOperationDB(db)).SortedSetRemove(key, redisValues);
        }

        /// <summary>
        /// 批量删除（根据score删除）
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="start">开始</param>
        /// <param name="stop">结束</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long SortedSetRemoveRangeByScore(string key, int start, int stop, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).SortedSetRemoveRangeByScore(key, start, stop);
        }

        /// <summary>
        /// 获取总数
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long SortedSetLength(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).SortedSetLength(key);
        }
        #endregion

        #region Zset Async
        /// <summary>
        /// 添加
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="score">排序列</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<bool> SortedSetAddAsync<T>(string key, T value, double score, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).SortedSetAddAsync(key, ConvertJson(value), score);
        }

        /// <summary>
        /// 获取
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="start">索引开始</param>
        /// <param name="stop">索引结束</param>
        /// <param name="order">排序方式</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<List<T>> SortedSetRangeByRankAsync<T>(string key, long start = 0, long stop = -1, Order order = Order.Ascending, RedisDBEnum db = RedisDBEnum.Default)
        {

            var values = await Manager.GetDatabase(GetOperationDB(db)).SortedSetRangeByRankAsync(key, start, stop, order);
            return ConvetList<T>(values);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<bool> SortedSetRemoveAsync<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).SortedSetRemoveAsync(key, ConvertJson(value));
        }

        /// <summary>
        /// 批量删除（根据对象）
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="values">对象</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> SortedSetRemoveAsync<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default)
        {

            var redisValues = values.Select(m => (RedisValue)ConvertJson(m)).ToArray();
            return await Manager.GetDatabase(GetOperationDB(db)).SortedSetRemoveAsync(key, redisValues);
        }

        /// <summary>
        /// 批量删除（根据score删除）
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="start">开始</param>
        /// <param name="stop">结束</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> SortedSetRemoveRangeByScoreAsync(string key, int start, int stop, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).SortedSetRemoveRangeByScoreAsync(key, start, stop);
        }


        /// <summary>
        /// Async 获取总数
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> SortedSetLengthAsync(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).SortedSetLengthAsync(key);
        }
        #endregion
    }
}
