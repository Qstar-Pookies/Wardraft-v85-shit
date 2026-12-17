// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[CreateAssetMenu(menuName = "WARDRAFT/Ammo Type", fileName = "AmmoType")]
public class AmmoType : ScriptableObject // TypeDefIndex: 88
{
	// Fields
	[Tooltip("Spent brass that flies out of the ejection port on every shot.")]
	public Casing spentCasingPrefab; // 0x18
	[Tooltip("Unfired cartridge that falls out when you rack a gun with a round in the chamber.")]
	public Casing liveRoundPrefab; // 0x20
	[Tooltip("Seconds an ejected casing flies at full size before it vanishes (0.3-0.5 looks right: it's gone before it can land). Used by CasingEjector for every gun firing this caliber.")]
	[Range(0.1, 1)]
	public float airTime; // 0x28
	[Tooltip("Seconds for the very quick shrink to nothing at the end (so it doesn't 'pop').")]
	[Range(0.01, 0.2)]
	public float vanishTime; // 0x2C
	[Tooltip("Max casings + live rounds flying at once (oldest get recycled). They vanish in mid-air, so this only matters for long full-auto bursts.")]
	public int maxOnGround; // 0x30
	[Tooltip("UNUSED for now: casings vanish in mid-air before they land (see CasingEjector), so they never clink. Kept for a possible future 'casings land' option.")]
	public AudioClip[] clinkSounds; // 0x38
	[Range(0, 1)]
	public float clinkVolume; // 0x40

	// Methods

	public void .ctor()
	{
		this.maxOnGround = 0x3c;
		this.airTime = 0.4;
		this.vanishTime = 0.06;
		this.clinkVolume = 0.5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Object.ctor(this);
		if (pcRam0000000005e1af20 == (code *)0x0) {
			pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam0000000005e1af20)(this);
		return;
	}
}

