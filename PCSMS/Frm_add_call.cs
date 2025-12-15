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
    public partial class Frm_add_call : Form
    {
        public byte vazeiat = 0;
        public int mainidforaddattach;
        private string _username;
        private Int16 _compId;
        public Frm_add_call(string username, Int16 compId)
        {
            _username = username;
            _compId = compId;
            InitializeComponent();
        }
        private void Frm_add_call_Load(object sender, EventArgs e)
        {
            txt_reminderDate.SelectedDateTime = DateTime.Now;

            txt_registerD.SelectedDateTime = DateTime.Now;
            if (vazeiat == 1)
            {
                this.btn_search_Click_1(sender, e);
            }
            #region Priority
            using (UnitOfWork unit = new UnitOfWork())
            {

                ComboPriority.DataSource = unit.PriorityServices.GetPriority();

            }
            #endregion
            #region Title
            using (UnitOfWork unit = new UnitOfWork())
            {
                ComboTitle.DataSource = unit.TitleServices.GetTitles();
                //comboBox_Title.DataSource = unit.TitleServices.GetTitles();
                //comboBox_Title.DisplayMember = "TitleName";
                //comboBox_Title.ValueMember = "TitleId";
            }
            #endregion
            #region Person
            using (UnitOfWork unit = new UnitOfWork())
            {
                ComboCustomerName.DataSource = unit.PersonRepository.GetPersonsForDropDown();

            }
            #endregion
        }
        private void btn_add_title_Click(object sender, EventArgs e)
        {
            frm_add frm_Add = new frm_add();
            frm_Add.CodeType = 1;
            frm_Add.Show();
        }
        private void btn_add_priority_Click(object sender, EventArgs e)
        {
            frm_add frm_Add = new frm_add();
            frm_Add.CodeType = 2;
            frm_Add.ShowDialog();
        }
        private void comboBoxEx_NameCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ComboCustomerName.SelectedIndex != 0)
            {
                using (UnitOfWork unit = new UnitOfWork())
                {
                    var t1 = ComboCustomerName.SelectedItem;
                    var t2 = ComboCustomerName.SelectedText;
                    //var id = int.Pa);
                    //var person = unit.PersonRepository.GetPersonInfo(id);
                    //txt_personcode_.Text = person.ColumnId.ToString();
                    //txt_persontelephonenumber.Text = person.Column07;
                }
            }
        }
        private void labelX5_Click(object sender, EventArgs e)
        {

        }
        private void pasteToolStripButton_Click(object sender, EventArgs e)
        {
            //var barrasy = txt_telephonenumber.Text;
            //if (string.IsNullOrEmpty(barrasy))
            //{
            //    MessageBox.Show("لطفا ابتدا یک مشتری را انتخاب کنید سپس اقدام به درج پیوست کنید");
            //}
            //if (this.vazeiat == 1 && this.mainidforaddattach != 0)
            //{
            //    frm_add_attachment frm_Add_Attachment = new frm_add_attachment();
            //    frm_Add_Attachment.telephonenumber = barrasy;
            //    frm_Add_Attachment.MainId = mainidforaddattach;
            //    frm_Add_Attachment.customerId = int.Parse(txt_personcode_.Text);
            //    frm_Add_Attachment.ShowDialog();
            //}
            //else
            //{
            //    MessageBox.Show("مشکلی وجود دارد");
            //}
        }
        private void txt_reminder_for_call_CheckedChanged(object sender, EventArgs e)
        {
            if (txt_reminder_for_call.Checked)
            {
                txt_reminderDate.Enabled = true;
            }
            else
            {
                txt_reminderDate.Enabled = false;
            }
        }
        private void labelX7_Click(object sender, EventArgs e)
        {
            frm_add frm_Add = new frm_add();
            frm_Add.CodeType = 1;
            frm_Add.ShowDialog();
        }
        private void saveToolStripButton_Click(object sender, EventArgs e)
        {
            //if (vazeiat == 0)
            //{
            //    if (string.IsNullOrEmpty(txt_personcode_.Text) || string.IsNullOrEmpty(ComboTitle.Value.ToString()) || string.IsNullOrEmpty(ComboCustomerName.Value.ToString()) || string.IsNullOrEmpty(ComboCustomerName.Text) || string.IsNullOrEmpty(ComboPriority.Value.ToString()))

            //    {
            //        MessageBox.Show("لطفا ابتدا فیلد های مورد نیاز را وارد ثبت اقدام به ثبت نمایید ");
            //    }
            //    else
            //    {
            //        Main main = new Main();
            //        main.CustomerId = int.Parse(txt_personcode_.Text);
            //        main.Description = txt_description.Text;
            //        main.RegistredUser = Class_BasicOperation._UserName;
            //        //main.ReminderDate = DateTime.Parse(txt_reminder_date.Text);
            //        var rtc = txt_reminder_for_call.Checked;
            //        if (rtc)
            //        {
            //            main.RemindersToCall = true;
            //            var date = txt_reminderDate.Text;
            //            main.ReminderDate = date;
            //        }
            //        else
            //        {
            //            main.RemindersToCall = false;
            //        }
            //        if (radio_L.Checked)
            //        {
            //            main.StatusId = 2;
            //        }
            //        else if (radio_r.Checked)
            //        {
            //            main.StatusId = 1;
            //        }
            //        main.DateRegistration = txt_registerD.Text;
            //        main.TitleId = (byte)int.Parse(ComboTitle.Value.ToString());
            //        main.PriorityId = (byte)int.Parse(ComboPriority.Value.ToString());
            //        main.Telephonenumber = txt_telephonenumber.Text;
            //        using (UnitOfWork unit = new UnitOfWork())
            //        {
            //            unit.MainServices.AddMain(main);
            //            unit.Save();
            //            MessageBox.Show("ثبت تماس با موفقیت انجام شد");
            //            txt_code_contact.Text = main.Id.ToString();
            //            txt_code_contact.Visible = true;
            //            btn_new_status.Visible = true;
            //        }
            //    }
            //}
            //else if (vazeiat == 1)
            //{
            //    using (UnitOfWork unit = new UnitOfWork())
            //    {
            //        Main main = new Main();
            //        var priorityid = /*unit.PriorityServices.GetPriorityIdByName*/(ComboPriority.Value.ToString());
            //        var titleid = /*unit.TitleServices.GetTitleIdByTitleName*/(ComboTitle.Value.ToString());
            //        main.Id = int.Parse(txt_code_contact.Text);
            //        main.PriorityId = (byte)int.Parse(priorityid);
            //        main.TitleId = (byte)int.Parse(titleid);
            //        main.Telephonenumber = txt_telephonenumber.Text;
            //        main.RegistredUser = Class_BasicOperation._UserName;
            //        if (radio_r.Checked)
            //        {
            //            main.StatusId = 1;
            //        }
            //        else if (radio_L.Checked)
            //        {
            //            main.StatusId = 2;
            //        }
            //        main.RemindersToCall = txt_reminder_for_call.Checked;
            //        if (!main.RemindersToCall.Value)
            //        {
            //            main.ReminderDate = "";
            //        }
            //        else
            //        {
            //            main.ReminderDate = txt_reminderDate.Text;
            //        }
            //        main.DateRegistration = txt_registerD.Text;
            //        main.CustomerId = int.Parse(ComboCustomerName.Value.ToString());
            //        main.Description = txt_description.Text;
            //        try
            //        {
            //            unit.MainServices.UpdateMain(main);
            //            unit.Save();
            //            MessageBox.Show("تغیرات با موفقیت اعمال شد");
            //            this.vazeiat = 0;
            //            this.DialogResult = DialogResult.OK;
            //        }
            //        catch (Exception)
            //        {
            //            MessageBox.Show("مشکلی وجود دارد");

            //        }
            //    }
            //}
        }
        private void ComboCustomerName_ValueChanged(object sender, EventArgs e)
        {
            //using (UnitOfWork unit = new UnitOfWork())
            //{
            //    var t2 = ComboCustomerName.Value;
            //    var id = int.Parse(t2.ToString());
            //    var person = unit.PersonRepository.GetPersonInfo(id);
            //    txt_personcode_.Text = person.ColumnId.ToString();
            //    txt_telephonenumber.Text = person.Column07;
            //}
        }
        private void btn_submit_Click(object sender, EventArgs e)
        {
            //if (vazeiat == 0)
            //{
            //    if (string.IsNullOrEmpty(txt_personcode_.Text) || string.IsNullOrEmpty(ComboTitle.Value.ToString()))

            //    {
            //        MessageBox.Show("لطفا ابتدا فیلد های مورد نیاز را وارد ثبت اقدام به ثبت نمایید ");
            //    }
            //    else
            //    {
            //        Main main = new Main();
            //        main.CustomerId = int.Parse(txt_personcode_.Text);
            //        main.Description = txt_description.Text;
            //        //main.ReminderDate = DateTime.Parse(txt_reminder_date.Text);
            //        var rtc = txt_reminder_for_call.Checked;
            //        if (rtc)
            //        {
            //            main.RemindersToCall = true;
            //            var date = txt_reminderDate.Text;
            //            main.ReminderDate = date;
            //        }
            //        else
            //        {
            //            main.RemindersToCall = false;
            //        }
            //        if (radio_L.Checked)
            //        {
            //            main.StatusId = 2;
            //        }
            //        else if (radio_r.Checked)
            //        {
            //            main.StatusId = 1;
            //        }
            //        main.DateRegistration = DateTime.Now.ToShamsi();
            //        main.TitleId = (byte)int.Parse(ComboTitle.Value.ToString());
            //        main.PriorityId = (byte)int.Parse(ComboPriority.Value.ToString());
            //        main.Telephonenumber = txt_telephonenumber.Text;
            //        using (UnitOfWork unit = new UnitOfWork())
            //        {
            //            unit.MainServices.AddMain(main);
            //            unit.Save();
            //            MessageBox.Show("ثبت تماس با موفقیت انجام شد");
            //        }
            //    }
            //}
            //else if (vazeiat == 1)
            //{
            //    using (UnitOfWork unit=new UnitOfWork())
            //    {
            //        Main main = new Main();
            //        var priorityid = /*unit.PriorityServices.GetPriorityIdByName*/(ComboPriority.Value.ToString());
            //        var titleid = /*unit.TitleServices.GetTitleIdByTitleName*/(ComboTitle.Value.ToString());
            //        main.Id = int.Parse(txt_code_contact.Text);
            //        main.PriorityId = (byte)int.Parse(priorityid);
            //        main.TitleId = (byte)int.Parse(titleid);
            //        main.Telephonenumber = txt_telephonenumber.Text;
            //        if (radio_r.Checked)
            //        {
            //            main.StatusId = 1;
            //        }
            //        else if (radio_L.Checked)
            //        {
            //            main.StatusId = 2;
            //        }
            //        main.RemindersToCall = txt_reminder_for_call.Checked;
            //        if (!main.RemindersToCall.Value)
            //        {
            //            main.ReminderDate = "";
            //        }
            //        else
            //        {
            //            main.ReminderDate = txt_reminderDate.Text;
            //        }
            //        main.DateRegistration = DateTime.Parse(txt_registerD.Text).ToString("yyyy/MM/dd");
            //        main.CustomerId = int.Parse(ComboCustomerName.Value.ToString());
            //        main.Description = txt_description.Text;
            //        try
            //        {
            //            unit.MainServices.UpdateMain(main);
            //            unit.Save();
            //            MessageBox.Show("تغیرات با موفقیت اعمال شد");
            //            this.vazeiat = 0;
            //            this.DialogResult = DialogResult.OK;
            //        }
            //        catch (Exception)
            //        {
            //            MessageBox.Show("مشکلی وجود دارد");

            //        }
            //    }
            //}
        }
        private void label1_Click(object sender, EventArgs e)
        {
            frm_add frm_Add = new frm_add();
            frm_Add.CodeType = 2;
            frm_Add.ShowDialog();
        }
        private void btn_search_Click(object sender, EventArgs e)
        {
        }
        private void lbl_edit_mode_Click(object sender, EventArgs e)
        {
            this.vazeiat = 0;
            this.Frm_add_call_Load(sender, e);
        }
        private void btn_new_status_Click(object sender, EventArgs e)
        {
            ComboTitle.Text = "";
            ComboTitle.Value = "";
            ComboCustomerName.Text = "";
            ComboPriority.Text = "";
            if (radio_L.Checked)
            {
                radio_L.Checked = false;
            }
            if (radio_r.Checked)
            {
                radio_r.Checked = false;
            }
            if (txt_reminder_for_call.Checked)
            {
                txt_reminder_for_call.Checked = false;
                txt_reminderDate.Text = "";
            }
            txt_registerD.Text = "";
            txt_description.Text = "";
            txt_code_contact.Text = "";
            txt_telephonenumber.Text = "";
            txt_registerD.Text = DateTime.Now.ToShamsi();
            txt_personcode_.Text = "";

        }
        private void ComboTitle_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                Class_BasicOperation.isEnter(e.KeyChar);
        }
        private void txt_search_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btn_search_Click(sender, e);
            }
        }
        private void ComboCustomerName_ValueChanged_1(object sender, EventArgs e)
        {
            using (UnitOfWork unit = new UnitOfWork())
            {
                if (ComboCustomerName.Value != null)
                {
                    try
                    {
                        var person = unit.PersonRepository.GetPersonByPersonCode(int.Parse(ComboCustomerName.Value.ToString()));
                        if (person != null)
                        {
                            txt_personcode_.Text = person.Column01.ToString();
                            if (person.Column07 != null)
                            {
                                txt_telephonenumber.Text = person.Column07.ToString();
                            }
                        }
                        else
                        {
                            txt_personcode_.Text = "";
                            txt_telephonenumber.Text = "";
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (vazeiat == 0)
            {
                if (string.IsNullOrEmpty(txt_personcode_.Text) || string.IsNullOrEmpty(ComboTitle.Value.ToString()) || string.IsNullOrEmpty(ComboCustomerName.Value.ToString()) || string.IsNullOrEmpty(ComboCustomerName.Text) || string.IsNullOrEmpty(ComboPriority.Value.ToString()))

                {
                    MessageBox.Show("لطفا ابتدا فیلد های مورد نیاز را وارد ثبت اقدام به ثبت نمایید ");
                }
                else
                {
                    Main main = new Main();
                    main.CustomerId = int.Parse(txt_personcode_.Text);
                    main.Description = txt_description.Text;
                    main.RegistredUser = Class_BasicOperation._UserName;
                    var rtc = txt_reminder_for_call.Checked;
                    if (rtc)
                    {
                        main.RemindersToCall = true;
                        var date = txt_reminderDate.Text;
                        main.ReminderDate = date;
                    }
                    else
                    {
                        main.RemindersToCall = false;
                    }
                    if (radio_L.Checked)
                    {
                        main.StatusId = 2;
                    }
                    else if (radio_r.Checked)
                    {
                        main.StatusId = 1;
                    }
                    main.DateRegistration = txt_registerD.Text;
                    main.TitleId = (byte)int.Parse(ComboTitle.Value.ToString());
                    main.PriorityId = (byte)int.Parse(ComboPriority.Value.ToString());
                    main.Telephonenumber = txt_telephonenumber.Text;
                    using (UnitOfWork unit = new UnitOfWork())
                    {
                        unit.MainServices.AddMain(main);
                        unit.Save();
                        MessageBox.Show("ثبت تماس با موفقیت انجام شد");
                    }
                }
            }
            else if (vazeiat == 1)
            {
                using (UnitOfWork unit = new UnitOfWork())
                {
                    Main main = new Main();
                    var priorityid = /*unit.PriorityServices.GetPriorityIdByName*/(ComboPriority.Value.ToString());
                    var titleid = /*unit.TitleServices.GetTitleIdByTitleName*/(ComboTitle.Value.ToString());
                    main.Id = int.Parse(txt_code_contact.Text);
                    main.PriorityId = (byte)int.Parse(priorityid);
                    main.TitleId = (byte)int.Parse(titleid);
                    main.Telephonenumber = txt_telephonenumber.Text;
                    main.RegistredUser = Class_BasicOperation._UserName;
                    if (radio_r.Checked)
                    {
                        main.StatusId = 1;
                    }
                    else if (radio_L.Checked)
                    {
                        main.StatusId = 2;
                    }
                    main.RemindersToCall = txt_reminder_for_call.Checked;
                    if (!main.RemindersToCall.Value)
                    {
                        main.ReminderDate = "";
                    }
                    else
                    {
                        main.ReminderDate = txt_reminderDate.Text;
                    }
                    main.DateRegistration = txt_registerD.Text;
                    main.CustomerId = int.Parse(ComboCustomerName.Value.ToString());
                    main.Description = txt_description.Text;
                    try
                    {
                        unit.MainServices.UpdateMain(main);
                        unit.Save();
                        MessageBox.Show("تغیرات با موفقیت اعمال شد");
                        this.vazeiat = 0;
                        this.DialogResult = DialogResult.OK;
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("مشکلی وجود دارد");

                    }
                }
            }
        }
        private void txt_reminder_for_call_CheckedChanged_1(object sender, EventArgs e)
        {
            if (txt_reminder_for_call.Checked)
            {
                txt_reminderDate.Enabled = true;
            }
            else
            {
                txt_reminderDate.Enabled = false;
            }
        }
        private void pasteToolStripButton_Click_1(object sender, EventArgs e)
        {
            var barrasy = txt_telephonenumber.Text;
            if (string.IsNullOrEmpty(barrasy) || !string.IsNullOrEmpty(txt_code_contact.Text))
            {
                MessageBox.Show("لطفا ابتدا یک مشتری را انتخاب کنید سپس اقدام به درج پیوست کنید");
            }
            if (this.vazeiat == 1 && this.mainidforaddattach != 0)
            {
                frm_add_attachment frm_Add_Attachment = new frm_add_attachment();
                frm_Add_Attachment.telephonenumber = barrasy;
                frm_Add_Attachment.MainId = mainidforaddattach;
                frm_Add_Attachment.customerId = int.Parse(txt_personcode_.Text);
                frm_Add_Attachment.ShowDialog();
            }
            else
            {
                MessageBox.Show("لطفا ابتدا تماس را درج کنید سپس اقدام به درج پیوشت کنید");
            }
        }
        private void btn_new_status_Click_1(object sender, EventArgs e)
        {
            ComboTitle.Text = "";
            ComboTitle.Value = "";
            ComboCustomerName.Text = "";
            ComboPriority.Text = "";
            if (radio_L.Checked)
            {
                radio_L.Checked = false;
            }
            if (radio_r.Checked)
            {
                radio_r.Checked = false;
            }
            if (txt_reminder_for_call.Checked)
            {
                txt_reminder_for_call.Checked = false;
                txt_reminderDate.Text = "";
            }
            txt_registerD.Text = "";
            txt_description.Text = "";
            txt_code_contact.Text = "";
            txt_telephonenumber.Text = "";
            txt_reminderDate.SelectedDateTime = DateTime.Now;

            txt_registerD.SelectedDateTime = DateTime.Now;
            txt_personcode_.Text = "";

        }
        private void btn_search_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_search.Text))
            {
                MessageBox.Show("لطفا فیلد مربوط به جست وجو را پر کنید");
            }
            else
            {
                using (UnitOfWork unit = new UnitOfWork())
                {
                    var id = int.Parse(txt_search.Text);
                    var main = unit.MainServices.GetMainById(id);

                    if (main != null)
                    {
                        //var namecustomer = unit.PersonRepository.GetNameCustomerById(main.CustomerId);
                        var nameperiority = unit.PriorityServices.GetNamePriorityByName(main.PriorityId);
                        var nameTitle = unit.TitleServices.GetNameTitleById(main.TitleId);
                        var registaritondate = main.DateRegistration;
                        //txt_code_contact.Visible = true;
                        //lbl_code_contact.Visible = true;
                        txt_code_contact.Text = main.Id.ToString();
                        //lbl_registerD.Visible = true;
                        //txt_registerD.Visible = true;
                        ComboCustomerName.Value = int.Parse(main.CustomerId.ToString());
                        //ComboCustomerName.Text = unit.PersonRepository.GetNameCustomerById(main.CustomerId);
                        ComboPriority.Text = nameperiority;
                        ComboPriority.Value = main.PriorityId;
                        ComboTitle.Text = nameTitle;
                        ComboTitle.Value = main.TitleId;
                        txt_registerD.Text = registaritondate;
                        txt_reminderDate.Text = main.ReminderDate;
                        txt_reminder_for_call.Checked = main.RemindersToCall.Value;
                        this.vazeiat = 1;
                        btn_new_status.Visible = true;
                        if (main.StatusId == 1)
                        {
                            radio_r.Checked = true;
                        }
                        else
                        {
                            radio_L.Checked = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("چنین کد تماسی یافت نشد");
                    }
                }
            }
        }
        private void txt_search_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btn_search_Click(sender, e);
            }
        }
        private void Frm_add_call_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.Control && e.KeyCode == Keys.S)
            {
                try
                {
                    saveToolStripButton_Click(sender, e);
                }
                catch (Exception)
                {
                    MessageBox.Show("مشکلی وجود دارد");
                }
            }

            else if (pasteToolStripButton.Visible == true && e.Control && e.KeyCode == Keys.T)
            {
                try
                {
                    pasteToolStripButton_Click(sender, e);
                }
                catch (Exception)
                {
                    MessageBox.Show("مشکلی وجود دارد");
                }
            }

            else if (e.Control && e.KeyCode == Keys.J && !string.IsNullOrEmpty(txt_search.Text))
            {
                try
                {
                    btn_search_Click(sender, e);
                }
                catch (Exception)
                {
                    MessageBox.Show("مشکلی وجود دارد");
                }
            }
        }

        private void ComboCustomerName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (sender is Janus.Windows.GridEX.EditControls.MultiColumnCombo)
            {
                if (e.KeyChar == 13)
                    Class_BasicOperation.isEnter(e.KeyChar);
                else if (!char.IsControl(e.KeyChar))
                {
                    ((Janus.Windows.GridEX.EditControls.MultiColumnCombo)sender).DroppedDown = true;
                    if (sender == ComboCustomerName)
                        Class_BasicOperation.FilterMultiColumns(sender, "PersonName", "PersonCode");
                }
            }
            else
            {
                if (e.KeyChar == 13)
                    Class_BasicOperation.isEnter(e.KeyChar);
            }
        }

        private void ComboCustomerName_Leave(object sender, EventArgs e)
        {
            Class_BasicOperation.MultiColumnsRemoveFilter(sender);
        }
        bool _BackSpace = false;

        private void txt_reminderDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Class_BasicOperation.isNotDigit(e.KeyChar))
                e.Handled = true;
            else
          if (e.KeyChar == 8)
                _BackSpace = true;
            else
                _BackSpace = false;
        }
        private void txt_reminderDate_TextChanged(object sender, EventArgs e)
        {
            if (!_BackSpace)
            {
                FarsiLibrary.Win.Controls.FADatePicker textBox = (FarsiLibrary.Win.Controls.FADatePicker)sender;
                if (textBox.Text.Length == 4)
                {
                    textBox.Text += "/";
                    textBox.SelectionStart = textBox.Text.Length;

                }
                else if (textBox.Text.Length == 7)
                {
                    textBox.Text += "/";
                    textBox.SelectionStart = textBox.Text.Length;
                }
            }
        }
    }
}

