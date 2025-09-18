using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectorNlv : MonoBehaviour
{
    public GameObject nivelButtonPrefab;
    public Transform buttonConteiner;
    public int AllLevels = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateLevelButtons();
    }

    // Update is called once per frame
    void GenerateLevelButtons()
    {
        for (int i = 1; i <= AllLevels; i++)
        {
            GameObject buttonObj = Instantiate(nivelButtonPrefab, buttonConteiner); //Crea nuevo objeto 
            buttonObj.GetComponentInChildren<TextMeshProUGUI>().text = "Nivel " + i; // accede a su hijo

            int levelIndex = i;
            buttonObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                SceneManager.LoadScene("Nivel_" + levelIndex);
            });
        }
    }
}
