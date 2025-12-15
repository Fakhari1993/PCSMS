using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PCSMS
{
    public partial class Frm_Main : Form
    {
        string _CompName, _FinYear, _ConnectionString;
        public string _UserName;
        public Int16 _CompID;
        bool _WareType, _FinType;
        public bool _ShowMessage = true;
        public Frm_Main(string CompName, string UserName, string FinYear, Int16 CompID, bool WareType, bool FinType, string ConnectionString)
        {
            InitializeComponent();
            _UserName = UserName;
            _CompName = CompName;
            _CompID = CompID;
            _FinYear = FinYear;
            _WareType = WareType;
            _FinType = FinType;
            _ConnectionString = ConnectionString;
            Class_ChangeConnectionString.CurrentConnection = ConnectionString;
            Class_BasicOperation._OrgCode = _CompID;
            Class_BasicOperation._FinYear = _FinYear;
            Class_BasicOperation._UserName = _UserName;
        }

        private void bt_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void labelItem1_Click(object sender, EventArgs e)
        {

        }

        private void colorPickerDropDown1_SelectedColorChanged(object sender, EventArgs e)
        {
            styleManager1.ManagerColorTint = colorPickerDropDown1.SelectedColor;
            foreach (Control control in this.Controls)
            {
                MdiClient client = control as MdiClient;
                if (!(client == null))
                {
                    client.BackColor = colorPickerDropDown1.SelectedColor;
                    break;
                }
            }
        }

        private void bt_BaseInfo_ContractType_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Frm_RptCalls"))
            {
                Frm_RptCalls frm_Main = new Frm_RptCalls();
                frm_Main.MdiParent = this;
                frm_Main.Show();
            }
        }
        private void bt_BaseInfo_StatusType_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Frm_add_call"))
            {
                Frm_add_call form1 = new Frm_add_call(Class_BasicOperation._UserName, Class_BasicOperation._OrgCode);
                form1.vazeiat = 0;
                form1.MdiParent = this;
                form1.Show();
            }
        }

        private void FormMainOri_Load(object sender, EventArgs e)
        {

        }

        private void FormMainOri_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }

        private void buttonItem2_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Frm_Periority"))
            {
                Frm_Periority form1 = new Frm_Periority();
                form1.MdiParent = this;
                form1.Show();
            }
        }

        private void btn_title_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Frm_Title"))
            {
                Frm_Title form1 = new Frm_Title();

                form1.MdiParent = this;
                form1.Show();
            }
        }

        private bool CheckOpenForms(string FormName)
        {
            foreach (Form item in Application.OpenForms)
            {
                if (item.Name == FormName)
                {
                    item.BringToFront();
                    return true;
                }
            }
            return false;
        }

        private void buttonItem1_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("frm_listof_communication"))
            {
                frm_listof_communication form1 = new frm_listof_communication();
                form1.MdiParent = this;
                form1.Show();
            }
        }

        private void FormMainOri_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control&&e.KeyCode==Keys.N)
            {
                bt_BaseInfo_StatusType_Click(sender, e);
            }
        }
    }
}
