using WireLengthCalculator.Models;
using WireLengthCalculatorApi.Models;

namespace WireLengthCalculatorApi.Services
{
    public interface IWireLengthService
    {
        Task<WireLengthResult> CalculateWireLengthAsync(InputData inputData);
    }
}