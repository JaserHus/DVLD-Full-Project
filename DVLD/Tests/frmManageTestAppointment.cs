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

namespace DVLD.Tests
{
    public partial class frmManageTestAppointment : Form
    {
        private int _LocalDrivingLicenseApplicationID = -1;
        byte testType = 0;
       
        DataTable dtTestAppointmentList;

        public frmManageTestAppointment(int LocalDrivingLicenseApplicationID, byte testType)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.testType = testType;

        }

      
        
      private void _ShowTestsAppointmentList()
        {
            dtTestAppointmentList = clsTestAppointments.GetTestAppointments(_LocalDrivingLicenseApplicationID, this.testType);
            dgvTestList.DataSource = dtTestAppointmentList;


            int TestCount = dtTestAppointmentList.Rows.Count;


                dgvTestList.Columns["TestAppointmentID"].HeaderText = "Appointment ID";

                dgvTestList.Columns["AppointmentDate"].HeaderText = "Appointment Date";

                dgvTestList.Columns["PaidFees"].HeaderText = "Paid Fees";

                dgvTestList.Columns["IsLocked"].HeaderText = "Is Locked";
            lblRecordsCount.Text = TestCount.ToString();


        

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageTestAppointment_Load(object sender, EventArgs e)
        {
            _ShowTestsAppointmentList();
            ctrlDrivingLicenseApplicationInfo1.LoadDrivingLicenseApplicationInfo(_LocalDrivingLicenseApplicationID);
        }
    }
}
