using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;

namespace _3ozISIP1624_Mizin.Pages
{
    /// <summary>
    /// Страница регистрации новых пользователей.
    /// Выполняет валидацию введённых данных и записывает
    /// нового пользователя в базу данных с хешированным паролем.
    /// </summary>
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Хеширует пароль алгоритмом SHA-1.
        /// Возвращает строку хеша в шестнадцатеричном формате.
        /// </summary>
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
        /// Обработчик нажатия кнопки "Зарегистрировать".
        /// Выполняет все проверки и при их прохождении
        /// записывает нового пользователя в БД с хешированным паролем.
        /// </summary>
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            // 5.1. Проверка заполненности всех полей
            if (string.IsNullOrEmpty(TextBoxLogin.Text) ||
                string.IsNullOrEmpty(PasswordBoxPassword.Password) ||
                string.IsNullOrEmpty(PasswordBoxConfirm.Password) ||
                string.IsNullOrEmpty(TextBoxFIO.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 5.2. Проверка уникальности логина
            var existingUser = Entities.GetContext().User
                .FirstOrDefault(u => u.Login == TextBoxLogin.Text);

            if (existingUser != null)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 5.3. Проверка формата пароля
            string password = PasswordBoxPassword.Password;

            // Проверка 1: минимум 6 символов
            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка 2: только английская раскладка (латиница, цифры, спецсимволы)
            if (!Regex.IsMatch(password, @"^[a-zA-Z0-9!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]*$"))
            {
                MessageBox.Show("Пароль должен содержать только символы английской раскладки!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка 3: хотя бы одна цифра
            if (!Regex.IsMatch(password, @"\d"))
            {
                MessageBox.Show("Пароль должен содержать хотя бы одну цифру!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 5.4. Проверка совпадения паролей
            if (PasswordBoxPassword.Password != PasswordBoxConfirm.Password)
            {
                MessageBox.Show("Пароли не совпадают!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 5.5. Получение роли из ComboBox (SelectedItem надёжнее, чем Text)
            var roleItem = CmbRole.SelectedItem as ComboBoxItem;
            string role = roleItem?.Content?.ToString();

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Выберите роль пользователя!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 5.6. Хеширование пароля и запись нового пользователя в БД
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

            // 5.7. Сообщение об успешной регистрации
            MessageBox.Show("Пользователь успешно зарегистрирован!",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            // 5.8. Очистка всех полей ввода
            TextBoxLogin.Text = "";
            PasswordBoxPassword.Password = "";
            PasswordBoxConfirm.Password = "";
            TextBoxFIO.Text = "";
            CmbRole.SelectedIndex = 0;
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

        /// <summary>
        /// Скрытие плейсхолдера подтверждения пароля при начале ввода.
        /// </summary>
        private void PasswordBoxConfirm_PasswordChanged(object sender, RoutedEventArgs e)
        {
            TbConfirmHint.Visibility = PasswordBoxConfirm.Password.Length > 0
                ? Visibility.Hidden
                : Visibility.Visible;
        }
    }
}