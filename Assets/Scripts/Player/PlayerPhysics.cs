using UnityEngine;

namespace Statek.Player
{
    public static class PlayerPhysics
    {
        public static bool Raycast(Transform owner, Vector3 origin, Vector3 direction, out RaycastHit hit, float distance, LayerMask mask)
        {
            hit = default;
            RaycastHit[] hits = Physics.RaycastAll(origin, direction, distance, mask, QueryTriggerInteraction.Ignore);
            return PickClosest(owner, hits, out hit);
        }

        public static bool SphereCast(Transform owner, Vector3 origin, float radius, Vector3 direction, out RaycastHit hit, float distance, LayerMask mask)
        {
            hit = default;
            RaycastHit[] hits = Physics.SphereCastAll(origin, radius, direction, distance, mask, QueryTriggerInteraction.Ignore);
            return PickClosest(owner, hits, out hit);
        }

        static bool PickClosest(Transform owner, RaycastHit[] hits, out RaycastHit hit)
        {
            hit = default;
            float best = float.MaxValue;
            bool found = false;
            Transform root = owner != null ? owner.root : null;
            for (int i = 0; i < hits.Length; i++)
            {
                Transform t = hits[i].transform;
                if (root != null && (t == root || t.IsChildOf(root)))
                    continue;
                if (hits[i].distance < best)
                {
                    best = hits[i].distance;
                    hit = hits[i];
                    found = true;
                }
            }

            return found;
        }
    }
}
