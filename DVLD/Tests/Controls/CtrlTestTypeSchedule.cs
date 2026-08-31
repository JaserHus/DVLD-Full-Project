using DVLD.Global_Classes;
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

namespace DVLD.Tests.Controls
{
    public partial class CtrlTestTypeSchedule : UserControl
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode = enMode.AddNew;
        public enum enCreationMode { FirstTimeSchedule = 0, RetakeTestSchedule = 1 };
        private enCreationMode _CreationMode = enCreationMode.FirstTimeSchedule;

        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;

        private clsLocalDrivingLicenseApplications _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestAppointments _TestAppointment;
        private int _TestAppointmentID = -1;

        //this will sign pic and title for each type of the exam without need to edit every time 

        public clsTestType.enTestType TestTypeID
        {
            get { return _TestTypeID; }
            set
            {
                _TestTypeID = value;
                switch (_TestTypeID)
                {
                    case clsTestType.enTestType.VisionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            TestTypeImage.Image = Resources.eye_test;
                            break;

                        }
                    case clsTestType.enTestType.WrittenTest:
                        {
                            gbTestType.Text = "Written Test";
                            TestTypeImage.Image = Resources.Written512;
                            break;

                        }
                    case clsTestType.enTestType.StreetTest:
                        {
                            gbTestType.Text = "Field Test (Street)";
                            TestTypeImage.Image = Resources.StreetTest512;
                            break;
                        }

                }
            }

        }


        public CtrlTestTypeSchedule()
        {
            InitializeComponent();
        }


        public void LoadInfo(int LocalDrivingLicenseApplicationID, int AppointmentID)
        {
            if (AppointmentID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
           _TestAppointmentID = AppointmentID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplications.GetLocalDrivingLicenseApplicationsByID(_LocalDrivingLicenseApplicationID);

            if(_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show($"No locald Driving license Applicaiton with ID: {_LocalDrivingLicenseApplicationID} ", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;        
            }

            //decide if the createion mode is retake test or not based if the person attended this test before
            if (clsTestAppointments.HasTakenTestType(_LocalDrivingLicenseApplicationID, (int)_TestTypeID))
            {
                _CreationMode = enCreationMode.RetakeTestSchedule;
            }
            else
            {
                _CreationMode = enCreationMode.FirstTimeSchedule;
            }

            //common information between  first time and retake 
            lblApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClassName.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.LicenseClassName;
            lblApplicantName.Text = _LocalDrivingLicenseApplication.ApplicationInfo.PersonInfo.FullName;
            lblTrails.Text = clsTestAppointments.GetTotalTrailsForTestType(_LocalDrivingLicenseApplicationID, (int)_TestTypeID).ToString();



            if(_Mode == enMode.AddNew)
            {
                _TestAppointment = new clsTestAppointments();
                lblAppointmentFees.Text = clsTestType.FindTestTypeByID(_TestTypeID).Fees.ToString();
                dtpTestAppointmentDate.MinDate =DateTime.Today.AddDays(1);
               dtpTestAppointmentDate.Value = DateTime.Today.AddDays(1); // allow only days after today 
                lblRetakeTestAppointmentID.Text = "N/A";
               

            }
            else
            {
                if (!_LoadTestAppointmentData())
                    return;

               
            }


            if (_CreationMode == enCreationMode.RetakeTestSchedule)
            {
                lblRetakeAppointmentFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees.ToString();  // get the fees for retake test 
                gbRetakeTestInfo.Enabled = true;
                lblTestTitle.Text = "Schedule Retake Test";
                lblRetakeTestAppointmentID.Text = "0";


            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblTestTitle.Text = "Schedule Test";
                lblRetakeAppointmentFees.Text = "0";
                lblRetakeTestAppointmentID.Text = "N/A";
            }


            lblTotalFees.Text = (Convert.ToDecimal(lblAppointmentFees.Text) + Convert.ToDecimal(lblRetakeAppointmentFees.Text)).ToString();

            if (!_HandleActiveTestAppointment())
                return;
            if (!_HandleAlreadyPassedThisTestType())   
                return;

            if (!_HandleLockedAppointment())
                return;

            if (!_HandlePassedPriviousTestType())
                return;

        }


        private bool _HandleActiveTestAppointment()
        {
            if (_Mode == enMode.AddNew && clsTestAppointments.IsThereAnAactiveTestAppointment(_LocalDrivingLicenseApplicationID, _TestTypeID))
            {
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "Person has an active appointment for this test";
                btnSave.Enabled = false;
                dtpTestAppointmentDate.Enabled = false;
                return false;
            }
            return true;
        }

        private bool _HandleAlreadyPassedThisTestType()
        {
            if (_Mode == enMode.AddNew && clsTestAppointments.IsTestTypeAlreadyPassed(_LocalDrivingLicenseApplicationID, (int)_TestTypeID))
            {
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "This test type has already been passed.";
                btnSave.Enabled = false;
                dtpTestAppointmentDate.Enabled = false;
                return false;
            }
            return true;
        }
        private bool _LoadTestAppointmentData()
        {
            _TestAppointment = clsTestAppointments.GetTestAppointmentByID(_TestAppointmentID);

            if( _TestAppointment == null )
            {
                MessageBox.Show("Error: No Appointment with ID = " + _TestAppointmentID.ToString(),
               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false;
            }

            lblAppointmentFees.Text = _TestAppointment.PaidFees.ToString();

            dtpTestAppointmentDate.Value = _TestAppointment.AppointmentDate;


            if (_TestAppointment.RetakeTestApplicationID == -1)
            {
                lblRetakeAppointmentFees.Text = "0";
                lblRetakeTestAppointmentID.Text = "N/A";
            }
            
            else
            {
                lblRetakeAppointmentFees.Text = _TestAppointment.RetakeTestApplicationInfo.Fees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTestTitle.Text = "Schedule Retake Test";
                lblRetakeTestAppointmentID.Text = _TestAppointment.RetakeTestApplicationID.ToString();

            }
            return true;

        }


        private bool _HandleLockedAppointment()
        {
            
            //we cannot update locked appointment
            if (_TestAppointment.IsLocked)
            {
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "Person already sat for the test. Appointment is locked.";
                dtpTestAppointmentDate.Enabled = false;
                btnSave.Enabled = false;
                return false;

            }
            else
                lblUserMessage.Visible = false;

            return true;
        }

        private bool _HandlePassedPriviousTestType()
        {
            //person cannno apply for written test unless s/he passes the vision test.
            //person cannot apply for street test unless s/he passes the written test.
            switch (TestTypeID)
            {
                case clsTestType.enTestType.VisionTest:
                  
                    return true;

                case clsTestType.enTestType.WrittenTest:
                    if(!clsTestAppointments.IsTestTypeAlreadyPassed(_LocalDrivingLicenseApplicationID,(int)clsTestType.enTestType.VisionTest ))
                    {
                        lblUserMessage.Text = "Cannot Sechule, Vision Test should be passed first";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dtpTestAppointmentDate.Enabled = false;
                        return false;
                    }
                    return true;


                case clsTestType.enTestType.StreetTest:
                    if (!clsTestAppointments.IsTestTypeAlreadyPassed(_LocalDrivingLicenseApplicationID, (int)clsTestType.enTestType.WrittenTest))
                    {
                        lblUserMessage.Text = "Cannot Sechule, Written Test should be passed first";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dtpTestAppointmentDate.Enabled = false;
                        return false;
                    }
                    return true;


            }
            return true;

        }

        private bool _HandleRetakeApplication()
        {
            // if mode is new and creation is reatke then we will create new applicaation of retake test type
            if (_Mode == enMode.AddNew && _CreationMode == enCreationMode.RetakeTestSchedule)
            {

                clsApplication Application = new clsApplication();

                Application.PersonID = _LocalDrivingLicenseApplication.ApplicationInfo.PersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
                Application.LastApplicationStatus = DateTime.Now;
                Application.Fees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees;
                Application.CreatedByUserID = clsGlobal.currentUser.UserID;

                if (!Application.Save())
                {
                    MessageBox.Show("Faild to Create retake Test application", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                _TestAppointment.RetakeTestApplicationID = Application.ApplicationID;

                lblRetakeTestAppointmentID.Text = Application.ApplicationID.ToString();
            }
            return true;

        }
        
      

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication())
                return;

            _TestAppointment.TestTypeID = _TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            _TestAppointment.AppointmentDate = dtpTestAppointmentDate.Value;
            _TestAppointment.PaidFees = Convert.ToDecimal(lblTotalFees.Text);
            _TestAppointment.CreatedByUserID = clsGlobal.currentUser.UserID;

            if (_TestAppointment.Save())
            {
                _Mode = enMode.Update;
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void CtrlTestTypeSchedule_Load(object sender, EventArgs e)
        {

        }

        private void lblTestTitle_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
