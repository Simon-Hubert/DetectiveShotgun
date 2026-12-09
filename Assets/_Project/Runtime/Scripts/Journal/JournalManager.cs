using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace DShotgun
{
    public class JournalManager : MonoBehaviour
    {
        [Serializable]
        public class JournalEventEntry
        {
            public List<string> RequiredEventIDs;
            public List<JournalEntryData> NewEntries;
            
            [NonSerialized] public bool IsCompleted;
        }

        [SerializeField] private List<JournalEventEntry> _eventEntries = new List<JournalEventEntry>();
        
        private readonly HashSet<string> _receivedEventIDs = new HashSet<string>();

        private void OnEnable()
        {
            LogSink.OnJournalEntryRaised += HandleJournalEntryRaised;
        }

        private void OnDisable()
        {
            LogSink.OnJournalEntryRaised -= HandleJournalEntryRaised;
        }
        
        private void HandleJournalEntryRaised(JournalEntryData entryData)
        {
            if (string.IsNullOrEmpty(entryData.ID)) return;

            _receivedEventIDs.Add(entryData.ID);

            foreach (var rule in _eventEntries)
            {
                if (rule.IsCompleted || !rule.RequiredEventIDs.Contains(entryData.ID))
                    continue;

                if (AreAllRequirementsMet(rule.RequiredEventIDs))
                {
                    rule.IsCompleted = true;
                    
                    foreach (var newEntry in rule.NewEntries)
                    {
                        LogSink.LogJournal(newEntry);
                    }
                }
            }           
        }

        private bool AreAllRequirementsMet(List<string> ruleRequiredEventIDs)
        {
            foreach (string eventID in ruleRequiredEventIDs)
            {
                if (!_receivedEventIDs.Contains(eventID))
                    return false;
            }
            return true;
        }
    }
}
