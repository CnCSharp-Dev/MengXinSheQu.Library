namespace MengXinSheQu.Library
{
    /// <summary>
    /// 标准的简易父命令
    /// </summary>
    public abstract class StandardParentCommand : CustomParentCommand, IStandardCommand
    {
        /// <summary>
        /// 命令类型
        /// </summary>
        public CommandFlags CommandType { get; } = CommandFlags.None;
    }
}
