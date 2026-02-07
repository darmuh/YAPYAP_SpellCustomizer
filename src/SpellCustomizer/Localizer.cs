using System;
using BepInEx.Configuration;
using UnityEngine;
using YapLocalizer;

namespace SpellCustomizer;

internal class Localizer
{
    internal static void SetEntry(ConfigFile ModConfig, SystemLanguage lang, string line, string[] value)
    {
        ConfigEntry<string> newEntry = ModConfig.Bind($"{lang}", line, value.PhraseToString());
        newEntry.Value = newEntry.Value.SafeCommandString();
        UpdateLocalization(newEntry.Definition.Key, newEntry.Value, lang);
    }

    internal static void UpdateEntry(ConfigEntry<string> stringEntry)
    {
        if (Enum.TryParse(stringEntry.Definition.Section, out SystemLanguage result))
        {
            ModLocalizedPhrase phrase = UpdateLocalization(stringEntry.Definition.Key, stringEntry.Value.SafeCommandString(), result);
            phrase.UpdateGameLocalization(result);
        }
    }

    private static ModLocalizedPhrase UpdateLocalization(string key, string value, SystemLanguage lang)
    {
        string[] phrase = value.StringToPhrase();
        if (ModLocalizedPhrase.TryGetExistingKey(key, out ModLocalizedPhrase existingPhrase))
        {
            //update modded phrase localization for this language
            existingPhrase.UpdateLocalization(lang, phrase);
        }
        else
        {
            //create new modded phrase
            existingPhrase = new(key, phrase);
            existingPhrase.UpdateLocalization(lang, phrase);
        }

        return existingPhrase;
    }
}
