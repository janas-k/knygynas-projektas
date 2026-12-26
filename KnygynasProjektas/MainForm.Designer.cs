namespace KnygynasProjektas
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ucLogin1 = new UCLogin();
            ucAdminMain1 = new UCAdminMain();
            ucCustomerMain1 = new UCCustomerMain();
            ucManagerMain1 = new UCManagerMain();
            SuspendLayout();
            // 
            // ucLogin1
            // 
            ucLogin1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucLogin1.Location = new Point(13, 13);
            ucLogin1.Margin = new Padding(4);
            ucLogin1.Name = "ucLogin1";
            ucLogin1.Size = new Size(1236, 647);
            ucLogin1.TabIndex = 0;
            // 
            // ucAdminMain1
            // 
            ucAdminMain1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucAdminMain1.Location = new Point(13, 13);
            ucAdminMain1.Margin = new Padding(4);
            ucAdminMain1.Name = "ucAdminMain1";
            ucAdminMain1.Size = new Size(1236, 647);
            ucAdminMain1.TabIndex = 1;
            // 
            // ucCustomerMain1
            // 
            ucCustomerMain1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucCustomerMain1.Location = new Point(13, 13);
            ucCustomerMain1.Margin = new Padding(4);
            ucCustomerMain1.Name = "ucCustomerMain1";
            ucCustomerMain1.Size = new Size(1236, 647);
            ucCustomerMain1.TabIndex = 2;
            // 
            // ucManagerMain1
            // 
            ucManagerMain1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucManagerMain1.Location = new Point(13, 13);
            ucManagerMain1.Margin = new Padding(4);
            ucManagerMain1.Name = "ucManagerMain1";
            ucManagerMain1.Size = new Size(1236, 647);
            ucManagerMain1.TabIndex = 3;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 673);
            Controls.Add(ucManagerMain1);
            Controls.Add(ucCustomerMain1);
            Controls.Add(ucAdminMain1);
            Controls.Add(ucLogin1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Knygynas Main";
            ResumeLayout(false);
        }

        #endregion
        private UCLogin ucLogin1;
        private UCAdminMain ucAdminMain1;
        private UCCustomerMain ucCustomerMain1;
        private UCManagerMain ucManagerMain1;
    }
}
