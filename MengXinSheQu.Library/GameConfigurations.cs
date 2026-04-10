namespace MengXinSheQu.Library
{
    /// <summary>
    /// 游戏配置文件的项集合
    /// </summary>
    public static class GameConfigurations
    {
        /// <summary>
        /// 出生保护时间
        /// </summary>
        public static float SpawnProtectTime => GameCore.ConfigFile.ServerConfig.GetFloat("spawn_protect_time", 40f);
    }
}
