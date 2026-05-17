using System.Drawing;

namespace VRPO_5
{
    internal interface ISlotView
    {
        int BetValue { get; }
        void SetImage(int slot, Image image);
        void UpdateScore(int score);
        void UpdateBet(int bet);
        void ShowMessage(string text);
        void SetBetMaximum(int max);
    }
}
