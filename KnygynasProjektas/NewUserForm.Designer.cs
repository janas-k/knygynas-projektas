namespace KnygynasProjektas
{
    partial class NewUserForm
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
            insertNewUserButton = new Button();
            label1 = new Label();
            insertUserTypeComboBox = new ComboBox();
            insertPasswordLabel = new Label();
            insertPasswordText = new TextBox();
            insertUsernameLabel = new Label();
            insertUsernameText = new TextBox();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // insertNewUserButton
            // 
            insertNewUserButton.Location = new Point(269, 362);
            insertNewUserButton.Name = "insertNewUserButton";
            insertNewUserButton.Size = new Size(120, 43);
            insertNewUserButton.TabIndex = 25;
            insertNewUserButton.Text = "Išsaugoti";
            insertNewUserButton.UseVisualStyleBackColor = true;
            insertNewUserButton.Click += insertNewUserButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(270, 243);
            label1.Name = "label1";
            label1.Size = new Size(146, 28);
            label1.TabIndex = 24;
            label1.Text = "Vartotojo tipas";
            // 
            // insertUserTypeComboBox
            // 
            insertUserTypeComboBox.FormattingEnabled = true;
            insertUserTypeComboBox.Items.AddRange(new object[] { "Klientas", "Vadybininkas", "Administratorius" });
            insertUserTypeComboBox.Location = new Point(270, 285);
            insertUserTypeComboBox.Name = "insertUserTypeComboBox";
            insertUserTypeComboBox.Size = new Size(253, 36);
            insertUserTypeComboBox.TabIndex = 23;
            // 
            // insertPasswordLabel
            // 
            insertPasswordLabel.AutoSize = true;
            insertPasswordLabel.Location = new Point(269, 156);
            insertPasswordLabel.Name = "insertPasswordLabel";
            insertPasswordLabel.Size = new Size(114, 28);
            insertPasswordLabel.TabIndex = 22;
            insertPasswordLabel.Text = "Slaptažodis";
            // 
            // insertPasswordText
            // 
            insertPasswordText.Location = new Point(270, 197);
            insertPasswordText.Name = "insertPasswordText";
            insertPasswordText.Size = new Size(252, 34);
            insertPasswordText.TabIndex = 21;
            // 
            // insertUsernameLabel
            // 
            insertUsernameLabel.AutoSize = true;
            insertUsernameLabel.Location = new Point(269, 60);
            insertUsernameLabel.Name = "insertUsernameLabel";
            insertUsernameLabel.Size = new Size(72, 28);
            insertUsernameLabel.TabIndex = 20;
            insertUsernameLabel.Text = "Vardas";
            // 
            // insertUsernameText
            // 
            insertUsernameText.Location = new Point(270, 101);
            insertUsernameText.Name = "insertUsernameText";
            insertUsernameText.Size = new Size(252, 34);
            insertUsernameText.TabIndex = 19;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(402, 362);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(120, 43);
            cancelButton.TabIndex = 26;
            cancelButton.Text = "Atšaukti";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // NewUserForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(808, 481);
            Controls.Add(cancelButton);
            Controls.Add(insertNewUserButton);
            Controls.Add(label1);
            Controls.Add(insertUserTypeComboBox);
            Controls.Add(insertPasswordLabel);
            Controls.Add(insertPasswordText);
            Controls.Add(insertUsernameLabel);
            Controls.Add(insertUsernameText);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "NewUserForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CreateNewUserForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button insertNewUserButton;
        private ComboBox insertUserTypeComboBox;
        private Label insertPasswordLabel;
        private TextBox insertPasswordText;
        private Label insertUsernameLabel;
        private TextBox insertUsernameText;
        private Label label1;
        private Label label2;
        private Button cancelButton;
    }
}