using DVLD.Licenses.Locald_Driving_License;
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

namespace DVLD.Licenses.Controls
{
    public partial class ctrlDriverLicenses : UserControl
    {
        private int _DriverID;
        private clsDriver _Driver;
        private DataTable _dtLocalLicenseHistory;
        private DataTable _dtInternationalHistory;

        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }

        private void _LoadInternatioanlLicenseInfo()
        {
            _dtInternationalHistory = clsInternationalLicense.GetInternationalLicensesByDriverID(_DriverID);


            dgvInternationalList.DataSource = _dtInternationalHistory;
            dgvInternationalList.ReadOnly = true;

            int recordCount = _dtInternationalHistory.Rows.Count;

            if (recordCount > 0)
            {
                dgvInternationalList.Columns["InternationalLicenseID"].HeaderText = "License ID";
                dgvInternationalList.Columns["ApplicationID"].HeaderText = "Application ID";
                dgvInternationalList.Columns["DriverID"].HeaderText = "Driver ID";
                dgvInternationalList.Columns["IssuedUsingLocalLicenseID"].HeaderText = "Local License Used";
                dgvInternationalList.Columns["IssueDate"].HeaderText = "Issue Date";
                dgvInternationalList.Columns["ExpirationDate"].HeaderText = "Expiration Date";
                dgvInternationalList.Columns["IsActive"].HeaderText = "Is Active";
                dgvInternationalList.Columns["CreatedByUserID"].HeaderText = "Created By";

                dgvInternationalList.Columns["InternationalLicenseID"].Width = 80;
                dgvInternationalList.Columns["ApplicationID"].Width = 100;
                dgvInternationalList.Columns["DriverID"].Width = 70;
                dgvInternationalList.Columns["IssuedUsingLocalLicenseID"].Width = 130;
                dgvInternationalList.Columns["IssueDate"].Width = 130;
                dgvInternationalList.Columns["ExpirationDate"].Width = 130;
                dgvInternationalList.Columns["IsActive"].Width = 70;
            }

            lblinternationalRecords.Text = recordCount.ToString();
        }
        private void _LoadLocalLicenseInfo()
        {
            _dtLocalLicenseHistory = clsLicense.GetDriverLicenses(_DriverID);


            dgvLocalLicensesList.DataSource = _dtLocalLicenseHistory;
            dgvLocalLicensesList.ReadOnly = true;

            int recordCount = _dtLocalLicenseHistory.Rows.Count;



            if (recordCount > 0)
            {
                dgvLocalLicensesList.Columns["LicenseID"].HeaderText = "License ID";
                dgvLocalLicensesList.Columns["ApplicationID"].HeaderText = "Application ID";
                dgvLocalLicensesList.Columns["ClassName"].HeaderText = "License Class";
                dgvLocalLicensesList.Columns["IssueDate"].HeaderText = "Issue Date";
                dgvLocalLicensesList.Columns["ExpirationDate"].HeaderText = "Expiration Date";
                dgvLocalLicensesList.Columns["IsActive"].HeaderText = "Is Active";

                dgvLocalLicensesList.Columns["LicenseID"].Width = 80;
                dgvLocalLicensesList.Columns["ApplicationID"].Width = 100;
                dgvLocalLicensesList.Columns["ClassName"].Width = 180;
                dgvLocalLicensesList.Columns["IssueDate"].Width = 130;
                dgvLocalLicensesList.Columns["ExpirationDate"].Width = 130;
                dgvLocalLicensesList.Columns["IsActive"].Width = 70;

                dgvLocalLicensesList.Columns["ClassName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }


            lblrecordsCount.Text = recordCount.ToString();
        }


        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Driver = clsDriver.GetDriverByID(_DriverID);

            if (_Driver == null)
            {
                MessageBox.Show($"There is no Driver With ID {_DriverID}", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _LoadInternatioanlLicenseInfo();
            _LoadLocalLicenseInfo();

        }

        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDriver.GetDriverByPersonID(PersonID);
            if (_Driver == null)
            {
                MessageBox.Show($"There is no driver linked With person ID {PersonID}", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _DriverID = _Driver.DriverID;
            _LoadInternatioanlLicenseInfo();
            _LoadLocalLicenseInfo();
        }


        public void Clear()
        {
            _dtLocalLicenseHistory.Clear();
            _dtInternationalHistory.Clear();
        }



        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tbLocalLicenseHistory)
            {
                int LocalDrivingLicenseID = (int)(dgvLocalLicensesList.CurrentRow.Cells["LicenseID"].Value);

                frmShowLicenseInfo frm = new frmShowLicenseInfo(LocalDrivingLicenseID);

                frm.ShowDialog();
            }
            else if (tabControl1.SelectedTab == tbInternationalLicenseHistory)
            {


                int InternationalLicenseID = (int)dgvLocalLicensesList.CurrentRow.Cells["InternationalLicenseID"].Value;

                MessageBox.Show("International License ID = " + InternationalLicenseID, "International License");
            }
        }

  

       
    }
}
