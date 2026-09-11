using DVLD.Global_Classes;
using DVLD.Licenses;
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

namespace DVLD.Applications.ReleaseDetainedLicense
{
    public partial class frmReleaseDetainedLicense : Form
    {
        private int _SelectedLicenseID = -1;
       private clsDetainedLicense _DetinedLicense;
        private int _ReleaseApplicationID = -1;

        public frmReleaseDetainedLicense()
        {
            InitializeComponent();
        }

        public frmReleaseDetainedLicense(int LicenseID)
        {
            InitializeComponent();
            _SelectedLicenseID = LicenseID;
            ctrlDriverLicenseInfoWithFilter1.LoadLicenseInfo(_SelectedLicenseID);
            ctrlDriverLicenseInfoWithFilter1.FilterEnable = false;
        }


        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {
            
           
        }

        private void LoadInfo()
        {
           _DetinedLicense = clsDetainedLicense.GetDetainedLicense(_SelectedLicenseID);
            if (_DetinedLicense == null )
            {
                MessageBox.Show ("No Record was found for this retained license","ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text = _DetinedLicense.DetainID.ToString();
            lblDetainDate.Text = _DetinedLicense.DetainDate.ToShortDateString();
            lblFineFees.Text = _DetinedLicense.FineFees.ToString();
           decimal ApplicationFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees;
            lblApplicationFees.Text = ApplicationFees.ToString();
            lblTotalFees.Text = (ApplicationFees + _DetinedLicense.FineFees).ToString();
            lblLicenseID.Text = _DetinedLicense.LicenseID.ToString();
            lblCreatedBy.Text = _DetinedLicense.CreatedByUserID.ToString();

        }
        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
           _SelectedLicenseID = obj;
            if (_SelectedLicenseID == -1)
            {
                return;
            }
            lblShowLicenseHistory.Enabled = true;
            if(!ctrlDriverLicenseInfoWithFilter1.License.IsDetained)
            {
                MessageBox.Show ("License Already Released, Choose another one", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            LoadInfo();
            btnReleaseLicense.Enabled = true;
        }

        private void btnReleaseLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to release this license?", "Confirm", MessageBoxButtons.YesNo,MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            _ReleaseApplicationID = (ctrlDriverLicenseInfoWithFilter1.License.ReleaseDetainedLicense(clsGlobal.currentUser.UserID));

            if (_ReleaseApplicationID == -1)
            {
                MessageBox.Show(" Failed to release License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           lblReleaseApplicationID.Text = _ReleaseApplicationID.ToString();
            MessageBox.Show("License has been released successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnReleaseLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnable = false;
            lblShowLicenseInfo.Enabled = true;
        }

        private void lblShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.License.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void lblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(ctrlDriverLicenseInfoWithFilter1.License.LicenseID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
