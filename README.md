# MakerChecker – CSV Upload & Approval Workflow

## 📌 Project Overview

MakerChecker is an ASP.NET Core MVC application that implements a Maker-Checker workflow for CSV file management and approval.

The application allows Makers to upload CSV files containing employee information, while Checkers can review the uploaded data, download CSV files, and either approve or reject submissions with remarks.

The system maintains file metadata, uploaded records, and approval status to ensure a structured review and approval process.

## 🚀 Features

### 1. Maker Module
- Upload CSV files containing employee information.
- Supported CSV columns:
  - Name
  - Age
  - PhoneNumber
- Store uploaded file details in the database.
- Maintain uploaded file status as Pending.

### 2. Checker Module
- View uploaded files and their current status.
- Download uploaded CSV files.
- Review submitted employee records.
- Approve uploaded files.
- Reject uploaded files with mandatory remarks.

### 3. File Management
- Maintain uploaded file metadata.
- Store CSV records separately from file metadata.
- Track upload date and username.
- Maintain approval status (Pending, Approved, Rejected).

## 🛠️ Technology Stack

- **Backend:** C#, ASP.NET Core MVC
- **Frontend:** HTML, CSS, Bootstrap, JavaScript
- **Database:** Microsoft SQL Server
- **Data Access:** Entity Framework Core
- **File Format:** CSV

## 🗄️ Database Design

The application uses two primary tables:

### 1. FileMetadata

Stores information about uploaded files and their approval status.

| Column | Description |
|---|---|
| FileName | Uploaded CSV file name |
| UserName | Name of the Maker |
| UploadedDate | File upload date |
| Status | Pending / Approved / Rejected |
| Remark | Rejection remark (empty unless rejected) |

### 2. FileData

Stores the actual records extracted from uploaded CSV files.

| Column | Description |
|---|---|
| Name | Employee name |
| Age | Employee age |
| PhoneNumber | Employee phone number |

## 🔄 Application Workflow

1. Maker uploads a CSV file containing employee information.
2. Application validates and processes the CSV file.
3. File metadata is stored in the `FileMetadata` table.
4. Employee records are stored in the `FileData` table.
5. The uploaded file receives a Pending status.
6. Checker reviews the uploaded file.
7. Checker downloads the CSV file if required.
8. Checker either:
   - **Approves:** Updates the status to Approved.
   - **Rejects:** Updates the status to Rejected and adds a remark.

## ⚙️ Setup & Installation

### Prerequisites

- Visual Studio
- .NET SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### Steps to Run

1. Clone the repository:

   ```bash
   git clone https://github.com/SunderMishra734/MakerChecker.git
   ```

2. Open the solution in Visual Studio.

3. Configure your SQL Server connection string in `appsettings.json`.

4. Apply Entity Framework Core migrations (if migrations are configured):

   ```bash
   Update-Database
   ```

5. Build and run the application.

## 📂 Project Structure

```text
MakerChecker/
│
├── Controllers/
├── Models/
├── Views/
├── wwwroot/
├── Data/
├── appsettings.json
├── Program.cs
└── README.md
```

*Note: The project structure may vary depending on the implementation.*

## 🎯 Project Objective

The primary objective of this project is to demonstrate the Maker-Checker design pattern using ASP.NET Core MVC, where one user submits data and another user reviews and approves or rejects it.

This workflow helps maintain accountability, separation of responsibilities, and controlled data processing.