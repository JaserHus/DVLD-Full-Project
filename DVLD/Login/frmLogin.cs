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
        clsUsers User;
        private int _UserID = -1;

        public int UserID
        {
            get { return _UserID; }
        }

        public frmLogin()
        {
            InitializeComponent();
        }

        
        private bool _Login()
        {
            string username = txtbUsername.Text.Trim();
            string password = txtbPassword.Text;
            User = clsUsers.Login(username, password);

            if (User == null)
            {
                MessageBox.Show("Username/Password wrong, try again ", "Wrong Cridintial", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!User.IsActive)
            {
                MessageBox.Show("Your account is deactivated, Please contact the admin.","Deactivated", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            _UserID = User.UserID;
            return true;
        }

        private void txtbUsername_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtbPassword_TextChanged(object sender, EventArgs e)
        {
            txtbPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(!_Login())
            {
                return;
            }
            frmMain frm = new frmMain(User.UserID);
            this.Hide();
            frm.ShowDialog();
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
