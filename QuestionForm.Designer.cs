namespace WinAppPDR
{
    partial class QuestionForm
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
            gbListtAnswers = new GroupBox();
            btnOneAnswer = new Button();
            pictureBox1 = new PictureBox();
            lblQuestion = new Label();
            gbListtAnswers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // gbListtAnswers
            // 
            gbListtAnswers.Controls.Add(btnOneAnswer);
            gbListtAnswers.Location = new Point(12, 12);
            gbListtAnswers.Name = "gbListtAnswers";
            gbListtAnswers.Size = new Size(413, 119);
            gbListtAnswers.TabIndex = 0;
            gbListtAnswers.TabStop = false;
            gbListtAnswers.Text = "Список питань";
            // 
            // btnOneAnswer
            // 
            btnOneAnswer.Location = new Point(18, 41);
            btnOneAnswer.Name = "btnOneAnswer";
            btnOneAnswer.Size = new Size(43, 38);
            btnOneAnswer.TabIndex = 0;
            btnOneAnswer.Text = "1";
            btnOneAnswer.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(431, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(456, 407);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblQuestion.Location = new Point(30, 309);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(63, 25);
            lblQuestion.TabIndex = 2;
            lblQuestion.Text = "label1";
            // 
            // QuestionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1052, 431);
            Controls.Add(lblQuestion);
            Controls.Add(pictureBox1);
            Controls.Add(gbListtAnswers);
            Name = "QuestionForm";
            Text = "Form1";
            Load += QuestionForm_Load;
            gbListtAnswers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbListtAnswers;
        private Button btnOneAnswer;
        private PictureBox pictureBox1;
        private Label lblQuestion;
    }
}
