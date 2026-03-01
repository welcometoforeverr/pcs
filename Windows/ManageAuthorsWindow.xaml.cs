using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class ManageAuthorsWindow : Window
    {
        private LibraryContext _context;

        public ManageAuthorsWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            AuthorsDataGrid.ItemsSource = _context.Authors.ToList();
        }

        private void AddAuthor_Click(object sender, RoutedEventArgs e)
        {
            var author = new Author();
            var dialog = new AuthorDialog(_context, author);
            if (dialog.ShowDialog() == true)
            {
                _context.SaveChanges();
                LoadAuthors();
            }
        }

        private void EditAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsDataGrid.SelectedItem is Author selectedAuthor)
            {
                var dialog = new AuthorDialog(_context, selectedAuthor);
                if (dialog.ShowDialog() == true)
                {
                    _context.SaveChanges();
                    LoadAuthors();
                }
            }
        }

        private void DeleteAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsDataGrid.SelectedItem is Author selectedAuthor)
            {
                if (_context.Books.Any(b => b.AuthorId == selectedAuthor.Id))
                {
                    MessageBox.Show("Нельзя удалить автора, у которого есть книги");
                    return;
                }

                var result = MessageBox.Show($"Удалить автора {selectedAuthor.FullName}?",
                    "Подтверждение", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Authors.Remove(selectedAuthor);
                    _context.SaveChanges();
                    LoadAuthors();
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}