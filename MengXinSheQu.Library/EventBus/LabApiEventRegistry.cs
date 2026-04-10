using LabApi.Events;
using LabApi.Features.Console;
using LabApi.Loader;
using MengXinSheQu.Library.Attributes;
using System.Reflection;

namespace MengXinSheQu.Library.EventBus
{
    internal class LabApiEventRegistry : CustomEvent
    {
        private readonly List<LabApiRegistrantionInfo> _methods = [];
        private readonly List<LabApiRegistrantionElement> _registrations = [];
        protected override void OnRegisterEvents()
        {
            Scan();
            RegisterEvents();
        }
        protected override void OnUnregisterEvents()
        {
            foreach (var elem in _registrations)
            {
                try
                {
                    elem.Event.RemoveEventHandler(null, elem.Handler);
                }
                catch { }
            }
            _registrations.Clear();
        }
        private void Scan()
        {
            foreach (var asm in PluginLoader.Plugins.Values)
                foreach (var type in asm.GetTypes())
                {
                    if (!type.IsClass || !type.IsDefined(typeof(LabApiEventHandlerAttribute), false))
                        continue;

                    var methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                                                  BindingFlags.Instance | BindingFlags.Static)
                                      .Where(m => m.IsDefined(typeof(LabApiEventAttribute), false))
                                      .ToList();
                    if (methods.Count == 0) continue;

                    object? instance = null;
                    foreach (var method in methods)
                    {
                        var attr = method.GetCustomAttribute<LabApiEventAttribute>()!;
                        var parameters = method.GetParameters();

                        if (TryCreateRegistrationInfo(type, method, attr, parameters, ref instance, out var info))
                            _methods.Add(info);
                    }
                }
        }

        private void RegisterEvents()
        {
            OnUnregisterEvents();

            // TargetEventName != null
            foreach (var info in _methods.Where(m => m.TargetEventName != null))
            {
                var evt = ResolveExactEvent(info);
                if (evt != null)
                    TryRegister(evt, info);
            }

            // TargetType != null && TargetEventName == null
            foreach (var info in _methods.Where(m => m.TargetType != null && m.TargetEventName == null))
            {
                var evt = FindMatchingEvent(info.TargetType!, info.EventArgsType);
                if (evt != null)
                    TryRegister(evt, info);
            }

            // TargetType == null && TargetEventName == null
            foreach (var info in _methods.Where(m => m.TargetType == null && m.TargetEventName == null))
            {
                var evt = FindMatchingEventInNamespace(info.EventArgsType);
                if (evt != null)
                    TryRegister(evt, info);
            }
        }

        private void TryRegister(EventInfo evt, LabApiRegistrantionInfo info)
        {
            try
            {
                var handler = Delegate.CreateDelegate(evt.EventHandlerType, info.Instance, info.Method);
                evt.AddEventHandler(null, handler);
                _registrations.Add(new LabApiRegistrantionElement(evt, handler));
            }
            catch (Exception ex)
            {
                Logger.Error($"注册失败：{evt.DeclaringType?.Name}.{evt.Name} 绑定 {info.Method.Name} 时出错：{ex.Message}");
            }
        }
        public static bool TryCreateRegistrationInfo(
            Type declaringType,
            MethodInfo method,
            LabApiEventAttribute attr,
            ParameterInfo[] parameters,
            ref object? instance,
            out LabApiRegistrantionInfo info)
        {
            info = null!;
            bool isStatic = method.IsStatic;
            Type? firstParamType = parameters.Length > 0 ? parameters[0].ParameterType : null;

            // HandlerType != null && !string.IsNullOrEmpty(EventName)
            if (attr.HandlerType != null && !string.IsNullOrEmpty(attr.EventName))
            {
                info = new LabApiRegistrantionInfo
                {
                    Instance = isStatic ? null : (instance ??= Activator.CreateInstance(declaringType)),
                    Method = method,
                    TargetType = attr.HandlerType,
                    TargetEventName = attr.EventName,
                    EventArgsType = firstParamType,
                    IsStatic = isStatic,
                    ExactMatch = true
                };
                return true;
            }

            // HandlerType != null && string.IsNullOrEmpty(EventName)
            if (attr.HandlerType != null && string.IsNullOrEmpty(attr.EventName))
            {
                if (firstParamType != null && typeof(EventArgs).IsAssignableFrom(firstParamType))
                {
                    info = new LabApiRegistrantionInfo
                    {
                        Instance = isStatic ? null : (instance ??= Activator.CreateInstance(declaringType)),
                        Method = method,
                        TargetType = attr.HandlerType,
                        TargetEventName = null,
                        EventArgsType = firstParamType,
                        IsStatic = isStatic,
                        ExactMatch = false
                    };
                    return true;
                }
                return false;
            }

            // HandlerType == null && !string.IsNullOrEmpty(EventName)
            if (attr.HandlerType == null && !string.IsNullOrEmpty(attr.EventName))
            {
                info = new LabApiRegistrantionInfo
                {
                    Instance = isStatic ? null : (instance ??= Activator.CreateInstance(declaringType)),
                    Method = method,
                    TargetType = null,
                    TargetEventName = attr.EventName,
                    EventArgsType = firstParamType,
                    IsStatic = isStatic,
                    ExactMatch = true
                };
                return true;
            }

            // HandlerType == null && !string.IsNullOrEmpty(EventName)
            if (attr.HandlerType == null && string.IsNullOrEmpty(attr.EventName))
            {
                if (firstParamType != null && typeof(EventArgs).IsAssignableFrom(firstParamType))
                {
                    info = new LabApiRegistrantionInfo
                    {
                        Instance = isStatic ? null : (instance ??= Activator.CreateInstance(declaringType)),
                        Method = method,
                        TargetType = null,
                        TargetEventName = null,
                        EventArgsType = firstParamType,
                        IsStatic = isStatic,
                        ExactMatch = false
                    };
                    return true;
                }
            }

            return false;
        }
        /// <summary>
        /// 判断委托是否为<see cref="LabEventHandler"/>或<see cref="LabEventHandler{TEventArgs}"/>
        /// </summary>
        /// <param name="delegateType">委托的<see cref="Type"/></param>
        /// <param name="expectedEventArgsType"></param>
        /// <returns></returns>
        public static bool IsMatchingLabEventHandler(Type delegateType, Type? expectedEventArgsType)
        {
            //LabEventHandler
            if (expectedEventArgsType == null)
            {
                return delegateType == typeof(LabEventHandler);
            }
            //LabEventHandler<T>
            if (delegateType.IsGenericType && delegateType.GetGenericTypeDefinition() == typeof(LabEventHandler<>))
            {
                var genericArg = delegateType.GetGenericArguments()[0];
                return genericArg == expectedEventArgsType;
            }
            return false;
        }
        private static Type? FindEventHolderByEventName(string eventName, Type? expectedEventArgsType)
        {
            var asm = typeof(PluginLoader).Assembly;
            var eventTypes = asm.GetTypes().Where(t => t.IsClass && t.Namespace == "LabApi.Events.Handlers");
            foreach (var eventType in eventTypes)
            {
                var evt = eventType.GetEvent(eventName, BindingFlags.Public | BindingFlags.Static);
                if (evt == null) continue;
                if (IsMatchingLabEventHandler(evt.EventHandlerType, expectedEventArgsType))
                    return eventType;
            }
            return null;
        }
        private static EventInfo? FindMatchingEvent(Type eventHolder, Type? eventArgsType)
        {
            return eventHolder.GetEvents(BindingFlags.Public | BindingFlags.Static)
                .FirstOrDefault(evt => IsMatchingLabEventHandler(evt.EventHandlerType, eventArgsType));
        }
        private static EventInfo? FindMatchingEventInNamespace(Type? eventArgsType)
        {
            var asm = typeof(PluginLoader).Assembly;
            var eventTypes = asm.GetTypes().Where(t => t.IsClass && t.Namespace == "LabApi.Events.Handlers");
            foreach (var eventType in eventTypes)
            {
                var evt = FindMatchingEvent(eventType, eventArgsType);
                if (evt != null) return evt;
            }
            return null;
        }
        private static EventInfo? ResolveExactEvent(LabApiRegistrantionInfo info)
        {
            Type? eventHolder = info.TargetType;
            if (eventHolder == null)
            {
                eventHolder = FindEventHolderByEventName(info.TargetEventName!, info.EventArgsType);
                if (eventHolder == null)
                {
                    Logger.Error($"未找到名称为 {info.TargetEventName} 的事件");
                    return null;
                }
            }

            var evt = eventHolder.GetEvent(info.TargetEventName!, BindingFlags.Public | BindingFlags.Static);
            if (evt == null)
            {
                Logger.Error($"未找到事件 {eventHolder.Name}.{info.TargetEventName}");
                return null;
            }
            if (!IsMatchingLabEventHandler(evt.EventHandlerType, info.EventArgsType))
            {
                Logger.Error($"事件 {eventHolder.Name}.{info.TargetEventName} 的委托类型与方法的参数不匹配");
                return null;
            }

            return evt;
        }
    }
}