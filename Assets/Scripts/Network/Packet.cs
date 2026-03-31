using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Packet
{
    public static JObject Login(string id)
    {
        JObject send = new JObject
        {
            { "type", CTSHeader.LOGIN },
            { "id", id }
        };

        return send;
    }

    public static JObject Register(string nick)
    {
        JObject send = new JObject
        {
            { "type", CTSHeader.REGISTER },
            { "nick", nick }
        };

        return send;
    }
}
