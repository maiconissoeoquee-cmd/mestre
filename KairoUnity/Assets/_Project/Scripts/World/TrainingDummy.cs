using UnityEngine;

namespace Kairo.World
{
    /// <summary>Alvo temporário para validar feedback visual e futuros eventos de dano.</summary>
    public sealed class TrainingDummy : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maximumHealth = 100f;
        [SerializeField] private Renderer visualRenderer;
        [SerializeField] private Color hitColor = new Color(1f, 0.25f, 0.2f, 1f);

        private float health;
        private Color originalColor;

        public float Health { get { return health; } }

        private void Awake()
        {
            health = maximumHealth;
            if (visualRenderer == null)
                visualRenderer = GetComponentInChildren<Renderer>();

            if (visualRenderer != null)
                originalColor = visualRenderer.material.HasProperty("_BaseColor")
                    ? visualRenderer.material.GetColor("_BaseColor")
                    : visualRenderer.material.color;
        }

        public void ReceiveTrainingHit(float damage)
        {
            if (damage <= 0f || health <= 0f)
                return;

            health = Mathf.Max(0f, health - damage);
            if (visualRenderer != null)
            {
                if (visualRenderer.material.HasProperty("_BaseColor"))
                    visualRenderer.material.SetColor("_BaseColor", hitColor);
                else
                    visualRenderer.material.color = hitColor;
            }

            if (health <= 0f)
                Debug.Log(name + " foi derrotado no teste. Reinicie a cena para restaurar o alvo.", this);
        }

        public void Restore()
        {
            health = maximumHealth;
            if (visualRenderer == null)
                return;

            if (visualRenderer.material.HasProperty("_BaseColor"))
                visualRenderer.material.SetColor("_BaseColor", originalColor);
            else
                visualRenderer.material.color = originalColor;
        }
    }
}
