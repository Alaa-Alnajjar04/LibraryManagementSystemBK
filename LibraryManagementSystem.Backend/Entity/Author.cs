using LibraryManagementSystem.Backend.Models;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Backend.Entity
{
    public class Author
    {
        public int Id { get; set; }

        [MaxLength(50,ErrorMessage ="Er")]
        public string FullName { get; set; }
        public List<Book> Books { get; set; }
    }
}
