using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace DShotgun
{
    public class QuestUI : MonoBehaviour
    {
        [SerializeField] private Transform _entryParent;
        [SerializeField] private QuestEntry _entryPrefab;

        private readonly Dictionary<string, QuestEntry> _entries = new Dictionary<string, QuestEntry>();

        private bool _visible;
        public UnityEvent OnShow;
        public UnityEvent OnHide;

        private void Awake()
        {
            Hide();
            // Quêtes loguées avant que QUEST existe
            foreach (JournalEntryData data in LogSink.JournalEntries)
            {
                AddEntry(data);
                if (data.Flag) CompleteEntry(data);
            }
            LogSink.OnNewJournalEntry += AddEntry;
            LogSink.OnJournalEntryRaised += CompleteEntry;
            LogSink.OnJournalCleared += ClearEntries;
        }

        private void OnDestroy()
        {
            LogSink.OnNewJournalEntry -= AddEntry;
            LogSink.OnJournalEntryRaised -= CompleteEntry;
            LogSink.OnJournalCleared -= ClearEntries;
        }

        private void ClearEntries()
        {
            foreach (Transform child in _entryParent) Destroy(child.gameObject);
            _entries.Clear();
        }

        private void AddEntry(JournalEntryData data)
        {
            QuestEntry entry = Instantiate(_entryPrefab, _entryParent);
            entry.Init(data);
            if (!string.IsNullOrEmpty(data.ID)) _entries[data.ID] = entry;
        }

        private void CompleteEntry(JournalEntryData data)
        {
            if (string.IsNullOrEmpty(data.ID)) return;
            if (!_entries.TryGetValue(data.ID, out QuestEntry entry)) return;
            entry.Complete();
            if (_visible) entry.PlayPendingStrike();
        }

        public void ToggleVisible()
        {
            if (_visible) Hide();
            else Show();
        }

        public void Show()
        {
            _visible = true;
            gameObject.SetActive(true);
            foreach (QuestEntry entry in _entries.Values) entry.PlayPendingStrike();
            OnShow?.Invoke();
        }

        public void Hide()
        {
            _visible = false;
            gameObject.SetActive(false);
            OnHide?.Invoke();
        }
    }
}
