using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class language : MonoBehaviour
{
    public static event Action Changed;

    public string J;
    public string C_1;
    public string C_2;
    public string E;
    public string K;
    public bool isTyped = false;

    private Text targetText;
    private Coroutine typing;

    public static void SetLanguage(int index)
    {
        if (index < 0 || index > 4 || PlayerPrefs.GetInt("language") == index)
            return;

        PlayerPrefs.SetInt("language", index);
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    public void OnEnable()
    {
        targetText = GetComponent<Text>();
        Changed += RefreshImmediately;

        string text = GetLocalizedText();
        if (isTyped)
            typing = StartCoroutine(ShowText(text));
        else
            targetText.text = text;
    }

    private void OnDisable()
    {
        Changed -= RefreshImmediately;
        StopTyping();
    }

    private void RefreshImmediately()
    {
        StopTyping();
        targetText.text = GetLocalizedText();
    }

    private void StopTyping()
    {
        if (typing == null)
            return;

        StopCoroutine(typing);
        typing = null;
    }

    private string GetLocalizedText()
    {
        switch (PlayerPrefs.GetInt("language"))
        {
            case 0: return J;
            case 1: return C_1;
            case 2: return C_2;
            case 4: return K;
            default: return E;
        }
    }

    private IEnumerator ShowText(string text)
    {
        for (int length = 0; length <= text.Length; length++)
        {
            targetText.text = text.Substring(0, length);
            yield return new WaitForSeconds(0.05f);
        }

        typing = null;
    }
}
