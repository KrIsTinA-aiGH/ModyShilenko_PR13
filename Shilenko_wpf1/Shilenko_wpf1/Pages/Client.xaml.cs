using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Shilenko_wpf1.Models;
using Shilenko_wpf1.Services;

namespace Shilenko_wpf1.Pages
{
    /// <summary>
    /// Главная клиентская страница приложения.
    /// Отображает приветствие пользователя и предоставляет доступ 
    /// к функциям в зависимости от роли (Администратор, Менеджер, Гость и т.д.).
    /// </summary>
    public partial class Client : Page
    {
        /// <summary>
        /// Текущий авторизованный пользователь.
        /// </summary>
        private Users _currentUser;

        /// <summary>
        /// Роль текущего пользователя в системе.
        /// </summary>
        private string _userRole;

        /// <summary>
        /// Инициализирует новый экземпляр страницы Client.
        /// </summary>
        /// <param name="user">Объект пользователя (может быть null для гостя).</param>
        /// <param name="role">Роль пользователя в системе.</param>
        public Client(object user, string role)
        {
            InitializeComponent();

            _currentUser = user as Users;
            _userRole = role;

            DisplayUserGreeting(); // Метод приветствия пользователя
        }

        /// <summary>
        /// Отображает приветствие пользователя в зависимости от времени суток и роли.
        /// Для администраторов и менеджеров добавляет кнопки управления.
        /// </summary>
        private void DisplayUserGreeting()
        {
            // Устанавливаем приветствие в зависимости от времени суток
            tbGreeting.Text = TimeService.GetTimeBasedGreeting();

            // Устанавливаем полное имя пользователя
            if (_currentUser != null)
            {
                string fullName = TimeService.GetFullUserName(_currentUser);
                tbUserName.Text = fullName;

                // Дополнительная информация о пользователе
                string userType = TimeService.IsEmployee(_currentUser) ? "Сотрудник " :
                                 TimeService.IsClient(_currentUser) ? "Клиент " : "Пользователь ";

                tbUserInfo.Text = $"Роль: {_userRole} | {userType}";

                // Добавляем кнопки администратора для соответствующих ролей
                if (_userRole == "Администратор" || _userRole == "Менеджер" || _userRole == "Директор")
                {
                    AddAdminButtons();
                }
            }
            else
            {
                tbUserName.Text = "Гость";
                tbUserInfo.Text = "Вы вошли в систему как гость";
            }
        }

        /// <summary>
        /// Добавляет панели с кнопками управления для администраторов и менеджеров.
        /// Создаёт динамически кнопки "Управление сотрудниками" и "Управление заказами".
        /// </summary>
        private void AddAdminButtons()
        {
            // Создаем панель с кнопками
            StackPanel buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 20, 0, 0)
            };

            /* 
             * Кнопка "Сотрудники" - переход к управлению списком сотрудников
             * Реализует навигацию на страницу EmployeesList
             */
            Button employeesButton = new Button
            {
                Content = "Управление сотрудниками",
                Width = 200,
                Height = 40,
                Margin = new Thickness(10),
                Background = Brushes.LightBlue,
                FontWeight = FontWeights.Bold
            };
            employeesButton.Click += EmployeesButton_Click;

            // Кнопка "Заказы" (можно добавить позже)
            Button ordersButton = new Button
            {
                Content = "Управление заказами",
                Width = 200,
                Height = 40,
                Margin = new Thickness(10),
                Background = Brushes.LightGreen,
                FontWeight = FontWeights.Bold
            };
            ordersButton.Click += OrdersButton_Click;

            buttonPanel.Children.Add(employeesButton);
            buttonPanel.Children.Add(ordersButton);

            // Добавляем панель в ContentPresenter
            dynamicContent.Content = buttonPanel;
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Управление сотрудниками".
        /// Переходит на страницу списка сотрудников.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void EmployeesButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EmployeesList());
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Управление заказами".
        /// Пока выводит информационное сообщение о будущей реализации.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            // Пока просто сообщение, можно добавить позже
            MessageBox.Show("Функция управления заказами будет реализована позже",
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}