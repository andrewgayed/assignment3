using UnityEngine;

namespace Ricochet
{
    /// <summary>A placeholder enemy that bobs in place: one hit destroys it. Hits after a bounce count as bank shots.</summary>
    public class Target : MonoBehaviour
    {
        Vector3 basePos;
        float phase;

        void OnEnable() => ProtoStats.TargetsLeft++;

        void Start()
        {
            basePos = transform.position;
            phase = Random.value * 6.28f;
        }

        void Update() =>
            transform.position = basePos + Vector3.up * (0.15f * Mathf.Sin(Time.time * 3f + phase));

        public void Hit(int bouncesBeforeHit)
        {
            ProtoStats.TargetsHit++;
            if (bouncesBeforeHit > 0) ProtoStats.BankShotHits++;
            if (bouncesBeforeHit > ProtoStats.MaxBouncesOnAHit) ProtoStats.MaxBouncesOnAHit = bouncesBeforeHit;
            Destroy(gameObject);
        }

        void OnDestroy() => ProtoStats.TargetsLeft--;
    }
}
