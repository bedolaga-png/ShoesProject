using Microsoft.EntityFrameworkCore;
using Shoes_project.Models;
using ShoesProject.Models;
using ShoesProject.Properties;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ShoesProject
{
    public partial class FormProducts : Form
    {
        private FormProducts menu;

        public User CurrentUser { get; private set; }
        public bool IsGuest { get; private set; }

        public FormProducts(User user, bool guest, FormProducts mainMenu)
        {
            InitializeComponent();

            var colPhoto = new DataGridViewImageColumn();
            colPhoto.Name = "colPhoto";
            colPhoto.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colPhoto.Width = 200;
            colPhoto.FillWeight = 30;

            var colInfo = new DataGridViewTextBoxColumn();
            colInfo.Name = "colInfo";
            colInfo.FillWeight = 60;
            colInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            var colDiscount = new DataGridViewTextBoxColumn();
            colDiscount.Name = "colDiscount";
            colDiscount.FillWeight = 10;
            colDiscount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvProducts.Columns.AddRange([
                colPhoto, colInfo, colDiscount
            ]);

            CurrentUser = user;
            IsGuest = guest;

            lblUserName.Text = IsGuest ? "Гость" : (CurrentUser?.FullName ?? "Пользователь");

            this.menu = mainMenu;

            dgvProducts.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvProducts.RowTemplate.Height = 150;

            LoadProducts();
        }

        public FormProducts(User currentUser, bool isGuest) : this(currentUser, isGuest, null)
        {
        }

        private void LoadProducts()
        {
            try
            {
                using (var db = new ShopDpContext())
                {
                    var products = db.Products
                        .Include(i => i.Category)
                        .Include(i => i.Manufacturer)
                        .Include(i => i.Supplier)
                        .Include(i => i.Measure)
                        .Include(i => i.ProductType)
                        .ToList();

                    dgvProducts.SuspendLayout();
                    dgvProducts.Rows.Clear();

                    foreach (var product in products)
                    {
                        int rowIndex = dgvProducts.Rows.Add();
                        var row = dgvProducts.Rows[rowIndex];

                        row.Cells["colPhoto"].Value = LoadProductImage(product.PhotoUrl);
                        row.Cells["colInfo"].Value = FormatProductInfo(product);
                        row.Cells["colDiscount"].Value = $"{product.Discount}%";
                        row.Cells["colDiscount"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                        ApplyRowStyles(row, product);
                    }

                    dgvProducts.ResumeLayout();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Image LoadProductImage(string photoUrl)
        {
            try
            {
                string imagePath = Path.Combine(Application.StartupPath, "Images", photoUrl ?? "");

                if (!string.IsNullOrEmpty(photoUrl) && File.Exists(imagePath))
                {
                    return Image.FromFile(imagePath);
                }
            }
            catch
            {
            }

            return new Bitmap(1, 1);
        }

        private string FormatProductInfo(ShoesProject.Models.Product product)
        {
            if (product == null) return "";

            return $"Артикул: {product.Art}\n" +
                   $"Описание: {product.Description}\n" +
                   $"Цена: {product.Price} Р";
        }

        private void ApplyRowStyles(DataGridViewRow row, object product)
        {
        }

        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            FormOrders ordersForm = new FormOrders(this.CurrentUser, this);
            this.Hide();
            ordersForm.Show();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            this.Close();
            if (menu != null)
            {
                menu.Show();
            }
        }
    }
}