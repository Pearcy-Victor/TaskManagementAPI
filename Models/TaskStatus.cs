namespace TaskManagementAPI.Models;

// Purpose:     Tracks the lifecycle of a TaskItem.
// Why it exists: Replaces magic strings ("Pending", "InProgress", "Completed") with a
//               type-safe enum so the compiler catches typos and Swagger renders a
//               dropdown of valid values automatically.
// Pipeline role: Stored as a small integer in PostgreSQL (configured in TaskItemConfiguration).
public enum TaskStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2
}
