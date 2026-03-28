namespace mvc1.View_Models
{
    public class BookDetailsVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public string PublishYear { get; set; }
        public string AuthorName { get; set; }
        public string CategoryName { get; set; }
        public List<string> AttachmentPaths { get; set; } = new List<string>();
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
    }
}
