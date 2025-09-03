using System.Diagnostics;
using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using WireLengthCalculator.Models;
using WireLengthCalculator.Utils;
using System.Text.RegularExpressions;

namespace WireLengthCalculator.Calculators
{
    /// <summary>
    /// 线长计算器实现
    /// </summary>
    public class WireLengthCalculator : IWireLengthCalculator
    {
        private readonly ILogger<WireLengthCalculator> _logger;
        private readonly ElementProcessor _elementProcessor;

        public WireLengthCalculator(ILogger<WireLengthCalculator> logger, ElementProcessor elementProcessor)
        {
            _logger = logger;
            _elementProcessor = elementProcessor;
        }

        /// <summary>
        /// 计算所有连接的线长
        /// </summary>
        public async Task<CalculationResult> CalculateWireLengthsAsync(InputData inputData)
        {
            var stopwatch = Stopwatch.StartNew();
            var result = new CalculationResult { IsSuccess = true };

            try
            {
                _logger.LogInformation("开始计算线长，连接数: {Count}", inputData.Connections.Count);

                // 构建元件字典（简化版）
                var elements = await BuildElementDictionaryAsync(inputData);

                // 并行计算所有连接的线长
                var connectionTasks = inputData.Connections.Select(async connectionData =>
                {
                    return await Task.Run(() => CalculateConnectionLength(connectionData, elements, inputData.Project, result, inputData));
                });

                var connections = await Task.WhenAll(connectionTasks);
                result.Connections = connections.Where(c => c != null).ToList()!;

                // 计算统计信息
                CalculateStatistics(result, stopwatch.ElapsedMilliseconds);

                _logger.LogInformation("线长计算完成，成功: {Success}/{Total}, 耗时: {Time}ms",
                    result.Statistics.SuccessfulCalculations,
                    result.Statistics.TotalConnections,
                    result.Statistics.CalculationTimeMs);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "计算线长时发生异常");
                result.IsSuccess = false;
                result.Errors.Add($"计算异常: {ex.Message}");
                return result;
            }
            finally
            {
                stopwatch.Stop();
            }
        }

        /// <summary>
        /// 计算简化的路径长度
        /// </summary>
        private double CalculateSimplifiedPathLength((double X, double Y, double Z) source,
    (double X, double Y, double Z) target,
    ProjectConfig projectConfig,
    InputData inputData,
    string sourceElementName = "",
    string targetElementName = "")
        {
            // 获取安装板信息
            var frontPanel = GetPanelInfo(inputData, "2#柜前视板");
            var backPanel = GetPanelInfo(inputData, "2#柜后视板");

            if (frontPanel == null || backPanel == null)
            {
                _logger.LogWarning("找不到安装板信息，使用曼哈顿距离。源元件: {Source}, 目标元件: {Target}",
                    sourceElementName, targetElementName);
                return Math.Abs(source.X - target.X) + Math.Abs(source.Y - target.Y);
            }

            // 计算安装板区域
            var leftBoard = CalculateBoardArea(frontPanel.Value, projectConfig);
            var rightBoard = CalculateBoardArea(backPanel.Value, projectConfig);

            // 判断元件所在的安装板
            bool sourceOnLeftBoard = IsOnInstallBoard(source, leftBoard);
            bool sourceOnRightBoard = IsOnInstallBoard(source, rightBoard);
            bool targetOnLeftBoard = IsOnInstallBoard(target, leftBoard);
            bool targetOnRightBoard = IsOnInstallBoard(target, rightBoard);

            if ((sourceOnLeftBoard && targetOnLeftBoard) || (sourceOnRightBoard && targetOnRightBoard))
            {
                // 同一安装板：abs(x坐标相减) + abs(y坐标相减)
                return Math.Abs(source.X - target.X) + Math.Abs(source.Y - target.Y);
            }
            else if ((sourceOnLeftBoard && targetOnRightBoard) || (sourceOnRightBoard && targetOnLeftBoard))
            {
                // 跨安装板连接
                return CalculateSimplifiedCrossBoardConnection(source, target, leftBoard, rightBoard, sourceOnLeftBoard, projectConfig);
            }
            else
            {
                // 元件不在定义的安装板上，使用曼哈顿距离
                string sourceStatus = sourceOnLeftBoard ? "左板" : (sourceOnRightBoard ? "右板" : "板外");
                string targetStatus = targetOnLeftBoard ? "左板" : (targetOnRightBoard ? "右板" : "板外");

                _logger.LogWarning("元件不在安装板区域内，使用曼哈顿距离。源元件: {Source}({SourceX},{SourceY}) 状态: {SourceStatus}, 目标元件: {Target}({TargetX},{TargetY}) 状态: {TargetStatus}",
                    sourceElementName, source.X, source.Y, sourceStatus,
                    targetElementName, target.X, target.Y, targetStatus);
                return Math.Abs(source.X - target.X) + Math.Abs(source.Y - target.Y);
            }
        }

        /// <summary>
        /// 计算简化的跨安装板连接
        /// </summary>
        private double CalculateSimplifiedCrossBoardConnection(
            (double X, double Y, double Z) source,
            (double X, double Y, double Z) target,
            InstallBoardArea leftBoard,
            InstallBoardArea rightBoard,
            bool sourceOnLeftBoard,
            ProjectConfig projectConfig)
        {
            double sourceToExit, exitToEntry, entryToTarget;

            if (sourceOnLeftBoard)
            {
                // 源在左板，目标在右板
                // 从源元件到左板左边中心
                double leftBoardCenterY = (leftBoard.LeftTopY + leftBoard.RightBottomY) / 2;
                sourceToExit = Math.Abs(source.X - leftBoard.LeftTopX) + Math.Abs(source.Y - leftBoardCenterY);
                // 两板间距离（直接使用frontBackDistance参数）
                exitToEntry = projectConfig.FrontBackDistance;
                // 右板右边中心到目标元件
                double rightBoardCenterY = (rightBoard.LeftTopY + rightBoard.RightBottomY) / 2;
                entryToTarget = Math.Abs(target.X - rightBoard.RightBottomX) + Math.Abs(target.Y - rightBoardCenterY);
            }
            else 
            {
                // 源在右板，目标在左板
                // 从源元件到右板右边中心
                double rightBoardCenterY = (rightBoard.LeftTopY + rightBoard.RightBottomY) / 2;
                sourceToExit = Math.Abs(source.X - rightBoard.RightBottomX) + Math.Abs(source.Y - rightBoardCenterY);
                // 两板间距离(直接使用frontBackDistance参数)
                exitToEntry = projectConfig.FrontBackDistance;
                // 左板左边中心到目标元件
                double leftBoardCenterY = (leftBoard.LeftTopY + leftBoard.RightBottomY) / 2;
                entryToTarget = Math.Abs(target.X - leftBoard.LeftTopX) + Math.Abs(target.Y - leftBoardCenterY);
            }

            return sourceToExit + exitToEntry + entryToTarget;
        }

        /// <summary>
        /// 计算单个连接的线长
        /// </summary>
        /// <summary>
        /// 计算单个连接的线长
        /// </summary>
        private Connection? CalculateConnectionLength(ConnectionData connectionData,
            Dictionary<string, Element> elements,
            ProjectConfig projectConfig,
            CalculationResult result,
            InputData inputData)
        {
            try
            {
                // 从连接信息中提取基础元件名（去掉端子信息）
                var sourceElementName = ExtractBaseElementName(connectionData.SrcInfo.Name);
                var targetElementName = ExtractBaseElementName(connectionData.TgtInfo.Name);

                // 查找元件坐标（支持直接匹配和范围匹配）
                var sourceCoordinate = FindElementCoordinate(connectionData.SrcInfo.Name, inputData);
                var targetCoordinate = FindElementCoordinate(connectionData.TgtInfo.Name, inputData);

                if (sourceCoordinate == null)
                {
                    _logger.LogWarning("找不到源元件位置: {ElementName}", sourceElementName);
                    lock (result.Errors)
                    {
                        result.Errors.Add($"连接 {connectionData.Id} 找不到源元件位置: {sourceElementName}");
                    }
                    return null;
                }

                if (targetCoordinate == null)
                {
                    _logger.LogWarning("找不到目标元件位置: {ElementName}", targetElementName);
                    lock (result.Errors)
                    {
                        result.Errors.Add($"连接 {connectionData.Id} 找不到目标元件位置: {targetElementName}");
                    }
                    return null;
                }

                // 使用现有的路径计算逻辑（保留安装板判断）
                var sourcePoint = (sourceCoordinate.Value.X, sourceCoordinate.Value.Y, 0.0);
                var targetPoint = (targetCoordinate.Value.X, targetCoordinate.Value.Y, 0.0);

                var pathLength = CalculateSimplifiedPathLength(sourcePoint, targetPoint, projectConfig, inputData, sourceElementName, targetElementName);

                // 判断连接类型（同板还是跨板）
                bool isCrossBoardConnection = IsCrossBoardConnection(sourcePoint, targetPoint, projectConfig, inputData);

                // 新的补偿逻辑
                double totalLength = pathLength;
                double compensationApplied = 0;

                // 1. 如果基础长度 < 230mm，先补到230mm
                if (totalLength < 230)
                {
                    totalLength = 230;
                }

                // 2. 根据连接类型决定是否加补偿距离
                if (!isCrossBoardConnection) // 同板连接才加补偿距离
                {
                    totalLength += projectConfig.CompensateLength;
                    compensationApplied = projectConfig.CompensateLength;
                }

                var connection = new Connection
                {
                    Id = connectionData.Id,
                    Source = new ConnectionPoint
                    {
                        ElementName = sourceElementName,
                        WiringDirection = connectionData.SrcInfo.WiringDirection,
                        TerminalNumber = ExtractTerminalFromConnectionName(connectionData.SrcInfo.Name),
                        LineNameDirection = connectionData.SrcSignalDir
                    },
                    Target = new ConnectionPoint
                    {
                        ElementName = targetElementName,
                        WiringDirection = connectionData.TgtInfo.WiringDirection,
                        TerminalNumber = ExtractTerminalFromConnectionName(connectionData.TgtInfo.Name),
                        LineNameDirection = connectionData.TgtSignalDir
                    },
                    WireColorOrNumber = connectionData.ConnColorOrNum,
                    CrossSectionArea = connectionData.ConnCrossSecArea,
                    CalculatedLength = Math.Round(totalLength, 0), // 四舍五入到个位
                    CompensationLength = compensationApplied, // 实际应用的补偿长度
                    IsCalculated = true
                };

                _logger.LogDebug("连接 {Id}: {Source} -> {Target}, 路径长度: {Path}mm, 跨板: {CrossBoard}, 总长度: {Total}mm",
                    connectionData.Id, sourceElementName, targetElementName, pathLength, isCrossBoardConnection, totalLength);

                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "计算连接时发生错误: {ConnectionId}", connectionData.Id);
                lock (result.Errors)
                {
                    result.Errors.Add($"连接 {connectionData.Id} 计算失败: {ex.Message}");
                }
                return null;
            }
        }
        /// <summary>
        /// 判断是否为跨板连接
        /// </summary>
        private bool IsCrossBoardConnection(
            (double X, double Y, double Z) source,
            (double X, double Y, double Z) target,
            ProjectConfig projectConfig,
            InputData inputData)
        {
            // 获取安装板信息
            var frontPanel = GetPanelInfo(inputData, "2#柜前视板");
            var backPanel = GetPanelInfo(inputData, "2#柜后视板");

            if (frontPanel == null || backPanel == null)
            {
                return false; // 无法判断，默认为同板
            }

            // 计算安装板区域
            var leftBoard = CalculateBoardArea(frontPanel.Value, projectConfig);
            var rightBoard = CalculateBoardArea(backPanel.Value, projectConfig);

            // 判断元件所在的安装板
            bool sourceOnLeftBoard = IsOnInstallBoard(source, leftBoard);
            bool sourceOnRightBoard = IsOnInstallBoard(source, rightBoard);
            bool targetOnLeftBoard = IsOnInstallBoard(target, leftBoard);
            bool targetOnRightBoard = IsOnInstallBoard(target, rightBoard);

            // 如果两个元件在同一板上，则为同板连接
            if ((sourceOnLeftBoard && targetOnLeftBoard) || (sourceOnRightBoard && targetOnRightBoard))
            {
                return false; // 同板连接
            }
            else if ((sourceOnLeftBoard && targetOnRightBoard) || (sourceOnRightBoard && targetOnLeftBoard))
            {
                return true; // 跨板连接
            }
            else
            {
                return false; // 元件不在定义的安装板上，默认为同板
            }
        }

        /// <summary>
        /// 查找元件坐标（支持直接匹配和范围匹配）
        /// </summary>
        private (double X, double Y)? FindElementCoordinate(string elementName, InputData inputData)
        {
            var baseElementName = ExtractBaseElementName(elementName);

            // 1. 首先尝试直接匹配
            var directMatch = inputData.PartsLocation.FirstOrDefault(p => p.Component == baseElementName);
            if (directMatch != null)
            {
                _logger.LogDebug("直接匹配找到元件: {ElementName} at ({X}, {Y})", baseElementName, directMatch.CoordinateX, directMatch.CoordinateY);
                return (directMatch.CoordinateX, directMatch.CoordinateY);
            }

            // 2. 尝试范围匹配
            var terminalInfo = ExtractTerminalInfo(elementName);
            if (terminalInfo.HasValue)
            {
                foreach (var location in inputData.PartsLocation)
                {
                    if (string.IsNullOrEmpty(location.Component) || !location.Component.Contains("~"))
                        continue;

                    var rangeInfo = ParseTerminalRange(location.Component);
                    if (rangeInfo.HasValue &&
                        rangeInfo.Value.BaseElementName == terminalInfo.Value.BaseElementName &&
                        rangeInfo.Value.Polarity == terminalInfo.Value.Polarity &&
                        terminalInfo.Value.TerminalNumber >= rangeInfo.Value.StartTerminal &&
                        terminalInfo.Value.TerminalNumber <= rangeInfo.Value.EndTerminal)
                    {
                        // 找到匹配的范围，计算具体坐标
                        var componentInfo = GetComponentInfoByElementName(terminalInfo.Value.BaseElementName, inputData.PartsInfo);
                        if (componentInfo != null && componentInfo.DimensionsWidth > 0)
                        {
                            var coordinate = CalculateTerminalCoordinate(
                                (location.CoordinateX, location.CoordinateY),
                                terminalInfo.Value.TerminalNumber,
                                rangeInfo.Value.StartTerminal,
                                componentInfo.DimensionsWidth,
                                location.Direction ?? 0
                            );

                            _logger.LogDebug("范围匹配找到元件: {ElementName} at ({X}, {Y}), 范围: {Range}",
                                elementName, coordinate.X, coordinate.Y, location.Component);
                            return coordinate;
                        }
                        else
                        {
                            // 找不到组件信息或宽度信息，使用中心坐标
                            _logger.LogWarning("找不到元件 {ElementName} 的组件信息，使用中心坐标", terminalInfo.Value.BaseElementName);
                            return (location.CoordinateX, location.CoordinateY);
                        }
                    }
                }
            }

            _logger.LogWarning("找不到元件坐标: {ElementName}", elementName);
            return null;
        }

        /// <summary>
        /// 从元件名称中提取端子信息
        /// </summary>
        private (string BaseElementName, int TerminalNumber, string Polarity)? ExtractTerminalInfo(string elementName)
        {
            if (string.IsNullOrEmpty(elementName))
                return null;

            var colonIndex = elementName.IndexOf(':');
            if (colonIndex <= 0 || colonIndex >= elementName.Length - 1)
                return null;

            var baseElementName = elementName.Substring(0, colonIndex);
            var terminalPart = elementName.Substring(colonIndex + 1);

            // 提取极性（+, -, 或无）
            string polarity = "";
            if (terminalPart.EndsWith("+"))
            {
                polarity = "+";
                terminalPart = terminalPart.TrimEnd('+');
            }
            else if (terminalPart.EndsWith("-"))
            {
                polarity = "-";
                terminalPart = terminalPart.TrimEnd('-');
            }

            if (int.TryParse(terminalPart, out int terminalNumber))
            {
                return (baseElementName, terminalNumber, polarity);
            }

            return null;
        }

        /// <summary>
        /// 解析端子范围信息
        /// </summary>
        private (string BaseElementName, int StartTerminal, int EndTerminal, string Polarity)? ParseTerminalRange(string rangeString)
        {
            if (string.IsNullOrEmpty(rangeString) || !rangeString.Contains("~"))
                return null;

            var parts = rangeString.Split('~');
            if (parts.Length != 2)
                return null;

            var startInfo = ExtractTerminalInfo(parts[0]);
            var endInfo = ExtractTerminalInfo(parts[1]);

            if (startInfo.HasValue && endInfo.HasValue &&
                startInfo.Value.BaseElementName == endInfo.Value.BaseElementName &&
                startInfo.Value.Polarity == endInfo.Value.Polarity)
            {
                return (startInfo.Value.BaseElementName, startInfo.Value.TerminalNumber, endInfo.Value.TerminalNumber, startInfo.Value.Polarity);
            }

            return null;
        }

        /// <summary>
        /// 根据元件名称获取组件库信息
        /// </summary>
        private ComponentLibraryData? GetComponentInfoByElementName(string elementName, List<ComponentLibraryData> partsInfo)
        {
            if (string.IsNullOrEmpty(elementName) || partsInfo == null || !partsInfo.Any())
                return null;

            // 获取所有可能的symbol，按长度降序排列（优先匹配更具体的前缀）
            var sortedSymbols = partsInfo
                .Where(p => !string.IsNullOrEmpty(p.Symbol))
                .OrderByDescending(p => p.Symbol.Length)
                .ToList();

            foreach (var component in sortedSymbols)
            {
                if (elementName.StartsWith(component.Symbol, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogDebug("找到匹配的组件信息: {ElementName} -> {Symbol}, 宽度: {Width}",
                        elementName, component.Symbol, component.DimensionsWidth);
                    return component;
                }
            }

            _logger.LogWarning("找不到元件 {ElementName} 的组件信息", elementName);
            return null;
        }

        /// <summary>
        /// 计算端子坐标
        /// </summary>
        private (double X, double Y) CalculateTerminalCoordinate(
            (double X, double Y) centerCoordinate,
            int terminalNumber,
            int startTerminalNumber,
            double spacing,
            double angle)
        {
            if (spacing <= 0)
            {
                // 如果间距无效，直接返回中心坐标
                return centerCoordinate;
            }

            // 计算相对于起始端子的偏移量
            double offset = (terminalNumber - startTerminalNumber) * spacing;

            // 根据角度计算坐标偏移
            double radians = angle * Math.PI / 180.0;
            double offsetX = offset * Math.Cos(radians);
            double offsetY = offset * Math.Sin(radians);

            return (centerCoordinate.X + offsetX, centerCoordinate.Y + offsetY);
        }

        /// <summary>
        /// 提取基础元件名（去掉端子信息）
        /// </summary>
        private string ExtractBaseElementName(string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
                return string.Empty;

            // Z1B:IN1- -> Z1B
            // ZD1B:V1- -> ZD1B
            // S01:1+ -> S01
            var colonIndex = fullName.IndexOf(':');
            return colonIndex > 0 ? fullName.Substring(0, colonIndex) : fullName;
        }

        /// <summary>
        /// 从连接名称中提取端子信息
        /// </summary>
        private string ExtractTerminalFromConnectionName(string connectionName)
        {
            if (string.IsNullOrEmpty(connectionName))
                return string.Empty;

            var colonIndex = connectionName.IndexOf(':');
            if (colonIndex > 0 && colonIndex < connectionName.Length - 1)
            {
                // 保留完整的端子标识（包括极性）
                return connectionName.Substring(colonIndex + 1);
            }

            return string.Empty;
        }

        /// <summary>
        /// 计算统计信息
        /// </summary>
        private void CalculateStatistics(CalculationResult result, long elapsedMs)
        {
            result.Statistics.TotalConnections = result.Connections.Count + result.Errors.Count;
            result.Statistics.SuccessfulCalculations = result.Connections.Count;
            result.Statistics.FailedCalculations = result.Errors.Count;
            result.Statistics.CalculationTimeMs = elapsedMs;

            if (result.Connections.Any())
            {
                result.Statistics.TotalWireLength = result.Connections.Sum(c => c.CalculatedLength);
            }
        }

        /// <summary>
        /// 构建元件字典（简化版）
        /// </summary>
        private async Task<Dictionary<string, Element>> BuildElementDictionaryAsync(InputData inputData)
        {
            return await Task.Run(() =>
            {
                var elements = new Dictionary<string, Element>();

                foreach (var locationData in inputData.PartsLocation)
                {
                    try
                    {
                        // 处理元件范围扩展（保留这个功能，因为处理S01:1+~S01:20+很有用）
                        var expandedNames = _elementProcessor.ExpandElementRange(locationData.Component);

                        foreach (var elementName in expandedNames)
                        {
                            var element = new Element
                            {
                                Name = elementName,
                                X = locationData.CoordinateX,
                                Y = locationData.CoordinateY,
                                Angle = _elementProcessor.NormalizeAngle(locationData.Direction ?? 0),
                                IsTerminalBlock = _elementProcessor.IsTerminalBlock(elementName)
                                // 移除ComponentLibrary相关逻辑
                            };

                            elements[elementName] = element;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "处理元件时发生错误: {Component}", locationData.Component);
                    }
                }

                _logger.LogInformation("构建元件字典完成，元件数: {Count}", elements.Count);
                return elements;
            });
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

        private InstallBoardArea CalculateBoardArea((double X, double Y) panelCenter, ProjectConfig projectConfig)
        {
            double halfWidth = projectConfig.InstallCabinetWidth / 2;
            double halfHeight = projectConfig.InstallCabinetHeight / 2;

            return new InstallBoardArea
            {
                LeftTopX = panelCenter.X - halfWidth,
                LeftTopY = panelCenter.Y + halfHeight,
                RightBottomX = panelCenter.X + halfWidth,
                RightBottomY = panelCenter.Y - halfHeight
            };
        }

        private bool IsOnInstallBoard((double X, double Y, double Z) point, InstallBoardArea board)
        {
            return point.X >= board.LeftTopX && point.X <= board.RightBottomX &&
                   point.Y <= board.LeftTopY && point.Y >= board.RightBottomY;
        }

        private struct InstallBoardArea
        {
            public double LeftTopX { get; set; }
            public double LeftTopY { get; set; }
            public double RightBottomX { get; set; }
            public double RightBottomY { get; set; }
        }
    }
}