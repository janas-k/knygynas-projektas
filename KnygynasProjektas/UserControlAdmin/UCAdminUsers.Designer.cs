namespace KnygynasProjektas
{
    partial class UCAdminUsers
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
            insertNewUserButton = new Button();
            label1 = new Label();
            insertUserTypeComboBox = new ComboBox();
            insertPasswordLabel = new Label();
            insertPasswordText = new TextBox();
            insertUsernameLabel = new Label();
            insertUsernameText = new TextBox();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // insertNewUserButton
            // 
            insertNewUserButton.Location = new Point(452, 351);
            insertNewUserButton.Name = "insertNewUserButton";
            insertNewUserButton.Size = new Size(266, 58);
            insertNewUserButton.TabIndex = 18;
            insertNewUserButton.Text = "Išsaugoti";
            insertNewUserButton.UseVisualStyleBackColor = true;
            insertNewUserButton.Click += insertNewUserButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(448, 232);
            label1.Name = "label1";
            label1.Size = new Size(146, 28);
            label1.TabIndex = 17;
            label1.Text = "Vartotojo tipas";
            // 
            // insertUserTypeComboBox
            // 
            insertUserTypeComboBox.FormattingEnabled = true;
            insertUserTypeComboBox.Items.AddRange(new object[] { "Klientas", "Vadybininkas", "Administratorius" });
            insertUserTypeComboBox.Location = new Point(448, 274);
            insertUserTypeComboBox.Name = "insertUserTypeComboBox";
            insertUserTypeComboBox.Size = new Size(253, 36);
            insertUserTypeComboBox.TabIndex = 16;
            // 
            // insertPasswordLabel
            // 
            insertPasswordLabel.AutoSize = true;
            insertPasswordLabel.Location = new Point(447, 145);
            insertPasswordLabel.Name = "insertPasswordLabel";
            insertPasswordLabel.Size = new Size(114, 28);
            insertPasswordLabel.TabIndex = 15;
            insertPasswordLabel.Text = "Slaptažodis";
            // 
            // insertPasswordText
            // 
            insertPasswordText.Location = new Point(448, 186);
            insertPasswordText.Name = "insertPasswordText";
            insertPasswordText.Size = new Size(252, 34);
            insertPasswordText.TabIndex = 14;
            // 
            // insertUsernameLabel
            // 
            insertUsernameLabel.AutoSize = true;
            insertUsernameLabel.Location = new Point(447, 49);
            insertUsernameLabel.Name = "insertUsernameLabel";
            insertUsernameLabel.Size = new Size(72, 28);
            insertUsernameLabel.TabIndex = 13;
            insertUsernameLabel.Text = "Vardas";
            // 
            // insertUsernameText
            // 
            insertUsernameText.Location = new Point(448, 90);
            insertUsernameText.Name = "insertUsernameText";
            insertUsernameText.Size = new Size(252, 34);
            insertUsernameText.TabIndex = 12;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(795, 122);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(300, 188);
            dataGridView1.TabIndex = 23;
            // 
            // UCAdminUsers
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dataGridView1);
            Controls.Add(insertNewUserButton);
            Controls.Add(label1);
            Controls.Add(insertUserTypeComboBox);
            Controls.Add(insertPasswordLabel);
            Controls.Add(insertPasswordText);
            Controls.Add(insertUsernameLabel);
            Controls.Add(insertUsernameText);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UCAdminUsers";
            Size = new Size(1150, 500);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button insertNewUserButton;
        private Label label1;
        private ComboBox insertUserTypeComboBox;
        private Label insertPasswordLabel;
        private TextBox insertPasswordText;
        private Label insertUsernameLabel;
        private TextBox insertUsernameText;
        private DataGridView dataGridView1;
    }
}
