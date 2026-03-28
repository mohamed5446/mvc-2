using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lmms.Models
{
    public class Loan
    {
        public int Id {  get; set; }
        public string BorrowerName {  get; set; }
        public  string LoanDate {  get; set; }
        public  string ReturnDate {  get; set; }


        public int BookId {  get; set; }
        public virtual  Book Book { get; set; }
    }
}
