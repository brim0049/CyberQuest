using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PlayerProfile
{
    public Dictionary<string,int> stars = new Dictionary<string,int>();
    public List<string> badges = new List<string>();
    public int level = 1;
}

public static class ProgressionService
{
    static string SavePath { get { return System.IO.Path.Combine(Application.persistentDataPath, "profile.json"); } }
    static PlayerProfile cache;

    public static void SaveStars(string miniGame, int stars)
    {
        var p = Load();
        int prev = p.stars.ContainsKey(miniGame) ? p.stars[miniGame] : 0;
        p.stars[miniGame] = Mathf.Max(prev, stars);
        Save(p);
    }

    public static PlayerProfile Load()
    {
        if (cache != null) return cache;
        if (System.IO.File.Exists(SavePath))
            cache = JsonUtility.FromJson<PlayerProfile>(System.IO.File.ReadAllText(SavePath));
        else cache = new PlayerProfile();
        return cache;
    }

    static void Save(PlayerProfile p){
        var json = JsonUtility.ToJson(p,true);
        System.IO.File.WriteAllText(SavePath, json);
        cache = p;
    }
}
