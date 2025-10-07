namespace TranslatorApp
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
            label1 = new Label();
            tbEnglish = new TextBox();
            button1 = new Button();
            tbTranslation = new TextBox();
            label2 = new Label();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 14);
            label1.Name = "label1";
            label1.Size = new Size(159, 20);
            label1.TabIndex = 0;
            label1.Text = "Enter English text here:";
            // 
            // tbEnglish
            // 
            tbEnglish.Location = new Point(19, 38);
            tbEnglish.Multiline = true;
            tbEnglish.Name = "tbEnglish";
            tbEnglish.ScrollBars = ScrollBars.Vertical;
            tbEnglish.Size = new Size(483, 150);
            tbEnglish.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(19, 380);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "&Translate";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tbTranslation
            // 
            tbTranslation.Location = new Point(19, 214);
            tbTranslation.Multiline = true;
            tbTranslation.Name = "tbTranslation";
            tbTranslation.ReadOnly = true;
            tbTranslation.ScrollBars = ScrollBars.Vertical;
            tbTranslation.Size = new Size(483, 150);
            tbTranslation.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 191);
            label2.Name = "label2";
            label2.Size = new Size(143, 20);
            label2.TabIndex = 3;
            label2.Text = "Pig Latin translation:";
            // 
            // button2
            // 
            button2.Location = new Point(119, 380);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 5;
            button2.Text = "&Clear";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(408, 380);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 6;
            button3.Text = "E&xit";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 423);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(tbTranslation);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(tbEnglish);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pig Latin Translator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbEnglish;
        private Button button1;
        private TextBox tbTranslation;
        private Label label2;
        private Button button2;
        private Button button3;
    }
}
