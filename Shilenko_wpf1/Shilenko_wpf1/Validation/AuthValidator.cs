using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Shilenko_wpf1.Validators
{
    /* 
     * =========================================================================
     * Модель валидации авторизации
     * =========================================================================
     * Содержит данные формы входа с атрибутами валидации.
     * Используется классом AuthValidator для проверки корректности ввода.
     */

    /// <summary>
    /// Модель данных для валидации формы авторизации.
    /// Содержит email, пароль и данные капчи с атрибутами проверки.
    /// </summary>
    public class AuthValidationModel
    {
        /// <summary>
        /// Email адрес пользователя (логин).
        /// Обязательное поле, должно быть в формате email.
        /// </summary>
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Неверный формат email")]
        [StringLength(100, ErrorMessage = "Email не более 100 символов")]
        public string Email { get; set; }

        /// <summary>
        /// Пароль пользователя.
        /// Обязательное поле, от 6 до 50 символов.
        /// </summary>
        [Required(ErrorMessage = "Пароль обязателен")]
        [MinLength(6, ErrorMessage = "Минимум 6 символов")]
        [MaxLength(50, ErrorMessage = "Не более 50 символов")]
        public string Password { get; set; }

        /// <summary>
        /// Введенное пользователем значение капчи.
        /// </summary>
        public string Captcha { get; set; }

        /// <summary>
        /// Ожидаемое значение капчи для сравнения.
        /// </summary>
        public string ExpectedCaptcha { get; set; }

        /// <summary>
        /// Флаг требования ввода капчи (после неудачных попыток).
        /// </summary>
        public bool CaptchaRequired { get; set; }
    }

    /* 
     * =========================================================================
     * Валидатор авторизации
     * =========================================================================
     * Выполняет проверку данных формы входа:
     * - Валидация атрибутов DataAnnotations
     * - Проверка капчи если требуется
     */

    /// <summary>
    /// Класс для валидации данных авторизации.
    /// Проверяет email, пароль и капчу согласно правилам.
    /// </summary>
    public class AuthValidator
    {
        /// <summary>
        /// Выполняет валидацию модели авторизации.
        /// </summary>
        /// <param name="model">Модель с данными формы входа.</param>
        /// <returns>Результат валидации с флагом успеха и списком ошибок.</returns>
        public ValidationResultDto Validate(AuthValidationModel model)
        {
            // Создаем список для сбора ошибок валидации
            var errors = new List<ValidationResult>();
            var context = new ValidationContext(model);

            // Выполняем стандартную валидацию по атрибутам DataAnnotations
            bool isValid = Validator.TryValidateObject(model, context, errors, true);

            /* 
             * Дополнительная проверка капчи
             * Выполняется только если флаг CaptchaRequired = true
             * (после нескольких неудачных попыток входа)
             */
            if (model.CaptchaRequired)
            {
                // Проверка на пустое значение капчи
                if (string.IsNullOrWhiteSpace(model.Captcha))
                    errors.Add(new ValidationResult(
                        "Введите капчу", new[] { "Captcha" }));
                // Проверка на совпадение с ожидаемым значением
                else if (model.Captcha != model.ExpectedCaptcha?.Replace("  ", " "))
                    errors.Add(new ValidationResult(
                        "Неверная капча", new[] { "Captcha" }));
            }

            // Возвращаем результат валидации
            return new ValidationResultDto
            {
                IsValid = isValid && errors.Count == 0,
                Errors = errors.Select(e => e.ErrorMessage).ToList()
            };
        }
    }
}