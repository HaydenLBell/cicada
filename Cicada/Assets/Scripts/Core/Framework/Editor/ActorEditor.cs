using System.Collections;
using System.Collections.Generic;
using UnityEditor;

namespace hb.Cicada
{
    [CustomEditor(typeof(Actor))]   
    public class ActorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
        }
    }
}