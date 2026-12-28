namespace KnygynasProjektas
{
    partial class AddUserToGroupForm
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
            usersDataGridView = new DataGridView();
            cancelButton = new Button();
            addUserButton = new Button();
            ((System.ComponentModel.ISupportInitialize)usersDataGridView).BeginInit();
            SuspendLayout();
            // 
            // usersDataGridView
            // 
            usersDataGridView.AllowUserToAddRows = false;
            usersDataGridView.AllowUserToDeleteRows = false;
            usersDataGridView.AllowUserToResizeRows = false;
            usersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            usersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            usersDataGridView.Location = new Point(125, 64);
            usersDataGridView.MultiSelect = false;
            usersDataGridView.Name = "usersDataGridView";
            usersDataGridView.ReadOnly = true;
            usersDataGridView.RowHeadersVisible = false;
            usersDataGridView.RowHeadersWidth = 51;
            usersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            usersDataGridView.Size = new Size(328, 188);
            usersDataGridView.TabIndex = 28;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(310, 320);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(120, 43);
            cancelButton.TabIndex = 30;
            cancelButton.Text = "Atšaukti";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // addUserButton
            // 
            addUserButton.Location = new Point(171, 320);
            addUserButton.Name = "addUserButton";
            addUserButton.Size = new Size(120, 43);
            addUserButton.TabIndex = 29;
            addUserButton.Text = "Pridėti";
            addUserButton.UseVisualStyleBackColor = true;
            addUserButton.Click += addUserButton_Click;
            // 
            // AddUserToGroupForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(583, 539);
            Controls.Add(cancelButton);
            Controls.Add(addUserButton);
            Controls.Add(usersDataGridView);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "AddUserToGroupForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AddUserToGroup";
            ((System.ComponentModel.ISupportInitialize)usersDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView usersDataGridView;
        private Button cancelButton;
        private Button addUserButton;
    }
}