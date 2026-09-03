using DVLD.Licenses.Locald_Driving_License;
using DVLD.Tests;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business.clsApplication;
using static DVLD_Business.clsTestType;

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


        private void _UpdateContextMenuItems()
        {
            int LocadDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplications localDrivingLicenseApplications = clsLocalDrivingLicenseApplications.GetLocalDrivingLicenseApplicationsByID(LocadDrivingLicenseApplicationID);

            int TotalPassedTests = clsTests.GetPassedTestCount(LocadDrivingLicenseApplicationID);
            bool LicenseExists = localDrivingLicenseApplications.IsLicenseIssued();

            issueToolStripMenuItem.Enabled = (TotalPassedTests == 3) && !LicenseExists;

            showLicenseToolStripMenuItem.Enabled = LicenseExists;
            editApplicationToolStripMenuItem.Enabled = !LicenseExists && (localDrivingLicenseApplications.ApplicationInfo.ApplicationStatus == clsApplication.enApplicationStatus.New);
            scheduleTestToolStripMenuItem.Enabled = !LicenseExists;

            canceleApplicationToolStripMenuItem.Enabled = (localDrivingLicenseApplications.ApplicationInfo.ApplicationStatus == clsApplication.enApplicationStatus.New) ;

            deleteApplicationToolStripMenuItem.Enabled =(localDrivingLicenseApplications.ApplicationInfo.ApplicationStatus == clsApplication.enApplicationStatus.New);

            bool visionPassed = clsTestAppointments.IsTestTypeAlreadyPassed(LocadDrivingLicenseApplicationID, (int)clsTestType.enTestType.VisionTest);
             bool writtenPassed = clsTestAppointments.IsTestTypeAlreadyPassed(LocadDrivingLicenseApplicationID, (int)clsTestType.enTestType.WrittenTest);
              bool streetPassed = clsTestAppointments.IsTestTypeAlreadyPassed(LocadDrivingLicenseApplicationID, (int)clsTestType.enTestType.StreetTest);


            scheduleTestToolStripMenuItem.Enabled = (!visionPassed || !writtenPassed || !streetPassed) && (localDrivingLicenseApplications.ApplicationInfo.ApplicationStatus == clsApplication.enApplicationStatus.New);

            if (scheduleTestToolStripMenuItem.Enabled)
            {
                //To Allow Schdule vision test, Person must not passed the same test before.
                visionTestToolStripMenuItem.Enabled = !visionPassed;

                //To Allow Schdule written test, Person must pass the vision test and must not passed the same test before.
                WrittenTestToolStripMenuItem.Enabled = visionPassed && !writtenPassed;

                //To Allow Schdule steet test, Person must pass the vision * written tests, and must not passed the same test before.
                StreetTestToolStripMenuItem.Enabled = visionPassed && writtenPassed && !streetPassed;
            }

              

            }

        private void frmManageLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _ShowLocalDrivingLicenseApplications();
            cbFindyBy.SelectedIndex = 0;
        }

        private void _ScheduleTest(clsTestType.enTestType TestType)
        {

            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            frmManageTestAppointment frm = new frmManageTestAppointment(LocalDrivingLicenseApplicationID, TestType);
            frm.ShowDialog();
            //refresh
            _ShowLocalDrivingLicenseApplications();

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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
            lblRecordsCount.Text = dvLocalLicenseApp.Count.ToString();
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
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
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
            frmLocalDrivingLicenseApplicationInfo frm = new frmLocalDrivingLicenseApplicationInfo((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _ShowLocalDrivingLicenseApplications();

        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);

            frm.ShowDialog();
            _ShowLocalDrivingLicenseApplications();
        }

        private void canceleApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are you sure you want to cancel this Application ", "Confirm ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {

                return;
            }
            clsLocalDrivingLicenseApplications LocalDrivingLicenseApplications = clsLocalDrivingLicenseApplications.GetLocalDrivingLicenseApplicationsByID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplications != null)
            {
                if (LocalDrivingLicenseApplications.CancelLocalDrivingLicenseApplication())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _ShowLocalDrivingLicenseApplications();
                }
                else
                {
                    MessageBox.Show("Could not cancel applicatoin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are you sure you want to delete this Application ", "Confirm ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {

                return;
            }
            clsLocalDrivingLicenseApplications LocalDrivingLicenseApplications = clsLocalDrivingLicenseApplications.GetLocalDrivingLicenseApplicationsByID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplications != null)
            {
                if (LocalDrivingLicenseApplications.DeleteLocalDrivingLicenseApplication())
                {
                    MessageBox.Show("Application Deleted Successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _ShowLocalDrivingLicenseApplications();
                }
                else
                {
                    MessageBox.Show("Could not Delete applicatoin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void scheduleTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            if (clsTests.PassedAllTests(LocalDrivingLicenseApplicationID))
            {
                MessageBox.Show("User Already Passed All Test types", "No Tests Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            _UpdateContextMenuItems();
        }

        private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.VisionTest);
        }

        private void WrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.WrittenTest);
        }

        private void StreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.StreetTest);
        }

        private void issueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            frmIssueDrivingLicenseFirstTime frm = new frmIssueDrivingLicenseFirstTime(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();
            _ShowLocalDrivingLicenseApplications();

        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
           clsLocalDrivingLicenseApplications localdrivingLicenseApplication = clsLocalDrivingLicenseApplications.GetLocalDrivingLicenseApplicationsByID(LocalDrivingLicenseApplicationID);
            int PersonID = localdrivingLicenseApplication.ApplicationInfo.PersonID;
            int classID = localdrivingLicenseApplication.LicenseClassID;

            int LicenseID = clsLicense.GetActiveLicenseIDByPersonID(PersonID, classID);

            if (LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
               
            }
            else
            {
                MessageBox.Show("No License Found!", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
