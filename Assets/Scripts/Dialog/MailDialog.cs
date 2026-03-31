using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json.Linq;

public class MailDialog : MonoBehaviour
{
    public Button closeBtn;
    public GameObject gameResult;
    public GameObject friend;
    public GameObject notice;

    public GameObject mailContent;

    public TCPSocket sock;

    public void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            transform.parent.gameObject.SetActive(false);
            gameObject.SetActive(false);
        });
    }

    public void AddMail(int index, int type, int from, string content, int read)
    {
        GameObject newMail;
        GameObject ins;

        if (type == 0)
            ins = notice;
        else if (type == 1)
            ins = gameResult;
        else
            ins = friend;

        newMail = Instantiate(ins, mailContent.transform);
        newMail.GetComponent<Data>().Set("index", index);
        newMail.GetComponent<Data>().Set("type", type);
        newMail.transform.GetChild(2).GetComponent<Button>().onClick.AddListener(() =>
        {
            DeleteMail(newMail.GetComponent<Data>().GetInt("index"));
        });

        if (type == 0)
        {
            newMail.transform.GetChild(0).GetComponent<Text>().text = content;

            newMail.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(() =>
            {
                ShowDialog(newMail.GetComponent<Data>().GetInt("index"));
            });
        }
        else if (type == 1)
        {
            newMail.GetComponent<Data>().Set("content", content);
            newMail.transform.GetChild(0).GetComponent<Text>().text = content.Split(',')[0] + " 게임 결과";

            newMail.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(() =>
            {
                ShowGameResult(newMail.GetComponent<Data>().GetInt("index"));
            });
        }
        else if (type == 2)
        {
            newMail.transform.GetChild(0).GetComponent<Text>().text = content;
        }

        if (read == 1)
            newMail.transform.GetChild(3).gameObject.SetActive(false);
    }

    public void ShowDialog(int index)
    {
        Mail m = UserData.mails.Find(p => p.index == index);

        foreach (Transform t in mailContent.transform)
            if (t.GetComponent<Data>().GetInt("index").Equals(index))
                t.transform.GetChild(3).gameObject.SetActive(false);

        if (m.read == 0)
        {
            JObject send = new JObject {
                { "type", CTSHeader.READ_MAIL},
                { "index", index }
            };
            UserData.nonReadMail--;
            m.read = 1;
        }
        PopUpSystem.PopUpAlert(m.content);
    }

    public void ShowGameResult(int index)
    {

    }

    public void DeleteMail(int index) // Decline도 담당
    {
        JObject send = new JObject {
                { "type", CTSHeader.DELETE_MAIL},
                { "index", index }
            };

        sock.Send(send);

        foreach (Transform t in mailContent.transform)
            if (t.GetComponent<Data>().GetInt("index").Equals(index))
                Destroy(t.gameObject);
           
        Mail m = UserData.mails.Find(p => p.index == index);

        if (m.read == 0)
        {
            UserData.nonReadMail--;
        }

        UserData.mails.Remove(m);
    }
}
