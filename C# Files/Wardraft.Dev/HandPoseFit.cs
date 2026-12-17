// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class HandPoseFit.Hands // TypeDefIndex: 1029
{
	// Fields
	public PlayerModelRig rig; // 0x10
	public Transform head; // 0x18
	public Transform l; // 0x20
	public Transform r; // 0x28
	public GameObject root; // 0x30
	public GameObject targets; // 0x38
	public SkinnedMeshRenderer skin; // 0x40
	public readonly Dictionary<Transform, float> radius; // 0x48
	public float palmRadius; // 0x50

	// Methods

	public void Destroy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Object_o *pUVar3;

		pUVar3 = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar3 = this.root;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar3);
		}
		pUVar3 = this.targets;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar2 = this.targets;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af80 == (code *)0x0) {
				pcRam0000000005e1af80 = (code *)func_0x026009d0(&UNK_0115c6b2 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af80)(pUVar2,0);
			return;
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_Transform__float__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<Transform,_float>_TypeInfo, method);
		System_Collections_Generic_Dictionary<object,_float>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Transform,_float>__ctor__);
		this.radius = __this_00;
		func_0x026009b8(&this.radius,__this_00);
		return;
	}
}

// Namespace: 
public struct HandPoseFit.PinchResult // TypeDefIndex: 1030
{
	// Fields
	public float openingMm; // 0x0
	public float thumbGapMm; // 0x4
	public float indexGapMm; // 0x8
	public float clipMm; // 0xC
	public float forwardZ; // 0x10
	public float centreToTargetMm; // 0x14
	public string clipWhere; // 0x18

	// Methods

	public bool Ok(float wantOpening)
	{
		if ((((ABS(this.openingMm - wantOpening) <= 3.0) && (ABS(this.thumbGapMm) <= 3.0)) && (ABS(this.indexGapMm) <= 3.0)) && (this.clipMm <= 2.0)) {
			return this.centreToTargetMm <= 3.0;
		}
		return false;
	}

	public override string ToString()
	{
		System_Object_array *args;
		Il2CppObject *pIVar1;
		long lVar2;
		undefined8 uVar3;
		System_String_o *pSVar4;
		float fStack_40;
		float fStack_3c;
		float fStack_38;
		float fStack_34;
		float fStack_28;
		float fStack_24;

		args = func_0x02600adc(object___TypeInfo,7);
		fStack_24 = this.openingMm;
		pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_24);
		if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_0299dc9c:
			uVar3 = func_0x02600cac();
			FUN_02600b5c(uVar3,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar1;
			func_0x026009b8(args.m_Items,pIVar1);
			fStack_28 = this.thumbGapMm;
			pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_28);
			if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299dc9c;
			if (1 < (uint)args.Length) {
				args[1] = pIVar1;
				func_0x026009b8(args.m_Items + 1,pIVar1);
				fStack_34 = this.indexGapMm;
				pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_34);
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299dc9c;
				if (2 < (uint)args.Length) {
					args[2] = pIVar1;
					func_0x026009b8(args.m_Items + 2,pIVar1);
					fStack_38 = this.clipMm;
					pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_38);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299dc9c;
					if (3 < (uint)args.Length) {
						args[3] = pIVar1;
						func_0x026009b8(args.m_Items + 3,pIVar1);
						pSVar4 = this.clipWhere;
						if ((pSVar4 != null) && (lVar2 = func_0x02600b70(pSVar4,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299dc9c;
						if (4 < (uint)args.Length) {
							args[4] = pSVar4;
							func_0x026009b8(args.m_Items + 4,pSVar4);
							fStack_3c = this.centreToTargetMm;
							pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_3c);
							if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299dc9c;
							if (5 < (uint)args.Length) {
								args[5] = pIVar1;
								func_0x026009b8(args.m_Items + 5,pIVar1);
								fStack_40 = this.forwardZ;
								pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_40);
								if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299dc9c;
								if (6 < (uint)args.Length) {
									args[6] = pIVar1;
									func_0x026009b8(args.m_Items + 6,pIVar1);
									pSVar4 = System_String.Format("opening {0:F1} mm, thumb pad gap {1:F1} mm, index pad gap {2:F1} mm, clip {3:F1} mm ({4}), pinch centre to the part {5:F1} mm, fingers forward {6:F2}",args);
									return pSVar4;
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

// Namespace: 
public struct HandPoseFit.Result // TypeDefIndex: 1031
{
	// Fields
	public float maxClipMm; // 0x0
	public string clipWhere; // 0x8
	public float worstFloatMm; // 0x10
	public string floatWhere; // 0x18
	public float triggerGapMm; // 0x20
	public float triggerSideMm; // 0x24
	public float triggerFrontMm; // 0x28
	public float unnaturalMm; // 0x2C
	public float wrapMm; // 0x30
	public float cost; // 0x34
	public float wrapLimitMm; // 0x38
	public float thumbWrapMm; // 0x3C
	public const float MaxThumbWrapMm = 0;
	public float sightBlockMm; // 0x40
	public float vfgSegMaxGapMm; // 0x44
	public float digitFloatMm; // 0x48
	public string digitFloatWhere; // 0x50

	// Methods

	public bool Ok(GrabKind kind)
	{
		bool bVar1;
		float fVar2;
		float fVar3;

		if ((((this.maxClipMm <= 2.0) && (this.worstFloatMm <= 6.0)) && (this.digitFloatMm <= 4.0)) && (this.unnaturalMm <= 4.0)) {
			if (kind == 0) {
				if ((0.0 < this.thumbWrapMm) && ((uint)ABS(this.thumbWrapMm) < 0x7f800001)) {
					return false;
				}
			}
			else {
				if (kind == 2) {
					return true;
				}
				if (kind == 4) {
					return true;
				}
			}
			fVar2 = this.wrapLimitMm;
			fVar3 = this.wrapMm;
			if (fVar2 == 0.0) {
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar2 = Wardraft_Dev_HandPoseFit.WrapLimit(kind);
			}
			bVar1 = fVar2 > fVar3 || fVar3 == fVar2;
			if (fVar2 <= fVar3 && fVar3 != fVar2) {
				return bVar1;
			}
			if (kind != 0) {
				return bVar1;
			}
			if (0x7f800000 < (uint)ABS(this.triggerGapMm)) {
				return true;
			}
			if ((ABS(this.triggerGapMm) <= 5.0) && (this.triggerSideMm <= 6.0)) {
				return 2.0 <= this.triggerFrontMm;
			}
		}
		return false;
	}

	public override string ToString()
	{
		System_Object_array *args;
		Il2CppObject *pIVar1;
		long lVar2;
		System_String_o *pSVar3;
		Il2CppObject *arg2;
		Il2CppObject *pIVar4;
		System_String_o *str2;
		System_String_o *str3;
		undefined8 uVar5;
		System_String_o *pSVar6;
		float fStack_44;
		float fStack_38;
		float fStack_34;

		args = func_0x02600adc(object___TypeInfo,6);
		fStack_34 = this.maxClipMm;
		pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_34);
		if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_0299e1e4:
			uVar5 = func_0x02600cac();
			FUN_02600b5c(uVar5,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar1;
			func_0x026009b8(args.m_Items,pIVar1);
			pSVar6 = this.clipWhere;
			if ((pSVar6 != null) && (lVar2 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299e1e4;
			if (1 < (uint)args.Length) {
				args[1] = pSVar6;
				func_0x026009b8(args.m_Items + 1,pSVar6);
				fStack_38 = this.worstFloatMm;
				pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_38);
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299e1e4;
				if (2 < (uint)args.Length) {
					args[2] = pIVar1;
					func_0x026009b8(args.m_Items + 2,pIVar1);
					pSVar6 = this.floatWhere;
					if ((pSVar6 != null) && (lVar2 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299e1e4;
					if (3 < (uint)args.Length) {
						args[3] = pSVar6;
						func_0x026009b8(args.m_Items + 3,pSVar6);
						fStack_44 = this.digitFloatMm;
						pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_44);
						if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299e1e4;
						if (4 < (uint)args.Length) {
							args[4] = pIVar1;
							func_0x026009b8(args.m_Items + 4,pIVar1);
							pSVar3 = "clip {0:F1} mm ({1}), float {2:F1} mm ({3}), digit gap {4:F1} mm ({5})";
							pSVar6 = "-";
							if (this.digitFloatWhere != null) {
								pSVar6 = this.digitFloatWhere;
							}
							if ((pSVar6 != null) && (lVar2 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_0299e1e4;
							if (5 < (uint)args.Length) {
								args[5] = pSVar6;
								func_0x026009b8(args.m_Items + 5,pSVar6);
								pSVar3 = System_String.Format(pSVar3,args);
								fStack_34 = this.triggerGapMm;
								pSVar6 = "";
								if ((uint)ABS(fStack_34) < 0x7f800001) {
									pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_34);
									fStack_38 = this.triggerSideMm;
									pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_38);
									fStack_44 = this.triggerFrontMm;
									arg2 = func_0x02600b74(float_TypeInfo,&fStack_44);
									pSVar6 = System_String.Format(", index pad to trigger face {0:F1} mm (sideways {1:F1} mm, {2:F1} mm in front of it)",pIVar1,pIVar4,arg2);
								}
								fStack_34 = -this.wrapMm;
								pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_34);
								fStack_38 = this.unnaturalMm;
								pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_38);
								str2 = System_String.Format(", in hand {0:F1} mm, unnatural {1:F1}",pIVar1,pIVar4);
								str3 = "";
								if ((uint)ABS(this.thumbWrapMm) < 0x7f800001) {
									fStack_34 = this.thumbWrapMm;
									pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_34);
									str3 = System_String.Format(", thumb wrap deficit {0:F1} mm (<= 0 = wrapped)",pIVar1);
								}
								pSVar6 = System_String.Concat(pSVar3,pSVar6,str2,str3);
								return pSVar6;
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}
}

// Namespace: 
private struct HandPoseFit.State // TypeDefIndex: 1032
{
	// Fields
	public Vector3 pos; // 0x0
	public Vector3 rot; // 0xC
	public FingerPose thumb; // 0x18
	public FingerPose index; // 0x2C
	public FingerPose grip; // 0x40
	public FingerPose pulled; // 0x54
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class HandPoseFit.<>c // TypeDefIndex: 1033
{
	// Fields
	public static readonly HandPoseFit.<>c <>9; // 0x0
	[TupleElementNames(new[] { "cost", "s" })]
	public static Comparison<ValueTuple<float, HandPoseFit.State>> <>9__66_1; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HandPoseFit___c_o *this;
		Wardraft_Dev_HandPoseFit___c_StaticFields *pWVar4;

		this = func_0x02600c80(Wardraft_Dev_HandPoseFit_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_HandPoseFit_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_HandPoseFit_<>c_TypeInfo.static_fields;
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

	internal int <FitMulti>b__66_1(ValueTuple<float, HandPoseFit.State> a, ValueTuple<float, HandPoseFit.State> b)
	{
		float fVar1;
		float fVar2;

		fVar1 = b.Item1;
		fVar2 = a.Item1;
		if (fVar2 < fVar1) {
			return -1;
		}
		if (fVar2 <= fVar1) {
			if (fVar2 == fVar1) {
				return 0;
			}
			if (0x7f800000 < (uint)ABS(fVar2)) {
				return -(uint)((uint)ABS(fVar1) < 0x7f800001);
			}
		}
		return 1;
	}
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass12_0 // TypeDefIndex: 1034
{
	// Fields
	public BoxCollider grip; // 0x0
	public Vector3 half; // 0x8
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass47_0 // TypeDefIndex: 1035
{
	// Fields
	public HandPoseFit <>4__this; // 0x0
	public HandPoseFit.Hands h; // 0x8
	public HandGrabPoint point; // 0x10
	public bool left; // 0x18
	public bool custom; // 0x19
	public Vector3 target; // 0x1C
	public float openingMm; // 0x28
	public bool robust; // 0x2C
	public Vector3 targetLocal; // 0x30
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass56_0 // TypeDefIndex: 1036
{
	// Fields
	public Transform frame; // 0x0
	public FingerCurl fc; // 0x8
	public HandPoseFit.Hands h; // 0x10
	public HandPoseFit <>4__this; // 0x18
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass56_1 // TypeDefIndex: 1037
{
	// Fields
	public float sx; // 0x0
	public float v; // 0x4
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass56_2 // TypeDefIndex: 1038
{
	// Fields
	public int n; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass56_3 // TypeDefIndex: 1039
{
	// Fields
	public Transform gun; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass56_4 // TypeDefIndex: 1040
{
	// Fields
	public Transform gun; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass61_0 // TypeDefIndex: 1041
{
	// Fields
	public HandPoseFit.Hands h; // 0x0
	public HandGrabPoint point; // 0x8
	public bool left; // 0x10
	public HandPoseFit <>4__this; // 0x18
	public GrabKind kind; // 0x20
	public HandPose pose; // 0x28
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass66_0 // TypeDefIndex: 1042
{
	// Fields
	public HandGrabPoint point; // 0x0
	public HandPose pose; // 0x8
	public bool custom; // 0x10
	public HandPoseFit <>4__this; // 0x18
	public HandPoseFit.Hands h; // 0x20
	public bool left; // 0x28
	public GrabKind kind; // 0x2C
	public float bestCost; // 0x30
	public HandPoseFit.State best; // 0x34
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass68_0 // TypeDefIndex: 1043
{
	// Fields
	public HandPoseFit.Hands h; // 0x0
	public HandGrabPoint point; // 0x8
	public bool left; // 0x10
	public HandPoseFit <>4__this; // 0x18
}

// Namespace: 
[CompilerGenerated]
private struct HandPoseFit.<>c__DisplayClass73_0 // TypeDefIndex: 1044
{
	// Fields
	public float worst; // 0x0
}

// Namespace: Wardraft.Dev
public sealed class HandPoseFit : IDisposable // TypeDefIndex: 1045
{
	// Fields
	public const int Layer = 30;
	private const int Mask = 1073741824;
	public const float MaxClipMm = 2;
	public const float MaxFloatMm = 6;
	public const float MaxDigitFloatMm = 4;
	public const float MaxTriggerMm = 5;
	public const float MinTriggerFrontMm = 2;
	public const float MaxWrapMm = -4;
	[TupleElementNames(new[] { "frame", "halfX", "inset", "top", "bottom" })]
	public static readonly Dictionary<string, ValueTuple<string, float, float, float, float>> HollowGrips; // 0x0
	private readonly List<GameObject> colliders; // 0x10
	private readonly Collider trigger; // 0x18
	private readonly List<Mesh> bakedMeshes; // 0x20
	private static readonly Vector3[] Dirs; // 0x8
	private Transform gunFrame; // 0x28
	private MeshCollider triggerReal; // 0x30
	[TupleElementNames(new[] { "z0", "z1", "y0", "y1", "halfX" })]
	public static readonly Dictionary<string, ValueTuple<float, float, float, float, float>> SlideSerrations; // 0x10
	[TupleElementNames(new[] { "depth", "length" })]
	public static readonly Dictionary<string, ValueTuple<float, float>> VerticalGripDepth; // 0x18
	public static readonly Dictionary<string, float> SightLineCap; // 0x20
	public static readonly Dictionary<string, float> ThumbDownGrips; // 0x28
	private readonly float[] digitGaps; // 0x38
	public static readonly Vector3[] Turns; // 0x30
	private static readonly string[] FingerNames; // 0x38
	[TupleElementNames(new[] { "ok", "y", "r" })]
	private readonly Dictionary<Transform, ValueTuple<bool, float, float>> sections; // 0x40
	public static bool FingersOnly; // 0x40
	public static int SeedsToFit; // 0x44
	[TupleElementNames(new[] { "cMin", "cMax", "sMin", "sMax", "tMin", "tMax" })]
	private static readonly ValueTuple<Vector3, Vector3, float, float, float, float>[] Limits; // 0x48

	// Properties
	public bool HasTrigger { get; }

	// Methods

	public static float WrapLimit(GrabKind kind)
	{
		if ((kind | 2U) == 3) {
			return -2.0;
		}
		return -4.0;
	}

	public static float WrapLimit(GrabKind kind, HandGrabPoint p)
	{
		bool bVar1;
		float fVar2;

		if (kind == 1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(p,null);
			if (bVar1) {
				if (p.slideLength <= 0.0) {
					return -1.5;
				}
			}
		}
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((kind | 2U) == 3) {
			fVar2 = -2.0;
		}
		else {
			fVar2 = -4.0;
		}
		return fVar2;
	}

	public static void FillHollowGrip(GameObject gun)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		bool bVar3;
		int iVar4;
		System_String_o *pSVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Object_o *this;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_MeshCollider_o *__this_00;
		UnityEngine_Mesh_o *pUVar8;
		long lVar9;
		UnityEngine_Object_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		MethodInfo *extraout_x1;
		ulong uVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_04;
		UnityEngine_Object_o *pUVar12;
		ulong uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float y;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Quaternion_o rotation;
		float fStack_194;
		float fStack_188;
		float fStack_184;
		UnityEngine_Ray_o UStack_150;
		UnityEngine_Ray_o UStack_138;
		UnityEngine_RaycastHit_o UStack_120;
		UnityEngine_RaycastHit_o UStack_f0;
		System_ValueTuple_object__float__float__float__float__o SStack_b8;

		SStack_b8.Item1 = 0x0;
		SStack_b8.Item2 = 0.0;
		SStack_b8.Item3 = 0.0;
		SStack_b8.Item4 = 0.0;
		SStack_b8.Item5 = 0.0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		UStack_120.m_UV.y = 0.0;
		UStack_120.m_Collider = 0;
		UStack_120.m_UV.x = 0.0;
		UStack_120.m_Point.z = 0.0;
		UStack_120.m_Normal.x = 0.0;
		UStack_120.m_Point.x = 0.0;
		UStack_120.m_Point.y = 0.0;
		UStack_120.m_FaceID = 0;
		UStack_120.m_Distance = 0.0;
		UStack_120.m_Normal.y = 0.0;
		UStack_120.m_Normal.z = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(gun,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (gun != null) {
			__this_04 =  Wardraft_Dev_HandPoseFit.HollowGrips;
			pSVar5 = UnityEngine_Object.get_name(gun);
			if (((pSVar5 != null) && (pSVar5 = System_String.Replace(pSVar5,"(Clone)",""), pSVar5 != null)) && (pSVar5 = System_String.Trim(pSVar5), __this_04 != null)) {
				bVar2 = System_Collections_Generic_Dictionary<object,_ValueTuple<object,_float,_float,_float,_float>>.TryGetValue(__this_04,pSVar5,&SStack_b8,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<string,_float,_float,_float,_float>>_TryGetValue__);
				if (!bVar2) {
					return;
				}
				pUVar6 = UnityEngine_GameObject.get_transform(gun);
				if (pUVar6 != null) {
					pUVar6 = UnityEngine_Transform.Find(pUVar6,"__FitGripCore");
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
					if (bVar2) {
						return;
					}
					pUVar6 = UnityEngine_GameObject.get_transform(gun);
					if (pUVar6 != null) {
						pUVar6 = UnityEngine_Transform.Find(pUVar6,SStack_b8.Item1);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
						pUVar12 = 0x0;
						if (bVar2) {
							if (pUVar6 == null) goto LAB_029951d0;
							pUVar12 =  UnityEngine_Component.GetComponent<object>(pUVar6,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(pUVar12,null);
						if (bVar2) {
							return;
						}
						this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(this,"__tmpFrameCol");
						if (this != null) {
							UnityEngine_Object.set_hideFlags(this,0x34);
							pUVar7 = UnityEngine_GameObject.get_transform(this);
							if (pUVar6 != null) {
								UVar19 = UnityEngine_Transform.get_position(pUVar6);
								rotation = UnityEngine_Transform.get_rotation(pUVar6);
								if (pUVar7 != null) {
									UnityEngine_Transform.SetPositionAndRotation(pUVar7,UVar19,rotation);
									pUVar7 = UnityEngine_GameObject.get_transform(this);
									UVar19 = UnityEngine_Transform.get_lossyScale(pUVar6);
									if (pUVar7 != null) {
										UnityEngine_Transform.set_localScale(pUVar7,UVar19);
										__this_00 =  UnityEngine_GameObject.AddComponent<object>(this,  Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
										if ((pUVar12 != null) && (pUVar8 = UnityEngine_MeshFilter.get_sharedMesh(pUVar12), __this_00 != null)) {
											UnityEngine_MeshCollider.set_sharedMesh(__this_00,pUVar8);
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Physics.SyncTransforms();
											bVar2 = UnityEngine_Physics.get_queriesHitBackfaces();
											UnityEngine_Physics.set_queriesHitBackfaces(false);
											pUVar12 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
											UnityEngine_GameObject.ctor(pUVar12,"__FitGripCore");
											iVar4 = UnityEngine_GameObject.get_layer(gun);
											if (pUVar12 != null) {
												UnityEngine_GameObject.set_layer(pUVar12,iVar4);
												UnityEngine_Object.set_hideFlags(pUVar12,0x34);
												pUVar6 = UnityEngine_GameObject.get_transform(pUVar12);
												pUVar7 = UnityEngine_GameObject.get_transform(gun);
												if (pUVar6 != null) {
													UnityEngine_Transform.SetParent(pUVar6,pUVar7,false);
													pUVar6 = UnityEngine_GameObject.get_transform(gun);
													fStack_194 = SStack_b8.Item4;
													if (SStack_b8.Item5 < SStack_b8.Item4) {
														do {
															lVar9 = func_0x02600adc(float___TypeInfo,2);
															if (lVar9 == 0) goto LAB_029951d0;
															iVar4 = (int)*(ulong *)(lVar9 + 0x18);
															if ((iVar4 == 0) || (*(undefined4 *)(lVar9 + 0x20) = 0xc1000000, iVar4 == 1)) {
		LAB_029951d4:
																ThrowIndexOutOfRangeException();
															}
															*(undefined4 *)(lVar9 + 0x24) = 0x41000000;
															if (0 < iVar4) {
																uVar13 = 0;
																uVar10 = *(ulong *)(lVar9 + 0x18) & 0xffffffff;
																y = (fStack_194 + -2.5) * 0.001;
																fStack_188 = 3.4028235e+38;
																fStack_184 = -3.4028235e+38;
																do {
																	if (uVar10 <= uVar13) goto LAB_029951d4;
																	if (pUVar6 == null) goto LAB_029951d0;
																	fVar18 = *(float *)(lVar9 + 0x20 + uVar13 * 4) * 0.001;
																	UVar19 = UnityEngine_Transform.TransformPoint(pUVar6,fVar18,y,-0.25);
																	UVar20 = UnityEngine_Transform.get_forward(pUVar6);
																	fVar16 = UVar20.z;
																	fVar15 = UVar20.y;
																	fVar14 = UVar20.x;
																	if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	fVar17 = SQRT(fVar16 * fVar16 + fVar14 * fVar14 + fVar15 * fVar15);
																	if (fVar17 <= 1e-05) {
																		pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
																		UStack_138.m_Direction.x = (pUVar11.zeroVector).x;
																		UStack_138.m_Direction.y = (pUVar11.zeroVector).y;
																		UStack_138.m_Direction.z = (pUVar11.zeroVector).z;
																	}
																	else {
																		UStack_138.m_Direction.x = fVar14 / fVar17;
																		UStack_138.m_Direction.y = fVar15 / fVar17;
																		UStack_138.m_Direction.z = fVar16 / fVar17;
																	}
																	UStack_138.m_Origin.x = UVar19.x;
																	UStack_138.m_Origin.y = UVar19.y;
																	UStack_138.m_Origin.z = UVar19.z;
																	bVar3 = UnityEngine_Collider.Raycast(__this_00,&UStack_138, &UStack_f0,0.5);
																	if (bVar3) {
																		UVar19 = UnityEngine_RaycastHit.get_point(&UStack_f0);
																		UVar19 = UnityEngine_Transform.InverseTransformPoint(pUVar6,UVar19);
																		fVar14 = UVar19.z * 1000.0;
																		if (fVar14 <= fStack_188) {
																			fStack_188 = fVar14;
																		}
																	}
																	UVar19 = UnityEngine_Transform.TransformPoint(pUVar6,fVar18,y,-0.028);
																	UVar20 = UnityEngine_Transform.get_forward(pUVar6);
																	fVar16 = UVar20.z;
																	fVar15 = UVar20.y;
																	fVar14 = UVar20.x;
																	if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	fVar18 = SQRT(fVar16 * fVar16 + fVar14 * fVar14 + fVar15 * fVar15);
																	if (fVar18 <= 1e-05) {
																		pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
																		UStack_150.m_Direction.x = (pUVar11.zeroVector).x;
																		UStack_150.m_Direction.y = (pUVar11.zeroVector).y;
																		UStack_150.m_Direction.z = (pUVar11.zeroVector).z;
																	}
																	else {
																		UStack_150.m_Direction.x = -fVar14 / fVar18;
																		UStack_150.m_Direction.y = -fVar15 / fVar18;
																		UStack_150.m_Direction.z = -fVar16 / fVar18;
																	}
																	UStack_150.m_Origin.x = UVar19.x;
																	UStack_150.m_Origin.y = UVar19.y;
																	UStack_150.m_Origin.z = UVar19.z;
																	bVar3 = UnityEngine_Collider.Raycast(__this_00,&UStack_150, &UStack_120,0.5);
																	if (bVar3) {
																		UVar19 = UnityEngine_RaycastHit.get_point(&UStack_120);
																		UVar19 = UnityEngine_Transform.InverseTransformPoint(pUVar6,UVar19);
																		fVar14 = UVar19.z * 1000.0;
																		if (fStack_184 <= fVar14) {
																			fStack_184 = fVar14;
																		}
																	}
																	uVar10 = (ulong)*(uint *)(lVar9 + 0x18);
																	uVar13 = uVar13 + 1;
																} while ((long)uVar13 < (long)(int)*(uint *)(lVar9 + 0x18));
																if ((((fStack_184 != -3.4028235e+38) && (fStack_188 != 3.4028235e+38)) && (fVar14 = fStack_184 - fStack_188, 20.0 <= fVar14)) && (fVar14 <= 75.0)) {
																	__this_01 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																	UnityEngine_GameObject.ctor(__this_01, "slab");
																	iVar4 = UnityEngine_GameObject.get_layer(gun);
																	if (__this_01 == null) goto LAB_029951d0;
																	UnityEngine_GameObject.set_layer(__this_01,iVar4);
																	UnityEngine_Object.set_hideFlags(__this_01,0x34);
																	pUVar7 = UnityEngine_GameObject.get_transform(__this_01);
																	parent = UnityEngine_GameObject.get_transform(pUVar12);
																	if (pUVar7 == null) goto LAB_029951d0;
																	UnityEngine_Transform.SetParent(pUVar7,parent,false);
																	pUVar7 = UnityEngine_GameObject.get_transform(__this_01);
																	if (pUVar7 == null) goto LAB_029951d0;
																	auVar1._4_4_ = (fStack_184 + fStack_188) * 0.5 * 0.001;
																	auVar1._0_4_ = y;
																	auVar1._8_4_ = 0;
																	UnityEngine_Transform.set_localPosition(pUVar7,(UnityEngine_Vector3_o)(auVar1 << 0x20));
																	pUVar7 = UnityEngine_GameObject.get_transform(__this_01);
																	if (pUVar7 == null) goto LAB_029951d0;
																	UVar19.z = (fVar14 - (SStack_b8.Item3 + SStack_b8.Item3)) * 0.001;
																	UVar19.x = ((SStack_b8.Item2 + SStack_b8.Item2) - (SStack_b8.Item3 + SStack_b8.Item3)) * 0.001;
																	UVar19.y = 0.0050000004;
																	UnityEngine_Transform.set_localScale(pUVar7,UVar19);
																	__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_01, 

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
																	pUVar8 =  UnityEngine_Resources.GetBuiltinResource<object>("Cube.fbx", 

																										Method_UnityEngine_Resources_GetBuiltinResource<Mesh>__);
																	if (__this_02 == null) goto LAB_029951d0;
																	UnityEngine_MeshFilter.set_sharedMesh(__this_02,pUVar8);
																	__this_03 =  UnityEngine_GameObject.AddComponent<object>(__this_01, 

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
																	if (__this_03 == null) goto LAB_029951d0;
																	UnityEngine_Renderer.set_enabled(__this_03,false);
																}
															}
															fStack_194 = fStack_194 + -5.0;
														} while (SStack_b8.Item5 < fStack_194);
													}
													if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UnityEngine_Physics.set_queriesHitBackfaces(bVar2);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UnityEngine_Object.DestroyImmediate(this);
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
		LAB_029951d0:
		ThrowNullReferenceException();
	}

	public static GameObject SeatGripMag(GameObject gun)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar3;
		ulong uVar4;
		Wardraft_Network_Items_ItemPrefabLibrary_o *this;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Mesh_o *value;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_Material_o *value_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar8;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_Object_o *y;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		undefined4 uVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Object_o *pUStack_88;
		float fStack_80;
		float fStack_7c;
		undefined8 uStack_78;

		fStack_80 = 0.0;
		fStack_7c = 0.0;
		uStack_78 = 0;
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_Dev_HandPoseFit.FillHollowGrip(gun,method);
		if (gun != null) {
			x =  UnityEngine_GameObject.GetComponentInChildren<object>(gun,true, Method_UnityEngine_GameObject_GetComponentInChildren<MagazineWell>__);
			pUVar3 = UnityEngine_GameObject.get_transform(gun);
			if (pUVar3 != null) {
				pUVar3 = UnityEngine_Transform.Find(pUVar3,"Collider_Grip");
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				pUVar6 = 0x0;
				if (bVar1) {
					if (pUVar3 == null) goto LAB_029876e8;
					pUVar6 =  UnityEngine_Component.GetComponent<object>(pUVar3,  Method_UnityEngine_Component_GetComponent<BoxCollider>__);
				}
				pUStack_88 = pUVar6;
				func_0x026009b8(&pUStack_88);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (bVar1) {
					return 0x0;
				}
				if (x != null) {
					pUVar6 = x[1].monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
					pUVar6 = pUStack_88;
					if (!bVar1) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
						if (!bVar1) {
							pUVar6 = x[4].monitor;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
							if (!bVar1) {
								if (pUStack_88 != null) {
									UVar14 = UnityEngine_BoxCollider.get_size(pUStack_88);
									pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar10 = (pUVar7.oneVector).x;
									uVar11 = (pUVar7.oneVector).y;
									uVar13 = 0;
									fStack_80 = UVar14.x * 0.5 + (float)uVar10 * 0.01;
									fVar12 = UVar14.y * 0.5 + (float)uVar11 * 0.01;
									uStack_78 = CONCAT44(uStack_78._4_4_,UVar14.z * 0.5 + (pUVar7.oneVector).z * 0.01);
									fStack_7c = fVar12;
									if (x[1].monitor != null) {
										UVar14 = UnityEngine_Transform.get_position(x[1].monitor);
										if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										uVar4 = Wardraft_Dev_HandPoseFit.<SeatGripMag>g__InGrip_12_0(UVar14.x,CONCAT44(fVar12,UVar14.y),CONCAT44(uVar13,UVar14.z), &pUStack_88);
										if ((uVar4 & 1) == 0) {
											if (x[1].monitor == null) goto LAB_029876e8;
											UVar14 = UnityEngine_Transform.get_position(x[1].monitor);
											if (x[1].monitor == null) goto LAB_029876e8;
											UVar15 = UnityEngine_Transform.get_up(x[1].monitor);
											if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											uVar4 = Wardraft_Dev_HandPoseFit.<SeatGripMag>g__InGrip_12_0(UVar14.x - UVar15.x * 0.06,UVar14.y - UVar15.y * 0.06, UVar14.z - UVar15.z * 0.06,&pUStack_88);
											if ((uVar4 & 1) == 0) {
												return 0x0;
											}
										}
										this = Wardraft_Network_Items_ItemPrefabLibrary.Get();
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar1 = UnityEngine_Object.op_Equality(this,null);
										if (bVar1) {
											return 0x0;
										}
										if ((this != null) && (pWVar8 = this.items, pWVar8 != null)) {
											iVar2 = 0;
											do {
												if ((int)pWVar8.Length <= iVar2) {
													return 0x0;
												}
												pUVar6 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(this,iVar2);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
												pUVar9 = 0x0;
												if (bVar1) {
													if (pUVar6 == null) break;
													pUVar9 =  UnityEngine_GameObject.GetComponent<object>(pUVar6,  Method_UnityEngine_GameObject_GetComponent<Magazine>__);
												}
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar1 = UnityEngine_Object.op_Equality(pUVar9,null);
												if (!bVar1) {
													if (pUVar9 == null) break;
													pUVar9 = pUVar9[1].monitor;
													y = x[1].m_CachedPtr;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar1 = UnityEngine_Object.op_Inequality(pUVar9,y);
													if (!bVar1) {
														if ((pUVar6 == null) || (pUVar3 = UnityEngine_GameObject.get_transform(pUVar6), pUVar3 == null)) break;
														pUVar3 = UnityEngine_Transform.Find(pUVar3,"Model");
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar1 = UnityEngine_Object.op_Inequality(pUVar3, 0x0);
														pUVar6 = 0x0;
														if (bVar1) {
															if (pUVar3 == null) break;
															pUVar6 =  UnityEngine_Component.GetComponent<object>(pUVar3,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
														}
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
														if (bVar1) {
															return 0x0;
														}
														pUVar9 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
														UnityEngine_GameObject.ctor(pUVar9,"__FitSeatedMag");
														iVar2 = UnityEngine_GameObject.get_layer(gun);
														if (pUVar9 != null) {
															UnityEngine_GameObject.set_layer(pUVar9,iVar2);
															UnityEngine_Object.set_hideFlags(pUVar9,0x34);
															pUVar5 = UnityEngine_GameObject.get_transform(pUVar9);
															if (pUVar5 != null) {
																UnityEngine_Transform.SetParent(pUVar5,x[1].monitor,false);
																pUVar5 = UnityEngine_GameObject.get_transform(pUVar9);
																if ((pUVar3 != null) && (UVar14 = UnityEngine_Transform.get_localPosition(pUVar3), pUVar5 != null)) {
																	UnityEngine_Transform.set_localPosition(pUVar5,UVar14);
																	pUVar5 = UnityEngine_GameObject.get_transform(pUVar9);
																	value_01 = UnityEngine_Transform.get_localRotation(pUVar3);
																	if (pUVar5 != null) {
																		UnityEngine_Transform.set_localRotation(pUVar5,value_01);
																		__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar9, 

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
																		if ((pUVar6 != null) && (value = UnityEngine_MeshFilter.get_sharedMesh(pUVar6), __this_00 != null)) {
																			UnityEngine_MeshFilter.set_sharedMesh(__this_00,value);
																			__this_01 =  UnityEngine_GameObject.AddComponent<object>(pUVar9, 

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
																			__this_02 =  UnityEngine_Component.GetComponent<object>(pUVar3, 

																										Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
																			if ((__this_02 != null) && (value_00 = UnityEngine_Renderer.get_sharedMaterial(__this_02), __this_01 != null)) {
																				UnityEngine_Renderer.set_sharedMaterial(__this_01,value_00);
																				return pUVar9;
																			}
																		}
																	}
																}
															}
														}
														break;
													}
												}
												pWVar8 = this.items;
												iVar2 = iVar2 + 1;
											} while (pWVar8 != null);
										}
									}
								}
								goto LAB_029876e8;
							}
						}
					}
					return 0x0;
				}
			}
		}
		LAB_029876e8:
		ThrowNullReferenceException();
	}

	public void .ctor(GameObject item, Transform triggerMesh)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_GameObject__o *pSVar4;
		System_Collections_Generic_List_Mesh__o *__this_00;
		System_Single_array *pSVar5;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
		System_Object_array *pSVar6;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Object_o *x;
		System_String_o *pSVar8;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_MeshCollider_o *pUVar11;
		UnityEngine_Mesh_o *pUVar12;
		UnityEngine_GameObject_array *pUVar13;
		System_Collections_Generic_List_GameObject__o **ppSVar14;
		UnityEngine_Object_o *__this_02;
		uint uVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Quaternion_o UVar17;

		pSVar4 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar4, Method_System_Collections_Generic_List<GameObject>__ctor__);
		ppSVar14 = &this.colliders;
		*ppSVar14 = pSVar4;
		func_0x026009b8(ppSVar14,pSVar4);
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Mesh>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<Mesh>__ctor__);
		this.bakedMeshes = __this_00;
		func_0x026009b8(&this.bakedMeshes,__this_00);
		pSVar5 = func_0x02600adc(float___TypeInfo,3);
		this.digitGaps = pSVar5;
		func_0x026009b8();
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<Transform,_ValueTuple<bool,_float,_float>>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_ValueTuple<bool,_float,_float>>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<bool,_float,_float>>__ctor__);
		this.sections =  __this_01;
		func_0x026009b8(&this.sections,__this_01);
		System_Object.ctor(this);
		if ((item != null) && (pSVar6 = UnityEngine_GameObject.GetComponentsInChildren<object>(item,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__), pSVar6 != null)) {
			uVar1 = (uint)pSVar6.Length;
			if (0 < (int)uVar1) {
				uVar15 = 0;
				do {
					__this_02 = pSVar6[(int)uVar15];
					if (__this_02 == null) goto LAB_0298ac9c;
					pUVar7 =  UnityEngine_Component.GetComponent<object>(__this_02,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
					x =  UnityEngine_MeshFilter.get_sharedMesh(__this_02);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
						if (!bVar3) {
							pUVar7 =  UnityEngine_Component.GetComponentInParent<object>(__this_02,  Method_UnityEngine_Component_GetComponentInParent<MuzzleEffects>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (!bVar3) {
								pSVar8 = UnityEngine_Object.get_name(__this_02);
								pSVar8 = System_String.Concat("__fit_",pSVar8);
								pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(pUVar7,pSVar8);
								if (pUVar7 == null) goto LAB_0298ac9c;
								UnityEngine_GameObject.set_layer(pUVar7,0x1e);
								UnityEngine_Object.set_hideFlags(pUVar7,0x34);
								pUVar9 = UnityEngine_GameObject.get_transform(pUVar7);
								pUVar10 = UnityEngine_Component.get_transform(__this_02);
								if (pUVar10 == null) goto LAB_0298ac9c;
								UVar16 = UnityEngine_Transform.get_position(pUVar10);
								pUVar10 = UnityEngine_Component.get_transform(__this_02);
								if ((pUVar10 == null) || (UVar17 = UnityEngine_Transform.get_rotation(pUVar10), pUVar9 == null)) goto LAB_0298ac9c;
								UnityEngine_Transform.SetPositionAndRotation(pUVar9,UVar16,UVar17);
								pUVar9 = UnityEngine_GameObject.get_transform(pUVar7);
								pUVar10 = UnityEngine_Component.get_transform(__this_02);
								if ((pUVar10 == null) || (UVar16 = UnityEngine_Transform.get_lossyScale(pUVar10), pUVar9 == null)) goto LAB_0298ac9c;
								UnityEngine_Transform.set_localScale(pUVar9,UVar16);
								pUVar11 =  UnityEngine_GameObject.AddComponent<object>(pUVar7,  Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
								pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(__this_02);
								if (pUVar11 == null) goto LAB_0298ac9c;
								UnityEngine_MeshCollider.set_sharedMesh(pUVar11,pUVar12);
								pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
								pSVar4 = *ppSVar14;
								if (pSVar4 == null) goto LAB_0298ac9c;
								pUVar13 = pSVar4._items;
								pSVar4._version = pSVar4._version + 1;
								if (pUVar13 == null) goto LAB_0298ac9c;
								uVar1 = pSVar4._size;
								if (uVar1 < (uint)pUVar13.Length) {
									pSVar4._size = uVar1 + 1;
									pUVar13[(int)uVar1] = pUVar7;
									func_0x026009b8(pUVar13.m_Items + (int)uVar1,pUVar7);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar4, pUVar7, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(triggerMesh,null);
								if (bVar3) {
									pUVar9 = UnityEngine_Component.get_transform(__this_02);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar3 = UnityEngine_Object.op_Equality(pUVar9, triggerMesh);
									if (bVar3) {
										this.triggerReal = pUVar11;
										func_0x026009b8(&this.triggerReal,pUVar11);
										pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar7,"__fit_trigger");
										if (pUVar7 == null) goto LAB_0298ac9c;
										UnityEngine_GameObject.set_layer(pUVar7,0x1e);
										UnityEngine_Object.set_hideFlags(pUVar7,0x34);
										pUVar9 = UnityEngine_GameObject.get_transform(pUVar7);
										pUVar10 = UnityEngine_Component.get_transform(__this_02);
										if (pUVar10 == null) goto LAB_0298ac9c;
										UVar16 = UnityEngine_Transform.get_position(pUVar10);
										pUVar10 = UnityEngine_Component.get_transform(__this_02);
										if ((pUVar10 == null) || (UVar17 = UnityEngine_Transform.get_rotation(pUVar10), pUVar9 == null)) goto LAB_0298ac9c;
										UnityEngine_Transform.SetPositionAndRotation(pUVar9,UVar16,UVar17);
										pUVar9 = UnityEngine_GameObject.get_transform(pUVar7);
										pUVar10 = UnityEngine_Component.get_transform(__this_02);
										if ((pUVar10 == null) || (UVar16 = UnityEngine_Transform.get_lossyScale(pUVar10), pUVar9 == null)) goto LAB_0298ac9c;
										UnityEngine_Transform.set_localScale(pUVar9,UVar16);
										pUVar11 =  UnityEngine_GameObject.AddComponent<object>(pUVar7,  Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
										pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(__this_02);
										if (pUVar11 == null) goto LAB_0298ac9c;
										UnityEngine_MeshCollider.set_sharedMesh(pUVar11,pUVar12);
										UnityEngine_MeshCollider.set_convex(pUVar11,true);
										pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
										pSVar4 = *ppSVar14;
										if (pSVar4 == null) goto LAB_0298ac9c;
										pUVar13 = pSVar4._items;
										pSVar4._version = pSVar4._version + 1;
										if (pUVar13 == null) goto LAB_0298ac9c;
										uVar1 = pSVar4._size;
										if (uVar1 < (uint)pUVar13.Length) {
											pSVar4._size = uVar1 + 1;
											pUVar13[(int)uVar1] = pUVar7;
											func_0x026009b8(pUVar13.m_Items + (int)uVar1,pUVar7);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar4, pUVar7, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										this.trigger = pUVar11;
										func_0x026009b8(&this.trigger,pUVar11);
										pUVar9 = UnityEngine_GameObject.get_transform(item);
										this.gunFrame = pUVar9;
										func_0x026009b8(&this.gunFrame,pUVar9);
									}
								}
							}
						}
					}
					uVar1 = (uint)pSVar6.Length;
					uVar15 = uVar15 + 1;
				} while ((int)uVar15 < (int)uVar1);
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1c340 == (code *)0x0) {
				pcRam0000000005e1c340 = (code *)func_0x026009d0(&UNK_0118db1e /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
			}
			(*pcRam0000000005e1c340)();
			return;
		}
		LAB_0298ac9c:
		ThrowNullReferenceException();
	}

	public void Dispose()
	{
		int iVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		System_Collections_Generic_List_GameObject__o *pSVar4;
		System_Collections_Generic_List_Mesh__o *pSVar5;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		SStack_88._list = 0x0;
		SStack_88._index = 0;
		SStack_88._version = 0;
		SStack_88._current = 0x0;
		if (this.colliders != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_a0,this.colliders,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
			SStack_70._index = SStack_a0._index;
			SStack_70._version = SStack_a0._version;
			SStack_70._list = SStack_a0._list;
			SStack_70._current = SStack_a0._current;
			while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar2 = SStack_70._current, bVar3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pIVar2,null);
				if (bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.DestroyImmediate(pIVar2);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
			pSVar4 = this.colliders;
			if (pSVar4 != null) {
				iVar1 = pSVar4._size;
				pSVar4._size = 0;
				pSVar4._version = pSVar4._version + 1;
				if (0 < iVar1) {
					System_Array.Clear(pSVar4._items,0,iVar1);
				}
				if (this.bakedMeshes != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,this.bakedMeshes,  Method_System_Collections_Generic_List<Mesh>_GetEnumerator__);
					while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_88,  Method_System_Collections_Generic_List_Enumerator<Mesh>_MoveNext__), pIVar2 = SStack_88._current, bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pIVar2,null);
						if (bVar3) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(pIVar2);
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_88,  Method_System_Collections_Generic_List_Enumerator<Mesh>_Dispose__);
					pSVar5 = this.bakedMeshes;
					if (pSVar5 != null) {
						iVar1 = pSVar5._size;
						pSVar5._size = 0;
						pSVar5._version = pSVar5._version + 1;
						if (0 < iVar1) {
							System_Array.Clear(pSVar5._items,0,iVar1);
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void AddHandMesh(HandPoseFit.Hands other)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		UnityEngine_Mesh_o *__this_00;
		System_Collections_Generic_List_Mesh__o *__this_01;
		UnityEngine_Object_o *__this_02;
		UnityEngine_Transform_o *__this_03;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_MeshCollider_o *__this_04;
		System_Collections_Generic_List_GameObject__o *__this_05;
		UnityEngine_Mesh_array *pUVar4;
		UnityEngine_GameObject_array *pUVar5;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;

		__this_00 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(__this_00);
		if ((other != null) && (other.skin != null)) {
			UnityEngine_SkinnedMeshRenderer.BakeMesh(other.skin,__this_00,true);
			pMVar2 = Method_System_Collections_Generic_List<Mesh>_Add__;
			__this_01 = this.bakedMeshes;
			if (__this_01 != null) {
				pUVar4 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pUVar4 != null) {
					uVar1 = __this_01._size;
					if (uVar1 < (uint)pUVar4.Length) {
						__this_01._size = uVar1 + 1;
						pUVar4[(int)uVar1] = __this_00;
						func_0x026009b8(pUVar4.m_Items + (int)uVar1,__this_00);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_01, __this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_02,"__fit_otherhand");
					if (__this_02 != null) {
						UnityEngine_GameObject.set_layer(__this_02,0x1e);
						UnityEngine_Object.set_hideFlags(__this_02,0x34);
						__this_03 = UnityEngine_GameObject.get_transform(__this_02);
						if ((other.skin != null) && (pUVar3 = UnityEngine_Component.get_transform(other.skin), pUVar3 != null)) {
							position = UnityEngine_Transform.get_position(pUVar3);
							if ((other.skin != null) && ((pUVar3 = UnityEngine_Component.get_transform(other.skin), pUVar3 != 0x0 && (rotation = UnityEngine_Transform.get_rotation(pUVar3), __this_03 != null)))) {
								UnityEngine_Transform.SetPositionAndRotation(__this_03,position,rotation);
								__this_04 =  UnityEngine_GameObject.AddComponent<object>(__this_02,  Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
								if (__this_04 != null) {
									UnityEngine_MeshCollider.set_sharedMesh(__this_04,__this_00);
									pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
									__this_05 = this.colliders;
									if (__this_05 != null) {
										pUVar5 = __this_05._items;
										__this_05._version = __this_05._version + 1;
										if (pUVar5 != null) {
											uVar1 = __this_05._size;
											if (uVar1 < (uint)pUVar5.Length) {
												__this_05._size = uVar1 + 1;
												pUVar5[(int)uVar1] = __this_02;
												func_0x026009b8(pUVar5.m_Items + (int)uVar1,__this_02);
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(__this_05, __this_02, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
											}
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (pcRam0000000005e1c340 == (code *)0x0) {
												pcRam0000000005e1c340 = (code *)func_0x026009d0(&UNK_0118db1e /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
											}
											(*pcRam0000000005e1c340)();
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
		ThrowNullReferenceException();
	}

	public void SyncTrigger(Transform triggerMesh)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Quaternion_o UVar5;

		pUVar3 = this.trigger;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(triggerMesh,null);
			if (!bVar1) {
				if ((this.trigger != null) && (pUVar2 = UnityEngine_Component.get_transform(this.trigger), triggerMesh != null)) {
					UVar4 = UnityEngine_Transform.get_position(triggerMesh);
					UVar5 = UnityEngine_Transform.get_rotation(triggerMesh);
					if (pUVar2 != null) {
						UnityEngine_Transform.SetPositionAndRotation(pUVar2,UVar4,UVar5);
						pUVar3 = this.triggerReal;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (!bVar1) {
		LAB_0298eb94:
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pcRam0000000005e1c340 == (code *)0x0) {
								pcRam0000000005e1c340 = (code *)func_0x026009d0(&UNK_0118db1e /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
							}
							(*pcRam0000000005e1c340)();
							return;
						}
						if (this.triggerReal != null) {
							pUVar2 = UnityEngine_Component.get_transform(this.triggerReal);
							UVar4 = UnityEngine_Transform.get_position(triggerMesh);
							UVar5 = UnityEngine_Transform.get_rotation(triggerMesh);
							if (pUVar2 != null) {
								UnityEngine_Transform.SetPositionAndRotation(pUVar2,UVar4,UVar5);
								goto LAB_0298eb94;
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public float SignedDistance(Vector3 p)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		int iVar2;
		float fVar3;
		float radius;
		float fVar4;

		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		fVar3 = 0.03;
		bVar1 = UnityEngine_Physics.CheckSphere(p,0.03,0x40000000,2);
		if (bVar1) {
			radius = 0.015;
			fVar4 = 0.0;
			iVar2 = 9;
			do {
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Physics.CheckSphere(p,radius,0x40000000,2);
				if (!bVar1) {
					fVar4 = radius;
					radius = fVar3;
				}
				fVar3 = radius;
				iVar2 = iVar2 + -1;
				radius = (fVar3 + fVar4) * 0.5;
			} while (iVar2 != 0);
			bVar1 = Wardraft_Dev_HandPoseFit.Inside(this,p,method_01);
			fVar4 = -radius;
			if (!bVar1) {
				fVar4 = radius;
			}
		}
		else {
			bVar1 = Wardraft_Dev_HandPoseFit.Inside(this,p,method_00);
			fVar4 = -0.03;
			if (!bVar1) {
				fVar4 = fVar3;
			}
		}
		return fVar4;
	}

	public bool Inside(Vector3 p)
	{
		bool value;
		bool bVar1;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		ulong uVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Vector3_array *pUVar4;
		int iVar5;
		int iVar6;
		uint uVar7;
		UnityEngine_Object_o *y;
		int iVar8;
		ulong uVar9;
		undefined4 uVar10;
		float fVar11;
		undefined4 uVar12;
		float fVar13;
		undefined8 uVar14;
		float fVar15;
		float fVar16;
		float maxDistance;
		float fVar17;
		float fVar18;
		undefined8 uVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Ray_o UStack_120;
		System_Collections_Generic_List_Enumerator_T__o SStack_108;
		UnityEngine_RaycastHit_o UStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		value = UnityEngine_Physics.get_queriesHitBackfaces();
		UnityEngine_Physics.set_queriesHitBackfaces(true);
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Dev_HandPoseFit.Dirs;
		if (pUVar4 != null) {
			if ((int)pUVar4.Length < 1) {
				iVar6 = 0;
			}
			else {
				iVar6 = 0;
				uVar9 = 0;
				uVar2 = pUVar4.Length & 0xffffffff;
				do {
					if (this.colliders == null) goto LAB_02995a48;
					uVar10 = pUVar4[uVar9].x;
					uVar12 = pUVar4[uVar9].y;
					fVar17 = pUVar4[uVar9].z;
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_108,this.colliders,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
					fVar13 = SQRT(fVar17 * fVar17 + (float)uVar10 * (float)uVar10 + (float)uVar12 * (float)uVar12);
					SStack_c0._index = SStack_108._index;
					SStack_c0._version = SStack_108._version;
					SStack_c0._list = SStack_108._list;
					iVar8 = 0;
					SStack_c0._current = SStack_108._current;
					uVar19._0_4_ = (float)uVar10 / fVar13;
					uVar19._4_4_ = (float)uVar12 / fVar13;
		LAB_029957b8:
					bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__);
					if (bVar1) {
						x =  UnityEngine_GameObject.GetComponent<object>(SStack_c0._current,  Method_UnityEngine_GameObject_GetComponent<Collider>__);
						y = this.trigger;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(x,y);
						if (!bVar1) {
							maxDistance = 2.0;
							fVar15 = p.y;
							fVar16 = p.x;
							fVar18 = p.z;
							uVar7 = 0;
							while( true ) {
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								uVar14 = uVar19;
								fVar11 = fVar17 / fVar13;
								if (fVar13 <= 1e-05) {
									pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar14._0_4_ = (pUVar3.zeroVector).x;
									uVar14._4_4_ = (pUVar3.zeroVector).y;
									fVar11 = (pUVar3.zeroVector).z;
								}
								UStack_120.m_Origin.x = fVar16;
								UStack_120.m_Origin.y = fVar15;
								UStack_120.m_Origin.z = fVar18;
								UStack_120.m_Direction._0_8_ = uVar14;
								UStack_120.m_Direction.z = fVar11;
								bVar1 = UnityEngine_Collider.Raycast(x,&UStack_120,&UStack_f0,maxDistance);
								if (!bVar1) break;
								UVar20 = UnityEngine_RaycastHit.get_normal(&UStack_f0);
								iVar5 = -1;
								if (0.0 < fVar17 * UVar20.z + (float)uVar10 * UVar20.x + (float)uVar12 * UVar20.y) {
									iVar5 = 1;
								}
								iVar8 = iVar5 + iVar8;
								fVar11 = UnityEngine_RaycastHit.get_distance(&UStack_f0);
								fVar11 = fVar11 + 1e-05;
								maxDistance = maxDistance - fVar11;
								fVar16 = fVar16 + (float)uVar10 * fVar11;
								fVar15 = fVar15 + (float)uVar12 * fVar11;
								fVar18 = fVar18 + fVar17 * fVar11;
								if ((0x7e < uVar7) || (uVar7 = uVar7 + 1, maxDistance <= 0.0)) break;
							}
						}
						goto LAB_029957b8;
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
					uVar9 = uVar9 + 1;
					uVar7 = (uint)pUVar4.Length;
					uVar2 = (ulong)uVar7;
					if (0 < iVar8) {
						iVar6 = iVar6 + 1;
					}
				} while ((long)uVar9 < (long)(int)uVar7);
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.set_queriesHitBackfaces(value);
			return 2 < iVar6;
		}
		LAB_02995a48:
		ThrowNullReferenceException();
	}

	public float TriggerDistance(Vector3 p)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		x = this.trigger;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			fVar2 = 0.0;
		}
		else {
			UVar5 = UnityEngine_Collider.ClosestPoint(this.trigger,p);
			fVar4 = UVar5.x - p.x;
			fVar3 = UVar5.y - p.y;
			fVar2 = UVar5.z - p.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar2 = SQRT(fVar2 * fVar2 + fVar4 * fVar4 + fVar3 * fVar3);
		}
		return fVar2;
	}

	private static Transform GunRoot(Transform t)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar2;

		if (t != null) {
			x =  UnityEngine_Component.GetComponentInParent<object>(t,true, Method_UnityEngine_Component_GetComponentInParent<Gun>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				if (pcRam0000000005e1b2d0 == (code *)0x0) {
					pcRam0000000005e1b2d0 = (code *)func_0x026009d0(&UNK_0116cd97 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
				}
				pUVar2 = (*pcRam0000000005e1b2d0)(t);
				return pUVar2;
			}
			if (x != null) {
				if (pcRam0000000005e1ad48 == (code *)0x0) {
					pcRam0000000005e1ad48 = (code *)func_0x026009d0(&UNK_0118d537 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
				}
				pUVar2 = (*pcRam0000000005e1ad48)(x);
				return pUVar2;
			}
		}
		ThrowNullReferenceException();
	}

	public Vector3 TriggerFacePoint()
	{
		bool bVar1;
		System_String_o *pSVar2;
		UnityEngine_RaycastHit_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Collider_o *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Ray_o UStack_148;
		UnityEngine_Ray_o UStack_130;
		UnityEngine_Bounds_o UStack_118;
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_RaycastHit_o UStack_d0;

		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_100.m_UV.y = 0.0;
		UStack_100.m_Collider = 0;
		UStack_100.m_UV.x = 0.0;
		UStack_100.m_Point.z = 0.0;
		UStack_100.m_Normal.x = 0.0;
		UStack_100.m_Point.x = 0.0;
		UStack_100.m_Point.y = 0.0;
		UStack_100.m_FaceID = 0;
		UStack_100.m_Distance = 0.0;
		UStack_100.m_Normal.y = 0.0;
		UStack_100.m_Normal.z = 0.0;
		x = this.trigger;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar6 = (pUVar3.zeroVector).x;
			fVar9 = (pUVar3.zeroVector).y;
			fVar12 = (pUVar3.zeroVector).z;
			goto LAB_02996248;
		}
		if (this.trigger == null) goto LAB_02996278;
		UnityEngine_Collider.get_bounds(&UStack_118,this.trigger);
		pUVar4 = this.gunFrame;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.gunFrame == null) goto LAB_02996278;
			UVar16 = UnityEngine_Transform.get_forward(this.gunFrame);
			fVar12 = UVar16.z;
			fVar9 = UVar16.y;
			fVar6 = UVar16.x;
		}
		else {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar6 = (pUVar3.forwardVector).x;
			fVar9 = (pUVar3.forwardVector).y;
			fVar12 = (pUVar3.forwardVector).z;
		}
		pUVar4 = this.gunFrame;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.gunFrame == null) goto LAB_02996278;
			UVar16 = UnityEngine_Transform.get_up(this.gunFrame);
			fVar14 = UVar16.z;
			fVar13 = UVar16.y;
			fVar15 = UVar16.x;
		}
		else {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar15 = (pUVar3.upVector).x;
			fVar13 = (pUVar3.upVector).y;
			fVar14 = (pUVar3.upVector).z;
		}
		pUVar4 = this.gunFrame;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		pSVar2 = "";
		if (bVar1) {
			if (((this.gunFrame == null) || (pSVar2 = UnityEngine_Object.get_name(this.gunFrame), pSVar2 == null)) || (pSVar2 = System_String.Replace(pSVar2,"(Clone)",""), pSVar2 == null)) goto LAB_02996278;
			pSVar2 = System_String.Trim(pSVar2);
		}
		bVar1 = System_String.op_Equality(pSVar2,"Taiga39");
		if (bVar1) {
			pUVar5 = this.trigger;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar7 = SQRT(fVar12 * fVar12 + fVar6 * fVar6 + fVar9 * fVar9);
			if (fVar7 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar10._0_4_ = (pUVar3.zeroVector).x;
				uVar10._4_4_ = (pUVar3.zeroVector).y;
				fVar8 = (pUVar3.zeroVector).z;
			}
			else {
				fVar8 = -fVar12 / fVar7;
				uVar10._0_4_ = -fVar6 / fVar7;
				uVar10._4_4_ = -fVar9 / fVar7;
			}
			if (pUVar5 == null) goto LAB_02996278;
			UStack_130.m_Origin.x = UStack_118.m_Center.x + fVar6 * 0.05;
			UStack_130.m_Origin.y = UStack_118.m_Center.y + fVar9 * 0.05;
			UStack_130.m_Origin.z = UStack_118.m_Center.z + fVar12 * 0.05;
			UStack_130.m_Direction._0_8_ = uVar10;
			UStack_130.m_Direction.z = fVar8;
			bVar1 = UnityEngine_Collider.Raycast(pUVar5,&UStack_130,&UStack_d0,0.1);
			if (!bVar1) goto LAB_02996080;
			__this_00 = &UStack_d0;
		LAB_029961dc:
			UVar16 = UnityEngine_RaycastHit.get_point(__this_00);
			fVar12 = UVar16.z;
			fVar9 = UVar16.y;
			fVar6 = UVar16.x;
		}
		else {
		LAB_02996080:
			bVar1 = System_String.op_Equality(pSVar2,"Glock");
			if ((bVar1) || (bVar1 = System_String.op_Equality(pSVar2,"StoatA2"), bVar1))
			{
				pUVar5 = this.trigger;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar7 = SQRT(fVar12 * fVar12 + fVar6 * fVar6 + fVar9 * fVar9);
				if (fVar7 <= 1e-05) {
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar11._0_4_ = (pUVar3.zeroVector).x;
					uVar11._4_4_ = (pUVar3.zeroVector).y;
					fVar8 = (pUVar3.zeroVector).z;
				}
				else {
					fVar8 = -fVar12 / fVar7;
					uVar11._0_4_ = -fVar6 / fVar7;
					uVar11._4_4_ = -fVar9 / fVar7;
				}
				if (pUVar5 == null) goto LAB_02996278;
				fVar7 = UStack_118.m_Extents.y * 0.5;
				UStack_148.m_Origin.x = fVar6 * 0.05 + (UStack_118.m_Center.x - fVar7 * fVar15);
				UStack_148.m_Origin.y = fVar9 * 0.05 + (UStack_118.m_Center.y - fVar7 * fVar13);
				UStack_148.m_Origin.z = fVar12 * 0.05 + (UStack_118.m_Center.z - fVar7 * fVar14);
				UStack_148.m_Direction._0_8_ = uVar11;
				UStack_148.m_Direction.z = fVar8;
				bVar1 = UnityEngine_Collider.Raycast(pUVar5,&UStack_148,&UStack_100,0.1);
				if (bVar1) {
					__this_00 = &UStack_100;
					goto LAB_029961dc;
				}
			}
			UStack_118.m_Extents.y = UStack_118.m_Extents.y * 0.5;
			if (this.trigger == null) {
		LAB_02996278:
				ThrowNullReferenceException();
			}
			UVar16.z = fVar12 * 0.05 + (UStack_118.m_Center.z - UStack_118.m_Extents.y * fVar14);
			UVar16.y = fVar9 * 0.05 + (UStack_118.m_Center.y - UStack_118.m_Extents.y * fVar13);
			UVar16.x = fVar6 * 0.05 + (UStack_118.m_Center.x - UStack_118.m_Extents.y * fVar15);
			UVar16 = UnityEngine_Collider.ClosestPoint(this.trigger,UVar16);
			fVar12 = UVar16.z;
			fVar9 = UVar16.y;
			fVar6 = UVar16.x;
		}
		LAB_02996248:
		UVar17.y = fVar9;
		UVar17.x = fVar6;
		UVar17.z = fVar12;
		return UVar17;
	}

	public bool get_HasTrigger()
	{
		byte bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Collider_o *pUVar2;

		pUVar2 = this.trigger;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = FUN_0546718c(pUVar2,0);
		return (bool)(~bVar1 & 1);
	}

	public static HandPoseFit.Hands CreateHands(GameObject playerPrefab)
	{
		byte bVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Object_o *this;
		System_Object_array *pSVar6;
		Wardraft_Dev_HandPoseFit_Hands_o *__this_00;
		Wardraft_Player_PlayerModelRig_o *pWVar7;
		System_String_o *__this_01;
		UnityEngine_Transform_o *pUVar8;
		uint uVar9;
		ulong uVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		UnityEngine_Transform_o **ppUVar12;
		UnityEngine_Object_o *obj;
		ulong uVar13;
		uint uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined8 uVar17;
		float fVar18;
		undefined8 uVar19;
		UnityEngine_Bounds_o UStack_a8;

		if ((playerPrefab != null) && (pUVar3 = UnityEngine_GameObject.get_transform(playerPrefab), pUVar3 != null)) {
			pUVar3 = UnityEngine_Transform.Find(pUVar3,"PlayerModel");
			pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar4,"__PoseFitHolder");
			if (pUVar4 != null) {
				UnityEngine_Object.set_hideFlags(pUVar4,0x34);
				UnityEngine_GameObject.SetActive(pUVar4,false);
				if (pUVar3 != null) {
					pUVar5 = UnityEngine_Component.get_gameObject(pUVar3);
					pUVar3 = UnityEngine_GameObject.get_transform(pUVar4);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					this =  UnityEngine_Object.Instantiate<object>(pUVar5,pUVar3,  Method_UnityEngine_Object_Instantiate<GameObject>__);
					if (this != null) {
						UnityEngine_Object.set_name(this,"__PoseFitModel");
						UnityEngine_Object.set_hideFlags(this,0x34);
						pSVar6 = UnityEngine_GameObject.GetComponents<object>(this,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__);
						if (pSVar6 != null) {
							if (0 < (int)pSVar6.Length) {
								uVar13 = 0;
								uVar10 = pSVar6.Length & 0xffffffff;
								do {
									if (uVar10 <= uVar13) goto LAB_0298701c;
									obj = pSVar6[uVar13];
									if (obj == null) {
		LAB_02986c78:
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Object.DestroyImmediate(obj);
									}
									else {
										bVar1 = (Wardraft_Player_PlayerModelRig_TypeInfo._2).naturalAligment;
										if (((obj.klass._2).naturalAligment < bVar1) || ((obj.klass._2).typeHierarchy[(ulong)bVar1 - 1] != Wardraft_Player_PlayerModelRig_TypeInfo)) goto LAB_02986c78;
									}
									uVar9 = (uint)pSVar6.Length;
									uVar10 = (ulong)uVar9;
									uVar13 = uVar13 + 1;
								} while ((long)uVar13 < (long)(int)uVar9);
							}
							pUVar3 = UnityEngine_GameObject.get_transform(this);
							if (pUVar3 != null) {
								UnityEngine_Transform.SetParent(pUVar3,0x0,false);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.DestroyImmediate(pUVar4);
								__this_00 =  func_0x02600c80(Wardraft_Dev_HandPoseFit_Hands_TypeInfo);
								Wardraft_Dev_HandPoseFit_Hands.ctor(__this_00);
								if (__this_00 != null) {
									__this_00.root = this;
									func_0x026009b8(&__this_00.root,this);
									pWVar7 =  UnityEngine_GameObject.GetComponent<object>(this,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
									__this_00.rig = pWVar7;
									func_0x026009b8();
									pSVar6 = UnityEngine_GameObject.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<SkinnedMeshRenderer>__);
									if (pSVar6 != null) {
										uVar9 = (uint)pSVar6.Length;
										if (0 < (int)uVar9) {
											uVar14 = 0;
											uVar17 = NEON_fmov(0x40400000,4);
											do {
												if (uVar9 <= uVar14) {
		LAB_0298701c:
													ThrowIndexOutOfRangeException();
												}
												pUVar4 = pSVar6[(int)uVar14];
												if ((pUVar4 == null) || (__this_01 = UnityEngine_Object.get_name(pUVar4), __this_01 == null)) goto LAB_02987018;
												bVar2 = System_String.Contains(__this_01,"Headless");
												UnityEngine_Renderer.set_enabled(pUVar4,(bool)(~bVar2 & 1));
												pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
												uVar19._0_4_ = (pUVar11.zeroVector).x;
												uVar19._4_4_ = (pUVar11.zeroVector).y;
												fVar18 = (pUVar11.zeroVector).z;
												if (cRam0000000005e09063 == '\0') {
													func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
													cRam0000000005e09063 = '\x01';
													pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
												}
												uVar15 = (pUVar11.oneVector).x;
												uVar16 = (pUVar11.oneVector).y;
												UStack_a8.m_Extents.x = (float)uVar15 * (float)uVar17 * 0.5;
												UStack_a8.m_Extents.y = (float)uVar16 * (float)((ulong)uVar17 >> 0x20) * 0.5;
												UStack_a8.m_Extents.z = (pUVar11.oneVector).z * 3.0 * 0.5;
												UStack_a8.m_Center._0_8_ = uVar19;
												UStack_a8.m_Center.z = fVar18;
												UnityEngine_Renderer.set_localBounds(pUVar4,&UStack_a8);
												if (!bVar2) {
													__this_00.skin = pUVar4;
													func_0x026009b8(&__this_00.skin,pUVar4);
												}
												uVar9 = (uint)pSVar6.Length;
												uVar14 = uVar14 + 1;
											} while ((int)uVar14 < (int)uVar9);
										}
										pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar4,"__PoseFitTargets");
										if (pUVar4 != null) {
											UnityEngine_Object.set_hideFlags(pUVar4,0x34);
											pUVar3 = UnityEngine_GameObject.get_transform(pUVar4);
											if (pUVar3 != null) {
												pUVar5 = UnityEngine_Component.get_gameObject(pUVar3);
												__this_00.targets = pUVar5;
												func_0x026009b8();
												pUVar5 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
												UnityEngine_GameObject.ctor(pUVar5,"Head");
												if (pUVar5 != null) {
													pUVar8 = UnityEngine_GameObject.get_transform(pUVar5);
													ppUVar12 = &__this_00.head;
													*ppUVar12 = pUVar8;
													func_0x026009b8(ppUVar12,pUVar8);
													if (*ppUVar12 != null) {
														UnityEngine_Transform.SetParent(*ppUVar12,pUVar3);
														pUVar5 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
														UnityEngine_GameObject.ctor(pUVar5,"LeftController");
														if (pUVar5 != null) {
															pUVar8 = UnityEngine_GameObject.get_transform(pUVar5);
															ppUVar12 = &__this_00.l;
															*ppUVar12 = pUVar8;
															func_0x026009b8(ppUVar12,pUVar8);
															if (*ppUVar12 != null) {
																UnityEngine_Transform.SetParent(*ppUVar12,pUVar3);
																pUVar5 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																UnityEngine_GameObject.ctor(pUVar5,"RightController");
																if (pUVar5 != null) {
																	pUVar8 = UnityEngine_GameObject.get_transform(pUVar5);
																	ppUVar12 = &__this_00.r;
																	*ppUVar12 = pUVar8;
																	func_0x026009b8(ppUVar12,pUVar8);
																	if (*ppUVar12 != null) {
																		UnityEngine_Transform.SetParent(*ppUVar12,pUVar3);
																		return __this_00;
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
				}
			}
		}
		LAB_02987018:
		ThrowNullReferenceException();
	}

	public static void Pose(HandPoseFit.Hands h, HandGrabPoint point, bool left, float trigger, Nullable<Vector3> along)
	{
		long lVar1;
		long lVar2;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		bool bVar3;
		UnityEngine_Transform_o *this;
		Wardraft_Interaction_HandPose_o *pose;
		Wardraft_Player_FingerCurl_o *pWVar4;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Player_PlayerModelRig_o *__this_01;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o UVar17;
		UnityEngine_Vector3_o point_00;
		float fStack_1ac;
		float fStack_1a8;
		float fStack_1a4;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_1a0;
		undefined8 uStack_170;
		undefined8 uStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_140;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_110;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_e0;
		UnityEngine_Quaternion_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;

		UStack_a0.z = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.w = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		WStack_e0.localPosition.z = 0.0;
		WStack_e0.localRotation.x = 0.0;
		WStack_e0.localPosition.x = 0.0;
		WStack_e0.localPosition.y = 0.0;
		WStack_e0.localRotation.w = 0.0;
		WStack_e0._44_4_ = 0;
		WStack_e0.localRotation.y = 0.0;
		WStack_e0.localRotation.z = 0.0;
		WStack_e0.reference = 0x0;
		WStack_e0.active = false;
		WStack_e0._1_7_ = 0;
		if (point != null) {
			this = UnityEngine_Component.get_transform(point);
			if ((along._0_8_ & 0xff) == 0) {
				if (this == null) goto LAB_02989744;
				UVar15 = UnityEngine_Transform.get_position(this);
				fStack_1a4 = UVar15.z;
				fStack_1a8 = UVar15.y;
				fStack_1ac = UVar15.x;
			}
			else {
				if (this == null) goto LAB_02989744;
				fStack_1a4 = along.value.z;
				fStack_1a8 = along.value.y;
				fStack_1ac = along.value.x;
			}
			UVar15 = UnityEngine_Transform.get_forward(this);
			fVar14 = UVar15.z;
			fVar13 = UVar15.y;
			fVar12 = UVar15.x;
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar11 = (pUVar5.upVector).x;
			fVar10 = (pUVar5.upVector).y;
			fVar9 = (pUVar5.upVector).z;
			fVar7 = fVar9 * fVar9 + fVar11 * fVar11 + fVar10 * fVar10;
			if (UnityEngine_Mathf.Epsilon <= fVar7) {
				fVar8 = fVar14 * fVar9 + fVar12 * fVar11 + fVar13 * fVar10;
				fVar12 = fVar12 - (fVar11 * fVar8) / fVar7;
				fVar13 = fVar13 - (fVar10 * fVar8) / fVar7;
				fVar14 = fVar14 - (fVar9 * fVar8) / fVar7;
			}
			if (fVar12 * fVar12 + fVar13 * fVar13 + fVar14 * fVar14 < 0.0001) {
				UVar15 = UnityEngine_Transform.get_up(this);
				fVar14 = UVar15.z;
				fVar13 = UVar15.y;
				fVar12 = UVar15.x;
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar11 = (pUVar5.upVector).x;
				fVar10 = (pUVar5.upVector).y;
				fVar9 = (pUVar5.upVector).z;
				fVar7 = fVar9 * fVar9 + fVar11 * fVar11 + fVar10 * fVar10;
				if (UnityEngine_Mathf.Epsilon <= fVar7) {
					fVar8 = fVar14 * fVar9 + fVar12 * fVar11 + fVar13 * fVar10;
					fVar12 = fVar12 - (fVar11 * fVar8) / fVar7;
					fVar13 = fVar13 - (fVar10 * fVar8) / fVar7;
					fVar14 = fVar14 - (fVar9 * fVar8) / fVar7;
				}
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(fVar14 * fVar14 + fVar12 * fVar12 + fVar13 * fVar13);
			if (fVar9 <= 1e-05) {
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar12 = (pUVar5.zeroVector).x;
				fVar13 = (pUVar5.zeroVector).y;
				fVar14 = (pUVar5.zeroVector).z;
			}
			else {
				fVar12 = fVar12 / fVar9;
				fVar13 = fVar13 / fVar9;
				fVar14 = fVar14 / fVar9;
			}
			UVar15.y = fVar13;
			UVar15.x = fVar12;
			UVar15.z = fVar14;
			rotation = UnityEngine_Quaternion.LookRotation(UVar15,UnityEngine_Vector3.upVector);
			fVar12 = 1.0;
			if (!left) {
				fVar12 = -1.0;
			}
			if (h != null) {
				pUVar6 = h.head;
				UVar16.x = fVar12 * 0.18;
				UVar16.y = 0.3;
				UVar16.z = -0.42;
				UVar15 = UnityEngine_Quaternion.op_Multiply(rotation,UVar16);
				if (pUVar6 != null) {
					value.z = fStack_1a4 + UVar15.z;
					value.y = fStack_1a8 + UVar15.y;
					value.x = fStack_1ac + UVar15.x;
					UnityEngine_Transform.set_position(pUVar6,value);
					pUVar6 = h.head;
					UVar15 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
					if (h.head != null) {
						UVar16 = UnityEngine_Transform.get_position(h.head);
						forward.y = (fStack_1a8 + UVar15.y * 0.3) - UVar16.y;
						forward.x = (fStack_1ac + UVar15.x * 0.3) - UVar16.x;
						forward.z = (fStack_1a4 + UVar15.z * 0.3) - UVar16.z;
						UVar17 = UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
						if (pUVar6 != null) {
							UnityEngine_Transform.set_rotation(pUVar6,UVar17);
							lVar1 = 0x20;
							if (!left) {
								lVar1 = 0x28;
							}
							lVar2 = 0x28;
							if (!left) {
								lVar2 = 0x20;
							}
							__this_00 = *(UnityEngine_Transform_o **)((long)&h.klass + lVar1);
							pUVar6 = *(UnityEngine_Transform_o **)((long)&h.klass + lVar2);
							UVar17 = UnityEngine_Transform.get_rotation(this);
							if (__this_00 != null) {
								position.y = fStack_1a8;
								position.x = fStack_1ac;
								position.z = fStack_1a4;
								UnityEngine_Transform.SetPositionAndRotation(__this_00,position,UVar17);
								if (h.head != null) {
									UVar15 = UnityEngine_Transform.get_position(h.head);
									point_00.x = fVar12 * -0.25;
									point_00.y = -0.6;
									point_00.z = 0.05;
									UVar16 = UnityEngine_Quaternion.op_Multiply(rotation,point_00);
									if (pUVar6 != null) {
										position_01.z = UVar15.z + UVar16.z;
										position_01.y = UVar15.y + UVar16.y;
										position_01.x = UVar15.x + UVar16.x;
										UnityEngine_Transform.SetPositionAndRotation(pUVar6,position_01,rotation);
										if (h.rig != null) {
											method_00 = 0x0;
											Wardraft_Player_PlayerModelRig.SetLocalSources(h.rig,h.head,h.l,h.r);
											position_00.y = fStack_1a8;
											position_00.x = fStack_1ac;
											position_00.z = fStack_1a4;
											UVar15 = UnityEngine_Transform.InverseTransformPoint(this,position_00);
											if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Dev_HandPoseFit.Placement(point,left,UVar15,&UStack_a0,&UStack_b0,method_00);
											__this_01 = h.rig;
											WStack_e0.active = true;
											WStack_e0._1_7_ = 0;
											WStack_e0.localPosition.z = 0.0;
											WStack_e0.localRotation.x = 0.0;
											WStack_e0.localPosition.x = 0.0;
											WStack_e0.localPosition.y = 0.0;
											WStack_e0.localRotation.w = 0.0;
											WStack_e0._44_4_ = 0;
											WStack_e0.localRotation.y = 0.0;
											WStack_e0.localRotation.z = 0.0;
											WStack_e0.reference = this;
											func_0x026009b8((ulong)&WStack_e0 | 8,this);
											WStack_e0.localPosition.z = UStack_a0.z;
											WStack_e0.localPosition.x = UStack_a0.x;
											WStack_e0.localPosition.y = UStack_a0.y;
											WStack_e0.localRotation.z = UStack_b0.z;
											WStack_e0.localRotation.w = UStack_b0.w;
											WStack_e0.localRotation.x = UStack_b0.x;
											WStack_e0.localRotation.y = UStack_b0.y;
											WStack_110.localRotation.x = WStack_e0.localRotation.x;
											WStack_110.localPosition.z = UStack_a0.z;
											WStack_110._44_4_ = WStack_e0._44_4_;
											WStack_110.localRotation.w = WStack_e0.localRotation.w;
											WStack_110.localRotation.z = WStack_e0.localRotation.z;
											WStack_110.localRotation.y = WStack_e0.localRotation.y;
											WStack_110.reference = WStack_e0.reference;
											WStack_110.active = WStack_e0.active;
											WStack_110._1_7_ = WStack_e0._1_7_;
											WStack_110.localPosition.x = UStack_a0.x;
											WStack_110.localPosition.y = UStack_a0.y;
											if (__this_01 != null) {
												WStack_140.reference = WStack_e0.reference;
												WStack_140.active = WStack_e0.active;
												WStack_140._1_7_ = WStack_e0._1_7_;
												WStack_140.localPosition.x = UStack_a0.x;
												WStack_140.localPosition.y = UStack_a0.y;
												WStack_140._24_8_ = WStack_110._24_8_;
												WStack_140.localRotation._4_8_ = WStack_110.localRotation._4_8_;
												WStack_140._40_8_ = WStack_110._40_8_;
												Wardraft_Player_PlayerModelRig.SetHandOverride(__this_01,left,&WStack_140);
												WStack_e0.localPosition.z = 0.0;
												WStack_e0.localRotation.x = 0.0;
												WStack_e0.localPosition.x = 0.0;
												WStack_e0.localPosition.y = 0.0;
												WStack_e0.localRotation.w = 0.0;
												WStack_e0._44_4_ = 0;
												WStack_e0.localRotation.y = 0.0;
												WStack_e0.localRotation.z = 0.0;
												WStack_e0.reference = 0x0;
												WStack_e0.active = false;
												WStack_e0._1_7_ = 0;
												uStack_158 = 0;
												uStack_160 = 0;
												uStack_148 = 0;
												uStack_150 = 0;
												uStack_168 = 0;
												uStack_170 = 0;
												if (h.rig != null) {
													WStack_1a0.reference = 0x0;
													WStack_1a0.active = false;
													WStack_1a0._1_7_ = 0;
													WStack_1a0.localPosition.z = 0.0;
													WStack_1a0.localRotation.x = 0.0;
													WStack_1a0.localPosition.x = 0.0;
													WStack_1a0.localPosition.y = 0.0;
													WStack_1a0.localRotation.w = 0.0;
													WStack_1a0._44_4_ = 0;
													WStack_1a0.localRotation.y = 0.0;
													WStack_1a0.localRotation.z = 0.0;
													Wardraft_Player_PlayerModelRig.SetHandOverride(h.rig,!left,&WStack_1a0);
													pose = Wardraft_Interaction_HandGrabPoint.GetPose(point,left);
													if (h.rig != null) {
														pWVar4 = Wardraft_Player_PlayerModelRig.Fingers(h.rig,left);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar3 = UnityEngine_Object.op_Inequality(pose, 0x0);
														if (!bVar3) {
															if (h.rig == null) goto LAB_02989744;
															pose = h.rig.emptyFistPose;
														}
														if (pWVar4 != null) {
															Wardraft_Player_FingerCurl.SetHeld(pWVar4,pose,trigger);
															if ((h.rig != null) && (pWVar4 = Wardraft_Player_PlayerModelRig.Fingers(h.rig,!left), pWVar4 != null)) {
																Wardraft_Player_FingerCurl.SetEmpty(pWVar4,0.0,0.0,0.0);
																if (h.rig != null) {
																	Wardraft_Player_PlayerModelRig.SolveImmediate(h.rig);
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
			}
		}
		LAB_02989744:
		ThrowNullReferenceException();
	}

	public static void PoseBoth(HandPoseFit.Hands h, HandGrabPoint main, bool mainLeft, float trigger, HandGrabPoint support, Nullable<Vector3> supportAt)
	{
		long lVar1;
		bool bVar2;
		UnityEngine_Transform_o *this;
		Wardraft_Interaction_HandPose_o *pose;
		Wardraft_Player_FingerCurl_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Player_PlayerModelRig_o *__this_02;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_120;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_f0;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_c0;
		UnityEngine_Quaternion_o UStack_90;
		UnityEngine_Vector3_o UStack_80;
		UnityEngine_Vector3_o position;

		method_01 = supportAt.value._4_8_;
		UStack_80.z = 0.0;
		UStack_90.z = 0.0;
		UStack_90.w = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		WStack_c0.localPosition.z = 0.0;
		WStack_c0.localRotation.x = 0.0;
		WStack_c0.localPosition.x = 0.0;
		WStack_c0.localPosition.y = 0.0;
		WStack_c0.localRotation.w = 0.0;
		WStack_c0._44_4_ = 0;
		WStack_c0.localRotation.y = 0.0;
		WStack_c0.localRotation.z = 0.0;
		WStack_c0.reference = 0x0;
		WStack_c0.active = false;
		WStack_c0._1_7_ = 0;
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		Wardraft_Dev_HandPoseFit.Pose(h,main,mainLeft,trigger,(System_Nullable_Vector3__o)ZEXT816(0),method_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(support,null);
		if (bVar2) {
			return;
		}
		if (support != null) {
			this = UnityEngine_Component.get_transform(support);
			if ((supportAt._0_8_ & 0xff) == 0) {
				if (this == null) goto LAB_0299673c;
				UVar6 = UnityEngine_Transform.get_position(this);
				fVar5 = UVar6.z;
				fVar4 = UVar6.y;
				fVar3 = UVar6.x;
			}
			else {
				fVar5 = supportAt.value.z;
				fVar4 = supportAt.value.y;
				fVar3 = supportAt.value.x;
			}
			if (h != null) {
				lVar1 = 0x28;
				if (!mainLeft) {
					lVar1 = 0x20;
				}
				if (this != null) {
					__this_01 = *(UnityEngine_Transform_o **)((long)&h.klass + lVar1);
					rotation = UnityEngine_Transform.get_rotation(this);
					if (__this_01 != null) {
						bVar2 = !mainLeft;
						UVar6.y = fVar4;
						UVar6.x = fVar3;
						UVar6.z = fVar5;
						UnityEngine_Transform.SetPositionAndRotation(__this_01,UVar6,rotation);
						position.y = fVar4;
						position.x = fVar3;
						position.z = fVar5;
						UVar6 = UnityEngine_Transform.InverseTransformPoint(this,position);
						if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_HandPoseFit.Placement(support,bVar2,UVar6,&UStack_80,&UStack_90,method_00);
						__this_02 = h.rig;
						WStack_c0.active = true;
						WStack_c0._1_7_ = 0;
						WStack_c0.localPosition.z = 0.0;
						WStack_c0.localRotation.x = 0.0;
						WStack_c0.localPosition.x = 0.0;
						WStack_c0.localPosition.y = 0.0;
						WStack_c0.localRotation.w = 0.0;
						WStack_c0._44_4_ = 0;
						WStack_c0.localRotation.y = 0.0;
						WStack_c0.localRotation.z = 0.0;
						WStack_c0.reference = this;
						func_0x026009b8((ulong)&WStack_c0 | 8,this);
						WStack_c0.localPosition.z = UStack_80.z;
						WStack_c0.localPosition.x = UStack_80.x;
						WStack_c0.localPosition.y = UStack_80.y;
						WStack_c0.localRotation.z = UStack_90.z;
						WStack_c0.localRotation.w = UStack_90.w;
						WStack_c0.localRotation.x = UStack_90.x;
						WStack_c0.localRotation.y = UStack_90.y;
						WStack_f0.localRotation.x = WStack_c0.localRotation.x;
						WStack_f0.localPosition.z = UStack_80.z;
						WStack_f0._44_4_ = WStack_c0._44_4_;
						WStack_f0.localRotation.w = WStack_c0.localRotation.w;
						WStack_f0.localRotation.z = WStack_c0.localRotation.z;
						WStack_f0.localRotation.y = WStack_c0.localRotation.y;
						WStack_f0.reference = WStack_c0.reference;
						WStack_f0.active = WStack_c0.active;
						WStack_f0._1_7_ = WStack_c0._1_7_;
						WStack_f0.localPosition.x = UStack_80.x;
						WStack_f0.localPosition.y = UStack_80.y;
						if (__this_02 != null) {
							WStack_120.reference = WStack_c0.reference;
							WStack_120.active = WStack_c0.active;
							WStack_120._1_7_ = WStack_c0._1_7_;
							WStack_120.localPosition.x = UStack_80.x;
							WStack_120.localPosition.y = UStack_80.y;
							WStack_120._24_8_ = WStack_f0._24_8_;
							WStack_120.localRotation._4_8_ = WStack_f0.localRotation._4_8_;
							WStack_120._40_8_ = WStack_f0._40_8_;
							Wardraft_Player_PlayerModelRig.SetHandOverride(__this_02,bVar2,&WStack_120);
							pose = Wardraft_Interaction_HandGrabPoint.GetPose(support,bVar2);
							if (h.rig != null) {
								__this_00 = Wardraft_Player_PlayerModelRig.Fingers(h.rig,bVar2);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(pose,null);
								if (!bVar2) {
									if (h.rig == null) goto LAB_0299673c;
									pose = h.rig.emptyFistPose;
								}
								if (__this_00 != null) {
									Wardraft_Player_FingerCurl.SetHeld(__this_00,pose,0.0);
									if (h.rig != null) {
										Wardraft_Player_PlayerModelRig.SolveImmediate(h.rig);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_0299673c:
		ThrowNullReferenceException();
	}

	public static void Placement(HandGrabPoint point, bool left, Vector3 localAlong, out Vector3 localPos, out Quaternion localRot)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o pinchWorld;
		UnityEngine_Quaternion_o UVar2;

		if (point != null) {
			if (point.keepControllerRotation == false) {
				UVar1 = Wardraft_Interaction_HandGrabPoint.GetPosition(point,left);
				localPos.x = localAlong.x + UVar1.x;
				localPos.y = localAlong.y + UVar1.y;
				localPos.z = localAlong.z + UVar1.z;
				UVar2 = Wardraft_Interaction_HandGrabPoint.GetRotation(point,left);
				localRot.x = UVar2.x;
				localRot.y = UVar2.y;
				localRot.z = UVar2.z;
				localRot.w = UVar2.w;
			}
			else {
				UVar2 = Wardraft_Interaction_HandGrabPoint.GetRotation(point,left);
				UVar1 = Wardraft_Interaction_HandGrabPoint.GetPosition(point,left);
				pinchWorld.x = localAlong.x + UVar1.x;
				pinchWorld.y = localAlong.y + UVar1.y;
				pinchWorld.z = localAlong.z + UVar1.z;
				Wardraft_Interaction_HandGrabPoint.PinchPose(point,left,pinchWorld,UVar2,UVar2,1.0,localPos,localRot);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public Vector3 PinchCenter(HandPoseFit.Hands h, bool left)
	{
		Wardraft_Player_FingerCurl_o *pWVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Transform_array *pUVar2;
		UnityEngine_Transform_array *pUVar3;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;

		if ((((h != null) && (h.rig != null)) && (pWVar1 = Wardraft_Player_PlayerModelRig.Fingers(h.rig,left), pWVar1 != null)) && (pUVar2 = pWVar1.thumb, pUVar2 != null)) {
			if ((int)pUVar2.Length == 0) {
		LAB_02994478:
				ThrowIndexOutOfRangeException();
			}
			pUVar3 = pWVar1.index;
			if (pUVar3 != null) {
				if ((int)pUVar3.Length == 0) goto LAB_02994478;
				pUVar4 = *(UnityEngine_Transform_o **) ((long)pUVar2.m_Items + ((long)((pUVar2.Length << 0x20) + -0x100000000) >> 0x1d));
				if (pUVar4 != null) {
					__this_00 = *(UnityEngine_Transform_o **) ((long)pUVar3.m_Items + ((long)((pUVar3.Length << 0x20) + -0x100000000) >> 0x1d));
					UVar5 = UnityEngine_Transform.get_position(pUVar4);
					method_00 = extraout_x1;
					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_00;
					}
					pUVar4 = Wardraft_Dev_HandPoseFit.Tip(pUVar4,method_00);
					if (pUVar4 != null) {
						UVar6 = UnityEngine_Transform.get_position(pUVar4);
						if (__this_00 != null) {
							UVar7 = UnityEngine_Transform.get_position(__this_00);
							pUVar4 = Wardraft_Dev_HandPoseFit.Tip(__this_00,method_01);
							if (pUVar4 != null) {
								UVar8 = UnityEngine_Transform.get_position(pUVar4);
								UVar9.x = (UVar5.x + (UVar6.x - UVar5.x) * 0.55 + UVar7.x + (UVar8.x - UVar7.x) * 0.55) * 0.5;
								UVar9.z = (UVar5.z + (UVar6.z - UVar5.z) * 0.55 + UVar7.z + (UVar8.z - UVar7.z) * 0.55) * 0.5;
								UVar9.y = (UVar5.y + (UVar6.y - UVar5.y) * 0.55 + UVar7.y + (UVar8.y - UVar7.y) * 0.55) * 0.5;
								return UVar9;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static float PinchOpening(HandPoseFit.Hands h, bool left)
	{
		bool bVar1;
		bool bVar2;
		Wardraft_Player_FingerCurl_o *pWVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Transform_array *pUVar5;
		UnityEngine_Transform_array *pUVar6;
		UnityEngine_Transform_o *this;
		UnityEngine_Transform_o *__this_00;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		float afStack_28 [2];

		afStack_28[0] = 0.0;
		afStack_28[1] = 0.0;
		if ((((h != null) && (h.rig != null)) && (pWVar3 = Wardraft_Player_PlayerModelRig.Fingers(h.rig,left), pWVar3 != null)) && (pUVar5 = pWVar3.thumb, pUVar5 != null)) {
			if ((int)pUVar5.Length == 0) {
		LAB_029969e4:
				ThrowIndexOutOfRangeException();
			}
			pUVar6 = pWVar3.index;
			if (pUVar6 != null) {
				if ((int)pUVar6.Length == 0) goto LAB_029969e4;
				__this_00 = *(UnityEngine_Transform_o **) ((long)pUVar5.m_Items + ((long)((pUVar5.Length << 0x20) + -0x100000000) >> 0x1d));
				if (__this_00 != null) {
					this = *(UnityEngine_Transform_o **) ((long)pUVar6.m_Items + ((long)((pUVar6.Length << 0x20) + -0x100000000) >> 0x1d));
					UVar12 = UnityEngine_Transform.get_position(__this_00);
					method_00 = extraout_x1;
					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_00;
					}
					pUVar4 = Wardraft_Dev_HandPoseFit.Tip(__this_00,method_00);
					if (pUVar4 != null) {
						UVar13 = UnityEngine_Transform.get_position(pUVar4);
						if (this != null) {
							UVar14 = UnityEngine_Transform.get_position(this);
							pUVar4 = Wardraft_Dev_HandPoseFit.Tip(this,method_01);
							if (pUVar4 != null) {
								UVar15 = UnityEngine_Transform.get_position(pUVar4);
								if (h.radius != null) {
									bVar1 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( h.radius,__this_00,afStack_28 + 1,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
									if (h.radius != null) {
										fVar8 = afStack_28[1];
										bVar2 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( h.radius,this,afStack_28,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
										fVar7 = afStack_28[0];
										fVar11 = (UVar12.y + (UVar13.y - UVar12.y) * 0.55) - (UVar14.y + (UVar15.y - UVar14.y) * 0.55);
										fVar9 = (UVar12.z + (UVar13.z - UVar12.z) * 0.55) - (UVar14.z + (UVar15.z - UVar14.z) * 0.55);
										fVar10 = (UVar12.x + (UVar13.x - UVar12.x) * 0.55) - (UVar14.x + (UVar15.x - UVar14.x) * 0.55);
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if (!bVar2) {
											fVar7 = 0.008;
										}
										if (!bVar1) {
											fVar8 = 0.008;
										}
										return ((SQRT(fVar9 * fVar9 + fVar10 * fVar10 + fVar11 * fVar11) - fVar8) - fVar7) * 1000.0;
									}
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void ConvertToControllerPinch(HandGrabPoint point, bool left, Vector3 targetLocal)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Quaternion_o UVar9;
		UnityEngine_Vector3_o point_00;

		fVar6 = targetLocal.z;
		fVar4 = targetLocal.y;
		fVar2 = targetLocal.x;
		if (left) {
			if (point == null) {
		LAB_02996ad4:
				ThrowNullReferenceException();
			}
			bVar1 = point.customLeftHand == false;
		}
		else {
			if (point == null) goto LAB_02996ad4;
			bVar1 = true;
		}
		UVar8 = Wardraft_Interaction_HandGrabPoint.GetPosition(point,left);
		UVar9 = Wardraft_Interaction_HandGrabPoint.GetRotation(point,left);
		UVar9 = UnityEngine_Quaternion.Inverse(UVar9);
		point_00.x = fVar2 - UVar8.x;
		point_00.y = fVar4 - UVar8.y;
		point_00.z = fVar6 - UVar8.z;
		UVar8 = UnityEngine_Quaternion.op_Multiply(UVar9,point_00);
		fVar7 = UVar8.z;
		fVar5 = UVar8.y;
		fVar3 = UVar8.x;
		if (bVar1) {
			bVar1 = point.customLeftHand;
			(point.pinchPoint).x = fVar3;
			(point.pinchPoint).y = fVar5;
			(point.pinchPoint).z = fVar7;
			(point.positionOffset).x = fVar2;
			(point.positionOffset).y = fVar4;
			(point.positionOffset).z = fVar6;
			if (bVar1 == false) {
				(point.leftPinchPoint).x = -fVar3;
				(point.leftPinchPoint).y = fVar5;
				(point.leftPinchPoint).z = fVar7;
			}
		}
		else {
			(point.leftPinchPoint).x = fVar3;
			(point.leftPinchPoint).y = fVar5;
			(point.leftPinchPoint).z = fVar7;
			(point.leftPositionOffset).x = fVar2;
			(point.leftPositionOffset).y = fVar4;
			(point.leftPositionOffset).z = fVar6;
		}
		point.keepControllerRotation = true;
		return;
	}

	public Vector3 MeasurePinchPoint(HandPoseFit.Hands h, HandGrabPoint point, bool left)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Interaction_HandPose_o *pose;
		Wardraft_Player_FingerCurl_o *__this_01;
		Wardraft_Dev_HandPoseFit_o *__this_02;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar2;
		UnityEngine_Quaternion_StaticFields *pUVar3;
		Wardraft_Player_PlayerModelRig_o *__this_03;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		UnityEngine_Vector3_o UVar8;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_d0;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_a0;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_70;

		if ((point != null) && (__this_00 = UnityEngine_Component.get_transform(point), h != null)) {
			__this_03 = h.rig;
			WStack_70.localPosition.z = 0.0;
			WStack_70.localRotation.x = 0.0;
			WStack_70.localPosition.x = 0.0;
			WStack_70.localPosition.y = 0.0;
			WStack_70.localRotation.w = 0.0;
			WStack_70._44_4_ = 0;
			WStack_70.localRotation.y = 0.0;
			WStack_70.localRotation.z = 0.0;
			WStack_70.active = true;
			WStack_70._1_7_ = 0;
			WStack_70.reference = __this_00;
			func_0x026009b8((ulong)&WStack_70 | 8,__this_00);
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			WStack_70.localPosition.x = (pUVar2.zeroVector).x;
			WStack_70.localPosition.y = (pUVar2.zeroVector).y;
			WStack_70.localPosition.z = (pUVar2.zeroVector).z;
			pUVar3 = UnityEngine_Quaternion_TypeInfo.static_fields;
			uVar6 = (pUVar3.identityQuaternion).z;
			uVar7 = (pUVar3.identityQuaternion).w;
			uVar4 = (pUVar3.identityQuaternion).x;
			uVar5 = (pUVar3.identityQuaternion).y;
			WStack_a0.localRotation.x = (float)uVar4;
			WStack_a0.localPosition.z = WStack_70.localPosition.z;
			WStack_a0._44_4_ = WStack_70._44_4_;
			WStack_a0.localRotation.w = (float)uVar7;
			WStack_a0.localRotation.z = (float)uVar6;
			WStack_a0.localRotation.y = (float)uVar5;
			WStack_a0.reference = WStack_70.reference;
			WStack_a0.active = WStack_70.active;
			WStack_a0._1_7_ = WStack_70._1_7_;
			WStack_a0.localPosition.x = WStack_70.localPosition.x;
			WStack_a0.localPosition.y = WStack_70.localPosition.y;
			WStack_70.localRotation.x = (float)uVar4;
			WStack_70.localRotation.y = (float)uVar5;
			WStack_70.localRotation.z = (float)uVar6;
			WStack_70.localRotation.w = (float)uVar7;
			if (__this_03 != null) {
				method_00 = 0x0;
				WStack_d0.reference = WStack_70.reference;
				WStack_d0.active = WStack_70.active;
				WStack_d0._1_7_ = WStack_70._1_7_;
				WStack_d0.localPosition.x = WStack_70.localPosition.x;
				WStack_d0.localPosition.y = WStack_70.localPosition.y;
				WStack_d0._24_8_ = WStack_a0._24_8_;
				WStack_d0.localRotation._4_8_ = WStack_a0.localRotation._4_8_;
				WStack_d0._40_8_ = WStack_a0._40_8_;
				Wardraft_Player_PlayerModelRig.SetHandOverride(__this_03,left,&WStack_d0);
				pose = Wardraft_Interaction_HandGrabPoint.GetPose(point,left);
				if (h.rig != null) {
					__this_01 = Wardraft_Player_PlayerModelRig.Fingers(h.rig,left);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pose,null);
					if (!bVar1) {
						if (h.rig == null) goto LAB_02996cd4;
						pose = h.rig.emptyFistPose;
					}
					if (__this_01 != null) {
						Wardraft_Player_FingerCurl.SetHeld(__this_01,pose,0.0);
						if (h.rig != null) {
							Wardraft_Player_PlayerModelRig.SolveImmediate(h.rig);
							UVar8 = Wardraft_Dev_HandPoseFit.PinchCenter(__this_02,h,left,method_00);
							if (__this_00 != null) {
								UVar8 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar8);
								return UVar8;
							}
						}
					}
				}
			}
		}
		LAB_02996cd4:
		ThrowNullReferenceException();
	}

	public HandPoseFit.PinchResult EvaluatePinch(HandPoseFit.Hands h, HandGrabPoint point, bool left, Vector3 targetWorld)
	{
		bool bVar1;
		Wardraft_Player_FingerCurl_o *pWVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Dev_HandPoseFit_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar4;
		MethodInfo *method_03;
		MethodInfo *in_x5;
		UnityEngine_Transform_array *pUVar5;
		UnityEngine_Transform_array *pUVar6;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o p;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Dev_HandPoseFit_Result_o WStack_118;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		System_String_o *pSStack_a8;
		float afStack_58 [2];

		afStack_58[0] = 0.0;
		afStack_58[1] = 0.0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		pSStack_a8 = 0x0;
		uStack_b0 = 0;
		if ((((h != null) && (h.rig != null)) && (pWVar2 = Wardraft_Player_PlayerModelRig.Fingers(h.rig,left), pWVar2 != null)) && (pUVar5 = pWVar2.thumb, pUVar5 != null)) {
			if ((int)pUVar5.Length == 0) {
		LAB_02997134:
				ThrowIndexOutOfRangeException();
			}
			pUVar6 = pWVar2.index;
			if (pUVar6 != null) {
				if ((int)pUVar6.Length == 0) goto LAB_02997134;
				pUVar7 = *(UnityEngine_Transform_o **) ((long)pUVar5.m_Items + ((long)((pUVar5.Length << 0x20) + -0x100000000) >> 0x1d));
				if (pUVar7 != null) {
					__this_01 = *(UnityEngine_Transform_o **) ((long)pUVar6.m_Items + ((long)((pUVar6.Length << 0x20) + -0x100000000) >> 0x1d));
					UVar11 = UnityEngine_Transform.get_position(pUVar7);
					pMVar4 = extraout_x1;
					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_00;
					}
					pUVar3 = Wardraft_Dev_HandPoseFit.Tip(pUVar7,pMVar4);
					if (pUVar3 != null) {
						UVar12 = UnityEngine_Transform.get_position(pUVar3);
						if (__this_01 != null) {
							UVar13 = UnityEngine_Transform.get_position(__this_01);
							pUVar3 = Wardraft_Dev_HandPoseFit.Tip(__this_01,method_00);
							if (pUVar3 != null) {
								UVar14 = UnityEngine_Transform.get_position(pUVar3);
								if (h.radius != null) {
									bVar1 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( h.radius,pUVar7,afStack_58 + 1,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
									fVar9 = afStack_58[1];
									if (!bVar1) {
										fVar9 = 0.008;
									}
									if (h.radius != null) {
										bVar1 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( h.radius,__this_01,afStack_58,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
										fVar10 = afStack_58[0];
										if (!bVar1) {
											fVar10 = 0.008;
										}
										method_03 = 0x2;
										pMVar4 = (ulong)left;
										Wardraft_Dev_HandPoseFit.Evaluate(&WStack_118,this,h,left,2,1.0,0x0,in_x5);
										uStack_b8 = 0;
										uStack_c0 = 0;
										pSStack_a8 = 0x0;
										uStack_b0 = 0;
										if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar8 = Wardraft_Dev_HandPoseFit.PinchOpening(h,left,pMVar4);
										uStack_c0 = CONCAT44(uStack_c0._4_4_,fVar8);
										p.y = UVar11.y + (UVar12.y - UVar11.y) * 0.55;
										p.x = UVar11.x + (UVar12.x - UVar11.x) * 0.55;
										p.z = UVar11.z + (UVar12.z - UVar11.z) * 0.55;
										fVar8 = Wardraft_Dev_HandPoseFit.SignedDistance(this,p,method_01);
										uStack_c0 = CONCAT44((fVar8 - fVar9) * 1000.0,(undefined4)uStack_c0);
										UVar11.y = UVar13.y + (UVar14.y - UVar13.y) * 0.55;
										UVar11.x = UVar13.x + (UVar14.x - UVar13.x) * 0.55;
										UVar11.z = UVar13.z + (UVar14.z - UVar13.z) * 0.55;
										fVar9 = Wardraft_Dev_HandPoseFit.SignedDistance(this,UVar11,method_02);
										uStack_b8 = CONCAT44(WStack_118.maxClipMm,(fVar9 - fVar10) * 1000.0);
										pSStack_a8 = WStack_118.clipWhere;
										func_0x026009b8(&pSStack_a8,WStack_118.clipWhere);
										if (point != null) {
											pUVar7 = UnityEngine_Component.get_transform(point);
											if (h.rig != null) {
												rotation = Wardraft_Player_PlayerModelRig.HandAnatomyRotation(h.rig,left);
												UVar11 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3. forwardVector);
												if (pUVar7 != null) {
													UVar11 = UnityEngine_Transform.InverseTransformDirection(pUVar7,UVar11);
													uStack_b0 = CONCAT44(uStack_b0._4_4_,UVar11.z);
													UVar11 = Wardraft_Dev_HandPoseFit.PinchCenter(__this_00,h,left,method_03);
													fVar8 = UVar11.x - targetWorld.x;
													fVar10 = UVar11.y - targetWorld.y;
													fVar9 = UVar11.z - targetWorld.z;
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													__return_storage_ptr__.indexGapMm = (float)(undefined4)uStack_b8;
													__return_storage_ptr__.clipMm = (float)uStack_b8._4_4_;
													__return_storage_ptr__.openingMm = (float)(undefined4)uStack_c0;
													__return_storage_ptr__.thumbGapMm = (float)uStack_c0._4_4_;
													__return_storage_ptr__.clipWhere = pSStack_a8;
													__return_storage_ptr__.forwardZ = (float)(undefined4)uStack_b0;
													__return_storage_ptr__.centreToTargetMm = SQRT(fVar9 * fVar9 + fVar8 * fVar8 + fVar10 * fVar10) * 1000.0;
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
		ThrowNullReferenceException();
	}

	public HandPoseFit.PinchResult FitControllerPinch(HandPoseFit.Hands h, HandGrabPoint point, bool left, Vector3 targetLocal, float openingMm, Vector3[] rotSeeds, StringBuilder log)
	{
		Wardraft_Dev_HandPoseFit_o **ppWVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		System_String_o **ppSVar5;
		UnityEngine_Vector3_o *pUVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		Wardraft_Dev_HandPoseFit_Hands_o *h_00;
		Wardraft_Interaction_HandGrabPoint_o *point_00;
		byte bVar9;
		bool bVar10;
		bool bVar11;
		Wardraft_Interaction_HandPose_o *p;
		UnityEngine_Transform_o *__this_00;
		System_Array_o *array;
		long lVar12;
		System_Object_array *args;
		Il2CppObject *pIVar13;
		undefined8 uVar14;
		System_IndexOutOfRangeException_o *__this_01;
		System_String_o *pSVar15;
		MethodInfo **ppMVar16;
		Wardraft_Interaction_FingerPose_o *v;
		MethodInfo *pMVar17;
		System_Text_StringBuilder_o *method_00;
		int iVar18;
		int iVar19;
		uint uVar20;
		ulong uVar21;
		ulong uVar22;
		UnityEngine_Vector3_StaticFields *pUVar23;
		int iVar24;
		ulong uVar25;
		float *pfVar26;
		System_String_o *pSVar27;
		uint uVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		UnityEngine_Vector3_o UVar39;
		float fStack_1cc;
		float fStack_1bc;
		Wardraft_Interaction_FingerPose_o WStack_1b8;
		Wardraft_Interaction_FingerPose_o WStack_1a0;
		Wardraft_Interaction_FingerPose_o WStack_188;
		Wardraft_Interaction_FingerPose_o WStack_170;
		Wardraft_Interaction_FingerPose_o WStack_158;
		undefined1 auStack_140 [8];
		undefined8 uStack_138;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_130;
		undefined8 uStack_128;
		float fStack_120;
		float fStack_11c;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		Wardraft_Dev_HandPoseFit_o *pWStack_100;
		Wardraft_Dev_HandPoseFit_Hands_o *pWStack_f8;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_f0;
		System_String_o *pSStack_e8;
		Wardraft_Dev_HandPoseFit_o *pWStack_e0;
		Wardraft_Dev_HandPoseFit_Hands_o *pWStack_d8;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_d0;
		byte bStack_c8;
		byte bStack_c7;
		undefined2 uStack_c6;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		undefined1 auStack_b8 [8];
		undefined8 uStack_b0;
		undefined8 uStack_a8;

		pMVar17 = (ulong)left;
		method_00 = log;
		uStack_a8 = 0;
		uStack_b0 = 0;
		auStack_b8 = (undefined1  [8])0x0;
		fStack_c0 = 0.0;
		fStack_bc = 0.0;
		bStack_c8 = 0;
		bStack_c7 = 0;
		uStack_c6 = 0;
		fStack_c4 = 0.0;
		pWStack_d0 = 0x0;
		pWStack_d8 = 0x0;
		pWStack_f8 = 0x0;
		pWStack_100 = 0x0;
		pSStack_e8 = 0x0;
		pWStack_f0 = 0x0;
		pWStack_e0 = this;
		func_0x026009b8(&pWStack_e0,this);
		pWStack_d8 = h;
		func_0x026009b8(&pWStack_d8,h);
		pWStack_d0 = point;
		func_0x026009b8(&pWStack_d0,point);
		auStack_b8._0_4_ = openingMm;
		uStack_b0 = targetLocal._0_8_;
		uStack_a8 = CONCAT44(uStack_a8._4_4_,targetLocal.z);
		bStack_c8 = left;
		if (pWStack_d0 != null) {
			p = Wardraft_Interaction_HandGrabPoint.GetPose(pWStack_d0,left);
			ppWVar1 = (Wardraft_Dev_HandPoseFit_o **)0x0;
			if ((bStack_c8 & 1) != 0) {
				ppWVar1 = &pWStack_e0;
			}
			if ((bStack_c8 & 1) == 0) {
				bStack_c7 = 0;
				if (pWStack_d0 == null) goto LAB_02997da8;
			}
			else {
				if (pWStack_d0 == null) goto LAB_02997da8;
				*(bool *)((long)ppWVar1 + 0x19) = pWStack_d0.customLeftHand;
			}
			pWStack_d0.keepControllerRotation = true;
			pWStack_d0.pinchWidth = (float)auStack_b8._0_4_ * 0.001;
			uStack_108._0_4_ = (float)uStack_a8;
			if ((bStack_c7 & 1) == 0) {
				(pWStack_d0.positionOffset).x = (float)uStack_b0;
				(pWStack_d0.positionOffset).y = uStack_b0._4_4_;
				(pWStack_d0.positionOffset).z = (float)uStack_108;
			}
			else {
				(pWStack_d0.leftPositionOffset).x = (float)uStack_b0;
				(pWStack_d0.leftPositionOffset).y = uStack_b0._4_4_;
				(pWStack_d0.leftPositionOffset).z = (float)uStack_108;
			}
			_fStack_120 = CONCAT44(fStack_bc,fStack_c0);
			uStack_128 =  CONCAT44(fStack_c4,CONCAT22(uStack_c6,CONCAT11(bStack_c7,bStack_c8)));
			uStack_108 = uStack_a8;
			uStack_110 = uStack_b0;
			uStack_118 = auStack_b8;
			pWStack_130 = pWStack_d0;
			uStack_138 = pWStack_d8;
			auStack_140 = (undefined1  [8])pWStack_e0;
			__this_00 = UnityEngine_Component.get_transform(pWStack_d0);
			if (__this_00 != null) {
				UVar39 = UnityEngine_Transform.TransformPoint(__this_00,(float)uStack_b0,uStack_b0._4_4_,(float)uStack_a8);
				fStack_bc = UVar39.z;
				fStack_c0 = UVar39.y;
				fStack_c4 = UVar39.x;
				uStack_138 = 0x0;
				auStack_140 = (undefined1  [8])0x0;
				pWStack_130 =  ((ulong)pWStack_130 & 0xffffffff00000000);
				Wardraft_Interaction_FingerPose.ctor(auStack_140,40.0,20.0,15.0,30.0,-30.0);
				if (p != null) {
					(p.thumb).twist = pWStack_130._0_4_;
					*(Wardraft_Dev_HandPoseFit_Hands_o **)&(p.thumb).curl.z = uStack_138;
					(p.thumb).curl.x = (float)auStack_140._0_4_;
					(p.thumb).curl.y = (float)auStack_140._4_4_;
					WStack_158.curl.x = 0.0;
					WStack_158.curl.y = 0.0;
					WStack_158.curl.z = 0.0;
					WStack_158.spread = 0.0;
					WStack_158.twist = 0.0;
					Wardraft_Interaction_FingerPose.ctor(&WStack_158,35.0,40.0,25.0,0.0,0.0);
					(p.index).twist = WStack_158.twist;
					*(undefined8 *)&(p.index).curl.z = WStack_158._8_8_;
					(p.index).curl.x = WStack_158.curl.x;
					(p.index).curl.y = WStack_158.curl.y;
					(p.indexPulled).twist = WStack_158.twist;
					*(undefined8 *)&(p.indexPulled).curl.z = WStack_158._8_8_;
					(p.indexPulled).curl.x = WStack_158.curl.x;
					(p.indexPulled).curl.y = WStack_158.curl.y;
					WStack_170.curl.x = 0.0;
					WStack_170.curl.y = 0.0;
					WStack_170.curl.z = 0.0;
					WStack_170.spread = 0.0;
					WStack_170.twist = 0.0;
					Wardraft_Interaction_FingerPose.ctor(&WStack_170,80.0,95.0,70.0,10.0,0.0);
					(p.grip).twist = WStack_170.twist;
					*(undefined8 *)&(p.grip).curl.z = WStack_170._8_8_;
					(p.grip).curl.x = WStack_170.curl.x;
					(p.grip).curl.y = WStack_170.curl.y;
					auStack_b8[4] = 0;
					if (pWStack_d0 != null) {
						bVar10 = bStack_c7 != 0;
						lVar12 = 0x34;
						if (bVar10) {
							lVar12 = 0x5c;
						}
						lVar2 = 0x38;
						if (bVar10) {
							lVar2 = 0x60;
						}
						lVar3 = 0x3c;
						if (bVar10) {
							lVar3 = 100;
						}
						if (rotSeeds != null) {
							fVar34 = *(float *)((long)&pWStack_d0.klass + lVar3);
							fVar35 = *(float *)((long)&pWStack_d0.klass + lVar2);
							fVar36 = *(float *)((long)&pWStack_d0.klass + lVar12);
							if (0 < (int)rotSeeds.Length) {
								uVar25 = 0;
								uVar21 = rotSeeds.Length & 0xffffffff;
								pfVar26 = &rotSeeds[0].z;
								fVar37 = 3.4028235e+38;
								do {
									if (uVar21 <= uVar25) goto LAB_02997d5c;
									fVar29 = pfVar26[-1];
									fVar33 = *pfVar26;
									if ((bStack_c7 & 1) != 0) {
										fVar29 = -pfVar26[-1];
										fVar33 = -*pfVar26;
									}
									if ((this == null) || (pWStack_d0 == null)) goto LAB_02997da8;
									if (bStack_c7 == 0) {
										pUVar6 = &pWStack_d0.rotationOffset;
										(pWStack_d0.rotationOffset).x = ((pfVar26 + -2)).x;
										(pWStack_d0.rotationOffset).y = fVar29;
									}
									else {
										(pWStack_d0.leftRotationOffset).x = ((pfVar26 + -2)).x;
										(pWStack_d0.leftRotationOffset).y = fVar29;
										pUVar6 = &pWStack_d0.leftRotationOffset;
									}
									pUVar6.z = fVar33;
									fVar29 = (float)Wardraft_Dev_HandPoseFit.<FitControllerPinch>g__Cost_47_0(this,&pWStack_e0);
									if (fVar29 < fVar37) {
										if (pWStack_d0 == null) goto LAB_02997da8;
										bVar10 = bStack_c7 != 0;
										lVar12 = 0x34;
										if (bVar10) {
											lVar12 = 0x5c;
										}
										lVar2 = 0x38;
										if (bVar10) {
											lVar2 = 0x60;
										}
										lVar3 = 0x3c;
										if (bVar10) {
											lVar3 = 100;
										}
										fVar34 = *(float *)((long)&pWStack_d0.klass + lVar3);
										fVar35 = *(float *)((long)&pWStack_d0.klass + lVar2);
										fVar36 = *(float *)((long)&pWStack_d0.klass + lVar12);
										fVar37 = fVar29;
									}
									uVar28 = (uint)rotSeeds.Length;
									uVar21 = (ulong)uVar28;
									uVar25 = uVar25 + 1;
									pfVar26 = pfVar26 + 3;
								} while ((long)uVar25 < (long)(int)uVar28);
							}
							if (pWStack_d0 != null) {
								if (bStack_c7 == 0) {
									(pWStack_d0.rotationOffset).x = fVar36;
									(pWStack_d0.rotationOffset).y = fVar35;
									pUVar6 = &pWStack_d0.rotationOffset;
								}
								else {
									(pWStack_d0.leftRotationOffset).x = fVar36;
									(pWStack_d0.leftRotationOffset).y = fVar35;
									pUVar6 = &pWStack_d0.leftRotationOffset;
								}
								pUVar6.z = fVar34;
								auStack_b8[4] = 1;
								fStack_1cc = (float)Wardraft_Dev_HandPoseFit.<FitControllerPinch>g__Cost_47_0(this,&pWStack_e0);
								array = func_0x02600adc(float___TypeInfo,5);
								v = 0x0;
								System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_486A7EA1ED6E93D8921924B3D6F1619C5F3805A32006EEB6D2A6279FF771B7F1);
								if (array != null) {
									if (0 < (int)*(ulong *)(array + 0x18)) {
										uVar25 = 0;
										uVar21 = *(ulong *)(array + 0x18) & 0xffffffff;
										do {
											if (uVar21 <= uVar25) goto LAB_02997d5c;
											fVar34 = *(float *)(array + uVar25 * 4 + 0x20);
											iVar18 = 0;
											do {
												if (iVar18 == 0xf) break;
												iVar18 = iVar18 + 1;
												bVar10 = false;
												iVar24 = 0;
												do {
													lVar12 = func_0x02600adc(float___TypeInfo,2);
													if (lVar12 == 0) goto LAB_02997da8;
													iVar19 = (int)*(ulong *)(lVar12 + 0x18);
													if ((iVar19 == 0) || (*(undefined4 *)(lVar12 + 0x20) = 0x3f800000, iVar19 == 1)) goto LAB_02997d5c;
													*(undefined4 *)(lVar12 + 0x24) = 0xbf800000;
													if (0 < iVar19) {
														uVar21 = 0;
														uVar22 = *(ulong *)(lVar12 + 0x18) & 0xffffffff;
														do {
															if (uVar22 <= uVar21) goto LAB_02997d5c;
															if (pWStack_d0 == null) goto LAB_02997da8;
															bVar11 = bStack_c7 != 0;
															lVar2 = 0x34;
															if (bVar11) {
																lVar2 = 0x5c;
															}
															lVar3 = 0x38;
															if (bVar11) {
																lVar3 = 0x60;
															}
															lVar4 = 0x3c;
															if (bVar11) {
																lVar4 = 100;
															}
															fVar35 = *(float *)(lVar12 + 0x20 + uVar21 * 4);
															fVar37 = *(float *)((long)&pWStack_d0.klass + lVar4);
															fVar29 = *(float *)((long)&pWStack_d0.klass + lVar3);
															fVar36 = *(float *)((long)&pWStack_d0.klass + lVar2);
															fVar35 = fVar34 * fVar35;
															pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
															fVar32 = (pUVar23.zeroVector).y;
															fVar30 = (pUVar23.zeroVector).z;
															fVar33 = fVar35;
															fVar31 = fVar30;
															if (((iVar24 != 0) && (fVar33 = (pUVar23.zeroVector).x, fVar31 = fVar35, iVar24 != 2)) && (fVar32 = fVar35, fVar31 = fVar30, iVar24 != 1)) {
																func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
																__this_01 = func_0x02600c80();
																pSVar15 = func_0x02600a20(&"Invalid Vector3 index!");
																System_IndexOutOfRangeException.ctor(__this_01,pSVar15);
																ppMVar16 = &Method_UnityEngine_Vector3_set_Item__;
		LAB_02997d98:
																uVar14 = func_0x02600a20(ppMVar16);
																FUN_02600b5c(__this_01,uVar14);
															}
															if (pWStack_d0 == null) goto LAB_02997da8;
															if (bStack_c7 == 0) {
																(pWStack_d0.rotationOffset).x = fVar36 + fVar33;
																(pWStack_d0.rotationOffset).y = fVar29 + fVar32;
																pUVar6 = &pWStack_d0.rotationOffset;
															}
															else {
																(pWStack_d0.leftRotationOffset).x = fVar36 + fVar33;
																(pWStack_d0.leftRotationOffset).y = fVar29 + fVar32;
																pUVar6 = &pWStack_d0.leftRotationOffset;
															}
															pUVar6.z = fVar37 + fVar31;
															fVar35 = (float)Wardraft_Dev_HandPoseFit.<FitControllerPinch>g__Cost_47_0(this,&pWStack_e0);
															if (fStack_1cc + -0.001 <= fVar35) {
																if (pWStack_d0 == null) goto LAB_02997da8;
																if (bStack_c7 == 0) {
																	(pWStack_d0.rotationOffset).x = fVar36;
																	(pWStack_d0.rotationOffset).y = fVar29;
																	pUVar6 = &pWStack_d0.rotationOffset;
																}
																else {
																	(pWStack_d0.leftRotationOffset).x = fVar36;
																	(pWStack_d0.leftRotationOffset).y = fVar29;
																	pUVar6 = &pWStack_d0.leftRotationOffset;
																}
																pUVar6.z = fVar37;
															}
															else {
																bVar10 = true;
																fStack_1cc = fVar35;
															}
															uVar22 = (ulong)*(uint *)(lVar12 + 0x18);
															uVar21 = uVar21 + 1;
														} while ((long)uVar21 < (long)(int)*(uint *)(lVar12 + 0x18));
													}
													iVar24 = iVar24 + 1;
												} while (iVar24 != 3);
												iVar24 = 0;
												do {
													uVar28 = 0;
													uVar20 = 4;
													if (iVar24 == 0) {
														uVar20 = 5;
													}
													do {
														lVar12 = func_0x02600adc(float___TypeInfo,2);
														if (lVar12 == 0) goto LAB_02997da8;
														iVar19 = (int)*(ulong *)(lVar12 + 0x18);
														if ((iVar19 == 0) || (*(undefined4 *)(lVar12 + 0x20) = 0x3f800000, iVar19 == 1)) goto LAB_02997d5c;
														*(undefined4 *)(lVar12 + 0x24) = 0xbf800000;
														if (0 < iVar19) {
															uVar21 = 0;
															uVar22 = *(ulong *)(lVar12 + 0x18) & 0xffffffff;
															do {
																if (uVar22 <= uVar21) goto LAB_02997d5c;
																fVar35 = *(float *)(lVar12 + 0x20 + uVar21 * 4);
																if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																Wardraft_Dev_HandPoseFit.GetF(auStack_140,p,iVar24, v);
																uVar7 = auStack_140._0_4_;
																uVar8 = auStack_140._4_4_;
																fVar36 = (float)uStack_138;
																fVar37 = uStack_138._4_4_;
																fVar29 = pWStack_130._0_4_;
																fVar35 = fVar34 * fVar35;
																fVar35 = fVar35 + fVar35;
																fVar33 = (float)auStack_140._0_4_;
																fVar32 = (float)auStack_140._4_4_;
																fVar31 = (float)uStack_138;
																fVar30 = uStack_138._4_4_;
																fVar38 = pWStack_130._0_4_;
																if (uVar28 < 3) {
																	if (uVar28 == 0) {
																		fVar33 = fVar35 + (float)auStack_140._0_4_;
																	}
																	else if (uVar28 == 1) {
																		fVar32 = fVar35 + (float)auStack_140._4_4_;
																	}
																	else {
																		if (uVar28 != 2) {
																			func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
																			__this_01 =  func_0x02600c80();
																			pSVar15 =  func_0x02600a20(&"Invalid Vector3 index!");
																			System_IndexOutOfRangeException.ctor(__this_01,pSVar15);
																			ppMVar16 = &Method_UnityEngine_Vector3_get_Item__;
																			goto LAB_02997d98;
																		}
																		fVar31 = fVar35 + (float)uStack_138;
																	}
																}
																else if (uVar28 == 3) {
																	fVar30 = fVar35 + uStack_138._4_4_;
																}
																else {
																	fVar38 = fVar35 + pWStack_130._0_4_;
																}
																if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																WStack_188.curl.x = fVar33;
																WStack_188.curl.y = fVar32;
																WStack_188.curl.z = fVar31;
																WStack_188.spread = fVar30;
																WStack_188.twist = fVar38;
																bVar11 = Wardraft_Dev_HandPoseFit.WithinLimits(iVar24,&WStack_188,v);
																if (bVar11) {
																	if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	v = &WStack_1a0;
																	WStack_1a0.curl.x = fVar33;
																	WStack_1a0.curl.y = fVar32;
																	WStack_1a0.curl.z = fVar31;
																	WStack_1a0.spread = fVar30;
																	WStack_1a0.twist = fVar38;
																	Wardraft_Dev_HandPoseFit.SetF(p,iVar24,v,pMVar17);
																	if (iVar24 == 1) {
																		(p.indexPulled).curl.x = fVar33;
																		(p.indexPulled).curl.y = fVar32;
																		(p.indexPulled).curl.z = fVar31;
																		(p.indexPulled).spread = fVar30;
																		(p.indexPulled).twist = fVar38;
																	}
																	fVar35 = (float)Wardraft_Dev_HandPoseFit.<FitControllerPinch>g__Cost_47_0(this,&pWStack_e0);
																	if (fStack_1cc + -0.001 <= fVar35) {
																		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		v = &WStack_1b8;
																		WStack_1b8.curl.x = (float)uVar7;
																		WStack_1b8.curl.y = (float)uVar8;
																		WStack_1b8.curl.z = fVar36;
																		WStack_1b8.spread = fVar37;
																		WStack_1b8.twist = fVar29;
																		Wardraft_Dev_HandPoseFit.SetF(p,iVar24,v,pMVar17);
																		if (iVar24 == 1) {
																			(p.indexPulled).curl.x = (float)uVar7;
																			(p.indexPulled).curl.y = (float)uVar8;
																			(p.indexPulled).curl.z = fVar36;
																			(p.indexPulled).spread = fVar37;
																			(p.indexPulled).twist = fVar29;
																		}
																	}
																	else {
																		bVar10 = true;
																		fStack_1cc = fVar35;
																	}
																}
																uVar22 = (ulong)*(uint *)(lVar12 + 0x18);
																uVar21 = uVar21 + 1;
															} while ((long)uVar21 < (long)(int)*(uint *)(lVar12 + 0x18));
														}
														uVar28 = uVar28 + 1;
													} while (uVar28 != uVar20);
													iVar24 = iVar24 + 1;
												} while (iVar24 != 2);
											} while (bVar10);
											uVar21 = (ulong)*(uint *)(array + 0x18);
											uVar25 = uVar25 + 1;
										} while ((long)uVar25 < (long)(int)*(uint *)(array + 0x18));
									}
									Wardraft_Dev_HandPoseFit.<FitControllerPinch>g__Cost_47_0(this,&pWStack_e0);
									bVar9 = bStack_c8;
									point_00 = pWStack_d0;
									h_00 = pWStack_d8;
									if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar17 = 0x0;
									Wardraft_Dev_HandPoseFit.Pose(h_00,point_00,(bool)(bVar9 & 1),0.0, (System_Nullable_Vector3__o)ZEXT816(0),method_00);
									UVar39.y = fStack_c0;
									UVar39.x = fStack_c4;
									UVar39.z = fStack_bc;
									Wardraft_Dev_HandPoseFit.EvaluatePinch(&pWStack_100,this,pWStack_d8, pWStack_d0,(bool)(bStack_c8 & 1),UVar39,pMVar17);
									if (log == null) {
		LAB_02997d24:
										*(Wardraft_Dev_HandPoseFit_Hands_o **)&__return_storage_ptr__.indexGapMm = pWStack_f8;
										*(Wardraft_Dev_HandPoseFit_o **)__return_storage_ptr__ = pWStack_100;
										__return_storage_ptr__.clipWhere = pSStack_e8;
										*(Wardraft_Interaction_HandGrabPoint_o **)&__return_storage_ptr__.forwardZ = pWStack_f0;
										return;
									}
									args = func_0x02600adc(object___TypeInfo,6);
									if ((pWStack_d0 != null) && (pSVar15 = UnityEngine_Object.get_name(pWStack_d0), args != null)) {
										if ((pSVar15 != null) && (lVar12 = func_0x02600b70(pSVar15,(((args.obj).klass)._1).element_class), lVar12 == 0)) {
		LAB_02997de8:
											uVar14 = func_0x02600cac();
											FUN_02600b5c(uVar14,0);
										}
										if ((int)args.Length != 0) {
											args[0] = pSVar15;
											func_0x026009b8(args.m_Items,pSVar15);
											pSVar15 = "    controller pinch {0} ({1}): {2}  typical rot {3:F0}, pinch point {4:F1} mm, cost {5:F1}";
											ppSVar5 = &"R";
											if ((bStack_c8 & 1) != 0) {
												ppSVar5 = &"L";
											}
											pSVar27 = *ppSVar5;
											if ((pSVar27 != null) && (lVar12 = func_0x02600b70(pSVar27,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02997de8;
											if (1 < (uint)args.Length) {
												args[1] = pSVar27;
												func_0x026009b8(args.m_Items + 1,pSVar27);
												uStack_138 = pWStack_f8;
												auStack_140 = (undefined1  [8])pWStack_100;
												uStack_128 = pSStack_e8;
												pWStack_130 = pWStack_f0;
												pIVar13 =  func_0x02600b74(Wardraft_Dev_HandPoseFit_PinchResult_TypeInfo, auStack_140);
												if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02997de8;
												if (2 < (uint)args.Length) {
													args[2] = pIVar13;
													func_0x026009b8(args.m_Items + 2,pIVar13);
													if (pWStack_d0 == null) goto LAB_02997da8;
													bVar10 = bStack_c7 != 0;
													lVar12 = 0x34;
													if (bVar10) {
														lVar12 = 0x5c;
													}
													lVar2 = 0x38;
													if (bVar10) {
														lVar2 = 0x60;
													}
													lVar3 = 0x3c;
													if (bVar10) {
														lVar3 = 100;
													}
													WStack_158.curl.y = *(float *)((long)&pWStack_d0.klass + lVar2);
													WStack_158.curl.x = *(float *)((long)&pWStack_d0.klass + lVar12);
													WStack_158.curl.z = *(float *)((long)&pWStack_d0.klass + lVar3);
													pIVar13 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&WStack_158);
													if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02997de8;
													if ((uint)args.Length < 4) goto LAB_02997d5c;
													args[3] = pIVar13;
													func_0x026009b8(args.m_Items + 3,pIVar13);
													if (pWStack_d0 == null) goto LAB_02997da8;
													UVar39 = Wardraft_Interaction_HandGrabPoint.GetPinchPoint(pWStack_d0,(bool)(bStack_c8 & 1));
													WStack_170.curl.y = UVar39.y * 1000.0;
													WStack_170.curl.x = UVar39.x * 1000.0;
													WStack_170.curl.z = UVar39.z * 1000.0;
													pIVar13 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&WStack_170);
													if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02997de8;
													if (4 < (uint)args.Length) {
														args[4] = pIVar13;
														func_0x026009b8(args.m_Items + 4,pIVar13);
														fStack_1bc = fStack_1cc;
														pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_1bc);
														if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1). element_class), lVar12 == 0)) goto LAB_02997de8;
														if (5 < (uint)args.Length) {
															args[5] = pIVar13;
															func_0x026009b8(args.m_Items + 5,pIVar13);
															pSVar15 = System_String.Format(pSVar15,args);
															System_Text_StringBuilder.AppendLine(log,pSVar15);
															goto LAB_02997d24;
														}
													}
												}
											}
										}
		LAB_02997d5c:
										ThrowIndexOutOfRangeException();
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02997da8:
		ThrowNullReferenceException();
	}

	public static void ConvertToClassic(HandGrabPoint point)
	{
		undefined1 auVar1 [16];
		long lVar2;
		bool left;
		MethodInfo *in_x4;
		uint uVar3;
		ulong uVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		ulong uVar6;
		UnityEngine_Vector3_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o localAlong;
		undefined1 auVar11 [16];
		UnityEngine_Quaternion_o UStack_a0;
		UnityEngine_Vector3_o UStack_90;

		auVar11._8_8_ = method;
		auVar11._0_8_ = point;
		UStack_90.z = 0.0;
		UStack_a0.z = 0.0;
		UStack_a0.w = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		if (point != null) {
			if (point.keepControllerRotation != false) {
				auVar11 = func_0x02600adc(bool___TypeInfo,2);
				lVar2 = auVar11._0_8_;
				auVar1._8_8_ = 0;
				auVar1._0_8_ = auVar11._8_8_;
				auVar11 = auVar1 << 0x40;
				if (lVar2 == 0) goto LAB_02998760;
				uVar3 = (uint)*(ulong *)(lVar2 + 0x18);
				if (uVar3 < 2) {
		LAB_0299875c:
					ThrowIndexOutOfRangeException();
				}
				*(undefined1 *)(lVar2 + 0x21) = 1;
				if (0 < (int)uVar3) {
					uVar6 = 0;
					uVar4 = *(ulong *)(lVar2 + 0x18) & 0xffffffff;
					do {
						if (uVar4 <= uVar6) goto LAB_0299875c;
						if (*(char *)(lVar2 + 0x20 + uVar6) == '\0') {
							pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar8 = (pUVar5.zeroVector).x;
							fVar9 = (pUVar5.zeroVector).y;
							fVar10 = (pUVar5.zeroVector).z;
							if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							left = false;
							pUVar7 = &point.positionOffset;
		LAB_029986f4:
							localAlong.y = fVar9;
							localAlong.x = fVar8;
							localAlong.z = fVar10;
							Wardraft_Dev_HandPoseFit.Placement(point,left,localAlong,&UStack_90,&UStack_a0,in_x4);
							pUVar7.z = UStack_90.z;
							pUVar7.x = UStack_90.x;
							pUVar7.y = UStack_90.y;
						}
						else if (point.customLeftHand != false) {
							pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar8 = (pUVar5.zeroVector).x;
							fVar9 = (pUVar5.zeroVector).y;
							fVar10 = (pUVar5.zeroVector).z;
							if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							left = true;
							pUVar7 = &point.leftPositionOffset;
							goto LAB_029986f4;
						}
						uVar4 = (ulong)*(uint *)(lVar2 + 0x18);
						uVar6 = uVar6 + 1;
					} while ((long)uVar6 < (long)(int)*(uint *)(lVar2 + 0x18));
				}
				point.keepControllerRotation = false;
			}
			return;
		}
		LAB_02998760:
		ThrowNullReferenceException(auVar11._0_8_,auVar11._8_8_);
	}

	public static GrabKind KindOf(HandGrabPoint p)
	{
		bool bVar1;
		UnityEngine_Object_o *pUVar2;
		int iVar3;

		if (p == null) {
		LAB_0298a51c:
			ThrowNullReferenceException();
		}
		pUVar2 =  UnityEngine_Component.GetComponentInParent<object>(p,true,  Method_UnityEngine_Component_GetComponentInParent<Magazine>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			if (pUVar2 == null) goto LAB_0298a51c;
			iVar3 = 2;
			if (1 < (int)pUVar2[1].m_CachedPtr) {
				iVar3 = 3;
			}
		}
		else {
			pUVar2 =  UnityEngine_Component.GetComponentInParent<object>(p,true,  Method_UnityEngine_Component_GetComponentInParent<GunForegrip>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (pUVar2 == null) goto LAB_0298a51c;
				iVar3 = 4;
				if (*(char *)((long)&pUVar2[2].klass + 4) != '\0') {
					iVar3 = 1;
				}
			}
			else {
				pUVar2 =  UnityEngine_Component.GetComponentInParent<object>(p,true,  Method_UnityEngine_Component_GetComponentInParent<GunSlide>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					if (pUVar2 == null) goto LAB_0298a51c;
					iVar3 = 1;
					if (*(char *)((long)&pUVar2[2].m_CachedPtr + 3) == '\0') {
						iVar3 = 2;
					}
				}
				else {
					iVar3 = 0;
				}
			}
		}
		return iVar3;
	}

	public static string Render(HandPoseFit.Hands h, Transform frame, Vector3 localCenter, Vector3 localDir, float dist, string file, int w = 640, int hgt = 480)
	{
		undefined1 auVar1 [16];
		bool value;
		UnityEngine_Object_o *obj;
		UnityEngine_Object_o *this;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Material_array *value_00;
		UnityEngine_Object_o *__this_02;
		UnityEngine_Camera_o *__this_03;
		UnityEngine_Object_o *__this_04;
		UnityEngine_Light_o *__this_05;
		UnityEngine_RenderTexture_o *__this_06;
		UnityEngine_Texture2D_o *__this_07;
		System_String_o *path;
		System_Byte_array *bytes;
		UnityEngine_Vector3_StaticFields *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o UVar11;
		UnityEngine_Color_o value_01;
		UnityEngine_Vector3_o worldUp;

		obj = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(obj);
		if ((h != null) && (h.skin != null)) {
			UnityEngine_SkinnedMeshRenderer.BakeMesh(h.skin,obj,true);
			this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,"__fit_skin");
			if (this != null) {
				UnityEngine_Object.set_hideFlags(this,0x34);
				pUVar2 = UnityEngine_GameObject.get_transform(this);
				if ((h.skin != null) && (pUVar3 = UnityEngine_Component.get_transform(h.skin), pUVar3 != null)) {
					UVar9 = UnityEngine_Transform.get_position(pUVar3);
					if ((h.skin != null) && ((pUVar3 = UnityEngine_Component.get_transform(h.skin), pUVar3 != 0x0 && (UVar11 = UnityEngine_Transform.get_rotation(pUVar3), pUVar2 != null)))) {
						UnityEngine_Transform.SetPositionAndRotation(pUVar2,UVar9,UVar11);
						__this_00 =  UnityEngine_GameObject.AddComponent<object>(this,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
						if (__this_00 != null) {
							UnityEngine_MeshFilter.set_sharedMesh(__this_00,obj);
							__this_01 =  UnityEngine_GameObject.AddComponent<object>(this,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
							if ((h.skin != null) && (value_00 = UnityEngine_Renderer.get_sharedMaterials(h.skin), __this_01 != null)) {
								UnityEngine_Renderer.set_sharedMaterials(__this_01,value_00);
								if (h.skin != null) {
									UnityEngine_Renderer.set_enabled(h.skin,false);
									__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
									UnityEngine_GameObject.ctor(__this_02,"__fit_cam");
									if (__this_02 != null) {
										UnityEngine_Object.set_hideFlags(__this_02,0x34);
										__this_03 =  UnityEngine_GameObject.AddComponent<object>(__this_02,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
										if (frame != null) {
											UVar9 = UnityEngine_Transform.TransformPoint(frame,localCenter.x,localCenter.y,localCenter.z);
											if (__this_03 != null) {
												pUVar2 = UnityEngine_Component.get_transform(__this_03);
												UVar10 = UnityEngine_Transform.TransformDirection(frame,localDir.x,localDir.y,localDir.z);
												fVar8 = UVar10.z;
												fVar6 = UVar10.y;
												fVar5 = UVar10.x;
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar7 = SQRT(fVar8 * fVar8 + fVar5 * fVar5 + fVar6 * fVar6);
												if (fVar7 <= 1e-05) {
													pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar5 = (pUVar4.zeroVector).x;
													fVar6 = (pUVar4.zeroVector).y;
													fVar8 = (pUVar4.zeroVector).z;
												}
												else {
													fVar5 = fVar5 / fVar7;
													fVar6 = fVar6 / fVar7;
													fVar8 = fVar8 / fVar7;
												}
												if (pUVar2 != null) {
													UVar10.z = UVar9.z + fVar8 * dist;
													UVar10.y = UVar9.y + fVar6 * dist;
													UVar10.x = UVar9.x + fVar5 * dist;
													UnityEngine_Transform.set_position(pUVar2,UVar10);
													pUVar2 = UnityEngine_Component.get_transform(__this_03);
													UVar10 = UnityEngine_Transform.TransformDirection(frame,localDir.x,localDir.y,localDir.z);
													fVar8 = UVar10.z;
													fVar6 = UVar10.y;
													fVar5 = UVar10.x;
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													fVar7 = SQRT(fVar8 * fVar8 + fVar5 * fVar5 + fVar6 * fVar6);
													if (fVar7 <= 1e-05) {
														pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
														fVar5 = (pUVar4.zeroVector).x;
														fVar6 = (pUVar4.zeroVector).y;
														fVar8 = (pUVar4.zeroVector).z;
													}
													else {
														fVar5 = fVar5 / fVar7;
														fVar6 = fVar6 / fVar7;
														fVar8 = fVar8 / fVar7;
													}
													UVar10 = UnityEngine_Transform.get_up(frame);
													if (ABS(fVar8 * UVar10.z + fVar5 * UVar10.x + fVar6 * UVar10.y) <= 0.9) {
														UVar10 = UnityEngine_Transform.get_up(frame);
														fVar8 = UVar10.z;
														fVar6 = UVar10.y;
														fVar5 = UVar10.x;
													}
													else {
														UVar10 = UnityEngine_Transform.get_forward(frame);
														fVar8 = UVar10.z;
														fVar6 = UVar10.y;
														fVar5 = UVar10.x;
													}
													if (pUVar2 != null) {
														worldUp.y = fVar6;
														worldUp.x = fVar5;
														worldUp.z = fVar8;
														UnityEngine_Transform.LookAt(pUVar2,UVar9,worldUp);
														UnityEngine_Camera.set_fieldOfView(__this_03,30.0);
														UnityEngine_Camera.set_nearClipPlane(__this_03,0.01);
														UnityEngine_Camera.set_farClipPlane(__this_03,5.0);
														UnityEngine_Camera.set_clearFlags(__this_03,2);
														value_01.b = 0.7;
														value_01.a = 1.0;
														value_01.r = 0.62;
														value_01.g = 0.66;
														UnityEngine_Camera.set_backgroundColor(__this_03,value_01);
														__this_04 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
														UnityEngine_GameObject.ctor(__this_04,"__fit_light");
														if (__this_04 != null) {
															UnityEngine_Object.set_hideFlags(__this_04,0x34);
															__this_05 =  UnityEngine_GameObject.AddComponent<object>(__this_04, 

																										Method_UnityEngine_GameObject_AddComponent<Light>__);
															if (__this_05 != null) {
																UnityEngine_Light.set_type(__this_05,1);
																UnityEngine_Light.set_intensity(__this_05,1.1);
																pUVar2 = UnityEngine_Component.get_transform(__this_05);
																pUVar3 = UnityEngine_Component.get_transform(__this_03);
																if (pUVar3 != null) {
																	UVar10 = UnityEngine_Transform.get_position(pUVar3);
																	pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
																	forward.x = (UVar9.x - UVar10.x) + (pUVar4.downVector).x * 0.3;
																	forward.y = (UVar9.y - UVar10.y) + (pUVar4.downVector).y * 0.3;
																	forward.z = (UVar9.z - UVar10.z) + (pUVar4.downVector).z * 0.3;
																	UVar11 = UnityEngine_Quaternion.LookRotation(forward);
																	if (pUVar2 != null) {
																		UnityEngine_Transform.set_rotation(pUVar2,UVar11);
																		value = UnityEngine_RenderSettings.get_fog();
																		UnityEngine_RenderSettings.set_fog(false);
																		__this_06 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
																		UnityEngine_RenderTexture.ctor(__this_06,w,hgt,0x18);
																		if (__this_06 != null) {
																			UnityEngine_RenderTexture.set_antiAliasing(__this_06,4);
																			UnityEngine_Camera.set_targetTexture(__this_03,__this_06);
																			UnityEngine_Camera.Render(__this_03);
																			__this_07 =  func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
																			UnityEngine_Texture2D.ctor(__this_07,w,hgt,3,false);
																			UnityEngine_RenderTexture.set_active(__this_06);
																			if (__this_07 != null) {
																				auVar1._4_4_ = (float)hgt;
																				auVar1._0_4_ = (float)w;
																				auVar1._8_8_ = 0;
																				UnityEngine_Texture2D.ReadPixels(__this_07,(UnityEngine_Rect_o)(auVar1 << 0x40),0,0);
																				UnityEngine_Texture2D.Apply(__this_07);
																				UnityEngine_RenderTexture.set_active(null);
																				if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				path = System_IO_Path.GetDirectoryName(file);
																				System_IO_Directory.CreateDirectory(path);
																				bytes = UnityEngine_ImageConversion.EncodeToPNG(__this_07);
																				System_IO_File.WriteAllBytes(file,bytes);
																				UnityEngine_RenderSettings.set_fog(value);
																				UnityEngine_Camera.set_targetTexture(__this_03,null);
																				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				UnityEngine_Object.DestroyImmediate(__this_06);
																				UnityEngine_Object.DestroyImmediate(__this_07);
																				UnityEngine_Object.DestroyImmediate(__this_02);
																				UnityEngine_Object.DestroyImmediate(__this_04);
																				UnityEngine_Object.DestroyImmediate(this);
																				UnityEngine_Object.DestroyImmediate(obj);
																				if (h.skin != null) {
																					UnityEngine_Renderer.set_enabled(h.skin,true);
																					return file;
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
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static Transform Tip(Transform t)
	{
		int iVar1;
		UnityEngine_Transform_o *pUVar2;

		iVar1 = UnityEngine_Transform.get_childCount(t);
		if (0 < iVar1) {
			if (pcRam0000000005e1b318 == (code *)0x0) {
				pcRam0000000005e1b318 = (code *)func_0x026009d0(&UNK_0117693e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
			}
			pUVar2 = (*pcRam0000000005e1b318)(t,0);
			return pUVar2;
		}
		return t;
	}

	public static void MeasureThickness(HandPoseFit.Hands h, bool left)
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o a;
		float fVar4;
		UnityEngine_Object_o *pUVar5;
		bool bVar6;
		Wardraft_Player_FingerCurl_o *pWVar7;
		UnityEngine_Object_o *obj;
		UnityEngine_Vector3_array *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		Wardraft_Player_ArmIK_o *pWVar10;
		System_Collections_Generic_List_T__o *this;
		long *plVar11;
		long lVar12;
		UnityEngine_Transform_o *pUVar13;
		System_Collections_Generic_Dictionary_object__object__o *__this_00;
		System_Collections_Generic_List_float__o *pSVar14;
		undefined8 uVar15;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar16;
		System_Object_array *pSVar17;
		ulong uVar18;
		System_Single_array *pSVar19;
		uint uVar20;
		uint uVar21;
		long lVar22;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_array *pUVar23;
		UnityEngine_Transform_o *__this_01;
		undefined8 *puVar24;
		ulong uVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o UVar30;
		undefined1 auStack_1f0 [8];
		Il2CppObject *pIStack_1e8;
		UnityEngine_Object_o *pUStack_1e0;
		System_Collections_Generic_List_float__o *pSStack_1d8;
		undefined1 auStack_1d0 [8];
		Il2CppObject *pIStack_1c8;
		UnityEngine_Object_o *pUStack_1c0;
		System_Collections_Generic_List_float__o *pSStack_1b8;
		undefined1 auStack_1b0 [16];
		UnityEngine_Object_o *pUStack_1a0;
		System_Collections_Generic_List_float__o *pSStack_198;
		float fStack_190;
		float fStack_18c;
		float fStack_188;
		float fStack_184;
		float fStack_180;
		float fStack_17c;
		float fStack_178;
		float fStack_174;
		undefined1 auStack_170 [8];
		undefined8 uStack_168;
		UnityEngine_Object_o *pUStack_160;
		System_Collections_Generic_List_float__o *pSStack_158;
		undefined8 uStack_150;
		float fStack_144;
		undefined1 auStack_140 [8];
		Il2CppObject *pIStack_138;
		UnityEngine_Object_o *pUStack_130;
		System_Collections_Generic_List_float__o *pSStack_128;
		float fStack_120;
		float fStack_11c;
		undefined8 uStack_118;
		System_Collections_Generic_List_float__o *pSStack_108;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_100;
		Il2CppObject *pIStack_f8;
		UnityEngine_Object_o *pUStack_f0;
		System_Collections_Generic_List_float__o *pSStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_c0;
		Il2CppObject *pIStack_b8;
		UnityEngine_Object_o *pUStack_b0;
		System_Collections_Generic_List_float__o *pSStack_a8;

		pSStack_108 = 0x0;
		fStack_144 = 0.0;
		uStack_150._0_4_ = 0.0;
		uStack_150._4_4_ = 0.0;
		uStack_d8._0_4_ = 0.0;
		uStack_d8._4_4_ = 0.0;
		uStack_e0._0_4_ = 0.0;
		uStack_e0._4_4_ = 0.0;
		uStack_c8._0_4_ = 0.0;
		uStack_c8._4_4_ = 0.0;
		uStack_d0._0_4_ = 0.0;
		uStack_d0._4_4_ = 0.0;
		pIStack_f8 = 0x0;
		pSStack_100 = 0x0;
		pSStack_e8 = 0x0;
		pUStack_f0 = 0x0;
		pSStack_128 = 0x0;
		pUStack_130 = 0x0;
		uStack_118._0_4_ = 0.0;
		uStack_118._4_4_ = 0.0;
		fStack_120 = 0.0;
		fStack_11c = 0.0;
		pIStack_138 = 0x0;
		auStack_140 = (undefined1  [8])0x0;
		uStack_168._0_4_ = 0;
		uStack_168._4_4_ = 0;
		auStack_170 = (undefined1  [8])0x0;
		pSStack_158 = 0x0;
		pUStack_160 = 0x0;
		if (((h != null) && (h.rig != null)) && (pWVar7 = Wardraft_Player_PlayerModelRig.Fingers(h.rig,left), pWVar7 != null)) {
			Wardraft_Player_FingerCurl.SetEmpty(pWVar7,0.0,0.0,0.0);
			if (h.rig != null) {
				Wardraft_Player_PlayerModelRig.SolveImmediate(h.rig);
				obj = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(obj);
				if ((h.skin != null) && (UnityEngine_SkinnedMeshRenderer.BakeMesh(h.skin,obj,true), obj != null)) {
					pUVar8 = UnityEngine_Mesh.get_vertices(obj);
					if ((h.skin != null) && (pUVar9 = UnityEngine_Component.get_transform(h.skin), pUVar9 != null)) {
						UnityEngine_Transform.get_localToWorldMatrix(auStack_1b0,pUVar9);
						pIStack_f8 = auStack_1b0._8_8_;
						pSStack_100 = auStack_1b0._0_8_;
						pSStack_e8 = pSStack_198;
						pUStack_f0 = pUStack_1a0;
						uStack_d8._0_4_ = fStack_188;
						uStack_d8._4_4_ = fStack_184;
						uStack_e0._0_4_ = fStack_190;
						uStack_e0._4_4_ = fStack_18c;
						uStack_c8._0_4_ = fStack_178;
						uStack_c8._4_4_ = fStack_174;
						uStack_d0._0_4_ = fStack_180;
						uStack_d0._4_4_ = fStack_17c;
						if (h.rig != null) {
							pWVar7 = Wardraft_Player_PlayerModelRig.Fingers(h.rig,left);
							if ((h.rig != null) && (pWVar10 = Wardraft_Player_PlayerModelRig.Arm(h.rig,left), pWVar10 != null)) {
								pUVar9 = pWVar10.hand;
								this =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<Transform,_Vector3,_Vector3>>_TypeInfo);
								System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.ctor(this, Method_System_Collections_Generic_List<ValueTuple<Transform,_Vector3,_Vector3>>__ctor__);
								plVar11 = (long *)func_0x02600adc(UnityEngine_Transform_____TypeInfo,3);
								if ((pWVar7 != null) && (plVar11 != (long *)0x0)) {
									pUVar23 = pWVar7.thumb;
									if ((pUVar23 != null) && (lVar12 = func_0x02600b70(pUVar23,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) {
		LAB_0298a2e4:
										uVar15 = func_0x02600cac();
										FUN_02600b5c(uVar15,0);
									}
									if ((int)plVar11[3] != 0) {
										plVar11[4] = (long)pUVar23;
										func_0x026009b8(plVar11 + 4,pUVar23);
										pUVar23 = pWVar7.index;
										if ((pUVar23 != null) && (lVar12 = func_0x02600b70(pUVar23,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) goto LAB_0298a2e4;
										if (1 < *(uint *)(plVar11 + 3)) {
											plVar11[5] = (long)pUVar23;
											func_0x026009b8(plVar11 + 5,pUVar23);
											pUVar23 = pWVar7.grip;
											if ((pUVar23 != null) && (lVar12 = func_0x02600b70(pUVar23,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) goto LAB_0298a2e4;
											if (2 < *(uint *)(plVar11 + 3)) {
												plVar11[6] = (long)pUVar23;
												func_0x026009b8(plVar11 + 6,pUVar23);
												lVar12 = plVar11[3];
												if (0 < (int)lVar12) {
													uVar20 = 0;
													do {
														if ((uint)lVar12 <= uVar20) goto LAB_0298a2d8;
														lVar12 = plVar11[(long)(int)uVar20 + 4];
														if (lVar12 == 0) goto LAB_0298a2d4;
														uVar2 = *(uint *)(lVar12 + 0x18);
														if (0 < (int)uVar2) {
															lVar22 = 0;
															do {
																uVar21 = (uint)lVar22;
																if (uVar2 <= uVar21) goto LAB_0298a2d8;
																puVar24 = (undefined8 *)(lVar12 + (long)(int)uVar21 * 8 + 0x20);
																__this_01 = *puVar24;
																if (__this_01 == null) goto LAB_0298a2d4;
																UVar29 = UnityEngine_Transform.get_position(__this_01);
																uVar2 = *(uint *)(lVar12 + 0x18);
																if ((int)(uVar21 + 1) < (int)uVar2) {
																	if (uVar2 <= uVar21 + 1) goto LAB_0298a2d8;
																	pUVar13 = *(UnityEngine_Transform_o **)(lVar12 + 0x28 + lVar22 * 8);
																}
																else {
																	if (uVar2 <= uVar21) goto LAB_0298a2d8;
																	pUVar13 = *puVar24;
																	pMVar16 = extraout_x1;
																	if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																		pMVar16 = extraout_x1_00;
																	}
																	pUVar13 = Wardraft_Dev_HandPoseFit.Tip(pUVar13,pMVar16);
																}
																if (pUVar13 == null) goto LAB_0298a2d4;
																UVar30 = UnityEngine_Transform.get_position(pUVar13);
																pIStack_1c8 = 0x0;
																auStack_1d0 = (undefined1  [8])0x0;
																pSStack_1b8 = 0x0;
																pUStack_1c0 = 0x0;
																System_ValueTuple<object,_Vector3,_Vector3>.ctor( auStack_1d0,__this_01,UVar29,UVar30,  Method_System_ValueTuple<Transform,_Vector3,_Vector3>__ctor__);
																pMVar16 = Method_System_Collections_Generic_List<ValueTuple<Transform,_Vector3,_Vector3>>_Add__;
																if (this == null) goto LAB_0298a2d4;
																pIStack_b8 = pIStack_1c8;
																pSStack_c0 =  auStack_1d0;
																pSStack_a8 = pSStack_1b8;
																pUStack_b0 = pUStack_1c0;
																pSVar17 = this._items;
																this._version = this._version + 1;
																if (pSVar17 == null) goto LAB_0298a2d4;
																uVar2 = this._size;
																if (uVar2 < (uint)pSVar17.Length) {
																	this._size = uVar2 + 1;
																	pSVar17[(long)(int)uVar2 * 4 + 1] = pIStack_1c8;
																	pSVar17[(long)(int)uVar2 * 4] = auStack_1d0;
																	pSVar17[(long)(int)uVar2 * 4 + 3] = pSStack_1b8;
																	pSVar17[(long)(int)uVar2 * 4 + 2] = pUStack_1c0;
																	func_0x026009b8(pSVar17.m_Items + (long)(int)uVar2 * 4,0);
																}
																else {
																	auStack_1b0._8_8_ = pIStack_1c8;
																	auStack_1b0._0_8_ = auStack_1d0;
																	pSStack_198 = pSStack_1b8;
																	pUStack_1a0 = pUStack_1c0;
																	System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.AddWithResize(this, auStack_1b0, *(MethodInfo_3496D6C **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
																}
																uVar2 = *(uint *)(lVar12 + 0x18);
																lVar22 = lVar22 + 1;
															} while ((int)lVar22 < (int)uVar2);
														}
														lVar12 = plVar11[3];
														uVar20 = uVar20 + 1;
													} while ((int)uVar20 < (int)lVar12);
												}
												if (pUVar9 != null) {
													UVar29 = UnityEngine_Transform.get_position(pUVar9);
													pUVar23 = pWVar7.index;
													if (pUVar23 != null) {
														if ((int)pUVar23.Length == 0) goto LAB_0298a2d8;
														if (pUVar23[0] != null) {
															UVar30 = UnityEngine_Transform.get_position(pUVar23[0]);
															pIStack_1c8 = 0x0;
															auStack_1d0 = (undefined1  [8])0x0;
															pSStack_1b8 = 0x0;
															pUStack_1c0 = 0x0;
															System_ValueTuple<object,_Vector3,_Vector3>.ctor(auStack_1d0, pUVar9,UVar29,UVar30,  Method_System_ValueTuple<Transform,_Vector3,_Vector3>__ctor__);
															pMVar16 = Method_System_Collections_Generic_List<ValueTuple<Transform,_Vector3,_Vector3>>_Add__;
															if (this != null) {
																pIStack_b8 = pIStack_1c8;
																pSStack_c0 =  auStack_1d0;
																pSStack_a8 = pSStack_1b8;
																pUStack_b0 = pUStack_1c0;
																pSVar17 = this._items;
																this._version = this._version + 1;
																if (pSVar17 != null) {
																	uVar20 = this._size;
																	if (uVar20 < (uint)pSVar17.Length) {
																		this._size = uVar20 + 1;
																		pSVar17[(long)(int)uVar20 * 4 + 1] = pIStack_1c8;
																		pSVar17[(long)(int)uVar20 * 4] = auStack_1d0;
																		pSVar17[(long)(int)uVar20 * 4 + 3] = pSStack_1b8;
																		pSVar17[(long)(int)uVar20 * 4 + 2] = pUStack_1c0;
																		func_0x026009b8(pSVar17.m_Items + (long)(int)uVar20 * 4,0);
																	}
																	else {
																		auStack_1b0._8_8_ = pIStack_1c8;
																		auStack_1b0._0_8_ = auStack_1d0;
																		pSStack_198 = pSStack_1b8;
																		pUStack_1a0 = pUStack_1c0;
																		System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.AddWithResize(this,auStack_1b0, *(MethodInfo_3496D6C **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
																	}
																	UVar29 = UnityEngine_Transform.get_position(pUVar9);
																	pUVar23 = pWVar7.grip;
																	if (pUVar23 != null) {
																		if ((int)pUVar23.Length == 0) goto LAB_0298a2d8;
																		if (pUVar23[0] != null) {
																			UVar30 = UnityEngine_Transform.get_position(pUVar23[0]);
																			pIStack_1e8 = 0x0;
																			auStack_1f0 = (undefined1  [8])0x0;
																			pSStack_1d8 = 0x0;
																			pUStack_1e0 = 0x0;
																			System_ValueTuple<object,_Vector3,_Vector3>.ctor( auStack_1f0,pUVar9,UVar29,UVar30,  Method_System_ValueTuple<Transform,_Vector3,_Vector3>__ctor__);
																			pMVar16 = Method_System_Collections_Generic_List<ValueTuple<Transform,_Vector3,_Vector3>>_Add__;
																			pIStack_b8 = pIStack_1e8;
																			pSStack_c0 = auStack_1f0;
																			pSStack_a8 = pSStack_1d8;
																			pUStack_b0 = pUStack_1e0;
																			pSVar17 = this._items;
																			this._version = this._version + 1;
																			if (pSVar17 != null) {
																				uVar20 = this._size;
																				if (uVar20 < (uint)pSVar17.Length) {
																					this._size = uVar20 + 1;
																					pSVar17[(long)(int)uVar20 * 4 + 1] = pIStack_1e8;
																					pSVar17[(long)(int)uVar20 * 4] = auStack_1f0;
																					pSVar17[(long)(int)uVar20 * 4 + 3] = pSStack_1d8;
																					pSVar17[(long)(int)uVar20 * 4 + 2] = pUStack_1e0;
																					func_0x026009b8(pSVar17.m_Items + (long)(int)uVar20 * 4,0);
																				}
																				else {
																					auStack_1b0._8_8_ = pIStack_1e8;
																					auStack_1b0._0_8_ = auStack_1f0;
																					pSStack_198 = pSStack_1d8;
																					pUStack_1a0 = pUStack_1e0;
																					System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.AddWithResize(this, auStack_1b0, *(MethodInfo_3496D6C **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
																				}
																				__this_00 = func_0x02600c80(System_Collections_Generic_Dictionary<Transform,_List<float>>_TypeInfo);
																				System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Transform,_List<float>>__ctor__);
																				UVar29 = UnityEngine_Transform.get_position(pUVar9);
																				if (pUVar8 != null) {
																					if (0 < (int)pUVar8.Length) {
																						uVar25 = 0;
																						uVar18 = pUVar8.Length & 0xffffffff;
																						do {
																							if (uVar18 <= uVar25) goto LAB_0298a2d8;
																							UVar30 = UnityEngine_Matrix4x4.MultiplyPoint3x4( &pSStack_100,pUVar8[uVar25]);
																							fVar26 = UVar30.x - UVar29.x;
																							fVar27 = UVar30.y - UVar29.y;
																							fVar28 = UVar30.z - UVar29.z;
																							if (fVar28 * fVar28 + fVar26 * fVar26 + fVar27 * fVar27 <= 0.0625) {
																								System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.GetEnumerator( auStack_1b0,this,  Method_System_Collections_Generic_List<ValueTuple<Transform,_Vector3,_Vector3>>_GetEnumerator__);
																								pIStack_138 = auStack_1b0._8_8_;
																								auStack_140 = (undefined1  [8])auStack_1b0._0_8_;
																								pSStack_128 = pSStack_198;
																								pUStack_130 = pUStack_1a0;
																								uStack_118._0_4_ = fStack_188;
																								uStack_118._4_4_ = fStack_184;
																								fStack_120 = (float)_fStack_190;
																								fStack_11c = SUB84(_fStack_190,4);
																								pUVar5 = 0x0;
																								fVar26 = 3.4028235e+38;
																								while (fVar27 = fVar26, x = pUVar5, bVar6 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_Vector3,_Vector3>>.MoveNext( auStack_140,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Transform,_Vector3,_Vector3>>_MoveNext__), fVar26 = fStack_11c, pUVar5 = pUStack_130, bVar6) {
																									a.z = fStack_120;
																									a._0_8_ = pSStack_128;
																									fVar28 = (float)uStack_118;
																									fVar4 = uStack_118._4_4_;
																									pMVar16 = extraout_x1_01;
																									if ((Wardraft_Dev_HandPoseFit_TypeInfo._2). cctor_finished == 0) {
																										func_0x02600b6c();
																										pMVar16 = extraout_x1_02;
																									}
																									b.y = fVar28;
																									b.x = fVar26;
																									b.z = fVar4;
																									fVar26 = Wardraft_Dev_HandPoseFit.SegDist(UVar30,a,b,&fStack_144,pMVar16);
																									if (fVar27 <= fVar26 || (fStack_144 <= 0.02 || 0.98 <= fStack_144)) {
																										pUVar5 = x;
																										fVar26 = fVar27;
																									}
																								}
																								System_Collections_Generic_List_Enumerator<ValueTuple<object,_Vector3,_Vector3>>.Dispose( auStack_140,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Transform,_Vector3,_Vector3>>_Dispose__);
																								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								bVar6 = UnityEngine_Object.op_Equality(x,null);
																								if ((fVar27 <= 0.05) && (!bVar6)) {
																									if (__this_00 == null) goto LAB_0298a2d4;
																									bVar6 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(__this_00,x, (Il2CppObject **)&pSStack_108, 

																										Method_System_Collections_Generic_Dictionary<Transform,_List<float>>_TryGetValue__);
																									if (!bVar6) {
																										pSVar14 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
																										System_Collections_Generic_List<float>.ctor(pSVar14,

																										Method_System_Collections_Generic_List<float>__ctor__);
																										pSStack_108 = pSVar14;
																										System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_00,x, pSVar14, 

																										Method_System_Collections_Generic_Dictionary<Transform,_List<float>>_set_Item__);
																									}
																									pMVar16 = Method_System_Collections_Generic_List<float>_Add__;
																									if (pSStack_108 == null) goto LAB_0298a2d4;
																									pSVar19 = pSStack_108._items;
																									pSStack_108._version = pSStack_108._version + 1;
																									if (pSVar19 == null) goto LAB_0298a2d4;
																									uVar20 = pSStack_108._size;
																									if (uVar20 < (uint)pSVar19.Length) {
																										pSStack_108._size = uVar20 + 1;
																										pSVar19[(int)uVar20] = fVar27;
																									}
																									else {
																										System_Collections_Generic_List<float>.AddWithResize(pSStack_108,fVar27, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
																									}
																								}
																							}
																							uVar20 = (uint)pUVar8.Length;
																							uVar18 = (ulong)uVar20;
																							uVar25 = uVar25 + 1;
																						} while ((long)uVar25 < (long)(int)uVar20);
																					}
																					if (__this_00 != null) {
																						System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(auStack_1b0,__this_00,  Method_System_Collections_Generic_Dictionary<Transform,_List<float>>_GetEnumerator__);
																						uStack_168 = auStack_1b0._8_8_;
																						auStack_170 = (undefined1  [8])auStack_1b0._0_8_;
																						pSStack_158 = pSStack_198;
																						pUStack_160 = pUStack_1a0;
																						uStack_150._0_4_ = fStack_190;
																						uStack_150._4_4_ = fStack_18c;
																						while( true ) {
																							bVar6 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(auStack_170,  Method_System_Collections_Generic_Dictionary_Enumerator<Transform,_List<float>>_MoveNext__);
																							pSVar14 = pSStack_158;
																							pUVar5 = pUStack_160;
																							if (!bVar6) {
																								System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(auStack_170,  Method_System_Collections_Generic_Dictionary_Enumerator<Transform,_List<float>>_Dispose__);
																								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								UnityEngine_Object.DestroyImmediate(obj);
																								return;
																							}
																							if (pSStack_158 == null) break;
																							System_Collections_Generic_List<float>.Sort(pSStack_158, 

																										Method_System_Collections_Generic_List<float>_Sort__);
																							iVar3 = pSVar14._size;
																							iVar1 = iVar3 + 3;
																							if (-1 < iVar3) {
																								iVar1 = iVar3;
																							}
																							fVar26 = System_Collections_Generic_List<float>.get_Item(pSVar14,iVar1 >> 2, 

																										Method_System_Collections_Generic_List<float>_get_Item__);
																							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																								func_0x02600b6c();
																							}
																							bVar6 = UnityEngine_Object.op_Equality(pUVar5,pUVar9);
																							if (bVar6) {
																								h.palmRadius = fVar26;
																							}
																							else {
																								System_Collections_Generic_Dictionary<object,_float>.set_Item(h.radius,pUVar5,fVar26,  Method_System_Collections_Generic_Dictionary<Transform,_float>_set_Item__);
																							}
																						}
																						ThrowNullReferenceException();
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
												goto LAB_0298a2d4;
											}
										}
									}
		LAB_0298a2d8:
									ThrowIndexOutOfRangeException();
								}
							}
						}
					}
				}
			}
		}
		LAB_0298a2d4:
		ThrowNullReferenceException();
	}

	private static float SegDist(Vector3 p, Vector3 a, Vector3 b, out float t)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		fVar6 = a.z;
		fVar5 = a.y;
		fVar4 = a.x;
		fVar2 = b.y - fVar5;
		fVar3 = b.x - fVar4;
		fVar1 = b.z - fVar6;
		fVar7 = fVar1 * fVar1 + fVar3 * fVar3 + fVar2 * fVar2;
		if (fVar7 <= 1e-09) {
			fVar7 = 1e-09;
		}
		fVar7 = ((p.z - fVar6) * fVar1 + (p.x - fVar4) * fVar3 + (p.y - fVar5) * fVar2) / fVar7;
		if (fVar7 < 0.0) {
			fVar7 = 0.0;
		}
		*t = fVar7;
		fVar3 = p.x - (fVar4 + fVar3 * fVar7);
		fVar2 = p.y - (fVar5 + fVar2 * fVar7);
		fVar7 = p.z - (fVar6 + fVar1 * fVar7);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
		}
		return SQRT(fVar7 * fVar7 + fVar3 * fVar3 + fVar2 * fVar2);
	}

	public HandPoseFit.Result Evaluate(HandPoseFit.Hands h, bool left, GrabKind kind, float wTrigger = 1, Transform frame)
	{
		uint uVar1;
		int *piVar2;
		long *plVar3;
		bool bVar4;
		Wardraft_Player_ArmIK_o *pWVar5;
		long *plVar6;
		long lVar7;
		System_Boolean_array *pSVar8;
		UnityEngine_Transform_o *pUVar9;
		Il2CppObject *pIVar10;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar11;
		undefined8 uVar12;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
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
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *extraout_x1_22;
		MethodInfo *extraout_x1_23;
		MethodInfo *extraout_x1_24;
		MethodInfo *extraout_x1_25;
		MethodInfo *extraout_x1_26;
		MethodInfo *extraout_x1_27;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *extraout_x1_28;
		MethodInfo *extraout_x1_29;
		MethodInfo *extraout_x1_30;
		MethodInfo *extraout_x1_31;
		MethodInfo *extraout_x1_32;
		MethodInfo *extraout_x1_33;
		MethodInfo *extraout_x1_34;
		MethodInfo *extraout_x1_35;
		MethodInfo *extraout_x1_36;
		MethodInfo *extraout_x1_37;
		MethodInfo *extraout_x1_38;
		MethodInfo *extraout_x1_39;
		MethodInfo *extraout_x1_40;
		MethodInfo *extraout_x1_41;
		MethodInfo *extraout_x1_42;
		MethodInfo *extraout_x1_43;
		MethodInfo *extraout_x1_44;
		MethodInfo *extraout_x1_45;
		MethodInfo *extraout_x1_46;
		MethodInfo *extraout_x1_47;
		MethodInfo *extraout_x1_48;
		MethodInfo *extraout_x1_49;
		MethodInfo *extraout_x1_50;
		MethodInfo *extraout_x1_51;
		MethodInfo *pMVar13;
		uint uVar14;
		uint uVar15;
		int iVar16;
		System_String_array *pSVar17;
		System_Single_array *pSVar18;
		ulong uVar19;
		UnityEngine_Transform_array *pUVar20;
		long lVar21;
		Wardraft_Interaction_HandGrabPoint_o *p;
		UnityEngine_Transform_array *pUVar22;
		System_Collections_Generic_Dictionary_string__ValueTuple_float__float___o *pSVar23;
		System_Collections_Generic_Dictionary_string__ValueTuple_float__float__float__float__float___o *pSVar24;
		System_Collections_Generic_Dictionary_string__float__o *pSVar25;
		UnityEngine_Transform_o *pUVar26;
		ulong uVar27;
		int iVar28;
		float *pfVar29;
		uint uVar30;
		undefined8 *puVar31;
		long lVar32;
		System_String_o *pSVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float extraout_s0;
		float fVar37;
		float fVar38;
		float fVar39;
		undefined8 uVar40;
		undefined8 uVar41;
		float fVar42;
		undefined4 uVar44;
		undefined8 uVar43;
		undefined4 uVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		UnityEngine_Vector3_o UVar54;
		UnityEngine_Vector3_o UVar55;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o UVar56;
		UnityEngine_Vector3_o p_01;
		UnityEngine_Vector3_o p_02;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		undefined1 auVar57 [16];
		float fStack_204;
		uint uStack_1ec;
		undefined8 uStack_1e8;
		UnityEngine_Transform_o *pUStack_1e0;
		float fStack_1d4;
		undefined8 uStack_1d0;
		UnityEngine_Transform_o *pUStack_1c8;
		float fStack_1bc;
		undefined8 uStack_1b8;
		undefined8 uStack_1b0;
		undefined8 uStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		undefined4 uStack_190;
		float fStack_18c;
		float fStack_184;
		undefined8 uStack_180;
		System_String_o *pSStack_178;
		undefined8 uStack_170;
		System_String_o *pSStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		undefined8 uStack_140;
		undefined8 uStack_138;
		undefined8 uStack_130;
		undefined8 uStack_120;
		System_String_o *pSStack_118;
		undefined8 uStack_110;
		System_String_o *pSStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		System_String_o *apSStack_d0 [2];
		UnityEngine_Transform_o *pUStack_c0;
		Wardraft_Player_FingerCurl_o *pWStack_b8;
		Wardraft_Dev_HandPoseFit_Hands_o *pWStack_b0;
		Wardraft_Dev_HandPoseFit_o *pWStack_a8;

		pUVar11 = frame;
		pWStack_b0 = 0x0;
		pWStack_a8 = 0x0;
		apSStack_d0[0] = 0x0;
		uStack_130 = 0;
		fStack_184 = 0.0;
		uStack_198 = 0;
		uStack_190 = 0;
		fStack_18c = 0.0;
		uStack_1a8 = 0;
		uStack_1a0 = 0;
		uStack_1b8 = 0;
		uStack_1b0 = 0;
		fStack_1bc = 0.0;
		uStack_1d0 = 0;
		pUStack_1c8 = 0x0;
		fStack_1d4 = 0.0;
		uStack_1e8 = 0;
		pUStack_1e0 = 0x0;
		uStack_e8 = 0;
		uStack_f0 = 0;
		uStack_d8 = 0;
		uStack_e0 = 0;
		pSStack_108 = 0x0;
		uStack_110 = 0;
		uStack_f8 = 0;
		uStack_100 = 0;
		pSStack_118 = 0x0;
		uStack_120 = 0;
		uStack_148 = 0;
		uStack_150 = 0;
		uStack_138 = 0;
		uStack_140 = 0;
		uStack_158 = 0;
		uStack_160 = 0;
		pSStack_178 = 0x0;
		uStack_180 = 0;
		pSStack_168 = 0x0;
		uStack_170 = 0;
		pWStack_b8 = 0x0;
		pUStack_c0 = frame;
		func_0x026009b8(&pUStack_c0,frame);
		pWStack_b0 = h;
		func_0x026009b8(&pWStack_b0,h);
		pWStack_a8 = this;
		func_0x026009b8(&pWStack_a8,this);
		pSStack_178 = "-";
		uStack_158 = 0;
		uStack_150 = 0;
		uStack_130 = 0;
		uStack_138 = 0;
		uStack_140 = 0;
		uStack_180 = 0;
		pSStack_168 = 0x0;
		uStack_170 = 0;
		uStack_160 = 0x7fc00000;
		uStack_148 = 0x7fc0000000000000;
		func_0x026009b8((ulong)&uStack_180 | 8);
		pSStack_168 = "-";
		func_0x026009b8(&pSStack_168);
		pUVar26 = pUStack_c0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar13 = 0x0;
		bVar4 = UnityEngine_Object.op_Inequality(pUVar26,null);
		p = 0x0;
		if (bVar4) {
			if (pUStack_c0 == null) goto LAB_0298e9b8;
			p =  UnityEngine_Component.GetComponent<object>(pUStack_c0, Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
		}
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar34 = Wardraft_Dev_HandPoseFit.WrapLimit(kind,p,pMVar13);
		uStack_148 = CONCAT44(uStack_148._4_4_,fVar34);
		func_0x05699ae0(&uStack_120,&uStack_180,0x58);
		if ((pWStack_b0 == null) || (pWStack_b0.rig == null)) goto LAB_0298e9b8;
		pWStack_b8 = Wardraft_Player_PlayerModelRig.Fingers(pWStack_b0.rig,left);
		func_0x026009b8(&pWStack_b8,pWStack_b8);
		if ((pWStack_b0 == null) || ((pWStack_b0.rig == 0x0 || (pWVar5 = Wardraft_Player_PlayerModelRig.Arm(pWStack_b0.rig,left), pWVar5 == null)))) goto LAB_0298e9b8;
		pUVar26 = pWVar5.hand;
		plVar6 = (long *)func_0x02600adc(UnityEngine_Transform_____TypeInfo,3);
		if ((pWStack_b8 == null) || (plVar6 == (long *)0x0)) goto LAB_0298e9b8;
		pUVar22 = pWStack_b8.thumb;
		if ((pUVar22 != null) && (lVar7 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto LAB_0298e9c0;
		if ((int)plVar6[3] == 0) goto LAB_0298e9bc;
		plVar6[4] = (long)pUVar22;
		func_0x026009b8(plVar6 + 4,pUVar22);
		if (pWStack_b8 == null) goto LAB_0298e9b8;
		pUVar22 = pWStack_b8.index;
		if ((pUVar22 != null) && (lVar7 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto LAB_0298e9c0;
		if (*(uint *)(plVar6 + 3) < 2) goto LAB_0298e9bc;
		plVar6[5] = (long)pUVar22;
		func_0x026009b8(plVar6 + 5,pUVar22);
		if (pWStack_b8 == null) goto LAB_0298e9b8;
		pUVar22 = pWStack_b8.grip;
		if ((pUVar22 != null) && (lVar7 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto LAB_0298e9c0;
		if (*(uint *)(plVar6 + 3) < 3) goto LAB_0298e9bc;
		plVar6[6] = (long)pUVar22;
		func_0x026009b8(plVar6 + 6,pUVar22);
		pMVar13 = extraout_x1;
		if ((Wardraft_Dev_HandContact_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar13 = extraout_x1_00;
		}
		pSVar8 = Wardraft_Dev_HandContact.MustTouch(kind,pMVar13);
		uVar14 = 0;
		fStack_204 = 0.0;
		do {
			if (*(uint *)(plVar6 + 3) <= uVar14) goto LAB_0298e9bc;
			lVar7 = plVar6[(long)(int)uVar14 + 4];
			if (lVar7 == 0) goto LAB_0298e9b8;
			uVar15 = *(uint *)(lVar7 + 0x18);
			if ((int)(uint)(uVar14 == 0) < (int)uVar15) {
				fVar34 = 3.4028235e+38;
				uVar30 = (uint)(uVar14 == 0);
				do {
					if (uVar15 <= uVar30) goto LAB_0298e9bc;
					puVar31 = (undefined8 *)(lVar7 + (long)(int)uVar30 * 8 + 0x20);
					if (*puVar31 == null) goto LAB_0298e9b8;
					UVar54 = UnityEngine_Transform.get_position(*puVar31);
					fVar49 = UVar54.z;
					fVar48 = UVar54.y;
					fVar36 = UVar54.x;
					uVar15 = *(uint *)(lVar7 + 0x18);
					uVar1 = uVar30 + 1;
					if ((int)uVar1 < (int)uVar15) {
						if (uVar15 <= uVar1) goto LAB_0298e9bc;
						pUVar9 = *(UnityEngine_Transform_o **)(lVar7 + (long)(int)uVar1 * 8 + 0x20);
					}
					else {
						if (uVar15 <= uVar30) goto LAB_0298e9bc;
						pUVar9 = *puVar31;
						pMVar13 = extraout_x1_01;
						if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar13 = extraout_x1_02;
						}
						pUVar9 = Wardraft_Dev_HandPoseFit.Tip(pUVar9,pMVar13);
					}
					if (pUVar9 == null) goto LAB_0298e9b8;
					UVar54 = UnityEngine_Transform.get_position(pUVar9);
					if (pWStack_b0 == null) goto LAB_0298e9b8;
					if (*(uint *)(lVar7 + 0x18) <= uVar30) goto LAB_0298e9bc;
					if (pWStack_b0.radius == null) goto LAB_0298e9b8;
					bVar4 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( pWStack_b0.radius,*puVar31,&fStack_184,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
					iVar28 = *(int *)(lVar7 + 0x18);
					fVar53 = UVar54.x - fVar36;
					iVar16 = 0;
					fVar52 = UVar54.y - fVar48;
					fVar47 = 3.4028235e+38;
					fVar51 = fStack_184;
					if (!bVar4) {
						fVar51 = 0.008;
					}
					fVar50 = UVar54.z - fVar49;
					pMVar13 = extraout_x1_03;
					do {
						fVar35 = (float)iVar16 * 0.25;
						if (fVar35 < 0.0) {
							fVar35 = 0.0;
						}
						UVar54.x = fVar36 + fVar53 * fVar35;
						UVar54.y = fVar48 + fVar52 * fVar35;
						UVar54.z = fVar49 + fVar50 * fVar35;
						fVar35 = Wardraft_Dev_HandPoseFit.SignedDistance(this,UVar54,pMVar13);
						fVar46 = (fVar35 - fVar51) * 1000.0;
						fVar35 = -((fVar35 - fVar51) * 1000.0);
						if (fVar46 <= fVar47) {
							fVar47 = fVar46;
						}
						pMVar13 = extraout_x1_04;
						if ((float)uStack_120 < fVar35) {
							uStack_120 = CONCAT44(uStack_120._4_4_,fVar35);
							if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar17 = Wardraft_Dev_HandPoseFit.FingerNames;
							if (pSVar17 == null) goto LAB_0298e9b8;
							if ((uint)pSVar17.Length <= uVar14) goto LAB_0298e9bc;
							pSVar33 = pSVar17[(int)uVar14];
							uStack_1ec = uVar30;
							pIVar10 = func_0x02600b74(int_TypeInfo,&uStack_1ec);
							pSStack_118 = System_String.Format("{0} seg {1}",pSVar33,pIVar10);
							func_0x026009b8((ulong)&uStack_120 | 8,pSStack_118);
							pMVar13 = extraout_x1_05;
						}
						fVar35 = fStack_204 + (-1.0 - fVar46) * (-1.0 - fVar46) * 6.0;
						if (-1.0 <= fVar46) {
							fVar35 = fStack_204;
						}
						iVar16 = iVar16 + 1;
						fStack_204 = (-1.6 - fVar46) * (-1.6 - fVar46) * 80.0 + fVar35;
						if (-1.6 <= fVar46) {
							fStack_204 = fVar35;
						}
					} while (iVar16 != 5);
					if (fVar47 <= fVar34) {
						fVar34 = fVar47;
					}
					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_Dev_HandPoseFit.MustTouch(kind,uVar14,uVar30,*(int *)(lVar7 + 0x18),pUVar11);
					pMVar13 = extraout_x1_06;
					if (bVar4) {
						if ((float)uStack_110 < fVar47) {
							uStack_110 = CONCAT44(uStack_110._4_4_,fVar47);
							if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar17 = Wardraft_Dev_HandPoseFit.FingerNames;
							if (pSVar17 == null) goto LAB_0298e9b8;
							if ((uint)pSVar17.Length <= uVar14) goto LAB_0298e9bc;
							pSVar33 = pSVar17[(int)uVar14];
							uStack_1ec = uVar30;
							pIVar10 = func_0x02600b74(int_TypeInfo,&uStack_1ec);
							pSStack_108 = System_String.Format("{0} seg {1}",pSVar33,pIVar10);
							func_0x026009b8(&pSStack_108);
							pMVar13 = extraout_x1_07;
						}
						if (1.0 < fVar47) {
							fStack_204 = fStack_204 + (fVar47 + -1.0) * (fVar47 + -1.0);
						}
					}
					if (((kind == 0 && uVar14 == 1) && uVar30 == iVar28 - 1U) && (bVar4 = Wardraft_Dev_HandPoseFit.get_HasTrigger(this,pMVar13), bVar4)) {
						UVar54 = Wardraft_Dev_HandPoseFit.TriggerFacePoint(this,method_00);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar47 = (fVar36 + fVar53 * 0.55) - UVar54.x;
						fVar48 = (fVar48 + fVar52 * 0.55) - UVar54.y;
						fVar49 = (fVar49 + fVar50 * 0.55) - UVar54.z;
						fVar36 = (SQRT(fVar49 * fVar49 + fVar47 * fVar47 + fVar48 * fVar48) - fVar51) * 1000.0;
						uStack_100 = CONCAT44(uStack_100._4_4_,fVar36);
						if (this.gunFrame == null) goto LAB_0298e9b8;
						fVar51 = fStack_204 + fVar36 * wTrigger * 4.0 * fVar36;
						UVar55.y = fVar48;
						UVar55.x = fVar47;
						UVar55.z = fVar49;
						UVar54 = UnityEngine_Transform.InverseTransformVector(this.gunFrame,UVar55);
						fVar36 = ABS(UVar54.x) * 1000.0;
						uStack_100 = CONCAT44(fVar36,(undefined4)uStack_100);
						fStack_204 = fVar51 + (fVar36 + -3.0) * wTrigger * 4.0 * (fVar36 + -3.0);
						if (fVar36 <= 3.0) {
							fStack_204 = fVar51;
						}
						if (this.gunFrame == null) goto LAB_0298e9b8;
						UVar56.y = fVar48;
						UVar56.x = fVar47;
						UVar56.z = fVar49;
						UVar54 = UnityEngine_Transform.InverseTransformVector(this.gunFrame,UVar56);
						fVar36 = UVar54.z * 1000.0;
						uStack_f8 = CONCAT44(uStack_f8._4_4_,fVar36);
						if (fVar36 < 3.0) {
							fStack_204 = fStack_204 + (3.0 - fVar36) * wTrigger * 6.0 * (3.0 - fVar36);
						}
					}
					uVar15 = *(uint *)(lVar7 + 0x18);
					uVar30 = uVar1;
				} while ((int)uVar1 < (int)uVar15);
			}
			else {
				fVar34 = 3.4028235e+38;
			}
			pSVar18 = this.digitGaps;
			if (pSVar18 == null) goto LAB_0298e9b8;
			if ((uint)pSVar18.Length <= uVar14) goto LAB_0298e9bc;
			pSVar18[(int)uVar14] = fVar34;
			if (pSVar8 == null) goto LAB_0298e9b8;
			if ((uint)pSVar8.Length <= uVar14) goto LAB_0298e9bc;
			if (pSVar8[(int)uVar14] != false) {
				if ((float)uStack_d8 < fVar34) {
					uStack_d8 = CONCAT44(uStack_d8._4_4_,fVar34);
					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar17 = Wardraft_Dev_HandPoseFit.FingerNames;
					if (pSVar17 == null) goto LAB_0298e9b8;
					if ((uint)pSVar17.Length <= uVar14) goto LAB_0298e9bc;
					apSStack_d0[0] = pSVar17[(int)uVar14];
					func_0x026009b8(apSStack_d0);
				}
				if (2.0 < fVar34) {
					fStack_204 = fStack_204 + (fVar34 + -2.0) * (fVar34 + -2.0) * 4.0;
				}
			}
			uVar14 = uVar14 + 1;
		} while (uVar14 != 3);
		plVar6 = (long *)func_0x02600adc(UnityEngine_Transform___TypeInfo,2);
		if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.index, pUVar22 == null)) goto LAB_0298e9b8;
		if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
		if (plVar6 == (long *)0x0) goto LAB_0298e9b8;
		pUVar9 = pUVar22[0];
		if ((pUVar9 != null) && (lVar7 = func_0x02600b70(pUVar9,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto LAB_0298e9c0;
		if ((int)plVar6[3] == 0) goto LAB_0298e9bc;
		plVar6[4] = (long)pUVar9;
		func_0x026009b8(plVar6 + 4,pUVar9);
		if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
		if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
		pUVar9 = pUVar22[0];
		if ((pUVar9 != null) && (lVar7 = func_0x02600b70(pUVar9,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto LAB_0298e9c0;
		if (*(uint *)(plVar6 + 3) < 2) goto LAB_0298e9bc;
		plVar6[5] = (long)pUVar9;
		func_0x026009b8(plVar6 + 5,pUVar9);
		lVar7 = plVar6[3];
		if ((int)lVar7 < 1) {
			fVar34 = 3.4028235e+38;
		}
		else {
			uVar14 = 0;
			fVar34 = 3.4028235e+38;
			do {
				if ((uint)lVar7 <= uVar14) goto LAB_0298e9bc;
				if (pUVar26 == null) goto LAB_0298e9b8;
				pUVar9 = plVar6[(long)(int)uVar14 + 4];
				iVar16 = 1;
				do {
					UVar54 = UnityEngine_Transform.get_position(pUVar26);
					if (pUVar9 == null) goto LAB_0298e9b8;
					UVar55 = UnityEngine_Transform.get_position(pUVar9);
					fVar36 = (float)iVar16 * 0.25;
					if (fVar36 < 0.0) {
						fVar36 = 0.0;
					}
					p_00.x = UVar54.x + fVar36 * (UVar55.x - UVar54.x);
					p_00.y = UVar54.y + fVar36 * (UVar55.y - UVar54.y);
					p_00.z = UVar54.z + fVar36 * (UVar55.z - UVar54.z);
					fVar36 = Wardraft_Dev_HandPoseFit.SignedDistance(this,p_00,method_01);
					if (pWStack_b0 == null) goto LAB_0298e9b8;
					fVar36 = fVar36 - pWStack_b0.palmRadius;
					fVar48 = fVar36 * 1000.0;
					fVar36 = -(fVar36 * 1000.0);
					if (fVar48 <= fVar34) {
						fVar34 = fVar48;
					}
					if ((float)uStack_120 < fVar36) {
						uStack_120 = CONCAT44(uStack_120._4_4_,fVar36);
						pSStack_118 = "palm";
						func_0x026009b8((ulong)&uStack_120 | 8);
					}
					fVar36 = fStack_204 + (-1.0 - fVar48) * (-1.0 - fVar48) * 6.0;
					if (-1.0 <= fVar48) {
						fVar36 = fStack_204;
					}
					iVar16 = iVar16 + 1;
					fStack_204 = (-1.6 - fVar48) * (-1.6 - fVar48) * 80.0 + fVar36;
					if (-1.6 <= fVar48) {
						fStack_204 = fVar36;
					}
				} while (iVar16 != 4);
				lVar7 = plVar6[3];
				uVar14 = uVar14 + 1;
			} while ((int)uVar14 < (int)lVar7);
		}
		if (((uint)kind < 5) && (kind != 2)) {
			if ((float)uStack_110 < fVar34) {
				uStack_110 = CONCAT44(uStack_110._4_4_,fVar34);
				pSStack_108 = "palm";
				func_0x026009b8(&pSStack_108);
			}
			if (1.0 < fVar34) {
				fStack_204 = fStack_204 + (fVar34 + -1.0) * (fVar34 + -1.0);
			}
		}
		if (pUVar26 == null) goto LAB_0298e9b8;
		UVar54 = UnityEngine_Transform.get_position(pUVar26);
		if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
		if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
		if (pUVar22[0] == null) goto LAB_0298e9b8;
		UVar55 = UnityEngine_Transform.get_position(pUVar22[0]);
		if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
		uVar15 = (uint)pUVar22.Length;
		uVar14 = uVar15 - 1;
		if (0 < (int)uVar14) {
			uVar14 = 1;
		}
		if (uVar15 <= uVar14) goto LAB_0298e9bc;
		pUVar9 = pUVar22[(int)uVar14];
		if (pUVar9 == null) goto LAB_0298e9b8;
		UVar56 = UnityEngine_Transform.get_position(pUVar9);
		pMVar13 = extraout_x1_08;
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar13 = extraout_x1_09;
		}
		pUVar9 = Wardraft_Dev_HandPoseFit.Tip(pUVar9,pMVar13);
		if (pUVar9 == null) goto LAB_0298e9b8;
		fVar48 = UVar54.x + (UVar55.x - UVar54.x) * 0.55;
		fVar49 = UVar54.y + (UVar55.y - UVar54.y) * 0.55;
		fVar36 = UVar54.z + (UVar55.z - UVar54.z) * 0.55;
		UVar54 = UnityEngine_Transform.get_position(pUVar9);
		iVar16 = 0;
		fVar34 = 3.4028235e+38;
		pMVar13 = extraout_x1_10;
		do {
			fVar51 = (float)iVar16 * 0.125;
			fVar47 = fVar51;
			if (1.0 < fVar51) {
				fVar47 = 1.0;
			}
			if (fVar51 < 0.0) {
				fVar47 = 0.0;
			}
			p_01.x = fVar48 + ((UVar56.x + (UVar54.x - UVar56.x) * 0.5) - fVar48) * fVar47;
			p_01.z = fVar36 + ((UVar56.z + (UVar54.z - UVar56.z) * 0.5) - fVar36) * fVar47;
			p_01.y = fVar49 + ((UVar56.y + (UVar54.y - UVar56.y) * 0.5) - fVar49) * fVar47;
			fVar47 = Wardraft_Dev_HandPoseFit.SignedDistance(this,p_01,pMVar13);
			iVar16 = iVar16 + 1;
			if (fVar47 * 1000.0 <= fVar34) {
				fVar34 = fVar47 * 1000.0;
			}
			pMVar13 = extraout_x1_11;
		} while (iVar16 != 9);
		uStack_f0 = CONCAT44(uStack_f0._4_4_,fVar34);
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar9 = pUStack_c0;
		if ((kind | 2U) == 3) {
			fVar36 = -4.0;
		}
		else {
			fVar36 = -6.0;
		}
		uVar44 = 0;
		fVar48 = 8.0;
		if (kind != 1) {
			fVar48 = 3.0;
		}
		if (((kind != 2) && (kind != 4)) && (fVar36 < fVar34)) {
			fStack_204 = fStack_204 + (fVar34 - fVar36) * fVar48 * (fVar34 - fVar36);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			uVar44 = 0;
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (!bVar4) goto LAB_0298e864;
		uStack_190 = 0xbf800000;
		uVar45 = 0;
		if (!left) {
			uStack_190 = 0x3f800000;
		}
		UVar54 = UnityEngine_Transform.get_position(pUVar26);
		uVar41 = CONCAT44(uVar44,UVar54.z);
		uVar12 = CONCAT44(uVar45,UVar54.y);
		fVar34 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x);
		if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
		if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
		pUVar9 = *(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d));
		pMVar13 = extraout_x1_12;
		uVar40 = uVar12;
		uVar43 = uVar41;
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar13 = extraout_x1_13;
		}
		uVar45 = (undefined4)((ulong)uVar43 >> 0x20);
		uVar44 = (undefined4)((ulong)uVar40 >> 0x20);
		pUVar9 = Wardraft_Dev_HandPoseFit.Tip(pUVar9,pMVar13);
		if (pUVar9 == null) goto LAB_0298e9b8;
		UVar54 = UnityEngine_Transform.get_position(pUVar9);
		fVar49 = UVar54.z;
		fVar48 = UVar54.y;
		fVar36 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x);
		if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.thumb, pUVar22 == null)) goto LAB_0298e9b8;
		if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
		pUVar9 = Wardraft_Dev_HandPoseFit.Tip(*(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d)),method_02);
		if (pUVar9 == null) goto LAB_0298e9b8;
		UVar54 = UnityEngine_Transform.get_position(pUVar9);
		fVar51 = UVar54.z;
		fVar53 = UVar54.y;
		fVar47 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x);
		fStack_18c = 0.0;
		fVar52 = (float)uVar12;
		fVar50 = (float)uVar41;
		pMVar13 = extraout_x1_14;
		switch(kind) {
		case 0:
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar13 = extraout_x1_15;
			}
			fVar52 = fVar52 + 5.0;
			if (0.0 < fVar52) {
				fStack_18c = fVar52 * fVar52 + fStack_18c;
			}
			fVar50 = fVar50 + 35.0;
			if (0.0 < fVar50) {
				fStack_18c = fVar50 * fVar50 + fStack_18c;
			}
			fVar36 = fVar36 + 4.0;
			if (0.0 < fVar36) {
				fStack_18c = fVar36 * fVar36 + fStack_18c;
			}
			fVar34 = fVar47 + 4.0;
			if (0.0 < fVar34) {
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			if (fVar34 <= -10.0 - fVar53) {
				fVar34 = -10.0 - fVar53;
			}
			uStack_e8 = CONCAT44(fVar34,(undefined4)uStack_e8);
			pSVar25 = Wardraft_Dev_HandPoseFit.ThumbDownGrips;
			pUVar11 = Wardraft_Dev_HandPoseFit.GunRoot(pUStack_c0,pMVar13);
			if ((((pUVar11 == null) || (pSVar33 = UnityEngine_Object.get_name(pUVar11), pSVar33 == null)) || (pSVar33 = System_String.Replace(pSVar33,"(Clone)",""), pSVar33 == null)) || (pSVar33 = System_String.Trim(pSVar33), pSVar25 == null)) goto LAB_0298e9b8;
			bVar4 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue(pSVar25, pSVar33,(float *)((long)&uStack_1b8 + 4),  Method_System_Collections_Generic_Dictionary<string,_float>_TryGetValue__);
			if (bVar4) {
				if ((pWStack_b8 == null) || (pWStack_b8.thumb == null)) goto LAB_0298e9b8;
				iVar16 = (int)pWStack_b8.thumb.Length;
				uStack_1b8 = CONCAT44(uStack_1b8._4_4_,iVar16);
				fVar34 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__SegMin_56_2(this,iVar16 - 2U,&pUStack_c0,&uStack_1b8);
				fVar36 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__SegMin_56_2(this,iVar16 + -1,&pUStack_c0,&uStack_1b8);
				if (iVar16 < -0x7ffffffe) {
					fVar48 = -3.4028235e+38;
				}
				else {
					fVar48 = -3.4028235e+38;
					uVar14 = iVar16 - 2U;
					do {
						if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.thumb, pUVar22 == null)) goto LAB_0298e9b8;
						if ((uint)pUVar22.Length <= uVar14) goto LAB_0298e9bc;
						if (pUVar22[(int)uVar14] == null) goto LAB_0298e9b8;
						UVar54 = UnityEngine_Transform.get_position(pUVar22[(int)uVar14]);
						if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.thumb, pUVar22 == null)) goto LAB_0298e9b8;
						uVar30 = (uint)pUVar22.Length;
						uVar15 = uVar14 + 1;
						if ((int)uVar15 < iVar16) {
							if (uVar30 <= uVar15) goto LAB_0298e9bc;
							pUVar11 = pUVar22[(int)uVar15];
						}
						else {
							if (uVar30 <= uVar14) goto LAB_0298e9bc;
							pUVar11 = pUVar22[(int)uVar14];
							pMVar13 = extraout_x1_16;
							if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar13 = extraout_x1_17;
							}
							pUVar11 = Wardraft_Dev_HandPoseFit.Tip(pUVar11,pMVar13);
						}
						if (pUVar11 == null) goto LAB_0298e9b8;
						UVar55 = UnityEngine_Transform.get_position(pUVar11);
						if (((pWStack_b0 == null) || (pWStack_b8 == null)) || (pUVar22 = pWStack_b8.thumb, pUVar22 == null)) goto LAB_0298e9b8;
						if ((uint)pUVar22.Length <= uVar14) goto LAB_0298e9bc;
						if (pWStack_b0.radius == null) goto LAB_0298e9b8;
						bVar4 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( pWStack_b0.radius,pUVar22[(int)uVar14], &fStack_1bc,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
						uVar27 = (ulong)bVar4;
						iVar28 = 0;
						fVar49 = fStack_1bc * 1000.0;
						if (!bVar4) {
							fVar49 = 8.0;
						}
						do {
							fVar52 = (float)iVar28 * 0.25;
							if (fVar52 < 0.0) {
								fVar52 = 0.0;
							}
							fVar50 = UVar54.z + (UVar55.z - UVar54.z) * fVar52;
							uVar27 = Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x + (UVar55.x - UVar54.x) * fVar52, UVar54.y + (UVar55.y - UVar54.y) * fVar52,uVar27,&pUStack_c0, &uStack_190);
							if (-28.0 <= fVar50) {
								fVar52 = fVar49 + extraout_s0 + uStack_1b8._4_4_ + -2.0;
								if (fVar48 <= fVar52) {
									fVar48 = fVar52;
								}
								if (0.0 < fVar52) {
									fStack_204 = fStack_204 + fVar52 * fVar52 * 40.0;
								}
							}
							iVar28 = iVar28 + 1;
						} while (iVar28 != 5);
						uVar14 = uVar15;
					} while ((int)uVar15 < iVar16);
				}
				fVar50 = (-29.0 - fVar53) * 4.0;
				fVar52 = (6.0 - fVar51) * 4.0;
				fVar47 = fVar47 + uStack_1b8._4_4_;
				fVar49 = fVar47;
				if (fVar47 <= fVar53 + -30.0) {
					fVar49 = fVar53 + -30.0;
				}
				fVar35 = -30.0 - fVar53;
				if (-30.0 - fVar53 <= 5.0 - fVar51) {
					fVar35 = 5.0 - fVar51;
				}
				if (fVar49 <= fVar35) {
					fVar49 = fVar35;
				}
				fVar51 = fVar34;
				if (fVar34 <= fVar36) {
					fVar51 = fVar36;
				}
				fVar35 = fVar51 + -4.0;
				if (fVar51 + -4.0 <= fVar48) {
					fVar35 = fVar48;
				}
				if (fVar49 <= fVar35) {
					fVar49 = fVar35;
				}
				uStack_e8 = CONCAT44(fVar49,(undefined4)uStack_e8);
				fVar48 = fVar50 * fVar50 + fStack_204;
				if (fVar50 <= 0.0) {
					fVar48 = fStack_204;
				}
				fStack_204 = fVar52 * fVar52 + fVar48;
				if (fVar52 <= 0.0) {
					fStack_204 = fVar48;
				}
				lVar7 = func_0x02600adc(float___TypeInfo,2);
				if (lVar7 == 0) goto LAB_0298e9b8;
				iVar16 = (int)*(undefined8 *)(lVar7 + 0x18);
				if ((iVar16 == 0) || (*(float *)(lVar7 + 0x20) = fVar34, iVar16 == 1)) goto LAB_0298e9bc;
				fVar53 = fVar53 + -29.0;
				fVar47 = fVar47 + 1.0;
				*(float *)(lVar7 + 0x24) = fVar36;
				if (0 < iVar16) {
					lVar21 = 0;
					do {
						fVar36 = *(float *)(lVar7 + 0x20 + lVar21 * 4);
						lVar21 = lVar21 + 1;
						fVar34 = fVar36 + -2.0;
						fVar34 = fStack_204 + fVar34 * fVar34 * 20.0;
						if (fVar36 <= 2.0) {
							fVar34 = fStack_204;
						}
						fStack_204 = fVar34;
					} while (lVar21 < iVar16);
				}
			}
			else {
				fVar47 = fVar47 + 5.0;
				fVar53 = -9.0 - fVar53;
			}
			fVar47 = fVar47 * 4.0;
			fVar53 = fVar53 * 4.0;
			fVar34 = fStack_204 + fVar47 * fVar47;
			if (fVar47 <= 0.0) {
				fVar34 = fStack_204;
			}
			fStack_204 = fVar53 * fVar53 + fVar34;
			if (fVar53 <= 0.0) {
				fStack_204 = fVar34;
			}
			if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.index, pUVar22 == null)) goto LAB_0298e9b8;
			if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
			if (pUVar22[0] == null) goto LAB_0298e9b8;
			UVar54 = UnityEngine_Transform.get_position(pUVar22[0]);
			fVar48 = UVar54.z;
			fVar36 = UVar54.y;
			fVar34 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x);
			if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.index, pUVar22 == null)) goto LAB_0298e9b8;
			uVar15 = (uint)pUVar22.Length;
			uVar14 = uVar15 - 1;
			if (0 < (int)uVar14) {
				uVar14 = 1;
			}
			if (uVar15 <= uVar14) goto LAB_0298e9bc;
			if (pUVar22[(int)uVar14] == null) goto LAB_0298e9b8;
			UVar54 = UnityEngine_Transform.get_position(pUVar22[(int)uVar14]);
			fVar51 = UVar54.z;
			fVar47 = UVar54.y;
			fVar49 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x);
			fVar51 = fVar51 - fVar48;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = SQRT(fVar51 * fVar51 + (fVar49 - fVar34) * (fVar49 - fVar34) + (fVar47 - fVar36) * (fVar47 - fVar36));
			if (fVar34 <= 1e-05) {
				fVar51 = (UnityEngine_Vector3.zeroVector).z;
			}
			else {
				fVar51 = fVar51 / fVar34;
			}
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = (0.85 - fVar51) * 60.0;
			if (0.0 < fVar34) {
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			fVar36 = -5.0 - fVar36;
			if (0.0 < fVar36) {
				fStack_18c = fVar36 * fVar36 + fStack_18c;
			}
			UVar54 = UnityEngine_Transform.get_position(pUVar26);
			if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
			if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
			if (pUVar22[0] == null) goto LAB_0298e9b8;
			UVar55 = UnityEngine_Transform.get_position(pUVar22[0]);
			if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
			uVar15 = (uint)pUVar22.Length;
			uVar14 = uVar15 - 1;
			if (0 < (int)uVar14) {
				uVar14 = 1;
			}
			if (uVar15 <= uVar14) goto LAB_0298e9bc;
			if (pUVar22[(int)uVar14] == null) goto LAB_0298e9b8;
			fVar34 = UVar54.x + (UVar55.x - UVar54.x) * 0.55;
			fVar52 = UVar54.y + (UVar55.y - UVar54.y) * 0.55;
			fVar36 = UVar54.z + (UVar55.z - UVar54.z) * 0.55;
			UVar54 = UnityEngine_Transform.get_position(pUVar22[(int)uVar14]);
			fVar52 = fVar52 + (UVar54.y - fVar52) * 0.5;
			Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(fVar34 + (UVar54.x - fVar34) * 0.5,fVar52,fVar36 + (UVar54.z - fVar36) * 0.5);
			fVar34 = -18.0 - fVar52;
			if (0.0 < fVar34) {
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			fVar52 = fVar52 + -5.0;
			pMVar13 = extraout_x1_45;
			if (fVar52 <= 0.0) break;
		code_r0x0298e47c:
			fStack_18c = fVar52 * fVar52 + fStack_18c;
			break;
		case 1:
			if (pUStack_c0 == null) goto LAB_0298e9b8;
			pSVar33 = UnityEngine_Object.get_name(pUStack_c0);
			bVar4 = System_String.op_Equality(pSVar33,"VerticalGrip");
			pUVar9 = pUStack_c0;
			if (bVar4) {
				pMVar13 = extraout_x1_18;
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_19;
				}
				pUStack_1c8 = Wardraft_Dev_HandPoseFit.GunRoot(pUVar9,pMVar13);
				func_0x026009b8(&pUStack_1c8,pUStack_1c8);
				if (pUStack_c0 == null) goto LAB_0298e9b8;
				UVar54 = UnityEngine_Transform.get_position(pUStack_c0);
				fVar49 = UVar54.z;
				fVar48 = UVar54.y;
				Wardraft_Dev_HandPoseFit.<Evaluate>g__G_56_3(UVar54.x,&uStack_190,&pUStack_1c8);
				UVar54 = UnityEngine_Transform.get_position(pUVar26);
				fVar34 = UVar54.z;
				fVar52 = UVar54.y;
				fVar36 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__G_56_3(UVar54.x,&uStack_190,&pUStack_1c8);
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.thumb, pUVar22 == null)) goto LAB_0298e9b8;
				if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
				pUVar11 = Wardraft_Dev_HandPoseFit.Tip(*(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d)), method_03);
				if (pUVar11 == null) goto LAB_0298e9b8;
				UVar54 = UnityEngine_Transform.get_position(pUVar11);
				uVar12 = CONCAT44(uVar44,UVar54.y);
				fVar47 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__G_56_3(UVar54.x,uVar12,CONCAT44(uVar45,UVar54.z),&uStack_190,&pUStack_1c8);
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
				if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
				pUVar11 = Wardraft_Dev_HandPoseFit.Tip(*(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d)), method_04);
				if (pUVar11 == null) goto LAB_0298e9b8;
				UVar54 = UnityEngine_Transform.get_position(pUVar11);
				fVar51 = UVar54.z;
				fVar50 = UVar54.y;
				fVar53 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__G_56_3(UVar54.x,&uStack_190,&pUStack_1c8);
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.index, pUVar22 == null)) goto LAB_0298e9b8;
				if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
				pUVar11 = Wardraft_Dev_HandPoseFit.Tip(*(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d)), method_05);
				if (pUVar11 == null) goto LAB_0298e9b8;
				UVar54 = UnityEngine_Transform.get_position(pUVar11);
				fVar46 = UVar54.z;
				fVar38 = UVar54.y;
				fVar35 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__G_56_3(UVar54.x,&uStack_190,&pUStack_1c8);
				UVar54 = UnityEngine_Transform.get_position(pUVar26);
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
				if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
				if (pUVar22[0] == null) goto LAB_0298e9b8;
				UVar55 = UnityEngine_Transform.get_position(pUVar22[0]);
				fVar42 = UVar54.z + (UVar55.z - UVar54.z) * 0.55;
				Wardraft_Dev_HandPoseFit.<Evaluate>g__G_56_3(UVar54.x + (UVar55.x - UVar54.x) * 0.55,UVar54.y + (UVar55.y - UVar54.y) * 0.55, &uStack_190,&pUStack_1c8);
				fVar37 = fVar52 - (fVar48 + -45.0);
				if (0.0 < fVar37) {
					fStack_18c = fVar37 * fVar37 + fStack_18c;
				}
				if (pUStack_1c8 == null) goto LAB_0298e9b8;
				pSVar23 = Wardraft_Dev_HandPoseFit.VerticalGripDepth;
				pSVar33 = UnityEngine_Object.get_name(pUStack_1c8);
				if (((pSVar33 == null) || (pSVar33 = System_String.Replace(pSVar33,"(Clone)",""), pSVar33 == null)) || (pSVar33 = System_String.Trim(pSVar33), pSVar23 == null)) goto LAB_0298e9b8;
				auVar57 = FUN_042cfed4(pSVar23,pSVar33,&uStack_1d0, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float>>_TryGetValue__);
				pMVar13 = auVar57._8_8_;
				if ((auVar57._0_8_ & 1) == 0) {
					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar13 = extraout_x1_43;
					}
					fVar34 = fVar34 - (fVar49 + -8.0);
					if (0.0 < fVar34) {
						fStack_18c = fVar34 * fVar34 + fStack_18c;
					}
				}
				else {
					fVar37 = (float)uStack_1d0;
					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar39 = (fVar34 - (fVar49 + -25.0)) * 1.5;
					if (0.0 < fVar39) {
						fStack_18c = fVar39 * fVar39 + fStack_18c;
					}
					fVar34 = ((fVar49 + -75.0) - fVar34) * 1.5;
					if (0.0 < fVar34) {
						fStack_18c = fVar34 * fVar34 + fStack_18c;
					}
					fVar34 = (fVar52 - (fVar48 + -20.0)) * 1.5;
					if (0.0 < fVar34) {
						fStack_18c = fVar34 * fVar34 + fStack_18c;
					}
					uVar44 = 0;
					fVar34 = (((fVar48 - uStack_1d0._4_4_) + -10.0) - fVar52) * 1.5;
					if (0.0 < fVar34) {
						fStack_18c = fVar34 * fVar34 + fStack_18c;
					}
					fVar34 = (ABS(fVar36) + -28.0) * 1.5;
					if (0.0 < fVar34) {
						fStack_18c = fVar34 * fVar34 + fStack_18c;
					}
					uVar45 = 0;
					if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
					if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
					if (pUVar22[0] == null) goto LAB_0298e9b8;
					UVar54 = UnityEngine_Transform.get_position(pUVar22[0]);
					uVar40 = CONCAT44(uVar44,UVar54.z);
					uVar41 = CONCAT44(uVar45,UVar54.y);
					Wardraft_Dev_HandPoseFit.<Evaluate>g__G_56_3(UVar54.x,uVar41,uVar40,&uStack_190,&pUStack_1c8);
					uVar44 = (undefined4)((ulong)uVar40 >> 0x20);
					if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.index, pUVar22 == null)) goto LAB_0298e9b8;
					if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
					if (pUVar22[0] == null) goto LAB_0298e9b8;
					UVar54 = UnityEngine_Transform.get_position(pUVar22[0]);
					fVar34 = UVar54.y;
					Wardraft_Dev_HandPoseFit.<Evaluate>g__G_56_3(UVar54.x,fVar34,CONCAT44(uVar44,UVar54.z),&uStack_190,&pUStack_1c8);
					fVar34 = (((float)uVar41 + 15.0) - fVar34) * 1.5;
					if (0.0 < fVar34) {
						fStack_18c = fVar34 * fVar34 + fStack_18c;
					}
					fVar34 = fVar42 - (fVar49 + -6.0);
					fVar34 = fVar34 + fVar34;
					if (0.0 < fVar34) {
						fStack_18c = fVar34 * fVar34 + fStack_18c;
					}
					fVar34 = (fVar49 + fVar49 + fVar37) * 0.5;
					fVar37 = (fVar53 + 6.0) * 1.5;
					if (0.0 < fVar37) {
						fStack_18c = fVar37 * fVar37 + fStack_18c;
					}
					fVar37 = (fVar51 - fVar34) * 1.5;
					if (0.0 < fVar37) {
						fStack_18c = fVar37 * fVar37 + fStack_18c;
					}
					fVar35 = (fVar35 + 6.0) * 1.5;
					if (0.0 < fVar35) {
						fStack_18c = fVar35 * fVar35 + fStack_18c;
					}
					fVar34 = (fVar46 - fVar34) * 1.5;
					if (0.0 < fVar34) {
						fStack_18c = fVar34 * fVar34 + fStack_18c;
					}
					fVar34 = (fVar47 + -6.0) * 1.5;
					if (0.0 < fVar34) {
						fStack_18c = fVar34 * fVar34 + fStack_18c;
					}
					lVar7 = func_0x02600adc(int___TypeInfo,3);
					if (((pWStack_b8 == null) || (pWStack_b8.thumb == null)) || (lVar7 == 0)) goto LAB_0298e9b8;
					uVar14 = *(uint *)(lVar7 + 0x18);
					if (uVar14 == 0) goto LAB_0298e9bc;
					*(int *)(lVar7 + 0x20) = (int)pWStack_b8.thumb.Length;
					if ((pWStack_b8 == null) || (pWStack_b8.index == null)) goto LAB_0298e9b8;
					if (uVar14 < 2) goto LAB_0298e9bc;
					*(int *)(lVar7 + 0x24) = (int)pWStack_b8.index.Length;
					if ((pWStack_b8 == null) || (pWStack_b8.grip == null)) goto LAB_0298e9b8;
					if (uVar14 < 3) goto LAB_0298e9bc;
					*(int *)(lVar7 + 0x28) = (int)pWStack_b8.grip.Length;
					plVar6 = (long *)func_0x02600adc(UnityEngine_Transform_____TypeInfo,3);
					if ((pWStack_b8 == null) || (plVar6 == (long *)0x0)) goto LAB_0298e9b8;
					pUVar22 = pWStack_b8.thumb;
					if ((pUVar22 != null) && (lVar21 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar21 == 0)) goto LAB_0298e9c0;
					if ((int)plVar6[3] == 0) goto LAB_0298e9bc;
					plVar6[4] = (long)pUVar22;
					func_0x026009b8(plVar6 + 4,pUVar22);
					if (pWStack_b8 == null) goto LAB_0298e9b8;
					pUVar22 = pWStack_b8.index;
					if ((pUVar22 != null) && (lVar21 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar21 == 0)) goto LAB_0298e9c0;
					if (*(uint *)(plVar6 + 3) < 2) goto LAB_0298e9bc;
					plVar6[5] = (long)pUVar22;
					func_0x026009b8(plVar6 + 5,pUVar22);
					if (pWStack_b8 == null) goto LAB_0298e9b8;
					pUVar22 = pWStack_b8.grip;
					if ((pUVar22 != null) && (lVar21 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar21 == 0)) goto LAB_0298e9c0;
					if (*(uint *)(plVar6 + 3) < 3) goto LAB_0298e9bc;
					plVar6[6] = (long)pUVar22;
					func_0x026009b8(plVar6 + 6,pUVar22);
					uVar27 = 0;
					pMVar13 = extraout_x1_20;
					do {
						if (uVar27 == 0) {
							if (*(uint *)(lVar7 + 0x18) == 0) goto LAB_0298e9bc;
							uVar14 = *(int *)(lVar7 + 0x20) - 1;
						}
						else {
							uVar14 = 0;
						}
						if (*(uint *)(lVar7 + 0x18) <= uVar27) goto LAB_0298e9bc;
						piVar2 = (int *)(lVar7 + uVar27 * 4 + 0x20);
						plVar3 = plVar6 + uVar27 + 4;
						while ((int)uVar14 < *piVar2) {
							if (*(uint *)(plVar6 + 3) <= uVar27) goto LAB_0298e9bc;
							lVar21 = *plVar3;
							if (lVar21 == 0) goto LAB_0298e9b8;
							if (*(uint *)(lVar21 + 0x18) <= uVar14) goto LAB_0298e9bc;
							lVar32 = (long)(int)uVar14;
							pUVar11 = *(UnityEngine_Transform_o **)(lVar21 + lVar32 * 8 + 0x20);
							if (pUVar11 == null) goto LAB_0298e9b8;
							UVar54 = UnityEngine_Transform.get_position(pUVar11);
							if ((*(uint *)(lVar7 + 0x18) <= uVar27) || (*(uint *)(plVar6 + 3) <= uVar27)) goto LAB_0298e9bc;
							lVar21 = *plVar3;
							if (lVar21 == 0) goto LAB_0298e9b8;
							uVar15 = uVar14 + 1;
							if ((int)uVar15 < *piVar2) {
								if (*(uint *)(lVar21 + 0x18) <= uVar15) goto LAB_0298e9bc;
								pUVar11 = *(UnityEngine_Transform_o **)(lVar21 + (long)(int)uVar15 * 8 + 0x20);
							}
							else {
								if (*(uint *)(lVar21 + 0x18) <= uVar14) goto LAB_0298e9bc;
								pUVar11 = *(UnityEngine_Transform_o **)(lVar21 + lVar32 * 8 + 0x20);
								pMVar13 = extraout_x1_21;
								if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar13 = extraout_x1_22;
								}
								pUVar11 = Wardraft_Dev_HandPoseFit.Tip(pUVar11,pMVar13);
							}
							if (pUVar11 == null) goto LAB_0298e9b8;
							UVar55 = UnityEngine_Transform.get_position(pUVar11);
							if (pWStack_b0 == null) goto LAB_0298e9b8;
							if (*(uint *)(plVar6 + 3) <= uVar27) goto LAB_0298e9bc;
							lVar21 = *plVar3;
							if (lVar21 == 0) goto LAB_0298e9b8;
							if (*(uint *)(lVar21 + 0x18) <= uVar14) goto LAB_0298e9bc;
							if (pWStack_b0.radius == null) goto LAB_0298e9b8;
							bVar4 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( pWStack_b0.radius,*(Il2CppObject **)(lVar21 + lVar32 * 8 + 0x20), &fStack_1d4,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
							iVar16 = 0;
							fVar34 = fStack_1d4;
							if (!bVar4) {
								fVar34 = 0.008;
							}
							fVar35 = 3.4028235e+38;
							pMVar13 = extraout_x1_23;
							do {
								fVar37 = (float)iVar16 * 0.25;
								if (fVar37 < 0.0) {
									fVar37 = 0.0;
								}
								p_02.x = UVar54.x + (UVar55.x - UVar54.x) * fVar37;
								p_02.y = UVar54.y + (UVar55.y - UVar54.y) * fVar37;
								p_02.z = UVar54.z + (UVar55.z - UVar54.z) * fVar37;
								fVar37 = Wardraft_Dev_HandPoseFit.SignedDistance(this,p_02,pMVar13);
								fVar37 = (fVar37 - fVar34) * 1000.0;
								iVar16 = iVar16 + 1;
								if (fVar37 <= fVar35) {
									fVar35 = fVar37;
								}
								pMVar13 = extraout_x1_24;
							} while (iVar16 != 5);
							fVar34 = fStack_204 + (fVar35 + -2.5) * (fVar35 + -2.5) * 15.0;
							if (fVar35 <= 2.5) {
								fVar34 = fStack_204;
							}
							fVar37 = uStack_e0._4_4_;
							if (uStack_e0._4_4_ <= fVar35) {
								fVar37 = fVar35;
							}
							uStack_e0 = CONCAT44(fVar37,(undefined4)uStack_e0);
							uVar14 = uVar15;
							fStack_204 = fVar34;
							if (*(uint *)(lVar7 + 0x18) <= uVar27) goto LAB_0298e9bc;
						}
						uVar27 = uVar27 + 1;
					} while (uVar27 != 3);
				}
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_44;
				}
				fVar42 = fVar42 - (fVar49 + 4.0);
				if (0.0 < fVar42) {
					fStack_18c = fVar42 * fVar42 + fStack_18c;
				}
				fVar34 = (fVar48 + -28.0) - (float)uVar12;
				if (0.0 < fVar34) {
					fStack_18c = fVar34 * fVar34 + fStack_18c;
				}
				fVar34 = ABS(fVar47) + -26.0;
				if (0.0 < fVar34) {
					fStack_18c = fVar34 * fVar34 + fStack_18c;
				}
				fVar36 = 10.0 - fVar36;
				if (0.0 < fVar36) {
					fStack_18c = fVar36 * fVar36 + fStack_18c;
				}
				fVar51 = (fVar49 + 18.0) - fVar51;
				if (0.0 < fVar51) {
					fStack_18c = fVar51 * fVar51 + fStack_18c;
				}
				fVar53 = fVar53 + -4.0;
				if (0.0 < fVar53) {
					fStack_18c = fVar53 * fVar53 + fStack_18c;
				}
				fVar46 = (fVar49 + 14.0) - fVar46;
				if (0.0 < fVar46) {
					fStack_18c = fVar46 * fVar46 + fStack_18c;
				}
				fVar34 = fVar38 - (fVar48 + -6.0);
				if (0.0 < fVar34) {
					fStack_18c = fVar34 * fVar34 + fStack_18c;
				}
				fVar38 = (fVar50 + 8.0) - fVar38;
				if (0.0 < fVar38) {
					fStack_18c = fVar38 * fVar38 + fStack_18c;
				}
				fVar52 = fVar52 - (float)uVar12;
				fVar34 = 15.0;
				goto code_r0x0298e18c;
			}
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = 10.0 - fVar34;
			if (0.0 < fVar34) {
				uVar44 = 0;
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			fVar52 = fVar52 + 5.0;
			if (0.0 < fVar52) {
				uVar44 = 0;
				fStack_18c = fVar52 * fVar52 + fStack_18c;
			}
			fVar34 = fVar36 + 2.0;
			if (0.0 < fVar34) {
				uVar44 = 0;
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			bVar4 = Wardraft_Dev_HandPoseFit.CrossSection(this,pUStack_c0,(float *)&uStack_198,(float *)((long)&uStack_1a0 + 4), pUVar11);
			if (bVar4) {
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.index, pUVar22 == null)) goto LAB_0298e9b8;
				if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
				fVar34 = (float)uStack_198;
				pUVar11 = *(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d));
				pMVar13 = extraout_x1_37;
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_38;
				}
				pUVar11 = Wardraft_Dev_HandPoseFit.Tip(pUVar11,pMVar13);
				if (pUVar11 == null) goto LAB_0298e9b8;
				UVar54 = UnityEngine_Transform.get_position(pUVar11);
				uVar12 = CONCAT44(uVar44,UVar54.y);
				fVar49 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x,uVar12,CONCAT44(uVar45,UVar54.z));
				fVar36 = fVar36 + uStack_1a0._4_4_ * 0.3;
				if (0.0 < fVar36) {
					fStack_18c = fVar36 * fVar36 + fStack_18c;
				}
				fVar36 = uStack_1a0._4_4_ * -0.35 - (fVar48 - fVar34);
				if (0.0 < fVar36) {
					fStack_18c = fVar36 * fVar36 + fStack_18c;
				}
				fVar49 = fVar49 + uStack_1a0._4_4_ * 0.1;
				if (0.0 < fVar49) {
					fStack_18c = fVar49 * fVar49 + fStack_18c;
				}
				fVar36 = uStack_1a0._4_4_ * -0.45 - ((float)uVar12 - fVar34);
				if (0.0 < fVar36) {
					fStack_18c = fVar36 * fVar36 + fStack_18c;
				}
				fVar47 = uStack_1a0._4_4_ * 0.15 - fVar47;
				if (0.0 < fVar47) {
					fStack_18c = fVar47 * fVar47 + fStack_18c;
				}
				fVar36 = uStack_1a0._4_4_ * -0.55 - (fVar53 - fVar34);
				if (0.0 < fVar36) {
					fStack_18c = fVar36 * fVar36 + fStack_18c;
				}
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
				if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
				if (pUVar22[0] == null) goto LAB_0298e9b8;
				UVar54 = UnityEngine_Transform.get_position(pUVar22[0]);
				fVar49 = UVar54.z;
				fVar48 = UVar54.y;
				fVar36 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x);
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
				uVar15 = (uint)pUVar22.Length;
				uVar14 = uVar15 - 1;
				if (0 < (int)uVar14) {
					uVar14 = 1;
				}
				if (uVar15 <= uVar14) goto LAB_0298e9bc;
				if (pUVar22[(int)uVar14] == null) goto LAB_0298e9b8;
				UVar54 = UnityEngine_Transform.get_position(pUVar22[(int)uVar14]);
				fVar51 = UVar54.z;
				fVar52 = UVar54.y;
				fVar47 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x);
				fVar51 = fVar51 - fVar49;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar36 = SQRT(fVar51 * fVar51 + (fVar47 - fVar36) * (fVar47 - fVar36) + (fVar52 - fVar48) * (fVar52 - fVar48));
				if (fVar36 <= 1e-05) {
					fVar51 = (UnityEngine_Vector3.zeroVector).z;
				}
				else {
					fVar51 = fVar51 / fVar36;
				}
				fVar36 = (ABS(fVar51) + -0.6) * 60.0;
				if (0.0 < fVar36) {
					fStack_18c = fVar36 * fVar36 + fStack_18c;
				}
				UVar54 = UnityEngine_Transform.get_position(pUVar26);
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
				if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
				if (pUVar22[0] == null) goto LAB_0298e9b8;
				UVar55 = UnityEngine_Transform.get_position(pUVar22[0]);
				fVar52 = UVar54.y + (UVar55.y - UVar54.y) * 0.55;
				fVar36 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x + (UVar55.x - UVar54.x) * 0.55,fVar52, UVar54.z + (UVar55.z - UVar54.z) * 0.55);
				fVar52 = fVar52 - fVar34;
				if (fVar36 < 0.0) {
					fStack_18c = fVar36 * fVar36 + fStack_18c;
				}
				pMVar13 = extraout_x1_51;
				if (0.0 < fVar52) {
					fVar52 = fVar52 * fVar52;
					goto code_r0x0298d354;
				}
			}
			else {
				UVar54 = UnityEngine_Transform.get_position(pUVar26);
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
				if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
				if (pUVar22[0] == null) goto LAB_0298e9b8;
				UVar55 = UnityEngine_Transform.get_position(pUVar22[0]);
				uVar27 = (ulong)(uint)(UVar54.y + (UVar55.y - UVar54.y) * 0.55);
				fVar34 = UVar54.z + (UVar55.z - UVar54.z) * 0.55;
				Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x + (UVar55.x - UVar54.x) * 0.55,uVar27);
				uVar44 = (undefined4)(uVar27 >> 0x20);
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.index, pUVar22 == null)) goto LAB_0298e9b8;
				if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
				pUVar11 = *(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d));
				pMVar13 = extraout_x1_40;
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_41;
				}
				pUVar11 = Wardraft_Dev_HandPoseFit.Tip(pUVar11,pMVar13);
				if (pUVar11 == null) goto LAB_0298e9b8;
				UVar54 = UnityEngine_Transform.get_position(pUVar11);
				fVar51 = UVar54.z;
				fVar48 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x,CONCAT44(uVar44,UVar54.y));
				fVar49 = (fVar49 - fVar34) + 8.0;
				if (0.0 < fVar49) {
					fStack_18c = fVar49 * fVar49 + fStack_18c;
				}
				fVar34 = (fVar51 - fVar34) + 4.0;
				if (0.0 < fVar34) {
					fStack_18c = fVar34 * fVar34 + fStack_18c;
				}
				fVar36 = fVar36 + 6.0;
				if (0.0 < fVar36) {
					fStack_18c = fVar36 * fVar36 + fStack_18c;
				}
				fVar48 = fVar48 + 4.0;
				if (0.0 < fVar48) {
					fStack_18c = fVar48 * fVar48 + fStack_18c;
				}
				pMVar13 = extraout_x1_42;
				if (fVar47 < 0.0) {
					fVar52 = fVar47 * fVar47;
					goto code_r0x0298d354;
				}
			}
			break;
		case 2:
			if (pUStack_c0 == null) goto LAB_0298e9b8;
			pSVar33 = UnityEngine_Object.get_name(pUStack_c0);
			bVar4 = System_String.op_Equality(pSVar33,"SlideGrabPoint");
			if (bVar4) {
				pMVar13 = extraout_x1_25;
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_26;
				}
				pSVar24 = Wardraft_Dev_HandPoseFit.SlideSerrations;
				pUVar11 = Wardraft_Dev_HandPoseFit.GunRoot(pUStack_c0,pMVar13);
				if ((((pUVar11 == null) || (pSVar33 = UnityEngine_Object.get_name(pUVar11), pSVar33 == null)) || (pSVar33 = System_String.Replace(pSVar33,"(Clone)",""), pSVar33 == null)) || (pSVar33 = System_String.Trim(pSVar33), pSVar24 == null)) goto LAB_0298e9b8;
				auVar57 = FUN_042e6ae4(pSVar24,pSVar33,&uStack_1b0, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float>>_TryGetValue__);
				pUVar11 = pUStack_c0;
				pMVar13 = auVar57._8_8_;
				if ((auVar57._0_8_ & 1) == 0) goto code_r0x0298d828;
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_27;
				}
				pUStack_1e0 = Wardraft_Dev_HandPoseFit.GunRoot(pUVar11,pMVar13);
				func_0x026009b8(&pUStack_1e0,pUStack_1e0);
				if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.thumb, pUVar22 == null)) goto LAB_0298e9b8;
				if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
				pUVar20 = pWStack_b8.index;
				if (pUVar20 == null) goto LAB_0298e9b8;
				if ((int)pUVar20.Length == 0) goto LAB_0298e9bc;
				pUVar11 = *(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d));
				if (pUVar11 == null) goto LAB_0298e9b8;
				pUVar26 = *(UnityEngine_Transform_o **) ((long)pUVar20.m_Items + ((long)((pUVar20.Length << 0x20) + -0x100000000) >> 0x1d));
				UVar54 = UnityEngine_Transform.get_position(pUVar11);
				pUVar11 = Wardraft_Dev_HandPoseFit.Tip(pUVar11,method_06);
				if (pUVar11 == null) goto LAB_0298e9b8;
				UVar55 = UnityEngine_Transform.get_position(pUVar11);
				fVar36 = UVar54.y + (UVar55.y - UVar54.y) * 0.55;
				fVar48 = UVar54.z + (UVar55.z - UVar54.z) * 0.55;
				fVar34 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__G_56_4(UVar54.x + (UVar55.x - UVar54.x) * 0.55,&pUStack_1e0);
				if (pUVar26 == null) goto LAB_0298e9b8;
				UVar54 = UnityEngine_Transform.get_position(pUVar26);
				pUVar11 = Wardraft_Dev_HandPoseFit.Tip(pUVar26,method_07);
				if (pUVar11 == null) goto LAB_0298e9b8;
				UVar55 = UnityEngine_Transform.get_position(pUVar11);
				fVar47 = UVar54.y + (UVar55.y - UVar54.y) * 0.55;
				fVar51 = UVar54.z + (UVar55.z - UVar54.z) * 0.55;
				fVar49 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__G_56_4(UVar54.x + (UVar55.x - UVar54.x) * 0.55,&pUStack_1e0);
				auVar57 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,2);
				pMVar13 = auVar57._8_8_;
				lVar7 = auVar57._0_8_;
				if (lVar7 == 0) goto LAB_0298e9b8;
				iVar16 = (int)*(ulong *)(lVar7 + 0x18);
				if (iVar16 == 0) goto LAB_0298e9bc;
				*(float *)(lVar7 + 0x28) = fVar48;
				*(float *)(lVar7 + 0x20) = fVar34;
				*(float *)(lVar7 + 0x24) = fVar36;
				if (iVar16 == 1) goto LAB_0298e9bc;
				*(float *)(lVar7 + 0x2c) = fVar49;
				*(float *)(lVar7 + 0x30) = fVar47;
				*(float *)(lVar7 + 0x34) = fVar51;
				if (0 < iVar16) {
					uVar27 = 0;
					uVar19 = *(ulong *)(lVar7 + 0x18) & 0xffffffff;
					pfVar29 = (float *)(lVar7 + 0x28);
					do {
						if (uVar19 <= uVar27) goto LAB_0298e9bc;
						fVar51 = pfVar29[-2];
						fVar47 = pfVar29[-1];
						fVar48 = *pfVar29;
						fVar36 = (float)uStack_1b0;
						if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar13 = extraout_x1_28;
						}
						fVar36 = (fVar36 + 4.0) - fVar48;
						fVar36 = fVar36 + fVar36;
						if (0.0 < fVar36) {
							fStack_18c = fVar36 * fVar36 + fStack_18c;
						}
						fVar48 = fVar48 - (uStack_1b0._4_4_ + -4.0);
						fVar48 = fVar48 + fVar48;
						if (0.0 < fVar48) {
							fStack_18c = fVar48 * fVar48 + fStack_18c;
						}
						fVar36 = (float)uStack_1a8 - fVar47;
						fVar36 = fVar36 + fVar36;
						if (0.0 < fVar36) {
							fStack_18c = fVar36 * fVar36 + fStack_18c;
						}
						fVar47 = fVar47 - uStack_1a8._4_4_;
						fVar47 = fVar47 + fVar47;
						if (0.0 < fVar47) {
							fStack_18c = fVar47 * fVar47 + fStack_18c;
						}
						fVar36 = ((float)uStack_1a0 + 2.0) - ABS(fVar51);
						fVar36 = fVar36 + fVar36;
						if (0.0 < fVar36) {
							fStack_18c = fVar36 * fVar36 + fStack_18c;
						}
						uVar19 = (ulong)*(uint *)(lVar7 + 0x18);
						uVar27 = uVar27 + 1;
						pfVar29 = pfVar29 + 3;
					} while ((long)uVar27 < (long)(int)*(uint *)(lVar7 + 0x18));
				}
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_29;
				}
				fVar34 = (fVar34 * fVar49) / 40.0 + 3.0;
				if (0.0 < fVar34) {
					fStack_18c = fVar34 * fVar34 + fStack_18c;
				}
				pSVar18 = this.digitGaps;
				if (pSVar18 == null) goto LAB_0298e9b8;
				if ((uint)pSVar18.Length < 3) goto LAB_0298e9bc;
				fVar52 = pSVar18[2] + -3.0;
				fVar52 = fVar52 + fVar52;
				goto code_r0x0298e190;
			}
		code_r0x0298d828:
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (0.0 < fVar50) {
				uVar44 = 0;
				fStack_18c = fVar50 * fVar50 + fStack_18c;
			}
			if (pUStack_c0 == null) goto LAB_0298e9b8;
			x =  UnityEngine_Component.GetComponentInParent<object>(pUStack_c0,true,  Method_UnityEngine_Component_GetComponentInParent<GunSlide>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			pUVar11 = pUStack_c0;
			pMVar13 = extraout_x1_34;
			if (bVar4) {
				if ((pWStack_b0 == null) || (pWStack_b0.rig == null)) goto LAB_0298e9b8;
				rotation = Wardraft_Player_PlayerModelRig.HandAnatomyRotation(pWStack_b0.rig,left);
				UVar54 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
				if (pUVar11 == null) goto LAB_0298e9b8;
				UVar54 = UnityEngine_Transform.InverseTransformDirection(pUVar11,UVar54);
				pMVar13 = extraout_x1_35;
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UVar54.x,CONCAT44(uVar44,UVar54.y));
					pMVar13 = extraout_x1_36;
				}
				fVar34 = (0.3 - UVar54.z) * 40.0;
				if (0.0 < fVar34) {
					fStack_18c = fVar34 * fVar34 + fStack_18c;
				}
			}
			break;
		case 3:
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar13 = extraout_x1_30;
			}
			if (0.0 < fVar52) {
				fVar52 = fVar52 * fVar52;
		code_r0x0298d354:
				fStack_18c = fVar52 + fStack_18c;
			}
			break;
		case 4:
			UVar54 = UnityEngine_Transform.get_position(pUVar26);
			if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.index, pUVar22 == null)) goto LAB_0298e9b8;
			if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
			if (pUVar22[0] == null) goto LAB_0298e9b8;
			UVar55 = UnityEngine_Transform.get_position(pUVar22[0]);
			if ((pWStack_b8 == null) || (pUVar22 = pWStack_b8.grip, pUVar22 == null)) goto LAB_0298e9b8;
			if ((int)pUVar22.Length == 0) goto LAB_0298e9bc;
			if (pUVar22[0] == null) goto LAB_0298e9b8;
			UVar56 = UnityEngine_Transform.get_position(pUVar22[0]);
			fVar50 = UVar54.y + ((UVar55.y + UVar56.y) * 0.5 - UVar54.y) * 0.5;
			fVar49 = UVar54.z + ((UVar55.z + UVar56.z) * 0.5 - UVar54.z) * 0.5;
			fVar34 = (float)Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x + ((UVar55.x + UVar56.x) * 0.5 - UVar54.x) * 0.5);
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = 18.0 - fVar34;
			if (0.0 < fVar34) {
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			fVar34 = fVar50 + -2.0;
			if (0.0 < fVar34) {
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			fVar34 = -60.0 - fVar50;
			if (0.0 < fVar34) {
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			fVar34 = fVar49 + -6.0;
			if (0.0 < fVar34) {
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			fVar49 = -50.0 - fVar49;
			if (0.0 < fVar49) {
				fStack_18c = fVar49 * fVar49 + fStack_18c;
			}
			fVar47 = 6.0 - fVar47;
			if (0.0 < fVar47) {
				fStack_18c = fVar47 * fVar47 + fStack_18c;
			}
			fVar34 = 15.0 - fVar53;
			if (0.0 < fVar34) {
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			fVar53 = fVar53 + -42.0;
			if (0.0 < fVar53) {
				fStack_18c = fVar53 * fVar53 + fStack_18c;
			}
			fVar51 = 24.0 - fVar51;
			if (0.0 < fVar51) {
				fStack_18c = fVar51 * fVar51 + fStack_18c;
			}
			fVar36 = fVar36 + 6.0;
			if (0.0 < fVar36) {
				fStack_18c = fVar36 * fVar36 + fStack_18c;
			}
			fVar48 = -58.0 - fVar48;
			if (0.0 < fVar48) {
				fStack_18c = fVar48 * fVar48 + fStack_18c;
			}
			plVar6 = (long *)func_0x02600adc(UnityEngine_Transform_____TypeInfo,2);
			if ((pWStack_b8 == null) || (plVar6 == (long *)0x0)) goto LAB_0298e9b8;
			pUVar22 = pWStack_b8.index;
			if ((pUVar22 != null) && (lVar7 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto LAB_0298e9c0;
			if ((int)plVar6[3] == 0) goto LAB_0298e9bc;
			plVar6[4] = (long)pUVar22;
			func_0x026009b8(plVar6 + 4,pUVar22);
			if (pWStack_b8 == null) goto LAB_0298e9b8;
			pUVar22 = pWStack_b8.grip;
			if ((pUVar22 != null) && (lVar7 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto LAB_0298e9c0;
			if (*(uint *)(plVar6 + 3) < 2) goto LAB_0298e9bc;
			plVar6[5] = (long)pUVar22;
			func_0x026009b8(plVar6 + 5,pUVar22);
			lVar7 = plVar6[3];
			pMVar13 = extraout_x1_31;
			if ((int)lVar7 < 1) {
				fVar34 = -3.4028235e+38;
			}
			else {
				uVar14 = 0;
				fVar34 = -3.4028235e+38;
				do {
					if ((uint)lVar7 <= uVar14) goto LAB_0298e9bc;
					lVar7 = plVar6[(long)(int)uVar14 + 4];
					if (lVar7 == 0) goto LAB_0298e9b8;
					uVar15 = *(uint *)(lVar7 + 0x18);
					if (0 < (int)uVar15) {
						uVar30 = 0;
						do {
							if (uVar15 <= uVar30) goto LAB_0298e9bc;
							puVar31 = (undefined8 *)(lVar7 + (long)(int)uVar30 * 8 + 0x20);
							if (*puVar31 == null) goto LAB_0298e9b8;
							UVar54 = UnityEngine_Transform.get_position(*puVar31);
							uVar15 = *(uint *)(lVar7 + 0x18);
							uVar1 = uVar30 + 1;
							if ((int)uVar1 < (int)uVar15) {
								if (uVar15 <= uVar1) goto LAB_0298e9bc;
								pUVar11 = *(UnityEngine_Transform_o **)(lVar7 + (long)(int)uVar1 * 8 + 0x20);
							}
							else {
								if (uVar15 <= uVar30) goto LAB_0298e9bc;
								pUVar11 = *puVar31;
								pMVar13 = extraout_x1_32;
								if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar13 = extraout_x1_33;
								}
								pUVar11 = Wardraft_Dev_HandPoseFit.Tip(pUVar11,pMVar13);
							}
							if (pUVar11 == null) goto LAB_0298e9b8;
							UVar55 = UnityEngine_Transform.get_position(pUVar11);
							if (pWStack_b0 == null) goto LAB_0298e9b8;
							if (*(uint *)(lVar7 + 0x18) <= uVar30) goto LAB_0298e9bc;
							if (pWStack_b0.radius == null) goto LAB_0298e9b8;
							bVar4 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( pWStack_b0.radius,*puVar31, (float *)((long)&uStack_1e8 + 4),  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
							uVar27 = (ulong)bVar4;
							iVar16 = 0;
							fVar36 = uStack_1e8._4_4_ * 1000.0;
							if (!bVar4) {
								fVar36 = 8.0;
							}
							do {
								fVar48 = (float)iVar16 * 0.5;
								if (fVar48 < 0.0) {
									fVar48 = 0.0;
								}
								fVar49 = UVar54.y + (UVar55.y - UVar54.y) * fVar48;
								auVar57 = Wardraft_Dev_HandPoseFit.<Evaluate>g__L_56_0(UVar54.x + (UVar55.x - UVar54.x) * fVar48,fVar49, UVar54.z + (UVar55.z - UVar54.z) * fVar48,uVar27,&pUStack_c0, &uStack_190);
								pMVar13 = auVar57._8_8_;
								uVar27 = auVar57._0_8_;
								iVar16 = iVar16 + 1;
								if (fVar34 <= fVar36 + fVar49) {
									fVar34 = fVar36 + fVar49;
								}
							} while (iVar16 != 3);
							uVar15 = *(uint *)(lVar7 + 0x18);
							uVar30 = uVar1;
						} while ((int)uVar1 < (int)uVar15);
					}
					lVar7 = plVar6[3];
					uVar14 = uVar14 + 1;
				} while ((int)uVar14 < (int)lVar7);
			}
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar13 = extraout_x1_39;
			}
			fVar34 = fVar34 + -4.0;
			if (0.0 < fVar34) {
				fStack_18c = fVar34 * fVar34 + fStack_18c;
			}
			fVar52 = fVar52 - fVar50;
			fVar34 = 8.0;
		code_r0x0298e18c:
			fVar52 = fVar52 + fVar34;
		code_r0x0298e190:
			if (0.0 < fVar52) goto code_r0x0298e47c;
		}
		uStack_e0 = CONCAT44(uStack_e0._4_4_,0x7fc00000);
		if (kind == 1) {
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar13 = extraout_x1_46;
			}
			pSVar25 = Wardraft_Dev_HandPoseFit.SightLineCap;
			pUVar11 = Wardraft_Dev_HandPoseFit.GunRoot(pUStack_c0,pMVar13);
			if ((((pUVar11 == null) || (pSVar33 = UnityEngine_Object.get_name(pUVar11), pSVar33 == null)) || (pSVar33 = System_String.Replace(pSVar33,"(Clone)",""), pSVar33 == null)) || (pSVar33 = System_String.Trim(pSVar33), pSVar25 == null)) {
		LAB_0298e9b8:
				ThrowNullReferenceException();
			}
			bVar4 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue(pSVar25, pSVar33,(float *)((long)&uStack_198 + 4),  Method_System_Collections_Generic_Dictionary<string,_float>_TryGetValue__);
			pUVar11 = pUStack_c0;
			if (bVar4) {
				pMVar13 = extraout_x1_47;
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_48;
				}
				pUVar11 = Wardraft_Dev_HandPoseFit.GunRoot(pUVar11,pMVar13);
				plVar6 = (long *)func_0x02600adc(UnityEngine_Transform_____TypeInfo,3);
				if ((pWStack_b8 == null) || (plVar6 == (long *)0x0)) goto LAB_0298e9b8;
				pUVar22 = pWStack_b8.thumb;
				if ((pUVar22 != null) && (lVar7 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) {
		LAB_0298e9c0:
					uVar12 = func_0x02600cac();
					FUN_02600b5c(uVar12,0);
				}
				if ((int)plVar6[3] == 0) {
		LAB_0298e9bc:
					ThrowIndexOutOfRangeException();
				}
				plVar6[4] = (long)pUVar22;
				func_0x026009b8(plVar6 + 4,pUVar22);
				if (pWStack_b8 == null) goto LAB_0298e9b8;
				pUVar22 = pWStack_b8.index;
				if ((pUVar22 != null) && (lVar7 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto LAB_0298e9c0;
				if (*(uint *)(plVar6 + 3) < 2) goto LAB_0298e9bc;
				plVar6[5] = (long)pUVar22;
				func_0x026009b8(plVar6 + 5,pUVar22);
				if (pWStack_b8 == null) goto LAB_0298e9b8;
				pUVar22 = pWStack_b8.grip;
				if ((pUVar22 != null) && (lVar7 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto LAB_0298e9c0;
				if (*(uint *)(plVar6 + 3) < 3) goto LAB_0298e9bc;
				plVar6[6] = (long)pUVar22;
				func_0x026009b8(plVar6 + 6,pUVar22);
				lVar7 = plVar6[3];
				uVar14 = 0;
				fVar34 = -3.4028235e+38;
				do {
					if ((uint)lVar7 <= uVar14) goto LAB_0298e9bc;
					plVar3 = plVar6 + (long)(int)uVar14 + 4;
					uVar15 = 0;
					while( true ) {
						lVar21 = *plVar3;
						if (lVar21 == 0) goto LAB_0298e9b8;
						if ((int)*(uint *)(lVar21 + 0x18) <= (int)uVar15) break;
						if (*(uint *)(lVar21 + 0x18) <= uVar15) goto LAB_0298e9bc;
						lVar7 = (long)(int)uVar15;
						pUVar26 = *(UnityEngine_Transform_o **)(lVar21 + lVar7 * 8 + 0x20);
						if (pUVar26 == null) goto LAB_0298e9b8;
						UVar54 = UnityEngine_Transform.get_position(pUVar26);
						if (*(uint *)(plVar6 + 3) <= uVar14) goto LAB_0298e9bc;
						lVar21 = *plVar3;
						if (lVar21 == 0) goto LAB_0298e9b8;
						uVar1 = *(uint *)(lVar21 + 0x18);
						uVar30 = uVar15 + 1;
						if ((int)uVar30 < (int)uVar1) {
							if (uVar1 <= uVar30) goto LAB_0298e9bc;
							pUVar26 = *(UnityEngine_Transform_o **)(lVar21 + (long)(int)uVar30 * 8 + 0x20);
						}
						else {
							if (uVar1 <= uVar15) goto LAB_0298e9bc;
							pUVar26 = *(UnityEngine_Transform_o **)(lVar21 + lVar7 * 8 + 0x20);
							pMVar13 = extraout_x1_49;
							if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar13 = extraout_x1_50;
							}
							pUVar26 = Wardraft_Dev_HandPoseFit.Tip(pUVar26,pMVar13);
						}
						if (pUVar26 == null) goto LAB_0298e9b8;
						UVar55 = UnityEngine_Transform.get_position(pUVar26);
						if (pWStack_b0 == null) goto LAB_0298e9b8;
						if (*(uint *)(plVar6 + 3) <= uVar14) goto LAB_0298e9bc;
						lVar21 = *plVar3;
						if (lVar21 == 0) goto LAB_0298e9b8;
						if (*(uint *)(lVar21 + 0x18) <= uVar15) goto LAB_0298e9bc;
						if (pWStack_b0.radius == null) goto LAB_0298e9b8;
						bVar4 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( pWStack_b0.radius,*(Il2CppObject **)(lVar21 + lVar7 * 8 + 0x20), (float *)&uStack_1e8,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
						fVar36 = (float)uStack_1e8 * 1000.0;
						if (!bVar4) {
							fVar36 = 8.0;
						}
						if (pUVar11 == null) goto LAB_0298e9b8;
						iVar16 = 0;
						fVar48 = fStack_204;
						do {
							fVar49 = (float)iVar16 * 0.25;
							if ((float)iVar16 * 0.25 < 0.0) {
								fVar49 = 0.0;
							}
							position.z = UVar54.z + (UVar55.z - UVar54.z) * fVar49;
							position.y = UVar54.y + (UVar55.y - UVar54.y) * fVar49;
							position.x = UVar54.x + (UVar55.x - UVar54.x) * fVar49;
							UVar56 = UnityEngine_Transform.InverseTransformPoint(pUVar11,position);
							fVar49 = (fVar36 + UVar56.y * 1000.0) - uStack_198._4_4_;
							iVar16 = iVar16 + 1;
							if (fVar34 <= fVar49) {
								fVar34 = fVar49;
							}
							fStack_204 = fVar48 + fVar49 * fVar49 * 30.0;
							if (fVar49 <= 0.0) {
								fStack_204 = fVar48;
							}
							fVar48 = fStack_204;
						} while (iVar16 != 5);
						lVar7 = plVar6[3];
						uVar15 = uVar30;
						if ((uint)lVar7 <= uVar14) goto LAB_0298e9bc;
					}
					uVar14 = uVar14 + 1;
				} while (uVar14 != 3);
				uStack_e0 = CONCAT44(uStack_e0._4_4_,fVar34);
			}
		}
		fStack_204 = fStack_204 + fStack_18c;
		uStack_f8 = CONCAT44(SQRT(fStack_18c),(undefined4)uStack_f8);
		LAB_0298e864:
		uStack_f0 = CONCAT44(fStack_204,(undefined4)uStack_f0);
		func_0x05699ae0(__return_storage_ptr__,&uStack_120,0x58);
		return;
	}

	public bool CrossSection(Transform frame, out float axisYmm, out float radiusMm)
	{
		System_ValueTuple_bool__float__float__o value;
		bool bVar1;
		bool bVar2;
		bool bVar3;
		System_String_o *a;
		int iVar4;
		UnityEngine_Object_o *x;
		int iVar5;
		int iVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o direction_00;
		float fStack_170;
		float fStack_168;
		System_ValueTuple_bool__float__float__o SStack_120;
		UnityEngine_RaycastHit_o UStack_110;
		UnityEngine_RaycastHit_o UStack_e0;
		System_ValueTuple_bool__float__float__o SStack_b0;

		SStack_b0.Item3 = 0.0;
		SStack_b0.Item1 = false;
		SStack_b0._1_3_ = 0;
		SStack_b0.Item2 = 0.0;
		UStack_e0.m_UV.y = 0.0;
		UStack_e0.m_Collider = 0;
		UStack_e0.m_UV.x = 0.0;
		UStack_e0.m_Point.z = 0.0;
		UStack_e0.m_Normal.x = 0.0;
		UStack_e0.m_Point.x = 0.0;
		UStack_e0.m_Point.y = 0.0;
		UStack_e0.m_FaceID = 0;
		UStack_e0.m_Distance = 0.0;
		UStack_e0.m_Normal.y = 0.0;
		UStack_e0.m_Normal.z = 0.0;
		UStack_110.m_UV.y = 0.0;
		UStack_110.m_Collider = 0;
		UStack_110.m_UV.x = 0.0;
		UStack_110.m_Point.z = 0.0;
		UStack_110.m_Normal.x = 0.0;
		UStack_110.m_Point.x = 0.0;
		UStack_110.m_Point.y = 0.0;
		UStack_110.m_FaceID = 0;
		UStack_110.m_Distance = 0.0;
		UStack_110.m_Normal.y = 0.0;
		UStack_110.m_Normal.z = 0.0;
		*radiusMm = 0.0;
		*axisYmm = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(frame,null);
		x = 0x0;
		if (bVar1) {
			if (frame == null) goto LAB_029999d4;
			x =  UnityEngine_Component.GetComponent<object>(frame, Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return false;
		}
		if (x != null) {
			if (*(float *)&x[2].m_CachedPtr <= 0.0) {
				return false;
			}
			if (this.sections != null) {
				bVar1 = System_Collections_Generic_Dictionary<object,_ValueTuple<bool,_float,_float>>.TryGetValue(this.sections, frame,&SStack_b0,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<bool,_float,_float>>_TryGetValue__);
				if (bVar1) {
		LAB_02999984:
					*axisYmm = SStack_b0.Item2;
					*radiusMm = SStack_b0.Item3;
					return (bool)(SStack_b0.Item1 & 1);
				}
				SStack_120.Item3 = 0.0;
				SStack_120.Item1 = false;
				SStack_120._1_3_ = 0;
				SStack_120.Item2 = 0.0;
				fVar12 = 0.0;
				System_ValueTuple<bool,_float,_float>.ctor(&SStack_120,false,0.0,0.0, Method_System_ValueTuple<bool,_float,_float>__ctor__);
				SStack_b0._0_4_ = SStack_120._0_4_;
				SStack_b0.Item2 = SStack_120.Item2;
				SStack_b0.Item3 = SStack_120.Item3;
				if (frame != null) {
					UVar16 = UnityEngine_Transform.get_up(frame);
					direction = UnityEngine_Transform.get_right(frame);
					UVar17 = UnityEngine_Transform.get_position(frame);
					UVar18 = UnityEngine_Transform.get_forward(frame);
					fVar10 = *(float *)&x[2].m_CachedPtr * 0.5;
					a = UnityEngine_Object.get_name(frame);
					bVar1 = System_String.op_Equality(a,"FrontGrip");
					iVar4 = 0x28;
					if (!bVar1) {
						iVar4 = 1000;
					}
					fVar8 = direction.x * 0.1;
					iVar5 = 0;
					iVar6 = -1;
					fStack_170 = 0.0;
					fVar7 = direction.y * 0.1;
					fVar9 = direction.z * 0.1;
					fStack_168 = 0.0;
					bVar1 = false;
					do {
						if ((-1 < iVar6) && (iVar4 < iVar5 - iVar6)) break;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar11 = (float)iVar5 * 0.001;
						fVar13 = UVar17.x + UVar18.x * fVar10 + UVar16.x * fVar11;
						fVar14 = UVar17.y + UVar18.y * fVar10 + UVar16.y * fVar11;
						origin.y = fVar7 + fVar14;
						fVar15 = UVar17.z + UVar18.z * fVar10 + UVar16.z * fVar11;
						origin.x = fVar8 + fVar13;
						origin.z = fVar9 + fVar15;
						direction_00.y = -direction.y;
						direction_00.x = -direction.x;
						direction_00.z = -direction.z;
						bVar2 = UnityEngine_Physics.Raycast(origin,direction_00,&UStack_e0,0.1,0x40000000,2);
						origin_00.x = fVar13 - fVar8;
						origin_00.y = fVar14 - fVar7;
						origin_00.z = fVar15 - fVar9;
						bVar3 = UnityEngine_Physics.Raycast(origin_00,direction,&UStack_110,0.1,0x40000000,2);
						if (bVar2 && bVar3) {
							if (!bVar1) {
								iVar6 = iVar5;
							}
							fVar13 = UnityEngine_RaycastHit.get_distance(&UStack_e0);
							fVar14 = UnityEngine_RaycastHit.get_distance(&UStack_110);
							fVar15 = (0.1 - fVar13) + (0.1 - fVar14);
							fVar13 = fVar15;
							fVar14 = fVar11;
							if ((fVar15 <= fVar12 + 0.0015) && (fVar13 = fVar12, fVar14 = fStack_170, fVar15 <= fVar12 + -0.0015)) {
								fVar11 = fStack_168;
							}
							fStack_170 = fVar14;
							fVar12 = fVar13;
							fStack_168 = fVar11;
							if (fVar15 < fVar12 * 0.5) break;
						}
						else if (bVar1) break;
						iVar5 = iVar5 + 1;
						bVar1 = bVar2 && bVar3;
					} while (iVar5 != 0x5b);
					if (0.0 < fVar12) {
						SStack_120.Item3 = 0.0;
						SStack_120.Item1 = false;
						SStack_120._1_3_ = 0;
						SStack_120.Item2 = 0.0;
						System_ValueTuple<bool,_float,_float>.ctor(&SStack_120,true,(fStack_168 + fStack_170) * 0.5 * 1000.0,fVar12 * 0.5 * 1000.0,Method_System_ValueTuple<bool,_float,_float>__ctor__);
						SStack_b0._0_4_ = SStack_120._0_4_;
						SStack_b0.Item2 = SStack_120.Item2;
						SStack_b0.Item3 = SStack_120.Item3;
					}
					if (this.sections != null) {
						value.Item2 = SStack_b0.Item2;
						value.Item1 = SStack_b0.Item1;
						value._1_3_ = SStack_b0._1_3_;
						value.Item3 = SStack_b0.Item3;
						System_Collections_Generic_Dictionary<object,_ValueTuple<bool,_float,_float>>.set_Item(this.sections, frame,value,  Method_System_Collections_Generic_Dictionary<Transform,_ValueTuple<bool,_float,_float>>_set_Item__);
						goto LAB_02999984;
					}
				}
			}
		}
		LAB_029999d4:
		ThrowNullReferenceException();
	}

	private static bool MustTouch(GrabKind kind, int finger, int seg, int count)
	{
		bool bVar1;

		if (4 < (uint)kind) {
			return false;
		}
		switch(kind) {
		default:
			if (finger == 2) {
		code_r0x029991d0:
				if (count + -1 == seg || count + -2 == seg) {
					return true;
				}
			}
			break;
		case 1:
		case 4:
			if (finger - 1U < 2) goto code_r0x029991d0;
			break;
		case 2:
			bVar1 = (uint)finger < 2;
			goto code_r0x0299920c;
		}
		bVar1 = finger == 0;
		code_r0x0299920c:
		return (bool)(bVar1 & count + -1 == seg);
	}

	public HandPoseFit.Result Fit(HandPoseFit.Hands h, HandGrabPoint point, bool left, GrabKind kind, int rounds, StringBuilder log)
	{
		System_String_o **ppSVar1;
		long lVar2;
		long lVar3;
		UnityEngine_Vector3_o *pUVar4;
		bool bVar5;
		Wardraft_Dev_HandPoseFit_Hands_o *pWVar6;
		Wardraft_Interaction_HandGrabPoint_o *pWVar7;
		byte bVar8;
		Wardraft_Interaction_HandPose_o *pWVar9;
		bool custom;
		bool bVar10;
		System_Array_o *array;
		long lVar11;
		UnityEngine_Transform_o *frame;
		System_Object_array *args;
		Il2CppObject *pIVar12;
		undefined8 uVar13;
		System_IndexOutOfRangeException_o *__this_00;
		System_String_o *pSVar14;
		MethodInfo **ppMVar15;
		Wardraft_Interaction_FingerPose_o *v;
		MethodInfo *method_00;
		MethodInfo *method_01;
		int iVar16;
		uint uVar17;
		int iVar18;
		int iVar19;
		ulong uVar20;
		ulong uVar21;
		ulong uVar22;
		UnityEngine_Vector3_StaticFields *pUVar23;
		System_String_o *pSVar24;
		uint uVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		UnityEngine_Vector3_o dPos;
		UnityEngine_Vector3_o dPos_00;
		UnityEngine_Vector3_o dRot;
		UnityEngine_Vector3_o dRot_00;
		int iStack_224;
		float fStack_1f4;
		float fStack_1e4;
		Wardraft_Interaction_FingerPose_o aWStack_1e0 [4];
		Wardraft_Interaction_FingerPose_o WStack_188;
		Wardraft_Interaction_FingerPose_o WStack_170;
		Wardraft_Interaction_FingerPose_o WStack_158;
		UnityEngine_Vector3_o UStack_140;
		Wardraft_Dev_HandPoseFit_Result_o WStack_130;
		Wardraft_Dev_HandPoseFit_Hands_o *pWStack_d0;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_c8;
		ulong uStack_c0;
		Wardraft_Dev_HandPoseFit_o *pWStack_b8;
		undefined8 uStack_b0;
		Wardraft_Interaction_HandPose_o *pWStack_a8;

		method_01 = (ulong)(uint)rounds;
		method_00 = (ulong)left;
		pWStack_a8 = 0x0;
		WStack_130.digitFloatWhere = 0x0;
		UStack_140.z = 0.0;
		UStack_140.x = 0.0;
		UStack_140.y = 0.0;
		uStack_b0 = 0;
		pWStack_b8 = 0x0;
		uStack_c0 = 0;
		pWStack_c8 = 0x0;
		WStack_130.wrapLimitMm = 0.0;
		WStack_130.thumbWrapMm = 0.0;
		WStack_130.wrapMm = 0.0;
		WStack_130.cost = 0.0;
		WStack_130.digitFloatMm = 0.0;
		WStack_130._76_4_ = 0;
		WStack_130.sightBlockMm = 0.0;
		WStack_130.vfgSegMaxGapMm = 0.0;
		WStack_130.floatWhere = 0x0;
		WStack_130.worstFloatMm = 0.0;
		WStack_130._20_4_ = 0;
		WStack_130.triggerFrontMm = 0.0;
		WStack_130.unnaturalMm = 0.0;
		WStack_130.triggerGapMm = 0.0;
		WStack_130.triggerSideMm = 0.0;
		WStack_130.clipWhere = 0x0;
		WStack_130.maxClipMm = 0.0;
		WStack_130._4_4_ = 0;
		pWStack_d0 = h;
		func_0x026009b8(&pWStack_d0,h);
		pWStack_c8 = point;
		func_0x026009b8(&pWStack_c8,point);
		uStack_c0 = CONCAT71(uStack_c0._1_7_,left);
		pWStack_b8 = this;
		func_0x026009b8(&pWStack_b8,this);
		uStack_b0 = CONCAT44(uStack_b0._4_4_,kind);
		if (pWStack_c8 != null) {
			pWStack_a8 = Wardraft_Interaction_HandGrabPoint.GetPose(pWStack_c8,(bool)((byte)uStack_c0 & 1));
			func_0x026009b8(&pWStack_a8);
			if ((uStack_c0 & 1) == 0) {
				custom = false;
			}
			else {
				if (pWStack_c8 == null) goto LAB_0299a504;
				custom = pWStack_c8.customLeftHand != false;
			}
			fStack_1f4 = (float)Wardraft_Dev_HandPoseFit.<Fit>g__Cost_61_0(this,&pWStack_d0);
			array = func_0x02600adc(float___TypeInfo,6);
			v = 0x0;
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_8D39D7DABB9764651C3C6C4C08E343A9128BCD90E93ED74E61B2D549BFADC352);
			if (0 < rounds) {
				if (array == null) goto LAB_0299a504;
				iStack_224 = 0;
				do {
					if (0 < (int)*(ulong *)(array + 0x18)) {
						uVar22 = 0;
						uVar20 = *(ulong *)(array + 0x18) & 0xffffffff;
						do {
							if (uVar20 <= uVar22) goto LAB_0299a4b8;
							fVar26 = *(float *)(array + uVar22 * 4 + 0x20);
							iVar16 = 0;
							do {
								if (iVar16 == 0xc) break;
								iVar16 = iVar16 + 1;
								uVar25 = 0;
								bVar5 = false;
								while( true ) {
									if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uVar17 = 6;
									if (Wardraft_Dev_HandPoseFit.FingersOnly != false) {
										uVar17 = 0;
									}
									if (uVar17 <= uVar25) break;
									lVar11 = func_0x02600adc(float___TypeInfo,2);
									if (lVar11 == 0) goto LAB_0299a504;
									iVar18 = (int)*(ulong *)(lVar11 + 0x18);
									if ((iVar18 == 0) || (*(undefined4 *)(lVar11 + 0x20) = 0x3f800000, iVar18 == 1)) goto LAB_0299a4b8;
									*(undefined4 *)(lVar11 + 0x24) = 0xbf800000;
									if (0 < iVar18) {
										uVar20 = 0;
										uVar21 = *(ulong *)(lVar11 + 0x18) & 0xffffffff;
										uVar17 = uVar25 % 3;
										do {
											if (uVar21 <= uVar20) goto LAB_0299a4b8;
											fVar30 = *(float *)(lVar11 + 0x20 + uVar20 * 4);
											pWVar7 = pWStack_c8;
											fVar30 = fVar26 * fVar30;
											pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar27 = (pUVar23.zeroVector).x;
											fVar28 = (pUVar23.zeroVector).y;
											fVar29 = (pUVar23.zeroVector).z;
											fVar32 = fVar30;
											fVar34 = fVar28;
											fVar36 = fVar29;
											if (((uVar17 != 0) && (fVar32 = fVar27, fVar36 = fVar30, uVar17 != 2)) && (fVar34 = fVar30, fVar36 = fVar29, uVar17 != 1)) {
												func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
												__this_00 = func_0x02600c80();
												pSVar14 = func_0x02600a20(&"Invalid Vector3 index!");
												System_IndexOutOfRangeException.ctor(__this_00,pSVar14);
												ppMVar15 = &Method_UnityEngine_Vector3_set_Item__;
		LAB_0299a4f4:
												uVar13 = func_0x02600a20(ppMVar15);
												FUN_02600b5c(__this_00,uVar13);
											}
											fVar30 = fVar36;
											fVar37 = fVar34;
											fVar33 = fVar32;
											if (uVar25 < 3) {
												pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar30 = (pUVar23.zeroVector).z;
												fVar37 = (pUVar23.zeroVector).y;
												fVar33 = (pUVar23.zeroVector).x;
												fVar29 = fVar36 * 0.001;
												fVar28 = fVar34 * 0.001;
												fVar27 = fVar32 * 0.001;
											}
											if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											dPos.y = fVar28;
											dPos.x = fVar27;
											dPos.z = fVar29;
											dRot.y = fVar37;
											dRot.x = fVar33;
											dRot.z = fVar30;
											Wardraft_Dev_HandPoseFit.Apply(pWVar7,custom,dPos,dRot,v);
											fVar30 = (float)Wardraft_Dev_HandPoseFit.<Fit>g__Cost_61_0(this,&pWStack_d0);
											pWVar7 = pWStack_c8;
											if (fStack_1f4 + -0.001 <= fVar30) {
												if (uVar25 < 3) {
													fVar30 = fVar32 * -0.001;
													fVar29 = fVar34 * -0.001;
													fVar28 = fVar36 * -0.001;
												}
												else {
													pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar30 = (pUVar23.zeroVector).x;
													fVar29 = (pUVar23.zeroVector).y;
													fVar28 = (pUVar23.zeroVector).z;
												}
												if (uVar25 < 3) {
													pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar32 = (pUVar23.zeroVector).x;
													fVar34 = (pUVar23.zeroVector).y;
													fVar36 = (pUVar23.zeroVector).z;
												}
												else {
													fVar32 = -fVar32;
													fVar34 = -fVar34;
													fVar36 = -fVar36;
												}
												if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												dPos_00.y = fVar29;
												dPos_00.x = fVar30;
												dPos_00.z = fVar28;
												dRot_00.y = fVar34;
												dRot_00.x = fVar32;
												dRot_00.z = fVar36;
												Wardraft_Dev_HandPoseFit.Apply(pWVar7,custom,dPos_00,dRot_00,v);
											}
											else {
												bVar5 = true;
												fStack_1f4 = fVar30;
											}
											uVar21 = (ulong)*(uint *)(lVar11 + 0x18);
											uVar20 = uVar20 + 1;
										} while ((long)uVar20 < (long)(int)*(uint *)(lVar11 + 0x18));
									}
									uVar25 = uVar25 + 1;
								}
								iVar18 = 0;
								do {
									uVar25 = 0;
									uVar17 = 4;
									if (iVar18 == 0) {
										uVar17 = 5;
									}
									do {
										lVar11 = func_0x02600adc(float___TypeInfo,2);
										if (lVar11 == 0) goto LAB_0299a504;
										iVar19 = (int)*(ulong *)(lVar11 + 0x18);
										if ((iVar19 == 0) || (*(undefined4 *)(lVar11 + 0x20) = 0x3f800000, iVar19 == 1)) goto LAB_0299a4b8;
										*(undefined4 *)(lVar11 + 0x24) = 0xbf800000;
										if (0 < iVar19) {
											uVar20 = 0;
											uVar21 = *(ulong *)(lVar11 + 0x18) & 0xffffffff;
											do {
												pWVar9 = pWStack_a8;
												if (uVar21 <= uVar20) goto LAB_0299a4b8;
												fVar30 = *(float *)(lVar11 + 0x20 + uVar20 * 4);
												if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_Dev_HandPoseFit.GetF(aWStack_1e0,pWVar9,iVar18,v);
												fVar34 = aWStack_1e0[0].twist;
												fVar32 = aWStack_1e0[0].spread;
												fVar27 = aWStack_1e0[0].curl.z;
												fVar29 = aWStack_1e0[0].curl.x;
												fVar28 = aWStack_1e0[0].curl.y;
												fVar30 = fVar26 * fVar30;
												fVar30 = fVar30 + fVar30;
												fVar36 = aWStack_1e0[0].curl.x;
												fVar37 = aWStack_1e0[0].curl.y;
												fVar33 = aWStack_1e0[0].spread;
												fVar31 = aWStack_1e0[0].curl.z;
												fVar35 = aWStack_1e0[0].twist;
												if (uVar25 < 3) {
													if (uVar25 == 0) {
														fVar36 = fVar30 + aWStack_1e0[0].curl.x;
													}
													else if (uVar25 == 1) {
														fVar37 = fVar30 + aWStack_1e0[0].curl.y;
													}
													else {
														if (uVar25 != 2) {
															func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
															__this_00 = func_0x02600c80();
															pSVar14 = func_0x02600a20(&"Invalid Vector3 index!");
															System_IndexOutOfRangeException.ctor(__this_00,pSVar14);
															ppMVar15 = &Method_UnityEngine_Vector3_get_Item__;
															goto LAB_0299a4f4;
														}
														fVar31 = fVar30 + aWStack_1e0[0].curl.z;
													}
												}
												else if (uVar25 == 3) {
													fVar33 = fVar30 + aWStack_1e0[0].spread;
												}
												else {
													fVar35 = fVar30 + aWStack_1e0[0].twist;
												}
												if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												WStack_158.curl.x = fVar36;
												WStack_158.curl.y = fVar37;
												WStack_158.curl.z = fVar31;
												WStack_158.spread = fVar33;
												WStack_158.twist = fVar35;
												bVar10 = Wardraft_Dev_HandPoseFit.WithinLimits(iVar18,&WStack_158,v);
												pWVar9 = pWStack_a8;
												if (bVar10) {
													if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													v = &WStack_170;
													WStack_170.curl.x = fVar36;
													WStack_170.curl.y = fVar37;
													WStack_170.curl.z = fVar31;
													WStack_170.spread = fVar33;
													WStack_170.twist = fVar35;
													Wardraft_Dev_HandPoseFit.SetF(pWVar9,iVar18,v,method_00);
													fVar30 = (float)Wardraft_Dev_HandPoseFit.<Fit>g__Cost_61_0(this,&pWStack_d0);
													pWVar9 = pWStack_a8;
													if (fStack_1f4 + -0.001 <= fVar30) {
														if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														v = &WStack_188;
														WStack_188.curl.z = fVar27;
														WStack_188.spread = fVar32;
														WStack_188.curl.x = fVar29;
														WStack_188.curl.y = fVar28;
														WStack_188.twist = fVar34;
														Wardraft_Dev_HandPoseFit.SetF(pWVar9,iVar18,v,method_00);
													}
													else {
														bVar5 = true;
														fStack_1f4 = fVar30;
													}
												}
												uVar21 = (ulong)*(uint *)(lVar11 + 0x18);
												uVar20 = uVar20 + 1;
											} while ((long)uVar20 < (long)(int)*(uint *)(lVar11 + 0x18));
										}
										uVar25 = uVar25 + 1;
									} while (uVar25 != uVar17);
									iVar18 = iVar18 + 1;
								} while (iVar18 != 3);
							} while (bVar5);
							uVar20 = (ulong)*(uint *)(array + 0x18);
							uVar22 = uVar22 + 1;
						} while ((long)uVar22 < (long)(int)*(uint *)(array + 0x18));
					}
					iStack_224 = iStack_224 + 1;
				} while (iStack_224 != rounds);
			}
			pWVar7 = pWStack_c8;
			pWVar6 = pWStack_d0;
			bVar8 = (byte)uStack_c0;
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HandPoseFit.Pose(pWVar6,pWVar7,(bool)(bVar8 & 1),0.0,(System_Nullable_Vector3__o)ZEXT816(0),method_01);
			pWVar6 = pWStack_d0;
			if (pWStack_c8 != null) {
				iVar16 = (int)uStack_b0;
				bVar8 = (byte)uStack_c0;
				frame = UnityEngine_Component.get_transform(pWStack_c8);
				Wardraft_Dev_HandPoseFit.Evaluate(&WStack_130,this,pWVar6,(bool)(bVar8 & 1),iVar16,1.0,frame,method_01);
				if (log == null) {
		LAB_0299a478:
					func_0x05699ae0(__return_storage_ptr__,&WStack_130,0x58);
					return;
				}
				args = func_0x02600adc(object___TypeInfo,6);
				if ((pWStack_c8 != null) && (pSVar14 = UnityEngine_Object.get_name(pWStack_c8), args != null)) {
					if ((pSVar14 != null) && (lVar11 = func_0x02600b70(pSVar14,(((args.obj).klass)._1).element_class), lVar11 == 0))
					{
		LAB_0299a544:
						uVar13 = func_0x02600cac();
						FUN_02600b5c(uVar13,0);
					}
					if ((int)args.Length != 0) {
						args[0] = pSVar14;
						func_0x026009b8(args.m_Items,pSVar14);
						pSVar14 = "    fitted {0} ({1}): {2}  cost {3:F1}  pos {4:F1} mm rot {5:F0}";
						ppSVar1 = &"R";
						if ((uStack_c0 & 1) != 0) {
							ppSVar1 = &"L";
						}
						pSVar24 = *ppSVar1;
						if ((pSVar24 != null) && (lVar11 = func_0x02600b70(pSVar24,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_0299a544;
						if (1 < (uint)args.Length) {
							args[1] = pSVar24;
							func_0x026009b8(args.m_Items + 1,pSVar24);
							func_0x05699ae0(aWStack_1e0,&WStack_130,0x58);
							pIVar12 =  func_0x02600b74(Wardraft_Dev_HandPoseFit_Result_TypeInfo,aWStack_1e0);
							if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_0299a544;
							if (2 < (uint)args.Length) {
								args[2] = pIVar12;
								func_0x026009b8(args.m_Items + 2,pIVar12);
								fStack_1e4 = fStack_1f4;
								pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_1e4);
								if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_0299a544;
								if (3 < (uint)args.Length) {
									args[3] = pIVar12;
									func_0x026009b8(args.m_Items + 3,pIVar12);
									if (pWStack_c8 == null) goto LAB_0299a504;
									bVar5 = !custom;
									lVar11 = 0x58;
									if (bVar5) {
										lVar11 = 0x30;
									}
									lVar2 = 0x54;
									if (bVar5) {
										lVar2 = 0x2c;
									}
									lVar3 = 0x50;
									if (bVar5) {
										lVar3 = 0x28;
									}
									aWStack_1e0[0].curl.z = *(float *)((long)&pWStack_c8.klass + lVar11) * 1000.0;
									aWStack_1e0[0].curl.y = *(float *)((long)&pWStack_c8.klass + lVar2) * 1000.0;
									aWStack_1e0[0].curl.x = *(float *)((long)&pWStack_c8.klass + lVar3) * 1000.0;
									pIVar12 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,aWStack_1e0);
									if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_0299a544;
									if (4 < (uint)args.Length) {
										args[4] = pIVar12;
										func_0x026009b8(args.m_Items + 4,pIVar12);
										if (pWStack_c8 == null) goto LAB_0299a504;
										pUVar4 = &pWStack_c8.leftRotationOffset;
										if (!custom) {
											pUVar4 = &pWStack_c8.rotationOffset;
										}
										aWStack_1e0[0].curl.z = pUVar4.z;
										aWStack_1e0[0].curl.x = pUVar4.x;
										aWStack_1e0[0].curl.y = pUVar4.y;
										UStack_140._0_8_ = aWStack_1e0[0].curl._0_8_;
										UStack_140.z = aWStack_1e0[0].curl.z;
										pIVar12 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,aWStack_1e0);
										if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_0299a544;
										if (5 < (uint)args.Length) {
											args[5] = pIVar12;
											func_0x026009b8(args.m_Items + 5,pIVar12);
											pSVar14 = System_String.Format(pSVar14,args);
											System_Text_StringBuilder.AppendLine(log,pSVar14);
											goto LAB_0299a478;
										}
									}
								}
							}
						}
					}
		LAB_0299a4b8:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_0299a504:
		ThrowNullReferenceException();
	}

	private static HandPoseFit.State Capture(HandGrabPoint p, HandPose pose, bool custom)
	{
		UnityEngine_Vector3_o *pUVar1;
		undefined8 uStack_78;
		float fStack_70;
		undefined8 uStack_6c;
		float fStack_64;
		undefined8 uStack_60;
		undefined8 uStack_58;
		float fStack_50;
		undefined8 uStack_4c;
		undefined8 uStack_44;
		float fStack_3c;
		undefined8 uStack_38;
		undefined8 uStack_30;
		float fStack_28;
		undefined8 uStack_24;
		undefined8 uStack_1c;
		float fStack_14;

		uStack_78 = 0;
		fStack_70 = 0.0;
		if (p != null) {
			if (custom) {
				fStack_70 = (p.leftPositionOffset).z;
				uStack_78._0_4_ = (p.leftPositionOffset).x;
				uStack_78._4_4_ = (p.leftPositionOffset).y;
				pUVar1 = &p.leftRotationOffset;
			}
			else {
				fStack_70 = (p.positionOffset).z;
				uStack_78._0_4_ = (p.positionOffset).x;
				uStack_78._4_4_ = (p.positionOffset).y;
				pUVar1 = &p.rotationOffset;
			}
			fStack_64 = pUVar1.z;
			uStack_6c._0_4_ = pUVar1.x;
			uStack_6c._4_4_ = pUVar1.y;
			if (pose != null) {
				fStack_50 = (pose.thumb).twist;
				uStack_58 = *(undefined8 *)&(pose.thumb).curl.z;
				uStack_60._0_4_ = (pose.thumb).curl.x;
				uStack_60._4_4_ = (pose.thumb).curl.y;
				fStack_3c = (pose.index).twist;
				uStack_44 = *(undefined8 *)&(pose.index).curl.z;
				uStack_4c._0_4_ = (pose.index).curl.x;
				uStack_4c._4_4_ = (pose.index).curl.y;
				fStack_28 = (pose.grip).twist;
				uStack_30 = *(undefined8 *)&(pose.grip).curl.z;
				uStack_38._0_4_ = (pose.grip).curl.x;
				uStack_38._4_4_ = (pose.grip).curl.y;
				fStack_14 = (pose.indexPulled).twist;
				uStack_1c = *(undefined8 *)&(pose.indexPulled).curl.z;
				uStack_24._0_4_ = (pose.indexPulled).curl.x;
				uStack_24._4_4_ = (pose.indexPulled).curl.y;
				func_0x05699ae0(__return_storage_ptr__,&uStack_78,0x68);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static void Restore(HandGrabPoint p, HandPose pose, bool custom, HandPoseFit.State s)
	{
		undefined1 auStack_1e8 [84];
		undefined8 uStack_194;
		undefined8 uStack_18c;
		float fStack_184;
		undefined1 auStack_180 [64];
		undefined8 uStack_140;
		undefined8 uStack_138;
		float fStack_130;
		undefined8 uStack_118;
		float fStack_110;
		undefined8 uStack_ec;
		undefined8 uStack_e4;
		float fStack_dc;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		float fStack_a0;
		undefined1 auStack_98 [12];
		undefined8 uStack_8c;
		float fStack_84;
		undefined8 uStack_80;
		undefined8 uStack_78;
		float fStack_70;

		if (custom) {
			fStack_110 = (s.pos).z;
			uStack_118._0_4_ = (s.pos).x;
			uStack_118._4_4_ = (s.pos).y;
			if (p == null) goto LAB_0299abfc;
			(p.leftPositionOffset).z = fStack_110;
			(p.leftPositionOffset).x = (float)(undefined4)uStack_118;
			(p.leftPositionOffset).y = (float)uStack_118._4_4_;
			func_0x05699ae0(auStack_98,s,0x68);
			(p.leftRotationOffset).x = (float)(undefined4)uStack_8c;
			(p.leftRotationOffset).y = (float)uStack_8c._4_4_;
			(p.leftRotationOffset).z = fStack_84;
		}
		else {
			fStack_110 = (s.pos).z;
			uStack_118._0_4_ = (s.pos).x;
			uStack_118._4_4_ = (s.pos).y;
			if (p == null) goto LAB_0299abfc;
			(p.positionOffset).z = fStack_110;
			(p.positionOffset).x = (float)(undefined4)uStack_118;
			(p.positionOffset).y = (float)uStack_118._4_4_;
			func_0x05699ae0(auStack_98,s,0x68);
			(p.rotationOffset).x = (float)(undefined4)uStack_8c;
			(p.rotationOffset).y = (float)uStack_8c._4_4_;
			(p.rotationOffset).z = fStack_84;
		}
		func_0x05699ae0(auStack_98,s,0x68);
		uStack_a8 = uStack_78;
		uStack_b0 = uStack_80;
		fStack_a0 = fStack_70;
		if (pose != null) {
			(pose.thumb).twist = fStack_70;
			*(undefined8 *)&(pose.thumb).curl.z = uStack_78;
			(pose.thumb).curl.x = (float)(undefined4)uStack_80;
			(pose.thumb).curl.y = (float)uStack_80._4_4_;
			func_0x05699ae0(&uStack_118,s,0x68);
			*(undefined8 *)&(pose.index).curl.z = uStack_e4;
			(pose.index).curl.x = (float)(undefined4)uStack_ec;
			(pose.index).curl.y = (float)uStack_ec._4_4_;
			(pose.index).twist = fStack_dc;
			func_0x05699ae0(auStack_180,s,0x68);
			*(undefined8 *)&(pose.grip).curl.z = uStack_138;
			(pose.grip).curl.x = (float)(undefined4)uStack_140;
			(pose.grip).curl.y = (float)uStack_140._4_4_;
			(pose.grip).twist = fStack_130;
			func_0x05699ae0(auStack_1e8,s,0x68);
			*(undefined8 *)&(pose.indexPulled).curl.z = uStack_18c;
			(pose.indexPulled).curl.x = (float)(undefined4)uStack_194;
			(pose.indexPulled).curl.y = (float)uStack_194._4_4_;
			(pose.indexPulled).twist = fStack_184;
			return;
		}
		LAB_0299abfc:
		ThrowNullReferenceException();
	}

	public HandPoseFit.Result FitMulti(HandPoseFit.Hands h, HandGrabPoint point, bool left, GrabKind kind, Vector3[] rotSeeds, Vector3[] posSeedsMm, int rounds, StringBuilder log, bool template = True)
	{
		int iVar1;
		uint uVar2;
		Wardraft_Dev_HandPoseFit_c *pWVar3;
		Wardraft_Interaction_HandGrabPoint_o *pWVar4;
		Wardraft_Interaction_HandPose_o *pWVar5;
		byte bVar6;
		Wardraft_Dev_HandPoseFit_Hands_o *h_00;
		System_Collections_Generic_List_ValueTuple_float__HandPoseFit_State___o *__this_00;
		UnityEngine_Transform_o *frame;
		System_Comparison_ValueTuple_float__HandPoseFit_State___o **ppSVar7;
		MethodInfo *method_00;
		MethodInfo *pMVar8;
		UnityEngine_Vector3_array *method_01;
		MethodInfo *method_02;
		ulong uVar9;
		ulong uVar10;
		long lVar11;
		ulong uVar12;
		float *pfVar13;
		float *pfVar14;
		Wardraft_Dev_HandPoseFit___c_o *object;
		int iVar15;
		float *pfVar16;
		System_Comparison_ValueTuple_float__HandPoseFit_State___o *__this_01;
		MethodInfo_3472748 *method_03;
		float *pfVar17;
		float *pfVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		Wardraft_Dev_HandPoseFit_State_o WStack_5a8;
		System_ValueTuple_float__HandPoseFit_State__o SStack_540;
		undefined1 auStack_4a0 [104];
		undefined1 auStack_438 [104];
		undefined1 auStack_3d0 [16];
		undefined1 auStack_3c0 [16];
		undefined8 uStack_3b0;
		undefined8 uStack_3a8;
		undefined1 auStack_3a0 [16];
		undefined8 uStack_390;
		undefined8 uStack_388;
		System_String_o *pSStack_380;
		float fStack_378;
		float fStack_374;
		float fStack_370;
		undefined8 uStack_36c;
		Wardraft_Dev_HandPoseFit_State_o WStack_360;
		undefined1 auStack_2f8 [104];
		float afStack_290 [28];
		Wardraft_Dev_HandPoseFit_State_o WStack_220;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_1b0;
		Wardraft_Interaction_HandPose_o *pWStack_1a8;
		byte bStack_1a0;
		Wardraft_Dev_HandPoseFit_o *pWStack_198;
		Wardraft_Dev_HandPoseFit_Hands_o *pWStack_190;
		byte bStack_188;
		int iStack_184;
		undefined4 uStack_180;
		undefined1 auStack_17c [108];
		System_ValueTuple_float__HandPoseFit_State__o SStack_110;

		method_02 = (ulong)(uint)rounds;
		frame = (ulong)(uint)kind;
		pMVar8 = (ulong)left;
		method_01 = rotSeeds;
		func_0x05699bf0(&pWStack_1a8,0,0x98);
		WStack_220.pulled.spread = 0.0;
		WStack_220.pulled.twist = 0.0;
		afStack_290[0x18] = 0.0;
		afStack_290[0x19] = 0.0;
		WStack_220.grip.curl.z = 0.0;
		WStack_220.grip.spread = 0.0;
		WStack_220.grip.curl.x = 0.0;
		WStack_220.grip.curl.y = 0.0;
		WStack_220.pulled.curl.y = 0.0;
		WStack_220.pulled.curl.z = 0.0;
		WStack_220.grip.twist = 0.0;
		WStack_220.pulled.curl.x = 0.0;
		WStack_220.thumb.twist = 0.0;
		WStack_220.index.curl.x = 0.0;
		WStack_220.thumb.curl.z = 0.0;
		WStack_220.thumb.spread = 0.0;
		WStack_220.index.spread = 0.0;
		WStack_220.index.twist = 0.0;
		WStack_220.index.curl.y = 0.0;
		WStack_220.index.curl.z = 0.0;
		WStack_220.pos.z = 0.0;
		WStack_220.rot.x = 0.0;
		WStack_220.pos.x = 0.0;
		WStack_220.pos.y = 0.0;
		WStack_220.thumb.curl.x = 0.0;
		WStack_220.thumb.curl.y = 0.0;
		WStack_220.rot.y = 0.0;
		WStack_220.rot.z = 0.0;
		afStack_290[0x12] = 0.0;
		afStack_290[0x13] = 0.0;
		afStack_290[0x10] = 0.0;
		afStack_290[0x11] = 0.0;
		afStack_290[0x16] = 0.0;
		afStack_290[0x17] = 0.0;
		afStack_290[0x14] = 0.0;
		afStack_290[0x15] = 0.0;
		afStack_290[10] = 0.0;
		afStack_290[0xb] = 0.0;
		afStack_290[8] = 0.0;
		afStack_290[9] = 0.0;
		afStack_290[0xe] = 0.0;
		afStack_290[0xf] = 0.0;
		afStack_290[0xc] = 0.0;
		afStack_290[0xd] = 0.0;
		afStack_290[2] = 0.0;
		afStack_290[3] = 0.0;
		afStack_290[0] = 0.0;
		afStack_290[1] = 0.0;
		afStack_290[6] = 0.0;
		afStack_290[7] = 0.0;
		afStack_290[4] = 0.0;
		afStack_290[5] = 0.0;
		pWStack_1b0 = point;
		func_0x026009b8(&pWStack_1b0,point);
		pWStack_198 = this;
		func_0x026009b8(&pWStack_198);
		pWStack_190 = h;
		func_0x026009b8(&pWStack_190,h);
		bStack_188 = left;
		iStack_184 = kind;
		if (pWStack_1b0 != null) {
			method_00 = 0x0;
			pWStack_1a8 = Wardraft_Interaction_HandGrabPoint.GetPose(pWStack_1b0,left);
			func_0x026009b8(&pWStack_1a8,pWStack_1a8);
			iVar15 = iStack_184;
			pWVar5 = pWStack_1a8;
			if ((bStack_188 & 1) == 0) {
				bStack_1a0 = false;
			}
			else {
				if (pWStack_1b0 == null) goto LAB_0299b390;
				bStack_1a0 = pWStack_1b0.customLeftHand != false;
			}
			if (_template) {
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HandPoseFit.Template(pWVar5,iVar15,method_00);
			}
			bVar6 = bStack_1a0;
			pWVar5 = pWStack_1a8;
			pWVar4 = pWStack_1b0;
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HandPoseFit.Capture(&WStack_220,pWVar4,pWVar5,(bool)(bVar6 & 1),pMVar8);
			func_0x05699ae0(auStack_17c,&WStack_220,0x68);
			uStack_180 = 0x7f7fffff;
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<float,_HandPoseFit_State>>_TypeInfo);
			System_Collections_Generic_List<ValueTuple<float,_HandPoseFit_State>>.ctor(__this_00,  Method_System_Collections_Generic_List<ValueTuple<float,_HandPoseFit_State>>__ctor__);
			if (rotSeeds != null) {
				if (0 < (int)rotSeeds.Length) {
					pfVar17 = (float *)0x0;
					pfVar13 = (float *)0x0;
					uVar12 = 0;
					uVar9 = rotSeeds.Length & 0xffffffff;
					do {
						if (uVar9 <= uVar12) {
		LAB_0299b394:
							ThrowIndexOutOfRangeException();
						}
						if (posSeedsMm == null) goto LAB_0299b390;
						if (0 < (int)posSeedsMm.Length) {
							uVar9 = 0;
							uVar10 = posSeedsMm.Length & 0xffffffff;
							fVar21 = rotSeeds[uVar12].y;
							fVar22 = rotSeeds[uVar12].z;
							fVar23 = rotSeeds[uVar12].x;
							pfVar14 = pfVar13;
							pfVar16 = &posSeedsMm[0].z;
							pfVar18 = pfVar17;
							do {
								if (uVar10 <= uVar9) goto LAB_0299b394;
								fVar24 = ((pfVar16 + -2)).x;
								fVar20 = pfVar16[-1];
								fVar25 = *pfVar16;
								func_0x05699ae0(afStack_290,&WStack_220,0x68);
								pfVar13 = afStack_290;
								if ((bStack_1a0 & 1) != 0) {
									pfVar13 = pfVar14;
								}
								pfVar17 = (float *)((ulong)afStack_290 | 4);
								pfVar14 = afStack_290;
								fVar19 = -0.001;
								if ((bStack_1a0 & 1) == 0) {
									pfVar17 = pfVar13 + 1;
									pfVar14 = pfVar13;
									fVar19 = 0.001;
								}
								*pfVar14 = fVar24 * fVar19;
								*pfVar17 = fVar20 * 0.001;
								pfVar14[2] = fVar25 * 0.001;
								pfVar17 = afStack_290;
								if ((bStack_1a0 & 1) != 0) {
									pfVar17 = pfVar18;
								}
								fVar20 = -fVar22;
								fVar24 = -fVar21;
								pfVar14 = afStack_290;
								if ((bStack_1a0 & 1) == 0) {
									fVar20 = fVar22;
									fVar24 = fVar21;
									pfVar14 = pfVar17;
								}
								pfVar14[3] = fVar23;
								pfVar14[4] = fVar24;
								pfVar14[5] = fVar20;
								bVar6 = bStack_1a0;
								pWVar5 = pWStack_1a8;
								pWVar4 = pWStack_1b0;
								func_0x05699ae0(auStack_2f8,afStack_290,0x68);
								if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								func_0x05699ae0(&WStack_360,auStack_2f8,0x68);
								Wardraft_Dev_HandPoseFit.Restore(pWVar4,pWVar5,(bool)(bVar6 & 1),&WStack_360,frame);
								Wardraft_Dev_HandPoseFit.Pose(pWStack_190,pWStack_1b0,(bool)(bStack_188 & 1),0.0, (System_Nullable_Vector3__o)ZEXT816(0),method_01);
								iVar15 = iStack_184;
								bVar6 = bStack_188;
								h_00 = pWStack_190;
								if (pWStack_1b0 == null) goto LAB_0299b390;
								frame = UnityEngine_Component.get_transform(pWStack_1b0);
								Wardraft_Dev_HandPoseFit.Evaluate(&SStack_540,this,h_00, (bool)(bVar6 & 1),iVar15,1.0,frame,method_01);
								fVar20 = SStack_540.Item2.index.curl.y;
								pMVar8 = Method_System_ValueTuple<float,_HandPoseFit_State>__ctor__;
								uStack_36c._0_4_ = 0.0;
								uStack_36c._4_4_ = 0.0;
								fStack_370 = 0.0;
								uStack_388._0_4_ = 0.0;
								uStack_388._4_4_ = 0.0;
								uStack_390._0_4_ = 0.0;
								uStack_390._4_4_ = 0.0;
								fStack_378 = 0.0;
								fStack_374 = 0.0;
								pSStack_380 = 0x0;
								uStack_3a8._0_4_ = 0.0;
								uStack_3a8._4_4_ = 0.0;
								uStack_3b0._0_4_ = 0.0;
								uStack_3b0._4_4_ = 0.0;
								auStack_3a0._8_4_ = 0.0;
								auStack_3a0._12_4_ = 0.0;
								auStack_3a0._0_4_ = 0.0;
								auStack_3a0._4_4_ = 0.0;
								auStack_3d0._8_8_ = 0x0;
								auStack_3d0._0_4_ = 0.0;
								auStack_3d0._4_4_ = 0.0;
								auStack_3c0._8_8_ = 0x0;
								auStack_3c0._0_4_ = 0.0;
								auStack_3c0._4_4_ = 0.0;
								func_0x05699ae0(&SStack_540,afStack_290,0x68);
								System_ValueTuple<float,_HandPoseFit_State>.ctor(auStack_3d0,fVar20, &SStack_540, pMVar8);
								pMVar8 = Method_System_Collections_Generic_List<ValueTuple<float,_HandPoseFit_State>>_Add__;
								if (__this_00 == null) goto LAB_0299b390;
								func_0x05699ae0(&SStack_110,auStack_3d0,0x6c);
								lVar11 = *(long *)(__this_00 + 0x10);
								*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
								if (lVar11 == 0) goto LAB_0299b390;
								uVar2 = *(uint *)(__this_00 + 0x18);
								if (uVar2 < *(uint *)(lVar11 + 0x18)) {
									*(uint *)(__this_00 + 0x18) = uVar2 + 1;
									func_0x05699ae0(lVar11 + (long)(int)uVar2 * 0x6c + 0x20,&SStack_110,0x6c);
								}
								else {
									method_03 = *(MethodInfo_3472748 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70);
									func_0x05699ae0(&SStack_540,&SStack_110,0x6c);
									System_Collections_Generic_List<ValueTuple<float,_HandPoseFit_State>>.AddWithResize(__this_00,&SStack_540,method_03);
								}
								uVar2 = (uint)posSeedsMm.Length;
								uVar10 = (ulong)uVar2;
								uVar9 = uVar9 + 1;
								pfVar16 = pfVar16 + 3;
								pfVar14 = pfVar13;
								pfVar18 = pfVar17;
							} while ((long)uVar9 < (long)(int)uVar2);
						}
						uVar2 = (uint)rotSeeds.Length;
						uVar9 = (ulong)uVar2;
						uVar12 = uVar12 + 1;
					} while ((long)uVar12 < (long)(int)uVar2);
				}
				if ((Wardraft_Dev_HandPoseFit_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 = Wardraft_Dev_HandPoseFit_<>c.__9__66_1;
				if (__this_01 == null) {
					if ((Wardraft_Dev_HandPoseFit_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					object = Wardraft_Dev_HandPoseFit_<>c.__9;
					__this_01 =  func_0x02600c80(System_Comparison<ValueTuple<float,_HandPoseFit_State>>_TypeInfo);
					System_Comparison<ValueTuple<float,_HandPoseFit_State>>.ctor(__this_01,object, (longlong)Method_Wardraft_Dev_HandPoseFit_<>c_<FitMulti>b__66_1__, 0x0);
					ppSVar7 = &Wardraft_Dev_HandPoseFit_<>c.__9__66_1;
					*ppSVar7 = __this_01;
					func_0x026009b8(ppSVar7,__this_01);
				}
				if (__this_00 != null) {
					System_Collections_Generic_List<ValueTuple<float,_HandPoseFit_State>>.Sort(__this_00,__this_01,  Method_System_Collections_Generic_List<ValueTuple<float,_HandPoseFit_State>>_Sort__);
					func_0x05699ae0(auStack_438,&WStack_220,0x68);
					Wardraft_Dev_HandPoseFit.<FitMulti>g__Try_66_0(this,auStack_438,&pWStack_1b0);
					iVar15 = 0;
					while( true ) {
						if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_HandPoseFit_TypeInfo);
						}
						bVar6 = bStack_1a0;
						pWVar5 = pWStack_1a8;
						pWVar4 = pWStack_1b0;
						pWVar3 = Wardraft_Dev_HandPoseFit_TypeInfo;
						iVar1 = Wardraft_Dev_HandPoseFit.SeedsToFit;
						if (*(int *)(__this_00 + 0x18) <= iVar1) {
							iVar1 = *(int *)(__this_00 + 0x18);
						}
						if (iVar1 <= iVar15) break;
						System_Collections_Generic_List<ValueTuple<float,_HandPoseFit_State>>.get_Item(&SStack_110,__this_00,iVar15,  Method_System_Collections_Generic_List<ValueTuple<float,_HandPoseFit_State>>_get_Item__);
						func_0x05699ae0(&SStack_540,&SStack_110,0x6c);
						func_0x05699ae0(auStack_4a0,(ulong)&SStack_540 | 4,0x68);
						Wardraft_Dev_HandPoseFit.<FitMulti>g__Try_66_0(this,auStack_4a0,&pWStack_1b0);
						iVar15 = iVar15 + 1;
					}
					func_0x05699ae0(&SStack_540,&pWStack_1b0,0xa0);
					func_0x05699ae0(&SStack_110,&SStack_540.Item2.index.curl.y,0x68);
					if ((pWVar3._2).cctor_finished == 0) {
						func_0x02600b6c(pWVar3);
					}
					func_0x05699ae0(&WStack_5a8,&SStack_110,0x68);
					Wardraft_Dev_HandPoseFit.Restore(pWVar4,pWVar5,(bool)(bVar6 & 1),&WStack_5a8,frame);
					Wardraft_Dev_HandPoseFit.Fit(auStack_3d0,this,pWStack_190,pWStack_1b0, (bool)(bStack_188 & 1),iStack_184,rounds,log,method_02);
					func_0x05699ae0(__return_storage_ptr__,auStack_3d0,0x58);
					return;
				}
			}
		}
		LAB_0299b390:
		ThrowNullReferenceException();
	}

	public HandPoseFit.Result FitFromMirror(HandPoseFit.Hands h, HandGrabPoint point, bool left, GrabKind kind, int rounds, StringBuilder log)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		long lVar5;
		System_String_o **ppSVar6;
		long lVar7;
		bool bVar8;
		Wardraft_Interaction_HandPose_o *pose;
		Wardraft_Interaction_HandPose_o *x;
		UnityEngine_Transform_o *pUVar9;
		System_Object_array *args;
		System_String_o *pSVar10;
		long lVar11;
		Il2CppObject *pIVar12;
		undefined8 uVar13;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar14;
		float fVar15;
		System_String_o *pSVar16;
		float fVar17;
		System_String_o *pSVar18;
		float fVar19;
		System_String_o *pSVar20;
		undefined8 uVar21;
		float fVar22;
		undefined8 uVar23;
		undefined8 uVar24;
		undefined8 uVar25;
		System_String_o *pSVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		System_String_o *pSStack_3a0;
		System_String_o *pSStack_398;
		float fStack_390;
		float fStack_38c;
		System_String_o *pSStack_388;
		System_String_o *pSStack_380;
		float fStack_378;
		UnityEngine_Vector3_o UStack_374;
		float fStack_368;
		float fStack_364;
		UnityEngine_Vector3_o UStack_360;
		float fStack_354;
		float fStack_350;
		UnityEngine_Vector3_o UStack_34c;
		float fStack_340;
		float fStack_33c;
		Wardraft_Dev_HandPoseFit_State_o WStack_338;
		UnityEngine_Vector3_o UStack_2d0;
		float fStack_2c4;
		float fStack_2c0;
		UnityEngine_Vector3_o UStack_2b0;
		float fStack_2a4;
		float fStack_2a0;
		UnityEngine_Vector3_o UStack_290;
		float fStack_284;
		float fStack_280;
		UnityEngine_Vector3_o UStack_270;
		float fStack_264;
		float fStack_260;
		undefined1 auStack_250 [16];
		float fStack_240;
		float fStack_23c;
		System_String_o *pSStack_238;
		System_String_o *pSStack_230;
		float fStack_228;
		float fStack_224;
		float fStack_220;
		float fStack_21c;
		float fStack_218;
		float fStack_214;
		UnityEngine_Vector3_o UStack_210;
		float fStack_204;
		float fStack_200;
		float fStack_1fc;
		float fStack_1f8;
		float fStack_1f4;
		float fStack_1f0;
		float fStack_1ec;
		undefined8 uStack_1e0;
		undefined1 auStack_1d8 [16];
		System_String_o *pSStack_1c8;
		undefined1 auStack_1c0 [16];
		float fStack_1b0;
		undefined1 auStack_1a0 [16];
		float fStack_190;
		undefined1 auStack_180 [16];
		float fStack_170;
		System_String_o *pSStack_160;
		System_String_o *pSStack_158;
		float fStack_150;
		undefined8 uStack_140;
		undefined1 auStack_138 [16];
		System_String_o *pSStack_128;
		System_String_o *pSStack_120;
		System_String_o *pSStack_118;
		undefined8 uStack_110;
		System_String_o *pSStack_108;
		System_String_o *pSStack_100;
		undefined8 uStack_f8;
		float fStack_f0;
		System_String_o *pSStack_e0;
		System_String_o *pSStack_d8;
		undefined8 uStack_d0;
		System_String_o *pSStack_c8;
		System_String_o *pSStack_c0;
		undefined8 uStack_b8;
		float fStack_b0;
		long lStack_a8;

		pMVar14 = (ulong)(uint)rounds;
		method_01 = (ulong)(uint)kind;
		lVar7 = tpidr_el0;
		lStack_a8 = *(long *)(lVar7 + 0x28);
		fStack_b0 = 0.0;
		pSStack_158 = 0x0;
		pSStack_160 = 0x0;
		fStack_150 = 0.0;
		auStack_180._8_4_ = 0.0;
		auStack_180._12_4_ = 0.0;
		auStack_180._0_4_ = 0.0;
		auStack_180._4_4_ = 0.0;
		fStack_170 = 0.0;
		auStack_1a0._8_4_ = 0.0;
		auStack_1a0._12_4_ = 0.0;
		auStack_1a0._0_4_ = 0.0;
		auStack_1a0._4_4_ = 0.0;
		fStack_190 = 0.0;
		auStack_1c0._8_4_ = 0.0;
		auStack_1c0._12_4_ = 0.0;
		auStack_1c0._0_4_ = 0.0;
		auStack_1c0._4_4_ = 0.0;
		fStack_1b0 = 0.0;
		fStack_f0 = 0.0;
		pSStack_d8 = 0x0;
		pSStack_e0 = 0x0;
		pSStack_c8 = 0x0;
		uStack_d0._0_4_ = 0.0;
		uStack_d0._4_4_ = 0.0;
		uStack_b8 = 0;
		pSStack_c0 = 0x0;
		auStack_138._0_4_ = 0.0;
		auStack_138._4_4_ = 0.0;
		uStack_140 = 0;
		pSStack_128 = 0x0;
		auStack_138._8_4_ = 0.0;
		auStack_138._12_4_ = 0.0;
		pSStack_118 = 0x0;
		pSStack_120 = 0x0;
		pSStack_108 = 0x0;
		uStack_110._0_4_ = 0.0;
		uStack_110._4_4_ = 0.0;
		uStack_f8 = 0;
		pSStack_100 = 0x0;
		auStack_1d8._0_4_ = 0.0;
		auStack_1d8._4_4_ = 0.0;
		uStack_1e0 = 0;
		pSStack_1c8 = 0x0;
		auStack_1d8._8_4_ = 0.0;
		auStack_1d8._12_4_ = 0.0;
		if (point == null) goto LAB_0299c17c;
		pose = Wardraft_Interaction_HandGrabPoint.GetPose(point,left);
		x = Wardraft_Interaction_HandGrabPoint.GetPose(point,(bool)(~left & 1));
		if (point.customLeftHand != false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pose,null);
			if (!bVar8) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar8) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Equality(pose,x);
					if (!bVar8) {
						if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						lVar11 = 0x30;
						if (!left) {
							lVar11 = 0x58;
						}
						lVar1 = 0x2c;
						if (!left) {
							lVar1 = 0x54;
						}
						lVar2 = 0x28;
						if (!left) {
							lVar2 = 0x50;
						}
						lVar3 = 0x3c;
						if (!left) {
							lVar3 = 100;
						}
						lVar4 = 0x38;
						if (!left) {
							lVar4 = 0x60;
						}
						lVar5 = 0x34;
						if (!left) {
							lVar5 = 0x5c;
						}
						Wardraft_Dev_HandPoseFit.Pose(h,point,left,0.0,(System_Nullable_Vector3__o)ZEXT816(0),pMVar14);
						pUVar9 = UnityEngine_Component.get_transform(point);
						method_00 = method_01;
						Wardraft_Dev_HandPoseFit.Evaluate(auStack_250,this,h,left,kind,1.0,pUVar9, pMVar14);
						fVar15 = fStack_21c;
						uStack_b8 = CONCAT44(fStack_224,fStack_228);
						uStack_140 = CONCAT44(fStack_214,fStack_218);
						pSStack_128 = CONCAT44(fStack_1fc,fStack_200);
						fStack_b0 = fStack_220;
						pSStack_d8 = auStack_250._8_8_;
						pSStack_e0 = auStack_250._0_8_;
						pSStack_c8 = pSStack_238;
						uStack_d0._0_4_ = fStack_240;
						uStack_d0._4_4_ = fStack_23c;
						pSStack_c0 = pSStack_230;
						auStack_138._0_4_ = UStack_210.x;
						auStack_138._4_4_ = UStack_210.y;
						auStack_138._8_4_ = UStack_210.z;
						auStack_138._12_4_ = fStack_204;
						Wardraft_Dev_HandPoseFit.Capture(auStack_250,point,pose,left,method_00);
						uVar23 = _fStack_240;
						uVar21 = auStack_250._8_8_;
						uVar13 = auStack_250._0_8_;
						auStack_180._12_4_ = fStack_218;
						auStack_180._8_4_ = fStack_21c;
						auStack_180._4_4_ = fStack_220;
						auStack_180._0_4_ = fStack_224;
						fStack_150 = fStack_228;
						fStack_170 = fStack_214;
						pSStack_158 = pSStack_230;
						pSStack_160 = pSStack_238;
						auStack_1c0._4_4_ = fStack_1f8;
						auStack_1c0._0_4_ = fStack_1fc;
						auStack_1a0._8_4_ = UStack_210.z;
						auStack_1a0._12_4_ = fStack_204;
						auStack_1a0._0_4_ = UStack_210.x;
						auStack_1a0._4_4_ = UStack_210.y;
						fStack_190 = fStack_200;
						fStack_1b0 = fStack_1ec;
						auStack_1c0._8_4_ = fStack_1f4;
						auStack_1c0._12_4_ = fStack_1f0;
						if (x == null) {
		LAB_0299c17c:
							ThrowNullReferenceException();
						}
						register0x00005028 = *(undefined8 *)&(x.thumb).curl.z;
						UStack_270.x = (x.thumb).curl.x;
						UStack_270.y = (x.thumb).curl.y;
						fVar17 = *(float *)((long)&point.klass + lVar2);
						fVar27 = *(float *)((long)&point.klass + lVar1);
						fVar28 = *(float *)((long)&point.klass + lVar11);
						fVar29 = *(float *)((long)&point.klass + lVar5);
						fStack_260 = (x.thumb).twist;
						fVar19 = *(float *)((long)&point.klass + lVar4);
						fVar22 = *(float *)((long)&point.klass + lVar3);
						fStack_280 = (x.index).twist;
						register0x00005028 = *(undefined8 *)&(x.index).curl.z;
						UStack_290.x = (x.index).curl.x;
						UStack_290.y = (x.index).curl.y;
						fStack_2a0 = (x.grip).twist;
						register0x00005028 = *(undefined8 *)&(x.grip).curl.z;
						UStack_2b0.x = (x.grip).curl.x;
						UStack_2b0.y = (x.grip).curl.y;
						fStack_2c0 = (x.indexPulled).twist;
						register0x00005028 = *(undefined8 *)&(x.indexPulled).curl.z;
						UStack_2d0.x = (x.indexPulled).curl.x;
						UStack_2d0.y = (x.indexPulled).curl.y;
						if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						WStack_338.thumb.curl.z = UStack_270.z;
						WStack_338.thumb.spread = fStack_264;
						WStack_338.thumb.curl.x = UStack_270.x;
						WStack_338.thumb.curl.y = UStack_270.y;
						WStack_338.thumb.twist = fStack_260;
						WStack_338.index.twist = fStack_280;
						WStack_338.index.curl.z = UStack_290.z;
						WStack_338.index.spread = fStack_284;
						WStack_338.index.curl.x = UStack_290.x;
						WStack_338.index.curl.y = UStack_290.y;
						WStack_338.grip.curl.z = UStack_2b0.z;
						WStack_338.grip.spread = fStack_2a4;
						WStack_338.grip.curl.x = UStack_2b0.x;
						WStack_338.grip.curl.y = UStack_2b0.y;
						WStack_338.grip.twist = fStack_2a0;
						WStack_338.pulled.curl.z = UStack_2d0.z;
						WStack_338.pulled.spread = fStack_2c4;
						WStack_338.pulled.curl.x = UStack_2d0.x;
						WStack_338.pulled.curl.y = UStack_2d0.y;
						WStack_338.pulled.twist = fStack_2c0;
						WStack_338.pos.x = -fVar17;
						WStack_338.pos.y = fVar27;
						WStack_338.pos.z = fVar28;
						WStack_338.rot.x = fVar29;
						WStack_338.rot.y = -fVar19;
						WStack_338.rot.z = -fVar22;
						Wardraft_Dev_HandPoseFit.Restore(point,pose,left,&WStack_338,pUVar9);
						pMVar14 = (ulong)(uint)rounds;
						Wardraft_Dev_HandPoseFit.Fit(auStack_250,this,h,point,left,kind, rounds,0x0,method);
						uStack_f8 = CONCAT44(fStack_224,fStack_228);
						uStack_1e0 = CONCAT44(fStack_214,fStack_218);
						pSStack_118 = auStack_250._8_8_;
						pSStack_120 = auStack_250._0_8_;
						pSStack_108 = pSStack_238;
						uStack_110._0_4_ = fStack_240;
						uStack_110._4_4_ = fStack_23c;
						pSStack_1c8 = CONCAT44(fStack_1fc,fStack_200);
						pSStack_100 = pSStack_230;
						fStack_f0 = fStack_220;
						auStack_1d8._0_4_ = UStack_210.x;
						auStack_1d8._4_4_ = UStack_210.y;
						auStack_1d8._8_4_ = UStack_210.z;
						auStack_1d8._12_4_ = fStack_204;
						if (fVar15 + -0.5 <= fStack_21c) {
							auStack_250._8_8_ = pSStack_158;
							auStack_250._0_8_ = pSStack_160;
							fStack_240 = fStack_150;
							fStack_260 = fStack_170;
							UStack_290.z = (float)auStack_1a0._8_4_;
							fStack_284 = (float)auStack_1a0._12_4_;
							UStack_290.x = (float)auStack_1a0._0_4_;
							UStack_290.y = (float)auStack_1a0._4_4_;
							UStack_270.z = (float)auStack_180._8_4_;
							fStack_264 = (float)auStack_180._12_4_;
							UStack_270.x = (float)auStack_180._0_4_;
							UStack_270.y = (float)auStack_180._4_4_;
							fStack_280 = fStack_190;
							fStack_2a0 = fStack_1b0;
							UStack_2b0.z = (float)auStack_1c0._8_4_;
							fStack_2a4 = (float)auStack_1c0._12_4_;
							UStack_2b0.x = (float)auStack_1c0._0_4_;
							UStack_2b0.y = (float)auStack_1c0._4_4_;
							if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar24 = _fStack_240;
							fStack_378 = fStack_240;
							pSStack_3a0 = uVar13;
							pSStack_398 = uVar21;
							fStack_364 = fStack_260;
							pSStack_380 = auStack_250._8_8_;
							pSStack_388 = auStack_250._0_8_;
							fStack_350 = fStack_280;
							fStack_240 = (float)uVar23;
							fStack_23c = SUB84(uVar23,4);
							fStack_390 = fStack_240;
							fStack_38c = fStack_23c;
							UStack_374.z = UStack_270.z;
							fStack_368 = fStack_264;
							UStack_374.x = UStack_270.x;
							UStack_374.y = UStack_270.y;
							UStack_360.z = UStack_290.z;
							fStack_354 = fStack_284;
							UStack_360.x = UStack_290.x;
							UStack_360.y = UStack_290.y;
							fStack_33c = fStack_2a0;
							UStack_34c.z = UStack_2b0.z;
							fStack_340 = fStack_2a4;
							UStack_34c.x = UStack_2b0.x;
							UStack_34c.y = UStack_2b0.y;
							_fStack_240 = uVar24;
							Wardraft_Dev_HandPoseFit.Restore(point,pose,left,&pSStack_3a0,method_01);
							Wardraft_Dev_HandPoseFit.Pose(h,point,left,0.0,(System_Nullable_Vector3__o)ZEXT816(0),pMVar14);
							__return_storage_ptr__.cost = fVar15;
							pSVar10 = pSStack_e0;
							pSVar16 = pSStack_d8;
							uVar13 = uStack_d0;
							pSVar18 = pSStack_c8;
							pSVar20 = pSStack_c0;
							uVar21 = uStack_b8;
							uVar23 = uStack_140;
							uVar24 = auStack_138._0_8_;
							uVar25 = auStack_138._8_8_;
							pSVar26 = pSStack_128;
							fVar15 = fStack_b0;
						}
						else {
							if (log != null) {
								args = func_0x02600adc(object___TypeInfo,5);
								pSVar10 = UnityEngine_Object.get_name(point);
								if (args == null) goto LAB_0299c17c;
								if ((pSVar10 != null) && (lVar11 = func_0x02600b70(pSVar10,(((args.obj).klass)._1).element_class), lVar11 == 0)) {
		LAB_0299c184:
									uVar13 = func_0x02600cac();
									FUN_02600b5c(uVar13,0);
								}
								if ((int)args.Length == 0) {
		LAB_0299c180:
									ThrowIndexOutOfRangeException();
								}
								args[0] = pSVar10;
								func_0x026009b8(args.m_Items,pSVar10);
								pSVar10 = "    mirrored start better for {0} ({1}): {2}  cost {3:F1} (was {4:F1})";
								ppSVar6 = &"L";
								if (!left) {
									ppSVar6 = &"R";
								}
								pSVar16 = *ppSVar6;
								if ((pSVar16 != null) && (lVar11 = func_0x02600b70(pSVar16,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_0299c184;
								if ((uint)args.Length < 2) goto LAB_0299c180;
								args[1] = pSVar16;
								func_0x026009b8(args.m_Items + 1,pSVar16);
								auStack_250._8_8_ = pSStack_118;
								auStack_250._0_8_ = pSStack_120;
								pSStack_238 = pSStack_108;
								fStack_240 = (float)uStack_110;
								fStack_23c = uStack_110._4_4_;
								fStack_228 = (float)uStack_f8;
								fStack_224 = (float)((ulong)uStack_f8 >> 0x20);
								pSStack_230 = pSStack_100;
								fStack_220 = fStack_f0;
								UStack_210.x = (float)auStack_1d8._0_4_;
								UStack_210.y = (float)auStack_1d8._4_4_;
								fStack_218 = (float)uStack_1e0;
								fStack_214 = (float)((ulong)uStack_1e0 >> 0x20);
								fStack_200 = SUB84(pSStack_1c8,0);
								fStack_1fc = (float)((ulong)pSStack_1c8 >> 0x20);
								UStack_210.z = (float)auStack_1d8._8_4_;
								fStack_204 = (float)auStack_1d8._12_4_;
								pIVar12 =  func_0x02600b74(Wardraft_Dev_HandPoseFit_Result_TypeInfo,auStack_250);
								if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_0299c184;
								if ((uint)args.Length < 3) goto LAB_0299c180;
								args[2] = pIVar12;
								func_0x026009b8(args.m_Items + 2,pIVar12);
								UStack_270.x = fStack_21c;
								pIVar12 = func_0x02600b74(float_TypeInfo,&UStack_270);
								if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_0299c184;
								if ((uint)args.Length < 4) goto LAB_0299c180;
								args[3] = pIVar12;
								func_0x026009b8(args.m_Items + 3,pIVar12);
								UStack_290.x = fVar15;
								pIVar12 = func_0x02600b74(float_TypeInfo,&UStack_290);
								if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_0299c184;
								if ((uint)args.Length < 5) goto LAB_0299c180;
								args[4] = pIVar12;
								func_0x026009b8(args.m_Items + 4,pIVar12);
								pSVar10 = System_String.Format(pSVar10,args);
								System_Text_StringBuilder.AppendLine(log,pSVar10);
							}
							__return_storage_ptr__.cost = fStack_21c;
							pSVar10 = pSStack_120;
							pSVar16 = pSStack_118;
							uVar13 = uStack_110;
							pSVar18 = pSStack_108;
							pSVar20 = pSStack_100;
							uVar21 = uStack_f8;
							uVar23 = uStack_1e0;
							uVar24 = auStack_1d8._0_8_;
							uVar25 = auStack_1d8._8_8_;
							pSVar26 = pSStack_1c8;
							fVar15 = fStack_f0;
						}
						__return_storage_ptr__.wrapMm = fVar15;
						__return_storage_ptr__.floatWhere = pSVar18;
						__return_storage_ptr__.worstFloatMm = (float)uVar13;
						*(float *)&__return_storage_ptr__.field_0x14 = SUB84(uVar13,4);
						__return_storage_ptr__.triggerFrontMm = (float)(int)uVar21;
						__return_storage_ptr__.unnaturalMm = (float)(int)((ulong)uVar21 >> 0x20);
						*(System_String_o **)&__return_storage_ptr__.triggerGapMm = pSVar20;
						__return_storage_ptr__.clipWhere = pSVar16;
						*(System_String_o **)__return_storage_ptr__ = pSVar10;
						__return_storage_ptr__.digitFloatWhere = pSVar26;
						__return_storage_ptr__.digitFloatMm = (float)uVar25;
						*(float *)&__return_storage_ptr__.field_0x4c = SUB84(uVar25,4);
						__return_storage_ptr__.sightBlockMm = (float)uVar24;
						__return_storage_ptr__.vfgSegMaxGapMm = SUB84(uVar24,4);
						__return_storage_ptr__.wrapLimitMm = (float)(int)uVar23;
						__return_storage_ptr__.thumbWrapMm = (float)(int)((ulong)uVar23 >> 0x20);
						goto LAB_0299bb98;
					}
				}
			}
		}
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_HandPoseFit.Pose(h,point,left,0.0,(System_Nullable_Vector3__o)ZEXT816(0),pMVar14);
		pUVar9 = UnityEngine_Component.get_transform(point);
		Wardraft_Dev_HandPoseFit.Evaluate(auStack_250,this,h,left,kind,1.0,pUVar9,pMVar14);
		func_0x05699ae0(__return_storage_ptr__,auStack_250,0x58);
		LAB_0299bb98:
		if (*(long *)(lVar7 + 0x28) == lStack_a8) {
			return;
		}
		FUN_05699c00();
	}

	public HandPoseFit.Result FitPulledIndex(HandPoseFit.Hands h, HandGrabPoint point, bool left, Transform triggerMesh, Quaternion pulledLocal)
	{
		Wardraft_Interaction_FingerPose_o *pWVar1;
		bool bVar2;
		Wardraft_Dev_HandPoseFit_Hands_o *pWVar3;
		Wardraft_Interaction_HandGrabPoint_o *point_00;
		byte bVar4;
		bool bVar5;
		Wardraft_Interaction_HandPose_o *pWVar6;
		long lVar7;
		System_Array_o *array;
		UnityEngine_Transform_o *frame;
		System_IndexOutOfRangeException_o *__this_00;
		System_String_o *message;
		MethodInfo *pMVar8;
		uint uVar9;
		int iVar10;
		int iVar11;
		ulong uVar12;
		ulong uVar13;
		ulong uVar14;
		float *pfVar15;
		float fVar16;
		float fVar17;
		undefined8 uVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		UnityEngine_Quaternion_o value;
		float fStack_18c;
		Wardraft_Dev_HandPoseFit_Result_o WStack_180;
		Wardraft_Interaction_FingerPose_o WStack_128;
		undefined1 auStack_110 [24];
		Wardraft_Interaction_FingerPose_o WStack_f8;
		UnityEngine_Vector3_o UStack_e0;
		float fStack_d4;
		float fStack_d0;
		Wardraft_Dev_HandPoseFit_Hands_o *pWStack_c0;
		Wardraft_Interaction_HandGrabPoint_o *pWStack_b8;
		undefined8 uStack_b0;
		Wardraft_Dev_HandPoseFit_o *pWStack_a8;

		uStack_b0 = 0;
		pWStack_a8 = 0x0;
		WStack_f8.curl.x = 0.0;
		WStack_f8.curl.y = 0.0;
		WStack_f8.curl.z = 0.0;
		WStack_f8.spread = 0.0;
		WStack_f8.twist = 0.0;
		pWStack_b8 = 0x0;
		pWStack_c0 = h;
		func_0x026009b8(&pWStack_c0,h);
		pWStack_b8 = point;
		func_0x026009b8(&pWStack_b8,point);
		uStack_b0 = CONCAT71(uStack_b0._1_7_,left);
		pWStack_a8 = this;
		func_0x026009b8(&pWStack_a8,this);
		if (pWStack_b8 != null) {
			pMVar8 = 0x0;
			pWVar6 = Wardraft_Interaction_HandGrabPoint.GetPose(pWStack_b8,(bool)((byte)uStack_b0 & 1));
			if ((pWVar6 != null) && (pWVar6.indexFollowsTrigger = true, triggerMesh != null)) {
				value = UnityEngine_Transform.get_localRotation(triggerMesh);
				UnityEngine_Transform.set_localRotation(triggerMesh,pulledLocal);
				Wardraft_Dev_HandPoseFit.SyncTrigger(this,triggerMesh,pMVar8);
				fStack_d0 = (pWVar6.indexPulled).twist;
				register0x00005008 = *(undefined8 *)&(pWVar6.indexPulled).curl.z;
				UStack_e0.x = (pWVar6.indexPulled).curl.x;
				UStack_e0.y = (pWVar6.indexPulled).curl.y;
				lVar7 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,9);
				if (lVar7 != 0) {
					uVar9 = (uint)*(ulong *)(lVar7 + 0x18);
					if (uVar9 != 0) {
						fVar19 = (UnityEngine_Vector3.zeroVector).z;
						*(undefined8 *)(lVar7 + 0x20) = *(undefined8 *)&UnityEngine_Vector3.zeroVector;
						*(float *)(lVar7 + 0x28) = fVar19;
						if (uVar9 != 1) {
							*(undefined4 *)(lVar7 + 0x34) = 0;
							*(undefined8 *)(lVar7 + 0x2c) = 0x41200000;
							if (2 < uVar9) {
								*(undefined4 *)(lVar7 + 0x40) = 0;
								*(undefined8 *)(lVar7 + 0x38) = 0x41a00000;
								if (uVar9 != 3) {
									*(undefined4 *)(lVar7 + 0x4c) = 0;
									*(undefined8 *)(lVar7 + 0x44) = 0x4170000000000000;
									if (4 < uVar9) {
										*(undefined4 *)(lVar7 + 0x58) = 0x41200000;
										*(undefined8 *)(lVar7 + 0x50) = 0x4170000041200000;
										if (uVar9 != 5) {
											*(undefined4 *)(lVar7 + 100) = 0x41200000;
											*(undefined8 *)(lVar7 + 0x5c) = 0x41a00000c1200000;
											if (6 < uVar9) {
												uVar18 = NEON_fmov(0x41a00000,4);
												*(undefined8 *)(lVar7 + 0x68) = uVar18;
												*(undefined4 *)(lVar7 + 0x70) = 0;
												if (uVar9 != 7) {
													*(undefined4 *)(lVar7 + 0x7c) = 0x41200000;
													*(undefined8 *)(lVar7 + 0x74) = 0x4120000041f00000;
													if (8 < uVar9) {
														pWVar1 = &pWVar6.indexPulled;
														*(undefined8 *)(lVar7 + 0x80) = 0x41f00000c1700000;
														*(undefined4 *)(lVar7 + 0x88) = 0x41a00000;
														if (0 < (int)uVar9) {
															uVar14 = 0;
															uVar12 = *(ulong *)(lVar7 + 0x18) & 0xffffffff;
															pfVar15 = (float *)(lVar7 + 0x28);
															fVar19 = 3.4028235e+38;
															do {
																if (uVar12 <= uVar14) goto LAB_0299c804;
																WStack_180.maxClipMm = 0.0;
																WStack_180._4_4_ = 0;
																WStack_180.clipWhere = 0x0;
																WStack_180.worstFloatMm = 0.0;
																Wardraft_Interaction_FingerPose.ctor(&WStack_180, pfVar15[-2] + (pWVar6.index).curl.x, pfVar15[-1] + (pWVar6.index).curl.y, *pfVar15 + (pWVar6.index).curl.z,(pWVar6.index).spread, (pWVar6.index).twist);
																if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																auStack_110._16_4_ = WStack_180.worstFloatMm;
																auStack_110._8_8_ = WStack_180.clipWhere;
																auStack_110._0_8_ = WStack_180._0_8_;
																Wardraft_Dev_HandPoseFit.Clamp(&WStack_f8,1, auStack_110,pMVar8);
																(pWVar6.indexPulled).twist = WStack_f8.twist;
																*(undefined8 *)&(pWVar6.indexPulled).curl.z = WStack_f8._8_8_;
																(pWVar1.curl).x = WStack_f8.curl.x;
																(pWVar1.curl).y = WStack_f8.curl.y;
																fVar16 = (float)Wardraft_Dev_HandPoseFit.<FitPulledIndex>g__Cost_68_0(this,&pWStack_c0);
																if (fVar16 < fVar19) {
																	UStack_e0.z = WStack_f8.curl.z;
																	fStack_d4 = WStack_f8.spread;
																	UStack_e0.x = WStack_f8.curl.x;
																	UStack_e0.y = WStack_f8.curl.y;
																	fStack_d0 = WStack_f8.twist;
																	fVar19 = fVar16;
																}
																uVar12 = (ulong)*(uint *)(lVar7 + 0x18);
																uVar14 = uVar14 + 1;
																pfVar15 = pfVar15 + 3;
															} while ((long)uVar14 < (long)(int)*(uint *)(lVar7 + 0x18));
														}
														(pWVar6.indexPulled).twist = fStack_d0;
														*(undefined8 *)&(pWVar6.indexPulled).curl.z = stack0xffffffffffffff28;
														(pWVar1.curl).x = UStack_e0.x;
														(pWVar1.curl).y = UStack_e0.y;
														fStack_18c = (float)Wardraft_Dev_HandPoseFit.<FitPulledIndex>g__Cost_68_0(this,&pWStack_c0);
														array = func_0x02600adc(float___TypeInfo,5);
														pMVar8 = 0x0;
														System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_DCF516824D4208ED66FA126C7670A4969759B410B54240B1E03FA721EC07A649);
														if (array != null) {
															if (0 < (int)*(ulong *)(array + 0x18)) {
																uVar14 = 0;
																uVar12 = *(ulong *)(array + 0x18) & 0xffffffff;
																do {
																	if (uVar12 <= uVar14) goto LAB_0299c804;
																	fVar19 = *(float *)(array + uVar14 * 4 + 0x20);
																	iVar10 = 0;
																	do {
																		if (iVar10 == 0x14) break;
																		iVar10 = iVar10 + 1;
																		bVar2 = false;
																		uVar9 = 0;
																		do {
																			lVar7 = func_0x02600adc(float___TypeInfo,2);
																			if (lVar7 == 0) goto LAB_0299c850;
																			iVar11 = (int)*(ulong *)(lVar7 + 0x18);
																			if ((iVar11 == 0) || (*(undefined4 *)(lVar7 + 0x20) = 0x3f800000, iVar11 == 1)) goto LAB_0299c804;
																			*(undefined4 *)(lVar7 + 0x24) = 0xbf800000;
																			if (0 < iVar11) {
																				uVar12 = 0;
																				uVar13 = *(ulong *)(lVar7 + 0x18) & 0xffffffff;
																				do {
																					if (uVar13 <= uVar12) goto LAB_0299c804;
																					fVar17 = *(float *)(lVar7 + 0x20 + uVar12 * 4);
																					fVar25 = (pWVar6.indexPulled).curl.x;
																					fVar24 = (pWVar6.indexPulled).curl.y;
																					fVar26 = (pWVar6.indexPulled).curl.z;
																					fVar21 = (pWVar6.indexPulled).spread;
																					fVar23 = (pWVar6.indexPulled).twist;
																					fVar16 = fVar24;
																					fVar27 = fVar25;
																					fVar20 = fVar26;
																					if (uVar9 < 3) {
																						fVar22 = fVar21;
																						if (uVar9 == 0) {
																							fVar27 = fVar25 + fVar19 * fVar17 + fVar19 * fVar17;
																						}
																						else if (uVar9 == 1) {
																							fVar16 = fVar24 + fVar19 * fVar17 + fVar19 * fVar17;
																						}
																						else {
																							if (uVar9 != 2) {
																								func_0x02600a20(& System_IndexOutOfRangeException_TypeInfo);
																								__this_00 =  func_0x02600c80();
																								message =  func_0x02600a20(&"Invalid Vector3 index!");
																								System_IndexOutOfRangeException.ctor(__this_00,message);
																								uVar18 = func_0x02600a20(& Method_UnityEngine_Vector3_get_Item__);
																								FUN_02600b5c(__this_00,uVar18);
																							}
																							fVar20 = fVar19 * fVar17 + fVar19 * fVar17 + fVar26;
																						}
																					}
																					else {
																						fVar22 = fVar19 * fVar17 + fVar19 * fVar17 + fVar21;
																					}
																					if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					WStack_128.curl.x = fVar27;
																					WStack_128.curl.y = fVar16;
																					WStack_128.curl.z = fVar20;
																					WStack_128.spread = fVar22;
																					WStack_128.twist = fVar23;
																					bVar5 = Wardraft_Dev_HandPoseFit.WithinLimits(1,&WStack_128,pMVar8);
																					if (bVar5) {
																						(pWVar6.indexPulled).curl.x = fVar27;
																						(pWVar6.indexPulled).curl.y = fVar16;
																						(pWVar6.indexPulled).curl.z = fVar20;
																						(pWVar6.indexPulled).spread = fVar22;
																						(pWVar6.indexPulled).twist = fVar23;
																						fVar16 = (float) Wardraft_Dev_HandPoseFit.<FitPulledIndex>g__Cost_68_0(this,&pWStack_c0);
																						if (fStack_18c + -0.001 <= fVar16) {
																							(pWVar6.indexPulled).curl.x = fVar25;
																							(pWVar6.indexPulled).curl.y = fVar24;
																							(pWVar6.indexPulled).twist = fVar23;
																							(pWVar6.indexPulled).curl.z = fVar26;
																							(pWVar6.indexPulled).spread = fVar21;
																						}
																						else {
																							bVar2 = true;
																							fStack_18c = fVar16;
																						}
																					}
																					uVar13 = (ulong)*(uint *)(lVar7 + 0x18);
																					uVar12 = uVar12 + 1;
																				} while ((long)uVar12 < (long)(int)*(uint *)(lVar7 + 0x18));
																			}
																			uVar9 = uVar9 + 1;
																		} while (uVar9 != 4);
																	} while (bVar2);
																	uVar12 = (ulong)*(uint *)(array + 0x18);
																	uVar14 = uVar14 + 1;
																} while ((long)uVar14 < (long)(int)*(uint *)(array + 0x18));
															}
															point_00 = pWStack_b8;
															pWVar3 = pWStack_c0;
															bVar4 = (byte)uStack_b0;
															if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															Wardraft_Dev_HandPoseFit.Pose(pWVar3,point_00,(bool)(bVar4 & 1),1.0, (System_Nullable_Vector3__o)ZEXT816(0),method);
															pWVar3 = pWStack_c0;
															if (pWStack_b8 != null) {
																bVar4 = (byte)uStack_b0;
																frame = UnityEngine_Component.get_transform(pWStack_b8);
																Wardraft_Dev_HandPoseFit.Evaluate(&WStack_180,this,pWVar3,(bool)(bVar4 & 1),0,1.0,frame, method);
																pMVar8 = 0x58;
																func_0x05699ae0(__return_storage_ptr__,&WStack_180);
																UnityEngine_Transform.set_localRotation(triggerMesh,value);
																Wardraft_Dev_HandPoseFit.SyncTrigger(this,triggerMesh,pMVar8);
																return;
															}
														}
														goto LAB_0299c850;
													}
												}
											}
										}
									}
								}
							}
						}
					}
		LAB_0299c804:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_0299c850:
		ThrowNullReferenceException();
	}

	private static void Apply(HandGrabPoint p, bool custom, Vector3 dPos, Vector3 dRot)
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		UnityEngine_Vector3_o *pUVar3;
		float fVar4;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;

		if (p != null) {
			if (custom) {
				uVar6 = (p.leftPositionOffset).x;
				uVar8 = (p.leftPositionOffset).y;
				pUVar3 = &p.leftRotationOffset;
				pUVar1 = &p.leftRotationOffset;
				(p.leftPositionOffset).x = dPos.x + (float)uVar6;
				(p.leftPositionOffset).y = dPos.y + (float)uVar8;
				(p.leftPositionOffset).z = dPos.z + (p.leftPositionOffset).z;
				pUVar2 = &p.leftRotationOffset;
			}
			else {
				uVar7 = (p.positionOffset).x;
				uVar9 = (p.positionOffset).y;
				pUVar3 = &p.rotationOffset;
				pUVar1 = &p.rotationOffset;
				pUVar2 = &p.rotationOffset;
				(p.positionOffset).x = dPos.x + (float)uVar7;
				(p.positionOffset).y = dPos.y + (float)uVar9;
				(p.positionOffset).z = dPos.z + (p.positionOffset).z;
			}
			fVar4 = pUVar1.y;
			fVar5 = pUVar2.z;
			pUVar3.x = dRot.x + pUVar3.x;
			pUVar1.y = dRot.y + fVar4;
			pUVar2.z = dRot.z + fVar5;
			return;
		}
		ThrowNullReferenceException();
	}

	public static bool WithinLimits(int f, FingerPose p)
	{
		float *pfVar1;
		float *pfVar2;
		bool bVar3;
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 uVar4;
		int iVar5;
		System_ValueTuple_Vector3__Vector3__float__float__float__float__array *pSVar6;
		Wardraft_Interaction_FingerPose_o *pWVar7;
		float fVar8;

		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Dev_HandPoseFit.Limits;
		iVar5 = 0;
		pfVar1 = &(p.curl).z;
		pfVar2 = &(p.curl).y;
		do {
			pWVar7 = p;
			fVar8 = pSVar6[f].Item1.x;
			if (((iVar5 != 0) && (pWVar7 = pfVar2, fVar8 = pSVar6[f].Item1.y, iVar5 != 1)) && (pWVar7 = pfVar1, fVar8 = pSVar6[f].Item1.z, iVar5 != 2)) {
		LAB_029984b0:
				func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
				this = func_0x02600c80();
				message = func_0x02600a20(&"Invalid Vector3 index!");
				System_IndexOutOfRangeException.ctor(this,message);
				uVar4 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
				FUN_02600b5c(this,uVar4);
			}
			if ((pWVar7.curl).x < fVar8 + -0.01) goto LAB_0299848c;
			pWVar7 = p;
			fVar8 = pSVar6[f].Item2.x;
			if (((iVar5 != 0) && (pWVar7 = pfVar2, fVar8 = pSVar6[f].Item2.y, iVar5 != 1)) && (pWVar7 = pfVar1, fVar8 = pSVar6[f].Item2.z, iVar5 != 2)) goto LAB_029984b0;
			if (fVar8 + 0.01 < (pWVar7.curl).x) goto LAB_0299848c;
			iVar5 = iVar5 + 1;
		} while (iVar5 != 3);
		bVar3 = false;
		if ((pSVar6[f].Item3 + -0.01 <= p.spread) && (p.spread <= pSVar6[f].Item4 + 0.01)) {
			if (pSVar6[f].Item5 + -0.01 <= p.twist) {
				bVar3 = p.twist <= pSVar6[f].Item6 + 0.01;
			}
			else {
		LAB_0299848c:
				bVar3 = false;
			}
		}
		return bVar3;
	}

	public static FingerPose Clamp(int f, FingerPose p)
	{
		float *pfVar1;
		bool bVar2;
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 uVar3;
		int iVar4;
		System_ValueTuple_Vector3__Vector3__float__float__float__float__array *pSVar5;
		Wardraft_Interaction_FingerPose_o *pWVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;

		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_Dev_HandPoseFit.Limits;
		if (pSVar5 != null) {
			fVar13 = pSVar5[f].Item1.x;
			fVar14 = pSVar5[f].Item1.y;
			fVar10 = pSVar5[f].Item1.z;
			fVar15 = pSVar5[f].Item2.x;
			fVar16 = pSVar5[f].Item2.y;
			fVar12 = pSVar5[f].Item2.z;
			fVar8 = pSVar5[f].Item3;
			fVar11 = pSVar5[f].Item4;
			fVar7 = pSVar5[f].Item5;
			fVar9 = pSVar5[f].Item6;
			iVar4 = 0;
			pfVar1 = &(p.curl).y;
			do {
				fVar17 = (p.curl).x;
				bVar2 = fVar13 <= fVar17;
				pWVar6 = p;
				fVar18 = fVar15;
				fVar19 = fVar13;
				if (fVar17 <= fVar15) {
					fVar18 = fVar17;
				}
				while( true ) {
					if (!bVar2) {
						fVar18 = fVar19;
					}
					(pWVar6.curl).x = fVar18;
					iVar4 = iVar4 + 1;
					if (iVar4 == 0) break;
					if (iVar4 != 1) {
						if (iVar4 != 2) {
							func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
							this = func_0x02600c80();
							message = func_0x02600a20(&"Invalid Vector3 index!");
							System_IndexOutOfRangeException.ctor(this,message);
							uVar3 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
							FUN_02600b5c(this,uVar3);
						}
						fVar13 = (p.curl).z;
						fVar14 = p.spread;
						if (fVar13 <= fVar12) {
							fVar12 = fVar13;
						}
						if (fVar13 < fVar10) {
							fVar12 = fVar10;
						}
						fVar10 = p.twist;
						if (fVar14 <= fVar11) {
							fVar11 = fVar14;
						}
						if (fVar14 < fVar8) {
							fVar11 = fVar8;
						}
						(p.curl).z = fVar12;
						p.spread = fVar11;
						if (fVar10 <= fVar9) {
							fVar9 = fVar10;
						}
						if (fVar10 < fVar7) {
							fVar9 = fVar7;
						}
						p.twist = fVar9;
						uVar3 = *(undefined8 *)&(p.curl).z;
						fVar9 = (p.curl).x;
						fVar11 = (p.curl).y;
						__return_storage_ptr__.twist = p.twist;
						*(undefined8 *)&(__return_storage_ptr__.curl).z = uVar3;
						(__return_storage_ptr__.curl).x = fVar9;
						(__return_storage_ptr__.curl).y = fVar11;
						return;
					}
					fVar17 = *pfVar1;
					bVar2 = fVar14 <= fVar17;
					pWVar6 = pfVar1;
					fVar18 = fVar16;
					fVar19 = fVar14;
					if (fVar17 <= fVar16) {
						fVar18 = fVar17;
					}
				}
			} while( true );
		}
		ThrowNullReferenceException();
	}

	public static float LimitViolation(HandPose pose)
	{
		undefined1 auVar1 [16];
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		float fStack_b0;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		float fStack_90;
		undefined8 uStack_80;
		undefined8 uStack_78;
		float fStack_70;
		undefined8 uStack_60;
		undefined8 uStack_58;
		float fStack_50;
		undefined8 uStack_40;
		undefined8 uStack_38;
		float fStack_30;
		float afStack_18 [2];

		auVar1._8_8_ = method;
		auVar1._0_8_ = pose;
		afStack_18[0] = 0.0;
		if (pose != null) {
			fStack_30 = (pose.thumb).twist;
			uStack_38 = *(undefined8 *)&(pose.thumb).curl.z;
			uStack_40._0_4_ = (pose.thumb).curl.x;
			uStack_40._4_4_ = (pose.thumb).curl.y;
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uStack_58 = uStack_38;
			uStack_60 = uStack_40;
			fStack_50 = fStack_30;
			Wardraft_Dev_HandPoseFit.<LimitViolation>g__Check_73_0(0,&uStack_60,afStack_18);
			fStack_70 = (pose.index).twist;
			uStack_78 = *(undefined8 *)&(pose.index).curl.z;
			uStack_80._0_4_ = (pose.index).curl.x;
			uStack_80._4_4_ = (pose.index).curl.y;
			Wardraft_Dev_HandPoseFit.<LimitViolation>g__Check_73_0(1,&uStack_80,afStack_18);
			fStack_90 = (pose.grip).twist;
			uStack_98 = *(undefined8 *)&(pose.grip).curl.z;
			uStack_a0._0_4_ = (pose.grip).curl.x;
			uStack_a0._4_4_ = (pose.grip).curl.y;
			Wardraft_Dev_HandPoseFit.<LimitViolation>g__Check_73_0(2,&uStack_a0,afStack_18);
			fStack_b0 = (pose.indexPulled).twist;
			uStack_b8 = *(undefined8 *)&(pose.indexPulled).curl.z;
			uStack_c0._0_4_ = (pose.indexPulled).curl.x;
			uStack_c0._4_4_ = (pose.indexPulled).curl.y;
			Wardraft_Dev_HandPoseFit.<LimitViolation>g__Check_73_0(1,&uStack_c0,afStack_18);
			return afStack_18[0];
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	private static void Template(HandPose pose, GrabKind kind)
	{
		float knuckle;
		float middle;
		float tip;
		float spread;
		Wardraft_Interaction_FingerPose_o WStack_f0;
		Wardraft_Interaction_FingerPose_o WStack_d0;
		Wardraft_Interaction_FingerPose_o WStack_b0;
		Wardraft_Interaction_FingerPose_o WStack_98;
		Wardraft_Interaction_FingerPose_o WStack_80;
		Wardraft_Interaction_FingerPose_o WStack_68;
		Wardraft_Interaction_FingerPose_o WStack_50;

		switch(kind) {
		case 0:
			WStack_50.curl.x = 0.0;
			WStack_50.curl.y = 0.0;
			WStack_50.curl.z = 0.0;
			WStack_50.spread = 0.0;
			WStack_50.twist = 0.0;
			Wardraft_Interaction_FingerPose.ctor(&WStack_50,56.5,0.0,0.0,34.0,-48.0);
			if (pose == null) goto LAB_0299b820;
			(pose.thumb).twist = WStack_50.twist;
			*(undefined8 *)&(pose.thumb).curl.z = WStack_50._8_8_;
			(pose.thumb).curl.x = WStack_50.curl.x;
			(pose.thumb).curl.y = WStack_50.curl.y;
			WStack_68.curl.x = 0.0;
			WStack_68.curl.y = 0.0;
			WStack_68.curl.z = 0.0;
			WStack_68.spread = 0.0;
			WStack_68.twist = 0.0;
			Wardraft_Interaction_FingerPose.ctor(&WStack_68,16.5,39.5,76.5,8.5,0.0);
			(pose.index).twist = WStack_68.twist;
			*(undefined8 *)&(pose.index).curl.z = WStack_68._8_8_;
			(pose.index).curl.x = WStack_68.curl.x;
			(pose.index).curl.y = WStack_68.curl.y;
			WStack_80.curl.x = 0.0;
			WStack_80.curl.y = 0.0;
			WStack_80.curl.z = 0.0;
			WStack_80.spread = 0.0;
			WStack_80.twist = 0.0;
			Wardraft_Interaction_FingerPose.ctor(&WStack_80,14.5,51.5,74.5,8.5,0.0);
			(pose.indexPulled).twist = WStack_80.twist;
			*(undefined8 *)&(pose.indexPulled).curl.z = WStack_80._8_8_;
			(pose.indexPulled).curl.x = WStack_80.curl.x;
			(pose.indexPulled).curl.y = WStack_80.curl.y;
			WStack_98.curl.x = 0.0;
			WStack_98.curl.y = 0.0;
			WStack_98.curl.z = 0.0;
			WStack_98.spread = 0.0;
			WStack_98.twist = 0.0;
			Wardraft_Interaction_FingerPose.ctor(&WStack_98,72.0,89.5,42.5,13.0,0.0);
			WStack_80.curl._0_8_ = WStack_98.curl._0_8_;
			WStack_80._8_8_ = WStack_98._8_8_;
			WStack_80.twist = WStack_98.twist;
			goto LAB_0299b804;
		case 1:
			WStack_50.curl.x = 0.0;
			WStack_50.curl.y = 0.0;
			WStack_50.curl.z = 0.0;
			WStack_50.spread = 0.0;
			WStack_50.twist = 0.0;
			Wardraft_Interaction_FingerPose.ctor(&WStack_50,47.0,9.0,7.0,30.0,7.5);
			if (pose == null) goto LAB_0299b820;
			(pose.thumb).twist = WStack_50.twist;
			*(undefined8 *)&(pose.thumb).curl.z = WStack_50._8_8_;
			(pose.thumb).curl.x = WStack_50.curl.x;
			(pose.thumb).curl.y = WStack_50.curl.y;
			WStack_68.curl.x = 0.0;
			WStack_68.curl.y = 0.0;
			WStack_68.curl.z = 0.0;
			WStack_68.spread = 0.0;
			WStack_68.twist = 0.0;
			Wardraft_Interaction_FingerPose.ctor(&WStack_68,18.0,63.5,70.5,-9.0,0.0);
			(pose.index).twist = WStack_68.twist;
			*(undefined8 *)&(pose.index).curl.z = WStack_68._8_8_;
			(pose.index).curl.x = WStack_68.curl.x;
			(pose.index).curl.y = WStack_68.curl.y;
			knuckle = 22.5;
			middle = 84.5;
			tip = 45.5;
			spread = 17.5;
			break;
		default:
			if (pose != null) {
				WStack_50._8_8_ = *(undefined8 *)&(pose.thumb).curl.z;
				WStack_50.curl.x = (pose.thumb).curl.x;
				WStack_50.curl.y = (pose.thumb).curl.y;
				WStack_50.twist = (pose.thumb).twist;
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WStack_b0.twist = WStack_50.twist;
				WStack_b0.curl.z = WStack_50.curl.z;
				WStack_b0.spread = WStack_50.spread;
				WStack_b0.curl.x = WStack_50.curl.x;
				WStack_b0.curl.y = WStack_50.curl.y;
				Wardraft_Dev_HandPoseFit.Clamp(&WStack_68,0,&WStack_b0,method);
				(pose.thumb).twist = WStack_68.twist;
				*(undefined8 *)&(pose.thumb).curl.z = WStack_68._8_8_;
				(pose.thumb).curl.x = WStack_68.curl.x;
				(pose.thumb).curl.y = WStack_68.curl.y;
				WStack_d0.twist = (pose.index).twist;
				WStack_d0._8_8_ = *(undefined8 *)&(pose.index).curl.z;
				WStack_d0.curl.x = (pose.index).curl.x;
				WStack_d0.curl.y = (pose.index).curl.y;
				Wardraft_Dev_HandPoseFit.Clamp(&WStack_80,1,&WStack_d0,method);
				WStack_f0.twist = (pose.grip).twist;
				WStack_f0._8_8_ = *(undefined8 *)&(pose.grip).curl.z;
				WStack_f0.curl.x = (pose.grip).curl.x;
				WStack_f0.curl.y = (pose.grip).curl.y;
				(pose.index).twist = WStack_80.twist;
				*(undefined8 *)&(pose.index).curl.z = WStack_80._8_8_;
				(pose.index).curl.x = WStack_80.curl.x;
				(pose.index).curl.y = WStack_80.curl.y;
				Wardraft_Dev_HandPoseFit.Clamp(&WStack_98,2,&WStack_f0,method);
				WStack_80.curl._0_8_ = WStack_98.curl._0_8_;
				WStack_80._8_8_ = WStack_98._8_8_;
				WStack_80.twist = WStack_98.twist;
				goto LAB_0299b804;
			}
			goto LAB_0299b820;
		case 3:
			WStack_50.curl.x = 0.0;
			WStack_50.curl.y = 0.0;
			WStack_50.curl.z = 0.0;
			WStack_50.spread = 0.0;
			WStack_50.twist = 0.0;
			Wardraft_Interaction_FingerPose.ctor(&WStack_50,58.0,0.0,0.0,57.0,-10.5);
			if (pose == null) goto LAB_0299b820;
			(pose.thumb).twist = WStack_50.twist;
			*(undefined8 *)&(pose.thumb).curl.z = WStack_50._8_8_;
			(pose.thumb).curl.x = WStack_50.curl.x;
			(pose.thumb).curl.y = WStack_50.curl.y;
			WStack_68.curl.x = 0.0;
			WStack_68.curl.y = 0.0;
			WStack_68.curl.z = 0.0;
			WStack_68.spread = 0.0;
			WStack_68.twist = 0.0;
			Wardraft_Interaction_FingerPose.ctor(&WStack_68,69.0,76.0,59.0,14.5,0.0);
			(pose.index).twist = WStack_68.twist;
			*(undefined8 *)&(pose.index).curl.z = WStack_68._8_8_;
			(pose.index).curl.x = WStack_68.curl.x;
			(pose.index).curl.y = WStack_68.curl.y;
			spread = 12.5;
			knuckle = 62.5;
			middle = 84.0;
			tip = 57.5;
			break;
		case 4:
			WStack_50.curl.x = 0.0;
			WStack_50.curl.y = 0.0;
			WStack_50.curl.z = 0.0;
			WStack_50.spread = 0.0;
			WStack_50.twist = 0.0;
			Wardraft_Interaction_FingerPose.ctor(&WStack_50,15.0,5.0,0.0,25.0,-10.0);
			if (pose != null) {
				(pose.thumb).twist = WStack_50.twist;
				*(undefined8 *)&(pose.thumb).curl.z = WStack_50._8_8_;
				(pose.thumb).curl.x = WStack_50.curl.x;
				(pose.thumb).curl.y = WStack_50.curl.y;
				WStack_68.curl.x = 0.0;
				WStack_68.curl.y = 0.0;
				WStack_68.curl.z = 0.0;
				WStack_68.spread = 0.0;
				WStack_68.twist = 0.0;
				Wardraft_Interaction_FingerPose.ctor(&WStack_68,40.0,55.0,35.0,0.0,0.0);
				(pose.index).twist = WStack_68.twist;
				*(undefined8 *)&(pose.index).curl.z = WStack_68._8_8_;
				(pose.index).curl.x = WStack_68.curl.x;
				(pose.index).curl.y = WStack_68.curl.y;
				(pose.indexPulled).twist = WStack_68.twist;
				*(undefined8 *)&(pose.indexPulled).curl.z = WStack_68._8_8_;
				(pose.indexPulled).curl.x = WStack_68.curl.x;
				(pose.indexPulled).curl.y = WStack_68.curl.y;
				WStack_80.curl.x = 0.0;
				WStack_80.curl.y = 0.0;
				WStack_80.curl.z = 0.0;
				WStack_80.spread = 0.0;
				WStack_80.twist = 0.0;
				Wardraft_Interaction_FingerPose.ctor(&WStack_80,45.0,65.0,40.0,10.0,0.0);
				pose.indexFollowsTrigger = false;
				goto LAB_0299b804;
			}
		LAB_0299b820:
			ThrowNullReferenceException();
		}
		WStack_80.twist = 0.0;
		WStack_80.curl.z = 0.0;
		WStack_80.spread = 0.0;
		WStack_80.curl.x = 0.0;
		WStack_80.curl.y = 0.0;
		Wardraft_Interaction_FingerPose.ctor(&WStack_80,knuckle,middle,tip,spread,0.0);
		LAB_0299b804:
		(pose.grip).twist = WStack_80.twist;
		*(undefined8 *)&(pose.grip).curl.z = WStack_80._8_8_;
		(pose.grip).curl.x = WStack_80.curl.x;
		(pose.grip).curl.y = WStack_80.curl.y;
		return;
	}

	private static FingerPose GetF(HandPose p, int f)
	{
		float fVar1;
		undefined8 uVar2;
		undefined8 uVar3;

		if (f == 0) {
			if (p == null) goto LAB_0299832c;
			fVar1 = (p.thumb).twist;
			uVar3 = *(undefined8 *)&(p.thumb).curl.z;
			uVar2._0_4_ = (p.thumb).curl.x;
			uVar2._4_4_ = (p.thumb).curl.y;
		}
		else if (f == 1) {
			if (p == null) {
		LAB_0299832c:
				ThrowNullReferenceException();
			}
			fVar1 = (p.index).twist;
			uVar3 = *(undefined8 *)&(p.index).curl.z;
			uVar2._0_4_ = (p.index).curl.x;
			uVar2._4_4_ = (p.index).curl.y;
		}
		else {
			if (p == null) goto LAB_0299832c;
			fVar1 = (p.grip).twist;
			uVar3 = *(undefined8 *)&(p.grip).curl.z;
			uVar2._0_4_ = (p.grip).curl.x;
			uVar2._4_4_ = (p.grip).curl.y;
		}
		__return_storage_ptr__.twist = fVar1;
		*(undefined8 *)&(__return_storage_ptr__.curl).z = uVar3;
		(__return_storage_ptr__.curl).x = (float)(int)uVar2;
		(__return_storage_ptr__.curl).y = (float)(int)((ulong)uVar2 >> 0x20);
		return;
	}

	private static void SetF(HandPose p, int f, FingerPose v)
	{
		float fVar1;
		float fVar2;
		undefined8 uVar3;

		if (f == 1) {
			uVar3 = *(undefined8 *)&(v.curl).z;
			fVar1 = (v.curl).x;
			fVar2 = (v.curl).y;
			if (p == null) goto LAB_02998594;
			(p.index).twist = v.twist;
			*(undefined8 *)&(p.index).curl.z = uVar3;
			(p.index).curl.x = fVar1;
			(p.index).curl.y = fVar2;
		}
		else if (f == 0) {
			uVar3 = *(undefined8 *)&(v.curl).z;
			fVar1 = (v.curl).x;
			fVar2 = (v.curl).y;
			if (p == null) {
		LAB_02998594:
				ThrowNullReferenceException();
			}
			(p.thumb).twist = v.twist;
			*(undefined8 *)&(p.thumb).curl.z = uVar3;
			(p.thumb).curl.x = fVar1;
			(p.thumb).curl.y = fVar2;
		}
		else {
			uVar3 = *(undefined8 *)&(v.curl).z;
			fVar1 = (v.curl).x;
			fVar2 = (v.curl).y;
			if (p == null) goto LAB_02998594;
			(p.grip).twist = v.twist;
			*(undefined8 *)&(p.grip).curl.z = uVar3;
			(p.grip).curl.x = fVar1;
			(p.grip).curl.y = fVar2;
		}
		return;
	}

	private static void .cctor()
	{
		uint uVar1;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
		UnityEngine_Vector3_array *pUVar3;
		UnityEngine_Vector3_array **ppUVar4;
		System_Collections_Generic_Dictionary_string__ValueTuple_float__float__float__float__float___o **ppSVar5;
		System_Collections_Generic_Dictionary_string__ValueTuple_float__float___o **ppSVar6;
		System_Collections_Generic_Dictionary_string__float__o *pSVar7;
		System_Collections_Generic_Dictionary_string__float__o **ppSVar8;
		System_String_array *pSVar9;
		System_String_array **ppSVar10;
		System_ValueTuple_Vector3__Vector3__float__float__float__float__array *pSVar11;
		System_ValueTuple_Vector3__Vector3__float__float__float__float__array **ppSVar12;
		UnityEngine_Vector3_o item1;
		UnityEngine_Vector3_o item2;
		UnityEngine_Vector3_o item2_00;
		UnityEngine_Vector3_o item2_01;
		System_ValueTuple_Vector3__Vector3__float__float__float__float__o SStack_1a0;
		UnityEngine_Vector3_o aUStack_170 [4];
		System_ValueTuple_Vector3__Vector3__float__float__float__float__o SStack_140;
		Il2CppObject *pIStack_110;
		float fStack_108;
		float fStack_104;
		float fStack_100;
		float fStack_fc;
		float fStack_f8;
		float fStack_f4;
		float fStack_f0;
		float fStack_ec;
		System_ValueTuple_Vector3__Vector3__float__float__float__float__o SStack_e0;
		System_ValueTuple_float__float__o SStack_b0;
		Il2CppObject *pIStack_a8;
		undefined8 uStack_a0;
		float fStack_98;
		System_ValueTuple_float__float__float__float__float__o SStack_90;
		System_ValueTuple_object__float__float__float__float__o SStack_78;

		pSVar2 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_ValueTuple<string,_float,_float,_float,_float>>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_ValueTuple<object,_float,_float,_float,_float>>.ctor(pSVar2, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<string,_float,_float,_float,_float>>__ctor__);
		SStack_78.Item1 = 0x0;
		SStack_78.Item2 = 0.0;
		SStack_78.Item3 = 0.0;
		SStack_78.Item4 = 0.0;
		SStack_78.Item5 = 0.0;
		System_ValueTuple<object,_float,_float,_float,_float>.ctor(&SStack_78,"Frame",16.0,3.0,-10.0,-72.0,  Method_System_ValueTuple<string,_float,_float,_float,_float>__ctor__);
		if (pSVar2 != null) {
			SStack_e0.Item1.z = SStack_78.Item2;
			SStack_e0.Item2.x = SStack_78.Item3;
			SStack_e0.Item1._0_8_ = SStack_78.Item1;
			SStack_e0.Item2.y = SStack_78.Item4;
			SStack_e0.Item2.z = SStack_78.Item5;
			System_Collections_Generic_Dictionary<object,_ValueTuple<object,_float,_float,_float,_float>>.Add(pSVar2,"Glock", &SStack_e0,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<string,_float,_float,_float,_float>>_Add__);
			Wardraft_Dev_HandPoseFit.HollowGrips = pSVar2;
			func_0x026009b8(Wardraft_Dev_HandPoseFit_TypeInfo.static_fields,pSVar2);
			pUVar3 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,5);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar3 != null) {
				if ((int)pUVar3.Length != 0) {
					pUVar3[0].z = 0.0069992375;
					pUVar3[0].x = 0.99989104;
					pUVar3[0].y = 0.012998584;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (1 < (uint)pUVar3.Length) {
						pUVar3[1].z = 0.016996518;
						pUVar3[1].x = 0.010997746;
						pUVar3[1].y = 0.99979514;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (2 < (uint)pUVar3.Length) {
							pUVar3[2].z = 0.99977905;
							pUVar3[2].x = 0.018995801;
							pUVar3[2].y = 0.008998011;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (3 < (uint)pUVar3.Length) {
								pUVar3[3].z = -0.010997746;
								pUVar3[3].x = -0.99979514;
								pUVar3[3].y = 0.016996518;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (4 < (uint)pUVar3.Length) {
									pUVar3[4].z = 0.0089988755;
									pUVar3[4].x = -0.012998376;
									pUVar3[4].y = -0.99987507;
									ppUVar4 = &Wardraft_Dev_HandPoseFit.Dirs;
									*ppUVar4 = pUVar3;
									func_0x026009b8(ppUVar4,pUVar3);
									pSVar2 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float>>_TypeInfo);
									System_Collections_Generic_Dictionary<object,_ValueTuple<float,_float,_float,_float,_float>>.ctor(pSVar2, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float>>__ctor__);
									SStack_90.Item1 = 0.0;
									SStack_90.Item2 = 0.0;
									SStack_90.Item3 = 0.0;
									SStack_90.Item4 = 0.0;
									SStack_90.Item5 = 0.0;
									System_ValueTuple<float,_float,_float,_float,_float>.ctor(&SStack_90,-48.0,-20.0,34.0,60.0,12.5,  Method_System_ValueTuple<float,_float,_float,_float,_float>__ctor__);
									if (pSVar2 != null) {
										SStack_e0.Item1.z = SStack_90.Item3;
										SStack_e0.Item2.x = SStack_90.Item4;
										SStack_e0.Item1.x = SStack_90.Item1;
										SStack_e0.Item1.y = SStack_90.Item2;
										SStack_e0.Item2.y = SStack_90.Item5;
										System_Collections_Generic_Dictionary<object,_ValueTuple<float,_float,_float,_float,_float>>.Add(pSVar2,"StoatA2", &SStack_e0,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float>>_Add__);
										pIStack_a8 = 0x0;
										uStack_a0._0_4_ = 0.0;
										uStack_a0._4_4_ = 0.0;
										fStack_98 = 0.0;
										System_ValueTuple<float,_float,_float,_float,_float>.ctor(&pIStack_a8, -93.0,-66.0,33.0,66.0,15.3,  Method_System_ValueTuple<float,_float,_float,_float,_float>__ctor__);
										SStack_e0.Item1.z = (float)uStack_a0;
										SStack_e0.Item2.x = uStack_a0._4_4_;
										SStack_e0.Item1._0_8_ = pIStack_a8;
										SStack_e0.Item2.y = fStack_98;
										System_Collections_Generic_Dictionary<object,_ValueTuple<float,_float,_float,_float,_float>>.Add(pSVar2,"Glock", &SStack_e0,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float>>_Add__);
										ppSVar5 = &Wardraft_Dev_HandPoseFit.SlideSerrations;
										*ppSVar5 = pSVar2;
										func_0x026009b8(ppSVar5,pSVar2);
										pSVar2 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float>>_TypeInfo);
										System_Collections_Generic_Dictionary<object,_ValueTuple<float,_float>>.ctor(pSVar2, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float>>__ctor__);
										SStack_b0.Item1 = 0.0;
										SStack_b0.Item2 = 0.0;
										System_ValueTuple<float,_float>.ctor(&SStack_b0,34.0,75.0, Method_System_ValueTuple<float,_float>__ctor__);
										if (pSVar2 != null) {
											System_Collections_Generic_Dictionary<object,_ValueTuple<float,_float>>.Add(pSVar2,"WrenPDW",SStack_b0,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float>>_Add__);
											ppSVar6 = &Wardraft_Dev_HandPoseFit.VerticalGripDepth;
											*ppSVar6 = pSVar2;
											func_0x026009b8(ppSVar6,pSVar2);
											pSVar7 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_float>_TypeInfo);
											System_Collections_Generic_Dictionary<object,_float>.ctor(pSVar7,  Method_System_Collections_Generic_Dictionary<string,_float>__ctor__);
											if (pSVar7 != null) {
												System_Collections_Generic_Dictionary<object,_float>.Add(pSVar7, "TEC9",29.0,  Method_System_Collections_Generic_Dictionary<string,_float>_Add__);
												ppSVar8 = &Wardraft_Dev_HandPoseFit.SightLineCap;
												*ppSVar8 = pSVar7;
												func_0x026009b8(ppSVar8,pSVar7);
												pSVar7 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_float>_TypeInfo);
												System_Collections_Generic_Dictionary<object,_float>.ctor(pSVar7,  Method_System_Collections_Generic_Dictionary<string,_float>__ctor__);
												if (pSVar7 != null) {
													System_Collections_Generic_Dictionary<object,_float>.Add(pSVar7, "Glock",16.0,  Method_System_Collections_Generic_Dictionary<string,_float>_Add__);
													ppSVar8 = &Wardraft_Dev_HandPoseFit.ThumbDownGrips;
													*ppSVar8 = pSVar7;
													func_0x026009b8(ppSVar8,pSVar7);
													pUVar3 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,6);
													if (pUVar3 != null) {
														uVar1 = (uint)pUVar3.Length;
														if (uVar1 != 0) {
															pUVar3[0].z = 0.0;
															pUVar3[0].x = 20.0;
															pUVar3[0].y = 0.0;
															if (uVar1 != 1) {
																pUVar3[1].z = 0.0;
																pUVar3[1].x = -20.0;
																pUVar3[1].y = 0.0;
																if (2 < uVar1) {
																	pUVar3[2].z = 0.0;
																	pUVar3[2].x = 0.0;
																	pUVar3[2].y = 20.0;
																	if (uVar1 != 3) {
																		pUVar3[3].z = 0.0;
																		pUVar3[3].x = 0.0;
																		pUVar3[3].y = -20.0;
																		if (4 < uVar1) {
																			pUVar3[4].x = 0.0;
																			pUVar3[4].y = 0.0;
																			pUVar3[4].z = 20.0;
																			if (uVar1 != 5) {
																				pUVar3[5].x = 0.0;
																				pUVar3[5].y = 0.0;
																				pUVar3[5].z = -20.0;
																				Wardraft_Dev_HandPoseFit.Turns = pUVar3;
																				func_0x026009b8();
																				pSVar9 =  func_0x02600adc(string___TypeInfo,3);
																				if (pSVar9 == null) goto LAB_0299d838;
																				if ((int)pSVar9.Length != 0) {
																					pSVar9[0] = "thumb";
																					func_0x026009b8(pSVar9.m_Items);
																					if (1 < (uint)pSVar9.Length) {
																						pSVar9[1] = "index";
																						func_0x026009b8(pSVar9.m_Items + 1);
																						if (2 < (uint)pSVar9.Length) {
																							pSVar9[2] = "grip";
																							func_0x026009b8();
																							ppSVar10 = &Wardraft_Dev_HandPoseFit_TypeInfo. static_fields.FingerNames;
																							*ppSVar10 = pSVar9;
																							func_0x026009b8(ppSVar10,pSVar9);
																							Wardraft_Dev_HandPoseFit. SeedsToFit = 8;
																							pSVar11 = func_0x02600adc(System_ValueTuple<Vector3,_Vector3,_float,_float,_float,_float>___TypeInfo,3);
																							SStack_e0.Item1.z = 0.0;
																							SStack_e0.Item2.x = 0.0;
																							SStack_e0.Item1._0_8_ = 0x0;
																							SStack_e0.Item3 = 0.0;
																							SStack_e0.Item4 = 0.0;
																							SStack_e0.Item2.y = 0.0;
																							SStack_e0.Item2.z = 0.0;
																							SStack_e0.Item5 = 0.0;
																							SStack_e0.Item6 = 0.0;
																							item1.z = -10.0;
																							item1.x = 0.0;
																							item1.y = -5.0;
																							item2.z = 80.0;
																							item2.x = 75.0;
																							item2.y = 100.0;
																							System_ValueTuple<Vector3,_Vector3,_float,_float,_float,_float>.ctor(&SStack_e0,item1,item2,-30.0,65.0,-70.0,15.0, 

																										Method_System_ValueTuple<Vector3,_Vector3,_float,_float,_float,_float>__ctor__);
																							if (pSVar11 == null) goto LAB_0299d838;
																							fStack_108 = SStack_e0.Item1.z;
																							fStack_104 = SStack_e0.Item2.x;
																							pIStack_110 = SStack_e0.Item1._0_8_;
																							fStack_f8 = SStack_e0.Item3;
																							fStack_f4 = SStack_e0.Item4;
																							fStack_100 = SStack_e0.Item2.y;
																							fStack_fc = SStack_e0.Item2.z;
																							fStack_f0 = SStack_e0.Item5;
																							fStack_ec = SStack_e0.Item6;
																							if ((int)pSVar11.Length != 0) {
																								pSVar11[0].Item5 = SStack_e0.Item5;
																								pSVar11[0].Item6 = SStack_e0.Item6;
																								*(undefined8 *)&pSVar11[0].Item1.z = SStack_e0._8_8_;
																								pSVar11[0].Item1.x = SStack_e0.Item1.x;
																								pSVar11[0].Item1.y = SStack_e0.Item1.y;
																								pSVar11[0].Item3 = SStack_e0.Item3;
																								pSVar11[0].Item4 = SStack_e0.Item4;
																								pSVar11[0].Item2.y = SStack_e0.Item2.y;
																								pSVar11[0].Item2.z = SStack_e0.Item2.z;
																								SStack_140.Item1.z = 0.0;
																								SStack_140.Item2.x = 0.0;
																								SStack_140.Item1.x = 0.0;
																								SStack_140.Item1.y = 0.0;
																								SStack_140.Item3 = 0.0;
																								SStack_140.Item4 = 0.0;
																								SStack_140.Item2.y = 0.0;
																								SStack_140.Item2.z = 0.0;
																								SStack_140.Item5 = 0.0;
																								SStack_140.Item6 = 0.0;
																								item2_00.z = 100.0;
																								item2_00.x = 85.0;
																								item2_00.y = 105.0;
																								System_ValueTuple<Vector3,_Vector3,_float,_float,_float,_float>.ctor(&SStack_140, (UnityEngine_Vector3_o)ZEXT412(0xc0a00000), item2_00,-25.0,20.0,0.0,0.0, 

																										Method_System_ValueTuple<Vector3,_Vector3,_float,_float,_float,_float>__ctor__);
																								aUStack_170[2].z = SStack_140.Item5;
																								aUStack_170[3].x = SStack_140.Item6;
																								aUStack_170[0].z = SStack_140.Item1.z;
																								aUStack_170[1].x = SStack_140.Item2.x;
																								aUStack_170[0].x = SStack_140.Item1.x;
																								aUStack_170[0].y = SStack_140.Item1.y;
																								aUStack_170[2].x = SStack_140.Item3;
																								aUStack_170[2].y = SStack_140.Item4;
																								aUStack_170[1].y = SStack_140.Item2.y;
																								aUStack_170[1].z = SStack_140.Item2.z;
																								if (1 < (uint)pSVar11.Length) {
																									pSVar11[1].Item5 = SStack_140.Item5;
																									pSVar11[1].Item6 = SStack_140.Item6;
																									pSVar11[1].Item3 = SStack_140.Item3;
																									pSVar11[1].Item4 = SStack_140.Item4;
																									pSVar11[1].Item2.y = SStack_140.Item2.y;
																									pSVar11[1].Item2.z = SStack_140.Item2.z;
																									*(undefined8 *)&pSVar11[1].Item1.z = SStack_140._8_8_;
																									pSVar11[1].Item1.x = SStack_140.Item1.x;
																									pSVar11[1].Item1.y = SStack_140.Item1.y;
																									SStack_1a0.Item1.z = 0.0;
																									SStack_1a0.Item2.x = 0.0;
																									SStack_1a0.Item1.x = 0.0;
																									SStack_1a0.Item1.y = 0.0;
																									SStack_1a0.Item3 = 0.0;
																									SStack_1a0.Item4 = 0.0;
																									SStack_1a0.Item2.y = 0.0;
																									SStack_1a0.Item2.z = 0.0;
																									SStack_1a0.Item5 = 0.0;
																									SStack_1a0.Item6 = 0.0;
																									item2_01.z = 90.0;
																									item2_01.x = 100.0;
																									item2_01.y = 110.0;
																									System_ValueTuple<Vector3,_Vector3,_float,_float,_float,_float>.ctor(&SStack_1a0, (UnityEngine_Vector3_o)ZEXT412(0), item2_01,-10.0,20.0,0.0,0.0, 

																										Method_System_ValueTuple<Vector3,_Vector3,_float,_float,_float,_float>__ctor__);
																									if (2 < (uint)pSVar11.Length) {
																										pSVar11[2].Item5 = SStack_1a0.Item5;
																										pSVar11[2].Item6 = SStack_1a0.Item6;
																										*(undefined8 *)&pSVar11[2].Item1.z = SStack_1a0._8_8_;
																										pSVar11[2].Item1.x = SStack_1a0.Item1.x;
																										pSVar11[2].Item1.y = SStack_1a0.Item1.y;
																										pSVar11[2].Item3 = SStack_1a0.Item3;
																										pSVar11[2].Item4 = SStack_1a0.Item4;
																										pSVar11[2].Item2.y = SStack_1a0.Item2.y;
																										pSVar11[2].Item2.z = SStack_1a0.Item2.z;
																										ppSVar12 = &Wardraft_Dev_HandPoseFit_TypeInfo. static_fields.Limits;
																										*ppSVar12 = pSVar11;
																										func_0x026009b8(ppSVar12,pSVar11);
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
														goto LAB_0299d834;
													}
												}
											}
										}
									}
									goto LAB_0299d838;
								}
							}
						}
					}
				}
		LAB_0299d834:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_0299d838:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static bool <SeatGripMag>g__InGrip|12_0(Vector3 world, ref HandPoseFit.<>c__DisplayClass12_0 )
	{
		bool bVar1;
		UnityEngine_Transform_o *this;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;

		if ((*param_4 != null) && (this = UnityEngine_Component.get_transform(*param_4), this != null)) {
			UVar2.y = (float)param_2;
			UVar2.x = (float)param_1;
			UVar2.z = param_3;
			UVar2 = UnityEngine_Transform.InverseTransformPoint(this,UVar2);
			if (*param_4 != null) {
				UVar3 = UnityEngine_BoxCollider.get_center(*param_4);
				if ((*(float *)(param_4 + 1) < ABS(UVar2.x - UVar3.x)) || (*(float *)((long)param_4 + 0xc) < ABS(UVar2.y - UVar3.y))) {
					bVar1 = false;
				}
				else {
					bVar1 = ABS(UVar2.z - UVar3.z) <= *(float *)(param_4 + 2);
				}
				return bVar1;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private float <FitControllerPinch>g__Cost|47_0(ref HandPoseFit.<>c__DisplayClass47_0 )
	{
		Wardraft_Dev_HandPoseFit_Hands_o *h;
		uint uVar1;
		char cVar2;
		Wardraft_Dev_HandPoseFit_o *this;
		MethodInfo *method;
		long lVar3;
		ulong uVar4;
		Wardraft_Interaction_HandGrabPoint_o *pWVar5;
		Wardraft_Player_PlayerModelRig_o *pWVar6;
		UnityEngine_Vector3_array *pUVar7;
		ulong uVar8;
		float *pfVar9;
		float fVar10;
		float fVar11;
		float fVar13;
		float fVar15;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o grabRotation;
		UnityEngine_Quaternion_o UVar20;
		undefined1 auStack_1a8 [8];
		float fStack_1a0;
		float fStack_19c;
		float fStack_198;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_150;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_120;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_f0;
		UnityEngine_Quaternion_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;
		float fVar12;
		float fVar14;
		float fVar16;

		this = param_1;
		UStack_b0.z = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.w = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		WStack_f0.localPosition.z = 0.0;
		WStack_f0.localRotation.x = 0.0;
		WStack_f0.localPosition.x = 0.0;
		WStack_f0.localPosition.y = 0.0;
		WStack_f0.localRotation.w = 0.0;
		WStack_f0._44_4_ = 0;
		WStack_f0.localRotation.y = 0.0;
		WStack_f0.localRotation.z = 0.0;
		WStack_f0.reference = 0x0;
		WStack_f0.active = false;
		WStack_f0._1_7_ = 0;
		UVar19 = Wardraft_Dev_HandPoseFit.MeasurePinchPoint(this,*(Wardraft_Dev_HandPoseFit_Hands_o **)(param_2 + 8), *(Wardraft_Interaction_HandGrabPoint_o **)(param_2 + 0x10), *(bool *)(param_2 + 0x18),param_5);
		fVar10 = UVar19.x;
		lVar3 = *(long *)(param_2 + 0x10);
		if (lVar3 == 0) goto LAB_029982d8;
		if (*(char *)(param_2 + 0x19) == '\0') {
			*(float *)(lVar3 + 0x70) = fVar10;
			*(float *)(lVar3 + 0x74) = UVar19.y;
			*(float *)(lVar3 + 0x78) = UVar19.z;
			lVar3 = *(long *)(param_2 + 0x10);
			if (lVar3 == 0) goto LAB_029982d8;
			if (*(char *)(lVar3 + 0x44) == '\0') {
				fVar10 = -fVar10;
				goto LAB_02997f08;
			}
		}
		else {
		LAB_02997f08:
			*(float *)(lVar3 + 0x7c) = fVar10;
			*(float *)(lVar3 + 0x80) = UVar19.y;
			*(float *)(lVar3 + 0x84) = UVar19.z;
		}
		h = *(Wardraft_Dev_HandPoseFit_Hands_o **)(param_2 + 8);
		pWVar5 = *(Wardraft_Interaction_HandGrabPoint_o **)(param_2 + 0x10);
		cVar2 = *(char *)(param_2 + 0x18);
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method = 0x0;
		Wardraft_Dev_HandPoseFit.Pose(h,pWVar5,cVar2 != '\0',0.0,(System_Nullable_Vector3__o)ZEXT816(0),param_6);
		Wardraft_Dev_HandPoseFit.EvaluatePinch(auStack_1a8,param_1, *(Wardraft_Dev_HandPoseFit_Hands_o **)(param_2 + 8), *(Wardraft_Interaction_HandGrabPoint_o **)(param_2 + 0x10),*(bool *)(param_2 + 0x18), *(param_2 + 0x1c),method);
		fVar10 = (float)auStack_1a8._0_4_ - *(float *)(param_2 + 0x28);
		fVar11 = (float)auStack_1a8._4_4_ * (float)auStack_1a8._4_4_ + fStack_1a0 * fStack_1a0 + fVar10 * fVar10;
		fVar10 = (fStack_19c + -1.0) * (fStack_19c + -1.0) * 6.0 + fVar11;
		if (fStack_19c <= 1.0) {
			fVar10 = fVar11;
		}
		fVar11 = (fStack_19c + -1.95) * (fStack_19c + -1.95) * 1000.0 + fVar10;
		if (fStack_19c <= 1.95) {
			fVar11 = fVar10;
		}
		fVar10 = (0.4 - fStack_198) * (0.4 - fStack_198) * 1600.0 + fVar11;
		if (0.4 <= fStack_198) {
			fVar10 = fVar11;
		}
		if (*(char *)(param_2 + 0x2c) == '\0') {
			return fVar10;
		}
		if (*(Wardraft_Interaction_HandGrabPoint_o **)(param_2 + 0x10) != null) {
			grabRotation = Wardraft_Interaction_HandGrabPoint.GetRotation(*(Wardraft_Interaction_HandGrabPoint_o **)(param_2 + 0x10), *(bool *)(param_2 + 0x18));
			fVar17 = grabRotation.w;
			fVar15 = grabRotation.z;
			fVar13 = grabRotation.y;
			fVar11 = grabRotation.x;
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar7 = Wardraft_Dev_HandPoseFit.Turns;
			if (pUVar7 != null) {
				if ((int)pUVar7.Length < 1) {
					return fVar10;
				}
				uVar8 = 0;
				uVar4 = pUVar7.Length & 0xffffffff;
				pfVar9 = &pUVar7[0].z;
				while( true ) {
					pWVar5 = *(Wardraft_Interaction_HandGrabPoint_o **)(param_2 + 0x10);
					cVar2 = *(char *)(param_2 + 0x18);
					UVar19 = *(param_2 + 0x30);
					euler.x = ((pfVar9 + -2)).x * 0.017453292;
					euler.y = pfVar9[-1] * 0.017453292;
					euler.z = *pfVar9 * 0.017453292;
					UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
					fVar18 = UVar20.w;
					fVar16 = UVar20.z;
					fVar14 = UVar20.y;
					fVar12 = UVar20.x;
					if (pWVar5 == null) break;
					UVar20.w = ((fVar17 * fVar18 - fVar11 * fVar12) - fVar13 * fVar14) - fVar15 * fVar16;
					UVar20.z = (fVar11 * fVar14 + fVar17 * fVar16 + fVar15 * fVar18) - fVar13 * fVar12;
					UVar20.y = (fVar15 * fVar12 + fVar17 * fVar14 + fVar13 * fVar18) - fVar11 * fVar16;
					UVar20.x = (fVar13 * fVar16 + fVar17 * fVar12 + fVar11 * fVar18) - fVar15 * fVar14;
					Wardraft_Interaction_HandGrabPoint.PinchPose(pWVar5,cVar2 != '\0',UVar19,UVar20,grabRotation,1.0,&UStack_b0,&UStack_c0);
					if (*(long *)(param_2 + 8) == 0) break;
					pWVar6 = *(Wardraft_Player_PlayerModelRig_o **)(*(long *)(param_2 + 8) + 0x10);
					cVar2 = *(char *)(param_2 + 0x18);
					WStack_f0.localPosition.z = 0.0;
					WStack_f0.localRotation.x = 0.0;
					WStack_f0.localPosition.x = 0.0;
					WStack_f0.localPosition.y = 0.0;
					WStack_f0.localRotation.w = 0.0;
					WStack_f0._44_4_ = 0;
					WStack_f0.localRotation.y = 0.0;
					WStack_f0.localRotation.z = 0.0;
					WStack_f0.reference = 0x0;
					WStack_f0.active = true;
					WStack_f0._1_7_ = 0;
					if (*(UnityEngine_Component_o **)(param_2 + 0x10) == null) break;
					WStack_f0.reference = UnityEngine_Component.get_transform(*(UnityEngine_Component_o **)(param_2 + 0x10));
					func_0x026009b8((ulong)&WStack_f0 | 8,WStack_f0.reference);
					WStack_f0.localPosition.z = UStack_b0.z;
					WStack_f0.localPosition.x = UStack_b0.x;
					WStack_f0.localPosition.y = UStack_b0.y;
					WStack_f0.localRotation.z = UStack_c0.z;
					WStack_f0.localRotation.w = UStack_c0.w;
					WStack_f0.localRotation.x = UStack_c0.x;
					WStack_f0.localRotation.y = UStack_c0.y;
					WStack_120.localRotation.x = WStack_f0.localRotation.x;
					WStack_120.localPosition.z = UStack_b0.z;
					WStack_120._44_4_ = WStack_f0._44_4_;
					WStack_120.localRotation.w = WStack_f0.localRotation.w;
					WStack_120.localRotation.z = WStack_f0.localRotation.z;
					WStack_120.localRotation.y = WStack_f0.localRotation.y;
					WStack_120.reference = WStack_f0.reference;
					WStack_120.active = WStack_f0.active;
					WStack_120._1_7_ = WStack_f0._1_7_;
					WStack_120.localPosition.x = UStack_b0.x;
					WStack_120.localPosition.y = UStack_b0.y;
					if (pWVar6 == null) break;
					WStack_150.reference = WStack_f0.reference;
					WStack_150.active = WStack_f0.active;
					WStack_150._1_7_ = WStack_f0._1_7_;
					WStack_150.localPosition.x = UStack_b0.x;
					WStack_150.localPosition.y = UStack_b0.y;
					WStack_150._24_8_ = WStack_120._24_8_;
					WStack_150.localRotation._4_8_ = WStack_120.localRotation._4_8_;
					WStack_150._40_8_ = WStack_120._40_8_;
					Wardraft_Player_PlayerModelRig.SetHandOverride(pWVar6,cVar2 != '\0',&WStack_150);
					if ((*(long *)(param_2 + 8) == 0) || (pWVar6 = *(Wardraft_Player_PlayerModelRig_o **)(*(long *)(param_2 + 8) + 0x10), pWVar6 == null)) break;
					Wardraft_Player_PlayerModelRig.SolveImmediate(pWVar6);
					Wardraft_Dev_HandPoseFit.Evaluate(auStack_1a8,param_1, *(Wardraft_Dev_HandPoseFit_Hands_o **)(param_2 + 8),*(bool *)(param_2 + 0x18),2, 1.0,0x0,param_6);
					uVar1 = (uint)pUVar7.Length;
					uVar4 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
					fVar12 = fVar10 + ((float)auStack_1a8._0_4_ + -3.5) * ((float)auStack_1a8._0_4_ + -3.5) * 0.5;
					if ((float)auStack_1a8._0_4_ <= 3.5) {
						fVar12 = fVar10;
					}
					fVar10 = fVar12;
					pfVar9 = pfVar9 + 3;
					if ((long)(int)uVar1 <= (long)uVar8) {
						return fVar10;
					}
				}
			}
		}
		LAB_029982d8:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private Vector3 <FitControllerPinch>g__Rot|47_1(ref HandPoseFit.<>c__DisplayClass47_0 )
	{
		long lVar1;

		lVar1 = 0x34;
		if (*(char *)(param_2 + 0x19) != '\0') {
			lVar1 = 0x5c;
		}
		return *(undefined4 *)(*(long *)(param_2 + 0x10) + lVar1);
	}

	[CompilerGenerated]
	private void <FitControllerPinch>g__SetRot|47_2(Vector3 v, ref HandPoseFit.<>c__DisplayClass47_0 )
	{
		long lVar1;
		undefined4 *puVar2;

		lVar1 = *(long *)(param_5 + 0x10);
		if (lVar1 != 0) {
			if (*(char *)(param_5 + 0x19) == '\0') {
				*(undefined4 *)(lVar1 + 0x34) = param_1;
				*(undefined4 *)(lVar1 + 0x38) = param_2;
				puVar2 = (undefined4 *)(lVar1 + 0x3c);
			}
			else {
				*(undefined4 *)(lVar1 + 0x5c) = param_1;
				*(undefined4 *)(lVar1 + 0x60) = param_2;
				puVar2 = (undefined4 *)(lVar1 + 100);
			}
			*puVar2 = param_3;
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private Vector3 <Evaluate>g__L|56_0(Vector3 w, ref HandPoseFit.<>c__DisplayClass56_0 , ref HandPoseFit.<>c__DisplayClass56_1 )
	{
		UnityEngine_Vector3_o UVar1;

		if (*param_5 != null) {
			UVar1.y = (float)param_2;
			UVar1.x = (float)param_1;
			UVar1.z = param_3;
			UVar1 = UnityEngine_Transform.InverseTransformPoint(*param_5,UVar1);
			return *param_6 * UVar1.x * 1000.0;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <Evaluate>g__Need|56_1(float amount, ref HandPoseFit.<>c__DisplayClass56_1 )
	{
		if (0.0 < param_1) {
			*(float *)(param_2 + 4) = param_1 * param_1 + *(float *)(param_2 + 4);
		}
		return;
	}

	[CompilerGenerated]
	private float <Evaluate>g__SegMin|56_2(int ti, ref HandPoseFit.<>c__DisplayClass56_0 , ref HandPoseFit.<>c__DisplayClass56_2 )
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		System_Collections_Generic_Dictionary_object__float__o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1_02;
		long lVar5;
		int iVar6;
		long lVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o p;
		float fStack_74;

		fStack_74 = 0.0;
		if ((*(long *)(param_3 + 8) == 0) || (lVar5 = *(long *)(*(long *)(param_3 + 8) + 0x10), lVar5 == 0)) goto LAB_02999494;
		if (*(uint *)(lVar5 + 0x18) <= param_2) goto LAB_02999498;
		lVar7 = (long)(int)param_2;
		pUVar3 = *(UnityEngine_Transform_o **)(lVar5 + lVar7 * 8 + 0x20);
		if (pUVar3 != null) {
			UVar11 = UnityEngine_Transform.get_position(pUVar3);
			if ((*(long *)(param_3 + 8) == 0) || (lVar5 = *(long *)(*(long *)(param_3 + 8) + 0x10), lVar5 == 0)) goto LAB_02999494;
			uVar1 = param_2 + 1;
			if ((int)uVar1 < *param_4) {
				if (*(uint *)(lVar5 + 0x18) <= uVar1) goto LAB_02999498;
				pUVar3 = *(UnityEngine_Transform_o **)(lVar5 + (long)(int)uVar1 * 8 + 0x20);
			}
			else {
				if (*(uint *)(lVar5 + 0x18) <= param_2) goto LAB_02999498;
				pUVar3 = *(UnityEngine_Transform_o **)(lVar5 + lVar7 * 8 + 0x20);
				pMVar4 = extraout_x1;
				if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_00;
				}
				pUVar3 = Wardraft_Dev_HandPoseFit.Tip(pUVar3,pMVar4);
			}
			if (pUVar3 != null) {
				UVar12 = UnityEngine_Transform.get_position(pUVar3);
				if (((*(long *)(param_3 + 0x10) != 0) && (*(long *)(param_3 + 8) != 0)) && (lVar5 = *(long *)(*(long *)(param_3 + 8) + 0x10), lVar5 != 0)) {
					if (*(uint *)(lVar5 + 0x18) <= param_2) {
		LAB_02999498:
						ThrowIndexOutOfRangeException();
					}
					this = *(System_Collections_Generic_Dictionary_object__float__o **) (*(long *)(param_3 + 0x10) + 0x48);
					if (this != null) {
						bVar2 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue(this,*(Il2CppObject **)(lVar5 + lVar7 * 8 + 0x20),&fStack_74,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
						iVar6 = 0;
						fVar10 = fStack_74;
						if (!bVar2) {
							fVar10 = 0.008;
						}
						fVar9 = 3.4028235e+38;
						pMVar4 = extraout_x1_01;
						do {
							fVar8 = (float)iVar6 * 0.25;
							if (fVar8 < 0.0) {
								fVar8 = 0.0;
							}
							p.x = UVar11.x + (UVar12.x - UVar11.x) * fVar8;
							p.y = UVar11.y + (UVar12.y - UVar11.y) * fVar8;
							p.z = UVar11.z + (UVar12.z - UVar11.z) * fVar8;
							fVar8 = Wardraft_Dev_HandPoseFit.SignedDistance(param_1,p,pMVar4);
							fVar8 = (fVar8 - fVar10) * 1000.0;
							iVar6 = iVar6 + 1;
							if (fVar8 <= fVar9) {
								fVar9 = fVar8;
							}
							pMVar4 = extraout_x1_02;
						} while (iVar6 != 5);
						return fVar9;
					}
				}
			}
		}
		LAB_02999494:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector3 <Evaluate>g__G|56_3(Vector3 w, ref HandPoseFit.<>c__DisplayClass56_1 , ref HandPoseFit.<>c__DisplayClass56_3 )
	{
		UnityEngine_Vector3_o UVar1;

		if (*param_5 != null) {
			UVar1.y = (float)param_2;
			UVar1.x = (float)param_1;
			UVar1.z = param_3;
			UVar1 = UnityEngine_Transform.InverseTransformPoint(*param_5,UVar1);
			return *param_4 * UVar1.x * 1000.0;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector3 <Evaluate>g__G|56_4(Vector3 w, ref HandPoseFit.<>c__DisplayClass56_4 )
	{
		UnityEngine_Vector3_o UVar1;

		if (*param_4 != null) {
			UVar1.y = (float)param_2;
			UVar1.x = (float)param_1;
			UVar1.z = param_3;
			UVar1 = UnityEngine_Transform.InverseTransformPoint(*param_4,UVar1);
			return UVar1.x * 1000.0;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private float <Fit>g__Cost|61_0(ref HandPoseFit.<>c__DisplayClass61_0 )
	{
		char cVar1;
		bool bVar2;
		System_Nullable_Vector3__o along;
		UnityEngine_Transform_o *pUVar3;
		long lVar4;
		MethodInfo *in_x5;
		int iVar5;
		ulong uVar6;
		long lVar7;
		uint uVar8;
		float *pfVar9;
		Wardraft_Interaction_HandGrabPoint_o *pWVar10;
		Wardraft_Dev_HandPoseFit_Hands_o *pWVar11;
		ulong uVar12;
		float fVar13;
		undefined8 uVar14;
		undefined8 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o value;
		System_Nullable_Vector3__o SStack_100;
		Wardraft_Dev_HandPoseFit_Result_o WStack_f0;

		pWVar11 = *param_2;
		pWVar10 = param_2[1];
		cVar1 = *(char *)(param_2 + 2);
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_HandPoseFit.Pose(pWVar11,pWVar10,cVar1 != '\0',0.0,(System_Nullable_Vector3__o)ZEXT816(0),in_x5);
		if (param_2[1] != null) {
			iVar5 = *(int *)(param_2 + 4);
			bVar2 = *(bool *)(param_2 + 2);
			pWVar11 = *param_2;
			pUVar3 = UnityEngine_Component.get_transform(param_2[1]);
			Wardraft_Dev_HandPoseFit.Evaluate(&WStack_f0,param_1,pWVar11,bVar2,iVar5,1.0,pUVar3,in_x5);
			fVar22 = WStack_f0.cost;
			if (param_2[1] == 0) goto LAB_0299a948;
			if (0.0 < *(float *)(param_2[1] + 0x40)) {
				lVar4 = func_0x02600adc(float___TypeInfo,2);
				if (lVar4 == 0) goto LAB_0299a948;
				iVar5 = (int)*(ulong *)(lVar4 + 0x18);
				if ((iVar5 == 0) || (*(undefined4 *)(lVar4 + 0x20) = 0x3f000000, iVar5 == 1)) goto LAB_0299a94c;
				*(undefined4 *)(lVar4 + 0x24) = 0x3f800000;
				if (0 < iVar5) {
					uVar12 = 0;
					uVar6 = *(ulong *)(lVar4 + 0x18) & 0xffffffff;
					do {
						if (uVar6 <= uVar12) goto LAB_0299a94c;
						pWVar10 = param_2[1];
						if (pWVar10 == null) goto LAB_0299a948;
						fVar23 = *(float *)(lVar4 + 0x20 + uVar12 * 4);
						pWVar11 = *param_2;
						cVar1 = *(char *)(param_2 + 2);
						pUVar3 = UnityEngine_Component.get_transform(pWVar10);
						if (pUVar3 == null) goto LAB_0299a948;
						UVar24 = UnityEngine_Transform.get_position(pUVar3);
						if ((param_2[1] == null) || (pUVar3 = UnityEngine_Component.get_transform(param_2[1]), pUVar3 == null)) goto LAB_0299a948;
						UVar25 = UnityEngine_Transform.get_forward(pUVar3);
						if (param_2[1] == 0) goto LAB_0299a948;
						SStack_100.hasValue = false;
						SStack_100._1_3_ = 0;
						SStack_100.value.x = 0.0;
						SStack_100.value.y = 0.0;
						SStack_100.value.z = 0.0;
						fVar23 = fVar23 * *(float *)(param_2[1] + 0x40);
						value.x = UVar24.x + UVar25.x * fVar23;
						value.y = UVar24.y + UVar25.y * fVar23;
						value.z = UVar24.z + UVar25.z * fVar23;
						System_Nullable<Vector3>.ctor(&SStack_100,value,Method_System_Nullable<Vector3>__ctor__);
						if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						along.value.y = SStack_100.value.y;
						along.value.z = SStack_100.value.z;
						along.hasValue = SStack_100.hasValue;
						along._1_3_ = SStack_100._1_3_;
						along.value.x = SStack_100.value.x;
						Wardraft_Dev_HandPoseFit.Pose(pWVar11,pWVar10,cVar1 != '\0',0.0,along,in_x5);
						if (param_2[1] == null) goto LAB_0299a948;
						iVar5 = *(int *)(param_2 + 4);
						bVar2 = *(bool *)(param_2 + 2);
						pWVar11 = *param_2;
						pUVar3 = UnityEngine_Component.get_transform(param_2[1]);
						Wardraft_Dev_HandPoseFit.Evaluate(&WStack_f0,param_1,pWVar11,bVar2,iVar5,1.0,pUVar3,in_x5);
						uVar6 = (ulong)*(uint *)(lVar4 + 0x18);
						uVar12 = uVar12 + 1;
						fVar22 = fVar22 + WStack_f0.cost;
					} while ((long)uVar12 < (long)(int)*(uint *)(lVar4 + 0x18));
				}
			}
			lVar4 = func_0x02600adc(Wardraft_Interaction_FingerPose___TypeInfo,3);
			lVar7 = param_2[5];
			if (lVar7 != 0) {
				WStack_f0.worstFloatMm = *(float *)(lVar7 + 0x28);
				WStack_f0.clipWhere = *(System_String_o **)(lVar7 + 0x20);
				WStack_f0._0_8_ = *(undefined8 *)(lVar7 + 0x18);
				if (lVar4 != 0) {
					uVar8 = (uint)*(ulong *)(lVar4 + 0x18);
					if (uVar8 != 0) {
						*(float *)(lVar4 + 0x30) = WStack_f0.worstFloatMm;
						*(System_String_o **)(lVar4 + 0x28) = WStack_f0.clipWhere;
						*(undefined8 *)(lVar4 + 0x20) = WStack_f0._0_8_;
						lVar7 = param_2[5];
						if (lVar7 == 0) goto LAB_0299a948;
						uVar15 = *(undefined8 *)(lVar7 + 0x34);
						uVar14 = *(undefined8 *)(lVar7 + 0x2c);
						if (1 < uVar8) {
							*(undefined4 *)(lVar4 + 0x44) = *(undefined4 *)(lVar7 + 0x3c);
							*(undefined8 *)(lVar4 + 0x3c) = uVar15;
							*(undefined8 *)(lVar4 + 0x34) = uVar14;
							lVar7 = param_2[5];
							if (lVar7 == 0) goto LAB_0299a948;
							uVar15 = *(undefined8 *)(lVar7 + 0x60);
							uVar14 = *(undefined8 *)(lVar7 + 0x58);
							if (2 < uVar8) {
								*(undefined4 *)(lVar4 + 0x58) = *(undefined4 *)(lVar7 + 0x68);
								*(undefined8 *)(lVar4 + 0x50) = uVar15;
								*(undefined8 *)(lVar4 + 0x48) = uVar14;
								if ((int)uVar8 < 1) {
									fVar23 = 0.0;
								}
								else {
									uVar12 = 0;
									fVar13 = 0.0;
									fVar23 = 0.0;
									pfVar9 = (float *)(lVar4 + 0x28);
									do {
										if ((*(ulong *)(lVar4 + 0x18) & 0xffffffff) == uVar12) goto LAB_0299a94c;
										fVar21 = -pfVar9[-2];
										fVar20 = pfVar9[-1] + -110.0;
										fVar17 = -pfVar9[-1];
										fVar16 = pfVar9[-2] + -100.0;
										fVar19 = *pfVar9 + -100.0;
										fVar18 = -*pfVar9;
										if (fVar21 <= 0.0) {
											fVar21 = fVar13;
										}
										if (fVar17 <= 0.0) {
											fVar17 = fVar13;
										}
										if (fVar18 <= 0.0) {
											fVar18 = 0.0;
										}
										if (fVar16 <= 0.0) {
											fVar16 = fVar13;
										}
										if (fVar20 <= 0.0) {
											fVar20 = 0.0;
										}
										if (fVar19 <= 0.0) {
											fVar19 = 0.0;
										}
										uVar12 = uVar12 + 1;
										fVar23 = fVar23 + fVar21 + fVar17 + fVar18 + fVar16 + fVar20 + fVar19;
										pfVar9 = pfVar9 + 5;
									} while ((long)uVar12 < (long)(int)uVar8);
									fVar23 = fVar23 + fVar23;
								}
								return fVar22 + fVar23;
							}
						}
					}
		LAB_0299a94c:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_0299a948:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private void <FitMulti>g__Try|66_0(HandPoseFit.State s, ref HandPoseFit.<>c__DisplayClass66_0 )
	{
		Wardraft_Interaction_HandGrabPoint_o *pWVar1;
		Wardraft_Interaction_HandPose_o *pWVar2;
		char cVar3;
		MethodInfo *method;
		Wardraft_Dev_HandPoseFit_Result_o WStack_178;
		Wardraft_Dev_HandPoseFit_State_o WStack_120;
		Wardraft_Dev_HandPoseFit_State_o WStack_b8;

		pWVar1 = *param_3;
		pWVar2 = param_3[1];
		cVar3 = *(char *)(param_3 + 2);
		func_0x05699ae0(&WStack_b8,param_2,0x68);
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		func_0x05699ae0(&WStack_120,&WStack_b8,0x68);
		Wardraft_Dev_HandPoseFit.Restore(pWVar1,pWVar2,cVar3 != '\0',&WStack_120,param_5);
		method = (ulong)*(bool *)(param_3 + 5);
		Wardraft_Dev_HandPoseFit.Fit(&WStack_178,param_1,param_3[4], *param_3,*(bool *)(param_3 + 5), *(int *)((long)param_3 + 0x2c),1,0x0,param_8);
		if (WStack_178.cost < *(float *)(param_3 + 6)) {
			*(float *)(param_3 + 6) = WStack_178.cost;
			pWVar1 = *param_3;
			pWVar2 = param_3[1];
			cVar3 = *(char *)(param_3 + 2);
			if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HandPoseFit.Capture(&WStack_b8,pWVar1,pWVar2,cVar3 != '\0',method);
			func_0x05699ae0((long)param_3 + 0x34,&WStack_b8,0x68);
		}
		return;
	}

	[CompilerGenerated]
	private float <FitPulledIndex>g__Cost|68_0(ref HandPoseFit.<>c__DisplayClass68_0 )
	{
		Wardraft_Interaction_HandGrabPoint_o *point;
		char cVar1;
		bool left;
		UnityEngine_Transform_o *frame;
		MethodInfo *in_x5;
		Wardraft_Dev_HandPoseFit_Hands_o *pWVar2;
		float fVar3;
		Wardraft_Dev_HandPoseFit_Result_o WStack_88;

		pWVar2 = *param_2;
		point = param_2[1];
		cVar1 = *(char *)(param_2 + 2);
		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_HandPoseFit.Pose(pWVar2,point,cVar1 != '\0',1.0,(System_Nullable_Vector3__o)ZEXT816(0),in_x5);
		if (param_2[1] != null) {
			left = *(bool *)(param_2 + 2);
			pWVar2 = *param_2;
			frame = UnityEngine_Component.get_transform(param_2[1]);
			Wardraft_Dev_HandPoseFit.Evaluate(&WStack_88,param_1,pWVar2,left,0,2.0,frame,in_x5);
			fVar3 = (WStack_88.maxClipMm + -1.6) * (WStack_88.maxClipMm + -1.6) * 80.0;
			if (WStack_88.maxClipMm <= 1.6) {
				fVar3 = 0.0;
			}
			return WStack_88.cost + fVar3;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <LimitViolation>g__Check|73_0(int f, FingerPose p, ref HandPoseFit.<>c__DisplayClass73_0 )
	{
		long lVar1;
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 uVar2;
		uint uVar3;
		System_ValueTuple_Vector3__Vector3__float__float__float__float__array *pSVar4;
		long lVar5;
		float *pfVar6;
		int iVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;

		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = Wardraft_Dev_HandPoseFit.Limits;
		if (pSVar4 != null) {
			if (param_1 < (uint)pSVar4.Length) {
				fVar17 = pSVar4[(int)param_1].Item1.x;
				fVar18 = pSVar4[(int)param_1].Item1.y;
				fVar19 = pSVar4[(int)param_1].Item1.z;
				fVar20 = pSVar4[(int)param_1].Item2.x;
				fVar13 = pSVar4[(int)param_1].Item2.y;
				fVar14 = pSVar4[(int)param_1].Item2.z;
				fVar16 = pSVar4[(int)param_1].Item3;
				fVar15 = pSVar4[(int)param_1].Item4;
				fVar10 = pSVar4[(int)param_1].Item5;
				fVar8 = pSVar4[(int)param_1].Item6;
				iVar7 = 0;
				do {
					lVar1 = func_0x02600adc(float___TypeInfo,3);
					if (lVar1 == 0) goto LAB_0299ce80;
					uVar3 = (uint)*(ulong *)(lVar1 + 0x18);
					if (uVar3 == 0) goto LAB_0299ce7c;
					fVar9 = *param_3;
					*(float *)(lVar1 + 0x20) = fVar9;
					pfVar6 = param_2;
					fVar11 = fVar17;
					if (((iVar7 != 0) && (pfVar6 = param_2 + 1, fVar11 = fVar18, iVar7 != 1)) && (pfVar6 = param_2 + 2, fVar11 = fVar19, iVar7 != 2)) {
		LAB_0299ce84:
						func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
						this = func_0x02600c80();
						message = func_0x02600a20(&"Invalid Vector3 index!");
						System_IndexOutOfRangeException.ctor(this,message);
						uVar2 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
						FUN_02600b5c(this,uVar2);
					}
					if (uVar3 < 2) goto LAB_0299ce7c;
					fVar11 = fVar11 - *pfVar6;
					*(float *)(lVar1 + 0x24) = fVar11;
					pfVar6 = param_2;
					fVar12 = fVar20;
					if (((iVar7 != 0) && (pfVar6 = param_2 + 1, fVar12 = fVar13, iVar7 != 1)) && (pfVar6 = param_2 + 2, fVar12 = fVar14, iVar7 != 2)) goto LAB_0299ce84;
					if (uVar3 < 3) goto LAB_0299ce7c;
					*(float *)(lVar1 + 0x28) = *pfVar6 - fVar12;
					if (1 < (int)uVar3) {
						if (fVar11 <= fVar9) {
							fVar11 = fVar9;
						}
						fVar9 = fVar11;
						lVar5 = (*(ulong *)(lVar1 + 0x18) & 0xffffffff) - 2;
						if (lVar5 != 0) {
							pfVar6 = (float *)(lVar1 + 0x28);
							fVar11 = fVar9;
							do {
								fVar9 = *pfVar6;
								if (*pfVar6 <= fVar11) {
									fVar9 = fVar11;
								}
								lVar5 = lVar5 + -1;
								pfVar6 = pfVar6 + 1;
								fVar11 = fVar9;
							} while (lVar5 != 0);
						}
					}
					*param_3 = fVar9;
					iVar7 = iVar7 + 1;
				} while (iVar7 != 3);
				lVar1 = func_0x02600adc(float___TypeInfo,5);
				if (lVar1 == 0) goto LAB_0299ce80;
				uVar3 = (uint)*(ulong *)(lVar1 + 0x18);
				if (uVar3 != 0) {
					fVar13 = *param_3;
					*(float *)(lVar1 + 0x20) = fVar13;
					if (uVar3 != 1) {
						fVar16 = fVar16 - param_2[3];
						*(float *)(lVar1 + 0x24) = fVar16;
						if (((2 < uVar3) && (*(float *)(lVar1 + 0x28) = param_2[3] - fVar15, uVar3 != 3)) && (*(float *)(lVar1 + 0x2c) = fVar10 - param_2[4], 4 < uVar3)) {
							*(float *)(lVar1 + 0x30) = param_2[4] - fVar8;
							if (1 < (int)uVar3) {
								if (fVar16 <= fVar13) {
									fVar16 = fVar13;
								}
								fVar13 = fVar16;
								lVar5 = (*(ulong *)(lVar1 + 0x18) & 0xffffffff) - 2;
								if (lVar5 != 0) {
									pfVar6 = (float *)(lVar1 + 0x28);
									fVar16 = fVar13;
									do {
										fVar13 = *pfVar6;
										if (*pfVar6 <= fVar16) {
											fVar13 = fVar16;
										}
										lVar5 = lVar5 + -1;
										pfVar6 = pfVar6 + 1;
										fVar16 = fVar13;
									} while (lVar5 != 0);
								}
							}
							*param_3 = fVar13;
							return;
						}
					}
				}
			}
		LAB_0299ce7c:
			ThrowIndexOutOfRangeException();
		}
		LAB_0299ce80:
		ThrowNullReferenceException();
	}
}

