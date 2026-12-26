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
            label1 = new Label();
            button5 = new Button();
            button4 = new Button();
            textBoxGroupName = new TextBox();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(423, 82);
            label1.Name = "label1";
            label1.Size = new Size(137, 28);
            label1.TabIndex = 0;
            label1.Text = "group control";
            // 
            // button5
            // 
            button5.Location = new Point(438, 433);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 23;
            button5.Text = "delete";
            button5.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(438, 368);
            button4.Name = "button4";
            button4.Size = new Size(94, 44);
            button4.TabIndex = 22;
            button4.Text = "add";
            button4.UseVisualStyleBackColor = true;
            // 
            // textBoxGroupName
            // 
            textBoxGroupName.Location = new Point(409, 138);
            textBoxGroupName.Name = "textBoxGroupName";
            textBoxGroupName.Size = new Size(125, 34);
            textBoxGroupName.TabIndex = 21;
            // 
            // button3
            // 
            button3.Location = new Point(440, 286);
            button3.Name = "button3";
            button3.Size = new Size(94, 46);
            button3.TabIndex = 20;
            button3.Text = "delete";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(440, 207);
            button2.Name = "button2";
            button2.Size = new Size(94, 43);
            button2.TabIndex = 19;
            button2.Text = "create";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(581, 201);
            button1.Name = "button1";
            button1.Size = new Size(94, 49);
            button1.TabIndex = 18;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(567, 138);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 34);
            textBox1.TabIndex = 17;
            // 
            // UCAdminGroups
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(textBoxGroupName);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "UCAdminGroups";
            Size = new Size(1100, 600);
            Load += UCAdminGroups_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button5;
        private Button button4;
        private TextBox textBoxGroupName;
        private Button button3;
        private Button button2;
        private Button button1;
        private TextBox textBox1;
    }
}
