using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Navigation;
using sommer_al.Models;

namespace sommer_al.Pages
{
    public partial class ProductsPrintPage : Page
    {
        private ProgramModPR5Entities3 db;
        private Users _currentUser;
        private Dictionary<int, string> _seasonMap = new Dictionary<int, string>
        {
            { 1, "Зима" },
            { 2, "Весна" },
            { 3, "Лето" },
            { 4, "Осень" }
        };

        public ProductsPrintPage(Users user)
        {
            InitializeComponent();
            _currentUser = user;
            db = ProgramModPR5Entities3.GetContext();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCatalogData();
        }

        private string GetSeasonName(int? seasonId)
        {
            if (seasonId.HasValue && _seasonMap.ContainsKey(seasonId.Value))
                return _seasonMap[seasonId.Value];
            return "Не указан";
        }

        private void LoadCatalogData()
        {
            try
            {
                txtCurrentDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
                var products = db.ShoeModels.ToList();

                if (products.Count == 0)
                {
                    MessageBox.Show("Нет товаров для отображения в каталоге.", "Информация",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                tableRows.Rows.Clear();
                int counter = 1;

                foreach (var product in products)
                {
                    TableRow row = new TableRow();

                    // №
                    AddCellToRow(row, counter.ToString(), TextAlignment.Center);

                    // Наименование
                    AddCellToRow(row, product.ShoeModelName ?? "-");

                    // Артикул
                    AddCellToRow(row, product.Article ?? "-");

                    // Сезон
                    AddCellToRow(row, GetSeasonName(product.SeasonID));

                    // Описание
                    string description = product.ModelDescription ?? "-";
                    if (description.Length > 50)
                        description = description.Substring(0, 47) + "...";
                    AddCellToRow(row, description);

                    // Цена
                    string price = product.Price.HasValue ? $"{product.Price.Value:N2} ₽" : "-";
                    AddCellToRow(row, price, TextAlignment.Right);

                    tableRows.Rows.Add(row);
                    counter++;
                }

                txtTotalItems.Text = products.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки каталога: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddCellToRow(TableRow row, string text, TextAlignment alignment = TextAlignment.Left)
        {
            Paragraph paragraph = new Paragraph(new Run(text));
            paragraph.TextAlignment = alignment;

            TableCell cell = new TableCell(paragraph)
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0.5),
                Padding = new Thickness(5),
                TextAlignment = alignment
            };

            row.Cells.Add(cell);
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FlowDocument doc = catalogDocument;
                if (doc == null)
                {
                    MessageBox.Show("Документ не найден.");
                    return;
                }

                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    IDocumentPaginatorSource idpSource = doc;
                    DocumentPaginator paginator = idpSource.DocumentPaginator;
                    printDialog.PrintDocument(paginator, "Каталог товаров");

                    MessageBox.Show("Каталог успешно отправлен на печать.", "Успешно",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при печати каталога: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}