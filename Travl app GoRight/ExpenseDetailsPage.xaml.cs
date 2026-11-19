
using System.Collections.ObjectModel;

namespace Travl_app_GoRight;

public partial class ExpenseDetailsPage : ContentPage
{
    private TravelExpense? selectedExpense;

    public ObservableCollection<TravelExpense> Expenses
        => ExpenseStore.Expenses;

    public ExpenseDetailsPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    // Show information when an expense is selected
    private void OnExpenseSelected(
        object sender,
        SelectionChangedEventArgs e)
    {
        selectedExpense =
            e.CurrentSelection.FirstOrDefault()
                as TravelExpense;

        if (selectedExpense == null)
        {
            DetailsPanel.IsVisible = false;
            PromptLabel.IsVisible = true;
            return;
        }

        PromptLabel.IsVisible = false;
        DetailsPanel.IsVisible = true;

        SelectedNameLabel.Text =
            selectedExpense.Name;

        SelectedAmountLabel.Text =
            selectedExpense.Amount.ToString("C");

        SelectedCategoryLabel.Text =
            $"Category: {selectedExpense.Category}";

        SelectedDateLabel.Text =
            $"Date: {selectedExpense.Date:MM/dd/yyyy}";

        SelectedNotesLabel.Text =
            string.IsNullOrWhiteSpace(selectedExpense.Notes)
                ? "Notes: None"
                : $"Notes: {selectedExpense.Notes}";
    }

    // Delete the selected expense
    private async void OnDeleteClicked(
        object sender, EventArgs e)
    {
        var expense = selectedExpense;

        if (expense == null)
            return;

        bool confirm = await DisplayAlertAsync(
            "Delete Expense",
            $"Are you sure you want to delete {expense.Name}?",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        try
        {
            bool deleted = ExpenseStore.Delete(expense.Id);

            if (!deleted)
            {
                await DisplayAlertAsync(
                    "Not Found",
                    "This expense no longer exists.",
                    "OK");
            }
            else
            {
                await DisplayAlertAsync(
                    "Expense Deleted",
                    "The expense was removed successfully.",
                    "OK");
            }

            ExpenseList.SelectedItem = null;
            selectedExpense = null;
            DetailsPanel.IsVisible = false;
            PromptLabel.IsVisible = true;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Delete Error",
                $"Could not delete expense: {ex.Message}",
                "OK");
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        ExpenseList.SelectedItem = null;
        selectedExpense = null;
        DetailsPanel.IsVisible = false;
        PromptLabel.IsVisible = true;
    }
}
