using System.IO;
using System.Windows;
using IPhoneMirror.App.Services;

namespace IPhoneMirror.App.Windows;

public partial class KeyboardMappingWindow
{
    private void OnV4ProfilesLoaded(object sender, RoutedEventArgs e) => RefreshV4Profiles();

    private void RefreshV4Profiles(string? selectName = null)
    {
        if (V4ProfileList is null) return;
        var names = V4LayoutProfileStore.ListNames();
        V4ProfileList.ItemsSource = names;
        if (!string.IsNullOrWhiteSpace(selectName))
            V4ProfileList.SelectedItem = names.FirstOrDefault(n =>
                string.Equals(n, selectName, StringComparison.OrdinalIgnoreCase));
        if (V4ProfileList.SelectedItem is null && names.Count > 0)
            V4ProfileList.SelectedIndex = 0;
    }

    private void OnSaveV4ProfileClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var name = V4ProfileName.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                name = V4ProfileList.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidDataException("Enter a name for this layout first.");
            var profile = V4LayoutProfileAdapter.FromNativeSettings(_settings, name);
            V4LayoutProfileStore.Save(profile);
            V4ProfileName.Text = profile.Name;
            RefreshV4Profiles(profile.Name);
            ErrorText.Text = "Layout saved.";
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or
                                      System.Text.Json.JsonException or ArgumentException)
        {
            ErrorText.Text = error.Message;
        }
    }

    private void OnLoadV4ProfileClick(object sender, RoutedEventArgs e)
    {
        try
        {
            if (V4ProfileList.SelectedItem is not string name)
                throw new InvalidDataException("Choose a saved layout first.");
            var profile = V4LayoutProfileStore.Load(name);
            var error = Save(V4LayoutProfileAdapter.ToNativeSettings(profile), "profile_loaded");
            if (error is not null) throw new InvalidDataException(error);
            V4ProfileName.Text = profile.Name;
            ErrorText.Text = $"Layout '{profile.Name}' loaded.";
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or
                                      System.Text.Json.JsonException or ArgumentException)
        {
            ErrorText.Text = error.Message;
        }
    }

    private void OnDeleteV4ProfileClick(object sender, RoutedEventArgs e)
    {
        try
        {
            if (V4ProfileList.SelectedItem is not string name)
                throw new InvalidDataException("Choose a saved layout first.");
            if (!AppPromptWindow.ConfirmDestructive("Delete layout",
                    $"Delete the saved layout '{name}'?", "Delete", this)) return;
            V4LayoutProfileStore.Delete(name);
            V4ProfileName.Clear();
            RefreshV4Profiles();
            ErrorText.Text = "Saved layout deleted.";
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
        {
            ErrorText.Text = error.Message;
        }
    }
}
