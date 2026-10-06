# CLAUDE.md

This file guides Claude Code (claude.ai/code) when working in this repository.

## Project Overview

Fantasy Golf is an MIS 321 class project. Users browse a list of ranked golfers and add them to or remove them from "My Team". The backend saves the golfer list and the team in CSV files, so the team stays the same after a page refresh.

## Tech Stack

### Frontend: Vanilla JavaScript
- Plain HTML, CSS, and JavaScript. **No frameworks** (no React, Vue, jQuery, etc.) and no build step or bundler.
- `index.html`: the page markup
- `Reasources/Scripts/index.js`: all frontend logic (the folder name is spelled "Reasources" on purpose; do not rename it)
- Bootstrap 5.3.8 is downloaded into the project (**do not switch to a CDN**) and linked from `index.html`: `Reasources/Styles/bootstrap.min.css` and `Reasources/Scripts/bootstrap.bundle.min.js`. Keep CSS files in `Styles/` and JS files in `Scripts/`; don't create a separate Bootstrap folder.
- **Use Bootstrap classes for styling whenever possible** (grid, `list-group`, `btn`, spacing and color utilities). Only add a custom stylesheet for something Bootstrap can't do. The layout must stay responsive: two columns on medium screens and up, stacked on phones.
- Dynamic list items built in `index.js` get their Bootstrap classes through `className`.
- Use the built-in `fetch()` API to call the backend.

### Backend: C# (ASP.NET Core Web API, .NET 10)
All backend code lives in the `API/` folder. Keep C# files out of the repo root.
- `API/f26-pa1-lrballintine.csproj`: the project file
- `API/Program.cs`: sets up controllers and CORS, and runs the API on **http://localhost:5050**.
- `API/Models/Golfer.cs`: the golfer model
- `API/Controllers/GolfersController.cs`: the REST endpoints
- `API/Data/GolferStore.cs`: reads and writes the two CSV files below

### Data: CSV files
CSV data files live in `API/AppData/`.
- `API/AppData/golfers.csv`: golfers available to pick (not on my team)
- `API/AppData/myteam.csv`: golfers on my team

Both files use the header `Id,Name`, and each golfer is in exactly one of them. Adding a golfer to the team moves their row from `golfers.csv` to `myteam.csv`, and removing them moves it back. Rows stay sorted by `Id` (ranking order). If either file is missing, the store recreates it: `golfers.csv` is seeded with the starting golfers and `myteam.csv` starts empty.

## API

| Method | Route             | Purpose                                         |
|--------|-------------------|-------------------------------------------------|
| GET    | `/api/golfers`    | Golfers not on my team (`golfers.csv`)          |
| GET    | `/api/team`       | Golfers on my team (`myteam.csv`)               |
| POST   | `/api/team/{id}`  | Move a golfer onto my team (404 if not in `golfers.csv`) |
| DELETE | `/api/team/{id}`  | Move a golfer off my team (404 if not in `myteam.csv`)   |

Example golfer JSON:
```json
{ "id": 1, "name": "Scottie Scheffler" }
```

The frontend calls the API at `http://localhost:5050/api` (set in `apiUrl` in `index.js`) and redraws both lists after every add or remove.

## Commands

```bash
cd API
dotnet build      # build the backend
dotnet run        # run the backend API at http://localhost:5050
```

`dotnet run` also serves the frontend: open http://localhost:5050 to load `index.html` (static files are served from the repo root, one folder above `API/`). CORS is still enabled, so Live Server works too.

## Conventions
- Keep the frontend in vanilla JS and match the existing style: `let`, `function` declarations, and DOM building with `document.createElement`.
- Keep the code readable for a student project. Prefer clear, simple code over clever abstractions.
- `bin/` and `obj/` hold build output. Do not commit them.
