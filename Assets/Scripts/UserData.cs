using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using AdvancedInputFieldPlugin;

public static class UserData
{
    #region 초기화
    public static float keyboardHeight = 0;

    public static int no = 0;
    public static string userId = "";
    public static string nick = "";
    public static int level = 0;
    public static int exp = 0;
    public static int maxExp = 0;
    public static int gold = 0;
    public static int hyb = 0;
    public static int win = 0;
    public static int lose = 0;
    public static int survival = 0;
    public static int death = 0;
    public static int character = 0;
    public static int arrow = 0;
    public static int server = 0;
    public static bool disconnected = false;

    public static ArrayList connections = new ArrayList();
    public static Dictionary<int, RoomUser> roomUsers = new Dictionary<int, RoomUser>();
    public static List<GameUser> bedGameUsers = new List<GameUser>();
    public static List<GameUser> studyGameUsers = new List<GameUser>();
    public static List<GameUser> bathGameUsers = new List<GameUser>();
    public static bool skip = false;
    public static bool dead = false;
    public static bool result = false;
    public static int role = -1;
    public static int pet = 0;
    public static int stage = 0;
    public static int round = 0;
    public static int myPick = 0;
    public static int moveStage = 0; // 이동 예정 맵
    public static List<int> assignedRoles = new List<int>(); // 게임에 배정된 역할 리스트
    public static int episode = 0;
    public static int bedroom_timer = 0;
    public static int study_timer = 0;
    public static int bathroom_timer = 0;
    public static int status = 0;
    public static int attackChance = 0;
    public static int expectUser = -1;
    public static int expectRound = 0;
    public static bool attackable = false;
    public static bool attacked = false;
    public static Dictionary<int, Attack> bedAttackList = new Dictionary<int, Attack>();
    public static Dictionary<int, Attack> studyAttackList = new Dictionary<int, Attack>();
    public static Dictionary<int, Attack> bathAttackList = new Dictionary<int, Attack>();
    public static long delayTime = DateTime.Now.Ticks / 100000;

    public static GameObject gameCanvas;
    public static GameObject dialogCanvas;
    public static GameObject chatContent;
    public static GameObject bedchatContent;
    public static GameObject studychatContent;
    public static GameObject bathchatContent;
    public static AdvancedInputField chatType;

    public static List<Result> resultList = new List<Result>();
    

    public static List<ShopItem> shopItems = new List<ShopItem>();
    public static List<StorageItem> storage = new List<StorageItem>();
    public static List<RoleHistory> roleHistory = new List<RoleHistory>();
    public static List<Mail> mails = new List<Mail>();
    public static List<Friend> friends = new List<Friend>();
    public static List<FriendReq> friendRequests = new List<FriendReq>();
    public static bool isRankingLoaded = false;
    public static int nonReadMail = 0;
    public static float canvasWidth = 1080f;
    public static float canvasHeight = 1920f;
    #endregion

    public static string GetRoleSpriteName(int role)
    {
        switch (role)
        {
            case 0:
                return "emperor";
            case 1:
                return "slave";
            case 2:
                return "loyal";
            case 3:
                return "disloyal";
            case 4:
                return "prisoner";
            case 5:
                return "cleaner";
            case 6:
                return "clown";
            case 7:
                return "trainer";
            default:
                return "unknown";
        }
        
    }
    public static string GetStageSpriteName(int role)
    {
        switch (role)
        {
            case 1:
                return "bedroom";
            case 2:
                return "study";
            case 3:
                return "bathroom";
            default:
                return "";
        }
        
    }
    public static string GetRoleName(int role)
    {
        switch (role)
        {
            case 0:
                return "황제";
            case 1:
                return "노예";
            case 2:
                return "충신";
            case 3:
                return "간신";
            case 4:
                return "탈옥수";
            case 5:
                return "청소부";
            case 6:
                return "광대";
            case 7:
                return "조련사";
            default:
                return "?";
        }
    }

    public static int GetRoleGrade(int role)
    {
        switch (role)
        {
            case 0: return 1;
            case 1: return 4;
            case 2: return 3;
            case 3: return 2;
            case 4: return 2;
            case 5: return 3;
            case 6: return 4;
            case 7: return 3;
            default: return 0;
        }
    }

    public static string GetStageName(int stage)
    {
        switch (stage)
        {
            case 1:
                return "침실";
            case 2:
                return "서재";
            case 3:
                return "욕실";
            default:
                return "?";
        }
    }

    public static string GetEpisodeName(int ep)
    {
        switch (ep)
        {
            case 1:
                return "황궁";
            case 2:
                return "무역시장";
            default:
                return "카오스";
        }
    }
}

public class RoomUser
{
    public string nick { get; set; }
    public int pick { get; set; }
    public int expectedRole { get; set; } // 예상직업
    public int[] stageList { get; set; }
    public int character { get; set; }
    public int arrow { get; set; }
    public bool dead { get; set; }

    public RoomUser(string nick, int pick, int character, int arrow)
    {
        this.nick = nick;
        this.pick = pick;
        stageList = new int[] { 0, 0, 0 };
        this.character = character;
        this.arrow = arrow;
        dead = false;
    }
}

public class GameUser
{
    public string nick { get; set; }
    public int pick { get; set; }
    public int arrow { get; set; }
    public int character { get; set; }
    public GameUser(string nick, int pick, int arrow, int character)
    {
        this.nick = nick;
        this.pick = pick;
        this.arrow = arrow;
        this.character = character;
    }
}
public class Attack
{
    public int attacker { get; set; }
    public int target { get; set; }
    public Attack(int attacker, int target)
    {
        this.attacker = attacker; // 게임유저리스트의 인덱스임 (서버와는 다른값 가짐)
        this.target = target; // 게임유저리스트의 인덱스임 (서버와는 다른값 가짐)
    }
}

public class Result
{
    public int role { get; set; }
    public string nick { get; set; }
    public bool pet { get; set; }
    public bool win { get; set; }
    public bool survival { get; set; }
    public int gold { get; set; }
    public int exp { get; set; }
}

public class RoleHistory
{
    public int type { get; set; } // 0 : 에피소드, 1 : 역할
    public int no { get; set; }
    public int win { get; set; }
    public int lose { get; set; }
    public int survival { get; set; }
    public int death { get; set; }
    public int pet { get; set; }
}

public class Mail
{
    public int index { get; set; }
    public int from { get; set; }
    public int type { get; set; }
    public string content { get; set; }
    public int read { get; set; }
}
public class Friend
{
    public int index { get; set; }
    public int name { get; set; }
    public int status { get; set; }
}
public class FriendReq
{
    public int index { get; set; }
    public int name { get; set; }
    public int from { get; set; }
}
public class Ranking
{
    public int index { get; set; }
    public int type { get; set; }
    public int level { get; set; }
    public string nick { get; set; }
    public int win { get; set; }
    public int lose { get; set; }
    public int survival { get; set; }
    public int death { get; set; }
    public int character { get; set; }
}