using System;
using UnityEngine.Events;

namespace hb.Cicada
{
    [Serializable]
    public class FirearmEvents
    {
        public UnityEvent OnFire;
        public UnityEvent onReloadStart;
        public UnityEvent OnReload;
        public UnityEvent OnReloadComplete;
        public UnityEvent OnReloadCancel;
        public UnityEvent OnFireModeChange;
    }
}