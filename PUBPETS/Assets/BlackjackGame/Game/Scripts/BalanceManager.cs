using UnityEngine;
using DG.Tweening;
using TMPro;
namespace Blackjack_Game
{
    public class BalanceManager : MonoBehaviour
    {
        //手动修改
        private float balance = 0;

        public float initialBalance = 1000;
        public TMP_Text balanceText;

        private static BalanceManager _Instance;

        private void Awake()
        {
            _Instance = this;
        }

        void Start()
        {
            SaveData data = SaveManager.LoadGame(GameFlowData.CurrentPlayer);
            float storedBalance = data.balance;

            //float storedBalance = PlayerPrefs.GetFloat("BalanceKey", initialBalance);【Json存档修改】



            //Debug.Log("黑杰克【最开始读取】，目前储存的余额数量: " + storedBalance);
            SetBalance(storedBalance);
            //Debug.Log("黑杰克【最开始设置】完成，目前储存的余额数量: " + balance);


        }

        public static void ChangeBalance(float value)
        {
            ApplyBalanceChange(value, false);
        }

        public static void CreditTavernIncome(float value)
        {
            if (value > 0)
                ApplyBalanceChange(value, true);
        }

        private static void ApplyBalanceChange(float value, bool tavernIncome)
        {
            if (!tavernIncome && value > 0 && GameManager.GameActive)//只有游戲中活得籌碼才可以改變生命值
            {
                GameManager.ChangeHealth(-value,true);
            }


            _Instance.balance += value;
            //_Instance.balanceText.text = "<color=yellow>Balance</color> " + _Instance.balance.ToString();
            _Instance.balanceText.text = _Instance.balance.ToString();


            // ✅ 写入 SaveSystem 的存档中
            SaveData data = SaveManager.LoadGame(GameFlowData.CurrentPlayer);
            data.balance = _Instance.balance;
            // 收入与换日标记一起存档。多笔收入和正常结束一天共用同一标记。
            if (tavernIncome && !data.HasCleared)
                data.TavernNightCompleted = true;
            SaveManager.SaveGame(data);
            //PlayerPrefs.SetFloat("BalanceKey", _Instance.balance);【Json存档修改】

            //Debug.Log("黑杰克【赌博/押注】完成，目前储存的余额数量" + _Instance.balance);


            if (_Instance.gameManager != null) 
            {
                //结算画面的总收益
                _Instance.gameManager.revenue += value;
                _Instance.gameManager.Revenue_2.text = _Instance.gameManager.revenue.ToString();//时刻更新
            }


        }

        public GameManager gameManager;


        public void SetBalance(float value)
        {

            //DOTween.To(() => _Instance.balance, x => _Instance.balance = x, value, .5f).OnUpdate(() =>
            //{
            //    _Instance.balanceText.text = "<color=yellow>Balance</color> " + _Instance.balance.ToString();
            //});



            _Instance.balance = value;
            //_Instance.balanceText.text = "<color=yellow>Balance</color> " + _Instance.balance.ToString();
            _Instance.balanceText.text = _Instance.balance.ToString();

            // ✅ 写入存档中
            SaveData data = SaveManager.LoadGame(GameFlowData.CurrentPlayer);
            data.balance = _Instance.balance;
            SaveManager.SaveGame(data);
            //PlayerPrefs.SetFloat("BalanceKey", _Instance.balance);【Json存档修改】

            //Debug.Log("黑杰克【重置】完成，目前储存的余额数量" + _Instance.balance);
        }


        public static double GetBalance()
        {
            return _Instance.balance;
        }



    }
}
