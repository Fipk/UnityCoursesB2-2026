using UnityEngine;
using TMPro;

public class UI_Text : MonoBehaviour
{
    public TMP_Text myVariableText;
    public int score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myVariableText.text = "Hello";
    }

    void Update()
    {
       if (Input.GetKeyDown(KeyCode.I))
       {
            score++;
       }
       myVariableText.text = "Score: " + score;
       
    }

    public void ButtonAddScore()
    {
        score++;
    }
}
