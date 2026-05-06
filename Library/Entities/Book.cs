namespace Library.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int Year { get; set; }
        public int CountAvailable { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; }

        public List<Loan> Loans { get; set; }
    }
}