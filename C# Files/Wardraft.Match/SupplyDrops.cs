// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class SupplyDrops : MonoBehaviour // TypeDefIndex: 548
{
	// Fields
	private MatchDirector director; // 0x20
	private readonly List<DropView> pool; // 0x28
	private readonly Dictionary<int, DropView> active; // 0x30
	private readonly List<int> scratch; // 0x38
	private Material crateMat; // 0x40
	private Material planeMat; // 0x48
	private Material chuteMat; // 0x50
	private Material smokeMat; // 0x58
	private Material sparkMat; // 0x60
	private Material beaconMat; // 0x68
	private AudioClip planeClip; // 0x70
	private bool built; // 0x78
	private AudioSource siren; // 0x80
	private int sirenKey; // 0x88
	private readonly List<NetworkedGrabbable> items; // 0x90

	// Properties
	private static DeathmatchSettings S { get; }
	public int ActiveCount { get; }
	public IReadOnlyDictionary<int, DropView> Views { get; }

	// Methods

	private static DeathmatchSettings get_S()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathmatchSettings",  Method_UnityEngine_Resources_Load<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Match_DeathmatchSettings.cached;
	}

	public int get_ActiveCount()
	{
		System_Collections_Generic_Dictionary_int__DropView__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 = this.active;
		if (pSVar1 != null) {
			return pSVar1._count - pSVar1._freeCount;
		}
		ThrowNullReferenceException(0,method);
	}

	public IReadOnlyDictionary<int, DropView> get_Views()
	{
		return this.active;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchDirector_o *pWVar4;
		Wardraft_Match_MatchDirector_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<MatchDirector>__);
		ppWVar5 = &this.director;
		*ppWVar5 = pWVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Start()
	{
		System_Action_DropRecord__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_DropRecord__o *pSVar5;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_DropRecord__o **ppSVar6;
		Wardraft_Match_MatchDirector_o *pWVar7;
		System_Action_DropRecord__o *a;

		pWVar7 = this.director;
		__this_00 = func_0x02600c80(System_Action<DropRecord>_TypeInfo,method);
		System_Action<object>.ctor(__this_00,this,(longlong)Method_Wardraft_Match_SupplyDrops_OnDrop__, 0x0);
		if (pWVar7 != null) {
			ppSVar6 = &pWVar7.DropAdded;
			a = *ppSVar6;
			do {
				pSVar3 = System_Delegate.Combine(a,__this_00);
				pSVar1 = System_Action<DropRecord>_TypeInfo;
				if (pSVar3 == null) {
					lVar4 = 0;
				}
				else {
					lVar4 = func_0x02600b70(pSVar3,System_Action<DropRecord>_TypeInfo);
					if (lVar4 == 0) {
						ThrowInvalidCastException(pSVar3,pSVar1);
					}
				}
				pSVar5 = func_0x025c3720(ppSVar6,lVar4,a);
				bVar2 = a != pSVar5;
				a = pSVar5;
			} while (bVar2);
			return;
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		System_Action_DropRecord__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_DropRecord__o *pSVar5;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_DropRecord__o **ppSVar6;
		Wardraft_Match_MatchDirector_o *pWVar7;
		System_Action_DropRecord__o *source;

		pWVar7 = this.director;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar2) {
			pWVar7 = this.director;
			__this_00 = func_0x02600c80(System_Action<DropRecord>_TypeInfo);
			System_Action<object>.ctor(__this_00,this,(longlong)Method_Wardraft_Match_SupplyDrops_OnDrop__,null);
			ppSVar6 = &pWVar7.DropAdded;
			source = *ppSVar6;
			do {
				pSVar3 = System_Delegate.Remove(source,__this_00);
				pSVar1 = System_Action<DropRecord>_TypeInfo;
				if (pSVar3 == null) {
					lVar4 = 0;
				}
				else {
					lVar4 = func_0x02600b70(pSVar3,System_Action<DropRecord>_TypeInfo);
					if (lVar4 == 0) {
						ThrowInvalidCastException(pSVar3,pSVar1);
					}
				}
				pSVar5 = func_0x025c3720(ppSVar6,lVar4,source);
				bVar2 = source != pSVar5;
				source = pSVar5;
			} while (bVar2);
			return;
		}
		return;
	}

	private void Build()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Material_o *pUVar3;
		UnityEngine_AudioClip_o *pUVar4;
		Wardraft_Match_DeathmatchSettings_o *pWVar5;
		UnityEngine_AudioClip_array *pUVar6;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_AudioSource_o *pUVar7;
		Wardraft_Match_DropView_o *item;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar8;
		Wardraft_Match_DropView_array *pWVar9;
		UnityEngine_Material_o **ppUVar10;
		UnityEngine_AudioClip_array **ppUVar11;
		UnityEngine_AudioSource_o **ppUVar12;
		System_Collections_Generic_List_DropView__o *__this_01;
		int iVar13;
		UnityEngine_Material_o **ppUVar14;
		UnityEngine_Object_o *x;

		if (this.built != false) {
			return;
		}
		this.built = true;
		pUVar3 =  UnityEngine_Resources.Load<object>("Match/DropCrate", Method_UnityEngine_Resources_Load<Material>__);
		this.crateMat = pUVar3;
		func_0x026009b8();
		pUVar3 =  UnityEngine_Resources.Load<object>("Match/DropPlane", Method_UnityEngine_Resources_Load<Material>__);
		this.planeMat = pUVar3;
		func_0x026009b8();
		pUVar3 =  UnityEngine_Resources.Load<object>("Match/DropChute", Method_UnityEngine_Resources_Load<Material>__);
		this.chuteMat = pUVar3;
		func_0x026009b8();
		pUVar3 =  UnityEngine_Resources.Load<object>("Match/DropSmoke", Method_UnityEngine_Resources_Load<Material>__);
		ppUVar10 = &this.smokeMat;
		*ppUVar10 = pUVar3;
		func_0x026009b8(ppUVar10,pUVar3);
		pUVar3 =  UnityEngine_Resources.Load<object>("Match/FlareSpark", Method_UnityEngine_Resources_Load<Material>__);
		ppUVar14 = &this.sparkMat;
		*ppUVar14 = pUVar3;
		func_0x026009b8(ppUVar14,pUVar3);
		x = *ppUVar14;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			*ppUVar14 = *ppUVar10;
			func_0x026009b8(ppUVar14);
		}
		pUVar3 =  UnityEngine_Resources.Load<object>("Match/DropBeacon", Method_UnityEngine_Resources_Load<Material>__);
		this.beaconMat = pUVar3;
		func_0x026009b8();
		pUVar4 =  UnityEngine_Resources.Load<object>("Match/plane_loop", Method_UnityEngine_Resources_Load<AudioClip>__);
		this.planeClip = pUVar4;
		func_0x026009b8();
		pWVar5 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar5 != null) {
			if (pWVar5.flareSizzle != null) {
				ppUVar11 = &pWVar5.flareSizzle.clips;
				if ((*ppUVar11 == null) || ((*ppUVar11).Length == 0)) {
					pUVar4 =  UnityEngine_Resources.Load<object>("Match/flare_sizzle", Method_UnityEngine_Resources_Load<AudioClip>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (bVar2) {
						pUVar6 =  func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
						if (pUVar6 == null) goto LAB_0280d240;
						pUVar6[0] = pUVar4;
						func_0x026009b8(pUVar6.m_Items,pUVar4);
						*ppUVar11 = pUVar6;
						func_0x026009b8(ppUVar11,pUVar6);
					}
				}
			}
			__this_00 = UnityEngine_Component.get_gameObject(this);
			if (__this_00 != null) {
				pUVar7 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
				ppUVar12 = &this.siren;
				*ppUVar12 = pUVar7;
				func_0x026009b8(ppUVar12,pUVar7);
				pUVar7 = *ppUVar12;
				pUVar4 =  UnityEngine_Resources.Load<object>("Match/air_raid_siren", Method_UnityEngine_Resources_Load<AudioClip>__);
				if (pUVar7 != null) {
					UnityEngine_AudioSource.set_clip(pUVar7,pUVar4);
					if (*ppUVar12 != null) {
						UnityEngine_AudioSource.set_loop(*ppUVar12,false);
						if (*ppUVar12 != null) {
							UnityEngine_AudioSource.set_playOnAwake(*ppUVar12,false);
							if (*ppUVar12 != null) {
								UnityEngine_AudioSource.set_spatialBlend(*ppUVar12,0.0);
								if (*ppUVar12 != null) {
									UnityEngine_AudioSource.set_dopplerLevel(*ppUVar12,0.0);
									if (*ppUVar12 != null) {
										UnityEngine_AudioSource.set_priority(*ppUVar12,10);
										if (*ppUVar12 != null) {
											UnityEngine_AudioSource.set_volume(*ppUVar12,0.0);
											pUVar7 = *ppUVar12;
											if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											iVar13 = 6;
											Wardraft_Audio_AudioMix.Route(pUVar7,6);
											pMVar8 = extraout_x1;
											while( true ) {
												__this_01 = this.pool;
												item = Wardraft_Match_SupplyDrops.NewView(this,pMVar8);
												pMVar8 = Method_System_Collections_Generic_List<DropView>_Add__;
												if (__this_01 == null) break;
												pWVar9 = __this_01._items;
												__this_01._version = __this_01._version + 1;
												if (pWVar9 == null) break;
												uVar1 = __this_01._size;
												if (uVar1 < (uint)pWVar9.Length) {
													__this_01._size = uVar1 + 1;
													pWVar9[(int)uVar1] = item;
													func_0x026009b8();
													pMVar8 = extraout_x1_00;
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(__this_01, item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
													pMVar8 = extraout_x1_01;
												}
												iVar13 = iVar13 + -1;
												if (iVar13 == 0) {
													return;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_0280d240:
		ThrowNullReferenceException();
	}

	private DropView NewView()
	{
		UnityEngine_Material_o *crateMat;
		UnityEngine_Material_o *chuteMat;
		UnityEngine_Material_o *sparkMat;
		UnityEngine_Material_o *planeMat;
		UnityEngine_Material_o *smokeMat;
		UnityEngine_Material_o *beaconMat;
		UnityEngine_Transform_o *parent;
		Wardraft_Match_DropView_o *__this_00;
		UnityEngine_AudioClip_o *clip;
		MethodInfo *in_stack_ffffffffffffffa8;

		parent = UnityEngine_Component.get_transform(this);
		crateMat = this.crateMat;
		planeMat = this.planeMat;
		chuteMat = this.chuteMat;
		smokeMat = this.smokeMat;
		sparkMat = this.sparkMat;
		beaconMat = this.beaconMat;
		clip = this.planeClip;
		__this_00 = func_0x02600c80(Wardraft_Match_DropView_TypeInfo);
		Wardraft_Match_DropView.ctor(__this_00,parent,crateMat,planeMat,chuteMat,smokeMat,sparkMat,beaconMat,clip, in_stack_ffffffffffffffa8);
		return __this_00;
	}

	public void ClearAll()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *__this_00;
		bool bVar3;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		System_Collections_Generic_List_DropView__o *__this_02;
		MethodInfo *method_00;
		Wardraft_Match_DropView_array *pWVar4;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_78;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_60;

		SStack_60._dictionary = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._currentValue = 0x0;
		if ((this.active != null) && (__this_01 = System_Collections_Generic_Dictionary<int,_object>.get_Values(this.active,  Method_System_Collections_Generic_Dictionary<int,_DropView>_get_Values__), __this_01 != null)) {
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_78,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_DropView>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._dictionary = SStack_78._dictionary;
			SStack_60._currentValue = SStack_78._currentValue;
			while( true ) {
				bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_DropView>_MoveNext__);
				__this_00 = SStack_60._currentValue;
				if (!bVar3) break;
				if (SStack_60._currentValue == null)
				{
					ThrowNullReferenceException();
				}
				*(Wardraft_Match_DropRecord_o **)((long)SStack_60._currentValue + 0x10) = 0x0;
				func_0x026009b8((Wardraft_Match_DropRecord_o **)((long)SStack_60._currentValue + 0x10),0);
				Wardraft_Match_DropView.Hide(__this_00,method_00);
				pMVar2 = Method_System_Collections_Generic_List<DropView>_Add__;
				__this_02 = this.pool;
				pWVar4 = __this_02._items;
				__this_02._version = __this_02._version + 1;
				uVar1 = __this_02._size;
				if (uVar1 < (uint)pWVar4.Length) {
					__this_02._size = uVar1 + 1;
					pWVar4[(int)uVar1] = __this_00;
					func_0x026009b8(pWVar4.m_Items + (int)uVar1,__this_00);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_02,__this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_DropView>_Dispose__);
			if (this.active != null) {
				System_Collections_Generic_Dictionary<int,_object>.Clear(this.active,  Method_System_Collections_Generic_Dictionary<int,_DropView>_Clear__);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDrop(DropRecord d)
	{
		undefined4 uVar1;
		ushort uVar2;
		ushort uVar3;
		uint uVar4;
		int iVar5;
		bool bVar6;
		uint uVar7;
		System_Collections_Generic_List_DropView__o *pSVar8;
		Wardraft_Match_DropView_o *__this_00;
		System_Collections_Generic_Dictionary_int__DropView__o *pSVar9;
		VirtualInvokeData *pVVar10;
		long *plVar11;
		Il2CppObject **ppIVar12;
		Wardraft_Match_DropRecord_o *extraout_x1;
		Wardraft_Match_DropRecord_o *method_00;
		Il2CppClass *pIVar13;
		MethodInfo *method_01;
		long lVar14;
		uint uVar15;
		System_Collections_Generic_IEqualityComparer_TKey__c *pSVar16;
		System_Int32_array *pSVar17;
		ulonglong uVar18;
		ulong uVar19;
		int *piVar20;
		int *piVar21;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSVar22;
		uint uVar23;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar24;
		int iVar25;
		int iStack_64;

		method_00 = d;
		Wardraft_Match_SupplyDrops.Build(this,method_00);
		if ((d == null) || (this.active == null)) {
		LAB_0280f214:
			ThrowNullReferenceException();
		}
		method_01 = Method_System_Collections_Generic_Dictionary<int,_DropView>_ContainsKey__;
		bVar6 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(this.active,d.id,  Method_System_Collections_Generic_Dictionary<int,_DropView>_ContainsKey__);
		if (bVar6) {
			return;
		}
		pSVar8 = this.pool;
		if (pSVar8 == null) goto LAB_0280f214;
		uVar7 = pSVar8._size - 1;
		if (pSVar8._size < 1) {
			__this_00 = Wardraft_Match_SupplyDrops.NewView(this,(ulong)uVar7);
		}
		else {
			__this_00 =  System_Collections_Generic_List<object>.get_Item(pSVar8,uVar7,  Method_System_Collections_Generic_List<DropView>_get_Item__);
			pSVar8 = this.pool;
			if (pSVar8 == null) goto LAB_0280f214;
			method_01 = Method_System_Collections_Generic_List<DropView>_RemoveAt__;
			System_Collections_Generic_List<object>.RemoveAt(pSVar8,pSVar8._size + -1, Method_System_Collections_Generic_List<DropView>_RemoveAt__);
		}
		if (__this_00 == null) goto LAB_0280f214;
		Wardraft_Match_DropView.Bind(__this_00,d,method_01);
		pSVar9 = this.active;
		if (pSVar9 == null) goto LAB_0280f214;
		iVar25 = d.id;
		lVar14 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_DropView>_set_Item__ + 0x20) + 0xc0) + 0x100);
		pSVar9._version = pSVar9._version + 1;
		iStack_64 = iVar25;
		if (pSVar9._buckets == null) {
			FUN_042590fc(pSVar9,0,*(undefined8 *)(*(long *)(*(long *)(lVar14 + 0x20) + 0xc0) + 0x10));
		}
		pSVar22 = pSVar9._comparer;
		pSVar24 = pSVar9._entries;
		if (pSVar22 == null) {
			uVar7 = FUN_04b4d098(&iStack_64, *(undefined8 *)(*(long *)(*(long *)(lVar14 + 0x20) + 0xc0) + 0x178));
		}
		else {
			pIVar13 = *(Il2CppClass **)(*(long *)(*(long *)(lVar14 + 0x20) + 0xc0) + 8);
			if (((pIVar13._2).field_0x6d & 1) == 0) {
				pIVar13 = func_0x025e34b4(pIVar13);
			}
			pSVar16 = pSVar22.klass;
			uVar2._0_1_ = (pSVar16._2).rank;
			uVar2._1_1_ = (pSVar16._2).minimumAlignment;
			uVar19 = (ulong)uVar2;
			if (uVar19 != 0) {
				piVar20 = &((pSVar16._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == pIVar13) {
						pVVar10 = pSVar16.vtable + (*piVar20 + 1);
						goto LAB_042592cc;
					}
					uVar19 = uVar19 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar19 != 0);
			}
			pVVar10 = (VirtualInvokeData *)func_0x025e35b8(pSVar22,pIVar13,1);
		LAB_042592cc:
			uVar7 = (*pVVar10.methodPtr)(pSVar22,iVar25,pVVar10.method);
		}
		pSVar17 = pSVar9._buckets;
		if (pSVar17 == null) goto LAB_04259668;
		uVar23 = (uint)pSVar17.Length;
		uVar7 = uVar7 & 0x7fffffff;
		iVar25 = 0;
		if (uVar23 != 0) {
			iVar25 = (int)uVar7 / (int)uVar23;
		}
		uVar15 = uVar7 - iVar25 * uVar23;
		if (uVar23 <= uVar15) {
		LAB_04259664:
			ThrowIndexOutOfRangeException();
		}
		piVar20 = pSVar17.m_Items + uVar15;
		uVar23 = *piVar20 - 1;
		if (pSVar22 == null) {
			if (pSVar24 == null) goto LAB_04259668;
			uVar18 = pSVar24.Length;
			uVar15 = (uint)uVar18;
			if (uVar23 < uVar15) {
				iVar25 = 0;
				do {
					uVar15 = (uint)uVar18;
					if (pSVar24[(int)uVar23].hashCode == uVar7) {
						plVar11 = (long *)func_0x030c64b0(*(undefined8 *) (*(long *)(*(long *)(lVar14 + 0x20) + 0xc0) + 0x18));
						if ((uint)pSVar24.Length <= uVar23) goto LAB_04259664;
						if (plVar11 == (long *)0x0) goto LAB_04259668;
						uVar19 = (**(code **)(*plVar11 + 0x1b8)) (plVar11,*(undefined4 *)&pSVar24[(int)uVar23].key,iStack_64, *(undefined8 *)(*plVar11 + 0x1c0));
						if ((uVar19 & 1) != 0) {
							if ((uint)pSVar24.Length <= uVar23) goto LAB_04259664;
							ppIVar12 = &pSVar24[(int)uVar23].value;
							*ppIVar12 = __this_00;
							goto LAB_04259620;
						}
						uVar15 = (uint)pSVar24.Length;
					}
					if (uVar15 <= uVar23) goto LAB_04259664;
					uVar23 = pSVar24[(int)uVar23].next;
					if ((int)uVar15 <= iVar25) {
						FUN_04b72008(0);
					}
					uVar18 = pSVar24.Length;
					iVar25 = iVar25 + 1;
					uVar15 = (uint)uVar18;
				} while (uVar23 < uVar15);
			}
		}
		else {
			if (pSVar24 == null) goto LAB_04259668;
			uVar18 = pSVar24.Length;
			uVar15 = (uint)uVar18;
			if (uVar23 < uVar15) {
				iVar25 = 0;
				do {
					iVar5 = iStack_64;
					uVar15 = (uint)uVar18;
					if (pSVar24[(int)uVar23].hashCode == uVar7) {
						pIVar13 = *(Il2CppClass **)(*(long *)(*(long *)(lVar14 + 0x20) + 0xc0) + 8);
						uVar1 = *(undefined4 *)&pSVar24[(int)uVar23].key;
						if (((pIVar13._2).field_0x6d & 1) == 0) {
							pIVar13 = func_0x025e34b4(pIVar13);
						}
						pSVar16 = pSVar22.klass;
						uVar3._0_1_ = (pSVar16._2).rank;
						uVar3._1_1_ = (pSVar16._2).minimumAlignment;
						uVar19 = (ulong)uVar3;
						if (uVar19 != 0) {
							piVar21 = &((pSVar16._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == pIVar13) {
									pVVar10 = pSVar16.vtable + *piVar21;
									goto LAB_042593bc;
								}
								uVar19 = uVar19 - 1;
								piVar21 = piVar21 + 4;
							} while (uVar19 != 0);
						}
						pVVar10 = (VirtualInvokeData *)func_0x025e35b8(pSVar22,pIVar13,0);
		LAB_042593bc:
						uVar19 = (*pVVar10.methodPtr)(pSVar22,uVar1,iVar5,pVVar10.method);
						if ((uVar19 & 1) != 0) {
							if (uVar23 < (uint)pSVar24.Length) {
								ppIVar12 = &pSVar24[(int)uVar23].value;
								*ppIVar12 = __this_00;
		LAB_04259620:
								func_0x026009b8(ppIVar12,__this_00);
								return;
							}
							goto LAB_04259664;
						}
						uVar15 = (uint)pSVar24.Length;
					}
					if (uVar15 <= uVar23) goto LAB_04259664;
					uVar23 = pSVar24[(int)uVar23].next;
					if ((int)uVar15 <= iVar25) {
						FUN_04b72008(0);
					}
					uVar18 = pSVar24.Length;
					iVar25 = iVar25 + 1;
					uVar15 = (uint)uVar18;
				} while (uVar23 < uVar15);
			}
		}
		if (pSVar9._freeCount < 1) {
			uVar23 = pSVar9._count;
			if (uVar23 == uVar15) {
				FUN_04259a04(pSVar9,*(undefined8 *)(*(long *)(*(long *)(lVar14 + 0x20) + 0xc0) + 0x1a0));
				pSVar17 = pSVar9._buckets;
				pSVar9._count = uVar23 + 1;
				if (pSVar17 == null) goto LAB_04259668;
				uVar15 = (uint)pSVar17.Length;
				iVar25 = 0;
				if (uVar15 != 0) {
					iVar25 = (int)uVar7 / (int)uVar15;
				}
				uVar4 = uVar7 - iVar25 * uVar15;
				if (uVar15 <= uVar4) goto LAB_04259664;
				pSVar24 = pSVar9._entries;
				piVar20 = pSVar17.m_Items + uVar4;
			}
			else {
				pSVar24 = pSVar9._entries;
				pSVar9._count = uVar23 + 1;
			}
			if (pSVar24 == null) {
		LAB_04259668:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar24.Length <= uVar23) goto LAB_04259664;
			lVar14 = (long)(int)uVar23;
		}
		else {
			pSVar9._freeCount = pSVar9._freeCount + -1;
			uVar23 = pSVar9._freeList;
			if ((uint)pSVar24.Length <= uVar23) goto LAB_04259664;
			lVar14 = (long)(int)uVar23;
			pSVar9._freeList = pSVar24[lVar14].next;
		}
		pSVar24[lVar14].hashCode = uVar7;
		pSVar24[lVar14].next = *piVar20 + -1;
		ppIVar12 = &pSVar24[lVar14].value;
		*ppIVar12 = __this_00;
		*(int *)&pSVar24[lVar14].key = iStack_64;
		func_0x026009b8(ppIVar12,__this_00);
		*piVar20 = uVar23 + 1;
		return;
	}

	private void Update()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *pIVar3;
		bool bVar4;
		uint uVar5;
		int iVar6;
		Wardraft_Match_DropView_o *__this_00;
		System_Collections_Generic_List_DropView__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar7;
		MethodInfo *in_x3;
		System_Collections_Generic_List_int__o *pSVar8;
		System_Int32_array *pSVar9;
		Wardraft_Match_DropView_array *pWVar10;
		Wardraft_Match_MatchDirector_o *x;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_b8;
		undefined1 auStack_90 [16];
		undefined8 uStack_80;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_70;

		SStack_70._getEnumeratorRetType = 0;
		SStack_70._36_4_ = 0;
		SStack_70._version = 0;
		SStack_70._index = 0;
		SStack_70._dictionary = 0x0;
		SStack_70._current.value = 0x0;
		SStack_70._current.key = 0x0;
		auStack_90._0_8_ = 0x0;
		auStack_90._8_4_ = 0;
		auStack_90._12_4_ = 0;
		uStack_80._0_4_ = 0;
		uStack_80._4_4_ = 0;
		x = this.director;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar7 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if (bVar4) {
			return;
		}
		if (this.director != null) {
			bVar4 = Wardraft_Match_MatchDirector.get_Running(this.director);
			if (!bVar4) {
				return;
			}
			if (this.built == false) {
				if (this.director == null) goto LAB_0280f97c;
				if (this.director._Phase_k__BackingField == 0) {
					Wardraft_Match_SupplyDrops.Build(this,method_00);
				}
			}
			if (this.director != null) {
				uVar5 = Wardraft_Match_MatchDirector.get_NowMs(this.director);
				Wardraft_Match_SupplyDrops.TickSiren(this,uVar5,pMVar7);
				if (this.active != null) {
					iVar6 = System_Collections_Generic_Dictionary<int,_object>.get_Count(this.active,  Method_System_Collections_Generic_Dictionary<int,_DropView>_get_Count__);
					if (iVar6 == 0) {
						return;
					}
					pSVar8 = this.scratch;
					if (pSVar8 != null) {
						pSVar8._size = 0;
						pSVar8._version = pSVar8._version + 1;
						if (this.active != null) {
							System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_b8, this.active,  Method_System_Collections_Generic_Dictionary<int,_DropView>_GetEnumerator__);
							SStack_70._version = SStack_b8._version;
							SStack_70._index = SStack_b8._index;
							SStack_70._dictionary = SStack_b8._dictionary;
							SStack_70._current.value = SStack_b8._current.value;
							SStack_70._current.key = SStack_b8._current.key;
							SStack_70._getEnumeratorRetType = SStack_b8._getEnumeratorRetType;
							SStack_70._36_4_ = SStack_b8._36_4_;
							while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_DropView>_MoveNext__), pIVar3 = SStack_70._current.value, bVar4) {
								iVar6 = (int)SStack_70._current.key;
								bVar4 = Wardraft_Match_DropView.Tick(SStack_70._current.value,uVar5,pMVar7);
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								if (!bVar4) {
									pSVar8 = this.scratch;
									pSVar9 = pSVar8._items;
									pSVar8._version = pSVar8._version + 1;
									uVar1 = pSVar8._size;
									if (uVar1 < (uint)pSVar9.Length) {
										pSVar8._size = uVar1 + 1;
										pSVar9[(int)uVar1] = iVar6;
									}
									else {
										pMVar7 = *(MethodInfo **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<int>.AddWithResize(pSVar8,iVar6,pMVar7);
									}
								}
								bVar4 = Wardraft_Match_MatchDirector.get_IsAuthority(this.director);
								if (bVar4) {
									pMVar7 = (ulong)uVar5;
									Wardraft_Match_SupplyDrops.AuthorityTick(this,*(Wardraft_Match_DropRecord_o **)((long)pIVar3 + 0x10),uVar5,in_x3);
								}
							}
							System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_70,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_DropView>_Dispose__);
							if (this.scratch != null) {
								System_Collections_Generic_List<int>.GetEnumerator(&SStack_b8, this.scratch,  Method_System_Collections_Generic_List<int>_GetEnumerator__);
								auStack_90._8_4_ = SStack_b8._version;
								auStack_90._12_4_ = SStack_b8._index;
								auStack_90._0_8_ = SStack_b8._dictionary;
								uStack_80 = SStack_b8._current.key;
								while( true ) {
									bVar4 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_90,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__);
									if (!bVar4) {
										System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_90,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
										return;
									}
									if (this.active == null)
									{
										ThrowNullReferenceException();
									}
									iVar6 = (int)uStack_80;
									__this_00 =  System_Collections_Generic_Dictionary<int,_object>.get_Item( this.active,(int)uStack_80,  Method_System_Collections_Generic_Dictionary<int,_DropView>_get_Item__);
									if (this.active == null)
									{
										ThrowNullReferenceException();
									}
									bVar4 = System_Collections_Generic_Dictionary<int,_object>.Remove( this.active,iVar6,  Method_System_Collections_Generic_Dictionary<int,_DropView>_Remove__);
									if (__this_00 == null) break;
									__this_00._Record_k__BackingField = 0x0;
									func_0x026009b8(&__this_00._Record_k__BackingField,0);
									Wardraft_Match_DropView.Hide(__this_00,method_01);
									pMVar7 = Method_System_Collections_Generic_List<DropView>_Add__;
									__this_01 = this.pool;
									pWVar10 = __this_01._items;
									__this_01._version = __this_01._version + 1;
									uVar5 = __this_01._size;
									if (uVar5 < (uint)pWVar10.Length) {
										__this_01._size = uVar5 + 1;
										pWVar10[(int)uVar5] = __this_00;
										func_0x026009b8(pWVar10.m_Items + (int)uVar5,__this_00);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(__this_01, __this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
									}
									Wardraft_Match_MatchDirector.RemoveDrop(this.director,iVar6);
								}
								ThrowNullReferenceException(bVar4);
							}
						}
					}
				}
			}
		}
		LAB_0280f97c:
		ThrowNullReferenceException();
	}

	private void TickSiren(int now)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		bool bVar5;
		UnityEngine_AudioClip_o *pUVar6;
		Wardraft_Match_DeathmatchSettings_o *pWVar7;
		UnityEngine_AudioSource_o *__this_00;
		UnityEngine_Object_o *x;
		int iVar8;
		int iVar9;
		float fVar10;
		double dVar11;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		double dVar16;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_c8;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_a0;

		SStack_a0._getEnumeratorRetType = 0;
		SStack_a0._36_4_ = 0;
		SStack_a0._version = 0;
		SStack_a0._index = 0;
		SStack_a0._dictionary = 0x0;
		SStack_a0._current.value = 0x0;
		SStack_a0._current.key = 0x0;
		x = this.siren;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(x,null);
		if (bVar5) {
			return;
		}
		if (this.siren == null) goto LAB_0280ffd4;
		pUVar6 = UnityEngine_AudioSource.get_clip(this.siren);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar5) {
			return;
		}
		pWVar7 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar7 == null) goto LAB_0280ffd4;
		fVar14 = pWVar7.sirenLead;
		fVar14 = fVar14 * 1000.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar16 = (double)fVar14;
		dVar11 = (double)func_0x05699b50(dVar16,&SStack_c8);
		if (0.0 <= fVar14) {
			if (dVar11 == 0.5) {
				dVar11 = 1.0;
				goto LAB_0280fc38;
			}
			pSVar12 = (long)(dVar16 + 0.5);
		}
		else if (dVar11 == -0.5) {
			dVar11 = -1.0;
		LAB_0280fc38:
			pSVar12 = SStack_c8._dictionary;
			if (((long)(double)SStack_c8._dictionary & 1U) != 0) {
				pSVar12 =  ((double)SStack_c8._dictionary + dVar11);
			}
		}
		else {
			pSVar12 = (long)(dVar16 + -0.5);
		}
		iVar1 = -0x80000000;
		if ((double)pSVar12 != INFINITY) {
			iVar1 = (int)(double)pSVar12;
		}
		fVar14 = pWVar7.sirenFadeOut;
		if (pWVar7.sirenFadeOut <= 0.1) {
			fVar14 = 0.1;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar16 = (double)(fVar14 * 1000.0);
		dVar11 = (double)func_0x05699b50(dVar16,&SStack_c8);
		if (0.0 <= fVar14 * 1000.0) {
			if (dVar11 == 0.5) {
				dVar11 = 1.0;
				goto LAB_0280fd04;
			}
			pSVar12 = (long)(dVar16 + 0.5);
		}
		else if (dVar11 == -0.5) {
			dVar11 = -1.0;
		LAB_0280fd04:
			pSVar12 = SStack_c8._dictionary;
			if (((long)(double)SStack_c8._dictionary & 1U) != 0) {
				pSVar12 =  ((double)SStack_c8._dictionary + dVar11);
			}
		}
		else {
			pSVar12 = (long)(dVar16 + -0.5);
		}
		iVar2 = -0x80000000;
		if ((double)pSVar12 != INFINITY) {
			iVar2 = (int)(double)pSVar12;
		}
		if (this.active == null) goto LAB_0280ffd4;
		System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_c8,this.active,  Method_System_Collections_Generic_Dictionary<int,_DropView>_GetEnumerator__);
		SStack_a0._version = SStack_c8._version;
		SStack_a0._index = SStack_c8._index;
		SStack_a0._dictionary = SStack_c8._dictionary;
		SStack_a0._current.value = SStack_c8._current.value;
		SStack_a0._current.key = SStack_c8._current.key;
		SStack_a0._getEnumeratorRetType = SStack_c8._getEnumeratorRetType;
		SStack_a0._36_4_ = SStack_c8._36_4_;
		iVar9 = 0;
		iVar8 = -0x80000000;
		while (bVar5 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_DropView>_MoveNext__), bVar5) {
			if (SStack_a0._current.value[1].klass != null) {
				iVar3 = *(int *)((long)&((SStack_a0._current.value[1].klass)._1).this_arg.data + 4);
				iVar4 = iVar3 - iVar1;
				if (((-1 < now - iVar4) && ((now - iVar2) - iVar3 < 0)) && (iVar8 == -0x80000000 || iVar4 - iVar8 < 0)) {
					iVar9 = iVar3;
					iVar8 = iVar4;
				}
			}
		}
		System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_DropView>_Dispose__);
		if (iVar8 != -0x80000000) {
			if ((this.siren == null) || (pUVar6 = UnityEngine_AudioSource.get_clip(this.siren), pUVar6 == null)) goto LAB_0280ffd4;
			fVar15 = (float)(now - iVar8) / 1000.0;
			fVar14 = UnityEngine_AudioClip.get_length(pUVar6);
			if (fVar15 < fVar14 + -0.05) {
				fVar10 = fVar15 / 0.4;
				fVar13 = (float)(now - iVar9) / (float)iVar2;
				fVar14 = fVar10;
				if (1.0 < fVar10) {
					fVar14 = 1.0;
				}
				if (fVar10 < 0.0) {
					fVar14 = 0.0;
				}
				bVar5 = fVar13 < 0.0;
				if (0.0 < fVar13) {
					if (1.0 < fVar13) {
						fVar13 = 1.0;
					}
					if (bVar5) {
						fVar13 = 0.0;
					}
					fVar10 = fVar13 * fVar13 * 3.0 - fVar13 * fVar13 * (fVar13 + fVar13);
					fVar14 = fVar14 * (1.0 - (fVar10 + (1.0 - fVar10) * 0.0));
				}
				if (this.siren != null) {
					UnityEngine_AudioSource.set_volume(this.siren,fVar14 * pWVar7.sirenVolume);
					if (this.siren != null) {
						bVar5 = UnityEngine_AudioSource.get_isPlaying(this.siren);
						if ((bVar5) && (this.sirenKey == iVar8)) {
							if (this.siren == null) goto LAB_0280ffd4;
							fVar14 = UnityEngine_AudioSource.get_time(this.siren);
							if (ABS(fVar14 - fVar15) <= 0.5) {
								return;
							}
						}
						__this_00 = this.siren;
						this.sirenKey = iVar8;
						if ((__this_00 != null) && (pUVar6 = UnityEngine_AudioSource.get_clip(__this_00), pUVar6 != null)) {
							fVar10 = UnityEngine_AudioClip.get_length(pUVar6);
							fVar14 = fVar10 + -0.05;
							if (fVar15 <= fVar10 + -0.05) {
								fVar14 = fVar15;
							}
							if (fVar15 < 0.0) {
								fVar14 = 0.0;
							}
							UnityEngine_AudioSource.set_time(__this_00,fVar14);
							if (this.siren != null) {
								bVar5 = UnityEngine_AudioSource.get_isPlaying(this.siren);
								if (bVar5) {
									return;
								}
								if (this.siren != null) {
									UnityEngine_AudioSource.Play(this.siren);
									return;
								}
							}
						}
					}
				}
				goto LAB_0280ffd4;
			}
		}
		if (this.siren != null) {
			bVar5 = UnityEngine_AudioSource.get_isPlaying(this.siren);
			if (bVar5) {
				if (this.siren == null) goto LAB_0280ffd4;
				UnityEngine_AudioSource.Stop(this.siren);
			}
			this.sirenKey = -0x80000000;
			return;
		}
		LAB_0280ffd4:
		ThrowNullReferenceException();
	}

	public static int GunTag(int dropId)
	{
		return dropId % 10000 + 20000;
	}

	private void AuthorityTick(DropRecord d, int now)
	{
		int iVar1;
		Wardraft_Match_MatchDirector_o *__this_00;
		bool itemsSpawned;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		Wardraft_Network_Items_ItemNetwork_o *net;
		int iStack_28;
		undefined1 auStack_24 [4];

		_iStack_28 = 0;
		if (d == null) goto LAB_02810764;
		iVar1 = Wardraft_Match_DropRecord.get_LandMs(d);
		if (0x4af < now - iVar1) {
			net = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			if (net != null) {
				if (d.itemsSpawned == false) {
					method_00 = auStack_24;
					iVar1 = Wardraft_Match_SupplyDrops.CrateGunsLeft(this,net,d,(int *)method_00,in_x4);
					if (iVar1 == 0) {
						Wardraft_Match_SupplyDrops.SpawnItems(this,net,d,method_00);
					}
					__this_00 = this.director;
					if (__this_00 == null) goto LAB_02810764;
					itemsSpawned = true;
					now = 0;
				}
				else {
					if (d.emptiedMs != 0) {
						return;
					}
					Wardraft_Match_SupplyDrops.CrateGunsLeft(this,net,d,&iStack_28,in_x4);
					if (iStack_28 != 0) {
						return;
					}
					__this_00 = this.director;
					if (__this_00 == null) {
		LAB_02810764:
						ThrowNullReferenceException();
					}
					itemsSpawned = false;
				}
				Wardraft_Match_MatchDirector.MarkCrate(__this_00,d,itemsSpawned,now);
			}
		}
		return;
	}

	private int CrateGunsLeft(ItemNetwork net, DropRecord d, out int lying)
	{
		int iVar1;
		Il2CppObject *item;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_Interaction_Grabbable_o *__this_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		if ((net != null) && (Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(net,this.items), d != null)) {
			iVar1 = d.id;
			*lying = 0;
			if (this.items != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,this.items,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				iVar4 = 0;
				SStack_70._index = SStack_88._index;
				SStack_70._version = SStack_88._version;
				SStack_70._list = SStack_88._list;
				SStack_70._current = SStack_88._current;
				while( true ) {
					do {
						do {
							bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
							item = SStack_70._current;
							if (!bVar2) {
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
								return iVar4;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(item,null);
						} while (bVar2);
						iVar3 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(net,item);
					} while (iVar3 != iVar1 % 10000 + 20000);
					iVar4 = iVar4 + 1;
					if (item == null) break;
					__this_00 = *(Wardraft_Interaction_Grabbable_o **)((long)item + 0x28);
					bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
					if (((!bVar2) && (__this_00._HeldElsewhere_k__BackingField == false)) && (__this_00._IsStowed_k__BackingField == false)) {
						*lying = *lying + 1;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private void SpawnItems(ItemNetwork net, DropRecord d)
	{
		int iVar1;
		uint uVar2;
		System_String_o *format;
		Wardraft_Match_SupplyDrops_o *__this_00;
		System_String_o *pSVar3;
		Wardraft_Match_SupplyDrops_o *__this_01;
		System_String_o *str1;
		System_Object_array *args;
		Il2CppObject *pIVar4;
		long lVar5;
		Wardraft_Match_DeathmatchSettings_o *pWVar6;
		undefined8 uVar7;
		MethodInfo *in_x4;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o gunPos;
		UnityEngine_Vector3_o gunPos_00;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o point;
		undefined8 uStack_90;
		float fStack_88;
		int iStack_84;

		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		if (d != null) {
			UVar14 = d.landNormal;
			fVar9 = d.yaw;
			if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			rotation = Wardraft_Match_PhysicsMapProbe.Frame(UVar14,fVar9);
			iVar1 = d.gun;
			uVar2 = d.gun2;
			fVar8 = (d.land).x;
			fVar9 = (d.land).y;
			fVar12 = (d.land).z;
			UVar14.z = *(float *)(&UNK_011569e0 /* constant table: float[] {0.08, 0.15, 0.3, 2} or int[] {1034147594, 1041865114, 1050253722, 1073741824} */ + (ulong)(~uVar2 >> 0x1f) * 4);
			fVar13 = (d.landNormal).y;
			fVar10 = (d.landNormal).z;
			fVar11 = (d.landNormal).x;
			UVar14.x = 0.05;
			UVar14.y = 0.0;
			UVar14 = UnityEngine_Quaternion.op_Multiply(rotation,UVar14);
			if (this != null) {
				fVar11 = fVar11 * 0.145;
				fVar13 = fVar13 * 0.145;
				fVar10 = fVar10 * 0.145;
				gunPos.z = fVar10 + fVar12 + UVar14.z;
				gunPos.y = fVar13 + fVar9 + UVar14.y;
				gunPos.x = fVar11 + fVar8 + UVar14.x;
				pSVar3 = Wardraft_Match_SupplyDrops.SpawnCrateGun(__this_00,net,d,iVar1,gunPos,rotation,in_x4);
				if ((int)uVar2 < 0) {
					str1 = 0x0;
				}
				else {
					fVar9 = (d.land).x;
					fVar8 = (d.land).y;
					fVar12 = (d.land).z;
					iVar1 = d.gun2;
					point.z = -0.15;
					point.x = -0.05;
					point.y = 0.0;
					UVar14 = UnityEngine_Quaternion.op_Multiply(rotation,point);
					gunPos_00.x = fVar11 + fVar9 + UVar14.x;
					gunPos_00.y = fVar13 + fVar8 + UVar14.y;
					gunPos_00.z = fVar10 + fVar12 + UVar14.z;
					str1 = Wardraft_Match_SupplyDrops.SpawnCrateGun(__this_01,net,d,iVar1,gunPos_00,rotation,in_x4);
				}
				if (net != null) {
					Wardraft_Network_Items_ItemNetwork.FlushSpawns(net);
					args = func_0x02600adc(object___TypeInfo,5);
					iStack_84 = d.id;
					pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_84);
					if (args != null) {
						if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0))
						{
		LAB_02810e6c:
							uVar7 = func_0x02600cac();
							FUN_02600b5c(uVar7,0);
						}
						if ((int)args.Length != 0) {
							args[0] = pIVar4;
							func_0x026009b8(args.m_Items,pIVar4);
							fStack_88 = (d.land).z;
							uStack_90._0_4_ = (d.land).x;
							uStack_90._4_4_ = (d.land).y;
							pIVar4 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_90);
							if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02810e6c;
							if (1 < (uint)args.Length) {
								args[1] = pIVar4;
								func_0x026009b8(args.m_Items + 1,pIVar4);
								if ((pSVar3 != null) && (lVar5 = func_0x02600b70(pSVar3,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02810e6c;
								if (2 < (uint)args.Length) {
									args[2] = pSVar3;
									func_0x026009b8(args.m_Items + 2,pSVar3);
									format = "[Match] Crate {0} landed at {1}: {2}{3} ({4} mags each).";
									pSVar3 = "";
									if (str1 != null) {
										pSVar3 = System_String.Concat(" + ",str1);
									}
									if ((pSVar3 != null) && (lVar5 = func_0x02600b70(pSVar3,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02810e6c;
									if (3 < (uint)args.Length) {
										args[3] = pSVar3;
										func_0x026009b8(args.m_Items + 3,pSVar3);
										pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
										if (pWVar6 == null) goto LAB_02810e64;
										uStack_90 = CONCAT44(uStack_90._4_4_,pWVar6.dropMags);
										pIVar4 = func_0x02600b74(int_TypeInfo,&uStack_90);
										if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02810e6c;
										if (4 < (uint)args.Length) {
											args[4] = pIVar4;
											func_0x026009b8(args.m_Items + 4,pIVar4);
											pSVar3 = System_String.Format(format,args);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar3);
											return;
										}
									}
								}
							}
						}
						ThrowIndexOutOfRangeException();
					}
				}
			}
		}
		LAB_02810e64:
		ThrowNullReferenceException();
	}

	private string SpawnCrateGun(ItemNetwork net, DropRecord d, int index, Vector3 gunPos, Quaternion frame)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		System_String_o *value;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar4;
		System_String_array *pSVar5;
		System_String_o *key;
		Wardraft_Weapons_Gun_o *gun;
		Wardraft_Weapons_MagazineWell_o *x;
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
		UnityEngine_Quaternion_o UVar17;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_150;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_120;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_f0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_c0;

		fVar13 = frame.w;
		fVar12 = frame.z;
		fVar11 = frame.y;
		fVar16 = frame.x;
		WStack_c0.exactPose = false;
		WStack_c0._25_7_ = 0;
		WStack_c0.chambered = false;
		WStack_c0._17_3_ = 0;
		WStack_c0.rounds = 0;
		WStack_c0.reserve = 0;
		WStack_c0._44_4_ = 0;
		WStack_c0.grabWith = 0x0;
		WStack_c0.insertMag = 0x0;
		WStack_c0.holdStill = false;
		WStack_c0._1_3_ = 0;
		WStack_c0.tag = 0;
		if (index < 0) {
			return 0x0;
		}
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		if ((pWVar3 != null) && (pWVar3.dropGuns != null)) {
			if ((int)pWVar3.dropGuns.Length <= index) {
				return 0x0;
			}
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
			if ((pWVar3 != null) && (pSVar5 = pWVar3.dropGuns, pSVar5 != null)) {
				key = pSVar5[(uint)index];
				__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				gun = 0x0;
				if (bVar1) {
					if (__this_00 == null) goto LAB_028112ac;
					iVar2 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,key);
					if (iVar2 < 0) {
						gun = 0x0;
					}
					else {
						__this_01 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,iVar2);
						if (__this_01 == null) goto LAB_028112ac;
						gun =  UnityEngine_GameObject.GetComponent<object>(__this_01, Method_UnityEngine_GameObject_GetComponent<Gun>__);
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(gun,null);
				if (bVar1) {
					return 0x0;
				}
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				value = Wardraft_Holster_AmmoPouch.AmmoKeyFor(gun);
				UVar17 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT812(0x3fc90fdb3fc90fdb) << 0x20));
				fVar10 = UVar17.w;
				fVar9 = UVar17.z;
				fVar8 = UVar17.y;
				fVar6 = UVar17.x;
				if (gun != null) {
					x = gun.magazineWell;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar7 = (fVar11 * fVar9 + fVar13 * fVar6 + fVar16 * fVar10) - fVar12 * fVar8;
					fVar14 = (fVar12 * fVar6 + fVar13 * fVar8 + fVar11 * fVar10) - fVar16 * fVar9;
					fVar15 = (fVar16 * fVar8 + fVar13 * fVar9 + fVar12 * fVar10) - fVar11 * fVar6;
					fVar16 = ((fVar13 * fVar10 - fVar16 * fVar6) - fVar11 * fVar8) - fVar12 * fVar9;
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					pWVar4 = 0x0;
					if (bVar1) {
						bVar1 = System_String.IsNullOrEmpty(value);
						pWVar4 = 0x0;
						if (!bVar1) {
							WStack_c0.reserve = 0;
							WStack_c0._44_4_ = 0;
							WStack_c0.grabWith = 0x0;
							WStack_c0.insertMag = 0x0;
							WStack_c0.holdStill = false;
							WStack_c0._1_3_ = 0;
							WStack_c0.tag = 0;
							WStack_c0.chambered = false;
							WStack_c0._17_3_ = 0;
							WStack_c0.rounds = -1;
							WStack_c0.exactPose = true;
							WStack_c0._25_7_ = 0;
							WStack_f0.insertMag = 0x0;
							WStack_f0.holdStill = false;
							WStack_f0._1_3_ = 0;
							WStack_f0.tag = 0;
							WStack_f0.exactPose = true;
							WStack_f0._25_7_ = 0;
							WStack_f0.chambered = false;
							WStack_f0._17_3_ = 0;
							WStack_f0.rounds = -1;
							WStack_f0.reserve = 0;
							WStack_f0._44_4_ = 0;
							WStack_f0.grabWith = 0x0;
							if (net == null) goto LAB_028112ac;
							WStack_120.insertMag = 0x0;
							WStack_120.holdStill = false;
							WStack_120._1_3_ = 0;
							WStack_120.tag = 0;
							WStack_120.exactPose = true;
							WStack_120._25_7_ = 0;
							WStack_120.chambered = false;
							WStack_120._17_3_ = 0;
							WStack_120.rounds = -1;
							WStack_120.reserve = 0;
							WStack_120._44_4_ = 0;
							WStack_120.grabWith = 0x0;
							UVar17.y = fVar14;
							UVar17.x = fVar7;
							UVar17.w = fVar16;
							UVar17.z = fVar15;
							pWVar4 = Wardraft_Network_Items_ItemNetwork.Spawn(net,value,gunPos,UVar17,&WStack_120);
						}
					}
					WStack_c0.exactPose = false;
					WStack_c0._25_7_ = 0;
					WStack_c0.chambered = false;
					WStack_c0._17_3_ = 0;
					WStack_c0.rounds = 0;
					WStack_c0.reserve = 0;
					WStack_c0._44_4_ = 0;
					WStack_c0.grabWith = 0x0;
					WStack_c0.holdStill = false;
					WStack_c0._1_3_ = 0;
					WStack_c0.tag = 0;
					WStack_c0.insertMag = pWVar4;
					func_0x026009b8((ulong)&WStack_c0 | 8);
					if (d != null) {
						WStack_c0.tag = d.id % 10000 + 20000;
						WStack_c0.rounds = -1;
						pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
						if (pWVar3 != null) {
							iVar2 = pWVar3.dropMags;
							if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo);
							}
							WStack_f0.reserve = Wardraft_Holster_AmmoPouch.DropReserve(gun,iVar2);
							WStack_c0.reserve = WStack_f0.reserve;
							WStack_f0.insertMag = WStack_c0.insertMag;
							WStack_f0.holdStill = WStack_c0.holdStill;
							WStack_f0._1_3_ = WStack_c0._1_3_;
							WStack_f0.tag = WStack_c0.tag;
							WStack_f0.exactPose = WStack_c0.exactPose;
							WStack_f0._25_7_ = WStack_c0._25_7_;
							WStack_f0.chambered = WStack_c0.chambered;
							WStack_f0._17_3_ = WStack_c0._17_3_;
							WStack_f0.rounds = WStack_c0.rounds;
							WStack_f0._44_4_ = WStack_c0._44_4_;
							WStack_f0.grabWith = WStack_c0.grabWith;
							if (net != null) {
								WStack_150.insertMag = WStack_c0.insertMag;
								WStack_150.holdStill = WStack_c0.holdStill;
								WStack_150._1_3_ = WStack_c0._1_3_;
								WStack_150.tag = WStack_c0.tag;
								WStack_150.exactPose = WStack_c0.exactPose;
								WStack_150._25_7_ = WStack_c0._25_7_;
								WStack_150.chambered = WStack_c0.chambered;
								WStack_150._17_3_ = WStack_c0._17_3_;
								WStack_150.rounds = WStack_c0.rounds;
								WStack_150.reserve = WStack_f0.reserve;
								WStack_150._44_4_ = WStack_c0._44_4_;
								WStack_150.grabWith = WStack_c0.grabWith;
								rotation.y = fVar14;
								rotation.x = fVar7;
								rotation.w = fVar16;
								rotation.z = fVar15;
								Wardraft_Network_Items_ItemNetwork.Spawn(net,key,gunPos,rotation,&WStack_150);
								return key;
							}
						}
					}
				}
			}
		}
		LAB_028112ac:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_DropView__o *__this_00;
		System_Collections_Generic_Dictionary_int__DropView__o *__this_01;
		System_Collections_Generic_List_int__o *__this_02;
		System_Collections_Generic_List_NetworkedGrabbable__o *__this_03;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<DropView>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<DropView>__ctor__);
		this.pool = __this_00;
		func_0x026009b8(&this.pool,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_DropView>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<int,_DropView>__ctor__);
		this.active = __this_01;
		func_0x026009b8(&this.active,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_02,Method_System_Collections_Generic_List<int>__ctor__);
		this.scratch = __this_02;
		func_0x026009b8(&this.scratch,__this_02);
		this.sirenKey = -0x80000000;
		__this_03 =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_03,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
		this.items = __this_03;
		func_0x026009b8(&this.items,__this_03);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

