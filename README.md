# Project Management — Clean Architecture Implementation

Built on top of [Jason Taylor's Clean Architecture template](https://github.com/jasontaylordev/CleanArchitecture) (v10.8.0), this submission adds a full Project Management module with list and Kanban views, real-time updates, assignment notifications, and email reporting.

---

## How to Run

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org)

### 1. Run the backend

Set `src/Web` as the startup project and run it, or use the CLI:

```bash
dotnet run --project src/Web
```

The API will be available at:
- `http://localhost:5177`

The database is **automatically created and seeded** on startup in development. No manual migration steps are needed.

### 2. Run the frontend

Open a separate terminal:

```bash
cd src/Web/ClientApp
npm install
npm start
```

The Angular app will be available at `http://localhost:4200`.

> Run the backend first before starting the frontend.

### Default accounts

| Email | Password | Role |
|---|---|---|
| administrator@localhost | Administrator1! | Administrator |
| sarah.chen@dev.com | Password1! | Member |
| james.wright@dev.com | Password1! | Member |
| priya.patel@dev.com | Password1! | Member |
| marcus.johnson@dev.com | Password1! | Member |

---

## Email Notifications

Email delivery uses a **development logger** — no SMTP setup required.

When a to-do item's status changes, the reporter is notified in two places:

1. **Console** — the terminal running `dotnet run` prints the email content
2. **File** — appended to `src/Web/logs/emails.log` with a timestamp

This satisfies the requirement that *"email delivery may use a mock, local, or development-friendly implementation as long as behavior is demonstrable."* The architecture supports swapping `LogEmailService` for a real SMTP implementation by replacing the registered service in `Infrastructure/DependencyInjection.cs`.

---

## Architecture & Design Decisions

### Layer structure

The module follows the existing Clean Architecture layers without deviation:

| Layer | Responsibility |
|---|---|
| `Domain` | `Project`, `ProjectToDoItem`, `Status` entities; domain events |
| `Application` | CQRS commands/queries via MediatR; event handlers; interfaces |
| `Infrastructure` | EF Core persistence; `LogEmailService`; `SignalRNotificationService` |
| `Web` | Minimal API endpoints; SignalR hub; Angular UI |

### Status model

`Status` is a **first-class entity** with `Name`, `Order`, and `Description` fields stored in the database — not an enum. This means any number of statuses can be created, reordered, and managed at runtime through the Admin panel without code changes.

### Real-time communication

SignalR is used for two channels:

- **Project group** (`project-{id}`) — broadcasts item creates, updates, status changes, and assignments to all users viewing that project
- **User channel** — sends personal assignment notifications to the specific assignee only

All SignalR events are dispatched from MediatR domain event handlers, keeping the real-time logic out of the command handlers.

### Notifications

| Trigger | Recipient | Channel |
|---|---|---|
| Item assigned | Assignee | In-app toast (SignalR) |
| Status changed | Reporter | Email (console + file log in dev) |

### Reporter assignment

The reporter is set server-side in the `CreateProjectToDoItemCommand` handler using `IUser` (the current authenticated user). The frontend does not send a reporter — it cannot be spoofed.

### Kanban drag and drop

Implemented using the HTML5 Drag and Drop API directly (no third-party library) to keep the dependency footprint small and stay aligned with the template's philosophy.

---

## Assumptions

- A user can be both reporter and assignee on the same item
- Only Admin can manage Status
- The database is dropped and recreated on each development run (controlled by `EnsureDeletedAsync` / `EnsureCreatedAsync` in `ApplicationDbContextInitialiser`) — this makes the seed data always consistent for demo purposes
- Status management (create/edit/delete) is restricted to Administrator role

---

## Tradeoffs & Known Limitations

- **Email is logged, not sent** — `LogEmailService` writes to console and `logs/emails.log`. Replace with MailKit + SMTP config for production
- **Database recreated on startup** — intentional for dev/demo to ensure clean seed data. Switch to `MigrateAsync()` for persistent environments

---

## Database

Migrations are included in `src/Infrastructure/Migrations/`.

Seed data is applied automatically in development and includes:
- 3 default statuses: To Do, In Progress, Done
- 4 team member accounts
- 6 sample projects with 5–6 realistic to-do items each, spread across all statuses and assignees

