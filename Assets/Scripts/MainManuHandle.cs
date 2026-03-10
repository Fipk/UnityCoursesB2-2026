using UnityEngine;
using UnityEngine.SceneManagement;

public class MainManuHandle : MonoBehaviour
{
    

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}
