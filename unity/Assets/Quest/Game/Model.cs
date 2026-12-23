using System.Collections.Generic;
using UnityEngine;

namespace Quest
{
    /// <summary>
    /// A Blender model turned to face the game's way: +x is forward, +y is up, 1 unit is 1 metre.
    /// Every named part gets a plain pivot, so game code never depends on how the FBX axes were converted.
    /// </summary>
    public class Model
    {
        public readonly Transform Root;
        readonly Dictionary<string, Transform> parts = new Dictionary<string, Transform>();

        public Model(string name, Transform parent)
        {
            Root = new GameObject(name).transform;
            var prefab = Resources.Load<GameObject>("Quest/Models/" + name);
            if (!prefab) { Debug.LogError($"Model {name} is missing. Run blender/build_models.py."); return; }
            var body = Object.Instantiate(prefab).transform;
            body.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            // The export carries a marker one metre along +x. Use it to fix the scale and direction.
            Transform marker = null;
            foreach (var t in body.GetComponentsInChildren<Transform>()) if (t.name == "AxisX") marker = t;
            if (marker)
            {
                var axis = marker.position;
                body.localScale /= Mathf.Max(axis.magnitude, 1e-4f);
                body.rotation = Quaternion.Euler(0, Mathf.Atan2(axis.z, axis.x) * Mathf.Rad2Deg, 0) * body.rotation;
            }
            else Debug.LogError($"Model {name} has no AxisX marker.");

            foreach (var r in body.GetComponentsInChildren<Renderer>())
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++) mats[i] = Paints.Get(mats[i] ? mats[i].name : "");
                r.sharedMaterials = mats;
                if (r is SkinnedMeshRenderer skin) skin.updateWhenOffscreen = true;

                var pivot = new GameObject(r.name).transform;
                pivot.position = r.transform.position;
                pivot.SetParent(Root, true);
                r.transform.SetParent(pivot, true);
                parts[r.name] = pivot;
            }
            Object.Destroy(body.gameObject);
            Root.SetParent(parent, false);
        }

        public Transform this[string part]
        {
            get
            {
                if (parts.TryGetValue(part, out var t)) return t;
                Debug.LogError($"{Root.name} has no part called {part}.");
                return parts[part] = new GameObject(part).transform;
            }
        }

        public IEnumerable<Transform> StartingWith(string prefix)
        {
            foreach (var p in parts) if (p.Key.StartsWith(prefix)) yield return p.Value;
        }

        public IEnumerable<Transform> All => parts.Values;
    }
}
