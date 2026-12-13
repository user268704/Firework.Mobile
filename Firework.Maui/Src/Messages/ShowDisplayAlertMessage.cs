using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Firework.Maui.Messages;

/// <summary>
/// Просьба к странице показать диалог. Ответ — true, если нажата кнопка <see cref="Ok"/>.
/// </summary>
public class ShowDisplayAlertMessage : AsyncRequestMessage<bool>
{
    public string Message { get; set; }
    public string Title { get; set; }
    public string Ok { get; set; }
    public string Cancel { get; set; }
}
