using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuTlacitka : MonoBehaviour
{
    public GameObject jmenoHrace;
    public TMP_InputField nameInput;
    public GameObject UkolManager;

    public void JmenoZmacknuto()
    {
        jmenoHrace.SetActive(true);
    }

    public void HratZmacknuto(){
        Debug.Log("zmacknuto");

        string jmeno = nameInput.text;

        Debug.Log("Jméno hráče: " + jmeno);

        if (string.IsNullOrWhiteSpace(jmeno))
        {
            Debug.LogWarning("Zadej platné jméno.");
            return;
        }

        Debug.Log("Jméno hráče: " + jmeno);

        //Uložení jména hráče do PlayerPrefs
        PlayerPrefs.SetString("jmenoHrace", jmeno);
        PlayerPrefs.Save();

        Debug.Log("Jméno hráče uloženo: " + PlayerPrefs.GetString("jmenoHrace"));

        SceneManager.LoadScene(1);

        Debug.Log("Načtení scény: " + SceneManager.GetActiveScene().name);
    }

    public void DomuZmacknuto()
    {
        //Inicializace dat hráče
        HracData hracData = new HracData
        {
            jmeno = PlayerPrefs.GetString("jmenoHrace", "Neznámý hráč"),
            splnenoUkolu = UkolManager.GetComponent<UkolManager>().ukolIndex,
            cas = Time.timeSinceLevelLoad,
            datum = DateTime.Now.ToString("dd. MM. yyyy")
        };

        //Uložení dat do JSON souboru
        string path = Path.Combine(Application.streamingAssetsPath, "leaderboard.json");
        List<HracData> data = new List<HracData>();

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            HracDataList existingData = JsonUtility.FromJson<HracDataList>(json);
            if (existingData != null && existingData.hraci != null)
            {
                data.AddRange(existingData.hraci);
            }
        }

        data.Add(hracData);

        HracDataList updatedData = new HracDataList { hraci = data.ToArray() };
        string updatedJson = JsonUtility.ToJson(updatedData, true);
        File.WriteAllText(path, updatedJson);

        SceneManager.LoadScene(0);
    }

    public void KonecZmacknuto(){
        Application.Quit();
    }

    public void ScoreZmacknuto(){
        SceneManager.LoadScene(2);
    }

    public void DomuZeSkoreZmacknuto(){
        SceneManager.LoadScene(0);
    }
}
