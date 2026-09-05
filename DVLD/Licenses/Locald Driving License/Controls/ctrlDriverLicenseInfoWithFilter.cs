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

namespace DVLD.Licenses.Locald_Driving_License.Controls
{
    public partial class ctrlDriverLicenseInfoWithFilter : UserControl
    {
        //define a custom event 
        public event Action<int> OnLicenseSelected;
        //create protected method to raise the event
        protected virtual void LicenseSelected(int LicenseID)
        {
            Action<int> handler = OnLicenseSelected;
            if (handler != null)
            {
                handler(LicenseID);
            }
        }
        private int _LicenseID = -1;
        private clsLicense _License;
        private bool _FilterEnable = true;

        public ctrlDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
        }
        public bool FilterEnable
        {
            get { return _FilterEnable; }
            set
            {
                _FilterEnable = value;
                gbFilter.Enabled = _FilterEnable;
            }
        }

        public int LicenseID
        {
            get { return ctrlDrivingLicenseInfo1.LicenseID; }
        }
        public clsLicense License
        {
            get { return ctrlDrivingLicenseInfo1.SelectedLicenseInfo; }
        }
        public void LoadLicenseInfo(int LicenseID)
        {
            txtbFind.Text = LicenseID.ToString();
            ctrlDrivingLicenseInfo1.LoadInfo(LicenseID);
            _LicenseID = ctrlDrivingLicenseInfo1.LicenseID;
            //raise the event
            if (OnLicenseSelected  != null && FilterEnable)
            {
                OnLicenseSelected(_LicenseID);
            }

        }
        public void txtbFocus()
        {
            txtbFind.Focus();
        }
      

        private void ctrlDriverLicenseInfoWithFilter_Load(object sender, EventArgs e)
        {

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if( !this.ValidateChildren())
            {
                MessageBox.Show("Some feiled are not valid ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtbFind.Focus();
                return;

            }
            _LicenseID = int.Parse(txtbFind.Text);
            LoadLicenseInfo(_LicenseID);
            
             
            
        }

        private void txtbFind_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            if(e.KeyChar == (char)13)
            {
               btnFind.PerformClick();
            }
        }

        private void txtbFind_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtbFind.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbFind, "this field is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtbFind, "");
            }


        }

        private void txtbFind_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
