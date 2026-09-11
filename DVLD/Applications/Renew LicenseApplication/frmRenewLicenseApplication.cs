using DVLD.Global_Classes;
using DVLD.Licenses;
using DVLD.Licenses.Locald_Driving_License;
using DVLD.Licenses.Locald_Driving_License.Controls;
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

namespace DVLD.Applications.Renew_LicenseApplication
{
    public partial class frmRenewLicenseApplication : Form
    {
        private int _NewLicenseID = -1;
        private int _OldLicenseID = -1;
       
        
        
        
        public frmRenewLicenseApplication()
        {
            InitializeComponent();
           
        }
        
       

        private void _FillFormData()
        {


            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = lblApplicationDate.Text; //the same date
            lblExpirationDate.Text = "???";
            lblApplicationFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationFees.ToString();
            lblCreatedBy.Text = clsGlobal.currentUser.UserName;

            lblOldLicenseID.Text = _OldLicenseID.ToString();
            int validityLength = ctrlDriverLicenseInfoWithFilter1.License.LicenseClassIfo.ValidityLength;
            lblExpirationDate.Text = DateTime.Now.AddYears(validityLength).ToShortDateString();
            lblLicenseFees.Text = ctrlDriverLicenseInfoWithFilter1.License.LicenseClassIfo.Fees.ToString();
            lblTotalFees.Text = (Convert.ToDecimal(lblApplicationFees.Text) + Convert.ToDecimal(lblLicenseFees.Text)).ToString();
            txtbNotes.Text = ctrlDriverLicenseInfoWithFilter1.License.Notes;


        }
        

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected_1(int obj)
        {
            _OldLicenseID = obj;


            lblShowLicenseHistory.Enabled = (_OldLicenseID != -1);
            if (_OldLicenseID == -1)
            {
                return;
            }

            //check the license is not Expired.
            if (!ctrlDriverLicenseInfoWithFilter1.License.DoesLicenseExpired())
            {
                MessageBox.Show("Selected License is not yet expiared, it will expire on: " + ctrlDriverLicenseInfoWithFilter1.License.ExpirationDate.ToShortDateString()
                    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                lblShowLicenseInfo.Enabled = true;
                return;
            }

            if (!ctrlDriverLicenseInfoWithFilter1.License.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
                    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                return;
            }
            _FillFormData();
            btnRenewLicense.Enabled = true;
        }


        private void frmRenewLicenseApplication_Load(object sender, EventArgs e)
        {

            ctrlDriverLicenseInfoWithFilter1.txtbFocus();
        }

        private void btnRenewLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense =ctrlDriverLicenseInfoWithFilter1.License.RenewLicense(txtbNotes.Text.Trim(),
              clsGlobal.currentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lblRenewApplicationID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lblRenewedLicenseID.Text = _NewLicenseID.ToString();
            MessageBox.Show("Licensed Renewed Successfully with ID=" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRenewLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnable = false;
            lblShowLicenseInfo.Enabled = true;
        }

        private void lblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm =new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.License.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void ctrlDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
