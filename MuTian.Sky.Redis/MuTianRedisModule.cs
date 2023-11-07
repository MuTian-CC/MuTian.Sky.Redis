using Autofac;
using MuTian.Sky.Redis.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Redis
{
    public class MuTianRedisModule:Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<RedisService>().As<IRedisService>().SingleInstance().PropertiesAutowired();
        }
    }
}
