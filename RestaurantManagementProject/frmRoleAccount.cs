using System;
using System.Data;
using System.Windows.Forms;
using BusinessLogic;
using DataAccess;

namespace RestaurantManagementProject
{
    public partial class frmRoleAccount : Form
    {
        private RoleAccountBL roleAccBL = new RoleAccountBL();
        private AccountBL accBL = new AccountBL();
        private RoleBL roleBL = new RoleBL();
        private bool isNew = false;

        public frmRoleAccount()
        {
            InitializeComponent();
        }

        private void frmRoleAccount_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            // keep binding to full DataTable so SelectedValue/SelectedItem can be resolved
            var accounts = accBL.GetAll();
            cboAccount.DataSource = accounts;
            cboAccount.DisplayMember = "Username";
            // do not assume what ValueMember the DataTable contains; keep Username as a reliable fallback
            if (accounts.Columns.Contains("ID"))
                cboAccount.ValueMember = "ID";
            else if (accounts.Columns.Contains("AccountID"))
                cboAccount.ValueMember = "AccountID";
            else
                cboAccount.ValueMember = "Username";

            var roles = roleBL.GetAll();
            cboRole.DataSource = roles;
            cboRole.DisplayMember = "RoleName";
            // Role table often has RoleID/ID - prefer RoleID if present
            if (roles.Columns.Contains("RoleID"))
                cboRole.ValueMember = "RoleID";
            else if (roles.Columns.Contains("ID"))
                cboRole.ValueMember = "RoleName";
            else
                cboRole.ValueMember = "RoleName";
        }

        private void LoadData()
        {
            dgvRoleAccount.DataSource = roleAccBL.GetAll();
        }

        private void ClearForm()
        {
            cboAccount.SelectedIndex = -1;
            cboRole.SelectedIndex = -1;
            chkActived.Checked = true;
            txtNotes.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Basic UI validation
            if (string.IsNullOrWhiteSpace(cboAccount.Text) || string.IsNullOrWhiteSpace(cboRole.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản và quyền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Resolve Account ID from SelectedValue, SelectedItem or Text
                int accountId = 0;
                object acctVal = cboAccount.SelectedValue;

                if (acctVal != null && int.TryParse(acctVal.ToString(), out int parsedId))
                {
                    accountId = parsedId;
                }
                else
                {
                    // Try DataRowView (bound item)
                    if (cboAccount.SelectedItem is DataRowView drv)
                    {
                        if (drv.DataView.Table.Columns.Contains("ID") && int.TryParse(drv["ID"].ToString(), out parsedId))
                            accountId = parsedId;
                        else if (drv.DataView.Table.Columns.Contains("AccountID") && int.TryParse(drv["AccountID"].ToString(), out parsedId))
                            accountId = parsedId;
                        else if (drv.DataView.Table.Columns.Contains("Username"))
                            accountId = accBL.GetAccountIDByUsername(drv["Username"].ToString());
                    }
                    else
                    {
                        // Fallback: try to find by username text
                        string usernameText = cboAccount.Text?.Trim();
                        if (!string.IsNullOrEmpty(usernameText))
                            accountId = accBL.GetAccountIDByUsername(usernameText);
                    }
                }

                if (accountId == 0)
                {
                    MessageBox.Show("Không thể xác định Account ID. Vui lòng chọn tài khoản hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Resolve RoleID (string). Use SelectedValue, DataRowView or Text
                string roleId = null;
                object roleVal = cboRole.SelectedValue;
                if (roleVal != null)
                    roleId = roleVal.ToString();
                else if (cboRole.SelectedItem is DataRowView rdrv && rdrv.DataView.Table.Columns.Contains("RoleID"))
                    roleId = rdrv["RoleID"].ToString();
                else
                    roleId = cboRole.Text?.Trim();

                if (string.IsNullOrEmpty(roleId))
                {
                    MessageBox.Show("Không thể xác định Role ID. Vui lòng chọn quyền hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                RoleAccount ra = new RoleAccount()
                {
                    AccountID = accountId,
                    RoleID = roleId,
                    Actived = chkActived.Checked,
                    Notes = txtNotes.Text
                };

                int rows = roleAccBL.Insert(ra);

                if (rows > 0)
                    MessageBox.Show("Thêm quyền thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Thêm quyền thất bại hoặc quyền đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadData();
            ClearForm();
            isNew = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvRoleAccount.CurrentRow == null || dgvRoleAccount.CurrentRow.Cells["AccountID"]?.Value == null)
            {
                MessageBox.Show("Vui lòng chọn một bản ghi trong danh sách để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvRoleAccount.CurrentRow.Cells["RoleID"]?.Value == null)
            {
                MessageBox.Show("Không thể xác định Quyền (RoleID) của bản ghi đã chọn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int oldAccountID = Convert.ToInt32(dgvRoleAccount.CurrentRow.Cells["AccountID"].Value);
                string oldRoleID = dgvRoleAccount.CurrentRow.Cells["RoleID"].Value.ToString();

                RoleAccount roleacc = new RoleAccount()
                {
                    AccountID = oldAccountID,
                    RoleID = oldRoleID,
                    Actived = chkActived.Checked,
                    Notes = txtNotes.Text
                };

                int rowsAffected = roleAccBL.Update(roleacc);
                if (rowsAffected > 0)
                    MessageBox.Show("Cập nhật quyền thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Cập nhật thất bại. Không có thay đổi hoặc bản ghi không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // reload data so grid reflects the change
                LoadData();
                ClearForm();
                isNew = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật quyền: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRoleAccount.CurrentRow != null)
            {
                
                string username = dgvRoleAccount.CurrentRow.Cells["Username"].Value.ToString();
                string roleID = dgvRoleAccount.CurrentRow.Cells["RoleID"].Value.ToString();

                string msg = $"Bạn có chắc muốn xóa quyền'{roleID}'khỏi tài khoản '{username}' không?";

                if (MessageBox.Show(msg, "Xác nhận xóa quyền", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                            AccountBL accBL = new AccountBL();
                        int accountID = accBL.GetAccountIDByUsername(username);

                        if (accountID == 0)
                        {
                            MessageBox.Show("Không tìm thấy ID tài khoản hợp lệ.", "Lỗi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // 3. TẠO ĐỐI TƯỢNG RA VỚI ACCOUNTID VÀ ROLEID
                        RoleAccount ra = new RoleAccount()
                        {
                            AccountID = accountID,
                            RoleID = roleID,
                            Notes = null
                        };

                        // 4. THỰC HIỆN XÓA
                        int rowsAffected = roleAccBL.Delete(ra);

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa quyền thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Xóa thất bại. Liên kết không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void dgvRoleAccount_CellClick(object sender, DataGridViewCellEventArgs e)
{
    if (e.RowIndex >= 0 && dgvRoleAccount.CurrentRow != null)
    {
        DataGridViewRow currentRow = dgvRoleAccount.CurrentRow;
        
        // Lấy Username và RoleName (Giả định NOT NULL, nhưng vẫn nên kiểm tra DBNull nếu có thể)
        if (currentRow.Cells["Username"].Value != DBNull.Value)
            cboAccount.Text = currentRow.Cells["Username"].Value.ToString();
        else
            cboAccount.Text = string.Empty; // Hoặc xử lý theo cách khác

        if (currentRow.Cells["RoleName"].Value != DBNull.Value)
            cboRole.Text = currentRow.Cells["RoleName"].Value.ToString();
        else
            cboRole.Text = string.Empty; // Hoặc xử lý theo cách khác

        // === XỬ LÝ LỖI: CỘT ACTIVED ===
        object activedValue = currentRow.Cells["Actived"].Value;
        
        // Kiểm tra xem giá trị có phải là DBNull.Value hay không
        if (activedValue != null && activedValue != DBNull.Value) 
        {
            // Lỗi đã được giải quyết: Chỉ Convert khi giá trị không phải là DBNull
            chkActived.Checked = Convert.ToBoolean(activedValue); 
        }
        else
        {
            // Thiết lập giá trị mặc định nếu là NULL
            chkActived.Checked = true; 
        }

        // === XỬ LÝ CỘT NOTES ===
        object notesValue = currentRow.Cells["Notes"].Value;

        if (notesValue != null && notesValue != DBNull.Value) 
        {
            txtNotes.Text = notesValue.ToString();
        }
        else
        {
            txtNotes.Clear();
        }

        isNew = false;
    }
}

        public void LoadForAccount(string accountName)
        {
            cboAccount.SelectedValue = accountName;
            DataTable dt = roleAccBL.GetByAccountName(accountName);
            dgvRoleAccount.DataSource = dt;
            this.Text = $"Phân quyền cho tài khoản: {accountName}";
        }

    }
}
