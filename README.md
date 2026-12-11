# Community-Waste-Collection-Management-System
C# Console Application for Cebu City Waste Collection Management

# Community Waste Collection Management System

A C# Console Application developed to manage barangay information, household accounts, waste collection records, collection schedules, and reports for Cebu City.

## Project Overview

The Community Waste Collection Management System aims to organize and manage waste collection information through a console-based application. It provides different user roles with access to functions based on their responsibilities.

## User Roles

- **Mayor/Admin** – Manages barangay information, waste collection records, schedules, household accounts, and reports.
- **Barangay Official** – Manages waste collection records and schedules for their assigned barangay.
- **Household** – Registers household information and views household records and collection schedules.

## Features

- User login and role-based dashboards
- Barangay management
- Search barangays
- Add, view, edit, and delete waste collection records
- Household account and profile management
- Collection schedule management
- Waste collection reports
- Estimated waste collection comparison table
- Estimated waste collection charts for 2024–2026
- Text file data storage

## Technologies Used

- C#
- .NET 10
- Spectre.Console
- Visual Studio Code
- Text File Storage (.txt)

## Installation and Setup

### Requirements

- .NET 10 SDK
- Visual Studio Code
- C# extension for Visual Studio Code

### Steps to Run

1. Clone or download this repository.
2. Open the project folder in Visual Studio Code.
3. Open the integrated terminal.
4. Install the required package:

   ```bash
   dotnet add package Spectre.Console
   ```

5. Restore the dependencies:

   ```bash
   dotnet restore
   ```

6. Build the project:

   ```bash
   dotnet build
   ```

7. Run the application:

   ```bash
   dotnet run
   ```

## Data Storage

The application uses text files stored inside a `Data` folder:

- `Users.txt`
- `Households.txt`
- `WasteRecords.txt`
- `Schedules.txt`
- `Barangays.txt`

The application creates the Data folder and initializes its information when it runs.

## Estimated Waste Collection Data

The system includes estimated waste collection figures for 20 selected Cebu City barangays covering 2024, 2025, and 2026.

**Note:** These figures are illustrative estimates and are not verified official barangay-level collection records.

## Project Purpose

This project was developed as an academic project to apply C# programming concepts, file handling, user authentication, data management, and console-based interface design.

## Author

Student Project

## License

This project is developed for academic purposes.
