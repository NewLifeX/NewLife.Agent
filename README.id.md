# NewLife.Agent - Daemon Layanan & Kerangka Operasional Lintas Platform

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> Terjemahan ini dipelihara bersama dengan [English README](README.md); jika ada perbedaan, versi bahasa Inggris yang berlaku.

NewLife.Agent memasang aplikasi .NET sebagai layanan sistem dan menyatukan layanan Windows, systemd Linux, serta launchd macOS — termasuk pemantauan kesehatan, mulai ulang otomatis, dan panel web.

Tutorial: https://newlifex.com/core/agent

---
## Ikhtisar

`NewLife.Agent` adalah kerangka kerja berorientasi layanan untuk aplikasi yang berjalan lama. Program konsol/Web/Worker dapat di-host dengan cepat sebagai layanan sistem operasi, dan kemampuan pemasangan, mulai/berhenti, pemantauan, mulai ulang, serta pemecahan masalah tersedia secara terpadu.

Platform yang didukung:

- Windows (Layanan / mulai otomatis saat login)
- Linux (Systemd / Procd / RcInit, dll.)
- macOS (LaunchAgent)

Framework yang didukung:

- `NewLife.Agent`: `net40;net45;net461;netstandard2.0;netstandard2.1;net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`
- `NewLife.Extensions.Hosting.AgentService`: `netcoreapp3.1;net5.0;net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`

---
## Keunggulan

- **Pengembangan dan Operasi Terpadu**: Warisi `ServiceBase` untuk memperoleh kemampuan tata kelola layanan secara menyeluruh.
- **Dasbor Web Bawaan**: Panel manajemen ringan untuk melihat status dan menjalankan operasi di browser, dengan panel ekstensi dan pergantian tema, autentikasi token bawaan serta perlindungan brute-force; secara default hanya mendengarkan di localhost (`WebBind` dapat membukanya ke LAN), menampilkan halaman penyiapan lokal saat pertama kali dijalankan untuk menetapkan kata sandi administrator (tidak ada berkas kata sandi awal; kosongkan `WebPassword` lalu mulai ulang untuk menjalankan penyiapan lagi), dan memerlukan `AllowInsecureRemote=true` untuk pengikatan HTTP polos non-loopback.
- **Lokalisasi 31 Bahasa**: Perintah bawaan, deskripsi konfigurasi, pesan hosting, dan dasbor web mendukung 31 bahasa dengan pengalihan bahasa dan RTL; budaya permintaan diselesaikan otomatis oleh NewLife.Core.
- **Adaptasi Otomatis Lintas Platform**: Memilih implementasi host yang paling sesuai untuk setiap sistem operasi secara otomatis.
- **Dukungan Publikasi NativeAOT**: Perintah bawaan dan dasbor web sepenuhnya disesuaikan untuk trimming/AOT; build `net8.0+` menghasilkan nol peringatan `IsAotCompatible`, dan CI mencakup 12 RID: 9 target menjalankan smoke test sungguhan (8 target native + linux-loongarch64 di bawah emulasi mode pengguna QEMU), sedangkan target silang (linux-arm/linux-musl-arm/linux-musl-arm64) memperoleh verifikasi publikasi.
- **Unit Test Multi-Arsitektur**: win-x64 / linux-x64 / linux-arm64 berjalan native, dan linux-loongarch64 (Loongson) menjalankan seluruh rangkaian pengujian di bawah emulasi mode pengguna QEMU; dipicu oleh push/PR dan mendukung eksekusi manual.
- **Sistem Perintah Bawaan**: Mendukung `-install/-start/-stop/-restart/-status/-run`.
- **Pemantauan Kesehatan & Penyembuhan Mandiri**: Komponen HealthMonitor menyediakan ambang batas memori/utas/handle, mulai ulang terjadwal, dan pemeriksaan kesehatan WatchDog.
- **Ramah Multi-Instans**: Konfigurasikan nilai `ServiceName` yang berbeda untuk menyebarkan beberapa instans dari satu program.
- **Paket Ekstensi Integrasi Host**: Membawa aplikasi ASP.NET Core/Worker ke dalam manajemen siklus hidup layanan yang terpadu.

---
## Memulai

### 1) Layanan Minimal

Warisi `ServiceBase` dan panggil `Main(args)` pada titik masuk:

- Timpa `StartWork(String reason)` untuk memulai logika bisnis Anda
- Timpa `StopWork(String reason)` untuk berhenti dan membersihkan sumber daya

### 2) Operasi Baris Perintah

Perintah umum:

- `-i`: Memasang layanan
- `-install`: Memasang dan memulai layanan
- `-start`: Memulai layanan
- `-stop`: Menghentikan layanan
- `-restart`: Memulai ulang layanan
- `-status`: Melihat status layanan
- `-u`: Menghapus pemasangan layanan
- `-uninstall`: Menghentikan dan menghapus pemasangan layanan
- `-run`: Menjalankan dalam mode konsol (untuk debugging)

> Memasang/menghapus pemasangan/memulai/menghentikan layanan biasanya memerlukan hak Administrator (Windows) atau root (Linux).

### 3) Integrasi ASP.NET Core / Worker

Rujuk `NewLife.Extensions.Hosting.AgentService` dan panggil `UseAgentService()` pada `HostBuilder` Anda untuk menghubungkan siklus hidup host generik dengan tata kelola layanan Agent.

---
## Dokumentasi

- [Panduan Pengguna dan Operasi NewLife.Agent (Tionghoa)](./Doc/Agent-使用与运维手册.md)
- [Dokumen Kebutuhan (Tionghoa)](./Doc/需求文档.md)
- [Daftar Fitur (Tionghoa)](./Doc/功能清单.md)
- [Desain Arsitektur (Tionghoa)](./Doc/架构设计.md)
- [Analisis Kompetitor (Tionghoa)](./Doc/竞品分析.md)
- [Catatan Perubahan (Tionghoa)](./ChangeLog.md)
- [Catatan Perubahan (Inggris)](./ChangeLog.en.md)

---
## Instalasi Cepat

Tambahkan paket ke proyek yang sudah ada:

```bash
dotnet add package NewLife.Agent
```

Atau buat proyek layanan baru dari templat:

```bash
dotnet new install NewLife.Templates
dotnet new service --name agent
cd agent
dotnet run
```

---
## Peta Ekosistem

NewLife adalah ekosistem berlapis yang terdiri dari proyek sumber terbuka dengan versi independen. Peta di bawah ini dibagikan secara identik oleh setiap repositori NewLife; setiap proyek menautkan ke repositorinya dan paket NuGet utamanya.

| Proyek | Fungsinya | Unduhan |
| --- | --- | --- |
| **Fondasi** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Logging, konfigurasi, caching, jaringan, serialisasi, penjadwalan, dan tracing APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware data: tabel tunggal pada skala puluhan miliar baris, sharding otomatis, pemisahan baca-tulis, 10+ basis data. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Pustaka jaringan berperforma tinggi: 1,77 juta pps / 14,5 Gbps pada satu mesin (TCP 1KB, 2026-10), 4 juta koneksi TCP berumur panjang. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Komunikasi protokol dan kerangka RPC untuk aplikasi klien/server dan perangkat IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Memasang aplikasi .NET sebagai daemon sistem operasi: layanan Windows dan systemd Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Template proyek `dotnet new` untuk proyek konsol, web, API, layanan, data, dan IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Data & Pesan** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Klien Redis dengan latensi mikrodetik, jutaan operasi per detik, dan antrean pesan bawaan. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Klien RocketMQ sepenuhnya managed untuk Apache RocketMQ dan Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Klien dan server MQTT, termasuk konektivitas Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Basis data hibrida dalam C#: tertanam atau melalui jaringan, relasional, deret waktu, antrean pesan, dan KV dalam satu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Driver MySql dan lapisan pembantu yang dibangun di atas tumpukan data NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Driver ADO.NET TDengine sepenuhnya managed dengan transport REST, WebSocket, dan RPC native, tanpa dependensi native. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Driver ADO.NET Presto/Trino C# murni tanpa dependensi pihak ketiga dengan integrasi ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web & Terdistribusi** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Kerangka platform admin yang cepat: izin, SSO, server OAuth, dan scaffolding CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Contoh front-end terpisah untuk Cube: backend WebAPI dengan Swagger plus klien React, Vue, dan Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Platform layanan terdistribusi: manajemen node, APM, pusat konfigurasi, registry, dan pusat rilis. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Platform penjadwalan tugas terdistribusi dan data real-time dengan sharding, retry, dan backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI & Visi** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Klien terpadu untuk 46 penyedia LLM plus ChatAI, aplikasi obrolan web siap pakai. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Fondasi imaging sepenuhnya managed: model piksel, kontrak codec, penggambaran, dan metadata tanpa dependensi native. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Algoritma visi: OCR, barcode, deteksi objek, dan pengenalan wajah di atas NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Machine learning tabular untuk .NET: mengubah tabel basis data dan lembar Excel menjadi model prediksi serta klasifikasi yang siap diterapkan. | — |
| **Industri & IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Pustaka standar IoT yang mendefinisikan kontrak protokol dan abstraksi perangkat. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Implementasi Modbus TCP/RTU/ASCII di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Protokol PLC Siemens di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Protokol PLC Omron di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Protokol PLC Mitsubishi Melsec di atas NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Driver komunikasi PLC Schneider yang dibangun di atas Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Klien OPC untuk akses data industri. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Tumpukan protokol otomasi gedung BACnet. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Protokol area luas berdaya rendah LoRaWAN untuk konektivitas IoT jarak jauh. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Platform IoT sumber terbuka yang ringan dengan manajemen gateway dan perangkat. | — |
| **Telematika Kendaraan** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protokol penentuan posisi kendaraan JT/T 808: 70+ badan pesan, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protokol platform-ke-platform JT/T 809 untuk otoritas transportasi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video dalam kendaraan JT/T 1078: parsing RTP, remuxing FLV/fMP4, dan streaming langsung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Komponen Domain** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Satu paket untuk Excel, Word, PPT, PDF, dan 15+ format dokumen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Audio lintas platform: codec, I/O perangkat, DSP, kontainer, dan streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, format kontainer, pemrosesan frame, dan streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Antarmuka terpadu atas Baidu, AMap, Tencent, dan Tianditu dengan geocoding dan konversi koordinat. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Geolokasi IPv4 dengan basis data offline memory-mapped dan API online sebagai fallback. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Pustaka identifikasi hari libur Tiongkok dan hari kerja pengganti dengan data tahunan bawaan serta dukungan festival lunar, sepenuhnya offline. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Perkakas & Produk** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Kotak alat pengembang: jaringan, port serial, kripto, regex, Modbus, dan MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Ekstensi unit test: kelas dasar pengujian, pengujian berbasis data, dan pembantu injeksi dependensi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistem manajemen kode sumber Git yang dihosting sendiri. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Memasang runtime .NET yang sesuai secara otomatis saat diluncurkan dari host yang lebih lama. | — |

> Badge menampilkan paket utama setiap proyek; paket tema, ekstensi, dan satelit tercantum di halaman NuGet masing-masing. 30+ paket yang tidak tercantum di sini (FTP, ekstensi Office, driver protokol, dan lainnya) tersedia di [organisasi NewLifeX](https://github.com/NewLifeX) dan di [newlifex.com](https://newlifex.com).

## Tim

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Didirikan pada tahun 2002, tim NewLife telah berkecimpung lebih dari dua dekade di ekosistem .NET dan IoT, memelihara hampir 100 proyek sumber terbuka (44 di antaranya menjadi inti peta ini), dan menghadirkan solusi perangkat lunak serta perangkat keras terintegrasi untuk industri energi, logistik, kesehatan, kendali industri, dan internet. Kami berpegang pada semboyan "belajar tidak mengenal senioritas — penguasaan yang mendatangkan rasa hormat".

Komponen sumber terbuka telah diunduh <!--nuget-total:start-->6.48M<!--nuget-total:end--> kali dari NuGet (seluruh ekosistem, per 2026-10).

Situs web: https://newlifex.com · Organisasi sumber terbuka: https://github.com/NewLifeX

<details>
<summary>Akun Resmi WeChat: 智能大石头 (pindai untuk mengikuti)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Lisensi

Lisensi MIT © 2002-2026 Tim NewLife

[GitHub](https://github.com/NewLifeX/NewLife.Agent) | [Website](https://newlifex.com)
