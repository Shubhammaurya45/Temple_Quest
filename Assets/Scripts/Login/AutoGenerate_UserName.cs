using System.Collections.Generic;
using UnityEngine;

public static class AutoGenerate_UserName
{
    private static readonly List<string> adjectives = new List<string>
    {
        "Swift", "Brave", "Dark", "Iron", "Silent",
        "Wild", "Frost", "Storm", "Shadow", "Blazing",
        "Crimson", "Golden", "Ancient", "Mighty", "Stealth",
        "Rogue", "Chaos", "Neon", "Phantom", "Venom"
    };

    private static readonly List<string> nouns = new List<string>
    {
        "Wolf", "Eagle", "Dragon", "Knight", "Warrior",
        "Hunter", "Blade", "Titan", "Ghost", "Phoenix",
        "Viper", "Hawk", "Bear", "Raven", "Lynx",
        "Cobra", "Fox", "Panther", "Falcon", "Scorpion"
    };

    // Format: SwiftWolf#4821
    public static string Generate()
    {
        string adj = adjectives[Random.Range(0, adjectives.Count)];
        string noun = nouns[Random.Range(0, nouns.Count)];
        int tag = Random.Range(1000, 9999);

        return $"{adj}{noun}#{tag}";
    }

    // Format: Guest_7364920 (fully random fallback)
    public static string GenerateFallback()
    {
        return "Guest_" + Random.Range(1000000, 9999999).ToString();
    }
}
