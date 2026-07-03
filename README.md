# 🩸 DonorSync — Blood Donor Finder

A web application that helps users find available blood donors by blood group and city. If no exact match is found, it automatically suggests compatible donors based on blood group compatibility rules.

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Language | C# |
| ORM | Entity Framework Core 9 |
| Database | SQLite |
| Frontend | Bootstrap 5, Razor Views |

---

## 🚀 How to Run

**1. Clone the repository**
```bash
git clone https://github.com/SamruddhiXCodes/DonorSync.git
```

**2. Open in Visual Studio**
```
Double-click BloodDonorFinder.csproj
```

**3. Setup database** in Package Manager Console
```
Add-Migration InitialCreate
Update-Database
```

**4. Press F5** — app launches with 10 preloaded donors ✅

---

## ✨ Features

- Search donors by Blood Group and City
- Smart compatibility fallback — shows compatible donors if exact match not found
- Register, Edit, Delete donors
- Availability and Last Donation Date tracking

---

## 🧬 Blood Compatibility Table

| Requested | Compatible Donors |
|---|---|
| A+ | A+, A-, O+, O- |
| A- | A-, O- |
| B+ | B+, B-, O+, O- |
| B- | B-, O- |
| AB+ | All groups |
| AB- | A-, B-, AB-, O- |
| O+ | O+, O- |
| O- | O- only |

> 💡 Try searching `AB-` in `Surat` to see the compatibility fallback in action.

---

## 🔐 Environment Setup

Copy `appsettings.example.json` and rename it to `appsettings.Development.json` then add your keys. This file is in `.gitignore` and will never be pushed to GitHub.
