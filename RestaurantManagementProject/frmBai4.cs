using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic;
using DataAccess;

namespace RestaurantManagementProject
{
    public partial class frmBai4 : Form
    {
        private readonly InvoiceBL invoiceBL = new InvoiceBL();
        private readonly InvoiceDetailBL detailBL = new InvoiceDetailBL();
        private readonly FoodDA foodDA = new FoodDA();

        public frmBai4()
        {
            InitializeComponent();
        }

        private void frmBai4_Load(object sender, EventArgs e)
        {
            LoadMenu();
            LoadOpenBills();
            ClearOrderFields();
        }

        private void LoadMenu()
        {
            try
            {
                var list = foodDA.GetAll(); // returns List<Food>
                var dt = new DataTable();
                dt.Columns.Add("FoodID", typeof(int));
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("Unit", typeof(string));
                dt.Columns.Add("Price", typeof(decimal));

                foreach (var f in list)
                    dt.Rows.Add(f.ID, f.Name, f.Unit, f.Price);

                dgvMenu.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load menu error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOpenBills()
        {
            try
            {
                DataTable dt = invoiceBL.GetAll();
                dgvOpenBills.DataSource = dt;
                dgvOpenBills.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load bills error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrderDetails(int invoiceId)
        {
            try
            {
                DataTable dt = detailBL.GetByInvoiceID(invoiceId);
                dgvOrderDetails.DataSource = dt;
                dgvOrderDetails.ClearSelection();

                // compute total - handle multiple possible column names
                if (dt != null && dt.Rows.Count > 0)
                {
                    string qtyCol = dt.Columns.Contains("Quantity") ? "Quantity" : dt.Columns.Contains("Amount") ? "Amount" : null;
                    string priceCol = dt.Columns.Contains("Price") ? "Price" : dt.Columns.Contains("DonGia") ? "DonGia" : null;

                    decimal total = 0m;
                    if (qtyCol != null && priceCol != null)
                    {
                        foreach (DataRow r in dt.Rows)
                            total += Convert.ToDecimal(r[qtyCol]) * Convert.ToDecimal(r[priceCol]);
                    }
                    else
                    {
                        // fallback: if there is a TotalAmount column
                        if (dt.Columns.Contains("TotalAmount"))
                            total = dt.Rows.Cast<DataRow>().Sum(r => Convert.ToDecimal(r["TotalAmount"]));
                    }

                    txtTotal.Text = total.ToString("0.##");
                }
                else
                {
                    txtTotal.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load order details error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            try
            {
                int tableId = 0;
                string tableIDText = txtTableID.Text?.Trim();

                // 1. Kiểm tra và lấy TableID
                if (string.IsNullOrEmpty(tableIDText))
                {
                    // Nếu TableID để trống, chúng ta có thể giả định rằng hóa đơn này chưa gán cho bàn nào.
                    // Trong trường hợp này, ta sẽ truyền NULL vào DA Layer.
                    tableId = -1; // Sử dụng -1 làm chỉ báo cho "NULL"
                }
                else if (!int.TryParse(tableIDText, out tableId) || tableId <= 0)
                {
                    MessageBox.Show("Vui lòng nhập Mã Bàn (Table ID) hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy Account ID
                string account = txtAccount.Text?.Trim() ?? "";

                int newInvoiceId;
                // Kiểm tra kết quả trả về từ BL
                int result = invoiceBL.CreateForTable(tableId, account, out newInvoiceId);

                if (result > 0 && newInvoiceId > 0)
                {
                    txtBillID.Text = newInvoiceId.ToString();
                    LoadOpenBills();
                    LoadOrderDetails(newInvoiceId);
                    MessageBox.Show("Tạo order mới thành công: " + newInvoiceId, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Tạo order thất bại. Có thể Mã Bàn không tồn tại, Tài khoản không hợp lệ, hoặc lỗi khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo order: " + ex.Message, "Lỗi Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBillID.Text, out int billId))
            {
                MessageBox.Show("Open or select a Bill first (New Order or select an open bill).", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvMenu.CurrentRow == null)
            {
                MessageBox.Show("Select a menu item to add.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int foodId = Convert.ToInt32(dgvMenu.CurrentRow.Cells["FoodID"].Value);
            int qty = 1;
            double price = 0.0;
            int.TryParse(txtQuantity.Text, out qty);
            

            // fallback to menu price if not provided
            if (price <= 0)
                price = Convert.ToDouble(dgvMenu.CurrentRow.Cells["Price"].Value);

            try
            {
                // check existing detail for this bill & food
                DataTable dt = detailBL.GetByInvoiceID(billId);
                string foodCol = dt?.Columns.Contains("FoodID") == true ? "FoodID" : dt?.Columns.Contains("FoodId") == true ? "FoodId" : null;
                string idCol = dt?.Columns.Contains("ID") == true ? "ID" : dt?.Columns.Contains("DetailID") == true ? "DetailID" : dt?.Columns.Contains("InvoiceDetailID") == true ? "InvoiceDetailID" : null;
                string qtyCol = dt?.Columns.Contains("Quantity") == true ? "Quantity" : dt?.Columns.Contains("Amount") == true ? "Amount" : null;
                string priceCol = dt?.Columns.Contains("Price") == true ? "Price" : dt?.Columns.Contains("DonGia") == true ? "DonGia" : null;

                if (dt != null && foodCol != null)
                {
                    DataRow existing = dt.Rows.Cast<DataRow>().FirstOrDefault(r => Convert.ToInt32(r[foodCol]) == foodId);
                    if (existing != null)
                    {
                        int existingQty = qtyCol != null ? Convert.ToInt32(existing[qtyCol]) : 0;
                        int existingId = idCol != null ? Convert.ToInt32(existing[idCol]) : 0;
                        double usedPrice = price;
                        if (price <= 0 && priceCol != null)
                            usedPrice = Convert.ToDouble(existing[priceCol]);

                        var updated = new InvoiceDetail
                        {
                            ID = existingId,
                            InvoiceID = billId,
                            FoodID = foodId,
                            Quantity = existingQty + qty,
                            Price = usedPrice
                        };
                        detailBL.Update(updated);
                    }
                    else
                    {
                        var detail = new InvoiceDetail
                        {
                            InvoiceID = billId,
                            FoodID = foodId,
                            Quantity = qty,
                            Price = price
                        };
                        detailBL.Insert(detail);
                    }
                }
                else
                {
                    // if no detail rows yet, just insert
                    var detail = new InvoiceDetail
                    {
                        InvoiceID = billId,
                        FoodID = foodId,
                        Quantity = qty,
                        Price = price
                    };
                    detailBL.Insert(detail);
                }

                LoadOrderDetails(billId);
                LoadOpenBills();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add item error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSplitTable_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBillID.Text, out int srcBillId))
            {
                MessageBox.Show("Select an order to split.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int tableId = 0;
                int.TryParse(txtTableID.Text, out tableId);
                string account = txtAccount.Text?.Trim() ?? "";
                int newBillId;
                invoiceBL.CreateForTable(tableId, account, out newBillId);

                if (dgvOrderDetails.SelectedRows == null || dgvOrderDetails.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select one or more order detail rows to move to the new bill.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (DataGridViewRow r in dgvOrderDetails.SelectedRows)
                {
                    if (r.Cells == null) continue;
                    // try several column name possibilities
                    object idObj = null;
                    if (r.Cells["ID"] != null) idObj = r.Cells["ID"].Value;
                    else if (r.Cells["DetailID"] != null) idObj = r.Cells["DetailID"].Value;
                    else if (r.Cells["InvoiceDetailID"] != null) idObj = r.Cells["InvoiceDetailID"].Value;

                    object foodObj = r.Cells["FoodID"]?.Value ?? r.Cells["FoodId"]?.Value;
                    object qtyObj = r.Cells["Quantity"]?.Value ?? r.Cells["Amount"]?.Value;
                    object priceObj = r.Cells["Price"]?.Value ?? r.Cells["DonGia"]?.Value;

                    if (foodObj == null || qtyObj == null || priceObj == null) continue;

                    int detailId = idObj != null ? Convert.ToInt32(idObj) : 0;
                    int foodId = Convert.ToInt32(foodObj);
                    int qty = Convert.ToInt32(qtyObj);
                    double price = Convert.ToDouble(priceObj);

                    // insert into new bill
                    var newDetail = new InvoiceDetail
                    {
                        InvoiceID = newBillId,
                        FoodID = foodId,
                        Quantity = qty,
                        Price = price
                    };
                    detailBL.Insert(newDetail);

                    // delete original detail if we have its ID
                    if (detailId > 0)
                    {
                        detailBL.Delete(new InvoiceDetail { ID = detailId });
                    }
                }

                MessageBox.Show($"Split completed. New Bill ID = {newBillId}", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOrderDetails(srcBillId);
                LoadOpenBills();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Split error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBillID.Text, out int billId))
            {
                MessageBox.Show("Select an order to checkout.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double discount = 0, tax = 0;
            double.TryParse(txtDiscount.Text, out discount);
            double.TryParse(txtTax.Text, out tax);

            try
            {
                // paidAmount not tracked here; pass 0 and use account if any
                invoiceBL.Checkout(billId, discount, tax, 0.0, txtAccount.Text ?? "");
                MessageBox.Show("Checkout completed.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBillID.Clear();
                LoadOpenBills();
                dgvOrderDetails.DataSource = null;
                txtTotal.Text = "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Checkout error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadBills_Click(object sender, EventArgs e)
        {
            LoadOpenBills();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMenu();
            LoadOpenBills();
            ClearOrderFields();
            if (int.TryParse(txtBillID.Text, out int id)) LoadOrderDetails(id);
        }

        private void dgvOpenBills_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvOpenBills.CurrentRow == null) return;
            if (dgvOpenBills.CurrentRow.Cells["ID"].Value == null) return;

            int billId = Convert.ToInt32(dgvOpenBills.CurrentRow.Cells["ID"].Value);
            txtBillID.Text = billId.ToString();
            txtTableID.Text = dgvOpenBills.CurrentRow.Cells["TableID"].Value?.ToString() ?? "";
            txtAccount.Text = dgvOpenBills.CurrentRow.Cells["AccountID"].Value?.ToString() ?? "";
            
         
            txtDiscount.Text = dgvOpenBills.CurrentRow.Cells["Discount"].Value?.ToString() ?? "0";
            txtTax.Text = dgvOpenBills.CurrentRow.Cells["Tax"].Value?.ToString() ?? "0";
            txtTotal.Text = dgvOpenBills.CurrentRow.Cells["TotalAmount"].Value?.ToString() ?? "0";
            LoadOrderDetails(billId);
        }

        private void ClearOrderFields()
        {
            txtBillID.Clear();
            txtTableID.Clear();
            txtAccount.Clear();
            txtQuantity.Text = "1";
          
            txtDiscount.Text = "0";
            txtTax.Text = "0";
            txtTotal.Text = "0";
        }
    }
}
