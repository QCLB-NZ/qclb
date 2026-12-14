# 清朝老兵 · SCP:SL 服务器插件

SCP: Secret Laboratory 服务器「清朝老兵」使用的自研插件源码，基于 EXILED 框架开发。

## 插件

| 目录 | 说明 | 文件 |
|---|---|---|
| `UnnamedPlugin` | 核心插件，UI、玩家数据、事件处理、经验系统 | 84 |
| `SCPSL-Plugins/BadgePlugin` | 玩家徽章与封禁记录 | 1 |
| `SCPSL-Plugins/DoctorFriendlyFire` | SCP-049 对友军伤害处理 | 4 |
| `SCPSL-Plugins/ExiledHTTPListener` | HTTP 接口层，供外部系统读写玩家数据 | 1 |
| `SCPSL-Plugins/FreeKeycard` | 免费门禁卡发放 | 3 |
| `SCPSL-Plugins/HeadText` | 头顶文字显示 | 3 |
| `SCPSL-Plugins/RoleAutoSetup` | 回合开始自动分配角色 | 4 |
| `IPlugin` | 补丁层，反作弊命令与切面注入 | 6 |
| `NewUI` | 界面框架 | 14 |
| `MergedUI` | 界面合并模块 | 1 |
| `HeadText_src` | 头顶文字实验版 | 2 |
| `IPlugin_old` | IPlugin 早期版本，仅供参考 | 7 |

## 编译

需要 .NET Framework 4.8。EXILED 的引用程序集不在此仓库中，需从 [EXILED 发布页](https://github.com/ExMod-Team/EXILED/releases) 下载后放入 `lib/` 目录，或直接改 `.csproj` 里的引用路径。

```
dotnet build -c Release
```

产物在 `bin/Release/`，丢进服务器 `EXILED\Plugins\` 即可。

## 运行依赖

```
EXILED              插件框架
HintServiceMeow     提示服务
Newtonsoft.Json     JSON 序列化
MySql.Data          MySQL 驱动
0Harmony            运行时补丁
ProjectMER          地图编辑
```

## 说明

仓库只包含插件源码，不含以下内容：

- 编译产物（`bin/`、`obj/`）
- 第三方依赖库（`lib/`、`packages/`）
- 服务器配置（`EXILED\Configs\`）
- 玩家数据与日志
- 数据库连接信息

配置在首次运行时自动生成到 `EXILED\Configs\` 下，需要按实际情况填写。

## 许可

源码归原作者所有。