using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lmms.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public required string Name { get; set; }
       
        public virtual ICollection<Book>? Books {  get; set; }
    }
}
