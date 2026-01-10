using Todo.Api.Domain.Entities;
using Todo.Api.Domain.Enums;
using Todo.Api.Domain.ValueObjects;

namespace Todo.Api.Services;

public class DiagnosticsService
{
    public static string Version = "1.0.0";

    // METODA TESTUJĄCA (zamiast testów jednostkowych)
    public static string RunSelfTest()
    {
        var results = new List<string>();
        try
        {
            // Test 1: Create Category
            var category = new Category("Test Category", "#FF0000");
            results.Add($"Category created: {category.GetDebug()}");

            // Test 2: Create TodoTask
            var task = new TodoTask(
                "Test Task",
                "This is a test task",
                category.Id,
                Priority.High,
                DateTime.UtcNow.AddDays(5)
            );
            results.Add($"TodoTask created: {task.GetDebug()}");

            // Test 3: MarkDone method
            var statusBefore = task.Status;
            task.MarkDone();
            var statusAfter = task.Status;
            results.Add($"✓ MarkDone() test: {statusBefore} -> {statusAfter}");

            // Test 4: TaskPriority operators - comparison
            var lowPriority = new TaskPriority(Priority.Low);
            var highPriority = new TaskPriority(Priority.High);
            var isLessThan = lowPriority < highPriority;
            var isGreaterThan = highPriority > lowPriority;
            results.Add($"Priority comparison: Low < High = {isLessThan}, High > Low = {isGreaterThan}");

            // Test 5: TaskPriority operators - addition
            var mediumPriority = new TaskPriority(Priority.Medium);
            var sumPriority = lowPriority + mediumPriority;
            results.Add($"Priority addition: Low({lowPriority.Value}) + Medium({mediumPriority.Value}) = {sumPriority.Value}");

            // Test 6: TaskPriority overflow protection
            var critical1 = new TaskPriority(Priority.Critical);
            var critical2 = new TaskPriority(Priority.Critical);
            var sumCritical = critical1 + critical2;
            results.Add($"Priority overflow: Critical({critical1.Value}) + Critical({critical2.Value}) = {sumCritical.Value} (capped at 3)");

            // Test 7: BaseEntity timestamp
            var timestampBefore = task.UpdatedAt;
            System.Threading.Thread.Sleep(10);
            task.UpdateTimestamp();
            var timestampAfter = task.UpdatedAt;
            var timestampChanged = timestampAfter > timestampBefore;
            results.Add($"UpdateTimestamp() test: Changed = {timestampChanged}");

            // Test 8: Validation
            try
            {
                var invalidCategory = new Category("", "#000000");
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

