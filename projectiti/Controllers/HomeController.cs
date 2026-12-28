using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projectiti.Models;

namespace projectiti.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

       

        //*****************
      
        public IActionResult Index()
        {
            if (!HttpContext.Session.GetInt32("UserId").HasValue)
                return View();

            try
            {
                using var db = new Context();
                var today = DateTime.Today;
                var dashboard = new LibraryDashboard
                {
                    BookCount = db.Books.Count(),
                    StudentCount = db.Students.Count(),
                    LoanCount = db.Details.Count(),
                    OverdueCount = db.Details.Count(d => d.ReturnDate < today),
                    RecentLoans = db.Details.OrderByDescending(d => d.CreationDate)
                        .ThenByDescending(d => d.DetailId).Take(5)
                        .Select(d => new DashboardLoan
                        {
                            BookTitle = d.Book.Title,
                            StudentName = d.Master.Student.Name,
                            CreationDate = d.CreationDate,
                            ReturnDate = d.ReturnDate
                        }).ToList()
                };
                return View(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not load library dashboard");
                ViewData["DashboardError"] = true;
                return View();
            }
        }

        

        //***************

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
