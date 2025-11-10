using BusinessLogic;
using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DataAccess
{
    public partial class frmInvoice : Form
    {
        InvoiceBL invoiceBL = new InvoiceBL();
        int isNew = -1;
        Invoice invoiceCurrent = new Invoice();
        public frmInvoice()
        {
            InitializeComponent();
        }

        private void frmInvoice_Load(object sender, EventArgs e)
        {
            LoadInvoice();
        }

        private void LoadInvoice()
        {
            dgvInvoice.DataSource = invoiceBL.GetAll();
            dgvInvoice.ClearSelection();
        }

        private void dgvInvoice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra hàng hợp lệ
            if (e.RowIndex < 0 || dgvInvoice.CurrentRow == null)
            {
                invoiceCurrent = null;
                return;
            }

            DataGridViewRow currentRow = dgvInvoice.CurrentRow;

            // --- KHỞI TẠO VÀ GÁN ID (RẤT QUAN TRỌNG CHO UPDATE) ---
            object idValue = currentRow.Cells["ID"].Value;
            if (idValue != DBNull.Value && int.TryParse(idValue.ToString(), out int id))
            {
                // 1. Cấp phát và gán ID
                invoiceCurrent = new Invoice { ID = id };
                txtID.Text = id.ToString();

                // --- 2. Gán các trường khác và xử lý DBNull ---

                // TableID
                object tableIdValue = currentRow.Cells["TableID"].Value;
                if (tableIdValue != DBNull.Value && int.TryParse(tableIdValue.ToString(), out int tableId))
                {
                    txtTableID.Text = tableId.ToString();
                    invoiceCurrent.TableID = tableId;
                }

                // Total, Discount, Tax
                if (currentRow.Cells["TotalAmount"].Value != DBNull.Value && double.TryParse(currentRow.Cells["TotalAmount"].Value.ToString(), out double total))
                {
                    txtTotal.Text = total.ToString();
                    invoiceCurrent.Total = total;
                }
                else { invoiceCurrent.Total = 0; }

                if (currentRow.Cells["Discount"].Value != DBNull.Value && double.TryParse(currentRow.Cells["Discount"].Value.ToString(), out double discount))
                {
                    txtDiscount.Text = discount.ToString();
                    invoiceCurrent.Discount = discount;
                }
                else { txtDiscount.Text = "0"; invoiceCurrent.Discount = 0; }

                if (currentRow.Cells["Tax"].Value != DBNull.Value && double.TryParse(currentRow.Cells["Tax"].Value.ToString(), out double tax))
                {
                    txtTax.Text = tax.ToString();
                    invoiceCurrent.Tax = tax;
                }
                else { txtTax.Text = "0"; invoiceCurrent.Tax = 0; }

                // AccountID
                object accountIdValue = currentRow.Cells["AccountID"].Value;
                if (accountIdValue != DBNull.Value && int.TryParse(accountIdValue.ToString(), out int accountId))
                {
                    txtAccountID.Text = accountId.ToString();
                    invoiceCurrent.AccountID = accountId;
                }

                // Active/Status (Giả định là string/nvarchar)
                object activeValue = currentRow.Cells["Active"].Value;
                if (activeValue != DBNull.Value)
                {
                    txtActive.Text = activeValue.ToString();
                    invoiceCurrent.Active = activeValue.ToString();
                }
                else { txtActive.Text = "Chưa thanh toán"; invoiceCurrent.Active = "Chưa thanh toán"; }

                // CheckoutDate (Xử lý DBNull, ĐÃ ĐƯỢC BẠN LÀM ĐÚNG)
                object cellVal = currentRow.Cells["CheckoutDate"].Value;
                DateTime parsedDate;

                if (cellVal == null || cellVal == DBNull.Value || !DateTime.TryParse(cellVal.ToString(), out parsedDate))
                {
                    // Nếu NULL, đặt DateTimePicker về Now hoặc ngày CheckIn nếu có, và gán cho inv là MinValue
                    dtpDate.Value = DateTime.Now;
                    invoiceCurrent.CheckoutDate = DateTime.MinValue; // Dùng MinValue để DA biết đây là DBNull
                }
                else
                {
                    dtpDate.Value = parsedDate;
                    invoiceCurrent.CheckoutDate = parsedDate;
                }
            }
            else
            {
                // Reset nếu ID không hợp lệ (không có hóa đơn nào được chọn)
                invoiceCurrent = null;
                txtID.Clear();
                // Cần Clear các TextBox khác nếu cần
            }
        }

        private void dgvInvoice_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvInvoice.CurrentRow != null)
            {
                int invoiceID = Convert.ToInt32(dgvInvoice.CurrentRow.Cells["ID"].Value);
                frmInvoiceDetail f = new frmInvoiceDetail();
                f.InvoiceID = invoiceID; // truyền ID sang form chi tiết
                f.ShowDialog();
            }
        }
        private int InsertInvoice()
        {
            try
            {
                // Kiểm tra Ma Ban và Ma TK
                if (!int.TryParse(txtTableID.Text, out int tableId))
                {
                    MessageBox.Show("Mã Bàn không hợp lệ.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return -1;
                }
                if (!int.TryParse(txtAccountID.Text, out int accountId))
                {
                    MessageBox.Show("Mã Tài khoản không hợp lệ.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return -1;
                }

                Invoice inv = new Invoice();

                

                inv.TableID = tableId;
                inv.Total = 0;
                inv.Discount = double.TryParse(txtDiscount.Text, out double dis) ? dis : 0;
                inv.Tax = double.TryParse(txtTax.Text, out double tax) ? tax : 0;

                
                inv.Active = "Chưa thanh toán";

                inv.AccountID = accountId; // Kiểu INT

                // Khi INSERT hóa đơn mới, CheckoutDate phải là NULL
                // inv.CheckoutDate = dtpDate.Value; // SAI
                inv.CheckoutDate = DateTime.MinValue; // Gán DateTime.MinValue để DA Layer truyền DBNull.Value

                InvoiceBL invoiceBL = new InvoiceBL();
                // Giả định hàm Insert() gọi DA Layer và truyền Action=0.
                return invoiceBL.Insert(inv);
            }
            catch (Exception ex)
            {
                // Lỗi Foreign Key (Mã Bàn không tồn tại) có thể xuất hiện ở đây
                MessageBox.Show("Lỗi khi thêm hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        private int UpdateInvoice()
        {
            try
            {
                // 1. Kiểm tra ID hóa đơn hiện tại
                if (invoiceCurrent == null || invoiceCurrent.ID <= 0)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn cần cập nhật.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return -1;
                }

                // 2. Kiểm tra các giá trị bắt buộc
                if (!int.TryParse(txtTableID.Text, out int tableId))
                {
                    MessageBox.Show("Mã Bàn không hợp lệ.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return -1;
                }
                // Giả định AccountID là INT (hoặc string, cần đồng bộ)
                if (!int.TryParse(txtAccountID.Text, out int accountId))
                {
                    MessageBox.Show("Mã Tài khoản không hợp lệ.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return -1;
                }

                Invoice inv = new Invoice();

                // RẤT QUAN TRỌNG: Gán ID để WHERE mệnh đề UPDATE hoạt động đúng
                inv.ID = invoiceCurrent.ID;

                inv.TableID = tableId;
                inv.Total = invoiceCurrent.Total; // Giữ nguyên Total (vì Total được tính từ chi tiết)
                inv.Discount = double.TryParse(txtDiscount.Text, out double dis) ? dis : 0;
                inv.Tax = double.TryParse(txtTax.Text, out double tax) ? tax : 0;

                // SỬA LỖI CÚ PHÁP VÀ ĐỒNG BỘ KIỂU DỮ LIỆU Status
                // Giả định txtActive.Text chứa chuỗi trạng thái như "Đã thanh toán"
                inv.Active = txtActive.Text.Trim(); // SỬA LỖI CÚ PHÁP

                inv.AccountID = accountId; // SỬ DỤNG accountId (kiểu INT)

                // Kiểm tra CheckoutDate có phải là ngày mặc định không
                if (dtpDate.Value.Date == DateTime.Now.Date && inv.Active == "Chưa thanh toán")
                {
                    // Nếu vẫn là ngày hiện tại và chưa thanh toán, coi là NULL
                    inv.CheckoutDate = DateTime.MinValue;
                }
                else
                {
                    inv.CheckoutDate = dtpDate.Value;
                }

                InvoiceBL invoiceBL = new InvoiceBL();
                // Giả định hàm Update() gọi DA Layer và truyền Action=1.
                return invoiceBL.Update(inv);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {

            int result = InsertInvoice();
            if (result > 0)
            {
                MessageBox.Show("Thêm hóa đơn thành công!");
                LoadInvoice();
                ClearForm();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int result = InsertInvoice();
            if (result > 0)
            {
                MessageBox.Show("Thêm hóa đơn thành công!");
                LoadInvoice();
                ClearForm();
            }
            LoadInvoice();
            ClearForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để xóa.");
                return;
            }

            int id = int.Parse(txtID.Text);
            if (MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Invoice inv = new Invoice();   // tạo đối tượng hóa đơn
                inv.ID = id;                   // gán ID cần xóa
                invoiceBL.Delete(inv);         // gọi hàm Delete()
                LoadInvoice();
                ClearForm();
            }

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadInvoice();
            ClearForm();
        }

        private void ClearForm()
        {
            txtID.Clear();
            txtTableID.Clear();
            txtTotal.Clear();
            txtDiscount.Clear();
            txtTax.Clear();
            txtAccountID.Clear();
            
            dtpDate.Value = DateTime.Now;
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            int result = UpdateInvoice();
            if (result > 0)
            {
                MessageBox.Show("Thêm hóa đơn thành công!");
              
            }
            LoadInvoice();
            ClearForm();
        }
    }
}
