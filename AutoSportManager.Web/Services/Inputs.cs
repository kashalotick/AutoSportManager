namespace AutoSportManager.Web.Services;

public record TeamRegistration(string TeamName, string Country, int ChampionshipId, string Login, string Password);

public record AdminRegistration(string Login, string Password);

public record DriverInput(string FirstName, string LastName, string Country, int RaceNumber);

public record StageInput(string Name, string Track, DateOnly Date, int DurationMinutes);
