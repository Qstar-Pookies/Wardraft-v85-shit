// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public static class LootRules // TypeDefIndex: 605
{
	// Fields
	public const float CommonRespawn = 15;
	public const float MidRespawn = 30;
	public const float PowerRespawn = 75;

	// Methods

	public static float RespawnSeconds(LootTier tier)
	{
		float fVar1;
		float fVar2;

		fVar1 = 30.0;
		if (tier != 1) {
			fVar1 = 15.0;
		}
		fVar2 = 75.0;
		if (tier != 2) {
			fVar2 = fVar1;
		}
		return fVar2;
	}

	public static float LooseLifetime(bool isGun, bool onOwnSpot, float gunLifetime, float defaultLifetime)
	{
		float fVar1;

		if (!isGun) {
			gunLifetime = defaultLifetime;
		}
		fVar1 = INFINITY;
		if (!isGun || !onOwnSpot) {
			fVar1 = gunLifetime;
		}
		return fVar1;
	}

	public static bool OnSpot(Vector3 item, Vector3 spot, float radius)
	{
		bool bVar1;
		float fVar2;
		float fVar3;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = false;
		if ((spot.y + -1.2 <= item.y) && (fVar2 = item.x - spot.x, fVar3 = item.z - spot.z, SQRT(fVar2 * fVar2 + fVar3 * fVar3) <= radius)) {
			bVar1 = item.y <= spot.y + 0.5;
		}
		return bVar1;
	}
}

