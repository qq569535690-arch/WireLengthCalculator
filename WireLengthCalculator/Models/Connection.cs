namespace WireLengthCalculator.Models
{
    /// <summary>
    /// 连接信息
    /// </summary>
    public class Connection
    {
        /// <summary>
        /// 连接ID
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// 源连接点
        /// </summary>
        public ConnectionPoint Source { get; set; } = new();

        /// <summary>
        /// 目标连接点
        /// </summary>
        public ConnectionPoint Target { get; set; } = new();

        /// <summary>
        /// 计算得到的线长
        /// </summary>
        public double CalculatedLength { get; set; }

        /// <summary>
        /// 补偿长度
        /// </summary>
        public double CompensationLength { get; set; }

        /// <summary>
        /// 线缆颜色或编号
        /// </summary>
        public string WireColorOrNumber { get; set; } = string.Empty;

        /// <summary>
        /// 横截面积
        /// </summary>
        public double CrossSectionArea { get; set; }

        /// <summary>
        /// 是否计算成功
        /// </summary>
        public bool IsCalculated { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string? ErrorMessage { get; set; }


    }
}