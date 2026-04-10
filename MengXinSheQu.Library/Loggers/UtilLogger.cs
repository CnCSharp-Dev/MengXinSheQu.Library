using LabApi.Features.Console;

namespace MengXinSheQu.Library.Loggers
{
    /// <summary>
    /// 专门为本库提供经过扩展的<see cref="Logger"/>
    /// </summary>
    public static class UtilLogger
    {
        /// <summary>
        /// 发送一个Debug信息，如果没有启动Debug则不发送
        /// </summary>
        /// <param name="msg">要发送的信息</param>
        public static void Debug(string msg)
        {
            if (Plugin.Instance != null && Plugin.Instance.Debug)
                Logger.Raw($"[MengXinSheQu.Library] {msg}", ConsoleColor.DarkGreen);
        }
        /// <summary>
        /// 发送一个Info信息
        /// </summary>
        /// <param name="msg">要发送的信息</param>
        public static void Info(string msg)
        {
            Logger.Raw($"[MengXinSheQu.Library] {msg}", ConsoleColor.Cyan);
        }
        /// <summary>
        /// 发送一个Error信息
        /// </summary>
        /// <param name="msg">要发送的信息</param>
        public static void Error(string msg)
        {
            Logger.Raw($"[MengXinSheQu.Library] {msg}", ConsoleColor.Red);
        }
        /// <summary>
        /// 发送一个Warn信息
        /// </summary>
        /// <param name="msg">要发送的信息</param>
        public static void Warn(string msg)
        {
            Logger.Raw($"[MengXinSheQu.Library] {msg}", ConsoleColor.DarkYellow);
        }
    }
}
