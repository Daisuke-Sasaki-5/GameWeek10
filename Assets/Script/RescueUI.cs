using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RescueUI : MonoBehaviour
{
    [SerializeField] private Image[] eyeIcons;
    [SerializeField] private Sprite openEye;
    [SerializeField] private Sprite closedEye;

    public static RescueUI Instance;

    [Header("StartUI")]
    public TextMeshProUGUI startText;

    private void Awake()
    {
        Instance = this;
    }

    // ==== Start UI ====
    public void ShowStartUI(bool show)
    {
        startText?.gameObject.SetActive(show);
    }

    public void UpdateUI(int remain)
    {
        for(int i = 0; i < eyeIcons.Length; i++)
        {
            if (i < remain)
            {
                eyeIcons[i].sprite = openEye;
            }
            else
            {
                eyeIcons[i].sprite = closedEye;
            }
        }
    }
}
