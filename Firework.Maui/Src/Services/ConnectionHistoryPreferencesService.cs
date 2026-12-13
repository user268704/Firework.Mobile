using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Text.Json;
using Firework.Maui.Settings;
using Firework.Mobile.Abstraction.Services;
using Firework.Mobile.Models.Models.ConnectionsHistory;

namespace Firework.Maui.Services;

public class ConnectionHistoryPreferencesService : IConnectionHistoryService, IDisposable
{
    public ConnectionHistoryPreferencesService()
    {
        HistoryItems = LoadHistoryFromPreferences();

        HistoryItems.CollectionChanged += UpdateHistoryInPreferences;
    }

    public ObservableCollection<HistoryItem> HistoryItems { get; }

    public void AddOrUpdate(string hostName, string endPoint)
    {
        if (string.IsNullOrEmpty(endPoint))
            return;

        // Коллекция привязана к UI, поэтому меняем её только в главном потоке
        MainThread.BeginInvokeOnMainThread(() =>
        {
            var existing = HistoryItems.FirstOrDefault(h => h.EndPoint == endPoint);

            if (existing != null)
                HistoryItems.Remove(existing);

            HistoryItems.Insert(0, new HistoryItem
            {
                Id = existing?.Id ?? Guid.NewGuid(),
                HostName = hostName,
                EndPoint = endPoint,
                DateLastConnected = DateTime.Now
            });
        });
    }

    private static ObservableCollection<HistoryItem> LoadHistoryFromPreferences()
    {
        var itemsJson = Preferences.Get(PreferencesDefault.HISTORY_CONNECTION, "");

        if (string.IsNullOrEmpty(itemsJson))
            return new();

        try
        {
            var result = JsonSerializer.Deserialize<List<HistoryItem>>(itemsJson);

            return new ObservableCollection<HistoryItem>(result ?? new List<HistoryItem>());
        }
        catch (JsonException)
        {
            // Повреждённая история не должна ронять приложение на старте
            Preferences.Remove(PreferencesDefault.HISTORY_CONNECTION);
            return new();
        }
    }

    private void UpdateHistoryInPreferences(object? sender, NotifyCollectionChangedEventArgs e)
    {
        string jsonHistory = JsonSerializer.Serialize(HistoryItems.ToList());

        Preferences.Set(PreferencesDefault.HISTORY_CONNECTION, jsonHistory);
    }

    public void Dispose()
    {
        HistoryItems.CollectionChanged -= UpdateHistoryInPreferences;
    }
}
