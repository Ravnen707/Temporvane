# Temporvane

Temporvane is a personal countdown calendar for dates and events I want to remember. The name combines *temporal*, relating to time, and *vane*, suggesting direction and movement. It captures the idea of time moving toward a specific event.

## What it does

- Create, edit, and delete multiple countdowns, each with a title, an optional description, and a target date and time.
- See the remaining time update live. Choose any combination of years, months, weeks, days, hours, minutes, and seconds for each countdown. An hours-only display, for example, shows total hours remaining.
- Save countdowns and their display preferences in a local SQLite database.

## Showcase

![img.png](img.png)

## Technology stack

- **Backend** uses C#, .NET 10, and ASP.NET Core MVC.
- **Frontend** uses Razor views, CSS, and JavaScript.
- **Storage** uses SQLite via `Microsoft.Data.Sqlite`.

## Planned testing

I built Temporvane as a small, isolated project to practice test automation and performance testing without risking personal data in larger projects like MomentumGroves until i get a better grasp of them. The countdown features are implemented. The testing work is planned.

- Browser automation with Playwright, Java, JUnit 5, and Maven.
- Performance testing with Grafana k6 and JavaScript.

## Run locally

Install the .NET 10 SDK, then run this command from the repository root.

```sh
dotnet run --project Temporvane/Temporvane.csproj
```

Open [Temporvane at localhost:5003](http://localhost:5003). On first run, the app creates `Temporvane/Database/temporvane.db`.
