using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace _3ozISIP1624_Mizin.Pages
{
    /// <summary>
    /// Страница добавления и редактирования пользователя.
    /// Если передан <c>null</c>, создаётся новый пользователь;
    /// если передан существующий <see cref="User"/> — он редактируется.
    /// </summary>
    public partial class AddUserPage : Page
    {
        /// <summary>
        /// Редактируемый или новый пользователь.
        /// </summary>
        private User _currentUser;

        /// <summary>
        /// Создаёт страницу для добавления или редактирования пользователя.
        /// </summary>
        /// <param name="selectedUser">Пользователь для редактирования или <c>null</c> для создания нового.</param>
        public AddUserPage(User selectedUser)
        {
            InitializeComponent();

            _currentUser = selectedUser ?? new User();
            DataContext = _currentUser;

            if (selectedUser != null && !string.IsNullOrEmpty(selectedUser.Role))
            {
                foreach (ComboBoxItem item in CmbRole.Items)
                {
                    if (item.Content.ToString() == selectedUser.Role)
                    {
                        CmbRole.SelectedItem = item;
                        break;
                    }
                }
            }
            else
            {
                CmbRole.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Проверяет введённые данные и сохраняет пользователя в БД.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события нажатия.</param>
        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentUser.Login))
                errors.AppendLine("Укажите логин!");

            
            if (_currentUser.ID == 0 && string.IsNullOrWhiteSpace(PasswordBoxPassword.Password))
                errors.AppendLine("Укажите пароль!");

            if ((_currentUser.Role == null) || (CmbRole.Text == ""))
                errors.AppendLine("Выберите роль!");
            else
                _currentUser.Role = CmbRole.Text;

            if (string.IsNullOrWhiteSpace(_currentUser.FIO))
                errors.AppendLine("Укажите Ф.И.О.!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(),
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(PasswordBoxPassword.Password))
            {
                _currentUser.Password = GetHash(PasswordBoxPassword.Password);
            }

            if (_currentUser.ID == 0)
            {
                Entities.GetContext().User.Add(_currentUser);
            }

            try
            {
                Entities.GetContext().SaveChanges();
                MessageBox.Show("Данные успешно сохранены!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(),
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Вычисляет SHA-1 хеш пароля в шестнадцатеричном виде.
        /// </summary>
        /// <param name="password">Пароль в открытом виде.</param>
        /// <returns>Строка хеша в верхнем регистре.</returns>
        private string GetHash(string password)
        {
            using (var hash = System.Security.Cryptography.SHA1.Create())
            {
                return string.Concat(
                    hash.ComputeHash(Encoding.UTF8.GetBytes(password))
                        .Select(x => x.ToString("X2")));
            }
        }

        /// <summary>
        /// Скрывает плейсхолдер пароля, когда поле не пустое.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события изменения пароля.</param>
        private void PasswordBoxPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            TbPasswordHint.Visibility = PasswordBoxPassword.Password.Length > 0
                ? Visibility.Hidden
                : Visibility.Visible;
        }
    }
}