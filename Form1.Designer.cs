namespace Job_schedular
{
    partial class MainPage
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
            this.clickBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.homeGround = new System.Windows.Forms.PictureBox();
            this.pronum = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.homeGround)).BeginInit();
            this.SuspendLayout();
            // 
            // clickBtn
            // 
            this.clickBtn.Font = new System.Drawing.Font("Segoe Script", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clickBtn.Image = global::Job_schedular.Properties.Resources.Screenshot_2024_12_09_191331;
            this.clickBtn.Location = new System.Drawing.Point(56, 429);
            this.clickBtn.Name = "clickBtn";
            this.clickBtn.Size = new System.Drawing.Size(172, 58);
            this.clickBtn.TabIndex = 3;
            this.clickBtn.Text = "Next";
            this.clickBtn.UseVisualStyleBackColor = true;
            this.clickBtn.Click += new System.EventHandler(this.clickBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe Print", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.GhostWhite;
            this.label1.Image = global::Job_schedular.Properties.Resources.Screenshot_2024_12_09_191331;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(373, 40);
            this.label1.TabIndex = 1;
            this.label1.Text = "Enter the number of processes";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // homeGround
            // 
            this.homeGround.Image = global::Job_schedular.Properties.Resources.Screenshot_2024_12_09_185117;
            this.homeGround.Location = new System.Drawing.Point(0, 0);
            this.homeGround.Name = "homeGround";
            this.homeGround.Size = new System.Drawing.Size(622, 664);
            this.homeGround.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.homeGround.TabIndex = 0;
            this.homeGround.TabStop = false;
            // 
            // pronum
            // 
            this.pronum.BackColor = System.Drawing.Color.SkyBlue;
            this.pronum.Font = new System.Drawing.Font("Segoe Print", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pronum.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pronum.Location = new System.Drawing.Point(22, 104);
            this.pronum.Name = "pronum";
            this.pronum.Size = new System.Drawing.Size(229, 96);
            this.pronum.TabIndex = 4;
            this.pronum.Text = "";
            this.pronum.TextChanged += new System.EventHandler(this.pronum_TextChanged);
            // 
            // MainPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(623, 662);
            this.Controls.Add(this.pronum);
            this.Controls.Add(this.clickBtn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.homeGround);
            this.Name = "MainPage";
            this.Text = "MainPage";
            this.Load += new System.EventHandler(this.MainPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.homeGround)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox homeGround;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button clickBtn;
        private System.Windows.Forms.RichTextBox pronum;
    }
}

