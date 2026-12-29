namespace OptimaSyncApp.Core.Common;

public sealed class DomainConflictException(string message) : Exception(message);
