using DVLD.People;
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

namespace DVLD.Applications.Controls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        private int _ApplicationID = -1;
        private clsApplication _Application;

        public int ApplicationID
        {
            get { return _ApplicationID; }
        }

        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }

        private void ctrlApplicationBasicInfo_Load(object sender, EventArgs e)
        {

        }
        private void _FillApplicationInfo()
        {
            _ApplicationID = _Application.ApplicationID;
            lblApplicationID.Text = _ApplicationID.ToString();
            lblApplicationStatus.Text = _Application.ApplicationStatusTotext;
            lblApplicationFees.Text = _Application.Fees.ToString();
            lblApplicationType.Text = _Application.ApplicationTypeInfo.ApplicationTypeTitle;
            lblApplicantName.Text = _Application.PersonInfo.FullName;
            lblApplicationDate.Text = _Application.ApplicationDate.ToShortDateString();
            lblStatusDate.Text =_Application.LastApplicationStatus.ToShortDateString();
            lblCreatedBy.Text = _Application.UserInfo.UserName;

        }
        public void ResetApplicationInfo()
        {
            _ApplicationID = -1;

            lblApplicationID.Text = "[????]";
            lblApplicationStatus.Text = "[????]";
            lblApplicationType.Text = "[????]";
            lblApplicationFees.Text = "[????]";
            lblApplicantName.Text = "[????]";
            lbl20.Text = "[????]";
            lbl21.Text = "[????]";
            lbl22.Text = "[????]";

        }

        public void LoadApplicationInfo(int ApplicationID)
        {
            _Application = clsApplication.GetApplicationByID(ApplicationID);
            if( _Application == null )
            {
                MessageBox.Show("No Application With ApplicationID: " + ApplicationID, " Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetApplicationInfo();
                lblApplicantInfo.Enabled = false; // do not allow to show applicant info for none exist application
                return;
            }

            _FillApplicationInfo();
        }

        private void lblApplicantInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo(_Application.PersonID);
            frm.ShowDialog();

            //Refresh
            LoadApplicationInfo(_ApplicationID);
        }

        private void lblCreatedBy_Click(object sender, EventArgs e)
        {

        }
    }
}
