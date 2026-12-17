// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Rendering
public sealed class ScopeFullDetail : MonoBehaviour // TypeDefIndex: 206
{
	// Fields
	private static ScopeFullDetail instance; // 0x0
	private LODGroup[] groups; // 0x20
	private Bounds[] bounds; // 0x28
	private readonly List<LODGroup> forced; // 0x30
	private readonly Plane[] planes; // 0x38
	private MapDefinition map; // 0x40
	[CompilerGenerated]
	private static int <LastForced>k__BackingField; // 0x8

	// Properties
	public static int Known { get; }
	public static int LastForced { get; set; }

	// Methods

	public static int get_Known()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_LODGroup_array *pUVar3;
		Wardraft_Rendering_ScopeFullDetail_o *pWVar4;

		pWVar4 = Wardraft_Rendering_ScopeFullDetail.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar1) {
			pWVar4 = Wardraft_Rendering_ScopeFullDetail.instance;
			iVar2 = (int)pUVar3.Length;
		}
		else {
			iVar2 = 0;
		}
		return iVar2;
	}

	[CompilerGenerated]
	public static int get_LastForced()
	{
		return Wardraft_Rendering_ScopeFullDetail._LastForced_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastForced(int value)
	{
		Wardraft_Rendering_ScopeFullDetail._LastForced_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Rendering_ScopeFullDetail_StaticFields *pWVar4;
		Wardraft_Rendering_ScopeFullDetail_o *pWVar5;

		pWVar5 = Wardraft_Rendering_ScopeFullDetail.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[ScopeFullDetail]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<ScopeFullDetail>__);
			Wardraft_Rendering_ScopeFullDetail.instance = pWVar5;
			pWVar4 = Wardraft_Rendering_ScopeFullDetail_TypeInfo.static_fields;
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
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_Camera__o *pSVar4;
		System_Action_o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_o *a;

		pSVar4 = func_0x02600c80(System_Action<Camera>_TypeInfo,method);
		System_Action<object>.ctor(pSVar4,this, (longlong)Method_Wardraft_Rendering_ScopeFullDetail_Begin__,null);
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_ScopeView.add_ScopeRendering(pSVar4);
		pSVar4 = func_0x02600c80(System_Action<Camera>_TypeInfo);
		System_Action<object>.ctor(pSVar4,this, (longlong)Method_Wardraft_Rendering_ScopeFullDetail_End__,null);
		Wardraft_Weapons_ScopeView.add_ScopeRendered(pSVar4);
		__this_00 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Rendering_ScopeFullDetail_Rebuild__);
		a = Wardraft_Maps_MapState.Changed;
		while ((pSVar2 = System_Delegate.Combine(a,__this_00), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 =  func_0x025c3720(&Wardraft_Maps_MapState.Changed,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	private void OnDisable()
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		System_Action_Camera__o *pSVar5;
		System_Action_o *__this_00;
		System_Collections_Generic_List_LODGroup__o *__this_01;
		UnityEngine_Object_o *x;
		UnityEngine_LODGroup_o *__this_02;
		UnityEngine_LODGroup_array *__this_03;
		System_IndexOutOfRangeException_o *__this_04;
		System_String_o **ppSVar6;
		System_String_o *message;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;

		pSVar5 = func_0x02600c80(System_Action<Camera>_TypeInfo,method);
		System_Action<object>.ctor(pSVar5,this, (longlong)Method_Wardraft_Rendering_ScopeFullDetail_Begin__,null);
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_ScopeView.remove_ScopeRendering(pSVar5);
		pSVar5 = func_0x02600c80(System_Action<Camera>_TypeInfo);
		System_Action<object>.ctor(pSVar5,this, (longlong)Method_Wardraft_Rendering_ScopeFullDetail_End__,null);
		Wardraft_Weapons_ScopeView.remove_ScopeRendered(pSVar5);
		__this_00 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Rendering_ScopeFullDetail_Rebuild__);
		Wardraft_Maps_MapState.remove_Changed(__this_00);
		__this_01 = this.forced;
		if (__this_01 != null) {
			iVar3 = 0;
			do {
				iVar1 = __this_01._size;
				if (iVar1 <= iVar3) {
					__this_01._size = 0;
					__this_01._version = __this_01._version + 1;
					if (iVar1 < 1) {
						return;
					}
					__this_03 = __this_01._items;
					if (__this_03 == null) {
						func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,iVar1,0);
						__this_04 = func_0x02600c80();
						uVar7 = func_0x02600a20(&"array");
						FUN_04a9ebd0(__this_04,uVar7,0);
					}
					else {
						if (iVar1 < 0) {
							func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo,0,iVar1,0);
							__this_04 = func_0x02600c80();
							ppSVar6 = &"length < 0";
						}
						else {
							iVar3 = func_0x025b41e4(__this_03,0);
							if (iVar3 < 1) {
								iVar4 = System_Array.get_Length(__this_03,method_00);
								if (-iVar3 <= iVar4 - iVar1) {
									iVar4 = func_0x0569a350((__this_03.obj).klass);
									memset((UnityEngine_LODGroup_o **) ((long)__this_03.m_Items + (long)iVar4 * (long)-iVar3),0, (long)(iVar4 * iVar1));
									return;
								}
								func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
								__this_04 = func_0x02600c80();
								ppSVar6 = &"index + length > size";
							}
							else {
								func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
								__this_04 = func_0x02600c80();
								ppSVar6 = &"index < lower bound";
							}
						}
						message = func_0x02600a20(ppSVar6);
						System_IndexOutOfRangeException.ctor(__this_04,message);
					}
					uVar7 = func_0x02600a20(&Method_System_Array_Clear__);
					FUN_02600b5c(__this_04,uVar7);
				}
				x =  System_Collections_Generic_List<object>.get_Item(__this_01,iVar3,  Method_System_Collections_Generic_List<LODGroup>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if ((this.forced == null) || (__this_02 =  System_Collections_Generic_List<object>.get_Item(this.forced,iVar3, Method_System_Collections_Generic_List<LODGroup>_get_Item__), __this_02 == null)) break;
					UnityEngine_LODGroup.ForceLOD(__this_02,-1);
				}
				__this_01 = this.forced;
				iVar3 = iVar3 + 1;
			} while (__this_01 != null);
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Camera_o *extraout_x1_00;
		UnityEngine_Camera_o *extraout_x1_01;
		UnityEngine_Camera_o *c;
		MethodInfo *method_00;
		Wardraft_Maps_MapDefinition_o *x;
		Wardraft_Maps_MapDefinition_o **ppWVar4;
		Wardraft_Maps_MapDefinition_o *y;

		x = this.map;
		y = Wardraft_Maps_MapState._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(x,y);
		if (bVar3) {
			c = extraout_x1_00;
			Wardraft_Rendering_ScopeFullDetail.End(this,c,method_00);
			ppWVar4 = &this.map;
			*ppWVar4 = Wardraft_Maps_MapState._Current_k__BackingField;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		return;
	}

	private void Rebuild()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Camera_o *extraout_x1;
		MethodInfo *in_x2;
		Wardraft_Maps_MapDefinition_o **ppWVar4;

		Wardraft_Rendering_ScopeFullDetail.End(this,method,in_x2);
		ppWVar4 = &this.map;
		*ppWVar4 = Wardraft_Maps_MapState._Current_k__BackingField;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Begin(Camera c)
	{
		undefined8 *puVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		System_Collections_Generic_List_LODGroup__o *__this_00;
		UnityEngine_Camera_o *extraout_x1;
		UnityEngine_Camera_o *c_00;
		UnityEngine_LODGroup_array *pUVar5;
		UnityEngine_Bounds_array *pUVar6;
		int iVar7;
		UnityEngine_Object_o *x;
		ulong uVar8;
		long lVar9;
		UnityEngine_Bounds_o UStack_60;

		c_00 = c;
		Wardraft_Rendering_ScopeFullDetail.End(this,c_00,method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(c,null);
		if (!bVar4) {
			if (this.groups == null) {
		LAB_02aa2b84:
				ThrowNullReferenceException();
			}
			if (this.groups.Length != 0) {
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField == false) {
					UnityEngine_GeometryUtility.CalculateFrustumPlanes(c,this.planes);
					pUVar5 = this.groups;
					if (pUVar5 != null) {
						uVar8 = 0;
						lVar9 = 0x20;
						do {
							uVar2 = (uint)pUVar5.Length;
							if ((long)(int)uVar2 <= (long)uVar8) {
								if (this.forced != null) {
									iVar7 = this.forced._size;
									if (cRam0000000005e0a95c != '\0') goto LAB_02aa2a1c;
									func_0x02600a0c(&Wardraft_Rendering_ScopeFullDetail_TypeInfo);
									goto LAB_02aa2a14;
								}
								break;
							}
							if (uVar2 <= uVar8) {
		LAB_02aa2bb0:
								ThrowIndexOutOfRangeException();
							}
							x = pUVar5[uVar8];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Equality(x,null);
							if (!bVar4) {
								if (x == null) break;
								bVar4 = UnityEngine_LODGroup.get_enabled(x);
								if (bVar4) {
									pUVar6 = this.bounds;
									if (pUVar6 == null) break;
									if ((uint)pUVar6.Length <= uVar8) goto LAB_02aa2bb0;
									puVar1 = (undefined8 *)((long)pUVar6.m_Items + lVar9 + -0x20);
									UStack_60.m_Extents._4_8_ = puVar1[2];
									UStack_60._8_8_ = puVar1[1];
									UStack_60.m_Center._0_8_ = *puVar1;
									bVar4 = UnityEngine_GeometryUtility.TestPlanesAABB(this.planes,&UStack_60);
									if (bVar4) {
										UnityEngine_LODGroup.ForceLOD(x,0);
										pMVar3 = Method_System_Collections_Generic_List<LODGroup>_Add__;
										__this_00 = this.forced;
										if (__this_00 == null) break;
										pUVar5 = __this_00._items;
										__this_00._version = __this_00._version + 1;
										if (pUVar5 == null) break;
										uVar2 = __this_00._size;
										if (uVar2 < (uint)pUVar5.Length) {
											__this_00._size = uVar2 + 1;
											pUVar5[(int)uVar2] = x;
											func_0x026009b8(pUVar5.m_Items + (int)uVar2,x);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(__this_00, x, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
							}
							pUVar5 = this.groups;
							uVar8 = uVar8 + 1;
							lVar9 = lVar9 + 0x18;
						} while (pUVar5 != null);
					}
					goto LAB_02aa2b84;
				}
			}
		}
		else {
			iVar7 = 0;
		}
		LAB_02aa2a1c:
		Wardraft_Rendering_ScopeFullDetail._LastForced_k__BackingField = iVar7;
		return;
	}

	private void End(Camera c)
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		System_Collections_Generic_List_LODGroup__o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_LODGroup_o *__this_01;
		UnityEngine_LODGroup_array *__this_02;
		System_IndexOutOfRangeException_o *__this_03;
		System_String_o **ppSVar5;
		System_String_o *message;
		undefined8 uVar6;
		MethodInfo *method_00;

		__this_00 = this.forced;
		if (__this_00 != null) {
			iVar3 = 0;
			do {
				iVar1 = __this_00._size;
				if (iVar1 <= iVar3) {
					__this_00._size = 0;
					__this_00._version = __this_00._version + 1;
					if (iVar1 < 1) {
						return;
					}
					__this_02 = __this_00._items;
					if (__this_02 == null) {
						func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,iVar1,0);
						__this_03 = func_0x02600c80();
						uVar6 = func_0x02600a20(&"array");
						FUN_04a9ebd0(__this_03,uVar6,0);
					}
					else {
						if (iVar1 < 0) {
							func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo,0,iVar1,0);
							__this_03 = func_0x02600c80();
							ppSVar5 = &"length < 0";
						}
						else {
							iVar3 = func_0x025b41e4(__this_02,0);
							if (iVar3 < 1) {
								iVar4 = System_Array.get_Length(__this_02,method_00);
								if (-iVar3 <= iVar4 - iVar1) {
									iVar4 = func_0x0569a350((__this_02.obj).klass);
									memset((UnityEngine_LODGroup_o **) ((long)__this_02.m_Items + (long)iVar4 * (long)-iVar3),0, (long)(iVar4 * iVar1));
									return;
								}
								func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
								__this_03 = func_0x02600c80();
								ppSVar5 = &"index + length > size";
							}
							else {
								func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
								__this_03 = func_0x02600c80();
								ppSVar5 = &"index < lower bound";
							}
						}
						message = func_0x02600a20(ppSVar5);
						System_IndexOutOfRangeException.ctor(__this_03,message);
					}
					uVar6 = func_0x02600a20(&Method_System_Array_Clear__);
					FUN_02600b5c(__this_03,uVar6);
				}
				x =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar3,  Method_System_Collections_Generic_List<LODGroup>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if ((this.forced == null) || (__this_01 =  System_Collections_Generic_List<object>.get_Item(this.forced,iVar3, Method_System_Collections_Generic_List<LODGroup>_get_Item__), __this_01 == null)) break;
					UnityEngine_LODGroup.ForceLOD(__this_01,-1);
				}
				__this_00 = this.forced;
				iVar3 = iVar3 + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		UnityEngine_LODGroup_array *pUVar1;
		UnityEngine_Bounds_array *pUVar2;
		System_Collections_Generic_List_LODGroup__o *__this_00;
		UnityEngine_Plane_array *pUVar3;

		pUVar1 = func_0x02600adc(UnityEngine_LODGroup___TypeInfo,0);
		this.groups = pUVar1;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Bounds___TypeInfo,0);
		this.bounds = pUVar2;
		func_0x026009b8();
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<LODGroup>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,0x40, Method_System_Collections_Generic_List<LODGroup>__ctor__);
		this.forced = __this_00;
		func_0x026009b8(&this.forced,__this_00);
		pUVar3 = func_0x02600adc(UnityEngine_Plane___TypeInfo,6);
		this.planes = pUVar3;
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

