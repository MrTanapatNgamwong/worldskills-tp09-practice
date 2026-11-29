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
    public partial class Productmanagement : Form1
    {
        public Productmanagement()
        {
            InitializeComponent();
            PM = this;
            CenterToScreen();
        }

        public async void loadData(string str = "")
        {
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Rows.Clear();
            }
            var product = await LoadProduct();
            product = product.Where(x => x.Category.Contains(str) || x.ProductName.Contains(str)).ToList();
            foreach (var item in product)
            {
                dataGridView1.Rows.Add(item.Active , item.ProductName , item.Category , item.Price , item.Cost , "edit , delete" , item , item.ProductId);
            }
            dataGridView1.Sort(dataGridView1.Columns[1], ListSortDirection.Ascending);
        }

        private void Productmanagement_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new AddProduct(null , "Add").Show();
            Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Orderlisting().Show();
            Hide();
        }

        private void Productmanagement_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            loadData(textBox1.Text);
        }

        private async void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dataGridView1.Columns["Action"].Index) return;

            var getcell = dataGridView1.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            var clickX = Cursor.Position.X - dataGridView1.PointToScreen(getcell.Location).X;

            int editWidth = TextRenderer.MeasureText("edit", dataGridView1.Font).Width;
            if (clickX <= editWidth)
            {
                new AddProduct((Product)dataGridView1.CurrentRow.Cells[6].Value , "Edit").Show();
                Hide();
            }
            if (clickX > editWidth +1)
            {
                if (MessageBox.Show("Do you want to delete?" , "Question" , MessageBoxButtons.YesNo , MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    await DeleteProduct((int)dataGridView1.CurrentRow.Cells[7].Value);
                    loadData();
                }
            }
        }

        public void aftersave()
        {
            loadData();
        }
    }
}
