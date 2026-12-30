namespace KnygynasProjektas
{
    partial class UCAdminProducts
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
            label1 = new Label();
            productsDataGridView = new DataGridView();
            iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            pictureDataGridViewImageColumn = new DataGridViewImageColumn();
            nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            authorDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            priceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            pagesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            yearDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            languageDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            iSBNDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            descriptionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productInfoBindingSource = new BindingSource(components);
            addProductButton = new Button();
            removeProductButton = new Button();
            editProductButton = new Button();
            searchTextBox = new TextBox();
            searchButton = new Button();
            ((System.ComponentModel.ISupportInitialize)productsDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productInfoBindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 24);
            label1.Name = "label1";
            label1.Size = new Size(139, 28);
            label1.TabIndex = 0;
            label1.Text = "merch control";
            // 
            // productsDataGridView
            // 
            productsDataGridView.AllowUserToAddRows = false;
            productsDataGridView.AllowUserToDeleteRows = false;
            productsDataGridView.AllowUserToResizeRows = false;
            productsDataGridView.AutoGenerateColumns = false;
            productsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            productsDataGridView.Columns.AddRange(new DataGridViewColumn[] { iDDataGridViewTextBoxColumn, pictureDataGridViewImageColumn, nameDataGridViewTextBoxColumn, authorDataGridViewTextBoxColumn, priceDataGridViewTextBoxColumn, amountDataGridViewTextBoxColumn, pagesDataGridViewTextBoxColumn, yearDataGridViewTextBoxColumn, languageDataGridViewTextBoxColumn, iSBNDataGridViewTextBoxColumn, descriptionDataGridViewTextBoxColumn });
            productsDataGridView.DataSource = productInfoBindingSource;
            productsDataGridView.Location = new Point(57, 79);
            productsDataGridView.MultiSelect = false;
            productsDataGridView.Name = "productsDataGridView";
            productsDataGridView.ReadOnly = true;
            productsDataGridView.RowHeadersVisible = false;
            productsDataGridView.RowHeadersWidth = 51;
            productsDataGridView.RowTemplate.Height = 55;
            productsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productsDataGridView.Size = new Size(979, 405);
            productsDataGridView.TabIndex = 27;
            productsDataGridView.DataBindingComplete += productsDataGridView_DataBindingComplete;
            // 
            // iDDataGridViewTextBoxColumn
            // 
            iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            iDDataGridViewTextBoxColumn.HeaderText = "ID";
            iDDataGridViewTextBoxColumn.MinimumWidth = 6;
            iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            iDDataGridViewTextBoxColumn.ReadOnly = true;
            iDDataGridViewTextBoxColumn.Visible = false;
            iDDataGridViewTextBoxColumn.Width = 125;
            // 
            // pictureDataGridViewImageColumn
            // 
            pictureDataGridViewImageColumn.DataPropertyName = "Picture";
            pictureDataGridViewImageColumn.FillWeight = 70F;
            pictureDataGridViewImageColumn.HeaderText = "Pav.";
            pictureDataGridViewImageColumn.MinimumWidth = 6;
            pictureDataGridViewImageColumn.Name = "pictureDataGridViewImageColumn";
            pictureDataGridViewImageColumn.ReadOnly = true;
            pictureDataGridViewImageColumn.Width = 55;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            nameDataGridViewTextBoxColumn.FillWeight = 50.99509F;
            nameDataGridViewTextBoxColumn.HeaderText = "Name";
            nameDataGridViewTextBoxColumn.MinimumWidth = 6;
            nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            nameDataGridViewTextBoxColumn.ReadOnly = true;
            nameDataGridViewTextBoxColumn.Width = 250;
            // 
            // authorDataGridViewTextBoxColumn
            // 
            authorDataGridViewTextBoxColumn.DataPropertyName = "Author";
            authorDataGridViewTextBoxColumn.FillWeight = 50.99509F;
            authorDataGridViewTextBoxColumn.HeaderText = "Author";
            authorDataGridViewTextBoxColumn.MinimumWidth = 6;
            authorDataGridViewTextBoxColumn.Name = "authorDataGridViewTextBoxColumn";
            authorDataGridViewTextBoxColumn.ReadOnly = true;
            authorDataGridViewTextBoxColumn.Width = 230;
            // 
            // priceDataGridViewTextBoxColumn
            // 
            priceDataGridViewTextBoxColumn.DataPropertyName = "Price";
            priceDataGridViewTextBoxColumn.FillWeight = 50.99509F;
            priceDataGridViewTextBoxColumn.HeaderText = "Price";
            priceDataGridViewTextBoxColumn.MinimumWidth = 6;
            priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            priceDataGridViewTextBoxColumn.ReadOnly = true;
            priceDataGridViewTextBoxColumn.Width = 117;
            // 
            // amountDataGridViewTextBoxColumn
            // 
            amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            amountDataGridViewTextBoxColumn.FillWeight = 50.99509F;
            amountDataGridViewTextBoxColumn.HeaderText = "Amount";
            amountDataGridViewTextBoxColumn.MinimumWidth = 6;
            amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            amountDataGridViewTextBoxColumn.ReadOnly = true;
            amountDataGridViewTextBoxColumn.Width = 116;
            // 
            // pagesDataGridViewTextBoxColumn
            // 
            pagesDataGridViewTextBoxColumn.DataPropertyName = "Pages";
            pagesDataGridViewTextBoxColumn.FillWeight = 50.99509F;
            pagesDataGridViewTextBoxColumn.HeaderText = "Pages";
            pagesDataGridViewTextBoxColumn.MinimumWidth = 6;
            pagesDataGridViewTextBoxColumn.Name = "pagesDataGridViewTextBoxColumn";
            pagesDataGridViewTextBoxColumn.ReadOnly = true;
            pagesDataGridViewTextBoxColumn.Width = 117;
            // 
            // yearDataGridViewTextBoxColumn
            // 
            yearDataGridViewTextBoxColumn.DataPropertyName = "Year";
            yearDataGridViewTextBoxColumn.FillWeight = 50.99509F;
            yearDataGridViewTextBoxColumn.HeaderText = "Year";
            yearDataGridViewTextBoxColumn.MinimumWidth = 6;
            yearDataGridViewTextBoxColumn.Name = "yearDataGridViewTextBoxColumn";
            yearDataGridViewTextBoxColumn.ReadOnly = true;
            yearDataGridViewTextBoxColumn.Width = 116;
            // 
            // languageDataGridViewTextBoxColumn
            // 
            languageDataGridViewTextBoxColumn.DataPropertyName = "Language";
            languageDataGridViewTextBoxColumn.FillWeight = 50.99509F;
            languageDataGridViewTextBoxColumn.HeaderText = "Language";
            languageDataGridViewTextBoxColumn.MinimumWidth = 6;
            languageDataGridViewTextBoxColumn.Name = "languageDataGridViewTextBoxColumn";
            languageDataGridViewTextBoxColumn.ReadOnly = true;
            languageDataGridViewTextBoxColumn.Width = 117;
            // 
            // iSBNDataGridViewTextBoxColumn
            // 
            iSBNDataGridViewTextBoxColumn.DataPropertyName = "ISBN";
            iSBNDataGridViewTextBoxColumn.HeaderText = "ISBN";
            iSBNDataGridViewTextBoxColumn.MinimumWidth = 6;
            iSBNDataGridViewTextBoxColumn.Name = "iSBNDataGridViewTextBoxColumn";
            iSBNDataGridViewTextBoxColumn.ReadOnly = true;
            iSBNDataGridViewTextBoxColumn.Visible = false;
            iSBNDataGridViewTextBoxColumn.Width = 125;
            // 
            // descriptionDataGridViewTextBoxColumn
            // 
            descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            descriptionDataGridViewTextBoxColumn.HeaderText = "Description";
            descriptionDataGridViewTextBoxColumn.MinimumWidth = 6;
            descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            descriptionDataGridViewTextBoxColumn.ReadOnly = true;
            descriptionDataGridViewTextBoxColumn.Visible = false;
            descriptionDataGridViewTextBoxColumn.Width = 125;
            // 
            // productInfoBindingSource
            // 
            productInfoBindingSource.DataSource = typeof(ProductInfo);
            // 
            // addProductButton
            // 
            addProductButton.Location = new Point(57, 501);
            addProductButton.Name = "addProductButton";
            addProductButton.Size = new Size(202, 49);
            addProductButton.TabIndex = 28;
            addProductButton.Text = "Pridėti naują knygą";
            addProductButton.UseVisualStyleBackColor = true;
            addProductButton.Click += addProductButton_Click;
            // 
            // removeProductButton
            // 
            removeProductButton.Location = new Point(834, 501);
            removeProductButton.Name = "removeProductButton";
            removeProductButton.Size = new Size(202, 49);
            removeProductButton.TabIndex = 29;
            removeProductButton.Text = "Pašalinti knygą";
            removeProductButton.UseVisualStyleBackColor = true;
            removeProductButton.Click += removeProductButton_Click;
            // 
            // editProductButton
            // 
            editProductButton.Location = new Point(441, 501);
            editProductButton.Name = "editProductButton";
            editProductButton.Size = new Size(202, 49);
            editProductButton.TabIndex = 30;
            editProductButton.Text = "Redaguoti knygą";
            editProductButton.UseVisualStyleBackColor = true;
            editProductButton.Click += editProductButton_Click;
            // 
            // searchTextBox
            // 
            searchTextBox.Location = new Point(609, 21);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Ieškoti pavadinimo ar autoriaus";
            searchTextBox.Size = new Size(327, 34);
            searchTextBox.TabIndex = 31;
            // 
            // searchButton
            // 
            searchButton.Location = new Point(942, 17);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(94, 42);
            searchButton.TabIndex = 32;
            searchButton.Text = "Ieškoti";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // UCAdminProducts
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(searchButton);
            Controls.Add(searchTextBox);
            Controls.Add(editProductButton);
            Controls.Add(removeProductButton);
            Controls.Add(addProductButton);
            Controls.Add(productsDataGridView);
            Controls.Add(label1);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UCAdminProducts";
            Size = new Size(1100, 600);
            ((System.ComponentModel.ISupportInitialize)productsDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)productInfoBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView productsDataGridView;
        private Button addProductButton;
        private Button removeProductButton;
        private Button editProductButton;
        private TextBox searchTextBox;
        private Button searchButton;
        private BindingSource productInfoBindingSource;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewImageColumn pictureDataGridViewImageColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn authorDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn pagesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn yearDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn languageDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iSBNDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
    }
}
