using Game.Data;

namespace Game.Simulation
{
    /// <summary>A way of thinking the rival tries against the standard one.</summary>
    public class PlaytestVariant
    {
        public PlaytestVariant(string variantName, EnemyAiTemplate enemyAiTemplate)
        {
            VariantName = variantName;
            EnemyAiTemplate = enemyAiTemplate;
        }

        public string VariantName { get; }
        public EnemyAiTemplate EnemyAiTemplate { get; }
    }
}
