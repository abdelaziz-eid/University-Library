namespace projectiti.Models;

public class LibraryDashboard
{
    public int BookCount { get; set; }
    public int StudentCount { get; set; }
    public int LoanCount { get; set; }
    public int OverdueCount { get; set; }
    public List<DashboardLoan> RecentLoans { get; set; } = new();
}

public class DashboardLoan
{
    public string BookTitle { get; set; } = "";
    public string StudentName { get; set; } = "";
    public DateTime CreationDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}
