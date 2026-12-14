using System;
using System.IO;
using UnityEngine;

namespace CoffeeShopSim {
    public static class SaveService {
        static string SavePath => Path.Combine(Application.persistentDataPath,"coffee_shop_save.json");
        public static bool Save(SaveData data) {
            try {
                string json=JsonUtility.ToJson(data,true);
                string temp=SavePath+".tmp";
                File.WriteAllText(temp,json);
                if(File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(temp,SavePath);
                return true;
            } catch(Exception e) { Debug.LogError("Save failed: "+e); return false; }
        }
        public static bool TryLoad(out SaveData data) {
            data=null;
            try {
                if(!File.Exists(SavePath)) return false;
                data=JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
                return data!=null;
            } catch(Exception e) { Debug.LogError("Load failed: "+e); return false; }
        }
        public static string GetSavePath()=>SavePath;
    }
}
