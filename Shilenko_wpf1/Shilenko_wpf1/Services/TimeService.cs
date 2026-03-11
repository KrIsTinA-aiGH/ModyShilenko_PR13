using Shilenko_wpf1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace Shilenko_wpf1.Services
{
    /// <summary>
    /// Статический класс для работы со временем и определения типа пользователя.
    /// Предоставляет методы для приветствия, проверки рабочего времени
    /// и определения роли пользователя (сотрудник/клиент).
    /// </summary>
    public static class TimeService
    {
        /* 
         * =========================================================================
         * Методы приветствия по времени суток
         * =========================================================================
         * Определяет время суток и возвращает соответствующее приветствие.
         * Рабочее время: 10:00 - 19:00
         */

        /// <summary>
        /// Возвращает приветствие в зависимости от текущего времени суток.
        /// </summary>
        /// <returns>Строка с приветствием (Доброе утро/день/вечер).</returns>
        public static string GetTimeBasedGreeting()
        {
            // Получаем текущее время суток
            var currentTime = DateTime.Now.TimeOfDay;

            // Утро: 10:00 - 12:00
            if (currentTime >= new TimeSpan(10, 0, 0) && currentTime <= new TimeSpan(12, 0, 0))
                return "Доброе утро!";
            // День: 12:01 - 17:00
            else if (currentTime >= new TimeSpan(12, 1, 0) && currentTime <= new TimeSpan(17, 0, 0))
                return "Добрый день!";
            // Вечер: 17:01 - 19:00
            else if (currentTime >= new TimeSpan(17, 1, 0) && currentTime <= new TimeSpan(19, 0, 0))
                return "Добрый вечер!";
            // Остальное время
            else
                return "Добро пожаловать!";
        }

        /// <summary>
        /// Проверяет, находится ли текущее время в рабочем интервале (10:00-19:00).
        /// Используется для ограничения доступа сотрудников вне рабочего времени.
        /// </summary>
        /// <returns>True если текущее время в рабочем интервале, иначе false.</returns>
        public static bool IsWithinWorkingHours()
        {
            // Получаем текущее время суток
            var currentTime = DateTime.Now.TimeOfDay;

            // Проверяем попадание в рабочий интервал
            return currentTime >= new TimeSpan(10, 0, 0) && currentTime <= new TimeSpan(19, 0, 0);
        }

        /* 
         * =========================================================================
         * Методы получения имени пользователя
         * =========================================================================
         * Извлекает полное имя пользователя из базы данных в зависимости
         * от типа (сотрудник или клиент).
         */

        /// <summary>
        /// Получает полное имя пользователя в зависимости от типа (сотрудник/клиент).
        /// </summary>
        /// <param name="user">Объект пользователя для получения имени.</param>
        /// <returns>Полное имя пользователя или email если имя не найдено.</returns>
        public static string GetFullUserName(Users user)
        {
            // Если пользователь null - возвращаем "Гость"
            if (user == null) return "Гость";

            try
            {
                using (var db = new AutobaseEntities())
                {
                    // Загружаем пользователя с связанными данными
                    var currentUser = db.Users
                        .Include("Employees")
                        .Include("Clients")
                        .FirstOrDefault(u => u.UserID == user.UserID);

                    if (currentUser == null) return user.Email;

                    // Для сотрудников - получаем ФИО
                    if (currentUser.Employees != null)
                    {
                        return GetEmployeeFullName(currentUser.Employees);
                    }
                    // Для клиентов - получаем контактное лицо или компанию
                    else if (currentUser.Clients != null)
                    {
                        return GetClientDisplayName(currentUser.Clients);
                    }
                    // Если тип не определен - возвращаем email
                    else
                    {
                        return user.Email;
                    }
                }
            }
            catch (Exception)
            {
                // При ошибке возвращаем email
                return user.Email;
            }
        }

        /// <summary>
        /// Формирует полное имя сотрудника из фамилии и имени.
        /// </summary>
        /// <param name="employee">Объект сотрудника.</param>
        /// <returns>Полное имя сотрудника (Фамилия Имя).</returns>
        private static string GetEmployeeFullName(Employees employee)
        {
            // Создаем список для частей имени
            var parts = new List<string>();

            // Добавляем фамилию если не пустая
            if (!string.IsNullOrWhiteSpace(employee.LastName))
                parts.Add(employee.LastName);

            // Добавляем имя если не пустое
            if (!string.IsNullOrWhiteSpace(employee.FirstName))
                parts.Add(employee.FirstName);

            // Возвращаем объединенное имя или email если пусто
            return parts.Count > 0 ? string.Join(" ", parts) : employee.Email;
        }

        /// <summary>
        /// Формирует отображаемое имя клиента (контактное лицо или компания).
        /// </summary>
        /// <param name="client">Объект клиента.</param>
        /// <returns>Имя контактного лица, название компании или email.</returns>
        private static string GetClientDisplayName(Clients client)
        {
            // Приоритет: контактное лицо
            if (!string.IsNullOrWhiteSpace(client.ContactPerson))
                return client.ContactPerson;

            // Затем: название компании
            if (!string.IsNullOrWhiteSpace(client.CompanyName))
                return client.CompanyName;

            // В конце: email
            return client.Email;
        }

        /* 
         * =========================================================================
         * Методы определения типа пользователя
         * =========================================================================
         * Проверяют является ли пользователь сотрудником или клиентом
         * путем поиска связанных записей в базе данных.
         */

        /// <summary>
        /// Проверяет является ли пользователь сотрудником.
        /// </summary>
        /// <param name="user">Объект пользователя для проверки.</param>
        /// <returns>True если пользователь является сотрудником, иначе false.</returns>
        public static bool IsEmployee(Users user)
        {
            // Null-проверка
            if (user == null) return false;

            try
            {
                using (var db = new AutobaseEntities())
                {
                    // Ищем пользователя с связанной записью сотрудника
                    var currentUser = db.Users
                        .Include("Employees")
                        .FirstOrDefault(u => u.UserID == user.UserID);

                    // Возвращаем true если запись сотрудника найдена
                    return currentUser?.Employees != null;
                }
            }
            catch
            {
                // При ошибке возвращаем false
                return false;
            }
        }

        /// <summary>
        /// Проверяет является ли пользователь клиентом.
        /// </summary>
        /// <param name="user">Объект пользователя для проверки.</param>
        /// <returns>True если пользователь является клиентом, иначе false.</returns>
        public static bool IsClient(Users user)
        {
            // Null-проверка
            if (user == null) return false;

            try
            {
                using (var db = new AutobaseEntities())
                {
                    // Ищем пользователя с связанной записью клиента
                    var currentUser = db.Users
                        .Include("Clients")
                        .FirstOrDefault(u => u.UserID == user.UserID);

                    // Возвращаем true если запись клиента найдена
                    return currentUser?.Clients != null;
                }
            }
            catch
            {
                // При ошибке возвращаем false
                return false;
            }
        }
    }
}