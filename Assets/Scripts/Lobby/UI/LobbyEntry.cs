using TMPro;
using UnityEngine;

namespace DOA.Core.Lobby
{
    public class LobbyEntry : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text playerCountText;

        public void SetName(string name)
        {
            nameText.text = name;
        }

        public void SetPlayerCount(int count, int max)
        {
            playerCountText.text = $"{count}/{max}";
        }
    }
}
