using DVLD.Properties;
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
using static DVLD_Business.clsTestType;

namespace DVLD.Tests
{
    public partial class frmManageTestAppointment : Form
    {
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestType.enTestType _TestType = clsTestType.enTestType.VisionTest;

        DataTable dtTestAppointmentList;

        public frmManageTestAppointment(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestType)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestType = TestType;


        }


        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestType)
            {

                case clsTestType.enTestType.VisionTest:
                    {
                        lblAppointmentTitle.Text = "Vision Test Appointments";
                        this.Text = lblAppointmentTitle.Text;
                        TestTypeImage.Image = Resources.eyeTest;
                        break;
                    }

                case clsTestType.enTestType.WrittenTest:
                    {
                        lblAppointmentTitle.Text = "Written Test Appointments";
                        this.Text = lblAppointmentTitle.Text;
                        TestTypeImage.Image = Resources.Written512;
                        break;
                    }
                case clsTestType.enTestType.StreetTest:
                    {
                        lblAppointmentTitle.Text = "Street Test Appointments";
                        this.Text = lblAppointmentTitle.Text;
                        TestTypeImage.Image = Resources.StreetTest512;
                        break;
                    }
            }
        }


        private void _ShowTestsAppointmentList()
        {
            dtTestAppointmentList = clsTestAppointments.GetApplicationTestAppointmentsPerTestType (_LocalDrivingLicenseApplicationID, _TestType);
            dgvTestList.DataSource = dtTestAppointmentList;


            int TestCount = dtTestAppointmentList.Rows.Count;

            if (TestCount > 0)
            {
                dgvTestList.Columns["TestAppointmentID"].HeaderText = "Appointment ID";

                dgvTestList.Columns["AppointmentDate"].HeaderText = "Appointment Date";

                dgvTestList.Columns["PaidFees"].HeaderText = "Paid Fees";

                dgvTestList.Columns["IsLocked"].HeaderText = "Is Locked";
                lblRecordsCount.Text = TestCount.ToString();
            }


        

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageTestAppointment_Load(object sender, EventArgs e)

        {
            _LoadTestTypeImageAndTitle();
            _ShowTestsAppointmentList();
            ctrlDrivingLicenseApplicationInfo1.LoadDrivingLicenseApplicationInfo(_LocalDrivingLicenseApplicationID);
        }

        private void btnAddNewRetakeAppointment_Click(object sender, EventArgs e)
        {
         
            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType);
            frm.ShowDialog();
            _ShowTestsAppointmentList();
        
    }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvTestList.CurrentRow.Cells[0].Value;


            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType, TestAppointmentID);
            frm.ShowDialog();
            _ShowTestsAppointmentList();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
         frmTakeTestScheduled frm = new frmTakeTestScheduled((int)dgvTestList.CurrentRow.Cells[0].Value, _TestType);
           frm.ShowDialog();
            _ShowTestsAppointmentList();
            ctrlDrivingLicenseApplicationInfo1.LoadDrivingLicenseApplicationInfo(_LocalDrivingLicenseApplicationID);
        }
    }
}
