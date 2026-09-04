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

namespace DVLD.Tests.Controls
{
    public partial class CtrlDrivingLicenseApplicationInfo : UserControl
    {

      
      

        private int _DrivingLicenseApplicationID = -1;
        private clsLocalDrivingLicenseApplications _LocalDrivingLicenseApplication;
        private int _LicenseID;
      

        private bool _EnableShowLicense = false;
        public bool EnableShowLicense
        {
            get { return _EnableShowLicense; }
            set
            {
                _EnableShowLicense = value;
                lblShowLicenseInfo.Enabled = _EnableShowLicense;
            }
        }
        public int DrivingLicenseApplicationID
        {
            get
            {
                return _DrivingLicenseApplicationID;
            }
        }
      

        public CtrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        public void ReseteDrivingLicenseApplicationInfo()
        {
            lblDrivingLicenseApplicationID.Text = "[???]";
            lblLicenseClassType.Text = "[???]";
            lblTestPassed.Text = "[0]";
            lblShowLicenseInfo.Enabled = false;
        }

        private void _FillDrivingLicenseApplication()
        {
            _LicenseID = _LocalDrivingLicenseApplication.GetActiveLicenses();
            lblShowLicenseInfo.Enabled = (_LicenseID != -1);
           lblTestPassed.Text =_LocalDrivingLicenseApplication.GetPassedTestCount().ToString() +"/3"; // should pass 3 out of 3 to get license 
            _DrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            lblDrivingLicenseApplicationID.Text = _DrivingLicenseApplicationID.ToString();
            lblLicenseClassType.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.LicenseClassName;
            ctrlApplicationBasicInfo1.LoadApplicationInfo(_LocalDrivingLicenseApplication.ApplicationID);
        }
        public void LoadDrivingLicenseApplicationInfo(int LocalDrivingApplicationID)
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplications.GetLocalDrivingLicenseApplicationsByID(LocalDrivingApplicationID);

            if( _LocalDrivingLicenseApplication == null )
            {
                MessageBox.Show("No Local Driving Application With ID " + LocalDrivingApplicationID, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error );
                lblShowLicenseInfo.Enabled = false;
                return;

            }
            _FillDrivingLicenseApplication();
        }
        private void CtrlLocalDrivingLicenseInfo_Load(object sender, EventArgs e)
        {


        }

        private void ctrlApplicationBasicInfo1_Load(object sender, EventArgs e)
        {

        }

        private void lblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_LocalDrivingLicenseApplication.GetActiveLicenses());
            frm.ShowDialog();
        }
    }
}
