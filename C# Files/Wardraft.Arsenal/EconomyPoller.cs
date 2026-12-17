// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public sealed class EconomyPoller : MonoBehaviour // TypeDefIndex: 1959
{
	// Fields
	[CompilerGenerated]
	private static EconomyPoller <Instance>k__BackingField; // 0x0
	private float next; // 0x20
	private float nextRepair; // 0x24
	private bool paused; // 0x28
	private bool resumed; // 0x29
	private bool wasInLobby; // 0x2A
	public static Nullable<bool> TestInLobby; // 0x8
	[CompilerGenerated]
	private static string <LastWhy>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <TimerPolls>k__BackingField; // 0x18
	[CompilerGenerated]
	private static int <ArrivePolls>k__BackingField; // 0x1C
	public static float TestInterval; // 0x20

	// Properties
	public static EconomyPoller Instance { get; set; }
	public static string LastWhy { get; set; }
	public static int TimerPolls { get; set; }
	public static int ArrivePolls { get; set; }
	private static float Interval { get; }
	public static bool InLobby { get; }

	// Methods

	[CompilerGenerated]
	public static EconomyPoller get_Instance()
	{
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_EconomyPoller._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(EconomyPoller value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_EconomyPoller_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
		}
		Wardraft_Arsenal_EconomyPoller._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Arsenal_EconomyPoller_TypeInfo.static_fields;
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
	public static string get_LastWhy()
	{
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_EconomyPoller._LastWhy_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastWhy(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Arsenal_EconomyPoller._LastWhy_k__BackingField;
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
	public static int get_TimerPolls()
	{
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_EconomyPoller._TimerPolls_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_TimerPolls(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
		}
		Wardraft_Arsenal_EconomyPoller._TimerPolls_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_ArrivePolls()
	{
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_EconomyPoller._ArrivePolls_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ArrivePolls(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
		}
		Wardraft_Arsenal_EconomyPoller._ArrivePolls_k__BackingField = value;
		return;
	}

	private static float get_Interval()
	{
		uint uVar1;
		Wardraft_Arsenal_Economy_StaticFields *pWVar2;
		float fVar3;

		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar3 = Wardraft_Arsenal_EconomyPoller.TestInterval;
		if (0.0 < fVar3) {
			if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				fVar3 = Wardraft_Arsenal_EconomyPoller.TestInterval;
			}
			return fVar3;
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
		if (pWVar2._PollUnsupported_k__BackingField == false) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
			}
			uVar1 = pWVar2.stuckTries;
			if (4 < (int)uVar1) {
				uVar1 = 5;
			}
			fVar3 = (float)(1 << (ulong)(uVar1 & 0x1f)) * 25.0;
			if (600.0 < fVar3) {
				fVar3 = 600.0;
			}
		}
		else {
			fVar3 = 240.0;
		}
		return fVar3;
	}

	public static bool get_InLobby()
	{
		bool bVar1;
		Wardraft_Arsenal_EconomyPoller_StaticFields *pWVar2;

		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Arsenal_EconomyPoller_TypeInfo.static_fields;
		if ((pWVar2.TestInLobby).hasValue == false) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (bVar1) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
				if (!bVar1) {
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Loading_LoadingScreen.get_Active();
					return !bVar1;
				}
			}
			return false;
		}
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar2 = Wardraft_Arsenal_EconomyPoller_TypeInfo.static_fields;
		}
		if ((pWVar2.TestInLobby).hasValue == false) {
			FUN_04b71cf0(0,Method_System_Nullable<bool>_get_Value__);
		}
		return (pWVar2.TestInLobby).value;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *this;
		Wardraft_Arsenal_EconomyPoller_StaticFields *pWVar4;
		Wardraft_Arsenal_EconomyPoller_o *pWVar5;

		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Arsenal_EconomyPoller._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"WD_EconomyPoller");
		if (this != null) {
			UnityEngine_Object.set_hideFlags(this,1);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(this);
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(this,  Method_UnityEngine_GameObject_AddComponent<EconomyPoller>__);
			if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo);
			}
			if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Arsenal_EconomyPoller._Instance_k__BackingField = pWVar5;
			pWVar4 = Wardraft_Arsenal_EconomyPoller_TypeInfo.static_fields;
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

	private void Update()
	{
		uint uVar1;
		int iVar2;
		ushort uVar3;
		ushort uVar4;
		bool bVar5;
		Wardraft_Arsenal_BundleGrants_c *method_00;
		System_Collections_Generic_IEnumerable_BundleDefinition__o *pSVar6;
		VirtualInvokeData *pVVar7;
		long *plVar8;
		undefined8 *puVar9;
		Wardraft_Arsenal_BundleDefinition_o *b;
		Wardraft_Arsenal_IEntitlements_o *pWVar10;
		System_Collections_Generic_Dictionary_string__float__o *pSVar11;
		Wardraft_Arsenal_Economy_c *method_01;
		Wardraft_Arsenal_EconomyPoller_c *pWVar12;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar13;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		byte bVar14;
		System_Collections_Generic_IEnumerable_BundleDefinition__c *pSVar15;
		long lVar16;
		Wardraft_Arsenal_IEntitlements_c *pWVar17;
		ulong uVar18;
		ulong uVar19;
		int *piVar20;
		System_String_o *pSVar21;
		System_String_array *pSVar22;
		float fVar23;
		float fVar24;
		undefined8 uVar25;
		float fStack_74;

		method_01 = Wardraft_Arsenal_Economy_TypeInfo;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			method_01 =  func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		bVar5 = Wardraft_Arsenal_Economy.get_Active(method_01);
		if (!bVar5) {
			uVar25 = NEON_fmov(0xbf800000,4);
			this.next = (float)(int)uVar25;
			this.nextRepair = (float)(int)((ulong)uVar25 >> 0x20);
			return;
		}
		if (this.paused != false) {
			return;
		}
		fVar23 = UnityEngine_Time.get_realtimeSinceStartup();
		pWVar12 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			pWVar12 = func_0x02600b6c();
		}
		bVar5 = Wardraft_Arsenal_EconomyPoller.get_InLobby(pWVar12);
		if (bVar5) {
			bVar14 = this.wasInLobby ^ 1;
		}
		else {
			bVar14 = 0;
		}
		this.wasInLobby = bVar5;
		if (this.nextRepair < 0.0) {
			this.nextRepair = fVar23 + 60.0;
		}
		if (this.next < 0.0) {
			pWVar12 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
			if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
				pWVar12 = func_0x02600b6c();
			}
			fVar24 = Wardraft_Arsenal_EconomyPoller.get_Interval(pWVar12);
			this.next = fVar23 + fVar24;
			return;
		}
		if (bVar14 != 0) {
			pWVar12 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
			if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
				pWVar12 = func_0x02600b6c();
			}
			fVar24 = Wardraft_Arsenal_EconomyPoller.get_Interval(pWVar12);
			this.next = fVar23 + fVar24;
			Wardraft_Arsenal_EconomyPoller.Ask("arrive",method_02);
			if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_Arsenal_EconomyPoller._ArrivePolls_k__BackingField;
			if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Arsenal_EconomyPoller._ArrivePolls_k__BackingField = iVar2 + 1;
			return;
		}
		if (this.next <= fVar23) {
			if (this.resumed == false) {
				if (!bVar5) {
					return;
				}
				pWVar12 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					pWVar12 = func_0x02600b6c();
				}
				fVar24 = Wardraft_Arsenal_EconomyPoller.get_Interval(pWVar12);
				this.next = fVar23 + fVar24;
				Wardraft_Arsenal_EconomyPoller.Ask("timer",method_04);
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Arsenal_EconomyPoller._TimerPolls_k__BackingField;
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Arsenal_EconomyPoller._TimerPolls_k__BackingField = iVar2 + 1;
				goto LAB_02c92ff8;
			}
			pWVar12 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
			if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
				pWVar12 = func_0x02600b6c();
			}
			fVar24 = Wardraft_Arsenal_EconomyPoller.get_Interval(pWVar12);
			this.next = fVar23 + fVar24;
			Wardraft_Arsenal_EconomyPoller.Ask("resume",method_03);
			this.resumed = false;
		}
		if (!bVar5) {
			return;
		}
		LAB_02c92ff8:
		if (fVar23 < this.nextRepair) {
			return;
		}
		this.nextRepair = fVar23 + 120.0;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fStack_74 = 0.0;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_Economy._Server_k__BackingField == null) {
			return;
		}
		fVar23 = UnityEngine_Time.get_realtimeSinceStartup();
		method_00 = Wardraft_Arsenal_BundleGrants_TypeInfo;
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar6 = Wardraft_Arsenal_BundleGrants.All(method_00);
		pSVar15 = pSVar6.klass;
		uVar3._0_1_ = (pSVar15._2).rank;
		uVar3._1_1_ = (pSVar15._2).minimumAlignment;
		uVar19 = (ulong)uVar3;
		if (uVar19 != 0) {
			piVar20 = &((pSVar15._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BundleDefinition>_TypeInfo) {
					pVVar7 = pSVar15.vtable + *piVar20;
					goto LAB_02c90780;
				}
				uVar19 = uVar19 - 1;
				piVar20 = piVar20 + 4;
			} while (uVar19 != 0);
		}
		pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar6,System_Collections_Generic_IEnumerable<BundleDefinition>_TypeInfo, 0);
		LAB_02c90780:
		plVar8 = (long *)(*pVVar7.methodPtr)(pSVar6,pVVar7.method);
		do {
			lVar16 = *plVar8;
			uVar19 = (ulong)*(ushort *)(lVar16 + 0x12e);
			if (uVar19 != 0) {
				piVar20 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar20 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar9 = (undefined8 *)(lVar16 + (long)*piVar20 * 0x10 + 0x138);
						goto LAB_02c9080c;
					}
					uVar19 = uVar19 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar19 != 0);
			}
			puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02c9080c:
			uVar19 = (*(code *)*puVar9)(plVar8,puVar9[1]);
			if ((uVar19 & 1) == 0) {
				if (plVar8 == (long *)0x0) {
					return;
				}
				lVar16 = *plVar8;
				uVar19 = (ulong)*(ushort *)(lVar16 + 0x12e);
				if (uVar19 == 0) goto LAB_02c90ae0;
				piVar20 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
				break;
			}
			lVar16 = *plVar8;
			uVar19 = (ulong)*(ushort *)(lVar16 + 0x12e);
			if (uVar19 != 0) {
				piVar20 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_BundleDefinition__c **)(piVar20 + -2) == System_Collections_Generic_IEnumerator<BundleDefinition>_TypeInfo) {
						puVar9 = (undefined8 *)(lVar16 + (long)*piVar20 * 0x10 + 0x138);
						goto LAB_02c90868;
					}
					uVar19 = uVar19 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar19 != 0);
			}
			puVar9 = (undefined8 *) func_0x025e35b8(plVar8, System_Collections_Generic_IEnumerator<BundleDefinition>_TypeInfo,0);
		LAB_02c90868:
			b = (*(code *)*puVar9)(plVar8,puVar9[1]);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(b,null);
			if (!bVar5) {
				if ((((b.comingSoon == false) && (bVar5 = System_String.IsNullOrEmpty(b.sku), !bVar5)) && (b.grantItems != null)) && (b.grantItems.Length != 0)) {
					pWVar10 = Wardraft_Arsenal_Entitlements.get_Current();
					pWVar17 = pWVar10.klass;
					pSVar21 = b.sku;
					uVar4._0_1_ = (pWVar17._2).rank;
					uVar4._1_1_ = (pWVar17._2).minimumAlignment;
					uVar19 = (ulong)uVar4;
					if (uVar19 != 0) {
						piVar20 = &((pWVar17._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
								pVVar7 = pWVar17.vtable + *piVar20;
								goto LAB_02c9092c;
							}
							uVar19 = uVar19 - 1;
							piVar20 = piVar20 + 4;
						} while (uVar19 != 0);
					}
					pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c9092c:
					uVar19 = (*pVVar7.methodPtr)(pWVar10,pSVar21,pVVar7.method);
					if ((uVar19 & 1) != 0) {
						pSVar22 = b.grantItems;
						if (0 < (int)pSVar22.Length) {
							uVar19 = 0;
							uVar18 = pSVar22.Length & 0xffffffff;
							do {
								pSVar21 = pSVar22[uVar19];
								bVar5 = System_String.IsNullOrEmpty(pSVar21);
								if (!bVar5) {
									pMVar13 = extraout_x1;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar13 = extraout_x1_00;
									}
									bVar5 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar21,pMVar13);
									if (!bVar5) {
										if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar11 = Wardraft_Arsenal_Economy.repairAt;
										bVar5 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( pSVar11,b.sku,&fStack_74,  Method_System_Collections_Generic_Dictionary<string,_float>_TryGetValue__);
										if (!bVar5 || fStack_74 <= fVar23) {
											if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar11 = Wardraft_Arsenal_Economy.repairAt;
											System_Collections_Generic_Dictionary<object,_float>.set_Item(pSVar11, b.sku,fVar23 + 600.0,  Method_System_Collections_Generic_Dictionary<string,_float>_set_Item__);
											pSVar21 = System_String.Concat("[Economy] '",b.sku,"' is owned in the Meta store but the locker misses items: asking the server to verify + grant");
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Debug.Log(pSVar21);
											pMVar13 = extraout_x1_01;
											if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
												pMVar13 = extraout_x1_02;
											}
											Wardraft_Arsenal_BundleGrants.Apply(b,pMVar13);
										}
										break;
									}
								}
								uVar1 = (uint)pSVar22.Length;
								uVar18 = (ulong)uVar1;
								uVar19 = uVar19 + 1;
							} while ((long)uVar19 < (long)(int)uVar1);
						}
					}
				}
			}
		} while( true );
		while( true ) {
			uVar19 = uVar19 - 1;
			piVar20 = piVar20 + 4;
			if (uVar19 == 0) break;
			if (*(System_IDisposable_c **)(piVar20 + -2) == System_IDisposable_TypeInfo) {
				puVar9 = (undefined8 *)(lVar16 + (long)*piVar20 * 0x10 + 0x138);
				goto LAB_02c90afc;
			}
		}
		LAB_02c90ae0:
		puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_IDisposable_TypeInfo,0);
		LAB_02c90afc:
		(*(code *)*puVar9)(plVar8,puVar9[1]);
		return;
	}

	private static void Ask(string why)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		Il2CppObject *this;
		Wardraft_Arsenal_Economy_c *pWVar4;
		long *plVar5;
		System_Action_GrantPollAnswer__o *__this_00;
		undefined8 *puVar6;
		System_Action_EconomyAnswer__o **ppSVar7;
		VirtualInvokeData *pVVar8;
		System_String_o **ppSVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Arsenal_Economy_StaticFields *pWVar10;
		long lVar11;
		Wardraft_Arsenal_IEconomyServer_c *pWVar12;
		ulong uVar13;
		int *piVar14;
		Il2CppClass *a;
		Wardraft_Arsenal_IEconomyServer_o *pWVar15;
		System_Action_EconomyAnswer__o *__this_01;
		Il2CppObject *pIVar16;
		Wardraft_Arsenal_Economy___c_o *object;
		float fVar17;

		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
		}
		ppSVar9 = &Wardraft_Arsenal_EconomyPoller._LastWhy_k__BackingField;
		*ppSVar9 = why;
		func_0x026009b8(ppSVar9,why);
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = func_0x02600c80(Wardraft_Arsenal_Economy_<>c__DisplayClass52_0_TypeInfo);
		System_Object.ctor(this);
		pIVar16 = this + 1;
		pIVar16.klass = why;
		func_0x026009b8(pIVar16,why);
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
		if (pWVar10._Server_k__BackingField != null) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
			}
			if (pWVar10.polling == false) {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
				}
				if (pWVar10.refreshing == false) {
					if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
					}
					if (pWVar10.PollEnabled != false) {
						fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
						if (5.0 <= fVar17 - pWVar10.lastPoll) {
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
							}
							pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
							pWVar10.lastPoll = fVar17;
							if ((pWVar4._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
							}
							iVar1 = pWVar4.static_fields._Polls_k__BackingField;
							if ((pWVar4._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
							}
							pWVar4.static_fields._Polls_k__BackingField = iVar1 + 1;
							if ((pWVar4._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
							}
							plVar5 = (long *)func_0x02600b70(pWVar4.static_fields._Server_k__BackingField, Wardraft_Arsenal_IGrantPoll_TypeInfo);
							if (plVar5 != (long *)0x0) {
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
								}
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
								}
								pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
								if (pWVar10._PollUnsupported_k__BackingField == false) {
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
										pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
									}
									pWVar10.polling = true;
									__this_00 =  func_0x02600c80(System_Action<GrantPollAnswer>_TypeInfo);
									System_Action<GrantPollAnswer>.ctor(__this_00,this, (longlong) Method_Wardraft_Arsenal_Economy_<>c__DisplayClass52_0_<Poll>b__0__, 0x0);
									lVar11 = *plVar5;
									uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
									if (uVar13 != 0) {
										piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
										do {
											if (*(Wardraft_Arsenal_IGrantPoll_c **)(piVar14 + -2) == Wardraft_Arsenal_IGrantPoll_TypeInfo) {
												puVar6 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
												goto LAB_02c8f8d4;
											}
											uVar13 = uVar13 - 1;
											piVar14 = piVar14 + 4;
										} while (uVar13 != 0);
									}
									puVar6 = (undefined8 *) func_0x025e35b8(plVar5,Wardraft_Arsenal_IGrantPoll_TypeInfo,0);
		LAB_02c8f8d4:
									(*(code *)*puVar6)(plVar5,__this_00,puVar6[1]);
									return;
								}
							}
							a = pIVar16.klass;
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
							}
							bVar3 = System_String.op_Equality(a,"resume");
							if (bVar3) {
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (Wardraft_Arsenal_Economy._Server_k__BackingField != null) {
									fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (20.0 <= fVar17 - Wardraft_Arsenal_Economy.lastSoon) {
										if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										goto Wardraft_Arsenal_Economy__RefreshNow;
									}
								}
								return;
							}
							fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (fVar17 - Wardraft_Arsenal_Economy.lastSoon < 240.0) {
								return;
							}
							System_String.Concat(a," (full read: no poll on the server)");
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
		Wardraft_Arsenal_Economy__RefreshNow:
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
							if (pWVar10._Server_k__BackingField != null) {
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
								}
								if (pWVar10.refreshing == false) {
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar10 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
									}
									pWVar10.refreshing = true;
									fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
									pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
									Wardraft_Arsenal_Economy.lastSoon = fVar17;
									if ((pWVar4._2).cctor_finished == 0) {
										func_0x02600b6c(pWVar4);
										pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
									}
									pWVar15 = pWVar4.static_fields._Server_k__BackingField;
									if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_01 = Wardraft_Arsenal_Economy_<>c.__9__55_0;
									if (__this_01 == null) {
										if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										object = Wardraft_Arsenal_Economy_<>c.__9;
										__this_01 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
										System_Action<EconomyAnswer>.ctor(__this_01,object, (longlong)Method_Wardraft_Arsenal_Economy_<>c_<RefreshNow>b__55_0__, 0x0);
										ppSVar7 = &Wardraft_Arsenal_Economy_<>c.__9__55_0;
										*ppSVar7 = __this_01;
										func_0x026009b8(ppSVar7,__this_01);
									}
									pWVar12 = pWVar15.klass;
									uVar2._0_1_ = (pWVar12._2).rank;
									uVar2._1_1_ = (pWVar12._2).minimumAlignment;
									uVar13 = (ulong)uVar2;
									if (uVar13 != 0) {
										piVar14 = &((pWVar12._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
												pVVar8 = pWVar12.vtable + (*piVar14 + 3);
												goto LAB_02c8fd30;
											}
											uVar13 = uVar13 - 1;
											piVar14 = piVar14 + 4;
										} while (uVar13 != 0);
									}
									pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar15,Wardraft_Arsenal_IEconomyServer_TypeInfo,3);
		LAB_02c8fd30:
									(*pVVar8.methodPtr)(pWVar15,__this_01,pVVar8.method);
									return;
								}
							}
							return;
						}
					}
				}
			}
		}
		return;
	}

	private void OnApplicationPause(bool pause)
	{
		bool bVar1;
		Wardraft_Arsenal_Economy_c *method_00;
		float fVar2;

		this.paused = pause;
		if (!pause) {
			method_00 = Wardraft_Arsenal_Economy_TypeInfo;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Arsenal_Economy.get_Active(method_00);
			if (bVar1) {
				this.resumed = true;
				fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
				if ((this.next < 0.0) || (fVar2 + 2.0 < this.next)) {
					this.next = fVar2 + 2.0;
				}
			}
			return;
		}
		return;
	}

	private void OnApplicationFocus(bool focus)
	{
		bool bVar1;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_EconomyPoller_c *method_01;
		float fVar2;

		if (focus) {
			method_00 = Wardraft_Arsenal_Economy_TypeInfo;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Arsenal_Economy.get_Active(method_00);
			if (bVar1) {
				method_01 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					method_01 = func_0x02600b6c();
				}
				bVar1 = Wardraft_Arsenal_EconomyPoller.get_InLobby(method_01);
				if (bVar1) {
					this.resumed = true;
					fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
					if ((this.next < 0.0) || (fVar2 + 2.0 < this.next)) {
						this.next = fVar2 + 2.0;
					}
				}
			}
			return;
		}
		return;
	}

	private void SoonAfterResume(bool fromPause)
	{
		bool bVar1;
		Wardraft_Arsenal_Economy_c *method_00;
		Wardraft_Arsenal_EconomyPoller_c *method_01;
		float fVar2;

		method_00 = Wardraft_Arsenal_Economy_TypeInfo;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Arsenal_Economy.get_Active(method_00);
		if (bVar1) {
			if (!fromPause) {
				method_01 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					method_01 = func_0x02600b6c();
				}
				bVar1 = Wardraft_Arsenal_EconomyPoller.get_InLobby(method_01);
				if (!bVar1) {
					return;
				}
			}
			this.resumed = true;
			fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((this.next < 0.0) || (fVar2 + 2.0 < this.next)) {
				this.next = fVar2 + 2.0;
			}
		}
		return;
	}

	public static void TestReset()
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_String_o **ppSVar3;
		Wardraft_Arsenal_EconomyPoller_c *pWVar4;
		Wardraft_Arsenal_EconomyPoller_o *pWVar5;

		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
		Wardraft_Arsenal_EconomyPoller._TimerPolls_k__BackingField = 0;
		if ((pWVar4._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
		}
		pWVar4.static_fields._ArrivePolls_k__BackingField = 0;
		pSVar1 = "";
		if ((pWVar4._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
		}
		ppSVar3 = &pWVar4.static_fields._LastWhy_k__BackingField;
		*ppSVar3 = pSVar1;
		func_0x026009b8(ppSVar3,pSVar1);
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Arsenal_EconomyPoller._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
		pWVar5 = Wardraft_Arsenal_EconomyPoller._Instance_k__BackingField;
		if (pWVar5 != null) {
			pWVar5.next = -1.0;
			if ((pWVar4._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
			}
			pWVar5 = pWVar4.static_fields._Instance_k__BackingField;
			if (pWVar5 != null) {
				pWVar5.nextRepair = -1.0;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
				}
				pWVar5 = pWVar4.static_fields._Instance_k__BackingField;
				if (pWVar5 != null) {
					pWVar5.resumed = false;
					if ((pWVar4._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
					}
					pWVar5 = pWVar4.static_fields._Instance_k__BackingField;
					if (pWVar5 != null) {
						pWVar5.wasInLobby = true;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		undefined8 uVar1;

		uVar1 = NEON_fmov(0xbf800000,4);
		this.next = (float)(int)uVar1;
		this.nextRepair = (float)(int)((ulong)uVar1 >> 0x20);
		this.wasInLobby = true;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Arsenal_EconomyPoller._LastWhy_k__BackingField = "";
		func_0x026009b8();
		Wardraft_Arsenal_EconomyPoller.TestInterval = -1.0;
		return;
	}
}

