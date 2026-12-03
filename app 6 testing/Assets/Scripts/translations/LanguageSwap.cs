using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanguageSwap : MonoBehaviour
{
    public static string Current
    {
        get => PlayerPrefs.GetString("LANG", "EN"); // default EN
        set => PlayerPrefs.SetString("LANG", value);
    }
}
