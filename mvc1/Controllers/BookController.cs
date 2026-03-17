using Cms.Data;
using Lmms.Models;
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
        [HttpGet]
        public IActionResult Add()
        {
            ViewData["categoriesList"] = dbContext.Categories.ToList();
            ViewData["authorsList"] = dbContext.Authors.ToList(); 
            return View();
        }

        [HttpPost]
        public IActionResult Add(Book book)
        {
            dbContext.Books.Add(book);
            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
        [HttpGet]
       
        public IActionResult Edit(int id)
        {
            var book = dbContext.Books.Find(id);
            if (book == null) return NotFound();

            ViewData["authorsList"] = dbContext.Authors.ToList();
            ViewData["categoriesList"] = dbContext.Categories.ToList();

            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(int id, Book newBook)
        {
            var oldBook = dbContext.Books.Find(id);
            if (oldBook == null) return NotFound();

            oldBook.Title = newBook.Title;
            oldBook.ISBN = newBook.ISBN;
            oldBook.PublishYear = newBook.PublishYear;
            oldBook.CategoryId = newBook.CategoryId;                
            oldBook.AuthorId = newBook.AuthorId;

            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var book = dbContext.Books.Find(id);
            if (book == null) return NotFound();
            dbContext.Books.Remove(book);
            dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
