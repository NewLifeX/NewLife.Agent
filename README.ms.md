# NewLife.Agent - Daemon Perkhidmatan Merentas Platform & Rangka Kerja Operasi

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md)
<!-- lang:end -->

> Terjemahan ini diselenggara bersama [English README](README.md); jika berlaku percanggahan, versi bahasa Inggeris diutamakan.

NewLife.Agent memasang aplikasi .NET sebagai perkhidmatan sistem dan menyatukan perkhidmatan Windows, systemd Linux serta launchd macOS — termasuk pemantauan kesihatan, permulaan semula automatik dan panel web.

Tutorial: https://newlifex.com/core/agent

---
## Gambaran Keseluruhan

`NewLife.Agent` ialah rangka kerja berorientasikan perkhidmatan untuk aplikasi yang berjalan lama. Program konsol/web/worker boleh dihoskan sebagai perkhidmatan sistem pengendalian dengan pantas, dan menyediakan keupayaan pemasangan, mula/henti, pemantauan, permulaan semula dan penyelesaian masalah yang seragam.

Platform yang disokong:

- Windows (Perkhidmatan / autostart semasa log masuk)
- Linux (Systemd / Procd / RcInit, dll.)
- macOS (LaunchAgent)

Rangka kerja yang disokong:

- `NewLife.Agent`: `net40;net45;net461;netstandard2.0;netstandard2.1;net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`
- `NewLife.Extensions.Hosting.AgentService`: `netcoreapp3.1;net5.0;net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`

---
## Sorotan

- **Pembangunan dan Operasi Bersepadu**: Warisi `ServiceBase` untuk memperoleh keupayaan tadbir urus perkhidmatan sepenuhnya.
- **Papan Pemuka Web Terbina Dalam**: Panel pengurusan ringan untuk melihat status dan menjalankan operasi dalam pelayar, dengan panel sambungan dan penukaran tema, pengesahan token terbina dalam serta perlindungan brute-force; ia mendengar pada localhost secara lalai (`WebBind` boleh mendedahkannya ke LAN), memaparkan halaman persediaan setempat pada permulaan pertama untuk menetapkan kata laluan pentadbir (tiada fail kata laluan awal; kosongkan `WebPassword` dan mulakan semula untuk menjalankan persediaan sekali lagi), dan memerlukan `AllowInsecureRemote=true` untuk pengikatan HTTP biasa pada alamat bukan gelung balik.
- **Penyetempatan 31 Bahasa**: Arahan terbina dalam, penerangan konfigurasi, mesej Hosting dan papan pemuka web menyokong 31 bahasa dengan penukaran bahasa dan RTL; budaya permintaan ditentukan secara automatik oleh NewLife.Core.
- **Penyesuaian Automatik Merentas Platform**: Memilih pelaksanaan hos yang paling sesuai secara automatik bagi setiap sistem pengendalian.
- **Sokongan Penerbitan Asli NativeAOT**: Arahan terbina dalam dan papan pemuka web disesuaikan sepenuhnya untuk trimming/AOT; binaan `net8.0+` tidak menghasilkan sebarang amaran `IsAotCompatible`, dan CI meliputi 12 RID: 9 sasaran menjalankan ujian asap sebenar (8 sasaran asli + linux-loongarch64 di bawah emulasi mod pengguna QEMU), manakala sasaran silang (linux-arm/linux-musl-arm/linux-musl-arm64) menjalani pengesahan penerbitan.
- **Ujian Unit Berbilang Seni Bina**: win-x64 / linux-x64 / linux-arm64 berjalan secara asli, dan linux-loongarch64 (Loongson) menjalankan keseluruhan suite ujian di bawah emulasi mod pengguna QEMU; dicetuskan oleh push/PR serta menyokong larian manual.
- **Sistem Arahan Terbina Dalam**: Menyokong `-install/-start/-stop/-restart/-status/-run`.
- **Pemantauan Kesihatan & Penyembuhan Diri**: Komponen HealthMonitor menyediakan ambang memori/benang/pemegang, permulaan semula berjadual dan pemeriksaan kesihatan WatchDog.
- **Mesra Berbilang Contoh**: Konfigurasikan nilai `ServiceName` yang berbeza untuk menggunakan berbilang contoh satu program.
- **Pakej Sambungan Integrasi Hos**: Membawa aplikasi ASP.NET Core/Worker ke bawah pengurusan kitaran hayat perkhidmatan yang bersatu.

---
## Bermula

### 1) Perkhidmatan Minimal

Warisi `ServiceBase` dan panggil `Main(args)` pada titik masuk:

- Ganti `StartWork(String reason)` untuk memulakan logik perniagaan anda
- Ganti `StopWork(String reason)` untuk berhenti dan membersihkan sumber

### 2) Operasi Baris Arahan

Arahan biasa:

- `-i`: Pasang perkhidmatan
- `-install`: Pasang dan mulakan perkhidmatan
- `-start`: Mulakan perkhidmatan
- `-stop`: Hentikan perkhidmatan
- `-restart`: Mulakan semula perkhidmatan
- `-status`: Lihat status perkhidmatan
- `-u`: Nyahpasang perkhidmatan
- `-uninstall`: Hentikan dan nyahpasang perkhidmatan
- `-run`: Jalankan dalam mod konsol (untuk nyahpepijat)

> Memasang/nyahpasang/memulakan/menghentikan perkhidmatan biasanya memerlukan keistimewaan Pentadbir (Windows) atau root (Linux).

### 3) Integrasi ASP.NET Core / Worker

Rujuk `NewLife.Extensions.Hosting.AgentService` dan panggil `UseAgentService()` pada `HostBuilder` anda untuk menjambatani kitaran hayat hos generik dengan tadbir urus perkhidmatan Agent.

---
## Dokumentasi

- [Manual Pengguna & Operasi NewLife.Agent (Cina)](./Doc/Agent-使用与运维手册.md)
- [Dokumen Keperluan (Cina)](./Doc/需求文档.md)
- [Senarai Ciri (Cina)](./Doc/功能清单.md)
- [Reka Bentuk Seni Bina (Cina)](./Doc/架构设计.md)
- [Analisis Pesaing (Cina)](./Doc/竞品分析.md)
- [Log Perubahan (Cina)](./ChangeLog.md)
- [Log Perubahan (Inggeris)](./ChangeLog.en.md)

---
## Pemasangan Pantas

Tambahkan pakej pada projek sedia ada:

```bash
dotnet add package NewLife.Agent
```

Atau cipta projek perkhidmatan baharu daripada templat:

```bash
dotnet new install NewLife.Templates
dotnet new service --name agent
cd agent
dotnet run
```

---
## Peta Ekosistem

NewLife ialah ekosistem berlapis yang terdiri daripada projek sumber terbuka berversi secara bebas. Peta di bawah dikongsi secara verbatim oleh setiap repositori NewLife; setiap projek memaut ke repositorinya dan pakej NuGet utamanya.

| Projek | Fungsi | Muat Turun |
| --- | --- | --- |
| **Asas** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Pengelogan, konfigurasi, cache, rangkaian, serialisasi, penjadualan dan penjejakan APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware data: jadual tunggal pada skala puluhan bilion, penserpihan automatik, pemisahan baca-tulis, 10+ pangkalan data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Pustaka rangkaian berprestasi tinggi: 1.77 juta pps / 14.5 Gbps pada satu mesin (TCP 1KB, 2026-10), 4 juta sambungan TCP jangka panjang. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Komunikasi protokol dan rangka kerja RPC untuk aplikasi klien/pelayan dan peranti IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Memasang aplikasi .NET sebagai daemon OS: perkhidmatan Windows dan systemd Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Templat projek `dotnet new` untuk projek konsol, web, API, perkhidmatan, data dan IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Data & Pemesejan** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Klien Redis dengan kependaman mikrosaat, berjuta operasi/s dan baris gilir mesej terbina dalam. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Klien RocketMQ terurus sepenuhnya untuk Apache RocketMQ dan Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Klien dan pelayan MQTT, termasuk kesambungan Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Pangkalan data hibrid dalam C#: terbenam atau berangkaian, relasional, siri masa, baris gilir mesej dan KV dalam satu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Pemacu MySql dan lapisan pembantu yang dibina di atas timbunan data NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Pemacu ADO.NET TDengine terurus sepenuhnya dengan pengangkutan REST, WebSocket dan RPC asli, tanpa kebergantungan asli. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Pemacu ADO.NET Presto/Trino C# tulen tanpa kebergantungan pihak ketiga dan integrasi ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Teragih** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Rangka kerja platform pentadbir pantas: kebenaran, SSO, pelayan OAuth dan perancah CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Contoh bahagian hadapan terpisah untuk Cube: bahagian belakang WebAPI dengan Swagger serta klien React, Vue dan Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Platform perkhidmatan teragih: pengurusan nod, APM, pusat konfigurasi, pendaftaran dan pusat pelepasan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform penjadualan tugas teragih dan data masa nyata dengan penserpihan, cubaan semula dan backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI & Penglihatan** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Klien bersatu untuk 46 penyedia LLM serta ChatAI, aplikasi sembang web sedia guna. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Asas pengimejan terurus sepenuhnya: model piksel, kontrak codec, lukisan dan metadata tanpa kebergantungan asli. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Algoritma penglihatan: OCR, kod bar, pengesanan objek dan pengecaman wajah di atas NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Pembelajaran mesin jadual untuk .NET: tukar jadual pangkalan data dan helaian Excel menjadi model ramalan dan pengelasan yang boleh diguna pakai. | — |
| **Industri & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Pustaka piawai IoT yang mentakrifkan kontrak protokol dan abstraksi peranti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Pelaksanaan Modbus TCP/RTU/ASCII di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Protokol PLC Siemens di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Protokol PLC Omron di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Protokol PLC Mitsubishi Melsec di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Pemacu komunikasi PLC Schneider yang dibina di atas Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Klien OPC untuk capaian data industri. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Timbunan protokol automasi bangunan BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Protokol luas kawasan berkuasa rendah LoRaWAN untuk kesambungan IoT jarak jauh. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Platform IoT sumber terbuka ringan dengan pengurusan gerbang dan peranti. | — |
| **Telematik Kenderaan** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protokol kedudukan kenderaan JT/T 808: 70+ badan mesej, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokol platform-ke-platform JT/T 809 untuk pihak berkuasa pengangkutan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video dalam kenderaan JT/T 1078: penghuraian RTP, remux FLV/fMP4 dan penstriman langsung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponen Domain** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Satu pakej untuk Excel, Word, PPT, PDF dan 15+ format dokumen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Audio merentas platform: codec, I/O peranti, DSP, kontena dan penstriman. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, format kontena, pemprosesan bingkai dan penstriman. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Antara muka bersatu untuk Baidu, AMap, Tencent dan Tianditu dengan geokod dan penukaran koordinat. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Geolokasi IPv4 dengan pangkalan data terpeta memori luar talian dan API dalam talian sebagai sandaran. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Pustaka pengenalpastian cuti China dan hari bekerja larasan dengan data tahunan terbina dalam dan sokongan perayaan lunar, sepenuhnya luar talian. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Alat & Produk** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Kotak alat pembangun: rangkaian, port bersiri, kripto, regex, Modbus dan MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Sambungan ujian unit: kelas asas ujian, ujian dipacu data dan pembantu suntikan kebergantungan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistem pengurusan kod sumber Git yang dihoskan sendiri. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Memasang runtime .NET yang sepadan secara automatik apabila dilancarkan daripada hos lama. | — |

> Lencana menunjukkan pakej utama setiap projek; pakej tema, sambungan dan satelit disenaraikan pada halaman NuGet masing-masing. 30+ pakej yang tidak disenaraikan di sini (FTP, sambungan Office, pemacu protokol dan banyak lagi) tersedia di bawah [organisasi NewLifeX](https://github.com/NewLifeX) dan di [newlifex.com](https://newlifex.com).

## Pasukan

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Ditubuhkan pada 2002, pasukan NewLife telah menghabiskan lebih dua dekad dalam ekosistem .NET dan IoT, menyelia hampir 100 projek sumber terbuka (44 daripadanya teras kepada peta ini), dan menyampaikan penyelesaian perisian serta perkakasan bersepadu untuk industri tenaga, logistik, penjagaan kesihatan, kawalan industri dan internet. Kami berpegang pada moto "ilmu tiada pangkat — penguasaan meraih penghormatan".

Komponen sumber terbuka telah dimuat turun <!--nuget-total:start-->6.48M<!--nuget-total:end--> kali daripada NuGet (seluruh ekosistem, setakat 2026-10).

Laman web: https://newlifex.com · Organisasi sumber terbuka: https://github.com/NewLifeX

<details>
<summary>Akaun Rasmi WeChat: 智能大石头 (imbas untuk mengikuti)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lesen

MIT License © 2002-2026 Pasukan NewLife

[GitHub](https://github.com/NewLifeX/NewLife.Agent) | [Laman Web](https://newlifex.com)
