namespace MengXinSheQu.Library.Attributes
{
    /// <summary>
    /// 标记方法为事件处理方法，支持自动注册到LabAPI事件
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class LabApiEventAttribute : Attribute
    {
        /// <summary>
        /// 事件处理类类型，为<see langword="null"/>时自动扫描命名空间
        /// </summary>
        public Type? HandlerType { get; }
        /// <summary>
        /// 事件名称，为空时按泛型参数自动匹配
        /// </summary>
        public string EventName { get; }
        /// <summary>
        /// 完全指定事件处理类和事件名称
        /// </summary>
        /// <param name="type">事件处理类类型</param>
        /// <param name="eventName">事件名称</param>
        public LabApiEventAttribute(Type? type, string eventName)
        {
            HandlerType = type;
            EventName = eventName;
        }
        /// <summary>
        /// 指定事件处理类，事件名自动匹配
        /// </summary>
        /// <param name="type">事件处理类类型</param>
        public LabApiEventAttribute(Type? type)
        {
            HandlerType = type;
            EventName = "";
        }
        /// <summary>
        /// 指定事件名称，自动查找事件处理类
        /// </summary>
        /// <param name="eventName">事件名称</param>
        public LabApiEventAttribute(string eventName)
        {
            HandlerType = null;
            EventName = eventName;
        }
        /// <summary>
        /// 完全自动模式：在命名空间中按泛型参数匹配
        /// </summary>
        public LabApiEventAttribute()
        {
            HandlerType = null;
            EventName = "";
        }
    }
}