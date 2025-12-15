
namespace PCSMS
{
    partial class Frm_Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Main));
            this.bt_BaseInfo_GarantyType = new DevComponents.DotNetBar.ButtonItem();
            this.ribbonControl1 = new DevComponents.DotNetBar.RibbonControl();
            this.ribbonPanel1 = new DevComponents.DotNetBar.RibbonPanel();
            this.ribbonBar1 = new DevComponents.DotNetBar.RibbonBar();
            this.bt_BaseInfo_ContractType = new DevComponents.DotNetBar.ButtonItem();
            this.bt_BaseInfo_StatusType = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItem1 = new DevComponents.DotNetBar.ButtonItem();
            this.btn_title = new DevComponents.DotNetBar.ButtonItem();
            this.buttonItem2 = new DevComponents.DotNetBar.ButtonItem();
            this.ribbonTabItem1 = new DevComponents.DotNetBar.RibbonTabItem();
            this.bt_Exit = new DevComponents.DotNetBar.ButtonItem();
            this.SettingTab = new DevComponents.DotNetBar.RibbonTabItemGroup();
            this.tabStrip1 = new DevComponents.DotNetBar.TabStrip();
            this.bar1 = new DevComponents.DotNetBar.Bar();
            this.colorPickerDropDown1 = new DevComponents.DotNetBar.ColorPickerDropDown();
            this.lbl_Today = new DevComponents.DotNetBar.LabelItem();
            this.lbl_User = new DevComponents.DotNetBar.LabelItem();
            this.lbl_Org = new DevComponents.DotNetBar.LabelItem();
            this.lbl_Year = new DevComponents.DotNetBar.LabelItem();
            this.labelItem1 = new DevComponents.DotNetBar.LabelItem();
            this.styleManager1 = new DevComponents.DotNetBar.StyleManager(this.components);
            this.ribbonControl1.SuspendLayout();
            this.ribbonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bar1)).BeginInit();
            this.SuspendLayout();
            // 
            // bt_BaseInfo_GarantyType
            // 
            this.bt_BaseInfo_GarantyType.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.bt_BaseInfo_GarantyType.Image = ((System.Drawing.Image)(resources.GetObject("bt_BaseInfo_GarantyType.Image")));
            this.bt_BaseInfo_GarantyType.ImageFixedSize = new System.Drawing.Size(32, 32);
            this.bt_BaseInfo_GarantyType.ImagePaddingHorizontal = 20;
            this.bt_BaseInfo_GarantyType.ImagePaddingVertical = 10;
            this.bt_BaseInfo_GarantyType.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.bt_BaseInfo_GarantyType.Name = "bt_BaseInfo_GarantyType";
            this.bt_BaseInfo_GarantyType.SubItemsExpandWidth = 14;
            this.bt_BaseInfo_GarantyType.Text = "نوع ضمانت";
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.ribbonControl1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ribbonControl1.CanCustomize = false;
            this.ribbonControl1.CaptionFont = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ribbonControl1.CaptionVisible = true;
            this.ribbonControl1.Controls.Add(this.ribbonPanel1);
            this.ribbonControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.ribbonControl1.ForeColor = System.Drawing.Color.Black;
            this.ribbonControl1.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.ribbonTabItem1,
            this.bt_Exit});
            this.ribbonControl1.KeyTipsFont = new System.Drawing.Font("Tahoma", 7F);
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.Padding = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.ribbonControl1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ribbonControl1.Size = new System.Drawing.Size(1068, 186);
            this.ribbonControl1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.ribbonControl1.SystemText.MaximizeRibbonText = "&Maximize the Ribbon";
            this.ribbonControl1.SystemText.MinimizeRibbonText = "Mi&nimize the Ribbon";
            this.ribbonControl1.SystemText.QatAddItemText = "&Add to Quick Access Toolbar";
            this.ribbonControl1.SystemText.QatCustomizeMenuLabel = "<b>Customize Quick Access Toolbar</b>";
            this.ribbonControl1.SystemText.QatCustomizeText = "&Customize Quick Access Toolbar...";
            this.ribbonControl1.SystemText.QatDialogAddButton = "&Add >>";
            this.ribbonControl1.SystemText.QatDialogCancelButton = "Cancel";
            this.ribbonControl1.SystemText.QatDialogCaption = "Customize Quick Access Toolbar";
            this.ribbonControl1.SystemText.QatDialogCategoriesLabel = "&Choose commands from:";
            this.ribbonControl1.SystemText.QatDialogOkButton = "OK";
            this.ribbonControl1.SystemText.QatDialogPlacementCheckbox = "&Place Quick Access Toolbar below the Ribbon";
            this.ribbonControl1.SystemText.QatDialogRemoveButton = "&Remove";
            this.ribbonControl1.SystemText.QatPlaceAboveRibbonText = "&Place Quick Access Toolbar above the Ribbon";
            this.ribbonControl1.SystemText.QatPlaceBelowRibbonText = "&Place Quick Access Toolbar below the Ribbon";
            this.ribbonControl1.SystemText.QatRemoveItemText = "&Remove from Quick Access Toolbar";
            this.ribbonControl1.TabGroupHeight = 15;
            this.ribbonControl1.TabGroups.AddRange(new DevComponents.DotNetBar.RibbonTabItemGroup[] {
            this.SettingTab});
            this.ribbonControl1.TabGroupsVisible = true;
            this.ribbonControl1.TabIndex = 10;
            // 
            // ribbonPanel1
            // 
            this.ribbonPanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.ribbonPanel1.Controls.Add(this.ribbonBar1);
            this.ribbonPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ribbonPanel1.Location = new System.Drawing.Point(0, 61);
            this.ribbonPanel1.Name = "ribbonPanel1";
            this.ribbonPanel1.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.ribbonPanel1.Size = new System.Drawing.Size(1068, 123);
            // 
            // 
            // 
            this.ribbonPanel1.Style.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.ribbonPanel1.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.ribbonPanel1.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ribbonPanel1.TabIndex = 1;
            // 
            // ribbonBar1
            // 
            this.ribbonBar1.AutoOverflowEnabled = true;
            // 
            // 
            // 
            this.ribbonBar1.BackgroundMouseOverStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.ribbonBar1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ribbonBar1.ContainerControlProcessDialogKey = true;
            this.ribbonBar1.Dock = System.Windows.Forms.DockStyle.Right;
            this.ribbonBar1.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.bt_BaseInfo_ContractType,
            this.bt_BaseInfo_StatusType,
            this.buttonItem1,
            this.btn_title,
            this.buttonItem2});
            this.ribbonBar1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F";
            this.ribbonBar1.Location = new System.Drawing.Point(661, 0);
            this.ribbonBar1.Name = "ribbonBar1";
            this.ribbonBar1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ribbonBar1.Size = new System.Drawing.Size(404, 120);
            this.ribbonBar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.ribbonBar1.TabIndex = 0;
            this.ribbonBar1.Text = "اطلاعات پایه";
            // 
            // 
            // 
            this.ribbonBar1.TitleStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.ribbonBar1.TitleStyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // bt_BaseInfo_ContractType
            // 
            this.bt_BaseInfo_ContractType.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.bt_BaseInfo_ContractType.Image = ((System.Drawing.Image)(resources.GetObject("bt_BaseInfo_ContractType.Image")));
            this.bt_BaseInfo_ContractType.ImageFixedSize = new System.Drawing.Size(32, 32);
            this.bt_BaseInfo_ContractType.ImagePaddingHorizontal = 20;
            this.bt_BaseInfo_ContractType.ImagePaddingVertical = 10;
            this.bt_BaseInfo_ContractType.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.bt_BaseInfo_ContractType.Name = "bt_BaseInfo_ContractType";
            this.bt_BaseInfo_ContractType.SubItemsExpandWidth = 14;
            this.bt_BaseInfo_ContractType.Text = "لیست ارتباطات مشتریان";
            this.bt_BaseInfo_ContractType.Click += new System.EventHandler(this.bt_BaseInfo_ContractType_Click);
            // 
            // bt_BaseInfo_StatusType
            // 
            this.bt_BaseInfo_StatusType.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.bt_BaseInfo_StatusType.Image = ((System.Drawing.Image)(resources.GetObject("bt_BaseInfo_StatusType.Image")));
            this.bt_BaseInfo_StatusType.ImageFixedSize = new System.Drawing.Size(32, 32);
            this.bt_BaseInfo_StatusType.ImagePaddingHorizontal = 20;
            this.bt_BaseInfo_StatusType.ImagePaddingVertical = 10;
            this.bt_BaseInfo_StatusType.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.bt_BaseInfo_StatusType.Name = "bt_BaseInfo_StatusType";
            this.bt_BaseInfo_StatusType.SubItemsExpandWidth = 14;
            this.bt_BaseInfo_StatusType.Text = "ثبت تماس جدید";
            this.bt_BaseInfo_StatusType.Click += new System.EventHandler(this.bt_BaseInfo_StatusType_Click);
            // 
            // buttonItem1
            // 
            this.buttonItem1.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItem1.Image = ((System.Drawing.Image)(resources.GetObject("buttonItem1.Image")));
            this.buttonItem1.ImageFixedSize = new System.Drawing.Size(32, 32);
            this.buttonItem1.ImagePaddingHorizontal = 20;
            this.buttonItem1.ImagePaddingVertical = 10;
            this.buttonItem1.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.buttonItem1.Name = "buttonItem1";
            this.buttonItem1.SubItemsExpandWidth = 14;
            this.buttonItem1.Text = "لیست روزانه ارتباطات";
            this.buttonItem1.Click += new System.EventHandler(this.buttonItem1_Click);
            // 
            // btn_title
            // 
            this.btn_title.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.btn_title.Image = ((System.Drawing.Image)(resources.GetObject("btn_title.Image")));
            this.btn_title.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.btn_title.Name = "btn_title";
            this.btn_title.SubItemsExpandWidth = 14;
            this.btn_title.Text = "موضوعات";
            this.btn_title.Click += new System.EventHandler(this.btn_title_Click);
            // 
            // buttonItem2
            // 
            this.buttonItem2.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItem2.Image = ((System.Drawing.Image)(resources.GetObject("buttonItem2.Image")));
            this.buttonItem2.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top;
            this.buttonItem2.Name = "buttonItem2";
            this.buttonItem2.SubItemsExpandWidth = 14;
            this.buttonItem2.Text = "اولویت ها";
            this.buttonItem2.Click += new System.EventHandler(this.buttonItem2_Click);
            // 
            // ribbonTabItem1
            // 
            this.ribbonTabItem1.Checked = true;
            this.ribbonTabItem1.Name = "ribbonTabItem1";
            this.ribbonTabItem1.Panel = this.ribbonPanel1;
            this.ribbonTabItem1.Text = "اطلاعات پایه";
            // 
            // bt_Exit
            // 
            this.bt_Exit.Name = "bt_Exit";
            this.bt_Exit.Text = "خروج";
            this.bt_Exit.Click += new System.EventHandler(this.bt_Exit_Click);
            // 
            // SettingTab
            // 
            this.SettingTab.Color = DevComponents.DotNetBar.eRibbonTabGroupColor.Magenta;
            this.SettingTab.Name = "SettingTab";
            // 
            // 
            // 
            this.SettingTab.Style.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(109)))), ((int)(((byte)(148)))));
            this.SettingTab.Style.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(72)))), ((int)(((byte)(123)))));
            this.SettingTab.Style.BackColorGradientAngle = 90;
            this.SettingTab.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.SettingTab.Style.BorderBottomWidth = 1;
            this.SettingTab.Style.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(58)))), ((int)(((byte)(59)))));
            this.SettingTab.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.SettingTab.Style.BorderLeftWidth = 1;
            this.SettingTab.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.SettingTab.Style.BorderRightWidth = 1;
            this.SettingTab.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.SettingTab.Style.BorderTopWidth = 1;
            this.SettingTab.Style.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.SettingTab.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.SettingTab.Style.TextColor = System.Drawing.Color.White;
            this.SettingTab.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            this.SettingTab.Style.TextShadowColor = System.Drawing.Color.Black;
            this.SettingTab.Style.TextShadowOffset = new System.Drawing.Point(1, 1);
            // 
            // tabStrip1
            // 
            this.tabStrip1.AutoSelectAttachedControl = true;
            this.tabStrip1.CanReorderTabs = true;
            this.tabStrip1.CloseButtonOnTabsVisible = true;
            this.tabStrip1.CloseButtonVisible = false;
            this.tabStrip1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabStrip1.Location = new System.Drawing.Point(0, 186);
            this.tabStrip1.MdiForm = this;
            this.tabStrip1.MdiTabbedDocuments = true;
            this.tabStrip1.Name = "tabStrip1";
            this.tabStrip1.SelectedTab = null;
            this.tabStrip1.SelectedTabFont = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabStrip1.Size = new System.Drawing.Size(1068, 29);
            this.tabStrip1.Style = DevComponents.DotNetBar.eTabStripStyle.Office2007Document;
            this.tabStrip1.TabAlignment = DevComponents.DotNetBar.eTabStripAlignment.Top;
            this.tabStrip1.TabIndex = 53;
            this.tabStrip1.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.MultilineNoNavigationBox;
            this.tabStrip1.Text = "tabStrip1";
            // 
            // bar1
            // 
            this.bar1.AntiAlias = true;
            this.bar1.BarType = DevComponents.DotNetBar.eBarType.StatusBar;
            this.bar1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bar1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bar1.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.colorPickerDropDown1,
            this.lbl_Today,
            this.lbl_User,
            this.lbl_Org,
            this.lbl_Year,
            this.labelItem1});
            this.bar1.Location = new System.Drawing.Point(0, 629);
            this.bar1.Name = "bar1";
            this.bar1.Size = new System.Drawing.Size(1068, 29);
            this.bar1.Stretch = true;
            this.bar1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bar1.TabIndex = 55;
            this.bar1.TabStop = false;
            this.bar1.Text = "bar1";
            // 
            // colorPickerDropDown1
            // 
            this.colorPickerDropDown1.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.colorPickerDropDown1.ForeColor = System.Drawing.Color.Black;
            this.colorPickerDropDown1.Name = "colorPickerDropDown1";
            this.colorPickerDropDown1.Text = "انتخاب رنگ زمینه";
            this.colorPickerDropDown1.SelectedColorChanged += new System.EventHandler(this.colorPickerDropDown1_SelectedColorChanged);
            // 
            // lbl_Today
            // 
            this.lbl_Today.BorderSide = DevComponents.DotNetBar.eBorderSide.Left;
            this.lbl_Today.BorderType = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.lbl_Today.ForeColor = System.Drawing.Color.White;
            this.lbl_Today.Icon = ((System.Drawing.Icon)(resources.GetObject("lbl_Today.Icon")));
            this.lbl_Today.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
            this.lbl_Today.Name = "lbl_Today";
            // 
            // lbl_User
            // 
            this.lbl_User.BorderSide = DevComponents.DotNetBar.eBorderSide.Left;
            this.lbl_User.BorderType = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.lbl_User.ForeColor = System.Drawing.Color.White;
            this.lbl_User.Icon = ((System.Drawing.Icon)(resources.GetObject("lbl_User.Icon")));
            this.lbl_User.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
            this.lbl_User.Name = "lbl_User";
            // 
            // lbl_Org
            // 
            this.lbl_Org.BorderSide = DevComponents.DotNetBar.eBorderSide.Left;
            this.lbl_Org.BorderType = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.lbl_Org.ForeColor = System.Drawing.Color.White;
            this.lbl_Org.Icon = ((System.Drawing.Icon)(resources.GetObject("lbl_Org.Icon")));
            this.lbl_Org.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
            this.lbl_Org.Name = "lbl_Org";
            // 
            // lbl_Year
            // 
            this.lbl_Year.BorderSide = DevComponents.DotNetBar.eBorderSide.Left;
            this.lbl_Year.BorderType = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.lbl_Year.ForeColor = System.Drawing.Color.White;
            this.lbl_Year.Icon = ((System.Drawing.Icon)(resources.GetObject("lbl_Year.Icon")));
            this.lbl_Year.ImagePosition = DevComponents.DotNetBar.eImagePosition.Right;
            this.lbl_Year.Name = "lbl_Year";
            // 
            // labelItem1
            // 
            this.labelItem1.Name = "labelItem1";
            this.labelItem1.Text = "Last update:1395/09/01";
            this.labelItem1.TextAlignment = System.Drawing.StringAlignment.Center;
            this.labelItem1.Width = 500;
            this.labelItem1.WordWrap = true;
            this.labelItem1.Click += new System.EventHandler(this.labelItem1_Click);
            // 
            // styleManager1
            // 
            this.styleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Office2007Blue;
            this.styleManager1.MetroColorParameters = new DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.White, System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(87)))), ((int)(((byte)(154))))));
            // 
            // FormMainOri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1068, 658);
            this.Controls.Add(this.bar1);
            this.Controls.Add(this.tabStrip1);
            this.Controls.Add(this.ribbonControl1);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IsMdiContainer = true;
            this.Name = "FormMainOri";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "سیستم مدیریت فرآیند خدمات";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMainOri_FormClosing);
            this.Load += new System.EventHandler(this.FormMainOri_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormMainOri_KeyDown);
            this.ribbonControl1.ResumeLayout(false);
            this.ribbonControl1.PerformLayout();
            this.ribbonPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bar1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.ButtonItem bt_BaseInfo_GarantyType;
        public DevComponents.DotNetBar.RibbonControl ribbonControl1;
        private DevComponents.DotNetBar.RibbonPanel ribbonPanel1;
        private DevComponents.DotNetBar.RibbonBar ribbonBar1;
        private DevComponents.DotNetBar.ButtonItem bt_BaseInfo_ContractType;
        private DevComponents.DotNetBar.ButtonItem bt_BaseInfo_StatusType;
        private DevComponents.DotNetBar.ButtonItem buttonItem1;
        private DevComponents.DotNetBar.RibbonTabItem ribbonTabItem1;
        private DevComponents.DotNetBar.ButtonItem bt_Exit;
        private DevComponents.DotNetBar.RibbonTabItemGroup SettingTab;
        private DevComponents.DotNetBar.TabStrip tabStrip1;
        public DevComponents.DotNetBar.Bar bar1;
        private DevComponents.DotNetBar.ColorPickerDropDown colorPickerDropDown1;
        private DevComponents.DotNetBar.LabelItem lbl_Today;
        private DevComponents.DotNetBar.LabelItem lbl_User;
        private DevComponents.DotNetBar.LabelItem lbl_Org;
        private DevComponents.DotNetBar.LabelItem lbl_Year;
        private DevComponents.DotNetBar.LabelItem labelItem1;
        private DevComponents.DotNetBar.StyleManager styleManager1;
        private DevComponents.DotNetBar.ButtonItem buttonItem2;
        private DevComponents.DotNetBar.ButtonItem btn_title;
    }
}