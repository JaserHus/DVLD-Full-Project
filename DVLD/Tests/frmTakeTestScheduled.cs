using DVLD.Global_Classes;
using DVLD.Tests.Controls;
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
    public partial class frmTakeTestScheduled : Form
    {
        private int _TestAppointmentID = -1;
        private clsTestAppointments _TestAppointment;
        private clsTests _Test;
        private clsTestType.enTestType _TestType;
        public frmTakeTestScheduled(int TestAppointmentID, clsTestType.enTestType testType)
        {
            InitializeComponent();
            _TestAppointmentID = TestAppointmentID;
            _TestType = testType;
        }


        private bool  _LoadAppointmentInfo()
        {
            _TestAppointment = clsTestAppointments.GetTestAppointmentByID(_TestAppointmentID);

            if (_TestAppointment == null)
            {
                MessageBox.Show( "No Test Appointment was found.","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;

                return false;
            }
            return true;

            
        }


        private bool _LoadTestInfo()
        {
            int TestID = clsTests.GetTestID(_TestAppointmentID);

            if (TestID == -1)
            {
                // No test has been taken yet
                _Test = new clsTests();

                return true;
            }

            // Test already exists
            _Test = clsTests.GetTestByID(TestID);


            if (_Test == null)
            {
                MessageBox.Show("Error: Test information could not be loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }

            if(_Test.TestResult)
                rbPass.Checked = true;
            else
                rbFail.Checked = true;
            txtbNote.Text = _Test.Notes;

            
            return true;
        }


        private bool _CheckAppointmentStatus()
        {
            if (_TestAppointment.IsLocked)
            {
                MessageBox.Show("This appointment is already locked. The test has already been taken.","Appointment Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ctrlScheduledTest1.LoaTestAppointmentInfo(_TestAppointment.LocalDrivingLicenseApplicationID, _TestAppointmentID);


                btnSave.Enabled = false;

                rbPass.Enabled = false;
                rbFail.Enabled = false;
                txtbNote.Enabled = false;

                return false;
            }

            return true;
        }

        private void frmTakeTestScheduled_Load(object sender, EventArgs e)
        {

            if (!_LoadAppointmentInfo())
            {
                btnSave.Enabled = false;
                return;
            }

            if (!_LoadTestInfo())
            {
                btnSave.Enabled = false;
                return;
            }

            if (!_CheckAppointmentStatus())
                return;

             ctrlScheduledTest1.TestTypeID = _TestType;
            ctrlScheduledTest1.LoaTestAppointmentInfo(_TestAppointment.LocalDrivingLicenseApplicationID, _TestAppointmentID);

            


        }

        private bool _ValidateTestResult()
        {
            // user must choose the result 
            if (!rbPass.Checked && !rbFail.Checked)
            {
                MessageBox.Show( "Please select Pass or Fail.","Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValidateTestResult())
                return;
            if (MessageBox.Show("Are you sure you want to save? After that you cannot change the Pass/Fail results after you save?.",
                     "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No
            )
            {
                return;
            }
            _Test.TestAppointmentID = _TestAppointmentID;

            _Test.TestResult = rbPass.Checked;

            _Test.Notes = txtbNote.Text;

            _Test.CreatedByUserID = clsGlobal.currentUser.UserID;

            if (_Test.Save())
            {
                MessageBox.Show("Test saved successfully.", "Saved",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Test was not saved.","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


