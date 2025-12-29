using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Backend.Entity
{
    public class Member
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string FullName { get; set; }

        [EmailAddress]
        public string Email { get; set; }
        public List<Borrow> Borrows { get; set; }
    }
}
