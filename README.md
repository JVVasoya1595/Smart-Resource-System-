# Smart Resource

Smart Resource is an ASP.NET Core MVC academic resource platform for sharing study links, moderating submissions, reviewing content quality, and surfacing trusted learning material through ratings, bookmarks, views, and expert review.

The application includes:

- MVC pages for students, experts, and admins
- Cookie-based authentication with separate admin and member sessions
- MariaDB/MySQL persistence through Entity Framework Core
- Automatic migrations on startup
- Real-time in-app notifications through SignalR
- A JSON API for core account, resource, bookmark, comment, rating, and admin operations

## What the project does

### Visitor experience

- Visitors can open the home page.
- The home page shows trending approved resources as a preview.
- Most non-public pages are blocked until login.

### Student/member features

- Register and log in
- Browse approved resources
- Search resources by keyword
- Filter resources by subject
- Open resource details
- Upload a resource link for admin approval
- Edit own pending or rejected submissions and resubmit them
- Bookmark approved resources
- Rate approved resources from 1 to 5
- Comment on approved resources
- Report approved resources
- View personal profile, uploads, ratings summary, and bookmarks
- Receive notifications when moderation actions happen

### Expert features

- Apply for expert access during registration
- Select one or more expertise subjects
- Add optional credential details for admin review
- Continue using the site while the expert application is pending
- After approval, access an expert dashboard
- Review approved resources in assigned subjects that still need expert review
- Submit expert-weighted ratings
- Trigger mandatory admin attention when reporting a resource in an assigned subject

### Admin features

- Separate admin login session and cookie
- Dashboard for pending submissions and unresolved reports
- Approve or reject individual resources
- Bulk approve or bulk reject pending resources
- Provide optional rejection reasons
- Preview resource detail pages with moderation controls
- Delete resources, comments, and ratings
- Review user list and activate/deactivate users
- Review and decide expert applications
- Review open reports
- Approve or reject standard reports
- Enforce immediate removal for expert reports
- Notify uploaders, reporters, and bookmarkers after moderation events

### Platform/system features

- Automatic database migration on startup
- Legacy MySQL datetime schema repair on startup
- Seeded demo data when `SeedDemoData=true`
- Real-time notification toast popups through SignalR
- Unread notification polling badge
- Popularity ranking for trending and library ordering
- Separate admin and member cookies so one admin tab and one member tab can stay open in the same browser profile

## Main workflows

### 1. Student registration and login

1. User opens `/Account/Register`.
2. User registers as either `Student` or expert applicant.
3. Password is hashed with PBKDF2-SHA256 before storage.
4. The user is signed in immediately after successful registration.
5. Admin users are redirected to the admin dashboard after login. Other users are redirected to the home page.

### 2. Expert application flow

1. User selects the `Expert` role during registration.
2. User must choose at least one subject.
3. Optional credential text can be provided.
4. The account is created with role `ExpertPending`.
5. Admins receive notifications about the new application.
6. Admin can approve or reject the application from `/Admin/Experts`.
7. On approval, the user becomes `Expert` and matching approved resources are flagged for expert review if none exists yet.
8. On rejection, the user is kept as a normal student account.

### 3. Resource submission and moderation

1. Logged-in member opens `/Resource/Upload`.
2. User enters title, description, subject, and external URL.
3. User can choose an existing subject or create a new one.
4. Submission is stored with status `Pending`.
5. Admin reviews the item from `/Admin/Dashboard`.
6. Admin approves or rejects the resource.
7. Uploader receives a notification with the outcome.
8. Rejected resources can be edited and resubmitted.
9. Approved resources become read-only for the uploader.

### 4. Library discovery flow

1. Logged-in member opens `/Resource/Index`.
2. Member filters by subject or keyword.
3. The app ranks results by popularity score:

```text
Popularity Score = (AverageRating * 2) + Bookmarks + Views
```

4. Resource details show description, uploader, views, ratings, bookmarks, comments, and related resources.
5. Opening a resource increments its view count.

### 5. Expert review flow

1. Approved experts open `/Expert/Dashboard`.
2. The dashboard shows approved resources in assigned subjects still pending expert review.
3. When an expert rates one of those resources through the MVC flow, the rating is marked as an expert rating.
4. Expert ratings carry extra weight in the main MVC review calculations.
5. Once an expert has reviewed a resource, the `PendingExpertReview` flag is cleared.

### 6. Reporting and enforcement flow

1. A member reports an approved resource from the resource detail page.
2. Duplicate reports from the same user are blocked.
3. A user cannot report their own resource.
4. Standard reports go to the admin report queue.
5. If an approved expert reports a resource in one of the expert's assigned subjects, the report is marked as an expert report.
6. Expert reports become mandatory removal actions in the admin UI.
7. Standard reports can be approved or rejected by admin.
8. Repeated approved reports escalate:
   - first approved report: uploader is notified
   - second approved report: uploader warning is issued
   - next approved report after warning: resource is deleted

### 7. Notification flow

1. Server creates a notification record in the database.
2. The same event is pushed to open browser tabs through SignalR at `/hubs/notifications`.
3. The UI shows a toast message and increments unread badges.
4. Opening `/Notifications` shows the notification list and marks all unread notifications as read.

## Roles and behavior

| Role | Purpose | Key abilities |
| --- | --- | --- |
| Visitor | Public preview only | View home page teaser |
| Student | Default member role | Browse, upload, bookmark, rate, comment, report |
| ExpertPending | Member awaiting approval | All member capabilities, but no expert dashboard yet |
| Expert | Approved subject expert | Member features plus expert dashboard, expert-weighted reviews, expert reports |
| Admin | Platform moderator | Moderate resources, reports, users, and expert applications |

## Requirements

### Runtime requirements

- Windows, macOS, or Linux capable of running .NET 8
- .NET 8 SDK
- MariaDB or MySQL server
- A database user with permission to create or migrate the `edusphere` database

### Local development assumptions in the current repository

- Default connection target: `127.0.0.1:3306`
- Default database name: `edusphere`
- Current `appsettings.json` expects MySQL root with an empty password:

```json
"ConnectionStrings": {
  "MySqlConnection": "Server=127.0.0.1;Port=3306;Database=edusphere;User=root;Password=;TreatTinyAsBoolean=true;Default Command Timeout=120;"
}
```

- Demo seeding is currently enabled:

```json
"SeedDemoData": true
```

## Step-by-step installation

### 1. Install prerequisites

Install:

- .NET 8 SDK
- MySQL or MariaDB
- XAMPP MySQL also works if you already use it

### 2. Open the project folder

```powershell
cd d:\SmartResourceSystem
```

### 3. Start MySQL

Make sure your database server is running and accessible on the same host/port used by the connection string.

If you use XAMPP, start the MySQL service from the XAMPP control panel.

### 4. Configure the database connection

You have two common options.

Option A: edit `appsettings.json`.

Option B: override with an environment variable in PowerShell:

```powershell
$env:ConnectionStrings__MySqlConnection="Server=127.0.0.1;Port=3306;Database=edusphere;User=root;Password=YOUR_PASSWORD;TreatTinyAsBoolean=true;Default Command Timeout=120;"
```

### 5. Restore packages

```powershell
dotnet restore .\SmartResource.csproj
```

### 6. Build the project

```powershell
dotnet build .\SmartResource.csproj
```

### 7. Run the application

```powershell
dotnet run --project .\SmartResource.csproj
```

### 8. Open the app

Use the local URL shown by ASP.NET Core in the terminal, usually something like:

- `https://localhost:xxxx`
- `http://localhost:xxxx`

### 9. What happens on first startup

On startup the app will:

1. connect to MySQL
2. apply EF Core migrations if migrations exist
3. otherwise create the schema
4. repair legacy datetime column types if needed
5. seed demo data if `SeedDemoData=true`
6. start the MVC app and SignalR hub

## Configuration

### `appsettings.json`

Current top-level settings:

- `ConnectionStrings:MySqlConnection`
- `SeedDemoData`
- `Logging:LogLevel`

### Environment variable overrides

Useful PowerShell examples:

```powershell
$env:ConnectionStrings__MySqlConnection="Server=127.0.0.1;Port=3306;Database=edusphere;User=root;Password=YOUR_PASSWORD;TreatTinyAsBoolean=true;Default Command Timeout=120;"
$env:SeedDemoData="false"
```

### Important seed-data note

When `SeedDemoData=true`, the app may refresh the demo dataset if the expected seed users, subjects, or resources are missing or inconsistent. For a long-lived database with real data, set `SeedDemoData` to `false`.

## Seeded demo data

When demo seeding is enabled, the project creates:

- 10 academic subjects
- 9 users across admin, student, and expert roles
- 50 approved seed resources
- seed ratings, bookmarks, comments, and expert-subject assignments

### Seeded accounts

| Role | Email | Password |
| --- | --- | --- |
| Admin | `jenil.vasoya.admin@edusphere.edu` | `JenilVasoya@2026` |
| Student | `meet.akbari.student@edusphere.edu` | `MeetAkbari@2026` |
| Student | `divyang.gujarati.student@edusphere.edu` | `DivyangGujarati@2026` |
| Student | `pal.miyani.student@edusphere.edu` | `PalMiyani@2026` |
| Student | `namra.kevadiya.student@edusphere.edu` | `NamraKevadiya@2026` |
| Student | `raj.donga.student@edusphere.edu` | `RajDonga@2026` |
| Expert | `dhruv.nasita.expert@edusphere.edu` | `DhruvNasita@2026` |
| Expert | `fenil.ribadiya.expert@edusphere.edu` | `FenilRibadiya@2026` |
| Expert | `smit.nakrani.expert@edusphere.edu` | `SmitNakrani@2026` |

### Seeded subjects

- Computer Networks
- Operating Systems
- Database Systems
- Data Structures and Algorithms
- Artificial Intelligence
- Machine Learning
- Software Engineering
- Cybersecurity
- Cloud Computing
- Discrete Mathematics

## UI pages and routes

| Route / area | Purpose |
| --- | --- |
| `/` | Trending home page |
| `/Account/Register` | Student registration and expert application |
| `/Account/Login` | Login |
| `/Account/Profile` | Member profile, uploads, bookmarks, rating summary |
| `/Resource/Index` | Full library with search, filtering, and pagination |
| `/Resource/Upload` | Resource submission form |
| `/Resource/Details/{id}` | Resource detail, comments, ratings, bookmarking, reporting |
| `/Resource/Bookmarks` | Member bookmark library |
| `/Notifications` | Notification center |
| `/Expert/Dashboard` | Expert review queue and prior expert-reviewed items |
| `/Admin/Dashboard` | Pending moderation queue |
| `/Admin/Resources` | Admin resource list |
| `/Admin/Reports` | Report review queue |
| `/Admin/Users` | User management |
| `/Admin/Experts` | Expert application review |

## API overview

The JSON API uses the same cookie authentication as the MVC app. It does not issue bearer tokens. Clients must preserve the auth cookie after login.

Enums are serialized as strings in JSON.

### Public/auth endpoints

| Method | Route | Body | Notes |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | `name`, `email`, `password` | Registers a student account and signs the user in |
| `POST` | `/api/auth/login` | `email`, `password` | Signs the user in with cookies |
| `GET` | `/api/resources` | none | Returns approved resources |
| `GET` | `/api/resources/{id}` | none | Returns one resource; pending/rejected items are only visible to owner/admin |
| `GET` | `/api/comments/{resourceId}` | none | Returns comments for an approved resource |

### Authenticated member endpoints

| Method | Route | Body | Notes |
| --- | --- | --- | --- |
| `POST` | `/api/resources` | `title`, `description`, `subject`, `url` | Creates a pending resource |
| `PUT` | `/api/resources/{id}` | `title`, `description`, `subject`, `url` | Updates own pending/rejected resource and resubmits |
| `POST` | `/api/resources/{id}/report` | `reason` | Creates a standard report record |
| `POST` | `/api/comments` | `resourceId`, `commentText` | Adds a comment |
| `DELETE` | `/api/comments/{commentId}` | none | Deletes the signed-in member's own comment |
| `POST` | `/api/ratings` | `resourceId`, `ratingValue` | Creates or updates a rating |
| `POST` | `/api/bookmarks` | `resourceId` | Toggles bookmark on/off |
| `GET` | `/api/bookmarks/{userId}` | none | Returns bookmarks for the requested user id, subject to the controller's authorization checks |
| `GET` | `/api/users/me` | none | Current user profile summary |
| `GET` | `/api/users/me/resources` | none | Current user uploads |
| `GET` | `/api/users/me/bookmarks` | none | Current user bookmarks |
| `GET` | `/api/notifications/unread-count` | none | Unread notification count |

### Admin endpoints

| Method | Route | Body | Notes |
| --- | --- | --- | --- |
| `PATCH` | `/api/admin/resources/{id}/status` | `status`, optional `rejectionReason` | Approve or reject a resource |
| `DELETE` | `/api/resources/{id}` | none | Deletes a resource |
| `GET` | `/api/admin/users` | none | User list with upload counts |
| `PATCH` | `/api/admin/users/{id}` | `isActive` | Activate or deactivate user |

### SignalR endpoint

| Type | Route | Purpose |
| --- | --- | --- |
| Hub | `/hubs/notifications` | Real-time notification delivery to signed-in users |

## Validation rules

### Account rules

- Name: required, max 100 chars
- Email: required, valid email, max 100 chars
- Password: required, minimum 8 chars
- Expert registration: at least one subject is required

### Resource rules

- Title: required, max 200 chars
- Subject: required, max 100 chars
- URL: required, valid URL, max 500 chars
- Rejection reason: max 500 chars

### Comment/report/rating rules

- Comment text: required in the API, max 1000 chars in MVC posting flow
- Report reason: required, max 300 chars
- Rating value: 1 to 5

## Project structure

```text
SmartResourceSystem/
|- Controllers/           MVC controllers
|- Controllers/Api/       JSON API controllers
|- Data/                  DbContext, seeding, schema repair
|- Hubs/                  SignalR hub
|- Models/                Entity models and enums
|- Security/              Authentication scheme constants
|- Services/              Password, recommendation, notification services
|- ViewModels/            MVC and API request/response models
|- Views/                 Razor UI
|- wwwroot/               Static CSS and JavaScript
|- Migrations/            EF Core migrations
|- Program.cs             App startup and service configuration
|- SmartResource.csproj   Main project file
```

## Notable implementation details

- Authentication uses two cookie schemes:
  - `smartresource.student.auth`
  - `smartresource.admin.auth`
- This lets one admin tab and one non-admin tab coexist in the same browser session.
- Passwords are hashed using PBKDF2 with SHA-256 and 100,000 iterations.
- Admin notifications and member notifications are stored in the same `Notifications` table.
- The app repairs legacy MySQL date columns to `DATETIME(6)` on startup when needed.
- A helper source file exists at `DbFix/Program.cs` for legacy schema patching, but a fresh install normally only needs the main application startup and migrations.

## Notes and caveats

- The MVC application contains the richest workflow coverage. Expert application approval, bulk moderation, real-time notification UI, and expert-report enforcement are primarily implemented through MVC pages.
- The API covers core resource actions, but some expert-specific moderation behavior is only present in the MVC flow.
- API resource reporting creates a normal report record. Expert-report escalation and admin notification fan-out are implemented in the MVC reporting flow.
- API ratings are saved as standard ratings. Expert-weighted rating behavior is implemented in the MVC rating flow.
- The frontend uses CDN-hosted Bootstrap, Bootstrap Icons, Google Fonts, and the SignalR browser client.
- No automated test project is included in this repository.

## Quick start

If you just want the shortest path to run it locally:

```powershell
cd d:\SmartResourceSystem
dotnet restore .\SmartResource.csproj
dotnet build .\SmartResource.csproj
dotnet run --project .\SmartResource.csproj
```

Then open the local URL shown in the terminal and sign in with one of the seeded accounts above.
