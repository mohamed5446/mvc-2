using Cms.Data;
using Lmms.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mvc1.Helpers;
using mvc1.View_Models;
using Repository.Repos;
using System.IO;

namespace mvc1.Controllers
{
    public class BookController : Controller
    {
        //AppDBContext dbContext = new AppDBContext();
        private readonly BookRepository _booksRepo;
        private readonly CategoryRepository _catsRepo;
        private readonly AuthorRepository _authorRepo;
        private readonly AttachmentsRepository _attachmentsRepo;
        public BookController(BookRepository repo, BookRepository booksRepo, CategoryRepository catsRepo, AuthorRepository authorRepo, AttachmentsRepository attachmentsRepo)
        {
            _booksRepo = booksRepo;
            _catsRepo = catsRepo;
            _authorRepo = authorRepo;
            _attachmentsRepo = attachmentsRepo;
        }

        public IActionResult Index(string text,int? catId,int page=1)
        {
            //var books = dbContext.Books
            //    .Include(b => b.Author)
            //    .Include(b => b.Category)
            //    .Include(b => b.Attachments)
            //    .ToList();
            int pageSize = 5;
            var booksWithFilters = _booksRepo.GetBooksWithFilters(text, catId, page, pageSize);
            var ViewModels = booksWithFilters.ToBookVMList();
            //var viewModels = books.Select(b => new mvc1.View_Models.BookDetailsVM
            //{
            //    Id = b.Id,
            //    Title = b.Title,
            //    ISBN = b.ISBN,
            //    PublishYear = b.PublishYear.ToString(),
            //    AuthorName = b.Author?.Name,
            //    CategoryName = b.Category?.Name,
            //    AttachmentPaths = b.Attachments.Select(a => a.Path).ToList()
            //}).ToList();
            ViewData["categoriesList"] = _catsRepo.GetAll();


            TempData["date"] = DateTime.Now.ToShortDateString();

            return View(ViewModels);
        }

        public IActionResult Details(int id)
        {
            //var book = dbContext.Books
            //    .Include(b => b.Author)
            //    .Include(b => b.Category)
            //    .Include(b => b.Attachments)
            //    .FirstOrDefault(p => p.Id == id);

            Book? book = _booksRepo.GetBookById(id);
            if (book == null) return NotFound();

          var viewModel=book.ToBookVM();
            //var viewModel = new BookDetailsVM
            //{
            //    Id = book.Id,
            //    Title = book.Title,
            //    ISBN = book.ISBN,
            //    PublishYear = book.PublishYear,
            //    AuthorName = book.Author?.Name,
            //    CategoryName = book.Category?.Name,
            //    AttachmentPaths = book.Attachments.Select(a => a.Path).ToList()
            //};

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Add()
        {
            //ViewData["categoriesList"] = dbContext.Categories.ToList();
            //ViewData["authorsList"] = dbContext.Authors.ToList();
            ViewData["categoriesList"] = _catsRepo.GetAll();
            ViewData["authorsList"] = _authorRepo.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult Add(AddBookVM viewModel)
        {
            if (ModelState.IsValid)
            {
                if (viewModel.ImagePaths == null) viewModel.ImagePaths = new List<string>();

                if (viewModel.Attachment != null && viewModel.Attachment.Count > 0)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "BookAttachments");

                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    foreach (var file in viewModel.Attachment)
                    {
                        string uniquFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                        string UploadPath = Path.Combine(uploadsFolder, uniquFileName);

                        using (var fileStream = new FileStream(UploadPath, FileMode.Create))
                        {
                            file.CopyTo(fileStream);
                        }

                        viewModel.ImagePaths.Add(Path.Combine("images", "BookAttachments", uniquFileName));
                    }
                }

                Book book = new Book
                {
                    AuthorId = viewModel.AuthorId,
                    CategoryId = viewModel.CategoryId,
                    ISBN = viewModel.ISBN,
                    Title = viewModel.Title,
                    PublishYear = viewModel.Year,
                    Attachments = viewModel.ImagePaths.Select(img => new BookAttachment { Path = img }).ToList()
                };

                _booksRepo.Insert(book);
                ViewData["categoriesList"] = _catsRepo.GetAll();
                ViewData["authorsList"] = _authorRepo.GetAll();
                //dbContext.Books.Add(book);
                //dbContext.SaveChanges();

                return RedirectToAction("Index");
            }
            else
            {
                //ViewData["categoriesList"] = dbContext.Categories.ToList();
                //ViewData["authorsList"] = dbContext.Authors.ToList();
                return View(viewModel);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            //var book = dbContext.Books.Include(b => b.Attachments).FirstOrDefault(b => b.Id == id);
            Book? book=_booksRepo.GetBookById(id);
            if (book == null) return NotFound();
            AddBookVM addBookVM= new AddBookVM()
            {
                AuthorId=book.AuthorId,
                CategoryId=book.CategoryId,
                ImagePaths = book.Attachments.Select(a => a.Path).ToList(),
                Title =book.Title,
                ISBN=book.ISBN,
                Year=book.PublishYear
            };

            //ViewData["authorsList"] = dbContext.Authors.ToList();
            //ViewData["categoriesList"] = dbContext.Categories.ToList();
            ViewData["categoriesList"] = _catsRepo.GetAll();
            ViewData["authorsList"] = _authorRepo.GetAll();
            return View(addBookVM);

        }

        [HttpPost]
        public IActionResult Edit(int id, AddBookVM newBook) 
        {
            var oldBook = _booksRepo.GetBookById(id);    
            //var oldBook = dbContext.Books.Include(b => b.Attachments).FirstOrDefault(b => b.Id == id);
            if (oldBook == null) return NotFound();

            oldBook.Title = newBook.Title;
            oldBook.ISBN = newBook.ISBN;
            oldBook.PublishYear = newBook.Year; 
            oldBook.CategoryId = newBook.CategoryId;
            oldBook.AuthorId = newBook.AuthorId;

            if (newBook.Attachment != null && newBook.Attachment.Count > 0)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                foreach (var oldFile in oldBook.Attachments)
                {
                    string oldFilePath = Path.Combine(uploadsFolder, oldFile.Path);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }


                //dbContext.Attachments.RemoveRange(oldBook.Attachments);
                _attachmentsRepo.RemoveRange(oldBook.Attachments);
                oldBook.Attachments.Clear();

                string targetFolder = Path.Combine(uploadsFolder, "images", "BookAttachments");
                if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);

                foreach (var file in newBook.Attachment)
                {
                    string uniquFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                    string UploadPath = Path.Combine(targetFolder, uniquFileName);

                    using (var fileStream = new FileStream(UploadPath, FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }

                    oldBook.Attachments.Add(new BookAttachment
                    {
                        Path = Path.Combine("images", "BookAttachments", uniquFileName)
                    });
                }
            }

            //dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost] 
        public IActionResult Delete(int id)
        {
            Book book=_booksRepo.Get(id);
            //var book = dbContext.Books.Include(b => b.Attachments).FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();

            if (book.Attachments != null)
            {
                string rootFolder = Directory.GetCurrentDirectory();
                foreach (var attachment in book.Attachments)
                {
                    string filePath = Path.Combine(rootFolder, "wwwroot", attachment.Path);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
            }
            _booksRepo.Delete(id);
            //dbContext.Books.Remove(book);
            //dbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}