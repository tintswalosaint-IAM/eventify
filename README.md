# Eventify — MVP Prototype

A mobile-first, template-driven web platform for creating and sharing digital event programs.

## What This Prototype Covers

| Flow | Status |
|---|---|
| Landing page with CTA | ✅ |
| Register / Login | ✅ |
| User dashboard (list, edit, duplicate, delete) | ✅ |
| Create event (name, type, date, time, location) | ✅ |
| Template selection per event type | ✅ |
| Section editor (edit, reorder, enable/disable) | ✅ |
| Live mobile preview | ✅ |
| Publish with unique URL | ✅ |
| Optional password protection | ✅ |
| Public program view (mobile-first) | ✅ |
| Share button (Web Share API / clipboard fallback) | ✅ |
| QR code placeholder | ✅ (placeholder UI) |

## Tech Stack

| Layer | Technology |
|---|---|
| Backend API | C# .NET 8 Web API |
| Database | SQLite (via EF Core) |
| Frontend | Vanilla HTML / CSS / JS |
| Auth | Simple bcrypt + base64 token (localStorage) |
| Hosting | Self-hosted (runs locally) |

## Project Structure

```
src/
└── Eventify.API/
    ├── Controllers/
    │   ├── AuthController.cs       # Register, login
    │   ├── ProgramsController.cs   # Full program CRUD + sections
    │   ├── TemplatesController.cs  # Template definitions
    │   └── ViewerController.cs     # Public program view
    ├── Data/
    │   └── AppDbContext.cs         # EF Core DbContext (SQLite)
    ├── DTOs/
    │   ├── AuthDtos.cs
    │   └── ProgramDtos.cs
    ├── Models/
    │   ├── User.cs
    │   ├── Program.cs
    │   └── ProgramSection.cs
    ├── Services/
    │   └── TemplateService.cs      # All template definitions live here
    └── wwwroot/                    # Frontend (served as static files)
        ├── index.html              # Landing page
        ├── register.html           # Sign up
        ├── login.html              # Sign in
        ├── dashboard.html          # User's programs
        ├── create.html             # Create event flow (3 steps)
        ├── editor.html             # Section editor + live preview
        ├── program.html            # Public program viewer
        ├── style.css               # Global design system
        └── app.js                  # Shared API client + utilities
```

## How to Run Locally

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)

### Steps

```bash
# 1. Navigate to the API project
cd src/Eventify.API

# 2. Run the app (creates the SQLite database automatically on first run)
dotnet run

# 3. Open your browser
# http://localhost:5000
```

The SQLite database file (`eventify.db`) is created automatically in the project folder on first run. No setup needed.

## User Flow to Test

1. **Landing page** → `http://localhost:5000`
2. Click **"Create an Event Program"** → Register
3. From the dashboard, click **"+ New Program"**
4. Select event type → fill in details → choose template
5. Edit sections in the editor (text auto-saves)
6. Toggle sections on/off, reorder with ▲▼ buttons
7. Click **"🚀 Publish"** → optionally set a password
8. Copy the share link → open in a new tab (or incognito) to see the public view
9. Try the share button on mobile

## What Was Intentionally Simplified / Mocked

| Feature | Status | Notes |
|---|---|---|
| Authentication | Simplified | Base64 userId token in localStorage. Replace with JWT in production. |
| Image uploads | Mocked | Users paste image URLs. Full file upload (S3/local) is next step. |
| QR code | Placeholder UI | Shows a placeholder. Add `qrcode` npm or server-side generation next. |
| Payments | Not built | Out of scope for MVP. Add Stripe when ready. |
| Admin panel | Not built | Out of scope for MVP. |
| Email verification | Not built | No email sending. Add SMTP/SendGrid later. |
| Rate limiting | Not built | Add for production. |
| HTTPS | Not configured | Use a reverse proxy (nginx/Caddy) or Azure App Service for production. |

## Templates Available

| Event Type | Templates |
|---|---|
| Funeral | Classic Funeral, Simple Memorial |
| Wedding | Classic Wedding, Garden Wedding |
| Church Service | Sunday Service, Special Service |
| Birthday / Celebration | Birthday Party, Anniversary |

## Adding New Templates

Edit `src/Eventify.API/Services/TemplateService.cs` — add a new `TemplateDefinition` to the relevant event type list. No database changes needed; templates are code-defined.
