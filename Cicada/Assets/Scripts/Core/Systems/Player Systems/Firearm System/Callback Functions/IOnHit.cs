using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace hb.Cicada
{
    public interface IOnHit
    {
        void OnHit(HitInfo hitInfo);
    }
}