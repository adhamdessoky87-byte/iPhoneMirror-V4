using System.IO;
using System.Windows;
using Microsoft.Win32;
using IPhoneMirror.App.Services;

namespace IPhoneMirror.App.Windows;

public partial class KeyboardMappingWindow
{
    private void OnImportV4LayoutClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Import V4 layout",
            Filter = "V4 layout (*.json)|*.json|JSON files (*.json)|*.json",
            CheckFileExists = true,
            Multiselect = false,
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var info = new FileInfo(dialog.FileName);
            if (info.Length is <= 0 or > 1_048_576)
                throw new InvalidDataException("The layout file must be between 1 byte and 1 MB.");
            var profile = V4LayoutProfileAdapter.Parse(File.ReadAllText(dialog.FileName));
            var next = V4LayoutProfileAdapter.ToNativeSettings(profile);
            var error = Save(next, "profile_imported");
            if (error is not null) throw new InvalidDataException(error);
            MessageBox.Show(this, $"Layout '{profile.Name}' imported successfully.",
                "V4 Layout", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or
                                      System.Text.Json.JsonException or InvalidDataException or ArgumentException)
        {
            ErrorText.Text = error.Message;
        }
    }

    private void OnExportV4LayoutClick(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Export V4 layout",
            Filter = "V4 layout (*.json)|*.json",
            DefaultExt = ".json",
            AddExtension = true,
            FileName = "Custom-layout.json",
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var profile = V4LayoutProfileAdapter.FromNativeSettings(_settings, "Custom");
            File.WriteAllText(dialog.FileName, V4LayoutProfileAdapter.Serialize(profile));
            ErrorText.Text = string.Empty;
            MessageBox.Show(this, "Layout exported successfully.",
                "V4 Layout", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or
                                      System.Text.Json.JsonException or InvalidDataException or ArgumentException)
        {
            ErrorText.Text = error.Message;
        }
    }
}
