## Blood Bank Mobile, Desktop & Web API

**Blood Bank Mobile App** is a full workflow blood bank management solution consisting of:

- **Flutter mobile app** for donors (`bbms_mobile`).
- **.NET 6 Web API** for mobile integration (`BBMS-DesktopApp/BBMS-WebAPI`).
- **Desktop admin app** with shared business/data layers (`BBMS-DesktopApp/BBMS`, `BBMS-Business`, `BBMS-Data`).

The goal is to manage the full lifecycle: donor registration, booking donation appointments, processing donations on the desktop app, and tracking history and notifications via the mobile app.

---

### 🔹 Main Functionalities

- **Donor (Mobile)**
  - Register & login with phone number and password.
  - View & update profile (email, address, avatar).
  - Book, view, reschedule, and cancel donation appointments.
  - See donation history and stats (total donations, volume, last donation).
  - Receive notifications about appointments and general info.

- **Admin / Staff (Desktop)**
  - Manage donors, donations, and blood stock.
  - Handle lab results, blood types, and eligibility.
  - Use dashboards and management screens for daily operations.

- **Web API**
  - REST endpoints for Auth, Profile, Appointments, Donations, and Notifications.
  - Uses the existing `BBMS-Business` and `BBMS-Data` layers to talk to SQL Server.
  - Swagger for interactive testing.

---

### 🔗 Architecture & Integration

- **Mobile app** calls the **Web API** over HTTP/JSON.
- **Web API** uses `BBMS-Business` + `BBMS-Data` to talk to **SQL Server**.
- **Desktop app** uses the same business/data layers, so both mobile and desktop share the same source of truth.

In short:

> Mobile App ⇄ Web API ⇄ Business/Data Layers ⇄ SQL Server  
> Desktop App ⇄ Business/Data Layers ⇄ SQL Server

---

### 📁 Structure (High Level)

```text
bbms_mobile/                  # Flutter mobile app
  lib/
    models/
    providers/
    routes/
    screens/
    services/                 # HTTP client to Web API
    widgets/

BBMS-DesktopApp/
  BBMS/                       # Desktop UI (admin/staff)
  BBMS-Business/              # Business logic (shared)
  BBMS-Data/                  # Data access (shared)
  BBMS-WebAPI/                # ASP.NET Core 6 Web API
    Controllers/
    Services/
    Contracts/
    Infrastructure/
    appsettings.json
```

---

### ▶️ How to Run

**Web API**

```bash
cd BBMS-DesktopApp/BBMS-WebAPI
dotnet run
```

- Base URL: `http://localhost:5000/api`
- Swagger: `http://localhost:5000/swagger`

**Mobile App**

```bash
cd bbms_mobile
flutter pub get
flutter run
```

Make sure the mobile app base URL matches your Web API address (e.g. `http://<your-ip>:5000/api`).

**Desktop App**

- Open the desktop solution under `BBMS-DesktopApp` in Visual Studio.
- Set the `BBMS` project as startup project and run.

---

### 🧪 API Testing

- Use Swagger at `http://localhost:5000/swagger`.
- Or follow the detailed scenarios in `BBMS-DesktopApp/BBMS-WebAPI/API_TESTING_GUIDE.md`.

---

### 🧑‍💻 Author

- **Nour Eldeen Mahmoud**
- GitHub: [`NourEldeenMahmoud`](https://github.com/NourEldeenMahmoud)

