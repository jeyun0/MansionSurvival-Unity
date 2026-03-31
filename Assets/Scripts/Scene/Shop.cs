using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Newtonsoft.Json.Linq;

public class Shop : MonoBehaviour
{
    public Text goldLabel;
    public Text hybLabel;
    public Button exitButton;
    public Button characterTab;
    public Button arrowTab;
    public Button etcTab;
    public Button buyButton;

    public GameObject characterList;
    public GameObject arrowList;
    public GameObject etcList;

    public GameObject itemFrame;

    public Image displayItemImg;
    public Image displayItemImgFrame;
    public Text displayItemName;
    public Text displayItemDesc;
    public Text displayItemPrice;
    
    public Image displayItemPriceType;

    public Sprite tab1;
    public Sprite tab1_selected;
    public Sprite tab2;
    public Sprite tab2_selected;
    public Sprite tab3;
    public Sprite tab3_selected;

    TCPSocket sock;
    int gold = 0;
    int hyb = 0;
    int oldShowType = 0;
    int showType = 0;
    int displayItemIndex = -1;
    void Start()
    {
        sock = GameObject.Find("SocketClient").GetComponent<TCPSocket>();

        string sprite_name = "";
        string item_name = "";
        for (int i = 0; i < UserData.shopItems.Count; i++)
        {
            GameObject tempItem;
            if (UserData.shopItems[i].type == 0) // 캐릭터
                tempItem = Instantiate(itemFrame, characterList.transform);
            else if (UserData.shopItems[i].type == 1)
                tempItem = Instantiate(itemFrame, arrowList.transform);
            else
                tempItem = Instantiate(itemFrame, etcList.transform);

            Item param = ItemList.Items.Find(p => (p.type == UserData.shopItems[i].type && p.no == UserData.shopItems[i].no));

            item_name = param.name;
            sprite_name = UserData.shopItems[i].type == 0 ? "Sprites/Character/character" + UserData.shopItems[i].no + "_0" : UserData.shopItems[i].type == 1 ? "Sprites/Arrow/arrow" + UserData.shopItems[i].no : "";

            tempItem.transform.GetChild(0).GetChild(0).GetComponent<Image>().sprite = Resources.Load<Sprite>(sprite_name);
            tempItem.transform.GetChild(1).GetComponent<Text>().text = item_name;
            tempItem.GetComponent<Data>().Set("type", UserData.shopItems[i].type);
            tempItem.GetComponent<Data>().Set("no", UserData.shopItems[i].no);
            tempItem.GetComponent<Data>().Set("index", i);
            tempItem.GetComponent<Button>().onClick.AddListener(() =>
            {
                SetDisplay(tempItem.GetComponent<Data>().GetInt("type"), tempItem.GetComponent<Data>().GetInt("no"), tempItem.GetComponent<Data>().GetInt("index"));
            });
        }

        exitButton.onClick.AddListener(() => {
            SceneManager.LoadScene("LobbyScene", LoadSceneMode.Single);
        });

        characterTab.onClick.AddListener(() => {
            if (showType != 0)
            {
                showType = 0;
                characterTab.GetComponent<Image>().sprite = tab1_selected;
                arrowTab.GetComponent<Image>().sprite = tab2;
                etcTab.GetComponent<Image>().sprite = tab3;
            }
        });
        arrowTab.onClick.AddListener(() => {
            if (showType != 1)
            {
                showType = 1;
                characterTab.GetComponent<Image>().sprite = tab1;
                arrowTab.GetComponent<Image>().sprite = tab2_selected;
                etcTab.GetComponent<Image>().sprite = tab3;
            }
        });
        etcTab.onClick.AddListener(() => {
            if (showType != 2)
            {
                showType = 2;
                characterTab.GetComponent<Image>().sprite = tab1;
                arrowTab.GetComponent<Image>().sprite = tab2;
                etcTab.GetComponent<Image>().sprite = tab3_selected;
            }
        });
        buyButton.onClick.AddListener(() =>
        {
            if (displayItemIndex > -1)
            {
                JObject jObject = new JObject{
                    {"type", CTSHeader.BUY_ITEM },
                    {"item_type", UserData.shopItems[displayItemIndex].type},
                    {"no", UserData.shopItems[displayItemIndex].no }
                };
                sock.Send(jObject);
            }
        });
    }

    void Update()
    {
        if (gold != UserData.gold)
        {
            gold = UserData.gold;

            goldLabel.text = UserData.gold.ToString();
        }

        if (hyb != UserData.hyb)
        {
            hyb = UserData.hyb;

            hybLabel.text = UserData.hyb.ToString();
        }

        if (oldShowType != showType)
        {
            oldShowType = showType;

            if (showType == 0)
            {
                characterList.SetActive(true);
                arrowList.SetActive(false);
                etcList.SetActive(false);
            }
            else if (showType == 1)
            {
                characterList.SetActive(false);
                arrowList.SetActive(true);
                etcList.SetActive(false);
            }
            else if (showType == 2)
            {
                characterList.SetActive(false);
                arrowList.SetActive(false);
                etcList.SetActive(true);
            }
        }
    }

    void SetDisplay(int type, int no, int index)
    {
        displayItemIndex = index;

        if (type == 0)
        {
            displayItemImg.sprite = Resources.Load<Sprite>("Sprites/Character/character" + no + "_0");
            displayItemImg.rectTransform.sizeDelta = new Vector2(displayItemImgFrame.rectTransform.sizeDelta.x, displayItemImgFrame.rectTransform.sizeDelta.y);
            displayItemImg.type = Image.Type.Simple;
        }
        else if (type == 1)
        {
            displayItemImg.sprite = Resources.Load<Sprite>("Sprites/Arrow/arrow" + no);
            displayItemImg.rectTransform.sizeDelta = new Vector2(displayItemImgFrame.rectTransform.sizeDelta.y / 4, displayItemImgFrame.rectTransform.sizeDelta.y);
            displayItemImg.type = Image.Type.Simple;
        }
        displayItemImg.color = new Color(255, 255, 255, 255);

        Item param = ItemList.Items.Find(p => (p.type == type && p.no == no));
        displayItemName.text = param.name;
        displayItemDesc.text = param.desc;
        displayItemPrice.text = string.Format("{0:n0}", UserData.shopItems[index].price) + (UserData.shopItems[index].price_type == 0 ? " G" : " HYB");
        if (UserData.shopItems[index].price_type == 0)
            displayItemPriceType.sprite = Resources.Load<Sprite>("Sprites/UI/Gold");
        else
            displayItemPriceType.sprite = Resources.Load<Sprite>("Sprites/UI/Hyb");
    }
}
