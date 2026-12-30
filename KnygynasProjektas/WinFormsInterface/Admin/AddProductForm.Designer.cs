namespace KnygynasProjektas
{
    partial class AddProductForm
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
            nameLabel = new Label();
            nameTextBox = new TextBox();
            authorTextBox = new TextBox();
            authorLabel = new Label();
            descriptionTextBox = new TextBox();
            descriptionLabel = new Label();
            priceLabel = new Label();
            amountLabel = new Label();
            isbnLabel = new Label();
            priceNumericUpDown = new NumericUpDown();
            amountNumericUpDown = new NumericUpDown();
            cancelButton = new Button();
            saveButton = new Button();
            pagesLabel = new Label();
            languageTextBox = new TextBox();
            languageLabel = new Label();
            yearLabel = new Label();
            pagesNumericUpDown = new NumericUpDown();
            yearNumericUpDown = new NumericUpDown();
            isbnNumericUpDown = new NumericUpDown();
            productPictureBox = new PictureBox();
            addPictureButton = new Button();
            removePictureButton = new Button();
            ((System.ComponentModel.ISupportInitialize)priceNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)amountNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pagesNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)yearNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)isbnNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productPictureBox).BeginInit();
            SuspendLayout();
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(201, 32);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(124, 28);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Pavadinimas";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(385, 29);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(289, 34);
            nameTextBox.TabIndex = 1;
            // 
            // authorTextBox
            // 
            authorTextBox.Location = new Point(385, 90);
            authorTextBox.Name = "authorTextBox";
            authorTextBox.Size = new Size(289, 34);
            authorTextBox.TabIndex = 3;
            // 
            // authorLabel
            // 
            authorLabel.AutoSize = true;
            authorLabel.Location = new Point(201, 93);
            authorLabel.Name = "authorLabel";
            authorLabel.Size = new Size(89, 28);
            authorLabel.TabIndex = 2;
            authorLabel.Text = "Autorius";
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.AcceptsReturn = true;
            descriptionTextBox.Location = new Point(385, 506);
            descriptionTextBox.Multiline = true;
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.ScrollBars = ScrollBars.Vertical;
            descriptionTextBox.Size = new Size(289, 132);
            descriptionTextBox.TabIndex = 7;
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new Point(201, 509);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(110, 28);
            descriptionLabel.TabIndex = 6;
            descriptionLabel.Text = "Aprašymas";
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Location = new Point(201, 154);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new Size(61, 28);
            priceLabel.TabIndex = 8;
            priceLabel.Text = "Kaina";
            // 
            // amountLabel
            // 
            amountLabel.AutoSize = true;
            amountLabel.Location = new Point(201, 214);
            amountLabel.Name = "amountLabel";
            amountLabel.Size = new Size(65, 28);
            amountLabel.TabIndex = 9;
            amountLabel.Text = "Kiekis";
            // 
            // isbnLabel
            // 
            isbnLabel.AutoSize = true;
            isbnLabel.Location = new Point(201, 444);
            isbnLabel.Name = "isbnLabel";
            isbnLabel.Size = new Size(56, 28);
            isbnLabel.TabIndex = 10;
            isbnLabel.Text = "ISBN";
            // 
            // priceNumericUpDown
            // 
            priceNumericUpDown.DecimalPlaces = 2;
            priceNumericUpDown.Location = new Point(385, 152);
            priceNumericUpDown.Name = "priceNumericUpDown";
            priceNumericUpDown.Size = new Size(289, 34);
            priceNumericUpDown.TabIndex = 13;
            // 
            // amountNumericUpDown
            // 
            amountNumericUpDown.Location = new Point(385, 212);
            amountNumericUpDown.Name = "amountNumericUpDown";
            amountNumericUpDown.Size = new Size(289, 34);
            amountNumericUpDown.TabIndex = 14;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(752, 503);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(137, 56);
            cancelButton.TabIndex = 15;
            cancelButton.Text = "Atšaukti";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(752, 582);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(137, 56);
            saveButton.TabIndex = 16;
            saveButton.Text = "Saugoti";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // pagesLabel
            // 
            pagesLabel.AutoSize = true;
            pagesLabel.Location = new Point(201, 273);
            pagesLabel.Name = "pagesLabel";
            pagesLabel.Size = new Size(92, 28);
            pagesLabel.TabIndex = 17;
            pagesLabel.Text = "Puslapiai";
            // 
            // languageTextBox
            // 
            languageTextBox.Location = new Point(385, 389);
            languageTextBox.Name = "languageTextBox";
            languageTextBox.Size = new Size(289, 34);
            languageTextBox.TabIndex = 19;
            // 
            // languageLabel
            // 
            languageLabel.AutoSize = true;
            languageLabel.Location = new Point(201, 392);
            languageLabel.Name = "languageLabel";
            languageLabel.Size = new Size(61, 28);
            languageLabel.TabIndex = 20;
            languageLabel.Text = "Kalba";
            // 
            // yearLabel
            // 
            yearLabel.AutoSize = true;
            yearLabel.Location = new Point(201, 333);
            yearLabel.Name = "yearLabel";
            yearLabel.Size = new Size(63, 28);
            yearLabel.TabIndex = 22;
            yearLabel.Text = "Metai";
            // 
            // pagesNumericUpDown
            // 
            pagesNumericUpDown.Location = new Point(385, 271);
            pagesNumericUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            pagesNumericUpDown.Name = "pagesNumericUpDown";
            pagesNumericUpDown.Size = new Size(289, 34);
            pagesNumericUpDown.TabIndex = 25;
            // 
            // yearNumericUpDown
            // 
            yearNumericUpDown.Location = new Point(385, 331);
            yearNumericUpDown.Maximum = new decimal(new int[] { 2500, 0, 0, 0 });
            yearNumericUpDown.Name = "yearNumericUpDown";
            yearNumericUpDown.Size = new Size(289, 34);
            yearNumericUpDown.TabIndex = 26;
            // 
            // isbnNumericUpDown
            // 
            isbnNumericUpDown.Location = new Point(385, 442);
            isbnNumericUpDown.Maximum = new decimal(new int[] { -1, int.MaxValue, 0, 0 });
            isbnNumericUpDown.Name = "isbnNumericUpDown";
            isbnNumericUpDown.Size = new Size(289, 34);
            isbnNumericUpDown.TabIndex = 27;
            // 
            // productPictureBox
            // 
            productPictureBox.BackColor = SystemColors.Control;
            productPictureBox.BorderStyle = BorderStyle.FixedSingle;
            productPictureBox.Location = new Point(752, 93);
            productPictureBox.Name = "productPictureBox";
            productPictureBox.Size = new Size(137, 169);
            productPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            productPictureBox.TabIndex = 28;
            productPictureBox.TabStop = false;
            // 
            // addPictureButton
            // 
            addPictureButton.Location = new Point(752, 304);
            addPictureButton.Name = "addPictureButton";
            addPictureButton.Size = new Size(137, 47);
            addPictureButton.TabIndex = 29;
            addPictureButton.Text = "Pridėti pav.";
            addPictureButton.UseVisualStyleBackColor = true;
            addPictureButton.Click += addPictureButton_Click;
            // 
            // removePictureButton
            // 
            removePictureButton.Location = new Point(752, 373);
            removePictureButton.Name = "removePictureButton";
            removePictureButton.Size = new Size(137, 47);
            removePictureButton.TabIndex = 30;
            removePictureButton.Text = "Šalinti pav.";
            removePictureButton.UseVisualStyleBackColor = true;
            removePictureButton.Click += removePictureButton_Click;
            // 
            // AddProductForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(973, 681);
            Controls.Add(removePictureButton);
            Controls.Add(addPictureButton);
            Controls.Add(productPictureBox);
            Controls.Add(isbnNumericUpDown);
            Controls.Add(yearNumericUpDown);
            Controls.Add(pagesNumericUpDown);
            Controls.Add(yearLabel);
            Controls.Add(languageLabel);
            Controls.Add(languageTextBox);
            Controls.Add(pagesLabel);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);
            Controls.Add(amountNumericUpDown);
            Controls.Add(priceNumericUpDown);
            Controls.Add(isbnLabel);
            Controls.Add(amountLabel);
            Controls.Add(priceLabel);
            Controls.Add(descriptionTextBox);
            Controls.Add(descriptionLabel);
            Controls.Add(authorTextBox);
            Controls.Add(authorLabel);
            Controls.Add(nameTextBox);
            Controls.Add(nameLabel);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "AddProductForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AddProductForm";
            ((System.ComponentModel.ISupportInitialize)priceNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)amountNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)pagesNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)yearNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)isbnNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)productPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nameLabel;
        private TextBox nameTextBox;
        private TextBox authorTextBox;
        private Label authorLabel;
        private Label yearLabel;
        private TextBox descriptionTextBox;
        private Label descriptionLabel;
        private Label priceLabel;
        private Label amountLabel;
        private Label isbnLabel;
        private NumericUpDown priceNumericUpDown;
        private NumericUpDown amountNumericUpDown;
        private Button cancelButton;
        private Button saveButton;
        private Label pagesLabel;
        private TextBox languageTextBox;
        private Label languageLabel;
        private NumericUpDown pagesNumericUpDown;
        private NumericUpDown yearNumericUpDown;
        private NumericUpDown isbnNumericUpDown;
        private PictureBox productPictureBox;
        private Button addPictureButton;
        private Button removePictureButton;
    }
}