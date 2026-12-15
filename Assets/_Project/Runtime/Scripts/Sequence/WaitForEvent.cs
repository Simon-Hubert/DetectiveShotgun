using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using HierarchySequences;
using UnityEngine;

namespace DShotgun
{
    public class WaitForEvent : Sequence
    {
        [SerializeField] private MonoBehaviour _targetSource;
        [SerializeField] private string _eventName;

        private bool _eventTriggered;
        protected override async Awaitable OnPlay()
        {
            if (_targetSource == null || string.IsNullOrEmpty(_eventName))
                return;
            
            EventInfo eventInfo = _targetSource.GetType().GetEvent(
                _eventName, 
                BindingFlags.Public | BindingFlags.Instance
            );

            if (eventInfo == null)
            {
                Debug.LogWarning($"Event '{_eventName}' introuvable sur {_targetSource.name}.", this);
                return;
            }

            _eventTriggered = false;
            Delegate handler = CreateDynamicHandler(eventInfo.EventHandlerType, () => _eventTriggered = true);
            try
            {
                eventInfo.AddEventHandler(_targetSource, handler);

                while (!_eventTriggered)
                {
                    await Awaitable.NextFrameAsync(destroyCancellationToken);
                }
            }
            catch (Exception e)
            {
                //Ignored
            }
            finally
            {
                eventInfo.RemoveEventHandler(_targetSource, handler);
            }
        }
        
        public override bool RequirementsValidated()
        {
            return _targetSource != null && !string.IsNullOrEmpty(_eventName);
        }

        protected override string GetName()
        {
            return RequirementsValidated()
                ? $"Wait for {_targetSource.GetType().Name}.{_eventName}"
                : "Wait for Event (Unassigned)";
        }
        
        private static Delegate CreateDynamicHandler(Type delegateType, Action callback)
        {
            MethodInfo invokeMethod = delegateType.GetMethod("Invoke");
            ParameterExpression[] parameters = invokeMethod.GetParameters()
                .Select(p => Expression.Parameter(p.ParameterType, p.Name))
                .ToArray();
            MethodCallExpression call = Expression.Call(Expression.Constant(callback.Target), callback.Method);
            
            return Expression.Lambda(delegateType, call, parameters).Compile();
        }
    }
}
