# Scholar's Journey

A study session tracker built with ASP.NET Core MVC. Users log timed study sessions against subjects, track progress toward hour-based milestones, and earn accolades when they complete them. An admin dashboard provides platform-wide statistics.

---

## Features

**Study Dashboard**
- Start, pause, and stop a live study timer per subject
- Zen Mode — fullscreen, distraction-free timer overlay
- Session log table (session number, time, breaks taken, date, description)
- Progress bar showing percentage toward the current milestone's target hours
- Automatic milestone completion detection: stops the timer and prompts for confirmation when the target is reached

**Subjects & Milestones**
- Create subjects and attach them to a predefined milestone (e.g. "100 hours")
- Each milestone has a target study time and a thematic image
- Completed subjects are archived and removed from the active sidebar

**Accolades**
- Earned automatically when a subject's milestone is completed
- Displayed as badge images on the user's profile, with the award date

**User Profile**
- View all accolades and subjects (with completion status)
- Change email or password in-place via modal popups

**Admin Dashboard**
- New users, subjects, and sessions broken down by last 24 / 48 / 72 hours
- Bar chart of milestone usage across all users (Chart.js)
- User management view

**Auth**
- JWT authentication stored in an HttpOnly cookie with a 10-minute sliding refresh
- BCrypt password hashing
- Role-based access control (admin vs. standard user)
- CSRF protection on all forms

---

## Tech Stack

| Layer | Technology |
|---|---|
| Web framework | ASP.NET Core MVC (.NET 9) |
| Language | C# |
| Database | SQL Server (EF Core, Code-First migrations) |
| Authentication | JWT Bearer + HttpOnly cookies |
| Logging | Serilog (console + rolling file) |
| Frontend | Razor Views, Vanilla CSS/JS, Bootstrap |
| Charts | Chart.js |
| Testing | MSTest |

---

## Architecture

The solution follows a clean three-layer separation:

```
ScholarsJourney.sln
├── ScholarsJourney.Presentation   # MVC controllers, Razor views, middleware
├── ScholarsJourney.Business       # Services, DTOs, interfaces
├── ScholarsJourney.Data           # EF Core DbContext, repositories, domain models
└── ScholarsJourney.MSTests        # Unit tests (UserService, SubjectService)
```

Each layer depends only on the layer below it via interfaces, keeping the business logic decoupled from both the web framework and the database.

---

## Domain Model

```
User
 └── Subject (many)
      ├── Session (many)  — individual timed study entries
      ├── Milestone       — target hours + imagery
      └── Accolade        — awarded on milestone completion (1:1)
```

---

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server instance (update the connection string in `ApplicationDbContext.cs`)

### Run

```bash
# Apply database migrations
dotnet ef database update --project ScholarsJourney.Data --startup-project ScholarsJourney.Presentation

# Start the app
dotnet run --project ScholarsJourney.Presentation
```

The app starts at `https://localhost:5001` and redirects to the login page by default.

### Run Tests

```bash
dotnet test ScholarsJourney.MSTests
```

---

## Configuration

JWT settings live in `appsettings.json`. For production, move the signing key to an environment variable or a secrets manager:

```json
"Jwt": {
  "Key": "<your-secret>",
  "Issuer": "ScholarsJourney",
  "Audience": "ScholarsJourney"
}
```

Data Protection keys are persisted to `%APPDATA%/ScholarsJourneyKeys` so tokens survive application restarts.

---

## Author

Stefano Schiavone — university individual project, Semester 2
