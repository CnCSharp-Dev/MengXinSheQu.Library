using System.Reflection;
using LabApi.Loader;
using MengXinSheQu.Library.Extensions;

namespace MengXinSheQu.Library.EventBus
{
    /// <summary>
    /// 提供自动事件<see cref="IEventHandler"/>
    /// </summary>
    public static class EventManager
    {
        private static readonly Dictionary<Assembly, List<IEventHandler>> _list = [];
        internal static void Init()
        {
            _list.Clear();

            foreach (var assembly in PluginLoader.Plugins.Values)
            {
                InitAssembly(assembly);
            }
        }
        private static void InitAssembly(Assembly assembly)
        {
            if (!_list.ContainsKey(assembly))
                _list[assembly] = [];

            foreach (var type in assembly.GetTypes())
            {
                try
                {
                    if (typeof(IEventHandler).IsAssignableFrom(type) && !type.IsInterface && type.IsClass && !type.IsAbstract && !type.TryGetCustomAttribute<ObsoleteAttribute>(out _))
                    {
                        IEventHandler handler = (IEventHandler)Activator.CreateInstance(type);
                        if (handler != null)
                        {
                            _list[assembly].Add(handler);
                        }
                    }
                }
                catch { }
            }
        }
        /// <summary>
        /// 注册调用该方法的程序集所有<see cref="IEventHandler"/>
        /// </summary>
        public static void Register()
        {
            var asm = Assembly.GetCallingAssembly();
            if (!_list.TryGetValue(asm, out var handlers))
                InitAssembly(asm);

            foreach (var i in handlers)
            {
                i.OnRegister();
            }
        }
        /// <summary>
        /// 注销调用该方法的程序集所有<see cref="IEventHandler"/>
        /// </summary>
        internal static void Unregister()
        {
            var asm = Assembly.GetCallingAssembly();
            if (!_list.TryGetValue(asm, out var handlers))
                InitAssembly(asm);

            foreach (var i in handlers)
            {
                i.OnUnregister();
            }
        }
        internal static void RegisterAll()
        {
            foreach (var i in _list)
            {
                foreach (var p in i.Value)
                    p.OnRegister();
            }
        }
        internal static void UnregisterAll()
        {
            var asm = Assembly.GetCallingAssembly();
            if (!_list.ContainsKey(asm))
                InitAssembly(asm);

            foreach (var i in _list)
            {
                foreach (var p in i.Value)
                    p.OnUnregister();
            }
        }
    }
}
