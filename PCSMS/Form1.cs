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
    public partial class Form1 : Form
    {
        private string _username;
        private Int16 _compId;
        public Form1(string username,Int16 compId)
        {
            _username = username;
            _compId = compId;
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            #region Priority
            using (UnitOfWork unit = new UnitOfWork())
            {
               
                comboBox_priority.DataSource = unit.PriorityServices.GetPriority();
                comboBox_priority.DisplayMember = "PriorityName";
                comboBox_priority.ValueMember = "PriorityId";
            }
            #endregion
            #region Title
            using (UnitOfWork unit = new UnitOfWork())
            {
                comboBox_Title.DataSource = unit.TitleServices.GetTitles();
                comboBox_Title.DisplayMember = "TitleName";
                comboBox_Title.ValueMember = "TitleId";
            }

            #endregion
            #region Person
            using (UnitOfWork unit= new UnitOfWork())
            {
                List<GetPersonDropDownViewModel> vm = new List<GetPersonDropDownViewModel>();
                vm.Add(new GetPersonDropDownViewModel() { PersonId = "0", PersonName = "انتخاب کنید" });
                var viewmodelforpersonsname = unit.PersonRepository.GetPersonsForDropDown();
                vm.AddRange(viewmodelforpersonsname);
                comboBoxEx_NameCustomers.DataSource = vm;
                comboBoxEx_NameCustomers.DisplayMember = "PersonName";
                comboBoxEx_NameCustomers.ValueMember = "PersonId";
            }
            #endregion
        }

        private void calculator1_ValueChanged(object sender, DevComponents.Editors.ValueChangedEventArgs e)
        {

        }

        private void labelX1_Click(object sender, EventArgs e)
        {

        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Test");
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {

        }

        private void printToolStripButton_Click(object sender, EventArgs e)
        {

        }

        private  void btn_add_title_Click(object sender, EventArgs e)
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
            if (comboBoxEx_NameCustomers.SelectedIndex!=0)
            {
                using (UnitOfWork unit = new UnitOfWork())
                {
                    var id = int.Parse(comboBoxEx_NameCustomers.SelectedValue.ToString());
                    var person = unit.PersonRepository.GetPersonInfo(id);
                    txt_personcode_.Text = person.ColumnId.ToString();
                    txt_persontelephonenumber.Text = person.Column07;
                }
            }
        }

        private void labelX5_Click(object sender, EventArgs e)
        {

        }

        private void pasteToolStripButton_Click(object sender, EventArgs e)
        {
            var barrasy = txt_persontelephonenumber.Text;
            if (string.IsNullOrEmpty(barrasy))
            {
                MessageBox.Show("لطفا ابتدا یک مشتری را انتخاب کنید سپس اقدام به درج پیوست کنید");
            }
            else
            {
                frm_add_attachment frm_Add_Attachment = new frm_add_attachment();
                frm_Add_Attachment.telephonenumber = barrasy;
                frm_Add_Attachment.customerId = int.Parse(txt_personcode_.Text);
                frm_Add_Attachment.ShowDialog();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_personcode_.Text)||string.IsNullOrEmpty(comboBox_Title.SelectedValue.ToString()))
            {
                MessageBox.Show("لطفا ابتدا فیلد های مورد نیاز را وارد ثبت اقدام به ثبت نمایید ");
            }
            else
            {
                    Main main = new Main();
                    main.CustomerId = int.Parse(txt_personcode_.Text);
                    main.Description = txt_description.Text;
                    main.ReminderDate = DateTime.Parse(txt_reminderdate.Text);
                    var rtc = txt_reminder_for_call.Checked;
                    if (rtc)
                    {
                        main.RemindersToCall = true;
                    }
                    else
                    {
                        main.RemindersToCall = false;
                    }
                    main.DateRegistration = DateTime.Parse(txt_todaytime.Text);
                    main.TitleId = (byte)int.Parse(comboBox_Title.SelectedValue.ToString());
                    main.PriorityId = (byte)int.Parse(comboBox_priority.SelectedValue.ToString());
                    main.Telephonenumber = txt_persontelephonenumber.Text;
                    using (UnitOfWork unit = new UnitOfWork())
                    {
                        unit.MainServices.AddMain(main);
                        unit.Save();
                    }
              
            }
        }
    }
}
