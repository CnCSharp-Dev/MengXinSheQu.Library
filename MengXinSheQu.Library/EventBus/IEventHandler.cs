namespace MengXinSheQu.Library.EventBus
{
    /// <summary>
    /// 提供自动化事件注册/注销
    /// 
    /// </summary>
    public interface IEventHandler
    {
        /// <summary>
        /// 当插件注册时调用此方法
        /// </summary>
        void OnRegister();
        /// <summary>
        /// 当插件注销时调用此方法
        /// </summary>
        void OnUnregister();
    }
}
