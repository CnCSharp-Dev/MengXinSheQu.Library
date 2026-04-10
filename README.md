# MengXinSheQu.Library

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![.NET Version](https://img.shields.io/badge/.NET-4.8%2B-blue)](https://dotnet.microsoft.com/)
[![.NET Version](https://img.shields.io/badge/SCP:SL-LabAPI-red)](https://dotnet.microsoft.com/)

**MengXinSheQu.Library** 是我们**萌新社区服务器**在插件开发时常用到的代码库。

该库提供了从事件系统、Json/二进制读取、日志记录等类，极大地提升了服务器端的开发效率。

我们也不打算藏在掖着了，我们决定直接开源。

---

## 主要特性

| 功能模块 | 说明 |
|---------|------|
| **LabApiEvent** | 像是PluginAPI[(NWAPI)](https://github.com/northwood-studios/NwPluginAPI)一样的特性注册事件 |
| **LabApiHandler** | 声明这个类可被当成LabApiEvent集测试 |
| **RichtextBuilder** | 快速构建带颜色、大小、加粗等标签的UnityTMP富文本字符串 |
| **自注册事件接口** | 实现 `IEventHandler` 接口即可自动被注册/注销 |
| **枚举处理** | 通过EnumHelper获取枚举所有项 |
| **Json处理** | 高性能序列化辅助器，使用Newtonsoft.Json快速处理Json |
| **常用正则处理** | 预编译正则表达式(富文本，Hint大小写纠正) |
| **文件化日志** | 基于文件的日志记录器 |
| **标准化 Unity 组件抽象类** | 提供 `StadardBehaviour` 的抽象类，通过继承统一方法命名 |
| **标准化指令** | 基于原SCPSL的指令接口制作的抽象化父命令/命令 |

---

## 后记

这个库会随着我们服的更新逐步完善，因为**世上没有不透风的墙，插件早晚都会被泄露**。