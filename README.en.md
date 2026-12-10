[中文文档](./README.md)

# LiteMonitor

![AI-assisted development](https://img.shields.io/badge/AI--assisted-development-blueviolet)

> [!IMPORTANT]
> Everything this fork changes relative to the upstream original was written by an AI coding assistant under human direction (with human review and real-device acceptance testing).

> **This repository is a fork of the original project [Diorser/LiteMonitor](https://github.com/Diorser/LiteMonitor).**
> For the original feature overview, screenshots, installation guide and configuration docs (themes, `settings.json`, languages), see the **[upstream README](https://github.com/Diorser/LiteMonitor#readme)**.

## 🔧 What this fork changes

- Fixed GPU usage / VRAM showing 0 on Intel integrated graphics.
- A fresh clone builds out of the box (the original failed because it referenced a file not in the repository).
- Runtime base upgraded to .NET 10 (LTS, supported until Nov 2028).
- About dialog: copyright year updates automatically, with the original author and this fork attributed.
- Feedback links and the update check point to this fork.
- Monitor items can be reordered by drag-and-drop, with a context menu for move to top / up / down / bottom and restore default order.
- Fixed possible crashes when updating or disabling a graphics driver.
- GPU readings no longer freeze when a display adapter is disabled or removed, and recover automatically once the device is back; falls back to a working GPU when one is unavailable.
- The UI adapts to system scaling and screen resolution changes without a restart.

## 🛠️ Build Instructions

### Requirements
- Windows 10 / 11
- **.NET 10 SDK** (required to build; running the app needs .NET Desktop Runtime 10)
- IDE (optional), any of the following — or just the command line:
  - Visual Studio 2026 (18.0+)
  - JetBrains Rider
  - VS Code / plain command line (`dotnet build`)

> ⚠️ **Visual Studio 2022 cannot target `net10.0`**: in the official support matrix, `net10.0` is supported in Visual Studio 18.0+ only.

### Build
```bash
git clone https://github.com/azhuge233/LiteMonitor.git
cd LiteMonitor
dotnet build -c Release
```

Output:
```
/bin/Release/net10.0-windows/LiteMonitor.exe
```

---

## 📄 License

Released under the **MIT License** (same as the original project), free for personal & commercial use.

---

## 💬 Contact

Contact information of the **original author** (this fork provides no additional contact):

**Original author:** Diorser  
**Original project:** [https://github.com/Diorser/LiteMonitor](https://github.com/Diorser/LiteMonitor)
