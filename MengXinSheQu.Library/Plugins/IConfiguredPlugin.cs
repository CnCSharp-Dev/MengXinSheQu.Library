using MengXinSheQu.Library.Loggers;

namespace MengXinSheQu.Library.Plugins
{
    /// <summary>
    /// 用于让<see cref="UtilLogger.Debug(object)"/>判断这个插件是否启动Debug模式
    /// </summary>
    public interface IConfiguredPlugin
    {
        /// <summary>
        /// 该插件是否启动Debug模式
        /// </summary>
        public bool Debug { get; }
    }
}
