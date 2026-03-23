namespace LibrarySystem;
public class StudentMember : Member
{
    public StudentMember(int id, string name, string phone)
    {
        this.Id = id;
        this.Name = name;
        this.Phone = phone;
        this.BorrowedBooks = new Book[3];
        this.BorrowIndex = 0;
    }
    public override int GetMaxBorrowLimit() => 3;
}
