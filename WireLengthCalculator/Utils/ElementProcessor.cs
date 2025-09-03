using Microsoft.Extensions.Logging;
using WireLengthCalculator.Models;

namespace WireLengthCalculator.Utils
{
    /// <summary>
    /// 元件处理器 - 处理元件范围扩展和端子排逻辑
    /// </summary>
    public class ElementProcessor
    {
        private readonly ILogger<ElementProcessor> _logger;

        public ElementProcessor(ILogger<ElementProcessor> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 处理元件范围扩展（如 A1~A5 或 S21:1+~S21:30+）
        /// </summary>
        /// <param name="elementName">元件名称</param>
        /// <returns>扩展后的元件名称列表</returns>
        public List<string> ExpandElementRange(string elementName)
        {
            var result = new List<string>();

            try
            {
                if (string.IsNullOrWhiteSpace(elementName))
                {
                    return result;
                }

                // 检查是否包含范围符号 '~'
                if (!elementName.Contains('~'))
                {
                    result.Add(elementName);
                    return result;
                }

                var parts = elementName.Split('~');
                if (parts.Length != 2)
                {
                    _logger.LogWarning("无效的范围格式: {ElementName}", elementName);
                    result.Add(elementName);
                    return result;
                }

                var startName = parts[0].Trim();
                var endName = parts[1].Trim();

                // 检查是否为端子排范围（包含冒号）
                if (startName.Contains(':') && endName.Contains(':'))
                {
                    return ExpandTerminalBlockRange(startName, endName);
                }
                else
                {
                    return ExpandSimpleRange(startName, endName);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "处理元件范围扩展时发生错误: {ElementName}", elementName);
                result.Add(elementName);
                return result;
            }
        }

        /// <summary>
        /// 扩展端子排范围（如 S21:1+~S21:30+）
        /// </summary>
        private List<string> ExpandTerminalBlockRange(string startName, string endName)
        {
            var result = new List<string>();

            try
            {
                // 解析端子排信息
                var (startBlockName, startTerminal) = ParseTerminalBlock(startName);
                var (endBlockName, endTerminal) = ParseTerminalBlock(endName);

                // 验证块名称是否相同
                if (startBlockName != endBlockName)
                {
                    _logger.LogWarning("端子排范围块名称不匹配: {StartName} - {EndName}", startName, endName);
                    result.Add($"{startName}~{endName}");
                    return result;
                }

                // 获取后缀（+ 或 -）
                var suffix = GetTerminalSuffix(startName);
                if (suffix != GetTerminalSuffix(endName))
                {
                    _logger.LogWarning("端子排范围后缀不匹配: {StartName} - {EndName}", startName, endName);
                    result.Add($"{startName}~{endName}");
                    return result;
                }

                // 生成范围内的所有端子排名称
                for (int i = startTerminal; i <= endTerminal; i++)
                {
                    result.Add($"{startBlockName}:{i}{suffix}");
                }

                _logger.LogDebug("端子排范围扩展: {StartName}~{EndName} -> {Count}个端子",
                    startName, endName, result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "扩展端子排范围时发生错误: {StartName}~{EndName}", startName, endName);
                result.Add($"{startName}~{endName}");
                return result;
            }
        }

        /// <summary>
        /// 扩展简单范围（如 A1~A5）
        /// </summary>
        private List<string> ExpandSimpleRange(string startName, string endName)
        {
            var result = new List<string>();

            try
            {
                // 提取前缀和数字部分
                var (startPrefix, startNumber) = ExtractPrefixAndNumber(startName);
                var (endPrefix, endNumber) = ExtractPrefixAndNumber(endName);

                // 验证前缀是否相同
                if (startPrefix != endPrefix)
                {
                    _logger.LogWarning("范围前缀不匹配: {StartName} - {EndName}", startName, endName);
                    result.Add($"{startName}~{endName}");
                    return result;
                }

                // 生成范围内的所有元件名称
                for (int i = startNumber; i <= endNumber; i++)
                {
                    result.Add($"{startPrefix}{i}");
                }

                _logger.LogDebug("简单范围扩展: {StartName}~{EndName} -> {Count}个元件",
                    startName, endName, result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "扩展简单范围时发生错误: {StartName}~{EndName}", startName, endName);
                result.Add($"{startName}~{endName}");
                return result;
            }
        }

        /// <summary>
        /// 获取端子排后缀（+ 或 -）
        /// </summary>
        private string GetTerminalSuffix(string terminalName)
        {
            if (string.IsNullOrWhiteSpace(terminalName))
                return string.Empty;

            if (terminalName.EndsWith("+"))
                return "+";
            else if (terminalName.EndsWith("-"))
                return "-";
            else
                return string.Empty;
        }

        /// <summary>
        /// 检查是否为端子排
        /// </summary>
        /// <param name="elementName">元件名称</param>
        /// <returns>是否为端子排</returns>
        public bool IsTerminalBlock(string elementName)
        {
            if (string.IsNullOrWhiteSpace(elementName))
                return false;

            // 端子排通常包含 ':' 符号，如 "IB-AI3-17:1" 或 "S21:6+"
            return elementName.Contains(':');
        }


        /// <summary>
        /// 解析端子排信息
        /// </summary>
        /// <param name="terminalName">端子排名称</param>
        /// <returns>端子排信息</returns>
        public (string BlockName, int TerminalNumber) ParseTerminalBlock(string terminalName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(terminalName) || !terminalName.Contains(':'))
                {
                    return (terminalName, 0);
                }

                var parts = terminalName.Split(':');
                if (parts.Length != 2)
                {
                    return (terminalName, 0);
                }

                var blockName = parts[0].Trim();
                var terminalPart = parts[1].Trim();

                // 移除后缀（+ 或 -）来提取数字
                var cleanTerminalPart = terminalPart;
                if (terminalPart.EndsWith("+") || terminalPart.EndsWith("-"))
                {
                    cleanTerminalPart = terminalPart.Substring(0, terminalPart.Length - 1);
                }

                if (int.TryParse(cleanTerminalPart, out int terminalNumber))
                {
                    return (blockName, terminalNumber);
                }

                return (blockName, 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "解析端子排信息时发生错误: {TerminalName}", terminalName);
                return (terminalName, 0);
            }
        }

        /// <summary>
        /// 提取元件主类型
        /// </summary>
        /// <param name="elementName">元件名称</param>
        /// <returns>主类型</returns>
        public string ExtractMainType(string elementName)
        {
            if (string.IsNullOrWhiteSpace(elementName))
                return string.Empty;

            try
            {
                // 移除端子排后缀
                var baseName = elementName.Split(':')[0];

                // 提取主类型（如从 "IB-AI3-17" 提取 "IB"）
                var parts = baseName.Split('-');
                return parts.Length > 0 ? parts[0] : baseName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "提取元件主类型时发生错误: {ElementName}", elementName);
                return elementName;
            }
        }

        /// <summary>
        /// 标准化角度到 0, 90, 180, 270
        /// </summary>
        /// <param name="angle">原始角度</param>
        /// <returns>标准化角度</returns>
        public int NormalizeAngle(int angle)
        {
            // 将角度标准化到 0-359 范围
            var normalizedAngle = ((angle % 360) + 360) % 360;

            // 映射到最近的标准角度
            if (normalizedAngle < 45 || normalizedAngle >= 315)
                return 0;
            else if (normalizedAngle >= 45 && normalizedAngle < 135)
                return 90;
            else if (normalizedAngle >= 135 && normalizedAngle < 225)
                return 180;
            else
                return 270;
        }

        /// <summary>
        /// 计算端子排偏移量
        /// </summary>
        /// <param name="element">元件信息</param>
        /// <param name="terminalNumber">端子号</param>
        /// <returns>X和Y偏移量</returns>
        public (double XOffset, double YOffset) CalculateTerminalOffset(Element element, int terminalNumber)
        {
            if (!element.IsTerminalBlock || terminalNumber <= 0)
                return (0, 0);

            try
            {
                // 假设端子排的端子间距为固定值（可以从配置中读取）
                const double terminalSpacing = 5.0; // 毫米

                double xOffset = 0;
                double yOffset = 0;

                // 根据元件角度计算偏移
                switch (element.NormalizedAngle)
                {
                    case 0:   // 水平向右
                        xOffset = (terminalNumber - 1) * terminalSpacing;
                        break;
                    case 90:  // 垂直向上
                        yOffset = -(terminalNumber - 1) * terminalSpacing;
                        break;
                    case 180: // 水平向左
                        xOffset = -(terminalNumber - 1) * terminalSpacing;
                        break;
                    case 270: // 垂直向下
                        yOffset = (terminalNumber - 1) * terminalSpacing;
                        break;
                }

                return (xOffset, yOffset);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "计算端子排偏移量时发生错误: {ElementName}, 端子号: {TerminalNumber}",
                    element.Name, terminalNumber);
                return (0, 0);
            }
        }

        /// <summary>
        /// 提取前缀和数字
        /// </summary>
        private (string Prefix, int Number) ExtractPrefixAndNumber(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (name, 0);

            string processedName = name;

            // 只处理明确的装饰性符号：末尾的 + 号
            if (name.EndsWith("+") && name.Length > 1 && char.IsDigit(name[name.Length - 2]))
            {
                processedName = name.Substring(0, name.Length - 1);
            }
            // 只处理包含冒号且以 - 结尾的情况（如 S01:20-）
            else if (name.EndsWith("-") && name.Contains(":") && name.Length > 1 && char.IsDigit(name[name.Length - 2]))
            {
                processedName = name.Substring(0, name.Length - 1);
            }

            // 从末尾开始查找连续的数字
            int numberStart = processedName.Length;
            for (int i = processedName.Length - 1; i >= 0; i--)
            {
                if (!char.IsDigit(processedName[i]))
                {
                    numberStart = i + 1;
                    break;
                }
                // 如果到了开头，说明整个字符串都是数字
                if (i == 0)
                {
                    numberStart = 0;
                    break;
                }
            }

            // 如果没有找到数字部分
            if (numberStart >= processedName.Length)
            {
                return (processedName, 0);
            }

            var prefix = processedName.Substring(0, numberStart);
            var numberStr = processedName.Substring(numberStart);

            // 修复：对于包含连字符的元件名称，需要特殊处理
            // 例如：KO1-1 应该提取前缀为 KO1，数字为 1
            if (prefix.Contains("-") && !name.Contains(":"))
            {
                var lastDashIndex = prefix.LastIndexOf('-');
                if (lastDashIndex > 0)
                {
                    var beforeDash = prefix.Substring(0, lastDashIndex);
                    var afterDash = prefix.Substring(lastDashIndex + 1);

                    // 如果连字符后是数字，则连字符前的部分作为前缀
                    if (int.TryParse(afterDash, out int dashNumber))
                    {
                        prefix = beforeDash;
                        numberStr = afterDash + numberStr;
                    }
                }
            }

            if (int.TryParse(numberStr, out int number))
            {
                return (prefix, number);
            }

            return (processedName, 0);
        }

    }
}