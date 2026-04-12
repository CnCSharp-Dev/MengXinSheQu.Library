using CommandSystem;

namespace MengXinSheQu.Library
{
    /// <summary>
    /// 为命令提供标准接口
    /// </summary>
    public interface IStandardCommand : ICommand
    {
        /// <summary>
        /// 命令类型
        /// </summary>
        public abstract CommandFlags CommandType { get; }
    }
}
