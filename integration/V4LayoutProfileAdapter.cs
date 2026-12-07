using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace IPhoneMirror.App.Services;

/// <summary>
/// Converts V4 named layouts to the native keyboard-mapping settings model.
/// The native executor remains the sole owner of keyboard hooks and touch delivery.
/// </summary>
internal static class V4LayoutProfileAdapter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    internal sealed record Profile
    {
        public int SchemaVersion { get; init; } = 1;
        public string Name { get; init; } = "Custom";
        public bool Enabled { get; init; }
        public bool SuppressOriginalKey { get; init; }
        public List<Binding> Bindings { get; init; } = [];
    }

    internal sealed record Binding
    {
        public int VirtualKey { get; init; }
        public int ScanCode { get; init; }
        public bool Extended { get; init; }
        public string ActionName { get; init; } = "";
        public MappedTouchAction Action { get; init; }
        public bool Enabled { get; init; } = true;
        public double X { get; init; } = .5;
        public double Y { get; init; } = .5;
        public double EndX { get; init; } = .5;
        public double EndY { get; init; } = .75;
        public double Distance { get; init; } = .25;
        public int DurationMs { get; init; } = 400;
        public int IntervalMs { get; init; } = 100;
        public bool DeviceCoordinates { get; init; } = true;
    }

    internal static Profile Parse(string json)
    {
        var profile = JsonSerializer.Deserialize<Profile>(json, JsonOptions)
            ?? throw new JsonException("The V4 layout profile is empty.");
        ValidateProfile(profile);
        return profile;
    }

    internal static string Serialize(Profile profile)
    {
        ValidateProfile(profile);
        return JsonSerializer.Serialize(profile, JsonOptions);
    }

    internal static KeyboardMappingSettings ToNativeSettings(Profile profile)
    {
        ValidateProfile(profile);
        var settings = new KeyboardMappingSettings
        {
            SchemaVersion = 1,
            Enabled = profile.Enabled,
            SuppressOriginalKey = profile.SuppressOriginalKey,
            Mappings = profile.Bindings.Select(binding => new KeyboardMappingEntry
            {
                Key = new MappedKey(binding.VirtualKey, binding.ScanCode, binding.Extended),
                Action = binding.Action,
                Enabled = binding.Enabled,
                X = binding.X,
                Y = binding.Y,
                EndX = binding.EndX,
                EndY = binding.EndY,
                Distance = binding.Distance,
                Distance = binding.Distance,
                DurationMs = binding.DurationMs,
                IntervalMs = binding.IntervalMs,
                DeviceCoordinates = binding.DeviceCoordinates,
            }).ToList(),
        };

        foreach (var entry in settings.Mappings)
            if (entry.Validate() is { } error)
                throw new InvalidDataException($"Invalid V4 mapping: {error}");
        return settings;
    }

    internal static Profile FromNativeSettings(KeyboardMappingSettings settings, string name)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var profile = new Profile
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Custom" : name.Trim(),
            Enabled = settings.Enabled,
            SuppressOriginalKey = settings.SuppressOriginalKey,
            Bindings = settings.Mappings.Select(entry => new Binding
            {
                VirtualKey = entry.Key?.VirtualKey ?? 0,
                ScanCode = entry.Key?.ScanCode ?? 0,
                Extended = entry.Key?.Extended ?? false,
                Action = entry.Action,
                Enabled = entry.Enabled,
                X = entry.X,
                Y = entry.Y,
                EndX = entry.EndX,
                EndY = entry.EndY,
                Distance = entry.Distance,
                DurationMs = entry.DurationMs,
                IntervalMs = entry.IntervalMs,
                DeviceCoordinates = entry.DeviceCoordinates,
            }).ToList(),
        };
        ValidateProfile(profile);
        return profile;
    }

    private static void ValidateProfile(Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        if (profile.SchemaVersion != 1)
            throw new InvalidDataException("Unsupported V4 layout schema version.");
        if (string.IsNullOrWhiteSpace(profile.Name) || profile.Name.Length > 64)
            throw new InvalidDataException("Layout name must contain 1–64 characters.");
        if (profile.Bindings is null || profile.Bindings.Count > 256)
            throw new InvalidDataException("A layout may contain at most 256 bindings.");

        var physicalKeys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var binding in profile.Bindings)
        {
            var key = new MappedKey(binding.VirtualKey, binding.ScanCode, binding.Extended);
            if (key.Validate() is not null)
                throw new InvalidDataException("A layout contains an unsupported physical key.");
            var identity = binding.ScanCode != 0
                ? $"{binding.ScanCode}:{binding.Extended}"
                : $"{binding.VirtualKey}:{binding.Extended}";
            if (!physicalKeys.Add(identity))
                throw new InvalidDataException("A layout cannot bind the same physical key twice.");
            var entry = new KeyboardMappingEntry
            {
                Key = key,
                Action = binding.Action,
                Enabled = binding.Enabled,
                X = binding.X,
                Y = binding.Y,
                EndX = binding.EndX,
                EndY = binding.EndY,
                DurationMs = binding.DurationMs,
                IntervalMs = binding.IntervalMs,
                DeviceCoordinates = binding.DeviceCoordinates,
            };
            if (entry.Validate() is { } error)
                throw new InvalidDataException($"Invalid V4 binding: {error}");
            if (binding.ActionName?.Length > 80)
                throw new InvalidDataException("Action labels must be 80 characters or fewer.");
        }
    }
}
