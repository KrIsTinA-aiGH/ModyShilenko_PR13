using Microsoft.Win32;
using Shilenko_wpf1.Models;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.IO;
using Shilenko_wpf1.Validators;

namespace Shilenko_wpf1.Pages
{
    /// <summary>
    /// Страница редактирования и добавления сотрудников.
    /// Позволяет создавать новых сотрудников, редактировать существующие,
    /// загружать фотографии и удалять записи из базы данных.
    /// </summary>
    public partial class EmployeeEdit : Page
    {
        /// <summary>
        /// Текущий редактируемый сотрудник.
        /// </summary>
        private Employees _currentEmployee;

        /// <summary>
        /// Контекст базы данных для операций с сотрудниками.
        /// </summary>
        private AutobaseEntities _db;

        /// <summary>
        /// Путь к выбранному изображению сотрудника.
        /// </summary>
        private string _imagePath;

        /// <summary>
        /// Инициализирует новый экземпляр страницы EmployeeEdit.
        /// </summary>
        /// <param name="employee">
        /// Сотрудник для редактирования. Если null, создается новый сотрудник.
        /// </param>
        public EmployeeEdit(Employees employee)
        {
            InitializeComponent();
            _currentEmployee = employee ?? new Employees();
            _db = new AutobaseEntities();
            LoadPositions();
            LoadEmployeeData();
        }

        /// <summary>
        /// Загружает список должностей из базы данных в ComboBox.
        /// </summary>
        private void LoadPositions()
        {
            try
            {
                var positions = _db.EmployeePositions.ToList();
                cmbPosition.ItemsSource = positions;
                cmbPosition.DisplayMemberPath = "PositionName";
                cmbPosition.SelectedValuePath = "PositionID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки должностей: {ex.Message}");
            }
        }

        /// <summary>
        /// Загружает данные сотрудника в поля формы.
        /// Для нового сотрудника устанавливает значения по умолчанию.
        /// </summary>
        private void LoadEmployeeData()
        {
            if (_currentEmployee.EmployeeID == 0) // Новый сотрудник
            {
                tbTitle.Text = "Добавление сотрудника";
                btnDelete.Visibility = Visibility.Collapsed;
                dpHireDate.SelectedDate = DateTime.Today;
                SetDefaultImage();
                txtImagePath.Text = "Изображение не выбрано";

                // Очистка новых полей
                txtPassportSeries.Text = "";
                txtPassportNumber.Text = "";
                txtPassportIssuedBy.Text = "";
                dpPassportIssueDate.SelectedDate = null;
                txtPassportAddress.Text = "";
            }
            else // Редактирование
            {
                tbTitle.Text = "Редактирование сотрудника";
                btnDelete.Visibility = Visibility.Visible;

                // Старые поля
                txtLastName.Text = _currentEmployee.LastName;
                txtFirstName.Text = _currentEmployee.FirstName;
                cmbPosition.SelectedValue = _currentEmployee.PositionID;
                dpHireDate.SelectedDate = _currentEmployee.HireDate;
                txtPhone.Text = _currentEmployee.Phone;
                txtEmail.Text = _currentEmployee.Email;

                // === НОВЫЕ ПОЛЯ: ЗАГРУЗКА ИЗ БД ===
                txtPassportSeries.Text = _currentEmployee.PassportSeries ?? "";
                txtPassportNumber.Text = _currentEmployee.PassportNumber ?? "";
                txtPassportIssuedBy.Text = _currentEmployee.PassportIssuedBy ?? "";
                dpPassportIssueDate.SelectedDate = _currentEmployee.PassportIssueDate;
                txtPassportAddress.Text = _currentEmployee.PassportAddress ?? "";
                // ====================================

                SetDefaultImage();
                txtImagePath.Text = "Изображение не сохранено в базе";
            }

            // Загрузка изображения (код остался прежним)
            if (!string.IsNullOrEmpty(_currentEmployee.PhotoPath))
            {
                try
                {
                    string imagesFolder = GetEmployeeImagesFolder();
                    string imageFullPath = Path.Combine(imagesFolder, _currentEmployee.PhotoPath);
                    if (File.Exists(imageFullPath))
                    {
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(imageFullPath);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();
                        imgPhoto.Source = bitmap;
                        txtImagePath.Text = imageFullPath;
                    }
                    else { SetDefaultImage(); }
                }
                catch { SetDefaultImage(); }
            }
            else { SetDefaultImage(); }
        }

        /// <summary>
        /// Обработчик нажатия кнопки выбора изображения.
        /// Открывает диалог выбора файла и загружает изображение в форму.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*";
            openFileDialog.Title = "Выберите фотографию сотрудника";

            if (openFileDialog.ShowDialog() == true)
            {
                _imagePath = openFileDialog.FileName;
                txtImagePath.Text = _imagePath; // Показываем путь

                try
                {
                    // Загружаем изображение
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(_imagePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    bitmap.Freeze(); // Делаем изображение потокобезопасным

                    imgPhoto.Source = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось загрузить изображение: {ex.Message}",
                                   "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    SetDefaultImage();
                }
            }
        }

        /// <summary>
        /// Устанавливает изображение по умолчанию (заглушку).
        /// Используется когда фото сотрудника не загружено.
        /// </summary>
        private void SetDefaultImage()
        {
            try
            {
                var defaultImage = new BitmapImage();
                defaultImage.BeginInit();
                defaultImage.UriSource = new Uri("pack://application:,,,/Resources/picture.png");
                defaultImage.CacheOption = BitmapCacheOption.OnLoad;
                defaultImage.EndInit();
                defaultImage.Freeze();

                imgPhoto.Source = defaultImage;
            }
            catch
            {
                // Если файл по умолчанию не найден, используем пустой источник
                imgPhoto.Source = null;
            }
        }

        /* 
         * =========================================================================
         * Сохранение данных сотрудника
         * =========================================================================
         * Метод выполняет валидацию данных, сохраняет сотрудника в базу данных
         * и копирует изображение в папку EmployeeImages если оно выбрано.
         */

        /// <summary>
        /// Обработчик нажатия кнопки сохранения.
        /// Выполняет валидацию и сохранение данных сотрудника в базу данных.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var model = new EmployeeValidationModel
            {
                LastName = txtLastName.Text?.Trim(),
                FirstName = txtFirstName.Text?.Trim(),
                PositionID = cmbPosition.SelectedValue as int?,
                HireDate = dpHireDate.SelectedDate,
                Phone = txtPhone.Text?.Trim(),
                Email = txtEmail.Text?.Trim(),
                ImagePath = _imagePath
            };

            var validator = new EmployeeValidator();
            var result = validator.Validate(model);

            if (!result.IsValid)
            {
                MessageBox.Show($"Ошибки:\n{result.ErrorMessage}",
                                "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
                errors.AppendLine("Введите фамилию");
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                errors.AppendLine("Введите имя");
            if (cmbPosition.SelectedItem == null)
                errors.AppendLine("Выберите должность");
            if (dpHireDate.SelectedDate == null)
                errors.AppendLine("Выберите дату приёма");
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
                errors.AppendLine("Введите email");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // Заполняем старые данные
                _currentEmployee.LastName = txtLastName.Text;
                _currentEmployee.FirstName = txtFirstName.Text;
                _currentEmployee.PositionID = (int)cmbPosition.SelectedValue;
                _currentEmployee.HireDate = dpHireDate.SelectedDate.Value;
                _currentEmployee.Phone = txtPhone.Text;
                _currentEmployee.Email = txtEmail.Text;

                // === НОВЫЕ ПОЛЯ: СОХРАНЕНИЕ В БД ===
                _currentEmployee.PassportSeries = txtPassportSeries.Text.Trim();
                _currentEmployee.PassportNumber = txtPassportNumber.Text.Trim();
                _currentEmployee.PassportIssuedBy = txtPassportIssuedBy.Text.Trim();
                _currentEmployee.PassportIssueDate = dpPassportIssueDate.SelectedDate;
                _currentEmployee.PassportAddress = txtPassportAddress.Text.Trim();
                // ====================================

                // Сохранение в БД (логика осталась прежней)
                if (_currentEmployee.EmployeeID == 0)
                {
                    _db.Employees.Add(_currentEmployee);
                }

                _db.SaveChanges(); // Сохраняем чтобы получить EmployeeID для новых

                // Если выбрано новое изображение, сохраняем его
                if (!string.IsNullOrEmpty(_imagePath) && File.Exists(_imagePath))
                {
                    string imagesFolder = GetEmployeeImagesFolder();

                    // Создаем уникальное имя файла
                    string fileName = $"emp_{_currentEmployee.EmployeeID}_{Guid.NewGuid():N}{Path.GetExtension(_imagePath)}";
                    string destinationPath = Path.Combine(imagesFolder, fileName);

                    // Копируем файл
                    File.Copy(_imagePath, destinationPath, true);

                    // Сохраняем только имя файла в базу (без полного пути)
                    _currentEmployee.PhotoPath = fileName;

                    // Обновляем запись в базе
                    var employeeInDb = _db.Employees.Find(_currentEmployee.EmployeeID);
                    if (employeeInDb != null)
                    {
                        employeeInDb.PhotoPath = fileName;
                        _db.SaveChanges();
                    }

                    MessageBox.Show($"Изображение сохранено", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else if (_currentEmployee.EmployeeID > 0) // Редактирование существующего
                {
                    // Обновляем другие данные для существующего сотрудника
                    var employeeInDb = _db.Employees.Find(_currentEmployee.EmployeeID);
                    if (employeeInDb != null)
                    {
                        employeeInDb.LastName = _currentEmployee.LastName;
                        employeeInDb.FirstName = _currentEmployee.FirstName;
                        employeeInDb.PositionID = _currentEmployee.PositionID;
                        employeeInDb.HireDate = _currentEmployee.HireDate;
                        employeeInDb.Phone = _currentEmployee.Phone;
                        employeeInDb.Email = _currentEmployee.Email;
                        _db.SaveChanges();
                    }
                }

                MessageBox.Show("Данные сохранены успешно", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Возвращает путь к папке для хранения изображений сотрудников.
        /// Создает папку если она не существует.
        /// </summary>
        /// <returns>Полный путь к папке EmployeeImages.</returns>
        private string GetEmployeeImagesFolder()
        {
            // Путь к исполняемому файлу
            string appPath = AppDomain.CurrentDomain.BaseDirectory;
            string imagesFolder = Path.Combine(appPath, "EmployeeImages");

            // Создаем папку если ее нет
            if (!Directory.Exists(imagesFolder))
            {
                Directory.CreateDirectory(imagesFolder);
            }

            return imagesFolder;
        }

        /// <summary>
        /// Обработчик нажатия кнопки удаления сотрудника.
        /// Удаляет сотрудника из базы данных после подтверждения.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите удалить этого сотрудника?",
                 "Подтверждение удаления", MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var employeeToDelete = _db.Employees.Find(_currentEmployee.EmployeeID);
                    if (employeeToDelete != null)
                    {
                        _db.Employees.Remove(employeeToDelete);
                        _db.SaveChanges();
                        MessageBox.Show("Сотрудник удален", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        NavigationService.GoBack();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки отмены.
        /// Возвращает на предыдущую страницу без сохранения изменений.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}