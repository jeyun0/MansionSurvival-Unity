using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameHelpDialog : MonoBehaviour
{
    public Button BackBtn;
    public Button CloseBtn;

    void Start()
    {
        BackBtn.onClick.AddListener(() =>
        {
            transform.parent.GetChild(6).gameObject.SetActive(true);
            gameObject.SetActive(false);
        });
        CloseBtn.onClick.AddListener(() =>
        {
            transform.parent.gameObject.SetActive(false);
            gameObject.SetActive(false);
        });
    }
}
