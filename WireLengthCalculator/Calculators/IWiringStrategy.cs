using WireLengthCalculator.Models;

namespace WireLengthCalculator.Calculators
{
    /// <summary>
    /// 走线策略接口
    /// </summary>
    public interface IWiringStrategy
    {
        /// <summary>
        /// 计算走线路径长度
        /// </summary>
        /// <param name="sourcePoint">源连接点</param>
        /// <param name="targetPoint">目标连接点</param>
        /// <param name="sourceElement">源元件</param>
        /// <param name="targetElement">目标元件</param>
        /// <param name="connection">连接信息</param>
        /// <param name="projectConfig">项目配置</param>
        /// <param name="inputData">输入数据</param>
        /// <returns>路径长度</returns>
        double CalculatePathLength(
            (double X, double Y, double Z) sourcePoint,
            (double X, double Y, double Z) targetPoint,
            Element sourceElement,
            Element targetElement,
            Connection connection,
            ProjectConfig projectConfig,
            InputData inputData);
    }
}