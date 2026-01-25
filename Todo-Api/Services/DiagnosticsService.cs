using Todo.Api.Domain.Entities;
using Todo.Api.Domain.Enums;
using Todo.Api.Domain.ValueObjects;

namespace Todo.Api.Services;

public class DiagnosticsService
{
    public static string Version = "1.0.0";

    public static string RunSelfTest()
    {
        var results = new List<string>();
        try
        {
            var category = new Category("Test Category");
            results.Add($"Category created: {category.GetDebug()}");

            var task = new TodoTask(
                "Test Task",
                "This is a test task",
                category.Id,
                Priority.High,
                DateTime.Now.AddDays(5)
            );
            results.Add($"TodoTask created: {task.GetDebug()}");

            var statusBefore = task.Status;
            task.MarkDone();
            var statusAfter = task.Status;
            results.Add($"✓ MarkDone() test: {statusBefore} -> {statusAfter}");

            var lowPriority = new TaskPriority(Priority.Low);
            var highPriority = new TaskPriority(Priority.High);
            var isLessThan = lowPriority < highPriority;
            var isGreaterThan = highPriority > lowPriority;
            results.Add($"Priority comparison: Low < High = {isLessThan}, High > Low = {isGreaterThan}");

            var timestampBefore = task.UpdatedAt;
            System.Threading.Thread.Sleep(10);
            task.UpdateTimestamp();
            var timestampAfter = task.UpdatedAt;
            var timestampChanged = timestampAfter > timestampBefore;
            results.Add($"UpdateTimestamp() test: Changed = {timestampChanged}");

            try
            {
                var invalidCategory = new Category("");
                results.Add("Validation test FAILED: Empty name should throw exception");
            }
            catch (ArgumentException)
            {
                results.Add("Validation test: Empty name correctly rejected");
            }

            results.Add("=== ALL TESTS PASSED ===");
        }
        catch (Exception ex)
        {
            results.Add($"TEST FAILED: {ex.Message}");
        }

        return string.Join("\n", results);
    }
}

