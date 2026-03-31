using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using AdvancedInputFieldPlugin;
using Newtonsoft.Json.Linq;
using System;
using System.Text;
using System.Linq;

public class Game : MonoBehaviour
{
    public GameObject BottomPanel;
    public GameObject ClownPanel;
    public GameObject TypePanel;
    public GameObject MiddlePanel;
    public GameObject TopPanel;
    public AdvancedInputField ChatType;
    public Button SendButton;
    public Button SkipButton;
    public Button BedButton;
    public Button StudyButton;
    public Button BathButton;
    public Button SettingButton;
    public Button HelpButton;
    public Button ExitButton;
    public Button BedSettingButton;
    public Button StudySettingButton;
    public Button BathSettingButton;
    public Button BedHelpButton;
    public Button StudyHelpButton;
    public Button BathHelpButton;
    public Button BedExitButton;
    public Button StudyExitButton;
    public Button BathExitButton;
    public GameObject gamechat;
    public GameObject dead_scrollbar;
    public GameObject deadContent;

    TCPSocket sock;
    bool keyboardMeasure = false;
    bool keyboardSetting = false;
    int keyboardCount = 0;
    int round = 0;
    int stage = 0;
    int bedroom_timer = 0;
    int study_timer = 0;
    int bathroom_timer = 0;

    int selectedUserPick = -1;
    int role = -1;
    bool isPicked = false;
    int status = 0;
    List<Vector2> arrowPosition = new List<Vector2>();
    List<Vector2> bedArrowPosition = new List<Vector2>(); // 관전용
    List<Vector2> studyArrowPosition = new List<Vector2>(); // 관전용
    List<Vector2> bathArrowPosition = new List<Vector2>(); // 관전용
    float originMidHeight = 0;
    float originTableHeight = 0;
    float tableSize = 0;
    bool dead = false;
    bool roleExpectSetting = false;
    void Start()
    {
        sock = GameObject.Find("SocketClient").GetComponent<TCPSocket>();
        UserData.gameCanvas = gameObject;
        UserData.chatType = ChatType;
        UserData.chatContent = TopPanel.transform.GetChild(0).GetChild(0).GetChild(0).gameObject;
        UserData.bedchatContent = deadContent.transform.GetChild(0).GetChild(1).GetChild(0).GetChild(0).gameObject;
        UserData.studychatContent = deadContent.transform.GetChild(1).GetChild(1).GetChild(0).GetChild(0).gameObject;
        UserData.bathchatContent = deadContent.transform.GetChild(2).GetChild(1).GetChild(0).GetChild(0).gameObject;
        UserData.canvasWidth = GetComponent<RectTransform>().rect.width;
        UserData.canvasHeight = GetComponent<RectTransform>().rect.height;
        originMidHeight = MiddlePanel.GetComponent<RectTransform>().rect.height;
        originTableHeight = MiddlePanel.transform.GetChild(2).GetComponent<RectTransform>().rect.height;
        tableSize = originTableHeight;
        UserData.status = RoomStatus.RoleAssign;

        BottomPanel.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, UserData.canvasHeight - TopPanel.GetComponent<RectTransform>().sizeDelta.y - TypePanel.GetComponent<RectTransform>().sizeDelta.y - MiddlePanel.GetComponent<RectTransform>().sizeDelta.y);
        BottomPanel.GetComponent<GridLayoutGroup>().cellSize = new Vector2(UserData.canvasWidth / 2, (UserData.canvasHeight - TopPanel.GetComponent<RectTransform>().sizeDelta.y - TypePanel.GetComponent<RectTransform>().sizeDelta.y - MiddlePanel.GetComponent<RectTransform>().sizeDelta.y) / 4);
        
        SendButton.onClick.AddListener(() =>
        {
            ChatSend();
        });

        SkipButton.onClick.AddListener(() =>
        {
            SkipButtonHandle();
        });

        BedButton.onClick.AddListener(() =>
        {
            if (!isPicked && UserData.status == RoomStatus.SelectStage)
            {
                UserData.moveStage = 1;
                BathButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                StudyButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                BedButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0.8f, 0.1f, 0.4f, 0.4f);
            }
        });
        StudyButton.onClick.AddListener(() =>
        {
            if (!isPicked && UserData.status == RoomStatus.SelectStage)
            {
                UserData.moveStage = 2;
                BathButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                BedButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                StudyButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0.8f, 0.1f, 0.4f, 0.4f);
            }
        });
        BathButton.onClick.AddListener(() =>
        {
            if (!isPicked && UserData.status == RoomStatus.SelectStage)
            {
                UserData.moveStage = 3;
                BedButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                StudyButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                BathButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0.8f, 0.1f, 0.4f, 0.4f);
            }
        });

        ExitButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(5).gameObject.SetActive(true);
        });
        HelpButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(6).gameObject.SetActive(true);
        });

        BedExitButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(5).gameObject.SetActive(true);
        });
        BedHelpButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(6).gameObject.SetActive(true);
        });

        StudyExitButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(5).gameObject.SetActive(true);
        });
        StudyHelpButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(6).gameObject.SetActive(true);
        });

        BathExitButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(5).gameObject.SetActive(true);
        });
        BathHelpButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(6).gameObject.SetActive(true);
        });
        for (int i = 0; i < 8; i++)
        {
            if (UserData.roomUsers.ContainsKey(i))
            {
                BottomPanel.transform.GetChild(i).GetChild(1).GetComponent<Text>().text = UserData.roomUsers[i].nick;
            }
        }
        #region BottomPanel 버튼 리스너
        // 역할 예상버튼
        BottomPanel.transform.GetChild(0).GetChild(0).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 0) return;
            UserData.expectUser = 0;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(3).gameObject.SetActive(true);
        });
        BottomPanel.transform.GetChild(1).GetChild(0).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 1) return;
            UserData.expectUser = 1;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(3).gameObject.SetActive(true);
        });
        BottomPanel.transform.GetChild(2).GetChild(0).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 2) return;
            UserData.expectUser = 2;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(3).gameObject.SetActive(true);
        });
        BottomPanel.transform.GetChild(3).GetChild(0).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 3) return;
            UserData.expectUser = 3;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(3).gameObject.SetActive(true);
        });
        BottomPanel.transform.GetChild(4).GetChild(0).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 4) return;
            UserData.expectUser = 4;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(3).gameObject.SetActive(true);
        });
        BottomPanel.transform.GetChild(5).GetChild(0).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 5) return;
            UserData.expectUser = 5;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(3).gameObject.SetActive(true);
        });
        BottomPanel.transform.GetChild(6).GetChild(0).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 6) return;
            UserData.expectUser = 6;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(3).gameObject.SetActive(true);
        });
        BottomPanel.transform.GetChild(7).GetChild(0).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 7) return;
            UserData.expectUser = 7;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(3).gameObject.SetActive(true);
        });

        // 방이동 예상 버튼

        BottomPanel.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 0) return;
            UserData.expectUser = 0;
            UserData.expectRound = 1;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(0).GetChild(3).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 0) return;
            UserData.expectUser = 0;
            UserData.expectRound = 2;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(0).GetChild(4).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 0) return;
            UserData.expectUser = 0;
            UserData.expectRound = 3;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });

        BottomPanel.transform.GetChild(1).GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 1) return;
            UserData.expectUser = 1;
            UserData.expectRound = 1;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(1).GetChild(3).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 1) return;
            UserData.expectUser = 1;
            UserData.expectRound = 2;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(1).GetChild(4).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 1) return;
            UserData.expectUser = 1;
            UserData.expectRound = 3;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });

        BottomPanel.transform.GetChild(2).GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 2) return;
            UserData.expectUser = 2;
            UserData.expectRound = 1;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(2).GetChild(3).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 2) return;
            UserData.expectUser = 2;
            UserData.expectRound = 2;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(2).GetChild(4).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 2) return;
            UserData.expectUser = 2;
            UserData.expectRound = 3;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });

        BottomPanel.transform.GetChild(3).GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 3) return;
            UserData.expectUser = 3;
            UserData.expectRound = 1;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(3).GetChild(3).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 3) return;
            UserData.expectUser = 3;
            UserData.expectRound = 2;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(3).GetChild(4).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 3) return;
            UserData.expectUser = 3;
            UserData.expectRound = 3;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });

        BottomPanel.transform.GetChild(4).GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 4) return;
            UserData.expectUser = 4;
            UserData.expectRound = 1;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(4).GetChild(3).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 4) return;
            UserData.expectUser = 4;
            UserData.expectRound = 2;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(4).GetChild(4).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 4) return;
            UserData.expectUser = 4;
            UserData.expectRound = 3;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });

        BottomPanel.transform.GetChild(5).GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 5) return;
            UserData.expectUser = 5;
            UserData.expectRound = 1;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(5).GetChild(3).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 5) return;
            UserData.expectUser = 5;
            UserData.expectRound = 2;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(5).GetChild(4).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 5) return;
            UserData.expectUser = 5;
            UserData.expectRound = 3;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });

        BottomPanel.transform.GetChild(6).GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 6) return;
            UserData.expectUser = 6;
            UserData.expectRound = 1;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(6).GetChild(3).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 6) return;
            UserData.expectUser = 6;
            UserData.expectRound = 2;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(6).GetChild(4).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 6) return;
            UserData.expectUser = 6;
            UserData.expectRound = 3;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });

        BottomPanel.transform.GetChild(7).GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 7) return;
            UserData.expectUser = 7;
            UserData.expectRound = 1;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(7).GetChild(3).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 7) return;
            UserData.expectUser = 7;
            UserData.expectRound = 2;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        BottomPanel.transform.GetChild(7).GetChild(4).GetComponent<Button>().onClick.AddListener(() => {
            if (UserData.myPick == 7) return;
            UserData.expectUser = 7;
            UserData.expectRound = 3;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(4).GetComponent<StageDialog>().SetUp();
        });
        #endregion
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
            text = text.Substring(0, 20) + "\n" + text.Substring(20, text.Length - 20);
        else if (text.Length > 40 && text.Length <= 60)
            text = text.Substring(0, 20) + "\n" + text.Substring(20, 20) + "\n" + text.Substring(40, text.Length - 40);

        JObject send = new JObject
            {
                { "type", CTSHeader.CHAT },
                { "text", text }
            };

        sock.Send(send);
        ChatType.SetText("");
    }

    void Update()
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
                            if (measuredHeight > 0 && measuredHeight > UserData.keyboardHeight)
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
                AdjustHeight();
            }
        }

        if (UserData.status == RoomStatus.Result) return;

        if (!roleExpectSetting && UserData.assignedRoles.Count == 8)
        {
            roleExpectSetting = true;
            if (UserData.dialogCanvas != null)
                UserData.dialogCanvas.transform.GetChild(0).GetChild(3).GetComponent<ExpectDialog>().SetUpExpectDialog();
        }

        if (role != UserData.role)
        {
            role = UserData.role;
            ShowRole();
        }

        if (!UserData.dead)
        {
            if (stage != UserData.stage || round != UserData.round)
            {
                round = UserData.round;
                stage = UserData.stage;

                if (stage == 0)
                    TopPanel.transform.GetChild(1).GetChild(1).GetComponent<Text>().text = UserData.round.ToString() + " 라운드";
                else
                    TopPanel.transform.GetChild(1).GetChild(1).GetComponent<Text>().text = UserData.round.ToString() + " 라운드 " + UserData.GetStageName(UserData.stage);

                if (stage > 0)
                {
                    MiddlePanel.GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Background/" + UserData.GetStageSpriteName(UserData.stage));
                    MiddlePanel.GetComponent<UnityEngine.UI.Image>().color = new Color(0.8f, 0.8f, 0.8f, 1f);
                }
            }

            if (UserData.stage == 1 || UserData.round == 0)
            {
                if (bedroom_timer != UserData.bedroom_timer)
                {
                    bedroom_timer = UserData.bedroom_timer;

                    TopPanel.transform.GetChild(1).GetChild(2).GetComponent<Text>().text = string.Format("{0:D2}:{1:D2}", UserData.bedroom_timer / 60, UserData.bedroom_timer % 60);
                }
            }
            else if (UserData.stage == 2)
            {
                if (study_timer != UserData.study_timer)
                {
                    study_timer = UserData.study_timer;

                    TopPanel.transform.GetChild(1).GetChild(2).GetComponent<Text>().text = string.Format("{0:D2}:{1:D2}", UserData.study_timer / 60, UserData.study_timer % 60);
                }
            }
            else if (UserData.stage == 3)
            {
                if (bathroom_timer != UserData.bathroom_timer)
                {
                    bathroom_timer = UserData.bathroom_timer;

                    TopPanel.transform.GetChild(1).GetChild(2).GetComponent<Text>().text = string.Format("{0:D2}:{1:D2}", UserData.bathroom_timer / 60, UserData.bathroom_timer % 60);
                }
            }
        }

        if (UserData.dead)
        {
            if (stage != UserData.stage || round != UserData.round)
            {
                round = UserData.round;
                stage = UserData.stage;
                deadContent.transform.GetChild(0).GetChild(3).GetChild(1).GetComponent<Text>().text = UserData.round.ToString() + " 라운드 침실";
                deadContent.transform.GetChild(1).GetChild(3).GetChild(1).GetComponent<Text>().text = UserData.round.ToString() + " 라운드 서재";
                deadContent.transform.GetChild(2).GetChild(3).GetChild(1).GetComponent<Text>().text = UserData.round.ToString() + " 라운드 욕실";
            }

            if (bedroom_timer != UserData.bedroom_timer)
            {
                bedroom_timer = UserData.bedroom_timer;

                deadContent.transform.GetChild(0).GetChild(3).GetChild(2).GetComponent<Text>().text = string.Format("{0:D2}:{1:D2}", UserData.bedroom_timer / 60, UserData.bedroom_timer % 60);
            }

            if (study_timer != UserData.study_timer)
            {
                study_timer = UserData.study_timer;

                deadContent.transform.GetChild(1).GetChild(3).GetChild(2).GetComponent<Text>().text  = string.Format("{0:D2}:{1:D2}", UserData.study_timer / 60, UserData.study_timer % 60);
            }

            if (bathroom_timer != UserData.bathroom_timer)
            {
                bathroom_timer = UserData.bathroom_timer;

                deadContent.transform.GetChild(2).GetChild(3).GetChild(2).GetComponent<Text>().text = string.Format("{0:D2}:{1:D2}", UserData.bathroom_timer / 60, UserData.bathroom_timer % 60);
            }
        }

        if (status != UserData.status)
        {
            status = UserData.status;
            if (UserData.status == RoomStatus.SelectStage)
            {
                // 체크표시 해제
                for (int i = 0; i < 8; i++)
                    BottomPanel.transform.GetChild(i).GetChild(0).GetChild(0).gameObject.SetActive(false);

                ChatWrite("다음 라운드 이동할 방을 선택해주세요", TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);

                UserData.attacked = false;
                if (!UserData.dead)
                {
                    List<GameUser> gameUsers;
                    if (UserData.stage == 1)
                        gameUsers = UserData.bedGameUsers;
                    else if (UserData.stage == 2)
                        gameUsers = UserData.studyGameUsers;
                    else
                        gameUsers = UserData.bathGameUsers;

                    foreach (Transform child in MiddlePanel.transform.GetChild(11))
                        Destroy(child.gameObject);

                    TopPanel.transform.GetChild(1).GetChild(3).GetChild(0).GetComponent<Text>().text = "확인";

                    ClownPanel.gameObject.SetActive(false);
                    BottomPanel.gameObject.SetActive(true);

                    MiddlePanel.transform.GetChild(0).gameObject.SetActive(false);
                    MiddlePanel.transform.GetChild(13).gameObject.SetActive(false);
                    MiddlePanel.transform.GetChild(1).gameObject.SetActive(true);

                    MiddlePanel.transform.GetChild(1).GetChild(0).GetChild(0).GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                    MiddlePanel.transform.GetChild(1).GetChild(1).GetChild(0).GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                    MiddlePanel.transform.GetChild(1).GetChild(2).GetChild(0).GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);

                    MiddlePanel.transform.GetChild(2).gameObject.SetActive(false);
                    MiddlePanel.transform.GetChild(3).gameObject.SetActive(false);

                    if (gameUsers.Count > 1)
                        MiddlePanel.transform.GetChild(2 + gameUsers.Count).gameObject.SetActive(false);

                    UserData.bedGameUsers.Clear();
                    UserData.studyGameUsers.Clear();
                    UserData.bathGameUsers.Clear();
                    ClearTable();
                }
                else
                {
                    //UserData.bedGameUsers.Clear();
                    //UserData.studyGameUsers.Clear();
                    //UserData.bathGameUsers.Clear();
                    //ClearTable();
                }
            }
            else if (UserData.status == RoomStatus.BeforeRound)
            {
                if (!isPicked)
                {
                    if (UserData.moveStage == 1)
                    {
                        BedButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0.8f, 0f, 0.4f);
                        StudyButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                        BathButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                    }
                    else if (UserData.moveStage == 2)
                    {
                        BedButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0.4f);
                        StudyButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0.8f, 0f, 0.4f);
                        BathButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                    }
                    else if (UserData.moveStage == 3)
                    {
                        BedButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                        StudyButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
                        BathButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0.8f, 0f, 0.4f);
                    }
                }

                if (UserData.dead)
                    ClearTable();
            }
            else if (UserData.status == RoomStatus.OnRound)
            {
                TopPanel.transform.GetChild(1).GetChild(3).GetChild(0).GetComponent<Text>().text = "스킵";
                MiddlePanel.transform.GetChild(1).gameObject.SetActive(false);
            }
            isPicked = false;
        }

        if (dead != UserData.dead)
        {
            dead = UserData.dead;
            if (UserData.dead)
            {
                MiddlePanel.transform.GetChild(2).gameObject.SetActive(false);
                MiddlePanel.transform.GetChild(3).gameObject.SetActive(false);
                MiddlePanel.transform.GetChild(4).gameObject.SetActive(false);
                MiddlePanel.transform.GetChild(5).gameObject.SetActive(false);
                MiddlePanel.transform.GetChild(6).gameObject.SetActive(false);
                MiddlePanel.transform.GetChild(7).gameObject.SetActive(false);
                MiddlePanel.transform.GetChild(8).gameObject.SetActive(false);
                MiddlePanel.transform.GetChild(9).gameObject.SetActive(false);
                MiddlePanel.transform.GetChild(10).gameObject.SetActive(false);
                MiddlePanel.transform.GetChild(11).gameObject.SetActive(false);
                MiddlePanel.transform.GetChild(12).gameObject.SetActive(true);
                MiddlePanel.transform.GetChild(13).gameObject.SetActive(false);
                TopPanel.transform.GetChild(0).gameObject.SetActive(false);

                foreach (Transform child in MiddlePanel.transform.GetChild(11))
                    Destroy(child.gameObject);

                deadContent.transform.GetChild(0).GetChild(3).GetChild(1).GetComponent<Text>().text = UserData.round.ToString() + " 라운드 침실";
                deadContent.transform.GetChild(1).GetChild(3).GetChild(1).GetComponent<Text>().text = UserData.round.ToString() + " 라운드 서재";
                deadContent.transform.GetChild(2).GetChild(3).GetChild(1).GetComponent<Text>().text = UserData.round.ToString() + " 라운드 욕실";
            }
        }
    }

    public void AdjustHeight()
    {
        float TopPanelHeight = TopPanel.transform.GetComponent<RectTransform>().sizeDelta.y;
        float TypePanelHeight = TypePanel.transform.GetComponent<RectTransform>().sizeDelta.y;
        keyboardSetting = true;
        BottomPanel.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, UserData.keyboardHeight);
        ClownPanel.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, UserData.keyboardHeight);
        TypePanel.GetComponent<RectTransform>().position = new Vector3(0, UserData.keyboardHeight, 0);
        BottomPanel.GetComponent<GridLayoutGroup>().cellSize = new Vector2(UserData.canvasWidth / 2, UserData.keyboardHeight / 4);

        float mid_height = UserData.canvasHeight - TopPanelHeight - TypePanelHeight - UserData.keyboardHeight;
        MiddlePanel.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);

        float difference = MiddlePanel.transform.GetChild(12).GetComponent<RectTransform>().sizeDelta.y - (mid_height + TopPanelHeight);
        MiddlePanel.transform.GetChild(12).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height + TopPanelHeight);
        //MiddlePanel.transform.GetChild(12).GetComponent<RectTransform>().position = new Vector2(MiddlePanel.transform.GetChild(12).GetComponent<RectTransform>().position.x, MiddlePanel.transform.GetChild(12).GetComponent<RectTransform>().position.y);
        //MiddlePanel.transform.GetChild(12).GetComponent<RectTransform>().anchoredPosition = new Vector2(MiddlePanel.transform.GetChild(12).GetComponent<RectTransform>().anchoredPosition.x, MiddlePanel.transform.GetChild(12).GetComponent<RectTransform>().anchoredPosition.y + difference);

        deadContent.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
        deadContent.transform.GetChild(0).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
        deadContent.transform.GetChild(1).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
        deadContent.transform.GetChild(2).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
        deadContent.transform.GetChild(0).GetChild(0).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
        deadContent.transform.GetChild(1).GetChild(0).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
        deadContent.transform.GetChild(2).GetChild(0).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
        deadContent.transform.GetChild(0).GetChild(2).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
        deadContent.transform.GetChild(1).GetChild(2).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
        deadContent.transform.GetChild(2).GetChild(2).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, mid_height);
        tableSize = mid_height - (originMidHeight - originTableHeight);
        MiddlePanel.transform.GetChild(2).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, tableSize);
        MiddlePanel.transform.GetChild(2).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, tableSize);
        deadContent.transform.GetChild(0).GetChild(2).GetChild(0).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, tableSize);
        deadContent.transform.GetChild(0).GetChild(2).GetChild(0).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, tableSize);
        deadContent.transform.GetChild(1).GetChild(2).GetChild(0).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, tableSize);
        deadContent.transform.GetChild(1).GetChild(2).GetChild(0).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, tableSize);
        deadContent.transform.GetChild(2).GetChild(2).GetChild(0).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, tableSize);
        deadContent.transform.GetChild(2).GetChild(2).GetChild(0).GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, tableSize);
        //deadContent.transform.GetChild(0).GetChild(1).transform.position = TopPanel.transform.GetChild(0).position;
        //deadContent.transform.GetChild(1).GetChild(1).transform.position = TopPanel.transform.GetChild(0).position;
        //deadContent.transform.GetChild(2).GetChild(1).transform.position = TopPanel.transform.GetChild(0).position;

        float scale = tableSize / originTableHeight;
        Vector3 temp = MiddlePanel.transform.GetChild(3).GetComponent<RectTransform>().anchoredPosition;
        MiddlePanel.transform.GetChild(3).GetComponent<RectTransform>().anchoredPosition = new Vector3(temp.x * scale * 0.95f, temp.y * scale * 0.95f, 0);

        for (int i = 1; i < 8; i++)
        {
            for (int j = 0; j < i; j++)
            {
                temp = MiddlePanel.transform.GetChild(3 + i).GetChild(j).GetComponent<RectTransform>().anchoredPosition;
                MiddlePanel.transform.GetChild(3 + i).GetChild(j).GetComponent<RectTransform>().anchoredPosition = new Vector2(temp.x * scale * 0.9f, temp.y * scale * 0.9f);
            }
        }
        for (int i = 1; i < 9; i++)
        {
            for (int j = 0; j < i; j++)
            {
                temp = deadContent.transform.GetChild(0).GetChild(2).GetChild(i).GetChild(j).GetComponent<RectTransform>().anchoredPosition;
                deadContent.transform.GetChild(0).GetChild(2).GetChild(i).GetChild(j).GetComponent<RectTransform>().anchoredPosition = new Vector2(temp.x * scale * 0.9f, temp.y * scale * 0.9f);
                deadContent.transform.GetChild(1).GetChild(2).GetChild(i).GetChild(j).GetComponent<RectTransform>().anchoredPosition = new Vector2(temp.x * scale * 0.9f, temp.y * scale * 0.9f);
                deadContent.transform.GetChild(2).GetChild(2).GetChild(i).GetChild(j).GetComponent<RectTransform>().anchoredPosition = new Vector2(temp.x * scale * 0.9f, temp.y * scale * 0.9f);
            }
        }
    }

    public void AddAttack(int attacker, int target)
    {
        List<GameUser> gameUsers = UserData.stage == 1 ? UserData.bedGameUsers : UserData.stage == 2 ? UserData.studyGameUsers : UserData.bathGameUsers;
        Dictionary<int, Attack> attackList = stage == 1 ? UserData.bedAttackList : stage == 2 ? UserData.studyAttackList : UserData.bathAttackList;
        Sprite arrowSprite = Resources.Load<Sprite>("Sprites/Arrow/arrow" + gameUsers[attacker].arrow.ToString());
        Vector2 startPos = arrowPosition[attacker];
        Vector2 pos = arrowPosition[target];
        UnityEngine.UI.Image image = new GameObject(attacker.ToString() + "sAttack").AddComponent<UnityEngine.UI.Image>();
        // 거리와 각도재기
        double distance = Vector3.Distance(startPos, pos);
        double radian;
        if (pos.y > startPos.y)
            radian = Math.Atan(-(startPos.x - pos.x) / (startPos.y - pos.y));
        else
            radian = Math.PI + Math.Atan(-(startPos.x - pos.x) / (startPos.y - pos.y));

        image.transform.SetParent(MiddlePanel.transform.GetChild(11));
        image.color = Color.white;
        image.type = UnityEngine.UI.Image.Type.Sliced;
        image.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0);
        image.rectTransform.anchoredPosition = new Vector2(arrowPosition[attacker].x + 13f * (float)Math.Cos(radian), arrowPosition[attacker].y + 13f * (float)Math.Sin(radian));
        image.sprite = arrowSprite;

        image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 27f);
        image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float)distance);
        image.transform.eulerAngles = Vector3.forward * (int)(radian * 180 / Math.PI);

        if (attacker == 0 || target == 0)
        {
            if (!attackList.ContainsKey(target))
            {
                Sprite targetSprite = Resources.Load<Sprite>("Sprites/Character/character" + gameUsers[target].character.ToString() + "_2");
                if (target == 0)
                    MiddlePanel.transform.GetChild(3).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = targetSprite;
                else
                    MiddlePanel.transform.GetChild(2 + gameUsers.Count).GetChild(target - 1).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = targetSprite;
            }
            Sprite attackerSprite = Resources.Load<Sprite>("Sprites/Character/character" + gameUsers[attacker].character.ToString() + "_1");
            if (attacker == 0)
                MiddlePanel.transform.GetChild(3).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = attackerSprite;
            else
                MiddlePanel.transform.GetChild(2 + gameUsers.Count).GetChild(attacker - 1).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = attackerSprite;
        }
    }
    public void RemoveAttack(int attacker, int prevTarget)
    {
        Destroy(GameObject.Find(attacker.ToString() + "sAttack"));

        List<GameUser> gameUsers = stage == 1 ? UserData.bedGameUsers : stage == 2 ? UserData.studyGameUsers : UserData.bathGameUsers;
        Dictionary<int, Attack> attackList = stage == 1 ? UserData.bedAttackList : stage == 2 ? UserData.studyAttackList : UserData.bathAttackList;
        

        if (attacker == 0 || prevTarget == 0)
        {
            bool atcked1 = false;
            foreach (Attack atck in attackList.Values)
            {
                if (atck.target == prevTarget)
                    atcked1 = true;
            }
            if (!attackList.ContainsKey(prevTarget))
            {
                if (!atcked1)
                {
                    Sprite targetSprite = Resources.Load<Sprite>("Sprites/Character/character" + gameUsers[prevTarget].character.ToString() + "_0");
                    if (prevTarget == 0)
                        MiddlePanel.transform.GetChild(3).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = targetSprite;
                    else
                        MiddlePanel.transform.GetChild(2 + gameUsers.Count).GetChild(prevTarget - 1).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = targetSprite;
                }
            }

            bool atcked2 = false;
            foreach (Attack atck in attackList.Values)
            {
                if (atck.target == attacker)
                    atcked2 = true;
            }
            Sprite attakcerSprite;
            if (atcked2) // 공격받고 있다면?
                attakcerSprite = Resources.Load<Sprite>("Sprites/Character/character" + gameUsers[attacker].character.ToString() + "_2");
            else
                attakcerSprite = Resources.Load<Sprite>("Sprites/Character/character" + gameUsers[attacker].character.ToString() + "_0");

            if (attacker == 0)
                MiddlePanel.transform.GetChild(3).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = attakcerSprite;
            else
                MiddlePanel.transform.GetChild(2 + gameUsers.Count).GetChild(attacker - 1).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = attakcerSprite;
        }

    }
    public void AddAttackDead(int stage, int attacker, int target)
    {
        UnityEngine.UI.Image image;
        List<GameUser> gameUsers = stage == 1 ? UserData.bedGameUsers : stage == 2 ? UserData.studyGameUsers : UserData.bathGameUsers;
        Dictionary<int, Attack> attackList = stage == 1 ? UserData.bedAttackList : stage == 2 ? UserData.studyAttackList : UserData.bathAttackList;
        Sprite arrowSprite = Resources.Load<Sprite>("Sprites/Arrow/arrow" + gameUsers[attacker].arrow.ToString());
        // 거리와 각도재기
        Vector2 startPos;
        Vector2 pos;

        if (stage == 1)
        {
            image = new GameObject(attacker.ToString() + "sBedAttack").AddComponent<UnityEngine.UI.Image>();
            image.transform.SetParent(deadContent.transform.GetChild(0).GetChild(2).GetChild(9));
            startPos = bedArrowPosition[attacker];
            pos = bedArrowPosition[target];
        }
        else if (stage == 2)
        {
            image = new GameObject(attacker.ToString() + "sStudyAttack").AddComponent<UnityEngine.UI.Image>();
            image.transform.SetParent(deadContent.transform.GetChild(1).GetChild(2).GetChild(9));
            startPos = studyArrowPosition[attacker];
            pos = studyArrowPosition[target];
        }
        else
        {
            image = new GameObject(attacker.ToString() + "sBathAttack").AddComponent<UnityEngine.UI.Image>();
            image.transform.SetParent(deadContent.transform.GetChild(2).GetChild(2).GetChild(9));
            startPos = bathArrowPosition[attacker];
            pos = bathArrowPosition[target];
        }

        // 거리와 각도재기
        double distance = Vector3.Distance(startPos, pos);
        double radian;
        if (pos.y > startPos.y)
            radian = Math.Atan(-(startPos.x - pos.x) / (startPos.y - pos.y));
        else
            radian = Math.PI + Math.Atan(-(startPos.x - pos.x) / (startPos.y - pos.y));

        image.color = Color.white;
        image.type = UnityEngine.UI.Image.Type.Sliced;
        image.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0);
        image.rectTransform.anchoredPosition = new Vector2(startPos.x + 13f * (float)Math.Cos(radian), startPos.y + 13f * (float)Math.Sin(radian));
        image.sprite = arrowSprite;

        image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 27f);
        image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float)distance);
        image.transform.eulerAngles = Vector3.forward * (int)(radian * 180 / Math.PI);
        if (attacker == 0 || target == 0)
        {
            if (!attackList.ContainsKey(target))
            {
                Sprite targetSprite = Resources.Load<Sprite>("Sprites/Character/character" + gameUsers[target].character.ToString() + "_2");
                deadContent.transform.GetChild(stage - 1).GetChild(2).GetChild(gameUsers.Count).GetChild(target).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = targetSprite;
            }
            Sprite attackerSprite = Resources.Load<Sprite>("Sprites/Character/character" + gameUsers[attacker].character.ToString() + "_1");
            deadContent.transform.GetChild(stage - 1).GetChild(2).GetChild(gameUsers.Count).GetChild(attacker).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = attackerSprite;
        }
    }
    public void RemoveAttackDead(int stage, int attacker, int prevTarget)
    {
        if (stage == 1)
            Destroy(GameObject.Find(attacker.ToString() + "sBedAttack"));
        else if (stage == 2)
            Destroy(GameObject.Find(attacker.ToString() + "sStudyAttack"));
        else
            Destroy(GameObject.Find(attacker.ToString() + "sBathAttack"));

        List<GameUser> gameUsers = stage == 1 ? UserData.bedGameUsers : stage == 2 ? UserData.studyGameUsers : UserData.bathGameUsers;
        Dictionary<int, Attack> attackList = stage == 1 ? UserData.bedAttackList : stage == 2 ? UserData.studyAttackList : UserData.bathAttackList;

        bool atcked1 = false;
        foreach (Attack atck in attackList.Values)
        {
            if (atck.target == prevTarget)
                atcked1 = true;
        }
        if (!attackList.ContainsKey(prevTarget))
        {
            if (!atcked1)
            {
                Sprite targetSprite = Resources.Load<Sprite>("Sprites/Character/character" + gameUsers[prevTarget].character.ToString() + "_0");
                deadContent.transform.GetChild(stage - 1).GetChild(2).GetChild(gameUsers.Count).GetChild(prevTarget).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = targetSprite;
            }
        }

        bool atcked2 = false;
        foreach (Attack atck in UserData.bedAttackList.Values)
        {
            if (atck.target == attacker)
                atcked2 = true;
        }
        Sprite attakcerSprite;
        if (atcked2) // 공격받고 있다면?
            attakcerSprite = Resources.Load<Sprite>("Sprites/Character/character" + gameUsers[attacker].character.ToString() + "_2");
        else
            attakcerSprite = Resources.Load<Sprite>("Sprites/Character/character" + gameUsers[attacker].character.ToString() + "_0");

        deadContent.transform.GetChild(stage - 1).GetChild(2).GetChild(gameUsers.Count).GetChild(attacker).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = attakcerSprite;
    }

    public void ClearTable()
    {
        if (!UserData.dead)
        {
            MiddlePanel.transform.GetChild(2).gameObject.SetActive(false);
            MiddlePanel.transform.GetChild(3).gameObject.SetActive(false);
            MiddlePanel.transform.GetChild(4).gameObject.SetActive(false);
            MiddlePanel.transform.GetChild(5).gameObject.SetActive(false);
            MiddlePanel.transform.GetChild(6).gameObject.SetActive(false);
            MiddlePanel.transform.GetChild(7).gameObject.SetActive(false);
            MiddlePanel.transform.GetChild(8).gameObject.SetActive(false);
            MiddlePanel.transform.GetChild(9).gameObject.SetActive(false);
            MiddlePanel.transform.GetChild(10).gameObject.SetActive(false);
            MiddlePanel.transform.GetChild(13).gameObject.SetActive(false);
        }
        else
        {
            for (int i = 0; i < 3; i++)
            {
                foreach (Transform child in deadContent.transform.GetChild(i).GetChild(2).GetChild(9))
                {
                    Destroy(child.gameObject);
                }
                deadContent.transform.GetChild(i).GetChild(2).GetChild(0).gameObject.SetActive(false);
                deadContent.transform.GetChild(i).GetChild(2).GetChild(1).gameObject.SetActive(false);
                deadContent.transform.GetChild(i).GetChild(2).GetChild(2).gameObject.SetActive(false);
                deadContent.transform.GetChild(i).GetChild(2).GetChild(3).gameObject.SetActive(false);
                deadContent.transform.GetChild(i).GetChild(2).GetChild(4).gameObject.SetActive(false);
                deadContent.transform.GetChild(i).GetChild(2).GetChild(5).gameObject.SetActive(false);
                deadContent.transform.GetChild(i).GetChild(2).GetChild(6).gameObject.SetActive(false);
                deadContent.transform.GetChild(i).GetChild(2).GetChild(7).gameObject.SetActive(false);
                deadContent.transform.GetChild(i).GetChild(2).GetChild(8).gameObject.SetActive(false);
            }
        }
    }
    public void RefreshTable()
    {
        // 라운드 유저세팅이 완료되었을때 실행되는 함수
        if (!UserData.dead)
        {
            ChatClear();
            TopPanel.transform.GetChild(1).GetChild(3).GetChild(0).GetComponent<Text>().text = "스킵";
            arrowPosition.Clear();
            List<GameUser> users;

            if (UserData.stage == 1)
                users = UserData.bedGameUsers;
            else if (UserData.stage == 2)
                users = UserData.studyGameUsers;
            else
                users = UserData.bathGameUsers;

            MiddlePanel.transform.GetChild(2).gameObject.SetActive(true);
            MiddlePanel.transform.GetChild(3).gameObject.SetActive(true);
            MiddlePanel.transform.GetChild(13).gameObject.SetActive(true);
            if (users.Count > 1)
            {
                MiddlePanel.transform.GetChild(2 + users.Count).gameObject.SetActive(true);
                for (int i = 0; i < users.Count; i++)
                {
                    if (i == 0)
                    {
                        MiddlePanel.transform.GetChild(3).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Character/character" + UserData.character + "_0");
                        MiddlePanel.transform.GetChild(3).GetComponent<Text>().text = UserData.nick;
                        MiddlePanel.transform.GetChild(3).GetChild(0).GetComponent<UnityEngine.UI.Image>().color = new Color(1f, 1f, 1f);
                        MiddlePanel.transform.GetChild(3).GetComponent<Text>().color = new Color(1f, 1f, 1f);
                    }
                    else
                    {
                        MiddlePanel.transform.GetChild(2 + users.Count).GetChild(i - 1).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Character/character" + users[i].character + "_0");
                        MiddlePanel.transform.GetChild(2 + users.Count).GetChild(i - 1).GetComponent<Text>().text = users[i].nick;

                        MiddlePanel.transform.GetChild(2 + users.Count).GetChild(i - 1).GetChild(0).GetComponent<UnityEngine.UI.Image>().color = new Color(1f, 1f, 1f);
                        MiddlePanel.transform.GetChild(2 + users.Count).GetChild(i - 1).GetComponent<Text>().color = new Color(1f, 1f, 1f);
                    }
                    arrowPosition.Add(new Vector2((float)((tableSize - 10f) / 2 * Math.Cos(Math.PI * 3 / 2 - Math.PI * 2 / users.Count * i)), (float)((tableSize - 10f) / 2 * Math.Sin(Math.PI * 3 / 2 - Math.PI * 2 / users.Count * i))));
                }
            }
            else
            {
                MiddlePanel.transform.GetChild(3).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Character/character" + UserData.character + "_0");
                MiddlePanel.transform.GetChild(3).GetComponent<Text>().text = UserData.nick;
            }
        }
        else
        {
            arrowPosition.Clear();
            bedArrowPosition.Clear();
            bathArrowPosition.Clear();
            studyArrowPosition.Clear();
            if (UserData.bedGameUsers.Count > 0)
            {
                deadContent.transform.GetChild(0).GetChild(2).GetChild(0).gameObject.SetActive(true);
                deadContent.transform.GetChild(0).GetChild(2).GetChild(UserData.bedGameUsers.Count).gameObject.SetActive(true);
                for (int i = 0; i < UserData.bedGameUsers.Count; i++)
                {
                    deadContent.transform.GetChild(0).GetChild(2).GetChild(UserData.bedGameUsers.Count).GetChild(i).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Character/character" + UserData.bedGameUsers[i].character + "_0");
                    deadContent.transform.GetChild(0).GetChild(2).GetChild(UserData.bedGameUsers.Count).GetChild(i).GetComponent<Text>().text = UserData.bedGameUsers[i].nick;
                    bedArrowPosition.Add(new Vector2((float)((tableSize - 10f) / 2 * Math.Cos(Math.PI * 3 / 2 - Math.PI * 2 / UserData.bedGameUsers.Count * i)), (float)((tableSize - 10f) / 2 * Math.Sin(Math.PI * 3 / 2 - Math.PI * 2 / UserData.bedGameUsers.Count * i))));
                }
            }
            if (UserData.studyGameUsers.Count > 0)
            {
                deadContent.transform.GetChild(1).GetChild(2).GetChild(0).gameObject.SetActive(true);
                deadContent.transform.GetChild(1).GetChild(2).GetChild(UserData.studyGameUsers.Count).gameObject.SetActive(true);
                for (int i = 0; i < UserData.studyGameUsers.Count; i++)
                {
                    deadContent.transform.GetChild(1).GetChild(2).GetChild(UserData.studyGameUsers.Count).GetChild(i).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Character/character" + UserData.studyGameUsers[i].character + "_0");
                    deadContent.transform.GetChild(1).GetChild(2).GetChild(UserData.studyGameUsers.Count).GetChild(i).GetComponent<Text>().text = UserData.studyGameUsers[i].nick;
                    studyArrowPosition.Add(new Vector2((float)((tableSize - 10f) / 2 * Math.Cos(Math.PI * 3 / 2 - Math.PI * 2 / UserData.studyGameUsers.Count * i)), (float)((tableSize - 10f) / 2 * Math.Sin(Math.PI * 3 / 2 - Math.PI * 2 / UserData.studyGameUsers.Count * i))));
                }
            }

            if (UserData.bathGameUsers.Count > 0)
            {
                deadContent.transform.GetChild(2).GetChild(2).GetChild(0).gameObject.SetActive(true);
                deadContent.transform.GetChild(2).GetChild(2).GetChild(UserData.bathGameUsers.Count).gameObject.SetActive(true);
                for (int i = 0; i < UserData.bathGameUsers.Count; i++)
                {
                    deadContent.transform.GetChild(2).GetChild(2).GetChild(UserData.bathGameUsers.Count).GetChild(i).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Character/character" + UserData.bathGameUsers[i].character + "_0");
                    deadContent.transform.GetChild(2).GetChild(2).GetChild(UserData.bathGameUsers.Count).GetChild(i).GetComponent<Text>().text = UserData.bathGameUsers[i].nick;
                    bathArrowPosition.Add(new Vector2((float)((tableSize - 10f) / 2 * Math.Cos(Math.PI * 3 / 2 - Math.PI * 2 / UserData.bathGameUsers.Count * i)), (float)((tableSize - 10f) / 2 * Math.Sin(Math.PI * 3 / 2 - Math.PI * 2 / UserData.bathGameUsers.Count * i))));
                }
            }
        }
    }
    public void SetExpectation(int role)
    {
        BottomPanel.transform.GetChild(UserData.expectUser).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Role/" + UserData.GetRoleSpriteName(role));
        UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(false);
        UserData.dialogCanvas.transform.GetChild(0).GetChild(3).gameObject.SetActive(false);
    }

    public void SetExpectStage(int stage)
    {
        BottomPanel.transform.GetChild(UserData.expectUser).GetChild(UserData.expectRound + 1).GetChild(0).GetComponent<Text>().text = UserData.GetStageName(stage);
        UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(false);
        UserData.dialogCanvas.transform.GetChild(0).GetChild(4).gameObject.SetActive(false);
    }

    public void Exit()
    {
        UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(false);
        UserData.dialogCanvas.transform.GetChild(0).GetChild(5).gameObject.SetActive(false);

        JObject send = new JObject
        {
            { "type", CTSHeader.ROOM_EXIT }
        };
        sock.Send(send);
    }

    public void ExitCancel()
    {
        UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(false);
        UserData.dialogCanvas.transform.GetChild(0).GetChild(5).gameObject.SetActive(false);
    }

    public void SetDeadUser(int stage, int pick)
    {
        if (!UserData.dead)
        {
            int guIndex;
            List<GameUser> gu;
            if (UserData.stage == 1)
                gu = UserData.bedGameUsers;
            else if (UserData.stage == 2)
                gu = UserData.studyGameUsers;
            else
                gu = UserData.bathGameUsers;

            guIndex = gu.FindIndex(a => a.pick == pick);

            if (pick != UserData.myPick)
            {
                MiddlePanel.transform.GetChild(2 + gu.Count).GetChild(guIndex - 1).GetComponent<Text>().color = new Color(0.5f, 0.5f, 0.5f);
                MiddlePanel.transform.GetChild(2 + gu.Count).GetChild(guIndex - 1).GetChild(0).GetComponent<UnityEngine.UI.Image>().color = new Color(0.5f, 0.5f, 0.5f);
            }
            else
            {
                MiddlePanel.transform.GetChild(3).GetComponent<Text>().color = new Color(0.5f, 0.5f, 0.5f);
                MiddlePanel.transform.GetChild(3).GetChild(0).GetComponent<UnityEngine.UI.Image>().color = new Color(0.5f, 0.5f, 0.5f);
            }
        }
        else
        {
            int guIndex;
            List<GameUser> gu;
            if (stage == 1)
                gu = UserData.bedGameUsers;
            else if (stage == 2)
                gu = UserData.studyGameUsers;
            else
                gu = UserData.bathGameUsers;

            guIndex = gu.FindIndex(a => a.pick == pick);


            deadContent.transform.GetChild(stage - 1).GetChild(2).GetChild(guIndex).GetComponent<Text>().color = new Color(0.5f, 0.5f, 0.5f);
            deadContent.transform.GetChild(stage - 1).GetChild(2).GetChild(guIndex).GetChild(0).GetComponent<UnityEngine.UI.Image>().color = new Color(0.5f, 0.5f, 0.5f);
        }
    }
    public void SetDeadBottomUser(int pick)
    {
        UserData.roomUsers[pick].dead = true;
        GameObject param = GameObject.Find("pick" + Convert.ToString(pick + 1));
        param.transform.GetChild(1).GetComponent<Text>().color = new Color(0.5f, 0.5f, 0.5f);
    }

    void ShowRole()
    {
        Text title = MiddlePanel.transform.GetChild(0).transform.GetChild(1).gameObject.GetComponent<Text>();
        Image role_icon = MiddlePanel.transform.GetChild(0).transform.GetChild(2).gameObject.GetComponent<Image>();
        Text victory_desc = MiddlePanel.transform.GetChild(0).transform.GetChild(3).gameObject.GetComponent<Text>();
        Text ability_desc = MiddlePanel.transform.GetChild(0).transform.GetChild(4).gameObject.GetComponent<Text>();
        
        switch (UserData.role)
        {
            case Role.Emperor:
                title.text = "당신은 황제(1계층) 입니다.";
                victory_desc.text = "승리조건:생존\n패배조건:사망";
                ability_desc.text = "특수효과\n[갈증2]사살하지 않은 라운드가 2회시 사망";
                break;
            case Role.Slave:
                title.text = "당신은 노예(4계층) 입니다.";
                victory_desc.text = "승리조건:황제의 사망\n패배조건:황제의 생존";
                ability_desc.text = "특수효과\n[탐색]게임 시작시 한 명의 역할을 알 수 있다\n[반란]황제를 공격하면 계층을 무시하고 사살";
                ChatWrite("[탐색] 역할을 확인할 사람을 정해주십시오", TextAnchor.MiddleCenter, 0f, 0.5f, 1f);
                break;
            case Role.Loyal:
                title.text = "당신은 충신(3계층) 입니다.";
                victory_desc.text = "승리조건:황제의 생존\n패배조건:황제의 사망";
                ability_desc.text = "특수효과\n[탐색]게임 시작 시 한 명의 역할을 알 수 있다\n[조사]내가 공격한 사람의 역할을 알 수 있다";
                ChatWrite("[탐색] 역할을 확인할 사람을 정해주십시오", TextAnchor.MiddleCenter, 0f, 0.5f, 1f);
                break;
            case Role.Disloyal:
                title.text = "당신은 간신(2계층) 입니다.";
                victory_desc.text = "승리조건:생존+충신의 사망\n패배조건:사망 또는 충신의 생존";
                ability_desc.text = "특수효과\n[갈증3]사살하지 않은 라운드가 3회시 사망\n[탐색]게임 시작 시 한 명의 역할을 알 수 있다\n[정변]충신을 공격하면 이번 라운드에서 다른 사람의 공격으로 죽지 않는다";
                ChatWrite("[탐색] 역할을 확인할 사람을 정해주십시오", TextAnchor.MiddleCenter, 0f, 0.5f, 1f);
                break;
            case Role.Prisoner:
                title.text = "당신은 탈옥수(2계층) 입니다.";
                victory_desc.text = "승리조건:3인 이하 생존\n패배조건:4인 이상 생존";
                ability_desc.text = "특수효과\n[갈증2]사살하지 않은 라운드가 2회시 사망";
                break;
            case Role.Cleaner:
                title.text = "당신은 청소부(3계층) 입니다.";
                victory_desc.text = "승리조건:4인 이상 생존\n패배조건:3인 이하 생존";
                ability_desc.text = "특수효과\n[청소]내가 공격한 사람은 이번 라운드에서 나와 다른 사람의 공격으로 죽지 않는다";
                break;
            case Role.Clown:
                title.text = "당신은 광대(4계층) 입니다.";
                victory_desc.text = "승리조건:생존\n패배조건:사망";
                ability_desc.text = "특수효과\n[각광]내 방에 4명 이상 있으면 이번 라운드에서 죽지 않는다\n[분장]게임 시작 시 참여 중인 역할 하나를 선택한다\n    다른 사람이 내 역할을 확인하면 그 역할로 공개된다";

                for (int i = 0; i < 8; i++)
                {
                    ClownPanel.transform.GetChild(1).GetChild(i).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Role/" + UserData.GetRoleSpriteName(UserData.assignedRoles[i]));
                    ClownPanel.transform.GetChild(1).GetChild(i).GetChild(1).GetComponent<Text>().text = UserData.GetRoleName(UserData.assignedRoles[i]);
                }
                ClownPanel.transform.GetChild(1).GetChild(0).GetComponent<Toggle>().onValueChanged.AddListener(delegate { selectedUserPick = 0;});
                ClownPanel.transform.GetChild(1).GetChild(1).GetComponent<Toggle>().onValueChanged.AddListener(delegate { selectedUserPick = 1; });
                ClownPanel.transform.GetChild(1).GetChild(2).GetComponent<Toggle>().onValueChanged.AddListener(delegate { selectedUserPick = 2; });
                ClownPanel.transform.GetChild(1).GetChild(3).GetComponent<Toggle>().onValueChanged.AddListener(delegate { selectedUserPick = 3; });
                ClownPanel.transform.GetChild(1).GetChild(4).GetComponent<Toggle>().onValueChanged.AddListener(delegate { selectedUserPick = 4; });
                ClownPanel.transform.GetChild(1).GetChild(5).GetComponent<Toggle>().onValueChanged.AddListener(delegate { selectedUserPick = 5; });
                ClownPanel.transform.GetChild(1).GetChild(6).GetComponent<Toggle>().onValueChanged.AddListener(delegate { selectedUserPick = 6; });
                ClownPanel.transform.GetChild(1).GetChild(7).GetComponent<Toggle>().onValueChanged.AddListener(delegate { selectedUserPick = 7; });
                BottomPanel.gameObject.SetActive(false);
                ClownPanel.gameObject.SetActive(true);
                ChatWrite("[분장] 역할 하나를 선택해주십시오\n다른사람에게 그 역할로 공개됩니다", TextAnchor.MiddleCenter, 0f, 0.5f, 1f);
                break;
            case Role.Trainer:
                title.text = "당신은 조련사(3계층) 입니다.";
                victory_desc.text = "승리조건:'애완견'의 생존\n패배조건:'애완견'의 사망";
                ability_desc.text = "특수효과\n[조련]게임 시작 시 한 명을 '애완견'으로 한다, '애완견'의 역할을 알 수 있다\n'애완견'의 공격으로 죽지 않는다\n살아있는 한 '애완견'은 나와 같은 방으로 이동한다.";
                break;
        }
        role_icon.sprite = Resources.Load<Sprite>("Sprites/Role/" + UserData.GetRoleSpriteName(UserData.role));

        int mypick = 0;
        foreach (RoomUser ru in UserData.roomUsers.Values)
        {
            if (ru.nick.Equals(UserData.nick))
            {
                mypick = ru.pick;
                BottomPanel.transform.GetChild(mypick).transform.GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Role/" + UserData.GetRoleSpriteName(UserData.role));
            }
                
        }
        
    }

    public void SelectUser(int pick)
    {
        if (UserData.status != RoomStatus.RoleAssign || isPicked || UserData.myPick == pick || (UserData.role != Role.Slave && UserData.role != Role.Loyal && UserData.role != Role.Disloyal && UserData.role != Role.Trainer))
            return;
        selectedUserPick = pick;
        
        // 선택되면 체크표시
        for (int i = 0; i < 8; i++)
        {
            BottomPanel.transform.GetChild(i).GetChild(0).GetChild(0).gameObject.SetActive(false);
        }
        BottomPanel.transform.GetChild(pick).GetChild(0).GetChild(0).gameObject.SetActive(true);
    }

    public void SelectRole(int roleIndex)
    {
        // 광대전용
        //if (isPicked || UserData.role != Role.Clown)
        //    return;
        selectedUserPick = UserData.assignedRoles[roleIndex]; // selectedUserPick은 광대의 분장역할에도 사용

        // 선택되면 체크표시
        for (int i = 0; i < 8; i++)
        {
            ClownPanel.transform.GetChild(1).GetChild(i).GetChild(0).GetChild(0).gameObject.SetActive(false);
        }
        ClownPanel.transform.GetChild(1).GetChild(roleIndex).GetChild(0).GetChild(0).gameObject.SetActive(true);
    }

    public void SkipButtonHandle()
    {
        if (UserData.role == -1)
            return;

        if (UserData.status == RoomStatus.RoleAssign)
        {
            if (isPicked) return;
            if (UserData.bedroom_timer > 29) return;

            if (UserData.role == Role.Slave || UserData.role == Role.Loyal || UserData.role == Role.Disloyal || UserData.role == Role.Clown || UserData.role == Role.Trainer)
            {
                if (selectedUserPick == -1)
                {
                    if (UserData.role == Role.Clown)
                        ChatWrite("[분장]할 직업을 선택해주세요", TextAnchor.MiddleCenter, 1f, 0f, 0f);
                    else
                        ChatWrite("[탐색] 능력을 발동할 대상을 선택해주세요",TextAnchor.MiddleCenter, 1f, 0f, 0f);
                    return;
                }
                ChatWrite("확인하셨습니다", TextAnchor.MiddleCenter, 0f, 0.5f, 1f);
                isPicked = true;
                JObject send = new JObject
                {
                    { "type", CTSHeader.OK_ABILITY },
                    { "pick", selectedUserPick }
                };

                sock.Send(send);
                selectedUserPick = -1;
                BottomPanel.gameObject.SetActive(true);
                ClownPanel.gameObject.SetActive(false);
            }
            else
            {
                ChatWrite("확인하셨습니다", TextAnchor.MiddleCenter, 0f, 0.5f, 1f);
                isPicked = true;
                JObject send = new JObject
                {
                    { "type", CTSHeader.OK_ABILITY }
                };

                sock.Send(send);
            }
        }
        else if (UserData.status == RoomStatus.SelectStage)
        {
            isPicked = true;
            JObject send = new JObject
            {
                { "type", CTSHeader.MOVE_STAGE },
                { "stage", UserData.moveStage }
            };

            sock.Send(send);

            if (UserData.moveStage == 1)
                BedButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0.8f, 0f, 0.4f);
            else if (UserData.moveStage == 2)
                StudyButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0.8f, 0f, 0.4f);
            else if (UserData.moveStage == 3)
                BathButton.GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0.8f, 0f, 0.4f);
        }
        else if (UserData.status == RoomStatus.OnRound)
        {
            if (UserData.delayTime > DateTime.Now.Ticks / 100000)
                return;

            UserData.delayTime = DateTime.Now.Ticks / 100000 + 200;

            JObject send = new JObject
            {
                { "type", CTSHeader.SKIP }
            };
            sock.Send(send);
        }
    }
    
    public void Result()
    {
        UserData.status = RoomStatus.Result;
        MiddlePanel.transform.GetChild(12).gameObject.SetActive(false);
        MiddlePanel.transform.GetChild(13).gameObject.SetActive(false);
        TopPanel.transform.GetChild(0).gameObject.SetActive(true);
        UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
        UserData.dialogCanvas.transform.GetChild(0).GetChild(9).gameObject.SetActive(true);

        bool win = true;
        foreach (Result result in UserData.resultList)
        {
            if (result.nick.Equals(UserData.nick) && !result.win)
                win = false;
        }
        if (win)
            UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/UI/win");
        else
            UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/UI/lose");

        int index = 0;
        foreach (Result result in UserData.resultList)
        {
            UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(1).GetChild(index).GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Role/" + UserData.GetRoleSpriteName(result.role));
            UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(1).GetChild(index).GetChild(1).GetComponent<Text>().text = result.nick;
            UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(1).GetChild(index).GetChild(2).GetComponent<Text>().text = result.win ? "승리" : "패배";
            UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(1).GetChild(index).GetChild(3).GetComponent<Text>().text = result.survival ? "생존" : "사망";
            UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(1).GetChild(index).GetChild(4).GetComponent<Text>().text = Convert.ToString(result.gold);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(1).GetChild(index).GetChild(5).GetComponent<Text>().text = Convert.ToString(result.exp);

            if (result.pet)
                UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(1).GetChild(index).GetChild(6).gameObject.SetActive(true);
            else
                UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(1).GetChild(index).GetChild(6).gameObject.SetActive(false);

            UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(1).GetChild(index).GetChild(2).GetComponent<Text>().color = result.win ? new Color(0f, 0f, 1f) : new Color(1f, 0f, 0f);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(9).GetChild(1).GetChild(index).GetChild(3).GetComponent<Text>().color = result.survival ? new Color(0f, 0f, 1f) : new Color(1f, 0f, 0f);
            index++;
        }
    }

    void ChatClear()
    {
        foreach (Transform child in UserData.chatContent.transform)
            Destroy(child.gameObject);
    }

    public void ChatWrite(string text,TextAnchor alignment, float r, float g, float b)
    {
        GameObject tempchat = Instantiate(gamechat, UserData.chatContent.transform);

        Text temptext = tempchat.GetComponent<Text>();

        temptext.text = text;
        temptext.alignment = alignment;
        temptext.color = new Color(r, g, b , 1f);
        tempchat.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UserData.chatContent.transform.parent.GetComponent<RectTransform>().rect.width);
    }
}