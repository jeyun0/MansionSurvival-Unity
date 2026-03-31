using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;

public class Data : MonoBehaviour
{
    JObject jObject = new JObject();

    public void Set(string key, int value)
    {
        jObject.Add(key, value);
    }
    public void Set(string key, string value)
    {
        jObject.Add(key, value);
    }
    public int GetInt(string key)
    {
        return jObject.Value<int>(key);
    }
    public string GetString(string key)
    {
        JToken jToken;
        if (jObject.TryGetValue(key, out jToken))
            return jToken.Value<string>();
        else
            return null;
    }
}
