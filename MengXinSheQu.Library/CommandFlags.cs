namespace MengXinSheQu.Library
{
    /// <summary>
    /// 命令类型
    /// </summary>
    [Flags]
    public enum CommandFlags
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 客户端控制台
        /// </summary>
        Client = 1,
        /// <summary>
        /// RA面板
        /// </summary>
        RemoteAdmin = 2,
        /// <summary>
        /// 服务端控制台
        /// </summary>
        Console = 4,
    }
}
