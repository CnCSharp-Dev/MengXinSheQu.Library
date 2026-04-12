namespace MengXinSheQu.Library
{
    /// <summary>
    /// 标准的简易命令
    /// </summary>
    public abstract class StandardCommand : CustomCommand, IStandardCommand
    {
        /// <summary>
        /// 命令类型
        /// </summary>
        public abstract CommandFlags CommandType { get; }
        /// <summary>
        /// 父命令的<see cref="Type"/>
        /// </summary>
        public virtual Type? ParentType { get; } = null;
    }
}
