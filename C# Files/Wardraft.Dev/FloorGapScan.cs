// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class FloorGapScan.Issue // TypeDefIndex: 953
{
	// Fields
	public string kind; // 0x10
	public Collider floor; // 0x18
	public Vector3 edge; // 0x20
	public Vector3 normal; // 0x2C
	public float top; // 0x38
	public float lower; // 0x3C
	public float gap; // 0x40
	public string where; // 0x48

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class FloorGapScan.Result.<>c // TypeDefIndex: 954
{
	// Fields
	public static readonly FloorGapScan.Result.<>c <>9; // 0x0
	public static Func<FloorGapScan.Issue, bool> <>9__5_0; // 0x8
	public static Func<FloorGapScan.Issue, bool> <>9__5_1; // 0x10
	public static Func<FloorGapScan.Issue, bool> <>9__5_2; // 0x18
	[TupleElementNames(new[] { "floor", "normal" })]
	public static Func<FloorGapScan.Issue, ValueTuple<Collider, Vector3>> <>9__5_3; // 0x20
	public static Func<FloorGapScan.Issue, string> <>9__5_4; // 0x28

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_FloorGapScan_Result___c_o *this;
		Wardraft_Dev_FloorGapScan_Result___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_FloorGapScan_Result_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo.static_fields;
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

	internal bool <Summary>b__5_0(FloorGapScan.Issue i)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (i == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = i.kind;
		if (pSVar4 == "ground") {
			return true;
		}
		if (pSVar4 != null) {
			if ("ground" == null) {
				return false;
			}
			if (pSVar4._stringLength != "ground"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"ground"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Summary>b__5_1(FloorGapScan.Issue i)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (i == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = i.kind;
		if (pSVar4 == "gap") {
			return true;
		}
		if (pSVar4 != null) {
			if ("gap" == null) {
				return false;
			}
			if (pSVar4._stringLength != "gap"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"gap"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Summary>b__5_2(FloorGapScan.Issue i)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (i == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = i.kind;
		if (pSVar4 == "edge") {
			return true;
		}
		if (pSVar4 != null) {
			if ("edge" == null) {
				return false;
			}
			if (pSVar4._stringLength != "edge"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"edge"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal ValueTuple<Collider, Vector3> <Summary>b__5_3(FloorGapScan.Issue i)
	{
		MethodInfo *pMVar1;
		UnityEngine_Collider_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		pMVar1 = Method_System_ValueTuple<Collider,_Vector3>__ctor__;
		if (i != null) {
			pUVar2 = i.floor;
			fVar3 = (i.normal).x;
			fVar4 = (i.normal).y;
			fVar5 = (i.normal).z;
			__return_storage_ptr__.Item1 = 0x0;
			(__return_storage_ptr__.Item2).x = 0.0;
			(__return_storage_ptr__.Item2).y = 0.0;
			*(undefined8 *)&(__return_storage_ptr__.Item2).z = 0;
			__return_storage_ptr__.Item1 = pUVar2;
			func_0x026009b8(__return_storage_ptr__,pUVar2,pMVar1);
			(__return_storage_ptr__.Item2).x = fVar3;
			(__return_storage_ptr__.Item2).y = fVar4;
			(__return_storage_ptr__.Item2).z = fVar5;
			return;
		}
		ThrowNullReferenceException(this);
	}

	internal string <Summary>b__5_4(FloorGapScan.Issue i)
	{
		if (i != null) {
			return i.kind;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
public sealed class FloorGapScan.Result // TypeDefIndex: 955
{
	// Fields
	public readonly List<FloorGapScan.Issue> issues; // 0x10
	public int floors; // 0x18
	public int samples; // 0x1C

	// Properties
	public int Count { get; }

	// Methods

	public int get_Count()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.issues != null) {
			return this.issues._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public string Summary(Transform root, int max = 40)
	{
		System_String_o *format;
		System_Text_StringBuilder_o *__this_00;
		Il2CppObject *pIVar1;
		Il2CppObject *pIVar2;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		System_Func_FloorGapScan_Issue__bool__o **ppSVar5;
		System_String_o *pSVar6;
		System_Func_FloorGapScan_Issue__ValueTuple_Collider__Vector3___o **ppSVar7;
		System_Collections_Generic_IEnumerable_IGrouping_TKey__TSource___o *source;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar8;
		undefined8 *puVar9;
		long *plVar10;
		System_Object_array *pSVar11;
		UnityEngine_Transform_o *t;
		System_Func_FloorGapScan_Issue__string__o **ppSVar12;
		System_Collections_Generic_IEnumerable_TResult__o *source_00;
		System_Collections_Generic_IEnumerable_string__o *values;
		undefined8 uVar13;
		MethodInfo *pMVar14;
		long lVar15;
		ulong uVar16;
		int *piVar17;
		System_Func_FloorGapScan_Issue__ValueTuple_Collider__Vector3___o *__this_01;
		System_Collections_Generic_List_FloorGapScan_Issue__o *pSVar18;
		System_Func_FloorGapScan_Issue__bool__o *pSVar19;
		Wardraft_Dev_FloorGapScan_Result___c_o *pWVar20;
		System_Func_FloorGapScan_Issue__string__o *__this_02;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		float fStack_a0;
		float fStack_9c;
		float fStack_98;
		float fStack_94;
		float fStack_88;
		float fStack_84;

		__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(__this_00);
		fStack_84 = (float)this.floors;
		pIVar1 = func_0x02600b74(int_TypeInfo,&fStack_84);
		fStack_88 = (float)this.samples;
		pIVar2 = func_0x02600b74(int_TypeInfo,&fStack_88);
		if (this.issues != null) {
			fStack_94 = (float)this.issues._size;
			pIVar3 = func_0x02600b74(int_TypeInfo,&fStack_94);
			pSVar4 = System_String.Format("{0} floor pieces, {1} edge samples, {2} issues ",pIVar1,pIVar2,pIVar3);
			pSVar18 = this.issues;
			if ((Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo);
			}
			pSVar6 = "(ground {0}, gap {1}, edge {2})";
			pSVar19 = Wardraft_Dev_FloorGapScan_Result_<>c.__9__5_0;
			if (pSVar19 == null) {
				if ((Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo);
				}
				pWVar20 = Wardraft_Dev_FloorGapScan_Result_<>c.__9;
				pSVar19 =  func_0x02600c80(System_Func<FloorGapScan_Issue,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar19,pWVar20, (longlong)Method_Wardraft_Dev_FloorGapScan_Result_<>c_<Summary>b__5_0__, 0x0);
				ppSVar5 = &Wardraft_Dev_FloorGapScan_Result_<>c.__9__5_0;
				*ppSVar5 = pSVar19;
				func_0x026009b8(ppSVar5,pSVar19);
			}
			fStack_84 = (float)System_Linq_Enumerable.Count<object>(pSVar18, pSVar19,  Method_System_Linq_Enumerable_Count<FloorGapScan_Issue>__);
			pIVar1 = func_0x02600b74(int_TypeInfo,&fStack_84);
			pSVar18 = this.issues;
			if ((Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo);
			}
			pSVar19 = Wardraft_Dev_FloorGapScan_Result_<>c.__9__5_1;
			if (pSVar19 == null) {
				if ((Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo);
				}
				pWVar20 = Wardraft_Dev_FloorGapScan_Result_<>c.__9;
				pSVar19 =  func_0x02600c80(System_Func<FloorGapScan_Issue,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar19,pWVar20, (longlong)Method_Wardraft_Dev_FloorGapScan_Result_<>c_<Summary>b__5_1__, 0x0);
				ppSVar5 = &Wardraft_Dev_FloorGapScan_Result_<>c.__9__5_1;
				*ppSVar5 = pSVar19;
				func_0x026009b8(ppSVar5,pSVar19);
			}
			fStack_84 = (float)System_Linq_Enumerable.Count<object>(pSVar18, pSVar19,  Method_System_Linq_Enumerable_Count<FloorGapScan_Issue>__);
			pIVar2 = func_0x02600b74(int_TypeInfo,&fStack_84);
			pSVar18 = this.issues;
			if ((Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo);
			}
			pSVar19 = Wardraft_Dev_FloorGapScan_Result_<>c.__9__5_2;
			if (pSVar19 == null) {
				if ((Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo);
				}
				pWVar20 = Wardraft_Dev_FloorGapScan_Result_<>c.__9;
				pSVar19 =  func_0x02600c80(System_Func<FloorGapScan_Issue,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar19,pWVar20, (longlong)Method_Wardraft_Dev_FloorGapScan_Result_<>c_<Summary>b__5_2__, 0x0);
				ppSVar5 = &Wardraft_Dev_FloorGapScan_Result_<>c.__9__5_2;
				*ppSVar5 = pSVar19;
				func_0x026009b8(ppSVar5,pSVar19);
			}
			fStack_84 = (float)System_Linq_Enumerable.Count<object>(pSVar18, pSVar19,  Method_System_Linq_Enumerable_Count<FloorGapScan_Issue>__);
			pIVar3 = func_0x02600b74(int_TypeInfo,&fStack_84);
			pSVar6 = System_String.Format(pSVar6,pIVar1,pIVar2,pIVar3);
			pSVar4 = System_String.Concat(pSVar4,pSVar6);
			if (__this_00 != null) {
				System_Text_StringBuilder.AppendLine(__this_00,pSVar4);
				pSVar18 = this.issues;
				if ((Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 = Wardraft_Dev_FloorGapScan_Result_<>c.__9__5_3;
				if (__this_01 == null) {
					if ((Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar20 = Wardraft_Dev_FloorGapScan_Result_<>c.__9;
					__this_01 =  func_0x02600c80(System_Func<FloorGapScan_Issue,_ValueTuple<Collider,_Vector3>>_TypeInfo);
					System_Func<object,_ValueTuple<object,_Vector3>>.ctor(__this_01,pWVar20, (longlong)Method_Wardraft_Dev_FloorGapScan_Result_<>c_<Summary>b__5_3__, 0x0);
					ppSVar7 = &Wardraft_Dev_FloorGapScan_Result_<>c.__9__5_3;
					*ppSVar7 = __this_01;
					func_0x026009b8(ppSVar7,__this_01);
				}
				source = System_Linq_Enumerable.GroupBy<object,_ValueTuple<object,_Vector3>>(pSVar18, __this_01,  Method_System_Linq_Enumerable_GroupBy<FloorGapScan_Issue,_ValueTuple<Collider,_Vector3>>__);
				pMVar14 = Method_System_Linq_Enumerable_Take<IGrouping<ValueTuple<Collider,_Vector3>,_FloorGapScan_Issue>>__;
				pSVar8 = System_Linq_Enumerable.Take<object>(source,max,  Method_System_Linq_Enumerable_Take<IGrouping<ValueTuple<Collider,_Vector3>,_FloorGapScan_Issue>>__);
				if (pSVar8 != null) {
					lVar15 = *(long *)pSVar8;
					uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
					if (uVar16 != 0) {
						piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerable_IGrouping_ValueTuple_Collider__Vector3___FloorGapScan_Issue___c **)(piVar17 + -2) == System_Collections_Generic_IEnumerable<IGrouping<ValueTuple<Collider,_Vector3>,_FloorGapScan_Issue>>_TypeInfo) {
								puVar9 = (undefined8 *)(lVar15 + (long)*piVar17 * 0x10 + 0x138);
								goto LAB_02948198;
							}
							uVar16 = uVar16 - 1;
							piVar17 = piVar17 + 4;
						} while (uVar16 != 0);
					}
					pMVar14 = 0x0;
					puVar9 = (undefined8 *)func_0x025e35b8(pSVar8);
		LAB_02948198:
					plVar10 = (long *)(*(code *)*puVar9)(pSVar8,puVar9[1]);
					do {
						lVar15 = *plVar10;
						uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
						if (uVar16 != 0) {
							piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar17 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar9 = (undefined8 *)(lVar15 + (long)*piVar17 * 0x10 + 0x138);
									goto LAB_02948208;
								}
								uVar16 = uVar16 - 1;
								piVar17 = piVar17 + 4;
							} while (uVar16 != 0);
						}
						pMVar14 = 0x0;
						puVar9 = (undefined8 *)func_0x025e35b8(plVar10);
		LAB_02948208:
						uVar16 = (*(code *)*puVar9)(plVar10,puVar9[1]);
						if ((uVar16 & 1) == 0) {
							if (plVar10 == (long *)0x0) goto LAB_02948854;
							lVar15 = *plVar10;
							uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
							if (uVar16 == 0) goto LAB_0294882c;
							piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
							goto LAB_02948814;
						}
						lVar15 = *plVar10;
						uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
						if (uVar16 != 0) {
							piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_IGrouping_ValueTuple_Collider__Vector3___FloorGapScan_Issue___c **)(piVar17 + -2) == System_Collections_Generic_IEnumerator<IGrouping<ValueTuple<Collider,_Vector3>,_FloorGapScan_Issue>>_TypeInfo) {
									puVar9 = (undefined8 *)(lVar15 + (long)*piVar17 * 0x10 + 0x138);
									goto LAB_0294826c;
								}
								uVar16 = uVar16 - 1;
								piVar17 = piVar17 + 4;
							} while (uVar16 != 0);
						}
						pMVar14 = 0x0;
						puVar9 = (undefined8 *)func_0x025e35b8(plVar10);
		LAB_0294826c:
						pSVar8 =  (*(code *)*puVar9)(plVar10,puVar9[1]);
						pIVar1 = System_Linq_Enumerable.First<object>(pSVar8, Method_System_Linq_Enumerable_First<FloorGapScan_Issue>__);
						pIVar2 = System_Linq_Enumerable.First<object>(pSVar8, Method_System_Linq_Enumerable_First<FloorGapScan_Issue>__);
						UVar22 = UnityEngine_Transform.InverseTransformPoint(root,*(pIVar2 + 2));
						pIVar2 = System_Linq_Enumerable.Last<object>(pSVar8, Method_System_Linq_Enumerable_Last<FloorGapScan_Issue>__);
						UVar23 = UnityEngine_Transform.InverseTransformPoint(root,*(pIVar2 + 2));
						pSVar11 = func_0x02600adc(UVar23.x,UVar23.y,object___TypeInfo,5);
						pIVar2 = pIVar1[4].monitor;
						pSVar11[0] = pIVar2;
						func_0x026009b8(pSVar11.m_Items,pIVar2);
						t = UnityEngine_Component.get_transform(pIVar1[1].monitor);
						if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar4 = Wardraft_Dev_FloorGapScan.Path(t,root,pMVar14);
						pSVar11[1] = pSVar4;
						pMVar14 = func_0x026009b8(pSVar11.m_Items + 1,pSVar4);
						pSVar4 = Wardraft_Dev_FloorGapScan.Side(*((long)&pIVar1[2].monitor + 4),pMVar14);
						pSVar11[2] = pSVar4;
						func_0x026009b8(pSVar11.m_Items + 2,pSVar4);
						if ((Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar6 = "/";
						pSVar4 = "  {0}: {1} side {2} {3} x{4} ";
						__this_02 = Wardraft_Dev_FloorGapScan_Result_<>c.__9__5_4;
						if (__this_02 == null) {
							if ((Wardraft_Dev_FloorGapScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar20 = Wardraft_Dev_FloorGapScan_Result_<>c.__9;
							__this_02 =  func_0x02600c80(System_Func<FloorGapScan_Issue,_string>_TypeInfo);
							System_Func<object,_object>.ctor(__this_02,pWVar20, (longlong)Method_Wardraft_Dev_FloorGapScan_Result_<>c_<Summary>b__5_4__, 0x0);
							ppSVar12 = &Wardraft_Dev_FloorGapScan_Result_<>c.__9__5_4;
							*ppSVar12 = __this_02;
							func_0x026009b8(ppSVar12,__this_02);
						}
						source_00 = System_Linq_Enumerable.Select<object,_object>(pSVar8,__this_02,  Method_System_Linq_Enumerable_Select<FloorGapScan_Issue,_string>__);
						values =  System_Linq_Enumerable.Distinct<object>(source_00, Method_System_Linq_Enumerable_Distinct<string>__);
						pSVar6 = System_String.Join(pSVar6,values);
						pSVar11[3] = pSVar6;
						func_0x026009b8(pSVar11.m_Items + 3,pSVar6);
						fStack_84 = (float)System_Linq_Enumerable.Count<object>(pSVar8, Method_System_Linq_Enumerable_Count<FloorGapScan_Issue>__);
						pIVar2 = func_0x02600b74(int_TypeInfo,&fStack_84);
						pSVar11[4] = pIVar2;
						func_0x026009b8(pSVar11.m_Items + 4,pIVar2);
						pSVar4 = System_String.Format(pSVar4,pSVar11);
						pSVar11 = func_0x02600adc(object___TypeInfo,6);
						fStack_88 = UVar22.x;
						pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_88);
						pSVar11[0] = pIVar2;
						func_0x026009b8(pSVar11.m_Items,pIVar2);
						fStack_94 = UVar22.y;
						pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_94);
						pSVar11[1] = pIVar2;
						func_0x026009b8(pSVar11.m_Items + 1,pIVar2);
						fStack_98 = UVar22.z;
						pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_98);
						pSVar11[2] = pIVar2;
						func_0x026009b8(pSVar11.m_Items + 2,pIVar2);
						fStack_9c = UVar23.x;
						pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_9c);
						pSVar11[3] = pIVar2;
						func_0x026009b8(pSVar11.m_Items + 3,pIVar2);
						fStack_a0 = UVar23.z;
						pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_a0);
						pSVar11[4] = pIVar2;
						func_0x026009b8(pSVar11.m_Items + 4,pIVar2);
						format = "({0:F2}, {1:F2}, {2:F2}) -> ({3:F2}, {4:F2}){5}";
						fVar21 = *(float *)((long)&pIVar1[3].monitor + 4);
						pSVar6 = "";
						if ((uint)ABS(fVar21) < 0x7f800001) {
							fStack_84 = (*(float *)&pIVar1[3].monitor - fVar21) * 100.0;
							pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_84);
							pSVar6 = System_String.Format(" step {0:F1} cm",pIVar1);
						}
						pSVar11[5] = pSVar6;
						func_0x026009b8(pSVar11.m_Items + 5,pSVar6);
						pSVar6 = System_String.Format(format,pSVar11);
						pSVar4 = System_String.Concat(pSVar4,pSVar6);
						pMVar14 = 0x0;
						System_Text_StringBuilder.AppendLine(__this_00,pSVar4);
					} while( true );
				}
			}
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar16 = uVar16 - 1;
			piVar17 = piVar17 + 4;
			if (uVar16 == 0) break;
		LAB_02948814:
			if (*(System_IDisposable_c **)(piVar17 + -2) == System_IDisposable_TypeInfo) {
				puVar9 = (undefined8 *)(lVar15 + (long)*piVar17 * 0x10 + 0x138);
				goto LAB_02948848;
			}
		}
		LAB_0294882c:
		puVar9 = (undefined8 *)func_0x025e35b8(plVar10,System_IDisposable_TypeInfo,0);
		LAB_02948848:
		(*(code *)*puVar9)(plVar10,puVar9[1]);
		LAB_02948854:
		pSVar4 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
		return pSVar4;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_FloorGapScan_Issue__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<FloorGapScan_Issue>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<FloorGapScan_Issue>__ctor__);
		this.issues = __this_00;
		func_0x026009b8(&this.issues,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class FloorGapScan.<>c // TypeDefIndex: 956
{
	// Fields
	public static readonly FloorGapScan.<>c <>9; // 0x0
	public static Func<BoxCollider, bool> <>9__10_0; // 0x8
	public static Func<MapBuildingInfo, bool> <>9__11_0; // 0x10
	[TupleElementNames(new[] { "name", null })]
	public static Func<MapBuildingInfo, ValueTuple<string, Rect>> <>9__11_1; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_FloorGapScan___c_o *this;
		Wardraft_Dev_FloorGapScan___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_FloorGapScan_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_FloorGapScan_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_FloorGapScan_<>c_TypeInfo.static_fields;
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

	internal bool <Floors>b__10_0(BoxCollider c)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined1 uVar3;
		UnityEngine_GameObject_o *__this_00;
		System_String_o *__this_01;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (c == null) {
		LAB_02948e0c:
			ThrowNullReferenceException(this);
		}
		bVar2 = UnityEngine_Collider.get_isTrigger(c);
		if ((!bVar2) && (bVar2 = UnityEngine_Collider.get_enabled(c), bVar2)) {
			__this_00 = UnityEngine_Component.get_gameObject(c);
			this = 0x0;
			if (__this_00 == null) goto LAB_02948e0c;
			bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
			if (bVar2) {
				__this_01 = UnityEngine_Object.get_name(c);
				if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FloorGapScan_TypeInfo);
				}
				bVar2 = System_String.StartsWith(__this_01,"RoomFloor_");
				if ((((bVar2) || (bVar2 = System_String.op_Equality(__this_01,"TileFloor"), bVar2)) || (bVar2 = System_String.StartsWith(__this_01,"Floor_"), bVar2)) || (bVar2 = System_String.StartsWith(__this_01,"Threshold_"), pSVar1 = "FloorFill_", bVar2)) {
					return true;
				}
				if ("FloorFill_" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((__this_01 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar3 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,__this_01,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar3;
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	internal bool <Buildings>b__11_0(MapBuildingInfo i)
	{
		if (i != null) {
			return i.purpose != 7;
		}
		ThrowNullReferenceException();
	}

	internal ValueTuple<string, Rect> <Buildings>b__11_1(MapBuildingInfo i)
	{
		MethodInfo *pMVar1;
		System_String_o *pSVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		if (i != null) {
			pSVar2 = UnityEngine_Object.get_name(i);
			pMVar1 = Method_System_ValueTuple<string,_Rect>__ctor__;
			fVar3 = (i.min).x;
			fVar4 = (i.min).y;
			fVar5 = (i.max).x;
			fVar6 = (i.max).y;
			__return_storage_ptr__.Item1 = 0x0;
			(__return_storage_ptr__.Item2).m_XMin = 0.0;
			(__return_storage_ptr__.Item2).m_YMin = 0.0;
			(__return_storage_ptr__.Item2).m_Width = 0.0;
			(__return_storage_ptr__.Item2).m_Height = 0.0;
			__return_storage_ptr__.Item1 = pSVar2;
			func_0x026009b8(__return_storage_ptr__,pSVar2,pMVar1);
			(__return_storage_ptr__.Item2).m_XMin = fVar3;
			(__return_storage_ptr__.Item2).m_YMin = fVar4;
			(__return_storage_ptr__.Item2).m_Width = fVar5 - fVar3;
			(__return_storage_ptr__.Item2).m_Height = fVar6 - fVar4;
			return;
		}
		ThrowNullReferenceException(this);
	}
}

// Namespace: Wardraft.Dev
public static class FloorGapScan // TypeDefIndex: 957
{
	// Fields
	public const float Step = 0.2;
	public const float Probe = 0.03;
	public const float Flush = 0.003;
	public const float GapReach = 0.2;
	private static readonly Collider[] buf; // 0x0
	private static readonly RaycastHit[] hits; // 0x8

	// Methods

	public static string Side(Vector3 n)
	{
		System_String_o **ppSVar1;
		float fVar2;

		fVar2 = n.x;
		if (ABS(fVar2) <= 0.5) {
			if (n.z <= 0.0) {
				ppSVar1 = &"S";
			}
			else {
				ppSVar1 = &"N";
			}
		}
		else if (fVar2 <= 0.0) {
			ppSVar1 = &"W";
		}
		else {
			ppSVar1 = &"E";
		}
		return *ppSVar1;
	}

	public static string Path(Transform t, Transform root)
	{
		bool bVar1;
		System_String_o *str2;
		System_String_o *str0;

		if (t != null) {
			str2 = UnityEngine_Object.get_name(t);
			while( true ) {
				t = UnityEngine_Transform.get_parent(t);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(t,null);
				if (!bVar1) {
					return str2;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(t,root);
				if (!bVar1) {
					return str2;
				}
				if (t == null) break;
				str0 = UnityEngine_Object.get_name(t);
				str2 = System_String.Concat(str0,"/",str2);
			}
		}
		ThrowNullReferenceException();
	}

	public static bool IsFloorName(string n)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined1 uVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		undefined1 auVar7 [16];

		auVar7._8_8_ = method;
		auVar7._0_8_ = n;
		if (n == null) {
			ThrowNullReferenceException(auVar7._0_8_,auVar7._8_8_);
		}
		bVar2 = System_String.StartsWith(n,"RoomFloor_");
		if ((((bVar2) || (bVar2 = System_String.op_Equality(n,"TileFloor"), bVar2)) || (bVar2 = System_String.StartsWith(n,"Floor_"), bVar2)) || (bVar2 = System_String.StartsWith(n,"Threshold_"), pSVar1 = "FloorFill_", bVar2)) {
			return true;
		}
		if ("FloorFill_" == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
			uVar5 = func_0x02600c80();
			uVar6 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar5,uVar6,0);
			uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar5,uVar6);
		}
		if (pSVar1 == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar5 = func_0x02600c80();
			uVar6 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar5,uVar6,0);
			uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar5,uVar6);
		}
		if ((n == pSVar1) || (pSVar1._stringLength == 0)) {
			return true;
		}
		if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		plVar4 = (long *)FUN_04b03eb8(0);
		if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
			uVar3 = (**(code **)(*plVar4 + 0x1c8))(plVar4,n,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
			return (bool)uVar3;
		}
		ThrowNullReferenceException();
	}

	public static bool IsTrim(Collider c)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if ("FloorTrim_" == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
			uVar5 = func_0x02600c80();
			uVar6 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar5,uVar6,0);
			uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar5,uVar6);
		}
		if (pSVar1 == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar5 = func_0x02600c80();
			uVar6 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar5,uVar6,0);
			uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar5,uVar6);
		}
		if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
			return true;
		}
		if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		plVar4 = (long *)FUN_04b03eb8(0);
		if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
			uVar2 = (**(code **)(*plVar4 + 0x1c8))(plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
			return (bool)uVar2;
		}
		ThrowNullReferenceException();
	}

	public static List<BoxCollider> Floors(Transform root)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Transform_o *x;
		System_Collections_Generic_List_BoxCollider__o *pSVar3;
		System_Object_array *source;
		System_Func_BoxCollider__bool__o **ppSVar4;
		System_Collections_Generic_IEnumerable_TSource__o *collection;
		undefined8 uVar5;
		System_Func_BoxCollider__bool__o *this;
		Wardraft_Dev_FloorGapScan___c_o *object;

		if (root != null) {
			x = UnityEngine_Transform.Find(root,"Interiors");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				pSVar3 =  func_0x02600c80(System_Collections_Generic_List<BoxCollider>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar3, Method_System_Collections_Generic_List<BoxCollider>__ctor__);
				return pSVar3;
			}
			if (x != null) {
				source = UnityEngine_Component.GetComponentsInChildren<object>(x,true,  Method_UnityEngine_Component_GetComponentsInChildren<BoxCollider>__);
				if ((Wardraft_Dev_FloorGapScan_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FloorGapScan_<>c_TypeInfo);
				}
				this = Wardraft_Dev_FloorGapScan_<>c.__9__10_0;
				if (this == null) {
					if ((Wardraft_Dev_FloorGapScan_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_FloorGapScan_<>c_TypeInfo);
					}
					object = Wardraft_Dev_FloorGapScan_<>c.__9;
					this =  func_0x02600c80(System_Func<BoxCollider,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(this,object, (longlong)Method_Wardraft_Dev_FloorGapScan_<>c_<Floors>b__10_0__, 0x0);
					ppSVar4 = &Wardraft_Dev_FloorGapScan_<>c.__9__10_0;
					*ppSVar4 = this;
					func_0x026009b8(ppSVar4,this);
				}
				collection = System_Linq_Enumerable.Where<object>(source, this,  Method_System_Linq_Enumerable_Where<BoxCollider>__);
				pMVar1 = Method_System_Linq_Enumerable_ToList<BoxCollider>__;
				if (*(long *)(Method_System_Linq_Enumerable_ToList<BoxCollider>__ + 0x38) == 0) {
					func_0x025e3510(Method_System_Linq_Enumerable_ToList<BoxCollider>__);
				}
				if (collection != null) {
					if ((*(byte *)(*(long *)(*(long *)(pMVar1 + 0x38) + 8) + 0x135) & 1) == 0) {
						func_0x025e34b4();
					}
					pSVar3 = func_0x02600c80();
					System_Collections_Generic_List<object>.ctor(pSVar3, collection, *(MethodInfo_355512C **)(*(long *)(pMVar1 + 0x38) + 0x10));
					return pSVar3;
				}
				uVar5 = func_0x02600a20(&"source");
				uVar5 = FUN_04e41aec(uVar5,0);
				FUN_02600b5c(uVar5,pMVar1);
			}
		}
		ThrowNullReferenceException();
	}

	public static List<ValueTuple<string, Rect>> Buildings(Transform root)
	{
		MethodInfo *pMVar1;
		System_Object_array *source;
		System_Func_MapBuildingInfo__bool__o **ppSVar2;
		System_Collections_Generic_IEnumerable_TSource__o *source_00;
		System_Func_MapBuildingInfo__ValueTuple_string__Rect___o **ppSVar3;
		System_Collections_Generic_IEnumerable_TResult__o *pSVar4;
		System_Collections_Generic_List_ValueTuple_string__Rect___o *pSVar5;
		undefined8 uVar6;
		System_Func_MapBuildingInfo__bool__o *this;
		System_Func_MapBuildingInfo__ValueTuple_string__Rect___o *__this_00;
		Wardraft_Dev_FloorGapScan___c_o *pWVar7;
		undefined1 auVar8 [16];

		auVar8._8_8_ = method;
		auVar8._0_8_ = root;
		if (root == null) {
			ThrowNullReferenceException(auVar8._0_8_,auVar8._8_8_);
		}
		source = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapBuildingInfo>__);
		if ((Wardraft_Dev_FloorGapScan_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FloorGapScan_<>c_TypeInfo);
		}
		this = Wardraft_Dev_FloorGapScan_<>c.__9__11_0;
		if (this == null) {
			if ((Wardraft_Dev_FloorGapScan_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FloorGapScan_<>c_TypeInfo);
			}
			pWVar7 = Wardraft_Dev_FloorGapScan_<>c.__9;
			this =  func_0x02600c80(System_Func<MapBuildingInfo,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(this,pWVar7, (longlong)Method_Wardraft_Dev_FloorGapScan_<>c_<Buildings>b__11_0__, 0x0);
			ppSVar2 = &Wardraft_Dev_FloorGapScan_<>c.__9__11_0;
			*ppSVar2 = this;
			func_0x026009b8(ppSVar2,this);
		}
		source_00 = System_Linq_Enumerable.Where<object>(source, this,  Method_System_Linq_Enumerable_Where<MapBuildingInfo>__);
		if ((Wardraft_Dev_FloorGapScan_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FloorGapScan_<>c_TypeInfo);
		}
		__this_00 = Wardraft_Dev_FloorGapScan_<>c.__9__11_1;
		if (__this_00 == null) {
			if ((Wardraft_Dev_FloorGapScan_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FloorGapScan_<>c_TypeInfo);
			}
			pWVar7 = Wardraft_Dev_FloorGapScan_<>c.__9;
			__this_00 =  func_0x02600c80(System_Func<MapBuildingInfo,_ValueTuple<string,_Rect>>_TypeInfo);
			System_Func<object,_ValueTuple<object,_Rect>>.ctor(__this_00,pWVar7, (longlong)Method_Wardraft_Dev_FloorGapScan_<>c_<Buildings>b__11_1__, 0x0);
			ppSVar3 = &Wardraft_Dev_FloorGapScan_<>c.__9__11_1;
			*ppSVar3 = __this_00;
			func_0x026009b8(ppSVar3,__this_00);
		}
		pSVar4 = System_Linq_Enumerable.Select<object,_ValueTuple<object,_Rect>>(source_00,__this_00,  Method_System_Linq_Enumerable_Select<MapBuildingInfo,_ValueTuple<string,_Rect>>__);
		pMVar1 = Method_System_Linq_Enumerable_ToList<ValueTuple<string,_Rect>>__;
		if (*(long *)(Method_System_Linq_Enumerable_ToList<ValueTuple<string,_Rect>>__ + 0x38) == 0) {
			func_0x025e3510(Method_System_Linq_Enumerable_ToList<ValueTuple<string,_Rect>>__);
		}
		if (pSVar4 != null) {
			if ((*(byte *)(*(long *)(*(long *)(pMVar1 + 0x38) + 8) + 0x135) & 1) == 0) {
				func_0x025e34b4();
			}
			pSVar5 = func_0x02600c80();
			FUN_0355f02c(pSVar5,pSVar4,*(undefined8 *)(*(long *)(pMVar1 + 0x38) + 0x10));
			return pSVar5;
		}
		uVar6 = func_0x02600a20(&"source");
		uVar6 = FUN_04e41aec(uVar6,0);
		FUN_02600b5c(uVar6,pMVar1);
	}

	public static string BuildingAt(List<ValueTuple<string, Rect>> b, Transform root, Vector3 world)
	{
		bool bVar1;
		System_String_o *pSVar2;
		UnityEngine_Vector3_o UVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;
		undefined8 uStack_58;
		undefined8 uStack_50;

		uStack_50 = 0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._list = 0x0;
		uStack_58 = 0;
		SStack_70._current = 0x0;
		if (root != null) {
			UVar3 = UnityEngine_Transform.InverseTransformPoint(root,world);
			if (b != null) {
				System_Collections_Generic_List<ValueTuple<object,_Rect>>.GetEnumerator(&SStack_70,b,  Method_System_Collections_Generic_List<ValueTuple<string,_Rect>>_GetEnumerator__);
				do {
					bVar1 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_Rect>>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Rect>>_MoveNext__);
					if (!bVar1) {
						pSVar2 = 0x0;
						break;
					}
				} while ((((uStack_58._4_4_ + uStack_50._4_4_ <= UVar3.z) || (UVar3.z < uStack_58._4_4_)) || (UVar3.x < (float)uStack_58)) || (pSVar2 = SStack_70._current, (float)uStack_58 + (float)uStack_50 <= UVar3.x));
				System_Collections_Generic_List_Enumerator<ValueTuple<object,_Rect>>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Rect>>_Dispose__);
				return pSVar2;
			}
		}
		ThrowNullReferenceException();
	}

	private static bool Solid(Vector3 c, Vector3 half)
	{
		UnityEngine_Quaternion_o orientation;
		bool bVar1;
		uint uVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar4;
		UnityEngine_Collider_array *pUVar5;
		UnityEngine_Object_o *this;
		uint uVar6;
		bool bVar7;

		if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar5 = Wardraft_Dev_FloorGapScan.buf;
		orientation = UnityEngine_Quaternion.identityQuaternion;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar2 = UnityEngine_Physics.OverlapBoxNonAlloc(c,half,pUVar5,orientation,-1,1);
		if ((int)uVar2 < 1) {
			bVar7 = false;
		}
		else {
			uVar6 = 0;
			bVar7 = true;
			do {
				if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar5 = Wardraft_Dev_FloorGapScan.buf;
				if (pUVar5 == null) {
		LAB_029469c0:
					ThrowNullReferenceException();
				}
				this = pUVar5[(int)uVar6];
				if (this == null) goto LAB_029469c0;
				pSVar3 = UnityEngine_Object.get_name(this);
				bVar1 = System_String.op_Equality(pSVar3,"Ground");
				if (!bVar1) {
					pSVar3 = UnityEngine_Object.get_name(this);
					pMVar4 = extraout_x1;
					if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_FloorGapScan_TypeInfo);
						pMVar4 = extraout_x1_00;
					}
					bVar1 = Wardraft_Dev_FloorGapScan.IsFloorName(pSVar3,pMVar4);
					if (!bVar1) {
						pMVar4 = extraout_x1_01;
						if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_02;
						}
						bVar1 = Wardraft_Dev_FloorGapScan.IsTrim(this,pMVar4);
						if (!bVar1) {
							return bVar7;
						}
					}
				}
				uVar6 = uVar6 + 1;
				bVar7 = (int)uVar6 < (int)uVar2;
			} while (uVar2 != uVar6);
		}
		return bVar7;
	}

	private static bool TrimAt(Vector3 c, Vector3 half)
	{
		UnityEngine_Quaternion_o orientation;
		bool bVar1;
		bool bVar2;
		uint uVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Collider_array *pUVar4;
		ulong uVar5;

		if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Dev_FloorGapScan.buf;
		orientation = UnityEngine_Quaternion.identityQuaternion;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar3 = UnityEngine_Physics.OverlapBoxNonAlloc(c,half,pUVar4,orientation,-1,1);
		if ((int)uVar3 < 1) {
			bVar1 = false;
		}
		else {
			uVar5 = 0;
			bVar1 = true;
			method_00 = extraout_x1;
			do {
				if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				pUVar4 = Wardraft_Dev_FloorGapScan.buf;
				bVar2 = Wardraft_Dev_FloorGapScan.IsTrim(pUVar4[uVar5],method_00);
				if (bVar2) {
					return bVar1;
				}
				uVar5 = uVar5 + 1;
				bVar1 = uVar5 < uVar3;
				method_00 = extraout_x1_01;
			} while (uVar3 != uVar5);
		}
		return bVar1;
	}

	public static bool SurfaceBelow(Vector3 p, float top, out float y, out Collider col)
	{
		UnityEngine_Vector3_o direction;
		bool bVar1;
		uint uVar2;
		UnityEngine_Collider_o *pUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_RaycastHit_array *pUVar4;
		ulong uVar5;
		long lVar6;
		undefined8 uVar7;
		undefined4 uVar9;
		undefined8 uVar8;
		ulong uVar10;
		undefined4 uVar11;
		uint uVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;

		UVar14.z = p.z;
		UVar14.x = p.x;
		*y = NAN;
		*col = 0x0;
		func_0x026009b8(col,0);
		direction = UnityEngine_Vector3.downVector;
		if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Dev_FloorGapScan.hits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		UVar14.y = top + 0.04;
		uVar10 = register0x00005040 & 0xffffffff00000000;
		uVar7 = 0;
		uVar2 = UnityEngine_Physics.RaycastNonAlloc(UVar14,direction,pUVar4,4.04,-1,1);
		if ((int)uVar2 < 1) {
			fVar13 = -INFINITY;
		}
		else {
			uVar5 = 0;
			uVar8 = 0xff800000;
			lVar6 = 0x20;
			do {
				uVar11 = (undefined4)(uVar10 >> 0x20);
				uVar9 = (undefined4)((ulong)uVar7 >> 0x20);
				if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Dev_FloorGapScan.hits;
				if (pUVar4 == null) goto LAB_02946df0;
				if ((uint)pUVar4.Length <= uVar5) goto LAB_02946df4;
				UVar14 = UnityEngine_RaycastHit.get_point(((long)pUVar4.m_Items + lVar6 + -0x20));
				uVar10 = CONCAT44(uVar11,UVar14.z);
				uVar7 = CONCAT44(uVar9,UVar14.y);
				if ((float)uVar8 < UVar14.y) {
					if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UVar14.x,uVar7,uVar10);
					}
					uVar12 = (uint)(uVar10 >> 0x20);
					uVar9 = (undefined4)((ulong)uVar7 >> 0x20);
					pUVar4 = Wardraft_Dev_FloorGapScan.hits;
					if (pUVar4 == null) {
		LAB_02946df0:
						ThrowNullReferenceException();
					}
					if ((uint)pUVar4.Length <= uVar5) {
		LAB_02946df4:
						ThrowIndexOutOfRangeException();
					}
					UVar14 = UnityEngine_RaycastHit.get_point(((long)pUVar4.m_Items + lVar6 + -0x20));
					uVar10 = (ulong)uVar12 << 0x20;
					uVar8 = CONCAT44(uVar9,UVar14.y);
					pUVar4 = Wardraft_Dev_FloorGapScan.hits;
					if (pUVar4 == null) goto LAB_02946df0;
					if ((uint)pUVar4.Length <= uVar5) goto LAB_02946df4;
					uVar7 = uVar8;
					pUVar3 = UnityEngine_RaycastHit.get_collider(((long)pUVar4.m_Items + lVar6 + -0x20));
					*col = pUVar3;
					func_0x026009b8(col,pUVar3);
				}
				fVar13 = (float)uVar8;
				uVar5 = uVar5 + 1;
				lVar6 = lVar6 + 0x2c;
			} while (uVar2 != uVar5);
		}
		x = *col;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			*y = fVar13;
		}
		return (bool)(~bVar1 & 1);
	}

	public static FloorGapScan.Result Scan(Transform root)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		Il2CppObject *pIVar4;
		bool bVar5;
		bool bVar6;
		Wardraft_Dev_FloorGapScan_Result_o *this;
		System_Collections_Generic_List_BoxCollider__o *__this_00;
		System_Collections_Generic_List_ValueTuple_string__Rect___o *b;
		long lVar7;
		System_String_o *pSVar8;
		Wardraft_Dev_FloorGapScan_c *pWVar9;
		Wardraft_Dev_FloorGapScan_Issue_o *__this_01;
		UnityEngine_Object_o *pUVar10;
		UnityEngine_Collider_o *c;
		System_Collections_Generic_List_FloorGapScan_Issue__o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar11;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar12;
		Wardraft_Dev_FloorGapScan_Issue_array *pWVar13;
		uint uVar14;
		ulong uVar15;
		long lVar16;
		int iVar17;
		ulong uVar18;
		int iVar19;
		float fVar20;
		float fVar21;
		float fVar22;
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
		float fVar33;
		float fVar34;
		UnityEngine_Vector3_o world;
		UnityEngine_Vector3_o c_00;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o c_01;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o half;
		UnityEngine_Vector3_o half_00;
		UnityEngine_Vector3_o direction;
		undefined1 auVar35 [16];
		float fStack_120;
		float fStack_118;
		float fStack_114;
		float fStack_110;
		float fStack_10c;
		float fStack_108;
		float fStack_104;
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_Object_o *pUStack_d0;
		float fStack_c4;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		fStack_c4 = 0.0;
		pUStack_d0 = 0x0;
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
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		UnityEngine_Physics.SyncTransforms();
		auVar35 = func_0x02600c80(Wardraft_Dev_FloorGapScan_Result_TypeInfo);
		this = auVar35._0_8_;
		Wardraft_Dev_FloorGapScan_Result.ctor(this,auVar35._8_8_);
		pMVar11 = extraout_x1_00;
		if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar11 = extraout_x1_01;
		}
		__this_00 = Wardraft_Dev_FloorGapScan.Floors(root,pMVar11);
		b = Wardraft_Dev_FloorGapScan.Buildings(root,method_00);
		this.floors = __this_00._size;
		System_Collections_Generic_List<object>.GetEnumerator(&fStack_118, __this_00,  Method_System_Collections_Generic_List<BoxCollider>_GetEnumerator__);
		SStack_c0._current = CONCAT44(fStack_104,fStack_108);
		do {
			do {
				bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_MoveNext__);
				pIVar4 = SStack_c0._current;
				if (!bVar5) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_Dispose__);
					return this;
				}
				UnityEngine_Collider.get_bounds(&fStack_118,SStack_c0._current);
				fVar29 = fStack_104;
				fVar26 = fStack_108;
				fVar3 = fStack_10c;
				fVar28 = fStack_110;
				fVar24 = fStack_114;
				fVar27 = fStack_118;
				lVar7 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
				uVar15 = *(ulong *)(lVar7 + 0x18);
				fVar23 = (UnityEngine_Vector3.rightVector).z;
				*(undefined8 *)(lVar7 + 0x20) = *(undefined8 *)&UnityEngine_Vector3.rightVector;
				*(float *)(lVar7 + 0x28) = fVar23;
				if (cRam0000000005e091e5 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e091e5 = '\x01';
					uVar15 = *(ulong *)(lVar7 + 0x18);
				}
				uVar14 = (uint)uVar15;
				fVar23 = (UnityEngine_Vector3.leftVector).z;
				*(undefined8 *)(lVar7 + 0x2c) = *(undefined8 *)&UnityEngine_Vector3.leftVector;
				*(float *)(lVar7 + 0x34) = fVar23;
				if (cRam0000000005e09133 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09133 = '\x01';
					uVar15 = *(ulong *)(lVar7 + 0x18);
					uVar14 = (uint)uVar15;
				}
				fVar23 = (UnityEngine_Vector3.forwardVector).z;
				*(undefined8 *)(lVar7 + 0x38) = *(undefined8 *)&UnityEngine_Vector3.forwardVector;
				*(float *)(lVar7 + 0x40) = fVar23;
				if (cRam0000000005e09255 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09255 = '\x01';
					uVar15 = *(ulong *)(lVar7 + 0x18);
					uVar14 = (uint)uVar15;
				}
				uVar15 = uVar15 & 0xffffffff;
				fVar23 = (UnityEngine_Vector3.backVector).z;
				*(undefined8 *)(lVar7 + 0x44) = *(undefined8 *)&UnityEngine_Vector3.backVector;
				*(float *)(lVar7 + 0x4c) = fVar23;
			} while ((int)uVar14 < 1);
			fVar23 = fVar27 + fVar3;
			fVar24 = fVar24 + fVar26;
			uVar18 = 0;
			fVar26 = fVar28 + fVar29;
			fVar27 = fVar27 - fVar3;
			fVar28 = fVar28 - fVar29;
			do {
				lVar16 = lVar7 + uVar18 * 0xc;
				fVar20 = *(float *)(lVar16 + 0x28);
				fVar29 = fVar23;
				fVar3 = fVar27;
				if (ABS(fVar20) <= 0.5) {
					fVar29 = fVar26;
					fVar3 = fVar28;
				}
				fVar31 = fVar29 - fVar3;
				if (0.02 <= fVar31) {
					fVar25 = *(float *)(lVar16 + 0x20);
					fStack_120 = fVar23;
					if (((fVar25 <= 0.5) && (fStack_120 = fVar27, -0.5 <= fVar25)) && (fStack_120 = fVar26, fVar20 <= 0.5)) {
						fStack_120 = fVar28;
					}
					fVar21 = *(float *)(lVar16 + 0x24);
					if (fVar31 <= 0.12) {
						iVar19 = 0;
					}
					else {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar31 = (fVar31 + -0.06) / 0.2;
						iVar19 = -0x80000000;
						if ((float)(int)fVar31 != INFINITY) {
							iVar19 = (int)fVar31;
						}
						if (iVar19 < 2) {
							iVar19 = 1;
						}
					}
					iVar17 = 0;
					fVar31 = fVar24 + fVar21 * 0.03;
					do {
						fVar22 = (fVar3 + fVar29) * 0.5;
						if (iVar19 != 0) {
							fVar22 = (float)iVar17 / (float)iVar19;
							if ((float)iVar17 / (float)iVar19 < 0.0) {
								fVar22 = 0.0;
							}
							fVar22 = fVar3 + 0.03 + ((fVar29 + -0.03) - (fVar3 + 0.03)) * fVar22;
						}
						fVar1 = fVar22;
						fVar2 = fStack_120;
						if (ABS(fVar20) <= 0.5) {
							fVar1 = fStack_120;
							fVar2 = fVar22;
						}
						if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar34 = fVar25 * 0.03 + fVar1;
						fVar22 = fVar20 * 0.03 + fVar2;
						world.y = fVar31;
						world.x = fVar34;
						world.z = fVar22;
						pSVar8 = Wardraft_Dev_FloorGapScan.BuildingAt(b,root,world,in_x2);
						if (pSVar8 != null) {
							this.samples = this.samples + 1;
							pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar33 = (pUVar12.upVector).x;
							fVar32 = (pUVar12.upVector).y;
							fVar30 = (pUVar12.upVector).z;
							pWVar9 = Wardraft_Dev_FloorGapScan_TypeInfo;
							if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
								pWVar9 = func_0x02600b6c();
							}
							c_00.x = fVar34 + fVar33 * 0.05;
							c_00.y = fVar31 + fVar32 * 0.05;
							c_00.z = fVar22 + fVar30 * 0.05;
							half.z = 0.01;
							half.x = 0.01;
							half.y = 0.04;
							bVar5 = Wardraft_Dev_FloorGapScan.Solid(c_00,half,pWVar9);
							if (!bVar5) {
								if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								p.y = fVar31;
								p.x = fVar34;
								p.z = fVar22;
								bVar5 = Wardraft_Dev_FloorGapScan.SurfaceBelow(p,fVar24,&fStack_c4,(UnityEngine_Collider_o **)&pUStack_d0,in_x2);
								fVar22 = fStack_c4;
								if ((fStack_c4 < fVar24 + -0.003) || (!bVar5)) {
									pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar30 = (pUVar12.downVector).x;
									fVar34 = (pUVar12.downVector).y;
									fVar32 = (pUVar12.downVector).z;
									pWVar9 = Wardraft_Dev_FloorGapScan_TypeInfo;
									if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
										pWVar9 = func_0x02600b6c();
									}
									c_01.x = fVar25 * 0.006 + fVar1 + fVar30 * 0.003;
									c_01.z = fVar20 * 0.006 + fVar2 + fVar32 * 0.003;
									c_01.y = fVar24 + fVar21 * 0.006 + fVar34 * 0.003;
									half_00.z = 0.003;
									half_00.x = 0.003;
									half_00.y = 0.002;
									bVar6 = Wardraft_Dev_FloorGapScan.TrimAt(c_01,half_00,pWVar9);
									if (!bVar6) {
										__this_01 =  func_0x02600c80(Wardraft_Dev_FloorGapScan_Issue_TypeInfo);
										System_Object.ctor(__this_01);
										__this_01.floor = pIVar4;
										func_0x026009b8();
										__this_01.where = pSVar8;
										(__this_01.edge).z = fVar2;
										(__this_01.normal).x = fVar25;
										if (!bVar5) {
											fVar22 = NAN;
										}
										(__this_01.edge).x = fVar1;
										(__this_01.edge).y = fVar24;
										(__this_01.normal).y = fVar21;
										(__this_01.normal).z = fVar20;
										__this_01.top = fVar24;
										__this_01.lower = fVar22;
										func_0x026009b8(&__this_01.where,pSVar8);
										pUVar10 = pUStack_d0;
										if (bVar5) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar5 = UnityEngine_Object.op_Inequality(pUVar10,null);
											if (!bVar5) goto LAB_02947634;
											pSVar8 = UnityEngine_Object.get_name(pUStack_d0);
											bVar5 = System_String.op_Equality(pSVar8,"Ground");
											if (!bVar5) goto LAB_02947634;
											__this_01.kind = "ground";
											func_0x026009b8();
										}
										else {
		LAB_02947634:
											__this_01.kind = "edge";
											func_0x026009b8();
										}
										pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar30 = (pUVar12.upVector).x;
										fVar34 = (pUVar12.upVector).y;
										fVar22 = (pUVar12.upVector).z;
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										origin.x = fVar25 * 0.002 + fVar1 + fVar30 * 0.03;
										origin.z = fVar20 * 0.002 + fVar2 + fVar22 * 0.03;
										origin.y = fVar24 + fVar21 * 0.002 + fVar34 * 0.03;
										in_x2 = 0x1;
										direction.y = fVar21;
										direction.x = fVar25;
										direction.z = fVar20;
										bVar5 = UnityEngine_Physics.Raycast(origin,direction,&UStack_100,0.2,-1,1);
										if (bVar5) {
											pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_100);
											pSVar8 = UnityEngine_Object.get_name(pUVar10);
											pMVar11 = extraout_x1_02;
											if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
												pMVar11 = extraout_x1_03;
											}
											bVar5 = Wardraft_Dev_FloorGapScan.IsFloorName(pSVar8,pMVar11);
											if (!bVar5) {
												c = UnityEngine_RaycastHit.get_collider(&UStack_100);
												pMVar11 = extraout_x1_04;
												if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar11 = extraout_x1_05;
												}
												bVar5 = Wardraft_Dev_FloorGapScan.IsTrim(c,pMVar11);
												if (!bVar5) {
													pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_100);
													pSVar8 = UnityEngine_Object.get_name(pUVar10);
													in_x2 = 0x0;
													bVar5 = System_String.op_Inequality(pSVar8,"Ground");
													if (bVar5) {
														__this_01.kind = "gap";
														func_0x026009b8();
														fVar22 = UnityEngine_RaycastHit.get_distance(&UStack_100);
														__this_01.gap = fVar22;
													}
												}
											}
										}
										pMVar11 = Method_System_Collections_Generic_List<FloorGapScan_Issue>_Add__;
										__this_02 = this.issues;
										pWVar13 = __this_02._items;
										__this_02._version = __this_02._version + 1;
										uVar14 = __this_02._size;
										if (uVar14 < (uint)pWVar13.Length) {
											__this_02._size = uVar14 + 1;
											pWVar13[(int)uVar14] = __this_01;
											func_0x026009b8(pWVar13.m_Items + (int)uVar14,__this_01);
										}
										else {
											in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70);
											System_Collections_Generic_List<object>.AddWithResize(__this_02, __this_01,in_x2);
										}
									}
								}
							}
						}
						iVar17 = iVar17 + 1;
					} while (iVar17 <= iVar19);
					uVar15 = (ulong)*(uint *)(lVar7 + 0x18);
				}
				uVar18 = uVar18 + 1;
			} while ((long)uVar18 < (long)(int)uVar15);
		} while( true );
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Collider_array *pUVar4;
		Wardraft_Dev_FloorGapScan_StaticFields *pWVar5;

		pUVar4 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0x40);
		Wardraft_Dev_FloorGapScan.buf = pUVar4;
		pWVar5 = Wardraft_Dev_FloorGapScan_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

