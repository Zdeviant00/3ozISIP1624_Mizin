using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace _3ozISIP1624_Mizin
{
    /// <summary>
    /// Главное окно приложения "Система управления пользователями".
    /// Содержит Frame для навигации между страницами,
    /// кнопку "Назад" и отображение текущей даты/времени.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Таймер для обновления даты и времени в нижней строке окна.
        /// </summary>
        private DispatcherTimer timer;

        /// <summary>
        /// Инициализация главного окна: запуск таймера и установка начального времени.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            // Настройка таймера для даты и времени
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            UpdateDateTime();
        }

        /// <summary>
        /// Обработчик события закрытия окна.
        /// Запрашивает у пользователя подтверждение перед выходом.
        /// </summary>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы действительно хотите выйти?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
                e.Cancel = true;
        }

        /// <summary>
        /// Обработчик события навигации Frame.
        /// Обновляет заголовок окна и видимость кнопки "Назад".
        /// </summary>
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            // Проверяем, что контент является страницей
            if (e.Content is Page page)
            {
                // Устанавливаем заголовок окна
                Title = $"3ozISIP1624_Mizin — {page.Title}";
            }

            // Показываем/скрываем кнопку "Назад"
            BtnBack.Visibility = MainFrame.CanGoBack
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        /// <summary>
        /// Обработчик тика таймера — обновляет дату и время.
        /// </summary>
        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        /// <summary>
        /// Обновляет текст в TextBlock текущей датой и временем.
        /// </summary>
        private void UpdateDateTime()
        {
            TxtDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Назад".
        /// Возвращает на предыдущую страницу в Frame.
        /// </summary>
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }
    }
}