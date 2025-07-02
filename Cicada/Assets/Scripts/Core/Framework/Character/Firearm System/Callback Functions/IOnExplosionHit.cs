using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace hb.Cicada
{
    public interface IOnExplosionHit
    {
        void OnExplosionHit(HitInfo hitInfo);
    }
}