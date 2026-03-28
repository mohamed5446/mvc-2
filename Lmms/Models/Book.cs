using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lmms.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title {  get; set; }
        public  string ISBN {  get; set; }
        public  string PublishYear {  get; set; }
    

        public int CategoryId {  get; set; }
        public  Category Category { get; set; }
        public int AuthorId {  get; set; }
        public  Author Author { get; set; }
        public  ICollection<Loan>?Loans { get; set; }
        public  ICollection<BookAttachment>? Attachments { get; set; }


    }
}
