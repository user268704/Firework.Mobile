using Firework.Mobile.Models.Dto;

namespace Firework.Mobile.Models.Models.Results;

public class InstructionResult
{
    public InstructionResult(string message)
    {
        Value = message;
    }

    public InstructionResult()
    {

    }

    public StatusCode Status { get; set; }
    public string Value { get; init; }
}