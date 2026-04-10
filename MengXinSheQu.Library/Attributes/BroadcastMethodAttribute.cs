namespace MengXinSheQu.Library.Attributes
{
    /// <summary>
    /// 声明该方法是广播方法，这个方法必须是静态的无参数方法
    /// </summary>
    /// <param name="targetTag">标签</param>
    [AttributeUsage(AttributeTargets.Method)]
    public class BroadcastMethodAttribute(string targetTag) : Attribute
    {
        /// <summary>
        /// 标签
        /// </summary>
        public string TargetTag { get; set; } = targetTag;
    }
}
