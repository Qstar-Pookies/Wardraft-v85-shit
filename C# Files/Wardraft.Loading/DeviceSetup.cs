// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class DeviceSetup.Waiter : MonoBehaviour // TypeDefIndex: 647
{
	// Fields
	private float until; // 0x20

	// Methods

	private void Awake()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_realtimeSinceStartup();
		this.until = fVar1 + 10.0;
		return;
	}

	private void Update()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		System_String_o *find;
		float fVar3;

		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_DeviceSetup_TypeInfo,method);
		}
		bVar1 = Wardraft_Loading_DeviceSetup.workerDone;
		func_0x02600a90();
		if (bVar1 == false) {
			fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar3 < this.until) goto LAB_02855f00;
			method_00 = extraout_x1_01;
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_02;
			}
			find = 0x0;
		}
		else {
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			find = Wardraft_Loading_DeviceSetup.workerFound;
			func_0x02600a90();
			method_00 = extraout_x1_00;
		}
		Wardraft_Loading_DeviceSetup.Finish(find,method_00);
		LAB_02855f00:
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Loading_DeviceSetup.finished != false) {
			pUVar2 = UnityEngine_Component.get_gameObject(this);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af70 == (code *)0x0) {
				pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af70)(0,pUVar2);
			return;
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
}

// Namespace: 
[CompilerGenerated]
private sealed class DeviceSetup.<>c__DisplayClass15_0 // TypeDefIndex: 648
{
	// Fields
	public AndroidJavaObject activity; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Begin>b__0()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		int iVar3;
		System_Collections_Generic_List_string__o *pSVar4;
		System_String_o *item;
		MethodInfo *extraout_x1;
		System_String_array *pSVar5;
		UnityEngine_AndroidJavaObject_o *pUVar6;
		undefined8 uStack_88;
		UnityEngine_AndroidJavaObject_o **ppUStack_80;
		undefined1 *puStack_78;
		System_Collections_Generic_List_string__o **ppSStack_70;
		undefined8 *puStack_68;
		undefined1 *puStack_60;
		undefined8 uStack_58;
		undefined1 auStack_50 [16];
		undefined4 uStack_40;
		undefined1 auStack_34 [4];
		System_Collections_Generic_List_string__o *pSStack_30;
		UnityEngine_AndroidJavaObject_o *pUStack_28;

		pUVar6 = this.activity;
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_DeviceSetup_TypeInfo,method);
		}
		pUStack_28 = pUVar6;
		uStack_40 = 0;
		uStack_58 = 0;
		pSVar4 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar4, Method_System_Collections_Generic_List<string>__ctor__);
		ppUStack_80 = &pUStack_28;
		puStack_78 = auStack_50;
		ppSStack_70 = &pSStack_30;
		puStack_68 = &uStack_58;
		puStack_60 = auStack_34;
		auStack_34[0] = 0;
		uStack_88 = 0;
		pSStack_30 = pSVar4;
		iVar3 = UnityEngine_AndroidJNI.AttachCurrentThread();
		pUVar6 = pUStack_28;
		pSVar4 = pSStack_30;
		auStack_34[0] = iVar3 == 0;
		if ((iVar3 == 0) && (pUStack_28 != null)) {
			if ((Wardraft_Rendering_QuestDisplayRate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Rendering_QuestDisplayRate.ReadPackage(pUVar6,pSVar4);
			pUVar6 = pUStack_28;
			pSVar4 = pSStack_30;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneFlow.ReadApps(pUVar6,pSVar4);
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		item = Wardraft_Match_MatchDirector.ReadLoaded();
		pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
		if (item != null) {
			pSVar5 = pSStack_30._items;
			pSStack_30._version = pSStack_30._version + 1;
			uVar1 = pSStack_30._size;
			if (uVar1 < (uint)pSVar5.Length) {
				pSStack_30._size = uVar1 + 1;
				pSVar5[(int)uVar1] = item;
				func_0x026009b8(pSVar5.m_Items + (int)uVar1);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSStack_30,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
		}
		func_0x02290200(&uStack_88);
		return;
	}
}

// Namespace: Wardraft.Loading
public static class DeviceSetup // TypeDefIndex: 649
{
	// Fields
	private const float MaxWaitSeconds = 10;
	private static bool workerDone; // 0x0
	private static string workerFound; // 0x8
	private static bool started; // 0x10
	private static bool finished; // 0x11
	private static bool loggedIn; // 0x12
	private static bool reported; // 0x13
	private static string result; // 0x18
	private static readonly List<Action<bool>> waiting; // 0x20

	// Properties
	public static bool IsDone { get; }
	public static string Notice { get; }

	// Methods

	public static bool get_IsDone()
	{
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Loading_DeviceSetup.finished;
	}

	public static string get_Notice()
	{
		uint uVar1;
		int iVar2;
		MethodInfo *method_00;
		bool bVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		System_Byte_array *pSVar6;
		System_Text_Encoding_o *pSVar7;
		System_String_o *pSVar8;
		System_String_o *pSVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		ulong uVar10;
		System_String_o *pSVar11;

		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = System_String.IsNullOrEmpty(Wardraft_Loading_DeviceSetup.result);
		method_00 = extraout_x1;
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_DeviceSetup_TypeInfo);
			method_00 = extraout_x1_00;
		}
		pSVar8 = "Fy4sPFY5wd/X2vTi6g==";
		if (!bVar3) {
			pSVar4 = Wardraft_Loading_DeviceSetup.Text("Fy4sPFY5wd/X2vTi6r8=",method_00);
			pSVar11 = Wardraft_Loading_DeviceSetup.result;
			pSVar5 = Wardraft_Loading_DeviceSetup.Text("UCUNAxMJ4av77YDGwNGcsa+4tqySjJiXIl5RRVp3bXVu",method_01);
			pSVar9 = pSVar11;
			pSVar8 = pSVar5;
			if (((((pSVar4 != null) && (pSVar4._stringLength != 0)) && (pSVar9 = pSVar4, pSVar11 != null)) && ((pSVar11._stringLength != 0 && (pSVar8 = pSVar11, pSVar5 != null)))) && (pSVar5._stringLength != 0)) {
				pSVar8 =  func_0x026167fc(pSVar11._stringLength + pSVar4._stringLength + pSVar5._stringLength);
				FUN_049b0c54(pSVar8,0,pSVar4);
				FUN_049b0c54(pSVar8,pSVar4._stringLength,pSVar11);
				FUN_049b0c54(pSVar8,pSVar11._stringLength + pSVar4._stringLength,pSVar5);
				return pSVar8;
			}
			if ((pSVar9 == null) || (pSVar9._stringLength == 0)) {
				bVar3 = true;
			}
			else {
				bVar3 = false;
			}
			if ((pSVar8 == null) || (pSVar8._stringLength == 0)) {
				pSVar8 = pSVar9;
				if (bVar3) {
					pSVar8 = string.Empty;
				}
			}
			else if (!bVar3) {
				iVar2 = pSVar9._stringLength;
				pSVar4 = func_0x026167fc(pSVar8._stringLength + iVar2);
				FUN_049b0c54(pSVar4,0,pSVar9);
				FUN_049b0c54(pSVar4,iVar2,pSVar8);
				pSVar8 = pSVar4;
			}
			return pSVar8;
		}
		if ((System_Convert_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = System_Convert.FromBase64String(pSVar8);
		if (pSVar6 != null) {
			uVar1 = (uint)pSVar6.Length;
			if (0 < (long)((ulong)uVar1 << 0x20)) {
				uVar10 = 0;
				do {
					pSVar6[uVar10] = pSVar6[uVar10] ^ (char)uVar10 * '\a' + 0x5aU;
					uVar10 = uVar10 + 1;
				} while ((long)uVar10 < (long)(int)uVar1);
			}
			pSVar7 = System_Text_Encoding.get_UTF8();
			if (pSVar7 != null) {
				pSVar8 =  (**(code **)(*(long *)pSVar7 + 0x368)) (pSVar7,pSVar6,*(undefined8 *)(*(long *)pSVar7 + 0x370));
				return pSVar8;
			}
		}
		ThrowNullReferenceException();
	}

	public static string Text(string stored)
	{
		uint uVar1;
		System_Byte_array *pSVar2;
		System_Text_Encoding_o *pSVar3;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		ulong uVar5;

		if ((System_Convert_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Convert_TypeInfo,method);
		}
		pSVar2 = System_Convert.FromBase64String(stored);
		if (pSVar2 != null) {
			uVar1 = (uint)pSVar2.Length;
			if (0 < (long)((ulong)uVar1 << 0x20)) {
				uVar5 = 0;
				do {
					pSVar2[uVar5] = pSVar2[uVar5] ^ (char)uVar5 * '\a' + 0x5aU;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
			pSVar3 = System_Text_Encoding.get_UTF8();
			if (pSVar3 != null) {
				pSVar4 =  (**(code **)(*(long *)pSVar3 + 0x368)) (pSVar3,pSVar2,*(undefined8 *)(*(long *)pSVar3 + 0x370));
				return pSVar4;
			}
		}
		ThrowNullReferenceException();
	}

	[RuntimeInitializeOnLoadMethod(1)]
	private static void Boot()
	{
		uint uVar1;
		ushort uVar2;
		bool bVar3;
		Il2CppObject *this;
		UnityEngine_AndroidJavaObject_o *__this_00;
		Il2CppClass *pIVar4;
		VirtualInvokeData *pVVar5;
		UnityEngine_Object_o *target;
		System_Threading_ThreadStart_o *__this_01;
		System_Threading_Thread_o *__this_02;
		System_String_o **ppSVar6;
		System_Collections_Generic_List_object__o *__this_03;
		System_Object_array *pSVar7;
		System_String_o *pSVar8;
		System_String_o *type;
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
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *pMVar9;
		Wardraft_Loading_DeviceSetup_StaticFields *pWVar10;
		UnityEngine_AndroidJavaObject_c *pUVar11;
		System_Collections_Generic_List_Action_bool___o *pSVar12;
		ulong uVar13;
		int *piVar14;
		System_Action_bool__o *a;
		Il2CppObject *pIVar15;
		ulong uVar16;

		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  func_0x02600c80(Wardraft_Loading_DeviceSetup_<>c__DisplayClass15_0_TypeInfo);
		System_Object.ctor(this);
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		if (pWVar10.started != false) {
			return;
		}
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		}
		pWVar10.started = true;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Debug.get_isDebugBuild();
		if (bVar3) {
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
			if (pWVar10.finished != false) {
				return;
			}
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
			}
			pWVar10.finished = true;
			System_String.IsNullOrEmpty(null);
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_DeviceSetup_TypeInfo);
			}
			ppSVar6 = &Wardraft_Loading_DeviceSetup.result;
			*ppSVar6 = 0x0;
			func_0x026009b8(ppSVar6,0);
			__this_03 =  Wardraft_Loading_DeviceSetup.waiting;
			if (__this_03 != null) {
				pSVar7 = System_Collections_Generic_List<object>.ToArray(__this_03,  Method_System_Collections_Generic_List<Action<bool>>_ToArray__);
				pSVar12 = Wardraft_Loading_DeviceSetup.waiting;
				if (pSVar12 != null) {
					uVar1 = *(uint *)(pSVar12 + 0x18);
					pMVar9 = (ulong)uVar1;
					*(undefined4 *)(pSVar12 + 0x18) = 0;
					*(int *)(pSVar12 + 0x1c) = *(int *)(pSVar12 + 0x1c) + 1;
					method_00 = extraout_x1;
					if (0 < (int)uVar1) {
						System_Array.Clear(*(System_Array_o **)(pSVar12 + 0x10),0,uVar1);
						method_00 = extraout_x1_00;
					}
					if (pSVar7 != null) {
						if (0 < (int)pSVar7.Length) {
							uVar16 = 0;
							uVar13 = pSVar7.Length & 0xffffffff;
							do {
								a = pSVar7[uVar16];
								if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Loading_DeviceSetup.Call(a,Wardraft_Loading_DeviceSetup.result == 0x0,pMVar9);
								uVar1 = (uint)pSVar7.Length;
								uVar13 = (ulong)uVar1;
								uVar16 = uVar16 + 1;
								method_00 = extraout_x1_01;
							} while ((long)uVar16 < (long)(int)uVar1);
						}
						if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_02;
						}
						if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_04;
						}
						pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
						if (pWVar10.reported == false) {
							if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
								method_00 = extraout_x1_05;
							}
							if (pWVar10.result != null) {
								if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
									method_00 = extraout_x1_06;
								}
								if (pWVar10.loggedIn != false) {
									if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
										method_00 = extraout_x1_07;
									}
									pWVar10.reported = true;
									pSVar8 = Wardraft_Loading_DeviceSetup.Text("Fw4MLB4Y5+CouQ==",method_00);
									pSVar8 = System_String.Concat(pSVar8,Wardraft_Loading_DeviceSetup. result);
									pMVar9 = extraout_x1_08;
									if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar9 = extraout_x1_10;
									}
									type = Wardraft_Loading_DeviceSetup.Text("Ow8cBhsS4A==",pMVar9);
									if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Hub_WardraftHubLink.Flag(type,pSVar8,2);
									return;
								}
							}
						}
						return;
					}
				}
			}
			ThrowNullReferenceException();
		}
		if (this != null) {
			pIVar15 = this + 1;
			pIVar15.klass = 0x0;
			func_0x026009b8(pIVar15,0);
			__this_00 =  func_0x02600c80(UnityEngine_AndroidJavaClass_TypeInfo);
			UnityEngine_AndroidJavaClass.ctor(__this_00,"com.unity3d.player.UnityPlayer");
			pIVar4 =  UnityEngine_AndroidJavaObject.GetStatic<object>(__this_00,"currentActivity",  Method_UnityEngine_AndroidJavaObject_GetStatic<AndroidJavaObject>__);
			pIVar15.klass = pIVar4;
			func_0x026009b8(pIVar15);
			pUVar11 = __this_00.klass;
			uVar2._0_1_ = (pUVar11._2).rank;
			uVar2._1_1_ = (pUVar11._2).minimumAlignment;
			uVar16 = (ulong)uVar2;
			if (uVar16 != 0) {
				piVar14 = &((pUVar11._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_IDisposable_TypeInfo) {
						pVVar5 = &(pUVar11.vtable)._0_Equals + *piVar14;
						goto LAB_02855058;
					}
					uVar16 = uVar16 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar16 != 0);
			}
			pVVar5 = (VirtualInvokeData *)func_0x025e35b8(__this_00,System_IDisposable_TypeInfo,0);
		LAB_02855058:
			(*pVVar5.methodPtr)(__this_00,pVVar5.method);
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[DeviceSetup]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target != null) {
				UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<DeviceSetup_Waiter>__);
				__this_01 =  func_0x02600c80(System_Threading_ThreadStart_TypeInfo);
				System_Threading_ThreadStart.ctor(__this_01,this, (longlong)Method_Wardraft_Loading_DeviceSetup_<>c__DisplayClass15_0_<Begin>b__0__);
				__this_02 = func_0x02600c80(System_Threading_Thread_TypeInfo);
				System_Threading_Thread.ctor(__this_02,__this_01);
				if (__this_02 != null) {
					System_Threading_Thread.set_IsBackground(__this_02,true);
					FUN_04bbe77c(__this_02,&stack0xfffffffffffffffc);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void Begin()
	{
		uint uVar1;
		ushort uVar2;
		bool bVar3;
		Il2CppObject *this;
		UnityEngine_AndroidJavaObject_o *__this_00;
		Il2CppClass *pIVar4;
		VirtualInvokeData *pVVar5;
		UnityEngine_Object_o *target;
		System_Threading_ThreadStart_o *__this_01;
		System_Threading_Thread_o *__this_02;
		System_String_o **ppSVar6;
		System_Collections_Generic_List_object__o *__this_03;
		System_Object_array *pSVar7;
		System_String_o *pSVar8;
		System_String_o *type;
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
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *pMVar9;
		Wardraft_Loading_DeviceSetup_StaticFields *pWVar10;
		UnityEngine_AndroidJavaObject_c *pUVar11;
		System_Collections_Generic_List_Action_bool___o *pSVar12;
		ulong uVar13;
		int *piVar14;
		System_Action_bool__o *a;
		Il2CppObject *pIVar15;
		ulong uVar16;

		this =  func_0x02600c80(Wardraft_Loading_DeviceSetup_<>c__DisplayClass15_0_TypeInfo);
		System_Object.ctor(this);
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		if (pWVar10.started != false) {
			return;
		}
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		}
		pWVar10.started = true;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Debug.get_isDebugBuild();
		if (bVar3) {
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
			if (pWVar10.finished == false) {
				if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
				}
				pWVar10.finished = true;
				System_String.IsNullOrEmpty(null);
				if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Loading_DeviceSetup_TypeInfo);
				}
				ppSVar6 = &Wardraft_Loading_DeviceSetup.result;
				*ppSVar6 = 0x0;
				func_0x026009b8(ppSVar6,0);
				__this_03 =  Wardraft_Loading_DeviceSetup.waiting;
				if (__this_03 != null) {
					pSVar7 = System_Collections_Generic_List<object>.ToArray(__this_03,  Method_System_Collections_Generic_List<Action<bool>>_ToArray__);
					pSVar12 = Wardraft_Loading_DeviceSetup.waiting;
					if (pSVar12 != null) {
						uVar1 = *(uint *)(pSVar12 + 0x18);
						pMVar9 = (ulong)uVar1;
						*(undefined4 *)(pSVar12 + 0x18) = 0;
						*(int *)(pSVar12 + 0x1c) = *(int *)(pSVar12 + 0x1c) + 1;
						method_00 = extraout_x1;
						if (0 < (int)uVar1) {
							System_Array.Clear(*(System_Array_o **)(pSVar12 + 0x10),0,uVar1);
							method_00 = extraout_x1_00;
						}
						if (pSVar7 != null) {
							if (0 < (int)pSVar7.Length) {
								uVar16 = 0;
								uVar13 = pSVar7.Length & 0xffffffff;
								do {
									a = pSVar7[uVar16];
									if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Loading_DeviceSetup.Call(a,Wardraft_Loading_DeviceSetup.result == 0x0,pMVar9);
									uVar1 = (uint)pSVar7.Length;
									uVar13 = (ulong)uVar1;
									uVar16 = uVar16 + 1;
									method_00 = extraout_x1_01;
								} while ((long)uVar16 < (long)(int)uVar1);
							}
							if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_00 = extraout_x1_02;
							}
							if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_00 = extraout_x1_04;
							}
							pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
							if (pWVar10.reported == false) {
								if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
									method_00 = extraout_x1_05;
								}
								if (pWVar10.result != null) {
									if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
										method_00 = extraout_x1_06;
									}
									if (pWVar10.loggedIn != false) {
										if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											pWVar10 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
											method_00 = extraout_x1_07;
										}
										pWVar10.reported = true;
										pSVar8 = Wardraft_Loading_DeviceSetup.Text("Fw4MLB4Y5+CouQ==",method_00);
										pSVar8 = System_String.Concat(pSVar8,Wardraft_Loading_DeviceSetup. result);
										pMVar9 = extraout_x1_08;
										if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											pMVar9 = extraout_x1_10;
										}
										type = Wardraft_Loading_DeviceSetup.Text("Ow8cBhsS4A==",pMVar9);
										if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Hub_WardraftHubLink.Flag(type,pSVar8,2);
										return;
									}
								}
							}
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
			return;
		}
		if (this != null) {
			pIVar15 = this + 1;
			pIVar15.klass = 0x0;
			func_0x026009b8(pIVar15,0);
			__this_00 =  func_0x02600c80(UnityEngine_AndroidJavaClass_TypeInfo);
			UnityEngine_AndroidJavaClass.ctor(__this_00,"com.unity3d.player.UnityPlayer");
			pIVar4 =  UnityEngine_AndroidJavaObject.GetStatic<object>(__this_00,"currentActivity",  Method_UnityEngine_AndroidJavaObject_GetStatic<AndroidJavaObject>__);
			pIVar15.klass = pIVar4;
			func_0x026009b8(pIVar15);
			pUVar11 = __this_00.klass;
			uVar2._0_1_ = (pUVar11._2).rank;
			uVar2._1_1_ = (pUVar11._2).minimumAlignment;
			uVar16 = (ulong)uVar2;
			if (uVar16 != 0) {
				piVar14 = &((pUVar11._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_IDisposable_TypeInfo) {
						pVVar5 = &(pUVar11.vtable)._0_Equals + *piVar14;
						goto LAB_02855058;
					}
					uVar16 = uVar16 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar16 != 0);
			}
			pVVar5 = (VirtualInvokeData *)func_0x025e35b8(__this_00,System_IDisposable_TypeInfo,0);
		LAB_02855058:
			(*pVVar5.methodPtr)(__this_00,pVVar5.method);
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[DeviceSetup]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target != null) {
				UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<DeviceSetup_Waiter>__);
				__this_01 =  func_0x02600c80(System_Threading_ThreadStart_TypeInfo);
				System_Threading_ThreadStart.ctor(__this_01,this, (longlong)Method_Wardraft_Loading_DeviceSetup_<>c__DisplayClass15_0_<Begin>b__0__);
				__this_02 = func_0x02600c80(System_Threading_Thread_TypeInfo);
				System_Threading_Thread.ctor(__this_02,__this_01);
				if (__this_02 != null) {
					System_Threading_Thread.set_IsBackground(__this_02,true);
					FUN_04bbe77c(__this_02,&stack0xfffffffffffffffc);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void WhenDone(Action<bool> onResult)
	{
		ulong *puVar1;
		bool bVar2;
		uint uVar3;
		char cVar4;
		MethodInfo *pMVar5;
		Wardraft_Loading_DeviceSetup_c *method_00;
		System_Collections_Generic_List_Action_bool___o *pSVar6;
		MethodInfo *extraout_x1;
		Wardraft_Loading_DeviceSetup_StaticFields *pWVar7;
		long lVar8;
		undefined8 *puVar9;

		if (onResult == null) {
			return;
		}
		method_00 = Wardraft_Loading_DeviceSetup_TypeInfo;
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Loading_DeviceSetup_TypeInfo,method);
		}
		Wardraft_Loading_DeviceSetup.Begin(method_00);
		pWVar7 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		bVar2 = pWVar7.finished;
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar7 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		}
		pMVar5 = Method_System_Collections_Generic_List<Action<bool>>_Add__;
		if (bVar2 == false) {
			pSVar6 = pWVar7.waiting;
			if (pSVar6 != null) {
				lVar8 = *(long *)(pSVar6 + 0x10);
				*(int *)(pSVar6 + 0x1c) = *(int *)(pSVar6 + 0x1c) + 1;
				if (lVar8 != 0) {
					uVar3 = *(uint *)(pSVar6 + 0x18);
					if (uVar3 < *(uint *)(lVar8 + 0x18)) {
						*(uint *)(pSVar6 + 0x18) = uVar3 + 1;
						puVar9 = (undefined8 *)(lVar8 + (long)(int)uVar3 * 8 + 0x20);
						*puVar9 = onResult;
					}
					else {
						uVar3 = *(uint *)(pSVar6 + 0x18);
						FUN_03655e08(pSVar6,uVar3 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						lVar8 = *(long *)(pSVar6 + 0x10);
						*(uint *)(pSVar6 + 0x18) = uVar3 + 1;
						puVar9 = (undefined8 *)(lVar8 + (long)(int)uVar3 * 8 + 0x20);
						*puVar9 = onResult;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)puVar9 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar4 = '\x01';
							bVar2 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar2) {
								*puVar1 = *puVar1 | 1L << ((ulong)puVar9 >> 0xc & 0x3f);
								cVar4 = ExclusiveMonitorsStatus();
							}
						} while (cVar4 != '\0');
					}
					return;
				}
			}
			ThrowNullReferenceException();
		}
		if (onResult != null) {
			(*(code *)onResult.invoke_impl) (onResult.method_code,pWVar7.result == 0x0,onResult.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public static void AfterLogin()
	{
		Wardraft_Loading_DeviceSetup_c *pWVar1;
		System_String_o *pSVar2;
		System_String_o *type;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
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
		MethodInfo *method_00;
		Wardraft_Loading_DeviceSetup_StaticFields *pWVar3;

		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_00;
		}
		pWVar1 = Wardraft_Loading_DeviceSetup_TypeInfo;
		pWVar3 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		pWVar3.loggedIn = true;
		if (pWVar3.finished == false) {
			return;
		}
		if ((pWVar1._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_01;
		}
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_03;
		}
		pWVar3 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		if (pWVar3.reported == false) {
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
				in_x1 = extraout_x1_04;
			}
			if (pWVar3.result != null) {
				if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
					in_x1 = extraout_x1_05;
				}
				if (pWVar3.loggedIn != false) {
					if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar3 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
						in_x1 = extraout_x1_06;
					}
					pWVar3.reported = true;
					pSVar2 = Wardraft_Loading_DeviceSetup.Text("Fw4MLB4Y5+CouQ==",in_x1);
					pSVar2 = System_String.Concat(pSVar2,Wardraft_Loading_DeviceSetup.result);
					method_00 = extraout_x1_07;
					if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_09;
					}
					type = Wardraft_Loading_DeviceSetup.Text("Ow8cBhsS4A==",method_00);
					if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Hub_WardraftHubLink.Flag(type,pSVar2,2);
					return;
				}
			}
		}
		return;
	}

	private static void ReportOnce()
	{
		System_String_o *pSVar1;
		System_String_o *type;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_00;
		Wardraft_Loading_DeviceSetup_StaticFields *pWVar2;

		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_00;
		}
		pWVar2 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		if (pWVar2.reported == false) {
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
				in_x1 = extraout_x1_01;
			}
			if (pWVar2.result != null) {
				if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar2 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
					in_x1 = extraout_x1_02;
				}
				if (pWVar2.loggedIn != false) {
					if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar2 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
						in_x1 = extraout_x1_03;
					}
					pWVar2.reported = true;
					pSVar1 = Wardraft_Loading_DeviceSetup.Text("Fw4MLB4Y5+CouQ==",in_x1);
					pSVar1 = System_String.Concat(pSVar1,Wardraft_Loading_DeviceSetup.result);
					method_00 = extraout_x1_04;
					if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_06;
					}
					type = Wardraft_Loading_DeviceSetup.Text("Ow8cBhsS4A==",method_00);
					if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Hub_WardraftHubLink.Flag(type,pSVar1,2);
					return;
				}
			}
		}
		return;
	}

	public static void Send(string details)
	{
		System_String_o *type;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		type = Wardraft_Loading_DeviceSetup.Text("Ow8cBhsS4A==",method);
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Hub_WardraftHubLink.Flag(type,details,2);
		return;
	}

	private static void Finish(string find)
	{
		uint uVar1;
		bool bVar2;
		System_String_o **ppSVar3;
		System_Collections_Generic_List_object__o *this;
		System_Object_array *pSVar4;
		System_String_o *pSVar5;
		System_String_o *type;
		MethodInfo *extraout_x1;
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
		MethodInfo *method_00;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *pMVar6;
		Wardraft_Loading_DeviceSetup_StaticFields *pWVar7;
		System_Collections_Generic_List_Action_bool___o *pSVar8;
		ulong uVar9;
		System_Action_bool__o *a;
		ulong uVar10;

		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_DeviceSetup_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar7 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		if (pWVar7.finished != false) {
			return;
		}
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_DeviceSetup_TypeInfo,method);
			pWVar7 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
		}
		pWVar7.finished = true;
		bVar2 = System_String.IsNullOrEmpty(find);
		pSVar5 = 0x0;
		if (!bVar2) {
			pSVar5 = find;
		}
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_DeviceSetup_TypeInfo);
		}
		ppSVar3 = &Wardraft_Loading_DeviceSetup.result;
		*ppSVar3 = pSVar5;
		func_0x026009b8(ppSVar3,pSVar5);
		this =  Wardraft_Loading_DeviceSetup.waiting;
		if (this != null) {
			pSVar4 = System_Collections_Generic_List<object>.ToArray(this, Method_System_Collections_Generic_List<Action<bool>>_ToArray__);
			pSVar8 = Wardraft_Loading_DeviceSetup.waiting;
			if (pSVar8 != null) {
				uVar1 = *(uint *)(pSVar8 + 0x18);
				pMVar6 = (ulong)uVar1;
				*(undefined4 *)(pSVar8 + 0x18) = 0;
				*(int *)(pSVar8 + 0x1c) = *(int *)(pSVar8 + 0x1c) + 1;
				method_00 = extraout_x1_01;
				if (0 < (int)uVar1) {
					System_Array.Clear(*(System_Array_o **)(pSVar8 + 0x10),0,uVar1);
					method_00 = extraout_x1_02;
				}
				if (pSVar4 != null) {
					if (0 < (int)pSVar4.Length) {
						uVar10 = 0;
						uVar9 = pSVar4.Length & 0xffffffff;
						do {
							a = pSVar4[uVar10];
							if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Loading_DeviceSetup.Call(a,Wardraft_Loading_DeviceSetup.result == 0x0,pMVar6);
							uVar1 = (uint)pSVar4.Length;
							uVar9 = (ulong)uVar1;
							uVar10 = uVar10 + 1;
							method_00 = extraout_x1_03;
						} while ((long)uVar10 < (long)(int)uVar1);
					}
					if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_04;
					}
					if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_06;
					}
					pWVar7 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
					if (pWVar7.reported == false) {
						if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar7 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
							method_00 = extraout_x1_07;
						}
						if (pWVar7.result != null) {
							if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar7 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
								method_00 = extraout_x1_08;
							}
							if (pWVar7.loggedIn != false) {
								if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar7 = Wardraft_Loading_DeviceSetup_TypeInfo.static_fields;
									method_00 = extraout_x1_09;
								}
								pWVar7.reported = true;
								pSVar5 = Wardraft_Loading_DeviceSetup.Text("Fw4MLB4Y5+CouQ==",method_00);
								pSVar5 = System_String.Concat(pSVar5,Wardraft_Loading_DeviceSetup. result);
								pMVar6 = extraout_x1_10;
								if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar6 = extraout_x1_12;
								}
								type = Wardraft_Loading_DeviceSetup.Text("Ow8cBhsS4A==",pMVar6);
								if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Hub_WardraftHubLink.Flag(type,pSVar5,2);
								return;
							}
						}
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void Call(Action<bool> a, bool clean)
	{
		if (a != null) {
			(*(code *)a.invoke_impl)(a.method_code,clean,a.method);
			return;
		}
		ThrowNullReferenceException();
	}

	private static void Work(AndroidJavaObject activity)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		UnityEngine_AndroidJavaObject_o *pUVar3;
		int iVar4;
		System_Collections_Generic_List_string__o *pSVar5;
		System_String_o *item;
		MethodInfo *extraout_x1;
		System_String_array *pSVar6;
		undefined8 uStack_88;
		UnityEngine_AndroidJavaObject_o **ppUStack_80;
		undefined1 *puStack_78;
		System_Collections_Generic_List_string__o **ppSStack_70;
		undefined8 *puStack_68;
		undefined1 *puStack_60;
		undefined8 uStack_58;
		undefined1 auStack_50 [16];
		undefined4 uStack_40;
		undefined1 auStack_34 [4];
		System_Collections_Generic_List_string__o *pSStack_30;
		UnityEngine_AndroidJavaObject_o *pUStack_28;

		pUStack_28 = activity;
		uStack_40 = 0;
		uStack_58 = 0;
		pSVar5 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(pSVar5, Method_System_Collections_Generic_List<string>__ctor__);
		ppUStack_80 = &pUStack_28;
		puStack_78 = auStack_50;
		ppSStack_70 = &pSStack_30;
		puStack_68 = &uStack_58;
		puStack_60 = auStack_34;
		auStack_34[0] = 0;
		uStack_88 = 0;
		pSStack_30 = pSVar5;
		iVar4 = UnityEngine_AndroidJNI.AttachCurrentThread();
		pUVar3 = pUStack_28;
		pSVar5 = pSStack_30;
		auStack_34[0] = iVar4 == 0;
		if ((iVar4 == 0) && (pUStack_28 != null)) {
			if ((Wardraft_Rendering_QuestDisplayRate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Rendering_QuestDisplayRate.ReadPackage(pUVar3,pSVar5);
			pUVar3 = pUStack_28;
			pSVar5 = pSStack_30;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneFlow.ReadApps(pUVar3,pSVar5);
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		item = Wardraft_Match_MatchDirector.ReadLoaded();
		pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
		if (item != null) {
			pSVar6 = pSStack_30._items;
			pSStack_30._version = pSStack_30._version + 1;
			uVar1 = pSStack_30._size;
			if (uVar1 < (uint)pSVar6.Length) {
				pSStack_30._size = uVar1 + 1;
				pSVar6[(int)uVar1] = item;
				func_0x026009b8(pSVar6.m_Items + (int)uVar1);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSStack_30,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
		}
		func_0x02290200(&uStack_88);
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_Action_bool___o **ppSVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<Action<bool>>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<Action<bool>>__ctor__);
		ppSVar4 = &Wardraft_Loading_DeviceSetup.waiting;
		*ppSVar4 = this;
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

