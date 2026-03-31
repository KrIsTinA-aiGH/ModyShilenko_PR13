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
using Xceed.Words.NET;
using System.IO;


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
            // FlowDocument — это документ с "плавающим" содержимым
            FlowDocument doc = flowDocumentReader.Document;

            // Проверяем, загружен ли документ 
            if (doc == null)
            {
                MessageBox.Show("Документ не найден.");
                return;
            }

            // Создаём экземпляр стандартного диалога печати WPF
            // PrintDialog позволяет пользователю выбрать принтер, настройки бумаги, диапазон страниц и т.д.
            PrintDialog printDialog = new PrintDialog();

            // Открываем модальное окно диалога печати
            // ShowDialog() возвращает true, только если пользователь нажал кнопку "Печать"
            if (printDialog.ShowDialog() == true)
            {

                double originalPageHeight = doc.PageHeight;       // оригинальная высота страницы
                double originalPageWidth = doc.PageWidth;         // оригинальная ширина страницы
                Thickness originalPadding = doc.PagePadding;      // оригинальные отступы страницы
                double originalColumnGap = doc.ColumnGap;         // оригинальное расстояние между колонками 
                double originalColumnWidth = doc.ColumnWidth;     // оригинальная ширина колонки контента  
                doc.PageHeight = printDialog.PrintableAreaHeight; // устанавливаем высоту страницы равной печатной области принтера
                doc.PageWidth = printDialog.PrintableAreaWidth;   // устанавливаем ширину страницы равной печатной области принтера
                doc.PagePadding = new Thickness(40);              // устанавливаем равномерные отступы 40 единиц 
                doc.ColumnGap = 0;                                // убираем промежуток между колонками 
                doc.ColumnWidth = printDialog.PrintableAreaWidth; // делаем ширину колонки равной ширине печатной области

                try
                {

                    IDocumentPaginatorSource idpSource = doc;

                    // Запускаем печать документа
                    // Первый аргумент: idpSource.DocumentPaginator — объект, который построчно подготавливает контент для принтера
                    // Метод PrintDocument — блокирующий: выполнение продолжится только после завершения печати
                    printDialog.PrintDocument(idpSource.DocumentPaginator, "Список сотрудников");


                    MessageBox.Show("Список успешно отправлен на печать (или сохранен в PDF).",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                catch (Exception ex)
                {

                    MessageBox.Show($"Ошибка печати: {ex.Message}",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                finally
                {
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
            AddTableRow(table, "Дата приема:", selectedEmployee.HireDate != null ? ((DateTime)selectedEmployee.HireDate).ToShortDateString() : "Не указана");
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
        /// <summary>
        /// Обработчик нажатия кнопки "Создать договор".
        /// Генерирует трудовой договор на основе выбранного сотрудника используя библиотеку DocX.
        /// </summary>
        private void CreateContractButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. Получаем выбранного сотрудника
            var selectedEmployee = lvEmployees.SelectedItem as Employees;

            if (selectedEmployee == null)
            {
                MessageBox.Show("Выберите сотрудника в списке для создания договора.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка наличия должности (подгружаем явно, если не было включено в список)
            if (selectedEmployee.EmployeePositions == null)
            {
                using (var dbTemp = new AutobaseEntities())
                {
                    selectedEmployee = dbTemp.Employees
                        .Include("EmployeePositions")
                        .FirstOrDefault(emp => emp.EmployeeID == selectedEmployee.EmployeeID);
                }

                if (selectedEmployee?.EmployeePositions == null)
                {
                    MessageBox.Show("У сотрудника не указана должность.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            try
            {
                // 2. Путь к шаблону 
                string appPath = AppDomain.CurrentDomain.BaseDirectory;
                string templatePath = Path.Combine(appPath, "blank-trudovogo-dogovora.docx");

                if (!File.Exists(templatePath))
                {
                    MessageBox.Show($"Шаблон договора не найден:\n{templatePath}\n\nУбедитесь, что файл 'blank-trudovogo-dogovora.docx' добавлен в проект и его свойство 'Копировать в выходную директорию' установлено в 'Копировать при наличии новых файлов'.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 3. Подготовка данных для замены
                var replacements = new Dictionary<string, string>();

                // --- Основные данные ---
                replacements.Add("{ContractNumber}", $"№{selectedEmployee.EmployeeID}-{DateTime.Now.Year}");
                replacements.Add("{City}", "г. Новосибирск");
                replacements.Add("{ContractDate}", DateTime.Now.ToString("dd.MM.yyyy"));
                replacements.Add("{CompanyName}", "ООО «Автобаза»");
                replacements.Add("{DirectorName}", "Петров Петр Петрович");

                string fullName = $"{selectedEmployee.LastName} {selectedEmployee.FirstName}";
                replacements.Add("{EmployeeFullName}", fullName);

                // Должность и работа
                replacements.Add("{PositionName}", selectedEmployee.EmployeePositions.PositionName ?? "Не указана");
                replacements.Add("{WorkPlace}", "г. Новосибирск, ул. Транспортная, д. 1");
                replacements.Add("{HireDate}", selectedEmployee.HireDate.ToString("dd.MM.yyyy"));
                replacements.Add("{ProbationPeriod}", "3");

                // Оклад
                decimal salary = selectedEmployee.EmployeePositions.Salary;
                replacements.Add("{Salary}", salary.ToString("N2"));
              

                // --- Паспортные данные ---
                string GetProp(string name)
                {
                    var prop = typeof(Employees).GetProperty(name);
                    if (prop != null)
                    {
                        var val = prop.GetValue(selectedEmployee);
                        return val?.ToString() ?? "________";
                    }
                    return "________";
                }

                replacements.Add("{PassportSeries}", GetProp("PassportSeries"));
                replacements.Add("{PassportNumber}", GetProp("PassportNumber"));
                replacements.Add("{PassportIssuedBy}", GetProp("PassportIssuedBy"));
                replacements.Add("{PassportAddress}", GetProp("PassportAddress"));

                var dateProp = typeof(Employees).GetProperty("PassportIssueDate");
                string pDate = "________";
                if (dateProp != null)
                {
                    var dateVal = dateProp.GetValue(selectedEmployee) as DateTime?;
                    if (dateVal.HasValue)
                        pDate = dateVal.Value.ToString("dd.MM.yyyy");
                }
                replacements.Add("{PassportIssueDate}", pDate);

                // --- Подписи и реквизиты ---
                replacements.Add("{EmployerSignDate}", DateTime.Now.ToString("dd.MM.yyyy"));
                replacements.Add("{EmployerINN}", "5400000000");
                replacements.Add("{EmployerAddress}", "630000, г. Новосибирск, ул. Транспортная, 1");
                replacements.Add("{EmployeeReceiveDate}", DateTime.Now.ToString("dd.MM.yyyy"));
                replacements.Add("{EmployeeFullNameAgain}", fullName);

                // 4. Формирование пути сохранения (СОХРАНЯЕМ В ПАПКУ С ПРОГРАММОЙ!)
                // Это надежнее, чем рабочий стол, так как нет проблем с правами доступа и OneDrive
                string fileName = $"DOGOVOR_{selectedEmployee.LastName}_{selectedEmployee.FirstName}.docx";
                string savePath = Path.Combine(appPath, fileName);

                // Если файл уже есть от прошлого раза - удаляем его, чтобы создать заново
                if (File.Exists(savePath))
                {
                    try { File.Delete(savePath); } catch { }
                }

                // 5. Генерация документа
                using (DocX document = DocX.Load(templatePath))
                {
                    foreach (var item in replacements)
                    {
                        // Простая замена текста
                        document.ReplaceText(item.Key, item.Value);
                    }

                    // Сохраняем как новый файл
                    document.SaveAs(savePath);
                }

                // 6. ФИНАЛЬНАЯ ПРОВЕРКА И ОТКРЫТИЕ
                if (File.Exists(savePath))
                {
                    long fileSize = new FileInfo(savePath).Length;

                    string message = $"Договор успешно создан!\n";

                    MessageBox.Show(message, "УСПЕХ", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Попытка открыть файл
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(savePath)
                        {
                            UseShellExecute = true
                        });
                    }
                    catch (Exception openEx)
                    {
                        MessageBox.Show($"Файл создан, но не удалось открыть автоматически:\n{openEx.Message}\n\nОткройте файл вручную по пути выше.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    MessageBox.Show($"КРИТИЧЕСКАЯ ОШИБКА!\nФайл НЕ был создан на диске.\n\nПуть попытки сохранения:\n{savePath}\n\nПроверьте антивирус или права доступа к папке:\n{appPath}",
                        "ФАЙЛ НЕ НАЙДЕН", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                string fullError = $"Ошибка при создании договора:\n{ex.Message}";
                if (ex.InnerException != null)
                    fullError += $"\n\nДетали: {ex.InnerException.Message}";

                MessageBox.Show(fullError, "КРИТИЧЕСКАЯ ОШИБКА", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
