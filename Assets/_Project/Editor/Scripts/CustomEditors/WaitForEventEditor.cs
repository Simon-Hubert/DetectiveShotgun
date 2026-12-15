#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace DShotgun.Editor
{
    [CustomEditor(typeof(WaitForEvent))]
    public class WaitForEventEditor : UnityEditor.Editor
    {
        private SerializedProperty _targetScriptProp;
        private SerializedProperty _eventNameProp;

        private void OnEnable()
        {
            _targetScriptProp = serializedObject.FindProperty("_targetSource");
            _eventNameProp = serializedObject.FindProperty("_eventName");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(_targetScriptProp, new GUIContent("Target Script")); //drag and dop

            MonoBehaviour[] validScripts = FindScriptsWithPublicEvents();
            string[] scriptLabels = validScripts
                .Select(s => $"{s.gameObject.name} ({s.GetType().Name})")
                .Prepend("Sélectionner dans la scène")
                .ToArray(); //dropdown script de la scene avec un event public

            MonoBehaviour currentTarget = _targetScriptProp.objectReferenceValue as MonoBehaviour;
            int currentScriptIndex = currentTarget != null 
                ? System.Array.IndexOf(validScripts, currentTarget) + 1 
                : 0;

            int newScriptIndex = EditorGUILayout.Popup("Scene Scripts", currentScriptIndex, scriptLabels);
            if (newScriptIndex != currentScriptIndex)
            {
                _targetScriptProp.objectReferenceValue = newScriptIndex > 0 ? validScripts[newScriptIndex - 1] : null;
                _eventNameProp.stringValue = string.Empty;
                currentTarget = _targetScriptProp.objectReferenceValue as MonoBehaviour;
            }
            
            //dropdown des event du script
            if (currentTarget != null)
            {
                string[] eventNames = GetPublicEventNames(currentTarget);

                if (eventNames.Length > 0)
                {
                    int currentEventIndex = System.Array.IndexOf(eventNames, _eventNameProp.stringValue);
                    if (currentEventIndex < 0) currentEventIndex = 0;

                    int newEventIndex = EditorGUILayout.Popup("Target Event", currentEventIndex, eventNames);
                    _eventNameProp.stringValue = eventNames[newEventIndex];
                }
                else
                {
                    EditorGUILayout.HelpBox("Ce script ne contient aucun event public.", MessageType.Warning);
                    _eventNameProp.stringValue = string.Empty;
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        private static MonoBehaviour[] FindScriptsWithPublicEvents()
        {
            MonoBehaviour[] allScripts = Object.FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include, 
                FindObjectsSortMode.None
            );

            List<MonoBehaviour> result = new List<MonoBehaviour>();
            foreach (MonoBehaviour script in allScripts)
            {
                if (script == null) continue;
                if (GetPublicEventNames(script).Length > 0)
                {
                    result.Add(script);
                }
            }

            return result.OrderBy(s => s.gameObject.name).ToArray();
        }

        private static string[] GetPublicEventNames(MonoBehaviour script)
        {
            return script.GetType()
                .GetEvents(BindingFlags.Public | BindingFlags.Instance)
                .Select(e => e.Name)
                .ToArray();
        }
    }
}
#endif