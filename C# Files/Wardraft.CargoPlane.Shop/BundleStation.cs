// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private enum BundleStation.KeyState // TypeDefIndex: 391
{
	// Fields
	public int value__; // 0x0
	public const BundleStation.KeyState Price = 0;
	public const BundleStation.KeyState Owned = 1;
}

// Namespace: Wardraft.CargoPlane.Shop
public class BundleStation : MonoBehaviour // TypeDefIndex: 392
{
	// Fields
	public BundleDefinition bundle; // 0x20
	public ConsoleButton buyButton; // 0x28
	public Renderer panel; // 0x30
	public Renderer buyLabel; // 0x38
	public Renderer walletLabel; // 0x40
	public BundleMonitor monitor; // 0x48
	[Header("(fix_1120c) The RUG = the zone: the station powers on ONLY while the local head is over it")]
	[Tooltip("The rug's centre in the station's local space (on the deck).")]
	public Vector3 rugCenter; // 0x50
	[Tooltip("The rug size (m): local X x local Z.")]
	public Vector2 rugSize; // 0x5C
	[Tooltip("Head height range (m) over the rug that counts: a standing / crouching head up to a jump or a climb above it.")]
	public Vector2 rugHeight; // 0x64
	[Tooltip("Waking needs the head (= the body, projected to the deck) inside this central fraction of the rug (each axis). (cosmetics_1121: 1 = the whole rug: the rug IS the wake area)")]
	[Header("(planefix_1121) Wake / sleep: the BODY on the rug, never a hand, never passing over it")]
	public float wakeInner; // 0x6C
	[Tooltip("Seconds the body must stay in the inner part (continuously, slow, head at standing height) before the station wakes.")]
	public float wakeDwell; // 0x70
	[Tooltip("Head height (m over the deck) at most while waking: a player flying / swinging over the rug never wakes it.")]
	public float wakeHeadMax; // 0x74
	[Tooltip("Horizontal head speed (m/s, smoothed) at most while waking: walking / swinging across the rug never wakes it.")]
	public float wakeMaxSpeed; // 0x78
	[Tooltip("Seconds the body must be off the WHOLE rug before the station sleeps (inner part to wake, whole rug to stay = no flicker).")]
	public float sleepAfter; // 0x7C
	public Renderer rug; // 0x80
	[Tooltip("(overnight_1122) After a press, the key ignores presses this long (one checkout per press, never two).")]
	public float pressGuard; // 0x88
	private BundleStation.KeyState key; // 0x8C
	private float lastPress; // 0x90
	private bool buying; // 0x94
	private Texture2D panelTex; // 0x98
	private Texture2D priceTex; // 0xA0
	private Texture2D ownedTex; // 0xA8
	private Texture2D walletTex; // 0xB0
	private Texture2D noticeTex; // 0xB8
	private Texture2D failTex; // 0xC0
	private float noticeUntil; // 0xC8
	private static readonly int MainId; // 0x0
	[CompilerGenerated]
	private static BundleStation <Instance>k__BackingField; // 0x8
	public static Nullable<bool> ForceNear; // 0x10
	[CompilerGenerated]
	private bool <Near>k__BackingField; // 0xCC
	[CompilerGenerated]
	private int <Purchases>k__BackingField; // 0xD0
	private IEntitlements hookedStore; // 0xD8
	private float offSince; // 0xE0
	private float wakeSince; // 0xE4
	private float speed; // 0xE8
	private Vector3 lastHead; // 0xEC
	private bool hasLast; // 0xF8
	private static Color32[] coinPx; // 0x18
	private static int coinSize; // 0x20

	// Properties
	public static BundleStation Instance { get; set; }
	public bool Near { get; set; }
	public bool Buying { get; }
	public int Purchases { get; set; }
	private bool Owned { get; }
	public float HeadSpeed { get; }
	public bool BackKeyShown { get; }
	public string KeyText { get; }

	// Methods

	private string PriceText()
	{
		bool bVar1;
		Wardraft_Arsenal_IEntitlements_o *pWVar2;
		long *plVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		System_String_o **ppSVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		System_String_o *pSVar9;
		Wardraft_Arsenal_BundleDefinition_o *pWVar10;
		System_String_o *pSVar11;

		pWVar10 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar1) {
			pWVar10 = this.bundle;
			if (pWVar10 == null) goto LAB_027370a4;
			ppSVar5 = &pWVar10.priceText;
		}
		else {
			pWVar10 = this.bundle;
			ppSVar5 = &"$1.99";
		}
		pSVar11 = *ppSVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar1) {
			pWVar2 = Wardraft_Arsenal_Entitlements.get_Current();
			plVar3 = (long *)func_0x02600b70(pWVar2,Wardraft_Backend_IStorePrices_TypeInfo);
			if (plVar3 != (long *)0x0) {
				if (this.bundle == null) {
		LAB_027370a4:
					ThrowNullReferenceException();
				}
				lVar6 = *plVar3;
				pSVar9 = this.bundle.sku;
				uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
					do {
						if (*(Wardraft_Backend_IStorePrices_c **)(piVar8 + -2) == Wardraft_Backend_IStorePrices_TypeInfo) {
							puVar4 = (undefined8 *)(lVar6 + (long)*piVar8 * 0x10 + 0x138);
							goto LAB_0273706c;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(plVar3,Wardraft_Backend_IStorePrices_TypeInfo,0);
		LAB_0273706c:
				pSVar9 = (*(code *)*puVar4)(plVar3,pSVar9,puVar4[1]);
				bVar1 = System_String.IsNullOrEmpty(pSVar9);
				if (!bVar1) {
					return pSVar9;
				}
			}
		}
		return pSVar11;
	}

	private void OnPrices()
	{
		UnityEngine_Texture2D_o **ppUVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		System_String_o *pSVar6;
		UnityEngine_Texture2D_o *pUVar7;
		Il2CppObject *pIVar8;
		Wardraft_Arsenal_IEntitlements_o *pWVar9;
		VirtualInvokeData *pVVar10;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Action_EconomyAnswer__o *__this_01;
		System_Collections_Generic_List_string__o *__this_02;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_03;
		System_Object_array *array;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_array *values;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar11;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar12;
		MethodInfo *extraout_x1_08;
		MethodInfo *in_x3;
		Wardraft_Arsenal_IEntitlements_c *pWVar13;
		Wardraft_Arsenal_IEconomyServer_c *pWVar14;
		ulong uVar15;
		int *piVar16;
		Il2CppClass *pIVar17;
		Il2CppObject *pIVar18;
		UnityEngine_Object_o *x;
		UnityEngine_Renderer_o *r;
		System_Collections_Generic_IEnumerable_string__o *ids;
		UnityEngine_Texture_o *t;
		Wardraft_Arsenal_IEconomyServer_o *pWVar19;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_54;

		pSVar6 = Wardraft_CargoPlane_Shop_BundleStation.PriceText(this,method);
		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleStation_TypeInfo);
		}
		pUVar7 = Wardraft_CargoPlane_Shop_BundleStation.DrawKey(pSVar6,(UnityEngine_Color32_o)0xffd2e4eb,false,in_x3);
		this.priceTex = pUVar7;
		func_0x026009b8();
		pMVar11 = 0x1;
		bVar4 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,pMVar11);
		this.key = (uint)bVar4;
		x = this.buyLabel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar11 = 0x0;
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar4) {
			r = this.buyLabel;
			ppUVar1 = &this.ownedTex;
			if (this.key != 1) {
				ppUVar1 = &this.priceTex;
			}
			t = *ppUVar1;
			if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_BundleStation.Set(r,t,pMVar11);
		}
		if (this.key != 1) {
			return;
		}
		pIVar17 = this.bundle;
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		iStack_54 = 0;
		pIVar8 =  func_0x02600c80(Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_TypeInfo);
		System_Object.ctor(pIVar8);
		if (pIVar8 == null) goto LAB_02c8ac88;
		pIVar18 = pIVar8 + 1;
		pIVar18.klass = pIVar17;
		func_0x026009b8(pIVar18,pIVar17);
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_BundleGrants.SuppressForTests == false) {
			pIVar17 = pIVar18.klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pIVar17,null);
			if (!bVar4) {
				pIVar17 = pIVar18.klass;
				if (pIVar17 != null) {
					if (*(char *)&(pIVar17._1).element_class != '\0') {
						return;
					}
					bVar4 = System_String.IsNullOrEmpty((pIVar17._1).parent);
					if (bVar4) {
						return;
					}
					pWVar9 = Wardraft_Arsenal_Entitlements.get_Current();
					if ((pIVar18.klass != null) && (pWVar9 != null)) {
						pWVar13 = pWVar9.klass;
						pIVar17 = (pIVar18.klass._1).parent;
						uVar2._0_1_ = (pWVar13._2).rank;
						uVar2._1_1_ = (pWVar13._2).minimumAlignment;
						uVar15 = (ulong)uVar2;
						if (uVar15 != 0) {
							piVar16 = &((pWVar13._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
									pVVar10 = pWVar13.vtable + *piVar16;
									goto LAB_02c8a790;
								}
								uVar15 = uVar15 - 1;
								piVar16 = piVar16 + 4;
							} while (uVar15 != 0);
						}
						pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c8a790:
						pMVar11 = pVVar10.method;
						uVar15 = (*pVVar10.methodPtr)(pWVar9,pIVar17);
						if ((uVar15 & 1) == 0) {
							return;
						}
						method_00 = Wardraft_Arsenal_Economy_TypeInfo;
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar4 = Wardraft_Arsenal_Economy.get_Active(method_00);
						if (bVar4) {
							method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								method_01 = func_0x02600b6c();
							}
							collection = Wardraft_Arsenal_ArsenalStore.get_Owned(method_01);
							__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
							System_Collections_Generic_HashSet<object>.ctor(__this_00,collection,  Method_System_Collections_Generic_HashSet<string>__ctor__);
							pIVar8[1].monitor = __this_00;
							func_0x026009b8(&pIVar8[1].monitor,__this_00);
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar5 = Wardraft_Arsenal_BundleGrants. _ServerCalls_k__BackingField;
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = iVar5 + 1;
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pIVar18.klass != null) {
								pIVar17 = (pIVar18.klass._1).parent;
								pWVar19 = Wardraft_Arsenal_Economy._Server_k__BackingField;
								__this_01 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
								System_Action<EconomyAnswer>.ctor(__this_01,pIVar8, (longlong) Method_Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_<Apply>b__0__, 0x0);
								if (pWVar19 != null) {
									pWVar14 = pWVar19.klass;
									uVar3._0_1_ = (pWVar14._2).rank;
									uVar3._1_1_ = (pWVar14._2).minimumAlignment;
									uVar15 = (ulong)uVar3;
									if (uVar15 != 0) {
										piVar16 = &((pWVar14._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
												pVVar10 = pWVar14.vtable + (*piVar16 + 1);
												goto LAB_02c8ac54;
											}
											uVar15 = uVar15 - 1;
											piVar16 = piVar16 + 4;
										} while (uVar15 != 0);
									}
									pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar19,Wardraft_Arsenal_IEconomyServer_TypeInfo,1);
		LAB_02c8ac54:
									(*pVVar10.methodPtr)(pWVar19,pIVar17,__this_01,pVVar10.method);
									return;
								}
							}
						}
						else if (pIVar18.klass != null) {
							ids = (pIVar18.klass._1).interopData;
							pMVar12 = extraout_x1_01;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar12 = extraout_x1_02;
							}
							__this_02 = Wardraft_Arsenal_ArsenalStore.Grant(ids,pMVar12);
							if (__this_02 != null) {
								pMVar12 = extraout_x1_03;
								if (0 < __this_02._size) {
									__this_03 = Wardraft_Arsenal_ArsenalCatalog.Get(__this_02);
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_02,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
									SStack_80._index = SStack_98._index;
									SStack_80._version = SStack_98._version;
									SStack_80._list = SStack_98._list;
									SStack_80._current = SStack_98._current;
									while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar8 = SStack_80._current, bVar4) {
										array = (pIVar18.klass._1).klass;
										if (array == null) {
											array = func_0x02600adc(string___TypeInfo,0);
										}
										pMVar11 = Method_System_Array_IndexOf<string>__;
										iVar5 = System_Array.IndexOf<object>(array,pIVar8, Method_System_Array_IndexOf<string>__);
										if (-1 < iVar5) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar11 = 0x0;
											bVar4 = UnityEngine_Object.op_Inequality(__this_03,null);
											if (bVar4) {
												item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_03,pIVar8,pMVar11);
											}
											else {
												item = 0x0;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar11 = 0x0;
											bVar4 = UnityEngine_Object.op_Inequality(item,null);
											if (bVar4) {
												pMVar12 = extraout_x1_04;
												if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar12 = extraout_x1_05;
												}
												pSVar6 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar12);
												pSVar6 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar6,method_02);
												if (pSVar6 == null) {
													pMVar12 = extraout_x1_06;
													if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar12 = extraout_x1_07;
													}
													pSVar6 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar12);
													Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar6,pIVar8,pMVar11);
												}
											}
										}
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
									values = func_0x02600adc(string___TypeInfo,5);
									if (values == null) goto LAB_02c8ac88;
									if ((int)values.Length == 0) goto LAB_02c8ac94;
									values[0] = "[Bundles] '";
									func_0x026009b8();
									if (pIVar18.klass == null) goto LAB_02c8ac88;
									if ((uint)values.Length < 2) {
		LAB_02c8ac94:
										ThrowIndexOutOfRangeException();
									}
									values[1] = (pIVar18.klass._1).parent;
									func_0x026009b8(values.m_Items + 1);
									if ((uint)values.Length < 3) goto LAB_02c8ac94;
									values[2] = "': ";
									func_0x026009b8(values.m_Items + 2);
									iStack_54 = __this_02._size;
									pSVar6 = System_Int32.ToString((int)&iStack_54);
									if ((uint)values.Length < 4) goto LAB_02c8ac94;
									values[3] = pSVar6;
									func_0x026009b8(values.m_Items + 3,pSVar6);
									if ((uint)values.Length < 5) goto LAB_02c8ac94;
									values[4] = " item(s) into the locker.";
									func_0x026009b8();
									pSVar6 = System_String.Concat(values);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar6);
									pMVar12 = extraout_x1_08;
								}
								pIVar17 = pIVar18.klass;
								if (pIVar17 != null) {
									if ((long)(pIVar17._1).generic_class < 1) {
										return;
									}
									pSVar6 = Wardraft_Arsenal_Entitlements.GrantKey((pIVar17._1).parent,pMVar12);
									if (pSVar6 == null) {
										return;
									}
									if (pIVar18.klass != null) {
										Wardraft_Arsenal_Wallet.GrantOnce(pSVar6,(longlong)(pIVar18.klass._1).generic_class,pMVar11);
										return;
									}
								}
							}
						}
					}
				}
		LAB_02c8ac88:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	[CompilerGenerated]
	public static BundleStation get_Instance()
	{
		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Shop_BundleStation._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(BundleStation value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_Shop_BundleStation_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleStation_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_CargoPlane_Shop_BundleStation. _Instance_k__BackingField;
		*ppWVar4 = value;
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

	[CompilerGenerated]
	public bool get_Near()
	{
		return this._Near_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Near(bool value)
	{
		this._Near_k__BackingField = value;
		return;
	}

	public bool get_Buying()
	{
		return this.buying;
	}

	[CompilerGenerated]
	public int get_Purchases()
	{
		return this._Purchases_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Purchases(int value)
	{
		this._Purchases_k__BackingField = value;
		return;
	}

	private void OnEnable()
	{
		ushort uVar1;
		bool bVar2;
		Wardraft_CargoPlane_Shop_BundleStation_o **ppWVar3;
		System_Action_o *pSVar4;
		System_Action_long__o *__this_00;
		Wardraft_Arsenal_IEntitlements_o *pWVar5;
		long *plVar6;
		undefined8 *puVar7;
		System_Action_object__o *__this_01;
		VirtualInvokeData *pVVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar9;
		Wardraft_Arsenal_IEntitlements_c *pWVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_CargoPlane_ConsoleButton_o *pWVar13;
		Wardraft_Arsenal_IEntitlements_o **ppWVar14;

		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleStation_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleStation_TypeInfo,method);
		}
		ppWVar3 = &Wardraft_CargoPlane_Shop_BundleStation. _Instance_k__BackingField;
		*ppWVar3 = this;
		func_0x026009b8(ppWVar3,this);
		pWVar13 = this.buyButton;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
		if (bVar2) {
			pWVar13 = this.buyButton;
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_OnBuyKey__);
			if (pWVar13 == null) goto LAB_027378b4;
			Wardraft_CargoPlane_ConsoleButton.add_Pressed(pWVar13,pSVar4);
		}
		pSVar4 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_Refresh__);
		Wardraft_Arsenal_GorePackEntitlement.add_Changed(pSVar4);
		__this_00 = func_0x02600c80(System_Action<long>_TypeInfo);
		System_Action<long>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_OnWallet__, 0x0);
		Wardraft_Arsenal_Wallet.add_Changed(__this_00);
		pWVar5 = Wardraft_Arsenal_Entitlements.get_Current();
		plVar6 = (long *)func_0x02600b70(pWVar5,Wardraft_Backend_IStorePrices_TypeInfo);
		if (plVar6 != (long *)0x0) {
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_OnPrices__);
			lVar9 = *plVar6;
			uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
			if (uVar11 != 0) {
				piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				do {
					if (*(Wardraft_Backend_IStorePrices_c **)(piVar12 + -2) == Wardraft_Backend_IStorePrices_TypeInfo) {
						puVar7 = (undefined8 *)(lVar9 + (long)(*piVar12 + 1) * 0x10 + 0x138);
						goto LAB_027377a0;
					}
					uVar11 = uVar11 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar11 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(plVar6,Wardraft_Backend_IStorePrices_TypeInfo,1);
		LAB_027377a0:
			(*(code *)*puVar7)(plVar6,pSVar4,puVar7[1]);
		}
		pSVar4 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_OnPrices__);
		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_StorePrices.add_Changed(pSVar4);
		pWVar5 = Wardraft_Arsenal_Entitlements.get_Current();
		ppWVar14 = &this.hookedStore;
		*ppWVar14 = pWVar5;
		func_0x026009b8(ppWVar14,pWVar5);
		pWVar5 = *ppWVar14;
		__this_01 = func_0x02600c80(System_Action<string>_TypeInfo);
		System_Action<object>.ctor(__this_01,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_OnOwnedChanged__, 0x0);
		if (pWVar5 != null) {
			pWVar10 = pWVar5.klass;
			uVar1._0_1_ = (pWVar10._2).rank;
			uVar1._1_1_ = (pWVar10._2).minimumAlignment;
			uVar11 = (ulong)uVar1;
			if (uVar11 != 0) {
				piVar12 = &((pWVar10._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
						pVVar8 = pWVar10.vtable + (*piVar12 + 2);
						goto LAB_02737890;
					}
					uVar11 = uVar11 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar11 != 0);
			}
			pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pWVar5,Wardraft_Arsenal_IEntitlements_TypeInfo,2);
		LAB_02737890:
			(*pVVar8.methodPtr)(pWVar5,__this_01,pVVar8.method);
			return;
		}
		LAB_027378b4:
		ThrowNullReferenceException();
	}

	private void OnOwnedChanged(string sku)
	{
		UnityEngine_Texture2D_o **ppUVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		Il2CppObject *pIVar6;
		Wardraft_Arsenal_IEntitlements_o *pWVar7;
		VirtualInvokeData *pVVar8;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Action_EconomyAnswer__o *__this_01;
		System_Collections_Generic_List_string__o *__this_02;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_03;
		System_Object_array *array;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_o *pSVar9;
		System_String_array *values;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar11;
		MethodInfo *extraout_x1_07;
		Wardraft_Arsenal_IEntitlements_c *pWVar12;
		Wardraft_Arsenal_IEconomyServer_c *pWVar13;
		ulong uVar14;
		int *piVar15;
		Il2CppClass *pIVar16;
		Il2CppObject *pIVar17;
		UnityEngine_Object_o *x;
		UnityEngine_Renderer_o *r;
		System_Collections_Generic_IEnumerable_string__o *ids;
		UnityEngine_Texture_o *t;
		Wardraft_Arsenal_BundleDefinition_o *x_00;
		Wardraft_Arsenal_IEconomyServer_o *pWVar18;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_54;

		x_00 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar4) {
			bVar4 = System_String.op_Equality(sku,this.bundle.sku);
			if (bVar4) {
				pMVar10 = 0x1;
				bVar4 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,pMVar10);
				this.key = (uint)bVar4;
				x = this.buyLabel;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar10 = 0x0;
				bVar4 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar4) {
					r = this.buyLabel;
					ppUVar1 = &this.ownedTex;
					if (this.key != 1) {
						ppUVar1 = &this.priceTex;
					}
					t = *ppUVar1;
					if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Shop_BundleStation.Set(r,t,pMVar10);
				}
				if (this.key != 1) {
					return;
				}
				pIVar16 = this.bundle;
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_80._list = 0x0;
				SStack_80._index = 0;
				SStack_80._version = 0;
				SStack_80._current = 0x0;
				iStack_54 = 0;
				pIVar6 =  func_0x02600c80(Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_TypeInfo);
				System_Object.ctor(pIVar6);
				if (pIVar6 == null) goto LAB_02c8ac88;
				pIVar17 = pIVar6 + 1;
				pIVar17.klass = pIVar16;
				func_0x026009b8(pIVar17,pIVar16);
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Arsenal_BundleGrants.SuppressForTests == false) {
					pIVar16 = pIVar17.klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(pIVar16,null);
					if (!bVar4) {
						pIVar16 = pIVar17.klass;
						if (pIVar16 != null) {
							if (*(char *)&(pIVar16._1).element_class != '\0') {
								return;
							}
							bVar4 = System_String.IsNullOrEmpty((pIVar16._1).parent);
							if (bVar4) {
								return;
							}
							pWVar7 = Wardraft_Arsenal_Entitlements.get_Current();
							if ((pIVar17.klass != null) && (pWVar7 != null)) {
								pWVar12 = pWVar7.klass;
								pIVar16 = (pIVar17.klass._1).parent;
								uVar2._0_1_ = (pWVar12._2).rank;
								uVar2._1_1_ = (pWVar12._2).minimumAlignment;
								uVar14 = (ulong)uVar2;
								if (uVar14 != 0) {
									piVar15 = &((pWVar12._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
											pVVar8 = pWVar12.vtable + *piVar15;
											goto LAB_02c8a790;
										}
										uVar14 = uVar14 - 1;
										piVar15 = piVar15 + 4;
									} while (uVar14 != 0);
								}
								pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c8a790:
								pMVar10 = pVVar8.method;
								uVar14 = (*pVVar8.methodPtr)(pWVar7,pIVar16);
								if ((uVar14 & 1) == 0) {
									return;
								}
								method_00 = Wardraft_Arsenal_Economy_TypeInfo;
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								bVar4 = Wardraft_Arsenal_Economy.get_Active(method_00);
								if (bVar4) {
									method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										method_01 = func_0x02600b6c();
									}
									collection = Wardraft_Arsenal_ArsenalStore.get_Owned(method_01);
									__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
									System_Collections_Generic_HashSet<object>.ctor(__this_00,collection,  Method_System_Collections_Generic_HashSet<string>__ctor__);
									pIVar6[1].monitor = __this_00;
									func_0x026009b8(&pIVar6[1].monitor,__this_00);
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar5 = Wardraft_Arsenal_BundleGrants. _ServerCalls_k__BackingField;
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = iVar5 + 1;
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pIVar17.klass != null) {
										pIVar16 = (pIVar17.klass._1).parent;
										pWVar18 = Wardraft_Arsenal_Economy. _Server_k__BackingField;
										__this_01 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
										System_Action<EconomyAnswer>.ctor(__this_01,pIVar6, (longlong) Method_Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_<Apply>b__0__,null);
										if (pWVar18 != null) {
											pWVar13 = pWVar18.klass;
											uVar3._0_1_ = (pWVar13._2).rank;
											uVar3._1_1_ = (pWVar13._2).minimumAlignment;
											uVar14 = (ulong)uVar3;
											if (uVar14 != 0) {
												piVar15 = &((pWVar13._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
														pVVar8 = pWVar13.vtable + (*piVar15 + 1);
														goto LAB_02c8ac54;
													}
													uVar14 = uVar14 - 1;
													piVar15 = piVar15 + 4;
												} while (uVar14 != 0);
											}
											pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar18,Wardraft_Arsenal_IEconomyServer_TypeInfo,1);
		LAB_02c8ac54:
											(*pVVar8.methodPtr)(pWVar18,pIVar16,__this_01,pVVar8.method);
											return;
										}
									}
								}
								else if (pIVar17.klass != null) {
									ids = (pIVar17.klass._1).interopData;
									pMVar11 = extraout_x1_00;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar11 = extraout_x1_01;
									}
									__this_02 = Wardraft_Arsenal_ArsenalStore.Grant(ids,pMVar11);
									if (__this_02 != null) {
										pMVar11 = extraout_x1_02;
										if (0 < __this_02._size) {
											__this_03 = Wardraft_Arsenal_ArsenalCatalog.Get(__this_02);
											System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_02,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
											SStack_80._index = SStack_98._index;
											SStack_80._version = SStack_98._version;
											SStack_80._list = SStack_98._list;
											SStack_80._current = SStack_98._current;
											while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar6 = SStack_80._current, bVar4) {
												array = (pIVar17.klass._1).klass;
												if (array == null) {
													array = func_0x02600adc(string___TypeInfo,0);
												}
												pMVar10 = Method_System_Array_IndexOf<string>__;
												iVar5 = System_Array.IndexOf<object>(array,pIVar6, Method_System_Array_IndexOf<string>__);
												if (-1 < iVar5) {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar10 = 0x0;
													bVar4 = UnityEngine_Object.op_Inequality(__this_03, 0x0);
													if (bVar4) {
														item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_03,pIVar6,pMVar10);
													}
													else {
														item = 0x0;
													}
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar10 = 0x0;
													bVar4 = UnityEngine_Object.op_Inequality(item,null);
													if (bVar4) {
														pMVar11 = extraout_x1_03;
														if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
															pMVar11 = extraout_x1_04;
														}
														pSVar9 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar11);
														pSVar9 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar9,method_02);
														if (pSVar9 == null) {
															pMVar11 = extraout_x1_05;
															if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																pMVar11 = extraout_x1_06;
															}
															pSVar9 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar11);
															Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar9,pIVar6,pMVar10);
														}
													}
												}
											}
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
											values = func_0x02600adc(string___TypeInfo,5);
											if (values == null) goto LAB_02c8ac88;
											if ((int)values.Length == 0) goto LAB_02c8ac94;
											values[0] = "[Bundles] '";
											func_0x026009b8();
											if (pIVar17.klass == null) goto LAB_02c8ac88;
											if ((uint)values.Length < 2) {
		LAB_02c8ac94:
												ThrowIndexOutOfRangeException();
											}
											values[1] = (pIVar17.klass._1).parent;
											func_0x026009b8(values.m_Items + 1);
											if ((uint)values.Length < 3) goto LAB_02c8ac94;
											values[2] = "': ";
											func_0x026009b8(values.m_Items + 2);
											iStack_54 = __this_02._size;
											pSVar9 = System_Int32.ToString((int)&iStack_54);
											if ((uint)values.Length < 4) goto LAB_02c8ac94;
											values[3] = pSVar9;
											func_0x026009b8(values.m_Items + 3,pSVar9);
											if ((uint)values.Length < 5) goto LAB_02c8ac94;
											values[4] = " item(s) into the locker.";
											func_0x026009b8();
											pSVar9 = System_String.Concat(values);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar9);
											pMVar11 = extraout_x1_07;
										}
										pIVar16 = pIVar17.klass;
										if (pIVar16 != null) {
											if ((long)(pIVar16._1).generic_class < 1) {
												return;
											}
											pSVar9 = Wardraft_Arsenal_Entitlements.GrantKey((pIVar16._1).parent,pMVar11);
											if (pSVar9 == null) {
												return;
											}
											if (pIVar17.klass != null) {
												Wardraft_Arsenal_Wallet.GrantOnce(pSVar9,(longlong)(pIVar17.klass._1).generic_class,pMVar10);
												return;
											}
										}
									}
								}
							}
						}
		LAB_02c8ac88:
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
	}

	private void OnDisable()
	{
		ulong *puVar1;
		ushort uVar2;
		char cVar3;
		bool bVar4;
		Wardraft_CargoPlane_Shop_BundleStation_o **ppWVar5;
		System_Action_o *pSVar6;
		System_Action_long__o *__this_00;
		Wardraft_Arsenal_IEntitlements_o *pWVar7;
		long *plVar8;
		undefined8 *puVar9;
		System_Action_object__o *__this_01;
		VirtualInvokeData *pVVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		long lVar11;
		Wardraft_Arsenal_IEntitlements_c *pWVar12;
		ulong uVar13;
		int *piVar14;
		Wardraft_CargoPlane_Shop_BundleStation_o *x;
		Wardraft_CargoPlane_ConsoleButton_o *pWVar15;

		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleStation_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleStation_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_CargoPlane_Shop_BundleStation._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Equality(x,this);
		if (bVar4) {
			if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar5 = &Wardraft_CargoPlane_Shop_BundleStation. _Instance_k__BackingField;
			*ppWVar5 = 0x0;
		}
		else {
			pWVar15 = this.buyButton;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar15,null);
			if (bVar4) {
				pWVar15 = this.buyButton;
				pSVar6 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar6,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_OnBuyKey__);
				Wardraft_CargoPlane_ConsoleButton.remove_Pressed(pWVar15,pSVar6);
			}
			pSVar6 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar6,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_Refresh__);
			Wardraft_Arsenal_GorePackEntitlement.remove_Changed(pSVar6);
			__this_00 = func_0x02600c80(System_Action<long>_TypeInfo);
			System_Action<long>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_OnWallet__, 0x0);
			Wardraft_Arsenal_Wallet.remove_Changed(__this_00);
			pWVar7 = Wardraft_Arsenal_Entitlements.get_Current();
			plVar8 = (long *)func_0x02600b70(pWVar7,Wardraft_Backend_IStorePrices_TypeInfo);
			if (plVar8 != (long *)0x0) {
				pSVar6 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar6,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_OnPrices__);
				lVar11 = *plVar8;
				uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					do {
						if (*(Wardraft_Backend_IStorePrices_c **)(piVar14 + -2) == Wardraft_Backend_IStorePrices_TypeInfo) {
							puVar9 = (undefined8 *)(lVar11 + (long)(*piVar14 + 2) * 0x10 + 0x138);
							goto LAB_02737c74;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				puVar9 = (undefined8 *)func_0x025e35b8(plVar8,Wardraft_Backend_IStorePrices_TypeInfo,2);
		LAB_02737c74:
				(*(code *)*puVar9)(plVar8,pSVar6,puVar9[1]);
			}
			pSVar6 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar6,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_OnPrices__);
			if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Arsenal_StorePrices.remove_Changed(pSVar6);
			ppWVar5 = (Wardraft_CargoPlane_Shop_BundleStation_o **)&this.hookedStore;
			pWVar7 = *ppWVar5;
			if (pWVar7 != null) {
				__this_01 = func_0x02600c80(System_Action<string>_TypeInfo);
				System_Action<object>.ctor(__this_01,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_OnOwnedChanged__, 0x0);
				pWVar12 = pWVar7.klass;
				uVar2._0_1_ = (pWVar12._2).rank;
				uVar2._1_1_ = (pWVar12._2).minimumAlignment;
				uVar13 = (ulong)uVar2;
				if (uVar13 != 0) {
					piVar14 = &((pWVar12._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
							pVVar10 = pWVar12.vtable + (*piVar14 + 3);
							goto LAB_02737d4c;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Arsenal_IEntitlements_TypeInfo,3);
		LAB_02737d4c:
				(*pVVar10.methodPtr)(pWVar7,__this_01,pVVar10.method);
			}
			*ppWVar5 = 0x0;
		}
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar3 = '\x01';
				bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar4) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
					cVar3 = ExclusiveMonitorsStatus();
				}
			} while (cVar3 != '\0');
		}
		return;
	}

	private void Start()
	{
		UnityEngine_Texture2D_o **ppUVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		System_Func_string__o *__this_00;
		UnityEngine_Texture2D_o *pUVar6;
		System_String_o *pSVar7;
		longlong balance;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_MaterialPropertyBlock_o *__this_02;
		Il2CppObject *pIVar8;
		Wardraft_Arsenal_IEntitlements_o *pWVar9;
		VirtualInvokeData *pVVar10;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *__this_03;
		System_Action_EconomyAnswer__o *__this_04;
		System_Collections_Generic_List_string__o *__this_05;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_06;
		System_Object_array *array;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_array *values;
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
		MethodInfo *method_02;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *pMVar11;
		MethodInfo *pMVar12;
		MethodInfo *in_x3;
		Wardraft_Arsenal_IEntitlements_c *pWVar13;
		Wardraft_Arsenal_IEconomyServer_c *pWVar14;
		ulong uVar15;
		int *piVar16;
		Il2CppClass *pIVar17;
		Il2CppObject *pIVar18;
		Wardraft_Arsenal_BundleDefinition_o **ppWVar19;
		Wardraft_CargoPlane_ConsoleButton_o *x;
		System_Collections_Generic_IEnumerable_string__o *ids;
		Wardraft_Arsenal_BundleDefinition_o *pWVar20;
		Wardraft_CargoPlane_Shop_BundleMonitor_o *pWVar21;
		UnityEngine_Object_o *pUVar22;
		UnityEngine_Renderer_o *pUVar23;
		Wardraft_Arsenal_IEconomyServer_o *pWVar24;
		UnityEngine_Texture_o *pUVar25;
		UnityEngine_Color_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_54;

		ppWVar19 = &this.bundle;
		pWVar20 = *ppWVar19;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Equality(pWVar20,null);
		if (bVar4) {
			pWVar20 = Wardraft_Arsenal_BundleDefinition.Load("GoreBundle");
			*ppWVar19 = pWVar20;
			func_0x026009b8(ppWVar19,pWVar20);
		}
		pWVar21 = this._monitor;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pWVar21,null);
		if (bVar4) {
			if (this._monitor == null) goto LAB_02738210;
			pWVar20 = this._monitor.bundle;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar20,null);
			if (bVar4) {
				if (this._monitor == null) goto LAB_02738210;
				this._monitor.bundle = this.bundle;
				func_0x026009b8();
			}
		}
		pWVar21 = this._monitor;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pWVar21,null);
		pMVar12 = extraout_x1_01;
		if (bVar4) {
			pWVar21 = this._monitor;
			__this_00 = func_0x02600c80(System_Func<string>_TypeInfo);
			in_x3 = 0x0;
			System_Func<object>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_Shop_BundleStation_<Start>b__49_0__, 0x0);
			if (pWVar21 == null) goto LAB_02738210;
			pWVar21.PriceSource = __this_00;
			func_0x026009b8(&pWVar21.PriceSource,__this_00);
			pMVar12 = extraout_x1_02;
		}
		pUVar6 = Wardraft_CargoPlane_Shop_BundleStation.DrawPanel(this,pMVar12);
		this.panelTex = pUVar6;
		func_0x026009b8(&this.panelTex,pUVar6);
		pUVar22 = this.panel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar11 = 0x0;
		bVar4 = UnityEngine_Object.op_Inequality(pUVar22,null);
		pMVar12 = extraout_x1_03;
		if (bVar4) {
			pUVar23 = this.panel;
			pUVar25 = this.panelTex;
			if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_BundleStation.Set(pUVar23,pUVar25,pMVar11);
			pMVar12 = extraout_x1_04;
		}
		pSVar7 = Wardraft_CargoPlane_Shop_BundleStation.PriceText(this,pMVar12);
		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleStation_TypeInfo);
		}
		pUVar6 = Wardraft_CargoPlane_Shop_BundleStation.DrawKey(pSVar7,(UnityEngine_Color32_o)0xffd2e4eb,false,in_x3);
		this.priceTex = pUVar6;
		func_0x026009b8();
		pUVar6 = Wardraft_CargoPlane_Shop_BundleStation.DrawKey("CANCELLED",(UnityEngine_Color32_o)0xff8c9696,false,in_x3);
		this.noticeTex = pUVar6;
		func_0x026009b8();
		pUVar6 = Wardraft_CargoPlane_Shop_BundleStation.DrawKey("TRY LATER",(UnityEngine_Color32_o)0xff8c9696,false,in_x3);
		this.failTex = pUVar6;
		func_0x026009b8();
		pMVar12 = 0x1;
		pUVar6 = Wardraft_CargoPlane_Shop_BundleStation.DrawKey("OWNED",(UnityEngine_Color32_o)0xffaae696,true,in_x3);
		this.ownedTex = pUVar6;
		func_0x026009b8();
		balance = Wardraft_Arsenal_Wallet.get_Balance();
		Wardraft_CargoPlane_Shop_BundleStation.OnWallet(this,balance,pMVar12);
		pWVar20 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pWVar20,null);
		if (bVar4) {
			if (*ppWVar19 == null) {
		LAB_02738210:
				ThrowNullReferenceException();
			}
			if ((*ppWVar19).comingSoon != false) {
				x = this.buyButton;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar4) {
					if ((this.buyButton == null) || (__this_01 = UnityEngine_Component.get_gameObject(this.buyButton), __this_01 == null)) goto LAB_02738210;
					UnityEngine_GameObject.SetActive(__this_01,false);
				}
				pUVar22 = this.panel;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar22,null);
				if (!bVar4) {
					return;
				}
				__this_02 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
				UnityEngine_MaterialPropertyBlock.ctor(__this_02);
				if ((this.panel != null) && (UnityEngine_Renderer.GetPropertyBlock(this.panel,__this_02), __this_02 != null)) {
					value.b = 0.55;
					value.a = 1.0;
					value.r = 0.55;
					value.g = 0.55;
					UnityEngine_MaterialPropertyBlock.SetColor(__this_02,"_Color",value);
					pUVar23 = this.panel;
					if (pUVar23 != null) {
						if (pcRam0000000005e1a1c0 == (code *)0x0) {
							pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
						}
						(*pcRam0000000005e1a1c0)(pUVar23,__this_02);
						return;
					}
				}
				goto LAB_02738210;
			}
		}
		pMVar12 = 0x0;
		bVar4 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,pMVar12);
		if (this.key != (uint)bVar4) {
			this.key = (uint)bVar4;
			pUVar22 = this.buyLabel;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar12 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if (bVar4) {
				pUVar23 = this.buyLabel;
				ppUVar1 = &this.ownedTex;
				if (this.key != 1) {
					ppUVar1 = &this.priceTex;
				}
				pUVar25 = *ppUVar1;
				if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Shop_BundleStation.Set(pUVar23,pUVar25,pMVar12);
			}
			if (this.key == 1) {
				pIVar17 = this.bundle;
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_80._list = 0x0;
				SStack_80._index = 0;
				SStack_80._version = 0;
				SStack_80._current = 0x0;
				iStack_54 = 0;
				pIVar8 =  func_0x02600c80(Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_TypeInfo);
				System_Object.ctor(pIVar8);
				if (pIVar8 == null) goto LAB_02c8ac88;
				pIVar18 = pIVar8 + 1;
				pIVar18.klass = pIVar17;
				func_0x026009b8(pIVar18,pIVar17);
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Arsenal_BundleGrants.SuppressForTests == false) {
					pIVar17 = pIVar18.klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(pIVar17,null);
					if (!bVar4) {
						pIVar17 = pIVar18.klass;
						if (pIVar17 != null) {
							if (*(char *)&(pIVar17._1).element_class != '\0') {
								return;
							}
							bVar4 = System_String.IsNullOrEmpty((pIVar17._1).parent);
							if (bVar4) {
								return;
							}
							pWVar9 = Wardraft_Arsenal_Entitlements.get_Current();
							if ((pIVar18.klass != null) && (pWVar9 != null)) {
								pWVar13 = pWVar9.klass;
								pIVar17 = (pIVar18.klass._1).parent;
								uVar2._0_1_ = (pWVar13._2).rank;
								uVar2._1_1_ = (pWVar13._2).minimumAlignment;
								uVar15 = (ulong)uVar2;
								if (uVar15 != 0) {
									piVar16 = &((pWVar13._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
											pVVar10 = pWVar13.vtable + *piVar16;
											goto LAB_02c8a790;
										}
										uVar15 = uVar15 - 1;
										piVar16 = piVar16 + 4;
									} while (uVar15 != 0);
								}
								pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c8a790:
								pMVar12 = pVVar10.method;
								uVar15 = (*pVVar10.methodPtr)(pWVar9,pIVar17);
								if ((uVar15 & 1) == 0) {
									return;
								}
								method_00 = Wardraft_Arsenal_Economy_TypeInfo;
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								bVar4 = Wardraft_Arsenal_Economy.get_Active(method_00);
								if (bVar4) {
									method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										method_01 = func_0x02600b6c();
									}
									collection = Wardraft_Arsenal_ArsenalStore.get_Owned(method_01);
									__this_03 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
									System_Collections_Generic_HashSet<object>.ctor(__this_03,collection,  Method_System_Collections_Generic_HashSet<string>__ctor__);
									pIVar8[1].monitor = __this_03;
									func_0x026009b8(&pIVar8[1].monitor,__this_03);
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar5 = Wardraft_Arsenal_BundleGrants. _ServerCalls_k__BackingField;
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = iVar5 + 1;
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pIVar18.klass != null) {
										pIVar17 = (pIVar18.klass._1).parent;
										pWVar24 = Wardraft_Arsenal_Economy. _Server_k__BackingField;
										__this_04 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
										System_Action<EconomyAnswer>.ctor(__this_04,pIVar8, (longlong) Method_Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_<Apply>b__0__,null);
										if (pWVar24 != null) {
											pWVar14 = pWVar24.klass;
											uVar3._0_1_ = (pWVar14._2).rank;
											uVar3._1_1_ = (pWVar14._2).minimumAlignment;
											uVar15 = (ulong)uVar3;
											if (uVar15 != 0) {
												piVar16 = &((pWVar14._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
														pVVar10 = pWVar14.vtable + (*piVar16 + 1);
														goto LAB_02c8ac54;
													}
													uVar15 = uVar15 - 1;
													piVar16 = piVar16 + 4;
												} while (uVar15 != 0);
											}
											pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Arsenal_IEconomyServer_TypeInfo,1);
		LAB_02c8ac54:
											(*pVVar10.methodPtr)(pWVar24,pIVar17,__this_04,pVVar10.method);
											return;
										}
									}
								}
								else if (pIVar18.klass != null) {
									ids = (pIVar18.klass._1).interopData;
									pMVar11 = extraout_x1_05;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar11 = extraout_x1_06;
									}
									__this_05 = Wardraft_Arsenal_ArsenalStore.Grant(ids,pMVar11);
									if (__this_05 != null) {
										pMVar11 = extraout_x1_07;
										if (0 < __this_05._size) {
											__this_06 = Wardraft_Arsenal_ArsenalCatalog.Get(__this_05);
											System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_05,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
											SStack_80._index = SStack_98._index;
											SStack_80._version = SStack_98._version;
											SStack_80._list = SStack_98._list;
											SStack_80._current = SStack_98._current;
											while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar8 = SStack_80._current, bVar4) {
												array = (pIVar18.klass._1).klass;
												if (array == null) {
													array = func_0x02600adc(string___TypeInfo,0);
												}
												pMVar12 = Method_System_Array_IndexOf<string>__;
												iVar5 = System_Array.IndexOf<object>(array,pIVar8, Method_System_Array_IndexOf<string>__);
												if (-1 < iVar5) {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar12 = 0x0;
													bVar4 = UnityEngine_Object.op_Inequality(__this_06, 0x0);
													if (bVar4) {
														item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_06,pIVar8,pMVar12);
													}
													else {
														item = 0x0;
													}
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar12 = 0x0;
													bVar4 = UnityEngine_Object.op_Inequality(item,null);
													if (bVar4) {
														pMVar11 = extraout_x1_08;
														if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
															pMVar11 = extraout_x1_09;
														}
														pSVar7 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar11);
														pSVar7 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar7,method_02);
														if (pSVar7 == null) {
															pMVar11 = extraout_x1_10;
															if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																pMVar11 = extraout_x1_11;
															}
															pSVar7 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar11);
															Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar7,pIVar8,pMVar12);
														}
													}
												}
											}
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
											values = func_0x02600adc(string___TypeInfo,5);
											if (values == null) goto LAB_02c8ac88;
											if ((int)values.Length == 0) goto LAB_02c8ac94;
											values[0] = "[Bundles] '";
											func_0x026009b8();
											if (pIVar18.klass == null) goto LAB_02c8ac88;
											if ((uint)values.Length < 2) {
		LAB_02c8ac94:
												ThrowIndexOutOfRangeException();
											}
											values[1] = (pIVar18.klass._1).parent;
											func_0x026009b8(values.m_Items + 1);
											if ((uint)values.Length < 3) goto LAB_02c8ac94;
											values[2] = "': ";
											func_0x026009b8(values.m_Items + 2);
											iStack_54 = __this_05._size;
											pSVar7 = System_Int32.ToString((int)&iStack_54);
											if ((uint)values.Length < 4) goto LAB_02c8ac94;
											values[3] = pSVar7;
											func_0x026009b8(values.m_Items + 3,pSVar7);
											if ((uint)values.Length < 5) goto LAB_02c8ac94;
											values[4] = " item(s) into the locker.";
											func_0x026009b8();
											pSVar7 = System_String.Concat(values);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar7);
											pMVar11 = extraout_x1_12;
										}
										pIVar17 = pIVar18.klass;
										if (pIVar17 != null) {
											if ((long)(pIVar17._1).generic_class < 1) {
												return;
											}
											pSVar7 = Wardraft_Arsenal_Entitlements.GrantKey((pIVar17._1).parent,pMVar11);
											if (pSVar7 == null) {
												return;
											}
											if (pIVar18.klass != null) {
												Wardraft_Arsenal_Wallet.GrantOnce(pSVar7,(longlong)(pIVar18.klass._1).generic_class,pMVar12);
												return;
											}
										}
									}
								}
							}
						}
		LAB_02c8ac88:
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
	}

	private static void Set(Renderer r, Texture t)
	{
		UnityEngine_MaterialPropertyBlock_o *this;

		this =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(this);
		if (r != null) {
			UnityEngine_Renderer.GetPropertyBlock(r,this);
			if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this != null) {
				UnityEngine_MaterialPropertyBlock.SetTexture(this,Wardraft_CargoPlane_Shop_BundleStation.MainId,t);
				if (pcRam0000000005e1a1c0 == (code *)0x0) {
					pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1c0)(r,this);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private bool get_Owned()
	{
		ushort uVar1;
		ushort uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		System_String_o *pSVar7;
		Wardraft_Arsenal_IEntitlements_o *pWVar8;
		VirtualInvokeData *pVVar9;
		System_Collections_Generic_HashSet_string__o *pSVar10;
		System_InvalidOperationException_o *__this_00;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar11;
		Wardraft_Arsenal_IEntitlements_c *pWVar12;
		System_Int32_array *pSVar13;
		ulonglong uVar14;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar15;
		ulong uVar16;
		int *piVar17;
		Wardraft_Arsenal_BundleDefinition_o *x;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar18;
		Il2CppObject *pIVar19;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar20;
		uint uVar21;
		int iVar22;

		x = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar5) {
			return false;
		}
		pSVar7 = this.bundle.sku;
		bVar5 = System_String.IsNullOrEmpty(pSVar7);
		if (bVar5) {
			bVar5 = false;
		}
		else {
			pWVar8 = Wardraft_Arsenal_Entitlements.get_Current((ulong)bVar5);
			pWVar12 = pWVar8.klass;
			uVar1._0_1_ = (pWVar12._2).rank;
			uVar1._1_1_ = (pWVar12._2).minimumAlignment;
			uVar16 = (ulong)uVar1;
			if (uVar16 != 0) {
				piVar17 = &((pWVar12._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
						pVVar9 = pWVar12.vtable + *piVar17;
						goto LAB_02c89214;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pWVar8,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c89214:
			uVar16 = (*pVVar9.methodPtr)(pWVar8,pSVar7,pVVar9.method);
			if ((uVar16 & 1) == 0) {
				bVar5 = System_String.IsNullOrEmpty(pSVar7);
				if (bVar5) {
					return false;
				}
				pSVar10 = Wardraft_Arsenal_Entitlements.get_SrvSet();
				pMVar4 = Method_System_Collections_Generic_HashSet<string>_Contains__;
				if (pSVar10._buckets != null) {
					iVar6 = FUN_0469ccb8(pSVar10,pSVar7, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
					pSVar13 = pSVar10._buckets;
					if (pSVar13 == null) {
		LAB_04698560:
						ThrowNullReferenceException();
					}
					uVar21 = (uint)pSVar13.Length;
					iVar22 = 0;
					if (uVar21 != 0) {
						iVar22 = iVar6 / (int)uVar21;
					}
					uVar3 = iVar6 - iVar22 * uVar21;
					if (uVar21 <= uVar3) {
		LAB_04698520:
						ThrowIndexOutOfRangeException();
					}
					uVar21 = pSVar13[(int)uVar3] - 1;
					if (-1 < (int)uVar21) {
						pSVar20 = pSVar10._slots;
						if (pSVar20 == null) goto LAB_04698560;
						uVar14 = pSVar20.Length;
						iVar22 = 0;
						do {
							if ((uint)uVar14 <= uVar21) goto LAB_04698520;
							if (pSVar20[uVar21].hashCode == iVar6) {
								pSVar18 = pSVar10._comparer;
								if (pSVar18 == null) goto LAB_04698560;
								pIVar11 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x20);
								pIVar19 = pSVar20[uVar21].value;
								if (((pIVar11._2).field_0x6d & 1) == 0) {
									pIVar11 = func_0x025e34b4(pIVar11);
								}
								pSVar15 = pSVar18.klass;
								uVar2._0_1_ = (pSVar15._2).rank;
								uVar2._1_1_ = (pSVar15._2).minimumAlignment;
								uVar16 = (ulong)uVar2;
								if (uVar16 != 0) {
									piVar17 = &((pSVar15._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == pIVar11) {
											pVVar9 = pSVar15.vtable + *piVar17;
											goto LAB_046984bc;
										}
										uVar16 = uVar16 - 1;
										piVar17 = piVar17 + 4;
									} while (uVar16 != 0);
								}
								pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pSVar18,pIVar11,0);
		LAB_046984bc:
								uVar16 = (*pVVar9.methodPtr)(pSVar18,pIVar19,pSVar7,pVVar9.method);
								if ((uVar16 & 1) != 0) {
									return true;
								}
								uVar14 = pSVar20.Length;
							}
							if ((int)(uint)uVar14 <= iVar22) {
								func_0x02600a20(&System_InvalidOperationException_TypeInfo);
								__this_00 = func_0x02600c80();
								pSVar7 = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
								System_InvalidOperationException.ctor(__this_00,pSVar7);
								FUN_02600b5c(__this_00,pMVar4);
							}
							if ((uint)uVar14 <= uVar21) goto LAB_04698520;
							uVar21 = pSVar20[uVar21].next;
							iVar22 = iVar22 + 1;
						} while (-1 < (int)uVar21);
					}
				}
				return false;
			}
			bVar5 = true;
		}
		return bVar5;
	}

	private void Update()
	{
		UnityEngine_Texture2D_o **ppUVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		UnityEngine_Transform_o *__this_00;
		Il2CppObject *__this_01;
		Wardraft_Arsenal_IEntitlements_o *pWVar7;
		VirtualInvokeData *pVVar8;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *__this_02;
		System_Action_EconomyAnswer__o *__this_03;
		System_Collections_Generic_List_string__o *__this_04;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_05;
		System_Object_array *array;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_o *pSVar9;
		System_String_array *values;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *pMVar11;
		MethodInfo *extraout_x1_10;
		MethodInfo *in_x2;
		Wardraft_CargoPlane_Shop_BundleStation_StaticFields *pWVar12;
		Wardraft_Arsenal_IEntitlements_c *pWVar13;
		Wardraft_Arsenal_IEconomyServer_c *pWVar14;
		ulong uVar15;
		int *piVar16;
		Il2CppClass *pIVar17;
		Il2CppObject *pIVar18;
		UnityEngine_Object_o *x;
		UnityEngine_Renderer_o *r;
		System_Collections_Generic_IEnumerable_string__o *ids;
		UnityEngine_Texture_o *t;
		Wardraft_CargoPlane_Shop_BundleMonitor_o *x_00;
		Wardraft_Arsenal_IEconomyServer_o *pWVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o world;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_T__o *pSStack_80;
		undefined8 uStack_78;

		__this_00 = Wardraft_Weapons_LocalPlayerHead.Get(0x0, method,in_x2);
		fVar20 = UnityEngine_Time.get_unscaledTime();
		fVar21 = UnityEngine_Time.get_unscaledDeltaTime();
		bVar4 = this._Near_k__BackingField != false;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar5) {
			if (__this_00 == null) goto LAB_027391f0;
			world = UnityEngine_Transform.get_position(__this_00);
			pMVar10 = extraout_x1_01;
			if ((0.0001 < fVar21) && (this.hasLast != false)) {
				fVar22 = (this.lastHead).x;
				fVar24 = (this.lastHead).z;
				fVar22 = world.x - fVar22;
				fVar24 = world.z - fVar24;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar23 = this.speed;
				fVar24 = (float)NEON_fminnm(SQRT(fVar22 * fVar22 + 0.0 + fVar24 * fVar24) / fVar21,0x40400000);
				fVar22 = (float)func_0x05699b80(fVar21 / -0.08);
				fVar21 = 1.0 - fVar22;
				if (1.0 - fVar22 < 0.0) {
					fVar21 = 0.0;
				}
				this.speed = fVar23 + fVar21 * (fVar24 - fVar23);
				pMVar10 = extraout_x1_02;
			}
			bVar5 = this._Near_k__BackingField;
			(this.lastHead).x = world.x;
			(this.lastHead).y = world.y;
			(this.lastHead).z = world.z;
			this.hasLast = true;
			if (bVar5 == false) {
				bVar5 = Wardraft_CargoPlane_Shop_BundleStation.InWakeZone(this,world,pMVar10);
				if ((!bVar5) || (this.wakeMaxSpeed < this.speed)) {
					this.wakeSince = -1.0;
				}
				else {
					fVar21 = this.wakeSince;
					if (fVar21 < 0.0) {
						this.wakeSince = fVar20;
						fVar21 = fVar20;
					}
					if (this.wakeDwell <= fVar20 - fVar21) {
						this.offSince = -1.0;
						bVar4 = true;
					}
				}
			}
			else {
				bVar5 = Wardraft_CargoPlane_Shop_BundleStation.OnRug(this,world,pMVar10);
				if (bVar5) {
					this.offSince = -1.0;
				}
				else {
					fVar21 = this.offSince;
					if (this.offSince < 0.0) {
						this.offSince = fVar20;
						fVar21 = fVar20;
					}
					if ((0.0 <= fVar21) && (this.sleepAfter <= fVar20 - fVar21)) {
						bVar4 = false;
						this.wakeSince = -1.0;
					}
				}
			}
		}
		else {
			bVar4 = false;
			this.wakeSince = -1.0;
			this.hasLast = false;
		}
		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar12 = Wardraft_CargoPlane_Shop_BundleStation_TypeInfo.static_fields;
		if ((pWVar12.ForceNear).hasValue != false) {
			if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar12 = Wardraft_CargoPlane_Shop_BundleStation_TypeInfo.static_fields;
			}
			bVar4 = System_Nullable<bool>.get_Value(&pWVar12.ForceNear, Method_System_Nullable<bool>_get_Value__);
		}
		if (bVar4 != (this._Near_k__BackingField != false)) {
			this._Near_k__BackingField = bVar4;
			x_00 = this._monitor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar5) {
				if (this._monitor == null) {
		LAB_027391f0:
					ThrowNullReferenceException();
				}
				Wardraft_CargoPlane_Shop_BundleMonitor.SetOn(this._monitor,bVar4);
			}
		}
		if ((this.noticeUntil <= 0.0) || (fVar20 = UnityEngine_Time.get_time(), fVar20 <= this.noticeUntil)) {
			return;
		}
		this.noticeUntil = -1.0;
		pMVar10 = 0x1;
		bVar4 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,pMVar10);
		this.key = (uint)bVar4;
		x = this.buyLabel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar10 = 0x0;
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar4) {
			r = this.buyLabel;
			ppUVar1 = &this.ownedTex;
			if (this.key != 1) {
				ppUVar1 = &this.priceTex;
			}
			t = *ppUVar1;
			if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Shop_BundleStation.Set(r,t,pMVar10);
		}
		if (this.key != 1) {
			return;
		}
		pIVar17 = this.bundle;
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSStack_80 = 0x0;
		uStack_78._0_4_ = 0;
		uStack_78._4_4_ = 0;
		__this_01 =  func_0x02600c80(Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_TypeInfo);
		System_Object.ctor(__this_01);
		if (__this_01 == null) goto LAB_02c8ac88;
		pIVar18 = __this_01 + 1;
		pIVar18.klass = pIVar17;
		func_0x026009b8(pIVar18,pIVar17);
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_BundleGrants.SuppressForTests == false) {
			pIVar17 = pIVar18.klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pIVar17,null);
			if (!bVar4) {
				pIVar17 = pIVar18.klass;
				if (pIVar17 != null) {
					if (*(char *)&(pIVar17._1).element_class != '\0') {
						return;
					}
					bVar4 = System_String.IsNullOrEmpty((pIVar17._1).parent);
					if (bVar4) {
						return;
					}
					pWVar7 = Wardraft_Arsenal_Entitlements.get_Current();
					if ((pIVar18.klass != null) && (pWVar7 != null)) {
						pWVar13 = pWVar7.klass;
						pIVar17 = (pIVar18.klass._1).parent;
						uVar2._0_1_ = (pWVar13._2).rank;
						uVar2._1_1_ = (pWVar13._2).minimumAlignment;
						uVar15 = (ulong)uVar2;
						if (uVar15 != 0) {
							piVar16 = &((pWVar13._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
									pVVar8 = pWVar13.vtable + *piVar16;
									goto LAB_02c8a790;
								}
								uVar15 = uVar15 - 1;
								piVar16 = piVar16 + 4;
							} while (uVar15 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c8a790:
						pMVar10 = pVVar8.method;
						uVar15 = (*pVVar8.methodPtr)(pWVar7,pIVar17);
						if ((uVar15 & 1) == 0) {
							return;
						}
						method_00 = Wardraft_Arsenal_Economy_TypeInfo;
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar4 = Wardraft_Arsenal_Economy.get_Active(method_00);
						if (bVar4) {
							method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								method_01 = func_0x02600b6c();
							}
							collection = Wardraft_Arsenal_ArsenalStore.get_Owned(method_01);
							__this_02 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
							System_Collections_Generic_HashSet<object>.ctor(__this_02,collection,  Method_System_Collections_Generic_HashSet<string>__ctor__);
							__this_01[1].monitor = __this_02;
							func_0x026009b8(&__this_01[1].monitor,__this_02);
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar6 = Wardraft_Arsenal_BundleGrants. _ServerCalls_k__BackingField;
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = iVar6 + 1;
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pIVar18.klass != null) {
								pIVar17 = (pIVar18.klass._1).parent;
								pWVar19 = Wardraft_Arsenal_Economy._Server_k__BackingField;
								__this_03 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
								System_Action<EconomyAnswer>.ctor(__this_03,__this_01, (longlong) Method_Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_<Apply>b__0__, 0x0);
								if (pWVar19 != null) {
									pWVar14 = pWVar19.klass;
									uVar3._0_1_ = (pWVar14._2).rank;
									uVar3._1_1_ = (pWVar14._2).minimumAlignment;
									uVar15 = (ulong)uVar3;
									if (uVar15 != 0) {
										piVar16 = &((pWVar14._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
												pVVar8 = pWVar14.vtable + (*piVar16 + 1);
												goto LAB_02c8ac54;
											}
											uVar15 = uVar15 - 1;
											piVar16 = piVar16 + 4;
										} while (uVar15 != 0);
									}
									pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar19,Wardraft_Arsenal_IEconomyServer_TypeInfo,1);
		LAB_02c8ac54:
									(*pVVar8.methodPtr)(pWVar19,pIVar17,__this_03,pVVar8.method);
									return;
								}
							}
						}
						else if (pIVar18.klass != null) {
							ids = (pIVar18.klass._1).interopData;
							pMVar11 = extraout_x1_03;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar11 = extraout_x1_04;
							}
							__this_04 = Wardraft_Arsenal_ArsenalStore.Grant(ids,pMVar11);
							if (__this_04 != null) {
								pMVar11 = extraout_x1_05;
								if (0 < __this_04._size) {
									__this_05 = Wardraft_Arsenal_ArsenalCatalog.Get(__this_04);
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_04,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
									uStack_78._0_4_ = SStack_98._index;
									uStack_78._4_4_ = SStack_98._version;
									pSStack_80 = SStack_98._list;
									while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext( &pSStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), bVar4) {
										array = (pIVar18.klass._1).klass;
										if (array == null) {
											array = func_0x02600adc(string___TypeInfo,0);
										}
										pMVar10 = Method_System_Array_IndexOf<string>__;
										iVar6 = System_Array.IndexOf<object>(array,SStack_98._current, Method_System_Array_IndexOf<string>__);
										if (-1 < iVar6) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar10 = 0x0;
											bVar4 = UnityEngine_Object.op_Inequality(__this_05,null);
											if (bVar4) {
												item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_05,SStack_98._current,pMVar10);
											}
											else {
												item = 0x0;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar10 = 0x0;
											bVar4 = UnityEngine_Object.op_Inequality(item,null);
											if (bVar4) {
												pMVar11 = extraout_x1_06;
												if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar11 = extraout_x1_07;
												}
												pSVar9 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar11);
												pSVar9 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar9,method_02);
												if (pSVar9 == null) {
													pMVar11 = extraout_x1_08;
													if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar11 = extraout_x1_09;
													}
													pSVar9 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar11);
													Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar9,SStack_98._current,pMVar10);
												}
											}
										}
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&pSStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
									values = func_0x02600adc(string___TypeInfo,5);
									if (values == null) goto LAB_02c8ac88;
									if ((int)values.Length == 0) goto LAB_02c8ac94;
									values[0] = "[Bundles] '";
									func_0x026009b8();
									if (pIVar18.klass == null) goto LAB_02c8ac88;
									if ((uint)values.Length < 2) {
		LAB_02c8ac94:
										ThrowIndexOutOfRangeException();
									}
									values[1] = (pIVar18.klass._1).parent;
									func_0x026009b8(values.m_Items + 1);
									if ((uint)values.Length < 3) goto LAB_02c8ac94;
									values[2] = "': ";
									func_0x026009b8(values.m_Items + 2);
									pSVar9 = System_Int32.ToString((int)&stack0xffffffffffffffac);
									if ((uint)values.Length < 4) goto LAB_02c8ac94;
									values[3] = pSVar9;
									func_0x026009b8(values.m_Items + 3,pSVar9);
									if ((uint)values.Length < 5) goto LAB_02c8ac94;
									values[4] = " item(s) into the locker.";
									func_0x026009b8();
									pSVar9 = System_String.Concat(values);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar9);
									pMVar11 = extraout_x1_10;
								}
								pIVar17 = pIVar18.klass;
								if (pIVar17 != null) {
									if ((long)(pIVar17._1).generic_class < 1) {
										return;
									}
									pSVar9 = Wardraft_Arsenal_Entitlements.GrantKey((pIVar17._1).parent,pMVar11);
									if (pSVar9 == null) {
										return;
									}
									if (pIVar18.klass != null) {
										Wardraft_Arsenal_Wallet.GrantOnce(pSVar9,(longlong)(pIVar18.klass._1).generic_class,pMVar10);
										return;
									}
								}
							}
						}
					}
				}
		LAB_02c8ac88:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public float get_HeadSpeed()
	{
		return this.speed;
	}

	public bool InWakeZone(Vector3 world)
	{
		bool bVar1;
		UnityEngine_Vector3_o UVar2;

		UVar2 = Wardraft_CargoPlane_Shop_BundleStation.Local(this,world,method);
		if ((((this.rugSize).x * 0.5 * this.wakeInner < ABS(UVar2.x)) || (this.wakeInner * (this.rugSize).y * 0.5 < ABS(UVar2.z))) || (UVar2.y < (this.rugHeight).x)) {
			bVar1 = false;
		}
		else {
			bVar1 = UVar2.y <= this.wakeHeadMax;
		}
		return bVar1;
	}

	private Vector3 Local(Vector3 world)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Quaternion_o UVar6;
		UnityEngine_Vector3_o point;

		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar3 = UnityEngine_Transform.get_lossyScale(pUVar1);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar6 = UnityEngine_Transform.get_rotation(pUVar1);
				UVar6 = UnityEngine_Quaternion.Inverse(UVar6);
				pUVar1 = UnityEngine_Component.get_transform(this);
				if (pUVar1 != null) {
					UVar4 = UnityEngine_Transform.get_position(pUVar1);
					point.x = world.x - UVar4.x;
					point.y = world.y - UVar4.y;
					point.z = world.z - UVar4.z;
					UVar4 = UnityEngine_Quaternion.op_Multiply(UVar6,point);
					fVar2 = UVar3.x;
					if (UVar3.x <= 0.0001) {
						fVar2 = 0.0001;
					}
					UVar5.y = UVar4.y - UVar3.y * (this.rugCenter).y;
					UVar5.x = UVar4.x / fVar2 - (this.rugCenter).x;
					UVar5.z = UVar4.z / UVar3.z - (this.rugCenter).z;
					return UVar5;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool OnRug(Vector3 world)
	{
		bool bVar1;
		UnityEngine_Vector3_o UVar2;

		UVar2 = Wardraft_CargoPlane_Shop_BundleStation.Local(this,world,method);
		if ((((this.rugSize).x * 0.5 < ABS(UVar2.x)) || ((this.rugSize).y * 0.5 < ABS(UVar2.z))) || (UVar2.y < (this.rugHeight).x)) {
			bVar1 = false;
		}
		else {
			bVar1 = UVar2.y <= (this.rugHeight).y;
		}
		return bVar1;
	}

	private void OnBuyKey()
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		Wardraft_Arsenal_GorePackSku_o *pWVar4;
		Il2CppClass *__this_00;
		Il2CppObject *__this_01;
		MethodInfo *method_00;
		Wardraft_Arsenal_IEntitlements_o *pWVar5;
		System_Action_bool__o *pSVar6;
		VirtualInvokeData *pVVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		Wardraft_Arsenal_IEntitlements_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Arsenal_BundleDefinition_o *x;
		System_String_o *pSVar11;
		float fVar12;

		x = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
			return;
		}
		if (this.bundle != null) {
			if (this.bundle.comingSoon != false) {
				return;
			}
			bVar3 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,method_01);
			if (bVar3) {
				return;
			}
			if (this.buying != false) {
				return;
			}
			if (this.bundle != null) {
				pSVar11 = this.bundle.sku;
				if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Arsenal_OgBadgeSale.IsBuyable(pSVar11);
				if (!bVar3) {
					return;
				}
				fVar12 = UnityEngine_Time.get_unscaledTime();
				if (fVar12 - this.lastPress < this.pressGuard) {
					return;
				}
				fVar12 = UnityEngine_Time.get_unscaledTime();
				this.lastPress = fVar12;
				this.buying = true;
				if (this.bundle != null) {
					pSVar11 = this.bundle.sku;
					pWVar4 = Wardraft_Arsenal_GorePackSku.Get();
					if (pWVar4 != null) {
						bVar3 = System_String.op_Equality(pSVar11,pWVar4.sku);
						if (bVar3) {
							__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
							System_Action<bool>.ctor(__this_00,this, (longlong) Method_Wardraft_CargoPlane_Shop_BundleStation_<OnBuyKey>g__Done_64_0__, 0x0);
							__this_01 =  func_0x02600c80(Wardraft_Arsenal_GorePackEntitlement_<>c__DisplayClass14_0_TypeInfo);
							System_Object.ctor(__this_01);
							if (__this_01 != null) {
								__this_01[1].klass = __this_00;
								method_00 = func_0x026009b8(__this_01 + 1,__this_00);
								pWVar5 = Wardraft_Arsenal_Entitlements.get_Current(method_00);
								pWVar4 = Wardraft_Arsenal_GorePackSku.Get(pWVar5);
								if (pWVar4 != null) {
									pSVar11 = pWVar4.sku;
									pSVar6 = func_0x02600c80(System_Action<bool>_TypeInfo);
									System_Action<bool>.ctor(pSVar6,__this_01, (longlong) Method_Wardraft_Arsenal_GorePackEntitlement_<>c__DisplayClass14_0_<Buy>b__0__,null);
									if (pWVar5 != null) {
										pWVar8 = pWVar5.klass;
										uVar2._0_1_ = (pWVar8._2).rank;
										uVar2._1_1_ = (pWVar8._2).minimumAlignment;
										uVar9 = (ulong)uVar2;
										if (uVar9 != 0) {
											piVar10 = &((pWVar8._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
													pVVar7 = pWVar8.vtable + (*piVar10 + 1);
													goto LAB_02c94df0;
												}
												uVar9 = uVar9 - 1;
												piVar10 = piVar10 + 4;
											} while (uVar9 != 0);
										}
										pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar5,Wardraft_Arsenal_IEntitlements_TypeInfo,1);
		LAB_02c94df0:
										(*pVVar7.methodPtr)(pWVar5,pSVar11,pSVar6,pVVar7.method);
										return;
									}
								}
							}
							ThrowNullReferenceException();
						}
						pWVar5 = Wardraft_Arsenal_Entitlements.get_Current();
						if (this.bundle != null) {
							pSVar11 = this.bundle.sku;
							pSVar6 = func_0x02600c80(System_Action<bool>_TypeInfo);
							System_Action<bool>.ctor(pSVar6,this, (longlong) Method_Wardraft_CargoPlane_Shop_BundleStation_<OnBuyKey>g__Done_64_0__, 0x0);
							if (pWVar5 != null) {
								pWVar8 = pWVar5.klass;
								uVar1._0_1_ = (pWVar8._2).rank;
								uVar1._1_1_ = (pWVar8._2).minimumAlignment;
								uVar9 = (ulong)uVar1;
								if (uVar9 != 0) {
									piVar10 = &((pWVar8._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
											pVVar7 = pWVar8.vtable + (*piVar10 + 1);
											goto LAB_02739604;
										}
										uVar9 = uVar9 - 1;
										piVar10 = piVar10 + 4;
									} while (uVar9 != 0);
								}
								pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar5,Wardraft_Arsenal_IEntitlements_TypeInfo,1);
		LAB_02739604:
								(*pVVar7.methodPtr)(pWVar5,pSVar11,pSVar6,pVVar7.method);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Refresh()
	{
		UnityEngine_Texture2D_o **ppUVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		Il2CppObject *pIVar6;
		Wardraft_Arsenal_IEntitlements_o *pWVar7;
		VirtualInvokeData *pVVar8;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Action_EconomyAnswer__o *__this_01;
		System_Collections_Generic_List_string__o *__this_02;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_03;
		System_Object_array *array;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_o *pSVar9;
		System_String_array *values;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar11;
		MethodInfo *extraout_x1_07;
		Wardraft_Arsenal_IEntitlements_c *pWVar12;
		Wardraft_Arsenal_IEconomyServer_c *pWVar13;
		ulong uVar14;
		int *piVar15;
		Il2CppClass *pIVar16;
		Il2CppObject *pIVar17;
		UnityEngine_Object_o *x;
		UnityEngine_Renderer_o *r;
		System_Collections_Generic_IEnumerable_string__o *ids;
		UnityEngine_Texture_o *t;
		Wardraft_Arsenal_IEconomyServer_o *pWVar18;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_54;

		pMVar10 = 0x0;
		bVar4 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,pMVar10);
		if (this.key != (uint)bVar4) {
			this.key = (uint)bVar4;
			x = this.buyLabel;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar10 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar4) {
				r = this.buyLabel;
				ppUVar1 = &this.ownedTex;
				if (this.key != 1) {
					ppUVar1 = &this.priceTex;
				}
				t = *ppUVar1;
				if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Shop_BundleStation.Set(r,t,pMVar10);
			}
			if (this.key == 1) {
				pIVar16 = this.bundle;
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_80._list = 0x0;
				SStack_80._index = 0;
				SStack_80._version = 0;
				SStack_80._current = 0x0;
				iStack_54 = 0;
				pIVar6 =  func_0x02600c80(Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_TypeInfo);
				System_Object.ctor(pIVar6);
				if (pIVar6 == null) goto LAB_02c8ac88;
				pIVar17 = pIVar6 + 1;
				pIVar17.klass = pIVar16;
				func_0x026009b8(pIVar17,pIVar16);
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Arsenal_BundleGrants.SuppressForTests == false) {
					pIVar16 = pIVar17.klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(pIVar16,null);
					if (!bVar4) {
						pIVar16 = pIVar17.klass;
						if (pIVar16 != null) {
							if (*(char *)&(pIVar16._1).element_class != '\0') {
								return;
							}
							bVar4 = System_String.IsNullOrEmpty((pIVar16._1).parent);
							if (bVar4) {
								return;
							}
							pWVar7 = Wardraft_Arsenal_Entitlements.get_Current();
							if ((pIVar17.klass != null) && (pWVar7 != null)) {
								pWVar12 = pWVar7.klass;
								pIVar16 = (pIVar17.klass._1).parent;
								uVar2._0_1_ = (pWVar12._2).rank;
								uVar2._1_1_ = (pWVar12._2).minimumAlignment;
								uVar14 = (ulong)uVar2;
								if (uVar14 != 0) {
									piVar15 = &((pWVar12._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
											pVVar8 = pWVar12.vtable + *piVar15;
											goto LAB_02c8a790;
										}
										uVar14 = uVar14 - 1;
										piVar15 = piVar15 + 4;
									} while (uVar14 != 0);
								}
								pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c8a790:
								pMVar10 = pVVar8.method;
								uVar14 = (*pVVar8.methodPtr)(pWVar7,pIVar16);
								if ((uVar14 & 1) == 0) {
									return;
								}
								method_00 = Wardraft_Arsenal_Economy_TypeInfo;
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								bVar4 = Wardraft_Arsenal_Economy.get_Active(method_00);
								if (bVar4) {
									method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										method_01 = func_0x02600b6c();
									}
									collection = Wardraft_Arsenal_ArsenalStore.get_Owned(method_01);
									__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
									System_Collections_Generic_HashSet<object>.ctor(__this_00,collection,  Method_System_Collections_Generic_HashSet<string>__ctor__);
									pIVar6[1].monitor = __this_00;
									func_0x026009b8(&pIVar6[1].monitor,__this_00);
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar5 = Wardraft_Arsenal_BundleGrants. _ServerCalls_k__BackingField;
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = iVar5 + 1;
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pIVar17.klass != null) {
										pIVar16 = (pIVar17.klass._1).parent;
										pWVar18 = Wardraft_Arsenal_Economy. _Server_k__BackingField;
										__this_01 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
										System_Action<EconomyAnswer>.ctor(__this_01,pIVar6, (longlong) Method_Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_<Apply>b__0__,null);
										if (pWVar18 != null) {
											pWVar13 = pWVar18.klass;
											uVar3._0_1_ = (pWVar13._2).rank;
											uVar3._1_1_ = (pWVar13._2).minimumAlignment;
											uVar14 = (ulong)uVar3;
											if (uVar14 != 0) {
												piVar15 = &((pWVar13._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
														pVVar8 = pWVar13.vtable + (*piVar15 + 1);
														goto LAB_02c8ac54;
													}
													uVar14 = uVar14 - 1;
													piVar15 = piVar15 + 4;
												} while (uVar14 != 0);
											}
											pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar18,Wardraft_Arsenal_IEconomyServer_TypeInfo,1);
		LAB_02c8ac54:
											(*pVVar8.methodPtr)(pWVar18,pIVar16,__this_01,pVVar8.method);
											return;
										}
									}
								}
								else if (pIVar17.klass != null) {
									ids = (pIVar17.klass._1).interopData;
									pMVar11 = extraout_x1_00;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar11 = extraout_x1_01;
									}
									__this_02 = Wardraft_Arsenal_ArsenalStore.Grant(ids,pMVar11);
									if (__this_02 != null) {
										pMVar11 = extraout_x1_02;
										if (0 < __this_02._size) {
											__this_03 = Wardraft_Arsenal_ArsenalCatalog.Get(__this_02);
											System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_02,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
											SStack_80._index = SStack_98._index;
											SStack_80._version = SStack_98._version;
											SStack_80._list = SStack_98._list;
											SStack_80._current = SStack_98._current;
											while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar6 = SStack_80._current, bVar4) {
												array = (pIVar17.klass._1).klass;
												if (array == null) {
													array = func_0x02600adc(string___TypeInfo,0);
												}
												pMVar10 = Method_System_Array_IndexOf<string>__;
												iVar5 = System_Array.IndexOf<object>(array,pIVar6, Method_System_Array_IndexOf<string>__);
												if (-1 < iVar5) {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar10 = 0x0;
													bVar4 = UnityEngine_Object.op_Inequality(__this_03, 0x0);
													if (bVar4) {
														item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_03,pIVar6,pMVar10);
													}
													else {
														item = 0x0;
													}
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar10 = 0x0;
													bVar4 = UnityEngine_Object.op_Inequality(item,null);
													if (bVar4) {
														pMVar11 = extraout_x1_03;
														if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
															pMVar11 = extraout_x1_04;
														}
														pSVar9 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar11);
														pSVar9 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar9,method_02);
														if (pSVar9 == null) {
															pMVar11 = extraout_x1_05;
															if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																pMVar11 = extraout_x1_06;
															}
															pSVar9 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar11);
															Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar9,pIVar6,pMVar10);
														}
													}
												}
											}
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
											values = func_0x02600adc(string___TypeInfo,5);
											if (values == null) goto LAB_02c8ac88;
											if ((int)values.Length == 0) goto LAB_02c8ac94;
											values[0] = "[Bundles] '";
											func_0x026009b8();
											if (pIVar17.klass == null) goto LAB_02c8ac88;
											if ((uint)values.Length < 2) {
		LAB_02c8ac94:
												ThrowIndexOutOfRangeException();
											}
											values[1] = (pIVar17.klass._1).parent;
											func_0x026009b8(values.m_Items + 1);
											if ((uint)values.Length < 3) goto LAB_02c8ac94;
											values[2] = "': ";
											func_0x026009b8(values.m_Items + 2);
											iStack_54 = __this_02._size;
											pSVar9 = System_Int32.ToString((int)&iStack_54);
											if ((uint)values.Length < 4) goto LAB_02c8ac94;
											values[3] = pSVar9;
											func_0x026009b8(values.m_Items + 3,pSVar9);
											if ((uint)values.Length < 5) goto LAB_02c8ac94;
											values[4] = " item(s) into the locker.";
											func_0x026009b8();
											pSVar9 = System_String.Concat(values);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar9);
											pMVar11 = extraout_x1_07;
										}
										pIVar16 = pIVar17.klass;
										if (pIVar16 != null) {
											if ((long)(pIVar16._1).generic_class < 1) {
												return;
											}
											pSVar9 = Wardraft_Arsenal_Entitlements.GrantKey((pIVar16._1).parent,pMVar11);
											if (pSVar9 == null) {
												return;
											}
											if (pIVar17.klass != null) {
												Wardraft_Arsenal_Wallet.GrantOnce(pSVar9,(longlong)(pIVar17.klass._1).generic_class,pMVar10);
												return;
											}
										}
									}
								}
							}
						}
		LAB_02c8ac88:
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
	}

	private void Refresh(bool force)
	{
		UnityEngine_Texture2D_o **ppUVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		Il2CppObject *pIVar6;
		Wardraft_Arsenal_IEntitlements_o *pWVar7;
		VirtualInvokeData *pVVar8;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Action_EconomyAnswer__o *__this_01;
		System_Collections_Generic_List_string__o *__this_02;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_03;
		System_Object_array *array;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_o *pSVar9;
		System_String_array *values;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar11;
		Wardraft_Arsenal_IEntitlements_c *pWVar12;
		Wardraft_Arsenal_IEconomyServer_c *pWVar13;
		ulong uVar14;
		int *piVar15;
		Il2CppClass *pIVar16;
		Il2CppObject *pIVar17;
		UnityEngine_Object_o *x;
		UnityEngine_Renderer_o *r;
		System_Collections_Generic_IEnumerable_string__o *ids;
		UnityEngine_Texture_o *t;
		Wardraft_Arsenal_IEconomyServer_o *pWVar18;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_54;

		pMVar11 = (ulong)force;
		bVar4 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,pMVar11);
		if ((this.key != (uint)bVar4) || (force)) {
			this.key = (uint)bVar4;
			x = this.buyLabel;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar11 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar4) {
				r = this.buyLabel;
				ppUVar1 = &this.ownedTex;
				if (this.key != 1) {
					ppUVar1 = &this.priceTex;
				}
				t = *ppUVar1;
				if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Shop_BundleStation.Set(r,t,pMVar11);
			}
			if (this.key == 1) {
				pIVar16 = this.bundle;
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_80._list = 0x0;
				SStack_80._index = 0;
				SStack_80._version = 0;
				SStack_80._current = 0x0;
				iStack_54 = 0;
				pIVar6 =  func_0x02600c80(Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_TypeInfo);
				System_Object.ctor(pIVar6);
				if (pIVar6 == null) goto LAB_02c8ac88;
				pIVar17 = pIVar6 + 1;
				pIVar17.klass = pIVar16;
				func_0x026009b8(pIVar17,pIVar16);
				if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Arsenal_BundleGrants.SuppressForTests == false) {
					pIVar16 = pIVar17.klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(pIVar16,null);
					if (!bVar4) {
						pIVar16 = pIVar17.klass;
						if (pIVar16 != null) {
							if (*(char *)&(pIVar16._1).element_class != '\0') {
								return;
							}
							bVar4 = System_String.IsNullOrEmpty((pIVar16._1).parent);
							if (bVar4) {
								return;
							}
							pWVar7 = Wardraft_Arsenal_Entitlements.get_Current();
							if ((pIVar17.klass != null) && (pWVar7 != null)) {
								pWVar12 = pWVar7.klass;
								pIVar16 = (pIVar17.klass._1).parent;
								uVar2._0_1_ = (pWVar12._2).rank;
								uVar2._1_1_ = (pWVar12._2).minimumAlignment;
								uVar14 = (ulong)uVar2;
								if (uVar14 != 0) {
									piVar15 = &((pWVar12._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
											pVVar8 = pWVar12.vtable + *piVar15;
											goto LAB_02c8a790;
										}
										uVar14 = uVar14 - 1;
										piVar15 = piVar15 + 4;
									} while (uVar14 != 0);
								}
								pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c8a790:
								pMVar11 = pVVar8.method;
								uVar14 = (*pVVar8.methodPtr)(pWVar7,pIVar16);
								if ((uVar14 & 1) == 0) {
									return;
								}
								method_00 = Wardraft_Arsenal_Economy_TypeInfo;
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								bVar4 = Wardraft_Arsenal_Economy.get_Active(method_00);
								if (bVar4) {
									method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										method_01 = func_0x02600b6c();
									}
									collection = Wardraft_Arsenal_ArsenalStore.get_Owned(method_01);
									__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
									System_Collections_Generic_HashSet<object>.ctor(__this_00,collection,  Method_System_Collections_Generic_HashSet<string>__ctor__);
									pIVar6[1].monitor = __this_00;
									func_0x026009b8(&pIVar6[1].monitor,__this_00);
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar5 = Wardraft_Arsenal_BundleGrants. _ServerCalls_k__BackingField;
									if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = iVar5 + 1;
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pIVar17.klass != null) {
										pIVar16 = (pIVar17.klass._1).parent;
										pWVar18 = Wardraft_Arsenal_Economy. _Server_k__BackingField;
										__this_01 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
										System_Action<EconomyAnswer>.ctor(__this_01,pIVar6, (longlong) Method_Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_<Apply>b__0__,null);
										if (pWVar18 != null) {
											pWVar13 = pWVar18.klass;
											uVar3._0_1_ = (pWVar13._2).rank;
											uVar3._1_1_ = (pWVar13._2).minimumAlignment;
											uVar14 = (ulong)uVar3;
											if (uVar14 != 0) {
												piVar15 = &((pWVar13._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
														pVVar8 = pWVar13.vtable + (*piVar15 + 1);
														goto LAB_02c8ac54;
													}
													uVar14 = uVar14 - 1;
													piVar15 = piVar15 + 4;
												} while (uVar14 != 0);
											}
											pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar18,Wardraft_Arsenal_IEconomyServer_TypeInfo,1);
		LAB_02c8ac54:
											(*pVVar8.methodPtr)(pWVar18,pIVar16,__this_01,pVVar8.method);
											return;
										}
									}
								}
								else if (pIVar17.klass != null) {
									ids = (pIVar17.klass._1).interopData;
									pMVar10 = extraout_x1_00;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar10 = extraout_x1_01;
									}
									__this_02 = Wardraft_Arsenal_ArsenalStore.Grant(ids,pMVar10);
									if (__this_02 != null) {
										pMVar10 = extraout_x1_02;
										if (0 < __this_02._size) {
											__this_03 = Wardraft_Arsenal_ArsenalCatalog.Get(__this_02);
											System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_02,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
											SStack_80._index = SStack_98._index;
											SStack_80._version = SStack_98._version;
											SStack_80._list = SStack_98._list;
											SStack_80._current = SStack_98._current;
											while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar6 = SStack_80._current, bVar4) {
												array = (pIVar17.klass._1).klass;
												if (array == null) {
													array = func_0x02600adc(string___TypeInfo,0);
												}
												pMVar11 = Method_System_Array_IndexOf<string>__;
												iVar5 = System_Array.IndexOf<object>(array,pIVar6, Method_System_Array_IndexOf<string>__);
												if (-1 < iVar5) {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar11 = 0x0;
													bVar4 = UnityEngine_Object.op_Inequality(__this_03, 0x0);
													if (bVar4) {
														item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_03,pIVar6,pMVar11);
													}
													else {
														item = 0x0;
													}
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar11 = 0x0;
													bVar4 = UnityEngine_Object.op_Inequality(item,null);
													if (bVar4) {
														pMVar10 = extraout_x1_03;
														if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
															pMVar10 = extraout_x1_04;
														}
														pSVar9 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar10);
														pSVar9 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar9,method_02);
														if (pSVar9 == null) {
															pMVar10 = extraout_x1_05;
															if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
																pMVar10 = extraout_x1_06;
															}
															pSVar9 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar10);
															Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar9,pIVar6,pMVar11);
														}
													}
												}
											}
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
											values = func_0x02600adc(string___TypeInfo,5);
											if (values == null) goto LAB_02c8ac88;
											if ((int)values.Length == 0) goto LAB_02c8ac94;
											values[0] = "[Bundles] '";
											func_0x026009b8();
											if (pIVar17.klass == null) goto LAB_02c8ac88;
											if ((uint)values.Length < 2) {
		LAB_02c8ac94:
												ThrowIndexOutOfRangeException();
											}
											values[1] = (pIVar17.klass._1).parent;
											func_0x026009b8(values.m_Items + 1);
											if ((uint)values.Length < 3) goto LAB_02c8ac94;
											values[2] = "': ";
											func_0x026009b8(values.m_Items + 2);
											iStack_54 = __this_02._size;
											pSVar9 = System_Int32.ToString((int)&iStack_54);
											if ((uint)values.Length < 4) goto LAB_02c8ac94;
											values[3] = pSVar9;
											func_0x026009b8(values.m_Items + 3,pSVar9);
											if ((uint)values.Length < 5) goto LAB_02c8ac94;
											values[4] = " item(s) into the locker.";
											func_0x026009b8();
											pSVar9 = System_String.Concat(values);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar9);
											pMVar10 = extraout_x1_07;
										}
										pIVar16 = pIVar17.klass;
										if (pIVar16 != null) {
											if ((long)(pIVar16._1).generic_class < 1) {
												return;
											}
											pSVar9 = Wardraft_Arsenal_Entitlements.GrantKey((pIVar16._1).parent,pMVar10);
											if (pSVar9 == null) {
												return;
											}
											if (pIVar17.klass != null) {
												Wardraft_Arsenal_Wallet.GrantOnce(pSVar9,(longlong)(pIVar17.klass._1).generic_class,pMVar11);
												return;
											}
										}
									}
								}
							}
						}
		LAB_02c8ac88:
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
	}

	private void GrantCoins()
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		Il2CppObject *pIVar5;
		Wardraft_Arsenal_IEntitlements_o *pWVar6;
		VirtualInvokeData *pVVar7;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Action_EconomyAnswer__o *__this_01;
		System_Collections_Generic_List_string__o *__this_02;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_03;
		System_Object_array *array;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_o *pSVar8;
		System_String_array *values;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar9;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar10;
		Wardraft_Arsenal_IEntitlements_c *pWVar11;
		Wardraft_Arsenal_IEconomyServer_c *pWVar12;
		ulong uVar13;
		int *piVar14;
		Il2CppClass *pIVar15;
		Il2CppObject *pIVar16;
		System_Collections_Generic_IEnumerable_string__o *ids;
		Wardraft_Arsenal_IEconomyServer_o *pWVar17;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_54;

		pIVar15 = this.bundle;
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_BundleGrants_TypeInfo,method);
		}
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		iStack_54 = 0;
		pIVar5 =  func_0x02600c80(Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_TypeInfo);
		System_Object.ctor(pIVar5);
		if (pIVar5 == null) goto LAB_02c8ac88;
		pIVar16 = pIVar5 + 1;
		pIVar16.klass = pIVar15;
		func_0x026009b8(pIVar16,pIVar15);
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_BundleGrants.SuppressForTests == false) {
			pIVar15 = pIVar16.klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pIVar15,null);
			if (!bVar3) {
				pIVar15 = pIVar16.klass;
				if (pIVar15 != null) {
					if (*(char *)&(pIVar15._1).element_class != '\0') {
						return;
					}
					bVar3 = System_String.IsNullOrEmpty((pIVar15._1).parent);
					if (bVar3) {
						return;
					}
					pWVar6 = Wardraft_Arsenal_Entitlements.get_Current();
					if ((pIVar16.klass != null) && (pWVar6 != null)) {
						pWVar11 = pWVar6.klass;
						pIVar15 = (pIVar16.klass._1).parent;
						uVar1._0_1_ = (pWVar11._2).rank;
						uVar1._1_1_ = (pWVar11._2).minimumAlignment;
						uVar13 = (ulong)uVar1;
						if (uVar13 != 0) {
							piVar14 = &((pWVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
									pVVar7 = pWVar11.vtable + *piVar14;
									goto LAB_02c8a790;
								}
								uVar13 = uVar13 - 1;
								piVar14 = piVar14 + 4;
							} while (uVar13 != 0);
						}
						pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar6,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c8a790:
						pMVar10 = pVVar7.method;
						uVar13 = (*pVVar7.methodPtr)(pWVar6,pIVar15);
						if ((uVar13 & 1) == 0) {
							return;
						}
						method_00 = Wardraft_Arsenal_Economy_TypeInfo;
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar3 = Wardraft_Arsenal_Economy.get_Active(method_00);
						if (bVar3) {
							method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								method_01 = func_0x02600b6c();
							}
							collection = Wardraft_Arsenal_ArsenalStore.get_Owned(method_01);
							__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
							System_Collections_Generic_HashSet<object>.ctor(__this_00,collection,  Method_System_Collections_Generic_HashSet<string>__ctor__);
							pIVar5[1].monitor = __this_00;
							func_0x026009b8(&pIVar5[1].monitor,__this_00);
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar4 = Wardraft_Arsenal_BundleGrants. _ServerCalls_k__BackingField;
							if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = iVar4 + 1;
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pIVar16.klass != null) {
								pIVar15 = (pIVar16.klass._1).parent;
								pWVar17 = Wardraft_Arsenal_Economy._Server_k__BackingField;
								__this_01 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
								System_Action<EconomyAnswer>.ctor(__this_01,pIVar5, (longlong) Method_Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_<Apply>b__0__, 0x0);
								if (pWVar17 != null) {
									pWVar12 = pWVar17.klass;
									uVar2._0_1_ = (pWVar12._2).rank;
									uVar2._1_1_ = (pWVar12._2).minimumAlignment;
									uVar13 = (ulong)uVar2;
									if (uVar13 != 0) {
										piVar14 = &((pWVar12._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
												pVVar7 = pWVar12.vtable + (*piVar14 + 1);
												goto LAB_02c8ac54;
											}
											uVar13 = uVar13 - 1;
											piVar14 = piVar14 + 4;
										} while (uVar13 != 0);
									}
									pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar17,Wardraft_Arsenal_IEconomyServer_TypeInfo,1);
		LAB_02c8ac54:
									(*pVVar7.methodPtr)(pWVar17,pIVar15,__this_01,pVVar7.method);
									return;
								}
							}
						}
						else if (pIVar16.klass != null) {
							ids = (pIVar16.klass._1).interopData;
							pMVar9 = extraout_x1_00;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar9 = extraout_x1_01;
							}
							__this_02 = Wardraft_Arsenal_ArsenalStore.Grant(ids,pMVar9);
							if (__this_02 != null) {
								pMVar9 = extraout_x1_02;
								if (0 < __this_02._size) {
									__this_03 = Wardraft_Arsenal_ArsenalCatalog.Get(__this_02);
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_02,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
									SStack_80._index = SStack_98._index;
									SStack_80._version = SStack_98._version;
									SStack_80._list = SStack_98._list;
									SStack_80._current = SStack_98._current;
									while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar5 = SStack_80._current, bVar3) {
										array = (pIVar16.klass._1).klass;
										if (array == null) {
											array = func_0x02600adc(string___TypeInfo,0);
										}
										pMVar10 = Method_System_Array_IndexOf<string>__;
										iVar4 = System_Array.IndexOf<object>(array,pIVar5, Method_System_Array_IndexOf<string>__);
										if (-1 < iVar4) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar10 = 0x0;
											bVar3 = UnityEngine_Object.op_Inequality(__this_03,null);
											if (bVar3) {
												item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_03,pIVar5,pMVar10);
											}
											else {
												item = 0x0;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar10 = 0x0;
											bVar3 = UnityEngine_Object.op_Inequality(item,null);
											if (bVar3) {
												pMVar9 = extraout_x1_03;
												if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar9 = extraout_x1_04;
												}
												pSVar8 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar9);
												pSVar8 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar8,method_02);
												if (pSVar8 == null) {
													pMVar9 = extraout_x1_05;
													if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar9 = extraout_x1_06;
													}
													pSVar8 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar9);
													Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar8,pIVar5,pMVar10);
												}
											}
										}
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
									values = func_0x02600adc(string___TypeInfo,5);
									if (values == null) goto LAB_02c8ac88;
									if ((int)values.Length == 0) goto LAB_02c8ac94;
									values[0] = "[Bundles] '";
									func_0x026009b8();
									if (pIVar16.klass == null) goto LAB_02c8ac88;
									if ((uint)values.Length < 2) {
		LAB_02c8ac94:
										ThrowIndexOutOfRangeException();
									}
									values[1] = (pIVar16.klass._1).parent;
									func_0x026009b8(values.m_Items + 1);
									if ((uint)values.Length < 3) goto LAB_02c8ac94;
									values[2] = "': ";
									func_0x026009b8(values.m_Items + 2);
									iStack_54 = __this_02._size;
									pSVar8 = System_Int32.ToString((int)&iStack_54);
									if ((uint)values.Length < 4) goto LAB_02c8ac94;
									values[3] = pSVar8;
									func_0x026009b8(values.m_Items + 3,pSVar8);
									if ((uint)values.Length < 5) goto LAB_02c8ac94;
									values[4] = " item(s) into the locker.";
									func_0x026009b8();
									pSVar8 = System_String.Concat(values);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar8);
									pMVar9 = extraout_x1_07;
								}
								pIVar15 = pIVar16.klass;
								if (pIVar15 != null) {
									if ((long)(pIVar15._1).generic_class < 1) {
										return;
									}
									pSVar8 = Wardraft_Arsenal_Entitlements.GrantKey((pIVar15._1).parent,pMVar9);
									if (pSVar8 == null) {
										return;
									}
									if (pIVar16.klass != null) {
										Wardraft_Arsenal_Wallet.GrantOnce(pSVar8,(longlong)(pIVar16.klass._1).generic_class,pMVar10);
										return;
									}
								}
							}
						}
					}
				}
		LAB_02c8ac88:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnWallet(long balance)
	{
		int x;
		bool bVar1;
		Wardraft_CargoPlane_Shop_PixelFont_Canvas_o *__this_00;
		System_String_o *str0;
		System_String_o *pSVar2;
		UnityEngine_Texture2D_o *pUVar3;
		MethodInfo *method_00;
		UnityEngine_Texture2D_o *reuse;
		MethodInfo *in_x4;
		MethodInfo *method_01;
		MethodInfo *in_x7;
		UnityEngine_Texture2D_o **ppUVar4;
		UnityEngine_Texture_o *t;
		UnityEngine_Object_o *x_00;
		UnityEngine_Renderer_o *r;
		int iStack_34;
		UnityEngine_Color32_array *pUStack_28;

		pUStack_28 = 0x0;
		iStack_34 = 0;
		x_00 = this.walletLabel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar1) {
			return;
		}
		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_Shop_PixelFont_Canvas_TypeInfo);
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.ctor(__this_00,0x100,0x28,(UnityEngine_Color32_o)0xff111412,in_x4);
		if (__this_00 != null) {
			method_01 = 0xff34403c;
			Wardraft_CargoPlane_Shop_PixelFont_Canvas.Frame(__this_00,0,0,0x100,0x28,2,(UnityEngine_Color32_o)0xff34403c,in_x7);
			pSVar2 = "DRAFTS";
			Wardraft_CargoPlane_Shop_PixelFont_Canvas.Text(__this_00,10,0x1d,"WALLET",2,(UnityEngine_Color32_o)0xff6e7d78,method_01);
			str0 = Wardraft_Arsenal_Wallet.Format(balance);
			pSVar2 = System_String.Concat(str0," ",pSVar2);
			if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_PixelFont_TypeInfo);
			}
			if (pSVar2 != null) {
				x = 0xf6;
				if (pSVar2._stringLength != 0) {
					x = pSVar2._stringLength * -0xc + 0xf8;
				}
				method_00 = 0x1d;
				Wardraft_CargoPlane_Shop_PixelFont_Canvas.Text(__this_00,x,0x1d,pSVar2,2,(UnityEngine_Color32_o)0xff78c8e6,method_01);
				if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_Shop_BundleStation.CoinPixels(&pUStack_28,&iStack_34,method_00);
				if (bVar1) {
					pSVar2 = 0x1c;
					Wardraft_CargoPlane_Shop_PixelFont_Canvas.Image(__this_00,x + -0x1e,6,0x1c,pUStack_28,iStack_34,method_01);
				}
				ppUVar4 = &this.walletTex;
				reuse = *ppUVar4;
				pUVar3 = Wardraft_CargoPlane_Shop_PixelFont_Canvas.ToTexture(__this_00,"Wallet",reuse,pSVar2);
				*ppUVar4 = pUVar3;
				func_0x026009b8(ppUVar4,pUVar3);
				r = this.walletLabel;
				t = *ppUVar4;
				if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Shop_BundleStation.Set(r,t,reuse);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private Texture2D DrawPanel()
	{
		int iVar1;
		uint uVar2;
		System_ValueTuple_object__Color32__o item;
		System_ValueTuple_object__Color32__o item_00;
		System_ValueTuple_object__Color32__o item_01;
		bool bVar3;
		Wardraft_CargoPlane_Shop_PixelFont_Canvas_o *__this_00;
		ulong uVar4;
		System_Collections_Generic_List_T__o *__this_01;
		System_String_o *b;
		UnityEngine_Texture2D_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar6;
		System_String_o *pSVar7;
		MethodInfo *in_x4;
		MethodInfo *method_00;
		MethodInfo *in_x7;
		System_String_o **ppSVar8;
		System_Object_array *pSVar9;
		ulong uVar10;
		int iVar11;
		Wardraft_Arsenal_BundleDefinition_o *pWVar12;
		UnityEngine_Color32_o c;
		System_String_array *pSVar13;
		System_String_o *pSVar14;
		int scale;
		UnityEngine_Color32_o c_00;
		undefined1 auStack_b0 [8];
		UnityEngine_Color32_o UStack_a8;
		System_String_o *pSStack_a0;
		ulong uStack_98;
		int iStack_8c;
		UnityEngine_Color32_array *pUStack_88;
		undefined1 auStack_80 [8];
		undefined8 uStack_78;
		System_String_o *pSStack_70;
		ulong uStack_68;

		uStack_78._0_4_ = 0;
		uStack_78._4_4_ = 0;
		auStack_80 = (undefined1  [8])0x0;
		uStack_68 = 0;
		pSStack_70 = 0x0;
		pUStack_88 = 0x0;
		iStack_8c = 0;
		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_Shop_PixelFont_Canvas_TypeInfo,method);
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.ctor(__this_00,600,0x100,(UnityEngine_Color32_o)0xff0f1210,in_x4);
		pWVar12 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (bVar3) {
			pWVar12 = this.bundle;
			if (pWVar12 == null) goto LAB_02738754;
			uVar4 = func_0x026bdcf4((pWVar12.accent).r,(pWVar12.accent).g,(pWVar12.accent).b, (pWVar12.accent).a,0);
		}
		else {
			uVar4 = 0xff121ab2;
		}
		if (__this_00 == null) goto LAB_02738754;
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.Frame(__this_00,0,0,600,0x100,4,(UnityEngine_Color32_o)0xff38504a,in_x7);
		method_00 = 0xff222c28;
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.Frame(__this_00,8,8,0x248,0xf0,1,(UnityEngine_Color32_o)0xff222c28,in_x7);
		pWVar12 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (bVar3) {
			if (this.bundle == null) goto LAB_02738754;
			ppSVar8 = &this.bundle.title;
		}
		else {
			ppSVar8 = &"GORE BUNDLE";
		}
		pSVar14 = *ppSVar8;
		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pSVar14 == null) goto LAB_02738754;
		iVar11 = 5;
		if (pSVar14._stringLength * 0x24 + -6 < 0x21d || pSVar14._stringLength == 0) {
			iVar11 = 6;
		}
		c = (UnityEngine_Color32_o)(uVar4 & 0xffffffff);
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.TextCentered(__this_00,300,0xea,pSVar14,iVar11,c,method_00);
		pSVar14 = 0x208;
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.Fill(__this_00,0x28,iVar11 * -7 + 0xde,0x208,3,c,method_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Color32>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<object,_Color32>>.ctor(__this_01,  Method_System_Collections_Generic_List<ValueTuple<string,_Color32>>__ctor__);
		pWVar12 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (bVar3) {
			pWVar12 = this.bundle;
			if (pWVar12 == null) goto LAB_02738754;
			if (pWVar12.comingSoon == false) goto LAB_0273858c;
			auStack_b0 = (undefined1  [8])0x0;
			UStack_a8.rgba = 0;
			UStack_a8.r = 0;
			UStack_a8.g = 0;
			UStack_a8.b = 0;
			UStack_a8.a = 0;
			pSVar14 = Method_System_ValueTuple<string,_Color32>__ctor__;
			System_ValueTuple<object,_Color32>.ctor(auStack_b0, "NEW GEAR IS ON THE WAY",(UnityEngine_Color32_o)0xff8c9696, Method_System_ValueTuple<string,_Color32>__ctor__);
			pMVar6 = Method_System_Collections_Generic_List<ValueTuple<string,_Color32>>_Add__;
			if (__this_01 == null) goto LAB_02738754;
			item.Item2 = UStack_a8;
			item.Item1 = auStack_b0;
			pSVar9 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			if (pSVar9 == null) goto LAB_02738754;
			uVar2 = __this_01._size;
			if (uVar2 < (uint)pSVar9.Length) {
				__this_01._size = uVar2 + 1;
				pSVar9[(long)(int)uVar2 * 2] = auStack_b0;
				*(pSVar9.m_Items + (long)(int)uVar2 * 2 + 1) = UStack_a8;
				func_0x026009b8(pSVar9.m_Items + (long)(int)uVar2 * 2,0);
			}
			else {
				pSVar14 = *(System_String_o **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70);
				System_Collections_Generic_List<ValueTuple<object,_Color32>>.AddWithResize(__this_01,item,pSVar14);
			}
		}
		else {
			pWVar12 = this.bundle;
		LAB_0273858c:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
			if (bVar3) {
				if ((this.bundle == null) || (pSVar13 = this.bundle.bullets, pSVar13 == null)) goto LAB_02738754;
				if (0 < (int)pSVar13.Length) {
					uVar4 = 0;
					uVar10 = pSVar13.Length & 0xffffffff;
					do {
						auStack_b0 = (undefined1  [8])0x0;
						UStack_a8.rgba = 0;
						UStack_a8.r = 0;
						UStack_a8.g = 0;
						UStack_a8.b = 0;
						UStack_a8.a = 0;
						pSVar14 = Method_System_ValueTuple<string,_Color32>__ctor__;
						System_ValueTuple<object,_Color32>.ctor(auStack_b0, pSVar13[uVar4],(UnityEngine_Color32_o)0xffc8dade, Method_System_ValueTuple<string,_Color32>__ctor__);
						pMVar6 = Method_System_Collections_Generic_List<ValueTuple<string,_Color32>>_Add__;
						if (__this_01 == null) goto LAB_02738754;
						item_00.Item2 = UStack_a8;
						item_00.Item1 = auStack_b0;
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 == null) goto LAB_02738754;
						uVar2 = __this_01._size;
						if (uVar2 < (uint)pSVar9.Length) {
							__this_01._size = uVar2 + 1;
							pSVar9[(long)(int)uVar2 * 2] = auStack_b0;
							*(pSVar9.m_Items + (long)(int)uVar2 * 2 + 1) = UStack_a8;
							func_0x026009b8(pSVar9.m_Items + (long)(int)uVar2 * 2,0);
						}
						else {
							pSVar14 = *(System_String_o **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<ValueTuple<object,_Color32>>.AddWithResize(__this_01,item_00,pSVar14);
						}
						uVar2 = (uint)pSVar13.Length;
						uVar10 = (ulong)uVar2;
						uVar4 = uVar4 + 1;
					} while ((long)uVar4 < (long)(int)uVar2);
				}
			}
		}
		pWVar12 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		b = "";
		if (bVar3) {
			if (this.bundle == null) goto LAB_02738754;
			b = Wardraft_Arsenal_BundleDefinition.get_CoinLine(this.bundle);
		}
		if (b != null) {
			if (b._stringLength < 1) {
				if (__this_01 != null) {
		LAB_0273876c:
					iVar11 = iVar11 * -7 + 200;
					System_Collections_Generic_List<ValueTuple<object,_Color32>>.GetEnumerator(auStack_b0,__this_01,  Method_System_Collections_Generic_List<ValueTuple<string,_Color32>>_GetEnumerator__);
					scale = 3;
					uStack_78 = UStack_a8;
					auStack_80 = auStack_b0;
					uStack_68 = uStack_98;
					pSStack_70 = pSStack_a0;
		LAB_027387a0:
					bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_Color32>>.MoveNext(auStack_80,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Color32>>_MoveNext__);
					pSVar7 = pSStack_70;
					if (bVar3) {
						if (1 < scale) {
							do {
								if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar1 = pSVar7._stringLength;
								if ((iVar1 == 0) || ((iVar1 * 6 + -1) * scale + 0x2e < 0x231)) goto LAB_027387a0;
								bVar3 = 2 < scale;
								scale = scale + -1;
							} while (bVar3);
							scale = 1;
						}
						goto LAB_027387a0;
					}
					System_Collections_Generic_List_Enumerator<ValueTuple<object,_Color32>>.Dispose(auStack_80,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Color32>>_Dispose__);
					System_Collections_Generic_List<ValueTuple<object,_Color32>>.GetEnumerator(auStack_b0,__this_01,  Method_System_Collections_Generic_List<ValueTuple<string,_Color32>>_GetEnumerator__);
					uStack_78 = UStack_a8;
					auStack_80 = auStack_b0;
					uStack_68 = uStack_98;
					pSStack_70 = pSStack_a0;
					do {
						bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_Color32>>.MoveNext(auStack_80,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Color32>>_MoveNext__);
						pSVar7 = pSStack_70;
						if (!bVar3) {
							System_Collections_Generic_List_Enumerator<ValueTuple<object,_Color32>>.Dispose(auStack_80,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Color32>>_Dispose__);
							pUVar5 = Wardraft_CargoPlane_Shop_PixelFont_Canvas.ToTexture(__this_00,"BundlePanel",0x0, pSVar14);
							return pUVar5;
						}
						c_00 = (UnityEngine_Color32_o)(uStack_68 & 0xffffffff);
						pMVar6 = 0x0;
						bVar3 = System_String.op_Equality(pSStack_70,b);
						if ((bVar3) && (0 < b._stringLength)) {
							if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = Wardraft_CargoPlane_Shop_BundleStation.CoinPixels(&pUStack_88,&iStack_8c,pMVar6);
							if (!bVar3) goto LAB_027388f0;
							Wardraft_CargoPlane_Shop_PixelFont_Canvas.Image(__this_00,scale * -7 + 0x27,scale * -7 + iVar11 + -2,scale * 7 + 4,pUStack_88,iStack_8c,method_00);
						}
						else {
		LAB_027388f0:
							Wardraft_CargoPlane_Shop_PixelFont_Canvas.Fill(__this_00,0x1a,scale * -5 + iVar11,scale * 3,scale * 3,c,method_00);
						}
						Wardraft_CargoPlane_Shop_PixelFont_Canvas.Text(__this_00,0x2e,iVar11,pSVar7,scale,c_00,method_00);
						iVar11 = iVar11 + scale * -7 + -9;
						pSVar14 = pSVar7;
					} while( true );
				}
			}
			else {
				auStack_b0 = (undefined1  [8])0x0;
				UStack_a8.rgba = 0;
				UStack_a8.r = 0;
				UStack_a8.g = 0;
				UStack_a8.b = 0;
				UStack_a8.a = 0;
				pSVar14 = Method_System_ValueTuple<string,_Color32>__ctor__;
				System_ValueTuple<object,_Color32>.ctor(auStack_b0,b, (UnityEngine_Color32_o)0xff6ec4e8, Method_System_ValueTuple<string,_Color32>__ctor__);
				pMVar6 = Method_System_Collections_Generic_List<ValueTuple<string,_Color32>>_Add__;
				if (__this_01 != null) {
					item_01.Item2 = UStack_a8;
					item_01.Item1 = auStack_b0;
					pSVar9 = __this_01._items;
					__this_01._version = __this_01._version + 1;
					if (pSVar9 != null) {
						uVar2 = __this_01._size;
						if (uVar2 < (uint)pSVar9.Length) {
							__this_01._size = uVar2 + 1;
							pSVar9[(long)(int)uVar2 * 2] = auStack_b0;
							*(pSVar9.m_Items + (long)(int)uVar2 * 2 + 1) = UStack_a8;
							func_0x026009b8(pSVar9.m_Items + (long)(int)uVar2 * 2,0);
						}
						else {
							pSVar14 = *(System_String_o **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<ValueTuple<object,_Color32>>.AddWithResize(__this_01,item_01,pSVar14);
						}
						goto LAB_0273876c;
					}
				}
			}
		}
		LAB_02738754:
		ThrowNullReferenceException();
	}

	private static bool CoinPixels(out Color32[] px, out int size)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Texture2D_o *this;
		ulong uVar3;
		UnityEngine_Color32_array *pUVar4;
		UnityEngine_Color32_array **ppUVar5;
		Wardraft_CargoPlane_Shop_BundleStation_c *pWVar6;

		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleStation_TypeInfo);
		}
		pWVar6 = Wardraft_CargoPlane_Shop_BundleStation_TypeInfo;
		if (Wardraft_CargoPlane_Shop_BundleStation.coinPx == null) {
			this =  UnityEngine_Resources.Load<object>("UI/DraftsCoin", Method_UnityEngine_Resources_Load<Texture2D>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(this,null);
			if (bVar1) {
				if (this == null) goto LAB_02739b8c;
				uVar3 = (*(this.klass.vtable)._8_get_isReadable.methodPtr) (this,(this.klass.vtable)._8_get_isReadable.method);
				if ((uVar3 & 1) != 0) {
					pUVar4 = UnityEngine_Texture2D.GetPixels32(this);
					if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleStation_TypeInfo);
					}
					ppUVar5 = &Wardraft_CargoPlane_Shop_BundleStation.coinPx;
					*ppUVar5 = pUVar4;
					func_0x026009b8(ppUVar5,pUVar4);
					iVar2 = (*(this.klass.vtable)._4_get_width.methodPtr) (this,(this.klass.vtable)._4_get_width.method);
					pWVar6 = Wardraft_CargoPlane_Shop_BundleStation_TypeInfo;
					Wardraft_CargoPlane_Shop_BundleStation.coinSize = iVar2;
					goto LAB_02739b30;
				}
			}
			pUVar4 = func_0x02600adc(UnityEngine_Color32___TypeInfo,0);
			if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleStation_TypeInfo);
			}
			ppUVar5 = &Wardraft_CargoPlane_Shop_BundleStation.coinPx;
			*ppUVar5 = pUVar4;
			func_0x026009b8(ppUVar5,pUVar4);
			pWVar6 = Wardraft_CargoPlane_Shop_BundleStation_TypeInfo;
		}
		LAB_02739b30:
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar6);
			pWVar6 = Wardraft_CargoPlane_Shop_BundleStation_TypeInfo;
		}
		*px = pWVar6.static_fields.coinPx;
		func_0x026009b8(px);
		*size = Wardraft_CargoPlane_Shop_BundleStation.coinSize;
		if (*px != null) {
			return (int)(*px).Length != 0;
		}
		LAB_02739b8c:
		ThrowNullReferenceException();
	}

	private static Texture2D DrawKey(string s, Color32 col, bool check)
	{
		int iVar1;
		uint yTop;
		bool bVar2;
		Wardraft_CargoPlane_Shop_PixelFont_Canvas_o *this;
		System_String_o *value;
		UnityEngine_Texture_o *__this_00;
		MethodInfo *in_x4;
		MethodInfo *in_x6;
		int iVar3;
		int scale;
		int iVar4;

		this =  func_0x02600c80(Wardraft_CargoPlane_Shop_PixelFont_Canvas_TypeInfo);
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.ctor(this,0xc0,0x40,(UnityEngine_Color32_o)0x0,in_x4);
		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (s != null) {
			iVar3 = s._stringLength;
			iVar1 = 0;
			if (iVar3 != 0) {
				iVar1 = iVar3 * 0x18 + -4;
			}
			iVar4 = 0x8c;
			if (!check) {
				iVar4 = 0xaa;
			}
			scale = 3;
			if (iVar1 <= iVar4) {
				scale = 4;
			}
			if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				iVar3 = s._stringLength;
			}
			iVar4 = scale * 6 + 4;
			iVar1 = 0;
			if (iVar3 != 0) {
				iVar1 = (iVar3 * 6 + -1) * scale;
			}
			if (!check) {
				iVar4 = 0;
			}
			iVar1 = iVar1 + iVar4;
			if (iVar1 < 0) {
				iVar1 = iVar1 + 1;
			}
			if (this != null) {
				iVar1 = 0x60 - (iVar1 >> 1);
				yTop = (uint)(scale * 7) >> 1 | 0x20;
				Wardraft_CargoPlane_Shop_PixelFont_Canvas.Text(this,iVar1,yTop,s,scale,(UnityEngine_Color32_o)((ulong)col & 0xffffffff),in_x6);
				if (check) {
					if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar3 = 0;
					if (s._stringLength != 0) {
						iVar3 = (s._stringLength * 6 + -1) * scale;
					}
					Wardraft_CargoPlane_Shop_PixelFont_Canvas.Text(this,scale + iVar1 + iVar3 + 6,yTop,"",scale, (UnityEngine_Color32_o)((ulong)col & 0xffffffff),in_x6);
				}
				value = System_String.Concat("BuyKey_",s);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(0x0,null);
				if (!bVar2) {
					iVar1 = this.w;
					iVar3 = this.h;
					__this_00 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
					UnityEngine_Texture2D.ctor(__this_00,iVar1,iVar3,4,true);
					if (__this_00 != null) {
						UnityEngine_Object.set_name(__this_00,value);
						UnityEngine_Texture.set_filterMode(__this_00,2);
						UnityEngine_Texture.set_wrapMode(__this_00,1);
						UnityEngine_Texture.set_anisoLevel(__this_00,4);
						UnityEngine_Texture.set_mipMapBias(__this_00,-0.3);
						UnityEngine_Texture2D.SetPixels32(__this_00,this.px);
						UnityEngine_Texture2D.Apply(__this_00,true,false);
						return __this_00;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public void PressBuy()
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		Wardraft_Arsenal_GorePackSku_o *pWVar4;
		Il2CppClass *__this_00;
		Il2CppObject *__this_01;
		MethodInfo *method_00;
		Wardraft_Arsenal_IEntitlements_o *pWVar5;
		System_Action_bool__o *pSVar6;
		VirtualInvokeData *pVVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		Wardraft_Arsenal_IEntitlements_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Arsenal_BundleDefinition_o *x;
		System_String_o *pSVar11;
		float fVar12;

		this.lastPress = -10.0;
		x = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
			return;
		}
		if (this.bundle != null) {
			if (this.bundle.comingSoon != false) {
				return;
			}
			bVar3 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,method_01);
			if (bVar3) {
				return;
			}
			if (this.buying != false) {
				return;
			}
			if (this.bundle != null) {
				pSVar11 = this.bundle.sku;
				if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Arsenal_OgBadgeSale.IsBuyable(pSVar11);
				if (!bVar3) {
					return;
				}
				fVar12 = UnityEngine_Time.get_unscaledTime();
				if (fVar12 - this.lastPress < this.pressGuard) {
					return;
				}
				fVar12 = UnityEngine_Time.get_unscaledTime();
				this.lastPress = fVar12;
				this.buying = true;
				if (this.bundle != null) {
					pSVar11 = this.bundle.sku;
					pWVar4 = Wardraft_Arsenal_GorePackSku.Get();
					if (pWVar4 != null) {
						bVar3 = System_String.op_Equality(pSVar11,pWVar4.sku);
						if (bVar3) {
							__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
							System_Action<bool>.ctor(__this_00,this, (longlong) Method_Wardraft_CargoPlane_Shop_BundleStation_<OnBuyKey>g__Done_64_0__, 0x0);
							__this_01 =  func_0x02600c80(Wardraft_Arsenal_GorePackEntitlement_<>c__DisplayClass14_0_TypeInfo);
							System_Object.ctor(__this_01);
							if (__this_01 != null) {
								__this_01[1].klass = __this_00;
								method_00 = func_0x026009b8(__this_01 + 1,__this_00);
								pWVar5 = Wardraft_Arsenal_Entitlements.get_Current(method_00);
								pWVar4 = Wardraft_Arsenal_GorePackSku.Get(pWVar5);
								if (pWVar4 != null) {
									pSVar11 = pWVar4.sku;
									pSVar6 = func_0x02600c80(System_Action<bool>_TypeInfo);
									System_Action<bool>.ctor(pSVar6,__this_01, (longlong) Method_Wardraft_Arsenal_GorePackEntitlement_<>c__DisplayClass14_0_<Buy>b__0__,null);
									if (pWVar5 != null) {
										pWVar8 = pWVar5.klass;
										uVar2._0_1_ = (pWVar8._2).rank;
										uVar2._1_1_ = (pWVar8._2).minimumAlignment;
										uVar9 = (ulong)uVar2;
										if (uVar9 != 0) {
											piVar10 = &((pWVar8._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
													pVVar7 = pWVar8.vtable + (*piVar10 + 1);
													goto LAB_02c94df0;
												}
												uVar9 = uVar9 - 1;
												piVar10 = piVar10 + 4;
											} while (uVar9 != 0);
										}
										pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar5,Wardraft_Arsenal_IEntitlements_TypeInfo,1);
		LAB_02c94df0:
										(*pVVar7.methodPtr)(pWVar5,pSVar11,pSVar6,pVVar7.method);
										return;
									}
								}
							}
							ThrowNullReferenceException();
						}
						pWVar5 = Wardraft_Arsenal_Entitlements.get_Current();
						if (this.bundle != null) {
							pSVar11 = this.bundle.sku;
							pSVar6 = func_0x02600c80(System_Action<bool>_TypeInfo);
							System_Action<bool>.ctor(pSVar6,this, (longlong) Method_Wardraft_CargoPlane_Shop_BundleStation_<OnBuyKey>g__Done_64_0__, 0x0);
							if (pWVar5 != null) {
								pWVar8 = pWVar5.klass;
								uVar1._0_1_ = (pWVar8._2).rank;
								uVar1._1_1_ = (pWVar8._2).minimumAlignment;
								uVar9 = (ulong)uVar1;
								if (uVar9 != 0) {
									piVar10 = &((pWVar8._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
											pVVar7 = pWVar8.vtable + (*piVar10 + 1);
											goto LAB_02739604;
										}
										uVar9 = uVar9 - 1;
										piVar10 = piVar10 + 4;
									} while (uVar9 != 0);
								}
								pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar5,Wardraft_Arsenal_IEntitlements_TypeInfo,1);
		LAB_02739604:
								(*pVVar7.methodPtr)(pWVar5,pSVar11,pSVar6,pVVar7.method);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_BackKeyShown()
	{
		return false;
	}

	public string get_KeyText()
	{
		System_String_o *pSVar1;
		Wardraft_CargoPlane_Shop_BundleStation_KeyState_c *pWStack_38;
		undefined8 uStack_30;
		int iStack_28;

		pWStack_38 = Wardraft_CargoPlane_Shop_BundleStation_KeyState_TypeInfo;
		uStack_30 = 0xffffffffffffffff;
		iStack_28 = this.key;
		pSVar1 = System_Enum.ToString(&pWStack_38);
		return pSVar1;
	}

	public void .ctor()
	{
		undefined8 uVar1;

		(this.rugCenter).x = 0.45;
		(this.rugCenter).y = 0.0;
		this.sleepAfter = 1.0;
		this.pressGuard = 1.0;
		this.key = -1;
		this.lastPress = -10.0;
		this.wakeHeadMax = 2.2;
		this.wakeMaxSpeed = 1.0;
		this.wakeInner = 1.0;
		this.wakeDwell = 0.5;
		uVar1 = NEON_fmov(0xbf800000,4);
		(this.rugCenter).z = 0.0;
		(this.rugHeight).x = 0.2;
		(this.rugHeight).y = 3.2;
		(this.rugSize).x = 1.7;
		(this.rugSize).y = 1.6;
		this.noticeUntil = -1.0;
		this.offSince = (float)(int)uVar1;
		this.wakeSince = (float)(int)((ulong)uVar1 >> 0x20);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_MainTex");
		Wardraft_CargoPlane_Shop_BundleStation.MainId = iVar1;
		return;
	}

	[CompilerGenerated]
	private string <Start>b__49_0()
	{
		bool bVar1;
		Wardraft_Arsenal_IEntitlements_o *pWVar2;
		long *plVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		System_String_o **ppSVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		System_String_o *pSVar9;
		Wardraft_Arsenal_BundleDefinition_o *pWVar10;
		System_String_o *pSVar11;

		bVar1 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,method);
		if (bVar1) {
			return "OWNED";
		}
		pWVar10 = this.bundle;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar1) {
			pWVar10 = this.bundle;
			if (pWVar10 == null) goto LAB_027370a4;
			ppSVar5 = &pWVar10.priceText;
		}
		else {
			pWVar10 = this.bundle;
			ppSVar5 = &"$1.99";
		}
		pSVar11 = *ppSVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar1) {
			pWVar2 = Wardraft_Arsenal_Entitlements.get_Current();
			plVar3 = (long *)func_0x02600b70(pWVar2,Wardraft_Backend_IStorePrices_TypeInfo);
			if (plVar3 != (long *)0x0) {
				if (this.bundle == null) {
		LAB_027370a4:
					ThrowNullReferenceException();
				}
				lVar6 = *plVar3;
				pSVar9 = this.bundle.sku;
				uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
					do {
						if (*(Wardraft_Backend_IStorePrices_c **)(piVar8 + -2) == Wardraft_Backend_IStorePrices_TypeInfo) {
							puVar4 = (undefined8 *)(lVar6 + (long)*piVar8 * 0x10 + 0x138);
							goto LAB_0273706c;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(plVar3,Wardraft_Backend_IStorePrices_TypeInfo,0);
		LAB_0273706c:
				pSVar9 = (*(code *)*puVar4)(plVar3,pSVar9,puVar4[1]);
				bVar1 = System_String.IsNullOrEmpty(pSVar9);
				if (!bVar1) {
					return pSVar9;
				}
			}
		}
		return pSVar11;
	}

	[CompilerGenerated]
	private void <OnBuyKey>g__Done|64_0(bool ok)
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		long *plVar5;
		undefined8 *puVar6;
		Il2CppObject *pIVar7;
		Wardraft_Arsenal_IEntitlements_o *pWVar8;
		VirtualInvokeData *pVVar9;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Action_EconomyAnswer__o *__this_01;
		System_Collections_Generic_List_string__o *__this_02;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_03;
		System_Object_array *array;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_o *pSVar10;
		System_String_array *values;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar11;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar12;
		MethodInfo *extraout_x1_08;
		long lVar13;
		UnityEngine_Texture2D_o **ppUVar14;
		Wardraft_Arsenal_IEntitlements_c *pWVar15;
		Wardraft_Arsenal_IEconomyServer_c *pWVar16;
		ulong uVar17;
		int *piVar18;
		Il2CppClass *pIVar19;
		Il2CppObject *pIVar20;
		UnityEngine_Object_o *pUVar21;
		UnityEngine_Renderer_o *pUVar22;
		System_Collections_Generic_IEnumerable_string__o *ids;
		UnityEngine_Texture_o *pUVar23;
		Wardraft_Arsenal_IEconomyServer_o *pWVar24;
		float fVar25;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_54;

		pMVar11 = (ulong)ok;
		this.buying = false;
		if (ok) {
			this._Purchases_k__BackingField = this._Purchases_k__BackingField + 1;
			Wardraft_CargoPlane_Shop_BundleStation.GrantCoins(this,pMVar11);
			pMVar11 = 0x1;
			bVar3 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,pMVar11);
			this.key = (uint)bVar3;
			pUVar21 = this.buyLabel;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar11 = 0x0;
			bVar3 = UnityEngine_Object.op_Inequality(pUVar21,null);
			if (bVar3) {
				pUVar22 = this.buyLabel;
				ppUVar14 = &this.ownedTex;
				if (this.key != 1) {
					ppUVar14 = &this.priceTex;
				}
				pUVar23 = *ppUVar14;
				if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Shop_BundleStation.Set(pUVar22,pUVar23,pMVar11);
			}
			if (this.key != 1) {
				return;
			}
			pIVar19 = this.bundle;
			if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_80._list = 0x0;
			SStack_80._index = 0;
			SStack_80._version = 0;
			SStack_80._current = 0x0;
			iStack_54 = 0;
			pIVar7 =  func_0x02600c80(Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_TypeInfo);
			System_Object.ctor(pIVar7);
			if (pIVar7 == null) goto LAB_02c8ac88;
			pIVar20 = pIVar7 + 1;
			pIVar20.klass = pIVar19;
			func_0x026009b8(pIVar20,pIVar19);
			if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Arsenal_BundleGrants.SuppressForTests == false) {
				pIVar19 = pIVar20.klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pIVar19,null);
				if (!bVar3) {
					pIVar19 = pIVar20.klass;
					if (pIVar19 != null) {
						if (*(char *)&(pIVar19._1).element_class != '\0') {
							return;
						}
						bVar3 = System_String.IsNullOrEmpty((pIVar19._1).parent);
						if (bVar3) {
							return;
						}
						pWVar8 = Wardraft_Arsenal_Entitlements.get_Current();
						if ((pIVar20.klass != null) && (pWVar8 != null)) {
							pWVar15 = pWVar8.klass;
							pIVar19 = (pIVar20.klass._1).parent;
							uVar1._0_1_ = (pWVar15._2).rank;
							uVar1._1_1_ = (pWVar15._2).minimumAlignment;
							uVar17 = (ulong)uVar1;
							if (uVar17 != 0) {
								piVar18 = &((pWVar15._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
										pVVar9 = pWVar15.vtable + *piVar18;
										goto LAB_02c8a790;
									}
									uVar17 = uVar17 - 1;
									piVar18 = piVar18 + 4;
								} while (uVar17 != 0);
							}
							pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c8a790:
							pMVar11 = pVVar9.method;
							uVar17 = (*pVVar9.methodPtr)(pWVar8,pIVar19);
							if ((uVar17 & 1) == 0) {
								return;
							}
							method_00 = Wardraft_Arsenal_Economy_TypeInfo;
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							bVar3 = Wardraft_Arsenal_Economy.get_Active(method_00);
							if (bVar3) {
								method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
								if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
									method_01 = func_0x02600b6c();
								}
								collection = Wardraft_Arsenal_ArsenalStore.get_Owned(method_01);
								__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
								System_Collections_Generic_HashSet<object>.ctor(__this_00,collection,  Method_System_Collections_Generic_HashSet<string>__ctor__);
								pIVar7[1].monitor = __this_00;
								func_0x026009b8(&pIVar7[1].monitor,__this_00);
								if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar4 = Wardraft_Arsenal_BundleGrants. _ServerCalls_k__BackingField;
								if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Arsenal_BundleGrants._ServerCalls_k__BackingField = iVar4 + 1;
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pIVar20.klass != null) {
									pIVar19 = (pIVar20.klass._1).parent;
									pWVar24 = Wardraft_Arsenal_Economy._Server_k__BackingField;
									__this_01 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
									System_Action<EconomyAnswer>.ctor(__this_01,pIVar7, (longlong) Method_Wardraft_Arsenal_BundleGrants_<>c__DisplayClass1_0_<Apply>b__0__, 0x0);
									if (pWVar24 != null) {
										pWVar16 = pWVar24.klass;
										uVar2._0_1_ = (pWVar16._2).rank;
										uVar2._1_1_ = (pWVar16._2).minimumAlignment;
										uVar17 = (ulong)uVar2;
										if (uVar17 != 0) {
											piVar18 = &((pWVar16._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
													pVVar9 = pWVar16.vtable + (*piVar18 + 1);
													goto LAB_02c8ac54;
												}
												uVar17 = uVar17 - 1;
												piVar18 = piVar18 + 4;
											} while (uVar17 != 0);
										}
										pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Arsenal_IEconomyServer_TypeInfo,1);
		LAB_02c8ac54:
										(*pVVar9.methodPtr)(pWVar24,pIVar19,__this_01,pVVar9.method);
										return;
									}
								}
							}
							else if (pIVar20.klass != null) {
								ids = (pIVar20.klass._1).interopData;
								pMVar12 = extraout_x1_01;
								if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar12 = extraout_x1_02;
								}
								__this_02 = Wardraft_Arsenal_ArsenalStore.Grant(ids,pMVar12);
								if (__this_02 != null) {
									pMVar12 = extraout_x1_03;
									if (0 < __this_02._size) {
										__this_03 = Wardraft_Arsenal_ArsenalCatalog.Get(__this_02);
										System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_02,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
										SStack_80._index = SStack_98._index;
										SStack_80._version = SStack_98._version;
										SStack_80._list = SStack_98._list;
										SStack_80._current = SStack_98._current;
										while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar7 = SStack_80._current, bVar3) {
											array = (pIVar20.klass._1).klass;
											if (array == null) {
												array = func_0x02600adc(string___TypeInfo,0);
											}
											pMVar11 = Method_System_Array_IndexOf<string>__;
											iVar4 = System_Array.IndexOf<object>(array,pIVar7, Method_System_Array_IndexOf<string>__);
											if (-1 < iVar4) {
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pMVar11 = 0x0;
												bVar3 = UnityEngine_Object.op_Inequality(__this_03, 0x0);
												if (bVar3) {
													item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_03,pIVar7,pMVar11);
												}
												else {
													item = 0x0;
												}
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pMVar11 = 0x0;
												bVar3 = UnityEngine_Object.op_Inequality(item,null);
												if (bVar3) {
													pMVar12 = extraout_x1_04;
													if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar12 = extraout_x1_05;
													}
													pSVar10 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar12);
													pSVar10 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar10,method_03);
													if (pSVar10 == null) {
														pMVar12 = extraout_x1_06;
														if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
															pMVar12 = extraout_x1_07;
														}
														pSVar10 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar12);
														Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar10,pIVar7,pMVar11);
													}
												}
											}
										}
										System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
										values = func_0x02600adc(string___TypeInfo,5);
										if (values == null) goto LAB_02c8ac88;
										if ((int)values.Length == 0) goto LAB_02c8ac94;
										values[0] = "[Bundles] '";
										func_0x026009b8();
										if (pIVar20.klass == null) goto LAB_02c8ac88;
										if ((uint)values.Length < 2) {
		LAB_02c8ac94:
											ThrowIndexOutOfRangeException();
										}
										values[1] = (pIVar20.klass._1).parent;
										func_0x026009b8(values.m_Items + 1);
										if ((uint)values.Length < 3) goto LAB_02c8ac94;
										values[2] = "': ";
										func_0x026009b8(values.m_Items + 2);
										iStack_54 = __this_02._size;
										pSVar10 = System_Int32.ToString((int)&iStack_54);
										if ((uint)values.Length < 4) goto LAB_02c8ac94;
										values[3] = pSVar10;
										func_0x026009b8(values.m_Items + 3,pSVar10);
										if ((uint)values.Length < 5) goto LAB_02c8ac94;
										values[4] = " item(s) into the locker.";
										func_0x026009b8();
										pSVar10 = System_String.Concat(values);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.Log(pSVar10);
										pMVar12 = extraout_x1_08;
									}
									pIVar19 = pIVar20.klass;
									if (pIVar19 != null) {
										if ((long)(pIVar19._1).generic_class < 1) {
											return;
										}
										pSVar10 = Wardraft_Arsenal_Entitlements.GrantKey((pIVar19._1).parent,pMVar12);
										if (pSVar10 == null) {
											return;
										}
										if (pIVar20.klass != null) {
											Wardraft_Arsenal_Wallet.GrantOnce(pSVar10,(longlong)(pIVar20.klass._1).generic_class,pMVar11);
											return;
										}
									}
								}
							}
						}
					}
		LAB_02c8ac88:
					ThrowNullReferenceException();
				}
			}
			return;
		}
		Wardraft_CargoPlane_Shop_BundleStation.Refresh(this,true,method);
		bVar3 = Wardraft_CargoPlane_Shop_BundleStation.get_Owned(this,method_02);
		if (bVar3) {
			return;
		}
		pUVar21 = this.buyLabel;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar11 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(pUVar21,null);
		if (!bVar3) {
			return;
		}
		pWVar8 = Wardraft_Arsenal_Entitlements.get_Current();
		plVar5 = (long *)func_0x02600b70(pWVar8,Wardraft_Arsenal_IPurchaseInfo_TypeInfo);
		if (plVar5 == (long *)0x0) {
			pUVar22 = this.buyLabel;
		}
		else {
			lVar13 = *plVar5;
			uVar17 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(Wardraft_Arsenal_IPurchaseInfo_c **)(piVar18 + -2) == Wardraft_Arsenal_IPurchaseInfo_TypeInfo) {
						puVar6 = (undefined8 *)(lVar13 + (long)(*piVar18 + 2) * 0x10 + 0x138);
						goto LAB_0273a574;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			pMVar11 = 0x2;
			puVar6 = (undefined8 *)func_0x025e35b8(plVar5);
		LAB_0273a574:
			uVar17 = (*(code *)*puVar6)(plVar5,puVar6[1]);
			pUVar22 = this.buyLabel;
			if ((uVar17 & 1) == 0) {
				ppUVar14 = &this.failTex;
				goto LAB_0273a594;
			}
		}
		ppUVar14 = &this.noticeTex;
		LAB_0273a594:
		pUVar23 = *ppUVar14;
		if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Shop_BundleStation.Set(pUVar22,pUVar23,pMVar11);
		fVar25 = UnityEngine_Time.get_time();
		this.noticeUntil = fVar25 + 2.5;
		return;
	}
}

