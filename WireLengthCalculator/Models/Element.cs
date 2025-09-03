using System.Text.Json.Serialization;

namespace WireLengthCalculator.Models
{
    /// <summary>
    /// 元件信息模型
    /// </summary>
    public class Element
    {
        /// <summary>
        /// 元件名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 元件类型
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// X坐标
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Y坐标
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// 角度 (0, 90, 180, 270)
        /// </summary>
        public int Angle { get; set; }

        /// <summary>
        /// 宽度
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// 高度
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// 是否为端子排
        /// </summary>
        public bool IsTerminalBlock { get; set; }

        /// <summary>
        /// 端子排起始位置
        /// </summary>
        public int? StartTerminal { get; set; }

        /// <summary>
        /// 端子排结束位置
        /// </summary>
        public int? EndTerminal { get; set; }

        /// <summary>
        /// 组件库信息
        /// </summary>
        public ComponentLibraryData? ComponentLibrary { get; set; }

        /// <summary>
        /// 元件中心X坐标
        /// </summary>
        public double CenterX { get; set; }

        /// <summary>
        /// 元件中心Y坐标
        /// </summary>
        public double CenterY { get; set; }

        /// <summary>
        /// 获取标准化角度
        /// </summary>
        public int NormalizedAngle => ((Angle % 360) + 360) % 360;
    }
}