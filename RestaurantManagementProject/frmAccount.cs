using System;
using System.Data;
using System.Windows.Forms;
using BusinessLogic;
using DataAccess;

namespace RestaurantManagementProject
{
    public partial class frmAccount : Form
    {
        private AccountBL bl = new AccountBL();
        private bool isNew = false;

        public frmAccount()
        {
            InitializeComponent();
        }

        private void dgvAccount_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvAccount.CurrentRow != null)
            {
                string accName = dgvAccount.CurrentRow.Cells["AccountName"].Value.ToString();

                frmRoleAccount frm = new frmRoleAccount();
                frm.LoadForAccount(accName);
                frm.ShowDialog();
            }
        }


        private void frmAccount_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvAccount.DataSource = bl.GetAll();
        }

        private void ClearForm()
        {
            txtAccountName.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccountName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên tài khoản và Mật khẩu là bắt buộc.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Account acc = new Account()
                {
                    ID = 0, // ensure insert path
                    AccountName = txtAccountName.Text.Trim(),
                    Password = txtPassword.Text,
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text
                };

                int rowsAffected = bl.Insert(acc);

                if (rowsAffected > 0)
                    MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Thêm tài khoản thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                LoadData();
                ClearForm();
                isNew = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Ensure a row is selected to update
            if (dgvAccount.CurrentRow == null || dgvAccount.CurrentRow.Cells["ID"].Value == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAccountName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên tài khoản và Mật khẩu là bắt buộc.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Account acc = new Account()
                {
                    ID = Convert.ToInt32(dgvAccount.CurrentRow.Cells["ID"].Value),
                    AccountName = txtAccountName.Text.Trim(),
                    Password = txtPassword.Text,
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text
                };

                int rowsAffected = bl.Update(acc);

                if (rowsAffected > 0)
                    MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Không có thay đổi hoặc cập nhật thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData();
                ClearForm();
                isNew = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAccount.CurrentRow != null)
            {
                // LẤY ID VÀ USERNAME
                // Đảm bảo tên cột trong DataGridView là "ID" và "Username"
                int accID = Convert.ToInt32(dgvAccount.CurrentRow.Cells["ID"].Value);
                string accName = dgvAccount.CurrentRow.Cells["Username"].Value.ToString();

                string msg = $"Bạn có chắc muốn xóa tài khoản '{accName}' (ID: {accID}) không?";

                if (MessageBox.Show(msg, "Xác nhận xóa tài khoản", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    Account acc = new Account()
                    {
                        ID = accID, // GÁN GIÁ TRỊ ID
                        AccountName = accName
                    };

                    // bl.Delete() cần gọi hàm InsertUpdateDelete(acc, 2)
                    int rowsAffected = bl.Delete(acc);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Đã xóa tài khoản '{accName}' thành công.", "Thông báo");
                    }
                    else
                    {
                        MessageBox.Show("Xóa tài khoản thất bại hoặc tài khoản không tồn tại.", "Lỗi xóa");
                    }

                    LoadData();
                    ClearForm();
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            ClearForm();
            isNew = false;
        }

        private void dgvAccount_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvAccount.CurrentRow != null)
            {
                txtAccountName.Text = dgvAccount.CurrentRow.Cells["Username"].Value.ToString();
                txtPassword.Text = dgvAccount.CurrentRow.Cells["Password"].Value.ToString();
                txtFullName.Text = dgvAccount.CurrentRow.Cells["Displayname"].Value.ToString();
                txtEmail.Text = dgvAccount.CurrentRow.Cells["Email"].Value.ToString();
                txtPhone.Text = dgvAccount.CurrentRow.Cells["Phone"].Value.ToString();
                isNew = false;
            }
        }
    }
}
