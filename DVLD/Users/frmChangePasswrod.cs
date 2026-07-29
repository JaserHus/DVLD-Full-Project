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

namespace DVLD.Users
{
    public partial class frmChangePasswrod : Form
    {
        private int _UserID = -1;
        private clsUsers _User;

        public frmChangePasswrod()
        {
            InitializeComponent();
        }

        public frmChangePasswrod(int UserID)
        {
            InitializeComponent();
            this._UserID = UserID;
        }


        private bool _ValidatePasswordChange()
        {

       
            bool isValid = true;

            

            //current Password
            if (txtbCurrentPassword.Text != _User.Password)
            {
                errorProvider1.SetError(txtbCurrentPassword, "Current password is wrong.");
                txtbCurrentPassword.Focus();
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtbCurrentPassword, "");
            }



            //New Password
            string Password = txtbNewPassword.Text;
            string ConfirmPassword = txtbConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(Password))
            {
                errorProvider1.SetError(txtbNewPassword, " New Password is required.");

                if (isValid)
                    txtbNewPassword.Focus(); 
                isValid = false;
            }
            else if (Password.Length < 4) // should not be less than 4 chars
            {
                errorProvider1.SetError(txtbNewPassword, "Password must be at least 4 characters.");

                if (isValid)
                    txtbNewPassword.Focus();
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtbNewPassword, "");
            }

            // Confirm Password
            if (string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                errorProvider1.SetError(txtbConfirmPassword, "Please confirm the password.");


                if (isValid)
                    txtbConfirmPassword.Focus();
                isValid = false;
            }
            else if (Password != ConfirmPassword)
            {
                errorProvider1.SetError(txtbConfirmPassword, "Passwords do not match.");
                if (isValid)
                    txtbConfirmPassword.Focus();
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtbConfirmPassword, "");
            }
            return isValid;
        }

        private void frmChangePasswrod_Load(object sender, EventArgs e)
        {
            ctrlUserCard1.LoadUserInfo(_UserID);
            _User = ctrlUserCard1.SelectedUser;

            txtbCurrentPassword.UseSystemPasswordChar = true;
            txtbNewPassword.UseSystemPasswordChar = true;
            txtbConfirmPassword.UseSystemPasswordChar = true;

        }

        private void ctrlUserCard1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValidatePasswordChange())
            {
                return;
            }

            if (_User.ChangePassword(txtbNewPassword.Text))
            {
                MessageBox.Show("Password hass been changed successfully.", "Password Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Failed to Change Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtbCurrentPassword_TextChanged(object sender, EventArgs e)
        {


            
        }

        private void txtbCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (_User == null)
                return;

            if (txtbCurrentPassword.Text != _User.Password)
            {
                errorProvider1.SetError(txtbCurrentPassword, "Current password is wrong.");
            }
            else
            {
                errorProvider1.SetError(txtbCurrentPassword, "");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool show = checkShowPassword.Checked;

            txtbCurrentPassword.UseSystemPasswordChar = !show;
            txtbNewPassword.UseSystemPasswordChar = !show;
            txtbConfirmPassword.UseSystemPasswordChar = !show;
        }
    }
}
