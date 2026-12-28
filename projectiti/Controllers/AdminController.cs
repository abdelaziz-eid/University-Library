using Microsoft.AspNetCore.Mvc;
using projectiti.Models;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;

namespace projectiti.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class AdminController : Controller
    {
        Context context = new Context();

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionDescriptor.RouteValues["action"] != "Login" &&
                !HttpContext.Session.GetInt32("UserId").HasValue)
            {
                context.Result = RedirectToAction("Login");
                return;
            }
            base.OnActionExecuting(context);
        }

        public IActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }




        //**************************** login and lo out
        // GET: User/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Admin/Login
        [HttpPost]
       
        public IActionResult Login(string email, string password)
        {
            // Check if the user exists in the database
            var user = context.Admins.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                // Set session data
                HttpContext.Session.SetString("UserName", user.Name);
                HttpContext.Session.SetInt32("UserId", user.Id);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                // Invalid login attempt
                ViewBag.ErrorMessage = "Invalid email or password";
                return View();
            }
        }

        // GET: User/Logout
        [HttpPost]
        public IActionResult Logout()
        {
            // Clear session data
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        //*****************************************
        public IActionResult AvailableBooks()
        {
            var books = context.Books.ToList();

            ViewBag.Books = books;
            return View();
        }





        //**********

        // details book page

        public IActionResult DetailsBookPage(int BookId)
        {

            var book = context.Books.SingleOrDefault(s => s.Id == BookId);

            if(book == null)
            {
                return View("error");
            }
            else
            {
                return View(book);
            }
           

        }







        [HttpPost]
        public IActionResult BorrowBooks(int studentId, List<int> bookIds)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            // إنشاء سجل في جدول Master
            var master = new Master
            {
                AdminId = adminId.Value,
                StudentId = studentId,
                CreationDate = DateTime.Now
            };
            context.Masters.Add(master);
            context.SaveChanges();

            // إنشاء سجلات في جدول Details لكل كتاب مستعار
            foreach (var bookId in bookIds)
            {
                var detail = new Detail
                {
                    MasterId = master.MasterId,
                    BookId = bookId,
                    CreationDate = DateTime.Now
                };
                context.Details.Add(detail);
            }

            context.SaveChanges();
            return RedirectToAction("Index");
        }

        //**********

        //public IActionResult AvailableBooks()
        //{
        //    var availableBooks = context.Books.Where(b => b.AvailableCopies > 0).ToList();
        //    return View(availableBooks);
        //}


        //************


        // Details of book 

        public IActionResult DetailsOneBook(int id)
        {
            if (id <= 0) return View("NotFound");

            Book? book = context.Books.SingleOrDefault(u => u.Id == id);

            if (book == null) return View("NotFound");

            return View(book);
        }

        // /Admin/AddBook
        public IActionResult AddBook()
        {
            return View();
        }
        // /Admin/AddToDB
        [HttpPost]
        public IActionResult AddBookToDB(Book book)
        {
            context.Books.Add(book);

            context.SaveChanges();

            return RedirectToAction("AvailableBooks");
        }

        // /Admin/DeleteBook/5
        [HttpPost]
        public IActionResult DeleteBook(int id)
        {
            Book? book = context.Books.SingleOrDefault(u => u.Id == id);
            if (book == null) return View("NotFound");

            context.Books.Remove(book);
            context.SaveChanges();



            return RedirectToAction("AvailableBooks");
        }

        // /Admin/EditBook/5
        public IActionResult EditBook(int id)
        {
            Book? book = context.Books.SingleOrDefault(u => u.Id == id);
            if (book == null) return View("NotFound");
            return View(book);
        }
        // /User/EditBookInDB/5
        [HttpPost]
        public IActionResult EditBookInDB(int id, Book updatedBook)
        {
            Book? oldbook = context.Books.SingleOrDefault(u => u.Id == id);
            if (oldbook == null) return View("NotFound");

            oldbook.Title = updatedBook.Title;
            oldbook.Author = updatedBook.Author;
            oldbook.Description = updatedBook.Description;
            oldbook.AvailableCopies = updatedBook.AvailableCopies;

            context.SaveChanges();

            return RedirectToAction("AvailableBooks");
        }




        //****************
        //  Students  ****
        //****************

        public IActionResult Students()
        {
            var students = context.Students.ToList();

            ViewBag.Students = students;
            return View();
        }


        // /Admin/AddStudent
        public IActionResult AddStudent()
        {
            return View();
        }

        // /Admin/AddStudentToDB
        [HttpPost]
        public IActionResult AddStudentToDB(Student student)
        {
            context.Students.Add(student);

            context.SaveChanges();

            return RedirectToAction("CheckStudentPage");
        }

        // /Admin/DeleteStudent/5
        [HttpPost]
        public IActionResult DeleteStudent(int id)
        {
            Student? student = context.Students.SingleOrDefault(u => u.Id == id);
            if (student == null) return View("NotFound");

            context.Students.Remove(student);
            context.SaveChanges();



            return RedirectToAction("Students");
        }

        // /Admin/EditBook/5
        public IActionResult EditStudent(int id)
        {
            Student? student = context.Students.SingleOrDefault(u => u.Id == id);
            if (student == null) return View("NotFound");
            return View(student);
        }
        // /User/EditBookInDB/5
        [HttpPost]
        public IActionResult EditStudentInDB(int id, Student updatedStudent)
        {
            Student? oldstudent = context.Students.SingleOrDefault(u => u.Id == id);
            if (oldstudent == null) return View("NotFound");

            oldstudent.Name = updatedStudent.Name;
            oldstudent.Email = updatedStudent.Email;
            oldstudent.CollegeId = updatedStudent.CollegeId;
    

            context.SaveChanges();

            return RedirectToAction("Students");
        }




        //****************
        //****************



        //****************
        //****************
        //  Borrow book  *
        //****************
        //****************
        public IActionResult CheckStudentPage()
        { 
            
            return View();
        }



            [HttpPost]
        public IActionResult CheckStudent(int StudentId)
        {
           
            var student = context.Students.FirstOrDefault(s => s.CollegeId == StudentId);

            if (student != null)
            {
                
                var availableBooks = context.Books.Where(b => b.AvailableCopies>0).ToList();
                ViewBag.AvailableBooks = availableBooks;
                ViewBag.Student = student;
                return View("CheckStudentPage");
            }
            else
            {
               
                ViewBag.ErrorMessage = "This Student NotFounded In Data-base !!";
                return View("CheckStudentPage");
            }
        }


        //*****************
        //*****************




        //*****************
        //*****************
        //  Borrow BOOK ***
        //*****************

        public IActionResult CheckStududentPage()
        {


            
            return View();
        }

        [HttpPost]
        public IActionResult TakeBooks(int studentId, List<int> selectedBooks, DateTime returndate)
        {
            var currentAdminId = HttpContext.Session.GetInt32("UserId");
            if (!currentAdminId.HasValue) return RedirectToAction("Login");
            if (!ModelState.IsValid || returndate.Date < DateTime.Today ||
                !context.Students.Any(s => s.Id == studentId))
                return BadRequest("بيانات الإعارة غير صحيحة.");
          
            if (selectedBooks == null || selectedBooks.Count == 0)
            {
                ViewBag.ErrorMessage = "Please select at least one book to borrow.";
                return RedirectToAction("CheckStudentPage");
            }

            int s = studentId;
            int d = currentAdminId.Value;
            //DateTime t = returndate;


            var master = new Master
            {
                AdminId = d,         
                StudentId = s,      
                CreationDate = DateTime.Now 
            };

            context.Masters.Add(master);
            context.SaveChanges(); 

          
            foreach (var bookId in selectedBooks)
            {
                var book = context.Books.SingleOrDefault(b => b.Id == bookId);
                if (book != null && book.AvailableCopies > 0)
                {
                   
                    var detail = new Detail
                    {
                        MasterId = master.MasterId,  
                        BookId = bookId,            
                        CreationDate = DateTime.Now, 
                        ReturnDate = returndate
                    };
                    context.Details.Add(detail);

                   
                    book.AvailableCopies--;
                }
            }

           
            context.SaveChanges();



            return RedirectToAction("CheckStudentPage");
        }


        public IActionResult DetailsStudentBorrowed (int id)
        {
            var masters = context.Masters.Include(m => m.Admin).Include(m => m.Student).Where(s => s.StudentId == id).ToList();
            var student = context.Students.SingleOrDefault(s => s.Id == id);

            var masterIds = masters.Select(m => m.MasterId).ToList();

            var adminIds = masters.Select(m => m.AdminId).ToList();
            var detaild = context.Details
                       .Where(d => masters.Select(m => m.MasterId).Contains(d.MasterId))
                       .Include(d => d.Book) 
                       .ToList();
            var admins = context.Admins.Where(d => adminIds.Contains(d.Id)).ToList();

            ViewBag.Masters = masters;
            ViewBag.Detaild = detaild;
            ViewBag.Student = student;
            ViewBag.Admins = admins;
            return View();
        }

        public IActionResult DetailsMaster(int id)
        {
            var details = context.Details.Include(d => d.Book).Where(s => s.MasterId == id).ToList();
            ViewBag.Detaild = details;
            return View();
        }

        //*****************
        //*****************

        public IActionResult BorrowedBooks(int? collegeId)
        {
            var query = context.Details
                .Include(d => d.Book)
                .Include(d => d.Master).ThenInclude(m => m.Student)
                .Include(d => d.Master).ThenInclude(m => m.Admin)
                .AsQueryable();
            if (collegeId.HasValue)
                query = query.Where(d => d.Master.Student.CollegeId == collegeId.Value);

            ViewData["CollegeId"] = collegeId;
            ViewData["StudentFound"] = !collegeId.HasValue || context.Students.Any(s => s.CollegeId == collegeId.Value);
            return View(query.OrderByDescending(d => d.CreationDate).ThenByDescending(d => d.DetailId).ToList());
        }

        [HttpPost]
        public IActionResult Search(int StudentId)
        {
            return RedirectToAction("BorrowedBooks", new { collegeId = StudentId });
        }
        // Return book from borrwod to the libelary

        [HttpPost]
        public IActionResult ReturnBook(int detailId)
        {
            var detail = context.Details.SingleOrDefault(f => f.DetailId == detailId);
            if (detail == null) return NotFound();
            var book = context.Books.SingleOrDefault(i => i.Id == detail.BookId);
            if (book == null)
            {
                ViewBag.ErrorMessage = "الكتاب غير موجود.";
                return RedirectToAction("BorrowedBooks");
            }

           
            if (detail != null)
            {
               
                book.AvailableCopies++;

            
                context.Details.Remove(detail);
                context.SaveChanges();
            }
            else
            {
                ViewBag.ErrorMessage = "No Data";
            }

            return RedirectToAction("BorrowedBooks");
        }



    }


}
