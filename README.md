# Unity 两周练习

仓库首次提交于 **2026 年 12 月 18 日 18:12:28**。以下时间均为北京时间。

| 任务 | 完成日期 | 首次提交时间 |
| --- | --- | --- |
| [Exam1](Exam1) | 2026 年 12 月 18 日 | 2026 年 12 月 18 日 18:27:53 |
| [Exam2](Exam2) | 2026 年 12 月 18 日 | 2026 年 12 月 18 日 18:27:53 |
| [Exam3](Exam3) | 2026 年 12 月 18 日 | 2026 年 12 月 18 日 18:27:53 |
| [Exam4](Exam4) | 2026 年 12 月 21 日 | 2026 年 12 月 21 日 12:01:07 |
| [Exam5](Exam5) | 2026 年 12 月 21 日 | 2026 年 12 月 21 日 17:08:31 |
| [Exam6](Exam6) | 2026 年 12 月 23 日 | 2026 年 12 月 23 日 17:38:26 |
| [Exam7](Exam7) | 2026 年 12 月 24 日 | 2026 年 12 月 24 日 17:53:10 |
| [Exam8](Exam8) | 2026 年 12 月 25 日 | 2026 年 12 月 25 日 15:42:21 |

## Exam1 · Hello World 界面

- 使用 uGUI 在画面中央显示白色 `helloworld`，采用 Arial 60 号字体，并添加红色描边和阴影。
- 构建 Android APK，用于真机安装和预览。

## Exam2 · Unity 工程设置

- 配置 Android 包名、版本、最低 API、IL2CPP、ARMv7 与 ARM64 架构及代码裁剪。
- 使用正交相机和 Screen Space - Camera Canvas，按 1080 × 1920 参考分辨率匹配宽度，并配置五个排序层。
- 设置脚本执行顺序，使 `StartOne` 在 `StartTwo` 之前执行。

## Exam3 · Loading 进度条与动画

- 在界面底部添加使用九宫格图片的进度条和 Loading 文字。
- 进度条用 5 秒从 0 填充到 100，随后用 5 秒淡出，文字再用 5 秒淡出。加载期间循环显示 0–3 个点。

## Exam4 · 中英文本地化

- 使用 I2 Localization 配置 `Loading` 和「加载中」两种语言，并使用支持中文的字体。
- 启动时默认显示英文。点击语言按钮可切换中英文，文字即时更新并保留点号动画。

## Exam5 · uGUI 动态布局

- 启动后直接显示 R1、G1、B1–B4 和底部恢复按钮。
- 点击色块即可隐藏。左列保留可见色块的原高度并贴顶，右列由可见色块均分整列高度。
- 点击底部按钮恢复全部色块。布局使用 Horizontal Layout Group 和 Vertical Layout Group，点击事件通过 uGUI Button 配置。

## Exam6 · 资源读取、JSON 解析和弹窗

- 用 `Assets/Configs/nums.json` 配置 13 个牌面项（`index`、`image`、`color`）；`Assets/Arts/nums` 的 13 张牌面图（A、2～10、J、Q、K）直接在资源上设置 `images` AssetBundle 标签，配置和 `Panel` 预制体分别设置为 `configs`、`prefabs`。
- 点击底部 `Button` 后从 AssetBundle 读取资源，随机显示一个牌面并按配置的十六进制颜色上色；用 DOTween 随机播放缩放、底部滑入或渐显三种弹出效果。
- 点击 Unity 菜单栏 `Exam6` → `Rebuild AssetBundles`，会按现有手动设置的 AssetBundle 标签只生成 Android 的 `configs`、`images`、`prefabs`，输出到 `Assets/StreamingAssets/Exam6/Android/`。Editor 与 Android 都通过 `Exam6Popup.ReadBundle` 读取这一套 Android AssetBundle。

## Exam7 · 卡牌环形布局与汇聚动画

- 在 `Assets/Scenes/Project7.unity` 中以 `card_bg_l` 为背景，用 `card_back_1`～`card_back_9` 把 9 张卡牌排成 3×3 环形（外围 8 个位置加中央位置）；`CardRingLayout` 按 1080 × 1920 参考尺寸计算静止位置，画布尺寸变化时自动重排。
- 点击底部 `PlayButton` 后，`CardConvergeController` 用 DOTween `Sequence` 和 `DOAnchorPos` 让外围 8 张卡牌依次向中央汇聚叠放（每张移动 0.35 秒、间隔 0.02 秒），中央卡牌保持在最上层；短暂停留 0.25 秒后，按相反顺序返回各自原位并还原卡牌层级。
- 动画期间按钮不可重复触发，播放结束后恢复；三个时间参数可在 `Canvas` 的 `CardConvergeController` 组件中调整，动画中画布尺寸变化时会复位。Android 安装包位于 `Exam7/apk/Project7.apk`。

## Exam8 · 六张牌消除与 Spine 奖励动画

- 用六张 `card_back_1` 卡牌排成 `1 + 2 + 3` 金字塔，下排在上层前方；`CardView.blockerIndices` 定义每张牌的遮挡关系，被遮挡的牌显示灰度图且不可点击，遮挡牌全部消失后自动切换为彩色并可点击。
- 点击可用牌后，卡牌用 DOTween `Sequence` 的 `DOScale` 和 `DOTween.To` 缩小淡出；六张牌全部消失后显示 `RewardSpine`（`SkeletonGraphic`），先播放一次 `open`，播放完成后切换为循环的 `loop`。`Prop` 用 `BoneFollowerGraphic` 跟随 `prop` 骨骼并显示 `common_tishida` 灯泡，`Num` 的 `Text` 跟随 `number` 骨骼显示 `+5`。
- `loop` 开始时生成 4 个 `ClickEffect` 粒子特效并显示 `Restart` 按钮，点击 `Restart` 重新加载场景。Android 安装包位于 `Exam8/apk/project8.apk`。

各任务的 Android 安装包位于对应任务的 `apk/` 目录。Unity 工程目录统一为各任务下的 `project/`（`Exam1/project` 至 `Exam8/project`）；在 Unity Hub 中添加对应目录即可打开工程。
