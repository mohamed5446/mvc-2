using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Lmms.View_Models
{
    public class AddBookVM
    {
        public string Title { get; set; }
        public int CategoryId {  get; set; }
        public int AuthorId { get; set;}
        public string ISBN {  get; set; }
        public string Year {  get; set; }
        [Display(Name = "Select Product Image")]
        [Required(ErrorMessage = "Must Add At least 2 images")]
        public IFormFileCollection Attachment { get; set; }
        public List<string> ImagePaths { get; set; } = new();
    }
}
