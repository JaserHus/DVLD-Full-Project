using DVLD.Licenses;
using DVLD.Licenses.Detain_License;
using DVLD.Licenses.Locald_Driving_License;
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
using System.Xml.Linq;

namespace DVLD.Applications.ReleaseDetainedLicense
{

    public partial class frmManageDetainedLicenses : Form
    {
        private DataTable _dtDetainedLicenses;
        private DataView _dvDetainedLicenses;
        public frmManageDetainedLicenses()
        {
            InitializeComponent();
        }

        private void _LoadDetainedLicensesList()
        {
            _dtDetainedLicenses = clsDetainedLicense.GetAllDetainedLicense();
            dgvdetainedList.DataSource = _dtDetainedLicenses;
            dgvdetainedList.ReadOnly = true;

            int recordCount = _dtDetainedLicenses.Rows.Count;

            if (recordCount > 0)
            {
                dgvdetainedList.Columns["DetainID"].HeaderText = "Detain ID";
                dgvdetainedList.Columns["LicenseID"].HeaderText = "License ID";
                dgvdetainedList.Columns["NationalNo"].HeaderText = "National No";
                dgvdetainedList.Columns["FullName"].HeaderText = "Full Name";
                dgvdetainedList.Columns["DetainDate"].HeaderText = "Detain Date";
                dgvdetainedList.Columns["IsReleased"].HeaderText = "Is Released";
                dgvdetainedList.Columns["FineFees"].HeaderText = "Fine Fees";
                dgvdetainedList.Columns["ReleaseDate"].HeaderText = "Release Date";
                dgvdetainedList.Columns["ReleaseApplicationID"].HeaderText = "Release A.ID";

                dgvdetainedList.Columns["DetainID"].Width = 70;
                dgvdetainedList.Columns["LicenseID"].Width = 70;
                dgvdetainedList.Columns["NationalNo"].Width = 90;
                dgvdetainedList.Columns["DetainDate"].Width = 120;
                dgvdetainedList.Columns["IsReleased"].Width = 80;
                dgvdetainedList.Columns["FineFees"].Width = 80;
                dgvdetainedList.Columns["ReleaseDate"].Width = 120;
                dgvdetainedList.Columns["ReleaseApplicationID"].Width = 100;

                dgvdetainedList.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            lblRecordsCount.Text = recordCount.ToString();
        }
        private void frmManageDetainedLicenses_Load(object sender, EventArgs e)
        {
            _LoadDetainedLicensesList();
            cbFilterBy.SelectedIndex = 0;
            cbIsReleased.Visible = false;
            txtbFilter.Visible = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtbFilter.Visible = ((cbFilterBy.Text != "Is Released") && (cbFilterBy.Text != "None"));
            if(txtbFilter.Visible)
                txtbFilter.Focus();

            cbIsReleased.Visible = (cbFilterBy.Text == "Is Released");

            if (cbFilterBy.Text == "Is Released")
                cbIsReleased.SelectedIndex = 0; // All

            txtbFilter.Clear();
        }

        private void txtbFilter_TextChanged_1(object sender, EventArgs e)
        {

            _dvDetainedLicenses = _dtDetainedLicenses.DefaultView;



            switch (cbFilterBy.Text)
            {
                case "None":
                    {
                        _dvDetainedLicenses.RowFilter = "";
                        break;
                    }
                case "Detain ID":
                    {

                        _dvDetainedLicenses.RowFilter = $"Convert(DetainID, 'System.String') LIKE '{txtbFilter.Text}%'";
                        break;
                    }

                case "National No":
                    {

                        _dvDetainedLicenses.RowFilter = $"NationalNo LIKE '{txtbFilter.Text}%'";
                        break;
                    }
                case "Full Name":
                    {

                        _dvDetainedLicenses.RowFilter = $"FullName LIKE '%{txtbFilter.Text}%'";
                        break;
                    }
                case "Release Application ID":
                    {

                        _dvDetainedLicenses.RowFilter = $"Convert(ReleaseApplicationID, 'System.String') LIKE '{txtbFilter.Text}%'";
                        break;
                    }

                default:
                    break;



            }

            dgvdetainedList.DataSource = _dvDetainedLicenses;
            lblRecordsCount.Text = dgvdetainedList.Rows.Count.ToString();

        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            _dvDetainedLicenses = _dtDetainedLicenses.DefaultView;
            switch (cbIsReleased.Text)
            {
                case "All":
                    {
                        _dvDetainedLicenses.RowFilter = "";
                        break;
                    }
                case "Yes":
                    {
                        _dvDetainedLicenses.RowFilter = "IsReleased = True";
                        break;
                    }
                case "No":
                    _dvDetainedLicenses.RowFilter = "IsReleased = false";
                    break;
            }
            dgvdetainedList.DataSource = _dvDetainedLicenses;
            lblRecordsCount.Text = dgvdetainedList.Rows.Count.ToString();

        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
            _LoadDetainedLicensesList();
        }

        private void btnReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
            _LoadDetainedLicensesList();

        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
           string NationalNo = (string)dgvdetainedList.CurrentRow.Cells[2].Value;
            frmShowPersonInfo frm = new frmShowPersonInfo(NationalNo);
            frm.ShowDialog();
            _LoadDetainedLicensesList();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvdetainedList.CurrentRow.Cells[1].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
            _LoadDetainedLicensesList();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvdetainedList.CurrentRow.Cells[1].Value;
            int PersonID = clsLicense.Find(LicenseID).DriverInfo.PersonID;
            frmShowPersonLicenseHistory  frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
            _LoadDetainedLicensesList();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvdetainedList.CurrentRow.Cells[1].Value;
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense(LicenseID);
            frm.ShowDialog();
            _LoadDetainedLicensesList();
        }
    }
}



