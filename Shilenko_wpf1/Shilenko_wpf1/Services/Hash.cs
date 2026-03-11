using System;
using System.Security.Cryptography;
using System.Text;

namespace Shilenko_wpf1.Services
{
    /// <summary>
    /// Статический класс для хеширования паролей.
    /// Использует алгоритм SHA256 для создания безопасных хешей.
    /// </summary>
    public static class Hash
    {
        /* 
         * =========================================================================
         * Метод хеширования пароля
         * =========================================================================
         * Преобразует пароль в хеш SHA256 для безопасного хранения в базе данных.
         * Хеш используется вместе с паролем в открытом виде для дополнительной
         * безопасности.
         */

        /// <summary>
        /// Хеширует пароль используя алгоритм SHA256.
        /// </summary>
        /// <param name="password">Пароль для хеширования.</param>
        /// <returns>Хеш пароля в виде строки HEX (64 символа).</returns>
        public static string HashPassword(string password)
        {
            // Создаем экземпляр хеш-функции SHA256
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Преобразуем пароль в массив байтов (UTF-8 кодировка)
                byte[] sourceBytePassword = Encoding.UTF8.GetBytes(password);

                // Вычисляем хеш от массива байтов
                byte[] hash = sha256Hash.ComputeHash(sourceBytePassword);

                // Преобразуем хеш в строку HEX формата (убираем дефисы)
                return BitConverter.ToString(hash).Replace("-", String.Empty);
            }
        }
    }
}