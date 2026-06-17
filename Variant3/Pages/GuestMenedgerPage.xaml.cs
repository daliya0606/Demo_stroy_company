using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Variant3.Connection;
using Variant3.DBModel;
using Variant3.Windows;

namespace Variant3.Pages
{
    /// <summary>
    /// Логика взаимодействия для GuestMenedgerPage.xaml
    /// </summary>
    public partial class GuestMenedgerPage : Page
    {
        private Clients _currentUser;

        private Roles _currentRole;
        public List<Products> _allProducts { get; set; }
        
        public List<Products> _filteredProducts;
        public List<Manufacturers> manufacturers { get; set; }
        public GuestMenedgerPage(Clients user, Roles role)
        {
            InitializeComponent();
            LoadProduct();
            _currentUser = user;
            _currentRole = role;
            if (_currentUser != null)
            {
                NameBlock.Text = user.FIO;
            }
            if (_currentRole != null)
            {
                if (_currentRole.Id_role == 3)
                {
                    PanelSearch.Visibility = Visibility.Hidden;
                }
                else if(_currentRole.Id_role == 2 || _currentRole.Id_role == 1)
                {
                    GridPanelAdmin.Visibility = Visibility.Visible;
                    if (_currentRole.Id_role == 2)
                    {
                        AddProductBtn.Visibility = Visibility.Hidden;
                        DeleteProductBtn.Visibility = Visibility.Hidden;
                    }
                }
            }
            else
            {
                PanelSearch.Visibility = Visibility.Collapsed;
            }
            
            this.DataContext = this;
        }

        private void LoadProduct()
        {
            try
            {
                _allProducts = ConnectionClass.context.Products.ToList();
                manufacturers = ConnectionClass.context.Manufacturers.ToList();
                manufacturers.Insert(0, new Manufacturers { Id_manufacturer = -1, Name = "Все производители" });
                _filteredProducts = _allProducts;
                FilterBox.SelectedIndex = 0;
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void ApplayFilters()
        {
            var query = _allProducts.AsEnumerable();

            if (FilterBox.SelectedItem is Manufacturers selectedManufacturer && selectedManufacturer.Id_manufacturer != -1)
            {
                query = query.Where(p => p.Id_manufacturer == selectedManufacturer.Id_manufacturer);
            }

            if (!string.IsNullOrEmpty(SearchBox?.Text))
            {
                string searchText = SearchBox.Text.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(searchText) || p.Articule.ToLower().Contains(searchText)
                || p.Categories.Name.ToLower().Contains(searchText) || p.Manufacturers.Name.ToLower().Contains(searchText)
                || p.Suppliers.Name.ToLower().Contains(searchText) || p.Description.ToLower().Contains(searchText)).ToList();
            }

            _filteredProducts = query.ToList();

            if(SortBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string selectedText = selectedItem.Content.ToString();

                switch (selectedText)
                {
                    case "Возрастание":
                        ProductLV.ItemsSource = _filteredProducts.OrderBy(p => p.Quantity).ToList();
                        break;
                    case "Убывание":
                        ProductLV.ItemsSource = _filteredProducts.OrderByDescending(p => p.Quantity).ToList();
                        break;
                    case "Цена":
                        ProductLV.ItemsSource = _filteredProducts.OrderByDescending(p => p.Price).ToList();
                        break;
                    case "Скидка":
                        ProductLV.ItemsSource = _filteredProducts.OrderByDescending(p => p.Skidka).ToList();
                        break;
                    default:
                        ProductLV.ItemsSource = _filteredProducts;
                        break;
                }
            }
            else
            {
                ProductLV.ItemsSource = _filteredProducts;
            }

        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplayFilters();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplayFilters();
        }

        private void FilterBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplayFilters();
        }

        private void AddProductBtn_Click(object sender, RoutedEventArgs e)
        {
            AddProductWindow addProductWindow = new AddProductWindow();
            addProductWindow.ProductSaved += (s, ev) => {
                LoadProduct();      // Перезагружаем список
                ApplayFilters();    // Применяем фильтры
            };
            addProductWindow.Show();
        }

        private void DeleteProductBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ProductLV.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите товар для удаления", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var selectedProduct = ProductLV.SelectedItem as Products;
                if (selectedProduct == null) return;

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить товар \"{selectedProduct.Name}\"?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.No) return;

                ConnectionClass.context.Products.Remove(selectedProduct);
                ConnectionClass.context.SaveChanges();

                LoadProduct();
                ApplayFilters();

                MessageBox.Show("Товар успешно удален!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении товара: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProductLV_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ProductLV.SelectedItem == null) return;
            var SelectedProduct = ProductLV.SelectedItem as Products;
            if (SelectedProduct == null) return;
            if (_currentRole == null || (_currentRole.Id_role != 1 && _currentRole.Id_role != 2))
            {
                MessageBox.Show("У вас нет прав для редактирования товаров", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            AddProductWindow editWindow = new AddProductWindow(SelectedProduct);
            editWindow.ProductSaved += (s, ev) => {
                LoadProduct();      // Перезагружаем список
                ApplayFilters();    // Применяем фильтры
            };
            editWindow.ShowDialog();

        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage(_currentUser));
        }
    }
}
