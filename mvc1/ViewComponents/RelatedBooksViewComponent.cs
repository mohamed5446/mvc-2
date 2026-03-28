using Cms.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvc1.Helpers;

namespace mvc1.ViewComponents
{
    public class RelatedBooksViewComponent:ViewComponent
    {
        private readonly AppDBContext dbContext;
        public RelatedBooksViewComponent(AppDBContext dBContext)
        {
            this.dbContext = dBContext;
        }
        
            public async Task<IViewComponentResult>InvokeAsync(int bookId,int category_Id,int authorId,string PublishDate)
            {
            var books = await dbContext.Books.Include(b => b.Author).Include(b => b.Category).Include(b => b.Attachments)
                .Where(b => b.Id != bookId && (b.AuthorId == authorId || b.CategoryId == category_Id || b.PublishYear == PublishDate)).Take(4).ToListAsync();
            var viewModels = books.ToBookVMList();
            return View(viewModels);
            }
            

        }
    }

