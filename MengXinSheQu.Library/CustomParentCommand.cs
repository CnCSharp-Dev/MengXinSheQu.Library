using CommandSystem;

namespace MengXinSheQu.Library
{
    /// <summary>
    /// 用于实现简单的父命令
    /// </summary>
    public abstract class CustomParentCommand : ParentCommand, IUsageProvider
    {
        /// <summary>
        /// 参数
        /// </summary>
        public virtual string[] Usage => [];
        /// <summary>
        /// 命令别名
        /// </summary>
        public override string[] Aliases => [];
        /// <summary>
        /// 命令信息
        /// </summary>
        public override string Description => string.Empty;
        /// <summary>
        /// 当命令加载的时候调用该方法
        /// </summary>
        public override void LoadGeneratedCommands()
        {

        }
        /// <summary>
        /// 该方法为<see cref="ExecuteCommand(List{string}, CommandSender, out string)"/>提供基础，不要随便重写此方法
        /// </summary>
        /// <param name="arguments"></param>
        /// <param name="sender"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        public override bool ExecuteParent(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            try
            {
                bool result;
                if (arguments.Count == 0)
                {
                    result = ExecuteCommand([], (CommandSender)sender, out response);
                    return result;
                }
                else
                {
                    result = ExecuteCommand(arguments.Where(x => !string.IsNullOrEmpty(x)).ToList(), (CommandSender)sender, out response);
                    return result;
                }
            }
            catch (Exception ex)
            {
                response = ex.ToString();
                return false;
            }
        }
        /// <summary>
        /// 当命令被执行时调用此方法
        /// </summary>
        /// <param name="commandArguments">命令参数</param>
        /// <param name="sender">命令发送者</param>
        /// <param name="response">命令返回信息</param>
        /// <returns>执行是否执行成功，返回<see langword="true"/>则代表执行成功</returns>
        public virtual bool ExecuteCommand(List<string> commandArguments, CommandSender sender, out string response)
        {
            response = "这不是命令!";
            return false;
        }
        /// <inheritdoc/>
        public override string ToString()
        {
            return $"{Command}[Args:{Aliases.Count()}](Desc:{Description})";
        }
        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            if (obj is ICommand command)
            {
                return command.Command == Command;
            }
            return false;
        }
        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
