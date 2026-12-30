namespace KnygynasProjektas
{
    partial class CreateGroupForm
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
            createGroupButton = new Button();
            groupDiscountLabel = new Label();
            groupNameLabel = new Label();
            groupNameText = new TextBox();
            discountNumericUpDown = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)discountNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(301, 245);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(120, 43);
            cancelButton.TabIndex = 32;
            cancelButton.Text = "Atšaukti";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // createGroupButton
            // 
            createGroupButton.Location = new Point(168, 245);
            createGroupButton.Name = "createGroupButton";
            createGroupButton.Size = new Size(120, 43);
            createGroupButton.TabIndex = 31;
            createGroupButton.Text = "Išsaugoti";
            createGroupButton.UseVisualStyleBackColor = true;
            createGroupButton.Click += createGroupButton_Click;
            // 
            // groupDiscountLabel
            // 
            groupDiscountLabel.AutoSize = true;
            groupDiscountLabel.Location = new Point(168, 110);
            groupDiscountLabel.Name = "groupDiscountLabel";
            groupDiscountLabel.Size = new Size(261, 28);
            groupDiscountLabel.TabIndex = 30;
            groupDiscountLabel.Text = "Nuolaida grupės nariamas %";
            // 
            // groupNameLabel
            // 
            groupNameLabel.AutoSize = true;
            groupNameLabel.Location = new Point(168, 14);
            groupNameLabel.Name = "groupNameLabel";
            groupNameLabel.Size = new Size(253, 28);
            groupNameLabel.TabIndex = 28;
            groupNameLabel.Text = "Naujos grupės pavadinimas";
            // 
            // groupNameText
            // 
            groupNameText.Location = new Point(169, 55);
            groupNameText.Name = "groupNameText";
            groupNameText.Size = new Size(252, 34);
            groupNameText.TabIndex = 27;
            // 
            // discountNumericUpDown
            // 
            discountNumericUpDown.Location = new Point(217, 167);
            discountNumericUpDown.Name = "discountNumericUpDown";
            discountNumericUpDown.Size = new Size(150, 34);
            discountNumericUpDown.TabIndex = 33;
            // 
            // CreateGroupForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(557, 347);
            Controls.Add(discountNumericUpDown);
            Controls.Add(cancelButton);
            Controls.Add(createGroupButton);
            Controls.Add(groupDiscountLabel);
            Controls.Add(groupNameLabel);
            Controls.Add(groupNameText);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "CreateGroupForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "CreateGroupForm";
            ((System.ComponentModel.ISupportInitialize)discountNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button cancelButton;
        private Button createGroupButton;
        private Label groupDiscountLabel;
        private Label groupNameLabel;
        private TextBox groupNameText;
        private NumericUpDown discountNumericUpDown;
    }
}