namespace StarsectorSystemEntities.Logic.Validation;

public sealed record ValidationIssue(Severity Severity, string TargetId, string Message, Exception? Ex = default);
public enum Severity { Info, Warning, Error }
