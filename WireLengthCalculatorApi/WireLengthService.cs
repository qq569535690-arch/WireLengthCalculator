using WireLengthCalculator.Calculators;
using WireLengthCalculator.Models;
using WireLengthCalculatorApi.Models;

namespace WireLengthCalculatorApi.Services
{
    public class WireLengthService : IWireLengthService
    {
        private readonly IWireLengthCalculator _calculator;
        private readonly ILogger<WireLengthService> _logger;

        public WireLengthService(IWireLengthCalculator calculator, ILogger<WireLengthService> logger)
        {
            _calculator = calculator;
            _logger = logger;
        }

        public async Task<WireLengthResult> CalculateWireLengthAsync(InputData inputData)
        {
            try
            {
                _logger.LogInformation("开始计算线长，使用自动判断策略");

                var calculationResult = await _calculator.CalculateWireLengthsAsync(inputData);

                var result = new WireLengthResult
                {
                    IsSuccess = calculationResult.IsSuccess,
                    Connections = calculationResult.Connections,
                    Errors = calculationResult.Errors,
                    Statistics = calculationResult.Statistics
                };

                _logger.LogInformation("线长计算完成，成功: {Success}", result.IsSuccess);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "计算线长时发生异常");
                return new WireLengthResult
                {
                    IsSuccess = false,
                    Errors = new List<string> { ex.Message }
                };
            }
        }
    }
}