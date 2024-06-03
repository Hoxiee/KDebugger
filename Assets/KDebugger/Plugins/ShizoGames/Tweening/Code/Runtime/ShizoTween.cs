using System;
using UnityEngine;

namespace ShizoGames.Tweening
{
    public interface ITween
    {
        bool IsRun { get; set; }
        bool IsCompleted { get; set; }
        
        DisablingBehaviourType DisablingBehaviour { get; set; }
        
        void Rewind();
        void Complete();
        void Pause();
        void Continue();
        void Cancel();
        
        bool IsValid();
        void Update();
        
        public enum DisablingBehaviourType
        {
            ContinueAfterDisable,
            CompleteAfterDisable,
        }
    }

    public interface ITweenRunOnRunner<out T> : ITween
    {
        T Stop();
    }

    public interface ITweenRunAsCoroutine<out T> : ITween
    {
        protected internal MonoBehaviour CoroutineRunTarget { get; set; }
        protected internal Coroutine Coroutine { get; set; }
        
        T Stop();
    }
    
    public interface ITweenRunAsCoroutineComponent<out T> : ITween
    {
        protected internal ShizoTweenCoroutineRunner CoroutineRunner { get; set; }
        
        T Stop();
    }
    
    public interface ITweenConfigurator
    {
        Data GetConfigurator();
        void ApplyConfiguratorData(Data data);
        
        [Serializable]
        public abstract class Data
        {
        }
    }
    
#if !SHIZO_TWEEN_DISABLE_EXTENSIONS
    internal static partial class ShizoTweenExtensions
    {
    }
#endif
    
    [Serializable]
    public abstract class ShizoTween<T> : 
        ITweenConfigurator,
        ITweenRunOnRunner<ShizoTween<T>>, 
        ITweenRunAsCoroutine<ShizoTween<T>>, 
        ITweenRunAsCoroutineComponent<ShizoTween<T>>
    {
        public bool IsRun { get; set; }
        public bool IsCompleted { get; set; }
        
        ITween.DisablingBehaviourType ITween.DisablingBehaviour { get; set; }
        
        Coroutine ITweenRunAsCoroutine<ShizoTween<T>>.Coroutine { get; set; }
        MonoBehaviour ITweenRunAsCoroutine<ShizoTween<T>>.CoroutineRunTarget { get; set; }
        ShizoTweenCoroutineRunner ITweenRunAsCoroutineComponent<ShizoTween<T>>.CoroutineRunner { get; set; }
        
        public T Current { get; protected set; }
        
        [SerializeField] protected T From;
        [SerializeField] protected T To;
        
        protected float Duration;
        protected bool UseUnscaledTime;
        protected bool IsPingPong;
        protected bool IsInfinite;
        protected bool IsReverse;
        protected bool CompleteWhenCancel;
        protected int LoopCount;
        protected float Delay;
        protected Func<float, float> EaseFunction;
        protected event Action OnStart;
        protected event Action OnCancel;
        protected event Action OnComplete;
        
        protected bool IsPaused;
        protected float ElapsedTime;
        protected int CompletedLoops;
        
        private T _initialFrom;
        private T _initialTo;
        
        protected ITween Tween => this;
        protected ITweenConfigurator TweenConfigurator => this;
        protected ITweenRunOnRunner<ShizoTween<T>> TweenRunOnRunner => this;
        protected ITweenRunAsCoroutine<ShizoTween<T>> TweenRunAsCoroutine => this;
        protected ITweenRunAsCoroutineComponent<ShizoTween<T>> TweenRunAsCoroutineComponent => this;
        
        protected ShizoTween()
        {
        }
        
        protected ShizoTween(T to, float duration)
        {
            To = _initialTo = to;
            Duration = duration;
        }
        
        protected ShizoTween(T from, T to, float duration) : this(to, duration)
        {
            From = _initialFrom = from;
        }
        
        public ITweenRunOnRunner<ShizoTween<T>> RunOnRunner()
        {
            ShizoTweenRunner.Run(this);
            
            return this;
        }
        
        public ITweenRunAsCoroutine<ShizoTween<T>> RunAsCoroutine(MonoBehaviour target)
        {
            TweenRunAsCoroutine.Coroutine = target.StartCoroutine(ShizoTweenCoroutineRunner.RunCoroutine(this));
            TweenRunAsCoroutine.CoroutineRunTarget = target;
            
            Tween.Rewind();
            IsRun = true;
            
            return this;
        }
        
        public ITweenRunAsCoroutineComponent<ShizoTween<T>> RunAsCoroutineComponent(GameObject target)
        {
            var runner = target.AddComponent<ShizoTweenCoroutineRunner>();
            
            TweenRunAsCoroutineComponent.CoroutineRunner = runner;
            TweenRunAsCoroutineComponent.CoroutineRunner.Run(this);
            
            return this;
        }
        
        ShizoTween<T> ITweenRunOnRunner<ShizoTween<T>>.Stop()
        {
            ShizoTweenRunner.Stop(this);
            
            return this;
        }
        
        ShizoTween<T> ITweenRunAsCoroutine<ShizoTween<T>>.Stop()
        {
            TweenRunAsCoroutine.CoroutineRunTarget.StopCoroutine(TweenRunAsCoroutine.Coroutine);
            
            IsRun = false;
            
            return this;
        }
        
        ShizoTween<T> ITweenRunAsCoroutineComponent<ShizoTween<T>>.Stop()
        {
            TweenRunAsCoroutineComponent.CoroutineRunner.Dispose();
            
            IsRun = false;
            
            return this;
        }
        
        void ITween.Rewind()
        {
            ApplyFromValue();
            ElapsedTime = 0f;
            IsCompleted = false;
            CompletedLoops = 0;
        }
        
        void ITween.Complete()
        {
            ApplyToValue();
            OnComplete?.Invoke();
            IsCompleted = true;
        }
        
        void ITween.Pause()
        {
            IsPaused = true;
        }
        
        void ITween.Continue()
        {
            IsPaused = false;
        }
        
        void ITween.Cancel()
        {
            OnCancel?.Invoke();
    
            if (CompleteWhenCancel)
            {
                Tween.Complete();
            }
        }

        ITweenConfigurator.Data ITweenConfigurator.GetConfigurator()
        {
            return new Configurator();
        }
        
        void ITweenConfigurator.ApplyConfiguratorData(ITweenConfigurator.Data data)
        {
            if (data is not Configurator c) return;
            
            this.SetUseUnscaledTime(c.UseUnscaledTime)
                .SetPingPong(c.IsPingPong)
                .SetInfinite(c.IsInfinite)
                .SetReverse(c.IsReverse)
                .SetCompleteWhenStop(c.CompleteWhenCancel)
                .SetLoopCount(c.LoopCount)
                .SetDelay(c.Delay)
                .SetEase(c.Ease);
        }
        
        public ShizoTween<T> SetAs(ShizoTween<T> other, bool includeFrom = false, bool includeTo = false)
        {
            Tween.DisablingBehaviour = ((ITween)other).DisablingBehaviour;
            Duration = other.Duration;
            ElapsedTime = other.ElapsedTime;
            UseUnscaledTime = other.UseUnscaledTime;
            IsPaused = other.IsPaused;
            IsPingPong = other.IsPingPong;
            IsInfinite = other.IsInfinite;
            CompleteWhenCancel = other.CompleteWhenCancel;
            LoopCount = other.LoopCount;
            CompletedLoops = other.CompletedLoops;
            Delay = other.Delay;
            OnComplete = other.OnComplete;
            OnCancel = other.OnCancel;
            OnStart = other.OnStart;
            EaseFunction = other.EaseFunction;
            
            if (includeFrom) From = other.From;
            if (includeTo) To = other.To;
            
            return this;
        }
        
        public ShizoTween<T> SetOnStart(Action action)
        {
            OnStart = action;
            return this;
        }

        public ShizoTween<T> SetOnCancel(Action action)
        {
            OnCancel = action;
            return this;
        }

        public ShizoTween<T> SetOnComplete(Action action)
        {
            OnComplete = action;
            return this;
        }

        public ShizoTween<T> SetCompleteWhenStop(bool complete)
        {
            CompleteWhenCancel = complete;
            return this;
        }
        
        public ShizoTween<T> SetDisablingBehaviour(ITween.DisablingBehaviourType behaviour)
        {
            Tween.DisablingBehaviour = behaviour;
            return this;
        }
        
        public ShizoTween<T> SetUseUnscaledTime(bool useUnscaledTime)
        {
            UseUnscaledTime = useUnscaledTime;
            return this;
        }
        
        public ShizoTween<T> SetUnscaledTime()
        {
            UseUnscaledTime = true;
            return this;
        }
        
        public ShizoTween<T> SetPingPong(bool isPingPong)
        {
            IsPingPong = isPingPong;
            return this;
        }
        
        public ShizoTween<T> SetEase(Func<float, float> easeFunction)
        {
            EaseFunction = easeFunction;
            return this;
        }
        
        public ShizoTween<T> SetEase(Ease ease)
        {
            EaseFunction = Easing.GetFunction(ease);
            return this;
        }
        
        public ShizoTween<T> SetLoopCount(int loopCount)
        {
            LoopCount = loopCount;
            return this;
        }
        
        public ShizoTween<T> SetInfinite(bool isInfinite)
        {
            IsInfinite = isInfinite;
            return this;
        }
        
        public ShizoTween<T> SetDelay(float delay)
        {
            Delay = delay;
            return this;
        }
        
        public ShizoTween<T> SetRandomTime(float minDuration = 0f, float maxDuration = 1f)
        {
            Duration = UnityEngine.Random.Range(Mathf.Clamp01(minDuration), Mathf.Clamp01(maxDuration));
            return this;
        }
        
        // public ShizoTween<T> AddToSequence(ITween other)
        // {
        //     OnComplete += () => other.RunOnRunner();
        //     return this;
        // }

        public ShizoTween<T> SetReverse(bool reverse = true)
        {
            if (reverse && !IsReverse)
            {
                // ReSharper disable once SwapViaDeconstruction
                var temp = From;
                From = To;
                To = temp;
            }
            else
            {
                From = _initialFrom;
                To = _initialTo;
            }
            IsReverse = reverse;
            return this;
        }
        
        public ShizoTween<T> SetFrom(T from)
        {
            From = _initialFrom = from;
            return this;
        }
        
        public ShizoTween<T> SetTo(T to)
        {
            To = _initialTo = to;
            return this;
        }
        
        public virtual bool IsValid()
        {
            return true;
        }
        
        public virtual void Update()
        {
            if (IsCompleted || IsPaused || ElapsedTime < Delay) return;
            
            if (OnStart != null)
            {
                OnStart.Invoke();
                OnStart = null;
            }
            
            var deltaTime = UseUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            ElapsedTime += deltaTime;
            
            if (ElapsedTime >= Duration)
            {
                ElapsedTime = Duration;
                OnComplete?.Invoke();
            }
            
            var t = Mathf.Clamp01(ElapsedTime / Duration);
            var easedT = EaseFunction.Invoke(t);
            
            Current = Lerp(GetValue(), To, easedT);
            ApplyValue(Current);
            
            if (ElapsedTime >= Duration)
            {
                CompletedLoops++;
                if (IsInfinite || CompletedLoops < LoopCount)
                {
                    ElapsedTime = 0f;
                    if (IsPingPong)
                    {
                        // ReSharper disable once SwapViaDeconstruction
                        var temp = From;
                        From = To;
                        To = temp;
                    }
                }
                else
                {
                    IsCompleted = true;
                }
            }
        }
        
        protected virtual void ApplyFromValue()
        {
            ApplyValue(From);
        }
        
        protected virtual void ApplyToValue()
        {
            ApplyValue(To);
        }
        
        protected virtual T GetValue()
        {
            return From;
        }
        
        protected abstract void ApplyValue(T value);
        protected abstract T Lerp(T from, T to, float easedT);
        
        [Serializable]
        public class Configurator : ITweenConfigurator.Data
        {
            [SerializeField] private bool _useUnscaledTime;
            [SerializeField] private bool _isPingPong;
            [SerializeField] private bool _isInfinite;
            [SerializeField] private bool _isReverse;
            [SerializeField] private bool _completeWhenCancel;
            [SerializeField] private int _loopCount;
            [SerializeField] private float _delay;
            [SerializeField] private Ease _ease;
            
            public bool UseUnscaledTime => _useUnscaledTime;
            public bool IsPingPong => _isPingPong;
            public bool IsInfinite => _isInfinite;
            public bool IsReverse => _isReverse;
            public bool CompleteWhenCancel => _completeWhenCancel;
            public int LoopCount => _loopCount;
            public float Delay => _delay;
            public Ease Ease => _ease;
        }
    }
    
    [Serializable]
    public abstract class ShizoTween<T, TComponent> : ShizoTween<T>, 
        ITweenConfigurator,
        ITweenRunOnRunner<ShizoTween<T, TComponent>>, 
        ITweenRunAsCoroutine<ShizoTween<T, TComponent>>, 
        ITweenRunAsCoroutineComponent<ShizoTween<T, TComponent>> 
        where TComponent : Component
    {
        Coroutine ITweenRunAsCoroutine<ShizoTween<T, TComponent>>.Coroutine { get; set; }
        MonoBehaviour ITweenRunAsCoroutine<ShizoTween<T, TComponent>>.CoroutineRunTarget { get; set; }
        ShizoTweenCoroutineRunner ITweenRunAsCoroutineComponent<ShizoTween<T, TComponent>>.CoroutineRunner { get; set; }
        
        public TComponent Component { get; protected set; }
        
        protected new ITweenRunOnRunner<ShizoTween<T, TComponent>> TweenRunOnRunner => this;
        protected new ITweenRunAsCoroutine<ShizoTween<T, TComponent>> TweenRunAsCoroutine => this;
        protected new ITweenRunAsCoroutineComponent<ShizoTween<T, TComponent>> TweenRunAsCoroutineComponent => this;
        
        protected ShizoTween()
        {
        }
        
        protected ShizoTween(T to, float duration) : base(to, duration)
        {
        }
        
        protected ShizoTween(TComponent target, T from, T to, float duration) : base(from, to, duration)
        {
            Component = target;
        }
        
        protected ShizoTween(GameObject target, T from, T to, float duration) : base(from, to, duration)
        {
            Component = target.GetComponent<TComponent>();
        }
        
        protected ShizoTween(TComponent target, T to, float duration) : base(to, duration)
        {
            Component = target;
        }
        
        protected ShizoTween(GameObject target, T to, float duration) : base(to, duration)
        {
            Component = target.GetComponent<TComponent>();
        }
        
        public new ITweenRunOnRunner<ShizoTween<T, TComponent>> RunOnRunner()
        {
            ShizoTweenRunner.Run(this);
            
            return this;
        }
        
        public new ITweenRunAsCoroutine<ShizoTween<T, TComponent>> RunAsCoroutine(MonoBehaviour target)
        {
            base.RunAsCoroutine(target);
            
            return this;
        }
        
        public new ITweenRunAsCoroutineComponent<ShizoTween<T, TComponent>> RunAsCoroutineComponent(GameObject target)
        {
            base.RunAsCoroutineComponent(target);
            
            return this;
        }
        
        public ITweenRunAsCoroutine<ShizoTween<T, TComponent>> RunAsCoroutine()
        {
            base.RunAsCoroutine(Component as MonoBehaviour);
            
            return this;
        }
        
        public ITweenRunAsCoroutineComponent<ShizoTween<T, TComponent>> RunAsCoroutineComponent()
        {
            base.RunAsCoroutineComponent(Component.gameObject);
            
            return this;
        }
        
        ShizoTween<T, TComponent> ITweenRunOnRunner<ShizoTween<T, TComponent>>.Stop()
        {
            base.TweenRunOnRunner.Stop();
            
            return this;
        }

        ShizoTween<T, TComponent> ITweenRunAsCoroutine<ShizoTween<T, TComponent>>.Stop()
        {
            base.TweenRunAsCoroutine.Stop();
            
            return this;
        }

        ShizoTween<T, TComponent> ITweenRunAsCoroutineComponent<ShizoTween<T, TComponent>>.Stop()
        {
            base.TweenRunAsCoroutineComponent.Stop();
            
            return this;
        }
        
        ITweenConfigurator.Data ITweenConfigurator.GetConfigurator()
        {
            return new Configurator();
        }
        
        void ITweenConfigurator.ApplyConfiguratorData(ITweenConfigurator.Data data)
        {
            base.TweenConfigurator.ApplyConfiguratorData(data);
        }
        
        // public new ShizoTween<T, TComponent> SetAs(ShizoTween other)
        // {
        //     base.SetAs(other);
        //     
        //     return this;
        // }
        //
        // public ShizoTween<T, TComponent> SetAs(ShizoTween<T, TComponent> other, bool includeFrom, bool includeTo = true)
        // {
        //     base.SetAs(other, includeFrom, includeTo);
        //     
        //     Component = other.Component;
        //     
        //     return this;
        // }
        
        public new ShizoTween<T, TComponent> SetOnStart(Action action) => (ShizoTween<T, TComponent>) base.SetOnStart(action);
        public new ShizoTween<T, TComponent> SetOnCancel(Action action) => (ShizoTween<T, TComponent>) base.SetOnCancel(action);
        public new ShizoTween<T, TComponent> SetOnComplete(Action action) => (ShizoTween<T, TComponent>) base.SetOnComplete(action);
        public new ShizoTween<T, TComponent> SetCompleteWhenStop(bool complete) => (ShizoTween<T, TComponent>) base.SetCompleteWhenStop(complete);
        public new ShizoTween<T, TComponent> SetDisablingBehaviour(ITween.DisablingBehaviourType behaviour) => (ShizoTween<T, TComponent>) base.SetDisablingBehaviour(behaviour);
        public new ShizoTween<T, TComponent> SetUseUnscaledTime(bool useUnscaledTime) => (ShizoTween<T, TComponent>) base.SetUseUnscaledTime(useUnscaledTime);
        public new ShizoTween<T, TComponent> SetUnscaledTime() => (ShizoTween<T, TComponent>) base.SetUnscaledTime();
        public new ShizoTween<T, TComponent> SetPingPong(bool isPingPong) => (ShizoTween<T, TComponent>) base.SetPingPong(isPingPong);
        public new ShizoTween<T, TComponent> SetEase(Func<float, float> easeFunction) => (ShizoTween<T, TComponent>) base.SetEase(easeFunction);
        public new ShizoTween<T, TComponent> SetLoopCount(int loopCount) => (ShizoTween<T, TComponent>) base.SetLoopCount(loopCount);
        public new ShizoTween<T, TComponent> SetInfinite(bool isInfinite) => (ShizoTween<T, TComponent>) base.SetInfinite(isInfinite);
        public new ShizoTween<T, TComponent> SetDelay(float delay) => (ShizoTween<T, TComponent>) base.SetDelay(delay);
        public new ShizoTween<T, TComponent> SetRandomTime(float minDuration = 0f, float maxDuration = 1f) => (ShizoTween<T, TComponent>) base.SetRandomTime(minDuration, maxDuration);
        
        public new ShizoTween<T, TComponent> SetReverse(bool reverse) => (ShizoTween<T, TComponent>)base.SetReverse(reverse);
        public new ShizoTween<T, TComponent> SetFrom(T from) => (ShizoTween<T, TComponent>)base.SetFrom(from);
        public new ShizoTween<T, TComponent> SetTo(T to) => (ShizoTween<T, TComponent>)base.SetFrom(to);
        
        public ShizoTween<T, TComponent> SetComponentFromTarget(GameObject target)
        {
            Component = target.GetComponent<TComponent>();
            return this;
        }
        
        public ShizoTween<T, TComponent> SetComponentFromTarget(Component target)
        {
            Component = target.gameObject.GetComponent<TComponent>();
            return this;
        }
        
        public ShizoTween<T, TComponent> SetComponent(TComponent component)
        {
            Component = component;
            return this;
        }
        
        public override bool IsValid()
        {
            return Component;
        }
    }
}