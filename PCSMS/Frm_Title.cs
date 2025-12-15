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
    public partial class Frm_Title : Form
    {
        public Frm_Title()
        {
            InitializeComponent();
        }

        private void Frm_Title_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet1.Title' table. You can move, or remove it, as needed.
            this.titleTableAdapter.Fill(this.dataSet1.Title);

        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            if (titleBindingSource.Count > 0 && DialogResult.Yes == MessageBox.Show("آیا مایل به حذف رکورد می باشید؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
            {
                try
                {
                    if (gridEX1.Row != -1)
                    {
                        //اگر حذف امکان پذیر بود
                        gridEX1.UpdateData();
                        titleBindingSource.RemoveCurrent();
                        titleBindingSource.EndEdit();
                        titleTableAdapter.Update(dataSet1.Title);
                        titleTableAdapter.Fill(dataSet1.Title);
                        MessageBox.Show("عملیات با موفقیت انجام شد");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }

            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                gridEX1.UpdateData();
                this.Validate();
                this.titleBindingSource.EndEdit();
                this.titleTableAdapter.Update(this.dataSet1.Title);
                MessageBox.Show("عملیات با موفقیت انجام شد");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "Excel Files |*.XLS;*.XLSX;";
                if (DialogResult.OK == saveFileDialog1.ShowDialog())
                {
                    System.IO.FileStream fs = ((System.IO.FileStream)saveFileDialog1.OpenFile());
                    Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1 = new Janus.Windows.GridEX.Export.GridEXExporter();
                    gridEXExporter1.GridEX = gridEX1;
                    gridEXExporter1.SheetName = this.Text;
                    gridEXExporter1.Export(fs);
                    fs.Close();
                    MessageBox.Show("عملیات با موفقیت انجام شد");
                }
            }
            catch (Exception)
            {

            }
        }

        private void Frm_Title_KeyDown(object sender, KeyEventArgs e)
        {
            
        }
    }
}
