// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class SelfTestSuite.<Run>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1455
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SelfTestSuite <>4__this; // 0x20
	private StringBuilder <sb>5__2; // 0x28
	private StringBuilder <full>5__3; // 0x30
	private float <envStart>5__4; // 0x38
	private int <ti>5__5; // 0x3C
	private string <name>5__6; // 0x40
	private float <limit>5__7; // 0x48
	private Type <type>5__8; // 0x50
	private Component <comp>5__9; // 0x58
	private MethodInfo <run>5__10; // 0x60
	private float <start>5__11; // 0x68
	private Exception <thrown>5__12; // 0x70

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
		bool bVar1;
		bool bVar2;
		int iVar3;
		System_String_o *pSVar4;
		System_Reflection_MethodInfo_o *pSVar5;
		System_Object_array *args;
		long lVar6;
		System_Exception_o *pSVar7;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		undefined8 uVar10;
		System_String_o *pSVar11;
		System_Type_o *pSVar12;
		UnityEngine_GameObject_o *pUVar13;
		UnityEngine_Component_o *pUVar14;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		uint uVar15;
		System_String_o **ppSVar16;
		ulong uVar17;
		System_Single_array *pSVar18;
		System_String_array *pSVar19;
		Wardraft_Dev_SelfTestSuite_o *__this_00;
		UnityEngine_Object_o *obj;
		System_Reflection_MethodInfo_o **ppSVar20;
		System_Type_o **ppSVar21;
		System_Text_StringBuilder_o *pSVar22;
		uint uVar23;
		System_String_o *arg0;
		ulong uVar24;
		float fVar25;
		ulonglong uStack_80;
		System_Nullable_int__o SStack_78;
		System_Nullable_int__o SStack_70;
		System_String_o *pSStack_68;

		SStack_70.hasValue = false;
		SStack_70._1_3_ = 0;
		SStack_70.value = 0;
		pSStack_68 = 0x0;
		SStack_78.hasValue = false;
		SStack_78._1_3_ = 0;
		SStack_78.value = 0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SelfTestSuite_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SelfTestSuite_TypeInfo,method);
				method = extraout_x1_04;
			}
			Wardraft_Dev_SelfTestSuite._Running_k__BackingField = true;
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_DateTime_TypeInfo,method);
			}
			uStack_80 = (ulonglong)System_DateTime.get_Now();
			pIVar8 = func_0x02600b74(System_DateTime_TypeInfo,&uStack_80);
			if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_TestEnvironment_TypeInfo);
			}
			if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = System_String.IsNullOrEmpty(Wardraft_Dev_TestEnvironment. _Requested_k__BackingField);
			pSVar11 = "=== Self-test suite {0:yyyy-MM-dd HH:mm} (environment: {1}) ===\n";
			if (bVar2) {
				ppSVar16 = &"as started";
			}
			else {
				if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar16 = &Wardraft_Dev_TestEnvironment._Requested_k__BackingField;
			}
			in_x3 = 0x0;
			pSVar11 = System_String.Format(pSVar11,pIVar8,  ((Wardraft_Dev_TestEnvironment_StaticFields *)ppSVar16). _Requested_k__BackingField);
			pSVar22 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar22,pSVar11);
			this._sb_5__2 = pSVar22;
			func_0x026009b8(&this._sb_5__2,pSVar22);
			pSVar22 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar22);
			this._full_5__3 = pSVar22;
			func_0x026009b8(&this._full_5__3,pSVar22);
			fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
			this._envStart_5__4 = fVar25;
			pSStack_68 = "";
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			if (this._type_5__8 != null) {
				pSVar5 = System_Type.GetMethod(this._type_5__8,"Run",0x14);
				if (pSVar5 == null) {
					if (this._type_5__8 == null) goto code_r0x02b0df5c;
					pSVar5 = System_Type.GetMethod(this._type_5__8,"RunTest",0x14);
				}
				ppSVar20 = &this._run_5__10;
				*ppSVar20 = pSVar5;
				func_0x026009b8(ppSVar20);
				fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
				this._thrown_5__12 = 0x0;
				this._start_5__11 = fVar25;
				func_0x026009b8(&this._thrown_5__12,0);
				if (*ppSVar20 != null) {
					System_Reflection_MethodBase.Invoke(*ppSVar20,this._comp_5__9, 0x0);
				}
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar3 = 3;
		code_r0x02b0df34:
				this.__1__state = iVar3;
				return true;
			}
			goto code_r0x02b0df5c;
		default:
			this.__1__state = -1;
			if (this._thrown_5__12 == null) {
				pSVar12 = this._type_5__8;
				pUVar14 = this._comp_5__9;
				if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_SelfTestSuite_TypeInfo,method);
				}
				bVar2 = Wardraft_Dev_SelfTestSuite.IsRunning(pSVar12,pUVar14,in_x2);
				if ((bVar2) && (fVar25 = UnityEngine_Time.get_realtimeSinceStartup(), fVar25 - this._start_5__11 < this._limit_5__7)) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar3 = 4;
					goto code_r0x02b0df34;
				}
			}
			pSVar12 = this._type_5__8;
			pUVar14 = this._comp_5__9;
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Dev_SelfTestSuite.IsRunning(pSVar12,pUVar14,in_x2);
			pSVar11 =  Wardraft_Dev_SelfTestSuite.Read<object>(this._type_5__8,this._comp_5__9,"LastReport", Method_Wardraft_Dev_SelfTestSuite_Read<string>__);
			if (pSVar11 == null) {
				pSVar12 = this._type_5__8;
				pUVar14 = this._comp_5__9;
				if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 =  Wardraft_Dev_SelfTestSuite.Read<object>(pSVar12,pUVar14,"Result", Method_Wardraft_Dev_SelfTestSuite_Read<string>__);
				pSVar11 = "";
				if (pSVar4 != null) {
					pSVar11 = pSVar4;
				}
			}
			pSVar12 = this._type_5__8;
			pUVar14 = this._comp_5__9;
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_70 = Wardraft_Dev_SelfTestSuite.Read<Nullable<int>>(pSVar12,pUVar14,"Failures",  Method_Wardraft_Dev_SelfTestSuite_Read<Nullable<int>>__);
			if (((ulong)SStack_70 & 0xff) == 0) {
				if (pSVar11 == null) goto code_r0x02b0df5c;
				bVar1 = System_String.Contains(pSVar11,"FAIL");
				if (bVar1) {
					method_00 = extraout_x1_00;
					if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_01;
					}
					iVar3 = Wardraft_Dev_SelfTestSuite.CountFails(pSVar11,method_00);
				}
				else {
					iVar3 = 0;
				}
				System_Nullable<int>.ctor(&SStack_70,iVar3,Method_System_Nullable<int>__ctor__);
			}
			if (bVar2) {
				SStack_78 = SStack_70;
				iVar3 = SStack_70.value;
				if (((ulong)SStack_70 & 0xff) == 0) {
					iVar3 = 1;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar3 = System_Math.Max(1,iVar3);
				System_Nullable<int>.ctor(&SStack_70,iVar3,Method_System_Nullable<int>__ctor__);
			}
			if (this._thrown_5__12 != null) {
				SStack_78 = SStack_70;
				iVar3 = SStack_70.value;
				if (((ulong)SStack_70 & 0xff) == 0) {
					iVar3 = 1;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar3 = System_Math.Max(1,iVar3);
				System_Nullable<int>.ctor(&SStack_70,iVar3,Method_System_Nullable<int>__ctor__);
				pSVar19 = func_0x02600adc(string___TypeInfo,5);
				if (pSVar19 == null) goto code_r0x02b0df5c;
				if ((int)pSVar19.Length == 0) {
		code_r0x02b0df60:
					ThrowIndexOutOfRangeException();
				}
				pSVar19[0] = pSVar11;
				func_0x026009b8(pSVar19.m_Items,pSVar11);
				if ((uint)pSVar19.Length < 2) goto code_r0x02b0df60;
				pSVar19[1] = "\n  FAIL  threw ";
				func_0x026009b8();
				if ((this._thrown_5__12 == null) || (pSVar12 = System_Exception.GetType(this._thrown_5__12), pSVar12 == null)) goto code_r0x02b0df5c;
				pSVar11 =  (*(pSVar12.klass.vtable)._7_unknown.methodPtr) (pSVar12,(pSVar12.klass.vtable)._7_unknown.method);
				if ((uint)pSVar19.Length < 3) goto code_r0x02b0df60;
				pSVar19[2] = pSVar11;
				func_0x026009b8(pSVar19.m_Items + 2,pSVar11);
				if ((uint)pSVar19.Length < 4) goto code_r0x02b0df60;
				pSVar19[3] = ": ";
				func_0x026009b8();
				pSVar7 = this._thrown_5__12;
				if (pSVar7 == null) goto code_r0x02b0df5c;
				pSVar11 =  (*(pSVar7.klass.vtable)._5_get_Message.methodPtr) (pSVar7,(pSVar7.klass.vtable)._5_get_Message.method);
				if ((uint)pSVar19.Length < 5) goto code_r0x02b0df60;
				pSVar19[4] = pSVar11;
				func_0x026009b8();
				pSVar11 = System_String.Concat(pSVar19);
			}
			bVar1 = System_Reflection_MethodInfo.op_Equality(this._run_5__10,null);
			if (bVar1) {
				SStack_78 = SStack_70;
				iVar3 = SStack_70.value;
				if (((ulong)SStack_70 & 0xff) == 0) {
					iVar3 = 1;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar3 = System_Math.Max(1,iVar3);
				System_Nullable<int>.ctor(&SStack_70,iVar3,Method_System_Nullable<int>__ctor__);
				pSVar11 = System_String.Concat(pSVar11,"\n  FAIL  no Run / RunTest method");
			}
			bVar1 = System_String.IsNullOrEmpty(pSVar11);
			if (((bVar1) && (SStack_78 = SStack_70, (ulong)SStack_70 >> 0x20 == 0)) && (((ulong)SStack_70 & 0xff) != 0)) {
				pSVar11 = System_String.Concat(this._name_5__6,": (no report)");
			}
			pSVar4 = "{0}: {1} ({2:F0} s)";
			pSVar22 = this._sb_5__2;
			arg0 = this._name_5__6;
			if (bVar2) {
				uStack_80 = CONCAT44(uStack_80._4_4_,this._limit_5__7);
				pIVar8 = func_0x02600b74(float_TypeInfo,&uStack_80);
				pSVar9 = System_String.Format("TIMEOUT FAILED (limit {0:F0} s)",pIVar8);
			}
			else {
				SStack_78 = SStack_70;
				if (((ulong)SStack_70 >> 0x20 != 0) || (pSVar9 = "PASSED", ((ulong)SStack_70 & 0xff) == 0)) {
					pSVar9 = FUN_038531d8(&SStack_78,Method_System_Nullable<int>_ToString__);
					pSVar9 = System_String.Concat(pSVar9," FAILED");
				}
			}
			fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
			uStack_80 = CONCAT44(uStack_80._4_4_,fVar25 - this._start_5__11);
			pIVar8 = func_0x02600b74(float_TypeInfo,&uStack_80);
			pSVar4 = System_String.Format(pSVar4,arg0,pSVar9,pIVar8);
			if (pSVar22 != null) {
				System_Text_StringBuilder.AppendLine(pSVar22,pSVar4);
				if (this._full_5__3 != null) {
					System_Text_StringBuilder.AppendLine(this._full_5__3,pSVar11);
					SStack_78 = SStack_70;
					if (((ulong)SStack_70 >> 0x20 != 0) || (((ulong)SStack_70 & 0xff) == 0)) {
						if ((pSVar11 == null) || (pSVar19 = System_String.Split(pSVar11,10,0), pSVar19 == null)) goto code_r0x02b0df5c;
						uVar15 = (uint)pSVar19.Length;
						if (0 < (int)uVar15) {
							uVar23 = 0;
							do {
								if (uVar15 <= uVar23) goto code_r0x02b0df60;
								pSVar11 = pSVar19[(int)uVar23];
								if (pSVar11 == null) goto code_r0x02b0df5c;
								bVar2 = System_String.Contains(pSVar11,"FAIL");
								if (bVar2) {
									pSVar22 = this._sb_5__2;
									pSVar11 = System_String.Trim(pSVar11);
									pSVar11 = System_String.Concat("    ",pSVar11);
									if (pSVar22 == null) goto code_r0x02b0df5c;
									System_Text_StringBuilder.AppendLine(pSVar22,pSVar11);
								}
								uVar15 = (uint)pSVar19.Length;
								uVar23 = uVar23 + 1;
							} while ((int)uVar23 < (int)uVar15);
						}
					}
					obj = this._comp_5__9;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(obj);
					pIVar8 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar8,1.0);
					this.__2__current = pIVar8;
					func_0x026009b8(&this.__2__current,pIVar8);
					iVar3 = 5;
					goto code_r0x02b0df34;
				}
			}
			goto code_r0x02b0df5c;
		case 5:
			this.__1__state = -1;
			this._name_5__6 = 0x0;
			func_0x026009b8(&this._name_5__6,0);
			this._type_5__8 = 0x0;
			func_0x026009b8(&this._type_5__8,0);
			this._comp_5__9 = 0x0;
			func_0x026009b8(&this._comp_5__9,0);
			this._run_5__10 = 0x0;
			func_0x026009b8(&this._run_5__10,0);
			this._thrown_5__12 = 0x0;
			func_0x026009b8(&this._thrown_5__12,0);
			goto code_r0x02b0debc;
		}
		if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Dev_TestEnvironment.Ready(&pSStack_68);
		if (!bVar2) {
			fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
			if (__this_00 == null) goto code_r0x02b0df5c;
			if (fVar25 - this._envStart_5__4 < __this_00.EnvironmentWaitSeconds) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
		if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Dev_TestEnvironment.Ready(&pSStack_68);
		if (bVar2) {
			pSVar22 = this._sb_5__2;
			fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
			uStack_80 = CONCAT44(uStack_80._4_4_,fVar25 - this._envStart_5__4);
			pIVar8 = func_0x02600b74(float_TypeInfo,&uStack_80);
			pSVar11 = System_String.Format("(environment ready after {0:F0} s)",pIVar8);
			if (pSVar22 != null) {
				System_Text_StringBuilder.AppendLine(pSVar22,pSVar11);
				uVar15 = 0;
				this._ti_5__5 = 0;
				do {
					if ((__this_00 == null) || (pSVar19 = __this_00.tests, pSVar19 == null)) break;
					uVar23 = (uint)pSVar19.Length;
					if ((int)uVar23 <= (int)uVar15) goto code_r0x02b0dee0;
					if (uVar23 <= uVar15) goto code_r0x02b0df60;
					ppSVar16 = &this._name_5__6;
					*ppSVar16 = pSVar19[(int)uVar15];
					func_0x026009b8(ppSVar16);
					pSVar18 = __this_00.timeouts;
					if (pSVar18 == null) {
		code_r0x02b0ddf4:
						fVar25 = __this_00.TimeoutSeconds;
					}
					else {
						uVar23 = this._ti_5__5;
						uVar15 = (uint)pSVar18.Length;
						if ((int)uVar15 <= (int)uVar23) goto code_r0x02b0ddf4;
						if (uVar15 <= uVar23) goto code_r0x02b0df60;
						fVar25 = pSVar18[(int)uVar23];
						if (fVar25 <= 0.0) goto code_r0x02b0ddf4;
					}
					if (this == null) break;
					this._limit_5__7 = fVar25;
					in_x3 = 0x0;
					pSVar11 = System_String.Concat("Wardraft.Dev.",*ppSVar16,", Assembly-CSharp");
					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(System_Type_TypeInfo);
					}
					pSVar12 =  func_0x02600e64(pSVar11,Method_System_Type_GetType__, Method_Wardraft_Dev_SelfTestSuite_<Run>d__14_MoveNext__);
					ppSVar21 = &this._type_5__8;
					*ppSVar21 = pSVar12;
					func_0x026009b8(ppSVar21,pSVar12);
					bVar2 = System_Type.op_Equality(*ppSVar21,null);
					if (!bVar2) {
						pUVar13 = UnityEngine_Component.get_gameObject(__this_00);
						if (pUVar13 != null) {
							pUVar14 = FUN_054637c4(pUVar13,this._type_5__8,0);
							this._comp_5__9 = pUVar14;
							func_0x026009b8();
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar3 = 2;
							goto code_r0x02b0df34;
						}
						break;
					}
					pSVar22 = this._sb_5__2;
					pSVar11 = System_String.Concat(this._name_5__6,": NOT FOUND FAILED");
					if (pSVar22 == null) break;
					System_Text_StringBuilder.AppendLine(pSVar22,pSVar11);
		code_r0x02b0debc:
					uVar15 = this._ti_5__5 + 1;
					this._ti_5__5 = uVar15;
				} while( true );
			}
		}
		else if ((__this_00 != null) && (pSVar19 = __this_00.tests, pSVar19 != null)) {
			if (0 < (int)pSVar19.Length) {
				uVar24 = 0;
				uVar17 = pSVar19.Length & 0xffffffff;
				do {
					if (uVar17 <= uVar24) goto code_r0x02b0df60;
					pSVar11 = pSVar19[uVar24];
					pSVar22 = this._sb_5__2;
					args = func_0x02600adc(object___TypeInfo,4);
					if (args == null) goto code_r0x02b0df5c;
					if ((pSVar11 != null) && (lVar6 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		code_r0x02b0dcf8:
						uVar10 = func_0x02600cac();
						FUN_02600b5c(uVar10,0);
					}
					if ((int)args.Length == 0) goto code_r0x02b0df60;
					args[0] = pSVar11;
					func_0x026009b8(args.m_Items,pSVar11);
					if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_TestEnvironment_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar11 = Wardraft_Dev_TestEnvironment._Requested_k__BackingField;
					if ((pSVar11 != null) && (lVar6 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x02b0dcf8;
					if ((uint)args.Length < 2) goto code_r0x02b0df60;
					args[1] = pSVar11;
					func_0x026009b8(args.m_Items + 1,pSVar11);
					pSVar11 = pSStack_68;
					if ((pSStack_68 != null) && (lVar6 = func_0x02600b70(pSStack_68,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x02b0dcf8;
					if ((uint)args.Length < 3) goto code_r0x02b0df60;
					args[2] = pSVar11;
					func_0x026009b8(args.m_Items + 2,pSVar11);
					uStack_80 = CONCAT44(uStack_80._4_4_,__this_00.EnvironmentWaitSeconds);
					pIVar8 = func_0x02600b74(float_TypeInfo,&uStack_80);
					if ((pIVar8 != null) && (lVar6 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x02b0dcf8;
					if ((uint)args.Length < 4) goto code_r0x02b0df60;
					args[3] = pIVar8;
					func_0x026009b8(args.m_Items + 3,pIVar8);
					pSVar11 = System_String.Format("{0}: ENVIRONMENT FAILED ({1}: {2} after {3:F0} s)",args);
					if (pSVar22 == null) goto code_r0x02b0df5c;
					System_Text_StringBuilder.AppendLine(pSVar22,pSVar11);
					uVar15 = (uint)pSVar19.Length;
					uVar17 = (ulong)uVar15;
					uVar24 = uVar24 + 1;
				} while ((long)uVar24 < (long)(int)uVar15);
			}
		code_r0x02b0dee0:
			Wardraft_Dev_SelfTestSuite.Finish(__this_00,this._sb_5__2,this._full_5__3,in_x3);
			return false;
		}
		code_r0x02b0df5c:
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SelfTestSuite_<Run>d__14_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class SelfTestSuite : MonoBehaviour // TypeDefIndex: 1456
{
	// Fields
	public string[] tests; // 0x20
	public float[] timeouts; // 0x28
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <Summary>k__BackingField; // 0x8
	public float TimeoutSeconds; // 0x30
	public float EnvironmentWaitSeconds; // 0x34
	public string outFile; // 0x38

	// Properties
	public static bool Running { get; set; }
	public static string Summary { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SelfTestSuite._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SelfTestSuite_TypeInfo,method);
		}
		Wardraft_Dev_SelfTestSuite._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_Summary()
	{
		if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SelfTestSuite._Summary_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Summary(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SelfTestSuite_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_SelfTestSuite._Summary_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[ContextMenu("Run Suite")]
	public void RunSuite()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_SelfTestSuite._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_SelfTestSuite.Run(this,method);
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

	[IteratorStateMachine(typeof(SelfTestSuite.<Run>d__14))]
	private IEnumerator Run()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SelfTestSuite_<Run>d__14_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish(StringBuilder sb, StringBuilder full)
	{
		System_String_o *pSVar1;
		System_String_o **ppSVar2;
		System_String_o *pSVar3;
		System_String_o *str2;
		System_String_o *pSVar4;

		if (sb != null) {
			pSVar1 =  (*(sb.klass.vtable)._3_ToString.methodPtr)(sb,(sb.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SelfTestSuite_TypeInfo);
			}
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar2 = &Wardraft_Dev_SelfTestSuite._Summary_k__BackingField;
			*ppSVar2 = pSVar1;
			func_0x026009b8(ppSVar2,pSVar1);
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = "\n";
			pSVar4 = Wardraft_Dev_SelfTestSuite._Summary_k__BackingField;
			if (full == null) {
				pSVar3 = 0x0;
			}
			else {
				pSVar3 =  (*(full.klass.vtable)._3_ToString.methodPtr) (full,(full.klass.vtable)._3_ToString.method);
			}
			pSVar1 = System_String.Concat(pSVar4,pSVar1,pSVar3);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar1);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = UnityEngine_Application.get_dataPath();
			pSVar4 = System_String.Concat("../Logs/",this.outFile);
			if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = System_IO_Path.Combine(pSVar1,pSVar4);
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = "\n";
			pSVar3 = Wardraft_Dev_SelfTestSuite._Summary_k__BackingField;
			if (full == null) {
				str2 = 0x0;
			}
			else {
				str2 =  (*(full.klass.vtable)._3_ToString.methodPtr) (full,(full.klass.vtable)._3_ToString.method);
			}
			pSVar4 = System_String.Concat(pSVar3,pSVar4,str2);
			System_IO_File.WriteAllText(pSVar1,pSVar4);
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfTestSuite._Running_k__BackingField = false;
			return;
		}
		ThrowNullReferenceException();
	}

	private static int CountFails(string s)
	{
		uint uVar1;
		bool bVar2;
		System_String_array *pSVar3;
		int iVar4;
		uint uVar5;

		if ((s != null) && (pSVar3 = System_String.Split(s,10,0), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if ((int)uVar1 < 1) {
				iVar4 = 0;
			}
			else {
				uVar5 = 0;
				iVar4 = 0;
				do {
					if (pSVar3[(int)uVar5] == null) goto LAB_02b0cc94;
					bVar2 = System_String.Contains(pSVar3[(int)uVar5],"FAIL");
					uVar1 = (uint)pSVar3.Length;
					uVar5 = uVar5 + 1;
					iVar4 = iVar4 + (uint)bVar2;
				} while ((int)uVar5 < (int)uVar1);
			}
			return iVar4;
		}
		LAB_02b0cc94:
		ThrowNullReferenceException();
	}

	private static bool IsRunning(Type t, Component c)
	{
		System_Nullable_bool__o SVar1;

		if ((Wardraft_Dev_SelfTestSuite_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SVar1 = Wardraft_Dev_SelfTestSuite.Read<Nullable<bool>>(t,c,"Running", Method_Wardraft_Dev_SelfTestSuite_Read<Nullable<bool>>__);
		return (ushort)SVar1 >> 8 != 0;
	}

	private static T Read<T>(Type t, Component c, string prop)
	{
		// compiled for SelfTestSuite.Read<Nullable<bool>>
		UnityEngine_Component_o *obj;
		bool bVar1;
		System_Nullable_bool__o SVar2;
		System_Reflection_PropertyInfo_o *left;
		System_Reflection_MethodInfo_o *this;
		Il2CppObject *pIVar4;
		System_Type_o *pSVar5;
		System_Type_o *pSVar6;
		undefined4 *puVar7;
		undefined1 *puVar8;
		long lVar9;
		System_RuntimeTypeHandle_o SVar10;
		System_Nullable_bool__o aSStack_80 [8];
		System_Nullable_bool__o aSStack_70 [8];
		System_Nullable_bool__o aSStack_60 [8];
		undefined1 auStack_38 [4];
		undefined4 uStack_34;
		System_Nullable_bool__o SVar3;

		if (*(long *)(method + 0x38) == 0) {
			func_0x02600a0c(&bool_TypeInfo);
			func_0x02600a0c(&int_TypeInfo);
			func_0x02600a0c(&System_Nullable<bool>_var);
			func_0x02600a0c(&System_Nullable<int>_var);
			func_0x02600a0c(&System_Type_TypeInfo);
			if (*(long *)(method + 0x38) == 0) {
				func_0x025e3510(method);
			}
		}
		if (t == null) {
		LAB_0327b700:
			ThrowNullReferenceException();
		}
		left = System_Type.GetProperty(t,prop,0x1c);
		bVar1 = System_Reflection_PropertyInfo.op_Equality(left,null);
		if (!bVar1) {
			if ((left == null) || (this = System_Reflection_PropertyInfo.GetGetMethod(left), this == null)) goto LAB_0327b700;
			bVar1 = System_Reflection_MethodBase.get_IsStatic(this);
			obj = 0x0;
			if (!bVar1) {
				obj = c;
			}
			pIVar4 = System_Reflection_PropertyInfo.GetValue(left,obj);
			if (pIVar4 != null) {
				SVar10.value = *(longlong *)(*(long *)(method + 0x38) + 8);
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = System_Type.GetTypeFromHandle(SVar10);
				pSVar6 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)System_Nullable<int>_var);
				bVar1 = System_Type.op_Equality(pSVar5,pSVar6);
				if ((bVar1) && (pIVar4.klass == int_TypeInfo)) {
					puVar7 = (undefined4 *)func_0x02600b78(pIVar4);
					uStack_34 = *puVar7;
					pIVar4 = func_0x02600b74(int_TypeInfo,&uStack_34);
					lVar9 = **(long **)(method + 0x38);
					if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
						lVar9 = func_0x025e34b4(lVar9);
					}
					if ((pIVar4 == null) || (pIVar4.klass == *(Il2CppClass **)(lVar9 + 0x40))) {
						func_0x02600b7c(pIVar4,lVar9,aSStack_60);
						return aSStack_60[0];
					}
				}
				else {
					SVar10.value = *(longlong *)(*(long *)(method + 0x38) + 8);
					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 = System_Type.GetTypeFromHandle(SVar10);
					pSVar6 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)System_Nullable<bool>_var);
					bVar1 = System_Type.op_Equality(pSVar5,pSVar6);
					if ((bVar1) && (pIVar4.klass == bool_TypeInfo)) {
						puVar8 = (undefined1 *)func_0x02600b78(pIVar4);
						auStack_38[0] = *puVar8;
						pIVar4 = func_0x02600b74(bool_TypeInfo,auStack_38);
						lVar9 = **(long **)(method + 0x38);
						if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
							lVar9 = func_0x025e34b4(lVar9);
						}
						if ((pIVar4 == null) || (pIVar4.klass == *(Il2CppClass **)(lVar9 + 0x40)))
						{
							func_0x02600b7c(pIVar4,lVar9,aSStack_70);
							return aSStack_70[0];
						}
					}
					else {
						lVar9 = **(long **)(method + 0x38);
						if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
							lVar9 = func_0x025e34b4(lVar9);
						}
						lVar9 = func_0x02600b70(pIVar4,lVar9);
						if (lVar9 == 0) {
							SVar3.hasValue = false;
							SVar3.value = false;
							return SVar3;
						}
						lVar9 = **(long **)(method + 0x38);
						if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
							lVar9 = func_0x025e34b4(lVar9);
						}
						if (pIVar4.klass == *(Il2CppClass **)(lVar9 + 0x40)) {
							func_0x02600b7c(pIVar4,lVar9,aSStack_80);
							return aSStack_80[0];
						}
					}
				}
				ThrowInvalidCastException(pIVar4);
			}
		}
		SVar2.hasValue = false;
		SVar2.value = false;
		return SVar2;
	}

	public void .ctor()
	{
		System_String_array *pSVar1;

		pSVar1 = func_0x02600adc(string___TypeInfo,1);
		if (pSVar1 != null) {
			if ((int)pSVar1.Length != 0) {
				pSVar1[0] = "HolsterSelfTest";
				func_0x026009b8();
				this.tests = pSVar1;
				func_0x026009b8(&this.tests,pSVar1);
				this.TimeoutSeconds = 600.0;
				this.EnvironmentWaitSeconds = 150.0;
				this.outFile = "selftests.txt";
				func_0x026009b8();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Dev_SelfTestSuite._Summary_k__BackingField;
		*ppSVar4 = "";
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

