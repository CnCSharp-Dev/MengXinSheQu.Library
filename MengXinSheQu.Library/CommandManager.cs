using System.Reflection;
using CommandSystem;
using LabApi.Loader;
using LabApi.Loader.Features.Misc;
using MengXinSheQu.Library.Attributes;
using MengXinSheQu.Library.EventBus;
using MengXinSheQu.Library.Loggers;
using PoolingLib.Pools;

namespace MengXinSheQu.Library
{
    /// <summary>
    /// 自定义的<see cref="StandardCommand"/>注册/注销管理器
    /// </summary>
    public static class CommandManager
    {
        [BroadcastMethod(BroadcastMethod.YieldInit)]
        internal static void Init()
        {
            foreach (var plugin in PluginLoader.Plugins.Keys)
                RegisterCommands(plugin);
        }
        /// <summary>
        /// 日志头名称
        /// </summary>
        public static string Prefix { get; set; } = "[CommandManager]";
        /// <summary>
        /// 每一个<see cref="CommandFlags"/>所对应的<see cref="CommandHandler"/>的<see cref="Type"/>
        /// </summary>
        public static Dictionary<CommandFlags, Type> HandlerTypes { get; } = new()
        {
            [CommandFlags.Console] = typeof(GameConsoleCommandHandler),
            [CommandFlags.RemoteAdmin] = typeof(RemoteAdminCommandHandler),
            [CommandFlags.Client] = typeof(ClientCommandHandler),
        };
        /// <summary>
        /// 从一个<see cref="LabApi.Loader.Features.Plugins.Plugin"/>注册命令
        /// </summary>
        /// <param name="plugin">目标插件</param>
        public static void RegisterCommands(LabApi.Loader.Features.Plugins.Plugin plugin)
        {
            if (!plugin.TryGetLoadedAssembly(out var asm))
                asm = plugin.GetType().Assembly;

            var cms = RegisterCommands(asm);

            if (!CommandLoader.RegisteredCommands.ContainsKey(plugin))
                CommandLoader.RegisteredCommands.Add(plugin, []);

            CommandLoader.RegisteredCommands[plugin] = cms;
        }
        /// <summary>
        /// 从一个程序集注册命令
        /// </summary>
        /// <param name="asm">目标程序集</param>
        /// <returns>返回的<see cref="ICommand"/>列表</returns>
        public static IEnumerable<ICommand> RegisterCommands(this Assembly asm)
        {
            foreach (var type in asm.GetTypes())
            {
                foreach (ICommand command in RegisterCommands(type))
                {
                    yield return command;
                }
            }
        }
        private static IEnumerable<ICommand> RegisterCommands(Type type)
        {
            if (!typeof(IStandardCommand).IsAssignableFrom(type))
                yield break;

            IStandardCommand? command = null;

            try
            {
                if (Activator.CreateInstance(type) is not IStandardCommand cmd)
                {
                    UtilLogger.Error($"{Prefix} 无法获取命令\"{type.Name}\"的实例继承\"{nameof(IStandardCommand)}\".");
                    yield break;
                }
                command = cmd;
            }
            catch (Exception ex)
            {
                UtilLogger.Error($"{Prefix} 无法创建\"{type.Name}\"命令的实例\"{nameof(IStandardCommand)}\":\n{ex}");
                yield break;
            }
            var list = ListPool<CommandFlags>.Pool.Get();

            if (command.CommandType.HasFlag(CommandFlags.Client))
                list.Add(CommandFlags.Client);
            if (command.CommandType.HasFlag(CommandFlags.RemoteAdmin))
                list.Add(CommandFlags.RemoteAdmin);
            if (command.CommandType.HasFlag(CommandFlags.Console))
                list.Add(CommandFlags.Console);

            foreach (var flag in list)
            {
                if (command is StandardCommand standardCommand && standardCommand.CommandType == CommandFlags.None && standardCommand.ParentType != null)
                {
                    foreach (ICommand parent in RegisterCommands(standardCommand.ParentType))
                        yield return parent;
                }
                if (HandlerTypes.TryGetValue(command.CommandType, out var handler))
                {
                    if (!TryRegisterCommand(command, handler))
                        continue;
                    yield return command;
                }
            }
        }
        private static bool TryRegisterCommand(ICommand command, Type commandHandlerType)
        {
            if (!CommandLoader.CommandHandlers.TryGetValue(commandHandlerType, out List<CommandHandler> commandHandlers))
            {
                UtilLogger.Error($"{Prefix} 无法获取\"{command.Command}\"命令的\"{nameof(CommandHandler)}\".");
                return false;
            }
            foreach (CommandHandler commandHandler in commandHandlers)
            {
                try
                {
                    if (commandHandler.AllCommands.Any(x => string.Equals(x.Command, command.Command, StringComparison.OrdinalIgnoreCase)))
                        return true;

                    commandHandler.RegisterCommand(command);

                    if (command is not ParentCommand parentCommand)
                        return true;

                    Type commandType = command.GetType();

                    if (!CommandLoader.CommandHandlers.ContainsKey(commandType))
                        CommandLoader.CommandHandlers[commandType] = [];
                    if (!CommandLoader.CommandHandlers[commandType].Contains(parentCommand))
                        CommandLoader.CommandHandlers[commandType].Add(parentCommand);
                    return true;
                }
                catch (Exception ex)
                {
                    if (!string.IsNullOrWhiteSpace(command.Command))
                    {
                        UtilLogger.Error($"{Prefix} 无法重复注册命令\"{command.Command}\".");
                        return false;
                    }
                    UtilLogger.Error($"{Prefix} 无法注册命令\"{command.Command}\":\n{ex}");
                    return false;
                }
            }
            return true;
        }
    }
}
