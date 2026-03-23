namespace LibrarySystem;
public class TeacherMember : Member
{
    public TeacherMember(int id, string name, string phone)
    {
        this.Id = id;
        this.Name = name;
        this.Phone = phone;
        this.BorrowedBooks = new Book[5];
        this.BorrowIndex = 0;
    }
    public override int GetMaxBorrowLimit() => 5;
}