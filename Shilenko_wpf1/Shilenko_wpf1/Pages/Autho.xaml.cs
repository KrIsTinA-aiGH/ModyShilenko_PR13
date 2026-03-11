using Shilenko_wpf1.Models;
using Shilenko_wpf1.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Threading.Tasks;
using System;
using System.Data.Entity;
using Shilenko_wpf1.Validators;

namespace Shilenko_wpf1.Pages
{
    /// <summary>
    /// Страница авторизации пользователей системы.
    /// Поддерживает вход по логину/паролю, двухфакторную аутентификацию (2FA),
    /// капчу при неудачных попытках и восстановление пароля.
    /// </summary>
    public partial class Autho : Page
    {
        /// <summary>
        /// Сервис восстановления пароля для обработки сброса пароля.
        /// </summary>
        private PasswordRecoveryService passwordRecoveryService;

        /// <summary>
        /// Генератор кодов для создания кодов 2FA и восстановления пароля.
        /// </summary>
        private CodeGenerator codeGenerator;

        /// <summary>
        /// Текущий код двухфакторной аутентификации.
        /// </summary>
        private string current2FACode;

        /// <summary>
        /// Текущий пользователь для которого выполняется 2FA.
        /// </summary>
        private Users currentUserFor2FA;

        /// <summary>
        /// Счетчик неудачных попыток входа.
        /// </summary>
        int attempts = 0;

        /// <summary>
        /// Флаг блокировки формы после множественных неудачных попыток.
        /// </summary>
        private bool isBlocked = false;

        /// <summary>
        /// Флаг требования ввода капчи.
        /// </summary>
        private bool captchaRequired = false;

        /// <summary>
        /// Таймер для обратного отсчета блокировки формы.
        /// </summary>
        private System.Windows.Threading.DispatcherTimer blockTimer;

        /// <summary>
        /// Оставшееся время блокировки в секундах.
        /// </summary>
        private int remainingBlockTime = 0;

        /// <summary>
        /// Конструктор страницы авторизации.
        /// Инициализирует сервисы, таймер и сбрасывает форму.
        /// </summary>
        public Autho()
        {
            InitializeComponent();
            passwordRecoveryService = new PasswordRecoveryService();
            codeGenerator = new CodeGenerator();
            InitializeTimer();
            ResetForm();
        }

        /// <summary>
        /// Инициализирует таймер для обратного отсчета блокировки формы.
        /// Устанавливает интервал 1 секунда и подписывается на событие Tick.
        /// </summary>
        private void InitializeTimer()
        {
            blockTimer = new System.Windows.Threading.DispatcherTimer();
            blockTimer.Interval = TimeSpan.FromSeconds(1);
            blockTimer.Tick += BlockTimer_Tick;
        }

        /// <summary>
        /// Обработчик нажатия кнопки входа для гостя.
        /// Переходит на главную страницу без авторизации.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            if (!isBlocked)
                NavigationService.Navigate(new Client(null, "Гость"));
        }

        /* 
         * =========================================================================
         * Основная авторизация пользователя
         * =========================================================================
         * Метод проверяет учетные данные, капчу, рабочее время для сотрудников
         * и запускает двухфакторную аутентификацию при необходимости.
         */

        /// <summary>
        /// Обработчик нажатия кнопки входа в систему.
        /// Проверяет учетные данные и запускает 2FA при необходимости.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            if (isBlocked) return;

            var model = new AuthValidationModel
            {
                Email = tbLogin.Text?.Trim(),
                Password = tbPassword.Password?.Trim(),
                Captcha = tbCaptcha.Text?.Trim(),
                ExpectedCaptcha = tblCaptcha.Text?.Replace("  ", " "),
                CaptchaRequired = captchaRequired
            };

            var validator = new AuthValidator();
            var result = validator.Validate(model);

            if (!result.IsValid)
            {
                MessageBox.Show($"Ошибки:\n{result.ErrorMessage}",
                                "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (isBlocked) return;

            // Проверка капчи если требуется
            if (captchaRequired)
            {
                if (string.IsNullOrWhiteSpace(tbCaptcha.Text) ||
                    tbCaptcha.Text != tblCaptcha.Text.Replace("  ", " "))
                {
                    MessageBox.Show("Неверная капча!");
                    ShowCaptcha();
                    return;
                }
            }

            attempts++;
            var login = tbLogin.Text.Trim();
            var password = tbPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль!");
                attempts--;
                return;
            }

            try
            {
                using (var db = new AutobaseEntities())
                {
                    var user = db.Users.FirstOrDefault(x => x.Email == login && x.Password == password);

                    if (user != null)
                    {
                        // Проверка рабочего времени для сотрудников
                        if (!TimeService.IsWithinWorkingHours() && TimeService.IsEmployee(user))
                        {
                            MessageBox.Show("Доступ разрешен только в рабочее время (10:00-19:00)!");
                            return;
                        }

                        currentUserFor2FA = user;

                        // Запуск 2FA если не отключен
                        if (!cbDisable2FA.IsChecked.Value)
                        {
                            PerformTwoFactorAuthentication(user);
                        }
                        else
                        {
                            LoginSuccess(user);
                        }

                        attempts = 0;
                        captchaRequired = false;
                        HideCaptcha();
                    }
                    else
                    {
                        ShowErrorAndCaptcha();

                        // Блокировка после 4 неудачных попыток
                        if (attempts >= 4)
                        {
                            BlockForm(10);
                        }
                    }
                }
            }
            catch
            {
                if (!isBlocked)
                    NavigationService.Navigate(new Client(null, "Гость"));
            }
        }

        /// <summary>
        /// Выполняет двухфакторную аутентификацию пользователя.
        /// Отправляет код на email и проверяет его ввод через диалоговое окно.
        /// </summary>
        /// <param name="user">Пользователь для аутентификации.</param>
        private void PerformTwoFactorAuthentication(Users user)
        {
            // Получаем email пользователя для отправки кода
            string email = user.Email;

            // Генерируем новый 4-значный код 2FA
            current2FACode = codeGenerator.GenerateCode();

            var emailService = new EmailService();

            // Отправляем код 2FA на email пользователя
            bool codeSent = emailService.SendEmail(
                email,
                "Код двухфакторной аутентификации",
                $"Ваш код для входа: {current2FACode}\n" +
                $"Код действителен в течение текущей сессии."
            );

            // Проверяем результат отправки письма
            if (!codeSent)
            {
                MessageBox.Show("Не удалось отправить код аутентификации. Попробуйте ещё раз.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Создаем и показываем диалог ввода кода 2FA
            var twoFactorDialog = new TwoFactorDialog();

            // Проверяем что пользователь ввел код
            if (twoFactorDialog.ShowDialog() == true)
            {
                // Получаем введенный код
                string enteredCode = twoFactorDialog.EnteredCode;

                // Проверяем правильность кода (без учета регистра)
                if (current2FACode.Equals(enteredCode, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Код подтверждён!",
                                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    // Выполняем успешный вход пользователя
                    LoginSuccess(currentUserFor2FA);
                }
                else
                {
                    MessageBox.Show("Неверный код аутентификации",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Вход отменён",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Выполняет успешный вход пользователя в систему.
        /// Определяет роль и переходит на главную страницу.
        /// </summary>
        /// <param name="user">Авторизованный пользователь.</param>
        private void LoginSuccess(Users user)
        {
            var role = GetRole(user);
            MessageBox.Show($"Вы вошли как: {role}");
            NavigationService.Navigate(new Client(user, role));
        }

        /// <summary>
        /// Показывает ошибку неверного логина/пароля и требует капчу.
        /// </summary>
        private void ShowErrorAndCaptcha()
        {
            MessageBox.Show("Неверный логин или пароль!");
            captchaRequired = true;
            ShowCaptcha();
            tbPassword.Clear();
        }

        /// <summary>
        /// Отображает поля ввода капчи и генерирует новое изображение капчи.
        /// </summary>
        private void ShowCaptcha()
        {
            tbCaptcha.Visibility = Visibility.Visible;
            tblCaptcha.Visibility = Visibility.Visible;
            tblCaptcha.Text = SimpleCaptcha.Create();
            tblCaptcha.TextDecorations = TextDecorations.Strikethrough;
            tbCaptcha.Clear();
        }

        /// <summary>
        /// Скрывает поля ввода капчи после успешной авторизации.
        /// </summary>
        private void HideCaptcha()
        {
            tbCaptcha.Visibility = Visibility.Hidden;
            tblCaptcha.Visibility = Visibility.Hidden;
            captchaRequired = false;
        }

        /// <summary>
        /// Определяет роль пользователя по должности или email.
        /// </summary>
        /// <param name="user">Пользователь для определения роли.</param>
        /// <returns>Строка с названием роли пользователя.</returns>
        private string GetRole(Users user)
        {
            try
            {
                using (var db = new AutobaseEntities())
                {
                    // Загружаем пользователя с связанными данными
                    var currentUser = db.Users
                        .Include("Employees.EmployeePositions")
                        .FirstOrDefault(u => u.UserID == user.UserID);

                    // Если пользователь - сотрудник, проверяем его должность
                    if (currentUser?.Employees != null)
                    {
                        var positionName = currentUser.Employees.EmployeePositions?.PositionName;

                        if (!string.IsNullOrEmpty(positionName))
                        {
                            // Определяем роль по должности
                            if (positionName.Contains("Директор")) return "Директор";
                            if (positionName.Contains("Менеджер")) return "Менеджер";
                            if (positionName.Contains("Водитель")) return "Водитель";
                            if (positionName.Contains("Диспетчер")) return "Диспетчер";
                            if (positionName.Contains("Механик")) return "Механик";
                        }

                        return "Сотрудник";
                    }
                    // Если пользователь - клиент
                    else if (currentUser?.Clients != null)
                    {
                        return "Клиент";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка определения роли: {ex.Message}");
            }

            // Проверяем по email если не удалось определить по базе
            var email = user.Email.ToLower();
            if (email.Contains("admin")) return "Администратор";
            if (email.Contains("director")) return "Директор";
            if (email.Contains("manager")) return "Менеджер";
            if (email.Contains("driver")) return "Водитель";
            if (email.Contains("dispatcher")) return "Диспетчер";
            if (email.Contains("mechanic")) return "Механик";
            if (email.Contains("client")) return "Клиент";

            return "Пользователь";
        }

        /// <summary>
        /// Сбрасывает форму авторизации к начальным значениям.
        /// </summary>
        private void ResetForm()
        {
            if (!isBlocked)
            {
                tbLogin.Clear();
                tbPassword.Clear();
                tbCaptcha.Clear();
                HideCaptcha();
            }
        }

        /// <summary>
        /// Блокирует форму авторизации на указанное количество секунд.
        /// </summary>
        /// <param name="seconds">Время блокировки в секундах.</param>
        private void BlockForm(int seconds)
        {
            isBlocked = true;
            remainingBlockTime = seconds;

            tbLogin.IsEnabled = false;
            tbPassword.IsEnabled = false;
            tbCaptcha.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnEnterGuest.IsEnabled = false;

            tbTimer.Visibility = Visibility.Visible;
            UpdateTimerText();

            blockTimer.Start();
        }

        /// <summary>
        /// Обработчик события таймера блокировки.
        /// Уменьшает оставшееся время и разблокирует форму когда время истечет.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void BlockTimer_Tick(object sender, EventArgs e)
        {
            remainingBlockTime--;
            UpdateTimerText();

            if (remainingBlockTime <= 0)
            {
                UnblockForm();
            }
        }

        /// <summary>
        /// Обновляет текст таймера с оставшимся временем блокировки.
        /// </summary>
        private void UpdateTimerText()
        {
            tbTimer.Text = $"До разблокировки осталось: {remainingBlockTime} сек.";
        }

        /// <summary>
        /// Разблокирует форму авторизации после истечения времени блокировки.
        /// Сбрасывает счетчик попыток и скрывает таймер.
        /// </summary>
        private void UnblockForm()
        {
            blockTimer.Stop();
            isBlocked = false;
            attempts = 0;
            captchaRequired = false;

            tbLogin.IsEnabled = true;
            tbPassword.IsEnabled = true;
            tbCaptcha.IsEnabled = true;
            btnEnter.IsEnabled = true;
            btnEnterGuest.IsEnabled = true;

            tbTimer.Visibility = Visibility.Collapsed;

            ResetForm();
        }

        /* 
         * =========================================================================
         * Восстановление пароля
         * =========================================================================
         * Метод обрабатывает запрос на восстановление пароля через email.
         * Отправляет код подтверждения и позволяет установить новый пароль.
         */

        /// <summary>
        /// Обработчик нажатия кнопки "Забыли пароль?".
        /// Запускает процесс восстановления пароля через email.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            // Создаем и показываем диалог ввода email
            var recoveryDialog = new PasswordRecoveryDialog();

            // Проверяем что пользователь подтвердил ввод email
            if (recoveryDialog.ShowDialog() == true)
            {
                // Получаем введенный email
                string email = recoveryDialog.EnteredEmail;

                using (var db = new AutobaseEntities())
                {
                    var user = db.Users.FirstOrDefault(u => u.Email == email);
                    if (user == null)
                    {
                        MessageBox.Show("Пользователь с таким email не найден",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Отправляем код восстановления на указанный email
                bool codeSent = passwordRecoveryService.SendRecoveryCode(email);
                if (!codeSent)
                {
                    MessageBox.Show("Не удалось отправить код на указанный email",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Создаем и показываем диалог ввода кода подтверждения
                var codeDialog = new CodeVerificationDialog();

                // Проверяем что пользователь ввел код
                if (codeDialog.ShowDialog() == true)
                {
                    // Получаем введенный код
                    string enteredCode = codeDialog.EnteredCode;

                    // Проверяем правильность кода
                    if (passwordRecoveryService.VerifyCode(enteredCode))
                    {
                        // Создаем и показываем диалог ввода нового пароля
                        var resetDialog = new ResetPasswordDialog();

                        // Проверяем что пользователь подтвердил новый пароль
                        if (resetDialog.ShowDialog() == true)
                        {
                            // Получаем новый пароль
                            string newPassword = resetDialog.NewPassword;

                            // Сбрасываем пароль в базе данных
                            bool success = passwordRecoveryService.ResetPassword(newPassword);

                            if (success)
                            {
                                MessageBox.Show("Пароль успешно изменён! Теперь вы можете войти с новым паролем",
                                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            else
                            {
                                MessageBox.Show("Не удалось изменить пароль",
                                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Неверный код подтверждения",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }
    }
}