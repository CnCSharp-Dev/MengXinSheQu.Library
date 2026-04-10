namespace MengXinSheQu.Library.Attributes
{
    /// <summary>
    /// 标记类为允许自动<see cref="LabApiEventAttribute"/>特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class LabApiEventHandlerAttribute : Attribute
    {

    }
}
