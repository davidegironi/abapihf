#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Configuration;
using System.Linq;
using System.Reflection;

namespace AB.API.HF
{
    public abstract class ABAPIAppConfig : IDisposable
    {
        public static ABAPIAppConfig Change(string path)
        {
            return new ChangeAppConfig(path);
        }

        /// <summary>
        /// Change the WebConfig on DEBUG to bin\Web.config
        /// </summary>
        public static void ChangeWebConfigOnDebug()
        {
#if DEBUG
            ABAPIAppConfig.Change("bin\\Web.config");
#endif
        }

        /// <summary>
        /// Dispose
        /// </summary>
        public abstract void Dispose();

        /// <summary>
        /// Change AppConfig file
        /// </summary>
        private class ChangeAppConfig : ABAPIAppConfig
        {
            /// <summary>
            /// Record the old config file
            /// </summary>
            private readonly string _oldConfig = AppDomain.CurrentDomain.GetData("APP_CONFIG_FILE").ToString();

            /// <summary>
            /// Check disposed value
            /// </summary>
            private bool _disposedValue;

            /// <summary>
            /// Change the config file
            /// </summary>
            /// <param name="path"></param>
            public ChangeAppConfig(string path)
            {
                AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", path);
                ResetConfigMechanism();
            }

            /// <summary>
            /// Dispose me
            /// </summary>
            public override void Dispose()
            {
                if (!_disposedValue)
                {
                    AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", _oldConfig);
                    ResetConfigMechanism();
                    _disposedValue = true;
                }
                GC.SuppressFinalize(this);
            }

            /// <summary>
            /// Reload the config
            /// </summary>
            private static void ResetConfigMechanism()
            {
                typeof(ConfigurationManager).GetField("s_initState", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, 0);
                typeof(ConfigurationManager).GetField("s_configSystem", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, null);
                typeof(ConfigurationManager).Assembly.GetTypes().Where(x => x.FullName == "System.Configuration.ClientConfigPaths").First().GetField("s_current", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, null);
            }
        }
    }
}
