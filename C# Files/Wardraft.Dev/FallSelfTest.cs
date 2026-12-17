// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class FallSelfTest.<>c // TypeDefIndex: 917
{
	// Fields
	public static readonly FallSelfTest.<>c <>9; // 0x0
	public static Func<LocalHandInput, bool> <>9__16_0; // 0x8
	public static Func<HandGrabber, bool> <>9__17_0; // 0x10
	public static Func<HandGrabber, Nullable<HandGrabber.SimulatedInput>> <>9__17_1; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_FallSelfTest___c_o *this;
		Wardraft_Dev_FallSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_FallSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_FallSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_FallSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Index>b__16_0(LocalHandInput x)
	{
		bool bVar1;
		byte bVar2;
		Wardraft_Player_PlayerModelRig_o *pWVar3;

		if (x != null) {
			bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(x);
			if (bVar1) {
				pWVar3 = x.rig;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(pWVar3,0);
				return (bool)(~bVar2 & 1);
			}
			return false;
		}
		ThrowNullReferenceException(this);
	}

	internal bool <Finger>b__17_0(HandGrabber h)
	{
		bool bVar1;
		undefined1 uVar2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(h,null);
		if (bVar1) {
			if (h != null) {
				if (pcRam0000000005e1ad20 == (code *)0x0) {
					pcRam0000000005e1ad20 = (code *)func_0x026009d0(&UNK_011614c8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				uVar2 = (*pcRam0000000005e1ad20)(h);
				return (bool)uVar2;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	internal Nullable<HandGrabber.SimulatedInput> <Finger>b__17_1(HandGrabber h)
	{
		float fVar1;
		bool bVar2;
		bool bVar3;
		undefined2 uVar4;
		bool bVar5;
		undefined3 uVar6;
		float fVar7;

		if (h != null) {
			fVar1 = (h._Simulated_k__BackingField).value.trigger;
			bVar2 = (h._Simulated_k__BackingField).value.primary;
			bVar3 = (h._Simulated_k__BackingField).value.secondary;
			uVar4 = *(undefined2 *)&(h._Simulated_k__BackingField).value.field_0xa;
			bVar5 = (h._Simulated_k__BackingField).hasValue;
			uVar6 = *(undefined3 *)&(h._Simulated_k__BackingField).field_0x1;
			fVar7 = (h._Simulated_k__BackingField).value.grip;
			(__return_storage_ptr__.value).stick = (h._Simulated_k__BackingField).value.stick;
			(__return_storage_ptr__.value).trigger = fVar1;
			(__return_storage_ptr__.value).primary = bVar2;
			(__return_storage_ptr__.value).secondary = bVar3;
			*(undefined2 *)&(__return_storage_ptr__.value).field_0xa = uVar4;
			__return_storage_ptr__.hasValue = bVar5;
			*(undefined3 *)&__return_storage_ptr__.field_0x1 = uVar6;
			(__return_storage_ptr__.value).grip = fVar7;
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FallSelfTest.<Finger>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 918
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FallSelfTest <>4__this; // 0x20
	public string tag; // 0x28
	private List<HandGrabber> <hands>5__2; // 0x30
	private List<Nullable<HandGrabber.SimulatedInput>> <keep>5__3; // 0x38
	private float <onL>5__4; // 0x40
	private float <onR>5__5; // 0x44
	private int <f>5__6; // 0x48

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
		System_Func_HandGrabber__bool__o **ppSVar2;
		System_Collections_Generic_IEnumerable_TSource__o *source;
		System_Func_HandGrabber__Nullable_HandGrabber_SimulatedInput___o **ppSVar3;
		System_Collections_Generic_IEnumerable_TResult__o *source_00;
		System_Collections_Generic_List_Nullable_HandGrabber_SimulatedInput___o *pSVar4;
		Il2CppObject *pIVar5;
		System_Object_array *args;
		long lVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		System_Collections_Generic_List_HandGrabber__o *pSVar8;
		System_Collections_Generic_List_HandGrabber__o **ppSVar9;
		Wardraft_Dev_FallSelfTest_o *__this_00;
		int iVar10;
		System_Func_HandGrabber__bool__o *__this_01;
		System_Func_HandGrabber__Nullable_HandGrabber_SimulatedInput___o *__this_02;
		Wardraft_Dev_FallSelfTest___c_o *pWVar11;
		System_String_o *pSVar12;
		float fVar13;
		float fVar14;
		undefined1 auStack_ac [4];
		System_Nullable_HandGrabber_SimulatedInput__o SStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;
		float fStack_38;
		float fStack_34;

		SStack_70._list = 0x0;
		SStack_70._8_8_ = 0;
		SStack_70._current = 0x0;
		iVar10 = this.__1__state;
		if (iVar10 == 2) {
			__this_00 = this.__4__this;
			this.__1__state = -1;
			iVar10 = this._f_5__6 + 1;
			this._f_5__6 = iVar10;
			if (3 < iVar10) {
				if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_01;
				}
				fVar13 = Wardraft_Dev_FallSelfTest.Index(true,method);
				fVar14 = Wardraft_Dev_FallSelfTest.Index(false,method_01);
				pSVar8 = this._hands_5__2;
				if (pSVar8 != null) {
					iVar10 = 0;
					uVar7 = SStack_90._8_8_;
					do {
						SStack_90._8_8_ = uVar7;
						if (pSVar8._size <= iVar10) {
							if ((this._onL_5__4 <= 0.8) || (this._onR_5__5 <= 0.8)) {
								bVar1 = false;
							}
							else if (0.2 <= fVar13) {
								bVar1 = false;
							}
							else {
								bVar1 = fVar14 < 0.2;
							}
							args = func_0x02600adc(object___TypeInfo,6);
							if (args == null) break;
							pSVar12 = this.tag;
							if ((pSVar12 != null) && (lVar6 = func_0x02600b70(pSVar12,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		LAB_0292eb94:
								uVar7 = func_0x02600cac();
								FUN_02600b5c(uVar7,0);
							}
							if ((int)args.Length != 0) {
								args[0] = pSVar12;
								func_0x026009b8(args.m_Items,pSVar12);
								SStack_90._list = CONCAT44(SStack_90._list._4_4_,fVar13);
								pIVar5 = func_0x02600b74(float_TypeInfo,&SStack_90);
								if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_0292eb94;
								if (1 < (uint)args.Length) {
									args[1] = pIVar5;
									func_0x026009b8(args.m_Items + 1,pIVar5);
									SStack_a8._0_4_ = this._onL_5__4;
									pIVar5 = func_0x02600b74(float_TypeInfo,&SStack_a8);
									if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_0292eb94;
									if (2 < (uint)args.Length) {
										args[2] = pIVar5;
										func_0x026009b8(args.m_Items + 2,pIVar5);
										fStack_34 = fVar14;
										pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_34);
										if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_0292eb94;
										if (3 < (uint)args.Length) {
											args[3] = pIVar5;
											func_0x026009b8(args.m_Items + 3,pIVar5);
											fStack_38 = this._onR_5__5;
											pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_38);
											if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_0292eb94;
											if (4 < (uint)args.Length) {
												args[4] = pIVar5;
												func_0x026009b8(args.m_Items + 4,pIVar5);
												if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												auStack_ac[0] = Wardraft_Interaction_HandGrabber. _InputBlocked_k__BackingField;
												pIVar5 = func_0x02600b74(bool_TypeInfo,auStack_ac);
												if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_0292eb94;
												if (5 < (uint)args.Length) {
													args[5] = pIVar5;
													func_0x026009b8(args.m_Items + 5,pIVar5);
													pSVar12 = System_String.Format("{0}: index follows the trigger (L {1:F2} -> {2:F2}, R {3:F2} -> {4:F2}; gameplay input blocked = {5})",args);
													if (__this_00 != null) {
														Wardraft_Dev_FallSelfTest.Check(__this_00,bVar1,pSVar12,in_x3);
														return false;
													}
													break;
												}
											}
										}
									}
								}
							}
							ThrowIndexOutOfRangeException();
						}
						pIVar5 = System_Collections_Generic_List<object>.get_Item(pSVar8,iVar10,  Method_System_Collections_Generic_List<HandGrabber>_get_Item__);
						if (this._keep_5__3 == null) break;
						System_Collections_Generic_List<Nullable<HandGrabber_SimulatedInput>>.get_Item(&SStack_a8,this._keep_5__3,iVar10,  Method_System_Collections_Generic_List<Nullable<HandGrabber_SimulatedInput>>_get_Item__);
						uVar7._0_4_ = SStack_a8.value.trigger;
						uVar7._4_1_ = SStack_a8.value.primary;
						uVar7._5_1_ = SStack_a8.value.secondary;
						uVar7._6_2_ = SStack_a8.value._10_2_;
						SStack_90._list = SStack_a8._0_8_;
						SStack_90._8_8_ = SStack_a8.value._4_8_;
						if (pIVar5 == null) break;
						iVar10 = iVar10 + 1;
						*(ulong *)((long)&pIVar5[8].klass + 4) = CONCAT44(SStack_a8.value.stick.y,SStack_a8.value.stick.x);
						*(undefined8 *)((long)&pIVar5[7].monitor + 4) = SStack_a8.value._4_8_;
						*(undefined8 *)((long)&pIVar5[7].klass + 4) = SStack_a8._0_8_;
						pSVar8 = this._hands_5__2;
					} while (pSVar8 != null);
				}
		LAB_0292e858:
				ThrowNullReferenceException();
			}
		LAB_0292e8e8:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 2;
		}
		else {
			if (iVar10 == 1) {
				this.__1__state = -1;
				iVar10 = this._f_5__6 + 1;
				this._f_5__6 = iVar10;
				if (3 < iVar10) {
					if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method = extraout_x1_00;
					}
					fVar13 = Wardraft_Dev_FallSelfTest.Index(true,method);
					this._onL_5__4 = fVar13;
					fVar13 = Wardraft_Dev_FallSelfTest.Index(false,method_00);
					this._onR_5__5 = fVar13;
					if (this._hands_5__2 == null) goto LAB_0292e858;
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_90,this._hands_5__2,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
					SStack_70._index = SStack_90._index;
					SStack_70._version = SStack_90._version;
					SStack_70._list = SStack_90._list;
					SStack_70._current = SStack_90._current;
					while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), pIVar5 = SStack_70._current, bVar1) {
						SStack_90._list = 0x0;
						SStack_90._8_8_ = 0;
						SStack_90._current = 0x0;
						SStack_a8._0_8_ = 0x0;
						SStack_a8.value.trigger = 0.0;
						SStack_a8.value.primary = false;
						SStack_a8.value.secondary = false;
						SStack_a8.value._10_2_ = 0;
						SStack_a8.value.stick.x = 0.0;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_90, &SStack_a8,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						*(Il2CppObject **)((long)&pIVar5[8].klass + 4) = SStack_90._current;
						*(undefined8 *)((long)&pIVar5[7].monitor + 4) = SStack_90._8_8_;
						*(System_Collections_Generic_List_T__o **)((long)&pIVar5[7].klass + 4) = SStack_90._list;
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
					this._f_5__6 = 0;
					goto LAB_0292e8e8;
				}
			}
			else {
				if (iVar10 != 0) {
					return false;
				}
				this.__1__state = -1;
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo);
				}
				pSVar8 = Wardraft_Interaction_HandGrabber.All;
				if ((Wardraft_Dev_FallSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 = Wardraft_Dev_FallSelfTest_<>c.__9__17_0;
				if (__this_01 == null) {
					if ((Wardraft_Dev_FallSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_Dev_FallSelfTest_<>c.__9;
					__this_01 =  func_0x02600c80(System_Func<HandGrabber,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(__this_01,pWVar11, (longlong)Method_Wardraft_Dev_FallSelfTest_<>c_<Finger>b__17_0__, 0x0);
					ppSVar2 = &Wardraft_Dev_FallSelfTest_<>c.__9__17_0;
					*ppSVar2 = __this_01;
					func_0x026009b8(ppSVar2,__this_01);
				}
				source = System_Linq_Enumerable.Where<object>(pSVar8, __this_01, Method_System_Linq_Enumerable_Where<HandGrabber>__);
				pSVar8 =  System_Linq_Enumerable.ToList<object>(source, Method_System_Linq_Enumerable_ToList<HandGrabber>__);
				ppSVar9 = &this._hands_5__2;
				*ppSVar9 = pSVar8;
				func_0x026009b8(ppSVar9,pSVar8);
				pSVar8 = *ppSVar9;
				if ((Wardraft_Dev_FallSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_02 = Wardraft_Dev_FallSelfTest_<>c.__9__17_1;
				if (__this_02 == null) {
					if ((Wardraft_Dev_FallSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_Dev_FallSelfTest_<>c.__9;
					__this_02 =  func_0x02600c80(System_Func<HandGrabber,_Nullable<HandGrabber_SimulatedInput>>_TypeInfo);
					System_Func<object,_Nullable<HandGrabber_SimulatedInput>>.ctor(__this_02,pWVar11, (longlong)Method_Wardraft_Dev_FallSelfTest_<>c_<Finger>b__17_1__, 0x0);
					ppSVar3 = &Wardraft_Dev_FallSelfTest_<>c.__9__17_1;
					*ppSVar3 = __this_02;
					func_0x026009b8(ppSVar3,__this_02);
				}
				source_00 = System_Linq_Enumerable.Select<object,_Nullable<HandGrabber_SimulatedInput>>(pSVar8, __this_02,  Method_System_Linq_Enumerable_Select<HandGrabber,_Nullable<HandGrabber_SimulatedInput>>__);
				pSVar4 =  System_Linq_Enumerable.ToList<Nullable<HandGrabber_SimulatedInput>>(source_00,  Method_System_Linq_Enumerable_ToList<Nullable<HandGrabber_SimulatedInput>>__);
				this._keep_5__3 = pSVar4;
				func_0x026009b8(&this._keep_5__3,pSVar4);
				if (this._hands_5__2 == null) goto LAB_0292e858;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_90,this._hands_5__2,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
				SStack_70._index = SStack_90._index;
				SStack_70._version = SStack_90._version;
				SStack_70._list = SStack_90._list;
				SStack_70._current = SStack_90._current;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), pIVar5 = SStack_70._current, bVar1) {
					SStack_90._list = 0x0;
					SStack_90._8_8_ = 0;
					SStack_90._current = 0x0;
					SStack_a8._0_8_ = 0x3f80000000000000;
					SStack_a8.value.stick.x = 0.0;
					SStack_a8.value.trigger = 0.0;
					SStack_a8.value.primary = false;
					SStack_a8.value.secondary = false;
					SStack_a8.value._10_2_ = 0;
					System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_90, &SStack_a8, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
					*(Il2CppObject **)((long)&pIVar5[8].klass + 4) = SStack_90._current;
					*(undefined8 *)((long)&pIVar5[7].monitor + 4) = SStack_90._8_8_;
					*(System_Collections_Generic_List_T__o **)((long)&pIVar5[7].klass + 4) = SStack_90._list;
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
				this._f_5__6 = 0;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
		}
		return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FallSelfTest_<Finger>d__17_System_Collections_IEnumerator_Reset__);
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
private sealed class FallSelfTest.<Test>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 919
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FallSelfTest <>4__this; // 0x20
	private SkyDive <dive>5__2; // 0x28
	private NetworkDemoDriver <driver>5__3; // 0x30
	private bool <keepDriver>5__4; // 0x38
	private Player <loco>5__5; // 0x40
	private Vector3 <headWas>5__6; // 0x48
	private float <yawWas>5__7; // 0x54
	private MeshRenderer <streaks>5__8; // 0x58
	private bool <drawn>5__9; // 0x60
	private Vector3 <through>5__10; // 0x64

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
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Camera_o *pUVar3;
		System_String_o *pSVar4;
		System_Collections_IEnumerator_o *pSVar5;
		System_Object_array *args;
		Il2CppObject *pIVar6;
		long lVar7;
		Il2CppObject *pIVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *in_x3;
		MethodInfo *pMVar10;
		undefined1 uVar11;
		int iVar12;
		Wardraft_CargoPlane_SkyDive_o *pWVar13;
		Wardraft_Dev_FallSelfTest_o *__this_01;
		UnityEngine_MeshRenderer_o **ppUVar14;
		GorillaLocomotion_Player_o *pGVar15;
		Wardraft_CargoPlane_SkyDive_o **ppWVar16;
		GorillaLocomotion_Player_o **ppGVar17;
		UnityEngine_Object_o *pUVar18;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar19;
		System_Text_StringBuilder_o *pSVar20;
		System_Collections_Generic_List_SkyDive_Sample__o *pSVar21;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar22;
		int iVar23;
		byte bVar24;
		byte bVar25;
		byte bVar26;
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
		UnityEngine_Vector3_o UVar39;
		float fStack_110;
		float fStack_10c;
		int iStack_108;
		float fStack_104;
		float fStack_100;
		float fStack_fc;
		float fStack_f8;
		undefined8 uStack_f0;
		float fStack_e8;
		float fStack_e0;
		float fStack_dc;
		float fStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		undefined8 uStack_a8;

		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FallSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FallSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_FallSelfTest._Running_k__BackingField = true;
			if (__this_01 == null) break;
			__this_01.fails = 0;
			pSVar20 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar20,"=== Fall self-test (finger, fall direction, cues) ===\n");
			__this_01.r = pSVar20;
			func_0x026009b8(&__this_01.r,pSVar20);
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar16 = &this._dive_5__2;
			*ppWVar16 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
			func_0x026009b8(ppWVar16);
			pWVar13 = *ppWVar16;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar13,null);
			if (!bVar1) {
				pGVar15 = GorillaLocomotion_Player._instance;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pGVar15,null);
				if (!bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar22 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
					ppWVar19 = &this._driver_5__3;
					*ppWVar19 = pWVar22;
					func_0x026009b8(ppWVar19,pWVar22);
					bVar1 = UnityEngine_Object.op_Inequality(*ppWVar19,null);
					if (bVar1) {
						if (*ppWVar19 == null) break;
						bVar1 = UnityEngine_Behaviour.get_enabled(*ppWVar19);
					}
					else {
						bVar1 = false;
					}
					this._keepDriver_5__4 = bVar1;
					pWVar22 = this._driver_5__3;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar10 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pWVar22,null);
					if (bVar1) {
						if (*ppWVar19 == null) break;
						pMVar10 = 0x0;
						UnityEngine_Behaviour.set_enabled(*ppWVar19,false);
					}
					pSVar5 = Wardraft_Dev_FallSelfTest.Finger(__this_01,"A. in the plane",pMVar10);
					this.__2__current = pSVar5;
					func_0x026009b8(&this.__2__current,pSVar5);
					this.__1__state = 1;
					return true;
				}
			}
			Wardraft_Dev_FallSelfTest.Check(__this_01,false,"no plane / player (plane environment)",in_x3);
			goto code_r0x0292f558;
		case 1:
			this.__1__state = -1;
			ppGVar17 = &this._loco_5__5;
			*ppGVar17 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar17);
			if (((*ppGVar17 != null) && (__this_00 = (*ppGVar17).headCollider, __this_00 != null)) && (pUVar2 = UnityEngine_Component.get_transform(__this_00), pUVar2 != null)) {
				UVar39 = UnityEngine_Transform.get_position(pUVar2);
				(this._headWas_5__6).x = UVar39.x;
				(this._headWas_5__6).y = UVar39.y;
				(this._headWas_5__6).z = UVar39.z;
				pUVar3 = UnityEngine_Camera.get_main();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				fVar30 = 0.0;
				if (bVar1) {
					pUVar3 = UnityEngine_Camera.get_main();
					if ((pUVar3 == null) || (pUVar2 = UnityEngine_Component.get_transform(pUVar3), pUVar2 == null)) break;
					UVar39 = UnityEngine_Transform.get_eulerAngles(pUVar2);
					fVar30 = UVar39.y;
				}
				this._yawWas_5__7 = fVar30;
				if (this._dive_5__2 != null) {
					UVar39.z = -2.5;
					UVar39.x = 0.0;
					UVar39.y = -0.5;
					bVar1 = Wardraft_CargoPlane_SkyDive.Begin(this._dive_5__2,UVar39);
					if (bVar1) {
						if (this._dive_5__2 == null) break;
						bVar1 = this._dive_5__2._Active_k__BackingField != false;
					}
					else {
						bVar1 = false;
					}
					if (__this_01 != null) {
						Wardraft_Dev_FallSelfTest.Check(__this_01,bVar1,"the dive starts",in_x3);
						pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar6,1.5);
						this.__2__current = pIVar6;
						func_0x026009b8(&this.__2__current,pIVar6);
						iVar12 = 2;
						goto code_r0x02930024;
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
			}
			if (__this_01 == null) break;
			pSVar4 = "gameplay input is blocked while falling (no grabbing / shooting)";
			Wardraft_Dev_FallSelfTest.Check(__this_01, Wardraft_Interaction_HandGrabber. _InputBlocked_k__BackingField,"gameplay input is blocked while falling (no grabbing / shooting)",in_x3);
			pSVar5 = Wardraft_Dev_FallSelfTest.Finger(__this_01,"A. falling",pSVar4);
			this.__2__current = pSVar5;
			func_0x026009b8(&this.__2__current,pSVar5);
			iVar12 = 3;
			goto code_r0x02930024;
		case 3:
			this.__1__state = -1;
			if (this._dive_5__2 != null) {
				ppUVar14 = &this._streaks_5__8;
				*ppUVar14 = this._dive_5__2.streaks;
				func_0x026009b8(ppUVar14);
				pUVar18 = *ppUVar14;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar18,null);
				if (bVar1) {
					if (*ppUVar14 == null) break;
					bVar1 = UnityEngine_Renderer.get_enabled(*ppUVar14);
				}
				else {
					bVar1 = false;
				}
				pWVar13 = this._dive_5__2;
				this._drawn_5__9 = bVar1;
				if (pWVar13 != null) {
					fVar30 = (pWVar13._StreakVelocity_k__BackingField).y;
					fVar27 = (pWVar13._StreakVelocity_k__BackingField).z;
					(this._through_5__10).x = (pWVar13._StreakVelocity_k__BackingField).x;
					(this._through_5__10).y = fVar30;
					(this._through_5__10).z = fVar27;
					pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar6,2.5);
					this.__2__current = pIVar6;
					func_0x026009b8(&this.__2__current,pIVar6);
					iVar12 = 4;
					goto code_r0x02930024;
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_SkyDive_TypeInfo,method);
			}
			pSVar21 = Wardraft_CargoPlane_SkyDive.Samples;
			if (pSVar21 == null) break;
			iVar12 = pSVar21._size;
			if (iVar12 < 1) {
				bVar25 = 1;
				bVar26 = 1;
				bVar24 = 1;
				fVar30 = 0.0;
			}
			else {
				iVar23 = 0;
				fVar30 = 0.0;
				bVar24 = 1;
				bVar26 = 1;
				bVar25 = 1;
				do {
					FUN_03778524(&fStack_c8,pSVar21,iVar23, Method_System_Collections_Generic_List<SkyDive_Sample>_get_Item__);
					uVar9 = uStack_a8;
					fVar35 = fStack_ac;
					FUN_03778524(&fStack_c8,pSVar21,iVar23, Method_System_Collections_Generic_List<SkyDive_Sample>_get_Item__);
					fVar29 = fStack_b0;
					fVar28 = fStack_b4;
					fVar27 = fStack_b8;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar28 = (float)uVar9 + fVar28;
					fVar29 = (float)((ulong)uVar9 >> 0x20) + fVar29;
					fVar27 = SQRT((fVar35 + fVar27) * (fVar35 + fVar27) + fVar28 * fVar28 + fVar29 * fVar29);
					if (fVar30 <= fVar27) {
						fVar30 = fVar27;
					}
					FUN_03778524(&fStack_c8,pSVar21,iVar23, Method_System_Collections_Generic_List<SkyDive_Sample>_get_Item__);
					bVar1 = -0.01 <= fStack_b0;
					if (iVar23 != 0) {
						FUN_03778524(&fStack_c8,pSVar21,iVar23, Method_System_Collections_Generic_List<SkyDive_Sample>_get_Item__);
						fVar27 = fStack_b0;
						FUN_03778524(&fStack_c8,pSVar21,iVar23 + -1, Method_System_Collections_Generic_List<SkyDive_Sample>_get_Item__);
						bVar26 = bVar26 & fVar27 <= fStack_b0 + 0.01;
						FUN_03778524(&fStack_c8,pSVar21,iVar23, Method_System_Collections_Generic_List<SkyDive_Sample>_get_Item__);
						fVar27 = fStack_b4;
						FUN_03778524(&fStack_c8,pSVar21,iVar23 + -1, Method_System_Collections_Generic_List<SkyDive_Sample>_get_Item__);
						if (fStack_b4 + 0.01 < fVar27) {
							bVar24 = 0;
						}
					}
					iVar12 = pSVar21._size;
					iVar23 = iVar23 + 1;
					bVar25 = bVar25 & bVar1;
				} while (iVar23 < iVar12);
			}
			if (iVar12 < 1) {
				fStack_10c = 0.0;
				fVar29 = 0.0;
				fVar31 = 0.0;
				fVar35 = 0.0;
				fVar27 = 0.0;
				fVar28 = 0.0;
		code_r0x0292f9c4:
				fStack_110 = 0.0;
				uVar9 = 0;
				fVar32 = 0.0;
				fVar37 = 0.0;
				fVar36 = 0.0;
				fVar38 = 0.0;
			}
			else {
				FUN_03778524(&fStack_c8,pSVar21,0, Method_System_Collections_Generic_List<SkyDive_Sample>_get_Item__);
				fVar31 = fStack_b0;
				fVar35 = fStack_b4;
				fVar29 = fStack_b8;
				fVar28 = fStack_c0;
				fVar27 = fStack_c4;
				fStack_10c = fStack_bc;
				if (pSVar21._size < 1) goto code_r0x0292f9c4;
				FUN_03778524(&fStack_c8,pSVar21,pSVar21._size + -1, Method_System_Collections_Generic_List<SkyDive_Sample>_get_Item__);
				uVar9 = CONCAT44(fStack_c0,fStack_c4);
				fStack_110 = fStack_c8;
				fVar32 = fStack_bc;
				fVar37 = fStack_b8;
				fVar36 = fStack_b4;
				fVar38 = fStack_b0;
			}
			if (__this_01 != null) {
				pSVar20 = __this_01.r;
				args = func_0x02600adc(object___TypeInfo,7);
				fStack_c0 = fStack_10c;
				fStack_c8 = fVar27;
				fStack_c4 = fVar28;
				pIVar6 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_c8);
				if (args != null) {
					if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		code_r0x029300dc:
						uVar9 = func_0x02600cac();
						FUN_02600b5c(uVar9,0);
					}
					if ((int)args.Length != 0) {
						args[0] = pIVar6;
						func_0x026009b8(args.m_Items,pIVar6);
						fStack_d8 = fVar29;
						fStack_d4 = fVar35;
						fStack_d0 = fVar31;
						pIVar6 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_d8);
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029300dc;
						if (1 < (uint)args.Length) {
							args[1] = pIVar6;
							func_0x026009b8(args.m_Items + 1,pIVar6);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fStack_dc = SQRT(fVar31 * fVar31 + fVar35 * fVar35 + fVar29 * fVar29);
							pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_dc);
							if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029300dc;
							if (2 < (uint)args.Length) {
								args[2] = pIVar6;
								func_0x026009b8(args.m_Items + 2,pIVar6);
								fStack_e0 = fStack_110;
								pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_e0);
								if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029300dc;
								if (3 < (uint)args.Length) {
									args[3] = pIVar6;
									func_0x026009b8(args.m_Items + 3,pIVar6);
									uStack_f0 = uVar9;
									fStack_e8 = fVar32;
									pIVar6 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_f0);
									if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029300dc;
									if (4 < (uint)args.Length) {
										args[4] = pIVar6;
										func_0x026009b8(args.m_Items + 4,pIVar6);
										fStack_100 = fVar37;
										fStack_fc = fVar36;
										fStack_f8 = fVar38;
										pIVar6 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_100);
										if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029300dc;
										if (5 < (uint)args.Length) {
											args[5] = pIVar6;
											func_0x026009b8(args.m_Items + 5,pIVar6);
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fStack_104 = SQRT(fVar37 * fVar37 + fVar36 * fVar36 + fVar38 * fVar38);
											pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_104);
											if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029300dc;
											if (6 < (uint)args.Length) {
												args[6] = pIVar6;
												func_0x026009b8(args.m_Items + 6,pIVar6);
												pSVar4 = System_String.Format("  measured: t0 plane-frame {0} through-air {1} ({2:F1} m/s) | t{3:F1} plane-frame {4} through-air {5} ({6:F1} m/s)",args);
												if (pSVar20 != null) {
													System_Text_StringBuilder.AppendLine(pSVar20,pSVar4);
													iVar12 = pSVar21._size;
													iStack_108 = iVar12;
													pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_108);
													pSVar4 = System_String.Format("{0} fall samples (every 0.5 s)",pIVar6);
													Wardraft_Dev_FallSelfTest.Check(__this_01,5 < iVar12,pSVar4,in_x3);
													Wardraft_Dev_FallSelfTest.Check(__this_01,(bool)(bVar26 & bVar25),"through the air / over the ground: forward (the plane's way), slowing down (drag): the motion is right",in_x3);
													fStack_c8 = fVar35;
													pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_c8);
													fStack_d8 = fVar36;
													pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_d8);
													pMVar10 = 0x0;
													pSVar4 = System_String.Format("falling faster and faster ({0:F1} -> {1:F1} m/s)",pIVar6,pIVar8);
													Wardraft_Dev_FallSelfTest.Check(__this_01,(bool)(bVar24 & fVar36 < fVar35 + -10.0),pSVar4,pMVar10);
													uStack_f0 = CONCAT44(uStack_f0._4_4_,fStack_10c);
													pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_f0);
													fStack_100 = fVar32;
													pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_100);
													pMVar10 = 0x0;
													pSVar4 = System_String.Format("in the plane's frame you go BACK ({0:F1} -> {1:F1} m/s): the plane flies away (the 'still moving the way I fell out' feeling)",pIVar6,pIVar8);
													Wardraft_Dev_FallSelfTest.Check(__this_01,fVar32 < fStack_10c + -10.0,pSVar4,pMVar10);
													if (this._drawn_5__9 == false) {
														pUVar18 =  UnityEngine_GameObject.Find("DiveStreaks");
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar1 = UnityEngine_Object.op_Equality(pUVar18,null);
														uVar11 = this._drawn_5__9;
													}
													else {
														bVar1 = false;
														uVar11 = 1;
													}
													fStack_c8 = (float)CONCAT31(fStack_c8._1_3_,uVar11);
													pIVar6 = func_0x02600b74(bool_TypeInfo,&fStack_c8);
													pSVar4 = System_String.Format("no white streaks while falling (drawn={0})",pIVar6);
													Wardraft_Dev_FallSelfTest.Check(__this_01,bVar1,pSVar4,pMVar10);
													if (0.001 <= fVar30) {
														bVar1 = false;
													}
													else {
														fVar27 = (this._through_5__10).x;
														uVar33 = (this._through_5__10).y;
														uVar34 = (this._through_5__10).z;
														FUN_03778524(&fStack_c8,pSVar21,1, Method_System_Collections_Generic_List<SkyDive_Sample>_get_Item__);
														fVar27 = fVar27 + fStack_b8;
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar1 = SQRT(fVar27 * fVar27 + ((float)uVar33 + fStack_b4) * ((float)uVar33 + fStack_b4) + ((float)uVar34 + fStack_b0) * ((float)uVar34 + fStack_b0)) < 20.0;
													}
													fStack_c8 = fVar30;
													pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_c8);
													pSVar4 = System_String.Format("the measured air motion is still right (error {0:F4} m/s)",pIVar6);
													Wardraft_Dev_FallSelfTest.Check(__this_01,bVar1,pSVar4,pMVar10);
													if (this._dive_5__2 != null) {
														Wardraft_CargoPlane_SkyDive.Abort(this._dive_5__2);
														pGVar15 = this._loco_5__5;
														UVar39 = this._headWas_5__6;
														fVar30 = this._yawWas_5__7;
														if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0)
														{
															func_0x02600b6c();
														}
														Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar15,UVar39,fVar30);
														Wardraft_Player_LocomotionTeleport.SetFrozen(this._loco_5__5,false);
														this.__2__current = 0x0;
														func_0x026009b8(&this.__2__current,0);
														iVar12 = 5;
		code_r0x02930024:
														this.__1__state = iVar12;
														return true;
													}
												}
												break;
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
			break;
		case 5:
			this.__1__state = -1;
			pUVar18 = this._streaks_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar18,null);
			if (bVar1) {
				bVar1 = true;
			}
			else {
				if (this._streaks_5__8 == null) break;
				bVar1 = UnityEngine_Renderer.get_enabled(this._streaks_5__8);
				bVar1 = !bVar1;
			}
			if (__this_01 != null) {
				pSVar4 = "streaks off after the dive";
				Wardraft_Dev_FallSelfTest.Check(__this_01,bVar1,"streaks off after the dive",in_x3);
				pSVar5 = Wardraft_Dev_FallSelfTest.Finger(__this_01,"A. after the fall",pSVar4);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar12 = 6;
				goto code_r0x02930024;
			}
			break;
		case 6:
			ppWVar19 = &this._driver_5__3;
			pWVar22 = *ppWVar19;
			this.__1__state = -1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar22,null);
			if (bVar1) {
				if (*ppWVar19 == null) break;
				UnityEngine_Behaviour.set_enabled(*ppWVar19,this._keepDriver_5__4);
			}
			this._driver_5__3 = 0x0;
			func_0x026009b8(ppWVar19,0);
			this._loco_5__5 = 0x0;
			func_0x026009b8(&this._loco_5__5,0);
			this._streaks_5__8 = 0x0;
			(this._headWas_5__6).z = 0.0;
			(this._headWas_5__6).x = 0.0;
			(this._headWas_5__6).y = 0.0;
			func_0x026009b8(&this._streaks_5__8,0);
			(this._through_5__10).z = 0.0;
			(this._through_5__10).x = 0.0;
			(this._through_5__10).y = 0.0;
			if (__this_01 == null) break;
		code_r0x0292f558:
			iVar12 = __this_01.fails;
			if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_FallSelfTest._Failures_k__BackingField = iVar12;
			pSVar20 = __this_01.r;
			pSVar4 = "ALL PASSED";
			if (__this_01.fails != 0) {
				pSVar4 = System_Int32.ToString((int)&__this_01.fails);
				pSVar4 = System_String.Concat(pSVar4," FAILED");
			}
			if (pSVar20 != null) {
				System_Text_StringBuilder.AppendLine(pSVar20,pSVar4);
				pSVar20 = __this_01.r;
				if (pSVar20 != null) {
					pSVar4 =  (*(pSVar20.klass.vtable)._3_ToString.methodPtr) (pSVar20,(pSVar20.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_FallSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_FallSelfTest._LastReport_k__BackingField = pSVar4;
					func_0x026009b8(Wardraft_Dev_FallSelfTest_TypeInfo.static_fields,pSVar4);
					System_IO_Directory.CreateDirectory("Logs");
					if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_IO_File.WriteAllText("Logs/fall_selftest.txt", Wardraft_Dev_FallSelfTest._LastReport_k__BackingField);
					if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 = Wardraft_Dev_FallSelfTest._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar4);
					if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_FallSelfTest_TypeInfo);
					}
					Wardraft_Dev_FallSelfTest._Running_k__BackingField = false;
					return false;
				}
			}
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FallSelfTest_<Test>d__18_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class FallSelfTest : MonoBehaviour // TypeDefIndex: 920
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

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FallSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_FallSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FallSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FallSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_FallSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FallSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FallSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FallSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FallSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FallSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FallSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.r;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			return;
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

		if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_FallSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_FallSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_FallSelfTest.Test(this,method);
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

	private static float Index(bool left)
	{
		bool bVar1;
		System_Object_array *source;
		System_Func_LocalHandInput__bool__o **ppSVar2;
		UnityEngine_Object_o *x;
		Wardraft_Player_FingerCurl_o *pWVar3;
		MethodInfo *extraout_x1;
		System_Func_LocalHandInput__bool__o *this;
		Wardraft_Dev_FallSelfTest___c_o *object;
		float fVar4;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		source = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<LocalHandInput>__);
		if ((Wardraft_Dev_FallSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FallSelfTest_<>c_TypeInfo);
		}
		this = Wardraft_Dev_FallSelfTest_<>c.__9__16_0;
		if (this == null) {
			if ((Wardraft_Dev_FallSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FallSelfTest_<>c_TypeInfo);
			}
			object = Wardraft_Dev_FallSelfTest_<>c.__9;
			this =  func_0x02600c80(System_Func<LocalHandInput,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(this,object, (longlong)Method_Wardraft_Dev_FallSelfTest_<>c_<Index>b__16_0__, 0x0);
			ppSVar2 = &Wardraft_Dev_FallSelfTest_<>c.__9__16_0;
			*ppSVar2 = this;
			func_0x026009b8(ppSVar2,this);
		}
		x =  System_Linq_Enumerable.FirstOrDefault<object>(source, this,  Method_System_Linq_Enumerable_FirstOrDefault<LocalHandInput>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		fVar4 = -1.0;
		if (bVar1) {
			fVar4 = pWVar3.targetIndex;
		}
		return fVar4;
	}

	[IteratorStateMachine(typeof(FallSelfTest.<Finger>d__17))]
	private IEnumerator Finger(string tag)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FallSelfTest_<Finger>d__17_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(System_String_o **)&__this_00[1].field_0x10 = tag;
		func_0x026009b8(&__this_00[1].field_0x10,tag);
		return __this_00;
	}

	[IteratorStateMachine(typeof(FallSelfTest.<Test>d__18))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FallSelfTest_<Test>d__18_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_FallSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_FallSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_FallSelfTest_TypeInfo.static_fields;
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
}

