using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Katkov_10_1
{
    public class Product : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private string name;
        private decimal price;
        private int quantity;
        private string category;
        private string description;
        public string Name
        {
            get => name;
            set 
            {  
                name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public decimal Price
        {
            get => price;
            set 
            { 
                price = value;
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Total));
            }
        }

        public int Quantity
        {
            get => quantity;
            set 
            { 
                quantity = value;
                OnPropertyChanged(nameof(Quantity));
                OnPropertyChanged(nameof(Quantity)); OnPropertyChanged(nameof(Total));
            }
        }

        public string Category
        {
            get => category;
            set { category = value; }
        }

        public string Description
        {
            get => description;
            set { description = value; }
        }

        public decimal Total => Price * Quantity;

        public int id { get; set; }

        public Product Clone()
        {
            return new Product
            {
                id = this.id,
                Name = this.Name,
                Price = this.Price,
                Quantity = this.Quantity,
                Category = this.Category,
                Description = this.Description
            };
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Name) && Price > 0 && Quantity >= 0; // IsNullOrWhiteSpace вроде как пустоту проверяет
        }

        public override string ToString() => $"[{id}] {Name} — {Price} руб.";
    }
}
