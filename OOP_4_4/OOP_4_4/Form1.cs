using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP_4_4
{
    public partial class Form1 : Form
    {
        private BindingList<Product> products;


        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnDelete;
        private Panel buttonPanel;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents(); 
            InitializeData();             
        }

        private void InitializeData()
        {
            products = new BindingList<Product>();

            products.Add(new Food("Молоко", 35.50m, "Україна", DateTime.Now.AddDays(-2), "Свіже молоко 2.5%", DateTime.Now.AddDays(5), 1, "літр"));
            products.Add(new Book("Кобзар", 450.00m, "Україна", DateTime.Now.AddYears(-1), "Збірка поезій", 700, "А-ба-ба-га-ла-ма-га", "Т.Г. Шевченко"));

            dataGridView1.DataSource = products;
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Управління товарами";
            this.Size = new Size(800, 500);

            buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 60;
            this.Controls.Add(buttonPanel);

            btnAdd = new Button();
            btnAdd.Text = "Додати Товари (Тест)";
            btnAdd.Location = new Point(20, 15);
            btnAdd.Size = new Size(150, 30);
            btnAdd.Click += BtnAdd_Click; 
            buttonPanel.Controls.Add(btnAdd);

            btnDelete = new Button();
            btnDelete.Text = "Видалити вибране";
            btnDelete.Location = new Point(190, 15);
            btnDelete.Size = new Size(150, 30);
            btnDelete.Click += BtnDelete_Click; 
            buttonPanel.Controls.Add(btnDelete);

            dataGridView1 = new DataGridView();
            dataGridView1.Dock = DockStyle.Fill; 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            this.Controls.Add(dataGridView1);

            buttonPanel.BringToFront();
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var random = new Random();
            if (random.Next(0, 2) == 0)
            {
                products.Add(new Food($"Яблука {random.Next(1, 100)}", 20.00m, "Польща", DateTime.Now, "Сорт Гала", DateTime.Now.AddDays(30), 5, "кг"));
            }
            else
            {
                products.Add(new Book($"C# для початківців {random.Next(1, 100)}", 850.00m, "США", DateTime.Now, "Навчальна література", 400, "O'Reilly", "Джон Сміт"));
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView1.SelectedRows[0];
                var itemToDelete = selectedRow.DataBoundItem as Product;

                if (itemToDelete != null)
                {
                    products.Remove(itemToDelete);
                    MessageBox.Show("Товар видалено!", "Інфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть рядок для видалення.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
