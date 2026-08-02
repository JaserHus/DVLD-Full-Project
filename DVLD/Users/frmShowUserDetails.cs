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
    public partial class frmShowUserDetails : Form
    {
        private int _UserID = -1;
        public frmShowUserDetails()
        {
            InitializeComponent();
        }

        public frmShowUserDetails(int UserID)
        {
            InitializeComponent();
            this._UserID = UserID;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlUserCard1_Load(object sender, EventArgs e)
        {
            ctrlUserCard1.LoadUserInfo(_UserID);
        }

        private void frmShowUserDetails_Load(object sender, EventArgs e)
        {

        }
    }
}
