namespace KnygynasProjektas
{
    partial class UCAdminMain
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            storeControlRadioButton = new RadioButton();
            groupRadioButton = new RadioButton();
            adminUsersRadioButton = new RadioButton();
            logOffButton = new Button();
            ucAdminUsers1 = new UCAdminUsers();
            ucAdminGroups1 = new UCAdminGroups();
            ucAdminSettings1 = new UCAdminSettings();
            ucAdminProducts1 = new UCAdminProducts();
            adminSettingsRadioButton = new RadioButton();
            SuspendLayout();
            // 
            // storeControlRadioButton
            // 
            storeControlRadioButton.Appearance = Appearance.Button;
            storeControlRadioButton.AutoSize = true;
            storeControlRadioButton.Location = new Point(231, 3);
            storeControlRadioButton.Name = "storeControlRadioButton";
            storeControlRadioButton.Size = new Size(112, 38);
            storeControlRadioButton.TabIndex = 26;
            storeControlRadioButton.Text = "Paslaugos";
            storeControlRadioButton.UseVisualStyleBackColor = true;
            storeControlRadioButton.CheckedChanged += storeControlRadioButton_CheckedChanged;
            // 
            // groupRadioButton
            // 
            groupRadioButton.Appearance = Appearance.Button;
            groupRadioButton.Location = new Point(117, 3);
            groupRadioButton.Name = "groupRadioButton";
            groupRadioButton.Size = new Size(108, 38);
            groupRadioButton.TabIndex = 25;
            groupRadioButton.Text = "Grupės";
            groupRadioButton.TextAlign = ContentAlignment.MiddleCenter;
            groupRadioButton.UseVisualStyleBackColor = true;
            groupRadioButton.CheckedChanged += groupRadioButton_CheckedChanged;
            // 
            // adminUsersRadioButton
            // 
            adminUsersRadioButton.Appearance = Appearance.Button;
            adminUsersRadioButton.AutoSize = true;
            adminUsersRadioButton.Location = new Point(3, 3);
            adminUsersRadioButton.Name = "adminUsersRadioButton";
            adminUsersRadioButton.Size = new Size(110, 38);
            adminUsersRadioButton.TabIndex = 24;
            adminUsersRadioButton.Text = "Vartotojai";
            adminUsersRadioButton.UseVisualStyleBackColor = true;
            adminUsersRadioButton.CheckedChanged += addUsersRadioButton_CheckedChanged;
            // 
            // logOffButton
            // 
            logOffButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logOffButton.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logOffButton.Location = new Point(1024, 3);
            logOffButton.Name = "logOffButton";
            logOffButton.Size = new Size(123, 32);
            logOffButton.TabIndex = 23;
            logOffButton.Text = "Atsijungti";
            logOffButton.UseVisualStyleBackColor = true;
            logOffButton.Click += logOffButton_Click;
            // 
            // ucAdminUsers1
            // 
            ucAdminUsers1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucAdminUsers1.Location = new Point(8, 42);
            ucAdminUsers1.Margin = new Padding(4);
            ucAdminUsers1.Name = "ucAdminUsers1";
            ucAdminUsers1.Size = new Size(1138, 554);
            ucAdminUsers1.TabIndex = 27;
            // 
            // ucAdminGroups1
            // 
            ucAdminGroups1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucAdminGroups1.Location = new Point(4, 42);
            ucAdminGroups1.Margin = new Padding(4);
            ucAdminGroups1.Name = "ucAdminGroups1";
            ucAdminGroups1.Size = new Size(1142, 554);
            ucAdminGroups1.TabIndex = 28;
            // 
            // ucAdminSettings1
            // 
            ucAdminSettings1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucAdminSettings1.Location = new Point(4, 42);
            ucAdminSettings1.Margin = new Padding(4);
            ucAdminSettings1.Name = "ucAdminSettings1";
            ucAdminSettings1.Size = new Size(1142, 554);
            ucAdminSettings1.TabIndex = 30;
            // 
            // ucAdminProducts1
            // 
            ucAdminProducts1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucAdminProducts1.Location = new Point(4, 42);
            ucAdminProducts1.Margin = new Padding(4);
            ucAdminProducts1.Name = "ucAdminProducts1";
            ucAdminProducts1.Size = new Size(1142, 554);
            ucAdminProducts1.TabIndex = 31;
            // 
            // adminSettingsRadioButton
            // 
            adminSettingsRadioButton.Appearance = Appearance.Button;
            adminSettingsRadioButton.AutoSize = true;
            adminSettingsRadioButton.Location = new Point(349, 3);
            adminSettingsRadioButton.Name = "adminSettingsRadioButton";
            adminSettingsRadioButton.Size = new Size(125, 38);
            adminSettingsRadioButton.TabIndex = 32;
            adminSettingsRadioButton.Text = "Nustatymai";
            adminSettingsRadioButton.UseVisualStyleBackColor = true;
            adminSettingsRadioButton.CheckedChanged += adminSettingsRadioButton_CheckedChanged;
            // 
            // UCAdminMain
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(adminSettingsRadioButton);
            Controls.Add(ucAdminProducts1);
            Controls.Add(ucAdminSettings1);
            Controls.Add(ucAdminGroups1);
            Controls.Add(ucAdminUsers1);
            Controls.Add(storeControlRadioButton);
            Controls.Add(groupRadioButton);
            Controls.Add(adminUsersRadioButton);
            Controls.Add(logOffButton);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UCAdminMain";
            Size = new Size(1150, 600);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton storeControlRadioButton;
        private RadioButton groupRadioButton;
        private RadioButton adminUsersRadioButton;
        private Button logOffButton;
        private UCAdminUsers ucAdminUsers1;
        private UCAdminGroups ucAdminGroups1;
        private UCAdminSettings ucAdminSettings1;
        private UCAdminProducts ucAdminProducts1;
        private RadioButton adminSettingsRadioButton;
    }
}
