using System.Linq;
using System.Windows.Controls;

namespace _3ozISIP1624_Mizin.Pages
{
    /// <summary>
    /// Страница пользователя.
    /// Отображает список всех пользователей в виде плиток (ListView)
    /// с фотографиями, ФИО и ролью.
    /// Редактирование недоступно — только просмотр.
    /// </summary>
    public partial class UserPage : Page
    {
        public UserPage()
        {
            InitializeComponent();

            // Загружаем всех пользователей из БД в ListView
            var currentUsers = Entities.GetContext().User.ToList();
            ListUser.ItemsSource = currentUsers;
        }
    }
}