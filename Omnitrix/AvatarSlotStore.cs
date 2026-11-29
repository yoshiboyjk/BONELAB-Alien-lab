using System.Text.Json;
using MelonLoader;

namespace Omnitrix;

/// <summary>Persistent storage for the ten avatar selections.</summary>
public sealed class AvatarSlotStore
{
    public const int SlotCount = 10;
    private readonly string _filePath;
    private readonly string?[] _slots = new string?[SlotCount];

    public AvatarSlotStore()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BONELAB", "UserData", "Omnitrix");
        Directory.CreateDirectory(directory);
        _filePath = Path.Combine(directory, "slots.json");
        Load();
    }

    public string? Get(int oneBasedSlot)
    {
        ValidateSlot(oneBasedSlot);
        return _slots[oneBasedSlot - 1];
    }

    public void Set(int oneBasedSlot, string? avatarBarcode)
    {
        ValidateSlot(oneBasedSlot);
        _slots[oneBasedSlot - 1] = string.IsNullOrWhiteSpace(avatarBarcode) ? null : avatarBarcode.Trim();
        Save();
    }

    private void Load()
    {
        if (!File.Exists(_filePath)) return;
        try
        {
            var values = JsonSerializer.Deserialize<string?[]>(File.ReadAllText(_filePath));
            if (values is null) return;
            Array.Copy(values, _slots, Math.Min(values.Length, SlotCount));
        }
        catch (Exception ex)
        {
            MelonLogger.Warning($"Could not read Omnitrix slots; starting empty. {ex.Message}");
        }
    }

    private void Save()
    {
        try
        {
            File.WriteAllText(_filePath, JsonSerializer.Serialize(_slots, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            MelonLogger.Error($"Could not save Omnitrix slots: {ex}");
        }
    }

    private static void ValidateSlot(int slot)
    {
        if (slot < 1 || slot > SlotCount)
            throw new ArgumentOutOfRangeException(nameof(slot), $"Slot must be between 1 and {SlotCount}.");
    }
}
