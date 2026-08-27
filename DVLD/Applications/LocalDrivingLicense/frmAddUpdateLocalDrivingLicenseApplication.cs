using DVLD.Global_Classes;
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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD.Applications.LocalDrivingLicense
{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsLocalDrivingLicenseApplications _LocalDrivingApplication;
        private int _PersonID;
        private int _classID;

        private enum enMode { AddNew = 1, Update = 2 };
        enMode _Mode;
        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdateLocalDrivingLicenseApplication(int ApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = ApplicationID;
            _Mode = enMode.Update;
            ctrlPersonCardWithFilter1.FilterEnabled = false;
        }

        private void _FillLicenseClassInComoboBox()
        {
            DataTable dtCountries = clsLicenseClasses.GetAllLicenseClasses();

            foreach (DataRow row in dtCountries.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
        }

        private void _ReseteDefaultData()
        {
            _FillLicenseClassInComoboBox();
            if (_Mode == enMode.AddNew)
            {
               tbApplicationInfo.Enabled = false;
                btnSave.Enabled = false;
                lblTitle.Text = "New Local Driving License Application";
                this.Text = " Add New Local Driving License Application";
                _LocalDrivingApplication = new clsLocalDrivingLicenseApplications();
                ctrlPersonCardWithFilter1.FilterFocus();
                cbLicenseClass.SelectedIndex = 2; // as defualt value.
                lblApplicationDate.Text = DateTime.Now.ToShortDateString();
                lblCreatedBy.Text = clsGlobal.currentUser.UserName;
                lblApplicationFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewLocalDrivingLicense).ApplicationFees.ToString();
            }
            else
            {
                lblTitle.Text = " Update Local Driving License Application";
                this.Text = " Update Local Driving License Application";
                // tbApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }







        } // use this method when load the form, or in case add new 

        private void _FillLocalDrivingLicenseApplication()
        {
          
            _LocalDrivingApplication.ApplicationInfo.PersonID = _PersonID;
            _LocalDrivingApplication.ApplicationInfo.CreatedByUserID = clsGlobal.currentUser.UserID;

            _LocalDrivingApplication.ApplicationInfo.ApplicationTypeID = (int)clsApplication.enApplicationType.NewLocalDrivingLicense ;
            _LocalDrivingApplication.ApplicationInfo.ApplicationDate = DateTime.Now;
            _LocalDrivingApplication.ApplicationInfo.LastApplicationStatus = DateTime.Now;
            _LocalDrivingApplication.ApplicationInfo.Fees = decimal.Parse(lblApplicationFees.Text);
            clsLicenseClasses Class = clsLicenseClasses.FindClassByClassName(cbLicenseClass.Text.Trim());
            _classID = Class.LicenseClassID; ;
            _LocalDrivingApplication.LicenseClassID = _classID;

        }


        private void _LoadApplicationData()
        {
            ctrlPersonCardWithFilter1.FilterEnabled = false;
            _LocalDrivingApplication = clsLocalDrivingLicenseApplications.GetLocalDrivingLicenseApplicationsByID(_LocalDrivingLicenseApplicationID);
            if (_LocalDrivingApplication == null )
            {
                MessageBox.Show("No Application with ID = " + _LocalDrivingLicenseApplicationID, "Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

          
            ctrlPersonCardWithFilter1.LoadPersonInfo(_LocalDrivingApplication.ApplicationInfo.PersonID);
            lblDLApplicationID.Text = _LocalDrivingApplication.ApplicationID.ToString(); // Local driving license Application ID;
            lblApplicationDate.Text = _LocalDrivingApplication.ApplicationInfo.ApplicationDate.ToShortDateString();
            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(_LocalDrivingApplication.LicenseClassInfo.LicenseClassName);
            lblApplicationFees.Text = _LocalDrivingApplication.ApplicationInfo.Fees.ToString();
              lblCreatedBy.Text = _LocalDrivingApplication.ApplicationInfo.UserInfo.UserName;
           
           



        }



        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ReseteDefaultData();
            if (_Mode == enMode.Update)
            {
                _LoadApplicationData();
            }


        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {

                MessageBox.Show("Please select a person first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
  
                return;
            }
            tbApplicationInfo.Enabled = true;
            btnSave.Enabled = true;
            tabControl1.SelectedTab = tbApplicationInfo;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid. Pass the Mouse over the red icon(s) to see the error.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillLocalDrivingLicenseApplication();

            int ActiveApplicationID = clsLocalDrivingLicenseApplications.GetActiveApplicationStatus(_PersonID, _classID, (int) clsApplication.enApplicationType.NewLocalDrivingLicense);

            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already has an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }
           
            if (clsLicenses.DoesPersonHasLicnese(_PersonID, _classID))
            {
                MessageBox.Show("Person already has a license with the same applied driving class, Choose diffrent driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            if (_LocalDrivingApplication.Save())
            {
                lblDLApplicationID.Text = _LocalDrivingApplication.LocalDrivingLicenseApplicationID.ToString();
                _Mode = enMode.Update;
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            else
                MessageBox.Show("Data Not Saved", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage == tbApplicationInfo && ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please select a person first.","Error", MessageBoxButtons.OK,MessageBoxIcon.Error);

                e.Cancel = true;
            }
        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;
        }
    }
}
