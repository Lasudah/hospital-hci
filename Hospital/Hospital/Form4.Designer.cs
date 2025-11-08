namespace Hospital
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            panel1 = new Panel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            panel2 = new Panel();
            button4 = new Button();
            button14 = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Zoom;
            panel1.Location = new Point(72, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(779, 625);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Location = new Point(1213, 12);
            button1.Name = "button1";
            button1.Size = new Size(88, 50);
            button1.TabIndex = 2;
            button1.Text = "Sign out";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources.Flag_england;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Location = new Point(1101, 11);
            button2.Name = "button2";
            button2.Size = new Size(82, 52);
            button2.TabIndex = 3;
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.BackColor = Color.Red;
            button3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(973, 616);
            button3.Name = "button3";
            button3.Size = new Size(268, 89);
            button3.TabIndex = 4;
            button3.Text = "Sign out";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources.Emergencyroom;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(985, 124);
            panel2.Name = "panel2";
            panel2.Size = new Size(256, 251);
            panel2.TabIndex = 5;
            // 
            // button4
            // 
            button4.BackColor = Color.ForestGreen;
            button4.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(973, 468);
            button4.Name = "button4";
            button4.Size = new Size(268, 89);
            button4.TabIndex = 6;
            button4.Text = "Check in";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button14
            // 
            button14.BackgroundImage = (Image)resources.GetObject("button14.BackgroundImage");
            button14.BackgroundImageLayout = ImageLayout.Stretch;
            button14.Location = new Point(12, 12);
            button14.Name = "button14";
            button14.Size = new Size(82, 52);
            button14.TabIndex = 32;
            button14.UseVisualStyleBackColor = true;
            button14.Click += button14_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.background;
            ClientSize = new Size(1313, 786);
            Controls.Add(button14);
            Controls.Add(button4);
            Controls.Add(panel2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(panel1);
            Name = "Form4";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form4";
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Panel panel2;
        private Button button4;
        private Button button14;
    }
}