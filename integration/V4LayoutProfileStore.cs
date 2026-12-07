using System.IO;
using System.Text.Json;

namespace IPhoneMirror.App.Services;

internal static class V4LayoutProfileStore
{
    private static readonly string DirectoryPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "iPhoneMirror", "V4Layouts");


    internal static void EnsureDefaultPubgProfile()
    {
        var path = GetPath("PUBG Mobile Layout");
        if (File.Exists(path)) return;

        Save(new V4LayoutProfileAdapter.Profile
        {
            Name = "PUBG Mobile Layout",
            Enabled = false,
            Bindings =
            [
                new() { VirtualKey = 0x20, Action = MappedTouchAction.Tap, X = .69, Y = .80 },
                new() { VirtualKey = 0x43, Action = MappedTouchAction.Tap, X = .58, Y = .78 },
                new() { VirtualKey = 0x5A, Action = MappedTouchAction.Tap, X = .49, Y = .80 },
                new() { VirtualKey = 0x52, Action = MappedTouchAction.Tap, X = .87, Y = .45 },
                new() { VirtualKey = 0x46, Action = MappedTouchAction.Tap, X = .78, Y = .57 },
                new() { VirtualKey = 0x09, Action = MappedTouchAction.Tap, X = .93, Y = .18 },
            ],
        });
    }

    internal static IReadOnlyList<string> ListNames()
    {
        if (!Directory.Exists(DirectoryPath)) return [];
        return Directory.EnumerateFiles(DirectoryPath, "*.json", SearchOption.TopDirectoryOnly)
            .Select(Path.GetFileNameWithoutExtension)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Cast<string>()
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .Take(100)
            .ToArray();
    }

    internal static void Save(V4LayoutProfileAdapter.Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var safeName = ValidateName(profile.Name);
        Directory.CreateDirectory(DirectoryPath);
        var path = Path.Combine(DirectoryPath, safeName + ".json");
        var json = V4LayoutProfileAdapter.Serialize(profile);
        var temp = path + ".tmp";
        File.WriteAllText(temp, json);
        File.Move(temp, path, true);
    }

    internal static V4LayoutProfileAdapter.Profile Load(string name)
    {
        var path = GetPath(name);
        var info = new FileInfo(path);
        if (!info.Exists || info.Length is <= 0 or > 1_048_576)
            throw new InvalidDataException("The selected layout file is missing or too large.");
        return V4LayoutProfileAdapter.Parse(File.ReadAllText(path));
    }

    internal static void Delete(string name)
    {
        var path = GetPath(name);
        if (File.Exists(path)) File.Delete(path);
    }

    private static string GetPath(string name) =>
        Path.Combine(DirectoryPath, ValidateName(name) + ".json");

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 48 ||
            name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            name.Contains('/') || name.Contains('\\') || name is "." or "..")
            throw new InvalidDataException("Layout name must be 1–48 valid filename characters.");
        return name.Trim();
    }
}
