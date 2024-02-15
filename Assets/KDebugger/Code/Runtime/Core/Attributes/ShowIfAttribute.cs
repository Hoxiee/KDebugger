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
        
        public ShowIfAttribute(ActionOnConditionFail action, string condition)
        {
            Action  = action;
            Operator = ConditionOperator.And;
            Conditions = new string[] {condition};
        }
    }
    
    public enum ConditionOperator
    {
        // A field is visible/enabled only if all conditions are true.
        And,
        // A field is visible/enabled if at least ONE condition is true.
        Or,
    }

    public enum ActionOnConditionFail
    {
        // If condition(s) are false, don't draw the field at all.
        DontDraw,
        // If condition(s) are false, just set the field as disabled.
        JustDisable,
    }
}