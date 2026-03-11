using System.Windows;

namespace Shilenko_wpf1.Pages
{
    /// <summary>
    /// Диалоговое окно для ввода кода двухфакторной аутентификации (2FA).
    /// Используется для подтверждения входа пользователя в систему.
    /// </summary>
    public partial class TwoFactorDialog : Window
    {
        /// <summary>
        /// Введенный пользователем код 2FA.
        /// Доступен только для чтения после закрытия диалога.
        /// </summary>
        public string EnteredCode { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр диалога двухфакторной аутентификации.
        /// </summary>
        public TwoFactorDialog()
        {
            InitializeComponent();
        }

        /* 
         * =========================================================================
         * Обработка нажатия кнопки "Подтвердить"
         * =========================================================================
         * Метод выполняет валидацию введенного кода (4 цифры) и закрывает диалог
         * с результатом DialogResult = true при успешной валидации.
         */

        /// <summary>
        /// Обработчик нажатия кнопки "Подтвердить".
        /// Выполняет валидацию формата кода (4 цифры) и сохраняет введенное значение.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnConfirm_Click(object sender, RoutedEventArgs e)
        {
            string code = tbCode.Text?.Trim();

            // Проверка на пустой ввод
            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("Пожалуйста, введите код",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка формата кода (должен быть 4-значным числом)
            if (code.Length != 4 || !int.TryParse(code, out _))
            {
                MessageBox.Show("Код должен быть 4-значным числом",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Сохраняем введенный код в свойство
            EnteredCode = code;

            // Устанавливаем результат диалога как успешный
            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Отмена".
        /// Закрывает диалог без сохранения кода (DialogResult = false).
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