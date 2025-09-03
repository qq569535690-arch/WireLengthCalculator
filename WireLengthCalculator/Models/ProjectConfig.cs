using System.Text.Json.Serialization;

namespace WireLengthCalculator.Models
{
    /// <summary>
    /// 项目配置信息
    /// </summary>
    public class ProjectConfig
    {
        /// <summary>
        /// 工程设计名称
        /// </summary>
        public string WorkDesignName { get; set; } = string.Empty;

        /// <summary>
        /// 前后距离（字符串）
        /// </summary>
        [JsonPropertyName("frontBackDistance")]
        public string FrontBackDistanceStr { get; set; } = "0";

        /// <summary>
        /// 前后距离（数字）
        /// </summary>
        [JsonIgnore]
        public double FrontBackDistance => double.TryParse(FrontBackDistanceStr, out var value) ? value : 0;

        /// <summary>
        /// 安装柜宽度（字符串）
        /// </summary>
        [JsonPropertyName("installCabinetWidth")]
        public string InstallCabinetWidthStr { get; set; } = "0";

        /// <summary>
        /// 安装柜宽度（数字）
        /// </summary>
        [JsonIgnore]
        public double InstallCabinetWidth => double.TryParse(InstallCabinetWidthStr, out var value) ? value : 0;

        /// <summary>
        /// 安装柜高度（字符串）
        /// </summary>
        [JsonPropertyName("installCabinetHeight")]
        public string InstallCabinetHeightStr { get; set; } = "0";

        /// <summary>
        /// 安装柜高度（数字）
        /// </summary>
        [JsonIgnore]
        public double InstallCabinetHeight => double.TryParse(InstallCabinetHeightStr, out var value) ? value : 0;

        /// <summary>
        /// 补偿长度（字符串）
        /// </summary>
        [JsonPropertyName("compensateLength")]
        public string CompensateLengthStr { get; set; } = "0";

        /// <summary>
        /// 补偿长度（数字）
        /// </summary>
        [JsonIgnore]
        public double CompensateLength => double.TryParse(CompensateLengthStr, out var value) ? value : 0;

        /// <summary>
        /// 两端预留长度（每端，字符串）
        /// </summary>
        [JsonPropertyName("endReservePerSide")]
        public string EndReservePerSideStr { get; set; } = "0";

        /// <summary>
        /// 两端预留长度（每端，数字）
        /// </summary>
        [JsonIgnore]
        public double EndReservePerSide => double.TryParse(EndReservePerSideStr, out var value1) ? value1 : 0;

        /// <summary>
        /// 贴边走线偏移（每端一次，字符串）
        /// </summary>
        [JsonPropertyName("edgeOffset")]
        public string EdgeOffsetStr { get; set; } = "0";

        /// <summary>
        /// 贴边走线偏移（每端一次，数字）
        /// </summary>
        [JsonIgnore]
        public double EdgeOffset => double.TryParse(EdgeOffsetStr, out var value2) ? value2 : 0;

        /// <summary>
        /// 同行补偿（字符串）
        /// </summary>
        [JsonPropertyName("sameRowCompensation")]
        public string SameRowCompensationStr { get; set; } = "0";

        /// <summary>
        /// 同行补偿（数字）
        /// </summary>
        [JsonIgnore]
        public double SameRowCompensation => double.TryParse(SameRowCompensationStr, out var value3) ? value3 : 0;

        /// <summary>
        /// 同行判定阈值（基于Y差值，字符串）
        /// </summary>
        [JsonPropertyName("sameRowThreshold")]
        public string SameRowThresholdStr { get; set; } = "0";

        /// <summary>
        /// 同行判定阈值（数字）
        /// </summary>
        [JsonIgnore]
        public double SameRowThreshold => double.TryParse(SameRowThresholdStr, out var value4) ? value4 : 0;

        /// <summary>
        /// 跨前后板额外预留（字符串）
        /// </summary>
        [JsonPropertyName("panelCrossingReserve")]
        public string PanelCrossingReserveStr { get; set; } = "0";

        /// <summary>
        /// 跨前后板额外预留（数字）
        /// </summary>
        [JsonIgnore]
        public double PanelCrossingReserve => double.TryParse(PanelCrossingReserveStr, out var value5) ? value5 : 0;

        /// <summary>
        /// 拐角预留（每个90度拐角，字符串）
        /// </summary>
        [JsonPropertyName("cornerReserve")]
        public string CornerReserveStr { get; set; } = "0";

        /// <summary>
        /// 拐角预留（每个90度拐角，数字）
        /// </summary>
        [JsonIgnore]
        public double CornerReserve => double.TryParse(CornerReserveStr, out var value6) ? value6 : 0;

        /// <summary>
        /// 四舍五入步长（例如10表示按10mm进位，字符串）
        /// </summary>
        [JsonPropertyName("roundingStep")]
        public string RoundingStepStr { get; set; } = "1";

        /// <summary>
        /// 四舍五入步长（数字）
        /// </summary>
        [JsonIgnore]
        public double RoundingStep => double.TryParse(RoundingStepStr, out var value7) ? value7 : 1;

        /// <summary>
        /// 走线策略选择
        /// </summary>
        [JsonPropertyName("wiringStrategy")]
        public string WiringStrategyStr { get; set; } = "manhattan";

        /// <summary>
        /// 走线策略选择（计算属性）
        /// </summary>
        [JsonIgnore]
        public string WiringStrategy => WiringStrategyStr;

        /// <summary>
        /// 是否启用走线槽策略
        /// </summary>
        [JsonPropertyName("enableWiringChannel")]
        public bool EnableWiringChannel { get; set; } = false;

        /// <summary>
        /// 走线槽相邻行判定阈值（字符串）
        /// </summary>
        [JsonPropertyName("wiringChannelNearRowThreshold")]
        public string WiringChannelNearRowThresholdStr { get; set; } = "80";

        /// <summary>
        /// 走线槽相邻行判定阈值（数字）
        /// </summary>
        [JsonIgnore]
        public double WiringChannelNearRowThreshold => double.TryParse(WiringChannelNearRowThresholdStr, out var value8) ? value8 : 80;

        /// <summary>
        /// 走线槽同行判定阈值（字符串）
        /// </summary>
        [JsonPropertyName("wiringChannelSameRowThreshold")]
        public string WiringChannelSameRowThresholdStr { get; set; } = "80";

        /// <summary>
        /// 走线槽同行判定阈值（数字）
        /// </summary>
        [JsonIgnore]
        public double WiringChannelSameRowThreshold => double.TryParse(WiringChannelSameRowThresholdStr, out var value9) ? value9 : 80;

        /// <summary>
        /// 走线槽同行补偿（字符串）
        /// </summary>
        [JsonPropertyName("wiringChannelSameRowCompensation")]
        public string WiringChannelSameRowCompensationStr { get; set; } = "300";

        /// <summary>
        /// 走线槽同行补偿（数字）
        /// </summary>
        [JsonIgnore]
        public double WiringChannelSameRowCompensation => double.TryParse(WiringChannelSameRowCompensationStr, out var value10) ? value10 : 300;

        /// <summary>
        /// 走线槽绕行补偿（字符串）
        /// </summary>
        [JsonPropertyName("wiringChannelDetourCompensation")]
        public string WiringChannelDetourCompensationStr { get; set; } = "200";

        /// <summary>
        /// 走线槽绕行补偿（数字）
        /// </summary>
        [JsonIgnore]
        public double WiringChannelDetourCompensation => double.TryParse(WiringChannelDetourCompensationStr, out var value11) ? value11 : 200;
    }
}