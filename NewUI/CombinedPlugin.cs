using System;
using System.ComponentModel;
using Avarta.UI.Data;
using Exiled.API.Features;
using Exiled.API.Interfaces;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Handlers;
using Player = Exiled.Events.Handlers.Player;
using Server = Exiled.Events.Handlers.Server;

namespace 不知道该叫啥
{
    public class Plugin : Plugin<PluginConfig>
    {
        public override string Name => "AvartaHUD";
        public override string Author => "Avarta";
        public override Version Version => new Version(1, 0, 0);

        public static Plugin Instance { get; private set; }
        internal EventHandler Handler { get; private set; }

        public override void OnEnabled()
        {
            Instance = this;
            Handler = new EventHandler();

            // Register EventHandler events
            Player.Spawned += Handler.OnSpawned;
            Server.RoundStarted += Handler.OnRoundStarted;

            // Register NewUI/AvartaUI events
            Avarta.UI.Ui.Register();
            PlayerDataManager.Register();

            Log.Info("[AvartaHUD] 已加载");
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Player.Spawned -= Handler.OnSpawned;
            Server.RoundStarted -= Handler.OnRoundStarted;
            Handler.Unregister();

            Avarta.UI.Ui.Unregister();
            PlayerDataManager.Unregister();

            Handler = null;
            Instance = null;
            base.OnDisabled();
        }
    }

    public class PluginConfig : IConfig
    {
        [Description("是否启用")]
        public bool IsEnabled { get; set; } = true;

        [Description("调试模式")]
        public bool Debug { get; set; } = false;

        [Description("HUD配置")]
        public HudConfig Hud { get; set; } = new HudConfig();

        [Description("全局聊天配置")]
        public GlobalChatConfig GlobalChat { get; set; } = new GlobalChatConfig();

        [Description("数据库配置")]
        public DatabaseConfig Database { get; set; } = new DatabaseConfig();
    }

    public class HudConfig
    {
        [Description("是否启用HUD")]
        public bool Enabled { get; set; } = true;

        [Description("显示UID")]
        public bool ShowUid { get; set; } = true;

        [Description("显示回合ID")]
        public bool ShowRoundId { get; set; } = true;

        [Description("显示等级")]
        public bool ShowLevel { get; set; } = true;

        [Description("更新间隔(秒)")]
        public float UpdateInterval { get; set; } = 1f;
    }

    public class GlobalChatConfig
    {
        [Description("是否启用")]
        public bool Enabled { get; set; } = true;

        [Description("最大消息长度")]
        public int MaxMessageLength { get; set; } = 20;

        [Description("消息持续时间")]
        public float MessageDuration { get; set; } = 8f;

        [Description("D级人员颜色")]
        public string ClassDColor { get; set; } = "orange";

        [Description("科学家颜色")]
        public string ScientistColor { get; set; } = "yellow";

        [Description("NTF颜色")]
        public string NtfColor { get; set; } = "blue";

        [Description("混沌颜色")]
        public string ChaosColor { get; set; } = "#006400";

        [Description("SCP颜色")]
        public string ScpColor { get; set; } = "red";

        [Description("保安颜色")]
        public string GuardColor { get; set; } = "#808080";

        [Description("教程颜色")]
        public string TutorialColor { get; set; } = "#808080";
    }

    public class DatabaseConfig
    {
        [Description("是否启用")]
        public bool Enabled { get; set; } = true;

        [Description("主机")]
        public string Host { get; set; } = "localhost";

        [Description("端口")]
        public int Port { get; set; } = 3306;

        [Description("数据库")]
        public string Database { get; set; } = "avarta_db";

        [Description("用户名")]
        public string Username { get; set; } = "root";

        [Description("密码")]
        public string Password { get; set; } = "password";

        [Description("服务器标签")]
        public string ServerTag { get; set; } = "default";
    }
}
