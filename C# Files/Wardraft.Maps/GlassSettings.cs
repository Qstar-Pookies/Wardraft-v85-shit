// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
[CreateAssetMenu(menuName = "WARDRAFT/Glass Settings", fileName = "GlassSettings")]
public class GlassSettings : ScriptableObject // TypeDefIndex: 579
{
	// Fields
	[Header("Shards")]
	[Tooltip("Max shards falling at the same time over the whole map. More = they wait in the frame (rendered, still) until a slot frees.")]
	public int maxActiveShards; // 0x18
	[Tooltip("Fixed simulation step (s). The same on every machine, so everybody's shards land in the same spots.")]
	public float simStep; // 0x1C
	[Tooltip("A shard still moving after this long (s) is frozen where it is.")]
	public float maxFallSeconds; // 0x20
	[Tooltip("Air drag of a falling shard (1/s).")]
	public float airDrag; // 0x24
	[Tooltip("Chance that an edge piece stays stuck in the frame: bullet / knife hit.")]
	[Range(0, 1)]
	public float stuckChanceHit; // 0x28
	[Range(0, 1)]
	[Tooltip("...grenade blast.")]
	public float stuckChanceBlast; // 0x2C
	[Tooltip("Bullet / knife: speed (m/s) along the hit direction near the impact point (falls off to ~20% at 0.6 m).")]
	public float hitPush; // 0x30
	[Tooltip("Grenade: shard speed (m/s) away from the blast at 0 m / at the edge of the radius.")]
	public float blastSpeedNear; // 0x34
	[Tooltip("Grenade: shard speed (m/s) away from the blast at 0 m / at the edge of the radius.")]
	public float blastSpeedFar; // 0x38
	[Tooltip("Grenade: extra upward speed (m/s).")]
	public float blastUp; // 0x3C
	[Tooltip("Grenade: windows within this radius (m, with a line of sight) break. <= 0 = ExplosiveSettings.damageRadius.")]
	public float blastRadius; // 0x40
	[Header("Where the pieces end up (2B polish: ALL lie flat on the ground, on BOTH sides of the wall)")]
	[Range(0.5, 1)]
	[Tooltip("Share of pieces on the side the bullet / knife pushed them to (the rest fall on the other side).")]
	public float hitSideShare; // 0x44
	[Tooltip("Share of pieces on the side away from a grenade blast.")]
	[Range(0.5, 1)]
	public float blastSideShare; // 0x48
	[Tooltip("Closest a piece lands to the wall face (m; past the outside sill).")]
	public float minFromWall; // 0x4C
	[Tooltip("How far past that the pieces spread (m; most land close, squared random): bullet / knife push side, blast push side, the other side.")]
	public float hitReach; // 0x50
	[Tooltip("How far past that the pieces spread (m; most land close, squared random): bullet / knife push side, blast push side, the other side.")]
	public float blastReach; // 0x54
	[Tooltip("How far past that the pieces spread (m; most land close, squared random): bullet / knife push side, blast push side, the other side.")]
	public float backReach; // 0x58
	[Tooltip("Spread along the wall past the pane's own width (m).")]
	public float alongSpread; // 0x5C
	[Tooltip("Longest fall searched for the ground under a piece (m; upper-floor windows).")]
	public float maxDrop; // 0x60
	[Header("Sounds (3D)")]
	[Tooltip("The window shattering (several variations).")]
	public SoundSet shatter; // 0x68
	[Tooltip("Shards tinkling on the ground, played where the first shards land.")]
	public SoundSet tinkle; // 0x70
	[Tooltip("At most this many shatter sounds start within 0.15 s (a grenade breaking 6 windows = a few, not 6 stacked).")]
	public int maxShattersAtOnce; // 0x78
	private static GlassSettings cached; // 0x0

	// Methods

	public static GlassSettings Get()
	{
		bool bVar1;
		Wardraft_Maps_GlassSettings_o *pWVar2;

		pWVar2 = Wardraft_Maps_GlassSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("GlassSettings", Method_UnityEngine_Resources_Load<GlassSettings>__);
			Wardraft_Maps_GlassSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Maps_GlassSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Maps_GlassSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<GlassSettings>__);
			Wardraft_Maps_GlassSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Maps_GlassSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Maps_GlassSettings.cached;
	}

	public void .ctor()
	{
		Wardraft_Audio_SoundSet_o *pWVar1;
		MethodInfo *extraout_x1;

		this.airDrag = 0.35;
		this.stuckChanceHit = 0.5;
		this.simStep = 0.022222223;
		this.maxFallSeconds = 2.5;
		this.blastSpeedNear = 9.0;
		this.blastSpeedFar = 1.6;
		this.stuckChanceBlast = 0.15;
		this.hitPush = 1.1;
		this.hitSideShare = 0.65;
		this.blastSideShare = 0.8;
		this.blastUp = 1.2;
		this.blastRadius = -1.0;
		this.blastReach = 2.6;
		this.backReach = 0.55;
		this.minFromWall = 0.16;
		this.hitReach = 1.1;
		this.maxActiveShards = 0xa0;
		this.alongSpread = 0.35;
		this.maxDrop = 14.0;
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo,method);
		Wardraft_Audio_SoundSet.ctor(pWVar1);
		if (pWVar1 != null) {
			pWVar1.maxDistance = 90.0;
			pWVar1.volume = 1.0;
			pWVar1.volumeRandom = 0.08;
			pWVar1.pitchRandom = 0.06;
			pWVar1.minDistance = 6.0;
			this.shatter = pWVar1;
			func_0x026009b8(&this.shatter,pWVar1);
			pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			Wardraft_Audio_SoundSet.ctor(pWVar1);
			if (pWVar1 != null) {
				pWVar1.maxDistance = 18.0;
				pWVar1.volume = 0.45;
				pWVar1.volumeRandom = 0.15;
				pWVar1.pitchRandom = 0.08;
				pWVar1.minDistance = 1.0;
				this.tinkle = pWVar1;
				func_0x026009b8(&this.tinkle,pWVar1);
				this.maxShattersAtOnce = 3;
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
		ThrowNullReferenceException();
	}
}

