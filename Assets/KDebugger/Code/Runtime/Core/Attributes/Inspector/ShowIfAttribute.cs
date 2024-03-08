using System.Diagnostics;
using UnityEngine;

namespace KDebugger.Core
{
    [Conditional("UNITY_EDITOR")]
    internal sealed class ShowIfAttribute : PropertyAttribute
    {
        public ActionOnConditionFail Action { get; private set; }
        public ConditionOperator Operator { get; private set; }
        public string[] Conditions { get; private set; }
        
        public ShowIfAttribute(ActionOnConditionFail action, ConditionOperator conditionOperator, params string[] conditions)
        {
            Action  = action;
            Operator = conditionOperator;
            Conditions = conditions;
        }
        
        public ShowIfAttribute(ConditionOperator conditionOperator, params string[] conditions)
        {
            Action  = ActionOnConditionFail.DontDraw;
            Operator = conditionOperator;
            Conditions = conditions;
        }
        
        public ShowIfAttribute(ActionOnConditionFail action, string condition)
        {
            Action  = action;
            Operator = ConditionOperator.And;
            Conditions = new string[] { condition };
        }

        public ShowIfAttribute(string condition)
        {
            Action  = ActionOnConditionFail.DontDraw;
            Operator = ConditionOperator.And;
            Conditions = new string[] { condition };
        }
    }

    public enum ActionOnConditionFail
    {
        DontDraw,
        JustDisable,
    }

    public enum ConditionOperator
    {
        And,
        Or,
    }
}