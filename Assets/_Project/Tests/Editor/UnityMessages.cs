using System.Reflection;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // EditMode tests do not run Awake/OnEnable/OnDisable on components added
    // from script (only ExecuteAlways ones), so tests that need a component's
    // lifecycle call the private Unity messages themselves.
    public static class UnityMessages
    {
        public static void Call(Component component, string message)
        {
            MethodInfo method = component.GetType().GetMethod(message,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert_NotNull(method, component.GetType().Name + "." + message);
            method.Invoke(component, null);
        }

        static void Assert_NotNull(object value, string what)
        {
            if (value == null) throw new System.InvalidOperationException("missing Unity message " + what);
        }
    }
}
