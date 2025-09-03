using Microsoft.Extensions.Logging;
using WireLengthCalculator.Models;

namespace WireLengthCalculator.Calculators
{
    /// <summary>
    /// 曼哈顿距离走线策略（当前默认策略）
    /// </summary>
    public class ManhattanWiringStrategy : IWiringStrategy
    {
        private readonly ILogger<ManhattanWiringStrategy> _logger;

        public ManhattanWiringStrategy(ILogger<ManhattanWiringStrategy> logger)
        {
            _logger = logger;
        }

        public double CalculatePathLength(
            (double X, double Y, double Z) sourcePoint,
            (double X, double Y, double Z) targetPoint,
            Element sourceElement,
            Element targetElement,
            Connection connection,
            ProjectConfig projectConfig,
            InputData inputData)
        {
            // 计算2D曼哈顿距离
            var dx = Math.Abs(targetPoint.X - sourcePoint.X);
            var dy = Math.Abs(targetPoint.Y - sourcePoint.Y);
            var distance2D = dx + dy;

            // 判断是否跨前后板
            double additionalDistance = 0;
            if (!AreComponentsOnSamePanel(sourcePoint, targetPoint, inputData, projectConfig))
            {
                additionalDistance = projectConfig.FrontBackDistance;
            }

            return distance2D + additionalDistance;
        }

        /// <summary>
        /// 判断元件是否在同一板上
        /// </summary>
        private bool AreComponentsOnSamePanel(
            (double X, double Y, double Z) source,
            (double X, double Y, double Z) target,
            InputData inputData,
            ProjectConfig config)
        {
            // 从输入数据中动态获取前后板坐标
            var (frontPanelX, frontPanelY) = GetPanelCoordinates(inputData, "2#柜前视板");
            var (backPanelX, backPanelY) = GetPanelCoordinates(inputData, "2#柜后视板");

            // 机柜尺寸的一半
            double halfWidth = config.InstallCabinetWidth / 2;
            double halfHeight = config.InstallCabinetHeight / 2;

            // 判断第一个元件在哪个板上
            bool isComponent1OnFrontPanel = IsOnPanel(source.X, source.Y, frontPanelX, frontPanelY, halfWidth, halfHeight);
            bool isComponent1OnBackPanel = IsOnPanel(source.X, source.Y, backPanelX, backPanelY, halfWidth, halfHeight);

            // 判断第二个元件在哪个板上
            bool isComponent2OnFrontPanel = IsOnPanel(target.X, target.Y, frontPanelX, frontPanelY, halfWidth, halfHeight);
            bool isComponent2OnBackPanel = IsOnPanel(target.X, target.Y, backPanelX, backPanelY, halfWidth, halfHeight);

            // 如果两个元件都在前板或都在后板，则在同一板上
            return (isComponent1OnFrontPanel && isComponent2OnFrontPanel) ||
                   (isComponent1OnBackPanel && isComponent2OnBackPanel);
        }

        /// <summary>
        /// 从位置数据中获取前后板坐标
        /// </summary>
        private (double x, double y) GetPanelCoordinates(InputData inputData, string panelName)
        {
            var panelData = inputData.PartsLocation.FirstOrDefault(p => p.Component == panelName);
            if (panelData != null)
            {
                return (panelData.CoordinateX, panelData.CoordinateY);
            }

            // 如果找不到，返回默认值并记录警告
            _logger.LogWarning("找不到面板坐标: {PanelName}", panelName);
            return (0, 0);
        }

        /// <summary>
        /// 判断元件是否在指定面板上
        /// </summary>
        private bool IsOnPanel(double x, double y, double panelCenterX, double panelCenterY, double halfWidth, double halfHeight)
        {
            return Math.Abs(x - panelCenterX) <= halfWidth && Math.Abs(y - panelCenterY) <= halfHeight;
        }
    }
}