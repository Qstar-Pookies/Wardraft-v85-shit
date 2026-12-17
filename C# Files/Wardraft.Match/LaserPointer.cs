// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class LaserPointer.Beam // TypeDefIndex: 502
{
	// Fields
	public LineRenderer line; // 0x10
	public Transform dot; // 0x18
	public Transform ring; // 0x20
	public MeshRenderer dotR; // 0x28
	public MeshRenderer ringR; // 0x30
	public readonly Vector3[] pts; // 0x38
	public Vector3 tip; // 0x40
	public Vector3 tipVel; // 0x4C
	public Vector3 ctrl; // 0x58
	public Vector3 ctrlVel; // 0x64
	public Vector3 lastOrigin; // 0x70
	public bool hasState; // 0x7C
	public bool wasSnapped; // 0x7D
	public float hover; // 0x80
	public float hoverVel; // 0x84
	public float clickAt; // 0x88
	public int stepFrame; // 0x8C

	// Methods

	public void .ctor()
	{
		UnityEngine_Vector3_array *pUVar1;

		pUVar1 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x14);
		this.pts = pUVar1;
		func_0x026009b8();
		this.clickAt = -9.0;
		this.stepFrame = -1;
		return;
	}
}

// Namespace: Wardraft.Match
[DefaultExecutionOrder(-60)]
public sealed class LaserPointer : MonoBehaviour // TypeDefIndex: 503
{
	// Fields
	public readonly List<ILaserPanel> Panels; // 0x20
	public bool Active; // 0x28
	[CompilerGenerated]
	private static LaserPointer <Shared>k__BackingField; // 0x0
	private const int Points = 20;
	private static readonly Color BeamColor; // 0x8
	private readonly LaserPointer.Beam[] beams; // 0x30
	private readonly bool[] triggerWasDown; // 0x38
	private readonly bool[] captured; // 0x40
	private readonly int[] lastHover; // 0x48
	private readonly ILaserPanel[] lastPanel; // 0x50
	private readonly bool[] beamOn; // 0x58
	private readonly HandGrabber[] beamHand; // 0x60
	private MaterialPropertyBlock mpb; // 0x68
	private AudioSource hum; // 0x70
	private float humLevel; // 0x78
	private SoundSet hoverSet; // 0x80
	private SoundSet clickSet; // 0x88
	private SoundSet backSet; // 0x90
	private static readonly int ColorId; // 0x18
	public const float ReleaseBelow = 0.3;

	// Properties
	public static LaserPointer Shared { get; set; }
	private static DeathmatchSettings S { get; }

	// Methods

	[CompilerGenerated]
	public static LaserPointer get_Shared()
	{
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_LaserPointer._Shared_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Shared(LaserPointer value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_LaserPointer_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_LaserPointer_TypeInfo,method);
		}
		Wardraft_Match_LaserPointer._Shared_k__BackingField = value;
		pWVar4 = Wardraft_Match_LaserPointer_TypeInfo.static_fields;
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

	public static LaserPointer Ensure()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Object_o *target;
		System_Type_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		longlong *plVar6;
		Wardraft_Match_LaserPointer_o *pWVar7;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Match_LaserPointer._Shared_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar2) {
			if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			return Wardraft_Match_LaserPointer._Shared_k__BackingField;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[UiLaser]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<LaserPointer>__;
		if (target != null) {
			plVar6 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<LaserPointer>__ + 0x38);
			if (plVar6 == (longlong *)0x0) {
				func_0x02600a0c(&System_Type_TypeInfo);
				plVar6 = *(longlong **)(pMVar1 + 0x38);
				if (plVar6 == (longlong *)0x0) {
					func_0x025e3510(pMVar1);
					plVar6 = *(longlong **)(pMVar1 + 0x38);
				}
			}
			handle.value = *plVar6;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = System_Type.GetTypeFromHandle(handle);
			uVar4 = FUN_054637c4(target,pSVar3,0);
			lVar5 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
			if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
				lVar5 = func_0x025e34b4(lVar5);
			}
			lVar5 = func_0x02600b70(uVar4,lVar5);
			lVar8 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
			if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
				lVar8 = func_0x025e34b4(lVar8);
			}
			if (lVar5 == 0) {
				pWVar7 = 0x0;
			}
			else {
				pWVar7 = func_0x02600b70(lVar5,lVar8);
				if (pWVar7 == null) {
					ThrowInvalidCastException(lVar5,lVar8);
				}
			}
			return pWVar7;
		}
		ThrowNullReferenceException();
	}

	private static DeathmatchSettings get_S()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathmatchSettings",  Method_UnityEngine_Resources_Load<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Match_DeathmatchSettings.cached;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_LaserPointer_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Match_LaserPointer_o *pWVar5;

		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_LaserPointer_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_LaserPointer_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar5 = Wardraft_Match_LaserPointer._Shared_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Match_LaserPointer._Shared_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar5,this);
			if (bVar3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pcRam0000000005e1af70 == (code *)0x0) {
					pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
				}
				(*pcRam0000000005e1af70)(0,this);
				return;
			}
		}
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_LaserPointer._Shared_k__BackingField = this;
		pWVar4 = Wardraft_Match_LaserPointer_TypeInfo.static_fields;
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

	private void Start()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_Object_o *x;
		Wardraft_Combat_DeathScreenSettings_o *pWVar6;
		UnityEngine_Object_o *x_00;
		UnityEngine_Object_o *x_01;
		UnityEngine_Object_o *method_00;
		UnityEngine_Mesh_o *mesh;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Transform_o *parent;
		UnityEngine_LineRenderer_o *__this_01;
		UnityEngine_MeshRenderer_o *pUVar9;
		UnityEngine_AudioClip_o *value;
		UnityEngine_AudioSource_o *pUVar10;
		Wardraft_Match_DeathmatchSettings_o *pWVar11;
		Wardraft_Audio_SoundSet_o *pWVar12;
		UnityEngine_Events_UnityAction_o *__this_02;
		System_Delegate_o *pSVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		undefined8 uVar14;
		undefined8 extraout_x1_03;
		undefined8 extraout_x1_04;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		ulong uVar15;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar16;
		Wardraft_Match_LaserPointer_Beam_array *pWVar17;
		int iVar18;
		Wardraft_Match_LaserPointer_o *x_02;
		UnityEngine_Material_o *mat;
		UnityEngine_AudioSource_o **ppUVar19;
		Wardraft_Match_LaserPointer_Beam_o *pWVar20;
		System_String_o *name;
		undefined1 auVar21 [16];

		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_LaserPointer_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_LaserPointer_TypeInfo,method);
			method = extraout_x1_02;
		}
		x_02 = Wardraft_Match_LaserPointer._Shared_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x_02,this);
		if (bVar3) {
			return;
		}
		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		this.mpb = __this_00;
		func_0x026009b8(&this.mpb,__this_00);
		x =  UnityEngine_Resources.Load<object>("UiLaser/M_UiLaserBeam", Method_UnityEngine_Resources_Load<Material>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
			pWVar6 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar6 == null) goto LAB_027b5ecc;
			mat = pWVar6.uiMaterial;
			if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_FrostUi_TypeInfo);
			}
			x = Wardraft_Combat_FrostUi.Queued(mat,0xfda);
		}
		x_00 =  UnityEngine_Resources.Load<object>("UiLaser/M_UiLaserDot", Method_UnityEngine_Resources_Load<Material>__);
		x_01 =  UnityEngine_Resources.Load<object>("UiLaser/M_UiLaserRing", Method_UnityEngine_Resources_Load<Material>__);
		method_00 = x_01;
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c(Wardraft_Match_LaserPointer_TypeInfo);
		}
		mesh = Wardraft_Match_LaserPointer.QuadMesh(method_00);
		uVar15 = 0;
		bVar3 = true;
		do {
			bVar2 = bVar3;
			pWVar17 = this.beams;
			if (pWVar17 == null) goto LAB_027b5ecc;
			pWVar20 = pWVar17[uVar15];
			ppSVar1 = &"[LaserL]";
			if (!bVar2) {
				ppSVar1 = &"[LaserR]";
			}
			name = *ppSVar1;
			pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar7,name);
			if (pUVar7 == null) goto LAB_027b5ecc;
			pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
			parent = UnityEngine_Component.get_transform(this);
			if (pUVar8 == null) goto LAB_027b5ecc;
			UnityEngine_Transform.SetParent(pUVar8,parent,false);
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<LineRenderer>__);
			if (__this_01 == null) goto LAB_027b5ecc;
			UnityEngine_LineRenderer.set_useWorldSpace(__this_01,true);
			UnityEngine_LineRenderer.set_positionCount(__this_01,0x14);
			UnityEngine_LineRenderer.set_widthMultiplier(__this_01,1.0);
			UnityEngine_LineRenderer.set_startWidth(__this_01,0.0016);
			UnityEngine_LineRenderer.set_endWidth(__this_01,0.0032);
			UnityEngine_LineRenderer.set_numCapVertices(__this_01,2);
			UnityEngine_LineRenderer.set_textureMode(__this_01,0);
			UnityEngine_LineRenderer.set_alignment(__this_01,0);
			UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
			UnityEngine_Renderer.set_receiveShadows(__this_01,false);
			UnityEngine_Renderer.set_lightProbeUsage(__this_01,0);
			UnityEngine_Renderer.set_reflectionProbeUsage(__this_01,0);
			UnityEngine_Renderer.set_sharedMaterial(__this_01,x);
			UnityEngine_Renderer.set_enabled(__this_01,false);
			if (pWVar20 == null) goto LAB_027b5ecc;
			pWVar20.line = __this_01;
			func_0x026009b8(&pWVar20.line,__this_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar3) {
				pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
				if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_LaserPointer_TypeInfo);
				}
				pUVar9 = Wardraft_Match_LaserPointer.Billboard(pUVar8,"Dot",mesh,x_00, &pWVar20.dot,in_x5);
				pWVar20.dotR = pUVar9;
				func_0x026009b8();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
			if (bVar3) {
				pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
				if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_LaserPointer_TypeInfo);
				}
				pUVar9 = Wardraft_Match_LaserPointer.Billboard(pUVar8,"Ring",mesh,x_01, &pWVar20.ring,in_x5);
				pWVar20.ringR = pUVar9;
				func_0x026009b8(&pWVar20.ringR,pUVar9);
			}
			uVar15 = 1;
			bVar3 = false;
		} while (bVar2);
		value =  UnityEngine_Resources.Load<object>("UiLaser/UiLaser_Hum", Method_UnityEngine_Resources_Load<AudioClip>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(value,null);
		if (bVar3) {
			pUVar7 = UnityEngine_Component.get_gameObject(this);
			if (pUVar7 == null) goto LAB_027b5ecc;
			pUVar10 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			ppUVar19 = &this.hum;
			*ppUVar19 = pUVar10;
			func_0x026009b8(ppUVar19,pUVar10);
			if (*ppUVar19 == null) goto LAB_027b5ecc;
			UnityEngine_AudioSource.set_clip(*ppUVar19,value);
			if (*ppUVar19 == null) goto LAB_027b5ecc;
			UnityEngine_AudioSource.set_loop(*ppUVar19,true);
			if (*ppUVar19 == null) goto LAB_027b5ecc;
			UnityEngine_AudioSource.set_playOnAwake(*ppUVar19,false);
			if (*ppUVar19 == null) goto LAB_027b5ecc;
			UnityEngine_AudioSource.set_spatialBlend(*ppUVar19,0.0);
			if (*ppUVar19 == null) goto LAB_027b5ecc;
			UnityEngine_AudioSource.set_volume(*ppUVar19,0.0);
			if (*ppUVar19 == null) goto LAB_027b5ecc;
			UnityEngine_AudioSource.set_dopplerLevel(*ppUVar19,0.0);
			if (*ppUVar19 == null) goto LAB_027b5ecc;
			UnityEngine_AudioSource.set_priority(*ppUVar19,200);
			pUVar10 = *ppUVar19;
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01 = 0x0;
			Wardraft_Audio_AudioMix.Route(pUVar10,2);
		}
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar11 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar11 != null) {
			pWVar12 = Wardraft_Match_LaserPointer.SetOf("UiLaser/UiLaser_Hover",0.2,0.05,pWVar11.uiHover,method_01);
			this.hoverSet = pWVar12;
			func_0x026009b8();
			pWVar11 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar11 != null) {
				pWVar12 = Wardraft_Match_LaserPointer.SetOf("UiLaser/UiLaser_Click",0.38,0.03,pWVar11.uiClick,method_01);
				this.clickSet = pWVar12;
				func_0x026009b8();
				pWVar11 = Wardraft_Match_DeathmatchSettings.Get();
				if (pWVar11 != null) {
					pWVar12 = Wardraft_Match_LaserPointer.SetOf("UiLaser/UiLaser_Back",0.34,0.03,pWVar11.uiClick,method_01);
					this.backSet = pWVar12;
					func_0x026009b8();
					__this_02 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo);
					UnityEngine_Events_UnityAction.ctor(__this_02,this, (longlong)Method_Wardraft_Match_LaserPointer_DrawBeams__);
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar14 = 0;
					if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar14 = extraout_x1_04;
					}
					if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar4 = FUN_0543fdf8(__this_02);
					System_Threading_Monitor.Enter( UnityEngine_BeforeRenderHelper.s_OrderBlocks, (bool *)&stack0xffffffffffffffbc);
					iVar18 = 0;
					while( true ) {
						if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
						}
						pSVar16 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
						if (*(int *)(pSVar16 + 0x18) <= iVar18) break;
						if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
							pSVar16 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
							if (pSVar16 == null)
							{
								ThrowNullReferenceException();
							}
						}
						iVar5 = FUN_036e6bd4(pSVar16,iVar18, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
						if (iVar4 < iVar5) break;
						if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar16 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
						iVar5 = FUN_036e6bd4(pSVar16,iVar18, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
						if (iVar4 == iVar5) {
							if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar16 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
							if (pSVar16 == null)
							{
								ThrowNullReferenceException();
							}
							auVar21 = FUN_036e6bd4(pSVar16,iVar18, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
							pSVar13 = System_Delegate.Combine(auVar21._8_8_,__this_02);
							if (pSVar13 != null) {
								if (pSVar13.klass != UnityEngine_Events_UnityAction_TypeInfo) {
									ThrowInvalidCastException(pSVar13);
								}
								if (pSVar13.klass != UnityEngine_Events_UnityAction_TypeInfo) {
									ThrowInvalidCastException(pSVar13);
								}
							}
							func_0x026009b8(&stack0xffffffffffffff98,pSVar13);
							pSVar16 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
							if (pSVar16 != null)
							{
								FUN_036e6c2c(pSVar16,iVar18,auVar21._0_8_,pSVar13, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
								return;
							}
							ThrowNullReferenceException();
						}
						iVar18 = iVar18 + 1;
					}
					pSVar13 = System_Delegate.Combine(0x0,__this_02);
					if (pSVar13 != null) {
						if (pSVar13.klass != UnityEngine_Events_UnityAction_TypeInfo) {
							ThrowInvalidCastException(pSVar13);
						}
						if (pSVar13.klass != UnityEngine_Events_UnityAction_TypeInfo) {
							ThrowInvalidCastException(pSVar13);
						}
					}
					func_0x026009b8(&stack0xffffffffffffffa8,pSVar13);
					if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
					if (pSVar16 != null) {
						FUN_036e7ce8(pSVar16,iVar18,iVar4,pSVar13, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_Insert__);
						return;
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_027b5ecc:
		ThrowNullReferenceException();
	}

	private static SoundSet SetOf(string path, float vol, float pitchRandom, SoundSet fallback)
	{
		bool bVar1;
		UnityEngine_AudioClip_o *x;
		Wardraft_Audio_SoundSet_o *this;
		UnityEngine_AudioClip_array *pUVar2;

		x =  UnityEngine_Resources.Load<object>(path,Method_UnityEngine_Resources_Load<AudioClip>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return fallback;
		}
		this = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		Wardraft_Audio_SoundSet.ctor(this);
		pUVar2 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
		if (pUVar2 != null) {
			pUVar2[0] = x;
			func_0x026009b8(pUVar2.m_Items,x);
			if (this != null) {
				this.clips = pUVar2;
				func_0x026009b8(&this.clips,pUVar2);
				this.volume = vol;
				this.pitchRandom = pitchRandom;
				this.volumeRandom = 0.0;
				this.pitch = 1.0;
				this.minDistance = 0.5;
				this.maxDistance = 5.0;
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	private static Mesh QuadMesh()
	{
		uint uVar1;
		UnityEngine_Object_o *this;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Int32_array *value_01;
		UnityEngine_Vector3_StaticFields *pUVar2;
		undefined4 uVar3;
		UnityEngine_Vector2_o UVar4;
		undefined4 uVar5;
		float fVar6;
		undefined8 uVar7;
		UnityEngine_Bounds_o UStack_48;

		this = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(this);
		if (this != null) {
			UnityEngine_Object.set_name(this,"LaserQuad");
			value = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
			if (value != null) {
				uVar1 = (uint)value.Length;
				if (uVar1 != 0) {
					value[0].x = -0.5;
					value[0].y = -0.5;
					value[0].z = 0.0;
					if (uVar1 != 1) {
						value[1].z = 0.0;
						value[1].x = 0.5;
						value[1].y = -0.5;
						if (2 < uVar1) {
							value[2].x = 0.5;
							value[2].y = 0.5;
							value[2].z = 0.0;
							if (uVar1 != 3) {
								value[3].x = -0.5;
								value[3].y = 0.5;
								value[3].z = 0.0;
								UnityEngine_Mesh.set_vertices(this,value);
								value_00 =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
								if (value_00 == null) goto LAB_027b6150;
								uVar1 = (uint)value_00.Length;
								if ((uVar1 != 0) && (value_00[0].x = 0.0, value_00[0].y = 0.0, uVar1 != 1)) {
									value_00[1].x = 1.0;
									value_00[1].y = 0.0;
									if (2 < uVar1) {
										UVar4 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
										value_00[2] = UVar4;
										if (uVar1 != 3) {
											value_00[3].x = 0.0;
											value_00[3].y = 1.0;
											UnityEngine_Mesh.set_uv(this,value_00);
											value_01 = func_0x02600adc(int___TypeInfo,6);
											System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(value_01, _Field_<PrivateImplementationDetails>_0C6A9A02BE5F7EB53FB20C6B5B3C610B857B50E630614FEC5F4BFCD7FC6F1567);
											UnityEngine_Mesh.set_triangles(this,value_01);
											pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
											uVar7._0_4_ = (pUVar2.zeroVector).x;
											uVar7._4_4_ = (pUVar2.zeroVector).y;
											fVar6 = (pUVar2.zeroVector).z;
											if (cRam0000000005e09063 == '\0') {
												func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
												cRam0000000005e09063 = '\x01';
												pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
											}
											uVar3 = (pUVar2.oneVector).x;
											uVar5 = (pUVar2.oneVector).y;
											UStack_48.m_Extents.x = (float)uVar3 * 0.5;
											UStack_48.m_Extents.y = (float)uVar5 * 0.5;
											UStack_48.m_Extents.z = (pUVar2.oneVector).z * 0.5;
											UStack_48.m_Center._0_8_ = uVar7;
											UStack_48.m_Center.z = fVar6;
											UnityEngine_Mesh.set_bounds(this,&UStack_48);
											return this;
										}
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_027b6150:
		ThrowNullReferenceException();
	}

	private static MeshRenderer Billboard(Transform parent, string name, Mesh mesh, Material m, out Transform t)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Renderer_o *__this_01;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (pUVar1 = UnityEngine_GameObject.get_transform(this), pUVar1 != null)) {
			UnityEngine_Transform.SetParent(pUVar1,parent,false);
			__this_00 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if (__this_00 != null) {
				UnityEngine_MeshFilter.set_sharedMesh(__this_00,mesh);
				__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
				if (__this_01 != null) {
					UnityEngine_Renderer.set_sharedMaterial(__this_01,m);
					UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
					UnityEngine_Renderer.set_receiveShadows(__this_01,false);
					UnityEngine_Renderer.set_lightProbeUsage(__this_01,0);
					UnityEngine_Renderer.set_reflectionProbeUsage(__this_01,0);
					UnityEngine_Renderer.set_enabled(__this_01,false);
					pUVar1 = UnityEngine_GameObject.get_transform(this);
					*t = pUVar1;
					func_0x026009b8(t,pUVar1);
					return __this_01;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Events_UnityAction_o *__this_00;
		Wardraft_Match_LaserPointer_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Match_LaserPointer_o *x;

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Match_LaserPointer_DrawBeams__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.remove_onBeforeRender(__this_00);
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_LaserPointer._Shared_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_LaserPointer._Shared_k__BackingField = 0x0;
			pWVar4 = Wardraft_Match_LaserPointer_TypeInfo.static_fields;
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
		return;
	}

	private void OnDisable()
	{
		Il2CppObject *x;
		bool bVar1;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
		}
		__this_00 = Wardraft_Interaction_HandGrabber.All;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			while( true ) {
				do {
					bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
					x = SStack_48._current;
					if (!bVar1) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
						return;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
				} while (!bVar1);
				if (x == null) break;
				*(undefined1 *)((long)&(((long)x + 0xd8)).klass + 2) = 0;
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private bool Usable(ILaserPanel p)
	{
		ushort uVar1;
		undefined1 uVar2;
		VirtualInvokeData *pVVar3;
		long *plVar4;
		undefined8 *puVar5;
		Wardraft_Match_ILaserPanel_c *pWVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;

		if (p != null) {
			pWVar6 = p.klass;
			uVar1._0_1_ = (pWVar6._2).rank;
			uVar1._1_1_ = (pWVar6._2).minimumAlignment;
			uVar8 = (ulong)uVar1;
			if (uVar8 != 0) {
				piVar9 = &((pWVar6._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Match_ILaserPanel_TypeInfo) {
						pVVar3 = pWVar6.vtable + *piVar9;
						goto LAB_027b680c;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar3 = (VirtualInvokeData *)func_0x025e35b8(p,Wardraft_Match_ILaserPanel_TypeInfo,0);
		LAB_027b680c:
			uVar8 = (*pVVar3.methodPtr)(p,pVVar3.method);
			if ((uVar8 & 1) != 0) {
				if (this.Active != false) {
					return true;
				}
				plVar4 = (long *)func_0x02600b70(p,Wardraft_Match_ILaserPanelExtras_TypeInfo);
				if (plVar4 == (long *)0x0) {
					return false;
				}
				lVar7 = *plVar4;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_ILaserPanelExtras_c **)(piVar9 + -2) == Wardraft_Match_ILaserPanelExtras_TypeInfo) {
							puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
							goto LAB_027b68a4;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				puVar5 = (undefined8 *)func_0x025e35b8(plVar4,Wardraft_Match_ILaserPanelExtras_TypeInfo,0);
		LAB_027b68a4:
				uVar2 = (*(code *)*puVar5)(plVar4,puVar5[1]);
				return (bool)uVar2;
			}
		}
		return false;
	}

	private bool Cast(Ray ray, out ILaserPanel on, out int button, out Vector3 point)
	{
		ushort uVar1;
		bool bVar2;
		System_Collections_Generic_List_ILaserPanel__o *__this_00;
		Wardraft_Match_ILaserPanel_o *p;
		VirtualInvokeData *pVVar3;
		MethodInfo *method_00;
		float fVar4;
		undefined8 uVar5;
		Wardraft_Match_ILaserPanel_c *pWVar6;
		ulong uVar7;
		int *piVar8;
		int index;
		float fVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		int iStack_94;
		float fStack_90;
		float fStack_8c;
		float fStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;

		fStack_88 = 0.0;
		fStack_90 = 0.0;
		fStack_8c = 0.0;
		iStack_94 = 0;
		*on = 0x0;
		func_0x026009b8(on,0);
		*button = -1;
		point.z = 0.0;
		point.x = 0.0;
		point.y = 0.0;
		__this_00 = this.Panels;
		if (__this_00 != null) {
			index = 0;
			fVar4 = 3.4028235e+38;
			do {
				if (__this_00._size <= index) {
					return *on != 0x0;
				}
				method_00 = Method_System_Collections_Generic_List<ILaserPanel>_get_Item__;
				p =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<ILaserPanel>_get_Item__);
				bVar2 = Wardraft_Match_LaserPointer.Usable(this,p,method_00);
				if (bVar2) {
					uVar5._0_4_ = (ray.m_Direction).y;
					uVar5._4_4_ = (ray.m_Direction).z;
					uVar11 = *(undefined8 *)&(ray.m_Origin).z;
					uVar10._0_4_ = (ray.m_Origin).x;
					uVar10._4_4_ = (ray.m_Origin).y;
					if (p == null) break;
					pWVar6 = p.klass;
					uVar1._0_1_ = (pWVar6._2).rank;
					uVar1._1_1_ = (pWVar6._2).minimumAlignment;
					uVar7 = (ulong)uVar1;
					if (uVar7 != 0) {
						piVar8 = &((pWVar6._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Match_ILaserPanel_TypeInfo) {
								pVVar3 = pWVar6.vtable + (*piVar8 + 1);
								goto LAB_027b6a10;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					pVVar3 = (VirtualInvokeData *)func_0x025e35b8(p,Wardraft_Match_ILaserPanel_TypeInfo,1);
		LAB_027b6a10:
					uStack_80 = uVar10;
					uStack_78 = uVar11;
					uStack_70 = uVar5;
					uVar7 = (*pVVar3.methodPtr)(p,&uStack_80,&fStack_90,&iStack_94,pVVar3.method);
					if (((uVar7 & 1) != 0) && (uVar12 = (ray.m_Origin).y, uVar13 = (ray.m_Origin).z, fVar9 = fStack_90 - (ray.m_Origin).x, fVar9 = fVar9 * fVar9 + (fStack_8c - (float)uVar12) * (fStack_8c - (float)uVar12) + (fStack_88 - (float)uVar13) * (fStack_88 - (float)uVar13), fVar9 < fVar4)) {
						*on = p;
						func_0x026009b8(on,p);
						*button = iStack_94;
						point.z = fStack_88;
						point.x = fStack_90;
						point.y = fStack_8c;
						fVar4 = fVar9;
					}
				}
				__this_00 = this.Panels;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	[BeforeRenderOrder(2100)]
	private void DrawBeams()
	{
		undefined4 uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		uint uVar9;
		bool bVar10;
		bool bVar11;
		int iVar12;
		int iVar13;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar14;
		long *plVar15;
		undefined8 *puVar16;
		MethodInfo *in_x5;
		Wardraft_Match_LaserPointer_Beam_array *pWVar17;
		System_Boolean_array *pSVar18;
		long lVar19;
		UnityEngine_Vector3_StaticFields *pUVar20;
		long lVar21;
		Wardraft_Match_LaserPointer_StaticFields *pWVar22;
		UnityEngine_Quaternion_StaticFields *pUVar23;
		Wardraft_Interaction_HandGrabber_array *pWVar24;
		ulong uVar25;
		int *piVar26;
		UnityEngine_Vector3_array *pUVar27;
		Wardraft_Match_LaserPointer_Beam_o *pWVar28;
		Wardraft_Interaction_HandGrabber_o *x_00;
		UnityEngine_MaterialPropertyBlock_o *pUVar29;
		UnityEngine_Object_o *pUVar30;
		UnityEngine_LineRenderer_o *__this_00;
		uint uVar31;
		undefined4 uVar32;
		undefined4 uVar35;
		undefined8 uVar34;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		undefined8 uVar42;
		float fVar44;
		undefined1 auVar45 [8];
		float fVar46;
		undefined4 uVar48;
		undefined8 uVar49;
		undefined4 uVar51;
		float fVar52;
		float fVar54;
		undefined8 uVar55;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		float fVar63;
		float fVar64;
		float fVar65;
		float fVar66;
		float fVar67;
		float fVar68;
		UnityEngine_Vector3_o UVar69;
		UnityEngine_Vector3_o UVar70;
		UnityEngine_Vector3_o forward;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Quaternion_o UVar71;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Ray_o UStack_e0;
		UnityEngine_Vector3_o UStack_c8;
		undefined1 auStack_b8 [8];
		undefined8 uStack_b0;
		Wardraft_Match_ILaserPanel_o *pWStack_a8;
		float fVar33;
		float fVar36;
		float fVar41;
		float fVar43;
		float fVar47;
		float fVar50;
		float fVar53;
		float fVar56;

		uStack_b0 = 0;
		pWStack_a8 = 0x0;
		auStack_b8._0_4_ = 0.0;
		auStack_b8._4_4_ = 0.0;
		UStack_c8.z = 0.0;
		UStack_c8.x = 0.0;
		UStack_c8.y = 0.0;
		x = UnityEngine_Camera.get_main();
		uVar31 = 0;
		do {
			pWVar17 = this.beams;
			if (pWVar17 == null) goto LAB_027b7890;
			if ((uint)pWVar17.Length <= uVar31) goto LAB_027b7894;
			pWVar24 = this.beamHand;
			if (pWVar24 == null) goto LAB_027b7890;
			if ((uint)pWVar24.Length <= uVar31) goto LAB_027b7894;
			pWVar28 = pWVar17[(int)uVar31];
			if (pWVar28 == null) goto LAB_027b7890;
			x_00 = pWVar24[(int)uVar31];
			pUVar30 = pWVar28.line;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Equality(pUVar30,null);
			if (!bVar10) {
				pSVar18 = this.beamOn;
				if (pSVar18 == null) goto LAB_027b7890;
				if ((uint)pSVar18.Length <= uVar31) goto LAB_027b7894;
				if (pSVar18[(int)uVar31] != false) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Equality(x_00,null);
					if (!bVar10) {
						if ((x_00 == null) || (pUVar14 = UnityEngine_Component.get_transform(x_00), pUVar14 == null)) goto LAB_027b7890;
						UVar69 = UnityEngine_Transform.get_position(pUVar14);
						fVar60 = UVar69.z;
						fVar59 = UVar69.y;
						fVar58 = UVar69.x;
						pUVar14 = UnityEngine_Component.get_transform(x_00);
						if (pUVar14 == null) goto LAB_027b7890;
						UVar69 = UnityEngine_Transform.get_forward(pUVar14);
						fVar54 = UVar69.z;
						fVar52 = UVar69.y;
						fVar44 = UVar69.x;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar40 = SQRT(fVar54 * fVar54 + fVar44 * fVar44 + fVar52 * fVar52);
						if (fVar40 <= 1e-05) {
							pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
							UStack_e0.m_Direction.x = (pUVar20.zeroVector).x;
							UStack_e0.m_Direction.y = (pUVar20.zeroVector).y;
							UStack_e0.m_Direction.z = (pUVar20.zeroVector).z;
						}
						else {
							UStack_e0.m_Direction.x = fVar44 / fVar40;
							UStack_e0.m_Direction.y = fVar52 / fVar40;
							UStack_e0.m_Direction.z = fVar54 / fVar40;
						}
						UStack_e0.m_Origin.x = fVar58;
						UStack_e0.m_Origin.y = fVar59;
						UStack_e0.m_Origin.z = fVar60;
						bVar10 = Wardraft_Match_LaserPointer.Cast(this,&UStack_e0,&pWStack_a8,(int *)((long)&uStack_b0 + 4), auStack_b8,in_x5);
						lVar21 = uStack_b0;
						auVar45 = auStack_b8;
						if (!bVar10) goto LAB_027b6dfc;
						uVar9 = uStack_b0._4_4_;
						fVar40 = (float)uStack_b0;
						if (uStack_b0 < 0) {
							bVar10 = false;
						}
						else {
							plVar15 = (long *)func_0x02600b70(pWStack_a8,Wardraft_Match_ILaserPanelExtras_TypeInfo);
							if (plVar15 != (long *)0x0) {
								lVar19 = *plVar15;
								uVar25 = (ulong)*(ushort *)(lVar19 + 0x12e);
								if (uVar25 != 0) {
									piVar26 = (int *)(*(long *)(lVar19 + 0xb0) + 8);
									do {
										if (*(Wardraft_Match_ILaserPanelExtras_c **)(piVar26 + -2) == Wardraft_Match_ILaserPanelExtras_TypeInfo) {
											puVar16 = (undefined8 *)(lVar19 + (long)(*piVar26 + 1) * 0x10 + 0x138);
											goto LAB_027b6ef0;
										}
										uVar25 = uVar25 - 1;
										piVar26 = piVar26 + 4;
									} while (uVar25 != 0);
								}
								puVar16 = (undefined8 *) func_0x025e35b8(plVar15,Wardraft_Match_ILaserPanelExtras_TypeInfo,1);
		LAB_027b6ef0:
								uVar25 = (*(code *)*puVar16)(plVar15,uVar9,&UStack_c8,puVar16[1]);
								if ((uVar25 & 1) != 0) {
									bVar10 = true;
									auVar45 = (undefined1  [8])UStack_c8._0_8_;
									fVar40 = UStack_c8.z;
									goto LAB_027b6f20;
								}
							}
							bVar10 = false;
						}
		LAB_027b6f20:
						fVar64 = auVar45._0_4_;
						fVar46 = auVar45._4_4_;
						if ((pWVar28.hasState == false) || (uVar32 = (pWVar28.tip).x, uVar35 = (pWVar28.tip).y, fVar37 = (pWVar28.tip).z - fVar40, 0.36 < ((float)uVar32 - fVar64) * ((float)uVar32 - fVar64) + ((float)uVar35 - fVar46) * ((float)uVar35 - fVar46) + fVar37 * fVar37)) {
							(pWVar28.tip).x = auVar45._0_4_;
							(pWVar28.tip).y = auVar45._4_4_;
							(pWVar28.tip).z = fVar40;
							pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar37 = (pUVar20.zeroVector).y;
							fVar38 = (pUVar20.zeroVector).z;
							(pWVar28.tipVel).x = (pUVar20.zeroVector).x;
							(pWVar28.tipVel).y = fVar37;
							(pWVar28.tipVel).z = fVar38;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar37 = SQRT((fVar60 - fVar40) * (fVar60 - fVar40) + (fVar59 - fVar46) * (fVar59 - fVar46) + (fVar58 - fVar64) * (fVar58 - fVar64)) * 0.45;
							(pWVar28.ctrl).x = fVar44 * fVar37;
							(pWVar28.ctrl).y = fVar52 * fVar37;
							(pWVar28.ctrl).z = fVar54 * fVar37;
							pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar37 = (pUVar20.zeroVector).x;
							fVar38 = (pUVar20.zeroVector).y;
							fVar39 = (pUVar20.zeroVector).z;
							(pWVar28.lastOrigin).y = fVar59;
							(pWVar28.lastOrigin).z = fVar60;
							(pWVar28.ctrlVel).x = fVar37;
							(pWVar28.ctrlVel).y = fVar38;
							(pWVar28.ctrlVel).z = fVar39;
							(pWVar28.lastOrigin).x = fVar58;
							pWVar28.hasState = true;
						}
						iVar13 = pWVar28.stepFrame;
						iVar12 = UnityEngine_Time.get_frameCount();
						if (iVar13 == iVar12) {
							uVar34._0_4_ = (pWVar28.ctrl).x;
							uVar34._4_4_ = (pWVar28.ctrl).y;
							fVar38 = (pWVar28.ctrl).z;
						}
						else {
							iVar13 = UnityEngine_Time.get_frameCount();
							pWVar28.stepFrame = iVar13;
							fVar37 = UnityEngine_Time.get_unscaledDeltaTime();
							(pWVar28.lastOrigin).z = fVar60;
							(pWVar28.lastOrigin).x = fVar58;
							(pWVar28.lastOrigin).y = fVar59;
							fVar38 = (pWVar28.tip).x;
							fVar61 = (pWVar28.tip).y;
							fVar39 = (pWVar28.tip).z;
							if (fVar37 < 0.0) {
								fVar37 = 0.0;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar38 = fVar58 - fVar38;
							fVar61 = fVar59 - fVar61;
							fVar66 = 1156.0;
							fVar39 = fVar60 - fVar39;
							fVar68 = 54.4;
							iVar13 = -0x80000000;
							if ((float)(int)(fVar37 / 0.008) != INFINITY) {
								iVar13 = (int)(fVar37 / 0.008);
							}
							if (iVar13 < 2) {
								iVar13 = 1;
							}
							fVar62 = SQRT(fVar39 * fVar39 + fVar38 * fVar38 + fVar61 * fVar61) * 0.45;
							uVar42._0_4_ = (pWVar28.tipVel).x;
							uVar42._4_4_ = (pWVar28.tipVel).y;
							fVar39 = (pWVar28.tipVel).z;
							uVar49._0_4_ = (pWVar28.tip).x;
							uVar49._4_4_ = (pWVar28.tip).y;
							fVar61 = (pWVar28.tip).z;
							uVar55._0_4_ = (pWVar28.ctrlVel).x;
							uVar55._4_4_ = (pWVar28.ctrlVel).y;
							fVar57 = (pWVar28.ctrlVel).z;
							uVar34._0_4_ = (pWVar28.ctrl).x;
							uVar34._4_4_ = (pWVar28.ctrl).y;
							fVar38 = (pWVar28.ctrl).z;
							fVar63 = pWVar28.hover;
							fVar65 = pWVar28.hoverVel;
							if (!bVar10) {
								fVar66 = 3600.0;
							}
							fVar37 = fVar37 / (float)iVar13;
							if (!bVar10) {
								fVar68 = 120.0;
							}
							fVar67 = 1.0;
							if (lVar21 < 0) {
								fVar67 = 0.0;
							}
							do {
								fVar36 = (float)((ulong)uVar34 >> 0x20);
								fVar50 = (float)((ulong)uVar49 >> 0x20);
								fVar43 = (float)((ulong)uVar42 >> 0x20);
								fVar41 = (float)uVar42 + fVar37 * (fVar66 * (fVar64 - (float)uVar49) - fVar68 * (float)uVar42);
								fVar43 = fVar43 + fVar37 * (fVar66 * (fVar46 - fVar50) - fVar68 * fVar43);
								uVar42 = CONCAT44(fVar43,fVar41);
								fVar39 = fVar39 + fVar37 * (fVar66 * (fVar40 - fVar61) - fVar68 * fVar39);
								fVar56 = (float)((ulong)uVar55 >> 0x20);
								fVar53 = (float)uVar55 + fVar37 * ((fVar44 * fVar62 - (float)uVar34) * 289.0 + (float)uVar55 * -11.56);
								fVar56 = fVar56 + fVar37 * ((fVar52 * fVar62 - fVar36) * 289.0 + fVar56 * -11.56);
								uVar55 = CONCAT44(fVar56,fVar53);
								fVar65 = fVar65 + fVar37 * ((fVar67 - fVar63) * 676.0 + fVar65 * -26.0);
								fVar57 = fVar57 + fVar37 * ((fVar54 * fVar62 - fVar38) * 289.0 - fVar57 * 11.56);
								fVar47 = (float)uVar49 + fVar37 * fVar41;
								fVar50 = fVar50 + fVar37 * fVar43;
								uVar49 = CONCAT44(fVar50,fVar47);
								iVar13 = iVar13 + -1;
								fVar61 = fVar61 + fVar37 * fVar39;
								fVar33 = (float)uVar34 + fVar37 * fVar53;
								fVar36 = fVar36 + fVar37 * fVar56;
								uVar34 = CONCAT44(fVar36,fVar33);
								fVar38 = fVar38 + fVar37 * fVar57;
								fVar63 = fVar63 + fVar37 * fVar65;
							} while (iVar13 != 0);
							(pWVar28.tipVel).x = fVar41;
							(pWVar28.tipVel).y = fVar43;
							(pWVar28.tipVel).z = fVar39;
							(pWVar28.tip).x = fVar47;
							(pWVar28.tip).y = fVar50;
							(pWVar28.tip).z = fVar61;
							(pWVar28.ctrlVel).x = fVar53;
							(pWVar28.ctrlVel).y = fVar56;
							(pWVar28.ctrlVel).z = fVar57;
							(pWVar28.ctrl).x = fVar33;
							(pWVar28.ctrl).y = fVar36;
							(pWVar28.ctrl).z = fVar38;
							pWVar28.hover = fVar63;
							pWVar28.hoverVel = fVar65;
							pWVar28.wasSnapped = bVar10;
						}
						uVar25 = 0;
						lVar21 = 0;
						do {
							pUVar27 = pWVar28.pts;
							if (pUVar27 == null) goto LAB_027b7890;
							if ((uint)pUVar27.Length <= uVar25) goto LAB_027b7894;
							uVar48 = (pWVar28.tip).x;
							uVar51 = (pWVar28.tip).y;
							fVar52 = (pWVar28.tip).z;
							fVar44 = (float)(int)uVar25 / 19.0;
							fVar54 = 1.0 - fVar44;
							fVar64 = fVar54 * fVar54;
							fVar40 = fVar44 * fVar44;
							fVar44 = fVar44 * (fVar54 + fVar54);
							uVar25 = uVar25 + 1;
							*(ulong *)((long)&pUVar27[0].x + lVar21) = CONCAT44(fVar59 * fVar64 + (fVar59 + (float)((ulong)uVar34 >> 0x20)) * fVar44 + (float)uVar51 * fVar40, fVar58 * fVar64 + (fVar58 + (float)uVar34) * fVar44 + (float)uVar48 * fVar40);
							*(float *)((long)&pUVar27[0].z + lVar21) = fVar60 * fVar64 + (fVar60 + fVar38) * fVar44 + fVar40 * fVar52;
							lVar21 = lVar21 + 0xc;
						} while (uVar25 != 0x14);
						pUVar27 = pWVar28.pts;
						if (pUVar27 == null) goto LAB_027b7890;
						if ((int)pUVar27.Length == 0) {
		LAB_027b7894:
							ThrowIndexOutOfRangeException();
						}
						pUVar27[0].x = fVar58;
						pUVar27[0].y = fVar59;
						pUVar27[0].z = fVar60;
						if (pWVar28.line == null) goto LAB_027b7890;
						UnityEngine_LineRenderer.SetPositions(pWVar28.line,pWVar28.pts);
						__this_00 = pWVar28.line;
						if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (__this_00 == null) goto LAB_027b7890;
						pWVar22 = Wardraft_Match_LaserPointer_TypeInfo.static_fields;
						fVar58 = *(float *)(&UNK_011569c0 /* constant table: float[] {0.6, 0.95, 0.035, 2.5} or int[] {1058642330, 1064514355, 1024416809, 1075838976} */ + (ulong)(~uVar9 >> 0x1f) * 4);
						value.b = (pWVar22.BeamColor).b;
						uVar1 = (pWVar22.BeamColor).r;
						uVar2 = (pWVar22.BeamColor).g;
						value.g = (float)uVar2;
						value.r = (float)uVar1;
						value.a = fVar58 * 0.35;
						UnityEngine_LineRenderer.set_startColor(__this_00,value);
						if (pWVar28.line == null) goto LAB_027b7890;
						pWVar22 = Wardraft_Match_LaserPointer_TypeInfo.static_fields;
						value_00.b = (pWVar22.BeamColor).b;
						uVar3 = (pWVar22.BeamColor).r;
						uVar4 = (pWVar22.BeamColor).g;
						value_00.g = (float)uVar4;
						value_00.r = (float)uVar3;
						value_00.a = fVar58;
						UnityEngine_LineRenderer.set_endColor(pWVar28.line,value_00);
						if (pWVar28.line == null) goto LAB_027b7890;
						bVar10 = UnityEngine_Renderer.get_enabled(pWVar28.line);
						if (!bVar10) {
							if (pWVar28.line == null) goto LAB_027b7890;
							UnityEngine_Renderer.set_enabled(pWVar28.line,true);
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar10) {
							if (x == null) goto LAB_027b7890;
							fVar58 = (pWVar28.tip).x;
							fVar59 = (pWVar28.tip).y;
							fVar60 = (pWVar28.tip).z;
							pUVar14 = UnityEngine_Component.get_transform(x);
							if (pUVar14 == null) goto LAB_027b7890;
							UVar69 = UnityEngine_Transform.get_position(pUVar14);
							pUVar14 = UnityEngine_Component.get_transform(x);
							if (pUVar14 == null) goto LAB_027b7890;
							UVar70 = UnityEngine_Transform.get_up(pUVar14);
							forward.y = fVar59 - UVar69.y;
							forward.x = fVar58 - UVar69.x;
							forward.z = fVar60 - UVar69.z;
							UVar71 = UnityEngine_Quaternion.LookRotation(forward,UVar70);
							fVar44 = UVar71.w;
							fVar60 = UVar71.z;
							fVar59 = UVar71.y;
							fVar58 = UVar71.x;
						}
						else {
							pUVar23 = UnityEngine_Quaternion_TypeInfo.static_fields;
							fVar58 = (pUVar23.identityQuaternion).x;
							fVar59 = (pUVar23.identityQuaternion).y;
							fVar60 = (pUVar23.identityQuaternion).z;
							fVar44 = (pUVar23.identityQuaternion).w;
						}
						pUVar30 = pWVar28.dotR;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = UnityEngine_Object.op_Inequality(pUVar30,null);
						if (bVar10) {
							if (pWVar28.dotR == null) goto LAB_027b7890;
							bVar10 = UnityEngine_Renderer.get_enabled(pWVar28.dotR);
							if (!bVar10) {
								if (pWVar28.dotR == null) goto LAB_027b7890;
								UnityEngine_Renderer.set_enabled(pWVar28.dotR,true);
							}
							if (pWVar28.dot == null) goto LAB_027b7890;
							fVar52 = pWVar28.hover;
							UVar71.y = fVar59;
							UVar71.x = fVar58;
							UVar71.w = fVar44;
							UVar71.z = fVar60;
							UnityEngine_Transform.SetPositionAndRotation(pWVar28.dot,pWVar28.tip,UVar71);
							if (pWVar28.dot == null) goto LAB_027b7890;
							fVar52 = fVar52 * 0.013 + 0.011;
							if (fVar52 <= 0.004) {
								fVar52 = 0.004;
							}
							UVar69.y = fVar52;
							UVar69.x = fVar52;
							UVar69.z = fVar52;
							UnityEngine_Transform.set_localScale(pWVar28.dot,UVar69);
							pUVar29 = this.mpb;
							if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar54 = pWVar28.hover;
							fVar52 = fVar54;
							if (1.0 < fVar54) {
								fVar52 = 1.0;
							}
							if (fVar54 < 0.0) {
								fVar52 = 0.0;
							}
							if (pUVar29 == null) goto LAB_027b7890;
							pWVar22 = Wardraft_Match_LaserPointer_TypeInfo.static_fields;
							value_01.b = (pWVar22.BeamColor).b;
							uVar5 = (pWVar22.BeamColor).r;
							uVar6 = (pWVar22.BeamColor).g;
							value_01.g = (float)uVar6;
							value_01.r = (float)uVar5;
							if (fVar52 <= 0.0) {
								fVar52 = 0.0;
							}
							value_01.a = fVar52 * 0.45 + 0.55;
							UnityEngine_MaterialPropertyBlock.SetColor(pUVar29,pWVar22.ColorId,value_01);
							if (pWVar28.dotR == null) goto LAB_027b7890;
							UnityEngine_Renderer.SetPropertyBlock(pWVar28.dotR,this.mpb);
						}
						pUVar30 = pWVar28.ringR;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = UnityEngine_Object.op_Inequality(pUVar30,null);
						if (bVar10) {
							fVar52 = UnityEngine_Time.get_unscaledTime();
							fVar52 = (fVar52 - pWVar28.clickAt) / 0.32;
							if (pWVar28.ringR == null) goto LAB_027b7890;
							bVar10 = 0.0 <= fVar52 && fVar52 < 1.0;
							bVar11 = UnityEngine_Renderer.get_enabled(pWVar28.ringR);
							if (bVar10 != bVar11) {
								if (pWVar28.ringR == null) goto LAB_027b7890;
								UnityEngine_Renderer.set_enabled(pWVar28.ringR,bVar10);
							}
							if (0.0 <= fVar52 && fVar52 < 1.0) {
								fVar52 = 1.0 - fVar52;
								fVar40 = 1.0 - fVar52 * fVar52;
								fVar54 = fVar40;
								if (1.0 < fVar40) {
									fVar54 = 1.0;
								}
								fVar54 = fVar54 * 0.059 + 0.016;
								if (fVar40 < 0.0) {
									fVar54 = 0.016;
								}
								if (pWVar28.ring == null) goto LAB_027b7890;
								rotation.y = fVar59;
								rotation.x = fVar58;
								rotation.w = fVar44;
								rotation.z = fVar60;
								UnityEngine_Transform.SetPositionAndRotation(pWVar28.ring,pWVar28.tip,rotation);
								if (pWVar28.ring == null) goto LAB_027b7890;
								UVar70.y = fVar54;
								UVar70.x = fVar54;
								UVar70.z = fVar54;
								UnityEngine_Transform.set_localScale(pWVar28.ring,UVar70);
								pUVar29 = this.mpb;
								if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar29 == null) goto LAB_027b7890;
								pWVar22 = Wardraft_Match_LaserPointer_TypeInfo.static_fields;
								value_02.b = (pWVar22.BeamColor).b;
								uVar7 = (pWVar22.BeamColor).r;
								uVar8 = (pWVar22.BeamColor).g;
								value_02.g = (float)uVar8;
								value_02.r = (float)uVar7;
								value_02.a = fVar52 * 0.9;
								UnityEngine_MaterialPropertyBlock.SetColor(pUVar29,pWVar22.ColorId,value_02);
								if (pWVar28.ringR == null) goto LAB_027b7890;
								UnityEngine_Renderer.SetPropertyBlock(pWVar28.ringR,this.mpb);
							}
						}
						goto LAB_027b6ec8;
					}
				}
		LAB_027b6dfc:
				if (pWVar28.line == null) {
		LAB_027b7890:
					ThrowNullReferenceException();
				}
				bVar10 = UnityEngine_Renderer.get_enabled(pWVar28.line);
				if (bVar10) {
					if (pWVar28.line == null) goto LAB_027b7890;
					UnityEngine_Renderer.set_enabled(pWVar28.line,false);
				}
				pUVar30 = pWVar28.dotR;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar30,null);
				if (bVar10) {
					if (pWVar28.dotR == null) goto LAB_027b7890;
					bVar10 = UnityEngine_Renderer.get_enabled(pWVar28.dotR);
					if (bVar10) {
						if (pWVar28.dotR == null) goto LAB_027b7890;
						UnityEngine_Renderer.set_enabled(pWVar28.dotR,false);
					}
				}
				pUVar30 = pWVar28.ringR;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar30,null);
				if (bVar10) {
					if (pWVar28.ringR == null) goto LAB_027b7890;
					bVar10 = UnityEngine_Renderer.get_enabled(pWVar28.ringR);
					if (bVar10) {
						if (pWVar28.ringR == null) goto LAB_027b7890;
						UnityEngine_Renderer.set_enabled(pWVar28.ringR,false);
					}
				}
				pWVar28.hasState = false;
			}
		LAB_027b6ec8:
			uVar31 = uVar31 + 1;
			if (uVar31 == 2) {
				return;
			}
		} while( true );
	}

	private void Update()
	{
		uint uVar1;
		ushort uVar2;
		ushort uVar3;
		undefined4 uVar4;
		bool bVar5;
		bool bVar6;
		bool bVar7;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		long lVar8;
		UnityEngine_Transform_o *pUVar9;
		long *plVar10;
		undefined8 *puVar11;
		System_Collections_Generic_List_ILaserPanel__o *pSVar12;
		Wardraft_Match_ILaserPanel_o *pWVar13;
		VirtualInvokeData *pVVar14;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		System_Boolean_array *pSVar15;
		UnityEngine_Vector3_StaticFields *pUVar16;
		Wardraft_Audio_SoundSet_o **ppWVar17;
		Wardraft_Match_LaserPointer_Beam_array *pWVar18;
		Wardraft_Match_ILaserPanel_array *pWVar19;
		System_Int32_array *pSVar20;
		Wardraft_Match_ILaserPanel_c *pWVar21;
		ulong uVar22;
		ulong uVar23;
		bool bVar24;
		int *piVar25;
		int iVar26;
		Wardraft_Match_LaserPointer_o *x;
		ulong uVar27;
		UnityEngine_Object_o *x_00;
		int iVar28;
		Wardraft_Interaction_HandGrabber_o *hand;
		Wardraft_Interaction_HandGrabber_array *pWVar29;
		Wardraft_Match_LaserPointer_Beam_o *pWVar30;
		byte bVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		undefined8 uVar35;
		float fVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		ulong uVar39;
		ulong uVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Ray_o UStack_118;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		UnityEngine_Vector2_o UStack_e8;
		UnityEngine_XR_InputDevice_o UStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		undefined1 auStack_b8 [8];
		undefined8 uStack_b0;
		Wardraft_Match_ILaserPanel_o *pWStack_a8;

		uStack_b0 = 0;
		pWStack_a8 = 0x0;
		SStack_d0._current = 0x0;
		auStack_b8 = (undefined1  [8])0x0;
		SStack_d0._list = 0x0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		UStack_e0 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		UStack_e8.x = 0.0;
		UStack_e8.y = 0.0;
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_LaserPointer_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_LaserPointer_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Match_LaserPointer._Shared_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Inequality(x,this);
		if (bVar5) {
			return;
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Interaction_HandGrabber.focusFrozen == false) {
			pSVar12 = this.Panels;
			if (pSVar12 != null) {
				iVar26 = 0;
				do {
					bVar5 = iVar26 < pSVar12._size;
					if (pSVar12._size <= iVar26) goto LAB_027b7a6c;
					method_00 = Method_System_Collections_Generic_List<ILaserPanel>_get_Item__;
					pWVar13 =  System_Collections_Generic_List<object>.get_Item(pSVar12,iVar26,  Method_System_Collections_Generic_List<ILaserPanel>_get_Item__);
					bVar6 = Wardraft_Match_LaserPointer.Usable(this,pWVar13,method_00);
					if (bVar6) goto LAB_027b7a6c;
					pSVar12 = this.Panels;
					iVar26 = iVar26 + 1;
				} while (pSVar12 != null);
			}
		}
		else {
			bVar5 = false;
		LAB_027b7a6c:
			uVar35 = NEON_fmov(0x3e800000,4);
			uVar27 = 0;
			bVar31 = 0;
			do {
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_Interaction_HandGrabber.All;
				if (__this_00 == null) goto LAB_027b8380;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_100,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
				SStack_d0._index = SStack_100._index;
				SStack_d0._version = SStack_100._version;
				SStack_d0._list = SStack_100._list;
				SStack_d0._current = SStack_100._current;
				do {
					do {
						bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
						hand = SStack_d0._current;
						if (!bVar6) {
							hand = 0x0;
							goto LAB_027b7b70;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Inequality(hand,null);
					} while (!bVar6);
				} while ((uVar27 == 0) == (*(int *)((long)hand + 0x20) != 4));
		LAB_027b7b70:
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
				pWVar29 = this.beamHand;
				if (pWVar29 == null) goto LAB_027b8380;
				if (hand == null) {
					bVar6 = true;
				}
				else {
					lVar8 = func_0x02600b70(hand,(((pWVar29.obj).klass)._1).element_class);
					if (lVar8 == 0) {
						uVar35 = func_0x02600cac();
						FUN_02600b5c(uVar35,0);
					}
					bVar6 = false;
				}
				if ((uint)pWVar29.Length <= uVar27) goto LAB_027b84f4;
				pWVar29[uVar27] = hand;
				func_0x026009b8(pWVar29.m_Items + uVar27,hand);
				if (bVar5) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Equality(hand,null);
					if (bVar7) goto LAB_027b7bec;
					if ((bVar6) || (pUVar9 = UnityEngine_Component.get_transform(hand), pUVar9 == null)) goto LAB_027b8380;
					UVar41 = UnityEngine_Transform.get_position(pUVar9);
					pUVar9 = UnityEngine_Component.get_transform(hand);
					if (pUVar9 == null) goto LAB_027b8380;
					UVar42 = UnityEngine_Transform.get_forward(pUVar9);
					fVar32 = UVar42.z;
					fVar36 = UVar42.y;
					fVar34 = UVar42.x;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar33 = SQRT(fVar32 * fVar32 + fVar34 * fVar34 + fVar36 * fVar36);
					if (fVar33 <= 1e-05) {
						pUVar16 = UnityEngine_Vector3_TypeInfo.static_fields;
						UStack_118.m_Direction.x = (pUVar16.zeroVector).x;
						UStack_118.m_Direction.y = (pUVar16.zeroVector).y;
						UStack_118.m_Direction.z = (pUVar16.zeroVector).z;
					}
					else {
						UStack_118.m_Direction.x = fVar34 / fVar33;
						UStack_118.m_Direction.y = fVar36 / fVar33;
						UStack_118.m_Direction.z = fVar32 / fVar33;
					}
					UStack_118.m_Origin.x = UVar41.x;
					UStack_118.m_Origin.y = UVar41.y;
					UStack_118.m_Origin.z = UVar41.z;
					bVar6 = Wardraft_Match_LaserPointer.Cast(this,&UStack_118,&pWStack_a8,(int *)((long)&uStack_b0 + 4), auStack_b8,in_x5);
					uVar23 = uStack_b0;
					pSVar15 = this.beamOn;
					if (pSVar15 == null) goto LAB_027b8380;
					if ((uint)pSVar15.Length <= uVar27) goto LAB_027b84f4;
					pSVar15[uVar27] = true;
					iVar26 = uStack_b0._4_4_;
					Wardraft_Match_LaserPointer.Hover(this,(int)uVar27,pWStack_a8,uStack_b0._4_4_,hand,in_x5);
					fVar34 = hand._RawTriggerValue_k__BackingField;
					if (bVar6) {
						plVar10 = (long *)func_0x02600b70(pWStack_a8,Wardraft_Match_ILaserPanelScroll_TypeInfo);
						if (plVar10 != (long *)0x0) {
							UStack_e0 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(hand.handNode);
							bVar7 = UnityEngine_XR_InputDevice.get_isValid(&UStack_e0);
							fVar36 = 0.0;
							if (bVar7) {
								if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar7 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_e0, (UnityEngine_XR_CommonUsages.primary2DAxis)._name_k__BackingField,&UStack_e8);
								fVar36 = UStack_e8.y;
								if (!bVar7) {
									fVar36 = 0.0;
								}
							}
							uVar39 = (ulong)auStack_b8 & 0xffffffff;
							uVar4 = auStack_b8._4_4_;
							uVar40 = uStack_b0 & 0xffffffff;
							fVar32 = UnityEngine_Time.get_unscaledDeltaTime();
							lVar8 = *plVar10;
							uVar22 = (ulong)*(ushort *)(lVar8 + 0x12e);
							if (uVar22 != 0) {
								piVar25 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
								do {
									if (*(Wardraft_Match_ILaserPanelScroll_c **)(piVar25 + -2) == Wardraft_Match_ILaserPanelScroll_TypeInfo) {
										puVar11 = (undefined8 *)(lVar8 + (long)*piVar25 * 0x10 + 0x138);
										goto LAB_027b7f6c;
									}
									uVar22 = uVar22 - 1;
									piVar25 = piVar25 + 4;
								} while (uVar22 != 0);
							}
							puVar11 = (undefined8 *) func_0x025e35b8(plVar10,Wardraft_Match_ILaserPanelScroll_TypeInfo,0);
		LAB_027b7f6c:
							(*(code *)*puVar11)(uVar39,uVar4,uVar40,fVar36,fVar32,plVar10,uVar27 & 0xffffffff, 0.5 < fVar34,puVar11[1]);
						}
						pSVar15 = this.captured;
						if (pSVar15 == null) goto LAB_027b8380;
						bVar7 = fVar34 < 0.3;
						if ((uint)pSVar15.Length <= uVar27) goto LAB_027b84f4;
						bVar24 = true;
		LAB_027b7fc8:
						pSVar15[uVar27] = bVar24;
					}
					else {
						if (fVar34 < 0.3) {
							pSVar15 = this.captured;
							if (pSVar15 != null) {
								if (uVar27 < (uint)pSVar15.Length) {
									bVar24 = false;
									bVar7 = true;
									goto LAB_027b7fc8;
								}
								goto LAB_027b84f4;
							}
							goto LAB_027b8380;
						}
						bVar7 = false;
					}
					pSVar15 = this.captured;
					if (pSVar15 == null) goto LAB_027b8380;
					if ((uint)pSVar15.Length <= uVar27) goto LAB_027b84f4;
					bVar31 = bVar31 | bVar6;
					hand._TriggerCaptured_k__BackingField = pSVar15[uVar27];
					if (fVar34 <= 0.7) {
		LAB_027b801c:
						if (bVar7) {
							pSVar15 = this.triggerWasDown;
							if (pSVar15 == null) goto LAB_027b8380;
							if ((uint)pSVar15.Length <= uVar27) goto LAB_027b84f4;
							pSVar15[uVar27] = false;
						}
					}
					else {
						pSVar15 = this.triggerWasDown;
						if (pSVar15 == null) goto LAB_027b8380;
						if ((uint)pSVar15.Length <= uVar27) goto LAB_027b84f4;
						if (pSVar15[uVar27] != false) goto LAB_027b801c;
						pSVar15[uVar27] = true;
						if ((-1 < (long)uVar23) && (bVar6)) {
							plVar10 = (long *)func_0x02600b70(pWStack_a8,Wardraft_Match_ILaserPanelExtras_TypeInfo);
							if (plVar10 == (long *)0x0) {
		LAB_027b80ec:
								ppWVar17 = &this.clickSet;
							}
							else {
								lVar8 = *plVar10;
								uVar23 = (ulong)*(ushort *)(lVar8 + 0x12e);
								if (uVar23 != 0) {
									piVar25 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
									do {
										if (*(Wardraft_Match_ILaserPanelExtras_c **)(piVar25 + -2) == Wardraft_Match_ILaserPanelExtras_TypeInfo) {
											puVar11 = (undefined8 *)(lVar8 + (long)(*piVar25 + 2) * 0x10 + 0x138);
											goto LAB_027b80d4;
										}
										uVar23 = uVar23 - 1;
										piVar25 = piVar25 + 4;
									} while (uVar23 != 0);
								}
								puVar11 = (undefined8 *) func_0x025e35b8(plVar10,Wardraft_Match_ILaserPanelExtras_TypeInfo,2);
		LAB_027b80d4:
								uVar23 = (*(code *)*puVar11)(plVar10,iVar26,puVar11[1]);
								ppWVar17 = &this.backSet;
								if ((uVar23 & 1) == 0) goto LAB_027b80ec;
							}
							Wardraft_Audio_SfxPool.Play2D(*ppWVar17,1.0,2);
							pWVar18 = this.beams;
							if (pWVar18 == null) goto LAB_027b8380;
							if ((uint)pWVar18.Length <= uVar27) goto LAB_027b84f4;
							pWVar30 = pWVar18[uVar27];
							fVar34 = UnityEngine_Time.get_unscaledTime();
							if (pWVar30 == null) goto LAB_027b8380;
							pWVar30.clickAt = fVar34;
							pWVar18 = this.beams;
							if (pWVar18 == null) goto LAB_027b8380;
							if ((uint)pWVar18.Length <= uVar27) goto LAB_027b84f4;
							pWVar30 = pWVar18[uVar27];
							if (pWVar30 == null) goto LAB_027b8380;
							uVar37 = (pWVar30.tipVel).x;
							uVar38 = (pWVar30.tipVel).y;
							fVar34 = (pWVar30.tipVel).z;
							pUVar9 = UnityEngine_Component.get_transform(hand);
							if (pUVar9 == null) goto LAB_027b8380;
							UVar41 = UnityEngine_Transform.get_forward(pUVar9);
							pWVar13 = pWStack_a8;
							(pWVar30.tipVel).z = fVar34 + UVar41.z * 0.25;
							(pWVar30.tipVel).x = (float)uVar37 + UVar41.x * (float)uVar35;
							(pWVar30.tipVel).y = (float)uVar38 + UVar41.y * (float)((ulong)uVar35 >> 0x20);
							if (pWStack_a8 == null) goto LAB_027b8380;
							pWVar21 = pWStack_a8.klass;
							uVar2._0_1_ = (pWVar21._2).rank;
							uVar2._1_1_ = (pWVar21._2).minimumAlignment;
							uVar23 = (ulong)uVar2;
							if (uVar23 != 0) {
								piVar25 = &((pWVar21._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == Wardraft_Match_ILaserPanel_TypeInfo) {
										pVVar14 = pWVar21.vtable + (*piVar25 + 3);
										goto LAB_027b81f4;
									}
									uVar23 = uVar23 - 1;
									piVar25 = piVar25 + 4;
								} while (uVar23 != 0);
							}
							pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWStack_a8,Wardraft_Match_ILaserPanel_TypeInfo,3);
		LAB_027b81f4:
							(*pVVar14.methodPtr)(pWVar13,iVar26,pVVar14.method);
							Wardraft_Interaction_HandGrabber.Haptic(hand,0.45,0.035);
						}
					}
				}
				else {
		LAB_027b7bec:
					pSVar15 = this.beamOn;
					if (pSVar15 == null) goto LAB_027b8380;
					if ((uint)pSVar15.Length <= uVar27) goto LAB_027b84f4;
					pSVar15[uVar27] = false;
					pSVar15 = this.triggerWasDown;
					if (pSVar15 == null) goto LAB_027b8380;
					if ((uint)pSVar15.Length <= uVar27) goto LAB_027b84f4;
					pSVar15[uVar27] = false;
					Wardraft_Match_LaserPointer.Hover(this,(int)uVar27,0x0,-1,hand,in_x5);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(hand,null);
					if (bVar7) {
						pSVar15 = this.captured;
						if (pSVar15 == null) goto LAB_027b8380;
						if ((uint)pSVar15.Length <= uVar27) goto LAB_027b84f4;
						if (pSVar15[uVar27] != false) {
							if (bVar6) goto LAB_027b8380;
							if (hand._RawTriggerValue_k__BackingField < 0.3) {
								pSVar15[uVar27] = false;
							}
						}
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(hand,null);
					if (bVar7) {
						pSVar15 = this.captured;
						if (pSVar15 == null) goto LAB_027b8380;
						if ((uint)pSVar15.Length <= uVar27) goto LAB_027b84f4;
						if (bVar6) goto LAB_027b8380;
						hand._TriggerCaptured_k__BackingField = pSVar15[uVar27];
					}
				}
				uVar27 = uVar27 + 1;
			} while (uVar27 != 2);
			pSVar12 = this.Panels;
			if (pSVar12 != null) {
				iVar26 = 0;
				do {
					if (pSVar12._size <= iVar26) {
						x_00 = this.hum;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Inequality(x_00,null);
						if (!bVar5) {
							return;
						}
						fVar36 = this.humLevel;
						fVar34 = 1.0;
						if (bVar31 == 0) {
							fVar34 = 0.0;
						}
						fVar33 = UnityEngine_Time.get_unscaledDeltaTime();
						fVar32 = fVar33 * 4.0;
						if (fVar34 - fVar36 < 0.0) {
							fVar32 = -(fVar33 * 4.0);
						}
						fVar32 = fVar36 + fVar32;
						if (ABS(fVar34 - fVar36) <= fVar33 * 4.0) {
							fVar32 = fVar34;
						}
						this.humLevel = fVar32;
						if (this.hum == null) break;
						UnityEngine_AudioSource.set_volume(this.hum,fVar32 * 0.05);
						fVar34 = this.humLevel;
						if (0.0 < fVar34) {
							if (this.hum == null) break;
							bVar5 = UnityEngine_AudioSource.get_isPlaying(this.hum);
							if (!bVar5) {
								if (this.hum != null) {
									UnityEngine_AudioSource.Play(this.hum);
									return;
								}
								break;
							}
							fVar34 = this.humLevel;
						}
						if (0.0 < fVar34) {
							return;
						}
						if (this.hum != null) {
							bVar5 = UnityEngine_AudioSource.get_isPlaying(this.hum);
							if (!bVar5) {
								return;
							}
							if (this.hum != null) {
								UnityEngine_AudioSource.Stop(this.hum);
								return;
							}
						}
						break;
					}
					pWVar13 =  System_Collections_Generic_List<object>.get_Item(pSVar12,iVar26,  Method_System_Collections_Generic_List<ILaserPanel>_get_Item__);
					if (pWVar13 != null) {
						pWVar19 = this.lastPanel;
						if (pWVar19 == null) break;
						uVar1 = (uint)pWVar19.Length;
						if (uVar1 == 0) {
		LAB_027b84f4:
							ThrowIndexOutOfRangeException();
						}
						if (pWVar19[0] == pWVar13) {
							pSVar20 = this.lastHover;
							if (pSVar20 == null) break;
							if ((int)pSVar20.Length == 0) goto LAB_027b84f4;
							iVar28 = pSVar20[0];
							if (iVar28 < 0) goto LAB_027b82cc;
						}
						else {
							iVar28 = -1;
		LAB_027b82cc:
							if (uVar1 < 2) goto LAB_027b84f4;
							if (pWVar19[1] == pWVar13) {
								pSVar20 = this.lastHover;
								if (pSVar20 == null) break;
								if ((uint)pSVar20.Length < 2) goto LAB_027b84f4;
								iVar28 = pSVar20[1];
							}
						}
						pWVar21 = pWVar13.klass;
						uVar3._0_1_ = (pWVar21._2).rank;
						uVar3._1_1_ = (pWVar21._2).minimumAlignment;
						uVar27 = (ulong)uVar3;
						if (uVar27 != 0) {
							piVar25 = &((pWVar21._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == Wardraft_Match_ILaserPanel_TypeInfo) {
									pVVar14 = pWVar21.vtable + (*piVar25 + 2);
									goto LAB_027b8364;
								}
								uVar27 = uVar27 - 1;
								piVar25 = piVar25 + 4;
							} while (uVar27 != 0);
						}
						pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Match_ILaserPanel_TypeInfo,2);
		LAB_027b8364:
						(*pVVar14.methodPtr)(pWVar13,iVar28,pVVar14.method);
					}
					pSVar12 = this.Panels;
					iVar26 = iVar26 + 1;
				} while (pSVar12 != null);
			}
		}
		LAB_027b8380:
		ThrowNullReferenceException();
	}

	private void Hover(int i, ILaserPanel panel, int button, HandGrabber hand)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		long lVar4;
		Wardraft_Match_ILaserPanel_o **ppWVar5;
		undefined8 uVar6;
		System_Int32_array *pSVar7;
		Wardraft_Match_ILaserPanel_array *pWVar8;

		if (-1 < button) {
			pSVar7 = this.lastHover;
			if (pSVar7 == null) goto LAB_027b86ac;
			if ((uint)pSVar7.Length <= (uint)i) goto LAB_027b86b0;
			if (pSVar7[i] == button) {
				pWVar8 = this.lastPanel;
				if (pWVar8 == null) goto LAB_027b86ac;
				if ((uint)pWVar8.Length <= (uint)i) goto LAB_027b86b0;
				if (pWVar8[i] == panel) goto LAB_027b8638;
			}
			Wardraft_Audio_SfxPool.Play2D(this.hoverSet,1.0,2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(hand,null);
			if (bVar3) {
				if (hand == null) goto LAB_027b86ac;
				Wardraft_Interaction_HandGrabber.Haptic(hand,0.12,0.012);
			}
		}
		LAB_027b8638:
		pSVar7 = this.lastHover;
		if (pSVar7 != null) {
			if ((uint)i < (uint)pSVar7.Length) {
				pSVar7[i] = button;
				pWVar8 = this.lastPanel;
				if (button < 0) {
					panel = 0x0;
				}
				if (pWVar8 == null) goto LAB_027b86ac;
				if ((uint)i < (uint)pWVar8.Length) {
					ppWVar5 = pWVar8.m_Items + i;
					*ppWVar5 = panel;
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar2 = '\x01';
							bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar3) {
								*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
								cVar2 = ExclusiveMonitorsStatus();
							}
						} while (cVar2 != '\0');
					}
					return;
				}
			}
		LAB_027b86b0:
			ThrowIndexOutOfRangeException();
		}
		LAB_027b86ac:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		int iVar1;
		System_Collections_Generic_List_ILaserPanel__o *__this_00;
		Wardraft_Match_LaserPointer_Beam_array *pWVar2;
		Wardraft_Match_LaserPointer_Beam_o *pWVar3;
		System_Boolean_array *pSVar4;
		System_Int32_array *pSVar5;
		Wardraft_Match_ILaserPanel_array *pWVar6;
		Wardraft_Interaction_HandGrabber_array *pWVar7;
		MethodInfo *extraout_x1;
		undefined1 auVar8 [16];

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ILaserPanel>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<ILaserPanel>__ctor__);
		this.Panels = __this_00;
		func_0x026009b8(&this.Panels,__this_00);
		pWVar2 =  func_0x02600adc(Wardraft_Match_LaserPointer_Beam___TypeInfo,2);
		auVar8 = func_0x02600c80(Wardraft_Match_LaserPointer_Beam_TypeInfo);
		pWVar3 = auVar8._0_8_;
		Wardraft_Match_LaserPointer_Beam.ctor(pWVar3,auVar8._8_8_);
		if (pWVar2 != null) {
			if ((int)pWVar2.Length != 0) {
				pWVar2[0] = pWVar3;
				func_0x026009b8(pWVar2.m_Items,pWVar3);
				auVar8 = func_0x02600c80(Wardraft_Match_LaserPointer_Beam_TypeInfo);
				pWVar3 = auVar8._0_8_;
				Wardraft_Match_LaserPointer_Beam.ctor(pWVar3,auVar8._8_8_);
				if (1 < (uint)pWVar2.Length) {
					pWVar2[1] = pWVar3;
					func_0x026009b8(pWVar2.m_Items + 1,pWVar3);
					this.beams = pWVar2;
					func_0x026009b8(&this.beams,pWVar2);
					pSVar4 = func_0x02600adc(bool___TypeInfo,2);
					this.triggerWasDown = pSVar4;
					func_0x026009b8();
					pSVar4 = func_0x02600adc(bool___TypeInfo,2);
					this.captured = pSVar4;
					func_0x026009b8();
					pSVar5 = func_0x02600adc(int___TypeInfo,2);
					if (pSVar5 == null) goto LAB_027b8914;
					iVar1 = (int)pSVar5.Length;
					if ((iVar1 != 0) && (pSVar5[0] = -1, iVar1 != 1)) {
						pSVar5[1] = -1;
						this.lastHover = pSVar5;
						func_0x026009b8();
						pWVar6 =  func_0x02600adc(Wardraft_Match_ILaserPanel___TypeInfo,2);
						this.lastPanel = pWVar6;
						func_0x026009b8();
						pSVar4 = func_0x02600adc(bool___TypeInfo,2);
						this.beamOn = pSVar4;
						func_0x026009b8();
						pWVar7 =  func_0x02600adc(Wardraft_Interaction_HandGrabber___TypeInfo,2);
						this.beamHand = pWVar7;
						func_0x026009b8();
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						return;
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_027b8914:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		int iVar1;
		Wardraft_Match_LaserPointer_StaticFields *pWVar2;

		pWVar2 = Wardraft_Match_LaserPointer_TypeInfo.static_fields;
		(pWVar2.BeamColor).b = 1.0;
		(pWVar2.BeamColor).a = 1.0;
		(pWVar2.BeamColor).r = 0.7;
		(pWVar2.BeamColor).g = 0.93;
		iVar1 = UnityEngine_Shader.PropertyToID("_Color");
		Wardraft_Match_LaserPointer.ColorId = iVar1;
		return;
	}
}

