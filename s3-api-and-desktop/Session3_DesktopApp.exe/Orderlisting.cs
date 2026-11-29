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
    public partial class Orderlisting : Form1
    {
        public Orderlisting()
        {
            InitializeComponent();
            OL = this;
            CenterToScreen();
        }

        public async void loadData(string str = "")
        {
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Rows.Clear();
            }
            var order = await LoadOrder();
            order = order.Where(x => x.TransactionId.ToString().Contains(str) || x.OrderDate.ToString("dd/MM/yyyy").Contains(str) || x.FirstName.Contains(str) || x.LastName.Contains(str)).ToList();
            foreach (var item in order)
            {
                dataGridView1.Rows.Add(item.TransactionId , item.Customer.FirstName + " " + item.Customer.LastName , item.OrderDate.ToString("dd/MM/yyyy") , item.TotalAmount , item.Status , "Detail View" , item);
            }
            dataGridView1.Sort(dataGridView1.Columns[0], ListSortDirection.Ascending);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PM.Show();
            Close();
        }

        private void Orderlisting_FormClosing(object sender, FormClosingEventArgs e)
        {
            PM.Show();
        }

        private void Orderlisting_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            loadData(textBox1.Text);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dataGridView1.Columns["OrderDetail"].Index) return;

            new Orderdetailview((Order)dataGridView1.CurrentRow.Cells[6].Value).Show();
            Hide();
        }

        public void aftersaveorder()
        {
            loadData();
        }
    }
}
