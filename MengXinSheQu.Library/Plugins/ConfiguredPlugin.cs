using System.Reflection;
using LabApi.Features;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;
using LabApi.Loader.Features.Plugins.Enums;
using MengXinSheQu.Library.Plugins.Example;

namespace MengXinSheQu.Library.Plugins
{
    /// <summary>
    /// 用于实现自定义配置文件的插件基类
    /// <br>继承后你的插件在继承后会被当做插件处理，否则只会作为依赖处理</br>
    /// </summary>
    /// <typeparam name="TConfig">指定的配置文件</typeparam>
    public abstract class ConfiguredPlugin<TConfig> : Plugin<TConfig>, IConfiguredPlugin where TConfig : class, IConfig, new()
    {
        /// <summary>
        /// 当前插件的名称，默认为程序集的名称，当程序集的名称为<see langword="null"/>时则为"MyPlugin"
        /// </summary>
        public override string Name => Assembly == null ? "MyPlugin" : Assembly.GetName().Name;
        /// <summary>
        /// 当前插件的介绍，默认为<see cref="string.Empty"/>
        /// </summary>
        public override string Description => string.Empty;
        /// <summary>
        /// 当前插件的作者，默认为"微软中国"
        /// </summary>
        public override string Author => "微软中国";
        /// <summary>
        /// <typeparamref name="TConfig"/>所指定的单一配置文件的路径
        /// <br>如果想要创建多个配置文件，推荐使用<see cref="ConfigurationLoader.LoadConfig{TConfig}(LabApi.Loader.Features.Plugins.Plugin, string, bool)"/>来进行生成和获取配置文件</br>
        /// </summary>
        public override string ConfigFileName { get => base.ConfigFileName; set => base.ConfigFileName = value; }
        /// <summary>
        /// 插件加载的优先级
        /// </summary>
        public override LoadPriority Priority => base.Priority;
        /// <summary>
        /// 此插件是否被认为是透明(轻型)的
        /// <para>如果插件内容不会影响游戏或改变用户界面(UI)等功能，则该插件可以标记为透明(轻型)，例如: 管理员工具、仅用于提示的自动定时广播/每日消息、日志辅助或其他工具</para>
        /// <para>就算是服务器管理/腐竹等工作人员组织和监督的短期活动(例如使用AutoEvent插件实现的小游戏)使用的影响游戏功能/改变UI等插件，都允许继续使用"透明(轻型)修改"标记</para>
        /// <para>更多信息请阅读CSG文档第5.2条 : <see href="https://scpslgame.com/csg"/></para>
        /// </summary>
        public override bool IsTransparent => base.IsTransparent;
        /// <summary>
        /// 当前插件的版本
        /// </summary>
        public override Version Version => Assembly != null ? Assembly.GetName().Version : new(0, 0, 1);
        /// <summary>
        /// 当前插件所支持的最低LabApi版本，默认支持所有版本。
        /// </summary>
        public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;
        /// <summary>
        /// 当前插件被加载后的程序集
        /// </summary>
        public Assembly? Assembly
        {
            get
            {
                if (_assembly == null)
                    _assembly = Assembly.GetExecutingAssembly();
                return _assembly;
            }
        }
        private Assembly? _assembly;
        /// <inheritdoc/>
        public bool Debug => Config.Debug;
        /// <summary>
        /// 当插件关闭时会调用此方法
        /// </summary>
        public override void Disable()
        {

        }
        /// <summary>
        /// 插件加载的入口方法，当插件被加载时会调用此方法
        /// </summary>
        public override void Enable()
        {

        }
    }
    /// <summary>
    /// 用于实现仅包含Debug项的配置文件的插件基类
    /// <br>继承后你的插件在继承后会被当做插件处理，否则只会作为依赖处理</br>
    /// </summary>
    public abstract class ConfiguredPlugin : ConfiguredPlugin<ExampleConfig>
    {
    }
}
