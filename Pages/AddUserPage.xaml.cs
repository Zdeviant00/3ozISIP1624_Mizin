using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace _3ozISIP1624_Mizin.Pages
{
    /// <summary>
    /// Страница добавления/редактирования пользователя.
    /// При передаче null создаётся новый пользователь,
    /// при передаче существующего User — редактируется.
    /// </summary>
    public partial class AddUserPage : Page
    {
        /// <summary>
        /// Текущий пользователь: новый (ID=0) или редактируемый.
        /// </summary>
        private User _currentUser;

        /// <summary>
        /// Конструктор страницы.
        /// </summary>
        /// <param name="selectedUser">
        /// Пользователь для редактирования или null для создания нового.
        /// </param>
        public AddUserPage(User selectedUser)
        {
            InitializeComponent();

            // Если передан существующий пользователь — редактируем его,
            // иначе создаём нового (ID=0 означает, что запись ещё не в БД)
            _currentUser = selectedUser ?? new User();

            // Привязываем DataContext к объекту пользователя.
            // Binding в XAML обращается к свойствам этого объекта.
            DataContext = _currentUser;

            // Если редактируем — заполняем ComboBox выбранной ролью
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
                // По умолчанию — "Администратор" (первый в списке)
                CmbRole.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Сохранить".
        /// Выполняет проверки, добавляет или обновляет пользователя в БД.
        /// </summary>
        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            // Накопление ошибок валидации
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentUser.Login))
                errors.AppendLine("Укажите логин!");

            // Пароль обязателен только при добавлении нового пользователя.
            // При редактировании пароль можно не менять — тогда сохранится старый хеш из БД.
            if (_currentUser.ID == 0 && string.IsNullOrWhiteSpace(PasswordBoxPassword.Password))
                errors.AppendLine("Укажите пароль!");

            if ((_currentUser.Role == null) || (CmbRole.Text == ""))
                errors.AppendLine("Выберите роль!");
            else
                _currentUser.Role = CmbRole.Text;

            if (string.IsNullOrWhiteSpace(_currentUser.FIO))
                errors.AppendLine("Укажите Ф.И.О.!");

            // Если есть ошибки — выводим и выходим
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(),
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Хешируем пароль только если он введён.
            // При добавлении пароль всегда введён (проверено выше).
            // При редактировании, если поле пустое — старый хеш в БД не меняется.
            if (!string.IsNullOrWhiteSpace(PasswordBoxPassword.Password))
            {
                _currentUser.Password = GetHash(PasswordBoxPassword.Password);
            }

            // Если ID=0 — это новый пользователь, добавляем в БД
            if (_currentUser.ID == 0)
            {
                Entities.GetContext().User.Add(_currentUser);
            }
            // Иначе — редактирование, изменения уже в объекте,
            // EF сам отслеживает изменения через ChangeTracker

            // Сохраняем изменения в БД
            try
            {
                Entities.GetContext().SaveChanges();
                MessageBox.Show("Данные успешно сохранены!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Возврат на страницу администратора
                NavigationService.GoBack();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(),
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Хеширует пароль алгоритмом SHA-1.
        /// </summary>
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
        /// Скрытие плейсхолдера пароля при начале ввода.
        /// </summary>
        private void PasswordBoxPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            TbPasswordHint.Visibility = PasswordBoxPassword.Password.Length > 0
                ? Visibility.Hidden
                : Visibility.Visible;
        }
    }
}