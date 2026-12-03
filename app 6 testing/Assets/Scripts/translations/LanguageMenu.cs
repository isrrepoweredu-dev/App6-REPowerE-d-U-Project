using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanguageMenu : MonoBehaviour
{
    //[SerializeField] private string sceneToLoad = "ARScene"; // change name

    public void ChooseEN() { Choose("EN"); }
    public void ChoosePT() { Choose("PT"); }
    public void ChooseES() { Choose("ES"); }
    public void ChooseDE() { Choose("DE"); }
    public void ChooseSK() { Choose("SK"); }

    private void Choose(string lang)
    {
        LanguageSwap.Current = lang;
        //SceneManager.LoadScene(sceneToLoad);
    }
}
