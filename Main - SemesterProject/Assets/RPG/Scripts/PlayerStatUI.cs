using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatUI : MonoBehaviour
{
    [Header("HP Slider")]
    public Slider HPSlider;
    public TextMeshProUGUI HPText;
    [Header("SP Slider")]
    public Slider SPSlider;
    public TextMeshProUGUI SPText;

    [Header("Player")]
    public GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        // Update the HP and SP bars to be accurate to the player's current stats.
        HPSlider.maxValue = player.GetComponent<Entity>().data.MaxHP;
        HPSlider.minValue = 0;
        HPSlider.value = player.GetComponent<Entity>().data.HP;

        SPSlider.maxValue = player.GetComponent<Entity>().data.MaxSP;
        SPSlider.minValue = 0;
        SPSlider.value = player.GetComponent<Entity>().data.SP;

        // Update the HP and SP text as well
        HPText.text = player.GetComponent<Entity>().data.HP + "/" + player.GetComponent<Entity>().data.MaxHP;
        SPText.text = player.GetComponent<Entity>().data.SP + "/" + player.GetComponent<Entity>().data.MaxSP;
    }
}
