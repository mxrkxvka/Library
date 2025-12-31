using Library.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Library
{
    public partial class MainWindow : Window
    {
        private LibraryContext _context = new LibraryContext();
        private ObservableCollection<Book> _books = new ObservableCollection<Book>();
        private ResourceDictionary lightTheme;
        private ResourceDictionary darkTheme;

        public MainWindow()
        {
            InitializeComponent();

            lightTheme = new ResourceDictionary();
            darkTheme = new ResourceDictionary();

            AddLightThemeStyles(lightTheme);
            AddDarkThemeStyles(darkTheme);
            ApplyTheme(lightTheme);

            booksGrid.ItemsSource = _books;
            LoadBooks();
            LoadStatuses();
        }

        private void LoadStatuses()
        {
            var statuses = _context.Statuses.ToList();
            statuses.Insert(0, new Status { Id = 0, Name = "Все" });
            statusFilter.ItemsSource = statuses;
            statusFilter.SelectedIndex = 0;
        }

        private void LoadBooks(string nameFilterStr = null, string authorFilterStr = null, int? year = null, int? statusId = null)
        {
            _books.Clear();
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Include(b => b.Status)
                .AsQueryable();

            if (!string.IsNullOrEmpty(nameFilterStr))
                query = query.Where(b => b.Name.Contains(nameFilterStr));

            if (!string.IsNullOrEmpty(authorFilterStr))
                query = query.Where(b => b.Author.Name.Contains(authorFilterStr));

            if (year.HasValue)
                query = query.Where(b => b.Publicated.Year == year.Value);

            if (statusId.HasValue && statusId.Value != 0)
                query = query.Where(b => b.StatusId == statusId.Value);

            foreach (var book in query.ToList())
            {
                _books.Add(book);
            }
        }

        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            string name = nameFilter.Text;
            string author = authorFilter.Text;
            int? year = int.TryParse(yearFilter.Text, out int y) ? (int?)y : null;
            var selectedStatus = statusFilter.SelectedItem as Status;
            int? statusId = null;
            if (selectedStatus != null && selectedStatus.Id > 0)
            {
                statusId = selectedStatus.Id;
            }
            LoadBooks(name, author, year, statusId);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EditBook(null, this);
            editWindow.ShowDialog();
        }

        private void booksGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (booksGrid.SelectedItem is Book selectedBook)
            {
                var editWindow = new EditBook(selectedBook, this);
                editWindow.ShowDialog();
            }
        }

        public void RefreshBookList()
        {
            _books.Clear();

            var freshBooks = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Include(b => b.Status)
                .OrderBy(b => b.Name)
                .ToList();

            foreach (var book in freshBooks)
            {
                _books.Add(book);
            }
        }

        private void ThemeRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (LightThemeRadio.IsChecked == true)
            {
                ApplyTheme(lightTheme);
            }
            else if (DarkThemeRadio.IsChecked == true)
            {
                ApplyTheme(darkTheme);
            }
        }

        private void ApplyTheme(ResourceDictionary newTheme)
        {
            if (newTheme == null) return;
            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(newTheme);
        }

        private void AddLightThemeStyles(ResourceDictionary dict)
        {
            dict.Add("WindowBackground", new SolidColorBrush(Color.FromRgb(255, 255, 255)));
            dict.Add("ControlBackground", new SolidColorBrush(Color.FromRgb(255, 255, 255)));
            dict.Add("TextForeground", new SolidColorBrush(Color.FromRgb(51, 51, 51)));
            dict.Add("HeaderBackground", new SolidColorBrush(Color.FromRgb(245, 245, 245)));
            dict.Add("HeaderForeground", new SolidColorBrush(Color.FromRgb(51, 51, 51)));
            dict.Add("ButtonBackground", new SolidColorBrush(Color.FromRgb(0, 120, 212)));
            dict.Add("ButtonForeground", Brushes.White);
            dict.Add("BorderBrush", new SolidColorBrush(Color.FromRgb(204, 204, 204)));
            dict.Add("AlternatingRow", new SolidColorBrush(Color.FromRgb(249, 249, 249)));
            dict.Add("SelectedRow", new SolidColorBrush(Color.FromRgb(0, 120, 212)));

            AddCommonStyles(dict);
        }

        private void AddDarkThemeStyles(ResourceDictionary dict)
        {
            dict.Add("WindowBackground", new SolidColorBrush(Color.FromRgb(14, 14, 14)));
            dict.Add("ControlBackground", new SolidColorBrush(Color.FromRgb(30, 30, 30)));
            dict.Add("TextForeground", new SolidColorBrush(Color.FromRgb(224, 224, 224)));
            dict.Add("HeaderBackground", new SolidColorBrush(Color.FromRgb(42, 42, 42)));
            dict.Add("HeaderForeground", Brushes.White);
            dict.Add("ButtonBackground", new SolidColorBrush(Color.FromRgb(45, 45, 45)));
            dict.Add("ButtonForeground", Brushes.White);
            dict.Add("BorderBrush", new SolidColorBrush(Color.FromRgb(68, 68, 68)));
            dict.Add("AlternatingRow", new SolidColorBrush(Color.FromRgb(37, 37, 37)));
            dict.Add("SelectedRow", new SolidColorBrush(Color.FromRgb(58, 95, 143)));

            AddCommonStyles(dict);
        }

        private void AddCommonStyles(ResourceDictionary dict)
        {
            // Общие стили для обеих тем
            dict.Add(typeof(Window), new Style(typeof(Window))
            {
                Setters = { new Setter(Window.BackgroundProperty, dict["WindowBackground"]), new Setter(Window.ForegroundProperty, dict["TextForeground"]) }
            });

            dict.Add(typeof(TextBox), new Style(typeof(TextBox))
            {
                Setters =
        {
            new Setter(Control.BackgroundProperty, dict["ControlBackground"]),
            new Setter(Control.ForegroundProperty, dict["TextForeground"]),
            new Setter(Control.BorderBrushProperty, dict["BorderBrush"]),
            new Setter(Control.PaddingProperty, new Thickness(4,4,4,4))
        }
            });

            dict.Add(typeof(ComboBox), new Style(typeof(ComboBox))
            {
                Setters =
        {
            new Setter(Control.BackgroundProperty, dict["ControlBackground"]),
            new Setter(Control.ForegroundProperty, dict["TextForeground"]),
            new Setter(Control.BorderBrushProperty, dict["BorderBrush"])
        }
            });

            dict.Add(typeof(Button), new Style(typeof(Button))
            {
                Setters =
        {
            new Setter(Control.BackgroundProperty, dict["ButtonBackground"]),
            new Setter(Control.ForegroundProperty, dict["ButtonForeground"]),
            new Setter(Control.BorderBrushProperty, dict["BorderBrush"]),
            new Setter(Control.PaddingProperty, new Thickness(12,6,12,6)),
            new Setter(Control.MarginProperty, new Thickness(5,5,5,5))
        }
            });

            dict.Add(typeof(Label), new Style(typeof(Label))
            {
                Setters = { new Setter(Control.ForegroundProperty, dict["TextForeground"]) }
            });

            dict.Add(typeof(DataGrid), new Style(typeof(DataGrid))
            {
                Setters =
        {
            new Setter(Control.BackgroundProperty, dict["ControlBackground"]),
            new Setter(Control.ForegroundProperty, dict["TextForeground"]),
            new Setter(DataGrid.RowBackgroundProperty, dict["ControlBackground"]),
            new Setter(DataGrid.AlternatingRowBackgroundProperty, dict["AlternatingRow"])
        }
            });

            dict.Add(typeof(DataGridColumnHeader), new Style(typeof(DataGridColumnHeader))
            {
                Setters =
        {
            new Setter(Control.BackgroundProperty, dict["HeaderBackground"]),
            new Setter(Control.ForegroundProperty, dict["HeaderForeground"]),
            new Setter(Control.PaddingProperty, new Thickness(10,8,10,8))
        }
            });

            var rowTrigger = new Trigger { Property = DataGridRow.IsSelectedProperty, Value = true };
            rowTrigger.Setters.Add(new Setter(Control.BackgroundProperty, dict["SelectedRow"]));
            rowTrigger.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.White));

            var rowStyle = new Style(typeof(DataGridRow));
            rowStyle.Triggers.Add(rowTrigger);
            dict.Add(typeof(DataGridRow), rowStyle);
        }
    }
}