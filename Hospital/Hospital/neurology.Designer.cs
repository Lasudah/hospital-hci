namespace Hospital
{
    partial class neurology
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(neurology));
            button5 = new Button();
            button2 = new Button();
            panel2 = new Panel();
            panel1 = new Panel();
            button4 = new Button();
            button3 = new Button();
            button14 = new Button();
            SuspendLayout();
            // 
            // button5
            // 
            button5.BackColor = Color.Red;
            button5.Location = new Point(1213, 12);
            button5.Name = "button5";
            button5.Size = new Size(88, 50);
            button5.TabIndex = 13;
            button5.Text = "Logg ut";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources.Flag_of_Norway_svg;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Location = new Point(1095, 12);
            button2.Name = "button2";
            button2.Size = new Size(82, 52);
            button2.TabIndex = 14;
            button2.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(936, 104);
            panel2.Name = "panel2";
            panel2.Size = new Size(352, 336);
            panel2.TabIndex = 15;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Zoom;
            panel1.Location = new Point(49, 81);
            panel1.Name = "panel1";
            panel1.Size = new Size(804, 658);
            panel1.TabIndex = 16;
            // 
            // button4
            // 
            button4.BackColor = Color.ForestGreen;
            button4.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(988, 484);
            button4.Name = "button4";
            button4.Size = new Size(276, 89);
            button4.TabIndex = 17;
            button4.Text = "Sjekke inn";
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Red;
            button3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(988, 606);
            button3.Name = "button3";
            button3.Size = new Size(268, 89);
            button3.TabIndex = 18;
            button3.Text = "Logg ut";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button14
            // 
            button14.BackgroundImage = (Image)resources.GetObject("button14.BackgroundImage");
            button14.BackgroundImageLayout = ImageLayout.Stretch;
            button14.Location = new Point(21, 12);
            button14.Name = "button14";
            button14.Size = new Size(82, 52);
            button14.TabIndex = 32;
            button14.UseVisualStyleBackColor = true;
            button14.Click += button14_Click;
            // 
            // neurology
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.background;
            ClientSize = new Size(1313, 786);
            Controls.Add(button14);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(button2);
            Controls.Add(button5);
            Name = "neurology";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "neurology";
            ResumeLayout(false);
        }

        #endregion

        private Button button5;
        private Button button2;
        private Panel panel2;
        private Panel panel1;
        private Button button4;
        private Button button3;
        private Button button14;
    }
}