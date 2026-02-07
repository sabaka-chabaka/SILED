using System;
using System.IO;
using System.Linq;
using LabApi.Features.Wrappers;
using LabApi.Loader;

namespace SILED.API.Features;

public static class Paths
{
    static Paths() => Reload();
        public static string AppData { get; } = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        public static string ManagedAssemblies { get; } = Path.Combine(Path.Combine(Environment.CurrentDirectory, "SCPSL_Data"), "Managed");

        public static string ServerConfig { get; } = FileManager.GetAppFolder(serverConfig: true);

        public static string Exiled { get; set; }

        public static string Plugins { get; set; }

        public static string Dependencies { get; set; }

        public static string Configs { get; set; }

        public static string IndividualConfigs { get; set; }

        public static string LoaderConfig { get; set; }

        public static string Config { get; set; }

        public static string BackupConfig { get; set; }

        public static string Translations { get; set; }

        public static string IndividualTranslations { get; set; }

        public static string BackupTranslations { get; set; }

        public static string Log { get; set; }

        public static void Reload(string rootDirectory = null)
        {
            rootDirectory ??= Path.Combine(AppData, "EXILED");

            Exiled = rootDirectory;
            Plugins = Path.Combine(Exiled, "Plugins");
            Dependencies = Path.Combine(Plugins, "dependencies");
            Configs = Path.Combine(Exiled, "Configs");
            IndividualConfigs = Path.Combine(Configs, "Plugins");
            LoaderConfig = LabApi.Loader.PluginLoader.EnabledPlugins.FirstOrDefault(x => x.Name == "Exiled Loader")?.GetConfigPath("Exiled Loader");
            Config = Path.Combine(Configs, $"{Server.Port}-config.yml");
            BackupConfig = Path.Combine(Configs, $"{Server.Port}-config.yml.old");
            IndividualTranslations = Path.Combine(Configs, "Translations");
            Translations = Path.Combine(Configs, $"{Server.Port}-translations.yml");
            BackupTranslations = Path.Combine(Configs, $"{Server.Port}-translations.yml.old");
            Log = Path.Combine(Exiled, $"{Server.Port}-RemoteAdminLog.txt");
        }

        public static string GetConfigPath(string pluginPrefix) => Path.Combine(IndividualConfigs, pluginPrefix, $"{Server.Port}.yml");

        public static string GetTranslationPath(string pluginPrefix) => Path.Combine(IndividualTranslations, pluginPrefix, $"{Server.Port}.yml");
}