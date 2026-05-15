# 🛒 Grocery Management System

A multi-role desktop application built with **C# Windows Forms** and **SQL Server LocalDB** that lets customers browse groceries, salesmen manage their product listings, and administrators oversee the entire platform.

---

## ✨ Features

| Role | Capabilities |
|---|---|
| **Customer** | Browse all products, view prices & images, manage profile |
| **Salesman** | Add / Update / Delete own products, manage shop profile |
| **Admin** | View all users & products, delete accounts, see platform stats |

---

## 🛠 Tech Stack

- **Language:** C# (.NET Framework 4.7.2)
- **UI Framework:** Windows Forms
- **Database:** Microsoft SQL Server LocalDB
- **Password Security:** SHA-256 hashing (no plain-text passwords)
- **Data Access:** Parameterized SQL queries (SQL-injection safe)

---

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2019 or later
- .NET Framework 4.7.2
- SQL Server LocalDB (included with Visual Studio)

### Setup

1. **Clone the repository**
   ```
   git clone https://github.com/YOUR_USERNAME/Grocery-Management-System.git
   ```

2. **Update the database path** in `App.config`:
   ```xml
   <add name="GroceryDB"
        connectionString="Data Source=(LocalDB)\MSSQLLocalDB;
          AttachDbFilename=|DataDirectory|\Grocery_Management_Database.mdf;
          Integrated Security=True" />
   ```
   The `|DataDirectory|` token automatically resolves to the application's
   folder, so place your `.mdf` file in the project root or adjust the filename.

3. **Create the database tables** using the schema below, then open the `.sln`
   in Visual Studio and press **F5**.

### Database Schema

```sql
CREATE TABLE UserInfoTable (
    ID       INT IDENTITY(1,1) PRIMARY KEY,
    Name     NVARCHAR(100)  NOT NULL,
    Email    NVARCHAR(200)  NOT NULL UNIQUE,
    Password NVARCHAR(64)   NOT NULL,   -- SHA-256 hex hash
    Type     NVARCHAR(20)   NOT NULL,   -- 'Customer' | 'Salesman' | 'Admin'
    Address  NVARCHAR(300),
    Shopname NVARCHAR(200),
    Image    VARBINARY(MAX)
);

CREATE TABLE ProductInfoTable (
    P_ID          INT IDENTITY(1,1) PRIMARY KEY,
    P_Name        NVARCHAR(200)  NOT NULL,
    P_Description NVARCHAR(500),
    P_Price       DECIMAL(10,2)  NOT NULL,
    P_Type        NVARCHAR(100),
    P_Stock       INT            NOT NULL DEFAULT 0,
    P_Image       VARBINARY(MAX),
    ID            INT REFERENCES UserInfoTable(ID) ON DELETE CASCADE
);
```

---

## 🔒 Security

- **Passwords** are hashed with SHA-256 before storage and verified with a
  constant-time comparison to prevent timing attacks.
- **All queries** use `SqlParameter` — no string concatenation, immune to SQL injection.
- **Image uploads** are filtered to `.jpg / .jpeg / .png / .bmp` only.
- **Admin registration** requires a secret security key (configurable in source).

---

## 📁 Project Structure

```
Grocery_Management_System/
├── App.config                   # Connection string (portable |DataDirectory|)
├── Program.cs                   # Entry point + global exception handler
├── Access.cs                    # Data-access layer (single connection-string source)
│
├── Models/
│   ├── Product.cs               # Product domain model
│   └── UserInfo.cs              # User domain model
│
├── Helpers/
│   ├── PasswordHelper.cs        # SHA-256 hashing + constant-time verification
│   └── InputValidator.cs        # Email, price, stock, password validation
│
├── SignIn.cs / SignUp.cs        # Authentication forms
├── CustomerDashBoard.cs         # Customer product browsing + profile
├── SalesmanDashboard.cs         # Salesman CRUD product management + profile
└── AdminDashboard.cs            # Admin user & product oversight
```

---

## 🐛 Bugs Fixed During Refactor

| # | Location | Original Bug | Fix Applied |
|---|---|---|---|
| 1 | `SalesmanDashboard` | `"PDescription"` (missing `@`) caused `SqlException` on every Add/Update | Changed to `"@PDescription"` |
| 2 | `SignIn` | Empty-field check ran *after* `Convert.ToInt32` — threw on blank input | Moved empty guard to top |
| 3 | `SignIn` | Admin login was an empty comment `//` — admin users could never log in | Implemented `AdminDashboard(id)` navigation |
| 4 | `SignUp` | Security key check `== 0000` — any `"0"` unlocked admin | Replaced with a real string key |
| 5 | `SignIn` | Same DB query executed twice (double network round-trip) | Single query, cached result |
| 6 | All files | Hardcoded absolute path `E:\Personal\Projects\...` duplicated in 4 files | Moved to single `App.config` entry with `\|DataDirectory\|` |
| 7 | All files | `SqlConnection` / `SqlCommand` never closed → connection-pool exhaustion | Wrapped every DB call in `using` blocks |
| 8 | All files | Plain-text passwords stored and compared as integers | SHA-256 hashing via `PasswordHelper` |
| 9 | `SignUp` / dashboards | `OpenFileDialog` had no filter — any file type accepted | Added image-only filter |
| 10 | `CustomerDashBoard` | `Product` model class embedded inside a Form class | Moved to standalone `Models/Product.cs` |

---

## 🙏 Acknowledgements

Developed as a group academic project. Core UI design and initial feature
implementation by team members; architecture refactoring, security hardening,
and bug fixes applied in this version.

---

## 📄 License

This project is intended for educational purposes.
