using System;
using System.Data;
using System.Windows.Forms;
using BusinessLogic;
using DataAccess;

namespace RestaurantManagementProject
{
    public partial class frmRole : Form
    {
        private RoleBL bl = new RoleBL();
        private bool isNew = false;

        public frmRole()
        {
            InitializeComponent();
        }

        private void frmRole_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvRole.DataSource = bl.GetAll();
        }

        private void ClearForm()
        {
            txtID.Clear();
            txtRoleName.Clear();
            txtRoleName.Clear();
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            isNew = true;
            ClearForm();
           
            txtID.Text = string.Empty;
            txtRoleName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên quyền.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRoleName.Focus();
                return;
            }

            Role role = new Role()
            {
                ID = txtID.Text,
                RoleName = txtRoleName.Text,
                
            };

            if (isNew)
                bl.Insert(role);
            else
                bl.Update(role);

            LoadData();
            ClearForm();
            isNew = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRole.CurrentRow != null)
            {
                string id = dgvRole.CurrentRow.Cells["ID"].Value.ToString();
                if (MessageBox.Show("Bạn có chắc muốn xóa quyền này không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Role role = new Role() { ID = id };
                    bl.Delete(role);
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

        private void dgvRole_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvRole.CurrentRow != null)
            {
                txtID.Text = dgvRole.CurrentRow.Cells["RoleID"].Value.ToString();
                txtRoleName.Text = dgvRole.CurrentRow.Cells["Name"].Value.ToString();
               
               
                isNew = false;
            }
        }
    }
}
