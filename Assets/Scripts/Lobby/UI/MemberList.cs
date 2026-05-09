using System.Collections.Generic;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

namespace DOA.Core.Lobby
{
    /// <summary>
    /// Displays a list of members in the lobby
    /// </summary>
    public class MemberList : MonoBehaviour
    {
        [SerializeField] private GameObject _memberTemplate;
        [SerializeField] private Transform _memberRoot;

        private Dictionary<Friend, MemberEntry> _members = new();

        public void RefreshMembers(Friend[] members)
        {
            var currentMembers = new Dictionary<Friend, MemberEntry>();

            foreach (var member in members)
            {
                if (_members.TryGetValue(member, out var entry))
                {
                    currentMembers.Add(member, entry);
                    entry.SetData(member);
                }
                else
                {
                    var newEntry = Instantiate(_memberTemplate, _memberRoot).GetComponent<MemberEntry>();
                    newEntry.gameObject.SetActive(true);
                    newEntry.SetData(member);
                    currentMembers[member] = newEntry;
                }
            }

            foreach (var existingMember in _members)
            {
                if (!currentMembers.ContainsKey(existingMember.Key))
                {
                    Destroy(existingMember.Value.gameObject);
                }
            }

            _members = currentMembers;
        }
    }
}
