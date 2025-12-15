
namespace PCSMS
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.comboBoxEx_NameCustomers = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.txt_description = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.txt_reminder_for_call = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.txt_todaytime = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.txt_reminderdate = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.labelX7 = new DevComponents.DotNetBar.LabelX();
            this.comboBox_priority = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.ribbonContextMenu1 = new Janus.Windows.Ribbon.RibbonContextMenu(this.components);
            this.comboBox_Title = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.labelX8 = new DevComponents.DotNetBar.LabelX();
            this.btn_add_title = new System.Windows.Forms.Button();
            this.btn_add_priority = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.txt_personcode_ = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.txt_persontelephonenumber = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.faDatePicker1 = new FarsiLibrary.Win.Controls.FADatePicker();
            this.newToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.openToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.saveToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.printToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.cutToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.copyToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.pasteToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.helpToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.faDatePickerStrip1 = new FarsiLibrary.Win.Controls.FADatePickerStrip();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            ((System.ComponentModel.ISupportInitialize)(this.txt_todaytime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_reminderdate)).BeginInit();
            this.toolStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBoxEx_NameCustomers
            // 
            this.comboBoxEx_NameCustomers.DisplayMember = "Text";
            this.comboBoxEx_NameCustomers.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxEx_NameCustomers.FormattingEnabled = true;
            this.comboBoxEx_NameCustomers.ItemHeight = 18;
            this.comboBoxEx_NameCustomers.Location = new System.Drawing.Point(182, 161);
            this.comboBoxEx_NameCustomers.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxEx_NameCustomers.Name = "comboBoxEx_NameCustomers";
            this.comboBoxEx_NameCustomers.Size = new System.Drawing.Size(594, 24);
            this.comboBoxEx_NameCustomers.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.comboBoxEx_NameCustomers.TabIndex = 2;
            this.comboBoxEx_NameCustomers.WatermarkText = "نام مشتری";
            this.comboBoxEx_NameCustomers.SelectedIndexChanged += new System.EventHandler(this.comboBoxEx_NameCustomers_SelectedIndexChanged);
            // 
            // txt_description
            // 
            // 
            // 
            // 
            this.txt_description.Border.Class = "TextBoxBorder";
            this.txt_description.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_description.Location = new System.Drawing.Point(182, 272);
            this.txt_description.Margin = new System.Windows.Forms.Padding(4);
            this.txt_description.Multiline = true;
            this.txt_description.Name = "txt_description";
            this.txt_description.Size = new System.Drawing.Size(595, 130);
            this.txt_description.TabIndex = 7;
            this.txt_description.WatermarkText = "توضیحات";
            // 
            // txt_reminder_for_call
            // 
            // 
            // 
            // 
            this.txt_reminder_for_call.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_reminder_for_call.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_reminder_for_call.Location = new System.Drawing.Point(783, 450);
            this.txt_reminder_for_call.Margin = new System.Windows.Forms.Padding(4);
            this.txt_reminder_for_call.Name = "txt_reminder_for_call";
            this.txt_reminder_for_call.Size = new System.Drawing.Size(187, 30);
            this.txt_reminder_for_call.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.txt_reminder_for_call.TabIndex = 8;
            this.txt_reminder_for_call.Text = "یاد آوری جهت تماس";
            // 
            // labelX1
            // 
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX1.Location = new System.Drawing.Point(407, 453);
            this.labelX1.Margin = new System.Windows.Forms.Padding(4);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(139, 30);
            this.labelX1.TabIndex = 9;
            this.labelX1.Text = "تاریخ یاد آوری.";
            this.labelX1.Click += new System.EventHandler(this.labelX1_Click);
            // 
            // txt_todaytime
            // 
            // 
            // 
            // 
            this.txt_todaytime.BackgroundStyle.Class = "DateTimeInputBackground";
            this.txt_todaytime.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_todaytime.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown;
            this.txt_todaytime.ButtonDropDown.Visible = true;
            this.txt_todaytime.IsPopupCalendarOpen = false;
            this.txt_todaytime.Location = new System.Drawing.Point(182, 88);
            this.txt_todaytime.Margin = new System.Windows.Forms.Padding(4);
            // 
            // 
            // 
            this.txt_todaytime.MonthCalendar.AnnuallyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.txt_todaytime.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_todaytime.MonthCalendar.CalendarDimensions = new System.Drawing.Size(1, 1);
            this.txt_todaytime.MonthCalendar.ClearButtonVisible = true;
            // 
            // 
            // 
            this.txt_todaytime.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
            this.txt_todaytime.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
            this.txt_todaytime.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.txt_todaytime.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.txt_todaytime.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
            this.txt_todaytime.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
            this.txt_todaytime.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_todaytime.MonthCalendar.DisplayMonth = new System.DateTime(2021, 4, 1, 0, 0, 0, 0);
            this.txt_todaytime.MonthCalendar.MarkedDates = new System.DateTime[0];
            this.txt_todaytime.MonthCalendar.MonthlyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.txt_todaytime.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.txt_todaytime.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
            this.txt_todaytime.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.txt_todaytime.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_todaytime.MonthCalendar.TodayButtonVisible = true;
            this.txt_todaytime.MonthCalendar.WeeklyMarkedDays = new System.DayOfWeek[0];
            this.txt_todaytime.Name = "txt_todaytime";
            this.txt_todaytime.Size = new System.Drawing.Size(595, 24);
            this.txt_todaytime.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.txt_todaytime.TabIndex = 11;
            // 
            // txt_reminderdate
            // 
            // 
            // 
            // 
            this.txt_reminderdate.BackgroundStyle.Class = "DateTimeInputBackground";
            this.txt_reminderdate.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_reminderdate.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown;
            this.txt_reminderdate.ButtonDropDown.Visible = true;
            this.txt_reminderdate.IsPopupCalendarOpen = false;
            this.txt_reminderdate.Location = new System.Drawing.Point(81, 453);
            this.txt_reminderdate.Margin = new System.Windows.Forms.Padding(4);
            // 
            // 
            // 
            this.txt_reminderdate.MonthCalendar.AnnuallyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.txt_reminderdate.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_reminderdate.MonthCalendar.CalendarDimensions = new System.Drawing.Size(1, 1);
            this.txt_reminderdate.MonthCalendar.ClearButtonVisible = true;
            // 
            // 
            // 
            this.txt_reminderdate.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
            this.txt_reminderdate.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
            this.txt_reminderdate.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
            this.txt_reminderdate.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.txt_reminderdate.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
            this.txt_reminderdate.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
            this.txt_reminderdate.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_reminderdate.MonthCalendar.DisplayMonth = new System.DateTime(2021, 4, 1, 0, 0, 0, 0);
            this.txt_reminderdate.MonthCalendar.MarkedDates = new System.DateTime[0];
            this.txt_reminderdate.MonthCalendar.MonthlyMarkedDates = new System.DateTime[0];
            // 
            // 
            // 
            this.txt_reminderdate.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.txt_reminderdate.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
            this.txt_reminderdate.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.txt_reminderdate.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_reminderdate.MonthCalendar.TodayButtonVisible = true;
            this.txt_reminderdate.MonthCalendar.WeeklyMarkedDays = new System.DayOfWeek[0];
            this.txt_reminderdate.Name = "txt_reminderdate";
            this.txt_reminderdate.Size = new System.Drawing.Size(318, 24);
            this.txt_reminderdate.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.txt_reminderdate.TabIndex = 11;
            // 
            // labelX3
            // 
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX3.Location = new System.Drawing.Point(783, 235);
            this.labelX3.Margin = new System.Windows.Forms.Padding(4);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(133, 30);
            this.labelX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX3.TabIndex = 14;
            this.labelX3.Text = "شماره تماس";
            // 
            // labelX4
            // 
            // 
            // 
            // 
            this.labelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX4.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX4.Location = new System.Drawing.Point(784, 199);
            this.labelX4.Margin = new System.Windows.Forms.Padding(4);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(120, 30);
            this.labelX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX4.TabIndex = 15;
            this.labelX4.Text = "کد مشتری";
            // 
            // labelX5
            // 
            // 
            // 
            // 
            this.labelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX5.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX5.Location = new System.Drawing.Point(783, 90);
            this.labelX5.Margin = new System.Windows.Forms.Padding(4);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(118, 30);
            this.labelX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX5.TabIndex = 16;
            this.labelX5.Text = "تاریخ روز";
            this.labelX5.Click += new System.EventHandler(this.labelX5_Click);
            // 
            // labelX6
            // 
            // 
            // 
            // 
            this.labelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX6.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX6.Location = new System.Drawing.Point(783, 166);
            this.labelX6.Margin = new System.Windows.Forms.Padding(4);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(121, 30);
            this.labelX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX6.TabIndex = 9;
            this.labelX6.Text = "نام مشتری";
            // 
            // labelX7
            // 
            // 
            // 
            // 
            this.labelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX7.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX7.Location = new System.Drawing.Point(802, 317);
            this.labelX7.Margin = new System.Windows.Forms.Padding(4);
            this.labelX7.Name = "labelX7";
            this.labelX7.Size = new System.Drawing.Size(99, 30);
            this.labelX7.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX7.TabIndex = 14;
            this.labelX7.Text = "توضیحات";
            // 
            // comboBox_priority
            // 
            this.comboBox_priority.DisplayMember = "Text";
            this.comboBox_priority.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBox_priority.FormattingEnabled = true;
            this.comboBox_priority.ItemHeight = 18;
            this.comboBox_priority.Location = new System.Drawing.Point(210, 547);
            this.comboBox_priority.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox_priority.Name = "comboBox_priority";
            this.comboBox_priority.Size = new System.Drawing.Size(594, 24);
            this.comboBox_priority.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.comboBox_priority.TabIndex = 2;
            this.comboBox_priority.WatermarkText = "اولویت";
            // 
            // labelX2
            // 
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX2.Location = new System.Drawing.Point(811, 546);
            this.labelX2.Margin = new System.Windows.Forms.Padding(4);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(58, 26);
            this.labelX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX2.TabIndex = 14;
            this.labelX2.Text = "اولویت ";
            // 
            // ribbonContextMenu1
            // 
            this.ribbonContextMenu1.Name = "ribbonContextMenu1";
            // 
            // comboBox_Title
            // 
            this.comboBox_Title.DisplayMember = "Text";
            this.comboBox_Title.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBox_Title.FormattingEnabled = true;
            this.comboBox_Title.ItemHeight = 18;
            this.comboBox_Title.Location = new System.Drawing.Point(182, 125);
            this.comboBox_Title.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox_Title.Name = "comboBox_Title";
            this.comboBox_Title.Size = new System.Drawing.Size(594, 24);
            this.comboBox_Title.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.comboBox_Title.TabIndex = 2;
            this.comboBox_Title.WatermarkText = "نام مشتری";
            // 
            // labelX8
            // 
            // 
            // 
            // 
            this.labelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX8.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX8.Location = new System.Drawing.Point(785, 128);
            this.labelX8.Margin = new System.Windows.Forms.Padding(4);
            this.labelX8.Name = "labelX8";
            this.labelX8.Size = new System.Drawing.Size(106, 30);
            this.labelX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX8.TabIndex = 9;
            this.labelX8.Text = "موضوغ ";
            // 
            // btn_add_title
            // 
            this.btn_add_title.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_add_title.Location = new System.Drawing.Point(95, 125);
            this.btn_add_title.Margin = new System.Windows.Forms.Padding(4);
            this.btn_add_title.Name = "btn_add_title";
            this.btn_add_title.Size = new System.Drawing.Size(79, 33);
            this.btn_add_title.TabIndex = 17;
            this.btn_add_title.Text = "افزودن";
            this.btn_add_title.UseVisualStyleBackColor = false;
            this.btn_add_title.Click += new System.EventHandler(this.btn_add_title_Click);
            // 
            // btn_add_priority
            // 
            this.btn_add_priority.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_add_priority.Location = new System.Drawing.Point(120, 543);
            this.btn_add_priority.Margin = new System.Windows.Forms.Padding(4);
            this.btn_add_priority.Name = "btn_add_priority";
            this.btn_add_priority.Size = new System.Drawing.Size(81, 38);
            this.btn_add_priority.TabIndex = 17;
            this.btn_add_priority.Text = "افزودن";
            this.btn_add_priority.UseVisualStyleBackColor = false;
            this.btn_add_priority.Click += new System.EventHandler(this.btn_add_priority_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Red;
            this.button3.Location = new System.Drawing.Point(657, 630);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(166, 68);
            this.button3.TabIndex = 17;
            this.button3.Text = "ثبت";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.SpringGreen;
            this.button4.Location = new System.Drawing.Point(252, 630);
            this.button4.Margin = new System.Windows.Forms.Padding(4);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(166, 68);
            this.button4.TabIndex = 17;
            this.button4.Text = "انصراف";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // txt_personcode_
            // 
            // 
            // 
            // 
            this.txt_personcode_.Border.Class = "TextBoxBorder";
            this.txt_personcode_.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_personcode_.Location = new System.Drawing.Point(182, 199);
            this.txt_personcode_.Name = "txt_personcode_";
            this.txt_personcode_.ReadOnly = true;
            this.txt_personcode_.Size = new System.Drawing.Size(594, 24);
            this.txt_personcode_.TabIndex = 21;
            // 
            // txt_persontelephonenumber
            // 
            // 
            // 
            // 
            this.txt_persontelephonenumber.Border.Class = "TextBoxBorder";
            this.txt_persontelephonenumber.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_persontelephonenumber.Location = new System.Drawing.Point(182, 238);
            this.txt_persontelephonenumber.Name = "txt_persontelephonenumber";
            this.txt_persontelephonenumber.ReadOnly = true;
            this.txt_persontelephonenumber.Size = new System.Drawing.Size(594, 24);
            this.txt_persontelephonenumber.TabIndex = 21;
            // 
            // faDatePicker1
            // 
            this.faDatePicker1.Location = new System.Drawing.Point(319, 45);
            this.faDatePicker1.Name = "faDatePicker1";
            this.faDatePicker1.Size = new System.Drawing.Size(227, 20);
            this.faDatePicker1.TabIndex = 22;
            // 
            // newToolStripButton
            // 
            this.newToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.newToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("newToolStripButton.Image")));
            this.newToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.newToolStripButton.Name = "newToolStripButton";
            this.newToolStripButton.Size = new System.Drawing.Size(24, 24);
            this.newToolStripButton.Text = "&New";
            // 
            // openToolStripButton
            // 
            this.openToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.openToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("openToolStripButton.Image")));
            this.openToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.openToolStripButton.Name = "openToolStripButton";
            this.openToolStripButton.Size = new System.Drawing.Size(24, 24);
            this.openToolStripButton.Text = "&Open";
            // 
            // saveToolStripButton
            // 
            this.saveToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.saveToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("saveToolStripButton.Image")));
            this.saveToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.saveToolStripButton.Name = "saveToolStripButton";
            this.saveToolStripButton.Size = new System.Drawing.Size(24, 24);
            this.saveToolStripButton.Text = "&Save";
            // 
            // printToolStripButton
            // 
            this.printToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.printToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("printToolStripButton.Image")));
            this.printToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.printToolStripButton.Name = "printToolStripButton";
            this.printToolStripButton.Size = new System.Drawing.Size(24, 24);
            this.printToolStripButton.Text = "&Print";
            // 
            // toolStripSeparator
            // 
            this.toolStripSeparator.Name = "toolStripSeparator";
            this.toolStripSeparator.Size = new System.Drawing.Size(6, 27);
            // 
            // cutToolStripButton
            // 
            this.cutToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cutToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("cutToolStripButton.Image")));
            this.cutToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cutToolStripButton.Name = "cutToolStripButton";
            this.cutToolStripButton.Size = new System.Drawing.Size(24, 24);
            this.cutToolStripButton.Text = "C&ut";
            // 
            // copyToolStripButton
            // 
            this.copyToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.copyToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("copyToolStripButton.Image")));
            this.copyToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.copyToolStripButton.Name = "copyToolStripButton";
            this.copyToolStripButton.Size = new System.Drawing.Size(24, 24);
            this.copyToolStripButton.Text = "&Copy";
            // 
            // pasteToolStripButton
            // 
            this.pasteToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pasteToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("pasteToolStripButton.Image")));
            this.pasteToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pasteToolStripButton.Name = "pasteToolStripButton";
            this.pasteToolStripButton.Size = new System.Drawing.Size(24, 24);
            this.pasteToolStripButton.Text = "&Paste";
            this.pasteToolStripButton.Click += new System.EventHandler(this.pasteToolStripButton_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // helpToolStripButton
            // 
            this.helpToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.helpToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("helpToolStripButton.Image")));
            this.helpToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.helpToolStripButton.Name = "helpToolStripButton";
            this.helpToolStripButton.Size = new System.Drawing.Size(24, 24);
            this.helpToolStripButton.Text = "He&lp";
            // 
            // faDatePickerStrip1
            // 
            this.faDatePickerStrip1.BackColor = System.Drawing.SystemColors.Window;
            this.faDatePickerStrip1.Name = "faDatePickerStrip1";
            this.faDatePickerStrip1.Size = new System.Drawing.Size(120, 24);
            // 
            // toolStrip2
            // 
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripButton,
            this.openToolStripButton,
            this.saveToolStripButton,
            this.printToolStripButton,
            this.toolStripSeparator,
            this.cutToolStripButton,
            this.copyToolStripButton,
            this.pasteToolStripButton,
            this.toolStripSeparator2,
            this.helpToolStripButton,
            this.faDatePickerStrip1});
            this.toolStrip2.Location = new System.Drawing.Point(0, 0);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(1100, 27);
            this.toolStrip2.TabIndex = 20;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1100, 748);
            this.Controls.Add(this.faDatePicker1);
            this.Controls.Add(this.txt_persontelephonenumber);
            this.Controls.Add(this.txt_personcode_);
            this.Controls.Add(this.toolStrip2);
            this.Controls.Add(this.btn_add_priority);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btn_add_title);
            this.Controls.Add(this.labelX5);
            this.Controls.Add(this.labelX4);
            this.Controls.Add(this.labelX7);
            this.Controls.Add(this.labelX2);
            this.Controls.Add(this.labelX3);
            this.Controls.Add(this.txt_reminderdate);
            this.Controls.Add(this.txt_todaytime);
            this.Controls.Add(this.labelX8);
            this.Controls.Add(this.labelX6);
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.txt_reminder_for_call);
            this.Controls.Add(this.txt_description);
            this.Controls.Add(this.comboBox_priority);
            this.Controls.Add(this.comboBox_Title);
            this.Controls.Add(this.comboBoxEx_NameCustomers);
            this.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txt_todaytime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_reminderdate)).EndInit();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxEx_NameCustomers;
        private DevComponents.DotNetBar.Controls.TextBoxX txt_description;
        private DevComponents.DotNetBar.Controls.CheckBoxX txt_reminder_for_call;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput txt_todaytime;
        private DevComponents.Editors.DateTimeAdv.DateTimeInput txt_reminderdate;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.LabelX labelX4;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.DotNetBar.LabelX labelX6;
        private DevComponents.DotNetBar.LabelX labelX7;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBox_priority;
        private DevComponents.DotNetBar.LabelX labelX2;
        private Janus.Windows.Ribbon.RibbonContextMenu ribbonContextMenu1;
        private DevComponents.DotNetBar.Controls.ComboBoxEx comboBox_Title;
        private DevComponents.DotNetBar.LabelX labelX8;
        private System.Windows.Forms.Button btn_add_title;
        private System.Windows.Forms.Button btn_add_priority;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private DevComponents.DotNetBar.Controls.TextBoxX txt_personcode_;
        private DevComponents.DotNetBar.Controls.TextBoxX txt_persontelephonenumber;
        private FarsiLibrary.Win.Controls.FADatePicker faDatePicker1;
        private System.Windows.Forms.ToolStripButton newToolStripButton;
        private System.Windows.Forms.ToolStripButton openToolStripButton;
        private System.Windows.Forms.ToolStripButton saveToolStripButton;
        private System.Windows.Forms.ToolStripButton printToolStripButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
        private System.Windows.Forms.ToolStripButton cutToolStripButton;
        private System.Windows.Forms.ToolStripButton copyToolStripButton;
        private System.Windows.Forms.ToolStripButton pasteToolStripButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton helpToolStripButton;
        private FarsiLibrary.Win.Controls.FADatePickerStrip faDatePickerStrip1;
        private System.Windows.Forms.ToolStrip toolStrip2;
    }
}

