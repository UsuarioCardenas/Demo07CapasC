using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Business;
using Entity;

namespace Demo07CapasC
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Customer _currentCustomer = null;
        private bool _isEditing = false;

        public MainWindow()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void ButtonCustomers_Click(object sender, RoutedEventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            var business = new BCustomer();
            dataGrid.ItemsSource = business.Read();
        }

        private void ButtonCreate_Click(object sender, RoutedEventArgs e)
        {
            _isEditing = false;
            _currentCustomer = null;
            ShowForm();
            ClearForm();
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Customer selectedCustomer)
            {
                _isEditing = true;
                _currentCustomer = selectedCustomer;
                ShowForm();
                FillForm(selectedCustomer);
            }
            else
            {
                MessageBox.Show("Por favor selecciona un customer para editar.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Customer selectedCustomer)
            {
                var result = MessageBox.Show($"¿Estás seguro de eliminar al customer '{selectedCustomer.Name}'?",
                    "Confirmar Eliminación", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var business = new BCustomer();
                    if (business.Delete(selectedCustomer.CustomerId))
                    {
                        MessageBox.Show("Customer eliminado exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadCustomers();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar el customer.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor selecciona un customer para eliminar.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Error de Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var customer = new Customer
            {
                Name = txtName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Phone = txtPhone.Text.Trim()
            };

            var business = new BCustomer();
            bool success;

            if (_isEditing && _currentCustomer != null)
            {
                customer.CustomerId = _currentCustomer.CustomerId;
                success = business.Update(customer);
            }
            else
            {
                success = business.Create(customer);
            }

            if (success)
            {
                MessageBox.Show($"Customer {(_isEditing ? "actualizado" : "creado")} exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                HideForm();
                LoadCustomers();
            }
            else
            {
                MessageBox.Show($"Error al {(_isEditing ? "actualizar" : "crear")} el customer.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            HideForm();
        }

        private void ShowForm()
        {
            formPanel.Visibility = Visibility.Visible;
        }

        private void HideForm()
        {
            formPanel.Visibility = Visibility.Collapsed;
            ClearForm();
        }

        private void ClearForm()
        {
            txtName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
        }

        private void FillForm(Customer customer)
        {
            txtName.Text = customer.Name;
            txtAddress.Text = customer.Address;
            txtPhone.Text = customer.Phone;
        }
    }
}