using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Variant3.Connection;
using Variant3.DBModel;

namespace Variant3.Windows
{
    public partial class AddEditOrder : Window
    {
        public List<Products> products { get; set; }
        public List<Status_Order> statuses { get; set; }
        public List<Punkti_vidachi> pickupPoints { get; set; }

        private readonly Orders _editOrder;
        private readonly Clients _currentUser;
        private readonly bool _isEditMode;
        private readonly bool _canDelete;

        public event EventHandler OrderSaved;

        public AddEditOrder(Clients currentUser, bool canDelete)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _canDelete = canDelete;
            TitleBlock.Text = "Добавление заказа";
            Title = "Добавление заказа";
            LoadComboBoxes();
            DataContext = this;
        }

        public AddEditOrder(Orders order, Clients currentUser, bool canDelete)
        {
            _editOrder = order;
            _currentUser = currentUser;
            _canDelete = canDelete;
            _isEditMode = true;

            InitializeComponent();
            TitleBlock.Text = "Редактирование заказа";
            Title = "Редактирование заказа";
            DeleteBtn.Visibility = canDelete ? Visibility.Visible : Visibility.Collapsed;

            LoadComboBoxes();
            DataContext = this;
            LoadOrder();
        }

        private void LoadComboBoxes()
        {
            products = ConnectionClass.context.Products
                .OrderBy(p => p.Articule)
                .ToList();
            statuses = ConnectionClass.context.Status_Order.ToList();
            pickupPoints = ConnectionClass.context.Punkti_vidachi.ToList();
        }

        private void LoadOrder()
        {
            if (_editOrder == null)
                return;

            var orderItem = _editOrder.Order_sostav?.FirstOrDefault();
            if (orderItem?.Products != null)
            {
                ArticuleBox.SelectedItem = products.FirstOrDefault(p => p.Id_product == orderItem.Id_product);
            }

            if (_editOrder.Status.HasValue)
            {
                StatusBox.SelectedItem = statuses.FirstOrDefault(s => s.Id_status == _editOrder.Status);
            }

            if (_editOrder.Id_Punkt.HasValue)
            {
                PunktBox.SelectedItem = pickupPoints.FirstOrDefault(p => p.Id_Punkta == _editOrder.Id_Punkt);
            }

            if (_editOrder.Start_date.HasValue)
                StartDatePicker.SelectedDate = _editOrder.Start_date.Value;

            if (_editOrder.Delivery.HasValue)
                DeliveryDatePicker.SelectedDate = _editOrder.Delivery.Value;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ArticuleBox.SelectedItem == null || StatusBox.SelectedItem == null ||
                    PunktBox.SelectedItem == null || !StartDatePicker.SelectedDate.HasValue ||
                    !DeliveryDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Заполните все поля", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var selectedProduct = (Products)ArticuleBox.SelectedItem;
                var selectedStatus = (Status_Order)StatusBox.SelectedItem;
                var selectedPunkt = (Punkti_vidachi)PunktBox.SelectedItem;

                Orders order;
                if (_isEditMode && _editOrder != null)
                {
                    order = ConnectionClass.context.Orders.First(o => o.Id_order == _editOrder.Id_order);
                }
                else
                {
                    order = new Orders();
                    ConnectionClass.context.Orders.Add(order);
                }

                order.Start_date = StartDatePicker.SelectedDate;
                order.Delivery = DeliveryDatePicker.SelectedDate;
                order.Status = selectedStatus.Id_status;
                order.Id_Punkt = selectedPunkt.Id_Punkta;
                order.Id_client = _isEditMode ? order.Id_client : _currentUser?.Id_client;

                ConnectionClass.context.SaveChanges();

                var orderItem = ConnectionClass.context.Order_sostav
                    .FirstOrDefault(s => s.Id_order == order.Id_order);

                if (orderItem == null)
                {
                    orderItem = new Order_sostav
                    {
                        Id_order = order.Id_order,
                        Id_product = selectedProduct.Id_product,
                        Quantity = 1
                    };
                    ConnectionClass.context.Order_sostav.Add(orderItem);
                }
                else
                {
                    orderItem.Id_product = selectedProduct.Id_product;
                    if (!orderItem.Quantity.HasValue || orderItem.Quantity <= 0)
                        orderItem.Quantity = 1;
                }

                ConnectionClass.context.SaveChanges();

                MessageBox.Show(_isEditMode ? "Заказ успешно обновлён!" : "Заказ успешно добавлен!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                OrderSaved?.Invoke(this, EventArgs.Empty);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_canDelete || !_isEditMode || _editOrder == null)
                return;

            var result = MessageBox.Show("Удалить выбранный заказ?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                var order = ConnectionClass.context.Orders.First(o => o.Id_order == _editOrder.Id_order);
                var items = ConnectionClass.context.Order_sostav
                    .Where(s => s.Id_order == order.Id_order)
                    .ToList();

                foreach (var item in items)
                    ConnectionClass.context.Order_sostav.Remove(item);

                ConnectionClass.context.Orders.Remove(order);
                ConnectionClass.context.SaveChanges();

                MessageBox.Show("Заказ удалён!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                OrderSaved?.Invoke(this, EventArgs.Empty);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
