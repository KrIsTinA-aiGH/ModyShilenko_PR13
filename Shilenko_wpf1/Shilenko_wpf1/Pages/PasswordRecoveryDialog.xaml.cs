using System.Windows;

namespace Shilenko_wpf1.Pages
{
    /// <summary>
    /// Диалоговое окно для ввода email при восстановлении пароля.
    /// Используется в процессе сброса пароля пользователя.
    /// </summary>
    public partial class PasswordRecoveryDialog : Window
    {
        /// <summary>
        /// Введенный пользователем email для восстановления пароля.
        /// Доступен только для чтения после закрытия диалога.
        /// </summary>
        public string EnteredEmail { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр диалога восстановления пароля.
        /// </summary>
        public PasswordRecoveryDialog()
        {
            InitializeComponent();
        }

        /* 
         * =========================================================================
         * Обработка нажатия кнопки "Отправить код"
         * =========================================================================
         * Метод выполняет валидацию введенного email и закрывает диалог
         * с результатом DialogResult = true при успешной валидации.
         */

        /// <summary>
        /// Обработчик нажатия кнопки "Отправить код".
        /// Выполняет валидацию формата email и сохраняет введенное значение.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnSendCode_Click(object sender, RoutedEventArgs e)
        {
            // Получаем введенный email и удаляем пробелы по краям
            string email = tbEmail.Text?.Trim();

            // Проверка на пустой ввод
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Пожалуйста, введите email",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка формата email (должен содержать @ и .)
            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Некорректный формат email",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Сохраняем введенный email в свойство
            EnteredEmail = email;

            // Устанавливаем результат диалога как успешный
            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Отмена".
        /// Закрывает диалог без сохранения email (DialogResult = false).
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Устанавливаем результат диалога как отмененный
            DialogResult = false;
            Close();
        }
    }
}