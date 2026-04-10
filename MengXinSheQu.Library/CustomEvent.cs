using LabApi.Events.CustomHandlers;
using MengXinSheQu.Library.EventBus;

namespace MengXinSheQu.Library
{
    /// <summary>
    /// 用于处理游戏事件的抽象类
    /// </summary>
    public abstract class CustomEvent : CustomEventsHandler, IEventHandler
    {
        /// <inheritdoc/>
        public void OnRegister()
        {
            CustomHandlersManager.RegisterEventsHandler(this);
            OnRegisterEvents();
        }
        /// <inheritdoc/>
        public void OnUnregister()
        {
            CustomHandlersManager.UnregisterEventsHandler(this);
            OnUnregisterEvents();
        }
        /// <summary>
        /// 当事件注册的时候自动调用该方法
        /// </summary>
        protected virtual void OnRegisterEvents()
        {

        }
        /// <summary>
        /// 当事件注销的时候自动调用该方法
        /// </summary>
        protected virtual void OnUnregisterEvents()
        {

        }
    }
}
