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

namespace DVLD.People
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        public event Action<int> OnPersonSelected;

        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> Handler = OnPersonSelected;
            if (Handler != null)
            {
                Handler(PersonID);
            }
        }

        private bool _ShowAddPerson = true;

        public bool ShowAddPerson
        {
            get
            {
                return _ShowAddPerson;
            }
            set
            {
                _ShowAddPerson = value;
                btnAddNewPerson.Visible = _ShowAddPerson;
            }
        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }

        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }

        private int _PersonID = -1;
        public int PersonID
        {
            get { return ctrlShowPersonInfo1.PersonID; }
        }


        public clsPerson SelectedPerson
        {
            get
            {
                return ctrlShowPersonInfo1.SelectedPersonInfo;
            }
        }

        public void FilterFocus()
        {
            txtbSearch.Focus();
        }
        public void LoadPersonInfo(int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtbSearch.Text =PersonID.ToString();
            FindNow();
        }

        private void FindNow()
        {
            switch(cbFilterBy.Text)
            {
                case "Person ID":
                    {
                        ctrlShowPersonInfo1.LoadPersonData(int.Parse(txtbSearch.Text));
                        break;
                    }
                case "National No":
                    {
                        ctrlShowPersonInfo1.LoadPersonData(txtbSearch.Text);
                        break;
                    }
                default:
                    break;

            }
            if (OnPersonSelected != null && FilterEnabled) 
                OnPersonSelected(ctrlShowPersonInfo1.PersonID);

        }
        private void cbFindyBy_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0; //National No
            txtbSearch.Focus();
        }
         
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtbSearch.Text = "";
            txtbSearch.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some field are not validate put mouse over the red icon");
            }
            FindNow();
        }

        private void txtbSearch_Validating(object sender, CancelEventArgs e)
        {
           
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            AddEditPersonInfo frm = new AddEditPersonInfo();
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();

        }
        private void DataBackEvent(object sender, int PersonID)
        {
            cbFilterBy.SelectedIndex = 1;
            txtbSearch.Text = PersonID.ToString();
            ctrlShowPersonInfo1.LoadPersonData(PersonID);

        }

        private void txtbSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char) 13)
            {
                btnSearch.PerformClick();

            }
            if (cbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtbSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void ctrlShowPersonInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
