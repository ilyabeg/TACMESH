# TACMESH

This project is a decentralized, mobile ad-hoc network (MANET) communication system designed for ground tactical forces operating in environments without existing infrastructure. It enables resilient communication and situational awareness by turning every user's device into a secure, mobile routing node.

## Features

- **Delay-Tolerant Encrypted Messaging:** Uses store-and-forward routing to hold encrypted messages when no continuous path exists, automatically delivering them hop-by-hop as soon as devices move into range.

- **Predictive Network Graphing:** Dynamically maps the network topology in real time and proactively alerts the team commander about critical nodes whose failure or movement would divide the network.

- **Tactical Evacuation Routing:** Calculates optimal casualty evacuation paths over real-world maps by simultaneously weighting travel time, threat exposure, and communication signal quality.

## System Environments

This project was built on these systems:

* Backend environment: [.NET SDK (LTS)](https://dotnet.microsoft.com/download)
* [Node.js (LTS)](https://nodejs.org/)
* Project Management: [Git](https://git-scm.com/)
* Database: [DB Browser for SQLite](https://sqlitebrowser.org/)
* IDEs: Visual Studio or VS Code

### Build Environment Versions

The following environment versions were used:

**Node.js version**
```text
v24.21.0
```

**.NET version**
```text
.NET SDK:
 Version:           10.0.401
 Commit:            e34a38d2ae
 Workload version:  10.0.400-manifests.b0700452
 MSBuild version:   18.9.11+e34a38d2a

Runtime Environment:
 OS Name:     Windows
 OS Version:  10.0.26200
 OS Platform: Windows
 RID:         win-x64
 Base Path:   C:\Program Files\dotnet\sdk\10.0.401\

.NET workloads installed:
There are no installed workloads to display.
Configured to use workload sets when installing new manifests.
No workload sets are installed. Run "dotnet workload restore" to install a workload set.

Host:
  Version:      10.0.12
  Architecture: x64
  Commit:       95017c711e

.NET SDKs installed:
  10.0.401 [C:\Program Files\dotnet\sdk]

.NET runtimes installed:
  Microsoft.AspNetCore.App 10.0.12 [C:\Program Files\dotnet\shared\Microsoft.AspNetCore.App]
  Microsoft.NETCore.App 10.0.12 [C:\Program Files\dotnet\shared\Microsoft.NETCore.App]
  Microsoft.WindowsDesktop.App 10.0.12 [C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App]

Other architectures found:
  x86   [C:\Program Files (x86)\dotnet]
    registered at [HKLM\SOFTWARE\dotnet\Setup\InstalledVersions\x86\InstallLocation]

Environment variables:
  Not set

global.json file:
  Not found

Learn more:
  https://aka.ms/dotnet/info

Download .NET:
  https://aka.ms/dotnet/download
```

## Mission Package & Mission Package Builder

The Mission Package is a lightweight, offline generated, cryptographically signed archive that bundles everything each TACMESH node needs before heading into the field. Including the mission package version, public keys and roles for all personnel, the area's Digital Elevation Model (DEM) and more. Because every node verifies this package offline against the mission's public trust key, the entire network can authenticate users and encrypt communications with zero central server.

The offline Mission Package Builder is a separate desktop application from the main TACMESH app. It uses Photino.NET (v4+) with a React + TypeScript frontend to build, sign, and export the Mission Package archive for use in the main TACMESH application.

### System Requirements

The Mission Package Builder depends on the operating system's native web engine. If your OS is missing any of the dependencies below, install them before running `TacMesh.Builder`:

* **.NET 10 SDK** (for the C# Photino host) and **Node.js (LTS)** (for building the React frontend).

* **Windows 11**: Microsoft Edge WebView2 is pre-installed. Nothing to install.

* **Windows 10**: Install the Microsoft Edge WebView2 Evergreen Runtime if missing:

```powershell
winget install Microsoft.EdgeWebView2Runtime
```

* **Linux (Debian/Ubuntu/Raspberry Pi OS)**: Photino.NET v4.x specifically requires GTK 3 and WebKitGTK 4.1 (older 4.0 will fail to load):

```bash
sudo apt update && sudo apt install -y libgtk-3-0 libwebkit2gtk-4.1-0
```

* **macOS (10.15+)**: WKWebView and Cocoa are built into the OS. Nothing to install.

## Installation

Run the following to install the project:

```bash

```

## Project Execution

How to run the project:

```bash

```

## Contact Me

My mail - [ilyabegichev@gmail.com](https://gmail.com)
Project Link: [https://github.com/ilyabeg/TACMESH.git](https://github.com)
