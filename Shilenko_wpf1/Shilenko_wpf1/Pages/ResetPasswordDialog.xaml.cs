using System.Windows;

namespace Shilenko_wpf1.Pages
{
    /// <summary>
    /// Диалоговое окно для установки нового пароля при восстановлении.
    /// Используется после успешного подтверждения кода восстановления.
    /// </summary>
    public partial class ResetPasswordDialog : Window
    {
        /// <summary>
        /// Новый пароль, введенный пользователем.
        /// Доступен только для чтения после закрытия диалога.
        /// </summary>
        public string NewPassword { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр диалога сброса пароля.
        /// </summary>
        public ResetPasswordDialog()
        {
            InitializeComponent();
        }

        /* 
         * =========================================================================
         * Обработка нажатия кнопки "Сохранить"
         * =========================================================================
         * Метод выполняет валидацию нового пароля:
         * - Проверка на пустые поля
         * - Проверка минимальной длины (6 символов)
         * - Проверка совпадения паролей в обоих полях
         * При успешной валидации закрывает диалог с DialogResult = true.
         */

        /// <summary>
        /// Обработчик нажатия кнопки "Сохранить".
        /// Выполняет валидацию нового пароля и сохраняет введенное значение.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Получаем новый пароль из первого поля и удаляем пробелы
            string newPassword = pbNewPassword.Password?.Trim();

            // Получаем подтверждение пароля из второго поля
            string confirmPassword = pbConfirmPassword.Password?.Trim();

            // Проверка на заполненность всех полей
            if (string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Пожалуйста, заполните все поля",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка минимальной длины пароля (не менее 6 символов)
            if (newPassword.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка совпадения паролей в обоих полях
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Сохраняем новый пароль в свойство
            NewPassword = newPassword;

            // Устанавливаем результат диалога как успешный
            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Отмена".
        /// Закрывает диалог без сохранения пароля (DialogResult = false).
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