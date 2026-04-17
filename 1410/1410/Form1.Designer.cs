namespace _1410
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
            this.MoreInfo_Label = new System.Windows.Forms.Label();
            this.KeyPress_Label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // MoreInfo_Label
            // 
            this.MoreInfo_Label.AutoSize = true;
            this.MoreInfo_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MoreInfo_Label.Location = new System.Drawing.Point(42, 195);
            this.MoreInfo_Label.Name = "MoreInfo_Label";
            this.MoreInfo_Label.Size = new System.Drawing.Size(121, 31);
            this.MoreInfo_Label.TabIndex = 0;
            this.MoreInfo_Label.Text = "MoreInfo";
            this.MoreInfo_Label.Click += new System.EventHandler(this.label1_Click);
            // 
            // KeyPress_Label
            // 
            this.KeyPress_Label.AutoSize = true;
            this.KeyPress_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPress_Label.Location = new System.Drawing.Point(42, 134);
            this.KeyPress_Label.Name = "KeyPress_Label";
            this.KeyPress_Label.Size = new System.Drawing.Size(131, 31);
            this.KeyPress_Label.TabIndex = 1;
            this.KeyPress_Label.Text = "KeyPress";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(581, 338);
            this.Controls.Add(this.KeyPress_Label);
            this.Controls.Add(this.MoreInfo_Label);
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label MoreInfo_Label;
        private System.Windows.Forms.Label KeyPress_Label;
    }
}

