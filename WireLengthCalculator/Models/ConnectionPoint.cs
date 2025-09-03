namespace WireLengthCalculator.Models
{
    /// <summary>
    /// 连接点信息
    /// </summary>
    public class ConnectionPoint
    {
        /// <summary>
        /// 元件名称
        /// </summary>
        public string ElementName { get; set; } = string.Empty;

        /// <summary>
        /// 端子名称
        /// </summary>
        // 已移除，使用WiringDirection替代

        /// <summary>
        /// 布线方向
        /// </summary>
        public string WiringDirection { get; set; } = string.Empty;

        /// <summary>
        /// 端子号
        /// </summary>
        public string TerminalNumber { get; set; } = string.Empty;

        /// <summary>
        /// 线名方向
        /// </summary>
        public string LineNameDirection { get; set; } = string.Empty;
    }
}