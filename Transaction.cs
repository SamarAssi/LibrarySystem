namespace LibrarySystem;
public class Transaction
{
    public int Id { get; set; }
    public string BookTitle { get; set; }
    public string MemberName { get; set; }
    public DateTime BorrowDate { get; set; }
    public Type BorrowType { get; set; }

    public Transaction(
        int id,
        string bookTitle,
        string memberName,
        DateTime borrowDate, 
        Type borrowType
    ) 
    {
        this.Id = id;
        this.BookTitle = bookTitle;
        this.MemberName = memberName;
        this.BorrowDate = borrowDate;
        this.BorrowType = borrowType;
    }
}