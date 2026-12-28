namespace KnygynasProjektas
{
    partial class UCAdminGroups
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
            removeUserButton = new Button();
            deleteGroupButton = new Button();
            createGroupButton = new Button();
            groupsDataGridView = new DataGridView();
            groupUsersDataGridView = new DataGridView();
            addUserToGroupButton = new Button();
            ((System.ComponentModel.ISupportInitialize)groupsDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)groupUsersDataGridView).BeginInit();
            SuspendLayout();
            // 
            // removeUserButton
            // 
            removeUserButton.Location = new Point(679, 412);
            removeUserButton.Name = "removeUserButton";
            removeUserButton.Size = new Size(188, 64);
            removeUserButton.TabIndex = 23;
            removeUserButton.Text = "Pašalinti vartotoją iš grupės";
            removeUserButton.UseVisualStyleBackColor = true;
            removeUserButton.Click += removeUserButton_Click;
            // 
            // deleteGroupButton
            // 
            deleteGroupButton.Location = new Point(121, 395);
            deleteGroupButton.Name = "deleteGroupButton";
            deleteGroupButton.Size = new Size(202, 46);
            deleteGroupButton.TabIndex = 20;
            deleteGroupButton.Text = "Pašalinti grupę";
            deleteGroupButton.UseVisualStyleBackColor = true;
            deleteGroupButton.Click += deleteGroupButton_Click;
            // 
            // createGroupButton
            // 
            createGroupButton.Location = new Point(121, 331);
            createGroupButton.Name = "createGroupButton";
            createGroupButton.Size = new Size(202, 46);
            createGroupButton.TabIndex = 19;
            createGroupButton.Text = "Sukurti naują grupę";
            createGroupButton.UseVisualStyleBackColor = true;
            createGroupButton.Click += createGroupButton_Click;
            // 
            // groupsDataGridView
            // 
            groupsDataGridView.AllowUserToAddRows = false;
            groupsDataGridView.AllowUserToDeleteRows = false;
            groupsDataGridView.AllowUserToResizeRows = false;
            groupsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            groupsDataGridView.Location = new Point(57, 110);
            groupsDataGridView.MultiSelect = false;
            groupsDataGridView.Name = "groupsDataGridView";
            groupsDataGridView.ReadOnly = true;
            groupsDataGridView.RowHeadersVisible = false;
            groupsDataGridView.RowHeadersWidth = 51;
            groupsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            groupsDataGridView.Size = new Size(408, 188);
            groupsDataGridView.TabIndex = 26;
            groupsDataGridView.CellClick += groupsDataGridView_CellClick;
            groupsDataGridView.DataBindingComplete += groupsDataGridView_DataBindingComplete;
            // 
            // groupUsersDataGridView
            // 
            groupUsersDataGridView.AllowUserToAddRows = false;
            groupUsersDataGridView.AllowUserToDeleteRows = false;
            groupUsersDataGridView.AllowUserToResizeRows = false;
            groupUsersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupUsersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            groupUsersDataGridView.Location = new Point(595, 110);
            groupUsersDataGridView.MultiSelect = false;
            groupUsersDataGridView.Name = "groupUsersDataGridView";
            groupUsersDataGridView.ReadOnly = true;
            groupUsersDataGridView.RowHeadersVisible = false;
            groupUsersDataGridView.RowHeadersWidth = 51;
            groupUsersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            groupUsersDataGridView.Size = new Size(335, 188);
            groupUsersDataGridView.TabIndex = 27;
            groupUsersDataGridView.DataBindingComplete += groupUsersDataGridView_DataBindingComplete;
            // 
            // addUserToGroupButton
            // 
            addUserToGroupButton.Location = new Point(679, 322);
            addUserToGroupButton.Name = "addUserToGroupButton";
            addUserToGroupButton.Size = new Size(188, 64);
            addUserToGroupButton.TabIndex = 31;
            addUserToGroupButton.Text = "Pridėti vartotoją į grupę";
            addUserToGroupButton.UseVisualStyleBackColor = true;
            addUserToGroupButton.Click += addUserToGroupButton_Click;
            // 
            // UCAdminGroups
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(addUserToGroupButton);
            Controls.Add(groupUsersDataGridView);
            Controls.Add(groupsDataGridView);
            Controls.Add(removeUserButton);
            Controls.Add(deleteGroupButton);
            Controls.Add(createGroupButton);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UCAdminGroups";
            Size = new Size(1100, 600);
            ((System.ComponentModel.ISupportInitialize)groupsDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)groupUsersDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button removeUserButton;
        private Button deleteGroupButton;
        private Button createGroupButton;
        private DataGridView groupsDataGridView;
        private DataGridView groupUsersDataGridView;
        private Button addUserToGroupButton;
    }
}
