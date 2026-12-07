namespace AutoSportManager.Web.Services;

public enum ServiceStatus
{
    Ok,
    Invalid,
    NotFound,
    Forbidden,
}


public class ServiceResult
{
    public ServiceStatus Status { get; private init; }
    public IReadOnlyDictionary<string, string> Errors { get; private init; } = new Dictionary<string, string>();

    public bool Succeeded => Status == ServiceStatus.Ok;

    public int? CreatedId { get; private init; }

    public static ServiceResult Ok(int? createdId = null) => new() { Status = ServiceStatus.Ok, CreatedId = createdId };
    public static ServiceResult NotFound() => new() { Status = ServiceStatus.NotFound };
    public static ServiceResult Forbidden() => new() { Status = ServiceStatus.Forbidden };

    public static ServiceResult Invalid(string field, string message) =>
        new() { Status = ServiceStatus.Invalid, Errors = new Dictionary<string, string> { [field] = message } };

    public static ServiceResult Invalid(IReadOnlyDictionary<string, string> errors) =>
        new() { Status = ServiceStatus.Invalid, Errors = errors };
}
