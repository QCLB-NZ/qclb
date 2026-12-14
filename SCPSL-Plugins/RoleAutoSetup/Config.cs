namespace RoleAutoSetup
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Exiled.API.Interfaces;

    public class Config : IConfig
    {
        public bool IsEnabled { get; set; }
        public bool Debug { get; set; }
        public List<string> Setups { get; set; }

        public Config()
        {
            IsEnabled = true;
            Debug = false;
            Setups = new List<string>();
        }

        /// <summary>
        /// 从字符串行解析 TeamSetup 列表
        /// 格式: id|name_zh|name_en|team_size|cmd_count|delay|cmd1;cmd2;...|$ui1;ui2;...
        /// </summary>
        public List<TeamSetup> GetSetupList()
        {
            List<TeamSetup> result = new List<TeamSetup>();
            foreach (string line in Setups)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                TeamSetup s = TeamSetup.FromString(line);
                if (s != null) result.Add(s);
            }
            return result;
        }
    }

    public class TeamSetup
    {
        public int Id { get; set; }
        public string NameZh { get; set; }
        public string NameEn { get; set; }
        public int TeamSize { get; set; }
        public int CommanderCount { get; set; }
        public float Delay { get; set; }
        public List<string> MemberCommands { get; set; }
        public List<string> CommanderCommands { get; set; }

        public TeamSetup()
        {
            Id = 0; NameZh = ""; NameEn = ""; TeamSize = 1; CommanderCount = 0;
            Delay = 0.5f; MemberCommands = new List<string>(); CommanderCommands = new List<string>();
        }

        /// <summary>
        /// 格式: id|name_zh|name_en|team_size|cmd_count|delay|cmd1;cmd2|cmd1;cmd2
        /// 第7段=队员命令(分号分隔), 第8段=指挥官命令(分号分隔)
        /// </summary>
        public static TeamSetup FromString(string raw)
        {
            // Base64 decode
            byte[] decoded = Convert.FromBase64String(raw);
            string decodedStr = Encoding.UTF8.GetString(decoded);
            string[] parts = decodedStr.Split('|');
            if (parts.Length < 7) return null;
            TeamSetup s = new TeamSetup();
            int id; int.TryParse(parts[0], out id); s.Id = id;
            s.NameZh = parts[1];
            s.NameEn = parts[2];
            int ts; int.TryParse(parts[3], out ts); s.TeamSize = ts > 0 ? ts : 1;
            int cc; int.TryParse(parts[4], out cc); s.CommanderCount = cc;
            float d; float.TryParse(parts[5], out d); s.Delay = d > 0 ? d : 0.5f;
            if (parts.Length > 6 && !string.IsNullOrEmpty(parts[6]))
                s.MemberCommands = new List<string>(parts[6].Split(new string[] { ":::" }, StringSplitOptions.None));
            if (parts.Length > 7 && !string.IsNullOrEmpty(parts[7]))
                s.CommanderCommands = new List<string>(parts[7].Split(new string[] { ":::" }, StringSplitOptions.None));
            return s;
        }
    }
}
