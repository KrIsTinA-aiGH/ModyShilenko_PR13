using System.Collections.Generic;
using System.Linq;

namespace Shilenko_wpf1.Validators
{
    /// <summary>
    /// Класс-обертка для результатов валидации.
    /// Содержит информацию об успешности валидации и список ошибок.
    /// Переименован из ValidationResult для избежания конфликтов с System.ComponentModel.DataAnnotations.
    /// </summary>
    public class ValidationResultDto
    {
        /// <summary>
        /// Флаг успешности валидации.
        /// True если все проверки пройдены, иначе false.
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Список сообщений об ошибках валидации.
        /// </summary>
        public List<string> Errors { get; set; } = new List<string>();

        /// <summary>
        /// Получает все ошибки в виде одной строки, разделенной переносами строк.
        /// Используется для отображения пользователю в MessageBox.
        /// </summary>
        public string ErrorMessage => string.Join("\n", Errors);

        /// <summary>
        /// Инициализирует новый экземпляр результата валидации.
        /// По умолчанию устанавливает IsValid = true.
        /// </summary>
        public ValidationResultDto()
        {
            IsValid = true;
        }
    }
}