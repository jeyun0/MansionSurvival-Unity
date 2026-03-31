using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

partial class PacketHandler
{
    void InfoMessage(JObject msg)
    {
        JToken typeToken;
        int stage = 0;
        if (msg.TryGetValue("stage", out typeToken))
            stage = typeToken.Value<int>();
        switch ((int)msg["type"])
        {
            case 0:
                InfoWrite("잠시 후 게임이 시작됩니다!", 1, 1, 1);
                break;
            case 1:
                InfoWrite("퇴장으로 인해 시작 대기상태로 전환되었습니다", 0.5f, 0.5f, 0.5f);
                break;
            case 2:
                SoundManagerScript.PlaySE("enter");
                InfoWrite((string)msg["nick"] + " 님이 입장하셨습니다", 0.5f, 0.5f, 0.5f);
                break;
            case 3:
                InfoWrite("[분장] 누군가가 역할을 확인하면\n" + UserData.GetRoleName((int)msg["role"]) + " 로 공개됩니다.", 0f, 0.5f, 1f);
                break;
            case 4:
                InfoWrite("[탐색]" + UserData.roomUsers[(int)msg["pick"]].nick + " 님의 역할은\n" + UserData.GetRoleName((int)msg["role"]) + " 입니다", 0f, 0.5f, 1f);
                RoomUser ru = UserData.roomUsers[(int)msg["pick"]];
                ru.expectedRole = (int)msg["role"];
                GameObject.Find("pick" + Convert.ToString(ru.pick + 1)).transform.GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Role/" + UserData.GetRoleSpriteName((int)msg["role"]));
                break;
            case 5:
                InfoWrite("[조련] '" + UserData.GetRoleName((int)msg["role"]) + "' " + UserData.roomUsers[(int)msg["pick"]].nick + " 님은 이제 '애완견'입니다\n" + UserData.roomUsers[(int)msg["pick"]].nick + " 님은 나와 같은 방으로 이동합니다", 0f, 0.5f, 1f);
                RoomUser ru2 = UserData.roomUsers[(int)msg["pick"]];
                ru2.expectedRole = (int)msg["role"];
                GameObject.Find("pick" + Convert.ToString(ru2.pick + 1)).transform.GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Role/" + UserData.GetRoleSpriteName((int)msg["role"]));
                GameObject.Find("pick" + Convert.ToString(ru2.pick + 1)).transform.GetChild(5).gameObject.SetActive(true);
                break;
            case 6:
                if (UserData.dead)
                {
                    if (stage == 1)
                        BedChatWrite("라운드가 종료되었습니다", TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                    else if (stage == 2)
                        StudyChatWrite("라운드가 종료되었습니다", TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                    else
                        BathChatWrite("라운드가 종료되었습니다", TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                }
                else
                {
                    InfoWrite("라운드가 종료되었습니다", 0.1f, 0.7f, 0.3f);
                }
                
                break;
            case 7:
                if (UserData.dead)
                {
                    if (stage == 1)
                        BedChatWrite((string)msg["anick"] + " 의 " + (string)msg["tnick"] + " 공격!", TextAnchor.MiddleCenter, 1f, 0.9f, 0.2f);
                    else if (stage == 2)
                        StudyChatWrite((string)msg["anick"] + " 의 " + (string)msg["tnick"] + " 공격!", TextAnchor.MiddleCenter, 1f, 0.9f, 0.2f);
                    else
                        BathChatWrite((string)msg["anick"] + " 의 " + (string)msg["tnick"] + " 공격!", TextAnchor.MiddleCenter, 1f, 0.9f, 0.2f);
                }
                else
                {
                    InfoWrite((string)msg["anick"] + " 의 " + (string)msg["tnick"] + " 공격!", 1f, 0.9f, 0.2f);
                }
                break;
            case 8:
                if (UserData.dead)
                {
                    if (stage == 1)
                        BedChatWrite("공격이 종료되었습니다", TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                    else if (stage == 2)
                        StudyChatWrite("공격이 종료되었습니다", TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                    else
                        BathChatWrite("공격이 종료되었습니다", TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                }
                else
                {
                    InfoWrite("공격이 종료되었습니다", 0.1f, 0.7f, 0.3f);
                }
                
                break;
            case 9:
                string list = "";
                if (((string)msg["death"]).Equals(""))
                {
                    list = "없습니다";
                }
                else
                {
                    string[] receiveList = ((string)msg["death"]).Split(',');
                    for (int i = 0; i < receiveList.Length; i++)
                    {
                        list += UserData.roomUsers[int.Parse(receiveList[i])].nick + ((i + 1) % 3 == 0 ? "  \n" : "  ");
                        UserData.gameCanvas.GetComponent<Game>().SetDeadBottomUser(int.Parse(receiveList[i]));
                    }
                }

                    
                if (UserData.dead)
                {
                    BedChatWrite((int)msg["round"] + "라운드 사망자 \n" + list, TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                    StudyChatWrite((int)msg["round"] + "라운드 사망자 \n" + list, TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                    BathChatWrite((int)msg["round"] + "라운드 사망자 \n" + list, TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                }
                else
                {
                    InfoWrite((int)msg["round"] + "라운드 사망자 \n" + list, 0.1f, 0.7f, 0.3f);
                }

                break;
            case 10:
                if (UserData.dead)
                {
                    if (stage == 1)
                        BedChatWrite(UserData.roomUsers[(int)msg["pick"]].nick + " 님 사망하였습니다", TextAnchor.MiddleCenter, 0.8f, 0.2f, 0.2f);
                    else if (stage == 2)
                        StudyChatWrite(UserData.roomUsers[(int)msg["pick"]].nick + " 님 사망하였습니다", TextAnchor.MiddleCenter, 0.8f, 0.2f, 0.2f);
                    else
                        BathChatWrite(UserData.roomUsers[(int)msg["pick"]].nick + " 님 사망하였습니다", TextAnchor.MiddleCenter, 0.8f, 0.2f, 0.2f);
                }
                else
                {
                    InfoWrite(UserData.roomUsers[(int)msg["pick"]].nick + " 님 사망하였습니다", 0.8f, 0.2f, 0.2f);
                }
                
                UserData.gameCanvas.GetComponent<Game>().SetDeadUser((int)msg["stage"], (int)msg["pick"]);
                break;
            case 11:
                if (UserData.dead)
                {
                    if (stage == 1)
                        BedChatWrite("아무일도 일어나지 않았습니다.", TextAnchor.MiddleCenter, 1f, 0.9f, 0.2f);
                    else if (stage == 2)
                        StudyChatWrite("아무일도 일어나지 않았습니다.", TextAnchor.MiddleCenter, 1f, 0.9f, 0.2f);
                    else
                        BathChatWrite("아무일도 일어나지 않았습니다.", TextAnchor.MiddleCenter, 1f, 0.9f, 0.2f);
                }
                else
                {
                    InfoWrite("아무일도 일어나지 않았습니다.", 1f, 0.9f, 0.2f);
                }
                
                break;
            case 12:
                if (UserData.dead)
                {
                    if (stage == 1)
                        BedChatWrite((string)msg["nick"] + " 님이 스킵하셨습니다", TextAnchor.MiddleCenter, 0.5f, 0f, 0f);
                    else if (stage == 2)
                        StudyChatWrite((string)msg["nick"] + " 님이 스킵하셨습니다", TextAnchor.MiddleCenter, 0.5f, 0f, 0f);
                    else
                        BathChatWrite((string)msg["nick"] + " 님이 스킵하셨습니다", TextAnchor.MiddleCenter, 0.5f, 0f, 0f);
                }
                else
                {
                    InfoWrite((string)msg["nick"] + " 님이 스킵하셨습니다", 0.5f, 0f, 0f);
                }
                
                break;
            case 13:
                if (UserData.dead)
                {
                    if (stage == 1)
                        BedChatWrite((string)msg["nick"] + " 님이 스킵취소하셨습니다", TextAnchor.MiddleCenter, 0.5f, 0f, 0f);
                    else if (stage == 2)
                        StudyChatWrite((string)msg["nick"] + " 님이 스킵취소하셨습니다", TextAnchor.MiddleCenter, 0.5f, 0f, 0f);
                    else
                        BathChatWrite((string)msg["nick"] + " 님이 스킵취소하셨습니다", TextAnchor.MiddleCenter, 0.5f, 0f, 0f);
                }
                else
                {
                    InfoWrite((string)msg["nick"] + " 님이 스킵취소하셨습니다", 0.5f, 0f, 0f);
                }
                
                break;
            case 14:
                InfoWrite("현재 사살하지 않은 라운드는 \"" + (int)msg["nkr"] + "\"회 입니다\n" + (int)msg["max"] + "회시 사망합니다", 0.5f, 0f, 0f);
                break;
            case 15:
                if (UserData.dead)
                {
                    BedChatWrite("방 선택이 완료되었습니다\n잠시 후 라운드 시작합니다", TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                    StudyChatWrite("방 선택이 완료되었습니다\n잠시 후 라운드 시작합니다", TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                    BathChatWrite("방 선택이 완료되었습니다\n잠시 후 라운드 시작합니다", TextAnchor.MiddleCenter, 0.1f, 0.7f, 0.3f);
                }
                else
                {
                    InfoWrite("방 선택이 완료되었습니다\n잠시 후 라운드 시작합니다", 0.1f, 0.7f, 0.3f);
                }
                break;
            case 16:
                if (UserData.dead)
                {
                    if (stage == 1)
                        BedChatWrite("누군가가 10초이내에 공격 혹은 공격취소를 하여\n타이머가 10초로 설정되었습니다.", TextAnchor.MiddleCenter, 0f, 0.5f, 1f);
                    else if (stage == 2)
                        StudyChatWrite("누군가가 10초이내에 공격 혹은 공격취소를 하여\n타이머가 10초로 설정되었습니다.", TextAnchor.MiddleCenter, 0f, 0.5f, 1f);
                    else
                        BathChatWrite("누군가가 10초이내에 공격 혹은 공격취소를 하여\n타이머가 10초로 설정되었습니다.", TextAnchor.MiddleCenter, 0f, 0.5f, 1f);
                }
                else
                {
                    InfoWrite("누군가가 10초이내에 공격 혹은 공격취소를 하여\n타이머가 10초로 설정되었습니다.", 0f, 0.5f, 1f);
                }

                break;
            case 17:
                InfoWrite("[조사]" + UserData.roomUsers[(int)msg["pick"]].nick + " 님의 역할은 " + UserData.GetRoleName((int)msg["role"]) + " 입니다", 0f, 0.5f, 1f);
                RoomUser ru3 = UserData.roomUsers[(int)msg["pick"]];
                ru3.expectedRole = (int)msg["role"];
                GameObject.Find("pick" + Convert.ToString(ru3.pick + 1)).transform.GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Role/" + UserData.GetRoleSpriteName((int)msg["role"]));
                break;
            case 18:
                InfoWrite("스킵한 상태에선 공격 및\n공격취소가 불가능합니다.", 1f, 0f, 0f);
                break;
            case 19:
                PopUpSystem.PopUpAlert("이미 보유한 아이템입니다.");
                break;
            case 20:
                PopUpSystem.PopUpAlert("골드가 부족합니다.");
                break;
            case 21:
                PopUpSystem.PopUpAlert("힙이 부족합니다.");
                break;
            case 22:
                PopUpSystem.PopUpAlert("구입 완료하였습니다.");
                break;
            case 23:
                PopUpSystem.PopUpAlert("장착 완료하였습니다.");
                break;

        }
    }
    void Chat(JObject msg)
    {
        if (SceneManager.GetActiveScene().name.Equals("RoomScene"))
        {
            ChatWrite((string)msg["nick"], (string)msg["text"]);
        }
        if (SceneManager.GetActiveScene().name.Equals("GameScene"))
        {
            if (UserData.status == RoomStatus.Result)
            {
                ChatWrite((string)msg["text"], 1f, 1f, 1f);
            }
            else
            {
                if (UserData.dead)
                {
                    int stage = (int)msg["stage"];
                    if (stage == 0)
                    {
                        BedChatWrite((string)msg["text"], TextAnchor.UpperLeft, 0.7f, 0.7f, 0.7f);
                        StudyChatWrite((string)msg["text"], TextAnchor.UpperLeft, 0.7f, 0.7f, 0.7f);
                        BathChatWrite((string)msg["text"], TextAnchor.UpperLeft, 0.7f, 0.7f, 0.7f);
                    }
                    else if (stage == 1)
                    {
                        BedChatWrite((string)msg["text"], TextAnchor.UpperLeft, 1f, 1f, 1f);
                    }
                    else if (stage == 2)
                    {
                        StudyChatWrite((string)msg["text"], TextAnchor.UpperLeft, 1f, 1f, 1f);
                    }
                    else if (stage == 3)
                    {
                        BathChatWrite((string)msg["text"], TextAnchor.UpperLeft, 1f, 1f, 1f);
                    }
                }
                else
                {
                    ChatWrite((string)msg["text"], 1f, 1f, 1f);
                }
            }
        }
    }

    void Login(JObject jObject)
    {
        switch ((int)jObject["type"])
        {
            case 0:
                // Success
                SceneManager.LoadScene("LobbyScene", LoadSceneMode.Single);

                break;
            case 1:
                // Register

                //GameObject dialog = GameObject.Find("DialogCanvas");
                GameObject loginCanvas = GameObject.FindGameObjectWithTag("Login");
                loginCanvas.gameObject.SetActive(false);

                PopUpSystem.PopUpNick();

                break;
            case 2:
                ShutdownDialog("접속 불가능한 아이디입니다.");

                break;
            case 3:
                ShutdownDialog("다른 기기에서 접속이 확인되어 게임을 종료합니다.");

                break;
        }
    }

    void Register(int type)
    {
        switch(type)
        {
            case 0:
                // 불가능!
                ConfirmDialog("사용할 수 없는 닉네임입니다.\n(2~10자 한글, 영문, 숫자 가능)");

                UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
                UserData.dialogCanvas.transform.GetChild(0).transform.GetChild(0).gameObject.SetActive(true);

                break;
            case 1:
                SceneManager.LoadScene("LobbyScene", LoadSceneMode.Single);

                break;
        }
    }

    void UserDataReceive(JObject jObject)
    {
        // Load Data
        JToken typeToken;
        if (jObject.TryGetValue("no", out typeToken)) UserData.no = typeToken.Value<int>();
        if (jObject.TryGetValue("id", out typeToken)) UserData.userId = typeToken.Value<string>();
        if (jObject.TryGetValue("nick", out typeToken)) UserData.nick = typeToken.Value<string>();
        if (jObject.TryGetValue("level", out typeToken)) UserData.level = typeToken.Value<int>();
        if (jObject.TryGetValue("exp", out typeToken)) UserData.exp = typeToken.Value<int>();
        if (jObject.TryGetValue("max_exp", out typeToken)) UserData.maxExp = typeToken.Value<int>();
        if (jObject.TryGetValue("gold", out typeToken)) UserData.gold = typeToken.Value<int>();
        if (jObject.TryGetValue("hyb", out typeToken)) UserData.hyb = typeToken.Value<int>();
        if (jObject.TryGetValue("win", out typeToken)) UserData.win = typeToken.Value<int>();
        if (jObject.TryGetValue("lose", out typeToken)) UserData.lose = typeToken.Value<int>();
        if (jObject.TryGetValue("survival", out typeToken)) UserData.survival = typeToken.Value<int>();
        if (jObject.TryGetValue("death", out typeToken)) UserData.death = typeToken.Value<int>();
        if (jObject.TryGetValue("character", out typeToken)) UserData.character = typeToken.Value<int>();
        if (jObject.TryGetValue("arrow", out typeToken)) UserData.arrow = typeToken.Value<int>();
        if (jObject.TryGetValue("server", out typeToken)) UserData.server = typeToken.Value<int>();

        if (jObject.TryGetValue("bed_timer", out typeToken)) UserData.bedroom_timer = typeToken.Value<int>();
        if (jObject.TryGetValue("study_timer", out typeToken)) UserData.study_timer = typeToken.Value<int>();
        if (jObject.TryGetValue("bath_timer", out typeToken)) UserData.bathroom_timer = typeToken.Value<int>();

        if (jObject.TryGetValue("skip", out typeToken)) UserData.skip = typeToken.Value<int>() == 1 ? true : false;
        if (jObject.TryGetValue("dead", out typeToken)) UserData.dead = typeToken.Value<int>() == 1 ? true : false;
        if (jObject.TryGetValue("role", out typeToken)) UserData.role = typeToken.Value<int>();
        if (jObject.TryGetValue("round", out typeToken)) UserData.round = typeToken.Value<int>();
        if (jObject.TryGetValue("stage", out typeToken)) UserData.stage = typeToken.Value<int>();
        if (jObject.TryGetValue("move_stage", out typeToken)) UserData.moveStage = typeToken.Value<int>();
        if (jObject.TryGetValue("status", out typeToken)) UserData.status = typeToken.Value<int>();
        if (jObject.TryGetValue("attack_chance", out typeToken)) UserData.attackChance = typeToken.Value<int>();
        if (jObject.TryGetValue("episode", out typeToken)) UserData.episode = typeToken.Value<int>();
        if (jObject.TryGetValue("attackable", out typeToken)) UserData.attackable = typeToken.Value<int>() == 1 ? true : false;
        if (jObject.TryGetValue("roles", out typeToken))
        {
            string[] temp = typeToken.Value<string>().Split(',');

            UserData.assignedRoles.Clear();

            foreach (string i in temp)
            {
                UserData.assignedRoles.Add(int.Parse(i));
            }


        }

        if (SceneManager.GetActiveScene().name.Equals("LoginScene"))
        {

        }
        else if (SceneManager.GetActiveScene().name.Equals("LobbyScene"))
        {

        }
    }

    void Connections(JObject msg)
    {
        switch ((int)msg["type"])
        {
            case 0: // ADD
                UserData.connections.Add((string)msg["nick"]);

                break;
            case 1: // DELETE
                UserData.connections.Remove((string)msg["nick"]);

                break;
        }
    }

    void ListReset(JObject msg)
    {
        switch ((int)msg["type"])
        {
            case 0: // Lobby
                UserData.connections.Clear();
                UserData.roomUsers.Clear();
                UserData.bedGameUsers.Clear();
                UserData.studyGameUsers.Clear();
                UserData.bathGameUsers.Clear();
                UserData.bedAttackList.Clear();
                UserData.studyAttackList.Clear();
                UserData.bathAttackList.Clear();
                UserData.status = 0;
                UserData.myPick = 0;
                UserData.pet = 0;
                UserData.role = -1;
                UserData.stage = 0;
                UserData.round = 0;
                UserData.moveStage = 0;
                UserData.dead = false;
                UserData.expectUser = -1;
                UserData.result = false;
                UserData.attacked = false;
                UserData.assignedRoles.Clear();
                UserData.gameCanvas = null;
                UserData.chatContent = null;
                UserData.bedchatContent = null;
                UserData.studychatContent = null;
                UserData.bathchatContent = null;
                UserData.resultList.Clear();
                UserData.chatType = null;
                SoundManagerScript.StopBGM();

                SceneManager.LoadScene("LobbyScene", LoadSceneMode.Single);
                break;
            case 1: // Room
                SceneManager.sceneLoaded += RoomUserReset;
                SceneManager.LoadScene("RoomScene",LoadSceneMode.Single);

                break;
            case 2: // Game
                SceneManager.sceneLoaded += GameUserReset;
                SceneManager.LoadScene("GameScene", LoadSceneMode.Single);

                break;
            case 3: // Result
                GameObject.Find("GameCanvas").GetComponent<Game>().Result();
                break;
        }
    }

    void ListAdd(JObject msg)
    {
        switch ((int)msg["type"])
        {
            case 0: // Add Room in Lobby

                break;
            case 1: // Add User in Room
                JToken typeToken;
                int pick;
                string nick;
                int character;
                int arrow;

                if (msg.TryGetValue("pick", out typeToken))
                    pick = typeToken.Value<int>();
                else
                    return;

                if (msg.TryGetValue("nick", out typeToken))
                    nick = typeToken.Value<string>();
                else
                    return;

                if (msg.TryGetValue("character", out typeToken))
                    character = typeToken.Value<int>();
                else
                    return;

                if (msg.TryGetValue("arrow", out typeToken))
                    arrow = typeToken.Value<int>();
                else
                    return;

                if (nick.Equals(UserData.nick))
                    UserData.myPick = pick;

                UserData.roomUsers.Add(pick, new RoomUser(nick, pick, character, arrow));

                if (SceneManager.GetActiveScene().name.Equals("RoomScene"))
                {
                    GameObject newUserPanel = GameObject.Find("pick" + Convert.ToString(pick + 1));
                    newUserPanel.transform.GetChild(0).GetComponent<Text>().text = nick;
                    newUserPanel.transform.GetChild(1).gameObject.SetActive(true);
                }

                break;
            case 2: // Add User in GameRound (Stage)
                string list;

                if (msg.TryGetValue("list", out typeToken))
                    list = typeToken.Value<string>();
                else
                    return;

                string[] p = list.Split(',');
                if (!UserData.dead)
                {
                    List<GameUser> users;

                    if (UserData.stage == 1)
                        users = UserData.bedGameUsers;
                    else if (UserData.stage == 2)
                        users = UserData.studyGameUsers;
                    else
                        users = UserData.bathGameUsers;

                    users.Add(new GameUser(UserData.nick, UserData.myPick, UserData.arrow, UserData.character));

                    GameObject bp = GameObject.Find("BottomPanel");
                    if (!UserData.dead && p.Length <= 1)
                    {
                        SoundManagerScript.PlayBGM("alone");
                    }
                    else
                    {
                        SoundManagerScript.PlayBGM("round" + UserData.round);
                    }

                    for (int i = 0; i < p.Length; i++)
                    {
                        bp.transform.GetChild(UserData.roomUsers[int.Parse(p[i])].pick).GetChild(UserData.round + 1).GetChild(0).GetComponent<Text>().text = UserData.GetStageName(UserData.stage);
                        if (UserData.roomUsers[int.Parse(p[i])].pick != UserData.myPick)
                        {
                            users.Add(new GameUser(UserData.roomUsers[int.Parse(p[i])].nick, UserData.roomUsers[int.Parse(p[i])].pick, UserData.roomUsers[int.Parse(p[i])].arrow, UserData.roomUsers[int.Parse(p[i])].character));
                        }
                    }

                    if (UserData.gameCanvas != null)
                        UserData.gameCanvas.GetComponent<Game>().RefreshTable();
                }
                else
                {
                    List<GameUser> users;
                    int stage = (int)msg["stage"];
                    if (stage == 1)
                    {
                        UserData.bedGameUsers.Clear();
                        UserData.studyGameUsers.Clear();
                        UserData.bathGameUsers.Clear();
                        UserData.bedAttackList.Clear();
                        UserData.studyAttackList.Clear();
                        UserData.bathAttackList.Clear();
                        users = UserData.bedGameUsers;
                    }
                    else if (stage == 2)
                        users = UserData.studyGameUsers;
                    else
                        users = UserData.bathGameUsers;

                    if (!list.Equals(""))
                    {
                        for (int i = 0; i < p.Length; i++)
                        {
                            users.Add(new GameUser(UserData.roomUsers[int.Parse(p[i])].nick, UserData.roomUsers[int.Parse(p[i])].pick, UserData.roomUsers[int.Parse(p[i])].arrow, UserData.roomUsers[int.Parse(p[i])].character));
                        }
                    }

                    if (UserData.gameCanvas != null && stage == 3)
                        UserData.gameCanvas.GetComponent<Game>().RefreshTable();
                }


                break;
            case 3: // ResultAdd
                Result result = new Result();
                result.role = (int)msg["role"];
                result.nick = (string)msg["nick"];
                result.pet = (int)msg["pet"] == 1;
                result.win = (int)msg["win"] == 1;
                result.survival = (int)msg["survival"] == 1;
                result.gold = (int)msg["gold"];
                result.exp = (int)msg["exp"];

                UserData.resultList.Add(result);

                break;
        }
    }

    void ListModify(JObject msg)
    {
        switch ((int)msg["type"])
        {
            case 0:

                break;
            case 1: // Remove User in Room
                int pick = (int)msg["pick"];
                if (SceneManager.GetActiveScene().name.Equals("RoomScene"))
                {
                    GameObject param = GameObject.Find("pick" + Convert.ToString(pick + 1));
                    param.transform.GetChild(0).GetComponent<Text>().text = "";
                    param.transform.GetChild(1).gameObject.SetActive(false);
                    InfoWrite(UserData.roomUsers[pick].nick + " 님이 퇴장하셨습니다", 0.5f, 0.5f, 0.5f);
                    UserData.roomUsers.Remove(pick);
                    SoundManagerScript.PlaySE("exit");
                }
                else if (SceneManager.GetActiveScene().name.Equals("GameScene"))
                {
                    GameObject param = GameObject.Find("pick" + Convert.ToString(pick + 1));
                    
                    if (!UserData.dead)
                        InfoWrite(UserData.roomUsers[pick].nick + " 님이 퇴장하셨습니다", 0.5f, 0.5f, 0.5f);
                    else
                    {
                        BedChatWrite(UserData.roomUsers[pick].nick + " 님이 퇴장하셨습니다", TextAnchor.MiddleCenter, 0.5f, 0.5f, 0.5f);
                        StudyChatWrite(UserData.roomUsers[pick].nick + " 님이 퇴장하셨습니다", TextAnchor.MiddleCenter, 0.5f, 0.5f, 0.5f);
                        BathChatWrite(UserData.roomUsers[pick].nick + " 님이 퇴장하셨습니다", TextAnchor.MiddleCenter, 0.5f, 0.5f, 0.5f);
                    }
                    if (!UserData.roomUsers[pick].dead)
                        param.transform.GetChild(1).GetComponent<Text>().color = new Color(0.8f, 0.1f, 0.1f);
                }
                
                break;
            case 2: // Modify Dead User
                UserData.gameCanvas.GetComponent<Game>().SetDeadUser((int)msg["stage"], (int)msg["pick"]);
                break;
        }
    }
    void RoomUserReset(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Level Loaded");
        Debug.Log(scene.name);
        foreach (RoomUser ru in UserData.roomUsers.Values.Reverse())
        {
            GameObject newUserPanel = GameObject.Find("pick" + Convert.ToString(ru.pick + 1));
            newUserPanel.transform.GetChild(0).GetComponent<Text>().text = ru.nick;
            newUserPanel.transform.GetChild(1).gameObject.SetActive(true);
            if (ru.nick.Equals(UserData.nick))
            {
                InfoWrite(ru.nick + " 님이 입장하셨습니다", 0.5f, 0.5f, 0.5f);
                SoundManagerScript.PlaySE("enter");
            }
        }
        SceneManager.sceneLoaded -= RoomUserReset;
    }

    void GameUserReset(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Level Loaded");
        Debug.Log(scene.name);
        foreach (RoomUser ru in UserData.roomUsers.Values.Reverse())
        {
            GameObject newUserPanel = GameObject.Find("pick" + Convert.ToString(ru.pick + 1));
            newUserPanel.transform.GetChild(1).GetComponent<Text>().text = ru.nick;
        }
        SceneManager.sceneLoaded -= GameUserReset;
    }

    void Attack(JObject message)
    {
        int stage = (int)message["stage"];
        int attacker = (int)message["attacker"];
        int target = (int)message["target"];
        int attackerIndex = 0;
        int targetIndex = 0;

        if (stage == 1)
        {
            if (target != -1)
            {
                for (int i = 0; i < UserData.bedGameUsers.Count; i++)
                {
                    if (attacker == UserData.bedGameUsers[i].pick)
                        attackerIndex = i;
                }
                for (int i = 0; i < UserData.bedGameUsers.Count; i++)
                {
                    if (target == UserData.bedGameUsers[i].pick)
                        targetIndex = i;
                }
                UserData.bedAttackList.Add(attackerIndex, new Attack(attackerIndex, targetIndex));
            }
            else
            {
                for (int i = 0; i < UserData.bedGameUsers.Count; i++)
                {
                    if (attacker == UserData.bedGameUsers[i].pick)
                        attackerIndex = i;
                }
                targetIndex = UserData.bedAttackList[attackerIndex].target;
                UserData.bedAttackList.Remove(attackerIndex);
            }
        }
        else if (stage == 2)
        {
            if (target != -1)
            {
                for (int i = 0; i < UserData.studyGameUsers.Count; i++)
                {
                    if (attacker == UserData.studyGameUsers[i].pick)
                        attackerIndex = i;
                }
                for (int i = 0; i < UserData.studyGameUsers.Count; i++)
                {
                    if (target == UserData.studyGameUsers[i].pick)
                        targetIndex = i;
                }
                UserData.studyAttackList.Add(attackerIndex, new Attack(attackerIndex, targetIndex));
            }
            else
            {
                for (int i = 0; i < UserData.studyGameUsers.Count; i++)
                {
                    if (attacker == UserData.studyGameUsers[i].pick)
                        attackerIndex = i;
                }
                targetIndex = UserData.studyAttackList[attackerIndex].target;
                UserData.studyAttackList.Remove(attackerIndex);
            }
        }
        else if (stage == 3)
        {
            if (target != -1)
            {
                for (int i = 0; i < UserData.bathGameUsers.Count; i++)
                {
                    if (attacker == UserData.bathGameUsers[i].pick)
                        attackerIndex = i;
                }
                for (int i = 0; i < UserData.bathGameUsers.Count; i++)
                {
                    if (target == UserData.bathGameUsers[i].pick)
                        targetIndex = i;
                }
                UserData.bathAttackList.Add(attackerIndex, new Attack(attackerIndex, targetIndex));
            }
            else
            {
                for (int i = 0; i < UserData.bathGameUsers.Count; i++)
                {
                    if (attacker == UserData.bathGameUsers[i].pick)
                        attackerIndex = i;
                }
                targetIndex = UserData.bathAttackList[attackerIndex].target;
                UserData.bathAttackList.Remove(attackerIndex);
            }
        }
        if (UserData.gameCanvas != null)
        {
            if (!UserData.dead)
            {
                if (target == -1)
                    UserData.gameCanvas.GetComponent<Game>().RemoveAttack(attackerIndex, targetIndex);
                else
                    UserData.gameCanvas.GetComponent<Game>().AddAttack(attackerIndex, targetIndex);
            }
            else
            {
                if (target == -1)
                    UserData.gameCanvas.GetComponent<Game>().RemoveAttackDead(stage, attackerIndex, targetIndex);
                else
                    UserData.gameCanvas.GetComponent<Game>().AddAttackDead(stage, attackerIndex, targetIndex);
            }

        }
            
    }    

    void GetRoleHistory(JObject msg)
    {
        RoleHistory rh = new RoleHistory();

        rh.type = (int)msg["type"];
        rh.no = (int)msg["no"];
        rh.win = (int)msg["win"];
        rh.lose = (int)msg["lose"];
        rh.survival = (int)msg["survival"];
        rh.death = (int)msg["death"];

        UserData.roleHistory.Add(rh);
    }

    void GetShop(JObject msg)
    {
        ShopItem si = new ShopItem();

        si.type = (int)msg["type"];
        si.no = (int)msg["no"];
        si.price_type = (int)msg["price_type"];
        si.price = (int)msg["price"];

        UserData.shopItems.Add(si);
    }

    void GetStorage(JObject msg)
    {
        StorageItem st = new StorageItem();

        st.index = (int)msg["index"];
        st.type = (int)msg["type"];
        st.no = (int)msg["no"];
        st.amount = (int)msg["amount"];

        StorageItem param = UserData.storage.Find(p => p.type == st.type && p.no == st.no);
        if (param != null)
        {
            param.amount = st.amount;
        }
        else
        {
            UserData.storage.Add(st);
        }
    }
    void GetMail(JObject msg)
    {
        Mail m = new Mail();

        m.index = (int)msg["index"];
        m.type = (int)msg["type"];
        m.from = (int)msg["from"];
        m.content = (string)msg["content"];
        m.read = (int)msg["read"];

        if (m.read == 0)
            UserData.nonReadMail++;

        UserData.mails.Add(m);
        UserData.dialogCanvas.transform.GetChild(0).GetChild(11).GetComponent<MailDialog>().AddMail(m.index, m.type, m.from, m.content, m.read);
    }
    void GetRanking(JObject msg)
    {
        int index, type, level, win, lose, survival, death, character;
        string nick;

        index = (int)msg["index"];
        type = (int)msg["type"];
        nick = (string)msg["nick"];
        level = (int)msg["level"];
        win = (int)msg["win"];
        lose = (int)msg["lose"];
        survival = (int)msg["survival"];
        death = (int)msg["death"];
        character = (int)msg["character"];

        UserData.dialogCanvas.transform.GetChild(0).GetChild(13).GetComponent<RankingDialog>().AddRanking(type, index, level, nick, win, lose, survival, death, character);
    }
    void GetFriend(JObject msg)
    {

    }
    void GetFriendRequest(JObject msg)
    {

    }
    void ShutdownDialog(string text)
    {
        UserData.disconnected = true;
        UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
        UserData.dialogCanvas.transform.GetChild(0).transform.GetChild(1).gameObject.SetActive(true);
        Text errorText = UserData.dialogCanvas.transform.GetChild(0).GetChild(1).GetChild(0).GetComponent<Text>();
        errorText.text = text;
    }

    void ConfirmDialog(string text)
    {
        UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(true);
        UserData.dialogCanvas.transform.GetChild(0).transform.GetChild(2).gameObject.SetActive(true);
        Text alertText = UserData.dialogCanvas.transform.GetChild(0).GetChild(2).GetChild(0).GetComponent<Text>();
        alertText.text = text;
    }

    void ChatWrite(string nick, string text)
    {
        if (nick.Equals(UserData.nick))
        {
            GameObject tempChat = Instantiate(mychatbox, UserData.chatContent.transform);

            Text chatMessage = tempChat.transform.GetChild(1).transform.GetChild(0).GetComponent<Text>();

            tempChat.transform.GetChild(0).GetComponent<Text>().text = nick;
            chatMessage.text = text;

            tempChat.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UserData.chatContent.transform.parent.GetComponent<RectTransform>().rect.width - 20);
            /*
            if (UserData.chatContent.GetComponent<RectTransform>().position.y < UserData.chatContent.GetComponent<RectTransform>().rect.yMin)
            {
                Vector3 contentPosition = UserData.chatContent.GetComponent<RectTransform>().position;
                float newPositionY = UserData.chatContent.GetComponent<RectTransform>().rect.yMin;
                Vector3 newPosition = new Vector3(contentPosition.x, newPositionY, contentPosition.z);
                UserData.chatContent.GetComponent<RectTransform>().position = newPosition;
            }
            */
        }
        else
        {
            GameObject tempChat = Instantiate(chatbox, UserData.chatContent.transform);

            Text chatMessage = tempChat.transform.GetChild(1).transform.GetChild(0).GetComponent<Text>();

            tempChat.transform.GetChild(0).GetComponent<Text>().text = nick;
            chatMessage.text = text;

            tempChat.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UserData.chatContent.transform.parent.GetComponent<RectTransform>().rect.width - 20);
            /*
            if (UserData.chatContent.GetComponent<RectTransform>().position.y < UserData.chatContent.GetComponent<RectTransform>().rect.yMin)
            {
                Vector3 contentPosition = UserData.chatContent.GetComponent<RectTransform>().position;
                float newPositionY = UserData.chatContent.GetComponent<RectTransform>().rect.yMin;
                Vector3 newPosition = new Vector3(contentPosition.x, newPositionY, contentPosition.z);
                UserData.chatContent.GetComponent<RectTransform>().position = newPosition;
            }
            */
        }

    }
    void InfoWrite(string text, float r, float g, float b)
    {
        GameObject tempText;
        if (UserData.chatContent == null)
            return;

        if (SceneManager.GetActiveScene().name.Equals("RoomScene"))
            tempText = Instantiate(infotext, UserData.chatContent.transform);
        else
            tempText = Instantiate(gamechat, UserData.chatContent.transform);

        Text infoMessage = tempText.GetComponent<Text>();
            
        infoMessage.text = text;
        infoMessage.color = new Color(r, g, b, 1f);
        infoMessage.alignment = TextAnchor.MiddleCenter;
        tempText.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UserData.chatContent.transform.parent.GetComponent<RectTransform>().rect.width);
    }
    void ChatWrite(string text,float r,float g,float b)
    {
        GameObject tempchat = Instantiate(gamechat, UserData.chatContent.transform);

        Text temptext = tempchat.GetComponent<Text>();

        temptext.text = text;
        temptext.alignment = TextAnchor.UpperLeft;
        temptext.color = new Color(r, g, b, 1f);
        tempchat.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UserData.chatContent.transform.parent.GetComponent<RectTransform>().rect.width);
    }
    void BedChatWrite(string text, TextAnchor ta, float r, float g, float b)
    {
        GameObject tempchat = Instantiate(gamechat, UserData.bedchatContent.transform);

        Text temptext = tempchat.GetComponent<Text>();

        temptext.alignment = ta;
        temptext.text = text;
        temptext.color = new Color(r, g, b, 1f);
        tempchat.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UserData.chatContent.transform.parent.GetComponent<RectTransform>().rect.width);
    }
    void StudyChatWrite(string text, TextAnchor ta, float r, float g, float b)
    {
        GameObject tempchat = Instantiate(gamechat, UserData.studychatContent.transform);

        Text temptext = tempchat.GetComponent<Text>();

        temptext.alignment = ta;
        temptext.text = text;
        temptext.color = new Color(r, g, b, 1f);
        tempchat.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UserData.chatContent.transform.parent.GetComponent<RectTransform>().rect.width);
    }
    void BathChatWrite(string text, TextAnchor ta, float r, float g, float b)
    {
        GameObject tempchat = Instantiate(gamechat, UserData.bathchatContent.transform);

        Text temptext = tempchat.GetComponent<Text>();

        temptext.alignment = ta;
        temptext.text = text;
        temptext.color = new Color(r, g, b, 1f);
        tempchat.transform.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UserData.chatContent.transform.parent.GetComponent<RectTransform>().rect.width);
    }
}
