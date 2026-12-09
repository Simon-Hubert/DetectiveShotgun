using System;
using System.Collections.Generic;
using UnityEngine;

namespace DShotgun
{
    [Serializable]
    public struct DialogEntryData
    {
        public string CharacterName;
        public string Text;

        public DialogEntryData(string name, string text)
        {
            Text = text;
            CharacterName = name;
        }
    }
    
    [Serializable]
    public struct JournalEntryData : IEquatable<JournalEntryData>
    {
        public string Text;
        public string ID => _id;
        public bool Flag => _flag;

        [SerializeField] private string _id;
        private bool _flag;

        public JournalEntryData(string text, string id)
        {
            Text = text;
            _id = id;
            _flag = false;
        }

        public bool Raise()
        {
            if (_flag) return false;
            _flag = true;
            return true;
        }

        public bool Equals(JournalEntryData other)
        {
            return Text == other.Text && _id == other._id && _flag == other._flag;
        }

        public override bool Equals(object obj)
        {
            return obj is JournalEntryData other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Text, _id, _flag);
        }
    }

    public static class LogSink
    {
        private static List<DialogEntryData> _dialogEntries = new List<DialogEntryData>();
        private static List<JournalEntryData> _journalEntries = new List<JournalEntryData>();
        
        public static IReadOnlyList<DialogEntryData> DialogEntries => _dialogEntries;
        public static IReadOnlyList<JournalEntryData> JournalEntries => _journalEntries;

        public static event Action<DialogEntryData> OnNewDialogEntry;
        public static event Action<JournalEntryData> OnNewJournalEntry;

        public static event Action<JournalEntryData> OnJournalEntryRaised;
        public static event Action OnJournalCleared;

        //comme ça tout est clear pour de vrai
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _dialogEntries.Clear();
            _journalEntries.Clear();
            OnNewDialogEntry = null;
            OnNewJournalEntry = null;
            OnJournalEntryRaised = null;
            OnJournalCleared = null;
        }

        public static void LogDialog(DialogEntryData data)
        {
            _dialogEntries.Add(data);
            OnNewDialogEntry?.Invoke(data);
        }

        public static void LogJournal(JournalEntryData data)
        {
            _journalEntries.Add(data);
            OnNewJournalEntry?.Invoke(data);
            Debug.Log($"NewQuest => {data.Text} | ID: {data.ID}");
        }
        
        public static void ClearJournal()
        {
            _journalEntries.Clear();
            OnJournalCleared?.Invoke();
        }

        public static JournalEntryData GetJournalEntryByID(string id)
        {
            return _journalEntries.Find(entry => entry.ID == id);
        }

        public static void RaiseJournalEntryByID(string id)
        {
            int index = _journalEntries.FindIndex(entry => entry.ID == id);
            if (index < 0) return;
            JournalEntryData entry = _journalEntries[index];
            if (entry.Raise())
            {
                //toubotouprop
                _journalEntries[index] = entry;
                OnJournalEntryRaised?.Invoke(entry);
                Debug.Log($"Quest => {entry.Text} Completed");
            }
        }
    }
}
