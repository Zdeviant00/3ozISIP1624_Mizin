using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace _3ozISIP1624_Mizin
{
    /// <summary>
    /// Главное окно приложения. Хранит Frame навигации, кнопку «Назад»
    /// и отображает текущие дату и время.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Таймер обновления даты и времени.
        /// </summary>
        private DispatcherTimer timer;

        /// <summary>
        /// Инициализирует окно, запускает таймер и сразу обновляет дату/время.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            UpdateDateTime();
        }

        /// <summary>
        /// Запрашивает подтверждение перед закрытием окна.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события закрытия.</param>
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
        /// Обновляет заголовок окна и видимость кнопки «Назад» при переходе на страницу.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события навигации.</param>
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is Page page)
            {
                Title = $"3ozISIP1624_Mizin — {page.Title}";
            }

            BtnBack.Visibility = MainFrame.CanGoBack
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        /// <summary>
        /// Обновляет дату и время по тику таймера.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события таймера.</param>
        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        /// <summary>
        /// Записывает текущую дату и время в <see cref="TxtDateTime"/>.
        /// </summary>
        private void UpdateDateTime()
        {
            TxtDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        /// <summary>
        /// Возвращает на предыдущую страницу в Frame.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события нажатия.</param>
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }
    }
}