using System;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class AuthorDialog : Window
    {
        private LibraryContext _context;
        private Author _author;

        public AuthorDialog(LibraryContext context, Author author)
        {
            InitializeComponent();
            _context = context;
            _author = author;

            if (_author.Id != 0)
            {
                FirstNameTextBox.Text = _author.FirstName;
                LastNameTextBox.Text = _author.LastName;
                BirthDatePicker.SelectedDate = _author.BirthDate;
                CountryTextBox.Text = _author.Country;
            }
            else
            {
                BirthDatePicker.SelectedDate = DateTime.Today;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Имя и фамилия обязательны для заполнения");
                return;
            }

            _author.FirstName = FirstNameTextBox.Text;
            _author.LastName = LastNameTextBox.Text;
            _author.BirthDate = BirthDatePicker.SelectedDate ?? DateTime.Today;
            _author.Country = CountryTextBox.Text;

            if (_author.Id == 0)
            {
                _context.Authors.Add(_author);
            }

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