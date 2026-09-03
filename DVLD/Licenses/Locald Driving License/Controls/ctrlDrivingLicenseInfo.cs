using DVLD.Properties;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Licenses.Locald_Driving_License.Controls
{
   
  
    public partial class ctrlDrivingLicenseInfo : UserControl
    {
        private int _LicenseID = -1;
        private clsLicense _License;

        public ctrlDrivingLicenseInfo()
        {
            InitializeComponent();
        
        }
        
        public int LicenseID
        {
            get { return _LicenseID; }
        }

        public clsLicense SelectedLicenseInfo
        {
            get { return _License; }
        }


        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gender == 1)
                DriverImage.Image = Resources.Male_512;
            else
                DriverImage.Image = Resources.Female_512;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    DriverImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }


        public void LoadInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.Find(_LicenseID);
            
            if( _License == null )
            {
                MessageBox.Show($"Could not Find license With ID: {_LicenseID}", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblLicenseID.Text = _LicenseID.ToString();
            lblClassName.Text = _License.LicenseClassIfo.LicenseClassName;
            lblDriverName.Text = _License.DriverInfo.PersonInfo.FullName;
            lblGender.Text = _License.DriverInfo.PersonInfo.Gender == 0 ? "Female": "Male";
            lblDriverID.Text = _License.DriverID.ToString();
            lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToShortDateString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;   
            lblIssueDate.Text = _License.IssueDate.ToShortDateString();
            lblExpirationDate.Text = _License.ExpirationDate.ToShortDateString();
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
            lblISDetained.Text = _License.IsDetained? "Yes" :"No";
            lblNotes.Text = _License.Notes =="" ? "No Notes" : _License.Notes;
            lblIssueReason.Text = _License.IssueReasonText;

            _LoadPersonImage();



        }
        private void ctrlDrivingLicenseInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
