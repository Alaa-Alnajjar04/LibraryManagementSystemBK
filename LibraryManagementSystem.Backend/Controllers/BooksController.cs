using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Backend.Models;
using LibraryManagementSystem.Backend.DTO;
using LibraryManagementSystem.Backend.Data;

namespace LibraryManagementSystem.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet("GetAllAvailableBooks")]
        public List<Book> GetAllAvailableBooks()
        {
            var books = _context.Books.ToList();
            return books;
        }

        [HttpGet("CheckBookAvailability/{id}")]
        public IActionResult CheckBookAvailability(int id)
        {
            var book = _context.BookCopys.Find(id);

            if (book.Available)
            {
                return Ok($"Book with id: {id}\n\n*Is available*\n\nThe title: {book.BookTitle}\nThe available quantity: {book.RemainingQuantity}");
            }
            else if (book != null && book.RemainingQuantity < 1)
            {
                return Ok($"Book with id: {id}\n\n*Is not available*\n\nThe title: {book.BookTitle}\nThe available quantity: {book.RemainingQuantity}");
            }
            else
            {
                return NotFound($"The book with id: {id}\n\n*Does not exist in the library*");
            }
        }

        //[HttpGet("BorrowaBook/{id}")]
        //public IActionResult BorrowBook(int id)
        //{
        //    var borrowBook = _context.Books.Find(id);

        //    if (borrowBook != null && borrowBook.RemainingQuantity > 0)
        //    {
        //        borrowBook.RemainingQuantity--;
        //        _context.SaveChanges();
        //        return Ok($"The book titled: {borrowBook.BookTitle}\n\n*Has been successfully borrowed*");
        //    }
        //    else if (borrowBook != null && borrowBook.RemainingQuantity < 1)
        //    {
        //        return Ok($"The book titled: {borrowBook.BookTitle}\n\n*cannot be borrowed as all copies are currently borrowed*");
        //    }
        //    else
        //    {
        //        return NotFound($"The book with id: {id}\n\n*Does not exist in the library*");
        //    }
        //}

        //[HttpGet("ReturnBooks/{id}")]
        //public IActionResult ReturnBook(int id)
        //{
        //    var returnBook = _context.Books.Find(id);

        //    if (returnBook != null && returnBook.RemainingQuantity < returnBook.Quantity)
        //    {
        //        returnBook.RemainingQuantity++;
        //        _context.SaveChanges();
        //        return Ok(($"The book titled: {returnBook.BookTitle}\n\n*Has been successfully returned*"));
        //    }
        //    else if (returnBook != null && returnBook.RemainingQuantity >= returnBook.Quantity)
        //    {
        //        return Ok($"The book titled: {returnBook.BookTitle}\n\n*All copies of this book are available*\n**A book that does not belong to the library cannot be returned**");
        //    }
        //    else
        //    {
        //        return NotFound($"The book with id: {id}\n\n*Does not exist in the library*");
        //    }
        //}

        //[HttpPut("UpdateBooks/{id}")]
        //public IActionResult UpdateBooks(int id, [FromBody] BookDTO UpdatebookDTO)
        //{
        //    var updateBook = _context.Books.Find(id);

        //    if ((updateBook != null) && (UpdatebookDTO.quantity >= 0 && UpdatebookDTO.remainingQuantity >= 0))
        //    {
        //        updateBook.BookTitle = UpdatebookDTO.bookTitle;
        //        updateBook.Description = UpdatebookDTO.description;
        //        updateBook.Quantity = UpdatebookDTO.quantity;
        //        updateBook.RemainingQuantity = UpdatebookDTO.remainingQuantity;

        //        _context.Books.Update(updateBook);
        //        _context.SaveChanges();
        //        return Ok("*Book information has been updated*");
        //    }
        //    else if (updateBook != null && (UpdatebookDTO.quantity < 0 || UpdatebookDTO.remainingQuantity < 0))
        //    {
        //        return BadRequest("A negative value cannot be entered for the book quantity or the remaining quantity");
        //    }
        //    else
        //    {
        //        return NotFound($"The book with id: {id}\n\n*Does not exist in the library*");
        //    }
        //}

        //[HttpPost("AddBook")]

        //public IActionResult AddBook([FromBody] BookDTO bookDTO)
        //{

        //    var addBook = new Book
        //    (
        //        bookDTO.bookTitle,
        //        bookDTO.description,
        //        bookDTO.quantity,
        //        bookDTO.remainingQuantity
        //    );
        //    if (bookDTO.quantity >= 0 && bookDTO.remainingQuantity >= 0)
        //    {
        //        _context.Books.Add(addBook);
        //        _context.SaveChanges();
        //        return Ok($"A new book has been added with the title: {addBook.BookTitle}");
        //    }
        //    else
        //        return BadRequest("A negative value cannot be entered for the book quantity or the remaining quantity");
        //}

        //[HttpDelete("DeleteBook/{id}")]
        //public IActionResult DeleteBooks(int id)
        //{
        //    var deleteBook = _context.Books.Find(id);

        //    if (deleteBook != null)
        //    {
        //        _context.Books.Remove(deleteBook);
        //        _context.SaveChanges();
        //        return Ok($"The book has been deleted: {deleteBook.BookTitle}");
        //    }
        //    else
        //    {
        //        return NotFound($"The book with id: {id}\n\n*Does not exist in the library*");
        //    }
        //}
    }
    }