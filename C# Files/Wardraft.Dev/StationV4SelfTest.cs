// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class StationV4SelfTest.<>c // TypeDefIndex: 1489
{
	// Fields
	public static readonly StationV4SelfTest.<>c <>9; // 0x0
	public static Comparison<Vector2> <>9__21_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_StationV4SelfTest___c_o *this;
		Wardraft_Dev_StationV4SelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_StationV4SelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_StationV4SelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_StationV4SelfTest_<>c_TypeInfo.static_fields;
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

	internal int <Hull>b__21_0(Vector2 a, Vector2 b)
	{
		int iVar1;
		MethodInfo *method_00;
		float __this_00;
		float fStack_8;
		float fStack_4;

		__this_00 = b.x;
		fStack_4 = a.y;
		fStack_8 = a.x;
		if (fStack_8 == __this_00) {
			method_00 = ((ulong)&fStack_8 | 4);
			__this_00 = b.y;
		}
		else {
			method_00 = &fStack_8;
		}
		iVar1 = System_Single.CompareTo(__this_00,fStack_4,method_00);
		return iVar1;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class StationV4SelfTest.<>c__DisplayClass16_0 // TypeDefIndex: 1490
{
	// Fields
	public StationHologram holo; // 0x10
	public StationProjector proj; // 0x18
	public AttachmentStation st; // 0x20
	public FieldInfo slotF; // 0x28
	public StationUi ui; // 0x30
	public FieldInfo gunF; // 0x38
	public StringBuilder trace; // 0x40

	// Methods

	public void .ctor()
	{
		return;
	}

	internal float <SmoothClose>g__Part|0(string n)
	{
		bool bVar1;
		uint uVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_Reflection_FieldInfo_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		ulong uVar6;
		int iVar7;
		Wardraft_CargoPlane_AttachmentStation_o *st;
		Wardraft_CargoPlane_StationPanel_o *pWVar8;
		Wardraft_CargoPlane_StationProjector_o *pWVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;

		uVar2 = <PrivateImplementationDetails>__ComputeStringHash(n);
		if (uVar2 < 0x3e352726) {
			if (uVar2 == 0x3e54d86) {
				bVar1 = System_String.op_Equality(n,"ringglow");
				if (!bVar1) {
					return 0.0;
				}
				pWVar9 = this.proj;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
				if (!bVar1) {
					return 0.0;
				}
				if (this.proj != null) {
					fVar10 = (this.proj._RingGlow_k__BackingField + -0.18) / 0.6;
		LAB_02b30c34:
					fVar11 = 0.0;
					if ((0.0 <= fVar10) && (fVar11 = fVar10, 1.0 < fVar10)) {
						fVar11 = 1.0;
					}
					return fVar11;
				}
			}
			else if (uVar2 == 0x914d819) {
				bVar1 = System_String.op_Equality(n,"spin");
				if (!bVar1) {
					return 0.0;
				}
				pWVar9 = this.proj;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
				if (!bVar1) {
					return 0.0;
				}
				if (this.proj != null) {
					fVar10 = this.proj._SpinMultiplier_k__BackingField;
					goto LAB_02b30c34;
				}
			}
			else {
				if (uVar2 != 0x3e352725) {
					return 0.0;
				}
				bVar1 = System_String.op_Equality(n,"gun");
				if (!bVar1) {
					return 0.0;
				}
				if (this.holo != null) {
					bVar1 = Wardraft_CargoPlane_StationHologram.get_Visible(this.holo);
					if (!bVar1) {
						return 0.0;
					}
					if (this.holo != null) {
						return 1.0 - this.holo._Dissolve_k__BackingField;
					}
				}
			}
		}
		else if (uVar2 < 0x6a311ced) {
			if (uVar2 == 0x440e1d7b) {
				bVar1 = System_String.op_Equality(n,"row");
				if (!bVar1) {
					return 0.0;
				}
				pSVar3 = this.gunF;
				uVar4 = 0;
				if (pSVar3 != null) {
					uVar4 = (*(pSVar3.klass.vtable)._25_unknown.methodPtr) (pSVar3,this.ui,(pSVar3.klass.vtable)._25_unknown.method);
				}
				lVar5 = func_0x02600b70(uVar4,float___TypeInfo);
				if (lVar5 == 0) {
					return 0.0;
				}
				iVar7 = (int)*(ulong *)(lVar5 + 0x18);
				if (iVar7 < 1) {
					return 0.0;
				}
				uVar6 = 0;
				fVar10 = 0.0;
				while ((*(ulong *)(lVar5 + 0x18) & 0xffffffff) != uVar6) {
					fVar11 = *(float *)(lVar5 + 0x20 + uVar6 * 4);
					uVar6 = uVar6 + 1;
					if (fVar10 <= fVar11) {
						fVar10 = fVar11;
					}
					if ((long)iVar7 <= (long)uVar6) {
						return fVar10;
					}
				}
		LAB_02b30d44:
				ThrowIndexOutOfRangeException();
			}
			if (uVar2 != 0x6a311cec) {
				return 0.0;
			}
			bVar1 = System_String.op_Equality(n,"stats");
			if (!bVar1) {
				return 0.0;
			}
			if (this.st != null) {
				pWVar8 = this.st.panel;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar8,null);
				if (!bVar1) {
					return 0.0;
				}
				if (((this.st != null) && (pWVar8 = this.st.panel, pWVar8 != null)) && (__this_00 = UnityEngine_Component.get_gameObject(pWVar8), __this_00 != null)) {
					bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
					if (!bVar1) {
						return 0.0;
					}
					if (((this.st != null) && (pWVar8 = this.st.panel, pWVar8 != null)) && (__this_01 = UnityEngine_Component.get_transform(pWVar8), __this_01 != null)) {
						UVar12 = UnityEngine_Transform.get_localScale(__this_01);
						st = this.st;
						method_00 = extraout_x1;
						if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UVar12.x,UVar12.y,UVar12.z);
							method_00 = extraout_x1_00;
						}
						fVar10 = Wardraft_Dev_StationV4SelfTest.PanelFull(st,method_00);
						if (fVar10 <= 1e-05) {
							fVar10 = 1e-05;
						}
						fVar10 = UVar12.y / fVar10;
						goto LAB_02b30c34;
					}
				}
			}
		}
		else {
			if (uVar2 != 0xdd404b6a) {
				if (uVar2 != 0xea51f902) {
					return 0.0;
				}
				bVar1 = System_String.op_Equality(n,"panels");
				if (!bVar1) {
					return 0.0;
				}
				pSVar3 = this.slotF;
				uVar4 = 0;
				if (pSVar3 != null) {
					uVar4 = (*(pSVar3.klass.vtable)._25_unknown.methodPtr) (pSVar3,this.ui,(pSVar3.klass.vtable)._25_unknown.method);
				}
				lVar5 = func_0x02600b70(uVar4,float___TypeInfo);
				if (lVar5 == 0) {
					return 0.0;
				}
				iVar7 = (int)*(ulong *)(lVar5 + 0x18);
				if (iVar7 < 1) {
					return 0.0;
				}
				uVar6 = 0;
				fVar10 = 0.0;
				while ((*(ulong *)(lVar5 + 0x18) & 0xffffffff) != uVar6) {
					fVar11 = *(float *)(lVar5 + 0x20 + uVar6 * 4);
					uVar6 = uVar6 + 1;
					if (fVar10 <= fVar11) {
						fVar10 = fVar11;
					}
					if ((long)iVar7 <= (long)uVar6) {
						return fVar10;
					}
				}
				goto LAB_02b30d44;
			}
			bVar1 = System_String.op_Equality(n,"cone");
			if (!bVar1) {
				return 0.0;
			}
			pWVar9 = this.proj;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
			if (!bVar1) {
				return 0.0;
			}
			if (this.proj != null) {
				return this.proj._ConeAlpha_k__BackingField;
			}
		}
		ThrowNullReferenceException();
	}

	internal void <SmoothClose>b__1(StationPhase ph)
	{
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;
		float fStack_4c;
		int iStack_48;
		int iStack_44;

		__this_00 = this.trace;
		iStack_44 = ph;
		arg0 = func_0x02600b74(Wardraft_CargoPlane_StationPhase_TypeInfo,&iStack_44);
		iStack_48 = UnityEngine_Time.get_frameCount();
		arg1 = func_0x02600b74(int_TypeInfo,&iStack_48);
		fStack_4c = UnityEngine_Time.get_time();
		arg2 = func_0x02600b74(float_TypeInfo,&fStack_4c);
		value = System_String.Format(" {0}@{1}/{2:F2}",arg0,arg1,arg2);
		if (__this_00 != null) {
			System_Text_StringBuilder.Append(__this_00,value);
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class StationV4SelfTest.<>c__DisplayClass19_0 // TypeDefIndex: 1491
{
	// Fields
	public List<StationPhase> phases; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__0(StationPhase p)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_StationPhase__o *pSVar3;
		Wardraft_CargoPlane_StationPhase_array *pWVar4;

		pMVar2 = Method_System_Collections_Generic_List<StationPhase>_Add__;
		pSVar3 = this.phases;
		if (pSVar3 != null) {
			pWVar4 = pSVar3._items;
			pSVar3._version = pSVar3._version + 1;
			if (pWVar4 != null) {
				uVar1 = pSVar3._size;
				if (uVar1 < (uint)pWVar4.Length) {
					pSVar3._size = uVar1 + 1;
					pWVar4[(int)uVar1] = p;
					return;
				}
				uVar1 = pSVar3._size;
				FUN_035f60e0(pSVar3,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
				pWVar4 = pSVar3._items;
				pSVar3._size = uVar1 + 1;
				if (pWVar4 != null) {
					if (uVar1 < (uint)pWVar4.Length) {
						pWVar4[(int)uVar1] = p;
						return;
					}
					ThrowIndexOutOfRangeException();
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private struct StationV4SelfTest.<>c__DisplayClass19_1 // TypeDefIndex: 1492
{
	// Fields
	public Vector3 eye; // 0x0
	public Vector3 fwd; // 0xC
	public Vector3 rt; // 0x18
	public Vector3 upv; // 0x24
}

// Namespace: 
[CompilerGenerated]
private sealed class StationV4SelfTest.<SmoothClose>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1493
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public StationHologram holo; // 0x20
	public AttachmentStation st; // 0x28
	public StationUi ui; // 0x30
	public StationV4SelfTest <>4__this; // 0x38
	public StationSequence seq; // 0x40
	private StationV4SelfTest.<>c__DisplayClass16_0 <>8__1; // 0x48
	private string[] <parts>5__2; // 0x50
	private float <t0>5__3; // 0x58
	private float[] <prev>5__4; // 0x60
	private List<string> <snaps>5__5; // 0x68
	private int[] <frames>5__6; // 0x70
	private int <s1>5__7; // 0x78
	private float <tc>5__8; // 0x7C
	private int <nf>5__9; // 0x80
	private float <closeT>5__10; // 0x84
	private int <ok>5__11; // 0x88
	private string <firstBad>5__12; // 0x90
	private Random <rng>5__13; // 0x98
	private Action<StationPhase> <tr>5__14; // 0xA0
	private int <c>5__15; // 0xA8
	private int <opens0>5__16; // 0xAC
	private int <closes0>5__17; // 0xB0
	private float <t>5__18; // 0xB4
	private float <at>5__19; // 0xB8
	private bool <midClose>5__20; // 0xBC
	private bool <reopened>5__21; // 0xBD
	private float <bt>5__22; // 0xC0
	private string <lastWhy>5__23; // 0xC8
	private bool <clean>5__24; // 0xD0

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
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
		Il2CppType *handle;
		bool bVar2;
		bool bVar3;
		System_Type_o *pSVar4;
		System_Reflection_FieldInfo_o *pSVar5;
		System_Collections_Generic_List_ValueTuple_string__float__int___o *pSVar6;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_Action_T__o *__this_00;
		System_Text_StringBuilder_o *pSVar9;
		Wardraft_CargoPlane_StationUi_o *pWVar10;
		System_Random_o *pSVar11;
		System_Object_array *args;
		long lVar12;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_string__o *pSVar14;
		Il2CppObject *in_x2;
		MethodInfo *pMVar15;
		System_Single_array *pSVar16;
		System_String_array *pSVar17;
		Wardraft_CargoPlane_StationSequence_o *pWVar18;
		Wardraft_CargoPlane_StationHologram_o *pWVar19;
		Wardraft_Dev_StationV4SelfTest___c__DisplayClass16_0_o *pWVar20;
		System_Int32_array *pSVar21;
		Wardraft_Dev_StationV4SelfTest_o *__this_01;
		System_Reflection_FieldInfo_o **ppSVar22;
		System_Single_array **ppSVar23;
		System_Text_StringBuilder_o **ppSVar24;
		System_String_o **ppSVar25;
		int iVar26;
		Wardraft_Dev_StationV4SelfTest___c__DisplayClass16_0_o **ppWVar27;
		Wardraft_CargoPlane_StationProjector_o *pWVar28;
		System_String_o *pSVar29;
		byte bVar30;
		ulong uVar31;
		float fVar32;
		double dVar33;
		float fStack_8c;
		float fStack_88;
		undefined1 auStack_84 [4];
		int iStack_80;
		undefined1 auStack_7c [4];
		undefined1 auStack_78 [4];
		undefined1 auStack_74 [4];
		float fStack_68;
		float fStack_64;

		if (10 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar20 =  func_0x02600c80(Wardraft_Dev_StationV4SelfTest_<>c__DisplayClass16_0_TypeInfo,method);
			System_Object.ctor(pWVar20);
			ppWVar27 = &this.__8__1;
			*ppWVar27 = pWVar20;
			func_0x026009b8(ppWVar27,pWVar20);
			if (*ppWVar27 == null) break;
			(*ppWVar27).holo = this.holo;
			func_0x026009b8();
			if (this.__8__1 == null) break;
			this.__8__1.st = this.st;
			func_0x026009b8();
			if (this.__8__1 == null) break;
			this.__8__1.ui = this.ui;
			func_0x026009b8();
			if ((__this_01 == null) || (__this_01.r == null)) break;
			System_Text_StringBuilder.AppendLine(__this_01.r," H. smooth close (party_1118)");
			handle = Wardraft_CargoPlane_StationUi_var;
			pWVar20 = *ppWVar27;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if ((pSVar4 == null) || (pSVar5 =  (*(pSVar4.klass.vtable)._87_unknown.methodPtr) (pSVar4,"slotAppear",0x24, (pSVar4.klass.vtable)._87_unknown.method), pWVar20 == null)) break;
			ppSVar22 = &pWVar20.slotF;
			*ppSVar22 = pSVar5;
			func_0x026009b8(ppSVar22,pSVar5);
			pWVar20 = *ppWVar27;
			pSVar4 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_CargoPlane_StationUi_var);
			if ((pSVar4 == null) || (pSVar5 =  (*(pSVar4.klass.vtable)._87_unknown.methodPtr) (pSVar4,"gunAppear",0x24, (pSVar4.klass.vtable)._87_unknown.method), pWVar20 == null)) break;
			ppSVar22 = &pWVar20.gunF;
			*ppSVar22 = pSVar5;
			func_0x026009b8(ppSVar22,pSVar5);
			pWVar20 = *ppWVar27;
			if ((pWVar20 == null) || (pWVar20.st == null)) break;
			pWVar20.proj = pWVar20.st.projector;
			func_0x026009b8();
			pSVar17 = func_0x02600adc(string___TypeInfo,7);
			if (pSVar17 == null) break;
			if ((int)pSVar17.Length == 0) goto code_r0x02b327dc;
			pSVar17[0] = "gun";
			func_0x026009b8(pSVar17.m_Items);
			if ((uint)pSVar17.Length < 2) goto code_r0x02b327dc;
			pSVar17[1] = "cone";
			func_0x026009b8(pSVar17.m_Items + 1);
			if ((uint)pSVar17.Length < 3) goto code_r0x02b327dc;
			pSVar17[2] = "ringglow";
			func_0x026009b8(pSVar17.m_Items + 2);
			if ((uint)pSVar17.Length < 4) goto code_r0x02b327dc;
			pSVar17[3] = "spin";
			func_0x026009b8(pSVar17.m_Items + 3);
			if ((uint)pSVar17.Length < 5) goto code_r0x02b327dc;
			pSVar17[4] = "stats";
			func_0x026009b8(pSVar17.m_Items + 4);
			if ((uint)pSVar17.Length < 6) goto code_r0x02b327dc;
			pSVar17[5] = "panels";
			func_0x026009b8(pSVar17.m_Items + 5);
			if ((uint)pSVar17.Length < 7) goto code_r0x02b327dc;
			pSVar17[6] = "row";
			func_0x026009b8();
			this._parts_5__2 = pSVar17;
			func_0x026009b8(&this._parts_5__2,pSVar17);
			if (((this.__8__1 == null) || (pWVar10 = this.__8__1.ui, pWVar10 == null)) || (pWVar10.openButton == null)) break;
			pWVar10.openButton.lastPress = -10.0;
			Wardraft_CargoPlane_StationUi.TestPokeOpen(pWVar10);
			fVar32 = UnityEngine_Time.get_time();
			this._t0_5__3 = fVar32;
			goto code_r0x02b31460;
		case 1:
			this.__1__state = -1;
		code_r0x02b31460:
			if (this.seq != null) {
				if ((this.seq._Phase_k__BackingField == 2) || (fVar32 = UnityEngine_Time.get_time(), 4.0 <= fVar32 - this._t0_5__3))
				{
					pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar7,0.3);
					this.__2__current = pIVar7;
					func_0x026009b8(&this.__2__current,pIVar7);
					iVar26 = 2;
		code_r0x02b32790:
					this.__1__state = iVar26;
				}
				else {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
				}
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (this._parts_5__2 != null) {
				pSVar16 =  func_0x02600adc(float_.TypeInfo,(int)this._parts_5__2.Length);
				ppSVar23 = &this._prev_5__4;
				*ppSVar23 = pSVar16;
				func_0x026009b8(ppSVar23,pSVar16);
				if (this._parts_5__2 != null) {
					lVar12 = func_0x02600adc(float_.TypeInfo,(int)this._parts_5__2.Length);
					pSVar14 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(pSVar14, Method_System_Collections_Generic_List<string>__ctor__);
					this._snaps_5__5 = pSVar14;
					func_0x026009b8(&this._snaps_5__5,pSVar14);
					if (this._parts_5__2 != null) {
						pSVar21 =  func_0x02600adc(int_.TypeInfo,(int)this._parts_5__2.Length);
						this._frames_5__6 = pSVar21;
						func_0x026009b8(&this._frames_5__6,pSVar21);
						pSVar17 = this._parts_5__2;
						if (pSVar17 != null) {
							uVar31 = 0;
		code_r0x02b315b4:
							uVar1 = (uint)pSVar17.Length;
							if ((long)uVar31 < (long)(int)uVar1) {
								if (uVar1 <= uVar31) goto code_r0x02b327dc;
								if (this.__8__1 != null) {
									pSVar16 = this._prev_5__4;
									fVar32 = Wardraft_Dev_StationV4SelfTest_<>c__DisplayClass16_0.<SmoothClose>g__Part_0(this.__8__1,pSVar17[uVar31],in_x2);
									if (pSVar16 != null) {
										if ((uint)pSVar16.Length <= uVar31) goto code_r0x02b327dc;
										pSVar16[uVar31] = fVar32;
										pSVar16 = *ppSVar23;
										if (pSVar16 != null) {
											if ((uint)pSVar16.Length <= uVar31) goto code_r0x02b327dc;
											if (lVar12 != 0) {
												if (uVar31 < *(uint *)(lVar12 + 0x18)) goto code_r0x02b3161c;
												goto code_r0x02b327dc;
											}
										}
									}
								}
							}
							else {
								pWVar20 = this.__8__1;
								if (((pWVar20 != null) && (pWVar20.st != null)) && (pSVar6 = pWVar20.st.SoundLog, pSVar6 != null)) {
									this._s1_5__7 = pSVar6._size;
									pWVar10 = pWVar20.ui;
									if ((pWVar10 != null) && (pWVar10.openButton != null)) {
										pWVar10.openButton.lastPress = -10.0;
										Wardraft_CargoPlane_StationUi.TestPokeOpen(pWVar10);
										fVar32 = UnityEngine_Time.get_time();
										this._tc_5__8 = fVar32;
										this._nf_5__9 = 0;
		code_r0x02b31a98:
										if (this.seq == null) break;
										if ((this.seq._Phase_k__BackingField == 0) || (fVar32 = UnityEngine_Time.get_time(), 3.0 <= fVar32 - this._tc_5__8)) {
											fVar32 = UnityEngine_Time.get_time();
											this.__2__current = 0x0;
											this._closeT_5__10 = fVar32 - this._tc_5__8;
											func_0x026009b8(&this.__2__current,0);
											iVar26 = 4;
										}
										else {
											this.__2__current = 0x0;
											func_0x026009b8(&this.__2__current,0);
											iVar26 = 3;
										}
										goto code_r0x02b32790;
									}
								}
							}
							break;
						}
					}
				}
			}
			break;
		case 3:
			pSVar17 = this._parts_5__2;
			this.__1__state = -1;
			this._nf_5__9 = this._nf_5__9 + 1;
			if (pSVar17 != null) {
				uVar31 = 0;
				do {
					uVar1 = (uint)pSVar17.Length;
					if ((long)(int)uVar1 <= (long)uVar31) goto code_r0x02b31a98;
					if (uVar1 <= uVar31) goto code_r0x02b327dc;
					if (this.__8__1 == null) break;
					fVar32 = Wardraft_Dev_StationV4SelfTest_<>c__DisplayClass16_0.<SmoothClose>g__Part_0(this.__8__1,pSVar17[uVar31],in_x2);
					if (0.001 < fVar32) {
						pSVar21 = this._frames_5__6;
						if (pSVar21 == null) break;
						if ((uint)pSVar21.Length <= uVar31) goto code_r0x02b327dc;
						pSVar21[uVar31] = pSVar21[uVar31] + 1;
					}
					pSVar16 = this._prev_5__4;
					if (pSVar16 == null) break;
					if ((uint)pSVar16.Length <= uVar31) goto code_r0x02b327dc;
					if ((fVar32 <= 0.001) && (0.5 < pSVar16[uVar31])) {
						pSVar17 = this._parts_5__2;
						if (pSVar17 == null) break;
						if ((uint)pSVar17.Length <= uVar31) goto code_r0x02b327dc;
						pSVar14 = this._snaps_5__5;
						pSVar8 = pSVar17[uVar31];
						fStack_64 = pSVar16[uVar31];
						in_x2 = func_0x02600b74(float_TypeInfo,&fStack_64);
						fStack_68 = UnityEngine_Time.get_time();
						fStack_68 = fStack_68 - this._tc_5__8;
						pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_68);
						pSVar8 = System_String.Format("{0} {1:F2}->0 at {2:F2} s",pSVar8,in_x2,pIVar7);
						pMVar15 = Method_System_Collections_Generic_List<string>_Add__;
						if (pSVar14 == null) break;
						pSVar17 = pSVar14._items;
						pSVar14._version = pSVar14._version + 1;
						if (pSVar17 == null) break;
						uVar1 = pSVar14._size;
						if (uVar1 < (uint)pSVar17.Length) {
							pSVar14._size = uVar1 + 1;
							pSVar17[(int)uVar1] = pSVar8;
							func_0x026009b8();
						}
						else {
							in_x2 = *(Il2CppObject **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<object>.AddWithResize(pSVar14,pSVar8, in_x2);
						}
						pSVar16 = this._prev_5__4;
						if (pSVar16 == null) break;
					}
					if ((uint)pSVar16.Length <= uVar31) goto code_r0x02b327dc;
					pSVar16[uVar31] = fVar32;
					pSVar17 = this._parts_5__2;
					uVar31 = uVar31 + 1;
				} while (pSVar17 != null);
			}
			break;
		case 4:
			pWVar20 = this.__8__1;
			this.__1__state = -1;
			if (pWVar20 != null) {
				iVar26 = this._s1_5__7;
				bVar30 = 0;
				do {
					if ((pWVar20.st == null) || (pSVar6 = pWVar20.st.SoundLog, pSVar6 == null)) break;
					if (pSVar6._size <= iVar26) {
						pSVar9 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
						System_Text_StringBuilder.ctor(pSVar9);
						pSVar17 = this._parts_5__2;
						if (pSVar17 != null) {
							uVar31 = 0;
							goto code_r0x02b3198c;
						}
						break;
					}
					pSVar8 =  FUN_03588d44(pSVar6,iVar26, Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_get_Item__);
					bVar2 = System_String.op_Equality(pSVar8,"power-down");
					pWVar20 = this.__8__1;
					bVar30 = bVar30 | bVar2;
					iVar26 = iVar26 + 1;
				} while (pWVar20 != null);
			}
			break;
		case 5:
			this.__1__state = -1;
			goto code_r0x02b31dfc;
		case 6:
			this.__1__state = -1;
			goto code_r0x02b31eac;
		case 7:
			this.__1__state = -1;
			goto code_r0x02b31f50;
		case 8:
			this.__1__state = -1;
			goto code_r0x02b31fa4;
		case 9:
			this.__1__state = -1;
			goto code_r0x02b32148;
		case 10:
			this._lastWhy_5__23 = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this._lastWhy_5__23,0);
			iVar26 = this._c_5__15 + 1;
			this._c_5__15 = iVar26;
			if (9 < iVar26) {
				if (this.seq != null) {
					Wardraft_CargoPlane_StationSequence.remove_Changed(this.seq,this._tr_5__14);
					fVar32 = (float)this._ok_5__11;
					fStack_64 = fVar32;
					pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_64);
					pMVar15 = 0x0;
					pSVar8 = "none";
					if (this._firstBad_5__12 != null) {
						pSVar8 = this._firstBad_5__12;
					}
					pSVar8 = System_String.Format("10 cycles re-opened in the middle of a close: {0}/10 clean (first problem: {1})",pIVar7,pSVar8);
					if (__this_01 != null) {
						Wardraft_Dev_StationV4SelfTest.Check(__this_01,fVar32 == 1.4013e-44,pSVar8,pMVar15);
						return false;
					}
				}
				break;
			}
		code_r0x02b31da0:
			if ((this.__8__1 == null) || (pSVar9 = this.__8__1.trace, pSVar9 == null)) break;
			System_Text_StringBuilder.Clear(pSVar9);
			pWVar18 = this.seq;
			if (pWVar18 == null) break;
			iVar26 = pWVar18._Closes_k__BackingField;
			this._opens0_5__16 = pWVar18._Opens_k__BackingField;
			this._closes0_5__17 = iVar26;
			if (((this.__8__1 == null) || (pWVar10 = this.__8__1.ui, pWVar10 == null)) || (pWVar10.openButton == null)) break;
			pWVar10.openButton.lastPress = -10.0;
			Wardraft_CargoPlane_StationUi.TestPokeOpen(pWVar10);
			fVar32 = UnityEngine_Time.get_time();
			this._t_5__18 = fVar32;
		code_r0x02b31dfc:
			if (this.seq == null) break;
			if ((this.seq._Phase_k__BackingField != 2) && (fVar32 = UnityEngine_Time.get_time(), fVar32 - this._t_5__18 < 4.0)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar26 = 5;
				goto code_r0x02b32790;
			}
			if (((this.__8__1 == null) || (pWVar10 = this.__8__1.ui, pWVar10 == null)) || (pWVar10.openButton == null)) break;
			pWVar10.openButton.lastPress = -10.0;
			Wardraft_CargoPlane_StationUi.TestPokeOpen(pWVar10);
			pSVar11 = this._rng_5__13;
			if (pSVar11 == null) break;
			dVar33 = (double)(*(pSVar11.klass.vtable)._8_NextDouble.methodPtr) (pSVar11,(pSVar11.klass.vtable)._8_NextDouble.method);
			this._at_5__19 = (float)dVar33 * 0.7 + 0.05;
			fVar32 = UnityEngine_Time.get_time();
			this._t_5__18 = fVar32;
		code_r0x02b31eac:
			fVar32 = UnityEngine_Time.get_time();
			pWVar18 = this.seq;
			if (this._at_5__19 <= fVar32 - this._t_5__18) {
				if (pWVar18 == null) break;
			}
			else {
				if (pWVar18 == null) break;
				if (pWVar18._Phase_k__BackingField == 3) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar26 = 6;
					goto code_r0x02b32790;
				}
			}
			this._midClose_5__20 = pWVar18._Phase_k__BackingField == 3;
			if (((this.__8__1 == null) || (pWVar10 = this.__8__1.ui, pWVar10 == null)) || (pWVar10.openButton == null)) break;
			pWVar10.openButton.lastPress = -10.0;
			Wardraft_CargoPlane_StationUi.TestPokeOpen(pWVar10);
			if (this.seq == null) break;
			this._reopened_5__21 = this.seq._Phase_k__BackingField == 1;
			fVar32 = UnityEngine_Time.get_time();
			this._t_5__18 = fVar32;
		code_r0x02b31f50:
			if (this.seq == null) break;
			if ((this.seq._Phase_k__BackingField == 2) || (fVar32 = UnityEngine_Time.get_time(), 4.0 <= fVar32 - this._t_5__18)) {
				fVar32 = UnityEngine_Time.get_time();
				this._bt_5__22 = fVar32;
		code_r0x02b31fa4:
				if ((this.__8__1 == null) || (pWVar19 = this.__8__1.holo, pWVar19 == null)) break;
				if ((1.0 <= pWVar19.build) || (fVar32 = UnityEngine_Time.get_time(), 2.0 <= fVar32 - this._bt_5__22)) {
					if (this.seq == null) break;
					this._lastWhy_5__23 = this.seq._LastCloseWhy_k__BackingField;
					func_0x026009b8(&this._lastWhy_5__23);
					if (this.seq == null) break;
					if (this.seq._Phase_k__BackingField == 2) {
						if ((this.__8__1 == null) || (pWVar19 = this.__8__1.holo, pWVar19 == null)) break;
						bVar2 = Wardraft_CargoPlane_StationHologram.get_Visible(pWVar19);
						if (bVar2) {
							pWVar20 = this.__8__1;
							if ((pWVar20 == null) || (pWVar19 = pWVar20.holo, pWVar19 == null)) break;
							if (pWVar19._Dissolve_k__BackingField == 0.0) {
								if (1.0 <= pWVar19.build) {
									pWVar28 = pWVar20.proj;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pWVar28,null);
									if (bVar2) {
										if ((this.__8__1 == null) || (pWVar28 = this.__8__1.proj, pWVar28 == null)) break;
										bVar2 = 0.9 < pWVar28._ConeAlpha_k__BackingField;
									}
									else {
										bVar2 = false;
									}
								}
								else {
									bVar2 = false;
								}
							}
							else {
								bVar2 = false;
							}
						}
						else {
							bVar2 = false;
						}
						if (this == null) break;
					}
					else {
						bVar2 = false;
					}
					this._clean_5__24 = bVar2;
					if (((this.__8__1 == null) || (pWVar10 = this.__8__1.ui, pWVar10 == null)) || (pWVar10.openButton == null)) break;
					pWVar10.openButton.lastPress = -10.0;
					Wardraft_CargoPlane_StationUi.TestPokeOpen(pWVar10);
					fVar32 = UnityEngine_Time.get_time();
					this._t_5__18 = fVar32;
		code_r0x02b32148:
					pWVar18 = this.seq;
					if (pWVar18 == null) break;
					if (pWVar18._Phase_k__BackingField != 0) {
						fVar32 = UnityEngine_Time.get_time();
						if (fVar32 - this._t_5__18 < 3.0) {
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar26 = 9;
							goto code_r0x02b32790;
						}
						pWVar18 = this.seq;
						if (pWVar18 == null) break;
					}
					if (pWVar18._Phase_k__BackingField == 0) {
						if ((this.__8__1 == null) || (pWVar19 = this.__8__1.holo, pWVar19 == null)) break;
						bVar2 = Wardraft_CargoPlane_StationHologram.get_Visible(pWVar19);
						if (bVar2) goto code_r0x02b321b8;
						if ((this.__8__1 == null) || (pWVar19 = this.__8__1.holo, pWVar19 == null)) break;
						bVar2 = pWVar19._Dissolve_k__BackingField == 0.0;
					}
					else {
		code_r0x02b321b8:
						bVar2 = false;
					}
					if ((this._reopened_5__21 & this._midClose_5__20 & this._clean_5__24 & bVar2) == 0)
					{
						ppSVar25 = &this._firstBad_5__12;
						if (*ppSVar25 == null) {
							args = func_0x02600adc(object___TypeInfo,0xf);
							fStack_64 = (float)this._c_5__15;
							pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_64);
							if (args == null) break;
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) {
		code_r0x02b327e0:
								uVar13 = func_0x02600cac();
								FUN_02600b5c(uVar13,0);
							}
							if ((int)args.Length == 0) {
		code_r0x02b327dc:
								ThrowIndexOutOfRangeException();
							}
							args[0] = pIVar7;
							func_0x026009b8(args.m_Items,pIVar7);
							fStack_68 = this._at_5__19;
							pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_68);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 2) goto code_r0x02b327dc;
							args[1] = pIVar7;
							func_0x026009b8(args.m_Items + 1,pIVar7);
							auStack_74[0] = this._midClose_5__20;
							pIVar7 = func_0x02600b74(bool_TypeInfo,auStack_74);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 3) goto code_r0x02b327dc;
							args[2] = pIVar7;
							func_0x026009b8(args.m_Items + 2,pIVar7);
							auStack_78[0] = this._reopened_5__21;
							pIVar7 = func_0x02600b74(bool_TypeInfo,auStack_78);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 4) goto code_r0x02b327dc;
							args[3] = pIVar7;
							func_0x026009b8(args.m_Items + 3,pIVar7);
							auStack_7c[0] = this._clean_5__24;
							pIVar7 = func_0x02600b74(bool_TypeInfo,auStack_7c);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 5) goto code_r0x02b327dc;
							args[4] = pIVar7;
							func_0x026009b8(args.m_Items + 4,pIVar7);
							if (this.seq == null) break;
							iStack_80 = this.seq._Phase_k__BackingField;
							pIVar7 =  func_0x02600b74(Wardraft_CargoPlane_StationPhase_TypeInfo,&iStack_80);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 6) goto code_r0x02b327dc;
							args[5] = pIVar7;
							func_0x026009b8(args.m_Items + 5,pIVar7);
							if ((this.__8__1 == null) || (pWVar19 = this.__8__1.holo, pWVar19 == null)) break;
							auStack_84[0] = Wardraft_CargoPlane_StationHologram.get_Visible(pWVar19);
							pIVar7 = func_0x02600b74(bool_TypeInfo,auStack_84);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 7) goto code_r0x02b327dc;
							args[6] = pIVar7;
							func_0x026009b8(args.m_Items + 6,pIVar7);
							if ((this.__8__1 == null) || (pWVar19 = this.__8__1.holo, pWVar19 == null)) break;
							fStack_88 = pWVar19._Dissolve_k__BackingField;
							pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_88);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 8) goto code_r0x02b327dc;
							args[7] = pIVar7;
							func_0x026009b8(args.m_Items + 7,pIVar7);
							if ((this.__8__1 == null) || (pWVar19 = this.__8__1.holo, pWVar19 == null)) break;
							fStack_8c = pWVar19.build;
							pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_8c);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 9) goto code_r0x02b327dc;
							args[8] = pIVar7;
							func_0x026009b8(args.m_Items + 8,pIVar7);
							if (this.__8__1 == null) break;
							pWVar28 = this.__8__1.proj;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pWVar28,null);
							pSVar8 = "cycle {0} at {1:F2} s: midClose {2}, reopened {3}, clean {4} (phase {5}, visible {6}, dissolve {7:F2}, build {8:F2}, cone {9:F2}, last close by '{10}'), closed {11}; opens +{12} closes +{13}; phases:{14}";
							fVar32 = -1.0;
							if (bVar3) {
								if ((this.__8__1 == null) || (pWVar28 = this.__8__1.proj, pWVar28 == null)) break;
								fVar32 = pWVar28._ConeAlpha_k__BackingField;
							}
							fStack_64 = fVar32;
							pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_64);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 10) goto code_r0x02b327dc;
							args[9] = pIVar7;
							func_0x026009b8(args.m_Items + 9,pIVar7);
							pSVar29 = this._lastWhy_5__23;
							if ((pSVar29 != null) && (lVar12 = func_0x02600b70(pSVar29,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 0xb) goto code_r0x02b327dc;
							args[10] = pSVar29;
							func_0x026009b8(args.m_Items + 10,pSVar29);
							fStack_88 = (float)CONCAT31(fStack_88._1_3_,bVar2);
							pIVar7 = func_0x02600b74(bool_TypeInfo,&fStack_88);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 0xc) goto code_r0x02b327dc;
							args[0xb] = pIVar7;
							func_0x026009b8(args.m_Items + 0xb,pIVar7);
							if (this.seq == null) break;
							fStack_68 = (float)(this.seq._Opens_k__BackingField - this._opens0_5__16);
							pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_68);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 0xd) goto code_r0x02b327dc;
							args[0xc] = pIVar7;
							func_0x026009b8(args.m_Items + 0xc,pIVar7);
							if (this.seq == null) break;
							iStack_80 = this.seq._Closes_k__BackingField - this._closes0_5__17;
							pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_80);
							if ((pIVar7 != null) && (lVar12 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 0xe) goto code_r0x02b327dc;
							args[0xd] = pIVar7;
							func_0x026009b8(args.m_Items + 0xd,pIVar7);
							if (this.__8__1 == null) break;
							pSVar9 = this.__8__1.trace;
							if ((pSVar9 != null) && (lVar12 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b327e0;
							if ((uint)args.Length < 0xf) goto code_r0x02b327dc;
							args[0xe] = pSVar9;
							func_0x026009b8(args.m_Items + 0xe,pSVar9);
							pSVar8 = System_String.Format(pSVar8,args);
							*ppSVar25 = pSVar8;
							func_0x026009b8(ppSVar25,pSVar8);
						}
					}
					else {
						this._ok_5__11 = this._ok_5__11 + 1;
					}
					pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar7,0.15);
					this.__2__current = pIVar7;
					func_0x026009b8(&this.__2__current,pIVar7);
					iVar26 = 10;
				}
				else {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar26 = 8;
				}
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar26 = 7;
			}
			goto code_r0x02b32790;
		}
		code_r0x02b31a0c:
		ThrowNullReferenceException();
		while( true ) {
			if (uVar1 <= uVar31) goto code_r0x02b327dc;
			pSVar21 = this._frames_5__6;
			if (pSVar21 == null) break;
			if ((uint)pSVar21.Length <= uVar31) goto code_r0x02b327dc;
			pSVar8 = pSVar17[uVar31];
			fStack_64 = (float)pSVar21[uVar31];
			pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_64);
			pSVar8 = System_String.Format(" {0} {1}f;",pSVar8,pIVar7);
			if (pSVar9 == null) break;
			System_Text_StringBuilder.Append(pSVar9,pSVar8);
			pSVar17 = this._parts_5__2;
			uVar31 = uVar31 + 1;
			if (pSVar17 == null) break;
		code_r0x02b3198c:
			pSVar8 = "close: no part vanishes in one frame ({0}); frames each part was still there:{1}";
			uVar1 = (uint)pSVar17.Length;
			if ((long)(int)uVar1 <= (long)uVar31) {
				pSVar14 = this._snaps_5__5;
				if (pSVar14 == null) break;
				iVar26 = pSVar14._size;
				pSVar29 = "none";
				if (iVar26 != 0) {
					pSVar29 = System_String.Join(", ", pSVar14);
				}
				pMVar15 = 0x0;
				pSVar8 = System_String.Format(pSVar8,pSVar29,pSVar9);
				if (__this_01 == null) break;
				Wardraft_Dev_StationV4SelfTest.Check(__this_01,iVar26 == 0,pSVar8,pMVar15);
				fVar32 = this._closeT_5__10;
				fStack_64 = fVar32;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_64);
				fStack_68 = (float)this._nf_5__9;
				arg1 = func_0x02600b74(int_TypeInfo,&fStack_68);
				iStack_80 = CONCAT31(iStack_80._1_3_,bVar30);
				arg2 = func_0x02600b74(bool_TypeInfo,&iStack_80);
				pSVar8 = System_String.Format("close takes {0:F2} s (want 0.6-0.9), {1} frames, power-down sound {2}",pIVar7,arg1,arg2);
				Wardraft_Dev_StationV4SelfTest.Check(__this_01,(bool)(bVar30 & (0.6 <= fVar32 && fVar32 <= 0.95)),pSVar8, arg2);
				if ((this.__8__1 == null) || (pWVar19 = this.__8__1.holo, pWVar19 == null)) break;
				bVar2 = Wardraft_CargoPlane_StationHologram.get_Visible(pWVar19);
				if (bVar2) {
					bVar2 = false;
				}
				else {
					pWVar20 = this.__8__1;
					if ((pWVar20 == null) || (pWVar20.holo == null)) break;
					if (pWVar20.holo._Dissolve_k__BackingField == 0.0) {
						pWVar28 = pWVar20.proj;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(pWVar28,null);
						if (!bVar2) {
							if ((this.__8__1 == null) || (pWVar28 = this.__8__1.proj, pWVar28 == null)) break;
							if (0.001 < pWVar28._ConeAlpha_k__BackingField) {
								bVar2 = false;
								goto code_r0x02b31cb8;
							}
						}
						if (this.seq == null) break;
						bVar2 = this.seq._Phase_k__BackingField == 0;
					}
					else {
						bVar2 = false;
					}
		code_r0x02b31cb8:
					if (__this_01 == null) break;
				}
				Wardraft_Dev_StationV4SelfTest.Check(__this_01,bVar2,"after the close: gun gone, dissolve reset, cone off, idle",arg2);
				this._ok_5__11 = 0;
				this._firstBad_5__12 = 0x0;
				func_0x026009b8(&this._firstBad_5__12,0);
				pSVar11 = func_0x02600c80(System_Random_TypeInfo);
				System_Random.ctor(pSVar11,0x12);
				this._rng_5__13 = pSVar11;
				func_0x026009b8(&this._rng_5__13,pSVar11);
				pWVar20 = this.__8__1;
				pSVar9 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar9);
				if (pWVar20 != null) {
					ppSVar24 = &pWVar20.trace;
					*ppSVar24 = pSVar9;
					func_0x026009b8(ppSVar24,pSVar9);
					pWVar20 = this.__8__1;
					__this_00 = func_0x02600c80(System_Action<StationPhase>_TypeInfo);
					System_Action<Int32Enum>.ctor(__this_00,pWVar20, (longlong) Method_Wardraft_Dev_StationV4SelfTest_<>c__DisplayClass16_0_<SmoothClose>b__1__, 0x0);
					this._tr_5__14 = __this_00;
					func_0x026009b8(&this._tr_5__14,__this_00);
					if (this.seq != null) {
						Wardraft_CargoPlane_StationSequence.add_Changed(this.seq,this._tr_5__14);
						this._c_5__15 = 0;
						goto code_r0x02b31da0;
					}
				}
				break;
			}
		}
		goto code_r0x02b31a0c;
		code_r0x02b3161c:
		*(float *)(lVar12 + 0x20 + uVar31 * 4) = pSVar16[uVar31];
		pSVar17 = this._parts_5__2;
		uVar31 = uVar31 + 1;
		if (pSVar17 == null) goto code_r0x02b31a0c;
		goto code_r0x02b315b4;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_StationV4SelfTest_<SmoothClose>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class StationV4SelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1494
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public StationV4SelfTest <>4__this; // 0x20
	private StationV4SelfTest.<>c__DisplayClass19_0 <>8__1; // 0x28
	private AttachmentStation <st>5__2; // 0x30
	private StationUi <ui>5__3; // 0x38
	private StationHologram <holo>5__4; // 0x40
	private StationSequence <seq>5__5; // 0x48
	private Dictionary<string, Loadout> <saved>5__6; // 0x50
	private float <wait>5__7; // 0x58
	private List<StationUi.WorldRect> <rects>5__8; // 0x60
	private int <checkedViews>5__9; // 0x68
	private HoloPoke.Button <b>5__10; // 0x70
	private TextMeshPro <tx>5__11; // 0x78
	private Vector3 <before>5__12; // 0x80
	private int <k>5__13; // 0x8C
	private Action<StationPhase> <rec>5__14; // 0x90
	private int <sounds0>5__15; // 0x98
	private float <t0>5__16; // 0x9C
	private float <tDeployStart>5__17; // 0xA0
	private float <tGun>5__18; // 0xA4
	private bool <sawPanelMid>5__19; // 0xA8
	private bool <sawRowMid>5__20; // 0xA9
	private bool <sawRings>5__21; // 0xAA
	private float <tDeployed>5__22; // 0xAC
	private int <f>5__23; // 0xB0
	private bool <collapsing>5__24; // 0xB4
	private float <tc>5__25; // 0xB8
	private int <f>5__26; // 0xBC
	private float <collapse>5__27; // 0xC0
	private string <worstWhat>5__28; // 0xC8
	private List.Enumerator<GunSpec> <>7__wrap28; // 0xD0
	private GunSpec <spec>5__30; // 0xE8
	private Transform <ht>5__31; // 0xF0
	private Vector3 <empty>5__32; // 0xF8
	private float <turnedEmpty>5__33; // 0x104
	private Vector3 <side>5__34; // 0x108
	private Vector3 <arm>5__35; // 0x114
	private GameObject <copy>5__36; // 0x120
	private GameObject <muzzlePart>5__37; // 0x128
	private GameObject <newOptic>5__38; // 0x130
	private GameObject <oldOptic>5__39; // 0x138
	private int[] <>7__wrap39; // 0x140
	private int <>7__wrap40; // 0x148
	private AttachmentId <was>5__42; // 0x14C
	private int <target>5__43; // 0x150
	private int <f>5__44; // 0x154

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		uint uVar1;

		uVar1 = this.__1__state + 3;
		if ((uVar1 < 0x21) && ((1L << ((ulong)uVar1 & 0x3f) & 0x180000001U) != 0)) {
			this.__1__state = -1;
			return;
		}
		return;
	}

	private bool MoveNext()
	{
		Wardraft_CargoPlane_HoloPoke_Button_o **ppWVar1;
		System_String_o **ppSVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		undefined1 auVar8 [12];
		undefined1 auVar9 [12];
		System_Nullable_bool__o SVar10;
		System_Nullable_bool__o SVar11;
		System_Nullable_bool__o SVar12;
		System_Nullable_bool__o SVar13;
		System_Nullable_bool__o SVar14;
		System_Nullable_bool__o SVar15;
		System_ValueTuple_object__float__o item;
		System_ValueTuple_object__float__o item_00;
		System_Nullable_bool__o SVar16;
		System_ValueTuple_object__float__o item_01;
		System_ValueTuple_object__float__o item_02;
		System_ValueTuple_object__float__o item_03;
		System_ValueTuple_object__float__o item_04;
		System_Nullable_bool__o SVar17;
		System_ValueTuple_object__float__o item_05;
		System_ValueTuple_object__float__o item_06;
		System_ValueTuple_object__float__o item_07;
		System_ValueTuple_object__float__o item_08;
		Wardraft_Dev_StationV4SelfTest_c *pWVar18;
		undefined2 uVar19;
		undefined2 uVar20;
		bool bVar21;
		bool bVar22;
		bool bVar23;
		bool bVar24;
		undefined2 uVar25;
		undefined2 uVar26;
		Wardraft_Dev_StationV4SelfTest__Test_d__19_o *pWVar27;
		bool bVar28;
		byte bVar29;
		bool bVar30;
		bool bVar31;
		bool bVar32;
		Wardraft_Weapons_Attachments_Loadout_o WVar33;
		int iVar34;
		int iVar35;
		int iVar36;
		uint uVar37;
		UnityEngine_Vector3_array *pUVar38;
		Wardraft_CargoPlane_StationUi_o *pWVar39;
		UnityEngine_GameObject_o *pUVar40;
		System_Object_array *pSVar41;
		System_Collections_Generic_List_ValueTuple_string__float__int___o *pSVar42;
		System_Array_o *pSVar43;
		System_Array_o *array;
		UnityEngine_Transform_o *pUVar44;
		System_Collections_Generic_List_object__o *pSVar45;
		System_Collections_Generic_List_Vector2__o *__this_00;
		VirtualInvokeData *pVVar46;
		long *plVar47;
		undefined8 *puVar48;
		UnityEngine_Object_o *pUVar49;
		UnityEngine_Vector2_array *pUVar50;
		UnityEngine_Vector2_array *b;
		System_Collections_Generic_List_HoloPoke_Button__o *pSVar51;
		System_Collections_IEnumerator_o *pSVar52;
		Wardraft_Dev_StationV4SelfTest___c__DisplayClass19_0_o *pWVar53;
		System_Collections_Generic_List_T__o *pSVar54;
		System_Action_T__o *__this_01;
		UnityEngine_WaitForEndOfFrame_o *pUVar55;
		Il2CppObject *pIVar56;
		ulong uVar57;
		Wardraft_CargoPlane_AttachmentStation_o *pWVar58;
		long lVar59;
		System_String_o *pSVar60;
		System_Collections_Generic_Dictionary_string__Loadout__o *pSVar61;
		Il2CppObject *pIVar62;
		System_String_o *pSVar63;
		System_String_o *pSVar64;
		undefined8 uVar65;
		System_Diagnostics_Stopwatch_o *__this_02;
		Wardraft_CargoPlane_ArsenalPlatform_o *__this_03;
		System_String_o *pSVar66;
		Wardraft_Weapons_Attachments_GunSpec_o *pWVar67;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar68;
		UnityEngine_Transform_o *pUVar69;
		TMPro_TextMeshPro_o *pTVar70;
		Wardraft_CargoPlane_StationPanel_o *pWVar71;
		Wardraft_CargoPlane_StationClearance_Result_o *__this_04;
		float extraout_w1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_00;
		System_String_o *in_x3;
		MethodInfo *pMVar72;
		MethodInfo *in_x5;
		ulong uVar73;
		ulong uVar74;
		ulong uVar75;
		UnityEngine_Vector3_StaticFields *pUVar76;
		System_Collections_Generic_List_BoxCollider__c *pSVar77;
		long lVar78;
		UnityEngine_Vector2_array *pUVar79;
		Wardraft_CargoPlane_HoloPoke_o *pWVar80;
		Wardraft_CargoPlane_StationProjector_o *pWVar81;
		Wardraft_CargoPlane_StationZone_StaticFields *pWVar82;
		Wardraft_CargoPlane_HoloPoke_StaticFields *pWVar83;
		Wardraft_CargoPlane_StationSequence_o *pWVar84;
		UnityEngine_Vector3_o *pUVar85;
		int iVar86;
		Wardraft_CargoPlane_HoloPoke_Button_array *pWVar87;
		System_Collections_Generic_List_StationUi_WorldRect__o *pSVar88;
		Wardraft_CargoPlane_HoloPoke_Button_o *pWVar89;
		Wardraft_CargoPlane_StationHologram_o *pWVar90;
		float *pfVar91;
		int *piVar92;
		System_Int32_array *pSVar93;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Renderer_o *pUVar94;
		System_Collections_Generic_List_StationPhase__o **ppSVar95;
		Wardraft_CargoPlane_StationZone_o *__this_05;
		uint uVar96;
		System_Collections_Generic_List_BoxCollider__o *pSVar97;
		UnityEngine_Object_o *pUVar98;
		System_Text_StringBuilder_o *pSVar99;
		uint uVar100;
		int iVar101;
		Wardraft_Dev_StationV4SelfTest_o *__this_06;
		float fVar102;
		undefined4 uVar103;
		undefined4 uVar104;
		float fVar105;
		float fVar106;
		float fVar107;
		float fVar108;
		float fVar109;
		undefined4 uVar110;
		undefined4 uVar111;
		float fVar112;
		undefined4 uVar113;
		float __this_07;
		float __this_08;
		undefined4 uVar116;
		undefined4 uVar117;
		undefined4 uVar118;
		undefined4 uVar119;
		double dVar114;
		undefined8 uVar115;
		float fVar120;
		float fVar121;
		float fVar122;
		undefined4 uVar123;
		undefined8 in_d1;
		undefined4 uVar124;
		float fVar125;
		undefined4 uVar126;
		undefined4 uVar127;
		float fVar128;
		float fVar129;
		undefined4 uVar130;
		undefined4 uVar131;
		undefined4 uVar132;
		undefined4 uVar133;
		undefined4 uVar134;
		undefined4 uVar135;
		undefined4 uVar136;
		float fVar137;
		undefined4 uVar138;
		undefined4 uVar139;
		undefined4 uVar140;
		float fVar141;
		float fVar142;
		undefined4 uVar143;
		undefined4 uVar144;
		undefined4 uVar145;
		float fVar146;
		float fVar147;
		float fVar148;
		float fVar149;
		UnityEngine_Quaternion_o UVar150;
		UnityEngine_Quaternion_o UVar151;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar152;
		UnityEngine_Vector3_o UVar153;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar154;
		UnityEngine_Vector3_o UVar155;
		UnityEngine_Vector2_o item_09;
		undefined1 auVar156 [16];
		UnityEngine_Vector3_o point;
		float fStack_2f8;
		float fStack_2f4;
		UnityEngine_Object_o *pUStack_2d8;
		float fStack_2c0;
		UnityEngine_Bounds_o UStack_2a8;
		undefined1 uStack_290;
		bool bStack_28f;
		undefined2 uStack_28e;
		float fStack_28c;
		float fStack_288;
		float fStack_284;
		undefined8 uStack_280;
		undefined8 uStack_278;
		undefined8 uStack_270;
		undefined8 uStack_268;
		undefined8 uStack_260;
		undefined8 uStack_258;
		int iStack_250;
		int iStack_24c;
		undefined1 uStack_248;
		bool bStack_247;
		undefined2 uStack_246;
		float fStack_244;
		Il2CppObject *pIStack_240;
		Wardraft_Weapons_Attachments_GunSpec_o *pWStack_238;
		undefined1 auStack_230 [8];
		Il2CppObject *pIStack_228;
		undefined1 uStack_220;
		bool bStack_21f;
		undefined2 uStack_21e;
		undefined4 uStack_21c;
		Il2CppObject *pIStack_218;
		undefined1 auStack_210 [8];
		Il2CppObject *pIStack_208;
		long lStack_200;
		Wardraft_Dev_StationV4SelfTest__Test_d__19_o **ppWStack_1f8;
		undefined8 uStack_1f0;
		undefined8 uStack_1e8;
		Wardraft_Weapons_Attachments_GunSpec_o *pWStack_1e0;
		undefined8 uStack_1d8;
		undefined8 uStack_1d0;
		undefined8 uStack_1c0;
		undefined8 uStack_1b8;
		Wardraft_Weapons_Attachments_GunSpec_o *pWStack_1b0;
		undefined8 uStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		undefined8 uStack_190;
		undefined8 uStack_188;
		undefined8 uStack_180;
		undefined8 uStack_178;
		undefined8 uStack_170;
		undefined8 uStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_148 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_140 [4];
		System_TimeSpan_o SStack_138;
		System_Collections_Generic_List_Enumerator_T__o SStack_130;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		undefined8 uStack_f8;
		int iStack_e4;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		Wardraft_Weapons_Attachments_GunSpec_o *pWStack_d0;
		undefined8 uStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		Wardraft_Dev_StationV4SelfTest__Test_d__19_o *pWStack_a8;

		auVar156._8_8_ = method;
		auVar156._0_8_ = this;
		pWStack_a8 = this;
		uVar65 = auVar156._8_8_;
		uVar115 = auVar156._0_8_;
		uVar110 = (undefined4)((ulong)in_d1 >> 0x20);
		ppWStack_1f8 = &pWStack_a8;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._list = 0x0;
		SStack_c0._current = 0x0;
		iStack_e4 = 0;
		SStack_130._index = 0;
		SStack_130._version = 0;
		SStack_130._list = 0x0;
		SStack_130._current = 0x0;
		SStack_138._ticks = 0;
		aWStack_140[0].code = 0;
		aWStack_148[0].code = 0;
		uStack_1d0 = 0;
		uStack_d8 = 0;
		uStack_e0 = 0;
		uStack_c8 = 0;
		pWStack_d0 = 0x0;
		SStack_110._index = 0;
		SStack_110._version = 0;
		SStack_110._list = 0x0;
		uStack_f8 = 0;
		SStack_110._current = 0x0;
		uStack_168 = 0;
		uStack_170 = 0;
		uStack_158 = 0;
		uStack_160 = 0;
		uStack_188 = 0;
		uStack_190 = 0;
		uStack_178 = 0;
		uStack_180 = 0;
		uStack_1a8 = 0;
		pWStack_1b0 = 0x0;
		uStack_198 = 0;
		uStack_1a0 = 0;
		uStack_1b8 = 0;
		uStack_1c0 = 0;
		uStack_1e8 = 0;
		uStack_1f0 = 0;
		uStack_1d8 = 0;
		pWStack_1e0 = 0x0;
		lStack_200 = 0;
		piVar92 = &pWStack_a8.__1__state;
		if (0x49 < (uint)*piVar92) goto LAB_02b3a4b8;
		__this_06 = pWStack_a8.__4__this;
		switch(*piVar92) {
		case 0:
			*piVar92 = -1;
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar65 = extraout_x1_01;
			}
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar65 = extraout_x1_03;
			}
			pWVar18 = Wardraft_Dev_StationV4SelfTest_TypeInfo;
			Wardraft_Dev_StationV4SelfTest._Running_k__BackingField = true;
			if (__this_06 == null) {
				ThrowNullReferenceException(pWVar18,uVar65);
			}
			__this_06.fails = 0;
			pSVar99 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar99,"=== Attachment station v4 self-test ===\n");
			__this_06.r = pSVar99;
			func_0x026009b8(&__this_06.r,pSVar99);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar58 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<AttachmentStation>__);
			pWStack_a8._st_5__2 = pWVar58;
			func_0x026009b8();
			bVar28 = UnityEngine_Object.op_Equality(pWStack_a8._st_5__2,null);
			if (bVar28) {
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,false,"no station (load Menu_Plane)",in_x3);
				goto code_r0x02b374e8;
			}
			pWStack_a8._ui_5__3 = pWStack_a8._st_5__2.ui;
			func_0x026009b8();
			pWStack_a8._holo_5__4 = pWStack_a8._st_5__2.hologram;
			func_0x026009b8();
			pWStack_a8._seq_5__5 = pWStack_a8._st_5__2._Sequence_k__BackingField;
			func_0x026009b8();
			pSVar61 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_Loadout>_TypeInfo);
			FUN_04300e8c(pSVar61,Method_System_Collections_Generic_Dictionary<string,_Loadout>__ctor__);
			pWStack_a8._saved_5__6 = pSVar61;
			func_0x026009b8(&pWStack_a8._saved_5__6,pSVar61);
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar45 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
			System_Collections_Generic_List<object>.GetEnumerator(&uStack_290,pSVar45, Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
			SStack_c0._version = (int)fStack_284;
			SStack_c0._index = (int)fStack_288;
			SStack_c0._list =  CONCAT44(fStack_28c,CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
			SStack_c0._current = uStack_280;
			while (bVar28 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__), bVar28) {
				pSVar60 = *(System_String_o **)((long)SStack_c0._current + 0x10);
				pSVar61 = pWStack_a8._saved_5__6;
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WVar33 = Wardraft_Weapons_Attachments_LoadoutStore.Get(pSVar60);
				FUN_04301764(pSVar61,pSVar60,WVar33.code, Method_System_Collections_Generic_Dictionary<string,_Loadout>_set_Item__);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_Dispose__);
			uStack_290 = false;
			bStack_28f = false;
			System_Nullable<bool>.ctor(&uStack_290,false, Method_System_Nullable<bool>__ctor__);
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar14.value = bStack_28f;
			SVar14.hasValue = (bool)uStack_290;
			Wardraft_CargoPlane_StationZone.TestOn = SVar14;
			pWStack_a8._wait_5__7 = 0.0;
			goto code_r0x02b380e8;
		case 1:
			*piVar92 = -1;
		code_r0x02b380e8:
			if ((pWStack_a8._seq_5__5._Phase_k__BackingField != 0) && (fVar112 = pWStack_a8._wait_5__7, fVar112 < 3.0)) {
				fVar142 = UnityEngine_Time.get_deltaTime();
				pWStack_a8.__2__current = 0x0;
				pWStack_a8._wait_5__7 = fVar112 + fVar142;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				bVar28 = true;
				pWStack_a8.__1__state = 1;
				goto LAB_02b3e0d4;
			}
			pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar56,0.4);
			pWStack_a8.__2__current = pIVar56;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
			iVar34 = 2;
			break;
		case 2:
			*piVar92 = -1;
			if (__this_06 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			if (__this_06.r == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			System_Text_StringBuilder.AppendLine(__this_06.r," A. toggle button -> instant deploy (+ stage sounds) -> close");
			if (pWStack_a8._seq_5__5._Phase_k__BackingField == 0) {
				bVar28 = Wardraft_CargoPlane_StationUi.get_OpenShown(pWStack_a8._ui_5__3);
				if (!bVar28) goto code_r0x02b3764c;
				bVar28 = Wardraft_CargoPlane_StationHologram.get_Visible(pWStack_a8._holo_5__4);
				if (bVar28) {
					bVar28 = false;
				}
				else {
					pWVar71 = pWStack_a8._st_5__2.panel;
					pUVar40 = UnityEngine_Component.get_gameObject(pWVar71);
					bVar28 = UnityEngine_GameObject.get_activeSelf(pUVar40);
					bVar28 = (bool)(~bVar28 & 1);
				}
			}
			else {
		code_r0x02b3764c:
				bVar28 = false;
			}
			uStack_248 = Wardraft_CargoPlane_StationUi.get_OpenShown(pWStack_a8._ui_5__3);
			pIVar56 = func_0x02600b74(bool_TypeInfo,&uStack_248);
			bVar32 = Wardraft_CargoPlane_StationHologram.get_Visible(pWStack_a8._holo_5__4);
			auStack_210[0] = bVar32;
			pIVar62 = func_0x02600b74(bool_TypeInfo,auStack_210);
			pMVar72 = 0x0;
			pSVar60 = System_String.Format("out of the zone: only the open button (button {0}, gun {1})",pIVar56,pIVar62);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
			uStack_290 = false;
			bStack_28f = false;
			System_Nullable<bool>.ctor(&uStack_290,true, Method_System_Nullable<bool>__ctor__);
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar11.value = bStack_28f;
			SVar11.hasValue = (bool)uStack_290;
			Wardraft_CargoPlane_StationZone.TestOn = SVar11;
			pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar56,0.4);
			pWStack_a8.__2__current = pIVar56;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
			iVar34 = 3;
			break;
		case 3:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._seq_5__5 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			if (pWStack_a8._seq_5__5._Phase_k__BackingField == 0) {
				if (pWStack_a8._ui_5__3 == null) {
					ThrowNullReferenceException(0,uVar65);
				}
				bVar28 = Wardraft_CargoPlane_StationUi.get_OpenShown(pWStack_a8._ui_5__3);
				if (!bVar28) goto code_r0x02b35a20;
				bVar28 = Wardraft_CargoPlane_StationUi.get_OpenLive(pWStack_a8._ui_5__3);
				if (bVar28) {
					pTVar70 = pWStack_a8._ui_5__3.openText;
					pSVar60 =  (*(pTVar70.klass.vtable)._65_get_text.methodPtr) (pTVar70,(pTVar70.klass.vtable)._65_get_text.method);
					bVar28 = System_String.op_Equality(pSVar60,"GUN ATTACHMENTS");
					if (bVar28) {
						bVar28 = Wardraft_CargoPlane_StationHologram.get_Visible(pWStack_a8._holo_5__4);
						if (bVar28) goto code_r0x02b35a20;
						pWVar71 = pWStack_a8._st_5__2.panel;
						pUVar40 = UnityEngine_Component.get_gameObject(pWVar71);
						bVar28 = UnityEngine_GameObject.get_activeSelf(pUVar40);
						bVar28 = (bool)(~bVar28 & 1);
					}
					else {
						bVar28 = false;
					}
				}
				else {
					bVar28 = false;
				}
			}
			else {
		code_r0x02b35a20:
				bVar28 = false;
			}
			pTVar70 = pWStack_a8._ui_5__3.openText;
			pIVar56 =  (*(pTVar70.klass.vtable)._65_get_text.methodPtr) (pTVar70,(pTVar70.klass.vtable)._65_get_text.method);
			uStack_290 = Wardraft_CargoPlane_StationUi.get_OpenLive(pWStack_a8._ui_5__3);
			pIVar62 = func_0x02600b74(bool_TypeInfo,&uStack_290);
			pMVar72 = 0x0;
			pSVar60 = System_String.Format("in the zone, idle: only the \"{0}\" button (live {1}); no gun, no panels",pIVar56,pIVar62);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
			pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar56,0.5);
			pWStack_a8.__2__current = pIVar56;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
			iVar34 = 4;
			break;
		case 4:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._seq_5__5 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			if (__this_06 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,pWStack_a8._seq_5__5._Phase_k__BackingField == 0,"standing there without pressing: stays idle (no auto-open)", in_x3);
			pWStack_a8._b_5__10 = pWStack_a8._ui_5__3.openButton;
			func_0x026009b8();
			pWStack_a8._tx_5__11 = pWStack_a8._ui_5__3.openText;
			func_0x026009b8();
			pUVar44 = TMPro_TextMeshPro.get_transform(pWStack_a8._tx_5__11);
			UVar152 = UnityEngine_Transform.get_position(pUVar44);
			pWVar89 = pWStack_a8._b_5__10;
			(pWStack_a8._before_5__12).x = UVar152.x;
			(pWStack_a8._before_5__12).y = UVar152.y;
			(pWStack_a8._before_5__12).z = UVar152.z;
			uVar127 = (pWVar89.normal).x;
			uVar133 = (pWVar89.normal).y;
			uVar104 = (pWVar89.center).x;
			uVar117 = (pWVar89.center).y;
			uStack_290 = false;
			bStack_28f = false;
			uStack_28e = 0;
			fStack_28c = 0.0;
			fStack_288 = 0.0;
			fStack_284 = 0.0;
			value.x = (float)uVar104 + (float)uVar127 * 0.03;
			value.z = (pWVar89.center).z + (pWVar89.normal).z * 0.03;
			value.y = (float)uVar117 + (float)uVar133 * 0.03;
			System_Nullable<Vector3>.ctor(&uStack_290,value, Method_System_Nullable<Vector3>__ctor__);
			pWVar83 = Wardraft_CargoPlane_HoloPoke_TypeInfo.static_fields;
			(pWVar83.TestTip).value.y = fStack_288;
			(pWVar83.TestTip).value.z = fStack_284;
			(pWVar83.TestTip).hasValue = (bool)uStack_290;
			*(int3 *)&(pWVar83.TestTip).field_0x1 = (int3)(CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)) >> 8);
			(pWVar83.TestTip).value.x = fStack_28c;
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 5;
			break;
		case 5:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 6;
			break;
		case 6:
			pWVar89 = pWStack_a8._b_5__10;
			pWStack_a8.__1__state = -1;
			if (pWVar89 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			uVar130 = (pWVar89.normal).x;
			uVar135 = (pWVar89.normal).y;
			uVar111 = (pWVar89.center).x;
			uVar118 = (pWVar89.center).y;
			uStack_290 = false;
			bStack_28f = false;
			uStack_28e = 0;
			fStack_28c = 0.0;
			fStack_288 = 0.0;
			fStack_284 = 0.0;
			value_00.x = (float)uVar111 + (float)uVar130 * -0.003;
			value_00.z = (pWVar89.center).z - (pWVar89.normal).z * 0.003;
			value_00.y = (float)uVar118 + (float)uVar135 * -0.003;
			System_Nullable<Vector3>.ctor(&uStack_290,value_00, Method_System_Nullable<Vector3>__ctor__);
			pWVar83 = Wardraft_CargoPlane_HoloPoke_TypeInfo.static_fields;
			(pWVar83.TestTip).value.y = fStack_288;
			(pWVar83.TestTip).value.z = fStack_284;
			(pWVar83.TestTip).hasValue = (bool)uStack_290;
			*(int3 *)&(pWVar83.TestTip).field_0x1 = (int3)(CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)) >> 8);
			(pWVar83.TestTip).value.x = fStack_28c;
			pWStack_a8._k_5__13 = 0;
		code_r0x02b360b4:
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 7;
			break;
		case 7:
			pWStack_a8.__1__state = -1;
			iVar34 = pWStack_a8._k_5__13 + 1;
			pWStack_a8._k_5__13 = iVar34;
			if (iVar34 < 4) goto code_r0x02b360b4;
			if (pWStack_a8._b_5__10 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			if (pWStack_a8._tx_5__11 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			fVar112 = pWStack_a8._b_5__10.depth;
			pUVar44 = TMPro_TextMeshPro.get_transform(pWStack_a8._tx_5__11);
			UVar152 = UnityEngine_Transform.get_position(pUVar44);
			pWVar89 = pWStack_a8._b_5__10;
			pWVar83 = Wardraft_CargoPlane_HoloPoke_TypeInfo.static_fields;
			fVar142 = ((UVar152.y - (pWStack_a8._before_5__12).y) * -(pWVar89.normal).y - (pWVar89.normal).x * (UVar152.x - (pWStack_a8._before_5__12).x)) - (UVar152.z - (pWStack_a8._before_5__12).z) * (pWVar89.normal).z;
			(pWVar83.TestTip).hasValue = false;
			*(undefined3 *)&(pWVar83.TestTip).field_0x1 = 0;
			(pWVar83.TestTip).value.x = 0.0;
			(pWVar83.TestTip).value.y = 0.0;
			(pWVar83.TestTip).value.z = 0.0;
			if (fVar112 <= 0.003) {
				bVar28 = false;
			}
			else {
				fVar105 = (float)NEON_fminnm(fVar112,0x3c23d70a);
				bVar28 = ABS(fVar142 - fVar105) < 0.0015;
			}
			fVar112 = fVar112 * 1000.0;
			uStack_290 = SUB41(fVar112,0);
			bStack_28f = SUB41((uint)fVar112 >> 8,0);
			uStack_28e = (undefined2)((uint)fVar112 >> 0x10);
			pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
			fVar142 = fVar142 * 1000.0;
			uStack_248 = SUB41(fVar142,0);
			bStack_247 = SUB41((uint)fVar142 >> 8,0);
			uStack_246 = (undefined2)((uint)fVar142 >> 0x10);
			pIVar62 = func_0x02600b74(float_TypeInfo,&uStack_248);
			pMVar72 = 0x0;
			pSVar60 = System_String.Format("open button pushed {0:F1} mm: its label moved {1:F1} mm in with it (down into the button)",pIVar56,pIVar62);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
			pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar56,0.3);
			pWStack_a8.__2__current = pIVar56;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
			iVar34 = 8;
			break;
		case 8:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._seq_5__5 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			if (pWStack_a8._seq_5__5._Phase_k__BackingField == 0) goto code_r0x02b36200;
			uStack_290 = false;
			bStack_28f = false;
			System_Nullable<bool>.ctor(&uStack_290,false, Method_System_Nullable<bool>__ctor__);
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar10.value = bStack_28f;
			SVar10.hasValue = (bool)uStack_290;
			Wardraft_CargoPlane_StationZone.TestOn = SVar10;
			goto code_r0x02b361d4;
		case 9:
			*piVar92 = -1;
		code_r0x02b361d4:
			if (pWStack_a8._seq_5__5._Phase_k__BackingField == 0) {
				uStack_290 = false;
				bStack_28f = false;
				System_Nullable<bool>.ctor(&uStack_290,true, Method_System_Nullable<bool>__ctor__);
				if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SVar13.value = bStack_28f;
				SVar13.hasValue = (bool)uStack_290;
				Wardraft_CargoPlane_StationZone.TestOn = SVar13;
				pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar56,0.4);
				pWStack_a8.__2__current = pIVar56;
				func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
				iVar34 = 10;
			}
			else {
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 9;
			}
			break;
		case 10:
			*piVar92 = -1;
		code_r0x02b36200:
			pWStack_a8._b_5__10 = 0x0;
			func_0x026009b8(&pWStack_a8._b_5__10,0);
			pWStack_a8._tx_5__11 = 0x0;
			func_0x026009b8(&pWStack_a8._tx_5__11,0);
			(pWStack_a8._before_5__12).x = 0.0;
			(pWStack_a8._before_5__12).y = 0.0;
			*(undefined8 *)&(pWStack_a8._before_5__12).z = 0x100000000;
			goto code_r0x02b3622c;
		case 0xb:
			*piVar92 = -1;
			goto code_r0x02b365c8;
		case 0xc:
			pWStack_a8.__1__state = -1;
			iVar34 = pWStack_a8._f_5__23 + 1;
			pWStack_a8._f_5__23 = iVar34;
			if (0x27 < iVar34) {
				if (pWStack_a8._seq_5__5 == null) {
					ThrowNullReferenceException(0,uVar65);
				}
				Wardraft_CargoPlane_StationSequence.remove_Changed(pWStack_a8._seq_5__5,pWStack_a8._rec_5__14);
				pSVar60 = System_String.Join<Int32Enum>(" > ", pWStack_a8.__8__1.phases,Method_System_String_Join<StationPhase>__);
				bVar28 = System_String.op_Equality(pSVar60,"Deploying > Deployed");
				iVar34 = pWStack_a8._k_5__13;
				uStack_290 = (byte)iVar34;
				bStack_28f = SUB41((uint)iVar34 >> 8,0);
				uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
				pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
				pMVar72 = 0x0;
				pSVar60 = System_String.Format("visit {0}: one fast poke -> phases {1}",pIVar56,pSVar60);
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
				fVar112 = pWStack_a8._seq_5__5.OpenHoldSeconds;
				fVar142 = (pWStack_a8._tDeployed_5__22 - pWStack_a8._tDeployStart_5__17) - fVar112;
				if (((pWStack_a8._sawRowMid_5__20 & pWStack_a8._sawPanelMid_5__19 & (1.25 < fVar142 && fVar142 < 1.7) & pWStack_a8._sawRings_5__21) == 0) || (pWStack_a8._tGun_5__18 <= 0.0)) {
					bVar28 = false;
				}
				else {
					bVar28 = (pWStack_a8._tGun_5__18 - pWStack_a8._tDeployStart_5__17) - fVar112 < 0.25;
				}
				pSVar41 = func_0x02600adc(object___TypeInfo,6);
				iVar34 = pWStack_a8._k_5__13;
				uStack_248 = (byte)iVar34;
				bStack_247 = SUB41((uint)iVar34 >> 8,0);
				uStack_246 = (undefined2)((uint)iVar34 >> 0x10);
				pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_248);
				pSVar41[0] = pIVar56;
				func_0x026009b8(pSVar41.m_Items,pIVar56);
				auStack_210._0_4_ = fVar142;
				pIVar56 = func_0x02600b74(float_TypeInfo,auStack_210);
				pSVar41[1] = pIVar56;
				func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
				auStack_230[0] = pWStack_a8._sawRings_5__21;
				pIVar56 = func_0x02600b74(bool_TypeInfo,auStack_230);
				pSVar41[2] = pIVar56;
				func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
				fVar112 = pWStack_a8._tGun_5__18 - pWStack_a8._tDeployStart_5__17;
				uStack_220 = SUB41(fVar112,0);
				bStack_21f = SUB41((uint)fVar112 >> 8,0);
				uStack_21e = (undefined2)((uint)fVar112 >> 0x10);
				pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_220);
				pSVar41[3] = pIVar56;
				func_0x026009b8(pSVar41.m_Items + 3,pIVar56);
				iStack_24c = CONCAT31(iStack_24c._1_3_,pWStack_a8._sawPanelMid_5__19);
				pIVar56 = func_0x02600b74(bool_TypeInfo,&iStack_24c);
				pSVar41[4] = pIVar56;
				func_0x026009b8(pSVar41.m_Items + 4,pIVar56);
				iStack_250 = CONCAT31(iStack_250._1_3_,pWStack_a8._sawRowMid_5__20);
				pIVar56 = func_0x02600b74(bool_TypeInfo,&iStack_250);
				pSVar41[5] = pIVar56;
				func_0x026009b8(pSVar41.m_Items + 5,pIVar56);
				pSVar60 = System_String.Format("visit {0}: deployment {1:F2} s; rings spun up {2}, gun builds in {3:F2} s in, panels unfolding {4}, gun row sweeping {5}",pSVar41);
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
				pSVar42 = pWStack_a8._st_5__2.SoundLog;
				pSVar60 =  Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_GetRange__;
				lVar59 = FUN_03589c80(pSVar42,pWStack_a8._sounds0_5__15, pSVar42._size - pWStack_a8._sounds0_5__15);
				pSVar45 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar45, Method_System_Collections_Generic_List<string>__ctor__);
				FUN_03589bb8(&uStack_290,lVar59, Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_GetEnumerator__);
				uStack_d8 = CONCAT44(fStack_284,fStack_288);
				uStack_e0 = CONCAT44(fStack_28c,CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
				uStack_c8 = uStack_278;
				pWStack_d0 = uStack_280;
				while (uVar57 = FUN_0444d5cc(&uStack_e0, Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_float,_int>>_MoveNext__), pMVar72 = Method_System_Collections_Generic_List<string>_Add__, (uVar57 & 1) != 0) {
					pSVar41 = pSVar45._items;
					pSVar45._version = pSVar45._version + 1;
					uVar37 = pSVar45._size;
					if (uVar37 < (uint)pSVar41.Length) {
						pSVar45._size = uVar37 + 1;
						pSVar41[(int)uVar37] = pWStack_d0;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar45,pWStack_d0, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70));
					}
				}
				FUN_0444d5c8(&uStack_e0, Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_float,_int>>_Dispose__);
				iVar35 = 0;
				iVar34 = 0;
				do {
					bVar28 = Wardraft_CargoPlane_StationUi.SlotShown(pWStack_a8._ui_5__3,(byte)iVar34);
					iVar34 = iVar34 + 1;
					iVar35 = iVar35 + (uint)bVar28;
				} while (iVar34 != 5);
				pSVar54 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_float>>_TypeInfo);
				System_Collections_Generic_List<ValueTuple<object,_float>>.ctor(pSVar54, Method_System_Collections_Generic_List<ValueTuple<string,_float>>__ctor__);
				uStack_290 = false;
				bStack_28f = false;
				uStack_28e = 0;
				fStack_28c = 0.0;
				fStack_288 = 0.0;
				fStack_284 = 0.0;
				System_ValueTuple<object,_float>.ctor(&uStack_290, "click",0.0, Method_System_ValueTuple<string,_float>__ctor__);
				pMVar72 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
				item.Item1._1_1_ = bStack_28f;
				item.Item1._0_1_ = (bool)uStack_290;
				item.Item1._2_2_ = uStack_28e;
				item.Item1._4_4_ = fStack_28c;
				item.Item2 = fStack_288;
				item._12_4_ = fStack_284;
				pSVar41 = pSVar54._items;
				pSVar54._version = pSVar54._version + 1;
				uVar37 = pSVar54._size;
				if (uVar37 < (uint)pSVar41.Length) {
					pSVar54._size = uVar37 + 1;
					pSVar41[(long)(int)uVar37 * 2] =  CONCAT44(fStack_28c,CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
					pSVar41[(long)(int)uVar37 * 2 + 1] = CONCAT44(fStack_284,fStack_288);
					func_0x026009b8(pSVar41.m_Items + (long)(int)uVar37 * 2,0);
				}
				else {
					pSVar60 = *(System_String_o **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar54,item,pSVar60);
				}
				uStack_248 = false;
				bStack_247 = false;
				uStack_246 = 0;
				fStack_244 = 0.0;
				pIStack_240 = 0x0;
				System_ValueTuple<object,_float>.ctor(&uStack_248, "power-up",0.0, Method_System_ValueTuple<string,_float>__ctor__);
				pMVar72 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
				item_01.Item1._1_1_ = bStack_247;
				item_01.Item1._0_1_ = (bool)uStack_248;
				item_01.Item1._2_2_ = uStack_246;
				item_01.Item1._4_4_ = fStack_244;
				item_01._8_8_ = pIStack_240;
				pSVar41 = pSVar54._items;
				pSVar54._version = pSVar54._version + 1;
				uVar37 = pSVar54._size;
				if (uVar37 < (uint)pSVar41.Length) {
					pSVar54._size = uVar37 + 1;
					pSVar41[(long)(int)uVar37 * 2] =  CONCAT44(fStack_244,CONCAT22(uStack_246,CONCAT11(bStack_247,uStack_248)));
					pSVar41[(long)(int)uVar37 * 2 + 1] = pIStack_240;
					func_0x026009b8(pSVar41.m_Items + (long)(int)uVar37 * 2,0);
				}
				else {
					pSVar60 = *(System_String_o **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar54,item_01,pSVar60);
				}
				auStack_210._0_4_ = 0;
				auStack_210._4_4_ = 0;
				pIStack_208 = 0x0;
				System_ValueTuple<object,_float>.ctor(auStack_210, "cone",0.0, Method_System_ValueTuple<string,_float>__ctor__);
				pMVar72 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
				item_07.Item1._4_4_ = auStack_210._4_4_;
				item_07.Item1._0_4_ = auStack_210._0_4_;
				item_07._8_8_ = pIStack_208;
				pSVar41 = pSVar54._items;
				pSVar54._version = pSVar54._version + 1;
				uVar37 = pSVar54._size;
				if (uVar37 < (uint)pSVar41.Length) {
					pSVar54._size = uVar37 + 1;
					pSVar41[(long)(int)uVar37 * 2] = CONCAT44(auStack_210._4_4_,auStack_210._0_4_);
					pSVar41[(long)(int)uVar37 * 2 + 1] = pIStack_208;
					func_0x026009b8(pSVar41.m_Items + (long)(int)uVar37 * 2,0);
				}
				else {
					pSVar60 = *(System_String_o **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar54,item_07,pSVar60);
				}
				uStack_220 = false;
				bStack_21f = false;
				uStack_21e = 0;
				uStack_21c = 0;
				pIStack_218 = 0x0;
				System_ValueTuple<object,_float>.ctor(&uStack_220, "rings",0.02, Method_System_ValueTuple<string,_float>__ctor__);
				pMVar72 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
				item_05.Item1._1_1_ = bStack_21f;
				item_05.Item1._0_1_ = (bool)uStack_220;
				item_05.Item1._2_2_ = uStack_21e;
				item_05.Item1._4_4_ = uStack_21c;
				item_05._8_8_ = pIStack_218;
				pSVar41 = pSVar54._items;
				pSVar54._version = pSVar54._version + 1;
				uVar37 = pSVar54._size;
				if (uVar37 < (uint)pSVar41.Length) {
					pSVar54._size = uVar37 + 1;
					pSVar41[(long)(int)uVar37 * 2] =  CONCAT44(uStack_21c,CONCAT22(uStack_21e,CONCAT11(bStack_21f,uStack_220)));
					pSVar41[(long)(int)uVar37 * 2 + 1] = pIStack_218;
					func_0x026009b8(pSVar41.m_Items + (long)(int)uVar37 * 2,0);
				}
				else {
					pSVar60 = *(System_String_o **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar54,item_05,pSVar60);
				}
				auStack_230._0_4_ = 0;
				auStack_230._4_4_ = 0;
				pIStack_228 = 0x0;
				System_ValueTuple<object,_float>.ctor(auStack_230, "gun",0.08, Method_System_ValueTuple<string,_float>__ctor__);
				pMVar72 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
				item_03.Item1._4_4_ = auStack_230._4_4_;
				item_03.Item1._0_4_ = auStack_230._0_4_;
				item_03._8_8_ = pIStack_228;
				pSVar41 = pSVar54._items;
				pSVar54._version = pSVar54._version + 1;
				uVar37 = pSVar54._size;
				if (uVar37 < (uint)pSVar41.Length) {
					pSVar54._size = uVar37 + 1;
					pSVar41[(long)(int)uVar37 * 2] = CONCAT44(auStack_230._4_4_,auStack_230._0_4_);
					pSVar41[(long)(int)uVar37 * 2 + 1] = pIStack_228;
					func_0x026009b8(pSVar41.m_Items + (long)(int)uVar37 * 2,0);
				}
				else {
					pSVar60 = *(System_String_o **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar54,item_03,pSVar60);
				}
				iStack_e4 = 0;
				if (0 < iVar35) {
					do {
						pSVar63 = System_Int32.ToString((int)&iStack_e4);
						pSVar63 = System_String.Concat("panel",pSVar63);
						fVar112 = Wardraft_CargoPlane_StationSequence.PanelAt(iStack_e4);
						uStack_290 = false;
						bStack_28f = false;
						uStack_28e = 0;
						fStack_28c = 0.0;
						fStack_288 = 0.0;
						fStack_284 = 0.0;
						System_ValueTuple<object,_float>.ctor(&uStack_290,pSVar63, fVar112,Method_System_ValueTuple<string,_float>__ctor__);
						pMVar72 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
						item_00.Item1._1_1_ = bStack_28f;
						item_00.Item1._0_1_ = (bool)uStack_290;
						item_00.Item1._2_2_ = uStack_28e;
						item_00.Item1._4_4_ = fStack_28c;
						item_00.Item2 = fStack_288;
						item_00._12_4_ = fStack_284;
						pSVar41 = pSVar54._items;
						pSVar54._version = pSVar54._version + 1;
						uVar37 = pSVar54._size;
						if (uVar37 < (uint)pSVar41.Length) {
							pSVar54._size = uVar37 + 1;
							pSVar41[(long)(int)uVar37 * 2] =  CONCAT44(fStack_28c,CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
							pSVar41[(long)(int)uVar37 * 2 + 1] = CONCAT44(fStack_284,fStack_288);
							func_0x026009b8(pSVar41.m_Items + (long)(int)uVar37 * 2,0);
						}
						else {
							pSVar60 = *(System_String_o **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar54,item_00,pSVar60);
						}
						iStack_e4 = iStack_e4 + 1;
					} while (iStack_e4 < iVar35);
				}
				uStack_248 = false;
				bStack_247 = false;
				uStack_246 = 0;
				fStack_244 = 0.0;
				pIStack_240 = 0x0;
				System_ValueTuple<object,_float>.ctor(&uStack_248, "stats",0.72, Method_System_ValueTuple<string,_float>__ctor__);
				pMVar72 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
				item_02.Item1._1_1_ = bStack_247;
				item_02.Item1._0_1_ = (bool)uStack_248;
				item_02.Item1._2_2_ = uStack_246;
				item_02.Item1._4_4_ = fStack_244;
				item_02._8_8_ = pIStack_240;
				pSVar41 = pSVar54._items;
				pSVar54._version = pSVar54._version + 1;
				uVar37 = pSVar54._size;
				if (uVar37 < (uint)pSVar41.Length) {
					pSVar54._size = uVar37 + 1;
					pSVar41[(long)(int)uVar37 * 2] =  CONCAT44(fStack_244,CONCAT22(uStack_246,CONCAT11(bStack_247,uStack_248)));
					pSVar41[(long)(int)uVar37 * 2 + 1] = pIStack_240;
					func_0x026009b8(pSVar41.m_Items + (long)(int)uVar37 * 2,0);
				}
				else {
					pSVar60 = *(System_String_o **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar54,item_02,pSVar60);
				}
				auStack_210._0_4_ = 0;
				auStack_210._4_4_ = 0;
				pIStack_208 = 0x0;
				System_ValueTuple<object,_float>.ctor(auStack_210, "row",0.84, Method_System_ValueTuple<string,_float>__ctor__);
				pMVar72 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
				item_08.Item1._4_4_ = auStack_210._4_4_;
				item_08.Item1._0_4_ = auStack_210._0_4_;
				item_08._8_8_ = pIStack_208;
				pSVar41 = pSVar54._items;
				pSVar54._version = pSVar54._version + 1;
				uVar37 = pSVar54._size;
				if (uVar37 < (uint)pSVar41.Length) {
					pSVar54._size = uVar37 + 1;
					pSVar41[(long)(int)uVar37 * 2] = CONCAT44(auStack_210._4_4_,auStack_210._0_4_);
					pSVar41[(long)(int)uVar37 * 2 + 1] = pIStack_208;
					func_0x026009b8(pSVar41.m_Items + (long)(int)uVar37 * 2,0);
				}
				else {
					pSVar60 = *(System_String_o **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar54,item_08,pSVar60);
				}
				uStack_220 = false;
				bStack_21f = false;
				uStack_21e = 0;
				uStack_21c = 0;
				pIStack_218 = 0x0;
				System_ValueTuple<object,_float>.ctor(&uStack_220, "deployed",1.4, Method_System_ValueTuple<string,_float>__ctor__);
				pMVar72 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
				item_06.Item1._1_1_ = bStack_21f;
				item_06.Item1._0_1_ = (bool)uStack_220;
				item_06.Item1._2_2_ = uStack_21e;
				item_06.Item1._4_4_ = uStack_21c;
				item_06._8_8_ = pIStack_218;
				pSVar41 = pSVar54._items;
				pSVar54._version = pSVar54._version + 1;
				uVar37 = pSVar54._size;
				if (uVar37 < (uint)pSVar41.Length) {
					pSVar54._size = uVar37 + 1;
					pSVar41[(long)(int)uVar37 * 2] =  CONCAT44(uStack_21c,CONCAT22(uStack_21e,CONCAT11(bStack_21f,uStack_220)));
					pSVar41[(long)(int)uVar37 * 2 + 1] = pIStack_218;
					func_0x026009b8(pSVar41.m_Items + (long)(int)uVar37 * 2,0);
				}
				else {
					pSVar60 = *(System_String_o **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar54,item_06,pSVar60);
				}
				auStack_230._0_4_ = 0.0;
				auStack_230._4_4_ = 0;
				pIStack_228 = 0x0;
				System_ValueTuple<object,_float>.ctor(auStack_230, "idle",1.4, Method_System_ValueTuple<string,_float>__ctor__);
				pMVar72 = Method_System_Collections_Generic_List<ValueTuple<string,_float>>_Add__;
				item_04.Item1._4_4_ = auStack_230._4_4_;
				item_04.Item1._0_4_ = auStack_230._0_4_;
				item_04._8_8_ = pIStack_228;
				pSVar41 = pSVar54._items;
				pSVar54._version = pSVar54._version + 1;
				uVar37 = pSVar54._size;
				if (uVar37 < (uint)pSVar41.Length) {
					pSVar54._size = uVar37 + 1;
					pSVar41[(long)(int)uVar37 * 2] = CONCAT44(auStack_230._4_4_,auStack_230._0_4_);
					pSVar41[(long)(int)uVar37 * 2 + 1] = pIStack_228;
					func_0x026009b8(pSVar41.m_Items + (long)(int)uVar37 * 2,0);
				}
				else {
					pSVar60 = *(System_String_o **)(*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar54,item_04,pSVar60);
				}
				pSVar63 = "";
				System_Collections_Generic_List<ValueTuple<object,_float>>.GetEnumerator(&uStack_290,pSVar54,  Method_System_Collections_Generic_List<ValueTuple<string,_float>>_GetEnumerator__);
				SStack_110._version = (int)fStack_284;
				SStack_110._index = (int)fStack_288;
				SStack_110._list =  CONCAT44(fStack_28c,CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
				uStack_f8 = uStack_278;
				SStack_110._current = uStack_280;
				iVar34 = 0;
				while (bVar28 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_float>>.MoveNext(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_float>>_MoveNext__), uVar65 = uStack_f8, pIVar56 = SStack_110._current, bVar28) {
					iVar35 = System_Collections_Generic_List<object>.IndexOf(pSVar45,SStack_110._current,  Method_System_Collections_Generic_List<string>_IndexOf__);
					if (iVar35 < 0) {
						pSVar60 = ":missing";
						pSVar63 = System_String.Concat(pSVar63," ",pIVar56, ":missing");
					}
					else {
						FUN_03588d44(lVar59,iVar35, Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_get_Item__);
						if (((float)uVar65 + 0.06 < extraout_w1) || (extraout_w1 + 0.0001 < (float)uVar65)) {
							uStack_290 = SUB41(extraout_w1,0);
							bStack_28f = SUB41((uint)extraout_w1 >> 8,0);
							uStack_28e = (undefined2)((uint)extraout_w1 >> 0x10);
							pIVar62 = func_0x02600b74(float_TypeInfo,&uStack_290);
							uStack_248 = (byte)uVar65;
							bStack_247 = SUB81((ulong)uVar65 >> 8,0);
							uStack_246 = (undefined2)((ulong)uVar65 >> 0x10);
							pSVar60 = func_0x02600b74(float_TypeInfo,&uStack_248);
							pSVar66 = System_String.Format(" {0}@{1:F2}(want {2:F2})",pIVar56,pIVar62,pSVar60);
							pSVar63 = System_String.Concat(pSVar63,pSVar66);
						}
						else {
							iVar34 = iVar34 + 1;
						}
					}
				}
				System_Collections_Generic_List_Enumerator<ValueTuple<object,_float>>.Dispose(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_float>>_Dispose__);
				if (iVar34 == pSVar54._size) {
					bVar28 = Wardraft_CargoPlane_AttachmentStation.get_IdleHumOn(pWStack_a8._st_5__2);
				}
				else {
					bVar28 = false;
				}
				pSVar41 = func_0x02600adc(object___TypeInfo,6);
				iVar35 = pWStack_a8._k_5__13;
				uStack_290 = (byte)iVar35;
				bStack_28f = SUB41((uint)iVar35 >> 8,0);
				uStack_28e = (undefined2)((uint)iVar35 >> 0x10);
				pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
				pSVar41[0] = pIVar56;
				func_0x026009b8(pSVar41.m_Items,pIVar56);
				uStack_248 = (byte)iVar34;
				bStack_247 = SUB41((uint)iVar34 >> 8,0);
				uStack_246 = (undefined2)((uint)iVar34 >> 0x10);
				pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_248);
				pSVar41[1] = pIVar56;
				func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
				auStack_210._0_4_ = pSVar54._size;
				pIVar56 = func_0x02600b74(int_TypeInfo,auStack_210);
				pSVar41[2] = pIVar56;
				func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
				pSVar66 = System_String.Join(", ", pSVar45);
				pSVar41[3] = pSVar66;
				func_0x026009b8(pSVar41.m_Items + 3,pSVar66);
				pSVar66 = "visit {0}: deploy sounds {1}/{2} at their stage ({3}){4}; idle hum {5}";
				pSVar64 = "";
				if (0 < pSVar63._stringLength) {
					pSVar64 = System_String.Concat(" BAD:",pSVar63);
				}
				pSVar41[4] = pSVar64;
				func_0x026009b8(pSVar41.m_Items + 4,pSVar64);
				bVar32 = Wardraft_CargoPlane_AttachmentStation.get_IdleHumOn(pWStack_a8._st_5__2);
				ppSVar2 = &"on";
				if (!bVar32) {
					ppSVar2 = &"OFF";
				}
				pSVar63 = *ppSVar2;
				pSVar41[5] = pSVar63;
				func_0x026009b8(pSVar41.m_Items + 5,pSVar63);
				pSVar63 = System_String.Format(pSVar66,pSVar41);
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar63,pSVar60);
				pWVar58 = pWStack_a8._st_5__2;
				if (pWVar58 != null) {
					uVar57 = 0;
					fVar112 = 0.0;
					do {
						iVar34 = Wardraft_CargoPlane_AttachmentStation.get_GunCount(pWVar58);
						if (iVar34 <= (int)(uint)uVar57) {
							uVar73 = 0;
							do {
								bVar28 = Wardraft_CargoPlane_StationUi.SlotShown(pWStack_a8._ui_5__3,(byte)uVar73);
								if (bVar28) {
									pWVar39 = pWStack_a8._ui_5__3;
									pWVar87 = pWVar39.prevButtons;
									uVar57 = (ulong)((int)uVar57 + 2);
									if (pWVar87[uVar73].enabled != false) {
										pWVar87 = pWVar39.nextButtons;
										if (pWVar87[uVar73].enabled != false) {
											fVar112 = (float)((int)fVar112 + 2);
										}
									}
								}
								uVar73 = uVar73 + 1;
							} while (uVar73 != 5);
							if (fVar112 == (float)uVar57) {
								bVar28 = Wardraft_CargoPlane_StationHologram.get_Visible(pWStack_a8._holo_5__4);
								if (bVar28) {
									pWVar71 = pWStack_a8._st_5__2.panel;
									pUVar40 = UnityEngine_Component.get_gameObject(pWVar71);
									bVar28 = UnityEngine_GameObject.get_activeSelf(pUVar40);
									if (bVar28) {
										bVar28 = Wardraft_CargoPlane_StationUi.get_OpenShown(pWStack_a8._ui_5__3);
										if (!bVar28) goto code_r0x02b3af98;
										pTVar70 = pWStack_a8._ui_5__3.openText;
										pSVar63 =  (*(pTVar70.klass.vtable)._65_get_text.methodPtr) (pTVar70,(pTVar70.klass.vtable)._65_get_text.method);
										bVar28 = System_String.op_Equality(pSVar63,"CLOSE");
									}
									else {
										bVar28 = false;
									}
								}
								else {
									bVar28 = false;
								}
							}
							else {
		code_r0x02b3af98:
								bVar28 = false;
							}
							pSVar41 = func_0x02600adc(object___TypeInfo,4);
							iVar34 = pWStack_a8._k_5__13;
							uStack_290 = (byte)iVar34;
							bStack_28f = SUB41((uint)iVar34 >> 8,0);
							uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
							pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
							pSVar41[0] = pIVar56;
							func_0x026009b8(pSVar41.m_Items,pIVar56);
							uStack_248 = SUB41(fVar112,0);
							bStack_247 = SUB41((uint)fVar112 >> 8,0);
							uStack_246 = (undefined2)((uint)fVar112 >> 0x10);
							pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_248);
							pSVar41[1] = pIVar56;
							func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
							auStack_210._0_4_ = (float)uVar57;
							pIVar56 = func_0x02600b74(int_TypeInfo,auStack_210);
							pSVar41[2] = pIVar56;
							func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
							pTVar70 = pWStack_a8._ui_5__3.openText;
							pIVar56 =  (*(pTVar70.klass.vtable)._65_get_text.methodPtr) (pTVar70,(pTVar70.klass.vtable)._65_get_text.method);
							pSVar41[3] = pIVar56;
							func_0x026009b8(pSVar41.m_Items + 3,pIVar56);
							pSVar63 = System_String.Format("visit {0}: deployed: {1}/{2} buttons live, gun + stats shown, the toggle now reads \"{3}\"",pSVar41);
							Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar63,pSVar60);
							if (pWStack_a8._k_5__13 != 1) {
								uStack_290 = false;
								bStack_28f = false;
								System_Nullable<bool>.ctor(&uStack_290,false, Method_System_Nullable<bool>__ctor__);
								if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								SVar15.value = bStack_28f;
								SVar15.hasValue = (bool)uStack_290;
								Wardraft_CargoPlane_StationZone.TestOn = SVar15;
								fVar112 = UnityEngine_Time.get_time();
								pWStack_a8._tc_5__25 = fVar112;
								pWStack_a8._collapsing_5__24 = false;
								goto code_r0x02b35908;
							}
							pSVar42 = pWStack_a8._st_5__2.SoundLog;
							if (pSVar42 == null)
							{
								ThrowNullReferenceException();
							}
							pWVar39 = pWStack_a8._ui_5__3;
							pWStack_a8._f_5__23 = pSVar42._size;
							pWVar39.openButton.lastPress = -10.0;
							Wardraft_CargoPlane_StationUi.TestPokeOpen(pWVar39);
							pWStack_a8._collapsing_5__24 = pWStack_a8._seq_5__5._Phase_k__BackingField == 3;
							fVar112 = UnityEngine_Time.get_time();
							pWStack_a8._tc_5__25 = fVar112;
							goto code_r0x02b35fe8;
						}
						pWVar87 = pWStack_a8._ui_5__3.gunButtons;
						ppWVar1 = pWVar87.m_Items + uVar57;
						pWVar58 = pWStack_a8._st_5__2;
						uVar57 = uVar57 + 1;
						fVar112 = (float)((int)fVar112 + (uint)(*ppWVar1).enabled);
					} while (pWVar58 != null);
				}
				ThrowNullReferenceException();
			}
			goto code_r0x02b36768;
		case 0xd:
			*piVar92 = -1;
		code_r0x02b35fe8:
			if ((pWStack_a8._seq_5__5._Phase_k__BackingField == 0) || (fVar112 = UnityEngine_Time.get_time(), 3.0 <= fVar112 - pWStack_a8._tc_5__25)) {
				pWStack_a8._f_5__26 = 0;
				goto code_r0x02b3779c;
			}
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0xd;
			break;
		case 0xe:
			pWStack_a8.__1__state = -1;
			iVar34 = pWStack_a8._f_5__26 + 1;
			pWStack_a8._f_5__26 = iVar34;
			if (0x27 < iVar34) {
				pWVar58 = pWStack_a8._st_5__2;
				if (pWVar58 != null) {
					iVar34 = pWStack_a8._f_5__23;
					bVar29 = 0;
					do {
						pSVar42 = pWVar58.SoundLog;
						if (pSVar42._size <= iVar34) {
							pWVar80 = pWStack_a8._ui_5__3._Poke_k__BackingField;
							pSVar51 = pWVar80.buttons;
							System_Collections_Generic_List<object>.GetEnumerator(&uStack_290, pSVar51,  Method_System_Collections_Generic_List<HoloPoke_Button>_GetEnumerator__);
							SStack_130._version = (int)fStack_284;
							SStack_130._index = (int)fStack_288;
							SStack_130._list =  CONCAT44(fStack_28c,CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
							bVar28 = false;
							SStack_130._current = uStack_280;
							goto code_r0x02b38038;
						}
						pSVar60 =  FUN_03588d44(pSVar42,iVar34, Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_get_Item__);
						bVar28 = System_String.op_Equality(pSVar60,"power-down");
						bVar29 = bVar28 | bVar29;
						iVar34 = iVar34 + 1;
						pWVar58 = pWStack_a8._st_5__2;
					} while (pWVar58 != null);
				}
				ThrowNullReferenceException();
			}
		code_r0x02b3779c:
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0xe;
			break;
		case 0xf:
			*piVar92 = -1;
		code_r0x02b35908:
			if ((pWStack_a8._seq_5__5._Phase_k__BackingField == 0) || (fVar112 = UnityEngine_Time.get_time(), 3.0 <= fVar112 - pWStack_a8._tc_5__25)) {
				fVar112 = UnityEngine_Time.get_time();
				pWStack_a8.__2__current = 0x0;
				pWStack_a8._collapse_5__27 = fVar112 - pWStack_a8._tc_5__25;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x10;
			}
			else {
				if (pWStack_a8._seq_5__5._Phase_k__BackingField == 3) {
					pWStack_a8._collapsing_5__24 = true;
				}
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0xf;
			}
			break;
		case 0x10:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x11;
			break;
		case 0x11:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._ui_5__3 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			pWVar80 = pWStack_a8._ui_5__3._Poke_k__BackingField;
			if (pWVar80 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			pSVar51 = pWVar80.buttons;
			if (pSVar51 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			System_Collections_Generic_List<object>.GetEnumerator(&uStack_290, pSVar51,  Method_System_Collections_Generic_List<HoloPoke_Button>_GetEnumerator__);
			SStack_130._version = (int)fStack_284;
			SStack_130._index = (int)fStack_288;
			SStack_130._list =  CONCAT44(fStack_28c,CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
			bVar28 = true;
			SStack_130._current = uStack_280;
			while (bVar32 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<HoloPoke_Button>_MoveNext__), bVar32) {
				iVar34 = 0xa0;
				if (*(char *)((long)&( ((long)SStack_130._current + 0x48)).klass + 4) != '\0') {
					iVar34 = 0;
				}
				if (iVar34 != 0xa0) {
					if (iVar34 != 0) goto code_r0x02b3817c;
					bVar28 = false;
				}
			}
			iVar34 = 0xa2;
		code_r0x02b3817c:
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<HoloPoke_Button>_Dispose__);
			if ((iVar34 == 0xa2) || (iVar34 == 0)) {
				if (pWStack_a8._collapsing_5__24 == false) {
		code_r0x02b3a4f4:
					bVar32 = false;
				}
				else {
					if (pWStack_a8._seq_5__5._Phase_k__BackingField == 0) {
						if (1.5 <= pWStack_a8._collapse_5__27) goto code_r0x02b3a4f4;
						bVar30 = Wardraft_CargoPlane_StationHologram.get_Visible(pWStack_a8._holo_5__4);
						bVar32 = false;
						if (!bVar30) {
							bVar32 = bVar28;
						}
					}
					else {
						bVar32 = false;
					}
				}
				fVar112 = pWStack_a8._collapse_5__27;
				uStack_290 = SUB41(fVar112,0);
				bStack_28f = SUB41((uint)fVar112 >> 8,0);
				uStack_28e = (undefined2)((uint)fVar112 >> 0x10);
				pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
				pSVar60 = System_String.Format("walking away collapses it in {0:F2} s (0.85 s close + the zone's exit); gun hidden, no live buttons",pIVar56);
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar32,pSVar60,in_x3);
				uStack_248 = false;
				bStack_247 = false;
				System_Nullable<bool>.ctor(&uStack_248,true, Method_System_Nullable<bool>__ctor__);
				if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SVar16.value = bStack_247;
				SVar16.hasValue = (bool)uStack_248;
				Wardraft_CargoPlane_StationZone.TestOn = SVar16;
				goto code_r0x02b3b164;
			}
			goto LAB_02b3a4b8;
		case 0x12:
			pWStack_a8.__8__1 = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__8__1,0);
			pWStack_a8._rec_5__14 = 0x0;
			func_0x026009b8(&pWStack_a8._rec_5__14,0);
			iVar34 = pWStack_a8._k_5__13 + 1;
			pWStack_a8._k_5__13 = iVar34;
			if (2 < iVar34) {
				pWStack_a8._k_5__13 = 0;
				pWStack_a8._sounds0_5__15 = 0;
		code_r0x02b36118:
				pWVar39 = pWStack_a8._ui_5__3;
				pWVar39.openButton.lastPress = -10.0;
				Wardraft_CargoPlane_StationUi.TestPokeOpen(pWVar39);
				pWStack_a8._sawRings_5__21 = pWStack_a8._seq_5__5._Phase_k__BackingField == 1;
				fVar112 = UnityEngine_Time.get_time();
				pWStack_a8._tDeployed_5__22 = fVar112;
				goto code_r0x02b368c8;
			}
		code_r0x02b3622c:
			pWVar53 =  func_0x02600c80(Wardraft_Dev_StationV4SelfTest_<>c__DisplayClass19_0_TypeInfo);
			System_Object.ctor(pWVar53);
			pWStack_a8.__8__1 = pWVar53;
			func_0x026009b8(&pWStack_a8.__8__1,pWVar53);
			pWVar53 = pWStack_a8.__8__1;
			pSVar54 =  func_0x02600c80(System_Collections_Generic_List<StationPhase>_TypeInfo);
			System_Collections_Generic_List<Int32Enum>.ctor(pSVar54, Method_System_Collections_Generic_List<StationPhase>__ctor__);
			ppSVar95 = &pWVar53.phases;
			*ppSVar95 = pSVar54;
			func_0x026009b8(ppSVar95,pSVar54);
			pWVar53 = pWStack_a8.__8__1;
			__this_01 = func_0x02600c80(System_Action<StationPhase>_TypeInfo);
			pMVar72 = 0x0;
			System_Action<Int32Enum>.ctor(__this_01,pWVar53, (longlong)Method_Wardraft_Dev_StationV4SelfTest_<>c__DisplayClass19_0_<Test>b__0__, 0x0);
			pWStack_a8._rec_5__14 = __this_01;
			func_0x026009b8(&pWStack_a8._rec_5__14,__this_01);
			Wardraft_CargoPlane_StationSequence.add_Changed(pWStack_a8._seq_5__5,pWStack_a8._rec_5__14);
			pWVar89 = pWStack_a8._ui_5__3.openButton;
			pWVar89.lastPress = -10.0;
			pSVar42 = pWStack_a8._st_5__2.SoundLog;
			pWStack_a8._sounds0_5__15 = pSVar42._size;
			iVar34 = UnityEngine_Time.get_frameCount();
			Wardraft_CargoPlane_StationUi.TestPokeOpen(pWStack_a8._ui_5__3);
			if (pWStack_a8._seq_5__5._Phase_k__BackingField == 1) {
				pWVar58 = pWStack_a8._st_5__2;
				if ((pWVar58._PressFrame_k__BackingField != iVar34) || (pWVar58._DeployStartFrame_k__BackingField != iVar34)) goto code_r0x02b36398;
				bVar28 = 0.0 < pWVar58.projector._ConeAlpha_k__BackingField;
			}
			else {
		code_r0x02b36398:
				bVar28 = false;
			}
			pSVar41 = func_0x02600adc(object___TypeInfo,5);
			iVar35 = pWStack_a8._k_5__13;
			uStack_290 = (byte)iVar35;
			bStack_28f = SUB41((uint)iVar35 >> 8,0);
			uStack_28e = (undefined2)((uint)iVar35 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[0] = pIVar56;
			func_0x026009b8(pSVar41.m_Items,pIVar56);
			iVar35 = pWStack_a8._st_5__2._PressFrame_k__BackingField;
			uStack_248 = (byte)iVar35;
			bStack_247 = SUB41((uint)iVar35 >> 8,0);
			uStack_246 = (undefined2)((uint)iVar35 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_248);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[1] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
			auStack_210._0_4_ = pWStack_a8._st_5__2._DeployStartFrame_k__BackingField;
			pIVar56 = func_0x02600b74(int_TypeInfo,auStack_210);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[2] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
			uStack_220 = (undefined1)iVar34;
			bStack_21f = SUB41((uint)iVar34 >> 8,0);
			uStack_21e = (undefined2)((uint)iVar34 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_220);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[3] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 3,pIVar56);
			pWVar81 = pWStack_a8._st_5__2.projector;
			auStack_230._0_4_ = pWVar81._ConeAlpha_k__BackingField;
			pIVar56 = func_0x02600b74(float_TypeInfo,auStack_230);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[4] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 4,pIVar56);
			pSVar60 = System_String.Format("visit {0}: the deploy starts on the press frame (press {1}, deploy {2}, poke {3}, cone {4:F2})",pSVar41);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
			fVar112 = UnityEngine_Time.get_time();
			pWStack_a8._t0_5__16 = fVar112;
			fVar112 = UnityEngine_Time.get_time();
			pWStack_a8._tDeployStart_5__17 = fVar112;
			pWStack_a8._tGun_5__18 = -1.0;
			pWStack_a8._sawPanelMid_5__19 = false;
			pWStack_a8._sawRowMid_5__20 = false;
			pWStack_a8._sawRings_5__21 = false;
		code_r0x02b365c8:
			if ((pWStack_a8._seq_5__5._Phase_k__BackingField == 2) || (fVar112 = UnityEngine_Time.get_time(), 8.0 <= fVar112 - pWStack_a8._t0_5__16)) {
				fVar112 = UnityEngine_Time.get_time();
				pWStack_a8._tDeployed_5__22 = fVar112;
				pWStack_a8._f_5__23 = 0;
		code_r0x02b36768:
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0xc;
			}
			else {
				if (pWStack_a8._seq_5__5._Phase_k__BackingField == 1) {
					bVar28 = Wardraft_CargoPlane_StationHologram.get_Visible(pWStack_a8._holo_5__4);
					if ((bVar28) && (pWStack_a8._tGun_5__18 < 0.0)) {
						fVar112 = UnityEngine_Time.get_time();
						pWStack_a8._tGun_5__18 = fVar112;
					}
				}
				if (pWStack_a8._seq_5__5._Phase_k__BackingField == 1) {
					pWVar71 = pWStack_a8._st_5__2.panel;
					pUVar40 = UnityEngine_Component.get_gameObject(pWVar71);
					bVar28 = UnityEngine_GameObject.get_activeSelf(pUVar40);
					if (bVar28) {
						pWVar71 = pWStack_a8._st_5__2.panel;
						pUVar44 = UnityEngine_Component.get_transform(pWVar71);
						UVar152 = UnityEngine_Transform.get_localScale(pUVar44);
						if (UVar152.y < 1.045) {
							pWStack_a8._sawPanelMid_5__19 = true;
						}
					}
				}
				if (pWStack_a8._seq_5__5._Phase_k__BackingField == 1) {
					fVar112 = pWStack_a8._ui_5__3.sweep;
					if ((0.05 < fVar112) && (fVar112 < 0.95)) {
						pWStack_a8._sawRowMid_5__20 = true;
					}
					pWVar81 = pWStack_a8._st_5__2.projector;
					if (1.5 < pWVar81._SpinMultiplier_k__BackingField) {
						pWStack_a8._sawRings_5__21 = true;
					}
				}
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0xb;
			}
			break;
		case 0x13:
			*piVar92 = -1;
		code_r0x02b368c8:
			if ((pWStack_a8._seq_5__5._Phase_k__BackingField == 2) || (fVar112 = UnityEngine_Time.get_time(), 4.0 <= fVar112 - pWStack_a8._tDeployed_5__22)) {
				pWVar39 = pWStack_a8._ui_5__3;
				pWVar39.openButton.lastPress = -10.0;
				Wardraft_CargoPlane_StationUi.TestPokeOpen(pWVar39);
				pWStack_a8._sawRowMid_5__20 = pWStack_a8._seq_5__5._Phase_k__BackingField == 3;
				fVar112 = UnityEngine_Time.get_time();
				pWStack_a8._tDeployed_5__22 = fVar112;
				goto code_r0x02b36964;
			}
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x13;
			break;
		case 0x14:
			*piVar92 = -1;
		code_r0x02b36964:
			if ((pWStack_a8._seq_5__5._Phase_k__BackingField == 0) || (fVar112 = UnityEngine_Time.get_time(), 3.0 <= fVar112 - pWStack_a8._tDeployed_5__22)) {
				pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar56,0.2);
				pWStack_a8.__2__current = pIVar56;
				func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
				iVar34 = 0x15;
			}
			else {
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x14;
			}
			break;
		case 0x15:
			pWStack_a8.__1__state = -1;
			if ((pWStack_a8._sawRowMid_5__20 & pWStack_a8._sawRings_5__21) != 0) {
				if (pWStack_a8._seq_5__5 == null) {
					ThrowNullReferenceException(uVar115,uVar65);
				}
				if (pWStack_a8._seq_5__5._Phase_k__BackingField == 0) {
					if (pWStack_a8._holo_5__4 == null) {
						ThrowNullReferenceException(0,uVar65);
					}
					bVar28 = Wardraft_CargoPlane_StationHologram.get_Visible(pWStack_a8._holo_5__4);
					if (!bVar28) {
						pWStack_a8._k_5__13 = pWStack_a8._k_5__13 + 1;
					}
				}
			}
			iVar34 = pWStack_a8._sounds0_5__15 + 1;
			pWStack_a8._sounds0_5__15 = iVar34;
			if (iVar34 < 10) goto code_r0x02b36118;
			iVar34 = pWStack_a8._k_5__13;
			uStack_290 = (byte)iVar34;
			bStack_28f = SUB41((uint)iVar34 >> 8,0);
			uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
			pSVar60 = System_String.Format("10 open / close cycles with the button: {0}/10 opened and closed",pIVar56);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,iVar34 == 10,pSVar60,in_x3);
			pSVar52 = Wardraft_Dev_StationV4SelfTest.SmoothClose(__this_06,pWStack_a8._st_5__2,pWStack_a8._seq_5__5,pWStack_a8._ui_5__3, pWStack_a8._holo_5__4,in_x5);
			pWStack_a8.__2__current = pSVar52;
			func_0x026009b8();
			iVar34 = 0x16;
			break;
		case 0x16:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._st_5__2 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			Wardraft_CargoPlane_AttachmentStation.TestDeployNow(pWStack_a8._st_5__2);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x17;
			break;
		case 0x17:
			pWVar58 = pWStack_a8._st_5__2;
			pWStack_a8.__1__state = -1;
			if (pWVar58 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			if (pWVar58.SoundLog == null) {
				ThrowNullReferenceException(pWVar58,uVar65);
			}
			pWStack_a8._k_5__13 = pWVar58.SoundLog._size;
			Wardraft_CargoPlane_AttachmentStation.TestSelectGun(pWVar58,"MartenC5Data");
			pWVar58 = pWStack_a8._st_5__2;
			iVar34 = pWVar58.index;
			iVar36 = Wardraft_CargoPlane_AttachmentStation.get_GunCount(pWVar58);
			iVar34 = iVar34 + 1;
			iVar35 = 0;
			if (iVar36 != 0) {
				iVar35 = iVar34 / iVar36;
			}
			Wardraft_CargoPlane_AttachmentStation.SelectGun(pWVar58,iVar34 - iVar35 * iVar36);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x18;
			break;
		case 0x18:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._st_5__2 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			Wardraft_CargoPlane_AttachmentStation.TestCycle(pWStack_a8._st_5__2,0,1);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x19;
			break;
		case 0x19:
			pWVar58 = pWStack_a8._st_5__2;
			pWStack_a8.__1__state = -1;
			if (pWVar58 != null) {
				iVar34 = pWStack_a8._k_5__13;
				bVar28 = false;
				bVar32 = false;
				do {
					uVar110 = (undefined4)((ulong)in_d1 >> 0x20);
					pSVar42 = pWVar58.SoundLog;
					if (pSVar42._size <= iVar34) {
						uStack_290 = bVar28;
						pIVar56 = func_0x02600b74(bool_TypeInfo,&uStack_290);
						uStack_248 = bVar32;
						pIVar62 = func_0x02600b74(bool_TypeInfo,&uStack_248);
						pMVar72 = 0x0;
						pSVar60 = System_String.Format("blips: gun switch {0}, attachment change {1}",pIVar56,pIVar62);
						Wardraft_Dev_StationV4SelfTest.Check(__this_06,(bool)(bVar32 & bVar28),pSVar60,pMVar72);
						Wardraft_CargoPlane_AttachmentStation.TestClose(pWStack_a8._st_5__2);
						fVar112 = UnityEngine_Time.get_time();
						pWStack_a8._tDeployed_5__22 = fVar112;
						goto code_r0x02b37604;
					}
					pSVar60 =  FUN_03588d44(pSVar42,iVar34, Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_get_Item__);
					bVar30 = System_String.op_Equality(pSVar60,"switch");
					pSVar42 = pWStack_a8._st_5__2.SoundLog;
					pSVar60 =  FUN_03588d44(pSVar42,iVar34, Method_System_Collections_Generic_List<ValueTuple<string,_float,_int>>_get_Item__);
					bVar31 = System_String.op_Equality(pSVar60,"change");
					bVar28 = (bool)(bVar30 | bVar28);
					bVar32 = (bool)(bVar31 | bVar32);
					iVar34 = iVar34 + 1;
					pWVar58 = pWStack_a8._st_5__2;
				} while (pWVar58 != null);
			}
			ThrowNullReferenceException();
		case 0x1a:
			*piVar92 = -1;
		code_r0x02b37604:
			pWVar84 = pWStack_a8._seq_5__5;
			if (pWVar84._Phase_k__BackingField != 0) {
				fVar112 = UnityEngine_Time.get_time();
				uVar110 = 0;
				if (fVar112 - pWStack_a8._tDeployed_5__22 < 3.0) {
					pWStack_a8.__2__current = 0x0;
					func_0x026009b8(&pWStack_a8.__2__current,0);
					iVar34 = 0x1a;
					break;
				}
				pWVar84 = pWStack_a8._seq_5__5;
			}
			iVar34 = pWVar84._Opens_k__BackingField;
			if (iVar34 < 0xc) {
				bVar28 = false;
			}
			else {
				bVar28 = 0xb < pWVar84._Closes_k__BackingField;
			}
			uStack_290 = (byte)iVar34;
			bStack_28f = SUB41((uint)iVar34 >> 8,0);
			uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
			iVar34 = pWStack_a8._seq_5__5._Closes_k__BackingField;
			uStack_248 = (byte)iVar34;
			bStack_247 = SUB41((uint)iVar34 >> 8,0);
			uStack_246 = (undefined2)((uint)iVar34 >> 0x10);
			pIVar62 = func_0x02600b74(int_TypeInfo,&uStack_248);
			pMVar72 = 0x0;
			pSVar60 = System_String.Format("opens / closes counted: {0} / {1}",pIVar56,pIVar62);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
			pWVar39 = pWStack_a8._st_5__2.ui;
			pUVar44 = UnityEngine_Component.get_transform(pWVar39);
			UVar152 = UnityEngine_Transform.get_position(pUVar44);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar152.x,CONCAT44(uVar110,UVar152.y));
			}
			pSVar41 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Collider>__);
			uVar37 = (uint)pSVar41.Length;
			if ((int)uVar37 < 1) {
				iVar34 = 0;
			}
			else {
				iVar34 = 0;
				uVar96 = 0;
				do {
					pUVar49 = pSVar41[(int)uVar96];
					pSVar60 = UnityEngine_Object.get_name(pUVar49);
					bVar28 = System_String.op_Equality(pSVar60,"Porthole");
					if (bVar28) {
		code_r0x02b379f0:
						UnityEngine_Collider.get_bounds(&uStack_290,pUVar49);
						if ((1.5 < (float)CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290))) && (UnityEngine_Collider.get_bounds(&uStack_290,pUVar49), ABS(fStack_288 - UVar152.z) < 1.1)) {
							iVar34 = iVar34 + 1;
						}
					}
					else {
						pSVar60 = UnityEngine_Object.get_name(pUVar49);
						bVar28 = System_String.op_Equality(pSVar60,"PortholeRim");
						if (bVar28) goto code_r0x02b379f0;
						pSVar60 = UnityEngine_Object.get_name(pUVar49);
						bVar28 = System_String.op_Equality(pSVar60,"PortholeLedge");
						if (bVar28) goto code_r0x02b379f0;
						pSVar60 = UnityEngine_Object.get_name(pUVar49);
						bVar28 = System_String.op_Equality(pSVar60,"WindowSill");
						if (bVar28) goto code_r0x02b379f0;
					}
					uVar37 = (uint)pSVar41.Length;
					uVar96 = uVar96 + 1;
				} while ((int)uVar96 < (int)uVar37);
			}
			uStack_290 = (byte)iVar34;
			bStack_28f = SUB41((uint)iVar34 >> 8,0);
			uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
			pSVar60 = System_String.Format("no window behind the station: {0} porthole parts within 1.1 m of it on the right wall",pIVar56);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,iVar34 == 0,pSVar60,pMVar72);
			Wardraft_CargoPlane_AttachmentStation.TestDeployNow(pWStack_a8._st_5__2);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x1b;
			break;
		case 0x1b:
			pWStack_a8._tDeployed_5__22 = 0.0;
			pWStack_a8._k_5__13 = 0;
			pWStack_a8.__1__state = -1;
			pWStack_a8._worstWhat_5__28 = "";
			func_0x026009b8(&pWStack_a8._worstWhat_5__28);
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar45 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
			System_Collections_Generic_List<object>.GetEnumerator(&uStack_248,pSVar45, Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
			fStack_288 = SUB84(pIStack_240,0);
			fStack_284 = (float)((ulong)pIStack_240 >> 0x20);
			uStack_290 = uStack_248;
			bStack_28f = bStack_247;
			uStack_28e = uStack_246;
			fStack_28c = fStack_244;
			uStack_280 = pWStack_238;
			(pWStack_a8.__7__wrap28)._current = pWStack_238;
			*(Il2CppObject **)&(pWStack_a8.__7__wrap28)._index = pIStack_240;
			(pWStack_a8.__7__wrap28)._list =  CONCAT44(fStack_244,CONCAT22(uStack_246,CONCAT11(bStack_247,uStack_248)));
			func_0x026009b8(&pWStack_a8.__7__wrap28,0);
			pWStack_a8.__1__state = -3;
			goto code_r0x02b3d508;
		case 0x1c:
			iVar34 = 0;
			pWStack_a8.__1__state = -3;
			pWStack_a8._sounds0_5__15 = 0;
			while (iVar34 < 5) {
				iVar34 = 0;
				pWStack_a8._f_5__23 = 0;
		code_r0x02b3d45c:
				pWVar68 = Wardraft_Weapons_Attachments_GunSpec.Options(pWStack_a8._spec_5__30,(byte)pWStack_a8._sounds0_5__15);
				if (iVar34 < (int)pWVar68.Length + 1) {
					if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_02 = System_Diagnostics_Stopwatch.StartNew();
					Wardraft_CargoPlane_AttachmentStation.TestCycle(pWStack_a8._st_5__2,(byte)pWStack_a8._sounds0_5__15,1);
					System_Diagnostics_Stopwatch.Stop(__this_02);
					pWStack_a8._k_5__13 = pWStack_a8._k_5__13 + 1;
					SStack_138 = System_Diagnostics_Stopwatch.get_Elapsed(__this_02);
					if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar114 = System_TimeSpan.get_TotalMilliseconds(&SStack_138);
					if ((double)pWStack_a8._tDeployed_5__22 < dVar114) {
						SStack_138 = System_Diagnostics_Stopwatch.get_Elapsed(__this_02);
						if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar114 = System_TimeSpan.get_TotalMilliseconds(&SStack_138);
						pWStack_a8._tDeployed_5__22 = (float)dVar114;
						pSVar60 = pWStack_a8._spec_5__30.display;
						uStack_290 = (byte)pWStack_a8._sounds0_5__15;
						pIVar56 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo,&uStack_290);
						pSVar60 = System_String.Format("{0} {1}",pSVar60,pIVar56);
						pWStack_a8._worstWhat_5__28 = pSVar60;
						func_0x026009b8();
					}
					pWStack_a8._f_5__26 = 0;
					goto code_r0x02b3d768;
				}
				iVar34 = pWStack_a8._sounds0_5__15 + 1;
				pWStack_a8._sounds0_5__15 = iVar34;
			}
			pSVar60 = pWStack_a8._spec_5__30.dataName;
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WVar33.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
			}
			Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar60,WVar33);
			pWStack_a8._spec_5__30 = 0x0;
			func_0x026009b8(&pWStack_a8._spec_5__30,0);
		code_r0x02b3d508:
			bVar28 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&pWStack_a8.__7__wrap28,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__);
			if (bVar28) {
				pWStack_a8._spec_5__30 = (pWStack_a8.__7__wrap28)._current;
				func_0x026009b8();
				Wardraft_CargoPlane_AttachmentStation.TestSelectGun(pWStack_a8._st_5__2,pWStack_a8._spec_5__30.dataName);
				pSVar60 = pWStack_a8._spec_5__30.dataName;
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WVar33.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
				}
				Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar60,WVar33);
				pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar56,1.2);
				pWStack_a8.__2__current = pIVar56;
				func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
				iVar34 = 0x1c;
			}
			else {
				Wardraft_Dev_StationV4SelfTest_<Test>d__19.<>m__Finally1(pWStack_a8,method_00);
				iVar34 = pWStack_a8._k_5__13;
				(pWStack_a8.__7__wrap28)._list = 0x0;
				(pWStack_a8.__7__wrap28)._index = 0;
				(pWStack_a8.__7__wrap28)._version = 0;
				(pWStack_a8.__7__wrap28)._current = 0x0;
				if (iVar34 < 1) {
					bVar28 = false;
				}
				else {
					bVar28 = pWStack_a8._tDeployed_5__22 < 4.0;
				}
				uStack_290 = (byte)iVar34;
				bStack_28f = SUB41((uint)iVar34 >> 8,0);
				uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
				pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
				fVar112 = pWStack_a8._tDeployed_5__22;
				uStack_248 = SUB41(fVar112,0);
				bStack_247 = SUB41((uint)fVar112 >> 8,0);
				uStack_246 = (undefined2)((uint)fVar112 >> 0x10);
				pIVar62 = func_0x02600b74(float_TypeInfo,&uStack_248);
				in_x3 = pWStack_a8._worstWhat_5__28;
				pSVar60 = System_String.Format("per-part swap: {0} swaps, slowest {1:F2} ms ({2}) (editor; < 4 ms = no hitch)",pIVar56,pIVar62,in_x3);
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,in_x3);
				Wardraft_CargoPlane_AttachmentStation.TestClose(pWStack_a8._st_5__2);
				fVar112 = UnityEngine_Time.get_time();
				pWStack_a8._tGun_5__18 = fVar112;
		code_r0x02b3d820:
				if ((pWStack_a8._seq_5__5._Phase_k__BackingField == 0) || (fVar112 = UnityEngine_Time.get_time(), 3.0 <= fVar112 - pWStack_a8._tGun_5__18)) {
					pWStack_a8._worstWhat_5__28 = 0x0;
					func_0x026009b8(&pWStack_a8._worstWhat_5__28,0);
					System_Text_StringBuilder.AppendLine(__this_06.r," C. zone");
					__this_05 = pWStack_a8._st_5__2.zone;
					pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._ui_5__3);
					iVar34 = 0;
					fVar112 = 0.0;
					iVar35 = 0;
					iVar36 = -0x46;
					do {
						fVar142 = 0.55;
						do {
							pSVar43 = func_0x02600adc(float___TypeInfo,3);
							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar43, _Field_<PrivateImplementationDetails>_C199985F9ECECB949816F9F4E243B8BA8F596E8055FC31F9A58ACB702C432831);
							if (0 < (int)*(ulong *)(pSVar43 + 0x18)) {
								uVar57 = 0;
								uVar73 = *(ulong *)(pSVar43 + 0x18) & 0xffffffff;
								do {
									uVar110 = *(undefined4 *)(pSVar43 + uVar57 * 4 + 0x20);
									auVar8._4_8_ = 0;
									auVar8._0_4_ = (float)iVar36 * 0.017453292;
									UVar150 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar8 << 0x20));
									auVar9._4_4_ = -fVar142;
									auVar9._0_4_ = uVar110;
									auVar9._8_4_ = 0;
									UVar152 = UnityEngine_Quaternion.op_Multiply(UVar150,(UnityEngine_Vector3_o)(auVar9 << 0x20));
									UVar152 = UnityEngine_Transform.TransformPoint(pUVar44,UVar152.x,UVar152.y,UVar152.z);
									bVar28 = Wardraft_CargoPlane_StationZone.Contains(__this_05,UVar152);
									if (0.55 < UVar152.x) {
										fVar112 = (float)((int)fVar112 + (uint)(UVar152.z < -0.4 && (UVar152.x < 1.58 && -1.6 < UVar152.z)));
									}
									uVar73 = (ulong)*(uint *)(pSVar43 + 0x18);
									uVar57 = uVar57 + 1;
									iVar34 = iVar34 + (uint)bVar28;
								} while ((long)uVar57 < (long)(int)*(uint *)(pSVar43 + 0x18));
								iVar35 = iVar35 + (int)uVar57;
							}
							fVar142 = fVar142 + 0.15;
						} while (fVar142 <= 1.151);
						bVar28 = iVar36 < 0x3d;
						iVar36 = iVar36 + 10;
					} while (bVar28);
					pSVar41 = func_0x02600adc(object___TypeInfo,4);
					uStack_290 = (byte)iVar34;
					bStack_28f = SUB41((uint)iVar34 >> 8,0);
					uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
					pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
					pSVar41[0] = pIVar56;
					func_0x026009b8(pSVar41.m_Items,pIVar56);
					uStack_248 = (byte)iVar35;
					bVar28 = (bool)uStack_248;
					bStack_247 = SUB41((uint)iVar35 >> 8,0);
					bVar32 = bStack_247;
					uStack_246 = (undefined2)((uint)iVar35 >> 0x10);
					uVar19 = uStack_246;
					pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_248);
					pSVar41[1] = pIVar56;
					func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
					auStack_210._0_4_ = fVar112;
					pIVar56 = func_0x02600b74(int_TypeInfo,auStack_210);
					pSVar41[2] = pIVar56;
					func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
					uStack_220 = bVar28;
					bStack_21f = bVar32;
					uStack_21e = uVar19;
					pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_220);
					pSVar41[3] = pIVar56;
					func_0x026009b8(pSVar41.m_Items + 3,pIVar56);
					pSVar60 = System_String.Format("head positions round the station front kept in the zone: v4 {0}/{1} (v3's zone: {2}/{3})",pSVar41);
					Wardraft_Dev_StationV4SelfTest.Check(__this_06,(int)fVar112 < iVar34 && (float)iVar35 * 0.85 <= (float)iVar34,pSVar60, in_x3);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_03 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<ArsenalPlatform>__);
					bVar28 = UnityEngine_Object.op_Inequality(__this_03,null);
					if (bVar28) {
						pUVar44 = UnityEngine_Component.get_transform(__this_03);
						bVar29 = 0;
						fVar112 = -0.5;
						do {
							fVar142 = -0.5;
							do {
								UVar152 = UnityEngine_Transform.TransformPoint(pUVar44,fVar112 * (__this_03.size).x,1.0, fVar142 * (__this_03.size).y);
								bVar28 = Wardraft_CargoPlane_StationZone.Contains(__this_05,UVar152);
								pUVar69 = UnityEngine_Component.get_transform(__this_05);
								UVar152 = UnityEngine_Transform.TransformPoint(pUVar69,fVar112 * (__this_05.size).x,1.0, fVar142 * (__this_05.size).y);
								bVar32 = Wardraft_CargoPlane_ArsenalPlatform.Contains(__this_03,UVar152);
								fVar142 = fVar142 + 0.05;
								if (bVar32 || bVar28) {
									bVar29 = 1;
								}
							} while (fVar142 <= 0.5);
							fVar112 = fVar112 + 0.05;
						} while (fVar112 <= 0.5);
					}
					else {
						bVar29 = 0;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar28 = UnityEngine_Object.op_Inequality(__this_03,null);
					fVar112 = (__this_05.size).x;
					uStack_290 = SUB41(fVar112,0);
					bStack_28f = SUB41((uint)fVar112 >> 8,0);
					uStack_28e = (undefined2)((uint)fVar112 >> 0x10);
					pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
					fVar112 = (__this_05.size).y;
					uStack_248 = SUB41(fVar112,0);
					bStack_247 = SUB41((uint)fVar112 >> 8,0);
					uStack_246 = (undefined2)((uint)fVar112 >> 0x10);
					pIVar62 = func_0x02600b74(float_TypeInfo,&uStack_248);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar32 = UnityEngine_Object.op_Inequality(__this_03,null);
					pSVar60 = "the station zone ({0:F2} x {1:F2} m) never overlaps the mirror zone ({2} m)";
					pSVar63 = "missing";
					if (bVar32) {
						pSVar63 = System_Single.ToString(__this_07,&__this_03.size, "F2");
						pSVar66 = System_Single.ToString(__this_08,&(__this_03.size).y, "F2");
						pSVar63 = System_String.Concat(pSVar63," x ",pSVar66);
					}
					pSVar60 = System_String.Format(pSVar60,pIVar56,pIVar62,pSVar63);
					Wardraft_Dev_StationV4SelfTest.Check(__this_06,(bool)(bVar28 & (bVar29 ^ 1)),pSVar60,pSVar63);
					System_Text_StringBuilder.AppendLine(__this_06.r," D. fitted touch shape (every gun)");
					Wardraft_CargoPlane_AttachmentStation.TestDeployNow(pWStack_a8._st_5__2);
					pWStack_a8.__2__current = 0x0;
					func_0x026009b8(&pWStack_a8.__2__current,0);
					iVar34 = 0x1f;
				}
				else {
					pWStack_a8.__2__current = 0x0;
					func_0x026009b8(&pWStack_a8.__2__current,0);
					iVar34 = 0x1e;
				}
			}
			break;
		case 0x1d:
			pWStack_a8.__1__state = -3;
			iVar34 = pWStack_a8._f_5__26 + 1;
			pWStack_a8._f_5__26 = iVar34;
			if (2 < iVar34) {
				iVar34 = pWStack_a8._f_5__23 + 1;
				pWStack_a8._f_5__23 = iVar34;
				goto code_r0x02b3d45c;
			}
		code_r0x02b3d768:
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x1d;
			break;
		case 0x1e:
			*piVar92 = -1;
			goto code_r0x02b3d820;
		case 0x1f:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x20;
			break;
		case 0x20:
			*piVar92 = -1;
			x = GorillaLocomotion_Player._instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar28 = UnityEngine_Object.op_Inequality(x,null);
			pWVar27 = pWStack_a8;
			if (bVar28) {
				iVar34 = UnityEngine_LayerMask.get_value(&x.locomotionEnabledLayers);
			}
			else {
				iVar34 = 1;
			}
			pWVar27._k_5__13 = iVar34;
			iVar34 = 0;
			pWStack_a8._sounds0_5__15 = -0x45c5;
			pWStack_a8._f_5__23 = 0;
			goto code_r0x02b3a8c8;
		case 0x21:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x22;
			break;
		case 0x22:
			*piVar92 = -1;
			pUVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0);
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationHologram.TestTips = pUVar38;
			func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,pUVar38);
			Wardraft_CargoPlane_StationHologram.TestSetYaw(pWStack_a8._holo_5__4,0.0);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x23;
			break;
		case 0x23:
			pWVar90 = pWStack_a8._holo_5__4;
			pWStack_a8.__1__state = -1;
			if (pWVar90 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			if (pWVar90.built == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			pUVar44 = pWVar90.pivot;
			pSVar41 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWVar90.built,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
			uVar37 = (uint)pSVar41.Length;
			if ((int)uVar37 < 1) {
				fVar112 = 0.0;
				fVar105 = 0.0;
				fVar142 = 0.0;
				fVar106 = 0.0;
				fVar146 = 0.0;
				fVar147 = 0.0;
			}
			else {
				bVar28 = false;
				uVar96 = 0;
				fVar147 = 0.0;
				fVar146 = 0.0;
				fVar106 = 0.0;
				fVar142 = 0.0;
				fVar105 = 0.0;
				fVar112 = 0.0;
				do {
					UnityEngine_Renderer.get_bounds(&uStack_290, pSVar41[(int)uVar96]);
					fVar120 = fStack_284;
					fVar107 = fStack_288;
					fVar141 = fStack_28c;
					fVar128 = (float)CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290));
					uVar100 = 0;
					uVar37 = 0;
					fVar137 = (float)uStack_280;
					fVar148 = uStack_280._4_4_;
					do {
						UVar152.y = fVar141 + fVar137 * (float)(int)((uVar37 & 2) - 1);
						UVar152.z = fVar107 + fVar148 * (float)(int)((uVar37 >> 1 & 2) - 1);
						UVar152.x = fVar128 + fVar120 * (float)(int)((uVar100 & 2) - 1);
						UVar152 = UnityEngine_Transform.InverseTransformPoint(pUVar44,UVar152);
						fVar125 = UVar152.z;
						fVar108 = UVar152.y;
						fVar149 = UVar152.x;
						if (bVar28) {
							fVar102 = fVar112 - fVar106;
							if (fVar149 <= fVar112 - fVar106) {
								fVar102 = fVar149;
							}
							fVar109 = fVar105 - fVar146;
							if (fVar108 <= fVar105 - fVar146) {
								fVar109 = fVar108;
							}
							fVar122 = fVar142 - fVar147;
							if (fVar125 <= fVar142 - fVar147) {
								fVar122 = fVar125;
							}
							fVar121 = fVar106 + fVar112;
							if (fVar106 + fVar112 <= fVar149) {
								fVar121 = fVar149;
							}
							fVar112 = fVar146 + fVar105;
							if (fVar146 + fVar105 <= fVar108) {
								fVar112 = fVar108;
							}
							fVar105 = fVar147 + fVar142;
							if (fVar147 + fVar142 <= fVar125) {
								fVar105 = fVar125;
							}
							fVar106 = (fVar121 - fVar102) * 0.5;
							fVar146 = (fVar112 - fVar109) * 0.5;
							fVar147 = (fVar105 - fVar122) * 0.5;
							fVar112 = fVar102 + fVar106;
							fVar142 = fVar122 + fVar147;
							fVar105 = fVar109 + fVar146;
						}
						else {
							pUVar76 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar106 = (pUVar76.zeroVector).x * 0.5;
							fVar146 = (pUVar76.zeroVector).y * 0.5;
							fVar147 = (pUVar76.zeroVector).z * 0.5;
							fVar112 = fVar149;
							fVar142 = fVar125;
							fVar105 = fVar108;
						}
						uVar37 = uVar37 + 1;
						uVar100 = uVar100 + 2;
						bVar28 = true;
					} while (uVar37 != 8);
					uVar37 = (uint)pSVar41.Length;
					uVar96 = uVar96 + 1;
					bVar28 = true;
				} while ((int)uVar96 < (int)uVar37);
			}
			pUVar76 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar141 = (pUVar76.zeroVector).x;
			fVar107 = (pUVar76.zeroVector).y;
			fVar120 = (pUVar76.zeroVector).z;
			pWStack_a8._t0_5__16 = 0.0;
			(pWStack_a8._empty_5__32).x = fVar141;
			(pWStack_a8._empty_5__32).y = fVar107;
			(pWStack_a8._empty_5__32).z = fVar120;
			iVar34 = 0;
			bVar28 = false;
			iVar35 = 0;
			do {
				iVar36 = 0;
				do {
					iVar101 = 0;
					do {
						UVar152 = UnityEngine_Transform.TransformPoint(pUVar44,(fVar112 - fVar106) + (fVar106 + fVar106) * (((float)iVar35 + 0.5) / 5.0), (fVar105 - fVar146) + (fVar146 + fVar146) * (((float)iVar36 + 0.5) / 14.0), (fVar142 - fVar147) + (fVar147 + fVar147) * (((float)iVar101 + 0.5) / 28.0));
						bVar32 = Wardraft_CargoPlane_StationHologram.Touches(pWStack_a8._holo_5__4,UVar152);
						if (bVar32) {
							iVar34 = iVar34 + 1;
						}
						else if (iVar36 - 2U < 8 && iVar35 == 2) {
							pWVar90 = pWStack_a8._holo_5__4;
							pMVar72 = extraout_x1_04;
							if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar72 = extraout_x1_05;
							}
							fVar141 = Wardraft_Dev_StationV4SelfTest.Clearance(pWVar90,UVar152,pMVar72);
							if (pWStack_a8._t0_5__16 < fVar141) {
								bVar28 = true;
								pWStack_a8._t0_5__16 = fVar141;
								(pWStack_a8._empty_5__32).x = UVar152.x;
								(pWStack_a8._empty_5__32).y = UVar152.y;
								(pWStack_a8._empty_5__32).z = UVar152.z;
							}
						}
						iVar101 = iVar101 + 1;
					} while (iVar101 != 0x1c);
					iVar36 = iVar36 + 1;
				} while (iVar36 != 0xe);
				iVar35 = iVar35 + 1;
			} while (iVar35 != 5);
			pWStack_a8._collapse_5__27 = (float)iVar34 / 1960.0;
			if (bVar28) {
				bVar28 = 0.02 <= pWStack_a8._t0_5__16;
			}
			else {
				bVar28 = false;
			}
			pWVar90 = pWStack_a8._holo_5__4;
			pWStack_a8._sawRowMid_5__20 = bVar28;
			pWStack_a8._tc_5__25 = pWVar90.yaw;
			if (pWStack_a8._sawRowMid_5__20 == false) goto code_r0x02b389e8;
			pUVar44 = UnityEngine_Component.get_transform(pWVar90);
			UVar152 = UnityEngine_Transform.get_right(pUVar44);
			(pWStack_a8._side_5__34).x = UVar152.x * 0.01;
			(pWStack_a8._side_5__34).y = UVar152.y * 0.01;
			(pWStack_a8._side_5__34).z = UVar152.z * 0.01;
			pUVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,1);
			uVar113 = (pWStack_a8._empty_5__32).x;
			uVar119 = (pWStack_a8._empty_5__32).y;
			fVar112 = (pWStack_a8._empty_5__32).z;
			uVar131 = (pWStack_a8._side_5__34).x;
			uVar136 = (pWStack_a8._side_5__34).y;
			fVar142 = (pWStack_a8._side_5__34).z;
			pUVar38[0].x = (float)uVar113 - (float)uVar131;
			pUVar38[0].y = (float)uVar119 - (float)uVar136;
			pUVar38[0].z = fVar112 - fVar142;
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationHologram.TestTips = pUVar38;
			func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,pUVar38);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x24;
			break;
		case 0x24:
			*piVar92 = -1;
			pUVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,1);
			uVar103 = (pWStack_a8._empty_5__32).x;
			uVar116 = (pWStack_a8._empty_5__32).y;
			fVar112 = (pWStack_a8._empty_5__32).z;
			uVar126 = (pWStack_a8._side_5__34).x;
			uVar132 = (pWStack_a8._side_5__34).y;
			fVar142 = (pWStack_a8._side_5__34).z;
			pUVar38[0].x = (float)uVar103 + (float)uVar126;
			pUVar38[0].y = (float)uVar116 + (float)uVar132;
			pUVar38[0].z = fVar112 + fVar142;
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationHologram.TestTips = pUVar38;
			func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,pUVar38);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x25;
			break;
		case 0x25:
			*piVar92 = -1;
			pUVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0);
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationHologram.TestTips = pUVar38;
			func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,pUVar38);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x26;
			break;
		case 0x26:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x27;
			break;
		case 0x27:
			pWVar90 = pWStack_a8._holo_5__4;
			pWStack_a8.__1__state = -1;
			(pWStack_a8._side_5__34).x = 0.0;
			(pWStack_a8._side_5__34).y = 0.0;
			(pWStack_a8._side_5__34).z = 0.0;
			if (pWVar90 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
		code_r0x02b389e8:
			fVar142 = pWVar90.yaw - pWStack_a8._tc_5__25;
			fVar142 = fVar142 + (float)(int)(fVar142 / 360.0) * -360.0;
			fVar112 = fVar142;
			if (360.0 < fVar142) {
				fVar112 = 360.0;
			}
			if (fVar142 < 0.0) {
				fVar112 = 0.0;
			}
			fVar142 = fVar112 + -360.0;
			if (fVar112 <= 180.0) {
				fVar142 = fVar112;
			}
			pWStack_a8._turnedEmpty_5__33 = ABS(pWVar90.spin) + ABS(fVar142);
			pSVar97 = pWVar90.boxes;
			pSVar77 = pSVar97.klass;
			uVar5._0_1_ = (pSVar77._2).rank;
			uVar5._1_1_ = (pSVar77._2).minimumAlignment;
			uVar57 = (ulong)uVar5;
			if (uVar57 != 0) {
				piVar92 = &((pSVar77._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar92 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BoxCollider>_TypeInfo) {
						pVVar46 = &(pSVar77.vtable)._0_Equals + *piVar92;
						goto code_r0x02b38aa4;
					}
					uVar57 = uVar57 - 1;
					piVar92 = piVar92 + 4;
				} while (uVar57 != 0);
			}
			pVVar46 = (VirtualInvokeData *) func_0x025e35b8(pSVar97,System_Collections_Generic_IEnumerable<BoxCollider>_TypeInfo,0);
		code_r0x02b38aa4:
			plVar47 = (long *)(*pVVar46.methodPtr)(pSVar97,pVVar46.method);
			pUStack_2d8 = 0x0;
			pUVar49 = pUStack_2d8;
			fVar112 = 0.0;
		code_r0x02b38af8:
			do {
				pUStack_2d8 = pUVar49;
				lVar59 = *plVar47;
				uVar57 = (ulong)*(ushort *)(lVar59 + 0x12e);
				if (uVar57 != 0) {
					piVar92 = (int *)(*(long *)(lVar59 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar92 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar48 = (undefined8 *)(lVar59 + (long)*piVar92 * 0x10 + 0x138);
							goto code_r0x02b38b44;
						}
						uVar57 = uVar57 - 1;
						piVar92 = piVar92 + 4;
					} while (uVar57 != 0);
				}
				puVar48 = (undefined8 *)func_0x025e35b8(plVar47,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02b38b44:
				uVar57 = (*(code *)*puVar48)(plVar47,puVar48[1]);
				if ((uVar57 & 1) == 0) {
					iVar34 = 0xf5;
					break;
				}
				lVar59 = *plVar47;
				uVar57 = (ulong)*(ushort *)(lVar59 + 0x12e);
				if (uVar57 != 0) {
					piVar92 = (int *)(*(long *)(lVar59 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_BoxCollider__c **)(piVar92 + -2) == System_Collections_Generic_IEnumerator<BoxCollider>_TypeInfo) {
							puVar48 = (undefined8 *)(lVar59 + (long)*piVar92 * 0x10 + 0x138);
							goto code_r0x02b38ba0;
						}
						uVar57 = uVar57 - 1;
						piVar92 = piVar92 + 4;
					} while (uVar57 != 0);
				}
				puVar48 = (undefined8 *) func_0x025e35b8(plVar47,System_Collections_Generic_IEnumerator<BoxCollider>_TypeInfo,0);
		code_r0x02b38ba0:
				pUVar98 = (*(code *)*puVar48)(plVar47,puVar48[1]);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar28 = UnityEngine_Object.op_Equality(pUVar98,null);
				iVar34 = 0xf3;
				if (!bVar28) {
					iVar34 = 0;
				}
				pUVar49 = pUStack_2d8;
				if (iVar34 != 0) {
					if (iVar34 != 0xf3) break;
					goto code_r0x02b38af8;
				}
				pUVar44 = UnityEngine_Component.get_transform(pUVar98);
				UVar152 = UnityEngine_BoxCollider.get_center(pUVar98);
				UVar152 = UnityEngine_Transform.TransformPoint(pUVar44,UVar152.x,UVar152.y,UVar152.z);
				pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._holo_5__4);
				UVar153 = UnityEngine_Transform.get_position(pUVar44);
				pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._holo_5__4);
				UVar154 = UnityEngine_Transform.get_up(pUVar44);
				fVar106 = UVar154.z;
				fVar105 = UVar154.y;
				fVar142 = UVar154.x;
				fVar147 = fVar106 * fVar106 + fVar142 * fVar142 + fVar105 * fVar105;
				fVar146 = UVar152.x - UVar153.x;
				fVar141 = UVar152.y - UVar153.y;
				fVar107 = UVar152.z - UVar153.z;
				if (UnityEngine_Mathf.Epsilon <= fVar147) {
					fVar120 = fVar107 * fVar106 + fVar146 * fVar142 + fVar141 * fVar105;
					fVar146 = fVar146 - (fVar142 * fVar120) / fVar147;
					fVar141 = fVar141 - (fVar105 * fVar120) / fVar147;
					fVar107 = fVar107 - (fVar106 * fVar120) / fVar147;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar142 = SQRT(fVar146 * fVar146 + fVar141 * fVar141 + fVar107 * fVar107);
				iVar34 = 0;
				if (fVar142 <= fVar112) {
					iVar34 = 0xf3;
				}
			} while ((iVar34 == 0xf3) || (pUVar49 = pUVar98, fVar112 = fVar142, iVar34 == 0));
			if (plVar47 != (long *)0x0) {
				lVar59 = *plVar47;
				uVar57 = (ulong)*(ushort *)(lVar59 + 0x12e);
				if (uVar57 != 0) {
					piVar92 = (int *)(*(long *)(lVar59 + 0xb0) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar92 + -2) == System_IDisposable_TypeInfo) {
							puVar48 = (undefined8 *)(lVar59 + (long)*piVar92 * 0x10 + 0x138);
							goto code_r0x02b39698;
						}
						uVar57 = uVar57 - 1;
						piVar92 = piVar92 + 4;
					} while (uVar57 != 0);
				}
				puVar48 = (undefined8 *)func_0x025e35b8(plVar47,System_IDisposable_TypeInfo,0);
		code_r0x02b39698:
				(*(code *)*puVar48)(plVar47,puVar48[1]);
			}
			if ((iVar34 != 0xf5) && (iVar34 != 0)) goto LAB_02b3a4b8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar28 = UnityEngine_Object.op_Inequality(pUStack_2d8,null);
			pWVar90 = pWStack_a8._holo_5__4;
			if (!bVar28) {
				fVar112 = 0.0;
		code_r0x02b39874:
				pSVar97 = pWVar90.boxes;
				pSVar77 = pSVar97.klass;
				uVar6._0_1_ = (pSVar77._2).rank;
				uVar6._1_1_ = (pSVar77._2).minimumAlignment;
				uVar57 = (ulong)uVar6;
				if (uVar57 != 0) {
					piVar92 = &((pSVar77._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar92 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BoxCollider>_TypeInfo) {
							pVVar46 = &(pSVar77.vtable)._0_Equals + *piVar92;
							goto code_r0x02b398d0;
						}
						uVar57 = uVar57 - 1;
						piVar92 = piVar92 + 4;
					} while (uVar57 != 0);
				}
				pVVar46 = (VirtualInvokeData *) func_0x025e35b8(pSVar97,System_Collections_Generic_IEnumerable<BoxCollider>_TypeInfo,0);
		code_r0x02b398d0:
				plVar47 = (long *)(*pVVar46.methodPtr)(pSVar97,pVVar46.method);
				iVar34 = 0;
				iVar35 = 0;
		code_r0x02b39910:
				lVar59 = *plVar47;
				uVar57 = (ulong)*(ushort *)(lVar59 + 0x12e);
				if (uVar57 != 0) {
					piVar92 = (int *)(*(long *)(lVar59 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar92 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar48 = (undefined8 *)(lVar59 + (long)*piVar92 * 0x10 + 0x138);
							goto code_r0x02b39960;
						}
						uVar57 = uVar57 - 1;
						piVar92 = piVar92 + 4;
					} while (uVar57 != 0);
				}
				puVar48 = (undefined8 *)func_0x025e35b8(plVar47,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02b39960:
				uVar57 = (*(code *)*puVar48)(plVar47,puVar48[1]);
				if ((uVar57 & 1) != 0) goto code_r0x02b39970;
				iVar36 = 0xfb;
				goto code_r0x02b39a94;
			}
			pUVar44 = UnityEngine_Component.get_transform(pWVar90);
			UVar152 = UnityEngine_Transform.get_position(pUVar44);
			(pWStack_a8._side_5__34).x = UVar152.x;
			(pWStack_a8._side_5__34).y = UVar152.y;
			(pWStack_a8._side_5__34).z = UVar152.z;
			pUVar44 = UnityEngine_Component.get_transform(pUStack_2d8);
			UVar152 = UnityEngine_BoxCollider.get_center(pUStack_2d8);
			UVar152 = UnityEngine_Transform.TransformPoint(pUVar44,UVar152.x,UVar152.y,UVar152.z);
			uVar138 = (pWStack_a8._side_5__34).x;
			uVar139 = (pWStack_a8._side_5__34).y;
			fVar112 = (pWStack_a8._side_5__34).z;
			(pWStack_a8._arm_5__35).x = UVar152.x - (float)uVar138;
			(pWStack_a8._arm_5__35).y = UVar152.y - (float)uVar139;
			(pWStack_a8._arm_5__35).z = UVar152.z - fVar112;
			pWVar90 = pWStack_a8._holo_5__4;
			Wardraft_CargoPlane_StationHologram.TestSetYaw(pWVar90,pWVar90.yaw);
			pUVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,1);
			uVar143 = (pWStack_a8._side_5__34).x;
			uVar145 = (pWStack_a8._side_5__34).y;
			fVar112 = (pWStack_a8._side_5__34).z;
			pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._holo_5__4);
			UVar152 = UnityEngine_Transform.get_up(pUVar44);
			UVar150 = UnityEngine_Quaternion.AngleAxis(-25.0,UVar152);
			UVar152 = UnityEngine_Quaternion.op_Multiply(UVar150,pWStack_a8._arm_5__35);
			pUVar38[0].z = fVar112 + UVar152.z;
			pUVar38[0].x = (float)uVar143 + UVar152.x;
			pUVar38[0].y = (float)uVar145 + UVar152.y;
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationHologram.TestTips = pUVar38;
			func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,pUVar38);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x28;
			break;
		case 0x28:
			*piVar92 = -1;
			pUVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,1);
			uVar140 = (pWStack_a8._side_5__34).x;
			uVar144 = (pWStack_a8._side_5__34).y;
			fVar112 = (pWStack_a8._side_5__34).z;
			pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._holo_5__4);
			UVar152 = UnityEngine_Transform.get_up(pUVar44);
			UVar150 = UnityEngine_Quaternion.AngleAxis(25.0,UVar152);
			UVar152 = UnityEngine_Quaternion.op_Multiply(UVar150,pWStack_a8._arm_5__35);
			pUVar38[0].z = fVar112 + UVar152.z;
			pUVar38[0].x = (float)uVar140 + UVar152.x;
			pUVar38[0].y = (float)uVar144 + UVar152.y;
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationHologram.TestTips = pUVar38;
			func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,pUVar38);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x29;
			break;
		case 0x29:
			*piVar92 = -1;
			pUVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0);
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationHologram.TestTips = pUVar38;
			func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,pUVar38);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x2a;
			break;
		case 0x2a:
			pWVar90 = pWStack_a8._holo_5__4;
			pWStack_a8.__1__state = -1;
			if (pWVar90 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			fVar112 = pWVar90.spin;
			(pWStack_a8._side_5__34).x = 0.0;
			(pWStack_a8._side_5__34).y = 0.0;
			*(undefined8 *)&(pWStack_a8._side_5__34).z = 0;
			(pWStack_a8._arm_5__35).y = 0.0;
			(pWStack_a8._arm_5__35).z = 0.0;
			fVar112 = ABS(fVar112);
			goto code_r0x02b39874;
		case 0x2b:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._holo_5__4 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			Wardraft_CargoPlane_StationHologram.TestSetYaw(pWStack_a8._holo_5__4,0.0);
			pWStack_a8._tGun_5__18 = pWStack_a8._holo_5__4.yaw;
			pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar56,1.2);
			pWStack_a8.__2__current = pIVar56;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
			iVar34 = 0x2c;
			break;
		case 0x2c:
			pWVar90 = pWStack_a8._holo_5__4;
			pWStack_a8.__1__state = -1;
			if (pWVar90 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			fVar112 = pWStack_a8._tGun_5__18 - pWVar90.yaw;
			fVar112 = fVar112 + (float)(int)(fVar112 / 360.0) * -360.0;
			if (fVar112 < 0.0) {
				fVar112 = 0.0;
			}
			fVar142 = fVar112 + -360.0;
			if (fVar112 <= 180.0) {
				fVar142 = fVar112;
			}
			if (0.001 <= ABS(fVar142)) {
				bVar28 = false;
			}
			else {
				bVar28 = pWVar90.spin == 0.0;
			}
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,"1.2 s untouched: it never turns by itself",in_x3);
			pSVar97 = pWStack_a8._holo_5__4.boxes;
			pSVar77 = pSVar97.klass;
			uVar4._0_1_ = (pSVar77._2).rank;
			uVar4._1_1_ = (pSVar77._2).minimumAlignment;
			uVar57 = (ulong)uVar4;
			if (uVar57 != 0) {
				piVar92 = &((pSVar77._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar92 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BoxCollider>_TypeInfo) {
						pVVar46 = &(pSVar77.vtable)._0_Equals + *piVar92;
						goto code_r0x02b393a0;
					}
					uVar57 = uVar57 - 1;
					piVar92 = piVar92 + 4;
				} while (uVar57 != 0);
			}
			pVVar46 = (VirtualInvokeData *) func_0x025e35b8(pSVar97,System_Collections_Generic_IEnumerable<BoxCollider>_TypeInfo,0);
		code_r0x02b393a0:
			plVar47 = (long *)(*pVVar46.methodPtr)(pSVar97,pVVar46.method);
			fVar112 = 0.0;
			pUVar49 = 0x0;
		code_r0x02b393f8:
			lVar59 = *plVar47;
			uVar57 = (ulong)*(ushort *)(lVar59 + 0x12e);
			if (uVar57 != 0) {
				piVar92 = (int *)(*(long *)(lVar59 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar92 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar48 = (undefined8 *)(lVar59 + (long)*piVar92 * 0x10 + 0x138);
						goto code_r0x02b39444;
					}
					uVar57 = uVar57 - 1;
					piVar92 = piVar92 + 4;
				} while (uVar57 != 0);
			}
			puVar48 = (undefined8 *)func_0x025e35b8(plVar47,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02b39444:
			uVar57 = (*(code *)*puVar48)(plVar47,puVar48[1]);
			if ((uVar57 & 1) != 0) {
				lVar59 = *plVar47;
				uVar57 = (ulong)*(ushort *)(lVar59 + 0x12e);
				if (uVar57 != 0) {
					piVar92 = (int *)(*(long *)(lVar59 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_BoxCollider__c **)(piVar92 + -2) == System_Collections_Generic_IEnumerator<BoxCollider>_TypeInfo) {
							puVar48 = (undefined8 *)(lVar59 + (long)*piVar92 * 0x10 + 0x138);
							goto code_r0x02b394a0;
						}
						uVar57 = uVar57 - 1;
						piVar92 = piVar92 + 4;
					} while (uVar57 != 0);
				}
				puVar48 = (undefined8 *) func_0x025e35b8(plVar47,System_Collections_Generic_IEnumerator<BoxCollider>_TypeInfo,0);
		code_r0x02b394a0:
				pUVar98 = (*(code *)*puVar48)(plVar47,puVar48[1]);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar28 = UnityEngine_Object.op_Equality(pUVar98,null);
				if (!bVar28) {
					pUVar44 = UnityEngine_Component.get_transform(pUVar98);
					UVar152 = UnityEngine_BoxCollider.get_center(pUVar98);
					UVar152 = UnityEngine_Transform.TransformPoint(pUVar44,UVar152.x,UVar152.y,UVar152.z);
					pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._holo_5__4);
					UVar153 = UnityEngine_Transform.get_position(pUVar44);
					pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._holo_5__4);
					UVar154 = UnityEngine_Transform.get_up(pUVar44);
					fVar106 = UVar154.z;
					fVar105 = UVar154.y;
					fVar142 = UVar154.x;
					fVar147 = fVar106 * fVar106 + fVar142 * fVar142 + fVar105 * fVar105;
					fVar146 = UVar152.x - UVar153.x;
					fVar141 = UVar152.y - UVar153.y;
					fVar107 = UVar152.z - UVar153.z;
					if (UnityEngine_Mathf.Epsilon <= fVar147) {
						fVar120 = fVar107 * fVar106 + fVar146 * fVar142 + fVar141 * fVar105;
						fVar146 = fVar146 - (fVar142 * fVar120) / fVar147;
						fVar141 = fVar141 - (fVar105 * fVar120) / fVar147;
						fVar107 = fVar107 - (fVar106 * fVar120) / fVar147;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar142 = SQRT(fVar146 * fVar146 + fVar141 * fVar141 + fVar107 * fVar107);
					if (fVar112 < fVar142) {
						fVar112 = fVar142;
						pUVar49 = pUVar98;
					}
				}
				goto code_r0x02b393f8;
			}
			if (plVar47 != (long *)0x0) {
				lVar59 = *plVar47;
				uVar57 = (ulong)*(ushort *)(lVar59 + 0x12e);
				if (uVar57 != 0) {
					piVar92 = (int *)(*(long *)(lVar59 + 0xb0) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar92 + -2) == System_IDisposable_TypeInfo) {
							puVar48 = (undefined8 *)(lVar59 + (long)*piVar92 * 0x10 + 0x138);
							goto code_r0x02b39cc8;
						}
						uVar57 = uVar57 - 1;
						piVar92 = piVar92 + 4;
					} while (uVar57 != 0);
				}
				puVar48 = (undefined8 *)func_0x025e35b8(plVar47,System_IDisposable_TypeInfo,0);
		code_r0x02b39cc8:
				(*(code *)*puVar48)(plVar47,puVar48[1]);
			}
			pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._holo_5__4);
			pWStack_a8._ht_5__31 = pUVar44;
			func_0x026009b8();
			pUVar44 = UnityEngine_Component.get_transform(pUVar49);
			UVar152 = UnityEngine_BoxCollider.get_center(pUVar49);
			UVar152 = UnityEngine_Transform.TransformPoint(pUVar44,UVar152.x,UVar152.y,UVar152.z);
			pWVar90 = pWStack_a8._holo_5__4;
			(pWStack_a8._before_5__12).x = UVar152.x;
			(pWStack_a8._before_5__12).y = UVar152.y;
			(pWStack_a8._before_5__12).z = UVar152.z;
			fVar112 = pWVar90.yaw;
			pWStack_a8._tDeployStart_5__17 = 0.0;
			pWStack_a8._tDeployed_5__22 = fVar112;
			pUVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,1);
			fVar112 = (pWStack_a8._before_5__12).y;
			fVar142 = (pWStack_a8._before_5__12).z;
			pUVar38[0].x = (pWStack_a8._before_5__12).x;
			pUVar38[0].y = fVar112;
			pUVar38[0].z = fVar142;
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationHologram.TestTips = pUVar38;
			func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,pUVar38);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x2d;
			break;
		default:
			fVar112 = pWStack_a8._tDeployStart_5__17;
			pWStack_a8.__1__state = -1;
			if (30.0 <= fVar112) {
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x2f;
			}
			else {
				fVar142 = UnityEngine_Time.get_deltaTime();
				fVar112 = fVar112 + fVar142 * 30.0;
				if (30.0 < fVar112) {
					fVar112 = 30.0;
				}
				pWStack_a8._tDeployStart_5__17 = fVar112;
				pUVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,1);
				UVar152 = UnityEngine_Transform.get_position(pWStack_a8._ht_5__31);
				fVar112 = pWStack_a8._tDeployStart_5__17;
				UVar153 = UnityEngine_Transform.get_up(pWStack_a8._ht_5__31);
				UVar150 = UnityEngine_Quaternion.AngleAxis(fVar112,UVar153);
				fVar105 = (pWStack_a8._before_5__12).x;
				fVar112 = (pWStack_a8._before_5__12).y;
				fVar142 = (pWStack_a8._before_5__12).z;
				UVar153 = UnityEngine_Transform.get_position(pWStack_a8._ht_5__31);
				point.x = fVar105 - UVar153.x;
				point.y = fVar112 - UVar153.y;
				point.z = fVar142 - UVar153.z;
				UVar153 = UnityEngine_Quaternion.op_Multiply(UVar150,point);
				pUVar38[0].x = UVar152.x + UVar153.x;
				pUVar38[0].y = UVar152.y + UVar153.y;
				pUVar38[0].z = UVar152.z + UVar153.z;
				if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_StationHologram.TestTips = pUVar38;
				func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,pUVar38);
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x2e;
			}
			break;
		case 0x2f:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._holo_5__4 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			fVar112 = pWStack_a8._holo_5__4.yaw - pWStack_a8._tDeployed_5__22;
			fVar112 = fVar112 + (float)(int)(fVar112 / 360.0) * -360.0;
			if (fVar112 < 0.0) {
				fVar112 = 0.0;
			}
			fVar142 = fVar112 + -360.0;
			if (fVar112 <= 180.0) {
				fVar142 = fVar112;
			}
			uStack_290 = SUB41(fVar142,0);
			bStack_28f = SUB41((uint)fVar142 >> 8,0);
			uStack_28e = (undefined2)((uint)fVar142 >> 0x10);
			pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
			pSVar60 = System_String.Format("slow brush (30 deg/s) on the barrel: the gun turned {0:F1} deg with the finger",pIVar56);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,ABS(fVar142 + -30.0) < 2.0,pSVar60,in_x3);
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationHologram.TestTips = 0x0;
			func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,0);
			Wardraft_CargoPlane_StationHologram.TestSpin(pWStack_a8._holo_5__4,0.0);
			pWStack_a8._ht_5__31 = 0x0;
			func_0x026009b8(&pWStack_a8._ht_5__31,0);
			(pWStack_a8._before_5__12).z = 0.0;
			(pWStack_a8._before_5__12).x = 0.0;
			(pWStack_a8._before_5__12).y = 0.0;
			System_Text_StringBuilder.AppendLine(__this_06.r," E. attachment change = only that part");
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aWStack_140[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			WVar33 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_140,1,4);
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_LoadoutStore.Set("MartenC5Data",WVar33);
			Wardraft_CargoPlane_AttachmentStation.TestSelectGun(pWStack_a8._st_5__2,"Taiga39Data");
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x30;
			break;
		case 0x30:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._st_5__2 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			Wardraft_CargoPlane_AttachmentStation.TestSelectGun(pWStack_a8._st_5__2,"MartenC5Data");
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x31;
			break;
		case 0x31:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x32;
			break;
		case 0x32:
			*piVar92 = -1;
			pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar56,1.2);
			pWStack_a8.__2__current = pIVar56;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
			iVar34 = 0x33;
			break;
		case 0x33:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._holo_5__4 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			Wardraft_CargoPlane_StationHologram.TestSetYaw(pWStack_a8._holo_5__4,37.0);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x34;
			break;
		case 0x34:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._holo_5__4 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			pWStack_a8._copy_5__36 = pWStack_a8._holo_5__4.built;
			func_0x026009b8(&pWStack_a8._copy_5__36);
			pUVar44 = UnityEngine_GameObject.get_transform(pWStack_a8._copy_5__36);
			UVar152 = UnityEngine_Transform.get_localScale(pUVar44);
			pUVar40 = pWStack_a8._copy_5__36;
			(pWStack_a8._before_5__12).x = UVar152.x;
			(pWStack_a8._before_5__12).y = UVar152.y;
			(pWStack_a8._before_5__12).z = UVar152.z;
			pUVar44 = UnityEngine_GameObject.get_transform(pUVar40);
			UVar152 = UnityEngine_Transform.get_localPosition(pUVar44);
			pWVar90 = pWStack_a8._holo_5__4;
			(pWStack_a8._empty_5__32).x = UVar152.x;
			(pWStack_a8._empty_5__32).y = UVar152.y;
			(pWStack_a8._empty_5__32).z = UVar152.z;
			pUVar40 = Wardraft_CargoPlane_StationHologram.Part(pWVar90,1);
			pWStack_a8._muzzlePart_5__37 = pUVar40;
			func_0x026009b8(&pWStack_a8._muzzlePart_5__37);
			pWVar90 = pWStack_a8._holo_5__4;
			pWStack_a8._sounds0_5__15 = pWVar90._FullBuilds_k__BackingField;
			pWStack_a8._k_5__13 = pWVar90._PartChanges_k__BackingField;
			Wardraft_CargoPlane_AttachmentStation.TestCycle(pWStack_a8._st_5__2,0,1);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x35;
			break;
		case 0x35:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._holo_5__4 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			iVar34 = Wardraft_CargoPlane_StationHologram.get_PartFxRunning(pWStack_a8._holo_5__4);
			pWStack_a8._sawRowMid_5__20 = 0 < iVar34;
			pUVar40 = Wardraft_CargoPlane_StationHologram.Part(pWStack_a8._holo_5__4,0);
			pWStack_a8._newOptic_5__38 = pUVar40;
			func_0x026009b8(&pWStack_a8._newOptic_5__38);
			pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar56,0.7);
			pWStack_a8.__2__current = pIVar56;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
			iVar34 = 0x36;
			break;
		case 0x36:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._holo_5__4 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			pUVar49 = pWStack_a8._holo_5__4.built;
			pUVar98 = pWStack_a8._copy_5__36;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar32 = UnityEngine_Object.op_Equality(pUVar49,pUVar98);
			bVar28 = false;
			if (bVar32) {
				pWVar90 = pWStack_a8._holo_5__4;
				if (pWVar90._FullBuilds_k__BackingField == pWStack_a8._sounds0_5__15) {
					if (pWVar90._PartChanges_k__BackingField == pWStack_a8._k_5__13 + 1) {
						pUVar44 = UnityEngine_GameObject.get_transform(pWStack_a8._copy_5__36);
						UVar152 = UnityEngine_Transform.get_localScale(pUVar44);
						fVar112 = UVar152.x - (pWStack_a8._before_5__12).x;
						fVar142 = UVar152.y - (pWStack_a8._before_5__12).y;
						fVar105 = UVar152.z - (pWStack_a8._before_5__12).z;
						if (9.9999994e-11 <= fVar105 * fVar105 + fVar112 * fVar112 + fVar142 * fVar142) {
							bVar28 = false;
						}
						else {
							pUVar44 = UnityEngine_GameObject.get_transform(pWStack_a8._copy_5__36);
							UVar152 = UnityEngine_Transform.get_localPosition(pUVar44);
							fVar112 = UVar152.x - (pWStack_a8._empty_5__32).x;
							fVar142 = UVar152.y - (pWStack_a8._empty_5__32).y;
							fVar105 = UVar152.z - (pWStack_a8._empty_5__32).z;
							if (9.9999994e-11 <= fVar105 * fVar105 + fVar112 * fVar112 + fVar142 * fVar142) {
								bVar28 = false;
							}
							else {
								pWVar90 = pWStack_a8._holo_5__4;
								fVar112 = 37.0 - pWVar90.yaw;
								fVar112 = fVar112 + (float)(int)(fVar112 / 360.0) * -360.0;
								if (fVar112 < 0.0) {
									fVar112 = 0.0;
								}
								fVar142 = fVar112 + -360.0;
								if (fVar112 <= 180.0) {
									fVar142 = fVar112;
								}
								if (0.01 <= ABS(fVar142)) {
									bVar28 = false;
								}
								else {
									pUVar49 =  Wardraft_CargoPlane_StationHologram.Part(pWVar90,1);
									pUVar98 = pWStack_a8._muzzlePart_5__37;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar28 = UnityEngine_Object.op_Equality(pUVar49,pUVar98);
									if (!bVar28) goto code_r0x02b39b8c;
									pUVar49 = pWStack_a8._newOptic_5__38;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar28 = UnityEngine_Object.op_Inequality(pUVar49,null);
								}
							}
						}
					}
					else {
						bVar28 = false;
					}
				}
				else {
		code_r0x02b39b8c:
					bVar28 = false;
				}
			}
			if ((bVar28 & pWStack_a8._sawRowMid_5__20) == 0) {
		code_r0x02b3b594:
				bVar28 = false;
			}
			else {
				iVar34 = Wardraft_CargoPlane_StationHologram.get_PartFxRunning(pWStack_a8._holo_5__4);
				if (iVar34 != 0) goto code_r0x02b3b594;
				bVar28 = Wardraft_CargoPlane_StationHologram.get_Building(pWStack_a8._holo_5__4);
				bVar28 = (bool)(~bVar28 & 1);
			}
			pSVar41 = func_0x02600adc(object___TypeInfo,4);
			fVar112 = pWStack_a8._holo_5__4.yaw;
			uStack_290 = SUB41(fVar112,0);
			bStack_28f = SUB41((uint)fVar112 >> 8,0);
			uStack_28e = (undefined2)((uint)fVar112 >> 0x10);
			pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[0] = pIVar56;
			func_0x026009b8(pSVar41.m_Items,pIVar56);
			iVar34 = pWStack_a8._holo_5__4._FullBuilds_k__BackingField - pWStack_a8._sounds0_5__15;
			uStack_248 = (byte)iVar34;
			bStack_247 = SUB41((uint)iVar34 >> 8,0);
			uStack_246 = (undefined2)((uint)iVar34 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_248);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[1] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
			auStack_210._0_4_ = pWStack_a8._holo_5__4._PartChanges_k__BackingField - pWStack_a8._k_5__13;
			pIVar56 = func_0x02600b74(int_TypeInfo,auStack_210);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[2] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
			uStack_220 = pWStack_a8._sawRowMid_5__20;
			pIVar56 = func_0x02600b74(bool_TypeInfo,&uStack_220);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[3] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 3,pIVar56);
			pSVar60 = System_String.Format("optic added: same gun copy, scale / position / yaw kept (yaw {0:F1}), suppressor untouched, full builds {1}, part changes +{2}, local effect ran {3} and finished",pSVar41);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,in_x3);
			Wardraft_CargoPlane_AttachmentStation.TestCycle(pWStack_a8._st_5__2,0,1);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x37;
			break;
		case 0x37:
			pWStack_a8.__1__state = -1;
			pWStack_a8._oldOptic_5__39 = pWStack_a8._newOptic_5__38;
			func_0x026009b8(&pWStack_a8._oldOptic_5__39);
			pUVar40 = Wardraft_CargoPlane_StationHologram.Part(pWStack_a8._holo_5__4,0);
			pWStack_a8._newOptic_5__38 = pUVar40;
			func_0x026009b8(&pWStack_a8._newOptic_5__38);
			pUVar49 = pWStack_a8._oldOptic_5__39;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar28 = UnityEngine_Object.op_Inequality(pUVar49,null);
			pWVar27 = pWStack_a8;
			if (bVar28) {
				bVar28 = UnityEngine_GameObject.get_activeSelf(pWStack_a8._oldOptic_5__39);
			}
			else {
				bVar28 = false;
			}
			pWVar27._sawRings_5__21 = bVar28;
			pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar56,0.7);
			pWStack_a8.__2__current = pIVar56;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
			iVar34 = 0x38;
			break;
		case 0x38:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._holo_5__4 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			if (pWStack_a8._holo_5__4._FullBuilds_k__BackingField == pWStack_a8._sounds0_5__15) {
				pUVar49 = pWStack_a8._oldOptic_5__39;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar28 = UnityEngine_Object.op_Equality(pUVar49,null);
				if (!bVar28) goto code_r0x02b3aa2c;
				pUVar49 = pWStack_a8._newOptic_5__38;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar28 = UnityEngine_Object.op_Inequality(pUVar49,null);
				if (!bVar28) goto code_r0x02b3aa2c;
				bVar28 = true;
			}
			else {
		code_r0x02b3aa2c:
				if (pWStack_a8._holo_5__4._FullBuilds_k__BackingField == pWStack_a8._sounds0_5__15) {
					pUVar49 = pWStack_a8._newOptic_5__38;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar28 = UnityEngine_Object.op_Inequality(pUVar49,null);
				}
				else {
					bVar28 = false;
				}
				bVar28 = (bool)(bVar28 & pWStack_a8._sawRings_5__21);
			}
			pUVar49 = pWStack_a8._oldOptic_5__39;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar32 = UnityEngine_Object.op_Equality(pUVar49,null);
			ppSVar2 = &"gone";
			if (!bVar32) {
				ppSVar2 = &"destroyed after the effect";
			}
			pMVar72 = 0x0;
			pSVar60 = System_String.Concat("optic swapped: the old one dissolved out (",*ppSVar2,"), the new one in place, no full rebuild");
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
			Wardraft_CargoPlane_AttachmentStation.TestSelectGun(pWStack_a8._st_5__2,"Taiga39Data");
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x39;
			break;
		case 0x39:
			pWVar90 = pWStack_a8._holo_5__4;
			pWStack_a8.__1__state = -1;
			if (pWVar90 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			if (pWVar90._FullBuilds_k__BackingField == pWStack_a8._sounds0_5__15 + 1) {
				bVar28 = Wardraft_CargoPlane_StationHologram.get_Building(pWVar90);
				pWVar90 = pWStack_a8._holo_5__4;
			}
			else {
				bVar28 = false;
			}
			iVar34 = pWVar90._FullBuilds_k__BackingField - pWStack_a8._sounds0_5__15;
			uStack_290 = (byte)iVar34;
			bStack_28f = SUB41((uint)iVar34 >> 8,0);
			uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
			pSVar60 = System_String.Format("switching GUNS = one full build-in ({0})",pIVar56);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,in_x3);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WVar33.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
			}
			Wardraft_Weapons_Attachments_LoadoutStore.Set("MartenC5Data",WVar33);
			pWStack_a8._copy_5__36 = 0x0;
			func_0x026009b8(&pWStack_a8._copy_5__36,0);
			(pWStack_a8._before_5__12).z = 0.0;
			(pWStack_a8._before_5__12).x = 0.0;
			(pWStack_a8._before_5__12).y = 0.0;
			(pWStack_a8._empty_5__32).x = 0.0;
			(pWStack_a8._empty_5__32).y = 0.0;
			(pWStack_a8._empty_5__32).z = 0.0;
			pWStack_a8._muzzlePart_5__37 = 0x0;
			func_0x026009b8(&pWStack_a8._muzzlePart_5__37,0);
			pWStack_a8._newOptic_5__38 = 0x0;
			func_0x026009b8(&pWStack_a8._newOptic_5__38,0);
			pWStack_a8._oldOptic_5__39 = 0x0;
			func_0x026009b8(&pWStack_a8._oldOptic_5__39,0);
			System_Text_StringBuilder.AppendLine(__this_06.r," F. fast pokes");
			pWVar58 = pWStack_a8._st_5__2;
			pWStack_a8._k_5__13 = 0;
			pWStack_a8._f_5__26 = 0;
			iVar34 = 0;
			goto code_r0x02b37cfc;
		case 0x3a:
			pWVar58 = pWStack_a8._st_5__2;
			pWStack_a8.__1__state = -1;
			if (pWVar58 == null) {
				ThrowNullReferenceException(uVar115,uVar65);
			}
			if (pWVar58.index == pWStack_a8._f_5__26) {
				pWStack_a8._k_5__13 = pWStack_a8._k_5__13 + 1;
			}
			iVar34 = pWStack_a8._f_5__26 + 1;
			pWStack_a8._f_5__26 = iVar34;
		code_r0x02b37cfc:
			iVar35 = Wardraft_CargoPlane_AttachmentStation.get_GunCount(pWVar58);
			if (iVar34 < iVar35) {
				pWVar39 = pWStack_a8._ui_5__3;
				pWVar87 = pWVar39.gunButtons;
				uVar37 = pWStack_a8._f_5__26;
				pWVar87[(int)uVar37].lastPress = -10.0;
				Wardraft_CargoPlane_StationUi.TestPokeGun(pWVar39,uVar37);
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x3a;
			}
			else {
				iVar34 = pWStack_a8._k_5__13;
				iVar36 = Wardraft_CargoPlane_AttachmentStation.get_GunCount(pWStack_a8._st_5__2);
				iVar35 = pWStack_a8._k_5__13;
				uStack_290 = (byte)iVar35;
				bStack_28f = SUB41((uint)iVar35 >> 8,0);
				uStack_28e = (undefined2)((uint)iVar35 >> 0x10);
				pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
				iVar35 = Wardraft_CargoPlane_AttachmentStation.get_GunCount(pWStack_a8._st_5__2);
				uStack_248 = (byte)iVar35;
				bStack_247 = SUB41((uint)iVar35 >> 8,0);
				uStack_246 = (undefined2)((uint)iVar35 >> 0x10);
				pIVar62 = func_0x02600b74(int_TypeInfo,&uStack_248);
				pMVar72 = 0x0;
				pSVar60 = System_String.Format("fast pokes: {0}/{1} gun buttons",pIVar56,pIVar62);
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,iVar34 == iVar36,pSVar60,pMVar72);
				Wardraft_CargoPlane_AttachmentStation.TestSelectGun(pWStack_a8._st_5__2,"MartenC5Data");
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x3b;
			}
			break;
		case 0x3b:
			iVar34 = 0;
			pWStack_a8._sounds0_5__15 = 0;
			pWStack_a8._f_5__23 = 0;
			pWStack_a8.__1__state = -1;
			pWStack_a8._f_5__26 = 0;
			while (iVar34 < 5) {
				bVar28 = Wardraft_CargoPlane_StationUi.SlotShown(pWStack_a8._ui_5__3,(byte)iVar34);
				if (bVar28) {
					pSVar93 = func_0x02600adc(int___TypeInfo,2);
					iVar34 = (int)pSVar93.Length;
					pSVar93[0] = 1;
					pSVar93[1] = -1;
					pWStack_a8.__7__wrap39 = pSVar93;
					func_0x026009b8(&pWStack_a8.__7__wrap39);
					uVar37 = 0;
					pWStack_a8.__7__wrap40 = 0;
		code_r0x02b3e17c:
					pSVar93 = pWStack_a8.__7__wrap39;
					uVar96 = (uint)pSVar93.Length;
					if ((int)uVar37 < (int)uVar96) {
						iVar34 = pSVar93[(int)uVar37];
						pWVar39 = pWStack_a8._ui_5__3;
						pWStack_a8._f_5__23 = pWStack_a8._f_5__23 + 1;
						if (iVar34 < 1) {
							pWVar87 = pWVar39.prevButtons;
							uVar37 = pWStack_a8._f_5__26;
						}
						else {
							pWVar87 = pWVar39.nextButtons;
							uVar37 = pWStack_a8._f_5__26;
						}
						pWVar87[(int)uVar37].lastPress = -10.0;
						if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						aWStack_140[0] = Wardraft_Weapons_Attachments_LoadoutStore.Get("MartenC5Data");
						iVar35 = pWStack_a8._f_5__26;
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
						}
						bVar29 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_140,(byte)iVar35);
						pWStack_a8._was_5__42 = bVar29;
						Wardraft_CargoPlane_StationUi.TestPokeSlot(pWStack_a8._ui_5__3,(byte)pWStack_a8._f_5__26,iVar34);
						pWStack_a8.__2__current = 0x0;
						func_0x026009b8(&pWStack_a8.__2__current,0);
						iVar34 = 0x3c;
						goto code_r0x02b3e0cc;
					}
					pWStack_a8.__7__wrap39 = 0x0;
					func_0x026009b8(&pWStack_a8.__7__wrap39,0);
				}
				iVar34 = pWStack_a8._f_5__26 + 1;
				pWStack_a8._f_5__26 = iVar34;
			}
			iVar34 = pWStack_a8._sounds0_5__15;
			iVar35 = pWStack_a8._f_5__23;
			uStack_290 = (byte)iVar34;
			bStack_28f = SUB41((uint)iVar34 >> 8,0);
			uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
			iVar36 = pWStack_a8._f_5__23;
			uStack_248 = (byte)iVar36;
			bStack_247 = SUB41((uint)iVar36 >> 8,0);
			uStack_246 = (undefined2)((uint)iVar36 >> 0x10);
			pIVar62 = func_0x02600b74(int_TypeInfo,&uStack_248);
			pMVar72 = 0x0;
			pSVar60 = System_String.Format("fast pokes: {0}/{1} arrow buttons",pIVar56,pIVar62);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,iVar34 == iVar35,pSVar60,pMVar72);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WVar33.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
			}
			Wardraft_Weapons_Attachments_LoadoutStore.Set("MartenC5Data",WVar33);
			System_Text_StringBuilder.AppendLine(__this_06.r," G. layout from the eye (stats above the gun, centred; no overlaps; the gun in clear view), every gun");
			pSVar88 =  func_0x02600c80(System_Collections_Generic_List<StationUi_WorldRect>_TypeInfo);
			FUN_03780538(pSVar88,Method_System_Collections_Generic_List<StationUi_WorldRect>__ctor__);
			pWStack_a8._rects_5__8 = pSVar88;
			func_0x026009b8(&pWStack_a8._rects_5__8,pSVar88);
			iVar34 = 0;
			pWStack_a8._checkedViews_5__9 = 0;
			pWStack_a8._f_5__23 = 0;
			goto code_r0x02b3e2e0;
		case 0x3c:
			*piVar92 = -1;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aWStack_140[0] = Wardraft_Weapons_Attachments_LoadoutStore.Get("MartenC5Data");
			iVar34 = pWStack_a8._f_5__26;
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
			}
			bVar29 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_140,(byte)iVar34);
			if (pWStack_a8._was_5__42 != bVar29) {
				pWStack_a8._sounds0_5__15 = pWStack_a8._sounds0_5__15 + 1;
			}
			uVar37 = pWStack_a8.__7__wrap40 + 1;
			pWStack_a8.__7__wrap40 = uVar37;
			goto code_r0x02b3e17c;
		case 0x3d:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x3e;
			break;
		case 0x3e:
			*piVar92 = -1;
			pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar56,0.6);
			pWStack_a8.__2__current = pIVar56;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
			iVar34 = 0x3f;
			break;
		case 0x3f:
			*piVar92 = -1;
			pSVar60 = "";
			pSVar43 = func_0x02600adc(float___TypeInfo,3);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar43, _Field_<PrivateImplementationDetails>_B841B87D7F559839493F84233295CA694BB906DB26CB21525CFB742FE3D7EB63);
			if ((int)*(ulong *)(pSVar43 + 0x18) < 1) {
				fStack_2f8 = 0.0;
				fVar112 = 3.4028235e+38;
				iVar34 = 0;
				fStack_2f4 = 0.0;
				bVar29 = 1;
			}
			else {
				fStack_2f4 = 0.0;
				iVar34 = 0;
				uVar57 = 0;
				uVar73 = *(ulong *)(pSVar43 + 0x18) & 0xffffffff;
				fVar112 = 3.4028235e+38;
				fStack_2f8 = 0.0;
				bVar29 = 1;
				do {
					fVar142 = *(float *)(pSVar43 + uVar57 * 4 + 0x20);
					lVar59 = func_0x02600adc(float___TypeInfo,3);
					uVar37 = (uint)*(ulong *)(lVar59 + 0x18);
					*(undefined4 *)(lVar59 + 0x20) = 0xbdcccccd;
					*(undefined4 *)(lVar59 + 0x28) = 0x3dcccccd;
					if (0 < (int)uVar37) {
						uVar73 = 0;
						uVar74 = *(ulong *)(lVar59 + 0x18) & 0xffffffff;
						do {
							fVar105 = *(float *)(lVar59 + uVar73 * 4 + 0x20);
							array = func_0x02600adc(float___TypeInfo,4);
							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_B88CFCB1488E2CC414F74386AFD8A8675352A1274F7747B9A6CD93710C7B9386);
							if (0 < (int)*(ulong *)(array + 0x18)) {
								uVar74 = 0;
								uVar75 = *(ulong *)(array + 0x18) & 0xffffffff;
								do {
									fVar106 = *(float *)(array + uVar74 * 4 + 0x20);
									Wardraft_CargoPlane_StationHologram.TestSetYaw(pWStack_a8._holo_5__4,fVar106);
									pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._ui_5__3);
									if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UVar152 = UnityEngine_Transform.TransformPoint(pUVar44,fVar105 + (Wardraft_CargoPlane_StationUi_TypeInfo. static_fields.Eye).x,fVar142, (Wardraft_CargoPlane_StationUi.Eye).z);
									uStack_180 = UVar152._0_8_;
									uStack_178 = CONCAT44(uStack_178._4_4_,UVar152.z);
									pSVar88 = pWStack_a8._rects_5__8;
									iVar35 = pSVar88._size;
									pSVar88._size = 0;
									pSVar88._version = pSVar88._version + 1;
									if (0 < iVar35) {
										System_Array.Clear(pSVar88._items,0,iVar35);
									}
									Wardraft_CargoPlane_StationUi.CollectRects(pWStack_a8._ui_5__3,pWStack_a8._rects_5__8);
									pUVar76 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar141 = (pUVar76.zeroVector).x;
									fVar146 = (pUVar76.zeroVector).y;
									fVar147 = (pUVar76.zeroVector).z;
									FUN_03781c00(&uStack_290,pWStack_a8._rects_5__8, Method_System_Collections_Generic_List<StationUi_WorldRect>_GetEnumerator__);
									uStack_1c0 = CONCAT44(fStack_28c, CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
									uStack_1a8 = uStack_278;
									pWStack_1b0 = uStack_280;
									uStack_198 = uStack_268;
									uStack_1a0 = uStack_270;
									uStack_188 = uStack_258;
									uStack_190 = uStack_260;
									while (uVar75 = FUN_04478800(&uStack_1c0, Method_System_Collections_Generic_List_Enumerator<StationUi_WorldRect>_MoveNext__), (uVar75 & 1) != 0) {
										fVar107 = (float)uStack_1a8;
										fVar120 = uStack_1a8._4_4_;
										fVar128 = (float)uStack_1a0;
										bVar28 = System_String.op_Equality(pWStack_1b0,"STATS");
										if (bVar28) {
											fVar147 = fVar128;
											fVar146 = fVar120;
											fVar141 = fVar107;
										}
									}
									FUN_044787fc(&uStack_1c0, Method_System_Collections_Generic_List_Enumerator<StationUi_WorldRect>_Dispose__);
									pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._holo_5__4);
									UVar153 = UnityEngine_Transform.get_position(pUVar44);
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar107 = UVar153.x - UVar152.x;
									fVar120 = UVar153.y - UVar152.y;
									fVar128 = UVar153.z - UVar152.z;
									fVar137 = SQRT(fVar128 * fVar128 + fVar107 * fVar107 + fVar120 * fVar120);
									if (fVar137 <= 1e-05) {
										pUVar76 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar107 = (pUVar76.zeroVector).x;
										fVar120 = (pUVar76.zeroVector).y;
										fVar128 = (pUVar76.zeroVector).z;
									}
									else {
										fVar107 = fVar107 / fVar137;
										fVar120 = fVar120 / fVar137;
										fVar128 = fVar128 / fVar137;
									}
									uStack_178 = CONCAT44(fVar107,(undefined4)uStack_178);
									uStack_170 = CONCAT44(fVar128,fVar120);
									pUVar76 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar148 = (pUVar76.upVector).x;
									fVar137 = (pUVar76.upVector).y;
									fVar149 = (pUVar76.upVector).z;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar108 = fVar128 * fVar137 - fVar120 * fVar149;
									fVar149 = fVar107 * fVar149 - fVar128 * fVar148;
									fVar137 = fVar120 * fVar148 - fVar107 * fVar137;
									fVar148 = SQRT(fVar137 * fVar137 + fVar108 * fVar108 + fVar149 * fVar149);
									if (fVar148 <= 1e-05) {
										pUVar76 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar108 = (pUVar76.zeroVector).x;
										fVar149 = (pUVar76.zeroVector).y;
										fVar137 = (pUVar76.zeroVector).z;
									}
									else {
										fVar108 = fVar108 / fVar148;
										fVar149 = fVar149 / fVar148;
										fVar137 = fVar137 / fVar148;
									}
									uStack_168 = CONCAT44(fVar149,fVar108);
									uStack_160 = CONCAT44(fVar120 * fVar137 - fVar128 * fVar149,fVar137);
									uStack_158 = CONCAT44(fVar107 * fVar149 - fVar120 * fVar108, fVar128 * fVar108 - fVar107 * fVar137);
									pSVar45 =  func_0x02600c80(System_Collections_Generic_List<Vector2[]>_TypeInfo);
									System_Collections_Generic_List<object>.ctor(pSVar45, Method_System_Collections_Generic_List<Vector2[]>__ctor__);
									FUN_03781c00(&uStack_290,pWStack_a8._rects_5__8, Method_System_Collections_Generic_List<StationUi_WorldRect>_GetEnumerator__);
									uStack_1b8 = CONCAT44(fStack_284,fStack_288);
									uStack_1c0 = CONCAT44(fStack_28c, CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
									uStack_1a8 = uStack_278;
									pWStack_1b0 = uStack_280;
									uStack_198 = uStack_268;
									uStack_1a0 = uStack_270;
									uStack_188 = uStack_258;
									uStack_190 = uStack_260;
									while (uVar75 = FUN_04478800(&uStack_1c0, Method_System_Collections_Generic_List_Enumerator<StationUi_WorldRect>_MoveNext__), (uVar75 & 1) != 0) {
										fVar128 = (float)uStack_1a0;
										fVar107 = (float)uStack_1a8;
										fVar120 = uStack_1a8._4_4_;
										fVar137 = uStack_1a0._4_4_;
										fVar148 = (float)uStack_198;
										fVar149 = uStack_198._4_4_;
										fVar108 = (float)uStack_190;
										fVar125 = uStack_190._4_4_;
										fVar102 = (float)uStack_188;
										pIVar56 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
										if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar109 = fVar107 - fVar137;
										fVar121 = fVar120 - fVar148;
										fVar129 = fVar128 - fVar149;
										fVar122 = fVar121 - fVar125;
										uVar110 = Wardraft_Dev_StationV4SelfTest.<Test>g__P_19_1(fVar109 - fVar108,fVar122,fVar129 - fVar102,&uStack_180);
										uVar37 = *(uint *)&pIVar56[1].monitor;
										*(undefined4 *)&pIVar56[2].klass = uVar110;
										*(float *)((long)&pIVar56[2].klass + 4) = fVar122;
										fVar107 = fVar107 + fVar137;
										fVar120 = fVar120 + fVar148;
										fVar137 = fVar120 - fVar125;
										fVar128 = fVar128 + fVar149;
										uVar110 = Wardraft_Dev_StationV4SelfTest.<Test>g__P_19_1(fVar107 - fVar108,fVar137,fVar128 - fVar102,&uStack_180);
										*(undefined4 *)&pIVar56[2].monitor = uVar110;
										*(float *)((long)&pIVar56[2].monitor + 4) = fVar137;
										fVar120 = fVar120 + fVar125;
										uVar110 = Wardraft_Dev_StationV4SelfTest.<Test>g__P_19_1(fVar107 + fVar108,fVar120,fVar128 + fVar102,&uStack_180);
										*(undefined4 *)&pIVar56[3].klass = uVar110;
										*(float *)((long)&pIVar56[3].klass + 4) = fVar120;
										fVar121 = fVar121 + fVar125;
										uVar110 = Wardraft_Dev_StationV4SelfTest.<Test>g__P_19_1(fVar109 + fVar108,fVar121,fVar129 + fVar102,&uStack_180);
										*(undefined4 *)&pIVar56[3].monitor = uVar110;
										*(float *)((long)&pIVar56[3].monitor + 4) = fVar121;
										pMVar72 = Method_System_Collections_Generic_List<Vector2[]>_Add__;
										pSVar41 = pSVar45._items;
										pSVar45._version = pSVar45._version + 1;
										uVar37 = pSVar45._size;
										if (uVar37 < (uint)pSVar41.Length) {
											pSVar45._size = uVar37 + 1;
											pSVar41[(int)uVar37] = pIVar56;
											func_0x026009b8(pSVar41.m_Items + (int)uVar37,pIVar56);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar45,pIVar56, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70));
										}
									}
									FUN_044787fc(&uStack_1c0, Method_System_Collections_Generic_List_Enumerator<StationUi_WorldRect>_Dispose__);
									__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
									System_Collections_Generic_List<Vector2>.ctor(__this_00,  Method_System_Collections_Generic_List<Vector2>__ctor__);
									pSVar97 = pWStack_a8._holo_5__4.boxes;
									pSVar77 = pSVar97.klass;
									uVar3._0_1_ = (pSVar77._2).rank;
									uVar3._1_1_ = (pSVar77._2).minimumAlignment;
									uVar75 = (ulong)uVar3;
									if (uVar75 != 0) {
										piVar92 = &((pSVar77._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar92 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BoxCollider>_TypeInfo)
											{
												pVVar46 = &(pSVar77.vtable)._0_Equals + *piVar92;
												goto code_r0x02b34dfc;
											}
											uVar75 = uVar75 - 1;
											piVar92 = piVar92 + 4;
										} while (uVar75 != 0);
									}
									pVVar46 = (VirtualInvokeData *) func_0x025e35b8(pSVar97, System_Collections_Generic_IEnumerable<BoxCollider>_TypeInfo,0);
		code_r0x02b34dfc:
									plVar47 = (long *)(*pVVar46.methodPtr)(pSVar97,pVVar46.method);
		code_r0x02b34e0c:
									lVar78 = *plVar47;
									uVar75 = (ulong)*(ushort *)(lVar78 + 0x12e);
									if (uVar75 != 0) {
										piVar92 = (int *)(*(long *)(lVar78 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar92 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar48 = (undefined8 *)(lVar78 + (long)*piVar92 * 0x10 + 0x138);
												goto code_r0x02b34e64;
											}
											uVar75 = uVar75 - 1;
											piVar92 = piVar92 + 4;
										} while (uVar75 != 0);
									}
									puVar48 = (undefined8 *) func_0x025e35b8(plVar47,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02b34e64:
									auVar156 = (*(code *)*puVar48)(plVar47,puVar48[1]);
									pMVar72 = auVar156._8_8_;
									if ((auVar156._0_8_ & 1) != 0) {
										lVar78 = *plVar47;
										uVar75 = (ulong)*(ushort *)(lVar78 + 0x12e);
										if (uVar75 != 0) {
											piVar92 = (int *)(*(long *)(lVar78 + 0xb0) + 8);
											do {
												if (*(System_Collections_Generic_IEnumerator_BoxCollider__c **)(piVar92 + -2) == System_Collections_Generic_IEnumerator<BoxCollider>_TypeInfo) {
													puVar48 = (undefined8 *)(lVar78 + (long)*piVar92 * 0x10 + 0x138);
													goto code_r0x02b34ec8;
												}
												uVar75 = uVar75 - 1;
												piVar92 = piVar92 + 4;
											} while (uVar75 != 0);
										}
										puVar48 = (undefined8 *) func_0x025e35b8(plVar47, System_Collections_Generic_IEnumerator<BoxCollider>_TypeInfo,0);
		code_r0x02b34ec8:
										pUVar49 = (*(code *)*puVar48)(plVar47,puVar48[1]);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar28 = UnityEngine_Object.op_Equality(pUVar49,null);
										if (!bVar28) {
											UVar152 = UnityEngine_BoxCollider.get_size(pUVar49);
											uVar96 = 0;
											uVar37 = 0;
											do {
												pUVar44 = UnityEngine_Component.get_transform(pUVar49);
												UVar153 = UnityEngine_BoxCollider.get_center(pUVar49);
												uVar110 = 0;
												uVar134 = 0;
												UVar153 = UnityEngine_Transform.TransformPoint(pUVar44,UVar152.x * 0.5 * (float)(int)((uVar96 & 2) - 1) + UVar153.x, UVar152.y * 0.5 * (float)(int)((uVar37 & 2) - 1) + UVar153.y, UVar152.z * 0.5 * (float)(int)((uVar37 >> 1 & 2) - 1) + UVar153.z);
												uVar65 = CONCAT44(uVar110,UVar153.y);
												if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												item_09.x = (float)Wardraft_Dev_StationV4SelfTest.<Test>g__P_19_1(UVar153.x,uVar65,CONCAT44(uVar134,UVar153.z), &uStack_180);
												pMVar72 = Method_System_Collections_Generic_List<Vector2>_Add__;
												pUVar79 = __this_00._items;
												__this_00._version = __this_00._version + 1;
												uVar100 = __this_00._size;
												item_09.y = (float)uVar65;
												if (uVar100 < (uint)pUVar79.Length) {
													__this_00._size = uVar100 + 1;
													pUVar79[(int)uVar100].x = item_09.x;
													pUVar79[(int)uVar100].y = item_09.y;
												}
												else {
													System_Collections_Generic_List<Vector2>.AddWithResize(__this_00,item_09, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar72 + 0x20) + 0xc0) + 0x70));
												}
												uVar37 = uVar37 + 1;
												uVar96 = uVar96 + 2;
											} while (uVar37 != 8);
										}
										goto code_r0x02b34e0c;
									}
									if (plVar47 != (long *)0x0) {
										lVar78 = *plVar47;
										uVar75 = (ulong)*(ushort *)(lVar78 + 0x12e);
										if (uVar75 != 0) {
											piVar92 = (int *)(*(long *)(lVar78 + 0xb0) + 8);
											do {
												if (*(System_IDisposable_c **)(piVar92 + -2) == System_IDisposable_TypeInfo) {
													puVar48 = (undefined8 *)(lVar78 + (long)*piVar92 * 0x10 + 0x138);
													goto code_r0x02b35098;
												}
												uVar75 = uVar75 - 1;
												piVar92 = piVar92 + 4;
											} while (uVar75 != 0);
										}
										puVar48 = (undefined8 *)func_0x025e35b8(plVar47,System_IDisposable_TypeInfo,0);
		code_r0x02b35098:
										(*(code *)*puVar48)(plVar47,puVar48[1]);
										pMVar72 = extraout_x1;
									}
									if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar72 = extraout_x1_00;
									}
									pUVar79 = Wardraft_Dev_StationV4SelfTest.Hull(__this_00,pMVar72);
									uVar37 = (uint)pUVar79.Length;
									uVar75 = (ulong)uVar37;
									if ((long)(uVar75 << 0x20) < 1) {
										fVar107 = -3.4028235e+38;
									}
									else {
										lVar78 = (long)(int)uVar37;
										fVar107 = -3.4028235e+38;
										pfVar91 = &pUVar79[0].y;
										do {
											lVar78 = lVar78 + -1;
											uVar75 = uVar75 - 1;
											if (fVar107 <= *pfVar91) {
												fVar107 = *pfVar91;
											}
											pfVar91 = pfVar91 + 2;
										} while (lVar78 != 0);
									}
									if (0 < pSVar45._size) {
										iVar35 = 0;
										do {
											FUN_03780a9c(&uStack_290,pWStack_a8._rects_5__8,iVar35, Method_System_Collections_Generic_List<StationUi_WorldRect>_get_Item__);
											bVar28 = System_String.op_Equality( CONCAT44(fStack_28c, CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290))),"STATS");
											if (bVar28) {
												pIVar56 = System_Collections_Generic_List<object>.get_Item(pSVar45,iVar35,  Method_System_Collections_Generic_List<Vector2[]>_get_Item__);
												uVar75 = (ulong)*(uint *)&pIVar56[1].monitor;
												if ((long)(uVar75 << 0x20) < 1) {
													fVar128 = 0.0;
													fVar120 = 3.4028235e+38;
												}
												else {
													lVar78 = (long)(int)*(uint *)&pIVar56[1].monitor;
													pfVar91 = (float *)((long)&pIVar56[2].klass + 4);
													fVar128 = 0.0;
													fVar120 = 3.4028235e+38;
													do {
														pIVar56 = (pfVar91 + -1);
														fVar137 = *pfVar91;
														lVar78 = lVar78 + -1;
														pfVar91 = pfVar91 + 2;
														uVar75 = uVar75 - 1;
														if (fVar137 <= fVar120) {
															fVar120 = fVar137;
														}
														if (fVar128 <= ABS(*(float *)&pIVar56.klass)) {
															fVar128 = ABS(*(float *)&pIVar56.klass);
														}
													} while (lVar78 != 0);
												}
												if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar29 = bVar29 & fVar107 < fVar120;
												Wardraft_Dev_StationV4SelfTest.<Test>g__P_19_1(fVar141,fVar146,fVar147,&uStack_180);
												fVar120 = (float)func_0x05699be0();
												if (fStack_2f8 <= ABS(fVar120) * 57.29578) {
													fStack_2f8 = ABS(fVar120) * 57.29578;
												}
												fVar120 = (float)func_0x05699be0(fVar128);
												if (fStack_2f4 <= fVar120 * 57.29578) {
													fStack_2f4 = fVar120 * 57.29578;
												}
											}
											pMVar72 = Method_System_Collections_Generic_List<Vector2[]>_get_Item__;
											pUVar50 =  System_Collections_Generic_List<object>.get_Item(pSVar45,iVar35,  Method_System_Collections_Generic_List<Vector2[]>_get_Item__);
											if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar120 = Wardraft_Dev_StationV4SelfTest.Gap(pUVar50,pUVar79,pMVar72);
											if (fVar120 < fVar112) {
												FUN_03780a9c(&uStack_290,pWStack_a8._rects_5__8,iVar35, Method_System_Collections_Generic_List<StationUi_WorldRect>_get_Item__);
												pSVar60 = System_String.Concat( CONCAT44(fStack_28c, CONCAT22(uStack_28e, CONCAT11(bStack_28f,uStack_290))), " vs GUN");
												fVar112 = fVar120;
											}
											uVar25 = uStack_246;
											bVar23 = bStack_247;
											bVar21 = (bool)uStack_248;
											uVar19 = uStack_28e;
											bVar30 = bStack_28f;
											bVar28 = (bool)uStack_290;
											uStack_28e = (undefined2)((uint)fVar142 >> 0x10);
											uVar20 = uStack_28e;
											uStack_290 = SUB41(fVar142,0);
											bVar32 = (bool)uStack_290;
											bStack_28f = SUB41((uint)fVar142 >> 8,0);
											bVar31 = bStack_28f;
											uStack_246 = (undefined2)((uint)fVar105 >> 0x10);
											uVar26 = uStack_246;
											uStack_248 = SUB41(fVar105,0);
											bVar22 = (bool)uStack_248;
											bStack_247 = SUB41((uint)fVar105 >> 8,0);
											bVar24 = bStack_247;
											uStack_290 = bVar28;
											bStack_28f = bVar30;
											uStack_28e = uVar19;
											uStack_248 = bVar21;
											bStack_247 = bVar23;
											uStack_246 = uVar25;
											if ((fVar120 <= 0.0) && (iVar34 = iVar34 + 1, iVar34 < 4)) {
												pSVar99 = __this_06.r;
												pSVar41 = func_0x02600adc(object___TypeInfo,4);
												FUN_03780a9c(&uStack_290,pWStack_a8._rects_5__8,iVar35, Method_System_Collections_Generic_List<StationUi_WorldRect>_get_Item__);
												pIVar56 =  CONCAT44(fStack_28c, CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
												pSVar41[0] = pIVar56;
												func_0x026009b8(pSVar41.m_Items,pIVar56);
												uStack_290 = bVar32;
												bStack_28f = bVar31;
												uStack_28e = uVar20;
												pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
												pSVar41[1] = pIVar56;
												func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
												uStack_248 = bVar22;
												bStack_247 = bVar24;
												uStack_246 = uVar26;
												pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_248);
												pSVar41[2] = pIVar56;
												func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
												auStack_210._0_4_ = fVar106;
												pIVar56 = func_0x02600b74(float_TypeInfo,auStack_210);
												pSVar41[3] = pIVar56;
												func_0x026009b8(pSVar41.m_Items + 3,pIVar56);
												pSVar63 = System_String.Format("        {0} covers the gun (eye {1:F2} m, {2:+0.00;-0.00} m, yaw {3})",pSVar41);
												System_Text_StringBuilder.AppendLine(pSVar99,pSVar63);
											}
											iVar86 = pSVar45._size;
											iVar36 = iVar35 + 1;
											iVar101 = iVar36;
											if (iVar36 < iVar86) {
												do {
													pUVar50 =  System_Collections_Generic_List<object>.get_Item(pSVar45,iVar35,  Method_System_Collections_Generic_List<Vector2[]>_get_Item__);
													pMVar72 = Method_System_Collections_Generic_List<Vector2[]>_get_Item__;
													b =  System_Collections_Generic_List<object>.get_Item(pSVar45,iVar101,  Method_System_Collections_Generic_List<Vector2[]>_get_Item__);
													if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													fVar120 = Wardraft_Dev_StationV4SelfTest.Gap(pUVar50,b,pMVar72);
													if (fVar120 < fVar112) {
														FUN_03780a9c(&uStack_290,pWStack_a8._rects_5__8,iVar35, Method_System_Collections_Generic_List<StationUi_WorldRect>_get_Item__);
														pSVar60 =  CONCAT44(fStack_28c, CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
														FUN_03780a9c(&uStack_290,pWStack_a8._rects_5__8,iVar101, Method_System_Collections_Generic_List<StationUi_WorldRect>_get_Item__);
														pSVar60 = System_String.Concat(pSVar60," vs ",  CONCAT44(fStack_28c, CONCAT22(uStack_28e, CONCAT11(bStack_28f,uStack_290))));
														fVar112 = fVar120;
													}
													if ((fVar120 <= 0.0) && (iVar34 = iVar34 + 1, iVar34 < 4)) {
														pSVar99 = __this_06.r;
														pSVar41 = func_0x02600adc(object___TypeInfo,4);
														FUN_03780a9c(&uStack_290,pWStack_a8._rects_5__8,iVar35, Method_System_Collections_Generic_List<StationUi_WorldRect>_get_Item__);
														pIVar56 =  CONCAT44(fStack_28c, CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
														pSVar41[0] = pIVar56;
														func_0x026009b8(pSVar41.m_Items,pIVar56);
														FUN_03780a9c(&uStack_290,pWStack_a8._rects_5__8,iVar101, Method_System_Collections_Generic_List<StationUi_WorldRect>_get_Item__);
														pIVar56 =  CONCAT44(fStack_28c, CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
														pSVar41[1] = pIVar56;
														func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
														uStack_290 = bVar32;
														bStack_28f = bVar31;
														uStack_28e = uVar20;
														pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
														pSVar41[2] = pIVar56;
														func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
														uStack_248 = bVar22;
														bStack_247 = bVar24;
														uStack_246 = uVar26;
														pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_248);
														pSVar41[3] = pIVar56;
														func_0x026009b8(pSVar41.m_Items + 3,pIVar56);
														pSVar63 = System_String.Format("        {0} overlaps {1} (eye {2:F2} m, {3:+0.00;-0.00} m)",pSVar41);
														System_Text_StringBuilder.AppendLine(pSVar99,pSVar63);
													}
													iVar86 = pSVar45._size;
													iVar101 = iVar101 + 1;
												} while (iVar101 < iVar86);
											}
											iVar35 = iVar36;
										} while (iVar36 < iVar86);
									}
									pWStack_a8._checkedViews_5__9 = pWStack_a8._checkedViews_5__9 + 1;
									uVar75 = (ulong)*(uint *)(array + 0x18);
									uVar74 = uVar74 + 1;
								} while ((long)uVar74 < (long)(int)*(uint *)(array + 0x18));
							}
							uVar73 = uVar73 + 1;
							uVar74 = (ulong)*(uint *)(lVar59 + 0x18);
						} while ((long)uVar73 < (long)(int)*(uint *)(lVar59 + 0x18));
					}
					uVar57 = uVar57 + 1;
					uVar73 = (ulong)*(uint *)(pSVar43 + 0x18);
				} while ((long)uVar57 < (long)(int)*(uint *)(pSVar43 + 0x18));
			}
			pSVar41 = func_0x02600adc(object___TypeInfo,6);
			pSVar63 = pWStack_a8._spec_5__30.display;
			if ((pSVar63 != null) && (lVar59 = func_0x02600b70(pSVar63,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[0] = pSVar63;
			func_0x026009b8(pSVar41.m_Items,pSVar63);
			iVar35 = pWStack_a8._rects_5__8._size;
			uStack_290 = (byte)iVar35;
			bStack_28f = SUB41((uint)iVar35 >> 8,0);
			uStack_28e = (undefined2)((uint)iVar35 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[1] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
			uStack_248 = (byte)iVar34;
			bStack_247 = SUB41((uint)iVar34 >> 8,0);
			uStack_246 = (undefined2)((uint)iVar34 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_248);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[2] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
			if ((pSVar60 != null) && (lVar59 = func_0x02600b70(pSVar60,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[3] = pSVar60;
			func_0x026009b8(pSVar41.m_Items + 3,pSVar60);
			auStack_210._0_4_ = fVar112 * 57.3;
			pIVar56 = func_0x02600b74(float_TypeInfo,auStack_210);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[4] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 4,pIVar56);
			iStack_24c = CONCAT31(iStack_24c._1_3_,bVar29);
			pIVar56 = func_0x02600b74(bool_TypeInfo,&iStack_24c);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[5] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 5,pIVar56);
			pSVar60 = System_String.Format("{0,-10}: {1} rects x 36 views: {2} overlaps (closest {3}, gap {4:F1} deg); stats above the gun {5}, ",pSVar41);
			uStack_220 = SUB41(fStack_2f8,0);
			bStack_21f = SUB41((uint)fStack_2f8 >> 8,0);
			uStack_21e = (undefined2)((uint)fStack_2f8 >> 0x10);
			pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_220);
			auStack_230._0_4_ = fStack_2f4;
			pIVar62 = func_0x02600b74(float_TypeInfo,auStack_230);
			pMVar72 = 0x0;
			pSVar63 = System_String.Format("its centre at most {0:F1} deg off the middle, its edges within {1:F1} deg",pIVar56,pIVar62);
			pSVar60 = System_String.Concat(pSVar60,pSVar63);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,(bool)(bVar29 & iVar34 == 0 & fStack_2f8 < 8.0 & fStack_2f4 < 28.0),pSVar60,pMVar72);
			pSVar60 = pWStack_a8._worstWhat_5__28;
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WVar33.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
			}
			Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar60,WVar33);
			pWStack_a8._worstWhat_5__28 = 0x0;
			func_0x026009b8(&pWStack_a8._worstWhat_5__28,0);
			pWStack_a8._spec_5__30 = 0x0;
			func_0x026009b8(&pWStack_a8._spec_5__30,0);
			iVar34 = pWStack_a8._f_5__23 + 1;
			pWStack_a8._f_5__23 = iVar34;
		code_r0x02b3e2e0:
			iVar35 = Wardraft_CargoPlane_AttachmentStation.get_GunCount(pWStack_a8._st_5__2);
			if (iVar34 < iVar35) {
				pSVar60 = Wardraft_CargoPlane_AttachmentStation.GunDataAt(pWStack_a8._st_5__2,pWStack_a8._f_5__23);
				pWStack_a8._worstWhat_5__28 = pSVar60;
				func_0x026009b8();
				Wardraft_CargoPlane_AttachmentStation.TestSelectGun(pWStack_a8._st_5__2,pWStack_a8._worstWhat_5__28);
				pSVar60 = pWStack_a8._worstWhat_5__28;
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar67 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar60);
				pWStack_a8._spec_5__30 = pWVar67;
				func_0x026009b8();
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar34 = 0;
				aWStack_148[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
				do {
					pWVar68 = Wardraft_Weapons_Attachments_GunSpec.Options(pWStack_a8._spec_5__30,(byte)iVar34);
					if (pWVar68.Length != 0) {
						iVar35 = (int)pWVar68.Length;
						bVar29 = pWVar68[iVar35 + -1];
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						aWStack_148[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_148,(byte)iVar34,bVar29);
					}
					WVar33.code = aWStack_148[0].code;
					iVar34 = iVar34 + 1;
				} while (iVar34 != 5);
				pSVar60 = pWStack_a8._worstWhat_5__28;
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar60,WVar33);
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x3d;
			}
			else {
				pSVar99 = __this_06.r;
				iVar34 = pWStack_a8._checkedViews_5__9;
				uStack_290 = (byte)iVar34;
				bStack_28f = SUB41((uint)iVar34 >> 8,0);
				uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
				pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
				pSVar60 = System_String.Format("  ({0} views checked)",pIVar56);
				System_Text_StringBuilder.AppendLine(pSVar99,pSVar60);
				System_Text_StringBuilder.AppendLine(__this_06.r," H. (v5) pedestal + open button + clearance + gun switch frame by frame");
				pUVar44 = UnityEngine_Component.get_transform(pWStack_a8._ui_5__3);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar41 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Collider>__);
				uVar37 = (uint)pSVar41.Length;
				if ((int)uVar37 < 1) {
					pUVar49 = 0x0;
				}
				else {
					uVar96 = 0;
					pUVar98 = 0x0;
					do {
						pUVar49 = pSVar41[(int)uVar96];
						pSVar60 = UnityEngine_Object.get_name(pUVar49);
						bVar28 = System_String.op_Equality(pSVar60,"C_StationPedestal");
						uVar37 = (uint)pSVar41.Length;
						uVar96 = uVar96 + 1;
						if (!bVar28) {
							pUVar49 = pUVar98;
						}
						pUVar98 = pUVar49;
					} while ((int)uVar96 < (int)uVar37);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar28 = UnityEngine_Object.op_Inequality(pUVar49,null);
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,"the pedestal has its collider (C_StationPedestal)",pMVar72);
				bVar28 = UnityEngine_Object.op_Inequality(pUVar49,null);
				if (bVar28) {
					UVar150 = UnityEngine_Transform.get_rotation(pUVar44);
					fVar106 = UVar150.w;
					fVar105 = UVar150.z;
					fVar142 = UVar150.y;
					fVar112 = UVar150.x;
					if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar150 = Wardraft_CargoPlane_StationUi.get_OpenRot();
					fVar120 = UVar150.w;
					fVar107 = UVar150.z;
					fVar141 = UVar150.y;
					fVar146 = UVar150.x;
					UVar152 = Wardraft_CargoPlane_StationUi.get_FaceCentre();
					UVar153 = Wardraft_CargoPlane_StationUi.get_FaceNormal();
					UVar152 = UnityEngine_Transform.TransformPoint(pUVar44,UVar152.x + UVar153.x * 0.0015,UVar152.y + UVar153.y * 0.0015, UVar152.z + UVar153.z * 0.0015);
					fVar147 = 0.0;
					UVar150.x = (fVar142 * fVar107 + fVar106 * fVar146 + fVar112 * fVar120) - fVar105 * fVar141;
					fStack_2c0 = 3.4028235e+38;
					iVar35 = 0;
					iVar34 = -2;
					do {
						iVar36 = -2;
						do {
							UVar153.y = (float)iVar36 * 0.5 * 0.115 * 0.5;
							UVar150.y = (fVar105 * fVar146 + fVar106 * fVar141 + fVar142 * fVar120) - fVar112 * fVar107;
							UVar150.w = ((fVar106 * fVar120 - fVar112 * fVar146) - fVar142 * fVar141) - fVar105 * fVar107;
							UVar150.z = (fVar112 * fVar141 + fVar106 * fVar107 + fVar105 * fVar120) - fVar142 * fVar146;
							UVar153.x = (float)iVar34 * 0.5 * 0.33 * 0.5;
							UVar153.z = 0.0;
							UVar153 = UnityEngine_Quaternion.op_Multiply(UVar150,UVar153);
							pUVar69 = UnityEngine_Component.get_transform(pUVar49);
							UVar154 = UnityEngine_Transform.get_position(pUVar69);
							pUVar69 = UnityEngine_Component.get_transform(pUVar49);
							UVar151 = UnityEngine_Transform.get_rotation(pUVar69);
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar128 = UVar152.x + UVar153.x;
							fVar137 = UVar152.y + UVar153.y;
							fVar148 = UVar152.z + UVar153.z;
							UVar155.y = fVar137;
							UVar155.x = fVar128;
							UVar155.z = fVar148;
							UVar153 = UnityEngine_Physics.ClosestPoint(UVar155,pUVar49,UVar154,UVar151);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar128 = UVar153.x - fVar128;
							fVar137 = UVar153.y - fVar137;
							fVar148 = UVar153.z - fVar148;
							fVar128 = SQRT(fVar148 * fVar148 + fVar128 * fVar128 + fVar137 * fVar137);
							iVar36 = iVar36 + 1;
							iVar35 = iVar35 + (uint)(fVar128 < 1e-05);
							if (fVar128 <= fStack_2c0) {
								fStack_2c0 = fVar128;
							}
							if (fVar147 <= fVar128) {
								fVar147 = fVar128;
							}
						} while (iVar36 != 3);
						iVar34 = iVar34 + 1;
					} while (iVar34 != 3);
					if ((Wardraft_CargoPlane_StationUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar152 = Wardraft_CargoPlane_StationUi.get_OpenPos();
					UVar152 = UnityEngine_Transform.TransformPoint(pUVar44,UVar152.x,UVar152.y,UVar152.z);
					pUVar69 = UnityEngine_Component.get_transform(pUVar49);
					UVar153 = UnityEngine_Transform.get_position(pUVar69);
					pUVar69 = UnityEngine_Component.get_transform(pUVar49);
					UVar150 = UnityEngine_Transform.get_rotation(pUVar69);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar153 = UnityEngine_Physics.ClosestPoint(UVar152,pUVar49,UVar153,UVar150);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar150 = UnityEngine_Transform.get_rotation(pUVar44);
					fVar107 = UVar150.w;
					fVar146 = UVar150.z;
					fVar105 = UVar150.y;
					fVar112 = UVar150.x;
					UVar150 = Wardraft_CargoPlane_StationUi.get_OpenRot();
					fVar120 = UVar150.w;
					fVar141 = UVar150.z;
					fVar106 = UVar150.y;
					fVar142 = UVar150.x;
					UVar151.x = (fVar105 * fVar141 + fVar107 * fVar142 + fVar112 * fVar120) - fVar146 * fVar106;
					UVar151.z = (fVar112 * fVar106 + fVar107 * fVar141 + fVar146 * fVar120) - fVar105 * fVar142;
					UVar151.y = (fVar146 * fVar142 + fVar107 * fVar106 + fVar105 * fVar120) - fVar112 * fVar141;
					UVar151.w = ((fVar107 * fVar120 - fVar112 * fVar142) - fVar105 * fVar106) - fVar146 * fVar141;
					UVar154 = UnityEngine_Quaternion.op_Multiply(UVar151,UnityEngine_Vector3.forwardVector);
					pUVar69 = UnityEngine_Component.get_transform(pUVar49);
					UVar155 = UnityEngine_Transform.get_position(pUVar69);
					pUVar69 = UnityEngine_Component.get_transform(pUVar49);
					UVar150 = UnityEngine_Transform.get_rotation(pUVar69);
					fVar112 = UVar152.x + UVar154.x * 0.01;
					fVar142 = UVar152.y + UVar154.y * 0.01;
					fVar105 = UVar152.z + UVar154.z * 0.01;
					UVar154.y = fVar142;
					UVar154.x = fVar112;
					UVar154.z = fVar105;
					UVar154 = UnityEngine_Physics.ClosestPoint(UVar154,pUVar49,UVar155,UVar150);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar142 = UVar154.y - fVar142;
					fVar105 = UVar154.z - fVar105;
					fVar106 = UVar153.x - UVar152.x;
					fVar146 = UVar153.y - UVar152.y;
					fVar141 = UVar153.z - UVar152.z;
					fVar112 = UVar154.x - fVar112;
					fVar106 = SQRT(fVar141 * fVar141 + fVar106 * fVar106 + fVar146 * fVar146);
					fVar112 = SQRT(fVar105 * fVar105 + fVar112 * fVar112 + fVar142 * fVar142);
					if ((iVar35 != 0) || (fStack_2c0 < 0.0005)) {
						bVar28 = false;
					}
					else if (fVar147 <= 0.003) {
						if (fVar106 <= 0.009) {
							bVar28 = false;
						}
						else if (0.015 <= fVar106) {
							bVar28 = false;
						}
						else {
							if (fVar112 <= 0.0005) goto code_r0x02b3f244;
							bVar28 = fVar112 < 0.004;
						}
					}
					else {
		code_r0x02b3f244:
						bVar28 = false;
					}
					pSVar41 = func_0x02600adc(object___TypeInfo,5);
					fStack_2c0 = fStack_2c0 * 1000.0;
					uStack_290 = SUB41(fStack_2c0,0);
					bStack_28f = SUB41((uint)fStack_2c0 >> 8,0);
					uStack_28e = (undefined2)((uint)fStack_2c0 >> 0x10);
					pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
					pSVar41[0] = pIVar56;
					func_0x026009b8(pSVar41.m_Items,pIVar56);
					fVar147 = fVar147 * 1000.0;
					uStack_248 = SUB41(fVar147,0);
					bStack_247 = SUB41((uint)fVar147 >> 8,0);
					uStack_246 = (undefined2)((uint)fVar147 >> 0x10);
					pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_248);
					pSVar41[1] = pIVar56;
					func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
					auStack_210._0_4_ = 3.50325e-44;
					pIVar56 = func_0x02600b74(int_TypeInfo,auStack_210);
					pSVar41[2] = pIVar56;
					func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
					fVar106 = fVar106 * 1000.0;
					uStack_220 = SUB41(fVar106,0);
					bStack_21f = SUB41((uint)fVar106 >> 8,0);
					uStack_21e = (undefined2)((uint)fVar106 >> 0x10);
					pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_220);
					pSVar41[3] = pIVar56;
					func_0x026009b8(pSVar41.m_Items + 3,pIVar56);
					auStack_230._0_4_ = fVar112 * 1000.0;
					pIVar56 = func_0x02600b74(float_TypeInfo,auStack_230);
					pSVar41[4] = pIVar56;
					func_0x026009b8(pSVar41.m_Items + 4,pIVar56);
					pSVar60 = System_String.Format("open button ON the pedestal: its backdrop {0:F1}..{1:F1} mm over the slanted face at {2} points (0 inside); button face {3:F1} mm over it at rest, {4:F1} mm fully pushed",pSVar41);
					Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
					pWVar39 = pWStack_a8._ui_5__3;
					pTVar70 = pWVar39.openText;
					if ((float)(pTVar70.m_lineJustificationStack).index == 3.0) {
						iVar34 = TMPro_TMP_Text.get_alignment(pTVar70);
						bVar28 = iVar34 == 0x201;
						pWVar39 = pWStack_a8._ui_5__3;
					}
					else {
						bVar28 = false;
					}
					iVar34 = (pWVar39.openText.m_lineJustificationStack).index;
					uStack_290 = (byte)iVar34;
					bStack_28f = SUB41((uint)iVar34 >> 8,0);
					uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
					pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
					pTVar70 = pWStack_a8._ui_5__3.openText;
					iVar34 = TMPro_TMP_Text.get_alignment(pTVar70);
					uStack_248 = (byte)iVar34;
					bStack_247 = SUB41((uint)iVar34 >> 8,0);
					uStack_246 = (undefined2)((uint)iVar34 >> 0x10);
					pIVar62 = func_0x02600b74(TMPro_TextAlignmentOptions_TypeInfo,&uStack_248);
					pMVar72 = 0x0;
					pSVar60 = System_String.Format("open button label: the mirror menu's text (spacing {0}, {1})",pIVar56,pIVar62);
					Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar49 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<ArsenalPlatform>__);
				bVar28 = UnityEngine_Object.op_Inequality(pUVar49,null);
				if (bVar28) {
					pUVar69 = UnityEngine_Component.get_transform(pUVar49);
					UVar152 = UnityEngine_Transform.get_position(pUVar69);
					uVar115 = NEON_fmov(0x3fa00000,4);
					fVar142 = 1.25;
					pfVar91 = (float *)((long)&pUVar49[1].monitor + 4);
					pUVar76 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar123 = (pUVar76.upVector).x;
					uVar124 = (pUVar76.upVector).y;
					pUVar85 = &pUVar49[1].monitor;
					uVar65._0_4_ = UVar152.x + (float)uVar123 * (float)uVar115;
					uVar65._4_4_ = UVar152.y + (float)uVar124 * (float)((ulong)uVar115 >> 0x20);
					fVar112 = UVar152.z + (pUVar76.upVector).z * 1.25;
				}
				else {
					fVar112 = 0.0;
					pUVar76 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar65._0_4_ = 0.0;
					uVar65._4_4_ = -100.0;
					pUVar85 = &pUVar76.oneVector;
					pfVar91 = &(pUVar76.oneVector).z;
					fVar142 = (pUVar76.oneVector).y * 0.5;
				}
				pWVar71 = pWStack_a8._st_5__2.panel;
				fVar105 = pUVar85.x;
				fVar106 = *pfVar91;
				pUVar69 = UnityEngine_Component.get_transform(pWVar71);
				fVar147 = pWStack_a8._ui_5__3.holoY;
				UStack_2a8.m_Extents.x = fVar105 * 0.5;
				UStack_2a8.m_Extents.z = fVar106 * 0.5;
				pMVar72 = 0x0;
				UStack_2a8.m_Center._0_8_ = uVar65;
				UStack_2a8.m_Center.z = fVar112;
				UStack_2a8.m_Extents.y = fVar142;
				__this_04 = Wardraft_CargoPlane_StationClearance.Check(pUVar44,pUVar69,fVar147,0.33,0.16,0.436,fVar147 + -0.08,0.0567,0.3, &UStack_2a8,0.02);
				bVar28 = Wardraft_CargoPlane_StationClearance_Result.get_Ok(__this_04);
				pSVar60 = "button clearance (min 2 cm): ";
				if (bVar28) {
					bVar28 = 0.02 <= __this_04.worstGap;
				}
				else {
					bVar28 = false;
				}
				pSVar63 =  (*(__this_04.klass.vtable)._3_ToString.methodPtr) (__this_04,(__this_04.klass.vtable)._3_ToString.method);
				pSVar60 = System_String.Concat(pSVar60,pSVar63);
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pMVar72);
				Wardraft_CargoPlane_AttachmentStation.TestDeployNow(pWStack_a8._st_5__2);
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x40;
			}
			break;
		case 0x40:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x41;
			break;
		case 0x41:
			*piVar92 = -1;
			iVar34 = UnityEngine_Shader.PropertyToID("_HoloScanY");
			pWStack_a8._f_5__23 = iVar34;
			iVar34 = UnityEngine_Shader.PropertyToID("_HoloBuild");
			pWStack_a8._sounds0_5__15 = iVar34;
			pWStack_a8._k_5__13 = 0;
			pWStack_a8._f_5__26 = 0;
			pWStack_a8._tDeployStart_5__17 = 0.0;
			pWStack_a8._worstWhat_5__28 = "";
			func_0x026009b8(&pWStack_a8._worstWhat_5__28);
			iVar34 = 0;
			pWStack_a8.__7__wrap40 = 0;
			goto code_r0x02b37124;
		case 0x42:
			pWVar39 = pWStack_a8._ui_5__3;
			pWStack_a8.__1__state = -1;
			if (pWVar39 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			pWVar87 = pWVar39.gunButtons;
			if (pWVar87 == null) {
				ThrowNullReferenceException(pWVar39,uVar65);
			}
			uVar37 = pWStack_a8._target_5__43;
			pWVar87[(int)uVar37].lastPress = -10.0;
			Wardraft_CargoPlane_StationUi.TestPokeGun(pWVar39,uVar37);
			if (pWStack_a8._st_5__2.index == pWStack_a8._target_5__43) {
				pWStack_a8._f_5__44 = 0;
				pWStack_a8._k_5__13 = pWStack_a8._k_5__13 + 1;
				goto code_r0x02b370e0;
			}
		code_r0x02b37118:
			iVar34 = pWStack_a8.__7__wrap40 + 1;
			pWStack_a8.__7__wrap40 = iVar34;
		code_r0x02b37124:
			iVar35 = Wardraft_CargoPlane_AttachmentStation.get_GunCount(pWStack_a8._st_5__2);
			if (iVar34 < iVar35 + 2) {
				pWVar58 = pWStack_a8._st_5__2;
				iVar34 = pWVar58.index;
				iVar35 = pWStack_a8.__7__wrap40;
				iVar36 = Wardraft_CargoPlane_AttachmentStation.get_GunCount(pWVar58);
				iVar34 = iVar34 + iVar35 % 3 + 1;
				iVar35 = 0;
				if (iVar36 != 0) {
					iVar35 = iVar34 / iVar36;
				}
				pWStack_a8._target_5__43 = iVar34 - iVar35 * iVar36;
				pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar56,1.0);
				pWStack_a8.__2__current = pIVar56;
				func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
				iVar34 = 0x42;
			}
			else {
				iVar34 = pWStack_a8._k_5__13;
				iVar35 = Wardraft_CargoPlane_AttachmentStation.get_GunCount(pWStack_a8._st_5__2);
				if ((iVar34 < iVar35) || (pWStack_a8._f_5__26 != 0)) {
					bVar28 = false;
				}
				else {
					bVar28 = pWStack_a8._tDeployStart_5__17 <= 0.0;
				}
				pSVar41 = func_0x02600adc(object___TypeInfo,4);
				iVar34 = pWStack_a8._k_5__13;
				uStack_290 = (byte)iVar34;
				bStack_28f = SUB41((uint)iVar34 >> 8,0);
				uStack_28e = (undefined2)((uint)iVar34 >> 0x10);
				pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
				pSVar41[0] = pIVar56;
				func_0x026009b8(pSVar41.m_Items,pIVar56);
				iVar34 = pWStack_a8._f_5__26;
				uStack_248 = (byte)iVar34;
				bStack_247 = SUB41((uint)iVar34 >> 8,0);
				uStack_246 = (undefined2)((uint)iVar34 >> 0x10);
				pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_248);
				pSVar41[1] = pIVar56;
				func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
				auStack_210._0_4_ = pWStack_a8._tDeployStart_5__17 * 100.0;
				pIVar56 = func_0x02600b74(float_TypeInfo,auStack_210);
				pSVar41[2] = pIVar56;
				func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
				pSVar60 = pWStack_a8._worstWhat_5__28;
				pSVar41[3] = pSVar60;
				func_0x026009b8(pSVar41.m_Items + 3,pSVar60);
				pSVar60 = System_String.Format("gun switch frame by frame ({0} switches x 4 frames): the new gun is fully hidden on the press frame and only appears with the build-in; frames ahead of the build-in: {1} (most shown on a press frame: {2:F0}% {3})",pSVar41);
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,in_x3);
				uStack_220 = false;
				bStack_21f = false;
				System_Nullable<bool>.ctor(&uStack_220,false, Method_System_Nullable<bool>__ctor__);
				if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SVar17.value = bStack_21f;
				SVar17.hasValue = (bool)uStack_220;
				Wardraft_CargoPlane_StationZone.TestOn = SVar17;
		code_r0x02b373d0:
				if (pWStack_a8._seq_5__5._Phase_k__BackingField == 0) {
					uStack_290 = false;
					bStack_28f = false;
					System_Nullable<bool>.ctor(&uStack_290,true, Method_System_Nullable<bool>__ctor__);
					if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					SVar12.value = bStack_28f;
					SVar12.hasValue = (bool)uStack_290;
					Wardraft_CargoPlane_StationZone.TestOn = SVar12;
					pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar56,0.4);
					pWStack_a8.__2__current = pIVar56;
					func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
					iVar34 = 0x46;
				}
				else {
					pWStack_a8.__2__current = 0x0;
					func_0x026009b8(&pWStack_a8.__2__current,0);
					iVar34 = 0x45;
				}
			}
			break;
		case 0x43:
			pWStack_a8.__1__state = -1;
			fVar112 = (float)FUN_05445640(pWStack_a8._f_5__23,0);
			fVar142 = (float)FUN_05445640(pWStack_a8._sounds0_5__15,0);
			pUVar40 = pWStack_a8._holo_5__4.built;
			pSVar41 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar40,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
			uVar37 = (uint)pSVar41.Length;
			if ((int)uVar37 < 1) {
				fVar106 = -3.4028235e+38;
				fVar105 = 3.4028235e+38;
			}
			else {
				uVar96 = 0;
				fVar105 = 3.4028235e+38;
				fVar106 = -3.4028235e+38;
				do {
					pUVar94 = pSVar41[(int)uVar96];
					UnityEngine_Renderer.get_bounds(&uStack_290,pUVar94);
					fVar147 = fStack_28c;
					fVar146 = (float)uStack_280;
					UnityEngine_Renderer.get_bounds(&uStack_290,pUVar94);
					uVar37 = (uint)pSVar41.Length;
					if (fVar147 - fVar146 <= fVar105) {
						fVar105 = fVar147 - fVar146;
					}
					uVar96 = uVar96 + 1;
					if (fVar106 <= fStack_28c + (float)uStack_280) {
						fVar106 = fStack_28c + (float)uStack_280;
					}
				} while ((int)uVar96 < (int)uVar37);
			}
			fVar147 = 1.0;
			if (fVar142 < 0.999) {
				fVar112 = (fVar112 - fVar105) / (fVar106 - fVar105);
				fVar147 = 0.0;
				if ((0.0 <= fVar112) && (fVar147 = fVar112, 1.0 < fVar112)) {
					fVar147 = 1.0;
				}
			}
			iVar34 = pWStack_a8._f_5__44;
			if (iVar34 == 0) {
				fVar112 = 0.0;
			}
			else {
				fVar112 = UnityEngine_Time.get_deltaTime();
				fVar142 = pWStack_a8._holo_5__4.buildSeconds;
				if (fVar142 <= 0.05) {
					fVar142 = 0.05;
				}
				fVar112 = ((fVar112 * (float)iVar34) / fVar142) * 1.6 + 0.02;
			}
			if ((fVar112 + 0.0001 < fVar147) && (pWStack_a8._f_5__26 = pWStack_a8._f_5__26 + 1, pWStack_a8._tDeployStart_5__17 < fVar147))
			{
				pWStack_a8._tDeployStart_5__17 = fVar147;
				pSVar60 = Wardraft_CargoPlane_AttachmentStation.get_CurrentGunData(pWStack_a8._st_5__2);
				pSVar63 = System_Int32.ToString((int)pWStack_a8 + 0x154);
				pSVar60 = System_String.Concat(pSVar60," frame ",pSVar63);
				pWStack_a8._worstWhat_5__28 = pSVar60;
				func_0x026009b8();
			}
			if ((pWStack_a8._f_5__44 == 0) && (pWStack_a8._tDeployStart_5__17 < fVar147)) {
				pWStack_a8._tDeployStart_5__17 = fVar147;
				pSVar60 = Wardraft_CargoPlane_AttachmentStation.get_CurrentGunData(pWStack_a8._st_5__2);
				pSVar60 = System_String.Concat(pSVar60," frame 0");
				pWStack_a8._worstWhat_5__28 = pSVar60;
				func_0x026009b8();
			}
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x44;
			break;
		case 0x44:
			pWStack_a8.__1__state = -1;
			iVar34 = pWStack_a8._f_5__44 + 1;
			pWStack_a8._f_5__44 = iVar34;
			if (3 < iVar34) goto code_r0x02b37118;
		code_r0x02b370e0:
			pUVar55 =  func_0x02600c80(UnityEngine_WaitForEndOfFrame_TypeInfo);
			UnityEngine_WaitForEndOfFrame.ctor(pUVar55);
			pWStack_a8.__2__current = pUVar55;
			func_0x026009b8(&pWStack_a8.__2__current,pUVar55);
			iVar34 = 0x43;
			break;
		case 0x45:
			*piVar92 = -1;
			goto code_r0x02b373d0;
		case 0x46:
			pWVar39 = pWStack_a8._ui_5__3;
			pWStack_a8.__1__state = -1;
			if (pWVar39 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			if (pWVar39.openButton == null) {
				ThrowNullReferenceException(pWVar39,uVar65);
			}
			pWVar39.openButton.lastPress = -10.0;
			Wardraft_CargoPlane_StationUi.TestPokeOpen(pWVar39);
			pWStack_a8._sawRings_5__21 = false;
			pWStack_a8._tDeployed_5__22 = -1.0;
			fVar112 = UnityEngine_Time.get_time();
			pWStack_a8._tGun_5__18 = fVar112;
			goto code_r0x02b36d1c;
		case 0x47:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._holo_5__4 == null) {
				ThrowNullReferenceException(0,uVar65);
			}
			bVar28 = Wardraft_CargoPlane_StationHologram.get_Visible(pWStack_a8._holo_5__4);
			if ((bVar28) && (pWStack_a8._sawRings_5__21 == false)) {
				fVar112 = (float)FUN_05445640(pWStack_a8._f_5__23,0);
				fVar142 = (float)FUN_05445640(pWStack_a8._sounds0_5__15,0);
				pUVar40 = pWStack_a8._holo_5__4.built;
				pSVar41 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar40,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
				uVar37 = (uint)pSVar41.Length;
				if ((int)uVar37 < 1) {
					fVar106 = -3.4028235e+38;
					fVar105 = 3.4028235e+38;
				}
				else {
					uVar96 = 0;
					fVar105 = 3.4028235e+38;
					fVar106 = -3.4028235e+38;
					do {
						pUVar94 = pSVar41[(int)uVar96];
						UnityEngine_Renderer.get_bounds(&uStack_290,pUVar94);
						fVar147 = fStack_28c;
						fVar146 = (float)uStack_280;
						UnityEngine_Renderer.get_bounds(&uStack_290,pUVar94);
						uVar37 = (uint)pSVar41.Length;
						if (fVar147 - fVar146 <= fVar105) {
							fVar105 = fVar147 - fVar146;
						}
						uVar96 = uVar96 + 1;
						if (fVar106 <= fStack_28c + (float)uStack_280) {
							fVar106 = fStack_28c + (float)uStack_280;
						}
					} while ((int)uVar96 < (int)uVar37);
				}
				fVar147 = 1.0;
				if (fVar142 < 0.999) {
					fVar112 = (fVar112 - fVar105) / (fVar106 - fVar105);
					fVar147 = 0.0;
					if (0.0 <= fVar112) {
						fVar147 = fVar112;
					}
				}
				pWStack_a8._tDeployed_5__22 = fVar147;
			}
			bVar28 = Wardraft_CargoPlane_StationHologram.get_Visible(pWStack_a8._holo_5__4);
			pWStack_a8.__2__current = 0x0;
			pWStack_a8._sawRings_5__21 = bVar28;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar34 = 0x48;
			break;
		case 0x48:
			*piVar92 = -1;
		code_r0x02b36d1c:
			if ((pWStack_a8._seq_5__5._Phase_k__BackingField == 2) || (fVar112 = UnityEngine_Time.get_time(), 6.0 <= fVar112 - pWStack_a8._tGun_5__18)) {
				fVar142 = pWStack_a8._tDeployed_5__22;
				fVar112 = fVar142 * 100.0;
				uStack_290 = SUB41(fVar112,0);
				bStack_28f = SUB41((uint)fVar112 >> 8,0);
				uStack_28e = (undefined2)((uint)fVar112 >> 0x10);
				pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
				pSVar60 = System_String.Format("first deploy: on the frame the gun appears {0:F0}% of it is drawn (fully hidden, then the build-in)",pIVar56);
				Wardraft_Dev_StationV4SelfTest.Check(__this_06,fVar142 == 0.0,pSVar60,in_x3);
				Wardraft_CargoPlane_AttachmentStation.TestDeployNow(pWStack_a8._st_5__2);
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x49;
			}
			else {
				pUVar55 =  func_0x02600c80(UnityEngine_WaitForEndOfFrame_TypeInfo);
				UnityEngine_WaitForEndOfFrame.ctor(pUVar55);
				pWStack_a8.__2__current = pUVar55;
				func_0x026009b8(&pWStack_a8.__2__current,pUVar55);
				iVar34 = 0x47;
			}
			break;
		case 0x49:
			pWStack_a8._worstWhat_5__28 = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8._worstWhat_5__28,0);
			Wardraft_CargoPlane_StationHologram.TestSetYaw(pWStack_a8._holo_5__4,0.0);
			if (pWStack_a8._saved_5__6 == null)
			{
				ThrowNullReferenceException();
			}
			FUN_04301b74(&uStack_290,pWStack_a8._saved_5__6, Method_System_Collections_Generic_Dictionary<string,_Loadout>_GetEnumerator__);
			uStack_1e8 = CONCAT44(fStack_284,fStack_288);
			uStack_1f0 = CONCAT44(fStack_28c,CONCAT22(uStack_28e,CONCAT11(bStack_28f,uStack_290)));
			uStack_1d8 = uStack_278;
			pWStack_1e0 = uStack_280;
			uStack_1d0 = uStack_270;
			while (uVar57 = FUN_044a9f54(&uStack_1f0, Method_System_Collections_Generic_Dictionary_Enumerator<string,_Loadout>_MoveNext__), pWVar67 = pWStack_1e0, (uVar57 & 1) != 0) {
				WVar33.code = uStack_1d8._0_2_;
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Weapons_Attachments_LoadoutStore.Set(pWVar67,WVar33);
			}
			FUN_044aa078(&uStack_1f0, Method_System_Collections_Generic_Dictionary_Enumerator<string,_Loadout>_Dispose__);
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar82 = Wardraft_CargoPlane_StationZone_TypeInfo.static_fields;
			(pWVar82.TestOn).hasValue = false;
			(pWVar82.TestOn).value = false;
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_StationHologram.TestTips = 0x0;
			func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,0);
			pWVar83 = Wardraft_CargoPlane_HoloPoke_TypeInfo.static_fields;
			(pWVar83.TestTip).hasValue = false;
			*(undefined3 *)&(pWVar83.TestTip).field_0x1 = 0;
			(pWVar83.TestTip).value.x = 0.0;
			(pWVar83.TestTip).value.y = 0.0;
			(pWVar83.TestTip).value.z = 0.0;
			pWStack_a8._ui_5__3 = 0x0;
			func_0x026009b8(&pWStack_a8._ui_5__3,0);
			pWStack_a8._holo_5__4 = 0x0;
			func_0x026009b8(&pWStack_a8._holo_5__4,0);
			pWStack_a8._seq_5__5 = 0x0;
			func_0x026009b8(&pWStack_a8._seq_5__5,0);
			pWStack_a8._saved_5__6 = 0x0;
			func_0x026009b8(&pWStack_a8._saved_5__6,0);
			pWStack_a8._rects_5__8 = 0x0;
			func_0x026009b8(&pWStack_a8._rects_5__8,0);
		code_r0x02b374e8:
			iVar34 = __this_06.fails;
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_StationV4SelfTest._Failures_k__BackingField = iVar34;
			pSVar99 = __this_06.r;
			pSVar60 = "ALL PASSED";
			if (__this_06.fails != 0) {
				pSVar60 = System_Int32.ToString((int)&__this_06.fails);
				pSVar60 = System_String.Concat(pSVar60," FAILED");
			}
			System_Text_StringBuilder.AppendLine(pSVar99,pSVar60);
			pSVar99 = __this_06.r;
			pSVar60 =  (*(pSVar99.klass.vtable)._3_ToString.methodPtr) (pSVar99,(pSVar99.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_StationV4SelfTest._LastReport_k__BackingField = pSVar60;
			func_0x026009b8(Wardraft_Dev_StationV4SelfTest_TypeInfo.static_fields,pSVar60);
			System_IO_Directory.CreateDirectory("Logs");
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_IO_File.WriteAllText("Logs/station_v4.txt", Wardraft_Dev_StationV4SelfTest._LastReport_k__BackingField);
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar60 = Wardraft_Dev_StationV4SelfTest._LastReport_k__BackingField;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar60);
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_StationV4SelfTest_TypeInfo);
			}
			bVar28 = false;
			Wardraft_Dev_StationV4SelfTest._Running_k__BackingField = false;
			goto LAB_02b3e0d4;
		}
		code_r0x02b3e0cc:
		pWStack_a8.__1__state = iVar34;
		bVar28 = true;
		goto LAB_02b3e0d4;
		code_r0x02b39970:
		lVar59 = *plVar47;
		uVar57 = (ulong)*(ushort *)(lVar59 + 0x12e);
		if (uVar57 != 0) {
			piVar92 = (int *)(*(long *)(lVar59 + 0xb0) + 8);
			do {
				if (*(System_Collections_Generic_IEnumerator_BoxCollider__c **)(piVar92 + -2) == System_Collections_Generic_IEnumerator<BoxCollider>_TypeInfo) {
					puVar48 = (undefined8 *)(lVar59 + (long)*piVar92 * 0x10 + 0x138);
					goto code_r0x02b399bc;
				}
				uVar57 = uVar57 - 1;
				piVar92 = piVar92 + 4;
			} while (uVar57 != 0);
		}
		puVar48 = (undefined8 *) func_0x025e35b8(plVar47,System_Collections_Generic_IEnumerator<BoxCollider>_TypeInfo,0);
		code_r0x02b399bc:
		pUVar49 = (*(code *)*puVar48)(plVar47,puVar48[1]);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar28 = UnityEngine_Object.op_Equality(pUVar49,null);
		iVar101 = 0xf7;
		iVar36 = iVar101;
		if (!bVar28) {
			iVar36 = 0;
		}
		if (iVar36 == 0xf7) goto code_r0x02b39910;
		if (iVar36 == 0) {
			bVar28 = UnityEngine_Collider.get_isTrigger(pUVar49);
			iVar36 = 0xf9;
			if (!bVar28) {
				iVar36 = 0;
			}
			if (iVar36 == 0) {
				iVar34 = iVar34 + 1;
			}
			else if (iVar36 != 0xf9) goto code_r0x02b39a94;
			pUVar40 = UnityEngine_Component.get_gameObject(pUVar49);
			uVar37 = UnityEngine_GameObject.get_layer(pUVar40);
			uVar37 = 1 << (ulong)(uVar37 & 0x1f);
			iVar36 = 0;
			if ((pWStack_a8._k_5__13 & uVar37) != 0) {
				iVar36 = 0xfa;
			}
			if (iVar36 == 0) {
				if ((pWStack_a8._sounds0_5__15 & uVar37) != 0) {
					iVar101 = 0;
				}
				if (iVar101 == 0xf7) goto code_r0x02b39910;
				iVar36 = iVar101;
				if (iVar101 == 0) {
		code_r0x02b39a88:
					iVar35 = iVar35 + 1;
					goto code_r0x02b39910;
				}
			}
			else if (iVar36 == 0xfa) goto code_r0x02b39a88;
		}
		code_r0x02b39a94:
		if (plVar47 == (long *)0x0) goto code_r0x02b39b00;
		lVar59 = *plVar47;
		uVar57 = (ulong)*(ushort *)(lVar59 + 0x12e);
		if (uVar57 == 0) goto code_r0x02b39ad8;
		piVar92 = (int *)(*(long *)(lVar59 + 0xb0) + 8);
		goto code_r0x02b39ac0;
		while( true ) {
			uVar57 = uVar57 - 1;
			piVar92 = piVar92 + 4;
			if (uVar57 == 0) break;
		code_r0x02b39ac0:
			if (*(System_IDisposable_c **)(piVar92 + -2) == System_IDisposable_TypeInfo) {
				puVar48 = (undefined8 *)(lVar59 + (long)*piVar92 * 0x10 + 0x138);
				goto code_r0x02b39af4;
			}
		}
		code_r0x02b39ad8:
		puVar48 = (undefined8 *)func_0x025e35b8(plVar47,System_IDisposable_TypeInfo,0);
		code_r0x02b39af4:
		(*(code *)*puVar48)(plVar47,puVar48[1]);
		code_r0x02b39b00:
		if ((iVar36 == 0xfb) || (iVar36 == 0)) {
			if (pWStack_a8._sawRowMid_5__20 == false) {
				bVar28 = false;
			}
			else if (0.01 <= pWStack_a8._turnedEmpty_5__33) {
				bVar28 = false;
			}
			else if (fVar112 <= 200.0) {
				bVar28 = false;
			}
			else {
				bVar28 = false;
				if ((pWStack_a8._collapse_5__27 < 0.75) && (iVar34 == 0)) {
					bVar28 = iVar35 == 0;
				}
			}
			pSVar60 = pWStack_a8._worstWhat_5__28;
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar67 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar60);
			pSVar97 = pWStack_a8._holo_5__4.boxes;
			pSVar77 = pSVar97.klass;
			pSVar60 = pWVar67.display;
			uVar7._0_1_ = (pSVar77._2).rank;
			uVar7._1_1_ = (pSVar77._2).minimumAlignment;
			uVar57 = (ulong)uVar7;
			if (uVar57 != 0) {
				piVar92 = &((pSVar77._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar92 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<BoxCollider>_TypeInfo) {
						pVVar46 = &(pSVar77.vtable)._0_Equals + *piVar92;
						goto code_r0x02b3a630;
					}
					uVar57 = uVar57 - 1;
					piVar92 = piVar92 + 4;
				} while (uVar57 != 0);
			}
			pVVar46 = (VirtualInvokeData *) func_0x025e35b8(pSVar97, System_Collections_Generic_IReadOnlyCollection<BoxCollider>_TypeInfo,0);
		code_r0x02b3a630:
			uVar110 = (*pVVar46.methodPtr)(pSVar97,pVVar46.method);
			uStack_290 = (byte)uVar110;
			bStack_28f = SUB41((uint)uVar110 >> 8,0);
			uStack_28e = (undefined2)((uint)uVar110 >> 0x10);
			pIVar56 = func_0x02600b74(int_TypeInfo,&uStack_290);
			fVar142 = pWStack_a8._collapse_5__27 * 100.0;
			uStack_248 = SUB41(fVar142,0);
			bStack_247 = SUB41((uint)fVar142 >> 8,0);
			uStack_246 = (undefined2)((uint)fVar142 >> 0x10);
			pIVar62 = func_0x02600b74(float_TypeInfo,&uStack_248);
			pSVar60 = System_String.Format("{0,-10}: {1} fitted boxes fill {2:F0}% of its bounding box; ",pSVar60,pIVar56,pIVar62);
			pSVar41 = func_0x02600adc(object___TypeInfo,5);
			auStack_210._0_4_ = pWStack_a8._t0_5__16 * 100.0;
			pIVar56 = func_0x02600b74(float_TypeInfo,auStack_210);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[0] = pIVar56;
			func_0x026009b8(pSVar41.m_Items,pIVar56);
			fVar142 = pWStack_a8._turnedEmpty_5__33;
			uStack_220 = SUB41(fVar142,0);
			bStack_21f = SUB41((uint)fVar142 >> 8,0);
			uStack_21e = (undefined2)((uint)fVar142 >> 0x10);
			pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_220);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[1] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
			auStack_230._0_4_ = fVar112;
			pIVar56 = func_0x02600b74(float_TypeInfo,auStack_230);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[2] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
			iStack_24c = iVar34;
			pIVar56 = func_0x02600b74(int_TypeInfo,&iStack_24c);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[3] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 3,pIVar56);
			iStack_250 = iVar35;
			pIVar56 = func_0x02600b74(int_TypeInfo,&iStack_250);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[4] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 4,pIVar56);
			pSVar63 = System_String.Format("empty point under the barrel {0:F1} cm from any part: touch there turned it {1:F2}; slap through a part: {2:F0} deg/s; triggers only, outside loco/bullet masks ({3}/{4})",pSVar41);
			pSVar60 = System_String.Concat(pSVar60,pSVar63);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,pIVar62);
			Wardraft_CargoPlane_StationHologram.TestSpin(pWStack_a8._holo_5__4,0.0);
			pWStack_a8._worstWhat_5__28 = 0x0;
			func_0x026009b8(&pWStack_a8._worstWhat_5__28,0);
			iVar34 = pWStack_a8._f_5__23;
			(pWStack_a8._empty_5__32).z = 0.0;
			(pWStack_a8._empty_5__32).x = 0.0;
			(pWStack_a8._empty_5__32).y = 0.0;
			iVar34 = iVar34 + 1;
			pWStack_a8._f_5__23 = iVar34;
		code_r0x02b3a8c8:
			iVar35 = Wardraft_CargoPlane_AttachmentStation.get_GunCount(pWStack_a8._st_5__2);
			if (iVar34 < iVar35) {
				pSVar60 = Wardraft_CargoPlane_AttachmentStation.GunDataAt(pWStack_a8._st_5__2,pWStack_a8._f_5__23);
				pWStack_a8._worstWhat_5__28 = pSVar60;
				func_0x026009b8();
				pSVar60 = pWStack_a8._worstWhat_5__28;
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WVar33.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
				}
				Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar60,WVar33);
				Wardraft_CargoPlane_AttachmentStation.TestSelectGun(pWStack_a8._st_5__2,pWStack_a8._worstWhat_5__28);
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x21;
			}
			else {
				pUVar38 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0);
				if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_StationHologram.TestTips = pUVar38;
				func_0x026009b8(Wardraft_CargoPlane_StationHologram_TypeInfo.static_fields,pUVar38);
				Wardraft_CargoPlane_AttachmentStation.TestSelectGun(pWStack_a8._st_5__2,"MartenC5Data");
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				iVar34 = 0x2b;
			}
			goto code_r0x02b3e0cc;
		}
		goto LAB_02b3a4b8;
		code_r0x02b38038:
		bVar32 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<HoloPoke_Button>_MoveNext__);
		if (bVar32) {
			iVar34 = 0x96;
			if (*(char *)((long)&( ((long)SStack_130._current + 0x48)).klass + 4) != '\0') {
				iVar34 = 0;
			}
			if (iVar34 != 0x96) {
				if (iVar34 != 0) goto code_r0x02b39c5c;
				bVar28 = true;
			}
			goto code_r0x02b38038;
		}
		iVar34 = 0x98;
		code_r0x02b39c5c:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<HoloPoke_Button>_Dispose__);
		if ((iVar34 == 0x98) || (iVar34 == 0)) {
			if ((pWStack_a8._collapsing_5__24 & bVar29) == 0) {
		code_r0x02b3afbc:
				bVar28 = false;
			}
			else {
				if (pWStack_a8._seq_5__5._Phase_k__BackingField == 0) {
					bVar32 = Wardraft_CargoPlane_StationHologram.get_Visible(pWStack_a8._holo_5__4);
					if (bVar32) goto code_r0x02b3afbc;
					if (bVar28) {
						bVar28 = false;
					}
					else {
						bVar28 = Wardraft_CargoPlane_AttachmentStation.get_IdleHumOn(pWStack_a8._st_5__2);
						if (bVar28) goto code_r0x02b3afbc;
						pTVar70 = pWStack_a8._ui_5__3.openText;
						pSVar60 =  (*(pTVar70.klass.vtable)._65_get_text.methodPtr) (pTVar70,(pTVar70.klass.vtable)._65_get_text.method);
						bVar28 = System_String.op_Equality(pSVar60,"GUN ATTACHMENTS");
					}
				}
				else {
					bVar28 = false;
				}
			}
			pSVar41 = func_0x02600adc(object___TypeInfo,4);
			uStack_248 = pWStack_a8._collapsing_5__24;
			pIVar56 = func_0x02600b74(bool_TypeInfo,&uStack_248);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[0] = pIVar56;
			func_0x026009b8(pSVar41.m_Items,pIVar56);
			auStack_210[0] = bVar29;
			pIVar56 = func_0x02600b74(bool_TypeInfo,auStack_210);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[1] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 1,pIVar56);
			fVar112 = UnityEngine_Time.get_time();
			fVar112 = fVar112 - pWStack_a8._tc_5__25;
			uStack_290 = SUB41(fVar112,0);
			bStack_28f = SUB41((uint)fVar112 >> 8,0);
			uStack_28e = (undefined2)((uint)fVar112 >> 0x10);
			pIVar56 = func_0x02600b74(float_TypeInfo,&uStack_290);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[2] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 2,pIVar56);
			pTVar70 = pWStack_a8._ui_5__3.openText;
			pIVar56 =  (*(pTVar70.klass.vtable)._65_get_text.methodPtr) (pTVar70,(pTVar70.klass.vtable)._65_get_text.method);
			if ((pIVar56 != null) && (lVar59 = func_0x02600b70(pIVar56,(((pSVar41.obj).klass)._1).element_class), lVar59 == 0))
			{
				uVar65 = func_0x02600cac();
				FUN_02600b5c(uVar65,0);
			}
			pSVar41[3] = pIVar56;
			func_0x026009b8(pSVar41.m_Items + 3,pIVar56);
			pSVar60 = System_String.Format("CLOSE button: collapses at once ({0}), power-down sound {1}, idle in {2:F2} s, gun hidden, no live buttons, hum off, label back to \"{3}\"",pSVar41);
			Wardraft_Dev_StationV4SelfTest.Check(__this_06,bVar28,pSVar60,in_x3);
		code_r0x02b3b164:
			pIVar56 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar56,0.5);
			pWStack_a8.__2__current = pIVar56;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar56);
			iVar34 = 0x12;
			goto code_r0x02b3e0cc;
		}
		LAB_02b3a4b8:
		bVar28 = false;
		LAB_02b3e0d4:
		lVar59 = lStack_200;
		if (lStack_200 == 0) {
			return bVar28;
		}
		func_0x02292ec4(&ppWStack_1f8);
		FUN_025c48c0(lVar59);
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		return;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_StationV4SelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class StationV4SelfTest : MonoBehaviour // TypeDefIndex: 1495
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28
	private static float panelFull; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_StationV4SelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_StationV4SelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_StationV4SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_StationV4SelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_StationV4SelfTest_TypeInfo.static_fields;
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
	public static bool get_Running()
	{
		if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_StationV4SelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_StationV4SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_StationV4SelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_StationV4SelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_StationV4SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_StationV4SelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_StationV4SelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.r;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_StationV4SelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_StationV4SelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_StationV4SelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_StationV4SelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_StationV4SelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	[IteratorStateMachine(typeof(StationV4SelfTest.<SmoothClose>d__16))]
	private IEnumerator SmoothClose(AttachmentStation st, StationSequence seq, StationUi ui, StationHologram holo)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_StationV4SelfTest_<SmoothClose>d__16_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].monitor = this;
		func_0x026009b8(&__this_00[2].monitor,this);
		*(Wardraft_CargoPlane_AttachmentStation_o **)&__this_00[1].field_0x10 = st;
		func_0x026009b8(&__this_00[1].field_0x10,st);
		*(Wardraft_CargoPlane_StationSequence_o **)&__this_00[2].field_0x10 = seq;
		func_0x026009b8(&__this_00[2].field_0x10,seq);
		__this_00[2].klass = ui;
		func_0x026009b8(__this_00 + 2,ui);
		__this_00[1].monitor = holo;
		func_0x026009b8(&__this_00[1].monitor,holo);
		return __this_00;
	}

	private static float PanelFull(AttachmentStation st)
	{
		Il2CppType *handle;
		System_Type_o *pSVar1;
		long *plVar2;
		Wardraft_Dev_StationV4SelfTest_c *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		float fVar4;
		undefined1 auVar5 [16];

		if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_StationV4SelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		handle = Wardraft_CargoPlane_AttachmentStation_var;
		pWVar3 = Wardraft_Dev_StationV4SelfTest_TypeInfo;
		if (Wardraft_Dev_StationV4SelfTest.panelFull < 0.0) {
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Type_TypeInfo,method);
			}
			pSVar1 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (*(Il2CppClass **)(*plVar2 + 0x40) != (UnityEngine_Vector3_TypeInfo._1).element_class) {
				ThrowInvalidCastException();
			}
			auVar5 = func_0x02600b78();
			method = auVar5._8_8_;
			fVar4 = *(float *)(auVar5._0_8_ + 4);
			if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_01;
			}
			pWVar3 = Wardraft_Dev_StationV4SelfTest_TypeInfo;
			Wardraft_Dev_StationV4SelfTest.panelFull = fVar4;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar3,method);
			pWVar3 = Wardraft_Dev_StationV4SelfTest_TypeInfo;
		}
		return pWVar3.static_fields.panelFull;
	}

	[IteratorStateMachine(typeof(StationV4SelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_StationV4SelfTest_<Test>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static float Clearance(StationHologram holo, Vector3 w)
	{
		ushort uVar1;
		bool bVar2;
		VirtualInvokeData *pVVar3;
		long *plVar4;
		undefined8 *puVar5;
		UnityEngine_Object_o *x;
		System_Collections_Generic_List_BoxCollider__c *pSVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		System_Collections_Generic_List_BoxCollider__o *pSVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		undefined1 auVar16 [16];

		auVar16._8_8_ = method;
		auVar16._0_8_ = holo;
		if ((holo == null) || (pSVar10 = holo.boxes, pSVar10 == null)) {
			ThrowNullReferenceException(auVar16._0_8_,auVar16._8_8_);
		}
		pSVar6 = pSVar10.klass;
		uVar1._0_1_ = (pSVar6._2).rank;
		uVar1._1_1_ = (pSVar6._2).minimumAlignment;
		uVar8 = (ulong)uVar1;
		if (uVar8 != 0) {
			piVar9 = &((pSVar6._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BoxCollider>_TypeInfo) {
					pVVar3 = &(pSVar6.vtable)._0_Equals + *piVar9;
					goto LAB_02b2fd14;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pSVar10,System_Collections_Generic_IEnumerable<BoxCollider>_TypeInfo,0);
		LAB_02b2fd14:
		plVar4 = (long *)(*pVVar3.methodPtr)(pSVar10,pVVar3.method);
		fVar14 = 3.4028235e+38;
		do {
			lVar7 = *plVar4;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar9 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_02b2fdac;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(plVar4,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b2fdac:
			uVar8 = (*(code *)*puVar5)(plVar4,puVar5[1]);
			if ((uVar8 & 1) == 0) {
				if (plVar4 == (long *)0x0) {
					return fVar14;
				}
				lVar7 = *plVar4;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 == 0) goto LAB_02b2fef0;
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				break;
			}
			lVar7 = *plVar4;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_BoxCollider__c **)(piVar9 + -2) == System_Collections_Generic_IEnumerator<BoxCollider>_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_02b2fe08;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *) func_0x025e35b8(plVar4,System_Collections_Generic_IEnumerator<BoxCollider>_TypeInfo,0);
		LAB_02b2fe08:
			x = (*(code *)*puVar5)(plVar4,puVar5[1]);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				UVar15 = UnityEngine_Collider.ClosestPoint(x,w);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar11 = UVar15.x - w.x;
				fVar12 = UVar15.y - w.y;
				fVar13 = UVar15.z - w.z;
				fVar11 = SQRT(fVar13 * fVar13 + fVar11 * fVar11 + fVar12 * fVar12);
				if (fVar11 <= fVar14) {
					fVar14 = fVar11;
				}
			}
		} while( true );
		while( true ) {
			uVar8 = uVar8 - 1;
			piVar9 = piVar9 + 4;
			if (uVar8 == 0) break;
			if (*(System_IDisposable_c **)(piVar9 + -2) == System_IDisposable_TypeInfo) {
				puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
				goto LAB_02b2ff0c;
			}
		}
		LAB_02b2fef0:
		puVar5 = (undefined8 *)func_0x025e35b8(plVar4,System_IDisposable_TypeInfo,0);
		LAB_02b2ff0c:
		(*(code *)*puVar5)(plVar4,puVar5[1]);
		return fVar14;
	}

	private static Vector2[] Hull(List<Vector2> pts)
	{
		int iVar1;
		MethodInfo *pMVar2;
		System_Comparison_Vector2__o **ppSVar3;
		System_Collections_Generic_List_Vector2__o *this;
		long lVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		int iVar5;
		uint uVar6;
		UnityEngine_Vector2_array *pUVar7;
		System_Comparison_Vector2__o *__this_00;
		int iVar8;
		Wardraft_Dev_StationV4SelfTest___c_o *object;
		uint uVar9;
		UnityEngine_Vector2_o item;
		UnityEngine_Vector2_o UVar10;
		UnityEngine_Vector2_o UVar11;

		if ((Wardraft_Dev_StationV4SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_StationV4SelfTest_<>c_TypeInfo,method);
			method = extraout_x1_00;
		}
		__this_00 = Wardraft_Dev_StationV4SelfTest_<>c.__9__21_0;
		if (__this_00 == null) {
			if ((Wardraft_Dev_StationV4SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_StationV4SelfTest_<>c_TypeInfo,method);
			}
			object = Wardraft_Dev_StationV4SelfTest_<>c.__9;
			__this_00 = func_0x02600c80(System_Comparison<Vector2>_TypeInfo);
			System_Comparison<Vector2>.ctor(__this_00,object, (longlong)Method_Wardraft_Dev_StationV4SelfTest_<>c_<Hull>b__21_0__, 0x0);
			ppSVar3 = &Wardraft_Dev_StationV4SelfTest_<>c.__9__21_0;
			*ppSVar3 = __this_00;
			func_0x026009b8(ppSVar3,__this_00);
		}
		if (pts != null) {
			System_Collections_Generic_List<Vector2>.Sort(pts,__this_00, Method_System_Collections_Generic_List<Vector2>_Sort__);
			this =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
			System_Collections_Generic_List<Vector2>.ctor(this,Method_System_Collections_Generic_List<Vector2>__ctor__);
			if (this != null) {
				iVar8 = 0;
				do {
					iVar5 = pts._size;
					if (0 < iVar5) {
						iVar1 = this._size;
						uVar9 = 0;
						do {
							uVar6 = uVar9;
							if (iVar8 != 0) {
								uVar6 = iVar5 + ~uVar9;
							}
							item = System_Collections_Generic_List<Vector2>.get_Item(pts,uVar6,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
							uVar6 = this._size;
							while (iVar1 + 2 <= (int)uVar6) {
								UVar10 = System_Collections_Generic_List<Vector2>.get_Item(this,uVar6 - 2,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
								UVar11 = System_Collections_Generic_List<Vector2>.get_Item(this,this._size + -1,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
								if ((Wardraft_Dev_StationV4SelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								uVar6 = this._size;
								if (0.0 < (item.y - UVar10.y) * (UVar11.x - UVar10.x) - (item.x - UVar10.x) * (UVar11.y - UVar10.y)) break;
								System_Collections_Generic_List<Vector2>.RemoveAt(this,uVar6 - 1,  Method_System_Collections_Generic_List<Vector2>_RemoveAt__);
								uVar6 = this._size;
							}
							pMVar2 = Method_System_Collections_Generic_List<Vector2>_Add__;
							pUVar7 = this._items;
							this._version = this._version + 1;
							if (pUVar7 == null) goto LAB_02b3035c;
							if (uVar6 < (uint)pUVar7.Length) {
								this._size = uVar6 + 1;
								pUVar7[(int)uVar6] = item;
							}
							else {
								System_Collections_Generic_List<Vector2>.AddWithResize(this,item, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							iVar5 = pts._size;
							uVar9 = uVar9 + 1;
						} while ((int)uVar9 < iVar5);
					}
					System_Collections_Generic_List<Vector2>.RemoveAt(this,this._size + -1, Method_System_Collections_Generic_List<Vector2>_RemoveAt__);
					pMVar2 = Method_System_Collections_Generic_List<Vector2>_ToArray__;
					iVar8 = iVar8 + 1;
					if (iVar8 == 2) {
						iVar8 = this._size;
						if (iVar8 == 0) {
							lVar4 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<Vector2>_ToArray__ + 0x20) + 0xc0) + 0x10);
							if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
								lVar4 = func_0x025e34b4();
							}
							if (*(int *)(lVar4 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar4 = *(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x10);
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
							pUVar7 = func_0x02600adc(lVar4,iVar8);
							System_Array.Copy(this._items,0,pUVar7,0, this._size);
						}
						return pUVar7;
					}
				} while( true );
			}
		}
		LAB_02b3035c:
		ThrowNullReferenceException();
	}

	private static float Cross(Vector2 o, Vector2 a, Vector2 b)
	{
		return (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);
	}

	private static float Gap(Vector2[] a, Vector2[] b)
	{
		UnityEngine_Vector2_o *pUVar1;
		ulong uVar2;
		float *pfVar3;
		uint uVar4;
		int iVar5;
		long lVar6;
		float fVar7;
		undefined8 uVar8;
		ulong uVar9;
		uint uVar10;
		float fVar11;
		float fVar12;
		ulong uVar13;
		long lVar14;
		float *pfVar15;
		long lVar16;
		uint uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;

		lVar6 = func_0x02600adc(UnityEngine_Vector2_____TypeInfo,2);
		if (lVar6 == 0) {
		LAB_02b306b8:
			ThrowNullReferenceException();
		}
		if (*(int *)(lVar6 + 0x18) != 0) {
			*(undefined8 *)(lVar6 + 0x20) = a;
			func_0x026009b8((undefined8 *)(lVar6 + 0x20),a);
			if (1 < *(uint *)(lVar6 + 0x18)) {
				*(undefined8 *)(lVar6 + 0x28) = b;
				func_0x026009b8((undefined8 *)(lVar6 + 0x28),b);
				uVar8 = *(undefined8 *)(lVar6 + 0x18);
				if ((int)uVar8 < 1) {
					fVar7 = -3.4028235e+38;
				}
				else {
					uVar17 = 0;
					fVar7 = -3.4028235e+38;
					do {
						if ((uint)uVar8 <= uVar17) goto LAB_02b306b4;
						lVar16 = *(long *)(lVar6 + (long)(int)uVar17 * 8 + 0x20);
						if (lVar16 == 0) goto LAB_02b306b8;
						if (0 < (int)*(ulong *)(lVar16 + 0x18)) {
							uVar13 = *(ulong *)(lVar16 + 0x18) & 0xffffffff;
							uVar9 = 0;
							do {
								uVar2 = uVar9 + 1;
								iVar5 = 0;
								uVar10 = (uint)uVar13;
								if (uVar10 != 0) {
									iVar5 = (int)uVar2 / (int)uVar10;
								}
								uVar4 = (int)uVar2 - iVar5 * uVar10;
								if ((uVar10 <= uVar4) || (uVar13 <= uVar9)) goto LAB_02b306b4;
								pfVar15 = (float *)(lVar16 + 0x20 + (ulong)uVar4 * 8);
								pfVar3 = (float *)(lVar16 + 0x20 + uVar9 * 8);
								fVar20 = *pfVar15 - *pfVar3;
								fVar21 = pfVar15[1] - pfVar3[1];
								fVar22 = fVar20 * fVar20 + fVar21 * fVar21;
								if (1e-12 <= fVar22) {
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar22 = SQRT(fVar22);
									if (fVar22 <= 1e-05) {
										fVar21 = (UnityEngine_Vector2.zeroVector).x;
										fVar20 = (UnityEngine_Vector2.zeroVector).y;
									}
									else {
										fVar21 = -fVar21 / fVar22;
										fVar20 = fVar20 / fVar22;
									}
									if (a == null) goto LAB_02b306b8;
									uVar10 = (uint)a.Length;
									uVar9 = (ulong)uVar10;
									if ((long)(uVar9 << 0x20) < 1) {
										fVar22 = -3.4028235e+38;
										fVar11 = 3.4028235e+38;
									}
									else {
										lVar14 = (long)(int)uVar10;
										fVar11 = 3.4028235e+38;
										fVar22 = -3.4028235e+38;
										pfVar15 = &a[0].y;
										do {
											if (uVar9 == 0) goto LAB_02b306b4;
											pUVar1 = (pfVar15 + -1);
											fVar18 = *pfVar15;
											lVar14 = lVar14 + -1;
											pfVar15 = pfVar15 + 2;
											uVar9 = uVar9 - 1;
											fVar18 = fVar21 * pUVar1.x + fVar20 * fVar18;
											if (fVar18 <= fVar11) {
												fVar11 = fVar18;
											}
											if (fVar22 <= fVar18) {
												fVar22 = fVar18;
											}
										} while (lVar14 != 0);
									}
									if (b == null) goto LAB_02b306b8;
									uVar10 = (uint)b.Length;
									uVar9 = (ulong)uVar10;
									if ((long)(uVar9 << 0x20) < 1) {
										fVar18 = -3.4028235e+38;
										fVar12 = 3.4028235e+38;
									}
									else {
										lVar14 = (long)(int)uVar10;
										fVar12 = 3.4028235e+38;
										fVar18 = -3.4028235e+38;
										pfVar15 = &b[0].y;
										do {
											if (uVar9 == 0) goto LAB_02b306b4;
											pUVar1 = (pfVar15 + -1);
											fVar19 = *pfVar15;
											lVar14 = lVar14 + -1;
											pfVar15 = pfVar15 + 2;
											uVar9 = uVar9 - 1;
											fVar19 = fVar21 * pUVar1.x + fVar20 * fVar19;
											if (fVar19 <= fVar12) {
												fVar12 = fVar19;
											}
											if (fVar18 <= fVar19) {
												fVar18 = fVar19;
											}
										} while (lVar14 != 0);
									}
									fVar20 = fVar12 - fVar22;
									if (fVar12 - fVar22 <= fVar11 - fVar18) {
										fVar20 = fVar11 - fVar18;
									}
									if (fVar7 <= fVar20) {
										fVar7 = fVar20;
									}
								}
								uVar13 = (ulong)*(uint *)(lVar16 + 0x18);
								uVar9 = uVar2;
							} while ((long)uVar2 < (long)(int)*(uint *)(lVar16 + 0x18));
						}
						uVar17 = uVar17 + 1;
						uVar8 = *(undefined8 *)(lVar6 + 0x18);
					} while ((int)uVar17 < (int)uVar8);
				}
				return fVar7;
			}
		}
		LAB_02b306b4:
		ThrowIndexOutOfRangeException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Dev_StationV4SelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_StationV4SelfTest_TypeInfo.static_fields,"");
		Wardraft_Dev_StationV4SelfTest.panelFull = -1.0;
		return;
	}

	[CompilerGenerated]
	internal static Vector2 <Test>g__P|19_1(Vector3 w, ref StationV4SelfTest.<>c__DisplayClass19_1 )
	{
		float fVar1;

		fVar1 = (param_3 - param_4[2]) * param_4[5] + (param_1 - *param_4) * param_4[3] + (param_2 - param_4[1]) * param_4[4];
		if (fVar1 <= 0.001) {
			fVar1 = 0.001;
		}
		return ((param_3 - param_4[2]) * param_4[8] + (param_1 - *param_4) * param_4[6] + (param_2 - param_4[1]) * param_4[7]) / fVar1;
	}
}

