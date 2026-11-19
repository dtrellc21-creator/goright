
namespace Travl_app_GoRight;

public class TravelExpense
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = "";

    public decimal Amount { get; set; }

    public string Category { get; set; } = "";

    public DateTime Date { get; set; } = DateTime.Today;

    public string Notes { get; set; } = "";
}
