namespace STEMApp.Core.Enums
{
    /// <summary>
    /// The widest scope a role/permission grant may be exercised at, and the
    /// scope recorded on a concrete UserRoleAssignment.
    /// </summary>
    public enum ScopeType
    {
        Platform = 0,
        Organization = 1,
        Class = 2,
        Own = 3,
        LinkedChildren = 4
    }

    public enum AdminUserStatus
    {
        Invited = 0,
        Active = 1,
        Deactivated = 2,
        Deleted = 3
    }
}
