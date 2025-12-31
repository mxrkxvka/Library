using System;

namespace Library.Model
{
    public class Status
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public override string ToString()
        {
            return Name ?? string.Empty;
        }
    }

    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public DateTime Publicated { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; }
        public int StatusId { get; set; }
        public Status Status { get; set; }
    }
}