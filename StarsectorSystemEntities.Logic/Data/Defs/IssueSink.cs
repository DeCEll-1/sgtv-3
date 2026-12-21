using StarsectorSystemEntities.Logic.Validation;

namespace StarsectorSystemEntities.Logic.Data.Defs;

public abstract record IssueSink
{
    public List<ValidationIssue> Issues { get; private set; } = new List<ValidationIssue>();
    public void AddError(string message, Exception? ex = null)
            => AddError(GetType().Name, message, ex);

    public void AddError(string targetId, string message, Exception? ex = null) =>
        Issues.Add(new ValidationIssue(Severity.Error, targetId, message, ex));

    public void AddWarning(string message, Exception? ex = null)
            => AddWarning(GetType().Name, message, ex);

    public void AddWarning(string targetId, string message, Exception? ex = null) =>
        Issues.Add(new ValidationIssue(Severity.Warning, targetId, message, ex));

    public void AddInfo(string message, Exception? ex = null)
            => AddInfo(GetType().Name, message, ex);

    public void AddInfo(string targetId, string message, Exception? ex = null) =>
        Issues.Add(new ValidationIssue(Severity.Info, targetId, message, ex));

    public abstract List<ValidationIssue> Validate();

}
