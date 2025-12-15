
namespace PCSMS
{
    partial class frm_listof_communication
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_listof_communication));
            Janus.Windows.GridEX.GridEXLayout ComminucationList_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.bt_Edit = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigator1 = new System.Windows.Forms.BindingNavigator(this.components);
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.txt_fromDate = new FarsiLibrary.Win.Controls.FADatePickerStrip();
            this.txt_toDate = new System.Windows.Forms.ToolStripLabel();
            this.txt_tod = new FarsiLibrary.Win.Controls.FADatePickerStrip();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.bt_Print = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripdelete = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripSeparator();
            this.sqlSelectCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlDataAdapter1 = new System.Data.SqlClient.SqlDataAdapter();
            this.ComminucationList = new Janus.Windows.GridEX.GridEX();
            this.uiPanelManager1 = new Janus.Windows.UI.Dock.UIPanelManager(this.components);
            this.uiPanel0 = new Janus.Windows.UI.Dock.UIPanel();
            this.uiPanel0Container = new Janus.Windows.UI.Dock.UIPanelInnerContainer();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).BeginInit();
            this.bindingNavigator1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ComminucationList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanelManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanel0)).BeginInit();
            this.uiPanel0.SuspendLayout();
            this.SuspendLayout();
            // 
            // bt_Edit
            // 
            this.bt_Edit.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.bt_Edit.Image = ((System.Drawing.Image)(resources.GetObject("bt_Edit.Image")));
            this.bt_Edit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bt_Edit.Name = "bt_Edit";
            this.bt_Edit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.bt_Edit.Size = new System.Drawing.Size(73, 28);
            this.bt_Edit.Text = "ویرایش";
            this.bt_Edit.ToolTipText = "Ctrl+E";
            this.bt_Edit.Click += new System.EventHandler(this.bt_Edit_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 31);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(122, 28);
            this.toolStripButton1.Text = "ارسال به اکسل";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // bindingNavigator1
            // 
            this.bindingNavigator1.AddNewItem = null;
            this.bindingNavigator1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bindingNavigator1.BackgroundImage")));
            this.bindingNavigator1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bindingNavigator1.CountItem = null;
            this.bindingNavigator1.DeleteItem = null;
            this.bindingNavigator1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bindingNavigator1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.bindingNavigator1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator4,
            this.toolStripLabel2,
            this.txt_fromDate,
            this.txt_toDate,
            this.txt_tod,
            this.toolStripButton3,
            this.toolStripSeparator3,
            this.toolStripButton1,
            this.toolStripSeparator1,
            this.bt_Edit,
            this.toolStripSeparator8,
            this.bt_Print,
            this.toolStripSeparator2,
            this.toolStripdelete,
            this.toolStripLabel1});
            this.bindingNavigator1.Location = new System.Drawing.Point(0, 0);
            this.bindingNavigator1.MoveFirstItem = null;
            this.bindingNavigator1.MoveLastItem = null;
            this.bindingNavigator1.MoveNextItem = null;
            this.bindingNavigator1.MovePreviousItem = null;
            this.bindingNavigator1.Name = "bindingNavigator1";
            this.bindingNavigator1.PositionItem = null;
            this.bindingNavigator1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.bindingNavigator1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.bindingNavigator1.Size = new System.Drawing.Size(896, 31);
            this.bindingNavigator1.TabIndex = 18;
            this.bindingNavigator1.Text = "bindingNavigator2";
            this.bindingNavigator1.RefreshItems += new System.EventHandler(this.bindingNavigator1_RefreshItems);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(0, 28);
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(47, 28);
            this.toolStripLabel2.Text = "از تاریخ";
            // 
            // txt_fromDate
            // 
            this.txt_fromDate.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.txt_fromDate.BackColor = System.Drawing.SystemColors.Window;
            this.txt_fromDate.Name = "txt_fromDate";
            this.txt_fromDate.Size = new System.Drawing.Size(150, 28);
            this.txt_fromDate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_fromDate_KeyPress);
            this.txt_fromDate.TextChanged += new System.EventHandler(this.txt_fromDate_TextChanged);
            // 
            // txt_toDate
            // 
            this.txt_toDate.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.txt_toDate.Name = "txt_toDate";
            this.txt_toDate.Size = new System.Drawing.Size(47, 28);
            this.txt_toDate.Text = "تا تاریخ";
            // 
            // txt_tod
            // 
            this.txt_tod.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.txt_tod.BackColor = System.Drawing.SystemColors.Window;
            this.txt_tod.Name = "txt_tod";
            this.txt_tod.Size = new System.Drawing.Size(150, 28);
            this.txt_tod.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_tod_KeyPress);
            this.txt_tod.TextChanged += new System.EventHandler(this.txt_tod_TextChanged);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(29, 28);
            this.toolStripButton3.Text = "toolStripButton3";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 31);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 31);
            // 
            // bt_Print
            // 
            this.bt_Print.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.bt_Print.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_Print.Image = ((System.Drawing.Image)(resources.GetObject("bt_Print.Image")));
            this.bt_Print.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bt_Print.Name = "bt_Print";
            this.bt_Print.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.bt_Print.Size = new System.Drawing.Size(56, 28);
            this.bt_Print.Text = "چاپ";
            this.bt_Print.ToolTipText = "Ctrl+P";
            this.bt_Print.Click += new System.EventHandler(this.bt_Print_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 31);
            // 
            // toolStripdelete
            // 
            this.toolStripdelete.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripdelete.Image = ((System.Drawing.Image)(resources.GetObject("toolStripdelete.Image")));
            this.toolStripdelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripdelete.Name = "toolStripdelete";
            this.toolStripdelete.Size = new System.Drawing.Size(61, 28);
            this.toolStripdelete.Text = "حذف";
            this.toolStripdelete.Click += new System.EventHandler(this.toolStripdelete_Click);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(6, 31);
            // 
            // sqlDataAdapter1
            // 
            this.sqlDataAdapter1.DeleteCommand = this.sqlDeleteCommand1;
            this.sqlDataAdapter1.InsertCommand = this.sqlInsertCommand1;
            this.sqlDataAdapter1.SelectCommand = this.sqlSelectCommand1;
            this.sqlDataAdapter1.UpdateCommand = this.sqlUpdateCommand1;
            // 
            // ComminucationList
            // 
            this.ComminucationList.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.ComminucationList.AllowRemoveColumns = Janus.Windows.GridEX.InheritableBoolean.True;
            this.ComminucationList.AlternatingColors = true;
            this.ComminucationList.BackColor = System.Drawing.Color.Lavender;
            this.ComminucationList.BlendColor = System.Drawing.Color.PaleTurquoise;
            this.ComminucationList.BuiltInTextsData = resources.GetString("ComminucationList.BuiltInTextsData");
            this.ComminucationList.ColumnAutoResize = true;
            ComminucationList_DesignTimeLayout.LayoutString = resources.GetString("ComminucationList_DesignTimeLayout.LayoutString");
            this.ComminucationList.DesignTimeLayout = ComminucationList_DesignTimeLayout;
            this.ComminucationList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ComminucationList.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.ComminucationList.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.ComminucationList.FilterRowFormatStyle.BackColor = System.Drawing.Color.Lavender;
            this.ComminucationList.FilterRowFormatStyle.BackColorGradient = System.Drawing.Color.LavenderBlush;
            this.ComminucationList.FilterRowFormatStyle.BackgroundGradientMode = Janus.Windows.GridEX.BackgroundGradientMode.Vertical;
            this.ComminucationList.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.ComminucationList.GridLineColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ComminucationList.GroupByBoxVisible = false;
            this.ComminucationList.Location = new System.Drawing.Point(3, 34);
            this.ComminucationList.Name = "ComminucationList";
            this.ComminucationList.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowPosition;
            this.ComminucationList.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.ComminucationList.Size = new System.Drawing.Size(890, 405);
            this.ComminucationList.TabIndex = 0;
            this.ComminucationList.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.ComminucationList.FormattingRow += new Janus.Windows.GridEX.RowLoadEventHandler(this.ComminucationList_FormattingRow);
            this.ComminucationList.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.ComminucationList_MouseDoubleClick);
            // 
            // uiPanelManager1
            // 
            this.uiPanelManager1.ContainerControl = this;
            this.uiPanel0.Id = new System.Guid("f68b7377-32dc-44be-ad42-199e80dca84f");
            this.uiPanelManager1.Panels.Add(this.uiPanel0);
            // 
            // Design Time Panel Info:
            // 
            this.uiPanelManager1.BeginPanelInfo();
            this.uiPanelManager1.AddDockPanelInfo(new System.Guid("f68b7377-32dc-44be-ad42-199e80dca84f"), Janus.Windows.UI.Dock.PanelDockStyle.Fill, new System.Drawing.Size(1411, 365), true);
            this.uiPanelManager1.AddFloatingPanelInfo(new System.Guid("f68b7377-32dc-44be-ad42-199e80dca84f"), new System.Drawing.Point(658, 448), new System.Drawing.Size(200, 200), false);
            this.uiPanelManager1.EndPanelInfo();
            // 
            // uiPanel0
            // 
            this.uiPanel0.Closed = true;
            this.uiPanel0.FloatingLocation = new System.Drawing.Point(658, 448);
            this.uiPanel0.InnerContainer = this.uiPanel0Container;
            this.uiPanel0.Location = new System.Drawing.Point(3, 34);
            this.uiPanel0.Name = "uiPanel0";
            this.uiPanel0.Size = new System.Drawing.Size(1411, 365);
            this.uiPanel0.TabIndex = 4;
            this.uiPanel0.Text = "فرم لیست ارتباطات";
            // 
            // uiPanel0Container
            // 
            this.uiPanel0Container.Location = new System.Drawing.Point(0, 0);
            this.uiPanel0Container.Name = "uiPanel0Container";
            this.uiPanel0Container.Size = new System.Drawing.Size(1411, 365);
            this.uiPanel0Container.TabIndex = 0;
            // 
            // frm_listof_communication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(896, 442);
            this.Controls.Add(this.ComminucationList);
            this.Controls.Add(this.uiPanel0);
            this.Controls.Add(this.bindingNavigator1);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.Name = "frm_listof_communication";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "لیست روزانه ارتباطات";
            this.TopMost = true;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_listof_communication_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frm_listof_communication_FormClosed);
            this.Load += new System.EventHandler(this.frm_listof_communication_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_listof_communication_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).EndInit();
            this.bindingNavigator1.ResumeLayout(false);
            this.bindingNavigator1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ComminucationList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanelManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiPanel0)).EndInit();
            this.uiPanel0.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.BindingNavigator bindingNavigator1;
        private System.Windows.Forms.ToolStripButton bt_Edit;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Data.SqlClient.SqlCommand sqlSelectCommand1;
        private System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        private System.Data.SqlClient.SqlDataAdapter sqlDataAdapter1;
        private System.Windows.Forms.ToolStripButton bt_Print;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripLabel txt_toDate;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private Janus.Windows.GridEX.GridEX ComminucationList;
        private Janus.Windows.UI.Dock.UIPanelManager uiPanelManager1;
        private Janus.Windows.UI.Dock.UIPanel uiPanel0;
        private Janus.Windows.UI.Dock.UIPanelInnerContainer uiPanel0Container;
        private FarsiLibrary.Win.Controls.FADatePickerStrip txt_fromDate;
        private System.Windows.Forms.ToolStripLabel toolStripSeparator4;
        private FarsiLibrary.Win.Controls.FADatePickerStrip txt_tod;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton toolStripdelete;
        private System.Windows.Forms.ToolStripSeparator toolStripLabel1;
    }
}