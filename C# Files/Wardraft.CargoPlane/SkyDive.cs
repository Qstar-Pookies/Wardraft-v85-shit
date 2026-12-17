// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct SkyDive.Sample // TypeDefIndex: 324
{
	// Fields
	public float t; // 0x0
	public Vector3 planeFrame; // 0x4
	public Vector3 throughAir; // 0x10
	public Vector3 streaks; // 0x1C
}

// Namespace: Wardraft.CargoPlane
[DefaultExecutionOrder(-3)]
public sealed class SkyDive : MonoBehaviour // TypeDefIndex: 325
{
	// Fields
	[CompilerGenerated]
	private static SkyDive <Main>k__BackingField; // 0x0
	[Header("Outside of the plane (builder)")]
	public GameObject exteriorLod0; // 0x20
	public GameObject exteriorLod1; // 0x28
	public Transform[] props; // 0x30
	public float lod1Distance; // 0x38
	[Tooltip("Diving farther than this from the plane: the cabin interior (a dark dot in the open tail) is not drawn.")]
	public float interiorCullDistance; // 0x3C
	[Tooltip("Groups kept visible while diving (the moving ramp / door, the view, the outside, the clouds).")]
	public Transform[] keepVisible; // 0x40
	[Header("Clouds (builder)")]
	public MeshRenderer[] cloudSheets; // 0x48
	public Color fogColor; // 0x50
	[Tooltip("Cloud fog density (1/m) deep inside the layer.")]
	public float fogMax; // 0x60
	[Header("Fall")]
	public float gravity; // 0x64
	[Tooltip("Terminal speed (m/s, belly to earth).")]
	public float terminalSpeed; // 0x68
	[Tooltip("(2026-11-15) Clear freefall before the fade to black starts (was 10 s, then 7.5 s; features_1125 made it 10 s for its auto-upright; fixes_1125d removed that feature: 7.5 s again).")]
	public float freefallSeconds; // 0x6C
	[Tooltip("Smooth fade straight to black after the freefall.")]
	public float fadeSeconds; // 0x70
	[Tooltip("The cloud layer's top sits where a fall from the ramp would be after this many seconds: well past the fade (freefall + fade + margin), so a jumper never reaches it.")]
	public float cloudTopSeconds; // 0x74
	[Tooltip("Thickness of the stacked cloud sheets (m).")]
	public float cloudLayerThickness; // 0x78
	[Tooltip("Prop rotation shown (rev/s; slow enough not to strobe at 90 Hz).")]
	public float propRevsPerSecond; // 0x7C
	[Header("Sound")]
	public AudioClip windLoop; // 0x80
	[Header("Sound")]
	public AudioClip flapLoop; // 0x88
	[Header("Sound")]
	public AudioClip engineLoop; // 0x90
	[Range(0, 1)]
	public float windMax; // 0x98
	[Range(0, 1)]
	public float flapMax; // 0x9C
	[Range(0, 1)]
	public float engineVolume; // 0xA0
	public Transform engineAt; // 0xA8
	private static readonly int JumpFogId; // 0x8
	private static readonly int JumpFogColorId; // 0xC
	[CompilerGenerated]
	private bool <Active>k__BackingField; // 0xB0
	[CompilerGenerated]
	private bool <BlackReached>k__BackingField; // 0xB1
	private readonly List<Renderer> interior; // 0xB8
	private readonly List<Behaviour> interiorBehaviours; // 0xC0
	private float[] sheetY; // 0xC8
	private Vector3 vel; // 0xD0
	private float startedAt; // 0xDC
	private float cloudTop; // 0xE0
	private float cloudBottom; // 0xE4
	private float flightSpeed; // 0xE8
	private float fadeStartedAt; // 0xEC
	private bool fading; // 0xF0
	private bool prewarmed; // 0xF1
	private int prewarmFrame; // 0xF4
	private AudioSource wind; // 0xF8
	private AudioSource flap; // 0x100
	private AudioSource engine; // 0x108
	private AudioLowPassFilter windLp; // 0x110
	private AudioLowPassFilter flapLp; // 0x118
	private Player loco; // 0x120
	private const float RampLipY = -0.8;
	private bool interiorHidden; // 0x128
	private float currentFog; // 0x12C
	public static readonly List<SkyDive.Sample> Samples; // 0x10
	private float nextSample; // 0x130
	public const float WindSpatial = 0.55;
	public const float WindAhead = 2.5;
	private static readonly int StreakOffsetId; // 0x18
	private static readonly int StreakVelId; // 0x1C
	private static readonly int StreakEyeId; // 0x20
	private MeshRenderer streaks; // 0x138
	private Vector3 airTravel; // 0x140
	private float streakAlpha; // 0x14C
	private const int StreakCount = 220;
	[CompilerGenerated]
	private Vector3 <StreakVelocity>k__BackingField; // 0x150
	public static bool ShowStreaks; // 0x24
	[CompilerGenerated]
	private static int <LocalDiveStartMs>k__BackingField; // 0x28
	[CompilerGenerated]
	private static Vector3 <LocalDiveVelocity>k__BackingField; // 0x2C

	// Properties
	public static SkyDive Main { get; set; }
	public bool Active { get; set; }
	public bool BlackReached { get; set; }
	public float Elapsed { get; }
	public float WindVolume { get; }
	public float WindTime { get; }
	public float WindPitch { get; }
	public MeshRenderer Streaks { get; }
	public Vector3 StreakVelocity { get; set; }
	public static int LocalDiveStartMs { get; set; }
	public static Vector3 LocalDiveVelocity { get; set; }
	public float FlightSpeedNow { get; }

	// Methods

	[CompilerGenerated]
	public static SkyDive get_Main()
	{
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Main(SkyDive value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_SkyDive_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
		}
		Wardraft_CargoPlane_SkyDive._Main_k__BackingField = value;
		pWVar4 = Wardraft_CargoPlane_SkyDive_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public bool get_Active()
	{
		return this._Active_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Active(bool value)
	{
		this._Active_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_BlackReached()
	{
		return this._BlackReached_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BlackReached(bool value)
	{
		this._BlackReached_k__BackingField = value;
		return;
	}

	public float get_Elapsed()
	{
		float fVar1;

		if (this._Active_k__BackingField == false) {
			fVar1 = 0.0;
		}
		else {
			fVar1 = UnityEngine_Time.get_time();
			fVar1 = fVar1 - this.startedAt;
		}
		return fVar1;
	}

	public float get_WindVolume()
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar3;

		x = this.wind;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = this.wind;
			if (pUVar2 != null) {
				if (pcRam0000000005e19758 == (code *)0x0) {
					pcRam0000000005e19758 = (code *)func_0x026009d0(&UNK_0117fd56 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				fVar3 = (float)(*pcRam0000000005e19758)(pUVar2);
				return fVar3;
			}
			ThrowNullReferenceException();
		}
		return 0.0;
	}

	public float get_WindTime()
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar3;

		x = this.wind;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return 0.0;
		}
		if (this.wind != null) {
			bVar1 = UnityEngine_AudioSource.get_isPlaying(this.wind);
			if (!bVar1) {
				return 0.0;
			}
			pUVar2 = this.wind;
			if (pUVar2 != null) {
				if (pcRam0000000005e19768 == (code *)0x0) {
					pcRam0000000005e19768 = (code *)func_0x026009d0(&UNK_011678a3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				fVar3 = (float)(*pcRam0000000005e19768)(pUVar2);
				return fVar3;
			}
		}
		ThrowNullReferenceException();
	}

	public float get_WindPitch()
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar3;

		x = this.wind;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = this.wind;
			if (pUVar2 != null) {
				if (pcRam0000000005e19718 == (code *)0x0) {
					pcRam0000000005e19718 = (code *)func_0x026009d0(&UNK_0118d160 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				fVar3 = (float)(*pcRam0000000005e19718)(pUVar2);
				return fVar3;
			}
			ThrowNullReferenceException();
		}
		return 1.0;
	}

	private void OnEnable()
	{
		int iVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_24;

		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
		}
		Wardraft_CargoPlane_SkyDive._Main_k__BackingField = this;
		func_0x026009b8(Wardraft_CargoPlane_SkyDive_TypeInfo.static_fields,this);
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_SkyDive.JumpFogId,0.0);
		fStack_30 = (this.fogColor).r;
		fStack_2c = (this.fogColor).g;
		fStack_28 = (this.fogColor).b;
		fStack_24 = (this.fogColor).a;
		iVar1 = Wardraft_CargoPlane_SkyDive.JumpFogColorId;
		if (pcRam0000000005e1a3b8 == (code *)0x0) {
			pcRam0000000005e1a3b8 = (code *)func_0x026009d0(&UNK_0116c98e /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */,0);
		}
		(*pcRam0000000005e1a3b8)(iVar1,&fStack_30);
		return;
	}

	private void OnDisable()
	{
		Wardraft_CargoPlane_SkyDive_c *method_00;
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		Wardraft_CargoPlane_SkyDive_o *x;

		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,this);
		if (bVar1) {
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_SkyDive._Main_k__BackingField = 0x0;
			func_0x026009b8(Wardraft_CargoPlane_SkyDive_TypeInfo.static_fields,0);
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = Wardraft_CargoPlane_SkyDive_TypeInfo;
		Wardraft_CargoPlane_SkyDive._LocalDiveStartMs_k__BackingField = 0;
		Wardraft_CargoPlane_SkyDive.EndBodyFrame(method_00);
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_SkyDive.JumpFogId,0.0);
		method_01 = extraout_x1_03;
		if ((Wardraft_CargoPlane_PlaneFlight_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_01 = extraout_x1_04;
		}
		Wardraft_CargoPlane_PlaneFlight.HideView = false;
		Wardraft_CargoPlane_SkyDive.StopCues(this,method_01);
		if (this._Active_k__BackingField != false) {
			this._Active_k__BackingField = false;
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = false;
			return;
		}
		return;
	}

	private void Start()
	{
		bool bVar1;
		System_Single_array *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar3;
		ulong uVar4;
		ulong uVar5;
		uint uVar6;
		UnityEngine_Object_o *pUVar7;
		System_Single_array **ppSVar8;
		UnityEngine_MeshRenderer_array *pUVar9;
		float fVar10;
		float fVar11;
		float fVar12;

		Wardraft_CargoPlane_SkyDive.CollectInterior(this,method);
		Wardraft_CargoPlane_SkyDive.BuildAudio(this,method_00);
		method_01 = extraout_x1_00;
		fVar10 = this.freefallSeconds + this.fadeSeconds + 1.5;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar11 = this.cloudTopSeconds;
		if (this.cloudTopSeconds <= fVar10) {
			fVar11 = fVar10;
		}
		fVar10 = (pUVar3.zeroVector).y;
		fVar12 = (pUVar3.zeroVector).z;
		(this.vel).x = (pUVar3.zeroVector).x;
		(this.vel).y = fVar10;
		(this.vel).z = fVar12;
		fVar11 = Wardraft_CargoPlane_SkyDive.PredictDrop(this,fVar11,method_01);
		fVar10 = this.cloudLayerThickness;
		if (fVar10 <= 20.0) {
			fVar10 = 20.0;
		}
		this.cloudTop = -0.8 - fVar11;
		this.cloudBottom = (-0.8 - fVar11) - fVar10;
		if (this.cloudSheets == null) {
			uVar6 = 0;
		}
		else {
			uVar6 = (uint)this.cloudSheets.Length;
		}
		pSVar2 = func_0x02600adc(float___TypeInfo,uVar6);
		ppSVar8 = &this.sheetY;
		*ppSVar8 = pSVar2;
		func_0x026009b8(ppSVar8,pSVar2);
		if (0 < (int)uVar6) {
			pSVar2 = *ppSVar8;
			uVar4 = 0;
			do {
				fVar11 = 0.0;
				if (uVar6 != 1) {
					fVar11 = (float)(int)uVar4 / (float)(int)(uVar6 - 1);
				}
				fVar10 = fVar11;
				if (1.0 < fVar11) {
					fVar10 = 1.0;
				}
				if (fVar11 < 0.0) {
					fVar10 = 0.0;
				}
				if (pSVar2 == null) goto LAB_026d7a54;
				pSVar2[uVar4] = this.cloudTop + (this.cloudBottom - this.cloudTop) * fVar10;
				uVar4 = uVar4 + 1;
			} while (uVar6 != uVar4);
		}
		pUVar7 = this.exteriorLod0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar1) {
			if (this.exteriorLod0 == null) goto LAB_026d7a54;
			UnityEngine_GameObject.SetActive(this.exteriorLod0,true);
		}
		pUVar7 = this.exteriorLod1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar1) {
			if (this.exteriorLod1 == null) {
		LAB_026d7a54:
				ThrowNullReferenceException();
			}
			UnityEngine_GameObject.SetActive(this.exteriorLod1,false);
		}
		pUVar9 = this.cloudSheets;
		if ((pUVar9 != null) && (0 < (int)pUVar9.Length)) {
			uVar4 = 0;
			uVar5 = pUVar9.Length & 0xffffffff;
			do {
				pUVar7 = pUVar9[uVar4];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar1) {
					bVar1 = UnityEngine_Renderer.get_enabled(pUVar7);
					if (!bVar1) {
						UnityEngine_Renderer.set_enabled(pUVar7,true);
					}
				}
				uVar6 = (uint)pUVar9.Length;
				uVar5 = (ulong)uVar6;
				uVar4 = uVar4 + 1;
			} while ((long)uVar4 < (long)(int)uVar6);
		}
		return;
	}

	private bool FoggedAt(float distance)
	{
		bool bVar1;
		float fVar2;

		if (this._Active_k__BackingField == false) {
			bVar1 = false;
		}
		else {
			fVar2 = (float)func_0x05699b80(-this.currentFog * distance);
			bVar1 = 0.995 <= 1.0 - fVar2;
		}
		return bVar1;
	}

	private void CollectInterior()
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		System_Object_array *pSVar4;
		UnityEngine_Transform_o *t;
		UnityEngine_Behaviour_o *item;
		MethodInfo *pMVar5;
		System_Collections_Generic_List_Renderer__o *pSVar6;
		ulong uVar7;
		UnityEngine_Renderer_array *pUVar8;
		System_Collections_Generic_List_Behaviour__o *pSVar9;
		UnityEngine_Behaviour_array *pUVar10;
		UnityEngine_Object_o *x;
		ulong uVar11;

		pSVar6 = this.interior;
		if (pSVar6 != null) {
			iVar1 = pSVar6._size;
			pSVar6._size = 0;
			pSVar6._version = pSVar6._version + 1;
			if (0 < iVar1) {
				System_Array.Clear(pSVar6._items,0,iVar1);
			}
			pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
			if (pSVar4 != null) {
				if (0 < (int)pSVar4.Length) {
					uVar11 = 0;
					uVar7 = pSVar4.Length & 0xffffffff;
					do {
						if (uVar7 <= uVar11) goto LAB_026d7d08;
						x = pSVar4[uVar11];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar5 = 0x0;
						bVar3 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar3) {
							if (x == null) goto LAB_026d7d04;
							t = UnityEngine_Component.get_transform(x);
							bVar3 = Wardraft_CargoPlane_SkyDive.Kept(this,t,pMVar5);
							pMVar5 = Method_System_Collections_Generic_List<Renderer>_Add__;
							if (!bVar3) {
								pSVar6 = this.interior;
								if (pSVar6 == null) goto LAB_026d7d04;
								pUVar8 = pSVar6._items;
								pSVar6._version = pSVar6._version + 1;
								if (pUVar8 == null) goto LAB_026d7d04;
								uVar2 = pSVar6._size;
								if (uVar2 < (uint)pUVar8.Length) {
									pSVar6._size = uVar2 + 1;
									pUVar8[(int)uVar2] = x;
									func_0x026009b8(pUVar8.m_Items + (int)uVar2,x);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar6,x, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
						uVar2 = (uint)pSVar4.Length;
						uVar7 = (ulong)uVar2;
						uVar11 = uVar11 + 1;
					} while ((long)uVar11 < (long)(int)uVar2);
				}
				pSVar9 = this.interiorBehaviours;
				if (pSVar9 != null) {
					iVar1 = pSVar9._size;
					pSVar9._size = 0;
					pSVar9._version = pSVar9._version + 1;
					if (0 < iVar1) {
						System_Array.Clear(pSVar9._items,0,iVar1);
					}
					pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentsInChildren<PlaneMirror>__);
					if (pSVar4 != null) {
						if (0 < (int)pSVar4.Length) {
							uVar11 = 0;
							uVar7 = pSVar4.Length & 0xffffffff;
							do {
								pMVar5 = Method_System_Collections_Generic_List<Behaviour>_Add__;
								if (uVar7 <= uVar11) {
		LAB_026d7d08:
									ThrowIndexOutOfRangeException();
								}
								pSVar9 = this.interiorBehaviours;
								if (pSVar9 == null) goto LAB_026d7d04;
								item = pSVar4[uVar11];
								pUVar10 = pSVar9._items;
								pSVar9._version = pSVar9._version + 1;
								if (pUVar10 == null) goto LAB_026d7d04;
								uVar2 = pSVar9._size;
								if (uVar2 < (uint)pUVar10.Length) {
									pSVar9._size = uVar2 + 1;
									pUVar10[(int)uVar2] = item;
									func_0x026009b8(pUVar10.m_Items + (int)uVar2);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar9,item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
								}
								uVar2 = (uint)pSVar4.Length;
								uVar7 = (ulong)uVar2;
								uVar11 = uVar11 + 1;
							} while ((long)uVar11 < (long)(int)uVar2);
						}
						return;
					}
				}
			}
		}
		LAB_026d7d04:
		ThrowNullReferenceException();
	}

	private bool Kept(Transform t)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		ulong uVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Transform_array *pUVar6;
		UnityEngine_MeshRenderer_array *pUVar7;
		ulong uVar8;

		pUVar5 = this.exteriorLod0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar2) {
			if ((this.exteriorLod0 == null) || (pUVar3 = UnityEngine_GameObject.get_transform(this.exteriorLod0), t == null)) goto LAB_026d82f0;
			bVar2 = UnityEngine_Transform.IsChildOf(t,pUVar3);
			if (!bVar2) goto LAB_026d817c;
		LAB_026d81cc:
			bVar2 = true;
		}
		else {
		LAB_026d817c:
			pUVar5 = this.exteriorLod1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				if ((this.exteriorLod1 == null) || (pUVar3 = UnityEngine_GameObject.get_transform(this.exteriorLod1), t == null)) {
		LAB_026d82f0:
					ThrowNullReferenceException();
				}
				bVar2 = UnityEngine_Transform.IsChildOf(t,pUVar3);
				if (bVar2) goto LAB_026d81cc;
			}
			pUVar7 = this.cloudSheets;
			if ((pUVar7 != null) && (0 < (int)pUVar7.Length)) {
				uVar8 = 0;
				uVar4 = pUVar7.Length & 0xffffffff;
				do {
					if (uVar4 <= uVar8) goto LAB_026d82ec;
					pUVar5 = pUVar7[uVar8];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
					if (bVar2) {
						if ((pUVar5 == null) || (pUVar3 = UnityEngine_Component.get_transform(pUVar5), t == null)) goto LAB_026d82f0;
						bVar2 = UnityEngine_Transform.IsChildOf(t,pUVar3);
						if (bVar2) goto LAB_026d81cc;
					}
					uVar1 = (uint)pUVar7.Length;
					uVar4 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			pUVar6 = this.keepVisible;
			if ((pUVar6 != null) && (0 < (int)pUVar6.Length)) {
				uVar8 = 0;
				uVar4 = pUVar6.Length & 0xffffffff;
				do {
					if (uVar4 <= uVar8) {
		LAB_026d82ec:
						ThrowIndexOutOfRangeException();
					}
					pUVar3 = pUVar6[uVar8];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
					if (bVar2) {
						if (t == null) goto LAB_026d82f0;
						bVar2 = UnityEngine_Transform.IsChildOf(t,pUVar3);
						if (bVar2) goto LAB_026d81cc;
					}
					uVar1 = (uint)pUVar6.Length;
					uVar4 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			bVar2 = false;
		}
		return bVar2;
	}

	private AudioSource Source(string name, AudioClip clip, float spatial, Transform at)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_AudioSource_o *__this_02;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(clip,null);
		if (!bVar1) {
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (__this_00 != null) {
				__this_01 = UnityEngine_GameObject.get_transform(__this_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(at,null);
				if (!bVar1) {
					at = UnityEngine_Component.get_transform(this);
				}
				if (__this_01 != null) {
					UnityEngine_Transform.SetParent(__this_01,at,false);
					__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
					if (__this_02 != null) {
						UnityEngine_AudioSource.set_clip(__this_02,clip);
						UnityEngine_AudioSource.set_loop(__this_02,true);
						UnityEngine_AudioSource.set_playOnAwake(__this_02,false);
						UnityEngine_AudioSource.set_dopplerLevel(__this_02,0.0);
						UnityEngine_AudioSource.set_spatialBlend(__this_02,spatial);
						UnityEngine_AudioSource.set_volume(__this_02,0.0);
						UnityEngine_AudioSource.set_priority(__this_02,0x14);
						if (0.0 < spatial) {
							UnityEngine_AudioSource.set_rolloffMode(__this_02,0);
							UnityEngine_AudioSource.set_minDistance(__this_02,14.0);
							UnityEngine_AudioSource.set_maxDistance(__this_02,900.0);
							UnityEngine_AudioSource.set_spread(__this_02,90.0);
						}
						if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Audio_AudioMix.Route(__this_02,6);
						if (clip != null) {
							iVar2 = UnityEngine_AudioClip.get_loadState(clip);
							if (iVar2 == 2) {
								return __this_02;
							}
							UnityEngine_AudioClip.LoadAudioData(clip);
							return __this_02;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return 0x0;
	}

	private void BuildAudio()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_AudioSource_o **ppUVar4;
		UnityEngine_AudioSource_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		UnityEngine_Object_o *pUVar6;

		ppUVar4 = &this.wind;
		pUVar6 = *ppUVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar3) {
			pUVar5 = Wardraft_CargoPlane_SkyDive.Source(this,"DiveWind",this.windLoop,0.0, 0x0,in_x4);
			this.wind = pUVar5;
		}
		else {
			pUVar6 = this.flap;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
			if (bVar3) {
				ppUVar4 = &this.flap;
				pUVar5 = Wardraft_CargoPlane_SkyDive.Source(this,"DiveFlap",this.flapLoop,0.0, 0x0,in_x4);
				this.flap = pUVar5;
			}
			else {
				pUVar6 = this.engine;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
				if (!bVar3) {
					return;
				}
				ppUVar4 = &this.engine;
				pUVar5 = Wardraft_CargoPlane_SkyDive.Source(this,"DiveEngines",this.engineLoop,1.0,this.engineAt,in_x4);
				this.engine = pUVar5;
			}
		}
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void ShowOutside(bool on)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Object_o *pUVar3;

		pUVar3 = this.exteriorLod0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this.exteriorLod0 == null) goto LAB_026d865c;
			bVar1 = UnityEngine_GameObject.get_activeSelf(this.exteriorLod0);
			if (bVar1 != on) {
				if (this.exteriorLod0 == null) goto LAB_026d865c;
				UnityEngine_GameObject.SetActive(this.exteriorLod0,on);
			}
		}
		pUVar3 = this.exteriorLod1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (!bVar1) {
			return;
		}
		if (this.exteriorLod1 != null) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(this.exteriorLod1);
			if (!bVar1) {
				return;
			}
			pUVar2 = this.exteriorLod1;
			if (pUVar2 != null) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar2,0);
				return;
			}
		}
		LAB_026d865c:
		ThrowNullReferenceException();
	}

	private void SetSheets(bool on)
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Object_o *x;
		UnityEngine_MeshRenderer_array *pUVar4;
		ulong uVar5;

		pUVar4 = this.cloudSheets;
		if ((pUVar4 != null) && (0 < (int)pUVar4.Length)) {
			uVar5 = 0;
			uVar3 = pUVar4.Length & 0xffffffff;
			do {
				x = pUVar4[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					bVar2 = UnityEngine_Renderer.get_enabled(x);
					if (bVar2 != on) {
						UnityEngine_Renderer.set_enabled(x,on);
					}
				}
				uVar1 = (uint)pUVar4.Length;
				uVar3 = (ulong)uVar1;
				uVar5 = uVar5 + 1;
			} while ((long)uVar5 < (long)(int)uVar1);
		}
		return;
	}

	private void ShowInterior(bool on)
	{
		bool bVar1;
		System_Collections_Generic_List_Renderer__o *__this_00;
		UnityEngine_Object_o *pUVar2;
		System_Collections_Generic_List_Behaviour__o *__this_01;
		int iVar3;

		__this_00 = this.interior;
		if (__this_00 != null) {
			iVar3 = 0;
			do {
				if (__this_00._size <= iVar3) {
					__this_01 = this.interiorBehaviours;
					if (__this_01 != null) {
						iVar3 = 0;
						goto LAB_026d8780;
					}
					break;
				}
				pUVar2 =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar3,  Method_System_Collections_Generic_List<Renderer>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					if (pUVar2 == null) break;
					bVar1 = UnityEngine_Renderer.get_forceRenderingOff(pUVar2);
					if (bVar1 == on) {
						UnityEngine_Renderer.set_forceRenderingOff(pUVar2,!on);
					}
				}
				__this_00 = this.interior;
				iVar3 = iVar3 + 1;
			} while (__this_00 != null);
		}
		goto LAB_026d87e4;
		LAB_026d8780:
		do {
			if (__this_01._size <= iVar3) {
				return;
			}
			pUVar2 =  System_Collections_Generic_List<object>.get_Item(__this_01,iVar3,  Method_System_Collections_Generic_List<Behaviour>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (pUVar2 == null) break;
				UnityEngine_Behaviour.set_enabled(pUVar2,on);
			}
			__this_01 = this.interiorBehaviours;
			iVar3 = iVar3 + 1;
		} while (__this_01 != null);
		LAB_026d87e4:
		ThrowNullReferenceException();
	}

	private void Prewarm()
	{
		uint uVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		UnityEngine_Camera_o *other;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Camera_o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_MeshRenderer_array *pUVar5;
		UnityEngine_Object_o *pUVar6;
		long lVar7;
		ulong uVar8;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		undefined8 uStack_70;
		Wardraft_CargoPlane_SkyDive_o **ppWStack_68;
		UnityEngine_GameObject_o **ppUStack_60;
		UnityEngine_RenderTexture_o **ppUStack_58;
		UnityEngine_GameObject_o *pUStack_50;
		UnityEngine_RenderTexture_o *pUStack_48;
		Wardraft_CargoPlane_SkyDive_o *pWStack_38;

		pWStack_38 = this;
		this.prewarmed = true;
		other = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(other,null);
		if (!bVar3) {
			ppWStack_68 = &pWStack_38;
			ppUStack_60 = &pUStack_50;
			ppUStack_58 = &pUStack_48;
			pUStack_50 = 0x0;
			pUStack_48 = 0x0;
			uStack_70 = 0;
			pUStack_48 = UnityEngine_RenderTexture.GetTemporary(0x40,0x40,0x18);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"[SkyDivePrewarm]");
			pUStack_50 = __this_00;
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
			UnityEngine_Behaviour.set_enabled(__this_01,false);
			UnityEngine_Camera.CopyFrom(__this_01,other);
			UnityEngine_Camera.set_stereoTargetEye(__this_01,0);
			UnityEngine_Camera.set_targetTexture(__this_01,pUStack_48);
			pUVar4 = UnityEngine_Component.get_transform(__this_01);
			forward.z = 90.0;
			forward.x = -40.0;
			forward.y = -40.0;
			rotation = UnityEngine_Quaternion.LookRotation(forward);
			position.z = -90.0;
			position.x = 40.0;
			position.y = 30.0;
			UnityEngine_Transform.SetPositionAndRotation(pUVar4,position,rotation);
			pUVar6 = pWStack_38.exteriorLod0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar3) {
				UnityEngine_GameObject.SetActive(pWStack_38.exteriorLod0,true);
			}
			pUVar6 = pWStack_38.exteriorLod1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar3) {
				UnityEngine_GameObject.SetActive(pWStack_38.exteriorLod1,true);
			}
			pUVar5 = pWStack_38.cloudSheets;
			if (pUVar5 != null) {
				lVar7 = 4;
				while( true ) {
					uVar1 = (uint)pUVar5.Length;
					uVar8 = lVar7 - 4;
					if ((long)(int)uVar1 <= (long)uVar8) break;
					pUVar6 = pUVar5[lVar7 + -4];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
					if (bVar3) {
						pUVar5 = pWStack_38.cloudSheets;
						UnityEngine_Renderer.set_enabled(pUVar5[lVar7 + -4],true);
						pUVar5 = pWStack_38.cloudSheets;
						pUVar4 = UnityEngine_Component.get_transform(pUVar5[lVar7 + -4]);
						auVar2._4_8_ = 0;
						auVar2._0_4_ = -10.0 - (float)((int)lVar7 + -4);
						UnityEngine_Transform.set_position(pUVar4,(UnityEngine_Vector3_o)(auVar2 << 0x20));
					}
					lVar7 = lVar7 + 1;
					pUVar5 = pWStack_38.cloudSheets;
				}
			}
			UnityEngine_Camera.Render(__this_01);
			func_0x0228e8e0(&uStack_70);
		}
		return;
	}

	public bool Begin(Vector3 initialVelocity)
	{
		float fVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_CargoPlane_PlaneFlight_o *__this_00;
		Wardraft_CargoPlane_SkyDive_c *pWVar5;
		UnityEngine_AudioClip_o *__this_01;
		System_Object_array *args;
		Il2CppObject *pIVar6;
		long lVar7;
		System_String_o *message;
		undefined8 uVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		Wardraft_CargoPlane_SkyDive_StaticFields *pWVar9;
		System_Collections_Generic_List_SkyDive_Sample__o *pSVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		GorillaLocomotion_Player_o *pGVar12;
		UnityEngine_Object_o *pUVar13;
		UnityEngine_AudioSource_o *__this_02;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fStack_70;
		float fStack_6c;
		float fStack_68;
		float fStack_60;
		float fStack_5c;
		float fStack_58;
		float fStack_54;
		float fStack_48;
		float fStack_44;

		fVar18 = initialVelocity.z;
		fVar16 = initialVelocity.y;
		fVar14 = initialVelocity.x;
		this.loco = GorillaLocomotion_Player._instance;
		func_0x026009b8(&this.loco);
		pGVar12 = this.loco;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pGVar12,null);
		if ((bVar2) || (this._Active_k__BackingField != false)) {
			return false;
		}
		if (this.prewarmed == false) {
			Wardraft_CargoPlane_SkyDive.Prewarm(this,method_00);
		}
		__this_00 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlaneFlight>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			if (__this_00 == null) goto LAB_026d9454;
			fVar15 = Wardraft_CargoPlane_PlaneFlight.get_Speed(__this_00);
		}
		else {
			fVar15 = 70.0;
		}
		this.flightSpeed = fVar15;
		(this.vel).x = fVar14;
		(this.vel).y = fVar16;
		(this.vel).z = fVar18;
		fVar15 = UnityEngine_Time.get_time();
		iVar4 = 1;
		this.startedAt = fVar15;
		this._Active_k__BackingField = true;
		iVar3 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
		if (iVar3 != 0) {
			iVar4 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_CargoPlane_SkyDive_TypeInfo;
		Wardraft_CargoPlane_SkyDive._LocalDiveStartMs_k__BackingField = iVar4;
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar5 = Wardraft_CargoPlane_SkyDive_TypeInfo;
		}
		pWVar9 = pWVar5.static_fields;
		(pWVar9._LocalDiveVelocity_k__BackingField).x = fVar14;
		(pWVar9._LocalDiveVelocity_k__BackingField).y = fVar16;
		(pWVar9._LocalDiveVelocity_k__BackingField).z = fVar18;
		this._BlackReached_k__BackingField = false;
		this.fading = false;
		this.interiorHidden = false;
		this.currentFog = 0.0;
		pGVar12 = this.loco;
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar12,true);
		Wardraft_CargoPlane_SkyDive.HandGrabberBlock(true,method_01);
		UnityEngine_Shader.SetGlobalColor(Wardraft_CargoPlane_SkyDive.JumpFogColorId,this.fogColor);
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_SkyDive.JumpFogId,0.0);
		pUVar13 = this.wind;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar2) {
			if (this.wind == null) goto LAB_026d9454;
			UnityEngine_AudioSource.set_volume(this.wind,0.3);
			if (this.wind == null) goto LAB_026d9454;
			UnityEngine_AudioSource.set_spatialBlend(this.wind,0.55);
			if (this.wind == null) goto LAB_026d9454;
			UnityEngine_AudioSource.set_minDistance(this.wind,8.0);
			if (this.wind == null) goto LAB_026d9454;
			UnityEngine_AudioSource.set_maxDistance(this.wind,200.0);
			if (this.wind == null) goto LAB_026d9454;
			UnityEngine_AudioSource.set_spread(this.wind,60.0);
			if (this.wind == null) goto LAB_026d9454;
			UnityEngine_AudioSource.Play(this.wind);
		}
		pUVar13 = this.flap;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar2) {
			if (this.flap == null) goto LAB_026d9454;
			UnityEngine_AudioSource.set_volume(this.flap,0.0);
			if (this.flap == null) goto LAB_026d9454;
			UnityEngine_AudioSource.Play(this.flap);
		}
		pUVar13 = this.engine;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		method_02 = extraout_x1_00;
		if (bVar2) {
			if (this.engine == null) goto LAB_026d9454;
			UnityEngine_AudioSource.set_volume(this.engine,this.engineVolume);
			__this_02 = this.engine;
			if ((__this_02 == null) || (__this_01 = UnityEngine_AudioSource.get_clip(__this_02), __this_01 == null)) goto LAB_026d9454;
			fVar15 = UnityEngine_AudioClip.get_length(__this_01);
			fVar15 = UnityEngine_Random.Range(0.0,fVar15 * 0.9);
			UnityEngine_AudioSource.set_time(__this_02,fVar15);
			if (this.engine == null) goto LAB_026d9454;
			UnityEngine_AudioSource.Play(this.engine);
			method_02 = extraout_x1_01;
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_02 = extraout_x1_02;
		}
		pSVar10 = Wardraft_CargoPlane_SkyDive.Samples;
		if (pSVar10 != null) {
			pSVar10._size = 0;
			pSVar10._version = pSVar10._version + 1;
			this.nextSample = 0.0;
			if ((Wardraft_Player_PlayerModelRig_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_02 = extraout_x1_03;
			}
			Wardraft_Player_PlayerModelRig.LocalDiving = true;
			pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar15 = (pUVar11.zeroVector).x;
			fVar1 = (pUVar11.zeroVector).y;
			fVar17 = (pUVar11.zeroVector).z;
			this.streakAlpha = 0.0;
			(this.airTravel).x = fVar15;
			(this.airTravel).y = fVar1;
			(this.airTravel).z = fVar17;
			Wardraft_CargoPlane_SkyDive.EnsureStreaks(this,method_02);
			args = func_0x02600adc(object___TypeInfo,5);
			fStack_44 = this.cloudTop;
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_44);
			if (args != null) {
				if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_026d945c:
					uVar8 = func_0x02600cac();
					FUN_02600b5c(uVar8,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar6;
					func_0x026009b8(args.m_Items,pIVar6);
					fStack_48 = this.cloudBottom;
					pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_48);
					if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026d945c;
					if (1 < (uint)args.Length) {
						args[1] = pIVar6;
						func_0x026009b8(args.m_Items + 1,pIVar6);
						fStack_54 = this.flightSpeed;
						pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_54);
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026d945c;
						if (2 < (uint)args.Length) {
							args[2] = pIVar6;
							func_0x026009b8(args.m_Items + 2,pIVar6);
							fStack_60 = fVar14;
							fStack_5c = fVar16;
							fStack_58 = fVar18;
							pIVar6 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_60);
							if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026d945c;
							if (3 < (uint)args.Length) {
								args[3] = pIVar6;
								func_0x026009b8(args.m_Items + 3,pIVar6);
								fStack_70 = fVar14 + 0.0;
								fStack_6c = fVar16 + 0.0;
								fStack_68 = fVar18 + this.flightSpeed;
								pIVar6 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_70);
								if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026d945c;
								if (4 < (uint)args.Length) {
									args[4] = pIVar6;
									func_0x026009b8(args.m_Items + 4,pIVar6);
									message = System_String.Format("[SkyDive] out of the plane: cloud layer {0:F0} .. {1:F0} m (plane frame), flight {2:F0} m/s, exit velocity {3} (plane frame) = {4} through the air.",args);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(message);
									return true;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_026d9454:
		ThrowNullReferenceException();
	}

	public MeshRenderer get_Streaks()
	{
		return this.streaks;
	}

	[CompilerGenerated]
	public Vector3 get_StreakVelocity()
	{
		return this._StreakVelocity_k__BackingField;
	}

	[CompilerGenerated]
	private void set_StreakVelocity(Vector3 value)
	{
		(this._StreakVelocity_k__BackingField).x = value.x;
		(this._StreakVelocity_k__BackingField).y = value.y;
		(this._StreakVelocity_k__BackingField).z = value.z;
		return;
	}

	private void EnsureStreaks()
	{
		UnityEngine_MeshRenderer_o **ppUVar1;
		long lVar2;
		System_Collections_Generic_IEnumerable_T__o *pSVar3;
		System_String_o *pSVar4;
		bool bVar5;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_Object_o *__this_02;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Collections_Generic_IEnumerable_T__o *collection;
		System_Int32_array *value_01;
		System_Random_o *__this_03;
		System_Collections_Generic_List_Vector3__o *__this_04;
		UnityEngine_MeshFilter_o *__this_05;
		UnityEngine_MeshRenderer_o *pUVar6;
		undefined8 *puVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		undefined8 uVar8;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		ulong uVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		long lVar11;
		ulong uVar12;
		ulong uVar13;
		ulong uVar14;
		int *piVar15;
		ulong uVar16;
		UnityEngine_Object_o *pUVar17;
		UnityEngine_ILogger_o *pUVar18;
		System_Collections_Generic_IEnumerable_T__o *pSVar19;
		long lVar20;
		UnityEngine_Vector3_array *pUVar21;
		ulong uVar22;
		undefined4 uVar23;
		double dVar24;
		double dVar25;
		double dVar26;
		undefined4 uVar27;
		float fVar28;
		UnityEngine_Vector2_o UVar29;
		UnityEngine_Bounds_o UStack_b8;
		ulong uStack_98;

		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (Wardraft_CargoPlane_SkyDive.ShowStreaks != false) {
			pUVar17 = this.streaks;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
			if (!bVar5) {
				pUVar17 =  UnityEngine_Resources.Load<object>("DiveStreaks", Method_UnityEngine_Resources_Load<Material>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar5 = UnityEngine_Object.op_Equality(pUVar17,null);
				if (bVar5) {
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 = "[SkyDive] Resources/DiveStreaks material missing: no direction streaks.";
					uVar8 = 0;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar8 = extraout_x1_02;
					}
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar18 = UnityEngine_Debug.s_Logger;
					lVar11 = *(long *)pUVar18;
					uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar13 != 0) {
						piVar15 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(UnityEngine_ILogger_c **)(piVar15 + -2) == UnityEngine_ILogger_TypeInfo) {
								puVar7 = (undefined8 *)(lVar11 + (long)(*piVar15 + 3) * 0x10 + 0x138);
								goto LAB_05439808;
							}
							uVar13 = uVar13 - 1;
							piVar15 = piVar15 + 4;
						} while (uVar13 != 0);
					}
					puVar7 = (undefined8 *)func_0x025e35b8(pUVar18,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
					(*(code *)*puVar7)(pUVar18,2,pSVar4,puVar7[1]);
					return;
				}
				__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_00,"DiveStreaks");
				if (__this_00 != null) {
					__this_01 = UnityEngine_GameObject.get_transform(__this_00);
					parent = UnityEngine_Component.get_transform(this);
					if (__this_01 != null) {
						UnityEngine_Transform.SetParent(__this_01,parent,false);
						__this_02 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
						UnityEngine_Mesh.ctor(__this_02);
						if (__this_02 != null) {
							UnityEngine_Object.set_name(__this_02,"DiveStreaks");
							value =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x370);
							if (value != null) {
								value_00 =  func_0x02600adc(UnityEngine_Vector2_.TypeInfo,(int)value.Length);
								collection =  func_0x02600adc(UnityEngine_Vector3_.TypeInfo,(int)value.Length);
								value_01 = func_0x02600adc(int___TypeInfo,0x528);
								__this_03 = func_0x02600c80(System_Random_TypeInfo);
								System_Random.ctor(__this_03,0x45e);
								if (__this_03 != null) {
									ppUVar1 = &this.streaks;
									uStack_98 = 0;
									pSVar19 = collection + 0x28;
									UVar29 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
									lVar11 = 0;
									pUVar21 = value;
									do {
										dVar24 = (double)(*(__this_03.klass.vtable)._8_NextDouble.methodPtr) (__this_03, (__this_03.klass.vtable)._8_NextDouble.method);
										dVar25 = (double)(*(__this_03.klass.vtable)._8_NextDouble.methodPtr) (__this_03, (__this_03.klass.vtable)._8_NextDouble.method);
										dVar26 = (double)(*(__this_03.klass.vtable)._8_NextDouble.methodPtr) (__this_03, (__this_03.klass.vtable)._8_NextDouble.method);
										if (collection == null) goto LAB_026d9b94;
										uVar22 = lVar11 << 2;
										uVar13 = uStack_98;
										lVar20 = 0;
										do {
											if (*(uint *)(collection + 0x18) <= uVar13) goto LAB_026d9b90;
											pSVar3 = pSVar19 + lVar20;
											*(float *)(pSVar3 + -8) = (float)dVar24;
											*(float *)(pSVar3 + -4) = (float)dVar25;
											*(float *)pSVar3 = (float)dVar26;
											if ((uint)value.Length <= uVar13) goto LAB_026d9b90;
											lVar2 = lVar20 + 0xc;
											uVar13 = uVar13 + 1;
											fVar28 = (UnityEngine_Vector3.zeroVector).z;
											*(undefined8 *)((long)&pUVar21[0].x + lVar20) = *(undefined8 *)&UnityEngine_Vector3.zeroVector;
											*(float *)((long)&pUVar21[0].z + lVar20) = fVar28;
											lVar20 = lVar2;
										} while (lVar2 != 0x30);
										if (value_00 == null) goto LAB_026d9b94;
										uVar13 = (ulong)(uint)value_00.Length;
										if (uVar13 <= uVar22) {
		LAB_026d9b90:
											ThrowIndexOutOfRangeException();
										}
										uVar14 = uVar22 | 1;
										value_00[lVar11 * 4].x = -1.0;
										value_00[lVar11 * 4].y = 0.0;
										if (uVar13 <= uVar14) goto LAB_026d9b90;
										uVar12 = uVar22 | 2;
										value_00[uVar14].x = 1.0;
										value_00[uVar14].y = 0.0;
										if (uVar13 <= uVar12) goto LAB_026d9b90;
										uVar9 = uVar22 | 3;
										value_00[uVar12] = UVar29;
										if (uVar13 <= uVar9) goto LAB_026d9b90;
										value_00[uVar9].x = -1.0;
										value_00[uVar9].y = 1.0;
										if (value_01 == null) goto LAB_026d9b94;
										uVar13 = (ulong)(uint)value_01.Length;
										uVar16 = lVar11 * 6;
										if (uVar13 <= uVar16) goto LAB_026d9b90;
										value_01[lVar11 * 6] = (int)uVar22;
										if (uVar13 <= (uVar16 | 1)) goto LAB_026d9b90;
										value_01[uVar16 | 1] = (int)uVar14;
										if (uVar13 <= uVar16 + 2) goto LAB_026d9b90;
										value_01[lVar11 * 6 + 2] = (int)uVar12;
										if (uVar13 <= uVar16 + 3) goto LAB_026d9b90;
										value_01[lVar11 * 6 + 3] = (int)uVar22;
										if (uVar13 <= uVar16 + 4) goto LAB_026d9b90;
										value_01[lVar11 * 6 + 4] = (int)uVar12;
										if (uVar13 <= uVar16 + 5) goto LAB_026d9b90;
										lVar20 = lVar11 + 1;
										pSVar19 = pSVar19 + 0x30;
										uStack_98 = uStack_98 + 4;
										pUVar21 = &pUVar21[1].y;
										value_01[lVar11 * 6 + 5] = (int)uVar9;
										lVar11 = lVar20;
									} while (lVar20 != 0xdc);
									UnityEngine_Mesh.set_vertices(__this_02,value);
									UnityEngine_Mesh.set_uv(__this_02,value_00);
									__this_04 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
									System_Collections_Generic_List<Vector3>.ctor(__this_04,collection,  Method_System_Collections_Generic_List<Vector3>__ctor__);
									UnityEngine_Mesh.SetUVs(__this_02,1,__this_04);
									UnityEngine_Mesh.set_triangles(__this_02,value_01);
									pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar8._0_4_ = (pUVar10.zeroVector).x;
									uVar8._4_4_ = (pUVar10.zeroVector).y;
									fVar28 = (pUVar10.zeroVector).z;
									if (cRam0000000005e09063 == '\0') {
										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
										cRam0000000005e09063 = '\x01';
										pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
									}
									uVar23 = (pUVar10.oneVector).x;
									uVar27 = (pUVar10.oneVector).y;
									UStack_b8.m_Extents.x = (float)uVar23 * 100000.0 * 0.5;
									UStack_b8.m_Extents.y = (float)uVar27 * 100000.0 * 0.5;
									UStack_b8.m_Extents.z = (pUVar10.oneVector).z * 100000.0 * 0.5;
									UStack_b8.m_Center._0_8_ = uVar8;
									UStack_b8.m_Center.z = fVar28;
									UnityEngine_Mesh.set_bounds(__this_02,&UStack_b8);
									__this_05 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
									if (__this_05 != null) {
										UnityEngine_MeshFilter.set_sharedMesh(__this_05,__this_02);
										pUVar6 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
										*ppUVar1 = pUVar6;
										func_0x026009b8(ppUVar1,pUVar6);
										if (*ppUVar1 != null) {
											UnityEngine_Renderer.set_sharedMaterial(*ppUVar1,pUVar17);
											if (*ppUVar1 != null) {
												UnityEngine_Renderer.set_shadowCastingMode(*ppUVar1,0);
												if (*ppUVar1 != null) {
													UnityEngine_Renderer.set_receiveShadows(*ppUVar1,false);
													if (*ppUVar1 != null) {
														UnityEngine_Renderer.set_lightProbeUsage(*ppUVar1,0);
														if (*ppUVar1 != null) {
															UnityEngine_Renderer.set_reflectionProbeUsage(*ppUVar1,0);
															if (*ppUVar1 != null)
															{
																UnityEngine_Renderer.set_enabled(*ppUVar1,false);
																return;
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
		LAB_026d9b94:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void DirectionCues(float t, float dt, Vector3 head)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		UnityEngine_Transform_o *__this_00;
		System_Collections_Generic_List_SkyDive_Sample__o *pSVar5;
		System_Object_array *args;
		Il2CppObject *pIVar6;
		long lVar7;
		System_String_o *pSVar8;
		System_String_o *str1;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		undefined4 uVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		Wardraft_CargoPlane_SkyDive_Sample_array *pWVar12;
		undefined4 uVar13;
		UnityEngine_Object_o *pUVar14;
		UnityEngine_Vector3_o *pUVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		float fStack_cc;
		undefined8 uStack_c8;
		float fStack_c0;
		undefined8 uStack_b8;
		float fStack_b0;
		Wardraft_CargoPlane_SkyDive_Sample_o WStack_a8;
		float fStack_38;
		float fStack_34;

		fVar18 = this.flightSpeed;
		pUVar15 = &this.vel;
		fVar24 = pUVar15.x;
		fVar28 = (this.vel).y;
		uVar9._0_4_ = pUVar15.x;
		uVar9._4_4_ = pUVar15.y;
		bVar4 = this.fading;
		fVar21 = (this.airTravel).z;
		fVar23 = this.streakAlpha;
		fVar27 = fVar18 + (this.vel).z;
		fVar16 = dt * 0.0 + (this.airTravel).x;
		fVar17 = dt * 0.0 + (this.airTravel).y;
		fVar19 = -fVar28;
		(this._StreakVelocity_k__BackingField).y = fVar19;
		fVar20 = 1.0;
		if (bVar4 != false) {
			fVar20 = 0.0;
		}
		fVar21 = fVar21 - fVar18 * dt;
		fVar22 = dt / 0.6;
		fVar18 = fVar22;
		if (fVar20 - fVar23 < 0.0) {
			fVar18 = -fVar22;
		}
		fVar26 = -fVar24;
		fVar25 = -fVar27;
		fVar18 = fVar23 + fVar18;
		if (ABS(fVar20 - fVar23) <= fVar22) {
			fVar18 = fVar20;
		}
		(this.airTravel).x = fVar16;
		(this.airTravel).y = fVar17;
		(this._StreakVelocity_k__BackingField).x = fVar26;
		(this.airTravel).z = fVar21;
		(this._StreakVelocity_k__BackingField).z = fVar25;
		this.streakAlpha = fVar18;
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
			fVar16 = (this.airTravel).x;
			fVar17 = (this.airTravel).y;
			fVar21 = (this.airTravel).z;
			fVar18 = this.streakAlpha;
		}
		value_00.g = fVar17;
		value_00.r = fVar16;
		value_00.a = fVar18;
		value_00.b = fVar21;
		UnityEngine_Shader.SetGlobalVector(Wardraft_CargoPlane_SkyDive.StreakOffsetId,value_00);
		value_01.a = NEON_fminnm(dt,0x3c888889);
		value_01.g = fVar19;
		value_01.r = fVar26;
		value_01.b = fVar25;
		UnityEngine_Shader.SetGlobalVector(Wardraft_CargoPlane_SkyDive.StreakVelId,value_01);
		value_02.a = 0.0;
		value_02._0_12_ = head;
		UnityEngine_Shader.SetGlobalVector(Wardraft_CargoPlane_SkyDive.StreakEyeId,value_02);
		pUVar14 = this.streaks;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (bVar4) {
			if (this.streaks == null) goto LAB_026da424;
			bVar4 = UnityEngine_Renderer.get_enabled(this.streaks);
			if (bVar4 == this.streakAlpha <= 0.001) {
				if (this.streaks == null) goto LAB_026da424;
				UnityEngine_Renderer.set_enabled(this.streaks,0.001 < this.streakAlpha);
			}
		}
		pUVar14 = this.wind;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if ((bVar4) && (fVar16 = fVar24 * fVar24 + fVar28 * fVar28 + fVar27 * fVar27, 1.0 < fVar16)) {
			if (this.wind == null) goto LAB_026da424;
			__this_00 = UnityEngine_Component.get_transform(this.wind);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar16 = SQRT(fVar16);
			if (fVar16 <= 1e-05) {
				pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar17 = (pUVar11.zeroVector).x;
				fVar18 = (pUVar11.zeroVector).y;
				fVar16 = (pUVar11.zeroVector).z;
			}
			else {
				fVar17 = fVar24 / fVar16;
				fVar18 = fVar28 / fVar16;
				fVar16 = fVar27 / fVar16;
			}
			if (__this_00 == null) goto LAB_026da424;
			value.z = head.z + fVar16 * 2.5;
			value.y = head.y + fVar18 * 2.5;
			value.x = head.x + fVar17 * 2.5;
			UnityEngine_Transform.set_position(__this_00,value);
		}
		if (t < this.nextSample) {
			return;
		}
		this.nextSample = t + 0.5;
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = Method_System_Collections_Generic_List<SkyDive_Sample>_Add__;
		pSVar5 = Wardraft_CargoPlane_SkyDive.Samples;
		pUVar15 = &this.vel;
		uStack_c8._0_4_ = pUVar15.x;
		uStack_c8._4_4_ = pUVar15.y;
		fStack_c0 = (this.vel).z;
		if (pSVar5 != null) {
			pWVar12 = pSVar5._items;
			pSVar5._version = pSVar5._version + 1;
			uStack_b8 = uStack_c8;
			fStack_b0 = fStack_c0;
			if (pWVar12 != null) {
				uVar2 = pSVar5._size;
				if (uVar2 < *(uint *)(pWVar12 + 0x18)) {
					pSVar5._size = uVar2 + 1;
					*(float *)(pWVar12 + (long)(int)uVar2 * 0x28 + 0x20) = t;
					*(float *)(pWVar12 + (long)(int)uVar2 * 0x28 + 0x30) = fVar24;
					*(float *)(pWVar12 + (long)(int)uVar2 * 0x28 + 0x34) = fVar28;
					*(undefined8 *)(pWVar12 + (long)(int)uVar2 * 0x28 + 0x24) = uStack_c8;
					*(float *)(pWVar12 + (long)(int)uVar2 * 0x28 + 0x2c) = fStack_c0;
					*(float *)(pWVar12 + (long)(int)uVar2 * 0x28 + 0x38) = fVar27;
					*(float *)(pWVar12 + (long)(int)uVar2 * 0x28 + 0x3c) = fVar26;
					*(float *)(pWVar12 + (long)(int)uVar2 * 0x28 + 0x40) = fVar19;
					*(float *)(pWVar12 + (long)(int)uVar2 * 0x28 + 0x44) = fVar25;
				}
				else {
					WStack_a8.t = t;
					WStack_a8.planeFrame.x = (float)(undefined4)uStack_c8;
					WStack_a8.planeFrame.y = (float)uStack_c8._4_4_;
					WStack_a8.planeFrame.z = fStack_c0;
					WStack_a8.throughAir.x = fVar24;
					WStack_a8.throughAir.y = fVar28;
					WStack_a8.throughAir.z = fVar27;
					WStack_a8.streaks.x = fVar26;
					WStack_a8.streaks.y = fVar19;
					WStack_a8.streaks.z = fVar25;
					System_Collections_Generic_List<SkyDive_Sample>.AddWithResize(pSVar5,&WStack_a8, *(MethodInfo_36788C4 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				pSVar5 = Wardraft_CargoPlane_SkyDive.Samples;
				if (pSVar5 != null) {
					if (pSVar5._size != 1) {
						if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pSVar5 = Wardraft_CargoPlane_SkyDive.Samples;
							if (pSVar5 == null) goto LAB_026da424;
						}
						if ((pSVar5._size & 3) != 0) {
							return;
						}
					}
					args = func_0x02600adc(object___TypeInfo,5);
					uStack_c8 = CONCAT44(uStack_c8._4_4_,t);
					pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_c8);
					if (args != null) {
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0))
						{
		LAB_026da42c:
							uVar9 = func_0x02600cac();
							FUN_02600b5c(uVar9,0);
						}
						if ((int)args.Length != 0) {
							args[0] = pIVar6;
							func_0x026009b8(args.m_Items,pIVar6);
							uVar10 = pUVar15.x;
							uVar13 = pUVar15.y;
							WStack_a8.planeFrame.y = (this.vel).z;
							WStack_a8.t = (float)uVar10;
							WStack_a8.planeFrame.x = (float)uVar13;
							pIVar6 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&WStack_a8);
							if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026da42c;
							if (1 < (uint)args.Length) {
								args[1] = pIVar6;
								func_0x026009b8(args.m_Items + 1,pIVar6);
								fVar18 = (this.vel).x;
								fVar17 = (this.vel).y;
								fVar16 = (this.vel).z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fStack_34 = SQRT(fVar18 * fVar18 + fVar17 * fVar17 + fVar16 * fVar16);
								pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_34);
								if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026da42c;
								if (2 < (uint)args.Length) {
									args[2] = pIVar6;
									func_0x026009b8(args.m_Items + 2,pIVar6);
									uStack_b8 = uVar9;
									fStack_b0 = fVar27;
									pIVar6 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_b8);
									if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026da42c;
									if (3 < (uint)args.Length) {
										args[3] = pIVar6;
										func_0x026009b8(args.m_Items + 3,pIVar6);
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fStack_38 = SQRT(fVar24 * fVar24 + fVar28 * fVar28 + fVar27 * fVar27);
										pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_38);
										if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026da42c;
										if (4 < (uint)args.Length) {
											args[4] = pIVar6;
											func_0x026009b8(args.m_Items + 4,pIVar6);
											pSVar8 = System_String.Format("[SkyDive] t={0:F1}s plane-frame v={1} ({2:F1} m/s) | through the air / over the ground v={3} ({4:F1} m/s, ",args);
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fStack_cc = (float)func_0x05699b90(SQRT(fVar24 * fVar24 + fVar27 * fVar27), fVar19);
											fStack_cc = fStack_cc * 57.29578;
											pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_cc);
											ppSVar1 = &"BACK";
											if (0.0 <= fVar27) {
												ppSVar1 = &"FORWARD (the plane's way)";
											}
											str1 = System_String.Format("{0:F0} deg from straight down, horizontal {1})",pIVar6,*ppSVar1);
											pSVar8 = System_String.Concat(pSVar8,str1);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar8);
											return;
										}
									}
								}
							}
						}
						ThrowIndexOutOfRangeException();
					}
				}
			}
		}
		LAB_026da424:
		ThrowNullReferenceException();
	}

	private void StopCues()
	{
		int nameID;
		UnityEngine_Color_o value;
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Vector4_StaticFields *pUVar3;
		UnityEngine_Object_o *pUVar4;

		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
		}
		nameID = Wardraft_CargoPlane_SkyDive.StreakOffsetId;
		pUVar3 = UnityEngine_Vector4_TypeInfo.static_fields;
		value.r = (pUVar3.zeroVector).x;
		value.g = (pUVar3.zeroVector).y;
		value.b = (pUVar3.zeroVector).z;
		value.a = (pUVar3.zeroVector).w;
		UnityEngine_Shader.SetGlobalVector(nameID,value);
		pUVar4 = this.streaks;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.streaks == null) goto LAB_026d77ac;
			UnityEngine_Renderer.set_enabled(this.streaks,false);
		}
		pUVar4 = this.wind;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar1) {
			return;
		}
		if (this.wind != null) {
			UnityEngine_AudioSource.set_spatialBlend(this.wind,0.0);
			if (this.wind != null) {
				pUVar2 = UnityEngine_Component.get_transform(this.wind);
				if (pUVar2 != null) {
					if (pcRam0000000005e1b338 == (code *)0x0) {
						pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b338)(pUVar2,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		LAB_026d77ac:
		ThrowNullReferenceException();
	}

	public void Abort()
	{
		bool bVar1;
		Wardraft_CargoPlane_SkyDive_c *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		UnityEngine_Object_o *pUVar3;

		if (this._Active_k__BackingField == false) {
			return;
		}
		pWVar2 = Wardraft_CargoPlane_SkyDive_TypeInfo;
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			pWVar2 =  func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
		}
		Wardraft_CargoPlane_SkyDive.EndBodyFrame(pWVar2);
		this._Active_k__BackingField = false;
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_SkyDive_TypeInfo;
		Wardraft_CargoPlane_SkyDive._LocalDiveStartMs_k__BackingField = 0;
		this.fading = false;
		if (this.interiorHidden != false) {
			Wardraft_CargoPlane_SkyDive.ShowInterior(this,true,in_x2);
			this.interiorHidden = false;
			pWVar2 = Wardraft_CargoPlane_SkyDive_TypeInfo;
		}
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar2 = Wardraft_CargoPlane_SkyDive_TypeInfo;
		}
		UnityEngine_Shader.SetGlobalFloat(pWVar2.static_fields.JumpFogId,0.0);
		if ((Wardraft_CargoPlane_PlaneFlight_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlight.HideView = false;
		pUVar3 = this.wind;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this.wind == null) goto LAB_026da638;
			UnityEngine_AudioSource.Stop(this.wind);
		}
		pUVar3 = this.flap;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this.flap == null) goto LAB_026da638;
			UnityEngine_AudioSource.Stop(this.flap);
		}
		pUVar3 = this.engine;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		method_00 = extraout_x1_00;
		if (bVar1) {
			if (this.engine == null) {
		LAB_026da638:
				ThrowNullReferenceException();
			}
			UnityEngine_AudioSource.Stop(this.engine);
			method_00 = extraout_x1_01;
		}
		Wardraft_CargoPlane_SkyDive.StopCues(this,method_00);
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = false;
		return;
	}

	private static void HandGrabberBlock(bool on)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
		}
		Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = on;
		return;
	}

	private float PredictDrop(float t)
	{
		float fVar1;
		float fVar2;
		float fVar3;

		fVar1 = 0.0;
		if (0.0 < t) {
			fVar2 = (this.vel).y;
			fVar1 = 0.0;
			if (0.0 < fVar2) {
				fVar2 = 0.0;
			}
			fVar3 = 0.0;
			do {
				fVar2 = fVar2 + (fVar2 * (this.gravity / (this.terminalSpeed * this.terminalSpeed)) * fVar2 - this.gravity) * 0.016666668;
				fVar3 = fVar3 + 0.016666668;
				fVar1 = fVar1 + fVar2 * 0.016666668;
			} while (fVar3 < t);
		}
		return -fVar1;
	}

	private void Update()
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_Camera_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Component_o *__this_00;
		Wardraft_Combat_ScreenFx_o *pWVar7;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		Wardraft_CargoPlane_SkyDive_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar8;
		MethodInfo *method_01;
		UnityEngine_Transform_array *pUVar9;
		UnityEngine_MeshRenderer_array *pUVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_AudioSource_o *__this_01;
		GorillaLocomotion_Player_o *pGVar13;
		long lVar14;
		ulong uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		float fVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o head;
		float fStack_48;
		float fStack_44;

		if ((this.prewarmed == false) && (iVar1 = this.prewarmFrame + 1, this.prewarmFrame = iVar1, 2 < iVar1)) {
			Wardraft_CargoPlane_SkyDive.Prewarm(this,method);
		}
		fVar16 = UnityEngine_Time.get_time();
		pUVar12 = this.engine;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
		if (bVar3) {
			if (this.engine == null) goto LAB_026db278;
			bVar3 = UnityEngine_AudioSource.get_isPlaying(this.engine);
			if ((bVar3) && (this._Active_k__BackingField == false)) {
				if (this.engine == null) goto LAB_026db278;
				UnityEngine_AudioSource.Stop(this.engine);
			}
		}
		pUVar5 = UnityEngine_Camera.get_main();
		if (this._Active_k__BackingField == false) {
		LAB_026da7b0:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar3) goto joined_r0x026da7d4;
			pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar18 = (pUVar11.zeroVector).x;
			fVar23 = (pUVar11.zeroVector).y;
			fVar26 = (pUVar11.zeroVector).z;
		}
		else {
			pGVar13 = this.loco;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pGVar13,null);
			if (!bVar3) goto LAB_026da7b0;
			if (this.loco == null) goto LAB_026db278;
			pUVar5 = this.loco.headCollider;
		joined_r0x026da7d4:
			if ((pUVar5 == null) || (pUVar6 = UnityEngine_Component.get_transform(pUVar5), pUVar6 == null)) goto LAB_026db278;
			UVar27 = UnityEngine_Transform.get_position(pUVar6);
			fVar26 = UVar27.z;
			fVar23 = UVar27.y;
			fVar18 = UVar27.x;
		}
		fVar17 = UnityEngine_Time.get_deltaTime();
		pUVar9 = this.props;
		if (pUVar9 != null) {
			lVar14 = 4;
			fVar19 = this.propRevsPerSecond * 360.0;
			do {
				uVar2 = (uint)pUVar9.Length;
				uVar15 = lVar14 - 4;
				if ((long)(int)uVar2 <= (long)uVar15) goto LAB_026da8ec;
				if (uVar2 <= uVar15) goto LAB_026db27c;
				pUVar6 = pUVar9[lVar14 + -4];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
				if (bVar3) {
					pUVar9 = this.props;
					if (pUVar9 == null) break;
					if ((uint)pUVar9.Length <= uVar15) goto LAB_026db27c;
					if (pUVar9[lVar14 + -4] == null) break;
					fVar20 = fVar17 * fVar19;
					if ((uVar15 & 1) != 0) {
						fVar20 = -(fVar17 * fVar19);
					}
					UnityEngine_Transform.Rotate(pUVar9[lVar14 + -4],0.0,0.0,fVar20,1);
				}
				pUVar9 = this.props;
				lVar14 = lVar14 + 1;
			} while (pUVar9 != null);
			goto LAB_026db278;
		}
		LAB_026da8ec:
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar17 = SQRT(fVar26 * fVar26 + fVar18 * fVar18 + fVar23 * fVar23);
		if (fVar17 <= this.lod1Distance) {
		LAB_026da9a8:
			bVar3 = false;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this._Active_k__BackingField == false) goto LAB_026da9a8;
			fVar17 = (float)func_0x05699b80(fVar17 * -this.currentFog);
			bVar3 = 0.995 <= 1.0 - fVar17;
		}
		pUVar12 = this.exteriorLod0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
		if (bVar4) {
			if (this.exteriorLod0 == null) goto LAB_026db278;
			bVar4 = UnityEngine_GameObject.get_activeSelf(this.exteriorLod0);
			if (bVar3 == bVar4) {
				if (this.exteriorLod0 == null) goto LAB_026db278;
				UnityEngine_GameObject.SetActive(this.exteriorLod0,bVar3 == false);
			}
		}
		pUVar12 = this.exteriorLod1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
		pMVar8 = extraout_x1_00;
		if (bVar4) {
			if (this.exteriorLod1 == null) goto LAB_026db278;
			bVar4 = UnityEngine_GameObject.get_activeSelf(this.exteriorLod1);
			pMVar8 = extraout_x1_01;
			if (bVar3 != bVar4) {
				if (this.exteriorLod1 == null) goto LAB_026db278;
				UnityEngine_GameObject.SetActive(this.exteriorLod1,bVar3);
				pMVar8 = extraout_x1_02;
			}
		}
		UVar27.y = fVar23;
		UVar27.x = fVar18;
		UVar27.z = fVar26;
		Wardraft_CargoPlane_SkyDive.PlaceSheets(this,UVar27,pMVar8);
		pUVar10 = this.cloudSheets;
		if (pUVar10 != null) {
			uVar15 = 0;
			do {
				uVar2 = (uint)pUVar10.Length;
				if ((long)(int)uVar2 <= (long)uVar15) goto LAB_026dab24;
				if (uVar2 <= uVar15) {
		LAB_026db27c:
					ThrowIndexOutOfRangeException();
				}
				if (uVar15 < 2) {
					bVar3 = true;
				}
				else {
					bVar3 = fVar23 < this.cloudTop + 60.0;
				}
				pUVar12 = pUVar10[uVar15];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar4) {
					if (pUVar12 == null) break;
					bVar4 = UnityEngine_Renderer.get_enabled(pUVar12);
					if (bVar3 != bVar4) {
						UnityEngine_Renderer.set_enabled(pUVar12,bVar3);
					}
				}
				pUVar10 = this.cloudSheets;
				uVar15 = uVar15 + 1;
			} while (pUVar10 != null);
			goto LAB_026db278;
		}
		LAB_026dab24:
		if (this._Active_k__BackingField != false) {
			fVar19 = this.startedAt;
			fVar18 = UnityEngine_Time.get_deltaTime();
			fVar17 = this.gravity;
			fVar23 = this.terminalSpeed;
			fVar26 = this.flightSpeed;
			fVar18 = (float)NEON_fminnm(fVar18,0x3d4ccccd);
			pMVar8 = extraout_x1_03;
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar8 = extraout_x1_04;
			}
			UVar27 = Wardraft_CargoPlane_SkyDive.FallStep(&this.vel,fVar18,fVar17,fVar23,fVar26,pMVar8);
			fVar17 = UVar27.z;
			fVar26 = UVar27.y;
			fVar23 = UVar27.x;
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Loading_PlayerReady.get_Frozen();
			if (bVar3) {
				pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar23 = (pUVar11.zeroVector).x;
				fVar26 = (pUVar11.zeroVector).y;
				fVar17 = (pUVar11.zeroVector).z;
			}
			pGVar13 = this.loco;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pGVar13,null);
			if (bVar3) {
				if ((this.loco == null) || (pUVar6 = UnityEngine_Component.get_transform(this.loco), pUVar6 == null)) goto LAB_026db278;
				UVar27 = UnityEngine_Transform.get_position(pUVar6);
				value.x = fVar23 + UVar27.x;
				value.y = fVar26 + UVar27.y;
				value.z = fVar17 + UVar27.z;
				UnityEngine_Transform.set_position(pUVar6,value);
				pUVar12 =  UnityEngine_Component.GetComponent<object>(pUVar6,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar3) {
					UVar27 = UnityEngine_Transform.get_position(pUVar6);
					if (pUVar12 == null) goto LAB_026db278;
					UnityEngine_Rigidbody.set_position(pUVar12,UVar27);
				}
			}
			pGVar13 = this.loco;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pGVar13,null);
			if (bVar3) {
				if (((this.loco == null) || (__this_00 = this.loco.headCollider, __this_00 == null)) || (pUVar6 = UnityEngine_Component.get_transform(__this_00), pUVar6 == null)) goto LAB_026db278;
				UVar27 = UnityEngine_Transform.get_position(pUVar6);
				fVar17 = UVar27.z;
				fVar26 = UVar27.y;
				fVar23 = UVar27.x;
			}
			else {
				pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar23 = (pUVar11.zeroVector).x;
				fVar26 = (pUVar11.zeroVector).y;
				fVar17 = (pUVar11.zeroVector).z;
			}
			pUVar5 = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			method_01 = 0x0;
			bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
			pMVar8 = extraout_x1_05;
			fVar20 = fVar23;
			fVar21 = fVar26;
			fVar22 = fVar17;
			if (bVar3) {
				pUVar5 = UnityEngine_Camera.get_main();
				if ((pUVar5 == null) || (pUVar6 = UnityEngine_Component.get_transform(pUVar5), pUVar6 == null)) goto LAB_026db278;
				UVar27 = UnityEngine_Transform.get_position(pUVar6);
				pMVar8 = extraout_x1_06;
				fVar20 = UVar27.x;
				fVar21 = UVar27.y;
				fVar22 = UVar27.z;
			}
			fVar16 = fVar16 - fVar19;
			head.y = fVar21;
			head.x = fVar20;
			head.z = fVar22;
			Wardraft_CargoPlane_SkyDive.DirectionCues(this,fVar16,fVar18,head,pMVar8);
			if (this.interiorHidden == false) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar18 = SQRT(fVar17 * fVar17 + fVar23 * fVar23 + fVar26 * fVar26);
				if (this.interiorCullDistance < fVar18) {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((this._Active_k__BackingField != false) && (fVar18 = (float)func_0x05699b80(fVar18 * -this.currentFog), 0.995 <= 1.0 - fVar18)) {
						Wardraft_CargoPlane_SkyDive.ShowInterior(this,false,method_01);
						this.interiorHidden = true;
					}
				}
			}
			uVar24 = (this.vel).x;
			uVar25 = (this.vel).y;
			fVar18 = (this.vel).z;
			fVar23 = this.flightSpeed;
			fVar18 = fVar18 + fVar23;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar12 = this.wind;
			fVar23 = SQRT(((float)uVar24 + 0.0) * ((float)uVar24 + 0.0) + ((float)uVar25 + 0.0) * ((float)uVar25 + 0.0) + fVar18 * fVar18) / this.terminalSpeed;
			fVar18 = fVar23;
			if (1.0 < fVar23) {
				fVar18 = 1.0;
			}
			if (fVar23 < 0.0) {
				fVar18 = 0.0;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar3) {
				__this_01 = this.wind;
				fVar23 = (float)func_0x05699ba0(fVar18,0x3fa66666);
				if (__this_01 == null) goto LAB_026db278;
				fVar17 = fVar23 * 0.7 + 0.3;
				if (fVar23 < 0.0) {
					fVar17 = 0.3;
				}
				UnityEngine_AudioSource.set_volume(__this_01,fVar17 * this.windMax);
				if (this.wind == null) goto LAB_026db278;
				UnityEngine_AudioSource.set_pitch(this.wind,fVar18 * 0.3 + 0.85);
				pUVar12 = this.windLp;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar3) {
					if (this.windLp == null) goto LAB_026db278;
					UnityEngine_AudioLowPassFilter.set_cutoffFrequency(this.windLp,22000.0);
				}
			}
			pUVar12 = this.flap;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar3) {
				if (this.flap == null) goto LAB_026db278;
				UnityEngine_AudioSource.set_volume(this.flap,fVar18 * fVar18 * this.flapMax);
				if (this.flap == null) goto LAB_026db278;
				UnityEngine_AudioSource.set_pitch(this.flap,fVar18 * 0.25 + 0.9);
				pUVar12 = this.flapLp;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar3) {
					if (this.flapLp == null) goto LAB_026db278;
					UnityEngine_AudioLowPassFilter.set_cutoffFrequency(this.flapLp,22000.0);
				}
			}
			if (this.fading == false) {
				if ((fVar16 < this.freefallSeconds) && (this.cloudTop - (this.vel).y * (this.fadeSeconds + 2.0) < fVar26)) {
					return;
				}
				this.fadeStartedAt = fVar16;
				this.fading = true;
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_Combat_ScreenFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar7,null);
				if (bVar3) {
					if (pWVar7 == null) goto LAB_026db278;
					Wardraft_Combat_ScreenFx.FadeTo(pWVar7,1.0,this.fadeSeconds);
				}
				fStack_44 = fVar16;
				arg0 = func_0x02600b74(float_TypeInfo,&fStack_44);
				fStack_48 = fVar26 - this.cloudTop;
				arg1 = func_0x02600b74(float_TypeInfo,&fStack_48);
				message = System_String.Format("[SkyDive] freefall done at {0:F1} s ({1:F0} m above the clouds): fading to black.",arg0,arg1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(message);
				if (this.fading == false) {
					return;
				}
			}
			if (this._BlackReached_k__BackingField == false) {
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_Combat_ScreenFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar7,null);
				if (!bVar3) {
					if (pWVar7 == null) {
		LAB_026db278:
						ThrowNullReferenceException();
					}
					if ((pWVar7.fade < 0.999) && (fVar16 < this.fadeStartedAt + this.fadeSeconds + 0.5))
					{
						return;
					}
				}
				method_00 = Wardraft_CargoPlane_SkyDive_TypeInfo;
				if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				Wardraft_CargoPlane_SkyDive.EndBodyFrame(method_00);
				this._BlackReached_k__BackingField = true;
			}
		}
		return;
	}

	private static void EndBodyFrame()
	{
		if ((Wardraft_Player_PlayerModelRig_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_PlayerModelRig.LocalDiving = false;
		return;
	}

	public static Vector3 FallStep(ref Vector3 vel, float dt, float gravity, float terminalSpeed, float flightSpeed)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;

		uVar6 = vel.x;
		uVar7 = vel.y;
		fVar8 = vel.z;
		fVar4 = (float)uVar6 + 0.0;
		fVar5 = (float)uVar7 + 0.0;
		fVar8 = fVar8 + flightSpeed;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
		}
		fVar1 = (gravity / (terminalSpeed * terminalSpeed)) * SQRT(fVar4 * fVar4 + fVar5 * fVar5 + fVar8 * fVar8);
		uVar2 = vel.x;
		uVar3 = vel.y;
		fVar4 = (0.0 - fVar4 * fVar1) * dt + (float)uVar2;
		fVar5 = (-gravity - fVar5 * fVar1) * dt + (float)uVar3;
		fVar8 = (0.0 - fVar8 * fVar1) * dt + vel.z;
		vel.x = fVar4;
		vel.y = fVar5;
		vel.z = fVar8;
		UVar9.x = fVar4 * dt;
		UVar9.z = fVar8 * dt;
		UVar9.y = fVar5 * dt;
		return UVar9;
	}

	[CompilerGenerated]
	public static int get_LocalDiveStartMs()
	{
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_SkyDive._LocalDiveStartMs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LocalDiveStartMs(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
		}
		Wardraft_CargoPlane_SkyDive._LocalDiveStartMs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static Vector3 get_LocalDiveVelocity()
	{
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_SkyDive._LocalDiveVelocity_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LocalDiveVelocity(Vector3 value)
	{
		Wardraft_CargoPlane_SkyDive_StaticFields *pWVar1;

		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_CargoPlane_SkyDive_TypeInfo.static_fields;
		(pWVar1._LocalDiveVelocity_k__BackingField).x = value.x;
		(pWVar1._LocalDiveVelocity_k__BackingField).y = value.y;
		(pWVar1._LocalDiveVelocity_k__BackingField).z = value.z;
		return;
	}

	public float get_FlightSpeedNow()
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar2;
		float fVar3;

		fVar3 = this.flightSpeed;
		if (fVar3 <= 0.0) {
			x =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<PlaneFlight>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				pIVar2 = UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlaneFlight>__);
				if (pIVar2[2].klass == null) {
					fVar3 = 0.0;
				}
				else {
					fVar3 = (float)*(int *)&((pIVar2[2].klass)._1).namespaze;
				}
				return (*(float *)&pIVar2[3].klass * fVar3) / *(float *)((long)&pIVar2[3].klass + 4);
			}
			fVar3 = 70.0;
		}
		return fVar3;
	}

	private void PlaceSheets(Vector3 head)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MeshRenderer_array *pUVar3;
		System_Single_array *pSVar4;
		UnityEngine_Object_o *x;
		ulong uVar5;
		UnityEngine_Vector3_o value;

		value.z = head.z;
		value.x = head.x;
		pUVar3 = this.cloudSheets;
		if ((pUVar3 == null) || (this.sheetY == null)) {
			return;
		}
		uVar5 = 0;
		do {
			uVar1 = (uint)pUVar3.Length;
			if ((long)(int)uVar1 <= (long)uVar5) {
				return;
			}
			if (uVar1 <= uVar5) {
		LAB_026db37c:
				ThrowIndexOutOfRangeException();
			}
			x = pUVar3[uVar5];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				if (x == null) break;
				__this_00 = UnityEngine_Component.get_transform(x);
				pSVar4 = this.sheetY;
				if (pSVar4 == null) break;
				if ((uint)pSVar4.Length <= uVar5) goto LAB_026db37c;
				if (__this_00 == null) break;
				value.y = pSVar4[uVar5];
				UnityEngine_Transform.set_position(__this_00,value);
			}
			pUVar3 = this.cloudSheets;
			uVar5 = uVar5 + 1;
		} while (pUVar3 != null);
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Renderer__o *__this_00;
		System_Collections_Generic_List_Behaviour__o *__this_01;
		MethodInfo *extraout_x1;

		this.lod1Distance = 160.0;
		this.interiorCullDistance = 120.0;
		(this.fogColor).b = 0.79;
		(this.fogColor).a = 1.0;
		(this.fogColor).r = 0.7;
		(this.fogColor).g = 0.74;
		this.terminalSpeed = 55.0;
		this.freefallSeconds = 4.3;
		this.fogMax = 0.085;
		this.gravity = 9.81;
		this.cloudLayerThickness = 150.0;
		this.propRevsPerSecond = 2.6;
		this.fadeSeconds = 1.0;
		this.cloudTopSeconds = 13.5;
		this.windMax = 0.95;
		this.flapMax = 0.55;
		this.engineVolume = 1.0;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,0x200, Method_System_Collections_Generic_List<Renderer>__ctor__);
		this.interior = __this_00;
		func_0x026009b8(&this.interior,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Behaviour>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01,0x10, Method_System_Collections_Generic_List<Behaviour>__ctor__);
		this.interiorBehaviours = __this_01;
		func_0x026009b8(&this.interiorBehaviours,__this_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;
		System_Collections_Generic_List_SkyDive_Sample__o *this;
		System_Collections_Generic_List_SkyDive_Sample__o **ppSVar2;
		Wardraft_CargoPlane_SkyDive_StaticFields *pWVar3;

		iVar1 = UnityEngine_Shader.PropertyToID("_JumpFogDensity");
		Wardraft_CargoPlane_SkyDive.JumpFogId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_JumpFogColor");
		Wardraft_CargoPlane_SkyDive.JumpFogColorId = iVar1;
		this =  func_0x02600c80(System_Collections_Generic_List<SkyDive_Sample>_TypeInfo);
		System_Collections_Generic_List<SkyDive_Sample>.ctor(this,0x20, Method_System_Collections_Generic_List<SkyDive_Sample>__ctor__);
		ppSVar2 = &Wardraft_CargoPlane_SkyDive.Samples;
		*ppSVar2 = this;
		func_0x026009b8(ppSVar2,this);
		iVar1 = UnityEngine_Shader.PropertyToID("_DiveStreakOffset");
		Wardraft_CargoPlane_SkyDive.StreakOffsetId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_DiveStreakVel");
		Wardraft_CargoPlane_SkyDive.StreakVelId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_DiveStreakEye");
		pWVar3 = Wardraft_CargoPlane_SkyDive_TypeInfo.static_fields;
		pWVar3.StreakEyeId = iVar1;
		pWVar3.ShowStreaks = false;
		return;
	}
}

