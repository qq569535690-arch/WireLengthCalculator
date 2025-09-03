namespace WireLengthCalculator.Models
{
    /// <summary>
    /// 元件库信息模型
    /// </summary>
    public class ComponentLibrary
    {
        /// <summary>
        /// 符号
        /// </summary>
        public string Symbol { get; set; } = string.Empty;

        /// <summary>
        /// 元件名称
        /// </summary>
        public string ComponentName { get; set; } = string.Empty;

        /// <summary>
        /// 主流类型
        /// </summary>
        public string MainFlowType { get; set; } = string.Empty;

        /// <summary>
        /// 型号
        /// </summary>
        public string Model { get; set; } = string.Empty;

        /// <summary>
        /// 高度
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// 宽度
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// 尺寸宽度（端子间距）
        /// </summary>
        public double DimensionsWidth { get; set; }

        /// <summary>
        /// 流向
        /// </summary>
        public string FlowDirection { get; set; } = string.Empty;

        /// <summary>
        /// 头部端子
        /// </summary>
        public string HeadTerminals { get; set; } = string.Empty;

        /// <summary>
        /// 尾部端子
        /// </summary>
        public string TailTerminals { get; set; } = string.Empty;
    }
}