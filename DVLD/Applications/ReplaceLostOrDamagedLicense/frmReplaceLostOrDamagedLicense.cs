using DVLD.Applications.Renew_LicenseApplication;
using DVLD.Global_Classes;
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
using static DVLD_Business.clsLicense;

namespace DVLD.Applications.ReplaceLostOrDamagedLicense
{
    public partial class frmReplaceLostOrDamagedLicense : Form
    {
        private int _OldLicenseID = -1;
        private int _NewLicenseID = -1;
      
        private int _ApplicationType;
        private clsLicense.enIssueReason _IssueReason;
        public frmReplaceLostOrDamagedLicense()
        {
            InitializeComponent();
            btnClose.CausesValidation = false;
        }



        private void frmReplaceLostOrDamagedLicense_Load(object sender, EventArgs e)
        {

            rbDamagedLicense.Checked = false;
            rbLostLicense.Checked = false;

            

            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedBy.Text = clsGlobal.currentUser.UserName;



        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _OldLicenseID = obj;
            if (_OldLicenseID == -1)
            {
                return;
            }
            lblShowLicenseHistory.Enabled = (_OldLicenseID != -1);
            lblDriverLicenseInfo.Enabled = (_OldLicenseID != -1);


            if (!ctrlDriverLicenseInfoWithFilter1.License.IsActive)
            {
                MessageBox.Show("Selected License is  Not Active, choose an active license.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplacement.Enabled = false;
                gbReplaceFor.Enabled = false;
                return;
            }

<<<<<<< HEAD
            if (ctrlDriverLicenseInfoWithFilter1.License.DoesLicenseExpired())
            {
                DialogResult result = MessageBox.Show("Selected license has expired. Do you want to renew it?", "License Expired", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Open the Renew License form
                    frmRenewLicenseApplication renewLicenseForm = new frmRenewLicenseApplication();

                    renewLicenseForm.ShowDialog();
                    this.ShowDialog();
                }
                else
                {
                    // User clicked No
                    return;
                }
            }
=======
            
>>>>>>> 5cfb768 (Implment Detain and Release License)
            btnIssueReplacement.Enabled = true;
            lblOldLicenseID.Text = _OldLicenseID.ToString();

        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
          
            if (rbDamagedLicense.Checked)
            {
                this.Text = "Replace For Damaged License";
                lblTitle.Text = this.Text;

                _ApplicationType = (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;

                _IssueReason = clsLicense.enIssueReason.DamagedReplacement;

                lblApplicationFees.Text = clsApplicationTypes.Find(_ApplicationType).ApplicationFees.ToString();
            }
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLostLicense.Checked)
            {
                this.Text = "Replace For Lost License";
                lblTitle.Text = this.Text;

                _ApplicationType = (int)clsApplication.enApplicationType.ReplaceLostedDrivingLicense;
                _IssueReason = clsLicense.enIssueReason.DamagedReplacement;

                lblApplicationFees.Text = clsApplicationTypes.Find(_ApplicationType).ApplicationFees.ToString();
            }
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (!rbDamagedLicense.Checked && !rbLostLicense.Checked)
            {
                MessageBox.Show("Please Select Service Type","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;

            }
            if (MessageBox.Show("Are you sure you want to replace the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }


            clsLicense NewLicense = ctrlDriverLicenseInfoWithFilter1.License.ReplaceDamagedOrLostLicense (_ApplicationType, _IssueReason, clsGlobal.currentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Faild to replace the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }


            lblReplaceLicenseApplicationID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lblReplacedLicenseID.Text = _NewLicenseID.ToString();
            MessageBox.Show("Licensed Renewed Successfully with ID=" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssueReplacement.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnable = false;
           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblDriverLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }
    }
    
}
