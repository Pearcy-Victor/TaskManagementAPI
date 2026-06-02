namespace TaskManagementAPI.Models;

// Purpose:     Defines the two roles supported by the API.
// Why it exists: Authorization ([Authorize(Roles = Roles.Admin)]) needs stable string
//               identifiers. We use string constants instead of a C# enum because:
//                 1) The "Role" column in PostgreSQL is a plain VARCHAR (easier to read in psql).
//                 2) Adding a new role later never requires a schema migration.
//               These strings are written into the database as-is, so do NOT rename them
//               after launch without a data-migration plan.
// Pipeline role: Referenced by AuthService (when issuing tokens), User entity (Role column),
//                and Controllers (for [Authorize(Roles = Roles.Admin)]).
public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";
}
