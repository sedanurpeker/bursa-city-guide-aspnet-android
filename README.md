# 🏙️ Bursa City Guide Application

[![ASP.NET MVC](https://img.shields.io/badge/ASP.NET_MVC-5-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/Microsoft_SQL_Server-CC2927?logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/en-us/sql-server)
[![Android](https://img.shields.io/badge/Android-Studio-3DDC84?logo=android&logoColor=white)](https://developer.android.com/studio)

A multi-layer software project consisting of a city guide website built with **ASP.NET MVC 5** and a companion **Android mobile app**.
The platform presents tourist attractions, districts, and population data for the city of Bursa through a user-friendly interface.

🔗 **Live Demo:** [bursa0106.somee.com](http://www.bursa0106.somee.com)

## 📑 Table of Contents

- [Features](#-features)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [Screenshots](#-screenshots)
- [Getting Started](#-getting-started)
- [Author](#-author)

## ✨ Features

### Web Application (ASP.NET MVC 5)
- Built with ASP.NET MVC 5
- Microsoft SQL Server database
- User registration and login system
- Role-based authorization (Admin / Member)
- Admin panel for managing:
  - Homepage slider
  - City introduction text
  - Population data
  - Districts
  - Tourist attractions
- Responsive, mobile-friendly design
- Dynamic content rendering in views

### Android Mobile Application
- Built with Android Studio
- Displays the website inside the app using a `WebView` component
- Connects directly to [bursa0106.somee.com](http://www.bursa0106.somee.com) on launch
- Clean, user-friendly interface
- Stays in sync with the web platform

## 🛠 Tech Stack

| Category | Technologies |
|---|---|
| **Backend** | ASP.NET MVC 5, C#, Entity Framework |
| **Database** | Microsoft SQL Server |
| **Frontend** | HTML, CSS, Bootstrap |
| **Mobile** | Android Studio, Java, WebView |

## 📂 Project Structure

| File / Folder | Description |
|---|---|
| `bin/` | Compiled build files |
| `Content/` | CSS styles and images |
| `Scripts/` | JavaScript files |
| `Views/` | ASP.NET Razor view pages |
| `WebApp/` | Android mobile app source code |
| `Global.asax` | ASP.NET application lifecycle file |
| `Web.config` | Application configuration settings |
| `favicon.ico` | Site icon |
| `project-report.pdf` | Detailed project report (PDF) |

## 📸 Screenshots

Screenshots of the website, the Android app interface, and the admin panel are available in `project-report.pdf`.

## 🚀 Getting Started

This repository is shared for source-code reference. A live demo is available at [bursa0106.somee.com](http://www.bursa0106.somee.com).

**Web application:**
1. Open the project in Visual Studio.
2. Update the SQL Server connection string to point to your own database.

**Android application:**
1. Open the `WebApp/` folder in Android Studio.
2. Update the URL inside `MainActivity.java` to integrate it into your own project.

## 👤 Author

**Sedanur Peker**
📧 sedanurpeker05@gmail.com
