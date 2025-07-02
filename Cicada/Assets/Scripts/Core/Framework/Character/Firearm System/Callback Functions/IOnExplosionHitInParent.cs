using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace hb.Cicada
{
    public interface IOnExplosionHitInParent
    {
        void OnExplosionHitInParent(HitInfo hitInfo);
    }
}