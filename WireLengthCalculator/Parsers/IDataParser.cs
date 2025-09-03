using WireLengthCalculator.Models;

namespace WireLengthCalculator.Parsers
{
    /// <summary>
    /// 数据解析器接口
    /// </summary>
    public interface IDataParser
    {
        /// <summary>
        /// 解析JSON文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>解析后的输入数据</returns>
        Task<InputData> ParseJsonFileAsync(string filePath);

        /// <summary>
        /// 解析JSON字符串
        /// </summary>
        /// <param name="jsonContent">JSON内容</param>
        /// <returns>解析后的输入数据</returns>
        InputData ParseJsonString(string jsonContent);

        /// <summary>
        /// 验证输入数据
        /// </summary>
        /// <param name="inputData">输入数据</param>
        /// <returns>验证结果</returns>
        ValidationResult ValidateInputData(InputData inputData);
    }

    /// <summary>
    /// 验证结果
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
    }
}