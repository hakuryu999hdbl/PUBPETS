using System.Collections.Generic;
namespace Blackjack_Game
{
    [System.Serializable]
    public class CardDeck
    {
        private List<CardData> cards;
        private int _deckCount;
        public CardDeck(int deckCount)
        {
            _deckCount = deckCount;
            Shuffle(_deckCount);
        }

        public void Shuffle(int deckCount)
        {
            cards = new List<CardData>(52 * deckCount);

            do
            {
                AddDeck();
                // DebugDeck();

                deckCount--;
            } while (deckCount > 0);

            RandomiseDeck(); // << Randomize Deck
        }

        // Player receives slots 0 and 2. Leave both dealer cards in place.
        public void PrepareStrongOpening()
        {
            int roll = UnityEngine.Random.Range(0, 100);
            int partner = roll < 20 ? 9 : roll < 60 ? 10 : 1; // 19, 20, Blackjack
            if (!TryPrepareOpening(partner))
            {
                ShuffleNow();
                TryPrepareOpening(partner);
            }
        }

        private bool TryPrepareOpening(int partner)
        {
            if (cards.Count < 4) return false;
            int ten = -1, other = -1;
            for (int i = 0; i < cards.Count; i++)
            {
                if (i == 1 || i == 3) continue;
                int value = cards[i].GetValue();
                if (ten < 0 && value == 10) ten = i;
                else if (other < 0 && value == partner) other = i;
                if (ten < 0 || other < 0) continue;

                if (UnityEngine.Random.Range(0, 2) == 0)
                    (ten, other) = (other, ten);
                (cards[0], cards[ten]) = (cards[ten], cards[0]);
                if (other == 0) other = ten;
                (cards[2], cards[other]) = (cards[other], cards[2]);
                return true;
            }
            return false;
        }

        public CardData GetCard()
        {
            CardData card = cards[0];
            cards.RemoveAt(0);

            if (cards.Count == 0)
            {
                Shuffle(_deckCount);
            }

            return card;
        }

        public CardData PeekCard()
        {
            if (cards.Count == 0)
            {
                Shuffle(_deckCount);
            }
            return cards[0];  // 返回顶部的卡片但不移除它
        }//手动修改，看下一张牌


        public CardData PeekSecondNextCard()
        {
            if (cards.Count == 0)
            {
                Shuffle(_deckCount);
            }
            return cards[1];  // 返回顶部第二张卡片但不移除它
        }//手动修改，看下下张牌


        public void BurnTopCard()
        {
            GetCard();
        }//手动修改，去掉牌堆第一张卡


        public void ShuffleNow()
        {
            Shuffle(_deckCount);

        }//手动修改，直接洗牌



        private void AddDeck()
        {
            var suits = (CardData.Suit[])System.Enum.GetValues(typeof(CardData.Suit));
            var ranks = (CardData.Rank[])System.Enum.GetValues(typeof(CardData.Rank));

            foreach (var s in suits)
            {
                foreach (var r in ranks)
                {
                    var card = new CardData(s, r);
                    cards.Add(card);
                }
            }
        }

        private void DebugDeck()
        {
            cards.Add(new CardData(0, 4));
            cards.Add(new CardData(0, 0));
            cards.Add(new CardData(0, 3));
            cards.Add(new CardData(0, 10));

            cards.Add(new CardData(0, 10));
            cards.Add(new CardData(0, 10));
            cards.Add(new CardData(0, 10));
            cards.Add(new CardData(0, 4));
        }

        private void RandomiseDeck()
        {
            FisherYatesCardDeckShuffle(cards);
        }

        private static List<CardData> FisherYatesCardDeckShuffle(List<CardData> aList)
        {
            System.Random _random = new System.Random();

            CardData myGO;

            int n = aList.Count;
            for (int i = 0; i < n; i++)
            {
                // NextDouble returns a random number between 0 and 1.
                // ... It is equivalent to Math.random() in Java.
                int r = i + (int)(_random.NextDouble() * (n - i));
                myGO = aList[r];
                aList[r] = aList[i];
                aList[i] = myGO;
            }

            return aList;
        }
    }
}
