using System;
using UnityEngine;
using UnityEngine.Events;

namespace KDebugger.Core.Tweening
{
    // public interface ITween<T> where T : ITween<T>
    // {
    //     
    // }
    
    public interface ITweenRun
    {
        bool IsRun { get; set; }
        bool IsCompleted { get; set; }
        
        void Rewind();
        void Complete();
        void Pause();
        void Continue();
        void Cancel();
    }
    
    public interface ITweenRunOnRunner<out T> : ITweenRun
    {
        T Stop();
    }
    
    public interface ITweenRunAsCoroutine<out T> : ITweenRun
    {
        protected internal MonoBehaviour CoroutineRunTarget { get; set; }
        protected internal Coroutine Coroutine { get; set; }
        
        T Stop();
    }
    
    public interface ITweenRunAsCoroutineComponent<out T> : ITweenRun
    {
        protected internal ShizoTweenCoroutineRunner CoroutineRunner { get; set; }
        
        T Stop();
    }
    
    internal static partial class ShizoTweenExtensions
    {
    }
    
    [Serializable]
    public abstract class ShizoTween : 
        ITweenRunOnRunner<ShizoTween>, 
        ITweenRunAsCoroutine<ShizoTween>, 
        ITweenRunAsCoroutineComponent<ShizoTween>
    {
        bool ITweenRun.IsRun { get; set; }
        bool ITweenRun.IsCompleted { get; set; }
        
        Coroutine ITweenRunAsCoroutine<ShizoTween>.Coroutine { get; set; }
        MonoBehaviour ITweenRunAsCoroutine<ShizoTween>.CoroutineRunTarget { get; set; }
        ShizoTweenCoroutineRunner ITweenRunAsCoroutineComponent<ShizoTween>.CoroutineRunner { get; set; }
        
        public DisablingBehaviourType DisablingBehaviour { get; protected set; }
        
        [SerializeField] protected float Duration;
        [SerializeField] protected bool UseUnscaledTime;
        [SerializeField] protected bool IsPingPong;
        [SerializeField] protected bool IsInfinite;
        [SerializeField] protected bool CompleteWhenCancel;
        [SerializeField] protected int LoopCount;
        [SerializeField] protected float Delay;
        
        [SerializeField] protected Ease Ease;
        [SerializeField] protected UnityEvent OnCompleteEvent;
        [SerializeField] protected UnityEvent OnCancelEvent;
        [SerializeField] protected UnityEvent OnStartEvent;
        
        protected bool IsPaused;
        protected float ElapsedTime;
        protected int CompletedLoops;
        protected Action OnComplete;
        protected Action OnCancel;
        protected Action OnStart;
        protected Func<float, float> EaseFunction;
        
        protected ITweenRun TweenRun => this;
        protected ITweenRunOnRunner<ShizoTween> TweenRunOnRunner => this;
        protected ITweenRunAsCoroutine<ShizoTween> TweenRunAsCoroutine => this;
        protected ITweenRunAsCoroutineComponent<ShizoTween> TweenRunAsCoroutineComponent => this;
        
        protected ShizoTween()
        {
        }
        
        protected ShizoTween(float duration)
        {
            Duration = duration;
        }
        
        ShizoTween ITweenRunOnRunner<ShizoTween>.Stop()
        {
            ShizoTweenRunner.Stop(this);
            
            return this;
        }
        
        ShizoTween ITweenRunAsCoroutine<ShizoTween>.Stop()
        {
            TweenRunAsCoroutine.CoroutineRunTarget.StopCoroutine(TweenRunAsCoroutine.Coroutine);
            
            TweenRun.IsRun = false;
            
            return this;
        }
        
        ShizoTween ITweenRunAsCoroutineComponent<ShizoTween>.Stop()
        {
            TweenRunAsCoroutineComponent.CoroutineRunner.Dispose();
            
            TweenRun.IsRun = false;
            
            return this;
        }
        
        public ITweenRunOnRunner<ShizoTween> RunOnRunner()
        {
            ShizoTweenRunner.Run(this);
            return this;
        }
        
        public ITweenRunAsCoroutine<ShizoTween> RunAsCoroutine(MonoBehaviour target)
        {
            TweenRunAsCoroutine.Coroutine = target.StartCoroutine(ShizoTweenCoroutineRunner.RunCoroutine(this));
            TweenRunAsCoroutine.CoroutineRunTarget = target;
            
            TweenRun.Rewind();
            TweenRun.IsRun = true;
            
            return this;
        }
        
        public ITweenRunAsCoroutineComponent<ShizoTween> RunAsCoroutineComponent(GameObject target)
        {
            var runner = target.AddComponent<ShizoTweenCoroutineRunner>();
            
            TweenRunAsCoroutineComponent.CoroutineRunner = runner;
            TweenRunAsCoroutineComponent.CoroutineRunner.Run(this);
            
            return this;
        }
        
        public ShizoTween SetAs(ShizoTween other)
        {
            DisablingBehaviour = other.DisablingBehaviour;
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
            
            return this;
        }
        
        public ShizoTween SetOnStart(Action action)
        {
            OnStart = action;
            return this;
        }
        
        public ShizoTween SetOnComplete(Action action)
        {
            OnComplete = action;
            return this;
        }
        
        public ShizoTween SetOnCancel(Action action)
        {
            OnCancel = action;
            return this;
        }
        
        public ShizoTween SetCompleteWhenStop(bool complete)
        {
            CompleteWhenCancel = complete;
            return this;
        }
        
        public ShizoTween SetDisablingBehaviour(DisablingBehaviourType behaviour)
        {
            DisablingBehaviour = behaviour;
            return this;
        }
        
        public ShizoTween SetUseUnscaledTime(bool useUnscaledTime)
        {
            UseUnscaledTime = useUnscaledTime;
            return this;
        }
        
        public ShizoTween SetUnscaledTime()
        {
            UseUnscaledTime = true;
            return this;
        }
        
        public ShizoTween SetPingPong(bool isPingPong)
        {
            IsPingPong = isPingPong;
            return this;
        }
        
        public ShizoTween SetEase(Func<float, float> easeFunction)
        {
            EaseFunction = easeFunction;
            return this;
        }
        
        public ShizoTween SetEase(Ease ease)
        {
            EaseFunction = Easing.GetFunction(ease);
            return this;
        }
        
        public ShizoTween SetLoopCount(int loopCount)
        {
            LoopCount = loopCount;
            return this;
        }
        
        public ShizoTween SetInfinite(bool isInfinite)
        {
            IsInfinite = isInfinite;
            return this;
        }
        
        public ShizoTween SetDelay(float delay)
        {
            Delay = delay;
            return this;
        }
        
        public ShizoTween SetRandomTime(float minDuration = 0f, float maxDuration = 1f)
        {
            Duration = UnityEngine.Random.Range(Mathf.Clamp01(minDuration), Mathf.Clamp01(maxDuration));
            return this;
        }
        
        public ShizoTween AddToSequence(ShizoTween other)
        {
            OnComplete += () => other.RunOnRunner();
            return this;
        }
        
        // internal virtual ShizoTween ApplySerializedData()
        // {
        //     
        // }

        void ITweenRun.Rewind()
        {
            ApplyFromValue();
            ElapsedTime = 0f;
            TweenRun.IsCompleted = false;
            CompletedLoops = 0;
        }

        void ITweenRun.Complete()
        {
            ApplyToValue();
            OnComplete?.Invoke();
            TweenRun.IsCompleted = true;
        }

        void ITweenRun.Pause()
        {
            IsPaused = true;
        }

        void ITweenRun.Continue()
        {
            IsPaused = false;
        }

        void ITweenRun.Cancel()
        {
            OnCancel?.Invoke();
            
            if (CompleteWhenCancel)
            {
                TweenRun.Complete();
            }
        }
        
        public abstract bool IsValid();
        public abstract void Update();
        
        protected abstract void ApplyFromValue();
        protected abstract void ApplyToValue();
        
        public enum DisablingBehaviourType
        {
            ContinueAfterDisable,
            CompleteAfterDisable,
        }
    }
    
    [Serializable]
    public abstract class ShizoTween<T> : ShizoTween,
        ITweenRunOnRunner<ShizoTween<T>>, 
        ITweenRunAsCoroutine<ShizoTween<T>>, 
        ITweenRunAsCoroutineComponent<ShizoTween<T>>
    {
        Coroutine ITweenRunAsCoroutine<ShizoTween<T>>.Coroutine { get; set; }
        MonoBehaviour ITweenRunAsCoroutine<ShizoTween<T>>.CoroutineRunTarget { get; set; }
        ShizoTweenCoroutineRunner ITweenRunAsCoroutineComponent<ShizoTween<T>>.CoroutineRunner { get; set; }
        
        [SerializeField] public bool IsReverse;
        
        [SerializeField] protected T From;
        [SerializeField] protected T To;
        
        protected T Current;
        
        private T _initialFrom;
        private T _initialTo;
        
        protected new ITweenRunOnRunner<ShizoTween<T>> TweenRunOnRunner => this;
        protected new ITweenRunAsCoroutine<ShizoTween<T>> TweenRunAsCoroutine => this;
        protected new ITweenRunAsCoroutineComponent<ShizoTween<T>> TweenRunAsCoroutineComponent => this;
        
        protected ShizoTween()
        {
        }
        
        protected ShizoTween(T from, T to, float duration) : base(duration)
        {
            From = _initialFrom = from;
            To = _initialTo = to;
        }
        
        protected ShizoTween(T to, float duration) : base(duration)
        {
            To = _initialTo = to;
        }
        
        ShizoTween<T> ITweenRunOnRunner<ShizoTween<T>>.Stop()
        {
            base.TweenRunOnRunner.Stop();
            
            return this;
        }

        ShizoTween<T> ITweenRunAsCoroutine<ShizoTween<T>>.Stop()
        {
            base.TweenRunAsCoroutine.Stop();
            
            return this;
        }

        ShizoTween<T> ITweenRunAsCoroutineComponent<ShizoTween<T>>.Stop()
        {
            base.TweenRunAsCoroutineComponent.Stop();
            
            return this;
        }
        
        public new ITweenRunOnRunner<ShizoTween<T>> RunOnRunner()
        {
            ShizoTweenRunner.Run(this);
            
            return this;
        }
        
        public new ITweenRunAsCoroutine<ShizoTween<T>> RunAsCoroutine(MonoBehaviour target)
        {
            base.RunAsCoroutine(target);
            
            return this;
        }
        
        public new ITweenRunAsCoroutineComponent<ShizoTween<T>> RunAsCoroutineComponent(GameObject target)
        {
            base.RunAsCoroutineComponent(target);
            
            return this;
        }
        
        public new ShizoTween<T> SetAs(ShizoTween other)
        {
            base.SetAs(other);
            
            return this;
        }
        
        public ShizoTween<T> SetAs(ShizoTween<T> other, bool includeFrom, bool includeTo)
        {
            base.SetAs(other);
            
            if (includeFrom) From = other.From;
            if (includeTo) To = other.To;
            
            return this;
        }
        
        public new ShizoTween<T> SetOnStart(Action action) => (ShizoTween<T>) base.SetOnStart(action);
        public new ShizoTween<T> SetOnComplete(Action action) => (ShizoTween<T>) base.SetOnComplete(action);
        public new ShizoTween<T> SetOnCancel(Action action) => (ShizoTween<T>) base.SetOnCancel(action);
        public new ShizoTween<T> SetCompleteWhenStop(bool complete) => (ShizoTween<T>) base.SetCompleteWhenStop(complete);
        public new ShizoTween<T> SetDisablingBehaviour(DisablingBehaviourType behaviour) => (ShizoTween<T>) base.SetDisablingBehaviour(behaviour);
        public new ShizoTween<T> SetUseUnscaledTime(bool useUnscaledTime) => (ShizoTween<T>) base.SetUseUnscaledTime(useUnscaledTime);
        public new ShizoTween<T> SetUnscaledTime() => (ShizoTween<T>) base.SetUnscaledTime();
        public new ShizoTween<T> SetPingPong(bool isPingPong) => (ShizoTween<T>) base.SetPingPong(isPingPong);
        public new ShizoTween<T> SetEase(Func<float, float> easeFunction) => (ShizoTween<T>) base.SetEase(easeFunction);
        public new ShizoTween<T> SetLoopCount(int loopCount) => (ShizoTween<T>) base.SetLoopCount(loopCount);
        public new ShizoTween<T> SetInfinite(bool isInfinite) => (ShizoTween<T>) base.SetInfinite(isInfinite);
        public new ShizoTween<T> SetDelay(float delay) => (ShizoTween<T>) base.SetDelay(delay);
        public new ShizoTween<T> SetRandomTime(float minDuration = 0f, float maxDuration = 1f) => (ShizoTween<T>) base.SetRandomTime(minDuration, maxDuration);
        public new ShizoTween<T> AddToSequence(ShizoTween other) => (ShizoTween<T>)base.AddToSequence(other);
        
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
        
        public override bool IsValid()
        {
            return true;
        }
        
        public override void Update()
        {
            if (TweenRun.IsCompleted || IsPaused || ElapsedTime < Delay) return;
            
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
                    TweenRun.IsCompleted = true;
                }
            }
        }
        
        protected override void ApplyFromValue()
        {
            ApplyValue(From);
        }
        
        protected override void ApplyToValue()
        {
            ApplyValue(To);
        }
        
        protected virtual T GetValue() => From;
        
        protected abstract void ApplyValue(T value);
        protected abstract T Lerp(T from, T to, float easedT);
    }
    
    [Serializable]
    public abstract class ShizoTween<T, TComponent> : ShizoTween<T>, 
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
        
        public new ShizoTween<T, TComponent> SetAs(ShizoTween other)
        {
            base.SetAs(other);
            
            return this;
        }
        
        public ShizoTween<T, TComponent> SetAs(ShizoTween<T, TComponent> other, bool includeFrom, bool includeTo = true)
        {
            base.SetAs(other, includeFrom, includeTo);
            
            Component = other.Component;
            
            return this;
        }
        
        public new ShizoTween<T, TComponent> SetOnStart(Action action) => (ShizoTween<T, TComponent>) base.SetOnStart(action);
        public new ShizoTween<T, TComponent> SetOnComplete(Action action) => (ShizoTween<T, TComponent>) base.SetOnComplete(action);
        public new ShizoTween<T, TComponent> SetOnCancel(Action action) => (ShizoTween<T, TComponent>) base.SetOnCancel(action);
        public new ShizoTween<T, TComponent> SetCompleteWhenStop(bool complete) => (ShizoTween<T, TComponent>) base.SetCompleteWhenStop(complete);
        public new ShizoTween<T, TComponent> SetDisablingBehaviour(DisablingBehaviourType behaviour) => (ShizoTween<T, TComponent>) base.SetDisablingBehaviour(behaviour);
        public new ShizoTween<T, TComponent> SetUseUnscaledTime(bool useUnscaledTime) => (ShizoTween<T, TComponent>) base.SetUseUnscaledTime(useUnscaledTime);
        public new ShizoTween<T, TComponent> SetUnscaledTime() => (ShizoTween<T, TComponent>) base.SetUnscaledTime();
        public new ShizoTween<T, TComponent> SetPingPong(bool isPingPong) => (ShizoTween<T, TComponent>) base.SetPingPong(isPingPong);
        public new ShizoTween<T, TComponent> SetEase(Func<float, float> easeFunction) => (ShizoTween<T, TComponent>) base.SetEase(easeFunction);
        public new ShizoTween<T, TComponent> SetLoopCount(int loopCount) => (ShizoTween<T, TComponent>) base.SetLoopCount(loopCount);
        public new ShizoTween<T, TComponent> SetInfinite(bool isInfinite) => (ShizoTween<T, TComponent>) base.SetInfinite(isInfinite);
        public new ShizoTween<T, TComponent> SetDelay(float delay) => (ShizoTween<T, TComponent>) base.SetDelay(delay);
        public new ShizoTween<T, TComponent> SetRandomTime(float minDuration = 0f, float maxDuration = 1f) => (ShizoTween<T, TComponent>) base.SetRandomTime(minDuration, maxDuration);
        public new ShizoTween<T, TComponent> AddToSequence(ShizoTween other) => (ShizoTween<T, TComponent>)base.AddToSequence(other);
        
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