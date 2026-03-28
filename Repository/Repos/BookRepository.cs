using Cms.Data;
using Lmms.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repos
{
    public class BookRepository:BaseRepository<Book>
    {
        public BookRepository(AppDBContext context):base(context) 
        {
        }
        public Book GetBookById(int Id)
        {
            Book? book= _context.Books.Include(b => b.Category).Include(b => b.Author).Include(b=>b.Attachments).FirstOrDefault(b => b.Id == Id);
            if (book != null) return book;
            else return null;
        }
        public IEnumerable<Book>GetBooksWithFilters(string text,int? CategoryId,int pageNumber,int pageSize)
        {
            var query = _context.Books.Include(b=>b.Category).Include(b=>b.Author).Include(b=>b.Attachments).AsQueryable();
            if (!string.IsNullOrEmpty(text))
            {
                query = query.Where(b => b.Title.Contains(text));
            }
            if(CategoryId != null)
            {
                query = query.Where(b => b.CategoryId == CategoryId);
            }
            return query.Skip((pageNumber-1)*pageSize).Take(pageSize).ToList();

        }

    }
}
