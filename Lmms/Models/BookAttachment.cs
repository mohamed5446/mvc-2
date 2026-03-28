using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lmms.Models
{
    public class BookAttachment
    {
        public int Id {  get; set; }
        public string Path {  get; set; }
        public int BookId {  get; set; }
        public Book Book { get; set; }
    }
}
