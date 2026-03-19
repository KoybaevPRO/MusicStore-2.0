using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace MusicStore_2._0
{
    public partial class MainForm : Form
    {
        List<Product> products = new List<Product>();
        List<CartItem> cart = new List<CartItem>();

        public MainForm()
        {
            InitializeComponent();
            LoadProducts();
            ShowProducts();
        }

        // ЧИТАЕМ ТОВАРЫ ИЗ ФАЙЛА
        private void LoadProducts()
        {
            string path = "Data/products.txt";

            // Проверяем, есть ли файл
            if (!File.Exists(path))
            {
                MessageBox.Show("Файл products.txt не найден в папке Data!");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.GetEncoding("windows-1251"));

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(';');

                if (parts.Length == 4)
                {
                    int id = Convert.ToInt32(parts[0]);
                    string name = parts[1];
                    decimal price = Convert.ToDecimal(parts[2]);
                    string category = parts[3];

                    // Создаём товар и добавляем в список
                    Product p = new Product(id, name, price, category);
                    products.Add(p);
                }
            }
        }

        // ПОКАЗЫВАЕМ ТОВАРЫ В ТАБЛИЦЕ
        private void ShowProducts()
        {
            dataGridViewProducts.Rows.Clear();

            // Проходим по всем товарам
            foreach (Product p in products)
            {
                // Добавляем строку в таблицу
                dataGridViewProducts.Rows.Add(
                    p.Id,
                    p.Name,
                    p.Category,
                    p.Price.ToString("N0") + " ₽"
                );
            }

            // МОЖНО УБРАТЬ ID
            //if (dataGridViewProducts.Columns.Count > 0)
            //    dataGridViewProducts.Columns[0].Visible = false;
        }

        // ОБНОВЛЯЕМ ОТОБРАЖЕНИЕ КОРЗИНЫ
        private void UpdateCart()
        {
            listViewCart.Items.Clear();
            decimal total = 0;

            // Проходим по всем товарам в корзине
            foreach (CartItem item in cart)
            {
                // Создаём строку для ListView
                string[] row = {
            item.Product.Name,
            item.Quantity.ToString(),
            item.Product.Price.ToString("N0") + " ₽",
            (item.Product.Price * item.Quantity).ToString("N0") + " ₽"
        };

                ListViewItem li = new ListViewItem(row);
                li.Tag = item;  // Сохраняем объект в строке (чтобы потом удалить)
                listViewCart.Items.Add(li);

                total += item.Product.Price * item.Quantity;
            }

            // Показываем итог
            labelTotal.Text = "Итого: " + total.ToString("N0") + " ₽";
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            // Получаем ID из выбранной строки
            int id = Convert.ToInt32(dataGridViewProducts.SelectedRows[0].Cells[0].Value);

            // Находим товар по ID
            Product selected = products.FirstOrDefault(p => p.Id == id);

            if (selected == null) return;

            // Ищем в корзине
            CartItem found = cart.FirstOrDefault(c => c.Product.Id == id);

            if (found != null)
                found.Quantity++;
            else
                cart.Add(new CartItem(selected, 1));

            UpdateCart();
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (listViewCart.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите товар в корзине!");
                return;
            }

            // Получаем объект CartItem из выбранной строки
            CartItem item = (CartItem)listViewCart.SelectedItems[0].Tag;

            cart.Remove(item);

            UpdateCart();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            cart.Clear();
            UpdateCart();
        }

        private void buttonOrder_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }

            // Формируем сообщение с заказом
            string message = "ВАШ ЗАКАЗ:\n\n";
            decimal total = 0;

            foreach (CartItem item in cart)
            {
                message += item.Product.Name + " x" + item.Quantity + " = " +
                          (item.Product.Price * item.Quantity).ToString("N0") + " ₽\n";
                total += item.Product.Price * item.Quantity;
            }

            message += "\nИТОГО: " + total.ToString("N0") + " ₽";
            message += "\n\nОформить заказ?";

            // Спрашиваем подтверждение
            DialogResult result = MessageBox.Show(message, "Подтверждение",
                                                 MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Заказ оформлен! Спасибо за покупку!");
                cart.Clear();
                UpdateCart();
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string searchText = textBoxSearch.Text.ToLower();  // Что ищем

            // Если поле пустое - показываем всё
            if (string.IsNullOrWhiteSpace(searchText))
            {
                ShowProducts();
                return;
            }

            dataGridViewProducts.Rows.Clear();

            foreach (Product p in products)
            {
                if (p.Name.ToLower().Contains(searchText) ||
                    p.Category.ToLower().Contains(searchText))
                {
                    dataGridViewProducts.Rows.Add(p.Id, p.Name, p.Category,
                                       p.Price.ToString("N0") + " ₽");
                }
            }
        }

        private void buttonShowAll_Click(object sender, EventArgs e)
        {
            textBoxSearch.Text = "";
            ShowProducts();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            // Спрашиваем, точно ли хочет выйти
            DialogResult result = MessageBox.Show("Выйти из программы?",
                                                 "Выход",
                                                 MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                Application.Exit();  // Закрываем программу
            }
        }


    }

    // Класс ТОВАР - что есть в магазине
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }

        // Конструктор - создаёт новый товар
        public Product(int id, string name, decimal price, string category)
        {
            Id = id;
            Name = name;
            Price = price;
            Category = category;
        }
    }

    // Класс ПОЗИЦИЯ В КОРЗИНЕ
    public class CartItem
    {
        public Product Product { get; set; } // Какой товар
        public int Quantity { get; set; }    // Сколько штук

        // Конструктор
        public CartItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }
    }
}
