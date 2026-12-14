using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Anim_Trigger : MonoBehaviour
{
    Button myButton;
    void Start()
    {
        myButton = GetComponent<Button>();
        if (myButton != null)
        {
            myButton.onClick.AddListener(OnButtonClick);
        }
    }
    void OnButtonClick()
    {
        if (myButton != null)
        {
            myButton.OnDeselect(null);
            //Debug.Log("按钮被点击！");
        }
      
    }

    public void ChipVoice()
    {
        AudioManager_2.SoundPlay(0);//手动SE音频替换,筹码放置
    }
    public void UiSelectVoice()
    {
        AudioManager_2.PlayUiSelect();
    }

    public void ButtonVoice()
    {
        AudioManager_2.SoundPlay(1);//手动SE音频替换，卡片声音
    }
    public void ClickVoice()
    {
        AudioManager_2.SoundPlay(5);//手动SE音频替换，按钮点击
    }


    public void Water_1_Voice()
    {
        AudioManager_2.SoundPlay(6);//手动SE音频替换，倒水
    }

    public void Water_2_Voice()
    {
        AudioManager_2.SoundPlay(7);//手动SE音频替换，摇晃水
    }

    public void Cup_Voice()
    {
        AudioManager_2.SoundPlay(8);//手动SE音频替换，杯子
    }

    public void SetActiveFalse()
    {
        gameObject.SetActive(false);
    }

    public void SetDestroy()
    {
       Destroy(gameObject);
    }

    //public void Dice_Voice()
    //{
    //    AudioManager_2.SoundPlay(2);//手动SE音频替换，骰子
    //}

    public void Run_Voice()
    {
        AudioManager_2.SoundPlay(4);//手动SE音频替换，失败声音
    }

    public void TimeStop() 
    {
        Time.timeScale = 0f;
    }

    public void TimeOver()
    {
        Time.timeScale = 1f;
    }



    [Header("便捷切换")]
    public List<GameObject> List; // 使用List来存储多个音乐

    bool isOn = false;

    public void SwitchOnOff()
    {
        isOn = !isOn;

        // 在这里添加更多逻辑来处理音乐的开/关
        if (isOn)
        {
            List[0].gameObject.SetActive(true);
        }
        else
        {
            List[0].gameObject.SetActive(false);
        }

    }//便捷切换



}
