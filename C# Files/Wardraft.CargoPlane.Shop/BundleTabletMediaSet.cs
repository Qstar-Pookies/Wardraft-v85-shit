// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class BundleTabletMediaSet.Entry // TypeDefIndex: 381
{
	// Fields
	[Tooltip("An image (null = this entry is the video below).")]
	public Texture2D image; // 0x10
	[Tooltip("A video file name in StreamingAssets/<videoFolder>/ (used when image is empty).")]
	public string video; // 0x18
	[Tooltip("Seconds an IMAGE stays on the stage (videos play to their end).")]
	public float seconds; // 0x20
	[Tooltip("(final_1125e B2) The video's soundtrack, played in sync from the tablet (Assets/Audio/Shop/GoreClips/<video name>.wav).")]
	public AudioClip audio; // 0x28

	// Methods

	public void .ctor()
	{
		this.video = "";
		func_0x026009b8();
		this.seconds = 2.2;
		return;
	}
}

// Namespace: 
[Serializable]
public class BundleTabletMediaSet.Tile // TypeDefIndex: 382
{
	// Fields
	public string label; // 0x10
	[Tooltip("The naming-convention key (headshot, pointblank, sniper, headoff, grenade).")]
	public string slug; // 0x18
	[Tooltip("Shown at once when the tile is tapped (until the first video frame is ready), on the tile button and as the idle frame.")]
	public Texture2D poster; // 0x20
	public BundleTabletMediaSet.Entry[] media; // 0x28

	// Methods

	public void .ctor()
	{
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry_array *pWVar1;

		this.label = "HEADSHOT";
		func_0x026009b8();
		this.slug = "headshot";
		func_0x026009b8();
		pWVar1 =  func_0x02600adc(Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Entry___TypeInfo,0);
		this.media = pWVar1;
		func_0x026009b8();
		return;
	}
}

// Namespace: Wardraft.CargoPlane.Shop
[CreateAssetMenu(menuName = "WARDRAFT/Bundle Tablet Media Set", fileName = "GoreTabletMedia")]
public sealed class BundleTabletMediaSet : ScriptableObject // TypeDefIndex: 383
{
	// Fields
	public string videoFolder; // 0x18
	public BundleTabletMediaSet.Tile[] tiles; // 0x20

	// Methods

	public void .ctor()
	{
		Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Tile_array *pWVar1;

		this.videoFolder = "Bundles";
		func_0x026009b8();
		pWVar1 =  func_0x02600adc(Wardraft_CargoPlane_Shop_BundleTabletMediaSet_Tile___TypeInfo,0);
		this.tiles = pWVar1;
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

