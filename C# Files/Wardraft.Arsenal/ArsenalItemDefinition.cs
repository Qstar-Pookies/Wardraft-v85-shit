// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
[CreateAssetMenu(menuName = "WARDRAFT/Arsenal Item", fileName = "ArsenalItem")]
public sealed class ArsenalItemDefinition : ScriptableObject // TypeDefIndex: 1936
{
	// Fields
	[Tooltip("Stable unique id (saved in the player's owned / equipped lists). Never rename once shipped.")]
	public string id; // 0x18
	public string displayName; // 0x20
	public ArsenalCategory category; // 0x28
	[Tooltip("Price in DRAFTS (the one premium currency) for the STORE. Currency packs: 0 here, see realMoneySku.")]
	public int price; // 0x2C
	[Tooltip("Shown on the tile / the featured slot (a small model; spawned only while the hologram shows it).")]
	public GameObject previewPrefab; // 0x30
	[Tooltip("Currency packs bought with real money: the Meta IAP SKU (consumable add-on).")]
	public string realMoneySku; // 0x38
	[Tooltip("For CurrencyPack items: how many DRAFTS the pack gives.")]
	public int creditsGranted; // 0x40
	[Tooltip("Listed in the STORE (off = bundle-only / retired: owned copies still show in the LOCKER).")]
	public bool forSale; // 0x44
	[Header("(locker_1120) cosmetics")]
	[Tooltip("Gun skins: the GunData asset name of the gun this skin is for (e.g. Glock).")]
	public string gunKey; // 0x48
	[Tooltip("The visual-only pieces / material swaps (a prefab with a Wardraft.Cosmetics.CosmeticPiece). Never colliders.")]
	public GameObject wearPrefab; // 0x50
	[Tooltip("Shown when the store has no localised price (real-money items).")]
	public string fallbackPrice; // 0x58
	[Tooltip("Short line under the name on the locker tile.")]
	public string subtitle; // 0x60
	[Tooltip("(cosmetics_1121) Thumbnail: (x, y, w, h) UV rect in ArsenalCatalog.thumbMaterial's atlas (w = 0: the category icon).")]
	public Vector4 thumbRect; // 0x68

	// Methods

	public void .ctor()
	{
		this.id = "";
		func_0x026009b8();
		this.displayName = "";
		func_0x026009b8();
		this.realMoneySku = "";
		func_0x026009b8();
		this.forSale = true;
		this.gunKey = "";
		func_0x026009b8();
		this.fallbackPrice = "";
		func_0x026009b8();
		this.subtitle = "";
		func_0x026009b8();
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

