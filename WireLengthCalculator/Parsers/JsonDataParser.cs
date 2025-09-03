using System.Text.Json;
using Microsoft.Extensions.Logging;
using WireLengthCalculator.Models;

namespace WireLengthCalculator.Parsers
{
    /// <summary>
    /// JSON数据解析器实现
    /// </summary>
    public class JsonDataParser : IDataParser
    {
        private readonly ILogger<JsonDataParser> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public JsonDataParser(ILogger<JsonDataParser> logger)
        {
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                AllowTrailingCommas = true,
                ReadCommentHandling = JsonCommentHandling.Skip
            };
        }

        /// <summary>
        /// 异步解析JSON文件
        /// </summary>
        public async Task<InputData> ParseJsonFileAsync(string filePath)
        {
            try
            {
                _logger.LogInformation("开始解析JSON文件: {FilePath}", filePath);

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"文件不存在: {filePath}");
                }

                var jsonContent = await File.ReadAllTextAsync(filePath);
                return ParseJsonString(jsonContent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "解析JSON文件失败: {FilePath}", filePath);
                throw;
            }
        }

        /// <summary>
        /// 解析JSON字符串
        /// </summary>
        public InputData ParseJsonString(string jsonContent)
        {
            try
            {
                _logger.LogDebug("开始解析JSON字符串，长度: {Length}", jsonContent.Length);

                var inputData = JsonSerializer.Deserialize<InputData>(jsonContent, _jsonOptions);

                if (inputData == null)
                {
                    throw new InvalidOperationException("JSON反序列化结果为null");
                }

                _logger.LogInformation("JSON解析成功，连接数: {ConnectionCount}, 元件位置数: {LocationCount}, 元件信息数: {InfoCount}",
                    inputData.Connections.Count, inputData.PartsLocation.Count, inputData.PartsInfo.Count);

                return inputData;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON格式错误");
                throw new InvalidOperationException($"JSON格式错误: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "解析JSON字符串失败");
                throw;
            }
        }

        /// <summary>
        /// 验证输入数据
        /// </summary>
        public ValidationResult ValidateInputData(InputData inputData)
        {
            var result = new ValidationResult { IsValid = true };

            try
            {
                _logger.LogDebug("开始验证输入数据");

                // 验证项目配置
                ValidateProjectConfig(inputData.Project, result);

                // 验证连接数据
                ValidateConnections(inputData.Connections, result);

                // 验证元件位置数据
                ValidateElementLocations(inputData.PartsLocation, result);

                // 验证元件库数据
                ValidateComponentLibrary(inputData.PartsInfo, result);

                // 验证数据一致性
                ValidateDataConsistency(inputData, result);

                result.IsValid = result.Errors.Count == 0;

                _logger.LogInformation("数据验证完成，有效: {IsValid}, 错误数: {ErrorCount}, 警告数: {WarningCount}",
                    result.IsValid, result.Errors.Count, result.Warnings.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "数据验证过程中发生异常");
                result.IsValid = false;
                result.Errors.Add($"验证过程异常: {ex.Message}");
                return result;
            }
        }

        private void ValidateProjectConfig(ProjectConfig project, ValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(project.WorkDesignName))
            {
                result.Errors.Add("项目设计名称不能为空");
            }

            if (project.InstallCabinetWidth <= 0)
            {
                result.Errors.Add("安装柜宽度必须大于0");
            }

            if (project.InstallCabinetHeight <= 0)
            {
                result.Errors.Add("安装柜高度必须大于0");
            }
        }

        private void ValidateConnections(List<ConnectionData> connections, ValidationResult result)
        {
            if (connections.Count == 0)
            {
                result.Warnings.Add("连接列表为空");
                return;
            }

            var duplicateIds = connections
                .GroupBy(c => c.Id)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateIds.Any())
            {
                result.Errors.Add($"发现重复的连接ID: {string.Join(", ", duplicateIds)}");
            }

            foreach (var connection in connections)
            {
                if (string.IsNullOrWhiteSpace(connection.Id))
                {
                    result.Errors.Add("连接ID不能为空");
                }

                if (string.IsNullOrWhiteSpace(connection.SrcInfo.Name))
                {
                    result.Errors.Add($"连接 {connection.Id} 的源元件名称不能为空");
                }

                if (string.IsNullOrWhiteSpace(connection.TgtInfo.Name))
                {
                    result.Errors.Add($"连接 {connection.Id} 的目标元件名称不能为空");
                }
            }
        }

        private void ValidateElementLocations(List<ElementLocationData> locations, ValidationResult result)
        {
            if (locations.Count == 0)
            {
                result.Warnings.Add("元件位置列表为空");
                return;
            }

            var duplicateComponents = locations
                .GroupBy(l => l.Component)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateComponents.Any())
            {
                result.Warnings.Add($"发现重复的元件位置定义: {string.Join(", ", duplicateComponents)}");
            }
        }

        private void ValidateComponentLibrary(List<ComponentLibraryData> components, ValidationResult result)
        {
            if (components.Count == 0)
            {
                result.Warnings.Add("元件库列表为空");
                return;
            }

            foreach (var component in components)
            {
                if (component.DimensionsWidth <= 0 || component.DimensionsHeight <= 0)
                {
                    result.Warnings.Add($"元件 {component.Component} 的尺寸无效");
                }
            }
        }

        private void ValidateDataConsistency(InputData inputData, ValidationResult result)
        {
            // 检查连接中引用的元件是否在位置信息中存在
            var locationComponents = inputData.PartsLocation.Select(l => l.Component).ToHashSet();
            var connectionComponents = inputData.Connections
                .SelectMany(c => new[] { c.SrcInfo.Name, c.TgtInfo.Name })
                .Distinct()
                .ToList();

            var missingComponents = connectionComponents
                .Where(name => !locationComponents.Contains(name))
                .ToList();

            if (missingComponents.Any())
            {
                result.Warnings.Add($"以下元件在连接中被引用但缺少位置信息: {string.Join(", ", missingComponents)}");
            }
        }
    }
}