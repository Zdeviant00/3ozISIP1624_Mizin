using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;

namespace _3ozISIP1624_Mizin.Pages
{
    /// <summary>
    /// Страница регистрации нового пользователя.
    /// </summary>
    public partial class RegPage : Page
    {
        /// <summary>
        /// Инициализирует страницу.
        /// </summary>
        public RegPage()
        {
            InitializeComponent();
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
        /// Проверяет данные, создаёт пользователя и сохраняет его в БД.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события нажатия.</param>
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxLogin.Text) ||
                string.IsNullOrEmpty(PasswordBoxPassword.Password) ||
                string.IsNullOrEmpty(PasswordBoxConfirm.Password) ||
                string.IsNullOrEmpty(TextBoxFIO.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var existingUser = Entities.GetContext().User
                .FirstOrDefault(u => u.Login == TextBoxLogin.Text);

            if (existingUser != null)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string password = PasswordBoxPassword.Password;

            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // только латиница, цифры и спецсимволы
            if (!Regex.IsMatch(password, @"^[a-zA-Z0-9!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]*$"))
            {
                MessageBox.Show("Пароль должен содержать только символы английской раскладки!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!Regex.IsMatch(password, @"\d"))
            {
                MessageBox.Show("Пароль должен содержать хотя бы одну цифру!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (PasswordBoxPassword.Password != PasswordBoxConfirm.Password)
            {
                MessageBox.Show("Пароли не совпадают!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var roleItem = CmbRole.SelectedItem as ComboBoxItem;
            string role = roleItem?.Content?.ToString();

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Выберите роль пользователя!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string hashedPassword = GetHash(PasswordBoxPassword.Password);

            Entities db = new Entities();
            User userObject = new User
            {
                FIO = TextBoxFIO.Text,
                Login = TextBoxLogin.Text,
                Password = hashedPassword,
                Role = role
            };
            db.User.Add(userObject);
            db.SaveChanges();

            MessageBox.Show("Пользователь успешно зарегистрирован!",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            TextBoxLogin.Text = "";
            PasswordBoxPassword.Password = "";
            PasswordBoxConfirm.Password = "";
            TextBoxFIO.Text = "";
            CmbRole.SelectedIndex = 0;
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

        /// <summary>
        /// Скрывает плейсхолдер подтверждения пароля, когда поле не пустое.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события изменения пароля.</param>
        private void PasswordBoxConfirm_PasswordChanged(object sender, RoutedEventArgs e)
        {
            TbConfirmHint.Visibility = PasswordBoxConfirm.Password.Length > 0
                ? Visibility.Hidden
                : Visibility.Visible;
        }
    }
}