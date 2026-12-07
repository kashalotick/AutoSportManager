using System.ComponentModel.DataAnnotations;
using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.Web.Models;


public class LoginForm
{
    [Required]
    public string Login { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public class AdminRegistrationForm
{
    [Required]
    public string Login { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public class TeamRegistrationForm
{
    [Required, Display(Name = "Team name"), StringLength(100)]
    public string TeamName { get; set; } = "";

    [Required, StringLength(100)]
    public string Country { get; set; } = "";

    [Required(ErrorMessage = "Select a championship."), Display(Name = "Championship")]
    public int? ChampionshipId { get; set; }

    [Required]
    public string Login { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public List<Championship> Championships { get; set; } = [];
}

public class ChampionshipForm
{
    [Required]
    public string Name { get; set; } = "";
}

public class StageForm
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(100)]
    public string Track { get; set; } = "";

    [Required, Display(Name = "Date (dd.MM.yyyy)")]
    public string Date { get; set; } = "";

    [Required, Display(Name = "Duration (minutes)")]
    public int? DurationMinutes { get; set; }

    public int ChampionshipId { get; set; }
    public string ChampionshipName { get; set; } = "";
}

public class DriverForm
{
    [Required, Display(Name = "First name"), StringLength(100)]
    public string FirstName { get; set; } = "";

    [Required, Display(Name = "Last name"), StringLength(100)]
    public string LastName { get; set; } = "";

    [Required, StringLength(100)]
    public string Country { get; set; } = "";

    [Required, Display(Name = "Race number")]
    public int? RaceNumber { get; set; }
}

public class ResultsForm
{
    public int StageId { get; set; }
    public string StageName { get; set; } = "";
    public List<ResultRow> Rows { get; set; } = [];
}

public class ResultRow
{
    public int DriverId { get; set; }
    public string DriverName { get; set; } = "";
    public int RaceNumber { get; set; }
    public string Status { get; set; } = "";
    public int? Position { get; set; }
    public string? DqReason { get; set; }
}
