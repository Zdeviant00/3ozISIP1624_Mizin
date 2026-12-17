using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _3ozISIP1624_Mizin.Pages
{
    /// <summary>
    /// Страница пользователя: плитки пользователей, поиск, сортировка и фильтр по роли.
    /// </summary>
    public partial class UserPage : Page
    {
        /// <summary>
        /// Изображение по умолчанию для пользователей без фото.
        /// </summary>
        private const string DefaultPhotoPath = "/Resources/DefaultPhoto.png";

        /// <summary>
        /// Инициализирует страницу и загружает пользователей.
        /// </summary>
        public UserPage()
        {
            InitializeComponent();

            CmbSorting.SelectedIndex = 0;
            ChkOnlyUsers.IsChecked = false;

            UpdateUsers();
        }

        /// <summary>
        /// Обновляет список пользователей с учётом поиска, фильтра и сортировки.
        /// Пустые пути к фото заменяет на изображение по умолчанию.
        /// </summary>
        private void UpdateUsers()
        {
            var currentUsers = Entities.GetContext().User.ToList();

            foreach (var user in currentUsers)
            {
                if (string.IsNullOrWhiteSpace(user.Photo))
                {
                    user.Photo = DefaultPhotoPath;
                }
                else if (!Path.IsPathRooted(user.Photo))
                {
                    user.Photo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, user.Photo);
                }
            }

            string search = TextBoxSearch.Text ?? "";
            currentUsers = currentUsers
                .Where(x => x.FIO.ToLower().Contains(search.ToLower()))
                .ToList();

            if (ChkOnlyUsers.IsChecked == true)
            {
                currentUsers = currentUsers
                    .Where(x => x.Role.Contains("Пользователь"))
                    .ToList();
            }

            if (CmbSorting.SelectedIndex == 0)
                ListUser.ItemsSource = currentUsers.OrderBy(x => x.FIO).ToList();
            else
                ListUser.ItemsSource = currentUsers.OrderByDescending(x => x.FIO).ToList();
        }

        /// <summary>
        /// Обновляет список при изменении текста поиска.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события изменения текста.</param>
        private void TextBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateUsers();
        }

        /// <summary>
        /// Обновляет список при изменении сортировки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события выбора.</param>
        private void CmbSorting_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateUsers();
        }

        /// <summary>
        /// Обновляет список при переключении фильтра по роли.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события изменения состояния.</param>
        private void ChkOnlyUsers_Changed(object sender, RoutedEventArgs e)
        {
            UpdateUsers();
        }

        /// <summary>
        /// Сбрасывает поиск, сортировку и фильтр.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события нажатия.</param>
        private void ButtonClear_Click(object sender, RoutedEventArgs e)
        {
            TextBoxSearch.Text = "";
            CmbSorting.SelectedIndex = 0;
            ChkOnlyUsers.IsChecked = false;
            UpdateUsers();
        }
    }
}