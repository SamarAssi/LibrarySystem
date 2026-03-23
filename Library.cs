namespace LibrarySystem;
public class Library : IFineCalculator
{
    public Book[] Books { get; set; }
    public Member[] Members { get; set; }
    public Transaction[] Transactions { get; set; }

    public static int TotalBorrowedBooks { get; set; }

    private int booksCount;
    private int membersCount;
    private int transactionsCount;

    public Library(int bookCapacity, int memberCapacity, int transactionCapacity)
    {
        this.Books = new Book[bookCapacity];
        this.Members = new Member[memberCapacity];
        this.Transactions = new Transaction[transactionCapacity];

        booksCount = 0;
        membersCount = 0;
        transactionsCount = 0;
    }
    private bool IsFullOfBooks() => Books.Length == booksCount;
    private bool IsFullOfMembers() => Members.Length == membersCount;
    private bool IsFullOfTransactions() => Transactions.Length == transactionsCount;

    private void AddTransaction(Book book, Member member, Type type) 
    {
        Transaction transaction = new Transaction(
            id: transactionsCount + 1,
            bookTitle: book.Title,
            memberName: member.Name,
            borrowDate: DateTime.Now,
            borrowType: type
        );

        if (IsFullOfTransactions()) 
        {
            Console.WriteLine("The library is full of transactions.");
            return;
        }

        Transactions[transactionsCount++] = transaction;
    }
    public void AddBook(Book book)
    {
        if (IsFullOfBooks())
        {
            Console.WriteLine("The library is full of books.");
            return;
        }

        if (Books.Contains(book))
        {
            Console.WriteLine("The book already exists.");
            return;
        }
        
        Books[booksCount++] = book;
    }

    public void AddMember(Member member)
    {
        if (IsFullOfMembers()) 
        {
            Console.WriteLine("The library is full of members.");
            return;
        }

        if (Members.Contains(member)) 
        {
            Console.WriteLine("The member already exists.");
            return;
        }

        Members[membersCount++] = member;
    }

    public void BorrowBook(int memberId, int bookId)
    {
        int indexBookId = Array.FindIndex(Books, 0, booksCount, book => book.Id == bookId);
        int indexMemberId = Array.FindIndex(Members, 0, membersCount, member => member.Id == memberId);

        Book book = Books[indexBookId];
        Member member = Members[indexMemberId];

        member.BorrowBook(book);

        for (int i = transactionsCount - 1; i >= 0; i--) 
        {
            if (Transactions[i].BookTitle == Books[indexBookId].Title)
            {
                if (Transactions[i].BorrowType == Type.Return) 
                {
                    AddTransaction(book, member, Type.Borrow);
                    return;
                } else
                {
                    return;
                }
            }
        }

        AddTransaction(book, member, Type.Borrow);
    }

    public void ReturnBook(int memberId, int bookId, int daysLate) 
    {
        int indexBookId = Array.FindIndex(Books, 0, booksCount, book => book.Id == bookId);
        int indexMemberId = Array.FindIndex(Members, 0, membersCount, member => member.Id == memberId);
        
        Book book = Books[indexBookId];
        Member member = Members[indexMemberId];

        if (!member.BorrowedBooks.Contains(book)) 
        {
            Console.WriteLine("You did not borrow this book.");
            return;
        }

        member.ReturnBook(book);

        if (daysLate == 0) 
        {
            Console.WriteLine("There is no late days.");
        } else 
        {
            Console.WriteLine($"The late fee is {CalculateFine(daysLate)} dollars.");
        }

        AddTransaction(book, member, Type.Return);
    }

    public void PrintTransactions()
    {
        if (transactionsCount == 0) 
        {
            Console.WriteLine("There are no transactions to display.");
            return;
        }

        Console.WriteLine("===== Transactions Details =====");

        for (int i = 0; i < transactionsCount; i++)
        {
            Console.WriteLine($"Id: {Transactions[i].Id}");
            Console.WriteLine($"Book Title: {Transactions[i].BookTitle}");
            Console.WriteLine($"Member Name: {Transactions[i].MemberName}");
            Console.WriteLine($"Date: {Transactions[i].BorrowDate}");
            Console.WriteLine($"Borrow Type: {Transactions[i].BorrowType}");
        }
    }

    public double CalculateFine(int daysLate) => daysLate * 2.0;
}