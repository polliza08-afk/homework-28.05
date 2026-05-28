namespace WinAppPDR
{
    public partial class QuestionForm : Form
    {
        //Список питань
        List<string> questions = new List<string>()
        {
            "1. Яка максимальна швидкість у місті?",
            "2. Що означає цей дорожній знак?",
            "3. Хто має перевагу на перехресті?",
            "4. Чи дозволений обгін?",
            "5. На якій відстані ставиться знак?"
        };

        private void ShowQuestion(int i)
        {
            lblQuestion.Text = questions[i];

            string path = @"C:\Users\STUDENT\Downloads\Images" + (i + 1) + ".jpg";

            if (File.Exists(path))
            {
                pictureBox1.Image = Image.FromFile(path);
            }
            else
            {
                MessageBox.Show("Не знайдено фото: " + path);
                pictureBox1.Image = null;
            }
        }

        public QuestionForm()
        {
            InitializeComponent();
        }

        private void QuestionForm_Load(object sender, EventArgs e)
        {
            int count = 5;
            int posX = 20;

            for (int i = 0; i < count; i++)
            {
                int number = i;

                var btnTemp = new Button();
                btnTemp.Location = new Point(posX, 41);
                btnTemp.Name = "btnQuestion" + (number + 1);
                btnTemp.Size = new Size(43, 38);
                btnTemp.Text = (number + 1).ToString();

                btnTemp.Click += (s, ev) =>
                {
                    //Показує питання
                    lblQuestion.Text = questions[number];

                    //Показує фото
                    pictureBox1.Image =
                        Image.FromFile($"Images/{number + 1}.jpg");

                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                };

                gbListtAnswers.Controls.Add(btnTemp);

                posX += 80;
            }
        }
    }
}