using UnityEngine;

namespace Blackjack_Game
{
    internal enum BlackjackMode { AutoWin = 0, BetterCards = 1, Normal = 2 }

    internal static class BlackjackSettings
    {
        private const string Key = "Setting_BlackjackMode";

        public static BlackjackMode Mode
        {
            get
            {
                int value = PlayerPrefs.GetInt(Key, (int)BlackjackMode.BetterCards);
                return value >= 0 && value <= 2 ? (BlackjackMode)value : BlackjackMode.BetterCards;
            }
            set
            {
                PlayerPrefs.SetInt(Key, (int)value);
                PlayerPrefs.Save();
            }
        }
    }
}
