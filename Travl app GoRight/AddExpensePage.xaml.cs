
using System.Globalization;

namespace Travl_app_GoRight;

public partial class AddExpensePage : ContentPage
{
    public AddExpensePage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(
        object sender, EventArgs e)
    {
        string name =
            ExpenseNameEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlertAsync(
                "Missing Name",
                "Enter an expense name.",
                "OK");
            return;
        }

        if (!decimal.TryParse(
                ExpenseAmountEntry.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount) || amount <= 0)
        {
            await DisplayAlertAsync(
                "Invalid Amount",
                "Enter a valid amount greater than zero.",
                "OK");
            return;
        }

        if (CategoryPicker.SelectedItem is not string category)
        {
            await DisplayAlertAsync(
                "Missing Category",
                "Select an expense category.",
                "OK");
            return;
        }

        var expense = new TravelExpense
        {
            Name = name,
            Amount = amount,
            Category = category,
            Date = ExpenseDatePicker.Date ?? DateTime.Today,
            Notes = NotesEditor.Text?.Trim() ?? ""
        };

        try
        {
            ExpenseStore.Add(expense);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Save Error",
                $"Could not save expense: {ex.Message}",
                "OK");
            return;
        }

        await DisplayAlertAsync(
            "Expense Saved",
            "Check the History tab to see your expense.",
            "OK");

        ExpenseNameEntry.Text = "";
        ExpenseAmountEntry.Text = "";
        NotesEditor.Text = "";
        CategoryPicker.SelectedIndex = -1;
    }
}
