using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PCSMS
{
    public partial class frm_add : Form
    {
        //موضوع جدید =1
        //اولویت جدید =2
        public Int16 CodeType;

        public frm_add()
        {
            InitializeComponent();
        }

        private void frm_add_Load(object sender, EventArgs e)
        {
            if (CodeType == 1)
            {
                this.Text = "افزودن موضوع جدید";
            }
            else
            {
                this.Text = "افزودن اولویت جدید";
            }
        }

        private void btn_submit_Click(object sender, EventArgs e)
        {
            var name = txt_addstring.Text;
            if (!string.IsNullOrEmpty(name))
            {
                if (CodeType == 1)
                {
                    using (UnitOfWork unit = new UnitOfWork())
                    {
                        unit.TitleServices.AddTitle(name);
                        unit.Save();
                    }
                    this.Close();
                }
                else
                {
                    using (UnitOfWork unit = new UnitOfWork())
                    {
                        unit.PriorityServices.AddPriority(name);
                        unit.Save();
                    }
                    this.Close();
                }

            }
            else
            {
                MessageBox.Show("لطفا مقداری را وارد فیلد کنید");
            }

        }
    }
}
