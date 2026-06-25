namespace Library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Library!");

            // Створюємо бібліотеку
            Library myLibrary = new Library();

            // Створюємо книжки
            Book book1 = new Book("1984", "George Orwell");
            Book book2 = new Book("The Door into Summer", "Robert Anson Heinlein");
            Book book3 = new Book("Dune", "Frank Herbert");

            Console.WriteLine("--- Adding Book ---");
            myLibrary += book1;
            myLibrary += book2;
            myLibrary += book3;
            myLibrary.ShowLibrary();

            Console.WriteLine("\n--- Availability check ---");
            string searchTitle = "1984";
            if (myLibrary.Contains(searchTitle))
                Console.WriteLine($"Book '{searchTitle}' in the list (index: {myLibrary[searchTitle]}).");
            else
                Console.WriteLine($"Book '{searchTitle}' are apsend.");

            Console.WriteLine("\n--- Deleteng book ---");
            myLibrary -= book2;
            myLibrary.ShowLibrary();

            Console.WriteLine("\n--- Access check by index ---");
            Console.WriteLine($"First book in list: {myLibrary[0]}");
        }
    }

    // Class Book
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public override string ToString() => $"'{Title}' - {Author}";
    }

    // Class Library
    public class Library
    {
        private Book[] booklist;

        public Library()
        {
            booklist = new Book[0]; 
        }

        
        public Book this[int index]
        {
            get
            {
                if (index >= 0 && index < booklist.Length)
                    return booklist[index];
                throw new IndexOutOfRangeException("Index out of list.");
            }
            set
            {
                if (index >= 0 && index < booklist.Length)
                    booklist[index] = value;
                else
                    throw new IndexOutOfRangeException("Index out of list.");
            }
        }

        public int this[string title]
        {
            get
            {
                for (int i = 0; i < booklist.Length; i++)
                {
                    if (booklist[i] != null && booklist[i].Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                    {
                        return i;
                    }
                }
                return -1; 
            }
        }

        public static Library operator +(Library lib, Book book)
        {
            if (book == null) return lib;

            Book[] newBooks = new Book[lib.booklist.Length + 1];
            for (int i = 0; i < lib.booklist.Length; i++)
            {
                newBooks[i] = lib.booklist[i];
            }
            newBooks[newBooks.Length - 1] = book;

            lib.booklist = newBooks;
            return lib;
        }

        public static Library operator -(Library lib, Book book)
        {
            int index = lib[book.Title];
            if (index == -1) return lib; 

            Book[] newBooks = new Book[lib.booklist.Length - 1];
            for (int i = 0, j = 0; i < lib.booklist.Length; i++)
            {
                if (i == index) continue;
                newBooks[j] = lib.booklist[i];
                j++;
            }

            lib.booklist = newBooks;
            return lib;
        }

        public bool Contains(string title)
        {
            return this[title] != -1;
        }

        public void ShowLibrary()
        {
            if (booklist.Length == 0)
            {
                Console.WriteLine("Список порожній.");
                return;
            }

            Console.WriteLine("Список книг:");
            for (int i = 0; i < booklist.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {booklist[i]}");
            }
        }
    }
}
