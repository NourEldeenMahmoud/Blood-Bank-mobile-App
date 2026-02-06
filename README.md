<div align="center">

# 🩸 Blood Bank Management System

### A Full-Stack Integrated Platform for Blood Donation Management

[![Flutter](https://img.shields.io/badge/Flutter-3.10+-02569B?logo=flutter)](https://flutter.dev)
[![.NET](https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![GitHub Stars](https://img.shields.io/github/stars/NourEldeenMahmoud/Blood-Bank-mobile-App?style=social)](https://github.com/NourEldeenMahmoud/Blood-Bank-mobile-App)

**Empowering donors and administrators with a seamless, integrated blood bank management experience**

[Features](#-key-features) • [Demo](#-demo) • [Installation](#-installation--setup) • [Architecture](#-architecture) • [Documentation](#-documentation)

---

</div>

---

## 📸 Hero Banner

<p align="center">
  <img src="docs/images/Dashboard.png" alt="BBMS Hero Banner" width="800"/>
</p>

<p align="center">
  <em>Connecting donors with life-saving opportunities through modern technology</em>
</p>

> **💡 Note**: The comprehensive **BBMS Desktop Application** with full source code, detailed documentation, and admin features is available in a separate repository: **[BBMS-Project](https://github.com/NourEldeenMahmoud/BBMS-Project)** 🖥️

---

## 📖 Project Story

### The Problem

Blood banks worldwide face critical challenges in managing donor relationships, tracking donations, and coordinating between donors and medical staff. Traditional systems often lack:

- **Real-time communication** between donors and blood bank administrators
- **Mobile accessibility** for donors to book appointments and track their donation history
- **Integrated workflows** that connect mobile donor apps with desktop administrative systems
- **Automated notifications** to keep donors informed about appointments and blood bank needs

### Why It Matters

Every second counts when lives are at stake. A streamlined blood bank management system can:

- **Reduce response time** for blood requests
- **Increase donor engagement** through easy-to-use mobile interfaces
- **Improve inventory management** with real-time tracking
- **Enhance donor retention** through personalized notifications and history tracking

### Our Solution

**BBMS** is a comprehensive, full-stack platform that bridges the gap between donors and administrators:

- **📱 Mobile App (Flutter)**: Donors can register, book appointments, view donation history, and receive notifications—all from their smartphones
- **🖥️ Desktop Application**: Administrators manage donors, process donations, track inventory, and coordinate transfusions through a powerful Windows desktop interface
- **🔌 REST API (.NET 6)**: A robust, well-documented API layer that seamlessly connects mobile and desktop applications to a shared database

<p align="center">
  <img src="docs/images/mobile-home.jpg" alt="Mobile Home Dashboard" width="300" style="margin-right: 20px;"/>
  <img src="docs/images/Dashboard.png" alt="Desktop Dashboard" width="300"/>
  <br/>
  <em>Mobile App (Left) ↔ Desktop App (Right) - Seamless Integration</em>
</p>

> **💡 Note**: The comprehensive **BBMS Desktop Application** with full source code, detailed documentation, and admin features is available in a separate repository: **[BBMS-Project](https://github.com/NourEldeenMahmoud/BBMS-Project)** 🖥️

---

## ✨ Key Features

### 🎯 Mobile App Features

| Feature | Description | Icon |
|---------|-------------|------|
| **🔐 Authentication** | Secure login and registration with phone number verification | 🔐 |
| **👤 Profile Management** | View and update personal information, blood type, and medical details | 👤 |
| **📅 Appointment Booking** | Book, reschedule, and cancel donation appointments with ease | 📅 |
| **📊 Donation History** | Track all past donations with detailed statistics and timeline | 📊 |
| **🔔 Real-time Notifications** | Receive instant updates about appointments, blood requests, and system messages | 🔔 |
| **📈 Statistics Dashboard** | View total donations, blood volume donated, and last donation date | 📈 |

### 🖥️ Desktop App Features

| Feature | Description | Icon |
|---------|-------------|------|
| **👥 Donor Management** | Comprehensive donor database with search, filter, and CRUD operations | 👥 |
| **🩸 Donation Processing** | Record donations, update blood inventory, and track blood units | 🩸 |
| **🔍 Match Finding** | Intelligent blood matching system for transfusion requests | 🔍 |
| **📊 Dashboard Analytics** | Real-time insights into donations, inventory levels, and donor statistics | 📊 |
| **🏥 Transfusion Management** | Manage transfusion requests and allocate blood units efficiently | 🏥 |

### 🔌 API Features

- **RESTful Architecture**: Clean, well-structured API endpoints
- **Swagger Documentation**: Interactive API testing and documentation
- **JWT Authentication**: Secure token-based authentication (configurable)
- **Error Handling**: Comprehensive error handling with meaningful messages
- **CORS Support**: Cross-origin resource sharing for mobile app integration

---

## 🎬 Demo

### Quick Demo

<p align="center">
  <img src="docs/images/mobile-login.jpg" alt="Mobile Login" width="200" style="margin: 10px;"/>
  <img src="docs/images/mobile-home.jpg" alt="Mobile Home" width="200" style="margin: 10px;"/>
  <img src="docs/images/mobile-schedule.jpg" alt="Mobile Schedule" width="200" style="margin: 10px;"/>
  <br/>
  <em>Mobile App Flow: Login → Home → Schedule Appointment</em>
</p>

**Try it yourself:**

```bash
# Clone the repository
git clone https://github.com/NourEldeenMahmoud/Blood-Bank-mobile-App.git
cd Blood-Bank-mobile-App

# Run the Web API
cd BBMS-DesktopApp/BBMS-WebAPI
dotnet run

# Run the Mobile App
cd ../../bbms_mobile
flutter pub get
flutter run
```

---

## 📱 Screenshots Gallery

### Mobile App Screenshots

<table>
<tr>
<td width="50%">
  <p align="center"><strong>Login Screen</strong></p>
  <img src="docs/images/mobile-login.jpg" alt="Mobile Login"/>
  <p align="center"><em>Secure authentication with phone number</em></p>
</td>
<td width="50%">
  <p align="center"><strong>Registration</strong></p>
  <img src="docs/images/mobile-register.jpg" alt="Mobile Register"/>
  <p align="center"><em>Quick and easy donor registration</em></p>
</td>
</tr>
<tr>
<td width="50%">
  <p align="center"><strong>Home Dashboard</strong></p>
  <img src="docs/images/mobile-home.jpg" alt="Mobile Home"/>
  <p align="center"><em>Overview of appointments and stats</em></p>
</td>
<td width="50%">
  <p align="center"><strong>Profile Management</strong></p>
  <img src="docs/images/mobile-profile.jpg" alt="Mobile Profile"/>
  <p align="center"><em>Personal information and settings</em></p>
</td>
</tr>
<tr>
<td width="50%">
  <p align="center"><strong>Appointment Scheduling</strong></p>
  <img src="docs/images/mobile-schedule.jpg" alt="Mobile Schedule"/>
  <p align="center"><em>Book and manage donation appointments</em></p>
</td>
<td width="50%">
  <p align="center"><strong>Notifications</strong></p>
  <img src="docs/images/mobile-notifications.jpg" alt="Mobile Notifications"/>
  <p align="center"><em>Stay updated with real-time alerts</em></p>
</td>
</tr>
</table>

### Desktop App Screenshots

<table>
<tr>
<td width="50%">
  <p align="center"><strong>Admin Dashboard</strong></p>
  <img src="docs/images/Dashboard.png" alt="Desktop Dashboard"/>
  <p align="center"><em>Comprehensive overview of blood bank operations</em></p>
</td>
<td width="50%">
  <p align="center"><strong>Donor Management</strong></p>
  <img src="docs/images/ManageDonors.png" alt="Manage Donors"/>
  <p align="center"><em>Complete donor database management</em></p>
</td>
</tr>
<tr>
<td width="50%">
  <p align="center"><strong>Donation Processing</strong></p>
  <img src="docs/images/Donate.png" alt="Donation Processing"/>
  <p align="center"><em>Record and process blood donations</em></p>
</td>
<td width="50%">
  <p align="center"><strong>Blood Match Finding</strong></p>
  <img src="docs/images/FindAMatch.png" alt="Find A Match"/>
  <p align="center"><em>Intelligent blood matching system</em></p>
</td>
</tr>
</table>

---

## 🚀 Step-by-Step Walkthrough

### Step 1: Donor Registration & Login

<p align="center">
  <img src="docs/images/mobile-register.jpg" alt="Step 1: Registration" width="300"/>
</p>

**What happens:**
1. Donor downloads the mobile app
2. Registers with phone number and basic information
3. Receives welcome notification
4. Logs in to access the dashboard

---

### Step 2: Booking a Donation Appointment

<p align="center">
  <img src="docs/images/mobile-schedule.jpg" alt="Step 2: Booking" width="300"/>
</p>

**What happens:**
1. Donor navigates to "Book Appointment"
2. Selects preferred date and time
3. Chooses donation location
4. Confirms booking
5. Receives confirmation notification

---

### Step 3: Admin Processing

<p align="center">
  <img src="docs/images/Donate.png" alt="Step 3: Admin Processing" width="300"/>
</p>

**What happens:**
1. Administrator sees new appointment in desktop app
2. Processes the donation when donor arrives
3. Updates blood inventory
4. Records donation details
5. Donor receives update notification

---

## 🏗️ Architecture

### System Architecture Diagram

<p align="center">
  <img src="docs/images/Dashboard.png" alt="System Architecture Overview" width="600"/>
  <br/>
  <em>Desktop Dashboard showing integrated system components</em>
</p>

### Component Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    BBMS Integrated Platform                   │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌──────────────┐      ┌──────────────┐      ┌──────────┐  │
│  │   Mobile     │      │   Web API    │      │ Desktop  │  │
│  │   (Flutter)  │◄─────►│  (.NET 6)    │◄─────►│  (WinUI) │  │
│  └──────────────┘      └──────────────┘      └──────────┘  │
│         │                      │                     │        │
│         │                      │                     │        │
│         └──────────────────────┼─────────────────────┘        │
│                                │                             │
│                         ┌──────▼──────┐                      │
│                         │   Database  │                      │
│                         │ (SQL Server)│                      │
│                         └─────────────┘                      │
│                                                               │
└─────────────────────────────────────────────────────────────┘
```

### Technology Stack

| Layer | Technology |
|-------|-----------|
| **Mobile Frontend** | Flutter (Dart) |
| **Desktop Frontend** | .NET Framework (WinForms) |
| **Backend API** | ASP.NET Core 6.0 |
| **Database** | SQL Server |
| **State Management** | Provider (Flutter) |
| **API Documentation** | Swagger/OpenAPI |

---

## 📁 Repository Structure

```
Blood-Bank-mobile-App/
│
├── 📱 bbms_mobile/                    # Flutter Mobile Application
│   ├── lib/
│   │   ├── config/                    # App configuration
│   │   ├── models/                   # Data models
│   │   ├── providers/                # State management
│   │   ├── routes/                   # Navigation routes
│   │   ├── screens/                  # UI screens
│   │   ├── services/                 # API services
│   │   ├── utils/                    # Utilities
│   │   └── widgets/                 # Reusable widgets
│   ├── android/                      # Android configuration
│   ├── ios/                          # iOS configuration
│   └── pubspec.yaml                  # Flutter dependencies
│
├── 🖥️ BBMS-DesktopApp/                # Desktop Application Suite
│   ├── BBMS/                         # Desktop UI (WinForms)
│   ├── BBMS-Business/                # Business logic layer
│   ├── BBMS-Data/                    # Data access layer
│   └── BBMS-WebAPI/                  # REST API (.NET 6)
│       ├── Controllers/              # API endpoints
│       ├── Services/                 # Business services
│       ├── Contracts/                # DTOs and models
│       ├── Infrastructure/           # Middleware, exception handling
│       └── appsettings.json          # Configuration
│
├── 📚 docs/                          # Documentation
│   ├── images/                       # Screenshots and diagrams
│   ├── gifs/                         # Demo animations
│   └── presentations/                # Project presentations
│
└── 📄 README.md                      # This file
```

<details>
<summary>📋 Click to expand full directory tree</summary>

```
Blood-Bank-mobile-App/
├── bbms_mobile/
│   ├── lib/
│   │   ├── config/
│   │   ├── models/
│   │   ├── providers/
│   │   ├── routes/
│   │   ├── screens/
│   │   ├── services/
│   │   ├── utils/
│   │   └── widgets/
│   ├── android/
│   ├── ios/
│   ├── web/
│   ├── windows/
│   ├── linux/
│   ├── macos/
│   └── pubspec.yaml
├── BBMS-DesktopApp/
│   ├── BBMS/
│   ├── BBMS-Business/
│   ├── BBMS-Data/
│   └── BBMS-WebAPI/
│       ├── Controllers/
│       ├── Services/
│       ├── Contracts/
│       ├── Infrastructure/
│       └── Program.cs
└── docs/
    ├── images/
    ├── gifs/
    └── presentations/
```

</details>

---

## ⚙️ Installation & Setup

### Prerequisites

- **.NET SDK 6.0+** ([Download](https://dotnet.microsoft.com/download))
- **Flutter SDK** ([Download](https://flutter.dev/docs/get-started/install))
- **SQL Server** (Local or Remote)
- **Visual Studio 2022** (for Desktop app) or **VS Code**
- **Android Studio** or **Xcode** (for mobile development)

### 1️⃣ Database Setup

1. **Restore/Create Database**
   ```sql
   -- Run your database scripts
   -- Example: Add_Egypt_Country.sql, Seed_Data.sql
   ```

2. **Configure Connection String**
   - Update `BBMS-Data/clsDataAccessSettings.cs` with your SQL Server connection string
   - Ensure WebAPI uses the same database

### 2️⃣ Web API Setup

```bash
# Navigate to WebAPI directory
cd BBMS-DesktopApp/BBMS-WebAPI

# Restore dependencies
dotnet restore

# Run the API
dotnet run
```

**API will be available at:**
- HTTP: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`

### 3️⃣ Mobile App Setup

```bash
# Navigate to mobile app directory
cd bbms_mobile

# Install dependencies
flutter pub get

# Run on connected device/emulator
flutter run
```

**Configure API Base URL:**
- Update `lib/config/api_config.dart` with your API endpoint:
  ```dart
  static const String baseUrl = 'http://<your-ip>:5000/api';
  ```

### 4️⃣ Desktop App Setup

1. **Open Solution**
   - Open `BBMS-DesktopApp/BBMS/BBMS.sln` in Visual Studio

2. **Set Startup Project**
   - Right-click `BBMS` project → Set as Startup Project

3. **Run Application**
   - Press `F5` or click Run

---

## 🔗 Integration Flow

### End-to-End Workflow

```mermaid
sequenceDiagram
    participant D as Donor (Mobile)
    participant API as Web API
    participant DB as Database
    participant A as Admin (Desktop)
    
    D->>API: Register/Login
    API->>DB: Authenticate
    DB-->>API: User Data
    API-->>D: Token + Profile
    
    D->>API: Book Appointment
    API->>DB: Save Appointment
    DB-->>API: Confirmation
    API-->>D: Notification
    
    A->>DB: View Appointments
    A->>DB: Process Donation
    DB->>API: Update Inventory
    API->>D: Notification
```

---

## 📚 Documentation

### API Documentation

- **Swagger UI**: Available at `http://localhost:5000/swagger` when API is running
- **API Testing Guide**: See `BBMS-DesktopApp/BBMS-WebAPI/API_TESTING_GUIDE.md`

### Mobile App Documentation

- **Setup Instructions**: See `bbms_mobile/SETUP_INSTRUCTIONS.md`
- **Screen Documentation**: See `bbms_mobile/docs/screens/`

### Desktop App Documentation

> 📖 **Full Desktop App Documentation**: Visit the dedicated repository: **[BBMS-Project](https://github.com/NourEldeenMahmoud/BBMS-Project)**

---

## 📊 Presentations

### Project Presentations

> 📊 **Presentations**: Project presentations and demo materials are available in the `Presentation/` folder.  
> For detailed desktop application documentation, visit: **[BBMS-Project Repository](https://github.com/NourEldeenMahmoud/BBMS-Project)**

---

## 🧪 Testing

### API Testing

Use Swagger UI or Postman to test endpoints:

```bash
# Example: Login
curl -X POST http://localhost:5000/api/Auth/login \
  -H "Content-Type: application/json" \
  -d '{"phoneNumber": "01012345678", "password": "password123"}'
```

### Mobile App Testing

```bash
# Run tests
cd bbms_mobile
flutter test

# Run on specific device
flutter run -d <device-id>
```

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. **Fork the repository**
2. **Create a feature branch** (`git checkout -b feature/AmazingFeature`)
3. **Commit your changes** (`git commit -m 'Add some AmazingFeature'`)
4. **Push to the branch** (`git push origin feature/AmazingFeature`)
5. **Open a Pull Request**

---

## 📝 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

---

## 👤 Author & Contact

<div align="center">

**Nour Eldeen Mahmoud**

[![GitHub](https://img.shields.io/badge/GitHub-NourEldeenMahmoud-181717?logo=github)](https://github.com/NourEldeenMahmoud)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Profile-0077B5?logo=linkedin)](https://linkedin.com/in/yourprofile)
[![Email](https://img.shields.io/badge/Email-Contact-D14836?logo=gmail)](mailto:your.email@example.com)

</div>

---

## 🙏 Acknowledgments

- **Blood Bank Administrators** for their valuable feedback
- **Open Source Community** for amazing tools and libraries
- **Flutter Team** for the incredible mobile framework
- **.NET Team** for robust backend technologies

---

## ⭐ Show Your Support

If you find this project helpful, please consider:

- ⭐ **Starring** this repository
- 🍴 **Forking** the project
- 🐛 **Reporting** bugs
- 💡 **Suggesting** new features

---

<div align="center">

### Made with ❤️ for saving lives

**Every donation counts. Every life matters.**

[⬆ Back to Top](#-blood-bank-management-system)

</div>
