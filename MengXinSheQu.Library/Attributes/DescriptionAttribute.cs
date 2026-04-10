namespace MengXinSheQu.Library.Attributes
{
    /// <summary>
    /// 注释特性，该特性仅用于对方法/文档进行编译性注释
    /// </summary>
    /// <param name="desc">注释文本</param>
    public class DescriptionAttribute(string desc) : Attribute
    {
        /// <summary>
        /// 当前的注释
        /// </summary>
        public string Description { get; set; } = desc;
    }
}
