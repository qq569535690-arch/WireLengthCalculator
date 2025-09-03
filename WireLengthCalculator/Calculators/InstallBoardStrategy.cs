using Microsoft.Extensions.Logging;
using WireLengthCalculator.Models;

namespace WireLengthCalculator.Calculators
{
    /// <summary>
    /// 安装板策略 - 基于实际安装板区域的线长计算
    /// </summary>
    public class InstallBoardStrategy : IWiringStrategy
    {
        private readonly ILogger<InstallBoardStrategy> _logger;

        public InstallBoardStrategy(ILogger<InstallBoardStrategy> logger)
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
            // 使用传入的坐标点参数

            // 获取安装板信息
            var frontPanel = GetPanelInfo(inputData, "2#柜前视板");
            var backPanel = GetPanelInfo(inputData, "2#柜后视板");

            if (frontPanel == null || backPanel == null)
            {
                _logger.LogWarning("找不到安装板信息，使用曼哈顿距离");
                return Math.Abs(sourcePoint.X - targetPoint.X) + Math.Abs(sourcePoint.Y - targetPoint.Y);
            }

            // 计算安装板区域
            var leftBoard = CalculateBoardArea(frontPanel.Value, projectConfig);
            var rightBoard = CalculateBoardArea(backPanel.Value, projectConfig);

            // 判断元件所在的安装板
            bool sourceOnLeftBoard = IsOnBoard(sourcePoint, leftBoard);
            bool sourceOnRightBoard = IsOnBoard(sourcePoint, rightBoard);
            bool targetOnLeftBoard = IsOnBoard(targetPoint, leftBoard);
            bool targetOnRightBoard = IsOnBoard(targetPoint, rightBoard);

            double pathLength;

            if ((sourceOnLeftBoard && targetOnLeftBoard) || (sourceOnRightBoard && targetOnRightBoard))
            {
                // 同安装板连接
                pathLength = CalculateSameBoardConnection(sourcePoint, targetPoint);
                _logger.LogDebug($"同安装板连接: {sourceElement.Name} -> {targetElement.Name}, 长度: {pathLength}");
            }
            else if ((sourceOnLeftBoard && targetOnRightBoard) || (sourceOnRightBoard && targetOnLeftBoard))
            {
                // 跨安装板连接
                pathLength = CalculateCrossBoardConnection(sourcePoint, targetPoint, leftBoard, rightBoard, sourceOnLeftBoard, projectConfig);
                _logger.LogDebug($"跨安装板连接: {sourceElement.Name} -> {targetElement.Name}, 长度: {pathLength}");
            }
            else
            {
                // 元件不在定义的安装板上，使用曼哈顿距离
                pathLength = Math.Abs(sourcePoint.X - targetPoint.X) + Math.Abs(sourcePoint.Y - targetPoint.Y);
                _logger.LogWarning($"元件不在安装板区域内: {sourceElement.Name} -> {targetElement.Name}");
            }

            // 添加补偿距离
            pathLength += projectConfig.CompensateLength;

            return pathLength;
        }

        private (double X, double Y)? GetPanelInfo(InputData inputData, string panelName)
        {
            var panelData = inputData.PartsLocation.FirstOrDefault(p => p.Component?.Trim() == panelName);
            if (panelData != null)
            {
                return (panelData.CoordinateX, panelData.CoordinateY);
            }
            return null;
        }

        private BoardArea CalculateBoardArea((double X, double Y) panelCenter, ProjectConfig projectConfig)
        {
            double halfWidth = projectConfig.InstallCabinetWidth / 2;
            double halfHeight = projectConfig.InstallCabinetHeight / 2;

            return new BoardArea
            {
                LeftTopX = panelCenter.X - halfWidth,
                LeftTopY = panelCenter.Y + halfHeight,
                RightBottomX = panelCenter.X + halfWidth,
                RightBottomY = panelCenter.Y - halfHeight
            };
        }

        private bool IsOnBoard((double X, double Y, double Z) point, BoardArea board)
        {
            return point.X >= board.LeftTopX && point.X <= board.RightBottomX &&
                   point.Y <= board.LeftTopY && point.Y >= board.RightBottomY;
        }

        private double CalculateSameBoardConnection((double X, double Y, double Z) source, (double X, double Y, double Z) target)
        {
            return Math.Abs(source.X - target.X) + Math.Abs(source.Y - target.Y);
        }

        private double CalculateCrossBoardConnection(
            (double X, double Y, double Z) source,
            (double X, double Y, double Z) target,
            BoardArea leftBoard,
            BoardArea rightBoard,
            bool sourceOnLeftBoard,
            ProjectConfig projectConfig)
        {
            double sourceToExit, exitToEntry, entryToTarget;

            if (sourceOnLeftBoard)
            {
                // 源在左板，目标在右板
                sourceToExit = Math.Abs(source.X - leftBoard.LeftTopX) + Math.Abs(source.Y - leftBoard.LeftTopY);
                exitToEntry = projectConfig.FrontBackDistance; // 直接使用frontBackDistance参数
                entryToTarget = Math.Abs(rightBoard.RightBottomX - target.X) + Math.Abs(leftBoard.LeftTopY - target.Y);
            }
            else
            {
                // 源在右板，目标在左板
                sourceToExit = Math.Abs(source.X - rightBoard.RightBottomX) + Math.Abs(source.Y - leftBoard.LeftTopY);
                exitToEntry = projectConfig.FrontBackDistance; // 直接使用frontBackDistance参数
                entryToTarget = Math.Abs(leftBoard.LeftTopX - target.X) + Math.Abs(target.Y - leftBoard.LeftTopY);
            }

            return sourceToExit + exitToEntry + entryToTarget;
        }

        private struct BoardArea
        {
            public double LeftTopX { get; set; }
            public double LeftTopY { get; set; }
            public double RightBottomX { get; set; }
            public double RightBottomY { get; set; }
        }
    }
}