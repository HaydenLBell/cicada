using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace hb.Cicada
{
    public interface IOnExplosionHitInChildren
    {
        void OnExplosionHitInChildren(HitInfo hitInfo);
    }
}