using LilAgents.Core;
using LilAgents.Windows.Themes;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LilAgents.Windows;

public class AppSettings
{
    public string BruceProvider { get; set; } = "Claude";
    public string JazzProvider { get; set; } = "Claude";
    public string BruceSize { get; set; } = "Large";
    public string JazzSize { get; set; } = "Large";
    public string ThemeName { get; set; } = "Peach";
    public int PinnedScreenIndex { get; set; } = -1;
    public bool HasCompletedOnboarding { get; set; } = false;

    [JsonIgnore]
    public AgentProviderKind BruceProviderKind
    {
        get => ParseProvider(BruceProvider);
        set => BruceProvider = value.ToString();
    }

    [JsonIgnore]
    public AgentProviderKind JazzProviderKind
    {
        get => ParseProvider(JazzProvider);
        set => JazzProvider = value.ToString();
    }

    [JsonIgnore]
    public CharacterSize BruceSizeEnum
    {
        get => ParseSize(BruceSize);
        set => BruceSize = value.ToString();
    }

    [JsonIgnore]
    public CharacterSize JazzSizeEnum
    {
        get => ParseSize(JazzSize);
        set => JazzSize = value.ToString();
    }

    [JsonIgnore]
    public PopoverTheme Theme
    {
        get => PopoverTheme.AllThemes.FirstOrDefault(t => t.Name == ThemeName) ?? PopoverTheme.Peach;
        set => ThemeName = value.Name;
    }

    private static AgentProviderKind ParseProvider(string s) =>
        Enum.TryParse<AgentProviderKind>(s, ignoreCase: true, out var v) ? v : AgentProviderKind.Claude;

    private static CharacterSize ParseSize(string s) =>
        Enum.TryParse<CharacterSize>(s, ignoreCase: true, out var v) ? v : CharacterSize.Large;

    // MARK: - Persistence

    private static readonly string SettingsPath = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "LilAgents", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (System.IO.File.Exists(SettingsPath))
            {
                var json = System.IO.File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<AppSettings>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new();
            }
        }
        catch { }
        return new();
    }

    public void Save()
    {
        try
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(SettingsPath)!);
            System.IO.File.WriteAllText(SettingsPath,
                JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }
}
