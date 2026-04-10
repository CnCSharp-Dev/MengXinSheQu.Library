using LabApi.Loader;
using MEC;
using MengXinSheQu.Library.Attributes;
using MengXinSheQu.Library.Extensions;
using MengXinSheQu.Library.Loggers;

namespace MengXinSheQu.Library.EventBus
{
    /// <summary>
    /// <see cref="BroadcastMethodAttribute"/>的<see langword="EventBus"/>管理器
    /// </summary>
    public class BroadcastMethod : CustomEvent
    {
        private static readonly Dictionary<string, List<Action>> _methods = [];
        /// <summary>
        /// 插件初始化时调用的标签
        /// </summary>
        public const string Init = "lib_init";
        /// <summary>
        /// 回合开始时调用的标签
        /// </summary>
        public const string RoundStart = "lib_roundstart";
        /// <summary>
        /// 回合等待时调用的标签
        /// </summary>
        public const string WaitingForPlayers = "lib_lobby";
        /// <summary>
        /// 插件初始化延迟0秒时调用的标签
        /// </summary>
        public const string YieldInit = "lib_yield_init";
        /// <inheritdoc/>
        protected override void OnRegisterEvents()
        {
            _methods.Clear();

            var asm = PluginLoader.Plugins.Values.ToList();

            if (Plugin.Instance != null && Plugin.Instance.Assembly != null)
            {
                if (!asm.Contains(Plugin.Instance.Assembly))
                    asm.Add(Plugin.Instance.Assembly);
            }

            asm.ForEach(x =>
            {
                x.GetTypes().ForEach(y =>
                {
                    foreach (var method in y.GetMethods())
                    {
                        if (method.IsStatic && method.TryGetCustomAttribute<BroadcastMethodAttribute>(out var attribute))
                        {
                            if (!_methods.ContainsKey(attribute.TargetTag))
                                _methods[attribute.TargetTag] = [];

                            _methods[attribute.TargetTag].Add(new(() =>
                            {
                                method.Invoke(null, []);
                            }));
                        }
                    }
                });
            });

            BroadcastAll(Init);
            Timing.CallDelayed(0f, () => BroadcastAll(YieldInit));
        }
        /// <inheritdoc/>
        public override void OnServerWaitingForPlayers()
        {
            BroadcastAll(WaitingForPlayers);
        }
        /// <inheritdoc/>
        public override void OnServerRoundStarted()
        {
            BroadcastAll(RoundStart);
        }
        /// <summary>
        /// 向所有携带<see cref="BroadcastMethodAttribute"/>的方法播报一个标签，如果标签符合<see cref="BroadcastMethodAttribute.TargetTag"/>则调用该方法
        /// </summary>
        /// <param name="tag">标签</param>
        public static void BroadcastAll(string tag)
        {
            if (_methods.TryGetValue(tag, out var value))
            {
                value.ForEach(x =>
                {
                    try
                    {
                        x?.Invoke();
                    }
                    catch (Exception ex) { UtilLogger.Error($"执行{tag}失败，原因:{ex}"); }
                });
            }
        }
    }
}
