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
    public partial class Orderdetailview : Form1
    {
        Order dt;
        public Orderdetailview(Order data)
        {
            InitializeComponent();
            dt = data;
            CenterToScreen();
        }

        public async void loadData()
        {
            if (dt != null)
            {
                label7.Text = dt.TransactionId.ToString();
                label8.Text = dt.Customer.FirstName + " " + dt.Customer.LastName;
                label9.Text = dt.OrderDate.ToString("dd/MM/yyyy");
                label10.Text = dt.TotalAmount.ToString();
                label11.Text = dt.Status;
            }

            if (label11.Text == "Pending")
            {
                label11.ForeColor = Color.Gray;
            }

            if (label11.Text == "Completed")
            {
                label11.ForeColor = Color.Green;
            }

            if (label11.Text == "Cancelled")
            {
                label11.ForeColor = Color.Red;
            }

            var order = await LoadOrderItem(dt.TransactionId);
            foreach (var item in order)
            {
                dataGridView1.Rows.Add(item.ProductName, item.Quantity, item.Price);
            }
        }


        private void Orderdetailview_Load(object sender, EventArgs e)
        {
            var a = new List<string> {"Completed" , "Cancelled"};
            comboBox1.DataSource = a;
            comboBox1.DisplayMember = "";
            comboBox1.ValueMember = "";
            loadData();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (dt == null) return;
            var selected = label11.Text;
            if (selected == "Pending")
            {
                if (comboBox1.Text == "Completed")
                {
                    var suc = await FinishOrder(dt.TransactionId, new Order { Status = "Completed" });
                    if (suc)
                    {
                        mesSuc("Success.");
                        OL.Show();
                        Close();
                        OL.aftersaveorder();
                    }
                    else
                    {
                        MesWar("Error.");
                        return;
                    }
                }
                if (comboBox1.Text == "Cancelled")
                {
                    var suc = await CancelOrder(dt.TransactionId, new Order { Status = "Cancelled" });
                    if (suc)
                    {
                        mesSuc("Success.");
                        OL.Show();
                        Close();
                        OL.aftersaveorder();
                    }
                    else
                    {
                        MesWar("Error.");
                        return;
                    }
                }
            }
            if (label11.Text == "Completed" && comboBox1.Text == "Completed")
            {
                MesWar("Status is already Completed.");
                return;
            }
            if (label11.Text == "Completed" && comboBox1.Text == "Cancelled")
            {
                MesWar("Status is cannot Cancelled.");
                return;
            }
            if (label11.Text == "Cancelled" && comboBox1.Text == "Cancelled")
            {
                MesWar("Status is already Cancelled.");
                return;
            }
            if (label11.Text == "Cancelled" && comboBox1.Text == "Completed")
            {
                MesWar("Status is cannot Completed.");
                return;
            }

        }

        private void Orderdetailview_FormClosing(object sender, FormClosingEventArgs e)
        {
            OL.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OL.Show();
            Close();
        }
    }
}
