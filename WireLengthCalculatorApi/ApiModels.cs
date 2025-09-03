using System.Text.Json.Serialization;
using WireLengthCalculator.Models;
using WireLengthCalculator.Calculators;

namespace WireLengthCalculatorApi.Models
{
    public class WireLengthRequest
    {
        [JsonPropertyName("inputData")]
        public InputData? InputData { get; set; }

        [JsonPropertyName("strategy")]
        public string Strategy { get; set; } = "manhattan";

        [JsonPropertyName("requestId")]
        public string? RequestId { get; set; }
    }

    public class WireLengthResult
    {
        [JsonPropertyName("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonPropertyName("Connections")]
        public List<Connection>? Connections { get; set; }

        [JsonPropertyName("errors")]
        public List<string>? Errors { get; set; }

        [JsonPropertyName("statistics")]
        public CalculationStatistics? Statistics { get; set; }
    }

    public class ApiResponse<T>
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("data")]
        public T? Data { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // 重命名方法以避免冲突
        public static ApiResponse<T> CreateSuccess(T data, string? message = null)
        {
            return new ApiResponse<T>
            {
                Success = true,  // 使用正确的属性名
                Data = data,
                Message = message ?? "操作成功"
            };
        }

        public static ApiResponse<T> CreateError(string message)
        {
            return new ApiResponse<T>
            {
                Success = false,  // 使用正确的属性名
                Message = message
            };
        }
    }
}