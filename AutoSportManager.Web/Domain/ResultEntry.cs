using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.Web.Domain;

public record ResultEntry(int DriverId, ResultStatus Status, int? Position, string? DqReason);
