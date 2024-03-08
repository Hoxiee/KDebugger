using System.Diagnostics;
using UnityEngine;

namespace KDebugger.Core
{
    [Conditional("UNITY_EDITOR")]
    internal sealed class HideIfAttribute : PropertyAttribute
    {
        public ActionOnConditionFail Action { get; private set; }
        public ConditionOperator Operator { get; private set; }
        public string[] Conditions { get; private set; }
        
        public HideIfAttribute(ActionOnConditionFail action, ConditionOperator conditionOperator, params string[] conditions)
        {
            Action  = action;
            Operator = conditionOperator;
            Conditions = conditions;
        }
        
        public HideIfAttribute(ConditionOperator conditionOperator, params string[] conditions)
        {
            Action  = ActionOnConditionFail.DontDraw;
            Operator = conditionOperator;
            Conditions = conditions;
        }
        
        public HideIfAttribute(ActionOnConditionFail action, string condition)
        {
            Action  = action;
            Operator = ConditionOperator.And;
            Conditions = new string[] { condition };
        }

        public HideIfAttribute(string condition)
        {
            Action  = ActionOnConditionFail.DontDraw;
            Operator = ConditionOperator.And;
            Conditions = new string[] { condition };
        }
    }
}