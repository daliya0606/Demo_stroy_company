using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;
using Variant3.Connection;
using Variant3.DBModel;
using Variant3.Windows;

namespace Variant3.Pages
{
    public partial class OrdersPage : Page
    {
        private readonly Clients _currentUser;
        private readonly bool _isAdmin;

        public List<Orders> orders { get; set; }

        public OrdersPage(Clients user)
        {
            InitializeComponent();
            _currentUser = user;
            _isAdmin = user != null && user.Id_role == 1;

            if (_currentUser != null)
                NameBlock.Text = _currentUser.FIO;

            if (!_isAdmin)
            {
                AddOrderBtn.Visibility = Visibility.Collapsed;
                DeleteOrderBtn.Visibility = Visibility.Collapsed;
            }

            RefreshOrders();
        }

        private void RefreshOrders()
        {
            LoadOrders();
            DataContext = null;
            DataContext = this;
        }

        private void LoadOrders()
        {
            try
            {
                orders = ConnectionClass.context.Orders.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}");
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }

        private void AddOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin)
            {
                MessageBox.Show("У вас нет прав для добавления заказов", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var window = new AddEditOrder(_currentUser, _isAdmin);
            window.OrderSaved += (s, ev) => RefreshOrders();
            window.ShowDialog();
        }

        private void OrderLV_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!_isAdmin)
            {
                MessageBox.Show("У вас нет прав для редактирования заказов", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (OrderLV.SelectedItem is Orders selectedOrder)
            {
                OpenEditWindow(selectedOrder);
            }
        }

        private void OpenEditWindow(Orders order)
        {
            var window = new AddEditOrder(order, _currentUser, _isAdmin);
            window.OrderSaved += (s, ev) => RefreshOrders();
            window.ShowDialog();
        }

        private void DeleteOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin)
            {
                MessageBox.Show("У вас нет прав для удаления заказов", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!(OrderLV.SelectedItem is Orders selectedOrder))
            {
                MessageBox.Show("Выберите заказ для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show("Удалить выбранный заказ?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                var order = ConnectionClass.context.Orders.First(o => o.Id_order == selectedOrder.Id_order);
                var items = ConnectionClass.context.Order_sostav
                    .Where(s => s.Id_order == order.Id_order)
                    .ToList();

                foreach (var item in items)
                    ConnectionClass.context.Order_sostav.Remove(item);

                ConnectionClass.context.Orders.Remove(order);
                ConnectionClass.context.SaveChanges();

                MessageBox.Show("Заказ удалён!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                RefreshOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
