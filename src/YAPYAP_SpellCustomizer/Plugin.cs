using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using YAPYAP;

namespace SpellCustomizer;

[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; } = null!;
    //internal static Dictionary<ModLocalizedPhrase, ConfigEntry<string>> GeneratedEntries = [];
    internal static ConfigFile ModConfig { get; private set; } = null!;
    internal static ConfigEntry<bool> RemoveOrphans { get; private set; } = null!;

    private void Awake()
    {
        Log = Logger;
        Log.LogDebug($"{Name} startup...");
        Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
        Log.LogInfo($"Plugin {Name} is loaded!");
        ModConfig = Config;
        RemoveOrphans = Config.Bind("_Setup", "Remove Orphaned Entries", false, "When enabled, this will remove any inactive config entries after the next configuration generation in-game");
        Config.SettingChanged += OnSettingChanged;
    }

    private static void OnSettingChanged(object sender, SettingChangedEventArgs args)
    {
        if(args.ChangedSetting is ConfigEntry<string> stringEntry)
        {
            Localizer.UpdateEntry(stringEntry);
        }
    }

    

    //VoiceManager.GetLocalisationFilePath

    [HarmonyPatch(typeof(VoiceManager), nameof(VoiceManager.LoadLocalisationData))]
    public class VoskSpeechStart
    {
        public static VoiceManager Instance { get; private set; } = null!;
        public static void Postfix(VoiceManager __instance)
        {
            string path = Path.Combine(VoiceManager.GetLocalisationDirectory(), "keys.txt");
            if (!File.Exists(path))
            {
                Log.LogError($"Unable to find keys file at path - {path}");
                return;
            }

            List<SystemLanguage> existingLocalizations = [];
            
            foreach (var item in __instance._voskTranslatorLookup)
            {
                existingLocalizations.Add(item.Key);
            }

            string[] keyLines = File.ReadAllLines(path);
            foreach(SystemLanguage lang in existingLocalizations)
            {
                ConfigEntry<bool> generateLanguageConfig = ModConfig.Bind("_Setup", $"Generate {lang} Config Section", false, $"Enable this to generate config items for the language - {lang}\nNOTE:Changing this setting requires a game restart.");
                if (!generateLanguageConfig.Value)
                    continue;

                foreach (string line in keyLines)
                {
                    Log.LogDebug($"Created config entries for {lang}");
                    if (!__instance._voskTranslatorLookup[lang]._commands.TryGetValue(line, out string[] value))
                    {
                        Log.LogDebug($"Skipping unexpected lin {line} in language - {lang}");
                        continue;
                    }

                    Localizer.SetEntry(ModConfig, lang, line, value);
                }
            }

            if (RemoveOrphans.Value)
            {
                PropertyInfo orphanedEntriesProp = ModConfig.GetType().GetProperty("OrphanedEntries", BindingFlags.NonPublic | BindingFlags.Instance);

                var orphanedEntries = (Dictionary<ConfigDefinition, string>)orphanedEntriesProp.GetValue(ModConfig, null);
                orphanedEntries.Clear(); // Clear orphaned entries (Unbinded/Abandoned entries)
                ModConfig.Save(); // Save the config file
            }
        }
            
    }
}
