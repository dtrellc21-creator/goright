
using System.Globalization;

namespace Travl_app_GoRight;

public partial class BudgetTrackerPage : ContentPage
{
    private const string BudgetKey = "TravelBudget";

    private decimal budget = 0;

    public BudgetTrackerPage()
    {
        InitializeComponent();

        LoadBudget();
        UpdateBudget();
    }


    private void LoadBudget()
    {
        string savedBudget =
            Preferences.Default.Get(BudgetKey, "0");

        if (!decimal.TryParse(
            savedBudget,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out budget))
        {
            budget = 0;
        }

        BudgetEntry.Text = budget > 0
            ? budget.ToString("0.00")
            : "";
    }


    private async void OnSaveBudgetClicked(
        object sender, EventArgs e)
    {
        if (!decimal.TryParse(
            BudgetEntry.Text,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal newBudget) || newBudget <= 0)
        {
            await DisplayAlertAsync(
                "Invalid Budget",
                "Enter a budget greater than zero.",
                "OK");

            return;
        }

        try
        {
            Preferences.Default.Set(
                BudgetKey,
                newBudget.ToString(
                    CultureInfo.InvariantCulture));

            budget = newBudget;

            UpdateBudget();

            await DisplayAlertAsync(
                "Budget Saved",
                "Your travel budget has been saved.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Save Error",
                $"Could not save budget: {ex.Message}",
                "OK");
        }
    }


    private void UpdateBudget()
    {
        decimal totalSpent =
            ExpenseStore.Expenses.Sum(
                expense => expense.Amount);

        decimal remaining = budget - totalSpent;

        BudgetAmountLabel.Text =
            budget.ToString("C");

        SpentAmountLabel.Text =
            totalSpent.ToString("C");

        RemainingAmountLabel.Text =
            remaining.ToString("C");


        if (budget > 0)
        {
            decimal percentage =
                totalSpent / budget;

            BudgetProgressBar.Progress =
                (double)Math.Clamp(
                    percentage, 0m, 1m);
        }
        else
        {
            BudgetProgressBar.Progress = 0;
        }


        if (budget <= 0)
        {
            BudgetStatusLabel.Text =
                "Set a budget to get started.";
        }
        else if (remaining < 0)
        {
            BudgetStatusLabel.Text =
                "You have gone over your budget!";
        }
        else
        {
            BudgetStatusLabel.Text =
                $"You have {remaining:C} left to spend.";
        }

        RemainingAmountLabel.TextColor =
            remaining < 0
                ? Colors.Red
                : Color.FromArgb("#23834C");
    }


    protected override void OnAppearing()
    {
        base.OnAppearing();

        LoadBudget();
        UpdateBudget();
    }
}
