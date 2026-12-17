// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public interface HolderRegistry.IOutput // TypeDefIndex: 436
{
	// Properties
	public abstract int LocalActor { get; }
	public abstract int MasterActor { get; }

	// Methods

	public abstract int get_LocalActor();

	public abstract int get_MasterActor();

	public abstract void Send(byte code, byte[] payload, int target);
}

// Namespace: 
private struct HolderRegistry.PendingSet // TypeDefIndex: 437
{
	// Fields
	public int id; // 0x0
	public int value; // 0x4
	public int sentTo; // 0x8
	public int expected; // 0xC
	public bool cas; // 0x10
	public bool hasExpected; // 0x11
}

// Namespace: Wardraft.Network
public sealed class HolderRegistry // TypeDefIndex: 438
{
	// Fields
	public const byte CodeCas = 200;
	public const byte CodeSet = 201;
	public const byte CodeChanged = 202;
	public const byte CodeTableRequest = 203;
	public const byte CodeTable = 204;
	[CompilerGenerated]
	private Action<int, bool, int> ValueChanged; // 0x10
	private readonly HolderRegistry.IOutput output; // 0x18
	private readonly Dictionary<int, int> table; // 0x20
	private readonly NetWriter writer; // 0x28
	private readonly List<KeyValuePair<int, int>> changes; // 0x30
	private readonly List<HolderRegistry.PendingSet> recentSets; // 0x38
	private const int MaxPending = 256;
	[CompilerGenerated]
	private int <PendingDropped>k__BackingField; // 0x40
	private int knownMaster; // 0x44
	private float nextRequest; // 0x48
	[CompilerGenerated]
	private bool <Ready>k__BackingField; // 0x4C
	public const int MaxEntriesPerMessage = 45;
	public Func<int, bool> KeepZeroEntry; // 0x50
	[CompilerGenerated]
	private int <ChunkedSends>k__BackingField; // 0x58
	private float tableAtReal; // 0x5C
	private const float ResumeGapSeconds = 3;
	private const float ResumeForwardHoldSeconds = 1.5;
	private float lastTickReal; // 0x60
	private float resumedAtReal; // 0x64
	private bool refreshWanted; // 0x68
	private float nextRefresh; // 0x6C
	private int refreshTries; // 0x70
	[CompilerGenerated]
	private int <TableRefreshRequests>k__BackingField; // 0x74
	[CompilerGenerated]
	private int <TableRefreshChanges>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <StaleForwardsDropped>k__BackingField; // 0x7C
	[CompilerGenerated]
	private int <TableRequests>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <CasNacks>k__BackingField; // 0x84
	[CompilerGenerated]
	private int <Resent>k__BackingField; // 0x88
	[CompilerGenerated]
	private int <ResendSkipped>k__BackingField; // 0x8C

	// Properties
	public int PendingCount { get; }
	public int PendingDropped { get; set; }
	public bool Ready { get; set; }
	public int Count { get; }
	private bool IsMaster { get; }
	public int ChunkedSends { get; set; }
	public int TableRefreshRequests { get; set; }
	public int TableRefreshChanges { get; set; }
	public int StaleForwardsDropped { get; set; }
	public int TableRequests { get; set; }
	public int CasNacks { get; set; }
	public int Resent { get; set; }
	public int ResendSkipped { get; set; }

	// Methods

	[CompilerGenerated]
	public void add_ValueChanged(Action<int, bool, int> value)
	{
		System_Action_int__bool__int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__bool__int__o *pSVar5;
		System_Action_int__bool__int__o *a;

		a = this.ValueChanged;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int,_bool,_int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_bool,_int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.ValueChanged,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_ValueChanged(Action<int, bool, int> value)
	{
		System_Action_int__bool__int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__bool__int__o *pSVar5;
		System_Action_int__bool__int__o *source;

		source = this.ValueChanged;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int,_bool,_int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_bool,_int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.ValueChanged,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public int get_PendingCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.recentSets != null) {
			return this.recentSets._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	[CompilerGenerated]
	public int get_PendingDropped()
	{
		return this._PendingDropped_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PendingDropped(int value)
	{
		this._PendingDropped_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_Ready()
	{
		return this._Ready_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Ready(bool value)
	{
		this._Ready_k__BackingField = value;
		return;
	}

	public int get_Count()
	{
		System_Collections_Generic_Dictionary_int__int__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 = this.table;
		if (pSVar1 != null) {
			return pSVar1._count - pSVar1._freeCount;
		}
		ThrowNullReferenceException(0,method);
	}

	private bool get_IsMaster()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar9;
		undefined1 auVar10 [16];

		auVar10._8_8_ = method;
		auVar10._0_8_ = this;
		pWVar9 = this.output;
		if (pWVar9 != null) {
			pWVar6 = pWVar9.klass;
			uVar1._0_1_ = (pWVar6._2).rank;
			uVar1._1_1_ = (pWVar6._2).minimumAlignment;
			uVar7 = (ulong)uVar1;
			if (uVar7 != 0) {
				piVar8 = &((pWVar6._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar5 = pWVar6.vtable + (*piVar8 + 1);
						goto LAB_02774644;
					}
					uVar7 = uVar7 - 1;
					piVar8 = piVar8 + 4;
				} while (uVar7 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		LAB_02774644:
			auVar10 = (*pVVar5.methodPtr)(pWVar9,pVVar5.method);
			if (auVar10._0_4_ == 0) {
				return (bool)auVar10[0];
			}
			pWVar9 = this.output;
			if (pWVar9 != null) {
				pWVar6 = pWVar9.klass;
				uVar2._0_1_ = (pWVar6._2).rank;
				uVar2._1_1_ = (pWVar6._2).minimumAlignment;
				uVar7 = (ulong)uVar2;
				if (uVar7 != 0) {
					piVar8 = &((pWVar6._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
							pVVar5 = pWVar6.vtable + (*piVar8 + 1);
							goto LAB_027746ac;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		LAB_027746ac:
				auVar10 = (*pVVar5.methodPtr)(pWVar9,pVVar5.method);
				pWVar9 = this.output;
				if (pWVar9 != null) {
					pWVar6 = pWVar9.klass;
					uVar3._0_1_ = (pWVar6._2).rank;
					uVar3._1_1_ = (pWVar6._2).minimumAlignment;
					uVar7 = (ulong)uVar3;
					if (uVar7 != 0) {
						piVar8 = &((pWVar6._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
								pVVar5 = pWVar6.vtable + *piVar8;
								goto LAB_02774710;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,0);
		LAB_02774710:
					iVar4 = (*pVVar5.methodPtr)(pWVar9,pVVar5.method);
					return auVar10._0_4_ == iVar4;
				}
			}
		}
		ThrowNullReferenceException(auVar10._0_8_,auVar10._8_8_);
	}

	[CompilerGenerated]
	public int get_ChunkedSends()
	{
		return this._ChunkedSends_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ChunkedSends(int value)
	{
		this._ChunkedSends_k__BackingField = value;
		return;
	}

	public void .ctor(HolderRegistry.IOutput output)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_int__int__o *__this_00;
		System_Collections_Generic_Dictionary_int__int__o **ppSVar4;
		Wardraft_Network_HolderRegistry_IOutput_o *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_int>_TypeInfo,output);
		System_Collections_Generic_Dictionary<int,_int>.ctor(__this_00, Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
		ppSVar4 = &this.table;
		*ppSVar4 = __this_00;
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

	public void Reset()
	{
		System_Collections_Generic_List_HolderRegistry_PendingSet__o *pSVar1;

		if (this.table != null) {
			System_Collections_Generic_Dictionary<int,_int>.Clear(this.table, Method_System_Collections_Generic_Dictionary<int,_int>_Clear__);
			pSVar1 = this.recentSets;
			if (pSVar1 != null) {
				pSVar1._size = 0;
				pSVar1._version = pSVar1._version + 1;
				this.refreshWanted = false;
				this.knownMaster = 0;
				this.nextRequest = 0.0;
				this._Ready_k__BackingField = false;
				this.resumedAtReal = -999.0;
				this.tableAtReal = -999.0;
				this.lastTickReal = -1.0;
				this._TableRequests_k__BackingField = 0;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_TableRefreshRequests()
	{
		return this._TableRefreshRequests_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TableRefreshRequests(int value)
	{
		this._TableRefreshRequests_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_TableRefreshChanges()
	{
		return this._TableRefreshChanges_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TableRefreshChanges(int value)
	{
		this._TableRefreshChanges_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_StaleForwardsDropped()
	{
		return this._StaleForwardsDropped_k__BackingField;
	}

	[CompilerGenerated]
	private void set_StaleForwardsDropped(int value)
	{
		this._StaleForwardsDropped_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_TableRequests()
	{
		return this._TableRequests_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TableRequests(int value)
	{
		this._TableRequests_k__BackingField = value;
		return;
	}

	private void WantRefresh(string why)
	{
		System_String_o *message;

		if (this.refreshWanted == false) {
			message = System_String.Concat("[Holders] table re-sync from the master (",why,").");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(message);
		}
		this.refreshWanted = true;
		this.nextRefresh = 0.0;
		this.refreshTries = 0;
		return;
	}

	private bool InResumeWindow()
	{
		bool bVar1;
		float fVar2;

		fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((this.lastTickReal <= 0.0) || (fVar2 - this.lastTickReal <= 3.0)) {
			bVar1 = fVar2 - this.resumedAtReal < 1.5;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	public void Tick(float now)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		ushort uVar8;
		ushort uVar9;
		int iVar10;
		int iVar11;
		int iVar12;
		VirtualInvokeData *pVVar13;
		Il2CppObject *pIVar14;
		System_String_o *pSVar15;
		Il2CppObject *arg1;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		MethodInfo *pMVar16;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar17;
		System_String_o **ppSVar18;
		long lVar19;
		ulong uVar20;
		int *piVar21;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar22;
		undefined8 uVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		int iStack_54;
		int iStack_38;
		undefined4 uStack_34;

		fVar24 = UnityEngine_Time.get_realtimeSinceStartup();
		fVar25 = this.lastTickReal;
		if (0.0 < fVar25 && 3.0 < fVar24 - fVar25) {
			this.resumedAtReal = fVar24;
		}
		pWVar22 = this.output;
		this.lastTickReal = fVar24;
		if (pWVar22 == null) goto LAB_0277521c;
		pWVar17 = pWVar22.klass;
		uVar1._0_1_ = (pWVar17._2).rank;
		uVar1._1_1_ = (pWVar17._2).minimumAlignment;
		uVar20 = (ulong)uVar1;
		if (uVar20 != 0) {
			piVar21 = &((pWVar17._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
					pVVar13 = pWVar17.vtable + (*piVar21 + 1);
					goto LAB_02774c08;
				}
				uVar20 = uVar20 - 1;
				piVar21 = piVar21 + 4;
			} while (uVar20 != 0);
		}
		in_x2 = 0x1;
		pVVar13 = (VirtualInvokeData *)func_0x025e35b8(pWVar22);
		LAB_02774c08:
		iVar10 = (*pVVar13.methodPtr)(pWVar22,pVVar13.method);
		if (iVar10 == 0) {
			return;
		}
		iVar12 = this.knownMaster;
		if (iVar10 != iVar12) {
			pWVar22 = this.output;
			this.knownMaster = iVar10;
			if (pWVar22 == null) goto LAB_0277521c;
			pWVar17 = pWVar22.klass;
			uVar2._0_1_ = (pWVar17._2).rank;
			uVar2._1_1_ = (pWVar17._2).minimumAlignment;
			uVar20 = (ulong)uVar2;
			if (uVar20 != 0) {
				piVar21 = &((pWVar17._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar13 = pWVar17.vtable + *piVar21;
						goto LAB_02774c80;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			in_x2 = 0x0;
			pVVar13 = (VirtualInvokeData *)func_0x025e35b8(pWVar22);
		LAB_02774c80:
			iVar11 = (*pVVar13.methodPtr)(pWVar22,pVVar13.method);
			if (iVar10 == iVar11) {
				this._Ready_k__BackingField = true;
			}
			if (iVar12 != 0) {
				Wardraft_Network_HolderRegistry.ResendRecent(this,method_00);
			}
			pWVar22 = this.output;
			if (pWVar22 == null) goto LAB_0277521c;
			pWVar17 = pWVar22.klass;
			uVar3._0_1_ = (pWVar17._2).rank;
			uVar3._1_1_ = (pWVar17._2).minimumAlignment;
			uVar20 = (ulong)uVar3;
			if (uVar20 != 0) {
				piVar21 = &((pWVar17._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar13 = pWVar17.vtable + *piVar21;
						goto LAB_02774cfc;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			in_x2 = 0x0;
			pVVar13 = (VirtualInvokeData *)func_0x025e35b8(pWVar22);
		LAB_02774cfc:
			iVar11 = (*pVVar13.methodPtr)(pWVar22,pVVar13.method);
			if (iVar12 == iVar11) {
				pWVar22 = this.output;
				if (pWVar22 == null) goto LAB_0277521c;
				pWVar17 = pWVar22.klass;
				uVar4._0_1_ = (pWVar17._2).rank;
				uVar4._1_1_ = (pWVar17._2).minimumAlignment;
				uVar20 = (ulong)uVar4;
				if (uVar20 != 0) {
					piVar21 = &((pWVar17._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
							pVVar13 = pWVar17.vtable + *piVar21;
							goto LAB_02774d64;
						}
						uVar20 = uVar20 - 1;
						piVar21 = piVar21 + 4;
					} while (uVar20 != 0);
				}
				in_x2 = 0x0;
				pVVar13 = (VirtualInvokeData *)func_0x025e35b8(pWVar22);
		LAB_02774d64:
				iVar11 = (*pVVar13.methodPtr)(pWVar22,pVVar13.method);
				if ((iVar10 == iVar11) || (this._Ready_k__BackingField == false)) goto LAB_02774d8c;
				ppSVar18 = &"lost the master role";
		LAB_02774e24:
				Wardraft_Network_HolderRegistry.WantRefresh(this,*ppSVar18,in_x2);
			}
			else {
		LAB_02774d8c:
				if (iVar12 != 0) {
					pWVar22 = this.output;
					if (pWVar22 == null) goto LAB_0277521c;
					pWVar17 = pWVar22.klass;
					uVar5._0_1_ = (pWVar17._2).rank;
					uVar5._1_1_ = (pWVar17._2).minimumAlignment;
					uVar20 = (ulong)uVar5;
					if (uVar20 != 0) {
						piVar21 = &((pWVar17._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
								pVVar13 = pWVar17.vtable + *piVar21;
								goto LAB_02774de4;
							}
							uVar20 = uVar20 - 1;
							piVar21 = piVar21 + 4;
						} while (uVar20 != 0);
					}
					in_x2 = 0x0;
					pVVar13 = (VirtualInvokeData *)func_0x025e35b8(pWVar22);
		LAB_02774de4:
					iVar12 = (*pVVar13.methodPtr)(pWVar22,pVVar13.method);
					if (((iVar10 != iVar12) && (this._Ready_k__BackingField != false)) && (fVar26 = UnityEngine_Time.get_realtimeSinceStartup(), fVar26 - this.tableAtReal < 5.0)) {
						ppSVar18 = &"master changed right after our table";
						goto LAB_02774e24;
					}
				}
			}
			if (this._Ready_k__BackingField == false) {
				this.nextRequest = 0.0;
			}
		}
		if ((0.0 < fVar25 && 3.0 < fVar24 - fVar25) && (this._Ready_k__BackingField != false)) {
			pWVar22 = this.output;
			if (pWVar22 == null) goto LAB_0277521c;
			pWVar17 = pWVar22.klass;
			uVar6._0_1_ = (pWVar17._2).rank;
			uVar6._1_1_ = (pWVar17._2).minimumAlignment;
			uVar20 = (ulong)uVar6;
			if (uVar20 != 0) {
				piVar21 = &((pWVar17._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar13 = pWVar17.vtable + *piVar21;
						goto LAB_02774ea4;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			pVVar13 = (VirtualInvokeData *) func_0x025e35b8(pWVar22,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,0);
		LAB_02774ea4:
			iVar12 = (*pVVar13.methodPtr)(pWVar22,pVVar13.method);
			if (iVar10 != iVar12) {
				uStack_34 = 0x40400000;
				pIVar14 = func_0x02600b74(float_TypeInfo,&uStack_34);
				pMVar16 = 0x0;
				pSVar15 = System_String.Format("resumed after {0:F0}+ s",pIVar14);
				Wardraft_Network_HolderRegistry.WantRefresh(this,pSVar15,pMVar16);
			}
		}
		pWVar22 = this.output;
		if (pWVar22 != null) {
			pWVar17 = pWVar22.klass;
			uVar7._0_1_ = (pWVar17._2).rank;
			uVar7._1_1_ = (pWVar17._2).minimumAlignment;
			uVar20 = (ulong)uVar7;
			if (uVar20 != 0) {
				piVar21 = &((pWVar17._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar13 = pWVar17.vtable + *piVar21;
						goto LAB_02774f50;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			pVVar13 = (VirtualInvokeData *) func_0x025e35b8(pWVar22,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,0);
		LAB_02774f50:
			iVar12 = (*pVVar13.methodPtr)(pWVar22,pVVar13.method);
			if (iVar10 == iVar12) {
				this.refreshWanted = false;
			}
			if (this._Ready_k__BackingField == false) {
				if (now < this.nextRequest) {
					return;
				}
				iVar12 = this._TableRequests_k__BackingField + 1;
				this.nextRequest = now + 2.0;
				this._TableRequests_k__BackingField = iVar12;
				if (iVar12 * -0x33333333 + 0x19999999U < 0x33333333) {
					iStack_38 = iVar12;
					pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_38);
					iStack_54 = iVar10;
					arg1 = func_0x02600b74(int_TypeInfo,&iStack_54);
					pSVar15 = System_String.Format("[Holders] still no holder table: {0} requests, asking master {1} again.",pIVar14,arg1);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogWarning(pSVar15);
				}
				pMVar16 = Method_System_Array_Empty<byte>__;
				pWVar22 = this.output;
				lVar19 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
				if (lVar19 == 0) {
					func_0x025e3510(Method_System_Array_Empty<byte>__);
					lVar19 = *(long *)(pMVar16 + 0x38);
				}
				lVar19 = *(long *)(lVar19 + 0x10);
				if ((*(byte *)(lVar19 + 0x135) & 1) == 0) {
					lVar19 = func_0x025e34b4();
				}
				if (*(int *)(lVar19 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar19 = *(long *)(*(long *)(pMVar16 + 0x38) + 0x10);
				if ((*(byte *)(lVar19 + 0x135) & 1) == 0) {
					lVar19 = func_0x025e34b4();
				}
				if (pWVar22 == null) goto LAB_0277521c;
				pWVar17 = pWVar22.klass;
				uVar23 = **(undefined8 **)(lVar19 + 0xb8);
				uVar9._0_1_ = (pWVar17._2).rank;
				uVar9._1_1_ = (pWVar17._2).minimumAlignment;
				uVar20 = (ulong)uVar9;
				if (uVar20 != 0) {
					piVar21 = &((pWVar17._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) goto LAB_027751d8;
						uVar20 = uVar20 - 1;
						piVar21 = piVar21 + 4;
					} while (uVar20 != 0);
				}
			}
			else {
				if (this.refreshWanted == false) {
					return;
				}
				if (fVar24 < this.nextRefresh) {
					return;
				}
				iVar12 = this.refreshTries;
				this.refreshTries = iVar12 + 1;
				if (4 < iVar12) {
					this.refreshWanted = false;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning("[Holders] table re-sync: no answer from the master after 5 tries.");
					return;
				}
				this.nextRefresh = fVar24 + 2.0;
				this._TableRefreshRequests_k__BackingField = this._TableRefreshRequests_k__BackingField + 1;
				pMVar16 = Method_System_Array_Empty<byte>__;
				pWVar22 = this.output;
				lVar19 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
				if (lVar19 == 0) {
					func_0x025e3510(Method_System_Array_Empty<byte>__);
					lVar19 = *(long *)(pMVar16 + 0x38);
				}
				lVar19 = *(long *)(lVar19 + 0x10);
				if ((*(byte *)(lVar19 + 0x135) & 1) == 0) {
					lVar19 = func_0x025e34b4();
				}
				if (*(int *)(lVar19 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar19 = *(long *)(*(long *)(pMVar16 + 0x38) + 0x10);
				if ((*(byte *)(lVar19 + 0x135) & 1) == 0) {
					lVar19 = func_0x025e34b4();
				}
				if (pWVar22 == null) goto LAB_0277521c;
				pWVar17 = pWVar22.klass;
				uVar23 = **(undefined8 **)(lVar19 + 0xb8);
				uVar8._0_1_ = (pWVar17._2).rank;
				uVar8._1_1_ = (pWVar17._2).minimumAlignment;
				uVar20 = (ulong)uVar8;
				if (uVar20 != 0) {
					piVar21 = &((pWVar17._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) goto LAB_027751d8;
						uVar20 = uVar20 - 1;
						piVar21 = piVar21 + 4;
					} while (uVar20 != 0);
				}
			}
			pVVar13 = (VirtualInvokeData *) func_0x025e35b8(pWVar22,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,2);
		LAB_027751e8:
			(*pVVar13.methodPtr)(pWVar22,0xcb,uVar23,iVar10,pVVar13.method);
			return;
		}
		LAB_0277521c:
		ThrowNullReferenceException();
		LAB_027751d8:
		pVVar13 = pWVar17.vtable + (*piVar21 + 2);
		goto LAB_027751e8;
	}

	public void CompareAndSet(int itemId, bool hasExpected, int expected, int value)
	{
		ushort uVar1;
		ushort uVar2;
		uint uVar3;
		bool bVar4;
		undefined4 uVar5;
		System_Byte_array *pSVar6;
		VirtualInvokeData *pVVar7;
		MethodInfo *pMVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar9;
		System_Collections_Generic_KeyValuePair_int__int__array *pSVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar13;
		System_Collections_Generic_List_KeyValuePair_int__int___o *__this_00;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar14;
		undefined1 auStack_58 [8];
		System_Collections_Generic_KeyValuePair_int__int__o SStack_50;
		bool bStack_48;
		bool bStack_47;
		undefined2 uStack_46;
		int iStack_44;

		method_01 = (ulong)(uint)value;
		method_00 = (ulong)hasExpected;
		pMVar8 = (ulong)(uint)itemId;
		bVar4 = Wardraft_Network_HolderRegistry.get_IsMaster(this,pMVar8);
		if (bVar4) {
			iStack_44 = 0;
			if (this.table != null) {
				bVar4 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.table,itemId,&iStack_44,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
				if (hasExpected) {
					if (!bVar4 || iStack_44 != expected) {
						return;
					}
				}
				else if (bVar4) {
					return;
				}
				__this_00 = this.changes;
				if (__this_00 != null) {
					__this_00._size = 0;
					__this_00._version = __this_00._version + 1;
					SStack_50.key = 0;
					SStack_50.value = 0;
					System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_50,itemId,value,  Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
					pMVar8 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
					pSVar10 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar10 != null) {
						uVar3 = __this_00._size;
						if (uVar3 < (uint)pSVar10.Length) {
							__this_00._size = uVar3 + 1;
							pSVar10[(int)uVar3] = SStack_50;
						}
						else {
							method_01 = *(MethodInfo **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(__this_00,SStack_50,method_01);
						}
						Wardraft_Network_HolderRegistry.Commit(this,this.changes,method_01);
						return;
					}
				}
			}
			ThrowNullReferenceException();
		}
		SStack_50 = (System_Collections_Generic_KeyValuePair_int__int__o)((ulong)(uint)expected << 0x20);
		bStack_48 = true;
		uStack_46 = 0;
		auStack_58._0_4_ = itemId;
		auStack_58._4_4_ = value;
		bStack_47 = hasExpected;
		Wardraft_Network_HolderRegistry.AddPending(this,auStack_58,method_00);
		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.writer);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Int(this.writer,itemId);
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Bool(this.writer,hasExpected);
					if (this.writer != null) {
						Wardraft_Network_Items_NetWriter.Int(this.writer,expected);
						if (this.writer != null) {
							Wardraft_Network_Items_NetWriter.Int(this.writer,value);
							if (this.writer != null) {
								pWVar13 = this.output;
								pSVar6 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
								pWVar14 = this.output;
								if (pWVar14 != null) {
									pWVar9 = pWVar14.klass;
									uVar1._0_1_ = (pWVar9._2).rank;
									uVar1._1_1_ = (pWVar9._2).minimumAlignment;
									uVar11 = (ulong)uVar1;
									if (uVar11 != 0) {
										piVar12 = &((pWVar9._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
												pVVar7 = pWVar9.vtable + (*piVar12 + 1);
												goto LAB_027758c4;
											}
											uVar11 = uVar11 - 1;
											piVar12 = piVar12 + 4;
										} while (uVar11 != 0);
									}
									pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		LAB_027758c4:
									uVar5 = (*pVVar7.methodPtr)(pWVar14,pVVar7.method);
									if (pWVar13 != null) {
										pWVar9 = pWVar13.klass;
										uVar2._0_1_ = (pWVar9._2).rank;
										uVar2._1_1_ = (pWVar9._2).minimumAlignment;
										uVar11 = (ulong)uVar2;
										if (uVar11 != 0) {
											piVar12 = &((pWVar9._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
													pVVar7 = pWVar9.vtable + (*piVar12 + 2);
													goto LAB_02775928;
												}
												uVar11 = uVar11 - 1;
												piVar12 = piVar12 + 4;
											} while (uVar11 != 0);
										}
										pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Network_HolderRegistry_IOutput_TypeInfo, 2);
		LAB_02775928:
										(*pVVar7.methodPtr)(pWVar13,200,pSVar6,uVar5,pVVar7.method);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Set(int itemId, int value)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		MethodInfo *method_00;
		System_Collections_Generic_KeyValuePair_int__int__array *pSVar3;
		System_Collections_Generic_List_KeyValuePair_int__int___o *__this_00;
		System_Collections_Generic_KeyValuePair_int__int__o SStack_38;

		method_00 = (ulong)(uint)value;
		__this_00 = this.changes;
		if (__this_00 != null) {
			__this_00._size = 0;
			__this_00._version = __this_00._version + 1;
			SStack_38.key = 0;
			SStack_38.value = 0;
			System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_38,itemId,value,  Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
			pMVar2 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
			pSVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar3.Length) {
					__this_00._size = uVar1 + 1;
					pSVar3[(int)uVar1] = SStack_38;
				}
				else {
					method_00 = *(MethodInfo **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(__this_00,SStack_38,method_00);
				}
				Wardraft_Network_HolderRegistry.SetMany(this, this.changes,method_00);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void SetMany(IReadOnlyList<KeyValuePair<int, int>> values)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		VirtualInvokeData *pVVar9;
		int extraout_var;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x4;
		System_Collections_Generic_IReadOnlyList_KeyValuePair_int__int___c *pSVar10;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar14;
		Wardraft_Network_HolderRegistry_PendingSet_o WStack_68;
		undefined8 uStack_50;
		undefined4 uStack_48;

		if (values != null) {
			pSVar10 = values.klass;
			uVar1._0_1_ = (pSVar10._2).rank;
			uVar1._1_1_ = (pSVar10._2).minimumAlignment;
			uVar12 = (ulong)uVar1;
			if (uVar12 != 0) {
				piVar13 = &((pSVar10._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo) {
						pVVar9 = pSVar10.vtable + *piVar13;
						goto LAB_02776178;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			method = 0x0;
			pVVar9 = (VirtualInvokeData *)func_0x025e35b8(values);
		LAB_02776178:
			iVar7 = (*pVVar9.methodPtr)(values,pVVar9.method);
			if (iVar7 != 0) {
				bVar6 = Wardraft_Network_HolderRegistry.get_IsMaster(this,method_00);
				if (!bVar6) {
					iVar7 = 0;
					do {
						pSVar10 = values.klass;
						uVar2._0_1_ = (pSVar10._2).rank;
						uVar2._1_1_ = (pSVar10._2).minimumAlignment;
						uVar12 = (ulong)uVar2;
						if (uVar12 != 0) {
							piVar13 = &((pSVar10._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo) {
									pVVar9 = pSVar10.vtable + *piVar13;
									goto LAB_02776204;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar9 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_02776204:
						iVar8 = (*pVVar9.methodPtr)(values,pVVar9.method);
						if (iVar8 <= iVar7) goto LAB_02776308;
						uStack_48._0_1_ = false;
						uStack_48._1_1_ = false;
						uStack_48._2_2_ = 0;
						uStack_50._0_4_ = 0;
						uStack_50._4_4_ = 0;
						pSVar10 = values.klass;
						uVar3._0_1_ = (pSVar10._2).rank;
						uVar3._1_1_ = (pSVar10._2).minimumAlignment;
						uVar12 = (ulong)uVar3;
						if (uVar12 != 0) {
							piVar13 = &((pSVar10._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo) {
									pVVar9 = pSVar10.vtable + *piVar13;
									goto LAB_0277626c;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar9 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_0277626c:
						iVar8 = (*pVVar9.methodPtr)(values,iVar7,pVVar9.method);
						pSVar10 = values.klass;
						uVar4._0_1_ = (pSVar10._2).rank;
						uVar4._1_1_ = (pSVar10._2).minimumAlignment;
						uVar12 = (ulong)uVar4;
						if (uVar12 != 0) {
							piVar13 = &((pSVar10._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo) {
									pVVar9 = pSVar10.vtable + *piVar13;
									goto LAB_027762cc;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar9 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_027762cc:
						method_01 = pVVar9.method;
						(*pVVar9.methodPtr)(values,iVar7);
						WStack_68.sentTo = (int)uStack_50;
						WStack_68.expected = uStack_50._4_4_;
						WStack_68.cas = uStack_48._0_1_;
						WStack_68.hasExpected = uStack_48._1_1_;
						WStack_68._18_2_ = uStack_48._2_2_;
						WStack_68.id = iVar8;
						WStack_68.value = extraout_var;
						Wardraft_Network_HolderRegistry.AddPending(this,&WStack_68,method_01);
						iVar7 = iVar7 + 1;
					} while( true );
				}
				Wardraft_Network_HolderRegistry.ApplySets(this,values,method);
			}
			return;
		}
		goto LAB_027763a0;
		LAB_02776308:
		pWVar14 = this.output;
		if (pWVar14 != null) {
			pWVar11 = pWVar14.klass;
			uVar5._0_1_ = (pWVar11._2).rank;
			uVar5._1_1_ = (pWVar11._2).minimumAlignment;
			uVar12 = (ulong)uVar5;
			if (uVar12 != 0) {
				piVar13 = &((pWVar11._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar9 = pWVar11.vtable + (*piVar13 + 1);
						goto LAB_02776368;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		LAB_02776368:
			iVar7 = (*pVVar9.methodPtr)(pWVar14,pVVar9.method);
			Wardraft_Network_HolderRegistry.SendList(this,0xc9,values,iVar7,in_x4);
			return;
		}
		LAB_027763a0:
		ThrowNullReferenceException();
	}

	private void AddPending(HolderRegistry.PendingSet p)
	{
		ushort uVar1;
		uint uVar2;
		Wardraft_Network_HolderRegistry_PendingSet_o *pWVar3;
		MethodInfo *pMVar4;
		int iVar5;
		VirtualInvokeData *pVVar6;
		System_Collections_Generic_List_HolderRegistry_PendingSet__o *pSVar7;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar8;
		Wardraft_Network_HolderRegistry_PendingSet_array *pWVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar12;
		Wardraft_Network_HolderRegistry_PendingSet_o WStack_90;
		Wardraft_Network_HolderRegistry_PendingSet_o WStack_70;
		Wardraft_Network_HolderRegistry_PendingSet_o WStack_50;

		pWVar12 = this.output;
		if (pWVar12 != null) {
			pWVar8 = pWVar12.klass;
			uVar1._0_1_ = (pWVar8._2).rank;
			uVar1._1_1_ = (pWVar8._2).minimumAlignment;
			uVar10 = (ulong)uVar1;
			if (uVar10 != 0) {
				piVar11 = &((pWVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar6 = pWVar8.vtable + (*piVar11 + 1);
						goto LAB_02775d98;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		LAB_02775d98:
			iVar5 = (*pVVar6.methodPtr)(pWVar12,pVVar6.method);
			p.sentTo = iVar5;
			pSVar7 = this.recentSets;
			if (pSVar7 != null) {
				iVar5 = pSVar7._size + -1;
				if (iVar5 < 0) {
					WStack_90.cas = p.cas;
					WStack_90.hasExpected = p.hasExpected;
					WStack_90._18_2_ = *(undefined2 *)&p.field_0x12;
					WStack_90.sentTo = p.sentTo;
					WStack_90.expected = p.expected;
					WStack_90.id = p.id;
					WStack_90.value = p.value;
				}
				else {
					do {
						if (pSVar7 == null) goto LAB_02775fa8;
						System_Collections_Generic_List<HolderRegistry_PendingSet>.get_Item(&WStack_50,pSVar7,iVar5,  Method_System_Collections_Generic_List<HolderRegistry_PendingSet>_get_Item__);
						if (WStack_50.id == p.id) {
							if (this.recentSets == null) goto LAB_02775fa8;
							System_Collections_Generic_List<HolderRegistry_PendingSet>.RemoveAt(this.recentSets,iVar5,  Method_System_Collections_Generic_List<HolderRegistry_PendingSet>_RemoveAt__);
						}
						pSVar7 = this.recentSets;
						iVar5 = iVar5 + -1;
					} while (-1 < iVar5);
					WStack_90.cas = p.cas;
					WStack_90.hasExpected = p.hasExpected;
					WStack_90._18_2_ = *(undefined2 *)&p.field_0x12;
					WStack_90.sentTo = p.sentTo;
					WStack_90.expected = p.expected;
					WStack_90.id = p.id;
					WStack_90.value = p.value;
					if (pSVar7 == null) goto LAB_02775fa8;
				}
				pMVar4 = Method_System_Collections_Generic_List<HolderRegistry_PendingSet>_Add__;
				WStack_70.cas = WStack_90.cas;
				WStack_70.hasExpected = WStack_90.hasExpected;
				WStack_70._18_2_ = WStack_90._18_2_;
				WStack_70.sentTo = WStack_90.sentTo;
				WStack_70.expected = WStack_90.expected;
				WStack_70.id = WStack_90.id;
				WStack_70.value = WStack_90.value;
				pWVar9 = pSVar7._items;
				pSVar7._version = pSVar7._version + 1;
				if (pWVar9 != null) {
					uVar2 = pSVar7._size;
					if (uVar2 < (uint)pWVar9.Length) {
						pSVar7._size = uVar2 + 1;
						pWVar3 = pWVar9.m_Items + (int)uVar2;
						pWVar3.cas = WStack_90.cas;
						pWVar3.hasExpected = WStack_90.hasExpected;
						*(undefined2 *)&pWVar3.field_0x12 = WStack_90._18_2_;
						pWVar9[(int)uVar2].sentTo = WStack_90.sentTo;
						pWVar9[(int)uVar2].expected = WStack_90.expected;
						pWVar9[(int)uVar2].id = WStack_90.id;
						pWVar9[(int)uVar2].value = WStack_90.value;
					}
					else {
						WStack_50.sentTo = WStack_90.sentTo;
						WStack_50.expected = WStack_90.expected;
						WStack_50.id = WStack_90.id;
						WStack_50.value = WStack_90.value;
						WStack_50.cas = WStack_90.cas;
						WStack_50.hasExpected = WStack_90.hasExpected;
						WStack_50._18_2_ = WStack_90._18_2_;
						System_Collections_Generic_List<HolderRegistry_PendingSet>.AddWithResize(pSVar7,&WStack_50, *(MethodInfo_360B7CC **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
					}
					pSVar7 = this.recentSets;
					if (pSVar7 != null) {
						if (0x100 < pSVar7._size) {
							System_Collections_Generic_List<HolderRegistry_PendingSet>.RemoveAt(pSVar7,0, Method_System_Collections_Generic_List<HolderRegistry_PendingSet>_RemoveAt__);
							iVar5 = this._PendingDropped_k__BackingField;
							this._PendingDropped_k__BackingField = iVar5 + 1;
							if ((iVar5 * -0x3d70a3d7 + 0x51eb850U >> 1 | iVar5 * -0x80000000) < 0x51eb851) {
								WStack_50.id = 0x100;
								arg0 = func_0x02600b74(int_TypeInfo,&WStack_50);
								WStack_70.id = this._PendingDropped_k__BackingField;
								arg1 = func_0x02600b74(int_TypeInfo,&WStack_70);
								message = System_String.Format("[Holders] more than {0} unanswered requests: the oldest dropped ({1} total).",arg0,arg1);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(message);
							}
						}
						return;
					}
				}
			}
		}
		LAB_02775fa8:
		ThrowNullReferenceException();
	}

	private void Settle(int id, int value, int from)
	{
		System_Collections_Generic_List_HolderRegistry_PendingSet__o *__this_00;
		int index;
		Wardraft_Network_HolderRegistry_PendingSet_o WStack_58;

		__this_00 = this.recentSets;
		if (__this_00 != null) {
			index = __this_00._size + -1;
			if (index < 0) {
				return;
			}
			do {
				System_Collections_Generic_List<HolderRegistry_PendingSet>.get_Item(&WStack_58,__this_00,index,  Method_System_Collections_Generic_List<HolderRegistry_PendingSet>_get_Item__);
				if ((WStack_58.id == id) && (((WStack_58.value == value || (WStack_58.sentTo != from)) || (((WStack_58._16_4_ & 1) != 0 && ((WStack_58.expected != value || (((uint)WStack_58._16_4_ >> 8 & 1) == 0)))))))) {
					if (this.recentSets == null) break;
					System_Collections_Generic_List<HolderRegistry_PendingSet>.RemoveAt(this.recentSets,index,  Method_System_Collections_Generic_List<HolderRegistry_PendingSet>_RemoveAt__);
				}
				index = index + -1;
				if (index < 0) {
					return;
				}
				__this_00 = this.recentSets;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public void ReadAll(Action<int, int> onValue)
	{
		bool bVar1;
		undefined1 auStack_60 [32];
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_40;
		undefined8 uStack_38;
		Il2CppObject *pIStack_30;
		Il2CppObject *pIStack_28;

		uStack_38._0_4_ = 0;
		uStack_38._4_4_ = 0;
		pSStack_40 = 0x0;
		pIStack_28 = 0x0;
		pIStack_30 = 0x0;
		if (this.table != null) {
			System_Collections_Generic_Dictionary<int,_int>.GetEnumerator(auStack_60, this.table,  Method_System_Collections_Generic_Dictionary<int,_int>_GetEnumerator__);
			uStack_38._0_4_ = auStack_60._8_4_;
			uStack_38._4_4_ = auStack_60._12_4_;
			pSStack_40 = auStack_60._0_8_;
			pIStack_28 = auStack_60._24_8_;
			pIStack_30 = auStack_60._16_8_;
			while( true ) {
				bVar1 = System_Collections_Generic_Dictionary_Enumerator<int,_int>.MoveNext( &pSStack_40,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_Dictionary_Enumerator<int,_int>.Dispose(&pSStack_40,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_Dispose__);
					return;
				}
				if (onValue == null) break;
				(*(code *)onValue.invoke_impl) (onValue.method_code,pIStack_30,(ulong)pIStack_30 >> 0x20,onValue.method);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public bool TryGet(int itemId, out int value)
	{
		System_Collections_Generic_Dictionary_int__int__o *pSVar1;
		ulong uVar2;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar3;

		pSVar1 = this.table;
		uVar2 = FUN_04252c54(pSVar1,itemId, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__ + 0x20) + 0xc0) + 0xf8));
		if ((int)(uint)uVar2 < 0) {
			*value = 0;
		}
		else {
			pSVar3 = pSVar1._entries;
			*value = *(int *)((long)&pSVar3[0].key + (uVar2 & 0xffffffff) * 0x10 + 4);
		}
		return (bool)((byte)~(byte)(uVar2 >> 0x18) >> 7);
	}

	public void OnMessage(byte code, int sender, byte[] payload)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		int value;
		int iVar11;
		undefined4 uVar12;
		System_Collections_Generic_List_KeyValuePair_int__int___o *pSVar13;
		VirtualInvokeData *pVVar14;
		System_Collections_Generic_KeyValuePair_int__int__o SVar15;
		System_Collections_Generic_KeyValuePair_int__int__o SVar16;
		Il2CppObject *pIVar17;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *message;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		undefined8 uVar18;
		MethodInfo *pMVar19;
		MethodInfo *in_x6;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar20;
		code *pcVar21;
		ulong uVar22;
		int *piVar23;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar24;
		System_Collections_Generic_Dictionary_int__int__o *__this_00;
		float fVar25;
		int iStack_70;
		int iStack_6c;
		int iStack_68;
		int iStack_64;
		Wardraft_Network_Items_NetReader_o WStack_60;

		pMVar19 = 0x0;
		WStack_60.data = 0x0;
		WStack_60.position = 0;
		WStack_60.failed = false;
		WStack_60._13_3_ = 0;
		iStack_64 = 0;
		Wardraft_Network_Items_NetReader.ctor(&WStack_60,payload);
		iStack_68 = sender;
		switch(code) {
		case 200:
			iVar11 = Wardraft_Network_Items_NetReader.Int(&WStack_60);
			bVar9 = Wardraft_Network_Items_NetReader.Bool(&WStack_60);
			iVar10 = Wardraft_Network_Items_NetReader.Int(&WStack_60);
			value = Wardraft_Network_Items_NetReader.Int(&WStack_60);
			if (WStack_60.failed != false) {
				return;
			}
			bVar8 = Wardraft_Network_HolderRegistry.get_IsMaster(this,method_01);
			if (bVar8) {
				Wardraft_Network_HolderRegistry.ApplyCas(this,iVar11,bVar9,iVar10,value,sender,in_x6);
				return;
			}
			fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
			if (((0.0 < this.lastTickReal) && (3.0 < fVar25 - this.lastTickReal)) || (fVar25 - this.resumedAtReal < 1.5)) {
				this._StaleForwardsDropped_k__BackingField = this._StaleForwardsDropped_k__BackingField + 1;
				return;
			}
			pWVar24 = this.output;
			if (pWVar24 == null) {
		code_r0x02777384:
				ThrowNullReferenceException();
			}
			pWVar20 = pWVar24.klass;
			uVar2._0_1_ = (pWVar20._2).rank;
			uVar2._1_1_ = (pWVar20._2).minimumAlignment;
			uVar22 = (ulong)uVar2;
			if (uVar22 != 0) {
				piVar23 = &((pWVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar14 = pWVar20.vtable + (*piVar23 + 1);
						goto code_r0x027771a4;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		code_r0x027771a4:
			iVar11 = (*pVVar14.methodPtr)(pWVar24,pVVar14.method);
			if (iVar11 == 0) {
				return;
			}
			pWVar24 = this.output;
			if (pWVar24 == null) goto code_r0x02777384;
			pWVar20 = pWVar24.klass;
			uVar4._0_1_ = (pWVar20._2).rank;
			uVar4._1_1_ = (pWVar20._2).minimumAlignment;
			uVar22 = (ulong)uVar4;
			if (uVar22 != 0) {
				piVar23 = &((pWVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar14 = pWVar20.vtable + (*piVar23 + 1);
						goto code_r0x02777274;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		code_r0x02777274:
			uVar12 = (*pVVar14.methodPtr)(pWVar24,pVVar14.method);
			pWVar20 = pWVar24.klass;
			uVar6._0_1_ = (pWVar20._2).rank;
			uVar6._1_1_ = (pWVar20._2).minimumAlignment;
			uVar22 = (ulong)uVar6;
			if (uVar22 != 0) {
				piVar23 = &((pWVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar14 = pWVar20.vtable + (*piVar23 + 2);
						goto code_r0x02777334;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,2);
		code_r0x02777334:
			pcVar21 = pVVar14.methodPtr;
			pMVar19 = pVVar14.method;
			uVar18 = 200;
			goto code_r0x02777358;
		case 0xc9:
			pSVar13 = Wardraft_Network_HolderRegistry.ReadList(&WStack_60,method_00);
			if (WStack_60.failed != false) {
				return;
			}
			bVar9 = Wardraft_Network_HolderRegistry.get_IsMaster(this,method_02);
			if (bVar9) {
				Wardraft_Network_HolderRegistry.ApplySets(this, pSVar13,pMVar19);
				return;
			}
			fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
			if (((0.0 < this.lastTickReal) && (3.0 < fVar25 - this.lastTickReal)) || (fVar25 - this.resumedAtReal < 1.5)) {
				this._StaleForwardsDropped_k__BackingField = this._StaleForwardsDropped_k__BackingField + 1;
				pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_68);
				message = System_String.Format("[Holders] stale set from actor {0} not forwarded (we were paused).",pIVar17);
				goto code_r0x02777164;
			}
			pWVar24 = this.output;
			if (pWVar24 == null) goto code_r0x02777384;
			pWVar20 = pWVar24.klass;
			uVar3._0_1_ = (pWVar20._2).rank;
			uVar3._1_1_ = (pWVar20._2).minimumAlignment;
			uVar22 = (ulong)uVar3;
			if (uVar22 != 0) {
				piVar23 = &((pWVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar14 = pWVar20.vtable + (*piVar23 + 1);
						goto code_r0x0277720c;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		code_r0x0277720c:
			iVar11 = (*pVVar14.methodPtr)(pWVar24,pVVar14.method);
			if (iVar11 == 0) {
				return;
			}
			pWVar24 = this.output;
			if (pWVar24 == null) goto code_r0x02777384;
			pWVar20 = pWVar24.klass;
			uVar5._0_1_ = (pWVar20._2).rank;
			uVar5._1_1_ = (pWVar20._2).minimumAlignment;
			uVar22 = (ulong)uVar5;
			if (uVar22 != 0) {
				piVar23 = &((pWVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar14 = pWVar20.vtable + (*piVar23 + 1);
						goto code_r0x027772d4;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		code_r0x027772d4:
			uVar12 = (*pVVar14.methodPtr)(pWVar24,pVVar14.method);
			pWVar20 = pWVar24.klass;
			uVar7._0_1_ = (pWVar20._2).rank;
			uVar7._1_1_ = (pWVar20._2).minimumAlignment;
			uVar22 = (ulong)uVar7;
			if (uVar22 != 0) {
				piVar23 = &((pWVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar14 = pWVar20.vtable + (*piVar23 + 2);
						goto code_r0x02777350;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,2);
		code_r0x02777350:
			pcVar21 = pVVar14.methodPtr;
			pMVar19 = pVVar14.method;
			uVar18 = 0xc9;
		code_r0x02777358:
			(*pcVar21)(pWVar24,uVar18,payload,uVar12,pMVar19);
			break;
		case 0xca:
			pSVar13 = Wardraft_Network_HolderRegistry.ReadList(&WStack_60,method_00);
			if (WStack_60.failed == false) {
				if (pSVar13 == null) goto code_r0x02777384;
				if (0 < pSVar13._size) {
					iVar11 = 0;
					do {
						SVar15 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar13,iVar11,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
						SVar16 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar13,iVar11,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
						Wardraft_Network_HolderRegistry.Store(this,SVar15.key,SVar16.value,sender,method);
						iVar11 = iVar11 + 1;
					} while (iVar11 < pSVar13._size);
				}
			}
			break;
		case 0xcb:
			bVar9 = Wardraft_Network_HolderRegistry.get_IsMaster(this,method_00);
			if (bVar9) {
				pSVar13 = Wardraft_Network_HolderRegistry.TableForAnswer(this,method_03);
				Wardraft_Network_HolderRegistry.SendList(this,0xcc, pSVar13, sender,method);
			}
			break;
		case 0xcc:
			pSVar13 = Wardraft_Network_HolderRegistry.ReadList(&WStack_60,method_00);
			if (WStack_60.failed != false) {
				return;
			}
			if (this._Ready_k__BackingField == false) {
				if ((this.table != null) && (System_Collections_Generic_Dictionary<int,_int>.Clear(this.table,  Method_System_Collections_Generic_Dictionary<int,_int>_Clear__), pSVar13 != null)) {
					if (0 < pSVar13._size) {
						iVar11 = 0;
						do {
							__this_00 = this.table;
							SVar15 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar13,iVar11,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
							SVar16 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar13,iVar11,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
							if (__this_00 == null) goto code_r0x02777384;
							System_Collections_Generic_Dictionary<int,_int>.set_Item(__this_00,SVar15.key,SVar16.value,  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
							iVar11 = iVar11 + 1;
						} while (iVar11 < pSVar13._size);
					}
					this._Ready_k__BackingField = true;
					fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
					this.tableAtReal = fVar25;
					return;
				}
				goto code_r0x02777384;
			}
			bVar9 = Wardraft_Network_HolderRegistry.get_IsMaster(this,method_04);
			if (bVar9) {
				return;
			}
			pWVar24 = this.output;
			if (pWVar24 == null) goto code_r0x02777384;
			pWVar20 = pWVar24.klass;
			uVar1._0_1_ = (pWVar20._2).rank;
			uVar1._1_1_ = (pWVar20._2).minimumAlignment;
			uVar22 = (ulong)uVar1;
			if (uVar22 != 0) {
				piVar23 = &((pWVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar14 = pWVar20.vtable + (*piVar23 + 1);
						goto code_r0x0277702c;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		code_r0x0277702c:
			iVar11 = (*pVVar14.methodPtr)(pWVar24,pVVar14.method);
			if (iVar11 != sender) {
				return;
			}
			this.refreshWanted = false;
			if (pSVar13 == null) goto code_r0x02777384;
			if (pSVar13._size < 1) {
				iVar11 = 0;
			}
			else {
				iVar10 = 0;
				iVar11 = 0;
				do {
					SVar15 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar13,iVar10,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
					SVar16 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(pSVar13,iVar10,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
					if (this.table == null) goto code_r0x02777384;
					bVar9 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.table,SVar15.key,&iStack_64,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
					if ((!bVar9) || (iStack_64 != SVar16.value)) {
						iVar11 = iVar11 + 1;
						Wardraft_Network_HolderRegistry.Store(this,SVar15.key,SVar16.value,sender,method);
					}
					iVar10 = iVar10 + 1;
				} while (iVar10 < pSVar13._size);
			}
			this._TableRefreshChanges_k__BackingField = this._TableRefreshChanges_k__BackingField + iVar11;
			pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_68);
			iStack_6c = pSVar13._size;
			arg1 = func_0x02600b74(int_TypeInfo,&iStack_6c);
			iStack_70 = iVar11;
			arg2 = func_0x02600b74(int_TypeInfo,&iStack_70);
			message = System_String.Format("[Holders] table re-sync from master {0}: {1} values, {2} differed.",pIVar17,arg1,arg2);
		code_r0x02777164:
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(message);
		}
		return;
	}

	[CompilerGenerated]
	public int get_CasNacks()
	{
		return this._CasNacks_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CasNacks(int value)
	{
		this._CasNacks_k__BackingField = value;
		return;
	}

	private void ApplyCas(int id, bool hasExpected, int expected, int value, int requester = 0)
	{
		ushort uVar1;
		ushort uVar2;
		uint uVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		VirtualInvokeData *pVVar7;
		System_Collections_Generic_List_KeyValuePair_int__int___o *pSVar8;
		System_Byte_array *pSVar9;
		MethodInfo *pMVar10;
		MethodInfo *pMVar11;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar12;
		System_Collections_Generic_KeyValuePair_int__int__array *pSVar13;
		ulong uVar14;
		int *piVar15;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar16;
		System_Collections_Generic_KeyValuePair_int__int__o SStack_50;
		uint uStack_44;

		pMVar10 = (ulong)(uint)value;
		uStack_44 = 0;
		if (this.table == null) goto LAB_02775ca8;
		bVar5 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.table,id,(int *)&uStack_44,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
		if (hasExpected) {
			if (bVar5 && uStack_44 == expected) {
		LAB_02775a84:
				pSVar8 = this.changes;
				if (pSVar8 != null) {
					pSVar8._size = 0;
					pSVar8._version = pSVar8._version + 1;
					SStack_50.key = 0;
					SStack_50.value = 0;
					System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_50,id,value,  Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
					pMVar11 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
					pSVar13 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pSVar13 != null) {
						uVar3 = pSVar8._size;
						if (uVar3 < (uint)pSVar13.Length) {
							pSVar8._size = uVar3 + 1;
							pSVar13[(int)uVar3] = SStack_50;
						}
						else {
							pMVar10 = *(MethodInfo **)(*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(pSVar8,SStack_50,pMVar10);
						}
						Wardraft_Network_HolderRegistry.Commit(this,this.changes,pMVar10);
						return;
					}
				}
				goto LAB_02775ca8;
			}
		}
		else if (!bVar5) goto LAB_02775a84;
		if (requester == 0) {
			bVar4 = false;
		}
		else {
			pWVar16 = this.output;
			if (pWVar16 == null) goto LAB_02775ca8;
			pWVar12 = pWVar16.klass;
			uVar1._0_1_ = (pWVar12._2).rank;
			uVar1._1_1_ = (pWVar12._2).minimumAlignment;
			uVar14 = (ulong)uVar1;
			if (uVar14 != 0) {
				piVar15 = &((pWVar12._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
						pVVar7 = pWVar12.vtable + *piVar15;
						goto LAB_02775b38;
					}
					uVar14 = uVar14 - 1;
					piVar15 = piVar15 + 4;
				} while (uVar14 != 0);
			}
			pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar16,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,0);
		LAB_02775b38:
			iVar6 = (*pVVar7.methodPtr)(pWVar16,pVVar7.method);
			bVar4 = iVar6 != requester;
		}
		if ((bVar5 & bVar4) == 0) {
			return;
		}
		pSVar8 =  func_0x02600c80(System_Collections_Generic_List<KeyValuePair<int,_int>>_TypeInfo);
		System_Collections_Generic_List<KeyValuePair<int,_int>>.ctor(pSVar8,1, Method_System_Collections_Generic_List<KeyValuePair<int,_int>>__ctor__);
		pMVar11 = (ulong)uStack_44;
		SStack_50.key = 0;
		SStack_50.value = 0;
		System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_50,id,uStack_44, Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
		pMVar10 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
		if (pSVar8 != null) {
			pSVar13 = pSVar8._items;
			pSVar8._version = pSVar8._version + 1;
			if (pSVar13 != null) {
				uVar3 = pSVar8._size;
				if (uVar3 < (uint)pSVar13.Length) {
					pSVar8._size = uVar3 + 1;
					pSVar13[(int)uVar3] = SStack_50;
				}
				else {
					pMVar11 = *(MethodInfo **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(pSVar8,SStack_50,pMVar11);
				}
				pWVar16 = this.output;
				pSVar9 = Wardraft_Network_HolderRegistry.WriteList(this,pSVar8,pMVar11);
				if (pWVar16 != null) {
					pWVar12 = pWVar16.klass;
					uVar2._0_1_ = (pWVar12._2).rank;
					uVar2._1_1_ = (pWVar12._2).minimumAlignment;
					uVar14 = (ulong)uVar2;
					if (uVar14 != 0) {
						piVar15 = &((pWVar12._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
								pVVar7 = pWVar12.vtable + (*piVar15 + 2);
								goto LAB_02775c6c;
							}
							uVar14 = uVar14 - 1;
							piVar15 = piVar15 + 4;
						} while (uVar14 != 0);
					}
					pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar16,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,2);
		LAB_02775c6c:
					(*pVVar7.methodPtr)(pWVar16,0xca,pSVar9,requester,pVVar7.method);
					this._CasNacks_k__BackingField = this._CasNacks_k__BackingField + 1;
					return;
				}
			}
		}
		LAB_02775ca8:
		ThrowNullReferenceException();
	}

	private void ApplySets(IReadOnlyList<KeyValuePair<int, int>> values)
	{
		ushort uVar1;
		int from;
		System_Collections_Generic_List_KeyValuePair_int__int___o *__this_00;
		System_Collections_Generic_KeyValuePair_int__int__o SVar2;
		System_Collections_Generic_KeyValuePair_int__int__o SVar3;
		VirtualInvokeData *pVVar4;
		MethodInfo *in_x4;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		int index;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar8;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<KeyValuePair<int,_int>>_TypeInfo);
		System_Collections_Generic_List<KeyValuePair<int,_int>>.ctor(__this_00,values,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>__ctor__);
		Wardraft_Network_HolderRegistry.SendList(this,0xca, __this_00,0,in_x4);
		if (__this_00 != null) {
			if (0 < __this_00._size) {
				index = 0;
				do {
					SVar2 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
					SVar3 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
					pWVar8 = this.output;
					if (pWVar8 == null) goto LAB_02777bec;
					pWVar5 = pWVar8.klass;
					uVar1._0_1_ = (pWVar5._2).rank;
					uVar1._1_1_ = (pWVar5._2).minimumAlignment;
					uVar6 = (ulong)uVar1;
					if (uVar6 != 0) {
						piVar7 = &((pWVar5._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
								pVVar4 = pWVar5.vtable + *piVar7;
								goto LAB_02777ba0;
							}
							uVar6 = uVar6 - 1;
							piVar7 = piVar7 + 4;
						} while (uVar6 != 0);
					}
					pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,0);
		LAB_02777ba0:
					from = (*pVVar4.methodPtr)(pWVar8,pVVar4.method);
					Wardraft_Network_HolderRegistry.Store(this,SVar2.key,SVar3.value,from,in_x4);
					index = index + 1;
				} while (index < __this_00._size);
			}
			return;
		}
		LAB_02777bec:
		ThrowNullReferenceException();
	}

	private void Commit(List<KeyValuePair<int, int>> values)
	{
		ushort uVar1;
		int from;
		System_Collections_Generic_KeyValuePair_int__int__o SVar2;
		System_Collections_Generic_KeyValuePair_int__int__o SVar3;
		VirtualInvokeData *pVVar4;
		MethodInfo *in_x4;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		int index;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar8;

		Wardraft_Network_HolderRegistry.SendList(this,0xca, values,0,in_x4);
		if (values != null) {
			if (0 < values._size) {
				index = 0;
				do {
					SVar2 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(values,index,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
					SVar3 = System_Collections_Generic_List<KeyValuePair<int,_int>>.get_Item(values,index,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_get_Item__);
					pWVar8 = this.output;
					if (pWVar8 == null) goto LAB_02777bec;
					pWVar5 = pWVar8.klass;
					uVar1._0_1_ = (pWVar5._2).rank;
					uVar1._1_1_ = (pWVar5._2).minimumAlignment;
					uVar6 = (ulong)uVar1;
					if (uVar6 != 0) {
						piVar7 = &((pWVar5._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
								pVVar4 = pWVar5.vtable + *piVar7;
								goto LAB_02777ba0;
							}
							uVar6 = uVar6 - 1;
							piVar7 = piVar7 + 4;
						} while (uVar6 != 0);
					}
					pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,0);
		LAB_02777ba0:
					from = (*pVVar4.methodPtr)(pWVar8,pVVar4.method);
					Wardraft_Network_HolderRegistry.Store(this,SVar2.key,SVar3.value,from,in_x4);
					index = index + 1;
				} while (index < values._size);
			}
			return;
		}
		LAB_02777bec:
		ThrowNullReferenceException();
	}

	private void Store(int id, int value, int from)
	{
		System_Action_int__bool__int__o *pSVar1;

		Wardraft_Network_HolderRegistry.Settle(this,id,value,from,method);
		if (this.table != null) {
			System_Collections_Generic_Dictionary<int,_int>.set_Item(this.table,id,value,  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
			pSVar1 = this.ValueChanged;
			if (pSVar1 != null) {
				(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,id,1,value,pSVar1.method);
				return;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_Resent()
	{
		return this._Resent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Resent(int value)
	{
		this._Resent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_ResendSkipped()
	{
		return this._ResendSkipped_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ResendSkipped(int value)
	{
		this._ResendSkipped_k__BackingField = value;
		return;
	}

	private void ResendRecent()
	{
		ushort uVar1;
		int itemId;
		int value;
		int iVar2;
		bool bVar3;
		System_Collections_Generic_List_HolderRegistry_PendingSet__o *__this_00;
		System_Object_array *args;
		VirtualInvokeData *pVVar4;
		Il2CppObject *pIVar5;
		long lVar6;
		System_String_o *message;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *in_x5;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		System_Collections_Generic_List_HolderRegistry_PendingSet__o *pSVar11;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar12;
		int iVar13;
		int iStack_d0;
		int iStack_cc;
		int iStack_c8;
		int iStack_c4;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		undefined8 uStack_a8;
		ulong uStack_a0;
		int iStack_94;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		undefined8 uStack_78;
		ulong uStack_70;

		uStack_70 = 0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._list = 0x0;
		uStack_78 = 0;
		SStack_90._current = 0x0;
		iStack_94 = 0;
		pSVar11 = this.recentSets;
		if (pSVar11 != null) {
			if (pSVar11._size == 0) {
				return;
			}
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<HolderRegistry_PendingSet>_TypeInfo, method);
			System_Collections_Generic_List<HolderRegistry_PendingSet>.ctor(__this_00,pSVar11,  Method_System_Collections_Generic_List<HolderRegistry_PendingSet>__ctor__);
			pSVar11 = this.recentSets;
			if (pSVar11 != null) {
				pSVar11._size = 0;
				pSVar11._version = pSVar11._version + 1;
				if (__this_00 != null) {
					System_Collections_Generic_List<HolderRegistry_PendingSet>.GetEnumerator(&SStack_c0,__this_00,  Method_System_Collections_Generic_List<HolderRegistry_PendingSet>_GetEnumerator__);
					SStack_90._list =  CONCAT44(SStack_c0._list._4_4_,SStack_c0._list._0_4_);
					iVar13 = 0;
					SStack_90._index = SStack_c0._index;
					SStack_90._version = SStack_c0._version;
					uStack_78 = uStack_a8;
					SStack_90._current = SStack_c0._current;
					uStack_70 = uStack_a0;
					while (bVar3 = System_Collections_Generic_List_Enumerator<HolderRegistry_PendingSet>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<HolderRegistry_PendingSet>_MoveNext__), uVar9 = uStack_70, bVar3) {
						itemId = (int)SStack_90._current;
						value = SStack_90._current._4_4_;
						iVar2 = uStack_78._4_4_;
						bVar3 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.table,(int)SStack_90._current,&iStack_94,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
						if ((bVar3 && iStack_94 == value) || (((uVar9 & 1) != 0 && ((((uVar9 & 0x100) == 0) == bVar3 || ((iStack_94 != iVar2 && (bVar3)))))))) {
							this._ResendSkipped_k__BackingField = this._ResendSkipped_k__BackingField + 1;
						}
						else {
							iVar13 = iVar13 + 1;
							this._Resent_k__BackingField = this._Resent_k__BackingField + 1;
							Wardraft_Network_HolderRegistry.CompareAndSet(this,itemId,bVar3,iStack_94,value,in_x5);
						}
					}
					System_Collections_Generic_List_Enumerator<HolderRegistry_PendingSet>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<HolderRegistry_PendingSet>_Dispose__);
					args = func_0x02600adc(object___TypeInfo,5);
					pWVar12 = this.output;
					if (pWVar12 != null) {
						pWVar8 = pWVar12.klass;
						uVar1._0_1_ = (pWVar8._2).rank;
						uVar1._1_1_ = (pWVar8._2).minimumAlignment;
						uVar9 = (ulong)uVar1;
						if (uVar9 != 0) {
							piVar10 = &((pWVar8._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
									pVVar4 = pWVar8.vtable + (*piVar10 + 1);
									goto LAB_027754d0;
								}
								uVar9 = uVar9 - 1;
								piVar10 = piVar10 + 4;
							} while (uVar9 != 0);
						}
						pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,1);
		LAB_027754d0:
						SStack_c0._list._0_4_ = (*pVVar4.methodPtr)(pWVar12,pVVar4.method);
						pIVar5 = func_0x02600b74(int_TypeInfo,&SStack_c0);
						if (args != null) {
							if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		LAB_027756c4:
								uVar7 = func_0x02600cac();
								FUN_02600b5c(uVar7,0);
							}
							if ((int)args.Length != 0) {
								args[0] = pIVar5;
								func_0x026009b8(args.m_Items,pIVar5);
								iStack_c4 = __this_00._size;
								pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_c4);
								if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_027756c4;
								if (1 < (uint)args.Length) {
									args[1] = pIVar5;
									func_0x026009b8(args.m_Items + 1,pIVar5);
									iStack_c8 = iVar13;
									pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_c8);
									if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_027756c4;
									if (2 < (uint)args.Length) {
										args[2] = pIVar5;
										func_0x026009b8(args.m_Items + 2,pIVar5);
										iStack_cc = this._Resent_k__BackingField;
										pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_cc);
										if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_027756c4;
										if (3 < (uint)args.Length) {
											args[3] = pIVar5;
											func_0x026009b8(args.m_Items + 3,pIVar5);
											iStack_d0 = this._ResendSkipped_k__BackingField;
											pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_d0);
											if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_027756c4;
											if (4 < (uint)args.Length) {
												args[4] = pIVar5;
												func_0x026009b8(args.m_Items + 4,pIVar5);
												message = System_String.Format("[Holders] master changed to {0}: {1} unanswered request(s) of ours checked, {2} re-sent (totals: re-sent {3} / skipped {4}).",args);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(message);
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
		}
		ThrowNullReferenceException();
	}

	private byte[] WriteList(IReadOnlyList<KeyValuePair<int, int>> values)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		short v;
		int iVar5;
		VirtualInvokeData *pVVar6;
		int v_00;
		System_Byte_array *dst;
		System_Collections_Generic_IReadOnlyList_KeyValuePair_int__int___c *pSVar7;
		ulong uVar8;
		int *piVar9;
		int iVar10;
		Wardraft_Network_Items_NetWriter_o *pWVar11;

		if ((this.writer != null) && (Wardraft_Network_Items_NetWriter.Clear(this.writer), values != null)) {
			pSVar7 = values.klass;
			pWVar11 = this.writer;
			uVar1._0_1_ = (pSVar7._2).rank;
			uVar1._1_1_ = (pSVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar1;
			if (uVar8 != 0) {
				piVar9 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo) {
						pVVar6 = pSVar7.vtable + *piVar9;
						goto LAB_027778e0;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar6 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_027778e0:
			v = (*pVVar6.methodPtr)(values,pVVar6.method);
			if (pWVar11 != null) {
				Wardraft_Network_Items_NetWriter.UShort(pWVar11,v);
				iVar10 = 0;
				do {
					pSVar7 = values.klass;
					uVar2._0_1_ = (pSVar7._2).rank;
					uVar2._1_1_ = (pSVar7._2).minimumAlignment;
					uVar8 = (ulong)uVar2;
					if (uVar8 != 0) {
						piVar9 = &((pSVar7._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo) {
								pVVar6 = pSVar7.vtable + *piVar9;
								goto LAB_02777958;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					pVVar6 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_02777958:
					iVar5 = (*pVVar6.methodPtr)(values,pVVar6.method);
					pWVar11 = this.writer;
					if (iVar5 <= iVar10) {
						if (pWVar11 != null) {
							dst =  func_0x02600adc(byte___TypeInfo,pWVar11._Length_k__BackingField);
							System_Buffer.BlockCopy(pWVar11.buffer,0,dst,0, pWVar11._Length_k__BackingField);
							return dst;
						}
						break;
					}
					pSVar7 = values.klass;
					uVar3._0_1_ = (pSVar7._2).rank;
					uVar3._1_1_ = (pSVar7._2).minimumAlignment;
					uVar8 = (ulong)uVar3;
					if (uVar8 != 0) {
						piVar9 = &((pSVar7._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo) {
								pVVar6 = pSVar7.vtable + *piVar9;
								goto LAB_027779bc;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					pVVar6 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_027779bc:
					iVar5 = (*pVVar6.methodPtr)(values,iVar10,pVVar6.method);
					if (pWVar11 == null) break;
					Wardraft_Network_Items_NetWriter.Int(pWVar11,iVar5);
					pSVar7 = values.klass;
					pWVar11 = this.writer;
					uVar4._0_1_ = (pSVar7._2).rank;
					uVar4._1_1_ = (pSVar7._2).minimumAlignment;
					uVar8 = (ulong)uVar4;
					if (uVar8 != 0) {
						piVar9 = &((pSVar7._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo) {
								pVVar6 = pSVar7.vtable + *piVar9;
								goto LAB_02777a30;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					pVVar6 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_02777a30:
					(*pVVar6.methodPtr)(values,iVar10,pVVar6.method);
					if (pWVar11 == null) break;
					Wardraft_Network_Items_NetWriter.Int(pWVar11,v_00);
					iVar10 = iVar10 + 1;
				} while( true );
			}
		}
		ThrowNullReferenceException();
	}

	private List<KeyValuePair<int, int>> TableForAnswer()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_KeyValuePair_int__int__o item;
		bool bVar3;
		int capacity;
		System_Collections_Generic_List_KeyValuePair_int__int___o *__this_00;
		ulong uVar4;
		System_Func_int__bool__o *pSVar5;
		System_Collections_Generic_KeyValuePair_int__int__array *pSVar6;
		undefined1 auStack_80 [32];
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_60;
		undefined8 uStack_58;
		System_Collections_Generic_KeyValuePair_int__int__o SStack_50;
		Il2CppObject *pIStack_48;

		uStack_58._0_4_ = 0;
		uStack_58._4_4_ = 0;
		pSStack_60 = 0x0;
		pIStack_48 = 0x0;
		SStack_50 = (System_Collections_Generic_KeyValuePair_int__int__o)0x0;
		if (this.table != null) {
			capacity = System_Collections_Generic_Dictionary<int,_int>.get_Count(this.table,  Method_System_Collections_Generic_Dictionary<int,_int>_get_Count__);
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<KeyValuePair<int,_int>>_TypeInfo);
			System_Collections_Generic_List<KeyValuePair<int,_int>>.ctor(__this_00,capacity,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>__ctor__);
			if (this.table != null) {
				System_Collections_Generic_Dictionary<int,_int>.GetEnumerator(auStack_80, this.table,  Method_System_Collections_Generic_Dictionary<int,_int>_GetEnumerator__);
				uStack_58._0_4_ = auStack_80._8_4_;
				uStack_58._4_4_ = auStack_80._12_4_;
				pSStack_60 = auStack_80._0_8_;
				pIStack_48 = auStack_80._24_8_;
				SStack_50.key = auStack_80._16_4_;
				SStack_50.value = auStack_80._20_4_;
				while( true ) {
					do {
						bVar3 = System_Collections_Generic_Dictionary_Enumerator<int,_int>.MoveNext( &pSStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_MoveNext__);
						item = SStack_50;
						if (!bVar3) {
							System_Collections_Generic_Dictionary_Enumerator<int,_int>.Dispose( &pSStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_Dispose__);
							return __this_00;
						}
					} while ((((ulong)SStack_50 >> 0x20 == 0) && (pSVar5 = this.KeepZeroEntry, pSVar5 != null)) && (uVar4 = (*(code *)pSVar5.invoke_impl) (pSVar5.method_code,(ulong)SStack_50 & 0xffffffff,pSVar5.method), (uVar4 & 1) == 0));
					pMVar2 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
					if (__this_00 == null) break;
					pSVar6 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar6.Length) {
						__this_00._size = uVar1 + 1;
						pSVar6[(int)uVar1] = item;
					}
					else {
						System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(__this_00,item, *(MethodInfo_33B59CC **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private void SendList(byte code, IReadOnlyList<KeyValuePair<int, int>> values, int target)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		uint uVar7;
		MethodInfo *pMVar8;
		int iVar9;
		int iVar10;
		VirtualInvokeData *pVVar11;
		System_Collections_Generic_List_KeyValuePair_int__int___o *__this_00;
		System_Collections_Generic_KeyValuePair_int__int__o item;
		System_Byte_array *pSVar12;
		System_Collections_Generic_IReadOnlyList_KeyValuePair_int__int___o *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_IReadOnlyList_KeyValuePair_int__int___c *pSVar13;
		System_Collections_Generic_KeyValuePair_int__int__array *pSVar14;
		Wardraft_Network_HolderRegistry_IOutput_c *pWVar15;
		ulong uVar16;
		int *piVar17;
		Wardraft_Network_HolderRegistry_IOutput_o *pWVar18;

		method_00 = values;
		if (values != null) {
			pSVar13 = values.klass;
			uVar1._0_1_ = (pSVar13._2).rank;
			uVar1._1_1_ = (pSVar13._2).minimumAlignment;
			uVar16 = (ulong)uVar1;
			if (uVar16 != 0) {
				piVar17 = &((pSVar13._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo) {
						pVVar11 = pSVar13.vtable + *piVar17;
						goto LAB_02776518;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			method_00 = 0x0;
			pVVar11 = (VirtualInvokeData *)func_0x025e35b8(values);
		LAB_02776518:
			iVar9 = (*pVVar11.methodPtr)(values,pVVar11.method);
			if (0x2d < iVar9) {
				this._ChunkedSends_k__BackingField = this._ChunkedSends_k__BackingField + 1;
				__this_00 =  func_0x02600c80(System_Collections_Generic_List<KeyValuePair<int,_int>>_TypeInfo);
				System_Collections_Generic_List<KeyValuePair<int,_int>>.ctor(__this_00,0x2d,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>__ctor__);
				iVar9 = 0;
				do {
					pSVar13 = values.klass;
					uVar2._0_1_ = (pSVar13._2).rank;
					uVar2._1_1_ = (pSVar13._2).minimumAlignment;
					uVar16 = (ulong)uVar2;
					if (uVar16 != 0) {
						piVar17 = &((pSVar13._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo) {
								pVVar11 = pSVar13.vtable + *piVar17;
								goto LAB_027765c0;
							}
							uVar16 = uVar16 - 1;
							piVar17 = piVar17 + 4;
						} while (uVar16 != 0);
					}
					pVVar11 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_027765c0:
					iVar10 = (*pVVar11.methodPtr)(values,pVVar11.method);
					if (iVar10 <= iVar9) {
						return;
					}
					pSVar13 = values.klass;
					uVar3._0_1_ = (pSVar13._2).rank;
					uVar3._1_1_ = (pSVar13._2).minimumAlignment;
					uVar16 = (ulong)uVar3;
					if (uVar16 != 0) {
						piVar17 = &((pSVar13._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo) {
								pVVar11 = pSVar13.vtable + *piVar17;
								goto LAB_02776620;
							}
							uVar16 = uVar16 - 1;
							piVar17 = piVar17 + 4;
						} while (uVar16 != 0);
					}
					pVVar11 = (VirtualInvokeData *) func_0x025e35b8(values, System_Collections_Generic_IReadOnlyList<KeyValuePair<int,_int>>_TypeInfo,0);
		LAB_02776620:
					method_01 = pVVar11.method;
					item = (System_Collections_Generic_KeyValuePair_int__int__o) (*pVVar11.methodPtr)(values,iVar9);
					pMVar8 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
					if (__this_00 == null) goto LAB_02776850;
					pSVar14 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar14 == null) goto LAB_02776850;
					uVar7 = __this_00._size;
					if (uVar7 < (uint)pSVar14.Length) {
						__this_00._size = uVar7 + 1;
						pSVar14[(int)uVar7] = item;
					}
					else {
						method_01 = *(MethodInfo **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(__this_00,item,method_01);
					}
					if (__this_00._size == 0x2d) {
		LAB_027766f8:
						pWVar18 = this.output;
						pSVar12 = Wardraft_Network_HolderRegistry.WriteList(this,__this_00,method_01);
						if (pWVar18 == null) goto LAB_02776850;
						pWVar15 = pWVar18.klass;
						uVar5._0_1_ = (pWVar15._2).rank;
						uVar5._1_1_ = (pWVar15._2).minimumAlignment;
						uVar16 = (ulong)uVar5;
						if (uVar16 != 0) {
							piVar17 = &((pWVar15._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
									pVVar11 = pWVar15.vtable + (*piVar17 + 2);
									goto LAB_02776768;
								}
								uVar16 = uVar16 - 1;
								piVar17 = piVar17 + 4;
							} while (uVar16 != 0);
						}
						pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pWVar18,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,2);
		LAB_02776768:
						(*pVVar11.methodPtr)(pWVar18,code,pSVar12,target,pVVar11.method);
						__this_00._size = 0;
						__this_00._version = __this_00._version + 1;
					}
					else {
						pSVar13 = values.klass;
						uVar4._0_1_ = (pSVar13._2).rank;
						uVar4._1_1_ = (pSVar13._2).minimumAlignment;
						uVar16 = (ulong)uVar4;
						if (uVar16 != 0) {
							piVar17 = &((pSVar13._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType ==  System_Collections_Generic_IReadOnlyCollection<KeyValuePair<int,_int>>_TypeInfo) {
									pVVar11 = pSVar13.vtable + *piVar17;
									goto LAB_027766e0;
								}
								uVar16 = uVar16 - 1;
								piVar17 = piVar17 + 4;
							} while (uVar16 != 0);
						}
						method_01 = 0x0;
						pVVar11 = (VirtualInvokeData *)func_0x025e35b8(values);
		LAB_027766e0:
						iVar10 = (*pVVar11.methodPtr)(values,pVVar11.method);
						if (iVar9 == iVar10 + -1) goto LAB_027766f8;
					}
					iVar9 = iVar9 + 1;
				} while( true );
			}
			pWVar18 = this.output;
			pSVar12 = Wardraft_Network_HolderRegistry.WriteList(this,values,method_00);
			if (pWVar18 != null) {
				pWVar15 = pWVar18.klass;
				uVar6._0_1_ = (pWVar15._2).rank;
				uVar6._1_1_ = (pWVar15._2).minimumAlignment;
				uVar16 = (ulong)uVar6;
				if (uVar16 != 0) {
					piVar17 = &((pWVar15._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == Wardraft_Network_HolderRegistry_IOutput_TypeInfo) {
							pVVar11 = pWVar15.vtable + (*piVar17 + 2);
							goto LAB_02776820;
						}
						uVar16 = uVar16 - 1;
						piVar17 = piVar17 + 4;
					} while (uVar16 != 0);
				}
				pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pWVar18,Wardraft_Network_HolderRegistry_IOutput_TypeInfo,2);
		LAB_02776820:
				(*pVVar11.methodPtr)(pWVar18,code,pSVar12,target,pVVar11.method);
				return;
			}
		}
		LAB_02776850:
		ThrowNullReferenceException();
	}

	private static List<KeyValuePair<int, int>> ReadList(ref NetReader r)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		ushort uVar3;
		int key;
		int value;
		System_Collections_Generic_List_KeyValuePair_int__int___o *this;
		System_Collections_Generic_KeyValuePair_int__int__array *pSVar5;
		System_Collections_Generic_KeyValuePair_int__int__o SStack_38;
		uint uVar4;

		uVar3 = Wardraft_Network_Items_NetReader.UShort(r);
		uVar4 = (uint)uVar3;
		this =  func_0x02600c80(System_Collections_Generic_List<KeyValuePair<int,_int>>_TypeInfo);
		System_Collections_Generic_List<KeyValuePair<int,_int>>.ctor(this,(uint)uVar3,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>__ctor__);
		if (uVar3 != 0) {
			do {
				if (r.failed != false) {
					return this;
				}
				key = Wardraft_Network_Items_NetReader.Int(r);
				value = Wardraft_Network_Items_NetReader.Int(r);
				SStack_38.key = 0;
				SStack_38.value = 0;
				System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_38,key,value,  Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
				pMVar2 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
				if (this == null) {
		LAB_027774e4:
					ThrowNullReferenceException();
				}
				pSVar5 = this._items;
				this._version = this._version + 1;
				if (pSVar5 == null) goto LAB_027774e4;
				uVar1 = this._size;
				if (uVar1 < (uint)pSVar5.Length) {
					this._size = uVar1 + 1;
					pSVar5[(int)uVar1] = SStack_38;
				}
				else {
					System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(this,SStack_38, *(MethodInfo_33B59CC **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				uVar4 = uVar4 - 1;
			} while (uVar4 != 0);
		}
		return this;
	}
}

