using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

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

        public static JournalManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single) return;
            Clear();
        }

        public void Clear()
        {
            _receivedEventIDs.Clear();
            foreach (JournalEventEntry rule in _eventEntries) rule.IsCompleted = false;
            LogSink.ClearJournal();
        }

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
