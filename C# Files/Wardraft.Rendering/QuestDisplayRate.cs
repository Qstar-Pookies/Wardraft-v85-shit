// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class QuestDisplayRate.<>c // TypeDefIndex: 201
{
	// Fields
	public static readonly QuestDisplayRate.<>c <>9; // 0x0
	public static Converter<float, string> <>9__2_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Rendering_QuestDisplayRate___c_o *this;
		Wardraft_Rendering_QuestDisplayRate___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Rendering_QuestDisplayRate_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Rendering_QuestDisplayRate_<>c.__9 = this;
		pWVar4 = Wardraft_Rendering_QuestDisplayRate_<>c_TypeInfo.static_fields;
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

	internal string <Start>b__2_0(float r)
	{
		System_String_o *pSVar1;
		float fStack_14;

		fStack_14 = r;
		pSVar1 = System_Single.ToString(r,&fStack_14,"F0");
		return pSVar1;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class QuestDisplayRate.<Start>d__2 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 202
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public QuestDisplayRate <>4__this; // 0x20
	private float <until>5__2; // 0x28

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
		System_String_o **ppSVar1;
		bool bVar2;
		bool bVar3;
		uint uVar4;
		System_Converter_float__string__o **ppSVar5;
		System_String_array *value;
		Il2CppObject *pIVar6;
		Il2CppObject *arg1;
		System_String_o *pSVar7;
		UnityEngine_Object_o *obj;
		UnityEngine_WaitForSecondsRealtime_o *__this_00;
		int iVar8;
		ulong uVar9;
		long lVar10;
		float *pfVar11;
		Wardraft_Rendering_QuestDisplayRate_o *__this_01;
		System_Converter_float__string__o *pSVar12;
		Wardraft_Rendering_QuestDisplayRate___c_o *pWVar13;
		float fVar14;
		float fVar15;
		float fStack_54;
		float fStack_50;
		float fStack_4c;
		long lStack_48;

		lStack_48 = 0;
		fStack_4c = 0.0;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			fVar15 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar15 + 30.0;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			pSVar7 = "?";
			uVar4 = FUN_053d8e94(&lStack_48,0);
			lVar10 = lStack_48;
			fVar15 = 90.0;
			if ((lStack_48 != 0) && (((uVar4 ^ 1) & 1) == 0)) {
				if (*(long *)(lStack_48 + 0x18) != 0) {
					if ((Wardraft_Rendering_QuestDisplayRate_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = "/";
					pSVar12 = Wardraft_Rendering_QuestDisplayRate_<>c.__9__2_0;
					if (pSVar12 == null) {
						if ((Wardraft_Rendering_QuestDisplayRate_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar13 = Wardraft_Rendering_QuestDisplayRate_<>c.__9;
						pSVar12 =  func_0x02600c80(System_Converter<float,_string>_TypeInfo);
						FUN_041c3860(pSVar12,pWVar13, Method_Wardraft_Rendering_QuestDisplayRate_<>c_<Start>b__2_0__,0);
						ppSVar5 = &Wardraft_Rendering_QuestDisplayRate_<>c.__9__2_0;
						*ppSVar5 = pSVar12;
						func_0x026009b8(ppSVar5,pSVar12);
					}
					value =  FUN_03330148(lVar10,pSVar12,Method_System_Array_ConvertAll<float,_string>__);
					pSVar7 = System_String.Join(pSVar7,value);
					uVar9 = (ulong)*(uint *)(lStack_48 + 0x18);
					if ((long)(uVar9 << 0x20) < 1) {
						fVar15 = 0.0;
					}
					else {
						lVar10 = (long)(int)*(uint *)(lStack_48 + 0x18);
						fVar15 = 0.0;
						pfVar11 = (float *)(lStack_48 + 0x20);
						do {
							fVar14 = *pfVar11;
							lVar10 = lVar10 + -1;
							uVar9 = uVar9 - 1;
							bVar2 = false;
							bVar3 = true;
							if (fVar15 < fVar14) {
								bVar2 = false;
								bVar3 = true;
								if (!NAN(fVar14)) {
									bVar2 = fVar14 == 90.5;
									bVar3 = 90.5 <= fVar14;
								}
							}
							if (bVar3 && !bVar2) {
								fVar14 = fVar15;
							}
							fVar15 = fVar14;
							pfVar11 = pfVar11 + 1;
						} while (lVar10 != 0);
					}
					if (0.0 < fVar15) goto code_r0x02aa1464;
				}
				fVar15 = 90.0;
			}
		code_r0x02aa1464:
			uVar9 = FUN_053d90d8(fVar15,0);
			fStack_50 = fVar15;
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_50);
			ppSVar1 = &"ok";
			if ((uVar9 & 1) == 0) {
				ppSVar1 = &"REFUSED";
			}
			pSVar7 = System_String.Format("[QuestDisplayRate] offered {0} Hz, requested {1:F0} Hz: {2}",pSVar7,pIVar6,*ppSVar1);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar7);
			__this_00 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(__this_00,1.0);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			iVar8 = 3;
			goto code_r0x02aa1520;
		case 3:
			__this_01 = this.__4__this;
			this.__1__state = -1;
			FUN_053d9154(&fStack_4c,0);
			fStack_50 = fStack_4c;
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_50);
			fStack_54 = UnityEngine_XR_XRDevice.get_refreshRate();
			arg1 = func_0x02600b74(float_TypeInfo,&fStack_54);
			pSVar7 = System_String.Format("[QuestDisplayRate] running at {0:F0} Hz (XRDevice.refreshRate {1:F0})",pIVar6,arg1);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar7);
			obj =  UnityEngine_Component.get_gameObject(__this_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(obj);
		default:
			return false;
		}
		bVar2 = UnityEngine_XR_XRSettings.get_isDeviceActive();
		if ((bVar2) || (fVar15 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__2 <= fVar15)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 2;
		code_r0x02aa1520:
			this.__1__state = iVar8;
		}
		else {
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Rendering_QuestDisplayRate_<Start>d__2_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Rendering
public class QuestDisplayRate : MonoBehaviour // TypeDefIndex: 203
{
	// Fields
	public const float TargetHz = 90;
	private static readonly string PackageKey; // 0x0

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		MethodInfo *pMVar1;
		int iVar2;
		UnityEngine_Object_o *target;
		System_Type_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		long lVar6;
		longlong *plVar7;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = UnityEngine_Application.get_platform();
		if (iVar2 != 0xb) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[QuestDisplayRate]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<QuestDisplayRate>__;
		plVar7 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<QuestDisplayRate>__ + 0x38);
		if (plVar7 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar7 = *(longlong **)(pMVar1 + 0x38);
			if (plVar7 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar7 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar7;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = System_Type.GetTypeFromHandle(handle);
		uVar4 = FUN_054637c4(target,pSVar3,0);
		lVar6 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
			lVar6 = func_0x025e34b4(lVar6);
		}
		lVar6 = func_0x02600b70(uVar4,lVar6);
		lVar8 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
			lVar8 = func_0x025e34b4(lVar8);
		}
		if ((lVar6 != 0) && (lVar5 = func_0x02600b70(lVar6,lVar8), lVar5 == 0)) {
			ThrowInvalidCastException(lVar6,lVar8);
		}
		return;
	}

	[IteratorStateMachine(typeof(QuestDisplayRate.<Start>d__2))]
	private IEnumerator Start()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Rendering_QuestDisplayRate_<Start>d__2_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	internal static void ReadPackage(AndroidJavaObject act, List<string> list)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		MethodInfo *pMVar5;
		bool bVar6;
		uint uVar7;
		UnityEngine_AndroidJavaObject_o *this;
		Il2CppObject *pIVar8;
		UnityEngine_AndroidJavaObject_o *pUVar9;
		System_String_o *pSVar10;
		VirtualInvokeData *pVVar11;
		System_Collections_Generic_List_object__o *__this_00;
		System_Object_array *pSVar12;
		UnityEngine_AndroidJavaObject_o *__this_01;
		System_Security_Cryptography_SHA256_o *__this_02;
		Il2CppObject *pIVar13;
		System_Byte_array *pSVar14;
		System_Text_StringBuilder_o *__this_03;
		System_String_o *value;
		undefined8 *puVar15;
		undefined8 uVar16;
		long lVar17;
		System_String_array *pSVar18;
		UnityEngine_AndroidJavaObject_c *pUVar19;
		ulong uVar20;
		ulong uVar21;
		ulong uVar22;
		int *piVar23;
		int iVar24;
		Il2CppClass *pIVar25;
		undefined4 uStack_68;
		byte abStack_64 [4];

		pMVar5 = Method_System_Array_Empty<object>__;
		abStack_64[0] = 0;
		lVar17 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
		if (lVar17 == 0) {
			func_0x025e3510(Method_System_Array_Empty<object>__);
			lVar17 = *(long *)(pMVar5 + 0x38);
		}
		lVar17 = *(long *)(lVar17 + 0x10);
		if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
			lVar17 = func_0x025e34b4();
		}
		if (*(int *)(lVar17 + 0xe0) == 0) {
			func_0x02600b6c();
		}
		lVar17 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
		if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
			lVar17 = func_0x025e34b4();
		}
		this =  UnityEngine_AndroidJavaObject.Call<object>(act,"getPackageManager", **(undefined8 **)(lVar17 + 0xb8),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
		pMVar5 = Method_System_Array_Empty<object>__;
		lVar17 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
		if (lVar17 == 0) {
			func_0x025e3510(Method_System_Array_Empty<object>__);
			lVar17 = *(long *)(pMVar5 + 0x38);
		}
		lVar17 = *(long *)(lVar17 + 0x10);
		if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
			lVar17 = func_0x025e34b4();
		}
		if (*(int *)(lVar17 + 0xe0) == 0) {
			func_0x02600b6c();
		}
		lVar17 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
		if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
			lVar17 = func_0x025e34b4();
		}
		pIVar8 = UnityEngine_AndroidJavaObject.Call<object>(act,"getPackageName", **(undefined8 **)(lVar17 + 0xb8), Method_UnityEngine_AndroidJavaObject_Call<string>__);
		pMVar5 = Method_System_Array_Empty<object>__;
		lVar17 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
		if (lVar17 == 0) {
			func_0x025e3510(Method_System_Array_Empty<object>__);
			lVar17 = *(long *)(pMVar5 + 0x38);
		}
		lVar17 = *(long *)(lVar17 + 0x10);
		if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
			lVar17 = func_0x025e34b4();
		}
		if (*(int *)(lVar17 + 0xe0) == 0) {
			func_0x02600b6c();
		}
		lVar17 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
		if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
			lVar17 = func_0x025e34b4();
		}
		pUVar9 =  UnityEngine_AndroidJavaObject.Call<object>(act,"getApplicationInfo", **(undefined8 **)(lVar17 + 0xb8),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
		uVar7 = UnityEngine_AndroidJavaObject.Get<int>(pUVar9,"flags", Method_UnityEngine_AndroidJavaObject_Get<int>__);
		if ((uVar7 >> 1 & 1) != 0) {
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Loading_DeviceSetup.Text("Nw4MBhAU4e+y/sHKy5WUp6+zrbiBjJaXZyA=");
			pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
			pSVar18 = list._items;
			list._version = list._version + 1;
			uVar7 = list._size;
			if (uVar7 < (uint)pSVar18.Length) {
				list._size = uVar7 + 1;
				pSVar18[(int)uVar7] = pSVar10;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(list,pSVar10, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
			}
		}
		pUVar19 = pUVar9.klass;
		uVar1._0_1_ = (pUVar19._2).rank;
		uVar1._1_1_ = (pUVar19._2).minimumAlignment;
		uVar22 = (ulong)uVar1;
		if (uVar22 != 0) {
			piVar23 = &((pUVar19._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == System_IDisposable_TypeInfo) {
					pVVar11 = &(pUVar19.vtable)._0_Equals + *piVar23;
					goto LAB_02aa0248;
				}
				uVar22 = uVar22 - 1;
				piVar23 = piVar23 + 4;
			} while (uVar22 != 0);
		}
		pVVar11 = (VirtualInvokeData *)func_0x025e35b8(pUVar9,System_IDisposable_TypeInfo,0);
		LAB_02aa0248:
		(*pVVar11.methodPtr)(pUVar9,pVVar11.method);
		if ((Wardraft_Rendering_QuestDisplayRate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_Rendering_QuestDisplayRate.PackageKey;
		pSVar10 = System_String.Replace(pSVar10,":","");
		pSVar10 = System_String.Trim(pSVar10);
		pSVar10 = System_String.ToLowerInvariant(pSVar10);
		if (pSVar10._stringLength == 0) goto LAB_02aa04ec;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,Method_System_Collections_Generic_List<string>__ctor__);
		pSVar12 = func_0x02600adc(object___TypeInfo,2);
		pSVar12[0] = pIVar8;
		func_0x026009b8(pSVar12.m_Items,pIVar8);
		uStack_68 = 0x8000000;
		pIVar8 = func_0x02600b74(int_TypeInfo,&uStack_68);
		pSVar12[1] = pIVar8;
		func_0x026009b8(pSVar12.m_Items + 1,pIVar8);
		pUVar9 =  UnityEngine_AndroidJavaObject.Call<object>(this,"getPackageInfo",pSVar12,  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
		__this_01 =  UnityEngine_AndroidJavaObject.Get<object>(pUVar9,"signingInfo",  Method_UnityEngine_AndroidJavaObject_Get<AndroidJavaObject>__);
		pMVar5 = Method_System_Array_Empty<object>__;
		if (__this_01 == null) {
			iVar24 = 5;
		LAB_02aa092c:
			pUVar19 = pUVar9.klass;
			uVar4._0_1_ = (pUVar19._2).rank;
			uVar4._1_1_ = (pUVar19._2).minimumAlignment;
			uVar22 = (ulong)uVar4;
			if (uVar22 != 0) {
				piVar23 = &((pUVar19._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == System_IDisposable_TypeInfo) {
						pVVar11 = &(pUVar19.vtable)._0_Equals + *piVar23;
						goto LAB_02aa0978;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar11 = (VirtualInvokeData *)func_0x025e35b8(pUVar9,System_IDisposable_TypeInfo,0);
		LAB_02aa0978:
			(*pVVar11.methodPtr)(pUVar9,pVVar11.method);
		}
		else {
			lVar17 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
			if (lVar17 == 0) {
				func_0x025e3510(Method_System_Array_Empty<object>__);
				lVar17 = *(long *)(pMVar5 + 0x38);
			}
			lVar17 = *(long *)(lVar17 + 0x10);
			if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
				lVar17 = func_0x025e34b4();
			}
			if (*(int *)(lVar17 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar17 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
			if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
				lVar17 = func_0x025e34b4();
			}
			bVar6 = UnityEngine_AndroidJavaObject.Call<bool>(__this_01,"hasMultipleSigners", **(undefined8 **)(lVar17 + 0xb8), Method_UnityEngine_AndroidJavaObject_Call<bool>__);
			pMVar5 = Method_System_Array_Empty<object>__;
			lVar17 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
			if (bVar6) {
				if (lVar17 == 0) {
					func_0x025e3510(Method_System_Array_Empty<object>__);
					lVar17 = *(long *)(pMVar5 + 0x38);
				}
				lVar17 = *(long *)(lVar17 + 0x10);
				if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
					lVar17 = func_0x025e34b4();
				}
				if (*(int *)(lVar17 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar17 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
				if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
					lVar17 = func_0x025e34b4();
				}
				pIVar8 = UnityEngine_AndroidJavaObject.Call<object>(__this_01,"getApkContentsSigners", **(undefined8 **)(lVar17 + 0xb8),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject[]>__);
			}
			else {
				if (lVar17 == 0) {
					func_0x025e3510(Method_System_Array_Empty<object>__);
					lVar17 = *(long *)(pMVar5 + 0x38);
				}
				lVar17 = *(long *)(lVar17 + 0x10);
				if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
					lVar17 = func_0x025e34b4();
				}
				if (*(int *)(lVar17 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar17 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
				if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
					lVar17 = func_0x025e34b4();
				}
				pIVar8 = UnityEngine_AndroidJavaObject.Call<object>(__this_01,"getSigningCertificateHistory", **(undefined8 **)(lVar17 + 0xb8),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject[]>__);
			}
			if (pIVar8 == null) {
				iVar24 = 5;
			}
			else {
				__this_02 = System_Security_Cryptography_SHA256.Create();
				if (0 < (int)pIVar8[1].monitor) {
					uVar22 = 0;
					uVar20 = (ulong)pIVar8[1].monitor & 0xffffffff;
					do {
						pMVar5 = Method_System_Array_Empty<object>__;
						pIVar25 = (&pIVar8[2].klass)[uVar22];
						if (pIVar25 != null) {
							lVar17 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
							if (lVar17 == 0) {
								func_0x025e3510(Method_System_Array_Empty<object>__);
								lVar17 = *(long *)(pMVar5 + 0x38);
							}
							lVar17 = *(long *)(lVar17 + 0x10);
							if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
								lVar17 = func_0x025e34b4();
							}
							if (*(int *)(lVar17 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar17 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
							if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
								lVar17 = func_0x025e34b4();
							}
							pIVar13 = UnityEngine_AndroidJavaObject.Call<object>(pIVar25,"toByteArray", **(undefined8 **)(lVar17 + 0xb8),  Method_UnityEngine_AndroidJavaObject_Call<sbyte[]>__);
							UnityEngine_AndroidJavaObject.Dispose(pIVar25);
							pIVar25 = byte___TypeInfo;
							if (pIVar13 != null) {
								pSVar14 = func_0x02600b70(pIVar13,byte___TypeInfo);
								if (pSVar14 == null) {
									ThrowInvalidCastException(pIVar13,pIVar25);
								}
								if (pSVar14.Length != 0) {
									__this_03 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
									System_Text_StringBuilder.ctor(__this_03,0x40);
									pSVar14 = System_Security_Cryptography_HashAlgorithm.ComputeHash(__this_02, pSVar14);
									if (0 < (int)pSVar14.Length) {
										uVar20 = 0;
										uVar21 = pSVar14.Length & 0xffffffff;
										do {
											abStack_64[0] = pSVar14[uVar20];
											value = System_Byte.ToString((byte)abStack_64,"x2");
											System_Text_StringBuilder.Append(__this_03,value);
											uVar7 = (uint)pSVar14.Length;
											uVar21 = (ulong)uVar7;
											uVar20 = uVar20 + 1;
										} while ((long)uVar20 < (long)(int)uVar7);
									}
									pIVar13 =  (*(__this_03.klass.vtable)._3_ToString.methodPtr) (__this_03,(__this_03.klass.vtable)._3_ToString.method);
									pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
									pSVar12 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									uVar7 = __this_00._size;
									if (uVar7 < (uint)pSVar12.Length) {
										__this_00._size = uVar7 + 1;
										pSVar12[(int)uVar7] = pIVar13;
										func_0x026009b8();
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(__this_00,pIVar13, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
						}
						uVar20 = (ulong)*(uint *)&pIVar8[1].monitor;
						uVar22 = uVar22 + 1;
					} while ((long)uVar22 < (long)(int)*(uint *)&pIVar8[1].monitor);
				}
				if (__this_02 != null) {
					lVar17 = *(long *)__this_02;
					uVar22 = (ulong)*(ushort *)(lVar17 + 0x12e);
					if (uVar22 != 0) {
						piVar23 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar23 + -2) == System_IDisposable_TypeInfo) {
								puVar15 = (undefined8 *)(lVar17 + (long)*piVar23 * 0x10 + 0x138);
								goto LAB_02aa0888;
							}
							uVar22 = uVar22 - 1;
							piVar23 = piVar23 + 4;
						} while (uVar22 != 0);
					}
					puVar15 = (undefined8 *)func_0x025e35b8(__this_02,System_IDisposable_TypeInfo,0);
		LAB_02aa0888:
					(*(code *)*puVar15)(__this_02,puVar15[1]);
				}
				iVar24 = 0x11;
			}
			pUVar19 = __this_01.klass;
			uVar3._0_1_ = (pUVar19._2).rank;
			uVar3._1_1_ = (pUVar19._2).minimumAlignment;
			uVar22 = (ulong)uVar3;
			if (uVar22 != 0) {
				piVar23 = &((pUVar19._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == System_IDisposable_TypeInfo) {
						pVVar11 = &(pUVar19.vtable)._0_Equals + *piVar23;
						goto LAB_02aa0900;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar11 = (VirtualInvokeData *)func_0x025e35b8(__this_01,System_IDisposable_TypeInfo,0);
		LAB_02aa0900:
			(*pVVar11.methodPtr)(__this_01,pVVar11.method);
			if (iVar24 == 0) {
				iVar24 = 0;
			}
			if (pUVar9 != null) goto LAB_02aa092c;
		}
		if ((iVar24 == 0x11) || (iVar24 == 0)) {
			if ((0 < __this_00._size) && (bVar6 = System_Collections_Generic_List<object>.Contains(__this_00,pSVar10,  Method_System_Collections_Generic_List<string>_Contains__), !bVar6)) {
				if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Loading_DeviceSetup.Text("Nw4MBhAU4e+y/sHKy5WUsa/8q7aBg5GfIkhAXDc=");
				pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar18 = list._items;
				list._version = list._version + 1;
				uVar7 = list._size;
				if (uVar7 < (uint)pSVar18.Length) {
					list._size = uVar7 + 1;
					pSVar18[(int)uVar7] = pSVar10;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(list,pSVar10, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
				}
			}
		}
		LAB_02aa04ec:
		if (this != null) {
			pUVar19 = this.klass;
			uVar2._0_1_ = (pUVar19._2).rank;
			uVar2._1_1_ = (pUVar19._2).minimumAlignment;
			uVar22 = (ulong)uVar2;
			if (uVar22 != 0) {
				piVar23 = &((pUVar19._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == System_IDisposable_TypeInfo) {
						pVVar11 = &(pUVar19.vtable)._0_Equals + *piVar23;
						goto LAB_02aa0540;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar11 = (VirtualInvokeData *)func_0x025e35b8(this,System_IDisposable_TypeInfo,0);
		LAB_02aa0540:
			(*pVVar11.methodPtr)(this,pVVar11.method);
		}
		return;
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
		Wardraft_Rendering_QuestDisplayRate_StaticFields *pWVar4;

		Wardraft_Rendering_QuestDisplayRate.PackageKey = "";
		pWVar4 = Wardraft_Rendering_QuestDisplayRate_TypeInfo.static_fields;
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

