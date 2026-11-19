
using System.Collections.ObjectModel;
using System.Globalization;

namespace Travl_app_GoRight;

public partial class MainPage : ContentPage
{
    private const string BudgetKey = "TravelBudget";

    public ObservableCollection<TravelExpense>
        RecentExpenses
    { get; } = new();

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private void UpdateDashboard()
    {
        // Get the saved budget
        string savedBudget =
            Preferences.Default.Get(BudgetKey, "0");

        if (!decimal.TryParse(
            savedBudget,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out decimal budget))
        {
            budget = 0;
        }

        // Calculate all saved expenses
        decimal totalSpent =
            ExpenseStore.Expenses.Sum(
                expense => expense.Amount);

        decimal remaining = budget - totalSpent;

        // Update dashboard labels
        BudgetAmountLabel.Text = budget.ToString("C");

        SpentAmountLabel.Text = totalSpent.ToString("C");

        RemainingAmountLabel.Text =
            remaining.ToString("C");

        RemainingAmountLabel.TextColor =
            remaining < 0
                ? Colors.Red
                : Color.FromArgb("#23834C");

        int count = ExpenseStore.Expenses.Count;

        ExpenseCountLabel.Text =
            $"{count} expense{(count == 1 ? "" : "s")} recorded";

        // Calculate budget progress
        if (budget > 0)
        {
            decimal progress = totalSpent / budget;

            DashboardProgressBar.Progress =
                (double)Math.Clamp(progress, 0m, 1m);
        }
        else
        {
            DashboardProgressBar.Progress = 0;
        }

        // Display budget status
        if (budget <= 0)
        {
            BudgetStatusLabel.Text =
                "Set a travel budget on the Budget tab.";
        }
        else if (remaining < 0)
        {
            BudgetStatusLabel.Text =
                "Warning: You are over your budget!";
        }
        else
        {
            BudgetStatusLabel.Text =
                $"You have {remaining:C} left to spend.";
        }

        // Get five most recent expenses
        RecentExpenses.Clear();

        var recent = ExpenseStore.Expenses
            .OrderByDescending(expense => expense.Date)
            .Take(5);

        foreach (var expense in recent)
        {
            RecentExpenses.Add(expense);
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Refresh when returning to Home
        UpdateDashboard();
    }
}

