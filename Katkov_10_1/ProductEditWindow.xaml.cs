using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Katkov_10_1
{
    public partial class ProductEditWindow : Window
    {
        public Product Result { get; private set; }
        private Product originalProduct;
        public ProductEditWindow()
        {
            InitializeComponent();

            DataContext = new Product();

            DataObject.AddPastingHandler(txtPrice, txtPrice_Pasting);
            DataObject.AddPastingHandler(txtQuantity, txtQuantity_Pasting);

            // Отслеживаем ввод текста в редактируемый ComboBox
            cmbCategory.AddHandler(
                TextBoxBase.TextChangedEvent,
                new TextChangedEventHandler(FormField_TextChanged));

            CheckFormValidity();
        }

        public ProductEditWindow(Product product) : this()
        {
            originalProduct = product;
            DataContext = product.Clone();
            Title = "Редактировать товар";
            CheckFormValidity();
        }

        private bool ValidateForm()
        {
            Product product = DataContext as Product;
            bool IsValid = true;

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                txtNameError.Visibility = Visibility.Visible;
                txtName.BorderBrush = System.Windows.Media.Brushes.Red;
                IsValid = false;
            }

            if (product.Price <= 0)
            {
                txtPriceError.Visibility = Visibility.Visible;
                txtPrice.BorderBrush = System.Windows.Media.Brushes.Red;
                IsValid = false;
            }
            
            return IsValid;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;

            Result = DataContext as Product;
            DialogResult = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
        
        private bool HasChanges()
        {
            Product currentProduct = DataContext as Product;

            return currentProduct.Name != originalProduct.Name ||
                   currentProduct.Price != originalProduct.Price ||
                   currentProduct.Quantity != originalProduct.Quantity ||
                   currentProduct.Category != originalProduct.Category ||
                   currentProduct.Description != originalProduct.Description;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DialogResult == true) return;

            if (originalProduct != null && HasChanges())
            {
                MessageBoxResult result = MessageBox.Show(
                    "Есть несохранённые изменения. Закрыть без сохранения?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void txtPrice_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            string newText = txtPrice.Text.Remove(txtPrice.SelectionStart, txtPrice.SelectionLength);
            newText = newText.Insert(txtPrice.SelectionStart, e.Text);
            bool valid = true;
            int separators = 0;

            foreach (char c in newText)
            {
                if (char.IsDigit(c)) continue;

                if (c == ',' || c == '.')
                {
                    separators++;
                    if (separators > 1)
                        valid = false;
                }
                else
                { valid = false; }
            }

            e.Handled = !valid;
        }

        private void txtQuantity_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void txtNumber_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
                e.Handled = true;
        }

        private void txtPrice_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (!e.DataObject.GetDataPresent(typeof(string)))
            {
                e.CancelCommand();
                return;
            }

            string pastedText = e.DataObject.GetData(typeof(string)) as string;
            string newText = txtPrice.Text.Remove(txtPrice.SelectionStart, txtPrice.SelectionLength);
            newText = newText.Insert(txtPrice.SelectionStart, pastedText);
            int separators = 0;
            bool valid = true;

            foreach (char c in newText)
            {
                if (char.IsDigit(c)) continue;

                if (c == ',' || c == '.')
                {
                    separators++;
                    if (separators > 1)
                        valid = false;
                }
                else
                { valid = false; }
            }

            if (!valid) e.CancelCommand();
        }

        private void txtQuantity_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (!e.DataObject.GetDataPresent(typeof(string)))
            {
                e.CancelCommand();
                return;
            }

            string pastedText = e.DataObject.GetData(typeof(string)) as string;

            foreach (char c in pastedText)
            {
                if (!char.IsDigit(c))
                {
                    e.CancelCommand();
                    return;
                }
            }
        }


        private void FormField_TextChanged(object sender, TextChangedEventArgs e)
        {
            CheckFormValidity();
        }

        private void cmbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CheckFormValidity();
        }

        private void CheckFormValidity()
        {
            bool nameIsValid =
                !string.IsNullOrWhiteSpace(txtName.Text);

            bool priceIsValid =
                decimal.TryParse(
                    txtPrice.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal price)
                && price > 0;

            bool quantityIsValid =
                int.TryParse(txtQuantity.Text, out int quantity)
                && quantity >= 0;

            bool categoryIsValid =
                !string.IsNullOrWhiteSpace(cmbCategory.Text);

            btnSave.IsEnabled =
                nameIsValid &&
                priceIsValid &&
                quantityIsValid &&
                categoryIsValid;
        }
    }
}
