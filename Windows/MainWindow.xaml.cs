using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class MainWindow : Window
    {
        private LibraryContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new LibraryContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _context.Database.EnsureCreated();

                AuthorFilterComboBox.ItemsSource = _context.Authors.ToList();
                AuthorFilterComboBox.Items.Insert(0, new Author { Id = 0, FirstName = "Все", LastName = "авторы" });

                GenreFilterComboBox.ItemsSource = _context.Genres.ToList();
                GenreFilterComboBox.Items.Insert(0, new Genre { Id = 0, Name = "Все жанры" });

                AuthorFilterComboBox.SelectedIndex = 0;
                GenreFilterComboBox.SelectedIndex = 0;

                LoadBooks();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadBooks()
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchTextBox?.Text))
            {
                string searchText = SearchTextBox.Text.ToLower();
                query = query.Where(b => b.Title.ToLower().Contains(searchText));
            }

            if (AuthorFilterComboBox?.SelectedItem is Author selectedAuthor && selectedAuthor.Id > 0)
            {
                query = query.Where(b => b.AuthorId == selectedAuthor.Id);
            }

            if (GenreFilterComboBox?.SelectedItem is Genre selectedGenre && selectedGenre.Id > 0)
            {
                query = query.Where(b => b.GenreId == selectedGenre.Id);
            }

            BooksDataGrid.ItemsSource = query.ToList();
            UpdateTotalBooks();
        }

        private void UpdateTotalBooks()
        {
            var books = BooksDataGrid.ItemsSource as System.Collections.IEnumerable;
            int total = books?.Cast<Book>().Sum(b => b.QuantityInStock) ?? 0;
            int count = books?.Cast<Book>().Count() ?? 0;
            TotalBooksText.Text = $"Всего книг: {count} | Экземпляров: {total}";
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadBooks();
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            LoadBooks();
        }

        private void ClearFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            AuthorFilterComboBox.SelectedIndex = 0;
            GenreFilterComboBox.SelectedIndex = 0;
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddEditBookWindow(_context);
            if (window.ShowDialog() == true)
            {
                LoadBooks();
            }
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is Book selectedBook)
            {
                var window = new AddEditBookWindow(_context, selectedBook);
                if (window.ShowDialog() == true)
                {
                    LoadBooks();
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для редактирования");
            }
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is Book selectedBook)
            {
                var result = MessageBox.Show($"Удалить книгу '{selectedBook.Title}'?",
                    "Подтверждение", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Books.Remove(selectedBook);
                    _context.SaveChanges();
                    LoadBooks();
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для удаления");
            }
        }

        private void ManageAuthors_Click(object sender, RoutedEventArgs e)
        {
            var window = new ManageAuthorsWindow(_context);
            window.ShowDialog();
            LoadData();
        }

        private void ManageGenres_Click(object sender, RoutedEventArgs e)
        {
            var window = new ManageGenresWindow(_context);
            window.ShowDialog();
            LoadData();
        }
    }
}