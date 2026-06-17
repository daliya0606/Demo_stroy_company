using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
using System.Windows.Shapes;
using Variant3.Connection;
using Variant3.DBModel;

namespace Variant3.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddProductWindow.xaml
    /// </summary>
    public partial class AddProductWindow : Window
    {
        public static List<Categories> categories {  get; set; }
        public static List<Manufacturers> manufacturers { get; set; }
        public static List<Suppliers> suppliers { get; set; }
        public static List<Edin_Izm> edin_Izms { get; set; }

        private string _selectedPhototPath = null;

        private Products editProduct = null;

        private bool _isEditMode = false;

        public event EventHandler ProductSaved;

        public AddProductWindow()
        {
            InitializeComponent();
            Title = "Добавление товара";
            LoadDataComboBox();
            this.DataContext = this;
        }

        public AddProductWindow(Products products)
        {
            InitializeComponent();
            editProduct = products;
            _isEditMode = true;
            Title = "Редактирование товара";
            LoadDataComboBox();
            this.DataContext = this;
            LoadProduct();
        }

        private void LoadDataComboBox()
        {
            categories = ConnectionClass.context.Categories.ToList();
            manufacturers = ConnectionClass.context.Manufacturers.ToList();
            suppliers = ConnectionClass.context.Suppliers.ToList();
            edin_Izms = ConnectionClass.context.Edin_Izm.ToList();
        }
        private void LoadProduct()
        {
            if (editProduct == null) return;

            NameBox.Text = editProduct.Name;
            DescriptionBox.Text = editProduct.Description;
            PriceBox.Text = editProduct.Price.ToString();
            DiscountBox.Text = editProduct.Skidka.ToString();
            CountBox.Text = editProduct.Quantity.ToString();

            CategoryBox.SelectedItem = categories.FirstOrDefault(c => c.Id_categorie == editProduct.Id_categorie);
            ManufBox.SelectedItem = manufacturers.FirstOrDefault(m => m.Id_manufacturer == editProduct.Id_manufacturer);
            SupplBox.SelectedItem = suppliers.FirstOrDefault(s => s.Id_supplier == editProduct.Id_supplier);
            EdinIzmBox.SelectedItem = edin_Izms.FirstOrDefault(e => e.Id_edinici == editProduct.Id_edinici);

            if(!string.IsNullOrEmpty(editProduct.Photo) && File.Exists(editProduct.Photo))
            {
                try
                {
                    ApplayImage.Source = new BitmapImage(new Uri(editProduct.Photo));
                    _selectedPhototPath = editProduct.Photo;
                }
                catch { }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

         private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(NameBox.Text) || CategoryBox.SelectedItem == null || 
                    string.IsNullOrEmpty(PriceBox.Text) || string.IsNullOrEmpty(DescriptionBox.Text) || 
                    string.IsNullOrEmpty(CountBox.Text) || string.IsNullOrEmpty(DiscountBox.Text) ||
                    ManufBox.SelectedItem == null || SupplBox.SelectedItem == null || 
                    EdinIzmBox.SelectedItem == null)
                {
                    MessageBox.Show("Заполните все поля", "Предупреждение", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                Products product;

                if (_isEditMode && editProduct != null)
                {
                    product = editProduct;
                }
                else
                {
                    product = new Products();
                }

                product.Name = NameBox.Text;
                product.Description = DescriptionBox.Text;
                product.Price = Convert.ToInt32(PriceBox.Text);
                product.Skidka = Convert.ToInt32(DiscountBox.Text);
                product.Id_manufacturer = ((Manufacturers)ManufBox.SelectedItem).Id_manufacturer;
                product.Id_categorie = ((Categories)CategoryBox.SelectedItem).Id_categorie;
                product.Id_edinici = ((Edin_Izm)EdinIzmBox.SelectedItem).Id_edinici;
                product.Id_supplier = ((Suppliers)SupplBox.SelectedItem).Id_supplier;
                product.Quantity = Convert.ToInt32(CountBox.Text);

                if (!string.IsNullOrEmpty(_selectedPhototPath))
                {
                    if (_isEditMode && editProduct != null && 
                        _selectedPhototPath != editProduct.Photo)
                    {
                        product.Photo = SavePhoto(_selectedPhototPath);
                    }
                    else if (!_isEditMode)
                    {
                        product.Photo = SavePhoto(_selectedPhototPath);
                    }
                    else
                    {
                        product.Photo = editProduct.Photo;
                    }
                }
                else if (_isEditMode && editProduct != null)
                {
                    product.Photo = editProduct.Photo;
                }
                else
                {
                    product.Photo = "F:\\moe\\Variant3\\Variant3\\Images\\picture.png";
                }

                if (!_isEditMode)
                {
                    ConnectionClass.context.Products.Add(product);
                }

                ConnectionClass.context.SaveChanges();
                MessageBox.Show(_isEditMode ? "Товар успешно обновлен!" : "Товар успешно добавлен!", 
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                
                ProductSaved?.Invoke(this, EventArgs.Empty);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddPhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Изображения|*.jpg;*.jpeg;*.png";
            openFileDialog.Title = "Выберите фото товара";
            if (openFileDialog.ShowDialog() == true)
            {
                _selectedPhototPath = openFileDialog.FileName;
                ApplayImage.Source = new BitmapImage(new Uri(_selectedPhototPath));
            }
        }

        private string SavePhoto(string sourcePath)
        {
            try
            {
                var imagesDir = "F:\\moe\\Variant3\\Variant3\\Images\\";
                var fileName = $"{System.IO.Path.GetFileName(sourcePath)}";
                var destPath = System.IO.Path.Combine(imagesDir, fileName);

                File.Copy(sourcePath, destPath, true);
                return $"{destPath}";
            }
            catch (Exception ex)
            {
                return System.IO.Path.Combine("Images", "picture.png");
            }
        }


    }
}
