namespace Hospital
{
    partial class surgery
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(surgery));
            panel1 = new Panel();
            button1 = new Button();
            button2 = new Button();
            panel2 = new Panel();
            button4 = new Button();
            button3 = new Button();
            button14 = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources.operating_room_copy;
            panel1.BackgroundImageLayout = ImageLayout.Zoom;
            panel1.Location = new Point(59, 86);
            panel1.Name = "panel1";
            panel1.Size = new Size(778, 631);
            panel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Location = new Point(1213, 12);
            button1.Name = "button1";
            button1.Size = new Size(88, 50);
            button1.TabIndex = 3;
            button1.Text = "Sign out";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources.Flag_england;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Location = new Point(1092, 10);
            button2.Name = "button2";
            button2.Size = new Size(82, 52);
            button2.TabIndex = 4;
            button2.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources.Operatingroom;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(1017, 116);
            panel2.Name = "panel2";
            panel2.Size = new Size(256, 251);
            panel2.TabIndex = 6;
            // 
            // button4
            // 
            button4.BackColor = Color.ForestGreen;
            button4.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(1017, 461);
            button4.Name = "button4";
            button4.Size = new Size(276, 89);
            button4.TabIndex = 7;
            button4.Text = "Check in";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Red;
            button3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(1017, 595);
            button3.Name = "button3";
            button3.Size = new Size(268, 89);
            button3.TabIndex = 8;
            button3.Text = "Sign out";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button14
            // 
            button14.BackgroundImage = (Image)resources.GetObject("button14.BackgroundImage");
            button14.BackgroundImageLayout = ImageLayout.Stretch;
            button14.Location = new Point(22, 12);
            button14.Name = "button14";
            button14.Size = new Size(82, 52);
            button14.TabIndex = 32;
            button14.UseVisualStyleBackColor = true;
            button14.Click += button14_Click;
            // 
            // surgery
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.background;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1313, 786);
            Controls.Add(button14);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(panel2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(panel1);
            Name = "surgery";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "surgery";
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Button button2;
        private Panel panel2;
        private Button button4;
        private Button button3;
        private Button button14;
    }
}