# Hospital Management System

A production-ready C# Console Application for managing patients and doctors in a hospital setting.

---

## 📋 Project Overview

Hospital Management System is a mid-level console application built with **C# and .NET 8** that demonstrates core software engineering principles including Clean Architecture, CRUD operations, input validation, and containerization with Docker.

**Purpose**: Manage patient and doctor records with full Create, Read, Update, Delete (CRUD) functionality.

---

## ✨ Features

| Feature | Description |
|---------|-------------|
| **Patient CRUD** | Add, View, Search, Update, Delete patients |
| **Doctor CRUD** | Add, View, Search, Update, Delete doctors |
| **LINQ Queries** | Efficient data retrieval using Language Integrated Query |
| **Input Validation** | Prevents invalid data (negative age, empty names) |
| **Auto-ID Generation** | Automatic incremental ID for new records |
| **Dockerized** | Multi-stage build for lightweight containers |
| **Error Handling** | Graceful handling of invalid operations |

---

## 🛠 Tech Stack

- **.NET 8** - Runtime framework
- **C# 12** - Programming language
- **Docker** - Containerization
- **Docker Compose** - Container orchestration
- **Visual Studio 2022** - IDE
- **Multi-stage Build** - Optimized Docker image

---

## 📁 Project Structure

```
HospitalSystem/
├── 📂 Models/
│   ├── Patient.cs          # Patient entity class
│   └── Doctor.cs           # Doctor entity class
├── 📂 Data/
│   ├── PatientRepository.cs    # Patient data access layer
│   └── DoctorRepository.cs     # Doctor data access layer
├── Program.cs              # Main application & UI menu
├── Dockerfile              # Multi-stage Docker build
├── docker-compose.yml      # Docker Compose configuration
├── HospitalSystem.csproj  # Project file
└── README.md              # Documentation
```

---

## 🚀 Setup Guide

### Prerequisites
- .NET 8 SDK installed
- Docker Desktop installed

### Option 1: Run Locally

```bash
# Navigate to project directory
cd HospitalSystem

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

### Option 2: Run with Docker

```bash
# Build the Docker image
docker build -t hospital-system .

# Run in interactive mode
docker run -it hospital-system

# Or use Docker Compose
docker-compose up --build
```

---

## 🧪 Manual Testing Checklist

| # | Test Scenario | Expected Result |
|---|---------------|-----------------|
| 1 | Enter a string instead of a number for Age | App handles gracefully, no crash |
| 2 | Add patient with negative age (-5) | Validation fails, error message shown |
| 3 | Add patient with empty name | Validation fails, error message shown |
| 4 | Search for a non-existent ID (999) | "Patient not found" message |
| 5 | Delete a patient that doesn't exist | Delete fails gracefully, false returned |
| 6 | Update a patient with invalid ID | Update fails gracefully, false returned |
| 7 | Add multiple patients - check ID auto-increment | IDs: 1, 2, 3... sequentially |
| 8 | Delete patient with confirmation (Y/N) | Proper Y/N handling |

---

## 🔄 Refactoring Advice: Console to Web API

To transition this from a Console App to a **Senior-Level Web API**:

```
┌─────────────────────────────────────────────────────────────────┐
│                    CURRENT ARCHITECTURE                        │
│  Console App → In-Memory List → Direct User Interaction       │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                  TARGET ARCHITECTURE                           │
│                                                                 │
│  ┌──────────┐     ┌───────────┐     ┌──────────────────┐     │
│  │  Web UI  │────▶│  Web API  │────▶│   SQL Server     │     │
│  │  (React) │     │ (ASP.NET) │     │   (Database)    │     │
│  └──────────┘     └───────────┘     └──────────────────┘     │
│                                                                 │
│  1. Create ASP.NET Web API project                            │
│  2. Add Entity Framework Core for SQL Server                  │
│  3. Create Controllers (PatientsController, DoctorsController)│
│  4. Add JWT Authentication for security                        │
│  5. Implement Repository Pattern with DbContext               │
└─────────────────────────────────────────────────────────────────┘
```

### Steps to Upgrade:

1. **Create Web API**: `dotnet new webapi -n HospitalSystem.API`
2. **Add EF Core**: `dotnet add package Microsoft.EntityFrameworkCore.SqlServer`
3. **Models → Entities**: Move models to `Models/` folder
4. **Repositories → Services**: Create service layer with interfaces
5. **Add Controllers**: RESTful endpoints for CRUD operations
6. **Add Authentication**: JWT Bearer tokens
7. **Add DTOs**: Data Transfer Objects for API responses

---

## 📊 What You Achieved

| SDLC Phase | Implementation |
|------------|----------------|
| **Requirement Analysis** | Understood CRUD operations for Hospital System |
| **Logic Development** | Created classes using C# and .NET 8 |
| **Error Handling** | Added TryParse and validation checks |
| **DevOps** | Containerized with Docker & Docker-Compose |
| **Documentation** | Created professional README |

---

## 📝 License

This project is for educational purposes.

---

**Built with ❤️ using .NET 8 and Docker**