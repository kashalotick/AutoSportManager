# 3 Course KPI testing course work

AutoSport Manager is a web app (ASP.NET Core MVC) for running motorsport championships. The repository also contains unit tests (xUnit, Moq) and UI tests (Selenium).

## Requirements

- .NET SDK 10
- Google Chrome, for the UI tests

## Running the app on http://localhost:5240

```
dotnet run --project AutoSportManager.Web
```

Development environment test data: users `admin1`, `admin2`, `team_a` and `team_b`, all with the password `Passw0rd!`.

### Release mode
```
dotnet run --project AutoSportManager.Web -c Release --no-launch-profile
```

## Running the tests

```
dotnet test AutoSportManager.UnitTests
dotnet test AutoSportManager.UiTests
```