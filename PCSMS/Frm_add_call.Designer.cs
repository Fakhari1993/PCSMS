
namespace PCSMS
{
    partial class Frm_add_call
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
            Janus.Windows.GridEX.GridEXLayout multiColumnCombo3_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_add_call));
            Janus.Windows.GridEX.GridEXLayout ComboPriority_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            Janus.Windows.GridEX.GridEXLayout ComboTitle_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            Janus.Windows.GridEX.GridEXLayout ComboCustomerName_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.uiPanelManager1 = new Janus.Windows.UI.Dock.UIPanelManager(this.components);
            this.uiPanel0 = new Janus.Windows.UI.Dock.UIPanel();
            this.uiPanel0Container = new Janus.Windows.UI.Dock.UIPanelInnerContainer();
            this.multiColumnCombo3 = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
            this.uiPanel1Container = new Janus.Windows.UI.Dock.UIPanelInnerContainer();
            this.txt_description = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.txt_reminderDate = new FarsiLibrary.Win.Controls.FADatePicker();
            this.txt_registerD = new FarsiLibrary.Win.Controls.FADatePicker();
            this.txt_reminder_for_call = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radio_r = new Janus.Windows.EditControls.UIRadioButton();
            this.radio_L = new Janus.Windows.EditControls.UIRadioButton();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.labelX8 = new DevComponents.DotNetBar.LabelX();
            this.ComboPriority = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.ComboTitle = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.ComboCustomerName = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
            this.lbl_registerD = new DevComponents.DotNetBar.LabelX();
            this.txt_telephonenumber = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.lbl_code_contact = new DevComponents.DotNetBar.LabelX();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.txt_code_contact = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.txt_personcode_ = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel3 = new System.Windows.Forms.ToolStripLabel();
            this.txt_search = new System.Windows.Forms.ToolStripTextBox();
            this.btn_search = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btn_save = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.pasteToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripSeparator();
            this.btn_new_status = new System.Windows.Forms.ToolStripButton();
            this.dataSet1 = new PCSMS.DataSet1();
            this.ribbonContextMenu1 = new Janus.Windows.Ribbon.RibbonContextMenu(this.components);
            this.tableAdapterManager = new PCSMS.DataSet1TableAdapters.TableAdapterManager();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanelManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanel0)).BeginInit();
            this.uiPanel0.SuspendLayout();
            this.uiPanel0Container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.multiColumnCombo3)).BeginInit();
            this.uiPanel1Container.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ComboPriority)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ComboTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ComboCustomerName)).BeginInit();
            this.toolStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // uiPanelManager1
            // 
            this.uiPanelManager1.ContainerControl = this;
            this.uiPanel0.Id = new System.Guid("27004e33-b32f-465f-95f9-d170e73bc409");
            this.uiPanelManager1.Panels.Add(this.uiPanel0);
            // 
            // Design Time Panel Info:
            // 
            this.uiPanelManager1.BeginPanelInfo();
            this.uiPanelManager1.AddDockPanelInfo(new System.Guid("27004e33-b32f-465f-95f9-d170e73bc409"), Janus.Windows.UI.Dock.PanelDockStyle.Fill, new System.Drawing.Size(738, 356), true);
            this.uiPanelManager1.AddFloatingPanelInfo(new System.Guid("27004e33-b32f-465f-95f9-d170e73bc409"), new System.Drawing.Point(453, 396), new System.Drawing.Size(200, 200), false);
            this.uiPanelManager1.EndPanelInfo();
            // 
            // uiPanel0
            // 
            this.uiPanel0.AllowResize = Janus.Windows.UI.InheritableBoolean.True;
            this.uiPanel0.BorderPanel = Janus.Windows.UI.InheritableBoolean.True;
            this.uiPanel0.BorderPanelColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.uiPanel0.CloseButtonVisible = Janus.Windows.UI.InheritableBoolean.False;
            this.uiPanel0.FloatingLocation = new System.Drawing.Point(453, 396);
            this.uiPanel0.InnerContainer = this.uiPanel0Container;
            this.uiPanel0.Location = new System.Drawing.Point(3, 3);
            this.uiPanel0.Name = "uiPanel0";
            this.uiPanel0.Size = new System.Drawing.Size(738, 356);
            this.uiPanel0.TabIndex = 55;
            // 
            // uiPanel0Container
            // 
            this.uiPanel0Container.Controls.Add(this.multiColumnCombo3);
            this.uiPanel0Container.Controls.Add(this.uiPanel1Container);
            this.uiPanel0Container.Controls.Add(this.toolStrip2);
            this.uiPanel0Container.Location = new System.Drawing.Point(1, 25);
            this.uiPanel0Container.Name = "uiPanel0Container";
            this.uiPanel0Container.Size = new System.Drawing.Size(736, 330);
            this.uiPanel0Container.TabIndex = 0;
            // 
            // multiColumnCombo3
            // 
            multiColumnCombo3_DesignTimeLayout.LayoutString = resources.GetString("multiColumnCombo3_DesignTimeLayout.LayoutString");
            this.multiColumnCombo3.DesignTimeLayout = multiColumnCombo3_DesignTimeLayout;
            this.multiColumnCombo3.Location = new System.Drawing.Point(-247, 204);
            this.multiColumnCombo3.Name = "multiColumnCombo3";
            this.multiColumnCombo3.SelectedIndex = -1;
            this.multiColumnCombo3.SelectedItem = null;
            this.multiColumnCombo3.Size = new System.Drawing.Size(100, 26);
            this.multiColumnCombo3.TabIndex = 34;
            this.multiColumnCombo3.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2010;
            // 
            // uiPanel1Container
            // 
            this.uiPanel1Container.Controls.Add(this.txt_description);
            this.uiPanel1Container.Controls.Add(this.labelX1);
            this.uiPanel1Container.Controls.Add(this.txt_reminderDate);
            this.uiPanel1Container.Controls.Add(this.txt_registerD);
            this.uiPanel1Container.Controls.Add(this.txt_reminder_for_call);
            this.uiPanel1Container.Controls.Add(this.groupBox1);
            this.uiPanel1Container.Controls.Add(this.labelX6);
            this.uiPanel1Container.Controls.Add(this.labelX8);
            this.uiPanel1Container.Controls.Add(this.ComboPriority);
            this.uiPanel1Container.Controls.Add(this.labelX3);
            this.uiPanel1Container.Controls.Add(this.ComboTitle);
            this.uiPanel1Container.Controls.Add(this.labelX2);
            this.uiPanel1Container.Controls.Add(this.ComboCustomerName);
            this.uiPanel1Container.Controls.Add(this.lbl_registerD);
            this.uiPanel1Container.Controls.Add(this.txt_telephonenumber);
            this.uiPanel1Container.Controls.Add(this.lbl_code_contact);
            this.uiPanel1Container.Controls.Add(this.labelX4);
            this.uiPanel1Container.Controls.Add(this.txt_code_contact);
            this.uiPanel1Container.Controls.Add(this.txt_personcode_);
            this.uiPanel1Container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPanel1Container.Location = new System.Drawing.Point(0, 27);
            this.uiPanel1Container.Name = "uiPanel1Container";
            this.uiPanel1Container.Size = new System.Drawing.Size(736, 303);
            this.uiPanel1Container.TabIndex = 31;
            // 
            // txt_description
            // 
            this.txt_description.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.txt_description.Border.Class = "TextBoxBorder";
            this.txt_description.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_description.Location = new System.Drawing.Point(90, 218);
            this.txt_description.Multiline = true;
            this.txt_description.Name = "txt_description";
            this.txt_description.Size = new System.Drawing.Size(541, 62);
            this.txt_description.TabIndex = 12;
            this.txt_description.WatermarkText = "توضیحات";
            this.txt_description.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ComboCustomerName_KeyPress);
            // 
            // labelX1
            // 
            this.labelX1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX1.Location = new System.Drawing.Point(636, 238);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(92, 24);
            this.labelX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX1.TabIndex = 1000;
            this.labelX1.Text = "شـــرح تماس";
            // 
            // txt_reminderDate
            // 
            this.txt_reminderDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_reminderDate.Enabled = false;
            this.txt_reminderDate.Location = new System.Drawing.Point(90, 84);
            this.txt_reminderDate.Multiline = true;
            this.txt_reminderDate.Name = "txt_reminderDate";
            this.txt_reminderDate.Readonly = true;
            this.txt_reminderDate.Size = new System.Drawing.Size(195, 22);
            this.txt_reminderDate.TabIndex = 6;
            this.txt_reminderDate.Theme = FarsiLibrary.Win.Enums.ThemeTypes.Office2007;
            this.txt_reminderDate.TextChanged += new System.EventHandler(this.txt_reminderDate_TextChanged);
            this.txt_reminderDate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_reminderDate_KeyPress);
            // 
            // txt_registerD
            // 
            this.txt_registerD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_registerD.Location = new System.Drawing.Point(91, 15);
            this.txt_registerD.Multiline = true;
            this.txt_registerD.Name = "txt_registerD";
            this.txt_registerD.Size = new System.Drawing.Size(194, 23);
            this.txt_registerD.TabIndex = 2;
            this.txt_registerD.Theme = FarsiLibrary.Win.Enums.ThemeTypes.Office2007;
            this.txt_registerD.TextChanged += new System.EventHandler(this.txt_reminderDate_TextChanged);
            this.txt_registerD.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_reminderDate_KeyPress);
            // 
            // txt_reminder_for_call
            // 
            this.txt_reminder_for_call.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.txt_reminder_for_call.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_reminder_for_call.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_reminder_for_call.Location = new System.Drawing.Point(291, 85);
            this.txt_reminder_for_call.Name = "txt_reminder_for_call";
            this.txt_reminder_for_call.Size = new System.Drawing.Size(73, 22);
            this.txt_reminder_for_call.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.txt_reminder_for_call.TabIndex = 5;
            this.txt_reminder_for_call.Text = "یاد آوری ";
            this.txt_reminder_for_call.CheckedChanged += new System.EventHandler(this.txt_reminder_for_call_CheckedChanged_1);
            this.txt_reminder_for_call.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ComboCustomerName_KeyPress);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.radio_r);
            this.groupBox1.Controls.Add(this.radio_L);
            this.groupBox1.Location = new System.Drawing.Point(89, 117);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(274, 76);
            this.groupBox1.TabIndex = 999;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "نوع مشتری";
            // 
            // radio_r
            // 
            this.radio_r.Checked = true;
            this.radio_r.Location = new System.Drawing.Point(190, 34);
            this.radio_r.Name = "radio_r";
            this.radio_r.Size = new System.Drawing.Size(70, 23);
            this.radio_r.TabIndex = 10;
            this.radio_r.TabStop = true;
            this.radio_r.Text = "با القوه";
            this.radio_r.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.radio_r.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ComboCustomerName_KeyPress);
            // 
            // radio_L
            // 
            this.radio_L.Location = new System.Drawing.Point(16, 34);
            this.radio_L.Name = "radio_L";
            this.radio_L.Size = new System.Drawing.Size(66, 23);
            this.radio_L.TabIndex = 11;
            this.radio_L.Text = "با الفعل";
            this.radio_L.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.radio_L.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ComboCustomerName_KeyPress);
            // 
            // labelX6
            // 
            this.labelX6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.labelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX6.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX6.Location = new System.Drawing.Point(641, 80);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(72, 26);
            this.labelX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX6.TabIndex = 9;
            this.labelX6.Text = "نام مشتری";
            // 
            // labelX8
            // 
            this.labelX8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.labelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX8.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX8.Location = new System.Drawing.Point(636, 45);
            this.labelX8.Name = "labelX8";
            this.labelX8.Size = new System.Drawing.Size(68, 26);
            this.labelX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX8.TabIndex = 9;
            this.labelX8.Text = "موضوع ";
            // 
            // ComboPriority
            // 
            this.ComboPriority.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            ComboPriority_DesignTimeLayout.LayoutString = resources.GetString("ComboPriority_DesignTimeLayout.LayoutString");
            this.ComboPriority.DesignTimeLayout = ComboPriority_DesignTimeLayout;
            this.ComboPriority.DisplayMember = "PriorityName";
            this.ComboPriority.Location = new System.Drawing.Point(399, 183);
            this.ComboPriority.Name = "ComboPriority";
            this.ComboPriority.SelectedIndex = -1;
            this.ComboPriority.SelectedItem = null;
            this.ComboPriority.Size = new System.Drawing.Size(232, 26);
            this.ComboPriority.TabIndex = 9;
            this.ComboPriority.ValueMember = "PriorityId";
            this.ComboPriority.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.ComboPriority.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ComboCustomerName_KeyPress);
            // 
            // labelX3
            // 
            this.labelX3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX3.Location = new System.Drawing.Point(636, 149);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(92, 26);
            this.labelX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX3.TabIndex = 14;
            this.labelX3.Text = "شماره تماس";
            // 
            // ComboTitle
            // 
            this.ComboTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            ComboTitle_DesignTimeLayout.LayoutString = resources.GetString("ComboTitle_DesignTimeLayout.LayoutString");
            this.ComboTitle.DesignTimeLayout = ComboTitle_DesignTimeLayout;
            this.ComboTitle.DisplayMember = "TitleName";
            this.ComboTitle.Location = new System.Drawing.Point(89, 48);
            this.ComboTitle.Name = "ComboTitle";
            this.ComboTitle.OfficeColorScheme = Janus.Windows.GridEX.OfficeColorScheme.Blue;
            this.ComboTitle.OfficeCustomColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.ComboTitle.SelectedIndex = -1;
            this.ComboTitle.SelectedItem = null;
            this.ComboTitle.Size = new System.Drawing.Size(541, 26);
            this.ComboTitle.TabIndex = 3;
            this.ComboTitle.ValueMember = "TitleId";
            this.ComboTitle.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.ComboTitle.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ComboCustomerName_KeyPress);
            // 
            // labelX2
            // 
            this.labelX2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX2.Location = new System.Drawing.Point(642, 187);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(49, 22);
            this.labelX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX2.TabIndex = 14;
            this.labelX2.Text = "اولویت ";
            // 
            // ComboCustomerName
            // 
            this.ComboCustomerName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            ComboCustomerName_DesignTimeLayout.LayoutString = resources.GetString("ComboCustomerName_DesignTimeLayout.LayoutString");
            this.ComboCustomerName.DesignTimeLayout = ComboCustomerName_DesignTimeLayout;
            this.ComboCustomerName.DisplayMember = "PersonName";
            this.ComboCustomerName.Location = new System.Drawing.Point(398, 80);
            this.ComboCustomerName.Name = "ComboCustomerName";
            this.ComboCustomerName.SelectedIndex = -1;
            this.ComboCustomerName.SelectedItem = null;
            this.ComboCustomerName.Size = new System.Drawing.Size(232, 26);
            this.ComboCustomerName.TabIndex = 4;
            this.ComboCustomerName.ValueMember = "PersonId";
            this.ComboCustomerName.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.ComboCustomerName.ValueChanged += new System.EventHandler(this.ComboCustomerName_ValueChanged_1);
            this.ComboCustomerName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ComboCustomerName_KeyPress);
            this.ComboCustomerName.Leave += new System.EventHandler(this.ComboCustomerName_Leave);
            // 
            // lbl_registerD
            // 
            this.lbl_registerD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.lbl_registerD.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_registerD.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_registerD.Location = new System.Drawing.Point(293, 13);
            this.lbl_registerD.Name = "lbl_registerD";
            this.lbl_registerD.Size = new System.Drawing.Size(59, 24);
            this.lbl_registerD.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.lbl_registerD.TabIndex = 14;
            this.lbl_registerD.Text = "تاریخ روز";
            // 
            // txt_telephonenumber
            // 
            this.txt_telephonenumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.txt_telephonenumber.Border.Class = "TextBoxBorder";
            this.txt_telephonenumber.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_telephonenumber.Enabled = false;
            this.txt_telephonenumber.Location = new System.Drawing.Point(399, 149);
            this.txt_telephonenumber.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txt_telephonenumber.Name = "txt_telephonenumber";
            this.txt_telephonenumber.Size = new System.Drawing.Size(232, 26);
            this.txt_telephonenumber.TabIndex = 8;
            this.txt_telephonenumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ComboCustomerName_KeyPress);
            // 
            // lbl_code_contact
            // 
            this.lbl_code_contact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.lbl_code_contact.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_code_contact.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_code_contact.Location = new System.Drawing.Point(636, 16);
            this.lbl_code_contact.Name = "lbl_code_contact";
            this.lbl_code_contact.Size = new System.Drawing.Size(72, 26);
            this.lbl_code_contact.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.lbl_code_contact.TabIndex = 15;
            this.lbl_code_contact.Text = "کد تماس";
            // 
            // labelX4
            // 
            this.labelX4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.labelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelX4.Location = new System.Drawing.Point(636, 114);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(80, 26);
            this.labelX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.Metro;
            this.labelX4.TabIndex = 15;
            this.labelX4.Text = "کد مشتری";
            // 
            // txt_code_contact
            // 
            this.txt_code_contact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.txt_code_contact.Border.Class = "TextBoxBorder";
            this.txt_code_contact.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_code_contact.Enabled = false;
            this.txt_code_contact.Location = new System.Drawing.Point(368, 16);
            this.txt_code_contact.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txt_code_contact.Name = "txt_code_contact";
            this.txt_code_contact.Size = new System.Drawing.Size(263, 26);
            this.txt_code_contact.TabIndex = 1;
            this.txt_code_contact.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ComboCustomerName_KeyPress);
            // 
            // txt_personcode_
            // 
            this.txt_personcode_.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // 
            // 
            this.txt_personcode_.Border.Class = "TextBoxBorder";
            this.txt_personcode_.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_personcode_.Enabled = false;
            this.txt_personcode_.Location = new System.Drawing.Point(399, 114);
            this.txt_personcode_.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txt_personcode_.Name = "txt_personcode_";
            this.txt_personcode_.Size = new System.Drawing.Size(232, 26);
            this.txt_personcode_.TabIndex = 7;
            this.txt_personcode_.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ComboCustomerName_KeyPress);
            // 
            // toolStrip2
            // 
            this.toolStrip2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("toolStrip2.BackgroundImage")));
            this.toolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.toolStrip2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel3,
            this.txt_search,
            this.btn_search,
            this.toolStripSeparator2,
            this.btn_save,
            this.toolStripSeparator1,
            this.pasteToolStripButton,
            this.toolStripButton1,
            this.btn_new_status});
            this.toolStrip2.Location = new System.Drawing.Point(0, 0);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(736, 27);
            this.toolStrip2.TabIndex = 33;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // toolStripLabel3
            // 
            this.toolStripLabel3.Name = "toolStripLabel3";
            this.toolStripLabel3.Size = new System.Drawing.Size(76, 24);
            this.toolStripLabel3.Text = "جست وجو";
            // 
            // txt_search
            // 
            this.txt_search.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(74, 27);
            this.txt_search.ToolTipText = "جست و جو براساس کد";
            this.txt_search.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_search_KeyPress_1);
            // 
            // btn_search
            // 
            this.btn_search.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btn_search.Image = ((System.Drawing.Image)(resources.GetObject("btn_search.Image")));
            this.btn_search.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(29, 24);
            this.btn_search.Text = "toolStripButton1";
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click_1);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // btn_save
            // 
            this.btn_save.Image = ((System.Drawing.Image)(resources.GetObject("btn_save.Image")));
            this.btn_save.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(67, 24);
            this.btn_save.Text = "ذخیره";
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // pasteToolStripButton
            // 
            this.pasteToolStripButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pasteToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("pasteToolStripButton.Image")));
            this.pasteToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pasteToolStripButton.Name = "pasteToolStripButton";
            this.pasteToolStripButton.Size = new System.Drawing.Size(77, 24);
            this.pasteToolStripButton.Text = "پیوست";
            this.pasteToolStripButton.Click += new System.EventHandler(this.pasteToolStripButton_Click_1);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(6, 27);
            // 
            // btn_new_status
            // 
            this.btn_new_status.Image = ((System.Drawing.Image)(resources.GetObject("btn_new_status.Image")));
            this.btn_new_status.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_new_status.Name = "btn_new_status";
            this.btn_new_status.Size = new System.Drawing.Size(62, 24);
            this.btn_new_status.Text = "جدید";
            this.btn_new_status.Click += new System.EventHandler(this.btn_new_status_Click_1);
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "DataSet1";
            this.dataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ribbonContextMenu1
            // 
            this.ribbonContextMenu1.Name = "ribbonContextMenu1";
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.PriorityTableAdapter = null;
            this.tableAdapterManager.TitleTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = PCSMS.DataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // Frm_add_call
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(744, 362);
            this.Controls.Add(this.uiPanel0);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Frm_add_call";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "تماس";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Frm_add_call_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Frm_add_call_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.uiPanelManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanel0)).EndInit();
            this.uiPanel0.ResumeLayout(false);
            this.uiPanel0Container.ResumeLayout(false);
            this.uiPanel0Container.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.multiColumnCombo3)).EndInit();
            this.uiPanel1Container.ResumeLayout(false);
            this.uiPanel1Container.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ComboPriority)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ComboTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ComboCustomerName)).EndInit();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.UI.Dock.UIPanelManager uiPanelManager1;
        private Janus.Windows.UI.Dock.UIPanel uiPanel0;
        private Janus.Windows.UI.Dock.UIPanelInnerContainer uiPanel0Container;
        private Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo3;
        private Janus.Windows.UI.Dock.UIPanelInnerContainer uiPanel1Container;
        private FarsiLibrary.Win.Controls.FADatePicker txt_reminderDate;
        private FarsiLibrary.Win.Controls.FADatePicker txt_registerD;
        private DevComponents.DotNetBar.Controls.TextBoxX txt_description;
        private DevComponents.DotNetBar.Controls.CheckBoxX txt_reminder_for_call;
        private System.Windows.Forms.GroupBox groupBox1;
        private Janus.Windows.EditControls.UIRadioButton radio_r;
        private Janus.Windows.EditControls.UIRadioButton radio_L;
        private DevComponents.DotNetBar.LabelX labelX6;
        private DevComponents.DotNetBar.LabelX labelX8;
        private Janus.Windows.GridEX.EditControls.MultiColumnCombo ComboPriority;
        private DevComponents.DotNetBar.LabelX labelX3;
        private Janus.Windows.GridEX.EditControls.MultiColumnCombo ComboTitle;
        private DevComponents.DotNetBar.LabelX labelX2;
        private Janus.Windows.GridEX.EditControls.MultiColumnCombo ComboCustomerName;
        private DevComponents.DotNetBar.LabelX lbl_registerD;
        private DevComponents.DotNetBar.Controls.TextBoxX txt_telephonenumber;
        private DevComponents.DotNetBar.LabelX labelX4;
        private DevComponents.DotNetBar.Controls.TextBoxX txt_personcode_;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripLabel toolStripLabel3;
        public System.Windows.Forms.ToolStripTextBox txt_search;
        public System.Windows.Forms.ToolStripButton btn_search;
        private System.Windows.Forms.ToolStripButton btn_save;
        private System.Windows.Forms.ToolStripButton pasteToolStripButton;
        private System.Windows.Forms.ToolStripButton btn_new_status;
        private Janus.Windows.Ribbon.RibbonContextMenu ribbonContextMenu1;
        private DataSet1 dataSet1;
        //private DataSet1TableAdapters.Table_045_PersonInfoTableAdapter table_045_PersonInfoTableAdapter;
        private DataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private DevComponents.DotNetBar.LabelX lbl_code_contact;
        private DevComponents.DotNetBar.Controls.TextBoxX txt_code_contact;
        private DevComponents.DotNetBar.LabelX labelX1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripButton1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    }
}