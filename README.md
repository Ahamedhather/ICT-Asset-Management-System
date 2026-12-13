# ICT Asset Management System

## 📌 Project Overview

The **ICT Asset Management System** is a desktop-based application developed using C#, Windows Forms, and MySQL. The main purpose of this system is to help IT companies efficiently manage, monitor, and maintain their ICT resources through a centralized platform.

The system provides facilities to manage hardware assets, software licenses, cloud services, maintenance records, user assignments, compliance information, and asset lifecycle activities.

It also provides role-based access control, asset analytics, and reporting facilities to improve asset management, security, and organizational productivity.

## 🎯 Project Objectives

- Develop a centralized ICT asset management solution.
- Manage hardware, software, and cloud service information.
- Track asset allocation and user assignments.
- Monitor maintenance and support activities.
- Manage software license and compliance information.
- Provide secure login and role-based access.
- Maintain accurate asset records and history.
- Generate asset analytics and management reports.

## ✨ Main Features

### 1. Login and Role Management
- Secure user authentication.
- Admin, Technician, and User roles.
- Role-based access control.
- Password-protected login.
- Logout and application exit functionality.

### 2. Asset Management
- Add new hardware assets.
- Update existing asset information.
- Delete asset records.
- View all hardware assets.
- Search and manage asset details.
- Track asset status and ownership.

### 3. Category Management
- Add new asset categories.
- Update category details.
- Delete categories.
- View available categories.

### 4. Cloud Service Management
- Register cloud services.
- Update cloud service information.
- Delete cloud service records.
- Monitor cloud service details.

### 5. Maintenance and Support Records
- Record maintenance activities.
- Update maintenance information.
- Delete maintenance records.
- Track maintenance history.
- Monitor asset maintenance status.

### 6. User Assignment and Access Control
- Manage system users.
- Assign assets to users.
- Update user assignments.
- Remove asset assignments.
- Manage user roles and access levels.
- Maintain user assignment records.

### 7. Compliance Management
- Manage software license information.
- Track license expiry dates.
- Monitor compliance records.
- Update and delete compliance information.
- Identify upcoming license expirations.

### 8. Asset Lifecycle Management
- Monitor asset lifecycle information.
- Track asset allocation and status.
- Maintain asset history.
- Manage asset updates and lifecycle records.

### 9. Asset Analytics and Reporting
- View asset management information.
- Analyze asset status and utilization.
- Generate asset reports.
- Monitor maintenance information.
- Support management decision-making.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application development |
| Windows Forms | User interface |
| Guna UI2 | Modern UI components |
| MySQL | Database management |
| XAMPP | Local MySQL server |
| Visual Studio 2022 | Development environment |

## 💻 Prerequisites

Before running the project, install:

1. Visual Studio 2022
2. .NET Framework compatible with the project
3. XAMPP Server
4. MySQL Server
5. MySQL Connector/NET
6. Guna UI2 library

## ⚙️ Installation and Setup

### Step 1: Clone the Repository

```bash
git clone https://github.com/YOUR-USERNAME/ICT-Asset-Management-System.git
```

### Step 2: Open the Project

1. Open Visual Studio 2022.
2. Select Open a Project or Solution.
3. Open the downloaded `.sln` file.
4. Restore the required NuGet packages.

### Step 3: Configure MySQL Database

1. Open XAMPP Control Panel.
2. Start Apache and MySQL.
3. Open phpMyAdmin.
4. Create a database named:

```sql
CREATE DATABASE ICTAssetDB;
```

5. Import or execute the project's SQL database script.

### Step 4: Configure MySQL Connection

Update the connection string in your C# application according to your MySQL configuration.

```csharp
string connectionString =
    "server=localhost;database=ICTAssetDB;uid=root;pwd=;";
```

### Step 5: Run the Application

1. Build the project.
2. Fix any missing package or database configuration issues.
3. Press F5 to run the application.
4. Login using a valid account registered in the Users table.

## 📂 Main Application Modules

```text
ICT-Asset-Management-System/
│
├── LoginForm.cs
├── Dashboard.cs
│
├── HardwareAsset.cs
├── CategoryManagement.cs
├── CloudService.cs
│
├── MaintenanceSupport.cs
├── UserAssignment.cs
├── ComplianceManagement.cs
│
├── AssetLifecycleManagement.cs
├── AssetAnalyticsReporting.cs
│
├── Database/
│   └── ICTAssetDB.sql
│
├── Properties/
│
└── README.md
```

*Note: Adjust the filenames and folders to match your actual Visual Studio project structure.*

## 🔄 System Workflow

1. Launch the application.
2. Enter username and password.
3. Validate login credentials.
4. Open the dashboard after successful authentication.
5. Select the required management module.
6. Perform Add, Update, Delete, and View operations.
7. Store and retrieve information from MySQL.
8. Generate reports and monitor asset information.
9. Logout or exit the application.

## ▶️ Project Demonstration

Watch the complete project demonstration on YouTube:

[![ICT Asset Management System](https://img.youtube.com/vi/QhIsgPoU4nI/0.jpg)](https://youtu.be/QhIsgPoU4nI?si=aIxvgODqo8YRH71J)

**YouTube Video:** [ICT Asset Management System – Project Demonstration](https://youtu.be/QhIsgPoU4nI?si=aIxvgODqo8YRH71J)

## 📸 Screenshots

Add your project screenshots here.

- Login Form
- Dashboard
- Hardware Asset Management
- Category Management
- Cloud Service Management
- Maintenance and Support Records
- User Assignment and Access Control
- Compliance Management
- Asset Lifecycle Management
- Asset Analytics and Reporting

## 🔐 Security Features

- User authentication.
- Role-based access control.
- Password-protected accounts.
- Database validation.
- Controlled access to management modules.

## 🚀 Future Enhancements

- Email notifications for expiring licenses.
- Automatic warranty expiry reminders.
- Barcode and QR code asset identification.
- Advanced graphical dashboards.
- PDF and Excel report exports.
- Cloud-based database integration.
- Automated maintenance notifications.

## 👨‍💻 Developer

**Name:** Your Name

**Course:** Bachelor of Information Technology (External Degree)

**University:** University of Moratuwa

**Project:** ICT Asset Management System

## 📄 License

This project is developed for educational purposes. You may modify and extend it according to your requirements.

---

⭐ If you find this project useful, consider giving the repository a star on GitHub.
