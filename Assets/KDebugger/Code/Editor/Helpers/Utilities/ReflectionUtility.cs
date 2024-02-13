using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEditor;

namespace KDebugger.Editor.Helpers.Utilities
{
    public static class ReflectionUtility
    {
        public const BindingFlags BINDING_FLAGS = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
        

        public static FieldInfo FindField(string fieldName, SerializedProperty property)
        {
            var fieldInfo = FindField(fieldName, property.serializedObject.targetObject);

            if (fieldInfo != null) return fieldInfo;
            
            var serializedObjectType = GetSerializedObjectFieldType(property, out _);

            if (serializedObjectType != null) fieldInfo = serializedObjectType.GetField(fieldName, BINDING_FLAGS);

            return fieldInfo;
        }

        public static FieldInfo FindField(string fieldName, object targetObject)
        {
            return FindMember(fieldName, targetObject.GetType(), BINDING_FLAGS, MemberTypes.Field) as FieldInfo;
        }

        public static PropertyInfo FindProperty(string propertyName, SerializedProperty property)
        {
            var propertyInfo = FindProperty(propertyName, property.serializedObject.targetObject);

            if (propertyInfo == null)
            {
                var serializedObjectType = GetSerializedObjectFieldType(property, out _);

                if (serializedObjectType != null) propertyInfo = serializedObjectType.GetProperty(propertyName, BINDING_FLAGS);
            }

            return propertyInfo;
        }

        public static PropertyInfo FindProperty(string propertyName, object targetObject)
        {
            return FindMember(propertyName, targetObject.GetType(), BINDING_FLAGS, MemberTypes.Property) as PropertyInfo;
        }

        public static MethodInfo FindFunction(string functionName, SerializedProperty property)
        {
            var methodInfo = FindFunction(functionName, property.serializedObject.targetObject);

            if (methodInfo != null) return methodInfo;
            
            var serializedObjectType = GetSerializedObjectFieldType(property, out _);

            try
            {
                methodInfo = serializedObjectType.GetMethod(functionName, BINDING_FLAGS);
            }
            catch (AmbiguousMatchException)
            {
                var functions = serializedObjectType.GetMethods();

                foreach (var function in functions)
                {
                    if (function.Name == functionName)
                    {
                        methodInfo = function;
                    }
                }
            }

            return methodInfo;
        }

        public static MethodInfo FindFunction(string functionName, object targetObject)
        {
            try
            {
                return FindMember(functionName, targetObject.GetType(), BINDING_FLAGS, MemberTypes.Method) as MethodInfo;
            }
            catch (AmbiguousMatchException)
            {
                var functions = targetObject.GetType().GetMethods();

                foreach (var function in functions)
                {
                    if (function.Name == functionName)
                    {
                        return function;
                    }
                }

                return null;
            }
        }

        public static MemberInfo FindMember(string memberName, Type targetType, BindingFlags bindingFlags, MemberTypes memberType)
        {
            switch (memberType)
            {
                case MemberTypes.Field:

                    FieldInfo fieldInfo = null;

                    while (targetType != null && !TryGetField(memberName, targetType, bindingFlags, out fieldInfo))
                    {
                        targetType = targetType.BaseType;
                    }

                    return fieldInfo;

                case MemberTypes.Property:

                    PropertyInfo propertyInfo = null;

                    while (targetType != null && !TryGetProperty(memberName, targetType, bindingFlags, out propertyInfo))
                    {
                        targetType = targetType.BaseType;
                    }

                    return propertyInfo;

                case MemberTypes.Method:

                    MethodInfo methodInfo = null;

                    while (targetType != null && !TryGetMethod(memberName, targetType, bindingFlags, out methodInfo))
                    {
                        targetType = targetType.BaseType;
                    }

                    return methodInfo;
            }

            return null;
        }
        
        public static bool TryGetField(string name, Type type, BindingFlags bindingFlags, out FieldInfo fieldInfo)
        {
            fieldInfo = type.GetField(name, bindingFlags);

            return fieldInfo != null;
        }

        public static bool TryGetProperty(string name, Type type, BindingFlags bindingFlags, out PropertyInfo propertyInfo)
        {
            propertyInfo = type.GetProperty(name, bindingFlags);

            return propertyInfo != null;
        }

        public static bool TryGetMethod(string name, Type type, BindingFlags bindingFlags, out MethodInfo methodInfo)
        {
            methodInfo = type.GetMethod(name, bindingFlags);

            return methodInfo != null;
        }

        public static bool IsPropertyCollection(SerializedProperty property)
        {
            var arrayField = FindField(property.propertyPath.Split(".")[0], property);
            var memberInfoType = GetMemberInfoType(arrayField);

            return memberInfoType.IsArray || memberInfoType.GetInterfaces().Contains(typeof(IList));
        }

        public static MemberInfo GetValidMemberInfo(string memberName, SerializedProperty serializedProperty)
        {
            MemberInfo memberInfo = FindField(memberName, serializedProperty);

            memberInfo ??= FindProperty(memberName, serializedProperty);
            memberInfo ??= FindFunction(memberName, serializedProperty);

            return memberInfo;
        }

        public static MemberInfo GetValidMemberInfo(string memberName, object targetObject)
        {
            MemberInfo memberInfo = FindField(memberName, targetObject);

            memberInfo ??= FindProperty(memberName, targetObject);
            memberInfo ??= FindFunction(memberName, targetObject);

            return memberInfo;
        }

        public static Type GetSerializedObjectFieldType(SerializedProperty property, out object serializedObject)
        {
            var targetObject = property.serializedObject.targetObject;
            var pathComponents = property.propertyPath.Split('.');
            var targetObjectType = targetObject.GetType();

            var serializedObjectField = FindMember(pathComponents[0], targetObjectType, BINDING_FLAGS, MemberTypes.Field) as FieldInfo;

            serializedObject = serializedObjectField?.GetValue(targetObject);

            return serializedObject?.GetType();
        }

        public static Type GetMemberInfoType(MemberInfo memberInfo)
        {
            if (memberInfo is FieldInfo fieldInfo)
            {
                return fieldInfo.FieldType;
            }

            if (memberInfo is PropertyInfo propertyInfo)
            {
                return propertyInfo.PropertyType;
            }
            if (memberInfo is MethodInfo methodInfo)
            {
                return methodInfo.ReturnType;
            }

            return null;
        }

        public static object GetMemberInfoValue(MemberInfo memberInfo, SerializedProperty property)
        {
            var targetObject = property.serializedObject.targetObject;

            try
            {
                if (memberInfo is FieldInfo fieldInfo)
                {
                    return fieldInfo.GetValue(targetObject);
                }

                if (memberInfo is PropertyInfo propertyInfo)
                {
                    return propertyInfo.GetValue(targetObject);
                }
                if (memberInfo is MethodInfo methodInfo)
                {
                    return methodInfo.Invoke(targetObject, null);
                }
            }
            catch (ArgumentException)
            {
                GetSerializedObjectFieldType(property, out var serializedObjectTarget);

                if (memberInfo is FieldInfo fieldInfo)
                {
                    return fieldInfo.GetValue(serializedObjectTarget);
                }

                if (memberInfo is PropertyInfo propertyInfo)
                {
                    return propertyInfo.GetValue(serializedObjectTarget);
                }

                if (memberInfo is MethodInfo methodInfo)
                {
                    return methodInfo.Invoke(serializedObjectTarget, null);
                }
            }

            return null;
        }

        public static object GetMemberInfoValue(MemberInfo memberInfo, object targetObject)
        {
            if (memberInfo is FieldInfo fieldInfo)
            {
                return fieldInfo.GetValue(targetObject);
            }

            if (memberInfo is PropertyInfo propertyInfo)
            {
                return propertyInfo.GetValue(targetObject);
            }
            if (memberInfo is MethodInfo methodInfo)
            {
                return methodInfo.Invoke(targetObject, null);
            }

            return null;
        }
    }
}