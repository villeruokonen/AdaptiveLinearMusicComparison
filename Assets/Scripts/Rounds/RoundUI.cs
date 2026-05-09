using TMPro;
using UnityEngine;

public class RoundUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _roundNumberText;

    public void SetRoundNumber(int number)
    {
        _roundNumberText.text = number.ToString();
    }
}
