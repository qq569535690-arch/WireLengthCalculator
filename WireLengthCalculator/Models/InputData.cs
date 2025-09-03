using System.Text.Json.Serialization;
using System.Globalization;

namespace WireLengthCalculator.Models
{
    /// <summary>
    /// JSON输入数据的根模型
    /// </summary>
    public class InputData
    {
        /// <summary>
        /// 项目信息
        /// </summary>
        [JsonPropertyName("project")]
        public ProjectConfig Project { get; set; } = new();

        /// <summary>
        /// 连接关系列表
        /// </summary>
        [JsonPropertyName("connection")]
        public List<ConnectionData> Connections { get; set; } = new();

        /// <summary>
        /// 元件位置信息列表
        /// </summary>
        [JsonPropertyName("partsLocation")]
        public List<ElementLocationData> PartsLocation { get; set; } = new();

        /// <summary>
        /// 元件基础信息列表
        /// </summary>
        [JsonPropertyName("partsInfo")]
        public List<ComponentLibraryData> PartsInfo { get; set; } = new();
    }

    /// <summary>
    /// 连接数据模型
    /// </summary>
    public class ConnectionData
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("seqNo")]
        public string? SeqNo { get; set; }

        // 字符串属性用于JSON反序列化
        [JsonPropertyName("srcInfo")]
        public string SrcInfoStr { get; set; } = string.Empty;

        [JsonPropertyName("srcWireEndTrmt")]
        public string SrcWireEndTrmt { get; set; } = string.Empty;

        [JsonPropertyName("srcWiringDirection")]
        public string SrcWiringDirection { get; set; } = string.Empty;

        [JsonPropertyName("connTypeCode")]
        public string? ConnTypeCode { get; set; }

        [JsonPropertyName("connColorOrNum")]
        public string ConnColorOrNum { get; set; } = string.Empty;

        [JsonPropertyName("connCrossSecArea")]
        public string ConnCrossSecAreaStr { get; set; } = string.Empty;

        [JsonPropertyName("connCode")]
        public string? ConnCode { get; set; }

        [JsonPropertyName("tgtInfo")]
        public string TgtInfoStr { get; set; } = string.Empty;

        [JsonPropertyName("tgtWiringDirection")]
        public string TgtWiringDirection { get; set; } = string.Empty;

        [JsonPropertyName("tgtWireEndTrmt")]
        public string TgtWireEndTrmt { get; set; } = string.Empty;

        [JsonPropertyName("srcPrintedText")]
        public string SrcPrintedText { get; set; } = string.Empty;

        [JsonPropertyName("tgtPrintedText")]
        public string TgtPrintedText { get; set; } = string.Empty;

        [JsonPropertyName("midPrintedText")]
        public string MidPrintedText { get; set; } = string.Empty;

        [JsonPropertyName("srcInstallMethod")]
        public string SrcInstallMethod { get; set; } = string.Empty;

        [JsonPropertyName("srcWireNumDirection")]
        public string SrcWireNumDirection { get; set; } = string.Empty;

        [JsonPropertyName("tgtInstallMethod")]
        public string TgtInstallMethod { get; set; } = string.Empty;

        [JsonPropertyName("tgtWireNumDirection")]
        public string TgtWireNumDirection { get; set; } = string.Empty;

        [JsonPropertyName("srcTerminal")]
        public string? SrcTerminal { get; set; }

        [JsonPropertyName("tgtTerminal")]
        public string? TgtTerminal { get; set; }

        [JsonPropertyName("lenWithUnit")]
        public string LenWithUnit { get; set; } = string.Empty;

        [JsonPropertyName("srcSignalDir")]
        public string SrcSignalDir { get; set; } = string.Empty;

        [JsonPropertyName("tgtSignalDir")]
        public string TgtSignalDir { get; set; } = string.Empty;

        // 计算属性用于程序逻辑
        [JsonIgnore]
        public ConnectionPointData SrcInfo
        {
            get
            {
                return ParseConnectionPoint(SrcInfoStr);
            }
        }

        [JsonIgnore]
        public ConnectionPointData TgtInfo
        {
            get
            {
                return ParseConnectionPoint(TgtInfoStr);
            }
        }

        [JsonIgnore]
        public double ConnCrossSecArea
        {
            get
            {
                return ParseCrossSecArea(ConnCrossSecAreaStr);
            }
        }

        /// <summary>
        /// 解析连接点字符串为ConnectionPointData对象
        /// </summary>
        /// <param name="connectionPointStr">连接点字符串，格式如"CHASSIS I:L2"或"IB-AI1-1:11"</param>
        /// <returns>ConnectionPointData对象</returns>
        private static ConnectionPointData ParseConnectionPoint(string connectionPointStr)
        {
            if (string.IsNullOrEmpty(connectionPointStr))
            {
                return new ConnectionPointData();
            }

            // 解析格式如"CHASSIS I:L2"或"IB-AI1-1:11"的字符串
            var parts = connectionPointStr.Split(':');
            if (parts.Length >= 2)
            {
                // 对于端子排（S01、S21、S22等），保持完整的名称
                if (parts[0].StartsWith("S"))
                {
                    return new ConnectionPointData
                    {
                        Name = connectionPointStr.Trim(),  // 保持完整名称，如"S01:11+"
                        WiringDirection = parts[1].Trim(), // 如"11+"
                        CableEndProcessing = string.Empty
                    };
                }
                else
                {
                    // 对于其他元件（如IB-AI1-1:11），只取基础名称，忽略端子号
                    return new ConnectionPointData
                    {
                        Name = parts[0].Trim(),           // 如"IB-AI1-1"
                        WiringDirection = parts[1].Trim(), // 如"11"
                        CableEndProcessing = string.Empty
                    };
                }
            }
            else
            {
                return new ConnectionPointData
                {
                    Name = connectionPointStr.Trim(),
                    WiringDirection = string.Empty,
                    CableEndProcessing = string.Empty
                };
            }
        }

        /// <summary>
        /// 解析截面积字符串为double值
        /// </summary>
        /// <param name="crossSecAreaStr">截面积字符串，格式如"1,5  mm²"</param>
        /// <returns>截面积数值</returns>
        private static double ParseCrossSecArea(string crossSecAreaStr)
        {
            if (string.IsNullOrEmpty(crossSecAreaStr))
            {
                return 0.0;
            }

            // 移除单位和多余空格
            var cleanStr = crossSecAreaStr.Replace("mm²", "").Replace("mm2", "").Trim();

            // 处理逗号作为小数分隔符的情况
            cleanStr = cleanStr.Replace(',', '.');

            if (double.TryParse(cleanStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }

            return 0.0;
        }
    }

    /// <summary>
    /// 连接点数据模型
    /// </summary>
    public class ConnectionPointData
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("wiringDirection")]
        public string WiringDirection { get; set; } = string.Empty;

        [JsonPropertyName("cableEndProcessing")]
        public string CableEndProcessing { get; set; } = string.Empty;
    }

    /// <summary>
    /// 元件位置数据模型
    /// </summary>
    
    public class ElementLocationData
    {
        private string _component = string.Empty;

        [JsonPropertyName("seqNo")]
        public string SeqNo { get; set; } = string.Empty;

        [JsonPropertyName("textContent")]
        public string Component
        {
            get => _component;
            set => _component = value?.Trim() ?? string.Empty;  // 自动清理空格
        }

        // 字符串属性用于JSON反序列化
        [JsonPropertyName("coordinateX")]
        public string CoordinateXStr { get; set; } = string.Empty;

        [JsonPropertyName("coordinateY")]
        public string CoordinateYStr { get; set; } = string.Empty;

        // 计算属性，将字符串转换为double
        [JsonIgnore]
        public double CoordinateX => ParseCoordinate(CoordinateXStr);

        [JsonIgnore]
        public double CoordinateY => ParseCoordinate(CoordinateYStr);

        // 修改：将direction改为字符串类型用于JSON反序列化
        [JsonPropertyName("direction")]
        public string DirectionStr { get; set; } = string.Empty;

        // 添加：计算属性，将字符串转换为int
        [JsonIgnore]
        public int? Direction => ParseDirection(DirectionStr);

        [JsonPropertyName("pageDescription")]
        public string PageDescription { get; set; } = string.Empty;

        /// <summary>
        /// 元件符号
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;


        private static double ParseCoordinate(string coordinateStr)
        {
            if (string.IsNullOrWhiteSpace(coordinateStr))
                return 0.0;

            if (double.TryParse(coordinateStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
                return result;

            return 0.0;
        }

        // 新增：解析direction字符串的方法
        private static int? ParseDirection(string directionStr)
        {
            if (string.IsNullOrWhiteSpace(directionStr))
                return null;

            // 移除度数符号并尝试解析
            var cleanStr = directionStr.Replace("°", "").Trim();

            if (int.TryParse(cleanStr, out int result))
                return result;

            return null;
        }
    }

    /// <summary>
    /// 元件库数据模型
    /// </summary>
    public class ComponentLibraryData
    {
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;

        [JsonPropertyName("component")]
        public string? Component { get; set; }

        [JsonPropertyName("streamType")]
        public string StreamType { get; set; } = string.Empty;

        [JsonPropertyName("model")]
        public string? Model { get; set; }

        // 字符串属性用于JSON反序列化，支持null值
        [JsonPropertyName("dimensionsHeight")]
        public string? DimensionsHeightStr { get; set; }

        [JsonPropertyName("dimensionsWidth")]
        public string? DimensionsWidthStr { get; set; }

        // 计算属性，将字符串转换为double
        [JsonIgnore]
        public double DimensionsHeight => ParseDimension(DimensionsHeightStr);

        [JsonIgnore]
        public double DimensionsWidth => ParseDimension(DimensionsWidthStr);

        [JsonPropertyName("flowDirection")]
        public string? FlowDirection { get; set; } 

        [JsonPropertyName("terminalsHead")]
        public string? TerminalsHead { get; set; }

        [JsonPropertyName("terminalsTail")]
        public string? TerminalsTail { get; set; }

        private static double ParseDimension(string? dimensionStr)
        {
            if (string.IsNullOrWhiteSpace(dimensionStr))
                return 0.0;

            if (double.TryParse(dimensionStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
                return result;

            return 0.0;
        }
    }
}