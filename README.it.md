# NewLife.Agent - Daemon di servizio e framework operativo multipiattaforma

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md) | [Türkçe](README.tr.md) | [Bahasa Indonesia](README.id.md) | [فارسی](README.fa.md) | [한국어](README.ko.md) | [Tiếng Việt](README.vi.md) | [العربية](README.ar.md) | [ไทย](README.th.md) | [Bahasa Melayu](README.ms.md)
<!-- lang:end -->

> Questa traduzione è mantenuta insieme al [English README](README.md); in caso di divergenze prevale la versione inglese.

NewLife.Agent installa le applicazioni .NET come servizi di sistema e unifica servizi Windows, Linux systemd e macOS launchd, con monitoraggio dello stato, riavvio automatico e pannello web.

Tutorial: https://newlifex.com/core/agent

---
## Panoramica

`NewLife.Agent` è un framework orientato ai servizi per applicazioni a esecuzione prolungata. Permette di ospitare rapidamente programmi console/Web/Worker come servizi del sistema operativo e offre capacità unificate di installazione, avvio/arresto, monitoraggio, riavvio e diagnostica dei problemi.

Piattaforme supportate:

- Windows (servizio / avvio automatico all'accesso)
- Linux (Systemd / Procd / RcInit, ecc.)
- macOS (LaunchAgent)

Framework supportati:

- `NewLife.Agent`: `net40;net45;net461;netstandard2.0;netstandard2.1;net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`
- `NewLife.Extensions.Hosting.AgentService`: `netcoreapp3.1;net5.0;net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`

---
## Funzionalità principali

- **Sviluppo e operazioni integrati**: ereditando `ServiceBase` si ottengono tutte le capacità di gestione del servizio.
- **Dashboard web integrata**: un pannello di gestione leggero per visualizzare lo stato ed eseguire operazioni nel browser, con pannelli di estensione e cambio di tema, autenticazione con token e protezione contro i tentativi di forza bruta; per impostazione predefinita è in ascolto su localhost (`WebBind` può esporlo alla LAN), al primo avvio mostra una pagina locale di configurazione per impostare la password dell'amministratore (nessun file di password iniziale; svuotare `WebPassword` e riavviare per rieseguire la configurazione) e richiede `AllowInsecureRemote=true` per il binding HTTP non cifrato su indirizzi non di loopback.
- **Localizzazione in 31 lingue**: comandi integrati, descrizioni della configurazione, messaggi di hosting e dashboard web supportano 31 lingue con cambio lingua e RTL; la cultura della richiesta viene determinata automaticamente da NewLife.Core.
- **Adattamento automatico multipiattaforma**: seleziona automaticamente l'implementazione host più adatta per ogni sistema operativo.
- **Supporto alla pubblicazione nativa NativeAOT**: comandi integrati e dashboard web sono completamente adattati a trimming/AOT; le build `net8.0+` non generano alcun avviso `IsAotCompatible` e la CI copre 12 RID: 9 target eseguono veri smoke test (8 target nativi + linux-loongarch64 in emulazione QEMU in modalità utente), mentre i target incrociati (linux-arm/linux-musl-arm/linux-musl-arm64) vengono verificati con la pubblicazione.
- **Unit test multiarchitettura**: win-x64 / linux-x64 / linux-arm64 vengono eseguiti nativamente e linux-loongarch64 (Loongson) esegue l'intera suite in emulazione QEMU in modalità utente; attivati da push/PR e disponibili anche in esecuzione manuale.
- **Sistema di comandi integrato**: supporta `-install/-start/-stop/-restart/-status/-run`.
- **Monitoraggio dello stato e auto-ripristino**: il componente HealthMonitor offre soglie per memoria/thread/handle, riavvii pianificati e controlli di integrità WatchDog.
- **Più istanze senza problemi**: valori diversi di `ServiceName` consentono di distribuire più istanze di uno stesso programma.
- **Pacchetto di integrazione host**: porta le applicazioni ASP.NET Core/Worker sotto un ciclo di vita del servizio unificato.

---
## Per iniziare

### 1) Servizio minimale

Ereditare `ServiceBase` e chiamare `Main(args)` nel punto di ingresso:

- Eseguire l'override di `StartWork(String reason)` per avviare la logica di business
- Eseguire l'override di `StopWork(String reason)` per arrestarla e liberare le risorse

### 2) Operazioni da riga di comando

Comandi più comuni:

- `-i`: installa il servizio
- `-install`: installa e avvia il servizio
- `-start`: avvia il servizio
- `-stop`: arresta il servizio
- `-restart`: riavvia il servizio
- `-status`: mostra lo stato del servizio
- `-u`: disinstalla il servizio
- `-uninstall`: arresta e disinstalla il servizio
- `-run`: esegue in modalità console (per il debug)

> Installazione, disinstallazione, avvio e arresto richiedono in genere privilegi di amministratore (Windows) o root (Linux).

### 3) Integrazione con ASP.NET Core / Worker

Fare riferimento a `NewLife.Extensions.Hosting.AgentService` e chiamare `UseAgentService()` sul proprio `HostBuilder` per collegare il ciclo di vita dell'host generico alla gestione dei servizi di Agent.

---
## Documentazione

- [Manuale utente e operativo di NewLife.Agent (cinese)](./Doc/Agent-使用与运维手册.md)
- [Documento dei requisiti (cinese)](./Doc/需求文档.md)
- [Elenco delle funzionalità (cinese)](./Doc/功能清单.md)
- [Progettazione dell'architettura (cinese)](./Doc/架构设计.md)
- [Analisi della concorrenza (cinese)](./Doc/竞品分析.md)
- [Registro delle modifiche (cinese)](./ChangeLog.md)
- [Registro delle modifiche (inglese)](./ChangeLog.en.md)

---
## Installazione rapida

Aggiungere il pacchetto a un progetto esistente:

```bash
dotnet add package NewLife.Agent
```

Oppure creare un nuovo progetto di servizio dal modello:

```bash
dotnet new install NewLife.Templates
dotnet new service --name agent
cd agent
dotnet run
```

---
## Mappa dell'ecosistema

NewLife è un ecosistema a livelli di progetti open source con versioni indipendenti. La mappa seguente è condivisa testualmente da ogni repository NewLife; ogni progetto rimanda al proprio repository e al pacchetto NuGet principale.

| Progetto | Funzione | Download |
| --- | --- | --- |
| **Fondamenta** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Logging, configurazione, caching, rete, serializzazione, pianificazione e tracciamento APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Middleware dati: tabelle singole su scala di decine di miliardi di righe, sharding automatico, separazione lettura/scrittura, oltre 10 database. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | Libreria di rete ad alte prestazioni: 1,77 M pps / 14,5 Gbps su una singola macchina (TCP 1KB, 2026-10), 4 M connessioni TCP persistenti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Comunicazione di protocollo e framework RPC per applicazioni client/server e dispositivi IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Installa applicazioni .NET come servizi di sistema operativo: servizi Windows e systemd di Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Modelli di progetto `dotnet new` per console, web, API, servizi, dati e IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Dati e messaggistica** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Client Redis con latenza in microsecondi, milioni di operazioni al secondo e code di messaggi integrate. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Client RocketMQ interamente gestito per Apache RocketMQ e Alibaba Cloud Message Queue. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Client e server MQTT, inclusa la connettività IoT di Alibaba Cloud. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Database ibrido in C#: embedded o in rete, relazionale, serie temporali, coda di messaggi e KV in un unico prodotto. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Driver MySql e livello di supporto basati sullo stack dati NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Driver ADO.NET TDengine interamente gestito con trasporti REST, WebSocket e RPC nativo, senza dipendenze native. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Driver ADO.NET Presto/Trino in puro C# senza dipendenze di terze parti e con integrazione dell'ORM XCode. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web e distribuzione** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Framework rapido per piattaforme di amministrazione: permessi, SSO, server OAuth e scaffolding CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Esempio front-end disaccoppiato per Cube: back-end WebAPI con Swagger e client React, Vue e Blazor. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Piattaforma di servizi distribuiti: gestione dei nodi, APM, centro di configurazione, registry e centro di rilascio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Piattaforma di scheduling per attività distribuite e dati in tempo reale con sharding, nuovi tentativi e backfill. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **IA e visione** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Client unificato per 46 provider LLM, più ChatAI, un'applicazione web di chat pronta all'uso. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Base di imaging interamente gestita: modello di pixel, contratti dei codec, disegno e metadati senza alcuna dipendenza nativa. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Algoritmi di visione: OCR, codici a barre, rilevamento di oggetti e riconoscimento facciale su NewLife.Imaging. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Machine learning tabellare per .NET: trasforma tabelle di database e fogli Excel in modelli di previsione e classificazione distribuibili. | — |
| **Industriale e IoT** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Libreria standard IoT che definisce contratti di protocollo e astrazioni dei dispositivi. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Implementazione Modbus TCP/RTU/ASCII su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Protocollo per PLC Siemens su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Protocollo per PLC Omron su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Protocollo per PLC Mitsubishi Melsec su NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Driver di comunicazione per PLC Schneider basato su Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Client OPC per l'accesso ai dati industriali. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Stack del protocollo BACnet per l'automazione degli edifici. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Protocollo LoRaWAN a basso consumo per connettività IoT a lungo raggio. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Piattaforma IoT open source leggera con gestione di gateway e dispositivi. | — |
| **Telematica veicolare** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protocollo di posizionamento veicolare JT/T 808: oltre 70 corpi di messaggio, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Protocollo piattaforma-piattaforma JT/T 809 per le autorità dei trasporti. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Video a bordo veicolo JT/T 1078: parsing RTP, remuxing FLV/fMP4 e streaming live. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Componenti di dominio** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Un unico pacchetto per Excel, Word, PPT, PDF e oltre 15 formati di documento. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Audio multipiattaforma: codec, I/O dei dispositivi, DSP, container e streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Codec video, formati di container, elaborazione dei frame e streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Interfaccia unificata per Baidu, AMap, Tencent e Tianditu con geocodifica e conversione di coordinate. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Geolocalizzazione IPv4 con database offline mappato in memoria e fallback su API online. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Libreria per l'identificazione delle festività cinesi e dei giorni lavorativi compensati, con dati annuali integrati e supporto alle festività lunari, completamente offline. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Strumenti e prodotti** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Cassetta degli attrezzi per sviluppatori: rete, porta seriale, crittografia, regex, Modbus e MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Estensioni per gli unit test: classi base di test, test basati su dati e supporto alla dependency injection. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistema di gestione del codice sorgente Git ospitato autonomamente. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Installa automaticamente il runtime .NET corrispondente quando viene avviato da un host meno recente. | — |

> I badge mostrano il pacchetto principale di ogni progetto; i pacchetti di tema, estensione e satellite sono elencati nelle rispettive pagine NuGet. Gli oltre 30 pacchetti non elencati qui (FTP, estensioni Office, driver di protocollo e altro) sono disponibili nell'[organizzazione NewLifeX](https://github.com/NewLifeX) e su [newlifex.com](https://newlifex.com).

## Team

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

Fondato nel 2002, il team NewLife si occupa da più di due decenni dell'ecosistema .NET e IoT, mantiene quasi 100 progetti open source (44 dei quali sono il nucleo di questa mappa) e offre soluzioni integrate hardware e software per i settori energia, logistica, sanità, controllo industriale e internet. Il nostro motto è "l'apprendimento non ha anzianità — la padronanza conquista il rispetto".

I componenti open source sono stati scaricati <!--nuget-total:start-->6.48M<!--nuget-total:end--> volte da NuGet (a livello di ecosistema, al 2026-10).

Sito web: https://newlifex.com · Organizzazione open source: https://github.com/NewLifeX

<details>
<summary>Account ufficiale WeChat: 智能大石头 (scansiona per seguire)</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## Licenza

MIT License © 2002-2026 NewLife Team

[GitHub](https://github.com/NewLifeX/NewLife.Agent) | [Sito web](https://newlifex.com)
