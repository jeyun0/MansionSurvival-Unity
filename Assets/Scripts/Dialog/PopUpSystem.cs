using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopUpSystem : MonoBehaviour
{
    public GameObject dialogCanvas;
    static GameObject popUpBox;
    static GameObject alertDialog;
    static GameObject errorDialog;
    static Text sockerrText;
    static Text alertText;

    void Awake()
    {
        DontDestroyOnLoad(this);
    }
    void Start()
    {
        popUpBox = dialogCanvas.transform.GetChild(0).gameObject;
        alertDialog = dialogCanvas.transform.GetChild(1).gameObject;
        errorDialog = dialogCanvas.transform.GetChild(2).gameObject;
        alertText = alertDialog.transform.GetChild(0).GetComponent<Text>();
        sockerrText = errorDialog.transform.GetChild(0).GetComponent<Text>();
    }
    public static void PopUpSocketError(string text)
    {
        if (UserData.disconnected)
            return;
        sockerrText.text = text;
        popUpBox.gameObject.SetActive(true);
        errorDialog.gameObject.SetActive(true);
    }
    public static void PopUpNick()
    {
        popUpBox.gameObject.SetActive(true);
        popUpBox.transform.GetChild(0).gameObject.SetActive(true);
    }
    public static void PopUpAlert(string text)
    {
        alertText.text = text;
        popUpBox.gameObject.SetActive(true);
        alertDialog.gameObject.SetActive(true);
    }
    public static void PopUpQuit()
    {
        popUpBox.gameObject.SetActive(true);
        popUpBox.transform.GetChild(10).gameObject.SetActive(true);
    }
}
