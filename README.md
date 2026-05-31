# Smart Asset Management System

> Internship project · HAL Foundry & Forge Division, Bengaluru  
> Hindustan Aeronautics Limited - India's largest aerospace & defence organisation

A full-stack web application that digitises and centralises physical asset tracking across departments, replacing manual Excel-based records with a live, searchable platform.

---

## Screenshots

<!-- Drag and drop your screenshots here when editing this file on GitHub -->
<!-- Recommended: Dashboard · Asset list · Excel upload screen -->

---

## Features

- **Asset CRUD** - register, edit, view, and delete asset records with full department and status tracking
- **Excel bulk upload** - import hundreds of records via `.xlsx` with row-level validation and error feedback
- **Analytics dashboard** - real-time charts for asset distribution, status breakdown, and department summaries
- **PDF & Excel export** - download filtered asset reports in one click
- **User authentication** - login system with session-based access control and protected routes

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core MVC · C# |
| Database | SQL Server |
| Excel processing | ClosedXML |
| Charts | Chart.js |
| Frontend | Bootstrap 5 · HTML · CSS · JavaScript |
| IDE | Visual Studio 2022 |

---

## Getting Started

```bash
# 1. Clone the repository
git clone https://github.com/KC32004/Smart-Asset-Management-.git

# 2. Open Smart-Asset-Management.sln in Visual Studio 2022

# 3. Update the connection string in appsettings.json
#    "DefaultConnection": "Server=YOUR_SERVER;Database=AssetDB;Trusted_Connection=True;"

# 4. Apply migrations or run the SQL setup script

# 5. Run with IIS Express or Kestrel (F5)
```

---

## Background

Built during a 6-week internship at HAL Foundry & Forge Division, Bengaluru. The division previously tracked assets across departments using separate Excel files maintained manually. This system consolidates that into a single web platform with live reporting and bulk data entry.

---

## Author

**K Chandana** - B.E. AI & Data Science, SDMIT (VTU, 2025)

[Portfolio](https://k-chandana.vercel.app) · [LinkedIn](https://linkedin.com/in/k-chandana-ai) · [GitHub](https://github.com/KC32004)
