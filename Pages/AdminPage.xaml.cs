using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _3ozISIP1624_Mizin.Pages
{
    /// <summary>
    /// Страница администратора.
    /// Отображает список всех пользователей из БД в DataGrid
    /// и предоставляет функции добавления, редактирования и удаления.
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();

            // Загружаем данные сразу после инициализации (по методичке)
            DataGridUser.ItemsSource = Entities.GetContext().User.ToList();
        }

        /// <summary>
        /// Обработчик изменения видимости страницы.
        /// Обновляет данные в DataGrid при каждом отображении страницы
        /// (например, после возврата со страницы AddUserPage).
        /// Подключается через XAML: IsVisibleChanged="Page_IsVisibleChanged"
        /// </summary>
        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                // Перезагружаем все сущности в контексте
                Entities.GetContext().ChangeTracker.Entries().ToList().ForEach(x => x.Reload());
                // Обновляем источник данных DataGrid
                DataGridUser.ItemsSource = Entities.GetContext().User.ToList();
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Добавить".
        /// Переход на страницу AddUserPage для добавления нового пользователя.
        /// </summary>
        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUserPage(null));
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Редактировать" в строке DataGrid.
        /// Переход на страницу AddUserPage с передачей выбранного пользователя.
        /// </summary>
        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUserPage((sender as Button).DataContext as User));
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Удалить".
        /// Удаляет выбранных пользователей из БД с запросом подтверждения.
        /// Если ни одна запись не выделена — выводит предупреждение
        /// и не показывает диалог подтверждения.
        /// </summary>
        private void ButtonDel_Click(object sender, RoutedEventArgs e)
        {
            // Получаем список выбранных пользователей
            var usersForRemoving = DataGridUser.SelectedItems.Cast<User>().ToList();

            // Проверка: если ничего не выделено — предупреждаем и выходим
            if (usersForRemoving.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одну запись для удаления!",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Запрашиваем подтверждение удаления
            if (MessageBox.Show(
                $"Вы точно хотите удалить записей в количестве {usersForRemoving.Count()} элементов?",
                "Внимание",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    // Удаляем выбранных пользователей
                    Entities.GetContext().User.RemoveRange(usersForRemoving);
                    Entities.GetContext().SaveChanges();

                    MessageBox.Show("Данные успешно удалены!",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем таблицу
                    DataGridUser.ItemsSource = Entities.GetContext().User.ToList();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString(),
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}