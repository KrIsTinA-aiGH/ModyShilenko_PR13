using Shilenko_wpf1.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace Shilenko_wpf1.Pages
{
    /// <summary>
    /// Страница отображения списка сотрудников с функциями фильтрации, 
    /// поиска и печати документов в формате PDF.
    /// </summary>
    public partial class EmployeesList : Page
    {
        /// <summary>
        /// Контекст базы данных для работы с сущностями.
        /// </summary>
        private AutobaseEntities _db;

        /// <summary>
        /// Список всех сотрудников для фильтрации на клиенте.
        /// </summary>
        private List<Employees> _allEmployees;

        /// <summary>
        /// Инициализирует новый экземпляр страницы EmployeesList.
        /// Загружает данные при создании страницы.
        /// </summary>
        public EmployeesList()
        {
            InitializeComponent();
            LoadData();
        }

        /// <summary>
        /// Обработчик события загрузки страницы.
        /// Обновляет данные при каждом открытии страницы.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        /// <summary>
        /// Загружает данные о сотрудниках из базы данных.
        /// Инициализирует фильтр должностей и обновляет статус.
        /// </summary>
        private void LoadData()
        {
            try
            {
                // Освобождаем ресурсы предыдущего контекста
                if (_db != null)
                {
                    _db.Dispose();
                }

                // Создаем новый контекст базы данных
                _db = new AutobaseEntities();

                // Загружаем сотрудников с связанными данными о должностях
                _allEmployees = _db.Employees.Include("EmployeePositions").ToList();

                // Привязываем данные к ListView внутри FlowDocument
                lvEmployees.ItemsSource = _allEmployees;

                // Заполняем фильтр должностей
                var positions = _db.EmployeePositions.ToList();
                cmbPositionFilter.Items.Clear();
                cmbPositionFilter.Items.Add("Все должности");
                foreach (var pos in positions)
                {
                    cmbPositionFilter.Items.Add(pos.PositionName);
                }
                cmbPositionFilter.SelectedIndex = 0;

                UpdateStatus();
            }
            catch (Exception ex)
            {
                // Обработка ошибок загрузки данных
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        /// <summary>
        /// Обновляет текстовое поле статуса с количеством найденных сотрудников.
        /// </summary>
        private void UpdateStatus()
        {
            int count = lvEmployees.Items.Count;
            tbStatus.Text = $"Найдено сотрудников: {count}";
        }

        /// <summary>
        /// Обработчик изменения текста в поле поиска.
        /// Применяет фильтрацию при вводе текста.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Обработчик изменения выбранной должности в фильтре.
        /// Применяет фильтрацию по должности.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void cmbPositionFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Применяет фильтры к списку сотрудников.
        /// Фильтрация осуществляется по ФИО и должности.
        /// </summary>
        private void ApplyFilters()
        {
            if (_allEmployees == null) return;

            var filtered = _allEmployees.AsEnumerable();

            // Применяем поиск по ФИО
            string searchText = txtSearch.Text?.ToLower();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(emp =>
                    (emp.LastName?.ToLower().Contains(searchText) ?? false) ||
                    (emp.FirstName?.ToLower().Contains(searchText) ?? false) ||
                    ((emp.LastName + " " + emp.FirstName).ToLower().Contains(searchText)));
            }

            // Применяем фильтр по должности
            if (cmbPositionFilter.SelectedIndex > 0)
            {
                string selectedPosition = cmbPositionFilter.SelectedItem.ToString();
                filtered = filtered.Where(emp =>
                    emp.EmployeePositions?.PositionName == selectedPosition);
            }

            lvEmployees.ItemsSource = filtered.ToList();
            UpdateStatus();
        }

        /// <summary>
        /// Обработчик нажатия кнопки добавления сотрудника.
        /// Переходит на страницу создания нового сотрудника.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EmployeeEdit(null));
        }

        /// <summary>
        /// Обработчик двойного клика по элементу списка сотрудников.
        /// Переходит на страницу редактирования выбранного сотрудника.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void lvEmployees_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedEmployee = lvEmployees.SelectedItem as Employees;
            if (selectedEmployee != null)
            {
                NavigationService.Navigate(new EmployeeEdit(selectedEmployee));
            }
        }

        /* 
         * =========================================================================
         * ЗАДАНИЕ 1: Печать списка сотрудников (FlowDocumentReader -> PDF)
         * =========================================================================
         * Метод реализует функционал печати списка сотрудников через стандартный
         * диалог печати Windows. Пользователь может выбрать принтер "Microsoft Print 
         * to PDF" для сохранения документа в формате PDF.
         */

        /// <summary>
        /// Обработчик нажатия кнопки "Печать списка".
        /// Печатает содержимое FlowDocumentReader в PDF формат.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void PrintListButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем FlowDocument из FlowDocumentReader
            FlowDocument doc = flowDocumentReader.Document;
            if (doc == null)
            {
                MessageBox.Show("Документ не найден.");
                return;
            }

            // Создаем диалог печати
            PrintDialog printDialog = new PrintDialog();

            // Пользователю рекомендуется выбрать принтер "Microsoft Print to PDF"
            if (printDialog.ShowDialog() == true)
            {
                // Сохраняем оригинальные значения для восстановления после печати
                double originalPageHeight = doc.PageHeight;
                double originalPageWidth = doc.PageWidth;
                Thickness originalPadding = doc.PagePadding;
                double originalColumnGap = doc.ColumnGap;
                double originalColumnWidth = doc.ColumnWidth;

                // Устанавливаем параметры для печати под размер области печати
                doc.PageHeight = printDialog.PrintableAreaHeight;
                doc.PageWidth = printDialog.PrintableAreaWidth;
                doc.PagePadding = new Thickness(40);
                doc.ColumnGap = 0;
                doc.ColumnWidth = printDialog.PrintableAreaWidth;

                try
                {
                    // Печатаем документ. FlowDocument реализует интерфейс 
                    // IDocumentPaginatorSource, который предоставляет DocumentPaginator
                    IDocumentPaginatorSource idpSource = doc;
                    printDialog.PrintDocument(idpSource.DocumentPaginator, "Список сотрудников");
                    MessageBox.Show("Список успешно отправлен на печать (или сохранен в PDF).",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка печати: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    // Восстанавливаем оригинальные параметры документа для отображения на экране
                    doc.PageHeight = originalPageHeight;
                    doc.PageWidth = originalPageWidth;
                    doc.PagePadding = originalPadding;
                    doc.ColumnGap = originalColumnGap;
                    doc.ColumnWidth = originalColumnWidth;
                }
            }
        }

        /* 
         * =========================================================================
         * ЗАДАНИЕ 2: Печать индивидуального документа (Личная карточка сотрудника)
         * =========================================================================
         * Метод создает персональный документ с данными выбранного сотрудника.
         * Документ формируется программно с использованием элементов FlowDocument
         * (параграфы, таблицы) и отправляется на печать/сохранение в PDF.
         */

        /// <summary>
        /// Обработчик нажатия кнопки "Печать карточки сотрудника".
        /// Создает и печатает индивидуальный документ с данными сотрудника.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void PrintEmployeeCard_Click(object sender, RoutedEventArgs e)
        {
            var selectedEmployee = lvEmployees.SelectedItem as Employees;

            if (selectedEmployee == null)
            {
                MessageBox.Show("Выберите сотрудника для печати карточки.",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Создаем новый FlowDocument программно
            FlowDocument doc = new FlowDocument();
            doc.PagePadding = new Thickness(50);
            doc.ColumnWidth = 500; // Фиксированная ширина для карточки
            doc.FontFamily = new FontFamily("Segoe UI");
            doc.FontSize = 14;

            // Заголовок документа
            Paragraph title = new Paragraph(new Run("ЛИЧНАЯ КАРТОЧКА СОТРУДНИКА"));
            title.FontSize = 20;
            title.FontWeight = FontWeights.Bold;
            title.TextAlignment = TextAlignment.Center;
            title.Margin = new Thickness(0, 0, 0, 20);
            doc.Blocks.Add(title);

            // Таблица с данными сотрудника
            Table table = new Table();
            table.Columns.Add(new TableColumn() { Width = new GridLength(150) });
            table.Columns.Add(new TableColumn() { Width = new GridLength(1, GridUnitType.Star) });

            // Добавляем строки таблицы с данными
            AddTableRow(table, "ФИО:", $"{selectedEmployee.LastName} {selectedEmployee.FirstName}");
            AddTableRow(table, "Должность:", selectedEmployee.EmployeePositions?.PositionName ?? "Не указана");
            AddTableRow(table, "Дата приема:",selectedEmployee.HireDate != null? ((DateTime)selectedEmployee.HireDate).ToShortDateString(): "Не указана");
            AddTableRow(table, "Телефон:", selectedEmployee.Phone ?? "Не указан");
            AddTableRow(table, "Email:", selectedEmployee.Email ?? "Не указан");

            // Добавляем таблицу в документ
            doc.Blocks.Add(table);

            // Подпись документа
            Paragraph footer = new Paragraph(new Run("Документ сгенерирован автоматически."));
            footer.FontSize = 10;
            footer.FontStyle = FontStyles.Italic;
            footer.TextAlignment = TextAlignment.Right;
            footer.Margin = new Thickness(0, 20, 0, 0);
            doc.Blocks.Add(footer);

            // Диалог печати
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                // Настройка размеров под печать
                doc.PageHeight = printDialog.PrintableAreaHeight;
                doc.PageWidth = printDialog.PrintableAreaWidth;
                doc.ColumnWidth = printDialog.PrintableAreaWidth - 100;

                IDocumentPaginatorSource idpSource = doc;
                printDialog.PrintDocument(idpSource.DocumentPaginator,
                    $"Карточка_{selectedEmployee.LastName}");
                MessageBox.Show("Карточка сотрудника успешно отправлена на печать.",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Добавляет строку в таблицу FlowDocument с указанными ключом и значением.
        /// </summary>
        /// <param name="table">Таблица для добавления строки.</param>
        /// <param name="key">Текст ключа (левая ячейка).</param>
        /// <param name="value">Текст значения (правая ячейка).</param>
        private void AddTableRow(Table table, string key, string value)
        {
            TableRow row = new TableRow();

            // Ячейка с ключом (жирный шрифт)
            TableCell cellKey = new TableCell(new Paragraph(new Run(key)));
            cellKey.FontWeight = FontWeights.Bold;
            cellKey.BorderBrush = Brushes.Black;
            cellKey.BorderThickness = new Thickness(1);
            cellKey.Padding = new Thickness(5);

            // Ячейка со значением
            TableCell cellValue = new TableCell(new Paragraph(new Run(value)));
            cellValue.BorderBrush = Brushes.Black;
            cellValue.BorderThickness = new Thickness(1);
            cellValue.Padding = new Thickness(5);

            row.Cells.Add(cellKey);
            row.Cells.Add(cellValue);

            if (table.RowGroups.Count == 0)
                table.RowGroups.Add(new TableRowGroup());

            table.RowGroups[0].Rows.Add(row);
        }
    }
}