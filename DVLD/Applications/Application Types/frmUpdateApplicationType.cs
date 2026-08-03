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

namespace DVLD.Applications.Application_Types
{
    public partial class frmUpdateApplicationType : Form
    {
        private int _ApplicationTypeID = -1;
        private clsApplicationTypes _ApplicationType;
       

        public frmUpdateApplicationType(int ApplicationTypeID)
        {
            InitializeComponent();
            _ApplicationTypeID = ApplicationTypeID;
        }

        private void _LoadApplicationTypeData()
        {
            _ApplicationType = clsApplicationTypes.Find(_ApplicationTypeID);

            if( _ApplicationType == null )
            {
                MessageBox.Show("No Application Type With ID " + _ApplicationTypeID, " Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lblApplicationTypeID.Text = _ApplicationTypeID.ToString();
            txtbApplicationTypeTitle.Text = _ApplicationType.ApplicationTypeTitle;
            txtbApplicationTypeFees.Text = _ApplicationType.ApplicationFees.ToString();

        }

        
        private void _FillApplicationType()
        {
            _ApplicationType.ApplicationTypeTitle = txtbApplicationTypeTitle.Text.Trim();
            _ApplicationType.ApplicationFees = Convert.ToDecimal (txtbApplicationTypeFees.Text.Trim());

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmUpdateApplicationType_Load(object sender, EventArgs e)
        {
            _LoadApplicationTypeData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if(!ValidateChildren())
            {
                 MessageBox.Show("Some failed ara not valid, check on the red icon.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            _FillApplicationType();

            if (_ApplicationType.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Data Not Saved.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtbApplicationTypeFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits
            if (char.IsDigit(e.KeyChar))
                return;

            // Allow Backspace
            if (e.KeyChar == (char)Keys.Back)
                return;

            // Allow only one decimal point
            if (e.KeyChar == '.' && !txtbApplicationTypeFees.Text.Contains("."))
                return;

            // Block everything else
            e.Handled = true;
        }

        private void txtbApplicationTypeFees_Validating(object sender, CancelEventArgs e)
        {
            decimal fees;

            if (string.IsNullOrWhiteSpace(txtbApplicationTypeFees.Text)) // case null value
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbApplicationTypeFees, "Application fees are required.");
                return;
            }
            else
                errorProvider1.SetError(txtbApplicationTypeFees, "");
        }

        private void txtbApplicationTypeTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbApplicationTypeTitle.Text)) // case null value
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbApplicationTypeTitle, "Application Title is required.");
                return;
            }
            else
                errorProvider1.SetError(txtbApplicationTypeTitle, "");


        }
    }
}
