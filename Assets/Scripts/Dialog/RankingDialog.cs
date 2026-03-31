using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RankingDialog : MonoBehaviour
{
    public Button TopBtn;
    public Button MyBtn;
    public Button CloseBtn;

    public Image InfoCharacter;
    public Text InfoNick;
    public Text InfoLevel;
    public Text InfoWL;
    public Text InfoSD;
    public Text UpdateDate;

    public GameObject TopRanking;
    public GameObject MyRanking;
    public GameObject rankingContent;
    void Start()
    {
        CloseBtn.onClick.AddListener(() =>
        {
            transform.parent.gameObject.SetActive(false);
            gameObject.SetActive(false);
        });

        TopBtn.onClick.AddListener(() =>
        {
            MyRanking.SetActive(false);
            TopRanking.SetActive(true);
        });

        MyBtn.onClick.AddListener(() =>
        {
            TopRanking.SetActive(false);
            MyRanking.SetActive(true);
        });
    }

    public void AddRanking(int type, int index, int level, string name, int win, int lose, int survival, int death, int character)
    {
        if (type == 0)
        {
            GameObject newRanking = Instantiate(rankingContent, TopRanking.transform);

            newRanking.transform.GetChild(0).GetComponent<Text>().text = index.ToString();
            newRanking.transform.GetChild(1).GetComponent<Text>().text = level.ToString();
            newRanking.transform.GetChild(2).GetComponent<Text>().text = name;
            newRanking.transform.GetChild(3).GetComponent<Text>().text = win + " / " + lose + " / " + survival + " / " + lose;
            newRanking.GetComponent<Data>().Set("index", index);
            newRanking.GetComponent<Data>().Set("type", type);
            newRanking.GetComponent<Data>().Set("character", character);
            newRanking.GetComponent<Data>().Set("nick", name);
            newRanking.GetComponent<Data>().Set("level", level);
            newRanking.GetComponent<Data>().Set("win", win);
            newRanking.GetComponent<Data>().Set("lose", lose);
            newRanking.GetComponent<Data>().Set("survival", survival);
            newRanking.GetComponent<Data>().Set("death", death);

            if (name.Equals(UserData.nick))
                newRanking.GetComponent<Image>().color = new Color(0.5f, 1f, 0f, 0.4f);

            newRanking.transform.GetComponent<Button>().onClick.AddListener(() =>
            {
                InfoCharacter.sprite = Resources.Load<Sprite>("Sprites/Character/character" + newRanking.GetComponent<Data>().GetInt("character") + "_0");
                InfoNick.text = newRanking.GetComponent<Data>().GetString("nick");
                InfoLevel.text = "Lv. " + newRanking.GetComponent<Data>().GetInt("level");
                InfoWL.text = newRanking.GetComponent<Data>().GetInt("win") + "승 " + newRanking.GetComponent<Data>().GetInt("lose") + "패";
                InfoSD.text = newRanking.GetComponent<Data>().GetInt("survival") + "생 " + newRanking.GetComponent<Data>().GetInt("death") + "사";
            });
        }
        else
        {
            GameObject newRanking = Instantiate(rankingContent, MyRanking.transform);

            newRanking.transform.GetChild(0).GetComponent<Text>().text = index.ToString();
            newRanking.transform.GetChild(1).GetComponent<Text>().text = level.ToString();
            newRanking.transform.GetChild(2).GetComponent<Text>().text = name;
            newRanking.transform.GetChild(3).GetComponent<Text>().text = win + " / " + lose + " / " + survival + " / " + lose;
            newRanking.GetComponent<Data>().Set("index", index);
            newRanking.GetComponent<Data>().Set("type", type);
            newRanking.GetComponent<Data>().Set("character", character);
            newRanking.GetComponent<Data>().Set("nick", name);
            newRanking.GetComponent<Data>().Set("level", level);
            newRanking.GetComponent<Data>().Set("win", win);
            newRanking.GetComponent<Data>().Set("lose", lose);
            newRanking.GetComponent<Data>().Set("survival", survival);
            newRanking.GetComponent<Data>().Set("death", death);

            if (name.Equals(UserData.nick))
                newRanking.GetComponent<Image>().color = new Color(0.5f, 1f, 0f, 0.4f);

            newRanking.transform.GetComponent<Button>().onClick.AddListener(() =>
            {
                InfoCharacter.sprite = Resources.Load<Sprite>("Sprites/Character/character" + newRanking.GetComponent<Data>().GetInt("character") + "_0");
                InfoNick.text = newRanking.GetComponent<Data>().GetString("nick");
                InfoLevel.text = "Lv. " + newRanking.GetComponent<Data>().GetInt("level");
                InfoWL.text = newRanking.GetComponent<Data>().GetInt("win") + "승 " + newRanking.GetComponent<Data>().GetInt("lose") + "패";
                InfoSD.text = newRanking.GetComponent<Data>().GetInt("survival") + "생 " + newRanking.GetComponent<Data>().GetInt("death") + "사";
            });
        }


        MyRanking.SetActive(false);
        TopRanking.SetActive(false);
        TopRanking.SetActive(true);
    }
}
