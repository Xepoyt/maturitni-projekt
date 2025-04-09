using System.IO;
using TMPro;
using UnityEngine;

public class Skore : MonoBehaviour
{
    public GameObject scorePolozka;
    public GameObject scrollContent;

    void Start()
    {
        //Načtení dat z JSON souboru
        string path = Path.Combine(Application.streamingAssetsPath, "leaderboard.json");
        string json = File.ReadAllText(path);
        HracDataList data = JsonUtility.FromJson<HracDataList>(json);

        int size = 0;

        //Projíždí jednotlivě data a vytváří nové položky v leaderboardu
        foreach (HracData hrac in data.hraci)
        {
            GameObject novaPolozka = Instantiate(scorePolozka, scrollContent.transform);

            novaPolozka.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = hrac.jmeno;
            novaPolozka.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = hrac.splnenoUkolu.ToString() + "/12";
            novaPolozka.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = hrac.cas.ToString("F2") + "s";
            novaPolozka.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = hrac.datum.ToString();

            size += 120;
        }

        scrollContent.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(scrollContent.transform.GetComponent<RectTransform>().sizeDelta.x, size);
        scrollContent.transform.GetComponent<RectTransform>().anchoredPosition = new Vector2(scrollContent.transform.GetComponent<RectTransform>().anchoredPosition.x, -size / 2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
