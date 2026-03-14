using Cms.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace mvc1.Controllers
{
    public class BookController: Controller
    {
        AppDBContext dbContext=new AppDBContext();
        public IActionResult Index()
        {
            var books = dbContext.Books.Include(b=>b.Author).ToList();
            ViewData["categoriesList"] = dbContext.Categories.ToList();
            TempData["date"] = DateTime.Now.ToShortDateString();
            return View(books);
        }
        public IActionResult Details(int id)
        {
            var book = dbContext.Books.Include(b => b.Author).FirstOrDefault(p => p.Id == id);
            
            return View(book);
        }
    }
}
