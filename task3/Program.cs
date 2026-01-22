namespace task3
{

    internal class Program
    {


        class Book
        {
            public string Title;
            public string Author;
            public int ISBN;
            public bool Available;

            public Book(string title, string author, int isbn, bool available)
            {
                Title = title;
                Author = author;
                ISBN = isbn;
                Available = available;
            }
        }

        class Library
        {
            public List<Book> Books;

            public Library(List<Book> books)
            {
                Books = books;
            }

            // Return ISBN based on book title

            public int ReturnIsbn(string title)
            {
                foreach (var book in Books)
                {
                    if (book.Title == title)
                    {
                        return book.ISBN;
                    }
                }
                return -1;
            }
            // Add a new book to the library
            public void AddBook(Book newBook)
            {
                Books.Add(newBook);
            }

            // search for a book by title
            public Book SearchBook(string title)
            {
                foreach (var book in Books)
                {
                    if (book.Title == title)
                        return book;
                }
                return null;
            }

            // Borrow a book by ISBN
            public bool BorrowBook(int isbn)
            {
                foreach (var book in Books)
                {
                    if (book.ISBN == isbn && book.Available)
                    {
                        book.Available = false;
                        return true;
                    }
                }
                return false;
            }

            // Return a book by ISBN
            public bool ReturnBook(int isbn)
            {
                foreach (var book in Books)
                {
                    if (book.ISBN == isbn && !book.Available)
                    {
                        book.Available = true;
                        return true;
                    }
                }
                return false;
            }

            static void Main(string[] args)
            {
                Book book1 = new Book("Rich", "Robert Kiosaki", 123456789, true);
                Book book2 = new Book(" Gatsby", "F. Scott Fitzgerald", 192837465, true);
                Book book3 = new Book("Power", "Robert G", 987654321, false);
                Book book4 = new Book("Tecknology", "anna Melawy", 564738291, true);

                List<Book> books = new List<Book> { book1, book2, book3, book4 };
                Library library = new Library(books);

                //you can coby the book titles from the above list to test the search, borrow, and return functionalities
                // Search for a book by get title from user

                Console.WriteLine("Enter book name");
                string bookn1 = Console.ReadLine();
                Book searchResult = library.SearchBook(bookn1);
                if (searchResult != null)
                {
                    Console.WriteLine($"Found book: {searchResult.Title} by {searchResult.Author}");
                }
                else
                {
                    Console.WriteLine("Book not found.");
                }

                // Borrow a book by get titele from user 

                Console.WriteLine("Enter book name to borrow :");
                string bookn2 = Console.ReadLine();
                int bisbn = library.ReturnIsbn(bookn2);
                if (bisbn == -1)
                {
                    Console.WriteLine("Book not found.");
                    
                }

                else
                {
                    bool borrowResult = library.BorrowBook(bisbn);
                    Console.WriteLine(borrowResult ? "Book borrowed successfully." : "Book is not available.");
                }

                // Return a book by get title from user
                Console.WriteLine("Enter book to return :");
                string rbookn = Console.ReadLine();
                int rbisbn = library.ReturnIsbn(rbookn);
                if (rbisbn == -1)
                    {
                    Console.WriteLine("return dose not succes.");
                }
                else
                {
                    bool returnResult = library.ReturnBook(rbisbn);
                    Console.WriteLine(returnResult ? "Book returned successfully." : "Book was not borrowed.");
                }

            }
        }
    }
}