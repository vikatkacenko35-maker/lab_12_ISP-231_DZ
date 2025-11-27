namespace lab_12_ISP_231_DZ
{
    public partial class Form1 : Form
    {
        int score = 0;
        int timeLeft;
        const int initialTime = 10;
        bool gameActive = false;
        public Form1()
        {
            InitializeComponent();
            timeLeft = initialTime;
            score = 0;
            gameActive = false;
            clicklabel.Text = "Нажатий: " + score;
            timerlabel.Text = "Время: " + timeLeft;
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                timerlabel.Text = "Время: " + timeLeft;
            }

            if (timeLeft <= 0)
            {
                timer1.Stop();
                gameActive = false;
                clickButton.Enabled = false;

            }
        }

        private void clickButton_Click(object sender, EventArgs e)
        {
            if (!gameActive)
            {
                gameActive = true;
                timer1.Start();
            }

            if (timeLeft > 0)
            {
                score++;
                clicklabel.Text = "Нажатий: " + score;
            }
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            timeLeft = initialTime;
            score = 0;
            gameActive = false;
            clicklabel.Text = "Нажатий: " + score;
            timerlabel.Text = "Время: " + timeLeft;

            clickButton.Enabled = true;
        }

        private void timerlabel_Click(object sender, EventArgs e)
        {

        }
    }
}
