// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class FireSystem.Patch // TypeDefIndex: 1668
{
	// Fields
	public CombatNetwork core; // 0x10
	public Vector3 center; // 0x18
	public Vector3 normal; // 0x24
	public int thrower; // 0x30
	public float start; // 0x34
	public FirePatchFx fx; // 0x38
	public float radiusScale; // 0x40

	// Properties
	public float Age { get; }

	// Methods

	public float get_Age()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_time();
		return fVar1 - this.start;
	}

	public void .ctor()
	{
		this.radiusScale = 1.0;
		return;
	}
}

// Namespace: 
public sealed class FireSystem.PatchFilter : MulticastDelegate // TypeDefIndex: 1669
{
	// Methods

	public void .ctor(object object, IntPtr method)
	{
		char cVar1;
		ulong uVar2;
		undefined8 uVar3;
		longlong lVar4;
		undefined *puVar5;

		lVar4 = *(longlong *)(method + 8);
		this.method = method;
		this.method_ptr = lVar4;
		this.m_target = object;
		func_0x026009b8();
		cVar1 = *(char *)(method + 0x52);
		this.method_code = (longlong)this;
		uVar2 = func_0x02600af4(method);
		if ((uVar2 & 1) == 0) {
			if (cVar1 != '\x02') {
				if (object == null) {
					uVar3 = func_0x02600ca4(0,&UNK_0118131d /* constant table: int[] {1701602628, 1702125927, 544175136, 1763733089} */);
					FUN_02600b5c(uVar3,0);
				}
				goto LAB_02bf6a28;
			}
			puVar5 = &UNK_02293c70 /* constant table: int[] {-113244155, -1442774048, -1442708511, -1442642974} */;
		}
		else {
			if (cVar1 != '\x03') {
		LAB_02bf6a28:
				this.invoke_impl = this.method_ptr;
				this.method_code = (longlong)this.m_target;
				goto LAB_02bf6a38;
			}
			puVar5 = &UNK_02293c88 /* constant table: int[] {-113244155, -1442774048, -1442708511, -1442642974} */;
		}
		this.invoke_impl = (longlong)puVar5;
		LAB_02bf6a38:
		this.extra_arg = (longlong)&UNK_02293c10 /* constant table: int[] {-1447206914, -1459529738, -1459466252, -113230840} */;
		return;
	}

	public virtual void Invoke(ref Vector3 center, ref Vector3 normal, ref float radius)
	{
		(*(code *)this.invoke_impl)(this.method_code);
		return;
	}

	public virtual IAsyncResult BeginInvoke(ref Vector3 center, ref Vector3 normal, ref float radius, AsyncCallback callback, object object)
	{
		System_IAsyncResult_o *pSVar1;
		undefined8 uStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;

		uStack_58 = 0;
		uStack_70 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,center);
		uStack_68 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,normal);
		uStack_60 = func_0x02600b74(float_TypeInfo,radius);
		pSVar1 = func_0x026009c8(this,&uStack_70,callback,object);
		return pSVar1;
	}

	public virtual void EndInvoke(ref Vector3 center, ref Vector3 normal, ref float radius, IAsyncResult result)
	{
		UnityEngine_Vector3_o *pUStack_28;
		UnityEngine_Vector3_o *pUStack_20;
		float *pfStack_18;

		pUStack_28 = center;
		pUStack_20 = normal;
		pfStack_18 = radius;
		func_0x026009cc(result,&pUStack_28);
		return;
	}
}

// Namespace: 
private sealed class FireSystem.Burner // TypeDefIndex: 1670
{
	// Fields
	public float burnUntil; // 0x10
	public float acc; // 0x14
	public float nextTick; // 0x18
	public int thrower; // 0x1C
	public Vector3 origin; // 0x20
	public bool inFire; // 0x2C
	public float totalTaken; // 0x30

	// Methods

	public void .ctor()
	{
		this.burnUntil = -1.0;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class FireSystem.<>c // TypeDefIndex: 1671
{
	// Fields
	public static readonly FireSystem.<>c <>9; // 0x0
	public static Func<FirePatchFx, float> <>9__17_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_FireSystem___c_o *this;
		Wardraft_Combat_FireSystem___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Combat_FireSystem_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Combat_FireSystem_<>c.__9 = this;
		pWVar4 = Wardraft_Combat_FireSystem_<>c_TypeInfo.static_fields;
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

	internal float <Light>b__17_0(FirePatchFx f)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_Object_o *x;
		float fVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 =  Wardraft_Combat_FireSystem.patches;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,__this_00,  Method_System_Collections_Generic_List<FireSystem_Patch>_GetEnumerator__);
		do {
			bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<FireSystem_Patch>_MoveNext__);
			pIVar1 = SStack_58._current;
			if (!bVar2) {
				fVar3 = 0.0;
				goto LAB_02bf6d18;
			}
			x = SStack_58._current[3].monitor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,f);
		} while (!bVar2);
		fVar3 = UnityEngine_Time.get_time();
		fVar3 = fVar3 - *(float *)((long)&pIVar1[3].klass + 4);
		LAB_02bf6d18:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<FireSystem_Patch>_Dispose__);
		return fVar3;
	}
}

// Namespace: Wardraft.Combat
public static class FireSystem // TypeDefIndex: 1672
{
	// Fields
	[CompilerGenerated]
	private static FireSystem.PatchFilter Filter; // 0x0
	private static readonly List<FireSystem.Patch> patches; // 0x8
	private static readonly Dictionary<CombatNetwork, FireSystem.Burner> burners; // 0x10
	private static readonly Vector3[] samples; // 0x18
	public static float LegLength; // 0x20

	// Properties
	public static IReadOnlyList<FireSystem.Patch> Patches { get; }
	private static ExplosiveSettings S { get; }

	// Methods

	[CompilerGenerated]
	public static void add_Filter(FireSystem.PatchFilter value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		Wardraft_Combat_FireSystem_PatchFilter_o *pWVar3;
		MethodInfo *extraout_x1;
		Wardraft_Combat_FireSystem_PatchFilter_o *a;

		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
		}
		a = Wardraft_Combat_FireSystem.Filter;
		do {
			pSVar2 = System_Delegate.Combine(a,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != Wardraft_Combat_FireSystem_PatchFilter_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 =  func_0x025c3720(Wardraft_Combat_FireSystem_TypeInfo.static_fields,pSVar2,a);
			bVar1 = a != pWVar3;
			a = pWVar3;
		} while (bVar1);
		return;
	}

	[CompilerGenerated]
	public static void remove_Filter(FireSystem.PatchFilter value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		Wardraft_Combat_FireSystem_PatchFilter_o *pWVar3;
		MethodInfo *extraout_x1;
		Wardraft_Combat_FireSystem_PatchFilter_o *source;

		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
		}
		source = Wardraft_Combat_FireSystem.Filter;
		do {
			pSVar2 = System_Delegate.Remove(source,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != Wardraft_Combat_FireSystem_PatchFilter_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 =  func_0x025c3720(Wardraft_Combat_FireSystem_TypeInfo.static_fields,pSVar2,source);
			bVar1 = source != pWVar3;
			source = pWVar3;
		} while (bVar1);
		return;
	}

	public static IReadOnlyList<FireSystem.Patch> get_Patches()
	{
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_Combat_FireSystem.patches;
	}

	private static ExplosiveSettings get_S()
	{
		bool bVar1;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar2;

		pWVar2 = Wardraft_Weapons_ExplosiveSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("ExplosiveSettings", Method_UnityEngine_Resources_Load<ExplosiveSettings>__);
			Wardraft_Weapons_ExplosiveSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Weapons_ExplosiveSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Weapons_ExplosiveSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<ExplosiveSettings>__);
				Wardraft_Weapons_ExplosiveSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Weapons_ExplosiveSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Weapons_ExplosiveSettings.cached;
	}

	public static void Attach(CombatNetwork core)
	{
		uint uVar1;
		bool bVar2;
		uint uVar3;
		System_Collections_Generic_Dictionary_object__object__o *this;
		Il2CppObject *__this_00;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		long lVar5;
		long lVar6;
		uint uVar7;
		long lVar8;
		undefined8 uVar9;
		long lVar10;
		ulong uVar11;
		int *piVar12;
		uint uVar13;
		System_Collections_Generic_Dictionary_CombatNetwork__FireSystem_Burner__o *pSVar14;
		long *plVar15;
		long lVar16;
		int *piVar17;
		int iVar18;

		if (core == null) {
			return;
		}
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
		}
		this =  Wardraft_Combat_FireSystem.burners;
		if (this == null) {
		LAB_02bee9f4:
			ThrowNullReferenceException();
		}
		bVar2 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(this,core,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_ContainsKey__);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar14 = Wardraft_Combat_FireSystem.burners;
		__this_00 = func_0x02600c80(Wardraft_Combat_FireSystem_Burner_TypeInfo);
		*(undefined4 *)&__this_00[1].klass = 0xbf800000;
		System_Object.ctor(__this_00);
		if (pSVar14 == null) goto LAB_02bee9f4;
		lVar6 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_set_Item__ + 0x20) + 0xc0) + 0x100);
		if (core == null) {
			FUN_04b6142c(5);
		}
		*(int *)(pSVar14 + 0x2c) = *(int *)(pSVar14 + 0x2c) + 1;
		if (*(long *)(pSVar14 + 0x10) == 0) {
			FUN_0432a4a8(pSVar14,0,*(undefined8 *)(*(long *)(*(long *)(lVar6 + 0x20) + 0xc0) + 0x10));
		}
		plVar15 = *(long **)(pSVar14 + 0x30);
		lVar16 = *(long *)(pSVar14 + 0x18);
		if (plVar15 == (long *)0x0) {
			if (core == null) goto LAB_0432a9fc;
			uVar3 = (*(core.klass.vtable)._2_GetHashCode.methodPtr) (core,(core.klass.vtable)._2_GetHashCode.method);
		}
		else {
			lVar5 = *(long *)(*(long *)(*(long *)(lVar6 + 0x20) + 0xc0) + 8);
			if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
				lVar5 = func_0x025e34b4(lVar5);
			}
			lVar8 = *plVar15;
			uVar11 = (ulong)*(ushort *)(lVar8 + 0x12e);
			if (uVar11 != 0) {
				piVar17 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
				do {
					if (*(long *)(piVar17 + -2) == lVar5) {
						puVar4 = (undefined8 *)(lVar8 + (long)(*piVar17 + 1) * 0x10 + 0x138);
						goto LAB_0432a680;
					}
					uVar11 = uVar11 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar11 != 0);
			}
			puVar4 = (undefined8 *)func_0x025e35b8(plVar15,lVar5,1);
		LAB_0432a680:
			uVar3 = (*(code *)*puVar4)(plVar15,core,puVar4[1]);
		}
		lVar5 = *(long *)(pSVar14 + 0x10);
		if (lVar5 == 0) goto LAB_0432a9fc;
		uVar13 = *(uint *)(lVar5 + 0x18);
		uVar3 = uVar3 & 0x7fffffff;
		iVar18 = 0;
		if (uVar13 != 0) {
			iVar18 = (int)uVar3 / (int)uVar13;
		}
		uVar7 = uVar3 - iVar18 * uVar13;
		if (uVar7 < uVar13) {
			piVar17 = (int *)(lVar5 + (ulong)uVar7 * 4 + 0x20);
			uVar13 = *piVar17 - 1;
			if (plVar15 == (long *)0x0) {
				plVar15 = (long *)func_0x02d31dc0(*(undefined8 *) (*(long *)(*(long *)(lVar6 + 0x20) + 0xc0) + 0x18));
				if (lVar16 == 0) goto LAB_0432a9fc;
				uVar9 = *(undefined8 *)(lVar16 + 0x18);
				uVar7 = (uint)uVar9;
				if (uVar13 < uVar7) {
					iVar18 = 0;
					do {
						uVar7 = (uint)uVar9;
						lVar5 = (long)(int)uVar13;
						if (*(uint *)(lVar16 + (long)(int)uVar13 * 0x18 + 0x20) == uVar3) {
							if (plVar15 == (long *)0x0) goto LAB_0432a9fc;
							uVar11 = (**(code **)(*plVar15 + 0x1b8)) (plVar15,*(undefined8 *)(lVar16 + lVar5 * 0x18 + 0x28),core, *(undefined8 *)(*plVar15 + 0x1c0));
							if ((uVar11 & 1) != 0) {
								if (*(uint *)(lVar16 + 0x18) <= uVar13) goto LAB_0432a9f8;
								puVar4 = (undefined8 *)(lVar16 + lVar5 * 0x18 + 0x30);
								*puVar4 = __this_00;
								goto LAB_0432a9dc;
							}
							uVar7 = *(uint *)(lVar16 + 0x18);
						}
						if (uVar7 <= uVar13) goto LAB_0432a9f8;
						uVar13 = *(uint *)(lVar16 + lVar5 * 0x18 + 0x24);
						if ((int)uVar7 <= iVar18) {
							FUN_04b72008(0);
						}
						uVar9 = *(undefined8 *)(lVar16 + 0x18);
						iVar18 = iVar18 + 1;
						uVar7 = (uint)uVar9;
					} while (uVar13 < uVar7);
				}
			}
			else {
				if (lVar16 == 0) goto LAB_0432a9fc;
				uVar9 = *(undefined8 *)(lVar16 + 0x18);
				uVar7 = (uint)uVar9;
				if (uVar13 < uVar7) {
					iVar18 = 0;
					do {
						uVar7 = (uint)uVar9;
						lVar5 = (long)(int)uVar13;
						if (*(uint *)(lVar16 + (long)(int)uVar13 * 0x18 + 0x20) == uVar3) {
							lVar8 = *(long *)(*(long *)(*(long *)(lVar6 + 0x20) + 0xc0) + 8);
							uVar9 = *(undefined8 *)(lVar16 + lVar5 * 0x18 + 0x28);
							if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
								lVar8 = func_0x025e34b4(lVar8);
							}
							lVar10 = *plVar15;
							uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
							if (uVar11 != 0) {
								piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
								do {
									if (*(long *)(piVar12 + -2) == lVar8) {
										puVar4 = (undefined8 *)(lVar10 + (long)*piVar12 * 0x10 + 0x138);
										goto LAB_0432a768;
									}
									uVar11 = uVar11 - 1;
									piVar12 = piVar12 + 4;
								} while (uVar11 != 0);
							}
							puVar4 = (undefined8 *)func_0x025e35b8(plVar15,lVar8,0);
		LAB_0432a768:
							uVar11 = (*(code *)*puVar4)(plVar15,uVar9,core,puVar4[1]);
							if ((uVar11 & 1) != 0) {
								if (uVar13 < *(uint *)(lVar16 + 0x18)) {
									puVar4 = (undefined8 *)(lVar16 + lVar5 * 0x18 + 0x30);
									*puVar4 = __this_00;
		LAB_0432a9dc:
									func_0x026009b8(puVar4,__this_00);
									return;
								}
								goto LAB_0432a9f8;
							}
							uVar7 = *(uint *)(lVar16 + 0x18);
						}
						if (uVar7 <= uVar13) goto LAB_0432a9f8;
						uVar13 = *(uint *)(lVar16 + lVar5 * 0x18 + 0x24);
						if ((int)uVar7 <= iVar18) {
							FUN_04b72008(0);
						}
						uVar9 = *(undefined8 *)(lVar16 + 0x18);
						iVar18 = iVar18 + 1;
						uVar7 = (uint)uVar9;
					} while (uVar13 < uVar7);
				}
			}
			if (*(int *)(pSVar14 + 0x28) < 1) {
				uVar13 = *(uint *)(pSVar14 + 0x20);
				if (uVar13 == uVar7) {
					FUN_0432adb4(pSVar14,*(undefined8 *)(*(long *)(*(long *)(lVar6 + 0x20) + 0xc0) + 0x1a0));
					lVar6 = *(long *)(pSVar14 + 0x10);
					*(uint *)(pSVar14 + 0x20) = uVar13 + 1;
					if (lVar6 == 0) goto LAB_0432a9fc;
					uVar7 = *(uint *)(lVar6 + 0x18);
					iVar18 = 0;
					if (uVar7 != 0) {
						iVar18 = (int)uVar3 / (int)uVar7;
					}
					uVar1 = uVar3 - iVar18 * uVar7;
					if (uVar7 <= uVar1) goto LAB_0432a9f8;
					lVar16 = *(long *)(pSVar14 + 0x18);
					piVar17 = (int *)(lVar6 + (ulong)uVar1 * 4 + 0x20);
				}
				else {
					lVar16 = *(long *)(pSVar14 + 0x18);
					*(uint *)(pSVar14 + 0x20) = uVar13 + 1;
				}
				if (lVar16 == 0) {
		LAB_0432a9fc:
					ThrowNullReferenceException();
				}
				if (*(uint *)(lVar16 + 0x18) <= uVar13) goto LAB_0432a9f8;
				lVar6 = (long)(int)uVar13;
			}
			else {
				*(int *)(pSVar14 + 0x28) = *(int *)(pSVar14 + 0x28) + -1;
				uVar13 = *(uint *)(pSVar14 + 0x24);
				if (*(uint *)(lVar16 + 0x18) <= uVar13) goto LAB_0432a9f8;
				lVar6 = (long)(int)uVar13;
				*(undefined4 *)(pSVar14 + 0x24) = *(undefined4 *)(lVar16 + lVar6 * 0x18 + 0x24);
			}
			lVar16 = lVar16 + lVar6 * 0x18;
			*(uint *)(lVar16 + 0x20) = uVar3;
			*(int *)(lVar16 + 0x24) = *piVar17 + -1;
			*(undefined8 *)(lVar16 + 0x28) = core;
			func_0x026009b8((undefined8 *)(lVar16 + 0x28),core);
			*(undefined8 *)(lVar16 + 0x30) = __this_00;
			func_0x026009b8((undefined8 *)(lVar16 + 0x30),__this_00);
			*piVar17 = uVar13 + 1;
			return;
		}
		LAB_0432a9f8:
		ThrowIndexOutOfRangeException();
	}

	public static void Detach(CombatNetwork core)
	{
		int index;
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *this;
		System_Collections_Generic_List_object__o *pSVar2;
		Il2CppObject *pIVar3;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_FireSystem_Patch__o *pSVar4;
		UnityEngine_Object_o *x;
		int iVar5;

		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
		}
		this =  Wardraft_Combat_FireSystem.burners;
		if (this != null) {
			System_Collections_Generic_Dictionary<object,_object>.Remove(this,core,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_Remove__);
			pSVar4 = Wardraft_Combat_FireSystem.patches;
			if (pSVar4 != null) {
				iVar5 = *(int *)(pSVar4 + 0x18);
				if (-1 < iVar5 + -1) {
					iVar5 = iVar5 + -2;
					while( true ) {
						if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 =  Wardraft_Combat_FireSystem.patches;
						if (pSVar2 == null) goto LAB_02beed8c;
						index = iVar5 + 1;
						pIVar3 = System_Collections_Generic_List<object>.get_Item(pSVar2,index,  Method_System_Collections_Generic_List<FireSystem_Patch>_get_Item__);
						if (pIVar3 == null) goto LAB_02beed8c;
						if (pIVar3[1].klass == core) {
							if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar2 =  Wardraft_Combat_FireSystem.patches;
							if ((pSVar2 == null) || (pIVar3 = System_Collections_Generic_List<object>.get_Item(pSVar2,index,  Method_System_Collections_Generic_List<FireSystem_Patch>_get_Item__), pIVar3 == null)) goto LAB_02beed8c;
							x = pIVar3[3].monitor;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar1) {
								if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar2 =  Wardraft_Combat_FireSystem.patches;
								if (((pSVar2 == null) || (pIVar3 = System_Collections_Generic_List<object>.get_Item(pSVar2,index,  Method_System_Collections_Generic_List<FireSystem_Patch>_get_Item__), pIVar3 == null)) || (pIVar3[3].monitor == null)) goto LAB_02beed8c;
								Wardraft_Effects_FirePatchFx.End(pIVar3[3].monitor);
							}
							if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar2 =  Wardraft_Combat_FireSystem.patches;
							if (pSVar2 == null) goto LAB_02beed8c;
							System_Collections_Generic_List<object>.RemoveAt(pSVar2,index,  Method_System_Collections_Generic_List<FireSystem_Patch>_RemoveAt__);
						}
						if (iVar5 < 0) break;
						iVar5 = iVar5 + -1;
					}
				}
				return;
			}
		}
		LAB_02beed8c:
		ThrowNullReferenceException();
	}

	public static FireSystem.Patch Light(CombatNetwork core, Vector3 point, Vector3 normal, int thrower)
	{
		uint uVar1;
		UnityEngine_Vector3_o normal_00;
		UnityEngine_Vector3_o point_00;
		MethodInfo *pMVar2;
		bool bVar3;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar4;
		Wardraft_Combat_FireSystem_Patch_o *this;
		System_Func_FirePatchFx__float__o **ppSVar5;
		Wardraft_Effects_FirePatchFx_o *__this_00;
		System_Collections_Generic_List_object__o *pSVar6;
		Wardraft_Combat_FireSystem_PatchFilter_o *pWVar7;
		System_Object_array *pSVar8;
		System_Func_FirePatchFx__float__o *age;
		Wardraft_Combat_FireSystem___c_o *object;
		void **ppvVar9;
		UnityEngine_Object_o *x;
		float fVar10;
		float fireRadius;
		undefined8 unaff_d12;
		undefined8 unaff_d13;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		float fStack_70;
		float fStack_6c;
		float fStack_68;
		float fStack_60;
		float fStack_5c;
		float fStack_58;
		undefined4 uStack_54;

		fStack_60 = (float)unaff_d13;
		fStack_5c = (float)((ulong)unaff_d13 >> 0x20);
		fStack_58 = (float)unaff_d12;
		uStack_54 = (undefined4)((ulong)unaff_d12 >> 0x20);
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fStack_70 = normal.x;
		fStack_6c = normal.y;
		fStack_68 = normal.z;
		fStack_60 = point.x;
		fStack_5c = point.y;
		fStack_58 = point.z;
		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
		if (pWVar4 != null) {
			fVar10 = pWVar4.fireRadius * 1.0;
			pWVar7 = Wardraft_Combat_FireSystem.Filter;
			fireRadius = fVar10;
			if (pWVar7 != null) {
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_Combat_FireSystem.Filter;
					if (pWVar7 == null) goto LAB_02bf14a8;
				}
				(*(code *)pWVar7.invoke_impl) (pWVar7.method_code,&fStack_60,&fStack_70,&stack0xffffffffffffffbc,pWVar7.method);
				pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
				if (pWVar4 == null) goto LAB_02bf14a8;
				fireRadius = pWVar4.fireRadius;
				if (fVar10 <= pWVar4.fireRadius) {
					fireRadius = fVar10;
				}
				if (fVar10 < 0.05) {
					fireRadius = 0.05;
				}
			}
			this =  func_0x02600c80(Wardraft_Combat_FireSystem_Patch_TypeInfo);
			this.radiusScale = 1.0;
			System_Object.ctor(this);
			this.core = core;
			func_0x026009b8(&this.core,core);
			(this.center).z = fStack_58;
			(this.center).x = fStack_60;
			(this.center).y = fStack_5c;
			(this.normal).x = fStack_70;
			(this.normal).y = fStack_6c;
			(this.normal).z = fStack_68;
			this.thrower = thrower;
			fVar10 = UnityEngine_Time.get_time();
			this.start = fVar10;
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
			if (pWVar4 != null) {
				fVar10 = 1.0;
				if (0.0001 < pWVar4.fireRadius) {
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
					if (pWVar4 == null) goto LAB_02bf14a8;
					fVar10 = fireRadius / pWVar4.fireRadius;
				}
				this.radiusScale = fVar10;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_ExplosionSystem.Effects != false) {
					if ((Wardraft_Combat_FireSystem_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					age = Wardraft_Combat_FireSystem_<>c.__9__17_0;
					if (age == null) {
						if ((Wardraft_Combat_FireSystem_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						object = Wardraft_Combat_FireSystem_<>c.__9;
						age =  func_0x02600c80(System_Func<FirePatchFx,_float>_TypeInfo);
						System_Func<object,_float>.ctor(age,object, (longlong)Method_Wardraft_Combat_FireSystem_<>c_<Light>b__17_0__, 0x0);
						ppSVar5 = &Wardraft_Combat_FireSystem_<>c.__9__17_0;
						*ppSVar5 = age;
						func_0x026009b8(ppSVar5,age);
					}
					if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = Wardraft_Effects_ExplosivePools.NextFire(age);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar3) {
						if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar6 =  Wardraft_Combat_FireSystem.patches;
						if (pSVar6 == null) goto LAB_02bf14a8;
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,pSVar6,  Method_System_Collections_Generic_List<FireSystem_Patch>_GetEnumerator__);
						SStack_90._index = SStack_a8._index;
						SStack_90._version = SStack_a8._version;
						SStack_90._list = SStack_a8._list;
						SStack_90._current = SStack_a8._current;
						while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<FireSystem_Patch>_MoveNext__), bVar3) {
							ppvVar9 = &SStack_90._current[3].monitor;
							x = *ppvVar9;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(x,__this_00);
							if (bVar3) {
								*ppvVar9 = (void *)0x0;
								func_0x026009b8(ppvVar9,0);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<FireSystem_Patch>_Dispose__);
						if (__this_00 == null) goto LAB_02bf14a8;
						normal_00.y = fStack_6c;
						normal_00.x = fStack_70;
						normal_00.z = fStack_68;
						point_00.y = fStack_5c;
						point_00.x = fStack_60;
						point_00.z = fStack_58;
						Wardraft_Effects_FirePatchFx.Begin(__this_00,point_00,normal_00,fireRadius);
						this.fx = __this_00;
						func_0x026009b8(&this.fx,__this_00);
					}
				}
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar2 = Method_System_Collections_Generic_List<FireSystem_Patch>_Add__;
				pSVar6 =  Wardraft_Combat_FireSystem.patches;
				if (pSVar6 != null) {
					pSVar8 = pSVar6._items;
					pSVar6._version = pSVar6._version + 1;
					if (pSVar8 != null) {
						uVar1 = pSVar6._size;
						if (uVar1 < (uint)pSVar8.Length) {
							pSVar6._size = uVar1 + 1;
							pSVar8[(int)uVar1] = this;
							func_0x026009b8(pSVar8.m_Items + (int)uVar1,this);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar6,this, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						return this;
					}
				}
			}
		}
		LAB_02bf14a8:
		ThrowNullReferenceException();
	}

	public static FireSystem.Patch Light(CombatNetwork core, Vector3 point, Vector3 normal, int thrower, float scale)
	{
		uint uVar1;
		UnityEngine_Vector3_o normal_00;
		UnityEngine_Vector3_o point_00;
		MethodInfo *pMVar2;
		bool bVar3;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar4;
		Wardraft_Combat_FireSystem_Patch_o *this;
		System_Func_FirePatchFx__float__o **ppSVar5;
		Wardraft_Effects_FirePatchFx_o *__this_00;
		System_Collections_Generic_List_object__o *pSVar6;
		Wardraft_Combat_FireSystem_PatchFilter_o *pWVar7;
		System_Object_array *pSVar8;
		System_Func_FirePatchFx__float__o *age;
		Wardraft_Combat_FireSystem___c_o *object;
		void **ppvVar9;
		UnityEngine_Object_o *x;
		float fVar10;
		float fVar11;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		float fStack_70;
		float fStack_6c;
		float fStack_68;
		float fStack_60;
		float fStack_5c;
		float fStack_58;
		float fStack_44;

		fStack_68 = normal.z;
		fStack_6c = normal.y;
		fStack_70 = normal.x;
		fStack_58 = point.z;
		fStack_5c = point.y;
		fStack_60 = point.x;
		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
		if (pWVar4 != null) {
			if (scale < 0.02) {
				scale = 0.02;
			}
			fStack_44 = scale * pWVar4.fireRadius;
			pWVar7 = Wardraft_Combat_FireSystem.Filter;
			if (pWVar7 != null) {
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_Combat_FireSystem.Filter;
					if (pWVar7 == null) goto LAB_02bf14a8;
				}
				(*(code *)pWVar7.invoke_impl) (pWVar7.method_code,&fStack_60,&fStack_70,&fStack_44,pWVar7.method);
				fVar10 = fStack_44;
				pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
				if (pWVar4 == null) goto LAB_02bf14a8;
				fStack_44 = pWVar4.fireRadius;
				if (fVar10 <= pWVar4.fireRadius) {
					fStack_44 = fVar10;
				}
				if (fVar10 < 0.05) {
					fStack_44 = 0.05;
				}
			}
			this =  func_0x02600c80(Wardraft_Combat_FireSystem_Patch_TypeInfo);
			this.radiusScale = 1.0;
			System_Object.ctor(this);
			this.core = core;
			func_0x026009b8(&this.core,core);
			(this.center).z = fStack_58;
			(this.center).x = fStack_60;
			(this.center).y = fStack_5c;
			(this.normal).x = fStack_70;
			(this.normal).y = fStack_6c;
			(this.normal).z = fStack_68;
			this.thrower = thrower;
			fVar10 = UnityEngine_Time.get_time();
			this.start = fVar10;
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
			fVar10 = fStack_44;
			if (pWVar4 != null) {
				fVar11 = 1.0;
				if (0.0001 < pWVar4.fireRadius) {
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
					if (pWVar4 == null) goto LAB_02bf14a8;
					fVar11 = fVar10 / pWVar4.fireRadius;
				}
				this.radiusScale = fVar11;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_ExplosionSystem.Effects != false) {
					if ((Wardraft_Combat_FireSystem_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					age = Wardraft_Combat_FireSystem_<>c.__9__17_0;
					if (age == null) {
						if ((Wardraft_Combat_FireSystem_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						object = Wardraft_Combat_FireSystem_<>c.__9;
						age =  func_0x02600c80(System_Func<FirePatchFx,_float>_TypeInfo);
						System_Func<object,_float>.ctor(age,object, (longlong)Method_Wardraft_Combat_FireSystem_<>c_<Light>b__17_0__, 0x0);
						ppSVar5 = &Wardraft_Combat_FireSystem_<>c.__9__17_0;
						*ppSVar5 = age;
						func_0x026009b8(ppSVar5,age);
					}
					if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = Wardraft_Effects_ExplosivePools.NextFire(age);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar3) {
						if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar6 =  Wardraft_Combat_FireSystem.patches;
						if (pSVar6 == null) goto LAB_02bf14a8;
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,pSVar6,  Method_System_Collections_Generic_List<FireSystem_Patch>_GetEnumerator__);
						SStack_90._index = SStack_a8._index;
						SStack_90._version = SStack_a8._version;
						SStack_90._list = SStack_a8._list;
						SStack_90._current = SStack_a8._current;
						while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<FireSystem_Patch>_MoveNext__), bVar3) {
							ppvVar9 = &SStack_90._current[3].monitor;
							x = *ppvVar9;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(x,__this_00);
							if (bVar3) {
								*ppvVar9 = (void *)0x0;
								func_0x026009b8(ppvVar9,0);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<FireSystem_Patch>_Dispose__);
						if (__this_00 == null) goto LAB_02bf14a8;
						normal_00.y = fStack_6c;
						normal_00.x = fStack_70;
						normal_00.z = fStack_68;
						point_00.y = fStack_5c;
						point_00.x = fStack_60;
						point_00.z = fStack_58;
						Wardraft_Effects_FirePatchFx.Begin(__this_00,point_00,normal_00,fStack_44);
						this.fx = __this_00;
						func_0x026009b8(&this.fx,__this_00);
					}
				}
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar2 = Method_System_Collections_Generic_List<FireSystem_Patch>_Add__;
				pSVar6 =  Wardraft_Combat_FireSystem.patches;
				if (pSVar6 != null) {
					pSVar8 = pSVar6._items;
					pSVar6._version = pSVar6._version + 1;
					if (pSVar8 != null) {
						uVar1 = pSVar6._size;
						if (uVar1 < (uint)pSVar8.Length) {
							pSVar6._size = uVar1 + 1;
							pSVar8[(int)uVar1] = this;
							func_0x026009b8(pSVar8.m_Items + (int)uVar1,this);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar6,this, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						return this;
					}
				}
			}
		}
		LAB_02bf14a8:
		ThrowNullReferenceException();
	}

	public static float Flame(float age)
	{
		Wardraft_Weapons_ExplosiveSettings_o *pWVar1;
		float fVar2;
		float fVar3;

		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Weapons_ExplosiveSettings.Get();
		if (pWVar1 != null) {
			fVar2 = 1.0;
			if (pWVar1.fireBurnSeconds <= age) {
				fVar3 = pWVar1.fireDieDownSeconds;
				if (pWVar1.fireDieDownSeconds <= 0.01) {
					fVar3 = 0.01;
				}
				fVar3 = (age - pWVar1.fireBurnSeconds) / fVar3;
				fVar2 = 0.0;
				if (fVar3 < 1.0) {
					fVar2 = 1.0 - fVar3 * fVar3 * (3.0 - (fVar3 + fVar3));
				}
			}
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	private static float Smoke(float age)
	{
		Wardraft_Weapons_ExplosiveSettings_o *pWVar1;
		float fVar2;
		float fVar3;

		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Weapons_ExplosiveSettings.Get();
		if (pWVar1 != null) {
			fVar3 = pWVar1.fireBurnSeconds + pWVar1.fireDieDownSeconds;
			fVar2 = 1.0;
			if (fVar3 <= age) {
				fVar2 = pWVar1.fireSmokeAfterSeconds;
				if (pWVar1.fireSmokeAfterSeconds <= 0.01) {
					fVar2 = 0.01;
				}
				fVar3 = 1.0 - (age - fVar3) / fVar2;
				fVar2 = 0.0;
				if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
					fVar2 = 1.0;
				}
			}
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	public static bool InFire(CombatNetwork core, Vector3 point, out FireSystem.Patch which)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar3;
		System_Collections_Generic_List_object__o *this;
		Wardraft_Combat_FireSystem_c *method_00;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Weapons_ExplosiveSettings.Get();
		*which = 0x0;
		func_0x026009b8(which,0);
		this =  Wardraft_Combat_FireSystem.patches;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,this,  Method_System_Collections_Generic_List<FireSystem_Patch>_GetEnumerator__);
		SStack_c0._index = SStack_d8._index;
		SStack_c0._version = SStack_d8._version;
		SStack_c0._list = SStack_d8._list;
		SStack_c0._current = SStack_d8._current;
		while( true ) {
			bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<FireSystem_Patch>_MoveNext__);
			pIVar1 = SStack_c0._current;
			if (!bVar2) {
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<FireSystem_Patch>_Dispose__);
				return *which != 0x0;
			}
			if (SStack_c0._current == null) break;
			if (*(Wardraft_Combat_CombatNetwork_o **)((long)SStack_c0._current + 0x10) == core) {
				fVar4 = UnityEngine_Time.get_time();
				fVar6 = *(float *)((long)pIVar1 + 0x34);
				method_00 = Wardraft_Combat_FireSystem_TypeInfo;
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				fVar4 = Wardraft_Combat_FireSystem.Flame(fVar4 - fVar6,method_00);
				if (0.08 <= fVar4) {
					fVar8 = (((long)pIVar1 + 0x18)).x;
					fVar9 = (((long)pIVar1 + 0x18)).y;
					fVar6 = (((long)pIVar1 + 0x18)).z;
					fVar12 = (((long)pIVar1 + 0x24)).x;
					fVar10 = (((long)pIVar1 + 0x24)).y;
					fVar11 = (((long)pIVar1 + 0x24)).z;
					fVar8 = point.x - fVar8;
					fVar9 = point.y - fVar9;
					fVar5 = fVar11 * fVar11 + fVar12 * fVar12 + fVar10 * fVar10;
					fVar6 = point.z - fVar6;
					fVar7 = fVar6 * fVar11 + fVar8 * fVar12 + fVar9 * fVar10;
					if (UnityEngine_Mathf.Epsilon <= fVar5) {
						fVar8 = fVar8 - (fVar12 * fVar7) / fVar5;
						fVar9 = fVar9 - (fVar10 * fVar7) / fVar5;
						fVar6 = fVar6 - (fVar11 * fVar7) / fVar5;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (fVar4 < 0.0) {
						fVar4 = 0.0;
					}
					if ((((-0.4 < fVar7) && (SQRT(fVar8 * fVar8 + fVar9 * fVar9 + fVar6 * fVar6) <= (fVar4 * 0.65 + 0.35) * pWVar3.fireRadius * *(float *)((long)pIVar1 + 0x40))) && (fVar7 <= (fVar4 * 0.6 + 0.4) * pWVar3.flameHeight)) && ((*which == 0x0 || ((*which).start < *(float *)((long)pIVar1 + 0x34))))) {
						*which = pIVar1;
						func_0x026009b8(which,pIVar1);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void Tick()
	{
		int attacker;
		int iVar1;
		char cVar2;
		UnityEngine_Vector3_o localNormal;
		UnityEngine_Vector3_o origin;
		Il2CppObject *pIVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar6;
		System_Collections_Generic_List_object__o *pSVar7;
		Il2CppObject *pIVar8;
		Wardraft_Combat_FireSystem_c *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_Dictionary_object__object__o *this;
		Wardraft_Combat_PlayerCombatState_o *p;
		MethodInfo *method_02;
		System_Collections_Generic_List_FireSystem_Patch__o *pSVar9;
		Il2CppClass *pIVar10;
		float *pfVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		Wardraft_Combat_FireSystem_StaticFields *pWVar13;
		int iVar14;
		long lVar15;
		UnityEngine_Object_o *pUVar16;
		Wardraft_Effects_FirePatchFx_o *__this_00;
		UnityEngine_Vector3_array *pUVar17;
		ulong uVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_108;
		Wardraft_Combat_FireSystem_Patch_o *pWStack_e0;
		Wardraft_Combat_FireSystem_Patch_o *pWStack_d8;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_d0;

		SStack_d0._getEnumeratorRetType = 0;
		SStack_d0._36_4_ = 0;
		SStack_d0._version = 0;
		SStack_d0._index = 0;
		SStack_d0._dictionary = 0x0;
		SStack_d0._current.value = 0x0;
		SStack_d0._current.key = 0x0;
		pWStack_e0 = 0x0;
		pWStack_d8 = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Weapons_ExplosiveSettings.Get();
		fVar19 = UnityEngine_Time.get_time();
		pSVar9 = Wardraft_Combat_FireSystem.patches;
		if (pSVar9 != null) {
			iVar14 = *(int *)(pSVar9 + 0x18);
			while( true ) {
				iVar14 = iVar14 + -1;
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (iVar14 < 0) break;
				pSVar7 =  Wardraft_Combat_FireSystem.patches;
				if ((pSVar7 == null) || (pIVar8 = System_Collections_Generic_List<object>.get_Item(pSVar7,iVar14,  Method_System_Collections_Generic_List<FireSystem_Patch>_get_Item__), pIVar8 == null)) goto LAB_02bf417c;
				fVar20 = UnityEngine_Time.get_time();
				fVar22 = *(float *)((long)&pIVar8[3].klass + 4);
				pUVar16 = pIVar8[3].monitor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar20 = fVar20 - fVar22;
				bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
				if (bVar4) {
					__this_00 = pIVar8[3].monitor;
					method_00 = Wardraft_Combat_FireSystem_TypeInfo;
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					fVar22 = Wardraft_Combat_FireSystem.Flame(fVar20,method_00);
					fVar21 = Wardraft_Combat_FireSystem.Smoke(fVar20,method_01);
					if (__this_00 == null) goto LAB_02bf417c;
					Wardraft_Effects_FirePatchFx.SetStrength(__this_00,fVar22,fVar21);
				}
				if (pWVar6 == null) goto LAB_02bf417c;
				if (pWVar6.fireBurnSeconds + pWVar6.fireDieDownSeconds + pWVar6.fireSmokeAfterSeconds + 3.0 < fVar20) {
					pUVar16 = pIVar8[3].monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar16,null);
					if (bVar4) {
						if (pIVar8[3].monitor == null) goto LAB_02bf417c;
						Wardraft_Effects_FirePatchFx.End(pIVar8[3].monitor);
					}
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 =  Wardraft_Combat_FireSystem.patches;
					if (pSVar7 == null) goto LAB_02bf417c;
					System_Collections_Generic_List<object>.RemoveAt(pSVar7,iVar14,  Method_System_Collections_Generic_List<FireSystem_Patch>_RemoveAt__);
				}
			}
			this =  Wardraft_Combat_FireSystem.burners;
			if (this != null) {
				System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_108,this,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_GetEnumerator__);
				SStack_d0._version = SStack_108._version;
				SStack_d0._index = SStack_108._index;
				SStack_d0._dictionary = SStack_108._dictionary;
				SStack_d0._current.value = SStack_108._current.value;
				SStack_d0._current.key = SStack_108._current.key;
				SStack_d0._getEnumeratorRetType = SStack_108._getEnumeratorRetType;
				SStack_d0._36_4_ = SStack_108._36_4_;
				goto LAB_02bf3cd4;
			}
		}
		LAB_02bf417c:
		ThrowNullReferenceException();
		LAB_02bf3cd4:
		bVar4 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<CombatNetwork,_FireSystem_Burner>_MoveNext__);
		pIVar3 = SStack_d0._current.value;
		pIVar8 = SStack_d0._current.key;
		if (!bVar4) {
			System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<CombatNetwork,_FireSystem_Burner>_Dispose__);
			return;
		}
		iVar14 = Wardraft_Combat_CombatNetwork.get_LocalActor(SStack_d0._current.key);
		p = Wardraft_Combat_CombatNetwork.FindPlayer(pIVar8,iVar14);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_02 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(p,null);
		if (bVar4) {
		LAB_02bf3d48:
			pIVar3[1].klass = 0xbf800000;
			*(undefined1 *)((long)&pIVar3[2].monitor + 4) = 0;
			goto LAB_02bf3cd4;
		}
		if ((p._IsLocal_k__BackingField == false) || (*(bool *)((long)pIVar8 + 0x94) != false)) goto LAB_02bf3d48;
		*(undefined1 *)((long)&pIVar3[2].monitor + 4) = 0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo);
		}
		pWVar13 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
		if (*(int *)(pWVar13.patches + 0x18) < 1) {
		LAB_02bf3f54:
			if (*(char *)((long)&pIVar3[2].monitor + 4) != '\0') goto LAB_02bf3f5c;
			if (fVar19 < *(float *)&pIVar3[1].klass) {
				pfVar11 = &pWVar6.afterburnDamagePerSecond;
				goto LAB_02bf3f78;
			}
		LAB_02bf4130:
			*(undefined4 *)((long)&pIVar3[1].klass + 4) = 0;
		}
		else {
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo);
				pWVar13 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
			}
			pUVar17 = pWVar13.samples;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_Combat_ExplosionSystem.BodySamples(p,pUVar17,method_02);
			if (!bVar4) goto LAB_02bf3f54;
			lVar15 = 0;
			uVar18 = 0;
			while( true ) {
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo);
				}
				pWVar13 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
				pUVar17 = pWVar13.samples;
				cVar2 = *(char *)((long)&pIVar3[2].monitor + 4);
				if ((long)(int)pUVar17.Length <= (long)uVar18) break;
				if (cVar2 != '\0') goto LAB_02bf3f5c;
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo);
					pUVar17 = Wardraft_Combat_FireSystem.samples;
				}
				bVar4 = Wardraft_Combat_FireSystem.InFire(pIVar8, *((long)&pUVar17[0].x + lVar15), &pWStack_e0,method_02);
				if (bVar4) {
					*(undefined1 *)((long)&pIVar3[2].monitor + 4) = 1;
					*(int *)((long)&pIVar3[1].monitor + 4) = pWStack_e0.thrower;
					pIVar10 = *(Il2CppClass **)&pWStack_e0.center;
					*(float *)&pIVar3[2].monitor = (pWStack_e0.center).z;
					pIVar3[2].klass = pIVar10;
				}
				uVar18 = uVar18 + 1;
				lVar15 = lVar15 + 0xc;
			}
			if (cVar2 == '\0') {
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo);
					pWVar13 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
					pUVar17 = pWVar13.samples;
				}
				fVar20 = pUVar17[2].x;
				fVar22 = pUVar17[2].y;
				fVar21 = pUVar17[2].z;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					pWVar13 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
				}
				fVar23 = pWVar13.LegLength;
				pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
				UVar24.x = fVar20 - (pUVar12.upVector).x * fVar23;
				UVar24.y = fVar22 - (pUVar12.upVector).y * fVar23;
				UVar24.z = fVar21 - (pUVar12.upVector).z * fVar23;
				bVar4 = Wardraft_Combat_FireSystem.InFire(pIVar8,UVar24,&pWStack_d8,method_02);
				if (bVar4) {
					*(undefined1 *)((long)&pIVar3[2].monitor + 4) = 1;
					*(int *)((long)&pIVar3[1].monitor + 4) = pWStack_d8.thrower;
					pIVar10 = *(Il2CppClass **)&pWStack_d8.center;
					*(float *)&pIVar3[2].monitor = (pWStack_d8.center).z;
					pIVar3[2].klass = pIVar10;
				}
				goto LAB_02bf3f54;
			}
		LAB_02bf3f5c:
			*(float *)&pIVar3[1].klass = fVar19 + pWVar6.afterburnSeconds;
			pfVar11 = &pWVar6.fireDamagePerSecond;
		LAB_02bf3f78:
			fVar20 = *pfVar11;
			if (fVar20 <= 0.0) goto LAB_02bf4130;
			fVar22 = p._BurningUntil_k__BackingField;
			if (p._BurningUntil_k__BackingField <= fVar19 + 0.2) {
				fVar22 = fVar19 + 0.2;
			}
			p._BurningUntil_k__BackingField = fVar22;
			fVar23 = *(float *)((long)&pIVar3[1].klass + 4);
			fVar22 = UnityEngine_Time.get_deltaTime();
			fVar21 = *(float *)&pIVar3[1].monitor;
			fVar23 = fVar23 + fVar20 * fVar22;
			*(float *)((long)&pIVar3[1].klass + 4) = fVar23;
			if (fVar21 <= fVar19) {
				*(float *)&pIVar3[1].monitor = fVar19 + pWVar6.burnTick;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar14 = -0x80000000;
				if ((float)(int)fVar23 != INFINITY) {
					iVar14 = (int)fVar23;
				}
				if (0 < iVar14) {
					fVar20 = *(float *)&pIVar3[3].klass;
					*(float *)((long)&pIVar3[1].klass + 4) = *(float *)((long)&pIVar3[1].klass + 4) - (float)iVar14;
					*(float *)&pIVar3[3].klass = fVar20 + (float)iVar14;
					attacker = *(int *)((long)&pIVar3[1].monitor + 4);
					pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
					UVar24 = pUVar12.zeroVector;
					if (cRam0000000005e09137 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09137 = '\x01';
						pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					localNormal = pUVar12.upVector;
					origin = *(pIVar3 + 2);
					iVar1 = *(int *)((long)&pIVar3[1].monitor + 4);
					iVar5 = Wardraft_Combat_CombatNetwork.get_LocalActor(pIVar8);
					Wardraft_Combat_CombatNetwork.ApplyLocalDamage(pIVar8,iVar14,attacker,0,1,UVar24,localNormal, origin,3,iVar1 == iVar5,0x0,false,0, (Wardraft_Combat_Gore_GoreHit_o)0x0);
				}
			}
		}
		goto LAB_02bf3cd4;
	}

	public static bool IsBurning(CombatNetwork core)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *this;
		MethodInfo *extraout_x1;
		float fVar2;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
		}
		this =  Wardraft_Combat_FireSystem.burners;
		if (this == null) goto LAB_02bf6320;
		bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this,core,&pIStack_28,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_TryGetValue__);
		if (bVar1) {
			if (pIStack_28 == null) goto LAB_02bf6320;
			if (*(char *)((long)&pIStack_28[2].monitor + 4) == '\0') {
				fVar2 = UnityEngine_Time.get_time();
				if (pIStack_28 == null) goto LAB_02bf6320;
				if (*(float *)&pIStack_28[1].klass <= fVar2) goto LAB_02bf630c;
			}
			if (core == null) {
		LAB_02bf6320:
				ThrowNullReferenceException();
			}
			bVar1 = core._LocalDead_k__BackingField == false;
		}
		else {
		LAB_02bf630c:
			bVar1 = false;
		}
		return bVar1;
	}

	public static bool IsInFire(CombatNetwork core)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *this;
		MethodInfo *extraout_x1;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
		}
		this =  Wardraft_Combat_FireSystem.burners;
		if (this != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this,core,&pIStack_28,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_TryGetValue__);
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_02bf63d4;
				bVar1 = *(char *)((long)&pIStack_28[2].monitor + 4) != '\0';
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		LAB_02bf63d4:
		ThrowNullReferenceException();
	}

	public static float BurnDamageTaken(CombatNetwork core)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *this;
		MethodInfo *extraout_x1;
		float fVar2;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
		}
		this =  Wardraft_Combat_FireSystem.burners;
		if (this != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this,core,&pIStack_28,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_TryGetValue__);
			fVar2 = 0.0;
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_02bf647c;
				fVar2 = *(float *)&pIStack_28[3].klass;
			}
			return fVar2;
		}
		LAB_02bf647c:
		ThrowNullReferenceException();
	}

	public static void ResetStats(CombatNetwork core)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *this;
		MethodInfo *extraout_x1;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
		}
		this =  Wardraft_Combat_FireSystem.burners;
		if (this != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this,core,&pIStack_28,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_TryGetValue__);
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_02bf6520;
				*(undefined4 *)&pIStack_28[3].klass = 0;
			}
			return;
		}
		LAB_02bf6520:
		ThrowNullReferenceException();
	}

	public static void Clear()
	{
		int length;
		Il2CppObject *pIVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		Wardraft_Combat_FireSystem_StaticFields *pWVar3;
		System_Collections_Generic_List_FireSystem_Patch__o *pSVar4;
		UnityEngine_Object_o *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		SStack_98._dictionary = 0x0;
		SStack_98._index = 0;
		SStack_98._version = 0;
		SStack_98._currentValue = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  Wardraft_Combat_FireSystem.patches;
		if (this != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_b0,this,  Method_System_Collections_Generic_List<FireSystem_Patch>_GetEnumerator__);
			SStack_80._index = SStack_b0._index;
			SStack_80._version = SStack_b0._version;
			SStack_80._list = SStack_b0._list;
			SStack_80._current = SStack_b0._current;
			while( true ) {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<FireSystem_Patch>_MoveNext__);
				pIVar1 = SStack_80._current;
				if (!bVar2) break;
				x = SStack_80._current[3].monitor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					Wardraft_Effects_FirePatchFx.End(pIVar1[3].monitor);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<FireSystem_Patch>_Dispose__);
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
			pSVar4 = pWVar3.patches;
			if (pSVar4 != null) {
				length = *(int *)(pSVar4 + 0x18);
				*(undefined4 *)(pSVar4 + 0x18) = 0;
				*(int *)(pSVar4 + 0x1c) = *(int *)(pSVar4 + 0x1c) + 1;
				if (0 < length) {
					System_Array.Clear(*(System_Array_o **)(pSVar4 + 0x10),0,length);
					pWVar3 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
				}
				if ((pWVar3.burners != null) && (__this_00 = System_Collections_Generic_Dictionary<object,_object>.get_Values( pWVar3.burners,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_get_Values__), __this_00 != null))
				{
					System_Collections_Generic_Dictionary_ValueCollection<object,_object>.GetEnumerator(&SStack_98,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<CombatNetwork,_FireSystem_Burner>_GetEnumerator__);
					while( true ) {
						bVar2 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_object>.MoveNext(&SStack_98,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<CombatNetwork,_FireSystem_Burner>_MoveNext__);
						if (!bVar2) {
							System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_object>.Dispose(&SStack_98,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<CombatNetwork,_FireSystem_Burner>_Dispose__);
							return;
						}
						if (SStack_98._currentValue == null) break;
						SStack_98._currentValue[1].klass = 0xbf800000;
						*(undefined1 *)((long)&SStack_98._currentValue[2].monitor + 4) = 0;
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_FireSystem_Patch__o **ppSVar1;
		System_Collections_Generic_Dictionary_object__object__o *__this_00;
		System_Collections_Generic_Dictionary_CombatNetwork__FireSystem_Burner__o **ppSVar2;
		UnityEngine_Vector3_array *pUVar3;
		UnityEngine_Vector3_array **ppUVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<FireSystem_Patch>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<FireSystem_Patch>__ctor__);
		ppSVar1 = &Wardraft_Combat_FireSystem.patches;
		*ppSVar1 = this;
		func_0x026009b8(ppSVar1,this);
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>__ctor__);
		ppSVar2 = &Wardraft_Combat_FireSystem.burners;
		*ppSVar2 = __this_00;
		func_0x026009b8(ppSVar2,__this_00);
		pUVar3 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,5);
		ppUVar4 = &Wardraft_Combat_FireSystem.samples;
		*ppUVar4 = pUVar3;
		func_0x026009b8(ppUVar4,pUVar3);
		Wardraft_Combat_FireSystem.LegLength = 0.85;
		return;
	}
}

