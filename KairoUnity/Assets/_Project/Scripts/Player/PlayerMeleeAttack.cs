using UnityEngine;
using Kairo.World;

namespace Kairo.Player
{
    /// <summary>
    /// Ataque básico de teste ligado ao Input System e aos botões touch.
    /// Inspector: ajuste dano, alcance, raio e tempo entre ataques.
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class PlayerMeleeAttack : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float damage = 25f;
        [SerializeField, Min(0.1f)] private float attackRadius = 1.15f;
        [SerializeField, Min(0.1f)] private float attackCooldown = 0.42f;
        [SerializeField] private Vector3 localAttackCenter = new Vector3(0f, 1.0f, 1.05f);
        [SerializeField] private LayerMask targetLayers = ~0;

        private readonly Collider[] hitBuffer = new Collider[24];
        private PlayerInputReader inputReader;
        private float nextAttackTime;

        private void Awake()
        {
            inputReader = GetComponent<PlayerInputReader>();
        }

        private void Update()
        {
            if (inputReader != null && inputReader.ConsumeAttackPressed())
                TryAttack();
        }

        public bool TryAttack()
        {
            if (Time.time < nextAttackTime)
                return false;

            nextAttackTime = Time.time + attackCooldown;

            Vector3 worldCenter = transform.TransformPoint(localAttackCenter);
            int hitCount = Physics.OverlapSphereNonAlloc(
                worldCenter,
                attackRadius,
                hitBuffer,
                targetLayers,
                QueryTriggerInteraction.Ignore);

            bool hitSomething = false;

            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = hitBuffer[i];
                if (hitCollider == null)
                    continue;

                Transform hitTransform = hitCollider.transform;
                if (hitTransform == transform || hitTransform.IsChildOf(transform))
                    continue;

                TrainingDummy dummy = hitCollider.GetComponentInParent<TrainingDummy>();
                if (dummy != null)
                {
                    dummy.ReceiveTrainingHit(damage);
                    hitSomething = true;
                }

                hitBuffer[i] = null;
            }

            return hitSomething;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.25f, 0.15f, 0.75f);
            Gizmos.DrawWireSphere(transform.TransformPoint(localAttackCenter), attackRadius);
        }
    }
}
