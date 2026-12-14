using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _3ozISIP1624_Mizin.Pages
{
    /// <summary>
    /// Страница авторизации пользователей.
    /// Проверяет учётные данные и осуществляет переход
    /// на страницу в зависимости от роли.
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Войти".
        /// Проверяет заполненность полей и наличие пользователя в БД.
        /// </summary>
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxLogin.Text) ||
                string.IsNullOrEmpty(PasswordBoxPassword.Password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = Entities.GetContext().User
                .FirstOrDefault(u => u.Login == TextBoxLogin.Text
                                  && u.Password == PasswordBoxPassword.Password);

            if (user != null)
            {
                MessageBox.Show($"Добро пожаловать, {user.FIO}!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                if (user.Role == "Администратор")
                    NavigationService.Navigate(new AdminPage());
                else if (user.Role == "Пользователь")
                    NavigationService.Navigate(new UserPage());
            }
            else
            {
                MessageBox.Show("Пользователь с такими данными не найден!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Регистрация".
        /// </summary>
        private void BtnReg_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegPage());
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