using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class ManageGenresWindow : Window
    {
        private LibraryContext _context;

        public ManageGenresWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadGenres();
        }

        private void LoadGenres()
        {
            GenresDataGrid.ItemsSource = _context.Genres.ToList();
        }

        private void AddGenre_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new GenreDialog(_context);
            if (dialog.ShowDialog() == true)
            {
                LoadGenres();
            }
        }

        private void EditGenre_Click(object sender, RoutedEventArgs e)
        {
            if (GenresDataGrid.SelectedItem is Genre selectedGenre)
            {
                var dialog = new GenreDialog(_context, selectedGenre);
                if (dialog.ShowDialog() == true)
                {
                    _context.SaveChanges();
                    LoadGenres();
                }
            }
        }

        private void DeleteGenre_Click(object sender, RoutedEventArgs e)
        {
            if (GenresDataGrid.SelectedItem is Genre selectedGenre)
            {
                if (_context.Books.Any(b => b.GenreId == selectedGenre.Id))
                {
                    MessageBox.Show("Нельзя удалить жанр, который используется книгами");
                    return;
                }

                var result = MessageBox.Show($"Удалить жанр {selectedGenre.Name}?",
                    "Подтверждение", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Genres.Remove(selectedGenre);
                    _context.SaveChanges();
                    LoadGenres();
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}