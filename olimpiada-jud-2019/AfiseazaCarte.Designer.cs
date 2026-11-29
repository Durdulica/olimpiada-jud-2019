namespace olimpiada_jud_2019
{
    partial class AfiseazaCarte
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
            this.webAfisare = new System.Windows.Forms.WebBrowser();
            this.lblIesire = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // webAfisare
            // 
            this.webAfisare.Location = new System.Drawing.Point(22, 28);
            this.webAfisare.MinimumSize = new System.Drawing.Size(20, 20);
            this.webAfisare.Name = "webAfisare";
            this.webAfisare.Size = new System.Drawing.Size(947, 531);
            this.webAfisare.TabIndex = 0;
            // 
            // lblIesire
            // 
            this.lblIesire.AutoSize = true;
            this.lblIesire.Location = new System.Drawing.Point(761, 562);
            this.lblIesire.Name = "lblIesire";
            this.lblIesire.Size = new System.Drawing.Size(208, 19);
            this.lblIesire.TabIndex = 3;
            this.lblIesire.Text = "Apasati tasta ESC pentru a iesi";
            // 
            // AfiseazaCarte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.NavajoWhite;
            this.ClientSize = new System.Drawing.Size(997, 588);
            this.Controls.Add(this.lblIesire);
            this.Controls.Add(this.webAfisare);
            this.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AfiseazaCarte";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AfiseazaCarte";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AfiseazaCarte_FormClosed);
            this.Load += new System.EventHandler(this.AfiseazaCarte_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.WebBrowser webAfisare;
        private System.Windows.Forms.Label lblIesire;
    }
}