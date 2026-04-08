using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR_23_102Budarnyj4.Entity;

namespace PR_23_102Budarnyj4
{
    public partial class MainWindow : Window
    {
        private AISContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new AISContext();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Поиск"
        /// Выполняет поиск групп по названию и сортировку результатов
        /// </summary>
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string searchText = SearchTextBox.Text.Trim();
                string sortType = (SortComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "По возрастанию названия";

                // Запрос через Entity Framework
                var query = _context.Groups.AsQueryable();

                // Фильтрация по названию группы
                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(g => g.Title.Contains(searchText));
                }

                // Сортировка
                if (sortType == "По убыванию названия")
                {
                    query = query.OrderByDescending(g => g.Title);
                }
                else
                {
                    query = query.OrderBy(g => g.Title);
                }

                // Выполнение запроса
                var results = query.ToList();

                // Проверка наличия результатов
                if (results.Count == 0)
                {
                    MessageBox.Show("Результаты поиска отсутствуют.", "Информация",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData.ItemsSource = null;
                }
                else
                {
                    LoadData.ItemsSource = results;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении поиска: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}