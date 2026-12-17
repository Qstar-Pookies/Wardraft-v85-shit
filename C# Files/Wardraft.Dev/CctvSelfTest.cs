// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class CctvSelfTest.FakeNet : IMapEventTransport // TypeDefIndex: 827
{
	// Fields
	[TupleElementNames(new[] { "code", "payload", "target" })]
	public readonly List<ValueTuple<MapEventCode, byte[], int>> sent; // 0x10
	public int offsetMs; // 0x18

	// Properties
	public bool Online { get; }
	public int LocalActor { get; }
	public int MasterActor { get; }
	public int ServerTimeMs { get; }

	// Methods

	public bool get_Online()
	{
		return true;
	}

	public int get_LocalActor()
	{
		return 1;
	}

	public int get_MasterActor()
	{
		return 1;
	}

	public int get_ServerTimeMs()
	{
		int iVar1;
		float fVar2;
		double dVar3;
		double dVar4;
		double dStack_18;

		fVar2 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar4 = (double)(fVar2 * 1000.0);
		dVar3 = (double)func_0x05699b50(dVar4,&dStack_18);
		if (0.0 <= fVar2 * 1000.0) {
			if (dVar3 != 0.5) {
				dStack_18 = (double)(long)(dVar4 + 0.5);
				goto LAB_028f9714;
			}
			dVar3 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_18 = (double)(long)(dVar4 + -0.5);
				goto LAB_028f9714;
			}
			dVar3 = -1.0;
		}
		if (((long)dStack_18 & 1U) != 0) {
			dStack_18 = dStack_18 + dVar3;
		}
		LAB_028f9714:
		iVar1 = -0x80000000;
		if (dStack_18 != INFINITY) {
			iVar1 = (int)dStack_18;
		}
		return this.offsetMs + iVar1;
	}

	public void Send(MapEventCode code, byte[] payload, int targetActor)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_ValueTuple_MapEventCode__byte____int__array *pSVar3;
		System_Collections_Generic_List_ValueTuple_MapEventCode__byte____int___o *__this_00;
		System_ValueTuple_ByteEnum__object__int__o SStack_98;
		System_ValueTuple_ByteEnum__object__int__o SStack_80;
		System_ValueTuple_ByteEnum__object__int__o SStack_60;

		__this_00 = this.sent;
		SStack_98.Item1 = 0;
		SStack_98._1_7_ = 0;
		SStack_98.Item2 = 0x0;
		SStack_98.Item3 = 0;
		SStack_98._20_4_ = 0;
		System_ValueTuple<ByteEnum,_object,_int>.ctor(&SStack_98,code,&payload.obj,targetActor, Method_System_ValueTuple<MapEventCode,_byte[],_int>__ctor__);
		pMVar2 = Method_System_Collections_Generic_List<ValueTuple<MapEventCode,_byte[],_int>>_Add__;
		if (__this_00 != null)
		{
			SStack_80.Item2 = SStack_98.Item2;
			SStack_80.Item1 = SStack_98.Item1;
			SStack_80._1_7_ = SStack_98._1_7_;
			SStack_80.Item3 = SStack_98.Item3;
			SStack_80._20_4_ = SStack_98._20_4_;
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1].Item3 = SStack_98.Item3;
					*(undefined4 *)&pSVar3[(int)uVar1].field_0x14 = SStack_98._20_4_;
					pSVar3[(int)uVar1].Item2 = SStack_98.Item2;
					pSVar3[(int)uVar1].Item1 = SStack_98.Item1;
					*(undefined7 *)&pSVar3[(int)uVar1].field_0x1 = SStack_98._1_7_;
					func_0x026009b8(&pSVar3[(int)uVar1].Item2,0);
				}
				else {
					SStack_60.Item2 = SStack_98.Item2;
					SStack_60.Item1 = SStack_98.Item1;
					SStack_60._1_7_ = SStack_98._1_7_;
					SStack_60.Item3 = SStack_98.Item3;
					SStack_60._20_4_ = SStack_98._20_4_;
					System_Collections_Generic_List<ValueTuple<ByteEnum,_object,_int>>.AddWithResize(__this_00,&SStack_60, *(MethodInfo_3475694 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ValueTuple_MapEventCode__byte____int___o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<MapEventCode,_byte[],_int>>_TypeInfo,method);
		System_Collections_Generic_List<ValueTuple<ByteEnum,_object,_int>>.ctor(__this_00,  Method_System_Collections_Generic_List<ValueTuple<MapEventCode,_byte[],_int>>__ctor__);
		this.sent = __this_00;
		func_0x026009b8(&this.sent,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class CctvSelfTest.<>c // TypeDefIndex: 828
{
	// Fields
	public static readonly CctvSelfTest.<>c <>9; // 0x0
	public static Func<MeshRenderer, bool> <>9__17_31; // 0x8
	public static Func<MeshRenderer, bool> <>9__17_32; // 0x10
	public static Func<CctvCamera, bool> <>9__17_0; // 0x18
	public static Func<CctvCamera, int> <>9__17_2; // 0x20
	public static Func<CctvCamera, bool> <>9__17_3; // 0x28
	public static Func<CctvCamera, bool> <>9__17_5; // 0x30
	public static Func<CctvCamera, bool> <>9__17_6; // 0x38
	public static Func<CctvCamera, bool> <>9__17_8; // 0x40
	public static Func<CctvCamera, string> <>9__17_11; // 0x48
	public static Func<CctvCamera, IEnumerable<Collider>> <>9__17_12; // 0x50
	public static Func<CctvCamera, bool> <>9__17_14; // 0x58
	public static Func<CctvCamera, bool> <>9__17_35; // 0x60
	public static Func<float, string> <>9__17_17; // 0x68
	public static Func<CctvMonitor, bool> <>9__17_18; // 0x70
	public static Func<CctvMonitor, bool> <>9__17_19; // 0x78
	public static Func<GameObject, bool> <>9__17_20; // 0x80
	public static Func<CctvMonitor, bool> <>9__17_21; // 0x88
	public static Func<GameObject, bool> <>9__17_22; // 0x90
	public static Func<GameObject, bool> <>9__17_23; // 0x98
	public static Func<CctvMonitor, bool> <>9__17_24; // 0xA0
	public static Func<CctvMonitor, int> <>9__17_25; // 0xA8
	public static Func<GameObject, bool> <>9__17_36; // 0xB0
	public static Func<GameObject, bool> <>9__17_28; // 0xB8
	public static Func<CctvMonitor, int> <>9__17_29; // 0xC0
	public static Func<CctvMonitor, bool> <>9__17_30; // 0xC8
	[TupleElementNames(new[] { "code", "payload", "target" })]
	public static Func<ValueTuple<MapEventCode, byte[], int>, bool> <>9__17_37; // 0xD0
	[TupleElementNames(new[] { "code", "payload", "target" })]
	public static Func<ValueTuple<MapEventCode, byte[], int>, bool> <>9__17_38; // 0xD8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_CctvSelfTest___c_o *this;
		Wardraft_Dev_CctvSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_CctvSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_CctvSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <RunAll>b__17_0(CctvCamera c)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		byte bVar3;
		System_Object_array *source;
		System_Func_MeshRenderer__bool__o **ppSVar4;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar5;
		undefined8 *puVar6;
		long *plVar7;
		undefined8 uVar8;
		System_String_o **ppSVar9;
		long lVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		System_Func_MeshRenderer__bool__o *pSVar14;
		Wardraft_Dev_CctvSelfTest___c_o *pWVar15;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(c,null);
		if (!bVar2) {
			return false;
		}
		source = UnityEngine_Component.GetComponentsInChildren<object>(c,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
		if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
		}
		pSVar14 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_31;
		if (pSVar14 == null) {
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
			}
			pWVar15 = Wardraft_Dev_CctvSelfTest_<>c.__9;
			pSVar14 =  func_0x02600c80(System_Func<MeshRenderer,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_31__, 0x0);
			ppSVar4 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_31;
			*ppSVar4 = pSVar14;
			func_0x026009b8(ppSVar4,pSVar14);
		}
		pSVar5 = System_Linq_Enumerable.Where<object>(source, pSVar14, Method_System_Linq_Enumerable_Where<MeshRenderer>__);
		if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
		}
		pSVar14 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_32;
		if (pSVar14 == null) {
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
			}
			pWVar15 = Wardraft_Dev_CctvSelfTest_<>c.__9;
			pSVar14 =  func_0x02600c80(System_Func<MeshRenderer,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_32__, 0x0);
			ppSVar4 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_32;
			*ppSVar4 = pSVar14;
			func_0x026009b8(ppSVar4,pSVar14);
		}
		pMVar1 = Method_System_Linq_Enumerable_All<MeshRenderer>__;
		if (*(long *)(Method_System_Linq_Enumerable_All<MeshRenderer>__ + 0x38) == 0) {
			func_0x02600a0c(&System_IDisposable_TypeInfo);
			func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
			if (*(long *)(pMVar1 + 0x38) == 0) {
				func_0x025e3510(pMVar1);
			}
		}
		if (pSVar5 == null) {
			ppSVar9 = &"source";
		}
		else {
			if (pSVar14 != null) {
				lVar10 = **(long **)(pMVar1 + 0x38);
				if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
					lVar10 = func_0x025e34b4(lVar10);
				}
				lVar11 = *(long *)pSVar5;
				uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					do {
						if (*(long *)(piVar13 + -2) == lVar10) {
							puVar6 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
							goto LAB_0314f090;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar6 = (undefined8 *)func_0x025e35b8(pSVar5,lVar10,0);
		LAB_0314f090:
				plVar7 = (long *)(*(code *)*puVar6)(pSVar5,puVar6[1]);
				do {
					lVar10 = *plVar7;
					uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar6 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
								goto LAB_0314f0f8;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0314f0f8:
					bVar3 = (*(code *)*puVar6)(plVar7,puVar6[1]);
					if ((bVar3 & 1) == 0) break;
					lVar10 = *(long *)(*(long *)(pMVar1 + 0x38) + 0x18);
					if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
						lVar10 = func_0x025e34b4(lVar10);
					}
					lVar11 = *plVar7;
					uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(long *)(piVar13 + -2) == lVar10) {
								puVar6 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
								goto LAB_0314f170;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar7,lVar10,0);
		LAB_0314f170:
					uVar8 = (*(code *)*puVar6)(plVar7,puVar6[1]);
					uVar12 = (*(code *)pSVar14.invoke_impl)(pSVar14.method_code,uVar8,pSVar14.method);
				} while ((uVar12 & 1) != 0);
				if (plVar7 != (long *)0x0) {
					lVar10 = *plVar7;
					uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
								puVar6 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
								goto LAB_0314f1f4;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_0314f1f4:
					(*(code *)*puVar6)(plVar7,puVar6[1]);
				}
				return (bool)((bVar3 ^ 1) & 1);
			}
			ppSVar9 = &"predicate";
		}
		uVar8 = func_0x02600a20(ppSVar9);
		uVar8 = FUN_04e41aec(uVar8,0);
		FUN_02600b5c(uVar8,pMVar1);
	}

	internal bool <RunAll>b__17_31(MeshRenderer r)
	{
		byte bVar1;
		System_String_o *pSVar2;

		if (r != null) {
			pSVar2 = UnityEngine_Object.get_name(r);
			bVar1 = FUN_049b05dc(pSVar2,"Cctv_LedGlow",0);
			return (bool)(~bVar1 & 1);
		}
		ThrowNullReferenceException(this);
	}

	internal bool <RunAll>b__17_32(MeshRenderer r)
	{
		bool bVar1;
		byte bVar2;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar3;

		if (r == null) {
			ThrowNullReferenceException(this);
		}
		x =  UnityEngine_Component.GetComponent<object>(r, Method_UnityEngine_Component_GetComponent<BoxCollider>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pIVar3 = UnityEngine_Component.GetComponent<object>(r,  Method_UnityEngine_Component_GetComponent<CctvHitPart>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = FUN_0546718c(pIVar3,0);
			return (bool)(~bVar2 & 1);
		}
		return false;
	}

	internal int <RunAll>b__17_2(CctvCamera c)
	{
		if (c != null) {
			return c.id;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_3(CctvCamera c)
	{
		bool bVar1;
		UnityEngine_Transform_o *x;
		UnityEngine_Object_o *pUVar2;

		if (c == null) {
		LAB_028f9dd8:
			ThrowNullReferenceException(this);
		}
		x = c.view;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = c.led;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				pUVar2 = c.broken;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					this = 0x0;
					if (c.broken != null) {
						bVar1 = UnityEngine_GameObject.get_activeSelf(c.broken);
						return !bVar1;
					}
					goto LAB_028f9dd8;
				}
			}
		}
		return false;
	}

	internal bool <RunAll>b__17_5(CctvCamera c)
	{
		if (c != null) {
			return 0.0 < c.panAmplitude;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_6(CctvCamera c)
	{
		if (c != null) {
			return c.panAmplitude <= 0.0;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_8(CctvCamera c)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Bounds_o UStack_38;

		if (c != null) {
			pUVar2 = UnityEngine_Component.get_transform(c);
			this = 0x0;
			if (pUVar2 != null) {
				pUVar2 = UnityEngine_Transform.Find(pUVar2,"Cctv_Pole");
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (!bVar1) {
					return false;
				}
				pUVar2 = UnityEngine_Component.get_transform(c);
				this = 0x0;
				if (pUVar2 != null) {
					pUVar2 = UnityEngine_Transform.Find(pUVar2,"Cctv_Pole");
					this = 0x0;
					if (pUVar2 != null) {
						__this_00 =  UnityEngine_Component.GetComponent<object>(pUVar2,  Method_UnityEngine_Component_GetComponent<Renderer>__);
						this = 0x0;
						if (__this_00 != null) {
							UnityEngine_Renderer.get_bounds(&UStack_38,__this_00);
							return 4.5 < UStack_38.m_Extents.y + UStack_38.m_Extents.y;
						}
					}
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	internal string <RunAll>b__17_11(CctvCamera c)
	{
		long lVar1;
		undefined8 uVar2;
		System_String_o *pSVar3;
		undefined8 uVar4;
		int iVar5;
		float fVar6;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;
		long lStack_48;

		pSVar3 = "F0";
		if (c == null) {
			ThrowNullReferenceException(this);
		}
		fVar6 = c.panAmplitude;
		uVar4 = FUN_04af30ac(0);
		if ((System_Number_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Number_TypeInfo);
		}
		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		uStack_58 = 0;
		uStack_60 = 0;
		uStack_68 = 0;
		uStack_70 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_a8 = 0;
		uStack_b0 = 0;
		uStack_98 = 0;
		uStack_a0 = 0;
		FUN_049cd154(&uStack_70,&uStack_b0,0x20,0);
		if (pSVar3 == null) {
			uVar2 = 0;
			iVar5 = 0;
		}
		else {
			uVar2 = FUN_049af0d0(pSVar3,0);
			iVar5 = pSVar3._stringLength;
		}
		if ((System_Number_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = FUN_04b556b0(fVar6,&uStack_70,uVar2,iVar5,uVar4);
		if (pSVar3 == null) {
			pSVar3 = FUN_049cd190(&uStack_70,0);
		}
		if (*(long *)(lVar1 + 0x28) == lStack_48) {
			return pSVar3;
		}
		FUN_05699c00();
	}

	internal IEnumerable<Collider> <RunAll>b__17_12(CctvCamera c)
	{
		MethodInfo *pMVar1;
		UnityEngine_GameObject_o *pUVar2;
		System_Type_o *pSVar3;
		long lVar4;
		System_Collections_Generic_IEnumerable_Collider__o *pSVar5;
		long lVar6;
		longlong *plVar7;
		System_RuntimeTypeHandle_o handle;
		undefined8 unaff_x30;

		pMVar1 = Method_UnityEngine_Component_GetComponentsInChildren<Collider>__;
		if (c == null) {
			ThrowNullReferenceException(this);
		}
		if (*(long *)(Method_UnityEngine_Component_GetComponentsInChildren<Collider>__ + 0x38) == 0) {
			func_0x025e3510(Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
		}
		pUVar2 = UnityEngine_Component.get_gameObject(c);
		if (pUVar2 != null) {
			lVar6 = **(long **)(pMVar1 + 0x38);
			plVar7 = *(longlong **)(lVar6 + 0x38);
			if (plVar7 == (longlong *)0x0) {
				func_0x02600a0c(&System_Type_TypeInfo);
				plVar7 = *(longlong **)(lVar6 + 0x38);
				if (plVar7 == (longlong *)0x0) {
					func_0x025e3510(lVar6);
					plVar7 = *(longlong **)(lVar6 + 0x38);
				}
			}
			handle.value = *plVar7;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = System_Type.GetTypeFromHandle(handle);
			lVar4 = FUN_054635b0(pUVar2,pSVar3,1,1,1,0,0,0,unaff_x30);
			lVar6 = *(long *)(*(long *)(lVar6 + 0x38) + 8);
			if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
				lVar6 = func_0x025e34b4(lVar6);
			}
			if (lVar4 == 0) {
				pSVar5 = 0x0;
			}
			else {
				pSVar5 = func_0x02600b70(lVar4,lVar6);
				if (pSVar5 == null) {
					ThrowInvalidCastException(lVar4,lVar6);
				}
			}
			return pSVar5;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_14(CctvCamera c)
	{
		byte bVar1;
		UnityEngine_Renderer_o *pUVar2;

		if (c != null) {
			pUVar2 = c.ledGlow;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar2 == null) {
				bVar1 = 1;
			}
			else {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = FUN_05467298(pUVar2);
				bVar1 = bVar1 ^ 1;
			}
			return (bool)(bVar1 & 1);
		}
		ThrowNullReferenceException(this);
	}

	internal bool <RunAll>b__17_35(CctvCamera c)
	{
		if (c != null) {
			return c.panAmplitude == 0.0;
		}
		ThrowNullReferenceException();
	}

	internal string <RunAll>b__17_17(float f)
	{
		System_String_o *pSVar1;
		float fStack_14;

		fStack_14 = f;
		pSVar1 = System_Single.ToString(f,&fStack_14,"F1");
		return pSVar1;
	}

	internal bool <RunAll>b__17_18(CctvMonitor m)
	{
		if (m != null) {
			return (bool)((byte)~(byte)((uint)m.cam >> 0x18) >> 7);
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_19(CctvMonitor m)
	{
		if (m != null) {
			return m.shownState == 0;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_20(GameObject g)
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

		if (g == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(g);
		if (pSVar4 == "Cctv_Housing") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Cctv_Housing" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Cctv_Housing"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Cctv_Housing"._firstChar;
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

	internal bool <RunAll>b__17_21(CctvMonitor m)
	{
		if (m != null) {
			return m.cam == 0;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_22(GameObject g)
	{
		bool bVar1;

		if (g != null) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(g);
			return (bool)(~bVar1 & 1);
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_23(GameObject g)
	{
		bool bVar1;
		UnityEngine_Collider_o *__this_00;

		if ((g != null) && (__this_00 =  UnityEngine_GameObject.GetComponent<object>(g, Method_UnityEngine_GameObject_GetComponent<Collider>__), this = 0x0, __this_00 != null)) {
			bVar1 = UnityEngine_Collider.get_enabled(__this_00);
			return (bool)(~bVar1 & 1);
		}
		ThrowNullReferenceException(this);
	}

	internal bool <RunAll>b__17_24(CctvMonitor m)
	{
		if (m != null) {
			return m.shownState == 1;
		}
		ThrowNullReferenceException();
	}

	internal int <RunAll>b__17_25(CctvMonitor m)
	{
		if (m != null) {
			return m.shownState;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_36(GameObject g)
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

		if (g == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(g);
		if (pSVar4 == "Cctv_Housing") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Cctv_Housing" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Cctv_Housing"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Cctv_Housing"._firstChar;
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

	internal bool <RunAll>b__17_28(GameObject g)
	{
		bool bVar1;
		undefined1 uVar2;
		Il2CppObject *pIVar3;

		if (g != null) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(g);
			if (!bVar1) {
				return false;
			}
			pIVar3 = UnityEngine_GameObject.GetComponent<object>(g, Method_UnityEngine_GameObject_GetComponent<Collider>__);
			this = 0x0;
			if (pIVar3 != null) {
				if (pcRam0000000005e1c5d8 == (code *)0x0) {
					pcRam0000000005e1c5d8 = (code *)func_0x026009d0(&UNK_01176f0d /* constant table: int[] {1953066581, 1735279993, 778399337, 1819045699} */);
				}
				uVar2 = (*pcRam0000000005e1c5d8)(pIVar3);
				return (bool)uVar2;
			}
		}
		ThrowNullReferenceException(this);
	}

	internal int <RunAll>b__17_29(CctvMonitor m)
	{
		if (m != null) {
			return m.shownState;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_30(CctvMonitor m)
	{
		if (m != null) {
			return m.shownState == 0;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__17_37(ValueTuple<MapEventCode, byte[], int> m)
	{
		return m.Item1 == 0xac;
	}

	internal bool <RunAll>b__17_38(ValueTuple<MapEventCode, byte[], int> m)
	{
		return m.Item1 == 0xac;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CctvSelfTest.<>c__DisplayClass17_0 // TypeDefIndex: 829
{
	// Fields
	public CctvMonitor[] mons; // 0x10
	public MapDefinition map; // 0x18
	public MapBuildingInfo[] infos; // 0x20
	public PlayableArea A; // 0x28
	public CctvSettings s; // 0x48
	public int[] per0; // 0x50
	public float secs; // 0x58
	public Vector3 below; // 0x5C
	public CctvCamera cam; // 0x68
	public CctvCamera c2; // 0x70
	public CctvCamera c3; // 0x78

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <RunAll>b__1(int i)
	{
		ushort uVar1;
		MethodInfo *pMVar2;
		byte bVar3;
		Il2CppObject *__this_00;
		System_Func_object__bool__o *__this_01;
		VirtualInvokeData *pVVar4;
		long *plVar5;
		undefined8 *puVar6;
		undefined8 uVar7;
		System_String_o **ppSVar8;
		Il2CppClass *pIVar9;
		Il2CppClass *pIVar10;
		long lVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		Wardraft_Maps_CctvMonitor_array *pWVar15;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_1_TypeInfo);
		System_Object.ctor(__this_00);
		*(int *)&__this_00[1].klass = i;
		pWVar15 = this.mons;
		__this_01 =  func_0x02600c80(System_Func<CctvMonitor,_bool>_TypeInfo);
		System_Func<object,_bool>.ctor(__this_01,__this_00, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_1_<RunAll>b__33__, 0x0);
		pMVar2 = Method_System_Linq_Enumerable_Any<CctvMonitor>__;
		if (*(long *)(Method_System_Linq_Enumerable_Any<CctvMonitor>__ + 0x38) == 0) {
			func_0x02600a0c(&System_IDisposable_TypeInfo);
			func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
			if (*(long *)(pMVar2 + 0x38) == 0) {
				func_0x025e3510(pMVar2);
			}
		}
		if (pWVar15 == null) {
			ppSVar8 = &"source";
		}
		else {
			if (__this_01 != null) {
				pIVar9 = **(undefined8 **)(pMVar2 + 0x38);
				if (((pIVar9._2).field_0x6d & 1) == 0) {
					pIVar9 = func_0x025e34b4(pIVar9);
				}
				pIVar10 = (pWVar15.obj).klass;
				uVar1._0_1_ = (pIVar10._2).rank;
				uVar1._1_1_ = (pIVar10._2).minimumAlignment;
				uVar13 = (ulong)uVar1;
				if (uVar13 != 0) {
					piVar14 = &((pIVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == pIVar9) {
							pVVar4 = pIVar10.vtable + *piVar14;
							goto LAB_031515c8;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				pVVar4 = (VirtualInvokeData *)func_0x025e35b8(pWVar15,pIVar9,0);
		LAB_031515c8:
				plVar5 = (long *)(*pVVar4.methodPtr)(pWVar15,pVVar4.method);
				do {
					lVar11 = *plVar5;
					uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar6 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_03151630;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_03151630:
					bVar3 = (*(code *)*puVar6)(plVar5,puVar6[1]);
					if ((bVar3 & 1) == 0) {
						bVar3 = 0;
						break;
					}
					lVar11 = *(long *)(*(long *)(pMVar2 + 0x38) + 0x18);
					if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
						lVar11 = func_0x025e34b4(lVar11);
					}
					lVar12 = *plVar5;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						do {
							if (*(long *)(piVar14 + -2) == lVar11) {
								puVar6 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_031516a8;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar5,lVar11,0);
		LAB_031516a8:
					uVar7 = (*(code *)*puVar6)(plVar5,puVar6[1]);
					uVar13 = (**(code **)(__this_01 + 0x18)) (*(undefined8 *)(__this_01 + 0x40),uVar7, *(undefined8 *)(__this_01 + 0x28));
				} while ((uVar13 & 1) == 0);
				if (plVar5 != (long *)0x0) {
					lVar11 = *plVar5;
					uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
								puVar6 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_03151738;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_03151738:
					(*(code *)*puVar6)(plVar5,puVar6[1]);
				}
				return (bool)(bVar3 & 1);
			}
			ppSVar8 = &"predicate";
		}
		uVar7 = func_0x02600a20(ppSVar8);
		uVar7 = FUN_04e41aec(uVar7,0);
		FUN_02600b5c(uVar7,pMVar2);
	}

	internal string <RunAll>b__4(CctvCamera c)
	{
		System_String_o *pSVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_String_o *str2;
		UnityEngine_Vector3_o UVar2;
		float fStack_40;
		float fStack_3c;
		float fStack_38;

		if (c != null) {
			pSVar1 = Wardraft_Maps_CctvCamera.get_Label(c);
			if (this.map != null) {
				__this_00 = UnityEngine_Component.get_transform(this.map);
				__this_01 = UnityEngine_Component.get_transform(c);
				if ((__this_01 != null) && (UVar2 = UnityEngine_Transform.get_position(__this_01), __this_00 != null)) {
					UVar2 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar2);
					fStack_38 = UVar2.z;
					fStack_3c = UVar2.y;
					fStack_40 = UVar2.x;
					str2 = func_0x029028d4(&fStack_40,"F1",0,0);
					pSVar1 = System_String.Concat(pSVar1," @",str2);
					return pSVar1;
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal float <RunAll>g__CornerDist|7(CctvCamera c)
	{
		uint uVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		long lVar2;
		long lVar3;
		int iVar4;
		float fVar5;
		ulong uVar6;
		ulong uVar7;
		Wardraft_Maps_MapBuildingInfo_array *pWVar8;
		uint uVar9;
		Wardraft_Maps_MapBuildingInfo_o *pWVar10;
		ulong uVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;

		if ((((this.map != null) && (__this_00 = UnityEngine_Component.get_transform(this.map), c != null)) && (__this_01 = UnityEngine_Component.get_transform(c), __this_01 != null)) && (UVar14 = UnityEngine_Transform.get_position(__this_01), __this_00 != null)) {
			UVar14 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar14);
			pWVar8 = this.infos;
			if (pWVar8 != null) {
				uVar1 = (uint)pWVar8.Length;
				if ((int)uVar1 < 1) {
					fVar5 = 99.0;
				}
				else {
					uVar9 = 0;
					fVar5 = 99.0;
					do {
						if (uVar1 <= uVar9) {
		LAB_028fa76c:
							ThrowIndexOutOfRangeException();
						}
						pWVar10 = pWVar8[(int)uVar9];
						lVar2 = func_0x02600adc(float___TypeInfo,2);
						if ((pWVar10 == null) || (lVar2 == 0)) goto LAB_028fa770;
						iVar4 = (int)*(ulong *)(lVar2 + 0x18);
						if ((iVar4 == 0) || (*(float *)(lVar2 + 0x20) = (pWVar10.min).x, iVar4 == 1)) goto LAB_028fa76c;
						*(float *)(lVar2 + 0x24) = (pWVar10.max).x;
						if (0 < iVar4) {
							uVar11 = 0;
							uVar6 = *(ulong *)(lVar2 + 0x18) & 0xffffffff;
							do {
								if (uVar6 <= uVar11) goto LAB_028fa76c;
								fVar12 = *(float *)(lVar2 + uVar11 * 4 + 0x20);
								lVar3 = func_0x02600adc(float___TypeInfo,2);
								if (lVar3 == 0) goto LAB_028fa770;
								iVar4 = (int)*(ulong *)(lVar3 + 0x18);
								if ((iVar4 == 0) || (*(float *)(lVar3 + 0x20) = (pWVar10.min).y, iVar4 == 1)) goto LAB_028fa76c;
								*(float *)(lVar3 + 0x24) = (pWVar10.max).y;
								if (0 < iVar4) {
									fVar12 = UVar14.x - fVar12;
									uVar6 = 0;
									uVar7 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
									do {
										if (uVar7 <= uVar6) goto LAB_028fa76c;
										fVar13 = *(float *)(lVar3 + 0x20 + uVar6 * 4);
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar13 = UVar14.z - fVar13;
										uVar7 = (ulong)*(uint *)(lVar3 + 0x18);
										fVar13 = SQRT(fVar12 * fVar12 + fVar13 * fVar13);
										uVar6 = uVar6 + 1;
										if (fVar13 <= fVar5) {
											fVar5 = fVar13;
										}
									} while ((long)uVar6 < (long)(int)*(uint *)(lVar3 + 0x18));
								}
								uVar6 = (ulong)*(uint *)(lVar2 + 0x18);
								uVar11 = uVar11 + 1;
							} while ((long)uVar11 < (long)(int)*(uint *)(lVar2 + 0x18));
						}
						uVar9 = uVar9 + 1;
						uVar1 = (uint)pWVar8.Length;
					} while ((int)uVar9 < (int)uVar1);
				}
				return fVar5;
			}
		}
		LAB_028fa770:
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__9(CctvCamera c)
	{
		float fVar1;

		fVar1 = Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0.<RunAll>g__CornerDist_7(this,c,method);
		return fVar1 < 1.0;
	}

	internal string <RunAll>b__10(CctvCamera c)
	{
		System_String_o *pSVar1;
		float fStack_24;

		fStack_24 = Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0.<RunAll>g__CornerDist_7(this,c,method);
		pSVar1 = System_Single.ToString(fStack_24,&fStack_24,"F2");
		return pSVar1;
	}

	internal float <RunAll>b__13(Collider col)
	{
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Bounds_o UStack_38;
		float fVar1;
		float fVar2;

		if (col != null) {
			UnityEngine_Collider.get_bounds(&UStack_38,col);
			p.x = UStack_38.m_Center.x - UStack_38.m_Extents.x;
			p.z = UStack_38.m_Center.z - UStack_38.m_Extents.z;
			p.y = UStack_38.m_Center.y - UStack_38.m_Extents.y;
			fVar1 = Wardraft_Maps_PlayableArea.DistanceToWall(&this.A,p);
			UnityEngine_Collider.get_bounds(&UStack_38,col);
			p_00.x = UStack_38.m_Center.x + UStack_38.m_Extents.x;
			p_00.z = UStack_38.m_Center.z + UStack_38.m_Extents.z;
			p_00.y = UStack_38.m_Center.y + UStack_38.m_Extents.y;
			fVar2 = Wardraft_Maps_PlayableArea.DistanceToWall(&this.A,p_00);
			if (fVar2 <= fVar1) {
				fVar1 = fVar2;
			}
			return fVar1;
		}
		ThrowNullReferenceException();
	}

	internal float <RunAll>b__15(int v, int i)
	{
		System_Int32_array *pSVar1;

		pSVar1 = this.per0;
		if ((uint)i < (uint)pSVar1.Length) {
			return (float)(v - pSVar1[i]) / this.secs;
		}
		ThrowIndexOutOfRangeException();
	}

	internal bool <RunAll>b__16(float f)
	{
		float fVar1;

		if (this.s != null) {
			fVar1 = this.s.fps;
			return fVar1 * 0.6 < f && f <= fVar1 * 1.15;
		}
		ThrowNullReferenceException();
	}

	internal float <RunAll>b__26(SpawnPoint p)
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;

		if ((p != null) && (__this_00 = UnityEngine_Component.get_transform(p), __this_00 != null)) {
			UVar4 = UnityEngine_Transform.get_position(__this_00);
			fVar1 = UVar4.x - (this.below).x;
			fVar2 = UVar4.y - (this.below).y;
			fVar3 = UVar4.z - (this.below).z;
			return fVar1 * fVar1 + fVar2 * fVar2 + fVar3 * fVar3;
		}
		ThrowNullReferenceException();
	}

	internal bool <RunAll>b__27(CctvCamera c)
	{
		bool bVar1;
		byte bVar2;
		Wardraft_Maps_CctvCamera_o *pWVar3;

		pWVar3 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(c,pWVar3);
		if (bVar1) {
			pWVar3 = this.c2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(c,pWVar3);
			if (bVar1) {
				pWVar3 = this.c3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(c,pWVar3);
				return (bool)(~bVar2 & 1);
			}
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CctvSelfTest.<>c__DisplayClass17_1 // TypeDefIndex: 830
{
	// Fields
	public int i; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <RunAll>b__33(CctvMonitor m)
	{
		if (m != null) {
			return m.cam == this.i;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CctvSelfTest.<>c__DisplayClass17_2 // TypeDefIndex: 831
{
	// Fields
	public Vector3 p; // 0x10
	public CctvSelfTest.<>c__DisplayClass17_0 CS$<>8__locals1; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <RunAll>b__34(CctvCamera c)
	{
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Maps_CctvSettings_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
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
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		float fStack_94;
		float fStack_88;
		float fVar7;

		fVar15 = (this.p).x;
		fVar13 = (this.p).y;
		fVar11 = (this.p).z;
		pWVar3 = this.CS___8__locals1.s;
		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((c != null) && (c.view != null)) {
			UVar18 = UnityEngine_Transform.get_position(c.view);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pWVar3 != null) {
				fVar15 = fVar15 - UVar18.x;
				fVar13 = fVar13 - UVar18.y;
				fVar11 = fVar11 - UVar18.z;
				fVar16 = SQRT(fVar11 * fVar11 + fVar15 * fVar15 + fVar13 * fVar13);
				if ((0.5 <= fVar16) && (fVar16 <= pWVar3.farClip)) {
					fVar4 = (float)func_0x05699b60(pWVar3.fieldOfView * 0.5 * 0.017453292);
					fVar4 = (float)func_0x05699be0((fVar4 * (float)pWVar3.width) / (float)pWVar3.height);
					if (c.view == null) goto LAB_028f933c;
					UVar19 = UnityEngine_Transform.get_forward(c.view);
					fStack_88 = UVar19.z;
					fVar7 = UVar19.y;
					fVar17 = UVar19.x;
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar14 = (pUVar2.upVector).x;
					fVar12 = (pUVar2.upVector).y;
					fVar10 = (pUVar2.upVector).z;
					fVar5 = fVar10 * fVar10 + fVar14 * fVar14 + fVar12 * fVar12;
					fStack_94 = fVar7;
					if (UnityEngine_Mathf.Epsilon <= fVar5) {
						fVar8 = fStack_88 * fVar10 + fVar17 * fVar14 + fVar7 * fVar12;
						fVar17 = fVar17 - (fVar14 * fVar8) / fVar5;
						fStack_88 = fStack_88 - (fVar10 * fVar8) / fVar5;
						fStack_94 = fVar7 - (fVar12 * fVar8) / fVar5;
					}
					if (cRam0000000005e09137 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09137 = '\x01';
						bVar1 = cRam0000000005e09131 == '\0';
					}
					else {
						bVar1 = false;
					}
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar10 = (pUVar2.upVector).x;
					fVar14 = (pUVar2.upVector).y;
					fVar12 = (pUVar2.upVector).z;
					if (bVar1) {
						func_0x02600a0c(&UnityEngine_Mathf_TypeInfo);
						cRam0000000005e09131 = '\x01';
					}
					fVar6 = fVar12 * fVar12 + fVar10 * fVar10 + fVar14 * fVar14;
					fVar9 = fVar11;
					fVar5 = fVar15;
					fVar8 = fVar13;
					if (UnityEngine_Mathf.Epsilon <= fVar6) {
						fVar9 = fVar11 * fVar12 + fVar15 * fVar10 + fVar13 * fVar14;
						fVar5 = fVar15 - (fVar10 * fVar9) / fVar6;
						fVar8 = fVar13 - (fVar14 * fVar9) / fVar6;
						fVar9 = fVar11 - (fVar12 * fVar9) / fVar6;
					}
					fVar17 = (float)func_0x0290275c(fVar17,fStack_94,fStack_88,fVar5,fVar8,fVar9,0);
					if (ABS(fVar17) <= fVar4 * 57.29578 + c.panAmplitude) {
						fVar4 = fVar7;
						if (1.0 < fVar7) {
							fVar4 = 1.0;
						}
						if (fVar7 < -1.0) {
							fVar4 = -1.0;
						}
						fVar17 = (float)func_0x05699bc0(fVar4);
						fVar13 = fVar13 / fVar16;
						fVar4 = fVar13;
						if (1.0 < fVar13) {
							fVar4 = 1.0;
						}
						if (fVar13 < -1.0) {
							fVar4 = -1.0;
						}
						fVar4 = (float)func_0x05699bc0(fVar4);
						if (ABS(fVar4 * 57.29578 - fVar17 * 57.29578) <= pWVar3.fieldOfView * 0.5) {
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar19.y = UVar18.y + fVar13 * 0.35;
							UVar19.x = UVar18.x + (fVar15 / fVar16) * 0.35;
							UVar19.z = UVar18.z + (fVar11 / fVar16) * 0.35;
							UVar18.y = fVar13;
							UVar18.x = fVar15 / fVar16;
							UVar18.z = fVar11 / fVar16;
							bVar1 = UnityEngine_Physics.Raycast(UVar19,UVar18,fVar16 + -0.4,1,1);
							return !bVar1;
						}
					}
				}
				return false;
			}
		}
		LAB_028f933c:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CctvSelfTest.<RunAll>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 832
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CctvSelfTest <>4__this; // 0x20
	private CctvSelfTest.<>c__DisplayClass17_0 <>8__1; // 0x28
	private MapBreakables <mb>5__2; // 0x30
	private CctvFeeds <feeds>5__3; // 0x38
	private Player <loco>5__4; // 0x40
	private MapBoundsGuard <guard>5__5; // 0x48
	private CctvCamera[] <cams>5__6; // 0x50
	private List<CctvCamera> <poles>5__7; // 0x58
	private int <r0>5__8; // 0x60
	private MapRoom <room>5__9; // 0x68
	private Vector3 <inRoom>5__10; // 0x70
	private int <f0>5__11; // 0x7C
	private float <t0>5__12; // 0x80
	private GameObject <bt>5__13; // 0x88
	private int <rendersCam0>5__14; // 0x90
	private int <sparks0>5__15; // 0x94
	private int <brokeAt>5__16; // 0x98
	private List<CctvMonitor> <camMons>5__17; // 0xA0
	private float <py0>5__18; // 0xA8
	private CctvCamera <c4>5__19; // 0xB0
	private Vector3 <hidden>5__20; // 0xB8
	private int <sparksMid>5__21; // 0xC4
	private float <tRep>5__22; // 0xC8
	private int <sparkBursts>5__23; // 0xCC
	private bool <blinked>5__24; // 0xD0
	private bool <glowed>5__25; // 0xD1
	private float <tb>5__26; // 0xD4
	private IMapEventTransport <keepT>5__27; // 0xD8
	private CctvSelfTest.FakeNet <fake>5__28; // 0xE0
	private CctvCamera <pc>5__29; // 0xE8
	private float <y0>5__30; // 0xF0
	private float <v0>5__31; // 0xF4
	private IMapEventTransport <keep>5__32; // 0xF8
	private float <want>5__33; // 0x100
	private float <got>5__34; // 0x104
	private int <i>5__35; // 0x108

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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Maps_MapEvents_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Maps_IMapEventTransport_o *pWVar5;

		if ((this.__1__state != 0x16) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		pWVar5 = this._keepT_5__27;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		Wardraft_Maps_MapEvents.Transport = pWVar5;
		pWVar4 = Wardraft_Maps_MapEvents_TypeInfo.static_fields;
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

	private bool MoveNext()
	{
		System_String_o **ppSVar1;
		int iVar2;
		int iVar3;
		System_Nullable_bool__o SVar4;
		Il2CppType *handle;
		Wardraft_Dev_CctvSelfTest__RunAll_d__17_o *pWVar5;
		bool bVar6;
		bool bVar7;
		byte bVar8;
		uint uVar9;
		UnityEngine_LayerMask_o mask;
		int iVar10;
		int iVar11;
		Wardraft_Dev_CctvSelfTest_c *pWVar12;
		System_Text_StringBuilder_o *pSVar13;
		System_Text_StringBuilder_o **ppSVar14;
		System_Collections_IEnumerator_o *pSVar15;
		System_Func_CctvCamera__bool__o **ppSVar16;
		Wardraft_Maps_CctvFeeds_o *pWVar17;
		UnityEngine_GameObject_o *pUVar18;
		System_Func_GameObject__bool__o **ppSVar19;
		UnityEngine_Renderer_o *pUVar20;
		System_Func_CctvMonitor__bool__o **ppSVar21;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar22;
		Wardraft_Maps_MapDefinition_o *pWVar23;
		Wardraft_Maps_MapBoundsGuard_o *pWVar24;
		System_Func_object__bool__o *pSVar25;
		Wardraft_Combat_CombatNetwork_o *pWVar26;
		System_Func_CctvMonitor__int__o **ppSVar27;
		UnityEngine_Object_o *x;
		System_Type_o *__this_00;
		System_Reflection_MethodInfo_o *__this_01;
		System_Func_T__TResult__o *pSVar28;
		System_Linq_IOrderedEnumerable_TSource__o *source;
		UnityEngine_Component_o *__this_02;
		System_Func_float__bool__o *__this_03;
		System_Func_float__string__o **ppSVar29;
		System_Collections_Generic_IEnumerable_string__o *pSVar30;
		Wardraft_Weapons_Bullet_o *__this_04;
		System_Collections_Generic_IEnumerable_T__o *pSVar31;
		System_Func_ValueTuple_MapEventCode__byte____int___bool__o **ppSVar32;
		Il2CppObject *pIVar33;
		Il2CppObject *pIVar34;
		System_String_o *pSVar35;
		System_Collections_Generic_List_Vector3__o *__this_05;
		Wardraft_Combat_SpawnPoint_o *x_00;
		UnityEngine_Transform_o *pUVar36;
		UnityEngine_ParticleSystem_o *pUVar37;
		Wardraft_Dev_CctvSelfTest_FakeNet_o *pWVar38;
		System_Object_array *pSVar39;
		long lVar40;
		System_Byte_array *pSVar41;
		System_Func_int__bool__o *__this_06;
		System_Func_CctvCamera__int__o **ppSVar42;
		System_Func_object__object__o *pSVar43;
		System_Collections_Generic_List_TSource__o *source_00;
		Wardraft_Maps_MapBuildingInfo_array *pWVar44;
		System_Func_CctvCamera__string__o **ppSVar45;
		System_Func_CctvCamera__IEnumerable_Collider___o **ppSVar46;
		UnityEngine_Material_o *__this_07;
		Il2CppObject *pIVar47;
		undefined8 uVar48;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Maps_CctvCamera_o *pWVar49;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		Il2CppObject *in_x3;
		MethodInfo *pMVar50;
		System_Byte_array *method_02;
		char cVar51;
		ulong uVar52;
		Wardraft_Dev_CctvSelfTest___c__DisplayClass17_0_o *pWVar53;
		Wardraft_Maps_MapRoom_array *pWVar54;
		Wardraft_Maps_MapRoom_o *pWVar55;
		System_Collections_Generic_List_CctvCamera__o *pSVar56;
		Wardraft_Maps_CctvFeeds_StaticFields *pWVar57;
		UnityEngine_Vector3_StaticFields *pUVar58;
		ulonglong uVar59;
		Wardraft_Dev_CctvSelfTest_o *__this_08;
		System_Int32_array *pSVar60;
		Wardraft_Maps_CctvSettings_o *pWVar61;
		System_Int32_array **ppSVar62;
		Wardraft_Maps_CctvMonitor_o *x_01;
		Wardraft_Combat_CombatNetwork_o *pWVar63;
		Wardraft_Maps_CctvCamera_o **ppWVar64;
		System_Collections_Generic_List_SpawnPoint__o *source_01;
		Wardraft_Maps_CctvCamera_array *pWVar65;
		Wardraft_Dev_CctvSelfTest_o *pWVar66;
		Wardraft_Maps_MapDefinition_o **ppWVar67;
		UnityEngine_GameObject_array *pUVar68;
		System_Collections_Generic_List_CctvMonitor__o **ppSVar69;
		System_Collections_Generic_List_ValueTuple_MapEventCode__byte____int___o *pSVar70;
		UnityEngine_Object_o *pUVar71;
		GorillaLocomotion_Player_o *pGVar72;
		Wardraft_Maps_CctvSettings_o **ppWVar73;
		System_Collections_Generic_List_CctvCamera__o **ppSVar74;
		System_Func_CctvCamera__bool__o *pSVar75;
		System_Func_GameObject__bool__o *pSVar76;
		UnityEngine_Transform_o *y;
		Wardraft_Maps_CctvMonitor_array *pWVar77;
		ulong uVar78;
		System_Func_CctvMonitor__bool__o *pSVar79;
		System_Func_ValueTuple_MapEventCode__byte____int___bool__o *pSVar80;
		System_Func_CctvCamera__IEnumerable_Collider___o *__this_09;
		Wardraft_Dev_CctvSelfTest___c_o *pWVar81;
		Wardraft_Maps_MapBreakables_o *pWVar82;
		Wardraft_Dev_CctvSelfTest_o *__this_10;
		uint uVar83;
		System_Collections_Generic_List_CctvMonitor__o *pSVar84;
		System_Func_CctvCamera__int__o *__this_11;
		void **ppvVar85;
		System_Func_CctvMonitor__int__o *pSVar86;
		System_String_o *pSVar87;
		System_Func_CctvCamera__string__o *__this_12;
		void **ppvVar88;
		System_Func_float__string__o *pSVar89;
		undefined4 uVar90;
		float fVar91;
		undefined4 uVar93;
		double dVar92;
		float fVar94;
		undefined8 in_d1;
		undefined4 uVar95;
		undefined8 in_d2;
		undefined4 uVar96;
		undefined8 uVar97;
		float fVar98;
		float fVar99;
		double dVar100;
		float fVar101;
		float fVar102;
		float fVar103;
		float fVar104;
		float fVar105;
		float fVar106;
		UnityEngine_Vector3_o UVar107;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o forward_00;
		UnityEngine_Vector3_o initialVelocity;
		UnityEngine_Vector3_o UVar108;
		UnityEngine_Vector3_o origin;
		UnityEngine_Quaternion_o UVar109;
		UnityEngine_Color_o UVar110;
		undefined1 auVar111 [16];
		long lStack_120;
		undefined1 uStack_110;
		bool bStack_10f;
		undefined2 uStack_10e;
		float fStack_10c;
		float fStack_108;
		float fStack_104;
		undefined8 uStack_100;
		float fStack_f4;
		float fStack_f0;
		float fStack_ec;
		float fStack_e8;
		float fStack_e4;
		long lStack_e0;
		Wardraft_Dev_CctvSelfTest__RunAll_d__17_o **ppWStack_d8;
		Wardraft_Weapons_ShotContext_o WStack_d0;
		Wardraft_Dev_CctvSelfTest__RunAll_d__17_o *pWStack_a8;

		uVar96 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar95 = (undefined4)((ulong)in_d1 >> 0x20);
		pWStack_a8 = this;
		ppWStack_d8 = &pWStack_a8;
		WStack_d0.canDamage = false;
		WStack_d0._33_7_ = 0;
		WStack_d0.gun = 0x0;
		WStack_d0.data = 0x0;
		WStack_d0.origin.y = 0.0;
		WStack_d0.origin.z = 0.0;
		WStack_d0.sequence = 0;
		WStack_d0._18_2_ = 0;
		WStack_d0.origin.x = 0.0;
		lStack_e0 = 0;
		if (0x16 < (uint)pWStack_a8.__1__state) goto LAB_028ff730;
		__this_08 = pWStack_a8.__4__this;
		switch(pWStack_a8.__1__state) {
		case 0:
			pWStack_a8.__1__state = -1;
			pWVar53 =  func_0x02600c80(Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0_TypeInfo);
			System_Object.ctor(pWVar53);
			pWStack_a8.__8__1 = pWVar53;
			func_0x026009b8(&pWStack_a8.__8__1,pWVar53);
			if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Dev_CctvSelfTest_TypeInfo;
			Wardraft_Dev_CctvSelfTest._Running_k__BackingField = true;
			if ((pWVar12._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar12 = Wardraft_Dev_CctvSelfTest_TypeInfo;
			}
			pWVar12.static_fields._Failures_k__BackingField = 0;
			pSVar13 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar13,"[CctvSelfTest]\n");
			ppSVar14 = &__this_08.log;
			*ppSVar14 = pSVar13;
			func_0x026009b8(ppSVar14,pSVar13);
			pSVar13 = *ppSVar14;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = Wardraft_Dev_WinterMapSelfTest.EnsureWinter(pSVar13);
			pWStack_a8.__2__current = pSVar15;
			func_0x026009b8();
			bVar7 = true;
			pWStack_a8.__1__state = 1;
			goto LAB_029003d0;
		case 1:
			pWStack_a8.__1__state = -1;
			pWVar53 = pWStack_a8.__8__1;
			ppWVar67 = &pWVar53.map;
			*ppWVar67 = Wardraft_Maps_MapState._Current_k__BackingField;
			func_0x026009b8(ppWVar67);
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWStack_a8._mb_5__2 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
			func_0x026009b8();
			pWVar23 = pWStack_a8.__8__1.map;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pWVar23,null);
			pWVar5 = pWStack_a8;
			if (bVar7) {
				pWVar23 = pWStack_a8.__8__1.map;
				pWVar17 =  UnityEngine_Component.GetComponent<object>(pWVar23,  Method_UnityEngine_Component_GetComponent<CctvFeeds>__);
			}
			else {
				pWVar17 = 0x0;
			}
			pWVar5._feeds_5__3 = pWVar17;
			func_0x026009b8(&pWVar5._feeds_5__3);
			pWVar23 = pWStack_a8.__8__1.map;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Equality(pWVar23,null);
			if (!bVar7) {
				pWVar82 = pWStack_a8._mb_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Equality(pWVar82,null);
				if (!bVar7) {
					pWVar17 = pWStack_a8._feeds_5__3;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Equality(pWVar17,null);
					if (!bVar7) {
						pWStack_a8._loco_5__4 = GorillaLocomotion_Player._instance;
						func_0x026009b8();
						pWVar23 = pWStack_a8.__8__1.map;
						pWVar24 =  UnityEngine_Component.GetComponent<object>(pWVar23,  Method_UnityEngine_Component_GetComponent<MapBoundsGuard>__);
						pWStack_a8._guard_5__5 = pWVar24;
						func_0x026009b8();
						pWVar53 = pWStack_a8.__8__1;
						pWVar61 = Wardraft_Maps_CctvSettings.get_Active();
						ppWVar73 = &pWVar53.s;
						*ppWVar73 = pWVar61;
						func_0x026009b8(ppWVar73);
						pWVar53 = pWStack_a8.__8__1;
						pWVar23 = pWVar53.map;
						fVar101 = (pWVar23.area).tolerance;
						uVar48 = *(undefined8 *)&(pWVar23.area).size.y;
						uVar97 = *(undefined8 *)&(pWVar23.area).center.z;
						fVar102 = (pWVar23.area).center.x;
						fVar103 = (pWVar23.area).center.y;
						(pWVar53.A).ceiling = (pWVar23.area).ceiling;
						(pWVar53.A).tolerance = fVar101;
						*(undefined8 *)&(pWVar53.A).size.y = uVar48;
						*(undefined8 *)&(pWVar53.A).center.z = uVar97;
						(pWVar53.A).center.x = fVar102;
						(pWVar53.A).center.y = fVar103;
						pWStack_a8._cams_5__6 = pWStack_a8._mb_5__2.cameras;
						func_0x026009b8();
						pWVar65 = pWStack_a8._cams_5__6;
						if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
						}
						pSVar75 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_0;
						if (pSVar75 == null) {
							if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
							}
							pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
							pSVar75 =  func_0x02600c80(System_Func<CctvCamera,_bool>_TypeInfo);
							System_Func<object,_bool>.ctor(pSVar75,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_0__, 0x0);
							ppSVar16 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_0;
							*ppSVar16 = pSVar75;
							func_0x026009b8(ppSVar16,pSVar75);
						}
						bVar7 = System_Linq_Enumerable.All<object>(pWVar65, pSVar75, Method_System_Linq_Enumerable_All<CctvCamera>__);
						pWStack_a8.__8__1.mons = pWStack_a8._feeds_5__3.monitors;
						func_0x026009b8();
						uVar48 = FUN_04e41da8(0,4,0);
						pWVar53 = pWStack_a8.__8__1;
						__this_06 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
						System_Func<int,_bool>.ctor(__this_06,pWVar53, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0_<RunAll>b__1__,null);
						bVar8 = FUN_0314ecb0(uVar48,__this_06,Method_System_Linq_Enumerable_All<int>__);
						pWVar65 = pWStack_a8._cams_5__6;
						if ((int)pWVar65.Length == 4) {
							if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
							}
							__this_11 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_2;
							if (__this_11 == null) {
								if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
								}
								pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
								__this_11 =  func_0x02600c80(System_Func<CctvCamera,_int>_TypeInfo);
								System_Func<object,_int>.ctor(__this_11,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_2__, 0x0);
								ppSVar42 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_2;
								*ppSVar42 = __this_11;
								func_0x026009b8(ppSVar42,__this_11);
							}
							uVar48 = FUN_03177aec(pWVar65,__this_11, Method_System_Linq_Enumerable_Select<CctvCamera,_int>__);
							uVar48 = FUN_03169260(uVar48,Method_System_Linq_Enumerable_Distinct<int>__);
							iVar10 = FUN_03164c70(uVar48,Method_System_Linq_Enumerable_Count<int>__);
							bVar6 = iVar10 == 4;
						}
						else {
							bVar6 = false;
						}
						if ((bVar8 & bVar7 & bVar6) == 0) {
							bVar6 = false;
						}
						else {
							pWVar65 = pWStack_a8._cams_5__6;
							if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
							}
							pSVar75 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_3;
							if (pSVar75 == null) {
								if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
								}
								pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
								pSVar75 =  func_0x02600c80(System_Func<CctvCamera,_bool>_TypeInfo);
								System_Func<object,_bool>.ctor(pSVar75,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_3__, 0x0);
								ppSVar16 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_3;
								*ppSVar16 = pSVar75;
								func_0x026009b8(ppSVar16,pSVar75);
							}
							bVar6 = System_Linq_Enumerable.All<object>(pWVar65, pSVar75, Method_System_Linq_Enumerable_All<CctvCamera>__);
						}
						pSVar39 = func_0x02600adc(object___TypeInfo,5);
						uVar59 = pWStack_a8._cams_5__6.Length;
						uStack_110 = SUB81(uVar59,0);
						bStack_10f = SUB81(uVar59 >> 8,0);
						uStack_10e = (undefined2)(uVar59 >> 0x10);
						pIVar33 = func_0x02600b74(int_TypeInfo,&uStack_110);
						pSVar39[0] = pIVar33;
						func_0x026009b8(pSVar39.m_Items,pIVar33);
						pWVar65 = pWStack_a8._cams_5__6;
						pWVar53 = pWStack_a8.__8__1;
						pSVar43 =  func_0x02600c80(System_Func<CctvCamera,_string>_TypeInfo);
						pMVar50 = 0x0;
						System_Func<object,_object>.ctor(pSVar43,pWVar53, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0_<RunAll>b__4__,null);
						pSVar30 =  System_Linq_Enumerable.Select<object,_object>(pWVar65, pSVar43,  Method_System_Linq_Enumerable_Select<CctvCamera,_string>__);
						pSVar35 = System_String.Join(", ",pSVar30);
						pSVar39[1] = pSVar35;
						func_0x026009b8(pSVar39.m_Items + 1,pSVar35);
						fStack_e8 = (float)CONCAT31(fStack_e8._1_3_,bVar7);
						pIVar33 = func_0x02600b74(bool_TypeInfo,&fStack_e8);
						pSVar39[2] = pIVar33;
						func_0x026009b8(pSVar39.m_Items + 2,pIVar33);
						pWVar77 = pWStack_a8.__8__1.mons;
						fStack_e4 = (float)pWVar77.Length;
						pIVar33 = func_0x02600b74(int_TypeInfo,&fStack_e4);
						pSVar39[3] = pIVar33;
						func_0x026009b8(pSVar39.m_Items + 3,pIVar33);
						fStack_ec = (float)(CONCAT31(fStack_ec._1_3_,bVar8) & 0xffffff01);
						pIVar33 = func_0x02600b74(bool_TypeInfo,&fStack_ec);
						pSVar39[4] = pIVar33;
						func_0x026009b8(pSVar39.m_Items + 4,pIVar33);
						pSVar35 = System_String.Format("A. {0} cameras ({1}), every part incl. the broken model its own box collider ({2}); {3} monitors, CAM 1-4 on them ({4})",pSVar39);
						Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar6,pSVar35,pMVar50);
						pWVar65 = pWStack_a8._cams_5__6;
						if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
						}
						pWVar5 = pWStack_a8;
						pSVar75 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_5;
						if (pSVar75 == null) {
							if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
							}
							pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
							pSVar75 =  func_0x02600c80(System_Func<CctvCamera,_bool>_TypeInfo);
							System_Func<object,_bool>.ctor(pSVar75,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_5__, 0x0);
							ppSVar16 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_5;
							*ppSVar16 = pSVar75;
							func_0x026009b8(ppSVar16,pSVar75);
						}
						pSVar22 = System_Linq_Enumerable.Where<object>(pWVar65, pSVar75,  Method_System_Linq_Enumerable_Where<CctvCamera>__);
						pSVar56 =  System_Linq_Enumerable.ToList<object>(pSVar22, Method_System_Linq_Enumerable_ToList<CctvCamera>__);
						ppSVar74 = &pWVar5._poles_5__7;
						*ppSVar74 = pSVar56;
						func_0x026009b8(ppSVar74);
						pWVar65 = pWStack_a8._cams_5__6;
						if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
						}
						pSVar75 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_6;
						if (pSVar75 == null) {
							if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
							}
							pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
							pSVar75 =  func_0x02600c80(System_Func<CctvCamera,_bool>_TypeInfo);
							System_Func<object,_bool>.ctor(pSVar75,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_6__, 0x0);
							ppSVar16 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_6;
							*ppSVar16 = pSVar75;
							func_0x026009b8(ppSVar16,pSVar75);
						}
						pSVar22 = System_Linq_Enumerable.Where<object>(pWVar65, pSVar75,  Method_System_Linq_Enumerable_Where<CctvCamera>__);
						source_00 = System_Linq_Enumerable.ToList<object>(pSVar22, Method_System_Linq_Enumerable_ToList<CctvCamera>__);
						pWVar53 = pWStack_a8.__8__1;
						pWVar44 =  UnityEngine_Component.GetComponentsInChildren<object>(pWVar53.map,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapBuildingInfo>__);
						pWVar53.infos = pWVar44;
						func_0x026009b8(&pWVar53.infos);
						pSVar56 = pWStack_a8._poles_5__7;
						if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
						}
						pSVar75 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_8;
						if (pSVar75 == null) {
							if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
							}
							pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
							pSVar75 =  func_0x02600c80(System_Func<CctvCamera,_bool>_TypeInfo);
							System_Func<object,_bool>.ctor(pSVar75,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_8__, 0x0);
							ppSVar16 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_8;
							*ppSVar16 = pSVar75;
							func_0x026009b8(ppSVar16,pSVar75);
						}
						bVar7 = System_Linq_Enumerable.All<object>(pSVar56, pSVar75, Method_System_Linq_Enumerable_All<CctvCamera>__);
						if ((int)pWStack_a8._cams_5__6.Length == 4) {
							if (pWStack_a8._poles_5__7._size == 0) {
								pWVar53 = pWStack_a8.__8__1;
								pSVar25 =  func_0x02600c80(System_Func<CctvCamera,_bool>_TypeInfo);
								System_Func<object,_bool>.ctor(pSVar25,pWVar53, (longlong) Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0_<RunAll>b__9__, 0x0);
								bVar6 = System_Linq_Enumerable.All<object>(source_00, pSVar25,  Method_System_Linq_Enumerable_All<CctvCamera>__);
								goto code_r0x0290098c;
							}
						}
						bVar6 = false;
		code_r0x0290098c:
						pSVar39 = func_0x02600adc(object___TypeInfo,5);
						uVar95 = *(undefined4 *)(source_00 + 0x18);
						uStack_110 = SUB41(uVar95,0);
						bStack_10f = SUB41((uint)uVar95 >> 8,0);
						uStack_10e = (undefined2)((uint)uVar95 >> 0x10);
						pIVar33 = func_0x02600b74(int_TypeInfo,&uStack_110);
						pSVar39[0] = pIVar33;
						func_0x026009b8(pSVar39.m_Items,pIVar33);
						pWVar53 = pWStack_a8.__8__1;
						pSVar43 =  func_0x02600c80(System_Func<CctvCamera,_string>_TypeInfo);
						pMVar50 = 0x0;
						System_Func<object,_object>.ctor(pSVar43,pWVar53, (longlong) Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0_<RunAll>b__10__, 0x0);
						pSVar30 =  System_Linq_Enumerable.Select<object,_object>(source_00, pSVar43,  Method_System_Linq_Enumerable_Select<CctvCamera,_string>__);
						pSVar35 = System_String.Join(" / ",pSVar30);
						pSVar39[1] = pSVar35;
						func_0x026009b8(pSVar39.m_Items + 1,pSVar35);
						fStack_e4 = (float)pWStack_a8._poles_5__7._size;
						pIVar33 = func_0x02600b74(int_TypeInfo,&fStack_e4);
						pSVar39[2] = pIVar33;
						func_0x026009b8(pSVar39.m_Items + 2,pIVar33);
						fStack_e8 = (float)CONCAT31(fStack_e8._1_3_,bVar7);
						pIVar33 = func_0x02600b74(bool_TypeInfo,&fStack_e8);
						pSVar39[3] = pIVar33;
						func_0x026009b8(pSVar39.m_Items + 3,pIVar33);
						pSVar56 = pWStack_a8._poles_5__7;
						if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar87 = "A. placement: {0} on building wall brackets near a corner (corner distance {1} m), {2} on yard poles ({3}) panning +-{4} deg";
						pSVar35 = "/";
						__this_12 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_11;
						if (__this_12 == null) {
							if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
							__this_12 =  func_0x02600c80(System_Func<CctvCamera,_string>_TypeInfo);
							pMVar50 = 0x0;
							System_Func<object,_object>.ctor(__this_12,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_11__, 0x0);
							ppSVar45 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_11;
							*ppSVar45 = __this_12;
							func_0x026009b8(ppSVar45,__this_12);
						}
						pSVar30 =  System_Linq_Enumerable.Select<object,_object>(pSVar56, __this_12,  Method_System_Linq_Enumerable_Select<CctvCamera,_string>__);
						pSVar35 = System_String.Join(pSVar35,pSVar30);
						pSVar39[4] = pSVar35;
						func_0x026009b8(pSVar39.m_Items + 4,pSVar35);
						pSVar35 = System_String.Format(pSVar87,pSVar39);
						Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar6,pSVar35,pMVar50);
						pWVar65 = pWStack_a8._cams_5__6;
						if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
						}
						__this_09 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_12;
						if (__this_09 == null) {
							if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
							}
							pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
							__this_09 =  func_0x02600c80(System_Func<CctvCamera,_IEnumerable<Collider>>_TypeInfo);
							System_Func<object,_object>.ctor(__this_09,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_12__, 0x0);
							ppSVar46 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_12;
							*ppSVar46 = __this_09;
							func_0x026009b8(ppSVar46,__this_09);
						}
						uVar48 = FUN_0317ac7c(pWVar65,__this_09, Method_System_Linq_Enumerable_SelectMany<CctvCamera,_Collider>__);
						pWVar53 = pWStack_a8.__8__1;
						pSVar28 =  func_0x02600c80(System_Func<Collider,_float>_TypeInfo);
						pMVar50 = 0x0;
						System_Func<object,_float>.ctor(pSVar28,pWVar53, (longlong) Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0_<RunAll>b__13__, 0x0);
						fVar101 = (float)FUN_03170f20(uVar48,pSVar28,Method_System_Linq_Enumerable_Min<Collider>__);
						uStack_110 = SUB41(fVar101,0);
						bStack_10f = SUB41((uint)fVar101 >> 8,0);
						uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
						pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
						pSVar35 = System_String.Format("A. nothing of the cameras / poles within 3 m of the fence (closest part {0:F1} m)",pIVar33);
						Wardraft_Dev_CctvSelfTest.Check(__this_08,3.0 <= fVar101,pSVar35,pMVar50);
						pWVar65 = pWStack_a8._cams_5__6;
						pUVar20 = pWVar65[0].led;
						__this_07 = UnityEngine_Renderer.get_sharedMaterial(pUVar20);
						bVar7 = UnityEngine_Material.HasProperty(__this_07,"_EmissionColor");
						if (bVar7) {
							UVar110 = UnityEngine_Material.GetColor(__this_07,"_EmissionColor");
							fVar103 = UVar110.b;
							fVar102 = UVar110.g;
							fVar101 = UVar110.r;
						}
						else {
							fVar101 = 0.0;
							fVar102 = 0.0;
							fVar103 = 0.0;
						}
						bVar7 = false;
						if ((1.0 < fVar101) && (fVar102 * 3.0 < fVar101)) {
							if (fVar101 <= fVar103 * 3.0) {
								bVar7 = false;
							}
							else {
								pWVar65 = pWStack_a8._cams_5__6;
								if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
								}
								pSVar75 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_14;
								if (pSVar75 == null) {
									if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
									}
									pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
									pSVar75 =  func_0x02600c80(System_Func<CctvCamera,_bool>_TypeInfo);
									System_Func<object,_bool>.ctor(pSVar75,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_14__, 0x0);
									ppSVar16 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_14;
									*ppSVar16 = pSVar75;
									func_0x026009b8(ppSVar16,pSVar75);
								}
								bVar7 = System_Linq_Enumerable.All<object>(pWVar65, pSVar75,  Method_System_Linq_Enumerable_All<CctvCamera>__);
							}
						}
						uStack_110 = SUB41(fVar101,0);
						bStack_10f = SUB41((uint)fVar101 >> 8,0);
						uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
						pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
						fStack_e4 = fVar102;
						pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_e4);
						fStack_e8 = fVar103;
						pIVar47 = func_0x02600b74(float_TypeInfo,&fStack_e8);
						pSVar35 = System_String.Format("A. red LED: emission ({0:F1}, {1:F1}, {2:F1}) = red + HDR bright; no halo billboard (removed)",pIVar33,pIVar34,pIVar47);
						Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7,pSVar35,pIVar47);
						fVar101 = Wardraft_Maps_PlayableArea.get_MinX(&pWStack_a8.__8__1.A);
						pWVar53 = pWStack_a8.__8__1;
						if (pWVar53 != null) {
							fVar101 = fVar101 + 6.0;
							fVar102 = 0.0;
							iVar10 = 0;
							do {
								fVar103 = Wardraft_Maps_PlayableArea.get_MaxX(&pWVar53.A);
								if (fVar103 + -6.0 <= fVar101) {
									if ((int)fVar102 < 1) {
										fVar101 = 0.0;
									}
									else {
										fVar101 = (float)iVar10 / (float)(int)fVar102;
									}
									uStack_110 = SUB41(iVar10,0);
									bStack_10f = SUB41((uint)iVar10 >> 8,0);
									uStack_10e = (undefined2)((uint)iVar10 >> 0x10);
									pIVar33 = func_0x02600b74(int_TypeInfo,&uStack_110);
									fStack_e4 = fVar102;
									pIVar34 = func_0x02600b74(int_TypeInfo,&fStack_e4);
									fStack_e8 = fVar101 * 100.0;
									pIVar47 = func_0x02600b74(float_TypeInfo,&fStack_e8);
									pSVar35 = System_String.Format("A. coverage: {0} of {1} open yard cells (3 m grid) seen by a camera = {2:F0}% (>= the shipped fixed layout 32.7%; the pre-polish wall cameras: 24%)",pIVar33,pIVar34,pIVar47);
									Wardraft_Dev_CctvSelfTest.Check(__this_08,0.32 <= fVar101,pSVar35,pIVar47);
									pSVar56 = pWStack_a8._poles_5__7;
									if (pSVar56._size < 1) {
										pWVar65 = pWStack_a8._cams_5__6;
										pWStack_a8._got_5__34 = pWVar65[0]._PanYaw_k__BackingField;
										pIVar33 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar33,1.0);
										pWStack_a8.__2__current = pIVar33;
										func_0x026009b8(&pWStack_a8.__2__current,pIVar33);
										iVar10 = 7;
									}
									else {
										pWVar49 =  System_Collections_Generic_List<object>.get_Item(pSVar56,0,  Method_System_Collections_Generic_List<CctvCamera>_get_Item__);
										pWStack_a8._pc_5__29 = pWVar49;
										func_0x026009b8();
										pWVar49 = pWStack_a8._pc_5__29;
										pWStack_a8._y0_5__30 = pWVar49._PanYaw_k__BackingField;
										pUVar36 = pWVar49.view;
										pMVar50 = extraout_x1_03;
										if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											pMVar50 = extraout_x1_04;
										}
										fVar101 = Wardraft_Dev_CctvSelfTest.Yaw(pUVar36,pMVar50);
										pWStack_a8._v0_5__31 = fVar101;
										pIVar33 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar33,2.0);
										pWStack_a8.__2__current = pIVar33;
										func_0x026009b8(&pWStack_a8.__2__current,pIVar33);
										iVar10 = 2;
									}
									goto code_r0x029003c8;
								}
								fVar103 = Wardraft_Maps_PlayableArea.get_MinZ(&pWStack_a8.__8__1.A);
								pWVar53 = pWStack_a8.__8__1;
								if (pWVar53 == null) {
		code_r0x02901390:
									ThrowNullReferenceException();
								}
								fVar103 = fVar103 + 6.0;
								while (fVar99 = Wardraft_Maps_PlayableArea.get_MaxZ(&pWVar53.A), fVar103 < fVar99 + -6.0) {
									pIVar33 =  func_0x02600c80(Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_2_TypeInfo);
									System_Object.ctor(pIVar33);
									pIVar34 = pIVar33 + 2;
									pIVar34.klass = pWStack_a8.__8__1;
									func_0x026009b8(pIVar34);
									fVar99 = *(float *)&(pIVar34.klass._1).this_arg.field_0xc;
									*(float *)&pIVar33[1].klass = fVar101;
									fVar99 = fVar99 + 0.8;
									*(float *)((long)&pIVar33[1].klass + 4) = fVar99;
									*(float *)&pIVar33[1].monitor = fVar103;
									UVar108 = UnityEngine_Vector3.upVector;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									origin.y = fVar99;
									origin.x = fVar101;
									origin.z = fVar103;
									bVar7 = UnityEngine_Physics.Raycast(origin,UVar108,40.0,1,1);
									if (!bVar7) {
										UVar108 = *(pIVar33 + 1);
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar7 = UnityEngine_Physics.CheckSphere(UVar108,0.3,1,1);
										if (!bVar7) {
											pWVar65 = pWStack_a8._cams_5__6;
											pSVar25 =  func_0x02600c80(System_Func<CctvCamera,_bool>_TypeInfo);
											System_Func<object,_bool>.ctor(pSVar25,pIVar33, (longlong) Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_2_<RunAll>b__34__,null);
											bVar7 = System_Linq_Enumerable.Any<object>(pWVar65, pSVar25,  Method_System_Linq_Enumerable_Any<CctvCamera>__);
											fVar102 = (float)((int)fVar102 + 1);
											iVar10 = iVar10 + (uint)bVar7;
										}
									}
									fVar103 = fVar103 + 3.0;
									pWVar53 = pWStack_a8.__8__1;
									if (pWVar53 == null) goto code_r0x02901390;
								}
								fVar101 = fVar101 + 3.0;
								pWVar53 = pWStack_a8.__8__1;
							} while (pWVar53 != null);
						}
						ThrowNullReferenceException();
					}
				}
			}
			Wardraft_Dev_CctvSelfTest.Check(__this_08,false,"Map_Winter with MapBreakables + CctvFeeds not active",in_x3);
			Wardraft_Dev_CctvSelfTest.Finish(__this_08,method_00);
			goto LAB_028ff730;
		case 2:
			pWVar49 = pWStack_a8._pc_5__29;
			pWStack_a8.__1__state = -1;
			fVar101 = pWVar49._PanYaw_k__BackingField;
			pUVar36 = pWVar49.view;
			if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			fVar102 = Wardraft_Dev_CctvSelfTest.Yaw(pUVar36,method);
			dVar92 = pWStack_a8._mb_5__2._PanClockSeconds_k__BackingField;
			fVar103 = Wardraft_Maps_CctvCamera.PanAt(pWStack_a8._pc_5__29,dVar92);
			fVar99 = fVar101 - pWStack_a8._y0_5__30;
			fVar99 = fVar99 + (float)(int)(fVar99 / 360.0) * -360.0;
			if (fVar99 < 0.0) {
				fVar99 = 0.0;
			}
			fVar104 = fVar99 + -360.0;
			if (fVar99 <= 180.0) {
				fVar104 = fVar99;
			}
			if (ABS(fVar104) <= 1.0) {
		code_r0x028fc958:
				bVar7 = false;
			}
			else {
				fVar99 = fVar102 - pWStack_a8._v0_5__31;
				fVar99 = fVar99 + (float)(int)(fVar99 / 360.0) * -360.0;
				if (fVar99 < 0.0) {
					fVar99 = 0.0;
				}
				fVar105 = fVar99 + -360.0;
				if (fVar99 <= 180.0) {
					fVar105 = fVar99;
				}
				if (0.5 <= ABS(fVar105 - fVar104)) goto code_r0x028fc958;
				bVar7 = ABS(fVar101 - fVar103) < 0.05;
			}
			pSVar39 = func_0x02600adc(object___TypeInfo,5);
			pSVar35 = Wardraft_Maps_CctvCamera.get_Label(pWStack_a8._pc_5__29);
			if ((pSVar35 != null) && (lVar40 = func_0x02600b70(pSVar35,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[0] = pSVar35;
			func_0x026009b8(pSVar39.m_Items,pSVar35);
			fVar99 = pWStack_a8._y0_5__30;
			uStack_110 = SUB41(fVar99,0);
			bStack_10f = SUB41((uint)fVar99 >> 8,0);
			uStack_10e = (undefined2)((uint)fVar99 >> 0x10);
			pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[1] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 1,pIVar33);
			fStack_e4 = fVar101;
			pIVar33 = func_0x02600b74(float_TypeInfo,&fStack_e4);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[2] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 2,pIVar33);
			fVar102 = fVar102 - pWStack_a8._v0_5__31;
			fVar102 = fVar102 + (float)(int)(fVar102 / 360.0) * -360.0;
			if (fVar102 < 0.0) {
				fVar102 = 0.0;
			}
			fStack_e8 = fVar102 + -360.0;
			if (fVar102 <= 180.0) {
				fStack_e8 = fVar102;
			}
			pIVar33 = func_0x02600b74(float_TypeInfo,&fStack_e8);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[3] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 3,pIVar33);
			fStack_ec = fVar103;
			pIVar33 = func_0x02600b74(float_TypeInfo,&fStack_ec);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[4] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 4,pIVar33);
			pSVar35 = System_String.Format("P. {0} pans: {1:F1} -> {2:F1} deg in 2 s; the feed's eye turned the same ({3:F1}); angle = PanAt(shared clock) ({4:F2})",pSVar39);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7,pSVar35,in_x3);
			fVar102 = Wardraft_Maps_CctvCamera.PanAt(pWStack_a8._pc_5__29,dVar92);
			fStack_f0 = fVar102;
			pIVar33 = func_0x02600b74(float_TypeInfo,&fStack_f0);
			fStack_f4 = fVar101;
			pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_f4);
			pMVar50 = 0x0;
			pSVar35 = System_String.Format("P. another machine at the same shared time: {0:F2} deg = {1:F2} deg",pIVar33,pIVar34);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,ABS(fVar102 - fVar101) < 0.01,pSVar35,pMVar50);
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWStack_a8._keep_5__32 = Wardraft_Maps_MapEvents.Transport;
			func_0x026009b8();
			auVar111 = func_0x02600c80(Wardraft_Dev_CctvSelfTest_FakeNet_TypeInfo);
			pWVar38 = auVar111._0_8_;
			Wardraft_Dev_CctvSelfTest_FakeNet.ctor(pWVar38,auVar111._8_8_);
			pWVar38.offsetMs = 50000;
			Wardraft_Maps_MapEvents.Transport = pWVar38;
			func_0x026009b8(Wardraft_Maps_MapEvents_TypeInfo.static_fields,pWVar38);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 3;
			break;
		case 3:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 4;
			break;
		case 4:
			pWStack_a8.__1__state = -1;
			pWVar49 = pWStack_a8._pc_5__29;
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar10 = Wardraft_Maps_MapEvents.get_NowMs();
			fVar101 = Wardraft_Maps_CctvCamera.PanAt(pWVar49,(double)iVar10 / 1000.0);
			pWStack_a8._want_5__33 = fVar101;
			pWStack_a8._got_5__34 = pWStack_a8._pc_5__29._PanYaw_k__BackingField;
			Wardraft_Maps_MapEvents.Transport = pWStack_a8._keep_5__32;
			func_0x026009b8(Wardraft_Maps_MapEvents_TypeInfo.static_fields);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 5;
			break;
		case 5:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 6;
			break;
		case 6:
			fVar101 = pWStack_a8._got_5__34;
			fVar102 = pWStack_a8._want_5__33 - fVar101;
			pWStack_a8.__1__state = -1;
			fVar102 = fVar102 + (float)(int)(fVar102 / 360.0) * -360.0;
			if (fVar102 < 0.0) {
				fVar102 = 0.0;
			}
			fVar103 = fVar102 + -360.0;
			if (fVar102 <= 180.0) {
				fVar103 = fVar102;
			}
			uStack_110 = SUB41(fVar101,0);
			bStack_10f = SUB41((uint)fVar101 >> 8,0);
			uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
			pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
			fStack_e4 = pWStack_a8._want_5__33;
			pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_e4);
			pMVar50 = 0x0;
			pSVar35 = System_String.Format("P. shared clock 50 s ahead: head at {0:F2} deg, the shared-time angle {1:F2} deg",pIVar33,pIVar34);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,ABS(fVar103) < 0.6,pSVar35,pMVar50);
			pWStack_a8._pc_5__29 = 0x0;
			func_0x026009b8(&pWStack_a8._pc_5__29,0);
			pWStack_a8._keep_5__32 = 0x0;
			func_0x026009b8(&pWStack_a8._keep_5__32,0);
			goto code_r0x028fd0c0;
		case 7:
			pWStack_a8.__1__state = -1;
			pWVar65 = pWStack_a8._cams_5__6;
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
			}
			pSVar75 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_35;
			if (pSVar75 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar75 =  func_0x02600c80(System_Func<CctvCamera,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar75,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_35__, 0x0);
				ppSVar16 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_35;
				*ppSVar16 = pSVar75;
				func_0x026009b8(ppSVar16,pSVar75);
			}
			bVar7 = System_Linq_Enumerable.All<object>(pWVar65, pSVar75, Method_System_Linq_Enumerable_All<CctvCamera>__);
			fVar101 = pWStack_a8._got_5__34;
			if (bVar7) {
				pWVar65 = pWStack_a8._cams_5__6;
				fVar102 = pWVar65[0]._PanYaw_k__BackingField - fVar101;
				fVar102 = fVar102 + (float)(int)(fVar102 / 360.0) * -360.0;
				if (fVar102 < 0.0) {
					fVar102 = 0.0;
				}
				fVar103 = fVar102 + -360.0;
				if (fVar102 <= 180.0) {
					fVar103 = fVar102;
				}
				bVar7 = ABS(fVar103) < 0.01;
			}
			else {
				bVar7 = false;
			}
			uStack_110 = SUB41(fVar101,0);
			bStack_10f = SUB41((uint)fVar101 >> 8,0);
			uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
			pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
			pWVar65 = pWStack_a8._cams_5__6;
			fStack_e4 = pWVar65[0]._PanYaw_k__BackingField;
			pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_e4);
			pMVar50 = 0x0;
			pSVar35 = System_String.Format("P. fixed cameras: none pans ({0:F2} -> {1:F2} deg in 1 s)",pIVar33,pIVar34);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7,pSVar35,pMVar50);
		code_r0x028fd0c0:
			uStack_110 = false;
			bStack_10f = false;
			System_Nullable<bool>.ctor(&uStack_110,false, Method_System_Nullable<bool>__ctor__);
			SVar4.value = bStack_10f;
			SVar4.hasValue = uStack_110;
			Wardraft_Maps_CctvFeeds.TestInRoom = SVar4;
			pWStack_a8._r0_5__8 = Wardraft_Maps_CctvFeeds._RendersTotal_k__BackingField;
			pIVar33 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar33,1.5);
			pWStack_a8.__2__current = pIVar33;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar33);
			iVar10 = 8;
			break;
		case 8:
			pWStack_a8.__1__state = -1;
			if (Wardraft_Maps_CctvFeeds._RendersTotal_k__BackingField == pWStack_a8._r0_5__8) {
				if (cRam0000000005e0a042 == '\0') {
					func_0x02600a0c(&Wardraft_Maps_CctvFeeds_TypeInfo);
					cRam0000000005e0a042 = '\x01';
					bVar8 = Wardraft_Maps_CctvFeeds._LocalInRoom_k__BackingField ^ 1;
				}
				else {
					bVar8 = Wardraft_Maps_CctvFeeds._LocalInRoom_k__BackingField ^ 1;
				}
			}
			else {
				bVar8 = 0;
			}
			iVar10 = Wardraft_Maps_CctvFeeds._RendersTotal_k__BackingField - pWStack_a8._r0_5__8;
			uStack_110 = SUB41(iVar10,0);
			bStack_10f = SUB41((uint)iVar10 >> 8,0);
			uStack_10e = (undefined2)((uint)iVar10 >> 0x10);
			pIVar33 = func_0x02600b74(int_TypeInfo,&uStack_110);
			pSVar35 = System_String.Format("B. head outside the CCTV room: {0} feed renders in 1.5 s (none)",pIVar33);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar8 != 0,pSVar35,in_x3);
			pWVar57 = Wardraft_Maps_CctvFeeds_TypeInfo.static_fields;
			(pWVar57.TestInRoom).hasValue = false;
			(pWVar57.TestInRoom).value = false;
			pWVar54 = pWStack_a8._feeds_5__3.rooms;
			pWStack_a8._room_5__9 = pWVar54[0];
			func_0x026009b8();
			pWVar23 = pWStack_a8.__8__1.map;
			pUVar36 = UnityEngine_Component.get_transform(pWVar23);
			pWVar55 = pWStack_a8._room_5__9;
			UVar108 = UnityEngine_Transform.TransformPoint(pUVar36,((pWVar55.min).x + (pWVar55.max).x) * 0.5,pWVar55.floorY + 1.6, ((pWVar55.min).y + (pWVar55.max).y) * 0.5);
			pWVar24 = pWStack_a8._guard_5__5;
			(pWStack_a8._inRoom_5__10).x = UVar108.x;
			(pWStack_a8._inRoom_5__10).y = UVar108.y;
			(pWStack_a8._inRoom_5__10).z = UVar108.z;
			UnityEngine_Behaviour.set_enabled(pWVar24,false);
			pWVar77 = pWStack_a8.__8__1.mons;
			pUVar58 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar102 = (pUVar58.zeroVector).y;
			fVar101 = (pUVar58.zeroVector).z;
			fVar103 = (pUVar58.zeroVector).x;
			if ((int)pWVar77.Length < 1) {
				iVar10 = 0;
			}
			else {
				iVar10 = 0;
				uVar78 = 0;
				uVar52 = pWVar77.Length & 0xffffffff;
				do {
					x_01 = pWVar77[uVar78];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(x_01,null);
					if (bVar7) {
						if (-1 < x_01.cam) {
							pUVar36 = UnityEngine_Component.get_transform(x_01);
							UVar108 = UnityEngine_Transform.get_position(pUVar36);
							fVar103 = fVar103 + UVar108.x;
							fVar102 = fVar102 + UVar108.y;
							fVar101 = fVar101 + UVar108.z;
							iVar10 = iVar10 + 1;
						}
					}
					uVar9 = (uint)pWVar77.Length;
					uVar52 = (ulong)uVar9;
					uVar78 = uVar78 + 1;
				} while ((long)uVar78 < (long)(int)uVar9);
			}
			if (iVar10 < 1) {
				fVar101 = 0.0;
			}
			else {
				fVar99 = (pWStack_a8._inRoom_5__10).x;
				fVar104 = (pWStack_a8._inRoom_5__10).y;
				fVar105 = (pWStack_a8._inRoom_5__10).z;
				pUVar58 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar91 = (pUVar58.upVector).x;
				fVar98 = (pUVar58.upVector).y;
				fVar94 = (pUVar58.upVector).z;
				fVar106 = (float)iVar10;
				fVar104 = fVar102 / fVar106 - fVar104;
				fVar105 = fVar101 / fVar106 - fVar105;
				fVar99 = fVar103 / fVar106 - fVar99;
				fVar101 = fVar94 * fVar94 + fVar91 * fVar91 + fVar98 * fVar98;
				if (UnityEngine_Mathf.Epsilon <= fVar101) {
					fVar102 = fVar105 * fVar94 + fVar99 * fVar91 + fVar104 * fVar98;
					fVar99 = fVar99 - (fVar91 * fVar102) / fVar101;
					fVar104 = fVar104 - (fVar98 * fVar102) / fVar101;
					fVar105 = fVar105 - (fVar94 * fVar102) / fVar101;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar101 = SQRT(fVar105 * fVar105 + fVar99 * fVar99 + fVar104 * fVar104);
				if (fVar101 <= 1e-05) {
					pUVar58 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar99 = (pUVar58.zeroVector).x;
					fVar104 = (pUVar58.zeroVector).y;
					fVar105 = (pUVar58.zeroVector).z;
				}
				else {
					fVar99 = fVar99 / fVar101;
					fVar104 = fVar104 / fVar101;
					fVar105 = fVar105 / fVar101;
				}
				forward.y = fVar104;
				forward.x = fVar99;
				forward.z = fVar105;
				UVar109 = UnityEngine_Quaternion.LookRotation(forward);
				UVar108 = UnityEngine_Quaternion.Internal_ToEulerRad(UVar109);
				euler.y = UVar108.y * 57.29578;
				euler.x = UVar108.x * 57.29578;
				euler.z = UVar108.z * 57.29578;
				UVar108 = UnityEngine_Quaternion.Internal_MakePositive(euler);
				fVar101 = UVar108.y;
			}
			pGVar72 = pWStack_a8._loco_5__4;
			UVar108 = pWStack_a8._inRoom_5__10;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar72,UVar108,fVar101);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 9;
			break;
		case 9:
			pWStack_a8.__2__current = 0x0;
			pWStack_a8.__1__state = -1;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 10;
			break;
		case 10:
			pWStack_a8.__1__state = -1;
			iVar10 = UnityEngine_Time.get_frameCount();
			pWStack_a8._f0_5__11 = iVar10;
			pWStack_a8._r0_5__8 = Wardraft_Maps_CctvFeeds._RendersTotal_k__BackingField;
			fVar101 = UnityEngine_Time.get_unscaledTime();
			pWStack_a8._t0_5__12 = fVar101;
			pWVar53 = pWStack_a8.__8__1;
			pSVar60 =  FUN_0317f940(pWStack_a8._feeds_5__3._RendersPerCamera_k__BackingField, Method_System_Linq_Enumerable_ToArray<int>__);
			ppSVar62 = &pWVar53.per0;
			*ppSVar62 = pSVar60;
			func_0x026009b8(ppSVar62);
			pIVar33 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar33,3.0);
			pWStack_a8.__2__current = pIVar33;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar33);
			iVar10 = 0xb;
			break;
		case 0xb:
			pWStack_a8.__1__state = -1;
			iVar11 = UnityEngine_Time.get_frameCount();
			iVar10 = pWStack_a8._f0_5__11;
			iVar3 = pWStack_a8._r0_5__8;
			pWVar53 = pWStack_a8.__8__1;
			iVar2 = Wardraft_Maps_CctvFeeds._RendersTotal_k__BackingField;
			fVar101 = UnityEngine_Time.get_unscaledTime();
			pWVar53.secs = fVar101 - pWStack_a8._t0_5__12;
			pWVar53 = pWStack_a8.__8__1;
			pSVar60 = pWStack_a8._feeds_5__3._RendersPerCamera_k__BackingField;
			uVar48 = func_0x02600c80(System_Func<int,_int,_float>_TypeInfo);
			pMVar50 = 0x0;
			FUN_046413f4(uVar48,pWVar53, Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0_<RunAll>b__15__);
			uVar48 = FUN_0317570c(pSVar60,uVar48,Method_System_Linq_Enumerable_Select<int,_float>__);
			uVar48 = FUN_03181da0(uVar48,Method_System_Linq_Enumerable_ToList<float>__);
			fVar101 = (float)(iVar11 - iVar10);
			bVar7 = false;
			iVar2 = iVar2 - iVar3;
			if ((Wardraft_Maps_CctvFeeds._LocalInRoom_k__BackingField != false) && (0 < iVar2)) {
				if ((int)fVar101 < iVar2) {
					bVar7 = false;
				}
				else {
					pWVar53 = pWStack_a8.__8__1;
					__this_03 = func_0x02600c80(System_Func<float,_bool>_TypeInfo);
					pMVar50 = 0x0;
					System_Func<float,_bool>.ctor(__this_03,pWVar53, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0_<RunAll>b__16__, 0x0);
					bVar8 = FUN_0314f308(uVar48,__this_03,Method_System_Linq_Enumerable_All<float>__);
					bVar7 = (bool)(bVar8 & 1);
				}
			}
			pSVar39 = func_0x02600adc(object___TypeInfo,7);
			pSVar35 = pWStack_a8._room_5__9.displayName;
			if ((pSVar35 != null) && (lVar40 = func_0x02600b70(pSVar35,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[0] = pSVar35;
			func_0x026009b8(pSVar39.m_Items,pSVar35);
			uStack_110 = SUB41(iVar2,0);
			bStack_10f = SUB41((uint)iVar2 >> 8,0);
			uStack_10e = (undefined2)((uint)iVar2 >> 0x10);
			pIVar33 = func_0x02600b74(int_TypeInfo,&uStack_110);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[1] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 1,pIVar33);
			fStack_e4 = fVar101;
			pIVar33 = func_0x02600b74(int_TypeInfo,&fStack_e4);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[2] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 2,pIVar33);
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar87 = "B. head in the {0}: {1} renders in {2} frames (<= 1 per frame), per camera {3} fps (setting {4}), {5}x{6}";
			pSVar35 = " / ";
			pSVar89 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_17;
			if (pSVar89 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar89 = func_0x02600c80(System_Func<float,_string>_TypeInfo);
				pMVar50 = 0x0;
				FUN_0463af34(pSVar89,pWVar81,Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_17__);
				ppSVar29 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_17;
				*ppSVar29 = pSVar89;
				func_0x026009b8(ppSVar29,pSVar89);
			}
			pSVar30 =  FUN_03178f98(uVar48,pSVar89,Method_System_Linq_Enumerable_Select<float,_string>__);
			pSVar35 = System_String.Join(pSVar35,pSVar30);
			if ((pSVar35 != null) && (lVar40 = func_0x02600b70(pSVar35,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[3] = pSVar35;
			func_0x026009b8(pSVar39.m_Items + 3,pSVar35);
			pWVar61 = pWStack_a8.__8__1.s;
			fVar101 = pWVar61.fps;
			uStack_110 = SUB41(fVar101,0);
			bStack_10f = SUB41((uint)fVar101 >> 8,0);
			uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
			pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[4] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 4,pIVar33);
			pWVar61 = pWStack_a8.__8__1.s;
			fStack_e4 = (float)pWVar61.width;
			pIVar33 = func_0x02600b74(int_TypeInfo,&fStack_e4);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[5] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 5,pIVar33);
			pWVar61 = pWStack_a8.__8__1.s;
			fStack_e8 = (float)pWVar61.height;
			pIVar33 = func_0x02600b74(int_TypeInfo,&fStack_e8);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[6] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 6,pIVar33);
			pSVar35 = System_String.Format(pSVar87,pSVar39);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7,pSVar35,pMVar50);
			pWVar77 = pWStack_a8.__8__1.mons;
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
			}
			pSVar79 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_18;
			if (pSVar79 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar79 =  func_0x02600c80(System_Func<CctvMonitor,_bool>_TypeInfo);
				pMVar50 = 0x0;
				System_Func<object,_bool>.ctor(pSVar79,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_18__, 0x0);
				ppSVar21 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_18;
				*ppSVar21 = pSVar79;
				func_0x026009b8(ppSVar21,pSVar79);
			}
			pSVar22 = System_Linq_Enumerable.Where<object>(pWVar77, pSVar79, Method_System_Linq_Enumerable_Where<CctvMonitor>__);
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
			}
			pSVar79 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_19;
			if (pSVar79 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar79 =  func_0x02600c80(System_Func<CctvMonitor,_bool>_TypeInfo);
				pMVar50 = 0x0;
				System_Func<object,_bool>.ctor(pSVar79,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_19__, 0x0);
				ppSVar21 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_19;
				*ppSVar21 = pSVar79;
				func_0x026009b8(ppSVar21,pSVar79);
			}
			bVar7 = System_Linq_Enumerable.All<object>(pSVar22,pSVar79, Method_System_Linq_Enumerable_All<CctvMonitor>__);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7,"B. every feed monitor shows its live camera",pMVar50);
			pWVar65 = pWStack_a8._cams_5__6;
			pWStack_a8.__8__1.cam = pWVar65[0];
			func_0x026009b8();
			pUVar18 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar18,"TestBullet");
			pWStack_a8._bt_5__13 = pUVar18;
			func_0x026009b8(&pWStack_a8._bt_5__13,pUVar18);
			UnityEngine_GameObject.SetActive(pWStack_a8._bt_5__13,false);
			pIVar33 = UnityEngine_GameObject.AddComponent<object>(pWStack_a8._bt_5__13, Method_UnityEngine_GameObject_AddComponent<Bullet>__);
			pWVar49 = pWStack_a8.__8__1.cam;
			pUVar68 = pWVar49.intact;
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
			}
			pSVar76 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_20;
			if (pSVar76 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar76 =  func_0x02600c80(System_Func<GameObject,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar76,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_20__, 0x0);
				ppSVar19 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_20;
				*ppSVar19 = pSVar76;
				func_0x026009b8(ppSVar19,pSVar76);
			}
			pUVar18 =  System_Linq_Enumerable.First<object>(pUVar68, pSVar76, Method_System_Linq_Enumerable_First<GameObject>__);
			pUVar36 = UnityEngine_GameObject.get_transform(pUVar18);
			UVar108 = UnityEngine_Transform.get_position(pUVar36);
			pWVar49 = pWStack_a8.__8__1.cam;
			pUVar36 = UnityEngine_Component.get_transform(pWVar49);
			UVar107 = UnityEngine_Transform.get_forward(pUVar36);
			pUVar58 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar102 = UVar108.x + UVar107.x * 2.5 + (pUVar58.downVector).x;
			fVar103 = UVar108.y + UVar107.y * 2.5 + (pUVar58.downVector).y;
			fVar99 = UVar108.z + UVar107.z * 2.5 + (pUVar58.downVector).z;
			forward_00.x = UVar108.x - fVar102;
			forward_00.y = UVar108.y - fVar103;
			fVar101 = UVar108.z - fVar99;
			forward_00.z = fVar101;
			UVar109 = UnityEngine_Quaternion.LookRotation(forward_00);
			if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar108.y = fVar103;
			UVar108.x = fVar102;
			UVar108.z = fVar99;
			__this_04 =  Wardraft_Effects_PrefabPool.Spawn<object>(pIVar33,UVar108,UVar109,4, Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar102 = SQRT(fVar101 * fVar101 + forward_00.x * forward_00.x + forward_00.y * forward_00.y);
			if (fVar102 <= 1e-05) {
				pUVar58 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar103 = (pUVar58.zeroVector).x;
				fVar99 = (pUVar58.zeroVector).y;
				fVar101 = (pUVar58.zeroVector).z;
			}
			else {
				fVar103 = forward_00.x / fVar102;
				fVar99 = forward_00.y / fVar102;
				fVar101 = fVar101 / fVar102;
			}
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar9 = Wardraft_Combat_Hitbox.get_Layer();
			mask = UnityEngine_LayerMask.op_Implicit(1 << (ulong)(uVar9 & 0x1f) | 1);
			WStack_d0.gun = 0x0;
			WStack_d0.data = 0x0;
			WStack_d0.origin.y = 0.0;
			WStack_d0.origin.z = 0.0;
			WStack_d0.sequence = 0;
			WStack_d0._18_2_ = 0;
			WStack_d0.origin.x = 0.0;
			WStack_d0.canDamage = true;
			WStack_d0._33_7_ = 0;
			initialVelocity.x = fVar103 * 380.0;
			initialVelocity.y = fVar99 * 380.0;
			initialVelocity.z = fVar101 * 380.0;
			Wardraft_Weapons_Bullet.Launch(__this_04,initialVelocity,2.0,mask,&WStack_d0);
			pSVar60 = pWStack_a8._feeds_5__3._RendersPerCamera_k__BackingField;
			pWStack_a8._rendersCam0_5__14 = pSVar60[0];
			pWVar49 = pWStack_a8.__8__1.cam;
			iVar10 = pWVar49._SparkBursts_k__BackingField;
			pWStack_a8._i_5__35 = 0;
			pWStack_a8._sparks0_5__15 = iVar10;
		code_r0x028fef34:
			pWVar53 = pWStack_a8.__8__1;
			if (pWVar53.cam._Broken_k__BackingField != false) goto code_r0x028fef4c;
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 0xc;
			break;
		case 0xc:
			pWStack_a8.__1__state = -1;
			iVar10 = pWStack_a8._i_5__35 + 1;
			pWStack_a8._i_5__35 = iVar10;
			if (iVar10 < 10) goto code_r0x028fef34;
			pWVar53 = pWStack_a8.__8__1;
		code_r0x028fef4c:
			pWStack_a8._brokeAt_5__16 = pWVar53.cam._BrokenAtMs_k__BackingField;
			pIVar33 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar33,2.6);
			pWStack_a8.__2__current = pIVar33;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar33);
			iVar10 = 0xd;
			break;
		case 0xd:
			pWStack_a8.__1__state = -1;
			pSVar60 = pWStack_a8._feeds_5__3._RendersPerCamera_k__BackingField;
			iVar10 = pSVar60[0];
			pWVar77 = pWStack_a8.__8__1.mons;
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
			}
			pWVar5 = pWStack_a8;
			pSVar79 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_21;
			if (pSVar79 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar79 =  func_0x02600c80(System_Func<CctvMonitor,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(pSVar79,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_21__, 0x0);
				ppSVar21 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_21;
				*ppSVar21 = pSVar79;
				func_0x026009b8(ppSVar21,pSVar79);
			}
			pSVar22 = System_Linq_Enumerable.Where<object>(pWVar77, pSVar79, Method_System_Linq_Enumerable_Where<CctvMonitor>__);
			pSVar84 =  System_Linq_Enumerable.ToList<object>(pSVar22, Method_System_Linq_Enumerable_ToList<CctvMonitor>__);
			ppSVar69 = &pWVar5._camMons_5__17;
			*ppSVar69 = pSVar84;
			func_0x026009b8(ppSVar69);
			pWVar49 = pWStack_a8.__8__1.cam;
			pUVar18 = pWVar49.broken;
			pUVar36 = UnityEngine_GameObject.get_transform(pUVar18);
			pUVar36 = UnityEngine_Transform.Find(pUVar36,"Cctv_HousingRear");
			UVar108 = UnityEngine_Transform.get_position(pUVar36);
			uVar97 = CONCAT44(uVar96,UVar108.z);
			uVar48 = CONCAT44(uVar95,UVar108.y);
			fVar101 = UVar108.x;
			if (pWStack_a8.__8__1 == null) {
				ThrowNullReferenceException(fVar101,uVar48,uVar97);
			}
			pWVar49 = pWStack_a8.__8__1.cam;
			if (pWVar49 == null) {
				ThrowNullReferenceException(fVar101,uVar48,uVar97);
			}
			pUVar36 = pWVar49.frontHalf;
			if (pUVar36 == null) {
				ThrowNullReferenceException(fVar101,uVar48,uVar97);
			}
			pSVar39 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar36,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
			iVar11 = (int)pSVar39.Length;
			if (iVar11 < 1) {
				fVar101 = 0.0;
			}
			else {
				bVar7 = false;
				uVar78 = 0;
				uVar52 = pSVar39.Length & 0xffffffff;
				lVar40 = 0;
				fVar102 = 0.0;
				fVar101 = 0.0;
				lStack_120 = 0;
				do {
					pUVar20 = pSVar39[uVar78];
					if (bVar7) {
						UnityEngine_Renderer.get_bounds(&uStack_110,pUVar20);
						fVar103 = (float)CONCAT22(uStack_10e,CONCAT11(bStack_10f,uStack_110));
						uVar48 = NEON_rev64(CONCAT44(fStack_108,fStack_10c),4);
						uVar97 = NEON_rev64(uStack_100,4);
						fVar106 = fVar103 - fStack_104;
						fVar94 = (float)((ulong)lStack_120 >> 0x20);
						fVar98 = (float)((ulong)lVar40 >> 0x20);
						fVar91 = fVar94 - fVar98;
						fVar103 = fVar103 + fStack_104;
						fVar104 = (float)((ulong)uVar48 >> 0x20);
						fVar99 = (float)((ulong)uVar97 >> 0x20);
						fVar105 = fVar104 - fVar99;
						fVar98 = fVar98 + fVar94;
						fVar104 = fVar104 + fVar99;
						fVar99 = fVar101 - fVar102;
						if (fVar106 <= fVar101 - fVar102) {
							fVar99 = fVar106;
						}
						fVar91 = (float)((uint)fVar105 ^ ((uint)fVar105 ^ (uint)fVar91) & -(uint)(fVar91 < fVar105));
						fVar94 = fVar102 + fVar101;
						if (fVar102 + fVar101 <= fVar106) {
							fVar94 = fVar106;
						}
						fVar102 = (fVar94 - fVar99) * 0.5;
						fVar105 = ((float)((uint)fVar105 ^ ((uint)fVar105 ^ (uint)fVar98) & -(uint)(fVar105 < fVar98)) - fVar91) * 0.5;
						fVar91 = fVar91 + fVar105;
						fVar101 = (fVar99 + fVar102) - fVar102;
						fVar94 = fVar91 - fVar105;
						fVar102 = fVar102 + fVar99 + fVar102;
						fVar105 = fVar105 + fVar91;
						if (fVar103 <= fVar101) {
							fVar101 = fVar103;
						}
						fVar99 = (float)((uint)fVar104 ^ ((uint)fVar104 ^ (uint)fVar94) & -(uint)(fVar94 < fVar104));
						if (fVar102 <= fVar103) {
							fVar102 = fVar103;
						}
						fVar103 = ((float)((uint)fVar104 ^ ((uint)fVar104 ^ (uint)fVar105) & -(uint)(fVar104 < fVar105)) - fVar99) * 0.5;
						lVar40 = (ulong)(uint)fVar103 << 0x20;
						fVar102 = (fVar102 - fVar101) * 0.5;
						fVar101 = fVar101 + fVar102;
						lStack_120 = (ulong)(uint)(fVar99 + fVar103) << 0x20;
					}
					else {
						UnityEngine_Renderer.get_bounds(&uStack_110,pUVar20);
						fVar101 = (float)CONCAT22(uStack_10e,CONCAT11(bStack_10f,uStack_110));
						lStack_120 = NEON_rev64(CONCAT44(fStack_108,fStack_10c),4);
						lVar40 = NEON_rev64(uStack_100,4);
						fVar102 = fStack_104;
					}
					uVar9 = (uint)pSVar39.Length;
					uVar52 = (ulong)uVar9;
					uVar78 = uVar78 + 1;
					bVar7 = true;
				} while ((long)uVar78 < (long)(int)uVar9);
				fVar101 = (float)((ulong)lStack_120 >> 0x20);
			}
			if (iVar11 < 1) {
				pWVar49 = pWStack_a8.__8__1.cam;
				pUVar36 = pWVar49.frontHalf;
				UVar107 = UnityEngine_Transform.get_position(pUVar36);
				fVar101 = UVar107.y;
			}
			pWVar49 = pWStack_a8.__8__1.cam;
			pUVar18 = pWVar49.broken;
			bVar7 = UnityEngine_GameObject.get_activeInHierarchy(pUVar18);
			if (bVar7) {
				pWVar49 = pWStack_a8.__8__1.cam;
				pUVar68 = pWVar49.intact;
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pSVar76 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_22;
				if (pSVar76 == null) {
					if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
					}
					pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
					pSVar76 =  func_0x02600c80(System_Func<GameObject,_bool>_TypeInfo);
					in_x3 = 0x0;
					System_Func<object,_bool>.ctor(pSVar76,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_22__, 0x0);
					ppSVar19 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_22;
					*ppSVar19 = pSVar76;
					func_0x026009b8(ppSVar19,pSVar76);
				}
				bVar7 = System_Linq_Enumerable.All<object>(pUVar68, pSVar76, Method_System_Linq_Enumerable_All<GameObject>__);
				if (!bVar7) goto code_r0x028fd794;
				pWVar49 = pWStack_a8.__8__1.cam;
				pUVar68 = pWVar49.intact;
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pSVar76 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_23;
				if (pSVar76 == null) {
					if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
					}
					pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
					pSVar76 =  func_0x02600c80(System_Func<GameObject,_bool>_TypeInfo);
					in_x3 = 0x0;
					System_Func<object,_bool>.ctor(pSVar76,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_23__, 0x0);
					ppSVar19 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_23;
					*ppSVar19 = pSVar76;
					func_0x026009b8(ppSVar19,pSVar76);
				}
				bVar7 = System_Linq_Enumerable.All<object>(pUVar68, pSVar76, Method_System_Linq_Enumerable_All<GameObject>__);
			}
			else {
		code_r0x028fd794:
				bVar7 = false;
			}
			pWVar49 = pWStack_a8.__8__1.cam;
			fVar101 = UVar108.y - fVar101;
			if ((bVar7 & pWVar49._Broken_k__BackingField) == 0) {
		code_r0x028fd7e4:
				bVar6 = false;
			}
			else {
				bVar6 = UnityEngine_Renderer.get_enabled(pWVar49.led);
				if (bVar6) goto code_r0x028fd7e4;
				pWVar49 = pWStack_a8.__8__1.cam;
				pUVar71 = pWVar49.ledGlow;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Equality(pUVar71,null);
				if (!bVar6) {
					pWVar49 = pWStack_a8.__8__1.cam;
					pUVar20 = pWVar49.ledGlow;
					bVar6 = UnityEngine_Renderer.get_enabled(pUVar20);
					if (bVar6) goto code_r0x028fd7e4;
				}
				bVar6 = 0.06 < fVar101;
			}
			pSVar39 = func_0x02600adc(object___TypeInfo,4);
			pWVar49 = pWStack_a8.__8__1.cam;
			pSVar35 = Wardraft_Maps_CctvCamera.get_Label(pWVar49);
			if ((pSVar35 != null) && (lVar40 = func_0x02600b70(pSVar35,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[0] = pSVar35;
			func_0x026009b8(pSVar39.m_Items,pSVar35);
			uStack_110 = bVar7;
			pIVar33 = func_0x02600b74(bool_TypeInfo,&uStack_110);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[1] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 1,pIVar33);
			pSVar35 = "C. a bullet broke {0}: intact model swapped for the broken one ({1}): housing split, front half {2} {3:F2} m under the rear half, red light + glow off";
			pWVar49 = pWStack_a8.__8__1.cam;
			ppSVar1 = &"hangs from its cable";
			if (pWVar49._FrontFell_k__BackingField != false) {
				ppSVar1 = &"fell to the ground";
			}
			pSVar87 = *ppSVar1;
			if ((pSVar87 != null) && (lVar40 = func_0x02600b70(pSVar87,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[2] = pSVar87;
			func_0x026009b8(pSVar39.m_Items + 2,pSVar87);
			uStack_110 = SUB41(fVar101,0);
			bStack_10f = SUB41((uint)fVar101 >> 8,0);
			uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
			pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[3] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 3,pIVar33);
			pSVar35 = System_String.Format(pSVar35,pSVar39);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar6,pSVar35,in_x3);
			pWVar49 = pWStack_a8.__8__1.cam;
			if (pWStack_a8._sparks0_5__15 < pWVar49._SparkBursts_k__BackingField) {
				pUVar71 = pWVar49.smoke;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(pUVar71,null);
				if (!bVar7) goto code_r0x028fda9c;
				pWVar49 = pWStack_a8.__8__1.cam;
				pUVar37 = pWVar49.smoke;
				bVar7 = UnityEngine_ParticleSystem.get_isPlaying(pUVar37);
			}
			else {
		code_r0x028fda9c:
				bVar7 = false;
			}
			pWVar61 = pWStack_a8.__8__1.s;
			iVar11 = pWVar61.breakSparks;
			uStack_110 = SUB41(iVar11,0);
			bStack_10f = SUB41((uint)iVar11 >> 8,0);
			uStack_10e = (undefined2)((uint)iVar11 >> 0x10);
			pIVar33 = func_0x02600b74(int_TypeInfo,&uStack_110);
			pWVar49 = pWStack_a8.__8__1.cam;
			pUVar71 = pWVar49.smoke;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar71,null);
			pSVar35 = "C. a big spark burst ({0} sparks) + a smoke wisp from the open housing ({1})";
			if (bVar6) {
				pWVar49 = pWStack_a8.__8__1.cam;
				pUVar37 = pWVar49.smoke;
				uStack_110 = UnityEngine_ParticleSystem.get_isPlaying(pUVar37);
			}
			else {
				uStack_110 = false;
			}
			pIVar34 = func_0x02600b74(bool_TypeInfo,&uStack_110);
			pMVar50 = 0x0;
			pSVar35 = System_String.Format(pSVar35,pIVar33,pIVar34);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7,pSVar35,pMVar50);
			pSVar84 = pWStack_a8._camMons_5__17;
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
			}
			pSVar79 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_24;
			if (pSVar79 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar79 =  func_0x02600c80(System_Func<CctvMonitor,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar79,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_24__, 0x0);
				ppSVar21 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_24;
				*ppSVar21 = pSVar79;
				func_0x026009b8(ppSVar21,pSVar79);
			}
			bVar7 = System_Linq_Enumerable.All<object>(pSVar84, pSVar79, Method_System_Linq_Enumerable_All<CctvMonitor>__);
			if (bVar7) {
				bVar7 = iVar10 - pWStack_a8._rendersCam0_5__14 < 2;
			}
			else {
				bVar7 = false;
			}
			iVar11 = pWStack_a8._camMons_5__17._size;
			uStack_110 = SUB41(iVar11,0);
			bStack_10f = SUB41((uint)iVar11 >> 8,0);
			uStack_10e = (undefined2)((uint)iVar11 >> 0x10);
			pIVar33 = func_0x02600b74(int_TypeInfo,&uStack_110);
			pSVar84 = pWStack_a8._camMons_5__17;
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar87 = "C. its {0} monitors show static + 'CAM 1 - OFFLINE' (state {1}); its feed stopped ({2} renders since)";
			pSVar35 = ",";
			pSVar86 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_25;
			if (pSVar86 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar86 =  func_0x02600c80(System_Func<CctvMonitor,_int>_TypeInfo);
				System_Func<object,_int>.ctor(pSVar86,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_25__, 0x0);
				ppSVar27 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_25;
				*ppSVar27 = pSVar86;
				func_0x026009b8(ppSVar27,pSVar86);
			}
			pSVar31 =  FUN_03177aec(pSVar84,pSVar86,Method_System_Linq_Enumerable_Select<CctvMonitor,_int>__);
			pSVar35 = System_String.Join<int>(pSVar35,pSVar31,Method_System_String_Join<int>__);
			iVar10 = iVar10 - pWStack_a8._rendersCam0_5__14;
			uStack_110 = SUB41(iVar10,0);
			bStack_10f = SUB41((uint)iVar10 >> 8,0);
			uStack_10e = (undefined2)((uint)iVar10 >> 0x10);
			pIVar34 = func_0x02600b74(int_TypeInfo,&uStack_110);
			pSVar35 = System_String.Format(pSVar87,pIVar33,pSVar35,pIVar34);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7,pSVar35,pIVar34);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar39 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Knife>__);
			pUVar71 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar39, Method_System_Linq_Enumerable_FirstOrDefault<Knife>__);
			pSVar39 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<HandGrabber>__);
			x =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar39, Method_System_Linq_Enumerable_FirstOrDefault<HandGrabber>__);
			pWVar65 = pWStack_a8._cams_5__6;
			pWStack_a8.__8__1.c2 = pWVar65[1];
			func_0x026009b8();
			bVar7 = UnityEngine_Object.op_Inequality(pUVar71,null);
			if (bVar7) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar7) {
					pWVar49 = pWStack_a8.__8__1.c2;
					pUVar68 = pWVar49.intact;
					if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
					}
					pSVar76 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_36;
					if (pSVar76 == null) {
						if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
						}
						pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
						pSVar76 =  func_0x02600c80(System_Func<GameObject,_bool>_TypeInfo);
						System_Func<object,_bool>.ctor(pSVar76,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_36__, 0x0);
						ppSVar19 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_36;
						*ppSVar19 = pSVar76;
						func_0x026009b8(ppSVar19,pSVar76);
					}
					pUVar18 =  System_Linq_Enumerable.First<object>(pUVar68, pSVar76, Method_System_Linq_Enumerable_First<GameObject>__);
					pUVar36 = UnityEngine_GameObject.get_transform(pUVar18);
					pIVar33 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
					pIVar34 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
					uVar78 = 0;
					ppvVar88 = &pIVar33[2].monitor;
					ppvVar85 = &pIVar34[2].monitor;
					do {
						UVar108 = UnityEngine_Transform.get_position(pUVar36);
						UVar107 = UnityEngine_Transform.get_right(pUVar36);
						fVar102 = (float)(int)uVar78 * 0.03;
						fVar101 = fVar102 + 0.4;
						*(float *)&((ppvVar88 + -1)).klass = UVar108.x + fVar101 * UVar107.x;
						*(float *)((long)ppvVar88 + -4) = UVar108.y + fVar101 * UVar107.y;
						*(float *)ppvVar88 = UVar108.z + fVar101 * UVar107.z;
						UVar108 = UnityEngine_Transform.get_position(pUVar36);
						UVar107 = UnityEngine_Transform.get_right(pUVar36);
						fVar102 = 0.2 - fVar102;
						uVar78 = uVar78 + 1;
						*(float *)&((ppvVar85 + -1)).klass = UVar108.x - fVar102 * UVar107.x;
						*(float *)((long)ppvVar85 + -4) = UVar108.y - fVar102 * UVar107.y;
						*(float *)ppvVar85 = UVar108.z - fVar102 * UVar107.z;
						handle = Wardraft_Weapons_Knife_var;
						ppvVar88 = (void **)((long)ppvVar88 + 0xc);
						ppvVar85 = (void **)((long)ppvVar85 + 0xc);
					} while (uVar78 != 4);
					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
					__this_01 = System_Type.GetMethod(__this_00,"FindHits",0x24);
					pSVar39 = func_0x02600adc(object___TypeInfo,4);
					lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class);
					if (lVar40 == 0) {
						uVar48 = func_0x02600cac();
						FUN_02600b5c(uVar48,0);
					}
					pSVar39[0] = pIVar33;
					func_0x026009b8(pSVar39.m_Items,pIVar33);
					lVar40 = func_0x02600b70(pIVar34,(((pSVar39.obj).klass)._1).element_class);
					if (lVar40 == 0) {
						uVar48 = func_0x02600cac();
						FUN_02600b5c(uVar48,0);
					}
					pSVar39[1] = pIVar34;
					func_0x026009b8(pSVar39.m_Items + 1,pIVar34);
					UVar108 = UnityEngine_Transform.get_right(pUVar36);
					fVar101 = -UVar108.x;
					fStack_10c = -UVar108.y;
					fStack_108 = -UVar108.z;
					uStack_110 = SUB41(fVar101,0);
					bStack_10f = SUB41((uint)fVar101 >> 8,0);
					uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
					pIVar33 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_110);
					pSVar39[2] = pIVar33;
					func_0x026009b8(pSVar39.m_Items + 2,pIVar33);
					pSVar39[3] = x;
					func_0x026009b8(pSVar39.m_Items + 3,x);
					System_Reflection_MethodBase.Invoke(__this_01,pUVar71,pSVar39);
					pWStack_a8.__2__current = 0x0;
					func_0x026009b8(&pWStack_a8.__2__current,0);
					iVar10 = 0xe;
					break;
				}
			}
			Wardraft_Dev_CctvSelfTest.Check(__this_08,false,"E. knife setup",pIVar34);
			goto code_r0x028fe1cc;
		case 0xe:
			pWStack_a8.__1__state = -1;
			pWVar49 = pWStack_a8.__8__1.c2;
			bVar7 = pWVar49._Broken_k__BackingField;
			pSVar35 = Wardraft_Maps_CctvCamera.get_Label(pWVar49);
			pWVar49 = pWStack_a8.__8__1.c2;
			uStack_110 = pWVar49._Broken_k__BackingField;
			pIVar33 = func_0x02600b74(bool_TypeInfo,&uStack_110);
			pMVar50 = 0x0;
			pSVar35 = System_String.Format("E. a held knife slash through {0} breaks it ({1})",pSVar35,pIVar33);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7 != false,pSVar35,pMVar50);
		code_r0x028fe1cc:
			pSVar56 = pWStack_a8._poles_5__7;
			pWVar53 = pWStack_a8.__8__1;
			if (pSVar56._size < 1) {
				pWVar65 = pWStack_a8._cams_5__6;
				pWVar49 = pWVar65[2];
			}
			else {
				pWVar49 =  System_Collections_Generic_List<object>.get_Item(pSVar56,0,  Method_System_Collections_Generic_List<CctvCamera>_get_Item__);
			}
			ppWVar64 = &pWVar53.c3;
			*ppWVar64 = pWVar49;
			func_0x026009b8(ppWVar64);
			pWVar53 = pWStack_a8.__8__1;
			pUVar36 = pWVar53.c3.view;
			UVar108 = UnityEngine_Transform.get_position(pUVar36);
			pWVar49 = pWStack_a8.__8__1.c3;
			pUVar36 = pWVar49.view;
			UVar107 = UnityEngine_Transform.get_forward(pUVar36);
			fVar103 = UVar107.z;
			fVar102 = UVar107.y;
			fVar101 = UVar107.x;
			pUVar58 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar99 = (pUVar58.upVector).x;
			fVar105 = (pUVar58.upVector).y;
			fVar104 = (pUVar58.upVector).z;
			fVar91 = fVar104 * fVar104 + fVar99 * fVar99 + fVar105 * fVar105;
			if (UnityEngine_Mathf.Epsilon <= fVar91) {
				fVar94 = fVar103 * fVar104 + fVar101 * fVar99 + fVar102 * fVar105;
				fVar101 = fVar101 - (fVar99 * fVar94) / fVar91;
				fVar102 = fVar102 - (fVar105 * fVar94) / fVar91;
				fVar103 = fVar103 - (fVar104 * fVar94) / fVar91;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar99 = SQRT(fVar103 * fVar103 + fVar101 * fVar101 + fVar102 * fVar102);
			if (fVar99 <= 1e-05) {
				pUVar58 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar101 = (pUVar58.zeroVector).x;
				fVar102 = (pUVar58.zeroVector).y;
				fVar103 = (pUVar58.zeroVector).z;
			}
			else {
				fVar101 = fVar101 / fVar99;
				fVar102 = fVar102 / fVar99;
				fVar103 = fVar103 / fVar99;
			}
			(pWVar53.below).x = UVar108.x + fVar101 * 3.0;
			(pWVar53.below).y = UVar108.y + fVar102 * 3.0;
			(pWVar53.below).z = UVar108.z + fVar103 * 3.0;
			pWVar53 = pWStack_a8.__8__1;
			(pWVar53.below).y = (pWVar53.A).groundY + 0.4;
			if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar53 = pWStack_a8.__8__1;
			source_01 = Wardraft_Combat_SpawnPoint.All;
			pSVar28 = func_0x02600c80(System_Func<SpawnPoint,_float>_TypeInfo);
			System_Func<object,_float>.ctor(pSVar28,pWVar53, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0_<RunAll>b__26__, 0x0);
			source = System_Linq_Enumerable.OrderByDescending<object,_float>(source_01, pSVar28,  Method_System_Linq_Enumerable_OrderByDescending<SpawnPoint,_float>__);
			__this_02 =  System_Linq_Enumerable.First<object>(source, Method_System_Linq_Enumerable_First<SpawnPoint>__);
			pGVar72 = pWStack_a8._loco_5__4;
			pUVar36 = UnityEngine_Component.get_transform(__this_02);
			UVar108 = UnityEngine_Transform.get_position(pUVar36);
			pUVar58 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar103 = (pUVar58.upVector).x;
			fVar102 = (pUVar58.upVector).y;
			fVar101 = (pUVar58.upVector).z;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			headPosition.x = UVar108.x + fVar103 * 1.6;
			headPosition.y = UVar108.y + fVar102 * 1.6;
			headPosition.z = UVar108.z + fVar101 * 1.6;
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar72,headPosition,0.0);
			pIVar33 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar33,0.3);
			pWStack_a8.__2__current = pIVar33;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar33);
			iVar10 = 0xf;
			break;
		case 0xf:
			pWStack_a8.__1__state = -1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar108 = pWStack_a8.__8__1.below;
			pWVar63 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar26 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			iVar10 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar26);
			Wardraft_Combat_CombatNetwork.Explode(pWVar63,UVar108,iVar10,0xea61);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 0x10;
			break;
		case 0x10:
			pWVar53 = pWStack_a8.__8__1;
			pWStack_a8.__1__state = -1;
			pWVar49 = pWVar53.c3;
			bVar7 = pWVar49._Broken_k__BackingField;
			fVar101 = (pWVar53.below).x;
			fVar102 = (pWVar53.below).y;
			fVar103 = (pWVar53.below).z;
			UVar108 = UnityEngine_Transform.get_position(pWVar49.view);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar101 = fVar101 - UVar108.x;
			fVar102 = fVar102 - UVar108.y;
			fVar103 = fVar103 - UVar108.z;
			fVar101 = SQRT(fVar103 * fVar103 + fVar101 * fVar101 + fVar102 * fVar102);
			uStack_110 = SUB41(fVar101,0);
			bStack_10f = SUB41((uint)fVar101 >> 8,0);
			uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
			pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
			pWVar49 = pWStack_a8.__8__1.c3;
			pSVar35 = Wardraft_Maps_CctvCamera.get_Label(pWVar49);
			pWVar49 = pWStack_a8.__8__1.c3;
			fStack_e4 = (float)CONCAT31(fStack_e4._1_3_,pWVar49._Broken_k__BackingField);
			pIVar34 = func_0x02600b74(bool_TypeInfo,&fStack_e4);
			pSVar35 = System_String.Format("E. a grenade {0:F1} m from {1} (line of sight) breaks it ({2})",pIVar33,pSVar35,pIVar34);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7 != false,pSVar35,pIVar34);
			pWVar49 = pWStack_a8.__8__1.c3;
			pWStack_a8._py0_5__18 = pWVar49._PanYaw_k__BackingField;
			pIVar33 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar33,1.0);
			pWStack_a8.__2__current = pIVar33;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar33);
			iVar10 = 0x11;
			break;
		case 0x11:
			pWVar53 = pWStack_a8.__8__1;
			pWStack_a8.__1__state = -1;
			pWVar49 = pWVar53.c3;
			fVar101 = pWVar49._PanYaw_k__BackingField;
			if (0.01 <= ABS(fVar101 - pWStack_a8._py0_5__18)) {
				bVar7 = false;
			}
			else {
				fVar102 = Wardraft_Maps_CctvCamera.PanAt(pWVar49,(double)pWVar49._BrokenAtMs_k__BackingField / 1000.0);
				bVar7 = ABS(fVar101 - fVar102) < 0.01;
				pWVar53 = pWStack_a8.__8__1;
			}
			fVar101 = pWVar53.c3._PanYaw_k__BackingField;
			uStack_110 = SUB41(fVar101,0);
			bStack_10f = SUB41((uint)fVar101 >> 8,0);
			uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
			pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
			pSVar35 = System_String.Format("E. the broken pole camera stopped panning (at {0:F1} deg = its angle at the break time, the same on every machine)",pIVar33);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7,pSVar35,in_x3);
			pWVar65 = pWStack_a8._cams_5__6;
			pWVar53 = pWStack_a8.__8__1;
			pSVar25 = func_0x02600c80(System_Func<CctvCamera,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar25,pWVar53, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c__DisplayClass17_0_<RunAll>b__27__, 0x0);
			pWVar49 =  System_Linq_Enumerable.First<object>(pWVar65, pSVar25, Method_System_Linq_Enumerable_First<CctvCamera>__);
			pWStack_a8._c4_5__19 = pWVar49;
			func_0x026009b8();
			pUVar36 = pWStack_a8._c4_5__19.view;
			UVar108 = UnityEngine_Transform.get_position(pUVar36);
			pUVar58 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar90 = (pUVar58.upVector).x;
			uVar93 = (pUVar58.upVector).y;
			fVar101 = (pUVar58.upVector).z;
			(pWStack_a8._hidden_5__20).x = UVar108.x + (float)uVar90 * 60.0;
			(pWStack_a8._hidden_5__20).y = UVar108.y + (float)uVar93 * 60.0;
			(pWStack_a8._hidden_5__20).z = UVar108.z + fVar101 * 60.0;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				cVar51 = cRam0000000005e09136;
			}
			else {
				cVar51 = '\x01';
			}
			pWVar63 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			UVar108 = pWStack_a8._hidden_5__20;
			if (cVar51 == '\0') {
				func_0x02600a0c(&Wardraft_Combat_CombatNetwork_TypeInfo);
				cRam0000000005e09136 = '\x01';
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar26 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			iVar10 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar26);
			Wardraft_Combat_CombatNetwork.Explode(pWVar63,UVar108,iVar10,0xea62);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 0x12;
			break;
		case 0x12:
			pWVar49 = pWStack_a8._c4_5__19;
			pWStack_a8.__1__state = -1;
			bVar7 = pWVar49._Broken_k__BackingField;
			fVar101 = (pWStack_a8._hidden_5__20).x;
			fVar102 = (pWStack_a8._hidden_5__20).y;
			fVar103 = (pWStack_a8._hidden_5__20).z;
			UVar108 = UnityEngine_Transform.get_position(pWVar49.view);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar101 = fVar101 - UVar108.x;
			fVar102 = fVar102 - UVar108.y;
			fVar103 = fVar103 - UVar108.z;
			fVar101 = SQRT(fVar103 * fVar103 + fVar101 * fVar101 + fVar102 * fVar102);
			uStack_110 = SUB41(fVar101,0);
			bStack_10f = SUB41((uint)fVar101 >> 8,0);
			uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
			pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
			pSVar35 = Wardraft_Maps_CctvCamera.get_Label(pWStack_a8._c4_5__19);
			fStack_e4 = (float)(CONCAT31(fStack_e4._1_3_,pWStack_a8._c4_5__19._Broken_k__BackingField) ^ 1);
			pIVar34 = func_0x02600b74(bool_TypeInfo,&fStack_e4);
			pSVar35 = System_String.Format("E. a grenade out of range ({0:F0} m) leaves {1} working ({2})",pIVar33,pSVar35,pIVar34);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7 == false,pSVar35,pIVar34);
			pGVar72 = pWStack_a8._loco_5__4;
			UVar108 = pWStack_a8._inRoom_5__10;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar72,UVar108,0.0);
			pWVar49 = pWStack_a8.__8__1.cam;
			pWStack_a8._sparksMid_5__21 = pWVar49._SparkBursts_k__BackingField;
			pWStack_a8._tRep_5__22 = -1.0;
			goto code_r0x028fc874;
		case 0x13:
			pWStack_a8.__1__state = -1;
		code_r0x028fc874:
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar10 = Wardraft_Maps_MapEvents.get_NowMs();
			pWVar61 = pWStack_a8.__8__1.s;
			iVar11 = pWStack_a8._brokeAt_5__16;
			fVar101 = pWVar61.repairSeconds;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar101 = (fVar101 + 3.0) * 1000.0;
			dVar100 = (double)fVar101;
			dVar92 = (double)func_0x05699b50(dVar100,&uStack_110);
			if (0.0 <= fVar101) {
				if (dVar92 == 0.5) {
					dVar92 = 1.0;
					goto code_r0x028fc944;
				}
				dVar100 = (double)(long)(dVar100 + 0.5);
			}
			else if (dVar92 == -0.5) {
				dVar92 = -1.0;
		code_r0x028fc944:
				dVar100 = (double)CONCAT44(fStack_10c,CONCAT22(uStack_10e,CONCAT11(bStack_10f,uStack_110)));
				if (((long)dVar100 & 1U) != 0) {
					dVar100 = dVar100 + dVar92;
				}
			}
			else {
				dVar100 = (double)(long)(dVar100 + -0.5);
			}
			iVar3 = -0x80000000;
			if (dVar100 != INFINITY) {
				iVar3 = (int)dVar100;
			}
			pWVar53 = pWStack_a8.__8__1;
			if (iVar10 < iVar3 + iVar11) {
				if (pWVar53.cam._Broken_k__BackingField != false) {
					pWStack_a8.__2__current = 0x0;
					func_0x026009b8(&pWStack_a8.__2__current,0);
					iVar10 = 0x13;
					break;
				}
			}
			else if (pWVar53 == null) {
				ThrowNullReferenceException();
			}
			if (pWVar53.cam._Broken_k__BackingField == false) {
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar10 = Wardraft_Maps_MapEvents.get_NowMs();
				pWVar53 = pWStack_a8.__8__1;
				pWStack_a8._tRep_5__22 = (float)(iVar10 - pWStack_a8._brokeAt_5__16) / 1000.0;
			}
			pWStack_a8._sparkBursts_5__23 = pWVar53.cam._SparkBursts_k__BackingField - pWStack_a8._sparksMid_5__21;
			pIVar33 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar33,0.6);
			pWStack_a8.__2__current = pIVar33;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar33);
			iVar10 = 0x14;
			break;
		case 0x14:
			pWStack_a8.__1__state = -1;
			pWVar61 = pWStack_a8.__8__1.s;
			iVar10 = pWStack_a8._sparkBursts_5__23;
			fVar102 = pWVar61.repairSeconds;
			fVar101 = (pWVar61.sparkInterval).y;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = pWStack_a8._sparkBursts_5__23;
			fVar101 = (fVar102 + -10.0) / fVar101;
			iVar11 = -0x80000000;
			if ((float)(int)fVar101 != INFINITY) {
				iVar11 = (int)fVar101;
			}
			uStack_110 = SUB41(iVar3,0);
			bStack_10f = SUB41((uint)iVar3 >> 8,0);
			uStack_10e = (undefined2)((uint)iVar3 >> 0x10);
			pIVar33 = func_0x02600b74(int_TypeInfo,&uStack_110);
			pWVar61 = pWStack_a8.__8__1.s;
			fStack_e4 = (pWVar61.sparkInterval).x;
			pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_e4);
			pWVar61 = pWStack_a8.__8__1.s;
			fStack_e8 = (pWVar61.sparkInterval).y;
			in_x3 = func_0x02600b74(float_TypeInfo,&fStack_e8);
			pSVar35 = System_String.Format("D. small random spark bursts the whole time it was broken: {0} (every {1:F1}-{2:F1} s)",pIVar33,pIVar34,in_x3);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,iVar11 <= iVar10,pSVar35,in_x3);
			pWVar49 = pWStack_a8.__8__1.cam;
			pUVar18 = pWVar49.broken;
			bVar7 = UnityEngine_GameObject.get_activeSelf(pUVar18);
			if (bVar7) {
		code_r0x028fcc74:
				bVar7 = false;
			}
			else {
				pWVar49 = pWStack_a8.__8__1.cam;
				pUVar68 = pWVar49.intact;
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pSVar76 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_28;
				if (pSVar76 == null) {
					if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
					}
					pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
					pSVar76 =  func_0x02600c80(System_Func<GameObject,_bool>_TypeInfo);
					in_x3 = 0x0;
					System_Func<object,_bool>.ctor(pSVar76,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_28__, 0x0);
					ppSVar19 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_28;
					*ppSVar19 = pSVar76;
					func_0x026009b8(ppSVar19,pSVar76);
				}
				bVar7 = System_Linq_Enumerable.All<object>(pUVar68, pSVar76, Method_System_Linq_Enumerable_All<GameObject>__);
				if (!bVar7) goto code_r0x028fcc74;
				pWVar49 = pWStack_a8.__8__1.cam;
				pUVar36 = pWVar49.frontHalf;
				pUVar36 = UnityEngine_Transform.get_parent(pUVar36);
				pWVar49 = pWStack_a8.__8__1.cam;
				y = pWVar49.hinge;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Equality(pUVar36,y);
			}
			pWVar53 = pWStack_a8.__8__1;
			fVar101 = pWVar53.s.repairSeconds;
			if (59.9 <= fVar101) {
				if ((pWStack_a8._tRep_5__22 <= fVar101 + -0.2) || (fVar101 + 0.5 <= pWStack_a8._tRep_5__22))
				{
					bVar8 = 0;
				}
				else {
					bVar8 = pWVar53.cam._Broken_k__BackingField ^ 1;
				}
			}
			else {
				bVar8 = 0;
			}
			pSVar39 = func_0x02600adc(object___TypeInfo,6);
			pWVar49 = pWStack_a8.__8__1.cam;
			pSVar35 = Wardraft_Maps_CctvCamera.get_Label(pWVar49);
			if ((pSVar35 != null) && (lVar40 = func_0x02600b70(pSVar35,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[0] = pSVar35;
			func_0x026009b8(pSVar39.m_Items,pSVar35);
			fVar101 = pWStack_a8._tRep_5__22;
			uStack_110 = SUB41(fVar101,0);
			bStack_10f = SUB41((uint)fVar101 >> 8,0);
			uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
			pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[1] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 1,pIVar33);
			pWVar61 = pWStack_a8.__8__1.s;
			fStack_e4 = (float)pWVar61.repairMode;
			pIVar33 = func_0x02600b74(Wardraft_Maps_CctvRepairMode_TypeInfo,&fStack_e4);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[2] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 2,pIVar33);
			pWVar61 = pWStack_a8.__8__1.s;
			fStack_e8 = pWVar61.repairSeconds;
			pIVar33 = func_0x02600b74(float_TypeInfo,&fStack_e8);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[3] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 3,pIVar33);
			fStack_ec = (float)CONCAT31(fStack_ec._1_3_,bVar7);
			pIVar33 = func_0x02600b74(bool_TypeInfo,&fStack_ec);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[4] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 4,pIVar33);
			pSVar84 = pWStack_a8._camMons_5__17;
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar87 = "D. {0} repaired itself {1:F2} s after it broke (setting {2} {3} s): the intact model is back ({4}), feed state {5}";
			pSVar35 = ",";
			pSVar86 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_29;
			if (pSVar86 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar86 =  func_0x02600c80(System_Func<CctvMonitor,_int>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_int>.ctor(pSVar86,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_29__, 0x0);
				ppSVar27 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_29;
				*ppSVar27 = pSVar86;
				func_0x026009b8(ppSVar27,pSVar86);
			}
			pSVar31 =  FUN_03177aec(pSVar84,pSVar86,Method_System_Linq_Enumerable_Select<CctvMonitor,_int>__);
			pSVar35 = System_String.Join<int>(pSVar35,pSVar31,Method_System_String_Join<int>__);
			if ((pSVar35 != null) && (lVar40 = func_0x02600b70(pSVar35,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[5] = pSVar35;
			func_0x026009b8(pSVar39.m_Items + 5,pSVar35);
			pSVar35 = System_String.Format(pSVar87,pSVar39);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,(bool)(bVar8 & bVar7),pSVar35,in_x3);
			pSVar84 = pWStack_a8._camMons_5__17;
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
			}
			pSVar79 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_30;
			if (pSVar79 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar79 =  func_0x02600c80(System_Func<CctvMonitor,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(pSVar79,pWVar81, (longlong)Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_30__, 0x0);
				ppSVar21 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_30;
				*ppSVar21 = pSVar79;
				func_0x026009b8(ppSVar21,pSVar79);
			}
			bVar7 = System_Linq_Enumerable.All<object>(pSVar84, pSVar79, Method_System_Linq_Enumerable_All<CctvMonitor>__);
			if (bVar7) {
				pWVar49 = pWStack_a8.__8__1.cam;
				if (pWVar49._Repairs_k__BackingField < 1) {
					bVar7 = false;
				}
				else {
					pUVar71 = pWVar49.smoke;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Equality(pUVar71,null);
					if (bVar7) {
						bVar7 = true;
					}
					else {
						pWVar49 = pWStack_a8.__8__1.cam;
						pUVar37 = pWVar49.smoke;
						bVar8 = FUN_054a33e4(pUVar37,0);
						bVar7 = (bool)(~bVar8 & 1);
					}
				}
			}
			else {
				bVar7 = false;
			}
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7,"D. its monitors show the live feed again, no more smoke",in_x3);
			pWStack_a8._blinked_5__24 = false;
			pWStack_a8._glowed_5__25 = false;
			fVar101 = UnityEngine_Time.get_time();
			pWStack_a8._tb_5__26 = fVar101;
			goto code_r0x028ff7f0;
		case 0x15:
			pWStack_a8.__1__state = -1;
			pWVar49 = pWStack_a8.__8__1.cam;
			pUVar20 = pWVar49.led;
			bVar7 = pWStack_a8._blinked_5__24;
			bVar6 = UnityEngine_Renderer.get_enabled(pUVar20);
			pWStack_a8._blinked_5__24 = (bool)(bVar7 | bVar6);
			pWVar49 = pWStack_a8.__8__1.cam;
			bVar7 = pWStack_a8._glowed_5__25;
			pUVar71 = pWVar49.ledGlow;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Equality(pUVar71,null);
			pWVar5 = pWStack_a8;
			if (bVar6) {
				bVar6 = true;
			}
			else {
				pWVar49 = pWStack_a8.__8__1.cam;
				pUVar20 = pWVar49.ledGlow;
				bVar6 = UnityEngine_Renderer.get_enabled(pUVar20);
			}
			pWVar5._glowed_5__25 = (bool)(bVar6 | bVar7);
		code_r0x028ff7f0:
			if ((pWStack_a8._glowed_5__25 & pWStack_a8._blinked_5__24) == 0) {
				fVar101 = UnityEngine_Time.get_time();
				pWVar61 = pWStack_a8.__8__1.s;
				fVar102 = pWVar61.blinkPeriod;
				if (fVar101 - pWStack_a8._tb_5__26 < fVar102 + fVar102 + 0.2) {
					pWStack_a8.__2__current = 0x0;
					func_0x026009b8(&pWStack_a8.__2__current,0);
					iVar10 = 0x15;
					break;
				}
			}
			Wardraft_Dev_CctvSelfTest.Check(__this_08,(bool)(pWStack_a8._blinked_5__24 & pWStack_a8._glowed_5__25), "D. the red light + its glow blink again",in_x3);
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWStack_a8._keepT_5__27 = Wardraft_Maps_MapEvents.Transport;
			func_0x026009b8();
			auVar111 = func_0x02600c80(Wardraft_Dev_CctvSelfTest_FakeNet_TypeInfo);
			pWVar38 = auVar111._0_8_;
			Wardraft_Dev_CctvSelfTest_FakeNet.ctor(pWVar38,auVar111._8_8_);
			pWStack_a8._fake_5__28 = pWVar38;
			func_0x026009b8(&pWStack_a8._fake_5__28,pWVar38);
			Wardraft_Maps_MapEvents.Transport = pWStack_a8._fake_5__28;
			func_0x026009b8(Wardraft_Maps_MapEvents_TypeInfo.static_fields);
			pWVar65 = pWStack_a8._cams_5__6;
			pWStack_a8.__1__state = -3;
			pWVar49 = pWVar65[3];
			if (pWVar49._Broken_k__BackingField != false) {
				pWVar82 = pWStack_a8._mb_5__2;
				Wardraft_Maps_MapBreakables.TestSetCamera(pWVar82,pWVar49,false,0,0,UnityEngine_Vector3.zeroVector, false);
			}
			pWVar82 = pWStack_a8._mb_5__2;
			Wardraft_Maps_MapBreakables.BreakCameraLocal(pWVar82,pWVar49,UnityEngine_Vector3.downVector,0);
			fVar101 = (float)pWVar49._BrokenAtMs_k__BackingField;
			bVar7 = pWVar49._FrontFell_k__BackingField;
			pSVar70 = pWStack_a8._fake_5__28.sent;
			if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
			}
			pSVar80 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_37;
			if (pSVar80 == null) {
				if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
				}
				pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
				pSVar80 =  func_0x02600c80(System_Func<ValueTuple<MapEventCode,_byte[],_int>,_bool>_TypeInfo);
				FUN_04606d70(pSVar80,pWVar81,Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_37__,0);
				ppSVar32 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_37;
				*ppSVar32 = pSVar80;
				func_0x026009b8(ppSVar32,pSVar80);
			}
			FUN_0316f604(&uStack_110,pSVar70,pSVar80, Method_System_Linq_Enumerable_LastOrDefault<ValueTuple<MapEventCode,_byte[],_int>>__);
			pSVar41 = CONCAT44(fStack_104,fStack_108);
			pWVar82 = pWStack_a8._mb_5__2;
			Wardraft_Maps_MapBreakables.TestSetCamera(pWVar82,pWVar49,false,0,0,UnityEngine_Vector3.zeroVector, false);
			method_02 = pSVar41;
			Wardraft_Maps_MapBreakables.OnMessage(pWStack_a8._mb_5__2,2,0xac,pSVar41);
			if (pSVar41 == null) {
				bVar6 = false;
				pWVar66 = 0x0;
				__this_10 = __this_08;
			}
			else {
				pWVar66 = __this_08;
				if (pWVar49._Broken_k__BackingField == false) {
					bVar6 = false;
					__this_10 = 0x0;
				}
				else if ((float)pWVar49._BrokenAtMs_k__BackingField == fVar101) {
					bVar6 = UnityEngine_GameObject.get_activeSelf(pWVar49.broken);
					if (bVar6) {
						bVar6 = (bVar7 != false) != (pWVar49._FrontFell_k__BackingField == false);
						__this_10 = 0x0;
					}
					else {
						bVar6 = false;
						__this_10 = 0x0;
					}
				}
				else {
					bVar6 = false;
					__this_10 = 0x0;
				}
			}
			pSVar39 = func_0x02600adc(object___TypeInfo,4);
			pSVar35 = "F. the receiver shows the same break ({0} bytes; broken at {1} = {2}, the same broken model: front half {3})";
			if (pSVar41 == null) {
				uVar48 = 0;
				bVar6 = false;
			}
			else {
				uStack_110 = false;
				bStack_10f = false;
				uStack_10e = 0;
				fStack_10c = 0.0;
				System_Nullable<int>.ctor(&uStack_110,(int)pSVar41.Length, Method_System_Nullable<int>__ctor__);
				uVar48 = CONCAT44(fStack_10c,CONCAT22(uStack_10e,CONCAT11(bStack_10f,uStack_110)));
				__this_10 = pWVar66;
			}
			uStack_110 = SUB81(uVar48,0);
			bStack_10f = SUB81((ulong)uVar48 >> 8,0);
			uStack_10e = (undefined2)((ulong)uVar48 >> 0x10);
			fStack_10c = (float)((ulong)uVar48 >> 0x20);
			pIVar33 = func_0x02600b74(System_Nullable<int>_TypeInfo,&uStack_110);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[0] = pIVar33;
			func_0x026009b8(pSVar39.m_Items,pIVar33);
			fStack_e4 = (float)pWVar49._BrokenAtMs_k__BackingField;
			pIVar33 = func_0x02600b74(int_TypeInfo,&fStack_e4);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[1] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 1,pIVar33);
			fStack_e8 = fVar101;
			pIVar33 = func_0x02600b74(int_TypeInfo,&fStack_e8);
			if ((pIVar33 != null) && (lVar40 = func_0x02600b70(pIVar33,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[2] = pIVar33;
			func_0x026009b8(pSVar39.m_Items + 2,pIVar33);
			ppSVar1 = &"fell";
			if (bVar7 == false) {
				ppSVar1 = &"hangs";
			}
			pSVar87 = *ppSVar1;
			if ((pSVar87 != null) && (lVar40 = func_0x02600b70(pSVar87,(((pSVar39.obj).klass)._1).element_class), lVar40 == 0))
			{
				uVar48 = func_0x02600cac();
				FUN_02600b5c(uVar48,0);
			}
			pSVar39[3] = pSVar87;
			func_0x026009b8(pSVar39.m_Items + 3,pSVar87);
			pSVar35 = System_String.Format(pSVar35,pSVar39);
			Wardraft_Dev_CctvSelfTest.Check(__this_10,bVar6,pSVar35,method_02);
			pSVar41 = Wardraft_Maps_MapBreakables.TestSnapshot(pWStack_a8._mb_5__2);
			pWVar82 = pWStack_a8._mb_5__2;
			Wardraft_Maps_MapBreakables.TestSetCamera(pWVar82,pWVar49,false,0,0,UnityEngine_Vector3.zeroVector, false);
			Wardraft_Maps_MapBreakables.OnMessage(pWStack_a8._mb_5__2,1,0xae,pSVar41);
			if (pWVar49._Broken_k__BackingField == false) {
				bVar7 = false;
			}
			else {
				bVar7 = UnityEngine_GameObject.get_activeSelf(pWVar49.broken);
				if (bVar7) {
					iVar10 = Wardraft_Maps_CctvCamera.RepairAtMs(pWVar49,pWStack_a8.__8__1.s);
					pWVar61 = pWStack_a8.__8__1.s;
					fVar102 = pWVar61.repairSeconds;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar102 = fVar102 * 1000.0;
					dVar100 = (double)fVar102;
					dVar92 = (double)func_0x05699b50(dVar100,&uStack_110);
					if (0.0 <= fVar102) {
						if (dVar92 == 0.5) {
							dVar92 = 1.0;
							goto code_r0x028fff08;
						}
						dVar100 = (double)(long)(dVar100 + 0.5);
					}
					else if (dVar92 == -0.5) {
						dVar92 = -1.0;
		code_r0x028fff08:
						dVar100 = (double)CONCAT44(fStack_10c,CONCAT22(uStack_10e,CONCAT11(bStack_10f,uStack_110)));
						if (((long)dVar100 & 1U) != 0) {
							dVar100 = dVar100 + dVar92;
						}
					}
					else {
						dVar100 = (double)(long)(dVar100 + -0.5);
					}
					iVar11 = -0x80000000;
					if (dVar100 != INFINITY) {
						iVar11 = (int)dVar100;
					}
					bVar7 = iVar10 == iVar11 + (int)fVar101;
				}
				else {
					bVar7 = false;
				}
			}
			pSVar35 = Wardraft_Maps_CctvCamera.get_Label(pWVar49);
			iVar10 = Wardraft_Maps_CctvCamera.RepairAtMs(pWVar49,pWStack_a8.__8__1.s);
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar11 = Wardraft_Maps_MapEvents.get_NowMs();
			fVar101 = (float)(iVar10 - iVar11) / 1000.0;
			uStack_110 = SUB41(fVar101,0);
			bStack_10f = SUB41((uint)fVar101 >> 8,0);
			uStack_10e = (undefined2)((uint)fVar101 >> 0x10);
			pIVar33 = func_0x02600b74(float_TypeInfo,&uStack_110);
			pMVar50 = 0x0;
			pSVar35 = System_String.Format("F. late joiner: {0} shown broken (broken model) from the snapshot, repairs at the same moment ({1:F1} s left)",pSVar35,pIVar33);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar7,pSVar35,pMVar50);
			pWVar61 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<CctvSettings>__);
			pWVar61.repairMode = 1;
			pWVar61.repairSeconds = 1.0;
			Wardraft_Maps_CctvSettings.Override = pWVar61;
			func_0x026009b8();
			pWVar65 = pWStack_a8._cams_5__6;
			pWStack_a8._pc_5__29 = pWVar65[0];
			func_0x026009b8();
			pWVar82 = pWStack_a8._mb_5__2;
			pWVar49 = pWStack_a8._pc_5__29;
			Wardraft_Maps_MapBreakables.BreakCameraLocal(pWVar82,pWVar49,UnityEngine_Vector3.downVector,4);
			pIVar33 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar33,1.6);
			pWStack_a8.__2__current = pIVar33;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar33);
			iVar10 = 0x16;
			break;
		case 0x16:
			pWVar49 = pWStack_a8._pc_5__29;
			pWStack_a8.__1__state = -3;
			bVar7 = pWVar49._Broken_k__BackingField;
			Wardraft_Maps_MapBreakables.RepairCamera(pWStack_a8._mb_5__2,pWVar49);
			if (bVar7 == false) {
				bVar6 = false;
			}
			else {
				if (pWStack_a8._pc_5__29._Broken_k__BackingField == false) {
					pSVar70 = pWStack_a8._fake_5__28.sent;
					if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
					}
					pSVar80 = Wardraft_Dev_CctvSelfTest_<>c.__9__17_38;
					if (pSVar80 == null) {
						if ((Wardraft_Dev_CctvSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_CctvSelfTest_<>c_TypeInfo);
						}
						pWVar81 = Wardraft_Dev_CctvSelfTest_<>c.__9;
						pSVar80 =  func_0x02600c80(System_Func<ValueTuple<MapEventCode,_byte[],_int>,_bool>_TypeInfo);
						FUN_04606d70(pSVar80,pWVar81,Method_Wardraft_Dev_CctvSelfTest_<>c_<RunAll>b__17_38__,0);
						ppSVar32 = &Wardraft_Dev_CctvSelfTest_<>c.__9__17_38;
						*ppSVar32 = pSVar80;
						func_0x026009b8(ppSVar32,pSVar80);
					}
					iVar10 = FUN_0316799c(pSVar70,pSVar80, Method_System_Linq_Enumerable_Count<ValueTuple<MapEventCode,_byte[],_int>>__);
					bVar6 = 2 < iVar10;
				}
				else {
					bVar6 = false;
				}
			}
			uStack_110 = bVar7;
			pIVar33 = func_0x02600b74(bool_TypeInfo,&uStack_110);
			fStack_e4 = (float)(CONCAT31(fStack_e4._1_3_,pWStack_a8._pc_5__29._Broken_k__BackingField) ^ 1);
			pIVar34 = func_0x02600b74(bool_TypeInfo,&fStack_e4);
			pMVar50 = 0x0;
			pSVar35 = System_String.Format("F. data-driven: Manual mode = no repair by itself ({0}); RepairCamera() fixes it and tells everybody ({1})",pIVar33,pIVar34);
			Wardraft_Dev_CctvSelfTest.Check(__this_08,bVar6,pSVar35,pMVar50);
			pWStack_a8._pc_5__29 = 0x0;
			func_0x026009b8(&pWStack_a8._pc_5__29,0);
			Wardraft_Dev_CctvSelfTest_<RunAll>d__17.<>m__Finally1(pWStack_a8,method_01);
			pWVar65 = pWStack_a8._cams_5__6;
			uVar9 = (uint)pWVar65.Length;
			if (0 < (int)uVar9) {
				uVar83 = 0;
				do {
					pWVar49 = pWVar65[(int)uVar83];
					if (pWVar49._Broken_k__BackingField != false) {
						pWVar82 = pWStack_a8._mb_5__2;
						Wardraft_Maps_MapBreakables.TestSetCamera(pWVar82,pWVar49,false,0,0, UnityEngine_Vector3.zeroVector,false);
					}
					uVar9 = (uint)pWVar65.Length;
					uVar83 = uVar83 + 1;
				} while ((int)uVar83 < (int)uVar9);
			}
			pWVar57 = Wardraft_Maps_CctvFeeds_TypeInfo.static_fields;
			(pWVar57.TestInRoom).hasValue = false;
			(pWVar57.TestInRoom).value = false;
			pUVar71 = pWStack_a8._bt_5__13;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar71);
			UnityEngine_Behaviour.set_enabled(pWStack_a8._guard_5__5,true);
			__this_05 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(__this_05, Method_System_Collections_Generic_List<Vector3>__ctor__);
			if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x_00 = Wardraft_Combat_SpawnPoint.PickFarthest(__this_05,1);
			bVar7 = UnityEngine_Object.op_Inequality(x_00,null);
			pMVar50 = extraout_x1_01;
			if (bVar7) {
				pGVar72 = pWStack_a8._loco_5__4;
				pUVar36 = UnityEngine_Component.get_transform(x_00);
				UVar108 = UnityEngine_Transform.get_position(pUVar36);
				pUVar58 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar103 = (pUVar58.upVector).x;
				fVar102 = (pUVar58.upVector).y;
				fVar101 = (pUVar58.upVector).z;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar107.x = UVar108.x + fVar103 * 1.6;
				UVar107.y = UVar108.y + fVar102 * 1.6;
				UVar107.z = UVar108.z + fVar101 * 1.6;
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar72,UVar107,0.0);
				pMVar50 = extraout_x1_02;
			}
			Wardraft_Dev_CctvSelfTest.Finish(__this_08,pMVar50);
		LAB_028ff730:
			bVar7 = false;
			goto LAB_029003d0;
		}
		code_r0x029003c8:
		pWStack_a8.__1__state = iVar10;
		bVar7 = true;
		LAB_029003d0:
		lVar40 = lStack_e0;
		if (lStack_e0 == 0) {
			return bVar7;
		}
		func_0x02290fd4(&ppWStack_d8);
		FUN_025c48c0(lVar40);
	}

	private void <>m__Finally1()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Maps_MapEvents_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Maps_IMapEventTransport_o *pWVar5;

		this.__1__state = -1;
		pWVar5 = this._keepT_5__27;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		Wardraft_Maps_MapEvents.Transport = pWVar5;
		pWVar4 = Wardraft_Maps_MapEvents_TypeInfo.static_fields;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CctvSelfTest_<RunAll>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class CctvSelfTest : MonoBehaviour // TypeDefIndex: 833
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	private StringBuilder log; // 0x20

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CctvSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CctvSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CctvSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CctvSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CctvSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_CctvSelfTest._LastReport_k__BackingField;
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

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CctvSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CctvSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CctvSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run")]
	public void Run()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;

		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CctvSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CctvSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_CctvSelfTest._Running_k__BackingField == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				pSVar2 = Wardraft_Dev_CctvSelfTest.RunAll(this,method_00);
				if (pSVar2 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar4,uVar5,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar3 = (*pcRam0000000005e1aed0)(this);
					if ((uVar3 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(this,pSVar2);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar4,uVar5,0);
				}
				uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		return;
	}

	private void Check(bool ok, string line)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_String_o **ppSVar6;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar7;

		if (ok) {
			ppSVar6 = &"PASS ";
		}
		else {
			if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Dev_CctvSelfTest._Failures_k__BackingField;
			if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_CctvSelfTest._Failures_k__BackingField = iVar1 + 1;
			ppSVar6 = &"FAIL ";
		}
		__this_00 = this.log;
		pSVar5 = System_String.Concat(*ppSVar6,line);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar7 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar7.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar7.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar7[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar7.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar7[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar7.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	private static float Yaw(Transform t)
	{
		float fVar1;
		undefined4 in_register_00005044;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;

		if (t != null) {
			UVar2 = UnityEngine_Transform.get_forward(t);
			UVar3 = UnityEngine_Transform.get_forward(t);
			fVar1 = (float)func_0x05699b90(UVar2.x,CONCAT44(in_register_00005044,UVar3.z));
			return fVar1 * 57.29578;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(CctvSelfTest.<RunAll>d__17))]
	private IEnumerator RunAll()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CctvSelfTest_<RunAll>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static bool Sees(CctvCamera c, Vector3 p, CctvSettings s)
	{
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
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
		UnityEngine_Vector3_o UVar18;
		float fStack_94;
		float fStack_88;
		float fVar6;

		if ((c != null) && (c.view != null)) {
			UVar17 = UnityEngine_Transform.get_position(c.view);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (s != null) {
				fVar15 = p.x - UVar17.x;
				fVar14 = p.y - UVar17.y;
				fVar9 = p.z - UVar17.z;
				fVar13 = SQRT(fVar9 * fVar9 + fVar15 * fVar15 + fVar14 * fVar14);
				if ((0.5 <= fVar13) && (fVar13 <= s.farClip)) {
					fVar3 = (float)func_0x05699b60(s.fieldOfView * 0.5 * 0.017453292);
					fVar3 = (float)func_0x05699be0((fVar3 * (float)s.width) / (float)s.height);
					if (c.view == null) goto LAB_028f933c;
					UVar18 = UnityEngine_Transform.get_forward(c.view);
					fStack_88 = UVar18.z;
					fVar6 = UVar18.y;
					fVar16 = UVar18.x;
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar12 = (pUVar2.upVector).x;
					fVar11 = (pUVar2.upVector).y;
					fVar10 = (pUVar2.upVector).z;
					fVar4 = fVar10 * fVar10 + fVar12 * fVar12 + fVar11 * fVar11;
					fStack_94 = fVar6;
					if (UnityEngine_Mathf.Epsilon <= fVar4) {
						fVar7 = fStack_88 * fVar10 + fVar16 * fVar12 + fVar6 * fVar11;
						fVar16 = fVar16 - (fVar12 * fVar7) / fVar4;
						fStack_88 = fStack_88 - (fVar10 * fVar7) / fVar4;
						fStack_94 = fVar6 - (fVar11 * fVar7) / fVar4;
					}
					if (cRam0000000005e09137 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09137 = '\x01';
						bVar1 = cRam0000000005e09131 == '\0';
					}
					else {
						bVar1 = false;
					}
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar10 = (pUVar2.upVector).x;
					fVar12 = (pUVar2.upVector).y;
					fVar11 = (pUVar2.upVector).z;
					if (bVar1) {
						func_0x02600a0c(&UnityEngine_Mathf_TypeInfo);
						cRam0000000005e09131 = '\x01';
					}
					fVar5 = fVar11 * fVar11 + fVar10 * fVar10 + fVar12 * fVar12;
					fVar8 = fVar9;
					fVar4 = fVar15;
					fVar7 = fVar14;
					if (UnityEngine_Mathf.Epsilon <= fVar5) {
						fVar8 = fVar9 * fVar11 + fVar15 * fVar10 + fVar14 * fVar12;
						fVar4 = fVar15 - (fVar10 * fVar8) / fVar5;
						fVar7 = fVar14 - (fVar12 * fVar8) / fVar5;
						fVar8 = fVar9 - (fVar11 * fVar8) / fVar5;
					}
					fVar16 = (float)func_0x0290275c(fVar16,fStack_94,fStack_88,fVar4,fVar7,fVar8,0);
					if (ABS(fVar16) <= fVar3 * 57.29578 + c.panAmplitude) {
						fVar3 = fVar6;
						if (1.0 < fVar6) {
							fVar3 = 1.0;
						}
						if (fVar6 < -1.0) {
							fVar3 = -1.0;
						}
						fVar16 = (float)func_0x05699bc0(fVar3);
						fVar14 = fVar14 / fVar13;
						fVar3 = fVar14;
						if (1.0 < fVar14) {
							fVar3 = 1.0;
						}
						if (fVar14 < -1.0) {
							fVar3 = -1.0;
						}
						fVar3 = (float)func_0x05699bc0(fVar3);
						if (ABS(fVar3 * 57.29578 - fVar16 * 57.29578) <= s.fieldOfView * 0.5) {
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar18.y = UVar17.y + fVar14 * 0.35;
							UVar18.x = UVar17.x + (fVar15 / fVar13) * 0.35;
							UVar18.z = UVar17.z + (fVar9 / fVar13) * 0.35;
							UVar17.y = fVar14;
							UVar17.x = fVar15 / fVar13;
							UVar17.z = fVar9 / fVar13;
							bVar1 = UnityEngine_Physics.Raycast(UVar18,UVar17,fVar13 + -0.4,1,1);
							return !bVar1;
						}
					}
				}
				return false;
			}
		}
		LAB_028f933c:
		ThrowNullReferenceException();
	}

	private void Finish()
	{
		Il2CppObject *arg0;
		System_String_o *pSVar1;
		System_String_o **ppSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Text_StringBuilder_o *pSVar3;
		int iStack_34;

		pSVar3 = this.log;
		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CctvSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CctvSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		pSVar1 = "ALL CHECKS PASSED.";
		if (Wardraft_Dev_CctvSelfTest._Failures_k__BackingField != 0) {
			if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CctvSelfTest_TypeInfo,method);
			}
			if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_34 = Wardraft_Dev_CctvSelfTest._Failures_k__BackingField;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
			pSVar1 = System_String.Format("{0} CHECK(S) FAILED.",arg0);
		}
		if (pSVar3 != null) {
			System_Text_StringBuilder.AppendLine(pSVar3,pSVar1);
			pSVar3 = this.log;
			if (pSVar3 != null) {
				pSVar1 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CctvSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar2 = &Wardraft_Dev_CctvSelfTest._LastReport_k__BackingField;
				*ppSVar2 = pSVar1;
				func_0x026009b8(ppSVar2,pSVar1);
				if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = Wardraft_Dev_CctvSelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar1);
				if ((Wardraft_Dev_CctvSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_CctvSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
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
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Dev_CctvSelfTest._LastReport_k__BackingField;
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

