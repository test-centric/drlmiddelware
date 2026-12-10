using System;
using System.IO;
using log4net.Config;

namespace DataLayer
{
    public static class LogFactory
    {
        public static void Configure()
        {

            XmlConfigurator.Configure(new FileInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log4net.config")));
//#if Dev
//            XmlConfigurator.Configure(new FileInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log4netdev.config")));
//#endif
//            #if Live
//            XmlConfigurator.Configure(new FileInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log4netlive.config")));
//#endif
        }
    }
}
