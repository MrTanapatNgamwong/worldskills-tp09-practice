using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Session3_DesktopApp.exe
{
    public partial class AddProduct : Form1
    {
        Product dt;
        String str;
        public AddProduct(Product data , String text)
        {
            InitializeComponent();
            dt = data;
            str = text;
            Text = str + " Product";
            CenterToScreen();
            numericUpDown1.DecimalPlaces = 2;
            numericUpDown2.DecimalPlaces = 2;
        }

        public void loadData()
        {
            if (dt != null)
            {
                comboBox1.Text = dt.Category;
                textBox1.Text = dt.ProductName;
                numericUpDown1.Value = dt.Price;
                numericUpDown2.Value = dt.Cost;
                dateTimePicker1.Value = dt.IntroducedDate;
                checkBox1.Checked = dt.Active;
                checkBox2.Checked = dt.Seasonal;
                textBox2.Text = dt.Description;
            }
        }

        private void AddProduct_FormClosing(object sender, FormClosingEventArgs e)
        {
            PM.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PM.Show();
            Close();
        }

        private async void AddProduct_Load(object sender, EventArgs e)
        {
            var product = await LoadProduct();
            product = product.GroupBy(x => x.Category).Select(x => x.FirstOrDefault()).ToList();
            product.Insert(0, new Product { Category = "" });
            comboBox1.DisplayMember = "Category";
            comboBox1.ValueMember = "Category";
            comboBox1.DataSource = product;
            loadData();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (str == "Add")
            {
                if (comboBox1.Text == "")
                {
                    MesWar("Please choose category.");
                    return;
                }
                if (string.IsNullOrEmpty(textBox1.Text))
                {
                    MesWar("Please enter product name.");
                    return;
                }
                if (numericUpDown1.Value <= 0)
                {
                    MesWar("Please enter price.");
                    return;
                }
                if (numericUpDown2.Value <= 0)
                {
                    MesWar("Please enter cost");
                    return;
                }
                if (numericUpDown1.Value <= numericUpDown2.Value) 
                {
                    MesWar("Price must be higher than cost.");
                    return;
                }
                if (dateTimePicker1.Text == " / / ") 
                {
                    MesWar("Please enter introduced date.");
                    return;
                }

                var addProduct = new Product
                {
                    ProductId = 0,
                    ProductName = textBox1.Text,
                    Category = (String)comboBox1.SelectedValue,
                    Price = (decimal)numericUpDown1.Value,
                    Cost = (decimal)numericUpDown2.Value,
                    IntroducedDate = dateTimePicker1.Value,
                    Active = checkBox1.Checked? true : false,
                    Seasonal = checkBox2.Checked? true : false,
                    Description = textBox2.Text,
                    Ingredients = null
                };

                var Addsuccess = await PostProduct(addProduct);
                if (Addsuccess)
                {
                    mesSuc("Add success.");
                    PM.Show();
                    Close();
                    PM.aftersave();
                }
                else
                {
                    MesWar("Add error.");
                    return;
                }
            }
            else if (str == "Edit")
            {
                if (comboBox1.Text == "")
                {
                    MesWar("Please choose category.");
                    return;
                }
                if (string.IsNullOrEmpty(textBox1.Text))
                {
                    MesWar("Please enter product name.");
                    return;
                }
                if (numericUpDown1.Value <= 0)
                {
                    MesWar("Please enter price.");
                    return;
                }
                if (numericUpDown2.Value <= 0)
                {
                    MesWar("Please enter cost");
                    return;
                }
                if (numericUpDown1.Value <= numericUpDown2.Value)
                {
                    MesWar("Price must be higher than cost.");
                    return;
                }
                if (dateTimePicker1.Text == "")
                {
                    MesWar("Please enter introduced date.");
                    return;
                }

                Product editProduct = new Product
                {
                    ProductId = dt.ProductId,
                    ProductName = textBox1.Text,
                    Category = (String)comboBox1.SelectedValue,
                    Price = (decimal)numericUpDown1.Value,
                    Cost = (decimal)numericUpDown2.Value,
                    IntroducedDate = dateTimePicker1.Value,
                    Active = checkBox1.Checked ? true : false,
                    Seasonal = checkBox2.Checked ? true : false,
                    Description = textBox2.Text,
                    Ingredients = null
                };

                var Editsuccess = await PutProduct(editProduct);
                if (Editsuccess)
                {
                    mesSuc("Edit success.");
                    Close();
                    PM.Show();
                    PM.aftersave();
                }
                else
                {
                    MesWar("Edit error.");
                    return;
                }
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "yyyy/MM/dd";
        }
    }
}
