# Mostaql Job Hunter 🎯💼

<p align="center">
  <img src="assets/icon.png" alt="Mostaql Job Hunter Logo" width="180" height="180" />
</p>

<p align="center">
  <b>Automated Windows Service for Scraping, Matching, and Instant Telegram Alerts for Mostaql (مستقل) Projects</b>
</p>

---

## 🌟 Overview

**Mostaql Job Hunter** is a high-performance background Windows Service built on **.NET 10** designed to monitor [Mostaql](https://mostaql.com) in real-time. It continuously scans for new freelance projects matching your tech stack, extracts project metadata, and sends instant alerts directly to your **Telegram** account/channel.

## ✨ Key Features

- **🚀 Real-Time Project Scraping:** Automatically monitors Mostaql's latest project postings with configurable polling intervals.
- **🎯 Smart Skill & Keyword Matching:** Filters projects based on programming languages, frameworks (.NET, C#, Python, React, Angular, PHP, Flutter, etc.), and Arabic freelance keywords.
- **📬 Telegram Instant Notifications:**
  - Dedicated bot channel for matching project leads.
  - Dedicated notifications bot for user-specific platform notifications & updates.
- **🛡️ Native Windows Service:** Runs seamlessly in the background with auto-recovery and auto-start on Windows boot.
- **🗄️ SQL Server / LocalDB Persistence:** Uses Dapper and EF Core to store and track seen projects, preventing duplicate notifications.
- **📦 Inno Setup Installer:** 1-click installer and uninstaller packaging for production deployment.

---

## 📂 Project Structure

```text
├── assets/                  # Application icons (PNG & multi-size ICO)
├── innosetup/               # Inno Setup installer script (setup.iss)
├── MostaqlJobHunter/        # Core .NET 10 Worker Service project
│   ├── Data/                # Database contexts and schemas
│   ├── Models/              # Data models (Project, Notification, etc.)
│   ├── Providers/           # Project providers and scraping logic
│   ├── Services/            # Telegram, Mostaql, Database, and Matching services
│   ├── appsettings.json     # Configuration file
│   └── Program.cs / Worker.cs
├── release/                 # Pre-built Windows installer (.exe)
└── build-release.ps1        # Automated build and packaging script
```

---

## ⚙️ Configuration (`appsettings.json`)

Configure your connection string, Telegram tokens, and preferences before running:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=MostaqlJobHunter;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Telegram": {
    "BotToken": "YOUR_TELEGRAM_BOT_TOKEN",
    "ChatId": 123456789
  },
  "TelegramNotifications": {
    "BotToken": "YOUR_NOTIFICATIONS_BOT_TOKEN",
    "ChatId": 123456789
  },
  "Mostaql": {
    "SessionCookie": "YOUR_MOSTAQL_SESSION_COOKIE"
  },
  "Monitor": {
    "IntervalSeconds": 10
  }
}
```

---

## 🔨 Building & Packaging

To compile the self-contained release and generate the Windows installer:

```powershell
.\build-release.ps1
```

The compiled installer will be saved to:
`release/MostaqlJobHunterSetup.exe`

---

## 📥 Installation

1. Run `release/MostaqlJobHunterSetup.exe` as Administrator.
2. The installer will register and start the `MostaqlJobHunter` Windows Service automatically.
3. You can edit configuration anytime via the Start Menu shortcut or directly at `{InstallDir}\appsettings.json`.

---

## 📜 License

This project is licensed under the MIT License.
