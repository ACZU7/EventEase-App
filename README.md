# EventEase

EventEase is a Blazor WebAssembly (standalone) event management app that lets users browse events, view event details, and register attendees. It includes a reusable Event Card component with validation-aware binding, safe routing (including friendly not-found handling), a virtualized event list for performance, and session-based registration/attendance tracking persisted in `localStorage`.

## Features

- **Browse events** with name, date, and location
- **Event details page** with registration/attendance status
- **Registration form** with DataAnnotations validation (name + email)
- **Attendance tracker** (mark/unmark attended)
- **Session tracker**
  - Per-user session ID
  - Counts of registrations and attended events
  - Persists across reloads using browser `localStorage`
- **Performance**: event list uses Blazor `<Virtualize>` to keep UI responsive with larger datasets
- **Resilient routing**
  - Unknown URLs show a not-found page
  - Invalid event IDs (e.g., `/events/999`) redirect to `/not-found`

## Tech Stack

- .NET 10
- Blazor WebAssembly (standalone)
- Bootstrap (via the default template)

## Getting Started

### Prerequisites

- .NET SDK (10.x)

### Run locally

From the project folder:

```powershell
cd "EventEase app\EventEase"
dotnet run
```

Then open the URL printed in the terminal.

If you hit a port conflict (common during development), run on a different port:

```powershell
dotnet run -- --urls "http://127.0.0.1:5007"
```

### Build

```powershell
cd "EventEase app\EventEase"
dotnet build
```

### Publish (production output)

```powershell
cd "EventEase app\EventEase"
dotnet publish -c Release
```

Publish output will be under `bin/Release/net10.0/publish`.

## App Pages & Routes

- **Events list**: `/events`
- **Event details**: `/events/{id}`
- **Registration**: `/events/{id}/register`
- **Not found**: `/not-found` (also used for router NotFound UI)

## Data Model & Mock Data

Mock events are provided by `EventService`.

- Event model: `Models/EventInfo.cs`
- Mock provider: `Services/EventService.cs`

To add more mock events, edit `EventService`.

## Components

### EventCard

`Components/EventCard.razor` is the reusable card used on the list, details, and registration pages.

It provides **two-way binding** for:

- `EventName`
- `EventDate`
- `EventLocation`

…and it only propagates changes back to the parent when the edited field is valid.

## Session & State Management

EventEase tracks user session state in the browser:

- Registrations (per event)
- Attendance (per event)

This state is persisted via `localStorage`:

- `Services/LocalStorageService.cs`
- `Services/UserSessionService.cs`

## Validation

- Registration form uses DataAnnotations (`Models/RegistrationInfo.cs`)
- Event card validates inline input (required fields + date cannot be in the past)

## Troubleshooting

### “An unhandled error has occurred. Reload”

If you see this banner, open the browser dev console to view the exception. In this repo, routing is configured to render a NotFound UI without crashing.

### Port already in use (e.g., `5006`)

If `dotnet run` fails with “address already in use”, an older dev server is still running.

- Stop the running server by focusing the terminal and pressing `Ctrl + C`
- Or run with a different URL:

```powershell
dotnet run -- --urls "http://127.0.0.1:5007"
```

## Project Structure (high level)

- `Pages/`
  - `Events.razor` (virtualized list)
  - `EventDetails.razor`
  - `EventRegistration.razor`
  - `NotFound.razor`
- `Components/`
  - `EventCard.razor`
- `Models/`
  - `EventInfo.cs`, `RegistrationInfo.cs`
- `Services/`
  - `EventService.cs`, `UserSessionService.cs`, `LocalStorageService.cs`

## License

This project is for learning/demo purposes. Add a license file if you plan to distribute publicly.
