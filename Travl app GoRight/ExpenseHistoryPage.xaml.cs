
using System.Collections.ObjectModel;

namespace Travl_app_GoRight;

public partial class ExpenseHistoryPage : ContentPage
{
    public ObservableCollection<TravelExpense>
        Expenses => ExpenseStore.Expenses;

    public ExpenseHistoryPage()
    {
        InitializeComponent();
        BindingContext = this;
    }
}
