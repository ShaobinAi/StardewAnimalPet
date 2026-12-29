# StardewAnimalPet · 星露谷桌宠

**简体中文** · [English](README.en.md)　｜　[下载 Windows 版](#下载-windows-版) · [开始使用](#开始使用) · [篮子图鉴](#篮子图鉴) · [存档与更新](#存档与更新) · [构建与测试](#构建与测试)

**Windows · v1.4.0**　让白鸡在桌面散步，给兔子梳毛，或看鸭子在脚边的小池塘里潜水。StardewAnimal 是一款非官方的《星露谷物语》桌宠，离线运行，无需安装游戏。

<p align="center">
  <img src="preview/interactions.png" width="880" alt="白鸡回应抚摸、觅食、下蛋、打盹和追球，鸭子跳进临时池塘游泳、潜水。"><br>
  <a href="preview/StardewAnimal.gif">看白鸡互动与鸭子游泳</a> · <a href="preview/pond.gif">看池塘特写</a>
</p>

## 下载 Windows 版

**[下载 StardewAnimal v1.4.0 完整便携包（ZIP，约 990 KiB）](https://github.com/ShaobinAi/StardewAnimalPet/releases/download/v1.4.0/StardewAnimal-Win-v1.4.0.zip)** · [版本说明](https://github.com/ShaobinAi/StardewAnimalPet/releases/tag/v1.4.0) · [SHA-256 校验文件](https://github.com/ShaobinAi/StardewAnimalPet/releases/download/v1.4.0/StardewAnimal-Win-v1.4.0.zip.sha256)

仓库目前为私有，请先登录有访问权限的 GitHub 账号。在发布页的 **Assets** 下，选择 `StardewAnimal-Win-v1.4.0.zip` 即可。GitHub 自动生成的 **Source code** 压缩包用于查看源码。

## 开始使用

将便携包完整解压到有写入权限的文件夹，双击 `StardewAnimal.exe`。程序需要 Windows 和 .NET Framework 4.x，无需安装。同目录的 `NOTICE.txt` 是中英文版权声明。

首次运行时，成年白鸡会出现在主屏幕右下角。每次启动程序都会显示[版权声明](preview/notice.png)，点 **OK** 或「知道了」即可关闭，约 15 秒后也会自动收起。右键点动物可直接进入菜单。

**第一次打开是英文。** 右键点动物，选最右侧的 **Options → Language → 简体中文**。菜单、托盘和提示会立即切换，重启后保留选择。已有存档沿用原语言，缺少语言字段的旧存档沿用中文。

<p align="center">
  <img src="preview/menu4-en.png" width="32%" alt="首次启动的英文 Options 页面，顶部可选简体中文">
  <img src="preview/menu0.png" width="32%" alt="中文互动页，可喂食、抛球或让白鸡下蛋">
  <img src="preview/menu1.png" width="32%" alt="中文伙伴页，鸡舍内有鸭子、兔子和恐龙">
</p>

## 和伙伴一起玩

- **摸摸白鸡。** 左键轻点，依次出现爱心、音符和问号。1.65 秒内点到第四下，它会闹脾气，亲密度减 1。
- **给鸭子放个小池塘。** 选「伙伴 → 鸡舍 → 鸭子」，再点「互动 → 去游泳」。默认速度下约 12.6 秒，鸭子上岸后水面自行消失。池塘不拦截点击。
- **收第一份礼物。** 选「伙伴 → 猫咪」，点一只猫，再选「互动 → 找礼物」。点地上的物品把它收入篮子，或等 10 秒自动拾取。
- **搬家和改名。** 按住左键拖到新位置或另一台显示器，松手后伙伴就会在附近散步。点菜单左上角的名字，输入昵称后按 Enter，清空再保存可恢复原名。

![27 种成年外观，包括鸡舍、畜棚、猫咪、小狗和其他五组伙伴](preview/animals.png)

一次有一只伙伴出现在桌面上。每只伙伴分别保留昵称、亲密度、饱食度和活力。13 种伙伴可在「伙伴」页切换幼年形态。幼年动物没有产出，经过 3 到 10 个本地日历日会自然长大，也可以点「变为成年」。

## 篮子图鉴

[篮子](preview/menu3.png)由所有伙伴共享，共 **25 种收集品**。动物会自行产出物品，也可从「互动」页触发。每次产出消耗 5 点饱食度，低于 18 时先喂食。稀有物品会替代当次普通产物。

| 伙伴 | 操作 | 普通产物 | 亲密度 ≥ 35 时可能获得 |
| --- | --- | --- | --- |
| 白鸡、蓝鸡 | 下蛋 | 白鸡蛋 | 大白鸡蛋 |
| 褐鸡 | 下蛋 | 褐鸡蛋 | 大褐鸡蛋 |
| 虚空鸡 | 下蛋 | 虚空蛋 | — |
| 金鸡 | 下蛋 | 金蛋 | — |
| 鸭子 | 下蛋 | 鸭蛋 | 鸭毛 |
| 兔子 | 梳毛 | 羊毛 | 兔子的脚 |
| 恐龙 | 下蛋 | 恐龙蛋 | — |
| 白奶牛、褐奶牛 | 挤奶 | 牛奶 | 大瓶牛奶 |
| 山羊 | 挤奶 | 羊奶 | 大瓶羊奶 |
| 绵羊 | 剪羊毛 | 羊毛，约 78 秒后长回 | — |
| 猪 | 找松露 | 松露 | — |
| 鸵鸟 | 下蛋 | 鸵鸟蛋 | — |
| 任意猫咪 | 找礼物 | 虾 | 奶酪 |
| 任意小狗 | 找礼物 | 骨头碎片、石头 | 硬木 |
| 绿龟 | 找礼物 | 蛤 | 珊瑚 |
| 紫龟 | 找礼物 | 蛤 | 鹦鹉螺 |

在「伙伴」页底部查看亲密度。新伙伴从 20 点开始。手动喂食一次加 3，完成一次抛球加 4，收取物品加 1。两次有效摸头间隔超过 5 秒，每次加 2。新伙伴连续完成五次喂食即可达到 35 点。

- **鸭毛** 来自「下蛋」。游泳增加饱食度和亲密度，潜水时不会捡到鸭毛。
- **兔子的脚** 在达到门槛后，每次梳毛有 17% 的概率获得。其他稀有产物的概率随亲密度上升，35、50、100 点时分别为 23%、32%、64%。
- **石头** 要先收下同一只狗的第一份礼物。此后每次没抽到硬木时，有 25% 的概率得到石头。
- **马** 可以小跑、追蝴蝶，没有篮子产物。

## 桌面设置

| 想做什么 | 操作 |
| --- | --- |
| 登录 Windows 时自动启动 | 打开「设置 → 开机自启动」。默认关闭，只对当前 Windows 用户生效。 |
| 调整大小和活动范围 | 在[设置](preview/menu4.png)里选 3 至 7 倍缩放，散步范围可选原地、附近或当前显示器的工作区。 |
| 放慢动作 | 动作速度可选 50%、75%（默认）或 100%。自动拾取和休息提醒按实际时间计时。 |
| 改变天气 | 在[天气](preview/menu2.png)里选择晴天、微风、下雨、飘雪或雷雨。自动模式按本地日期和三小时时段模拟，无需定位。 |
| 工作时减少打扰 | 可切换置顶、动物声音、鼠标穿透和全屏隐藏，或设置 25、45 分钟休息提醒。穿透仅本次运行有效。 |
| 使用键盘 | 用方向键、Tab 或 Shift+Tab 移动焦点，按 Enter 或空格确认，按 Esc 收起菜单。 |

**找不到桌宠或点不动？** 左键点系统托盘里的白鸡，或再次运行程序，可显示桌宠、关闭穿透并打开菜单。右键托盘图标可把它叫到鼠标旁。「隐藏」会暂停活动，彻底关闭请选择「退出」。

## 存档与更新

1. 从托盘退出旧版本。若旧程序仍在运行，双击新程序会唤回旧窗口。
2. 备份程序旁边的整个 `save/` 文件夹。`pet.json` 保存伙伴、篮子和设置，主档损坏时会尝试读取 `pet.json.bak`。
3. 原地更新时，替换 `StardewAnimal.exe` 和 `NOTICE.txt`，保留 `save/`。换电脑时，首次运行前将 `save/` 复制到新程序旁边。

**自启动单独保存。** 开启后程序会在当前用户的 Windows 启动文件夹创建 `StardewAnimal.lnk`。移动程序后若看到「指向其他副本」，在新位置开启该选项即可更新路径。删除程序前请先关闭此开关。复制存档不会替另一台电脑开启自启动。

从较早版本升级时，程序会迁移原有伙伴记录。旧档若选中已移除的紫猫或紫狗，会切换到橘猫或黄狗，使用对应伙伴自己的记录。桌宠存档与游戏存档相互独立。

## 构建与测试

[下载 v1.4.0 源码包](https://github.com/ShaobinAi/StardewAnimalPet/raw/refs/heads/main/dist/StardewAnimal-Win-v1.4.0-source.zip)。包内有完整构建文件和双语说明，不含 `dist/`。两份 ZIP 和各自的 SHA-256 校验文件都在 [dist/](https://github.com/ShaobinAi/StardewAnimalPet/tree/main/dist)。每次 [Windows build](https://github.com/ShaobinAi/StardewAnimalPet/actions/workflows/windows.yml) 成功后，也可以从该次运行的 **Artifacts** 下载便携包。

需要 Windows、PowerShell 和 .NET Framework 4.x。先退出同目录下运行的桌宠。在含有 [build.ps1](build.ps1) 的目录中打开 PowerShell，运行以下两行即可编译并启动。

~~~powershell
.\build.ps1
.\StardewAnimal.exe
~~~

脚本使用系统的 `csc.exe` 编译 [C# Windows Forms 源码](src/)，把 [assets/](assets/) 里的图片、音效、图标和字体嵌入程序，无需下载 NuGet 包。

| 命令 | 结果 |
| --- | --- |
| `.\build.ps1 -Test` | 运行行为、语言、存档和启动项检查，重新生成 [preview/](preview/) 中的截图和动图。 |
| `.\build.ps1 -WindowTest` | 在交互式 Windows 桌面上短暂显示窗口，检查点击、拖动、切换语言和托盘恢复。 |
| `.\build.ps1 -Test -Package` | 检查通过后生成 `dist/StardewAnimal-Win-v1.4.0.zip` 和同名 `.zip.sha256` 校验文件。 |

[测试](tests/)在 `tests/tmp/` 中使用独立存档和模拟启动文件夹。[Windows 构建工作流](.github/workflows/windows.yml)执行自动检查、核对便携包的两项内容并上传 ZIP。仓库保留版本化的发布包和校验文件，排除个人存档、快捷方式和单独的 EXE。

## 署名与素材

感谢 ConcernedApe 创作《星露谷物语》。StardewAnimal 为非官方同人作品，原创代码版权归开发者所有。动物、表情、图标、场景图块和音效来自原作，ValleyText 字形源自游戏字体图集。程序、截图和动图均使用这些素材。详见 [NOTICE.txt](NOTICE.txt)。本仓库未附带开源许可证或游戏素材的再分发许可。
