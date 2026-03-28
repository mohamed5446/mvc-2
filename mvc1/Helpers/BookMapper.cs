using Lmms.Models;
using mvc1.View_Models;

namespace mvc1.Helpers
{
    public static class BookMapper
    {
        public static BookDetailsVM ToBookVM(this Book book)
        {
            return new BookDetailsVM
            {
                Id = book.Id,
                AttachmentPaths = book.Attachments?.Select(a => a.Path).ToList() ?? new List<string>(),
                AuthorName = book.Author.Name,
                ISBN = book.ISBN,
                CategoryName = book.Category.Name,
                PublishYear = book.PublishYear,
                Title = book.Title,
                AuthorId=book.AuthorId,
                CategoryId=book.CategoryId,
            };
        }
        public static List<BookDetailsVM> ToBookVMList(this IEnumerable<Book> books)
        {
            if(books==null)return new List<BookDetailsVM> { };
            return books.Select(b=>b.ToBookVM()).ToList();
        }
    }
}