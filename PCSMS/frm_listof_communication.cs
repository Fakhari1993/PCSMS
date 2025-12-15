using Janus.Windows.GridEX;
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
    public partial class frm_listof_communication : Form
    {
        public frm_listof_communication()
        {
            InitializeComponent();
        }

        private void gridEX1_FormattingRow(object sender, Janus.Windows.GridEX.RowLoadEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frm_listof_communication_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(PCSMS.Properties.Settings.Default.Last_Entered_FromDate))
            {
                txt_fromDate.FADatePicker.Text = PCSMS.Properties.Settings.Default.Last_Entered_FromDate;
            }
            if (!string.IsNullOrEmpty(PCSMS.Properties.Settings.Default.Last_Entered_ToDate))
            {
                txt_tod.FADatePicker.Text = PCSMS.Properties.Settings.Default.Last_Entered_ToDate;
            }
            using (UnitOfWork unit = new UnitOfWork())
            {
                var Test = unit.Utility.GetCommunicationListViewModels(txt_fromDate.FADatePicker.Text, txt_tod.FADatePicker.Text);
                ComminucationList.DataSource = Test.ToList();
            }
        }

        private void ComminucationList_FormattingRow(object sender, Janus.Windows.GridEX.RowLoadEventArgs e)
        {
           
            //ComminucationList.DataSource            

        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            //var test8 = ComminucationList.CurrentRow.Cells[7].Value;
            //var test3 = ComminucationList.Row;
            var check = ComminucationList.Row.ToString();
            if (string.IsNullOrEmpty(check))
            {
                MessageBox.Show("لطفا یک سطر را انتخاب سپس اقدام به حذف کنید");
            }
            else
            {
                using (UnitOfWork unit = new UnitOfWork())
                {
                    var mainid= ComminucationList.CurrentRow.Cells[7].Value;
                    unit.MainServices.DeleteMain((int)mainid);
                    unit.Save();
                    frm_listof_communication_Load(sender, e);
                }
            }
        }

        private void frm_listof_communication_FormClosed(object sender, FormClosedEventArgs e)
        {
        }

        private void bt_Edit_Click(object sender, EventArgs e)
        {
            try
            {
                var mainid = ComminucationList.GetValue("MainId");
                var CustomerCode = ComminucationList.GetValue("CustomerCode");
                Frm_add_call form1 = new Frm_add_call(Class_BasicOperation._UserName, Class_BasicOperation._OrgCode);
                 form1.txt_search.Text = mainid.ToString();
                    form1.mainidforaddattach = int.Parse(mainid.ToString());
                    form1.vazeiat = 1;
                    form1.ShowDialog();
                if (form1.DialogResult==DialogResult.OK)
                {
                    this.frm_listof_communication_Load(sender, e);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است");
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (txt_fromDate.FADatePicker.Text!= "[هیج مقداری انتخاب نشده]" && txt_tod.FADatePicker.Text!= "[هیج مقداری انتخاب نشده]")
            {
                using (UnitOfWork unit=new UnitOfWork())
                {
                    var test = txt_tod.FADatePicker.Text;
                    var list = unit.Utility.GetCommunicationListViewModelsForSearch(txt_fromDate.FADatePicker.Text, txt_tod.FADatePicker.Text);
                    ComminucationList.DataSource = list;
                }
            }
            else
            {
                MessageBox.Show("لطفا تاریخ های آغاز و پایان را وارد کنید");
            }
        }
        private void ComminucationList_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                var mainid = ComminucationList.GetValue("MainId");
                Frm_add_call form1 = new Frm_add_call("admin", 1);
                form1.txt_search.Text = mainid.ToString();
                form1.vazeiat = 1;
                form1.ShowDialog();
                if (form1.DialogResult == DialogResult.OK)
                {
                    this.frm_listof_communication_Load(sender, e);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("مشکلی پیش آمده است");
            }
        }
        private void bindingNavigator1_RefreshItems(object sender, EventArgs e)
        {
        }
        private void frm_listof_communication_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (txt_fromDate.FADatePicker.SelectedDateTime.HasValue&&txt_tod.FADatePicker.SelectedDateTime.HasValue)
            {
                PCSMS.Properties.Settings.Default.Last_Entered_FromDate = txt_fromDate.FADatePicker.Text;
                Properties.Settings.Default.Last_Entered_ToDate = txt_tod.FADatePicker.Text;
                Properties.Settings.Default.Save();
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
                    gridEXExporter1.GridEX = ComminucationList;
                    gridEXExporter1.SheetName = this.Text;
                    gridEXExporter1.Export(fs);
                    fs.Close();
                    //Class_BasicOperation.ShowMsg("", "عملیات با موفقیت انجام شد", Class_BasicOperation.MessageType.Information);
                    MessageBox.Show("عملیات با موفقیت انجام شد");
                    // System.Diagnostics.Process.Start(saveFileDialog1.FileName.ToString());
                }
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }

        private void bt_Print_Click(object sender, EventArgs e)
        {
            Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1 = new Janus.Windows.GridEX.GridEXPrintDocument();
            PageSetupDialog pageSetupDialog1 = new PageSetupDialog();
            pageSetupDialog1.Document = gridEXPrintDocument1;
            PrintDialog printDialog1 = new PrintDialog();
            printDialog1.Document = gridEXPrintDocument1;
            PrintPreviewDialog printPreviewDialog1 = new PrintPreviewDialog();
            printPreviewDialog1.Document = gridEXPrintDocument1;
            gridEXPrintDocument1.GridEX = ComminucationList;
            if (pageSetupDialog1.ShowDialog() == DialogResult.OK)
                if (printDialog1.ShowDialog() == DialogResult.OK)
                    printPreviewDialog1.ShowDialog();
        }

        private void bt_BaseInfo_attachtype_Click(object sender, EventArgs e)
        {

        }

        private void ribbonPanel1_Click(object sender, EventArgs e)
        {

        }

        private void ribbonControl1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripdelete_Click(object sender, EventArgs e)
        {

            if (DialogResult.OK == MessageBox.Show("آیا از حذف این تماس مطمين هستید ؟","هشدار",MessageBoxButtons.OKCancel,MessageBoxIcon.Question))
            {
                var id = ComminucationList.GetValue("MainId");
                using (UnitOfWork unit = new UnitOfWork())
                {
                    unit.MainServices.DeleteMain(int.Parse(id.ToString()));
                    unit.Save();
                    var Test = unit.Utility.GetCommunicationListViewModels();
                    ComminucationList.DataSource = Test.ToList();
                }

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

        private void btn_openMain_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("frm_main"))
            {
                Frm_RptCalls form1 = new Frm_RptCalls();
                form1.ShowDialog();
            }
            else
            {
                MessageBox.Show("این فرم قبلا باز شده است");
            }
        }

        private void AddTamas_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form1"))
            {
                Frm_add_call form1 = new Frm_add_call(Class_BasicOperation._UserName,Class_BasicOperation._OrgCode);
                form1.ShowDialog();
            }
            else
            {
                MessageBox.Show("این فرم قبلا باز شده است");
            }
        }

        private void frm_listof_communication_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.P)
            {
                try
                {
                    bt_Print_Click(sender, e);
                }
                catch (Exception)
                {
                    MessageBox.Show("مشکلی وجود دارد");
                }
            }
            else if (e.Control && e.KeyCode == Keys.E)
            {
                try
                {
                    toolStripButton1_Click(sender, e);
                }
                catch (Exception)
                {
                    MessageBox.Show("مشکلی وجود دارد");
                }
            }
            else if (e.Control&&e.KeyCode==Keys.D) 
            {
                try
                {
                    toolStripdelete_Click(sender, e);
                }
                catch (Exception)
                {
                    MessageBox.Show("لطفا یک سطر را انتخاب کنید");
                }
            }

            else if(e.Control&&e.KeyCode==Keys.V)
            {
                try
                {
                    bt_Edit_Click(sender, e);
                }
                catch (Exception)
                {
                    MessageBox.Show("لطفا یک سطر را انتخاب کنید");
                }
            }
        }

        private void txt_fromDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;
            else
            //   if (e.KeyChar == 13)
            //{
            //    faDatePickerStrip2.FADatePicker.HideDropDown();
            //    bt_Search_Click(sender, e);
            //}

            if (e.KeyChar == 8)
                _BackSpace = true;
            else
                _BackSpace = false;
        }
        bool _BackSpace = false;
        private void txt_fromDate_TextChanged(object sender, EventArgs e)
        {
            if (!_BackSpace)
            {
                FarsiLibrary.Win.Controls.FADatePickerStrip textBox = (FarsiLibrary.Win.Controls.FADatePickerStrip)sender;
                if (textBox.FADatePicker.Text.Length == 4)
                {
                    textBox.FADatePicker.Text += "/";
                    textBox.FADatePicker.SelectionStart = textBox.FADatePicker.Text.Length;
                }
                else if (textBox.FADatePicker.Text.Length == 7)
                {
                    textBox.FADatePicker.Text += "/";
                    textBox.FADatePicker.SelectionStart = textBox.FADatePicker.Text.Length;
                }
            }
        }

        private void txt_tod_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;
            else
           //   if (e.KeyChar == 13)
           //{
           //    faDatePickerStrip2.FADatePicker.HideDropDown();
           //    bt_Search_Click(sender, e);
           //}

           if (e.KeyChar == 8)
                _BackSpace = true;
            else
                _BackSpace = false;
        }

        private void txt_tod_TextChanged(object sender, EventArgs e)
        {
            if (!_BackSpace)
            {
                FarsiLibrary.Win.Controls.FADatePickerStrip textBox = (FarsiLibrary.Win.Controls.FADatePickerStrip)sender;
                if (textBox.FADatePicker.Text.Length == 4)
                {
                    textBox.FADatePicker.Text += "/";
                    textBox.FADatePicker.SelectionStart = textBox.FADatePicker.Text.Length;
                }
                else if (textBox.FADatePicker.Text.Length == 7)
                {
                    textBox.FADatePicker.Text += "/";
                    textBox.FADatePicker.SelectionStart = textBox.FADatePicker.Text.Length;
                }
            }
        }
    }
}
