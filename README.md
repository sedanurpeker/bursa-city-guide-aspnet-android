# Bursa City Guide

A city guide for Bursa with an ASP.NET MVC 5 website, an admin panel and an Android app that opens the site in a WebView. The interface is in Turkish.

![Home page](docs/home.png)

## Features

- Photo slider, city introduction and tourist attractions with detail pages
- Searchable and sortable table of all 17 districts
- Population by year with the share of women and men
- Registration and sign-in with member and administrator roles
- Admin panel to create, edit and delete content and upload photos
- Responsive pages, also used by the Android app

## Screenshots

| Tourist attractions | Attraction details |
|---|---|
| ![Tourist attractions](docs/places.png) | ![Attraction details](docs/detail.png) |

| City introduction | Districts |
|---|---|
| ![City introduction](docs/intro.png) | ![Districts](docs/districts.png) |

| Population | Mobile layout |
|---|---|
| ![Population](docs/population.png) | ![Mobile layout](docs/mobile.png) |

| Admin panel | Photo upload |
|---|---|
| ![Admin panel](docs/admin.png) | ![Photo upload form](docs/upload.png) |

## Security

- Passwords are stored as salted PBKDF2 hashes
- New accounts always get the member role, whatever the form sends
- Uploaded files are checked by content, limited to 5 MB and saved under generated names
- Forms use anti-forgery tokens, and deletions accept only POST requests

## Tech stack

- **Web:** C#, ASP.NET MVC 5, .NET Framework 4.7.2, Entity Framework 6 (Code First migrations), SQL Server, Razor, Bootstrap 5
- **Android:** Java, WebView, Gradle

## Run the website

Requires Windows, Visual Studio with the ASP.NET workload, and SQL Server Express.

1. Clone the repository and open `Sehir-Tanitim.sln`.
2. Check the `BursaContext` connection string in `Sehir-Tanitim/Web.config`.
3. Press `F5`. The migrations create the `SehirTanitimDB` database and fill empty tables with starter content.
4. Register on the site, then make your account an administrator:

```sql
USE SehirTanitimDB;
UPDATE Users SET Rol = 'Yonetici' WHERE Email = 'you@example.com';
```

5. Sign in again. You are sent to the admin panel, where you can change the content.

## Run the Android app

1. Open the `WebApp` folder in Android Studio.
2. Set `site_url` in `app/src/main/res/values/strings.xml` to the address of the website.
3. Run the app on a device or emulator with Android 7.0 or later.

## Project structure

```text
├── Sehir-Tanitim/      ASP.NET MVC website
│   ├── Controllers/    Public pages, accounts and admin panel
│   ├── Filters/        Member and administrator checks
│   ├── Migrations/     Database migrations
│   ├── Models/         Entities, view models and database context
│   ├── Security/       Password hashing
│   ├── Services/       Photo uploads
│   └── Views/          Razor pages
└── WebApp/             Android app
```

## Limitations

- There are no automated tests.
- The Android app needs the website to be online.
- An empty table is filled with starter content again when the site restarts.

## Data and photo credits

Population figures are from the Turkish Statistical Institute (TÜİK) address-based registration system, 2023–2025. District areas are from the General Directorate of Mapping and exclude lakes.

The photos come from Wikimedia Commons and were cropped and resized:

| Photo | Author | License |
|---|---|---|
| [Ulu Cami](https://commons.wikimedia.org/wiki/File:Bursa_Ulu_Cami_2024.jpg) | Derbrauni | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| [Yeşil Türbe](https://commons.wikimedia.org/wiki/File:Yeşil_Türbe_-_01.jpg) | Carlos Delgado | [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/) |
| [Cumalıkızık](https://commons.wikimedia.org/wiki/File:Bursa_Cumalıkızık_in_the_spring_2014_0116.jpg) | Dosseman | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) |
| [Koza Han](https://commons.wikimedia.org/wiki/File:Bursa_Koza_Han_in_2014_7183.jpg) | Dosseman | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) |
| [Bursa view](https://commons.wikimedia.org/wiki/File:Bursa_View_october_2018_7533_Panorama.jpg) | Dosseman | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) |
| [Uludağ](https://commons.wikimedia.org/wiki/File:Uludağ_-_Olympos_Misios.jpg) | Kartal Arikan | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) |
| [Lake İznik](https://commons.wikimedia.org/wiki/File:Lake_Iznik_Evening.jpg) | Anatolian Citizen | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) |

Course project for Web and Mobile Programming.
