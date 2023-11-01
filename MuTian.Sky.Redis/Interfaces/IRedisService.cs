using MuTian.Sky.Core.Dependency;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MuTian.Sky.Redis.Enum.RedisEnum;

namespace MuTian.Sky.Redis.Interfaces
{
    /// <summary>
    /// 封装 Redis 相关操作的方法。
    /// </summary>
    public interface IRedisService : IDependencySingleton
    {
        List<RedisKey> GetKeys(string pattern, RedisDBEnum db = RedisDBEnum.Default);
        long HashDelete(string key, List<RedisValue> dataKeys, RedisDBEnum db = RedisDBEnum.Default);
        bool HashDelete(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> HashDeleteAsync(string key, List<RedisValue> dataKeys, RedisDBEnum db = RedisDBEnum.Default);
        Task<bool> HashDeleteAsync(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default);
        bool HashExists(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default);
        Task<bool> HashExistsAsync(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default);
        List<T> HashGet<T>(string key, RedisValue[] dataKeys, RedisDBEnum db = RedisDBEnum.Default);
        T HashGet<T>(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default);
        HashEntry[] HashGetAll<T>(string key, RedisDBEnum db = RedisDBEnum.Default);
        Task<HashEntry[]> HashGetAllAsync<T>(string key, RedisDBEnum db = RedisDBEnum.Default);
        Task<List<T>> HashGetAsync<T>(string key, RedisValue[] dataKeys, RedisDBEnum db = RedisDBEnum.Default);
        Task<T> HashGetAsync<T>(string key, string dataKey, RedisDBEnum db = RedisDBEnum.Default);
        bool HashSet<T>(string key, string dataKey, T t, RedisDBEnum db = RedisDBEnum.Default);
        Task<bool> HashSetAsync<T>(string key, string dataKey, T t, RedisDBEnum db = RedisDBEnum.Default);
        long KeyDelete(List<string> keys, RedisDBEnum db = RedisDBEnum.Default);
        bool KeyDelete(string key, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> KeyDeleteAsync(List<string> keys, RedisDBEnum db = RedisDBEnum.Default);
        Task<bool> KeyDeleteAsync(string key, RedisDBEnum db = RedisDBEnum.Default);
        bool KeyExists(string key, RedisDBEnum db = RedisDBEnum.Default);
        bool KeyExpire(string key, int expireSecond = 600, RedisDBEnum db = RedisDBEnum.Default);
        bool KeyRename(string key, string newKey, RedisDBEnum db = RedisDBEnum.Default);
        Task<bool> KeyRenameAsync(string key, string newKey, RedisDBEnum db = RedisDBEnum.Default);
        T ListGetByIndex<T>(string key, long index, RedisDBEnum db = RedisDBEnum.Default);
        Task<T> ListGetByIndexAsync<T>(string key, long index, RedisDBEnum db = RedisDBEnum.Default);
        long ListInsertAfter<T>(string key, T pivot, T value, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> ListInsertAfterAsync<T>(string key, T pivot, T value, RedisDBEnum db = RedisDBEnum.Default);
        long ListInsertBefore<T>(string key, T pivot, T value, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> ListInsertBeforeAsync<T>(string key, T pivot, T value, RedisDBEnum db = RedisDBEnum.Default);
        T ListLeftPop<T>(string key, RedisDBEnum db = RedisDBEnum.Default);
        Task<T> ListLeftPopAsync<T>(string key, RedisDBEnum db = RedisDBEnum.Default);
        long ListLeftPush<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default);
        long ListLeftPush<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> ListLeftPushAsync<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> ListLeftPushAsync<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default);
        long ListLength(string key, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> ListLengthAsync(string key, RedisDBEnum db = RedisDBEnum.Default);
        List<T> ListRange<T>(string key, long start = 0, long stop = -1, RedisDBEnum db = RedisDBEnum.Default);
        Task<List<T>> ListRangeAsync<T>(string key, long start = 0, long stop = -1, RedisDBEnum db = RedisDBEnum.Default);
        long ListRemove<T>(string key, T value, long count = 0, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> ListRemoveAsync<T>(string key, T value, long count = 0, RedisDBEnum db = RedisDBEnum.Default);
        T ListRightPop<T>(string key, RedisDBEnum db = RedisDBEnum.Default);
        Task<T> ListRightPopAsync<T>(string key, RedisDBEnum db = RedisDBEnum.Default);
        long ListRightPush<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default);
        long ListRightPush<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> ListRightPushAsync<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> ListRightPushAsync<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default);
        void ListSetByIndex<T>(string key, long index, T value, RedisDBEnum db = RedisDBEnum.Default);
        Task ListSetByIndexAsync<T>(string key, long index, T value, RedisDBEnum db = RedisDBEnum.Default);
        bool SortedSetAdd<T>(string key, T value, double score, RedisDBEnum db = RedisDBEnum.Default);
        Task<bool> SortedSetAddAsync<T>(string key, T value, double score, RedisDBEnum db = RedisDBEnum.Default);
        long SortedSetLength(string key, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> SortedSetLengthAsync(string key, RedisDBEnum db = RedisDBEnum.Default);
        List<T> SortedSetRangeByRank<T>(string key, long start = 0, long stop = -1, Order order = Order.Ascending, RedisDBEnum db = RedisDBEnum.Default);
        Task<List<T>> SortedSetRangeByRankAsync<T>(string key, long start = 0, long stop = -1, Order order = Order.Ascending, RedisDBEnum db = RedisDBEnum.Default);
        long SortedSetRemove<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default);
        bool SortedSetRemove<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> SortedSetRemoveAsync<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default);
        Task<bool> SortedSetRemoveAsync<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default);
        long SortedSetRemoveRangeByScore(string key, int start, int stop, RedisDBEnum db = RedisDBEnum.Default);
        Task<long> SortedSetRemoveRangeByScoreAsync(string key, int start, int stop, RedisDBEnum db = RedisDBEnum.Default);
        Task<RedisValue[]> StringGet(List<string> keys, RedisDBEnum db = RedisDBEnum.Default);
        string StringGet(string key, RedisDBEnum db = RedisDBEnum.Default);
        T StringGet<T>(string key, RedisDBEnum db = RedisDBEnum.Default);
        Task<string> StringGetAsync(string key, RedisDBEnum db = RedisDBEnum.Default);
        Task<T> StringGetAsync<T>(string key, RedisDBEnum db = RedisDBEnum.Default);
        Task<RedisValue[]> StringGetValuesAsync(List<string> keys, RedisDBEnum db = RedisDBEnum.Default);
        bool StringSet(string key, string value, int expireSecond = 600, RedisDBEnum db = RedisDBEnum.Default);
        bool StringSet(string[] keysStr, string[] valuesStr, RedisDBEnum db = RedisDBEnum.Default);
        bool StringSet<T>(string key, T obj, int expireSecond = 600, RedisDBEnum db = RedisDBEnum.Default);
        Task<bool> StringSetAsync(string key, string value, int expireSecond = 600, bool isSilding = false, RedisDBEnum db = RedisDBEnum.Default);
        Task<bool> StringSetAsync(string[] keysStr, string[] valuesStr, RedisDBEnum db = RedisDBEnum.Default);
        Task<bool> StringSetAsync<T>(string key, T obj, int expireSecond = 600, bool isSilding = false, RedisDBEnum db = RedisDBEnum.Default);

        #region 分布式锁...

        /// <summary>
        /// 获取锁。
        /// </summary>
        /// <param name="key">锁名称。</param>
        /// <param name="seconds">过期时间（秒）。</param>
        /// <returns>是否已锁。</returns>
        bool Lock(string key, int seconds, RedisDBEnum db = RedisDBEnum.Default);

        /// <summary>
        /// 释放锁。
        /// </summary>
        /// <param name="key">锁名称。</param>
        /// <returns>是否成功。</returns>
        bool UnLock(string key, RedisDBEnum db = RedisDBEnum.Default);

        /// <summary>
        /// 异步获取锁。
        /// </summary>
        /// <param name="key">锁名称。</param>
        /// <param name="seconds">过期时间（秒）。</param>
        /// <returns>是否成功。</returns>
        Task<bool> LockAsync(string key, int seconds, RedisDBEnum db = RedisDBEnum.Default);

        /// <summary>
        /// 异步释放锁。
        /// </summary>
        /// <param name="key">锁名称。</param>
        /// <returns>是否成功。</returns>
        Task<bool> UnLockAsync(string key, RedisDBEnum db = RedisDBEnum.Default);

        #endregion

    }
}
