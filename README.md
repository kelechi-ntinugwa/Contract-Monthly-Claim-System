# Contract Monthly Claim System (CMCS) 🚀

[![.NET Core](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-0078D7?logo=dotnet)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

An enterprise-grade **Contract Monthly Claim System (CMCS)** built with **ASP.NET Core MVC** and **Clean Architecture**. Designed for educational institutions, CMCS streamlines the monthly claim submission, review, approval, and HR ledger tracking processes for contract lecturers, academic managers, and HR administrators.

The application features an **AI-Powered Copilot** utilizing **Retrieval-Augmented Generation (RAG)** and **Session Conversation Memory** to analyze live claims data, summarize pending workloads, and flag anomalies.

---

## ✨ Features

### 👨‍🏫 Lecturer Dashboard & Claims Submission
- **Interactive Claim Form**: Submit monthly claims with real-time total amount calculations.
- **Document Upload Validation**: Custom validation attributes enforcing allowed file extensions (`.pdf`, `.docx`, `.xlsx`) and file size limits (max 5 MB).
- **Claim History**: View real-time status updates (Pending, Approved, Rejected) with notes and detail popovers.

### 👔 Manager & Coordinator Approvals
- **Pending Approvals Ledger**: Review submitted claims with lecturer details, hours worked, hourly rates, and total amounts.
- **One-Click Decisioning**: Approve or reject claims with instant status updates.

### 🏢 HR Administration
- **Approved Claims Ledger**: Filter and inspect all verified lecturer payouts.
- **Summary Reports**: High-level visual reports and metrics for institutional finance oversight.

### 🧠 Advanced AI Assistant (Copilot with RAG)
- **Retrieval-Augmented Generation (RAG)**: Dynamically fetches real ground-truth claims data from `IClaimService` and injects context directly into system prompts.
- **Session Memory**: Retains multi-turn conversation history per user session using `IMemoryCache`.
- **Smart Analytics**: Summarizes workloads, detects unusually high hours/amounts, and provides actionable insights.

### 🎨 Premium Modern UI / UX
- **Glassmorphism Design System**: Custom CSS design (`site.css`) featuring modern glass cards, dynamic hero backgrounds, and smooth micro-animations.
- **Responsive Layout**: Powered by Bootstrap, Google Fonts, and Bootstrap Icons.

---

## 🏗️ Architecture & Project Structure

The solution adheres strictly to **Clean Architecture (N-Tier)** principles, ensuring separation of concerns, high maintainability, and testability.

```text
Contract-Monthly-Claim-System/
├── CMCS.Domain/                # Domain Layer: Core Entities, Enums & Domain Models
│   ├── Entities/               # Claim, ApplicationUser, Document, etc.
│   └── Enums/                  # ClaimStatus (Pending, Approved, Rejected)
│
├── CMCS.Application/           # Application Layer: Business Logic & Contracts
│   ├── Interfaces/             # IClaimService, IAIService, IDocumentService
│   ├── Services/               # ClaimService, AIService (RAG pipeline), DocumentService
│   ├── Validators/             # Custom Validation Attributes & Business Rules
│   └── ViewModels/             # CreateClaimViewModel, ClaimDetailsViewModel
│
├── CMCS.Infrastructure/        # Infrastructure Layer: Data Access & Identity
│   ├── Data/                   # AppDbContext, DbSeeder (Auto-seeding roles & users)
│   └── Repositories/           # EF Core Repository implementations
│
├── CMCS.WebUI/                 # Presentation Layer: ASP.NET Core MVC
│   ├── Controllers/            # ClaimsController, AdminController, HRController, AIController
│   ├── Views/                  # Razor Views (Home, Claims, Admin, HR, AI)
│   ├── Areas/Identity/         # ASP.NET Core Identity UI integration
│   └── wwwroot/                # Static assets (CSS variables, illustrations, JS)
│
└── CMCS.Tests/                 # Unit & Integration Testing Suite
    └── Services/               # Service & Validation tests using xUnit & Moq
```

---

## 🔑 Default Seeded Accounts

The application automatically seeds default roles (`Lecturer`, `Manager`, `HR`, `Coordinator`) and test users into the database upon initial startup.

| Role | Email Address | Password | Permissions |
| :--- | :--- | :--- | :--- |
| **Lecturer** | `lecturer@cmcs.com` | `Password123!` | Submit & view personal claims |
| **Manager** | `manager@cmcs.com` | `Password123!` | Review & approve/reject claims |
| **HR Staff** | `hr@cmcs.com` | `Password123!` | View approved ledger & summaries |

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Installation & Setup

1. **Clone the repository:**
   ```bash
   git clone https://github.com/kelechi-ntinugwa/Contract-Monthly-Claim-System.git
   cd Contract-Monthly-Claim-System
   ```

2. **Restore dependencies & Build:**
   ```bash
   dotnet restore
   dotnet build
   ```

3. **Run the Web Application:**
   ```bash
   dotnet run --project CMCS.WebUI
   ```

4. **Access the Application:**
   Open your browser and navigate to:
   `http://localhost:5080` (or the URL outputted in your console).

---

## 🤖 Configuring the AI Assistant (Optional)

The AI Assistant uses OpenAI's GPT models via `AIService`. 

To connect live OpenAI completion capabilities:
1. Open `CMCS.WebUI/appsettings.json`.
2. Add your OpenAI API key:
   ```json
   "OpenAI": {
     "ApiKey": "YOUR_ACTUAL_OPENAI_API_KEY"
   }
   ```
*(Note: If no API key is provided, the AI pipeline still executes the full RAG data extraction and formats the conversation prompt cleanly, returning a mock assistant notice).*

---

## 🧪 Running Unit Tests

To run the automated unit test suite:

```bash
dotnet test
```

---

## 🛠️ Built With

- **Framework**: ASP.NET Core 9.0 MVC
- **Database / ORM**: Entity Framework Core (In-Memory / SQL Server ready)
- **Security & Auth**: ASP.NET Core Identity (Role-Based Access Control)
- **Frontend**: HTML5, Vanilla CSS3 (Custom Glassmorphism), Bootstrap 5, Bootstrap Icons
- **AI Integration**: OpenAI Chat Completions API with RAG & `IMemoryCache`
- **Testing**: xUnit, Moq, FluentAssertions

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
