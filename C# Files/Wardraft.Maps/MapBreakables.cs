// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class MapBreakables.<Start>d__60 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 585
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MapBreakables <>4__this; // 0x20
	private int <n>5__2; // 0x28
	private BreakableGlass[] <>7__wrap2; // 0x30
	private int <>7__wrap3; // 0x38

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
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		uint uVar2;
		UnityEngine_Vector2_o impact;
		bool bVar3;
		MethodInfo *pMVar4;
		Wardraft_Maps_GlassSettings_o *s;
		UnityEngine_Transform_o *parent;
		Wardraft_Maps_BreakableGlass_array **ppWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		uint uVar6;
		ulong uVar7;
		Wardraft_Maps_BreakableGlass_array *pWVar8;
		Wardraft_Maps_MapBreakables_o *map;
		Wardraft_Maps_BreakableGlass_o *pWVar9;
		ulong uVar10;
		undefined1 auVar11 [16];

		auVar11._8_8_ = method;
		auVar11._0_8_ = this;
		pMVar4 = auVar11._0_8_;
		if ((uint)this.__1__state < 4) {
			map = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				if ((map == null) || (pWVar8 = map.glass, pWVar8 == null)) goto code_r0x02831e4c;
				if (0 < (int)pWVar8.Length) {
					uVar10 = 0;
					uVar7 = pWVar8.Length & 0xffffffff;
					do {
						if (uVar7 <= uVar10) {
		code_r0x02831e50:
							ThrowIndexOutOfRangeException();
						}
						pWVar9 = pWVar8[uVar10];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar4 = 0x0;
						bVar3 = UnityEngine_Object.op_Inequality(pWVar9,null);
						if (bVar3) {
							if (pWVar9 == null) goto code_r0x02831e4c;
							Wardraft_Maps_BreakableGlass.SetBroken(pWVar9,false,pMVar4);
						}
						uVar6 = (uint)pWVar8.Length;
						uVar7 = (ulong)uVar6;
						uVar10 = uVar10 + 1;
					} while ((long)uVar10 < (long)(int)uVar6);
				}
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				bVar3 = true;
				this.__1__state = 1;
				break;
			case 1:
				this.__1__state = -1;
				Wardraft_Maps_GlassFracture.Prepare(pMVar4);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
		code_r0x02831e30:
				bVar3 = true;
				break;
			case 2:
				this.__1__state = -1;
				impact = UnityEngine_Vector2.zeroVector;
				s = Wardraft_Maps_GlassSettings.Get(pMVar4);
				Wardraft_Maps_GlassFracture.Build((UnityEngine_Vector2_o)0x3f8000003f99999a,impact,1,true,s,in_x3);
				this._n_5__2 = 0;
				if (map != null) {
					this.__7__wrap2 = map.glass;
					func_0x026009b8(&this.__7__wrap2);
					uVar6 = 0;
					this.__7__wrap3 = 0;
					while( true ) {
						ppWVar5 = &this.__7__wrap2;
						pWVar8 = *ppWVar5;
						if (pWVar8 == null) break;
						uVar2 = (uint)pWVar8.Length;
						if ((int)uVar2 <= (int)uVar6) {
							*ppWVar5 = 0x0;
							func_0x026009b8(ppWVar5,0);
							if (map != null) {
								map._Ready_k__BackingField = true;
								pMVar4 = extraout_x1;
								if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar4 = extraout_x1_00;
								}
								Wardraft_Maps_MapEvents.Flush(map,pMVar4);
								Wardraft_Maps_MapBreakables.RequestState(map,method_00);
								goto LAB_02831e10;
							}
							break;
						}
						if (uVar2 <= uVar6) goto code_r0x02831e50;
						pWVar9 = pWVar8[(int)uVar6];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pWVar9,null);
						if (!bVar3) {
							if ((map == null) || (parent = UnityEngine_Component.get_transform(map), pWVar9 == null)) break;
							Wardraft_Maps_BreakableGlass.PrepareShards(pWVar9,parent,map.shardMaterial,in_x3);
							iVar1 = this._n_5__2 + 1;
							this._n_5__2 = iVar1;
							if ((iVar1 * -0x55555555 + 0x2aaaaaaaU >> 1 | iVar1 * -0x80000000) < 0x2aaaaaab) {
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								this.__1__state = 3;
								goto code_r0x02831e30;
							}
						}
		code_r0x02831dac:
						uVar6 = this.__7__wrap3 + 1;
						this.__7__wrap3 = uVar6;
					}
				}
		code_r0x02831e4c:
				ThrowNullReferenceException();
			case 3:
				this.__1__state = -1;
				goto code_r0x02831dac;
			}
		}
		else {
		LAB_02831e10:
			bVar3 = false;
		}
		return bVar3;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Maps_MapBreakables_<Start>d__60_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Maps
[DefaultExecutionOrder(800)]
public class MapBreakables : MonoBehaviour // TypeDefIndex: 586
{
	// Fields
	public BreakableGlass[] glass; // 0x20
	public CctvCamera[] cameras; // 0x28
	[Tooltip("Material of the broken pieces (WARDRAFT/WindowGlass, two-sided).")]
	public Material shardMaterial; // 0x30
	[CompilerGenerated]
	private static MapBreakables <Current>k__BackingField; // 0x0
	[CompilerGenerated]
	private bool <Ready>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <GlassBroken>k__BackingField; // 0x3C
	[CompilerGenerated]
	private int <LiveBreaks>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <SettledBreaks>k__BackingField; // 0x44
	[CompilerGenerated]
	private int <Rebuilt>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <ActiveShards>k__BackingField; // 0x4C
	[CompilerGenerated]
	private int <PeakActiveShards>k__BackingField; // 0x50
	[CompilerGenerated]
	private float <LastBreakMs>k__BackingField; // 0x54
	[CompilerGenerated]
	private bool <SnapshotReceived>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <SnapshotsSent>k__BackingField; // 0x5C
	public static Action<BreakableGlass> GlassBrokeEvent; // 0x8
	private readonly Dictionary<int, GlassBreakRecord> broken; // 0x60
	private readonly List<GlassShards> falling; // 0x68
	private readonly Queue<GlassBreakRecord> settleQueue; // 0x70
	private readonly Queue<GlassBreakRecord> liveQueue; // 0x78
	public const int MaxLiveBuildsPerFrame = 2;
	private readonly List<GlassShards> tinklePending; // 0x80
	private readonly float[] shatterTimes; // 0x88
	private readonly NetWriter writer; // 0x90
	private CombatNetwork subscribedCore; // 0x98
	private float requestAgainAt; // 0xA0
	private int requestTries; // 0xA4
	public const float HoldThrownSeconds = 0.6;
	private readonly HashSet<int> predictedGlass; // 0xA8
	private readonly HashSet<int> predictedCams; // 0xB0
	[TupleElementNames(new[] { "rec", "until" })]
	private readonly Dictionary<int, ValueTuple<GlassBreakRecord, float>> heldGlass; // 0xB8
	[CompilerGenerated]
	private int <Predicted>k__BackingField; // 0xC0
	[CompilerGenerated]
	private int <Confirmed>k__BackingField; // 0xC4
	private static readonly RaycastHit[] losHits; // 0x10
	private int liveBuiltFrame; // 0xC8
	private int liveBuiltCount; // 0xCC
	private int holdLiveUntilFrame; // 0xD0
	private AudioSource[] shatterVoices; // 0xD8
	private int shatterNext; // 0xE0
	[CompilerGenerated]
	private int <ShattersPlayed>k__BackingField; // 0xE4
	[CompilerGenerated]
	private AudioSource <LastShatterVoice>k__BackingField; // 0xE8
	public static float ShardLifetime; // 0x18
	private float nextShardCheck; // 0xF0
	private double clockOffset; // 0xF8
	private bool clockInit; // 0x100
	[CompilerGenerated]
	private double <PanClockSeconds>k__BackingField; // 0x108

	// Properties
	public static MapBreakables Current { get; set; }
	public bool Ready { get; set; }
	public int GlassBroken { get; set; }
	public int LiveBreaks { get; set; }
	public int SettledBreaks { get; set; }
	public int Rebuilt { get; set; }
	public int ActiveShards { get; set; }
	public int PeakActiveShards { get; set; }
	public float LastBreakMs { get; set; }
	public bool SnapshotReceived { get; set; }
	public int SnapshotsSent { get; set; }
	public int Predicted { get; set; }
	public int Confirmed { get; set; }
	public int LiveQueueCount { get; }
	public int ShattersPlayed { get; set; }
	public AudioSource LastShatterVoice { get; set; }
	public double PanClockSeconds { get; set; }
	public int BrokenCount { get; }
	public int SettleQueueCount { get; }
	public int FallingWindows { get; }

	// Methods

	[CompilerGenerated]
	public static MapBreakables get_Current()
	{
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Maps_MapBreakables._Current_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Current(MapBreakables value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Maps_MapBreakables_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo,method);
		}
		Wardraft_Maps_MapBreakables._Current_k__BackingField = value;
		pWVar4 = Wardraft_Maps_MapBreakables_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public int get_GlassBroken()
	{
		return this._GlassBroken_k__BackingField;
	}

	[CompilerGenerated]
	private void set_GlassBroken(int value)
	{
		this._GlassBroken_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_LiveBreaks()
	{
		return this._LiveBreaks_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LiveBreaks(int value)
	{
		this._LiveBreaks_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_SettledBreaks()
	{
		return this._SettledBreaks_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SettledBreaks(int value)
	{
		this._SettledBreaks_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Rebuilt()
	{
		return this._Rebuilt_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Rebuilt(int value)
	{
		this._Rebuilt_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_ActiveShards()
	{
		return this._ActiveShards_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ActiveShards(int value)
	{
		this._ActiveShards_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_PeakActiveShards()
	{
		return this._PeakActiveShards_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PeakActiveShards(int value)
	{
		this._PeakActiveShards_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_LastBreakMs()
	{
		return this._LastBreakMs_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastBreakMs(float value)
	{
		this._LastBreakMs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_SnapshotReceived()
	{
		return this._SnapshotReceived_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SnapshotReceived(bool value)
	{
		this._SnapshotReceived_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_SnapshotsSent()
	{
		return this._SnapshotsSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SnapshotsSent(int value)
	{
		this._SnapshotsSent_k__BackingField = value;
		return;
	}

	private void OnEnable()
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Maps_BreakableGlass_array *pWVar3;
		Wardraft_Maps_CctvCamera_array *pWVar4;
		Wardraft_Maps_BreakableGlass_o *x;
		Wardraft_Maps_CctvCamera_o *x_00;
		ulong uVar5;

		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo,method);
		}
		Wardraft_Maps_MapBreakables._Current_k__BackingField = this;
		func_0x026009b8(Wardraft_Maps_MapBreakables_TypeInfo.static_fields,this);
		pWVar3 = this.glass;
		if (pWVar3 != null) {
			uVar5 = 0;
			do {
				uVar1 = (uint)pWVar3.Length;
				if ((long)(int)uVar1 <= (long)uVar5) {
					pWVar4 = this.cameras;
					if (pWVar4 != null) {
						uVar5 = 0;
						goto LAB_0282befc;
					}
					break;
				}
				if (uVar1 <= uVar5) goto LAB_0282bf7c;
				x = pWVar3[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				pWVar3 = this.glass;
				if (bVar2) {
					if (pWVar3 == null) break;
					if ((uint)pWVar3.Length <= uVar5) goto LAB_0282bf7c;
					if (pWVar3[uVar5] == null) break;
					pWVar3[uVar5].id = (int)uVar5;
				}
				uVar5 = uVar5 + 1;
			} while (pWVar3 != null);
		}
		goto LAB_0282bf68;
		while (uVar5 = uVar5 + 1, pWVar4 != null) {
		LAB_0282befc:
			uVar1 = (uint)pWVar4.Length;
			if ((long)(int)uVar1 <= (long)uVar5) {
				return;
			}
			if (uVar1 <= uVar5) goto LAB_0282bf7c;
			x_00 = pWVar4[uVar5];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
			pWVar4 = this.cameras;
			if (bVar2) {
				if (pWVar4 == null) break;
				if ((uint)pWVar4.Length <= uVar5) {
		LAB_0282bf7c:
					ThrowIndexOutOfRangeException();
				}
				if (pWVar4[uVar5] == null) break;
				pWVar4[uVar5].id = (int)uVar5;
			}
		}
		LAB_0282bf68:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MapBreakables.<Start>d__60))]
	private IEnumerator Start()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Maps_MapBreakables_<Start>d__60_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void OnDisable()
	{
		bool bVar1;
		System_Action_ExplosionEvent__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Maps_MapBreakables_o *x;
		Wardraft_Combat_CombatNetwork_o *__this_01;

		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Maps_MapBreakables._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,this);
		if (bVar1) {
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Maps_MapBreakables._Current_k__BackingField = 0x0;
			func_0x026009b8(Wardraft_Maps_MapBreakables_TypeInfo.static_fields,0);
		}
		__this_01 = this.subscribedCore;
		if (__this_01 != null) {
			__this_00 =  func_0x02600c80(System_Action<ExplosionEvent>_TypeInfo);
			System_Action<ExplosionEvent>.ctor(__this_00,this, (longlong)Method_Wardraft_Maps_MapBreakables_OnExploded__,null);
			Wardraft_Combat_CombatNetwork.remove_Exploded(__this_01,__this_00);
			this.subscribedCore = 0x0;
			func_0x026009b8(&this.subscribedCore,0);
		}
		this._Ready_k__BackingField = false;
		return;
	}

	private void OnDestroy()
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		ulong uVar3;
		Wardraft_Maps_BreakableGlass_o *x;
		Wardraft_Maps_GlassShards_o **ppWVar4;
		Wardraft_Maps_BreakableGlass_array *pWVar5;
		ulong uVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_68;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;

		SStack_50._list = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		if (this.falling != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_68,this.falling,  Method_System_Collections_Generic_List<GlassShards>_GetEnumerator__);
			SStack_50._index = SStack_68._index;
			SStack_50._version = SStack_68._version;
			SStack_50._list = SStack_68._list;
			SStack_50._current = SStack_68._current;
			while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<GlassShards>_MoveNext__), bVar2) {
				Wardraft_Maps_GlassShards.Destroy(SStack_50._current,method_00);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<GlassShards>_Dispose__);
			pWVar5 = this.glass;
			if (pWVar5 != null) {
				if (0 < (int)pWVar5.Length) {
					uVar6 = 0;
					uVar3 = pWVar5.Length & 0xffffffff;
					do {
						x = pWVar5[uVar6];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar2) {
							if (x == null) goto LAB_0282c32c;
							ppWVar4 = &x.shards;
							if (*ppWVar4 != null) {
								Wardraft_Maps_GlassShards.Destroy(*ppWVar4,method_01);
								*ppWVar4 = 0x0;
								func_0x026009b8(ppWVar4,0);
							}
						}
						uVar1 = (uint)pWVar5.Length;
						uVar3 = (ulong)uVar1;
						uVar6 = uVar6 + 1;
					} while ((long)uVar6 < (long)(int)uVar1);
				}
				return;
			}
		}
		LAB_0282c32c:
		ThrowNullReferenceException();
	}

	private void RequestState()
	{
		ushort uVar1;
		bool bVar2;
		int target;
		Wardraft_Maps_MapEvents_c *pWVar3;
		System_Byte_array *payload;
		VirtualInvokeData *pVVar4;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		Wardraft_Maps_IMapEventTransport_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Maps_IMapEventTransport_o *pWVar8;
		float fVar9;

		pWVar3 = Wardraft_Maps_MapEvents_TypeInfo;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo,method);
		}
		bVar2 = Wardraft_Maps_MapEvents.get_Online(pWVar3);
		if (bVar2) {
			pWVar3 = Wardraft_Maps_MapEvents_TypeInfo;
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Maps_MapEvents.get_IsMaster(pWVar3);
			if (!bVar2) {
				payload = func_0x02600adc(byte___TypeInfo,0);
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
				}
				pWVar8 = Wardraft_Maps_MapEvents.Transport;
				pWVar5 = pWVar8.klass;
				uVar1._0_1_ = (pWVar5._2).rank;
				uVar1._1_1_ = (pWVar5._2).minimumAlignment;
				uVar6 = (ulong)uVar1;
				if (uVar6 != 0) {
					piVar7 = &((pWVar5._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
							pVVar4 = pWVar5.vtable + (*piVar7 + 2);
							goto LAB_0282c4ac;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Maps_IMapEventTransport_TypeInfo,2);
		LAB_0282c4ac:
				target = (*pVVar4.methodPtr)(pWVar8,pVVar4.method);
				Wardraft_Maps_MapEvents.Send(0xad,payload,target,in_x3);
				this.requestTries = this.requestTries + 1;
				fVar9 = UnityEngine_Time.get_time();
				this.requestAgainAt = fVar9 + 4.0;
			}
		}
		return;
	}

	public void BreakGlassLocal(BreakableGlass g, Vector3 worldPoint, Vector3 dir, BreakCause cause)
	{
		int iVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Maps_MapEvents_c *method_00;
		Wardraft_Maps_GlassBreakRecord_array *recs;
		MethodInfo *method_01;
		MethodInfo *method_02;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		Wardraft_Maps_GlassBreakRecord_o WStack_100;
		undefined8 uStack_d0;
		UnityEngine_Vector2_o UStack_c8;
		undefined1 auStack_c0 [8];
		ulong uStack_b8;
		undefined8 uStack_b0;
		ulong uStack_a0;
		UnityEngine_Vector2_o UStack_98;
		undefined1 auStack_90 [32];

		fVar5 = dir.z;
		fVar4 = dir.x;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(g,null);
		if (!bVar2) {
			if (g == null) {
		LAB_02820484:
				ThrowNullReferenceException();
			}
			if (g._Broken_k__BackingField == false) {
				uStack_b0._0_4_ = 0;
				uStack_b0._4_4_ = 0;
				UStack_c8.x = 0.0;
				UStack_c8.y = 0.0;
				uStack_b8 = 0;
				auStack_c0._0_4_ = 0.0;
				auStack_c0._4_4_ = 0.0;
				uStack_d0 = (ulong)CONCAT14(cause,g.id);
				UStack_c8 = Wardraft_Maps_BreakableGlass.ToPane(g,worldPoint,method_01);
				fVar6 = fVar5 * fVar5 + fVar4 * fVar4 + dir.y * dir.y;
				if (fVar6 <= 1e-06) {
					__this_00 = UnityEngine_Component.get_transform(g);
					if (__this_00 == null) goto LAB_02820484;
					UVar7 = UnityEngine_Transform.get_forward(__this_00);
					fVar4 = -UVar7.x;
					fVar5 = -UVar7.z;
				}
				else {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar6 = SQRT(fVar6);
					if (fVar6 <= 1e-05) {
						fVar4 = (UnityEngine_Vector3.zeroVector).x;
						fVar5 = (UnityEngine_Vector3.zeroVector).z;
					}
					else {
						fVar4 = fVar4 / fVar6;
						fVar5 = fVar5 / fVar6;
					}
				}
				auStack_c0._0_4_ = fVar4;
				uStack_b8._0_4_ = fVar5;
				iVar1 = g.id;
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uStack_b8 = CONCAT44(iVar1 * 0x9e37 + 0xce70,(float)uStack_b8) & 0xfffeffffffff | 0x100000000;
				method_00 = Wardraft_Maps_MapEvents_TypeInfo;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				uVar3 = Wardraft_Maps_MapEvents.get_NowMs(method_00);
				uStack_b0 = CONCAT44(uStack_b0._4_4_,uVar3);
				auStack_90._20_4_ = Wardraft_Maps_MapEvents.get_LocalActor((ulong)uVar3);
				uStack_b0._4_4_ = auStack_90._20_4_;
				method_02 = 0x1;
				UStack_98 = UStack_c8;
				uStack_a0 = uStack_d0;
				auStack_90._8_8_ = uStack_b8;
				auStack_90._0_8_ = auStack_c0;
				WStack_100.impact = UStack_c8;
				WStack_100.id = (undefined4)uStack_d0;
				WStack_100.cause = uStack_d0._4_1_;
				WStack_100._5_3_ = uStack_d0._5_3_;
				WStack_100.vec.z = (float)uStack_b8;
				WStack_100.seed = uStack_b8._4_4_;
				WStack_100.vec.x = (float)auStack_c0._0_4_;
				WStack_100.vec.y = (float)auStack_c0._4_4_;
				auStack_90._16_4_ = (int)uStack_b0;
				WStack_100.timeMs = (int)uStack_b0;
				WStack_100.actor = auStack_90._20_4_;
				Wardraft_Maps_MapBreakables.Apply(this,&WStack_100,true,method);
				recs =  func_0x02600adc(Wardraft_Maps_GlassBreakRecord___TypeInfo,1);
				if (recs == null) goto LAB_02820484;
				recs[0].timeMs = auStack_90._16_4_;
				recs[0].actor = auStack_90._20_4_;
				recs[0].impact = UStack_98;
				recs[0].id = (undefined4)uStack_a0;
				recs[0].cause = uStack_a0._4_1_;
				*(undefined3 *)&recs[0].field_0x5 = uStack_a0._5_3_;
				*(undefined8 *)&recs[0].vec.z = auStack_90._8_8_;
				recs[0].vec.x = (float)auStack_90._0_4_;
				recs[0].vec.y = (float)auStack_90._4_4_;
				Wardraft_Maps_MapBreakables.SendGlass(this,recs,method_02);
			}
		}
		return;
	}

	[CompilerGenerated]
	public int get_Predicted()
	{
		return this._Predicted_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Predicted(int value)
	{
		this._Predicted_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Confirmed()
	{
		return this._Confirmed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Confirmed(int value)
	{
		this._Confirmed_k__BackingField = value;
		return;
	}

	public static int GlassSeed(int paneId)
	{
		return paneId * 0x9e37 + 0xce70U & 0xfffe | 1;
	}

	public static int CameraSeed(int camId)
	{
		return camId * 0xcde7 + 0xa538U & 0xfffe | 1;
	}

	public void PredictGlass(BreakableGlass g, Vector3 worldPoint, Vector3 dir, BreakCause cause)
	{
		int iVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Maps_MapEvents_c *method_00;
		MethodInfo *method_01;
		Wardraft_Maps_GlassBreakRecord_o *rec;
		MethodInfo *method_02;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		Wardraft_Maps_GlassBreakRecord_o WStack_160;
		Wardraft_Maps_GlassBreakRecord_o WStack_130;
		undefined8 uStack_100;
		UnityEngine_Vector2_o UStack_f8;
		undefined1 auStack_f0 [8];
		ulong uStack_e8;
		ulong uStack_e0;
		ulong uStack_d0;
		UnityEngine_Vector2_o UStack_c8;
		undefined1 auStack_c0 [16];
		ulong uStack_b0;
		System_ValueTuple_GlassBreakRecord__float__o SStack_a0;

		fVar5 = dir.z;
		fVar4 = dir.x;
		rec = &WStack_160;
		SStack_a0.Item1.actor = 0;
		SStack_a0.Item2 = 0.0;
		SStack_a0.Item1.timeMs = 0;
		SStack_a0.Item1.impact.x = 0.0;
		SStack_a0.Item1.impact.y = 0.0;
		SStack_a0.Item1.id = 0;
		SStack_a0.Item1.cause = 0;
		SStack_a0.Item1._5_3_ = 0;
		SStack_a0.Item1.vec.z = 0.0;
		SStack_a0.Item1.seed = 0;
		SStack_a0.Item1.vec.x = 0.0;
		SStack_a0.Item1.vec.y = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(g,null);
		if (!bVar2) {
			if (g == null) {
		LAB_028207e0:
				ThrowNullReferenceException();
			}
			if ((g._Broken_k__BackingField == false) && (this._Ready_k__BackingField != false)) {
				if (this.heldGlass == null) goto LAB_028207e0;
				method_02 = Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_TryGetValue__;
				bVar2 = System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>.TryGetValue(this.heldGlass,g.id,&SStack_a0,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_TryGetValue__);
				if (bVar2) {
					if (this.heldGlass == null) goto LAB_028207e0;
					System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>.Remove(this.heldGlass,g.id,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_Remove__);
					WStack_130.seed = SStack_a0.Item1.seed;
					WStack_130.vec.z = SStack_a0.Item1.vec.z;
					WStack_130.actor = SStack_a0.Item1.actor;
					WStack_130.timeMs = SStack_a0.Item1.timeMs;
					rec = &WStack_130;
					WStack_130.impact = SStack_a0.Item1.impact;
					WStack_130.id = SStack_a0.Item1.id;
					WStack_130.cause = SStack_a0.Item1.cause;
					WStack_130._5_3_ = SStack_a0.Item1._5_3_;
					WStack_130.vec.x = SStack_a0.Item1.vec.x;
					WStack_130.vec.y = SStack_a0.Item1.vec.y;
				}
				else {
					uStack_e0 = 0;
					UStack_f8.x = 0.0;
					UStack_f8.y = 0.0;
					uStack_e8 = 0;
					auStack_f0._0_4_ = 0.0;
					auStack_f0._4_4_ = 0.0;
					uStack_100 = (ulong)CONCAT14(cause,g.id);
					UStack_f8 = Wardraft_Maps_BreakableGlass.ToPane(g,worldPoint,method_01);
					fVar6 = fVar5 * fVar5 + fVar4 * fVar4 + dir.y * dir.y;
					if (fVar6 <= 1e-06) {
						__this_00 = UnityEngine_Component.get_transform(g);
						if (__this_00 == null) goto LAB_028207e0;
						UVar7 = UnityEngine_Transform.get_forward(__this_00);
						fVar4 = -UVar7.x;
						fVar5 = -UVar7.z;
					}
					else {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar6 = SQRT(fVar6);
						if (fVar6 <= 1e-05) {
							fVar4 = (UnityEngine_Vector3.zeroVector).x;
							fVar5 = (UnityEngine_Vector3.zeroVector).z;
						}
						else {
							fVar4 = fVar4 / fVar6;
							fVar5 = fVar5 / fVar6;
						}
					}
					auStack_f0._0_4_ = fVar4;
					uStack_e8._0_4_ = fVar5;
					iVar1 = g.id;
					if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uStack_e8 = CONCAT44(iVar1 * 0x9e37 + 0xce70,(float)uStack_e8) & 0xfffeffffffff | 0x100000000;
					method_00 = Wardraft_Maps_MapEvents_TypeInfo;
					if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					uVar3 = Wardraft_Maps_MapEvents.get_NowMs(method_00);
					uStack_e0 = (ulong)uVar3;
					UStack_c8 = UStack_f8;
					uStack_d0 = uStack_100;
					auStack_c0._8_8_ = uStack_e8;
					auStack_c0._0_8_ = auStack_f0;
					uStack_b0 = uStack_e0;
					if (this.predictedGlass == null) goto LAB_028207e0;
					System_Collections_Generic_HashSet<int>.Add(this.predictedGlass,g.id, Method_System_Collections_Generic_HashSet<int>_Add__);
					this._Predicted_k__BackingField = this._Predicted_k__BackingField + 1;
					WStack_160.impact = UStack_c8;
					WStack_160.id = (undefined4)uStack_d0;
					WStack_160.cause = uStack_d0._4_1_;
					WStack_160._5_3_ = uStack_d0._5_3_;
					WStack_160.vec.z = (float)auStack_c0._8_4_;
					WStack_160.seed = auStack_c0._12_4_;
					WStack_160.vec.x = (float)auStack_c0._0_4_;
					WStack_160.vec.y = (float)auStack_c0._4_4_;
					WStack_160.timeMs = (undefined4)uStack_b0;
					WStack_160.actor = uStack_b0._4_4_;
				}
				Wardraft_Maps_MapBreakables.Apply(this,rec,true,method_02);
			}
		}
		return;
	}

	public void PredictCamera(CctvCamera c, Vector3 dir)
	{
		uint uVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		int iVar4;
		int iVar5;
		MethodInfo *method_00;
		Wardraft_Maps_CctvSettings_o *s;
		System_Random_o *__this_00;
		UnityEngine_ParticleSystem_o *__this_01;
		System_Object_array *pSVar6;
		Wardraft_Maps_MapEvents_c *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar7;
		ulong uVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		UnityEngine_Transform_o *__this_02;
		uint uVar10;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_GameObject_array *pUVar13;
		UnityEngine_Collider_array *pUVar14;
		ulong uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		double dVar19;
		double dVar20;
		double dVar21;
		float fVar24;
		float fVar25;
		float fVar26;
		undefined8 uVar27;
		float fVar28;
		float fVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		float fVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Quaternion_o UVar34;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_78;
		float fVar22;
		float fVar23;

		fVar24 = dir.z;
		fVar18 = dir.y;
		fVar17 = dir.x;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(c,null);
		if (bVar3) {
			return;
		}
		if (c == null) {
		LAB_02825638:
			ThrowNullReferenceException();
		}
		if (c._Broken_k__BackingField != false) {
			return;
		}
		if (this._Ready_k__BackingField == false) {
			return;
		}
		if (this.predictedCams == null) goto LAB_02825638;
		System_Collections_Generic_HashSet<int>.Add(this.predictedCams,c.id, Method_System_Collections_Generic_HashSet<int>_Add__);
		this._Predicted_k__BackingField = this._Predicted_k__BackingField + 1;
		method_01 = Wardraft_Maps_MapEvents_TypeInfo;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c();
		}
		iVar5 = Wardraft_Maps_MapEvents.get_NowMs(method_01);
		iVar4 = c.id;
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo);
		}
		uVar1 = iVar4 * 0xcde7 + 0xa538U & 0xfffe | 1;
		pMVar7 = 0x1;
		UStack_78.m_ParticleSystem = 0x0;
		Wardraft_Maps_CctvCamera.Init(c,pMVar7);
		if ((c._Broken_k__BackingField != false) && (c._BrokenAtMs_k__BackingField == iVar5)) {
			return;
		}
		c._BrokenAtMs_k__BackingField = iVar5;
		c._Seed_k__BackingField = uVar1;
		c._Broken_k__BackingField = true;
		(c._HitDir_k__BackingField).x = fVar17;
		(c._HitDir_k__BackingField).y = fVar18;
		(c._HitDir_k__BackingField).z = fVar24;
		s = Wardraft_Maps_CctvSettings.get_Active(method_00);
		c._Breaks_k__BackingField = c._Breaks_k__BackingField + 1;
		pUVar12 = c.pan;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
		if ((bVar3) && (fVar25 = c.panAmplitude, 0.0 < fVar25)) {
			fVar16 = 0.0;
			if ((0.0 < fVar25) && (fVar16 = 0.0, 0.1 < c.panPeriod)) {
				dVar19 = (double)FUN_05699bd0(((double)iVar5 / 1000.0) / (double)c.panPeriod + (double)c.panPhase,0x3ff0000000000000);
				fVar16 = (float)func_0x05699af0((float)dVar19 * 3.1415927 + (float)dVar19 * 3.1415927);
				fVar16 = fVar25 * fVar16;
			}
			pUVar12 = c.pan;
			fVar26 = (c.panBase).x;
			fVar29 = (c.panBase).y;
			fVar28 = (c.panBase).z;
			fVar32 = (c.panBase).w;
			c._PanYaw_k__BackingField = fVar16;
			auVar2._4_8_ = 0;
			auVar2._0_4_ = fVar16 * 0.017453292;
			UVar34 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
			fVar23 = UVar34.w;
			fVar22 = UVar34.z;
			fVar16 = UVar34.y;
			fVar25 = UVar34.x;
			if (pUVar12 == null) goto LAB_02821cf8;
			UVar34.w = ((fVar32 * fVar23 - fVar26 * fVar25) - fVar29 * fVar16) - fVar28 * fVar22;
			UVar34.z = (fVar26 * fVar16 + fVar32 * fVar22 + fVar28 * fVar23) - fVar29 * fVar25;
			UVar34.y = (fVar28 * fVar25 + fVar32 * fVar16 + fVar29 * fVar23) - fVar26 * fVar22;
			UVar34.x = (fVar29 * fVar22 + fVar32 * fVar25 + fVar26 * fVar23) - fVar28 * fVar16;
			UnityEngine_Transform.set_localRotation(pUVar12,UVar34);
		}
		pUVar13 = c.intact;
		if (pUVar13 == null) goto LAB_02821cf8;
		if (0 < (int)pUVar13.Length) {
			uVar15 = 0;
			uVar8 = pUVar13.Length & 0xffffffff;
			do {
				if (uVar8 <= uVar15) goto LAB_02821cf4;
				pUVar11 = pUVar13[uVar15];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
				if (bVar3) {
					if (pUVar11 == null) goto LAB_02821cf8;
					UnityEngine_GameObject.SetActive(pUVar11,false);
				}
				uVar10 = (uint)pUVar13.Length;
				uVar8 = (ulong)uVar10;
				uVar15 = uVar15 + 1;
			} while ((long)uVar15 < (long)(int)uVar10);
		}
		pUVar14 = c.intactCols;
		if (pUVar14 == null) goto LAB_02821cf8;
		if (0 < (int)pUVar14.Length) {
			uVar15 = 0;
			uVar8 = pUVar14.Length & 0xffffffff;
			do {
				if (uVar8 <= uVar15) goto LAB_02821cf4;
				pUVar11 = pUVar14[uVar15];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
				if (bVar3) {
					if (pUVar11 == null) goto LAB_02821cf8;
					UnityEngine_Collider.set_enabled(pUVar11,false);
				}
				uVar10 = (uint)pUVar14.Length;
				uVar8 = (ulong)uVar10;
				uVar15 = uVar15 + 1;
			} while ((long)uVar15 < (long)(int)uVar10);
		}
		pUVar11 = c.broken;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if (bVar3) {
			if (c.broken == null) goto LAB_02821cf8;
			UnityEngine_GameObject.SetActive(c.broken,true);
		}
		pUVar11 = c.led;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if (bVar3) {
			if (c.led == null) goto LAB_02821cf8;
			UnityEngine_Renderer.set_enabled(c.led,false);
		}
		pUVar11 = c.ledGlow;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if (bVar3) {
			if (c.ledGlow == null) goto LAB_02821cf8;
			UnityEngine_Renderer.set_enabled(c.ledGlow,false);
		}
		__this_00 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_00,uVar1);
		if (__this_00 == null) goto LAB_02821cf8;
		iVar4 = (*(__this_00.klass.vtable)._7_Next.methodPtr) (__this_00,3,(__this_00.klass.vtable)._7_Next.method);
		c._FrontFell_k__BackingField = iVar4 == 0;
		dVar19 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		fVar25 = -1.0;
		if (0.5 <= dVar19) {
			fVar25 = 1.0;
		}
		c.swingDir = fVar25;
		dVar19 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		c.swingTarget = (float)dVar19 * 18.0 + 96.0;
		dVar19 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		c.swingAmp = (float)dVar19 * 20.0 + 35.0;
		Wardraft_Maps_CctvCamera.ResetFront(c,method_02);
		pUVar11 = c.cable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
		pMVar7 = extraout_x1_00;
		if (bVar3) {
			if (c.cable == null) goto LAB_02821cf8;
			UnityEngine_GameObject.SetActive(c.cable,c._FrontFell_k__BackingField == false);
			pMVar7 = extraout_x1_01;
		}
		if (c._FrontFell_k__BackingField == false) {
		LAB_02821964:
			c.swingT = 0.0;
			c.swinging = true;
			Wardraft_Maps_CctvCamera.SetHinge(c,0.0,pMVar7);
		}
		else {
			pUVar12 = c.frontHalf;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
			pMVar7 = extraout_x1_02;
			if (!bVar3) goto LAB_02821964;
			fVar25 = fVar24 * fVar24 + fVar17 * fVar17 + fVar18 * fVar18;
			if (fVar25 <= 0.0001) {
				pUVar12 = UnityEngine_Component.get_transform(c);
				if (pUVar12 == null) goto LAB_02821cf8;
				UVar33 = UnityEngine_Transform.get_forward(pUVar12);
				fVar24 = -UVar33.z;
				uVar27 = CONCAT44(-UVar33.y,-UVar33.x);
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar25 = SQRT(fVar25);
				if (fVar25 <= 1e-05) {
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar27._0_4_ = (pUVar9.zeroVector).x;
					uVar27._4_4_ = (pUVar9.zeroVector).y;
					fVar24 = (pUVar9.zeroVector).z;
				}
				else {
					fVar24 = fVar24 / fVar25;
					uVar27 = CONCAT44(fVar18 / fVar25,fVar17 / fVar25);
				}
			}
			dVar19 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			fVar17 = (float)dVar19 * 0.8 + 0.6;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar30 = (pUVar9.upVector).x;
			uVar31 = (pUVar9.upVector).y;
			fVar25 = (pUVar9.upVector).z;
			dVar19 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			fVar18 = (float)dVar19 * 0.6 + 0.4;
			(c.fallV).x = (float)uVar27 * fVar17 + (float)uVar30 * fVar18;
			(c.fallV).y = (float)((ulong)uVar27 >> 0x20) * fVar17 + (float)uVar31 * fVar18;
			(c.fallV).z = fVar24 * fVar17 + fVar25 * fVar18;
			dVar19 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			dVar20 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			dVar21 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			uVar27 = NEON_fmov(0x41400000,4);
			(c.fallW).x = ((float)dVar19 + -0.5) * (float)uVar27;
			(c.fallW).y = ((float)dVar20 + -0.5) * (float)((ulong)uVar27 >> 0x20);
			(c.fallW).z = ((float)dVar21 + -0.5) * 12.0;
			__this_02 = c.frontHalf;
			c.fallT = 0.0;
			pUVar12 = UnityEngine_Component.get_transform(c);
			if (__this_02 == null) goto LAB_02821cf8;
			UnityEngine_Transform.SetParent(__this_02,pUVar12,true);
			if ((c.frontHalf == null) || (pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(c.frontHalf,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar6 == null)) goto LAB_02821cf8;
			uVar1 = (uint)pSVar6.Length;
			if (0 < (int)uVar1) {
				uVar10 = 0;
				do {
					if (uVar1 <= uVar10) {
		LAB_02821cf4:
						ThrowIndexOutOfRangeException();
					}
					if (pSVar6[(int)uVar10] == null) goto LAB_02821cf8;
					UnityEngine_Collider.set_enabled(pSVar6[(int)uVar10],false);
					uVar1 = (uint)pSVar6.Length;
					uVar10 = uVar10 + 1;
				} while ((int)uVar10 < (int)uVar1);
			}
			c.falling = true;
		}
		fVar17 = UnityEngine_Time.get_time();
		if (s != null) {
			fVar18 = UnityEngine_Random.Range((s.sparkInterval).x,(s.sparkInterval).y);
			c.nextSpark = fVar17 + fVar18;
			pUVar11 = c.smoke;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
			pMVar7 = extraout_x1_03;
			if (!bVar3) {
		LAB_02821a2c:
				UVar33 = Wardraft_Maps_CctvCamera.get_SparkAt(c,pMVar7);
				pMVar7 = 0x0;
				Wardraft_Audio_SfxPool.Play(s.breakSound,UVar33,1.0,5);
				c._SparkBursts_k__BackingField = c._SparkBursts_k__BackingField + 1;
				fVar17 = UnityEngine_Time.get_time();
				c.nextSpark = fVar17 + 0.25;
				Wardraft_Maps_CctvCamera.StartSizzle(c,s,UVar33,pMVar7);
				return;
			}
			if (c.smoke != null) {
				UStack_78 = UnityEngine_ParticleSystem.get_emission(c.smoke);
				UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_a0,s.smokeRate);
				UStack_c0.m_CurveMin = UStack_a0.m_CurveMin;
				UStack_c0.m_Mode = UStack_a0.m_Mode;
				UStack_c0.m_CurveMultiplier = UStack_a0.m_CurveMultiplier;
				UStack_c0.m_ConstantMin = UStack_a0.m_ConstantMin;
				UStack_c0.m_ConstantMax = UStack_a0.m_ConstantMax;
				UStack_c0.m_CurveMax = UStack_a0.m_CurveMax;
				UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_78,&UStack_c0);
				__this_01 = c.smoke;
				if (__this_01 != null) {
					if (0.0 < s.smokeRate) {
						UnityEngine_ParticleSystem.Play(__this_01);
						pMVar7 = extraout_x1_04;
					}
					else {
						UnityEngine_ParticleSystem.Stop(__this_01);
						pMVar7 = extraout_x1_05;
					}
					goto LAB_02821a2c;
				}
			}
		}
		LAB_02821cf8:
		ThrowNullReferenceException();
	}

	public int BreakGlassByBlast(Vector3 blast, int itemId)
	{
		uint uVar1;
		uint uVar2;
		UnityEngine_Vector3_o from;
		bool bVar3;
		int iVar4;
		uint uVar5;
		int iVar6;
		Wardraft_Maps_MapBreakables_c *method_00;
		System_Collections_Generic_List_GlassBreakRecord__o *__this_00;
		UnityEngine_Transform_o *pUVar7;
		Wardraft_Maps_MapEvents_c *method_01;
		Wardraft_Maps_GlassBreakRecord_array *recs;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar8;
		MethodInfo *method_03;
		MethodInfo *in_x3;
		ulong uVar9;
		long lVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		Wardraft_Maps_BreakableGlass_o *__this_01;
		Wardraft_Maps_BreakableGlass_array *pWVar12;
		ulong uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o to;
		UnityEngine_Vector2_o UVar24;
		Wardraft_Maps_GlassBreakRecord_o WStack_100;
		undefined2 uStack_d4;
		undefined1 uStack_d2;
		undefined2 uStack_d0;
		undefined1 uStack_ce;
		undefined2 uStack_cc;
		undefined1 uStack_ca;
		Wardraft_Maps_GlassBreakRecord_o WStack_c8;

		uStack_ce = 0;
		uStack_d0 = 0;
		uStack_d2 = 0;
		uStack_d4 = 0;
		method_00 = Wardraft_Maps_MapBreakables_TypeInfo;
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar14 = Wardraft_Maps_MapBreakables.BlastRadius(method_00);
		iVar4 = UnityEngine_Time.get_frameCount();
		this.holdLiveUntilFrame = iVar4 + 1;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<GlassBreakRecord>_TypeInfo);
		System_Collections_Generic_List<GlassBreakRecord>.ctor(__this_00, Method_System_Collections_Generic_List<GlassBreakRecord>__ctor__);
		pWVar12 = this.glass;
		if (pWVar12 != null) {
			if (0 < (int)pWVar12.Length) {
				pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar18 = (pUVar11.upVector).y;
				fVar16 = (pUVar11.upVector).z;
				fVar20 = (pUVar11.upVector).x;
				uVar13 = 0;
				uVar9 = pWVar12.Length & 0xffffffff;
				do {
					__this_01 = pWVar12[uVar13];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method = 0x0;
					bVar3 = UnityEngine_Object.op_Equality(__this_01,null);
					if (!bVar3) {
						if (__this_01 == null) goto LAB_0282d5b4;
						if (__this_01._Broken_k__BackingField == false) {
							UVar23 = Wardraft_Maps_BreakableGlass.ClosestPoint(__this_01,blast,0.05,method_02);
							pMVar8 = extraout_x1;
							if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar8 = extraout_x1_00;
							}
							to = Wardraft_Maps_MapBreakables.WindowMouth(__this_01,blast,pMVar8);
							fVar15 = to.x - blast.x;
							fVar17 = to.y - blast.y;
							fVar19 = to.z - blast.z;
							if (fVar19 * fVar19 + fVar15 * fVar15 + fVar17 * fVar17 <= fVar14 * fVar14) {
								pUVar7 = UnityEngine_Component.get_transform(__this_01);
								pMVar8 = extraout_x1_01;
								if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo);
									pMVar8 = extraout_x1_02;
								}
								from.y = blast.y + fVar18 * 0.15;
								from.x = blast.x + fVar20 * 0.15;
								from.z = blast.z + fVar16 * 0.15;
								bVar3 = Wardraft_Maps_MapBreakables.Sees(from,to,pUVar7,pMVar8);
								if (bVar3) {
									uStack_d2 = 0;
									uStack_d4 = 0;
									iVar4 = __this_01.id;
									UVar24 = Wardraft_Maps_BreakableGlass.ToPane(__this_01,UVar23,method_03);
									pUVar7 = UnityEngine_Component.get_transform(this);
									if (pUVar7 == null) goto LAB_0282d5b4;
									UVar23 = UnityEngine_Transform.InverseTransformPoint(pUVar7,blast);
									fVar19 = UVar23.z;
									fVar17 = UVar23.y;
									fVar15 = UVar23.x;
									iVar6 = __this_01.id;
									method_01 = Wardraft_Maps_MapEvents_TypeInfo;
									if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
										method_01 = func_0x02600b6c();
									}
									uVar1 = itemId * 0x1eef + 0x11 + iVar6 * 0x9919 & 0xffff;
									uVar5 = Wardraft_Maps_MapEvents.get_NowMs(method_01);
									iVar6 = Wardraft_Maps_MapEvents.get_LocalActor((ulong)uVar5);
									WStack_100.cause = 3;
									*(undefined2 *)((ulong)&WStack_100 | 5) = uStack_d4;
									*(undefined1 *)((undefined2 *)((ulong)&WStack_100 | 5) + 1) = uStack_d2;
									method = 0x1;
									uStack_d0 = uStack_d4;
									uStack_ce = uStack_d2;
									fVar21 = UVar24.x;
									fVar22 = UVar24.y;
									WStack_100.id = iVar4;
									WStack_100.impact.x = fVar21;
									WStack_100.impact.y = fVar22;
									WStack_100.vec.x = fVar15;
									WStack_100.vec.y = fVar17;
									WStack_100.vec.z = fVar19;
									WStack_100.seed = uVar1;
									WStack_100.timeMs = uVar5;
									WStack_100.actor = iVar6;
									Wardraft_Maps_MapBreakables.Apply(this,&WStack_100,true,in_x3);
									pMVar8 = Method_System_Collections_Generic_List<GlassBreakRecord>_Add__;
									if (__this_00 == null) goto LAB_0282d5b4;
									uStack_cc = uStack_d0;
									uStack_ca = uStack_ce;
									lVar10 = *(long *)(__this_00 + 0x10);
									*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
									if (lVar10 == 0) goto LAB_0282d5b4;
									uVar2 = *(uint *)(__this_00 + 0x18);
									if (uVar2 < *(uint *)(lVar10 + 0x18)) {
										lVar10 = lVar10 + (long)(int)uVar2 * 0x28;
										*(uint *)(__this_00 + 0x18) = uVar2 + 1;
										*(int *)(lVar10 + 0x20) = iVar4;
										*(undefined1 *)(lVar10 + 0x24) = 3;
										*(float *)(lVar10 + 0x28) = fVar21;
										*(float *)(lVar10 + 0x2c) = fVar22;
										*(float *)(lVar10 + 0x30) = fVar15;
										*(float *)(lVar10 + 0x34) = fVar17;
										*(float *)(lVar10 + 0x38) = fVar19;
										*(uint *)(lVar10 + 0x3c) = uVar1;
										*(uint *)(lVar10 + 0x40) = uVar5;
										*(undefined1 *)(lVar10 + 0x27) = uStack_ce;
										*(undefined2 *)(lVar10 + 0x25) = uStack_d0;
										*(int *)(lVar10 + 0x44) = iVar6;
									}
									else {
										method = *(MethodInfo **)(*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70);
										WStack_c8.cause = 3;
										*(undefined1 *)((undefined2 *)((ulong)&WStack_c8 | 5) + 1) = uStack_ce;
										*(undefined2 *)((ulong)&WStack_c8 | 5) = uStack_d0;
										WStack_c8.id = iVar4;
										WStack_c8.impact.x = fVar21;
										WStack_c8.impact.y = fVar22;
										WStack_c8.vec.x = fVar15;
										WStack_c8.vec.y = fVar17;
										WStack_c8.vec.z = fVar19;
										WStack_c8.seed = uVar1;
										WStack_c8.timeMs = uVar5;
										WStack_c8.actor = iVar6;
										System_Collections_Generic_List<GlassBreakRecord>.AddWithResize(__this_00,&WStack_c8,method);
									}
								}
							}
						}
					}
					uVar1 = (uint)pWVar12.Length;
					uVar9 = (ulong)uVar1;
					uVar13 = uVar13 + 1;
				} while ((long)uVar13 < (long)(int)uVar1);
			}
			if (__this_00 != null) {
				iVar4 = *(int *)(__this_00 + 0x18);
				if (0 < iVar4) {
					recs = System_Collections_Generic_List<GlassBreakRecord>.ToArray(__this_00,  Method_System_Collections_Generic_List<GlassBreakRecord>_ToArray__);
					Wardraft_Maps_MapBreakables.SendGlass(this,recs,method);
					iVar4 = *(int *)(__this_00 + 0x18);
				}
				return iVar4;
			}
		}
		LAB_0282d5b4:
		ThrowNullReferenceException();
	}

	public static Vector3 WindowMouth(BreakableGlass g, Vector3 blast)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *method_00;
		Wardraft_Maps_MapOpening_o *x;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;

		if ((g != null) && (pUVar2 = UnityEngine_Component.get_transform(g), pUVar2 != null)) {
			UVar5 = UnityEngine_Transform.get_forward(pUVar2);
			pUVar2 = UnityEngine_Component.get_transform(g);
			if (pUVar2 != null) {
				UVar6 = UnityEngine_Transform.get_position(pUVar2);
				x = g.opening;
				fVar3 = -1.0;
				if (0.0 <= UVar5.z * (blast.z - UVar6.z) + UVar5.x * (blast.x - UVar6.x) + UVar5.y * (blast.y - UVar6.y)) {
					fVar3 = 1.0;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (g.opening == null) goto LAB_0282d7b4;
					fVar4 = g.opening.wallThickness * 0.5 + 0.14;
				}
				else {
					fVar4 = 0.29000002;
				}
				UVar6 = Wardraft_Maps_BreakableGlass.ClosestPoint(g,blast,0.05,method_00);
				UVar7.x = UVar5.x * fVar3 * fVar4 + UVar6.x;
				UVar7.y = UVar5.y * fVar3 * fVar4 + UVar6.y;
				UVar7.z = UVar5.z * fVar3 * fVar4 + UVar6.z;
				return UVar7;
			}
		}
		LAB_0282d7b4:
		ThrowNullReferenceException();
	}

	public static float BlastRadius()
	{
		bool bVar1;
		Wardraft_Maps_GlassSettings_o *pWVar2;
		Wardraft_Weapons_ExplosiveSettings_o *x;
		float fVar3;

		pWVar2 = Wardraft_Maps_GlassSettings.Get(method);
		if (pWVar2 != null) {
			fVar3 = pWVar2.blastRadius;
			if (fVar3 <= 0.0) {
				x = Wardraft_Weapons_ExplosiveSettings.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				fVar3 = 9.0;
				if (bVar1) {
					if (x == null) goto LAB_0282d640;
					fVar3 = x.damageRadius;
				}
			}
			return fVar3;
		}
		LAB_0282d640:
		ThrowNullReferenceException();
	}

	private static bool Sees(Vector3 from, Vector3 to, Transform target)
	{
		float maxDistance;
		bool bVar1;
		uint uVar2;
		UnityEngine_Collider_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		UnityEngine_RaycastHit_array *pUVar3;
		ulong uVar4;
		long lVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o direction;

		fVar8 = to.x - from.x;
		fVar6 = to.y - from.y;
		fVar7 = to.z - from.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar9 = SQRT(fVar7 * fVar7 + fVar8 * fVar8 + fVar6 * fVar6);
		if (0.05 <= fVar9) {
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar3 = Wardraft_Maps_MapBreakables.losHits;
			maxDistance = fVar9 + -0.03;
			if (fVar9 + -0.03 <= 0.0) {
				maxDistance = 0.0;
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			direction.y = fVar6 / fVar9;
			direction.x = fVar8 / fVar9;
			direction.z = fVar7 / fVar9;
			uVar2 = UnityEngine_Physics.RaycastNonAlloc(from,direction,pUVar3,maxDistance,1,1);
			if ((int)uVar2 < 1) {
				return true;
			}
			uVar4 = 0;
			lVar5 = 0x20;
			do {
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar3 = Wardraft_Maps_MapBreakables.losHits;
				if (pUVar3 == null) {
		LAB_0282da6c:
					ThrowNullReferenceException();
				}
				this = UnityEngine_RaycastHit.get_collider(((long)pUVar3.m_Items + lVar5 + -0x20));
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(target,null);
				if (bVar1) {
					if ((this == null) || (__this_00 = UnityEngine_Component.get_transform(this), __this_00 == null)) goto LAB_0282da6c;
					bVar1 = UnityEngine_Transform.IsChildOf(__this_00,target);
					if (!bVar1) goto LAB_0282d9ec;
				}
				else {
					if (this == null) goto LAB_0282da6c;
		LAB_0282d9ec:
					x =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<BreakableGlass>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (!bVar1) {
						return false;
					}
				}
				uVar4 = uVar4 + 1;
				lVar5 = lVar5 + 0x2c;
			} while (uVar2 != uVar4);
		}
		return true;
	}

	public void BreakCameraLocal(CctvCamera c, Vector3 dir, BreakCause cause)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		int atMs;
		Wardraft_Maps_MapEvents_c *pWVar4;
		VirtualInvokeData *pVVar5;
		System_Byte_array *pSVar6;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		Wardraft_Maps_IMapEventTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Maps_IMapEventTransport_o *pWVar10;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(c,null);
		if (!bVar3) {
			if (c._Broken_k__BackingField == false) {
				pWVar4 = Wardraft_Maps_MapEvents_TypeInfo;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					pWVar4 = func_0x02600b6c();
				}
				atMs = Wardraft_Maps_MapEvents.get_NowMs(pWVar4);
				iVar1 = c.id;
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo);
				}
				Wardraft_Maps_CctvCamera.SetBroken(c,true,atMs,iVar1 * 0xcde7 + 0xa538U & 0xfffe | 1,dir,true,in_x5);
				method_00 = 0x0;
				pWVar4 = Wardraft_Maps_MapEvents_TypeInfo;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					pWVar4 = func_0x02600b6c();
				}
				bVar3 = Wardraft_Maps_MapEvents.get_Online(pWVar4);
				if (!bVar3) {
					return;
				}
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Clear(this.writer);
					Wardraft_Maps_MapBreakables.WriteCamera(this,c,cause,dir,method_00);
					if (this.writer != null) {
						pSVar6 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
						}
						pWVar4 = Wardraft_Maps_MapEvents_TypeInfo;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							pWVar4 = func_0x02600b6c();
						}
						bVar3 = Wardraft_Maps_MapEvents.get_Online(pWVar4);
						if (!bVar3) {
							return;
						}
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Maps_MapEvents._Sent_k__BackingField;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Maps_MapEvents.Transport;
						Wardraft_Maps_MapEvents._Sent_k__BackingField = iVar1 + 1;
						pWVar7 = pWVar10.klass;
						uVar2._0_1_ = (pWVar7._2).rank;
						uVar2._1_1_ = (pWVar7._2).minimumAlignment;
						uVar8 = (ulong)uVar2;
						if (uVar8 != 0) {
							piVar9 = &((pWVar7._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
									pVVar5 = pWVar7.vtable + (*piVar9 + 4);
									goto LAB_0282c8b8;
								}
								uVar8 = uVar8 - 1;
								piVar9 = piVar9 + 4;
							} while (uVar8 != 0);
						}
						pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Maps_IMapEventTransport_TypeInfo,4);
		LAB_0282c8b8:
						(*pVVar5.methodPtr)(pWVar10,0xac,pSVar6,0,pVVar5.method);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void RepairCamera(CctvCamera c)
	{
		int iVar1;
		ushort uVar2;
		UnityEngine_Vector3_o dir;
		bool bVar3;
		VirtualInvokeData *pVVar4;
		Wardraft_Maps_MapEvents_c *pWVar5;
		System_Byte_array *pSVar6;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		Wardraft_Maps_IMapEventTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Maps_IMapEventTransport_o *pWVar10;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(c,null);
		if (!bVar3) {
			if (c._Broken_k__BackingField != false) {
				Wardraft_Maps_CctvCamera.SetBroken(c,false,0,0,UnityEngine_Vector3.zeroVector,true,in_x5);
				method_00 = 0x0;
				dir = UnityEngine_Vector3.zeroVector;
				pWVar5 = Wardraft_Maps_MapEvents_TypeInfo;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				bVar3 = Wardraft_Maps_MapEvents.get_Online(pWVar5);
				if (!bVar3) {
					return;
				}
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Clear(this.writer);
					Wardraft_Maps_MapBreakables.WriteCamera(this,c,4,dir,method_00);
					if (this.writer != null) {
						pSVar6 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
						}
						pWVar5 = Wardraft_Maps_MapEvents_TypeInfo;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							pWVar5 = func_0x02600b6c();
						}
						bVar3 = Wardraft_Maps_MapEvents.get_Online(pWVar5);
						if (!bVar3) {
							return;
						}
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Maps_MapEvents._Sent_k__BackingField;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Maps_MapEvents.Transport;
						Wardraft_Maps_MapEvents._Sent_k__BackingField = iVar1 + 1;
						pWVar7 = pWVar10.klass;
						uVar2._0_1_ = (pWVar7._2).rank;
						uVar2._1_1_ = (pWVar7._2).minimumAlignment;
						uVar8 = (ulong)uVar2;
						if (uVar8 != 0) {
							piVar9 = &((pWVar7._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
									pVVar4 = pWVar7.vtable + (*piVar9 + 4);
									goto LAB_0282c8b8;
								}
								uVar8 = uVar8 - 1;
								piVar9 = piVar9 + 4;
							} while (uVar8 != 0);
						}
						pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Maps_IMapEventTransport_TypeInfo,4);
		LAB_0282c8b8:
						(*pVVar4.methodPtr)(pWVar10,0xac,pSVar6,0,pVVar4.method);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void ResetAll()
	{
		int length;
		uint uVar1;
		bool bVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		ulong uVar3;
		System_Collections_Generic_List_GlassShards__o *pSVar4;
		Wardraft_Maps_BreakableGlass_o *__this_00;
		Wardraft_Maps_CctvCamera_o *__this_01;
		Wardraft_Maps_GlassShards_o **ppWVar5;
		Wardraft_Maps_CctvCamera_array *pWVar6;
		Wardraft_Maps_BreakableGlass_array *pWVar7;
		ulong uVar8;

		pWVar7 = this.glass;
		if (pWVar7 != null) {
			if (0 < (int)pWVar7.Length) {
				uVar8 = 0;
				uVar3 = pWVar7.Length & 0xffffffff;
				do {
					if (uVar3 <= uVar8) goto LAB_0282defc;
					__this_00 = pWVar7[uVar8];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_01 = 0x0;
					bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar2) {
						if (__this_00 == null) goto LAB_0282df00;
						ppWVar5 = &__this_00.shards;
						if (*ppWVar5 != null) {
							if (this.falling == null) goto LAB_0282df00;
							method_01 = Method_System_Collections_Generic_List<GlassShards>_Remove__;
							System_Collections_Generic_List<object>.Remove(this.falling, *ppWVar5,  Method_System_Collections_Generic_List<GlassShards>_Remove__);
							if (*ppWVar5 == null) goto LAB_0282df00;
							Wardraft_Maps_GlassShards.Destroy(*ppWVar5,method_00);
							*ppWVar5 = 0x0;
							func_0x026009b8(ppWVar5,0);
						}
						Wardraft_Maps_BreakableGlass.SetBroken(__this_00,false,method_01);
					}
					uVar1 = (uint)pWVar7.Length;
					uVar3 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			if (this.broken != null) {
				System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.Clear(this.broken,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_Clear__);
				if (this.settleQueue != null) {
					System_Collections_Generic_Queue<GlassBreakRecord>.Clear(this.settleQueue,  Method_System_Collections_Generic_Queue<GlassBreakRecord>_Clear__);
					if (this.liveQueue != null) {
						System_Collections_Generic_Queue<GlassBreakRecord>.Clear(this.liveQueue,  Method_System_Collections_Generic_Queue<GlassBreakRecord>_Clear__);
						pSVar4 = this.tinklePending;
						if (pSVar4 != null) {
							length = pSVar4._size;
							pSVar4._size = 0;
							pSVar4._version = pSVar4._version + 1;
							if (0 < length) {
								System_Array.Clear(pSVar4._items,0,length);
							}
							pWVar6 = this.cameras;
							if (pWVar6 != null) {
								if (0 < (int)pWVar6.Length) {
									uVar8 = 0;
									uVar3 = pWVar6.Length & 0xffffffff;
									do {
										if (uVar3 <= uVar8) {
		LAB_0282defc:
											ThrowIndexOutOfRangeException();
										}
										__this_01 = pWVar6[uVar8];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
										if (bVar2) {
											if (__this_01 == null) goto LAB_0282df00;
											if (__this_01._Broken_k__BackingField != false) {
												Wardraft_Maps_CctvCamera.SetBroken(__this_01,false,0,0, UnityEngine_Vector3.zeroVector,false,in_x5);
											}
										}
										uVar1 = (uint)pWVar6.Length;
										uVar3 = (ulong)uVar1;
										uVar8 = uVar8 + 1;
									} while ((long)uVar8 < (long)(int)uVar1);
								}
								return;
							}
						}
					}
				}
			}
		}
		LAB_0282df00:
		ThrowNullReferenceException();
	}

	public void TestSetCamera(CctvCamera c, bool isBroken, int atMs, int seed, Vector3 dir, bool live)
	{
		uint uVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		int iVar4;
		MethodInfo *method_00;
		Wardraft_Maps_CctvSettings_o *s;
		System_Random_o *__this_00;
		UnityEngine_ParticleSystem_o *__this_01;
		System_Object_array *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *pMVar6;
		ulong uVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Transform_o *__this_02;
		uint uVar9;
		UnityEngine_Object_o *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_GameObject_array *pUVar12;
		UnityEngine_Collider_array *pUVar13;
		ulong uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		double dVar18;
		double dVar19;
		double dVar20;
		float fVar23;
		float fVar24;
		float fVar25;
		undefined8 uVar26;
		float fVar27;
		float fVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Quaternion_o UVar33;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_78;
		float fVar21;
		float fVar22;

		fVar23 = dir.z;
		fVar17 = dir.y;
		fVar16 = dir.x;
		pMVar6 = (ulong)isBroken;
		UStack_78.m_ParticleSystem = 0x0;
		Wardraft_Maps_CctvCamera.Init(c,pMVar6);
		if ((c._Broken_k__BackingField != false) == isBroken) {
			if (!isBroken) {
				return;
			}
			if (c._BrokenAtMs_k__BackingField == atMs) {
				return;
			}
		}
		c._BrokenAtMs_k__BackingField = atMs;
		c._Seed_k__BackingField = seed;
		c._Broken_k__BackingField = isBroken;
		(c._HitDir_k__BackingField).x = fVar16;
		(c._HitDir_k__BackingField).y = fVar17;
		(c._HitDir_k__BackingField).z = fVar23;
		s = Wardraft_Maps_CctvSettings.get_Active(method_00);
		if (!isBroken) {
			c.swinging = false;
			c.falling = false;
			c._Repairs_k__BackingField = c._Repairs_k__BackingField + 1;
			Wardraft_Maps_CctvCamera.ResetFront(c,method_01);
			pUVar10 = c.broken;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
			if (bVar3) {
				if (c.broken == null) goto LAB_02821cf8;
				UnityEngine_GameObject.SetActive(c.broken,false);
			}
			pUVar12 = c.intact;
			if (pUVar12 != null) {
				if (0 < (int)pUVar12.Length) {
					uVar14 = 0;
					uVar7 = pUVar12.Length & 0xffffffff;
					do {
						if (uVar7 <= uVar14) goto LAB_02821cf4;
						pUVar10 = pUVar12[uVar14];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar3) {
							if (pUVar10 == null) goto LAB_02821cf8;
							UnityEngine_GameObject.SetActive(pUVar10,true);
						}
						uVar1 = (uint)pUVar12.Length;
						uVar7 = (ulong)uVar1;
						uVar14 = uVar14 + 1;
					} while ((long)uVar14 < (long)(int)uVar1);
				}
				pUVar13 = c.intactCols;
				if (pUVar13 != null) {
					if (0 < (int)pUVar13.Length) {
						uVar14 = 0;
						uVar7 = pUVar13.Length & 0xffffffff;
						do {
							if (uVar7 <= uVar14) goto LAB_02821cf4;
							pUVar10 = pUVar13[uVar14];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
							if (bVar3) {
								if (pUVar10 == null) goto LAB_02821cf8;
								UnityEngine_Collider.set_enabled(pUVar10,true);
							}
							uVar1 = (uint)pUVar13.Length;
							uVar7 = (ulong)uVar1;
							uVar14 = uVar14 + 1;
						} while ((long)uVar14 < (long)(int)uVar1);
					}
					pUVar10 = c.smoke;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if (bVar3) {
						if (c.smoke == null) goto LAB_02821cf8;
						UnityEngine_ParticleSystem.Stop(c.smoke,true,1);
					}
					pUVar10 = c.sizzle;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if (bVar3) {
						if (c.sizzle == null) goto LAB_02821cf8;
						UnityEngine_AudioSource.Stop(c.sizzle);
					}
					c.sizzleUntil = 0.0;
					return;
				}
			}
			goto LAB_02821cf8;
		}
		c._Breaks_k__BackingField = c._Breaks_k__BackingField + 1;
		pUVar11 = c.pan;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
		if ((bVar3) && (fVar24 = c.panAmplitude, 0.0 < fVar24)) {
			fVar15 = 0.0;
			if ((0.0 < fVar24) && (fVar15 = 0.0, 0.1 < c.panPeriod)) {
				dVar18 = (double)FUN_05699bd0(((double)atMs / 1000.0) / (double)c.panPeriod + (double)c.panPhase,0x3ff0000000000000);
				fVar15 = (float)func_0x05699af0((float)dVar18 * 3.1415927 + (float)dVar18 * 3.1415927);
				fVar15 = fVar24 * fVar15;
			}
			pUVar11 = c.pan;
			fVar25 = (c.panBase).x;
			fVar28 = (c.panBase).y;
			fVar27 = (c.panBase).z;
			fVar31 = (c.panBase).w;
			c._PanYaw_k__BackingField = fVar15;
			auVar2._4_8_ = 0;
			auVar2._0_4_ = fVar15 * 0.017453292;
			UVar33 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
			fVar22 = UVar33.w;
			fVar21 = UVar33.z;
			fVar15 = UVar33.y;
			fVar24 = UVar33.x;
			if (pUVar11 == null) goto LAB_02821cf8;
			UVar33.w = ((fVar31 * fVar22 - fVar25 * fVar24) - fVar28 * fVar15) - fVar27 * fVar21;
			UVar33.z = (fVar25 * fVar15 + fVar31 * fVar21 + fVar27 * fVar22) - fVar28 * fVar24;
			UVar33.y = (fVar27 * fVar24 + fVar31 * fVar15 + fVar28 * fVar22) - fVar25 * fVar21;
			UVar33.x = (fVar28 * fVar21 + fVar31 * fVar24 + fVar25 * fVar22) - fVar27 * fVar15;
			UnityEngine_Transform.set_localRotation(pUVar11,UVar33);
		}
		pUVar12 = c.intact;
		if (pUVar12 == null) goto LAB_02821cf8;
		if (0 < (int)pUVar12.Length) {
			uVar14 = 0;
			uVar7 = pUVar12.Length & 0xffffffff;
			do {
				if (uVar7 <= uVar14) goto LAB_02821cf4;
				pUVar10 = pUVar12[uVar14];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
				if (bVar3) {
					if (pUVar10 == null) goto LAB_02821cf8;
					UnityEngine_GameObject.SetActive(pUVar10,false);
				}
				uVar1 = (uint)pUVar12.Length;
				uVar7 = (ulong)uVar1;
				uVar14 = uVar14 + 1;
			} while ((long)uVar14 < (long)(int)uVar1);
		}
		pUVar13 = c.intactCols;
		if (pUVar13 == null) goto LAB_02821cf8;
		if (0 < (int)pUVar13.Length) {
			uVar14 = 0;
			uVar7 = pUVar13.Length & 0xffffffff;
			do {
				if (uVar7 <= uVar14) goto LAB_02821cf4;
				pUVar10 = pUVar13[uVar14];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
				if (bVar3) {
					if (pUVar10 == null) goto LAB_02821cf8;
					UnityEngine_Collider.set_enabled(pUVar10,false);
				}
				uVar1 = (uint)pUVar13.Length;
				uVar7 = (ulong)uVar1;
				uVar14 = uVar14 + 1;
			} while ((long)uVar14 < (long)(int)uVar1);
		}
		pUVar10 = c.broken;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar3) {
			if (c.broken == null) goto LAB_02821cf8;
			UnityEngine_GameObject.SetActive(c.broken,true);
		}
		pUVar10 = c.led;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar3) {
			if (c.led == null) goto LAB_02821cf8;
			UnityEngine_Renderer.set_enabled(c.led,false);
		}
		pUVar10 = c.ledGlow;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar3) {
			if (c.ledGlow == null) goto LAB_02821cf8;
			UnityEngine_Renderer.set_enabled(c.ledGlow,false);
		}
		__this_00 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_00,seed);
		if (__this_00 == null) goto LAB_02821cf8;
		iVar4 = (*(__this_00.klass.vtable)._7_Next.methodPtr) (__this_00,3,(__this_00.klass.vtable)._7_Next.method);
		c._FrontFell_k__BackingField = iVar4 == 0;
		dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		fVar24 = -1.0;
		if (0.5 <= dVar18) {
			fVar24 = 1.0;
		}
		c.swingDir = fVar24;
		dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		c.swingTarget = (float)dVar18 * 18.0 + 96.0;
		dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		c.swingAmp = (float)dVar18 * 20.0 + 35.0;
		Wardraft_Maps_CctvCamera.ResetFront(c,method_02);
		pUVar10 = c.cable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		pMVar6 = extraout_x1_00;
		if (bVar3) {
			if (c.cable == null) goto LAB_02821cf8;
			UnityEngine_GameObject.SetActive(c.cable,c._FrontFell_k__BackingField == false);
			pMVar6 = extraout_x1_01;
		}
		if (c._FrontFell_k__BackingField == false) {
		LAB_02821964:
			fVar16 = 0.0;
			c.swingT = 0.0;
			c.swinging = live;
			if (!live) {
				fVar16 = c.swingTarget;
			}
			Wardraft_Maps_CctvCamera.SetHinge(c,fVar16,pMVar6);
		}
		else {
			pUVar11 = c.frontHalf;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
			pMVar6 = extraout_x1_02;
			if (!bVar3) goto LAB_02821964;
			fVar24 = fVar23 * fVar23 + fVar16 * fVar16 + fVar17 * fVar17;
			if (fVar24 <= 0.0001) {
				pUVar11 = UnityEngine_Component.get_transform(c);
				if (pUVar11 == null) goto LAB_02821cf8;
				UVar32 = UnityEngine_Transform.get_forward(pUVar11);
				fVar23 = -UVar32.z;
				uVar26 = CONCAT44(-UVar32.y,-UVar32.x);
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar24 = SQRT(fVar24);
				if (fVar24 <= 1e-05) {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar26._0_4_ = (pUVar8.zeroVector).x;
					uVar26._4_4_ = (pUVar8.zeroVector).y;
					fVar23 = (pUVar8.zeroVector).z;
				}
				else {
					fVar23 = fVar23 / fVar24;
					uVar26 = CONCAT44(fVar17 / fVar24,fVar16 / fVar24);
				}
			}
			dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			fVar16 = (float)dVar18 * 0.8 + 0.6;
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar29 = (pUVar8.upVector).x;
			uVar30 = (pUVar8.upVector).y;
			fVar24 = (pUVar8.upVector).z;
			dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			fVar17 = (float)dVar18 * 0.6 + 0.4;
			(c.fallV).x = (float)uVar26 * fVar16 + (float)uVar29 * fVar17;
			(c.fallV).y = (float)((ulong)uVar26 >> 0x20) * fVar16 + (float)uVar30 * fVar17;
			(c.fallV).z = fVar23 * fVar16 + fVar24 * fVar17;
			dVar18 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			dVar19 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			dVar20 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			uVar26 = NEON_fmov(0x41400000,4);
			(c.fallW).x = ((float)dVar18 + -0.5) * (float)uVar26;
			(c.fallW).y = ((float)dVar19 + -0.5) * (float)((ulong)uVar26 >> 0x20);
			(c.fallW).z = ((float)dVar20 + -0.5) * 12.0;
			__this_02 = c.frontHalf;
			c.fallT = 0.0;
			pUVar11 = UnityEngine_Component.get_transform(c);
			if (__this_02 == null) goto LAB_02821cf8;
			UnityEngine_Transform.SetParent(__this_02,pUVar11,true);
			if ((c.frontHalf == null) || (pSVar5 = UnityEngine_Component.GetComponentsInChildren<object>(c.frontHalf,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar5 == null)) goto LAB_02821cf8;
			uVar1 = (uint)pSVar5.Length;
			pMVar6 = extraout_x1_06;
			if (0 < (int)uVar1) {
				uVar9 = 0;
				do {
					if (uVar1 <= uVar9) {
		LAB_02821cf4:
						ThrowIndexOutOfRangeException();
					}
					if (pSVar5[(int)uVar9] == null) goto LAB_02821cf8;
					UnityEngine_Collider.set_enabled(pSVar5[(int)uVar9],false);
					uVar1 = (uint)pSVar5.Length;
					uVar9 = uVar9 + 1;
					pMVar6 = extraout_x1_07;
				} while ((int)uVar9 < (int)uVar1);
			}
			c.falling = true;
			if (!live) {
				iVar4 = 300;
				do {
					Wardraft_Maps_CctvCamera.StepFall(c,0.022222223,pMVar6);
					iVar4 = iVar4 + -1;
					if (iVar4 == 0) break;
					pMVar6 = extraout_x1_08;
				} while (c.falling != false);
			}
		}
		fVar16 = UnityEngine_Time.get_time();
		if (s != null) {
			fVar17 = UnityEngine_Random.Range((s.sparkInterval).x,(s.sparkInterval).y);
			c.nextSpark = fVar16 + fVar17;
			pUVar10 = c.smoke;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
			pMVar6 = extraout_x1_03;
			if (!bVar3) {
		joined_r0x02821a28:
				if (live) {
					UVar32 = Wardraft_Maps_CctvCamera.get_SparkAt(c,pMVar6);
					pMVar6 = 0x0;
					Wardraft_Audio_SfxPool.Play(s.breakSound,UVar32,1.0,5);
					c._SparkBursts_k__BackingField = c._SparkBursts_k__BackingField + 1;
					fVar16 = UnityEngine_Time.get_time();
					c.nextSpark = fVar16 + 0.25;
					Wardraft_Maps_CctvCamera.StartSizzle(c,s,UVar32,pMVar6);
				}
				return;
			}
			if (c.smoke != null) {
				UStack_78 = UnityEngine_ParticleSystem.get_emission(c.smoke);
				UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_a0,s.smokeRate);
				UStack_c0.m_CurveMin = UStack_a0.m_CurveMin;
				UStack_c0.m_Mode = UStack_a0.m_Mode;
				UStack_c0.m_CurveMultiplier = UStack_a0.m_CurveMultiplier;
				UStack_c0.m_ConstantMin = UStack_a0.m_ConstantMin;
				UStack_c0.m_ConstantMax = UStack_a0.m_ConstantMax;
				UStack_c0.m_CurveMax = UStack_a0.m_CurveMax;
				UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_78,&UStack_c0);
				__this_01 = c.smoke;
				if (__this_01 != null) {
					if (0.0 < s.smokeRate) {
						UnityEngine_ParticleSystem.Play(__this_01);
						pMVar6 = extraout_x1_04;
					}
					else {
						UnityEngine_ParticleSystem.Stop(__this_01);
						pMVar6 = extraout_x1_05;
					}
					goto joined_r0x02821a28;
				}
			}
		}
		LAB_02821cf8:
		ThrowNullReferenceException();
	}

	private void Apply(GlassBreakRecord rec, bool live)
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		int iVar4;
		bool bVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Maps_GlassBreakRecord_o *value;
		MethodInfo *in_x4;
		System_Action_BreakableGlass__o *pSVar6;
		Wardraft_Maps_BreakableGlass_array *pWVar7;
		Wardraft_Maps_BreakableGlass_o *pWVar8;
		Wardraft_Maps_GlassShards_o **ppWVar9;
		Wardraft_Maps_GlassBreakRecord_o WStack_f0;
		Wardraft_Maps_GlassBreakRecord_o WStack_c0;
		Wardraft_Maps_GlassBreakRecord_o WStack_90;
		Wardraft_Maps_GlassBreakRecord_o WStack_60;

		WStack_90.timeMs = 0;
		WStack_90.actor = 0;
		WStack_90.impact.x = 0.0;
		WStack_90.impact.y = 0.0;
		WStack_90.id = 0;
		WStack_90.cause = 0;
		WStack_90._5_3_ = 0;
		WStack_90.vec.z = 0.0;
		WStack_90.seed = 0;
		WStack_90.vec.x = 0.0;
		WStack_90.vec.y = 0.0;
		uVar2 = rec.id;
		if ((int)uVar2 < 0) {
			return;
		}
		pWVar7 = this.glass;
		if (pWVar7 == null) goto LAB_0282cf04;
		uVar3 = (uint)pWVar7.Length;
		if ((int)uVar3 <= (int)uVar2) {
			return;
		}
		if (uVar3 <= uVar2) {
		LAB_0282cf08:
			ThrowIndexOutOfRangeException();
		}
		pWVar8 = pWVar7[uVar2];
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pWVar8,null);
		if (bVar5) {
			return;
		}
		pWVar7 = this.glass;
		if (pWVar7 == null) goto LAB_0282cf04;
		uVar2 = rec.id;
		if ((uint)pWVar7.Length <= uVar2) goto LAB_0282cf08;
		if (this.broken != null) {
			pWVar8 = pWVar7[(int)uVar2];
			bVar5 = System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.TryGetValue(this.broken,uVar2,&WStack_90,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_TryGetValue__);
			if (bVar5) {
				iVar4 = rec.timeMs;
				bVar5 = SBORROW4(iVar4,WStack_90.timeMs);
				iVar1 = iVar4 - WStack_90.timeMs;
				if (iVar4 == WStack_90.timeMs) {
					bVar5 = SBORROW4(rec.actor,WStack_90.actor);
					iVar1 = rec.actor - WStack_90.actor;
				}
				if (iVar1 < 0 == bVar5) {
					return;
				}
				if (pWVar8 != null) {
					ppWVar9 = &pWVar8.shards;
					if (*ppWVar9 != null) {
						if (this.falling == null) goto LAB_0282cf04;
						System_Collections_Generic_List<object>.Remove(this.falling, *ppWVar9,  Method_System_Collections_Generic_List<GlassShards>_Remove__);
						if (this.tinklePending == null) goto LAB_0282cf04;
						System_Collections_Generic_List<object>.Remove(this.tinklePending, *ppWVar9,  Method_System_Collections_Generic_List<GlassShards>_Remove__);
						if (*ppWVar9 == null) goto LAB_0282cf04;
						Wardraft_Maps_GlassShards.Destroy(*ppWVar9,method_00);
						*ppWVar9 = 0x0;
						func_0x026009b8(ppWVar9,0);
					}
					WStack_c0.timeMs = rec.timeMs;
					WStack_c0.actor = rec.actor;
					WStack_c0.impact = rec.impact;
					WStack_c0.id = rec.id;
					WStack_c0.cause = rec.cause;
					WStack_c0._5_3_ = *(undefined3 *)&rec.field_0x5;
					WStack_c0._24_8_ = *(undefined8 *)&(rec.vec).z;
					WStack_c0.vec.x = (rec.vec).x;
					WStack_c0.vec.y = (rec.vec).y;
					if (this.broken != null)
					{
						WStack_60._0_8_ = WStack_c0._0_8_;
						WStack_60.impact = WStack_c0.impact;
						WStack_60.vec._0_8_ = WStack_c0.vec._0_8_;
						WStack_60._24_8_ = WStack_c0._24_8_;
						WStack_60._32_8_ = WStack_c0._32_8_;
						System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.set_Item(this.broken,rec.id,&WStack_60,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_set_Item__);
						WStack_f0.timeMs = rec.timeMs;
						WStack_f0.actor = rec.actor;
						WStack_f0.impact = rec.impact;
						WStack_f0.id = rec.id;
						WStack_f0.cause = rec.cause;
						WStack_f0._5_3_ = *(undefined3 *)&rec.field_0x5;
						WStack_f0._24_8_ = *(undefined8 *)&(rec.vec).z;
						WStack_f0.vec.x = (rec.vec).x;
						WStack_f0.vec.y = (rec.vec).y;
						Wardraft_Maps_MapBreakables.Build(this,pWVar8,&WStack_f0,false,in_x4);
						this._Rebuilt_k__BackingField = this._Rebuilt_k__BackingField + 1;
						return;
					}
				}
			}
			else {
				WStack_c0.timeMs = rec.timeMs;
				WStack_c0.actor = rec.actor;
				WStack_c0.impact = rec.impact;
				WStack_c0.id = rec.id;
				WStack_c0.cause = rec.cause;
				WStack_c0._5_3_ = *(undefined3 *)&rec.field_0x5;
				WStack_c0._24_8_ = *(undefined8 *)&(rec.vec).z;
				WStack_c0.vec.x = (rec.vec).x;
				WStack_c0.vec.y = (rec.vec).y;
				if (this.broken != null) {
					value = &WStack_60;
					WStack_60._0_8_ = WStack_c0._0_8_;
					WStack_60.impact = WStack_c0.impact;
					WStack_60.vec._0_8_ = WStack_c0.vec._0_8_;
					WStack_60._24_8_ = WStack_c0._24_8_;
					WStack_60._32_8_ = WStack_c0._32_8_;
					System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.set_Item(this.broken,rec.id,value,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_set_Item__);
					this._GlassBroken_k__BackingField = this._GlassBroken_k__BackingField + 1;
					if (pWVar8 != null) {
						Wardraft_Maps_BreakableGlass.SetBroken(pWVar8,true,value);
						if (live) {
							WStack_c0.timeMs = rec.timeMs;
							WStack_c0.actor = rec.actor;
							WStack_c0.impact = rec.impact;
							WStack_c0.id = rec.id;
							WStack_c0.cause = rec.cause;
							WStack_c0._5_3_ = *(undefined3 *)&rec.field_0x5;
							WStack_c0._24_8_ = *(undefined8 *)&(rec.vec).z;
							WStack_c0.vec.x = (rec.vec).x;
							WStack_c0.vec.y = (rec.vec).y;
							if (this.liveQueue != null) {
								WStack_60._0_8_ = WStack_c0._0_8_;
								WStack_60.impact = WStack_c0.impact;
								WStack_60.vec._0_8_ = WStack_c0.vec._0_8_;
								WStack_60._24_8_ = WStack_c0._24_8_;
								WStack_60._32_8_ = WStack_c0._32_8_;
								System_Collections_Generic_Queue<GlassBreakRecord>.Enqueue(this.liveQueue,&WStack_60,  Method_System_Collections_Generic_Queue<GlassBreakRecord>_Enqueue__);
								Wardraft_Maps_MapBreakables.BuildLive(this,method_01);
		LAB_0282ceb4:
								if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar6 = Wardraft_Maps_MapBreakables.GlassBrokeEvent;
								if (pSVar6 == null) {
									return;
								}
								(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pWVar8,pSVar6.method);
								return;
							}
						}
						else {
							WStack_c0.timeMs = rec.timeMs;
							WStack_c0.actor = rec.actor;
							WStack_c0.impact = rec.impact;
							WStack_c0.id = rec.id;
							WStack_c0.cause = rec.cause;
							WStack_c0._5_3_ = *(undefined3 *)&rec.field_0x5;
							WStack_c0._24_8_ = *(undefined8 *)&(rec.vec).z;
							WStack_c0.vec.x = (rec.vec).x;
							WStack_c0.vec.y = (rec.vec).y;
							if (this.settleQueue != null)
							{
								WStack_60._0_8_ = WStack_c0._0_8_;
								WStack_60.impact = WStack_c0.impact;
								WStack_60.vec._0_8_ = WStack_c0.vec._0_8_;
								WStack_60._24_8_ = WStack_c0._24_8_;
								WStack_60._32_8_ = WStack_c0._32_8_;
								System_Collections_Generic_Queue<GlassBreakRecord>.Enqueue(this.settleQueue,&WStack_60,  Method_System_Collections_Generic_Queue<GlassBreakRecord>_Enqueue__);
								goto LAB_0282ceb4;
							}
						}
					}
				}
			}
		}
		LAB_0282cf04:
		ThrowNullReferenceException();
	}

	private void BuildLive()
	{
		int iVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		bool bVar4;
		int iVar5;
		System_Collections_Generic_Queue_GlassBreakRecord__o *__this_00;
		MethodInfo *in_x4;
		Wardraft_Maps_BreakableGlass_array *pWVar6;
		Wardraft_Maps_BreakableGlass_o *g;
		undefined8 *puVar7;
		undefined8 *puVar8;
		Wardraft_Maps_GlassBreakRecord_o WStack_100;
		Wardraft_Maps_GlassBreakRecord_o WStack_d8;
		Wardraft_Maps_GlassBreakRecord_o WStack_b0;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;

		WStack_b0.timeMs = 0;
		WStack_b0.actor = 0;
		WStack_b0.impact.x = 0.0;
		WStack_b0.impact.y = 0.0;
		WStack_b0.id = 0;
		WStack_b0.cause = 0;
		WStack_b0._5_3_ = 0;
		WStack_b0.vec.z = 0.0;
		WStack_b0.seed = 0;
		WStack_b0.vec.x = 0.0;
		WStack_b0.vec.y = 0.0;
		iVar5 = UnityEngine_Time.get_frameCount();
		if (iVar5 < this.holdLiveUntilFrame) {
			return;
		}
		iVar5 = UnityEngine_Time.get_frameCount();
		if (iVar5 != this.liveBuiltFrame) {
			iVar5 = UnityEngine_Time.get_frameCount();
			this.liveBuiltFrame = iVar5;
			this.liveBuiltCount = 0;
		}
		__this_00 = this.liveQueue;
		if (__this_00 != null) {
			puVar7 = (undefined8 *)((ulong)&WStack_d8 | 4);
			puVar8 = (undefined8 *)((ulong)&WStack_100 | 4);
			do {
				if (__this_00._size < 1) {
					return;
				}
				if (1 < this.liveBuiltCount) {
					return;
				}
				System_Collections_Generic_Queue<GlassBreakRecord>.Dequeue(&WStack_d8,__this_00,  Method_System_Collections_Generic_Queue<GlassBreakRecord>_Dequeue__);
				uVar2 = WStack_d8._32_8_;
				iVar1 = WStack_d8.seed;
				iVar5 = WStack_d8.id;
				uStack_78 = puVar7[1];
				uStack_80 = *puVar7;
				uStack_70 = puVar7[2];
				pWVar6 = this.glass;
				if (pWVar6 == null) break;
				g = pWVar6[WStack_d8.id];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(g,null);
				if (!bVar4) {
					if (g == null) break;
					if (g.shards == null) {
						if (this.broken == null) break;
						bVar4 = System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.TryGetValue(this.broken,iVar5,&WStack_b0,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_TryGetValue__);
						uVar3 = WStack_d8._32_8_;
						if (((bVar4) && (WStack_b0.seed == iVar1)) && (WStack_b0.timeMs == (int)uVar2)) {
							WStack_100.id = iVar5;
							puVar8[1] = uStack_78;
							*puVar8 = uStack_80;
							puVar8[2] = uStack_70;
							WStack_100.seed = iVar1;
							WStack_d8.timeMs = (int)uVar2;
							WStack_d8.actor = SUB84(uVar2,4);
							WStack_100.timeMs = WStack_d8.timeMs;
							WStack_100.actor = WStack_d8.actor;
							WStack_d8._32_8_ = uVar3;
							Wardraft_Maps_MapBreakables.Build(this,g,&WStack_100,true,in_x4);
							this.liveBuiltCount = this.liveBuiltCount + 1;
						}
					}
				}
				__this_00 = this.liveQueue;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public int get_LiveQueueCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.liveQueue != null) {
			return this.liveQueue._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	private void Build(BreakableGlass g, GlassBreakRecord rec, bool live)
	{
		int iVar1;
		uint uVar2;
		UnityEngine_Vector2_o size;
		UnityEngine_Vector3_o *pUVar3;
		UnityEngine_Vector3_o *pUVar4;
		int iVar5;
		undefined3 uVar6;
		bool bVar7;
		System_Diagnostics_Stopwatch_o *__this_00;
		Wardraft_Maps_GlassSettings_o *s;
		System_Collections_Generic_List_ShardDef__o *defs;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Maps_GlassShards_o *pWVar9;
		System_Collections_Generic_List_GlassShards__o *pSVar10;
		MethodInfo *method_00;
		MethodInfo *pMVar11;
		MethodInfo *in_x6;
		Wardraft_Maps_GlassShards_array *pWVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		Wardraft_Maps_GlassShards_o **ppWVar14;
		UnityEngine_Object_o *x;
		UnityEngine_Material_o *mat;
		byte bVar15;
		double dVar16;
		UnityEngine_Vector2_o UVar17;
		undefined8 uVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o blastWorld;
		System_TimeSpan_o SStack_58;

		pMVar11 = (ulong)live;
		SStack_58._ticks = 0;
		if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = System_Diagnostics_Stopwatch.StartNew();
		s = Wardraft_Maps_GlassSettings.Get(__this_00);
		if (g == null) goto LAB_0282e338;
		g._LastImpact_k__BackingField = rec.impact;
		iVar1 = rec.actor;
		UVar17 = rec.impact;
		iVar5 = rec.id;
		bVar15 = rec.cause;
		uVar6 = *(undefined3 *)&rec.field_0x5;
		uVar18 = *(undefined8 *)&(rec.vec).z;
		fVar19 = (rec.vec).x;
		fVar20 = (rec.vec).y;
		size = g.size;
		(g.record).timeMs = rec.timeMs;
		(g.record).actor = iVar1;
		(g.record).impact = UVar17;
		(g.record).id = iVar5;
		(g.record).cause = bVar15;
		*(undefined3 *)&(g.record).field_0x5 = uVar6;
		*(undefined8 *)&(g.record).vec.z = uVar18;
		(g.record).vec.x = fVar19;
		(g.record).vec.y = fVar20;
		defs = Wardraft_Maps_GlassFracture.Build(size,rec.impact,rec.seed,rec.cause == 3,s,pMVar11);
		if (rec.cause == 3) {
			pUVar8 = UnityEngine_Component.get_transform(this);
			if (pUVar8 == null) goto LAB_0282e338;
			UVar25 = UnityEngine_Transform.TransformPoint(pUVar8,(rec.vec).x,(rec.vec).y,(rec.vec).z);
			fVar21 = UVar25.z;
			fVar20 = UVar25.y;
			fVar19 = UVar25.x;
		}
		else {
			pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar19 = (pUVar13.zeroVector).x;
			fVar20 = (pUVar13.zeroVector).y;
			fVar21 = (pUVar13.zeroVector).z;
		}
		bVar15 = rec.cause;
		if (bVar15 == 3) {
			if (cRam0000000005e09062 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09062 = '\x01';
				bVar15 = rec.cause;
			}
			else {
				bVar15 = 3;
			}
			pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar3 = &pUVar13.zeroVector;
			pUVar4 = &pUVar13.zeroVector;
		}
		else {
			pUVar13 = (UnityEngine_Vector3_StaticFields *)&rec.vec;
			pUVar3 = &rec.vec;
			pUVar4 = &rec.vec;
		}
		fVar22 = (pUVar13.zeroVector).x;
		fVar24 = pUVar3.y;
		fVar23 = pUVar4.z;
		iVar1 = rec.seed;
		x = this.shardMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar7) {
			mat = this.shardMaterial;
		}
		else {
			if (g._Renderer_k__BackingField == null) goto LAB_0282e338;
			mat = UnityEngine_Renderer.get_sharedMaterial(g._Renderer_k__BackingField);
		}
		pWVar9 = func_0x02600c80(Wardraft_Maps_GlassShards_TypeInfo);
		UVar25.y = fVar24;
		UVar25.x = fVar22;
		UVar25.z = fVar23;
		blastWorld.y = fVar20;
		blastWorld.x = fVar19;
		blastWorld.z = fVar21;
		Wardraft_Maps_GlassShards.ctor(pWVar9,g,defs,UVar25,blastWorld,bVar15 == 3,iVar1,mat,in_x6);
		ppWVar14 = &g.shards;
		*ppWVar14 = pWVar9;
		func_0x026009b8(ppWVar14,pWVar9);
		pMVar11 = Method_System_Collections_Generic_List<GlassShards>_Add__;
		if (live) {
			pSVar10 = this.falling;
			if (pSVar10 == null) goto LAB_0282e338;
			pWVar9 = *ppWVar14;
			pWVar12 = pSVar10._items;
			pSVar10._version = pSVar10._version + 1;
			if (pWVar12 == null) goto LAB_0282e338;
			uVar2 = pSVar10._size;
			if (uVar2 < (uint)pWVar12.Length) {
				pSVar10._size = uVar2 + 1;
				pWVar12[(int)uVar2] = pWVar9;
				func_0x026009b8(pWVar12.m_Items + (int)uVar2);
			}
			else {
				defs = *(System_Collections_Generic_List_ShardDef__o **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70);
				System_Collections_Generic_List<object>.AddWithResize(pSVar10,pWVar9, defs);
			}
			pMVar11 = Method_System_Collections_Generic_List<GlassShards>_Add__;
			pSVar10 = this.tinklePending;
			if (pSVar10 == null) goto LAB_0282e338;
			pWVar9 = *ppWVar14;
			pWVar12 = pSVar10._items;
			pSVar10._version = pSVar10._version + 1;
			if (pWVar12 == null) goto LAB_0282e338;
			uVar2 = pSVar10._size;
			if (uVar2 < (uint)pWVar12.Length) {
				pSVar10._size = uVar2 + 1;
				pWVar12[(int)uVar2] = pWVar9;
				func_0x026009b8(pWVar12.m_Items + (int)uVar2);
			}
			else {
				defs = *(System_Collections_Generic_List_ShardDef__o **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70);
				System_Collections_Generic_List<object>.AddWithResize(pSVar10,pWVar9, defs);
			}
			pUVar8 = UnityEngine_Component.get_transform(g);
			if (pUVar8 == null) goto LAB_0282e338;
			UVar25 = UnityEngine_Transform.get_position(pUVar8);
			Wardraft_Maps_MapBreakables.PlayShatter(this,UVar25,s,defs);
			this._LiveBreaks_k__BackingField = this._LiveBreaks_k__BackingField + 1;
		}
		else {
			if (*ppWVar14 == null) goto LAB_0282e338;
			Wardraft_Maps_GlassShards.SettleNow(*ppWVar14,method_00);
			this._SettledBreaks_k__BackingField = this._SettledBreaks_k__BackingField + 1;
		}
		if (__this_00 != null) {
			SStack_58 = System_Diagnostics_Stopwatch.get_Elapsed(__this_00);
			if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_TimeSpan_TypeInfo);
			}
			dVar16 = System_TimeSpan.get_TotalMilliseconds(&SStack_58);
			this._LastBreakMs_k__BackingField = (float)dVar16;
			return;
		}
		LAB_0282e338:
		ThrowNullReferenceException();
	}

	private void PlayShatter(Vector3 at, GlassSettings s)
	{
		int iVar1;
		float *pfVar2;
		bool bVar3;
		UnityEngine_AudioClip_o *value;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Audio_SoundSet_o *__this_01;
		MethodInfo *method_00;
		System_Single_array *pSVar4;
		UnityEngine_AudioSource_array *pUVar5;
		uint uVar6;
		uint uVar7;
		uint uVar8;
		int iVar9;
		ulong uVar10;
		ulong uVar11;
		UnityEngine_Component_o *__this_02;
		float fVar12;

		fVar12 = UnityEngine_Time.get_time();
		pSVar4 = this.shatterTimes;
		if (pSVar4 != null) {
			uVar10 = pSVar4.Length;
			uVar6 = (uint)uVar10;
			if ((long)(uVar10 << 0x20) < 1) {
				iVar9 = 0;
				uVar8 = 0;
			}
			else {
				iVar9 = 0;
				uVar11 = 0;
				uVar7 = 0;
				do {
					if (((uVar10 & 0xffffffff) <= uVar11) || (uVar6 <= uVar7)) goto LAB_0282e6b0;
					pfVar2 = pSVar4.m_Items + uVar11;
					uVar8 = (uint)uVar11;
					if (pSVar4[(int)uVar7] <= *pfVar2) {
						uVar8 = uVar7;
					}
					uVar11 = uVar11 + 1;
					iVar9 = iVar9 + (uint)(fVar12 - *pfVar2 < 0.15);
					uVar7 = uVar8;
				} while ((long)uVar11 < (long)(int)uVar6);
			}
			if (s != null) {
				iVar1 = s.maxShattersAtOnce;
				if (iVar1 < 2) {
					iVar1 = 1;
				}
				if (iVar1 <= iVar9) {
					return;
				}
				if (uVar8 < uVar6) {
					pSVar4[(int)uVar8] = fVar12;
					__this_01 = s.shatter;
					if (__this_01 != null) {
						value = Wardraft_Audio_SoundSet.Pick(__this_01);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Equality(value,null);
						if (!bVar3) {
							Wardraft_Maps_MapBreakables.EnsureShatterVoices(this,method_00);
							pUVar5 = this.shatterVoices;
							if (pUVar5 != null) {
								uVar8 = this.shatterNext;
								uVar6 = (uint)pUVar5.Length;
								__this_02 = pUVar5[(int)uVar8];
								iVar9 = 0;
								if (uVar6 != 0) {
									iVar9 = (int)(uVar8 + 1) / (int)uVar6;
								}
								this.shatterNext = (uVar8 + 1) - iVar9 * uVar6;
								if ((__this_02 != null) && (__this_00 = UnityEngine_Component.get_transform(__this_02), __this_00 != null)) {
									UnityEngine_Transform.set_position(__this_00,at);
									UnityEngine_AudioSource.set_clip(__this_02,value);
									UnityEngine_AudioSource.set_minDistance(__this_02,__this_01.minDistance);
									UnityEngine_AudioSource.set_maxDistance(__this_02,__this_01.maxDistance);
									fVar12 = Wardraft_Audio_SoundSet.RandomVolume(__this_01,1.0);
									if (1.0 < fVar12) {
										fVar12 = 1.0;
									}
									UnityEngine_AudioSource.set_volume(__this_02,fVar12);
									fVar12 = Wardraft_Audio_SoundSet.RandomPitch(__this_01);
									UnityEngine_AudioSource.set_pitch(__this_02,fVar12);
									UnityEngine_AudioSource.Play(__this_02);
									this._LastShatterVoice_k__BackingField = __this_02;
									func_0x026009b8(&this._LastShatterVoice_k__BackingField,__this_02);
									this._ShattersPlayed_k__BackingField = this._ShattersPlayed_k__BackingField + 1;
									return;
								}
							}
							ThrowNullReferenceException();
						}
					}
					return;
				}
		LAB_0282e6b0:
				ThrowIndexOutOfRangeException();
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_ShattersPlayed()
	{
		return this._ShattersPlayed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ShattersPlayed(int value)
	{
		this._ShattersPlayed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public AudioSource get_LastShatterVoice()
	{
		return this._LastShatterVoice_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastShatterVoice(AudioSource value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_AudioSource_o **ppUVar4;

		ppUVar4 = &this._LastShatterVoice_k__BackingField;
		*ppUVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void PlayLoud(SoundSet set, Vector3 at)
	{
		uint uVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		UnityEngine_AudioClip_o *value;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_AudioSource_array *pUVar5;
		UnityEngine_Component_o *__this_01;
		float fVar6;

		if (set != null) {
			value = Wardraft_Audio_SoundSet.Pick(set);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(value,null);
			if (!bVar4) {
				Wardraft_Maps_MapBreakables.EnsureShatterVoices(this,method_00);
				pUVar5 = this.shatterVoices;
				if (pUVar5 != null) {
					uVar2 = this.shatterNext;
					uVar1 = (uint)pUVar5.Length;
					__this_01 = pUVar5[(int)uVar2];
					iVar3 = 0;
					if (uVar1 != 0) {
						iVar3 = (int)(uVar2 + 1) / (int)uVar1;
					}
					this.shatterNext = (uVar2 + 1) - iVar3 * uVar1;
					if ((__this_01 != null) && (__this_00 = UnityEngine_Component.get_transform(__this_01), __this_00 != null)) {
						UnityEngine_Transform.set_position(__this_00,at);
						UnityEngine_AudioSource.set_clip(__this_01,value);
						UnityEngine_AudioSource.set_minDistance(__this_01,set.minDistance);
						UnityEngine_AudioSource.set_maxDistance(__this_01,set.maxDistance);
						fVar6 = Wardraft_Audio_SoundSet.RandomVolume(set,1.0);
						if (1.0 < fVar6) {
							fVar6 = 1.0;
						}
						UnityEngine_AudioSource.set_volume(__this_01,fVar6);
						fVar6 = Wardraft_Audio_SoundSet.RandomPitch(set);
						UnityEngine_AudioSource.set_pitch(__this_01,fVar6);
						UnityEngine_AudioSource.Play(__this_01);
						this._LastShatterVoice_k__BackingField = __this_01;
						func_0x026009b8(&this._LastShatterVoice_k__BackingField,__this_01);
						this._ShattersPlayed_k__BackingField = this._ShattersPlayed_k__BackingField + 1;
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void PrewarmFirstBreak()
	{
		bool bVar1;
		uint uVar2;
		MethodInfo *method_00;
		Wardraft_Maps_GlassSettings_o *x;
		long *plVar3;
		long *plVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		ulong uVar6;
		ulong uVar7;
		UnityEngine_AudioClip_o *__this_00;
		Wardraft_Audio_SoundSet_o *pWVar8;
		ulong uVar9;
		long lVar10;

		Wardraft_Maps_MapBreakables.EnsureShatterVoices(this,method);
		x = Wardraft_Maps_GlassSettings.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return;
		}
		plVar3 = (long *)func_0x02600adc(Wardraft_Audio_SoundSet___TypeInfo,2);
		if ((x == null) || (plVar3 == (long *)0x0)) {
		LAB_0282ec8c:
			ThrowNullReferenceException();
		}
		pWVar8 = x.shatter;
		plVar4 = plVar3;
		if ((pWVar8 != null) && (plVar4 = (long *)func_0x02600b70(pWVar8,*(undefined8 *)(*plVar3 + 0x40)), plVar4 == (long *)0x0)) {
		LAB_0282ec90:
			uVar5 = func_0x02600cac();
			FUN_02600b5c(uVar5,0);
		}
		if ((int)plVar3[3] != 0) {
			plVar3[4] = (long)pWVar8;
			plVar4 = (long *)func_0x026009b8(plVar3 + 4,pWVar8);
			pWVar8 = x.tinkle;
			if ((pWVar8 != null) && (plVar4 = (long *)func_0x02600b70(pWVar8,*(undefined8 *)(*plVar3 + 0x40)), plVar4 == (long *)0x0)) goto LAB_0282ec90;
			if (1 < *(uint *)(plVar3 + 3)) {
				plVar3[5] = (long)pWVar8;
				plVar4 = (long *)func_0x026009b8(plVar3 + 5,pWVar8);
				if ((int)plVar3[3] < 1) {
					return;
				}
				uVar9 = 0;
				uVar6 = plVar3[3] & 0xffffffff;
				while (uVar9 < uVar6) {
					if (((plVar3[uVar9 + 4] != 0) && (lVar10 = *(long *)(plVar3[uVar9 + 4] + 0x10), lVar10 != 0)) && (0 < (int)*(ulong *)(lVar10 + 0x18))) {
						uVar6 = 0;
						uVar7 = *(ulong *)(lVar10 + 0x18) & 0xffffffff;
						do {
							if (uVar7 <= uVar6) goto LAB_0282ec88;
							__this_00 = *(UnityEngine_AudioClip_o **)(lVar10 + 0x20 + uVar6 * 8);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
							plVar4 = (long *)(ulong)bVar1;
							if (bVar1) {
								if (__this_00 == null) goto LAB_0282ec8c;
								uVar2 = UnityEngine_AudioClip.get_loadState(__this_00);
								plVar4 = (long *)(ulong)uVar2;
								if (uVar2 == 0) {
									bVar1 = UnityEngine_AudioClip.LoadAudioData(__this_00);
									plVar4 = (long *)(ulong)bVar1;
								}
							}
							uVar7 = (ulong)*(uint *)(lVar10 + 0x18);
							uVar6 = uVar6 + 1;
						} while ((long)uVar6 < (long)(int)*(uint *)(lVar10 + 0x18));
						uVar6 = (ulong)*(uint *)(plVar3 + 3);
					}
					uVar9 = uVar9 + 1;
					if ((long)(int)uVar6 <= (long)uVar9) {
						return;
					}
				}
			}
		}
		LAB_0282ec88:
		ThrowIndexOutOfRangeException(plVar4);
	}

	private void EnsureShatterVoices()
	{
		UnityEngine_AudioSource_array *pUVar1;
		System_String_o *pSVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_AudioSource_o *__this_02;
		UnityEngine_AudioSource_array **ppUVar3;
		uint uStack_44;

		ppUVar3 = &this.shatterVoices;
		if (*ppUVar3 != null) {
			return;
		}
		pUVar1 = func_0x02600adc(UnityEngine_AudioSource___TypeInfo,4);
		*ppUVar3 = pUVar1;
		func_0x026009b8(ppUVar3,pUVar1);
		uStack_44 = 0;
		pUVar1 = *ppUVar3;
		while (pUVar1 != null) {
			if ((int)pUVar1.Length <= (int)uStack_44) {
				return;
			}
			pSVar2 = System_Int32.ToString((int)&uStack_44);
			pSVar2 = System_String.Concat("GlassCrashVoice",pSVar2);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,pSVar2);
			if (__this_00 == null) break;
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 == null) break;
			UnityEngine_Transform.SetParent(__this_01,parent,false);
			__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			if (__this_02 == null) break;
			UnityEngine_AudioSource.set_playOnAwake(__this_02,false);
			UnityEngine_AudioSource.set_spatialBlend(__this_02,1.0);
			UnityEngine_AudioSource.set_dopplerLevel(__this_02,0.0);
			UnityEngine_AudioSource.set_priority(__this_02,0);
			UnityEngine_AudioSource.set_spread(__this_02,0.0);
			UnityEngine_AudioSource.set_rolloffMode(__this_02,0);
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioMix.Route(__this_02,5);
			pUVar1 = *ppUVar3;
			if (pUVar1 == null) break;
			pUVar1[(int)uStack_44] = __this_02;
			func_0x026009b8(pUVar1.m_Items + (int)uStack_44,__this_02);
			uStack_44 = uStack_44 + 1;
			pUVar1 = *ppUVar3;
		}
		ThrowNullReferenceException();
	}

	private void ExpireShards()
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Maps_MapEvents_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		Wardraft_Maps_BreakableGlass_array *pWVar5;
		Wardraft_Maps_BreakableGlass_o *x;
		Wardraft_Maps_GlassShards_o **ppWVar6;
		float fVar7;
		double dVar8;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar9;
		double dVar10;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_d0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_90;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;

		uStack_68 = 0;
		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		uStack_58 = 0;
		uStack_60 = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo,method);
		}
		if (Wardraft_Maps_MapBreakables.ShardLifetime <= 0.0) {
			return;
		}
		fVar7 = UnityEngine_Time.get_time();
		if (fVar7 < this.nextShardCheck) {
			return;
		}
		if (this.broken == null) goto LAB_0282f028;
		iVar4 = System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.get_Count(this.broken,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_get_Count__);
		if (iVar4 == 0) {
			return;
		}
		fVar7 = UnityEngine_Time.get_time();
		this.nextShardCheck = fVar7 + 0.5;
		method_00 = Wardraft_Maps_MapEvents_TypeInfo;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar4 = Wardraft_Maps_MapEvents.get_NowMs(method_00);
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo);
		}
		fVar7 = Wardraft_Maps_MapBreakables.ShardLifetime;
		fVar7 = fVar7 * 1000.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar10 = (double)fVar7;
		dVar8 = (double)func_0x05699b50(dVar10,&SStack_d0);
		if (0.0 <= fVar7) {
			if (dVar8 == 0.5) {
				dVar8 = 1.0;
				goto LAB_0282ee94;
			}
			pSVar9 = (long)(dVar10 + 0.5);
		}
		else if (dVar8 == -0.5) {
			dVar8 = -1.0;
		LAB_0282ee94:
			pSVar9 = SStack_d0._dictionary;
			if (((long)(double)SStack_d0._dictionary & 1U) != 0) {
				pSVar9 =  ((double)SStack_d0._dictionary + dVar8);
			}
		}
		else {
			pSVar9 = (long)(dVar10 + -0.5);
		}
		iVar1 = -0x80000000;
		if ((double)pSVar9 != INFINITY) {
			iVar1 = (int)(double)pSVar9;
		}
		if (this.broken != null) {
			System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.GetEnumerator(&SStack_d0,this.broken,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_GetEnumerator__);
			SStack_90._version = SStack_d0._version;
			SStack_90._index = SStack_d0._index;
			SStack_90._dictionary = SStack_d0._dictionary;
			SStack_90._current.value = SStack_d0._current.value;
			SStack_90._current.key = SStack_d0._current.key;
			uStack_68 = uStack_a8;
			SStack_90._getEnumeratorRetType = SStack_d0._getEnumeratorRetType;
			SStack_90._36_4_ = SStack_d0._36_4_;
			uStack_58 = uStack_98;
			uStack_60 = uStack_a0;
			do {
				do {
					bVar3 = System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>_MoveNext__);
					if (!bVar3) {
						System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>_Dispose__);
						return;
					}
				} while (iVar4 - uStack_60._4_4_ < iVar1);
				if ((int)(uint)SStack_90._current.key < 0) {
		LAB_0282ef68:
					x = 0x0;
				}
				else {
					pWVar5 = this.glass;
					uVar2 = (uint)pWVar5.Length;
					if ((int)uVar2 <= (int)(uint)SStack_90._current.key) goto LAB_0282ef68;
					x = pWVar5[(ulong)SStack_90._current.key & 0xffffffff];
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					ppWVar6 = &x.shards;
					if (*ppWVar6 != null) {
						System_Collections_Generic_List<object>.Remove(this.falling, *ppWVar6,  Method_System_Collections_Generic_List<GlassShards>_Remove__);
						System_Collections_Generic_List<object>.Remove(this.tinklePending, *ppWVar6,  Method_System_Collections_Generic_List<GlassShards>_Remove__);
						Wardraft_Maps_GlassShards.Destroy(*ppWVar6,method_01);
						*ppWVar6 = 0x0;
						func_0x026009b8(ppWVar6,0);
					}
				}
			} while( true );
		}
		LAB_0282f028:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		undefined4 key;
		undefined8 uVar2;
		undefined8 uVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		System_Action_ExplosionEvent__o *pSVar7;
		System_Collections_Generic_Queue_GlassBreakRecord__o *__this_00;
		System_Collections_Generic_Queue_GlassBreakRecord__o *extraout_x0;
		Wardraft_Maps_GlassSettings_o *pWVar8;
		System_Collections_Generic_List_GlassShards__o *pSVar9;
		Wardraft_Maps_GlassShards_o *__this_01;
		System_Collections_Generic_List_GlassShards__o *extraout_x0_00;
		Wardraft_Maps_CctvSettings_o *cs;
		Wardraft_Maps_CctvSettings_o *method_00;
		int extraout_w1;
		int extraout_w1_00;
		int extraout_w1_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Maps_GlassBreakRecord_o *in_x2;
		MethodInfo *pMVar10;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		Wardraft_Maps_BreakableGlass_array *pWVar11;
		ulong uVar12;
		Wardraft_Combat_CombatNetwork_o **ppWVar13;
		uint uVar14;
		Wardraft_Combat_CombatNetwork_o *pWVar15;
		Wardraft_Maps_BreakableGlass_o *g;
		Wardraft_Maps_CctvCamera_o *__this_02;
		int iVar16;
		Wardraft_Maps_CctvCamera_array *pWVar17;
		ulong uVar18;
		undefined8 *puVar19;
		undefined8 *puVar20;
		float fVar21;
		double clockSeconds;
		UnityEngine_Vector3_o position;
		Wardraft_Maps_GlassBreakRecord_o WStack_130;
		undefined1 auStack_108 [28];
		int iStack_ec;
		int iStack_e8;
		int iStack_e4;
		undefined1 auStack_e0 [8];
		UnityEngine_Vector2_o UStack_d8;
		Wardraft_Maps_GlassShards_o *pWStack_d0;
		Wardraft_Maps_GlassBreakRecord_o WStack_c0;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;

		uStack_90 = 0;
		uStack_88 = 0;
		uStack_80 = 0;
		WStack_c0.timeMs = 0;
		WStack_c0.actor = 0;
		auStack_e0 = (undefined1  [8])0x0;
		UStack_d8.x = 0.0;
		UStack_d8.y = 0.0;
		WStack_c0.impact.x = 0.0;
		WStack_c0.impact.y = 0.0;
		WStack_c0.id = 0;
		WStack_c0.cause = 0;
		WStack_c0._5_3_ = 0;
		WStack_c0.vec.z = 0.0;
		WStack_c0.seed = 0;
		WStack_c0.vec.x = 0.0;
		WStack_c0.vec.y = 0.0;
		pWStack_d0 = 0x0;
		Wardraft_Maps_MapBreakables.ExpireShards(this,method);
		ppWVar13 = &this.subscribedCore;
		pWVar15 = *ppWVar13;
		pMVar10 = extraout_x1_00;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar10 = extraout_x1_01;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar10 = extraout_x1_03;
		}
		if (pWVar15 != Wardraft_Combat_CombatNetwork._Main_k__BackingField) {
			pWVar15 = *ppWVar13;
			if (pWVar15 != null) {
				pSVar7 =  func_0x02600c80(System_Action<ExplosionEvent>_TypeInfo);
				in_x3 = 0x0;
				System_Action<ExplosionEvent>.ctor(pSVar7,this, (longlong)Method_Wardraft_Maps_MapBreakables_OnExploded__,null);
				in_x2 = 0x0;
				Wardraft_Combat_CombatNetwork.remove_Exploded(pWVar15,pSVar7);
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			*ppWVar13 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar13);
			pWVar15 = *ppWVar13;
			pMVar10 = extraout_x1_04;
			if (pWVar15 != null) {
				pSVar7 =  func_0x02600c80(System_Action<ExplosionEvent>_TypeInfo);
				in_x3 = 0x0;
				System_Action<ExplosionEvent>.ctor(pSVar7,this, (longlong)Method_Wardraft_Maps_MapBreakables_OnExploded__,null);
				in_x2 = 0x0;
				Wardraft_Combat_CombatNetwork.add_Exploded(pWVar15,pSVar7);
				pMVar10 = extraout_x1_05;
			}
		}
		if ((((0.0 < this.requestAgainAt) && (this._SnapshotReceived_k__BackingField == false)) && (fVar21 = UnityEngine_Time.get_time(), pMVar10 = method_01, this.requestAgainAt < fVar21)) && (this.requestTries < 4)) {
			Wardraft_Maps_MapBreakables.RequestState(this,method_01);
			pMVar10 = extraout_x1_06;
		}
		Wardraft_Maps_MapBreakables.ReleaseHeldGlass(this,pMVar10);
		Wardraft_Maps_MapBreakables.BuildLive(this,method_02);
		puVar19 = (undefined8 *)((ulong)auStack_108 | 4);
		puVar20 = (undefined8 *)((ulong)&WStack_130 | 4);
		bVar4 = true;
		do {
			bVar1 = bVar4;
			__this_00 = this.settleQueue;
			if (__this_00 == null) goto LAB_0282f6c8;
			if (__this_00._size < 1) break;
			System_Collections_Generic_Queue<GlassBreakRecord>.Dequeue(auStack_108,__this_00,  Method_System_Collections_Generic_Queue<GlassBreakRecord>_Dequeue__);
			uVar2 = _iStack_e8;
			iVar5 = iStack_ec;
			key = auStack_108._0_4_;
			uStack_88 = puVar19[1];
			uStack_90 = *puVar19;
			uStack_80 = puVar19[2];
			pWVar11 = this.glass;
			if (pWVar11 == null) goto LAB_0282f6c8;
			if ((uint)pWVar11.Length <= (uint)auStack_108._0_4_) goto LAB_0282f818;
			g = pWVar11[(int)auStack_108._0_4_];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			in_x2 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(g,null);
			__this_00 = (ulong)bVar4;
			if (bVar4) {
				if (g == null) goto LAB_0282f6c8;
				if (g.shards == null) {
					if (this.broken == null) goto LAB_0282f6c8;
					in_x2 = &WStack_c0;
					in_x3 = Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_TryGetValue__;
					bVar4 = System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.TryGetValue(this.broken,key,in_x2,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_TryGetValue__);
					uVar3 = _iStack_e8;
					__this_00 = (ulong)bVar4;
					if (((bVar4) && (WStack_c0.seed == iVar5)) && (WStack_c0.timeMs == (int)uVar2)) {
						WStack_130.id = key;
						in_x2 = &WStack_130;
						puVar20[1] = uStack_88;
						*puVar20 = uStack_90;
						in_x3 = 0x0;
						puVar20[2] = uStack_80;
						WStack_130.seed = iVar5;
						iStack_e8 = (int)uVar2;
						iStack_e4 = SUB84(uVar2,4);
						WStack_130.timeMs = iStack_e8;
						WStack_130.actor = iStack_e4;
						_iStack_e8 = uVar3;
						Wardraft_Maps_MapBreakables.Build(this,g,in_x2,false,in_x4);
						__this_00 = extraout_x0;
					}
				}
			}
			bVar4 = false;
		} while (bVar1);
		pWVar8 = Wardraft_Maps_GlassSettings.Get(__this_00);
		if (this.falling != null) {
			System_Collections_Generic_List<object>.GetEnumerator(auStack_108, this.falling,  Method_System_Collections_Generic_List<GlassShards>_GetEnumerator__);
			auStack_e0 = (undefined1  [8])CONCAT44(auStack_108._4_4_,auStack_108._0_4_);
			iVar5 = 0;
			UStack_d8.x = (float)auStack_108._8_4_;
			UStack_d8.y = (float)auStack_108._12_4_;
			pWStack_d0 = auStack_108._16_8_;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<GlassShards>_MoveNext__), bVar4) {
				iVar5 = pWStack_d0._Falling_k__BackingField + iVar5;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<GlassShards>_Dispose__);
			if ((pWVar8 != null) && (this.falling != null)) {
				uVar14 = pWVar8.maxActiveShards - iVar5;
				System_Collections_Generic_List<object>.GetEnumerator(auStack_108, this.falling,  Method_System_Collections_Generic_List<GlassShards>_GetEnumerator__);
				auStack_e0 = (undefined1  [8])CONCAT44(auStack_108._4_4_,auStack_108._0_4_);
				UStack_d8.x = (float)auStack_108._8_4_;
				UStack_d8.y = (float)auStack_108._12_4_;
				pWStack_d0 = auStack_108._16_8_;
				for (uVar14 = uVar14 & ((int)uVar14 >> 0x1f ^ 0xffffffffU); (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<GlassShards>_MoveNext__), bVar4 && (0 < (int)uVar14)); uVar14 = uVar14 - iVar5) {
					iVar5 = Wardraft_Maps_GlassShards.Admit(pWStack_d0,uVar14,in_x2);
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<GlassShards>_Dispose__);
				fVar21 = UnityEngine_Time.get_deltaTime();
				pSVar9 = this.falling;
				if (pSVar9 != null) {
					iVar5 = pSVar9._size + -1;
					if (iVar5 < 0) {
						iVar16 = 0;
		LAB_0282f620:
						this._ActiveShards_k__BackingField = iVar16;
						if (this._PeakActiveShards_k__BackingField < iVar16) {
							this._PeakActiveShards_k__BackingField = iVar16;
						}
						pSVar9 = this.tinklePending;
						if (pSVar9 != null) {
							iVar5 = pSVar9._size + -1;
							if (iVar5 < 0) {
		LAB_0282f6cc:
								cs = Wardraft_Maps_CctvSettings.get_Active(pSVar9);
								method_00 = cs;
								if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
									method_00 =  func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
								}
								iVar5 = Wardraft_Maps_MapEvents.get_NowMs(method_00);
								fVar21 = UnityEngine_Time.get_time();
								clockSeconds = Wardraft_Maps_MapBreakables.UpdatePanClock(this,iVar5,cs,in_x3);
								pWVar17 = this.cameras;
								if (pWVar17 != null) {
									if (0 < (int)pWVar17.Length) {
										uVar18 = 0;
										uVar12 = pWVar17.Length & 0xffffffff;
										do {
											if (uVar12 <= uVar18) {
		LAB_0282f818:
												ThrowIndexOutOfRangeException();
											}
											__this_02 = pWVar17[uVar18];
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar10 = 0x0;
											bVar4 = UnityEngine_Object.op_Equality(__this_02,null);
											if (!bVar4) {
												if (__this_02 == null) goto LAB_0282f6c8;
												iVar16 = extraout_w1;
												if ((__this_02._Broken_k__BackingField != false) && (iVar6 = Wardraft_Maps_CctvCamera.RepairAtMs(__this_02,cs,pMVar10), iVar16 = extraout_w1_00, iVar6 <= iVar5)) {
													pMVar10 = 0x0;
													Wardraft_Maps_CctvCamera.SetBroken(__this_02,false,0,0, UnityEngine_Vector3.zeroVector,true, in_x5);
													iVar16 = extraout_w1_01;
												}
												Wardraft_Maps_CctvCamera.Tick(__this_02,fVar21,iVar16,clockSeconds,pMVar10);
											}
											uVar14 = (uint)pWVar17.Length;
											uVar12 = (ulong)uVar14;
											uVar18 = uVar18 + 1;
										} while ((long)uVar18 < (long)(int)uVar14);
									}
									return;
								}
							}
							else {
								do {
									pSVar9 =  System_Collections_Generic_List<object>.get_Item(pSVar9,iVar5,  Method_System_Collections_Generic_List<GlassShards>_get_Item__);
									if (pSVar9 == null) break;
									position.x = *(uint *)&pSVar9[1].klass;
									if ((position.x & 0x7fffffff) < 0x7f800001) {
										position.y = *(undefined4 *)((long)&pSVar9[1].klass + 4);
										position.z = *(float *)&pSVar9[1].monitor;
										Wardraft_Audio_SfxPool.Play(pWVar8.tinkle,position,1.0,5);
		LAB_0282f6a4:
										if (this.tinklePending == null) break;
										System_Collections_Generic_List<object>.RemoveAt(this.tinklePending, iVar5, Method_System_Collections_Generic_List<GlassShards>_RemoveAt__);
										pSVar9 = extraout_x0_00;
									}
									else if ((*(int *)&pSVar9._syncRoot == 0) && (*(int *)&pSVar9[2]._syncRoot == 0)) goto LAB_0282f6a4;
									iVar5 = iVar5 + -1;
									if (iVar5 < 0) goto LAB_0282f6cc;
									pSVar9 = this.tinklePending;
								} while (pSVar9 != null);
							}
						}
					}
					else {
						iVar16 = 0;
						do {
							__this_01 =  System_Collections_Generic_List<object>.get_Item(pSVar9,iVar5,  Method_System_Collections_Generic_List<GlassShards>_get_Item__);
							if (__this_01 == null) break;
							Wardraft_Maps_GlassShards.Tick(__this_01,fVar21,method_03);
							iVar6 = __this_01._Falling_k__BackingField;
							if ((iVar6 == 0) && (__this_01.waiting == 0)) {
								if (this.falling == null) break;
								System_Collections_Generic_List<object>.RemoveAt(this.falling,iVar5,  Method_System_Collections_Generic_List<GlassShards>_RemoveAt__);
							}
							iVar5 = iVar5 + -1;
							iVar16 = iVar6 + iVar16;
							if (iVar5 < 0) goto LAB_0282f620;
							pSVar9 = this.falling;
						} while (pSVar9 != null);
					}
				}
			}
		}
		LAB_0282f6c8:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public double get_PanClockSeconds()
	{
		return this._PanClockSeconds_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PanClockSeconds(double value)
	{
		this._PanClockSeconds_k__BackingField = value;
		return;
	}

	private double UpdatePanClock(int nowMs, CctvSettings cs)
	{
		float fVar1;
		float fVar2;
		double dVar3;
		double dVar4;
		double dVar5;

		dVar3 = UnityEngine_Time.get_unscaledTimeAsDouble();
		dVar4 = (double)nowMs / 1000.0 - dVar3;
		if (this.clockInit != false) {
			dVar5 = this.clockOffset;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (ABS(dVar4 - dVar5) <= 0.5) {
				dVar5 = this.clockOffset;
				fVar1 = UnityEngine_Time.get_unscaledDeltaTime();
				fVar1 = fVar1 * cs.clockFollow;
				fVar2 = fVar1;
				if (1.0 < fVar1) {
					fVar2 = 1.0;
				}
				if (fVar1 < 0.0) {
					fVar2 = 0.0;
				}
				dVar4 = dVar5 + (dVar4 - dVar5) * (double)fVar2;
				this.clockOffset = dVar4;
				goto LAB_0282fee8;
			}
		}
		this.clockOffset = dVar4;
		this.clockInit = true;
		LAB_0282fee8:
		this._PanClockSeconds_k__BackingField = dVar3 + dVar4;
		return dVar3 + dVar4;
	}

	private void OnExploded(ExplosionEvent e)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *y;
		Wardraft_Maps_MapBreakables_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar4;
		MethodInfo *in_x3;
		ulong uVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		Wardraft_Maps_MapDefinition_o *pWVar7;
		Wardraft_Maps_CctvCamera_o *c;
		Wardraft_Maps_CctvCamera_array *pWVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		undefined4 uVar14;
		float fVar15;
		undefined4 uVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o from;

		if ((e.fromHere & 1U) != 0) {
			pWVar7 = Wardraft_Maps_MapState._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar7,null);
			if (!bVar2) {
				pWVar7 = Wardraft_Maps_MapState._Current_k__BackingField;
				if (pWVar7 == null) {
		LAB_0283033c:
					ThrowNullReferenceException();
				}
				pUVar3 = UnityEngine_Component.get_transform(pWVar7);
				y = UnityEngine_Component.get_transform(this);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pMVar4 = 0x0;
				bVar2 = UnityEngine_Object.op_Inequality(pUVar3,y);
				if (!bVar2) {
					Wardraft_Maps_MapBreakables.BreakGlassByBlast(this,e.position,e.itemId,pMVar4);
					method_00 = Wardraft_Maps_MapBreakables_TypeInfo;
					if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					fVar10 = Wardraft_Maps_MapBreakables.BlastRadius(method_00);
					uVar18 = (e.position).x;
					uVar19 = (e.position).y;
					fVar20 = (e.position).z;
					pWVar8 = this.cameras;
					if (pWVar8 == null) goto LAB_0283033c;
					if (0 < (int)pWVar8.Length) {
						uVar9 = 0;
						uVar5 = pWVar8.Length & 0xffffffff;
						pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar12 = (pUVar6.upVector).z;
						uVar14 = (pUVar6.upVector).x;
						uVar16 = (pUVar6.upVector).y;
						from.x = (float)uVar18 + (float)uVar14 * 0.15;
						do {
							c = pWVar8[uVar9];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(c,null);
							if (!bVar2) {
								if (c == null) goto LAB_0283033c;
								if (c._Broken_k__BackingField == false) {
									pUVar3 = c.view;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
									if (!bVar2) {
										if (c.view == null) goto LAB_0283033c;
										UVar21 = UnityEngine_Transform.get_position(c.view);
										fVar11 = UVar21.x - (e.position).x;
										fVar13 = UVar21.y - (e.position).y;
										fVar15 = UVar21.z - (e.position).z;
										if (fVar11 * fVar11 + fVar13 * fVar13 + fVar15 * fVar15 <= fVar10 * fVar10) {
											pUVar3 = UnityEngine_Component.get_transform(c);
											pMVar4 = extraout_x1;
											if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo);
												pMVar4 = extraout_x1_00;
											}
											from.y = (float)uVar19 + (float)uVar16 * 0.15;
											from.z = fVar20 + fVar12 * 0.15;
											bVar2 = Wardraft_Maps_MapBreakables.Sees(from,UVar21,pUVar3,pMVar4);
											if (bVar2) {
												fVar11 = (e.position).x;
												fVar13 = (e.position).y;
												fVar15 = (e.position).z;
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar11 = UVar21.x - fVar11;
												fVar13 = UVar21.y - fVar13;
												fVar15 = UVar21.z - fVar15;
												fVar17 = SQRT(fVar15 * fVar15 + fVar11 * fVar11 + fVar13 * fVar13);
												if (fVar17 <= 1e-05) {
													pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar11 = (pUVar6.zeroVector).x;
													fVar13 = (pUVar6.zeroVector).y;
													fVar15 = (pUVar6.zeroVector).z;
												}
												else {
													fVar11 = fVar11 / fVar17;
													fVar13 = fVar13 / fVar17;
													fVar15 = fVar15 / fVar17;
												}
												UVar21.y = fVar13;
												UVar21.x = fVar11;
												UVar21.z = fVar15;
												Wardraft_Maps_MapBreakables.BreakCameraLocal(this,c,UVar21,3,in_x3);
											}
										}
									}
								}
							}
							uVar1 = (uint)pWVar8.Length;
							uVar5 = (ulong)uVar1;
							uVar9 = uVar9 + 1;
						} while ((long)uVar9 < (long)(int)uVar1);
					}
				}
			}
		}
		return;
	}

	private void SendGlass(GlassBreakRecord[] recs)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		bool bVar4;
		VirtualInvokeData *pVVar5;
		Wardraft_Maps_MapEvents_c *pWVar6;
		System_Byte_array *pSVar7;
		MethodInfo *in_x3;
		Wardraft_Maps_IMapEventTransport_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Maps_IMapEventTransport_o *pWVar11;
		ulong uVar12;
		Wardraft_Maps_GlassBreakRecord_o *pWVar13;
		Wardraft_Maps_GlassBreakRecord_o WStack_60;

		pWVar6 = Wardraft_Maps_MapEvents_TypeInfo;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			pWVar6 = func_0x02600b6c();
		}
		bVar4 = Wardraft_Maps_MapEvents.get_Online(pWVar6);
		if (!bVar4) {
			return;
		}
		if (((this.writer != null) && (Wardraft_Network_Items_NetWriter.Clear(this.writer), recs != null)) && (this.writer != null)) {
			Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)recs.Length);
			if (0 < (int)recs.Length) {
				uVar12 = 0;
				uVar9 = recs.Length & 0xffffffff;
				pWVar13 = recs.m_Items;
				do {
					WStack_60.timeMs = pWVar13.timeMs;
					WStack_60.actor = pWVar13.actor;
					WStack_60.impact = pWVar13.impact;
					WStack_60.id = pWVar13.id;
					WStack_60.cause = pWVar13.cause;
					WStack_60._5_3_ = *(undefined3 *)&pWVar13.field_0x5;
					WStack_60._24_8_ = *(undefined8 *)&(pWVar13.vec).z;
					WStack_60.vec.x = (pWVar13.vec).x;
					WStack_60.vec.y = (pWVar13.vec).y;
					Wardraft_Maps_MapBreakables.WriteGlass(this,&WStack_60,false,in_x3);
					uVar2 = (uint)recs.Length;
					uVar9 = (ulong)uVar2;
					uVar12 = uVar12 + 1;
					pWVar13 = pWVar13 + 1;
				} while ((long)uVar12 < (long)(int)uVar2);
			}
			if (this.writer != null) {
				pSVar7 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
				}
				pWVar6 = Wardraft_Maps_MapEvents_TypeInfo;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					pWVar6 = func_0x02600b6c();
				}
				bVar4 = Wardraft_Maps_MapEvents.get_Online(pWVar6);
				if (!bVar4) {
					return;
				}
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Maps_MapEvents._Sent_k__BackingField;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar11 = Wardraft_Maps_MapEvents.Transport;
				Wardraft_Maps_MapEvents._Sent_k__BackingField = iVar1 + 1;
				pWVar8 = pWVar11.klass;
				uVar3._0_1_ = (pWVar8._2).rank;
				uVar3._1_1_ = (pWVar8._2).minimumAlignment;
				uVar12 = (ulong)uVar3;
				if (uVar12 != 0) {
					piVar10 = &((pWVar8._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
							pVVar5 = pWVar8.vtable + (*piVar10 + 4);
							goto LAB_0282c8b8;
						}
						uVar12 = uVar12 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar12 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Maps_IMapEventTransport_TypeInfo,4);
		LAB_0282c8b8:
				(*pVVar5.methodPtr)(pWVar11,0xab,pSVar7,0,pVVar5.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void WriteGlass(GlassBreakRecord r, bool withActor)
	{
		int iVar1;
		uint uVar2;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		System_Byte_array *pSVar3;

		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.UShort(this.writer,(short)r.id);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Byte(this.writer,r.cause);
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Float(this.writer,(r.impact).x);
					if (this.writer != null) {
						Wardraft_Network_Items_NetWriter.Float(this.writer,(r.impact).y);
						if (this.writer != null) {
							Wardraft_Network_Items_NetWriter.Vector3(this.writer,r.vec);
							if (this.writer != null) {
								Wardraft_Network_Items_NetWriter.UShort(this.writer,(short)r.seed);
								if (this.writer != null) {
									Wardraft_Network_Items_NetWriter.Int(this.writer,r.timeMs);
									if (!withActor) {
										return;
									}
									__this_00 = this.writer;
									if (__this_00 != null) {
										iVar1 = r.actor;
										Wardraft_Network_Items_NetWriter.Ensure(__this_00,4);
										uVar2 = __this_00._Length_k__BackingField;
										pSVar3 = __this_00.buffer;
										__this_00._Length_k__BackingField = uVar2 + 1;
										if (pSVar3 != null) {
											if (uVar2 < (uint)pSVar3.Length) {
												pSVar3[(int)uVar2] = (byte)iVar1;
												uVar2 = __this_00._Length_k__BackingField;
												pSVar3 = __this_00.buffer;
												__this_00._Length_k__BackingField = uVar2 + 1;
												if (pSVar3 == null) goto LAB_0278cdcc;
												if (uVar2 < (uint)pSVar3.Length) {
													pSVar3[(int)uVar2] = (byte)((uint)iVar1 >> 8);
													uVar2 = __this_00._Length_k__BackingField;
													pSVar3 = __this_00.buffer;
													__this_00._Length_k__BackingField = uVar2 + 1;
													if (pSVar3 == null) goto LAB_0278cdcc;
													if (uVar2 < (uint)pSVar3.Length) {
														pSVar3[(int)uVar2] = (byte)((uint)iVar1 >> 0x10);
														uVar2 = __this_00._Length_k__BackingField;
														pSVar3 = __this_00.buffer;
														__this_00._Length_k__BackingField = uVar2 + 1;
														if (pSVar3 == null) goto LAB_0278cdcc;
														if (uVar2 < (uint)pSVar3.Length) {
															pSVar3[(int)uVar2] = (byte)((uint)iVar1 >> 0x18);
															return;
														}
													}
												}
											}
											ThrowIndexOutOfRangeException();
										}
		LAB_0278cdcc:
										ThrowNullReferenceException();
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

	private static GlassBreakRecord ReadGlass(ref NetReader rd, bool withActor, int sender)
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		int iVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		uVar2 = Wardraft_Network_Items_NetReader.UShort(rd);
		bVar1 = Wardraft_Network_Items_NetReader.Byte(rd);
		fVar5 = Wardraft_Network_Items_NetReader.Float(rd);
		fVar6 = Wardraft_Network_Items_NetReader.Float(rd);
		UVar7 = Wardraft_Network_Items_NetReader.Vector3(rd);
		uVar3 = Wardraft_Network_Items_NetReader.UShort(rd);
		iVar4 = Wardraft_Network_Items_NetReader.Int(rd);
		if (withActor) {
			sender = Wardraft_Network_Items_NetReader.Int(rd);
		}
		__return_storage_ptr__.id = (uint)uVar2;
		__return_storage_ptr__.cause = bVar1;
		(__return_storage_ptr__.impact).x = fVar5;
		(__return_storage_ptr__.impact).y = fVar6;
		(__return_storage_ptr__.vec).x = UVar7.x;
		(__return_storage_ptr__.vec).y = UVar7.y;
		(__return_storage_ptr__.vec).z = UVar7.z;
		__return_storage_ptr__.field_0x7 = 0;
		*(undefined2 *)&__return_storage_ptr__.field_0x5 = 0;
		__return_storage_ptr__.seed = (uint)uVar3;
		__return_storage_ptr__.timeMs = iVar4;
		__return_storage_ptr__.actor = sender;
		return;
	}

	private void SendCamera(CctvCamera c, BreakCause cause, Vector3 dir, int target = 0)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		VirtualInvokeData *pVVar4;
		Wardraft_Maps_MapEvents_c *pWVar5;
		System_Byte_array *pSVar6;
		MethodInfo *pMVar7;
		MethodInfo *method_00;
		Wardraft_Maps_IMapEventTransport_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Maps_IMapEventTransport_o *pWVar11;

		pMVar7 = (ulong)(uint)target;
		method_00 = pMVar7;
		pWVar5 = Wardraft_Maps_MapEvents_TypeInfo;
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			pWVar5 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Maps_MapEvents.get_Online(pWVar5);
		if (!bVar3) {
			return;
		}
		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.writer);
			Wardraft_Maps_MapBreakables.WriteCamera(this,c,cause,dir,method_00);
			if (this.writer != null) {
				pSVar6 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
				}
				pWVar5 = Wardraft_Maps_MapEvents_TypeInfo;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				bVar3 = Wardraft_Maps_MapEvents.get_Online(pWVar5);
				if (!bVar3) {
					return;
				}
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Maps_MapEvents._Sent_k__BackingField;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar11 = Wardraft_Maps_MapEvents.Transport;
				Wardraft_Maps_MapEvents._Sent_k__BackingField = iVar1 + 1;
				pWVar8 = pWVar11.klass;
				uVar2._0_1_ = (pWVar8._2).rank;
				uVar2._1_1_ = (pWVar8._2).minimumAlignment;
				uVar9 = (ulong)uVar2;
				if (uVar9 != 0) {
					piVar10 = &((pWVar8._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Maps_IMapEventTransport_TypeInfo) {
							pVVar4 = pWVar8.vtable + (*piVar10 + 4);
							goto LAB_0282c8b8;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Maps_IMapEventTransport_TypeInfo,4);
		LAB_0282c8b8:
				(*pVVar4.methodPtr)(pWVar11,0xac,pSVar6,pMVar7,pVVar4.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void WriteCamera(CctvCamera c, BreakCause cause, Vector3 dir)
	{
		uint uVar1;
		short sVar2;
		Wardraft_Network_Items_NetWriter_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		undefined8 extraout_x1;
		undefined8 uVar3;
		MethodInfo *method_03;
		UnityEngine_Vector3_StaticFields *pUVar4;
		System_Byte_array *pSVar5;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		undefined1 auVar10 [16];

		fVar8 = dir.z;
		fVar7 = dir.y;
		fVar6 = dir.x;
		if ((c != null) && (this.writer != null)) {
			Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)c.id);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Bool(this.writer,c._Broken_k__BackingField);
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Int(this.writer,c._BrokenAtMs_k__BackingField);
					if (this.writer != null) {
						Wardraft_Network_Items_NetWriter.UShort(this.writer,(short)c._Seed_k__BackingField);
						if (this.writer != null) {
							method_03 = 0x0;
							Wardraft_Network_Items_NetWriter.Byte(this.writer,cause);
							__this_00 = this.writer;
							fVar9 = fVar8 * fVar8 + fVar6 * fVar6 + fVar7 * fVar7;
							if (fVar9 <= 1e-06) {
								pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar6 = (pUVar4.downVector).x;
								fVar7 = (pUVar4.downVector).y;
								fVar8 = (pUVar4.downVector).z;
							}
							else {
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar9 = SQRT(fVar9);
								if (fVar9 <= 1e-05) {
									pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar6 = (pUVar4.zeroVector).x;
									fVar7 = (pUVar4.zeroVector).y;
									fVar8 = (pUVar4.zeroVector).z;
								}
								else {
									fVar6 = fVar6 / fVar9;
									fVar7 = fVar7 / fVar9;
									fVar8 = fVar8 / fVar9;
								}
							}
							if (__this_00 != null) {
								uVar3 = 0;
								fVar9 = fVar8 * fVar8 + fVar6 * fVar6 + fVar7 * fVar7;
								if (fVar9 <= 1e-08) {
									method_00 = __this_00;
									pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar6 = (pUVar4.forwardVector).x;
									fVar7 = (pUVar4.forwardVector).y;
									fVar8 = (pUVar4.forwardVector).z;
								}
								else {
									auVar10._8_8_ = uVar3;
									auVar10._0_8_ = System_Math_TypeInfo;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										auVar10 = func_0x02600b6c();
									}
									method_00 = auVar10._0_8_;
									fVar9 = SQRT(fVar9);
									if (fVar9 <= 1e-05) {
										pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar6 = (pUVar4.zeroVector).x;
										fVar7 = (pUVar4.zeroVector).y;
										fVar8 = (pUVar4.zeroVector).z;
									}
									else {
										fVar6 = fVar6 / fVar9;
										fVar7 = fVar7 / fVar9;
										fVar8 = fVar8 / fVar9;
									}
								}
								sVar2 = Wardraft_Network_Items_NetWriter.ToShort(fVar6,method_00);
								Wardraft_Network_Items_NetWriter.UShort(__this_00,sVar2,method_03);
								sVar2 = Wardraft_Network_Items_NetWriter.ToShort(fVar7,method_01);
								Wardraft_Network_Items_NetWriter.UShort(__this_00,sVar2,method_03);
								sVar2 = Wardraft_Network_Items_NetWriter.ToShort(fVar8,method_02);
								Wardraft_Network_Items_NetWriter.Ensure(__this_00,2,method_03);
								uVar1 = __this_00._Length_k__BackingField;
								pSVar5 = __this_00.buffer;
								__this_00._Length_k__BackingField = uVar1 + 1;
								if (pSVar5 != null) {
									if (uVar1 < (uint)pSVar5.Length) {
										pSVar5[(int)uVar1] = (byte)sVar2;
										uVar1 = __this_00._Length_k__BackingField;
										pSVar5 = __this_00.buffer;
										__this_00._Length_k__BackingField = uVar1 + 1;
										if (pSVar5 == null) goto LAB_0278ccf0;
										if (uVar1 < (uint)pSVar5.Length) {
											pSVar5[(int)uVar1] = (byte)((ushort)sVar2 >> 8);
											return;
										}
									}
									ThrowIndexOutOfRangeException();
								}
		LAB_0278ccf0:
								ThrowNullReferenceException();
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void ReadCamera(ref NetReader rd, bool snapshot)
	{
		int iVar1;
		undefined1 auVar2 [12];
		byte bVar3;
		bool bVar4;
		bool bVar5;
		ushort uVar6;
		int iVar7;
		int iVar9;
		MethodInfo *method_00;
		System_Random_o *__this_00;
		UnityEngine_ParticleSystem_o *__this_01;
		System_Object_array *pSVar10;
		Wardraft_Maps_CctvSettings_o *pWVar11;
		Wardraft_Maps_MapEvents_c *pWVar12;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *pMVar13;
		ulong uVar14;
		UnityEngine_Vector3_StaticFields *pUVar15;
		Wardraft_Maps_CctvCamera_array *pWVar16;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Object_o *pUVar17;
		Wardraft_Maps_CctvCamera_o *pWVar18;
		uint uVar19;
		uint item;
		UnityEngine_Transform_o *pUVar20;
		UnityEngine_GameObject_array *pUVar21;
		UnityEngine_Collider_array *pUVar22;
		ulong uVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		double dVar27;
		double dVar28;
		float fVar31;
		float fVar32;
		undefined8 uVar33;
		float fVar34;
		float fVar35;
		undefined4 uVar36;
		float fVar37;
		undefined4 uVar39;
		double dVar38;
		float fVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Quaternion_o UVar42;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_78;
		uint uVar8;
		float fVar29;
		float fVar30;

		bVar3 = Wardraft_Network_Items_NetReader.Byte(rd);
		bVar4 = Wardraft_Network_Items_NetReader.Bool(rd);
		iVar7 = Wardraft_Network_Items_NetReader.Int(rd);
		uVar6 = Wardraft_Network_Items_NetReader.UShort(rd);
		uVar8 = (uint)uVar6;
		Wardraft_Network_Items_NetReader.Byte(rd);
		UVar41 = Wardraft_Network_Items_NetReader.Direction(rd);
		fVar31 = UVar41.z;
		fVar26 = UVar41.y;
		fVar25 = UVar41.x;
		if (rd.failed != false) {
			return;
		}
		pWVar16 = this.cameras;
		if (pWVar16 == null) goto LAB_02830a88;
		uVar19 = (uint)pWVar16.Length;
		item = (uint)bVar3;
		if ((int)uVar19 <= (int)(uint)bVar3) {
			return;
		}
		if (uVar19 <= bVar3) {
		LAB_02830a8c:
			ThrowIndexOutOfRangeException();
		}
		pWVar18 = pWVar16[item];
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pWVar18,null);
		if (bVar5) {
			return;
		}
		pWVar16 = this.cameras;
		if (pWVar16 == null) goto LAB_02830a88;
		if ((uint)pWVar16.Length <= item) goto LAB_02830a8c;
		pWVar18 = pWVar16[item];
		pWVar11 = Wardraft_Maps_CctvSettings.get_Active();
		if (bVar4) {
			if (pWVar11 == null) goto LAB_02830a88;
			if (pWVar11.repairMode == 0) {
				pWVar12 = Wardraft_Maps_MapEvents_TypeInfo;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					pWVar12 = func_0x02600b6c();
				}
				iVar9 = Wardraft_Maps_MapEvents.get_NowMs(pWVar12);
				fVar37 = pWVar11.repairSeconds;
				fVar37 = fVar37 * 1000.0;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar38 = (double)fVar37;
				dVar28 = (double)func_0x05699b50(dVar38,&UStack_78);
				if (0.0 <= fVar37) {
					if (dVar28 == 0.5) {
						dVar28 = 1.0;
						goto LAB_02830970;
					}
					UStack_78.m_ParticleSystem = (long)(dVar38 + 0.5);
				}
				else if (dVar28 == -0.5) {
					dVar28 = -1.0;
		LAB_02830970:
					if (((long)(double)UStack_78.m_ParticleSystem & 1U) != 0) {
						UStack_78.m_ParticleSystem = (UStack_78.m_ParticleSystem + dVar28);
					}
				}
				else {
					UStack_78.m_ParticleSystem = (long)(dVar38 + -0.5);
				}
				iVar1 = -0x80000000;
				if ((double)UStack_78.m_ParticleSystem != INFINITY) {
					iVar1 = (int)(double)UStack_78.m_ParticleSystem;
				}
				if (iVar1 + iVar7 <= iVar9) {
					return;
				}
			}
			if (snapshot) {
				bVar4 = false;
			}
			else {
				pWVar12 = Wardraft_Maps_MapEvents_TypeInfo;
				if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
					pWVar12 = func_0x02600b6c();
				}
				iVar9 = Wardraft_Maps_MapEvents.get_NowMs(pWVar12);
				bVar4 = iVar9 - iVar7 < 2000;
			}
			if (this.predictedCams == null) {
		LAB_02830a88:
				ThrowNullReferenceException();
			}
			bVar5 = System_Collections_Generic_HashSet<int>.Remove(this.predictedCams,item, Method_System_Collections_Generic_HashSet<int>_Remove__);
			if (bVar5) {
				if (pWVar18 == null) goto LAB_02830a88;
				if ((pWVar18._Broken_k__BackingField != false) && (pWVar18._Seed_k__BackingField == (uint)uVar6)) {
					pWVar18._BrokenAtMs_k__BackingField = iVar7;
					this._Confirmed_k__BackingField = this._Confirmed_k__BackingField + 1;
					return;
				}
			}
			else if (pWVar18 == null) goto LAB_02830a88;
			pMVar13 = 0x1;
		}
		else {
			if (pWVar18 == null) goto LAB_02830a88;
			if (pWVar18._Broken_k__BackingField == false) {
				return;
			}
			bVar4 = true;
			pMVar13 = 0x0;
			iVar7 = 0;
			uVar8 = 0;
			pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar25 = (pUVar15.zeroVector).x;
			fVar26 = (pUVar15.zeroVector).y;
			fVar31 = (pUVar15.zeroVector).z;
		}
		method_01 = pMVar13;
		UStack_78.m_ParticleSystem = 0x0;
		Wardraft_Maps_CctvCamera.Init(pWVar18,method_01);
		uVar19 = (uint)pMVar13;
		if ((pWVar18._Broken_k__BackingField != false) == uVar19) {
			if (uVar19 == 0) {
				return;
			}
			if (pWVar18._BrokenAtMs_k__BackingField == iVar7) {
				return;
			}
		}
		pWVar18._BrokenAtMs_k__BackingField = iVar7;
		pWVar18._Seed_k__BackingField = uVar8;
		pWVar18._Broken_k__BackingField = SUB81(pMVar13,0);
		(pWVar18._HitDir_k__BackingField).x = fVar25;
		(pWVar18._HitDir_k__BackingField).y = fVar26;
		(pWVar18._HitDir_k__BackingField).z = fVar31;
		pWVar11 = Wardraft_Maps_CctvSettings.get_Active(method_00);
		if (uVar19 == 0) {
			pWVar18.swinging = false;
			pWVar18.falling = false;
			pWVar18._Repairs_k__BackingField = pWVar18._Repairs_k__BackingField + 1;
			Wardraft_Maps_CctvCamera.ResetFront(pWVar18,method_02);
			pUVar17 = pWVar18.broken;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar17,null);
			if (bVar4) {
				if (pWVar18.broken == null) goto LAB_02821cf8;
				UnityEngine_GameObject.SetActive(pWVar18.broken,false);
			}
			pUVar21 = pWVar18.intact;
			if (pUVar21 != null) {
				if (0 < (int)pUVar21.Length) {
					uVar23 = 0;
					uVar14 = pUVar21.Length & 0xffffffff;
					do {
						if (uVar14 <= uVar23) goto LAB_02821cf4;
						pUVar17 = pUVar21[uVar23];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar17,null);
						if (bVar4) {
							if (pUVar17 == null) goto LAB_02821cf8;
							UnityEngine_GameObject.SetActive(pUVar17,true);
						}
						uVar8 = (uint)pUVar21.Length;
						uVar14 = (ulong)uVar8;
						uVar23 = uVar23 + 1;
					} while ((long)uVar23 < (long)(int)uVar8);
				}
				pUVar22 = pWVar18.intactCols;
				if (pUVar22 != null) {
					if (0 < (int)pUVar22.Length) {
						uVar23 = 0;
						uVar14 = pUVar22.Length & 0xffffffff;
						do {
							if (uVar14 <= uVar23) goto LAB_02821cf4;
							pUVar17 = pUVar22[uVar23];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar17,null);
							if (bVar4) {
								if (pUVar17 == null) goto LAB_02821cf8;
								UnityEngine_Collider.set_enabled(pUVar17,true);
							}
							uVar8 = (uint)pUVar22.Length;
							uVar14 = (ulong)uVar8;
							uVar23 = uVar23 + 1;
						} while ((long)uVar23 < (long)(int)uVar8);
					}
					pUVar17 = pWVar18.smoke;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar17,null);
					if (bVar4) {
						if (pWVar18.smoke == null) goto LAB_02821cf8;
						UnityEngine_ParticleSystem.Stop(pWVar18.smoke,true,1);
					}
					pUVar17 = pWVar18.sizzle;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar17,null);
					if (bVar4) {
						if (pWVar18.sizzle == null) goto LAB_02821cf8;
						UnityEngine_AudioSource.Stop(pWVar18.sizzle);
					}
					pWVar18.sizzleUntil = 0.0;
					return;
				}
			}
			goto LAB_02821cf8;
		}
		pWVar18._Breaks_k__BackingField = pWVar18._Breaks_k__BackingField + 1;
		pUVar20 = pWVar18.pan;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar20,null);
		if ((bVar5) && (fVar37 = pWVar18.panAmplitude, 0.0 < fVar37)) {
			fVar24 = 0.0;
			if ((0.0 < fVar37) && (fVar24 = 0.0, 0.1 < pWVar18.panPeriod)) {
				dVar28 = (double)FUN_05699bd0(((double)iVar7 / 1000.0) / (double)pWVar18.panPeriod + (double)pWVar18.panPhase,0x3ff0000000000000);
				fVar24 = (float)func_0x05699af0((float)dVar28 * 3.1415927 + (float)dVar28 * 3.1415927);
				fVar24 = fVar37 * fVar24;
			}
			pUVar20 = pWVar18.pan;
			fVar32 = (pWVar18.panBase).x;
			fVar35 = (pWVar18.panBase).y;
			fVar34 = (pWVar18.panBase).z;
			fVar40 = (pWVar18.panBase).w;
			pWVar18._PanYaw_k__BackingField = fVar24;
			auVar2._4_8_ = 0;
			auVar2._0_4_ = fVar24 * 0.017453292;
			UVar42 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
			fVar30 = UVar42.w;
			fVar29 = UVar42.z;
			fVar24 = UVar42.y;
			fVar37 = UVar42.x;
			if (pUVar20 == null) goto LAB_02821cf8;
			UVar42.w = ((fVar40 * fVar30 - fVar32 * fVar37) - fVar35 * fVar24) - fVar34 * fVar29;
			UVar42.z = (fVar32 * fVar24 + fVar40 * fVar29 + fVar34 * fVar30) - fVar35 * fVar37;
			UVar42.y = (fVar34 * fVar37 + fVar40 * fVar24 + fVar35 * fVar30) - fVar32 * fVar29;
			UVar42.x = (fVar35 * fVar29 + fVar40 * fVar37 + fVar32 * fVar30) - fVar34 * fVar24;
			UnityEngine_Transform.set_localRotation(pUVar20,UVar42);
		}
		pUVar21 = pWVar18.intact;
		if (pUVar21 == null) goto LAB_02821cf8;
		if (0 < (int)pUVar21.Length) {
			uVar23 = 0;
			uVar14 = pUVar21.Length & 0xffffffff;
			do {
				if (uVar14 <= uVar23) goto LAB_02821cf4;
				pUVar17 = pUVar21[uVar23];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
				if (bVar5) {
					if (pUVar17 == null) goto LAB_02821cf8;
					UnityEngine_GameObject.SetActive(pUVar17,false);
				}
				uVar19 = (uint)pUVar21.Length;
				uVar14 = (ulong)uVar19;
				uVar23 = uVar23 + 1;
			} while ((long)uVar23 < (long)(int)uVar19);
		}
		pUVar22 = pWVar18.intactCols;
		if (pUVar22 == null) goto LAB_02821cf8;
		if (0 < (int)pUVar22.Length) {
			uVar23 = 0;
			uVar14 = pUVar22.Length & 0xffffffff;
			do {
				if (uVar14 <= uVar23) goto LAB_02821cf4;
				pUVar17 = pUVar22[uVar23];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
				if (bVar5) {
					if (pUVar17 == null) goto LAB_02821cf8;
					UnityEngine_Collider.set_enabled(pUVar17,false);
				}
				uVar19 = (uint)pUVar22.Length;
				uVar14 = (ulong)uVar19;
				uVar23 = uVar23 + 1;
			} while ((long)uVar23 < (long)(int)uVar19);
		}
		pUVar17 = pWVar18.broken;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
		if (bVar5) {
			if (pWVar18.broken == null) goto LAB_02821cf8;
			UnityEngine_GameObject.SetActive(pWVar18.broken,true);
		}
		pUVar17 = pWVar18.led;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
		if (bVar5) {
			if (pWVar18.led == null) goto LAB_02821cf8;
			UnityEngine_Renderer.set_enabled(pWVar18.led,false);
		}
		pUVar17 = pWVar18.ledGlow;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
		if (bVar5) {
			if (pWVar18.ledGlow == null) goto LAB_02821cf8;
			UnityEngine_Renderer.set_enabled(pWVar18.ledGlow,false);
		}
		__this_00 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_00,uVar8);
		if (__this_00 == null) goto LAB_02821cf8;
		iVar7 = (*(__this_00.klass.vtable)._7_Next.methodPtr) (__this_00,3,(__this_00.klass.vtable)._7_Next.method);
		pWVar18._FrontFell_k__BackingField = iVar7 == 0;
		dVar28 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		fVar37 = -1.0;
		if (0.5 <= dVar28) {
			fVar37 = 1.0;
		}
		pWVar18.swingDir = fVar37;
		dVar28 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		pWVar18.swingTarget = (float)dVar28 * 18.0 + 96.0;
		dVar28 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
		pWVar18.swingAmp = (float)dVar28 * 20.0 + 35.0;
		Wardraft_Maps_CctvCamera.ResetFront(pWVar18,method_03);
		pUVar17 = pWVar18.cable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
		pMVar13 = extraout_x1_00;
		if (bVar5) {
			if (pWVar18.cable == null) goto LAB_02821cf8;
			UnityEngine_GameObject.SetActive(pWVar18.cable,pWVar18._FrontFell_k__BackingField == false);
			pMVar13 = extraout_x1_01;
		}
		if (pWVar18._FrontFell_k__BackingField == false) {
		LAB_02821964:
			fVar25 = 0.0;
			pWVar18.swingT = 0.0;
			pWVar18.swinging = bVar4;
			if (!bVar4) {
				fVar25 = pWVar18.swingTarget;
			}
			Wardraft_Maps_CctvCamera.SetHinge(pWVar18,fVar25,pMVar13);
		}
		else {
			pUVar20 = pWVar18.frontHalf;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar20,null);
			pMVar13 = extraout_x1_02;
			if (!bVar5) goto LAB_02821964;
			fVar37 = fVar31 * fVar31 + fVar25 * fVar25 + fVar26 * fVar26;
			if (fVar37 <= 0.0001) {
				pUVar20 = UnityEngine_Component.get_transform(pWVar18);
				if (pUVar20 == null) goto LAB_02821cf8;
				UVar41 = UnityEngine_Transform.get_forward(pUVar20);
				fVar31 = -UVar41.z;
				uVar33 = CONCAT44(-UVar41.y,-UVar41.x);
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar37 = SQRT(fVar37);
				if (fVar37 <= 1e-05) {
					pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar33._0_4_ = (pUVar15.zeroVector).x;
					uVar33._4_4_ = (pUVar15.zeroVector).y;
					fVar31 = (pUVar15.zeroVector).z;
				}
				else {
					fVar31 = fVar31 / fVar37;
					uVar33 = CONCAT44(fVar26 / fVar37,fVar25 / fVar37);
				}
			}
			dVar28 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			fVar25 = (float)dVar28 * 0.8 + 0.6;
			pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar36 = (pUVar15.upVector).x;
			uVar39 = (pUVar15.upVector).y;
			fVar37 = (pUVar15.upVector).z;
			dVar28 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			fVar26 = (float)dVar28 * 0.6 + 0.4;
			(pWVar18.fallV).x = (float)uVar33 * fVar25 + (float)uVar36 * fVar26;
			(pWVar18.fallV).y = (float)((ulong)uVar33 >> 0x20) * fVar25 + (float)uVar39 * fVar26;
			(pWVar18.fallV).z = fVar31 * fVar25 + fVar37 * fVar26;
			dVar28 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			dVar38 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			dVar27 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
			uVar33 = NEON_fmov(0x41400000,4);
			(pWVar18.fallW).x = ((float)dVar28 + -0.5) * (float)uVar33;
			(pWVar18.fallW).y = ((float)dVar38 + -0.5) * (float)((ulong)uVar33 >> 0x20);
			(pWVar18.fallW).z = ((float)dVar27 + -0.5) * 12.0;
			__this_02 = pWVar18.frontHalf;
			pWVar18.fallT = 0.0;
			pUVar20 = UnityEngine_Component.get_transform(pWVar18);
			if (__this_02 == null) goto LAB_02821cf8;
			UnityEngine_Transform.SetParent(__this_02,pUVar20,true);
			if ((pWVar18.frontHalf == null) || (pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(pWVar18.frontHalf,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar10 == null)) goto LAB_02821cf8;
			uVar8 = (uint)pSVar10.Length;
			pMVar13 = extraout_x1_06;
			if (0 < (int)uVar8) {
				uVar19 = 0;
				do {
					if (uVar8 <= uVar19) {
		LAB_02821cf4:
						ThrowIndexOutOfRangeException();
					}
					if (pSVar10[(int)uVar19] == null) goto LAB_02821cf8;
					UnityEngine_Collider.set_enabled(pSVar10[(int)uVar19],false);
					uVar8 = (uint)pSVar10.Length;
					uVar19 = uVar19 + 1;
					pMVar13 = extraout_x1_07;
				} while ((int)uVar19 < (int)uVar8);
			}
			pWVar18.falling = true;
			if (!bVar4) {
				iVar7 = 300;
				do {
					Wardraft_Maps_CctvCamera.StepFall(pWVar18,0.022222223,pMVar13);
					iVar7 = iVar7 + -1;
					if (iVar7 == 0) break;
					pMVar13 = extraout_x1_08;
				} while (pWVar18.falling != false);
			}
		}
		fVar25 = UnityEngine_Time.get_time();
		if (pWVar11 != null) {
			fVar26 = UnityEngine_Random.Range((pWVar11.sparkInterval).x,(pWVar11.sparkInterval).y);
			pWVar18.nextSpark = fVar25 + fVar26;
			pUVar17 = pWVar18.smoke;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
			pMVar13 = extraout_x1_03;
			if (!bVar5) {
		joined_r0x02821a28:
				if (bVar4) {
					UVar41 = Wardraft_Maps_CctvCamera.get_SparkAt(pWVar18,pMVar13);
					pMVar13 = 0x0;
					Wardraft_Audio_SfxPool.Play(pWVar11.breakSound,UVar41,1.0,5);
					pWVar18._SparkBursts_k__BackingField = pWVar18._SparkBursts_k__BackingField + 1;
					fVar25 = UnityEngine_Time.get_time();
					pWVar18.nextSpark = fVar25 + 0.25;
					Wardraft_Maps_CctvCamera.StartSizzle(pWVar18,pWVar11,UVar41,pMVar13);
				}
				return;
			}
			if (pWVar18.smoke != null) {
				UStack_78 = UnityEngine_ParticleSystem.get_emission(pWVar18.smoke);
				UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_a0,pWVar11.smokeRate);
				UStack_c0.m_CurveMin = UStack_a0.m_CurveMin;
				UStack_c0.m_Mode = UStack_a0.m_Mode;
				UStack_c0.m_CurveMultiplier = UStack_a0.m_CurveMultiplier;
				UStack_c0.m_ConstantMin = UStack_a0.m_ConstantMin;
				UStack_c0.m_ConstantMax = UStack_a0.m_ConstantMax;
				UStack_c0.m_CurveMax = UStack_a0.m_CurveMax;
				UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_78,&UStack_c0);
				__this_01 = pWVar18.smoke;
				if (__this_01 != null) {
					if (0.0 < pWVar11.smokeRate) {
						UnityEngine_ParticleSystem.Play(__this_01);
						pMVar13 = extraout_x1_04;
					}
					else {
						UnityEngine_ParticleSystem.Stop(__this_01);
						pMVar13 = extraout_x1_05;
					}
					goto joined_r0x02821a28;
				}
			}
		}
		LAB_02821cf8:
		ThrowNullReferenceException();
	}

	internal void OnMessage(int sender, MapEventCode code, byte[] payload)
	{
		undefined8 uVar1;
		undefined8 uVar2;
		bool bVar3;
		byte bVar4;
		ushort uVar5;
		uint uVar6;
		int iVar7;
		Wardraft_Maps_MapEvents_c *pWVar8;
		MethodInfo *method_00;
		System_Byte_array *method_01;
		Wardraft_Maps_GlassBreakRecord_o WStack_130;
		Wardraft_Maps_GlassBreakRecord_o WStack_100;
		Wardraft_Maps_GlassBreakRecord_o WStack_d0;
		Wardraft_Maps_GlassBreakRecord_o WStack_a0;
		undefined1 auStack_70 [32];
		Wardraft_Network_Items_NetReader_o WStack_50;

		method_01 = payload;
		method_00 = 0x0;
		WStack_50.data = 0x0;
		WStack_50.position = 0;
		WStack_50.failed = false;
		WStack_50._13_3_ = 0;
		WStack_a0.timeMs = 0;
		WStack_a0.actor = 0;
		WStack_a0.impact.x = 0.0;
		WStack_a0.impact.y = 0.0;
		WStack_a0.id = 0;
		WStack_a0.cause = 0;
		WStack_a0._5_3_ = 0;
		WStack_a0.vec.z = 0.0;
		WStack_a0.seed = 0;
		WStack_a0.vec.x = 0.0;
		WStack_a0.vec.y = 0.0;
		Wardraft_Network_Items_NetReader.ctor(&WStack_50,payload);
		switch(code) {
		case 0xab:
			bVar4 = Wardraft_Network_Items_NetReader.Byte(&WStack_50);
			uVar6 = (uint)bVar4;
			if (bVar4 != 0) {
				do {
					if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Maps_MapBreakables.ReadGlass(&WStack_d0,&WStack_50,false,sender,method_01);
					uVar1 = WStack_d0._32_8_;
					auStack_70._8_4_ = WStack_d0.impact.x;
					auStack_70._12_4_ = WStack_d0.impact.y;
					auStack_70._0_4_ = WStack_d0.id;
					auStack_70[4] = WStack_d0.cause;
					auStack_70._5_3_ = WStack_d0._5_3_;
					auStack_70._24_4_ = WStack_d0.vec.z;
					auStack_70._28_4_ = WStack_d0.seed;
					auStack_70._16_4_ = WStack_d0.vec.x;
					auStack_70._20_4_ = WStack_d0.vec.y;
					if (WStack_50.failed != false) {
						return;
					}
					pWVar8 = Wardraft_Maps_MapEvents_TypeInfo;
					if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
						pWVar8 = func_0x02600b6c();
					}
					iVar7 = Wardraft_Maps_MapEvents.get_NowMs(pWVar8);
					uVar2 = WStack_d0._32_8_;
					WStack_d0.timeMs = (int)uVar1;
					WStack_d0.actor = SUB84(uVar1,4);
					WStack_100.timeMs = WStack_d0.timeMs;
					WStack_100.actor = WStack_d0.actor;
					WStack_100.impact = WStack_d0.impact;
					WStack_100.id = WStack_d0.id;
					WStack_100.cause = WStack_d0.cause;
					WStack_100._5_3_ = WStack_d0._5_3_;
					WStack_100.vec.z = WStack_d0.vec.z;
					WStack_100.seed = WStack_d0.seed;
					WStack_100.vec.x = WStack_d0.vec.x;
					WStack_100.vec.y = WStack_d0.vec.y;
					WStack_d0._32_8_ = uVar2;
					Wardraft_Maps_MapBreakables.ReceiveGlass(this,&WStack_100,iVar7 - (int)uVar1 < 2000,method_01);
					uVar6 = uVar6 - 1;
				} while (uVar6 != 0);
			}
			break;
		case 0xac:
			Wardraft_Maps_MapBreakables.ReadCamera(this,&WStack_50,false,method_01);
			break;
		case 0xad:
			pWVar8 = Wardraft_Maps_MapEvents_TypeInfo;
			if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
				pWVar8 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Maps_MapEvents.get_IsMaster(pWVar8);
			if (bVar3) {
				Wardraft_Maps_MapBreakables.SendSnapshot(this,sender,method_00);
			}
			break;
		case 0xae:
			this._SnapshotReceived_k__BackingField = true;
			uVar5 = Wardraft_Network_Items_NetReader.UShort(&WStack_50);
			uVar6 = (uint)uVar5;
			if (uVar5 != 0) {
				do {
					if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Maps_MapBreakables.ReadGlass(&WStack_a0,&WStack_50,true,sender,method_01);
					if (WStack_50.failed != false) {
						return;
					}
					WStack_130.impact = WStack_a0.impact;
					WStack_130.id = WStack_a0.id;
					WStack_130.cause = WStack_a0.cause;
					WStack_130._5_3_ = WStack_a0._5_3_;
					WStack_130.vec.z = WStack_a0.vec.z;
					WStack_130.seed = WStack_a0.seed;
					WStack_130.vec.x = WStack_a0.vec.x;
					WStack_130.vec.y = WStack_a0.vec.y;
					WStack_130.timeMs = WStack_a0.timeMs;
					WStack_130.actor = WStack_a0.actor;
					Wardraft_Maps_MapBreakables.Apply(this,&WStack_130,false,method_01);
					uVar6 = uVar6 - 1;
				} while (uVar6 != 0);
			}
			bVar4 = Wardraft_Network_Items_NetReader.Byte(&WStack_50);
			uVar6 = (uint)bVar4;
			if (bVar4 != 0) {
				do {
					Wardraft_Maps_MapBreakables.ReadCamera(this,&WStack_50,true,method_01);
					uVar6 = uVar6 - 1;
				} while (uVar6 != 0);
			}
		}
		return;
	}

	private void ReceiveGlass(GlassBreakRecord r, bool live)
	{
		uint uVar1;
		uint uVar2;
		int key;
		bool bVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		Wardraft_Maps_BreakableGlass_array *pWVar8;
		System_Collections_Generic_Dictionary_int__ValueTuple_GlassBreakRecord__float___o *__this_00;
		Wardraft_Maps_BreakableGlass_o *pWVar9;
		float fVar10;
		undefined8 uVar11;
		Wardraft_Maps_GlassBreakRecord_o WStack_120;
		Wardraft_Maps_GlassBreakRecord_o WStack_f0;
		System_ValueTuple_GlassBreakRecord__float__o SStack_c0;
		Wardraft_Maps_GlassBreakRecord_o WStack_90;
		System_ValueTuple_GlassBreakRecord__float__o SStack_60;

		WStack_90.timeMs = 0;
		WStack_90.actor = 0;
		WStack_90.impact.x = 0.0;
		WStack_90.impact.y = 0.0;
		WStack_90.id = 0;
		WStack_90.cause = 0;
		WStack_90._5_3_ = 0;
		WStack_90.vec.z = 0.0;
		WStack_90.seed = 0;
		WStack_90.vec.x = 0.0;
		WStack_90.vec.y = 0.0;
		uVar1 = r.id;
		if (-1 < (int)uVar1) {
			pWVar8 = this.glass;
			if (pWVar8 == null) goto LAB_02830f8c;
			uVar2 = (uint)pWVar8.Length;
			if ((int)uVar2 <= (int)uVar1) {
				return;
			}
			if (uVar2 <= uVar1) {
		LAB_02830f90:
				ThrowIndexOutOfRangeException();
			}
			pWVar9 = pWVar8[uVar1];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar9,null);
			if (bVar3) {
				return;
			}
			pWVar8 = this.glass;
			if (pWVar8 == null) goto LAB_02830f8c;
			uVar1 = r.id;
			if ((uint)pWVar8.Length <= uVar1) goto LAB_02830f90;
			if (this.predictedGlass == null) goto LAB_02830f8c;
			pWVar9 = pWVar8[(int)uVar1];
			bVar3 = System_Collections_Generic_HashSet<int>.Remove(this.predictedGlass,uVar1, Method_System_Collections_Generic_HashSet<int>_Remove__);
			if (bVar3) {
				if (this.broken == null) goto LAB_02830f8c;
				method = Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_TryGetValue__;
				bVar3 = System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.TryGetValue(this.broken,r.id,&WStack_90,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_TryGetValue__);
				if (((bVar3) && (WStack_90.seed == r.seed)) && (r.cause != 3)) {
					uVar4 = r.timeMs;
					uVar6 = r.actor;
					SStack_c0.Item1.impact = r.impact;
					SStack_c0.Item1.id = r.id;
					SStack_c0.Item1.cause = r.cause;
					SStack_c0.Item1._5_3_ = *(undefined3 *)&r.field_0x5;
					uVar11 = *(undefined8 *)&(r.vec).z;
					SStack_c0.Item1.vec.x = (r.vec).x;
					SStack_c0.Item1.vec.y = (r.vec).y;
					SStack_c0.Item1.vec.z = (float)uVar11;
					SStack_c0.Item1.seed = (int)((ulong)uVar11 >> 0x20);
					SStack_c0.Item1.timeMs = uVar4;
					SStack_c0.Item1.actor = uVar6;
					if (this.broken != null)
					{
						SStack_60.Item1._0_8_ = SStack_c0.Item1._0_8_;
						SStack_60.Item1.impact = SStack_c0.Item1.impact;
						SStack_60.Item1.vec._0_8_ = SStack_c0.Item1.vec._0_8_;
						SStack_60.Item1.vec.z = SStack_c0.Item1.vec.z;
						SStack_60.Item1.seed = SStack_c0.Item1.seed;
						SStack_60.Item1.timeMs = uVar4;
						SStack_60.Item1.actor = uVar6;
						System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.set_Item(this.broken,r.id,&SStack_60.Item1,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_set_Item__);
						uVar5 = r.timeMs;
						uVar7 = r.actor;
						SStack_60.Item1.impact = r.impact;
						SStack_60.Item1.id = r.id;
						SStack_60.Item1.cause = r.cause;
						SStack_60.Item1._5_3_ = *(undefined3 *)&r.field_0x5;
						uVar11 = *(undefined8 *)&(r.vec).z;
						SStack_60.Item1.vec.x = (r.vec).x;
						SStack_60.Item1.vec.y = (r.vec).y;
						SStack_60.Item1.vec.z = (float)uVar11;
						SStack_60.Item1.seed = (int)((ulong)uVar11 >> 0x20);
						SStack_60.Item1.timeMs = uVar5;
						SStack_60.Item1.actor = uVar7;
						if (pWVar9 != null) {
							(pWVar9.record).timeMs = uVar5;
							(pWVar9.record).actor = uVar7;
							(pWVar9.record).impact = SStack_60.Item1.impact;
							(pWVar9.record).id = SStack_60.Item1.id;
							(pWVar9.record).cause = SStack_60.Item1.cause;
							*(undefined3 *)&(pWVar9.record).field_0x5 = SStack_60.Item1._5_3_;
							*(undefined8 *)&(pWVar9.record).vec.z = uVar11;
							(pWVar9.record).vec.x = SStack_60.Item1.vec.x;
							(pWVar9.record).vec.y = SStack_60.Item1.vec.y;
							this._Confirmed_k__BackingField = this._Confirmed_k__BackingField + 1;
							return;
						}
					}
					goto LAB_02830f8c;
				}
			}
			if ((live) && (r.cause == 2)) {
				if (pWVar9 == null) {
		LAB_02830f8c:
					ThrowNullReferenceException();
				}
				if (pWVar9._Broken_k__BackingField == false) {
					WStack_f0.timeMs = r.timeMs;
					WStack_f0.actor = r.actor;
					WStack_f0.impact = r.impact;
					WStack_f0.id = r.id;
					WStack_f0.cause = r.cause;
					WStack_f0._5_3_ = *(undefined3 *)&r.field_0x5;
					WStack_f0._24_8_ = *(undefined8 *)&(r.vec).z;
					WStack_f0.vec.x = (r.vec).x;
					WStack_f0.vec.y = (r.vec).y;
					__this_00 = this.heldGlass;
					key = r.id;
					fVar10 = UnityEngine_Time.get_time();
					SStack_c0.Item1.actor = 0;
					SStack_c0.Item2 = 0.0;
					SStack_c0.Item1.timeMs = 0;
					SStack_c0.Item1.impact.x = 0.0;
					SStack_c0.Item1.impact.y = 0.0;
					SStack_c0.Item1.id = 0;
					SStack_c0.Item1.cause = 0;
					SStack_c0.Item1._5_3_ = 0;
					SStack_c0.Item1.vec.z = 0.0;
					SStack_c0.Item1.seed = 0;
					SStack_c0.Item1.vec.x = 0.0;
					SStack_c0.Item1.vec.y = 0.0;
					SStack_60.Item1.impact = WStack_f0.impact;
					SStack_60.Item1.id = WStack_f0.id;
					SStack_60.Item1.cause = WStack_f0.cause;
					SStack_60.Item1._5_3_ = WStack_f0._5_3_;
					SStack_60.Item1.vec.z = WStack_f0.vec.z;
					SStack_60.Item1.seed = WStack_f0.seed;
					SStack_60.Item1.vec.x = WStack_f0.vec.x;
					SStack_60.Item1.vec.y = WStack_f0.vec.y;
					SStack_60.Item1.timeMs = WStack_f0.timeMs;
					SStack_60.Item1.actor = WStack_f0.actor;
					System_ValueTuple<GlassBreakRecord,_float>.ctor(&SStack_c0,&SStack_60.Item1,fVar10 + 0.6, Method_System_ValueTuple<GlassBreakRecord,_float>__ctor__);
					if (__this_00 != null) {
						SStack_60.Item1.impact = SStack_c0.Item1.impact;
						SStack_60.Item1.id = SStack_c0.Item1.id;
						SStack_60.Item1.cause = SStack_c0.Item1.cause;
						SStack_60.Item1._5_3_ = SStack_c0.Item1._5_3_;
						SStack_60.Item1.vec.z = SStack_c0.Item1.vec.z;
						SStack_60.Item1.vec.x = SStack_c0.Item1.vec.x;
						SStack_60.Item1.vec.y = SStack_c0.Item1.vec.y;
						SStack_60.Item1.actor = SStack_c0.Item1.actor;
						SStack_60.Item2 = SStack_c0.Item2;
						SStack_60.Item1.seed = SStack_c0.Item1.seed;
						SStack_60.Item1.timeMs = SStack_c0.Item1.timeMs;
						System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>.set_Item(__this_00,key,&SStack_60,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_set_Item__);
						return;
					}
					goto LAB_02830f8c;
				}
			}
			WStack_120.timeMs = r.timeMs;
			WStack_120.actor = r.actor;
			WStack_120.impact = r.impact;
			WStack_120.id = r.id;
			WStack_120.cause = r.cause;
			WStack_120._5_3_ = *(undefined3 *)&r.field_0x5;
			WStack_120._24_8_ = *(undefined8 *)&(r.vec).z;
			WStack_120.vec.x = (r.vec).x;
			WStack_120.vec.y = (r.vec).y;
			Wardraft_Maps_MapBreakables.Apply(this,&WStack_120,live,method);
		}
		return;
	}

	private void ReleaseHeldGlass()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		float fVar3;
		uint item;
		bool bVar4;
		int iVar5;
		MethodInfo *in_x3;
		Wardraft_Maps_BreakableGlass_array *pWVar6;
		System_Int32_array *pSVar7;
		System_Collections_Generic_List_int__o *__this_00;
		float fVar8;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_1e0;
		UnityEngine_Vector2_o UStack_1d8;
		Il2CppObject *pIStack_1d0;
		float fStack_1c8;
		int iStack_1c4;
		int iStack_1c0;
		int iStack_1bc;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_1b0;
		UnityEngine_Vector2_o UStack_1a8;
		Il2CppObject *pIStack_1a0;
		float fStack_198;
		int iStack_194;
		int iStack_190;
		int iStack_18c;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_180;
		UnityEngine_Vector2_o UStack_178;
		Il2CppObject *pIStack_170;
		float fStack_168;
		int iStack_164;
		int iStack_160;
		undefined8 uStack_15c;
		undefined1 auStack_150 [16];
		Il2CppObject *pIStack_140;
		int iStack_12c;
		float fStack_128;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_100;
		UnityEngine_Vector2_o UStack_f8;
		Il2CppObject *pIStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Il2CppObject *pIStack_c0;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_b0;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;

		uStack_70 = 0;
		auStack_d0 = (undefined1  [8])0x0;
		uStack_c8._0_4_ = 0.0;
		uStack_c8._4_4_ = 0.0;
		pIStack_c0 = 0x0;
		uStack_e0._0_4_ = 0;
		uStack_e0._4_4_ = 0;
		uStack_88 = 0;
		SStack_b0._getEnumeratorRetType = 0;
		SStack_b0._36_4_ = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		SStack_b0._version = 0;
		SStack_b0._index = 0;
		SStack_b0._dictionary = 0x0;
		SStack_b0._current.value = 0x0;
		SStack_b0._current.key = 0x0;
		UStack_f8.x = 0.0;
		UStack_f8.y = 0.0;
		pSStack_100 = 0x0;
		uStack_e8._0_4_ = 0.0;
		uStack_e8._4_4_ = 0;
		pIStack_f0 = 0x0;
		if (this.heldGlass != null) {
			iVar5 = System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>.get_Count(this.heldGlass,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_get_Count__);
			if (iVar5 != 0) {
				if (this.heldGlass == null) goto LAB_0282fcdc;
				System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>.GetEnumerator(auStack_150, this.heldGlass,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_GetEnumerator__);
				func_0x05699ae0(&SStack_b0,auStack_150,0x48);
				__this_00 = 0x0;
		LAB_0282faa4:
				bVar4 = System_Collections_Generic_Dictionary_Enumerator<int,_ValueTuple<GlassBreakRecord,_float>>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ValueTuple<GlassBreakRecord,_float>>_MoveNext__);
				if (bVar4) {
					item = (uint)SStack_b0._current.key;
					fVar3 = uStack_78._4_4_;
					fVar8 = UnityEngine_Time.get_time();
					if (fVar8 < fVar3) goto code_r0x0282facc;
					goto LAB_0282faf8;
				}
				System_Collections_Generic_Dictionary_Enumerator<int,_ValueTuple<GlassBreakRecord,_float>>.Dispose(&SStack_b0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ValueTuple<GlassBreakRecord,_float>>_Dispose__);
				if (__this_00 != null) {
					System_Collections_Generic_List<int>.GetEnumerator(auStack_150,__this_00, Method_System_Collections_Generic_List<int>_GetEnumerator__);
					uStack_c8._0_4_ = (float)auStack_150._8_4_;
					uStack_c8._4_4_ = (float)auStack_150._12_4_;
					auStack_d0 = (undefined1  [8])auStack_150._0_8_;
					pIStack_c0 = pIStack_140;
					while (bVar4 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_d0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar4) {
						fVar3 = pIStack_c0._0_4_;
						System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>.get_Item(&pSStack_180,this.heldGlass, (int)pIStack_c0._0_4_,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_get_Item__);
						iStack_12c = (int)uStack_15c;
						fStack_128 = SUB84(uStack_15c,4);
						auStack_150._8_4_ = UStack_178.x;
						auStack_150._12_4_ = UStack_178.y;
						auStack_150._0_8_ = pSStack_180;
						pIStack_140 = pIStack_170;
						uStack_e8._4_4_ = iStack_164;
						uStack_e8._0_4_ = fStack_168;
						uStack_e0._4_4_ = iStack_12c;
						uStack_e0._0_4_ = iStack_160;
						UStack_f8 = UStack_178;
						pSStack_100 = pSStack_180;
						pIStack_f0 = pIStack_170;
						System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>.Remove(this.heldGlass,(int)fVar3,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_Remove__);
						bVar4 = System_Collections_Generic_HashSet<int>.Contains(this.predictedGlass,(int)fVar3,  Method_System_Collections_Generic_HashSet<int>_Contains__);
						if (bVar4) {
							UStack_1a8 = UStack_f8;
							pSStack_1b0 = pSStack_100;
							fStack_198 = (float)uStack_e8;
							iStack_194 = uStack_e8._4_4_;
							pIStack_1a0 = pIStack_f0;
							iStack_190 = (int)uStack_e0;
							iStack_18c = uStack_e0._4_4_;
							Wardraft_Maps_MapBreakables.ReceiveGlass(this,&pSStack_1b0,true,in_x3);
						}
						else {
							UStack_1d8 = UStack_f8;
							pSStack_1e0 = pSStack_100;
							fStack_1c8 = (float)uStack_e8;
							iStack_1c4 = uStack_e8._4_4_;
							pIStack_1d0 = pIStack_f0;
							iStack_1c0 = (int)uStack_e0;
							iStack_1bc = uStack_e0._4_4_;
							Wardraft_Maps_MapBreakables.Apply(this,&pSStack_1e0,true,in_x3);
						}
					}
					System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_d0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
				}
			}
			return;
		}
		LAB_0282fcdc:
		ThrowNullReferenceException();
		code_r0x0282facc:
		pWVar6 = this.glass;
		if (pWVar6[(int)item]._Broken_k__BackingField != false) {
		LAB_0282faf8:
			if (__this_00 == null) {
				__this_00 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
				System_Collections_Generic_List<int>.ctor(__this_00,Method_System_Collections_Generic_List<int>__ctor__);
			}
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar7 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar1 = __this_00._size;
			if (uVar1 < (uint)pSVar7.Length) {
				__this_00._size = uVar1 + 1;
				pSVar7[(int)uVar1] = item;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
		}
		goto LAB_0282faa4;
	}

	private void SendSnapshot(int target)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		System_Byte_array *payload;
		MethodInfo *in_x3;
		ulong uVar4;
		byte v;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		Wardraft_Maps_CctvCamera_o *pWVar5;
		Wardraft_Maps_CctvCamera_array *pWVar6;
		undefined8 *puVar7;
		ulong uVar8;
		Wardraft_Maps_GlassBreakRecord_o WStack_140;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_110;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		Il2CppObject *pIStack_d0;
		Il2CppObject *pIStack_c8;
		int iStack_c0;
		undefined4 uStack_bc;
		undefined4 uStack_b8;
		undefined4 uStack_b4;
		undefined4 uStack_b0;
		undefined8 uStack_ac;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_a0;
		undefined4 uStack_78;
		undefined4 uStack_74;
		undefined4 uStack_70;
		undefined4 uStack_6c;
		undefined4 uStack_68;
		undefined4 uStack_64;

		uStack_78 = 0;
		uStack_74 = 0;
		SStack_a0._getEnumeratorRetType = 0;
		SStack_a0._36_4_ = 0;
		uStack_68 = 0;
		uStack_64 = 0;
		uStack_70 = 0;
		uStack_6c = 0;
		SStack_a0._version = 0;
		SStack_a0._index = 0;
		SStack_a0._dictionary = 0x0;
		SStack_a0._current.value = 0x0;
		SStack_a0._current.key = 0x0;
		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.writer);
			if (this.broken != null) {
				__this_00 = this.writer;
				iVar3 = System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.get_Count(this.broken,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_get_Count__);
				if (__this_00 != null) {
					Wardraft_Network_Items_NetWriter.UShort(__this_00,(short)iVar3);
					if (this.broken != null)
					{
						System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.GetEnumerator(&SStack_110,this.broken,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_GetEnumerator__);
						SStack_a0._version = SStack_110._version;
						SStack_a0._index = SStack_110._index;
						SStack_a0._dictionary = SStack_110._dictionary;
						SStack_a0._current.value = SStack_110._current.value;
						SStack_a0._current.key = SStack_110._current.key;
						uStack_78 = (undefined4)uStack_e8;
						uStack_74 = (undefined4)((ulong)uStack_e8 >> 0x20);
						SStack_a0._getEnumeratorRetType = SStack_110._getEnumeratorRetType;
						SStack_a0._36_4_ = SStack_110._36_4_;
						uStack_68 = (undefined4)uStack_d8;
						uStack_64 = (undefined4)((ulong)uStack_d8 >> 0x20);
						uStack_70 = (undefined4)uStack_e0;
						uStack_6c = (undefined4)((ulong)uStack_e0 >> 0x20);
						puVar7 = (undefined8 *)((ulong)&pIStack_d0 | 4);
						while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>_MoveNext__), bVar2) {
							uStack_ac = CONCAT44(uStack_68,uStack_6c);
							uStack_b0 = uStack_70;
							pIStack_c8 = SStack_a0._current.value;
							pIStack_d0 = SStack_a0._current.key;
							uStack_b8 = uStack_78;
							uStack_b4 = uStack_74;
							iStack_c0 = SStack_a0._getEnumeratorRetType;
							uStack_bc = SStack_a0._36_4_;
							WStack_140._32_8_ = puVar7[4];
							WStack_140.impact = *(puVar7 + 1);
							WStack_140._0_8_ = *puVar7;
							WStack_140._24_8_ = puVar7[3];
							WStack_140.vec._0_8_ = puVar7[2];
							Wardraft_Maps_MapBreakables.WriteGlass(this,&WStack_140,true,in_x3);
						}
						System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>.Dispose(&SStack_a0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>_Dispose__);
						pWVar6 = this.cameras;
						if (pWVar6 != null) {
							if ((int)pWVar6.Length < 1) {
								v = 0;
							}
							else {
								v = 0;
								uVar8 = 0;
								uVar4 = pWVar6.Length & 0xffffffff;
								do {
									if (uVar4 <= uVar8) goto LAB_02831298;
									pWVar5 = pWVar6[uVar8];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
									if (bVar2) {
										if (pWVar5 == null) goto LAB_0283129c;
										v = v + pWVar5._Broken_k__BackingField;
									}
									uVar1 = (uint)pWVar6.Length;
									uVar4 = (ulong)uVar1;
									uVar8 = uVar8 + 1;
								} while ((long)uVar8 < (long)(int)uVar1);
							}
							if (this.writer != null) {
								Wardraft_Network_Items_NetWriter.Byte(this.writer,v);
								pWVar6 = this.cameras;
								if (pWVar6 != null) {
									if (0 < (int)pWVar6.Length) {
										uVar8 = 0;
										uVar4 = pWVar6.Length & 0xffffffff;
										do {
											if (uVar4 <= uVar8) {
		LAB_02831298:
												ThrowIndexOutOfRangeException();
											}
											pWVar5 = pWVar6[uVar8];
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
											if (bVar2) {
												if (pWVar5 == null) goto LAB_0283129c;
												if (pWVar5._Broken_k__BackingField != false) {
													Wardraft_Maps_MapBreakables.WriteCamera(this,pWVar5,4,pWVar5._HitDir_k__BackingField,in_x3);
												}
											}
											uVar1 = (uint)pWVar6.Length;
											uVar4 = (ulong)uVar1;
											uVar8 = uVar8 + 1;
										} while ((long)uVar8 < (long)(int)uVar1);
									}
									if (this.writer != null) {
										payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
										if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Maps_MapEvents_TypeInfo);
										}
										Wardraft_Maps_MapEvents.Send(0xae,payload,target,in_x3);
										this._SnapshotsSent_k__BackingField = this._SnapshotsSent_k__BackingField + 1;
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_0283129c:
		ThrowNullReferenceException();
	}

	public bool TryGetRecord(int id, out GlassBreakRecord rec)
	{
		ulong uVar1;
		System_Collections_Generic_Dictionary_int__GlassBreakRecord__o *pSVar2;
		ulong uVar3;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		undefined8 uVar8;
		UnityEngine_Vector2_o UVar9;

		pSVar2 = this.broken;
		uVar3 = FUN_0424fa38(pSVar2,id, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_TryGetValue__ + 0x20) + 0xc0) + 0xf8));
		if ((int)(uint)uVar3 < 0) {
			rec.timeMs = 0;
			rec.actor = 0;
			(rec.impact).x = 0.0;
			(rec.impact).y = 0.0;
			rec.id = 0;
			rec.cause = 0;
			*(undefined3 *)&rec.field_0x5 = 0;
			*(undefined8 *)&(rec.vec).z = 0;
			(rec.vec).x = 0.0;
			(rec.vec).y = 0.0;
		}
		else {
			pSVar4 = pSVar2._entries;
			uVar1 = uVar3 & 0xffffffff;
			uVar5 = *(undefined8 *)((long)pSVar4.m_Items + uVar1 * 0x34 + 0x2c);
			uVar7 = *(undefined8 *)((long)pSVar4.m_Items + uVar1 * 0x34 + 0x24);
			uVar6 = *(undefined8 *)((long)pSVar4.m_Items + uVar1 * 0x34 + 0x1c);
			UVar9 = *((long)pSVar4.m_Items + uVar1 * 0x34 + 0x14);
			uVar8 = *(undefined8 *)((long)pSVar4.m_Items + uVar1 * 0x34 + 0xc);
			rec.timeMs = (int)uVar5;
			rec.actor = (int)((ulong)uVar5 >> 0x20);
			rec.impact = UVar9;
			rec.id = (int)uVar8;
			rec.cause = (char)((ulong)uVar8 >> 0x20);
			*(int3 *)&rec.field_0x5 = (int3)((ulong)uVar8 >> 0x28);
			*(undefined8 *)&(rec.vec).z = uVar7;
			(rec.vec).x = (float)(int)uVar6;
			(rec.vec).y = (float)(int)((ulong)uVar6 >> 0x20);
		}
		return (bool)((byte)~(byte)(uVar3 >> 0x18) >> 7);
	}

	public int get_BrokenCount()
	{
		System_Collections_Generic_Dictionary_int__GlassBreakRecord__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 = this.broken;
		if (pSVar1 != null) {
			return pSVar1._count - pSVar1._freeCount;
		}
		ThrowNullReferenceException(0,method);
	}

	public int get_SettleQueueCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.settleQueue != null) {
			return this.settleQueue._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public int get_FallingWindows()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.falling != null) {
			return this.falling._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public void TestApply(GlassBreakRecord rec, bool live)
	{
		Wardraft_Maps_GlassBreakRecord_o WStack_40;

		WStack_40.timeMs = rec.timeMs;
		WStack_40.actor = rec.actor;
		WStack_40.impact = rec.impact;
		WStack_40.id = rec.id;
		WStack_40.cause = rec.cause;
		WStack_40._5_3_ = *(undefined3 *)&rec.field_0x5;
		WStack_40._24_8_ = *(undefined8 *)&(rec.vec).z;
		WStack_40.vec.x = (rec.vec).x;
		WStack_40.vec.y = (rec.vec).y;
		Wardraft_Maps_MapBreakables.Apply(this,&WStack_40,live,method);
		return;
	}

	public byte[] TestSnapshot()
	{
		MethodInfo *in_x2;
		System_Byte_array *pSStack_8;

		pSStack_8 = 0x0;
		Wardraft_Maps_MapBreakables.SendSnapshotTo(this,&pSStack_8,in_x2);
		return pSStack_8;
	}

	private void SendSnapshotTo(out byte[] bytes)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		System_Byte_array *pSVar4;
		MethodInfo *in_x3;
		ulong uVar5;
		byte v;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		Wardraft_Maps_CctvCamera_o *pWVar6;
		Wardraft_Maps_CctvCamera_array *pWVar7;
		undefined8 *puVar8;
		ulong uVar9;
		Wardraft_Maps_GlassBreakRecord_o WStack_130;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_100;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		Il2CppObject *pIStack_c0;
		Il2CppObject *pIStack_b8;
		int iStack_b0;
		undefined4 uStack_ac;
		undefined4 uStack_a8;
		undefined4 uStack_a4;
		undefined4 uStack_a0;
		undefined8 uStack_9c;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_90;
		undefined4 uStack_68;
		undefined4 uStack_64;
		undefined4 uStack_60;
		undefined4 uStack_5c;
		undefined4 uStack_58;
		undefined4 uStack_54;

		uStack_68 = 0;
		uStack_64 = 0;
		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		uStack_58 = 0;
		uStack_54 = 0;
		uStack_60 = 0;
		uStack_5c = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.writer);
			if (this.broken != null) {
				__this_00 = this.writer;
				iVar3 = System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.get_Count(this.broken,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_get_Count__);
				if (__this_00 != null) {
					Wardraft_Network_Items_NetWriter.UShort(__this_00,(short)iVar3);
					if (this.broken != null)
					{
						System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.GetEnumerator(&SStack_100,this.broken,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_GetEnumerator__);
						SStack_90._version = SStack_100._version;
						SStack_90._index = SStack_100._index;
						SStack_90._dictionary = SStack_100._dictionary;
						SStack_90._current.value = SStack_100._current.value;
						SStack_90._current.key = SStack_100._current.key;
						uStack_68 = (undefined4)uStack_d8;
						uStack_64 = (undefined4)((ulong)uStack_d8 >> 0x20);
						SStack_90._getEnumeratorRetType = SStack_100._getEnumeratorRetType;
						SStack_90._36_4_ = SStack_100._36_4_;
						uStack_58 = (undefined4)uStack_c8;
						uStack_54 = (undefined4)((ulong)uStack_c8 >> 0x20);
						uStack_60 = (undefined4)uStack_d0;
						uStack_5c = (undefined4)((ulong)uStack_d0 >> 0x20);
						puVar8 = (undefined8 *)((ulong)&pIStack_c0 | 4);
						while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>_MoveNext__), bVar2) {
							uStack_9c = CONCAT44(uStack_58,uStack_5c);
							uStack_a0 = uStack_60;
							pIStack_b8 = SStack_90._current.value;
							pIStack_c0 = SStack_90._current.key;
							uStack_a8 = uStack_68;
							uStack_a4 = uStack_64;
							iStack_b0 = SStack_90._getEnumeratorRetType;
							uStack_ac = SStack_90._36_4_;
							WStack_130._32_8_ = puVar8[4];
							WStack_130.impact = *(puVar8 + 1);
							WStack_130._0_8_ = *puVar8;
							WStack_130._24_8_ = puVar8[3];
							WStack_130.vec._0_8_ = puVar8[2];
							Wardraft_Maps_MapBreakables.WriteGlass(this,&WStack_130,true,in_x3);
						}
						System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_GlassBreakRecord>_Dispose__);
						pWVar7 = this.cameras;
						if (pWVar7 != null) {
							if ((int)pWVar7.Length < 1) {
								v = 0;
							}
							else {
								v = 0;
								uVar9 = 0;
								uVar5 = pWVar7.Length & 0xffffffff;
								do {
									if (uVar5 <= uVar9) goto LAB_02831764;
									pWVar6 = pWVar7[uVar9];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
									if (bVar2) {
										if (pWVar6 == null) goto LAB_02831768;
										v = v + pWVar6._Broken_k__BackingField;
									}
									uVar1 = (uint)pWVar7.Length;
									uVar5 = (ulong)uVar1;
									uVar9 = uVar9 + 1;
								} while ((long)uVar9 < (long)(int)uVar1);
							}
							if (this.writer != null) {
								Wardraft_Network_Items_NetWriter.Byte(this.writer,v);
								pWVar7 = this.cameras;
								if (pWVar7 != null) {
									if (0 < (int)pWVar7.Length) {
										uVar9 = 0;
										uVar5 = pWVar7.Length & 0xffffffff;
										do {
											if (uVar5 <= uVar9) {
		LAB_02831764:
												ThrowIndexOutOfRangeException();
											}
											pWVar6 = pWVar7[uVar9];
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
											if (bVar2) {
												if (pWVar6 == null) goto LAB_02831768;
												if (pWVar6._Broken_k__BackingField != false) {
													Wardraft_Maps_MapBreakables.WriteCamera(this,pWVar6,4,pWVar6._HitDir_k__BackingField,in_x3);
												}
											}
											uVar1 = (uint)pWVar7.Length;
											uVar5 = (ulong)uVar1;
											uVar9 = uVar9 + 1;
										} while ((long)uVar9 < (long)(int)uVar1);
									}
									if (this.writer != null) {
										pSVar4 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
										*bytes = pSVar4;
										func_0x026009b8(bytes,pSVar4);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02831768:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		Wardraft_Maps_BreakableGlass_array *pWVar1;
		Wardraft_Maps_CctvCamera_array *pWVar2;
		System_Collections_Generic_Dictionary_int__GlassBreakRecord__o *__this_00;
		System_Collections_Generic_List_GlassShards__o *pSVar3;
		System_Collections_Generic_Queue_GlassBreakRecord__o *pSVar4;
		System_Single_array *pSVar5;
		Wardraft_Network_Items_NetWriter_o *__this_01;
		System_Collections_Generic_HashSet_int__o *pSVar6;
		System_Collections_Generic_Dictionary_int__ValueTuple_GlassBreakRecord__float___o *__this_02;

		pWVar1 =  func_0x02600adc(Wardraft_Maps_BreakableGlass___TypeInfo,0);
		this.glass = pWVar1;
		func_0x026009b8();
		pWVar2 = func_0x02600adc(Wardraft_Maps_CctvCamera___TypeInfo,0);
		this.cameras = pWVar2;
		func_0x026009b8();
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>__ctor__);
		this.broken = __this_00;
		func_0x026009b8(&this.broken,__this_00);
		pSVar3 =  func_0x02600c80(System_Collections_Generic_List<GlassShards>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar3, Method_System_Collections_Generic_List<GlassShards>__ctor__);
		this.falling = pSVar3;
		func_0x026009b8(&this.falling,pSVar3);
		pSVar4 =  func_0x02600c80(System_Collections_Generic_Queue<GlassBreakRecord>_TypeInfo);
		System_Collections_Generic_Queue<GlassBreakRecord>.ctor(pSVar4, Method_System_Collections_Generic_Queue<GlassBreakRecord>__ctor__);
		this.settleQueue = pSVar4;
		func_0x026009b8(&this.settleQueue,pSVar4);
		pSVar4 =  func_0x02600c80(System_Collections_Generic_Queue<GlassBreakRecord>_TypeInfo);
		System_Collections_Generic_Queue<GlassBreakRecord>.ctor(pSVar4, Method_System_Collections_Generic_Queue<GlassBreakRecord>__ctor__);
		this.liveQueue = pSVar4;
		func_0x026009b8(&this.liveQueue,pSVar4);
		pSVar3 =  func_0x02600c80(System_Collections_Generic_List<GlassShards>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar3, Method_System_Collections_Generic_List<GlassShards>__ctor__);
		this.tinklePending = pSVar3;
		func_0x026009b8(&this.tinklePending,pSVar3);
		pSVar5 = func_0x02600adc(float___TypeInfo,8);
		this.shatterTimes = pSVar5;
		func_0x026009b8();
		__this_01 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
		Wardraft_Network_Items_NetWriter.ctor(__this_01);
		this.writer = __this_01;
		func_0x026009b8(&this.writer,__this_01);
		this.requestAgainAt = -1.0;
		pSVar6 =  func_0x02600c80(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(pSVar6,Method_System_Collections_Generic_HashSet<int>__ctor__);
		this.predictedGlass = pSVar6;
		func_0x026009b8(&this.predictedGlass,pSVar6);
		pSVar6 =  func_0x02600c80(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(pSVar6,Method_System_Collections_Generic_HashSet<int>__ctor__);
		this.predictedCams = pSVar6;
		func_0x026009b8(&this.predictedCams,pSVar6);
		__this_02 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>.ctor(__this_02,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>__ctor__);
		this.heldGlass = __this_02;
		func_0x026009b8(&this.heldGlass,__this_02);
		this.liveBuiltFrame = -1;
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
		UnityEngine_RaycastHit_array *pUVar4;
		UnityEngine_RaycastHit_array **ppUVar5;

		pUVar4 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,0x10);
		ppUVar5 = &Wardraft_Maps_MapBreakables.losHits;
		*ppUVar5 = pUVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

