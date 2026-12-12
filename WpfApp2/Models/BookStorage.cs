namespace WpfApp2.Models
{
    internal static class BookStorage
    {
        public static List<Book> Books { get; } = new List<Book>
        {
            new Book("Капитанская дочка", "А. С. Пушкин"),
            new Book("Ревизор", "Н. В. Гоголь"),
            new Book("Отцы и дети", "И. С. Тургенев")
        };

        public static void AddBook(string title, string author)
        {
            Books.Add(new Book(title, author));
        }

        public static void EditBook(Book book, string title, string author)
        {
            book.Title = title;
            book.Author = author;
        }
    }
}
