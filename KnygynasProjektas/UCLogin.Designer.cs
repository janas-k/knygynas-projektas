namespace KnygynasProjektas
{
    partial class UCLogin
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
            loginButton = new Button();
            passwordText = new TextBox();
            passwordLabel = new Label();
            usernameText = new TextBox();
            usernameLabel = new Label();
            SuspendLayout();
            // 
            // loginButton
            // 
            loginButton.Location = new Point(545, 406);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(175, 59);
            loginButton.TabIndex = 9;
            loginButton.Text = "Prisijungti";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // passwordText
            // 
            passwordText.Location = new Point(607, 302);
            passwordText.Name = "passwordText";
            passwordText.PasswordChar = '*';
            passwordText.Size = new Size(304, 34);
            passwordText.TabIndex = 8;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(407, 305);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(114, 28);
            passwordLabel.TabIndex = 7;
            passwordLabel.Text = "Slaptažodis";
            // 
            // usernameText
            // 
            usernameText.Location = new Point(607, 233);
            usernameText.Name = "usernameText";
            usernameText.Size = new Size(304, 34);
            usernameText.TabIndex = 6;
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.Location = new Point(407, 236);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(192, 28);
            usernameLabel.TabIndex = 5;
            usernameLabel.Text = "Prisijungimo Vardas";
            // 
            // UCLogin
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(loginButton);
            Controls.Add(passwordText);
            Controls.Add(passwordLabel);
            Controls.Add(usernameText);
            Controls.Add(usernameLabel);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UCLogin";
            Size = new Size(1150, 600);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button loginButton;
        private TextBox passwordText;
        private Label passwordLabel;
        private TextBox usernameText;
        private Label usernameLabel;
    }
}
