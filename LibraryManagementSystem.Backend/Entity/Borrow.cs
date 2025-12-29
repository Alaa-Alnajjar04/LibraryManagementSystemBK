using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Backend.Entity
{
    public class Borrow
    {
        public int Id { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        [ForeignKey("Member")]
        public int MemberId { get; set; }
        public Member Member { get; set; }

        [ForeignKey("BookCopy")]
        public int BookCopyId { get; set; }
        public BookCopy BookCopy { get; set; }
    }
}
