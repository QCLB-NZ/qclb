namespace RoleAutoSetup
{
    using System;
    using System.Collections.Generic;
    using Exiled.API.Features;

    public class Main : Plugin<Config>
    {
        public override string Name { get { return "RoleAutoSetup"; } }
        public override string Author { get { return "Claude"; } }
        public override Version Version { get { return new Version(1, 0, 0); } }

        public static Main Instance { get; private set; }
        public EventHandlers EventHandlers { get; private set; }

        public override void OnEnabled()
        {
            Instance = this;
            EventHandlers = new EventHandlers();

            // YAML 存不住复杂配置，从独立 JSON 加载
            string jsonPath = System.IO.Path.Combine(
                System.IO.Path.GetDirectoryName(ConfigPath), "setups.json");
            if (System.IO.File.Exists(jsonPath))
            {
                string json = System.IO.File.ReadAllText(jsonPath, System.Text.Encoding.UTF8);
                Config.Setups = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(json);
                if (Config.Setups == null) Config.Setups = new List<string>();
            }
            int n = Config.GetSetupList().Count;
            Log.Info("[RoleAutoSetup] 已启用, 加载了 " + n + " 个预设");
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            EventHandlers.Unregister();
            EventHandlers = null;
            Instance = null;

            Log.Info("[RoleAutoSetup] 已禁用");
            base.OnDisabled();
        }
    }
}
