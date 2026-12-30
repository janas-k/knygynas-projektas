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
            components = new System.ComponentModel.Container();
            removeUserButton = new Button();
            deleteGroupButton = new Button();
            createGroupButton = new Button();
            groupsDataGridView = new DataGridView();
            groupIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            groupNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            discountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            userCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            groupInfoBindingSource = new BindingSource(components);
            groupUsersDataGridView = new DataGridView();
            iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            userNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            userTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            groupDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            firstNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            lastNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            userInfoBindingSource = new BindingSource(components);
            addUserToGroupButton = new Button();
            ((System.ComponentModel.ISupportInitialize)groupsDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)groupInfoBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)groupUsersDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)userInfoBindingSource).BeginInit();
            SuspendLayout();
            // 
            // removeUserButton
            // 
            removeUserButton.Location = new Point(796, 326);
            removeUserButton.Name = "removeUserButton";
            removeUserButton.Size = new Size(188, 67);
            removeUserButton.TabIndex = 23;
            removeUserButton.Text = "Pašalinti vartotoją iš grupės";
            removeUserButton.UseVisualStyleBackColor = true;
            removeUserButton.Click += removeUserButton_Click;
            // 
            // deleteGroupButton
            // 
            deleteGroupButton.Location = new Point(130, 406);
            deleteGroupButton.Name = "deleteGroupButton";
            deleteGroupButton.Size = new Size(202, 46);
            deleteGroupButton.TabIndex = 20;
            deleteGroupButton.Text = "Pašalinti grupę";
            deleteGroupButton.UseVisualStyleBackColor = true;
            deleteGroupButton.Click += deleteGroupButton_Click;
            // 
            // createGroupButton
            // 
            createGroupButton.Location = new Point(130, 326);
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
            groupsDataGridView.AutoGenerateColumns = false;
            groupsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            groupsDataGridView.Columns.AddRange(new DataGridViewColumn[] { groupIDDataGridViewTextBoxColumn, groupNameDataGridViewTextBoxColumn, discountDataGridViewTextBoxColumn, userCountDataGridViewTextBoxColumn });
            groupsDataGridView.DataSource = groupInfoBindingSource;
            groupsDataGridView.Location = new Point(57, 110);
            groupsDataGridView.MultiSelect = false;
            groupsDataGridView.Name = "groupsDataGridView";
            groupsDataGridView.ReadOnly = true;
            groupsDataGridView.RowHeadersVisible = false;
            groupsDataGridView.RowHeadersWidth = 51;
            groupsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            groupsDataGridView.Size = new Size(603, 188);
            groupsDataGridView.TabIndex = 26;
            groupsDataGridView.CellClick += groupsDataGridView_CellClick;
            groupsDataGridView.DataBindingComplete += groupsDataGridView_DataBindingComplete;
            // 
            // groupIDDataGridViewTextBoxColumn
            // 
            groupIDDataGridViewTextBoxColumn.DataPropertyName = "GroupID";
            groupIDDataGridViewTextBoxColumn.HeaderText = "GroupID";
            groupIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            groupIDDataGridViewTextBoxColumn.Name = "groupIDDataGridViewTextBoxColumn";
            groupIDDataGridViewTextBoxColumn.ReadOnly = true;
            groupIDDataGridViewTextBoxColumn.Visible = false;
            // 
            // groupNameDataGridViewTextBoxColumn
            // 
            groupNameDataGridViewTextBoxColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            groupNameDataGridViewTextBoxColumn.DataPropertyName = "GroupName";
            groupNameDataGridViewTextBoxColumn.HeaderText = "Grupės pavadinimas";
            groupNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            groupNameDataGridViewTextBoxColumn.Name = "groupNameDataGridViewTextBoxColumn";
            groupNameDataGridViewTextBoxColumn.ReadOnly = true;
            groupNameDataGridViewTextBoxColumn.Width = 235;
            // 
            // discountDataGridViewTextBoxColumn
            // 
            discountDataGridViewTextBoxColumn.DataPropertyName = "Discount";
            discountDataGridViewTextBoxColumn.FillWeight = 80F;
            discountDataGridViewTextBoxColumn.HeaderText = "Nuolaida %";
            discountDataGridViewTextBoxColumn.MinimumWidth = 6;
            discountDataGridViewTextBoxColumn.Name = "discountDataGridViewTextBoxColumn";
            discountDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // userCountDataGridViewTextBoxColumn
            // 
            userCountDataGridViewTextBoxColumn.DataPropertyName = "UserCount";
            userCountDataGridViewTextBoxColumn.FillWeight = 120F;
            userCountDataGridViewTextBoxColumn.HeaderText = "Narių skaičius";
            userCountDataGridViewTextBoxColumn.MinimumWidth = 6;
            userCountDataGridViewTextBoxColumn.Name = "userCountDataGridViewTextBoxColumn";
            userCountDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // groupInfoBindingSource
            // 
            groupInfoBindingSource.DataSource = typeof(GroupInfo);
            // 
            // groupUsersDataGridView
            // 
            groupUsersDataGridView.AllowUserToAddRows = false;
            groupUsersDataGridView.AllowUserToDeleteRows = false;
            groupUsersDataGridView.AllowUserToResizeRows = false;
            groupUsersDataGridView.AutoGenerateColumns = false;
            groupUsersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupUsersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            groupUsersDataGridView.Columns.AddRange(new DataGridViewColumn[] { iDDataGridViewTextBoxColumn, userNameDataGridViewTextBoxColumn, userTypeDataGridViewTextBoxColumn, groupDataGridViewTextBoxColumn, firstNameDataGridViewTextBoxColumn, lastNameDataGridViewTextBoxColumn });
            groupUsersDataGridView.DataSource = userInfoBindingSource;
            groupUsersDataGridView.Location = new Point(690, 110);
            groupUsersDataGridView.MultiSelect = false;
            groupUsersDataGridView.Name = "groupUsersDataGridView";
            groupUsersDataGridView.ReadOnly = true;
            groupUsersDataGridView.RowHeadersVisible = false;
            groupUsersDataGridView.RowHeadersWidth = 51;
            groupUsersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            groupUsersDataGridView.Size = new Size(382, 188);
            groupUsersDataGridView.TabIndex = 27;
            groupUsersDataGridView.DataBindingComplete += groupUsersDataGridView_DataBindingComplete;
            // 
            // iDDataGridViewTextBoxColumn
            // 
            iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            iDDataGridViewTextBoxColumn.HeaderText = "ID";
            iDDataGridViewTextBoxColumn.MinimumWidth = 6;
            iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            iDDataGridViewTextBoxColumn.ReadOnly = true;
            iDDataGridViewTextBoxColumn.Visible = false;
            // 
            // userNameDataGridViewTextBoxColumn
            // 
            userNameDataGridViewTextBoxColumn.DataPropertyName = "UserName";
            userNameDataGridViewTextBoxColumn.HeaderText = "Prisijung. vardas";
            userNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            userNameDataGridViewTextBoxColumn.Name = "userNameDataGridViewTextBoxColumn";
            userNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // userTypeDataGridViewTextBoxColumn
            // 
            userTypeDataGridViewTextBoxColumn.DataPropertyName = "UserType";
            userTypeDataGridViewTextBoxColumn.HeaderText = "Vartotojo tipas";
            userTypeDataGridViewTextBoxColumn.MinimumWidth = 6;
            userTypeDataGridViewTextBoxColumn.Name = "userTypeDataGridViewTextBoxColumn";
            userTypeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // groupDataGridViewTextBoxColumn
            // 
            groupDataGridViewTextBoxColumn.DataPropertyName = "Group";
            groupDataGridViewTextBoxColumn.HeaderText = "Group";
            groupDataGridViewTextBoxColumn.MinimumWidth = 6;
            groupDataGridViewTextBoxColumn.Name = "groupDataGridViewTextBoxColumn";
            groupDataGridViewTextBoxColumn.ReadOnly = true;
            groupDataGridViewTextBoxColumn.Visible = false;
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            firstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName";
            firstNameDataGridViewTextBoxColumn.HeaderText = "FirstName";
            firstNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            firstNameDataGridViewTextBoxColumn.ReadOnly = true;
            firstNameDataGridViewTextBoxColumn.Visible = false;
            // 
            // lastNameDataGridViewTextBoxColumn
            // 
            lastNameDataGridViewTextBoxColumn.DataPropertyName = "LastName";
            lastNameDataGridViewTextBoxColumn.HeaderText = "LastName";
            lastNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            lastNameDataGridViewTextBoxColumn.Name = "lastNameDataGridViewTextBoxColumn";
            lastNameDataGridViewTextBoxColumn.ReadOnly = true;
            lastNameDataGridViewTextBoxColumn.Visible = false;
            // 
            // userInfoBindingSource
            // 
            userInfoBindingSource.DataSource = typeof(UserInfo);
            // 
            // addUserToGroupButton
            // 
            addUserToGroupButton.Location = new Point(365, 326);
            addUserToGroupButton.Name = "addUserToGroupButton";
            addUserToGroupButton.Size = new Size(202, 69);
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
            ((System.ComponentModel.ISupportInitialize)groupInfoBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)groupUsersDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)userInfoBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button removeUserButton;
        private Button deleteGroupButton;
        private Button createGroupButton;
        private DataGridView groupsDataGridView;
        private DataGridView groupUsersDataGridView;
        private Button addUserToGroupButton;
        private BindingSource groupInfoBindingSource;
        private DataGridViewTextBoxColumn groupIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn groupNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn discountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn userCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn passwordDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn userNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn userTypeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn groupDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn lastNameDataGridViewTextBoxColumn;
        private BindingSource userInfoBindingSource;
    }
}
