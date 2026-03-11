using Shilenko_wpf1.Pages;
using System;
using System.Windows;

namespace Shilenko_wpf1
{
    /// <summary>
    /// Главное окно приложения.
    /// Содержит Frame для навигации между страницами и кнопку "Назад".
    /// Точка входа в приложение после запуска.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Инициализирует новый экземпляр главного окна.
        /// Загружает страницу авторизации в Frame по умолчанию.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            // Устанавливаем страницу авторизации как начальную
            fr_content.Content = new Autho();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Назад".
        /// Выполняет навигацию на предыдущую страницу в истории Frame.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем возможность возврата назад
            if (fr_content.CanGoBack)
                fr_content.GoBack();
        }

        /* 
         * =========================================================================
         * Обработка изменения содержимого Frame
         * =========================================================================
         * Метод вызывается при каждом изменении содержимого Frame.
         * Управляет видимостью кнопки "Назад" в зависимости от истории навигации.
         */

        /// <summary>
        /// Обработчик события изменения содержимого Frame.
        /// Показывает или скрывает кнопку "Назад" в зависимости от истории.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void frame_Content(object sender, EventArgs e)
        {
            // Если есть страница для возврата назад - показываем кнопку
            if (fr_content.CanGoBack)
                btnBack.Visibility = Visibility.Visible;
            // Иначе скрываем кнопку
            else
                btnBack.Visibility = Visibility.Hidden;
        }
    }
}