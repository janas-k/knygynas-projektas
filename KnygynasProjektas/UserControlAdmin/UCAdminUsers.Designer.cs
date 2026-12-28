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
            usersDataGridView = new DataGridView();
            newUserButton = new Button();
            deleteButton = new Button();
            editUserbutton = new Button();
            ((System.ComponentModel.ISupportInitialize)usersDataGridView).BeginInit();
            SuspendLayout();
            // 
            // usersDataGridView
            // 
            usersDataGridView.AllowUserToResizeRows = false;
            usersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            usersDataGridView.Location = new Point(143, 60);
            usersDataGridView.MultiSelect = false;
            usersDataGridView.Name = "usersDataGridView";
            usersDataGridView.ReadOnly = true;
            usersDataGridView.RowHeadersVisible = false;
            usersDataGridView.RowHeadersWidth = 51;
            usersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            usersDataGridView.Size = new Size(875, 280);
            usersDataGridView.TabIndex = 23;
            usersDataGridView.TabStop = false;
            usersDataGridView.DataBindingComplete += usersDataGridView_DataBindingComplete;
            // 
            // newUserButton
            // 
            newUserButton.Location = new Point(816, 376);
            newUserButton.Name = "newUserButton";
            newUserButton.Size = new Size(202, 68);
            newUserButton.TabIndex = 24;
            newUserButton.Text = "Sukurti naują vartotoją";
            newUserButton.UseVisualStyleBackColor = true;
            newUserButton.Click += newUserButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(360, 376);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(202, 68);
            deleteButton.TabIndex = 25;
            deleteButton.Text = "Pašalinti vartotoją";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // editUserbutton
            // 
            editUserbutton.Location = new Point(143, 376);
            editUserbutton.Name = "editUserbutton";
            editUserbutton.Size = new Size(202, 68);
            editUserbutton.TabIndex = 26;
            editUserbutton.Text = "Redaguoti vartotojo duomenis";
            editUserbutton.UseVisualStyleBackColor = true;
            editUserbutton.Click += editUserButton_Click;
            // 
            // UCAdminUsers
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(editUserbutton);
            Controls.Add(deleteButton);
            Controls.Add(newUserButton);
            Controls.Add(usersDataGridView);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UCAdminUsers";
            Size = new Size(1150, 500);
            ((System.ComponentModel.ISupportInitialize)usersDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView usersDataGridView;
        private Button newUserButton;
        private Button deleteButton;
        private Button editUserbutton;
    }
}
