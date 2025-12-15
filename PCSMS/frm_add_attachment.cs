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
    public partial class frm_add_attachment : Form
    {
        public int MainId;
        private string attachname;
        public int customerId;
        public string telephonenumber;

        public frm_add_attachment()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog opd = new OpenFileDialog())
            {
                opd.ShowDialog();
                this.attachname = opd.FileName;
                text_attach_filename.Text = opd.FileName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var barrasy = txt_attachtitle.Text;
            
            if (string.IsNullOrEmpty(barrasy)||string.IsNullOrEmpty(attachname))
            {
                MessageBox.Show("لطفا ابتدا یک عنوان برای فایل پیوست درج کنید");
            }
            if (string.IsNullOrEmpty(MainId.ToString()))
            {
                MessageBox.Show("لطفا ابتدا یک تماس را انتخاب کنید سپس اقدام به درج کنید");
            }
            else
            {
                using (UnitOfWork unit = new UnitOfWork())
                {
                    unit.AttachServices.AddAttach(new Attach() {MainId=this.MainId, attachname = attachname, attachtitle = barrasy, TelephoneNumber = telephonenumber });
                    unit.Save();
                    this.Close();
                }
            }
        }

        private void frm_add_attachment_Load(object sender, EventArgs e)
        {

        }
    }
}
