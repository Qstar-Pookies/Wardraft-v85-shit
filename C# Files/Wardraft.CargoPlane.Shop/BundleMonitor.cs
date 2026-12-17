// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class BundleMonitor.<>c // TypeDefIndex: 387
{
	// Fields
	public static readonly BundleMonitor.<>c <>9; // 0x0
	public static VideoPlayer.ErrorEventHandler <>9__105_1; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_Shop_BundleMonitor___c_o *this;
		Wardraft_CargoPlane_Shop_BundleMonitor___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleMonitor_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_CargoPlane_Shop_BundleMonitor_<>c.__9 = this;
		pWVar4 = Wardraft_CargoPlane_Shop_BundleMonitor_<>c_TypeInfo.static_fields;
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

	public void .ctor()
	{
		return;
	}

	internal void <EnsurePlayers>b__105_1(VideoPlayer _, string msg)
	{
		System_String_o *pSVar1;
		undefined8 *puVar2;
		undefined8 uVar3;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		UnityEngine_ILogger_o *pUVar7;

		pSVar1 = System_String.Concat("[Bundle] clip error: ",msg);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar3 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar3 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar7 = UnityEngine_Debug.s_Logger;
		lVar4 = *(long *)pUVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar6 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar2 = (undefined8 *)(lVar4 + (long)(*piVar6 + 3) * 0x10 + 0x138);
					goto LAB_05439808;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pUVar7,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
		(*(code *)*puVar2)(pUVar7,2,pSVar1,puVar2[1]);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct BundleMonitor.<>c__DisplayClass100_0 // TypeDefIndex: 388
{
	// Fields
	public Bounds b; // 0x0
	public int ua; // 0x18
	public Vector3 s; // 0x1C
	public int va; // 0x28
}

// Namespace: 
[CompilerGenerated]
private sealed class BundleMonitor.<>c__DisplayClass105_0 // TypeDefIndex: 389
{
	// Fields
	public int k; // 0x10
	public BundleMonitor <>4__this; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <EnsurePlayers>b__0(VideoPlayer _)
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		System_String_o *b;
		System_String_o *a;
		Wardraft_CargoPlane_Shop_BundleMonitor_o *__this_00;
		UnityEngine_Video_VideoPlayer_array *pUVar4;
		UnityEngine_Video_VideoPlayer_o *__this_01;

		__this_00 = this.__4__this;
		uVar1 = this.k;
		if ((__this_00.playing == false) || (__this_00.current != uVar1)) {
			return;
		}
		pUVar4 = __this_00.players;
		__this_00.clipIndex = __this_00.clipIndex + 1;
		if (pUVar4 != null) {
			uVar2 = 1 - uVar1;
			if ((uint)pUVar4.Length <= uVar2) {
		LAB_02736ad8:
				ThrowIndexOutOfRangeException();
			}
			if (pUVar4[(int)uVar2] != null) {
				UnityEngine_Video_VideoPlayer.Play(pUVar4[(int)uVar2]);
				pUVar4 = __this_00.players;
				__this_00.current = uVar2;
				__this_00._ClipsStarted_k__BackingField = __this_00._ClipsStarted_k__BackingField + 1;
				if (pUVar4 != null) {
					if ((uint)pUVar4.Length <= uVar1) goto LAB_02736ad8;
					if (pUVar4[(int)uVar1] != null) {
						UnityEngine_Video_VideoPlayer.Stop(pUVar4[(int)uVar1]);
						uVar2 = __this_00.clipIndex + 1;
						pUVar4 = __this_00.players;
						if (pUVar4 != null) {
							__this_01 = pUVar4[(int)uVar1];
							b = Wardraft_CargoPlane_Shop_BundleMonitor.Url(__this_00,uVar2,(ulong)uVar2);
							if (__this_01 != null) {
								a = UnityEngine_Video_VideoPlayer.get_url(__this_01);
								bVar3 = System_String.op_Inequality(a,b);
								if (bVar3) {
									UnityEngine_Video_VideoPlayer.set_url(__this_01,b);
								}
								if (pcRam0000000005e1e4e0 == (code *)0x0) {
									pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
								}
								(*pcRam0000000005e1e4e0)(__this_01);
								return;
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.CargoPlane.Shop
public class BundleMonitor : MonoBehaviour // TypeDefIndex: 390
{
	// Fields
	[Header("Parts")]
	public Transform hood; // 0x20
	public Vector3 hoodFoldedPos; // 0x28
	public Vector3 hoodDeployedPos; // 0x34
	public Vector3 hoodFoldedEuler; // 0x40
	public Vector3 hoodDeployedEuler; // 0x4C
	public Renderer screen; // 0x58
	public Renderer led; // 0x60
	public Renderer audioLabel; // 0x68
	public ConsoleButton audioButton; // 0x70
	public AudioSource sfx; // 0x78
	public AudioSource hum; // 0x80
	public AudioSource clipAudio; // 0x88
	public AudioClip servo; // 0x90
	public AudioClip relay; // 0x98
	public AudioClip powerDown; // 0xA0
	[Header("Timing")]
	public float deploySeconds; // 0xA8
	public float bootHoldSeconds; // 0xAC
	[Tooltip("The clips' own sound when ON: this fraction of the real gore level.")]
	public float clipVolume; // 0xB0
	public BundleDefinition bundle; // 0xB8
	private static readonly int PowerId; // 0x0
	private static readonly int BootId; // 0x4
	private static readonly int StaticId; // 0x8
	private static readonly int MainId; // 0xC
	private static readonly int BootTexId; // 0x10
	private static readonly int ColorId; // 0x14
	private static readonly int EmisId; // 0x18
	private float p; // 0xC0
	private bool target; // 0xC4
	private bool playing; // 0xC5
	private float onSince; // 0xC8
	private float bootFade; // 0xCC
	private MaterialPropertyBlock mpb; // 0xD0
	private MaterialPropertyBlock ledMpb; // 0xD8
	private VideoPlayer[] players; // 0xE0
	private RenderTexture[] rts; // 0xE8
	private int clipIndex; // 0xF0
	private int current; // 0xF4
	private bool audioOn; // 0xF8
	private Texture2D bootTex; // 0x100
	private Texture2D audioOffTex; // 0x108
	private Texture2D audioOnTex; // 0x110
	[CompilerGenerated]
	private static BundleMonitor <Playing>k__BackingField; // 0x20
	[CompilerGenerated]
	private float <FingerStrength>k__BackingField; // 0x118
	private Material adMat; // 0x120
	private static readonly int FaultAdHeight; // 0x28
	private static readonly int GunAtlasId; // 0x2C
	private static readonly int GunRectId; // 0x30
	private static readonly int FingerId; // 0x34
	private readonly Vector3[] tips; // 0x128
	private readonly bool[] tipOn; // 0x130
	private readonly bool[] tipLeft; // 0x138
	[CompilerGenerated]
	private int <ClipsStarted>k__BackingField; // 0x140
	public static float FreezeProgress; // 0x38
	private Vector2 lastFinger; // 0x144
	private TextMeshPro priceText; // 0x150
	public Func<string> PriceSource; // 0x158

	// Properties
	public static BundleMonitor Playing { get; set; }
	public bool HasAd { get; }
	public bool AdShown { get; }
	public float FingerStrength { get; set; }
	public bool WithAudio { get; }
	public bool ClipAudioLive { get; }
	public float Progress { get; }
	public bool IsOn { get; }
	public bool ClipsPlaying { get; }
	public int ClipIndex { get; }
	public bool AudioOn { get; }
	public bool Decoding { get; }
	public int ClipsStarted { get; set; }
	public bool ClipsSilent { get; }
	public string ShownPrice { get; }
	private bool HasClips { get; }

	// Methods

	[CompilerGenerated]
	public static BundleMonitor get_Playing()
	{
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Shop_BundleMonitor._Playing_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Playing(BundleMonitor value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_Shop_BundleMonitor_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_CargoPlane_Shop_BundleMonitor. _Playing_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public bool get_HasAd()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Texture2D_o *pUVar3;
		Wardraft_Arsenal_BundleDefinition_o *x;

		x = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.bundle != null) {
				pUVar3 = this.bundle.adImage;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(pUVar3,0);
				return (bool)(~bVar2 & 1);
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public bool get_AdShown()
	{
		bool bVar1;

		bVar1 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,method);
		if (bVar1) {
			bVar1 = this.playing != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	[CompilerGenerated]
	public float get_FingerStrength()
	{
		return this._FingerStrength_k__BackingField;
	}

	[CompilerGenerated]
	private void set_FingerStrength(float value)
	{
		this._FingerStrength_k__BackingField = value;
		return;
	}

	public bool get_WithAudio()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Arsenal_BundleDefinition_o *x;

		x = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = this.bundle.clipsHaveAudio != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public bool get_ClipAudioLive()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Video_VideoPlayer_array *pUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Video_VideoPlayer_o *x_00;

		bVar1 = Wardraft_CargoPlane_Shop_BundleMonitor.get_WithAudio(this,method);
		if (bVar1) {
			x = this.clipAudio;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.clipAudio == null) goto LAB_02733100;
				bVar1 = UnityEngine_AudioSource.get_mute(this.clipAudio);
				if ((!bVar1) && (pUVar3 = this.players, pUVar3 != null)) {
					if ((int)pUVar3.Length == 0) {
		LAB_02733104:
						ThrowIndexOutOfRangeException();
					}
					x_00 = pUVar3[0];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar1) {
						pUVar3 = this.players;
						if (pUVar3 != null) {
							if ((int)pUVar3.Length == 0) goto LAB_02733104;
							if (pUVar3[0] != null) {
								iVar2 = UnityEngine_Video_VideoPlayer.get_audioOutputMode(pUVar3[0]);
								return iVar2 == 1;
							}
						}
		LAB_02733100:
						ThrowNullReferenceException();
					}
				}
			}
		}
		return false;
	}

	public float get_Progress()
	{
		return this.p;
	}

	public bool get_IsOn()
	{
		return this.target;
	}

	public bool get_ClipsPlaying()
	{
		return this.playing;
	}

	public int get_ClipIndex()
	{
		return this.clipIndex;
	}

	public bool get_AudioOn()
	{
		return this.audioOn;
	}

	public bool get_Decoding()
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Video_VideoPlayer_o *__this_00;
		UnityEngine_Video_VideoPlayer_array *pUVar4;
		ulong uVar5;
		double dVar6;

		pUVar4 = this.players;
		if ((pUVar4 != null) && (0 < (int)pUVar4.Length)) {
			uVar5 = 0;
			uVar3 = pUVar4.Length & 0xffffffff;
			do {
				__this_00 = pUVar4[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar2) {
					bVar2 = UnityEngine_Video_VideoPlayer.get_isPlaying(__this_00);
					if ((bVar2) || ((((bVar2 = UnityEngine_Video_VideoPlayer.get_isPrepared(__this_00), bVar2 && (bVar2 = UnityEngine_Behaviour.get_enabled(__this_00), bVar2)) && (dVar6 = UnityEngine_Video_VideoPlayer.get_time(__this_00), 0.0 < dVar6)) && (bVar2 = UnityEngine_Video_VideoPlayer.get_isPlaying(__this_00), bVar2)))) {
						return true;
					}
				}
				uVar1 = (uint)pUVar4.Length;
				uVar3 = (ulong)uVar1;
				uVar5 = uVar5 + 1;
			} while ((long)uVar5 < (long)(int)uVar1);
		}
		return false;
	}

	[CompilerGenerated]
	public int get_ClipsStarted()
	{
		return this._ClipsStarted_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ClipsStarted(int value)
	{
		this._ClipsStarted_k__BackingField = value;
		return;
	}

	public bool get_ClipsSilent()
	{
		uint uVar1;
		bool bVar2;
		undefined1 uVar3;
		int iVar4;
		UnityEngine_AudioSource_o *pUVar5;
		MethodInfo *extraout_x1;
		ulong uVar6;
		UnityEngine_Video_VideoPlayer_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Video_VideoPlayer_array *pUVar7;
		ulong uVar8;

		bVar2 = Wardraft_CargoPlane_Shop_BundleMonitor.get_WithAudio(this,method);
		if (!bVar2) {
			pUVar7 = this.players;
			if ((pUVar7 != null) && (0 < (int)pUVar7.Length)) {
				uVar8 = 0;
				uVar6 = pUVar7.Length & 0xffffffff;
				do {
					__this_00 = pUVar7[uVar8];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar2) {
						if (__this_00 == null) goto LAB_02733398;
						iVar4 = UnityEngine_Video_VideoPlayer.get_audioOutputMode(__this_00);
						if (iVar4 != 0) {
							return false;
						}
					}
					uVar1 = (uint)pUVar7.Length;
					uVar6 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			x = this.clipAudio;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				if (this.clipAudio != null) {
					bVar2 = UnityEngine_AudioSource.get_isPlaying(this.clipAudio);
					if (!bVar2) {
						return true;
					}
					pUVar5 = this.clipAudio;
					if (pUVar5 != null) {
						if (pcRam0000000005e19830 == (code *)0x0) {
							pcRam0000000005e19830 = (code *)func_0x026009d0(&UNK_0117e31f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
						}
						uVar3 = (*pcRam0000000005e19830)(pUVar5);
						return (bool)uVar3;
					}
				}
		LAB_02733398:
				ThrowNullReferenceException();
			}
		}
		return true;
	}

	private void Start()
	{
		UnityEngine_Material_o **ppUVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		UnityEngine_MaterialPropertyBlock_o *pUVar6;
		UnityEngine_Texture2D_o *pUVar7;
		Wardraft_CargoPlane_Shop_BundleMonitor_o *pWVar8;
		System_Action_o *__this_00;
		UnityEngine_GameObject_o *pUVar9;
		UnityEngine_Material_o *pUVar10;
		int iVar11;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *in_x2;
		MethodInfo *pMVar12;
		UnityEngine_RenderTexture_array *pUVar13;
		UnityEngine_Object_o *pUVar14;
		UnityEngine_Renderer_o *pUVar15;
		Wardraft_CargoPlane_ConsoleButton_o *pWVar16;
		UnityEngine_AudioSource_o *source;
		UnityEngine_Transform_o *pUVar17;
		UnityEngine_RenderTexture_o *x;
		UnityEngine_Texture_o *pUVar18;
		float fVar19;
		float fVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		float fVar31;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Color_o value_01;

		pUVar6 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar6);
		this.mpb = pUVar6;
		func_0x026009b8(&this.mpb,pUVar6);
		pUVar6 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar6);
		this.ledMpb = pUVar6;
		func_0x026009b8(&this.ledMpb,pUVar6);
		pUVar7 = Wardraft_CargoPlane_Shop_BundleMonitor.DrawBoot(this,method_00);
		this.bootTex = pUVar7;
		pWVar8 = func_0x026009b8(&this.bootTex);
		pUVar7 = Wardraft_CargoPlane_Shop_BundleMonitor.DrawAudio(pWVar8,false,in_x2);
		this.audioOffTex = pUVar7;
		pWVar8 = func_0x026009b8(&this.audioOffTex);
		pUVar7 = Wardraft_CargoPlane_Shop_BundleMonitor.DrawAudio(pWVar8,true,in_x2);
		this.audioOnTex = pUVar7;
		func_0x026009b8(&this.audioOnTex);
		pUVar14 = this.audioLabel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar12 = 0x0;
		bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (bVar5) {
			pUVar15 = this.audioLabel;
			pUVar18 = this.audioOnTex;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_BundleMonitor.SetTex(pUVar15,pUVar18,pMVar12);
		}
		pWVar16 = this.audioButton;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar16,null);
		if (bVar5) {
			pWVar16 = this.audioButton;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleMonitor_ToggleAudio__);
			if (pWVar16 == null) goto LAB_0273394c;
			Wardraft_CargoPlane_ConsoleButton.add_Pressed(pWVar16,__this_00);
		}
		pUVar14 = this.clipAudio;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
		pMVar12 = extraout_x1_00;
		if (bVar5) {
			if (this.clipAudio == null) goto LAB_0273394c;
			UnityEngine_AudioSource.set_mute(this.clipAudio,true);
			if (this.clipAudio == null) goto LAB_0273394c;
			UnityEngine_AudioSource.Stop(this.clipAudio);
			pMVar12 = extraout_x1_01;
		}
		bVar5 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,pMVar12);
		pMVar12 = extraout_x1_02;
		if (bVar5) {
			pWVar16 = this.audioButton;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar16,null);
			if (bVar5) {
				if ((this.audioButton == null) || (pUVar9 = UnityEngine_Component.get_gameObject(this.audioButton), pUVar9 == null)) goto LAB_0273394c;
				UnityEngine_GameObject.SetActive(pUVar9,false);
			}
			pUVar14 = this.audioLabel;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
			pMVar12 = extraout_x1_03;
			if (bVar5) {
				if ((this.audioLabel == null) || (pUVar9 = UnityEngine_Component.get_gameObject(this.audioLabel), pUVar9 == null)) goto LAB_0273394c;
				UnityEngine_GameObject.SetActive(pUVar9,false);
				pMVar12 = extraout_x1_04;
			}
			Wardraft_CargoPlane_Shop_BundleMonitor.BuildPrice(this,pMVar12);
			pMVar12 = extraout_x1_05;
		}
		bVar5 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,pMVar12);
		pMVar12 = extraout_x1_06;
		if (bVar5) {
			if (this.bundle == null) goto LAB_0273394c;
			if (this.bundle.animatedAd != false) {
				pUVar14 = this.screen;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
				pMVar12 = extraout_x1_07;
				if (bVar5) {
					if (this.screen == null) goto LAB_0273394c;
					pUVar10 = UnityEngine_Renderer.get_sharedMaterial(this.screen);
					pUVar14 = func_0x02600c80(UnityEngine_Material_TypeInfo);
					UnityEngine_Material.ctor(pUVar14,pUVar10);
					if (pUVar14 == null) goto LAB_0273394c;
					UnityEngine_Object.set_name(pUVar14,"FaultlineAd");
					ppUVar1 = &this.adMat;
					this.adMat = pUVar14;
					func_0x026009b8(ppUVar1,pUVar14);
					if (this.adMat == null) goto LAB_0273394c;
					UnityEngine_Material.EnableKeyword(this.adMat,"_FAULTAD");
					if (*ppUVar1 == null) goto LAB_0273394c;
					UnityEngine_Material.SetFloat(*ppUVar1,"_FaultAd",1.0);
					pUVar10 = *ppUVar1;
					if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar11 = Wardraft_CargoPlane_Shop_BundleMonitor.FaultAdHeight;
					pUVar18 =  UnityEngine_Resources.Load<object>("Shop/T_FaultlineAdHeight", Method_UnityEngine_Resources_Load<Texture2D>__);
					if (pUVar10 == null) goto LAB_0273394c;
					UnityEngine_Material.SetTexture(pUVar10,iVar11,pUVar18);
					if (this.bundle == null) goto LAB_0273394c;
					pUVar7 = this.bundle.gunAtlas;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar7,null);
					if (bVar5) {
						pUVar10 = *ppUVar1;
						if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((this.bundle == null) || (pUVar10 == null)) goto LAB_0273394c;
						UnityEngine_Material.SetTexture(pUVar10,Wardraft_CargoPlane_Shop_BundleMonitor. GunAtlasId,this.bundle.gunAtlas);
					}
					pUVar10 = *ppUVar1;
					if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((this.bundle == null) || (pUVar10 == null)) goto LAB_0273394c;
					UnityEngine_Material.SetVector(pUVar10,Wardraft_CargoPlane_Shop_BundleMonitor.GunRectId,this.bundle.gunRect);
					if (this.screen == null) goto LAB_0273394c;
					UnityEngine_Renderer.set_sharedMaterial(this.screen,*ppUVar1);
					pMVar12 = extraout_x1_08;
				}
			}
		}
		bVar5 = Wardraft_CargoPlane_Shop_BundleMonitor.get_WithAudio(this,pMVar12);
		if (bVar5) {
			pUVar14 = this.clipAudio;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
			if (bVar5) {
				source = this.clipAudio;
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(source,0);
				if (this.clipAudio == null) {
		LAB_0273394c:
					ThrowNullReferenceException();
				}
				UnityEngine_AudioSource.set_dopplerLevel(this.clipAudio,0.0);
				if (this.clipAudio == null) goto LAB_0273394c;
				UnityEngine_AudioSource.set_playOnAwake(this.clipAudio,false);
			}
		}
		fVar31 = 0.35;
		fVar19 = this.p / 0.35;
		if (fVar19 < 0.0) {
			fVar19 = 0.0;
		}
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar17 = this.hood;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
		if (bVar5) {
			fVar20 = fVar19 * fVar19 * (3.0 - (fVar19 + fVar19));
			fVar19 = fVar20;
			if (1.0 < fVar20) {
				fVar19 = 1.0;
			}
			if (fVar20 < 0.0) {
				fVar19 = 0.0;
			}
			if (this.hood == null) goto LAB_02734c08;
			uVar21 = (this.hoodFoldedPos).x;
			uVar23 = (this.hoodFoldedPos).y;
			uVar27 = (this.hoodDeployedPos).x;
			uVar28 = (this.hoodDeployedPos).y;
			fVar20 = (this.hoodFoldedPos).z;
			value.x = (float)uVar21 + ((float)uVar27 - (float)uVar21) * fVar19;
			value.z = fVar20 + fVar19 * ((this.hoodDeployedPos).z - fVar20);
			value.y = (float)uVar23 + ((float)uVar28 - (float)uVar23) * fVar19;
			UnityEngine_Transform.set_localPosition(this.hood,value);
			uVar22 = (this.hoodFoldedEuler).x;
			uVar24 = (this.hoodFoldedEuler).y;
			fVar20 = (this.hoodFoldedEuler).z;
			uVar25 = (this.hoodDeployedEuler).x;
			uVar26 = (this.hoodDeployedEuler).y;
			pUVar17 = this.hood;
			euler.x = ((float)uVar22 + ((float)uVar25 - (float)uVar22) * fVar19) * 0.017453292;
			euler.z = (fVar20 + fVar19 * ((this.hoodDeployedEuler).z - fVar20)) * 0.017453292;
			euler.y = ((float)uVar24 + ((float)uVar26 - (float)uVar24) * fVar19) * 0.017453292;
			value_00 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			if (pUVar17 == null) goto LAB_02734c08;
			UnityEngine_Transform.set_localRotation(pUVar17,value_00);
		}
		pUVar14 = this.led;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (bVar5) {
			if (0.25 <= this.p) {
				if (0.85 <= this.p) {
					uVar30 = 0x3e4ccccd;
					uVar29 = 0x3f800000;
					fVar19 = fVar31;
				}
				else {
					uVar29 = 0x3f0ccccd;
					uVar30 = 0x3f800000;
					fVar19 = 0.08;
				}
			}
			else {
				uVar29 = 0x3d4ccccd;
				fVar19 = 0.04;
				uVar30 = uVar29;
			}
			if (this.led == null) goto LAB_02734c08;
			UnityEngine_Renderer.GetPropertyBlock(this.led,this.ledMpb);
			pUVar6 = this.ledMpb;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar6 == null) goto LAB_02734c08;
			value_01.g = (float)uVar29;
			value_01.r = (float)uVar30;
			value_01.a = 1.0;
			value_01.b = fVar19;
			UnityEngine_MaterialPropertyBlock.SetColor(pUVar6,Wardraft_CargoPlane_Shop_BundleMonitor.ColorId, value_01);
			if (this.led == null) goto LAB_02734c08;
			UnityEngine_Renderer.SetPropertyBlock(this.led,this.ledMpb);
		}
		pUVar14 = this.screen;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (!bVar5) {
			return;
		}
		fVar20 = (this.p + -0.4) / 0.45;
		fVar19 = fVar20;
		if (1.0 < fVar20) {
			fVar19 = 1.0;
		}
		if (fVar20 < 0.0) {
			fVar19 = 0.0;
		}
		if (this.screen == null) goto LAB_02734c08;
		UnityEngine_Renderer.GetPropertyBlock(this.screen,this.mpb);
		pUVar6 = this.mpb;
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar6 == null) goto LAB_02734c08;
		UnityEngine_MaterialPropertyBlock.SetFloat(pUVar6,Wardraft_CargoPlane_Shop_BundleMonitor.PowerId,fVar19);
		if (this.mpb == null) goto LAB_02734c08;
		UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,Wardraft_CargoPlane_Shop_BundleMonitor.BootId, this.bootFade);
		fVar20 = this.bootFade;
		bVar5 = false;
		bVar3 = true;
		bVar4 = false;
		if (fVar19 < 1.0) {
			bVar5 = false;
			bVar3 = false;
			bVar4 = true;
			if (!NAN(fVar19)) {
				bVar5 = fVar19 < 0.0;
				bVar3 = fVar19 == 0.0;
				bVar4 = false;
			}
		}
		fVar19 = (1.0 - fVar19) * 0.25;
		if (bVar3 || bVar5 != bVar4) {
			fVar19 = 0.0;
		}
		pUVar6 = this.mpb;
		bVar5 = false;
		bVar3 = true;
		bVar4 = false;
		if (fVar20 < 0.98) {
			bVar5 = false;
			bVar3 = false;
			bVar4 = true;
			if (!NAN(fVar20)) {
				bVar5 = fVar20 < 0.02;
				bVar3 = fVar20 == 0.02;
				bVar4 = false;
			}
		}
		if (bVar3 || bVar5 != bVar4) {
			fVar31 = 0.0;
		}
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar6 == null) goto LAB_02734c08;
		UnityEngine_MaterialPropertyBlock.SetFloat(pUVar6,Wardraft_CargoPlane_Shop_BundleMonitor.StaticId, fVar19 + fVar31);
		pUVar7 = this.bootTex;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar7,null);
		pMVar12 = extraout_x1_09;
		if (bVar5) {
			pUVar6 = this.mpb;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar6 == null) goto LAB_02734c08;
			UnityEngine_MaterialPropertyBlock.SetTexture(pUVar6,Wardraft_CargoPlane_Shop_BundleMonitor.BootTexId, this.bootTex);
			pMVar12 = extraout_x1_10;
		}
		bVar5 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,pMVar12);
		if (bVar5) {
			pUVar6 = this.mpb;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.bundle == null) || (pUVar6 == null)) goto LAB_02734c08;
			pUVar18 = this.bundle.adImage;
			iVar11 = Wardraft_CargoPlane_Shop_BundleMonitor.MainId;
		LAB_02734b20:
			UnityEngine_MaterialPropertyBlock.SetTexture(pUVar6,iVar11,pUVar18);
		}
		else {
			uVar2 = this.current;
			if ((-1 < (int)uVar2) && (pUVar13 = this.rts, pUVar13 != null)) {
				if ((uint)pUVar13.Length <= uVar2) {
		LAB_02734c0c:
					ThrowIndexOutOfRangeException();
				}
				x = pUVar13[uVar2];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar5) {
					pUVar6 = this.mpb;
					if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar13 = this.rts;
					if (pUVar13 == null) goto LAB_02734c08;
					if ((uint)pUVar13.Length <= (uint)this.current) goto LAB_02734c0c;
					if (pUVar6 == null) goto LAB_02734c08;
					pUVar18 = pUVar13[this.current];
					iVar11 = Wardraft_CargoPlane_Shop_BundleMonitor.MainId;
					goto LAB_02734b20;
				}
			}
		}
		pUVar15 = this.screen;
		if (pUVar15 != null) {
			pUVar6 = this.mpb;
			if (pcRam0000000005e1a1c0 == (code *)0x0) {
				pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a1c0)(pUVar15,pUVar6);
			return;
		}
		LAB_02734c08:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		System_Action_o *__this_00;
		Wardraft_CargoPlane_Shop_BundleMonitor_o **ppWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		ulong uVar6;
		Wardraft_CargoPlane_ConsoleButton_o *pWVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_RenderTexture_o *__this_01;
		Wardraft_CargoPlane_Shop_BundleMonitor_o *x;
		UnityEngine_RenderTexture_array *pUVar9;
		ulong uVar10;

		pWVar7 = this.audioButton;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pWVar7,null);
		method_00 = extraout_x1_00;
		if (bVar4) {
			pWVar7 = this.audioButton;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleMonitor_ToggleAudio__);
			if (pWVar7 == null) {
		LAB_02734eb0:
				ThrowNullReferenceException();
			}
			Wardraft_CargoPlane_ConsoleButton.remove_Pressed(pWVar7,__this_00);
			method_00 = extraout_x1_01;
		}
		Wardraft_CargoPlane_Shop_BundleMonitor.StopVideo(this,method_00);
		pUVar8 = this.adMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar4) {
			pUVar8 = this.adMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar8);
		}
		pUVar9 = this.rts;
		if ((pUVar9 != null) && (0 < (int)pUVar9.Length)) {
			uVar10 = 0;
			uVar6 = pUVar9.Length & 0xffffffff;
			do {
				__this_01 = pUVar9[uVar10];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (bVar4) {
					if (__this_01 == null) goto LAB_02734eb0;
					UnityEngine_RenderTexture.Release(__this_01);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(__this_01);
				}
				uVar2 = (uint)pUVar9.Length;
				uVar6 = (ulong)uVar2;
				uVar10 = uVar10 + 1;
			} while ((long)uVar10 < (long)(int)uVar2);
		}
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_CargoPlane_Shop_BundleMonitor._Playing_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(x,this);
		if (bVar4) {
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar5 = &Wardraft_CargoPlane_Shop_BundleMonitor. _Playing_k__BackingField;
			*ppWVar5 = 0x0;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar3 = '\x01';
					bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar4) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
						cVar3 = ExclusiveMonitorsStatus();
					}
				} while (cVar3 != '\0');
			}
			return;
		}
		return;
	}

	private static void SetTex(Renderer r, Texture t)
	{
		UnityEngine_MaterialPropertyBlock_o *this;

		this =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(this);
		if (r != null) {
			UnityEngine_Renderer.GetPropertyBlock(r,this);
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this != null) {
				UnityEngine_MaterialPropertyBlock.SetTexture(this,Wardraft_CargoPlane_Shop_BundleMonitor.MainId,t);
				if (pcRam0000000005e1a1c0 == (code *)0x0) {
					pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1c0)(r,this);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private Texture2D DrawBoot()
	{
		int width;
		int height;
		System_String_o *value;
		bool bVar1;
		Wardraft_CargoPlane_Shop_PixelFont_Canvas_o *__this_00;
		UnityEngine_Texture_o *__this_01;
		MethodInfo *extraout_x1;
		System_String_o **ppSVar2;
		Wardraft_Arsenal_BundleDefinition_o *x;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_Shop_PixelFont_Canvas_TypeInfo,method);
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.ctor(__this_00,0x140,0xb4,(UnityEngine_Color32_o)0xff080a06);
		if (__this_00 == null) {
		LAB_02733a9c:
			ThrowNullReferenceException();
		}
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.Frame(__this_00,6,6,0x134,0xa8,2,(UnityEngine_Color32_o)0xff557846);
		x = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.bundle == null) goto LAB_02733a9c;
			ppSVar2 = &this.bundle.title;
		}
		else {
			ppSVar2 = &"GORE BUNDLE";
		}
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.TextCentered(__this_00,0xa0,0x68,*ppSVar2,3,(UnityEngine_Color32_o)0xffaae696);
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.Scanlines(__this_00,2,6);
		value = "BundleBoot";
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(0x0,null);
		if (!bVar1) {
			width = __this_00.w;
			height = __this_00.h;
			__this_01 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
			UnityEngine_Texture2D.ctor(__this_01,width,height,4,true);
			if (__this_01 != null) {
				UnityEngine_Object.set_name(__this_01,value);
				UnityEngine_Texture.set_filterMode(__this_01,2);
				UnityEngine_Texture.set_wrapMode(__this_01,1);
				UnityEngine_Texture.set_anisoLevel(__this_01,4);
				UnityEngine_Texture.set_mipMapBias(__this_01,-0.3);
				UnityEngine_Texture2D.SetPixels32(__this_01,__this_00.px);
				UnityEngine_Texture2D.Apply(__this_01,true,false);
				return __this_01;
			}
		}
		ThrowNullReferenceException();
	}

	private Texture2D DrawAudio(bool on)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		bool bVar3;
		Wardraft_CargoPlane_Shop_PixelFont_Canvas_o *__this_00;
		UnityEngine_Texture_o *__this_01;
		System_String_o *value;
		int iVar4;
		int iVar5;
		UnityEngine_Color32_o c;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_Shop_PixelFont_Canvas_TypeInfo);
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.ctor(__this_00,0x40,0x20,(UnityEngine_Color32_o)0xff141614);
		if (on) {
			if (__this_00 == null) {
		LAB_02733bd8:
				ThrowNullReferenceException();
			}
			Wardraft_CargoPlane_Shop_PixelFont_Canvas.Icon(__this_00,8,0x1a,true,3,(UnityEngine_Color32_o)0xffaae696);
			iVar4 = 0x10;
			iVar5 = 3;
			uVar2 = 0xffaae696;
		}
		else {
			if (__this_00 == null) goto LAB_02733bd8;
			Wardraft_CargoPlane_Shop_PixelFont_Canvas.Icon(__this_00,8,0x1a,false,3,(UnityEngine_Color32_o)0xff787d78);
			iVar4 = 3;
			iVar5 = 0x12;
			uVar2 = 0xff1e28aa;
		}
		c.r = 0;
		c.g = 0;
		c.b = 0;
		c.a = 0;
		c.rgba = uVar2;
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.Fill(__this_00,0x28,8,iVar4,iVar5,c);
		ppSVar1 = &"AudioOn";
		if (!on) {
			ppSVar1 = &"AudioOff";
		}
		value = *ppSVar1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(0x0,null);
		if (!bVar3) {
			iVar4 = __this_00.w;
			iVar5 = __this_00.h;
			__this_01 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
			UnityEngine_Texture2D.ctor(__this_01,iVar4,iVar5,4,true);
			if (__this_01 != null) {
				UnityEngine_Object.set_name(__this_01,value);
				UnityEngine_Texture.set_filterMode(__this_01,2);
				UnityEngine_Texture.set_wrapMode(__this_01,1);
				UnityEngine_Texture.set_anisoLevel(__this_01,4);
				UnityEngine_Texture.set_mipMapBias(__this_01,-0.3);
				UnityEngine_Texture2D.SetPixels32(__this_01,__this_00.px);
				UnityEngine_Texture2D.Apply(__this_01,true,false);
				return __this_01;
			}
		}
		ThrowNullReferenceException();
	}

	public void SetOn(bool on)
	{
		uint i;
		UnityEngine_Texture2D_o **ppUVar1;
		bool bVar2;
		Wardraft_CargoPlane_Shop_BundleMonitor_o **ppWVar3;
		UnityEngine_AudioSource_o *pUVar4;
		System_String_o *b;
		System_String_o *a;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar5;
		MethodInfo *pMVar6;
		MethodInfo *in_x3;
		byte bVar7;
		UnityEngine_Video_VideoPlayer_array *pUVar8;
		UnityEngine_Video_VideoPlayer_o *__this_00;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_Renderer_o *pUVar10;
		Wardraft_CargoPlane_Shop_BundleMonitor_o *pWVar11;
		UnityEngine_Texture_o *pUVar12;

		if (this.target != on) {
			this.target = on;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_CargoPlane_Shop_BundleMonitor. _Playing_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			if (!on) {
				bVar2 = UnityEngine_Object.op_Equality(pWVar11,this);
				if (bVar2) {
					if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppWVar3 = &Wardraft_CargoPlane_Shop_BundleMonitor. _Playing_k__BackingField;
					*ppWVar3 = 0x0;
					func_0x026009b8(ppWVar3,0);
				}
				if (this.audioOn != false) {
					bVar7 = this.audioOn;
					if (this.target == false) {
						if ((bool)bVar7 == false) {
							return;
						}
						bVar7 = 1;
					}
					this.audioOn = (bool)(bVar7 ^ 1);
					pUVar9 = this.audioLabel;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar6 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
					pMVar5 = extraout_x1_01;
					if (bVar2) {
						pUVar10 = this.audioLabel;
						ppUVar1 = &this.audioOffTex;
						if (this.audioOn != false) {
							ppUVar1 = &this.audioOnTex;
						}
						pUVar12 = *ppUVar1;
						if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_Shop_BundleMonitor.SetTex(pUVar10,pUVar12,pMVar6);
						pMVar5 = extraout_x1_02;
					}
					bVar2 = Wardraft_CargoPlane_Shop_BundleMonitor.get_WithAudio(this,pMVar5);
					if (bVar2) {
						pUVar9 = this.clipAudio;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
						if (bVar2) {
							pUVar4 = this.clipAudio;
							bVar2 = this.audioOn;
							if (pcRam0000000005e19838 == (code *)0x0) {
								pcRam0000000005e19838 = (code *)func_0x026009d0(&UNK_01162c0f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
							}
							(*pcRam0000000005e19838)(pUVar4,bVar2 == false);
							return;
						}
					}
					return;
				}
				return;
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar11,null);
			if (bVar2) {
				if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar11 = Wardraft_CargoPlane_Shop_BundleMonitor. _Playing_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pMVar5 = 0x0;
				bVar2 = UnityEngine_Object.op_Inequality(pWVar11,this);
				if (bVar2) {
					if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_CargoPlane_Shop_BundleMonitor. _Playing_k__BackingField;
					if (pWVar11 == null) goto LAB_027352d0;
					Wardraft_CargoPlane_Shop_BundleMonitor.SetOn(pWVar11,false,pMVar5);
				}
			}
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar3 = &Wardraft_CargoPlane_Shop_BundleMonitor. _Playing_k__BackingField;
			*ppWVar3 = this;
			func_0x026009b8(ppWVar3,this);
			this.audioOn = true;
			bVar2 = Wardraft_CargoPlane_Shop_BundleMonitor.get_WithAudio(this,method_00);
			if (bVar2) {
				pUVar9 = this.clipAudio;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
				if (bVar2) {
					if (this.clipAudio == null) {
		LAB_027352d0:
						ThrowNullReferenceException();
					}
					UnityEngine_AudioSource.set_mute(this.clipAudio,false);
				}
			}
			pUVar9 = this.audioLabel;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar6 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
			pMVar5 = extraout_x1;
			if (bVar2) {
				pUVar10 = this.audioLabel;
				pUVar12 = this.audioOnTex;
				if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Shop_BundleMonitor.SetTex(pUVar10,pUVar12,pMVar6);
				pMVar5 = extraout_x1_00;
			}
			bVar2 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,pMVar5);
			if (!bVar2) {
				bVar2 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasClips(this,method_01);
				if (!bVar2) {
					return;
				}
				Wardraft_CargoPlane_Shop_BundleMonitor.EnsurePlayers(this,method_02);
				this.clipIndex = 0;
				Wardraft_CargoPlane_Shop_BundleMonitor.Prep(this,0,0,in_x3);
				i = this.clipIndex + 1;
				pUVar8 = this.players;
				if (pUVar8 != null) {
					__this_00 = pUVar8[1];
					b = Wardraft_CargoPlane_Shop_BundleMonitor.Url(this,i,(ulong)i);
					if (__this_00 != null) {
						a = UnityEngine_Video_VideoPlayer.get_url(__this_00);
						bVar2 = System_String.op_Inequality(a,b);
						if (bVar2) {
							UnityEngine_Video_VideoPlayer.set_url(__this_00,b);
						}
						if (pcRam0000000005e1e4e0 == (code *)0x0) {
							pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
						}
						(*pcRam0000000005e1e4e0)(__this_00);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Update()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_Renderer_o *pUVar5;
		int nameID;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar6;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_08;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_09;
		MethodInfo *method_03;
		MethodInfo *method_04;
		UnityEngine_Texture_o *value;
		MethodInfo *in_x2;
		UnityEngine_RenderTexture_array *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_MaterialPropertyBlock_o *pUVar9;
		UnityEngine_Texture2D_o *x;
		UnityEngine_RenderTexture_o *x_00;
		UnityEngine_Object_o *pUVar10;
		TMPro_TextMeshPro_o *x_01;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		float fVar23;
		float fVar24;
		undefined4 uVar25;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Color_o value_02;

		fVar23 = this.p;
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo,method);
			method = extraout_x1_02;
		}
		fVar14 = Wardraft_CargoPlane_Shop_BundleMonitor.FreezeProgress;
		if (0.0 <= fVar14) {
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo,method);
				fVar14 = Wardraft_CargoPlane_Shop_BundleMonitor.FreezeProgress;
			}
		}
		else {
			fVar24 = this.p;
			fVar11 = 0.0;
			if (this.target != false) {
				fVar11 = 1.0;
			}
			fVar15 = UnityEngine_Time.get_deltaTime();
			fVar14 = this.deploySeconds;
			if (this.deploySeconds <= 0.05) {
				fVar14 = 0.05;
			}
			fVar15 = fVar15 / fVar14;
			fVar14 = fVar15;
			if (fVar11 - fVar24 < 0.0) {
				fVar14 = -fVar15;
			}
			fVar14 = fVar24 + fVar14;
			if (ABS(fVar11 - fVar24) <= fVar15) {
				fVar14 = fVar11;
			}
		}
		this.p = fVar14;
		if ((fVar23 < 0.02) && (0.02 <= fVar14)) {
			Wardraft_CargoPlane_Shop_BundleMonitor.Play(this,this.servo,0.55,in_x2);
		}
		if ((fVar23 < 0.36) && (0.36 <= this.p)) {
			Wardraft_CargoPlane_Shop_BundleMonitor.Play(this,this.relay,0.6,in_x2);
		}
		if (((0.34 < fVar23) && (this.p <= 0.34)) && (this.target == false)) {
			Wardraft_CargoPlane_Shop_BundleMonitor.Play(this,this.relay,0.45,in_x2);
		}
		if (((0.82 < fVar23) && (this.p <= 0.82)) && (this.target == false)) {
			Wardraft_CargoPlane_Shop_BundleMonitor.Play(this,this.powerDown,0.5,in_x2);
		}
		if (((0.6 < fVar23) && (this.p <= 0.6)) && (this.target == false)) {
			Wardraft_CargoPlane_Shop_BundleMonitor.Play(this,this.servo,0.45,in_x2);
		}
		pUVar10 = this.hum;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
		pMVar6 = extraout_x1_03;
		if (bVar4) {
			fVar14 = (this.p + -0.4) / 0.4;
			fVar23 = fVar14 * 0.22;
			if (fVar14 < 0.0) {
				fVar23 = 0.0;
			}
			if (0.001 < fVar23) {
				if (this.hum == null) goto LAB_027358f8;
				bVar4 = UnityEngine_AudioSource.get_isPlaying(this.hum);
				if (!bVar4) {
					if (this.hum == null) goto LAB_027358f8;
					UnityEngine_AudioSource.Play(this.hum);
				}
			}
			if (this.hum == null) {
		LAB_027358f8:
				ThrowNullReferenceException();
			}
			UnityEngine_AudioSource.set_volume(this.hum,fVar23);
			pMVar6 = extraout_x1_04;
			if (fVar23 <= 0.001) {
				if (this.hum == null) goto LAB_027358f8;
				bVar4 = UnityEngine_AudioSource.get_isPlaying(this.hum);
				pMVar6 = extraout_x1_05;
				if (bVar4) {
					if (this.hum == null) goto LAB_027358f8;
					UnityEngine_AudioSource.Stop(this.hum);
					pMVar6 = extraout_x1_06;
				}
			}
		}
		if ((this.p < 1.0) || (this.target == false)) {
			this.onSince = -1.0;
			if (this.target == false) goto LAB_027357d4;
		}
		else {
			fVar23 = this.onSince;
			if (fVar23 < 0.0) {
				fVar23 = UnityEngine_Time.get_time();
				this.onSince = fVar23;
				pMVar6 = extraout_x1_07;
			}
			if (this.target != false) {
				if (((0.0 <= fVar23) && (fVar23 = UnityEngine_Time.get_time(), pMVar6 = method_00, this.bootHoldSeconds <= fVar23 - this.onSince)) && (this.playing == false)) {
					bVar4 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,method_00);
					if (bVar4) {
						this.playing = true;
						pMVar6 = method_01;
					}
					else {
						Wardraft_CargoPlane_Shop_BundleMonitor.StartClips(this,method_01);
						pMVar6 = extraout_x1_08;
					}
				}
				if (this.target != false) goto LAB_027357f8;
			}
		LAB_027357d4:
			if (this.playing != false) {
				bVar4 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,pMVar6);
				if (bVar4) {
					this.playing = false;
					pMVar6 = method_02;
				}
				else {
					Wardraft_CargoPlane_Shop_BundleMonitor.StopVideo(this,method_02);
					pMVar6 = extraout_x1_09;
				}
			}
		}
		LAB_027357f8:
		if (((this.p <= 0.0) && (this.target == false)) && (this.players != null)) {
			Wardraft_CargoPlane_Shop_BundleMonitor.StopVideo(this,pMVar6);
		}
		pUVar10 = this.adMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if ((bVar4) && (0.4 < this.p)) {
			Wardraft_CargoPlane_Shop_BundleMonitor.Finger(this,method_03);
		}
		x_01 = this.priceText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x_01,null);
		if (bVar4) {
			Wardraft_CargoPlane_Shop_BundleMonitor.UpdatePrice(this,method_04);
		}
		fVar14 = this.bootFade;
		fVar23 = 1.0;
		if (this.playing != false) {
			fVar23 = 0.0;
		}
		fVar24 = UnityEngine_Time.get_deltaTime();
		fVar11 = fVar24 * 4.0;
		if (fVar23 - fVar14 < 0.0) {
			fVar11 = -(fVar24 * 4.0);
		}
		fVar11 = fVar14 + fVar11;
		if (ABS(fVar23 - fVar14) <= fVar24 * 4.0) {
			fVar11 = fVar23;
		}
		this.bootFade = fVar11;
		fVar14 = 0.35;
		fVar23 = this.p / 0.35;
		if (fVar23 < 0.0) {
			fVar23 = 0.0;
		}
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar8 = this.hood;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar4) {
			fVar11 = fVar23 * fVar23 * (3.0 - (fVar23 + fVar23));
			fVar23 = fVar11;
			if (1.0 < fVar11) {
				fVar23 = 1.0;
			}
			if (fVar11 < 0.0) {
				fVar23 = 0.0;
			}
			if (this.hood == null) goto LAB_02734c08;
			uVar12 = (this.hoodFoldedPos).x;
			uVar16 = (this.hoodFoldedPos).y;
			uVar20 = (this.hoodDeployedPos).x;
			uVar21 = (this.hoodDeployedPos).y;
			fVar11 = (this.hoodFoldedPos).z;
			value_00.x = (float)uVar12 + ((float)uVar20 - (float)uVar12) * fVar23;
			value_00.z = fVar11 + fVar23 * ((this.hoodDeployedPos).z - fVar11);
			value_00.y = (float)uVar16 + ((float)uVar21 - (float)uVar16) * fVar23;
			UnityEngine_Transform.set_localPosition(this.hood,value_00);
			uVar13 = (this.hoodFoldedEuler).x;
			uVar17 = (this.hoodFoldedEuler).y;
			fVar11 = (this.hoodFoldedEuler).z;
			uVar18 = (this.hoodDeployedEuler).x;
			uVar19 = (this.hoodDeployedEuler).y;
			pUVar8 = this.hood;
			euler.x = ((float)uVar13 + ((float)uVar18 - (float)uVar13) * fVar23) * 0.017453292;
			euler.z = (fVar11 + fVar23 * ((this.hoodDeployedEuler).z - fVar11)) * 0.017453292;
			euler.y = ((float)uVar17 + ((float)uVar19 - (float)uVar17) * fVar23) * 0.017453292;
			value_01 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			if (pUVar8 == null) goto LAB_02734c08;
			UnityEngine_Transform.set_localRotation(pUVar8,value_01);
		}
		pUVar10 = this.led;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar4) {
			if (0.25 <= this.p) {
				if (0.85 <= this.p) {
					uVar25 = 0x3e4ccccd;
					uVar22 = 0x3f800000;
					fVar23 = fVar14;
				}
				else {
					uVar22 = 0x3f0ccccd;
					uVar25 = 0x3f800000;
					fVar23 = 0.08;
				}
			}
			else {
				uVar22 = 0x3d4ccccd;
				fVar23 = 0.04;
				uVar25 = uVar22;
			}
			if (this.led == null) goto LAB_02734c08;
			UnityEngine_Renderer.GetPropertyBlock(this.led,this.ledMpb);
			pUVar9 = this.ledMpb;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar9 == null) goto LAB_02734c08;
			value_02.g = (float)uVar22;
			value_02.r = (float)uVar25;
			value_02.a = 1.0;
			value_02.b = fVar23;
			UnityEngine_MaterialPropertyBlock.SetColor(pUVar9,Wardraft_CargoPlane_Shop_BundleMonitor.ColorId, value_02);
			if (this.led == null) goto LAB_02734c08;
			UnityEngine_Renderer.SetPropertyBlock(this.led,this.ledMpb);
		}
		pUVar10 = this.screen;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (!bVar4) {
			return;
		}
		fVar11 = (this.p + -0.4) / 0.45;
		fVar23 = fVar11;
		if (1.0 < fVar11) {
			fVar23 = 1.0;
		}
		if (fVar11 < 0.0) {
			fVar23 = 0.0;
		}
		if (this.screen == null) goto LAB_02734c08;
		UnityEngine_Renderer.GetPropertyBlock(this.screen,this.mpb);
		pUVar9 = this.mpb;
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar9 == null) goto LAB_02734c08;
		UnityEngine_MaterialPropertyBlock.SetFloat(pUVar9,Wardraft_CargoPlane_Shop_BundleMonitor.PowerId,fVar23);
		if (this.mpb == null) goto LAB_02734c08;
		UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,Wardraft_CargoPlane_Shop_BundleMonitor.BootId, this.bootFade);
		fVar11 = this.bootFade;
		bVar4 = false;
		bVar2 = true;
		bVar3 = false;
		if (fVar23 < 1.0) {
			bVar4 = false;
			bVar2 = false;
			bVar3 = true;
			if (!NAN(fVar23)) {
				bVar4 = fVar23 < 0.0;
				bVar2 = fVar23 == 0.0;
				bVar3 = false;
			}
		}
		fVar23 = (1.0 - fVar23) * 0.25;
		if (bVar2 || bVar4 != bVar3) {
			fVar23 = 0.0;
		}
		pUVar9 = this.mpb;
		bVar4 = false;
		bVar2 = true;
		bVar3 = false;
		if (fVar11 < 0.98) {
			bVar4 = false;
			bVar2 = false;
			bVar3 = true;
			if (!NAN(fVar11)) {
				bVar4 = fVar11 < 0.02;
				bVar2 = fVar11 == 0.02;
				bVar3 = false;
			}
		}
		if (bVar2 || bVar4 != bVar3) {
			fVar14 = 0.0;
		}
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar9 == null) goto LAB_02734c08;
		UnityEngine_MaterialPropertyBlock.SetFloat(pUVar9,Wardraft_CargoPlane_Shop_BundleMonitor.StaticId, fVar23 + fVar14);
		x = this.bootTex;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		pMVar6 = extraout_x1;
		if (bVar4) {
			pUVar9 = this.mpb;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar9 == null) goto LAB_02734c08;
			UnityEngine_MaterialPropertyBlock.SetTexture(pUVar9,Wardraft_CargoPlane_Shop_BundleMonitor.BootTexId, this.bootTex);
			pMVar6 = extraout_x1_00;
		}
		bVar4 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,pMVar6);
		if (bVar4) {
			pUVar9 = this.mpb;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.bundle == null) || (pUVar9 == null)) goto LAB_02734c08;
			value = this.bundle.adImage;
			nameID = Wardraft_CargoPlane_Shop_BundleMonitor.MainId;
		LAB_02734b20:
			UnityEngine_MaterialPropertyBlock.SetTexture(pUVar9,nameID,value);
		}
		else {
			uVar1 = this.current;
			if ((-1 < (int)uVar1) && (pUVar7 = this.rts, pUVar7 != null)) {
				if ((uint)pUVar7.Length <= uVar1) {
		LAB_02734c0c:
					ThrowIndexOutOfRangeException();
				}
				x_00 = pUVar7[uVar1];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar4) {
					pUVar9 = this.mpb;
					if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar7 = this.rts;
					if (pUVar7 == null) goto LAB_02734c08;
					if ((uint)pUVar7.Length <= (uint)this.current) goto LAB_02734c0c;
					if (pUVar9 == null) goto LAB_02734c08;
					value = pUVar7[this.current];
					nameID = Wardraft_CargoPlane_Shop_BundleMonitor.MainId;
					goto LAB_02734b20;
				}
			}
		}
		pUVar5 = this.screen;
		if (pUVar5 != null) {
			pUVar9 = this.mpb;
			if (pcRam0000000005e1a1c0 == (code *)0x0) {
				pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a1c0)(pUVar5,pUVar9);
			return;
		}
		LAB_02734c08:
		ThrowNullReferenceException();
	}

	private void Play(AudioClip c, float vol)
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		undefined8 *puVar4;
		undefined8 uVar5;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_ILogger_o *pUVar9;
		UnityEngine_Object_o *x;
		undefined4 in_register_00005004;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(c,null);
		if (bVar2) {
			x = this.sfx;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				pUVar3 = this.sfx;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(c,null);
				if (!bVar2) {
					if (pcRam0000000005e19730 == (code *)0x0) {
						pcRam0000000005e19730 = (code *)func_0x026009d0(&UNK_01179657 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e19730)(CONCAT44(in_register_00005004,vol),pUVar3,c);
					return;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = "PlayOneShot was called with a null AudioClip.";
				uVar5 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar5 = extraout_x1_00;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar9 = UnityEngine_Debug.s_Logger;
				lVar6 = *(long *)pUVar9;
				uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
							goto LAB_05439808;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pUVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
				(*(code *)*puVar4)(pUVar9,2,pSVar1,puVar4[1]);
				return;
			}
		}
		return;
	}

	private void Apply(bool force)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_Renderer_o *pUVar5;
		int nameID;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		UnityEngine_Texture_o *value;
		UnityEngine_RenderTexture_array *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_MaterialPropertyBlock_o *pUVar9;
		UnityEngine_Texture2D_o *x;
		UnityEngine_RenderTexture_o *x_00;
		float fVar10;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Color_o value_02;

		fVar22 = 0.35;
		fVar10 = this.p / 0.35;
		if (fVar10 < 0.0) {
			fVar10 = 0.0;
		}
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar7 = this.hood;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar4) {
			fVar11 = fVar10 * fVar10 * (3.0 - (fVar10 + fVar10));
			fVar10 = fVar11;
			if (1.0 < fVar11) {
				fVar10 = 1.0;
			}
			if (fVar11 < 0.0) {
				fVar10 = 0.0;
			}
			if (this.hood == null) goto LAB_02734c08;
			uVar12 = (this.hoodFoldedPos).x;
			uVar14 = (this.hoodFoldedPos).y;
			uVar18 = (this.hoodDeployedPos).x;
			uVar19 = (this.hoodDeployedPos).y;
			fVar11 = (this.hoodFoldedPos).z;
			value_00.x = (float)uVar12 + ((float)uVar18 - (float)uVar12) * fVar10;
			value_00.z = fVar11 + fVar10 * ((this.hoodDeployedPos).z - fVar11);
			value_00.y = (float)uVar14 + ((float)uVar19 - (float)uVar14) * fVar10;
			UnityEngine_Transform.set_localPosition(this.hood,value_00);
			uVar13 = (this.hoodFoldedEuler).x;
			uVar15 = (this.hoodFoldedEuler).y;
			fVar11 = (this.hoodFoldedEuler).z;
			uVar16 = (this.hoodDeployedEuler).x;
			uVar17 = (this.hoodDeployedEuler).y;
			pUVar7 = this.hood;
			euler.x = ((float)uVar13 + ((float)uVar16 - (float)uVar13) * fVar10) * 0.017453292;
			euler.z = (fVar11 + fVar10 * ((this.hoodDeployedEuler).z - fVar11)) * 0.017453292;
			euler.y = ((float)uVar15 + ((float)uVar17 - (float)uVar15) * fVar10) * 0.017453292;
			value_01 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			if (pUVar7 == null) goto LAB_02734c08;
			UnityEngine_Transform.set_localRotation(pUVar7,value_01);
		}
		pUVar8 = this.led;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar4) {
			if (0.25 <= this.p) {
				if (0.85 <= this.p) {
					uVar21 = 0x3e4ccccd;
					uVar20 = 0x3f800000;
					fVar10 = fVar22;
				}
				else {
					uVar20 = 0x3f0ccccd;
					uVar21 = 0x3f800000;
					fVar10 = 0.08;
				}
			}
			else {
				uVar20 = 0x3d4ccccd;
				fVar10 = 0.04;
				uVar21 = uVar20;
			}
			if (this.led == null) goto LAB_02734c08;
			UnityEngine_Renderer.GetPropertyBlock(this.led,this.ledMpb);
			pUVar9 = this.ledMpb;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar9 == null) goto LAB_02734c08;
			value_02.g = (float)uVar20;
			value_02.r = (float)uVar21;
			value_02.a = 1.0;
			value_02.b = fVar10;
			UnityEngine_MaterialPropertyBlock.SetColor(pUVar9,Wardraft_CargoPlane_Shop_BundleMonitor.ColorId, value_02);
			if (this.led == null) goto LAB_02734c08;
			UnityEngine_Renderer.SetPropertyBlock(this.led,this.ledMpb);
		}
		pUVar8 = this.screen;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (!bVar4) {
			return;
		}
		fVar11 = (this.p + -0.4) / 0.45;
		fVar10 = fVar11;
		if (1.0 < fVar11) {
			fVar10 = 1.0;
		}
		if (fVar11 < 0.0) {
			fVar10 = 0.0;
		}
		if (this.screen == null) goto LAB_02734c08;
		UnityEngine_Renderer.GetPropertyBlock(this.screen,this.mpb);
		pUVar9 = this.mpb;
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar9 == null) goto LAB_02734c08;
		UnityEngine_MaterialPropertyBlock.SetFloat(pUVar9,Wardraft_CargoPlane_Shop_BundleMonitor.PowerId,fVar10);
		if (this.mpb == null) goto LAB_02734c08;
		UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,Wardraft_CargoPlane_Shop_BundleMonitor.BootId, this.bootFade);
		fVar11 = this.bootFade;
		bVar4 = false;
		bVar2 = true;
		bVar3 = false;
		if (fVar10 < 1.0) {
			bVar4 = false;
			bVar2 = false;
			bVar3 = true;
			if (!NAN(fVar10)) {
				bVar4 = fVar10 < 0.0;
				bVar2 = fVar10 == 0.0;
				bVar3 = false;
			}
		}
		fVar10 = (1.0 - fVar10) * 0.25;
		if (bVar2 || bVar4 != bVar3) {
			fVar10 = 0.0;
		}
		pUVar9 = this.mpb;
		bVar4 = false;
		bVar2 = true;
		bVar3 = false;
		if (fVar11 < 0.98) {
			bVar4 = false;
			bVar2 = false;
			bVar3 = true;
			if (!NAN(fVar11)) {
				bVar4 = fVar11 < 0.02;
				bVar2 = fVar11 == 0.02;
				bVar3 = false;
			}
		}
		if (bVar2 || bVar4 != bVar3) {
			fVar22 = 0.0;
		}
		if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pUVar9 == null) goto LAB_02734c08;
		UnityEngine_MaterialPropertyBlock.SetFloat(pUVar9,Wardraft_CargoPlane_Shop_BundleMonitor.StaticId, fVar10 + fVar22);
		x = this.bootTex;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		method_00 = extraout_x1;
		if (bVar4) {
			pUVar9 = this.mpb;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar9 == null) goto LAB_02734c08;
			UnityEngine_MaterialPropertyBlock.SetTexture(pUVar9,Wardraft_CargoPlane_Shop_BundleMonitor.BootTexId, this.bootTex);
			method_00 = extraout_x1_00;
		}
		bVar4 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,method_00);
		if (bVar4) {
			pUVar9 = this.mpb;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.bundle == null) || (pUVar9 == null)) goto LAB_02734c08;
			value = this.bundle.adImage;
			nameID = Wardraft_CargoPlane_Shop_BundleMonitor.MainId;
		LAB_02734b20:
			UnityEngine_MaterialPropertyBlock.SetTexture(pUVar9,nameID,value);
		}
		else {
			uVar1 = this.current;
			if ((-1 < (int)uVar1) && (pUVar6 = this.rts, pUVar6 != null)) {
				if ((uint)pUVar6.Length <= uVar1) {
		LAB_02734c0c:
					ThrowIndexOutOfRangeException();
				}
				x_00 = pUVar6[uVar1];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar4) {
					pUVar9 = this.mpb;
					if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar6 = this.rts;
					if (pUVar6 == null) goto LAB_02734c08;
					if ((uint)pUVar6.Length <= (uint)this.current) goto LAB_02734c0c;
					if (pUVar9 == null) goto LAB_02734c08;
					value = pUVar6[this.current];
					nameID = Wardraft_CargoPlane_Shop_BundleMonitor.MainId;
					goto LAB_02734b20;
				}
			}
		}
		pUVar5 = this.screen;
		if (pUVar5 != null) {
			pUVar9 = this.mpb;
			if (pcRam0000000005e1a1c0 == (code *)0x0) {
				pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a1c0)(pUVar5,pUVar9);
			return;
		}
		LAB_02734c08:
		ThrowNullReferenceException();
	}

	private static float Smooth(float t)
	{
		return t * t * (3.0 - (t + t));
	}

	private void Finger()
	{
		uint uVar1;
		float fVar2;
		bool bVar3;
		bool bVar4;
		float fVar5;
		float fVar6;
		bool bVar7;
		System_Nullable_Vector3__o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Mesh_o *__this_01;
		UnityEngine_Transform_o *pUVar8;
		System_IndexOutOfRangeException_o *__this_02;
		System_String_o *message;
		undefined8 uVar9;
		ulong uVar10;
		System_Boolean_array *pSVar11;
		UnityEngine_Vector3_array *pUVar12;
		UnityEngine_Material_o *__this_03;
		long lVar13;
		int iVar14;
		float fVar15;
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
		UnityEngine_Vector4_o value;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		float fStack_b8;
		UnityEngine_Bounds_o UStack_a8;

		__this_00 = &Wardraft_CargoPlane_HoloPoke.TestTip;
		if (__this_00.hasValue == false) {
			Wardraft_CargoPlane_HoloPoke.GatherTips(this.tips,this.tipOn,this.tipLeft);
		}
		else {
			pSVar11 = this.tipOn;
			if (pSVar11 == null) goto LAB_02735e40;
			uVar1 = (uint)pSVar11.Length;
			if (0 < (long)((ulong)uVar1 << 0x20)) {
				uVar10 = 0;
				do {
					if (uVar1 <= uVar10) goto LAB_02735f54;
					pSVar11[uVar10] = false;
					uVar10 = uVar10 + 1;
				} while ((long)uVar10 < (long)(int)uVar1);
			}
			pUVar12 = this.tips;
			UVar26 = System_Nullable<Vector3>.get_Value(__this_00,Method_System_Nullable<Vector3>_get_Value__);
			if (pUVar12 == null) goto LAB_02735e40;
			if ((int)pUVar12.Length == 0) {
		LAB_02735f54:
				ThrowIndexOutOfRangeException();
			}
			pUVar12[0].x = UVar26.x;
			pUVar12[0].y = UVar26.y;
			pUVar12[0].z = UVar26.z;
			pSVar11 = this.tipOn;
			if (pSVar11 == null) goto LAB_02735e40;
			if ((int)pSVar11.Length == 0) goto LAB_02735f54;
			pSVar11[0] = true;
		}
		if (this.screen != null) {
			x =  UnityEngine_Component.GetComponent<object>(this.screen, Method_UnityEngine_Component_GetComponent<MeshFilter>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar7 = UnityEngine_Object.op_Equality(x,null);
			if (bVar7) {
				return;
			}
			if (x != null) {
				x_00 =  UnityEngine_MeshFilter.get_sharedMesh(x);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar7 = UnityEngine_Object.op_Equality(x_00,null);
				if (bVar7) {
					return;
				}
				__this_01 = UnityEngine_MeshFilter.get_sharedMesh(x);
				if (__this_01 != null) {
					UnityEngine_Mesh.get_bounds(&UStack_a8,__this_01);
					pUVar12 = this.tips;
					if (pUVar12 != null) {
						fStack_b8 = 0.15;
						fVar21 = UStack_a8.m_Extents.x + UStack_a8.m_Extents.x;
						lVar13 = 0;
						uVar10 = 0;
						bVar7 = false;
						fVar17 = 0.5;
						fVar25 = UStack_a8.m_Extents.y + UStack_a8.m_Extents.y;
						fVar23 = UStack_a8.m_Extents.z + UStack_a8.m_Extents.z;
						fVar16 = 0.5;
						do {
							if ((long)(int)pUVar12.Length <= (long)uVar10) {
								if (bVar7) {
									fVar25 = this._FingerStrength_k__BackingField;
									fVar20 = fStack_b8 / -0.15 + 1.0;
									fVar23 = UnityEngine_Time.get_deltaTime();
									fVar21 = fVar23 * 4.0;
									if (fVar20 - fVar25 < 0.0) {
										fVar21 = -(fVar23 * 4.0);
									}
									fVar21 = fVar25 + fVar21;
									if (ABS(fVar20 - fVar25) <= fVar23 * 4.0) {
										fVar21 = fVar20;
									}
									(this.lastFinger).x = fVar17;
									this._FingerStrength_k__BackingField = fVar21;
									(this.lastFinger).y = fVar16;
								}
								else {
									fVar21 = this._FingerStrength_k__BackingField;
									fVar16 = UnityEngine_Time.get_deltaTime();
									fVar17 = fVar16 * 4.0;
									if (0.0 - fVar21 < 0.0) {
										fVar17 = -(fVar16 * 4.0);
									}
									fVar17 = fVar21 + fVar17;
									if (ABS(0.0 - fVar21) <= fVar16 * 4.0) {
										fVar17 = 0.0;
									}
									this._FingerStrength_k__BackingField = fVar17;
								}
								__this_03 = this.adMat;
								if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (__this_03 != null) {
									value.z = this._FingerStrength_k__BackingField;
									value.x = (this.lastFinger).x;
									value.y = (this.lastFinger).y;
									value.w = 0.0;
									UnityEngine_Material.SetVector(__this_03, Wardraft_CargoPlane_Shop_BundleMonitor.FingerId, value);
									return;
								}
								break;
							}
							pSVar11 = this.tipOn;
							if (pSVar11 == null) break;
							if ((uint)pSVar11.Length <= uVar10) goto LAB_02735f54;
							if (pSVar11[uVar10] != false) {
								if (this.screen == null) break;
								pUVar8 = UnityEngine_Component.get_transform(this.screen);
								pUVar12 = this.tips;
								if (pUVar12 == null) break;
								if ((uint)pUVar12.Length <= uVar10) goto LAB_02735f54;
								if (pUVar8 == null) break;
								UVar26 = UnityEngine_Transform.InverseTransformPoint(pUVar8,* ((long)&pUVar12[0].x + lVar13));
								fVar20 = UVar26.z;
								if (fVar25 <= fVar21) {
									if (fVar23 <= fVar25) goto LAB_02735d38;
									bVar3 = false;
									bVar4 = true;
									iVar14 = 1;
									fVar24 = UVar26.y;
									fVar22 = UStack_a8.m_Center.y;
								}
								else if (fVar23 <= fVar21) {
		LAB_02735d38:
									bVar3 = false;
									bVar4 = false;
									iVar14 = 2;
									fVar24 = fVar20;
									fVar22 = UStack_a8.m_Center.z;
								}
								else {
									bVar4 = false;
									iVar14 = 0;
									bVar3 = true;
									fVar24 = UVar26.x;
									fVar22 = UStack_a8.m_Center.x;
								}
								if ((this.screen == null) || (pUVar8 = UnityEngine_Component.get_transform(this.screen), pUVar8 == null)) break;
								UVar27 = UnityEngine_Transform.get_lossyScale(pUVar8);
								fVar15 = UVar27.x;
								if ((iVar14 != 0) && ((fVar15 = UVar27.z, iVar14 != 2 && (fVar15 = UVar27.y, iVar14 != 1)))) {
									func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
									__this_02 = func_0x02600c80();
									message = func_0x02600a20(&"Invalid Vector3 index!");
									System_IndexOutOfRangeException.ctor(__this_02,message);
									uVar9 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
									FUN_02600b5c(__this_02,uVar9);
								}
								fVar19 = fVar23;
								fVar5 = UStack_a8.m_Center.z - UStack_a8.m_Extents.z;
								fVar6 = fVar20;
								if (!bVar3) {
									fVar19 = fVar21;
									fVar5 = UStack_a8.m_Center.x - UStack_a8.m_Extents.x;
									fVar6 = UVar26.x;
								}
								fVar18 = fVar23;
								if (!bVar4) {
									fVar18 = fVar25;
								}
								if (fVar18 <= 1e-05) {
									fVar18 = 1e-05;
								}
								fVar2 = UStack_a8.m_Center.z - UStack_a8.m_Extents.z;
								if (!bVar4) {
									fVar20 = UVar26.y;
									fVar2 = UStack_a8.m_Center.y - UStack_a8.m_Extents.y;
								}
								fVar18 = (fVar20 - fVar2) / fVar18;
								if (fVar18 <= 1.1) {
									if (fVar19 <= 1e-05) {
										fVar19 = 1e-05;
									}
									fVar19 = (fVar6 - fVar5) / fVar19;
									if ((((-0.1 <= fVar19) && (fVar19 <= 1.1)) && (-0.1 <= fVar18)) && (fVar15 = ABS(fVar24 - fVar22) * fVar15, fVar15 <= fStack_b8)) {
										bVar7 = true;
										fVar17 = fVar19;
										fVar16 = fVar18;
										fStack_b8 = fVar15;
									}
								}
							}
							pUVar12 = this.tips;
							uVar10 = uVar10 + 1;
							lVar13 = lVar13 + 0xc;
						} while (pUVar12 != null);
					}
				}
			}
		}
		LAB_02735e40:
		ThrowNullReferenceException();
	}

	public string get_ShownPrice()
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o *pTVar3;

		pTVar3 = this.priceText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
		if (!bVar1) {
			return "";
		}
		if ((this.priceText != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.priceText), __this_00 != null)) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
			if (!bVar1) {
				return "";
			}
			pTVar3 = this.priceText;
			if (pTVar3 != null) {
				pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
		}
		ThrowNullReferenceException();
	}

	private void BuildPrice()
	{
		TMPro_TextMeshPro_o **ppTVar1;
		float fVar2;
		bool bVar3;
		float fVar4;
		float fVar5;
		bool bVar6;
		int value;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *__this_00;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_GameObject_o *__this_02;
		TMPro_TextMeshPro_o *pTVar9;
		UnityEngine_RectTransform_o *__this_03;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_o *pUVar10;
		undefined4 uVar11;
		float *pfVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		float *pfVar14;
		UnityEngine_Object_o *pUVar15;
		Wardraft_Arsenal_BundleDefinition_o *pWVar16;
		TMPro_TMP_FontAsset_o *x_00;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float z;
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector2_o value_00;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o upwards;
		UnityEngine_Bounds_o UStack_d8;
		UnityEngine_Vector3_o UStack_c0;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		undefined4 uStack_a8;
		float fStack_a4;
		float fStack_a0;
		undefined8 uStack_9c;

		uStack_9c = 0;
		fStack_a0 = 0.0;
		UStack_c0.z = 0.0;
		fStack_b4 = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		uStack_a8 = 0;
		fStack_a4 = 0.0;
		fStack_b0 = 0.0;
		fStack_ac = 0.0;
		pUVar15 = this.screen;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar6 = UnityEngine_Object.op_Equality(pUVar15,null);
		if (bVar6) {
			return;
		}
		pWVar16 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar6 = UnityEngine_Object.op_Equality(pWVar16,null);
		if (bVar6) {
			return;
		}
		if (this.bundle == null) goto LAB_027346dc;
		if ((this.bundle.adPriceRect).z <= 0.0) {
			return;
		}
		if (this.screen == null) goto LAB_027346dc;
		pUVar15 =  UnityEngine_Component.GetComponent<object>(this.screen, Method_UnityEngine_Component_GetComponent<MeshFilter>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Equality(pUVar15,null);
		if (bVar6) {
			return;
		}
		if (pUVar15 == null) goto LAB_027346dc;
		x =  UnityEngine_MeshFilter.get_sharedMesh(pUVar15);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Equality(x,null);
		if (bVar6) {
			return;
		}
		__this_00 = UnityEngine_MeshFilter.get_sharedMesh(pUVar15);
		if (__this_00 == null) goto LAB_027346dc;
		UnityEngine_Mesh.get_bounds(&UStack_d8,__this_00);
		fStack_b0 = UStack_d8.m_Extents.y;
		fStack_ac = UStack_d8.m_Extents.z;
		UStack_c0.z = UStack_d8.m_Center.z;
		fStack_b4 = UStack_d8.m_Extents.x;
		UStack_c0.x = UStack_d8.m_Center.x;
		UStack_c0.y = UStack_d8.m_Center.y;
		fStack_a4 = fStack_b4 + fStack_b4;
		fStack_a0 = fStack_b0 + fStack_b0;
		fVar19 = fStack_ac + fStack_ac;
		if (fStack_a0 <= fStack_a4) {
			if (fVar19 <= fStack_a0) goto LAB_02733eb4;
			uStack_a8 = 0;
			bVar6 = false;
			uVar11 = 2;
			bVar3 = true;
		}
		else {
			if (fVar19 <= fStack_a4) {
		LAB_02733eb4:
				uStack_a8 = 0;
				bVar6 = false;
			}
			else {
				bVar6 = true;
				uStack_a8 = 2;
			}
			bVar3 = false;
			uVar11 = 1;
		}
		uStack_9c = CONCAT44(uVar11,fVar19);
		pWVar16 = this.bundle;
		if ((pWVar16 != null) && (this.screen != null)) {
			fVar26 = (pWVar16.adPriceRect).x;
			fVar24 = (pWVar16.adPriceRect).y;
			fVar25 = (pWVar16.adPriceRect).z;
			fVar19 = (pWVar16.adPriceRect).w;
			pUVar7 = UnityEngine_Component.get_transform(this.screen);
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo);
			}
			fVar22 = fVar19 * 0.5;
			fVar20 = fVar24 + fVar22;
			fVar17 = (float)Wardraft_CargoPlane_Shop_BundleMonitor.<BuildPrice>g__Local_100_0(fVar26 + fVar25 * 0.5,&UStack_c0);
			if (pUVar7 != null) {
				UVar27 = UnityEngine_Transform.TransformPoint(pUVar7,fVar17,fVar20,fVar22);
				if (bVar6) {
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar10 = &pUVar13.rightVector;
					pfVar12 = &(pUVar13.rightVector).y;
					pfVar14 = &(pUVar13.rightVector).z;
				}
				else if (bVar3) {
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar10 = &pUVar13.upVector;
					pfVar12 = &(pUVar13.upVector).y;
					pfVar14 = &(pUVar13.upVector).z;
				}
				else {
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar10 = &pUVar13.forwardVector;
					pfVar12 = &(pUVar13.forwardVector).y;
					pfVar14 = &(pUVar13.forwardVector).z;
				}
				UVar28 = UnityEngine_Transform.TransformDirection(pUVar7,pUVar10.x,*pfVar12,*pfVar14);
				fVar22 = UVar28.z;
				fVar20 = UVar28.y;
				fVar17 = UVar28.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar18 = SQRT(fVar22 * fVar22 + fVar17 * fVar17 + fVar20 * fVar20);
				if (fVar18 <= 1e-05) {
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar17 = (pUVar13.zeroVector).x;
					fVar20 = (pUVar13.zeroVector).y;
					fVar22 = (pUVar13.zeroVector).z;
				}
				else {
					fVar17 = fVar17 / fVar18;
					fVar20 = fVar20 / fVar18;
					fVar22 = fVar22 / fVar18;
				}
				pUVar15 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<BundleStation>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Inequality(pUVar15,null);
				if (bVar6) {
					if ((pUVar15 == null) || (pUVar8 = UnityEngine_Component.get_transform(pUVar15), pUVar8 == null)) goto LAB_027346dc;
					UVar28 = UnityEngine_Transform.TransformPoint(pUVar8,*(float *)&pUVar15[3].monitor, *(float *)((long)&pUVar15[3].monitor + 4), *(float *)&pUVar15[3].m_CachedPtr);
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar18 = UVar28.x + (pUVar13.upVector).x * 1.5;
					fVar21 = UVar28.y + (pUVar13.upVector).y * 1.5;
					fVar23 = UVar28.z + (pUVar13.upVector).z * 1.5;
				}
				else {
					UVar28 = UnityEngine_Transform.get_position(pUVar7);
					fVar18 = UVar28.x - fVar17;
					fVar21 = UVar28.y - fVar20;
					fVar23 = UVar28.z - fVar22;
				}
				z = -fVar22;
				fVar2 = -fVar17;
				fVar4 = -fVar20;
				fVar5 = z;
				if (0.0 <= fVar22 * (fVar23 - UVar27.z) + fVar17 * (fVar18 - UVar27.x) + fVar20 * (fVar21 - UVar27.y)) {
					fVar2 = fVar17;
					fVar4 = fVar20;
					fVar5 = fVar22;
				}
				if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar20 = 1.0;
				fVar17 = (float)Wardraft_CargoPlane_Shop_BundleMonitor.<BuildPrice>g__Local_100_0(0x3f000000,&UStack_c0);
				UVar28 = UnityEngine_Transform.TransformPoint(pUVar7,fVar17,fVar20,z);
				fVar22 = 0.0;
				fVar17 = UVar28.z;
				fVar20 = (float)Wardraft_CargoPlane_Shop_BundleMonitor.<BuildPrice>g__Local_100_0(0x3f000000,&UStack_c0);
				UVar29 = UnityEngine_Transform.TransformPoint(pUVar7,fVar20,fVar22,fVar17);
				fVar20 = UVar29.z;
				fVar17 = fVar20;
				fVar18 = UVar28.x - UVar29.x;
				fVar22 = UVar28.y - UVar29.y;
				fVar20 = UVar28.z - fVar20;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar21 = SQRT(fVar20 * fVar20 + fVar18 * fVar18 + fVar22 * fVar22);
				if (fVar21 <= 1e-05) {
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar18 = (pUVar13.zeroVector).x;
					fVar22 = (pUVar13.zeroVector).y;
					fVar20 = (pUVar13.zeroVector).z;
				}
				else {
					fVar18 = fVar18 / fVar21;
					fVar22 = fVar22 / fVar21;
					fVar20 = fVar20 / fVar21;
				}
				fVar21 = 0.5;
				fVar25 = (float)Wardraft_CargoPlane_Shop_BundleMonitor.<BuildPrice>g__Local_100_0(fVar26 + fVar25,&UStack_c0);
				UVar28 = UnityEngine_Transform.TransformPoint(pUVar7,fVar25,fVar21,fVar17);
				fVar17 = 0.5;
				fVar25 = UVar28.z;
				fVar26 = (float)Wardraft_CargoPlane_Shop_BundleMonitor.<BuildPrice>g__Local_100_0(fVar26,&UStack_c0);
				UVar29 = UnityEngine_Transform.TransformPoint(pUVar7,fVar26,fVar17,fVar25);
				fVar26 = UVar29.z;
				fVar25 = fVar26;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar19 = fVar24 + fVar19;
				fVar17 = (float)Wardraft_CargoPlane_Shop_BundleMonitor.<BuildPrice>g__Local_100_0(0x3f000000,&UStack_c0);
				UVar30 = UnityEngine_Transform.TransformPoint(pUVar7,fVar17,fVar19,fVar25);
				fVar19 = UVar30.z;
				fVar25 = (float)Wardraft_CargoPlane_Shop_BundleMonitor.<BuildPrice>g__Local_100_0(0x3f000000,&UStack_c0);
				UVar31 = UnityEngine_Transform.TransformPoint(pUVar7,fVar25,fVar24,fVar19);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_01,"AdPrice");
				if (((this.screen != null) && (__this_02 = UnityEngine_Component.get_gameObject(this.screen), __this_02 != null)) && (value = UnityEngine_GameObject.get_layer(__this_02), __this_01 != null)) {
					UnityEngine_GameObject.set_layer(__this_01,value);
					pUVar7 = UnityEngine_GameObject.get_transform(__this_01);
					pUVar8 = UnityEngine_Component.get_transform(this);
					if (pUVar7 != null) {
						UnityEngine_Transform.SetParent(pUVar7,pUVar8,true);
						pUVar7 = UnityEngine_GameObject.get_transform(__this_01);
						forward.x = -fVar2;
						forward.y = -fVar4;
						forward.z = -fVar5;
						upwards.y = fVar22;
						upwards.x = fVar18;
						upwards.z = fVar20;
						rotation = UnityEngine_Quaternion.LookRotation(forward,upwards);
						if (pUVar7 != null) {
							position.z = UVar27.z + fVar5 * 0.0015;
							position.y = UVar27.y + fVar4 * 0.0015;
							position.x = UVar27.x + fVar2 * 0.0015;
							UnityEngine_Transform.SetPositionAndRotation(pUVar7,position,rotation);
							pTVar9 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
							ppTVar1 = &this.priceText;
							this.priceText = pTVar9;
							func_0x026009b8(ppTVar1,pTVar9);
							if (this.bundle != null) {
								x_00 = this.bundle.adPriceFont;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar6 = UnityEngine_Object.op_Inequality(x_00,null);
								if (bVar6) {
									if ((this.bundle == null) || (this.priceText == null)) goto LAB_027346dc;
									TMPro_TMP_Text.set_font(this.priceText,this.bundle.adPriceFont);
								}
								if ((*ppTVar1 != null) && (__this_03 = TMPro_TMP_Text.get_rectTransform(*ppTVar1), __this_03 != null)) {
									fVar19 = UVar28.x - UVar29.x;
									fVar26 = UVar28.z - fVar26;
									fVar24 = UVar28.y - UVar29.y;
									fVar20 = UVar30.z - UVar31.z;
									fVar25 = UVar30.x - UVar31.x;
									fVar17 = UVar30.y - UVar31.y;
									value_00.y = SQRT(fVar20 * fVar20 + fVar25 * fVar25 + fVar17 * fVar17) * 0.78;
									value_00.x = SQRT(fVar26 * fVar26 + fVar19 * fVar19 + fVar24 * fVar24) * 0.86;
									UnityEngine_RectTransform.set_sizeDelta(__this_03,value_00);
									if (*ppTVar1 != null) {
										TMPro_TMP_Text.set_alignment(*ppTVar1,0x202);
										if (*ppTVar1 != null) {
											TMPro_TMP_Text.set_enableAutoSizing(*ppTVar1,true);
											if (*ppTVar1 != null) {
												TMPro_TMP_Text.set_fontSizeMin(*ppTVar1,0.01);
												if (*ppTVar1 != null) {
													TMPro_TMP_Text.set_fontSizeMax(*ppTVar1,40.0);
													if (*ppTVar1 != null) {
														TMPro_TMP_Text.set_enableWordWrapping(*ppTVar1,false);
														pTVar9 = *ppTVar1;
														if (pTVar9 != null) {
															(*(pTVar9.klass.vtable)._23_set_color.methodPtr) (0x3f800000,0x3f800000,0x3f800000,0x3f800000,pTVar9, (pTVar9.klass.vtable)._23_set_color.method);
															UnityEngine_GameObject.SetActive(__this_01,false);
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
		}
		LAB_027346dc:
		ThrowNullReferenceException();
	}

	private void UpdatePrice()
	{
		bool bVar1;
		bool bVar2;
		System_String_o *b;
		UnityEngine_GameObject_o *pUVar3;
		System_String_o *a;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Func_string__o *pSVar4;
		TMPro_TextMeshPro_o *pTVar5;

		pTVar5 = this.priceText;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pTVar5,null);
		if (bVar1) {
			return;
		}
		bVar1 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,method_00);
		if (((!bVar1) || (this.playing == false)) || (this.p <= 0.6)) {
			bVar1 = false;
		}
		else {
			pSVar4 = this.PriceSource;
			if (pSVar4 == null) {
				if (this.bundle == null) goto LAB_027360fc;
				b = this.bundle.priceText;
			}
			else {
				b = (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
			}
			pTVar5 = this.priceText;
			if (pTVar5 == null) goto LAB_027360fc;
			a =  (*(pTVar5.klass.vtable)._65_get_text.methodPtr) (pTVar5,(pTVar5.klass.vtable)._65_get_text.method);
			bVar1 = System_String.op_Inequality(a,b);
			if (bVar1) {
				pTVar5 = this.priceText;
				if (pTVar5 == null) goto LAB_027360fc;
				(*(pTVar5.klass.vtable)._66_set_text.methodPtr) (pTVar5,b,(pTVar5.klass.vtable)._66_set_text.method);
			}
			bVar1 = true;
		}
		if ((this.priceText != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.priceText), pUVar3 != null)) {
			bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar3);
			if (bVar1 == bVar2) {
				return;
			}
			if ((this.priceText != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.priceText), pUVar3 != null)) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar3,bVar1);
				return;
			}
		}
		LAB_027360fc:
		ThrowNullReferenceException();
	}

	private string Url(int i)
	{
		bool bVar1;
		ushort uVar2;
		int iVar3;
		System_String_o *pSVar4;
		System_Text_StringBuilder_o *__this_00;
		ulong uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		undefined8 uVar8;
		long lVar9;
		System_String_o **ppSVar10;
		uint uVar11;
		System_String_array *pSVar12;
		System_IO_Path_StaticFields *pSVar13;
		System_String_o *pSVar14;
		Wardraft_Arsenal_BundleDefinition_o *pWVar15;
		System_String_o *pSVar16;
		long lVar17;
		uint uVar18;

		pWVar15 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar15,null);
		if (bVar1) {
			return 0x0;
		}
		if (this.bundle != null) {
			pSVar12 = this.bundle.clipFiles;
			if (pSVar12 == null) {
				return 0x0;
			}
			if (pSVar12.Length == 0) {
				return 0x0;
			}
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = UnityEngine_Application.get_streamingAssetsPath();
			pWVar15 = this.bundle;
			if ((pWVar15 != null) && (pSVar12 = pWVar15.clipFiles, pSVar12 != null)) {
				uVar11 = (uint)pSVar12.Length;
				iVar3 = 0;
				if (uVar11 != 0) {
					iVar3 = i / (int)uVar11;
				}
				uVar18 = i - iVar3 * uVar11;
				pSVar14 = pWVar15.clipFolder;
				pSVar16 = pSVar12[(int)uVar18];
				if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pSVar4 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar8 = func_0x02600c80();
					ppSVar10 = &"path1";
				}
				else if (pSVar14 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar8 = func_0x02600c80();
					ppSVar10 = &"path2";
				}
				else {
					if (pSVar16 != null) {
						lVar9 = func_0x02600adc(string___TypeInfo,3);
						if (*(int *)(lVar9 + 0x18) != 0) {
							*(undefined8 *)(lVar9 + 0x20) = pSVar4;
							func_0x026009b8((undefined8 *)(lVar9 + 0x20),pSVar4);
							if (1 < *(uint *)(lVar9 + 0x18)) {
								*(undefined8 *)(lVar9 + 0x28) = pSVar14;
								func_0x026009b8((undefined8 *)(lVar9 + 0x28),pSVar14);
								if (2 < *(uint *)(lVar9 + 0x18)) {
									*(undefined8 *)(lVar9 + 0x30) = pSVar16;
									func_0x026009b8((undefined8 *)(lVar9 + 0x30),pSVar16);
									if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (lVar9 == 0) {
										func_0x02600a20(&System_ArgumentNullException_TypeInfo);
										uVar7 = func_0x02600c80();
										uVar8 = func_0x02600a20(&"paths");
										FUN_04a9ebd0(uVar7,uVar8,0);
		LAB_04ad104c:
										uVar8 = func_0x02600a20(&Method_System_IO_Path_Combine__);
										FUN_02600b5c(uVar7,uVar8);
									}
									__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
									System_Text_StringBuilder.ctor(__this_00);
									uVar11 = *(uint *)(lVar9 + 0x18);
									if (0 < (int)uVar11) {
										lVar17 = 0;
										bVar1 = false;
										uVar18 = uVar11;
										do {
											pSVar4 = *(System_String_o **)(lVar9 + 0x20 + lVar17 * 8);
											if (pSVar4 == null) {
												func_0x02600a20(&System_ArgumentNullException_TypeInfo);
												uVar7 = func_0x02600c80();
												uVar8 = func_0x02600a20(&"One of the paths contains a null value");
												uVar6 = func_0x02600a20(&"paths");
												FUN_04aa6cbc(uVar7,uVar8,uVar6,0);
												goto LAB_04ad104c;
											}
											if (pSVar4._stringLength != 0) {
												if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												iVar3 = System_String.IndexOfAny(pSVar4,System_IO_Path. InvalidPathChars);
												if (iVar3 != -1) {
													func_0x02600a20(&System_ArgumentException_TypeInfo);
													uVar7 = func_0x02600c80();
													uVar8 = func_0x02600a20(&"Illegal characters in path.");
													FUN_04aa56bc(uVar7,uVar8,0);
													goto LAB_04ad104c;
												}
												if (bVar1) {
													if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													if (__this_00 == null) goto LAB_04ad1018;
													System_Text_StringBuilder.Append(__this_00, System_IO_Path.DirectorySeparatorStr);
												}
												if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												uVar5 = FUN_04acf7f0(pSVar4);
												if ((uVar5 & 1) == 0) {
													if (__this_00 == null) goto LAB_04ad1018;
												}
												else {
													if (__this_00 == null) goto LAB_04ad1018;
													System_Text_StringBuilder.set_Length(__this_00,0);
												}
												uVar18 = uVar18 - 1;
												System_Text_StringBuilder.Append(__this_00,pSVar4);
												bVar1 = false;
												if ((0 < (int)uVar18) && (0 < pSVar4._stringLength)) {
													uVar2 = System_String.get_Chars(pSVar4,pSVar4._stringLength + -1);
													if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(System_IO_Path_TypeInfo);
													}
													pSVar13 = System_IO_Path_TypeInfo.static_fields;
													if (pSVar13.DirectorySeparatorChar != uVar2) {
														if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(System_IO_Path_TypeInfo);
															pSVar13 = System_IO_Path_TypeInfo.static_fields;
														}
														if (pSVar13.AltDirectorySeparatorChar != uVar2) {
															if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(System_IO_Path_TypeInfo);
																pSVar13 = System_IO_Path_TypeInfo.static_fields;
															}
															bVar1 = pSVar13.VolumeSeparatorChar != uVar2;
															goto LAB_04ad0f94;
														}
													}
													bVar1 = false;
												}
											}
		LAB_04ad0f94:
											uVar11 = *(uint *)(lVar9 + 0x18);
											lVar17 = lVar17 + 1;
										} while ((int)lVar17 < (int)uVar11);
									}
									if (__this_00 != null) {
										pSVar4 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
										return pSVar4;
									}
		LAB_04ad1018:
									ThrowNullReferenceException();
								}
							}
						}
						ThrowIndexOutOfRangeException();
					}
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar8 = func_0x02600c80();
					ppSVar10 = &"path3";
				}
				uVar6 = func_0x02600a20(ppSVar10);
				FUN_04a9ebd0(uVar8,uVar6,0);
				uVar6 = func_0x02600a20(&Method_System_IO_Path_Combine__);
				FUN_02600b5c(uVar8,uVar6);
			}
		}
		ThrowNullReferenceException();
	}

	private bool get_HasClips()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *in_x2;

		bVar1 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasAd(this,method);
		if (bVar1) {
			return false;
		}
		pSVar2 = Wardraft_CargoPlane_Shop_BundleMonitor.Url(this,0,in_x2);
		return pSVar2 != 0x0;
	}

	private void EnsurePlayers()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Video_VideoPlayer_array *pUVar3;
		UnityEngine_RenderTexture_array *pUVar4;
		Wardraft_CargoPlane_Shop_BundleMonitor___c__DisplayClass105_0_o *__this_00;
		UnityEngine_RenderTexture_o *__this_01;
		System_String_o *pSVar5;
		long lVar6;
		UnityEngine_GameObject_o *__this_02;
		UnityEngine_Transform_o *__this_03;
		UnityEngine_Transform_o *parent;
		UnityEngine_Video_VideoPlayer_o *__this_04;
		UnityEngine_Video_VideoPlayer_EventHandler_o *__this_05;
		UnityEngine_Video_VideoPlayer_ErrorEventHandler_o **ppUVar7;
		undefined8 uVar8;
		MethodInfo *method_00;
		UnityEngine_Video_VideoPlayer_array **ppUVar9;
		UnityEngine_RenderTexture_array **ppUVar10;
		UnityEngine_Video_VideoPlayer_ErrorEventHandler_o *__this_06;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_Shop_BundleMonitor___c_o *object;
		long lVar11;
		uint uStack_64;

		ppUVar9 = &this.players;
		if (*ppUVar9 == null) {
			pUVar3 =  func_0x02600adc(UnityEngine_Video_VideoPlayer___TypeInfo,2);
			this.players = pUVar3;
			func_0x026009b8(ppUVar9,pUVar3);
			pUVar4 =  func_0x02600adc(UnityEngine_RenderTexture___TypeInfo,2);
			ppUVar10 = &this.rts;
			*ppUVar10 = pUVar4;
			func_0x026009b8(ppUVar10,pUVar4);
			uStack_64 = 0;
			do {
				__this_00 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleMonitor_<>c__DisplayClass105_0_TypeInfo);
				Wardraft_CargoPlane_Shop_BundleMonitor_<>c__DisplayClass105_0.ctor(__this_00);
				if (__this_00 == null) {
		LAB_02736984:
					ThrowNullReferenceException();
				}
				__this_00.__4__this = this;
				func_0x026009b8(&__this_00.__4__this,this);
				uVar1 = uStack_64;
				pUVar4 = this.rts;
				lVar11 = (long)(int)uStack_64;
				__this_01 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
				UnityEngine_RenderTexture.ctor(__this_01,0x500,0x2d0,0,0);
				pSVar5 = System_Int32.ToString((int)&uStack_64);
				pSVar5 = System_String.Concat("BundleClip",pSVar5);
				if (__this_01 == null) goto LAB_02736984;
				UnityEngine_Object.set_name(__this_01,pSVar5);
				UnityEngine_RenderTexture.set_useMipMap(__this_01,false);
				if (pUVar4 == null) goto LAB_02736984;
				lVar6 = func_0x02600b70(__this_01,(((pUVar4.obj).klass)._1).element_class);
				if (lVar6 == 0) {
					uVar8 = func_0x02600cac();
					FUN_02600b5c(uVar8,0);
				}
				if ((uint)pUVar4.Length <= uVar1) {
		LAB_02736988:
					ThrowIndexOutOfRangeException();
				}
				pUVar4[lVar11] = __this_01;
				func_0x026009b8(pUVar4.m_Items + lVar11,__this_01);
				pUVar4 = *ppUVar10;
				if (pUVar4 == null) goto LAB_02736984;
				if ((uint)pUVar4.Length <= uStack_64) goto LAB_02736988;
				if (pUVar4[(int)uStack_64] == null) goto LAB_02736984;
				UnityEngine_RenderTexture.Create(pUVar4[(int)uStack_64]);
				pSVar5 = System_Int32.ToString((int)&uStack_64);
				pSVar5 = System_String.Concat("ClipPlayer",pSVar5);
				__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_02,pSVar5);
				if (__this_02 == null) goto LAB_02736984;
				__this_03 = UnityEngine_GameObject.get_transform(__this_02);
				parent = UnityEngine_Component.get_transform(this);
				if (__this_03 == null) goto LAB_02736984;
				UnityEngine_Transform.SetParent(__this_03,parent,false);
				__this_04 =  UnityEngine_GameObject.AddComponent<object>(__this_02,  Method_UnityEngine_GameObject_AddComponent<VideoPlayer>__);
				if (__this_04 == null) goto LAB_02736984;
				UnityEngine_Video_VideoPlayer.set_playOnAwake(__this_04,false);
				UnityEngine_Video_VideoPlayer.set_isLooping(__this_04,false);
				UnityEngine_Video_VideoPlayer.set_renderMode(__this_04,2);
				pUVar4 = *ppUVar10;
				if (pUVar4 == null) goto LAB_02736984;
				if ((uint)pUVar4.Length <= uStack_64) goto LAB_02736988;
				UnityEngine_Video_VideoPlayer.set_targetTexture(__this_04,pUVar4[(int)uStack_64]);
				UnityEngine_Video_VideoPlayer.set_source(__this_04,1);
				UnityEngine_Video_VideoPlayer.set_skipOnDrop(__this_04,true);
				UnityEngine_Video_VideoPlayer.set_waitForFirstFrame(__this_04,true);
				UnityEngine_Video_VideoPlayer.set_audioOutputMode(__this_04,0);
				bVar2 = Wardraft_CargoPlane_Shop_BundleMonitor.get_WithAudio(this,method_00);
				if (bVar2) {
					x = this.clipAudio;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						UnityEngine_Video_VideoPlayer.set_audioOutputMode(__this_04,1);
						UnityEngine_Video_VideoPlayer.set_controlledAudioTrackCount(__this_04,1);
						UnityEngine_Video_VideoPlayer.EnableAudioTrack(__this_04,0,true);
						UnityEngine_Video_VideoPlayer.SetTargetAudioSource(__this_04,0,this.clipAudio);
					}
				}
				__this_00.k = uStack_64;
				__this_05 =  func_0x02600c80(UnityEngine_Video_VideoPlayer_EventHandler_TypeInfo);
				UnityEngine_Video_VideoPlayer_EventHandler.ctor(__this_05,__this_00, (longlong) Method_Wardraft_CargoPlane_Shop_BundleMonitor_<>c__DisplayClass105_0_<EnsurePlayers>b__0__);
				UnityEngine_Video_VideoPlayer.add_loopPointReached(__this_04,__this_05);
				if ((Wardraft_CargoPlane_Shop_BundleMonitor_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_06 = Wardraft_CargoPlane_Shop_BundleMonitor_<>c.__9__105_1;
				if (__this_06 == null) {
					if ((Wardraft_CargoPlane_Shop_BundleMonitor_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					object = Wardraft_CargoPlane_Shop_BundleMonitor_<>c.__9;
					__this_06 =  func_0x02600c80(UnityEngine_Video_VideoPlayer_ErrorEventHandler_TypeInfo);
					UnityEngine_Video_VideoPlayer_ErrorEventHandler.ctor(__this_06,object, (longlong) Method_Wardraft_CargoPlane_Shop_BundleMonitor_<>c_<EnsurePlayers>b__105_1__);
					ppUVar7 = &Wardraft_CargoPlane_Shop_BundleMonitor_<>c.__9__105_1;
					*ppUVar7 = __this_06;
					func_0x026009b8(ppUVar7,__this_06);
				}
				UnityEngine_Video_VideoPlayer.add_errorReceived(__this_04,__this_06);
				pUVar3 = *ppUVar9;
				if (pUVar3 == null) goto LAB_02736984;
				if ((uint)pUVar3.Length <= uStack_64) goto LAB_02736988;
				pUVar3[(int)uStack_64] = __this_04;
				func_0x026009b8(pUVar3.m_Items + (int)uStack_64,__this_04);
				uStack_64 = uStack_64 + 1;
			} while ((int)uStack_64 < 2);
		}
		return;
	}

	private void PrepareVideo()
	{
		uint i;
		bool bVar1;
		System_String_o *b;
		System_String_o *a;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Video_VideoPlayer_array *pUVar2;
		UnityEngine_Video_VideoPlayer_o *__this_00;

		bVar1 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasClips(this,method);
		if (!bVar1) {
			return;
		}
		Wardraft_CargoPlane_Shop_BundleMonitor.EnsurePlayers(this,method_00);
		this.clipIndex = 0;
		Wardraft_CargoPlane_Shop_BundleMonitor.Prep(this,0,0,in_x3);
		i = this.clipIndex + 1;
		pUVar2 = this.players;
		if (pUVar2 != null) {
			__this_00 = pUVar2[1];
			b = Wardraft_CargoPlane_Shop_BundleMonitor.Url(this,i,(ulong)i);
			if (__this_00 != null) {
				a = UnityEngine_Video_VideoPlayer.get_url(__this_00);
				bVar1 = System_String.op_Inequality(a,b);
				if (bVar1) {
					UnityEngine_Video_VideoPlayer.set_url(__this_00,b);
				}
				if (pcRam0000000005e1e4e0 == (code *)0x0) {
					pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
				}
				(*pcRam0000000005e1e4e0)(__this_00);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Prep(int slot, int clip)
	{
		bool bVar1;
		System_String_o *b;
		System_String_o *a;
		UnityEngine_Video_VideoPlayer_array *pUVar2;
		UnityEngine_Video_VideoPlayer_o *__this_00;

		pUVar2 = this.players;
		if (pUVar2 != null) {
			__this_00 = pUVar2[slot];
			b = Wardraft_CargoPlane_Shop_BundleMonitor.Url(this,clip,(ulong)(uint)clip);
			if (__this_00 != null) {
				a = UnityEngine_Video_VideoPlayer.get_url(__this_00);
				bVar1 = System_String.op_Inequality(a,b);
				if (bVar1) {
					UnityEngine_Video_VideoPlayer.set_url(__this_00,b);
				}
				if (pcRam0000000005e1e4e0 == (code *)0x0) {
					pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
				}
				(*pcRam0000000005e1e4e0)(__this_00);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void StartClips()
	{
		bool bVar1;
		UnityEngine_Video_VideoPlayer_array *pUVar2;

		bVar1 = Wardraft_CargoPlane_Shop_BundleMonitor.get_HasClips(this,method);
		if ((bVar1) && (pUVar2 = this.players, pUVar2 != null)) {
			this.current = 0;
			UnityEngine_Video_VideoPlayer.Play(pUVar2[0]);
			this.playing = true;
			this._ClipsStarted_k__BackingField = this._ClipsStarted_k__BackingField + 1;
		}
		else {
			this.playing = false;
		}
		return;
	}

	private void OnClipEnd(int slot)
	{
		uint uVar1;
		bool bVar2;
		System_String_o *b;
		System_String_o *a;
		UnityEngine_Video_VideoPlayer_array *pUVar3;
		UnityEngine_Video_VideoPlayer_o *__this_00;

		if ((this.playing == false) || (this.current != slot)) {
			return;
		}
		pUVar3 = this.players;
		this.clipIndex = this.clipIndex + 1;
		if (pUVar3 != null) {
			uVar1 = 1 - slot;
			if ((uint)pUVar3.Length <= uVar1) {
		LAB_02736ad8:
				ThrowIndexOutOfRangeException();
			}
			if (pUVar3[(int)uVar1] != null) {
				UnityEngine_Video_VideoPlayer.Play(pUVar3[(int)uVar1]);
				pUVar3 = this.players;
				this.current = uVar1;
				this._ClipsStarted_k__BackingField = this._ClipsStarted_k__BackingField + 1;
				if (pUVar3 != null) {
					if ((uint)pUVar3.Length <= (uint)slot) goto LAB_02736ad8;
					if (pUVar3[slot] != null) {
						UnityEngine_Video_VideoPlayer.Stop(pUVar3[slot]);
						uVar1 = this.clipIndex + 1;
						pUVar3 = this.players;
						if (pUVar3 != null) {
							__this_00 = pUVar3[slot];
							b = Wardraft_CargoPlane_Shop_BundleMonitor.Url(this,uVar1,(ulong)uVar1);
							if (__this_00 != null) {
								a = UnityEngine_Video_VideoPlayer.get_url(__this_00);
								bVar2 = System_String.op_Inequality(a,b);
								if (bVar2) {
									UnityEngine_Video_VideoPlayer.set_url(__this_00,b);
								}
								if (pcRam0000000005e1e4e0 == (code *)0x0) {
									pcRam0000000005e1e4e0 = (code *)func_0x026009d0(&UNK_0118ad36 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701079382} */);
								}
								(*pcRam0000000005e1e4e0)(__this_00);
								return;
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void StopVideo()
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Video_VideoPlayer_o *__this_00;
		UnityEngine_Video_VideoPlayer_array *pUVar4;
		ulong uVar5;

		pUVar4 = this.players;
		this.playing = false;
		this.current = -1;
		if ((pUVar4 != null) && (0 < (int)pUVar4.Length)) {
			uVar5 = 0;
			uVar3 = pUVar4.Length & 0xffffffff;
			do {
				__this_00 = pUVar4[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar2) {
					UnityEngine_Video_VideoPlayer.Stop(__this_00);
				}
				uVar1 = (uint)pUVar4.Length;
				uVar3 = (ulong)uVar1;
				uVar5 = uVar5 + 1;
			} while ((long)uVar5 < (long)(int)uVar1);
		}
		return;
	}

	private void ToggleAudio()
	{
		UnityEngine_Texture2D_o **ppUVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		byte bVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Renderer_o *r;
		UnityEngine_Texture_o *t;

		bVar4 = this.audioOn;
		if (this.target == false) {
			if ((bool)bVar4 == false) {
				return;
			}
			bVar4 = 1;
		}
		this.audioOn = (bool)(bVar4 ^ 1);
		pUVar5 = this.audioLabel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_01 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
		method_00 = extraout_x1_00;
		if (bVar2) {
			r = this.audioLabel;
			ppUVar1 = &this.audioOffTex;
			if (this.audioOn != false) {
				ppUVar1 = &this.audioOnTex;
			}
			t = *ppUVar1;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_BundleMonitor.SetTex(r,t,method_01);
			method_00 = extraout_x1_01;
		}
		bVar2 = Wardraft_CargoPlane_Shop_BundleMonitor.get_WithAudio(this,method_00);
		if (bVar2) {
			pUVar5 = this.clipAudio;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				pUVar3 = this.clipAudio;
				bVar2 = this.audioOn;
				if (pcRam0000000005e19838 == (code *)0x0) {
					pcRam0000000005e19838 = (code *)func_0x026009d0(&UNK_01162c0f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				(*pcRam0000000005e19838)(pUVar3,bVar2 == false);
				return;
			}
		}
		return;
	}

	public void PressAudio()
	{
		UnityEngine_Texture2D_o **ppUVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		byte bVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Renderer_o *r;
		UnityEngine_Texture_o *t;

		bVar4 = this.audioOn;
		if (this.target == false) {
			if ((bool)bVar4 == false) {
				return;
			}
			bVar4 = 1;
		}
		this.audioOn = (bool)(bVar4 ^ 1);
		pUVar5 = this.audioLabel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_01 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
		method_00 = extraout_x1_00;
		if (bVar2) {
			r = this.audioLabel;
			ppUVar1 = &this.audioOffTex;
			if (this.audioOn != false) {
				ppUVar1 = &this.audioOnTex;
			}
			t = *ppUVar1;
			if ((Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_BundleMonitor.SetTex(r,t,method_01);
			method_00 = extraout_x1_01;
		}
		bVar2 = Wardraft_CargoPlane_Shop_BundleMonitor.get_WithAudio(this,method_00);
		if (bVar2) {
			pUVar5 = this.clipAudio;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				pUVar3 = this.clipAudio;
				bVar2 = this.audioOn;
				if (pcRam0000000005e19838 == (code *)0x0) {
					pcRam0000000005e19838 = (code *)func_0x026009d0(&UNK_01162c0f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				(*pcRam0000000005e19838)(pUVar3,bVar2 == false);
				return;
			}
		}
		return;
	}

	public void .ctor()
	{
		UnityEngine_Vector3_array *pUVar1;
		System_Boolean_array *pSVar2;

		this.clipVolume = 0.35;
		this.onSince = -1.0;
		this.deploySeconds = 1.2;
		this.bootHoldSeconds = 0.7;
		this.current = -1;
		pUVar1 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0xc);
		this.tips = pUVar1;
		func_0x026009b8(&this.tips);
		pSVar2 = func_0x02600adc(bool___TypeInfo,0xc);
		this.tipOn = pSVar2;
		func_0x026009b8(&this.tipOn);
		pSVar2 = func_0x02600adc(bool___TypeInfo,0xc);
		this.tipLeft = pSVar2;
		func_0x026009b8(&this.tipLeft);
		(this.lastFinger).x = 0.5;
		(this.lastFinger).y = 0.5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;
		Wardraft_CargoPlane_Shop_BundleMonitor_StaticFields *pWVar2;

		iVar1 = UnityEngine_Shader.PropertyToID("_Power");
		Wardraft_CargoPlane_Shop_BundleMonitor.PowerId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Boot");
		Wardraft_CargoPlane_Shop_BundleMonitor.BootId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Static");
		Wardraft_CargoPlane_Shop_BundleMonitor.StaticId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_MainTex");
		Wardraft_CargoPlane_Shop_BundleMonitor.MainId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_BootTex");
		Wardraft_CargoPlane_Shop_BundleMonitor.BootTexId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Color");
		Wardraft_CargoPlane_Shop_BundleMonitor.ColorId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_EmissionColor");
		Wardraft_CargoPlane_Shop_BundleMonitor.EmisId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_HeightTex");
		Wardraft_CargoPlane_Shop_BundleMonitor.FaultAdHeight = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_GunAtlas");
		Wardraft_CargoPlane_Shop_BundleMonitor.GunAtlasId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_GunRect");
		Wardraft_CargoPlane_Shop_BundleMonitor.GunRectId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Finger");
		pWVar2 = Wardraft_CargoPlane_Shop_BundleMonitor_TypeInfo.static_fields;
		pWVar2.FingerId = iVar1;
		pWVar2.FreezeProgress = -1.0;
		return;
	}

	[CompilerGenerated]
	internal static Vector3 <BuildPrice>g__Local|100_0(float u, float v, ref BundleMonitor.<>c__DisplayClass100_0 )
	{
		float fVar1;
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 uVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		fVar3 = *param_3;
		fVar4 = param_3[1];
		fVar5 = param_3[2];
		fVar1 = param_3[6];
		fVar6 = fVar3 - param_3[3];
		if (fVar1 == 0.0) {
			fVar3 = fVar6 + param_3[7] * param_1;
		}
		else if (fVar1 == 1.4013e-45) {
			fVar4 = (fVar4 - param_3[4]) + param_3[8] * param_1;
		}
		else {
			if (fVar1 != 2.8026e-45) goto LAB_02736290;
			fVar5 = (fVar5 - param_3[5]) + param_3[9] * param_1;
		}
		fVar1 = param_3[10];
		if (fVar1 == 0.0) {
			fVar3 = fVar6 + param_3[7] * param_2;
		}
		else if ((fVar1 != 1.4013e-45) && (fVar1 != 2.8026e-45)) {
		LAB_02736290:
			func_0x02600a20(fVar3,fVar4,fVar5,&System_IndexOutOfRangeException_TypeInfo);
			this = func_0x02600c80();
			message = func_0x02600a20(&"Invalid Vector3 index!");
			System_IndexOutOfRangeException.ctor(this,message);
			uVar2 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
			FUN_02600b5c(this,uVar2);
		}
		return fVar3;
	}
}

