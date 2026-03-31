using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

partial class PacketHandler : MonoBehaviour
{
    public GameObject gameManager;
    public GameObject chatbox;
    public GameObject mychatbox;
    public GameObject infotext;
    public GameObject gamechat;
    public SoundManagerScript soundManager;
    void Awake()
    {
        DontDestroyOnLoad(this);
    }
    public void MessageReceive(JObject msg)
    {
        switch ((int)msg["header"])
        {
            case STCHeader.LOGIN:
                Login(msg); break;
            case STCHeader.REGISTER:
                Register((int)msg["type"]); break;
            case STCHeader.CHAT:
                Chat(msg); break;
            case STCHeader.USER_DATA:
                UserDataReceive(msg); break;
            case STCHeader.CONNECTIONS:
                Connections(msg); break;
            case STCHeader.LIST_RESET:
                ListReset(msg); break;
            case STCHeader.LIST_ADD:
                ListAdd(msg); break;
            case STCHeader.LIST_MODIFY:
                ListModify(msg); break;
            case STCHeader.INFO:
                InfoMessage(msg); break;
            case STCHeader.ATTACK:
                Attack(msg); break;
            case STCHeader.GET_ROLE_HISTORY:
                GetRoleHistory(msg); break;
            case STCHeader.GET_SHOP:
                GetShop(msg); break;
            case STCHeader.GET_STORAGE:
                GetStorage(msg); break;
            case STCHeader.GET_MAIL:
                GetMail(msg); break;
            case STCHeader.GET_RANKING:
                GetRanking(msg); break;
            case STCHeader.GET_FRIEND:
                GetFriend(msg); break;
            case STCHeader.GET_FRIEND_REQUEST:
                GetFriendRequest(msg); break;
        }
    }
}
