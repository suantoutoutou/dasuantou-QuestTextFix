# 1.0.1 · SPT 5.0.x

版本范围改为 `~5.0.0`，覆盖 5.0.0 和 5.0.1。自动测试同时检查不接受 4.1.7 和 5.1.0。下方保留 1.0.0 的测试记录供参考。

The compatibility tests accept SPT 5.0.0 and 5.0.1 and reject 4.1.7 and 5.1.0. The original 1.0.0 test notes follow.

# Quest Text Fix 1.0.0 · 测试记录

测试日期为 2026-12-27。使用本机 SPT 5.0.0 数据库副本和独立的本地服务端。测试未连接正式服，未读取或写入真人存档。

| 场景 | 结果 |
| --- | --- |
| 原始任务库 | 对比 866 个任务，5 个任务共补 17 条简中和 17 条英文，Side Hustle 另补 1 条英文简介。全部其他字段一致。 |
| 关闭英文补位 | 仅改变 5 个任务的 34 个字段。 |
| 重复执行 | 二次写入 0 条，已有 34 条目标文本。 |
| 关闭总开关或配置错误 | 测试服正常启动，任务数据与无模组时一致。 |
| Fika Server 3.0.0 与 SpecialServer 1.4.0 | 旧版开启时独立版没有重复写入。旧版的两个文本开关关闭后独立版接管，两种情况与仅启用旧版修复的 866 个任务逐项一致。 |
| Fika、Arena Quest Converter 1.0.0 和 Fast Insurance 1.0.0 | 共同启动成功。相比仅启用竞技场转换器，只有预期的 35 个文本字段改变。 |

源码包的离线测试还检查已有译文、俄文有变动、语言表缺失、空白和缺键、重复任务 ID、非法配置及二次运行。对比使用服务端序列化后的任务记录和逐项本地化文本。模拟服务端启动的测试工具和游戏数据不随包分发。

## 手动复测步骤

作者已反馈测试成功。以下为复测步骤，未对每个语言、任务阶段或联机场景逐项确认。

1. 用已有对应任务的测试档，重启服务端和客户端。看「游戏记者」的名称、简介和光盘目标，以及「蓝色火焰 - 4」的标题。
2. 切换到英语后重新打开客户端，检查对应英文；完成任务时核对商人消息。对照任务原进度和奖励。
3. 使用 Fika 时，队友无需装客户端插件，可分别使用简中和英文连接同一台服主机器。记录无法显示的任务名、语言与启动统计即可。

## English

Offline comparisons covered 866 quest templates. Only the expected 34 curated fields and one English fallback changed. Isolated SPT server runs included standalone, disabled, invalid configuration, fallback off, Fika Server 3.0.0 with the original SpecialServer 1.4.0 fixes on and off, and co-loading with Arena Quest Converter and Fast Insurance. The author also reported a successful manual test. Coverage of individual languages, trader messages and live co-op has not been documented separately.
