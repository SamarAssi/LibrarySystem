namespace LibrarySystem;
public abstract class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public Book[] BorrowedBooks { get; set; } = new Book[0];
    public int BorrowIndex { get; set; }

    public void BorrowBook(Book book)
    {
        if (BorrowIndex < GetMaxBorrowLimit())
        {
            if (BorrowedBooks.Contains(book))
            {
                Console.WriteLine("You have already borrowed this book.");
            } else
            {
                if (book.IsBorrowed) 
                {
                    Console.WriteLine("Sorry! This book is borrowed right now.");
                    return;
                }

                BorrowedBooks[BorrowIndex] = book;
                BorrowIndex++;
                book.IsBorrowed = true;
                Library.TotalBorrowedBooks++;
            }
        } else
        {
            Console.WriteLine("You have reached your borrow limit.");
        }
    }
    public void ReturnBook(Book book)
    {
        BorrowedBooks = DeleteBook(book);
        BorrowIndex--;
        book.IsBorrowed = false;
        Library.TotalBorrowedBooks--;
    }
    
    private Book[] DeleteBook(Book book)
    {
        int index;
        for (index = 0; index < BorrowIndex; index++) 
        {
            if (BorrowedBooks[index].Id == book.Id) {
                break;
            }
        }

        Book[] newArray = new Book[BorrowedBooks.Length];

        for (int i = 0, j = 0; i < BorrowedBooks.Length; i++)
        {
            if (i == index) continue;

            newArray[j++] = BorrowedBooks[i];
        }

        return newArray;
    }
    public abstract int GetMaxBorrowLimit();
    
    public static bool operator >(Member member1, Member member2) => member1.BorrowIndex > member2.BorrowIndex;
    public static bool operator <(Member member1, Member member2) => member1.BorrowIndex < member2.BorrowIndex;
    public static int operator +(Member member1, Member member2) => member1.BorrowIndex + member2.BorrowIndex;
    
}