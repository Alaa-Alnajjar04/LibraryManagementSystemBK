namespace LibraryManagementSystem.Backend.DTO
{
    public class BookDTO
    {
        public string bookTitle { get; set; }
        //public string author { get; set; }
        public string description { get; set; }
        public int quantity { get; set; }
        public int remainingQuantity { get; set; }
    }
}
