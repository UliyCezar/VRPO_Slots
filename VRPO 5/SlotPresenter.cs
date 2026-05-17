using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace VRPO_5
{
    internal class SlotPresenter
    {
        private ISlotView view;
        private SlotModel model;

        private Timer timer;
        private Stopwatch picWatch;
        private bool isSpinning = false;
        private Image[] slotImages;

        public SlotPresenter(ISlotView view, Image[] slotImages)
        {
            this.view = view;
            this.slotImages = slotImages;

            model = new SlotModel();
            picWatch = new Stopwatch();
            timer = new Timer();
            timer.Interval = 100;
            timer.Tick += Timer_Tick;

            view.UpdateScore(model.Score);
        }

        public void StartSpin()
        {
            model.Bet = view.BetValue;

            if (model.Bet <= 0)
            {
                view.ShowMessage("Сделайте ставку.");
                return;
            }

            if (model.Bet > model.Score)
            {
                view.ShowMessage("У вас столько нет!"); return;
            }

            model.Score -= model.Bet;

            view.UpdateScore(model.Score);

            picWatch.Restart();
            timer.Start();
            isSpinning = true;
        }

        public void AllIn()
        {
            model.Bet = model.Score;
            view.SetBetMaximum(model.Score);
            view.UpdateBet(model.Bet);
        }

        private void Timer_Tick(object sender, System.EventArgs e)
        {
            if (picWatch.ElapsedMilliseconds < 2000)
            {
                model.Result1 = model.GetRandomIndex(slotImages.Length);
                view.SetImage(1, slotImages[model.Result1]);
            }
            if (picWatch.ElapsedMilliseconds < 3000)
            {
                model.Result2 = model.GetRandomIndex(slotImages.Length);
                view.SetImage(2, slotImages[model.Result2]);
            }
            if (picWatch.ElapsedMilliseconds < 4000)
            {
                model.Result3 = model.GetRandomIndex(slotImages.Length); 
                view.SetImage(3, slotImages[model.Result3]);
            }
            if (picWatch.ElapsedMilliseconds >= 4000) 
            {
                timer.Stop();

                int win = model.CalculateWin();
                model.Score += win;

                view.UpdateScore(model.Score);
                isSpinning = false;

                view.ShowMessage(win > 0 ? $"Вы выиграли {win}!" : $"Вы проиграли. В следующий раз повезёт!");
                
                if (model.Score == 0)
                {
                    view.ShowMessage("Похоже у кого-то закончились деньги?");
                }
            }
        }

        public void SaveGame()
        {
            if (isSpinning)
            {
                view.ShowMessage("Подожди...");
                return;
            }

            SaveData data = new SaveData();
            {
                data.Score = model.Score;
                data.Bet = model.Bet;
            }
            SaveManager.Save(data);

            view.ShowMessage("Игра сохранена!");
        }

        public void LoadGame()
        {
            if (isSpinning)
            {
                view.ShowMessage("Подожди...");
                return;
            }

            SaveData data = SaveManager.Load();

            if (data == null)
            {
                view.ShowMessage("Сохранение не найдено.");
                return;
            }

            model.Score = data.Score;
            model.Bet = data.Bet;

            view.UpdateScore(model.Score);
            view.UpdateBet(model.Bet);

            view.ShowMessage("Игра загружена.");
        }
    }
}
