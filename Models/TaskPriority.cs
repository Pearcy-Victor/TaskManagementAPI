namespace TaskManagementAPI.Models;

// Purpose:     Priority bucket for a TaskItem.
// Why it exists: Same rationale as TaskStatus — a type-safe enum is easier to consume
//               from C# and renders nicely in Swagger.
// Pipeline role: Stored as a small integer in PostgreSQL.
public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2
}
