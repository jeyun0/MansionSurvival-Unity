using System.Collections;
using System.Collections.Generic;
using UnityEngine;

class STCHeader {
    
    // Server To Client

    public const int LOGIN = 0;
    public const int REGISTER = 1;
    public const int CHAT = 2;
    public const int USER_DATA = 3;
    public const int CONNECTIONS = 4;
    public const int LIST_RESET = 5;
    public const int LIST_ADD = 6;
    public const int LIST_MODIFY = 7;
    public const int LIST_RELOAD = 8;
    public const int INFO = 9;
    public const int ATTACK = 10;
    public const int GET_ROLE_HISTORY = 11;
    public const int GET_SHOP = 12;
    public const int GET_STORAGE = 13;
    public const int GET_MAIL = 14;
    public const int GET_RANKING = 15;
    public const int GET_FRIEND = 16;
    public const int GET_FRIEND_REQUEST = 17;
}

class CTSHeader
{

    // Client To Server

    public const int LOGIN = 0;
    public const int REGISTER = 1;
    public const int CHAT = 2;
    public const int ROOM_CREATE = 3;
    public const int MATCH_REQUEST = 4;
    public const int ROOM_ENTER = 5;
    public const int ROOM_VALUE_CHANGE = 6;
    public const int OK_ABILITY = 7;
    public const int MOVE_STAGE = 8;
    public const int ATTACK = 9;
    public const int SKIP = 10;
    public const int ROOM_EXIT = 11;
    public const int BUY_ITEM = 12;
    public const int USE_ITEM = 13;
    public const int DELETE_MAIL = 14;
    public const int ACCEPT_FRIEND = 15;
    public const int GET_RANKING = 16;
    public const int READ_MAIL = 17;
}

public static class Role
{
    public const int Emperor = 0;
    public const int Slave = 1;
    public const int Loyal = 2;
    public const int Disloyal = 3;
    public const int Prisoner = 4;
    public const int Cleaner = 5;
    public const int Clown = 6;
    public const int Trainer = 7;
}
public static class RoomStatus
{
    public const int Wait = 0;
    public const int BeforeStart = 1;
    public const int RoleAssign = 2;
    public const int SelectStage = 3;
    public const int BeforeRound = 4;
    public const int OnRound = 5;
    public const int Result = 6;
}