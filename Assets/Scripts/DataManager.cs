using UnityEngine;
using System.IO;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;
    public int newScore;
    public int highScore;
    public string playerName;
    public string highScoreName;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }
    [System.Serializable]
    class SaveData
    {
        public int SaveScore;
        public string SaveName;
    }
    public void Save()
    {
        SaveData data = new SaveData();
        data.SaveScore = highScore;
        data.SaveName = highScoreName;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }
    public void Load()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            highScore = data.SaveScore;
            highScoreName = data.SaveName;
        }
    }
}
