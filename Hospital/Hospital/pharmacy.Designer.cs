namespace Hospital
{
    partial class pharmacy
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pharmacy));
            panel1 = new Panel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            panel2 = new Panel();
            button5 = new Button();
            button14 = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Zoom;
            panel1.Location = new Point(61, 74);
            panel1.Name = "panel1";
            panel1.Size = new Size(798, 682);
            panel1.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Location = new Point(1324, 12);
            button1.Name = "button1";
            button1.Size = new Size(88, 50);
            button1.TabIndex = 3;
            button1.Text = "Signera ut";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources.Flag_of_Sweden_svg;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Location = new Point(1102, 12);
            button2.Name = "button2";
            button2.Size = new Size(82, 52);
            button2.TabIndex = 4;
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.BackColor = Color.Red;
            button3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(974, 610);
            button3.Name = "button3";
            button3.Size = new Size(268, 89);
            button3.TabIndex = 9;
            button3.Text = "Signera ut";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.ForestGreen;
            button4.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(974, 476);
            button4.Name = "button4";
            button4.Size = new Size(268, 89);
            button4.TabIndex = 10;
            button4.Text = "Checka in";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Location = new Point(933, 102);
            panel2.Name = "panel2";
            panel2.Size = new Size(352, 336);
            panel2.TabIndex = 11;
            // 
            // button5
            // 
            button5.BackColor = Color.Red;
            button5.Location = new Point(1213, 12);
            button5.Name = "button5";
            button5.Size = new Size(88, 50);
            button5.TabIndex = 12;
            button5.Text = "Signera ut";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button14
            // 
            button14.BackgroundImage = (Image)resources.GetObject("button14.BackgroundImage");
            button14.BackgroundImageLayout = ImageLayout.Stretch;
            button14.Location = new Point(28, 10);
            button14.Name = "button14";
            button14.Size = new Size(82, 52);
            button14.TabIndex = 32;
            button14.UseVisualStyleBackColor = true;
            button14.Click += button14_Click;
            // 
            // pharmacy
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.background;
            ClientSize = new Size(1313, 786);
            Controls.Add(button14);
            Controls.Add(button5);
            Controls.Add(panel2);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(panel1);
            Name = "pharmacy";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "pharmacy";
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Panel panel2;
        private Button button5;
        private Button button14;
    }
}