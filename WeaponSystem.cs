public enum WeaponId
{
    Pistol,
    Rifle,
    Shotgun
}

public static class WeaponDatabase
{
    private static (float Damage, float Range, float FireRate) GetStats(WeaponId id) =>
        id switch
        {
            WeaponId.Pistol  => (20f, 40f, 3f),
            WeaponId.Rifle   => (27f, 100f, 10f),
            WeaponId.Shotgun => (30f, 15f, 1f),
            _ => throw new ArgumentOutOfRangeException(nameof(id))
        };

    public static float GetDamage(WeaponId id) => GetStats(id).Damage;
    public static float GetRange(WeaponId id) => GetStats(id).Range;
    public static float GetFireRate(WeaponId id) => GetStats(id).FireRate;
}
