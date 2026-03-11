using Shilenko_wpf1.Models;
using System;
using System.Linq;

namespace Shilenko_wpf1.Services
{
    /// <summary>
    /// Сервис для восстановления пароля пользователя через email.
    /// Реализует отправку кода подтверждения, проверку кода и сброс пароля.
    /// </summary>
    public class PasswordRecoveryService
    {
        /// <summary>
        /// Генератор кодов подтверждения для восстановления пароля.
        /// </summary>
        private readonly CodeGenerator codeGenerator;

        /// <summary>
        /// Почтовый сервис для отправки писем с кодом восстановления.
        /// </summary>
        private readonly EmailService emailService;

        /// <summary>
        /// Текущий сгенерированный код подтверждения.
        /// Хранится в памяти до завершения процесса восстановления.
        /// </summary>
        private string currentCode;

        /// <summary>
        /// Email пользователя, для которого выполняется восстановление пароля.
        /// </summary>
        private string currentEmail;

        /// <summary>
        /// Инициализирует новый экземпляр сервиса восстановления пароля.
        /// Создает экземпляры генератора кодов и почтового сервиса.
        /// </summary>
        public PasswordRecoveryService()
        {
            codeGenerator = new CodeGenerator();
            emailService = new EmailService();
        }

        /* 
         * =========================================================================
         * Метод отправки кода восстановления
         * =========================================================================
         * Генерирует новый код, сохраняет email пользователя и отправляет
         * письмо с кодом через EmailService.
         */

        /// <summary>
        /// Отправляет код восстановления пароля на указанный email.
        /// </summary>
        /// <param name="email">Email адрес пользователя для восстановления.</param>
        /// <returns>True если письмо успешно отправлено, иначе false.</returns>
        public bool SendRecoveryCode(string email)
        {
            try
            {
                // Генерируем новый 4-значный код подтверждения
                currentCode = codeGenerator.GenerateCode();

                // Сохраняем email пользователя для последующего использования
                currentEmail = email;

                // Формируем тему и тело письма
                string subject = "Код восстановления пароля";
                string body = $"Ваш код для восстановления пароля: {currentCode}\n" +
                              $"Код действителен в течение текущей сессии.";

                // Отправляем письмо через почтовый сервис и возвращаем результат
                return emailService.SendEmail(email, subject, body);
            }
            catch (Exception)
            {
                // При ошибке возвращаем false
                return false;
            }
        }

        /// <summary>
        /// Проверяет введенный пользователем код подтверждения.
        /// </summary>
        /// <param name="enteredCode">Код введенный пользователем.</param>
        /// <returns>True если код совпадает с текущим, иначе false.</returns>
        public bool VerifyCode(string enteredCode)
        {
            // Проверяем что текущий код существует и совпадает с введенным
            // Сравнение без учета регистра
            return !string.IsNullOrEmpty(currentCode) &&
                   currentCode.Equals(enteredCode, StringComparison.OrdinalIgnoreCase);
        }

        /* 
         * =========================================================================
         * Метод сброса пароля
         * =========================================================================
         * Находит пользователя в базе данных по email и устанавливает новый пароль.
         * Пароль сохраняется как в открытом виде, так и в хешированном (SHA256).
         */

        /// <summary>
        /// Сбрасывает пароль пользователя на новый.
        /// </summary>
        /// <param name="newPassword">Новый пароль для установки.</param>
        /// <returns>True если пароль успешно изменен, иначе false.</returns>
        public bool ResetPassword(string newPassword)
        {
            // Проверяем что email и новый пароль не пустые
            if (string.IsNullOrEmpty(currentEmail) || string.IsNullOrEmpty(newPassword))
                return false;

            try
            {
                using (var db = new AutobaseEntities())
                {
                    // Ищем пользователя в базе данных по email
                    var user = db.Users.FirstOrDefault(u => u.Email == currentEmail);

                    // Если пользователь не найден - возвращаем ошибку
                    if (user == null)
                        return false;

                    // Устанавливаем новый пароль в открытом виде 
                    user.Password = newPassword;

                    // Создаем хеш пароля для безопасности
                    user.PasswordHash = Hash.HashPassword(newPassword);

                    // Сохраняем изменения в базе данных
                    db.SaveChanges();

                    return true;
                }
            }
            catch (Exception)
            {
                // При ошибке возвращаем false
                return false;
            }
        }
    }
}