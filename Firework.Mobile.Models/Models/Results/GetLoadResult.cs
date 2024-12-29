using System.Text.Json.Serialization;

namespace Firework.Mobile.Models.Models.Results;

public class GetLoadResult
{
    public double Cpu { get; set; }
    public double Gpu { get; set; }
    public double Ram { get; set; }
}