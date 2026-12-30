namespace KnygynasProjektas
{
    partial class UCCustomerMain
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
            storeControlRadioButton = new RadioButton();
            cartRadioButton = new RadioButton();
            logOffButton = new Button();
            ucCustomerProducts1 = new UCCustomerProducts();
            ucCustomerCart1 = new UCCustomerCart();
            SuspendLayout();
            // 
            // storeControlRadioButton
            // 
            storeControlRadioButton.Appearance = Appearance.Button;
            storeControlRadioButton.AutoSize = true;
            storeControlRadioButton.Location = new Point(4, 3);
            storeControlRadioButton.Name = "storeControlRadioButton";
            storeControlRadioButton.Size = new Size(112, 38);
            storeControlRadioButton.TabIndex = 30;
            storeControlRadioButton.Text = "Paslaugos";
            storeControlRadioButton.UseVisualStyleBackColor = true;
            storeControlRadioButton.CheckedChanged += storeControlRadioButton_CheckedChanged;
            // 
            // cartRadioButton
            // 
            cartRadioButton.Appearance = Appearance.Button;
            cartRadioButton.Location = new Point(122, 3);
            cartRadioButton.Name = "cartRadioButton";
            cartRadioButton.Size = new Size(108, 38);
            cartRadioButton.TabIndex = 29;
            cartRadioButton.Text = "Krepšelis";
            cartRadioButton.TextAlign = ContentAlignment.MiddleCenter;
            cartRadioButton.UseVisualStyleBackColor = true;
            cartRadioButton.CheckedChanged += cartRadioButton_CheckedChanged;
            // 
            // logOffButton
            // 
            logOffButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logOffButton.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logOffButton.Location = new Point(1024, 3);
            logOffButton.Name = "logOffButton";
            logOffButton.Size = new Size(123, 32);
            logOffButton.TabIndex = 27;
            logOffButton.Text = "Atsijungti";
            logOffButton.UseVisualStyleBackColor = true;
            logOffButton.Click += logOffButton_Click;
            // 
            // ucCustomerProducts1
            // 
            ucCustomerProducts1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucCustomerProducts1.Location = new Point(4, 42);
            ucCustomerProducts1.Margin = new Padding(4);
            ucCustomerProducts1.Name = "ucCustomerProducts1";
            ucCustomerProducts1.Size = new Size(1142, 554);
            ucCustomerProducts1.TabIndex = 31;
            // 
            // ucCustomerCart1
            // 
            ucCustomerCart1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ucCustomerCart1.Location = new Point(4, 42);
            ucCustomerCart1.Margin = new Padding(4);
            ucCustomerCart1.Name = "ucCustomerCart1";
            ucCustomerCart1.Size = new Size(1142, 554);
            ucCustomerCart1.TabIndex = 32;
            // 
            // UCCustomerMain
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ucCustomerCart1);
            Controls.Add(ucCustomerProducts1);
            Controls.Add(storeControlRadioButton);
            Controls.Add(cartRadioButton);
            Controls.Add(logOffButton);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UCCustomerMain";
            Size = new Size(1150, 600);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton storeControlRadioButton;
        private RadioButton cartRadioButton;
        private Button logOffButton;
        private UCCustomerProducts ucCustomerProducts1;
        private UCCustomerCart ucCustomerCart1;
    }
}
