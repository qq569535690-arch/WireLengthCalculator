using Microsoft.AspNetCore.Mvc;
using WireLengthCalculator.Models;
using WireLengthCalculatorApi.Models;
using WireLengthCalculatorApi.Services;
using System.Diagnostics;

namespace WireLengthCalculatorApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class WireLengthController : ControllerBase
    {
        private readonly IWireLengthService _wireLengthService;
        private readonly ILogger<WireLengthController> _logger;

        public WireLengthController(IWireLengthService wireLengthService, ILogger<WireLengthController> logger)
        {
            _wireLengthService = wireLengthService;
            _logger = logger;
        }

        [HttpPost("calculate")]
        [RequestSizeLimit(100 * 1024 * 1024)] // 100MB
        public async Task<ActionResult<ApiResponse<WireLengthResult>>> CalculateWireLength([FromBody] InputData inputData)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation($"开始处理包含 {inputData?.Connections?.Count ?? 0} 个连接的请求");

            try
            {
                if (inputData == null)
                {
                    return BadRequest(ApiResponse<WireLengthResult>.CreateError("输入数据不能为空"));
                }

                var result = await _wireLengthService.CalculateWireLengthAsync(inputData);

                stopwatch.Stop();
                _logger.LogInformation($"请求处理完成，耗时: {stopwatch.ElapsedMilliseconds}ms");
                _logger.LogInformation("线长计算完成，成功: {Success}, 连接数: {Count}",
                    result.IsSuccess, result.Connections?.Count ?? 0);

                return Ok(ApiResponse<WireLengthResult>.CreateSuccess(result));
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "处理大文件请求时发生错误");
                return StatusCode(500, ApiResponse<WireLengthResult>.CreateError($"处理请求时发生内部错误: {ex.Message}"));
            }
        }

        [HttpGet("health")]
        public ActionResult<object> Health()
        {
            return Ok(new
            {
                Status = "Healthy",
                Service = "WireLengthCalculator",
                Version = "1.0.0",
                Timestamp = DateTime.UtcNow
            });
        }
    }
}