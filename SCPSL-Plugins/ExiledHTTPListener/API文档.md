# ExiledHTTPListener — SCP:SL 服务器 HTTP 远程管理 API

> EXILED v9.14.2 插件，提供 HTTP API 供外部机器人（QQ/Discord/Web）远程管理 SCP:SL 服务器

---

## 服务器信息

| 配置项 | 值 |
|--------|-----|
| **API 地址** | `http://127.0.0.1:8888/api/execute` |
| **API Key** | `REPLACE_WITH_RANDOM_32CHARS` |
| **内网地址** | `http://localhost:8888/api/execute` |
| **游戏版本** | SCP:SL 14.2.7 |
| **EXILED** | v9.14.2 (ExMod-Team) |
| **端口** | 游戏端口 1 / HTTP API 端口 8888 |
| **服务器名** | 内战插件运行服 |

---

## API 调用方式

```
POST /api/execute
Content-Type: application/json
X-API-Key: REPLACE_WITH_RANDOM_32CHARS

请求体: {"command": "<命令>"}
```

### curl 示例

```bash
curl -X POST http://127.0.0.1:8888/api/execute \
  -H "Content-Type: application/json" \
  -H "X-API-Key: REPLACE_WITH_RANDOM_32CHARS" \
  -d '{"command":"serverinfo"}'
```

### 响应格式

成功:
```json
{"success": true, "result": "Server Name: ...\nPlayers: ..."}
```

失败:
```json
{"success": false, "error": "错误信息"}
```

---

## 支持的命令

| 命令 | 参数 | 说明 | 示例 |
|------|------|------|------|
| `serverinfo` | 无 | 服务器状态(名称/玩家数/TPS/游戏版本/IP) | `{"command":"serverinfo"}` |
| `players` | 无 | 在线玩家列表(ID/SteamID/角色/禁言状态) | `{"command":"players"}` |
| `admins` | 无 | 在线管理员列表(ID/名称/权限组/封禁权力) | `{"command":"admins"}` |
| `playerinfo` | `<steamid64>` | **[NEW]** 查询玩家完整档案(在线/离线/ badge/ban历史) | `{"command":"playerinfo 7656119XXXXXXXXXX"}` |
| `bans` | 无 或 `<steamid64>` | 封禁列表(DB+游戏) / 查特定玩家ban历史 | `{"command":"bans"}` 或 `{"command":"bans 7656119XXXXXXXXXX"}` |
| `ban` | `<目标> <时长> <原因>` | 封禁玩家(在线即时封禁+DB记录, 离线仅DB记录) | `{"command":"ban 7656119XXXXXXXXXX 7d 违规"}` |
| `unban` | `<steamid64>` | 解封玩家(游戏+DB同步) | `{"command":"unban 7656119XXXXXXXXXX"}` |
| `kick` | `<目标> <原因>` | 踢出玩家 | `{"command":"kick 天童 爱丽丝 违规"}` |
| `badge` | `<steamid64> <称号\|none> [颜色]` | 设置玩家称号(离线存DB下次上线自动应用) | `{"command":"badge 7656119XXXXXXXXXX VIP gold"}` |
| `bc` | `<消息> [秒数]` | 全服广播 | `{"command":"bc 服务器将在5分钟后重启 10"}` |
| `restart` | 无 | 重启当前回合 | `{"command":"restart"}` |
| `promote` | `<steamid64> <owner\|admin\|moderator>` | 提升管理员权限 | `{"command":"promote 7656119XXXXXXXXXX admin"}` |
| `demote` | `<steamid64>` | 撤销管理员权限 | `{"command":"demote 7656119XXXXXXXXXX"}` |
| `whitelist` | 无/add/remove | 白名单管理 | `{"command":"whitelist add 7656119XXXXXXXXXX"}` |
| `log` | `[条数]` | 查看最近权限操作日志 | `{"command":"log 20"}` |

### 时长格式

```
30m / 1h / 7d / 1w / permanent / 0
```

### 目标格式

```
steamid64 (17位数字) / playerid (游戏内ID) / 玩家名(支持部分匹配)
```

---

## 离线数据库 (NEW v1.1.0)

插件自动维护离线数据库，存储玩家信息和封禁记录。**玩家离线时也可执行 badge/ban 等命令**，下次上线自动生效。

- **数据库文件**：`%APPDATA%\EXILED\Plugins\exiled_http_db.json`
- **自动追踪**：玩家加入/离开时自动记录 SteamID64、名称、首次/末次在线时间
- **离线称号**：对离线玩家 `badge` 存入 DB，玩家下次进入自动应用
- **完整封禁历史**：每次 ban/unban 都记录，可按玩家 SteamID64 查询
- **未来扩展**：配置项 `database_path` 可指向网络路径（如 `\\db-server\share\db.json`），`database_type` 可切换为 `mysql`

### 配置文件新增字段

```yaml
# %APPDATA%\EXILED\Configs\Plugins\exiled_h_t_t_p_listener\1.yml
database_type: json       # 数据库类型: json (未来: mysql, postgresql)
database_path: ""         # 数据库文件路径，空=默认位置
```

## plugin 文件位置

```
源文件:
  C:\Users\Administrator\Desktop\SCPSL-Plugins\ExiledHTTPListener\
  ├── ExiledHTTPListener.cs      ← 源代码
  ├── ExiledHTTPListener.csproj  ← 项目文件
  └── ExiledHTTPListener.dll     ← 编译产物

运行目录:
  %APPDATA%\EXILED\Plugins\ExiledHTTPListener.dll       ← 插件DLL
  %APPDATA%\EXILED\Plugins\dependencies\Newtonsoft.Json.dll  ← 依赖
  %APPDATA%\EXILED\Configs\Plugins\exiled_h_t_t_p_listener\1.yml  ← 配置文件
```

## 配置文件

```yaml
# %APPDATA%\EXILED\Configs\Plugins\exiled_h_t_t_p_listener\1.yml
is_enabled: true
debug: false
port: 8888
api_key: REPLACE_WITH_RANDOM_32CHARS
bind_local_only: false
```

---

## 编译方法

```powershell
C:\WINDOWS\Microsoft.NET\Framework64\v4.0.30319\csc.exe \
  /target:library /optimize+ /nologo \
  /out:ExiledHTTPListener.dll \
  /r:"game\SCPSL_Data\Managed\Assembly-CSharp.dll" \
  /r:"game\SCPSL_Data\Managed\Assembly-CSharp-firstpass.dll" \
  /r:"game\SCPSL_Data\Managed\UnityEngine.dll" \
  /r:"game\SCPSL_Data\Managed\UnityEngine.CoreModule.dll" \
  /r:"game\SCPSL_Data\Managed\Mirror.dll" \
  /r:"game\SCPSL_Data\Managed\netstandard.dll" \
  /r:"game\SCPSL_Data\Managed\CommandSystem.Core.dll" \
  /r:"game\SCPSL_Data\Managed\UnityEngine.PhysicsModule.dll" \
  /r:"game\SCPSL_Data\Managed\LabApi.dll" \
  /r:"%APPDATA%\...\LabAPI\dependencies\global\Exiled.API.dll" \
  /r:"%APPDATA%\EXILED\Plugins\Exiled.Events.dll" \
  /r:"%APPDATA%\...\LabAPI\plugins\global\Exiled.Loader.dll" \
  /r:"%APPDATA%\EXILED\Plugins\Exiled.Permissions.dll" \
  /r:"Newtonsoft.Json.dll" \
  ExiledHTTPListener.cs
```

---

## 部署步骤

1. 编译 `ExiledHTTPListener.dll`
2. 复制到 `%APPDATA%\EXILED\Plugins\`
3. 确保 `Newtonsoft.Json.dll` (v12) 在 `%APPDATA%\EXILED\Plugins\dependencies\`
4. 首次启动自动生成配置文件
5. 编辑配置文件修改 `api_key`
6. 开放防火墙 TCP 8888:
   ```powershell
   New-NetFirewallRule -DisplayName "SCPSL HTTP API" -Direction Inbound -Protocol TCP -LocalPort 8888 -Action Allow
   ```
7. 重启服务器，看到 `[HTTPListener] Started on port 8888` 即成功
