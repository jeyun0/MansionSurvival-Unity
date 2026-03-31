using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Experimental.UIElements;
using UnityEngine.UI;
using Newtonsoft.Json.Linq;


public class Table : MonoBehaviour
{
    public Game Game;
    public Text attackChance;
    private UnityEngine.UI.Image image;
    private Vector3 startPos;
    private Sprite arrowSprite;
    RectTransform myrect;
    RectTransform tmp_rect;
    bool isDragging = false;
    int ac = 0;

    TCPSocket sock;
    
    void Start()
    {
        sock = GameObject.Find("SocketClient").GetComponent<TCPSocket>();

        arrowSprite = Resources.Load<Sprite>("Sprites/Arrow/arrow" + UserData.arrow.ToString());
        myrect = transform.GetChild(3).GetChild(0).GetComponent<RectTransform>();
    }
    void Update()
    {
        if (UserData.status != RoomStatus.OnRound || UserData.dead || !UserData.attackable || UserData.skip)
        {
            if (isDragging)
            {
                isDragging = false;
                image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0);
            }
            
        }
            

        if (ac != UserData.attackChance)
        {
            ac = UserData.attackChance;
            attackChance.text = "남은 공격 기회 : " + UserData.attackChance;
        }
            
        //#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        /*
                if (Input.touchCount > 0)
                {
                    Touch touch = Input.GetTouch(0);
                    if (touch.phase == TouchPhase.Began)
                    {
                        if (image == null)
                            CreateLine();

                        image.sprite = arrowSprite;
                        image.type = UnityEngine.UI.Image.Type.Sliced;
                        image.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0);

                        image.transform.position = touch.position;
                        startPos = touch.position;
                        image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 27f);

                    }
                    else if (touch.phase == TouchPhase.Ended && image)
                    {
                        double distance = Vector3.Distance(startPos, touch.position);
                        Vector2 pos = touch.position;
                        image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float)distance);
                        if (touch.position.y > startPos.y)
                            image.transform.eulerAngles = Vector3.forward * (int)(Math.Atan(-(startPos.x - pos.x) / (startPos.y - pos.y)) * 180 / Math.PI);
                        else
                            image.transform.eulerAngles = Vector3.forward * (int)(180 + Math.Atan(-(startPos.x - pos.x) / (startPos.y - pos.y)) * 180 / Math.PI);
                    }
                    else if (touch.phase == TouchPhase.Moved)
                    {
                        double distance = Vector3.Distance(startPos, touch.position);
                        Vector2 pos = touch.position;
                        image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float)distance);
                        if (touch.position.y > startPos.y)
                            image.transform.eulerAngles = Vector3.forward * (int)(Math.Atan(-(startPos.x - pos.x) / (startPos.y - pos.y)) * 180 / Math.PI);
                        else
                            image.transform.eulerAngles = Vector3.forward * (int)(180 + Math.Atan(-(startPos.x - pos.x) / (startPos.y - pos.y)) * 180 / Math.PI);
                    }
                }
                */
        //#else
        if (!UserData.skip)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(myrect, Input.mousePosition))
                    isDragging = true;
                else
                    return;

                if (image == null)
                    CreateLine();
                
                image.type = UnityEngine.UI.Image.Type.Sliced;
                image.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0);

                image.transform.position = Input.mousePosition;
                startPos = Input.mousePosition;

                image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 27f);

            }
            else if (Input.GetMouseButtonUp(0) && image && isDragging)
            {
                isDragging = false;
                image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0);

                List<GameUser> users;

                if (UserData.stage == 1)
                    users = UserData.bedGameUsers;
                else if (UserData.stage == 2)
                    users = UserData.studyGameUsers;
                else
                    users = UserData.bathGameUsers;

                if (users.Count <= 1)
                    return;

                JObject send = new JObject();
                if (!UserData.attacked)
                {
                    if (UserData.attackChance > 0)
                    {
                        for (int i = 0; i < users.Count - 1; i++)
                        {
                            tmp_rect = transform.GetChild(2 + users.Count).GetChild(i).GetChild(0).GetComponent<RectTransform>();
                            if (RectTransformUtility.RectangleContainsScreenPoint(tmp_rect, Input.mousePosition))
                            {
                                send.Add("type", CTSHeader.ATTACK);
                                send.Add("attack", users[i + 1].pick);
                                sock.Send(send);
                                UserData.delayTime = DateTime.Now.Ticks / 100000 + 200;
                                UserData.attackChance--;
                                UserData.attacked = true;

                                return;
                            }
                        }
                    }
                }
                else
                {
                    send.Add("type", CTSHeader.ATTACK);
                    send.Add("attack", -1);
                    sock.Send(send);
                    UserData.attacked = false;
                }
            }
            else if (Input.GetMouseButton(0) && isDragging)
            {
                double distance = Vector3.Distance(startPos, Input.mousePosition);
                Vector2 pos = Input.mousePosition;
                image.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float)distance);
                if (Input.mousePosition.y > startPos.y)
                    image.transform.eulerAngles = Vector3.forward * (int)(Math.Atan(-(startPos.x - pos.x) / (startPos.y - pos.y)) * 180 / Math.PI);
                else
                    image.transform.eulerAngles = Vector3.forward * (int)(180 + Math.Atan(-(startPos.x - pos.x) / (startPos.y - pos.y)) * 180 / Math.PI);
            }
        }
        else if (UserData.skip)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Game.ChatWrite("스킵한 상태에선 공격 및\n공격취소가 불가능합니다.", TextAnchor.MiddleCenter, 1f, 0f, 0f);
            }
        }

        //#endif
    }

    public static Rect RectTransformToScreenSpace(RectTransform transform)
    {
        Vector2 size = Vector2.Scale(transform.rect.size, transform.lossyScale);
        return new Rect((Vector2)transform.position - (size * 0.5f), size);
    }

    void CreateLine()
    {
        image = new GameObject("thisisaline").AddComponent<UnityEngine.UI.Image>();
        image.color = Color.white;
        image.transform.SetParent(this.transform);
        image.sprite = arrowSprite;
    }
}
