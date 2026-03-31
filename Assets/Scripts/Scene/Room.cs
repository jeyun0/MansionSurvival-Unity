using System.Collections; 
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using AdvancedInputFieldPlugin;
using Newtonsoft.Json.Linq;

public class Room : MonoBehaviour
{
    public GameObject BottomPanel;
    public GameObject TypePanel;
    public GameObject MiddlePanel;
    public GameObject TopPanel;
    public AdvancedInputField ChatType;
    public Button SendButton;
    public Button HelpButton;
    public Button ExitButton;
    public Button SettingButton;
    bool keyboardSetting = false;
    bool keyboardMeasure = false;
    TCPSocket sock;

    int keyboardCount = 0;
    void Start()
    {
        sock = GameObject.Find("SocketClient").GetComponent<TCPSocket>();
        UserData.chatContent = MiddlePanel.transform.GetChild(0).GetChild(0).GetChild(0).gameObject;
        UserData.chatType = ChatType;
        UserData.canvasWidth = GetComponent<RectTransform>().rect.width;
        UserData.canvasHeight = GetComponent<RectTransform>().rect.height;
        SendButton.onClick.AddListener(() =>
        {
            ChatSend();
        });
        HelpButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(6).gameObject.SetActive(true);
        });
        ExitButton.onClick.AddListener(() =>
        {
            JObject send = new JObject
            {
                { "type", CTSHeader.ROOM_EXIT }
            };
            sock.Send(send);
        });

        BottomPanel.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, UserData.canvasHeight - TopPanel.GetComponent<RectTransform>().sizeDelta.y - TypePanel.GetComponent<RectTransform>().sizeDelta.y - MiddlePanel.GetComponent<RectTransform>().sizeDelta.y);
        BottomPanel.GetComponent<GridLayoutGroup>().cellSize = new Vector2(UserData.canvasWidth / 2, (UserData.canvasHeight - TopPanel.GetComponent<RectTransform>().sizeDelta.y - TypePanel.GetComponent<RectTransform>().sizeDelta.y - MiddlePanel.GetComponent<RectTransform>().sizeDelta.y) / 4);
        UserData.chatContent.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 50);
    }
    public void ChatSend(string result, EndEditReason reason)
    {
        if (reason == EndEditReason.KEYBOARD_DONE)
        {
            if (ChatType.GetText().Trim().Equals("")) return;

            ChatType.ShouldBlockDeselect = true;
            ChatSend();
        }
    }
    public void ChatSend()
    {
        string text = ChatType.GetText();
        if (text.Trim().Equals("")) return;
        if (text.Length > 20 && text.Length <= 40)
        {
            text = text.Substring(0, 20) + "\n" + text.Substring(20, text.Length - 20);
        }
        else if (text.Length > 40 && text.Length <= 60)
        {
            text = text.Substring(0, 20) + "\n" + text.Substring(20, 20) + "\n" + text.Substring(40, text.Length - 40);
        }

        JObject send = new JObject
            {
                { "type", CTSHeader.CHAT },
                { "text", text }
            };

        sock.Send(send);
        ChatType.SetText("");
    }

    private void Update()
    {
        if (!keyboardSetting)
        {
            if (UserData.keyboardHeight == 0)
            {
                keyboardMeasure = true;
            }

            if (keyboardMeasure)
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                    using (AndroidJavaClass UnityClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    {
                        AndroidJavaObject View = UnityClass.GetStatic<AndroidJavaObject>("currentActivity").Get<AndroidJavaObject>("mUnityPlayer").Call<AndroidJavaObject>("getView");
                        using (AndroidJavaObject Rct = new AndroidJavaObject("android.graphics.Rect"))
                        {
                            View.Call("getWindowVisibleDisplayFrame", Rct);

                            float measuredHeight = Screen.height - Rct.Call<int>("height");
                            if (measuredHeight > UserData.keyboardHeight)
                            {
                                keyboardCount = 0;
                                UserData.keyboardHeight = measuredHeight * UserData.canvasHeight / Screen.height;
                            }
                            else if (UserData.keyboardHeight > 0 && measuredHeight == UserData.keyboardHeight)
                                keyboardCount++;
                        }
                    }
#endif
                if (keyboardCount >= 30)
                    keyboardMeasure = false;
            }

            if (UserData.keyboardHeight > 0 && !keyboardMeasure && !keyboardSetting)
            {
                keyboardSetting = true;
                BottomPanel.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, UserData.keyboardHeight);
                //TypePanel.GetComponent<RectTransform>().position = new Vector3(0, UserData.keyboardHeight, 0);
                BottomPanel.GetComponent<GridLayoutGroup>().cellSize = new Vector2(UserData.canvasWidth / 2, UserData.keyboardHeight / 4);

                float mid_height = UserData.canvasHeight - TopPanel.transform.GetComponent<RectTransform>().sizeDelta.y - TypePanel.transform.GetComponent<RectTransform>().sizeDelta.y - UserData.keyboardHeight;
                //MiddlePanel.GetComponent<RectTransform>().offsetMin = new Vector2(MiddlePanel.GetComponent<RectTransform>().offsetMin.x, keyboardHeight + TypePanel.transform.GetComponent<RectTransform>().sizeDelta.y);
                MiddlePanel.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
            }
        }
    }
}
