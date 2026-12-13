using Firework.Mobile.Models.Models.Instructions;
using Firework.Mobile.Models.Models.Results;

namespace Firework.Mobile.Abstraction.Network;

public interface IConnectionService : IDisposable
{
    public bool IsConnected();
    public Task<List<InstructionResult>> SendCommandsAsync(List<InstructionInfo> commands);
    public Task<List<InstructionResult>> SendCommandAsync(InstructionInfo command);

    /// <summary>
    /// Подключается к хосту (формат ip:port). Никогда не выбрасывает исключения,
    /// при любой ошибке возвращает false.
    /// </summary>
    public Task<bool> TryStartConnectionAsync(string host);

    public Task DisconnectAsync();
}
