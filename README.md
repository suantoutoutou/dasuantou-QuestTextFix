# 蒜头任务文本修复 · Quest Text Fix 1.0.1

**1.0.1** 支持 SPT 5.0.0 和 5.0.1。只调整版本兼容范围，玩法和默认设置不变。请关闭服务端后替换旧 DLL，保留自定义配置。

[下载玩家包](https://github.com/suantoutoutou/dasuantou-QuestTextFix/releases/download/v1.0.1/dasuantou-QuestTextFix-1.0.1.zip) · [本版完整源码](https://github.com/suantoutoutou/dasuantou-QuestTextFix/tree/v1.0.1) · [发布记录与 SHA-256](https://github.com/suantoutoutou/dasuantou-QuestTextFix/releases/tag/v1.0.1)

适用 SPT 5.0.x。仅需安装在服务端，支持纯单机。使用 Fika 时只装在实际运行 SPT 服务端的机器上。无需 SpecialServer、竞技场任务转换器或客户端插件。

[English](README.en.md) · [测试范围](TESTING.md) · [许可全文](LICENSE.md) · [第三方声明](THIRD_PARTY_NOTICES.md)

## 修复范围

填补以下任务缺失的简体中文（ch）和英文（en）文本。每个字段都会核对任务 ID、文本键和本地俄文原文的 SHA-256，核对通过才使用内置译文。非空内容一律保留。

| 任务 | 修复位置 | 两种语言合计 |
| --- | --- | ---: |
| 游戏记者 - 1、2、3 | 各自的名称、简介、完成消息及目标 | 24 |
| 诺文斯克旧友 - 替代方案 | 名称、简介、完成消息及目标 | 8 |
| 蓝色火焰 - 4 | 名称 | 2 |

保留了旧版的英文补位开关。它会检查所有任务的名称、简介和完成目标。中文缺失而英文存在时，暂用英文显示。本次测试的数据库中只有 Side Hustle 的简介需要这样处理。需要纯中文修复时，将 `FillMissingChineseFromEnglish` 改为 `false`，5 个任务的中英文修复仍然生效。

模组仅在开服时修改内存中的本地化文本。任务条件、解锁顺序、奖励、存档和数据库文件保持原样。已有非空文本（包括其他模组填入的内容）不会被校正。中英文都缺失且没有匹配译文时留空。

## 安装

1. 退出游戏并停服。首次使用可先备份存档，升级前备份已有配置。
2. 将 `dasuantou-QuestTextFix-1.0.1.zip` 解压到包含 `SPT_Runtime` 的游戏根目录。确认 `SPT_Runtime/user/mods/Suantou.QuestTextFix/` 内直接放有 `Suantou.QuestTextFix.dll` 和 `config.json`。
3. 如使用旧版特制服，请先看下节。启动服务端，查找 `[Suantou.QuestTextFix] Active.`。本次原始库测试结果为 `Repaired 5 quests, 34 fields (ch=17, en=17).` 和 `English fallback=1`。已有翻译或自定义数据库会改变数字。
4. 重启客户端查看任务。卸载时停服并将整个 `Suantou.QuestTextFix` 文件夹移出 mods。重启后使用原数据库及其他模组提供的文本。

## 从 Suantou.SpecialServer 1.4.0 切换

没用旧版可跳过。两个模组同时安装时旧版先运行，独立版只补空缺。`Existing=34` 表示 34 处已有内容。如希望独立版接管，请停服，备份 `SPT_Runtime/user/mods/Suantou.SpecialServer/config.json`，只在原有 `QuestSettings` 对象中增加或修改这两个字段。下面是字段片段，不能覆盖整个配置。

```json
"RepairMissingRussianQuestText": false,
"FillMissingChineseFromEnglish": false
```

第一个字段在旧版中省略时默认开启，需要显式加入。保留原有 `ConvertArenaTasks` 的值，注意相邻字段用逗号分隔。不要关闭整个 SpecialServer。切回时还原这两个字段即可。

## 独立版配置

编辑本模组目录中的 `config.json`，保留三个字段，重启服务端生效。

| 字段 | 默认 | 作用 |
| --- | --- | --- |
| Enabled | true | 控制本模组，无法关闭其他模组的修复 |
| RepairMissingRussianQuestText | true | 用核对过的中英文译文补齐上述 5 个任务 |
| FillMissingChineseFromEnglish | true | 仅用本地英文补位中文缺失的名称、简介和完成目标 |

`Not activated` 表示配置异常，请检查配置文件位置、字段大小写和布尔值。`skipped` 表示任务、原文或语言表不匹配而跳过的目标字段数。俄语表和其他语种不会被写入。

## 源码与许可

作者 suantoutoutou（蒜头）。对应源码包为 `dasuantou-QuestTextFix-1.0.1-Source.zip`。原创部分采用 Suantou.QuestTextFix License 1.0，中文为准。公开发布修改版须同步以相同许可免费公开完整对应源码，其他条款以包内全文为准。[下载 v1.0.1 对应源码包](https://github.com/suantoutoutou/dasuantou-QuestTextFix/releases/download/v1.0.1/dasuantou-QuestTextFix-1.0.1-Source.zip)。
