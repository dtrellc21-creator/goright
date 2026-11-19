
using System.Collections.ObjectModel;
using System.Text.Json;

namespace Travl_app_GoRight;

public static class ExpenseStore
{
    public static ObservableCollection<TravelExpense>
        Expenses
    { get; } = new();

    private static string FilePath =>
        Path.Combine(
            FileSystem.Current.AppDataDirectory,
            "expenses.json");

    static ExpenseStore()
    {
        Load();
    }

    public static void Add(TravelExpense expense)
    {
        var updated = Expenses.ToList();
        updated.Add(expense);

        File.WriteAllText(
            FilePath,
            JsonSerializer.Serialize(updated));

        Expenses.Add(expense);
    }

    private static void Load()
    {
        if (!File.Exists(FilePath))
            return;

        try
        {
            string json = File.ReadAllText(FilePath);

            var saved =
                JsonSerializer.Deserialize<List<TravelExpense>>(json);

            if (saved != null)
            {
                foreach (var expense in saved)
                    Expenses.Add(expense);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Could not load expenses: {ex.Message}");
        }
    }

    public static bool Delete(Guid expenseId)
    {
        // Find the selected expense
        var expense = Expenses.FirstOrDefault(
            item => item.Id == expenseId);

        if (expense == null)
            return false;

        // Make a new list without that expense
        var updated = Expenses
            .Where(item => item.Id != expenseId)
            .ToList();

        // Save the updated list to JSON first
        File.WriteAllText(
            FilePath,
            JsonSerializer.Serialize(updated));

        // Update the collection on screen
        Expenses.Remove(expense);

        return true;
    }

}
