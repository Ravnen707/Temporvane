# Temporvane

Temporvane is a personal countdown calendar for dates and events I want to remember. I can set up multiple countdowns and choose which units each one shows, from years down to seconds.

I also built it as a small project where I can try browser testing with Playwright and load testing with Grafana k6 without worrying about touching data if I did it in my larger projects.

## Run locally

With the .NET 10 SDK installed, run this from the repository root:

```sh
dotnet run --project Temporvane/Temporvane.csproj
```

Open [http://localhost:5003](http://localhost:5003). The app uses ASP.NET Core MVC with Razor, CSS, and JavaScript. It creates a local SQLite database on first run.
