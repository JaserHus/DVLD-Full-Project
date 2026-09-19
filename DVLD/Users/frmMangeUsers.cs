using DVLD.Global_Classes;
using DVLD.Login;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DVLD.Users
{
    public partial class frmMangeUsers : Form
    {
        private DataTable _dtUsers;
        public frmMangeUsers()
        {
            InitializeComponent();
        }


      
        private void _ShowAllUsers()
        {
            _dtUsers = clsUser.GetAllUsers();
            dgvUsers.DataSource = _dtUsers;

            int recordsCount = _dtUsers.Rows.Count ;
            cbFindyBy.SelectedIndex = 0;

            if (recordsCount > 0)
            {
                dgvUsers.Columns["UserID"].HeaderText = "User ID";
                dgvUsers.Columns["UserID"].Width = 110;

                dgvUsers.Columns["PersonID"].HeaderText = "Person ID";
                dgvUsers.Columns["PersonID"].Width = 120;

                dgvUsers.Columns["FullName"].HeaderText = "Full Name";
                dgvUsers.Columns["FullName"].Width = 350;

                dgvUsers.Columns["UserName"].HeaderText = "UserName";
                dgvUsers.Columns["UserName"].Width = 120;

                dgvUsers.Columns["IsActive"].HeaderText = "Is Active";
                dgvUsers.Columns["IsActive"].Width = 120;
                lblRecordsCount.Text = recordsCount.ToString();

            }
        }
        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void frmMangeUsers_Load(object sender, EventArgs e)
        {
           
            _ShowAllUsers();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtbSearch_TextChanged(object sender, EventArgs e)
        {
            DataView dvUsers = _dtUsers.DefaultView;

            switch (cbFindyBy.Text)
            {
                case "None":
                    dvUsers.RowFilter = "";
                    break;
                case "User ID":
                    dvUsers.RowFilter = $"Convert(UserID, 'System.String') LIKE '{txtbSearch.Text}%'";
                    break;
                case "Person ID":
                    dvUsers.RowFilter = $"Convert(PersonID, 'System.String') LIKE '{txtbSearch.Text}%'";
                    break;
                case "Full Name":
                    dvUsers.RowFilter = $"FullName LIKE '%{txtbSearch.Text}%'";
                    break;
                case "UserName":
                    dvUsers.RowFilter = $"UserName LIKE '%{txtbSearch.Text}%'";
                    break;
              
                default:
                    break;
            }
            dgvUsers.DataSource = dvUsers;
            lblRecordsCount.Text = dgvUsers.Rows.Count.ToString();
        }

        private void cbFindyBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtbSearch.Visible =( (cbFindyBy.Text != "Is Active" ) && (cbFindyBy.Text != "None"));
            cbIsActive.Visible = (cbFindyBy.Text == "Is Active");

            if (cbFindyBy.Text == "Is Active")
                cbIsActive.SelectedIndex = 0; // All

            txtbSearch.Clear();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataView dvUsers = _dtUsers.DefaultView;

            switch (cbIsActive.Text)
            {
                case "All":
                    dvUsers.RowFilter = "";
                    break;

                case "Yes":
                    dvUsers.RowFilter = "IsActive = true";
                    break;

                case "No":
                    dvUsers.RowFilter = "IsActive = false";
                    break;
            }

            dgvUsers.DataSource = dvUsers;
            lblRecordsCount.Text = dvUsers.Count.ToString();
        }

        private void txtbSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
         
            // Allow digits only for User ID and Person ID
            if (cbFindyBy.Text == "User ID" || cbFindyBy.Text == "Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserDetails frm = new frmShowUserDetails((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Send Email functionality is not implemented yet.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Phone Call functionality is not implemented yet.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser();
            frmAddUpdateUser.ShowDialog();
            _ShowAllUsers();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _ShowAllUsers();

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int userID = (int)dgvUsers.CurrentRow.Cells[0].Value;
            if (userID == clsGlobal.currentUser.UserID)
            {
                MessageBox.Show("Can't Delete this user, because it is the current user.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _ShowAllUsers();
                return;
            }

            if (MessageBox.Show("Are You Sure You Want To Delete [" + userID+ "] ", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsUser.DeleteUser(userID))
                {
                    MessageBox.Show("User Deleted Successfully.");
                   _ShowAllUsers() ;
                }

                else
                    MessageBox.Show("User is not deleted.");
            }


        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser();
            frmAddUpdateUser.ShowDialog();
            _ShowAllUsers();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePasswrod frm = new frmChangePasswrod((int) dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _ShowAllUsers();
        }
    }
}
