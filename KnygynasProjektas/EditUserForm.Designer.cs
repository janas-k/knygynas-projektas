namespace KnygynasProjektas
{
    partial class EditUserForm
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
            cancelButton = new Button();
            editUserButton = new Button();
            label1 = new Label();
            editinsertUserTypeComboBox = new ComboBox();
            insertPasswordLabel = new Label();
            insertPasswordText = new TextBox();
            insertUsernameLabel = new Label();
            editUsernameText = new TextBox();
            SuspendLayout();
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(347, 369);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(120, 43);
            cancelButton.TabIndex = 34;
            cancelButton.Text = "Atšaukti";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // editUserButton
            // 
            editUserButton.Location = new Point(214, 369);
            editUserButton.Name = "editUserButton";
            editUserButton.Size = new Size(120, 43);
            editUserButton.TabIndex = 33;
            editUserButton.Text = "Išsaugoti";
            editUserButton.UseVisualStyleBackColor = true;
            editUserButton.Click += editUserButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(215, 250);
            label1.Name = "label1";
            label1.Size = new Size(146, 28);
            label1.TabIndex = 32;
            label1.Text = "Vartotojo tipas";
            // 
            // editinsertUserTypeComboBox
            // 
            editinsertUserTypeComboBox.FormattingEnabled = true;
            editinsertUserTypeComboBox.Items.AddRange(new object[] { "Klientas", "Vadybininkas", "Administratorius" });
            editinsertUserTypeComboBox.Location = new Point(215, 292);
            editinsertUserTypeComboBox.Name = "editinsertUserTypeComboBox";
            editinsertUserTypeComboBox.Size = new Size(253, 36);
            editinsertUserTypeComboBox.TabIndex = 31;
            // 
            // insertPasswordLabel
            // 
            insertPasswordLabel.AutoSize = true;
            insertPasswordLabel.Location = new Point(214, 163);
            insertPasswordLabel.Name = "insertPasswordLabel";
            insertPasswordLabel.Size = new Size(114, 28);
            insertPasswordLabel.TabIndex = 30;
            insertPasswordLabel.Text = "Slaptažodis";
            // 
            // insertPasswordText
            // 
            insertPasswordText.Location = new Point(215, 204);
            insertPasswordText.Name = "insertPasswordText";
            insertPasswordText.Size = new Size(252, 34);
            insertPasswordText.TabIndex = 29;
            // 
            // insertUsernameLabel
            // 
            insertUsernameLabel.AutoSize = true;
            insertUsernameLabel.Location = new Point(214, 67);
            insertUsernameLabel.Name = "insertUsernameLabel";
            insertUsernameLabel.Size = new Size(72, 28);
            insertUsernameLabel.TabIndex = 28;
            insertUsernameLabel.Text = "Vardas";
            // 
            // editUsernameText
            // 
            editUsernameText.Location = new Point(215, 108);
            editUsernameText.Name = "editUsernameText";
            editUsernameText.Size = new Size(252, 34);
            editUsernameText.TabIndex = 27;
            // 
            // EditUserForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(693, 511);
            Controls.Add(cancelButton);
            Controls.Add(editUserButton);
            Controls.Add(label1);
            Controls.Add(editinsertUserTypeComboBox);
            Controls.Add(insertPasswordLabel);
            Controls.Add(insertPasswordText);
            Controls.Add(insertUsernameLabel);
            Controls.Add(editUsernameText);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "EditUserForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EditUserForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button cancelButton;
        private Button editUserButton;
        private Label label1;
        private ComboBox editinsertUserTypeComboBox;
        private Label insertPasswordLabel;
        private TextBox insertPasswordText;
        private Label insertUsernameLabel;
        private TextBox editUsernameText;
    }
}