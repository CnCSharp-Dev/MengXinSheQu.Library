namespace MengXinSheQu.Library.Plugins.Example
{
    /// <summary>
    /// 一个示例Config，可以快速实现简易的配置文件项
    /// </summary>
    public class ExampleConfig : IConfig
    {
        /// <inheritdoc/>
        public bool Debug { get; set; } = false;
    }
}
