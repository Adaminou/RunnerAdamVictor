using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Dan.Main;

public class LeaderBoardController : MonoBehaviour
{
    public List<TextMeshProUGUI> names;
    public List<TextMeshProUGUI> scores;


    private void Start()
    {
        LoadEntries();
    }


    private void LoadEntries()
    {
        Leaderboards.TheImpossibleRunner.GetEntries(entries =>
        {
            foreach (TextMeshProUGUI name in names)
            {
                name.text = "";

            }

            foreach (var score in scores)
            {
                score.text = "";

            }

            float length = Mathf.Min(names.Count, entries.Length);

            for (int i = 0; i < length; i++)
            {   
                names[i].text = entries[i].Username;
                scores[i].text = entries[i].Score.ToString();

            }


        });

    }

    public void SetEntry(string username, int score)
    {
        Leaderboards.TheImpossibleRunner.UploadNewEntry(username, score, isSuccessful =>
        {
            if (isSuccessful)
            {
                LoadEntries();
            }

        });
    }

}
