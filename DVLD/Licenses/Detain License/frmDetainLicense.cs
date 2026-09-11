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

namespace DVLD.Licenses.Detain_License
{
    public partial class frmDetainLicense : Form
    {
        private int _DetainedLicenseID = -1;
        private int _SelectedLicenseID = -1;
        public frmDetainLicense()
        {
            InitializeComponent();
        }



        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lblShowLicenseHistory.Enabled = false;
            lblShowLicenseInfo.Enabled = false;
            btnDetainLicense.Enabled = false;
            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedBy.Text = clsGlobal.currentUser.UserName;

        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;

            if (_SelectedLicenseID == -1)
            {
                return;
            }

            lblLicenseID.Text = _SelectedLicenseID.ToString();
            lblShowLicenseHistory.Enabled = true;

            if (ctrlDriverLicenseInfoWithFilter1.License.IsDetained) 
            {
                MessageBox.Show("the License already has been detained", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtbFineFees.Focus();
            btnDetainLicense .Enabled = true;
        }

        private void txtbFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }
            if (e.KeyChar == '.' && txtbFineFees.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtbFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbFineFees.Text))
            {
                errorProvider1.SetError(txtbFineFees, "Please enter the fine fees.");
                e.Cancel = true;
            }
            else if (!decimal.TryParse(txtbFineFees.Text, out decimal fineFees))
            {
                errorProvider1.SetError(txtbFineFees, "Please enter a valid number.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtbFineFees, "");
                e.Cancel = false;
            }
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            if(!ValidateChildren())
            {
                MessageBox.Show("Some Feileds are required", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool confirm = MessageBox.Show($"Are you sure you want to detain license with ID {_SelectedLicenseID}", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
            if (!confirm)
                return;


            _DetainedLicenseID = (ctrlDriverLicenseInfoWithFilter1.License.DetainLicense(Convert.ToDecimal(txtbFineFees.Text), clsGlobal.currentUser.UserID));

            if(_DetainedLicenseID == -1)
            {
                MessageBox.Show(" Failed to Detaine License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text = _DetainedLicenseID.ToString();
            MessageBox.Show("License has been detained successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnDetainLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnable = false;
            txtbFineFees.Enabled = false;
            lblShowLicenseInfo.Enabled = true;


           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(ctrlDriverLicenseInfoWithFilter1.License.LicenseID);
            frm.ShowDialog();
        }

        private void lblShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.License.DriverInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
