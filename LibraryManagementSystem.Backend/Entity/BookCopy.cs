using LibraryManagementSystem.Backend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Backend.Entity
{
    public class BookCopy
    {
        public int Id { get; set; }

        [MinLength(0)]
        [Range(0,100)]
        public int CopyNumber { get; set; }
        public bool Available { get; set; }

        [ForeignKey("Book")]
        public int BookId { get; set; }
        public Book Book { get; set; }
        public List<Borrow> Borrows { get; set; }
    }
}
