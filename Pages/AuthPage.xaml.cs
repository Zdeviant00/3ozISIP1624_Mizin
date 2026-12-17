using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;

namespace _3ozISIP1624_Mizin.Pages
{
    /// <summary>
    /// Страница авторизации пользователей.
    /// </summary>
    public partial class AuthPage : Page
    {
        /// <summary>
        /// Инициализирует страницу и подписывается на событие загрузки.
        /// </summary>
        public AuthPage()
        {
            InitializeComponent();
            this.Loaded += AuthPage_Loaded;
        }

        /// <summary>
        /// Очищает поля ввода при каждом показе страницы.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события загрузки.</param>
        private void AuthPage_Loaded(object sender, RoutedEventArgs e)
        {
            TextBoxLogin.Text = "";
            PasswordBoxPassword.Password = "";
        }

        /// <summary>
        /// Вычисляет SHA-1 хеш пароля в шестнадцатеричном виде.
        /// </summary>
        /// <param name="password">Пароль в открытом виде.</param>
        /// <returns>Строка хеша в верхнем регистре.</returns>
        public static string GetHash(string password)
        {
            using (var hash = SHA1.Create())
            {
                return string.Concat(
                    hash.ComputeHash(Encoding.UTF8.GetBytes(password))
                        .Select(x => x.ToString("X2")));
            }
        }

        /// <summary>
        /// Проверяет логин и пароль и переходит на страницу по роли пользователя.
        /// Поддерживает пароли как в виде SHA-1 хеша, так и в открытом виде.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события нажатия.</param>
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxLogin.Text) ||
                string.IsNullOrEmpty(PasswordBoxPassword.Password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            string hashedPassword = GetHash(PasswordBoxPassword.Password);

            var user = Entities.GetContext().User
                .FirstOrDefault(u => u.Login == TextBoxLogin.Text
                                  && (u.Password == hashedPassword
                                      || u.Password == PasswordBoxPassword.Password));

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
        /// Переходит на страницу регистрации.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события нажатия.</param>
        private void BtnReg_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegPage());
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