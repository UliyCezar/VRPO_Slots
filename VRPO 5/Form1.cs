using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

namespace VRPO_5
{
    public partial class Form1 : Form, ISlotView
    {
        SlotPresenter presenter;
        public Form1()
        {
            InitializeComponent();

            Image[] slotImages = new Image[]
            {
                Properties.Resources.Apple,
                Properties.Resources.Banana,
                Properties.Resources.Cherry,
                Properties.Resources.Grape,
                Properties.Resources.Orange,
                Properties.Resources.Peach,
                Properties.Resources.Pear
            };

            presenter = new SlotPresenter(this, slotImages);
        }

        public void SetImage(int slot, Image image)
        {
            switch (slot)
            {
                case 1:
                    pb1.Image = image;
                    break;
                case 2:
                    pb2.Image = image;
                    break;
                case 3:
                    pb3.Image = image;
                    break;
            }
        }

        public int BetValue { get { return (int)betNumericUpDown.Value; } }

        public void UpdateScore(int score) { scoreMeter.Text = score.ToString(); }

        public void UpdateBet(int bet) { betNumericUpDown.Value = bet; }

        public void SetBetMaximum (int score) { betNumericUpDown.Value = score; }

        public void ShowMessage (string message) { messageLabel.Text = message; }

        private void AllIntimer_Tick(object sender, EventArgs e)
        {
            if (allinbutton.BackColor == Color.Red)
            {
                allinbutton.BackColor = Color.Yellow;
                allinbutton.ForeColor = Color.Red;
            }
            else
            {
                allinbutton.BackColor = Color.Red;
                allinbutton.ForeColor = Color.Yellow;
            }
        }

        private void spinButton_Click(object sender, EventArgs e)
        {
            presenter.StartSpin();
        }

        private void allinbutton_Click(object sender, EventArgs e)
        {
            presenter.AllIn();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            presenter.SaveGame();
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            presenter.LoadGame();
        }
    }
}
