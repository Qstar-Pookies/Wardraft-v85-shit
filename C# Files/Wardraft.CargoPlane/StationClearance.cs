// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct StationClearance.Rect3 // TypeDefIndex: 332
{
	// Fields
	public string name; // 0x0
	public Vector3 c; // 0x8
	public Vector3 hx; // 0x14
	public Vector3 hy; // 0x20
	public bool button; // 0x2C
}

// Namespace: 
public sealed class StationClearance.Result // TypeDefIndex: 333
{
	// Fields
	public float worstGap; // 0x10
	public string worstPair; // 0x18
	public readonly List<string> failures; // 0x20
	public int buttons; // 0x28
	public int obstacles; // 0x2C
	public int pairs; // 0x30

	// Properties
	public bool Ok { get; }

	// Methods

	public bool get_Ok()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.failures != null) {
			return this.failures._size == 0;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public override string ToString()
	{
		bool bVar1;
		System_Object_array *args;
		Il2CppObject *pIVar2;
		long lVar3;
		System_String_o *str0;
		System_String_o *str2;
		undefined8 uVar4;
		MethodInfo *method_00;
		System_String_o *pSVar5;
		float fStack_3c;
		int iStack_38;
		int iStack_34;
		int iStack_28;
		int iStack_24;

		iStack_24 = 0;
		args = func_0x02600adc(object___TypeInfo,5);
		iStack_28 = this.buttons;
		pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_28);
		if (args == null) {
		LAB_026e5a18:
			ThrowNullReferenceException();
		}
		if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_026e5a0c:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar2;
			func_0x026009b8(args.m_Items,pIVar2);
			iStack_34 = this.obstacles;
			pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_34);
			if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_026e5a0c;
			if (1 < (uint)args.Length) {
				args[1] = pIVar2;
				func_0x026009b8(args.m_Items + 1,pIVar2);
				iStack_38 = this.pairs;
				pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_38);
				if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_026e5a0c;
				if (2 < (uint)args.Length) {
					args[2] = pIVar2;
					func_0x026009b8(args.m_Items + 2,pIVar2);
					fStack_3c = this.worstGap * 100.0;
					pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_3c);
					if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_026e5a0c;
					if (3 < (uint)args.Length) {
						args[3] = pIVar2;
						func_0x026009b8(args.m_Items + 3,pIVar2);
						pSVar5 = this.worstPair;
						if ((pSVar5 != null) && (lVar3 = func_0x02600b70(pSVar5,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_026e5a0c;
						if (4 < (uint)args.Length) {
							args[4] = pSVar5;
							func_0x026009b8(args.m_Items + 4,pSVar5);
							str0 = System_String.Format("{0} buttons x {1} obstacles + {2} rect pairs: smallest gap {3:F1} cm ({4}); ",args);
							bVar1 = Wardraft_CargoPlane_StationClearance_Result.get_Ok(this,method_00);
							pSVar5 = "all >= the minimum";
							if (!bVar1) {
								if (this.failures == null) goto LAB_026e5a18;
								iStack_24 = this.failures._size;
								pSVar5 = System_Int32.ToString((int)&iStack_24);
								str2 = System_String.Join("; ",  this.failures);
								pSVar5 = System_String.Concat(pSVar5," too close: ",str2);
							}
							pSVar5 = System_String.Concat(str0,pSVar5);
							return pSVar5;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_string__o *__this_00;

		this.worstGap = 3.4028235e+38;
		this.worstPair = "";
		func_0x026009b8();
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<string>__ctor__);
		this.failures = __this_00;
		func_0x026009b8(&this.failures,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct StationClearance.<>c__DisplayClass3_0 // TypeDefIndex: 334
{
	// Fields
	public Transform frame; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct StationClearance.<>c__DisplayClass9_0 // TypeDefIndex: 335
{
	// Fields
	public StationClearance.Result res; // 0x0
	public float minGap; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class StationClearance.<Samples>d__4 : IEnumerable<Vector3>, IEnumerable, IEnumerator<Vector3>, IEnumerator, IDisposable // TypeDefIndex: 336
{
	// Fields
	private int <>1__state; // 0x10
	private Vector3 <>2__current; // 0x14
	private int <>l__initialThreadId; // 0x20
	private int n; // 0x24
	public int <>3__n; // 0x28
	private StationClearance.Rect3 r; // 0x30
	public StationClearance.Rect3 <>3__r; // 0x60
	private int <i>5__2; // 0x90
	private float <u>5__3; // 0x94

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
		bool bVar1;
		bool bVar2;
		int iVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		float fVar30;
		undefined4 uVar31;

		bVar2 = false;
		iVar3 = -1;
		bVar1 = false;
		switch(this.__1__state) {
		case 0:
			iVar3 = 0;
			this._i_5__2 = 0;
			goto code_r0x026e5b3c;
		case 1:
			uVar4 = (this.r).hx.x;
			uVar8 = (this.r).hx.y;
			fVar7 = this._u_5__3;
			fVar11 = (this.r).hx.z;
			uVar21 = (this.r).c.x;
			uVar25 = (this.r).c.y;
			fVar30 = (this.r).c.z;
			uVar14 = (this.r).hy.x;
			uVar18 = (this.r).hy.y;
			fVar17 = (this.r).hy.z;
			(this.__2__current).x = ((float)uVar21 + (float)uVar4 * fVar7) - (float)uVar14;
			(this.__2__current).y = ((float)uVar25 + (float)uVar8 * fVar7) - (float)uVar18;
			(this.__2__current).z = (fVar30 + fVar11 * fVar7) - fVar17;
			iVar3 = 2;
			bVar1 = true;
			break;
		case 2:
			uVar5 = (this.r).hy.x;
			uVar9 = (this.r).hy.y;
			fVar7 = this._u_5__3;
			fVar11 = (this.r).hy.z;
			uVar22 = (this.r).c.x;
			uVar26 = (this.r).c.y;
			fVar30 = (this.r).c.z;
			uVar15 = (this.r).hx.x;
			uVar19 = (this.r).hx.y;
			fVar17 = (this.r).hx.z;
			(this.__2__current).x = (float)uVar15 + (float)uVar22 + (float)uVar5 * fVar7;
			(this.__2__current).y = (float)uVar19 + (float)uVar26 + (float)uVar9 * fVar7;
			(this.__2__current).z = fVar30 + fVar11 * fVar7 + fVar17;
			iVar3 = 3;
			bVar1 = true;
			break;
		case 3:
			uVar6 = (this.r).hy.x;
			uVar10 = (this.r).hy.y;
			fVar7 = this._u_5__3;
			fVar11 = (this.r).hy.z;
			uVar23 = (this.r).c.x;
			uVar27 = (this.r).c.y;
			fVar30 = (this.r).c.z;
			uVar16 = (this.r).hx.x;
			uVar20 = (this.r).hx.y;
			fVar17 = (this.r).hx.z;
			(this.__2__current).x = ((float)uVar23 + (float)uVar6 * fVar7) - (float)uVar16;
			(this.__2__current).y = ((float)uVar27 + (float)uVar10 * fVar7) - (float)uVar20;
			(this.__2__current).z = (fVar30 + fVar11 * fVar7) - fVar17;
			iVar3 = 4;
			bVar1 = true;
			break;
		case 4:
			iVar3 = this._i_5__2 + 1;
			this._i_5__2 = iVar3;
		code_r0x026e5b3c:
			if (this.n < iVar3) {
				fVar11 = (this.r).c.y;
				fVar7 = (this.r).c.z;
				(this.__2__current).x = (this.r).c.x;
				(this.__2__current).y = fVar11;
				iVar3 = 5;
				(this.__2__current).z = fVar7;
				bVar1 = true;
			}
			else {
				uVar29 = (this.r).hx.x;
				uVar31 = (this.r).hx.y;
				uVar24 = (this.r).c.x;
				uVar28 = (this.r).c.y;
				fVar11 = (this.r).hx.z;
				fVar7 = ((float)iVar3 + (float)iVar3) / (float)this.n + -1.0;
				fVar17 = (this.r).c.z;
				this._u_5__3 = fVar7;
				uVar12 = (this.r).hy.x;
				uVar13 = (this.r).hy.y;
				fVar30 = (this.r).hy.z;
				iVar3 = 1;
				(this.__2__current).x = (float)uVar24 + (float)uVar29 * fVar7 + (float)uVar12;
				(this.__2__current).y = (float)uVar28 + (float)uVar31 * fVar7 + (float)uVar13;
				(this.__2__current).z = fVar17 + fVar7 * fVar11 + fVar30;
				bVar1 = true;
			}
			break;
		case 5:
			break;
		default:
			goto LAB_026e5bc4;
		}
		bVar2 = bVar1;
		this.__1__state = iVar3;
		LAB_026e5bc4:
		return bVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_StationClearance_<Samples>d__4_System_Collections_IEnumerator_Reset__);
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
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		int iVar6;
		int iVar7;
		Wardraft_CargoPlane_StationClearance__Samples_d__4_o *__this_00;
		undefined8 uVar8;
		System_String_o *pSVar9;
		undefined8 uVar10;

		if ((this.__1__state == -2) && (iVar7 = this.__l__initialThreadId, iVar6 = System_Environment.get_CurrentManagedThreadId(), iVar7 == iVar6)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_CargoPlane_StationClearance_<Samples>d__4_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar7 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar7;
		}
		fVar3 = (this.__3__r).hx.z;
		uVar10 = *(undefined8 *)&(this.__3__r).c.z;
		uVar8 = *(undefined8 *)&(this.__3__r).hy.z;
		fVar1 = (this.__3__r).hy.x;
		fVar2 = (this.__3__r).hy.y;
		fVar4 = (this.__3__r).c.x;
		fVar5 = (this.__3__r).c.y;
		pSVar9 = (this.__3__r).name;
		(__this_00.r).hx.y = (this.__3__r).hx.y;
		(__this_00.r).hx.z = fVar3;
		*(undefined8 *)&(__this_00.r).c.z = uVar10;
		*(undefined8 *)&(__this_00.r).hy.z = uVar8;
		(__this_00.r).hy.x = fVar1;
		(__this_00.r).hy.y = fVar2;
		(__this_00.r).c.x = fVar4;
		(__this_00.r).c.y = fVar5;
		(__this_00.r).name = pSVar9;
		func_0x026009b8(&__this_00.r,0);
		__this_00.n = this.__3__n;
		return __this_00;
	}

	[DebuggerHidden]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		int iVar6;
		int iVar7;
		Wardraft_CargoPlane_StationClearance__Samples_d__4_o *__this_00;
		undefined8 uVar8;
		System_String_o *pSVar9;
		undefined8 uVar10;

		if ((this.__1__state == -2) && (iVar7 = this.__l__initialThreadId, iVar6 = System_Environment.get_CurrentManagedThreadId(), iVar7 == iVar6)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_CargoPlane_StationClearance_<Samples>d__4_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar7 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar7;
		}
		fVar3 = (this.__3__r).hx.z;
		uVar10 = *(undefined8 *)&(this.__3__r).c.z;
		uVar8 = *(undefined8 *)&(this.__3__r).hy.z;
		fVar1 = (this.__3__r).hy.x;
		fVar2 = (this.__3__r).hy.y;
		fVar4 = (this.__3__r).c.x;
		fVar5 = (this.__3__r).c.y;
		pSVar9 = (this.__3__r).name;
		(__this_00.r).hx.y = (this.__3__r).hx.y;
		(__this_00.r).hx.z = fVar3;
		*(undefined8 *)&(__this_00.r).c.z = uVar10;
		*(undefined8 *)&(__this_00.r).hy.z = uVar8;
		(__this_00.r).hy.x = fVar1;
		(__this_00.r).hy.y = fVar2;
		(__this_00.r).c.x = fVar4;
		(__this_00.r).c.y = fVar5;
		(__this_00.r).name = pSVar9;
		func_0x026009b8(&__this_00.r,0);
		__this_00.n = this.__3__n;
		return __this_00;
	}
}

// Namespace: Wardraft.CargoPlane
public static class StationClearance // TypeDefIndex: 337
{
	// Fields
	public const string PedestalCollider = "C_StationPedestal";

	// Methods

	public static List<StationClearance.Rect3> Rects(Transform frame, Transform stats, bool allSlots = True)
	{
		uint uVar1;
		UnityEngine_Quaternion_o rotation;
		MethodInfo *pMVar2;
		float fVar3;
		bool bVar4;
		System_Collections_Generic_List_StationClearance_Rect3__o *this;
		System_String_o *pSVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		Wardraft_CargoPlane_StationClearance_Rect3_array *pWVar7;
		UnityEngine_Vector3_array *pUVar8;
		long lVar9;
		int i;
		ulong uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		float fVar18;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined8 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		float fVar28;
		float fVar29;
		System_String_o *pSVar30;
		undefined4 uVar33;
		undefined8 uVar32;
		float fVar34;
		undefined4 uVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Quaternion_o UVar39;
		System_String_o *pSStack_190;
		undefined1 auStack_188 [24];
		System_String_o *pSStack_170;
		float fStack_168;
		bool bStack_164;
		undefined3 uStack_163;
		System_String_o *pSStack_160;
		undefined1 auStack_158 [8];
		undefined8 uStack_150;
		undefined8 uStack_148;
		undefined8 uStack_140;
		undefined8 uStack_138;
		UnityEngine_Quaternion_o UStack_128;
		undefined1 auStack_118 [8];
		undefined8 uStack_110;
		UnityEngine_Transform_o *pUStack_108;
		System_String_o *pSStack_100;
		undefined1 auStack_f8 [24];
		System_String_o *pSStack_e0;
		float fStack_d8;
		bool bStack_d4;
		undefined3 uStack_d3;
		undefined1 auStack_d0 [32];
		System_String_o *pSStack_b0;
		float fStack_a8;
		bool bStack_a4;
		undefined3 uStack_a3;
		undefined8 uVar23;
		undefined8 uVar31;
		undefined8 uVar35;

		auStack_118._0_4_ = 0.0;
		auStack_118._4_4_ = 0.0;
		uStack_110 = 0;
		UStack_128.x = 0.0;
		UStack_128.y = 0.0;
		UStack_128.z = 0.0;
		UStack_128.w = 0.0;
		uStack_148._0_4_ = 0.0;
		uStack_148._4_4_ = 0.0;
		uStack_150 = 0x0;
		uStack_138._0_4_ = 0.0;
		uStack_138._4_1_ = false;
		uStack_138._5_3_ = 0;
		uStack_140 = 0x0;
		auStack_158._0_4_ = 0.0;
		auStack_158._4_4_ = 0.0;
		pSStack_160 = 0x0;
		pUStack_108 = frame;
		func_0x026009b8(&pUStack_108,frame);
		this =  func_0x02600c80(System_Collections_Generic_List<StationClearance_Rect3>_TypeInfo);
		System_Collections_Generic_List<StationClearance_Rect3>.ctor(this, Method_System_Collections_Generic_List<StationClearance_Rect3>__ctor__);
		uStack_110 = uStack_110 & 0xffffffff;
		uVar1 = (Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished;
		i = 0;
		do {
			if (uVar1 == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationUi.ArcPose(i,auStack_118,&UStack_128,1.0);
			uStack_148._0_4_ = 0.0;
			uStack_148._4_4_ = 0.0;
			uStack_150 = 0x0;
			uStack_138._0_4_ = 0.0;
			uStack_138._4_1_ = false;
			uStack_138._5_3_ = 0;
			uStack_140 = 0x0;
			auStack_158._0_4_ = 0.0;
			auStack_158._4_4_ = 0.0;
			pSStack_160 = 0x0;
			pSVar5 = System_Int32.ToString((int)&uStack_110 + 4);
			pSStack_160 = System_String.Concat("GunBtn",pSVar5);
			func_0x026009b8(&pSStack_160,pSStack_160);
			UVar39.y = UStack_128.y;
			UVar39.x = UStack_128.x;
			UVar39.z = UStack_128.z;
			UVar39.w = UStack_128.w;
			uVar11 = auStack_118._0_4_;
			uVar36 = auStack_118._4_4_;
			fVar34 = (float)uStack_110;
			UVar37 = UnityEngine_Quaternion.op_Multiply(UVar39,(UnityEngine_Vector3_o)(ZEXT412(0x3be56042) << 0x40));
			if (pUStack_108 == null) goto LAB_026e3234;
			UVar37 = UnityEngine_Transform.TransformPoint(pUStack_108,(float)uVar11 + UVar37.x,(float)uVar36 + UVar37.y, fVar34 + UVar37.z);
			fVar19 = UStack_128.w;
			fVar28 = UStack_128.z;
			fVar18 = UStack_128.y;
			fVar34 = UStack_128.x;
			auStack_158 = UVar37._0_8_;
			uStack_150 = CONCAT44(uStack_150._4_4_,UVar37.z);
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar11 = Wardraft_CargoPlane_StationClearance.<Rects>g__D_3_1(fVar34,fVar18,fVar28,fVar19,(pUVar6.rightVector).x * 0.063999996, (pUVar6.rightVector).y * 0.063999996,(pUVar6.rightVector).z * 0.063999996, &pUStack_108);
			fVar3 = UStack_128.w;
			fVar29 = UStack_128.z;
			fVar19 = UStack_128.y;
			fVar34 = UStack_128.x;
			uStack_150 = CONCAT44(uVar11,(undefined4)uStack_150);
			uStack_148._4_4_ = fVar28;
			uStack_148._0_4_ = fVar18;
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar11 = Wardraft_CargoPlane_StationClearance.<Rects>g__D_3_1(fVar34,fVar19,fVar29,fVar3,(pUVar6.upVector).x * 0.029000001, (pUVar6.upVector).y * 0.029000001,(pUVar6.upVector).z * 0.029000001, &pUStack_108);
			pMVar2 = Method_System_Collections_Generic_List<StationClearance_Rect3>_Add__;
			uStack_140 = CONCAT44(fVar19,uVar11);
			uStack_138._4_1_ = true;
			uStack_138._0_4_ = fVar29;
			auStack_188._0_8_ = auStack_158;
			pSStack_190 = pSStack_160;
			auStack_188._16_4_ = (float)uStack_148;
			auStack_188._20_4_ = uStack_148._4_4_;
			auStack_188._8_8_ = uStack_150;
			fStack_168 = fVar29;
			bStack_164 = true;
			uStack_163 = uStack_138._5_3_;
			pSStack_170 = uStack_140;
			if (this == null) goto LAB_026e3234;
			auStack_f8._0_8_ = auStack_158;
			pSStack_100 = pSStack_160;
			auStack_f8._16_4_ = (float)uStack_148;
			auStack_f8._20_4_ = uStack_148._4_4_;
			auStack_f8._8_8_ = uStack_150;
			fStack_d8 = fVar29;
			bStack_d4 = true;
			uStack_d3 = uStack_138._5_3_;
			pSStack_e0 = uStack_140;
			pWVar7 = this._items;
			this._version = this._version + 1;
			if (pWVar7 == null) goto LAB_026e3234;
			uVar1 = this._size;
			if (uVar1 < (uint)pWVar7.Length) {
				this._size = uVar1 + 1;
				pWVar7[(int)uVar1].hx.y = (float)uStack_148;
				pWVar7[(int)uVar1].hx.z = uStack_148._4_4_;
				*(System_String_o **)&pWVar7[(int)uVar1].c.z = uStack_150;
				*(undefined8 *)&pWVar7[(int)uVar1].hy.z = uStack_138;
				*(System_String_o **)&pWVar7[(int)uVar1].hy = uStack_140;
				pWVar7[(int)uVar1].c.x = (float)auStack_158._0_4_;
				pWVar7[(int)uVar1].c.y = (float)auStack_158._4_4_;
				pWVar7[(int)uVar1].name = pSStack_160;
				func_0x026009b8(pWVar7.m_Items + (int)uVar1,0);
			}
			else {
				auStack_d0._8_8_ = auStack_158;
				auStack_d0._0_8_ = pSStack_160;
				auStack_d0._24_4_ = (float)uStack_148;
				auStack_d0._28_4_ = uStack_148._4_4_;
				auStack_d0._16_8_ = uStack_150;
				fStack_a8 = fVar29;
				bStack_a4 = true;
				uStack_a3 = uStack_138._5_3_;
				pSStack_b0 = uStack_140;
				System_Collections_Generic_List<StationClearance_Rect3>.AddWithResize(this,auStack_d0, *(MethodInfo_367DFC8 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
			auStack_158._0_4_ = 0.0;
			auStack_158._4_4_ = 0.0;
			pSStack_160 = 0x0;
			uStack_148._0_4_ = 0.0;
			uStack_148._4_4_ = 0.0;
			uStack_150 = 0x0;
			uStack_138._0_4_ = 0.0;
			uStack_138._4_1_ = false;
			uStack_138._5_3_ = 0;
			uStack_140 = 0x0;
			pSVar5 = System_Int32.ToString((int)&uStack_110 + 4);
			pSStack_160 = System_String.Concat("GunBtn",pSVar5,"(pushed)");
			func_0x026009b8(&pSStack_160,pSStack_160);
			rotation.y = UStack_128.y;
			rotation.x = UStack_128.x;
			rotation.z = UStack_128.z;
			rotation.w = UStack_128.w;
			uVar11 = auStack_118._0_4_;
			uVar36 = auStack_118._4_4_;
			fVar34 = (float)uStack_110;
			UVar37 = UnityEngine_Quaternion.op_Multiply(rotation,(UnityEngine_Vector3_o)(ZEXT412(0x3c656042) << 0x40));
			if (pUStack_108 == null) goto LAB_026e3234;
			UVar37 = UnityEngine_Transform.TransformPoint(pUStack_108,(float)uVar11 + UVar37.x,(float)uVar36 + UVar37.y, fVar34 + UVar37.z);
			fVar19 = UStack_128.w;
			fVar28 = UStack_128.z;
			fVar18 = UStack_128.y;
			fVar34 = UStack_128.x;
			auStack_158 = UVar37._0_8_;
			uStack_150 = CONCAT44(uStack_150._4_4_,UVar37.z);
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar12 = (pUVar6.rightVector).x;
			uVar15 = (pUVar6.rightVector).y;
			uVar11 = Wardraft_CargoPlane_StationClearance.<Rects>g__D_3_1(fVar34,fVar18,fVar28,fVar19,(float)uVar12 * 0.12 * 0.5, (float)uVar15 * 0.12 * 0.5,(pUVar6.rightVector).z * 0.12 * 0.5,&pUStack_108);
			fVar29 = UStack_128.z;
			fVar19 = UStack_128.y;
			fVar34 = UStack_128.x;
			uVar10 = (ulong)(uint)UStack_128.w;
			uStack_150 = CONCAT44(uVar11,(undefined4)uStack_150);
			uStack_148._4_4_ = fVar28;
			uStack_148._0_4_ = fVar18;
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar13 = (pUVar6.upVector).x;
			uVar16 = (pUVar6.upVector).y;
			uVar11 = Wardraft_CargoPlane_StationClearance.<Rects>g__D_3_1(fVar34,fVar19,fVar29,uVar10,(float)uVar13 * 0.05 * 0.5, (float)uVar16 * 0.05 * 0.5,(pUVar6.upVector).z * 0.05 * 0.5,&pUStack_108);
			pMVar2 = Method_System_Collections_Generic_List<StationClearance_Rect3>_Add__;
			uVar36 = (undefined4)(uVar10 >> 0x20);
			uStack_140 = CONCAT44(fVar19,uVar11);
			uStack_138._4_1_ = true;
			uStack_138._0_4_ = fVar29;
			auStack_f8._0_8_ = auStack_158;
			pSStack_100 = pSStack_160;
			auStack_f8._16_4_ = (float)uStack_148;
			auStack_f8._20_4_ = uStack_148._4_4_;
			auStack_f8._8_8_ = uStack_150;
			fStack_d8 = fVar29;
			bStack_d4 = true;
			uStack_d3 = uStack_138._5_3_;
			pSStack_e0 = uStack_140;
			pWVar7 = this._items;
			this._version = this._version + 1;
			if (pWVar7 == null) goto LAB_026e3234;
			uVar1 = this._size;
			if (uVar1 < (uint)pWVar7.Length) {
				this._size = uVar1 + 1;
				pWVar7[(int)uVar1].hx.y = (float)uStack_148;
				pWVar7[(int)uVar1].hx.z = uStack_148._4_4_;
				*(System_String_o **)&pWVar7[(int)uVar1].c.z = uStack_150;
				*(undefined8 *)&pWVar7[(int)uVar1].hy.z = uStack_138;
				*(System_String_o **)&pWVar7[(int)uVar1].hy = uStack_140;
				pWVar7[(int)uVar1].c.x = (float)auStack_158._0_4_;
				pWVar7[(int)uVar1].c.y = (float)auStack_158._4_4_;
				pWVar7[(int)uVar1].name = pSStack_160;
				pSVar5 = pSStack_160;
				pSVar30 = uStack_150;
				func_0x026009b8(pWVar7.m_Items + (int)uVar1,0);
				uVar33 = (undefined4)((ulong)pSVar30 >> 0x20);
				uVar11 = (undefined4)((ulong)pSVar5 >> 0x20);
			}
			else {
				auStack_d0._8_8_ = auStack_158;
				auStack_d0._0_8_ = pSStack_160;
				auStack_d0._24_4_ = (float)uStack_148;
				auStack_d0._28_4_ = uStack_148._4_4_;
				auStack_d0._16_8_ = uStack_150;
				fStack_a8 = fVar29;
				bStack_a4 = true;
				uStack_a3 = uStack_138._5_3_;
				pSStack_b0 = uStack_140;
				pSVar5 = uStack_150;
				pSVar30 = uStack_140;
				System_Collections_Generic_List<StationClearance_Rect3>.AddWithResize(this,auStack_d0, *(MethodInfo_367DFC8 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				uVar33 = (undefined4)((ulong)pSVar30 >> 0x20);
				uVar11 = (undefined4)((ulong)pSVar5 >> 0x20);
			}
			i = uStack_110._4_4_ + 1;
			uStack_110 = CONCAT44(i,(float)uStack_110);
			uVar1 = (Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished;
		} while (i < 10);
		if (uVar1 == 0) {
			func_0x02600b6c();
		}
		UVar39 = Wardraft_CargoPlane_StationUi.get_OpenRot();
		uVar35 = CONCAT44(uVar36,UVar39.w);
		uVar31 = CONCAT44(uVar33,UVar39.z);
		uVar23 = CONCAT44(uVar11,UVar39.y);
		fVar34 = UVar39.x;
		pSStack_160 = "OpenBtn";
		uStack_150 = 0x0;
		auStack_158._0_4_ = 0.0;
		auStack_158._4_4_ = 0.0;
		uStack_140 = 0x0;
		uStack_148._0_4_ = 0.0;
		uStack_148._4_4_ = 0.0;
		uStack_138._0_4_ = 0.0;
		uStack_138._4_1_ = false;
		uStack_138._5_3_ = 0;
		func_0x026009b8(&pSStack_160);
		UVar37 = Wardraft_CargoPlane_StationUi.get_OpenPos();
		if (pUStack_108 != null) {
			UVar37 = UnityEngine_Transform.TransformPoint(pUStack_108,UVar37.x,UVar37.y,UVar37.z);
			auStack_158 = UVar37._0_8_;
			uStack_150 = CONCAT44(uStack_150._4_4_,UVar37.z);
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar14 = (pUVar6.rightVector).x;
			uVar17 = (pUVar6.rightVector).y;
			uVar24 = uVar23;
			uVar32 = uVar31;
			uVar11 = Wardraft_CargoPlane_StationClearance.<Rects>g__D_3_1(fVar34,uVar23,uVar31,uVar35,(float)uVar14 * 0.3 * 0.5, (float)uVar17 * 0.3 * 0.5,(pUVar6.rightVector).z * 0.3 * 0.5,&pUStack_108);
			uStack_150 = CONCAT44(uVar11,(undefined4)uStack_150);
			uStack_148._4_4_ = (float)uVar32;
			uStack_148._0_4_ = (float)uVar24;
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar20 = (pUVar6.upVector).x;
			uVar25 = (pUVar6.upVector).y;
			uVar24 = uVar23;
			uVar32 = uVar31;
			uVar11 = Wardraft_CargoPlane_StationClearance.<Rects>g__D_3_1(fVar34,uVar23,uVar31,uVar35,(float)uVar20 * 0.085 * 0.5, (float)uVar25 * 0.085 * 0.5,(pUVar6.upVector).z * 0.085 * 0.5,&pUStack_108);
			pMVar2 = Method_System_Collections_Generic_List<StationClearance_Rect3>_Add__;
			uStack_140 = CONCAT44((int)uVar24,uVar11);
			fStack_168 = (float)uVar32;
			uStack_138._4_1_ = true;
			uStack_138._0_4_ = fStack_168;
			auStack_188._0_8_ = auStack_158;
			pSStack_190 = pSStack_160;
			auStack_188._16_4_ = (float)uStack_148;
			auStack_188._20_4_ = uStack_148._4_4_;
			auStack_188._8_8_ = uStack_150;
			auStack_f8._0_8_ = auStack_158;
			pSStack_100 = pSStack_160;
			auStack_f8._16_4_ = (float)uStack_148;
			auStack_f8._20_4_ = uStack_148._4_4_;
			auStack_f8._8_8_ = uStack_150;
			bStack_164 = true;
			uStack_163 = uStack_138._5_3_;
			pSStack_170 = uStack_140;
			fStack_d8 = fStack_168;
			bStack_d4 = true;
			uStack_d3 = uStack_138._5_3_;
			pSStack_e0 = uStack_140;
			pWVar7 = this._items;
			this._version = this._version + 1;
			if (pWVar7 != null) {
				uVar1 = this._size;
				if (uVar1 < (uint)pWVar7.Length) {
					this._size = uVar1 + 1;
					pWVar7[(int)uVar1].hx.y = (float)uStack_148;
					pWVar7[(int)uVar1].hx.z = uStack_148._4_4_;
					*(System_String_o **)&pWVar7[(int)uVar1].c.z = uStack_150;
					*(undefined8 *)&pWVar7[(int)uVar1].hy.z = uStack_138;
					*(System_String_o **)&pWVar7[(int)uVar1].hy = uStack_140;
					pWVar7[(int)uVar1].c.x = (float)auStack_158._0_4_;
					pWVar7[(int)uVar1].c.y = (float)auStack_158._4_4_;
					pWVar7[(int)uVar1].name = pSStack_160;
					func_0x026009b8(pWVar7.m_Items + (int)uVar1,0);
				}
				else {
					auStack_d0._8_8_ = auStack_158;
					auStack_d0._0_8_ = pSStack_160;
					auStack_d0._24_4_ = (float)uStack_148;
					auStack_d0._28_4_ = uStack_148._4_4_;
					auStack_d0._16_8_ = uStack_150;
					fStack_a8 = fStack_168;
					bStack_a4 = true;
					uStack_a3 = uStack_138._5_3_;
					pSStack_b0 = uStack_140;
					System_Collections_Generic_List<StationClearance_Rect3>.AddWithResize(this,auStack_d0, *(MethodInfo_367DFC8 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				uStack_150 = 0x0;
				auStack_158._0_4_ = 0.0;
				auStack_158._4_4_ = 0.0;
				pSStack_160 = "OpenBackdrop";
				uStack_140 = 0x0;
				uStack_148._0_4_ = 0.0;
				uStack_148._4_4_ = 0.0;
				uStack_138._0_4_ = 0.0;
				uStack_138._4_1_ = false;
				uStack_138._5_3_ = 0;
				func_0x026009b8(&pSStack_160);
				UVar37 = Wardraft_CargoPlane_StationUi.get_FaceCentre();
				UVar38 = Wardraft_CargoPlane_StationUi.get_FaceNormal();
				if (pUStack_108 != null) {
					UVar37 = UnityEngine_Transform.TransformPoint(pUStack_108,UVar37.x + UVar38.x * 0.0015,UVar37.y + UVar38.y * 0.0015, UVar37.z + UVar38.z * 0.0015);
					auStack_158 = UVar37._0_8_;
					uStack_150 = CONCAT44(uStack_150._4_4_,UVar37.z);
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar21 = (pUVar6.rightVector).x;
					uVar26 = (pUVar6.rightVector).y;
					uVar24 = uVar23;
					uVar32 = uVar31;
					uVar11 = Wardraft_CargoPlane_StationClearance.<Rects>g__D_3_1(fVar34,uVar23,uVar31,uVar35,(float)uVar21 * 0.33 * 0.5, (float)uVar26 * 0.33 * 0.5,(pUVar6.rightVector).z * 0.33 * 0.5, &pUStack_108);
					uStack_150 = CONCAT44(uVar11,(undefined4)uStack_150);
					uStack_148._4_4_ = (float)uVar32;
					uStack_148._0_4_ = (float)uVar24;
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar22 = (pUVar6.upVector).x;
					uVar27 = (pUVar6.upVector).y;
					uVar11 = Wardraft_CargoPlane_StationClearance.<Rects>g__D_3_1(fVar34,uVar23,uVar31,uVar35,(float)uVar22 * 0.115 * 0.5, (float)uVar27 * 0.115 * 0.5,(pUVar6.upVector).z * 0.115 * 0.5, &pUStack_108);
					pMVar2 = Method_System_Collections_Generic_List<StationClearance_Rect3>_Add__;
					uStack_140 = CONCAT44((int)uVar23,uVar11);
					fStack_d8 = (float)uVar31;
					uStack_138._0_4_ = fStack_d8;
					uVar23 = uStack_138;
					auStack_f8._0_8_ = auStack_158;
					pSStack_100 = pSStack_160;
					auStack_f8._16_4_ = (float)uStack_148;
					auStack_f8._20_4_ = uStack_148._4_4_;
					auStack_f8._8_8_ = uStack_150;
					bStack_d4 = uStack_138._4_1_;
					uStack_d3 = uStack_138._5_3_;
					pSStack_e0 = uStack_140;
					pWVar7 = this._items;
					this._version = this._version + 1;
					uStack_138 = uVar23;
					if (pWVar7 != null) {
						uVar1 = this._size;
						if (uVar1 < (uint)pWVar7.Length) {
							this._size = uVar1 + 1;
							pWVar7[(int)uVar1].hx.y = (float)uStack_148;
							pWVar7[(int)uVar1].hx.z = uStack_148._4_4_;
							*(System_String_o **)&pWVar7[(int)uVar1].c.z = uStack_150;
							*(undefined8 *)&pWVar7[(int)uVar1].hy.z = uVar23;
							*(System_String_o **)&pWVar7[(int)uVar1].hy = uStack_140;
							pWVar7[(int)uVar1].c.x = (float)auStack_158._0_4_;
							pWVar7[(int)uVar1].c.y = (float)auStack_158._4_4_;
							pWVar7[(int)uVar1].name = pSStack_160;
							pSVar5 = pSStack_160;
							pSVar30 = uStack_150;
							func_0x026009b8(pWVar7.m_Items + (int)uVar1,0);
						}
						else {
							auStack_d0._8_8_ = auStack_158;
							auStack_d0._0_8_ = pSStack_160;
							auStack_d0._24_4_ = (float)uStack_148;
							auStack_d0._28_4_ = uStack_148._4_4_;
							auStack_d0._16_8_ = uStack_150;
							fStack_a8 = fStack_d8;
							bStack_a4 = uStack_138._4_1_;
							uStack_a3 = uStack_138._5_3_;
							pSStack_b0 = uStack_140;
							pSVar5 = uStack_150;
							pSVar30 = uStack_140;
							System_Collections_Generic_List<StationClearance_Rect3>.AddWithResize(this,auStack_d0, *(MethodInfo_367DFC8 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						lVar9 = 0;
						uVar10 = 0;
						do {
							uVar33 = (undefined4)((ulong)uVar35 >> 0x20);
							uVar36 = (undefined4)((ulong)pSVar30 >> 0x20);
							uVar11 = (undefined4)((ulong)pSVar5 >> 0x20);
							if (allSlots) {
								if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UVar39 = Wardraft_CargoPlane_StationUi.PanelRot((int)uVar10);
								uVar35 = CONCAT44(uVar33,UVar39.w);
								uVar31 = CONCAT44(uVar36,UVar39.z);
								uVar23 = CONCAT44(uVar11,UVar39.y);
								pSStack_190 = Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo;
								auStack_158._0_4_ = 0.0;
								auStack_158._4_4_ = 0.0;
								pSStack_160 = 0x0;
								uStack_148._0_4_ = 0.0;
								uStack_148._4_4_ = 0.0;
								uStack_150 = 0x0;
								uStack_138._0_4_ = 0.0;
								uStack_138._4_1_ = false;
								uStack_138._5_3_ = 0;
								uStack_140 = 0x0;
								auStack_188._0_4_ = -NAN;
								auStack_188._4_4_ = -NAN;
								auStack_188[8] = (char)uVar10;
								pSVar5 = System_Enum.ToString(&pSStack_190);
								pSStack_160 = System_String.Concat("Panel_",pSVar5);
								func_0x026009b8(&pSStack_160,pSStack_160);
								pUVar8 = Wardraft_CargoPlane_StationUi.PanelPos;
								if (pUVar8 == null) goto LAB_026e3234;
								if (pUStack_108 == null) goto LAB_026e3234;
								UVar37 = UnityEngine_Transform.TransformPoint(pUStack_108,*(float *)((long)&pUVar8[0].x + lVar9), *(float *)((long)&pUVar8[0].y + lVar9), *(float *)((long)&pUVar8[0].z + lVar9));
								auStack_158 = UVar37._0_8_;
								uStack_150 = CONCAT44(uStack_150._4_4_,UVar37.z);
								pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
								uVar24 = uVar23;
								uVar32 = uVar31;
								uVar11 = Wardraft_CargoPlane_StationClearance.<Rects>g__D_3_1(UVar39.x,uVar23,uVar31,uVar35,(pUVar6.rightVector).x * 0.14, (pUVar6.rightVector).y * 0.14,(pUVar6.rightVector).z * 0.14, &pUStack_108);
								uStack_150 = CONCAT44(uVar11,(undefined4)uStack_150);
								uStack_148._4_4_ = (float)uVar32;
								uStack_148._0_4_ = (float)uVar24;
								pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
								uVar11 = Wardraft_CargoPlane_StationClearance.<Rects>g__D_3_1(UVar39.x,uVar23,uVar31,uVar35,(pUVar6.upVector).x * 0.055, (pUVar6.upVector).y * 0.055,(pUVar6.upVector).z * 0.055, &pUStack_108);
								pMVar2 = Method_System_Collections_Generic_List<StationClearance_Rect3>_Add__;
								uStack_140 = CONCAT44((int)uVar23,uVar11);
								fStack_d8 = (float)uVar31;
								uStack_138._0_4_ = fStack_d8;
								uVar23 = uStack_138;
								auStack_f8._0_8_ = auStack_158;
								pSStack_100 = pSStack_160;
								auStack_f8._16_4_ = (float)uStack_148;
								auStack_f8._20_4_ = uStack_148._4_4_;
								auStack_f8._8_8_ = uStack_150;
								bStack_d4 = uStack_138._4_1_;
								uStack_d3 = uStack_138._5_3_;
								pSStack_e0 = uStack_140;
								pWVar7 = this._items;
								this._version = this._version + 1;
								uStack_138 = uVar23;
								if (pWVar7 == null) goto LAB_026e3234;
								uVar1 = this._size;
								if (uVar1 < (uint)pWVar7.Length) {
									this._size = uVar1 + 1;
									pWVar7[(int)uVar1].hx.y = (float)uStack_148;
									pWVar7[(int)uVar1].hx.z = uStack_148._4_4_;
									*(System_String_o **)&pWVar7[(int)uVar1].c.z = uStack_150;
									*(undefined8 *)&pWVar7[(int)uVar1].hy.z = uVar23;
									*(System_String_o **)&pWVar7[(int)uVar1].hy = uStack_140;
									pWVar7[(int)uVar1].c.x = (float)auStack_158._0_4_;
									pWVar7[(int)uVar1].c.y = (float)auStack_158._4_4_;
									pWVar7[(int)uVar1].name = pSStack_160;
									pSVar5 = pSStack_160;
									pSVar30 = uStack_150;
									func_0x026009b8(pWVar7.m_Items + (int)uVar1,0);
								}
								else {
									auStack_d0._8_8_ = auStack_158;
									auStack_d0._0_8_ = pSStack_160;
									auStack_d0._24_4_ = (float)uStack_148;
									auStack_d0._28_4_ = uStack_148._4_4_;
									auStack_d0._16_8_ = uStack_150;
									fStack_a8 = fStack_d8;
									bStack_a4 = uStack_138._4_1_;
									uStack_a3 = uStack_138._5_3_;
									pSStack_b0 = uStack_140;
									pSVar5 = uStack_150;
									pSVar30 = uStack_140;
									System_Collections_Generic_List<StationClearance_Rect3>.AddWithResize(this,auStack_d0, *(MethodInfo_367DFC8 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
							}
							uVar36 = (undefined4)((ulong)pSVar30 >> 0x20);
							uVar11 = (undefined4)((ulong)pSVar5 >> 0x20);
							uVar10 = uVar10 + 1;
							lVar9 = lVar9 + 0xc;
						} while (uVar10 != 5);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(stats,null);
						if (!bVar4) {
							return this;
						}
						if (stats != null) {
							UVar37 = UnityEngine_Transform.get_lossyScale(stats);
							pSStack_160 = "Stats";
							uStack_150 = 0x0;
							auStack_158 = (undefined1  [8])0x0;
							uStack_140 = 0x0;
							uStack_148 = 0;
							uStack_138 = 0;
							func_0x026009b8(0,CONCAT44(uVar11,UVar37.y),CONCAT44(uVar36,UVar37.z),&pSStack_160);
							UVar38 = UnityEngine_Transform.TransformPoint(stats,0.0,-0.05,0.0);
							auStack_158 = UVar38._0_8_;
							uStack_150 = CONCAT44(uStack_150._4_4_,UVar38.z);
							UVar38 = UnityEngine_Transform.get_right(stats);
							fVar34 = UVar37.x * 0.2;
							uStack_150 = CONCAT44(fVar34 * UVar38.x,(undefined4)uStack_150);
							uStack_148._4_4_ = fVar34 * UVar38.z;
							uStack_148._0_4_ = fVar34 * UVar38.y;
							UVar38 = UnityEngine_Transform.get_up(stats);
							pMVar2 = Method_System_Collections_Generic_List<StationClearance_Rect3>_Add__;
							fVar34 = UVar37.x * 0.3;
							fStack_d8 = fVar34 * UVar38.z;
							uStack_140 = CONCAT44(fVar34 * UVar38.y,fVar34 * UVar38.x);
							uStack_138._0_4_ = fStack_d8;
							uVar23 = uStack_138;
							auStack_f8._0_8_ = auStack_158;
							pSStack_100 = pSStack_160;
							auStack_f8._16_4_ = (float)uStack_148;
							auStack_f8._20_4_ = uStack_148._4_4_;
							auStack_f8._8_8_ = uStack_150;
							bStack_d4 = uStack_138._4_1_;
							uStack_d3 = uStack_138._5_3_;
							pSStack_e0 = uStack_140;
							pWVar7 = this._items;
							this._version = this._version + 1;
							uStack_138 = uVar23;
							if (pWVar7 != null) {
								uVar1 = this._size;
								if (uVar1 < (uint)pWVar7.Length) {
									this._size = uVar1 + 1;
									pWVar7[(int)uVar1].hx.y = (float)uStack_148;
									pWVar7[(int)uVar1].hx.z = uStack_148._4_4_;
									*(System_String_o **)&pWVar7[(int)uVar1].c.z = uStack_150;
									*(undefined8 *)&pWVar7[(int)uVar1].hy.z = uVar23;
									*(System_String_o **)&pWVar7[(int)uVar1].hy = uStack_140;
									pWVar7[(int)uVar1].c.x = (float)auStack_158._0_4_;
									pWVar7[(int)uVar1].c.y = (float)auStack_158._4_4_;
									pWVar7[(int)uVar1].name = pSStack_160;
									func_0x026009b8(pWVar7.m_Items + (int)uVar1,0);
									return this;
								}
								auStack_d0._8_8_ = auStack_158;
								auStack_d0._0_8_ = pSStack_160;
								auStack_d0._24_4_ = (float)uStack_148;
								auStack_d0._28_4_ = uStack_148._4_4_;
								auStack_d0._16_8_ = uStack_150;
								fStack_a8 = fStack_d8;
								bStack_a4 = uStack_138._4_1_;
								uStack_a3 = uStack_138._5_3_;
								pSStack_b0 = uStack_140;
								System_Collections_Generic_List<StationClearance_Rect3>.AddWithResize(this,auStack_d0, *(MethodInfo_367DFC8 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								return this;
							}
						}
					}
				}
			}
		}
		LAB_026e3234:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(StationClearance.<Samples>d__4))]
	private static IEnumerable<Vector3> Samples(StationClearance.Rect3 r, int n = 12)
	{
		int iVar1;
		System_Collections_Generic_IEnumerable_Vector3__o *this;
		Il2CppClass *pIVar2;
		undefined8 uVar3;
		System_Collections_Generic_IEnumerable_Vector3__c *pSVar4;
		void *pvVar5;
		undefined8 uVar6;

		this =  func_0x02600c80(Wardraft_CargoPlane_StationClearance_<Samples>d__4_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0xfffffffe;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		*(int *)&this[1].monitor = iVar1;
		pIVar2 = r.name;
		pSVar4 = *(System_Collections_Generic_IEnumerable_Vector3__c **)&(r.hx).y;
		uVar3 = *(undefined8 *)&(r.c).z;
		uVar6 = *(undefined8 *)&(r.hy).z;
		pvVar5 = *(void **)&r.hy;
		this[4].monitor = *(void **)&r.c;
		this[4].klass = pIVar2;
		this[5].klass = pSVar4;
		*(undefined8 *)&this[4].field_0x10 = uVar3;
		*(undefined8 *)&this[5].field_0x10 = uVar6;
		this[5].monitor = pvVar5;
		func_0x026009b8(this + 4,0);
		*(int *)&this[1].field_0x10 = n;
		return this;
	}

	private static float PointRect(Vector3 p, StationClearance.Rect3 r)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Vector3_StaticFields *pUVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined8 uVar5;
		undefined4 uVar8;
		undefined4 uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		undefined8 uVar19;
		float fVar20;

		fVar10 = (r.c).x;
		fVar11 = (r.c).y;
		fVar12 = (r.c).z;
		fVar16 = (r.hx).x;
		fVar14 = (r.hx).y;
		fVar13 = (r.hx).z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
			bVar1 = cRam0000000005e0912f == '\0';
			method = extraout_x1_00;
		}
		else {
			bVar1 = false;
		}
		if (bVar1) {
			func_0x02600a0c(&System_Math_TypeInfo);
			cRam0000000005e0912f = '\x01';
			method = extraout_x1_01;
		}
		fVar18 = (r.hy).x;
		fVar17 = (r.hy).y;
		fVar15 = (r.hy).z;
		fVar13 = SQRT(fVar16 * fVar16 + fVar14 * fVar14 + fVar13 * fVar13);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
		}
		fVar14 = SQRT(fVar18 * fVar18 + fVar17 * fVar17 + fVar15 * fVar15);
		if (fVar13 <= 1e-06) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar16 = (pUVar2.rightVector).x;
			uVar19._0_4_ = (pUVar2.rightVector).y;
			uVar19._4_4_ = (pUVar2.rightVector).z;
		}
		else {
			uVar3 = (r.hx).y;
			uVar6 = (r.hx).z;
			fVar16 = (r.hx).x / fVar13;
			uVar19 = CONCAT44((float)uVar6 / fVar13,(float)uVar3 / fVar13);
		}
		fVar10 = p.x - fVar10;
		fVar11 = p.y - fVar11;
		fVar12 = p.z - fVar12;
		if (fVar14 <= 1e-06) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar15 = (pUVar2.upVector).x;
			uVar5._0_4_ = (pUVar2.upVector).y;
			uVar5._4_4_ = (pUVar2.upVector).z;
		}
		else {
			uVar4 = (r.hy).y;
			uVar7 = (r.hy).z;
			fVar15 = (r.hy).x / fVar14;
			uVar5 = CONCAT44((float)uVar7 / fVar14,(float)uVar4 / fVar14);
		}
		fVar20 = (float)((ulong)uVar19 >> 0x20);
		fVar18 = fVar12 * fVar20 + fVar10 * fVar16 + fVar11 * (float)uVar19;
		fVar17 = (float)((ulong)uVar5 >> 0x20);
		fVar11 = fVar12 * fVar17 + fVar10 * fVar15 + fVar11 * (float)uVar5;
		fVar12 = (r.c).x;
		fVar10 = fVar13;
		if (fVar18 <= fVar13) {
			fVar10 = fVar18;
		}
		uVar8 = (r.c).y;
		uVar9 = (r.c).z;
		if (fVar18 < -fVar13) {
			fVar10 = -fVar13;
		}
		fVar13 = fVar14;
		if (fVar11 <= fVar14) {
			fVar13 = fVar11;
		}
		if (fVar11 < -fVar14) {
			fVar13 = -fVar14;
		}
		fVar12 = p.x - (fVar16 * fVar10 + fVar12 + fVar15 * fVar13);
		fVar11 = p.y - ((float)uVar19 * fVar10 + (float)uVar8 + (float)uVar5 * fVar13);
		fVar10 = p.z - (fVar20 * fVar10 + (float)uVar9 + fVar17 * fVar13);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return SQRT(fVar10 * fVar10 + fVar12 * fVar12 + fVar11 * fVar11);
	}

	public static float RectRect(StationClearance.Rect3 a, StationClearance.Rect3 b)
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		System_Collections_Generic_IEnumerable_Vector3__o *pSVar4;
		VirtualInvokeData *pVVar5;
		long *plVar6;
		undefined8 *puVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_IEnumerable_Vector3__c *pSVar8;
		long lVar9;
		ulong uVar10;
		ulong uVar11;
		int *piVar12;
		System_String_o *pSVar14;
		float fVar15;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		Wardraft_CargoPlane_StationClearance_Rect3_o WStack_180;
		Wardraft_CargoPlane_StationClearance_Rect3_o WStack_150;
		Wardraft_CargoPlane_StationClearance_Rect3_o WStack_120;
		Wardraft_CargoPlane_StationClearance_Rect3_o WStack_f0;
		Wardraft_CargoPlane_StationClearance_Rect3_o WStack_c0;
		Wardraft_CargoPlane_StationClearance_Rect3_o WStack_90;
		float fVar13;

		WStack_90.hx.y = (a.hx).y;
		WStack_90.hx.z = (a.hx).z;
		uVar11 = *(ulong *)&(a.c).z;
		WStack_90._40_8_ = *(undefined8 *)&(a.hy).z;
		WStack_90.hy.x = (a.hy).x;
		WStack_90.hy.y = (a.hy).y;
		WStack_90.c.x = (a.c).x;
		WStack_90.c.y = (a.c).y;
		pSVar14 = a.name;
		WStack_90.name = pSVar14;
		WStack_90._16_8_ = uVar11;
		pSVar4 = Wardraft_CargoPlane_StationClearance.Samples(&WStack_90,0xc,method);
		if (pSVar4 != null) {
			pSVar8 = pSVar4.klass;
			uVar1._0_1_ = (pSVar8._2).rank;
			uVar1._1_1_ = (pSVar8._2).minimumAlignment;
			uVar10 = (ulong)uVar1;
			if (uVar10 != 0) {
				piVar12 = &((pSVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == System_Collections_Generic_IEnumerable<Vector3>_TypeInfo) {
						pVVar5 = pSVar8.vtable + *piVar12;
						goto LAB_026e3784;
					}
					uVar10 = uVar10 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar10 != 0);
			}
			method = 0x0;
			pVVar5 = (VirtualInvokeData *)func_0x025e35b8(pSVar4);
		LAB_026e3784:
			plVar6 = (long *)(*pVVar5.methodPtr)(pSVar4,pVVar5.method);
			fVar15 = 3.4028235e+38;
		LAB_026e37b8:
			lVar9 = *plVar6;
			uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
			if (uVar10 != 0) {
				piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar12 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar7 = (undefined8 *)(lVar9 + (long)*piVar12 * 0x10 + 0x138);
						goto LAB_026e3804;
					}
					uVar10 = uVar10 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar10 != 0);
			}
			method = 0x0;
			puVar7 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_026e3804:
			uVar10 = (*(code *)*puVar7)(plVar6,puVar7[1]);
			if ((uVar10 & 1) != 0) {
				lVar9 = *plVar6;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_Vector3__c **)(piVar12 + -2) == System_Collections_Generic_IEnumerator<Vector3>_TypeInfo) {
							puVar7 = (undefined8 *)(lVar9 + (long)*piVar12 * 0x10 + 0x138);
							goto LAB_026e3860;
						}
						uVar10 = uVar10 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar10 != 0);
				}
				method = 0x0;
				puVar7 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_026e3860:
				p.x = (*(code *)*puVar7)(plVar6,puVar7[1]);
				WStack_c0.hx.y = (b.hx).y;
				WStack_c0.hx.z = (b.hx).z;
				WStack_c0._16_8_ = *(undefined8 *)&(b.c).z;
				WStack_c0._40_8_ = *(undefined8 *)&(b.hy).z;
				WStack_c0.hy.x = (b.hy).x;
				WStack_c0.hy.y = (b.hy).y;
				WStack_c0.c.x = (b.c).x;
				WStack_c0.c.y = (b.c).y;
				WStack_c0.name = b.name;
				p.y = (undefined4)uVar11;
				p.z = SUB84(pSVar14,0);
				pSVar14 = ((ulong)pSVar14 & 0xffffffff);
				uVar11 = uVar11 & 0xffffffff;
				fVar13 = Wardraft_CargoPlane_StationClearance.PointRect(p,&WStack_c0,method_00);
				if (fVar13 <= fVar15) {
					fVar15 = fVar13;
				}
				goto LAB_026e37b8;
			}
			if (plVar6 != (long *)0x0) {
				lVar9 = *plVar6;
				uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar11 != 0) {
					piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar12 + -2) == System_IDisposable_TypeInfo) {
							puVar7 = (undefined8 *)(lVar9 + (long)*piVar12 * 0x10 + 0x138);
							goto LAB_026e38e4;
						}
						uVar11 = uVar11 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar11 != 0);
				}
				method = 0x0;
				puVar7 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_026e38e4:
				(*(code *)*puVar7)(plVar6,puVar7[1]);
			}
			WStack_f0.hx.y = (b.hx).y;
			WStack_f0.hx.z = (b.hx).z;
			uVar11 = *(ulong *)&(b.c).z;
			WStack_f0._40_8_ = *(undefined8 *)&(b.hy).z;
			WStack_f0.hy.x = (b.hy).x;
			WStack_f0.hy.y = (b.hy).y;
			WStack_f0.c.x = (b.c).x;
			WStack_f0.c.y = (b.c).y;
			pSVar14 = b.name;
			WStack_f0.name = pSVar14;
			WStack_f0._16_8_ = uVar11;
			pSVar4 = Wardraft_CargoPlane_StationClearance.Samples(&WStack_f0,0xc,method);
			if (pSVar4 != null) {
				pSVar8 = pSVar4.klass;
				uVar2._0_1_ = (pSVar8._2).rank;
				uVar2._1_1_ = (pSVar8._2).minimumAlignment;
				uVar10 = (ulong)uVar2;
				if (uVar10 != 0) {
					piVar12 = &((pSVar8._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == System_Collections_Generic_IEnumerable<Vector3>_TypeInfo) {
							pVVar5 = pSVar8.vtable + *piVar12;
							goto LAB_026e3964;
						}
						uVar10 = uVar10 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar10 != 0);
				}
				method = 0x0;
				pVVar5 = (VirtualInvokeData *)func_0x025e35b8(pSVar4);
		LAB_026e3964:
				plVar6 = (long *)(*pVVar5.methodPtr)(pSVar4,pVVar5.method);
		LAB_026e3978:
				lVar9 = *plVar6;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar12 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar7 = (undefined8 *)(lVar9 + (long)*piVar12 * 0x10 + 0x138);
							goto LAB_026e39c4;
						}
						uVar10 = uVar10 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar10 != 0);
				}
				method = 0x0;
				puVar7 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_026e39c4:
				uVar10 = (*(code *)*puVar7)(plVar6,puVar7[1]);
				if ((uVar10 & 1) != 0) {
					lVar9 = *plVar6;
					uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar10 != 0) {
						piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_Vector3__c **)(piVar12 + -2) == System_Collections_Generic_IEnumerator<Vector3>_TypeInfo) {
								puVar7 = (undefined8 *)(lVar9 + (long)*piVar12 * 0x10 + 0x138);
								goto LAB_026e3a20;
							}
							uVar10 = uVar10 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar10 != 0);
					}
					method = 0x0;
					puVar7 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_026e3a20:
					p_00.x = (*(code *)*puVar7)(plVar6,puVar7[1]);
					WStack_120.hx.y = (a.hx).y;
					WStack_120.hx.z = (a.hx).z;
					WStack_120._16_8_ = *(undefined8 *)&(a.c).z;
					WStack_120._40_8_ = *(undefined8 *)&(a.hy).z;
					WStack_120.hy.x = (a.hy).x;
					WStack_120.hy.y = (a.hy).y;
					WStack_120.c.x = (a.c).x;
					WStack_120.c.y = (a.c).y;
					WStack_120.name = a.name;
					p_00.y = (undefined4)uVar11;
					p_00.z = SUB84(pSVar14,0);
					pSVar14 = ((ulong)pSVar14 & 0xffffffff);
					uVar11 = uVar11 & 0xffffffff;
					fVar13 = Wardraft_CargoPlane_StationClearance.PointRect(p_00,&WStack_120,method_01);
					if (fVar13 <= fVar15) {
						fVar15 = fVar13;
					}
					goto LAB_026e3978;
				}
				if (plVar6 != (long *)0x0) {
					lVar9 = *plVar6;
					uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar11 != 0) {
						piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar12 + -2) == System_IDisposable_TypeInfo) {
								puVar7 = (undefined8 *)(lVar9 + (long)*piVar12 * 0x10 + 0x138);
								goto LAB_026e3aa8;
							}
							uVar11 = uVar11 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar11 != 0);
					}
					method = 0x0;
					puVar7 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_026e3aa8:
					(*(code *)*puVar7)(plVar6,puVar7[1]);
				}
				fVar13 = fVar15;
				if (0.0 < fVar15) {
					WStack_150.hx.y = (a.hx).y;
					WStack_150.hx.z = (a.hx).z;
					WStack_150._16_8_ = *(undefined8 *)&(a.c).z;
					WStack_150._40_8_ = *(undefined8 *)&(a.hy).z;
					WStack_150.hy.x = (a.hy).x;
					WStack_150.hy.y = (a.hy).y;
					WStack_150.c.x = (a.c).x;
					WStack_150.c.y = (a.c).y;
					WStack_150.name = a.name;
					WStack_180.hx.y = (b.hx).y;
					WStack_180.hx.z = (b.hx).z;
					WStack_180._16_8_ = *(undefined8 *)&(b.c).z;
					WStack_180._40_8_ = *(undefined8 *)&(b.hy).z;
					WStack_180.hy.x = (b.hy).x;
					WStack_180.hy.y = (b.hy).y;
					WStack_180.c.x = (b.c).x;
					WStack_180.c.y = (b.c).y;
					WStack_180.name = b.name;
					bVar3 = Wardraft_CargoPlane_StationClearance.SegmentsCross(&WStack_150,&WStack_180,method);
					fVar13 = 0.0;
					if (!bVar3) {
						fVar13 = fVar15;
					}
				}
				return fVar13;
			}
		}
		ThrowNullReferenceException();
	}

	private static bool SegmentsCross(StationClearance.Rect3 a, StationClearance.Rect3 b)
	{
		ulong uVar1;
		bool bVar2;
		long lVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		uint uVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		ulong uVar6;
		long lVar7;
		float *pfVar8;
		ulong uVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		float fVar13;
		float fVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		float fVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		float fVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		UnityEngine_Vector3_o p;
		undefined1 auVar44 [16];
		Wardraft_CargoPlane_StationClearance_Rect3_o WStack_a0;

		fVar10 = (b.hx).x;
		fVar13 = (b.hx).y;
		fVar14 = (b.hy).y;
		fVar19 = (b.hy).z;
		fVar26 = (b.hx).z;
		fVar33 = (b.hy).x;
		fVar42 = fVar13 * fVar19 - fVar26 * fVar14;
		fVar19 = fVar26 * fVar33 - fVar10 * fVar19;
		fVar13 = fVar10 * fVar14 - fVar13 * fVar33;
		fVar10 = fVar13 * fVar13 + fVar42 * fVar42 + fVar19 * fVar19;
		if (fVar10 < 1e-12) {
			return false;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar10 = SQRT(fVar10);
		if (fVar10 <= 1e-05) {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar42 = (pUVar5.zeroVector).x;
			fVar19 = (pUVar5.zeroVector).y;
			fVar13 = (pUVar5.zeroVector).z;
		}
		else {
			fVar42 = fVar42 / fVar10;
			fVar19 = fVar19 / fVar10;
			fVar13 = fVar13 / fVar10;
		}
		auVar44 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
		method_00 = auVar44._8_8_;
		lVar3 = auVar44._0_8_;
		uVar4 = (uint)*(ulong *)(lVar3 + 0x18);
		if (uVar4 != 0) {
			uVar11 = (a.c).x;
			uVar12 = (a.c).y;
			fVar10 = (a.c).z;
			uVar15 = (a.hx).x;
			uVar17 = (a.hx).y;
			fVar14 = (a.hx).z;
			uVar27 = (a.hy).x;
			uVar30 = (a.hy).y;
			fVar26 = (a.hy).z;
			*(ulong *)(lVar3 + 0x20) = CONCAT44(((float)uVar12 - (float)uVar17) - (float)uVar30, ((float)uVar11 - (float)uVar15) - (float)uVar27);
			*(float *)(lVar3 + 0x28) = (fVar10 - fVar14) - fVar26;
			if (uVar4 != 1) {
				fVar10 = (a.c).z;
				fVar14 = (a.hx).z;
				uVar20 = (a.c).x;
				uVar23 = (a.c).y;
				uVar28 = (a.hx).x;
				uVar31 = (a.hx).y;
				fVar26 = (a.hy).z;
				uVar34 = (a.hy).x;
				uVar37 = (a.hy).y;
				*(ulong *)(lVar3 + 0x2c) = CONCAT44(((float)uVar23 + (float)uVar31) - (float)uVar37, ((float)uVar20 + (float)uVar28) - (float)uVar34);
				*(float *)(lVar3 + 0x34) = (fVar10 + fVar14) - fVar26;
				if (2 < uVar4) {
					fVar10 = (a.c).z;
					fVar14 = (a.hx).z;
					uVar21 = (a.c).x;
					uVar24 = (a.c).y;
					uVar29 = (a.hx).x;
					uVar32 = (a.hx).y;
					fVar26 = (a.hy).z;
					uVar35 = (a.hy).x;
					uVar38 = (a.hy).y;
					*(ulong *)(lVar3 + 0x38) = CONCAT44((float)uVar24 + (float)uVar32 + (float)uVar38, (float)uVar21 + (float)uVar29 + (float)uVar35);
					*(float *)(lVar3 + 0x40) = fVar10 + fVar14 + fVar26;
					if (uVar4 != 3) {
						fVar10 = (a.c).z;
						fVar14 = (a.hx).z;
						uVar16 = (a.c).x;
						uVar18 = (a.c).y;
						uVar22 = (a.hx).x;
						uVar25 = (a.hx).y;
						fVar26 = (a.hy).z;
						uVar36 = (a.hy).x;
						uVar39 = (a.hy).y;
						uVar6 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
						*(ulong *)(lVar3 + 0x44) = CONCAT44(((float)uVar18 - (float)uVar25) + (float)uVar39, ((float)uVar16 - (float)uVar22) + (float)uVar36);
						*(float *)(lVar3 + 0x4c) = (fVar10 - fVar14) + fVar26;
						if (uVar6 != 0) {
							pfVar8 = (float *)(lVar3 + 0x28);
							uVar9 = 0;
							do {
								uVar1 = uVar9 + 1;
								uVar4 = (uint)uVar1 & 3;
								if ((uint)uVar6 <= uVar4) break;
								fVar14 = pfVar8[-2];
								fVar26 = pfVar8[-1];
								lVar7 = lVar3 + (ulong)uVar4 * 0xc;
								fVar10 = (b.c).x;
								fVar41 = (b.c).y;
								fVar33 = *pfVar8;
								fVar43 = (b.c).z;
								fVar40 = fVar13 * (fVar33 - fVar43) + fVar42 * (fVar14 - fVar10) + fVar19 * (fVar26 - fVar41);
								fVar10 = fVar13 * (*(float *)(lVar7 + 0x28) - fVar43) + fVar42 * (*(float *)(lVar7 + 0x20) - fVar10) + fVar19 * (*(float *)(lVar7 + 0x24) - fVar41);
								if (fVar40 * fVar10 <= 0.0) {
									fVar10 = fVar40 - fVar10;
									if (fVar10 <= 1e-09) {
										fVar10 = 1e-09;
									}
									fVar40 = fVar40 / fVar10;
									WStack_a0.hx.y = (b.hx).y;
									WStack_a0.hx.z = (b.hx).z;
									WStack_a0._16_8_ = *(undefined8 *)&(b.c).z;
									WStack_a0._40_8_ = *(undefined8 *)&(b.hy).z;
									WStack_a0.hy.x = (b.hy).x;
									WStack_a0.hy.y = (b.hy).y;
									WStack_a0.c.x = (b.c).x;
									WStack_a0.c.y = (b.c).y;
									WStack_a0.name = b.name;
									bVar2 = fVar40 < 0.0;
									if (1.0 < fVar40) {
										fVar40 = 1.0;
									}
									if (bVar2) {
										fVar40 = 0.0;
									}
									p.x = fVar14 + (*(float *)(lVar7 + 0x20) - fVar14) * fVar40;
									p.y = fVar26 + (*(float *)(lVar7 + 0x24) - fVar26) * fVar40;
									p.z = fVar33 + (*(float *)(lVar7 + 0x28) - fVar33) * fVar40;
									fVar10 = Wardraft_CargoPlane_StationClearance.PointRect(p,&WStack_a0,method_00);
									method_00 = extraout_x1;
									if (fVar10 < 0.0001) {
										return true;
									}
								}
								if (uVar9 == 3) {
									return false;
								}
								uVar6 = (ulong)*(uint *)(lVar3 + 0x18);
								pfVar8 = pfVar8 + 3;
								uVar9 = uVar1;
							} while (uVar1 < uVar6);
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static float ProjectorDistance(Vector3 local, float emitterY, float coneTopY, float coneR0, float coneR1)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		fVar2 = local.y;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar4 = SQRT(local.x * local.x + local.z * local.z);
		if ((fVar2 < emitterY + -0.01) || (coneTopY + 0.01 < fVar2)) {
			fVar1 = coneTopY;
			if (fVar2 <= coneTopY) {
				fVar1 = fVar2;
			}
			if (fVar2 < emitterY) {
				fVar1 = emitterY;
			}
			fVar3 = coneTopY - emitterY;
			if (coneTopY - emitterY <= 0.0001) {
				fVar3 = 0.0001;
			}
			fVar3 = (fVar1 - emitterY) / fVar3;
			if (fVar3 < 0.0) {
				fVar3 = 0.0;
			}
			if (fVar3 <= 0.0) {
				fVar3 = 0.0;
			}
			fVar3 = fVar4 - ((coneR1 - coneR0) * fVar3 + coneR0);
			if (fVar3 <= 0.0) {
				fVar3 = 0.0;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar1 = SQRT((fVar2 - fVar1) * (fVar2 - fVar1) + fVar3 * fVar3);
		}
		else {
			fVar1 = (fVar2 - emitterY) / (coneTopY - emitterY);
			if (fVar1 < 0.0) {
				fVar1 = 0.0;
			}
			fVar1 = ABS(fVar4 - ((coneR1 - coneR0) * fVar1 + coneR0)) * 0.85;
		}
		if (0.175 <= fVar2) {
			fVar3 = 0.0;
			if (emitterY < fVar2) {
				fVar3 = fVar2 - emitterY;
			}
		}
		else {
			fVar3 = 0.175 - fVar2;
		}
		fVar4 = fVar4 + -0.135;
		if (fVar4 <= 0.0) {
			fVar4 = 0.0;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar2 = SQRT(fVar4 * fVar4 + fVar3 * fVar3);
		if (fVar2 <= fVar1) {
			fVar1 = fVar2;
		}
		return fVar1;
	}

	public static StationClearance.Result Check(Transform frame, Transform stats, float holoY, float holoRadius, float holoHalfH, float emitterY, float coneTopY, float coneR0, float coneR1, Bounds mirrorZone, float minGap = 0.02)
	{
		byte bVar1;
		byte bVar2;
		ushort uVar3;
		uint uVar4;
		MethodInfo *pMVar5;
		Il2CppObject *pIVar6;
		Il2CppObject *str0;
		undefined1 uVar7;
		bool bVar8;
		Wardraft_CargoPlane_StationClearance_Result_o *this;
		System_Collections_Generic_List_StationClearance_Rect3__o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		UnityEngine_Collider_array *pUVar9;
		UnityEngine_Object_o *x;
		System_Collections_Generic_IEnumerable_Vector3__o *pSVar10;
		VirtualInvokeData *pVVar11;
		long *plVar12;
		undefined8 *puVar13;
		UnityEngine_Transform_o *pUVar14;
		MethodInfo *method_00;
		System_String_o *pSVar15;
		System_String_o *pSVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		ulong uVar18;
		System_Object_array *pSVar19;
		System_Collections_Generic_IEnumerable_Vector3__c *pSVar20;
		long lVar21;
		System_String_c *pSVar22;
		ulong uVar23;
		int *piVar24;
		ulong uVar25;
		UnityEngine_Object_o *x_00;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o point_01;
		UnityEngine_Quaternion_o rotation;
		undefined1 auVar33 [16];
		float fStack_2c8;
		float fStack_2c4;
		float fStack_2c0;
		float fStack_2bc;
		System_String_o *pSStack_2b8;
		Wardraft_CargoPlane_StationClearance_Rect3_o WStack_2a0;
		Wardraft_CargoPlane_StationClearance_Rect3_o WStack_270;
		Wardraft_CargoPlane_StationClearance_Rect3_o WStack_240;
		System_Collections_Generic_List_Enumerator_T__o SStack_210;
		undefined1 auStack_1f8 [16];
		ulong uStack_1e8;
		undefined1 auStack_1e0 [16];
		undefined1 auStack_1d0 [8];
		ulong uStack_1c8;
		ulong uStack_1c0;
		undefined1 auStack_1b8 [8];
		ulong uStack_1b0;
		System_Collections_Generic_List_Enumerator_T__o SStack_1a0;
		undefined1 auStack_188 [8];
		ulong uStack_180;
		ulong uStack_178;
		undefined1 auStack_170 [8];
		ulong uStack_168;
		System_Collections_Generic_List_T__o *pSStack_160;
		undefined8 uStack_158;
		System_String_o *pSStack_150;
		System_Collections_Generic_List_Enumerator_T__o SStack_140;
		undefined2 uStack_124;
		undefined1 uStack_122;
		undefined1 auStack_120 [8];
		ulong uStack_118;
		ulong uStack_110;
		UnityEngine_Vector3_o aUStack_108 [2];
		System_Collections_Generic_List_Enumerator_T__o SStack_f0;
		undefined1 auStack_d8 [8];
		undefined8 uStack_d0;
		ulong uStack_c8;
		undefined1 auStack_c0 [8];
		undefined8 uStack_b8;
		Wardraft_CargoPlane_StationClearance_Result_o *pWStack_b0;
		ulong uStack_a8;

		pWStack_b0 = 0x0;
		aUStack_108[0].z = 0.0;
		uStack_124 = 0;
		uStack_122 = 0;
		SStack_140._index = 0;
		SStack_140._version = 0;
		SStack_140._list = 0x0;
		SStack_140._current = 0x0;
		uStack_158._0_4_ = 0;
		uStack_158._4_4_ = 0;
		pSStack_160 = 0x0;
		pSStack_150 = 0x0;
		uStack_1b0 = 0;
		uStack_c8 = 0;
		uStack_d0 = 0;
		uStack_b8 = 0;
		auStack_c0 = (undefined1  [8])0x0;
		SStack_f0._index = 0;
		SStack_f0._version = 0;
		SStack_f0._list = 0x0;
		auStack_d8 = (undefined1  [8])0x0;
		SStack_f0._current = 0x0;
		uStack_118 = 0;
		auStack_120._0_4_ = 0.0;
		auStack_120._4_4_ = 0.0;
		aUStack_108[0].x = 0.0;
		aUStack_108[0].y = 0.0;
		uStack_110 = 0;
		uStack_178 = 0;
		uStack_180 = 0;
		uStack_168 = 0;
		auStack_170._0_4_ = 0.0;
		auStack_170._4_4_ = 0.0;
		SStack_1a0._index = 0;
		SStack_1a0._version = 0;
		SStack_1a0._list = 0x0;
		auStack_188._0_4_ = 0.0;
		auStack_188._4_4_ = 0.0;
		SStack_1a0._current = 0x0;
		uStack_1c8 = 0;
		auStack_1d0._0_4_ = 0.0;
		auStack_1d0._4_4_ = 0.0;
		auStack_1b8._0_4_ = 0.0;
		auStack_1b8._4_4_ = 0.0;
		uStack_1c0 = 0;
		uStack_a8 = (ulong)(uint)minGap;
		auVar33 = func_0x02600c80(Wardraft_CargoPlane_StationClearance_Result_TypeInfo);
		this = auVar33._0_8_;
		Wardraft_CargoPlane_StationClearance_Result.ctor(this,auVar33._8_8_);
		pWStack_b0 = this;
		func_0x026009b8(&pWStack_b0,this);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		__this_00 = Wardraft_CargoPlane_StationClearance.Rects(frame,stats,true,method);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<Collider>__ctor__);
		if (frame != null) {
			UVar31 = UnityEngine_Transform.get_position(frame);
			pSVar16 = 0x0;
			pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar32.x = UVar31.x + (pUVar17.upVector).x * 0.5;
			UVar32.y = UVar31.y + (pUVar17.upVector).y * 0.5;
			UVar32.z = UVar31.z + (pUVar17.upVector).z * 0.5;
			uVar23 = (ulong)(uint)UVar32.z;
			pUVar9 = UnityEngine_Physics.OverlapSphere(UVar32,2.2,-1,1);
			if (pUVar9 != null) {
				if (0 < (int)pUVar9.Length) {
					uVar25 = 0;
					uVar18 = pUVar9.Length & 0xffffffff;
					do {
						x_00 = pUVar9[uVar25];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar16 = 0x0;
						bVar8 = UnityEngine_Object.op_Equality(x_00,null);
						if (!bVar8) {
							if (x_00 == null) goto LAB_026e5304;
							bVar8 = UnityEngine_Collider.get_isTrigger(x_00);
							if (!bVar8) {
								x =  UnityEngine_Collider.get_attachedRigidbody(x_00);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								pSVar16 = 0x0;
								bVar8 = UnityEngine_Object.op_Inequality(x,null);
								pMVar5 = Method_System_Collections_Generic_List<Collider>_Add__;
								if (!bVar8) {
									if (__this_01 == null) goto LAB_026e5304;
									pSVar19 = __this_01._items;
									__this_01._version = __this_01._version + 1;
									if (pSVar19 == null) goto LAB_026e5304;
									uVar4 = __this_01._size;
									if (uVar4 < (uint)pSVar19.Length) {
										__this_01._size = uVar4 + 1;
										pSVar19[(int)uVar4] = x_00;
										func_0x026009b8(pSVar19.m_Items + (int)uVar4,x_00);
									}
									else {
										pSVar16 = *(System_String_o **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<object>.AddWithResize(__this_01,x_00,pSVar16);
									}
								}
							}
						}
						uVar4 = (uint)pUVar9.Length;
						uVar18 = (ulong)uVar4;
						uVar25 = uVar25 + 1;
					} while ((long)uVar25 < (long)(int)uVar4);
				}
				if (((__this_01 != null) && (pWStack_b0 != null)) && (pWStack_b0.obstacles = __this_01._size + 3, __this_00 != null)) {
					System_Collections_Generic_List<StationClearance_Rect3>.GetEnumerator(&SStack_210,__this_00,  Method_System_Collections_Generic_List<StationClearance_Rect3>_GetEnumerator__);
					SStack_f0._index = SStack_210._index;
					SStack_f0._version = SStack_210._version;
					SStack_f0._list = SStack_210._list;
					auStack_d8 = (undefined1  [8])auStack_1f8._0_8_;
					SStack_f0._current = SStack_210._current;
					uStack_c8 = uStack_1e8;
					uStack_d0 = auStack_1f8._8_8_;
					uStack_b8 = auStack_1e0._8_8_;
					auStack_c0 = (undefined1  [8])auStack_1e0._0_8_;
		LAB_026e4778:
					do {
						bVar8 = System_Collections_Generic_List_Enumerator<StationClearance_Rect3>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<StationClearance_Rect3>_MoveNext__);
						str0 = SStack_f0._current;
						if (!bVar8) {
							System_Collections_Generic_List_Enumerator<StationClearance_Rect3>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<StationClearance_Rect3>_Dispose__);
							return pWStack_b0;
						}
						uVar7 = uStack_b8._4_1_;
						aUStack_108[0].z = (float)uStack_b8;
						uStack_118 = uStack_d0;
						auStack_120._0_4_ = auStack_d8._0_4_;
						auStack_120._4_4_ = auStack_d8._4_4_;
						aUStack_108[0].x = (float)auStack_c0._0_4_;
						aUStack_108[0].y = (float)auStack_c0._4_4_;
						uStack_110 = uStack_c8;
						uStack_124 = uStack_b8._5_2_;
						uStack_122 = uStack_b8._7_1_;
					} while ((uStack_b8 & 0x100000000) == 0);
					pWStack_b0.buttons = pWStack_b0.buttons + 1;
					pSStack_2b8 = "";
					WStack_240.c.z = (float)(undefined4)uStack_d0;
					WStack_240.hx.x = (float)uStack_d0._4_4_;
					WStack_240.c.x = (float)auStack_d8._0_4_;
					WStack_240.c.y = (float)auStack_d8._4_4_;
					WStack_240.hy.x = (float)auStack_c0._0_4_;
					WStack_240.hy.y = (float)auStack_c0._4_4_;
					WStack_240.hx.y = (float)(undefined4)uStack_c8;
					WStack_240.hx.z = (float)uStack_c8._4_4_;
					WStack_240.hy.z = (float)uStack_b8;
					WStack_240.name = SStack_f0._current;
					WStack_240.button = (bool)uStack_b8._4_1_;
					WStack_240._47_1_ = uStack_b8._7_1_;
					WStack_240._45_2_ = uStack_b8._5_2_;
					uVar25 = uStack_c8;
					pSVar10 = Wardraft_CargoPlane_StationClearance.Samples(&WStack_240,0xc,pSVar16);
					pSVar20 = pSVar10.klass;
					uVar3._0_1_ = (pSVar20._2).rank;
					uVar3._1_1_ = (pSVar20._2).minimumAlignment;
					uVar18 = (ulong)uVar3;
					if (uVar18 != 0) {
						piVar24 = &((pSVar20._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar24 + -2)).interfaceType == System_Collections_Generic_IEnumerable<Vector3>_TypeInfo) {
								pVVar11 = pSVar20.vtable + *piVar24;
								goto LAB_026e4884;
							}
							uVar18 = uVar18 - 1;
							piVar24 = piVar24 + 4;
						} while (uVar18 != 0);
					}
					pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pSVar10,System_Collections_Generic_IEnumerable<Vector3>_TypeInfo,0);
		LAB_026e4884:
					plVar12 = (long *)(*pVVar11.methodPtr)(pSVar10,pVVar11.method);
					fStack_2c4 = 3.4028235e+38;
					fStack_2c0 = 3.4028235e+38;
					fStack_2bc = 3.4028235e+38;
					fStack_2c8 = 3.4028235e+38;
					do {
						fVar27 = (float)uVar25;
						fVar29 = (float)uVar23;
						lVar21 = *plVar12;
						uVar23 = (ulong)*(ushort *)(lVar21 + 0x12e);
						if (uVar23 != 0) {
							piVar24 = (int *)(*(long *)(lVar21 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar24 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar13 = (undefined8 *)(lVar21 + (long)*piVar24 * 0x10 + 0x138);
									goto LAB_026e4900;
								}
								uVar23 = uVar23 - 1;
								piVar24 = piVar24 + 4;
							} while (uVar23 != 0);
						}
						puVar13 = (undefined8 *)func_0x025e35b8(plVar12,System_Collections_IEnumerator_TypeInfo,0);
		LAB_026e4900:
						uVar23 = (*(code *)*puVar13)(plVar12,puVar13[1]);
						if ((uVar23 & 1) == 0) goto LAB_026e4e30;
						lVar21 = *plVar12;
						uVar23 = (ulong)*(ushort *)(lVar21 + 0x12e);
						if (uVar23 != 0) {
							piVar24 = (int *)(*(long *)(lVar21 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_Vector3__c **)(piVar24 + -2) == System_Collections_Generic_IEnumerator<Vector3>_TypeInfo) {
									puVar13 = (undefined8 *)(lVar21 + (long)*piVar24 * 0x10 + 0x138);
									goto LAB_026e4964;
								}
								uVar23 = uVar23 - 1;
								piVar24 = piVar24 + 4;
							} while (uVar23 != 0);
						}
						puVar13 = (undefined8 *) func_0x025e35b8(plVar12,System_Collections_Generic_IEnumerator<Vector3>_TypeInfo,0);
		LAB_026e4964:
						UVar31.x = (float)(*(code *)*puVar13)(plVar12,puVar13[1]);
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_210,__this_01,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
						SStack_140._index = SStack_210._index;
						SStack_140._version = SStack_210._version;
						SStack_140._list = SStack_210._list;
						SStack_140._current = SStack_210._current;
		LAB_026e49b0:
						bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
						pIVar6 = SStack_140._current;
						if (bVar8) {
							bVar8 = System_String.StartsWith(str0,"Open");
							if (bVar8) goto code_r0x026e49dc;
							goto LAB_026e4a0c;
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
						position.y = fVar27;
						position.x = UVar31.x;
						position.z = fVar29;
						UVar32 = UnityEngine_Transform.InverseTransformPoint(frame,position);
						fVar27 = Wardraft_CargoPlane_StationClearance.ProjectorDistance(UVar32,emitterY,coneTopY,coneR0,coneR1,method_00);
						if (fVar27 <= fStack_2c0) {
							fStack_2c0 = fVar27;
						}
						if (((System_Math_TypeInfo._2).cctor_finished == 0) && (func_0x02600b6c(), cRam0000000005e09064 == '\0')) {
							func_0x02600a0c(&System_Math_TypeInfo);
							cRam0000000005e09064 = '\x01';
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar27 = ABS(UVar32.y - holoY) - holoHalfH;
						if (fVar27 <= 0.0) {
							fVar27 = 0.0;
						}
						fVar26 = SQRT(UVar32.x * UVar32.x + UVar32.z * UVar32.z) - holoRadius;
						if (fVar26 <= 0.0) {
							fVar26 = 0.0;
						}
						fVar28 = (mirrorZone.m_Center).y;
						fVar27 = SQRT(fVar27 * fVar27 + fVar26 * fVar26);
						if (fVar27 <= fStack_2c4) {
							fStack_2c4 = fVar27;
						}
						point_00.y = fVar28;
						point_00.x = UVar31.x;
						point_00.z = fVar29;
						uVar23 = (ulong)(uint)fVar29;
						bVar8 = UnityEngine_Bounds.Contains(mirrorZone,point_00);
						fVar27 = 0.0;
						if (!bVar8) {
							point_01.y = fVar28;
							point_01.x = UVar31.x;
							point_01.z = fVar29;
							uVar23 = (ulong)(uint)fVar29;
							fVar27 = UnityEngine_Bounds.SqrDistance(mirrorZone,point_01);
							fVar27 = SQRT(fVar27);
						}
						if (fVar27 <= fStack_2c8) {
							fStack_2c8 = fVar27;
						}
						uVar25 = (ulong)(uint)fStack_2c8;
					} while( true );
				}
			}
		}
		LAB_026e5304:
		ThrowNullReferenceException();
		LAB_026e4e30:
		if (plVar12 != (long *)0x0) {
			lVar21 = *plVar12;
			uVar23 = (ulong)*(ushort *)(lVar21 + 0x12e);
			if (uVar23 != 0) {
				piVar24 = (int *)(*(long *)(lVar21 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar24 + -2) == System_IDisposable_TypeInfo) {
						puVar13 = (undefined8 *)(lVar21 + (long)*piVar24 * 0x10 + 0x138);
						goto LAB_026e4e9c;
					}
					uVar23 = uVar23 - 1;
					piVar24 = piVar24 + 4;
				} while (uVar23 != 0);
			}
			puVar13 = (undefined8 *)func_0x025e35b8(plVar12,System_IDisposable_TypeInfo,0);
		LAB_026e4e9c:
			(*(code *)*puVar13)(plVar12,puVar13[1]);
		}
		if (0 < __this_01._size) {
			pSVar16 = System_String.Concat(str0," - collider '",pSStack_2b8, "'");
			Wardraft_CargoPlane_StationClearance.<Check>g__Note_9_0(fStack_2bc,pSVar16,&pWStack_b0);
		}
		pSVar16 = System_String.Concat(str0," - projector");
		Wardraft_CargoPlane_StationClearance.<Check>g__Note_9_0(fStack_2c0,pSVar16,&pWStack_b0);
		pSVar16 = System_String.Concat(str0," - gun hologram");
		Wardraft_CargoPlane_StationClearance.<Check>g__Note_9_0(fStack_2c4,pSVar16,&pWStack_b0);
		pSVar16 = 0x0;
		pSVar15 = System_String.Concat(str0," - mirror zone");
		Wardraft_CargoPlane_StationClearance.<Check>g__Note_9_0(fStack_2c8,pSVar15,&pWStack_b0);
		System_Collections_Generic_List<StationClearance_Rect3>.GetEnumerator(&SStack_210,__this_00,  Method_System_Collections_Generic_List<StationClearance_Rect3>_GetEnumerator__);
		SStack_1a0._index = SStack_210._index;
		SStack_1a0._version = SStack_210._version;
		SStack_1a0._list = SStack_210._list;
		auStack_188 = (undefined1  [8])auStack_1f8._0_8_;
		SStack_1a0._current = SStack_210._current;
		uStack_178 = uStack_1e8;
		uStack_180 = auStack_1f8._8_8_;
		uStack_168 = auStack_1e0._8_8_;
		auStack_170 = (undefined1  [8])auStack_1e0._0_8_;
		uVar23 = auStack_1f8._8_8_;
		LAB_026e4f90:
		bVar8 = System_Collections_Generic_List_Enumerator<StationClearance_Rect3>.MoveNext(&SStack_1a0,  Method_System_Collections_Generic_List_Enumerator<StationClearance_Rect3>_MoveNext__);
		pIVar6 = SStack_1a0._current;
		if (bVar8) {
			uStack_1c8 = uStack_180;
			auStack_1d0._0_4_ = auStack_188._0_4_;
			auStack_1d0._4_4_ = auStack_188._4_4_;
			auStack_1b8._0_4_ = auStack_170._0_4_;
			auStack_1b8._4_4_ = auStack_170._4_4_;
			uStack_1c0 = uStack_178;
			uStack_1b0 = uStack_168;
			pSVar16 = 0x0;
			bVar8 = System_String.op_Equality(SStack_1a0._current,str0);
			if ((!bVar8) && (bVar8 = Wardraft_CargoPlane_StationClearance.SameButton(pIVar6,str0,pSVar16), !bVar8)) {
				bVar8 = System_String.op_Equality(str0,"OpenBtn");
				if (bVar8) {
					pSVar16 = 0x0;
					bVar8 = System_String.op_Equality(pIVar6,"OpenBackdrop");
					if (bVar8) goto LAB_026e4f90;
				}
				pWStack_b0.pairs = pWStack_b0.pairs + 1;
				pSVar16 = pIVar6;
				pSVar15 = System_String.Concat(str0," - ",pIVar6);
				WStack_270.c.z = (float)(undefined4)uStack_118;
				WStack_270.hx.x = (float)uStack_118._4_4_;
				WStack_270.c.x = (float)auStack_120._0_4_;
				WStack_270.c.y = (float)auStack_120._4_4_;
				WStack_270.hy.x = aUStack_108[0].x;
				WStack_270.hy.y = aUStack_108[0].y;
				WStack_270.hx.y = (float)(undefined4)uStack_110;
				WStack_270.hx.z = (float)uStack_110._4_4_;
				WStack_270.hy.z = aUStack_108[0].z;
				WStack_270.name = str0;
				WStack_2a0.hy.z = (float)(undefined4)uStack_1b0;
				WStack_2a0.button = (bool)uStack_1b0._4_1_;
				WStack_2a0._45_3_ = uStack_1b0._5_3_;
				WStack_2a0.c.z = (float)(undefined4)uStack_1c8;
				WStack_2a0.hx.x = (float)uStack_1c8._4_4_;
				WStack_2a0.c.x = (float)auStack_1d0._0_4_;
				WStack_2a0.c.y = (float)auStack_1d0._4_4_;
				WStack_2a0.hy.x = (float)auStack_1b8._0_4_;
				WStack_2a0.hy.y = (float)auStack_1b8._4_4_;
				WStack_2a0.hx.y = (float)(undefined4)uStack_1c0;
				WStack_2a0.hx.z = (float)uStack_1c0._4_4_;
				WStack_2a0.name = pIVar6;
				WStack_270.button = (bool)uVar7;
				WStack_270._47_1_ = uStack_122;
				WStack_270._45_2_ = uStack_124;
				Wardraft_CargoPlane_StationClearance.RectRect(&WStack_270,&WStack_2a0,pSVar16);
				Wardraft_CargoPlane_StationClearance.<Check>g__Note_9_0(pSVar15,&pWStack_b0);
			}
			goto LAB_026e4f90;
		}
		System_Collections_Generic_List_Enumerator<StationClearance_Rect3>.Dispose(&SStack_1a0,  Method_System_Collections_Generic_List_Enumerator<StationClearance_Rect3>_Dispose__);
		goto LAB_026e4778;
		code_r0x026e49dc:
		pSVar16 = UnityEngine_Object.get_name(pIVar6);
		bVar8 = System_String.op_Equality(pSVar16,"C_StationPedestal");
		if (!bVar8) {
		LAB_026e4a0c:
			pSVar22 = pIVar6.klass;
			bVar1 = (pSVar22._2).naturalAligment;
			bVar2 = (UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
			if (((((bVar2 <= bVar1) && ((pSVar22._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_BoxCollider_TypeInfo)) || ((bVar2 = (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment, bVar2 <= bVar1 && ((pSVar22._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_SphereCollider_TypeInfo)))) || ((bVar2 = (UnityEngine_CapsuleCollider_TypeInfo._2).naturalAligment, bVar2 <= bVar1 && ((pSVar22._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_CapsuleCollider_TypeInfo)))) || ((bVar2 = (UnityEngine_MeshCollider_TypeInfo._2).naturalAligment, bVar2 <= bVar1 && (((pSVar22._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_MeshCollider_TypeInfo && (bVar8 = UnityEngine_MeshCollider.get_convex(pIVar6), bVar8)))))) {
				pUVar14 = UnityEngine_Component.get_transform(pIVar6);
				UVar32 = UnityEngine_Transform.get_position(pUVar14);
				pUVar14 = UnityEngine_Component.get_transform(pIVar6);
				rotation = UnityEngine_Transform.get_rotation(pUVar14);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar31.y = fVar27;
				UVar31.z = fVar29;
				UVar32 = UnityEngine_Physics.ClosestPoint(UVar31,pIVar6,UVar32,rotation);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar28 = UVar32.y - fVar27;
				fVar26 = UVar32.x - UVar31.x;
				fVar30 = UVar32.z - fVar29;
				fVar26 = fVar30 * fVar30 + fVar26 * fVar26 + fVar28 * fVar28;
			}
			else {
				UnityEngine_Collider.get_bounds(&SStack_210,pIVar6);
				uStack_158._0_4_ = SStack_210._index;
				uStack_158._4_4_ = SStack_210._version;
				pSStack_160 = SStack_210._list;
				pSStack_150 = SStack_210._current;
				point.y = fVar27;
				point.x = UVar31.x;
				point.z = fVar29;
				fVar26 = UnityEngine_Bounds.SqrDistance(&pSStack_160,point);
			}
			if (SQRT(fVar26) < fStack_2bc) {
				pSStack_2b8 = UnityEngine_Object.get_name(pIVar6);
				fStack_2bc = SQRT(fVar26);
			}
		}
		goto LAB_026e49b0;
	}

	private static bool SameButton(string a, string b)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		long lVar6;
		undefined8 uVar7;
		ulong uVar8;
		ulong uVar9;
		MethodInfo *method_00;
		long lVar10;

		pSVar4 = Wardraft_CargoPlane_StationClearance.<SameButton>g__Base_10_0(a,b);
		pSVar5 = Wardraft_CargoPlane_StationClearance.<SameButton>g__Base_10_0(b,method_00);
		if (pSVar4 == pSVar5) {
			return true;
		}
		if (pSVar4 == null) {
			return false;
		}
		if (pSVar5 == null) {
			return false;
		}
		if (pSVar4._stringLength == pSVar5._stringLength) {
			puVar1 = &pSVar4._firstChar;
			puVar2 = &pSVar5._firstChar;
			lVar10 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar6 = FUN_04b9ca54(0,0,lVar10,0);
				uVar7 = FUN_04b9ca60(lVar10,0);
				uVar8 = FUN_04b9ca6c(uVar7,0);
				if (7 < uVar8) {
					lVar10 = FUN_04b9ca80(uVar7,8,0);
					while( true ) {
						uVar8 = FUN_04b9ca6c(lVar10,0);
						uVar9 = FUN_04b9ca6c(lVar6,0);
						if (uVar8 <= uVar9) {
							return *(long *)((long)puVar1 + lVar10) == *(long *)((long)puVar2 + lVar10);
						}
						uVar8 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar6), *(undefined8 *)((long)puVar2 + lVar6),0);
						if ((uVar8 & 1) != 0) break;
						lVar6 = FUN_04b9ca78(lVar6,8,0);
					}
					return false;
				}
				uVar8 = FUN_04b9ca6c(uVar7,0);
				uVar9 = FUN_04b9ca6c(lVar6,0);
				if (uVar9 < uVar8) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar6) == *(char *)((long)puVar2 + lVar6);
						if (!bVar3) {
							return bVar3;
						}
						lVar6 = FUN_04b9ca78(lVar6,1,0);
						uVar8 = FUN_04b9ca6c(uVar7,0);
						uVar9 = FUN_04b9ca6c(lVar6,0);
					} while (uVar9 < uVar8);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	public static void OpenOnFace(out float lift, out bool inside)
	{
		*lift = 0.0015;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		*inside = true;
		return;
	}

	[CompilerGenerated]
	internal static Vector3 <Rects>g__W|3_0(Vector3 l, ref StationClearance.<>c__DisplayClass3_0 )
	{
		long lVar1;
		undefined8 uStack_40;
		undefined4 uStack_38;
		undefined4 uStack_30;
		undefined4 uStack_2c;
		undefined4 uStack_28;

		lVar1 = *param_4;
		if (lVar1 != 0) {
			uStack_38 = 0;
			uStack_40 = 0;
			uStack_30 = param_1;
			uStack_2c = param_2;
			uStack_28 = param_3;
			if (pcRam0000000005e1b3c0 == (code *)0x0) {
				pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b3c0)(lVar1,&uStack_30,&uStack_40);
			return (undefined4)uStack_40;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector3 <Rects>g__D|3_1(Quaternion q, Vector3 d, ref StationClearance.<>c__DisplayClass3_0 )
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o point;

		if (*param_8 != null) {
			UnityEngine_Transform.get_rotation(*param_8);
			rotation.y = (float)param_2;
			rotation.x = (float)param_1;
			rotation.w = (float)param_4;
			rotation.z = (float)param_3;
			point.y = (float)param_6;
			point.x = (float)param_5;
			point.z = param_7;
			UnityEngine_Quaternion.op_Multiply(rotation,point);
			return 0;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <Check>g__Note|9_0(string what, float gap, ref StationClearance.<>c__DisplayClass9_0 )
	{
		uint uVar1;
		MethodInfo *pMVar2;
		long lVar3;
		Il2CppObject *arg1;
		System_String_o *item;
		System_Object_array *pSVar4;
		System_Collections_Generic_List_object__o *this;
		float fStack_24;

		lVar3 = *param_3;
		if (lVar3 != 0) {
			if (param_1 < *(float *)(lVar3 + 0x10)) {
				*(undefined8 *)(lVar3 + 0x18) = param_2;
				*(float *)(lVar3 + 0x10) = param_1;
				func_0x026009b8((undefined8 *)(lVar3 + 0x18),param_2);
			}
			if (*(float *)(param_3 + 1) <= param_1) {
				return;
			}
			if (*param_3 != 0) {
				this = *(System_Collections_Generic_List_object__o **)(*param_3 + 0x20);
				fStack_24 = param_1 * 100.0;
				arg1 = func_0x02600b74(float_TypeInfo,&fStack_24);
				item = System_String.Format("{0} {1:F1} cm",param_2,arg1);
				pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
				if (this != null) {
					pSVar4 = this._items;
					this._version = this._version + 1;
					if (pSVar4 != null) {
						uVar1 = this._size;
						if (uVar1 < (uint)pSVar4.Length) {
							this._size = uVar1 + 1;
							pSVar4[(int)uVar1] = item;
							func_0x026009b8();
							return;
						}
						System_Collections_Generic_List<object>.AddWithResize(this,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static string <SameButton>g__Base|10_0(string s)
	{
		int iVar1;
		int iVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		System_String_o **ppSVar5;
		undefined8 uVar6;
		System_String_o *pSVar7;

		iVar2 = System_String.IndexOf(s,0x28);
		if (iVar2 < 0) {
			return s;
		}
		iVar1 = s._stringLength;
		if (iVar1 < 0) {
			func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"startIndex");
			ppSVar5 = &"startIndex cannot be larger than length of string.";
		}
		else if (iVar2 < 0) {
			func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"length");
			ppSVar5 = &"Length cannot be less than zero.";
		}
		else {
			if (-1 < iVar1 - iVar2) {
				if (iVar2 == 0) {
					s = string.Empty;
				}
				else if (iVar1 != iVar2) {
					pSVar7 = func_0x026167fc(iVar2);
					FUN_04b7d82c(&pSVar7._firstChar,&s._firstChar,iVar2 << 1,0);
					return pSVar7;
				}
				return s;
			}
			func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"length");
			ppSVar5 = &"Index and length must refer to a location within the string.";
		}
		uVar6 = func_0x02600a20(ppSVar5);
		FUN_04aa2428(uVar3,uVar4,uVar6,0);
		uVar4 = func_0x02600a20(&Method_System_String_Substring__);
		FUN_02600b5c(uVar3,uVar4);
	}
}

