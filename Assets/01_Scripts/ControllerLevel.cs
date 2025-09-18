using UnityEngine;
using UnityEngine.UI;
public class ControllerLevel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int MaxPoints = 3;
    public int points = 0;
    public Text countPoints;
    public GameObject pointsLevelportal;
    void Start()
    {
        UpdateUI();
        pointsLevelportal.SetActive(false);
    }

    // Update is called once per frame
    public void addPoint()
    {
        points++;
        UpdateUI();
        if (points <= MaxPoints)
        {
            pointsLevelportal.SetActive(true);
        }
    }

    void UpdateUI()
    {
        countPoints.text = "Puntos: " + points + "/" + MaxPoints ;
    }
}
