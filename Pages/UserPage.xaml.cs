using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _3ozISIP1624_Mizin.Pages
{
    /// <summary>
    /// Страница пользователя.
    /// Отображает список всех пользователей в виде плиток (ListView)
    /// с фотографиями, ФИО и ролью.
    /// Содержит поиск по ФИО, сортировку и фильтрацию по роли.
    /// Редактирование недоступно — только просмотр.
    /// </summary>
    public partial class UserPage : Page
    {
        /// <summary>
        /// Путь к изображению по умолчанию, если у пользователя нет фото.
        /// Используется в UpdateUsers() для замены NULL и пустых строк.
        /// </summary>
        private const string DefaultPhotoPath = "/Resources/DefaultPhoto.png";

        public UserPage()
        {
            InitializeComponent();

            // Стартовые значения элементов управления (Шаг 12, п.2 методички)
            CmbSorting.SelectedIndex = 0;
            ChkOnlyUsers.IsChecked = false;

            // Первоначальная загрузка с учётом стартовых настроек
            UpdateUsers();
        }

        /// <summary>
        /// Обновляет список пользователей с учётом поиска, фильтрации и сортировки.
        /// Все три операции применяются последовательно к одному списку.
        /// Также заменяет NULL и пустые строки в поле Photo на DefaultPhotoPath.
        /// </summary>
        private void UpdateUsers()
        {
            // 1. Загружаем всех пользователей из БД
            var currentUsers = Entities.GetContext().User.ToList();

            // 2. Замена NULL и пустых строк в поле Photo на изображение по умолчанию.
            // Это гарантирует, что Binding Source="{Binding Photo}" всегда получит валидный путь.
            foreach (var user in currentUsers)
            {
                if (string.IsNullOrWhiteSpace(user.Photo))
                {
                    user.Photo = DefaultPhotoPath;
                }
                else if (!Path.IsPathRooted(user.Photo))
                {
                    // Относительный путь -> абсолютный относительно папки приложения
                    user.Photo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, user.Photo);
                }
            }

            // 3. Поиск по ФИО без учёта регистра
            string search = TextBoxSearch.Text ?? "";
            currentUsers = currentUsers
                .Where(x => x.FIO.ToLower().Contains(search.ToLower()))
                .ToList();

            // 4. Фильтрация по роли (если включён чекбокс)
            if (ChkOnlyUsers.IsChecked == true)
            {
                currentUsers = currentUsers
                    .Where(x => x.Role.Contains("Пользователь"))
                    .ToList();
            }

            // 5. Сортировка в зависимости от выбора пользователя
            if (CmbSorting.SelectedIndex == 0)
                ListUser.ItemsSource = currentUsers.OrderBy(x => x.FIO).ToList();
            else
                ListUser.ItemsSource = currentUsers.OrderByDescending(x => x.FIO).ToList();
        }

        /// <summary>
        /// Обработчик изменения текста в поле поиска.
        /// </summary>
        private void TextBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateUsers();
        }

        /// <summary>
        /// Обработчик изменения сортировки в ComboBox.
        /// </summary>
        private void CmbSorting_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateUsers();
        }

        /// <summary>
        /// Обработчик изменения состояния чекбокса фильтрации по роли.
        /// </summary>
        private void ChkOnlyUsers_Changed(object sender, RoutedEventArgs e)
        {
            UpdateUsers();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Очистить".
        /// Возвращает исходные настройки страницы.
        /// </summary>
        private void ButtonClear_Click(object sender, RoutedEventArgs e)
        {
            TextBoxSearch.Text = "";
            CmbSorting.SelectedIndex = 0;
            ChkOnlyUsers.IsChecked = false;
            UpdateUsers();
        }
    }
}