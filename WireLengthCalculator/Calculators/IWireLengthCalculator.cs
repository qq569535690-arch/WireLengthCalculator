using WireLengthCalculator.Models;

namespace WireLengthCalculator.Calculators
{
    /// <summary>
    /// 线长计算器接口
    /// </summary>
    public interface IWireLengthCalculator
    {
        /// <summary>
        /// 计算所有连接的线长
        /// </summary>
        /// <param name="inputData">输入数据</param>
        /// <returns>计算结果</returns>
        Task<CalculationResult> CalculateWireLengthsAsync(InputData inputData);
    }

    /// <summary>
    /// 计算结果
    /// </summary>
    public class CalculationResult
    {
        public bool IsSuccess { get; set; }
        public List<Connection> Connections { get; set; } = new();
        public List<string> Errors { get; set; } = new();
        public CalculationStatistics Statistics { get; set; } = new();
    }

    /// <summary>
    /// 计算统计信息
    /// </summary>
    public class CalculationStatistics
    {
        public int TotalConnections { get; set; }
        public int SuccessfulCalculations { get; set; }
        public int FailedCalculations { get; set; }
        public double TotalLength { get; set; }
        public double TotalWireLength { get; set; }
        public long CalculationTimeMs { get; set; }
        public DateTime CalculationTime { get; set; } = DateTime.Now;
    }
}