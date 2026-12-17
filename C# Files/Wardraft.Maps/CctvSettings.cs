// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
[CreateAssetMenu(menuName = "WARDRAFT/CCTV Settings", fileName = "CctvSettings")]
public class CctvSettings : ScriptableObject // TypeDefIndex: 575
{
	// Fields
	[Header("Repair (data-driven: game modes may override)")]
	public CctvRepairMode repairMode; // 0x18
	[Tooltip("Auto mode: a broken camera works again this long after it broke (s). 2B polish: 60 (was 30).")]
	public float repairSeconds; // 0x1C
	[Header("Feeds (only rendered while the local player is inside a CCTV room)")]
	public int width; // 0x20
	[Header("Feeds (only rendered while the local player is inside a CCTV room)")]
	public int height; // 0x24
	[Tooltip("Frames per second per camera. The cameras are staggered: at most one renders per frame.")]
	public float fps; // 0x28
	[Tooltip("Device-tuned 2026-11-11: 40 m = the yard, not the forest wall beyond the fence (thousands of tree draws per render).")]
	public float farClip; // 0x2C
	public float fieldOfView; // 0x30
	[Header("Red light")]
	public float blinkPeriod; // 0x34
	[Range(0.05, 0.95)]
	public float blinkDuty; // 0x38
	[Tooltip("How fast the shared clock is followed (1/s): smooths the network time's steps, never drifts.")]
	[Header("Panning (pole cameras; angle from the shared network clock)")]
	public float clockFollow; // 0x3C
	[Tooltip("The camera breaking (3D, only heard nearby).")]
	[Header("Break")]
	public SoundSet breakSound; // 0x40
	[Tooltip("Short electrical sizzle loop after the break.")]
	public AudioClip sizzleLoop; // 0x48
	[Range(0, 1)]
	public float sizzleVolume; // 0x50
	public float sizzleSeconds; // 0x54
	public float sizzleMaxDistance; // 0x58
	[Tooltip("Sparks: a big burst at the break, then small bursts every few seconds for this long (s).")]
	public float sparkSeconds; // 0x5C
	[Tooltip("Size of the big spark burst at the break (particles).")]
	public int breakSparks; // 0x60
	[Tooltip("While broken: a small random spark burst every this many seconds (min, max), the whole time it is broken.")]
	public Vector2 sparkInterval; // 0x64
	[Tooltip("While broken: a light smoke wisp from the open housing (particles per second; 0 = none).")]
	public float smokeRate; // 0x6C
	[Tooltip("The hanging front half swings out and settles in about this long (s).")]
	public float swingSeconds; // 0x70
	private static CctvSettings cached; // 0x0
	public static CctvSettings Override; // 0x8

	// Properties
	public static CctvSettings Active { get; }

	// Methods

	public static CctvSettings get_Active()
	{
		bool bVar1;
		Wardraft_Maps_CctvSettings_StaticFields *pWVar2;
		Wardraft_Maps_CctvSettings_o *pWVar3;

		pWVar3 = Wardraft_Maps_CctvSettings.Override;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar2 = (Wardraft_Maps_CctvSettings_StaticFields *) &Wardraft_Maps_CctvSettings.Override;
		}
		else {
			pWVar3 = Wardraft_Maps_CctvSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (bVar1) {
				pWVar3 =  UnityEngine_Resources.Load<object>("CctvSettings", Method_UnityEngine_Resources_Load<CctvSettings>__);
				Wardraft_Maps_CctvSettings.cached = pWVar3;
				func_0x026009b8(Wardraft_Maps_CctvSettings_TypeInfo.static_fields,pWVar3);
			}
			pWVar3 = Wardraft_Maps_CctvSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (bVar1) {
				pWVar3 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<CctvSettings>__);
				Wardraft_Maps_CctvSettings.cached = pWVar3;
				func_0x026009b8(Wardraft_Maps_CctvSettings_TypeInfo.static_fields,pWVar3);
			}
			pWVar2 = Wardraft_Maps_CctvSettings_TypeInfo.static_fields;
		}
		return pWVar2.cached;
	}

	public void .ctor()
	{
		Wardraft_Audio_SoundSet_o *__this_00;
		MethodInfo *extraout_x1;

		this.repairSeconds = 60.0;
		this.width = 0x100;
		this.height = 0xc0;
		this.fieldOfView = 68.0;
		this.blinkPeriod = 1.4;
		this.fps = 8.0;
		this.farClip = 40.0;
		this.blinkDuty = 0.3;
		this.clockFollow = 2.0;
		__this_00 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo,method);
		Wardraft_Audio_SoundSet.ctor(__this_00);
		if (__this_00 != null) {
			__this_00.maxDistance = 16.0;
			__this_00.volume = 0.75;
			__this_00.volumeRandom = 0.1;
			__this_00.pitchRandom = 0.06;
			__this_00.minDistance = 1.5;
			this.breakSound = __this_00;
			func_0x026009b8(&this.breakSound,__this_00);
			(this.sparkInterval).y = 4.5;
			this.sizzleMaxDistance = 9.0;
			this.sparkSeconds = 3.5;
			this.sizzleVolume = 0.32;
			this.sizzleSeconds = 4.0;
			this.breakSparks = 0x3c;
			(this.sparkInterval).x = 1.2;
			this.smokeRate = 4.0;
			this.swingSeconds = 2.2;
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
		ThrowNullReferenceException();
	}
}

