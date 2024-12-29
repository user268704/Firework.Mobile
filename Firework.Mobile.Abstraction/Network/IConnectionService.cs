using Firework.Mobile.Models.Models.Instructions;
using Firework.Mobile.Models.Models.Results;

namespace Firework.Mobile.Abstraction.Network;

public interface IConnectionService : IDisposable
{
    public bool IsConnected();
    public Task<List<InstructionResult>> SendCommandsAsync(List<InstructionInfo> commands);
    public List<InstructionResult> SendCommands(List<InstructionInfo> commands);
    public Task<List<InstructionResult>> SendCommandAsync(InstructionInfo command);
    public bool TryStartConnection();
    public void RestartConnection();
    public void ClearConnection();
}