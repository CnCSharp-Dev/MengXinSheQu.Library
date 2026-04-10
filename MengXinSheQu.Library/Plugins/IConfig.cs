namespace MengXinSheQu.Library.Plugins
{
    /// <summary>
    /// 支持本API自动处理的配置文件
    /// </summary>
    public interface IConfig
    {
        /// <summary>
        /// 启动Debug模式，如果启动则会在提供的日志封装类里显示Debug项
        /// </summary>
        public bool Debug { get; set; }
    }
}
