using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class frmShowPersonInfo : Form
    {
 
        public frmShowPersonInfo(int PersonID)
        {
            InitializeComponent();
           ctrlShowPersonInfo1.LoadPersonData(PersonID);


        }

        public frmShowPersonInfo(string NationalNo)
        {
            InitializeComponent();

            ctrlShowPersonInfo1.LoadPersonData(NationalNo);
        }


        private void ctrlShowPersonInfo1_Load(object sender, EventArgs e)
        {
          
        }

        private void frmShowPersonInfo_Load(object sender, EventArgs e)
        {
            ;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           
            this.Close();
        }

        private void ctrlShowPersonInfo1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
