using System.Collections.ObjectModel;
using Firework.Mobile.Models.Models.ConnectionsHistory;

namespace Firework.Mobile.Abstraction.Services;

public interface IConnectionHistoryService
{
    public ObservableCollection<HistoryItem> HistoryItems { get; }

    /// <summary>
    /// Добавляет хост в историю, а если запись с таким EndPoint уже есть,
    /// обновляет её и поднимает в начало списка.
    /// </summary>
    public void AddOrUpdate(string hostName, string endPoint);
}
