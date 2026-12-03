# NewLife.Agent - เดมอนบริการและเฟรมเวิร์กปฏิบัติการข้ามแพลตฟอร์ม

![GitHub top language](https://img.shields.io/github/languages/top/newlifex/newlife.agent?logo=github)
![GitHub License](https://img.shields.io/github/license/NewLifeX/NewLife.Agent?logo=github)
![NuGet Downloads](https://img.shields.io/nuget/dt/NewLife.Agent?logo=nuget)
![NuGet](https://img.shields.io/nuget/v/NewLife.Agent?logo=nuget)
![NuGet prerelease](https://img.shields.io/nuget/vpre/NewLife.Agent?label=dev%20nuget&logo=nuget)
[![test](https://github.com/NewLifeX/NewLife.Agent/actions/workflows/test.yml/badge.svg?branch=master)](https://github.com/NewLifeX/NewLife.Agent/actions/workflows/test.yml)
[![locales](https://img.shields.io/badge/locales-31-2ea44f?logo=dotnet)](Doc/多语言本地化.md)
![platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS-blue)
![arch](https://img.shields.io/badge/arch-x64%20%7C%20arm64%20%7C%20loongarch64%20%7C%20riscv64%20%7C%20s390x-orange)
[![contributors](https://img.shields.io/github/contributors/NewLifeX/NewLife.Agent?logo=github)](https://github.com/NewLifeX/NewLife.Agent/graphs/contributors)

<!-- lang:start -->
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> คำแปลนี้ดูแลควบคู่กับ [English README](README.md); หากมีข้อขัดแย้งให้ยึดฉบับภาษาอังกฤษเป็นหลัก

NewLife.Agent ติดตั้งแอปพลิเคชัน .NET เป็นบริการของระบบปฏิบัติการ และรวมบริการ Windows, systemd บน Linux และ launchd บน macOS ไว้ในมาตรฐานเดียวกัน พร้อมการเฝ้าระวังสุขภาพ การรีสตาร์ทอัตโนมัติ และเว็บแดชบอร์ด

Tutorial: https://newlifex.com/core/agent

---
## ภาพรวม

`NewLife.Agent` คือเฟรมเวิร์กเชิงบริการสำหรับแอปพลิเคชันที่ทำงานต่อเนื่องเป็นเวลานาน ช่วยให้โปรแกรมคอนโซล/เว็บ/Worker ถูกโฮสต์เป็นบริการของระบบปฏิบัติการได้อย่างรวดเร็ว พร้อมความสามารถครบวงจรในการติดตั้ง เริ่ม/หยุด เฝ้าระวัง รีสตาร์ท และแก้ไขปัญหา

แพลตฟอร์มที่รองรับ:

- Windows (บริการ / เริ่มต้นอัตโนมัติเมื่อเข้าสู่ระบบ)
- Linux (Systemd / Procd / RcInit ฯลฯ)
- macOS (LaunchAgent)

เฟรมเวิร์กที่รองรับ:

- `NewLife.Agent`: `net40;net45;net461;netstandard2.0;netstandard2.1;net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`
- `NewLife.Extensions.Hosting.AgentService`: `netcoreapp3.1;net5.0;net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`

---
## คุณสมบัติเด่น

- **รวมการพัฒนาและการปฏิบัติการไว้ด้วยกัน**: สืบทอด `ServiceBase` เพื่อรับความสามารถในการกำกับดูแลบริการอย่างครบถ้วน
- **เว็บแดชบอร์ดในตัว**: แผงจัดการน้ำหนักเบาสำหรับดูสถานะและดำเนินการผ่านเบราว์เซอร์ พร้อมแผงส่วนขยายและการสลับธีม มีการยืนยันตัวตนด้วยโทเคนและการป้องกันการเดารหัสผ่านแบบ brute-force ในตัว ฟังเฉพาะ localhost โดยค่าเริ่มต้น (`WebBind` ใช้เปิดให้เข้าถึงจาก LAN ได้) แสดงหน้าการตั้งค่าภายในเครื่องเมื่อเริ่มทำงานครั้งแรกเพื่อกำหนดรหัสผ่านผู้ดูแลระบบ (ไม่มีไฟล์รหัสผ่านเริ่มต้น; ล้าง `WebPassword` แล้วรีสตาร์ทเพื่อเข้าสู่การตั้งค่าอีกครั้ง) และต้องตั้ง `AllowInsecureRemote=true` สำหรับการผูก HTTP แบบไม่เข้ารหัสบนที่อยู่ที่ไม่ใช่ loopback
- **การแปลภาษา 31 ภาษา**: คำสั่งในตัว คำอธิบายการกำหนดค่า ข้อความ Hosting และเว็บแดชบอร์ดรองรับ 31 ภาษาพร้อมการสลับภาษาและ RTL; NewLife.Core จะเลือกวัฒนธรรมของคำขอให้โดยอัตโนมัติ
- **ปรับตัวอัตโนมัติข้ามแพลตฟอร์ม**: เลือกการใช้โฮสต์ที่เหมาะสมที่สุดของแต่ละระบบปฏิบัติการโดยอัตโนมัติ
- **รองรับการเผยแพร่แบบเนทีฟด้วย NativeAOT**: คำสั่งในตัวและเว็บแดชบอร์ดปรับให้เข้ากับ trimming/AOT อย่างสมบูรณ์; บิลด์ `net8.0+` ไม่มีคำเตือน `IsAotCompatible` และ CI ครอบคลุม 12 RID: 9 เป้าหมายรัน smoke test จริง (8 เป้าหมายเนทีฟ + linux-loongarch64 ภายใต้การจำลอง QEMU user-mode) ส่วนเป้าหมาย cross (linux-arm/linux-musl-arm/linux-musl-arm64) ได้รับการตรวจสอบด้วย publish
- **การทดสอบหน่วยหลายสถาปัตยกรรม**: win-x64 / linux-x64 / linux-arm64 รันแบบเนทีฟ และ linux-loongarch64 (Loongson) รันชุดทดสอบทั้งหมดภายใต้การจำลอง QEMU user-mode; เรียกใช้ด้วย push/PR และรองรับการรันด้วยมือ
- **ระบบคำสั่งในตัว**: รองรับ `-install/-start/-stop/-restart/-status/-run`
- **การเฝ้าระวังสุขภาพและการฟื้นฟูตัวเอง**: คอมโพเนนต์ HealthMonitor ให้เกณฑ์หน่วยความจำ/เธรด/แฮนเดิล การรีสตาร์ทตามกำหนดเวลา และการตรวจสอบสุขภาพด้วย WatchDog
- **รองรับหลายอินสแตนซ์**: กำหนดค่า `ServiceName` ที่ต่างกันเพื่อติดตั้งโปรแกรมเดียวกันหลายอินสแตนซ์
- **แพ็กเกจส่วนขยายการผสานรวม Host**: นำแอปพลิเคชัน ASP.NET Core/Worker เข้าสู่การจัดการวงจรชีวิตบริการแบบเดียวกัน

---
## เริ่มต้นใช้งาน

### 1) บริการขั้นต่ำ

สืบทอด `ServiceBase` และเรียก `Main(args)` ที่จุดเข้าโปรแกรม:

- เขียนทับ `StartWork(String reason)` เพื่อเริ่มตรรกะทางธุรกิจ
- เขียนทับ `StopWork(String reason)` เพื่อหยุดและคืนทรัพยากร

### 2) การดำเนินการผ่านบรรทัดคำสั่ง

คำสั่งที่ใช้บ่อย:

- `-i`: ติดตั้งบริการ
- `-install`: ติดตั้งและเริ่มบริการ
- `-start`: เริ่มบริการ
- `-stop`: หยุดบริการ
- `-restart`: รีสตาร์ทบริการ
- `-status`: ดูสถานะบริการ
- `-u`: ถอนการติดตั้งบริการ
- `-uninstall`: หยุดและถอนการติดตั้งบริการ
- `-run`: รันในโหมดคอนโซล (สำหรับดีบัก)

> การติดตั้ง/ถอนการติดตั้ง/เริ่ม/หยุด โดยทั่วไปต้องใช้สิทธิ์ผู้ดูแลระบบ (Windows) หรือ root (Linux)

### 3) การผสานรวม ASP.NET Core / Worker

อ้างอิง `NewLife.Extensions.Hosting.AgentService` และเรียก `UseAgentService()` บน `HostBuilder` ของคุณ เพื่อเชื่อมวงจรชีวิตของ generic host เข้ากับการจัดการบริการของ Agent

---
## เอกสาร

- [คู่มือการใช้งานและปฏิบัติการ NewLife.Agent (จีน)](./Doc/Agent-使用与运维手册.md)
- [เอกสารความต้องการ (จีน)](./Doc/需求文档.md)
- [รายการฟีเจอร์ (จีน)](./Doc/功能清单.md)
- [การออกแบบสถาปัตยกรรม (จีน)](./Doc/架构设计.md)
- [การวิเคราะห์คู่แข่ง (จีน)](./Doc/竞品分析.md)
- [บันทึกการเปลี่ยนแปลง (จีน)](./ChangeLog.md)
- [บันทึกการเปลี่ยนแปลง (อังกฤษ)](./ChangeLog.en.md)

---
## ติดตั้งอย่างรวดเร็ว

เพิ่มแพ็กเกจไปยังโปรเจ็กต์ที่มีอยู่:

```bash
dotnet add package NewLife.Agent
```

หรือสร้างโปรเจ็กต์บริการใหม่จากเทมเพลต:

```bash
dotnet new install NewLife.Templates
dotnet new service --name agent
cd agent
dotnet run
```

---
## แผนผังระบบนิเวศ

NewLife คือระบบนิเวศแบบหลายชั้นของโปรเจ็กต์โอเพนซอร์สที่แยกเวอร์ชันจากกัน แผนผังด้านล่างใช้ร่วมกันแบบคำต่อคำในทุกคลังของ NewLife; แต่ละโปรเจ็กต์ลิงก์ไปยังคลังของตนและแพ็กเกจ NuGet หลัก

| โปรเจ็กต์ | หน้าที่ | ดาวน์โหลด |
| --- | --- | --- |
| **รากฐาน** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | การบันทึก, การกำหนดค่า, แคช, เครือข่าย, การทำให้เป็นอนุกรม, การจัดตารางเวลา และ APM tracing | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | มิดเดิลแวร์ข้อมูล: ตารางเดี่ยวระดับหมื่นล้านแถว, sharding อัตโนมัติ, การแยกอ่าน/เขียน, ฐานข้อมูลกว่า 10 ตัว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | ไลบรารีเครือข่ายประสิทธิภาพสูง: 1.77M pps / 14.5 Gbps บนเครื่องเดียว (TCP 1KB, 2026-10), การเชื่อมต่อ TCP อายุยาว 4M รายการ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | การสื่อสารโปรโตคอลและกรอบ RPC สำหรับแอปพลิเคชันไคลเอนต์/เซิร์ฟเวอร์และอุปกรณ์ IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | ติดตั้งแอปพลิเคชัน .NET เป็นดีมอนของระบบปฏิบัติการ: บริการ Windows และ systemd บน Linux | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | เทมเพลตโปรเจ็กต์ `dotnet new` สำหรับโปรเจ็กต์คอนโซล, เว็บ, API, บริการ, ข้อมูล และ IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **ข้อมูลและข้อความ** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | ไคลเอนต์ Redis ที่มีความหน่วงระดับไมโครวินาที ล้านครั้งต่อวินาที และคิวข้อความในตัว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | ไคลเอนต์ RocketMQ แบบ managed ล้วน สำหรับ Apache RocketMQ และ Alibaba Cloud Message Queue | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | ไคลเอนต์และเซิร์ฟเวอร์ MQTT รวมถึงการเชื่อมต่อ Alibaba Cloud IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | ฐานข้อมูลไฮบริดใน C#: แบบฝังตัวหรือแบบเครือข่าย, รีเลชันแนล, อนุกรมเวลา, คิวข้อความ และ KV ในตัวเดียว | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | ไดรเวอร์ MySql และเลเยอร์ตัวช่วยที่สร้างบนสแตกข้อมูลของ NewLife | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | ไดรเวอร์ TDengine ADO.NET แบบ managed ล้วน พร้อมการขนส่ง REST, WebSocket และ RPC แบบเนทีฟ ไม่ต้องพึ่งไบนารีเนทีฟ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | ไดรเวอร์ Presto/Trino ADO.NET แบบ C# ล้วน ไม่มีดีเพนเดนซีจากบุคคลที่สาม และผสานกับ ORM ของ XCode | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **เว็บและระบบกระจาย** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | กรอบแพลตฟอร์มผู้ดูแลระบบที่รวดเร็ว: สิทธิ์, SSO, เซิร์ฟเวอร์ OAuth และโครง CRUD | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | ตัวอย่างฟรอนต์เอนด์แบบแยกส่วนสำหรับ Cube: แบ็กเอนด์ WebAPI พร้อม Swagger และไคลเอนต์ React, Vue และ Blazor | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | แพลตฟอร์มบริการแบบกระจาย: การจัดการโหนด, APM, ศูนย์การกำหนดค่า, registry และศูนย์ Release | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | แพลตฟอร์มจัดงานแบบกระจายและการจัดตารางข้อมูลแบบเรียลไทม์ พร้อม sharding, retry และ backfill | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI และ Vision** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | ไคลเอนต์แบบรวมศูนย์สำหรับผู้ให้บริการ LLM 46 ราย พร้อม ChatAI แอปแชทเว็บที่พร้อมใช้งาน | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | รากฐาน imaging แบบ managed ล้วน: โมเดลพิกเซล, สัญญา codec, การวาด และเมทาดาทา โดยไม่พึ่งไบนารีเนทีฟ | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | อัลกอริทึม Vision: OCR, บาร์โค้ด, การตรวจจับวัตถุ และการจดจำใบหน้า บนพื้นฐาน NewLife.Imaging | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | แมชชีนเลิร์นนิงแบบตารางสำหรับ .NET: เปลี่ยนตารางฐานข้อมูลและชีต Excel เป็นโมเดลพยากรณ์และจำแนกที่นำไปใช้ได้จริง | — |
| **อุตสาหกรรมและ IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | ไลบรารีมาตรฐาน IoT ที่กำหนดสัญญาโปรโตคอลและนามธรรมของอุปกรณ์ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | การใช้งาน Modbus TCP/RTU/ASCII บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | โปรโตคอล PLC ของ Siemens บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | โปรโตคอล PLC ของ Omron บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | โปรโตคอล PLC Mitsubishi Melsec บนพื้นฐาน NewLife.IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | ไดรเวอร์สื่อสาร PLC ของ Schneider ที่สร้างบน Modbus TCP | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | ไคลเอนต์ OPC สำหรับการเข้าถึงข้อมูลอุตสาหกรรม | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | สแตกโปรโตคอล BACnet สำหรับระบบอัตโนมัติในอาคาร | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | โปรโตคอล LoRaWAN กำลังส่งต่ำแบบเครือข่ายกว้าง สำหรับการเชื่อมต่อ IoT ระยะไกล | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | แพลตฟอร์ม IoT โอเพนซอร์สแบบเบา พร้อมการจัดการเกตเวย์และอุปกรณ์ | — |
| **โทรมาติกส์ยานพาหนะ** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | โปรโตคอลระบุตำแหน่งยานพาหนะ JT/T 808: ข้อความกว่า 70 ชนิด, 2011/2013/2019 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | โปรโตคอลแพลตฟอร์มถึงแพลตฟอร์ม JT/T 809 สำหรับหน่วยงานขนส่ง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | วิดีโอในรถ JT/T 1078: การแยกวิเคราะห์ RTP, remux เป็น FLV/fMP4 และการสตรีมสด | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **คอมโพเนนต์เฉพาะทาง** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | แพ็กเกจเดียวสำหรับ Excel, Word, PPT, PDF และรูปแบบเอกสารกว่า 15 แบบ | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | เสียงข้ามแพลตฟอร์ม: codec, I/O อุปกรณ์, DSP, คอนเทนเนอร์ และสตรีมมิ่ง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | codec วิดีโอ, รูปแบบคอนเทนเนอร์, การประมวลผลเฟรม และสตรีมมิ่ง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | อินเทอร์เฟซแบบรวมศูนย์เหนือ Baidu, AMap, Tencent และ Tianditu พร้อม geocoding และการแปลงพิกัด | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | การระบุตำแหน่ง IPv4 ด้วยฐานข้อมูลออฟไลน์แบบ memory-mapped และ API ออนไลน์เป็นตัวสำรอง | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | ไลบรารีระบุวันหยุดจีนและวันทำการชดเชย พร้อมข้อมูลรายปีในตัวและรองรับเทศกาลจันทรคติ ทำงานแบบออฟไลน์ทั้งหมด | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **เครื่องมือและผลิตภัณฑ์** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | กล่องเครื่องมือนักพัฒนา: เครือข่าย, พอร์ตอนุกรม, การเข้ารหัส, regex, Modbus และ MQTT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | ส่วนขยายการทดสอบหน่วย: คลาสฐานสำหรับทดสอบ, การทดสอบแบบขับด้วยข้อมูล และตัวช่วย dependency injection | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | ระบบจัดการซอร์สโค้ด Git ที่โฮสต์เอง | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | ติดตั้งรันไทม์ .NET ที่ตรงกันโดยอัตโนมัติเมื่อเปิดจากโฮสต์รุ่นเก่า | — |

> ป้ายแสดงแพ็กเกจหลักของแต่ละโปรเจ็กต์; แพ็กเกจธีม ส่วนขยาย และแพ็กเกจดาวเทียมแสดงอยู่ในหน้า NuGet ของแต่ละโปรเจ็กต์ แพ็กเกจกว่า 30 รายการที่ไม่ได้ระบุไว้ที่นี่ (FTP, ส่วนขยาย Office, ไดรเวอร์โปรโตคอล และอื่น ๆ) มีอยู่ใน[องค์กร NewLifeX](https://github.com/NewLifeX) และบน [newlifex.com](https://newlifex.com)

## ทีมงาน

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

ทีม NewLife ก่อตั้งในปี 2002 และใช้เวลากว่าสองทศวรรษในระบบนิเวศ .NET และ IoT ดูแลโปรเจ็กต์โอเพนซอร์สเกือบ 100 โปรเจ็กต์ (44 โปรเจ็กต์เป็นแกนของแผนผังนี้) และส่งมอบโซลูชันซอฟต์แวร์และฮาร์ดแวร์แบบครบวงจรสำหรับอุตสาหกรรมพลังงาน โลจิสติกส์ การแพทย์ การควบคุมอุตสาหกรรม และอินเทอร์เน็ต เรายึดคติว่า "การเรียนรู้ไม่มีอาวุโส ผู้เชี่ยวชาญคือผู้ที่ได้รับความนับถือ"

คอมโพเนนต์โอเพนซอร์สถูกดาวน์โหลด <!--nuget-total:start-->6.48M<!--nuget-total:end--> ครั้งจาก NuGet (ทั้งระบบนิเวศ ณ 2026-10)

เว็บไซต์: https://newlifex.com · องค์กรโอเพนซอร์ส: https://github.com/NewLifeX

<details>
<summary>บัญชีทางการ WeChat: 智能大石头 (สแกนเพื่อติดตาม)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## สัญญาอนุญาต

สัญญาอนุญาต MIT © 2002-2026 NewLife Team

[GitHub](https://github.com/NewLifeX/NewLife.Agent) | [เว็บไซต์](https://newlifex.com)
