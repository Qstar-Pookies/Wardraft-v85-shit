// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct GlassShards.Piece // TypeDefIndex: 580
{
	// Fields
	public Vector3 start; // 0x0
	public Vector3 land; // 0xC
	public Vector3 p; // 0x18
	public Vector3 prevP; // 0x24
	public Quaternion q0; // 0x30
	public Quaternion qLand; // 0x40
	public Quaternion q; // 0x50
	public Quaternion prevQ; // 0x60
	public Vector3 flutterAxis; // 0x70
	public float flutterSpin; // 0x7C
	public float delay; // 0x80
	public float t; // 0x84
	public float T; // 0x88
	public float vy; // 0x8C
	public bool falling; // 0x90
	public bool done; // 0x91
	public bool hidden; // 0x92
	public int v0; // 0x94
	public int vn; // 0x98
	public int c0; // 0x9C
}

// Namespace: 
[CompilerGenerated]
private sealed class GlassShards.<get_RestPositions>d__22 : IEnumerable<Vector3>, IEnumerable, IEnumerator<Vector3>, IEnumerator, IDisposable // TypeDefIndex: 581
{
	// Fields
	private int <>1__state; // 0x10
	private Vector3 <>2__current; // 0x14
	private int <>l__initialThreadId; // 0x20
	public GlassShards <>4__this; // 0x28
	private GlassShards.Piece[] <>7__wrap1; // 0x30
	private int <>7__wrap2; // 0x38

	// Properties
	private Vector3 System.Collections.Generic.IEnumerator<UnityEngine.Vector3>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		int iVar1;

		System_Object.ctor(this);
		this.__1__state = __1__state;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		this.__l__initialThreadId = iVar1;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		long lVar2;
		bool bVar3;
		Wardraft_Maps_GlassShards__get_RestPositions_d__22_o *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Maps_GlassShards_Piece_array *pWVar5;
		uint uVar6;
		undefined1 auStack_160 [24];
		undefined8 uStack_148;
		float fStack_140;
		undefined1 auStack_cc [148];
		long lStack_38;

		lVar2 = tpidr_el0;
		lStack_38 = *(long *)(lVar2 + 0x28);
		if (this.__1__state == 1) {
			uVar6 = this.__7__wrap2;
			this.__1__state = -1;
			goto LAB_0282b6fc;
		}
		if (this.__1__state == 0) {
			this.__1__state = -1;
			pWVar4 = this;
			if (this.__4__this != null) {
				this.__7__wrap1 = this.__4__this.pieces;
				func_0x026009b8(&this.__7__wrap1);
				uVar6 = 0;
				this.__7__wrap2 = 0;
				method = extraout_x1;
				while( true ) {
					pWVar4 = &this.__7__wrap1;
					pWVar5 = *(Wardraft_Maps_GlassShards_Piece_array **)pWVar4;
					if (pWVar5 == null) break;
					uVar1 = (uint)pWVar5.Length;
					if ((int)uVar1 <= (int)uVar6) {
						*(Wardraft_Maps_GlassShards_Piece_array **)pWVar4 = 0x0;
						func_0x026009b8(pWVar4,0);
						goto LAB_0282b728;
					}
					func_0x05699ae0(auStack_cc,pWVar5.m_Items + (int)uVar6,0x91);
					method = extraout_x1_00;
					if (((pWVar5[(int)uVar6].done & 1U) != 0) && ((pWVar5[(int)uVar6].hidden & 1U) == 0)) {
						func_0x05699ae0(auStack_160,auStack_cc,0x91);
						bVar3 = true;
						this.__1__state = 1;
						(this.__2__current).x = (float)(undefined4)uStack_148;
						(this.__2__current).y = (float)uStack_148._4_4_;
						(this.__2__current).z = fStack_140;
						goto LAB_0282b758;
					}
		LAB_0282b6fc:
					uVar6 = uVar6 + 1;
					this.__7__wrap2 = uVar6;
				}
			}
			ThrowNullReferenceException(pWVar4,method);
		}
		LAB_0282b728:
		bVar3 = false;
		LAB_0282b758:
		if (*(long *)(lVar2 + 0x28) == lStack_38) {
			return bVar3;
		}
		FUN_05699c00();
	}

	[DebuggerHidden]
	private Vector3 System.Collections.Generic.IEnumerator<UnityEngine.Vector3>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Maps_GlassShards_<get_RestPositions>d__22_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		Il2CppObject *pIVar1;
		undefined8 uStack_30;
		float fStack_28;

		fStack_28 = (this.__2__current).z;
		uStack_30._0_4_ = (this.__2__current).x;
		uStack_30._4_4_ = (this.__2__current).y;
		pIVar1 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_30);
		return pIVar1;
	}

	[DebuggerHidden]
	private IEnumerator<Vector3> System.Collections.Generic.IEnumerable<UnityEngine.Vector3>.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		Wardraft_Maps_GlassShards__get_RestPositions_d__22_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_Maps_GlassShards_<get_RestPositions>d__22_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
			__this_00.__4__this = this.__4__this;
			func_0x026009b8();
		}
		return __this_00;
	}

	[DebuggerHidden]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		Wardraft_Maps_GlassShards__get_RestPositions_d__22_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_Maps_GlassShards_<get_RestPositions>d__22_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
			__this_00.__4__this = this.__4__this;
			func_0x026009b8();
		}
		return __this_00;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GlassShards.<get_Rests>d__24 : IEnumerable<ValueTuple<Vector3, Vector3, Vector3, bool>>, IEnumerable, IEnumerator<ValueTuple<Vector3, Vector3, Vector3, bool>>, IEnumerator, IDisposable // TypeDefIndex: 582
{
	// Fields
	private int <>1__state; // 0x10
	[TupleElementNames(new[] { "pos", "face", "ground", "hit" })]
	private ValueTuple<Vector3, Vector3, Vector3, bool> <>2__current; // 0x14
	private int <>l__initialThreadId; // 0x3C
	public GlassShards <>4__this; // 0x40
	private int <i>5__2; // 0x48

	// Properties
	private ValueTuple<Vector3, Vector3, Vector3, bool> System.Collections.Generic.IEnumerator<(UnityEngine.Vector3pos,UnityEngine.Vector3face,UnityEngine.Vector3ground,System.Booleanhit)>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		int iVar1;

		System_Object.ctor(this);
		this.__1__state = __1__state;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		this.__l__initialThreadId = iVar1;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		UnityEngine_Vector3_o item1;
		UnityEngine_Quaternion_o rotation;
		MethodInfo *extraout_x1;
		uint uVar2;
		UnityEngine_Vector3_array *pUVar3;
		Wardraft_Maps_GlassShards_Piece_array *pWVar4;
		System_Boolean_array *pSVar5;
		Wardraft_Maps_GlassShards_o *pWVar6;
		UnityEngine_Vector3_o item2;
		System_ValueTuple_Vector3__Vector3__Vector3__bool__o SStack_90;

		pWVar6 = this.__4__this;
		if (this.__1__state == 1) {
			uVar2 = this._i_5__2;
			this.__1__state = -1;
			goto LAB_0282b978;
		}
		if (this.__1__state != 0) {
			return false;
		}
		this.__1__state = -1;
		this._i_5__2 = 0;
		uVar2 = 0;
		LAB_0282b980:
		if ((pWVar6 == null) || (pWVar4 = pWVar6.pieces, pWVar4 == null)) goto LAB_0282bac8;
		uVar1 = (uint)pWVar4.Length;
		if ((int)uVar1 <= (int)uVar2) {
			return false;
		}
		if (uVar2 < uVar1) {
			if ((pWVar4[(int)uVar2].done == false) || (pWVar4[(int)uVar2].hidden != false)) {
		LAB_0282b978:
				uVar2 = uVar2 + 1;
				this._i_5__2 = uVar2;
				goto LAB_0282b980;
			}
			item1 = pWVar4[(int)uVar2].p;
			rotation = pWVar4[(int)uVar2].q;
			item2 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
			pUVar3 = pWVar6.groundN;
			if (pUVar3 == null) goto LAB_0282bac8;
			uVar2 = this._i_5__2;
			if (uVar2 < (uint)pUVar3.Length) {
				pSVar5 = pWVar6.groundHit;
				if (pSVar5 != null) {
					if (uVar2 < (uint)pSVar5.Length) {
						SStack_90.Item3.z = 0.0;
						SStack_90.Item4 = false;
						SStack_90._37_3_ = 0;
						SStack_90.Item1.z = 0.0;
						SStack_90.Item2.x = 0.0;
						SStack_90.Item1.x = 0.0;
						SStack_90.Item1.y = 0.0;
						SStack_90.Item3.x = 0.0;
						SStack_90.Item3.y = 0.0;
						SStack_90.Item2.y = 0.0;
						SStack_90.Item2.z = 0.0;
						System_ValueTuple<Vector3,_Vector3,_Vector3,_bool>.ctor(&SStack_90,item1,item2,pUVar3[(int)uVar2],pSVar5[(int)uVar2],  Method_System_ValueTuple<Vector3,_Vector3,_Vector3,_bool>__ctor__);
						this.__1__state = 1;
						*(undefined8 *)&(this.__2__current).Item3.z = SStack_90._32_8_;
						(this.__2__current).Item3.x = SStack_90.Item3.x;
						(this.__2__current).Item3.y = SStack_90.Item3.y;
						(this.__2__current).Item2.y = SStack_90.Item2.y;
						(this.__2__current).Item2.z = SStack_90.Item2.z;
						*(undefined8 *)&(this.__2__current).Item1.z = SStack_90._8_8_;
						(this.__2__current).Item1.x = SStack_90.Item1.x;
						(this.__2__current).Item1.y = SStack_90.Item1.y;
						return true;
					}
					goto LAB_0282bacc;
				}
		LAB_0282bac8:
				ThrowNullReferenceException();
			}
		}
		LAB_0282bacc:
		ThrowIndexOutOfRangeException();
	}

	[DebuggerHidden]
	private ValueTuple<Vector3, Vector3, Vector3, bool> System.Collections.Generic.IEnumerator<(UnityEngine.Vector3pos,UnityEngine.Vector3face,UnityEngine.Vector3ground,System.Booleanhit)>.get_Current()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		undefined8 uVar7;

		fVar1 = (this.__2__current).Item3.x;
		fVar2 = (this.__2__current).Item3.y;
		fVar3 = (this.__2__current).Item2.y;
		fVar4 = (this.__2__current).Item2.z;
		uVar7 = *(undefined8 *)&(this.__2__current).Item1.z;
		fVar5 = (this.__2__current).Item1.x;
		fVar6 = (this.__2__current).Item1.y;
		*(undefined8 *)&(__return_storage_ptr__.Item3).z = *(undefined8 *)&(this.__2__current).Item3.z;
		*(undefined8 *)&(__return_storage_ptr__.Item1).z = uVar7;
		(__return_storage_ptr__.Item1).x = fVar5;
		(__return_storage_ptr__.Item1).y = fVar6;
		(__return_storage_ptr__.Item3).x = fVar1;
		(__return_storage_ptr__.Item3).y = fVar2;
		(__return_storage_ptr__.Item2).y = fVar3;
		(__return_storage_ptr__.Item2).z = fVar4;
		return;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Maps_GlassShards_<get_Rests>d__24_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		Il2CppObject *pIVar1;
		undefined8 uStack_50;
		undefined8 uStack_48;
		undefined8 uStack_40;
		undefined8 uStack_38;
		undefined8 uStack_30;

		uStack_30 = *(undefined8 *)&(this.__2__current).Item3.z;
		uStack_38._0_4_ = (this.__2__current).Item3.x;
		uStack_38._4_4_ = (this.__2__current).Item3.y;
		uStack_40._0_4_ = (this.__2__current).Item2.y;
		uStack_40._4_4_ = (this.__2__current).Item2.z;
		uStack_48 = *(undefined8 *)&(this.__2__current).Item1.z;
		uStack_50._0_4_ = (this.__2__current).Item1.x;
		uStack_50._4_4_ = (this.__2__current).Item1.y;
		pIVar1 =  func_0x02600b74(System_ValueTuple<Vector3,_Vector3,_Vector3,_bool>_TypeInfo,&uStack_50);
		return pIVar1;
	}

	[DebuggerHidden]
	private IEnumerator<ValueTuple<Vector3, Vector3, Vector3, bool>> System.Collections.Generic.IEnumerable<(UnityEngine.Vector3pos,UnityEngine.Vector3face,UnityEngine.Vector3ground,System.Booleanhit)>.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		Wardraft_Maps_GlassShards__get_Rests_d__24_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_Maps_GlassShards_<get_Rests>d__24_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
			__this_00.__4__this = this.__4__this;
			func_0x026009b8();
		}
		return __this_00;
	}

	[DebuggerHidden]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		Wardraft_Maps_GlassShards__get_Rests_d__24_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_Maps_GlassShards_<get_Rests>d__24_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
			__this_00.__4__this = this.__4__this;
			func_0x026009b8();
		}
		return __this_00;
	}
}

// Namespace: Wardraft.Maps
public sealed class GlassShards // TypeDefIndex: 583
{
	// Fields
	public const float Thickness = 0.004;
	public const float RestLift = 0.002;
	public const float StepUp = 0.00025;
	private const float SupportTol = 0.006;
	public readonly BreakableGlass glass; // 0x10
	public readonly GameObject go; // 0x18
	[CompilerGenerated]
	private int <Falling>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <StepsRun>k__BackingField; // 0x24
	public Vector3 FirstLanding; // 0x28
	private readonly GlassShards.Piece[] pieces; // 0x38
	private readonly Vector2[][] local; // 0x40
	private readonly Vector3[] groundN; // 0x48
	private readonly bool[] groundHit; // 0x50
	private readonly Mesh mesh; // 0x58
	private readonly Vector3[] verts; // 0x60
	private readonly Vector3[] normals; // 0x68
	private int waiting; // 0x70
	private float acc; // 0x74
	private static readonly int WorldMask; // 0x0
	private static readonly RaycastHit[] downHits; // 0x8
	private readonly MeshRenderer renderer; // 0x78
	private static readonly Collider[] overlapHits; // 0x10

	// Properties
	public int Count { get; }
	public int Falling { get; set; }
	public int Stuck { get; }
	public bool AllRest { get; }
	public int StepsRun { get; set; }
	public IEnumerable<Vector3> RestPositions { get; }
	[TupleElementNames(new[] { "pos", "face", "ground", "hit" })]
	public IEnumerable<ValueTuple<Vector3, Vector3, Vector3, bool>> Rests { get; }
	public int Skipped { get; }

	// Methods

	public int get_Count()
	{
		if (this.pieces != null) {
			return (int)this.pieces.Length;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_Falling()
	{
		return this._Falling_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Falling(int value)
	{
		this._Falling_k__BackingField = value;
		return;
	}

	public int get_Stuck()
	{
		return 0;
	}

	public bool get_AllRest()
	{
		if (this._Falling_k__BackingField != 0) {
			return false;
		}
		return this.waiting == 0;
	}

	[CompilerGenerated]
	public int get_StepsRun()
	{
		return this._StepsRun_k__BackingField;
	}

	[CompilerGenerated]
	private void set_StepsRun(int value)
	{
		this._StepsRun_k__BackingField = value;
		return;
	}

	[IteratorStateMachine(typeof(GlassShards.<get_RestPositions>d__22))]
	public IEnumerable<Vector3> get_RestPositions()
	{
		int iVar1;
		System_Collections_Generic_IEnumerable_Vector3__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Maps_GlassShards_<get_RestPositions>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0xfffffffe;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		*(int *)&__this_00[1].monitor = iVar1;
		*(Wardraft_Maps_GlassShards_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(GlassShards.<get_Rests>d__24))]
	public IEnumerable<ValueTuple<Vector3, Vector3, Vector3, bool>> get_Rests()
	{
		int iVar1;
		System_Collections_Generic_IEnumerable_ValueTuple_Vector3__Vector3__Vector3__bool___o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 = func_0x02600c80(Wardraft_Maps_GlassShards_<get_Rests>d__24_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0xfffffffe;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		*(int *)((long)&__this_00[2].monitor + 4) = iVar1;
		*(Wardraft_Maps_GlassShards_o **)&__this_00[2].field_0x10 = this;
		func_0x026009b8(&__this_00[2].field_0x10,this);
		return __this_00;
	}

	public int get_Skipped()
	{
		uint uVar1;
		int iVar2;
		ulong uVar3;
		long lVar4;
		Wardraft_Maps_GlassShards_Piece_array *pWVar5;
		bool *pbVar6;

		pWVar5 = this.pieces;
		uVar1 = (uint)pWVar5.Length;
		uVar3 = (ulong)uVar1;
		if ((long)(uVar3 << 0x20) < 1) {
			iVar2 = 0;
		}
		else {
			iVar2 = 0;
			lVar4 = (long)(int)uVar1;
			pbVar6 = &pWVar5[0].hidden;
			do {
				lVar4 = lVar4 + -1;
				uVar3 = uVar3 - 1;
				if (*pbVar6 != false) {
					iVar2 = iVar2 + 1;
				}
				pbVar6 = pbVar6 + 0xa0;
			} while (lVar4 != 0);
		}
		return iVar2;
	}

	public void .ctor(BreakableGlass glass, List<ShardDef> defs, Vector3 hitDir, Vector3 blastWorld, bool blast, int seed, Material mat)
	{
		int iVar1;
		ulong uVar2;
		float *pfVar3;
		float *pfVar4;
		ulong uVar5;
		int iVar6;
		int item;
		Wardraft_Maps_GlassShards_Piece_o *pWVar7;
		bool bVar8;
		MethodInfo *pMVar9;
		Wardraft_Maps_GlassSettings_o *pWVar10;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_Transform_o *mapRoot;
		UnityEngine_Collider_o *own;
		System_Random_o *__this_00;
		Wardraft_Maps_GlassShards_Piece_array *pWVar12;
		UnityEngine_Vector2_array_array *pUVar13;
		UnityEngine_Vector2_array_array **ppUVar14;
		UnityEngine_Vector3_array *pUVar15;
		System_Boolean_array *pSVar16;
		System_Boolean_array **ppSVar17;
		Wardraft_Maps_ShardDef_o *d;
		UnityEngine_Vector2_array *pUVar18;
		System_Collections_Generic_List_int__o *__this_01;
		long lVar19;
		long lVar20;
		Il2CppObject *pIVar21;
		undefined1 *puVar22;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Collider_o *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		int iVar23;
		long lVar24;
		long lVar25;
		long lVar26;
		UnityEngine_Vector3_StaticFields *pUVar27;
		long lVar28;
		System_Int32_array *pSVar29;
		Wardraft_Maps_MapOpening_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_MeshRenderer_o **ppUVar30;
		uint uVar31;
		UnityEngine_Mesh_o **ppUVar32;
		UnityEngine_Mesh_o *__this_02;
		UnityEngine_Vector3_array **ppUVar33;
		long lVar34;
		int iVar35;
		int iVar36;
		ulong uVar37;
		UnityEngine_Vector3_array **ppUVar38;
		ulong uVar39;
		ulong uVar40;
		uint uVar41;
		int item_00;
		Wardraft_Maps_GlassShards_Piece_array **ppWVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		double dVar50;
		double dVar51;
		double dVar52;
		undefined8 uVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		float fVar63;
		float fVar64;
		undefined4 uVar65;
		undefined4 uVar66;
		float fVar67;
		float fVar68;
		void *pvVar69;
		UnityEngine_Vector2_o UVar70;
		float fVar71;
		float fVar72;
		float fVar73;
		float fVar74;
		UnityEngine_Vector3_o UVar75;
		UnityEngine_Vector3_o UVar76;
		UnityEngine_Vector3_o UVar77;
		UnityEngine_Vector3_o UVar78;
		UnityEngine_Vector3_o UVar79;
		UnityEngine_Quaternion_o UVar80;
		UnityEngine_Vector3_o upwards;
		float fStack_434;
		float fStack_430;
		float fStack_42c;
		float fStack_378;
		float fStack_374;
		UnityEngine_Bounds_o UStack_370;
		undefined1 auStack_358 [160];
		undefined1 auStack_2b8 [160];
		long alStack_218 [20];
		float fStack_174;
		UnityEngine_RaycastHit_o UStack_170;
		float fStack_140;
		float fStack_13c;
		float fStack_138;
		float fStack_134;
		float fStack_130;
		float fStack_12c;
		float fStack_128;
		float fStack_124;
		float fStack_120;
		float fStack_11c;
		float fStack_118;
		float fStack_114;
		float fStack_110;
		float fStack_10c;
		float fStack_108;
		float fStack_104;
		float fStack_100;
		float fStack_fc;
		float fStack_f8;
		float fStack_f4;
		float fStack_f0;
		float fStack_ec;
		float fStack_e8;
		float fStack_e4;
		float fStack_e0;
		float fStack_dc;
		float fStack_d8;
		float fStack_d4;
		undefined8 uStack_d0;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_b8;
		float fStack_b4;
		undefined2 uStack_b0;
		undefined1 uStack_ae;
		undefined1 uStack_ad;
		int iStack_ac;
		int iStack_a8;
		int iStack_a4;

		method_04 = (ulong)(uint)seed;
		method_03 = (ulong)blast;
		func_0x05699bf0(&fStack_140,0,0xa0);
		fStack_174 = 0.0;
		UStack_170.m_UV.y = 0.0;
		UStack_170.m_Collider = 0;
		UStack_170.m_UV.x = 0.0;
		UStack_170.m_Point.z = 0.0;
		UStack_170.m_Normal.x = 0.0;
		UStack_170.m_Point.x = 0.0;
		UStack_170.m_Point.y = 0.0;
		UStack_170.m_FaceID = 0;
		UStack_170.m_Distance = 0.0;
		UStack_170.m_Normal.y = 0.0;
		UStack_170.m_Normal.z = 0.0;
		(this.FirstLanding).x = NAN;
		(this.FirstLanding).y = 0.0;
		(this.FirstLanding).z = 0.0;
		System_Object.ctor(this);
		this.glass = glass;
		pMVar9 = func_0x026009b8(&this.glass,glass);
		pWVar10 = Wardraft_Maps_GlassSettings.Get(pMVar9);
		if ((glass != null) && (pUVar11 = UnityEngine_Component.get_transform(glass), pUVar11 != null)) {
			UVar75 = UnityEngine_Transform.get_position(pUVar11);
			fVar60 = UVar75.z;
			fVar54 = UVar75.y;
			fVar43 = UVar75.x;
			UVar75 = UnityEngine_Transform.get_right(pUVar11);
			UVar76 = UnityEngine_Transform.get_up(pUVar11);
			UVar77 = UnityEngine_Transform.get_forward(pUVar11);
			UVar80 = UnityEngine_Transform.get_rotation(pUVar11);
			fVar63 = UVar80.w;
			fVar61 = UVar80.z;
			fVar55 = UVar80.y;
			fVar44 = UVar80.x;
			mapRoot = UnityEngine_Transform.get_root(pUVar11);
			own =  UnityEngine_Component.GetComponent<object>(glass, Method_UnityEngine_Component_GetComponent<Collider>__);
			__this_00 = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(__this_00,seed ^ 0x5bd1);
			if (defs != null) {
				pWVar12 =  func_0x02600adc(Wardraft_Maps_GlassShards_Piece___TypeInfo,defs._size);
				ppWVar42 = &this.pieces;
				*ppWVar42 = pWVar12;
				func_0x026009b8(ppWVar42,pWVar12);
				pUVar13 =  func_0x02600adc(UnityEngine_Vector2_____TypeInfo,defs._size);
				ppUVar14 = &this.local;
				*ppUVar14 = pUVar13;
				func_0x026009b8();
				pUVar15 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,defs._size);
				this.groundN = pUVar15;
				func_0x026009b8();
				pSVar16 = func_0x02600adc(bool___TypeInfo,defs._size);
				ppSVar17 = &this.groundHit;
				*ppSVar17 = pSVar16;
				func_0x026009b8();
				fVar46 = fVar54 - blastWorld.y;
				fVar45 = fVar43 - blastWorld.x;
				if (!blast) {
					fVar46 = hitDir.y;
					fVar45 = hitDir.x;
				}
				fVar56 = fVar60 - blastWorld.z;
				if (!blast) {
					fVar56 = hitDir.z;
				}
				x = glass.opening;
				fVar57 = 1.0;
				if (fVar56 * UVar77.z + fVar45 * UVar77.x + fVar46 * UVar77.y + 0.0001 < 0.0) {
					fVar57 = -1.0;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar8) {
					if (glass.opening == null) goto LAB_0282988c;
					fVar45 = glass.opening.wallThickness * 0.5;
				}
				else {
					fVar45 = 0.15;
				}
				fVar46 = (glass.size).y;
				iVar23 = 0;
				if (0 < defs._size) {
					uVar31 = 0;
					lVar34 = 0x20;
					pUVar13 = *ppUVar14;
					do {
						pMVar9 = Method_System_Collections_Generic_List<ShardDef>_get_Item__;
						d =  System_Collections_Generic_List<object>.get_Item(defs,uVar31,  Method_System_Collections_Generic_List<ShardDef>_get_Item__);
						if ((Wardraft_Maps_GlassShards_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Maps_GlassShards_TypeInfo);
						}
						pUVar18 = Wardraft_Maps_GlassShards.Jag(d,__this_00,pMVar9);
						if (pUVar13 == null) goto LAB_0282988c;
						if ((uint)pUVar13.Length <= uVar31) goto LAB_02829888;
						*(UnityEngine_Vector2_array **)((long)pUVar13.m_Items + lVar34 + -0x20) = pUVar18;
						func_0x026009b8();
						pUVar13 = *ppUVar14;
						if (pUVar13 == null) goto LAB_0282988c;
						if ((uint)pUVar13.Length <= uVar31) goto LAB_02829888;
						lVar24 = *(long *)((long)pUVar13.m_Items + lVar34 + -0x20);
						if (lVar24 == 0) goto LAB_0282988c;
						uVar31 = uVar31 + 1;
						lVar34 = lVar34 + 8;
						iVar23 = iVar23 + *(int *)(lVar24 + 0x18) * 5 + 1;
					} while ((int)uVar31 < defs._size);
				}
				pUVar15 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,iVar23);
				ppUVar38 = &this.verts;
				*ppUVar38 = pUVar15;
				func_0x026009b8(ppUVar38,pUVar15);
				pUVar15 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,iVar23);
				ppUVar33 = &this.normals;
				*ppUVar33 = pUVar15;
				func_0x026009b8(ppUVar33,pUVar15);
				__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
				System_Collections_Generic_List<int>.ctor(__this_01,iVar23 * 3, Method_System_Collections_Generic_List<int>__ctor__);
				uVar31 = defs._size;
				uVar39 = (ulong)uVar31;
				lVar34 = func_0x02600adc(float___TypeInfo,uVar39);
				lVar24 = func_0x02600adc(float___TypeInfo,uVar39);
				lVar19 = func_0x02600adc(float___TypeInfo,uVar39);
				alStack_218[1] = 3;
				alStack_218[0] = (long)(int)uVar31;
				lVar20 = func_0x02600ae4(double____TypeInfo,alStack_218);
				if (0 < (int)uVar31) {
					lVar28 = 0x48;
					if (!blast) {
						lVar28 = 0x44;
					}
					if (__this_00 == null) goto LAB_0282988c;
					uVar40 = 0;
					lVar26 = 0x54;
					if (!blast) {
						lVar26 = 0x50;
					}
					do {
						dVar50 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
						dVar51 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
						dVar52 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
						uVar53 = (*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
						if (lVar20 == 0) goto LAB_0282988c;
						if ((**(uint **)(lVar20 + 0x10) <= uVar40) || (lVar25 = *(long *)(*(uint **)(lVar20 + 0x10) + 4), (int)lVar25 == 0)) goto LAB_02829888;
						*(undefined8 *)(lVar20 + lVar25 * uVar40 * 8 + 0x20) = uVar53;
						uVar53 = (*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
						if ((**(uint **)(lVar20 + 0x10) <= uVar40) || (lVar25 = *(long *)(*(uint **)(lVar20 + 0x10) + 4), (uint)lVar25 < 2)) goto LAB_02829888;
						*(undefined8 *)(lVar20 + lVar25 * uVar40 * 8 + 0x28) = uVar53;
						uVar53 = (*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
						if ((**(uint **)(lVar20 + 0x10) <= uVar40) || (lVar25 = *(long *)(*(uint **)(lVar20 + 0x10) + 4), (uint)lVar25 < 3)) goto LAB_02829888;
						*(undefined8 *)(lVar20 + lVar25 * uVar40 * 8 + 0x30) = uVar53;
						if (pWVar10 == null) goto LAB_0282988c;
						fVar56 = fVar57;
						if ((double)*(float *)((long)&pWVar10.klass + lVar28) <= dVar50) {
							fVar56 = -fVar57;
						}
						if (lVar34 == 0) goto LAB_0282988c;
						if (*(uint *)(lVar34 + 0x18) <= uVar40) goto LAB_02829888;
						lVar25 = lVar26;
						if (fVar56 != fVar57) {
							lVar25 = 0x58;
						}
						*(float *)(lVar34 + 0x20 + uVar40 * 4) = fVar56;
						if (lVar24 == 0) goto LAB_0282988c;
						if (*(uint *)(lVar24 + 0x18) <= uVar40) goto LAB_02829888;
						*(float *)(lVar24 + 0x20 + uVar40 * 4) = pWVar10.minFromWall + *(float *)((long)&pWVar10.klass + lVar25) * (float)(dVar51 * dVar51);
						pIVar21 = System_Collections_Generic_List<object>.get_Item(defs,(int)uVar40,  Method_System_Collections_Generic_List<ShardDef>_get_Item__);
						if (pIVar21 == null) goto LAB_0282988c;
						fVar56 = pWVar10.alongSpread;
						fVar62 = (glass.size).x;
						fVar47 = *(float *)&pIVar21[1].monitor + ((float)(dVar52 + -0.5) + (float)(dVar52 + -0.5)) * fVar56;
						fVar64 = fVar62 * -0.5 - fVar56;
						fVar56 = fVar56 + fVar62 * 0.5;
						if (fVar47 <= fVar56) {
							fVar56 = fVar47;
						}
						if (fVar47 < fVar64) {
							fVar56 = fVar64;
						}
						if (lVar19 == 0) goto LAB_0282988c;
						if (*(uint *)(lVar19 + 0x18) <= uVar40) goto LAB_02829888;
						*(float *)(lVar19 + 0x20 + uVar40 * 4) = fVar56;
						uVar40 = uVar40 + 1;
					} while (uVar31 != uVar40);
				}
				iVar23 = 0;
				lVar28 = lVar19 + 0x24;
				lVar26 = lVar24 + 0x24;
				do {
					if (0 < (int)uVar31) {
						uVar40 = 0;
						do {
							uVar2 = uVar40 + 1;
							if ((long)uVar2 < (long)(int)uVar31) {
								if (lVar34 == 0) goto LAB_0282988c;
								uVar41 = *(uint *)(lVar34 + 0x18);
								pfVar3 = (float *)(lVar19 + uVar40 * 4 + 0x20);
								pfVar4 = (float *)(lVar24 + uVar40 * 4 + 0x20);
								uVar37 = uVar40;
								do {
									if ((uVar41 <= uVar40) || (uVar5 = uVar37 + 1, uVar41 <= uVar5)) goto LAB_02829888;
									if (*(float *)(lVar34 + uVar40 * 4 + 0x20) == *(float *)(lVar34 + 0x24 + uVar37 * 4)) {
										if (lVar19 == 0) goto LAB_0282988c;
										if ((*(uint *)(lVar19 + 0x18) <= uVar5) || (*(uint *)(lVar19 + 0x18) <= uVar40)) goto LAB_02829888;
										if (lVar24 == 0) goto LAB_0282988c;
										if ((*(uint *)(lVar24 + 0x18) <= uVar5) || (*(uint *)(lVar24 + 0x18) <= uVar40)) goto LAB_02829888;
										fVar62 = *pfVar3;
										fVar57 = *(float *)(lVar28 + uVar37 * 4) - fVar62;
										fVar56 = *(float *)(lVar26 + uVar37 * 4) - *pfVar4;
										fVar47 = fVar57 * fVar57 + fVar56 * fVar56;
										if (fVar47 < 0.0049) {
											fVar47 = SQRT(fVar47);
											if (fVar47 <= 0.0001) {
												func_0x05699b70((float)((int)uVar37 + 1) * 2.39996,&fStack_374,&fStack_378);
												fVar57 = fStack_378;
												fVar56 = fStack_374;
											}
											else {
												fVar57 = fVar57 / fVar47;
												fVar56 = fVar56 / fVar47;
											}
											fVar47 = (0.07 - fVar47) * 0.5 + 0.001;
											fVar57 = fVar47 * fVar57;
											*pfVar3 = fVar62 - fVar57;
											if (pWVar10 == null) goto LAB_0282988c;
											fVar47 = fVar47 * fVar56;
											fVar62 = *pfVar4 - fVar47;
											fVar56 = pWVar10.minFromWall;
											if (pWVar10.minFromWall <= fVar62) {
												fVar56 = fVar62;
											}
											*pfVar4 = fVar56;
											*(float *)(lVar28 + uVar37 * 4) = fVar57 + *(float *)(lVar28 + uVar37 * 4);
											fVar47 = fVar47 + *(float *)(lVar26 + uVar37 * 4);
											fVar56 = pWVar10.minFromWall;
											if (pWVar10.minFromWall <= fVar47) {
												fVar56 = fVar47;
											}
											*(float *)(lVar26 + uVar37 * 4) = fVar56;
										}
									}
									uVar37 = uVar37 + 1;
								} while (uVar39 - 1 != uVar37);
							}
							uVar40 = uVar2;
						} while (uVar2 != uVar39);
					}
					iVar23 = iVar23 + 1;
				} while (iVar23 != 6);
				if (0 < defs._size) {
					fVar56 = 2.5;
					if (!blast) {
						fVar56 = 1.2;
					}
					fVar46 = fVar46 * 0.5 + 0.03;
					iVar23 = 0;
					uVar31 = 0;
					do {
						method_02 =  Method_System_Collections_Generic_List<ShardDef>_get_Item__;
						pIVar21 = System_Collections_Generic_List<object>.get_Item(defs,uVar31,  Method_System_Collections_Generic_List<ShardDef>_get_Item__);
						pUVar13 = *ppUVar14;
						if (pUVar13 == null) goto LAB_0282988c;
						if ((uint)pUVar13.Length <= uVar31) {
		LAB_02829888:
							ThrowIndexOutOfRangeException();
						}
						lVar28 = (long)(int)uVar31;
						pUVar18 = pUVar13[lVar28];
						if (pUVar18 == null) goto LAB_0282988c;
						iVar6 = (int)pUVar18.Length;
						iVar1 = iVar23 + 1;
						if (0 < iVar6) {
							if (__this_01 == null) goto LAB_0282988c;
							iVar35 = 1;
							do {
								pMVar9 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar29 = __this_01._items;
								__this_01._version = __this_01._version + 1;
								if (pSVar29 == null) goto LAB_0282988c;
								uVar41 = __this_01._size;
								if (uVar41 < (uint)pSVar29.Length) {
									__this_01._size = uVar41 + 1;
									pSVar29[(int)uVar41] = iVar23;
									__this_01._version = __this_01._version + 1;
								}
								else {
									method_02 = *(UnityEngine_Collider_o **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar23,method_02);
									pMVar9 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar29 = __this_01._items;
									__this_01._version = __this_01._version + 1;
									if (pSVar29 == null) goto LAB_0282988c;
								}
								uVar41 = __this_01._size;
								if (uVar41 < (uint)pSVar29.Length) {
									__this_01._size = uVar41 + 1;
									pSVar29[(int)uVar41] = iVar23 + iVar35;
								}
								else {
									method_02 = *(UnityEngine_Collider_o **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar23 + iVar35,method_02);
									pSVar29 = __this_01._items;
									pMVar9 = Method_System_Collections_Generic_List<int>_Add__;
								}
								iVar36 = 0;
								if (iVar35 != iVar6) {
									iVar36 = iVar35;
								}
								__this_01._version = __this_01._version + 1;
								if (pSVar29 == null) goto LAB_0282988c;
								uVar41 = __this_01._size;
								if (uVar41 < (uint)pSVar29.Length) {
									__this_01._size = uVar41 + 1;
									pSVar29[(int)uVar41] = iVar36 + iVar1;
								}
								else {
									method_02 = *(UnityEngine_Collider_o **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar36 + iVar1,method_02);
								}
								iVar35 = iVar35 + 1;
							} while (iVar35 - iVar6 != 1);
							if (0 < iVar6) {
								iVar36 = iVar6;
								iVar35 = iVar23 + iVar6;
								do {
									pMVar9 = Method_System_Collections_Generic_List<int>_Add__;
									item_00 = iVar35 + 4;
									pSVar29 = __this_01._items;
									__this_01._version = __this_01._version + 1;
									if (pSVar29 == null) goto LAB_0282988c;
									uVar41 = __this_01._size;
									item = iVar35 + 1;
									if (uVar41 < (uint)pSVar29.Length) {
										__this_01._size = uVar41 + 1;
										pSVar29[(int)uVar41] = item;
										__this_01._version = __this_01._version + 1;
									}
									else {
										method_02 = *(UnityEngine_Collider_o **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<int>.AddWithResize(__this_01,item,method_02);
										pMVar9 = Method_System_Collections_Generic_List<int>_Add__;
										pSVar29 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar29 == null) goto LAB_0282988c;
									}
									uVar41 = __this_01._size;
									if (uVar41 < (uint)pSVar29.Length) {
										__this_01._size = uVar41 + 1;
										pSVar29[(int)uVar41] = iVar35 + 2;
										__this_01._version = __this_01._version + 1;
									}
									else {
										method_02 = *(UnityEngine_Collider_o **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar35 + 2,method_02);
										pMVar9 = Method_System_Collections_Generic_List<int>_Add__;
										pSVar29 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar29 == null) goto LAB_0282988c;
									}
									uVar41 = __this_01._size;
									iVar35 = iVar35 + 3;
									if (uVar41 < (uint)pSVar29.Length) {
										__this_01._size = uVar41 + 1;
										pSVar29[(int)uVar41] = iVar35;
										__this_01._version = __this_01._version + 1;
									}
									else {
										method_02 = *(UnityEngine_Collider_o **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar35,method_02);
										pMVar9 = Method_System_Collections_Generic_List<int>_Add__;
										pSVar29 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar29 == null) goto LAB_0282988c;
									}
									uVar41 = __this_01._size;
									if (uVar41 < (uint)pSVar29.Length) {
										__this_01._size = uVar41 + 1;
										pSVar29[(int)uVar41] = item;
										__this_01._version = __this_01._version + 1;
									}
									else {
										method_02 = *(UnityEngine_Collider_o **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<int>.AddWithResize(__this_01,item,method_02);
										pMVar9 = Method_System_Collections_Generic_List<int>_Add__;
										pSVar29 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar29 == null) goto LAB_0282988c;
									}
									uVar41 = __this_01._size;
									if (uVar41 < (uint)pSVar29.Length) {
										__this_01._size = uVar41 + 1;
										pSVar29[(int)uVar41] = iVar35;
										__this_01._version = __this_01._version + 1;
									}
									else {
										method_02 = *(UnityEngine_Collider_o **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar35,method_02);
										pMVar9 = Method_System_Collections_Generic_List<int>_Add__;
										pSVar29 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar29 == null) goto LAB_0282988c;
									}
									uVar41 = __this_01._size;
									if (uVar41 < (uint)pSVar29.Length) {
										__this_01._size = uVar41 + 1;
										pSVar29[(int)uVar41] = item_00;
									}
									else {
										method_02 = *(UnityEngine_Collider_o **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<int>.AddWithResize(__this_01,item_00,method_02);
									}
									iVar36 = iVar36 + -1;
									iVar35 = item_00;
								} while (iVar36 != 0);
							}
						}
						if (pIVar21 == null) goto LAB_0282988c;
						fVar57 = *(float *)&pIVar21[1].monitor;
						fVar47 = *(float *)((long)&pIVar21[1].monitor + 4);
						fStack_140 = fVar43 + UVar75.x * fVar57 + UVar76.x * fVar47;
						fStack_13c = fVar54 + UVar75.y * fVar57 + UVar76.y * fVar47;
						fStack_138 = fVar60 + UVar75.z * fVar57 + UVar76.z * fVar47;
						fStack_12c = 0.0;
						fStack_130 = 0.0;
						fStack_134 = 0.0;
						fStack_fc = 0.0;
						fStack_100 = 0.0;
						fStack_f4 = 0.0;
						fStack_f8 = 0.0;
						fStack_c4 = 0.0;
						fStack_c8 = 0.0;
						uStack_d0 = 0;
						fStack_b4 = 0.0;
						fStack_b8 = 0.0;
						fStack_c0 = 0.0;
						uStack_b0 = CONCAT11(uStack_b0._1_1_,1);
						uStack_ad = 0;
						uStack_ae = 0;
						fStack_128 = fStack_140;
						fStack_124 = fStack_13c;
						fStack_120 = fStack_138;
						fStack_11c = fStack_140;
						fStack_118 = fStack_13c;
						fStack_114 = fStack_138;
						fStack_110 = fVar44;
						fStack_10c = fVar55;
						fStack_108 = fVar61;
						fStack_104 = fVar63;
						fStack_f0 = fVar44;
						fStack_ec = fVar55;
						fStack_e8 = fVar61;
						fStack_e4 = fVar63;
						fStack_e0 = fVar44;
						fStack_dc = fVar55;
						fStack_d8 = fVar61;
						fStack_d4 = fVar63;
						iStack_ac = iVar23;
						iStack_a8 = iVar6;
						iStack_a4 = iVar1;
						if (lVar20 == 0) goto LAB_0282988c;
						if (**(uint **)(lVar20 + 0x10) <= uVar31) goto LAB_02829888;
						lVar26 = *(long *)(*(uint **)(lVar20 + 0x10) + 4);
						iVar23 = (int)lVar26;
						if ((iVar23 == 0) || (iVar23 == 1)) goto LAB_02829888;
						if (lVar34 == 0) goto LAB_0282988c;
						if (*(uint *)(lVar34 + 0x18) <= uVar31) goto LAB_02829888;
						if (lVar24 == 0) goto LAB_0282988c;
						if (*(uint *)(lVar24 + 0x18) <= uVar31) goto LAB_02829888;
						if (lVar19 == 0) goto LAB_0282988c;
						if (*(uint *)(lVar19 + 0x18) <= uVar31) goto LAB_02829888;
						fVar57 = *(float *)(lVar24 + lVar28 * 4 + 0x20);
						lVar26 = lVar20 + lVar26 * lVar28 * 8;
						dVar51 = *(double *)(lVar26 + 0x20);
						dVar50 = *(double *)(lVar26 + 0x28);
						fVar62 = *(float *)(lVar34 + lVar28 * 4 + 0x20);
						fVar47 = *(float *)(lVar19 + lVar28 * 4 + 0x20);
						uVar41 = 0;
						pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
						iVar23 = iVar1 + iVar6 * 5;
						fStack_42c = (pUVar27.upVector).x;
						fStack_430 = (pUVar27.upVector).y;
						fStack_434 = (pUVar27.upVector).z;
						do {
							fVar64 = fVar57;
							if ((uVar41 & 1) != 0) {
								if (pWVar10 == null) goto LAB_0282988c;
								fVar64 = pWVar10.minFromWall + 0.1;
							}
							fVar58 = fVar62;
							if ((uVar41 & 2) != 0) {
								fVar58 = -fVar62;
							}
							fVar48 = (float)(uVar41 >> 2) * 0.07;
							if ((uVar31 & 1) != 0) {
								fVar48 = -((float)(uVar41 >> 2) * 0.07);
							}
							if (pWVar10 == null) goto LAB_0282988c;
							fVar67 = pWVar10.maxDrop;
							if ((Wardraft_Maps_GlassShards_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar48 = fVar47 + fVar48;
							fVar58 = fVar58 * (fVar45 + fVar64);
							UVar78.x = ((fVar43 + UVar75.x * fVar48) - UVar76.x * fVar46) + UVar77.x * fVar58;
							UVar78.y = ((fVar54 + UVar75.y * fVar48) - UVar76.y * fVar46) + UVar77.y * fVar58;
							UVar78.z = ((fVar60 + UVar75.z * fVar48) - UVar76.z * fVar46) + UVar77.z * fVar58;
							bVar8 = Wardraft_Maps_GlassShards.Down(UVar78,fVar67,mapRoot,&UStack_170,method_02);
							if (bVar8) {
								UVar78 = UnityEngine_RaycastHit.get_normal(&UStack_170);
								fVar67 = UVar78.z;
								fVar48 = UVar78.y;
								fVar58 = UVar78.x;
								bVar8 = 0.5 <= dVar50;
								fVar64 = fVar58;
								if (bVar8) {
									fVar64 = -fVar58;
								}
								fVar74 = fVar48;
								fVar72 = fVar67;
								if (bVar8) {
									fVar74 = -fVar48;
									fVar72 = -fVar67;
								}
								UVar80 = UnityEngine_Quaternion.AngleAxis((float)dVar51 * 360.0,UVar78);
								UVar79 = UnityEngine_Quaternion.op_Multiply(UVar80,UnityEngine_Vector3.forwardVector);
								fVar68 = UVar79.z;
								fVar73 = UVar79.y;
								fVar71 = UVar79.x;
								fVar49 = fVar67 * fVar67 + fVar58 * fVar58 + fVar48 * fVar48;
								if (UnityEngine_Mathf.Epsilon <= fVar49) {
									fVar59 = fVar67 * fVar68 + fVar58 * fVar71 + fVar48 * fVar73;
									fVar71 = fVar71 - (fVar58 * fVar59) / fVar49;
									fVar73 = fVar73 - (fVar48 * fVar59) / fVar49;
									fVar68 = fVar68 - (fVar67 * fVar59) / fVar49;
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar49 = SQRT(fVar68 * fVar68 + fVar71 * fVar71 + fVar73 * fVar73);
								if (fVar49 <= 1e-05) {
									pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar71 = (pUVar27.zeroVector).x;
									fVar73 = (pUVar27.zeroVector).y;
									fVar68 = (pUVar27.zeroVector).z;
								}
								else {
									fVar71 = fVar71 / fVar49;
									fVar73 = fVar73 / fVar49;
									fVar68 = fVar68 / fVar49;
								}
								upwards.x = fVar58 * 0.0001 + fVar71;
								upwards.y = fVar48 * 0.0001 + fVar73;
								upwards.z = fVar67 * 0.0001 + fVar68;
								UVar79.y = fVar74;
								UVar79.x = fVar64;
								UVar79.z = fVar72;
								UVar80 = UnityEngine_Quaternion.LookRotation(UVar79,upwards);
								UVar79 = UnityEngine_RaycastHit.get_point(&UStack_170);
								if ((Wardraft_Maps_GlassShards_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								method_03 = &fStack_174;
								method_02 = own;
								bVar8 = Wardraft_Maps_GlassShards.Supported(UVar79,UVar78,UVar80,pUVar18,mapRoot,own,(float *)method_03, method_04);
								if (bVar8) {
									if (uVar31 != 0) {
										lVar25 = 0;
										lVar26 = 0x20;
										do {
											pSVar16 = *ppSVar17;
											if (pSVar16 == null) goto LAB_0282988c;
											if ((ulong)(uint)pSVar16.Length <= lVar26 - 0x20U) goto LAB_02829888;
											if (pSVar16[lVar26 + -0x20] != false) {
												pWVar12 = *ppWVar42;
												if (pWVar12 == null) goto LAB_0282988c;
												if ((ulong)(uint)pWVar12.Length <= lVar26 - 0x20U) goto LAB_02829888;
												fVar64 = *(float *)((long)&pWVar12[0].land.x + lVar25);
												fVar72 = *(float *)((long)&pWVar12[0].land.y + lVar25);
												fVar74 = *(float *)((long)&pWVar12[0].land.z + lVar25);
												UVar78 = UnityEngine_RaycastHit.get_point(&UStack_170);
												fVar64 = fVar64 - UVar78.x;
												fVar72 = fVar72 - UVar78.y;
												fVar74 = fVar74 - UVar78.z;
												if (fVar74 * fVar74 + fVar64 * fVar64 + fVar72 * fVar72 < 0.0049) goto LAB_0282909c;
											}
											uVar39 = lVar26 - 0x1f;
											lVar26 = lVar26 + 1;
											lVar25 = lVar25 + 0xa0;
											if (uVar31 <= uVar39) break;
										} while( true );
									}
									UVar78 = UnityEngine_RaycastHit.get_point(&UStack_170);
									bVar8 = true;
									fVar72 = UVar78.x + fVar58 * fStack_174;
									fVar74 = UVar78.y + fVar48 * fStack_174;
									fVar71 = UVar78.z + fVar67 * fStack_174;
									fVar57 = UVar80.y;
									fVar47 = UVar80.z;
									fVar62 = UVar80.w;
									fVar64 = UVar80.x;
									fStack_434 = fVar67;
									fStack_430 = fVar48;
									fStack_42c = fVar58;
									goto LAB_02829120;
								}
							}
		LAB_0282909c:
							bVar8 = uVar41 < 9;
							uVar41 = uVar41 + 1;
						} while (bVar8);
						bVar8 = false;
						fVar72 = 0.0;
						fVar74 = 0.0;
						fVar71 = 0.0;
						fVar57 = fVar55;
						fVar47 = fVar61;
						fVar62 = fVar63;
						fVar64 = fVar44;
		LAB_02829120:
						fVar58 = fStack_13c;
						pUVar15 = this.groundN;
						if (pUVar15 == null) goto LAB_0282988c;
						if ((uint)pUVar15.Length <= uVar31) goto LAB_02829888;
						pUVar15[lVar28].x = fStack_42c;
						pUVar15[lVar28].y = fStack_430;
						pUVar15[lVar28].z = fStack_434;
						pSVar16 = *ppSVar17;
						if (pSVar16 == null) goto LAB_0282988c;
						if ((uint)pSVar16.Length <= uVar31) goto LAB_02829888;
						pSVar16[lVar28] = bVar8;
						if (bVar8) {
							fVar48 = (float)(uVar31 % 5) * 0.00025 + 0.002 + 0.002;
							fStack_134 = fVar72 + fVar48 * fStack_42c;
							fVar74 = fVar74 + fVar48 * fStack_430;
							fStack_12c = fVar71 + fVar48 * fStack_434;
							fStack_130 = fVar74;
							fStack_100 = fVar64;
							fStack_fc = fVar57;
							fStack_f8 = fVar47;
							fStack_f4 = fVar62;
							if (blast) {
								if (__this_00 == null) goto LAB_0282988c;
								fVar57 = pWVar10.blastUp;
								dVar50 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
								fVar57 = fVar57 * ((float)dVar50 * 0.6 + 0.4);
							}
							else {
								if (__this_00 == null) goto LAB_0282988c;
								dVar50 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
								fVar57 = (float)dVar50 * 0.2;
							}
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar47 = fVar58 - fVar74;
							if (fVar58 - fVar74 <= 0.02) {
								fVar47 = 0.02;
							}
							UVar78 = UnityEngine_Physics.get_gravity();
							fVar62 = UVar78.y;
							fStack_b8 = ((fVar57 + SQRT(fVar57 * fVar57 - fVar47 * (fVar62 + fVar62))) / -fVar62) * (pWVar10.airDrag * 0.15 + 1.0);
							if (fStack_b8 <= 0.12) {
								fStack_b8 = 0.12;
							}
							fStack_b4 = ((fStack_130 - fStack_13c) + fStack_b8 * fVar62 * -0.5 * fStack_b8) / fStack_b8;
							dVar50 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
							dVar51 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
							dVar52 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar57 = (float)dVar50 + -0.5;
							fVar47 = (float)dVar51 + -0.5;
							fVar62 = (float)dVar52 + -0.5;
							fVar64 = SQRT(fVar57 * fVar57 + fVar47 * fVar47 + fVar62 * fVar62);
							if (fVar64 <= 1e-05) {
								pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar57 = (pUVar27.zeroVector).x;
								fVar47 = (pUVar27.zeroVector).y;
								fStack_c8 = (pUVar27.zeroVector).z;
							}
							else {
								fVar57 = fVar57 / fVar64;
								fVar47 = fVar47 / fVar64;
								fStack_c8 = fVar62 / fVar64;
							}
							uStack_d0 = CONCAT44(fVar47,fVar57);
							if (fStack_c8 * fStack_c8 + fVar47 * fVar47 + fVar57 * fVar57 < 0.1) {
								pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
								uStack_d0._0_4_ = (pUVar27.rightVector).x;
								uStack_d0._4_4_ = (pUVar27.rightVector).y;
								fStack_c8 = (pUVar27.rightVector).z;
							}
							dVar50 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
							fStack_c4 = fVar56 + (float)dVar50 * 1.5;
							pvVar69 = pIVar21[1].monitor;
							UVar70 = glass._LastImpact_k__BackingField;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar50 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
							if (blast) {
								fStack_c0 = (float)dVar50 * 0.03;
							}
							else {
								fVar57 = SUB84(pvVar69,0) - UVar70.x;
								fVar47 = (float)((ulong)pvVar69 >> 0x20) - UVar70.y;
								fStack_c0 = SQRT(fVar57 * fVar57 + fVar47 * fVar47) * 0.12 + (float)dVar50 * 0.06;
							}
							pWVar12 = *ppWVar42;
							func_0x05699ae0(alStack_218,&fStack_140,0xa0);
							if (pWVar12 == null) goto LAB_0282988c;
							func_0x05699ae0(auStack_358,alStack_218,0xa0);
							if ((uint)pWVar12.Length <= uVar31) goto LAB_02829888;
							pWVar7 = pWVar12.m_Items + lVar28 + -1;
							puVar22 = auStack_358;
						}
						else {
							uStack_ae = 1;
							uStack_b0 = 0x100;
							pWVar12 = *ppWVar42;
							fStack_140 = fVar43;
							fStack_13c = fVar54;
							fStack_138 = fVar60;
							fStack_134 = fVar43;
							fStack_130 = fVar54;
							fStack_12c = fVar60;
							fStack_128 = fVar43;
							fStack_124 = fVar54;
							fStack_120 = fVar60;
							fStack_11c = fVar43;
							fStack_118 = fVar54;
							fStack_114 = fVar60;
							fStack_100 = fVar44;
							fStack_fc = fVar55;
							fStack_f8 = fVar61;
							fStack_f4 = fVar63;
							func_0x05699ae0(alStack_218,&fStack_140,0xa0);
							if (pWVar12 == null) goto LAB_0282988c;
							func_0x05699ae0(auStack_2b8,alStack_218,0xa0);
							if ((uint)pWVar12.Length <= uVar31) goto LAB_02829888;
							pWVar7 = pWVar12.m_Items + lVar28 + -1;
							puVar22 = auStack_2b8;
						}
						func_0x05699ae0(pWVar7 + 1,puVar22,0xa0);
						uVar31 = uVar31 + 1;
					} while ((int)uVar31 < defs._size);
				}
				x_00 = glass.shardGo;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Equality(x_00,null);
				if (bVar8) {
					pUVar11 = UnityEngine_Transform.get_root(pUVar11);
					Wardraft_Maps_BreakableGlass.PrepareShards(glass,pUVar11,mat,method_03);
				}
				this.go = glass.shardGo;
				func_0x026009b8();
				ppUVar32 = &this.mesh;
				*ppUVar32 = glass.shardMesh;
				func_0x026009b8(ppUVar32);
				ppUVar30 = &this.renderer;
				*ppUVar30 = glass.shardRenderer;
				func_0x026009b8(ppUVar30);
				if (*ppUVar32 != null) {
					UnityEngine_Mesh.Clear(*ppUVar32);
					Wardraft_Maps_GlassShards.WriteVertices(this,1.0,method_00);
					if (this.mesh != null) {
						UnityEngine_Mesh.set_vertices(this.mesh,*ppUVar38);
						if (*ppUVar32 != null) {
							UnityEngine_Mesh.set_normals(*ppUVar32,*ppUVar33);
							if (*ppUVar32 != null) {
								UnityEngine_Mesh.SetTriangles(*ppUVar32,__this_01,0,false);
								__this_02 = *ppUVar32;
								if (__this_02 != null) {
									pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar65 = (pUVar27.oneVector).x;
									uVar66 = (pUVar27.oneVector).y;
									UStack_370.m_Extents.z = (pUVar27.oneVector).z * 60.0 * 0.5;
									UStack_370.m_Extents.x = (float)uVar65 * 60.0 * 0.5;
									UStack_370.m_Extents.y = (float)uVar66 * 60.0 * 0.5;
									UStack_370.m_Center.x = fVar43;
									UStack_370.m_Center.y = fVar54;
									UStack_370.m_Center.z = fVar60;
									UnityEngine_Mesh.set_bounds(__this_02,&UStack_370);
									Wardraft_Maps_GlassShards.QueueAll(this,method_01);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar8 = UnityEngine_Object.op_Inequality(mat,null);
									if (bVar8) {
										if (*ppUVar30 == null) goto LAB_0282988c;
										UnityEngine_Renderer.set_sharedMaterial(*ppUVar30,mat);
									}
									if (*ppUVar30 != null) {
										UnityEngine_Renderer.set_enabled(*ppUVar30,true);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_0282988c:
		ThrowNullReferenceException();
	}

	private static bool IsMap(Collider c, Transform mapRoot)
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar3;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(c,null);
		if (!bVar1) {
			return false;
		}
		if (c != null) {
			x = UnityEngine_Collider.get_attachedRigidbody(c);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				return false;
			}
			pUVar3 = UnityEngine_Component.get_transform(c);
			if (pUVar3 != null) {
				if (pcRam0000000005e1b2f8 == (code *)0x0) {
					pcRam0000000005e1b2f8 = (code *)func_0x026009d0(&UNK_011661c1 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
				}
				uVar2 = (*pcRam0000000005e1b2f8)(pUVar3,mapRoot);
				return (bool)uVar2;
			}
		}
		ThrowNullReferenceException();
	}

	private static bool Down(Vector3 from, float maxDrop, Transform mapRoot, out RaycastHit best)
	{
		undefined8 *puVar1;
		int layerMask;
		bool bVar2;
		uint uVar3;
		UnityEngine_Collider_o *pUVar4;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		UnityEngine_RaycastHit_array *pUVar5;
		ulong uVar6;
		bool bVar7;
		long lVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_RaycastHit_o UStack_c0;

		UStack_c0.m_UV.y = 0.0;
		UStack_c0.m_Collider = 0;
		UStack_c0.m_UV.x = 0.0;
		UStack_c0.m_Point.z = 0.0;
		UStack_c0.m_Normal.x = 0.0;
		UStack_c0.m_Point.x = 0.0;
		UStack_c0.m_Point.y = 0.0;
		UStack_c0.m_FaceID = 0;
		UStack_c0.m_Distance = 0.0;
		UStack_c0.m_Normal.y = 0.0;
		UStack_c0.m_Normal.z = 0.0;
		*(undefined8 *)&(best.m_UV).y = 0;
		best.m_Distance = 0.0;
		(best.m_UV).x = 0.0;
		*(undefined8 *)&(best.m_Point).z = 0;
		(best.m_Point).x = 0.0;
		(best.m_Point).y = 0.0;
		best.m_FaceID = 0;
		best.m_Distance = 0.0;
		(best.m_Normal).y = 0.0;
		(best.m_Normal).z = 0.0;
		UVar11 = UnityEngine_Vector3.downVector;
		if ((Wardraft_Maps_GlassShards_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar5 = Wardraft_Maps_GlassShards.downHits;
		layerMask = Wardraft_Maps_GlassShards.WorldMask;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x1;
		uVar3 = UnityEngine_Physics.RaycastNonAlloc(from,UVar11,pUVar5,maxDrop,layerMask,1);
		if ((int)uVar3 < 1) {
			bVar7 = false;
		}
		else {
			uVar6 = 0;
			bVar7 = false;
			lVar8 = 0x20;
			fVar10 = 3.4028235e+38;
			do {
				if ((Wardraft_Maps_GlassShards_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar5 = Wardraft_Maps_GlassShards.downHits;
				if (pUVar5 == null) {
		LAB_02829f20:
					ThrowNullReferenceException();
				}
				puVar1 = (undefined8 *)((long)pUVar5.m_Items + lVar8 + -0x20);
				UStack_c0.m_Collider = *(int *)(puVar1 + 5);
				UStack_c0._8_8_ = puVar1[1];
				UStack_c0.m_Point._0_8_ = *puVar1;
				UStack_c0.m_Normal._4_8_ = puVar1[2];
				UStack_c0.m_UV.x = (float)puVar1[4];
				UStack_c0.m_UV.y = (float)((ulong)puVar1[4] >> 0x20);
				UStack_c0.m_FaceID = (uint)puVar1[3];
				UStack_c0.m_Distance = (float)((ulong)puVar1[3] >> 0x20);
				pUVar4 = UnityEngine_RaycastHit.get_collider(&UStack_c0);
				bVar2 = Wardraft_Maps_GlassShards.IsMap(pUVar4,mapRoot,method_00);
				if (bVar2) {
					pUVar4 = UnityEngine_RaycastHit.get_collider(&UStack_c0);
					if (pUVar4 == null) goto LAB_02829f20;
					x =  UnityEngine_Component.GetComponent<object>(pUVar4,  Method_UnityEngine_Component_GetComponent<BreakableGlass>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					method_00 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (((!bVar2) && (UVar11 = UnityEngine_RaycastHit.get_normal(&UStack_c0), 0.5 <= UVar11.y)) && (fVar9 = UnityEngine_RaycastHit.get_distance(&UStack_c0), fVar9 < fVar10)) {
						fVar10 = UnityEngine_RaycastHit.get_distance(&UStack_c0);
						bVar7 = true;
						*(undefined8 *)&(best.m_Point).z = UStack_c0._8_8_;
						(best.m_Point).x = UStack_c0.m_Point.x;
						(best.m_Point).y = UStack_c0.m_Point.y;
						best.m_FaceID = UStack_c0.m_FaceID;
						best.m_Distance = UStack_c0.m_Distance;
						(best.m_Normal).y = UStack_c0.m_Normal.y;
						(best.m_Normal).z = UStack_c0.m_Normal.z;
						*(ulong *)&(best.m_UV).y = CONCAT44(UStack_c0.m_Collider,UStack_c0.m_UV.y);
						best.m_Distance = UStack_c0.m_Distance;
						(best.m_UV).x = UStack_c0.m_UV.x;
					}
				}
				uVar6 = uVar6 + 1;
				lVar8 = lVar8 + 0x2c;
			} while (uVar3 != uVar6);
		}
		return bVar7;
	}

	private static bool Supported(Vector3 c, Vector3 n, Quaternion q, Vector2[] lp, Transform mapRoot, Collider own, out float rise)
	{
		undefined8 *puVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		bool bVar5;
		bool bVar6;
		uint uVar7;
		UnityEngine_Collider_o *pUVar8;
		UnityEngine_Object_o *pUVar9;
		MethodInfo *pMVar10;
		long lVar11;
		UnityEngine_RaycastHit_array *pUVar12;
		UnityEngine_Collider_array *pUVar13;
		ulong uVar14;
		uint uVar15;
		float fVar16;
		undefined8 uVar17;
		undefined8 uVar18;
		float fVar19;
		undefined8 uVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o point0;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o point1;
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_RaycastHit_o UStack_d0;

		fVar24 = n.z;
		fVar23 = n.y;
		fVar22 = n.x;
		fVar21 = c.z;
		fVar19 = c.y;
		fVar16 = c.x;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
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
		*rise = 0.0;
		if (lp == null) {
		LAB_0282a5fc:
			ThrowNullReferenceException();
		}
		iVar3 = (int)lp.Length;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = -0x80000000;
		if ((float)(int)((float)iVar3 / 12.0) != INFINITY) {
			iVar2 = (int)((float)iVar3 / 12.0);
		}
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		if (iVar3 < 0) {
			return true;
		}
		uVar15 = 0xffffffff;
		LAB_0282a0f0:
		fVar26 = fVar16;
		fVar25 = fVar19;
		fVar28 = fVar21;
		if (-1 < (int)uVar15) {
			if ((uint)lp.Length <= uVar15) goto LAB_0282a600;
			UVar29.z = 0.0;
			UVar29.x = lp[uVar15].x;
			UVar29.y = lp[uVar15].y;
			UVar29 = UnityEngine_Quaternion.op_Multiply(q,UVar29);
			fVar26 = fVar16 + UVar29.x;
			fVar25 = fVar19 + UVar29.y;
			fVar28 = fVar21 + UVar29.z;
		}
		if ((Wardraft_Maps_GlassShards_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar12 = Wardraft_Maps_GlassShards.downHits;
		iVar4 = Wardraft_Maps_GlassShards.WorldMask;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		origin.x = fVar22 * 0.1 + fVar26;
		origin.y = fVar23 * 0.1 + fVar25;
		origin.z = fVar24 * 0.1 + fVar28;
		pMVar10 = 0x1;
		direction.y = -fVar23;
		direction.x = -fVar22;
		direction.z = -fVar24;
		uVar7 = UnityEngine_Physics.RaycastNonAlloc(origin,direction,pUVar12,0.116,iVar4,1);
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_UV.x = 0.0;
		if ((int)uVar7 < 1) {
			return false;
		}
		uVar14 = 0;
		bVar6 = false;
		fVar26 = 3.4028235e+38;
		uVar17 = UStack_d0.m_Point._0_8_;
		uVar18 = UStack_d0._8_8_;
		uVar20 = UStack_d0.m_Normal._4_8_;
		LAB_0282a1cc:
		UStack_d0.m_Normal._4_8_ = uVar20;
		UStack_d0._8_8_ = uVar18;
		UStack_d0.m_Point._0_8_ = uVar17;
		lVar11 = uVar14 * 0x2c + 0x20;
		do {
			if ((Wardraft_Maps_GlassShards_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar12 = Wardraft_Maps_GlassShards.downHits;
			if (pUVar12 == null) goto LAB_0282a5fc;
			if ((uint)pUVar12.Length <= uVar14) goto LAB_0282a600;
			puVar1 = (undefined8 *)((long)pUVar12.m_Items + lVar11 + -0x20);
			UStack_100.m_Collider = *(int *)(puVar1 + 5);
			UStack_100._8_8_ = puVar1[1];
			UStack_100.m_Point._0_8_ = *puVar1;
			UStack_100.m_Normal._4_8_ = puVar1[2];
			UStack_100.m_UV.x = (float)puVar1[4];
			UStack_100.m_UV.y = (float)((ulong)puVar1[4] >> 0x20);
			UStack_100.m_FaceID = (uint)puVar1[3];
			UStack_100.m_Distance = (float)((ulong)puVar1[3] >> 0x20);
			pUVar8 = UnityEngine_RaycastHit.get_collider(&UStack_100);
			bVar5 = Wardraft_Maps_GlassShards.IsMap(pUVar8,mapRoot,pMVar10);
			if (bVar5) {
				pUVar9 =  UnityEngine_RaycastHit.get_collider(&UStack_100);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pMVar10 = 0x0;
				bVar5 = UnityEngine_Object.op_Equality(pUVar9,own);
				if ((!bVar5) && (fVar25 = UnityEngine_RaycastHit.get_distance(&UStack_100), fVar25 < fVar26)) break;
			}
			uVar14 = uVar14 + 1;
			lVar11 = lVar11 + 0x2c;
			if (uVar7 == uVar14) {
				if (!bVar6) {
					return false;
				}
				goto LAB_0282a2d0;
			}
		} while( true );
		fVar26 = UnityEngine_RaycastHit.get_distance(&UStack_100);
		uVar18._0_4_ = UStack_100.m_Point.z;
		uVar18._4_4_ = UStack_100.m_Normal.x;
		uVar17._0_4_ = UStack_100.m_Point.x;
		uVar17._4_4_ = UStack_100.m_Point.y;
		uVar20._0_4_ = UStack_100.m_Normal.y;
		uVar20._4_4_ = UStack_100.m_Normal.z;
		UStack_d0.m_Collider = UStack_100.m_Collider;
		UStack_d0.m_UV.y = UStack_100.m_UV.y;
		bVar5 = (ulong)uVar7 - 1 == uVar14;
		uVar14 = uVar14 + 1;
		bVar6 = true;
		UStack_d0.m_Point.z = UStack_100.m_Point.z;
		UStack_d0.m_Normal.x = UStack_100.m_Normal.x;
		UStack_d0.m_Point.x = UStack_100.m_Point.x;
		UStack_d0.m_Point.y = UStack_100.m_Point.y;
		UStack_d0.m_FaceID = UStack_100.m_FaceID;
		UStack_d0.m_Normal.y = UStack_100.m_Normal.y;
		UStack_d0.m_Normal.z = UStack_100.m_Normal.z;
		UStack_d0.m_Distance = UStack_100.m_Distance;
		UStack_d0.m_UV.x = UStack_100.m_UV.x;
		if (bVar5) goto LAB_0282a2d0;
		goto LAB_0282a1cc;
		LAB_0282a2d0:
		pUVar8 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
		if (pUVar8 == null) goto LAB_0282a5fc;
		pUVar9 =  UnityEngine_Component.GetComponent<object>(pUVar8,  Method_UnityEngine_Component_GetComponent<BreakableGlass>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (bVar6) {
			return false;
		}
		UVar29 = UnityEngine_RaycastHit.get_normal(&UStack_d0);
		if (fVar24 * UVar29.z + fVar22 * UVar29.x + fVar23 * UVar29.y < 0.9) {
			return false;
		}
		UVar29 = UnityEngine_RaycastHit.get_point(&UStack_d0);
		fVar26 = fVar24 * (UVar29.z - fVar21) + fVar22 * (UVar29.x - fVar16) + fVar23 * (UVar29.y - fVar19);
		if (0.006 < fVar26) {
			return false;
		}
		if (fVar26 < -0.006) {
			return false;
		}
		if (*rise < fVar26) {
			*rise = fVar26;
		}
		iVar4 = iVar2;
		if ((int)uVar15 < 0) {
			iVar4 = 1;
		}
		uVar15 = iVar4 + uVar15;
		if (iVar3 <= (int)uVar15) {
			if (iVar3 < 0) {
				return true;
			}
			uVar15 = 0xffffffff;
			do {
				fVar25 = fVar16;
				fVar28 = fVar19;
				fVar26 = fVar21;
				if (-1 < (int)uVar15) {
					if ((uint)lp.Length <= uVar15) {
		LAB_0282a600:
						ThrowIndexOutOfRangeException();
					}
					point.z = 0.0;
					point.x = lp[uVar15].x;
					point.y = lp[uVar15].y;
					UVar29 = UnityEngine_Quaternion.op_Multiply(q,point);
					fVar25 = fVar16 + UVar29.x;
					fVar28 = fVar19 + UVar29.y;
					fVar26 = fVar21 + UVar29.z;
				}
				fVar27 = *rise;
				if ((Wardraft_Maps_GlassShards_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar13 = Wardraft_Maps_GlassShards.overlapHits;
				iVar4 = Wardraft_Maps_GlassShards.WorldMask;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar10 = 0x1;
				fVar27 = fVar27 + 0.009;
				point0.x = fVar25 + fVar22 * fVar27;
				point0.y = fVar28 + fVar23 * fVar27;
				point0.z = fVar26 + fVar24 * fVar27;
				point1.z = fVar24 * 0.05 + point0.z;
				point1.x = fVar22 * 0.05 + point0.x;
				point1.y = fVar23 * 0.05 + point0.y;
				uVar7 = UnityEngine_Physics.OverlapCapsuleNonAlloc(point0,point1,0.004,pUVar13,iVar4,1);
				if (0 < (int)uVar7) {
					uVar14 = 0;
					do {
						if ((Wardraft_Maps_GlassShards_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar13 = Wardraft_Maps_GlassShards.overlapHits;
						if (pUVar13 == null) goto LAB_0282a5fc;
						if ((uint)pUVar13.Length <= uVar14) goto LAB_0282a600;
						bVar6 = Wardraft_Maps_GlassShards.IsMap(pUVar13[uVar14],mapRoot,pMVar10);
						if (bVar6) {
							if ((Wardraft_Maps_GlassShards_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar13 = Wardraft_Maps_GlassShards.overlapHits;
							if (pUVar13 == null) goto LAB_0282a5fc;
							if ((uint)pUVar13.Length <= uVar14) goto LAB_0282a600;
							pUVar9 = pUVar13[uVar14];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar10 = 0x0;
							bVar6 = UnityEngine_Object.op_Inequality(pUVar9,own);
							if (bVar6) {
								return false;
							}
						}
						uVar14 = uVar14 + 1;
					} while (uVar7 != uVar14);
				}
				iVar4 = iVar2;
				if ((int)uVar15 < 0) {
					iVar4 = 1;
				}
				uVar15 = iVar4 + uVar15;
				if (iVar3 <= (int)uVar15) {
					return true;
				}
			} while( true );
		}
		goto LAB_0282a0f0;
	}

	private static Vector2[] Jag(ShardDef d, Random rnd)
	{
		ulong uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_Vector2__o *this;
		long lVar4;
		int iVar5;
		ulong uVar6;
		UnityEngine_Vector2_array *pUVar7;
		ulong uVar8;
		int iVar9;
		uint uVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector2_o UVar14;
		float fVar16;
		double dVar15;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector2_o UVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector2_o UVar25;
		float fVar26;

		if ((d != null) && (pUVar7 = d.poly, pUVar7 != null)) {
			this =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
			System_Collections_Generic_List<Vector2>.ctor(this,(int)pUVar7.Length * 3, Method_System_Collections_Generic_List<Vector2>__ctor__);
			pUVar7 = d.poly;
			if (pUVar7 != null) {
				if ((int)pUVar7.Length < 1) {
					if (this != null) {
		LAB_02829c24:
						pMVar3 = Method_System_Collections_Generic_List<Vector2>_ToArray__;
						iVar5 = this._size;
						if (iVar5 == 0) {
							lVar4 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<Vector2>_ToArray__ + 0x20) + 0xc0) + 0x10);
							if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
								lVar4 = func_0x025e34b4();
							}
							if (*(int *)(lVar4 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar4 = *(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x10);
							if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
								lVar4 = func_0x025e34b4();
							}
							pUVar7 = **(undefined8 **)(lVar4 + 0xb8);
						}
						else {
							lVar4 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<Vector2>_ToArray__ + 0x20) + 0xc0) + 0x18);
							if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
								lVar4 = func_0x025e34b4();
							}
							pUVar7 = func_0x02600adc(lVar4,iVar5);
							System_Array.Copy(this._items,0,pUVar7,0, this._size);
						}
						return pUVar7;
					}
				}
				else {
					uVar8 = pUVar7.Length & 0xffffffff;
					uVar6 = 0;
					do {
						pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
						uVar2 = (uint)pUVar7.Length;
						if (uVar2 <= uVar6) {
		LAB_02829c68:
							ThrowIndexOutOfRangeException();
						}
						uVar1 = uVar6 + 1;
						uVar10 = 0;
						if (uVar1 != uVar8) {
							uVar10 = (uint)uVar1;
						}
						if (uVar2 <= uVar10) goto LAB_02829c68;
						if (this == null) break;
						UVar22 = d.centroid;
						UVar14 = pUVar7[uVar6];
						UVar25 = pUVar7[(int)uVar10];
						pUVar7 = this._items;
						this._version = this._version + 1;
						if (pUVar7 == null) break;
						uVar2 = this._size;
						fVar11 = UVar22.x;
						fVar23 = UVar14.x - fVar11;
						fVar16 = UVar22.y;
						fVar24 = UVar14.y - fVar16;
						UVar14.x = fVar23 * 0.96;
						UVar14.y = fVar24 * 0.96;
						if (uVar2 < (uint)pUVar7.Length) {
							this._size = uVar2 + 1;
							pUVar7[(int)uVar2] = UVar14;
						}
						else {
							UVar22.y = UVar14.y;
							UVar22.x = UVar14.x;
							System_Collections_Generic_List<Vector2>.AddWithResize(this,UVar22, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar11 = (UVar25.x - fVar11) - fVar23;
						fVar16 = (UVar25.y - fVar16) - fVar24;
						fVar21 = SQRT(fVar11 * fVar11 + fVar16 * fVar16);
						if (0.03 <= fVar21) {
							fVar17 = 3.0;
							if (fVar21 <= 0.18) {
								fVar17 = 2.0;
							}
							if (rnd == null) break;
							iVar5 = 3;
							if (fVar21 <= 0.18) {
								iVar5 = 2;
							}
							iVar9 = 1;
							do {
								dVar15 = (double)(*(rnd.klass.vtable)._8_NextDouble.methodPtr) (rnd,(rnd.klass.vtable)._8_NextDouble.method);
								fVar26 = (float)iVar9 / fVar17 + ((float)dVar15 + -0.5) * 0.18;
								dVar15 = (double)(*(rnd.klass.vtable)._8_NextDouble.methodPtr) (rnd,(rnd.klass.vtable)._8_NextDouble.method);
								pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
								if (fVar26 < 0.0) {
									fVar26 = 0.0;
								}
								fVar12 = fVar21 * ((float)dVar15 + -0.6) * 0.22;
								this._version = this._version + 1;
								fVar18 = fVar23 + fVar11 * fVar26;
								fVar19 = fVar24 + fVar16 * fVar26;
								fVar20 = fVar18 + (fVar16 / fVar21) * fVar12;
								fVar13 = fVar19 + (-fVar11 / fVar21) * fVar12;
								pUVar7 = this._items;
								fVar12 = fVar18 * 0.6;
								fVar26 = fVar19 * 0.6;
								if ((fVar18 * fVar18 + fVar19 * fVar19) * 0.2 <= fVar20 * fVar18 + fVar13 * fVar19) {
									fVar12 = fVar20;
									fVar26 = fVar13;
								}
								if (pUVar7 == null) goto LAB_02829c64;
								uVar2 = this._size;
								UVar25.x = fVar12 * 0.96;
								UVar25.y = fVar26 * 0.96;
								if (uVar2 < (uint)pUVar7.Length) {
									this._size = uVar2 + 1;
									pUVar7[(int)uVar2].x = UVar25.x;
									pUVar7[(int)uVar2].y = UVar25.y;
								}
								else {
									System_Collections_Generic_List<Vector2>.AddWithResize(this,UVar25, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								}
								iVar9 = iVar9 + 1;
							} while (iVar5 != iVar9);
						}
						if (uVar1 == uVar8) goto LAB_02829c24;
						pUVar7 = d.poly;
						uVar6 = uVar1;
					} while (pUVar7 != null);
				}
			}
		}
		LAB_02829c64:
		ThrowNullReferenceException();
	}

	public int Admit(int freeSlots)
	{
		uint uVar1;
		int iVar2;
		ulong uVar3;
		int iVar4;
		int iVar5;
		Wardraft_Maps_GlassShards_Piece_array *pWVar6;
		float *pfVar7;

		pWVar6 = this.pieces;
		this._Falling_k__BackingField = 0;
		this.waiting = 0;
		uVar1 = (uint)pWVar6.Length;
		if ((long)((ulong)uVar1 << 0x20) < 1) {
			iVar2 = 0;
		}
		else {
			iVar2 = 0;
			uVar3 = 0;
			iVar4 = 0;
			iVar5 = 0;
			pfVar7 = &pWVar6[0].t;
			do {
				if ((*(bool *)(pfVar7 + 3) != false) && (*(bool *)((long)pfVar7 + 0xd) == false)) {
					if (*pfVar7 < 0.0) {
						if (freeSlots <= iVar2) {
							iVar5 = iVar5 + 1;
							this.waiting = iVar5;
							goto LAB_0282af0c;
						}
						iVar2 = iVar2 + 1;
						*pfVar7 = 0.0;
					}
					iVar4 = iVar4 + 1;
					this._Falling_k__BackingField = iVar4;
				}
		LAB_0282af0c:
				uVar3 = uVar3 + 1;
				pfVar7 = pfVar7 + 0x28;
			} while ((long)uVar3 < (long)(int)uVar1);
		}
		return iVar2;
	}

	public void QueueAll()
	{
		uint uVar1;
		ulong uVar2;
		int iVar3;
		Wardraft_Maps_GlassShards_Piece_array *pWVar4;
		bool *pbVar5;

		pWVar4 = this.pieces;
		this.waiting = 0;
		this._Falling_k__BackingField = 0;
		uVar1 = (uint)pWVar4.Length;
		if (0 < (long)((ulong)uVar1 << 0x20)) {
			uVar2 = 0;
			iVar3 = 0;
			pbVar5 = &pWVar4[0].done;
			do {
				if ((pbVar5[-1] != false) && (*pbVar5 == false)) {
					iVar3 = iVar3 + 1;
					*(float *)(pbVar5 + -0xd) = -1.0;
					this.waiting = iVar3;
				}
				uVar2 = uVar2 + 1;
				pbVar5 = pbVar5 + 0xa0;
			} while ((long)uVar2 < (long)(int)uVar1);
		}
		return;
	}

	public bool Tick(float dt)
	{
		float dt_00;
		bool bVar1;
		Wardraft_Maps_GlassSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		uint uVar3;
		float fVar4;

		if ((this._Falling_k__BackingField == 0) && (this.waiting == 0)) {
			return false;
		}
		pWVar2 = Wardraft_Maps_GlassSettings.Get(this);
		if (pWVar2 != null) {
			dt_00 = pWVar2.simStep;
			if (pWVar2.simStep <= 0.005) {
				dt_00 = 0.005;
			}
			fVar4 = this.acc + dt;
			this.acc = fVar4;
			method_00 = extraout_x1;
			if (dt_00 <= fVar4) {
				uVar3 = 0xffffffff;
				do {
					if (uVar3 == 3) goto LAB_0282afc0;
					Wardraft_Maps_GlassShards.Step(this,dt_00,method_00);
					uVar3 = uVar3 + 1;
					fVar4 = this.acc - dt_00;
					this.acc = fVar4;
					method_00 = extraout_x1_00;
				} while (dt_00 <= fVar4);
				if (2 < uVar3) {
		LAB_0282afc0:
					fVar4 = 0.0;
					this.acc = 0.0;
				}
			}
			if ((this._Falling_k__BackingField == 0) && (this.waiting == 0)) {
				fVar4 = 1.0;
				bVar1 = true;
			}
			else {
				fVar4 = fVar4 / dt_00;
				bVar1 = false;
				if (fVar4 < 0.0) {
					fVar4 = 0.0;
				}
				else if (1.0 < fVar4) {
					fVar4 = 1.0;
				}
			}
			Wardraft_Maps_GlassShards.WriteVertices(this,fVar4,method_00);
			if (this.mesh != null) {
				UnityEngine_Mesh.set_vertices(this.mesh,this.verts);
				if (this.mesh != null) {
					UnityEngine_Mesh.set_normals(this.mesh,this.normals);
					if (bVar1) {
						if (this.mesh == null) goto LAB_0282b064;
						UnityEngine_Mesh.RecalculateBounds(this.mesh);
					}
					return true;
				}
			}
		}
		LAB_0282b064:
		ThrowNullReferenceException();
	}

	public void SettleNow()
	{
		uint uVar1;
		undefined4 uVar2;
		UnityEngine_Object_o *__this_00;
		undefined8 *puVar3;
		System_String_o *pSVar4;
		ulong uVar5;
		long lVar6;
		int *piVar7;
		Wardraft_Maps_GlassShards_Piece_array *pWVar8;
		undefined8 uVar9;
		undefined8 uVar10;
		UnityEngine_ILogger_o *pUVar11;
		undefined8 uVar12;
		undefined8 uVar13;

		pWVar8 = this.pieces;
		if (pWVar8 != null) {
			uVar5 = 0;
			lVar6 = 0;
			do {
				uVar1 = (uint)pWVar8.Length;
				if ((long)(int)uVar1 <= (long)uVar5) {
					this._Falling_k__BackingField = 0;
					this.waiting = 0;
					Wardraft_Maps_GlassShards.WriteVertices(this,1.0,method);
					if (this.mesh != null) {
						UnityEngine_Mesh.set_vertices(this.mesh,this.verts);
						if (this.mesh != null) {
							UnityEngine_Mesh.set_normals(this.mesh,this.normals);
							__this_00 = this.mesh;
							if (__this_00 != null) {
								if (pcRam0000000005e1a6f0 == (code *)0x0) {
									pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
								}
								uVar5 = (*pcRam0000000005e1a6f0)(__this_00);
								if ((uVar5 & 1) != 0) {
									if (pcRam0000000005e1a718 == (code *)0x0) {
										pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
									}
									(*pcRam0000000005e1a718)(__this_00,0);
									return;
								}
								pSVar4 = UnityEngine_Object.get_name(__this_00);
								pSVar4 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar4);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar11 = UnityEngine_Debug.s_Logger;
								lVar6 = *(long *)pUVar11;
								uVar5 = (ulong)*(ushort *)(lVar6 + 0x12e);
								if (uVar5 == 0) goto LAB_05439280;
								piVar7 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
								goto LAB_05439268;
							}
						}
					}
					break;
				}
				uVar9 = *(undefined8 *)((long)&pWVar8[0].land.x + lVar6);
				uVar5 = uVar5 + 1;
				*(undefined4 *)((long)&pWVar8[0].prevP.z + lVar6) = *(undefined4 *)((long)&pWVar8[0].land.z + lVar6);
				uVar2 = *(undefined4 *)((long)&pWVar8[0].land.z + lVar6);
				uVar10 = *(undefined8 *)((long)&pWVar8[0].land.x + lVar6);
				uVar13 = *(undefined8 *)((long)&pWVar8[0].qLand.z + lVar6);
				uVar12 = *(undefined8 *)((long)&pWVar8[0].qLand.x + lVar6);
				*(undefined8 *)((long)&pWVar8[0].prevP.x + lVar6) = uVar9;
				*(undefined4 *)((long)&pWVar8[0].p.z + lVar6) = uVar2;
				*(undefined8 *)((long)&pWVar8[0].p.x + lVar6) = uVar10;
				uVar10 = *(undefined8 *)((long)&pWVar8[0].qLand.z + lVar6);
				uVar9 = *(undefined8 *)((long)&pWVar8[0].qLand.x + lVar6);
				(&pWVar8[0].done)[lVar6] = true;
				*(undefined8 *)((long)&pWVar8[0].q.z + lVar6) = uVar10;
				*(undefined8 *)((long)&pWVar8[0].q.x + lVar6) = uVar9;
				*(undefined8 *)((long)&pWVar8[0].prevQ.z + lVar6) = uVar13;
				*(undefined8 *)((long)&pWVar8[0].prevQ.x + lVar6) = uVar12;
				pWVar8 = this.pieces;
				lVar6 = lVar6 + 0xa0;
			} while (pWVar8 != null);
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar5 = uVar5 - 1;
			piVar7 = piVar7 + 4;
			if (uVar5 == 0) break;
		LAB_05439268:
			if (*(UnityEngine_ILogger_c **)(piVar7 + -2) == UnityEngine_ILogger_TypeInfo) {
				puVar3 = (undefined8 *)(lVar6 + (long)(*piVar7 + 3) * 0x10 + 0x138);
				goto LAB_054392a0;
			}
		}
		LAB_05439280:
		puVar3 = (undefined8 *)func_0x025e35b8(pUVar11,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
		(*(code *)*puVar3)(pUVar11,0,pSVar4,puVar3[1]);
		return;
	}

	private void Step(float dt)
	{
		UnityEngine_Vector3_o *pUVar1;
		undefined1 *puVar2;
		uint uVar3;
		bool bVar4;
		MethodInfo *extraout_x1;
		Wardraft_Maps_GlassShards_Piece_array *pWVar5;
		undefined8 uVar6;
		undefined8 *puVar7;
		undefined8 *puVar8;
		int iVar9;
		ulong uVar10;
		long lVar11;
		float fVar12;
		ulong uVar13;
		float fVar14;
		undefined8 in_d2;
		undefined4 uVar17;
		undefined8 uVar16;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Quaternion_o UVar26;
		float fVar15;
		float fVar18;

		uVar17 = (undefined4)((ulong)in_d2 >> 0x20);
		this._StepsRun_k__BackingField = this._StepsRun_k__BackingField + 1;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		UVar25 = UnityEngine_Physics.get_gravity();
		uVar16 = CONCAT44(uVar17,UVar25.z);
		fVar14 = UVar25.y;
		uVar13 = (ulong)(uint)UVar25.x;
		pWVar5 = this.pieces;
		if (pWVar5 != null) {
			uVar13 = 0x3f000000;
			uVar10 = 0;
			iVar9 = 0;
			pUVar1 = &this.FirstLanding;
			lVar11 = 0xb1;
			fVar23 = fVar14 * 0.5;
			do {
				uVar3 = (uint)pWVar5.Length;
				if ((long)(int)uVar3 <= (long)uVar10) {
					this._Falling_k__BackingField = iVar9;
					return;
				}
				if (uVar3 <= uVar10) {
					ThrowIndexOutOfRangeException(uVar13,fVar14,uVar16);
				}
				if ((*(char *)((long)pWVar5.m_Items + lVar11 + -0x21) != '\0') && (*(char *)((long)pWVar5.m_Items + lVar11 + -0x20) == '\0')) {
					fVar12 = *(float *)((long)pWVar5.m_Items + lVar11 + -0x2d);
					uVar13 = (ulong)(uint)fVar12;
					if (0.0 <= fVar12) {
						puVar7 = (undefined8 *)((long)pWVar5 + lVar11 + -0x79);
						puVar8 = (undefined8 *)((long)pWVar5 + lVar11 + -0x6d);
						*puVar8 = *puVar7;
						fVar14 = *(float *)((long)pWVar5.m_Items + lVar11 + -0x31);
						uVar6 = *(undefined8 *)((long)pWVar5.m_Items + lVar11 + -0x59);
						uVar16 = *(undefined8 *)((long)pWVar5.m_Items + lVar11 + -0x61);
						*(undefined4 *)((long)pWVar5 + lVar11 + -0x65) = *(undefined4 *)((long)pWVar5 + lVar11 + -0x71);
						*(undefined8 *)((long)pWVar5.m_Items + lVar11 + -0x49) = uVar6;
						*(undefined8 *)((long)pWVar5.m_Items + lVar11 + -0x51) = uVar16;
						if (fVar14 <= 0.0) {
							fVar12 = fVar12 + dt;
							*(float *)((long)pWVar5.m_Items + lVar11 + -0x2d) = fVar12;
							puVar2 = (undefined1 *)((long)pWVar5.m_Items + lVar11 + -0x20);
							fVar14 = *(float *)(puVar2 + -9);
							fVar24 = fVar12 / fVar14;
							if (1.0 <= fVar24) {
								uVar6 = *(undefined8 *)(puVar2 + -0x85);
								*(undefined4 *)((long)pWVar5 + lVar11 + -0x65) = *(undefined4 *)(puVar2 + -0x7d);
								*puVar8 = uVar6;
								uVar6 = *(undefined8 *)(puVar2 + -0x85);
								*(undefined4 *)((long)pWVar5 + lVar11 + -0x71) = *(undefined4 *)(puVar2 + -0x7d);
								*puVar7 = uVar6;
								uVar6 = *(undefined8 *)(puVar2 + -0x51);
								*(undefined8 *)((long)pWVar5.m_Items + lVar11 + -0x49) = *(undefined8 *)(puVar2 + -0x49);
								*(undefined8 *)((long)pWVar5.m_Items + lVar11 + -0x51) = uVar6;
								uVar13 = *(ulong *)(puVar2 + -0x51);
								*(undefined8 *)((long)pWVar5.m_Items + lVar11 + -0x59) = *(undefined8 *)(puVar2 + -0x49);
								*(ulong *)((long)pWVar5.m_Items + lVar11 + -0x61) = uVar13;
								*puVar2 = 1;
								if (0x7f800000 < (uint)ABS(pUVar1.x)) {
									uVar6 = *puVar7;
									(this.FirstLanding).z = *(float *)((long)pWVar5 + lVar11 + -0x71);
									pUVar1.x = (float)(int)uVar6;
									pUVar1.y = (float)(int)((ulong)uVar6 >> 0x20);
								}
								goto LAB_0282b328;
							}
							fVar14 = fVar24;
							if (1.0 < fVar24) {
								fVar14 = 1.0;
							}
							if (fVar24 < 0.0) {
								fVar14 = 0.0;
							}
							*(float *)(puVar2 + -0x75) = *(float *)(puVar2 + -0x8d) + fVar12 * *(float *)(puVar2 + -5) + fVar12 * fVar23 * fVar12;
							*(float *)(puVar2 + -0x79) = *(float *)(puVar2 + -0x91) + fVar14 * (*(float *)(puVar2 + -0x85) - *(float *)(puVar2 + -0x91));
							*(float *)(puVar2 + -0x71) = *(float *)(puVar2 + -0x89) + fVar14 * (*(float *)(puVar2 + -0x7d) - *(float *)(puVar2 + -0x89));
							UVar26 = UnityEngine_Quaternion.AngleAxis(fVar24 * *(float *)(puVar2 + -0x15) * 360.0, *(puVar2 + -0x21));
							fVar18 = UVar26.w;
							fVar15 = UVar26.z;
							fVar12 = UVar26.y;
							fVar14 = UVar26.x;
							fVar19 = *(float *)(puVar2 + -0x61);
							fVar20 = *(float *)(puVar2 + -0x55);
							fVar21 = *(float *)(puVar2 + -0x59);
							fVar22 = *(float *)(puVar2 + -0x5d);
							fVar24 = (fVar24 + -0.6) / 0.39999998;
							bVar4 = fVar24 < 0.0;
							if (1.0 < fVar24) {
								fVar24 = 1.0;
							}
							if (bVar4) {
								fVar24 = 0.0;
							}
							if (fVar24 <= 0.0) {
								fVar24 = 0.0;
							}
							UVar26.x = (fVar12 * fVar21 + fVar18 * fVar19 + fVar14 * fVar20) - fVar15 * fVar22;
							UVar26.w = ((fVar18 * fVar20 - fVar14 * fVar19) - fVar12 * fVar22) - fVar15 * fVar21;
							UVar26.z = (fVar14 * fVar22 + fVar18 * fVar21 + fVar15 * fVar20) - fVar12 * fVar19;
							fVar24 = fVar24 * fVar24 * 3.0 - fVar24 * fVar24 * (fVar24 + fVar24);
							UVar26.y = (fVar15 * fVar19 + fVar18 * fVar22 + fVar12 * fVar20) - fVar14 * fVar21;
							uVar17 = 0;
							UVar26 = UnityEngine_Quaternion.Slerp(UVar26,*(puVar2 + -0x51), fVar24 + (1.0 - fVar24) * 0.0);
							uVar16 = CONCAT44(uVar17,UVar26.z);
							fVar14 = UVar26.y;
							fVar12 = UVar26.x;
							*(float *)(puVar2 + -0x41) = fVar12;
							*(float *)(puVar2 + -0x3d) = fVar14;
							*(float *)(puVar2 + -0x39) = UVar26.z;
							*(float *)(puVar2 + -0x35) = UVar26.w;
						}
						else {
							fVar12 = fVar14 - dt;
							*(float *)((long)pWVar5.m_Items + lVar11 + -0x31) = fVar12;
						}
						uVar13 = (ulong)(uint)fVar12;
						iVar9 = iVar9 + 1;
					}
				}
		LAB_0282b328:
				pWVar5 = this.pieces;
				uVar10 = uVar10 + 1;
				lVar11 = lVar11 + 0xa0;
			} while (pWVar5 != null);
		}
		ThrowNullReferenceException(uVar13);
	}

	private void FinishBounds()
	{
		UnityEngine_Object_o *__this_00;
		undefined8 *puVar1;
		ulong uVar2;
		System_String_o *pSVar3;
		long lVar4;
		int *piVar5;
		UnityEngine_ILogger_o *pUVar6;

		__this_00 = this.mesh;
		if (pcRam0000000005e1a6f0 == (code *)0x0) {
			pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
		}
		uVar2 = (*pcRam0000000005e1a6f0)(__this_00);
		if ((uVar2 & 1) != 0) {
			if (pcRam0000000005e1a718 == (code *)0x0) {
				pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
			}
			(*pcRam0000000005e1a718)(__this_00,0);
			return;
		}
		pSVar3 = UnityEngine_Object.get_name(__this_00);
		pSVar3 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar3);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar6 = UnityEngine_Debug.s_Logger;
		lVar4 = *(long *)pUVar6;
		uVar2 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar2 != 0) {
			piVar5 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar5 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar1 = (undefined8 *)(lVar4 + (long)(*piVar5 + 3) * 0x10 + 0x138);
					goto LAB_054392a0;
				}
				uVar2 = uVar2 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar2 != 0);
		}
		puVar1 = (undefined8 *)func_0x025e35b8(pUVar6,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
		(*(code *)*puVar1)(pUVar6,0,pSVar3,puVar1[1]);
		return;
	}

	private void WriteVertices(float alpha)
	{
		UnityEngine_Quaternion_o *pUVar1;
		int iVar2;
		ulong uVar3;
		uint uVar4;
		int iVar5;
		uint uVar6;
		Wardraft_Maps_GlassShards_Piece_array *pWVar7;
		UnityEngine_Vector2_array_array *pUVar8;
		UnityEngine_Vector3_array *pUVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		uint uVar11;
		long lVar12;
		uint uVar13;
		uint uVar14;
		long lVar15;
		ulong uVar16;
		int iVar17;
		ulong uVar18;
		UnityEngine_Vector2_array *pUVar19;
		ulong uVar20;
		float *pfVar21;
		float *pfVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		UnityEngine_Vector3_o UVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Quaternion_o UVar48;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Quaternion_o rotation_01;
		UnityEngine_Vector3_o point;
		undefined8 uStack_d0;
		float fStack_b8;
		float fStack_a8;

		pWVar7 = this.pieces;
		if (pWVar7 != null) {
			uVar16 = 0;
			do {
				uVar4 = (uint)pWVar7.Length;
				if ((long)(int)uVar4 <= (long)uVar16) {
					return;
				}
				if (uVar4 <= uVar16) goto LAB_0282ad2c;
				uStack_d0._0_4_ = pWVar7[uVar16].p.x;
				uStack_d0._4_4_ = pWVar7[uVar16].p.y;
				uVar6 = pWVar7[uVar16].v0;
				lVar15 = (long)(int)uVar6;
				uVar4 = pWVar7[uVar16].c0;
				fStack_b8 = pWVar7[uVar16].p.z;
				if ((pWVar7[uVar16].hidden & 1U) == 0) {
					pUVar1 = &pWVar7[uVar16].q;
					fVar40 = pUVar1.x;
					fVar42 = pWVar7[uVar16].q.y;
					fStack_a8 = pWVar7[uVar16].q.z;
					fVar44 = pWVar7[uVar16].q.w;
					if (alpha < 1.0) {
						uVar33 = pWVar7[uVar16].prevP.x;
						uVar34 = pWVar7[uVar16].prevP.y;
						fVar40 = pWVar7[uVar16].prevP.z;
						uStack_d0 = CONCAT44((float)uVar34 + ((float)uStack_d0._4_4_ - (float)uVar34) * alpha, (float)uVar33 + ((float)(undefined4)uStack_d0 - (float)uVar33) * alpha);
						fStack_b8 = fVar40 + (fStack_b8 - fVar40) * alpha;
						UVar48 = UnityEngine_Quaternion.SlerpUnclamped(pWVar7[uVar16].prevQ,*pUVar1,alpha);
						fVar44 = UVar48.w;
						fStack_a8 = UVar48.z;
						fVar42 = UVar48.y;
						fVar40 = UVar48.x;
					}
					pUVar8 = this.local;
					if (pUVar8 == null) break;
					if ((uint)pUVar8.Length <= uVar16) {
		LAB_0282ad2c:
						ThrowIndexOutOfRangeException();
					}
					pUVar19 = pUVar8[uVar16];
					if (pUVar19 == null) break;
					uVar18 = pUVar19.Length;
					UVar48.y = fVar42;
					UVar48.x = fVar40;
					UVar48.w = fVar44;
					UVar48.z = fStack_a8;
					UVar46 = UnityEngine_Quaternion.op_Multiply(UVar48,UnityEngine_Vector3.forwardVector);
					fVar30 = UVar46.z;
					fVar27 = UVar46.y;
					fVar23 = UVar46.x;
					pUVar9 = this.verts;
					if (pUVar9 == null) break;
					if ((uint)pUVar9.Length <= uVar6) goto LAB_0282ad2c;
					fVar38 = fVar23 * 0.002;
					fVar37 = fVar27 * 0.002;
					fVar28 = fVar30 * 0.002;
					fVar26 = (float)((ulong)uStack_d0 >> 0x20);
					fVar24 = (float)uStack_d0;
					pUVar9[lVar15].x = fVar24 - fVar38;
					pUVar9[lVar15].y = fVar26 - fVar37;
					pUVar9[lVar15].z = fStack_b8 - fVar28;
					pUVar9 = this.normals;
					if (pUVar9 == null) break;
					if ((uint)pUVar9.Length <= uVar6) goto LAB_0282ad2c;
					iVar17 = (int)uVar18;
					pUVar9[lVar15].x = -fVar23;
					pUVar9[lVar15].y = -fVar27;
					pUVar9[lVar15].z = -fVar30;
					if (0 < iVar17) {
						pfVar22 = &pUVar19[0].y;
						uVar20 = 0;
						uVar18 = uVar18 & 0xffffffff;
						lVar15 = (ulong)uVar4 << 0x20;
						pfVar21 = pfVar22;
						do {
							if ((uint)pUVar19.Length <= uVar20) goto LAB_0282ad2c;
							UVar46.x = ((pfVar21 + -1)).x;
							UVar46.y = *pfVar21;
							pUVar9 = this.verts;
							rotation.y = fVar42;
							rotation.x = fVar40;
							rotation.w = fVar44;
							rotation.z = fStack_a8;
							UVar46.z = 0.0;
							UVar46 = UnityEngine_Quaternion.op_Multiply(rotation,UVar46);
							if (pUVar9 == null) goto LAB_0282acf8;
							uVar3 = uVar4 + uVar20;
							if ((uint)pUVar9.Length <= uVar3) goto LAB_0282ad2c;
							lVar12 = lVar15 >> 0x20;
							pUVar9[lVar12].x = (fVar24 - fVar38) + UVar46.x;
							pUVar9[lVar12].y = (fVar26 - fVar37) + UVar46.y;
							pUVar9[lVar12].z = (fStack_b8 - fVar28) + UVar46.z;
							pUVar9 = this.normals;
							if (pUVar9 == null) goto LAB_0282acf8;
							if ((uint)pUVar9.Length <= uVar3) goto LAB_0282ad2c;
							uVar20 = uVar20 + 1;
							pUVar9[lVar12].x = -fVar23;
							pUVar9[lVar12].y = -fVar27;
							pUVar9[lVar12].z = -fVar30;
							pfVar21 = pfVar21 + 2;
							lVar15 = lVar15 + 0x100000000;
						} while (uVar18 != uVar20);
						if (0 < iVar17) {
							iVar2 = uVar4 + iVar17;
							lVar12 = uVar18 * 4;
							lVar15 = 0;
							uVar18 = 0;
							do {
								if ((uint)pUVar19.Length <= uVar18) goto LAB_0282ad2c;
								UVar47.x = ((pfVar22 + -1)).x;
								UVar47.y = *pfVar22;
								rotation_00.y = fVar42;
								rotation_00.x = fVar40;
								rotation_00.w = fVar44;
								rotation_00.z = fStack_a8;
								UVar47.z = 0.0;
								UVar46 = UnityEngine_Quaternion.op_Multiply(rotation_00,UVar47);
								uVar18 = uVar18 + 1;
								uVar6 = 0;
								if (lVar12 + -4 != lVar15) {
									uVar6 = (uint)uVar18;
								}
								if ((uint)pUVar19.Length <= uVar6) goto LAB_0282ad2c;
								rotation_01.y = fVar42;
								rotation_01.x = fVar40;
								rotation_01.w = fVar44;
								rotation_01.z = fStack_a8;
								point.z = 0.0;
								point.x = pUVar19[(int)uVar6].x;
								point.y = pUVar19[(int)uVar6].y;
								UVar47 = UnityEngine_Quaternion.op_Multiply(rotation_01,point);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar45 = fVar26 + UVar46.y;
								fVar41 = fStack_b8 + UVar46.z;
								fVar43 = fVar26 + UVar47.y;
								fVar36 = fStack_b8 + UVar47.z;
								fVar39 = fVar24 + UVar46.x;
								fVar35 = fVar24 + UVar47.x;
								fVar25 = fVar30 * (fVar43 - fVar45) - fVar27 * (fVar36 - fVar41);
								fVar29 = fVar23 * (fVar36 - fVar41) - fVar30 * (fVar35 - fVar39);
								fVar31 = fVar27 * (fVar35 - fVar39) - fVar23 * (fVar43 - fVar45);
								fVar32 = SQRT(fVar31 * fVar31 + fVar25 * fVar25 + fVar29 * fVar29);
								if (fVar32 <= 1e-05) {
									pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar25 = (pUVar10.zeroVector).x;
									fVar29 = (pUVar10.zeroVector).y;
									fVar31 = (pUVar10.zeroVector).z;
								}
								else {
									fVar25 = fVar25 / fVar32;
									fVar29 = fVar29 / fVar32;
									fVar31 = fVar31 / fVar32;
								}
								pUVar9 = this.verts;
								if (pUVar9 == null) goto LAB_0282acf8;
								iVar5 = (int)lVar15;
								uVar6 = iVar2 + iVar5;
								if ((uint)pUVar9.Length <= uVar6) goto LAB_0282ad2c;
								pUVar9[(int)uVar6].x = fVar39 - fVar38;
								pUVar9[(int)uVar6].y = fVar45 - fVar37;
								pUVar9[(int)uVar6].z = fVar41 - fVar28;
								pUVar9 = this.verts;
								if (pUVar9 == null) goto LAB_0282acf8;
								uVar11 = iVar2 + iVar5 + 1;
								if ((uint)pUVar9.Length <= uVar11) goto LAB_0282ad2c;
								pUVar9[(int)uVar11].x = fVar35 - fVar38;
								pUVar9[(int)uVar11].y = fVar43 - fVar37;
								pUVar9[(int)uVar11].z = fVar36 - fVar28;
								pUVar9 = this.verts;
								if (pUVar9 == null) goto LAB_0282acf8;
								uVar13 = iVar2 + iVar5 + 2;
								if ((uint)pUVar9.Length <= uVar13) goto LAB_0282ad2c;
								pUVar9[(int)uVar13].x = fVar38 + fVar35;
								pUVar9[(int)uVar13].y = fVar37 + fVar43;
								pUVar9[(int)uVar13].z = fVar28 + fVar36;
								pUVar9 = this.verts;
								if (pUVar9 == null) goto LAB_0282acf8;
								uVar14 = iVar2 + iVar5 + 3;
								if ((uint)pUVar9.Length <= uVar14) goto LAB_0282ad2c;
								pUVar9[(int)uVar14].x = fVar38 + fVar39;
								pUVar9[(int)uVar14].y = fVar37 + fVar45;
								pUVar9[(int)uVar14].z = fVar28 + fVar41;
								pUVar9 = this.normals;
								if (pUVar9 == null) goto LAB_0282acf8;
								if ((uint)pUVar9.Length <= uVar14) goto LAB_0282ad2c;
								pUVar9[(int)uVar14].x = fVar25;
								pUVar9[(int)uVar14].y = fVar29;
								pUVar9[(int)uVar14].z = fVar31;
								if ((uint)pUVar9.Length <= uVar13) goto LAB_0282ad2c;
								pUVar9[(int)uVar13].x = fVar25;
								pUVar9[(int)uVar13].y = fVar29;
								pUVar9[(int)uVar13].z = fVar31;
								if ((uint)pUVar9.Length <= uVar11) goto LAB_0282ad2c;
								pUVar9[(int)uVar11].x = fVar25;
								pUVar9[(int)uVar11].y = fVar29;
								pUVar9[(int)uVar11].z = fVar31;
								lVar15 = lVar15 + 4;
								if ((uint)pUVar9.Length <= uVar4 + iVar17 + -4 + (int)lVar15) goto LAB_0282ad2c;
								pfVar22 = pfVar22 + 2;
								pUVar9[(int)uVar6].x = fVar25;
								pUVar9[(int)uVar6].y = fVar29;
								pUVar9[(int)uVar6].z = fVar31;
							} while (lVar12 - lVar15 != 0);
						}
					}
				}
				else {
					iVar17 = pWVar7[uVar16].vn;
					iVar17 = uVar4 + iVar17 + iVar17 * 4;
					if ((int)uVar6 < iVar17) {
						lVar12 = lVar15 * 0xc;
						do {
							pUVar9 = this.verts;
							if (pUVar9 == null) goto LAB_0282acf8;
							if ((uint)pUVar9.Length <= (uint)lVar15) goto LAB_0282ad2c;
							*(undefined8 *)((long)&pUVar9[0].x + lVar12) = uStack_d0;
							*(float *)((long)&pUVar9[0].z + lVar12) = fStack_b8;
							pUVar9 = this.normals;
							if (pUVar9 == null) goto LAB_0282acf8;
							if ((uint)pUVar9.Length <= (uint)lVar15) goto LAB_0282ad2c;
							lVar15 = lVar15 + 1;
							fVar40 = (UnityEngine_Vector3.upVector).z;
							*(undefined8 *)((long)&pUVar9[0].x + lVar12) = *(undefined8 *)&UnityEngine_Vector3.upVector;
							*(float *)((long)&pUVar9[0].z + lVar12) = fVar40;
							lVar12 = lVar12 + 0xc;
						} while (lVar15 < iVar17);
					}
				}
				pWVar7 = this.pieces;
				uVar16 = uVar16 + 1;
			} while (pWVar7 != null);
		}
		LAB_0282acf8:
		ThrowNullReferenceException();
	}

	public void Destroy()
	{
		bool bVar1;
		UnityEngine_Mesh_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *pUVar3;

		pUVar3 = this.renderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this.renderer == null) goto LAB_0282b598;
			UnityEngine_Renderer.set_enabled(this.renderer,false);
		}
		pUVar3 = this.mesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (!bVar1) {
			return;
		}
		pUVar2 = this.mesh;
		if (pUVar2 != null) {
			if (pcRam0000000005e1a710 == (code *)0x0) {
				pcRam0000000005e1a710 = (code *)func_0x026009d0(&UNK_0116cb33 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */,0);
			}
			(*pcRam0000000005e1a710)(pUVar2,1);
			return;
		}
		LAB_0282b598:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_RaycastHit_array *pUVar4;
		UnityEngine_RaycastHit_array **ppUVar5;

		Wardraft_Maps_GlassShards.WorldMask = 1;
		pUVar4 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,8);
		ppUVar5 = &Wardraft_Maps_GlassShards.downHits;
		*ppUVar5 = pUVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

