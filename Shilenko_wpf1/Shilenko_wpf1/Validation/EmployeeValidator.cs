using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;

namespace Shilenko_wpf1.Validators
{
    /* 
     * =========================================================================
     * Модель валидации сотрудника
     * =========================================================================
     * Содержит данные формы редактирования сотрудника с атрибутами валидации.
     * Используется классом EmployeeValidator для проверки корректности ввода.
     */

    /// <summary>
    /// Модель данных для валидации формы редактирования сотрудника.
    /// Содержит ФИО, должность, дату приема, контакты с атрибутами проверки.
    /// </summary>
    public class EmployeeValidationModel
    {
        /// <summary>
        /// Фамилия сотрудника.
        /// Обязательное поле, от 2 до 50 символов.
        /// </summary>
        [Required(ErrorMessage = "Фамилия обязательна")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "От 2 до 50 символов")]
        public string LastName { get; set; }

        /// <summary>
        /// Имя сотрудника.
        /// Обязательное поле, от 2 до 50 символов.
        /// </summary>
        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "От 2 до 50 символов")]
        public string FirstName { get; set; }

        /// <summary>
        /// Идентификатор должности сотрудника.
        /// Обязательное поле.
        /// </summary>
        [Required(ErrorMessage = "Выберите должность")]
        public int? PositionID { get; set; }

        /// <summary>
        /// Дата приема сотрудника на работу.
        /// Обязательное поле.
        /// </summary>
        [Required(ErrorMessage = "Укажите дату приема")]
        public DateTime? HireDate { get; set; }

        /// <summary>
        /// Телефон сотрудника.
        /// Должен быть в формате телефона.
        /// </summary>
        [Phone(ErrorMessage = "Неверный формат телефона")]
        public string Phone { get; set; }

        /// <summary>
        /// Email адрес сотрудника.
        /// Обязательное поле, должно быть в формате email.
        /// </summary>
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Неверный формат email")]
        public string Email { get; set; }

        /// <summary>
        /// Путь к файлу изображения сотрудника.
        /// </summary>
        public string ImagePath { get; set; }
    }

    /* 
     * =========================================================================
     * Валидатор сотрудника
     * =========================================================================
     * Выполняет проверку данных формы редактирования:
     * - Валидация атрибутов DataAnnotations
     * - Проверка даты приема (не в будущем)
     * - Проверка размера изображения (не более 5MB)
     */

    /// <summary>
    /// Класс для валидации данных сотрудника.
    /// Проверяет ФИО, должность, дату, контакты и изображение.
    /// </summary>
    public class EmployeeValidator
    {
        /// <summary>
        /// Выполняет валидацию модели сотрудника.
        /// </summary>
        /// <param name="model">Модель с данными сотрудника.</param>
        /// <returns>Результат валидации с флагом успеха и списком ошибок.</returns>
        public ValidationResultDto Validate(EmployeeValidationModel model)
        {
            // Создаем список для сбора ошибок валидации
            var errors = new List<ValidationResult>();
            var context = new ValidationContext(model);

            // Выполняем стандартную валидацию по атрибутам DataAnnotations
            bool isValid = Validator.TryValidateObject(model, context, errors, true);

            /* 
             * Дополнительные бизнес-правила валидации
             * Не покрываются стандартными атрибутами DataAnnotations
             */

            // Проверка: дата приема не может быть в будущем
            if (model.HireDate.HasValue && model.HireDate > DateTime.Now)
                errors.Add(new ValidationResult(
                    "Дата приема не может быть в будущем", new[] { "HireDate" }));

            // Проверка: размер изображения не должен превышать 5MB
            if (!string.IsNullOrEmpty(model.ImagePath) && File.Exists(model.ImagePath))
            {
                var fileInfo = new FileInfo(model.ImagePath);
                if (fileInfo.Length > 5 * 1024 * 1024)
                    errors.Add(new ValidationResult(
                        "Размер изображения не должен превышать 5MB", new[] { "ImagePath" }));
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