using Autofac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MuTian.Sky.Core;
using MuTian.Sky.Core.Extensions;
using MuTian.Sky.Redis.Interfaces;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Redis.Test
{
    public class RedisServiceTest
    {
        public IContainer Container { get; set; }
        public IRedisService RedisService { get; set; }
        public RedisServiceTest()
        {
            ServiceCollection service = new ServiceCollection();
            var cfgBuild = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            IConfiguration configuration = cfgBuild.Build();
            ContainerBuilder containerBuilder = new ContainerBuilder();
            containerBuilder.RegisterInstance(configuration).As<IConfiguration>();
            containerBuilder.RegisterModule<MuTianAutomaticInjectionModule>();
            containerBuilder.RegisterModule<MuTianRedisModule>();
            this.Container = containerBuilder.Build();
            this.RedisService = Container.Resolve<IRedisService>();
        }

        [Fact]
        public async Task RedisStringOperate()
        {
            #region async
            bool setResult = await this.RedisService.StringSetAsync("aa", "bb");
            Assert.True(setResult);
            var aaVal = await this.RedisService.StringGetAsync("aa");
            Assert.True(aaVal == "bb");
            await this.RedisService.StringSetAsync("aa1", "bb2");
            var vals = await this.RedisService.StringGetValuesAsync(new List<string> { "aa", "aa1" });
            Assert.True(vals.Count() == 2);
            setResult = await this.RedisService.StringSetAsync("user1", new User { Id = 1, Name = "ww" });
            Assert.True(setResult);
            User user = await this.RedisService.StringGetAsync<User>("user1");
            Assert.NotNull(user);
            #endregion

            #region sync
            bool setResult2 = this.RedisService.StringSet("aa", "bb");
            Assert.True(setResult2);
            var aaVal2 = this.RedisService.StringGet("aa");
            Assert.True(aaVal2 == "bb");
            setResult2 = this.RedisService.StringSet("user1", new User { Id = 1, Name = "ww" });
            Assert.True(setResult2);
            User user2 = this.RedisService.StringGet<User>("user1");
            Assert.NotNull(user2);
            #endregion
        }

        [Fact]
        public async Task RedisHashOperate()
        {
            #region sync
            this.RedisService.HashSet("haa", "u1", "5");
            Assert.NotEmpty(this.RedisService.HashGet<string>("haa", "u1"));
            this.RedisService.HashSet("haa", "u2", new User { Id = 1, Name = "aa" });
            this.RedisService.HashSet("haa", "u3", new User { Id = 2, Name = "aa3" });
            var exist = this.RedisService.HashExists("haa", "u3");
            Assert.True(exist);
            User user1 = this.RedisService.HashGet<User>("haa", "u2");
            User user2 = this.RedisService.HashGet<User>("haa", "u3");
            Assert.NotNull(user1);
            Assert.NotNull(user2);

            List<User> users = this.RedisService.HashGet<User>("haa", new RedisValue[] { "u3", "u2" });
            Assert.True(users.Count == 2);

            HashEntry[] hashEntries = this.RedisService.HashGetAll<object>("haa");
            Assert.True(hashEntries.Length == 3);

            Assert.True(this.RedisService.HashDelete("haa", "u1"));
            Assert.True(this.RedisService.HashDelete("haa", "u2"));
            Assert.True(this.RedisService.HashDelete("haa", "u3"));
            #endregion

            #region async
            await this.RedisService.HashSetAsync("haa", "u1", "5");
            Assert.NotEmpty(await this.RedisService.HashGetAsync<string>("haa", "u1"));
            await this.RedisService.HashSetAsync("haa", "u2", new User { Id = 1, Name = "aa" });
            await this.RedisService.HashSetAsync("haa", "u3", new User { Id = 2, Name = "aa3" });
            exist = await this.RedisService.HashExistsAsync("haa", "u3");
            Assert.True(exist);
            user1 = await this.RedisService.HashGetAsync<User>("haa", "u2");
            user2 = await this.RedisService.HashGetAsync<User>("haa", "u3");
            Assert.NotNull(user1);
            Assert.NotNull(user2);

            users = await this.RedisService.HashGetAsync<User>("haa", new RedisValue[] { "u3", "u2" });
            Assert.True(users.Count == 2);
            hashEntries = await this.RedisService.HashGetAllAsync<object>("haa");
            Assert.True(hashEntries.Length == 3);

            Assert.True(this.RedisService.HashDelete("haa", "u1"));
            Assert.True(this.RedisService.HashDelete("haa", "u2"));
            Assert.True(this.RedisService.HashDelete("haa", "u3"));
            #endregion
        }


        [Fact]
        public async Task RedisListOperate()
        {
            #region sync
            this.RedisService.KeyDelete("l1");
            this.RedisService.ListLeftPush("l1", "aa1");
            this.RedisService.ListLeftPush("l1", "aa2");
            this.RedisService.ListLeftPush("l1", "aa3");
            this.RedisService.ListLeftPush("l1", "a2");
            long listLen = this.RedisService.ListLeftPush("l1", "a3");
            Assert.True(listLen == 5);
            string val = this.RedisService.ListLeftPop<string>("l1");
            Assert.Equal("a3", val);
            this.RedisService.ListRightPush("l1", "a4");
            val = this.RedisService.ListRightPop<string>("l1");
            Assert.Equal("a4", val);
            this.RedisService.ListSetByIndex("l1", 2, "ii3");
            val = this.RedisService.ListGetByIndex<string>("l1", 2);
            Assert.Equal("ii3", val);
            Assert.True(this.RedisService.ListInsertAfter("l1", "ii3", "ii4") > 0);
            Assert.True(this.RedisService.ListInsertBefore("l1", "ii4", "ii5") > 0);

            this.RedisService.KeyDelete("l1");
            this.RedisService.ListLeftPush("l1", "aa1");
            this.RedisService.ListLeftPush("l1", "aa1");
            this.RedisService.ListLeftPush("l1", "aa1");
            this.RedisService.ListLeftPush("l1", "aa1");
            this.RedisService.ListLeftPush("l1", "aa1");
            this.RedisService.ListLeftPush("l1", "aa1");
            this.RedisService.ListLeftPush("l1", "aa1");
            listLen = this.RedisService.ListLeftPush("l1", "aa11");
            Assert.Equal(listLen, this.RedisService.ListLength("l1"));
            this.RedisService.ListRemove("l1", "aa1", 3);
            var listLen2 = this.RedisService.ListLength("l1");
            Assert.Equal(listLen, listLen2 + 3);
            #endregion

            #region async
            this.RedisService.KeyDelete("l1");
            await this.RedisService.ListLeftPushAsync("l1", "aa1");
            await this.RedisService.ListLeftPushAsync("l1", "aa2");
            await this.RedisService.ListLeftPushAsync("l1", "aa3");
            await this.RedisService.ListLeftPushAsync("l1", "a2");
            listLen = await this.RedisService.ListLeftPushAsync("l1", "a3");
            Assert.True(listLen == 5);
            val = await this.RedisService.ListLeftPopAsync<string>("l1");
            Assert.Equal("a3", val);
            await this.RedisService.ListRightPushAsync("l1", "a4");
            val = await this.RedisService.ListRightPopAsync<string>("l1");
            Assert.Equal("a4", val);
            await this.RedisService.ListSetByIndexAsync("l1", 2, "ii3");
            val = await this.RedisService.ListGetByIndexAsync<string>("l1", 2);
            Assert.Equal("ii3", val);
            Assert.True(await this.RedisService.ListInsertAfterAsync("l1", "ii3", "ii4") > 0);
            Assert.True(await this.RedisService.ListInsertBeforeAsync("l1", "ii4", "ii5") > 0);

            await this.RedisService.KeyDeleteAsync("l1");
            await this.RedisService.ListLeftPushAsync("l1", "aa1");
            await this.RedisService.ListLeftPushAsync("l1", "aa1");
            await this.RedisService.ListLeftPushAsync("l1", "aa1");
            await this.RedisService.ListLeftPushAsync("l1", "aa1");
            await this.RedisService.ListLeftPushAsync("l1", "aa1");
            await this.RedisService.ListLeftPushAsync("l1", "aa1");
            await this.RedisService.ListLeftPushAsync("l1", "aa1");
            listLen = await this.RedisService.ListLeftPushAsync("l1", "aa11");
            Assert.Equal(listLen, await this.RedisService.ListLengthAsync("l1"));
            await this.RedisService.ListRemoveAsync("l1", "aa1", 3);
            listLen2 = await this.RedisService.ListLengthAsync("l1");
            Assert.Equal(listLen, listLen2 + 3);
            #endregion
        }

        [Fact]
        public async Task RedisKeyOperate()
        {
            #region sync
            var listKeys2 = this.RedisService.GetKeys("aa*");
            listKeys2.ForEach(c => this.RedisService.KeyDelete(c));
            await this.RedisService.StringSetAsync("aa", "123");
            await this.RedisService.StringSetAsync("aa2", "1234");
            await this.RedisService.StringSetAsync("aa3", "12345");
            Assert.True(this.RedisService.KeyExists("aa"));
            Assert.True(this.RedisService.KeyRename("aa", "bb"));
            Assert.True(this.RedisService.KeyDelete("bb"));
            #endregion

            #region async
            await this.RedisService.StringSetAsync("aa", "123");
            await this.RedisService.StringSetAsync("aa2", "1234");
            await this.RedisService.StringSetAsync("aa3", "12345");
            var listKeys = this.RedisService.GetKeys("aa*");
            Assert.True(listKeys.Count == 3);
            Assert.True(await this.RedisService.KeyRenameAsync("aa", "bb"));
            Assert.True(await this.RedisService.KeyDeleteAsync("bb"));
            Assert.True(await this.RedisService.KeyDeleteAsync(new List<string> { "aa2", "aa3" }) > 0);
            #endregion
        }

        [Fact]
        public async Task RedisZSetOperate()
        {
            #region sync
            this.RedisService.SortedSetAdd("sh1", "aa1", 32);
            this.RedisService.SortedSetAdd("sh1", "oi3", 95);
            this.RedisService.SortedSetAdd("sh1", "asd", 76);
            this.RedisService.SortedSetAdd("sh1", "22ff", 87);
            this.RedisService.SortedSetAdd("sh1", "klas", 65);
            this.RedisService.SortedSetAdd("sh1", "ggdf", 74);
            this.RedisService.SortedSetAdd("sh1", "ca2s", 56);

            List<string> vals = this.RedisService.SortedSetRangeByRank<string>("sh1");
            Assert.True(vals.First() == "aa1");
            vals = this.RedisService.SortedSetRangeByRank<string>("sh1", 0, -1, Order.Descending);
            Assert.True(vals.First() == "oi3");
            Assert.True(this.RedisService.SortedSetRemove("sh1", "aa1"));
            Assert.True(this.RedisService.SortedSetRemove("sh1", new List<string>() { "oi3", "asd" }) > 0);
            Assert.True(this.RedisService.SortedSetRemoveRangeByScore("sh1", 0, 74) > 0);
            Assert.True(this.RedisService.SortedSetLength("sh1") == 1);
            #endregion


            #region async
            await this.RedisService.SortedSetAddAsync("sh1", "aa1", 32);
            await this.RedisService.SortedSetAddAsync("sh1", "oi3", 95);
            await this.RedisService.SortedSetAddAsync("sh1", "asd", 76);
            await this.RedisService.SortedSetAddAsync("sh1", "22ff", 87);
            await this.RedisService.SortedSetAddAsync("sh1", "klas", 65);
            await this.RedisService.SortedSetAddAsync("sh1", "ggdf", 74);
            await this.RedisService.SortedSetAddAsync("sh1", "ca2s", 56);

            vals = await this.RedisService.SortedSetRangeByRankAsync<string>("sh1");
            Assert.True(vals.First() == "aa1");
            vals = await this.RedisService.SortedSetRangeByRankAsync<string>("sh1", 0, -1, Order.Descending);
            Assert.True(vals.First() == "oi3");
            Assert.True(await this.RedisService.SortedSetRemoveAsync("sh1", "aa1"));
            Assert.True(await this.RedisService.SortedSetRemoveAsync("sh1", new List<string>() { "oi3", "asd" }) > 0);
            Assert.True(await this.RedisService.SortedSetRemoveRangeByScoreAsync("sh1", 0, 74) > 0);
            Assert.True(await this.RedisService.SortedSetLengthAsync("sh1") == 1);
            #endregion
        }

        [Fact]
        public async Task RedisLockOperate()
        {
            #region sync
            bool result = this.RedisService.Lock("cc", 3);
            Assert.True(result);
            result = this.RedisService.Lock("cc", 3);
            Assert.False(result);
            Thread.Sleep(3000);
            Assert.True(this.RedisService.Lock("cc", 3));
            Assert.True(this.RedisService.UnLock("cc"));
            Assert.True(this.RedisService.Lock("cc", 3));
            Assert.True(this.RedisService.UnLock("cc"));
            #endregion

            #region async
            result = await this.RedisService.LockAsync("cc", 3);
            Assert.True(result);
            result = await this.RedisService.LockAsync("cc", 3);
            Assert.False(result);
            Thread.Sleep(3000);
            Assert.True(await this.RedisService.LockAsync("cc", 3));
            Assert.True(await this.RedisService.UnLockAsync("cc"));
            Assert.True(await this.RedisService.LockAsync("cc", 3));
            #endregion
        }
    }
}
