// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class MapGlitchScan.Result.<>c // TypeDefIndex: 1258
{
	// Fields
	public static readonly MapGlitchScan.Result.<>c <>9; // 0x0
	public static Func<List<string>, int> <>9__2_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MapGlitchScan_Result___c_o *this;
		Wardraft_Dev_MapGlitchScan_Result___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_MapGlitchScan_Result_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_MapGlitchScan_Result_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_MapGlitchScan_Result_<>c_TypeInfo.static_fields;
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

	internal int <get_Total>b__2_0(List<string> l)
	{
		if (l != null) {
			return l._size;
		}
		ThrowNullReferenceException(this);
	}
}

// Namespace: 
public sealed class MapGlitchScan.Result // TypeDefIndex: 1259
{
	// Fields
	public readonly Dictionary<string, List<string>> Hits; // 0x10

	// Properties
	public int Total { get; }

	// Methods

	public int get_Total()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSVar4;
		System_Func_List_string___int__o **ppSVar5;
		long *plVar6;
		undefined8 *puVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		long lVar10;
		ulong uVar11;
		int iVar12;
		int *piVar13;
		System_Func_List_string___int__o *__this_00;
		Wardraft_Dev_MapGlitchScan_Result___c_o *object;

		if (this.Hits == null) {
			ThrowNullReferenceException(0,method);
		}
		pSVar4 = System_Collections_Generic_Dictionary<object,_object>.get_Values(this.Hits,  Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Values__);
		if ((Wardraft_Dev_MapGlitchScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MapGlitchScan_Result_<>c_TypeInfo);
		}
		__this_00 = Wardraft_Dev_MapGlitchScan_Result_<>c.__9__2_0;
		if (__this_00 == null) {
			if ((Wardraft_Dev_MapGlitchScan_Result_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MapGlitchScan_Result_<>c_TypeInfo);
			}
			object = Wardraft_Dev_MapGlitchScan_Result_<>c.__9;
			__this_00 =  func_0x02600c80(System_Func<List<string>,_int>_TypeInfo);
			System_Func<object,_int>.ctor(__this_00,object, (longlong)Method_Wardraft_Dev_MapGlitchScan_Result_<>c_<get_Total>b__2_0__, 0x0);
			ppSVar5 = &Wardraft_Dev_MapGlitchScan_Result_<>c.__9__2_0;
			*ppSVar5 = __this_00;
			func_0x026009b8(ppSVar5,__this_00);
		}
		pMVar1 = Method_System_Linq_Enumerable_Sum<List<string>>__;
		lVar10 = *(long *)(Method_System_Linq_Enumerable_Sum<List<string>>__ + 0x38);
		if (lVar10 == 0) {
			func_0x025e3510(Method_System_Linq_Enumerable_Sum<List<string>>__);
			lVar10 = *(long *)(pMVar1 + 0x38);
		}
		plVar6 = (long *)FUN_03177aec(pSVar4,__this_00,*(undefined8 *)(lVar10 + 0x10));
		if (plVar6 == (long *)0x0) {
			func_0x02600a20(&"source");
			uVar8 = FUN_04e41aec();
			uVar9 = func_0x02600a20(&Method_System_Linq_Enumerable_Sum__);
			FUN_02600b5c(uVar8,uVar9);
		}
		lVar10 = *plVar6;
		uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
		if (uVar11 != 0) {
			piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
			do {
				if (*(System_Collections_Generic_IEnumerable_int__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerable<int>_TypeInfo) {
					puVar7 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
					goto LAB_04e41f60;
				}
				uVar11 = uVar11 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar11 != 0);
		}
		puVar7 = (undefined8 *) func_0x025e35b8(plVar6,System_Collections_Generic_IEnumerable<int>_TypeInfo,0);
		LAB_04e41f60:
		plVar6 = (long *)(*(code *)*puVar7)(plVar6,puVar7[1]);
		iVar12 = 0;
		do {
			lVar10 = *plVar6;
			uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar11 != 0) {
				piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar7 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
						goto LAB_04e41fe0;
					}
					uVar11 = uVar11 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar11 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_04e41fe0:
			uVar11 = (*(code *)*puVar7)(plVar6,puVar7[1]);
			if ((uVar11 & 1) == 0) {
				if (plVar6 == (long *)0x0) {
					return iVar12;
				}
				lVar10 = *plVar6;
				uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
				if (uVar11 == 0) goto LAB_04e420a0;
				piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				break;
			}
			lVar10 = *plVar6;
			uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar11 != 0) {
				piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_int__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<int>_TypeInfo) {
						puVar7 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
						goto LAB_04e4203c;
					}
					uVar11 = uVar11 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar11 != 0);
			}
			puVar7 = (undefined8 *) func_0x025e35b8(plVar6,System_Collections_Generic_IEnumerator<int>_TypeInfo,0);
		LAB_04e4203c:
			iVar3 = (*(code *)*puVar7)(plVar6,puVar7[1]);
			bVar2 = SCARRY4(iVar12,iVar3);
			iVar12 = iVar3 + iVar12;
			if (bVar2) {
				uVar8 = func_0x02600c98();
				FUN_02600b5c(uVar8,Method_System_Linq_Enumerable_Sum__);
			}
		} while( true );
		while( true ) {
			uVar11 = uVar11 - 1;
			piVar13 = piVar13 + 4;
			if (uVar11 == 0) break;
			if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
				puVar7 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
				goto LAB_04e420bc;
			}
		}
		LAB_04e420a0:
		puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_04e420bc:
		(*(code *)*puVar7)(plVar6,puVar7[1]);
		return iVar12;
	}

	public string Summary(int examples = 4)
	{
		Il2CppObject *arg0;
		Il2CppObject *source;
		bool bVar1;
		System_Text_StringBuilder_o *__this_00;
		Il2CppObject *arg1;
		System_String_o *pSVar2;
		System_Collections_Generic_IEnumerable_string__o *values;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_b8;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_90;

		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(__this_00);
		if (this.Hits != null) {
			System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_b8,this.Hits,  Method_System_Collections_Generic_Dictionary<string,_List<string>>_GetEnumerator__);
			SStack_90._dictionary =  CONCAT44(SStack_b8._dictionary._4_4_,SStack_b8._dictionary._0_4_);
			SStack_90._version = SStack_b8._version;
			SStack_90._index = SStack_b8._index;
			SStack_90._current.value = SStack_b8._current.value;
			SStack_90._current.key = SStack_b8._current.key;
			SStack_90._getEnumeratorRetType = SStack_b8._getEnumeratorRetType;
			SStack_90._36_4_ = SStack_b8._36_4_;
			while( true ) {
				bVar1 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_List<string>>_MoveNext__);
				source = SStack_90._current.value;
				arg0 = SStack_90._current.key;
				if (!bVar1) break;
				SStack_b8._dictionary._0_4_ = *(undefined4 *)&SStack_90._current.value[1].monitor;
				arg1 = func_0x02600b74(int_TypeInfo,&SStack_b8);
				pSVar2 = System_String.Format("{0} {1}",arg0,arg1);
				System_Text_StringBuilder.Append(__this_00,pSVar2);
				if (0 < *(int *)&source[1].monitor) {
					values =  System_Linq_Enumerable.Take<object>(source,examples, Method_System_Linq_Enumerable_Take<string>__);
					pSVar2 = System_String.Join("; ",values);
					pSVar2 = System_String.Concat(" (e.g. ",pSVar2,")");
					System_Text_StringBuilder.Append(__this_00,pSVar2);
				}
				System_Text_StringBuilder.AppendLine(__this_00);
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_List<string>>_Dispose__);
			if (__this_00 != null) {
				pSVar2 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
				return pSVar2;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_string__List_string___o *__this_00;
		System_Collections_Generic_List_object__o *pSVar1;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_List<string>>_TypeInfo, method);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_List<string>>__ctor__);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1,Method_System_Collections_Generic_List<string>__ctor__);
		if (__this_00 != null) {
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "InvisibleCollider",pSVar1,  Method_System_Collections_Generic_Dictionary<string,_List<string>>_Add__);
			pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar1,Method_System_Collections_Generic_List<string>__ctor__);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "NoCollider",pSVar1,  Method_System_Collections_Generic_Dictionary<string,_List<string>>_Add__);
			pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar1,Method_System_Collections_Generic_List<string>__ctor__);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "ColliderTooSmall",pSVar1,  Method_System_Collections_Generic_Dictionary<string,_List<string>>_Add__);
			pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar1,Method_System_Collections_Generic_List<string>__ctor__);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "ZFighting",pSVar1,  Method_System_Collections_Generic_Dictionary<string,_List<string>>_Add__);
			pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar1,Method_System_Collections_Generic_List<string>__ctor__);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "PokeThrough",pSVar1,  Method_System_Collections_Generic_Dictionary<string,_List<string>>_Add__);
			pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar1,Method_System_Collections_Generic_List<string>__ctor__);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "Floating",pSVar1,  Method_System_Collections_Generic_Dictionary<string,_List<string>>_Add__);
			this.Hits = __this_00;
			func_0x026009b8(&this.Hits,__this_00);
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
private struct MapGlitchScan.Face // TypeDefIndex: 1260
{
	// Fields
	public Vector3 c; // 0x0
	public Vector3 n; // 0xC
	public Vector3 u; // 0x18
	public Vector3 v; // 0x24
	public float hu; // 0x30
	public float hv; // 0x34
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class MapGlitchScan.<>c // TypeDefIndex: 1261
{
	// Fields
	public static readonly MapGlitchScan.<>c <>9; // 0x0
	public static Func<MeshRenderer, bool> <>9__7_2; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MapGlitchScan___c_o *this;
		Wardraft_Dev_MapGlitchScan___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_MapGlitchScan_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_MapGlitchScan_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_MapGlitchScan_<>c_TypeInfo.static_fields;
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

	internal bool <Scan>b__7_2(MeshRenderer m)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_MeshFilter_o *pUVar5;
		System_String_o *pSVar6;
		long lVar7;
		undefined8 uVar8;
		ulong uVar9;
		ulong uVar10;
		long lVar11;

		if (m != null) {
			pUVar4 =  UnityEngine_Component.GetComponent<object>(m,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar3) {
				return false;
			}
			pUVar5 =  UnityEngine_Component.GetComponent<object>(m,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
			this = 0x0;
			if (pUVar5 != null) {
				pUVar4 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar5);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (!bVar3) {
					return false;
				}
				pUVar5 =  UnityEngine_Component.GetComponent<object>(m,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
				this = 0x0;
				if (pUVar5 != null) {
					pUVar4 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar5);
					this = 0x0;
					if (pUVar4 != null) {
						pSVar6 = UnityEngine_Object.get_name(pUVar4);
						if (pSVar6 == "Cube") {
							return true;
						}
						if (pSVar6 == null) {
							return false;
						}
						if ("Cube" == null) {
							return false;
						}
						if (pSVar6._stringLength == "Cube"._stringLength) {
							puVar1 = &pSVar6._firstChar;
							puVar2 = &"Cube"._firstChar;
							lVar11 = (long)pSVar6._stringLength << 1;
							if (puVar1 != puVar2) {
								lVar7 = FUN_04b9ca54(0,0,lVar11,0);
								uVar8 = FUN_04b9ca60(lVar11,0);
								uVar9 = FUN_04b9ca6c(uVar8,0);
								if (7 < uVar9) {
									lVar11 = FUN_04b9ca80(uVar8,8,0);
									while( true ) {
										uVar9 = FUN_04b9ca6c(lVar11,0);
										uVar10 = FUN_04b9ca6c(lVar7,0);
										if (uVar9 <= uVar10) {
											return *(long *)((long)puVar1 + lVar11) == *(long *)((long)puVar2 + lVar11);
										}
										uVar9 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar7), *(undefined8 *)((long)puVar2 + lVar7),0);
										if ((uVar9 & 1) != 0) break;
										lVar7 = FUN_04b9ca78(lVar7,8,0);
									}
									return false;
								}
								uVar9 = FUN_04b9ca6c(uVar8,0);
								uVar10 = FUN_04b9ca6c(lVar7,0);
								if (uVar10 < uVar9) {
									do {
										bVar3 = *(char *)((long)puVar1 + lVar7) == *(char *)((long)puVar2 + lVar7);
										if (!bVar3) {
											return bVar3;
										}
										lVar7 = FUN_04b9ca78(lVar7,1,0);
										uVar9 = FUN_04b9ca6c(uVar8,0);
										uVar10 = FUN_04b9ca6c(lVar7,0);
									} while (uVar10 < uVar9);
									return bVar3;
								}
							}
							return true;
						}
						return false;
					}
				}
			}
		}
		ThrowNullReferenceException(this);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MapGlitchScan.<>c__DisplayClass7_0 // TypeDefIndex: 1262
{
	// Fields
	public Transform root; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Scan>b__0(Collider c)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *t;
		UnityEngine_Transform_o *root;

		if (c != null) {
			bVar1 = UnityEngine_Collider.get_enabled(c);
			if (bVar1) {
				__this_00 = UnityEngine_Component.get_gameObject(c);
				if (__this_00 == null) goto LAB_02a5f004;
				bVar1 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
				if ((bVar1) && (bVar1 = UnityEngine_Collider.get_isTrigger(c), !bVar1)) {
					t = UnityEngine_Component.get_transform(c);
					root = this.root;
					if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_MapGlitchScan_TypeInfo);
					}
					bVar1 = Wardraft_Dev_MapGlitchScan.Skip(t,root);
					return !bVar1;
				}
			}
			return false;
		}
		LAB_02a5f004:
		ThrowNullReferenceException();
	}

	internal bool <Scan>b__1(MeshRenderer m)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *t;
		UnityEngine_Transform_o *root;

		if (m != null) {
			bVar1 = UnityEngine_Renderer.get_enabled(m);
			if (bVar1) {
				__this_00 = UnityEngine_Component.get_gameObject(m);
				if (__this_00 == null) goto LAB_02a5f0c4;
				bVar1 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
				if (bVar1) {
					t = UnityEngine_Component.get_transform(m);
					root = this.root;
					if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_MapGlitchScan_TypeInfo);
					}
					bVar1 = Wardraft_Dev_MapGlitchScan.Skip(t,root);
					return !bVar1;
				}
			}
			return false;
		}
		LAB_02a5f0c4:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MapGlitchScan.<>c__DisplayClass7_1 // TypeDefIndex: 1263
{
	// Fields
	public Collider c; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Scan>b__3(MeshRenderer m)
	{
		byte bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;

		if (m != null) {
			pUVar2 = UnityEngine_Component.get_transform(m);
			if (this.c != null) {
				pUVar3 = UnityEngine_Component.get_transform(this.c);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = FUN_0546718c(pUVar2,pUVar3);
				return (bool)(~bVar1 & 1);
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MapGlitchScan.<Faces>d__10 : IEnumerable<MapGlitchScan.Face>, IEnumerable, IEnumerator<MapGlitchScan.Face>, IEnumerator, IDisposable // TypeDefIndex: 1264
{
	// Fields
	private int <>1__state; // 0x10
	private MapGlitchScan.Face <>2__current; // 0x14
	private int <>l__initialThreadId; // 0x4C
	private Transform t; // 0x50
	public Transform <>3__t; // 0x58
	private ValueTuple<Vector3, float, Vector3, float, Vector3, float>[] <>7__wrap1; // 0x60
	private int <>7__wrap2; // 0x68
	private Vector3 <n>5__4; // 0x6C
	private float <hn>5__5; // 0x78
	private Vector3 <u>5__6; // 0x7C
	private float <hu>5__7; // 0x88
	private Vector3 <v>5__8; // 0x8C
	private float <hv>5__9; // 0x98
	private float[] <>7__wrap9; // 0xA0
	private int <>7__wrap10; // 0xA8

	// Properties
	private MapGlitchScan.Face System.Collections.Generic.IEnumerator<Wardraft.Dev.MapGlitchScan.Face>.Current { get; }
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
		int iVar2;
		System_ValueTuple_Vector3__float__Vector3__float__Vector3__float__array *pSVar3;
		System_Single_array *pSVar4;
		System_ValueTuple_Vector3__float__Vector3__float__Vector3__float__array **ppSVar5;
		uint uVar6;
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
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o item1;
		UnityEngine_Vector3_o item3;
		UnityEngine_Vector3_o item5;
		System_ValueTuple_Vector3__float__Vector3__float__Vector3__float__o SStack_160;
		UnityEngine_Vector3_o UStack_130;
		float fStack_124;
		UnityEngine_Vector3_o UStack_120;
		float fStack_114;
		UnityEngine_Vector3_o UStack_110;
		float fStack_104;
		System_ValueTuple_Vector3__float__Vector3__float__Vector3__float__o SStack_100;
		UnityEngine_Vector3_o UStack_d0;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		float fStack_b4;
		UnityEngine_Vector3_o UStack_b0;
		float fStack_a4;
		System_ValueTuple_Vector3__float__Vector3__float__Vector3__float__o SStack_a0;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			uVar6 = this.__7__wrap10 + 1;
			this.__7__wrap10 = uVar6;
			goto LAB_02a5f538;
		}
		if (this.__1__state != 0) {
			return false;
		}
		this.__1__state = -1;
		if (this.t != null) {
			UVar17 = UnityEngine_Transform.get_lossyScale(this.t);
			if (this.t != null) {
				item1 = UnityEngine_Transform.get_right(this.t);
				if (this.t != null) {
					item3 = UnityEngine_Transform.get_up(this.t);
					if (this.t != null) {
						item5 = UnityEngine_Transform.get_forward(this.t);
						pSVar3 =  func_0x02600adc(System_ValueTuple<Vector3,_float,_Vector3,_float,_Vector3,_float>___TypeInfo,3);
						fVar7 = ABS(UVar17.x * 0.5);
						fVar9 = ABS(UVar17.z * 0.5);
						SStack_a0.Item3.z = 0.0;
						SStack_a0.Item4 = 0.0;
						SStack_a0.Item3.x = 0.0;
						SStack_a0.Item3.y = 0.0;
						SStack_a0.Item5.z = 0.0;
						SStack_a0.Item6 = 0.0;
						SStack_a0.Item5.x = 0.0;
						SStack_a0.Item5.y = 0.0;
						SStack_a0.Item1.z = 0.0;
						SStack_a0.Item2 = 0.0;
						SStack_a0.Item1.x = 0.0;
						SStack_a0.Item1.y = 0.0;
						fVar13 = ABS(UVar17.y * 0.5);
						System_ValueTuple<Vector3,_float,_Vector3,_float,_Vector3,_float>.ctor(&SStack_a0,item1,fVar7,item3,fVar13,item5,fVar9,  Method_System_ValueTuple<Vector3,_float,_Vector3,_float,_Vector3,_float>__ctor__);
						if (pSVar3 !=  0x0) {
							UStack_d0.z = SStack_a0.Item1.z;
							fStack_c4 = SStack_a0.Item2;
							UStack_d0.x = SStack_a0.Item1.x;
							UStack_d0.y = SStack_a0.Item1.y;
							UStack_c0.z = SStack_a0.Item3.z;
							fStack_b4 = SStack_a0.Item4;
							UStack_c0.x = SStack_a0.Item3.x;
							UStack_c0.y = SStack_a0.Item3.y;
							UStack_b0.z = SStack_a0.Item5.z;
							fStack_a4 = SStack_a0.Item6;
							UStack_b0.x = SStack_a0.Item5.x;
							UStack_b0.y = SStack_a0.Item5.y;
							if ((int)pSVar3.Length != 0) {
								*(undefined8 *)&pSVar3[0].Item3.z = SStack_a0._24_8_;
								pSVar3[0].Item3.x = SStack_a0.Item3.x;
								pSVar3[0].Item3.y = SStack_a0.Item3.y;
								*(undefined8 *)&pSVar3[0].Item5.z = SStack_a0._40_8_;
								pSVar3[0].Item5.x = SStack_a0.Item5.x;
								pSVar3[0].Item5.y = SStack_a0.Item5.y;
								*(undefined8 *)&pSVar3[0].Item1.z = SStack_a0._8_8_;
								pSVar3[0].Item1.x = SStack_a0.Item1.x;
								pSVar3[0].Item1.y = SStack_a0.Item1.y;
								SStack_100.Item3.z = 0.0;
								SStack_100.Item4 = 0.0;
								SStack_100.Item3.x = 0.0;
								SStack_100.Item3.y = 0.0;
								SStack_100.Item5.z = 0.0;
								SStack_100.Item6 = 0.0;
								SStack_100.Item5.x = 0.0;
								SStack_100.Item5.y = 0.0;
								SStack_100.Item1.z = 0.0;
								SStack_100.Item2 = 0.0;
								SStack_100.Item1.x = 0.0;
								SStack_100.Item1.y = 0.0;
								System_ValueTuple<Vector3,_float,_Vector3,_float,_Vector3,_float>.ctor(&SStack_100,item3,fVar13,item5,fVar9,item1,fVar7,  Method_System_ValueTuple<Vector3,_float,_Vector3,_float,_Vector3,_float>__ctor__);
								UStack_120.z = SStack_100.Item3.z;
								fStack_114 = SStack_100.Item4;
								UStack_120.x = SStack_100.Item3.x;
								UStack_120.y = SStack_100.Item3.y;
								UStack_110.z = SStack_100.Item5.z;
								fStack_104 = SStack_100.Item6;
								UStack_110.x = SStack_100.Item5.x;
								UStack_110.y = SStack_100.Item5.y;
								UStack_130.z = SStack_100.Item1.z;
								fStack_124 = SStack_100.Item2;
								UStack_130.x = SStack_100.Item1.x;
								UStack_130.y = SStack_100.Item1.y;
								if (1 < (uint)pSVar3.Length) {
									*(undefined8 *)&pSVar3[1].Item3.z = SStack_100._24_8_;
									pSVar3[1].Item3.x = SStack_100.Item3.x;
									pSVar3[1].Item3.y = SStack_100.Item3.y;
									*(undefined8 *)&pSVar3[1].Item5.z = SStack_100._40_8_;
									pSVar3[1].Item5.x = SStack_100.Item5.x;
									pSVar3[1].Item5.y = SStack_100.Item5.y;
									*(undefined8 *)&pSVar3[1].Item1.z = SStack_100._8_8_;
									pSVar3[1].Item1.x = SStack_100.Item1.x;
									pSVar3[1].Item1.y = SStack_100.Item1.y;
									SStack_160.Item3.z = 0.0;
									SStack_160.Item4 = 0.0;
									SStack_160.Item3.x = 0.0;
									SStack_160.Item3.y = 0.0;
									SStack_160.Item5.z = 0.0;
									SStack_160.Item6 = 0.0;
									SStack_160.Item5.x = 0.0;
									SStack_160.Item5.y = 0.0;
									SStack_160.Item1.z = 0.0;
									SStack_160.Item2 = 0.0;
									SStack_160.Item1.x = 0.0;
									SStack_160.Item1.y = 0.0;
									System_ValueTuple<Vector3,_float,_Vector3,_float,_Vector3,_float>.ctor(&SStack_160,item5,fVar9,item1,fVar7,item3,fVar13,  Method_System_ValueTuple<Vector3,_float,_Vector3,_float,_Vector3,_float>__ctor__);
									if (2 < (uint)pSVar3.Length) {
										*(undefined8 *)&pSVar3[2].Item3.z = SStack_160._24_8_;
										pSVar3[2].Item3.x = SStack_160.Item3.x;
										pSVar3[2].Item3.y = SStack_160.Item3.y;
										*(undefined8 *)&pSVar3[2].Item5.z = SStack_160._40_8_;
										pSVar3[2].Item5.x = SStack_160.Item5.x;
										pSVar3[2].Item5.y = SStack_160.Item5.y;
										*(undefined8 *)&pSVar3[2].Item1.z = SStack_160._8_8_;
										pSVar3[2].Item1.x = SStack_160.Item1.x;
										pSVar3[2].Item1.y = SStack_160.Item1.y;
										this.__7__wrap1 = pSVar3;
										func_0x026009b8(&this.__7__wrap1,pSVar3);
										uVar6 = 0;
										this.__7__wrap2 = 0;
										while( true ) {
											ppSVar5 = &this.__7__wrap1;
											pSVar3 = *ppSVar5;
											if (pSVar3 == null) break;
											uVar1 = (uint)pSVar3.Length;
											if ((int)uVar1 <= (int)uVar6) {
												*ppSVar5 = 0x0;
												func_0x026009b8(ppSVar5,0);
												return false;
											}
											if (uVar1 <= uVar6) goto LAB_02a5f65c;
											fVar7 = pSVar3[(int)uVar6].Item3.z;
											SStack_a0.Item1.x = pSVar3[(int)uVar6].Item3.x;
											SStack_a0.Item1.y = pSVar3[(int)uVar6].Item3.y;
											SStack_a0.Item1.z = fVar7;
											fVar9 = pSVar3[(int)uVar6].Item5.z;
											SStack_100.Item1.x = pSVar3[(int)uVar6].Item5.x;
											SStack_100.Item1.y = pSVar3[(int)uVar6].Item5.y;
											fVar8 = pSVar3[(int)uVar6].Item4;
											SStack_100.Item1.z = fVar9;
											fVar13 = pSVar3[(int)uVar6].Item1.z;
											fVar11 = pSVar3[(int)uVar6].Item1.x;
											fVar12 = pSVar3[(int)uVar6].Item1.y;
											fVar10 = pSVar3[(int)uVar6].Item6;
											this._hn_5__5 = pSVar3[(int)uVar6].Item2;
											(this._n_5__4).z = fVar13;
											(this._n_5__4).x = fVar11;
											(this._n_5__4).y = fVar12;
											this._hu_5__7 = fVar8;
											(this._u_5__6).z = fVar7;
											(this._u_5__6).x = SStack_a0.Item1.x;
											(this._u_5__6).y = SStack_a0.Item1.y;
											this._hv_5__9 = fVar10;
											(this._v_5__8).z = fVar9;
											(this._v_5__8).x = SStack_100.Item1.x;
											(this._v_5__8).y = SStack_100.Item1.y;
											pSVar4 = func_0x02600adc(float___TypeInfo,2);
											if (pSVar4 == null) break;
											iVar2 = (int)pSVar4.Length;
											if ((iVar2 == 0) || (pSVar4[0] = 1.0, iVar2 == 1)) goto LAB_02a5f65c;
											pSVar4[1] = -1.0;
											this.__7__wrap9 = pSVar4;
											func_0x026009b8(&this.__7__wrap9);
											uVar6 = 0;
											this.__7__wrap10 = 0;
		LAB_02a5f538:
											pSVar4 = this.__7__wrap9;
											if (pSVar4 == null) break;
											uVar1 = (uint)pSVar4.Length;
											if ((int)uVar6 < (int)uVar1) {
												if (uVar1 <= uVar6) goto LAB_02a5f65c;
												if (this.t != null) {
													fVar15 = pSVar4[(int)uVar6];
													UVar17 = UnityEngine_Transform.get_position(this.t);
													fVar7 = (this._u_5__6).y;
													fVar8 = (this._n_5__4).z;
													fVar10 = this._hn_5__5;
													fVar11 = (this._n_5__4).x;
													fVar12 = (this._n_5__4).y;
													fVar14 = this._hu_5__7;
													(this.__2__current).u.x = (this._u_5__6).x;
													(this.__2__current).u.y = fVar7;
													fVar16 = this._hv_5__9;
													fVar7 = (this._u_5__6).z;
													fVar10 = fVar15 * fVar10;
													(this.__2__current).v.z = (this._v_5__8).z;
													fVar9 = (this._v_5__8).x;
													fVar13 = (this._v_5__8).y;
													(this.__2__current).hu = fVar14;
													(this.__2__current).hv = fVar16;
													(this.__2__current).u.z = fVar7;
													(this.__2__current).v.x = fVar9;
													(this.__2__current).v.y = fVar13;
													(this.__2__current).n.y = fVar15 * fVar12;
													(this.__2__current).n.z = fVar15 * fVar8;
													(this.__2__current).c.x = UVar17.x + fVar11 * fVar10;
													(this.__2__current).c.y = UVar17.y + fVar12 * fVar10;
													(this.__2__current).c.z = UVar17.z + fVar8 * fVar10;
													(this.__2__current).n.x = fVar15 * fVar11;
													this.__1__state = 1;
													return true;
												}
												break;
											}
											this.__7__wrap9 = 0x0;
											func_0x026009b8(&this.__7__wrap9,0);
											iVar2 = this.__7__wrap2;
											(this._n_5__4).z = 0.0;
											(this._n_5__4).x = 0.0;
											(this._n_5__4).y = 0.0;
											(this._u_5__6).x = 0.0;
											(this._u_5__6).y = 0.0;
											uVar6 = iVar2 + 1;
											(this._u_5__6).z = 0.0;
											(this._v_5__8).x = 0.0;
											(this._v_5__8).y = 0.0;
											(this._v_5__8).z = 0.0;
											this.__7__wrap2 = uVar6;
										}
										goto LAB_02a5f660;
									}
								}
							}
		LAB_02a5f65c:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_02a5f660:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private MapGlitchScan.Face System.Collections.Generic.IEnumerator<Wardraft.Dev.MapGlitchScan.Face>.get_Current()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		undefined8 uVar10;
		undefined8 uVar11;

		fVar1 = (this.__2__current).hv;
		fVar2 = (this.__2__current).v.y;
		fVar3 = (this.__2__current).v.z;
		uVar10 = *(undefined8 *)&(this.__2__current).u.z;
		fVar4 = (this.__2__current).u.x;
		fVar5 = (this.__2__current).u.y;
		fVar6 = (this.__2__current).n.y;
		fVar7 = (this.__2__current).n.z;
		uVar11 = *(undefined8 *)&(this.__2__current).c.z;
		fVar8 = (this.__2__current).c.x;
		fVar9 = (this.__2__current).c.y;
		__return_storage_ptr__.hu = (this.__2__current).hu;
		__return_storage_ptr__.hv = fVar1;
		(__return_storage_ptr__.u).x = fVar4;
		(__return_storage_ptr__.u).y = fVar5;
		(__return_storage_ptr__.n).y = fVar6;
		(__return_storage_ptr__.n).z = fVar7;
		(__return_storage_ptr__.v).y = fVar2;
		(__return_storage_ptr__.v).z = fVar3;
		*(undefined8 *)&(__return_storage_ptr__.u).z = uVar10;
		*(undefined8 *)&(__return_storage_ptr__.c).z = uVar11;
		(__return_storage_ptr__.c).x = fVar8;
		(__return_storage_ptr__.c).y = fVar9;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MapGlitchScan_<Faces>d__10_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		Il2CppObject *pIVar1;
		undefined8 uStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		undefined8 uStack_48;
		undefined8 uStack_40;
		undefined8 uStack_38;
		undefined8 uStack_30;

		uStack_58 = *(undefined8 *)&(this.__2__current).c.z;
		uStack_60._0_4_ = (this.__2__current).c.x;
		uStack_60._4_4_ = (this.__2__current).c.y;
		uStack_30._0_4_ = (this.__2__current).hu;
		uStack_30._4_4_ = (this.__2__current).hv;
		uStack_38._0_4_ = (this.__2__current).v.y;
		uStack_38._4_4_ = (this.__2__current).v.z;
		uStack_40 = *(undefined8 *)&(this.__2__current).u.z;
		uStack_48._0_4_ = (this.__2__current).u.x;
		uStack_48._4_4_ = (this.__2__current).u.y;
		uStack_50._0_4_ = (this.__2__current).n.y;
		uStack_50._4_4_ = (this.__2__current).n.z;
		pIVar1 = func_0x02600b74(Wardraft_Dev_MapGlitchScan_Face_TypeInfo,&uStack_60);
		return pIVar1;
	}

	[DebuggerHidden]
	private IEnumerator<MapGlitchScan.Face> System.Collections.Generic.IEnumerable<Wardraft.Dev.MapGlitchScan.Face>.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		Wardraft_Dev_MapGlitchScan__Faces_d__10_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_Dev_MapGlitchScan_<Faces>d__10_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
		}
		__this_00.t = this.__3__t;
		func_0x026009b8();
		return __this_00;
	}

	[DebuggerHidden]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		Wardraft_Dev_MapGlitchScan__Faces_d__10_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_Dev_MapGlitchScan_<Faces>d__10_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
		}
		__this_00.t = this.__3__t;
		func_0x026009b8();
		return __this_00;
	}
}

// Namespace: Wardraft.Dev
public static class MapGlitchScan // TypeDefIndex: 1265
{
	// Fields
	private static readonly string[] VisualOnly; // 0x0

	// Methods

	private static bool IsVisualOnly(string n)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		int iVar3;
		ulong uVar4;
		System_String_array *pSVar5;
		bool bVar6;
		ulong uVar7;

		if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MapGlitchScan_TypeInfo,method);
		}
		pSVar5 = Wardraft_Dev_MapGlitchScan.VisualOnly;
		if (pSVar5 != null) {
			iVar3 = (int)pSVar5.Length;
			bVar6 = 0 < iVar3;
			if (0 < iVar3) {
				uVar7 = 0;
				uVar4 = pSVar5.Length & 0xffffffff;
				do {
					if (n == null) goto LAB_02a5a1d0;
					bVar2 = System_String.StartsWith(n,pSVar5[uVar7]);
					if (bVar2) {
						return bVar6;
					}
					uVar1 = (uint)pSVar5.Length;
					uVar4 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
					bVar6 = (long)uVar7 < (long)(int)uVar1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			return bVar6;
		}
		LAB_02a5a1d0:
		ThrowNullReferenceException();
	}

	private static bool Skip(Transform t, Transform root)
	{
		bool bVar1;
		System_String_o *pSVar2;

		while( true ) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(t,null);
			if (!bVar1) {
				return false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(t,root);
			if (!bVar1) {
				return false;
			}
			pSVar2 = UnityEngine_Object.get_name(t);
			bVar1 = System_String.op_Equality(pSVar2,"Scenery");
			if (bVar1) break;
			pSVar2 = UnityEngine_Object.get_name(t);
			bVar1 = System_String.op_Equality(pSVar2,"RefCams");
			if (bVar1) {
				return true;
			}
			pSVar2 = UnityEngine_Object.get_name(t);
			bVar1 = System_String.op_Equality(pSVar2,"LightMarkers");
			if (bVar1) {
				return true;
			}
			t = UnityEngine_Transform.get_parent(t);
		}
		return true;
	}

	private static string Path(Transform t, Transform root)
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
				if (str2 == null) break;
				if (0x59 < str2._stringLength) {
					return str2;
				}
				if (t == null) break;
				str0 = UnityEngine_Object.get_name(t);
				str2 = System_String.Concat(str0,"/",str2);
			}
		}
		ThrowNullReferenceException();
	}

	private static Bounds TightBounds(MeshRenderer r)
	{
		uint uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		bool bVar4;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Mesh_o *pUVar5;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Transform_o *this;
		ulong uVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		float *pfVar9;
		ulong uVar10;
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
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Matrix4x4_o UStack_e0;
		UnityEngine_Matrix4x4_o UStack_a0;

		UStack_a0.m22 = 0.0;
		UStack_a0.m32 = 0.0;
		UStack_a0.m02 = 0.0;
		UStack_a0.m12 = 0.0;
		UStack_a0.m23 = 0.0;
		UStack_a0.m33 = 0.0;
		UStack_a0.m03 = 0.0;
		UStack_a0.m13 = 0.0;
		UStack_a0.m20 = 0.0;
		UStack_a0.m30 = 0.0;
		UStack_a0.m00 = 0.0;
		UStack_a0.m10 = 0.0;
		UStack_a0.m21 = 0.0;
		UStack_a0.m31 = 0.0;
		UStack_a0.m01 = 0.0;
		UStack_a0.m11 = 0.0;
		if (r == null) goto LAB_02a5a708;
		x =  UnityEngine_Component.GetComponent<object>(r, Method_UnityEngine_Component_GetComponent<MeshFilter>__);
		bVar4 = UnityEngine_Renderer.get_isPartOfStaticBatch(r);
		if (!bVar4) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar4) {
				if (x != null) {
					x_00 =  UnityEngine_MeshFilter.get_sharedMesh(x);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Equality(x_00,null);
					if (bVar4) goto LAB_02a5a6c4;
					pUVar5 = UnityEngine_MeshFilter.get_sharedMesh(x);
					if (pUVar5 != null) {
						bVar4 = UnityEngine_Mesh.get_isReadable(pUVar5);
						if (!bVar4) goto LAB_02a5a6c4;
						pUVar5 = UnityEngine_MeshFilter.get_sharedMesh(x);
						if ((pUVar5 != null) && (pUVar6 = UnityEngine_Mesh.get_vertices(pUVar5), pUVar6 != null)) {
							if (pUVar6.Length == 0) goto LAB_02a5a6c4;
							this = UnityEngine_Component.get_transform(r);
							if (this != null) {
								UnityEngine_Transform.get_localToWorldMatrix(&UStack_e0,this);
								UStack_a0.m20 = UStack_e0.m20;
								UStack_a0.m30 = UStack_e0.m30;
								UStack_a0.m00 = UStack_e0.m00;
								UStack_a0.m10 = UStack_e0.m10;
								UStack_a0.m21 = UStack_e0.m21;
								UStack_a0.m31 = UStack_e0.m31;
								UStack_a0.m01 = UStack_e0.m01;
								UStack_a0.m11 = UStack_e0.m11;
								UStack_a0.m22 = UStack_e0.m22;
								UStack_a0.m32 = UStack_e0.m32;
								UStack_a0.m02 = UStack_e0.m02;
								UStack_a0.m12 = UStack_e0.m12;
								UStack_a0.m23 = UStack_e0.m23;
								UStack_a0.m33 = UStack_e0.m33;
								UStack_a0.m03 = UStack_e0.m03;
								UStack_a0.m13 = UStack_e0.m13;
								if ((int)pUVar6.Length != 0) {
									UVar24 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_a0,pUVar6[0]);
									fVar20 = UVar24.z;
									fVar18 = UVar24.y;
									fVar19 = UVar24.x;
									pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar21 = (pUVar8.zeroVector).x * 0.5;
									fVar23 = (pUVar8.zeroVector).y * 0.5;
									fVar22 = (pUVar8.zeroVector).z * 0.5;
									if (1 < (int)pUVar6.Length) {
										uVar7 = pUVar6.Length & 0xffffffff;
										uVar10 = 1;
										pfVar9 = &pUVar6[1].z;
										do {
											if (uVar7 <= uVar10) goto LAB_02a5a70c;
											uVar2 = ((pfVar9 + -2)).x;
											uVar3 = ((pfVar9 + -2)).y;
											UVar24.y = (float)uVar3;
											UVar24.x = (float)uVar2;
											UVar24.z = *pfVar9;
											UVar24 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_a0,UVar24);
											fVar14 = UVar24.z;
											fVar13 = UVar24.y;
											fVar11 = UVar24.x;
											fVar15 = fVar19 - fVar21;
											if (fVar11 <= fVar19 - fVar21) {
												fVar15 = fVar11;
											}
											fVar16 = fVar18 - fVar23;
											if (fVar13 <= fVar18 - fVar23) {
												fVar16 = fVar13;
											}
											fVar17 = fVar20 - fVar22;
											if (fVar14 <= fVar20 - fVar22) {
												fVar17 = fVar14;
											}
											fVar12 = fVar19 + fVar21;
											if (fVar19 + fVar21 <= fVar11) {
												fVar12 = fVar11;
											}
											uVar1 = (uint)pUVar6.Length;
											uVar7 = (ulong)uVar1;
											fVar19 = fVar18 + fVar23;
											if (fVar18 + fVar23 <= fVar13) {
												fVar19 = fVar13;
											}
											fVar18 = fVar20 + fVar22;
											if (fVar20 + fVar22 <= fVar14) {
												fVar18 = fVar14;
											}
											fVar21 = (fVar12 - fVar15) * 0.5;
											uVar10 = uVar10 + 1;
											fVar23 = (fVar19 - fVar16) * 0.5;
											fVar22 = (fVar18 - fVar17) * 0.5;
											fVar19 = fVar15 + fVar21;
											fVar18 = fVar16 + fVar23;
											fVar20 = fVar17 + fVar22;
											pfVar9 = pfVar9 + 3;
										} while ((long)uVar10 < (long)(int)uVar1);
									}
									(__return_storage_ptr__.m_Center).x = fVar19;
									(__return_storage_ptr__.m_Center).y = fVar18;
									(__return_storage_ptr__.m_Center).z = fVar20;
									(__return_storage_ptr__.m_Extents).x = fVar21;
									(__return_storage_ptr__.m_Extents).y = fVar23;
									(__return_storage_ptr__.m_Extents).z = fVar22;
									return;
								}
		LAB_02a5a70c:
								ThrowIndexOutOfRangeException();
							}
						}
					}
				}
		LAB_02a5a708:
				ThrowNullReferenceException();
			}
		}
		LAB_02a5a6c4:
		UnityEngine_Renderer.get_bounds(&UStack_e0,r);
		(__return_storage_ptr__.m_Extents).y = UStack_e0.m01;
		(__return_storage_ptr__.m_Extents).z = UStack_e0.m11;
		*(undefined8 *)&(__return_storage_ptr__.m_Center).z = UStack_e0._8_8_;
		(__return_storage_ptr__.m_Center).x = UStack_e0.m00;
		(__return_storage_ptr__.m_Center).y = UStack_e0.m10;
		return;
	}

	private static bool Contains(Bounds outer, Bounds inner, float tol)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;

		fVar4 = (outer.m_Center).x;
		fVar5 = (outer.m_Extents).x;
		fVar2 = (inner.m_Center).x;
		fVar3 = (inner.m_Extents).x;
		bVar1 = false;
		if ((fVar4 - fVar5) - tol <= fVar2 - fVar3) {
			fVar10 = (outer.m_Center).y;
			fVar11 = (outer.m_Extents).y;
			fVar6 = (inner.m_Center).y;
			fVar8 = (inner.m_Extents).y;
			if ((fVar10 - fVar11) - tol <= fVar6 - fVar8) {
				fVar12 = (outer.m_Center).z;
				fVar13 = (outer.m_Extents).z;
				fVar7 = (inner.m_Center).z;
				fVar9 = (inner.m_Extents).z;
				if ((((fVar12 - fVar13) - tol <= fVar7 - fVar9) && (bVar1 = false, fVar2 + fVar3 <= fVar4 + fVar5 + tol)) && (fVar6 + fVar8 <= fVar10 + fVar11 + tol)) {
					bVar1 = fVar7 + fVar9 <= fVar12 + fVar13 + tol;
				}
			}
		}
		return bVar1;
	}

	public static MapGlitchScan.Result Scan(Transform root)
	{
		int index;
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		UnityEngine_Quaternion_o UVar4;
		undefined4 uVar5;
		undefined1 auVar6 [8];
		undefined1 auVar7 [8];
		undefined4 uVar8;
		bool bVar9;
		bool bVar10;
		uint uVar11;
		int iVar12;
		Wardraft_Dev_MapGlitchScan___c__DisplayClass7_0_o *this;
		Wardraft_Dev_MapGlitchScan_Result_o *__this_00;
		System_Object_array *pSVar13;
		System_Func_object__bool__o *pSVar14;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar15;
		System_Collections_Generic_List_object__o *pSVar16;
		System_Collections_Generic_List_object__o *__this_01;
		System_Collections_Generic_HashSet_object__o *__this_02;
		UnityEngine_Collider_array *results;
		Wardraft_Dev_MapGlitchScan___c__DisplayClass7_1_o *__this_03;
		System_String_o *pSVar17;
		UnityEngine_Object_o *pUVar18;
		System_Collections_Generic_List_object__o *pSVar19;
		UnityEngine_Transform_o *pUVar20;
		Il2CppObject *pIVar21;
		System_Collections_IEnumerator_o *pSVar22;
		VirtualInvokeData *pVVar23;
		UnityEngine_Component_o *pUVar24;
		long *plVar25;
		undefined8 *puVar26;
		System_Func_MeshRenderer__bool__o **ppSVar27;
		UnityEngine_Renderer_o *pUVar28;
		System_Collections_Generic_List_object__o *pSVar29;
		System_String_o *pSVar30;
		UnityEngine_Transform_o *y;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar31;
		int iVar32;
		UnityEngine_Vector3_StaticFields *pUVar33;
		System_Collections_IEnumerator_c *pSVar34;
		long lVar35;
		int *piVar36;
		Il2CppClass *x;
		System_Func_MeshRenderer__bool__o *__this_04;
		uint uVar37;
		Wardraft_Dev_MapGlitchScan___c_o *object;
		UnityEngine_Collider_o *b;
		UnityEngine_Collider_o **ppUVar38;
		UnityEngine_Transform_o *pUVar39;
		UnityEngine_Transform_o **ppUVar40;
		UnityEngine_Transform_o *pUVar41;
		float fVar42;
		float fVar43;
		ulong uVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		ulong uVar49;
		ulong uVar50;
		float fVar51;
		float fVar52;
		float fVar53;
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
		UnityEngine_Vector3_o center;
		UnityEngine_Vector3_o center_00;
		UnityEngine_Vector3_o center_01;
		UnityEngine_Vector3_o center_02;
		UnityEngine_Vector3_o halfExtents;
		UnityEngine_Vector3_o halfExtents_00;
		UnityEngine_Vector3_o halfExtents_01;
		UnityEngine_Vector3_o halfExtents_02;
		System_Collections_Generic_List_T__o *apSStack_300 [4];
		System_Collections_Generic_List_T__o *apSStack_2e0 [3];
		System_Collections_Generic_List_T__o *apSStack_2c8 [3];
		System_Collections_Generic_List_T__o *apSStack_2b0 [4];
		System_Collections_Generic_List_T__o *pSStack_290;
		undefined8 uStack_288;
		undefined8 uStack_280;
		System_Collections_Generic_List_T__o *apSStack_270 [4];
		System_Collections_Generic_List_T__o *apSStack_250 [4];
		System_Collections_Generic_List_T__o *pSStack_230;
		undefined8 uStack_228;
		undefined8 uStack_220;
		undefined1 auStack_210 [8];
		float fStack_208;
		float fStack_204;
		float fStack_200;
		float fStack_1fc;
		undefined4 uStack_1f8;
		System_Collections_Generic_List_T__o *pSStack_1f0;
		undefined8 uStack_1e8;
		undefined8 uStack_1e0;
		undefined8 uStack_1d0;
		undefined8 uStack_1c8;
		undefined8 uStack_1c0;
		System_Collections_Generic_List_T__o *pSStack_1b0;
		float fStack_1a8;
		float fStack_1a4;
		float fStack_1a0;
		float fStack_19c;
		undefined4 uStack_198;
		System_Collections_Generic_List_Enumerator_T__o SStack_190;
		System_Collections_Generic_List_T__o *pSStack_170;
		float fStack_168;
		float fStack_164;
		float fStack_160;
		float fStack_15c;
		undefined4 uStack_158;
		System_Collections_Generic_List_Enumerator_T__o SStack_150;
		System_Collections_Generic_List_T__o *apSStack_130 [4];
		System_Collections_Generic_List_T__o *apSStack_110 [3];
		UnityEngine_Bounds_o UStack_f8;
		System_Collections_Generic_List_T__o *apSStack_e0 [4];
		System_Collections_Generic_List_T__o *pSStack_c0;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;

		SStack_150._index = 0;
		SStack_150._version = 0;
		SStack_150._list = 0x0;
		SStack_150._current = 0x0;
		pSStack_170 = 0x0;
		fStack_168 = 0.0;
		fStack_164 = 0.0;
		uStack_158 = 0;
		fStack_160 = 0.0;
		fStack_15c = 0.0;
		SStack_190._list = 0x0;
		SStack_190._index = 0;
		SStack_190._version = 0;
		SStack_190._current = 0x0;
		pSStack_1b0 = 0x0;
		fStack_1a8 = 0.0;
		fStack_1a4 = 0.0;
		uStack_198 = 0;
		fStack_1a0 = 0.0;
		fStack_19c = 0.0;
		uStack_1d0 = 0x0;
		uStack_1c8._0_4_ = 0.0;
		uStack_1c8._4_4_ = 0.0;
		uStack_1c0._0_4_ = 0.0;
		uStack_1c0._4_4_ = 0.0;
		this =  func_0x02600c80(Wardraft_Dev_MapGlitchScan_<>c__DisplayClass7_0_TypeInfo,method);
		Wardraft_Dev_MapGlitchScan_<>c__DisplayClass7_0.ctor(this);
		if (this != null) {
			ppUVar40 = &this.root;
			*ppUVar40 = root;
			func_0x026009b8(ppUVar40,root);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			__this_00 =  func_0x02600c80(Wardraft_Dev_MapGlitchScan_Result_TypeInfo);
			Wardraft_Dev_MapGlitchScan_Result.ctor(__this_00);
			if (*ppUVar40 != null) {
				pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar40,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
				pSVar14 = func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar14,this, (longlong)Method_Wardraft_Dev_MapGlitchScan_<>c__DisplayClass7_0_<Scan>b__0__, 0x0);
				pSVar15 = System_Linq_Enumerable.Where<object>(pSVar13, pSVar14, Method_System_Linq_Enumerable_Where<Collider>__);
				pSVar16 =  System_Linq_Enumerable.ToList<object>(pSVar15, Method_System_Linq_Enumerable_ToList<Collider>__);
				if (this.root != null) {
					pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(this.root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
					pSVar14 =  func_0x02600c80(System_Func<MeshRenderer,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(pSVar14,this, (longlong)Method_Wardraft_Dev_MapGlitchScan_<>c__DisplayClass7_0_<Scan>b__1__, 0x0);
					pSVar15 = System_Linq_Enumerable.Where<object>(pSVar13, pSVar14,  Method_System_Linq_Enumerable_Where<MeshRenderer>__);
					__this_01 =  System_Linq_Enumerable.ToList<object>(pSVar15, Method_System_Linq_Enumerable_ToList<MeshRenderer>__);
					__this_02 =  func_0x02600c80(System_Collections_Generic_HashSet<Collider>_TypeInfo);
					System_Collections_Generic_HashSet<object>.ctor(__this_02,pSVar16, Method_System_Collections_Generic_HashSet<Collider>__ctor__);
					results =  func_0x02600adc(UnityEngine_Collider___TypeInfo,0x40);
					if (pSVar16 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(auStack_210,pSVar16,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
						SStack_150._version = (int)fStack_204;
						SStack_150._index = (int)fStack_208;
						SStack_150._current = CONCAT44(fStack_1fc,fStack_200);
						SStack_150._list = auStack_210;
						while (bVar9 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_150,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), bVar9) {
							__this_03 =  func_0x02600c80(Wardraft_Dev_MapGlitchScan_<>c__DisplayClass7_1_TypeInfo);
							Wardraft_Dev_MapGlitchScan_<>c__DisplayClass7_1.ctor(__this_03);
							ppUVar38 = &__this_03.c;
							*ppUVar38 = SStack_150._current;
							func_0x026009b8(ppUVar38);
							pSVar17 = UnityEngine_Object.get_name(*ppUVar38);
							bVar9 = System_String.op_Equality(pSVar17,"Ground");
							if (!bVar9) {
								pUVar18 =  UnityEngine_Component.GetComponent<object>(*ppUVar38,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
								pSStack_170 = 0x0;
								fStack_168 = 0.0;
								fStack_164 = 0.0;
								uStack_158 = 0;
								fStack_160 = 0.0;
								fStack_15c = 0.0;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar9 = UnityEngine_Object.op_Inequality(pUVar18,null);
								if (bVar9) {
									UnityEngine_Renderer.get_bounds(auStack_210,pUVar18);
									uStack_1e8._4_4_ = fStack_204;
									uStack_1e8._0_4_ = fStack_208;
									uStack_1e0._4_4_ = fStack_1fc;
									uStack_1e0._0_4_ = fStack_200;
									pSStack_1f0 = auStack_210;
									apSStack_130[0] = auStack_210;
									apSStack_130[1] = uStack_1e8;
									apSStack_130[2] = uStack_1e0;
									System_Nullable<Bounds>.ctor(&pSStack_170,apSStack_130,Method_System_Nullable<Bounds>__ctor__);
								}
								else {
									pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar38,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
									pSVar14 =  func_0x02600c80(System_Func<MeshRenderer,_bool>_TypeInfo);
									System_Func<object,_bool>.ctor(pSVar14,__this_03, (longlong) Method_Wardraft_Dev_MapGlitchScan_<>c__DisplayClass7_1_<Scan>b__3__, 0x0);
									pSVar15 = System_Linq_Enumerable.Where<object>(pSVar13, pSVar14,  Method_System_Linq_Enumerable_Where<MeshRenderer>__);
									pSVar19 =  System_Linq_Enumerable.ToList<object>(pSVar15, Method_System_Linq_Enumerable_ToList<MeshRenderer>__);
									if (pSVar19._size == 0) {
										pUVar20 = UnityEngine_Component.get_transform(*ppUVar38);
										pUVar20 = UnityEngine_Transform.get_parent(pUVar20);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar9 = UnityEngine_Object.op_Inequality(pUVar20,null);
										if (bVar9) {
											pUVar20 = UnityEngine_Component.get_transform(*ppUVar38);
											pUVar20 = UnityEngine_Transform.get_parent(pUVar20);
											pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar20,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
											pSVar19 =  System_Linq_Enumerable.ToList<object>( pSVar13, Method_System_Linq_Enumerable_ToList<MeshRenderer>__);
										}
									}
									System_Collections_Generic_List<object>.GetEnumerator(auStack_210,pSVar19,  Method_System_Collections_Generic_List<MeshRenderer>_GetEnumerator__);
									SStack_190._version = (int)fStack_204;
									SStack_190._index = (int)fStack_208;
									SStack_190._current = CONCAT44(fStack_1fc,fStack_200);
									SStack_190._list = auStack_210;
									while (bVar9 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_190,  Method_System_Collections_Generic_List_Enumerator<MeshRenderer>_MoveNext__), pIVar21 = SStack_190._current, bVar9) {
										if (pSStack_170._0_1_ == false) {
											if (SStack_190._current == null)
											{
												ThrowNullReferenceException();
											}
											UnityEngine_Renderer.get_bounds(auStack_210, SStack_190._current);
											pSStack_230 = auStack_210;
											uStack_228._4_4_ = fStack_204;
											uStack_228._0_4_ = fStack_208;
											uStack_220._4_4_ = fStack_1fc;
											uStack_220._0_4_ = fStack_200;
											auStack_210 = (undefined1  [8])0x0;
											fStack_208 = 0.0;
											fStack_204 = 0.0;
											uStack_1f8 = 0;
											fStack_200 = 0.0;
											fStack_1fc = 0.0;
											apSStack_110[0] = pSStack_230;
											apSStack_110[1] = uStack_228;
											apSStack_110[2] = uStack_220;
											System_Nullable<Bounds>.ctor(auStack_210, apSStack_110, Method_System_Nullable<Bounds>__ctor__);
										}
										else {
											System_Nullable<Bounds>.get_Value(auStack_210, &pSStack_170, Method_System_Nullable<Bounds>_get_Value__);
											fVar56 = fStack_1fc;
											fVar47 = fStack_200;
											fVar45 = fStack_204;
											fVar42 = fStack_208;
											auVar6 = auStack_210;
											UnityEngine_Renderer.get_bounds(auStack_210,pIVar21);
											fVar60 = auVar6._0_4_;
											fVar58 = fVar60 - fVar45;
											fVar55 = auVar6._4_4_;
											fVar54 = fVar55 - fVar47;
											fVar57 = fVar42 - fVar56;
											fVar59 = auStack_210._0_4_ - fStack_204;
											fVar43 = auStack_210._4_4_ - fStack_200;
											uVar50 = CONCAT44(fVar43,fVar59);
											fVar61 = fStack_208 - fStack_1fc;
											fVar60 = fVar60 + fVar45;
											fVar55 = fVar55 + fVar47;
											fVar42 = fVar42 + fVar56;
											fVar45 = auStack_210._0_4_ + fStack_204;
											fVar47 = auStack_210._4_4_ + fStack_200;
											uVar44 = CONCAT44(fVar47,fVar45);
											fVar56 = fStack_208 + fStack_1fc;
											uVar49 = uVar50 ^ (uVar50 ^ CONCAT44(fVar54,fVar58)) & CONCAT44(-(uint)(fVar54 < fVar43),-(uint)(fVar58 < fVar59));
											if (fVar61 <= fVar57) {
												fVar57 = fVar61;
											}
											uVar50 = uVar50 ^ (uVar50 ^ CONCAT44(fVar55,fVar60)) & CONCAT44(-(uint)(fVar43 < fVar55),-(uint)(fVar59 < fVar60));
											if (fVar42 <= fVar61) {
												fVar42 = fVar61;
											}
											fVar58 = (float)uVar49;
											fVar60 = (float)(uVar49 >> 0x20);
											fVar54 = ((float)uVar50 - fVar58) * 0.5;
											fVar55 = ((float)(uVar50 >> 0x20) - fVar60) * 0.5;
											fVar42 = (fVar42 - fVar57) * 0.5;
											auStack_210 = (undefined1  [8])0x0;
											fStack_208 = 0.0;
											fStack_204 = 0.0;
											uStack_1f8 = 0;
											fStack_200 = 0.0;
											fStack_1fc = 0.0;
											fVar58 = fVar58 + fVar54;
											fVar60 = fVar60 + fVar55;
											fVar59 = fVar58 - fVar54;
											fVar43 = fVar60 - fVar55;
											uVar49 = CONCAT44(fVar43,fVar59);
											fVar54 = fVar54 + fVar58;
											fVar55 = fVar55 + fVar60;
											UStack_f8.m_Center.z = (fVar57 + fVar42) - fVar42;
											fVar42 = fVar42 + fVar57 + fVar42;
											uVar49 = uVar49 ^ (uVar49 ^ uVar44) & ~CONCAT44(-(uint)(fVar43 < fVar47),-(uint)(fVar59 < fVar45));
											uVar44 = uVar44 ^ (uVar44 ^ CONCAT44(fVar55,fVar54)) & CONCAT44(-(uint)(fVar47 < fVar55),-(uint)(fVar45 < fVar54));
											if (fVar56 <= UStack_f8.m_Center.z) {
												UStack_f8.m_Center.z = fVar56;
											}
											if (fVar42 <= fVar56) {
												fVar42 = fVar56;
											}
											fVar45 = (float)uVar49;
											fVar47 = (float)(uVar49 >> 0x20);
											UStack_f8.m_Extents.x = ((float)uVar44 - fVar45) * 0.5;
											UStack_f8.m_Extents.y = ((float)(uVar44 >> 0x20) - fVar47) * 0.5;
											UStack_f8.m_Extents.z = (fVar42 - UStack_f8.m_Center.z) * 0.5;
											UStack_f8.m_Center.x = fVar45 + UStack_f8.m_Extents.x;
											UStack_f8.m_Center.y = fVar47 + UStack_f8.m_Extents.y;
											UStack_f8.m_Center.z = UStack_f8.m_Center.z + UStack_f8.m_Extents.z;
											System_Nullable<Bounds>.ctor(auStack_210,&UStack_f8, Method_System_Nullable<Bounds>__ctor__);
										}
										pSStack_170 = auStack_210;
										fStack_168 = fStack_208;
										fStack_15c = fStack_1fc;
										uStack_158 = uStack_1f8;
										fStack_164 = fStack_204;
										fStack_160 = fStack_200;
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_190,  Method_System_Collections_Generic_List_Enumerator<MeshRenderer>_Dispose__);
								}
								pSVar17 = UnityEngine_Object.get_name(*ppUVar38);
								pMVar31 = 0x0;
								bVar9 = System_String.StartsWith(pSVar17,"Rock");
								fVar42 = 0.03;
								if (bVar9) {
									if (pSStack_170._0_1_ != false) {
										System_Nullable<Bounds>.get_Value(auStack_210, &pSStack_170, Method_System_Nullable<Bounds>_get_Value__);
										fVar47 = fStack_1fc;
										fVar45 = fStack_200;
										fVar42 = fStack_204;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar42 = fVar42 + fVar42;
										fVar45 = fVar45 + fVar45;
										fVar47 = fVar47 + fVar47;
										fVar42 = SQRT(fVar42 * fVar42 + fVar45 * fVar45 + fVar47 * fVar47) * 0.06;
										if (fVar42 <= 0.03) {
											fVar42 = 0.03;
										}
										goto LAB_02a5b1d8;
									}
		LAB_02a5b270:
									pMVar31 = Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__;
									pSVar19 =  System_Collections_Generic_Dictionary<object,_object>.get_Item( __this_00.Hits,"InvisibleCollider",  Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__);
									pUVar20 = UnityEngine_Component.get_transform(*ppUVar38);
									pUVar41 = *ppUVar40;
									if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar17 = Wardraft_Dev_MapGlitchScan.Path(pUVar20,pUVar41,pMVar31);
									pMVar31 = Method_System_Collections_Generic_List<string>_Add__;
									pSVar13 = pSVar19._items;
									pSVar19._version = pSVar19._version + 1;
									uVar11 = pSVar19._size;
									if (uVar11 < (uint)pSVar13.Length) {
										pSVar19._size = uVar11 + 1;
										pSVar13[(int)uVar11] = pSVar17;
										func_0x026009b8();
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar19,pSVar17, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar31 + 0x20) + 0xc0) + 0x70));
									}
								}
								else {
		LAB_02a5b1d8:
									if (pSStack_170._0_1_ == false) goto LAB_02a5b270;
									System_Nullable<Bounds>.get_Value(&pSStack_c0,&pSStack_170, Method_System_Nullable<Bounds>_get_Value__);
									fStack_208 = fStack_b8;
									fStack_204 = fStack_b4;
									auStack_210 = (undefined1  [8])pSStack_c0;
									fStack_200 = fStack_b0;
									fStack_1fc = fStack_ac;
									UnityEngine_Collider.get_bounds(apSStack_e0,*ppUVar38);
									fStack_b8 = SUB84(apSStack_e0[1],0);
									fStack_b4 = (float)((ulong)apSStack_e0[1] >> 0x20);
									pSStack_c0 = apSStack_e0[0];
									fStack_b0 = SUB84(apSStack_e0[2],0);
									fStack_ac = (float)((ulong)apSStack_e0[2] >> 0x20);
									if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									apSStack_250[1]._4_4_ = fStack_204;
									apSStack_250[1]._0_4_ = fStack_208;
									apSStack_250[2]._4_4_ = fStack_1fc;
									apSStack_250[2]._0_4_ = fStack_200;
									apSStack_270[1]._4_4_ = fStack_b4;
									apSStack_270[1]._0_4_ = fStack_b8;
									apSStack_270[2]._4_4_ = fStack_ac;
									apSStack_270[2]._0_4_ = fStack_b0;
									apSStack_250[0] = auStack_210;
									apSStack_270[0] = pSStack_c0;
									bVar9 = Wardraft_Dev_MapGlitchScan.Contains(apSStack_250, apSStack_270,fVar42,pMVar31);
									if (!bVar9) goto LAB_02a5b270;
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar9 = UnityEngine_Object.op_Inequality(pUVar18,null);
								if (bVar9) {
									pMVar31 = extraout_x1_00;
									if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar31 = extraout_x1_01;
									}
									Wardraft_Dev_MapGlitchScan.TightBounds(auStack_210,pUVar18,pMVar31);
									fVar47 = fStack_1fc;
									fVar45 = fStack_200;
									fVar42 = fStack_204;
									UnityEngine_Collider.get_bounds(auStack_210,*ppUVar38);
									fVar54 = fStack_1fc;
									fVar58 = fStack_200;
									fVar57 = fStack_204;
									fVar56 = fStack_208;
									fVar60 = (float)auStack_210._0_4_;
									fVar55 = (float)auStack_210._4_4_;
									pSVar13 = UnityEngine_Component.GetComponents<object>(*ppUVar38,  Method_UnityEngine_Component_GetComponents<Collider>__);
									uVar11 = (uint)pSVar13.Length;
									if (0 < (int)uVar11) {
										uVar37 = 0;
										do {
											UnityEngine_Collider.get_bounds(auStack_210, pSVar13[(int)uVar37]);
											fVar61 = (float)auStack_210._0_4_ - fStack_204;
											fVar62 = (float)auStack_210._4_4_ - fStack_200;
											fVar63 = fStack_208 - fStack_1fc;
											fVar43 = (float)auStack_210._0_4_ + fStack_204;
											fVar59 = fVar60 - fVar57;
											if (fVar61 <= fVar60 - fVar57) {
												fVar59 = fVar61;
											}
											fVar46 = (float)auStack_210._4_4_ + fStack_200;
											fVar51 = fVar55 - fVar58;
											if (fVar62 <= fVar55 - fVar58) {
												fVar51 = fVar62;
											}
											fVar48 = fStack_208 + fStack_1fc;
											fVar52 = fVar56 - fVar54;
											if (fVar63 <= fVar56 - fVar54) {
												fVar52 = fVar63;
											}
											fVar53 = fVar57 + fVar60;
											if (fVar57 + fVar60 <= fVar61) {
												fVar53 = fVar61;
											}
											fVar57 = fVar58 + fVar55;
											if (fVar58 + fVar55 <= fVar62) {
												fVar57 = fVar62;
											}
											fVar58 = fVar54 + fVar56;
											if (fVar54 + fVar56 <= fVar63) {
												fVar58 = fVar63;
											}
											fVar54 = (fVar53 - fVar59) * 0.5;
											fVar61 = (fVar57 - fVar51) * 0.5;
											fVar62 = (fVar58 - fVar52) * 0.5;
											fVar60 = (fVar59 + fVar54) - fVar54;
											fVar54 = fVar54 + fVar59 + fVar54;
											fVar55 = (fVar51 + fVar61) - fVar61;
											fVar61 = fVar61 + fVar51 + fVar61;
											fVar56 = (fVar52 + fVar62) - fVar62;
											if (fVar43 <= fVar60) {
												fVar60 = fVar43;
											}
											if (fVar46 <= fVar55) {
												fVar55 = fVar46;
											}
											if (fVar48 <= fVar56) {
												fVar56 = fVar48;
											}
											fVar62 = fVar62 + fVar52 + fVar62;
											if (fVar54 <= fVar43) {
												fVar54 = fVar43;
											}
											uVar11 = (uint)pSVar13.Length;
											if (fVar61 <= fVar46) {
												fVar61 = fVar46;
											}
											if (fVar62 <= fVar48) {
												fVar62 = fVar48;
											}
											fVar57 = (fVar54 - fVar60) * 0.5;
											uVar37 = uVar37 + 1;
											fVar58 = (fVar61 - fVar55) * 0.5;
											fVar54 = (fVar62 - fVar56) * 0.5;
											fVar60 = fVar60 + fVar57;
											fVar55 = fVar55 + fVar58;
											fVar56 = fVar56 + fVar54;
										} while ((int)uVar37 < (int)uVar11);
									}
									pIVar21 = UnityEngine_Component.GetComponentInParent<object>(*ppUVar38,  Method_UnityEngine_Component_GetComponentInParent<RollDoor>__);
									if (pIVar21 == null) {
										bVar9 = false;
									}
									else {
										x = pIVar21[10].klass;
										pUVar18 = *ppUVar38;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar9 = UnityEngine_Object.op_Equality(x,pUVar18);
									}
									fVar42 = (fVar42 + fVar42) * (fVar45 + fVar45) * (fVar47 + fVar47);
									if ((1e-06 < fVar42) && (bVar9 == false)) {
										pSVar17 = UnityEngine_Object.get_name(*ppUVar38);
										bVar9 = System_String.StartsWith(pSVar17,"Rock");
										fVar45 = 0.1;
										if (!bVar9) {
											fVar45 = 0.6;
										}
										if ((fVar54 + fVar54) * (fVar58 + fVar58) * (fVar57 + fVar57) < fVar42 * fVar45) {
											pMVar31 = Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__;
											pSVar19 =  System_Collections_Generic_Dictionary<object,_object>.get_Item( __this_00.Hits,"ColliderTooSmall",  Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__);
											pUVar20 = UnityEngine_Component.get_transform(*ppUVar38);
											pUVar41 = *ppUVar40;
											if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar17 = Wardraft_Dev_MapGlitchScan.Path(pUVar20,pUVar41,pMVar31);
											pMVar31 = Method_System_Collections_Generic_List<string>_Add__;
											pSVar13 = pSVar19._items;
											pSVar19._version = pSVar19._version + 1;
											uVar11 = pSVar19._size;
											if (uVar11 < (uint)pSVar13.Length) {
												pSVar19._size = uVar11 + 1;
												pSVar13[(int)uVar11] = pSVar17;
												func_0x026009b8();
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(pSVar19,pSVar17, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar31 + 0x20) + 0xc0) + 0x70));
											}
										}
									}
								}
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_150,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
						if (__this_01 != null) {
							System_Collections_Generic_List<object>.GetEnumerator(auStack_210,__this_01,  Method_System_Collections_Generic_List<MeshRenderer>_GetEnumerator__);
							SStack_190._version = (int)fStack_204;
							SStack_190._index = (int)fStack_208;
							SStack_190._current = CONCAT44(fStack_1fc,fStack_200);
							SStack_190._list = auStack_210;
		LAB_02a5b7c0:
							bVar9 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_190,  Method_System_Collections_Generic_List_Enumerator<MeshRenderer>_MoveNext__);
							pIVar21 = SStack_190._current;
							if (bVar9) {
								pUVar18 =  UnityEngine_Component.GetComponent<object>(SStack_190._current,  Method_UnityEngine_Component_GetComponent<Collider>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar9 = UnityEngine_Object.op_Inequality(pUVar18,null);
								if (!bVar9) {
									pSVar17 = UnityEngine_Object.get_name(pIVar21);
									pMVar31 = extraout_x1_02;
									if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar31 = extraout_x1_03;
									}
									bVar9 = Wardraft_Dev_MapGlitchScan.IsVisualOnly(pSVar17,pMVar31);
									if (!bVar9) {
										UnityEngine_Renderer.get_bounds(auStack_210,pIVar21);
										fVar45 = fStack_200 + fStack_200;
										fVar56 = fStack_1fc + fStack_1fc;
										fVar47 = fStack_204 + fStack_204;
										fVar42 = fVar45;
										if (fVar56 <= fVar45) {
											fVar42 = fVar56;
										}
										fVar57 = fVar47;
										if (fVar42 <= fVar47) {
											fVar57 = fVar42;
										}
										if (fVar57 <= 0.1) {
		LAB_02a5b8b0:
											UnityEngine_Renderer.get_bounds(auStack_210,pIVar21);
											fVar42 = fStack_208;
											auVar6 = auStack_210;
											UnityEngine_Renderer.get_bounds(auStack_210,pIVar21);
											fVar56 = fStack_1fc;
											fVar47 = fStack_200;
											fVar45 = fStack_204;
											pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar57 = (pUVar33.oneVector).x;
											fVar54 = (pUVar33.oneVector).y;
											fVar58 = (pUVar33.oneVector).z;
											UVar4 = UnityEngine_Quaternion.identityQuaternion;
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											auVar7 = auStack_210;
											halfExtents.x = fVar45 + fVar57 * 0.02;
											halfExtents.y = fVar47 + fVar54 * 0.02;
											halfExtents.z = fVar56 + fVar58 * 0.02;
											center.z = fVar42;
											auStack_210._0_4_ = auVar6._0_4_;
											auStack_210._4_4_ = auVar6._4_4_;
											center.x = (float)auStack_210._0_4_;
											center.y = (float)auStack_210._4_4_;
											auStack_210 = auVar7;
											bVar9 = UnityEngine_Physics.CheckBox(center,halfExtents,UVar4,1,1);
											if (bVar9) goto LAB_02a5b7c0;
										}
										else {
											if (fVar45 <= fVar56) {
												fVar45 = fVar56;
											}
											if (fVar47 <= fVar45) {
												fVar47 = fVar45;
											}
											if (fVar47 <= 0.3) goto LAB_02a5b8b0;
										}
										UnityEngine_Renderer.get_bounds(auStack_210,pIVar21);
										fVar42 = fStack_208;
										auVar6 = auStack_210;
										pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar56 = (pUVar33.oneVector).x;
										fVar47 = (pUVar33.oneVector).y;
										fVar45 = (pUVar33.oneVector).z;
										UVar4 = UnityEngine_Quaternion.identityQuaternion;
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										auVar7 = auStack_210;
										halfExtents_00.x = fVar56 * 0.005;
										halfExtents_00.y = fVar47 * 0.005;
										halfExtents_00.z = fVar45 * 0.005;
										center_00.z = fVar42;
										auStack_210._0_4_ = auVar6._0_4_;
										auStack_210._4_4_ = auVar6._4_4_;
										center_00.x = (float)auStack_210._0_4_;
										center_00.y = (float)auStack_210._4_4_;
										auStack_210 = auVar7;
										uVar11 = UnityEngine_Physics.OverlapBoxNonAlloc(center_00,halfExtents_00,results,UVar4,1,1);
										if ((int)uVar11 < 1) {
											bVar9 = false;
										}
										else {
											uVar44 = 0;
											do {
												bVar9 = System_Collections_Generic_HashSet<object>.Contains(__this_02,results[uVar44],  Method_System_Collections_Generic_HashSet<Collider>_Contains__);
												uVar44 = uVar44 + 1;
												if (bVar9) goto LAB_02a5b7c0;
											} while (uVar11 != uVar44);
											bVar9 = uVar44 < uVar11;
										}
										pUVar20 = UnityEngine_Component.get_transform(pIVar21);
										pUVar20 = UnityEngine_Transform.get_parent(pUVar20);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pMVar31 = 0x0;
										bVar10 = UnityEngine_Object.op_Inequality(pUVar20,null);
										if (bVar10) {
											pSStack_1b0 = 0x0;
											fStack_1a8 = 0.0;
											fStack_1a4 = 0.0;
											uStack_198 = 0;
											fStack_1a0 = 0.0;
											fStack_19c = 0.0;
											pUVar20 = UnityEngine_Component.get_transform(pIVar21);
											pUVar20 = UnityEngine_Transform.get_parent(pUVar20);
											pSVar22 = UnityEngine_Transform.GetEnumerator(pUVar20);
		LAB_02a5bba4:
											pSVar34 = pSVar22.klass;
											uVar2._0_1_ = (pSVar34._2).rank;
											uVar2._1_1_ = (pSVar34._2).minimumAlignment;
											uVar44 = (ulong)uVar2;
											if (uVar44 != 0) {
												piVar36 = &((pSVar34._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar36 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
														pVVar23 = pSVar34.vtable + *piVar36;
														goto LAB_02a5bbf8;
													}
													uVar44 = uVar44 - 1;
													piVar36 = piVar36 + 4;
												} while (uVar44 != 0);
											}
											pMVar31 = 0x0;
											pVVar23 = (VirtualInvokeData *)func_0x025e35b8(pSVar22);
		LAB_02a5bbf8:
											uVar44 = (*pVVar23.methodPtr)(pSVar22,pVVar23.method);
											if ((uVar44 & 1) != 0) {
												pSVar34 = pSVar22.klass;
												uVar3._0_1_ = (pSVar34._2).rank;
												uVar3._1_1_ = (pSVar34._2).minimumAlignment;
												uVar44 = (ulong)uVar3;
												if (uVar44 != 0) {
													piVar36 = &((pSVar34._1).interfaceOffsets).offset;
													do {
														if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar36 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
															pVVar23 = pSVar34.vtable + (*piVar36 + 1);
															goto LAB_02a5bc60;
														}
														uVar44 = uVar44 - 1;
														piVar36 = piVar36 + 4;
													} while (uVar44 != 0);
												}
												pVVar23 = (VirtualInvokeData *) func_0x025e35b8(pSVar22,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02a5bc60:
												pUVar24 =  (*pVVar23.methodPtr)(pSVar22,pVVar23.method);
												bVar1 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
												if (((pUVar24.klass._2).naturalAligment < bVar1) || ((pUVar24.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Transform_TypeInfo)) {
													ThrowInvalidCastException();
												}
												pUVar18 =  UnityEngine_Component.GetComponent<object>(pUVar24,

																										Method_UnityEngine_Component_GetComponent<Collider>__);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pMVar31 = 0x0;
												bVar10 = UnityEngine_Object.op_Equality(pUVar18,null);
												if (!bVar10) {
													pMVar31 = Method_System_Collections_Generic_HashSet<Collider>_Contains__;
													bVar10 = System_Collections_Generic_HashSet<object>.Contains(__this_02,pUVar18,  Method_System_Collections_Generic_HashSet<Collider>_Contains__);
													if (bVar10) {
														UnityEngine_Collider.get_bounds(auStack_210, pUVar18);
														fVar56 = fStack_1fc;
														fVar47 = fStack_200;
														fVar45 = fStack_204;
														fVar42 = fStack_208;
														uVar5 = auStack_210._0_4_;
														uVar8 = auStack_210._4_4_;
														UnityEngine_Renderer.get_bounds(auStack_210, pIVar21);
														if ((((((float)uVar5 - fVar45 <= (float)auStack_210._0_4_ + fStack_204) && ((float)auStack_210._4_4_ - fStack_200 <= (float)uVar8 + fVar47)) && ((float)auStack_210._0_4_ - fStack_204 <= (float)uVar5 + fVar45)) && (((float)uVar8 - fVar47 <= (float)auStack_210._4_4_ + fStack_200 && (fVar42 - fVar56 <= fStack_208 + fStack_1fc)))) && (fStack_208 - fStack_1fc <= fVar42 + fVar56)) {
															if (pSStack_1b0._0_1_ == false) {
																UnityEngine_Collider.get_bounds(auStack_210, pUVar18);
																pSStack_290 = auStack_210;
																uStack_288._4_4_ = fStack_204;
																uStack_288._0_4_ = fStack_208;
																uStack_280._4_4_ = fStack_1fc;
																uStack_280._0_4_ = fStack_200;
																auStack_210 = (undefined1  [8])0x0;
																fStack_208 = 0.0;
																fStack_204 = 0.0;
																uStack_1f8 = 0;
																fStack_200 = 0.0;
																fStack_1fc = 0.0;
																apSStack_e0[0] = pSStack_290;
																pMVar31 = Method_System_Nullable<Bounds>__ctor__;
																apSStack_e0[1] = uStack_288;
																apSStack_e0[2] = uStack_280;
																System_Nullable<Bounds>.ctor(auStack_210, apSStack_e0,  Method_System_Nullable<Bounds>__ctor__);
															}
															else {
																System_Nullable<Bounds>.get_Value(auStack_210, &pSStack_1b0,  Method_System_Nullable<Bounds>_get_Value__);
																fVar56 = fStack_1fc;
																fVar47 = fStack_200;
																fVar45 = fStack_204;
																fVar42 = fStack_208;
																auVar6 = auStack_210;
																UnityEngine_Collider.get_bounds(auStack_210, pUVar18);
																fVar60 = auVar6._0_4_;
																fVar58 = fVar60 - fVar45;
																fVar55 = auVar6._4_4_;
																fVar54 = fVar55 - fVar47;
																fVar57 = fVar42 - fVar56;
																fVar59 = auStack_210._0_4_ - fStack_204;
																fVar43 = auStack_210._4_4_ - fStack_200;
																uVar50 = CONCAT44(fVar43,fVar59);
																fVar61 = fStack_208 - fStack_1fc;
																fVar60 = fVar60 + fVar45;
																fVar55 = fVar55 + fVar47;
																fVar42 = fVar42 + fVar56;
																fVar45 = auStack_210._0_4_ + fStack_204;
																fVar47 = auStack_210._4_4_ + fStack_200;
																uVar44 = CONCAT44(fVar47,fVar45);
																fVar56 = fStack_208 + fStack_1fc;
																uVar49 = uVar50 ^ (uVar50 ^ CONCAT44(fVar54,fVar58)) & CONCAT44(-(uint)(fVar54 < fVar43), -(uint)(fVar58 < fVar59));
																if (fVar61 <= fVar57) {
																	fVar57 = fVar61;
																}
																uVar50 = uVar50 ^ (uVar50 ^ CONCAT44(fVar55,fVar60)) & CONCAT44(-(uint)(fVar43 < fVar55), -(uint)(fVar59 < fVar60));
																if (fVar42 <= fVar61) {
																	fVar42 = fVar61;
																}
																fVar58 = (float)uVar49;
																fVar60 = (float)(uVar49 >> 0x20);
																fVar54 = ((float)uVar50 - fVar58) * 0.5;
																fVar55 = ((float)(uVar50 >> 0x20) - fVar60) * 0.5;
																fVar42 = (fVar42 - fVar57) * 0.5;
																auStack_210 = (undefined1  [8])0x0;
																fStack_208 = 0.0;
																fStack_204 = 0.0;
																uStack_1f8 = 0;
																fStack_200 = 0.0;
																fStack_1fc = 0.0;
																fVar58 = fVar58 + fVar54;
																fVar60 = fVar60 + fVar55;
																fVar59 = fVar58 - fVar54;
																fVar43 = fVar60 - fVar55;
																uVar49 = CONCAT44(fVar43,fVar59);
																fVar54 = fVar54 + fVar58;
																fVar55 = fVar55 + fVar60;
																fStack_b8 = (fVar57 + fVar42) - fVar42;
																fVar42 = fVar42 + fVar57 + fVar42;
																uVar49 = uVar49 ^ (uVar49 ^ uVar44) & ~CONCAT44(-(uint)(fVar43 < fVar47), -(uint)(fVar59 < fVar45));
																uVar44 = uVar44 ^ (uVar44 ^ CONCAT44(fVar55,fVar54)) & CONCAT44(-(uint)(fVar47 < fVar55), -(uint)(fVar45 < fVar54));
																if (fVar56 <= fStack_b8) {
																	fStack_b8 = fVar56;
																}
																if (fVar42 <= fVar56) {
																	fVar42 = fVar56;
																}
																fVar45 = (float)uVar49;
																fVar47 = (float)(uVar49 >> 0x20);
																fStack_b4 = ((float)uVar44 - fVar45) * 0.5;
																fStack_b0 = ((float)(uVar44 >> 0x20) - fVar47) * 0.5;
																fStack_ac = (fVar42 - fStack_b8) * 0.5;
																pSStack_c0 =  CONCAT44(fVar47 + fStack_b0,fVar45 + fStack_b4);
																fStack_b8 = fStack_b8 + fStack_ac;
																pMVar31 = Method_System_Nullable<Bounds>__ctor__;
																System_Nullable<Bounds>.ctor(auStack_210, &pSStack_c0,  Method_System_Nullable<Bounds>__ctor__);
															}
															pSStack_1b0 = auStack_210;
															fStack_1a8 = fStack_208;
															fStack_19c = fStack_1fc;
															uStack_198 = uStack_1f8;
															fStack_1a4 = fStack_204;
															fStack_1a0 = fStack_200;
														}
													}
												}
												goto LAB_02a5bba4;
											}
											plVar25 = (long *)func_0x02600b70(pSVar22,System_IDisposable_TypeInfo);
											if (plVar25 != (long *)0x0) {
												lVar35 = *plVar25;
												uVar44 = (ulong)*(ushort *)(lVar35 + 0x12e);
												if (uVar44 != 0) {
													piVar36 = (int *)(*(long *)(lVar35 + 0xb0) + 8);
													do {
														if (*(System_IDisposable_c **)(piVar36 + -2) == System_IDisposable_TypeInfo) {
															puVar26 = (undefined8 *)(lVar35 + (long)*piVar36 * 0x10 + 0x138);
															goto LAB_02a5bfc4;
														}
														uVar44 = uVar44 - 1;
														piVar36 = piVar36 + 4;
													} while (uVar44 != 0);
												}
												pMVar31 = 0x0;
												puVar26 = (undefined8 *)func_0x025e35b8(plVar25);
		LAB_02a5bfc4:
												(*(code *)*puVar26)(plVar25,puVar26[1]);
											}
											if (pSStack_1b0._0_1_ != false) {
												System_Nullable<Bounds>.get_Value(apSStack_2b0, &pSStack_1b0, Method_System_Nullable<Bounds>_get_Value__);
												fStack_208 = SUB84(apSStack_2b0[1],0);
												fStack_204 = (float)((ulong)apSStack_2b0[1] >> 0x20);
												auStack_210 = (undefined1  [8])apSStack_2b0[0];
												fStack_200 = SUB84(apSStack_2b0[2],0);
												fStack_1fc = (float)((ulong)apSStack_2b0[2] >> 0x20);
												UnityEngine_Renderer.get_bounds(apSStack_2c8, pIVar21);
												apSStack_2b0[1] = apSStack_2c8[1];
												apSStack_2b0[0] = apSStack_2c8[0];
												apSStack_2b0[2] = apSStack_2c8[2];
												if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												apSStack_2e0[1]._4_4_ = fStack_204;
												apSStack_2e0[1]._0_4_ = fStack_208;
												apSStack_2e0[2]._4_4_ = fStack_1fc;
												apSStack_2e0[2]._0_4_ = fStack_200;
												apSStack_2e0[0] = auStack_210;
												apSStack_300[1] = apSStack_2b0[1];
												apSStack_300[0] = apSStack_2b0[0];
												apSStack_300[2] = apSStack_2b0[2];
												bVar10 = Wardraft_Dev_MapGlitchScan.Contains(apSStack_2e0, apSStack_300,0.08,pMVar31);
												if (bVar10) {
													System_Nullable<Bounds>.get_Value(auStack_210, &pSStack_1b0, Method_System_Nullable<Bounds>_get_Value__);
													fVar42 = fStack_204;
													UnityEngine_Renderer.get_bounds(auStack_210, pIVar21);
													if ((fStack_204 + fStack_204) * 0.9 <= fVar42 + fVar42) {
														System_Nullable<Bounds>.get_Value(auStack_210, &pSStack_1b0,  Method_System_Nullable<Bounds>_get_Value__);
														fVar42 = fStack_1fc;
														UnityEngine_Renderer.get_bounds(auStack_210, pIVar21);
														if (!bVar9 && fVar42 + fVar42 < (fStack_1fc + fStack_1fc) * 0.9) goto LAB_02a5c0c4;
														goto LAB_02a5b7c0;
													}
												}
											}
											if (bVar9) goto LAB_02a5b7c0;
										}
		LAB_02a5c0c4:
										pMVar31 = Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__;
										pSVar19 =  System_Collections_Generic_Dictionary<object,_object>.get_Item( __this_00.Hits,"NoCollider",  Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__);
										pUVar20 = UnityEngine_Component.get_transform(pIVar21);
										pUVar41 = *ppUVar40;
										if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar17 = Wardraft_Dev_MapGlitchScan.Path(pUVar20,pUVar41,pMVar31);
										pMVar31 = Method_System_Collections_Generic_List<string>_Add__;
										pSVar13 = pSVar19._items;
										pSVar19._version = pSVar19._version + 1;
										uVar11 = pSVar19._size;
										if (uVar11 < (uint)pSVar13.Length) {
											pSVar19._size = uVar11 + 1;
											pSVar13[(int)uVar11] = pSVar17;
											func_0x026009b8();
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar19,pSVar17, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar31 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
								goto LAB_02a5b7c0;
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_190,  Method_System_Collections_Generic_List_Enumerator<MeshRenderer>_Dispose__);
							if ((Wardraft_Dev_MapGlitchScan_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_04 = Wardraft_Dev_MapGlitchScan_<>c.__9__7_2;
							if (__this_04 == null) {
								if ((Wardraft_Dev_MapGlitchScan_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								object = Wardraft_Dev_MapGlitchScan_<>c.__9;
								__this_04 =  func_0x02600c80(System_Func<MeshRenderer,_bool>_TypeInfo);
								System_Func<object,_bool>.ctor(__this_04,object, (longlong)Method_Wardraft_Dev_MapGlitchScan_<>c_<Scan>b__7_2__, 0x0);
								ppSVar27 = &Wardraft_Dev_MapGlitchScan_<>c.__9__7_2;
								*ppSVar27 = __this_04;
								func_0x026009b8(ppSVar27,__this_04);
							}
							pSVar15 = System_Linq_Enumerable.Where<object>(__this_01, __this_04,  Method_System_Linq_Enumerable_Where<MeshRenderer>__);
							pSVar19 =  System_Linq_Enumerable.ToList<object>(pSVar15, Method_System_Linq_Enumerable_ToList<MeshRenderer>__);
							if (pSVar19 != null) {
								if (0 < pSVar19._size) {
									iVar12 = 0;
									do {
										pUVar24 =  System_Collections_Generic_List<object>.get_Item(pSVar19,iVar12,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
										if (pUVar24 == null) goto LAB_02a5cd68;
										pUVar20 = UnityEngine_Component.get_transform(pUVar24);
										pUVar28 =  System_Collections_Generic_List<object>.get_Item(pSVar19,iVar12,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
										if (pUVar28 == null) goto LAB_02a5cd68;
										UnityEngine_Renderer.get_bounds(auStack_210,pUVar28);
										uStack_1c8._4_4_ = fStack_204;
										uStack_1c8._0_4_ = fStack_208;
										uStack_1c0._4_4_ = fStack_1fc;
										uStack_1c0._0_4_ = fStack_200;
										uStack_1d0 = auStack_210;
										UnityEngine_Bounds.Expand(&uStack_1d0,0.004);
										iVar32 = pSVar19._size;
										iVar12 = iVar12 + 1;
										index = iVar12;
										if (iVar12 < iVar32) {
											do {
												pUVar24 =  System_Collections_Generic_List<object>.get_Item(pSVar19,index,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
												if (pUVar24 == null) goto LAB_02a5cd68;
												pUVar41 = UnityEngine_Component.get_transform(pUVar24);
												pMVar31 = Method_System_Collections_Generic_List<MeshRenderer>_get_Item__;
												pUVar28 =  System_Collections_Generic_List<object>.get_Item(pSVar19,index,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
												if (pUVar28 == null) goto LAB_02a5cd68;
												UnityEngine_Renderer.get_bounds(auStack_210,pUVar28);
												if ((float)uStack_1d0 - uStack_1c8._4_4_ <= (float)auStack_210._0_4_ + fStack_204) {
													if ((((float)auStack_210._4_4_ - fStack_200 <= uStack_1d0._4_4_ + (float)uStack_1c0) && ((float)auStack_210._0_4_ - fStack_204 <= (float)uStack_1d0 + uStack_1c8._4_4_)) && (uStack_1d0._4_4_ - (float)uStack_1c0 <= (float)auStack_210._4_4_ + fStack_200)) {
														if (((float)uStack_1c8 - uStack_1c0._4_4_ <= fStack_208 + fStack_1fc) && (fStack_208 - fStack_1fc <= (float)uStack_1c8 + uStack_1c0._4_4_)) {
															if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar9 = Wardraft_Dev_MapGlitchScan.CoplanarSameFacing(pUVar20,pUVar41,pMVar31);
															if (bVar9) {
																if ((__this_00 == null) || (__this_00.Hits ==  0x0)) goto LAB_02a5cd68;
																pMVar31 = Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__;
																pSVar29 =  System_Collections_Generic_Dictionary<object,_object>.get_Item(__this_00.Hits, "ZFighting",  Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__);
																pUVar39 = *ppUVar40;
																if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c(Wardraft_Dev_MapGlitchScan_TypeInfo);
																}
																pSVar17 = Wardraft_Dev_MapGlitchScan.Path(pUVar20,pUVar39,pMVar31);
																pSVar30 = Wardraft_Dev_MapGlitchScan.Path(pUVar41,*ppUVar40,pMVar31);
																pSVar17 = System_String.Concat(pSVar17," x ",pSVar30);
																pMVar31 = Method_System_Collections_Generic_List<string>_Add__;
																if (pSVar29 == null) goto LAB_02a5cd68;
																pSVar13 = pSVar29._items;
																pSVar29._version = pSVar29._version + 1;
																if (pSVar13 == null) goto LAB_02a5cd68;
																uVar11 = pSVar29._size;
																if (uVar11 < (uint)pSVar13.Length) {
																	pSVar29._size = uVar11 + 1;
																	pSVar13[(int)uVar11] = pSVar17;
																	func_0x026009b8();
																}
																else {
																	System_Collections_Generic_List<object>.AddWithResize(pSVar29,pSVar17, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar31 + 0x20) + 0xc0) + 0x70));
																}
															}
															if ((pUVar20 == null) || (pUVar39 = UnityEngine_Transform.get_parent(pUVar20), pUVar41 == null)) goto LAB_02a5cd68;
															y = UnityEngine_Transform.get_parent(pUVar41);
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(UnityEngine_Object_TypeInfo);
															}
															pMVar31 = 0x0;
															bVar9 = UnityEngine_Object.op_Inequality(pUVar39, y);
															if (bVar9) {
																if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																bVar9 = Wardraft_Dev_MapGlitchScan.PassesThrough(pUVar20,pUVar41,pMVar31);
																if (!bVar9) {
																	if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	bVar9 = Wardraft_Dev_MapGlitchScan.PassesThrough(pUVar41,pUVar20,pMVar31);
																	if (!bVar9) goto LAB_02a5c420;
																}
																if ((__this_00 == null) || (__this_00.Hits ==  0x0)) goto LAB_02a5cd68;
																pMVar31 = Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__;
																pSVar29 =  System_Collections_Generic_Dictionary<object,_object>.get_Item(__this_00.Hits, "PokeThrough",  Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__);
																pUVar39 = *ppUVar40;
																if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c(Wardraft_Dev_MapGlitchScan_TypeInfo);
																}
																pSVar17 = Wardraft_Dev_MapGlitchScan.Path(pUVar20,pUVar39,pMVar31);
																pSVar30 = Wardraft_Dev_MapGlitchScan.Path(pUVar41,*ppUVar40,pMVar31);
																pSVar17 = System_String.Concat(pSVar17," x ",pSVar30);
																pMVar31 = Method_System_Collections_Generic_List<string>_Add__;
																if (pSVar29 == null) goto LAB_02a5cd68;
																pSVar13 = pSVar29._items;
																pSVar29._version = pSVar29._version + 1;
																if (pSVar13 == null) goto LAB_02a5cd68;
																uVar11 = pSVar29._size;
																if (uVar11 < (uint)pSVar13.Length) {
																	pSVar29._size = uVar11 + 1;
																	pSVar13[(int)uVar11] = pSVar17;
																	func_0x026009b8();
																}
																else {
																	System_Collections_Generic_List<object>.AddWithResize(pSVar29,pSVar17, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar31 + 0x20) + 0xc0) + 0x70));
																}
															}
														}
													}
												}
		LAB_02a5c420:
												iVar32 = pSVar19._size;
												index = index + 1;
											} while (index < iVar32);
										}
									} while (iVar12 < iVar32);
								}
								System_Collections_Generic_List<object>.GetEnumerator(auStack_210,pSVar16,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
								SStack_150._version = (int)fStack_204;
								SStack_150._index = (int)fStack_208;
								SStack_150._current = CONCAT44(fStack_1fc,fStack_200);
								SStack_150._list = auStack_210;
		LAB_02a5c790:
								do {
									do {
										bVar9 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_150,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
										pIVar21 = SStack_150._current;
										if (!bVar9) {
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_150,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
											System_Collections_Generic_List<object>.GetEnumerator(auStack_210, __this_01,  Method_System_Collections_Generic_List<MeshRenderer>_GetEnumerator__);
											SStack_190._version = (int)fStack_204;
											SStack_190._index = (int)fStack_208;
											SStack_190._current = CONCAT44(fStack_1fc,fStack_200);
											SStack_190._list = auStack_210;
											while( true ) {
												do {
													do {
														do {
															bVar9 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_190,  Method_System_Collections_Generic_List_Enumerator<MeshRenderer>_MoveNext__);
															pIVar21 = SStack_190._current;
															if (!bVar9) {
																System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_190,  Method_System_Collections_Generic_List_Enumerator<MeshRenderer>_Dispose__);
																return __this_00;
															}
															pSVar17 = UnityEngine_Object.get_name(SStack_190._current);
															pMVar31 = extraout_x1_04;
															if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																pMVar31 = extraout_x1_05;
															}
															bVar9 = Wardraft_Dev_MapGlitchScan.IsVisualOnly(pSVar17,pMVar31);
														} while (!bVar9);
														pSVar17 = UnityEngine_Object.get_name(pIVar21);
														bVar9 = System_String.StartsWith(pSVar17,"Tree");
													} while (bVar9);
													UnityEngine_Renderer.get_bounds(auStack_210, pIVar21);
													fVar42 = fStack_208;
													auVar6 = auStack_210;
													UnityEngine_Renderer.get_bounds(auStack_210, pIVar21);
													fVar56 = fStack_1fc;
													fVar47 = fStack_200;
													fVar45 = fStack_204;
													pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar57 = (pUVar33.oneVector).x;
													fVar54 = (pUVar33.oneVector).y;
													fVar58 = (pUVar33.oneVector).z;
													UVar4 = UnityEngine_Quaternion.identityQuaternion;
													if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													auVar7 = auStack_210;
													halfExtents_02.x = fVar45 + fVar57 * 0.025;
													halfExtents_02.y = fVar47 + fVar54 * 0.025;
													halfExtents_02.z = fVar56 + fVar58 * 0.025;
													center_02.z = fVar42;
													auStack_210._0_4_ = auVar6._0_4_;
													auStack_210._4_4_ = auVar6._4_4_;
													center_02.x = (float)auStack_210._0_4_;
													center_02.y = (float)auStack_210._4_4_;
													auStack_210 = auVar7;
													iVar12 = UnityEngine_Physics.OverlapBoxNonAlloc(center_02,halfExtents_02,results,UVar4,1,1);
												} while (iVar12 != 0);
												if (__this_00.Hits == null) break;
												pMVar31 = Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__;
												pSVar16 =  System_Collections_Generic_Dictionary<object,_object>.get_Item(__this_00.Hits,"Floating",  Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__);
												pUVar20 = UnityEngine_Component.get_transform(pIVar21);
												pUVar41 = *ppUVar40;
												if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar17 = Wardraft_Dev_MapGlitchScan.Path(pUVar20,pUVar41,pMVar31);
												pMVar31 = Method_System_Collections_Generic_List<string>_Add__;
												pSVar13 = pSVar16._items;
												pSVar16._version = pSVar16._version + 1;
												uVar11 = pSVar16._size;
												if (uVar11 < (uint)pSVar13.Length) {
													pSVar16._size = uVar11 + 1;
													pSVar13[(int)uVar11] = pSVar17;
													func_0x026009b8();
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar16,pSVar17, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar31 + 0x20) + 0xc0) + 0x70));
												}
											}
											ThrowNullReferenceException();
										}
										pSVar17 = UnityEngine_Object.get_name(SStack_150._current);
										bVar9 = System_String.op_Equality(pSVar17,"Ground");
									} while (bVar9);
									UnityEngine_Collider.get_bounds(auStack_210,pIVar21);
									fVar56 = fStack_1fc;
									fVar47 = fStack_200;
									fVar45 = fStack_204;
									fVar42 = fStack_208;
									auVar6 = auStack_210;
									pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar54 = (pUVar33.oneVector).x;
									fVar58 = (pUVar33.oneVector).y;
									fVar57 = (pUVar33.oneVector).z;
									UVar4 = UnityEngine_Quaternion.identityQuaternion;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									auVar7 = auStack_210;
									halfExtents_01.x = fVar45 + fVar54 * 0.015;
									halfExtents_01.y = fVar47 + fVar58 * 0.015;
									halfExtents_01.z = fVar56 + fVar57 * 0.015;
									center_01.z = fVar42;
									auStack_210._0_4_ = auVar6._0_4_;
									auStack_210._4_4_ = auVar6._4_4_;
									center_01.x = (float)auStack_210._0_4_;
									center_01.y = (float)auStack_210._4_4_;
									auStack_210 = auVar7;
									uVar11 = UnityEngine_Physics.OverlapBoxNonAlloc(center_01,halfExtents_01,results,UVar4,1,1);
									if (0 < (int)uVar11) {
										uVar44 = 0;
										do {
											pUVar18 = results[uVar44];
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar9 = UnityEngine_Object.op_Inequality(pUVar18,pIVar21);
											if (bVar9) {
												pMVar31 = Method_System_Collections_Generic_HashSet<Collider>_Contains__;
												bVar9 = System_Collections_Generic_HashSet<object>.Contains(__this_02,results[uVar44],  Method_System_Collections_Generic_HashSet<Collider>_Contains__);
												if (bVar9) {
													b = results[uVar44];
													if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar9 = Wardraft_Dev_MapGlitchScan.Touch(pIVar21,b,pMVar31);
													if (bVar9) goto LAB_02a5c790;
												}
											}
											uVar44 = uVar44 + 1;
										} while (uVar11 != uVar44);
									}
									pMVar31 = Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__;
									pSVar16 =  System_Collections_Generic_Dictionary<object,_object>.get_Item( __this_00.Hits,"Floating",  Method_System_Collections_Generic_Dictionary<string,_List<string>>_get_Item__);
									pUVar20 = UnityEngine_Component.get_transform(pIVar21);
									pUVar41 = *ppUVar40;
									if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar17 = Wardraft_Dev_MapGlitchScan.Path(pUVar20,pUVar41,pMVar31);
									pMVar31 = Method_System_Collections_Generic_List<string>_Add__;
									pSVar13 = pSVar16._items;
									pSVar16._version = pSVar16._version + 1;
									uVar11 = pSVar16._size;
									if (uVar11 < (uint)pSVar13.Length) {
										pSVar16._size = uVar11 + 1;
										pSVar13[(int)uVar11] = pSVar17;
										func_0x026009b8();
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar16,pSVar17, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar31 + 0x20) + 0xc0) + 0x70));
									}
								} while( true );
							}
						}
					}
				}
			}
		}
		LAB_02a5cd68:
		ThrowNullReferenceException();
	}

	private static bool Touch(Collider a, Collider b)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Quaternion_o rotationA;
		UnityEngine_Quaternion_o rotationB;
		UnityEngine_Bounds_o UStack_90;
		float fStack_74;
		UnityEngine_Vector3_o UStack_70;

		UStack_70.z = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		fStack_74 = 0.0;
		if ((a != null) && (pUVar2 = UnityEngine_Component.get_transform(a), pUVar2 != null)) {
			UVar6 = UnityEngine_Transform.get_position(pUVar2);
			pUVar2 = UnityEngine_Component.get_transform(a);
			if ((pUVar2 != null) && ((rotationA = UnityEngine_Transform.get_rotation(pUVar2), b != 0x0 && (pUVar2 = UnityEngine_Component.get_transform(b), pUVar2 != null)))) {
				UVar7 = UnityEngine_Transform.get_position(pUVar2);
				pUVar2 = UnityEngine_Component.get_transform(b);
				if (pUVar2 != null) {
					rotationB = UnityEngine_Transform.get_rotation(pUVar2);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Physics.ComputePenetration(a,UVar6,rotationA,b,UVar7,rotationB,&UStack_70,&fStack_74);
					if (bVar1) {
						bVar1 = true;
					}
					else {
						UnityEngine_Collider.get_bounds(&UStack_90,a);
						UVar6 = UnityEngine_Collider.ClosestPoint(b,UStack_90.m_Center);
						UVar7 = UnityEngine_Collider.ClosestPoint(a,UVar6);
						fVar3 = UVar6.x - UVar7.x;
						fVar4 = UVar6.y - UVar7.y;
						fVar5 = UVar6.z - UVar7.z;
						bVar1 = fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4 < 0.000225;
					}
					return bVar1;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MapGlitchScan.<Faces>d__10))]
	private static IEnumerable<MapGlitchScan.Face> Faces(Transform t)
	{
		Wardraft_Dev_MapGlitchScan__Faces_d__10_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_MapGlitchScan_<Faces>d__10_TypeInfo,method);
		Wardraft_Dev_MapGlitchScan_<Faces>d__10.ctor(this,-2);
		if (this != null) {
			this.__3__t = t;
			func_0x026009b8(&this.__3__t,t);
			return this;
		}
		ThrowNullReferenceException();
	}

	private static bool CoplanarSameFacing(Transform a, Transform b)
	{
		ushort uVar1;
		ushort uVar2;
		byte bVar3;
		float fVar4;
		float fVar5;
		float fVar6;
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
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		bool bVar26;
		System_Collections_Generic_IEnumerable_MapGlitchScan_Face__o *pSVar27;
		VirtualInvokeData *pVVar28;
		long *plVar29;
		undefined8 *puVar30;
		long *plVar31;
		UnityEngine_Transform_o *extraout_x1;
		UnityEngine_Transform_o *extraout_x1_00;
		UnityEngine_Transform_o *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		System_Collections_Generic_IEnumerable_MapGlitchScan_Face__c *pSVar32;
		long lVar33;
		ulong uVar34;
		int *piVar35;
		uint uVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		float fStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		method_00 = b;
		if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		pSVar27 = Wardraft_Dev_MapGlitchScan.Faces(a,method_00);
		pSVar32 = pSVar27.klass;
		uVar1._0_1_ = (pSVar32._2).rank;
		uVar1._1_1_ = (pSVar32._2).minimumAlignment;
		uVar34 = (ulong)uVar1;
		if (uVar34 != 0) {
			piVar35 = &((pSVar32._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar35 + -2)).interfaceType == System_Collections_Generic_IEnumerable<MapGlitchScan_Face>_TypeInfo) {
					pVVar28 = pSVar32.vtable + *piVar35;
					goto LAB_02a5d4cc;
				}
				uVar34 = uVar34 - 1;
				piVar35 = piVar35 + 4;
			} while (uVar34 != 0);
		}
		pVVar28 = (VirtualInvokeData *) func_0x025e35b8(pSVar27, System_Collections_Generic_IEnumerable<MapGlitchScan_Face>_TypeInfo,0);
		LAB_02a5d4cc:
		plVar29 = (long *)(*pVVar28.methodPtr)(pSVar27,pVVar28.method);
		bVar3 = 0;
		do {
			lVar33 = *plVar29;
			uVar34 = (ulong)*(ushort *)(lVar33 + 0x12e);
			if (uVar34 != 0) {
				piVar35 = (int *)(*(long *)(lVar33 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar35 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar30 = (undefined8 *)(lVar33 + (long)*piVar35 * 0x10 + 0x138);
						goto LAB_02a5d568;
					}
					uVar34 = uVar34 - 1;
					piVar35 = piVar35 + 4;
				} while (uVar34 != 0);
			}
			puVar30 = (undefined8 *)func_0x025e35b8(plVar29,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02a5d568:
			uVar34 = (*(code *)*puVar30)(plVar29,puVar30[1]);
			if ((uVar34 & 1) == 0) {
				uVar36 = 8;
				break;
			}
			lVar33 = *plVar29;
			uVar34 = (ulong)*(ushort *)(lVar33 + 0x12e);
			if (uVar34 != 0) {
				piVar35 = (int *)(*(long *)(lVar33 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_MapGlitchScan_Face__c **)(piVar35 + -2) == System_Collections_Generic_IEnumerator<MapGlitchScan_Face>_TypeInfo) {
						puVar30 = (undefined8 *)(lVar33 + (long)*piVar35 * 0x10 + 0x138);
						goto LAB_02a5d5c4;
					}
					uVar34 = uVar34 - 1;
					piVar35 = piVar35 + 4;
				} while (uVar34 != 0);
			}
			puVar30 = (undefined8 *) func_0x025e35b8(plVar29, System_Collections_Generic_IEnumerator<MapGlitchScan_Face>_TypeInfo,0);
		LAB_02a5d5c4:
			(*(code *)*puVar30)(&fStack_d8,plVar29,puVar30[1]);
			fVar24 = fStack_a4;
			fVar22 = fStack_a8;
			fVar20 = fStack_ac;
			fVar18 = fStack_b0;
			fVar16 = fStack_b4;
			fVar14 = fStack_b8;
			fVar12 = fStack_bc;
			fVar10 = fStack_c0;
			fVar9 = fStack_c4;
			fVar8 = fStack_c8;
			fVar7 = fStack_cc;
			fVar6 = fStack_d0;
			fVar5 = fStack_d4;
			fVar4 = fStack_d8;
			method_01 = extraout_x1_01;
			if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_02;
			}
			pSVar27 = Wardraft_Dev_MapGlitchScan.Faces(b,method_01);
			pSVar32 = pSVar27.klass;
			uVar2._0_1_ = (pSVar32._2).rank;
			uVar2._1_1_ = (pSVar32._2).minimumAlignment;
			uVar34 = (ulong)uVar2;
			if (uVar34 != 0) {
				piVar35 = &((pSVar32._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar35 + -2)).interfaceType == System_Collections_Generic_IEnumerable<MapGlitchScan_Face>_TypeInfo) {
						pVVar28 = pSVar32.vtable + *piVar35;
						goto LAB_02a5d6a0;
					}
					uVar34 = uVar34 - 1;
					piVar35 = piVar35 + 4;
				} while (uVar34 != 0);
			}
			pVVar28 = (VirtualInvokeData *) func_0x025e35b8(pSVar27, System_Collections_Generic_IEnumerable<MapGlitchScan_Face>_TypeInfo,0);
		LAB_02a5d6a0:
			plVar31 = (long *)(*pVVar28.methodPtr)(pSVar27,pVVar28.method);
		LAB_02a5d700:
			do {
				do {
					lVar33 = *plVar31;
					uVar34 = (ulong)*(ushort *)(lVar33 + 0x12e);
					if (uVar34 != 0) {
						piVar35 = (int *)(*(long *)(lVar33 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar35 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar30 = (undefined8 *)(lVar33 + (long)*piVar35 * 0x10 + 0x138);
								goto LAB_02a5d74c;
							}
							uVar34 = uVar34 - 1;
							piVar35 = piVar35 + 4;
						} while (uVar34 != 0);
					}
					puVar30 = (undefined8 *)func_0x025e35b8(plVar31,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02a5d74c:
					uVar34 = (*(code *)*puVar30)(plVar31,puVar30[1]);
					if ((uVar34 & 1) == 0) {
						uVar36 = 2;
						goto joined_r0x02a5da28;
					}
					lVar33 = *plVar31;
					uVar34 = (ulong)*(ushort *)(lVar33 + 0x12e);
					if (uVar34 != 0) {
						piVar35 = (int *)(*(long *)(lVar33 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_MapGlitchScan_Face__c **)(piVar35 + -2) == System_Collections_Generic_IEnumerator<MapGlitchScan_Face>_TypeInfo) {
								puVar30 = (undefined8 *)(lVar33 + (long)*piVar35 * 0x10 + 0x138);
								goto LAB_02a5d7a8;
							}
							uVar34 = uVar34 - 1;
							piVar35 = piVar35 + 4;
						} while (uVar34 != 0);
					}
					puVar30 = (undefined8 *) func_0x025e35b8(plVar31, System_Collections_Generic_IEnumerator<MapGlitchScan_Face>_TypeInfo,0);
		LAB_02a5d7a8:
					(*(code *)*puVar30)(&fStack_d8,plVar31,puVar30[1]);
					fVar25 = fStack_a4;
					fVar23 = fStack_a8;
					fVar21 = fStack_ac;
					fVar19 = fStack_b0;
					fVar17 = fStack_b4;
					fVar15 = fStack_b8;
					fVar13 = fStack_bc;
					fVar11 = fStack_c0;
					fVar43 = fStack_c4;
					fVar41 = fStack_c8;
					fVar40 = fStack_cc;
					fVar39 = fStack_d0;
					fVar42 = fStack_d4;
					fVar37 = fStack_d8;
				} while (fVar9 * fStack_c4 + fVar7 * fStack_cc + fVar8 * fStack_c8 < 0.9999);
				fVar44 = fStack_d8 - fVar4;
				fVar45 = fStack_d4 - fVar5;
				fVar38 = fStack_d0 - fVar6;
			} while (0.002 < ABS(fVar9 * fVar38 + fVar7 * fVar44 + fVar8 * fVar45));
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			position.y = fVar5 + fVar8 * 0.006;
			position.x = fVar4 + fVar7 * 0.006;
			position.z = fVar6 + fVar9 * 0.006;
			bVar26 = UnityEngine_Physics.CheckSphere(position,0.002,1,1);
			if (bVar26) {
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				position_00.x = fVar37 + fVar40 * 0.006;
				position_00.y = fVar42 + fVar41 * 0.006;
				position_00.z = fVar39 + fVar43 * 0.006;
				bVar26 = UnityEngine_Physics.CheckSphere(position_00,0.002,1,1);
				if (bVar26) goto LAB_02a5d700;
			}
			fVar42 = fVar14 * fVar38 + fVar10 * fVar44 + fVar12 * fVar45;
			fVar39 = fVar20 * fVar38 + fVar16 * fVar44 + fVar18 * fVar45;
			fVar37 = ABS(fVar14 * fVar15 + fVar10 * fVar11 + fVar12 * fVar13) * fVar23 + fVar25 * ABS(fVar14 * fVar21 + fVar10 * fVar17 + fVar12 * fVar19);
			fVar40 = ABS(fVar20 * fVar15 + fVar16 * fVar11 + fVar18 * fVar13) * fVar23 + fVar25 * ABS(fVar20 * fVar21 + fVar16 * fVar17 + fVar18 * fVar19);
			fVar41 = fVar42 + fVar37;
			fVar42 = fVar42 - fVar37;
			fVar43 = fVar39 + fVar40;
			fVar39 = fVar39 - fVar40;
			fVar37 = fVar22;
			if (fVar41 <= fVar22) {
				fVar37 = fVar41;
			}
			fVar40 = -fVar22;
			if (-fVar22 <= fVar42) {
				fVar40 = fVar42;
			}
			fVar42 = fVar24;
			if (fVar43 <= fVar24) {
				fVar42 = fVar43;
			}
			fVar41 = -fVar24;
			if (-fVar24 <= fVar39) {
				fVar41 = fVar39;
			}
			if ((fVar37 - fVar40 <= 0.02) || (fVar42 - fVar41 <= 0.02)) goto LAB_02a5d700;
			bVar3 = 1;
			uVar36 = 7;
		joined_r0x02a5da28:
			if (plVar31 != (long *)0x0) {
				lVar33 = *plVar31;
				uVar34 = (ulong)*(ushort *)(lVar33 + 0x12e);
				if (uVar34 != 0) {
					piVar35 = (int *)(*(long *)(lVar33 + 0xb0) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar35 + -2) == System_IDisposable_TypeInfo) {
							puVar30 = (undefined8 *)(lVar33 + (long)*piVar35 * 0x10 + 0x138);
							goto LAB_02a5da80;
						}
						uVar34 = uVar34 - 1;
						piVar35 = piVar35 + 4;
					} while (uVar34 != 0);
				}
				puVar30 = (undefined8 *)func_0x025e35b8(plVar31,System_IDisposable_TypeInfo,0);
		LAB_02a5da80:
				(*(code *)*puVar30)(plVar31,puVar30[1]);
			}
		} while ((uVar36 | 2) == 2);
		if (plVar29 != (long *)0x0) {
			lVar33 = *plVar29;
			uVar34 = (ulong)*(ushort *)(lVar33 + 0x12e);
			if (uVar34 != 0) {
				piVar35 = (int *)(*(long *)(lVar33 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar35 + -2) == System_IDisposable_TypeInfo) {
						puVar30 = (undefined8 *)(lVar33 + (long)*piVar35 * 0x10 + 0x138);
						goto LAB_02a5db54;
					}
					uVar34 = uVar34 - 1;
					piVar35 = piVar35 + 4;
				} while (uVar34 != 0);
			}
			puVar30 = (undefined8 *)func_0x025e35b8(plVar29,System_IDisposable_TypeInfo,0);
		LAB_02a5db54:
			(*(code *)*puVar30)(plVar29,puVar30[1]);
		}
		return (bool)(uVar36 == 7 & bVar3);
	}

	private static bool PassesThrough(Transform a, Transform b)
	{
		bool bVar1;
		float fVar2;
		UnityEngine_Renderer_o *pUVar3;
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 uVar4;
		int iVar5;
		UnityEngine_Quaternion_StaticFields *pUVar6;
		int iVar7;
		int iVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Quaternion_o UVar17;
		UnityEngine_Quaternion_o UVar18;
		UnityEngine_Bounds_o UStack_68;

		if (a != null) {
			UVar17 = UnityEngine_Transform.get_rotation(a);
			if (b != null) {
				UVar18 = UnityEngine_Transform.get_rotation(b);
				fVar9 = (float)NEON_fminnm(ABS(UVar17.w * UVar18.w + UVar17.z * UVar18.z + UVar17.x * UVar18.x + UVar17.y * UVar18.y),0x3f800000);
				if ((fVar9 <= 0.999999) && (fVar9 = (float)func_0x05699b20(), 0.5 < (fVar9 + fVar9) * 57.29578)) {
					UVar17 = UnityEngine_Transform.get_rotation(a);
					UVar18 = UnityEngine_Transform.get_rotation(b);
					fVar9 = (float)NEON_fminnm(ABS(UVar17.w * UVar18.w + UVar17.z * UVar18.z + UVar17.x * UVar18.x + UVar17.y * UVar18.y),0x3f800000);
					if (0.999999 < fVar9) {
						return false;
					}
					fVar9 = (float)func_0x05699b20();
					if ((fVar9 + fVar9) * 57.29578 < 89.5) {
						return false;
					}
				}
				UVar17 = UnityEngine_Transform.get_rotation(a);
				pUVar6 = UnityEngine_Quaternion_TypeInfo.static_fields;
				fVar10 = (float)NEON_fminnm(ABS(UVar17.w * (pUVar6.identityQuaternion).w + UVar17.z * (pUVar6.identityQuaternion).z + UVar17.x * (pUVar6.identityQuaternion).x + UVar17.y * (pUVar6.identityQuaternion).y),0x3f800000);
				fVar9 = 0.0;
				if (fVar10 <= 0.999999) {
					fVar9 = (float)func_0x05699b20(fVar10);
					fVar9 = (fVar9 + fVar9) * 57.29578;
				}
				fVar9 = (float)FUN_05699b10(fVar9,0x42b40000);
				if (0.5 < ABS(fVar9)) {
					return false;
				}
				pUVar3 =  UnityEngine_Component.GetComponent<object>(a,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
				if (pUVar3 != null) {
					UnityEngine_Renderer.get_bounds(&UStack_68,pUVar3);
					fVar2 = UStack_68.m_Extents.z;
					fVar16 = UStack_68.m_Extents.y;
					fVar15 = UStack_68.m_Extents.x;
					fVar14 = UStack_68.m_Center.z;
					fVar10 = UStack_68.m_Center.y;
					fVar9 = UStack_68.m_Center.x;
					pUVar3 =  UnityEngine_Component.GetComponent<object>(b,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
					if (pUVar3 != null) {
						UnityEngine_Renderer.get_bounds(&UStack_68,pUVar3);
						iVar5 = 0;
						iVar7 = 0;
						fVar11 = fVar9 - fVar15;
						fVar12 = fVar10 - fVar16;
						fVar13 = fVar14 - fVar2;
						fVar9 = fVar9 + fVar15;
						fVar10 = fVar10 + fVar16;
						fVar14 = fVar14 + fVar2;
						while (((fVar15 = UStack_68.m_Center.x - UStack_68.m_Extents.x, fVar16 = fVar11, iVar7 == 0 || (fVar15 = UStack_68.m_Center.y - UStack_68.m_Extents.y, fVar16 = fVar12, iVar7 == 1)) || (fVar15 = UStack_68.m_Center.z - UStack_68.m_Extents.z, fVar16 = fVar13, iVar7 == 2))) {
							if (fVar15 < fVar16 + -0.002) {
								fVar15 = UStack_68.m_Center.x + UStack_68.m_Extents.x;
								fVar16 = fVar9;
								if (((iVar7 != 0) && (fVar15 = UStack_68.m_Center.y + UStack_68.m_Extents.y, fVar16 = fVar10, iVar7 != 1)) && (fVar15 = UStack_68.m_Center.z + UStack_68.m_Extents.z, fVar16 = fVar14, iVar7 != 2)) break;
								if (fVar16 + 0.002 < fVar15) {
									iVar8 = 0;
									bVar1 = true;
		LAB_02a5e038:
									iVar8 = iVar8 + 1;
									do {
										if (iVar5 + iVar8 != 1) {
											fVar15 = UStack_68.m_Center.x - UStack_68.m_Extents.x;
											fVar16 = fVar11;
											if (((iVar8 != 1) && (fVar15 = UStack_68.m_Center.y - UStack_68.m_Extents.y, fVar16 = fVar12, iVar8 != 2)) && (fVar15 = UStack_68.m_Center.z - UStack_68.m_Extents.z, fVar16 = fVar13, iVar8 != 3)) goto LAB_02a5e118;
											if (fVar15 <= fVar16 + 0.002) goto LAB_02a5e0cc;
											fVar15 = UStack_68.m_Center.x + UStack_68.m_Extents.x;
											fVar16 = fVar9;
											if (((iVar8 != 1) && (fVar15 = UStack_68.m_Center.y + UStack_68.m_Extents.y, fVar16 = fVar10, iVar8 != 2)) && (fVar15 = UStack_68.m_Center.z + UStack_68.m_Extents.z, fVar16 = fVar14, iVar8 != 3)) goto LAB_02a5e118;
											if (fVar16 + -0.002 <= fVar15) goto LAB_02a5e0cc;
										}
										iVar8 = iVar8 + 1;
										if (iVar8 == 4) {
											if (bVar1) {
												return true;
											}
											break;
										}
									} while( true );
								}
							}
		LAB_02a5e0e0:
							iVar7 = iVar7 + 1;
							iVar5 = iVar5 + -1;
							if (iVar7 == 3) {
								return false;
							}
						}
		LAB_02a5e118:
						func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
						this = func_0x02600c80();
						message = func_0x02600a20(&"Invalid Vector3 index!");
						System_IndexOutOfRangeException.ctor(this,message);
						uVar4 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
						FUN_02600b5c(this,uVar4);
					}
				}
			}
		}
		ThrowNullReferenceException();
		LAB_02a5e0cc:
		bVar1 = false;
		if (iVar8 == 3) goto LAB_02a5e0e0;
		goto LAB_02a5e038;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		long lVar4;
		undefined8 *puVar5;

		lVar4 = func_0x02600adc(string___TypeInfo,10);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar5 = (undefined8 *)(lVar4 + 0x20);
				*puVar5 = "CeilingLight";
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)puVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)puVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

