using LabApi.Loader.Features.Plugins.Enums;
using MengXinSheQu.Library.EventBus;
using MengXinSheQu.Library.Plugins;
using MengXinSheQu.Library.Plugins.Example;

namespace MengXinSheQu.Library
{
    internal class Plugin : ConfiguredPlugin<ExampleConfig>
    {
        public override string Name => "MengXinSheQu.Library";
        public override string Description => "为SCP:SL提供的LabAPI的方法/类拓展库";
        public override string Author => "史蒂夫";
        public override LoadPriority Priority => LoadPriority.Lowest;
        public static Plugin? Instance { get; private set; }
        public override void Enable()
        {
            Instance = this;
            EventManager.Init();
            EventManager.RegisterAll();
        }
        public override void Disable()
        {
            EventManager.UnregisterAll();
            Instance = null;
        }
    }
}
