using UnityEngine;

namespace Work.Combat.Code
{
    public static class DamageResolver
    {
        public static bool TryApplyDamage(in DamageContext context)
        {
            if (context.Target == null) return false;
            if (!context.Target.TryGetComponent(out IDamageable damageable)) return false;

            damageable.TakeDamage(context.Damage);

            GameObject source = context.Source != null ? context.Source : context.Target;
            return true;
        }
    }
}
