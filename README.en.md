# Quest Text Fix 1.0.1

**1.0.1** supports SPT 5.0.0 and 5.0.1. This patch changes the version check only. Stop the server and replace the old DLL. Keep any existing custom settings. Gameplay and defaults are unchanged.

[Download the player ZIP](https://github.com/suantoutoutou/dasuantou-QuestTextFix/releases/download/v1.0.1/dasuantou-QuestTextFix-1.0.1.zip) · [Source for v1.0.1](https://github.com/suantoutoutou/dasuantou-QuestTextFix/tree/v1.0.1) · [Release notes and SHA-256](https://github.com/suantoutoutou/dasuantou-QuestTextFix/releases/tag/v1.0.1)

A standalone server mod for SPT 5.0.x by suantoutoutou. [简体中文](README.md) · [Test coverage](TESTING.md) · [License](LICENSE.md) · [Third-party notices](THIRD_PARTY_NOTICES.md)

It fills blank Simplified Chinese and English fields in Gaming Journalist parts 1–3 and Friend from Norvinsk – Alternative Solutions (titles, descriptions, success messages and objectives), plus the title of Blue Fire – Part 4. The mod compares each Russian field in your local database with a stored fingerprint before applying its translation. Existing nonblank text wins.

An optional second pass uses available English for missing Chinese titles, descriptions and completion objectives across all quests. In the tested database, only the Side Hustle description needed this fallback. Missing language tables are skipped. No changes are made to quest logic, progress, rewards, Arena requirements or on-disk game data.

## Installation

1. Stop the server, exit the game and back up existing settings.
2. Extract the player ZIP into the game folder containing `SPT_Runtime`. Look for `Suantou.QuestTextFix.dll` and `config.json` in `SPT_Runtime/user/mods/Suantou.QuestTextFix/`. Only the server needs the mod. Fika, SpecialServer and Arena Quest Converter are optional.
3. Start the server and check for `[Suantou.QuestTextFix] Active.` The tested stock database produced 34 translated fields in five quests plus one English fallback. Other mods or database updates can change these counts. Restart the client.
4. To uninstall, stop the server, move the mod folder out of user/mods and restart. Restore any legacy switches you changed.

## Switching from SpecialServer 1.4.0

SpecialServer runs first. If it has already filled the translations, a result of zero repairs and 34 existing fields is expected. For this mod to take over, back up SpecialServer's config.json and set both `RepairMissingRussianQuestText` and `FillMissingChineseFromEnglish` to false inside its existing `QuestSettings` object. Add the first key if it is missing. Leave `ConvertArenaTasks` unchanged.

## Standalone settings

All three switches default to true. Keep all keys in this mod's config.json and restart after editing. Set `Enabled` to false to disable this mod, `RepairMissingRussianQuestText` to false to turn off the five curated fixes, or `FillMissingChineseFromEnglish` to false to avoid English fallback. Invalid settings prevent activation. See the server log for details.

[Download the matching source archive](https://github.com/suantoutoutou/dasuantou-QuestTextFix/releases/download/v1.0.1/dasuantou-QuestTextFix-1.0.1-Source.zip). Public modifications require free access to their complete corresponding source under the same Suantou.QuestTextFix License 1.0. The Chinese text governs.
