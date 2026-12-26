namespace KnygynasProjektas
{
    partial class UCManagerMain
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
            productsRadioButton = new RadioButton();
            groupRadioButton = new RadioButton();
            logOffButton = new Button();
            ucManagerGroups1 = new UCManagerGroups();
            ucManagerProducts1 = new UCManagerProducts();
            SuspendLayout();
            // 
            // productsRadioButton
            // 
            productsRadioButton.Appearance = Appearance.Button;
            productsRadioButton.AutoSize = true;
            productsRadioButton.Location = new Point(118, 3);
            productsRadioButton.Name = "productsRadioButton";
            productsRadioButton.Size = new Size(112, 38);
            productsRadioButton.TabIndex = 30;
            productsRadioButton.Text = "Paslaugos";
            productsRadioButton.UseVisualStyleBackColor = true;
            productsRadioButton.CheckedChanged += productsRadioButton_CheckedChanged;
            // 
            // groupRadioButton
            // 
            groupRadioButton.Appearance = Appearance.Button;
            groupRadioButton.Location = new Point(4, 3);
            groupRadioButton.Name = "groupRadioButton";
            groupRadioButton.Size = new Size(108, 38);
            groupRadioButton.TabIndex = 29;
            groupRadioButton.Text = "Grupės";
            groupRadioButton.TextAlign = ContentAlignment.MiddleCenter;
            groupRadioButton.UseVisualStyleBackColor = true;
            groupRadioButton.CheckedChanged += groupRadioButton_CheckedChanged;
            // 
            // logOffButton
            // 
            logOffButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logOffButton.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logOffButton.Location = new Point(1024, 3);
            logOffButton.Name = "logOffButton";
            logOffButton.Size = new Size(123, 32);
            logOffButton.TabIndex = 27;
            logOffButton.Text = "Atsijungti";
            logOffButton.UseVisualStyleBackColor = true;
            logOffButton.Click += logOffButton_Click;
            // 
            // ucManagerGroups1
            // 
            ucManagerGroups1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucManagerGroups1.Location = new Point(4, 42);
            ucManagerGroups1.Margin = new Padding(4);
            ucManagerGroups1.Name = "ucManagerGroups1";
            ucManagerGroups1.Size = new Size(1142, 554);
            ucManagerGroups1.TabIndex = 31;
            // 
            // ucManagerProducts1
            // 
            ucManagerProducts1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucManagerProducts1.Location = new Point(4, 42);
            ucManagerProducts1.Margin = new Padding(4);
            ucManagerProducts1.Name = "ucManagerProducts1";
            ucManagerProducts1.Size = new Size(1143, 554);
            ucManagerProducts1.TabIndex = 32;
            // 
            // UCManagerMain
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ucManagerProducts1);
            Controls.Add(ucManagerGroups1);
            Controls.Add(productsRadioButton);
            Controls.Add(groupRadioButton);
            Controls.Add(logOffButton);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UCManagerMain";
            Size = new Size(1150, 600);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton productsRadioButton;
        private RadioButton groupRadioButton;
        private Button logOffButton;
        private UCManagerGroups ucManagerGroups1;
        private UCManagerProducts ucManagerProducts1;
    }
}
