using Library.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;

namespace Library
{
    public partial class EditBook : Window
    {
        private LibraryContext _context = new LibraryContext();
        private Book _book;
        private readonly MainWindow _mainWindow;

        public EditBook(Book book, MainWindow owner = null)
        {
            InitializeComponent();
            _mainWindow = owner;
            statusCombo.ItemsSource = _context.Statuses.ToList();

            if (book == null)
            {
                _book = new Book();
                DeleteButton.Visibility = Visibility.Collapsed;
                Title = "Добавление книги";
            }
            else
            {
                _book = _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.Genre)
                    .Include(b => b.Status)
                    .FirstOrDefault(b => b.Id == book.Id);

                nameTxt.Text = _book.Name;
                authorTxt.Text = _book.Author?.Name;
                yearTxt.Text = _book.Publicated.Year.ToString();
                genreTxt.Text = _book.Genre?.Name;
                statusCombo.SelectedItem = _context.Statuses.FirstOrDefault(s => s.Id == _book.StatusId);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(nameTxt.Text) || string.IsNullOrEmpty(authorTxt.Text) ||
                string.IsNullOrEmpty(yearTxt.Text) || string.IsNullOrEmpty(genreTxt.Text) ||
                statusCombo.SelectedItem == null)
            {
                MessageBox.Show("Все поля обязательны для заполнения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(yearTxt.Text, out int year))
            {
                MessageBox.Show("Год издания должен быть числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Handle Author
            string authorName = authorTxt.Text.Trim();
            var author = _context.Authors.FirstOrDefault(a => a.Name == authorName);
            if (author == null)
            {
                author = new Author { Name = authorName };
                _context.Authors.Add(author);
                _context.SaveChanges();
            }

            // Handle Genre
            string genreName = genreTxt.Text.Trim();
            var genre = _context.Genres.FirstOrDefault(g => g.Name == genreName);
            if (genre == null)
            {
                genre = new Genre { Name = genreName };
                _context.Genres.Add(genre);
                _context.SaveChanges();
            }

            // Handle Status
            var status = statusCombo.SelectedItem as Status;

            // Update Book
            _book.Name = nameTxt.Text.Trim();
            _book.AuthorId = author.Id;
            _book.GenreId = genre.Id;
            _book.StatusId = status.Id;
            _book.Publicated = new DateTime(year, 1, 1);

            if (_book.Id == 0)
            {
                _context.Books.Add(_book);
            }
            else
            {
                _context.Books.Update(_book);
            }

            _context.SaveChanges();
            DialogResult = true;
            _mainWindow?.RefreshBookList();
            Close();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить эту книгу?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _context.Books.Remove(_book);
                _context.SaveChanges();
                DialogResult = true;
                _mainWindow?.RefreshBookList();
                Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}