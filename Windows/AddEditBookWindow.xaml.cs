using System;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class AddEditBookWindow : Window
    {
        private LibraryContext _context;
        private Book _book;

        public AddEditBookWindow(LibraryContext context, Book book = null)
        {
            InitializeComponent();
            _context = context;
            _book = book ?? new Book();

            LoadComboBoxes();
            
            if (book != null)
            {
                Title = "Редактирование книги";
                LoadBookData();
            }
            else
            {
                Title = "Добавление книги";
            }
        }

        private void LoadComboBoxes()
        {
            AuthorComboBox.ItemsSource = _context.Authors.ToList();
            GenreComboBox.ItemsSource = _context.Genres.ToList();
        }

        private void LoadBookData()
        {
            TitleTextBox.Text = _book.Title;
            AuthorComboBox.SelectedItem = _book.Author;
            GenreComboBox.SelectedItem = _book.Genre;
            YearTextBox.Text = _book.PublishYear.ToString();
            IsbnTextBox.Text = _book.ISBN;
            QuantityTextBox.Text = _book.QuantityInStock.ToString();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название книги");
                return;
            }

            if (AuthorComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите автора");
                return;
            }

            if (GenreComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите жанр");
                return;
            }

            if (!int.TryParse(YearTextBox.Text, out int year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Введите корректный год издания");
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество");
                return;
            }

            _book.Title = TitleTextBox.Text;
            _book.AuthorId = ((Author)AuthorComboBox.SelectedItem).Id;
            _book.GenreId = ((Genre)GenreComboBox.SelectedItem).Id;
            _book.PublishYear = year;
            _book.ISBN = IsbnTextBox.Text;
            _book.QuantityInStock = quantity;

            if (_book.Id == 0)
            {
                _context.Books.Add(_book);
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