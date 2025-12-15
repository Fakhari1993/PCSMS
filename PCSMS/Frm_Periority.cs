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
    public partial class Frm_Periority : Form
    {
        public Frm_Periority()
        {
            InitializeComponent();
        }

        private void gridEX1_FormattingRow(object sender, Janus.Windows.GridEX.RowLoadEventArgs e)
        {

        }

        private void Frm_Periority_Load(object sender, EventArgs e)
        {
            this.priorityTableAdapter.Fill(this.dataSet1.Priority);
        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            //if ((new Class_UserScope().CheckScope(Class_BasicOperation._UserName, "Column38", 4)))
            //{
            if (priorityBindingSource.Count > 0 && DialogResult.Yes == MessageBox.Show("آیا مایل به حذف رکورد می باشید؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign))
            {
                try
                {
                    if (gridEX1.Row != -1)
                    {
                        //اگر حذف امکان پذیر بود
                        gridEX1.UpdateData();
                        priorityBindingSource.RemoveCurrent();
                        priorityBindingSource.EndEdit();
                        priorityTableAdapter.Update(dataSet1.Priority);
                        priorityTableAdapter.Fill(dataSet1.Priority);
                        MessageBox.Show("عملیات با موفقیت انجام شد");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }

            }
            //}
            //else
            //{
            //    Class_BasicOperation.ShowMsg("", "کاربر گرامی شما امکان دسترسی به این عملیات را ندارید", Class_BasicOperation.MessageType.None);
            //}
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                gridEX1.UpdateData();
                this.Validate();
                this.priorityBindingSource.EndEdit();
                this.priorityTableAdapter.Update(this.dataSet1.Priority);
                MessageBox.Show("عملیات با موفقیت انجام شد");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

        }

        private void Frm_Periority_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void btn_excell_Click(object sender, EventArgs e)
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
                    //Class_BasicOperation.ShowMsg("", "عملیات با موفقیت انجام شد", Class_BasicOperation.MessageType.Information);
                    MessageBox.Show("عملیات با موفقیت انجام شد");
                    // System.Diagnostics.Process.Start(saveFileDialog1.FileName.ToString());
                }
            }
            catch (Exception)
            {

            }

        }
    }
}
