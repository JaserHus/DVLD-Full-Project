using DVLD.Licenses;
using DVLD.Licenses.International_Driving_License;
using DVLD.People;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications.International_License_Application
{
    public partial class frmManageInternationalLicenses : Form
    {
        private DataTable _dtInternationalLicenses;
        private DataView _dvInternationalLicenses;
        public frmManageInternationalLicenses()
        {
            InitializeComponent();
        }

        private void _ShowInternationalLicensesList()
        {
            _dtInternationalLicenses = clsInternationalLicense.GetAllInternationalLicenses();
            dgvInternationalLicenses.DataSource = _dtInternationalLicenses;
            dgvInternationalLicenses.ReadOnly = true;

            int recordCount = _dtInternationalLicenses.Rows.Count;

            if (recordCount > 0)
            {
                dgvInternationalLicenses.Columns["InternationalLicenseID"].HeaderText = "I.License ID";
                dgvInternationalLicenses.Columns["ApplicationID"].HeaderText = "Application ID";
                dgvInternationalLicenses.Columns["DriverID"].HeaderText = "Driver ID";
                dgvInternationalLicenses.Columns["IssuedUsingLocalLicenseID"].HeaderText = "L.License ID";
                dgvInternationalLicenses.Columns["IssueDate"].HeaderText = "Issue Date";
                dgvInternationalLicenses.Columns["ExpirationDate"].HeaderText = "Expiration Date";
                dgvInternationalLicenses.Columns["IsActive"].HeaderText = "Is Active";
                dgvInternationalLicenses.Columns["CreatedByUserID"].HeaderText = "Created By User ID";

                dgvInternationalLicenses.Columns["InternationalLicenseID"].Width = 100;
                dgvInternationalLicenses.Columns["ApplicationID"].Width = 100;
                dgvInternationalLicenses.Columns["DriverID"].Width = 80;
                dgvInternationalLicenses.Columns["IssuedUsingLocalLicenseID"].Width = 100;
                dgvInternationalLicenses.Columns["IssueDate"].Width = 120;
                dgvInternationalLicenses.Columns["ExpirationDate"].Width = 120;
                dgvInternationalLicenses.Columns["IsActive"].Width = 70;


                dgvInternationalLicenses.Columns["CreatedByUserID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            lblRecordsCount.Text = recordCount.ToString();
        }


        private void frmManageInternationalLicenses_Load(object sender, EventArgs e)
        {

            _ShowInternationalLicensesList();
            cbFilterBy.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnAddNewLocalDrivingLicense_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
            _ShowInternationalLicensesList();
        }

        private void txtbSearch_TextChanged(object sender, EventArgs e)
        {
            DataView _dvInternationalLicenses = _dtInternationalLicenses.DefaultView;


            switch (cbFilterBy.Text)
            {
                case "None":
                    {
                        _dvInternationalLicenses.RowFilter = "";
                        break;
                    }
                case "Driver ID":
                    {

                        _dvInternationalLicenses.RowFilter = $"Convert(DriverID, 'System.String') LIKE '{txtbSearch.Text}%'";
                        break;
                    }

                case "Local License ID":
                    {

                        _dvInternationalLicenses.RowFilter = $"Convert(IssuedUsingLocalLicenseID, 'System.String') LIKE '{txtbSearch.Text}%'";
                        break;
                    }
                case "International License ID":
                    {

                        _dvInternationalLicenses.RowFilter = $"Convert(InternationalLicenseID, 'System.String') LIKE '{txtbSearch.Text}%'";
                        break;
                    }


                default:
                    break;



            }

            dgvInternationalLicenses.DataSource = _dvInternationalLicenses;
            lblRecordsCount.Text = dgvInternationalLicenses.Rows.Count.ToString();

        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            _dvInternationalLicenses = _dtInternationalLicenses.DefaultView;
            switch (cbIsActive.Text)
            {
                case "All":
                    {
                        _dvInternationalLicenses.RowFilter = "";
                        break;
                    }
                case "Yes":
                    {
                        _dvInternationalLicenses.RowFilter = "IsActive = True";
                        break;
                    }
                case "No":
                    _dvInternationalLicenses.RowFilter = "IsActive = false";
                    break;
            }
            dgvInternationalLicenses.DataSource = _dvInternationalLicenses;
            lblRecordsCount.Text = dgvInternationalLicenses.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtbSearch.Visible = ((cbFilterBy.Text != "Is Active") && (cbFilterBy.Text != "None"));
            if (txtbSearch.Visible)
                txtbSearch.Focus();

            cbIsActive.Visible = (cbFilterBy.Text == "Is Active");

            if (cbFilterBy.Text == "Is Active")
                cbIsActive.SelectedIndex = 0; // All

            txtbSearch.Clear();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int DriverID = (int)dgvInternationalLicenses.CurrentRow.Cells[2].Value;
            int PersonID = clsDriver.GetDriverByID (DriverID).PersonID;

            frmShowPersonInfo frm = new frmShowPersonInfo(PersonID);
            frm.ShowDialog();

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int DriverID = (int)dgvInternationalLicenses.CurrentRow.Cells[2].Value;
            int PersonID = clsDriver.GetDriverByID (DriverID).PersonID;
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = (int)dgvInternationalLicenses.CurrentRow.Cells[0].Value;
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseID);
            frm.ShowDialog();


        }
    }
}




