using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Session3_DesktopApp.exe
{
    public partial class Form1 : Form
    {
        public HttpClient client = HttpClientSingleTon.Instance;
        public static Productmanagement PM;
        public static Orderlisting OL;
        public Form1()
        {
            InitializeComponent();
        }

        public void setPage(Control ctrl)
        {
            foreach (Control a in ctrl.Controls)
            {
                if (a is Button bt)
                {
                    bt.BackColor = Color.SandyBrown;
                    bt.ForeColor = Color.Black;
                }

                if (a is ComboBox cb)
                {
                    cb.DropDownStyle = ComboBoxStyle.DropDownList;
                }

                if (a is DataGridView dgv)
                {
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.MultiSelect = false;
                    dgv.RowHeadersVisible = false;
                    dgv.BackgroundColor = Color.White;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
                }

                if (a is DateTimePicker dtp)
                {
                    dtp.Format = DateTimePickerFormat.Custom;
                    dtp.CustomFormat = (" / / ");
                }

                if (a.HasChildren)
                {
                    setPage(a);
                }
            }
        }

        public void MesWar(String str , String cap = "Warning")
        {
            MessageBox.Show(str , cap , MessageBoxButtons.OK , MessageBoxIcon.Warning);
        }

        public void mesSuc(String str , String cap = "Success")
        {
            MessageBox.Show(str , cap , MessageBoxButtons.OK , MessageBoxIcon.Information);
        }

        public static class HttpClientSingleTon
        {
            private readonly static HttpClient c = new HttpClient { BaseAddress = new Uri("https://localhost:7232") };
            public static HttpClient Instance = c;
        }

        public async Task<List<Product>> LoadProduct()
        {
            var product = await client.GetAsync("api/Products");
            var json = await product.Content.ReadAsStringAsync();
            var products = JsonSerializer.Deserialize<List<Product>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return products;
        }

        public async Task<List<Order>> LoadOrder()
        {
            var order = await client.GetAsync("api/Orders");
            var json = await order.Content.ReadAsStringAsync();
            var orders = JsonSerializer.Deserialize<List<Order>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return orders;
        }

        public async Task<List<OrderItem>> LoadOrderItem(int id)
        {
            var orderitem = await client.GetAsync($"api/OrderItems/{id}");
            var json = await orderitem.Content.ReadAsStringAsync();
            var orderitems = JsonSerializer.Deserialize<List<OrderItem>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return orderitems;
        }

        public async Task<bool> PostProduct(Product product)
        {
            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json , Encoding.UTF8 , "application/json");
            var response = await client.PostAsync("api/Products", content);

            return response.IsSuccessStatusCode;
        }
        
        public async Task<bool> PutProduct(Product product)
        {
            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json , Encoding.UTF8 , "application/json");
            var response = await client.PutAsync("api/Products", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var response = await client.DeleteAsync($"api/Products/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> FinishOrder(int id , Order order)
        {
            var json = JsonSerializer.Serialize(order);
            var content = new StringContent(json , Encoding.UTF8 , "application/json");
            var response = await client.PutAsync($"api/Orders/{id}/complete", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CancelOrder(int id , Order order)
        {
            var json = JsonSerializer.Serialize(order);
            var content = new StringContent(json, Encoding.UTF8 , "application/json");
            var response = await client.PutAsync($"api/Orders/{id}/cancel", content);

            return response.IsSuccessStatusCode;
        }

        public class Product
        {
            public int ProductId { get; set; }

            public string ProductName { get; set; }

            public string Category { get; set; }

            public decimal Price { get; set; }

            public decimal Cost { get; set; }

            public string Description { get; set; }

            public bool Seasonal { get; set; }

            public bool Active { get; set; }

            public DateTime IntroducedDate { get; set; }

            public string Ingredients { get; set; }

            public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        }

        public class Customer
        {
            public int CustomerId { get; set; }

            public string FirstName { get; set; }

            public string LastName { get; set; }

            public int Age { get; set; }

            public string Gender { get; set; }

            public string PostalCode { get; set; }

            public string Email { get; set; }

            public string PhoneNumber { get; set; }

            public string MembershipStatus { get; set; }

            public DateTime JoinDate { get; set; }

            public DateTime LastPurchaseDate { get; set; }

            public decimal TotalSpending { get; set; }

            public decimal AverageOrderValue { get; set; }

            public string Frequency { get; set; }

            public string PreferredCategory { get; set; }

            public bool Churned { get; set; }

            public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        }

        public class Order
        {
            public int TransactionId { get; set; }

            public int CustomerId { get; set; }

            public string FirstName { get; set; }

            public string LastName { get; set; }

            public DateTime OrderDate { get; set; }

            public decimal TotalAmount { get; set; }

            public string Status { get; set; }

            public string PaymentMethod { get; set; } 

            public string Channel { get; set; } 

            public int StoreId { get; set; }

            public int PromotionId { get; set; }

            public decimal DiscountAmount { get; set; }

            public virtual Customer Customer { get; set; }

            public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        }

        public class OrderItem
        {
            public int OrderItemId { get; set; }

            public int TransactionId { get; set; }

            public int ProductId { get; set; }

            public string ProductName { get; set; }

            public int Quantity { get; set; }

            public decimal Price { get; set; }

            public virtual Product Product { get; set; }

            public virtual Order Order { get; set; }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            setPage(panel1);
        }
    }
}
