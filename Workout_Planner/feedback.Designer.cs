namespace Workout_Planner
{
    partial class feedback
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(feedback));
            this.textFB = new System.Windows.Forms.TextBox();
            this.btnB = new System.Windows.Forms.Button();
            this.btnsub = new System.Windows.Forms.Button();
            this.lbl1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textFB
            // 
            this.textFB.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.textFB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textFB.Location = new System.Drawing.Point(184, 105);
            this.textFB.Multiline = true;
            this.textFB.Name = "textFB";
            this.textFB.Size = new System.Drawing.Size(471, 182);
            this.textFB.TabIndex = 0;
            this.textFB.TextChanged += new System.EventHandler(this.textFB_TextChanged);
            // 
            // btnB
            // 
            this.btnB.BackColor = System.Drawing.Color.Gray;
            this.btnB.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnB.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnB.Location = new System.Drawing.Point(568, 320);
            this.btnB.Name = "btnB";
            this.btnB.Size = new System.Drawing.Size(102, 36);
            this.btnB.TabIndex = 34;
            this.btnB.Text = "BACK";
            this.btnB.UseVisualStyleBackColor = false;
            this.btnB.Click += new System.EventHandler(this.btnB_Click);
            // 
            // btnsub
            // 
            this.btnsub.BackColor = System.Drawing.Color.Gray;
            this.btnsub.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsub.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnsub.Location = new System.Drawing.Point(184, 320);
            this.btnsub.Name = "btnsub";
            this.btnsub.Size = new System.Drawing.Size(102, 36);
            this.btnsub.TabIndex = 35;
            this.btnsub.Text = "SUBMIT";
            this.btnsub.UseVisualStyleBackColor = false;
            this.btnsub.Click += new System.EventHandler(this.btnsub_Click);
            // 
            // lbl1
            // 
            this.lbl1.BackColor = System.Drawing.Color.Transparent;
            this.lbl1.Font = new System.Drawing.Font("Garamond", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.White;
            this.lbl1.Location = new System.Drawing.Point(177, 21);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(422, 46);
            this.lbl1.TabIndex = 40;
            this.lbl1.Text = "Feedback";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(887, 487);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.btnsub);
            this.Controls.Add(this.btnB);
            this.Controls.Add(this.textFB);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textFB;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Button btnsub;
        private System.Windows.Forms.Label lbl1;
    }
}