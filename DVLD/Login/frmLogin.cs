using DVLD.Global_Classes;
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

namespace DVLD.Login
{
    public partial class frmLogin : Form
    {



        public frmLogin()
        {
            InitializeComponent();
        }


        private bool _Login()
        {
            string username = txtbUsername.Text.Trim();
            string password = txtbPassword.Text;
            clsUser User = clsUser.Login(username, password);

            if (User == null)
            {
                MessageBox.Show("Username/Password wrong, try again ", "Wrong Cridintial", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!User.IsActive)
            {
                MessageBox.Show("Your account is deactivated, Please contact the admin.", "Deactivated", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (chkRememberMe.Checked)
            {
                //store username and password
                clsGlobal.RememberUsernameAndPassword(txtbUsername.Text.Trim(), txtbPassword.Text.Trim());

            }
            else
            {
                //store empty username and password
                clsGlobal.RememberUsernameAndPassword("", "");

            }

            clsGlobal.currentUser = User;
            this.Hide();
            frmMain frm = new frmMain(this);
            frm.ShowDialog();
          
            return true;

        }

        private void txtbUsername_TextChanged(object sender, EventArgs e)
        {

        }

      

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!_Login())
            {
                return;
            }
          
           

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
           
            string username = "", password = "";

            if (clsGlobal.GetStoredCredential(ref username, ref password))
            {
                txtbUsername.Text = username;
                txtbPassword.Text = password;
                chkRememberMe.Checked = true;

            }
            else
                chkRememberMe.Checked = false;
        }
    }
}
