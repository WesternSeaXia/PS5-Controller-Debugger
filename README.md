# 🎮 DualSense Trigger Controller Demo (PS5)

English | 中文



------

<a name="chinese"></a>

## 🇨🇳 中文

一个精致的 WPF 桌面工具，用于配置和测试 **索尼 PS5 DualSense 手柄的自适应扳机效果**。
基于 **.NET 10** 和 [Wujek_Dualsense_API](https://github.com/WujekTiger/Dualsense_API) 库开发。

<p align="center"> <img src="screenshots/main.png" alt="主界面" width="720"/> </p>

### ✨ 功能特性

- **自动发现并连接** DualSense 手柄（支持 USB / 蓝牙）
- **左右扳机独立控制**（L2 与 R2）
- **每个扳机支持四种工作模式**：
  - 🔇 **无阻力** – 关闭所有效果
  - 📏 **线性阻力** – 恒定阻尼感
  - 🔫 **半自动单发** – 单次回弹脉冲
  - 🪚 **全自动连发** – 可调频率与振幅的持续震动
- **滑块实时调节参数**：
  - 起始 / 终止行程 (0 – 255)
  - 作用力 / 震动振幅
  - 震动射速（全自动模式专用）
- **现代卡片式界面**，清晰的状态指示灯条
- **效果即时生效** – 连接手柄后调整滑块即可立刻体验

### 📦 运行要求

- Windows 10 / 11 (64位)
- [.NET 10 桌面运行时](https://dotnet.microsoft.com/zh-cn/download/dotnet/10.0)
- **索尼 PS5 DualSense 手柄**，通过 USB 或蓝牙连接至电脑
- [ViGEmBus](https://github.com/nefarius/ViGEmBus) 驱动（实现完整触觉反馈所必需）

### 🚀 快速开始

1. **克隆仓库**

   bash

   ```
   git clone https://github.com/yourusername/DualSenseDemo.git
   cd DualSenseDemo
   ```

   

2. **使用 Visual Studio 2022**（或更高版本）打开解决方案
   项目目标框架为 `.NET 10.0`。

3. **还原 NuGet 包** – 主要依赖：

   - `Wujek_Dualsense_API`

4. **编译并运行**（按 `F5`）

> ⚠️ 建议在启动程序前连接好手柄，或连接后点击 **“查找并连接设备”**。

### 🕹️ 使用说明

| 步骤 | 操作                                          |
| :--- | :-------------------------------------------- |
| 1️⃣    | 将 DualSense 手柄连接至电脑。                 |
| 2️⃣    | 点击 **“查找并连接设备”**，状态标识变为绿色。 |
| 3️⃣    | 从下拉菜单中选择 L2 或 R2 的工作模式。        |
| 4️⃣    | 拖动滑块微调扳机行为。                        |
| 5️⃣    | 按下物理扳机 – **感受不同的反馈效果！**       |

### 🧩 技术内幕

本程序封装了对 **WujekTiger** 开发的优秀库 `Wujek_Dualsense_API` 的调用。
它将 UI 选择映射为正确的 `TriggerType.TriggerModes` 及字节级参数：

csharp

```
// 示例：左扳机线性阻力模式
_controller.SetLeftTrigger(TriggerType.TriggerModes.Rigid, start, end, force, 0, 0, 0, 0);
```



滑块滑动时会实时将参数发送至手柄。

### 📸 截图

<table align="center"> <tr> <td align="center"><b>已连接状态</b></td> <td align="center"><b>扳机参数设置</b></td> </tr> <tr> <td align="center"><img src="./screenshots/connected.png" alt="已连接" width="300"/></td> <td align="center"><img src="./screenshots/settings.png" alt="设置" width="300"/></td> </tr> </table>

### 🛠️ 常见问题

- **找不到手柄？**
  - 确认手柄已通过 USB 连接或蓝牙配对。
  - 尝试重新插拔手柄。
  - 确保没有其他程序独占该手柄。
- **扳机效果不生效？**
  - 检查 `ViGEmBus` 驱动是否已安装（在设备管理器中查看 `Virtual Gamepad Emulation Bus`）。
  - 部分老旧蓝牙适配器可能功能受限，建议使用 USB 连接获得最佳体验。

### 📄 开源许可

本项目采用 **MIT 许可证** – 详情参见 [LICENSE](https://license/) 文件。
所依赖的 `Wujek_Dualsense_API` 同样基于 MIT 许可。

### ⭐ 支持项目

如果这个小工具对你有帮助，**请在 GitHub 上给它一颗星星 ⭐** ！
这能让更多人发现本项目，并激励我继续完善功能。

欢迎提交 Pull Request – 改进界面、增加新扳机模式或翻译成更多语言都非常欢迎。

------

**Happy gaming! 🎉 / 游戏愉快！🎉**

------

<a name="english"></a>

## 🇬🇧 English

A modern WPF desktop application for configuring and testing **adaptive trigger effects** on the Sony PS5 DualSense controller.
Built with **.NET 10** and the [Wujek_Dualsense_API](https://github.com/WujekTiger/Dualsense_API) library.

<p align="center"> <img src="screenshots/main.png" alt="Main UI" width="720"/> </p>

### ✨ Features

- **Auto‑detect & connect** to your DualSense controller (USB / Bluetooth)
- **Independent control** for **L2** and **R2** triggers
- **Four trigger modes** per trigger:
  - 🔇 **Off** – No resistance
  - 📏 **Rigid** – Constant force feedback (resistance)
  - 🔫 **Pulse** – Single‑shot kickback
  - 🪚 **Machine** – Full‑auto vibration with adjustable frequency & amplitude
- **Real‑time parameter tuning** via sliders:
  - Start / End position (0 – 255)
  - Force / Amplitude
  - Fire rate (for Machine mode)
- **Clean, modern UI** with card‑style layout and lightbar feedback
- **Instant effect preview** – changes apply immediately while the controller is connected

### 📦 Requirements

- Windows 10 / 11 (x64)
- [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- A **Sony PS5 DualSense** controller connected via USB or Bluetooth
- [ViGEmBus](https://github.com/nefarius/ViGEmBus) driver (required for full haptic feedback)

### 🚀 Getting Started

1. **Clone the repository**

   bash

   ```
   git clone https://github.com/yourusername/DualSenseDemo.git
   cd DualSenseDemo
   ```

   

2. **Open the solution** in Visual Studio 2022 (or later)
   The project targets `.NET 10.0`.

3. **Restore NuGet packages** – the main dependency is:

   - `Wujek_Dualsense_API`

4. **Build & Run** (`F5`)

> ⚠️ Make sure your DualSense controller is connected **before** launching the app, or click **"查找并连接设备"** after connecting.

### 🕹️ How to Use

| Step | Action                                                       |
| :--- | :----------------------------------------------------------- |
| 1️⃣    | Connect your DualSense controller to the PC.                 |
| 2️⃣    | Click **"查找并连接设备"** (Find and connect). The status badge turns green. |
| 3️⃣    | Choose a mode for **L2** or **R2** from the dropdown.        |
| 4️⃣    | Adjust sliders to fine‑tune the trigger behaviour.           |
| 5️⃣    | Press the physical triggers – **feel the difference!**       |

### 🧩 Under the Hood

The app wraps calls to the excellent `Wujek_Dualsense_API` by **WujekTiger**.
It translates UI selections into proper `TriggerType.TriggerModes` and byte‑level parameters:

csharp

```
// Example: Rigid mode for left trigger
_controller.SetLeftTrigger(TriggerType.TriggerModes.Rigid, start, end, force, 0, 0, 0, 0);
```



All trigger updates are sent in real time as you move the sliders.

### 📸 Screenshots

<table align="center"> <tr> <td align="center"><b>Connected Status</b></td> <td align="center"><b>Trigger Configuration</b></td> </tr> <tr> <td align="center"><img src="./screenshots/connected.png" alt="Connected" width="300"/></td> <td align="center"><img src="./screenshots/settings.png" alt="Settings" width="300"/></td> </tr> </table>

### 🛠️ Troubleshooting

- **Controller not found?**
  - Ensure it is connected via USB or paired via Bluetooth.
  - Try unplugging and re‑plugging the controller.
  - Make sure no other application is exclusively using the controller.
- **Trigger effect not working?**
  - Verify that the `ViGEmBus` driver is installed (check Device Manager → `Virtual Gamepad Emulation Bus`).
  - Some older Bluetooth adapters may have limited functionality – use USB for the best experience.

### 📄 License

This project is licensed under the **MIT License** – see the [LICENSE](https://license/) file for details.
The underlying `Wujek_Dualsense_API` is also MIT‑licensed.

### ⭐ Support the Project

If you find this tool useful, **please give it a star ⭐** on GitHub!
It helps others discover the project and motivates further development.

Pull requests are welcome – feel free to improve the UI, add new trigger modes, or translate into more languages.
