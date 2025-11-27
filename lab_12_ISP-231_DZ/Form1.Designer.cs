namespace lab_12_ISP_231_DZ
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            clicklabel = new Label();
            timerlabel = new Label();
            clickButton = new Button();
            resetButton = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // clicklabel
            // 
            clicklabel.AutoSize = true;
            clicklabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            clicklabel.Location = new Point(74, 114);
            clicklabel.Name = "clicklabel";
            clicklabel.Size = new Size(117, 25);
            clicklabel.TabIndex = 0;
            clicklabel.Text = "Нажатий: 0";
            // 
            // timerlabel
            // 
            timerlabel.AutoSize = true;
            timerlabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            timerlabel.Location = new Point(74, 63);
            timerlabel.Name = "timerlabel";
            timerlabel.Size = new Size(104, 25);
            timerlabel.TabIndex = 1;
            timerlabel.Text = "Время: 10";
            timerlabel.Click += timerlabel_Click;
            // 
            // clickButton
            // 
            clickButton.BackgroundImage = (Image)resources.GetObject("clickButton.BackgroundImage");
            clickButton.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            clickButton.Location = new Point(74, 183);
            clickButton.Name = "clickButton";
            clickButton.Size = new Size(198, 163);
            clickButton.TabIndex = 2;
            clickButton.Text = "ЖМИ СЮДА!";
            clickButton.UseVisualStyleBackColor = true;
            clickButton.Click += clickButton_Click;
            // 
            // resetButton
            // 
            resetButton.Location = new Point(326, 210);
            resetButton.Name = "resetButton";
            resetButton.Size = new Size(171, 78);
            resetButton.TabIndex = 3;
            resetButton.Text = "Reset";
            resetButton.UseVisualStyleBackColor = true;
            resetButton.Click += resetButton_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(605, 390);
            Controls.Add(resetButton);
            Controls.Add(clickButton);
            Controls.Add(timerlabel);
            Controls.Add(clicklabel);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label clicklabel;
        private Label timerlabel;
        private Button clickButton;
        private Button resetButton;
        private System.Windows.Forms.Timer timer1;
    }
}
