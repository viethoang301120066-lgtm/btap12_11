using System.Globalization;
using ProductMemory.BUS;
using ProductMemory.DTO;

namespace ProductMemory.GUI
{
    public partial class frmProductManager : Form
    {
        private readonly ProductBUS _bus = new();
        private readonly BindingSource _bindingSource = new();
        private bool _isBinding;

        public frmProductManager()
        {
            InitializeComponent();
        }

        private void FrmProductManager_Load(object? sender, EventArgs e)
        {
            cboCategory.DataSource = _bus.GetCategories();
            cboCategory.SelectedIndex = 0;

            ConfigureGridColumns();
            RefreshGrid();
        }

        private void ConfigureGridColumns()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Mã SP",
                FillWeight = 13,
                MinimumWidth = 75
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên SP",
                FillWeight = 36,
                MinimumWidth = 160
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Category",
                HeaderText = "Danh mục",
                FillWeight = 17,
                MinimumWidth = 95
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn giá",
                FillWeight = 20,
                MinimumWidth = 115,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'VNĐ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Số lượng",
                FillWeight = 14,
                MinimumWidth = 85,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        private void RefreshGrid(string? searchName = null, string? selectId = null)
        {
            _isBinding = true;
            try
            {
                List<Product> products = _bus.GetProducts(searchName);
                _bindingSource.DataSource = null;
                _bindingSource.DataSource = products;
                dgvProducts.DataSource = _bindingSource;
                lblTotal.Text = $"Tổng số sản phẩm: {products.Count}";

                if (!string.IsNullOrWhiteSpace(selectId))
                {
                    for (int i = 0; i < dgvProducts.Rows.Count; i++)
                    {
                        if (dgvProducts.Rows[i].DataBoundItem is Product p &&
                            string.Equals(p.ProductId, selectId, StringComparison.OrdinalIgnoreCase))
                        {
                            dgvProducts.ClearSelection();
                            dgvProducts.Rows[i].Selected = true;
                            dgvProducts.CurrentCell = dgvProducts.Rows[i].Cells[0];
                            PopulateInputs(p);
                            return;
                        }
                    }
                }

                if (dgvProducts.Rows.Count > 0 && dgvProducts.CurrentRow?.DataBoundItem is Product first)
                {
                    PopulateInputs(first);
                }
            }
            finally
            {
                _isBinding = false;
            }
        }

        private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isBinding) return;
            Product? selected = dgvProducts.SelectedRows.Count > 0
                ? dgvProducts.SelectedRows[0].DataBoundItem as Product
                : dgvProducts.CurrentRow?.DataBoundItem as Product;
            if (selected != null)
            {
                PopulateInputs(selected);
            }
        }

        private void DgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvProducts.Rows[e.RowIndex].DataBoundItem is Product p)
            {
                PopulateInputs(p);
            }
        }

        private void PopulateInputs(Product p)
        {
            txtProductId.Text = p.ProductId;
            txtProductName.Text = p.ProductName;
            txtUnitPrice.Text = p.UnitPrice.ToString("0", CultureInfo.InvariantCulture);
            numQuantity.Value = Math.Clamp(p.Quantity, (int)numQuantity.Minimum, (int)numQuantity.Maximum);
            int idx = cboCategory.FindStringExact(p.Category);
            cboCategory.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private bool TryReadProduct(out Product product)
        {
            product = new Product();
            string rawPrice = txtUnitPrice.Text.Trim().Replace(",", string.Empty).Replace(".", string.Empty);
            if (!decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Đơn giá phải là số hợp lệ >= 0.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnitPrice.Focus();
                return false;
            }

            product = new Product
            {
                ProductId = txtProductId.Text.Trim().ToUpperInvariant(),
                ProductName = txtProductName.Text.Trim(),
                UnitPrice = price,
                Quantity = (int)numQuantity.Value,
                Category = cboCategory.SelectedItem?.ToString() ?? "Laptop"
            };
            return true;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryReadProduct(out Product product)) return;

            var res = _bus.AddProduct(product);
            MessageBox.Show(res.Message, "Thêm sản phẩm", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (res.Success)
            {
                RefreshGrid(txtSearch.Text, product.ProductId);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (!TryReadProduct(out Product product)) return;

            var res = _bus.UpdateProduct(product);
            MessageBox.Show(res.Message, "Cập nhật sản phẩm", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (res.Success)
            {
                RefreshGrid(txtSearch.Text, product.ProductId);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            string id = txtProductId.Text.Trim();
            string name = txtProductName.Text.Trim();
            if (string.IsNullOrWhiteSpace(id) && dgvProducts.CurrentRow?.DataBoundItem is Product selected)
            {
                id = selected.ProductId;
                name = selected.ProductName;
            }

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Xóa sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm [{id}] \"{name}\" khỏi danh sách?",
                "Xác nhận xóa sản phẩm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var res = _bus.DeleteProduct(id);
            if (res.Success)
            {
                ClearInputs();
                RefreshGrid(txtSearch.Text);
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtProductId.Clear();
            txtProductName.Clear();
            txtUnitPrice.Clear();
            numQuantity.Value = 1;
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
            txtProductId.Focus();
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            RefreshGrid(txtSearch.Text);
        }

        private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RefreshGrid(txtSearch.Text);
            }
        }

        private void BtnShowAll_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            RefreshGrid();
        }
    }
}
