# Build and verify · 1.0.1

Use the .NET 10 SDK, Python 3.10 or newer and a local SPT 5.0.0 installation. Extract the source to a clean directory outside the game. From the extracted root run the following command, replacing the example path with your own SPT_Runtime directory.

```powershell
python package.py "D:\SPT\SPT_Runtime"
```

The offline build uses the installed SPT assemblies. It reads a stock copy of SPT_Data/database/templates/quests.json into memory and checks expected translations, unchanged quest data, repeat runs, conflicts and config validation. Modified or updated databases may produce different counts and fail the release checks. No server process or game client starts during this command.

The dist directory contains the player ZIP, matching source ZIP and SHA256.txt. The player archive contains only the mod DLL, default config, license, notices and documentation. The local SPT runtime and quest database are never packaged. Identical archives require the same SDK, reference assemblies, input file bytes and compression toolchain.

## 中文

需要 .NET 10 SDK、Python 3.10 或更高版本和本机 SPT 5.0.0。将源码解压至游戏目录外，按上面的命令替换实际路径后执行。使用未经修改的 5.0.0 任务库进行离线回归测试。输出文件位于 dist，脚本不会安装模组、启动服务器或修改游戏目录。

Build the distribution DLL against 5.0.0 to keep the minimum assembly reference at 5.0.0. Run the same tests against a separate 5.0.1 runtime for patch compatibility.

分发版使用 5.0.0 编译，以便两个版本都能加载。可在独立副本使用 5.0.1 运行相同的测试。
