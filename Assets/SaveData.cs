using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameState
{
    public int Level;
    public int marbleMat;
    public int skin;

    public List<int> skins = new List<int> {0, 1, 2, 3, 4, 5};
    public List<int> materials = new List<int> {0, 1, 2, 3, 4, 5};

    public void SaveLevel(int levelNum)
        {
            //Check if level completed is the highest current one
            if (levelNum == getLevel())
            {
                this.Level = levelNum + 1;
            }

            // Convert this GameState instance to a JSON string
            string json = JsonUtility.ToJson(this);

            // Save the converted JSON into the PlayerPrefs
            PlayerPrefs.SetString("GameSave", json);
            PlayerPrefs.Save();
        }

    public void SaveSkin(int marbleMaterial, int marbleSkin)
    {
        this.marbleMat = marbleMaterial;
        this.skin = marbleSkin;

        // Convert this GameState instance to a JSON string
        string json = JsonUtility.ToJson(this);

        // Save the converted JSON into the PlayerPrefs
        PlayerPrefs.SetString("Skins", json);
        PlayerPrefs.Save();
    }

    public static GameState CreateGameState()
        {
            // If the game was never saved before, the key will not exist; in this case return null
            if (!PlayerPrefs.HasKey("GameSave"))
                return null;

            // Retrieve the saved JSON string from the player prefs
            string json = PlayerPrefs.GetString("GameSave");

            // Deserialize the JSON string into a new GameState object and return it
            return JsonUtility.FromJson<GameState>(json);
        }

    public static int getLevel()
        {
            // If the game was never saved before, the key will not exist; in this case return null
            if (!PlayerPrefs.HasKey("GameSave"))
                return 1;

            // Retrieve the saved JSON string from the player prefs
            string json = PlayerPrefs.GetString("GameSave");

            // Deserialize the JSON string into a new GameState object
            GameState GS = JsonUtility.FromJson<GameState>(json);

            if (GS.Level == 0)
            {
                return 1;
            }
            return GS.Level;
        }

    public static Vector2Int getSkins()
    {
        // If the game was never saved before, the key will not exist; in this case return null
        if (!PlayerPrefs.HasKey("Skins"))
            return Vector2Int.zero;

        // Retrieve the saved JSON string from the player prefs
        string json = PlayerPrefs.GetString("Skins");

        // Deserialize the JSON string into a new GameState object
        GameState GS = JsonUtility.FromJson<GameState>(json);

        return new Vector2Int(GS.marbleMat, GS.skin);
    }

    public List<int> getSkinList()
    {
        return skins;
    }

    public List<int> getMatList()
    {
        return materials;
    }
}
