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

namespace DVLD.Tests.TestTypes
{
    public partial class frmUpdateTestType : Form
    {
        private int _TestTypeID = -1;
        private clsTestType _TestType;
        public frmUpdateTestType(int TestTypeID)
        {
            InitializeComponent();
            _TestTypeID = TestTypeID;
        }

        private void _LoadTestTypeData()
        {
            _TestType = clsTestType.FindTestTypeByID((clsTestType.enTestType)_TestTypeID);

            if (_TestType == null)
            {
                MessageBox.Show("No Test Type With ID " + _TestTypeID, " Test Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            lblTestTypeID.Text = _TestTypeID.ToString();
            txtbTestTitle.Text = _TestType.Title;
            txtbTestDescription.Text = _TestType.Description;
            txtbTestFees.Text = _TestType.Fees.ToString();

        }
        private void _FillTestType()
        {
            _TestType.Title = txtbTestTitle.Text.Trim();
            _TestType.Description = txtbTestDescription.Text.Trim();
            _TestType.Fees = Convert.ToDecimal(txtbTestFees.Text.Trim());

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Some failed ara not valid, check on the red icon.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillTestType();

            if (_TestType.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Data Not Saved.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void txtbTestFees_KeyPress(object sender, KeyPressEventArgs e)
        {

            // Allow digits
            if (char.IsDigit(e.KeyChar))
                return;

            // Allow Backspace
            if (e.KeyChar == (char)Keys.Back)
                return;

            // Allow only one decimal point
            if (e.KeyChar == '.' && !txtbTestFees.Text.Contains("."))
                return;

            // Block everything else
            e.Handled = true;
        }

        private void txtbTestFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbTestFees.Text)) // case null value
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbTestFees, "Test fees are required.");
                return;
            }
            else
                errorProvider1.SetError(txtbTestFees, "");
        }

        private void txtbTestDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbTestDescription.Text)) // case null value
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbTestDescription, "Test description is required.");
                return;
            }
            else
                errorProvider1.SetError(txtbTestDescription, "");
        }

        private void txtbTestTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbTestTitle.Text)) // case null value
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbTestTitle, "Test Title is required.");
                return;
            }
            else
                errorProvider1.SetError(txtbTestTitle, "");
        }

        private void frmUpdateTestType_Load(object sender, EventArgs e)
        {
            _LoadTestTypeData();
        }
    }
}
