using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class GenreDialog : Window
    {
        private LibraryContext _context;
        private Genre _genre;

        public GenreDialog(LibraryContext context, Genre genre = null)
        {
            InitializeComponent();
            _context = context;
            _genre = genre ?? new Genre();

            if (genre != null)
            {
                NameTextBox.Text = genre.Name;
                DescriptionTextBox.Text = genre.Description;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название жанра");
                return;
            }

            _genre.Name = NameTextBox.Text;
            _genre.Description = DescriptionTextBox.Text;

            if (_genre.Id == 0)
            {
                _context.Genres.Add(_genre);
            }

            _context.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}