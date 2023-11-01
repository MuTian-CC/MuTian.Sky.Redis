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
        #region Key（通用）

        /// <summary>
        /// 模糊查询keys
        /// </summary>
        /// <param name="pattern"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        public List<RedisKey> GetKeys(string pattern, RedisDBEnum db = RedisDBEnum.Default)
        {
            var _server = Manager.GetServer(Manager.GetEndPoints()[0]);//默认一个服务器
            var keys = _server.Keys(GetOperationDB(db), pattern: pattern);//StackExchange.Redis 会根据redis版本决定用keys还是  
            return keys.ToList();
        }

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="key">键</param>

        /// <param name="db">库，默认读取配置文件</param>
        public bool KeyExists(string key, RedisDBEnum db = RedisDBEnum.Default)
        {
            try
            {

                return Manager.GetDatabase(GetOperationDB(db)).KeyExists(key);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 设置过期时间
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="expireSecond">过期时间，单位：秒，-1表示不过期</param>
        /// <param name="db">库，默认读取配置文件</param>
        public bool KeyExpire(string key, int expireSecond = 600, RedisDBEnum db = RedisDBEnum.Default)
        {
            try
            {
                if (expireSecond == -1)
                {
                    return Manager.GetDatabase(GetOperationDB(db)).KeyExpire(key, (TimeSpan?)null);
                }
                else
                {
                    return Manager.GetDatabase(GetOperationDB(db)).KeyExpire(key, DateTime.Now.AddSeconds(expireSecond));
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 修改键
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="newKey">新键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public bool KeyRename(string key, string newKey, RedisDBEnum db = RedisDBEnum.Default)
        {
            try
            {
                return Manager.GetDatabase(GetOperationDB(db)).KeyRename(key, newKey);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key">键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public bool KeyDelete(string key, RedisDBEnum db = RedisDBEnum.Default)
        {
            try
            {
                return Manager.GetDatabase(GetOperationDB(db)).KeyDelete(key);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="keys">键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public long KeyDelete(List<string> keys, RedisDBEnum db = RedisDBEnum.Default)
        {
            try
            {
                return Manager.GetDatabase(GetOperationDB(db)).KeyDelete(keys.Select(redisKey => (RedisKey)redisKey).ToArray());
            }
            catch (Exception)
            {
                return 0;
            }
        }



        #endregion

        #region Key操作 Async 

        /// <summary>
        /// 修改键
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="newKey">新键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<bool> KeyRenameAsync(string key, string newKey, RedisDBEnum db = RedisDBEnum.Default)
        {
            try
            {
                return await Manager.GetDatabase(GetOperationDB(db)).KeyRenameAsync(key, newKey);
            }
            catch (Exception)
            {
                return false;
            }
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key">键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<bool> KeyDeleteAsync(string key, RedisDBEnum db = RedisDBEnum.Default)
        {
            try
            {
                return await Manager.GetDatabase(GetOperationDB(db)).KeyDeleteAsync(key);
            }
            catch (Exception)
            {
                return false;
            }
        }


        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="keys">键</param>

        /// <param name="db">库，默认读取配置文件</param>
        /// <returns></returns>
        public async Task<long> KeyDeleteAsync(List<string> keys, RedisDBEnum db = RedisDBEnum.Default)
        {
            try
            {

                return await Manager.GetDatabase(GetOperationDB(db)).KeyDeleteAsync(keys.Select(redisKey => (RedisKey)redisKey).ToArray());
            }
            catch (Exception)
            {
                return 0;
            }
        }
        #endregion
    }
}
