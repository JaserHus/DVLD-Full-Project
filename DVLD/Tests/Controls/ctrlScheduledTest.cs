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

namespace DVLD.Tests.Controls
{
    public partial class ctrlScheduledTest : UserControl
    {
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        private clsLocalDrivingLicenseApplications _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestAppointments _TestAppointment;
        private int _TestAppointmentID = -1;
        private int _TestID = -1;
        private clsTests _Test;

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
                            gbScduleTest.Text = "Vision Test";
                            TestTypeImage.Image = Resources.eye_test;
                            break;

                        }
                    case clsTestType.enTestType.WrittenTest:
                        {
                            gbScduleTest.Text = "Written Test";
                            TestTypeImage.Image = Resources.Written512;
                            break;

                        }
                    case clsTestType.enTestType.StreetTest:
                        {
                            gbScduleTest.Text = "Field Test (Street)";
                            TestTypeImage.Image = Resources.StreetTest512;
                            break;
                        }

                }
            }

        }
        public void LoaTestAppointmentInfo(int LocalDrivingLicenseApplicationID, int TestAppointmentID)
        {
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestAppointmentID = TestAppointmentID;
            _LoadInfo();
        }

        private void _LoadInfo()
        {
            
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplications.GetLocalDrivingLicenseApplicationsByID(_LocalDrivingLicenseApplicationID);
            
            if (_LocalDrivingLicenseApplication == null )
            {
                MessageBox.Show($"No Local Driving License Application was found ", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
      
            
           _TestAppointment = clsTestAppointments.GetTestAppointmentByID(_TestAppointmentID);
            if(_TestAppointment == null)
            {
                MessageBox.Show($"No test appointment With ID:{_TestAppointmentID} ", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // get Test ID
            _TestID = clsTests.GetTestID(_TestAppointmentID);

            _LoadTestAppointmentData();




        }
        private void _LoadTestAppointmentData()
        {
            lblApplicationID.Text = _LocalDrivingLicenseApplication.ApplicationID.ToString();
            lblDrivingClassName.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.LicenseClassName;
            lblApplicantName.Text = _LocalDrivingLicenseApplication.ApplicationInfo.PersonInfo.FullName;
            lblTrails.Text = clsTestAppointments.GetTotalTrailsForTestType(_LocalDrivingLicenseApplicationID, (int)_TestTypeID).ToString();
            lblAppointmentDate.Text = _TestAppointment.AppointmentDate.ToShortDateString();
            lblAppointmentFees.Text = _TestAppointment.PaidFees.ToString() + " $";
            //Assign thest id when it taken.
            if (_TestID == -1)
                lblTestID.Text = "Not Taken Yet";
            else
                lblTestID.Text = _TestID.ToString();
        }
        public ctrlScheduledTest()
        {
            InitializeComponent();
        }

     
    }
}
