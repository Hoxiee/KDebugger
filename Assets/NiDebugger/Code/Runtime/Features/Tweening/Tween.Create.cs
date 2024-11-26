using System;
using System.Runtime.CompilerServices;
using NiDebugger.Tweening.Helpers;
using UnityEngine;

namespace NiDebugger.Tweening
{
    internal static partial class Tween
    {
        [MethodImpl(256)]
        public static TweenBuilder<Single> CreateTween(Single from, Single to, float duration)
        {
            return TweenBuilder<Single>.Create(from, to, duration, LerpFunction.Single);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Single> CreateTweenInf(Single from, Single to)
        {
            return TweenBuilder<Single>.Create(from, to, 0f, LerpFunction.Single);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Single> CreateTween(Single to, float duration)
        {
            return TweenBuilder<Single>.Create(default, to, duration, LerpFunction.Single);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Single> CreateTweenInf(Single to)
        {
            return TweenBuilder<Single>.Create(default, to, 0f, LerpFunction.Single);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Single> CreateTween(this MonoBehaviour owner, Single from, Single to, float duration)
        {
            return TweenBuilder<Single>.Create(owner, from, to, duration, LerpFunction.Single);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Single> CreateTween(this MonoBehaviour owner, Single to, float duration)
        {
            return TweenBuilder<Single>.Create(owner, default, to, duration, LerpFunction.Single);
        }

        [MethodImpl(256)]
        public static TweenBuilder<Int32> CreateTween(Int32 from, Int32 to, float duration)
        {
            return TweenBuilder<Int32>.Create(from, to, duration, LerpFunction.Int32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Int32> CreateTweenInf(Int32 from, Int32 to)
        {
            return TweenBuilder<Int32>.Create(from, to, 0f, LerpFunction.Int32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Int32> CreateTween(Int32 to, float duration)
        {
            return TweenBuilder<Int32>.Create(default, to, duration, LerpFunction.Int32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Int32> CreateTweenInf(Int32 to)
        {
            return TweenBuilder<Int32>.Create(default, to, 0f, LerpFunction.Int32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Int32> CreateTween(this MonoBehaviour owner, Int32 from, Int32 to, float duration)
        {
            return TweenBuilder<Int32>.Create(owner, from, to, duration, LerpFunction.Int32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Int32> CreateTween(this MonoBehaviour owner, Int32 to, float duration)
        {
            return TweenBuilder<Int32>.Create(owner, default, to, duration, LerpFunction.Int32);
        }

        [MethodImpl(256)]
        public static TweenBuilder<Color> CreateTween(Color from, Color to, float duration)
        {
            return TweenBuilder<Color>.Create(from, to, duration, LerpFunction.Color);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color> CreateTweenInf(Color from, Color to)
        {
            return TweenBuilder<Color>.Create(from, to, 0f, LerpFunction.Color);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color> CreateTween(Color to, float duration)
        {
            return TweenBuilder<Color>.Create(default, to, duration, LerpFunction.Color);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color> CreateTweenInf(Color to)
        {
            return TweenBuilder<Color>.Create(default, to, 0f, LerpFunction.Color);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color> CreateTween(this MonoBehaviour owner, Color from, Color to, float duration)
        {
            return TweenBuilder<Color>.Create(owner, from, to, duration, LerpFunction.Color);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color> CreateTween(this MonoBehaviour owner, Color to, float duration)
        {
            return TweenBuilder<Color>.Create(owner, default, to, duration, LerpFunction.Color);
        }

        [MethodImpl(256)]
        public static TweenBuilder<Color32> CreateTween(Color32 from, Color32 to, float duration)
        {
            return TweenBuilder<Color32>.Create(from, to, duration, LerpFunction.Color32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color32> CreateTweenInf(Color32 from, Color32 to)
        {
            return TweenBuilder<Color32>.Create(from, to, 0f, LerpFunction.Color32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color32> CreateTween(Color32 to, float duration)
        {
            return TweenBuilder<Color32>.Create(default, to, duration, LerpFunction.Color32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color32> CreateTweenInf(Color32 to)
        {
            return TweenBuilder<Color32>.Create(default, to, 0f, LerpFunction.Color32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color32> CreateTween(this MonoBehaviour owner, Color32 from, Color32 to, float duration)
        {
            return TweenBuilder<Color32>.Create(owner, from, to, duration, LerpFunction.Color32);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Color32> CreateTween(this MonoBehaviour owner, Color32 to, float duration)
        {
            return TweenBuilder<Color32>.Create(owner, default, to, duration, LerpFunction.Color32);
        }

        [MethodImpl(256)]
        public static TweenBuilder<String> CreateTween(String from, String to, float duration)
        {
            return TweenBuilder<String>.Create(from, to, duration, LerpFunction.String);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<String> CreateTweenInf(String from, String to)
        {
            return TweenBuilder<String>.Create(from, to, 0f, LerpFunction.String);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<String> CreateTween(String to, float duration)
        {
            return TweenBuilder<String>.Create(default, to, duration, LerpFunction.String);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<String> CreateTweenInf(String to)
        {
            return TweenBuilder<String>.Create(default, to, 0f, LerpFunction.String);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<String> CreateTween(this MonoBehaviour owner, String from, String to, float duration)
        {
            return TweenBuilder<String>.Create(owner, from, to, duration, LerpFunction.String);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<String> CreateTween(this MonoBehaviour owner, String to, float duration)
        {
            return TweenBuilder<String>.Create(owner, default, to, duration, LerpFunction.String);
        }

        [MethodImpl(256)]
        public static TweenBuilder<Vector2> CreateTween(Vector2 from, Vector2 to, float duration)
        {
            return TweenBuilder<Vector2>.Create(from, to, duration, LerpFunction.Vector2);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector2> CreateTweenInf(Vector2 from, Vector2 to)
        {
            return TweenBuilder<Vector2>.Create(from, to, 0f, LerpFunction.Vector2);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector2> CreateTween(Vector2 to, float duration)
        {
            return TweenBuilder<Vector2>.Create(default, to, duration, LerpFunction.Vector2);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector2> CreateTweenInf(Vector2 to)
        {
            return TweenBuilder<Vector2>.Create(default, to, 0f, LerpFunction.Vector2);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector2> CreateTween(this MonoBehaviour owner, Vector2 from, Vector2 to, float duration)
        {
            return TweenBuilder<Vector2>.Create(owner, from, to, duration, LerpFunction.Vector2);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector2> CreateTween(this MonoBehaviour owner, Vector2 to, float duration)
        {
            return TweenBuilder<Vector2>.Create(owner, default, to, duration, LerpFunction.Vector2);
        }

        [MethodImpl(256)]
        public static TweenBuilder<Vector3> CreateTween(Vector3 from, Vector3 to, float duration)
        {
            return TweenBuilder<Vector3>.Create(from, to, duration, LerpFunction.Vector3);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector3> CreateTweenInf(Vector3 from, Vector3 to)
        {
            return TweenBuilder<Vector3>.Create(from, to, 0f, LerpFunction.Vector3);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector3> CreateTween(Vector3 to, float duration)
        {
            return TweenBuilder<Vector3>.Create(default, to, duration, LerpFunction.Vector3);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector3> CreateTweenInf(Vector3 to)
        {
            return TweenBuilder<Vector3>.Create(default, to, 0f, LerpFunction.Vector3);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector3> CreateTween(this MonoBehaviour owner, Vector3 from, Vector3 to, float duration)
        {
            return TweenBuilder<Vector3>.Create(owner, from, to, duration, LerpFunction.Vector3);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector3> CreateTween(this MonoBehaviour owner, Vector3 to, float duration)
        {
            return TweenBuilder<Vector3>.Create(owner, default, to, duration, LerpFunction.Vector3);
        }

        [MethodImpl(256)]
        public static TweenBuilder<Vector4> CreateTween(Vector4 from, Vector4 to, float duration)
        {
            return TweenBuilder<Vector4>.Create(from, to, duration, LerpFunction.Vector4);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector4> CreateTweenInf(Vector4 from, Vector4 to)
        {
            return TweenBuilder<Vector4>.Create(from, to, 0f, LerpFunction.Vector4);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector4> CreateTween(Vector4 to, float duration)
        {
            return TweenBuilder<Vector4>.Create(default, to, duration, LerpFunction.Vector4);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector4> CreateTweenInf(Vector4 to)
        {
            return TweenBuilder<Vector4>.Create(default, to, 0f, LerpFunction.Vector4);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector4> CreateTween(this MonoBehaviour owner, Vector4 from, Vector4 to, float duration)
        {
            return TweenBuilder<Vector4>.Create(owner, from, to, duration, LerpFunction.Vector4);
        }
        
        [MethodImpl(256)]
        public static TweenBuilder<Vector4> CreateTween(this MonoBehaviour owner, Vector4 to, float duration)
        {
            return TweenBuilder<Vector4>.Create(owner, default, to, duration, LerpFunction.Vector4);
        }

    }
}