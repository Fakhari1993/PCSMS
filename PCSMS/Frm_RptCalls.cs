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
    public partial class Frm_RptCalls : Form
    {
        public Frm_RptCalls()
        {
            InitializeComponent();
        }
        private void frm_main_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Properties.Settings.Default.Last_Entered_FromDate))
            {
                txt_fromDate.FADatePicker.Text = Properties.Settings.Default.Last_Entered_FromDate;
            }
            if (!string.IsNullOrEmpty(Properties.Settings.Default.Last_Entered_ToDate))
            {
                txt_tod.FADatePicker.Text = Properties.Settings.Default.Last_Entered_ToDate;
            }
            using (UnitOfWork unit = new UnitOfWork())
            {
                MyCustomerList.DataSource = unit.Utility.GetListMyCustomerViewModels(txt_fromDate.FADatePicker.Text, txt_tod.FADatePicker.Text);
            }
        }
        private void AddTamas_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("Form1"))
            {
                Frm_add_call form1 = new Frm_add_call(Class_BasicOperation._UserName, Class_BasicOperation._OrgCode);
                form1.ShowDialog();
            }
            else
            {
                MessageBox.Show("این فرم قبلا باز شده است");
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
        private void buttonItem3_Click(object sender, EventArgs e)
        {
            if (!CheckOpenForms("frm_listof_communication"))
            {
                frm_listof_communication form1 = new frm_listof_communication();
                form1.ShowDialog();
            }
            //else
            //{
            //    MessageBox.Show("این فرم قبلا باز شده است");
            //}
        }
        private void MyCustomerList_RowDoubleClick(object sender, Janus.Windows.GridEX.RowActionEventArgs e)
        {
            //using (UnitOfWork unit = new UnitOfWork())
            //{
            //    var id = MyCustomerList.GetValue("CustomerId");

            //    ListInformationCall.DataSource = unit.Utility.GetInformationCallsByCustomerId(int.Parse(id.ToString()));
            //    ListInformationCall.Visible = true;
            //}
        }
        private void ribbonPanel1_Click(object sender, EventArgs e)
        {
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ListInformationCall.CanSelect)
                {
                    MessageBox.Show("لطفا ابتدا یک تماس را انتخاب کنید");
                }
                else
                {
                    var mainid = int.Parse(ListInformationCall.GetValue("MainId").ToString());
                    {
                        var t1 = Class_BasicOperation._OrgCode;
                        var t2 = Class_BasicOperation._UserName;
                        Frm_add_call form1 = new Frm_add_call(Class_BasicOperation._UserName, Class_BasicOperation._OrgCode);
                        form1.mainidforaddattach = mainid;
                        form1.vazeiat = 1;
                        form1.txt_search.Text = mainid.ToString();
                        form1.ShowDialog();
                        form1.MdiParent = this;
                        if (form1.DialogResult == DialogResult.OK)
                        {
                            this.frm_main_Load(sender, e);
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("لطفا ابتدا یک تماس را انتخاب کنید");
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            try
            {
                if (ListInformationCall.CanSelect)
                {
                    using (UnitOfWork unit = new UnitOfWork())
                    {
                        if (string.IsNullOrEmpty(txt_fromDate.FADatePicker.Text) || string.IsNullOrEmpty(txt_tod.FADatePicker.Text))
                        {
                            MessageBox.Show("لطفا تاریخ های آغاز و پایان را وارد کنید");
                        }
                        else
                        {
                            string fromdate = txt_fromDate.FADatePicker.Text;
                            string todate = txt_tod.FADatePicker.Text;

                            var customerId = int.Parse(MyCustomerList.GetValue("CustomerId").ToString());
                            ListInformationCall.DataSource = unit.Utility.GetInformationCallsByCustomerIdInSelectedDate(customerId, fromdate, todate).ToList();
                        }

                    }
                }
                else
                {
                    MessageBox.Show("لطفا اطلاعات مربوط به تماس را برای مشتری انتخاب کنید");
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
        }

        private void ListInformationCall_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            //if (ListInformationCall.CanSelect)
            //{
            //    ListAttachesForCall.Visible = true;
            //    var mainid = int.Parse(ListInformationCall.GetValue("MainId").ToString());
            //    var customerid = int.Parse(ListInformationCall.GetValue("CustomerId").ToString());
            //    using (UnitOfWork unit = new UnitOfWork())
            //    {
            //        ListAttachesForCall.DataSource = unit.Utility.GetAttachForCallViewModels(mainid, customerid);
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("لطفا یک تماس را انتخاب کنید");
            //}
        }

        private void ListAttachesForCall_ColumnButtonClick(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(ListAttachesForCall.GetValue("AttachName").ToString());
            }
            catch (Exception)
            {
                MessageBox.Show("متاسفانه فابل پیوست باز نمی شود");
            }
        }

        private void MyCustomerList_TabIndexChanged(object sender, EventArgs e)
        {
            using (UnitOfWork unit = new UnitOfWork())
            {
                var id = MyCustomerList.GetValue("CustomerId");

                ListInformationCall.DataSource = unit.Utility.GetInformationCallsByCustomerId(int.Parse(id.ToString()));
                ListInformationCall.Visible = true;
            }
        }

        private void frm_main_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.Last_Entered_FromDate = txt_fromDate.FADatePicker.Text;
            Properties.Settings.Default.Last_Entered_ToDate = txt_tod.FADatePicker.Text;
            Properties.Settings.Default.Save();
        }

        private void ListAttachesForCall_DeletingRecord_1(object sender, Janus.Windows.GridEX.RowActionCancelEventArgs e)
        {
            var AttachId = ListAttachesForCall.GetValue("AttachId").ToString();
            using (UnitOfWork unit = new UnitOfWork())
            {
                unit.AttachServices.DleteAttach(int.Parse(AttachId));
                unit.Save();
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "Excel Files |*.XLS;*.XLSX;";
                if (DialogResult.OK == saveFileDialog1.ShowDialog())
                {
                    System.IO.FileStream fs = ((System.IO.FileStream)saveFileDialog1.OpenFile());
                    Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1 = new Janus.Windows.GridEX.Export.GridEXExporter();
                    gridEXExporter1.GridEX = MyCustomerList;
                    gridEXExporter1.SheetName = this.Text;
                    gridEXExporter1.Export(fs);
                    fs.Close();
                    MessageBox.Show("عملیات با موفقیت انجام شد");
                }
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "Excel Files |*.XLS;*.XLSX;";
                if (DialogResult.OK == saveFileDialog1.ShowDialog())
                {
                    System.IO.FileStream fs = ((System.IO.FileStream)saveFileDialog1.OpenFile());
                    Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1 = new Janus.Windows.GridEX.Export.GridEXExporter();
                    gridEXExporter1.GridEX = ListInformationCall;
                    gridEXExporter1.SheetName = this.Text;
                    gridEXExporter1.Export(fs);
                    fs.Close();
                    MessageBox.Show("عملیات با موفقیت انجام شد");
                }
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "Excel Files |*.XLS;*.XLSX;";
                if (DialogResult.OK == saveFileDialog1.ShowDialog())
                {
                    System.IO.FileStream fs = ((System.IO.FileStream)saveFileDialog1.OpenFile());
                    Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1 = new Janus.Windows.GridEX.Export.GridEXExporter();
                    gridEXExporter1.GridEX = ListAttachesForCall;
                    gridEXExporter1.SheetName = this.Text;
                    gridEXExporter1.Export(fs);
                    fs.Close();
                    MessageBox.Show("عملیات با موفقیت انجام شد");
                }
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1 = new Janus.Windows.GridEX.GridEXPrintDocument();
            PageSetupDialog pageSetupDialog1 = new PageSetupDialog();
            pageSetupDialog1.Document = gridEXPrintDocument1;
            PrintDialog printDialog1 = new PrintDialog();
            printDialog1.Document = gridEXPrintDocument1;
            PrintPreviewDialog printPreviewDialog1 = new PrintPreviewDialog();
            printPreviewDialog1.Document = gridEXPrintDocument1;
            gridEXPrintDocument1.GridEX = MyCustomerList;
            if (pageSetupDialog1.ShowDialog() == DialogResult.OK)
                if (printDialog1.ShowDialog() == DialogResult.OK)
                    printPreviewDialog1.ShowDialog();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1 = new Janus.Windows.GridEX.GridEXPrintDocument();
            PageSetupDialog pageSetupDialog1 = new PageSetupDialog();
            pageSetupDialog1.Document = gridEXPrintDocument1;
            PrintDialog printDialog1 = new PrintDialog();
            printDialog1.Document = gridEXPrintDocument1;
            PrintPreviewDialog printPreviewDialog1 = new PrintPreviewDialog();
            printPreviewDialog1.Document = gridEXPrintDocument1;
            gridEXPrintDocument1.GridEX = ListInformationCall;
            if (pageSetupDialog1.ShowDialog() == DialogResult.OK)
                if (printDialog1.ShowDialog() == DialogResult.OK)
                    printPreviewDialog1.ShowDialog();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Janus.Windows.GridEX.GridEXPrintDocument gridEXPrintDocument1 = new Janus.Windows.GridEX.GridEXPrintDocument();
            PageSetupDialog pageSetupDialog1 = new PageSetupDialog();
            pageSetupDialog1.Document = gridEXPrintDocument1;
            PrintDialog printDialog1 = new PrintDialog();
            printDialog1.Document = gridEXPrintDocument1;
            PrintPreviewDialog printPreviewDialog1 = new PrintPreviewDialog();
            printPreviewDialog1.Document = gridEXPrintDocument1;
            gridEXPrintDocument1.GridEX = ListAttachesForCall;
            if (pageSetupDialog1.ShowDialog() == DialogResult.OK)
                if (printDialog1.ShowDialog() == DialogResult.OK)
                    printPreviewDialog1.ShowDialog();
        }

        private void MyCustomerList_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            //using (UnitOfWork unit = new UnitOfWork())
            //{
            //    var id = MyCustomerList.GetValue("CustomerId");

            //    ListInformationCall.DataSource = unit.Utility.GetInformationCallsByCustomerId(int.Parse(id.ToString()));
            //    ListInformationCall.Visible = true;
            //}
        }

        private void ListInformationCall_RowDoubleClick(object sender, Janus.Windows.GridEX.RowActionEventArgs e)
        {
            //if (ListInformationCall.CanSelect)
            //{
            //    ListAttachesForCall.Visible = true;
            //    var mainid = int.Parse(ListInformationCall.GetValue("MainId").ToString());
            //    var customerid = int.Parse(ListInformationCall.GetValue("CustomerId").ToString());
            //    using (UnitOfWork unit = new UnitOfWork())
            //    {
            //        ListAttachesForCall.DataSource = unit.Utility.GetAttachForCallViewModels(mainid, customerid);
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("لطفا یک تماس را انتخاب کنید");
            //}
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            using (UnitOfWork unit = new UnitOfWork())
            {
                frm_main_Load(sender, e);
            }
        }

        private void frm_main_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.R)
            {
                btn_refresh_Click(sender, e);
            }
        }

        private void MyCustomerList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                using (UnitOfWork unit = new UnitOfWork())
                {
                    var id = MyCustomerList.GetValue("CustomerId");

                    ListInformationCall.DataSource = unit.Utility.GetInformationCallsByCustomerId(int.Parse(id.ToString()));

                }
            }
            catch { }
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
            else if (e.KeyChar == 13 && sender==txt_tod)
            {
                txt_tod.FADatePicker.HideDropDown();
               toolStripButton1_Click(sender, e);
            }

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

        private void ListInformationCall_SelectionChanged(object sender, EventArgs e)
        {
            try
            {


                if (ListInformationCall.CanSelect)
                {
                    ListAttachesForCall.Visible = true;
                    var mainid = int.Parse(ListInformationCall.GetValue("MainId").ToString());
                    var customerid = int.Parse(ListInformationCall.GetValue("CustomerId").ToString());
                    using (UnitOfWork unit = new UnitOfWork())
                    {
                        ListAttachesForCall.DataSource = unit.Utility.GetAttachForCallViewModels(mainid, customerid);
                    }
                }
                else
                {
                    MessageBox.Show("لطفا یک تماس را انتخاب کنید");
                }
            }
            catch (Exception)
            {

            }
        }
    }
}
