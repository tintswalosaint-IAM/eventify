# Eventify

Eventify is a template-driven web platform for creating and sharing digital event programs for occasions like funerals, weddings, church services, and celebrations. Users select a template, fill in structured content sections, and share their program via a unique URL or QR code.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## How to Run

```bash
cd EventifyApi
dotnet run
# Open http://localhost:5000
```

The app will:
1. Create the SQLite database (`eventify.db`) on first run
2. Seed the four default templates (Funeral, Wedding, Church Service, Celebration)
3. Serve the frontend from `wwwroot/`

## User Flow Walkthrough

1. **Register** — Visit `/register.html`, create an account with name, email, and password
2. **Create Event** — From the dashboard, click "Create New Program", fill in event details (name, type, date, location)
3. **Select Template** — Choose a template matching your event type; each template shows its sections
4. **Edit Sections** — In the editor, fill in each section (text, cover photo, gallery, order of service); changes auto-save after 1 second
5. **Preview** — Click "Preview" to see exactly how the program will look to guests
6. **Publish** — Click "Publish" to generate a shareable URL and QR code
7. **Share** — Copy the link or download the QR code; guests visit `/p/{slug}` to view the program

## What's Mocked / Simplified (MVP)

- **Auth**: JWT with no refresh tokens — tokens expire after 7 days (prototype only)
- **Images**: Stored locally in `wwwroot/uploads/` — not S3 or cloud storage
- **QR Code**: Uses the free public API at `qrserver.com` — no npm package needed
- **Password protection**: Stores bcrypt hash; viewer check is a simple API call (no short-lived viewer session cookie)
- **No payments**: All templates are free in this MVP
- **No admin panel**: Template management is done via seed data only
- **No email verification**: Accounts are active immediately after registration
- **No refresh tokens**: Users must log in again after 7 days

## API Overview

All API endpoints are under `/api/`. Protected endpoints require `Authorization: Bearer <token>` header.

| Method | Path | Auth | Description |
|--------|------|------|-------------|
| POST | /api/auth/register | No | Register new account |
| POST | /api/auth/login | No | Login, get JWT |
| GET | /api/templates | No | List templates |
| GET | /api/programs | Yes | List user's programs |
| POST | /api/programs | Yes | Create program |
| GET | /api/programs/{id} | Yes | Get program with sections |
| PUT | /api/programs/{id} | Yes | Update program details |
| DELETE | /api/programs/{id} | Yes | Delete program |
| POST | /api/programs/{id}/duplicate | Yes | Duplicate program |
| POST | /api/programs/{id}/publish | Yes | Publish program |
| POST | /api/programs/{id}/unpublish | Yes | Unpublish program |
| GET | /api/programs/public/{slug} | No | Public program view |
| PUT | /api/sections/{id} | Yes | Update section content |
| POST | /api/sections/reorder | Yes | Reorder sections |
| POST | /api/media/upload | Yes | Upload image |

## Project Structure

```
EventifyApi/
├── Program.cs              # App entry point, DI, middleware
├── Data/
│   ├── AppDbContext.cs     # EF Core DbContext
│   └── SeedData.cs         # Seeds default templates
├── Models/                 # Entity classes
├── DTOs/                   # Request/response shapes
├── Endpoints/              # Minimal API endpoint groups
├── Services/               # Auth (JWT/bcrypt) and slug generation
└── wwwroot/                # Frontend static files
    ├── *.html              # Pages
    ├── css/styles.css      # Mobile-first design system
    ├── js/                 # Page-specific JavaScript
    └── uploads/            # Local image storage (gitignored)
```
