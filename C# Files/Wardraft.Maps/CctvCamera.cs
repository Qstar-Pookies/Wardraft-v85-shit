// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class CctvCamera : MonoBehaviour // TypeDefIndex: 570
{
	// Fields
	[Tooltip("0..3 = CAM 1..4 (the same on every machine).")]
	public int id; // 0x20
	[Tooltip("The feed camera's eye (forward = where it looks).")]
	public Transform view; // 0x28
	[Tooltip("Yaw pivot of the head (pans on pole cameras).")]
	public Transform pan; // 0x30
	[Tooltip("Intact head parts (hidden + colliders off while broken).")]
	public GameObject[] intact; // 0x38
	[Tooltip("The broken model (inactive while working).")]
	public GameObject broken; // 0x40
	[Tooltip("Hinge of the hanging front half (child of the broken model).")]
	public Transform hinge; // 0x48
	[Tooltip("The front half (housing + hood + shattered lens) under the hinge.")]
	public Transform frontHalf; // 0x50
	[Tooltip("The cable between the halves (hidden when the front half falls off).")]
	public GameObject cable; // 0x58
	[Tooltip("Where sparks / smoke come out (the open housing).")]
	public Transform sparkPoint; // 0x60
	public ParticleSystem smoke; // 0x68
	public Renderer led; // 0x70
	public Renderer ledGlow; // 0x78
	[Tooltip("Pan: half the sweep (deg; 0 = fixed camera), the full back-and-forth period (s), its phase (0..1).")]
	public float panAmplitude; // 0x80
	[Tooltip("Pan: half the sweep (deg; 0 = fixed camera), the full back-and-forth period (s), its phase (0..1).")]
	public float panPeriod; // 0x84
	[Tooltip("Pan: half the sweep (deg; 0 = fixed camera), the full back-and-forth period (s), its phase (0..1).")]
	public float panPhase; // 0x88
	[CompilerGenerated]
	private bool <Broken>k__BackingField; // 0x8C
	[CompilerGenerated]
	private int <BrokenAtMs>k__BackingField; // 0x90
	[CompilerGenerated]
	private int <Seed>k__BackingField; // 0x94
	[CompilerGenerated]
	private Vector3 <HitDir>k__BackingField; // 0x98
	[CompilerGenerated]
	private int <Breaks>k__BackingField; // 0xA4
	[CompilerGenerated]
	private int <Repairs>k__BackingField; // 0xA8
	[CompilerGenerated]
	private bool <FrontFell>k__BackingField; // 0xAC
	[CompilerGenerated]
	private int <SparkBursts>k__BackingField; // 0xB0
	[CompilerGenerated]
	private float <PanYaw>k__BackingField; // 0xB4
	private Quaternion panBase; // 0xB8
	private Vector3 frontLp; // 0xC8
	private Quaternion frontLr; // 0xD4
	private Transform frontParent; // 0xE8
	private Collider[] intactCols; // 0xF0
	private bool init; // 0xF8
	private float swingT; // 0xFC
	private float swingTarget; // 0x100
	private float swingAmp; // 0x104
	private float swingDir; // 0x108
	private bool swinging; // 0x10C
	private bool falling; // 0x10D
	private Vector3 fallV; // 0x110
	private Vector3 fallW; // 0x11C
	private float fallT; // 0x128
	private AudioSource sizzle; // 0x130
	private float sizzleUntil; // 0x138
	private float nextSpark; // 0x13C

	// Properties
	public Transform[] detach { get; }
	public bool Broken { get; set; }
	public int BrokenAtMs { get; set; }
	public int Seed { get; set; }
	public Vector3 HitDir { get; set; }
	public int Breaks { get; set; }
	public int Repairs { get; set; }
	public bool FrontFell { get; set; }
	public int SparkBursts { get; set; }
	public float PanYaw { get; set; }
	public string Label { get; }
	private Vector3 SparkAt { get; }

	// Methods

	public Transform[] get_detach()
	{
		long lVar1;
		char cVar2;
		Il2CppClass *pIVar3;
		bool bVar4;
		ulong uVar5;
		UnityEngine_Transform_array *pUVar6;
		MethodInfo *extraout_x1;
		ulonglong uVar7;
		Il2CppClass *pIVar8;
		Wardraft_Maps_CctvCamera_o *unaff_x19;
		UnityEngine_Transform_o *unaff_x20;
		UnityEngine_Transform_o *x;
		Il2CppClass **unaff_x21;
		long lVar9;
		undefined8 unaff_x22;
		undefined8 unaff_x30;

		x = this.frontHalf;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		pIVar3 = UnityEngine_Transform___TypeInfo;
		if (bVar4) {
			uVar7 = 2;
			unaff_x30 = 0x2820d14;
			register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffe0;
			unaff_x19 = this;
			unaff_x20 = x;
			unaff_x21 = &UnityEngine_Transform___TypeInfo;
		}
		else {
			uVar7 = 0;
		}
		*(undefined8 *)((long)register0x00000008 + -0x30) = unaff_x30;
		*(undefined8 *)((long)register0x00000008 + -0x20) = unaff_x22;
		*(Il2CppClass ***)((long)register0x00000008 + -0x18) = unaff_x21;
		*(UnityEngine_Transform_o **)((long)register0x00000008 + -0x10) = unaff_x20;
		*(Wardraft_Maps_CctvCamera_o **)((long)register0x00000008 + -8) = unaff_x19;
		func_0x02617288();
		uVar5 = func_0x0569a350(pIVar3);
		lVar9 = (uVar5 & 0xffffffff) * uVar7;
		lVar1 = lVar9 + 0x20;
		if (((byte)(pIVar3._2).field_0x6d >> 5 & 1) == 0) {
			pUVar6 = func_0x02639854();
			(pUVar6.obj).klass = pIVar3;
			(pUVar6.obj).monitor = (void *)0x0;
			do {
				cVar2 = '\x01';
				bVar4 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
				if (bVar4) {
					cVar2 = ExclusiveMonitorsStatus();
					_DAT_05e1f438 = _DAT_05e1f438 + 1;
				}
			} while (cVar2 != '\0');
			pUVar6.bounds = (Il2CppArrayBounds *)0x0;
			func_0x05699bf0(&pUVar6.bounds,0,lVar9 + 0x10);
		}
		else {
			pIVar8 = (pIVar3._1).element_class;
			if (((int)(pIVar8._1).byval_arg.bits < 0) && (((ulong)(pIVar8._1).gc_desc & 3) == 1)) {
				pUVar6 = func_0x0263fc3c(lVar1,pIVar3);
			}
			else if ((pIVar3._1).gc_desc == (void *)0x0) {
				pUVar6 = func_0x0263962c(lVar1);
				(pUVar6.obj).klass = pIVar3;
				do {
					cVar2 = '\x01';
					bVar4 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
					if (bVar4) {
						cVar2 = ExclusiveMonitorsStatus();
						_DAT_05e1f438 = _DAT_05e1f438 + 1;
					}
				} while (cVar2 != '\0');
			}
			else {
				pUVar6 = func_0x02634498(lVar1,pIVar3);
				do {
					cVar2 = '\x01';
					bVar4 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
					if (bVar4) {
						cVar2 = ExclusiveMonitorsStatus();
						_DAT_05e1f438 = _DAT_05e1f438 + 1;
					}
				} while (cVar2 != '\0');
			}
		}
		pUVar6.Length = uVar7;
		if (DAT_05e1ea38 < '\0') {
			func_0x025a0c78(pUVar6,pIVar3);
		}
		return pUVar6;
	}

	[CompilerGenerated]
	public bool get_Broken()
	{
		return this._Broken_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Broken(bool value)
	{
		this._Broken_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_BrokenAtMs()
	{
		return this._BrokenAtMs_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BrokenAtMs(int value)
	{
		this._BrokenAtMs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Seed()
	{
		return this._Seed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Seed(int value)
	{
		this._Seed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Vector3 get_HitDir()
	{
		return this._HitDir_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HitDir(Vector3 value)
	{
		(this._HitDir_k__BackingField).x = value.x;
		(this._HitDir_k__BackingField).y = value.y;
		(this._HitDir_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public int get_Breaks()
	{
		return this._Breaks_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Breaks(int value)
	{
		this._Breaks_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Repairs()
	{
		return this._Repairs_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Repairs(int value)
	{
		this._Repairs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_FrontFell()
	{
		return this._FrontFell_k__BackingField;
	}

	[CompilerGenerated]
	private void set_FrontFell(bool value)
	{
		this._FrontFell_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_SparkBursts()
	{
		return this._SparkBursts_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SparkBursts(int value)
	{
		this._SparkBursts_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_PanYaw()
	{
		return this._PanYaw_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PanYaw(float value)
	{
		this._PanYaw_k__BackingField = value;
		return;
	}

	public string get_Label()
	{
		System_String_o *pSVar1;
		int iStack_24;

		iStack_24 = this.id + 1;
		pSVar1 = System_Int32.ToString((int)&iStack_24);
		pSVar1 = System_String.Concat("CAM ",pSVar1);
		return pSVar1;
	}

	private void Awake()
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *__this_00;
		System_Object_array *collection;
		UnityEngine_Collider_array *pUVar3;
		UnityEngine_GameObject_o *pUVar4;
		MethodInfo *extraout_x1;
		ulong uVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_GameObject_array *pUVar8;
		ulong uVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Quaternion_o UVar11;

		if (this.init != false) {
			return;
		}
		this.init = true;
		pUVar6 = this.pan;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			if (this.pan == null) goto LAB_02821170;
			UVar11 = UnityEngine_Transform.get_localRotation(this.pan);
			(this.panBase).x = UVar11.x;
			(this.panBase).y = UVar11.y;
			(this.panBase).z = UVar11.z;
			(this.panBase).w = UVar11.w;
		}
		pUVar6 = this.frontHalf;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			if (this.frontHalf == null) goto LAB_02821170;
			pUVar6 = UnityEngine_Transform.get_parent(this.frontHalf);
			this.frontParent = pUVar6;
			func_0x026009b8(&this.frontParent,pUVar6);
			if (this.frontHalf == null) goto LAB_02821170;
			UVar10 = UnityEngine_Transform.get_localPosition(this.frontHalf);
			pUVar6 = this.frontHalf;
			(this.frontLp).x = UVar10.x;
			(this.frontLp).y = UVar10.y;
			(this.frontLp).z = UVar10.z;
			if (pUVar6 == null) goto LAB_02821170;
			UVar11 = UnityEngine_Transform.get_localRotation(pUVar6);
			(this.frontLr).x = UVar11.x;
			(this.frontLr).y = UVar11.y;
			(this.frontLr).z = UVar11.z;
			(this.frontLr).w = UVar11.w;
		}
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<Collider>__ctor__);
		pUVar8 = this.intact;
		if (pUVar8 != null) {
			if (0 < (int)pUVar8.Length) {
				uVar9 = 0;
				uVar5 = pUVar8.Length & 0xffffffff;
				do {
					pUVar7 = pUVar8[uVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
					if (bVar2) {
						if ((pUVar7 == null) || (collection = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), __this_00 == null)) goto LAB_02821170;
						System_Collections_Generic_List<object>.AddRange(__this_00,collection,  Method_System_Collections_Generic_List<Collider>_AddRange__);
					}
					uVar1 = (uint)pUVar8.Length;
					uVar5 = (ulong)uVar1;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar1);
			}
			if (__this_00 != null) {
				pUVar3 =  System_Collections_Generic_List<object>.ToArray(__this_00,  Method_System_Collections_Generic_List<Collider>_ToArray__);
				this.intactCols = pUVar3;
				func_0x026009b8(&this.intactCols,pUVar3);
				pUVar7 = this.broken;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (!bVar2) {
					return;
				}
				pUVar4 = this.broken;
				if (pUVar4 != null) {
					if (pcRam0000000005e1ae08 == (code *)0x0) {
						pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
					}
					(*pcRam0000000005e1ae08)(pUVar4,0);
					return;
				}
			}
		}
		LAB_02821170:
		ThrowNullReferenceException();
	}

	private void Init()
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *__this_00;
		System_Object_array *collection;
		UnityEngine_Collider_array *pUVar3;
		UnityEngine_GameObject_o *pUVar4;
		MethodInfo *extraout_x1;
		ulong uVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_GameObject_array *pUVar8;
		ulong uVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Quaternion_o UVar11;

		if (this.init != false) {
			return;
		}
		this.init = true;
		pUVar6 = this.pan;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			if (this.pan == null) goto LAB_02821170;
			UVar11 = UnityEngine_Transform.get_localRotation(this.pan);
			(this.panBase).x = UVar11.x;
			(this.panBase).y = UVar11.y;
			(this.panBase).z = UVar11.z;
			(this.panBase).w = UVar11.w;
		}
		pUVar6 = this.frontHalf;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			if (this.frontHalf == null) goto LAB_02821170;
			pUVar6 = UnityEngine_Transform.get_parent(this.frontHalf);
			this.frontParent = pUVar6;
			func_0x026009b8(&this.frontParent,pUVar6);
			if (this.frontHalf == null) goto LAB_02821170;
			UVar10 = UnityEngine_Transform.get_localPosition(this.frontHalf);
			pUVar6 = this.frontHalf;
			(this.frontLp).x = UVar10.x;
			(this.frontLp).y = UVar10.y;
			(this.frontLp).z = UVar10.z;
			if (pUVar6 == null) goto LAB_02821170;
			UVar11 = UnityEngine_Transform.get_localRotation(pUVar6);
			(this.frontLr).x = UVar11.x;
			(this.frontLr).y = UVar11.y;
			(this.frontLr).z = UVar11.z;
			(this.frontLr).w = UVar11.w;
		}
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<Collider>__ctor__);
		pUVar8 = this.intact;
		if (pUVar8 != null) {
			if (0 < (int)pUVar8.Length) {
				uVar9 = 0;
				uVar5 = pUVar8.Length & 0xffffffff;
				do {
					pUVar7 = pUVar8[uVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
					if (bVar2) {
						if ((pUVar7 == null) || (collection = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), __this_00 == null)) goto LAB_02821170;
						System_Collections_Generic_List<object>.AddRange(__this_00,collection,  Method_System_Collections_Generic_List<Collider>_AddRange__);
					}
					uVar1 = (uint)pUVar8.Length;
					uVar5 = (ulong)uVar1;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar1);
			}
			if (__this_00 != null) {
				pUVar3 =  System_Collections_Generic_List<object>.ToArray(__this_00,  Method_System_Collections_Generic_List<Collider>_ToArray__);
				this.intactCols = pUVar3;
				func_0x026009b8(&this.intactCols,pUVar3);
				pUVar7 = this.broken;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (!bVar2) {
					return;
				}
				pUVar4 = this.broken;
				if (pUVar4 != null) {
					if (pcRam0000000005e1ae08 == (code *)0x0) {
						pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
					}
					(*pcRam0000000005e1ae08)(pUVar4,0);
					return;
				}
			}
		}
		LAB_02821170:
		ThrowNullReferenceException();
	}

	public float PanAt(double seconds)
	{
		float fVar1;
		double dVar2;
		float fVar3;

		fVar3 = this.panAmplitude;
		fVar1 = 0.0;
		if ((0.0 < fVar3) && (fVar1 = 0.0, 0.1 < this.panPeriod)) {
			dVar2 = (double)FUN_05699bd0(seconds / (double)this.panPeriod + (double)this.panPhase, 0x3ff0000000000000);
			fVar1 = (float)func_0x05699af0((float)dVar2 * 3.1415927 + (float)dVar2 * 3.1415927);
			fVar1 = fVar3 * fVar1;
		}
		return fVar1;
	}

	internal void AdoptBreakTime(int atMs)
	{
		if (this._Broken_k__BackingField != false) {
			this._BrokenAtMs_k__BackingField = atMs;
		}
		return;
	}

	internal void SetBroken(bool isBroken, int atMs, int seed, Vector3 hitDir, bool live)
	{
		uint uVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		int iVar4;
		MethodInfo *method_00;
		Wardraft_Maps_CctvSettings_o *s;
		System_Random_o *__this_00;
		UnityEngine_ParticleSystem_o *__this_01;
		System_Object_array *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *pMVar6;
		ulong uVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Transform_o *__this_02;
		uint uVar9;
		UnityEngine_Object_o *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_GameObject_array *pUVar12;
		UnityEngine_Collider_array *pUVar13;
		ulong uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		double dVar18;
		double dVar19;
		double dVar20;
		float fVar23;
		float fVar24;
		float fVar25;
		undefined8 uVar26;
		float fVar27;
		float fVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Quaternion_o UVar33;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_78;
		float fVar21;
		float fVar22;

		fVar23 = hitDir.z;
		fVar17 = hitDir.y;
		fVar16 = hitDir.x;
		pMVar6 = (ulong)isBroken;
		UStack_78.m_ParticleSystem = 0x0;
		Wardraft_Maps_CctvCamera.Init(this,pMVar6);
		if ((this._Broken_k__BackingField != false) == isBroken) {
			if (!isBroken) {
				return;
			}
			if (this._BrokenAtMs_k__BackingField == atMs) {
				return;
			}
		}
		this._BrokenAtMs_k__BackingField = atMs;
		this._Seed_k__BackingField = seed;
		this._Broken_k__BackingField = isBroken;
		(this._HitDir_k__BackingField).x = fVar16;
		(this._HitDir_k__BackingField).y = fVar17;
		(this._HitDir_k__BackingField).z = fVar23;
		s = Wardraft_Maps_CctvSettings.get_Active(method_00);
		if (!isBroken) {
			this.swinging = false;
			this.falling = false;
			this._Repairs_k__BackingField = this._Repairs_k__BackingField + 1;
			Wardraft_Maps_CctvCamera.ResetFront(this,method_01);
			pUVar10 = this.broken;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
			if (bVar3) {
				if (this.broken == null) goto LAB_02821cf8;
				UnityEngine_GameObject.SetActive(this.broken,false);
			}
			pUVar12 = this.intact;
			if (pUVar12 != null) {
				if (0 < (int)pUVar12.Length) {
					uVar14 = 0;
					uVar7 = pUVar12.Length & 0xffffffff;
					do {
						if (uVar7 <= uVar14) goto LAB_02821cf4;
						pUVar10 = pUVar12[uVar14];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar3) {
							if (pUVar10 == null) goto LAB_02821cf8;
							UnityEngine_GameObject.SetActive(pUVar10,true);
						}
						uVar1 = (uint)pUVar12.Length;
						uVar7 = (ulong)uVar1;
						uVar14 = uVar14 + 1;
					} while ((long)uVar14 < (long)(int)uVar1);
				}
				pUVar13 = this.intactCols;
				if (pUVar13 != null) {
					if (0 < (int)pUVar13.Length) {
						uVar14 = 0;
						uVar7 = pUVar13.Length & 0xffffffff;
						do {
							if (uVar7 <= uVar14) goto LAB_02821cf4;
							pUVar10 = pUVar13[uVar14];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
							if (bVar3) {
								if (pUVar10 == null) goto LAB_02821cf8;
								UnityEngine_Collider.set_enabled(pUVar10,true);
							}
							uVar1 = (uint)pUVar13.Length;
							uVar7 = (ulong)uVar1;
							uVar14 = uVar14 + 1;
						} while ((long)uVar14 < (long)(int)uVar1);
					}
					pUVar10 = this.smoke;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if (bVar3) {
						if (this.smoke == null) goto LAB_02821cf8;
						UnityEngine_ParticleSystem.Stop(this.smoke,true,1);
					}
					pUVar10 = this.sizzle;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if (bVar3) {
						if (this.sizzle == null) goto LAB_02821cf8;
						UnityEngine_AudioSource.Stop(this.sizzle);
					}
					this.sizzleUntil = 0.0;
					return;
				}
			}
			goto LAB_02821cf8;
		}
		this._Breaks_k__BackingField = this._Breaks_k__BackingField + 1;
		pUVar11 = this.pan;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if ((bVar3) && (fVar24 = this.panAmplitude, 0.0 < fVar24)) {
			fVar15 = 0.0;
			if ((0.0 < fVar24) && (fVar15 = 0.0, 0.1 < this.panPeriod)) {
				dVar18 = (double)FUN_05699bd0(((double)atMs / 1000.0) / (double)this.panPeriod + (double)this.panPhase,0x3ff0000000000000);
				fVar15 = (float)func_0x05699af0((float)dVar18 * 3.1415927 + (float)dVar18 * 3.1415927);
				fVar15 = fVar24 * fVar15;
			}
			pUVar11 = this.pan;
			fVar25 = (this.panBase).x;
			fVar28 = (this.panBase).y;
			fVar27 = (this.panBase).z;
			fVar31 = (this.panBase).w;
			this._PanYaw_k__BackingField = fVar15;
			auVar2._4_8_ = 0;
			auVar2._0_4_ = fVar15 * 0.017453292;
			UVar33 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
			fVar22 = UVar33.w;
			fVar21 = UVar33.z;
			fVar15 = UVar33.y;
			fVar24 = UVar33.x;
			if (pUVar11 == null) goto LAB_02821cf8;
			UVar33.w = ((fVar31 * fVar22 - fVar25 * fVar24) - fVar28 * fVar15) - fVar27 * fVar21;
			UVar33.z = (fVar25 * fVar15 + fVar31 * fVar21 + fVar27 * fVar22) - fVar28 * fVar24;
			UVar33.y = (fVar27 * fVar24 + fVar31 * fVar15 + fVar28 * fVar22) - fVar25 * fVar21;
			UVar33.x = (fVar28 * fVar21 + fVar31 * fVar24 + fVar25 * fVar22) - fVar27 * fVar15;
			UnityEngine_Transform.set_localRotation(pUVar11,UVar33);
		}
		pUVar12 = this.intact;
		if (pUVar12 == null) goto LAB_02821cf8;
		if (0 < (int)pUVar12.Length) {
			uVar14 = 0;
			uVar7 = pUVar12.Length & 0xffffffff;
			do {
				if (uVar7 <= uVar14) goto LAB_02821cf4;
				pUVar10 = pUVar12[uVar14];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
				if (bVar3) {
					if (pUVar10 == null) goto LAB_02821cf8;
					UnityEngine_GameObject.SetActive(pUVar10,false);
				}
				uVar1 = (uint)pUVar12.Length;
				uVar7 = (ulong)uVar1;
				uVar14 = uVar14 + 1;
			} while ((long)uVar14 < (long)(int)uVar1);
		}
		pUVar13 = this.intactCols;
		if (pUVar13 == null) goto LAB_02821cf8;
		if (0 < (int)pUVar13.Length) {
			uVar14 = 0;
			uVar7 = pUVar13.Length & 0xffffffff;
			do {
				if (uVar7 <= uVar14) goto LAB_02821cf4;
				pUVar10 = pUVar13[uVar14];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
				if (bVar3) {
					if (pUVar10 == null) goto LAB_02821cf8;
					UnityEngine_Collider.set_enabled(pUVar10,false);
				}
				uVar1 = (uint)pUVar13.Length;
				uVar7 = (ulong)uVar1;
				uVar14 = uVar14 + 1;
			} while ((long)uVar14 < (long)(int)uVar1);
		}
		pUVar10 = this.broken;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar3) {
			if (this.broken == null) goto LAB_02821cf8;
			UnityEngine_GameObject.SetActive(this.broken,true);
		}
		pUVar10 = this.led;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar3) {
			if (this.led == null) goto LAB_02821cf8;
			UnityEngine_Renderer.set_enabled(this.led,false);
		}
		pUVar10 = this.ledGlow;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar3) {
			if (this.ledGlow == null) goto LAB_02821cf8;
			UnityEngine_Renderer.set_enabled(this.ledGlow,false);
		}
		__this_00 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_00,seed);
		if (__this_00 == null) goto LAB_02821cf8;
		iVar4 = (*(__this_00.klass.vtable)._7_Next.methodPtr) (__this_00,3,(__this_00.klass.vtable)._7_Next.method);
		this._FrontFell_k__BackingField = iVar4 == 0;
		dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		fVar24 = -1.0;
		if (0.5 <= dVar18) {
			fVar24 = 1.0;
		}
		this.swingDir = fVar24;
		dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		this.swingTarget = (float)dVar18 * 18.0 + 96.0;
		dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		this.swingAmp = (float)dVar18 * 20.0 + 35.0;
		Wardraft_Maps_CctvCamera.ResetFront(this,method_02);
		pUVar10 = this.cable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		pMVar6 = extraout_x1_00;
		if (bVar3) {
			if (this.cable == null) goto LAB_02821cf8;
			UnityEngine_GameObject.SetActive(this.cable,this._FrontFell_k__BackingField == false);
			pMVar6 = extraout_x1_01;
		}
		if (this._FrontFell_k__BackingField == false) {
		LAB_02821964:
			fVar16 = 0.0;
			this.swingT = 0.0;
			this.swinging = live;
			if (!live) {
				fVar16 = this.swingTarget;
			}
			Wardraft_Maps_CctvCamera.SetHinge(this,fVar16,pMVar6);
		}
		else {
			pUVar11 = this.frontHalf;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
			pMVar6 = extraout_x1_02;
			if (!bVar3) goto LAB_02821964;
			fVar24 = fVar23 * fVar23 + fVar16 * fVar16 + fVar17 * fVar17;
			if (fVar24 <= 0.0001) {
				pUVar11 = UnityEngine_Component.get_transform(this);
				if (pUVar11 == null) goto LAB_02821cf8;
				UVar32 = UnityEngine_Transform.get_forward(pUVar11);
				fVar23 = -UVar32.z;
				uVar26 = CONCAT44(-UVar32.y,-UVar32.x);
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar24 = SQRT(fVar24);
				if (fVar24 <= 1e-05) {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar26._0_4_ = (pUVar8.zeroVector).x;
					uVar26._4_4_ = (pUVar8.zeroVector).y;
					fVar23 = (pUVar8.zeroVector).z;
				}
				else {
					fVar23 = fVar23 / fVar24;
					uVar26 = CONCAT44(fVar17 / fVar24,fVar16 / fVar24);
				}
			}
			dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			fVar16 = (float)dVar18 * 0.8 + 0.6;
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar29 = (pUVar8.upVector).x;
			uVar30 = (pUVar8.upVector).y;
			fVar24 = (pUVar8.upVector).z;
			dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			fVar17 = (float)dVar18 * 0.6 + 0.4;
			(this.fallV).x = (float)uVar26 * fVar16 + (float)uVar29 * fVar17;
			(this.fallV).y = (float)((ulong)uVar26 >> 0x20) * fVar16 + (float)uVar30 * fVar17;
			(this.fallV).z = fVar23 * fVar16 + fVar24 * fVar17;
			dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			dVar19 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			dVar20 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			uVar26 = NEON_fmov(0x41400000,4);
			(this.fallW).x = ((float)dVar18 + -0.5) * (float)uVar26;
			(this.fallW).y = ((float)dVar19 + -0.5) * (float)((ulong)uVar26 >> 0x20);
			(this.fallW).z = ((float)dVar20 + -0.5) * 12.0;
			__this_02 = this.frontHalf;
			this.fallT = 0.0;
			pUVar11 = UnityEngine_Component.get_transform(this);
			if (__this_02 == null) goto LAB_02821cf8;
			UnityEngine_Transform.SetParent(__this_02,pUVar11,true);
			if ((this.frontHalf == null) || (pSVar5 = UnityEngine_Component.GetComponentsInChildren<object>(this.frontHalf,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar5 == null)) goto LAB_02821cf8;
			uVar1 = (uint)pSVar5.Length;
			pMVar6 = extraout_x1_06;
			if (0 < (int)uVar1) {
				uVar9 = 0;
				do {
					if (uVar1 <= uVar9) {
		LAB_02821cf4:
						ThrowIndexOutOfRangeException();
					}
					if (pSVar5[(int)uVar9] == null) goto LAB_02821cf8;
					UnityEngine_Collider.set_enabled(pSVar5[(int)uVar9],false);
					uVar1 = (uint)pSVar5.Length;
					uVar9 = uVar9 + 1;
					pMVar6 = extraout_x1_07;
				} while ((int)uVar9 < (int)uVar1);
			}
			this.falling = true;
			if (!live) {
				iVar4 = 300;
				do {
					Wardraft_Maps_CctvCamera.StepFall(this,0.022222223,pMVar6);
					iVar4 = iVar4 + -1;
					if (iVar4 == 0) break;
					pMVar6 = extraout_x1_08;
				} while (this.falling != false);
			}
		}
		fVar16 = UnityEngine_Time.get_time();
		if (s != null) {
			fVar17 = UnityEngine_Random.Range((s.sparkInterval).x,(s.sparkInterval).y);
			this.nextSpark = fVar16 + fVar17;
			pUVar10 = this.smoke;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
			pMVar6 = extraout_x1_03;
			if (!bVar3) {
		joined_r0x02821a28:
				if (live) {
					UVar32 = Wardraft_Maps_CctvCamera.get_SparkAt(this,pMVar6);
					pMVar6 = 0x0;
					Wardraft_Audio_SfxPool.Play(s.breakSound,UVar32,1.0,5);
					this._SparkBursts_k__BackingField = this._SparkBursts_k__BackingField + 1;
					fVar16 = UnityEngine_Time.get_time();
					this.nextSpark = fVar16 + 0.25;
					Wardraft_Maps_CctvCamera.StartSizzle(this,s,UVar32,pMVar6);
				}
				return;
			}
			if (this.smoke != null) {
				UStack_78 = UnityEngine_ParticleSystem.get_emission(this.smoke);
				UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_a0,s.smokeRate);
				UStack_c0.m_CurveMin = UStack_a0.m_CurveMin;
				UStack_c0.m_Mode = UStack_a0.m_Mode;
				UStack_c0.m_CurveMultiplier = UStack_a0.m_CurveMultiplier;
				UStack_c0.m_ConstantMin = UStack_a0.m_ConstantMin;
				UStack_c0.m_ConstantMax = UStack_a0.m_ConstantMax;
				UStack_c0.m_CurveMax = UStack_a0.m_CurveMax;
				UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_78,&UStack_c0);
				__this_01 = this.smoke;
				if (__this_01 != null) {
					if (0.0 < s.smokeRate) {
						UnityEngine_ParticleSystem.Play(__this_01);
						pMVar6 = extraout_x1_04;
					}
					else {
						UnityEngine_ParticleSystem.Stop(__this_01);
						pMVar6 = extraout_x1_05;
					}
					goto joined_r0x02821a28;
				}
			}
		}
		LAB_02821cf8:
		ThrowNullReferenceException();
	}

	private Vector3 get_SparkAt()
	{
		UnityEngine_Vector3_o UVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar3;
		undefined8 uStack_30;
		float fStack_28;

		pUVar3 = this.sparkPoint;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			pUVar3 = this.sparkPoint;
		}
		else {
			pUVar3 = this.view;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar2) {
				pUVar3 = this.view;
			}
			else {
				pUVar3 = UnityEngine_Component.get_transform(this);
			}
		}
		fStack_28 = 0.0;
		uStack_30 = 0;
		if (pcRam0000000005e1b320 == (code *)0x0) {
			pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
		}
		(*pcRam0000000005e1b320)(pUVar3,&uStack_30);
		UVar1.z = fStack_28;
		UVar1.x = (float)(undefined4)uStack_30;
		UVar1.y = (float)uStack_30._4_4_;
		return UVar1;
	}

	private void ResetFront()
	{
		uint uVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		System_Object_array *pSVar4;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *y;
		uint uVar6;
		float fVar7;

		pUVar5 = this.frontHalf;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (bVar3) {
			return;
		}
		if (this.frontHalf != null) {
			pUVar5 = UnityEngine_Transform.get_parent(this.frontHalf);
			y = this.frontParent;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar5,y);
			if (bVar3) {
				if (this.frontHalf == null) goto LAB_02821fec;
				UnityEngine_Transform.SetParent(this.frontHalf,this.frontParent,false);
			}
			if (this.frontHalf != null) {
				UnityEngine_Transform.set_localPosition(this.frontHalf,this.frontLp);
				if (this.frontHalf != null) {
					UnityEngine_Transform.set_localRotation(this.frontHalf,this.frontLr);
					if ((this.frontHalf != null) && (pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(this.frontHalf,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar4 != null)) {
						uVar1 = (uint)pSVar4.Length;
						if (0 < (int)uVar1) {
							uVar6 = 0;
							do {
								if (pSVar4[(int)uVar6] == null) goto LAB_02821fec;
								UnityEngine_Collider.set_enabled(pSVar4[(int)uVar6],true);
								uVar1 = (uint)pSVar4.Length;
								uVar6 = uVar6 + 1;
							} while ((int)uVar6 < (int)uVar1);
						}
						pUVar5 = this.hinge;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
						if (bVar3) {
							fVar7 = (float)NEON_fminnm(0,0x42b40000);
							pUVar5 = this.hinge;
							auVar2._4_8_ = 0;
							auVar2._0_4_ = fVar7 * this.swingDir * 0.08 * 0.017453292;
							UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x40));
							if (pUVar5 != null) {
								if (pcRam0000000005e1b358 == (code *)0x0) {
									pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b358)(pUVar5,&stack0xffffffffffffffd0);
								return;
							}
							ThrowNullReferenceException();
						}
						return;
					}
				}
			}
		}
		LAB_02821fec:
		ThrowNullReferenceException();
	}

	private void SetHinge(float deg)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		UnityEngine_Vector3_o euler;

		pUVar2 = this.hinge;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			fVar3 = (float)NEON_fminnm(deg,0x42b40000);
			pUVar2 = this.hinge;
			euler.x = deg * 0.017453292;
			euler.z = fVar3 * this.swingDir * 0.08 * 0.017453292;
			euler.y = 0.0;
			UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			if (pUVar2 != null) {
				if (pcRam0000000005e1b358 == (code *)0x0) {
					pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b358)(pUVar2,&stack0xffffffffffffffd0);
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void StartSizzle(CctvSettings s, Vector3 at)
	{
		UnityEngine_AudioSource_o **ppUVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *parent;
		UnityEngine_AudioSource_o *pUVar4;
		UnityEngine_AudioClip_o *x;
		UnityEngine_Object_o *x_00;
		float fVar5;

		if (s == null) goto LAB_02822a9c;
		x = s.sizzleLoop;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		x_00 = this.sizzle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppUVar1 = &this.sizzle;
		bVar2 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar2) {
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"Sizzle");
			if (__this_00 == null) goto LAB_02822a9c;
			pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (pUVar3 == null) goto LAB_02822a9c;
			UnityEngine_Transform.SetParent(pUVar3,parent,false);
			pUVar4 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			*ppUVar1 = pUVar4;
			func_0x026009b8(ppUVar1,pUVar4);
			if (*ppUVar1 == null) goto LAB_02822a9c;
			UnityEngine_AudioSource.set_playOnAwake(*ppUVar1,false);
			if (*ppUVar1 == null) goto LAB_02822a9c;
			UnityEngine_AudioSource.set_loop(*ppUVar1,true);
			if (*ppUVar1 == null) goto LAB_02822a9c;
			UnityEngine_AudioSource.set_spatialBlend(*ppUVar1,1.0);
			if (*ppUVar1 == null) goto LAB_02822a9c;
			UnityEngine_AudioSource.set_dopplerLevel(*ppUVar1,0.0);
			if (*ppUVar1 == null) goto LAB_02822a9c;
			UnityEngine_AudioSource.set_rolloffMode(*ppUVar1,1);
			if (*ppUVar1 == null) goto LAB_02822a9c;
			UnityEngine_AudioSource.set_minDistance(*ppUVar1,0.8);
			if (*ppUVar1 == null) goto LAB_02822a9c;
			UnityEngine_AudioSource.set_maxDistance(*ppUVar1,s.sizzleMaxDistance);
			pUVar4 = *ppUVar1;
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioMix.Route(pUVar4,5);
		}
		if ((*ppUVar1 != null) && (pUVar3 = UnityEngine_Component.get_transform(*ppUVar1), pUVar3 != null)) {
			UnityEngine_Transform.set_position(pUVar3,at);
			if (*ppUVar1 != null) {
				UnityEngine_AudioSource.set_clip(*ppUVar1,s.sizzleLoop);
				if (*ppUVar1 != null) {
					UnityEngine_AudioSource.set_volume(*ppUVar1,s.sizzleVolume);
					if (s.sizzleLoop != null) {
						pUVar4 = *ppUVar1;
						fVar5 = UnityEngine_AudioClip.get_length(s.sizzleLoop);
						fVar5 = UnityEngine_Random.Range(0.0,fVar5 + -0.1);
						if (pUVar4 != null) {
							UnityEngine_AudioSource.set_time(pUVar4,fVar5);
							if (*ppUVar1 != null) {
								UnityEngine_AudioSource.Play(*ppUVar1);
								fVar5 = UnityEngine_Time.get_time();
								this.sizzleUntil = fVar5 + s.sizzleSeconds;
								return;
							}
						}
					}
				}
			}
		}
		LAB_02822a9c:
		ThrowNullReferenceException();
	}

	private void StepFall(float dt)
	{
		bool bVar1;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *__this_02;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar5;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o fromDirection;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar15;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_RaycastHit_o UStack_a0;
		float fVar4;
		float fVar6;

		UStack_a0.m_UV.y = 0.0;
		UStack_a0.m_Collider = 0;
		UStack_a0.m_UV.x = 0.0;
		UStack_a0.m_Point.z = 0.0;
		UStack_a0.m_Normal.x = 0.0;
		UStack_a0.m_Point.x = 0.0;
		UStack_a0.m_Point.y = 0.0;
		UStack_a0.m_FaceID = 0;
		UStack_a0.m_Distance = 0.0;
		UStack_a0.m_Normal.y = 0.0;
		UStack_a0.m_Normal.z = 0.0;
		__this_02 = this.frontHalf;
		fVar8 = (this.fallV).x;
		fVar9 = (this.fallV).y;
		this.fallT = this.fallT + dt;
		fVar11 = (this.fallV).z;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		UVar12 = UnityEngine_Physics.get_gravity();
		fVar8 = fVar8 + UVar12.x * dt;
		fVar9 = fVar9 + UVar12.y * dt;
		fVar11 = fVar11 + UVar12.z * dt;
		(this.fallV).x = fVar8;
		(this.fallV).y = fVar9;
		(this.fallV).z = fVar11;
		fVar8 = fVar8 * dt;
		fVar9 = fVar9 * dt;
		fVar11 = fVar11 * dt;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar10 = SQRT(fVar11 * fVar11 + fVar8 * fVar8 + fVar9 * fVar9);
		if (fVar10 <= 1e-06) {
			if (__this_02 == null) goto LAB_02822620;
		LAB_028223dc:
			UVar12 = UnityEngine_Transform.get_position(__this_02);
			UVar14.x = fVar8 + UVar12.x;
			UVar14.y = fVar9 + UVar12.y;
			UVar14.z = fVar11 + UVar12.z;
			UnityEngine_Transform.set_position(__this_02,UVar14);
		}
		else {
			if (__this_02 == null) goto LAB_02822620;
			UVar12 = UnityEngine_Transform.get_position(__this_02);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar13.y = fVar9 / fVar10;
			UVar13.x = fVar8 / fVar10;
			UVar13.z = fVar11 / fVar10;
			bVar1 = UnityEngine_Physics.Raycast(UVar12,UVar13,&UStack_a0,fVar10 + 0.05,1,1);
			if (!bVar1) goto LAB_028223dc;
			__this_00 = UnityEngine_RaycastHit.get_collider(&UStack_a0);
			if (__this_00 == null) {
		LAB_02822620:
				ThrowNullReferenceException();
			}
			__this_01 = UnityEngine_Component.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 == null) goto LAB_02822620;
			bVar1 = UnityEngine_Transform.IsChildOf(__this_01,parent);
			if (bVar1) goto LAB_028223dc;
			UVar12 = UnityEngine_RaycastHit.get_normal(&UStack_a0);
			if (0.55 < UVar12.y) {
				UVar12 = UnityEngine_Transform.get_up(__this_02);
				fVar11 = UVar12.z;
				fVar9 = UVar12.y;
				fVar8 = UVar12.x;
				UVar12 = UnityEngine_Transform.get_right(__this_02);
				UVar13 = UnityEngine_RaycastHit.get_normal(&UStack_a0);
				UVar14 = UnityEngine_RaycastHit.get_normal(&UStack_a0);
				if (ABS(fVar11 * UVar14.z + fVar8 * UVar14.x + fVar9 * UVar14.y) < ABS(UVar12.z * UVar13.z + UVar12.x * UVar13.x + UVar12.y * UVar13.y)) {
					UVar12 = UnityEngine_Transform.get_right(__this_02);
					fVar11 = UVar12.z;
					fVar9 = UVar12.y;
					fVar8 = UVar12.x;
				}
				UVar12 = UnityEngine_RaycastHit.get_normal(&UStack_a0);
				fVar10 = 1.0;
				if (fVar11 * UVar12.z + fVar8 * UVar12.x + fVar9 * UVar12.y + 0.0001 < 0.0) {
					fVar10 = -1.0;
				}
				UVar12 = UnityEngine_RaycastHit.get_normal(&UStack_a0);
				fromDirection.y = fVar9 * fVar10;
				fromDirection.x = fVar8 * fVar10;
				fromDirection.z = fVar11 * fVar10;
				UVar15 = UnityEngine_Quaternion.FromToRotation(fromDirection,UVar12);
				fVar6 = UVar15.w;
				fVar4 = UVar15.z;
				fVar11 = UVar15.y;
				fVar8 = UVar15.x;
				UVar15 = UnityEngine_Transform.get_rotation(__this_02);
				fVar7 = UVar15.w;
				fVar5 = UVar15.z;
				fVar10 = UVar15.y;
				fVar9 = UVar15.x;
				value_01.x = (fVar11 * fVar5 + fVar6 * fVar9 + fVar8 * fVar7) - fVar4 * fVar10;
				value_01.y = (fVar4 * fVar9 + fVar6 * fVar10 + fVar11 * fVar7) - fVar8 * fVar5;
				value_01.z = (fVar8 * fVar10 + fVar6 * fVar5 + fVar4 * fVar7) - fVar11 * fVar9;
				value_01.w = ((fVar6 * fVar7 - fVar8 * fVar9) - fVar11 * fVar10) - fVar4 * fVar5;
				UnityEngine_Transform.set_rotation(__this_02,value_01);
				UVar12 = UnityEngine_RaycastHit.get_point(&UStack_a0);
				UVar13 = UnityEngine_RaycastHit.get_normal(&UStack_a0);
				value.x = UVar12.x + UVar13.x * 0.045;
				value.y = UVar12.y + UVar13.y * 0.045;
				value.z = UVar12.z + UVar13.z * 0.045;
				UnityEngine_Transform.set_position(__this_02,value);
				goto LAB_02822538;
			}
			UVar12 = UnityEngine_RaycastHit.get_point(&UStack_a0);
			UVar13 = UnityEngine_RaycastHit.get_normal(&UStack_a0);
			value_00.x = UVar12.x + UVar13.x * 0.05;
			value_00.y = UVar12.y + UVar13.y * 0.05;
			value_00.z = UVar12.z + UVar13.z * 0.05;
			UnityEngine_Transform.set_position(__this_02,value_00);
			uVar2 = (this.fallV).x;
			uVar3 = (this.fallV).y;
			fVar9 = (this.fallV).z;
			UVar12 = UnityEngine_RaycastHit.get_normal(&UStack_a0);
			fVar8 = (fVar9 * UVar12.z + UVar12.x * (float)uVar2 + UVar12.y * (float)uVar3) * -2.0;
			(this.fallV).x = ((float)uVar2 + UVar12.x * fVar8) * 0.3;
			(this.fallV).y = ((float)uVar3 + UVar12.y * fVar8) * 0.3;
			(this.fallV).z = (fVar9 + UVar12.z * fVar8) * 0.3;
		}
		fVar11 = (this.fallW).x;
		fVar9 = (this.fallW).y;
		fVar8 = (this.fallW).z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar8 = SQRT(fVar11 * fVar11 + fVar9 * fVar9 + fVar8 * fVar8);
		if (0.0001 < fVar8) {
			UVar12.x = (this.fallW).x / fVar8;
			UVar12.y = (this.fallW).y / fVar8;
			UVar12.z = (this.fallW).z / fVar8;
			UVar15 = UnityEngine_Quaternion.AngleAxis(fVar8 * dt * 57.29578,UVar12);
			fVar6 = UVar15.w;
			fVar4 = UVar15.z;
			fVar11 = UVar15.y;
			fVar8 = UVar15.x;
			UVar15 = UnityEngine_Transform.get_rotation(__this_02);
			fVar7 = UVar15.w;
			fVar5 = UVar15.z;
			fVar10 = UVar15.y;
			fVar9 = UVar15.x;
			UVar15.x = (fVar11 * fVar5 + fVar6 * fVar9 + fVar8 * fVar7) - fVar4 * fVar10;
			UVar15.y = (fVar4 * fVar9 + fVar6 * fVar10 + fVar11 * fVar7) - fVar8 * fVar5;
			UVar15.z = (fVar8 * fVar10 + fVar6 * fVar5 + fVar4 * fVar7) - fVar11 * fVar9;
			UVar15.w = ((fVar6 * fVar7 - fVar8 * fVar9) - fVar11 * fVar10) - fVar4 * fVar5;
			UnityEngine_Transform.set_rotation(__this_02,UVar15);
		}
		if (this.fallT <= 4.0) {
			return;
		}
		LAB_02822538:
		this.falling = false;
		return;
	}

	internal void Tick(float now, int nowMs, double clockSeconds)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		bool bVar3;
		Wardraft_Maps_CctvCamera_o *method_00;
		Wardraft_Maps_CctvSettings_o *s;
		UnityEngine_AudioSource_o *pUVar4;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *method_03;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Object_o *pUVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		double dVar10;
		float fVar11;
		float fVar12;

		method_00 = this;
		s = Wardraft_Maps_CctvSettings.get_Active(method_00);
		if (this._Broken_k__BackingField == false) {
			bVar3 = Wardraft_Maps_CctvCamera.LedOn(this,clockSeconds,s,method);
			pUVar6 = this.led;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar2) {
				if (this.led == null) goto LAB_02822f10;
				bVar2 = UnityEngine_Renderer.get_enabled(this.led);
				if (bVar3 != bVar2) {
					if (this.led == null) goto LAB_02822f10;
					UnityEngine_Renderer.set_enabled(this.led,bVar3);
				}
			}
			pUVar6 = this.ledGlow;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar2) {
				if (this.ledGlow == null) goto LAB_02822f10;
				bVar2 = UnityEngine_Renderer.get_enabled(this.ledGlow);
				if (bVar3 != bVar2) {
					if (this.ledGlow == null) goto LAB_02822f10;
					UnityEngine_Renderer.set_enabled(this.ledGlow,bVar3);
				}
			}
			pUVar5 = this.pan;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if ((bVar3) && (fVar7 = this.panAmplitude, 0.0 < fVar7)) {
				fVar11 = 0.0;
				if ((0.0 < fVar7) && (fVar11 = 0.0, 0.1 < this.panPeriod)) {
					dVar10 = (double)FUN_05699bd0(clockSeconds / (double)this.panPeriod + (double)this.panPhase,0x3ff0000000000000);
					fVar11 = (float)func_0x05699af0((float)dVar10 * 3.1415927 + (float)dVar10 * 3.1415927);
					fVar11 = fVar7 * fVar11;
				}
				pUVar5 = this.pan;
				this._PanYaw_k__BackingField = fVar11;
				auVar1._4_8_ = 0;
				auVar1._0_4_ = fVar11 * 0.017453292;
				UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
				if (pUVar5 != null) {
					if (pcRam0000000005e1b358 == (code *)0x0) {
						pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b358)(pUVar5,&stack0xffffffffffffffd0);
					return;
				}
		LAB_02822f10:
				ThrowNullReferenceException();
			}
		}
		else {
			if (this.falling != false) {
				fVar7 = UnityEngine_Time.get_deltaTime();
				Wardraft_Maps_CctvCamera.StepFall(this,fVar7,method_01);
			}
			if (this.swinging != false) {
				fVar11 = this.swingT;
				fVar7 = UnityEngine_Time.get_deltaTime();
				fVar11 = fVar11 + fVar7;
				this.swingT = fVar11;
				if (s == null) goto LAB_02822f10;
				fVar7 = this.swingTarget;
				fVar12 = this.swingAmp * 0.6;
				if (0.18 <= fVar11) {
					fVar8 = s.swingSeconds;
					if (s.swingSeconds <= 0.2) {
						fVar8 = 0.2;
					}
					fVar8 = (float)func_0x05699b80((fVar11 + -0.18) / (fVar8 * -0.25));
					fVar9 = (float)func_0x05699b00((fVar11 + -0.18) * 9.0);
					fVar9 = fVar9 * fVar12 * fVar8;
					method_02 = extraout_x1_00;
				}
				else {
					fVar11 = fVar11 / 0.18;
					fVar9 = 0.0;
					if (fVar11 < 0.0) {
						fVar11 = 0.0;
					}
					fVar7 = fVar11 * (fVar7 + fVar12);
					method_02 = extraout_x1;
				}
				Wardraft_Maps_CctvCamera.SetHinge(this,fVar7 + fVar9,method_02);
				if (s.swingSeconds + 0.5 < this.swingT) {
					this.swinging = false;
					Wardraft_Maps_CctvCamera.SetHinge(this,this.swingTarget,method_03);
				}
			}
			if (this.nextSpark <= now) {
				if (s == null) goto LAB_02822f10;
				fVar7 = UnityEngine_Random.Range((s.sparkInterval).x,(s.sparkInterval).y);
				this.nextSpark = fVar7 + now;
				this._SparkBursts_k__BackingField = this._SparkBursts_k__BackingField + 1;
			}
			pUVar6 = this.sizzle;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar3) {
				if (this.sizzle != null) {
					bVar3 = UnityEngine_AudioSource.get_isPlaying(this.sizzle);
					if (!bVar3) {
						return;
					}
					fVar7 = this.sizzleUntil - now;
					if (fVar7 <= 0.0) {
						pUVar4 = this.sizzle;
						if (pUVar4 != null) {
							if (pcRam0000000005e19738 == (code *)0x0) {
								pcRam0000000005e19738 = (code *)func_0x026009d0(&UNK_01182f9d /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
							}
							(*pcRam0000000005e19738)(pUVar4,1);
							return;
						}
					}
					else {
						if (1.0 <= fVar7) {
							return;
						}
						if ((s != null) && (pUVar4 = this.sizzle, pUVar4 != null)) {
							fVar11 = s.sizzleVolume;
							if (pcRam0000000005e19760 == (code *)0x0) {
								pcRam0000000005e19760 = (code *)func_0x026009d0(&UNK_0118a17a /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
							}
							(*pcRam0000000005e19760)(fVar7 * fVar11,pUVar4);
							return;
						}
					}
				}
				goto LAB_02822f10;
			}
		}
		return;
	}

	public bool LedOn(double clockSeconds, CctvSettings s)
	{
		double dVar1;
		float fVar2;
		float fVar3;

		fVar2 = s.blinkPeriod;
		fVar3 = s.blinkDuty;
		dVar1 = (double)FUN_05699bd0((double)this.id * 0.37 + clockSeconds,(double)fVar2);
		return dVar1 / (double)fVar2 < (double)fVar3;
	}

	public int RepairAtMs(CctvSettings s)
	{
		int iVar1;
		int iVar2;
		double dVar3;
		float fVar4;
		double dVar5;
		double dStack_18;

		if (this._Broken_k__BackingField == false) {
			return 0x7fffffff;
		}
		if (s.repairMode != 0) {
			return 0x7fffffff;
		}
		iVar2 = this._BrokenAtMs_k__BackingField;
		fVar4 = s.repairSeconds;
		fVar4 = fVar4 * 1000.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)fVar4;
		dVar3 = (double)func_0x05699b50(dVar5,&dStack_18);
		if (0.0 <= fVar4) {
			if (dVar3 != 0.5) {
				dStack_18 = (double)(long)(dVar5 + 0.5);
				goto LAB_02823054;
			}
			dVar3 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_18 = (double)(long)(dVar5 + -0.5);
				goto LAB_02823054;
			}
			dVar3 = -1.0;
		}
		if (((long)dStack_18 & 1U) != 0) {
			dStack_18 = dStack_18 + dVar3;
		}
		LAB_02823054:
		iVar1 = -0x80000000;
		if (dStack_18 != INFINITY) {
			iVar1 = (int)dStack_18;
		}
		return iVar1 + iVar2;
	}

	public void .ctor()
	{
		UnityEngine_GameObject_array *pUVar1;

		pUVar1 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
		this.intact = pUVar1;
		func_0x026009b8();
		this.panPeriod = 18.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

