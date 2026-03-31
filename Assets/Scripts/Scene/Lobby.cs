using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Lobby : MonoBehaviour
{
    public GameObject text;
    public Button matchButton;
    public Text goldLabel;
    public Text hybLabel;
    public Text levelLabel;
    public Slider expSlider;
    public Text expLabel;
    public Text nickLabel;

    public Button shopButton;
    public Button storageButton;
    public Button mailButton;
    public Button rankingButton;
    public Button friendButton;
    public Button detailButton;

    public Image characterImage;

    public GameObject mailCount;
    public GameObject scrollViewContent;

    TCPSocket sock;

    string oldName = "";
    int oldConCount = 0;
    int oldMailCount = -1;
    int gold = 0;
    int exp = 0;
    int maxExp = 0;
    int hyb = 0;
    int character = 0;
    int level = 0;
    bool popUpQuit = false;

    // Start is called before the first frame update
    void Start()
    {
        sock = GameObject.Find("SocketClient").GetComponent<TCPSocket>();
        matchButton.onClick.AddListener(() =>
        {
            JObject send = new JObject
            {
                { "type", CTSHeader.MATCH_REQUEST }
            };

            sock.Send(send);
        });

        shopButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("ShopScene", LoadSceneMode.Single);
        });

        storageButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("StorageScene", LoadSceneMode.Single);
        });

        mailButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(11).gameObject.SetActive(true);
        });

        rankingButton.onClick.AddListener(() =>
        {
            if (!UserData.isRankingLoaded)
            {
                JObject send = new JObject
                {
                    { "type", CTSHeader.GET_RANKING }
                };
                sock.Send(send);
            }
            UserData.isRankingLoaded = true;
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(13).gameObject.SetActive(true);
        });

        friendButton.onClick.AddListener(() =>
        {
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
            UserData.dialogCanvas.transform.GetChild(0).GetChild(12).gameObject.SetActive(true);
        });
    }

    // Update is called once per frame
    void Update()
    {
        if (!oldName.Equals(UserData.nick))
        {
            oldName = UserData.nick;

            nickLabel.text = UserData.nick;
        }
        if (oldConCount != UserData.connections.Count)
        {
            oldConCount = UserData.connections.Count;

            foreach (Transform child in scrollViewContent.transform)
                Destroy(child.gameObject);

            foreach (string user in UserData.connections)
            {
                GameObject tempText = Instantiate(text, scrollViewContent.transform);
                tempText.GetComponent<Text>().text = user;
            }
        }

        if (oldMailCount != UserData.nonReadMail)
        {
            oldMailCount = UserData.nonReadMail;
            if (UserData.nonReadMail > 0)
                mailCount.SetActive(true);
            else
                mailCount.SetActive(false);
        }

        if (gold != UserData.gold)
        {
            gold = UserData.gold;

            goldLabel.text = UserData.gold.ToString();
        }

        if (exp != UserData.exp || maxExp != UserData.maxExp)
        {
            exp = UserData.exp;
            maxExp = UserData.maxExp;

            expLabel.text = "EXP " + UserData.exp + " / " + UserData.maxExp;
            expSlider.maxValue = UserData.maxExp;
            expSlider.value = UserData.exp;
        }

        if (hyb != UserData.hyb)
        {
            hyb = UserData.hyb;

            hybLabel.text = UserData.hyb.ToString();
        }

        if (character != UserData.character)
        {
            character = UserData.character;
            characterImage.sprite = Resources.Load<Sprite>("Sprites/Character/character" + UserData.character + "_0");
        }

        if (level != UserData.level)
        {
            level = UserData.level;

            levelLabel.text = "LV. " + UserData.level;
        }

#if UNITY_ANDROID
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!UserData.dialogCanvas.transform.GetChild(0).GetChild(10).gameObject.activeSelf)
                PopUpSystem.PopUpQuit();
        }
#endif
    }
}
