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

namespace DVLD.Applications.LocalDrivingLicense
{
    public partial class frmManageLocalDrivingLicenseApplications : Form
    {
        private DataTable _dtLocalLicenseApp;
        
        public frmManageLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private void _ShowLocalDrivingLicenseApplications()
        {
            _dtLocalLicenseApp = clsLocalDrivingLicenseApplications.GetAllLocalDrivingLicenseApplications();
            dgvLocalDrivingLicenseApplications.DataSource = _dtLocalLicenseApp;
            dgvLocalDrivingLicenseApplications.ReadOnly = true;
            int RecordCount = _dtLocalLicenseApp.Rows.Count;

            if (RecordCount > 0)
            {
                dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLocalDrivingLicenseApplications.Columns[0].Width = 70;

                dgvLocalDrivingLicenseApplications.Columns[1].HeaderText = "Driving Class";
                dgvLocalDrivingLicenseApplications.Columns[1].Width = 200;

                dgvLocalDrivingLicenseApplications.Columns[2].HeaderText = "National No.";
                dgvLocalDrivingLicenseApplications.Columns[2].Width = 70;

                dgvLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full Name";
                dgvLocalDrivingLicenseApplications.Columns[3].Width = 250;

                dgvLocalDrivingLicenseApplications.Columns[4].HeaderText = "Application Date";
                dgvLocalDrivingLicenseApplications.Columns[4].Width = 150;

                dgvLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed Test";
                dgvLocalDrivingLicenseApplications.Columns[5].Width = 100;

                dgvLocalDrivingLicenseApplications.Columns[6].HeaderText = "Status";
                dgvLocalDrivingLicenseApplications.Columns[6].Width = 150;

                lblRecordsCount.Text = RecordCount.ToString();

            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmManageLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _ShowLocalDrivingLicenseApplications();
            cbFindyBy.SelectedIndex = 0;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtbSearch_TextChanged(object sender, EventArgs e)
        {
            DataView dvLocalLicenseApp = _dtLocalLicenseApp.DefaultView;
            switch (cbFindyBy.Text)
            {
                case "None":
                    {
                        dvLocalLicenseApp.RowFilter = "";
                        break;
                    }
                case "L.D.L.AppID":
                    {
                        if (txtbSearch.Text == "")

                            dvLocalLicenseApp.RowFilter = "";  // show all till id being written in the text box
                        else

                            dvLocalLicenseApp.RowFilter = $" Convert(LocalDrivingLicenseApplicationID,'System.String' ) LIKE '{txtbSearch.Text}%'";
                        break;
                    }
                case "National No":
                    {
                        dvLocalLicenseApp.RowFilter = $"NationalNo LIKE '{txtbSearch.Text}%'"; ;
                        break;
                    }
                case "Full Name":
                    {
                        dvLocalLicenseApp.RowFilter = $"FullName Like'%{txtbSearch.Text}%'";
                        break;
                    }

                case "Status":
                    {
                        dvLocalLicenseApp.RowFilter = $"Status LIKE '{txtbSearch.Text}%'"; ;
                        break;
                    }
                
            }

            dgvLocalDrivingLicenseApplications.DataSource = dvLocalLicenseApp;
            lblRecordsCount .Text = dvLocalLicenseApp.Count.ToString();
        }

        private void cbFindyBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear the search box
         
            txtbSearch.Clear();

        }

        private void txtbSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFindyBy.Text == "L.D.L.AppID") // do not allow to enter chars if the filter is id
            {
                if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;

            }
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
            _ShowLocalDrivingLicenseApplications();
                
        }

        private void sToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm  =new frmAddUpdateLocalDrivingLicenseApplication((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _ShowLocalDrivingLicenseApplications();
        }
    }
}
