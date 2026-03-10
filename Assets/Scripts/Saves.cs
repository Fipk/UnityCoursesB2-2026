using UnityEngine;
using UnityEngine.SceneManagement;

public class Saves : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            //GameObject.Find("UIManager") // récupère mon GameObject qui s'appelle UIManager
               // .GetComponent<UI_Text>() // recupère le compnent UI_Text
               // .score; // récupère le score de mon script UI_Text
            PlayerPrefs.SetInt("Score", GameObject.Find("UIManager").GetComponent<UI_Text>().score);
            PlayerPrefs.Save();
            
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
                int score = PlayerPrefs.GetInt("Score", 0);
                Debug.Log("Score: " + score);
        }

        if(Input.GetKeyDown(KeyCode.K))
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
