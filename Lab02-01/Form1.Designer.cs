namespace Lab02_01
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt1 = new System.Windows.Forms.TextBox();
            this.txt2 = new System.Windows.Forms.TextBox();
            this.txt3 = new System.Windows.Forms.TextBox();
            this.btnCong = new System.Windows.Forms.Button();
            this.btnTru = new System.Windows.Forms.Button();
            this.btnNhan = new System.Windows.Forms.Button();
            this.btnChia = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(230, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Number 1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(230, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Number 2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(247, 293);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Answer";
            // 
            // txt1
            // 
            this.txt1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txt1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt1.Location = new System.Drawing.Point(304, 55);
            this.txt1.Name = "txt1";
            this.txt1.Size = new System.Drawing.Size(236, 22);
            this.txt1.TabIndex = 3;
            // 
            // txt2
            // 
            this.txt2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txt2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt2.Location = new System.Drawing.Point(304, 107);
            this.txt2.Name = "txt2";
            this.txt2.Size = new System.Drawing.Size(236, 22);
            this.txt2.TabIndex = 4;
            this.txt2.TextChanged += new System.EventHandler(this.txt2_TextChanged);
            // 
            // txt3
            // 
            this.txt3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt3.Location = new System.Drawing.Point(304, 287);
            this.txt3.Name = "txt3";
            this.txt3.Size = new System.Drawing.Size(236, 22);
            this.txt3.TabIndex = 5;
            // 
            // btnCong
            // 
            this.btnCong.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnCong.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCong.Location = new System.Drawing.Point(209, 177);
            this.btnCong.Name = "btnCong";
            this.btnCong.Size = new System.Drawing.Size(86, 48);
            this.btnCong.TabIndex = 6;
            this.btnCong.Text = "+";
            this.btnCong.UseVisualStyleBackColor = false;
            // 
            // btnTru
            // 
            this.btnTru.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnTru.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnTru.Location = new System.Drawing.Point(314, 177);
            this.btnTru.Name = "btnTru";
            this.btnTru.Size = new System.Drawing.Size(86, 48);
            this.btnTru.TabIndex = 7;
            this.btnTru.Text = "-";
            this.btnTru.UseVisualStyleBackColor = false;
            // 
            // btnNhan
            // 
            this.btnNhan.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnNhan.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnNhan.Location = new System.Drawing.Point(418, 177);
            this.btnNhan.Name = "btnNhan";
            this.btnNhan.Size = new System.Drawing.Size(86, 48);
            this.btnNhan.TabIndex = 8;
            this.btnNhan.Text = "x";
            this.btnNhan.UseVisualStyleBackColor = false;
            // 
            // btnChia
            // 
            this.btnChia.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnChia.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnChia.Location = new System.Drawing.Point(520, 177);
            this.btnChia.Name = "btnChia";
            this.btnChia.Size = new System.Drawing.Size(86, 48);
            this.btnChia.TabIndex = 9;
            this.btnChia.Text = "/";
            this.btnChia.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnChia);
            this.Controls.Add(this.btnNhan);
            this.Controls.Add(this.btnTru);
            this.Controls.Add(this.btnCong);
            this.Controls.Add(this.txt3);
            this.Controls.Add(this.txt2);
            this.Controls.Add(this.txt1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Lab02-01";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt1;
        private System.Windows.Forms.TextBox txt2;
        private System.Windows.Forms.TextBox txt3;
        private System.Windows.Forms.Button btnCong;
        private System.Windows.Forms.Button btnTru;
        private System.Windows.Forms.Button btnNhan;
        private System.Windows.Forms.Button btnChia;
    }
}

