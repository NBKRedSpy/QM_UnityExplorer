using HarmonyLib;
using MGSC;
using QM_UnityExplorer.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityExplorer;

namespace QM_UnityExplorer
{
    public static class Plugin
    {

        public static ConfigDirectories ConfigDirectories = new ConfigDirectories();

        public static ModConfig Config { get; private set; }

        public static Utility.Logger Logger = new();

        private static McmConfiguration McmConfiguration;

        private static ExplorerStandalone ExplorerStandalone;

        [ThreadStatic]
        private static bool _loggingExplorerMessage;


        [Hook(ModHookType.AfterBootstrap)]
        public static void AfterBootstrap(IModContext context)
        {
            Directory.CreateDirectory(ConfigDirectories.ModPersistenceFolder);

            Config = ModConfig.LoadConfig(ConfigDirectories.ConfigPath, Logger);

            McmConfiguration = new McmConfiguration(Config, Logger);
            McmConfiguration.TryConfigure();

            if(Config.Enabled)
            {
                if (ExplorerStandalone == null)
                {
                    UnityExplorer.ExplorerStandalone.OnLog -= LogExplorerMessage;
                    UnityExplorer.ExplorerStandalone.OnLog += LogExplorerMessage;
                    ExplorerStandalone = UnityExplorer.ExplorerStandalone.CreateInstance();
                }
            }
            
        }

        private static void LogExplorerMessage(string message, LogType logType)
        {
            if (_loggingExplorerMessage)
                return;

            try
            {
                _loggingExplorerMessage = true;
                switch (logType)
                {
                    case LogType.Warning:
                        Logger.LogWarning($"[UnityExplorer] {message}");
                        break;
                    case LogType.Error:
                    case LogType.Exception:
                    case LogType.Assert:
                        Logger.LogError($"[UnityExplorer] {message}");
                        break;
                    default:
                        Logger.Log($"[UnityExplorer] {message}");
                        break;
                }
            }
            finally
            {
                _loggingExplorerMessage = false;
            }
        }
     
    }
}
