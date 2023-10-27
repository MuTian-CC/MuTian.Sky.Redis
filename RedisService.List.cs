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
        #region List
        /// <summary>
        /// 获取
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="start">索引开始</param>
        /// <param name="stop">索引结束</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public List<T> ListRange<T>(string key, long start = 0, long stop = -1, RedisDBEnum db = RedisDBEnum.Default)
        {

            var value = Manager.GetDatabase(GetOperationDB(db)).ListRange(key, start, stop);
            return ConvetList<T>(value);
        }

        /// <summary>
        /// 获取指定
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="index">索引</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public T ListGetByIndex<T>(string key, long index, RedisDBEnum db = RedisDBEnum.Default)
        {

            var value = Manager.GetDatabase(GetOperationDB(db)).ListGetByIndex(key, index);
            return ConvertObj<T>(value);
        }

        /// <summary>
        /// 替换指定
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="index">索引</param>
        /// <param name="value">值</param>

        /// <param name="db">库，默认读取配置文件</param>
        public void ListSetByIndex<T>(string key, long index, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            Manager.GetDatabase(GetOperationDB(db)).ListSetByIndex(key, index, ConvertJson(value));
        }

        /// <summary>
        /// 删除指定
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="count">count > 0: Remove elements equal to value moving from head to tail.count 小于 0: Remove elements equal to value moving from tail to head.count = 0: Remove all elements equal to value.</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long ListRemove<T>(string key, T value, long count = 0, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).ListRemove(key, ConvertJson(value), count);
        }

        /// <summary>
        /// 指定位置之后插入
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="pivot">位置</param>
        /// <param name="value">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long ListInsertAfter<T>(string key, T pivot, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).ListInsertAfter(key, ConvertJson(pivot), ConvertJson(value));
        }

        /// <summary>
        /// 指定位置之前插入
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="pivot">位置</param>
        /// <param name="value">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long ListInsertBefore<T>(string key, T pivot, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).ListInsertBefore(key, ConvertJson(pivot), ConvertJson(value));
        }

        /// <summary>
        /// 入栈（后插入的在List前面）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="value">值</param>

        /// <param name="db">库，默认读取配置文件</param>
        public long ListLeftPush<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).ListLeftPush(key, ConvertJson(value));
        }

        /// <summary>
        /// 批量入栈（后插入的在List前面）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="values">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long ListLeftPush<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default)
        {

            var redisValues = values.Select(m => (RedisValue)ConvertJson(m)).ToArray();
            return Manager.GetDatabase(GetOperationDB(db)).ListLeftPush(key, redisValues);
        }

        /// <summary>
        /// 出栈（删除最前面的一个元素并返回）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public T ListLeftPop<T>(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            var value = Manager.GetDatabase(GetOperationDB(db)).ListLeftPop(key);
            return ConvertObj<T>(value);
        }

        /// <summary>
        /// 入队（后插入的在List后面）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        public long ListRightPush<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).ListRightPush(key, ConvertJson(value));
        }

        /// <summary>
        /// 批量入队（后插入的在List后面）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="values">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long ListRightPush<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default)
        {

            var redisValues = values.Select(m => (RedisValue)ConvertJson(m)).ToArray();
            return Manager.GetDatabase(GetOperationDB(db)).ListRightPush(key, redisValues);
        }

        /// <summary>
        /// 出队（删除最后面的一个元素并返回）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public T ListRightPop<T>(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            var value = Manager.GetDatabase(GetOperationDB(db)).ListRightPop(key);
            return ConvertObj<T>(value);
        }

        /// <summary>
        /// 获取个数
        /// </summary>
        /// <param name="key">键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long ListLength(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            return Manager.GetDatabase(GetOperationDB(db)).ListLength(key);
        }
        #endregion

        #region List Async
        /// <summary>
        /// 获取
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="start">索引开始</param>
        /// <param name="stop">索引结束</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<List<T>> ListRangeAsync<T>(string key, long start = 0, long stop = -1, RedisDBEnum db = RedisDBEnum.Default)
        {

            var value = await Manager.GetDatabase(GetOperationDB(db)).ListRangeAsync(key, start, stop);
            return ConvetList<T>(value);
        }

        /// <summary>
        /// 获取指定
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="index">索引</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<T> ListGetByIndexAsync<T>(string key, long index, RedisDBEnum db = RedisDBEnum.Default)
        {

            var value = await Manager.GetDatabase(GetOperationDB(db)).ListGetByIndexAsync(key, index);
            return ConvertObj<T>(value);
        }

        /// <summary>
        /// 替换指定
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="index">索引</param>
        /// <param name="value">值</param>

        /// <param name="db">库，默认读取配置文件</param>
        public async Task ListSetByIndexAsync<T>(string key, long index, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            await Manager.GetDatabase(GetOperationDB(db)).ListSetByIndexAsync(key, index, ConvertJson(value));
        }

        /// <summary>
        /// 删除指定
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="count">count > 0: Remove elements equal to value moving from head to tail.count 小于 0: Remove elements equal to value moving from tail to head.count = 0: Remove all elements equal to value.</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> ListRemoveAsync<T>(string key, T value, long count = 0, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).ListRemoveAsync(key, ConvertJson(value), count);
        }

        /// <summary>
        /// 指定位置之后插入
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="pivot">位置</param>
        /// <param name="value">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> ListInsertAfterAsync<T>(string key, T pivot, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).ListInsertAfterAsync(key, ConvertJson(pivot), ConvertJson(value));
        }

        /// <summary>
        /// 指定位置之前插入
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="pivot">位置</param>
        /// <param name="value">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> ListInsertBeforeAsync<T>(string key, T pivot, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).ListInsertBeforeAsync(key, ConvertJson(pivot), ConvertJson(value));
        }

        /// <summary>
        /// 入栈（后插入的在List前面）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="value">值</param>

        /// <param name="db">库，默认读取配置文件</param>
        public async Task<long> ListLeftPushAsync<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).ListLeftPushAsync(key, ConvertJson(value));
        }

        /// <summary>
        /// 批量入栈（后插入的在List前面）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="values">值</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> ListLeftPushAsync<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default)
        {

            var redisValues = values.Select(m => (RedisValue)ConvertJson(m)).ToArray();
            return await Manager.GetDatabase(GetOperationDB(db)).ListLeftPushAsync(key, redisValues);
        }

        /// <summary>
        /// 出栈（删除最前面的一个元素并返回）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<T> ListLeftPopAsync<T>(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            var value = await Manager.GetDatabase(GetOperationDB(db)).ListLeftPopAsync(key);
            return ConvertObj<T>(value);
        }

        /// <summary>
        /// 入队（后插入的在List后面）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="value">值</param>

        /// <param name="db">库，默认读取配置文件</param>
        public async Task<long> ListRightPushAsync<T>(string key, T value, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).ListRightPushAsync(key, ConvertJson(value));
        }

        /// <summary>
        /// 批量入队（后插入的在List后面）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="values">值</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> ListRightPushAsync<T>(string key, List<T> values, RedisDBEnum db = RedisDBEnum.Default)
        {

            var redisValues = values.Select(m => (RedisValue)ConvertJson(m)).ToArray();
            return await Manager.GetDatabase(GetOperationDB(db)).ListRightPushAsync(key, redisValues);
        }

        /// <summary>
        /// 出队（删除最后面的一个元素并返回）
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="key">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<T> ListRightPopAsync<T>(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            var value = await Manager.GetDatabase(GetOperationDB(db)).ListRightPopAsync(key);
            return ConvertObj<T>(value);
        }

        /// <summary>
        /// 获取个数
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> ListLengthAsync(string key, RedisDBEnum db = RedisDBEnum.Default)
        {

            return await Manager.GetDatabase(GetOperationDB(db)).ListLengthAsync(key);
        }
        #endregion
    }
}
