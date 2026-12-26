namespace DrShabanpourClinic.Core.Enum
{
    public enum AuditActionType
    {
        LoginSuccess = 1,
        LoginFailed = 2,
        LoginLockedOut = 3,
        Logout = 4,
        PasswordChanged = 5,
        Create = 6,
        Update = 7,
        Delete = 8,
        ToggleActive = 9,
        Upload = 10,
        CacheCleared = 11,
        UserCreated = 12,
        UserUpdated = 13,
        UserLocked = 14
    }
}
