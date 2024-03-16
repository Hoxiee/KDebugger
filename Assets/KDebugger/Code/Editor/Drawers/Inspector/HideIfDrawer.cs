using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using KDebugger.Core;
using KDebugger.Editor.Helpers.Extensions;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace KDebugger.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(HideIfAttribute), true)]
    internal sealed class HideIfAttributeDrawer : PropertyDrawer
    {
        private static MethodInfo GetMethod(object target, string methodName)
        {
            return GetAllMethods(target, m => m.Name.Equals(methodName, StringComparison.InvariantCulture))
                .FirstOrDefault();
        }

        private static FieldInfo GetField(object target, string fieldName)
        {
            return GetAllFields(target, f => f.Name.Equals(fieldName, StringComparison.InvariantCulture))
                .FirstOrDefault();
        }

        private static IEnumerable<FieldInfo> GetAllFields(object target, Func<FieldInfo, bool> predicate)
        {
            var types = new List<Type>()
            {
                target.GetType()
            };

            while (types.Last().BaseType != null)
            {
                types.Add(types.Last().BaseType);
            }

            for (var i = types.Count - 1; i >= 0; i--)
            {
                var fieldInfos = types[i]
                    .GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public | 
                               BindingFlags.DeclaredOnly)
                    .Where(predicate);

                foreach (var fieldInfo in fieldInfos)
                {
                    yield return fieldInfo;
                }
            }
        }

        private static IEnumerable<MethodInfo> GetAllMethods(object target, Func<MethodInfo, bool> predicate)
        {
            var methodInfos = target.GetType()
                .GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
                .Where(predicate);

            return methodInfos;
        }

        private bool MeetsConditions(SerializedProperty property)
        {
            var attr = (HideIfAttribute)attribute;
            var target = property.serializedObject.targetObject;
            var conditionValues = new List<bool>();

            foreach (var condition in attr.Conditions)
            {
                var conditionField = GetField(target, condition);

                if (conditionField != null && conditionField.FieldType == typeof(bool))
                {
                    conditionValues.Add((bool)conditionField.GetValue(target));
                }

                var conditionMethod = GetMethod(target, condition);

                if (conditionMethod != null && conditionMethod.ReturnType == typeof(bool) && conditionMethod.GetParameters().Length == 0)
                {
                    conditionValues.Add((bool)conditionMethod.Invoke(target, null));
                }
            }

            if (conditionValues.Count > 0)
            {
                var met = attr.Operator == ConditionOperator.And 
                    ? conditionValues.Aggregate(true, (current, value) => current && value) 
                    : conditionValues.Aggregate(false, (current, value) => current || value);

                return met;
            }

            Debug.LogError("Invalid boolean condition fields or methods used!");
            
            return true;
        }
        
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var attr = (HideIfAttribute)attribute;

            var field = new VisualElement() { name = property.name };
            var conditions = new VisualElement() { name = "conditions" };
            var propField = new PropertyField(property) { name = "field" };
            
            conditions.SetDisplay(false);
            
            foreach (var condition in attr.Conditions)
            {
                var elem = new Toggle() { name = condition };

                var lastDot = property.propertyPath.LastIndexOf('.');
                
                var propPath = lastDot <= 0 
                    ? condition 
                    : property.propertyPath.Substring(0, lastDot) + '.' + condition;
                
                var prop = property.serializedObject.FindProperty(propPath);
                
                if (prop == null) continue;
                
                elem.BindProperty(prop);

                // elem.RegisterValueChangedCallback(evt =>
                // {
                //     var meetsCondition = evt.newValue;
                //     
                //     propField.SetDisplay(!(!meetsCondition && attr.Action == ActionOnConditionFail.DontDraw));
                //     propField.SetEnabled(meetsCondition);
                // });
                
                Update(prop);
                
                elem.schedule.Execute(() => Update(prop)).Every(100);
                
                conditions.Add(elem);
            }
            
            field.Add(conditions);
            field.Add(propField);
            
            return field;

            void Update(SerializedProperty prop)
            {
                var meetsCondition = !MeetsConditions(prop);
                    
                propField.SetDisplay(!(!meetsCondition && attr.Action == ActionOnConditionFail.DontDraw));
                propField.SetEnabled(meetsCondition);
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var attr = (HideIfAttribute)attribute;
            var meetsCondition = !MeetsConditions(property);
            
            if (!meetsCondition && attr.Action == ActionOnConditionFail.DontDraw) return 0;
            
            return base.GetPropertyHeight(property, label);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var attr = (HideIfAttribute)attribute;
            var meetsCondition = !MeetsConditions(property);
            
            if (meetsCondition)
            {
                EditorGUI.PropertyField(position, property, label, true);
                
                return;
            }
            
            switch (attr.Action)
            {
                case ActionOnConditionFail.DontDraw:
                    return;
                case ActionOnConditionFail.JustDisable:
                    EditorGUI.BeginDisabledGroup(true);
                    EditorGUI.PropertyField(position, property, label, true);
                    EditorGUI.EndDisabledGroup();
                    break;
            }
        }
    }
}