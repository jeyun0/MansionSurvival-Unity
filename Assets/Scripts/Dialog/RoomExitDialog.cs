using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoomExitDialog : MonoBehaviour
{
    Text title;
    Button yes;
    Button no;

    bool result = false;

    void Start()
    {
        title = transform.GetChild(0).GetComponent<Text>();
        yes = transform.GetChild(1).GetComponent<Button>();
        no = transform.GetChild(2).GetComponent<Button>();

        yes.onClick.AddListener(() =>
        {
            UserData.gameCanvas.GetComponent<Game>().Exit();
        });
        no.onClick.AddListener(() =>
        {
            UserData.gameCanvas.GetComponent<Game>().ExitCancel();
        });
    }

    void Update()
    {
        if (result != UserData.result)
        {
            result = UserData.result;
            if (UserData.result)
                title.text = "방을 나가시겠습니까?";
            else
                title.text = "게임이 진행중입니다\n생존 중에 나가면 탈주로 취급됩니다\n방을 나가시겠습니까?";
        }
    }
}
