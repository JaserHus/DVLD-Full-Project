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
    public partial class ctrlUserCard : UserControl
    {

        private int _UserID = -1;

        clsUsers _User;
        public int UserID
        {
            get { return _UserID; }
        }

        public clsUsers SelectedUser
        {
            get { return _User; }
        }
        public ctrlUserCard()
        {
            InitializeComponent();
        }



        public ctrlUserCard(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

        public void LoadUserInfo(int UserID)
        {
            _UserID = UserID;
            _User = clsUsers.FindUser(_UserID);
            if( _User == null )
            {
                MessageBox.Show("No User Found With User ID [ " + _UserID + " ]", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillUserInfo();
            ctrlShowPersonInfo1.LoadPersonData(_User.PersonID);

        }

        private void _FillUserInfo()
        {
            _UserID = _User.UserID;
            lblUserID.Text = _User.UserID.ToString();
            lblUserName.Text = _User.UserName;
            if (_User.IsActive == true)
                lblIsActive.Text = "Yes";
            else
                lblIsActive.Text = "No";
        }

        private void ctrlUserCard_Load(object sender, EventArgs e)
        {
          
        }

        private void ctrlShowPersonInfo1_Load(object sender, EventArgs e)
        {
         
        }
    }
}
