using LibraryManagementSystem.Backend.Entity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Backend.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }

        [StringLength(10)]
        public string ISBN { get; set; }
        public DateTime PublicationYear { get; set; }

        [ForeignKey("Publisher")]
        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; }
        public string Description { get; set; }

        [ForeignKey("Author")]
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public List<Category> Categories { get; set; }
        public List<BookCopy> BookCopies { get; set; }
        

        //public Book(string bookTitle, string description, int quantity, int remainingQuantity)
        //{
        //    BookTitle = bookTitle;
        //    Description = description;
        //    Quantity = quantity;
        //    RemainingQuantity = remainingQuantity;
        //}
    }
}
