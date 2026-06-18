using Microsoft.EntityFrameworkCore;
using Shoes_project.Models;
using ShoesProject.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ShoesProject
{
    public partial class FormOrders : Form
    {
        private FormProducts parentForm;
        public User CurrentUser { get; private set; }

        public FormOrders(User user, FormProducts productsForm)
        {
            InitializeComponent();

            parentForm = productsForm;
            CurrentUser = user;

            var colId = new DataGridViewTextBoxColumn();
            colId.Name = "colId";
            colId.Width = 100;

            var colOrderInfo = new DataGridViewTextBoxColumn();
            colOrderInfo.Name = "colOrderInfo";
            colOrderInfo.FillWeight = 80;
            colOrderInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            var colStatus = new DataGridViewTextBoxColumn();
            colStatus.Name = "colStatus";
            colStatus.Width = 150;

            dgvOrders.Columns.AddRange([
                colId, colOrderInfo, colStatus
            ]);

            dgvOrders.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvOrders.RowTemplate.Height = 180;

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                using (var db = new ShopDpContext())
                {
                    var orders = db.Orders
                        .Include(o => o.ProductsOrders)
                            .ThenInclude(po => po.Product)
                        .Where(o => o.IdUser == CurrentUser.Id)
                        .ToList();

                    dgvOrders.SuspendLayout();
                    dgvOrders.Rows.Clear();

                    foreach (var order in orders)
                    {
                        int rowIndex = dgvOrders.Rows.Add();
                        var row = dgvOrders.Rows[rowIndex];

                        row.Cells["colId"].Value = $"№ {order.Id}";
                        row.Cells["colOrderInfo"].Value = FormatOrderDetails(order);
                        row.Cells["colStatus"].Value = "Обрабатывается";
                    }

                    dgvOrders.ResumeLayout();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatOrderDetails(Order order)
        {
            if (order == null) return "";

            string details = $"Дата заказа: {DateTime.Now.ToShortDateString()}\nСостав заказа:\n";
            decimal totalSum = 0;

            foreach (var po in order.ProductsOrders)
            {
                if (po.Product != null)
                {
                    decimal itemPrice = po.Product.Price;
                    details += $"  - [Артикул: {po.Product.Art}] — {itemPrice} Р\n";
                    totalSum += itemPrice;
                }
            }

            details += $"\nИтоговая сумма: {totalSum} Р";
            return details;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            if (parentForm != null)
            {
                parentForm.Show();
            }
        }
    }
}