using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using KDebugger.Plugins.TriInspector;
using KDebugger.Plugins.TriInspector.TypeProcessors;
using KDebugger.Plugins.TriInspector.Utilities;

[assembly: RegisterTriTypeProcessor(typeof(TriRegisterButtonsTypeProcessor), 3)]

namespace KDebugger.Plugins.TriInspector.TypeProcessors
{
    public class TriRegisterButtonsTypeProcessor : TriTypeProcessor
    {
        public override void ProcessType(Type type, List<TriPropertyDefinition> properties)
        {
            const int methodsOffset = 20001;

            properties.AddRange(TriReflectionUtilities
                .GetAllInstanceMethodsInDeclarationOrder(type)
                .Where(IsSerialized)
                .Select((it, ind) => TriPropertyDefinition.CreateForMethodInfo(ind + methodsOffset, it)));
        }

        private static bool IsSerialized(MethodInfo methodInfo)
        {
            return methodInfo.GetCustomAttribute<ButtonAttribute>(false) != null;
        }
    }
}