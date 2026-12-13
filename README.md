# Quest Scale / 任务规模

RimWorld **1.7**，依赖 **Harmony**。在「选项 → Mod 设置 → 任务规模」调整。设置只影响新生成的任务，不改旧任务、全局财富、袭击点数或穿梭机的原版登船资格。

| 设置 | 默认值 | 涉及任务 |
| --- | --- | --- |
| 排除儿童和婴儿 | 开 | 人力借调；匪徒营地和穿梭机版远古复合体原版已排除 |
| 排除奴隶 | 开 | 人力借调；两类战斗任务原版已排除 |
| 限制殖民者人数 | 开，25% / 最多 5 人 | 人力借调、匪徒营地、穿梭机版远古复合体（`AncientComplex_Mission`） |
| 限制资源价值 | 开，5% / 最多 5,000 银币价值 | 建造纪念碑、纪念碑敕令、乞丐捐赠 |

- 人数上限取「可计入人数 × 比例（向下取整）」和固定上限中较小的值，但不会提高原版要求。算出来连 1 人都派不了时，正常生成流程不选该任务。关闭排除选项只恢复原版计数规则，不强行放宽原版年龄或奴隶限制。
- 战斗任务沿用所在地图的原版可战斗人数；借调沿用全地图已生成在场的自由殖民者基数，排除任务暂住者，再按开关过滤儿童和奴隶。借调的生成门槛用同一份过滤结果。
- 财富上限取「任务目标地图财富 × 比例」和固定上限中较小的值。纪念碑按可选材料的最低市价估算；超预算时缩减蓝图，任务文字与奖励由原版按调整后的蓝图生成。极端低预算下保底为一格木地板；玩家自行选用更贵材料的成本不受限制。乞丐捐赠按单件市价向下取整，不提高原版索要量。
- 普通自行组队前往的远古复合体（无固定派出人数）、难民、囚犯与动物代管不在本版范围内。

## 安装 / Installation

从 [GitHub Releases](https://github.com/NightmareZero/QuestScale/releases/latest) 下载 `QuestScale-*-RimWorld-1.7.zip`，解压到游戏的 `Mods` 目录，确保路径为 `Mods/QuestScale/About/About.xml`。进游戏启用 Harmony 和 Quest Scale。

Download the ZIP from [GitHub Releases](https://github.com/NightmareZero/QuestScale/releases/latest), extract it into RimWorld's `Mods` folder, and enable Harmony and Quest Scale. The GitHub-generated source archives do not contain the compiled DLL.

## 构建与检查

- 源码：`1.7/Source`，构建输出：`1.7/Assemblies/NzQuestScale.dll`。
- `.vscode\build.bat`：用 .NET 10 SDK 构建 Release；默认引用同级 `Harmony` Mod。不同位置可用 `dotnet build 1.7 -c Release -p:HarmonyPath=绝对路径` 指向 `0Harmony.dll`。
- PowerShell 7：`./.vscode/test-limits.ps1` 检查比例、绝对上限与零值。
- 游戏内验证：在测试档启用 Harmony 和本 Mod；用开发模式生成 `PawnLend`、匪徒营地、`AncientComplex_Mission`（需要有遗物的文化）、纪念碑与乞丐任务。调低两种上限，核对任务文字、登船人数与纪念碑蓝图；再关闭两个限制开关，对比新生成任务。强制生成会绕过部分原版任务资格检查，不用它判断任务是否会自然出现。
