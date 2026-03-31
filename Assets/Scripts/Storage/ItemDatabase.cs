using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class ItemList
{
    public static List<Item> Items = new List<Item>();

    public static void LoadItem()
    {
        TextAsset a = Resources.Load<TextAsset>("Database/Item");
        //string Jsonstring = File.ReadAllText(Application.dataPath + "/Resources/Database/Item.json");

        JArray loadItem = new JArray();

        loadItem = JArray.Parse(a.text);

        for (int i = 0; i < loadItem.Count; i++)
        {
            Item item = new Item();
            item.type         = (int)loadItem[i]["type"];
            item.no           = (int)loadItem[i]["no"];
            item.name         = (string)loadItem[i]["name"];
            item.desc         = (string)loadItem[i]["desc"];

            Items.Add(item);
        }
    }
}

public class Item
{
    public int type { get; set; }
    public int no { get; set; }
    public string name { get; set; }
    public string desc { get; set; }
}

public class ShopItem
{
    public int type { get; set; }
    public int no { get; set; }
    public int price_type { get; set; }
    public int price { get; set; }
}

public class StorageItem
{
    public int index { get; set; }
    public int type { get; set; }
    public int no { get; set; }
    public int amount { get; set; }
}