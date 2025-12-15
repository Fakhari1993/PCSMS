
namespace PCSMS
{
    partial class frm_add_attachment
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
            this.button1 = new System.Windows.Forms.Button();
            this.txt_attachtitle = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.text_attach_filename = new System.Windows.Forms.TextBox();
            this.btn_file = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(128, 103);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(240, 32);
            this.button1.TabIndex = 6;
            this.button1.Text = "ثبت";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt_attachtitle
            // 
            this.txt_attachtitle.BackColor = System.Drawing.Color.Silver;
            this.txt_attachtitle.Location = new System.Drawing.Point(128, 27);
            this.txt_attachtitle.Multiline = true;
            this.txt_attachtitle.Name = "txt_attachtitle";
            this.txt_attachtitle.Size = new System.Drawing.Size(240, 32);
            this.txt_attachtitle.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(374, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 14);
            this.label1.TabIndex = 4;
            this.label1.Text = "عنوان";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(374, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 14);
            this.label2.TabIndex = 4;
            this.label2.Text = "فایل";
            // 
            // text_attach_filename
            // 
            this.text_attach_filename.BackColor = System.Drawing.Color.Silver;
            this.text_attach_filename.Location = new System.Drawing.Point(128, 65);
            this.text_attach_filename.Multiline = true;
            this.text_attach_filename.Name = "text_attach_filename";
            this.text_attach_filename.ReadOnly = true;
            this.text_attach_filename.Size = new System.Drawing.Size(240, 32);
            this.text_attach_filename.TabIndex = 5;
            // 
            // btn_file
            // 
            this.btn_file.Location = new System.Drawing.Point(42, 65);
            this.btn_file.Name = "btn_file";
            this.btn_file.Size = new System.Drawing.Size(80, 30);
            this.btn_file.TabIndex = 6;
            this.btn_file.Text = "فایل";
            this.btn_file.UseVisualStyleBackColor = false;
            this.btn_file.Click += new System.EventHandler(this.button2_Click);
            // 
            // frm_add_attachment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(418, 149);
            this.Controls.Add(this.btn_file);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.text_attach_filename);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_attachtitle);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.Name = "frm_add_attachment";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "frm_add_attachment";
            this.Load += new System.EventHandler(this.frm_add_attachment_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txt_attachtitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox text_attach_filename;
        private System.Windows.Forms.Button btn_file;
    }
}