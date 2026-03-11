using System.Windows;

namespace Shilenko_wpf1.Pages
{
    /// <summary>
    /// Диалоговое окно для ввода кода подтверждения.
    /// Используется для двухфакторной аутентификации (2FA) 
    /// и восстановления пароля.
    /// </summary>
    public partial class CodeVerificationDialog : Window
    {
        /// <summary>
        /// Введенный пользователем код подтверждения.
        /// Доступен только для чтения после закрытия диалога.
        /// </summary>
        public string EnteredCode { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр диалога проверки кода.
        /// </summary>
        public CodeVerificationDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Проверить".
        /// Выполняет валидацию введенного кода и закрывает диалог при успехе.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnVerify_Click(object sender, RoutedEventArgs e)
        {
            string code = tbCode.Text?.Trim();

            // Проверка на пустой ввод
            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("Пожалуйста, введите код",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка формата кода (4 цифры)
            if (code.Length != 4 || !int.TryParse(code, out _))
            {
                MessageBox.Show("Код должен быть 4-значным числом",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            EnteredCode = code;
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
            DialogResult = false;
            Close();
        }
    }
}