using BusinessLogic;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Xml.Linq;

namespace RestaurantManagementProject
{
    public partial class frmTable : Form
    {
        private List<Table> listTable;
       

        public frmTable()
        {
            InitializeComponent();
        }

        private void frmTable_Load(object sender, EventArgs e)
        {
            Clear();
            LoadTableDataToListView();
        }

        private void Clear()
        {
            txtID.Clear();
            txtName.Clear();
            txtStatus.Clear();
            txtSeats.Clear();
        }

        private void LoadTableDataToListView()
        {
            TableBL tableBL = new TableBL();
            listTable = tableBL.GetAll();

            lsvTable.Items.Clear();
            int count = 1;

            foreach (Table table in listTable)
            {
                ListViewItem item = new ListViewItem(count.ToString());
                item.SubItems.Add(table.ID.ToString());
                
                item.SubItems.Add(table.Name);
                item.SubItems.Add(table.Status.ToString());
                item.SubItems.Add(table.Seats.ToString());

               

                lsvTable.Items.Add(item);
                count++;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Table table = new Table
            {
                
                Name = txtName.Text,
                Status = txtStatus.Text,
                Seats = txtSeats.Text,
                
            };

            TableBL tableBL = new TableBL();
            tableBL.Insert(table);
            LoadTableDataToListView();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lsvTable.SelectedItems.Count == 0)
                return;

            Table table = new Table
            {
                ID = Convert.ToInt32(txtID.Text),
                
                Name = txtName.Text,
                Status = txtStatus.Text,
                Seats = txtSeats.Text,
                
            };

            TableBL tableBL = new TableBL();
            tableBL.Update(table);
            LoadTableDataToListView();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lsvTable.SelectedItems.Count == 0)
                return;

            Table table = new Table
            {
                ID = Convert.ToInt32(txtID.Text)
            };

            TableBL tableBL = new TableBL();
            tableBL.Delete(table);
            LoadTableDataToListView();
        }

        private void lsvTable_Click(object sender, EventArgs e)
        {
            if (lsvTable.SelectedItems.Count == 0)
                return;

            ListViewItem item = lsvTable.SelectedItems[0];
            txtID.Text = item.SubItems[1].Text;
            
            txtName.Text = item.SubItems[2].Text;
            txtStatus.Text = item.SubItems[3].Text;
            txtSeats.Text = item.SubItems[4].Text;
            
        }
    }
}
