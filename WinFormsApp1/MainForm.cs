using System;
using System.Drawing;
using System.Windows.Forms;

namespace RoachHunter
{
    public partial class MainForm : Form
    {
        private PictureBox roachPictureBox;
        private Label scoreLabel;
        private System.Windows.Forms.Timer gameTimer;
        private Random random;
        private int score;

        public MainForm()
        {
            InitializeComponent();
            SetupGame();
        }

        private void SetupGame()
        {
            random = new Random();
            score = 0;

            this.Text = "Охота на таракана";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightGray;

            scoreLabel = new Label();
            scoreLabel.Text = "Счет: 0";
            scoreLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            scoreLabel.AutoSize = true;
            scoreLabel.Location = new Point(10, 10);
            this.Controls.Add(scoreLabel);

            roachPictureBox = new PictureBox();
            roachPictureBox.Size = new Size(80, 80); 
            roachPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            roachPictureBox.BackColor = Color.Transparent;
            roachPictureBox.Cursor = Cursors.Cross;
            roachPictureBox.BackColor = Color.SaddleBrown;

            roachPictureBox.MouseDown += RoachPictureBox_MouseDown;
            this.Controls.Add(roachPictureBox);

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            MoveRoach();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            MoveRoach();
        }

        private void RoachPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                score++;
                scoreLabel.Text = $"Счет: {score}";

                if (gameTimer.Interval > 200)
                {
                    gameTimer.Interval = Math.Max(200, gameTimer.Interval - 50);
                }

                MoveRoach();

                gameTimer.Stop();
                gameTimer.Start();
            }
        }

        private void MoveRoach()
        {
            int maxX = this.ClientSize.Width - roachPictureBox.Width;
            int maxY = this.ClientSize.Height - roachPictureBox.Height;

            if (maxX > 0 && maxY > 0)
            {
                int newX = random.Next(0, maxX);
                int newY = random.Next(0, maxY);

                roachPictureBox.Location = new Point(newX, newY);
            }
        }
    }
}