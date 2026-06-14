using UnityEngine;

public class LivesUI : MonoBehaviour
{
    public GameObject Heart1;
    public GameObject Heart2;
    public GameObject Heart3;

    void Update()
    {
        Heart1.SetActive(GameManager.lives >= 1);
        Heart2.SetActive(GameManager.lives >= 2);
        Heart3.SetActive(GameManager.lives >= 3);
    }
}
