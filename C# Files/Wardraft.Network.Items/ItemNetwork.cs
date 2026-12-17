// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct ItemNetwork.PendingImpact // TypeDefIndex: 464
{
	// Fields
	public NetworkedGrabbable item; // 0x0
	public int time; // 0x8
	public float received; // 0xC
	public SurfaceType surface; // 0x10
	public float intensity; // 0x14
	public Vector3 point; // 0x18
}

// Namespace: 
public struct ItemNetwork.SpawnOptions // TypeDefIndex: 465
{
	// Fields
	public bool holdStill; // 0x0
	public int tag; // 0x4
	public NetworkedGrabbable insertMag; // 0x8
	public bool chambered; // 0x10
	public int rounds; // 0x14
	public bool exactPose; // 0x18
	public HandGrabber grabWith; // 0x20
	public int reserve; // 0x28
}

// Namespace: 
private sealed class ItemNetwork.RuntimeRecord // TypeDefIndex: 466
{
	// Fields
	public int id; // 0x10
	public int prefab; // 0x14
	public int owner; // 0x18
	public int tag; // 0x1C
	public bool hasExpiry; // 0x20
	public int expiryMs; // 0x24
	public float expiryTime; // 0x28
	public float looseSince; // 0x2C
	public int seq; // 0x30
	public int from; // 0x34

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
private struct ItemNetwork.PendingSnapshot // TypeDefIndex: 467
{
	// Fields
	public float time; // 0x0
	public int sender; // 0x4
	public byte flags; // 0x8
	public Vector3 p; // 0xC
	public Quaternion q; // 0x18
	public GunNetState gun; // 0x28
	public int rounds; // 0x5C
}

// Namespace: 
private struct ItemNetwork.PendingHold // TypeDefIndex: 468
{
	// Fields
	public float time; // 0x0
	public int sender; // 0x4
	public bool left; // 0x8
	public Vector3 pos; // 0xC
	public Quaternion rot; // 0x18
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class ItemNetwork.<>c // TypeDefIndex: 469
{
	// Fields
	public static readonly ItemNetwork.<>c <>9; // 0x0
	public static Func<int> <>9__0_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_Items_ItemNetwork___c_o *this;
		Wardraft_Network_Items_ItemNetwork___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Network_Items_ItemNetwork_<>c.__9 = this;
		pWVar4 = Wardraft_Network_Items_ItemNetwork_<>c_TypeInfo.static_fields;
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

	internal int <InstallCosmeticHooks>b__0_0()
	{
		ushort uVar1;
		int iVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Network_Items_ItemNetwork_o *pWVar4;
		Wardraft_Network_Items_IItemTransport_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Network_Items_IItemTransport_o *pWVar8;

		pWVar4 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		if ((pWVar4 == null) || (pWVar4._Active_k__BackingField == false)) {
			return 0;
		}
		pWVar8 = pWVar4._Transport_k__BackingField;
		pWVar5 = pWVar8.klass;
		uVar1._0_1_ = (pWVar5._2).rank;
		uVar1._1_1_ = (pWVar5._2).minimumAlignment;
		uVar6 = (ulong)uVar1;
		if (uVar6 != 0) {
			piVar7 = &((pWVar5._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
					pVVar3 = pWVar5.vtable + (*piVar7 + 2);
					goto LAB_0278e104;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Network_Items_IItemTransport_TypeInfo,2);
		LAB_0278e104:
		iVar2 = (*pVVar3.methodPtr)(pWVar8,pVVar3.method);
		return iVar2;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ItemNetwork.<>c__DisplayClass263_0 // TypeDefIndex: 470
{
	// Fields
	public int id; // 0x10
	public ItemNetwork <>4__this; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <OnRuntimeRegistered>b__0(int pid, int value)
	{
		int iVar1;
		uint value_00;
		bool bVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		System_Object_array *args;
		long lVar5;
		Il2CppObject *pIVar6;
		undefined8 uVar7;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar8;
		Wardraft_Network_Items_NetworkedGun_o *x;
		System_String_o *pSVar9;
		float now;
		int iStack_48;
		uint uStack_44;

		method_04 = (ulong)(uint)value;
		if (this.id != pid) {
			return;
		}
		__this_00 = this.__4__this;
		pMVar8 = 0x1;
		uStack_44 = 0;
		item = Wardraft_Network_Items_ItemNetwork.Find(__this_00,pid,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(item,null);
		if (bVar2) {
			return;
		}
		iVar1 = value >> 3;
		if ((value & 7U) == 0) {
		LAB_02793aec:
			if (item == null) goto LAB_02793de0;
		}
		else {
			iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_00,method_00);
			if (iVar4 != iVar1) {
		LAB_02793ae0:
				Wardraft_Network_Items_ItemNetwork.OnSomeoneGrabbed(__this_00,item,pMVar8);
				goto LAB_02793aec;
			}
			if ((item == null) || (item._Grabbable_k__BackingField == null)) goto LAB_02793de0;
			bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
			if (bVar2) goto LAB_02793ae0;
		}
		bVar2 = false;
		if (item.hasDesired != false) {
			if (item.desired == value) {
				bVar2 = (value & 7U) != 0;
			}
			else {
				bVar2 = false;
			}
		}
		item.confirmed = value;
		item.casInFlight = false;
		item.hasConfirmed = true;
		item.releasedEarly = false;
		if (iVar1 != 0) {
			item.lastActor = iVar1;
		}
		now = UnityEngine_Time.get_time();
		Wardraft_Network_Items_ItemNetwork.Reconcile(__this_00,item,now,pMVar8);
		if (((item.hasDesired == false) && (__this_00._Active_k__BackingField != false)) && (iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_00,method_01), iVar1 == iVar4)) {
			pMVar8 = &uStack_44;
			bVar3 = Wardraft_Network_Items_ItemNetwork.LocalExpected(__this_00,item,(int *)pMVar8,method_04);
			value_00 = uStack_44;
			if ((uStack_44 != value) && (bVar3)) {
				__this_00._OwnValueFixes_k__BackingField = __this_00._OwnValueFixes_k__BackingField + 1;
				args = func_0x02600adc(object___TypeInfo,5);
				if (args == null) goto LAB_02793de0;
				pSVar9 = __this_00.Name;
				if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_02793de8:
					uVar7 = func_0x02600cac();
					FUN_02600b5c(uVar7,0);
				}
				if ((int)args.Length == 0) {
		LAB_02793de4:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pSVar9;
				func_0x026009b8(args.m_Items,pSVar9);
				pSVar9 = UnityEngine_Object.get_name(item);
				if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 2) goto LAB_02793de4;
				args[1] = pSVar9;
				func_0x026009b8(args.m_Items + 1,pSVar9);
				iStack_48 = item.itemId;
				pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_48);
				if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 3) goto LAB_02793de4;
				args[2] = pIVar6;
				func_0x026009b8(args.m_Items + 2,pIVar6);
				pSVar9 = Wardraft_Network_Items_ItemNetwork.Describe(value,method_02);
				if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 4) goto LAB_02793de4;
				args[3] = pSVar9;
				func_0x026009b8(args.m_Items + 3,pSVar9);
				pSVar9 = Wardraft_Network_Items_ItemNetwork.Describe(value_00,method_03);
				if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 5) goto LAB_02793de4;
				args[4] = pSVar9;
				func_0x026009b8(args.m_Items + 4,pSVar9);
				pSVar9 = System_String.Format("[{0}] '{1}' (id {2}): our own older holder value {3} arrived while it is {4} here: claiming it again.",args);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar9);
				pMVar8 = (ulong)value_00;
				Wardraft_Network_Items_ItemNetwork.Want(__this_00,item,value_00,method_04);
			}
		}
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(__this_00,item,pMVar8);
		if (bVar2) {
			x = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (item._Gun_k__BackingField == null) {
		LAB_02793de0:
					ThrowNullReferenceException();
				}
				Wardraft_Network_Items_NetworkedGun.ForceSendState(item._Gun_k__BackingField);
			}
		}
		return;
	}
}

// Namespace: Wardraft.Network.Items
public sealed class ItemNetwork // TypeDefIndex: 471
{
	// Fields
	[CompilerGenerated]
	private static ItemNetwork <Main>k__BackingField; // 0x0
	public const int ModeLoose = 0;
	public const int ModeHeldLeft = 1;
	public const int ModeHeldRight = 2;
	public const int ModeStowedLeft = 3;
	public const int ModeStowedRight = 4;
	public const int ModeStowedHip = 5;
	public const int HipSlot = 2;
	private const float ClaimRetrySeconds = 1;
	private const float RestSeconds = 0.3;
	private const float RestSpeed = 0.03;
	private const float RestAngularSpeed = 0.15;
	private const float ResumeDistance = 0.003;
	private const float ResumeAngle = 1;
	private const float DriftCheckSeconds = 1;
	public readonly string Name; // 0x10
	[CompilerGenerated]
	private readonly IItemTransport <Transport>k__BackingField; // 0x18
	[CompilerGenerated]
	private bool <Active>k__BackingField; // 0x20
	[CompilerGenerated]
	private Vector3 <WorldOrigin>k__BackingField; // 0x24
	[CompilerGenerated]
	private int <MessagesSent>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <BytesSent>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <DriftReclaims>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <OwnValueFixes>k__BackingField; // 0x3C
	[CompilerGenerated]
	private int <DriftLosses>k__BackingField; // 0x40
	private readonly Dictionary<int, NetworkedGrabbable> items; // 0x48
	private readonly List<NetworkedGrabbable> list; // 0x50
	private readonly NetWriter writer; // 0x58
	private readonly NetWriter restWriter; // 0x60
	private float streamTimer; // 0x68
	private float nextDriftCheck; // 0x6C
	[CompilerGenerated]
	private static int <StuckClaims>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <ItemErrors>k__BackingField; // 0xC
	private float lastItemErrorLog; // 0x70
	[CompilerGenerated]
	private Action<int> PlayerLeft; // 0x78
	[CompilerGenerated]
	private static int <LeaverFloatersRemoved>k__BackingField; // 0x10
	private readonly List<NetworkedGrabbable> scratchItems; // 0x80
	internal const byte StreamLoose = 1;
	internal const byte StreamSlide = 2;
	internal const int StreamPacketLimit = 340;
	private const float MaxImpactWait = 0.5;
	private readonly NetWriter impactWriter; // 0x88
	private int queuedImpacts; // 0x90
	private readonly List<ItemNetwork.PendingImpact> pendingImpacts; // 0x98
	private float impactBudgetTime; // 0xA0
	private int impactBudgetUsed; // 0xA4
	[CompilerGenerated]
	private int <ImpactsSent>k__BackingField; // 0xA8
	[CompilerGenerated]
	private int <ImpactsPlayedFromNetwork>k__BackingField; // 0xAC
	public const int FirstRuntimeId = 32768;
	public const int PouchTag = 900;
	public const int KnifeTag = 901;
	public static Func<ItemNetwork, NetworkedGrabbable, bool> KnifeOrphaned; // 0x18
	public const float OrphanKnifeSeconds = 10;
	public const int GrenadeTag = 902;
	[CompilerGenerated]
	private Action SessionChanged; // 0xB0
	[CompilerGenerated]
	private Action<NetworkedGrabbable> RuntimeItemSpawned; // 0xB8
	[CompilerGenerated]
	private Action<int> RuntimeItemDespawned; // 0xC0
	private ItemPrefabLibrary library; // 0xC8
	[CompilerGenerated]
	private bool <ApplyingSpawn>k__BackingField; // 0xD0
	private int recordSeq; // 0xD4
	[CompilerGenerated]
	private float <LooseLifetime>k__BackingField; // 0xD8
	[CompilerGenerated]
	private Func<NetworkedGrabbable, int, float> <LooseLifetimeFor>k__BackingField; // 0xE0
	private const int MaxSpawnBatchBytes = 340;
	private const float IdReuseDelay = 30;
	private readonly NetWriter outSpawns; // 0xE8
	private readonly NetWriter recordWriter; // 0xF0
	private readonly List<KeyValuePair<int, int>> outHolders; // 0xF8
	private readonly Dictionary<int, float> freedAt; // 0x100
	private readonly List<int> looseDue; // 0x108
	private bool flushingSpawns; // 0x110
	private bool deferPending; // 0x111
	private float lastLooseCheck; // 0x114
	private const float JoinWindowSeconds = 20;
	private const float TombstoneSeconds = 8;
	private const float OnBehalfSeconds = 15;
	private float snapshotAskedAt; // 0x118
	private float reaskSince; // 0x11C
	private int askedMaster; // 0x120
	private int reaskLeaver; // 0x124
	private readonly Dictionary<int, float> tombstones; // 0x128
	private readonly Dictionary<int, float> onBehalfIds; // 0x130
	private readonly List<KeyValuePair<int, float>> recentAnswered; // 0x138
	[CompilerGenerated]
	private static int <GhostRecordsRefused>k__BackingField; // 0x20
	[CompilerGenerated]
	private static int <DespawnsForwarded>k__BackingField; // 0x24
	[CompilerGenerated]
	private static int <SnapshotReasks>k__BackingField; // 0x28
	[CompilerGenerated]
	private static int <RecordsSentOnBehalf>k__BackingField; // 0x2C
	[CompilerGenerated]
	private int <SpawnMessagesSent>k__BackingField; // 0x140
	private readonly Dictionary<int, ItemNetwork.RuntimeRecord> runtime; // 0x148
	private readonly Dictionary<int, ItemNetwork.PendingSnapshot> pendingSnapshots; // 0x150
	private readonly Dictionary<int, ItemNetwork.PendingHold> pendingHolds; // 0x158
	private readonly List<int> scratchIds; // 0x160
	private readonly NetWriter spawnWriter; // 0x168
	private int runtimeCounter; // 0x170
	private float nextExpiryCheck; // 0x174
	[CompilerGenerated]
	private static int <IdCollisions>k__BackingField; // 0x30
	private float lastCollisionLog; // 0x178
	public const int RuntimeIdsPerActor = 16384;
	public static bool LegacyIdAllocation; // 0x34
	[CompilerGenerated]
	private static int <DespawnMismatches>k__BackingField; // 0x38

	// Properties
	public static ItemNetwork Main { get; set; }
	public IItemTransport Transport { get; }
	public bool Active { get; set; }
	public int LocalActor { get; }
	public IReadOnlyList<NetworkedGrabbable> Items { get; }
	public Vector3 WorldOrigin { get; set; }
	public int MessagesSent { get; set; }
	public int BytesSent { get; set; }
	public int DriftReclaims { get; set; }
	public int OwnValueFixes { get; set; }
	public int DriftLosses { get; set; }
	public static int StuckClaims { get; set; }
	public static int ItemErrors { get; set; }
	public static int LeaverFloatersRemoved { get; set; }
	public int ImpactsSent { get; set; }
	public int ImpactsPlayedFromNetwork { get; set; }
	public bool InJoinWindow { get; }
	public ItemPrefabLibrary Library { get; set; }
	internal bool ApplyingSpawn { get; set; }
	public float LooseLifetime { get; set; }
	public Func<NetworkedGrabbable, int, float> LooseLifetimeFor { get; set; }
	public static int GhostRecordsRefused { get; set; }
	public static int DespawnsForwarded { get; set; }
	public static int SnapshotReasks { get; set; }
	public static int RecordsSentOnBehalf { get; set; }
	public int SpawnMessagesSent { get; set; }
	public int RuntimeCount { get; }
	public static int IdCollisions { get; set; }
	public static int DespawnMismatches { get; set; }

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void InstallCosmeticHooks()
	{
		uint uVar1;
		bool bVar2;
		System_Func_object__int__o *this;
		System_Func_int__o **ppSVar3;
		System_Collections_Generic_Dictionary_MagazineType__MagGunInfo__o *pSVar4;
		System_Collections_Generic_Dictionary_string__MagGunInfo__o *pSVar5;
		System_Collections_Generic_Dictionary_string__MagGunInfo__o **ppSVar6;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x;
		System_Collections_Generic_Dictionary_object__object__o *__this_00;
		Wardraft_Weapons_GunData_o *pWVar7;
		Il2CppClass *key;
		UnityEngine_Transform_o *t;
		Il2CppObject *__this_01;
		UnityEngine_Object_o *pUVar8;
		System_String_o *pSVar9;
		MethodInfo *pMVar10;
		ulong uVar11;
		UnityEngine_Matrix4x4_StaticFields *pUVar12;
		System_Func_int__o *__this_02;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar13;
		Wardraft_Network_Items_ItemNetwork___c_o *object;
		UnityEngine_Object_o *pUVar14;
		Wardraft_Weapons_Gun_o *__this_03;
		UnityEngine_Object_o *pUVar15;
		ulong uVar16;
		UnityEngine_Object_c *x_00;
		void **ppvVar17;
		UnityEngine_Transform_o *pUVar18;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar19;
		Il2CppClass *pIVar20;
		void *pvVar21;
		Il2CppClass *pIVar22;
		Il2CppClass *pIVar23;
		void *pvVar24;
		Il2CppClass *pIVar25;
		void *pvVar26;
		Il2CppClass *pIStack_230;
		void *pvStack_228;
		Il2CppClass *pIStack_220;
		void *pvStack_218;
		Il2CppClass *pIStack_210;
		void *pvStack_208;
		Il2CppClass *pIStack_200;
		void *pvStack_1f8;
		Il2CppClass *pIStack_1f0;
		void *pvStack_1e8;
		Il2CppClass *pIStack_1e0;
		void *pvStack_1d8;
		Il2CppClass *pIStack_1d0;
		void *pvStack_1c8;
		Il2CppClass *pIStack_1c0;
		void *pvStack_1b8;
		Il2CppClass *pIStack_1b0;
		void *pvStack_1a8;
		Il2CppClass *pIStack_1a0;
		void *pvStack_198;
		Il2CppClass *pIStack_190;
		void *pvStack_188;
		Il2CppClass *pIStack_180;
		void *pvStack_178;
		Il2CppClass *pIStack_170;
		void *pvStack_168;
		Il2CppClass *pIStack_160;
		void *pvStack_158;
		Il2CppClass *pIStack_150;
		void *pvStack_148;
		Il2CppClass *pIStack_140;
		void *pvStack_138;
		Il2CppClass *pIStack_130;
		void *pvStack_128;
		Il2CppClass *pIStack_120;
		void *pvStack_118;
		Il2CppClass *pIStack_110;
		void *pvStack_108;
		Il2CppClass *pIStack_100;
		void *pvStack_f8;
		Il2CppClass *pIStack_f0;
		void *pvStack_e8;
		Il2CppClass *pIStack_e0;
		void *pvStack_d8;
		Il2CppClass *pIStack_d0;
		void *pvStack_c8;
		Il2CppClass *pIStack_c0;
		void *pvStack_b8;
		Il2CppClass *pIStack_b0;
		void *pvStack_a8;
		Il2CppClass *pIStack_a0;
		void *pvStack_98;
		Il2CppClass *pIStack_90;
		void *pvStack_88;
		Il2CppClass *pIStack_80;
		void *pvStack_78;
		Il2CppClass *pIStack_68;

		this = func_0x02600c80(System_Func<Grabbable,_int>_TypeInfo);
		System_Func<object,_int>.ctor(this,0x0, (longlong)Method_Wardraft_Network_Items_ItemNetwork_HolderActorOf__, 0x0);
		Wardraft_Cosmetics_CosmeticHooks.HolderActorOf = this;
		func_0x026009b8(Wardraft_Cosmetics_CosmeticHooks_TypeInfo.static_fields,this);
		if ((Wardraft_Network_Items_ItemNetwork_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Network_Items_ItemNetwork_<>c.__9__0_0;
		if (__this_02 == null) {
			if ((Wardraft_Network_Items_ItemNetwork_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Network_Items_ItemNetwork_<>c.__9;
			__this_02 = func_0x02600c80(System_Func<int>_TypeInfo);
			System_Func<int>.ctor(__this_02,object, (longlong) Method_Wardraft_Network_Items_ItemNetwork_<>c_<InstallCosmeticHooks>b__0_0__, 0x0);
			ppSVar3 = &Wardraft_Network_Items_ItemNetwork_<>c.__9__0_0;
			*ppSVar3 = __this_02;
			func_0x026009b8(ppSVar3,__this_02);
		}
		ppSVar3 = &Wardraft_Cosmetics_CosmeticHooks.LocalActor;
		*ppSVar3 = __this_02;
		func_0x026009b8(ppSVar3,__this_02);
		if ((Wardraft_Cosmetics_MagGunInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Cosmetics_MagGunInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pIStack_68 = 0x0;
		if ((Wardraft_Cosmetics_MagGunInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Cosmetics_MagGunInfo.byType == null) {
			pSVar4 =  func_0x02600c80(System_Collections_Generic_Dictionary<MagazineType,_MagGunInfo>_TypeInfo);
			System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar4,  Method_System_Collections_Generic_Dictionary<MagazineType,_MagGunInfo>__ctor__);
			if ((Wardraft_Cosmetics_MagGunInfo_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Cosmetics_MagGunInfo.byType = pSVar4;
			func_0x026009b8(Wardraft_Cosmetics_MagGunInfo_TypeInfo.static_fields,pSVar4);
			pSVar5 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_MagGunInfo>_TypeInfo);
			System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar5,  Method_System_Collections_Generic_Dictionary<string,_MagGunInfo>__ctor__);
			ppSVar6 = &Wardraft_Cosmetics_MagGunInfo.byKey;
			*ppSVar6 = pSVar5;
			func_0x026009b8(ppSVar6,pSVar5);
			x = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<MagazineType,_GameObject>_TypeInfo);
				System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<MagazineType,_GameObject>__ctor__);
				if ((x != null) && (pWVar13 = x.items, pWVar13 != null)) {
					if (0 < (int)pWVar13.Length) {
						uVar16 = 0;
						uVar11 = pWVar13.Length & 0xffffffff;
						do {
							if (uVar11 <= uVar16) goto LAB_02bb8650;
							pWVar19 = pWVar13[uVar16];
							if (pWVar19 == null) {
								pUVar14 = 0x0;
							}
							else {
								pUVar14 = pWVar19.prefab;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar14,null);
								pUVar14 = 0x0;
								if (bVar2) {
									if (pWVar19.prefab == null) goto LAB_02bb864c;
									pUVar14 =  UnityEngine_GameObject.GetComponent<object>(pWVar19.prefab,  Method_UnityEngine_GameObject_GetComponent<Magazine>__);
								}
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar14,null);
							if (bVar2) {
								if (pUVar14 == null) goto LAB_02bb864c;
								pUVar15 = pUVar14[1].monitor;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
								if (bVar2) {
									if (__this_00 == null) goto LAB_02bb864c;
									bVar2 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(__this_00,pUVar14[1].monitor,  Method_System_Collections_Generic_Dictionary<MagazineType,_GameObject>_ContainsKey__);
									if (!bVar2) {
										if (pWVar19 == null) goto LAB_02bb864c;
										System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_00,pUVar14[1].monitor,pWVar19.prefab,  Method_System_Collections_Generic_Dictionary<MagazineType,_GameObject>_set_Item__);
									}
								}
							}
							uVar1 = (uint)pWVar13.Length;
							uVar11 = (ulong)uVar1;
							uVar16 = uVar16 + 1;
						} while ((long)uVar16 < (long)(int)uVar1);
					}
					pWVar13 = x.items;
					if (pWVar13 != null) {
						if ((int)pWVar13.Length < 1) {
							return;
						}
						uVar16 = 0;
						uVar11 = pWVar13.Length & 0xffffffff;
						do {
							if (uVar11 <= uVar16) {
		LAB_02bb8650:
								ThrowIndexOutOfRangeException();
							}
							pWVar19 = pWVar13[uVar16];
							if (pWVar19 == null) {
								__this_03 = 0x0;
							}
							else {
								pUVar14 = pWVar19.prefab;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar14,null);
								__this_03 = 0x0;
								if (bVar2) {
									if (pWVar19.prefab == null) break;
									__this_03 =  UnityEngine_GameObject.GetComponent<object>(pWVar19.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
								}
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(__this_03,null);
							if (!bVar2) {
								if (__this_03 == null) break;
								pWVar7 = Wardraft_Weapons_Gun.get_BaseData(__this_03);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
								if (bVar2) {
									pWVar7 = Wardraft_Weapons_Gun.get_BaseData(__this_03);
								}
								else {
									pWVar7 = __this_03.data;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
									if (!bVar2) goto LAB_02bb861c;
									pWVar7 = __this_03.data;
								}
								if (pWVar7 == null) break;
								key =  UnityEngine_Object.get_name(pWVar7);
								if (key != null) {
									if ((Wardraft_Cosmetics_MagGunInfo_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar5 = Wardraft_Cosmetics_MagGunInfo.byKey;
									if (pSVar5 == null) break;
									bVar2 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(pSVar5,key,  Method_System_Collections_Generic_Dictionary<string,_MagGunInfo>_ContainsKey__);
									if (!bVar2) {
										if ((pWVar19 == null) || (pWVar19.prefab == null)) break;
										t = UnityEngine_GameObject.get_transform(pWVar19.prefab);
										__this_01 =  func_0x02600c80(Wardraft_Cosmetics_MagGunInfo_TypeInfo);
										System_Object.ctor(__this_01);
										if (__this_01 == null) break;
										__this_01[1].klass = key;
										func_0x026009b8(__this_01 + 1,key);
										__this_01[1].monitor = pWVar19.prefab;
										func_0x026009b8();
										pUVar12 = UnityEngine_Matrix4x4_TypeInfo.static_fields;
										pIVar22 = *(Il2CppClass **)&(pUVar12.identityMatrix).m02;
										pvVar21 = *(void **)&(pUVar12.identityMatrix).m23;
										pIVar20 = *(Il2CppClass **)&(pUVar12.identityMatrix).m03;
										pvVar26 = *(void **)&(pUVar12.identityMatrix).m20;
										pIVar25 = *(Il2CppClass **)&pUVar12.identityMatrix;
										pvVar24 = *(void **)&(pUVar12.identityMatrix).m21;
										pIVar23 = *(Il2CppClass **)&(pUVar12.identityMatrix).m01;
										__this_01[5].monitor = *(void **)&(pUVar12.identityMatrix).m22;
										__this_01[5].klass = pIVar22;
										__this_01[6].monitor = pvVar21;
										__this_01[6].klass = pIVar20;
										__this_01[3].monitor = pvVar26;
										__this_01[3].klass = pIVar25;
										__this_01[4].monitor = pvVar24;
										__this_01[4].klass = pIVar23;
										ppvVar17 = &__this_01[2].monitor;
										*ppvVar17 = "";
										func_0x026009b8(ppvVar17);
										if (pWVar19.prefab == null) break;
										pUVar14 =  UnityEngine_GameObject.GetComponentInChildren<object>(pWVar19.prefab,true,  Method_UnityEngine_GameObject_GetComponentInChildren<MagazineWell>__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar2 = UnityEngine_Object.op_Inequality(pUVar14,null);
										if (bVar2) {
											if (pUVar14 == null) break;
											pUVar15 = pUVar14[1].m_CachedPtr;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
											if (!bVar2) goto LAB_02bb8244;
											x_00 = pUVar14[1].m_CachedPtr;
											pUVar15 = pUVar14[1].monitor;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
											if (bVar2) {
												pUVar18 = pUVar14[1].monitor;
											}
											else {
												pUVar18 = UnityEngine_Component.get_transform(pUVar14);
											}
											if (t == null) break;
											UnityEngine_Transform.get_worldToLocalMatrix(&pIStack_f0,t);
											pvStack_a8 = pvStack_e8;
											pIStack_b0 = pIStack_f0;
											pvStack_98 = pvStack_d8;
											pIStack_a0 = pIStack_e0;
											pvStack_88 = pvStack_c8;
											pIStack_90 = pIStack_d0;
											pvStack_78 = pvStack_b8;
											pIStack_80 = pIStack_c0;
											if (pUVar18 == null) break;
											UnityEngine_Transform.get_localToWorldMatrix(&pIStack_f0,pUVar18);
											pvStack_1a8 = pvStack_e8;
											pIStack_1b0 = pIStack_f0;
											pvStack_198 = pvStack_d8;
											pIStack_1a0 = pIStack_e0;
											pvStack_188 = pvStack_c8;
											pIStack_190 = pIStack_d0;
											pvStack_178 = pvStack_b8;
											pIStack_180 = pIStack_c0;
											pMVar10 = 0x0;
											pvStack_168 = pvStack_a8;
											pIStack_170 = pIStack_b0;
											pvStack_158 = pvStack_98;
											pIStack_160 = pIStack_a0;
											pvStack_148 = pvStack_88;
											pIStack_150 = pIStack_90;
											pvStack_138 = pvStack_78;
											pIStack_140 = pIStack_80;
											UnityEngine_Matrix4x4.op_Multiply(&pIStack_130, &pIStack_170, &pIStack_1b0);
											pvStack_c8 = pvStack_108;
											pIStack_d0 = pIStack_110;
											pvStack_b8 = pvStack_f8;
											pIStack_c0 = pIStack_100;
											pvStack_e8 = pvStack_128;
											pIStack_f0 = pIStack_130;
											pvStack_d8 = pvStack_118;
											pIStack_e0 = pIStack_120;
											__this_01[5].monitor = pvStack_108;
											__this_01[5].klass = pIStack_110;
											__this_01[6].monitor = pvStack_f8;
											__this_01[6].klass = pIStack_100;
											__this_01[3].monitor = pvStack_128;
											__this_01[3].klass = pIStack_130;
											__this_01[4].monitor = pvStack_118;
											__this_01[4].klass = pIStack_120;
											if ((Wardraft_Cosmetics_MagGunInfo_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar9 = Wardraft_Cosmetics_MagGunInfo.PathOf(pUVar18,t,pMVar10);
											*ppvVar17 = pSVar9;
											func_0x026009b8(ppvVar17,pSVar9);
										}
										else {
		LAB_02bb8244:
											if (pWVar19.prefab == null) break;
											pUVar15 =  UnityEngine_GameObject.GetComponentInChildren<object>(pWVar19.prefab,true,  Method_UnityEngine_GameObject_GetComponentInChildren<Revolver>__);
											if (pWVar19.prefab == null) break;
											pUVar8 =  UnityEngine_GameObject.GetComponentInChildren<object>(pWVar19.prefab,true,  Method_UnityEngine_GameObject_GetComponentInChildren<TubeMagazine>__);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
											if (bVar2) {
												if (pUVar15 == null) break;
												pUVar8 = pUVar15 + 4;
		LAB_02bb82ec:
												x_00 = pUVar8.klass;
											}
											else {
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
												x_00 = 0x0;
												if (bVar2) {
													if (pUVar8 != null) {
														pUVar8 = &pUVar8[1].m_CachedPtr;
														goto LAB_02bb82ec;
													}
													break;
												}
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar10 = 0x0;
											bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
											pUVar18 = 0x0;
											if (bVar2) {
												if ((Wardraft_Cosmetics_MagGunInfo_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pUVar18 = Wardraft_Cosmetics_MagGunInfo.FindDeep(t,"Round_0",pMVar10);
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Object.op_Inequality(pUVar18,null);
											if (bVar2) {
												if (t == null) break;
												UnityEngine_Transform.get_worldToLocalMatrix(&pIStack_f0,t);
												pvStack_a8 = pvStack_e8;
												pIStack_b0 = pIStack_f0;
												pvStack_98 = pvStack_d8;
												pIStack_a0 = pIStack_e0;
												pvStack_88 = pvStack_c8;
												pIStack_90 = pIStack_d0;
												pvStack_78 = pvStack_b8;
												pIStack_80 = pIStack_c0;
												if (pUVar18 == null) break;
												UnityEngine_Transform.get_localToWorldMatrix(&pIStack_f0,pUVar18);
												pvStack_228 = pvStack_e8;
												pIStack_230 = pIStack_f0;
												pvStack_218 = pvStack_d8;
												pIStack_220 = pIStack_e0;
												pvStack_208 = pvStack_c8;
												pIStack_210 = pIStack_d0;
												pvStack_1f8 = pvStack_b8;
												pIStack_200 = pIStack_c0;
												pvStack_1e8 = pvStack_a8;
												pIStack_1f0 = pIStack_b0;
												pvStack_1d8 = pvStack_98;
												pIStack_1e0 = pIStack_a0;
												pvStack_1c8 = pvStack_88;
												pIStack_1d0 = pIStack_90;
												pvStack_1b8 = pvStack_78;
												pIStack_1c0 = pIStack_80;
												UnityEngine_Matrix4x4.op_Multiply(&pIStack_130, &pIStack_1f0, &pIStack_230);
												pvStack_c8 = pvStack_108;
												pIStack_d0 = pIStack_110;
												pvStack_b8 = pvStack_f8;
												pIStack_c0 = pIStack_100;
												pvStack_e8 = pvStack_128;
												pIStack_f0 = pIStack_130;
												pvStack_d8 = pvStack_118;
												pIStack_e0 = pIStack_120;
												__this_01[5].monitor = pvStack_108;
												__this_01[5].klass = pIStack_110;
												__this_01[6].monitor = pvStack_f8;
												__this_01[6].klass = pIStack_100;
												__this_01[3].monitor = pvStack_128;
												__this_01[3].klass = pIStack_130;
												__this_01[4].monitor = pvStack_118;
												__this_01[4].klass = pIStack_120;
											}
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
										if (bVar2) {
											if (__this_00 == null) break;
											bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(__this_00,x_00,(Il2CppObject **)&pIStack_68,  Method_System_Collections_Generic_Dictionary<MagazineType,_GameObject>_TryGetValue__);
											if (bVar2) {
												__this_01[2].klass = pIStack_68;
												func_0x026009b8();
											}
										}
										if ((Wardraft_Cosmetics_MagGunInfo_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar5 = Wardraft_Cosmetics_MagGunInfo.byKey;
										if (pSVar5 == null) break;
										System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar5, key,__this_01,  Method_System_Collections_Generic_Dictionary<string,_MagGunInfo>_set_Item__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
										if (bVar2) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Object.op_Inequality(pUVar14,null);
											if (bVar2) {
												if ((Wardraft_Cosmetics_MagGunInfo_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar4 = Wardraft_Cosmetics_MagGunInfo.byType;
												if (pSVar4 == null) break;
												bVar2 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey( pSVar4,x_00,  Method_System_Collections_Generic_Dictionary<MagazineType,_MagGunInfo>_ContainsKey__);
												if (!bVar2) {
													if ((Wardraft_Cosmetics_MagGunInfo_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pSVar4 = Wardraft_Cosmetics_MagGunInfo.byType;
													if (pSVar4 == null) break;
													System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar4,x_00,__this_01,  Method_System_Collections_Generic_Dictionary<MagazineType,_MagGunInfo>_set_Item__);
												}
											}
										}
									}
								}
							}
		LAB_02bb861c:
							uVar1 = (uint)pWVar13.Length;
							uVar11 = (ulong)uVar1;
							uVar16 = uVar16 + 1;
							if ((long)(int)uVar1 <= (long)uVar16) {
								return;
							}
						} while( true );
					}
				}
		LAB_02bb864c:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static int HolderActorOf(Grabbable g)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		VirtualInvokeData *pVVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Wardraft_Network_Items_IItemTransport_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Network_Items_IItemTransport_o *pWVar8;
		Wardraft_Network_Items_ItemNetwork_o *this;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(g,null);
		if (!bVar2) {
			this = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(g);
			method_00 = extraout_x1_00;
			if ((bVar2) || (bVar2 = Wardraft_Interaction_Grabbable.get_StowedLocally(g), method_00 = extraout_x1_01, bVar2)) {
				if ((this == null) || ((this._Active_k__BackingField == false || (iVar3 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00), iVar3 < 1)))) {
					return -1;
				}
				pWVar8 = this._Transport_k__BackingField;
				pWVar5 = pWVar8.klass;
				uVar1._0_1_ = (pWVar5._2).rank;
				uVar1._1_1_ = (pWVar5._2).minimumAlignment;
				uVar6 = (ulong)uVar1;
				if (uVar6 != 0) {
					piVar7 = &((pWVar5._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
							pVVar4 = pWVar5.vtable + (*piVar7 + 2);
							goto LAB_0278e104;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Network_Items_IItemTransport_TypeInfo,2);
		LAB_0278e104:
				iVar3 = (*pVVar4.methodPtr)(pWVar8,pVVar4.method);
				return iVar3;
			}
			if ((this != null) && (this._Active_k__BackingField != false)) {
				item =  UnityEngine_Component.GetComponent<object>(g,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(item,null);
				if (!bVar2) {
					iVar3 = Wardraft_Network_Items_ItemNetwork.HeldByOther(this,item,(bool *)&stack0xffffffffffffffec,in_x3);
					if (iVar3 == 0) {
						iVar3 = Wardraft_Network_Items_ItemNetwork.StowedByOther(this,item,(int *)&stack0xffffffffffffffe8,in_x3);
					}
					return iVar3;
				}
			}
		}
		return 0;
	}

	[CompilerGenerated]
	public static ItemNetwork get_Main()
	{
		return Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
	}

	[CompilerGenerated]
	public static void set_Main(ItemNetwork value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar4;

		Wardraft_Network_Items_ItemNetwork._Main_k__BackingField = value;
		pWVar4 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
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

	public static int Encode(int actor, int mode)
	{
		return mode + actor * 8;
	}

	public static int ActorOf(int value)
	{
		return value >> 3;
	}

	public static int ModeOf(int value)
	{
		return value & 7;
	}

	public static int StowMode(int slot)
	{
		int iVar1;
		int iVar2;

		iVar2 = 4;
		if (slot == 2) {
			iVar2 = 5;
		}
		iVar1 = 3;
		if (slot != 0) {
			iVar1 = iVar2;
		}
		return iVar1;
	}

	[CompilerGenerated]
	public IItemTransport get_Transport()
	{
		return this._Transport_k__BackingField;
	}

	[CompilerGenerated]
	public bool get_Active()
	{
		return this._Active_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Active(bool value)
	{
		this._Active_k__BackingField = value;
		return;
	}

	public int get_LocalActor()
	{
		ushort uVar1;
		int iVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Network_Items_IItemTransport_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Network_Items_IItemTransport_o *pWVar7;
		undefined1 auVar8 [16];

		auVar8._8_8_ = method;
		auVar8._0_8_ = this;
		pWVar7 = this._Transport_k__BackingField;
		if (pWVar7 == null) {
			ThrowNullReferenceException(auVar8._0_8_,auVar8._8_8_);
		}
		pWVar4 = pWVar7.klass;
		uVar1._0_1_ = (pWVar4._2).rank;
		uVar1._1_1_ = (pWVar4._2).minimumAlignment;
		uVar5 = (ulong)uVar1;
		if (uVar5 != 0) {
			piVar6 = &((pWVar4._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
					pVVar3 = pWVar4.vtable + (*piVar6 + 2);
					goto LAB_0278e104;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Network_Items_IItemTransport_TypeInfo,2);
		LAB_0278e104:
		iVar2 = (*pVVar3.methodPtr)(pWVar7,pVVar3.method);
		return iVar2;
	}

	public IReadOnlyList<NetworkedGrabbable> get_Items()
	{
		return this.list;
	}

	[CompilerGenerated]
	public Vector3 get_WorldOrigin()
	{
		return this._WorldOrigin_k__BackingField;
	}

	[CompilerGenerated]
	public void set_WorldOrigin(Vector3 value)
	{
		(this._WorldOrigin_k__BackingField).x = value.x;
		(this._WorldOrigin_k__BackingField).y = value.y;
		(this._WorldOrigin_k__BackingField).z = value.z;
		return;
	}

	public Vector3 ToWire(Vector3 world)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = world.x - (this._WorldOrigin_k__BackingField).x;
		UVar1.y = world.y - (this._WorldOrigin_k__BackingField).y;
		UVar1.z = world.z - (this._WorldOrigin_k__BackingField).z;
		return UVar1;
	}

	public Vector3 FromWire(Vector3 wire)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = wire.x + (this._WorldOrigin_k__BackingField).x;
		UVar1.y = wire.y + (this._WorldOrigin_k__BackingField).y;
		UVar1.z = wire.z + (this._WorldOrigin_k__BackingField).z;
		return UVar1;
	}

	[CompilerGenerated]
	public int get_MessagesSent()
	{
		return this._MessagesSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_MessagesSent(int value)
	{
		this._MessagesSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_BytesSent()
	{
		return this._BytesSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BytesSent(int value)
	{
		this._BytesSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_DriftReclaims()
	{
		return this._DriftReclaims_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DriftReclaims(int value)
	{
		this._DriftReclaims_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_OwnValueFixes()
	{
		return this._OwnValueFixes_k__BackingField;
	}

	[CompilerGenerated]
	private void set_OwnValueFixes(int value)
	{
		this._OwnValueFixes_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_DriftLosses()
	{
		return this._DriftLosses_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DriftLosses(int value)
	{
		this._DriftLosses_k__BackingField = value;
		return;
	}

	public void .ctor(IItemTransport transport, string name = "ItemNetwork")
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *__this_00;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o **ppSVar4;
		Wardraft_Network_Items_IItemTransport_o *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_TypeInfo,transport);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>__ctor__);
		ppSVar4 = &this.items;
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

	public void Register(NetworkedGrabbable item)
	{
		uint uVar1;
		UnityEngine_Object_o *pUVar2;
		bool bVar3;
		System_Object_array *args;
		long lVar4;
		Il2CppObject *pIVar5;
		System_Collections_Generic_List_NetworkedGrabbable__o *__this_00;
		System_String_array *values;
		undefined8 uVar6;
		MethodInfo *pMVar7;
		Wardraft_Network_Items_NetworkedGrabbable_array *pWVar8;
		System_String_o *pSVar9;
		int iStack_34;
		UnityEngine_Object_o *pUStack_28;

		pUStack_28 = 0x0;
		if (item != null) {
			if (item.itemId < 1) {
				values = func_0x02600adc(string___TypeInfo,5);
				if (values != null) {
					if ((int)values.Length != 0) {
						values[0] = "[";
						func_0x026009b8(values.m_Items);
						if (1 < (uint)values.Length) {
							values[1] = this.Name;
							func_0x026009b8(values.m_Items + 1);
							if (2 < (uint)values.Length) {
								values[2] = "] '";
								func_0x026009b8(values.m_Items + 2);
								pSVar9 = UnityEngine_Object.get_name(item);
								if (3 < (uint)values.Length) {
									values[3] = pSVar9;
									func_0x026009b8(values.m_Items + 3,pSVar9);
									if (4 < (uint)values.Length) {
										values[4] = "' has no item id, so it is NOT networked. Run Tools > WARDRAFT > Network > Setup Networked Items.";
										func_0x026009b8();
										pSVar9 = System_String.Concat(values);
		LAB_0278ec70:
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.LogError(pSVar9,item);
										return;
									}
								}
							}
						}
					}
					goto LAB_0278ed0c;
				}
			}
			else if (this.items != null) {
				bVar3 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.items, item.itemId,(Il2CppObject **)&pUStack_28,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_TryGetValue__);
				pUVar2 = pUStack_28;
				if (bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar2,null);
					pUVar2 = pUStack_28;
					if (bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar2,item);
						if (bVar3) {
							args = func_0x02600adc(object___TypeInfo,5);
							if (args == null) goto LAB_0278ed08;
							pSVar9 = this.Name;
							if ((pSVar9 != null) && (lVar4 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_0278ed10:
								uVar6 = func_0x02600cac();
								FUN_02600b5c(uVar6,0);
							}
							if ((int)args.Length != 0) {
								args[0] = pSVar9;
								func_0x026009b8(args.m_Items,pSVar9);
								pSVar9 = UnityEngine_Object.get_name(item);
								if ((pSVar9 != null) && (lVar4 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_0278ed10;
								if (1 < (uint)args.Length) {
									args[1] = pSVar9;
									func_0x026009b8(args.m_Items + 1,pSVar9);
									if (pUStack_28 == null) goto LAB_0278ed08;
									pSVar9 = UnityEngine_Object.get_name(pUStack_28);
									if ((pSVar9 != null) && (lVar4 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_0278ed10;
									if (2 < (uint)args.Length) {
										args[2] = pSVar9;
										func_0x026009b8(args.m_Items + 2,pSVar9);
										iStack_34 = item.itemId;
										pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_34);
										if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_0278ed10;
										if (3 < (uint)args.Length) {
											args[3] = pIVar5;
											func_0x026009b8(args.m_Items + 3,pIVar5);
											pSVar9 = UnityEngine_Object.get_name(item);
											if ((pSVar9 != null) && (lVar4 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_0278ed10;
											if (4 < (uint)args.Length) {
												args[4] = pSVar9;
												func_0x026009b8(args.m_Items + 4,pSVar9);
												pSVar9 = System_String.Format("[{0}] '{1}' and '{2}' share item id {3}, so '{4}' is NOT networked. ",args);
												pSVar9 = System_String.Concat(pSVar9,"Run Tools > WARDRAFT > Network > Setup Networked Items.");
												goto LAB_0278ec70;
											}
										}
									}
								}
							}
		LAB_0278ed0c:
							ThrowIndexOutOfRangeException();
						}
					}
				}
				if (this.items != null)
				{
					System_Collections_Generic_Dictionary<int,_object>.set_Item(this.items, item.itemId,item,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_set_Item__);
					if (this.list != null) {
						bVar3 = System_Collections_Generic_List<object>.Contains(this.list, item,  Method_System_Collections_Generic_List<NetworkedGrabbable>_Contains__);
						pMVar7 = Method_System_Collections_Generic_List<NetworkedGrabbable>_Add__;
						if (bVar3) {
		LAB_0278ecb8:
							pMVar7 = 0x0;
							Wardraft_Network_Items_NetworkedGrabbable.Bind(item,this);
							if (this._Active_k__BackingField != false) {
								Wardraft_Network_Items_NetworkedGrabbable.ResetNetworkState(item);
							}
							if (item.itemId < 0x8000) {
								return;
							}
							Wardraft_Network_Items_ItemNetwork.OnRuntimeRegistered(this,item,pMVar7);
							return;
						}
						__this_00 = this.list;
						if (__this_00 != null) {
							pWVar8 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pWVar8 != null) {
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pWVar8.Length) {
									__this_00._size = uVar1 + 1;
									pWVar8[(int)uVar1] = item;
									func_0x026009b8(pWVar8.m_Items + (int)uVar1,item);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(__this_00, item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
								}
								goto LAB_0278ecb8;
							}
						}
					}
				}
			}
		}
		LAB_0278ed08:
		ThrowNullReferenceException();
	}

	public void Unregister(NetworkedGrabbable item)
	{
		UnityEngine_Object_o *x;
		bool bVar1;
		UnityEngine_Object_o *pUStack_28;

		pUStack_28 = 0x0;
		if ((item != null) && (this.items != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.items, item.itemId,(Il2CppObject **)&pUStack_28,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_TryGetValue__);
			x = pUStack_28;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,item);
				if (bVar1) {
					if (this.items == null) goto LAB_0278f0c4;
					System_Collections_Generic_Dictionary<int,_object>.Remove(this.items, item.itemId,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_Remove__);
				}
			}
			if (this.list != null) {
				System_Collections_Generic_List<object>.Remove(this.list,item,  Method_System_Collections_Generic_List<NetworkedGrabbable>_Remove__);
				return;
			}
		}
		LAB_0278f0c4:
		ThrowNullReferenceException();
	}

	public NetworkedGrabbable Find(int id)
	{
		bool bVar1;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_28;

		pWStack_28 = 0x0;
		if (this.items != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.items,id, (Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_TryGetValue__);
			if (!bVar1) {
				pWStack_28 = 0x0;
			}
			return pWStack_28;
		}
		ThrowNullReferenceException();
	}

	public void Tick(float deltaTime)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		byte bVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		int iVar9;
		VirtualInvokeData *pVVar10;
		System_Collections_Generic_List_NetworkedGrabbable__o *pSVar11;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar12;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar13;
		Il2CppObject *arg2;
		System_String_o *pSVar14;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar15;
		MethodInfo *in_x5;
		Wardraft_Network_Items_IItemTransport_c *pWVar16;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar17;
		ulong uVar18;
		int *piVar19;
		Wardraft_Network_Items_IItemTransport_o *pWVar20;
		System_String_o *pSVar21;
		Il2CppClass *x_00;
		System_String_o *arg0;
		float fVar22;
		float fVar23;
		float fVar24;
		undefined1 auVar25 [16];

		pWVar20 = this._Transport_k__BackingField;
		if (pWVar20 != null) {
			pWVar16 = pWVar20.klass;
			uVar1._0_1_ = (pWVar16._2).rank;
			uVar1._1_1_ = (pWVar16._2).minimumAlignment;
			uVar18 = (ulong)uVar1;
			if (uVar18 != 0) {
				piVar19 = &((pWVar16._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
						pVVar10 = pWVar16.vtable + *piVar19;
						goto LAB_0278f20c;
					}
					uVar18 = uVar18 - 1;
					piVar19 = piVar19 + 4;
				} while (uVar18 != 0);
			}
			pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,Wardraft_Network_Items_IItemTransport_TypeInfo,0);
		LAB_0278f20c:
			bVar5 = (*pVVar10.methodPtr)(pWVar20,pVVar10.method);
			pMVar15 = method_00;
			if ((bool)(bVar5 & 1) != (this._Active_k__BackingField != false)) {
				if ((bVar5 & 1) == 0) {
					Wardraft_Network_Items_ItemNetwork.Deactivate(this,method_00);
					pMVar15 = extraout_x1_00;
				}
				else {
					Wardraft_Network_Items_ItemNetwork.Activate(this,method_00);
					pMVar15 = extraout_x1;
				}
			}
			Wardraft_Network_Items_ItemNetwork.TickExpiry(this,pMVar15);
			if (this._Active_k__BackingField == false) {
				return;
			}
			fVar22 = UnityEngine_Time.get_time();
			pSVar11 = this.list;
			if (pSVar11 != null) {
				iVar7 = pSVar11._size + -1;
				if (iVar7 < 0) {
		LAB_0278f368:
					if (this.nextDriftCheck <= fVar22) {
						pSVar11 = this.list;
						this.nextDriftCheck = fVar22 + 1.0;
						if (pSVar11 == null) goto LAB_0278f498;
						iVar7 = pSVar11._size + -1;
						if (-1 < iVar7) {
							do {
								if (iVar7 < pSVar11._size) {
									x =  System_Collections_Generic_List<object>.get_Item(pSVar11,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar6 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar6) {
										if (this.list == null) break;
										pMVar15 = Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__;
										pWVar12 =  System_Collections_Generic_List<object>.get_Item(this.list, iVar7, Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
										Wardraft_Network_Items_ItemNetwork.CheckDrift(this,pWVar12,pMVar15);
									}
								}
								iVar7 = iVar7 + -1;
								if (iVar7 < 0) goto LAB_0278f40c;
								pSVar11 = this.list;
							} while (pSVar11 != null);
							goto LAB_0278f498;
						}
					}
		LAB_0278f40c:
					pSVar11 = this.list;
					if (pSVar11 != null) {
						iVar7 = 0;
						while (iVar7 < pSVar11._size) {
							pIVar13 = System_Collections_Generic_List<object>.get_Item(pSVar11,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
							if (pIVar13 == null) goto LAB_0278f498;
							x_00 = pIVar13[3].klass;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar6 = UnityEngine_Object.op_Inequality(x_00,null);
							if (bVar6) {
								if (((this.list == null) || (pIVar13 = System_Collections_Generic_List<object>.get_Item(this.list, iVar7, Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__), pIVar13 == null)) || (pIVar13[3].klass == null)) goto LAB_0278f498;
								Wardraft_Network_Items_NetworkedGun.NetTick(pIVar13[3].klass,fVar22);
							}
							pSVar11 = this.list;
							iVar7 = iVar7 + 1;
							if (pSVar11 == null) goto LAB_0278f498;
						}
						pWVar20 = this._Transport_k__BackingField;
						if (pWVar20 != null) {
							pWVar16 = pWVar20.klass;
							uVar2._0_1_ = (pWVar16._2).rank;
							uVar2._1_1_ = (pWVar16._2).minimumAlignment;
							uVar18 = (ulong)uVar2;
							if (uVar18 == 0) goto LAB_0278f4d4;
							piVar19 = &((pWVar16._1).interfaceOffsets).offset;
							goto LAB_0278f4bc;
						}
					}
				}
				else {
					do {
						pWVar12 =  System_Collections_Generic_List<object>.get_Item(pSVar11,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						pMVar15 = 0x0;
						bVar6 = UnityEngine_Object.op_Equality(pWVar12,null);
						if (bVar6) {
							if (this.list == null) break;
							System_Collections_Generic_List<object>.RemoveAt(this.list,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_RemoveAt__);
						}
						else {
							Wardraft_Network_Items_ItemNetwork.Reconcile(this,pWVar12,fVar22,pMVar15);
							Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,pWVar12,pMVar15);
						}
						iVar7 = iVar7 + -1;
						if (iVar7 < 0) goto LAB_0278f368;
						pSVar11 = this.list;
					} while (pSVar11 != null);
				}
			}
		}
		LAB_0278f498:
		ThrowNullReferenceException();
		while( true ) {
			uVar18 = uVar18 - 1;
			piVar19 = piVar19 + 4;
			if (uVar18 == 0) break;
		LAB_0278f4bc:
			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
				pVVar10 = pWVar16.vtable + (*piVar19 + 6);
				goto LAB_0278f510;
			}
		}
		LAB_0278f4d4:
		pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,Wardraft_Network_Items_IItemTransport_TypeInfo,6);
		LAB_0278f510:
		fVar22 = (float)(*pVVar10.methodPtr)(pWVar20,pVVar10.method);
		if (fVar22 <= 1.0) {
			fVar22 = 1.0;
		}
		fVar22 = 1.0 / fVar22;
		fVar23 = this.streamTimer + deltaTime;
		this.streamTimer = fVar23;
		pMVar15 = method_01;
		if (fVar22 <= fVar23) {
			fVar24 = fVar23 - fVar22;
			if (fVar22 <= fVar23 - fVar22) {
				fVar24 = fVar22;
			}
			this.streamTimer = fVar24;
			Wardraft_Network_Items_ItemNetwork.SendStream(this,fVar22,method_01);
			pMVar15 = extraout_x1_01;
		}
		Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,pMVar15);
		Wardraft_Network_Items_ItemNetwork.TickImpacts(this,method_02);
		if (0.0 <= this.reaskSince) {
			fVar22 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar22 - this.reaskSince <= 20.0) {
				pWVar20 = this._Transport_k__BackingField;
				if (pWVar20 == null) {
		LAB_02792fe4:
					ThrowNullReferenceException();
				}
				pWVar16 = pWVar20.klass;
				uVar3._0_1_ = (pWVar16._2).rank;
				uVar3._1_1_ = (pWVar16._2).minimumAlignment;
				uVar18 = (ulong)uVar3;
				if (uVar18 != 0) {
					piVar19 = &((pWVar16._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
							pVVar10 = pWVar16.vtable + (*piVar19 + 3);
							goto LAB_02792dc4;
						}
						uVar18 = uVar18 - 1;
						piVar19 = piVar19 + 4;
					} while (uVar18 != 0);
				}
				pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_02792dc4:
				iVar7 = (*pVVar10.methodPtr)(pWVar20,pVVar10.method);
				if ((iVar7 != 0) && (iVar7 != this.reaskLeaver)) {
					iVar8 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_03);
					if (iVar7 != iVar8) {
						pWVar20 = this._Transport_k__BackingField;
						if (pWVar20 == null) goto LAB_02792fe4;
						pWVar16 = pWVar20.klass;
						uVar4._0_1_ = (pWVar16._2).rank;
						uVar4._1_1_ = (pWVar16._2).minimumAlignment;
						uVar18 = (ulong)uVar4;
						if (uVar18 != 0) {
							piVar19 = &((pWVar16._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar10 = pWVar16.vtable + (*piVar19 + 4);
									goto LAB_02792e50;
								}
								uVar18 = uVar18 - 1;
								piVar19 = piVar19 + 4;
							} while (uVar18 != 0);
						}
						pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,Wardraft_Network_Items_IItemTransport_TypeInfo,4);
		LAB_02792e50:
						uVar18 = (*pVVar10.methodPtr)(pWVar20,iVar7,pVVar10.method);
						if ((uVar18 & 1) == 0) {
							return;
						}
					}
					this.askedMaster = iVar7;
					this.reaskSince = -1.0;
					pWVar17 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					iVar8 = pWVar17._SnapshotReasks_k__BackingField;
					if (cRam0000000005e0969d == '\0') {
						func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
						cRam0000000005e0969d = '\x01';
						pWVar17 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					}
					pWVar17._SnapshotReasks_k__BackingField = iVar8 + 1;
					arg0 = this.Name;
					auVar25 = func_0x02600b74(int_TypeInfo,&stack0xffffffffffffffc8);
					iVar8 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,auVar25._8_8_);
					pSVar21 = "[{0}] the master we asked (actor {1}) left inside our join window: asking {2} for the item records again.";
					pSVar14 = "everybody (we are the master now)";
					if (iVar7 != iVar8) {
						pSVar14 = System_Int32.ToString((int)&stack0xffffffffffffffcc);
						pSVar14 = System_String.Concat("the new master ",pSVar14);
					}
					pSVar21 = System_String.Format(pSVar21,arg0,auVar25._0_8_,pSVar14);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar21);
					auVar25 = func_0x02600adc(byte___TypeInfo,0);
					iVar9 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,auVar25._8_8_);
					iVar8 = 0;
					if (iVar7 != iVar9) {
						iVar8 = iVar7;
					}
					Wardraft_Network_Items_ItemNetwork.Send(this,0x9c,auVar25._0_8_,true,iVar8,in_x5);
				}
			}
			else {
				this.reaskSince = -1.0;
				pSVar21 = this.Name;
				pIVar13 = func_0x02600b74(int_TypeInfo,&stack0xffffffffffffffc8);
				arg2 = func_0x02600b74(float_TypeInfo,&stack0xffffffffffffffc4);
				pSVar21 = System_String.Format("[{0}] item re-ask after actor {1} left: no new master in {2:F0} s, given up.",pSVar21,pIVar13,arg2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar21);
			}
		}
		return;
	}

	private void Activate()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		System_Action_int__int__o *__this_00;
		VirtualInvokeData *pVVar6;
		System_Byte_array *payload;
		System_Object_array *args;
		long lVar7;
		Il2CppObject *pIVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Interaction_HandGrabber_o *hand;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		Wardraft_Network_Items_IItemTransport_c *pWVar10;
		Wardraft_Interaction_Grabbable_o *pWVar11;
		System_Action_o *pSVar12;
		ulong uVar13;
		int *piVar14;
		Wardraft_Network_Items_IItemTransport_o *pWVar15;
		System_String_o *pSVar16;
		float fVar17;
		undefined4 uStack_a0;
		int iStack_9c;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		Wardraft_Network_Items_ItemNetwork.DestroyAllRuntimeItems(this,method);
		this._Active_k__BackingField = true;
		this.streamTimer = 0.0;
		iVar5 = UnityEngine_Random.Range(0,0x200);
		this.runtimeCounter = iVar5;
		fVar17 = UnityEngine_Time.get_time();
		this.nextDriftCheck = fVar17 + 1.0;
		if (this.list != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.list,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
			SStack_80._list =  CONCAT44(SStack_98._list._4_4_,(int)SStack_98._list);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._current = SStack_98._current;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), bVar4) {
				Wardraft_Network_Items_NetworkedGrabbable.ResetNetworkState(SStack_80._current);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
			pWVar15 = this._Transport_k__BackingField;
			__this_00 = func_0x02600c80(System_Action<int,_int>_TypeInfo);
			method_01 = 0x0;
			System_Action<int,_int>.ctor(__this_00,this, (longlong)Method_Wardraft_Network_Items_ItemNetwork_<Activate>b__73_0__, 0x0);
			if (pWVar15 != null) {
				pWVar10 = pWVar15.klass;
				uVar1._0_1_ = (pWVar10._2).rank;
				uVar1._1_1_ = (pWVar10._2).minimumAlignment;
				uVar13 = (ulong)uVar1;
				if (uVar13 != 0) {
					piVar14 = &((pWVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
							pVVar6 = pWVar10.vtable + (*piVar14 + 0xb);
							goto LAB_0278f7e0;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar15,Wardraft_Network_Items_IItemTransport_TypeInfo,0xb);
		LAB_0278f7e0:
				hand = pVVar6.method;
				(*pVVar6.methodPtr)(pWVar15,__this_00);
				if (this.list != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.list,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
					SStack_80._list =  CONCAT44(SStack_98._list._4_4_,(int)SStack_98._list);
					SStack_80._index = SStack_98._index;
					SStack_80._version = SStack_98._version;
					SStack_80._current = SStack_98._current;
					while( true ) {
						bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
						pIVar8 = SStack_80._current;
						if (!bVar4) break;
						bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(*(Wardraft_Interaction_Grabbable_o **)((long)SStack_80._current + 0x28));
						if (bVar4) {
							pWVar11 = *(Wardraft_Interaction_Grabbable_o **)((long)pIVar8 + 0x28);
							hand = pWVar11._Holder_k__BackingField;
							Wardraft_Network_Items_ItemNetwork.LocalGrabbed(this,pIVar8,hand,method_01);
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
					if (this.list != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.list,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
						SStack_80._list =  CONCAT44(SStack_98._list._4_4_,(int)SStack_98._list);
						SStack_80._index = SStack_98._index;
						SStack_80._version = SStack_98._version;
						SStack_80._current = SStack_98._current;
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), bVar4) {
							Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,SStack_80._current, hand);
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
						payload = func_0x02600adc(byte___TypeInfo,0);
						Wardraft_Network_Items_ItemNetwork.Send(this,0x9c,payload,true,0,in_x5);
						fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
						pWVar15 = this._Transport_k__BackingField;
						this.snapshotAskedAt = fVar17;
						if (pWVar15 != null) {
							pWVar10 = pWVar15.klass;
							uVar2._0_1_ = (pWVar10._2).rank;
							uVar2._1_1_ = (pWVar10._2).minimumAlignment;
							uVar13 = (ulong)uVar2;
							if (uVar13 != 0) {
								piVar14 = &((pWVar10._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
										pVVar6 = pWVar10.vtable + (*piVar14 + 3);
										goto LAB_0278f940;
									}
									uVar13 = uVar13 - 1;
									piVar14 = piVar14 + 4;
								} while (uVar13 != 0);
							}
							pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar15,Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_0278f940:
							iVar5 = (*pVVar6.methodPtr)(pWVar15,pVVar6.method);
							this.askedMaster = iVar5;
							this.reaskSince = -1.0;
							args = func_0x02600adc(object___TypeInfo,4);
							if (args != null) {
								pSVar16 = this.Name;
								if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_0278fb8c;
								if ((int)args.Length == 0) goto LAB_0278fb88;
								args[0] = pSVar16;
								func_0x026009b8(args.m_Items,pSVar16);
								if (this.list == null) goto LAB_0278fb84;
								SStack_98._list._0_4_ = this.list._size;
								pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_98);
								if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_0278fb8c:
									uVar9 = func_0x02600cac();
									FUN_02600b5c(uVar9,0);
								}
								if (1 < (uint)args.Length) {
									args[1] = pIVar8;
									func_0x026009b8(args.m_Items + 1,pIVar8);
									iStack_9c = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
									pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_9c);
									if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_0278fb8c;
									if (2 < (uint)args.Length) {
										args[2] = pIVar8;
										func_0x026009b8(args.m_Items + 2,pIVar8);
										pWVar15 = this._Transport_k__BackingField;
										if (pWVar15 == null) goto LAB_0278fb84;
										pWVar10 = pWVar15.klass;
										uVar3._0_1_ = (pWVar10._2).rank;
										uVar3._1_1_ = (pWVar10._2).minimumAlignment;
										uVar13 = (ulong)uVar3;
										if (uVar13 != 0) {
											piVar14 = &((pWVar10._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
													pVVar6 = pWVar10.vtable + (*piVar14 + 3);
													goto LAB_0278faa0;
												}
												uVar13 = uVar13 - 1;
												piVar14 = piVar14 + 4;
											} while (uVar13 != 0);
										}
										pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar15,Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_0278faa0:
										uStack_a0 = (*pVVar6.methodPtr)(pWVar15,pVVar6.method);
										pIVar8 = func_0x02600b74(int_TypeInfo,&uStack_a0);
										if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_0278fb8c;
										if (3 < (uint)args.Length) {
											args[3] = pIVar8;
											func_0x026009b8(args.m_Items + 3,pIVar8);
											pSVar16 = System_String.Format("[{0}] Item networking ON ({1} items, I am actor {2}, master {3}).",args);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar16);
											pSVar12 = this.SessionChanged;
											if (pSVar12 != null) {
												(*(code *)pSVar12.invoke_impl)(pSVar12.method_code,pSVar12.method);
											}
											return;
										}
									}
								}
		LAB_0278fb88:
								ThrowIndexOutOfRangeException();
							}
						}
					}
				}
			}
		}
		LAB_0278fb84:
		ThrowNullReferenceException();
	}

	private void Deactivate()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		System_String_o *message;
		MethodInfo *extraout_x1;
		System_Action_o *pSVar3;
		Wardraft_Network_Items_NetworkedGun_o *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		this._Active_k__BackingField = false;
		Wardraft_Network_Items_ItemNetwork.DestroyAllRuntimeItems(this,method);
		if (this.list != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,this.list,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
			SStack_70._index = SStack_88._index;
			SStack_70._version = SStack_88._version;
			SStack_70._list = SStack_88._list;
			SStack_70._current = SStack_88._current;
			while( true ) {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
				pIVar1 = SStack_70._current;
				if (!bVar2) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
					message = System_String.Concat("[",this.Name,"] Item networking OFF (everything is local again).");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(message);
					pSVar3 = this.SessionChanged;
					if (pSVar3 != null) {
						(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
					}
					return;
				}
				if (SStack_70._current == null) break;
				Wardraft_Network_Items_NetworkedGrabbable.ResetNetworkState(SStack_70._current);
				Wardraft_Interaction_Grabbable.SetNetworkState(*(Wardraft_Interaction_Grabbable_o **)((long)pIVar1 + 0x28),true,false);
				x = *(Wardraft_Network_Items_NetworkedGun_o **)((long)pIVar1 + 0x30);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					Wardraft_Network_Items_NetworkedGun.SetAuthority(*(Wardraft_Network_Items_NetworkedGun_o **)((long)pIVar1 + 0x30),true);
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public int HeldByOther(NetworkedGrabbable item, out bool left)
	{
		uint uVar1;
		int iVar2;
		ushort uVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		Wardraft_Network_Items_NetworkedGrabbable_o *extraout_x1;
		Wardraft_Network_Items_NetworkedGrabbable_o *method_00;
		Wardraft_Network_Items_IItemTransport_c *pWVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Network_Items_IItemTransport_o *pWVar9;

		method_00 = item;
		*left = false;
		if (item != null) {
			if ((item.hasConfirmed != false) && (item.releasedEarly == false)) {
				uVar1 = item.confirmed & 7;
				if (uVar1 - 1 < 2) {
					iVar2 = item.confirmed >> 3;
					iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
					if (iVar2 == 0) {
						return 0;
					}
					if (iVar2 == iVar4) {
						return 0;
					}
					pWVar9 = this._Transport_k__BackingField;
					if (pWVar9 == null) goto LAB_02793684;
					pWVar6 = pWVar9.klass;
					uVar3._0_1_ = (pWVar6._2).rank;
					uVar3._1_1_ = (pWVar6._2).minimumAlignment;
					uVar7 = (ulong)uVar3;
					if (uVar7 != 0) {
						piVar8 = &((pWVar6._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
								pVVar5 = pWVar6.vtable + (*piVar8 + 4);
								goto LAB_02793648;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Network_Items_IItemTransport_TypeInfo,4);
		LAB_02793648:
					uVar7 = (*pVVar5.methodPtr)(pWVar9,iVar2,pVVar5.method);
					if ((uVar7 & 1) != 0) {
						*left = uVar1 == 1;
						return iVar2;
					}
				}
			}
			return 0;
		}
		LAB_02793684:
		ThrowNullReferenceException();
	}

	public int StowedByOther(NetworkedGrabbable item, out int slot)
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		ushort uVar4;
		int iVar5;
		VirtualInvokeData *pVVar6;
		Wardraft_Network_Items_NetworkedGrabbable_o *extraout_x1;
		Wardraft_Network_Items_NetworkedGrabbable_o *method_00;
		Wardraft_Network_Items_IItemTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Network_Items_IItemTransport_o *pWVar10;

		method_00 = item;
		*slot = 0;
		if (item != null) {
			if ((item.hasConfirmed != false) && (item.releasedEarly == false)) {
				uVar1 = item.confirmed & 7;
				if (uVar1 - 3 < 3) {
					iVar2 = item.confirmed >> 3;
					iVar5 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
					if (iVar2 == 0) {
						return 0;
					}
					if (iVar2 == iVar5) {
						return 0;
					}
					pWVar10 = this._Transport_k__BackingField;
					if (pWVar10 == null) goto LAB_027937b4;
					pWVar7 = pWVar10.klass;
					uVar4._0_1_ = (pWVar7._2).rank;
					uVar4._1_1_ = (pWVar7._2).minimumAlignment;
					uVar8 = (ulong)uVar4;
					if (uVar8 != 0) {
						piVar9 = &((pWVar7._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
								pVVar6 = pWVar7.vtable + (*piVar9 + 4);
								goto LAB_0279376c;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Network_Items_IItemTransport_TypeInfo,4);
		LAB_0279376c:
					uVar8 = (*pVVar6.methodPtr)(pWVar10,iVar2,pVVar6.method);
					if ((uVar8 & 1) != 0) {
						iVar5 = 1;
						if (uVar1 == 5) {
							iVar5 = 2;
						}
						iVar3 = 0;
						if (uVar1 != 3) {
							iVar3 = iVar5;
						}
						*slot = iVar3;
						return iVar2;
					}
				}
			}
			return 0;
		}
		LAB_027937b4:
		ThrowNullReferenceException();
	}

	public int OwnedByOther(NetworkedGrabbable item)
	{
		int iVar1;
		MethodInfo *in_x3;
		int iStack_18;
		bool abStack_14 [4];

		abStack_14[0] = false;
		iStack_18 = 0;
		iVar1 = Wardraft_Network_Items_ItemNetwork.HeldByOther(this,item,abStack_14,in_x3);
		if (iVar1 == 0) {
			iVar1 = Wardraft_Network_Items_ItemNetwork.StowedByOther(this,item,&iStack_18,in_x3);
		}
		return iVar1;
	}

	public int Authority(NetworkedGrabbable item)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		VirtualInvokeData *pVVar6;
		MethodInfo *method_00;
		Wardraft_Network_Items_IItemTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Network_Items_IItemTransport_o *pWVar10;
		Wardraft_Network_Items_NetworkedGrabbable_o *__this_00;

		do {
			__this_00 = item;
			if (__this_00 == null) goto LAB_027939b0;
			item = Wardraft_Network_Items_NetworkedGrabbable.SeatedInGun(__this_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			method_00 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(item,null);
			if (!bVar4) break;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(item,__this_00);
		} while (bVar4);
		if (__this_00._Grabbable_k__BackingField == null) {
		LAB_027939b0:
			ThrowNullReferenceException();
		}
		bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00._Grabbable_k__BackingField);
		if (!bVar4) {
			if (__this_00._Grabbable_k__BackingField == null) goto LAB_027939b0;
			bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(__this_00._Grabbable_k__BackingField);
			if (!bVar4) {
				iVar5 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,__this_00,method_00);
				if (iVar5 == 0) {
					iVar5 = __this_00.lastActor;
					if (iVar5 != 0) {
						pWVar10 = this._Transport_k__BackingField;
						if (pWVar10 == null) goto LAB_027939b0;
						pWVar7 = pWVar10.klass;
						uVar2._0_1_ = (pWVar7._2).rank;
						uVar2._1_1_ = (pWVar7._2).minimumAlignment;
						uVar8 = (ulong)uVar2;
						if (uVar8 != 0) {
							piVar9 = &((pWVar7._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar6 = pWVar7.vtable + (*piVar9 + 4);
									goto LAB_02793918;
								}
								uVar8 = uVar8 - 1;
								piVar9 = piVar9 + 4;
							} while (uVar8 != 0);
						}
						pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Network_Items_IItemTransport_TypeInfo,4);
		LAB_02793918:
						uVar8 = (*pVVar6.methodPtr)(pWVar10,iVar5,pVVar6.method);
						if ((uVar8 & 1) != 0) {
							return __this_00.lastActor;
						}
					}
					pWVar10 = this._Transport_k__BackingField;
					if (pWVar10 == null) goto LAB_027939b0;
					pWVar7 = pWVar10.klass;
					uVar3._0_1_ = (pWVar7._2).rank;
					uVar3._1_1_ = (pWVar7._2).minimumAlignment;
					uVar8 = (ulong)uVar3;
					if (uVar8 != 0) {
						piVar9 = &((pWVar7._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
								pVVar6 = pWVar7.vtable + (*piVar9 + 3);
								goto LAB_0279398c;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_0279398c:
					iVar5 = (*pVVar6.methodPtr)(pWVar10,pVVar6.method);
					if (iVar5 == 0) goto Wardraft_Network_Items_ItemNetwork__get_LocalActor;
				}
				return iVar5;
			}
		}
		Wardraft_Network_Items_ItemNetwork__get_LocalActor:
		pWVar10 = this._Transport_k__BackingField;
		pWVar7 = pWVar10.klass;
		uVar1._0_1_ = (pWVar7._2).rank;
		uVar1._1_1_ = (pWVar7._2).minimumAlignment;
		uVar8 = (ulong)uVar1;
		if (uVar8 != 0) {
			piVar9 = &((pWVar7._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
					pVVar6 = pWVar7.vtable + (*piVar9 + 2);
					goto LAB_0278e104;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Network_Items_IItemTransport_TypeInfo,2);
		LAB_0278e104:
		iVar5 = (*pVVar6.methodPtr)(pWVar10,pVVar6.method);
		return iVar5;
	}

	public bool IsMine(NetworkedGrabbable item)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		MethodInfo *method_00;

		if (this._Active_k__BackingField == false) {
			bVar1 = true;
		}
		else {
			iVar2 = Wardraft_Network_Items_ItemNetwork.Authority(this,item,method);
			iVar3 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
			bVar1 = iVar2 == iVar3;
		}
		return bVar1;
	}

	private void ApplyAuthority(NetworkedGrabbable item)
	{
		uint stowedBy;
		int actor;
		ushort uVar1;
		bool bVar2;
		int iVar3;
		uint uVar4;
		int iVar5;
		int iVar6;
		UnityEngine_Transform_o *pUVar7;
		VirtualInvokeData *pVVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *pMVar9;
		Wardraft_Network_Items_IItemTransport_c *pWVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_Network_Items_IItemTransport_o *pWVar13;
		Wardraft_Network_Items_NetworkedGun_o *x;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Quaternion_o UVar15;
		int iStack_38;
		MethodInfo aMStack_34 [4];

		pMVar9 = aMStack_34;
		aMStack_34[0] = (MethodInfo)0x0;
		iVar3 = Wardraft_Network_Items_ItemNetwork.HeldByOther(this,item,(bool *)pMVar9,in_x3);
		uVar4 = 0;
		iStack_38 = 0;
		if (iVar3 == 0) {
			pMVar9 = &iStack_38;
			uVar4 = Wardraft_Network_Items_ItemNetwork.StowedByOther(this,item,(int *)pMVar9,in_x3);
		}
		iVar5 = Wardraft_Network_Items_ItemNetwork.Authority(this,item,pMVar9);
		iVar6 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
		if ((item != null) && (item._Grabbable_k__BackingField != null)) {
			bVar2 = iVar5 == iVar6;
			stowedBy = 0;
			if (!bVar2) {
				stowedBy = uVar4;
			}
			actor = 0;
			if (!bVar2) {
				actor = iVar3;
			}
			Wardraft_Interaction_Grabbable.SetNetworkState(item._Grabbable_k__BackingField,bVar2,(uVar4 != 0 || iVar3 != 0) && iVar5 != iVar6);
			pMVar9 = (ulong)stowedBy;
			Wardraft_Network_Items_NetworkedGrabbable.SetFollow(item,actor,(bool)aMStack_34[0],stowedBy,iStack_38);
			x = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (item._Gun_k__BackingField == null) goto LAB_02790e78;
				Wardraft_Network_Items_NetworkedGun.SetAuthority(item._Gun_k__BackingField,iVar5 == iVar6);
			}
			bVar2 = iVar5 == iVar6;
			if ((item._IsMineCached_k__BackingField != false) == bVar2) {
				return;
			}
			item._IsMineCached_k__BackingField = bVar2;
			if (bVar2) {
				item.snapshotCount = 0;
				item.restSent = true;
				pUVar7 = UnityEngine_Component.get_transform(item);
				if (pUVar7 != null) {
					UVar14 = UnityEngine_Transform.get_position(pUVar7);
					(item.lastSentPosition).x = UVar14.x;
					(item.lastSentPosition).y = UVar14.y;
					(item.lastSentPosition).z = UVar14.z;
					pUVar7 = UnityEngine_Component.get_transform(item);
					if (pUVar7 != null) {
						UVar15 = UnityEngine_Transform.get_rotation(pUVar7);
						(item.lastSentRotation).x = UVar15.x;
						(item.lastSentRotation).y = UVar15.y;
						(item.lastSentRotation).z = UVar15.z;
						(item.lastSentRotation).w = UVar15.w;
						return;
					}
				}
				ThrowNullReferenceException();
			}
			if (item._Network_k__BackingField == null) {
				return;
			}
			item.snapshotCount = 0;
			item.bufferedSeated = false;
			pWVar13 = item._Network_k__BackingField._Transport_k__BackingField;
			if (pWVar13 != null) {
				pWVar10 = pWVar13.klass;
				uVar1._0_1_ = (pWVar10._2).rank;
				uVar1._1_1_ = (pWVar10._2).minimumAlignment;
				uVar11 = (ulong)uVar1;
				if (uVar11 != 0) {
					piVar12 = &((pWVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
							pVVar8 = pWVar10.vtable + (*piVar12 + 5);
							goto LAB_0279e5ec;
						}
						uVar11 = uVar11 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar11 != 0);
				}
				pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Network_Items_IItemTransport_TypeInfo,5);
		LAB_0279e5ec:
				iVar3 = (*pVVar8.methodPtr)(pWVar13,pVVar8.method);
				iVar5 = Wardraft_Network_Items_NetworkedGrabbable.get_DelayMs(item,method_01);
				pUVar7 = UnityEngine_Component.get_transform(item);
				if (pUVar7 != null) {
					UVar14 = UnityEngine_Transform.get_position(pUVar7);
					pUVar7 = UnityEngine_Component.get_transform(item);
					if (pUVar7 != null) {
						UVar15 = UnityEngine_Transform.get_rotation(pUVar7);
						Wardraft_Network_Items_NetworkedGrabbable.AddSnapshot(item,iVar3 - iVar5,UVar14,UVar15,false,(UnityEngine_Vector3_o)ZEXT812(0),pMVar9);
						return;
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02790e78:
		ThrowNullReferenceException();
	}

	public void OnHolderValue(int itemId, bool hasValue, int value)
	{
		int iVar1;
		uint value_00;
		bool bVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		System_Object_array *args;
		long lVar5;
		Il2CppObject *pIVar6;
		undefined8 uVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar8;
		MethodInfo *method_04;
		Wardraft_Network_Items_NetworkedGun_o *x;
		System_String_o *pSVar9;
		float fVar10;
		int iStack_48;
		uint uStack_44;

		method_04 = (ulong)(uint)value;
		pMVar8 = (ulong)hasValue;
		uStack_44 = 0;
		item = Wardraft_Network_Items_ItemNetwork.Find(this,itemId,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(item,null);
		if (bVar2) {
			return;
		}
		iVar1 = value >> 3;
		if (hasValue) {
			if ((value & 7U) == 0) {
		LAB_02793aec:
				if (item == null) goto LAB_02793de0;
			}
			else {
				iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
				if (iVar4 != iVar1) {
		LAB_02793ae0:
					Wardraft_Network_Items_ItemNetwork.OnSomeoneGrabbed(this,item,pMVar8);
					goto LAB_02793aec;
				}
				if ((item == null) || (item._Grabbable_k__BackingField == null)) goto LAB_02793de0;
				bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
				if (bVar2) goto LAB_02793ae0;
			}
			bVar2 = false;
			if (item.hasDesired != false) {
				if (item.desired == value) {
					bVar2 = (value & 7U) != 0;
				}
				else {
					bVar2 = false;
				}
			}
			bVar2 = !bVar2;
		}
		else {
			if (item == null) goto LAB_02793de0;
			bVar2 = true;
		}
		item.confirmed = value;
		item.casInFlight = false;
		item.hasConfirmed = hasValue;
		item.releasedEarly = false;
		if (hasValue) {
			if (iVar1 != 0) {
				item.lastActor = iVar1;
			}
			fVar10 = UnityEngine_Time.get_time();
			Wardraft_Network_Items_ItemNetwork.Reconcile(this,item,fVar10,pMVar8);
			if (((item.hasDesired == false) && (this._Active_k__BackingField != false)) && (iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_01), iVar1 == iVar4)) {
				pMVar8 = &uStack_44;
				bVar3 = Wardraft_Network_Items_ItemNetwork.LocalExpected(this,item,(int *)pMVar8,method_04);
				value_00 = uStack_44;
				if ((uStack_44 != value) && (bVar3)) {
					this._OwnValueFixes_k__BackingField = this._OwnValueFixes_k__BackingField + 1;
					args = func_0x02600adc(object___TypeInfo,5);
					if (args == null) goto LAB_02793de0;
					pSVar9 = this.Name;
					if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_02793de8:
						uVar7 = func_0x02600cac();
						FUN_02600b5c(uVar7,0);
					}
					if ((int)args.Length == 0) {
		LAB_02793de4:
						ThrowIndexOutOfRangeException();
					}
					args[0] = pSVar9;
					func_0x026009b8(args.m_Items,pSVar9);
					pSVar9 = UnityEngine_Object.get_name(item);
					if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
					if ((uint)args.Length < 2) goto LAB_02793de4;
					args[1] = pSVar9;
					func_0x026009b8(args.m_Items + 1,pSVar9);
					iStack_48 = item.itemId;
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_48);
					if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
					if ((uint)args.Length < 3) goto LAB_02793de4;
					args[2] = pIVar6;
					func_0x026009b8(args.m_Items + 2,pIVar6);
					pSVar9 = Wardraft_Network_Items_ItemNetwork.Describe(value,method_02);
					if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
					if ((uint)args.Length < 4) goto LAB_02793de4;
					args[3] = pSVar9;
					func_0x026009b8(args.m_Items + 3,pSVar9);
					pSVar9 = Wardraft_Network_Items_ItemNetwork.Describe(value_00,method_03);
					if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
					if ((uint)args.Length < 5) goto LAB_02793de4;
					args[4] = pSVar9;
					func_0x026009b8(args.m_Items + 4,pSVar9);
					pSVar9 = System_String.Format("[{0}] '{1}' (id {2}): our own older holder value {3} arrived while it is {4} here: claiming it again.",args);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar9);
					pMVar8 = (ulong)value_00;
					Wardraft_Network_Items_ItemNetwork.Want(this,item,value_00,method_04);
				}
			}
		}
		else {
			fVar10 = UnityEngine_Time.get_time();
			Wardraft_Network_Items_ItemNetwork.Reconcile(this,item,fVar10,pMVar8);
		}
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,item,pMVar8);
		if (!bVar2) {
			x = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (item._Gun_k__BackingField == null) {
		LAB_02793de0:
					ThrowNullReferenceException();
				}
				Wardraft_Network_Items_NetworkedGun.ForceSendState(item._Gun_k__BackingField);
			}
		}
		return;
	}

	private void Reconcile(NetworkedGrabbable item, float now)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		ushort uVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		VirtualInvokeData *pVVar7;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Wardraft_Network_Items_IItemTransport_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Network_Items_IItemTransport_o *pWVar11;

		__this_00 = this;
		if (item == null) goto LAB_02790d24;
		if ((item.hasDesired != false) && (bVar5 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_00,item,now,method), !bVar5))
		{
			iVar6 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,item,method);
			if (iVar6 == 0) {
				if (((((item.casInFlight == false) || (1.0 <= now - item.casTime)) && (Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,method_00), item.hasDesired != false)) && (bVar5 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_01,item,now,method), !bVar5)) && ((item.casInFlight == false || (1.0 <= now - item.casTime)))) {
					iVar6 = item.casAttempts;
					item.casInFlight = true;
					item.casTime = now;
					item.casAttempts = iVar6 + 1;
					bVar5 = item.hasConfirmed;
					iVar1 = item.confirmed;
					pWVar11 = this._Transport_k__BackingField;
					iVar2 = item.desired;
					if (pWVar11 != null) {
						pWVar8 = pWVar11.klass;
						iVar3 = item.itemId;
						uVar4._0_1_ = (pWVar8._2).rank;
						uVar4._1_1_ = (pWVar8._2).minimumAlignment;
						uVar9 = (ulong)uVar4;
						if ((bVar5 != false) || (iVar6 < 2)) {
							if (uVar4 != 0) {
								piVar10 = &((pWVar8._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
										pVVar7 = pWVar8.vtable + (*piVar10 + 8);
										goto LAB_02790cf4;
									}
									uVar9 = uVar9 - 1;
									piVar10 = piVar10 + 4;
								} while (uVar9 != 0);
							}
							pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Network_Items_IItemTransport_TypeInfo,8);
		LAB_02790cf4:
							(*pVVar7.methodPtr)(pWVar11,iVar3,bVar5 != false,iVar1,iVar2,pVVar7.method);
							return;
						}
						if (uVar4 != 0) {
							piVar10 = &((pWVar8._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar7 = pWVar8.vtable + (*piVar10 + 9);
									goto LAB_02790cc0;
								}
								uVar9 = uVar9 - 1;
								piVar10 = piVar10 + 4;
							} while (uVar9 != 0);
						}
						pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Network_Items_IItemTransport_TypeInfo,9);
		LAB_02790cc0:
						(*pVVar7.methodPtr)(pWVar11,iVar3,iVar2,pVVar7.method);
						return;
					}
					goto LAB_02790d24;
				}
			}
			else {
				if (item._Grabbable_k__BackingField == null) {
		LAB_02790d24:
					ThrowNullReferenceException();
				}
				bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
				if (bVar5) {
					Wardraft_Network_Items_ItemNetwork.Lose(this,item,iVar6,in_x3);
				}
				item.hasDesired = false;
				item.casInFlight = false;
			}
		}
		return;
	}

	private bool ReconcileDone(NetworkedGrabbable item, float now)
	{
		bool bVar1;

		if (item != null) {
			if ((item.hasConfirmed == false) || (item.confirmed != item.desired)) {
				bVar1 = false;
			}
			else {
				if ((item.casInFlight == false) || (1.0 <= now - item.casTime)) {
					item.hasDesired = false;
					item.casInFlight = false;
				}
				bVar1 = true;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	private void Lose(NetworkedGrabbable item, int winner)
	{
		bool bVar1;
		System_String_o *pSVar2;
		Il2CppObject *arg2;
		Wardraft_Network_Items_NetworkedGun_o *x;
		System_String_o *arg0;
		int iStack_44;

		if (item != null) {
			arg0 = this.Name;
			pSVar2 = UnityEngine_Object.get_name(item);
			iStack_44 = winner;
			arg2 = func_0x02600b74(int_TypeInfo,&iStack_44);
			pSVar2 = System_String.Format("[{0}] '{1}': another player (actor {2}) grabbed it at the same moment and got it first. Letting go.",arg0,pSVar2,arg2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar2);
			item.suppressRelease = true;
			if (item._Grabbable_k__BackingField != null) {
				Wardraft_Interaction_Grabbable.ForceRelease(item._Grabbable_k__BackingField);
				item.suppressRelease = false;
				x = item._Gun_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (item._Gun_k__BackingField == null) goto LAB_027942cc;
					Wardraft_Network_Items_NetworkedGun.ForceSendState(item._Gun_k__BackingField);
				}
				return;
			}
		}
		LAB_027942cc:
		ThrowNullReferenceException();
	}

	private void Want(NetworkedGrabbable item, int value)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		ushort uVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		VirtualInvokeData *pVVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Network_Items_IItemTransport_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Network_Items_IItemTransport_o *pWVar11;
		float now;

		method_01 = (ulong)(uint)value;
		now = UnityEngine_Time.get_time();
		if (item.casInFlight == false) {
			item.desired = value;
			item.casAttempts = 0;
			item.hasDesired = true;
			item.driftStrikes = 0;
		LAB_027940fc:
			item.casInFlight = false;
		}
		else {
			item.desired = value;
			item.casAttempts = 0;
			item.hasDesired = true;
			item.driftStrikes = 0;
			if (1.0 <= now - item.casTime) goto LAB_027940fc;
		}
		__this_00 = this;
		if (item == null) goto LAB_02790d24;
		if ((item.hasDesired != false) && (bVar5 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_00,item,now,method_01), !bVar5)) {
			iVar6 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,item,method_01);
			if (iVar6 == 0) {
				if (((((item.casInFlight == false) || (1.0 <= now - item.casTime)) && (Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,method_00), item.hasDesired != false)) && (bVar5 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_01,item,now,method_01), !bVar5)) && ((item.casInFlight == false || (1.0 <= now - item.casTime)))) {
					iVar6 = item.casAttempts;
					item.casInFlight = true;
					item.casTime = now;
					item.casAttempts = iVar6 + 1;
					bVar5 = item.hasConfirmed;
					iVar1 = item.confirmed;
					pWVar11 = this._Transport_k__BackingField;
					iVar2 = item.desired;
					if (pWVar11 != null) {
						pWVar8 = pWVar11.klass;
						iVar3 = item.itemId;
						uVar4._0_1_ = (pWVar8._2).rank;
						uVar4._1_1_ = (pWVar8._2).minimumAlignment;
						uVar9 = (ulong)uVar4;
						if ((bVar5 != false) || (iVar6 < 2)) {
							if (uVar4 != 0) {
								piVar10 = &((pWVar8._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
										pVVar7 = pWVar8.vtable + (*piVar10 + 8);
										goto LAB_02790cf4;
									}
									uVar9 = uVar9 - 1;
									piVar10 = piVar10 + 4;
								} while (uVar9 != 0);
							}
							pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Network_Items_IItemTransport_TypeInfo,8);
		LAB_02790cf4:
							(*pVVar7.methodPtr)(pWVar11,iVar3,bVar5 != false,iVar1,iVar2,pVVar7.method);
							return;
						}
						if (uVar4 != 0) {
							piVar10 = &((pWVar8._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar7 = pWVar8.vtable + (*piVar10 + 9);
									goto LAB_02790cc0;
								}
								uVar9 = uVar9 - 1;
								piVar10 = piVar10 + 4;
							} while (uVar9 != 0);
						}
						pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Network_Items_IItemTransport_TypeInfo,9);
		LAB_02790cc0:
						(*pVVar7.methodPtr)(pWVar11,iVar3,iVar2,pVVar7.method);
						return;
					}
					goto LAB_02790d24;
				}
			}
			else {
				if (item._Grabbable_k__BackingField == null) {
		LAB_02790d24:
					ThrowNullReferenceException();
				}
				bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
				if (bVar5) {
					Wardraft_Network_Items_ItemNetwork.Lose(this,item,iVar6,method);
				}
				item.hasDesired = false;
				item.casInFlight = false;
			}
		}
		return;
	}

	private bool LocalExpected(NetworkedGrabbable item, out int value)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		uint uVar3;
		uint uVar4;
		Wardraft_Interaction_Grabbable_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *x;

		*value = 0;
		if (item == null) {
		LAB_02794014:
			ThrowNullReferenceException();
		}
		__this_00 = item._Grabbable_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar1) {
		LAB_02793f44:
			bVar1 = false;
		}
		else {
			if (__this_00 == null) goto LAB_02794014;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
			if (bVar1) {
				x = __this_00._Holder_k__BackingField;
				iVar2 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (x == null) goto LAB_02794014;
					uVar3 = 1;
					if (x.handNode != 4) {
						uVar3 = 2;
					}
				}
				else {
					uVar3 = 2;
				}
				uVar3 = uVar3 | iVar2 << 3;
			}
			else {
				bVar1 = Wardraft_Interaction_Grabbable.get_StowedLocally(__this_00);
				if ((!bVar1) || (item.localStowSlot < 0)) goto LAB_02793f44;
				iVar2 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_01);
				uVar4 = 4;
				if (item.localStowSlot == 2) {
					uVar4 = 5;
				}
				uVar3 = 3;
				if (item.localStowSlot != 0) {
					uVar3 = uVar4;
				}
				uVar3 = uVar3 | iVar2 << 3;
			}
			bVar1 = true;
			*value = uVar3;
		}
		return bVar1;
	}

	private void CheckDrift(NetworkedGrabbable item)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		System_String_o *format;
		bool bVar4;
		int iVar5;
		System_Object_array *pSVar6;
		long lVar7;
		Il2CppObject *pIVar8;
		VirtualInvokeData *pVVar9;
		undefined8 uVar10;
		Wardraft_Network_Items_NetworkedGrabbable_o *extraout_x1;
		Wardraft_Network_Items_NetworkedGrabbable_o *extraout_x1_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *extraout_x1_01;
		Wardraft_Network_Items_NetworkedGrabbable_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *pMVar11;
		MethodInfo *in_x3;
		Wardraft_Network_Items_IItemTransport_c *pWVar12;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar13;
		ulong uVar14;
		int *piVar15;
		Wardraft_Network_Items_NetworkedGun_o *x;
		System_String_o *pSVar16;
		Wardraft_Network_Items_IItemTransport_o *pWVar17;
		undefined4 uStack_54;
		int iStack_50;
		int iStack_4c;
		undefined8 uStack_48;

		method_00 = item;
		uStack_48 = 0;
		if (item == null) goto LAB_02791d6c;
		if (item.hasDesired != false) {
			if (3 < item.casAttempts) {
				pMVar11 = ((long)&uStack_48 + 4);
				bVar4 = Wardraft_Network_Items_ItemNetwork.LocalExpected(this,item,(int *)pMVar11,in_x3);
				method_00 = extraout_x1_00;
				if (bVar4) {
					if ((item.desired == uStack_48._4_4_) && (((item.hasConfirmed == false || (item.confirmed != item.desired)) && (iVar5 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,item,pMVar11), method_00 = extraout_x1_01, iVar5 == 0)))) {
						pWVar13 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
						iVar5 = pWVar13._StuckClaims_k__BackingField;
						if (cRam0000000005e09697 == '\0') {
							func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
							cRam0000000005e09697 = '\x01';
							pWVar13 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
						}
						pWVar13._StuckClaims_k__BackingField = iVar5 + 1;
						pSVar6 = func_0x02600adc(object___TypeInfo,4);
						if (pSVar6 == null) goto LAB_02791d6c;
						pSVar16 = this.Name;
						if ((pSVar16 == null) || (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 != 0)) {
							if ((int)pSVar6.Length != 0) {
								pSVar6[0] = pSVar16;
								func_0x026009b8(pSVar6.m_Items,pSVar16);
								pSVar16 = UnityEngine_Object.get_name(item);
								if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
								if (1 < (uint)pSVar6.Length) {
									pSVar6[1] = pSVar16;
									func_0x026009b8(pSVar6.m_Items + 1,pSVar16);
									iStack_4c = item.casAttempts;
									pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_4c);
									if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
									if (2 < (uint)pSVar6.Length) {
										pSVar6[2] = pIVar8;
										func_0x026009b8(pSVar6.m_Items + 2,pIVar8);
										pSVar16 = Wardraft_Network_Items_ItemNetwork.DescribeHolder(this,item,pMVar11);
										if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
										if (3 < (uint)pSVar6.Length) {
											pSVar6[3] = pSVar16;
											func_0x026009b8(pSVar6.m_Items + 3,pSVar16);
											pSVar16 = System_String.Format("[{0}] holder claim STUCK '{1}' attempts={2}: {3}: claiming again.",pSVar6);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.LogWarning(pSVar16);
											item.casAttempts = 0;
											item.casInFlight = false;
											x = item._Gun_k__BackingField;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Inequality(x,null);
											if (!bVar4) {
												return;
											}
											if (item._Gun_k__BackingField != null)
											{
												Wardraft_Network_Items_NetworkedGun.ForceSendState(item._Gun_k__BackingField);
												return;
											}
											goto LAB_02791d6c;
										}
									}
								}
							}
							goto LAB_02791d70;
						}
						goto LAB_02791d74;
					}
				}
			}
			if (item.hasDesired != false) goto LAB_027912ec;
		}
		iVar5 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
		if (iVar5 != 0) {
			pMVar11 = &uStack_48;
			bVar4 = Wardraft_Network_Items_ItemNetwork.LocalExpected(this,item,(int *)pMVar11,in_x3);
			if ((bVar4) && ((item.hasConfirmed == false || (item.confirmed != (int)uStack_48)))) {
				item.driftStrikes = item.driftStrikes + 1;
				iVar5 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,item,pMVar11);
				if (iVar5 == 0) {
					this._DriftReclaims_k__BackingField = this._DriftReclaims_k__BackingField + 1;
					pSVar6 = func_0x02600adc(object___TypeInfo,7);
					if (pSVar6 != null) {
						pSVar16 = this.Name;
						if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_02791d74:
							uVar10 = func_0x02600cac();
							FUN_02600b5c(uVar10,0);
						}
						if ((int)pSVar6.Length != 0) {
							pSVar6[0] = pSVar16;
							func_0x026009b8(pSVar6.m_Items,pSVar16);
							pSVar16 = UnityEngine_Object.get_name(item);
							if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
							if (1 < (uint)pSVar6.Length) {
								pSVar6[1] = pSVar16;
								func_0x026009b8(pSVar6.m_Items + 1,pSVar16);
								iStack_4c = item.itemId;
								pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_4c);
								if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
								if (2 < (uint)pSVar6.Length) {
									pSVar6[2] = pIVar8;
									func_0x026009b8(pSVar6.m_Items + 2,pIVar8);
									format = "[{0}] holder drift '{1}' (id {2}): shared {3}, here {4} (I am {5}, master {6}): re-claim.";
									pSVar16 = "none";
									if (item.hasConfirmed != false) {
										pSVar16 = Wardraft_Network_Items_ItemNetwork.Describe(item.confirmed,method_02);
									}
									if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
									if (3 < (uint)pSVar6.Length) {
										pSVar6[3] = pSVar16;
										func_0x026009b8(pSVar6.m_Items + 3,pSVar16);
										iVar5 = (int)uStack_48;
										pSVar16 = Wardraft_Network_Items_ItemNetwork.Describe((int)uStack_48,method_04);
										if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
										if (4 < (uint)pSVar6.Length) {
											pSVar6[4] = pSVar16;
											func_0x026009b8(pSVar6.m_Items + 4,pSVar16);
											iStack_4c = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_05);
											pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_4c);
											if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
											if (5 < (uint)pSVar6.Length) {
												pSVar6[5] = pIVar8;
												func_0x026009b8(pSVar6.m_Items + 5,pIVar8);
												pWVar17 = this._Transport_k__BackingField;
												if (pWVar17 == null) goto LAB_02791d6c;
												pWVar12 = pWVar17.klass;
												uVar3._0_1_ = (pWVar12._2).rank;
												uVar3._1_1_ = (pWVar12._2).minimumAlignment;
												uVar14 = (ulong)uVar3;
												if (uVar14 != 0) {
													piVar15 = &((pWVar12._1).interfaceOffsets).offset;
													do {
														if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
															pVVar9 = pWVar12.vtable + (*piVar15 + 3);
															goto LAB_02791b54;
														}
														uVar14 = uVar14 - 1;
														piVar15 = piVar15 + 4;
													} while (uVar14 != 0);
												}
												pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pWVar17, Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_02791b54:
												iStack_50 = (*pVVar9.methodPtr)(pWVar17,pVVar9.method);
												pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_50);
												if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
												if (6 < (uint)pSVar6.Length) {
													pSVar6[6] = pIVar8;
													func_0x026009b8(pSVar6.m_Items + 6,pIVar8);
													pSVar16 = System_String.Format(format,pSVar6);
													if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Debug_TypeInfo);
													}
													UnityEngine_Debug.LogWarning(pSVar16);
													Wardraft_Network_Items_ItemNetwork.Want(this,item,iVar5,in_x3);
													return;
												}
											}
										}
									}
								}
							}
						}
		LAB_02791d70:
						ThrowIndexOutOfRangeException();
					}
				}
				else {
					if (item.driftStrikes < 2) {
						return;
					}
					if (item._Grabbable_k__BackingField != null) {
						bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
						if (bVar4) {
							this._DriftLosses_k__BackingField = this._DriftLosses_k__BackingField + 1;
							item.driftStrikes = 0;
							pSVar6 = func_0x02600adc(object___TypeInfo,6);
							if (pSVar6 != null) {
								pSVar16 = this.Name;
								if ((pSVar16 == null) || (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 != 0)) {
									if ((int)pSVar6.Length != 0) {
										pSVar6[0] = pSVar16;
										func_0x026009b8(pSVar6.m_Items,pSVar16);
										pSVar16 = UnityEngine_Object.get_name(item);
										if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
										if (1 < (uint)pSVar6.Length) {
											pSVar6[1] = pSVar16;
											func_0x026009b8(pSVar6.m_Items + 1,pSVar16);
											iStack_4c = item.itemId;
											pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_4c);
											if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
											if (2 < (uint)pSVar6.Length) {
												pSVar6[2] = pIVar8;
												func_0x026009b8(pSVar6.m_Items + 2,pIVar8);
												iStack_50 = iVar5;
												pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_50);
												if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
												if (3 < (uint)pSVar6.Length) {
													pSVar6[3] = pIVar8;
													func_0x026009b8(pSVar6.m_Items + 3,pIVar8);
													pSVar16 = Wardraft_Network_Items_ItemNetwork.Describe(item.confirmed,method_01);
													if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02791d74;
													if (4 < (uint)pSVar6.Length) {
														pSVar6[4] = pSVar16;
														func_0x026009b8(pSVar6.m_Items + 4,pSVar16);
														pWVar17 = this._Transport_k__BackingField;
														if (pWVar17 == null) goto LAB_02791d6c;
														pWVar12 = pWVar17.klass;
														uVar1._0_1_ = (pWVar12._2).rank;
														uVar1._1_1_ = (pWVar12._2).minimumAlignment;
														uVar14 = (ulong)uVar1;
														if (uVar14 != 0) {
															piVar15 = &((pWVar12._1).interfaceOffsets).offset;
															do {
																if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)). interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
																	pVVar9 = pWVar12.vtable + (*piVar15 + 3);
																	goto LAB_02791c0c;
																}
																uVar14 = uVar14 - 1;
																piVar15 = piVar15 + 4;
															} while (uVar14 != 0);
														}
														pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pWVar17, Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_02791c0c:
														uStack_54 = (*pVVar9.methodPtr)(pWVar17,pVVar9.method);
														pIVar8 = func_0x02600b74(int_TypeInfo,&uStack_54);
														if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02791d74;
														if (5 < (uint)pSVar6.Length) {
															pSVar6[5] = pIVar8;
															func_0x026009b8(pSVar6.m_Items + 5,pIVar8);
															pSVar16 = System_String.Format("[{0}] holder drift '{1}' (id {2}): in our hand, but actor {3} holds it in the shared value {4} (master {5}): letting go.",pSVar6);
															if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(UnityEngine_Debug_TypeInfo);
															}
															UnityEngine_Debug.LogWarning(pSVar16);
															Wardraft_Network_Items_ItemNetwork.Lose(this,item,iVar5,in_x3);
															return;
														}
													}
												}
											}
										}
									}
									goto LAB_02791d70;
								}
								goto LAB_02791d74;
							}
						}
						else {
							if (item.driftStrikes != 2) {
								return;
							}
							pSVar6 = func_0x02600adc(object___TypeInfo,6);
							if (pSVar6 != null) {
								pSVar16 = this.Name;
								if ((pSVar16 == null) || (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 != 0)) {
									if ((int)pSVar6.Length != 0) {
										pSVar6[0] = pSVar16;
										func_0x026009b8(pSVar6.m_Items,pSVar16);
										pSVar16 = UnityEngine_Object.get_name(item);
										if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
										if (1 < (uint)pSVar6.Length) {
											pSVar6[1] = pSVar16;
											func_0x026009b8(pSVar6.m_Items + 1,pSVar16);
											iStack_4c = item.itemId;
											pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_4c);
											if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
											if (2 < (uint)pSVar6.Length) {
												pSVar6[2] = pIVar8;
												func_0x026009b8(pSVar6.m_Items + 2,pIVar8);
												iStack_50 = iVar5;
												pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_50);
												if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02791d74;
												if (3 < (uint)pSVar6.Length) {
													pSVar6[3] = pIVar8;
													func_0x026009b8(pSVar6.m_Items + 3,pIVar8);
													pSVar16 = Wardraft_Network_Items_ItemNetwork.Describe(item.confirmed,method_03);
													if ((pSVar16 != null) && (lVar7 = func_0x02600b70(pSVar16,(((pSVar6.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02791d74;
													if (4 < (uint)pSVar6.Length) {
														pSVar6[4] = pSVar16;
														func_0x026009b8(pSVar6.m_Items + 4,pSVar16);
														pWVar17 = this._Transport_k__BackingField;
														if (pWVar17 == null) goto LAB_02791d6c;
														pWVar12 = pWVar17.klass;
														uVar2._0_1_ = (pWVar12._2).rank;
														uVar2._1_1_ = (pWVar12._2).minimumAlignment;
														uVar14 = (ulong)uVar2;
														if (uVar14 != 0) {
															piVar15 = &((pWVar12._1).interfaceOffsets).offset;
															do {
																if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)). interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
																	pVVar9 = pWVar12.vtable + (*piVar15 + 3);
																	goto LAB_02791ccc;
																}
																uVar14 = uVar14 - 1;
																piVar15 = piVar15 + 4;
															} while (uVar14 != 0);
														}
														pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pWVar17, Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_02791ccc:
														uStack_54 = (*pVVar9.methodPtr)(pWVar17,pVVar9.method);
														pIVar8 = func_0x02600b74(int_TypeInfo,&uStack_54);
														if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1). element_class), lVar7 == 0)) goto LAB_02791d74;
														if (5 < (uint)pSVar6.Length) {
															pSVar6[5] = pIVar8;
															func_0x026009b8(pSVar6.m_Items + 5,pIVar8);
															pSVar16 = System_String.Format("[{0}] holder drift '{1}' (id {2}): on our back, but actor {3} has it in the shared value {4} (master {5}).",pSVar6);
															if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(UnityEngine_Debug_TypeInfo);
															}
															UnityEngine_Debug.LogWarning(pSVar16);
															return;
														}
													}
												}
											}
										}
									}
									goto LAB_02791d70;
								}
								goto LAB_02791d74;
							}
						}
					}
				}
		LAB_02791d6c:
				ThrowNullReferenceException();
			}
		}
		LAB_027912ec:
		item.driftStrikes = 0;
		return;
	}

	private static string Describe(int value)
	{
		System_String_o *pSVar1;
		System_String_o *str2;
		MethodInfo *method_00;
		int iStack_24;

		iStack_24 = value >> 3;
		pSVar1 = System_Int32.ToString((int)&iStack_24);
		str2 = Wardraft_Network_Items_ItemNetwork.ModeName(value & 7,method_00);
		pSVar1 = System_String.Concat(pSVar1,"/",str2);
		return pSVar1;
	}

	private static string ModeName(int mode)
	{
		System_String_o *pSVar1;
		System_String_o **ppSVar2;
		int iStack_14;

		iStack_14 = mode;
		switch(mode) {
		case 0:
			ppSVar2 = &"loose";
			break;
		case 1:
			ppSVar2 = &"heldL";
			break;
		case 2:
			ppSVar2 = &"heldR";
			break;
		case 3:
			ppSVar2 = &"backL";
			break;
		case 4:
			ppSVar2 = &"backR";
			break;
		case 5:
			ppSVar2 = &"hip";
			break;
		default:
			pSVar1 = System_Int32.ToString((int)&iStack_14);
			pSVar1 = System_String.Concat("m",pSVar1);
			return pSVar1;
		}
		return *ppSVar2;
	}

	[CompilerGenerated]
	public static int get_StuckClaims()
	{
		return Wardraft_Network_Items_ItemNetwork._StuckClaims_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_StuckClaims(int value)
	{
		Wardraft_Network_Items_ItemNetwork._StuckClaims_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_ItemErrors()
	{
		return Wardraft_Network_Items_ItemNetwork._ItemErrors_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ItemErrors(int value)
	{
		Wardraft_Network_Items_ItemNetwork._ItemErrors_k__BackingField = value;
		return;
	}

	private void ItemError(NetworkedGrabbable item, Exception e)
	{
		int iVar1;
		bool bVar2;
		System_String_array *values;
		System_String_o *pSVar3;
		System_Type_o *pSVar4;
		undefined8 *puVar5;
		undefined8 uVar6;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar7;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		UnityEngine_ILogger_o *pUVar11;
		float fVar12;

		pWVar7 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
		iVar1 = pWVar7._ItemErrors_k__BackingField;
		if (cRam0000000005e09699 == '\0') {
			func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
			cRam0000000005e09699 = '\x01';
			pWVar7 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
		}
		pWVar7._ItemErrors_k__BackingField = iVar1 + 1;
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		if (fVar12 - this.lastItemErrorLog < 5.0) {
			return;
		}
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		this.lastItemErrorLog = fVar12;
		values = func_0x02600adc(string___TypeInfo,8);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "[";
				func_0x026009b8(values.m_Items);
				if (1 < (uint)values.Length) {
					values[1] = this.Name;
					func_0x026009b8(values.m_Items + 1);
					if (2 < (uint)values.Length) {
						values[2] = "] item '";
						func_0x026009b8();
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(item,null);
						pSVar3 = "?";
						if (bVar2) {
							if (item == null) goto LAB_0279119c;
							pSVar3 = UnityEngine_Object.get_name(item);
						}
						if (3 < (uint)values.Length) {
							values[3] = pSVar3;
							func_0x026009b8(values.m_Items + 3);
							if (4 < (uint)values.Length) {
								values[4] = "' tick failed (the other items go on): ";
								func_0x026009b8();
								if ((e == null) || (pSVar4 = System_Exception.GetType(e), pSVar4 == null)) goto LAB_0279119c;
								pSVar3 =  (*(pSVar4.klass.vtable)._7_unknown.methodPtr) (pSVar4,(pSVar4.klass.vtable)._7_unknown.method);
								if (5 < (uint)values.Length) {
									values[5] = pSVar3;
									func_0x026009b8(values.m_Items + 5,pSVar3);
									if (6 < (uint)values.Length) {
										values[6] = ": ";
										func_0x026009b8(values.m_Items + 6);
										pSVar3 =  (*(e.klass.vtable)._5_get_Message.methodPtr) (e,(e.klass.vtable)._5_get_Message.method);
										if (7 < (uint)values.Length) {
											values[7] = pSVar3;
											func_0x026009b8();
											pSVar3 = System_String.Concat(values);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											uVar6 = 0;
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
												uVar6 = extraout_x1_00;
											}
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pUVar11 = UnityEngine_Debug.s_Logger;
											lVar8 = *(long *)pUVar11;
											uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
											if (uVar9 != 0) {
												piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
												do {
													if (*(UnityEngine_ILogger_c **)(piVar10 + -2) == UnityEngine_ILogger_TypeInfo) {
														puVar5 = (undefined8 *)(lVar8 + (long)(*piVar10 + 3) * 0x10 + 0x138);
														goto LAB_054392a0;
													}
													uVar9 = uVar9 - 1;
													piVar10 = piVar10 + 4;
												} while (uVar9 != 0);
											}
											puVar5 = (undefined8 *)func_0x025e35b8(pUVar11,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
											(*(code *)*puVar5)(pUVar11,0,pSVar3,puVar5[1]);
											return;
										}
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_0279119c:
		ThrowNullReferenceException();
	}

	public string HeldProblem(NetworkedGrabbable it)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		int iStack_24;

		iStack_24 = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(it,null);
		if (((!bVar1) && (this._Active_k__BackingField != false)) && (iVar2 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00), iVar2 != 0)) {
			method_01 = &iStack_24;
			bVar1 = Wardraft_Network_Items_ItemNetwork.LocalExpected(this,it,(int *)method_01,in_x3);
			if (bVar1) {
				if (((it.hasConfirmed == false) || (it.confirmed != iStack_24)) && ((it.hasDesired == false || (2 < it.casAttempts)))) {
					pSVar3 = Wardraft_Network_Items_ItemNetwork.DescribeHolder(this,it,method_01);
					pSVar3 = System_String.Concat("shared holder is not me: ",pSVar3);
					return pSVar3;
				}
			}
		}
		return 0x0;
	}

	public void HealHeld(NetworkedGrabbable it)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *pMVar3;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		Wardraft_Network_Items_NetworkedGun_o *x;
		Wardraft_Interaction_HandGrabber_o *hand;
		int iStack_24;

		iStack_24 = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(it,null);
		if ((!bVar1) && (this._Active_k__BackingField != false)) {
			Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,it,pMVar3);
			pMVar3 = &iStack_24;
			bVar1 = Wardraft_Network_Items_ItemNetwork.LocalExpected(this,it,(int *)pMVar3,in_x3);
			if (bVar1) {
				if (it == null) goto LAB_02794f2c;
				if (((it.hasConfirmed == false) || (it.confirmed != iStack_24)) && (iVar2 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,it,pMVar3), iVar2 == 0)) {
					it.casInFlight = false;
					Wardraft_Network_Items_ItemNetwork.Want(this,it,iStack_24,in_x3);
				}
			}
			else if (it == null) goto LAB_02794f2c;
			if (it._Grabbable_k__BackingField == null) {
		LAB_02794f2c:
				ThrowNullReferenceException();
			}
			hand = it._Grabbable_k__BackingField._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(hand,null);
			if (bVar1) {
				if (hand == null) goto LAB_02794f2c;
				Wardraft_Network_Items_ItemNetwork.SendHold(this,it,hand,hand.handNode == 4,in_x4);
			}
			x = it._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (it._Gun_k__BackingField == null) goto LAB_02794f2c;
				Wardraft_Network_Items_NetworkedGun.ForceSendState(it._Gun_k__BackingField);
			}
		}
		return;
	}

	public string DescribeHolder(NetworkedGrabbable item)
	{
		ushort uVar1;
		System_String_o *format;
		bool bVar2;
		System_String_array *values;
		System_Object_array *pSVar3;
		Il2CppObject *pIVar4;
		long lVar5;
		VirtualInvokeData *pVVar6;
		System_String_o *pSVar7;
		undefined8 uVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x3;
		Wardraft_Network_Items_IItemTransport_c *pWVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_Network_Items_IItemTransport_o *pWVar12;
		int iStack_6c;
		undefined1 auStack_68 [4];
		undefined1 auStack_64 [4];
		int iStack_60;
		int iStack_5c;
		int iStack_58;
		int iStack_54;

		iStack_54 = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(item,null);
		if (bVar2) {
			return "item=none";
		}
		bVar2 = Wardraft_Network_Items_ItemNetwork.LocalExpected(this,item,&iStack_54,in_x3);
		values = func_0x02600adc(string___TypeInfo,8);
		pSVar3 = func_0x02600adc(object___TypeInfo,4);
		if (item != null) {
			iStack_58 = item.itemId;
			pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_58);
			if (pSVar3 != null) {
				if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_02794a5c:
					uVar8 = func_0x02600cac();
					FUN_02600b5c(uVar8,0);
				}
				if ((int)pSVar3.Length != 0) {
					pSVar3[0] = pIVar4;
					func_0x026009b8(pSVar3.m_Items,pIVar4);
					iStack_6c = CONCAT31(iStack_6c._1_3_,this._Active_k__BackingField);
					pIVar4 = func_0x02600b74(bool_TypeInfo,&iStack_6c);
					if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02794a5c;
					if (1 < (uint)pSVar3.Length) {
						pSVar3[1] = pIVar4;
						func_0x026009b8(pSVar3.m_Items + 1,pIVar4);
						iStack_5c = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
						pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_5c);
						if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02794a5c;
						if (2 < (uint)pSVar3.Length) {
							pSVar3[2] = pIVar4;
							func_0x026009b8(pSVar3.m_Items + 2,pIVar4);
							pWVar12 = this._Transport_k__BackingField;
							if (pWVar12 == null) goto LAB_02794a58;
							pWVar9 = pWVar12.klass;
							uVar1._0_1_ = (pWVar9._2).rank;
							uVar1._1_1_ = (pWVar9._2).minimumAlignment;
							uVar10 = (ulong)uVar1;
							if (uVar10 != 0) {
								piVar11 = &((pWVar9._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
										pVVar6 = pWVar9.vtable + (*piVar11 + 3);
										goto LAB_027945a4;
									}
									uVar10 = uVar10 - 1;
									piVar11 = piVar11 + 4;
								} while (uVar10 != 0);
							}
							pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_027945a4:
							iStack_60 = (*pVVar6.methodPtr)(pWVar12,pVVar6.method);
							pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_60);
							if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02794a5c;
							if (3 < (uint)pSVar3.Length) {
								pSVar3[3] = pIVar4;
								func_0x026009b8(pSVar3.m_Items + 3,pIVar4);
								pSVar7 = System_String.Format("id={0} active={1} me={2} master={3} ",pSVar3);
								if (values == null) goto LAB_02794a58;
								if ((int)values.Length != 0) {
									values[0] = pSVar7;
									func_0x026009b8(values.m_Items,pSVar7);
									if (1 < (uint)values.Length) {
										values[1] = "shared=";
										func_0x026009b8();
										pSVar7 = "none";
										if (item.hasConfirmed != false) {
											pSVar7 = Wardraft_Network_Items_ItemNetwork.Describe(item.confirmed,method_01);
										}
										if (2 < (uint)values.Length) {
											values[2] = pSVar7;
											func_0x026009b8(values.m_Items + 2);
											if (3 < (uint)values.Length) {
												values[3] = " want=";
												func_0x026009b8();
												pSVar7 = "-";
												if (item.hasDesired != false) {
													pSVar7 = Wardraft_Network_Items_ItemNetwork.Describe(item.desired,method_02);
												}
												if (4 < (uint)values.Length) {
													values[4] = pSVar7;
													func_0x026009b8(values.m_Items + 4);
													if (5 < (uint)values.Length) {
														values[5] = " ";
														func_0x026009b8();
														pSVar3 = func_0x02600adc(object___TypeInfo,4);
														iStack_58 = CONCAT31(iStack_58._1_3_,item.casInFlight);
														pIVar4 = func_0x02600b74(bool_TypeInfo,&iStack_58);
														if (pSVar3 == null) goto LAB_02794a58;
														if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_02794a5c;
														if ((int)pSVar3.Length != 0) {
															pSVar3[0] = pIVar4;
															func_0x026009b8(pSVar3.m_Items,pIVar4);
															format = "inflight={0} here={1} follow={2} mine={3} ";
															pSVar7 = "-";
															if (bVar2) {
																pSVar7 = Wardraft_Network_Items_ItemNetwork.Describe(iStack_54,method_03);
															}
															if ((pSVar7 != null) && (lVar5 = func_0x02600b70(pSVar7,(((pSVar3.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_02794a5c;
															if (1 < (uint)pSVar3.Length) {
																pSVar3[1] = pSVar7;
																func_0x026009b8(pSVar3.m_Items + 1,pSVar7);
																iStack_58 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(item);
																pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_58);
																if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_02794a5c;
																if (2 < (uint)pSVar3.Length) {
																	pSVar3[2] = pIVar4;
																	func_0x026009b8(pSVar3.m_Items + 2,pIVar4);
																	auStack_64[0] = item._IsMineCached_k__BackingField;
																	pIVar4 = func_0x02600b74(bool_TypeInfo,auStack_64);
																	if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_02794a5c;
																	if (3 < (uint)pSVar3.Length) {
																		pSVar3[3] = pIVar4;
																		func_0x026009b8(pSVar3.m_Items + 3,pIVar4);
																		pSVar7 = System_String.Format(format,pSVar3);
																		if (6 < (uint)values.Length) {
																			values[6] = pSVar7;
																			func_0x026009b8();
																			pSVar3 =  func_0x02600adc(object___TypeInfo,4);
																			if (item._Grabbable_k__BackingField != null) {
																				auStack_68[0] = item._Grabbable_k__BackingField. _HeldElsewhere_k__BackingField;
																				pIVar4 =  func_0x02600b74(bool_TypeInfo,auStack_68);
																				if (pSVar3 != null) {
																					if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj).klass). _1).element_class), lVar5 == 0)) goto LAB_02794a5c;
																					if ((int)pSVar3.Length != 0) {
																						pSVar3[0] = pIVar4;
																						func_0x026009b8(pSVar3.m_Items,pIVar4);
																						iStack_5c = this._DriftReclaims_k__BackingField;
																						pIVar4 =  func_0x02600b74(int_TypeInfo,&iStack_5c);
																						if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj).klass) ._1).element_class), lVar5 == 0)) goto LAB_02794a5c;
																						if (1 < (uint)pSVar3.Length) {
																							pSVar3[1] = pIVar4;
																							func_0x026009b8(pSVar3.m_Items + 1,pIVar4);
																							iStack_60 = this._OwnValueFixes_k__BackingField;
																							pIVar4 =  func_0x02600b74(int_TypeInfo,&iStack_60);
																							if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02794a5c;
																							if (2 < (uint)pSVar3.Length) {
																								pSVar3[2] = pIVar4;
																								func_0x026009b8(pSVar3.m_Items + 2,pIVar4);
																								iStack_6c = this._DriftLosses_k__BackingField;
																								pIVar4 =  func_0x02600b74(int_TypeInfo,&iStack_6c);
																								if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((pSVar3.obj). klass)._1). element_class), lVar5 == 0)) goto LAB_02794a5c;
																								if (3 < (uint)pSVar3.Length) {
																									pSVar3[3] = pIVar4;
																									func_0x026009b8(pSVar3.m_Items + 3,pIVar4);
																									pSVar7 = System_String.Format("heldElsewhere={0} drift={1}/{2}/{3}",pSVar3);
																									if (7 < (uint)values.Length) {
																										values[7] = pSVar7;
																										func_0x026009b8();
																										pSVar7 = System_String.Concat(values);
																										return pSVar7;
																									}
																								}
																							}
																						}
																					}
																					goto LAB_02794a54;
																				}
																			}
																			goto LAB_02794a58;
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
							}
						}
					}
				}
		LAB_02794a54:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02794a58:
		ThrowNullReferenceException();
	}

	internal void LocalGrabbed(NetworkedGrabbable item, HandGrabber hand)
	{
		int iVar1;
		int iVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		VirtualInvokeData *pVVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Interaction_HandGrabber_o *method_03;
		MethodInfo *pMVar8;
		MethodInfo *method_04;
		MethodInfo *in_x4;
		uint uVar9;
		Wardraft_Network_Items_IItemTransport_c *pWVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_Network_Items_IItemTransport_o *pWVar13;
		float now;

		method_03 = hand;
		Wardraft_Network_Items_ItemNetwork.OnSomeoneGrabbed(this,item,method_03);
		if (this._Active_k__BackingField == false) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(hand,null);
		if (bVar4) {
			return;
		}
		iVar6 = hand.handNode;
		item.releasedEarly = false;
		iVar5 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_01);
		item.lastActor = iVar5;
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,item,pMVar8);
		bVar4 = iVar6 == 4;
		pMVar8 = (ulong)bVar4;
		uVar9 = 1;
		if (!bVar4) {
			uVar9 = 2;
		}
		Wardraft_Network_Items_ItemNetwork.SendHold(this,item,hand,bVar4,in_x4);
		iVar6 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_02);
		uVar9 = uVar9 | iVar6 << 3;
		method_04 = (ulong)uVar9;
		now = UnityEngine_Time.get_time();
		if (item.casInFlight == false) {
			item.desired = uVar9;
			item.casAttempts = 0;
			item.hasDesired = true;
			item.driftStrikes = 0;
		LAB_027940fc:
			item.casInFlight = false;
		}
		else {
			item.desired = uVar9;
			item.casAttempts = 0;
			item.hasDesired = true;
			item.driftStrikes = 0;
			if (1.0 <= now - item.casTime) goto LAB_027940fc;
		}
		__this_00 = this;
		if (item == null) goto LAB_02790d24;
		if ((item.hasDesired != false) && (bVar4 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_00,item,now,method_04), !bVar4)) {
			iVar6 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,item,method_04);
			if (iVar6 == 0) {
				if (((((item.casInFlight == false) || (1.0 <= now - item.casTime)) && (Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,method_00), item.hasDesired != false)) && (bVar4 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_01,item,now,method_04), !bVar4)) && ((item.casInFlight == false || (1.0 <= now - item.casTime)))) {
					iVar6 = item.casAttempts;
					item.casInFlight = true;
					item.casTime = now;
					item.casAttempts = iVar6 + 1;
					bVar4 = item.hasConfirmed;
					iVar5 = item.confirmed;
					pWVar13 = this._Transport_k__BackingField;
					iVar1 = item.desired;
					if (pWVar13 != null) {
						pWVar10 = pWVar13.klass;
						iVar2 = item.itemId;
						uVar3._0_1_ = (pWVar10._2).rank;
						uVar3._1_1_ = (pWVar10._2).minimumAlignment;
						uVar11 = (ulong)uVar3;
						if ((bVar4 != false) || (iVar6 < 2)) {
							if (uVar3 != 0) {
								piVar12 = &((pWVar10._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
										pVVar7 = pWVar10.vtable + (*piVar12 + 8);
										goto LAB_02790cf4;
									}
									uVar11 = uVar11 - 1;
									piVar12 = piVar12 + 4;
								} while (uVar11 != 0);
							}
							pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Network_Items_IItemTransport_TypeInfo,8);
		LAB_02790cf4:
							(*pVVar7.methodPtr)(pWVar13,iVar2,bVar4 != false,iVar5,iVar1,pVVar7.method);
							return;
						}
						if (uVar3 != 0) {
							piVar12 = &((pWVar10._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar7 = pWVar10.vtable + (*piVar12 + 9);
									goto LAB_02790cc0;
								}
								uVar11 = uVar11 - 1;
								piVar12 = piVar12 + 4;
							} while (uVar11 != 0);
						}
						pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Network_Items_IItemTransport_TypeInfo,9);
		LAB_02790cc0:
						(*pVVar7.methodPtr)(pWVar13,iVar2,iVar1,pVVar7.method);
						return;
					}
					goto LAB_02790d24;
				}
			}
			else {
				if (item._Grabbable_k__BackingField == null) {
		LAB_02790d24:
					ThrowNullReferenceException();
				}
				bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
				if (bVar4) {
					Wardraft_Network_Items_ItemNetwork.Lose(this,item,iVar6,pMVar8);
				}
				item.hasDesired = false;
				item.casInFlight = false;
			}
		}
		return;
	}

	internal void LocalStowed(NetworkedGrabbable item, int slot)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		ushort uVar4;
		uint uVar5;
		bool bVar6;
		int iVar7;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		VirtualInvokeData *pVVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar9;
		uint uVar10;
		Wardraft_Network_Items_IItemTransport_c *pWVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Network_Items_IItemTransport_o *pWVar14;
		float now;

		pMVar9 = (ulong)(uint)slot;
		item.localStowSlot = slot;
		Wardraft_Network_Items_ItemNetwork.OnSomeoneGrabbed(this,item,pMVar9);
		if (this._Active_k__BackingField == false) {
			return;
		}
		item.releasedEarly = false;
		iVar7 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_01);
		item.lastActor = iVar7;
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,item,pMVar9);
		iVar7 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_02);
		uVar10 = 4;
		if (slot == 2) {
			uVar10 = 5;
		}
		uVar5 = 3;
		if (slot != 0) {
			uVar5 = uVar10;
		}
		uVar5 = uVar5 | iVar7 << 3;
		pMVar9 = (ulong)uVar5;
		now = UnityEngine_Time.get_time();
		if (item.casInFlight == false) {
			item.desired = uVar5;
			item.casAttempts = 0;
			item.hasDesired = true;
			item.driftStrikes = 0;
		LAB_027940fc:
			item.casInFlight = false;
		}
		else {
			item.desired = uVar5;
			item.casAttempts = 0;
			item.hasDesired = true;
			item.driftStrikes = 0;
			if (1.0 <= now - item.casTime) goto LAB_027940fc;
		}
		__this_00 = this;
		if (item == null) goto LAB_02790d24;
		if ((item.hasDesired != false) && (bVar6 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_00,item,now,pMVar9), !bVar6))
		{
			iVar7 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,item,pMVar9);
			if (iVar7 == 0) {
				if (((((item.casInFlight == false) || (1.0 <= now - item.casTime)) && (Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,method_00), item.hasDesired != false)) && (bVar6 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_01,item,now,pMVar9), !bVar6)) && ((item.casInFlight == false || (1.0 <= now - item.casTime)))) {
					iVar7 = item.casAttempts;
					item.casInFlight = true;
					item.casTime = now;
					item.casAttempts = iVar7 + 1;
					bVar6 = item.hasConfirmed;
					iVar1 = item.confirmed;
					pWVar14 = this._Transport_k__BackingField;
					iVar2 = item.desired;
					if (pWVar14 != null) {
						pWVar11 = pWVar14.klass;
						iVar3 = item.itemId;
						uVar4._0_1_ = (pWVar11._2).rank;
						uVar4._1_1_ = (pWVar11._2).minimumAlignment;
						uVar12 = (ulong)uVar4;
						if ((bVar6 != false) || (iVar7 < 2)) {
							if (uVar4 != 0) {
								piVar13 = &((pWVar11._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
										pVVar8 = pWVar11.vtable + (*piVar13 + 8);
										goto LAB_02790cf4;
									}
									uVar12 = uVar12 - 1;
									piVar13 = piVar13 + 4;
								} while (uVar12 != 0);
							}
							pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Network_Items_IItemTransport_TypeInfo,8);
		LAB_02790cf4:
							(*pVVar8.methodPtr)(pWVar14,iVar3,bVar6 != false,iVar1,iVar2,pVVar8.method);
							return;
						}
						if (uVar4 != 0) {
							piVar13 = &((pWVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar8 = pWVar11.vtable + (*piVar13 + 9);
									goto LAB_02790cc0;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Network_Items_IItemTransport_TypeInfo,9);
		LAB_02790cc0:
						(*pVVar8.methodPtr)(pWVar14,iVar3,iVar2,pVVar8.method);
						return;
					}
					goto LAB_02790d24;
				}
			}
			else {
				if (item._Grabbable_k__BackingField == null) {
		LAB_02790d24:
					ThrowNullReferenceException();
				}
				bVar6 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
				if (bVar6) {
					Wardraft_Network_Items_ItemNetwork.Lose(this,item,iVar7,method);
				}
				item.hasDesired = false;
				item.casInFlight = false;
			}
		}
		return;
	}

	internal void LocalReleased(NetworkedGrabbable item)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		ushort uVar4;
		uint uVar5;
		bool bVar6;
		int iVar7;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		VirtualInvokeData *pVVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		Wardraft_Network_Items_IItemTransport_c *pWVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_Network_Items_IItemTransport_o *pWVar12;
		float now;

		if (this._Active_k__BackingField == false) {
			return;
		}
		if (item.suppressRelease != false) {
			return;
		}
		iVar7 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,item);
		item.lastActor = iVar7;
		Wardraft_Network_Items_NetworkedGrabbable.StartStreaming(item);
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,item,method);
		iVar7 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_01);
		uVar5 = iVar7 << 3;
		method_02 = (ulong)uVar5;
		now = UnityEngine_Time.get_time();
		if (item.casInFlight == false) {
			item.desired = uVar5;
			item.casAttempts = 0;
			item.hasDesired = true;
			item.driftStrikes = 0;
		LAB_027940fc:
			item.casInFlight = false;
		}
		else {
			item.desired = uVar5;
			item.casAttempts = 0;
			item.hasDesired = true;
			item.driftStrikes = 0;
			if (1.0 <= now - item.casTime) goto LAB_027940fc;
		}
		__this_00 = this;
		if (item == null) goto LAB_02790d24;
		if ((item.hasDesired != false) && (bVar6 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_00,item,now,method_02), !bVar6)) {
			iVar7 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,item,method_02);
			if (iVar7 == 0) {
				if (((((item.casInFlight == false) || (1.0 <= now - item.casTime)) && (Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,method_00), item.hasDesired != false)) && (bVar6 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_01,item,now,method_02), !bVar6)) && ((item.casInFlight == false || (1.0 <= now - item.casTime)))) {
					iVar7 = item.casAttempts;
					item.casInFlight = true;
					item.casTime = now;
					item.casAttempts = iVar7 + 1;
					bVar6 = item.hasConfirmed;
					iVar1 = item.confirmed;
					pWVar12 = this._Transport_k__BackingField;
					iVar2 = item.desired;
					if (pWVar12 != null) {
						pWVar9 = pWVar12.klass;
						iVar3 = item.itemId;
						uVar4._0_1_ = (pWVar9._2).rank;
						uVar4._1_1_ = (pWVar9._2).minimumAlignment;
						uVar10 = (ulong)uVar4;
						if ((bVar6 != false) || (iVar7 < 2)) {
							if (uVar4 != 0) {
								piVar11 = &((pWVar9._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
										pVVar8 = pWVar9.vtable + (*piVar11 + 8);
										goto LAB_02790cf4;
									}
									uVar10 = uVar10 - 1;
									piVar11 = piVar11 + 4;
								} while (uVar10 != 0);
							}
							pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Network_Items_IItemTransport_TypeInfo,8);
		LAB_02790cf4:
							(*pVVar8.methodPtr)(pWVar12,iVar3,bVar6 != false,iVar1,iVar2,pVVar8.method);
							return;
						}
						if (uVar4 != 0) {
							piVar11 = &((pWVar9._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar8 = pWVar9.vtable + (*piVar11 + 9);
									goto LAB_02790cc0;
								}
								uVar10 = uVar10 - 1;
								piVar11 = piVar11 + 4;
							} while (uVar10 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Network_Items_IItemTransport_TypeInfo,9);
		LAB_02790cc0:
						(*pVVar8.methodPtr)(pWVar12,iVar3,iVar2,pVVar8.method);
						return;
					}
					goto LAB_02790d24;
				}
			}
			else {
				if (item._Grabbable_k__BackingField == null) {
		LAB_02790d24:
					ThrowNullReferenceException();
				}
				bVar6 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
				if (bVar6) {
					Wardraft_Network_Items_ItemNetwork.Lose(this,item,iVar7,in_x3);
				}
				item.hasDesired = false;
				item.casInFlight = false;
			}
		}
		return;
	}

	internal void LocalMagInserted(NetworkedGrabbable gun)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		ushort uVar4;
		uint uVar5;
		bool bVar6;
		int iVar7;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		VirtualInvokeData *pVVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar9;
		MethodInfo *in_x3;
		Wardraft_Network_Items_IItemTransport_c *pWVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_Network_Items_IItemTransport_o *pWVar13;
		float now;

		if (this._Active_k__BackingField == false) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		bVar6 = UnityEngine_Object.op_Equality(gun,null);
		if (bVar6) {
			return;
		}
		bVar6 = Wardraft_Network_Items_ItemNetwork.IsMine(this,gun,pMVar9);
		if (bVar6) {
			return;
		}
		iVar7 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_01);
		gun.lastActor = iVar7;
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,gun,pMVar9);
		iVar7 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_02);
		uVar5 = iVar7 << 3;
		pMVar9 = (ulong)uVar5;
		now = UnityEngine_Time.get_time();
		if (gun.casInFlight == false) {
			gun.desired = uVar5;
			gun.casAttempts = 0;
			gun.hasDesired = true;
			gun.driftStrikes = 0;
		LAB_027940fc:
			gun.casInFlight = false;
		}
		else {
			gun.desired = uVar5;
			gun.casAttempts = 0;
			gun.hasDesired = true;
			gun.driftStrikes = 0;
			if (1.0 <= now - gun.casTime) goto LAB_027940fc;
		}
		__this_00 = this;
		if (gun == null) goto LAB_02790d24;
		if ((gun.hasDesired != false) && (bVar6 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_00,gun,now,pMVar9), !bVar6))
		{
			iVar7 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,gun,pMVar9);
			if (iVar7 == 0) {
				if (((((gun.casInFlight == false) || (1.0 <= now - gun.casTime)) && (Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,method_00), gun.hasDesired != false)) && (bVar6 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_01,gun,now,pMVar9), !bVar6)) && ((gun.casInFlight == false || (1.0 <= now - gun.casTime)))) {
					iVar7 = gun.casAttempts;
					gun.casInFlight = true;
					gun.casTime = now;
					gun.casAttempts = iVar7 + 1;
					bVar6 = gun.hasConfirmed;
					iVar1 = gun.confirmed;
					pWVar13 = this._Transport_k__BackingField;
					iVar2 = gun.desired;
					if (pWVar13 != null) {
						pWVar10 = pWVar13.klass;
						iVar3 = gun.itemId;
						uVar4._0_1_ = (pWVar10._2).rank;
						uVar4._1_1_ = (pWVar10._2).minimumAlignment;
						uVar11 = (ulong)uVar4;
						if ((bVar6 != false) || (iVar7 < 2)) {
							if (uVar4 != 0) {
								piVar12 = &((pWVar10._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
										pVVar8 = pWVar10.vtable + (*piVar12 + 8);
										goto LAB_02790cf4;
									}
									uVar11 = uVar11 - 1;
									piVar12 = piVar12 + 4;
								} while (uVar11 != 0);
							}
							pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Network_Items_IItemTransport_TypeInfo,8);
		LAB_02790cf4:
							(*pVVar8.methodPtr)(pWVar13,iVar3,bVar6 != false,iVar1,iVar2,pVVar8.method);
							return;
						}
						if (uVar4 != 0) {
							piVar12 = &((pWVar10._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar8 = pWVar10.vtable + (*piVar12 + 9);
									goto LAB_02790cc0;
								}
								uVar11 = uVar11 - 1;
								piVar12 = piVar12 + 4;
							} while (uVar11 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Network_Items_IItemTransport_TypeInfo,9);
		LAB_02790cc0:
						(*pVVar8.methodPtr)(pWVar13,iVar3,iVar2,pVVar8.method);
						return;
					}
					goto LAB_02790d24;
				}
			}
			else {
				if (gun._Grabbable_k__BackingField == null) {
		LAB_02790d24:
					ThrowNullReferenceException();
				}
				bVar6 = Wardraft_Interaction_Grabbable.get_IsHeld(gun._Grabbable_k__BackingField);
				if (bVar6) {
					Wardraft_Network_Items_ItemNetwork.Lose(this,gun,iVar7,in_x3);
				}
				gun.hasDesired = false;
				gun.casInFlight = false;
			}
		}
		return;
	}

	internal void LocalMagEjected(NetworkedGrabbable mag)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		ushort uVar4;
		uint uVar5;
		bool bVar6;
		int iVar7;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		VirtualInvokeData *pVVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar9;
		MethodInfo *in_x3;
		Wardraft_Network_Items_IItemTransport_c *pWVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_Network_Items_IItemTransport_o *pWVar13;
		float now;

		if (this._Active_k__BackingField == false) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		bVar6 = UnityEngine_Object.op_Equality(mag,null);
		if (bVar6) {
			return;
		}
		iVar7 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_01);
		mag.lastActor = iVar7;
		Wardraft_Network_Items_NetworkedGrabbable.StartStreaming(mag);
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,mag,pMVar9);
		iVar7 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_02);
		uVar5 = iVar7 << 3;
		pMVar9 = (ulong)uVar5;
		now = UnityEngine_Time.get_time();
		if (mag.casInFlight == false) {
			mag.desired = uVar5;
			mag.casAttempts = 0;
			mag.hasDesired = true;
			mag.driftStrikes = 0;
		LAB_027940fc:
			mag.casInFlight = false;
		}
		else {
			mag.desired = uVar5;
			mag.casAttempts = 0;
			mag.hasDesired = true;
			mag.driftStrikes = 0;
			if (1.0 <= now - mag.casTime) goto LAB_027940fc;
		}
		__this_00 = this;
		if (mag == null) goto LAB_02790d24;
		if ((mag.hasDesired != false) && (bVar6 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_00,mag,now,pMVar9), !bVar6))
		{
			iVar7 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,mag,pMVar9);
			if (iVar7 == 0) {
				if (((((mag.casInFlight == false) || (1.0 <= now - mag.casTime)) && (Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,method_00), mag.hasDesired != false)) && (bVar6 = Wardraft_Network_Items_ItemNetwork.ReconcileDone(__this_01,mag,now,pMVar9), !bVar6)) && ((mag.casInFlight == false || (1.0 <= now - mag.casTime)))) {
					iVar7 = mag.casAttempts;
					mag.casInFlight = true;
					mag.casTime = now;
					mag.casAttempts = iVar7 + 1;
					bVar6 = mag.hasConfirmed;
					iVar1 = mag.confirmed;
					pWVar13 = this._Transport_k__BackingField;
					iVar2 = mag.desired;
					if (pWVar13 != null) {
						pWVar10 = pWVar13.klass;
						iVar3 = mag.itemId;
						uVar4._0_1_ = (pWVar10._2).rank;
						uVar4._1_1_ = (pWVar10._2).minimumAlignment;
						uVar11 = (ulong)uVar4;
						if ((bVar6 != false) || (iVar7 < 2)) {
							if (uVar4 != 0) {
								piVar12 = &((pWVar10._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
										pVVar8 = pWVar10.vtable + (*piVar12 + 8);
										goto LAB_02790cf4;
									}
									uVar11 = uVar11 - 1;
									piVar12 = piVar12 + 4;
								} while (uVar11 != 0);
							}
							pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Network_Items_IItemTransport_TypeInfo,8);
		LAB_02790cf4:
							(*pVVar8.methodPtr)(pWVar13,iVar3,bVar6 != false,iVar1,iVar2,pVVar8.method);
							return;
						}
						if (uVar4 != 0) {
							piVar12 = &((pWVar10._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar8 = pWVar10.vtable + (*piVar12 + 9);
									goto LAB_02790cc0;
								}
								uVar11 = uVar11 - 1;
								piVar12 = piVar12 + 4;
							} while (uVar11 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Network_Items_IItemTransport_TypeInfo,9);
		LAB_02790cc0:
						(*pVVar8.methodPtr)(pWVar13,iVar3,iVar2,pVVar8.method);
						return;
					}
					goto LAB_02790d24;
				}
			}
			else {
				if (mag._Grabbable_k__BackingField == null) {
		LAB_02790d24:
					ThrowNullReferenceException();
				}
				bVar6 = Wardraft_Interaction_Grabbable.get_IsHeld(mag._Grabbable_k__BackingField);
				if (bVar6) {
					Wardraft_Network_Items_ItemNetwork.Lose(this,mag,iVar7,in_x3);
				}
				mag.hasDesired = false;
				mag.casInFlight = false;
			}
		}
		return;
	}

	internal void RemoteMagEjected(NetworkedGrabbable mag, int sender)
	{
		int iVar1;
		ushort uVar2;
		int iVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		VirtualInvokeData *pVVar7;
		UnityEngine_Transform_o *pUVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *pMVar9;
		Wardraft_Network_Items_IItemTransport_c *pWVar10;
		Wardraft_Network_Items_NetworkedGrabbable_Snapshot_array *pWVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Network_Items_IItemTransport_o *pWVar14;
		UnityEngine_Quaternion_o UVar15;
		UnityEngine_Vector3_o UVar16;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(mag,null);
		if (bVar4) {
			return;
		}
		mag.lastActor = sender;
		mag.releasedEarly = true;
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,mag,pMVar9);
		pMVar9 = 0x0;
		if (mag._Network_k__BackingField != null) {
			if ((mag.bufferedSeated != false) && (mag.snapshotCount != 0)) {
				mag.bufferedSeated = false;
				pWVar14 = mag._Network_k__BackingField._Transport_k__BackingField;
				if (pWVar14 != null) {
					pWVar10 = pWVar14.klass;
					uVar2._0_1_ = (pWVar10._2).rank;
					uVar2._1_1_ = (pWVar10._2).minimumAlignment;
					uVar12 = (ulong)uVar2;
					if (uVar12 != 0) {
						piVar13 = &((pWVar10._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
								pVVar7 = pWVar10.vtable + (*piVar13 + 5);
								goto LAB_027a0b00;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Network_Items_IItemTransport_TypeInfo,5);
		LAB_027a0b00:
					iVar5 = (*pVVar7.methodPtr)(pWVar14,pVVar7.method);
					iVar6 = Wardraft_Network_Items_NetworkedGrabbable.get_DelayMs(mag,method_00);
					pWVar11 = mag.snapshots;
					if (pWVar11 != null) {
						if ((int)pWVar11.Length == 0) goto LAB_027a0ce8;
						iVar3 = pWVar11[0].time + -1;
						iVar1 = iVar5 - iVar6;
						if (iVar3 <= iVar5 - iVar6) {
							iVar1 = iVar3;
						}
						pUVar8 = UnityEngine_Component.get_transform(mag);
						if (pUVar8 != null) {
							UVar16 = UnityEngine_Transform.get_position(pUVar8);
							pUVar8 = UnityEngine_Component.get_transform(mag);
							if (pUVar8 != null) {
								UVar15 = UnityEngine_Transform.get_rotation(pUVar8);
								pWVar11 = mag.snapshots;
								if (pWVar11 != null) {
									iVar5 = mag.snapshotCount;
									if (iVar5 == (int)pWVar11.Length) {
										if (iVar5 == 0) {
		LAB_027a0ce8:
											ThrowIndexOutOfRangeException();
										}
										pWVar11[0].time = iVar1;
										pWVar11[0].position.x = UVar16.x;
										pWVar11[0].position.y = UVar16.y;
										pWVar11[0].position.z = UVar16.z;
										pWVar11[0].rotation.x = UVar15.x;
										pWVar11[0].rotation.y = UVar15.y;
										pWVar11[0].rotation.z = UVar15.z;
										pWVar11[0].rotation.w = UVar15.w;
										*(undefined8 *)&pWVar11[0].velocity.z = 0;
										pWVar11[0].velocity.x = 0.0;
										pWVar11[0].velocity.y = 0.0;
									}
									else {
										System_Array.Copy(pWVar11,0,pWVar11,1,iVar5);
										pWVar11 = mag.snapshots;
										if (pWVar11 == null) goto LAB_027a0ce4;
										if ((int)pWVar11.Length == 0) goto LAB_027a0ce8;
										pWVar11[0].time = iVar1;
										pWVar11[0].position.x = UVar16.x;
										pWVar11[0].position.y = UVar16.y;
										pWVar11[0].position.z = UVar16.z;
										pWVar11[0].rotation.x = UVar15.x;
										pWVar11[0].rotation.y = UVar15.y;
										pWVar11[0].rotation.z = UVar15.z;
										pWVar11[0].rotation.w = UVar15.w;
										*(undefined8 *)&pWVar11[0].velocity.z = 0;
										pWVar11[0].velocity.x = 0.0;
										pWVar11[0].velocity.y = 0.0;
										mag.snapshotCount = mag.snapshotCount + 1;
									}
									if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar5 = Wardraft_Network_Items_NetworkedGrabbable. _EjectsReplayed_k__BackingField;
									if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Network_Items_NetworkedGrabbable. _EjectsReplayed_k__BackingField = iVar5 + 1;
									return;
								}
							}
						}
					}
				}
		LAB_027a0ce4:
				ThrowNullReferenceException();
			}
			Wardraft_Network_Items_NetworkedGrabbable.SeedInterpolation(mag,pMVar9);
		}
		return;
	}

	[CompilerGenerated]
	public void add_PlayerLeft(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = this.PlayerLeft;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.PlayerLeft,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_PlayerLeft(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = this.PlayerLeft;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.PlayerLeft,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public void OnPlayerLeft(int actor)
	{
		System_Action_int__o *pSVar1;
		float fVar2;

		if (this._Active_k__BackingField != false) {
			if ((this.askedMaster == actor) && (fVar2 = UnityEngine_Time.get_realtimeSinceStartup(), fVar2 - this.snapshotAskedAt < 20.0)) {
				this.reaskLeaver = actor;
				fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
				this.reaskSince = fVar2;
			}
			Wardraft_Network_Items_ItemNetwork.OnPlayerLeftItems(this,actor,method);
			pSVar1 = this.PlayerLeft;
			if (pSVar1 != null) {
				(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,actor,pSVar1.method);
			}
		}
		return;
	}

	private void OnPlayerLeftItems(int actor)
	{
		int iVar1;
		ushort uVar2;
		ushort uVar3;
		Il2CppObject *__this_00;
		bool bVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		VirtualInvokeData *pVVar8;
		MethodInfo *method_00;
		Wardraft_Network_Items_IItemTransport_c *pWVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_Network_Items_IItemTransport_o *pWVar12;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		pWVar12 = this._Transport_k__BackingField;
		if (pWVar12 != null) {
			pWVar9 = pWVar12.klass;
			uVar2._0_1_ = (pWVar9._2).rank;
			uVar2._1_1_ = (pWVar9._2).minimumAlignment;
			uVar10 = (ulong)uVar2;
			if (uVar10 != 0) {
				piVar11 = &((pWVar9._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
						pVVar8 = pWVar9.vtable + (*piVar11 + 3);
						goto LAB_02795758;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			method = 0x3;
			pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pWVar12);
		LAB_02795758:
			iVar5 = (*pVVar8.methodPtr)(pWVar12,pVVar8.method);
			iVar6 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
			if (this.list != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.list,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				SStack_80._index = SStack_98._index;
				SStack_80._version = SStack_98._version;
				SStack_80._list = SStack_98._list;
				SStack_80._current = SStack_98._current;
				while( true ) {
					bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
					__this_00 = SStack_80._current;
					if (!bVar4) break;
					iVar7 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(SStack_80._current);
					if (iVar7 == actor) {
						method = 0x0;
						Wardraft_Network_Items_NetworkedGrabbable.SetFollow(__this_00,0,false,0,0);
					}
					if (((iVar5 == iVar6) && (*(bool *)((long)__this_00 + 0x50) != false)) && (iVar7 = *(int *)((long)__this_00 + 0x54), actor == iVar7 >> 3)) {
						pWVar12 = this._Transport_k__BackingField;
						pWVar9 = pWVar12.klass;
						iVar1 = *(int *)((long)__this_00 + 0x20);
						uVar3._0_1_ = (pWVar9._2).rank;
						uVar3._1_1_ = (pWVar9._2).minimumAlignment;
						uVar10 = (ulong)uVar3;
						if (uVar10 != 0) {
							piVar11 = &((pWVar9._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar8 = pWVar9.vtable + (*piVar11 + 8);
									goto LAB_02795874;
								}
								uVar10 = uVar10 - 1;
								piVar11 = piVar11 + 4;
							} while (uVar10 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Network_Items_IItemTransport_TypeInfo,8);
		LAB_02795874:
						method = 0x1;
						(*pVVar8.methodPtr)(pWVar12,iVar1,1,iVar7,0,pVVar8.method);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
				if (this.list != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.list,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
					SStack_80._index = SStack_98._index;
					SStack_80._version = SStack_98._version;
					SStack_80._list = SStack_98._list;
					SStack_80._current = SStack_98._current;
					while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), bVar4) {
						Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,SStack_80._current,method);
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
					if (iVar5 == iVar6) {
						Wardraft_Network_Items_ItemNetwork.DespawnLeaverFloaters(this,actor,method);
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_LeaverFloatersRemoved()
	{
		return Wardraft_Network_Items_ItemNetwork. _LeaverFloatersRemoved_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LeaverFloatersRemoved(int value)
	{
		Wardraft_Network_Items_ItemNetwork._LeaverFloatersRemoved_k__BackingField = value;
		return;
	}

	private void DespawnLeaverFloaters(int actor)
	{
		uint uVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		System_Object_array *args;
		long lVar5;
		Il2CppObject *pIVar6;
		undefined8 uVar7;
		MethodInfo *pMVar8;
		System_Collections_Generic_List_NetworkedGrabbable__o *pSVar9;
		Wardraft_Network_Items_NetworkedGrabbable_array *pWVar10;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar11;
		Wardraft_Interaction_Grabbable_o *__this_00;
		System_String_o *pSVar12;
		int iStack_a4;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		long lStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		lStack_88 = 0;
		pSVar9 = this.scratchItems;
		if (pSVar9 != null) {
			iVar4 = pSVar9._size;
			pSVar9._size = 0;
			pSVar9._version = pSVar9._version + 1;
			if (0 < iVar4) {
				System_Array.Clear(pSVar9._items,0,iVar4);
			}
			if (this.list != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_a0,this.list,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				SStack_80._list =  CONCAT44(SStack_a0._list._4_4_,(int)SStack_a0._list);
				SStack_80._index = SStack_a0._index;
				SStack_80._version = SStack_a0._version;
				SStack_80._current = SStack_a0._current;
		LAB_02795b54:
				bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
				pIVar2 = SStack_80._current;
				if (bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pIVar2,null);
					if (!bVar3) {
						pMVar8 = &lStack_88;
						bVar3 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime,*(int *)((long)pIVar2 + 0x20),(Il2CppObject **)pMVar8,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
						if (bVar3) {
							if (*(int *)(lStack_88 + 0x18) != actor) {
								iVar4 = ((uint)*(int *)((long)pIVar2 + 0x20) >> 0xe) - 2;
								if (*(int *)((long)pIVar2 + 0x20) < 0x8000) {
									iVar4 = -1;
								}
								if (iVar4 != actor) goto LAB_02795b54;
							}
							if (*(int *)(lStack_88 + 0x1c) < 1000) {
								__this_00 = *(Wardraft_Interaction_Grabbable_o **)((long)pIVar2 + 0x28);
								bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
								if ((((!bVar3) && (__this_00._HeldElsewhere_k__BackingField == false)) && (__this_00._IsStowed_k__BackingField == false)) && (iVar4 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,pIVar2, pMVar8), iVar4 == 0)) {
									x = Wardraft_Network_Items_NetworkedGrabbable.SeatedInGun(pIVar2);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar3) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar3 = UnityEngine_Object.op_Inequality(x,pIVar2);
										if (bVar3) goto LAB_02795b54;
									}
									pMVar8 = Method_System_Collections_Generic_List<NetworkedGrabbable>_Add__;
									if (__this_00.holdStill == false) {
										if (*(int *)(lStack_88 + 0x1c) != 0x385) goto LAB_02795b54;
									}
									pSVar9 = this.scratchItems;
									pWVar10 = pSVar9._items;
									pSVar9._version = pSVar9._version + 1;
									uVar1 = pSVar9._size;
									if (uVar1 < (uint)pWVar10.Length) {
										pSVar9._size = uVar1 + 1;
										pWVar10[(int)uVar1] = pIVar2;
										func_0x026009b8(pWVar10.m_Items + (int)uVar1,pIVar2);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar9,pIVar2, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
						}
					}
					goto LAB_02795b54;
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
				if (this.scratchItems != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_a0,this.scratchItems,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
					SStack_80._list =  CONCAT44(SStack_a0._list._4_4_,(int)SStack_a0._list);
					SStack_80._index = SStack_a0._index;
					SStack_80._version = SStack_a0._version;
					SStack_80._current = SStack_a0._current;
					while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), pIVar2 = SStack_80._current, bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pIVar2,null);
						if (!bVar3) {
							pWVar11 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
							iVar4 = pWVar11._LeaverFloatersRemoved_k__BackingField;
							if (cRam0000000005e0969b == '\0') {
								func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
								cRam0000000005e0969b = '\x01';
								pWVar11 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
							}
							pWVar11._LeaverFloatersRemoved_k__BackingField = iVar4 + 1;
							args = func_0x02600adc(object___TypeInfo,4);
							pSVar12 = this.Name;
							args[0] = pSVar12;
							func_0x026009b8(args.m_Items,pSVar12);
							SStack_a0._list._0_4_ = actor;
							pIVar6 = func_0x02600b74(int_TypeInfo,&SStack_a0);
							args[1] = pIVar6;
							func_0x026009b8(args.m_Items + 1,pIVar6);
							pSVar12 = UnityEngine_Object.get_name(pIVar2);
							args[2] = pSVar12;
							func_0x026009b8(args.m_Items + 2,pSVar12);
							iStack_a4 = *(int *)((long)pIVar2 + 0x20);
							pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_a4);
							args[3] = pIVar6;
							func_0x026009b8(args.m_Items + 3,pIVar6);
							pMVar8 = 0x0;
							pSVar12 = System_String.Format("[{0}] player {1} left: their untouched '{2}' (id {3}) removed.",args);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.Log(pSVar12);
							Wardraft_Network_Items_ItemNetwork.Despawn(this,pIVar2,pMVar8);
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
					pSVar9 = this.scratchItems;
					if (pSVar9 != null) {
						iVar4 = pSVar9._size;
						pSVar9._size = 0;
						pSVar9._version = pSVar9._version + 1;
						if (0 < iVar4) {
							System_Array.Clear(pSVar9._items,0,iVar4);
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void TickReask()
	{
		ushort uVar1;
		ushort uVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		VirtualInvokeData *pVVar6;
		System_String_o *pSVar7;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		Wardraft_Network_Items_IItemTransport_c *pWVar8;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar9;
		ulong uVar10;
		int *piVar11;
		System_String_o *pSVar12;
		Wardraft_Network_Items_IItemTransport_o *pWVar13;
		System_String_o *arg0;
		float fVar14;
		undefined1 auVar15 [16];
		undefined4 uStack_3c;
		int iStack_38;
		int iStack_34;

		iStack_34 = 0;
		if (0.0 <= this.reaskSince) {
			fVar14 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar14 - this.reaskSince <= 20.0) {
				pWVar13 = this._Transport_k__BackingField;
				if (pWVar13 == null) {
		LAB_02792fe4:
					ThrowNullReferenceException();
				}
				pWVar8 = pWVar13.klass;
				uVar1._0_1_ = (pWVar8._2).rank;
				uVar1._1_1_ = (pWVar8._2).minimumAlignment;
				uVar10 = (ulong)uVar1;
				if (uVar10 != 0) {
					piVar11 = &((pWVar8._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
							pVVar6 = pWVar8.vtable + (*piVar11 + 3);
							goto LAB_02792dc4;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_02792dc4:
				iVar3 = (*pVVar6.methodPtr)(pWVar13,pVVar6.method);
				if ((iVar3 != 0) && (iVar3 != this.reaskLeaver)) {
					iStack_34 = iVar3;
					iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
					if (iVar3 != iVar4) {
						pWVar13 = this._Transport_k__BackingField;
						if (pWVar13 == null) goto LAB_02792fe4;
						pWVar8 = pWVar13.klass;
						uVar2._0_1_ = (pWVar8._2).rank;
						uVar2._1_1_ = (pWVar8._2).minimumAlignment;
						uVar10 = (ulong)uVar2;
						if (uVar10 != 0) {
							piVar11 = &((pWVar8._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar6 = pWVar8.vtable + (*piVar11 + 4);
									goto LAB_02792e50;
								}
								uVar10 = uVar10 - 1;
								piVar11 = piVar11 + 4;
							} while (uVar10 != 0);
						}
						pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Network_Items_IItemTransport_TypeInfo,4);
		LAB_02792e50:
						uVar10 = (*pVVar6.methodPtr)(pWVar13,iVar3,pVVar6.method);
						if ((uVar10 & 1) == 0) {
							return;
						}
					}
					this.askedMaster = iVar3;
					this.reaskSince = -1.0;
					pWVar9 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					iVar4 = pWVar9._SnapshotReasks_k__BackingField;
					if (cRam0000000005e0969d == '\0') {
						func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
						cRam0000000005e0969d = '\x01';
						pWVar9 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					}
					pWVar9._SnapshotReasks_k__BackingField = iVar4 + 1;
					arg0 = this.Name;
					iStack_38 = this.reaskLeaver;
					auVar15 = func_0x02600b74(int_TypeInfo,&iStack_38);
					iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,auVar15._8_8_);
					pSVar12 = "[{0}] the master we asked (actor {1}) left inside our join window: asking {2} for the item records again.";
					pSVar7 = "everybody (we are the master now)";
					if (iVar3 != iVar4) {
						pSVar7 = System_Int32.ToString((int)&iStack_34);
						pSVar7 = System_String.Concat("the new master ",pSVar7);
					}
					pSVar12 = System_String.Format(pSVar12,arg0,auVar15._0_8_,pSVar7);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar12);
					auVar15 = func_0x02600adc(byte___TypeInfo,0);
					iVar4 = iStack_34;
					iVar5 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,auVar15._8_8_);
					iVar3 = 0;
					if (iVar4 != iVar5) {
						iVar3 = iStack_34;
					}
					Wardraft_Network_Items_ItemNetwork.Send(this,0x9c,auVar15._0_8_,true,iVar3,in_x5);
				}
			}
			else {
				this.reaskSince = -1.0;
				pSVar12 = this.Name;
				iStack_38 = this.reaskLeaver;
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_38);
				uStack_3c = 0x41a00000;
				arg2 = func_0x02600b74(float_TypeInfo,&uStack_3c);
				pSVar12 = System_String.Format("[{0}] item re-ask after actor {1} left: no new master in {2:F0} s, given up.",pSVar12,arg1,arg2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar12);
			}
		}
		return;
	}

	private void Send(ItemMessage kind, byte[] payload, bool reliable, int target = 0)
	{
		ushort uVar1;
		VirtualInvokeData *pVVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Network_Items_IItemTransport_c *pWVar3;
		ulong uVar4;
		int *piVar5;
		Wardraft_Network_Items_IItemTransport_o *pWVar6;

		method_00 = (ulong)kind;
		Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,method_00);
		pWVar6 = this._Transport_k__BackingField;
		if (pWVar6 != null) {
			pWVar3 = pWVar6.klass;
			uVar1._0_1_ = (pWVar3._2).rank;
			uVar1._1_1_ = (pWVar3._2).minimumAlignment;
			uVar4 = (ulong)uVar1;
			if (uVar4 != 0) {
				piVar5 = &((pWVar3._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar5 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
						pVVar2 = pWVar3.vtable + (*piVar5 + 7);
						goto LAB_02793510;
					}
					uVar4 = uVar4 - 1;
					piVar5 = piVar5 + 4;
				} while (uVar4 != 0);
			}
			pVVar2 = (VirtualInvokeData *) func_0x025e35b8(pWVar6,Wardraft_Network_Items_IItemTransport_TypeInfo,7);
		LAB_02793510:
			(*pVVar2.methodPtr)(pWVar6,(ulong)kind,payload,reliable,target,pVVar2.method);
			this._MessagesSent_k__BackingField = this._MessagesSent_k__BackingField + 1;
			if (payload != null) {
				this._BytesSent_k__BackingField = this._BytesSent_k__BackingField + (int)payload.Length;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	internal void SendFrom(NetWriter w, ItemMessage kind, bool reliable)
	{
		ushort uVar1;
		VirtualInvokeData *pVVar2;
		System_Byte_array *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		undefined8 in_x6;
		undefined8 in_x7;
		Wardraft_Network_Items_IItemTransport_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Network_Items_IItemTransport_o *pWVar7;
		undefined8 unaff_x30;

		pSVar3 = Wardraft_Network_Items_NetWriter.ToArray(w,w);
		method_00 = (ulong)kind;
		Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,method_00);
		pWVar7 = this._Transport_k__BackingField;
		if (pWVar7 != null) {
			pWVar4 = pWVar7.klass;
			uVar1._0_1_ = (pWVar4._2).rank;
			uVar1._1_1_ = (pWVar4._2).minimumAlignment;
			uVar5 = (ulong)uVar1;
			if (uVar5 != 0) {
				piVar6 = &((pWVar4._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
						pVVar2 = pWVar4.vtable + (*piVar6 + 7);
						goto LAB_02793510;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pVVar2 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Network_Items_IItemTransport_TypeInfo,7);
		LAB_02793510:
			(*pVVar2.methodPtr) (pWVar7,(ulong)kind,pSVar3,reliable,0,pVVar2.method,in_x6,in_x7, unaff_x30);
			this._MessagesSent_k__BackingField = this._MessagesSent_k__BackingField + 1;
			if (pSVar3 != null) {
				this._BytesSent_k__BackingField = this._BytesSent_k__BackingField + (int)pSVar3.Length;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void SendHold(NetworkedGrabbable item, HandGrabber hand, bool left)
	{
		ushort uVar1;
		VirtualInvokeData *pVVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Network_Items_NetWriter_o *pWVar4;
		UnityEngine_Transform_o *__this_00;
		System_Byte_array *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		undefined8 in_x6;
		undefined8 in_x7;
		Wardraft_Network_Items_IItemTransport_c *pWVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Network_Items_IItemTransport_o *pWVar9;
		undefined8 unaff_x30;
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
		UnityEngine_Quaternion_o UVar20;
		UnityEngine_Vector3_o point;

		if ((hand != null) && (pUVar3 = UnityEngine_Component.get_transform(hand), pUVar3 != null)) {
			UVar20 = UnityEngine_Transform.get_rotation(pUVar3);
			UVar20 = UnityEngine_Quaternion.Inverse(UVar20);
			fVar16 = UVar20.w;
			fVar14 = UVar20.z;
			fVar12 = UVar20.y;
			fVar10 = UVar20.x;
			pWVar4 = this.writer;
			if ((pWVar4 != null) && (pWVar4._Length_k__BackingField = 0, item != null)) {
				Wardraft_Network_Items_NetWriter.ItemId(pWVar4,item.itemId,hand);
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Byte(this.writer,left,hand);
					pWVar4 = this.writer;
					__this_00 = UnityEngine_Component.get_transform(item);
					if (__this_00 != null) {
						UVar18 = UnityEngine_Transform.get_position(__this_00);
						UVar19 = UnityEngine_Transform.get_position(pUVar3);
						point.x = UVar18.x - UVar19.x;
						point.y = UVar18.y - UVar19.y;
						point.z = UVar18.z - UVar19.z;
						UVar18 = UnityEngine_Quaternion.op_Multiply(UVar20,point);
						if (pWVar4 != null) {
							Wardraft_Network_Items_NetWriter.SmallVector(pWVar4,UVar18,method_00);
							pWVar4 = this.writer;
							pUVar3 = UnityEngine_Component.get_transform(item);
							if (pUVar3 != null) {
								UVar20 = UnityEngine_Transform.get_rotation(pUVar3);
								fVar17 = UVar20.w;
								fVar15 = UVar20.z;
								fVar13 = UVar20.y;
								fVar11 = UVar20.x;
								if (pWVar4 != null) {
									UVar20.w = ((fVar16 * fVar17 - fVar10 * fVar11) - fVar12 * fVar13) - fVar14 * fVar15;
									UVar20.z = (fVar10 * fVar13 + fVar16 * fVar15 + fVar14 * fVar17) - fVar12 * fVar11;
									UVar20.y = (fVar14 * fVar11 + fVar16 * fVar13 + fVar12 * fVar17) - fVar10 * fVar15;
									UVar20.x = (fVar12 * fVar15 + fVar16 * fVar11 + fVar10 * fVar17) - fVar14 * fVar13;
									Wardraft_Network_Items_NetWriter.Rotation(pWVar4,UVar20,method_01);
									if (this.writer != null) {
										pSVar5 = Wardraft_Network_Items_NetWriter.ToArray(this.writer,method_02);
										method_03 = 0x9b;
										Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,method_03);
										pWVar9 = this._Transport_k__BackingField;
										if (pWVar9 != null) {
											pWVar6 = pWVar9.klass;
											uVar1._0_1_ = (pWVar6._2).rank;
											uVar1._1_1_ = (pWVar6._2).minimumAlignment;
											uVar7 = (ulong)uVar1;
											if (uVar7 != 0) {
												piVar8 = &((pWVar6._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
														pVVar2 = pWVar6.vtable + (*piVar8 + 7);
														goto LAB_02793510;
													}
													uVar7 = uVar7 - 1;
													piVar8 = piVar8 + 4;
												} while (uVar7 != 0);
											}
											pVVar2 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Network_Items_IItemTransport_TypeInfo,7);
		LAB_02793510:
											(*pVVar2.methodPtr) (pWVar9,0x9b,pSVar5,1,0,pVVar2.method,in_x6,in_x7,unaff_x30);
											this._MessagesSent_k__BackingField = this._MessagesSent_k__BackingField + 1;
											if (pSVar5 != null) {
												this._BytesSent_k__BackingField = this._BytesSent_k__BackingField + (int)pSVar5.Length;
												return;
											}
										}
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

	private void SendStream(float interval)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		bool bVar5;
		Il2CppObject *__this_00;
		bool bVar6;
		int iVar7;
		int iVar8;
		VirtualInvokeData *pVVar9;
		System_Byte_array *pSVar10;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_03;
		MethodInfo *in_x2;
		MethodInfo *pMVar11;
		MethodInfo *in_x5;
		Wardraft_Network_Items_IItemTransport_c *pWVar12;
		Wardraft_Interaction_Grabbable_o *pWVar13;
		UnityEngine_Vector3_StaticFields *pUVar14;
		ulong uVar15;
		int *piVar16;
		Wardraft_Network_Items_NetWriter_o *pWVar17;
		Wardraft_Network_Items_IItemTransport_o *pWVar18;
		Wardraft_Network_Items_NetworkedGun_o *x;
		UnityEngine_Rigidbody_o *__this_02;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o v;
		UnityEngine_Vector3_o v_00;
		UnityEngine_Quaternion_o UVar23;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		pWVar17 = this.writer;
		if (pWVar17 != null) {
			pWVar17._Length_k__BackingField = 0;
			if (this.restWriter != null) {
				this.restWriter._Length_k__BackingField = 0;
				pWVar18 = this._Transport_k__BackingField;
				if (pWVar18 != null) {
					pWVar12 = pWVar18.klass;
					uVar1._0_1_ = (pWVar12._2).rank;
					uVar1._1_1_ = (pWVar12._2).minimumAlignment;
					uVar15 = (ulong)uVar1;
					if (uVar15 != 0) {
						piVar16 = &((pWVar12._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
								pVVar9 = pWVar12.vtable + (*piVar16 + 5);
								goto LAB_02791e90;
							}
							uVar15 = uVar15 - 1;
							piVar16 = piVar16 + 4;
						} while (uVar15 != 0);
					}
					in_x2 = 0x5;
					pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pWVar18);
		LAB_02791e90:
					iVar7 = (*pVVar9.methodPtr)(pWVar18,pVVar9.method);
					Wardraft_Network_Items_NetWriter.Int(pWVar17,iVar7,in_x2);
					pWVar18 = this._Transport_k__BackingField;
					if (pWVar18 != null) {
						pWVar12 = pWVar18.klass;
						pWVar17 = this.restWriter;
						uVar2._0_1_ = (pWVar12._2).rank;
						uVar2._1_1_ = (pWVar12._2).minimumAlignment;
						uVar15 = (ulong)uVar2;
						if (uVar15 != 0) {
							piVar16 = &((pWVar12._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar9 = pWVar12.vtable + (*piVar16 + 5);
									goto LAB_02791f04;
								}
								uVar15 = uVar15 - 1;
								piVar16 = piVar16 + 4;
							} while (uVar15 != 0);
						}
						in_x2 = 0x5;
						pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pWVar18);
		LAB_02791f04:
						iVar7 = (*pVVar9.methodPtr)(pWVar18,pVVar9.method);
						if (pWVar17 != null) {
							Wardraft_Network_Items_NetWriter.Int(pWVar17,iVar7,in_x2);
							if ((this.writer != null) && (this.list != null)) {
								iVar7 = this.writer._Length_k__BackingField;
								System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,this.list,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
								bVar5 = false;
								SStack_c0._current = SStack_d8._current;
								SStack_c0._index = SStack_d8._index;
								SStack_c0._version = SStack_d8._version;
								SStack_c0._list = SStack_d8._list;
		LAB_02791fb0:
								bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
								__this_00 = SStack_c0._current;
								if (bVar6) {
									if (*(bool *)((long)SStack_c0._current + 0x9c) != false) {
										pWVar17 = this.writer;
										pMVar11 = method_00;
										if (0x154 < pWVar17._Length_k__BackingField) {
											pSVar10 = Wardraft_Network_Items_NetWriter.ToArray(pWVar17,method_00);
											Wardraft_Network_Items_ItemNetwork.Send(this,0x97,pSVar10,false,0,in_x5);
											pWVar17 = this.writer;
											pWVar17._Length_k__BackingField = 0;
											pWVar18 = this._Transport_k__BackingField;
											pWVar12 = pWVar18.klass;
											uVar3._0_1_ = (pWVar12._2).rank;
											uVar3._1_1_ = (pWVar12._2).minimumAlignment;
											uVar15 = (ulong)uVar3;
											if (uVar15 != 0) {
												piVar16 = &((pWVar12._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
														pVVar9 = pWVar12.vtable + (*piVar16 + 5);
														goto LAB_02792068;
													}
													uVar15 = uVar15 - 1;
													piVar16 = piVar16 + 4;
												} while (uVar15 != 0);
											}
											pSVar10 = 0x5;
											pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pWVar18);
		LAB_02792068:
											iVar8 = (*pVVar9.methodPtr)(pWVar18,pVVar9.method);
											Wardraft_Network_Items_NetWriter.Int(pWVar17,iVar8,pSVar10);
											pMVar11 = extraout_x1;
										}
										pWVar17 = this.restWriter;
										if (0x154 < pWVar17._Length_k__BackingField) {
											pSVar10 = Wardraft_Network_Items_NetWriter.ToArray(pWVar17,pMVar11);
											Wardraft_Network_Items_ItemNetwork.Send(this,0x98,pSVar10,true,0,in_x5);
											pWVar17 = this.restWriter;
											pWVar17._Length_k__BackingField = 0;
											pWVar18 = this._Transport_k__BackingField;
											pWVar12 = pWVar18.klass;
											uVar4._0_1_ = (pWVar12._2).rank;
											uVar4._1_1_ = (pWVar12._2).minimumAlignment;
											uVar15 = (ulong)uVar4;
											if (uVar15 != 0) {
												piVar16 = &((pWVar12._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
														pVVar9 = pWVar12.vtable + (*piVar16 + 5);
														goto LAB_02792114;
													}
													uVar15 = uVar15 - 1;
													piVar16 = piVar16 + 4;
												} while (uVar15 != 0);
											}
											pSVar10 = 0x5;
											pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pWVar18);
		LAB_02792114:
											iVar8 = (*pVVar9.methodPtr)(pWVar18,pVVar9.method);
											Wardraft_Network_Items_NetWriter.Int(pWVar17,iVar8,pSVar10);
											bVar5 = false;
										}
										x = *(Wardraft_Network_Items_NetworkedGun_o **)((long)__this_00 + 0x30);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pMVar11 = 0x0;
										bVar6 = UnityEngine_Object.op_Inequality(x,null);
										if (bVar6) {
											pMVar11 = 0x0;
											Wardraft_Network_Items_NetworkedGun.WriteSlideStream(*(Wardraft_Network_Items_NetworkedGun_o **)((long)__this_00 + 0x30), this.writer);
										}
										bVar6 = Wardraft_Interaction_Grabbable.get_IsHeld(*(Wardraft_Interaction_Grabbable_o **)((long)__this_00 + 0x28));
										if (!bVar6) {
											pWVar13 = *(Wardraft_Interaction_Grabbable_o **)((long)__this_00 + 0x28);
											if (pWVar13._IsAttached_k__BackingField == false) {
												__this_02 = pWVar13.body;
												__this_01 = UnityEngine_Component.get_transform(__this_00);
												if (*(bool *)((long)__this_00 + 0x72) != false) {
													UVar22 = UnityEngine_Transform.get_position(__this_01);
													fVar21 = (((long)__this_00 + 0x78)).x;
													fVar19 = (((long)__this_00 + 0x78)).y;
													fVar20 = (((long)__this_00 + 0x78)).z;
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													fVar21 = UVar22.x - fVar21;
													fVar19 = UVar22.y - fVar19;
													fVar20 = UVar22.z - fVar20;
													if (SQRT(fVar20 * fVar20 + fVar21 * fVar21 + fVar19 * fVar19) <= 0.003) {
														UVar23 = UnityEngine_Transform.get_rotation(__this_01);
														fVar19 = (float)NEON_fminnm(ABS(UVar23.w * ( ((long)__this_00 + 0x84)).w + UVar23.z * ( ((long)__this_00 + 0x84)).z + UVar23.x * ( ((long)__this_00 + 0x84)).x + UVar23.y * ( ((long)__this_00 + 0x84)).y),0x3f800000);
														if ((0.999999 < fVar19) || (fVar19 = (float)func_0x05699b20(), (fVar19 + fVar19) * 57.29578 <= 1.0)) goto LAB_02791fb0;
													}
													Wardraft_Network_Items_NetworkedGrabbable.StartStreaming(__this_00);
												}
												bVar6 = UnityEngine_Rigidbody.get_isKinematic(__this_02);
												if ((bVar6) || (bVar6 = UnityEngine_Rigidbody.IsSleeping(__this_02), bVar6)) {
		LAB_02792268:
													fVar19 = *(float *)((long)__this_00 + 0x74) + interval;
													*(float *)((long)__this_00 + 0x74) = fVar19;
													if (0.3 <= fVar19) {
														Wardraft_Network_Items_NetWriter.ItemId(this.restWriter,*(int *)((long)__this_00 + 0x20),pMVar11);
														pWVar17 = this.restWriter;
														UVar22 = UnityEngine_Transform.get_position(__this_01);
														v.z = UVar22.z - (this._WorldOrigin_k__BackingField).z;
														v.y = UVar22.y - (this._WorldOrigin_k__BackingField).y;
														v.x = UVar22.x - (this._WorldOrigin_k__BackingField).x;
														Wardraft_Network_Items_NetWriter.Vector3(pWVar17,v,method_01);
														pWVar17 = this.restWriter;
														UVar23 = UnityEngine_Transform.get_rotation(__this_01);
														Wardraft_Network_Items_NetWriter.Rotation(pWVar17,UVar23,method_02);
														*(bool *)((long)__this_00 + 0x72) = true;
														UVar22 = UnityEngine_Transform.get_position(__this_01);
														(((long)__this_00 + 0x78)).x = UVar22.x;
														(((long)__this_00 + 0x78)).y = UVar22.y;
														(((long)__this_00 + 0x78)).z = UVar22.z;
														UVar23 = UnityEngine_Transform.get_rotation(__this_01);
														(((long)__this_00 + 0x84)).x = UVar23.x;
														(((long)__this_00 + 0x84)).y = UVar23.y;
														(((long)__this_00 + 0x84)).z = UVar23.z;
														(((long)__this_00 + 0x84)).w = UVar23.w;
														bVar5 = true;
														goto LAB_02791fb0;
													}
												}
												else {
													UVar22 = UnityEngine_Rigidbody.get_velocity(__this_02);
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													if (SQRT(UVar22.z * UVar22.z + UVar22.x * UVar22.x + UVar22.y * UVar22.y) < 0.03) {
														UVar22 = UnityEngine_Rigidbody.get_angularVelocity(__this_02);
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														if (SQRT(UVar22.z * UVar22.z + UVar22.x * UVar22.x + UVar22.y * UVar22.y) < 0.15) goto LAB_02792268;
													}
													*(float *)((long)__this_00 + 0x74) = 0.0;
												}
												Wardraft_Network_Items_NetWriter.Byte(this.writer,1,pMVar11);
												Wardraft_Network_Items_NetWriter.ItemId(this.writer,*(int *)((long)__this_00 + 0x20),pMVar11);
												pWVar17 = this.writer;
												UVar22 = UnityEngine_Transform.get_position(__this_01);
												v_00.z = UVar22.z - (this._WorldOrigin_k__BackingField).z;
												v_00.y = UVar22.y - (this._WorldOrigin_k__BackingField).y;
												v_00.x = UVar22.x - (this._WorldOrigin_k__BackingField).x;
												Wardraft_Network_Items_NetWriter.Vector3(pWVar17,v_00,method_03);
												pWVar17 = this.writer;
												UVar23 = UnityEngine_Transform.get_rotation(__this_01);
												Wardraft_Network_Items_NetWriter.Rotation(pWVar17,UVar23,method_04);
												pWVar17 = this.writer;
												bVar6 = UnityEngine_Rigidbody.get_isKinematic(__this_02);
												if (bVar6) {
													pMVar11 = extraout_x1_00;
													pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar19 = (pUVar14.zeroVector).x;
													fVar20 = (pUVar14.zeroVector).y;
													fVar21 = (pUVar14.zeroVector).z;
												}
												else {
													UVar22 = UnityEngine_Rigidbody.get_velocity(__this_02);
													fVar21 = UVar22.z;
													fVar20 = UVar22.y;
													fVar19 = UVar22.x;
													pMVar11 = extraout_x1_02;
												}
												UVar22.y = fVar20;
												UVar22.x = fVar19;
												UVar22.z = fVar21;
												Wardraft_Network_Items_NetWriter.Velocity(pWVar17,UVar22,pMVar11);
											}
										}
									}
									goto LAB_02791fb0;
								}
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
								pWVar17 = this.writer;
								if (pWVar17 != null) {
									pMVar11 = method_05;
									if (iVar7 < pWVar17._Length_k__BackingField) {
										pSVar10 = Wardraft_Network_Items_NetWriter.ToArray(pWVar17,method_05);
										Wardraft_Network_Items_ItemNetwork.Send(this,0x97,pSVar10,false,0,in_x5);
										pMVar11 = extraout_x1_03;
									}
									if (bVar5) {
										if (this.restWriter == null) goto LAB_027925d0;
										pSVar10 = Wardraft_Network_Items_NetWriter.ToArray(this.restWriter,pMVar11);
										Wardraft_Network_Items_ItemNetwork.Send(this,0x98,pSVar10,true,0,in_x5);
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_027925d0:
		ThrowNullReferenceException();
	}

	public void OnMessage(ItemMessage kind, int sender, byte[] payload)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Byte_array *method_03;
		Wardraft_Network_Items_NetworkedGun_o *pWVar3;
		Wardraft_Network_Items_NetReader_o WStack_40;

		method_02 = (ulong)(uint)sender;
		method_00 = (ulong)kind;
		method_03 = payload;
		WStack_40.data = 0x0;
		WStack_40.position = 0;
		WStack_40.failed = false;
		WStack_40._13_3_ = 0;
		if (this._Active_k__BackingField == false) {
			return;
		}
		iVar2 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
		if (iVar2 == sender) {
			return;
		}
		Wardraft_Network_Items_NetReader.ctor(&WStack_40,payload,method_02);
		switch(kind) {
		case 0x96:
			Wardraft_Network_Items_ItemNetwork.ReadImpacts(this,&WStack_40,(int)method_02,method_03);
			break;
		case 0x97:
			bVar1 = false;
			goto code_r0x02796620;
		case 0x98:
			bVar1 = true;
		code_r0x02796620:
			Wardraft_Network_Items_ItemNetwork.ReadStream(this,&WStack_40,sender,bVar1,method);
			break;
		case 0x99:
		case 0x9a:
			iVar2 = Wardraft_Network_Items_NetReader.ItemId(&WStack_40,method_01);
			x = Wardraft_Network_Items_ItemNetwork.Find(this,iVar2,method_02);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (x == null) {
		code_r0x027966b0:
					ThrowNullReferenceException();
				}
				pWVar3 = x._Gun_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
				if (bVar1) {
					pWVar3 = x._Gun_k__BackingField;
					if (pWVar3 == null) goto code_r0x027966b0;
					if (kind == 0x99) {
						Wardraft_Network_Items_NetworkedGun.OnRemoteShots(pWVar3,&WStack_40,sender);
					}
					else {
						Wardraft_Network_Items_NetworkedGun.OnRemoteState(pWVar3,&WStack_40,sender);
					}
				}
			}
			break;
		case 0x9b:
			Wardraft_Network_Items_ItemNetwork.ReadHold(this,&WStack_40,sender,method_03);
			break;
		case 0x9c:
			Wardraft_Network_Items_ItemNetwork.SendSpawnRecords(this,sender,method_02);
			Wardraft_Network_Items_ItemNetwork.SendSnapshot(this,sender,method_02);
			break;
		case 0x9d:
			Wardraft_Network_Items_ItemNetwork.ReadSnapshot(this,&WStack_40,sender,method_03);
			break;
		case 0x9e:
			Wardraft_Network_Items_ItemNetwork.ReadSpawns(this,&WStack_40,sender,method_03);
			break;
		case 0x9f:
			Wardraft_Network_Items_ItemNetwork.ReadDespawn(this,&WStack_40,sender,method_03);
			break;
		case 0xa0:
			Wardraft_Network_Items_ItemNetwork.ReadExpire(this,&WStack_40,method_02);
		}
		return;
	}

	private bool AcceptLoosePose(NetworkedGrabbable item, int sender)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Interaction_Grabbable_o *pWVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetworkedMagazine_o *x_00;

		method_00 = (ulong)(uint)sender;
		if ((item != null) && (pWVar3 = item._Grabbable_k__BackingField, pWVar3 != null))
		{
			if ((pWVar3._IsAttached_k__BackingField != false) && (bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar3), !bVar1)) {
				x_00 = item._Mag_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar1) {
					x = Wardraft_Network_Items_NetworkedGrabbable.SeatedInGun(item);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					method_00 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if ((bVar1) && (iVar2 = Wardraft_Network_Items_ItemNetwork.Authority(this,item,method_00), iVar2 == sender)) {
						Wardraft_Network_Items_NetworkedGrabbable.BufferWhileSeated(item);
						return true;
					}
				}
			}
			if (item._Grabbable_k__BackingField != null) {
				bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
				if (!bVar1) {
					pWVar3 = item._Grabbable_k__BackingField;
					if (pWVar3 == null) goto LAB_02798474;
					if ((pWVar3._IsAttached_k__BackingField == false) && ((pWVar3._IsStowed_k__BackingField == false || (iVar2 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(item), iVar2 == sender)))) {
						iVar2 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,item,method_00);
						if (iVar2 == sender) {
							item.releasedEarly = true;
							item.lastActor = sender;
							Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,item,method_00);
						}
						else if (iVar2 != 0) {
							return false;
						}
						iVar2 = Wardraft_Network_Items_ItemNetwork.Authority(this,item,method_00);
						return iVar2 == sender;
					}
				}
				return false;
			}
		}
		LAB_02798474:
		ThrowNullReferenceException();
	}

	private void ReadStream(ref NetReader r, int sender, bool rest)
	{
		bool bVar1;
		byte bVar2;
		int time;
		int iVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Wardraft_Network_Items_NetReader_o *extraout_x1;
		Wardraft_Network_Items_NetReader_o *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *method_07;
		MethodInfo *pMVar4;
		MethodInfo *method_08;
		MethodInfo *method_09;
		System_Byte_array *pSVar5;
		Wardraft_Network_Items_NetworkedGun_o *x;
		float fVar6;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		float fVar16;
		float fStack_58;
		float fStack_54;
		float fVar7;

		method_09 = (ulong)rest;
		pMVar4 = (ulong)(uint)sender;
		method_00 = r;
		method_08 = pMVar4;
		time = Wardraft_Network_Items_NetReader.Int(r,method_00);
		pSVar5 = r.data;
		method_07 = extraout_x1_00;
		while (pSVar5 != null) {
			if (((int)pSVar5.Length <= r.position) || (r.failed != false)) {
				return;
			}
			if (rest) {
				iVar3 = Wardraft_Network_Items_NetReader.ItemId(r,method_07);
				item = Wardraft_Network_Items_ItemNetwork.Find(this,iVar3,method_08);
				UVar14 = Wardraft_Network_Items_NetReader.Vector3(r,method_01);
				fVar12 = (this._WorldOrigin_k__BackingField).x;
				fVar10 = (this._WorldOrigin_k__BackingField).y;
				fVar11 = (this._WorldOrigin_k__BackingField).z;
				UVar13 = Wardraft_Network_Items_NetReader.Rotation(r,method_02);
				fVar9 = UVar13.w;
				fVar8 = UVar13.z;
				fStack_58 = UVar13.y;
				fStack_54 = UVar13.x;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_08 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(item,null);
				method_07 = extraout_x1_01;
				if ((bVar1) && (method_08 = pMVar4, bVar1 = Wardraft_Network_Items_ItemNetwork.AcceptLoosePose(this,item,sender,method_09), method_07 = extraout_x1_02, bVar1)) {
					if (item == null) break;
					fVar12 = UVar14.x + fVar12;
					fVar10 = UVar14.y + fVar10;
					fVar11 = UVar14.z + fVar11;
					method_08 = 0x1;
					fVar16 = 0.0;
					fVar6 = 0.0;
					fVar7 = 0.0;
		LAB_027968dc:
					method_09 = 0x0;
					UVar14.y = fVar7;
					UVar14.x = fVar6;
					UVar14.z = fVar16;
					UVar13.y = fStack_58;
					UVar13.x = fStack_54;
					UVar13.w = fVar9;
					UVar13.z = fVar8;
					UVar15.y = fVar10;
					UVar15.x = fVar12;
					UVar15.z = fVar11;
					Wardraft_Network_Items_NetworkedGrabbable.AddSnapshot(item,time,UVar15,UVar13,SUB81(method_08,0),UVar14);
					method_07 = extraout_x1_05;
				}
			}
			else {
				bVar2 = Wardraft_Network_Items_NetReader.Byte(r,method_07);
				iVar3 = Wardraft_Network_Items_NetReader.ItemId(r,method_03);
				item = Wardraft_Network_Items_ItemNetwork.Find(this,iVar3,method_08);
				if (bVar2 == 2) {
					bVar2 = Wardraft_Network_Items_NetReader.Byte(r,method_04);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					method_08 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(item,null);
					method_07 = extraout_x1_06;
					if (bVar1) {
						if (item == null) break;
						x = item._Gun_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_08 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						method_07 = extraout_x1_07;
						if ((bVar1) && (bVar1 = Wardraft_Network_Items_ItemNetwork.IsMine(this,item,method_08), method_07 = extraout_x1_08, !bVar1)) {
							if (item._Gun_k__BackingField == null) break;
							Wardraft_Network_Items_NetworkedGun.OnRemoteSlide(item._Gun_k__BackingField,(float)bVar2 / 255.0);
							method_07 = extraout_x1_09;
						}
					}
				}
				else {
					if (bVar2 != 1) {
						return;
					}
					UVar14 = Wardraft_Network_Items_NetReader.Vector3(r,method_04);
					fVar12 = (this._WorldOrigin_k__BackingField).x;
					fVar10 = (this._WorldOrigin_k__BackingField).y;
					fVar11 = (this._WorldOrigin_k__BackingField).z;
					UVar13 = Wardraft_Network_Items_NetReader.Rotation(r,method_05);
					fVar9 = UVar13.w;
					fVar8 = UVar13.z;
					fStack_58 = UVar13.y;
					fStack_54 = UVar13.x;
					UVar15 = Wardraft_Network_Items_NetReader.Velocity(r,method_06);
					fVar16 = UVar15.z;
					fVar7 = UVar15.y;
					fVar6 = UVar15.x;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_08 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(item,null);
					method_07 = extraout_x1_03;
					if ((bVar1) && (method_08 = pMVar4, bVar1 = Wardraft_Network_Items_ItemNetwork.AcceptLoosePose(this,item,sender,method_09), method_07 = extraout_x1_04, bVar1)) {
						if (item != null) {
							fVar10 = UVar14.y + fVar10;
							fVar12 = UVar14.x + fVar12;
							fVar11 = UVar14.z + fVar11;
							method_08 = 0x0;
							goto LAB_027968dc;
						}
						break;
					}
				}
			}
			pSVar5 = r.data;
		}
		ThrowNullReferenceException();
	}

	private void ReadHold(ref NetReader r, int sender)
	{
		uint uVar1;
		byte bVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *__this_00;
		Wardraft_Interaction_Grabbable_o *__this_01;
		Il2CppObject *pIVar5;
		Wardraft_Network_Items_NetReader_o *extraout_x1;
		Wardraft_Network_Items_NetReader_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		ulong uVar6;
		Wardraft_Interaction_HandGrabber_o *x;
		UnityEngine_Object_o *x_00;
		System_Collections_Generic_Dictionary_int__ItemNetwork_PendingHold__o *__this_02;
		UnityEngine_Rigidbody_o *pUVar7;
		UnityEngine_Collider_array *pUVar8;
		ulong uVar9;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		float fStack_98;
		int iStack_94;
		bool bStack_90;
		undefined2 uStack_8f;
		undefined1 uStack_8d;
		float fStack_8c;
		float fStack_88;
		float fStack_84;

		method_05 = (ulong)(uint)sender;
		method_00 = r;
		iVar4 = Wardraft_Network_Items_NetReader.ItemId(r,method_00);
		__this_00 = Wardraft_Network_Items_ItemNetwork.Find(this,iVar4,method_05);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(r,method_01);
		position = Wardraft_Network_Items_NetReader.SmallVector(r,method_02);
		rotation = Wardraft_Network_Items_NetReader.Rotation(r,method_03);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (!bVar3) {
			if (0x7fff < iVar4) {
				__this_02 = this.pendingHolds;
				fStack_98 = UnityEngine_Time.get_time();
				if (__this_02 == null)
				{
					ThrowNullReferenceException();
				}
				uStack_8f = 0;
				uStack_8d = 0;
				iStack_94 = sender;
				bStack_90 = bVar2 != 0;
				fStack_8c = position.x;
				fStack_88 = position.y;
				fStack_84 = position.z;
				System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.set_Item(__this_02,iVar4,&fStack_98,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_set_Item__);
			}
			return;
		}
		if (__this_00 == null) {
		LAB_02796b80:
			ThrowNullReferenceException();
		}
		Wardraft_Network_Items_NetworkedGrabbable.SetHoldPose(__this_00,sender,bVar2 != 0,position,rotation);
		if (__this_00._Grabbable_k__BackingField == null) goto LAB_02796b80;
		bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00._Grabbable_k__BackingField);
		if (bVar3) {
			return;
		}
		__this_01 = __this_00._Grabbable_k__BackingField;
		if (__this_01 == null) goto LAB_02796b80;
		if (__this_01.holdStill == false) {
			return;
		}
		if (__this_01.holdStill == false) {
			return;
		}
		__this_01.holdStill = false;
		x = __this_01._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar3) {
			return;
		}
		if (__this_01._IsAttached_k__BackingField != false) {
			return;
		}
		if (__this_01._HeldElsewhere_k__BackingField != false) {
			return;
		}
		if ((__this_01._SimulatePhysics_k__BackingField == false) || (__this_01.holdStill != false)) {
			if (__this_01.body == null) goto LAB_02865a84;
			bVar3 = UnityEngine_Rigidbody.get_isKinematic(__this_01.body);
			if (!bVar3) {
				pUVar7 = __this_01.body;
				if (pUVar7 == null) goto LAB_02865a84;
				UnityEngine_Rigidbody.set_velocity(pUVar7,UnityEngine_Vector3.zeroVector);
				pUVar7 = __this_01.body;
				if (pUVar7 == null) goto LAB_02865a84;
				UnityEngine_Rigidbody.set_angularVelocity(pUVar7,UnityEngine_Vector3.zeroVector);
			}
			if (__this_01.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_interpolation(__this_01.body,0);
			Wardraft_Interaction_Grabbable.MakeKinematic(__this_01,method_04);
		}
		else {
			if (__this_01.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_isKinematic(__this_01.body,false);
			if (__this_01.body == null) goto LAB_02865a84;
			UnityEngine_Rigidbody.set_interpolation(__this_01.body,__this_01.originalInterpolation);
			pUVar7 = __this_01.body;
			pIVar5 = UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<IOwnLanding>__);
			if (pUVar7 == null) goto LAB_02865a84;
			iVar4 = 2;
			if (pIVar5 == null) {
				iVar4 = 3;
			}
			UnityEngine_Rigidbody.set_collisionDetectionMode(pUVar7,iVar4);
		}
		pUVar8 = __this_01.colliders;
		__this_01.collidersOn = true;
		if (pUVar8 != null) {
			if (0 < (int)pUVar8.Length) {
				uVar9 = 0;
				uVar6 = pUVar8.Length & 0xffffffff;
				do {
					x_00 = pUVar8[uVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar3) {
						if (x_00 == null) goto LAB_02865a84;
						UnityEngine_Collider.set_enabled(x_00,true);
					}
					uVar1 = (uint)pUVar8.Length;
					uVar6 = (ulong)uVar1;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar1);
			}
			return;
		}
		LAB_02865a84:
		ThrowNullReferenceException();
	}

	private void SendSnapshot(int target)
	{
		Il2CppObject *__this_00;
		bool bVar1;
		int iVar2;
		int iVar3;
		System_Byte_array *pSVar4;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Weapons_Magazine_o *pWVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *in_x5;
		Wardraft_Network_Items_NetWriter_o *pWVar7;
		byte bVar8;
		Wardraft_Network_Items_NetworkedGun_o *pWVar9;
		Wardraft_Network_Items_NetworkedMagazine_o *pWVar10;
		byte bVar11;
		int iVar12;
		byte bVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o v;
		UnityEngine_Quaternion_o q;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		if (this.writer != null) {
			this.writer._Length_k__BackingField = 0;
			if (this.list != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.list,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				iVar12 = 0;
				SStack_80._index = SStack_98._index;
				SStack_80._version = SStack_98._version;
				SStack_80._list = SStack_98._list;
				SStack_80._current = SStack_98._current;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), __this_00 = SStack_80._current, bVar1) {
					iVar2 = Wardraft_Network_Items_ItemNetwork.Authority(this,SStack_80._current, method);
					iVar3 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
					if (iVar2 == iVar3) {
						pWVar7 = this.writer;
						if (0x154 < pWVar7._Length_k__BackingField) {
							pSVar4 = Wardraft_Network_Items_NetWriter.ToArray(pWVar7,method_01);
							Wardraft_Network_Items_ItemNetwork.Send(this,0x9d,pSVar4,true,target,in_x5);
							this.writer._Length_k__BackingField = 0;
						}
						bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(*(Wardraft_Interaction_Grabbable_o **)((long)__this_00 + 0x28));
						if (bVar1) {
							bVar11 = 0;
						}
						else {
							bVar11 = (*(Wardraft_Interaction_Grabbable_o **)((long)__this_00 + 0x28)). _IsAttached_k__BackingField ^ 1;
						}
						pWVar9 = *(Wardraft_Network_Items_NetworkedGun_o **)((long)__this_00 + 0x30);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
						pWVar10 = *(Wardraft_Network_Items_NetworkedMagazine_o **)((long)__this_00 + 0x38);
						bVar8 = 2;
						if (!bVar1) {
							bVar8 = 0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						method_05 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
						bVar13 = 4;
						if (!bVar1) {
							bVar13 = 0;
						}
						Wardraft_Network_Items_NetWriter.ItemId(this.writer,*(int *)((long)__this_00 + 0x20),method_05);
						Wardraft_Network_Items_NetWriter.Byte(this.writer,bVar13 | bVar8 | bVar11 != 0,method_05);
						if (bVar11 != 0) {
							pWVar7 = this.writer;
							pUVar5 = UnityEngine_Component.get_transform(__this_00);
							UVar14 = UnityEngine_Transform.get_position(pUVar5);
							v.z = UVar14.z - (this._WorldOrigin_k__BackingField).z;
							v.y = UVar14.y - (this._WorldOrigin_k__BackingField).y;
							v.x = UVar14.x - (this._WorldOrigin_k__BackingField).x;
							Wardraft_Network_Items_NetWriter.Vector3(pWVar7,v,method_02);
							pWVar7 = this.writer;
							pUVar5 = UnityEngine_Component.get_transform(__this_00);
							q = UnityEngine_Transform.get_rotation(pUVar5);
							Wardraft_Network_Items_NetWriter.Rotation(pWVar7,q,method_03);
						}
						pWVar9 = *(Wardraft_Network_Items_NetworkedGun_o **)((long)__this_00 + 0x30);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
						if (bVar1) {
							Wardraft_Network_Items_NetworkedGun.WriteState(*(Wardraft_Network_Items_NetworkedGun_o **)((long)__this_00 + 0x30), this.writer);
						}
						pWVar10 = *(Wardraft_Network_Items_NetworkedMagazine_o **)((long)__this_00 + 0x38);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
						if (bVar1) {
							pWVar7 = this.writer;
							pWVar6 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(*(Wardraft_Network_Items_NetworkedMagazine_o **) ((long)__this_00 + 0x38));
							iVar2 = pWVar6._Rounds_k__BackingField;
							if (0xfe < iVar2) {
								iVar2 = 0xff;
							}
							Wardraft_Network_Items_NetWriter.Byte(pWVar7,(byte)iVar2 & ((byte)(iVar2 >> 0x1f) ^ 0xff),method);
						}
						iVar12 = iVar12 + 1;
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
				if (0 < iVar12) {
					pWVar7 = this.writer;
					if (pWVar7 == null) goto LAB_027975b0;
					if (0 < pWVar7._Length_k__BackingField) {
						pSVar4 = Wardraft_Network_Items_NetWriter.ToArray(pWVar7,method_04);
						Wardraft_Network_Items_ItemNetwork.Send(this,0x9d,pSVar4,true,target,in_x5);
					}
				}
				return;
			}
		}
		LAB_027975b0:
		ThrowNullReferenceException();
	}

	private void ReadSnapshot(ref NetReader r, int sender)
	{
		byte flags;
		byte bVar1;
		bool bVar2;
		int id;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Wardraft_Network_Items_NetReader_o *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetReader_o *extraout_x1_00;
		Wardraft_Network_Items_NetReader_o *extraout_x1_01;
		Wardraft_Network_Items_NetReader_o *extraout_x1_02;
		MethodInfo *method_01;
		Wardraft_Network_Items_NetReader_o *extraout_x1_03;
		Wardraft_Network_Items_NetReader_o *extraout_x1_04;
		Wardraft_Network_Items_NetReader_o *extraout_x1_05;
		Wardraft_Network_Items_NetReader_o *extraout_x1_06;
		Wardraft_Network_Items_NetReader_o *extraout_x1_07;
		Wardraft_Network_Items_NetReader_o *extraout_x1_08;
		Wardraft_Network_Items_NetReader_o *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x6;
		System_Byte_array *pSVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Quaternion_StaticFields *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o p;
		UnityEngine_Quaternion_o UVar14;
		UnityEngine_Quaternion_o q;
		Wardraft_Network_Items_GunNetState_o WStack_190;
		Wardraft_Network_Items_GunNetState_o WStack_150;
		Wardraft_Network_Items_GunNetState_o WStack_118;
		Wardraft_Network_Items_GunNetState_o WStack_e0;
		uint rounds;

		method_03 = (ulong)(uint)sender;
		method_02 = r;
		pSVar3 = r.data;
		do {
			if (((int)pSVar3.Length <= r.position) || (r.failed != false)) {
				return;
			}
			id = Wardraft_Network_Items_NetReader.ItemId(r,method_02);
			item = Wardraft_Network_Items_ItemNetwork.Find(this,id,method_03);
			flags = Wardraft_Network_Items_NetReader.Byte(r,method_00);
			method_02 = extraout_x1_00;
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar6 = (pUVar4.zeroVector).x;
			fVar7 = (pUVar4.zeroVector).y;
			fVar8 = (pUVar4.zeroVector).z;
			if (cRam0000000005e09066 == '\0') {
				func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo);
				cRam0000000005e09066 = '\x01';
				method_02 = extraout_x1_02;
				if ((flags & 1) != 0) goto LAB_02797808;
		LAB_027977e0:
				pUVar5 = UnityEngine_Quaternion_TypeInfo.static_fields;
				fVar9 = (pUVar5.identityQuaternion).x;
				fVar10 = (pUVar5.identityQuaternion).y;
				fVar11 = (pUVar5.identityQuaternion).z;
				fVar12 = (pUVar5.identityQuaternion).w;
			}
			else {
				if ((flags & 1) == 0) goto LAB_027977e0;
		LAB_02797808:
				UVar13 = Wardraft_Network_Items_NetReader.Vector3(r,method_02);
				fVar6 = UVar13.x + (this._WorldOrigin_k__BackingField).x;
				fVar7 = UVar13.y + (this._WorldOrigin_k__BackingField).y;
				fVar8 = UVar13.z + (this._WorldOrigin_k__BackingField).z;
				UVar14 = Wardraft_Network_Items_NetReader.Rotation(r,method_01);
				fVar12 = UVar14.w;
				fVar11 = UVar14.z;
				fVar10 = UVar14.y;
				fVar9 = UVar14.x;
				method_02 = extraout_x1_03;
			}
			WStack_e0.loadout = 0;
			WStack_e0._50_2_ = 0;
			WStack_e0.foregripPoint.z = 0.0;
			WStack_e0.spent = false;
			WStack_e0.hasTube = false;
			WStack_e0._30_2_ = 0;
			WStack_e0.foregripPoint.x = 0.0;
			WStack_e0.foregripPoint.y = 0.0;
			WStack_e0.hasRevolver = false;
			WStack_e0._41_1_ = 0;
			WStack_e0.revolver = 0;
			WStack_e0.reserve = 0;
			WStack_e0.tubeRounds = 0;
			WStack_e0.selector = 0;
			WStack_e0.magId = 0;
			WStack_e0.magRounds = 0;
			WStack_e0.chambered = false;
			WStack_e0.slideLocked = false;
			WStack_e0.slideHeld = false;
			WStack_e0.foregripHeld = false;
			WStack_e0.hasMag = false;
			WStack_e0._5_3_ = 0;
			if ((flags >> 1 & 1) != 0) {
				Wardraft_Network_Items_GunNetState.Read(&WStack_118,r);
				WStack_e0.magId = WStack_118.magId;
				WStack_e0.magRounds = WStack_118.magRounds;
				WStack_e0.chambered = WStack_118.chambered;
				WStack_e0.slideLocked = WStack_118.slideLocked;
				WStack_e0.slideHeld = WStack_118.slideHeld;
				WStack_e0.foregripHeld = WStack_118.foregripHeld;
				WStack_e0.hasMag = WStack_118.hasMag;
				WStack_e0._5_3_ = WStack_118._5_3_;
				WStack_e0.foregripPoint.z = WStack_118.foregripPoint.z;
				WStack_e0.spent = WStack_118.spent;
				WStack_e0.hasTube = WStack_118.hasTube;
				WStack_e0._30_2_ = WStack_118._30_2_;
				WStack_e0.foregripPoint.x = WStack_118.foregripPoint.x;
				WStack_e0.foregripPoint.y = WStack_118.foregripPoint.y;
				WStack_e0.hasRevolver = WStack_118.hasRevolver;
				WStack_e0._41_1_ = WStack_118._41_1_;
				WStack_e0.revolver = WStack_118.revolver;
				WStack_e0.reserve = WStack_118.reserve;
				WStack_e0.tubeRounds = WStack_118.tubeRounds;
				WStack_e0.selector = WStack_118.selector;
				WStack_e0.loadout = WStack_118.loadout;
				WStack_e0._50_2_ = WStack_118._50_2_;
				method_02 = extraout_x1_04;
			}
			if ((flags >> 2 & 1) == 0) {
				rounds = 0xffffffff;
			}
			else {
				bVar1 = Wardraft_Network_Items_NetReader.Byte(r,method_02);
				rounds = (uint)bVar1;
				method_02 = extraout_x1_05;
			}
			if (r.failed == false) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_03 = 0x0;
				bVar2 = UnityEngine_Object.op_Equality(item,null);
				if (bVar2) {
					method_02 = extraout_x1_06;
					if (0x7fff < id) {
						method_03 = (ulong)(uint)sender;
						WStack_150.magId = WStack_e0.magId;
						WStack_150.magRounds = WStack_e0.magRounds;
						WStack_150.chambered = WStack_e0.chambered;
						WStack_150.slideLocked = WStack_e0.slideLocked;
						WStack_150.slideHeld = WStack_e0.slideHeld;
						WStack_150.foregripHeld = WStack_e0.foregripHeld;
						WStack_150.hasMag = WStack_e0.hasMag;
						WStack_150._5_3_ = WStack_e0._5_3_;
						WStack_150.foregripPoint.z = WStack_e0.foregripPoint.z;
						WStack_150.spent = WStack_e0.spent;
						WStack_150.hasTube = WStack_e0.hasTube;
						WStack_150._30_2_ = WStack_e0._30_2_;
						WStack_150.foregripPoint.x = WStack_e0.foregripPoint.x;
						WStack_150.foregripPoint.y = WStack_e0.foregripPoint.y;
						WStack_150.hasRevolver = WStack_e0.hasRevolver;
						WStack_150._41_1_ = WStack_e0._41_1_;
						WStack_150.revolver = WStack_e0.revolver;
						WStack_150.reserve = WStack_e0.reserve;
						WStack_150.tubeRounds = WStack_e0.tubeRounds;
						WStack_150.selector = WStack_e0.selector;
						WStack_150.loadout = WStack_e0.loadout;
						WStack_150._50_2_ = WStack_e0._50_2_;
						p.y = fVar7;
						p.x = fVar6;
						p.z = fVar8;
						q.y = fVar10;
						q.x = fVar9;
						q.w = fVar12;
						q.z = fVar11;
						Wardraft_Network_Items_ItemNetwork.BufferSnapshot(this,id,sender,flags,p,q,&WStack_150,rounds,in_x6);
						method_02 = extraout_x1_07;
					}
				}
				else {
					method_03 = (ulong)(uint)sender;
					WStack_190.magId = WStack_e0.magId;
					WStack_190.magRounds = WStack_e0.magRounds;
					WStack_190.chambered = WStack_e0.chambered;
					WStack_190.slideLocked = WStack_e0.slideLocked;
					WStack_190.slideHeld = WStack_e0.slideHeld;
					WStack_190.foregripHeld = WStack_e0.foregripHeld;
					WStack_190.hasMag = WStack_e0.hasMag;
					WStack_190._5_3_ = WStack_e0._5_3_;
					WStack_190.foregripPoint.z = WStack_e0.foregripPoint.z;
					WStack_190.spent = WStack_e0.spent;
					WStack_190.hasTube = WStack_e0.hasTube;
					WStack_190._30_2_ = WStack_e0._30_2_;
					WStack_190.foregripPoint.x = WStack_e0.foregripPoint.x;
					WStack_190.foregripPoint.y = WStack_e0.foregripPoint.y;
					WStack_190.hasRevolver = WStack_e0.hasRevolver;
					WStack_190._41_1_ = WStack_e0._41_1_;
					WStack_190.revolver = WStack_e0.revolver;
					WStack_190.reserve = WStack_e0.reserve;
					WStack_190.tubeRounds = WStack_e0.tubeRounds;
					WStack_190.selector = WStack_e0.selector;
					WStack_190.loadout = WStack_e0.loadout;
					WStack_190._50_2_ = WStack_e0._50_2_;
					UVar13.y = fVar7;
					UVar13.x = fVar6;
					UVar13.z = fVar8;
					UVar14.y = fVar10;
					UVar14.x = fVar9;
					UVar14.w = fVar12;
					UVar14.z = fVar11;
					Wardraft_Network_Items_ItemNetwork.ApplySnapshotEntry(this,item,sender,flags,UVar13,UVar14,&WStack_190,rounds,in_x6);
					method_02 = extraout_x1_08;
				}
			}
			pSVar3 = r.data;
		} while( true );
	}

	private void ApplySnapshotEntry(NetworkedGrabbable item, int sender, byte flags, Vector3 p, Quaternion q, GunNetState gunState, int rounds)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_Magazine_o *__this_00;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetworkedMagazine_o *x;
		Wardraft_Network_Items_NetworkedGun_o *x_00;
		Wardraft_Network_Items_GunNetState_o WStack_100;
		Wardraft_Network_Items_GunNetState_o WStack_c0;

		method_00 = (ulong)(uint)sender;
		if ((item == null) || (item._Grabbable_k__BackingField == null)) goto LAB_027988a8;
		bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
		if (!bVar1) {
			if (((flags & 1) != 0) && (iVar2 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,item,method_00), iVar2 == 0)) {
				item.lastActor = sender;
				Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,item,method_00);
				bVar1 = Wardraft_Network_Items_ItemNetwork.IsMine(this,item,method_00);
				if (!bVar1) {
					Wardraft_Network_Items_NetworkedGrabbable.TeleportTo(item,p,q);
				}
			}
			x_00 = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (((flags >> 1 & 1) != 0) && (bVar1)) {
				WStack_c0._24_8_ = *(undefined8 *)&(gunState.foregripPoint).z;
				WStack_c0.foregripPoint.x = (gunState.foregripPoint).x;
				WStack_c0.foregripPoint.y = (gunState.foregripPoint).y;
				WStack_c0.hasRevolver = gunState.hasRevolver;
				WStack_c0._41_1_ = gunState.field_0x29;
				WStack_c0.revolver = gunState.revolver;
				WStack_c0.reserve = gunState.reserve;
				WStack_c0.tubeRounds = gunState.tubeRounds;
				WStack_c0.selector = gunState.selector;
				WStack_c0.loadout = gunState.loadout;
				WStack_c0._50_2_ = *(undefined2 *)&gunState.field_0x32;
				WStack_c0.magId = gunState.magId;
				WStack_c0.magRounds = gunState.magRounds;
				WStack_c0.chambered = gunState.chambered;
				WStack_c0.slideLocked = gunState.slideLocked;
				WStack_c0.slideHeld = gunState.slideHeld;
				WStack_c0.foregripHeld = gunState.foregripHeld;
				WStack_c0.hasMag = gunState.hasMag;
				WStack_c0._5_3_ = *(undefined3 *)&gunState.field_0x5;
				if (item._Gun_k__BackingField == null) goto LAB_027988a8;
				WStack_100._0_8_ = WStack_c0._0_8_;
				WStack_100._8_8_ = WStack_c0._8_8_;
				WStack_100.foregripPoint._0_8_ = WStack_c0.foregripPoint._0_8_;
				WStack_100._24_8_ = WStack_c0._24_8_;
				WStack_100._32_8_ = WStack_c0._32_8_;
				WStack_100._40_8_ = WStack_c0._40_8_;
				WStack_100._48_4_ = WStack_c0._48_4_;
				Wardraft_Network_Items_NetworkedGun.ApplyStateNow(item._Gun_k__BackingField,&WStack_100,sender);
			}
			x = item._Mag_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if ((-1 < rounds) && (bVar1)) {
				if (item._Grabbable_k__BackingField == null) {
		LAB_027988a8:
					ThrowNullReferenceException();
				}
				if (item._Grabbable_k__BackingField.holdStill == false) {
					if ((item._Mag_k__BackingField == null) || (__this_00 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(item._Mag_k__BackingField), __this_00 == null)) goto LAB_027988a8;
					Wardraft_Weapons_Magazine.SetRounds(__this_00,rounds);
				}
			}
		}
		return;
	}

	[CompilerGenerated]
	public int get_ImpactsSent()
	{
		return this._ImpactsSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ImpactsSent(int value)
	{
		this._ImpactsSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_ImpactsPlayedFromNetwork()
	{
		return this._ImpactsPlayedFromNetwork_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ImpactsPlayedFromNetwork(int value)
	{
		this._ImpactsPlayedFromNetwork_k__BackingField = value;
		return;
	}

	internal void LocalImpact(NetworkedGrabbable item, SurfaceType surface, Vector3 point, float intensity)
	{
		byte v;
		ushort uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Audio_ItemImpactAudio_o *x;
		Wardraft_Network_Items_NetWriter_o *pWVar4;
		VirtualInvokeData *pVVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		int iVar6;
		Wardraft_Network_Items_IItemTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Network_Items_IItemTransport_o *pWVar10;
		float fVar11;
		double dVar12;
		double dVar13;
		UnityEngine_Vector3_o v_00;
		double dStack_58;

		if (this._Active_k__BackingField == false) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(item,null);
		if (bVar2) {
			return;
		}
		if (item == null) goto LAB_02798be0;
		if (item._IsMineCached_k__BackingField == false) {
			return;
		}
		x = Wardraft_Audio_ItemImpactAudio.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (x == null) goto LAB_02798be0;
			iVar3 = x.maxNetworkImpactsPerSecond;
			if (iVar3 < 2) {
				iVar3 = 1;
			}
		}
		else {
			iVar3 = 0x14;
		}
		fVar11 = UnityEngine_Time.get_unscaledTime();
		if (1.0 <= fVar11 - this.impactBudgetTime) {
			iVar6 = 0;
			this.impactBudgetTime = fVar11;
		}
		else {
			iVar6 = this.impactBudgetUsed;
			if (iVar3 <= iVar6) {
				return;
			}
		}
		pWVar4 = this.impactWriter;
		this.impactBudgetUsed = iVar6 + 1;
		if (this.queuedImpacts == 0) {
			if (pWVar4 == null) goto LAB_02798be0;
			pWVar4._Length_k__BackingField = 0;
		}
		else if (pWVar4 == null) goto LAB_02798be0;
		Wardraft_Network_Items_NetWriter.ItemId(pWVar4,item.itemId,method_01);
		pWVar10 = this._Transport_k__BackingField;
		if (pWVar10 == null) goto LAB_02798be0;
		pWVar7 = pWVar10.klass;
		pWVar4 = this.impactWriter;
		uVar1._0_1_ = (pWVar7._2).rank;
		uVar1._1_1_ = (pWVar7._2).minimumAlignment;
		uVar8 = (ulong)uVar1;
		if (uVar8 != 0) {
			piVar9 = &((pWVar7._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
					pVVar5 = pWVar7.vtable + (*piVar9 + 5);
					goto LAB_02798a80;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		method_01 = 0x5;
		pVVar5 = (VirtualInvokeData *)func_0x025e35b8(pWVar10);
		LAB_02798a80:
		iVar3 = (*pVVar5.methodPtr)(pWVar10,pVVar5.method);
		if (pWVar4 == null) goto LAB_02798be0;
		Wardraft_Network_Items_NetWriter.Int(pWVar4,iVar3,method_01);
		if (this.impactWriter == null) goto LAB_02798be0;
		Wardraft_Network_Items_NetWriter.Byte(this.impactWriter,(byte)surface,method_01);
		pWVar4 = this.impactWriter;
		fVar11 = intensity * 255.0;
		if (intensity < 0.0) {
			fVar11 = 0.0;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar13 = (double)fVar11;
		dVar12 = (double)func_0x05699b50(dVar13,&dStack_58);
		if (0.0 <= fVar11) {
			if (dVar12 == 0.5) {
				dVar12 = 1.0;
				goto LAB_02798b4c;
			}
			dStack_58 = (double)(long)(dVar13 + 0.5);
		}
		else if (dVar12 == -0.5) {
			dVar12 = -1.0;
		LAB_02798b4c:
			if (((long)dStack_58 & 1U) != 0) {
				dStack_58 = dStack_58 + dVar12;
			}
		}
		else {
			dStack_58 = (double)(long)(dVar13 + -0.5);
		}
		if (pWVar4 != null) {
			v = 0;
			if (dStack_58 != INFINITY) {
				v = (byte)(int)dStack_58;
			}
			Wardraft_Network_Items_NetWriter.Byte(pWVar4,v,method_01);
			if (this.impactWriter != null) {
				v_00.z = point.z - (this._WorldOrigin_k__BackingField).z;
				v_00.y = point.y - (this._WorldOrigin_k__BackingField).y;
				v_00.x = point.x - (this._WorldOrigin_k__BackingField).x;
				Wardraft_Network_Items_NetWriter.Vector3(this.impactWriter,v_00,method_00);
				this.queuedImpacts = this.queuedImpacts + 1;
				return;
			}
		}
		LAB_02798be0:
		ThrowNullReferenceException();
	}

	private void TickImpacts()
	{
		ushort uVar1;
		Wardraft_Network_Items_NetworkedGrabbable_o *__this_00;
		int iVar2;
		float fVar3;
		int surface;
		float intensity;
		UnityEngine_Vector3_o position;
		bool bVar4;
		int iVar5;
		int iVar6;
		System_Byte_array *payload;
		System_Collections_Generic_List_ItemNetwork_PendingImpact__o *__this_01;
		VirtualInvokeData *pVVar7;
		MethodInfo *extraout_x1;
		MethodInfo *in_x5;
		Wardraft_Network_Items_IItemTransport_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		int iVar11;
		Wardraft_Network_Items_IItemTransport_o *pWVar12;
		float fVar13;
		Wardraft_Network_Items_ItemNetwork_PendingImpact_o WStack_b8;

		if (0 < this.queuedImpacts) {
			if (this.impactWriter == null) goto LAB_02792bd8;
			payload = Wardraft_Network_Items_NetWriter.ToArray(this.impactWriter,method);
			Wardraft_Network_Items_ItemNetwork.Send(this,0x96,payload,false,0,in_x5);
			iVar11 = this.queuedImpacts;
			this.queuedImpacts = 0;
			this._ImpactsSent_k__BackingField = iVar11 + this._ImpactsSent_k__BackingField;
		}
		__this_01 = this.pendingImpacts;
		if (__this_01 != null) {
			iVar11 = __this_01._size + -1;
			if (iVar11 < 0) {
				return;
			}
			do {
				System_Collections_Generic_List<ItemNetwork_PendingImpact>.get_Item(&WStack_b8,__this_01,iVar11,  Method_System_Collections_Generic_List<ItemNetwork_PendingImpact>_get_Item__);
				position = WStack_b8.point;
				intensity = WStack_b8.intensity;
				surface = WStack_b8.surface;
				fVar3 = WStack_b8.received;
				iVar2 = WStack_b8.time;
				__this_00 = WStack_b8.item;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
				if (bVar4) {
					if (this.pendingImpacts == null) break;
					System_Collections_Generic_List<ItemNetwork_PendingImpact>.RemoveAt(this.pendingImpacts,iVar11,  Method_System_Collections_Generic_List<ItemNetwork_PendingImpact>_RemoveAt__);
				}
				else {
					pWVar12 = this._Transport_k__BackingField;
					if (pWVar12 == null) break;
					pWVar8 = pWVar12.klass;
					uVar1._0_1_ = (pWVar8._2).rank;
					uVar1._1_1_ = (pWVar8._2).minimumAlignment;
					uVar9 = (ulong)uVar1;
					if (uVar9 != 0) {
						piVar10 = &((pWVar8._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
								pVVar7 = pWVar8.vtable + (*piVar10 + 5);
								goto LAB_02792b40;
							}
							uVar9 = uVar9 - 1;
							piVar10 = piVar10 + 4;
						} while (uVar9 != 0);
					}
					pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Network_Items_IItemTransport_TypeInfo,5);
		LAB_02792b40:
					iVar5 = (*pVVar7.methodPtr)(pWVar12,pVVar7.method);
					if (__this_00 == null) break;
					iVar6 = Wardraft_Network_Items_NetworkedGrabbable.get_DelayMs(__this_00);
					if ((-1 < (iVar5 - iVar2) - iVar6) || (fVar13 = UnityEngine_Time.get_unscaledTime(), 0.5 <= fVar13 - fVar3))
					{
						if (this.pendingImpacts == null) break;
						System_Collections_Generic_List<ItemNetwork_PendingImpact>.RemoveAt(this.pendingImpacts,iVar11,  Method_System_Collections_Generic_List<ItemNetwork_PendingImpact>_RemoveAt__);
						if (__this_00._Grabbable_k__BackingField == null) break;
						Wardraft_Audio_ItemImpactAudio.Play(__this_00._Grabbable_k__BackingField.impactSound,surface,position,intensity);
						this._ImpactsPlayedFromNetwork_k__BackingField = this._ImpactsPlayedFromNetwork_k__BackingField + 1;
					}
				}
				iVar11 = iVar11 + -1;
				if (iVar11 < 0) {
					return;
				}
				__this_01 = this.pendingImpacts;
			} while (__this_01 != null);
		}
		LAB_02792bd8:
		ThrowNullReferenceException();
	}

	private void ReadImpacts(ref NetReader r, int sender)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		byte bVar3;
		byte bVar4;
		bool bVar5;
		int id;
		int iVar6;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Network_Items_NetReader_o *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Network_Items_NetReader_o *extraout_x1_00;
		Wardraft_Network_Items_NetReader_o *extraout_x1_01;
		Wardraft_Network_Items_NetReader_o *extraout_x1_02;
		Wardraft_Network_Items_NetReader_o *method_04;
		MethodInfo *method_05;
		Wardraft_Network_Items_ItemNetwork_PendingImpact_array *pWVar7;
		System_Collections_Generic_List_ItemNetwork_PendingImpact__o *__this_00;
		undefined8 *puVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar12;
		undefined8 uVar11;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined1 auStack_f8 [24];
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_e0;
		int iStack_d8;
		float fStack_d4;
		int iStack_d0;
		float fStack_cc;
		UnityEngine_Vector3_o aUStack_c8 [2];
		Wardraft_Network_Items_ItemNetwork_PendingImpact_o WStack_b0;

		method_05 = (ulong)(uint)sender;
		method_04 = r;
		auStack_f8._8_8_ = 0;
		uStack_108._0_4_ = 0;
		uStack_108._4_4_ = 0.0;
		pWStack_110 = 0x0;
		auStack_f8._0_4_ = 0.0;
		auStack_f8._4_4_ = 0.0;
		uStack_100._0_4_ = 0;
		uStack_100._4_4_ = 0.0;
		if (r.failed == false) {
			puVar8 = (undefined8 *)((ulong)&pWStack_110 | 8);
			do {
				if (r.data == null) goto LAB_027982e8;
				if ((int)r.data.Length <= r.position) {
					return;
				}
				id = Wardraft_Network_Items_NetReader.ItemId(r,method_04);
				iVar6 = Wardraft_Network_Items_NetReader.Int(r,method_00);
				bVar3 = Wardraft_Network_Items_NetReader.Byte(r,method_01);
				bVar4 = Wardraft_Network_Items_NetReader.Byte(r,method_02);
				UVar15 = Wardraft_Network_Items_NetReader.Vector3(r,method_03);
				if (r.failed != false) {
					return;
				}
				uVar10 = (this._WorldOrigin_k__BackingField).x;
				uVar12 = (this._WorldOrigin_k__BackingField).y;
				fVar13 = (this._WorldOrigin_k__BackingField).z;
				x = Wardraft_Network_Items_ItemNetwork.Find(this,id,method_05);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				method_05 = 0x0;
				bVar5 = UnityEngine_Object.op_Equality(x,null);
				method_04 = extraout_x1_00;
				if (!bVar5) {
					if (x == null) goto LAB_027982e8;
					if (x._IsMineCached_k__BackingField == false) {
						__this_00 = this.pendingImpacts;
						if (__this_00 == null) {
		LAB_027982e8:
							ThrowNullReferenceException();
						}
						if (0x3f < __this_00._size) {
							method_05 = Method_System_Collections_Generic_List<ItemNetwork_PendingImpact>_RemoveAt__;
							System_Collections_Generic_List<ItemNetwork_PendingImpact>.RemoveAt(__this_00,0,  Method_System_Collections_Generic_List<ItemNetwork_PendingImpact>_RemoveAt__);
							__this_00 = this.pendingImpacts;
						}
						puVar8[1] = 0;
						*puVar8 = 0;
						puVar8[3] = 0;
						puVar8[2] = 0;
						fVar13 = UVar15.z + fVar13;
						uVar11._0_4_ = UVar15.x + (float)uVar10;
						uVar11._4_4_ = UVar15.y + (float)uVar12;
						fVar14 = (float)bVar4 / 255.0;
						pWStack_110 = x;
						func_0x026009b8(&pWStack_110,x);
						uStack_108 = CONCAT44(uStack_108._4_4_,iVar6);
						fVar9 = UnityEngine_Time.get_unscaledTime();
						pMVar2 = Method_System_Collections_Generic_List<ItemNetwork_PendingImpact>_Add__;
						uStack_108._4_4_ = fVar9;
						uStack_100._0_4_ = (uint)bVar3;
						uStack_100._4_4_ = fVar14;
						auStack_f8._8_4_ = fVar13;
						auStack_f8._0_8_ = uVar11;
						if (__this_00 == null) goto LAB_027982e8;
						iStack_d8 = (int)uStack_108;
						fStack_d4 = fVar9;
						pWStack_e0 = pWStack_110;
						iStack_d0 = (uint)uStack_100;
						fStack_cc = fVar14;
						aUStack_c8[0].z = fVar13;
						aUStack_c8[1].x = (float)auStack_f8._12_4_;
						pWVar7 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						aUStack_c8[0]._0_8_ = uVar11;
						if (pWVar7 == null) goto LAB_027982e8;
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pWVar7.Length) {
							__this_00._size = uVar1 + 1;
							*(undefined8 *)&pWVar7[(int)uVar1].point.z = auStack_f8._8_8_;
							pWVar7[(int)uVar1].time = (int)uStack_108;
							pWVar7[(int)uVar1].received = fVar9;
							pWVar7[(int)uVar1].item = pWStack_110;
							pWVar7[(int)uVar1].point.x = (float)uVar11;
							pWVar7[(int)uVar1].point.y = uVar11._4_4_;
							pWVar7[(int)uVar1].surface = (uint)uStack_100;
							pWVar7[(int)uVar1].intensity = fVar14;
							func_0x026009b8(pWVar7.m_Items + (int)uVar1,0);
							method_04 = extraout_x1_01;
						}
						else {
							method_05 = *(MethodInfo **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
							WStack_b0.time = (int)uStack_108;
							WStack_b0.received = fVar9;
							WStack_b0.item = pWStack_110;
							WStack_b0.surface = (uint)uStack_100;
							WStack_b0.intensity = fVar14;
							WStack_b0._32_8_ = auStack_f8._8_8_;
							WStack_b0.point._0_8_ = uVar11;
							System_Collections_Generic_List<ItemNetwork_PendingImpact>.AddWithResize(__this_00,&WStack_b0,method_05);
							method_04 = extraout_x1_02;
						}
					}
				}
			} while (r.failed == false);
		}
		return;
	}

	public static bool IsRuntimeId(int id)
	{
		return 0x7fff < id;
	}

	public int RuntimeOwner(NetworkedGrabbable item)
	{
		bool bVar1;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(item,null);
		if (!bVar1) {
			return 0;
		}
		if ((item != null) && (this.runtime != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item.itemId,&pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if (!bVar1) {
				return 0;
			}
			if (pIStack_28 != null) {
				return *(int *)&pIStack_28[1].monitor;
			}
		}
		ThrowNullReferenceException();
	}

	public int RuntimeSender(NetworkedGrabbable item)
	{
		bool bVar1;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(item,null);
		if (!bVar1) {
			return 0;
		}
		if ((item != null) && (this.runtime != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item.itemId,&pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if (!bVar1) {
				return 0;
			}
			if (pIStack_28 != null) {
				return *(int *)((long)&pIStack_28[3].klass + 4);
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_InJoinWindow()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_realtimeSinceStartup();
		return fVar1 - this.snapshotAskedAt < 20.0;
	}

	[CompilerGenerated]
	public void add_SessionChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.SessionChanged;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.SessionChanged,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_SessionChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.SessionChanged;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.SessionChanged,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_RuntimeItemSpawned(Action<NetworkedGrabbable> value)
	{
		System_Action_NetworkedGrabbable__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_NetworkedGrabbable__o *pSVar5;
		System_Action_NetworkedGrabbable__o *a;

		a = this.RuntimeItemSpawned;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<NetworkedGrabbable>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<NetworkedGrabbable>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.RuntimeItemSpawned,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_RuntimeItemSpawned(Action<NetworkedGrabbable> value)
	{
		System_Action_NetworkedGrabbable__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_NetworkedGrabbable__o *pSVar5;
		System_Action_NetworkedGrabbable__o *source;

		source = this.RuntimeItemSpawned;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<NetworkedGrabbable>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<NetworkedGrabbable>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.RuntimeItemSpawned,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_RuntimeItemDespawned(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = this.RuntimeItemDespawned;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.RuntimeItemDespawned,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_RuntimeItemDespawned(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = this.RuntimeItemDespawned;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.RuntimeItemDespawned,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public ItemPrefabLibrary get_Library()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Network_Items_ItemPrefabLibrary_o **ppWVar2;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar3;

		ppWVar2 = &this.library;
		pWVar3 = *ppWVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = *ppWVar2;
		}
		else {
			pWVar3 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			*ppWVar2 = pWVar3;
			func_0x026009b8(ppWVar2,pWVar3);
		}
		return pWVar3;
	}

	public void set_Library(ItemPrefabLibrary value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_Items_ItemPrefabLibrary_o **ppWVar4;

		ppWVar4 = &this.library;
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
	internal bool get_ApplyingSpawn()
	{
		return this._ApplyingSpawn_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ApplyingSpawn(bool value)
	{
		this._ApplyingSpawn_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_LooseLifetime()
	{
		return this._LooseLifetime_k__BackingField;
	}

	[CompilerGenerated]
	public void set_LooseLifetime(float value)
	{
		this._LooseLifetime_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Func<NetworkedGrabbable, int, float> get_LooseLifetimeFor()
	{
		return this._LooseLifetimeFor_k__BackingField;
	}

	[CompilerGenerated]
	public void set_LooseLifetimeFor(Func<NetworkedGrabbable, int, float> value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Func_NetworkedGrabbable__int__float__o **ppSVar4;

		ppSVar4 = &this._LooseLifetimeFor_k__BackingField;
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
	public static int get_GhostRecordsRefused()
	{
		return Wardraft_Network_Items_ItemNetwork. _GhostRecordsRefused_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_GhostRecordsRefused(int value)
	{
		Wardraft_Network_Items_ItemNetwork._GhostRecordsRefused_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_DespawnsForwarded()
	{
		return Wardraft_Network_Items_ItemNetwork. _DespawnsForwarded_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_DespawnsForwarded(int value)
	{
		Wardraft_Network_Items_ItemNetwork._DespawnsForwarded_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_SnapshotReasks()
	{
		return Wardraft_Network_Items_ItemNetwork._SnapshotReasks_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SnapshotReasks(int value)
	{
		Wardraft_Network_Items_ItemNetwork._SnapshotReasks_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_RecordsSentOnBehalf()
	{
		return Wardraft_Network_Items_ItemNetwork. _RecordsSentOnBehalf_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RecordsSentOnBehalf(int value)
	{
		Wardraft_Network_Items_ItemNetwork._RecordsSentOnBehalf_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_SpawnMessagesSent()
	{
		return this._SpawnMessagesSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SpawnMessagesSent(int value)
	{
		this._SpawnMessagesSent_k__BackingField = value;
		return;
	}

	public int get_RuntimeCount()
	{
		System_Collections_Generic_Dictionary_int__ItemNetwork_RuntimeRecord__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 = this.runtime;
		if (pSVar1 != null) {
			return pSVar1._count - pSVar1._freeCount;
		}
		ThrowNullReferenceException(0,method);
	}

	public int RuntimeTag(NetworkedGrabbable item)
	{
		bool bVar1;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(item,null);
		if (!bVar1) {
			return 0;
		}
		if ((item != null) && (this.runtime != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item.itemId,&pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if (!bVar1) {
				return 0;
			}
			if (pIStack_28 != null) {
				return *(int *)((long)&pIStack_28[1].monitor + 4);
			}
		}
		ThrowNullReferenceException();
	}

	public bool IsRuntime(NetworkedGrabbable item)
	{
		bool bVar1;
		byte extraout_var;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(item,null);
		if (bVar1) {
			if ((item != null) && (this.runtime != null)) {
				FUN_04258e20(this.runtime,item.itemId, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__ + 0x20) + 0xc0) + 0xf8));
				return (bool)((byte)~extraout_var >> 7);
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public bool IsNewestOfOwner(NetworkedGrabbable item)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		int iVar2;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_48;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		SStack_48._dictionary = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._currentValue = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (bVar1) {
			return false;
		}
		if ((item != null) && (this.runtime != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item.itemId,&pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if (!bVar1) {
				return false;
			}
			if ((this.runtime != null) && (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( this.runtime,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Values__), __this_00 != null)) {
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_48,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_ItemNetwork_RuntimeRecord>_GetEnumerator__);
				do {
					bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ItemNetwork_RuntimeRecord>_MoveNext__);
					if (!bVar1) {
						iVar2 = 7;
						goto LAB_027997f0;
					}
				} while (((*(int *)&SStack_48._currentValue[1].monitor != *(int *)&pIStack_28[1].monitor) || (*(int *)((long)&SStack_48._currentValue[1].klass + 4) != *(int *)((long)&pIStack_28[1].klass + 4))) || (*(int *)&SStack_48._currentValue[3].klass <= *(int *)&pIStack_28[3].klass));
				iVar2 = 6;
		LAB_027997f0:
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_48,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ItemNetwork_RuntimeRecord>_Dispose__);
				return iVar2 != 6;
			}
		}
		ThrowNullReferenceException();
	}

	public string RuntimePrefabKey(NetworkedGrabbable item)
	{
		bool bVar1;
		System_String_o *pSVar2;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar3;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		pSVar2 = 0x0;
		if (!bVar1) {
			if ((item == null) || (this.runtime == null)) goto LAB_02799a08;
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item.itemId,&pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if (bVar1) {
				pWVar3 = Wardraft_Network_Items_ItemNetwork.get_Library(this,method_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
				pSVar2 = 0x0;
				if (!bVar1) {
					pWVar3 = Wardraft_Network_Items_ItemNetwork.get_Library(this,method_01);
					if ((pIStack_28 == null) || (pWVar3 == null)) {
		LAB_02799a08:
						ThrowNullReferenceException();
					}
					x =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar3,*(int *)((long)&pIStack_28[1].klass + 4));
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					pSVar2 = 0x0;
					if (bVar1) {
						if (x == null) goto LAB_02799a08;
						pSVar2 = UnityEngine_Object.get_name(x);
					}
				}
			}
			else {
				pSVar2 = 0x0;
			}
		}
		return pSVar2;
	}

	public string RuntimeKey(NetworkedGrabbable item)
	{
		bool bVar1;
		System_String_o *pSVar2;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(item,null);
		pSVar2 = 0x0;
		if (bVar1) {
			if ((item == null) || (this.runtime == null)) {
		LAB_02799b20:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item.itemId,&pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if (bVar1) {
				pWVar3 = Wardraft_Network_Items_ItemNetwork.get_Library(this,method_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
				pSVar2 = 0x0;
				if (bVar1) {
					pWVar3 = Wardraft_Network_Items_ItemNetwork.get_Library(this,method_01);
					if ((pIStack_28 == null) || (pWVar3 == null)) goto LAB_02799b20;
					pSVar2 = Wardraft_Network_Items_ItemPrefabLibrary.Key(pWVar3,*(int *)((long)&pIStack_28[1].klass + 4));
				}
			}
			else {
				pSVar2 = 0x0;
			}
		}
		return pSVar2;
	}

	public bool HasExpiry(NetworkedGrabbable item)
	{
		bool bVar1;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(item,null);
		if (!bVar1) {
			return false;
		}
		if ((item != null) && (this.runtime != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item.itemId,&pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if (!bVar1) {
				return false;
			}
			if (pIStack_28 != null) {
				return *(char *)&pIStack_28[2].klass != '\0';
			}
		}
		ThrowNullReferenceException();
	}

	public void GetRuntimeItems(List<NetworkedGrabbable> result)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetworkedGrabbable_array *pWVar4;
		System_Collections_Generic_Dictionary_KeyCollection_Enumerator_TKey__TValue__o SStack_78;
		System_Collections_Generic_Dictionary_KeyCollection_Enumerator_TKey__TValue__o SStack_60;

		SStack_60._dictionary = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._currentKey = 0x0;
		if (result != null) {
			uVar1 = result._size;
			method_00 = (ulong)uVar1;
			result._size = 0;
			result._version = result._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(result._items,0,uVar1);
			}
			if ((this.runtime != null) && (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Keys( this.runtime,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Keys__), __this_00 != null)) {
				System_Collections_Generic_Dictionary_KeyCollection<int,_object>.GetEnumerator(&SStack_78,__this_00,  Method_System_Collections_Generic_Dictionary_KeyCollection<int,_ItemNetwork_RuntimeRecord>_GetEnumerator__);
				SStack_60._index = SStack_78._index;
				SStack_60._version = SStack_78._version;
				SStack_60._dictionary = SStack_78._dictionary;
				SStack_60._currentKey = SStack_78._currentKey;
				while( true ) {
					do {
						bVar3 = System_Collections_Generic_Dictionary_KeyCollection_Enumerator<int,_object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_Dictionary_KeyCollection_Enumerator<int,_ItemNetwork_RuntimeRecord>_MoveNext__);
						if (!bVar3) {
							System_Collections_Generic_Dictionary_KeyCollection_Enumerator<int,_object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Dictionary_KeyCollection_Enumerator<int,_ItemNetwork_RuntimeRecord>_Dispose__);
							return;
						}
						x = Wardraft_Network_Items_ItemNetwork.Find(this,(int)SStack_60._currentKey,method_00);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar3 = UnityEngine_Object.op_Inequality(x,null);
						pMVar2 = Method_System_Collections_Generic_List<NetworkedGrabbable>_Add__;
					} while (!bVar3);
					pWVar4 = result._items;
					result._version = result._version + 1;
					if (pWVar4 == null) break;
					uVar1 = result._size;
					if (uVar1 < (uint)pWVar4.Length) {
						result._size = uVar1 + 1;
						pWVar4[(int)uVar1] = x;
						func_0x026009b8(pWVar4.m_Items + (int)uVar1,x);
					}
					else {
						method_00 = *(MethodInfo **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<object>.AddWithResize(result,x, method_00);
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public NetworkedGrabbable Spawn(string key, Vector3 position, Quaternion rotation, ItemNetwork.SpawnOptions options)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		int iVar3;
		int id;
		int owner;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar4;
		System_String_array *values;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Wardraft_Weapons_Magazine_o *pWVar5;
		Wardraft_Weapons_Magazine_o *pWVar6;
		Il2CppObject *pIVar7;
		Wardraft_Network_Items_ItemNetwork_RuntimeRecord_o *record;
		System_String_o *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar8;
		MethodInfo *in_x5;
		uint uVar9;
		Wardraft_Weapons_Gun_o *pWVar10;
		System_Collections_Generic_KeyValuePair_int__int__array *pSVar11;
		System_Action_NetworkedGrabbable__o *pSVar12;
		System_Collections_Generic_List_KeyValuePair_int__int___o *__this_00;
		Wardraft_Network_Items_NetWriter_o *w;
		Wardraft_Network_Items_NetworkedMagazine_o *pWVar13;
		Wardraft_Network_Items_NetworkedGun_o *pWVar14;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Weapons_MagazineWell_o *pWVar15;
		Wardraft_Interaction_HandGrabber_o *pWVar16;
		System_String_o *pSVar17;
		Wardraft_Interaction_Grabbable_o *pWVar18;
		System_Collections_Generic_KeyValuePair_int__int__o SStack_a0;
		float fStack_98;

		pSVar17 = key;
		pWVar4 = Wardraft_Network_Items_ItemNetwork.get_Library(this,pSVar17);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar2) {
			pWVar4 = Wardraft_Network_Items_ItemNetwork.get_Library(this,method_00);
			if (pWVar4 == null) goto LAB_0279a72c;
			iVar3 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar4,key);
			if (-1 < iVar3) {
				id = Wardraft_Network_Items_ItemNetwork.AllocateId(this,method_01);
				if (0 < id) {
					if (this._Active_k__BackingField == false) {
						owner = 0;
					}
					else {
						owner = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_02);
					}
					pMVar8 = (ulong)(uint)options.tag;
					item = Wardraft_Network_Items_ItemNetwork.CreateLocal(this,id,iVar3,position,rotation,owner,options.tag,in_x5);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(item,null);
					if (bVar2) {
						return 0x0;
					}
					this._ApplyingSpawn_k__BackingField = true;
					pWVar13 = item._Mag_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
					if (bVar2) {
						pWVar5 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(item._Mag_k__BackingField);
						iVar3 = options.rounds;
						if (iVar3 < 0) {
							pWVar6 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(item._Mag_k__BackingField);
							iVar3 = pWVar6.capacity;
						}
						Wardraft_Weapons_Magazine.SetRounds(pWVar5,iVar3);
					}
					pWVar14 = item._Gun_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
					if (bVar2) {
						x = options.insertMag;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar2) {
							pWVar13 = options.insertMag._Mag_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
							if (bVar2) {
								pWVar10 = item._Gun_k__BackingField.gun;
								pWVar15 = pWVar10.magazineWell;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pWVar15,null);
								if (bVar2) {
									pWVar10 = item._Gun_k__BackingField.gun;
									pWVar13 = options.insertMag._Mag_k__BackingField;
									pWVar15 = pWVar10.magazineWell;
									pWVar5 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar13);
									Wardraft_Weapons_MagazineWell.InsertFromNetwork(pWVar15,pWVar5);
									pWVar10 = item._Gun_k__BackingField.gun;
									pWVar15 = pWVar10.magazineWell;
									Wardraft_Weapons_MagazineWell.FinishSeating(pWVar15);
								}
							}
						}
					}
					pWVar14 = item._Gun_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
					if ((bVar2) && ((options.chambered & 1U) != 0)) {
						pWVar10 = item._Gun_k__BackingField.gun;
						pMVar8 = 0x0;
						Wardraft_Weapons_Gun.ApplyNetworkState(pWVar10,true,false,false);
					}
					pWVar14 = item._Gun_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
					if (bVar2) {
						pWVar10 = item._Gun_k__BackingField.gun;
						pWVar10._SpareRounds_k__BackingField = options.reserve & (options.reserve >> 0x1f ^ 0xffffffffU);
					}
					pWVar16 = options.grabWith;
					pWVar18 = item._Grabbable_k__BackingField;
					if ((options.holdStill & 1U) == 0) {
						bVar2 = false;
					}
					else {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(pWVar16,null);
					}
					Wardraft_Interaction_Grabbable.set_HoldStill(pWVar18,bVar2);
					if ((options.exactPose & 1U) == 0) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(pWVar16,null);
						if (bVar2) {
							pWVar18 = item._Grabbable_k__BackingField;
							if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = Wardraft_Interaction_ItemPlacement.PlaceOnSurface(pWVar18,position,rotation,200.0);
							if (!bVar2) {
								Wardraft_Interaction_Grabbable.set_HoldStill(item._Grabbable_k__BackingField,false);
								pSVar17 = this.Name;
								SStack_a0 = position._0_8_;
								fStack_98 = position.z;
								pIVar7 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_a0);
								pMVar8 = 0x0;
								pSVar17 = System_String.Format("[{0}] '{1}' spawned at {2} has no surface below it: dropped with physics instead of floating.",pSVar17,key,pIVar7);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Debug.LogWarning(pSVar17);
							}
						}
					}
					this._ApplyingSpawn_k__BackingField = false;
					pWVar16 = options.grabWith;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar16,null);
					pWVar16 = 0x0;
					if (bVar2) {
						pWVar16 = options.grabWith;
						if (pWVar16 == null) goto LAB_0279a72c;
						if (pWVar16._Held_k__BackingField != null) {
							pWVar16 = 0x0;
						}
					}
					if ((this.runtime == null) || (pIVar7 = System_Collections_Generic_Dictionary<int,_object>.get_Item( this.runtime,id,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Item__), pIVar7 == null)) goto LAB_0279a72c;
					*(int *)((long)&pIVar7[3].klass + 4) = owner;
					if (this._Active_k__BackingField != false) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(pWVar16,null);
						if (bVar2) {
							uVar9 = 0;
						}
						else {
							if (pWVar16 == null) goto LAB_0279a72c;
							uVar9 = 1;
							if (pWVar16.handNode != 4) {
								uVar9 = 2;
							}
						}
						__this_00 = this.outHolders;
						iVar3 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_03);
						SStack_a0.key = 0;
						SStack_a0.value = 0;
						System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_a0,id,uVar9 | iVar3 << 3,  Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
						pMVar1 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
						if (__this_00 == null) goto LAB_0279a72c;
						pSVar11 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar11 == null) goto LAB_0279a72c;
						uVar9 = __this_00._size;
						if (uVar9 < (uint)pSVar11.Length) {
							__this_00._size = uVar9 + 1;
							pSVar11[(int)uVar9] = SStack_a0;
						}
						else {
							System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(__this_00,SStack_a0, *(MethodInfo_33B59CC **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
						}
						if (this.runtime == null) goto LAB_0279a72c;
						w = this.outSpawns;
						record =  System_Collections_Generic_Dictionary<int,_object>.get_Item( this.runtime,id,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Item__);
						Wardraft_Network_Items_ItemNetwork.WriteRecord(this,w,item,record,pMVar8);
						if (item == null) goto LAB_0279a72c;
						pWVar14 = item._Gun_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
						pMVar8 = extraout_x1_00;
						if (bVar2) {
							if (item._Gun_k__BackingField == null) goto LAB_0279a72c;
							Wardraft_Network_Items_NetworkedGun.MarkStateSent(item._Gun_k__BackingField);
							pMVar8 = extraout_x1_01;
						}
						if (this.outSpawns == null) goto LAB_0279a72c;
						if (0x153 < this.outSpawns._Length_k__BackingField) {
							Wardraft_Network_Items_ItemNetwork.FlushSpawns(this,pMVar8);
						}
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar16,null);
					if (!bVar2) {
		LAB_0279a704:
						pSVar12 = this.RuntimeItemSpawned;
						if (pSVar12 == null) {
							return item;
						}
						(*(code *)pSVar12.invoke_impl)(pSVar12.method_code,item,pSVar12.method);
						return item;
					}
					if ((item != null) && (pWVar16 != null)) {
						Wardraft_Interaction_HandGrabber.ForceGrab(pWVar16, item._Grabbable_k__BackingField);
						goto LAB_0279a704;
					}
					goto LAB_0279a72c;
				}
				pSVar17 = System_String.Concat("[",this.Name,"] Out of runtime item ids.");
				goto LAB_0279a0c0;
			}
		}
		values = func_0x02600adc(string___TypeInfo,5);
		if (values == null) {
		LAB_0279a72c:
			ThrowNullReferenceException();
		}
		if ((int)values.Length != 0) {
			values[0] = "[";
			func_0x026009b8(values.m_Items);
			if (1 < (uint)values.Length) {
				values[1] = this.Name;
				func_0x026009b8(values.m_Items + 1);
				if (2 < (uint)values.Length) {
					values[2] = "] No item '";
					func_0x026009b8(values.m_Items + 2);
					if (3 < (uint)values.Length) {
						values[3] = key;
						func_0x026009b8(values.m_Items + 3,key);
						if (4 < (uint)values.Length) {
							values[4] = "' in the ItemPrefabLibrary.";
							func_0x026009b8();
							pSVar17 = System_String.Concat(values);
		LAB_0279a0c0:
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.LogError(pSVar17);
							return 0x0;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public void FlushSpawns()
	{
		ushort uVar1;
		VirtualInvokeData *pVVar2;
		System_Byte_array *payload;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x5;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		Wardraft_Network_Items_IItemTransport_c *pWVar3;
		ulong uVar4;
		int *piVar5;
		System_Collections_Generic_List_KeyValuePair_int__int___o *pSVar6;
		Wardraft_Network_Items_IItemTransport_o *pWVar7;

		if (this.flushingSpawns == false) {
			__this_00 = this.outSpawns;
			if (__this_00 == null) {
		LAB_02792910:
				ThrowNullReferenceException();
			}
			if (__this_00._Length_k__BackingField == 0) {
				if (this.outHolders == null) goto LAB_02792910;
				if (this.outHolders._size == 0) {
					return;
				}
			}
			this.flushingSpawns = true;
			if (this._Active_k__BackingField == false) {
				__this_00._Length_k__BackingField = 0;
				pSVar6 = this.outHolders;
				pSVar6._size = 0;
				pSVar6._version = pSVar6._version + 1;
			}
			else {
				pSVar6 = this.outHolders;
				if (0 < pSVar6._size) {
					pWVar7 = this._Transport_k__BackingField;
					pWVar3 = pWVar7.klass;
					uVar1._0_1_ = (pWVar3._2).rank;
					uVar1._1_1_ = (pWVar3._2).minimumAlignment;
					uVar4 = (ulong)uVar1;
					if (uVar4 != 0) {
						piVar5 = &((pWVar3._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar5 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
								pVVar2 = pWVar3.vtable + (*piVar5 + 10);
								goto LAB_02792890;
							}
							uVar4 = uVar4 - 1;
							piVar5 = piVar5 + 4;
						} while (uVar4 != 0);
					}
					pVVar2 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Network_Items_IItemTransport_TypeInfo,10);
		LAB_02792890:
					(*pVVar2.methodPtr)(pWVar7,pSVar6,pVVar2.method);
					pSVar6 = this.outHolders;
					pSVar6._size = 0;
					pSVar6._version = pSVar6._version + 1;
					__this_00 = this.outSpawns;
					method = extraout_x1_00;
				}
				if (0 < __this_00._Length_k__BackingField) {
					payload = Wardraft_Network_Items_NetWriter.ToArray(__this_00,method);
					this.outSpawns._Length_k__BackingField = 0;
					Wardraft_Network_Items_ItemNetwork.Send(this,0x9e,payload,true,0,in_x5);
					this._SpawnMessagesSent_k__BackingField = this._SpawnMessagesSent_k__BackingField + 1;
				}
			}
			this.flushingSpawns = false;
		}
		return;
	}

	[CompilerGenerated]
	public static int get_IdCollisions()
	{
		return Wardraft_Network_Items_ItemNetwork._IdCollisions_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_IdCollisions(int value)
	{
		Wardraft_Network_Items_ItemNetwork._IdCollisions_k__BackingField = value;
		return;
	}

	public static int RuntimeIdBase(int actor)
	{
		return (actor & (actor >> 0x1f ^ 0xffffffffU)) * 0x4000 + 0x8000;
	}

	public static int SpawnerOfId(int id)
	{
		int iVar1;

		iVar1 = ((uint)id >> 0xe) - 2;
		if (id < 0x8000) {
			iVar1 = -1;
		}
		return iVar1;
	}

	private int AllocateId()
	{
		uint uVar1;
		bool bVar2;
		uint uVar3;
		int iVar4;
		System_String_o *message;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar5;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		int iVar6;
		float fVar7;
		float fStack_78;
		float fStack_74;

		_fStack_78 = 0;
		fVar7 = UnityEngine_Time.get_time();
		if (Wardraft_Network_Items_ItemNetwork.LegacyIdAllocation == false) {
			if (this._Active_k__BackingField == false) {
				uVar3 = 0x8000;
			}
			else {
				iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
				if ((iVar4 < 1) && (this._Active_k__BackingField != false)) {
					message = System_String.Concat("[",this.Name,"] no actor number yet: no runtime id handed out.");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogError(message);
					return 0xffffffff;
				}
				uVar3 = iVar4 * 0x4000 + 0x8000;
				if (iVar4 < 1) {
					uVar3 = 0x8000;
				}
			}
			iVar4 = 0;
			do {
				iVar6 = 0x4000;
				do {
					uVar1 = this.runtimeCounter & 0x3fffU | uVar3;
					this.runtimeCounter = this.runtimeCounter + 1;
					pWVar5 = Wardraft_Network_Items_ItemNetwork.Find(this,uVar1,in_x2);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					in_x2 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
					if (!bVar2) {
						if (this.runtime == null) goto LAB_0279ac44;
						in_x2 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__;
						bVar2 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(this.runtime,uVar1, Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__);
						if (!bVar2) {
							if (iVar4 != 0) {
								return uVar1;
							}
							if (this.pendingSnapshots == null) goto LAB_0279ac44;
							in_x2 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_ContainsKey__;
							bVar2 = System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.ContainsKey(this.pendingSnapshots,uVar1,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_ContainsKey__);
							if (!bVar2) {
								if (this.pendingHolds == null) goto LAB_0279ac44;
								in_x2 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_ContainsKey__;
								bVar2 = System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.ContainsKey(this.pendingHolds,uVar1,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_ContainsKey__);
								if (!bVar2) {
									if (this.freedAt == null) goto LAB_0279ac44;
									in_x2 = &fStack_78;
									bVar2 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.freedAt,uVar1,(float *)in_x2,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
									if (!bVar2) {
										return uVar1;
									}
									if (30.0 <= fVar7 - fStack_78) {
										return uVar1;
									}
								}
							}
						}
					}
					iVar6 = iVar6 + -1;
				} while (iVar6 != 0);
				iVar4 = iVar4 + 1;
			} while (iVar4 != 2);
		}
		else {
			if (this._Active_k__BackingField == false) {
				uVar3 = 0x8000;
			}
			else {
				uVar3 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar1 = -uVar3;
				if (-1 < (int)uVar3) {
					uVar1 = uVar3;
				}
				uVar3 = (uVar1 & 0x3f) << 9 | 0x8000;
			}
			iVar4 = 0x200;
			do {
				uVar1 = (this.runtimeCounter & 0x1ffU) + uVar3;
				this.runtimeCounter = this.runtimeCounter + 1;
				pWVar5 = Wardraft_Network_Items_ItemNetwork.Find(this,uVar1,in_x2);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				in_x2 = 0x0;
				bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
				if (!bVar2) {
					if (this.runtime == null) goto LAB_0279ac44;
					in_x2 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__;
					bVar2 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(this.runtime, uVar1, Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__);
					if (!bVar2) {
						if (this.pendingSnapshots == null) goto LAB_0279ac44;
						in_x2 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_ContainsKey__;
						bVar2 = System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.ContainsKey(this.pendingSnapshots,uVar1,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_ContainsKey__);
						if (!bVar2) {
							if (this.pendingHolds == null) goto LAB_0279ac44;
							in_x2 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_ContainsKey__;
							bVar2 = System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.ContainsKey(this.pendingHolds,uVar1,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_ContainsKey__);
							if (!bVar2) {
								if (this.freedAt == null) {
		LAB_0279ac44:
									ThrowNullReferenceException();
								}
								in_x2 = &fStack_74;
								bVar2 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.freedAt,uVar1,(float *)in_x2,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
								if (!bVar2) {
									return uVar1;
								}
								if (30.0 <= fVar7 - fStack_74) {
									return uVar1;
								}
							}
						}
					}
				}
				iVar4 = iVar4 + -1;
			} while (iVar4 != 0);
		}
		return 0xffffffff;
	}

	private NetworkedGrabbable CreateLocal(int id, int prefabIndex, Vector3 position, Quaternion rotation, int owner, int tag)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *__this_00;
		System_String_o *pSVar4;
		Il2CppObject *arg1;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		System_String_array *values;
		Wardraft_Network_Items_ItemNetwork_RuntimeRecord_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		System_Collections_Generic_Dictionary_int__ItemNetwork_RuntimeRecord__o *__this_02;
		int iStack_84;

		method_00 = (ulong)(uint)id;
		pWVar3 = Wardraft_Network_Items_ItemNetwork.get_Library(this,method_00);
		if (pWVar3 != null) {
			x =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar3,prefabIndex);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				return 0x0;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 =  UnityEngine_Object.Instantiate<object>(x,position,rotation, Method_UnityEngine_Object_Instantiate<GameObject>__);
			pWVar3 = Wardraft_Network_Items_ItemNetwork.get_Library(this,method_01);
			if (pWVar3 != null) {
				pSVar4 = Wardraft_Network_Items_ItemPrefabLibrary.Key(pWVar3,prefabIndex);
				iStack_84 = id;
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_84);
				pSVar4 = System_String.Format("{0}_{1}",pSVar4,arg1);
				if (__this_00 != null) {
					UnityEngine_Object.set_name(__this_00,pSVar4);
					item =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<NetworkedGrabbable>__);
					bVar2 = UnityEngine_Object.op_Equality(item,null);
					if (bVar2) {
						values = func_0x02600adc(string___TypeInfo,5);
						if (values != null) {
							if ((int)values.Length != 0) {
								values[0] = "[";
								func_0x026009b8(values.m_Items);
								if (1 < (uint)values.Length) {
									values[1] = this.Name;
									func_0x026009b8(values.m_Items + 1);
									if (2 < (uint)values.Length) {
										values[2] = "] '";
										func_0x026009b8();
										if (x == null) goto LAB_0279b034;
										pSVar4 = UnityEngine_Object.get_name(x);
										if (3 < (uint)values.Length) {
											values[3] = pSVar4;
											func_0x026009b8(values.m_Items + 3,pSVar4);
											if (4 < (uint)values.Length) {
												values[4] = "' has no NetworkedGrabbable, can't spawn it.";
												func_0x026009b8();
												pSVar4 = System_String.Concat(values);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.LogError(pSVar4);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												UnityEngine_Object.Destroy(__this_00);
												return 0x0;
											}
										}
									}
								}
							}
							ThrowIndexOutOfRangeException();
						}
					}
					else if (item != null) {
						item.itemId = id;
						__this_02 = this.runtime;
						__this_01 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_RuntimeRecord_TypeInfo);
						Wardraft_Network_Items_ItemNetwork_RuntimeRecord.ctor(__this_01);
						if (__this_01 != null) {
							__this_01.id = id;
							__this_01.prefab = prefabIndex;
							__this_01.owner = owner;
							__this_01.tag = tag;
							iVar1 = this.recordSeq + 1;
							this.recordSeq = iVar1;
							__this_01.seq = iVar1;
							if (__this_02 != null) {
								System_Collections_Generic_Dictionary<int,_object>.set_Item(__this_02,id, __this_01,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_set_Item__);
								Wardraft_Network_Items_ItemNetwork.Register(this,item,__this_01);
								return item;
							}
						}
					}
				}
			}
		}
		LAB_0279b034:
		ThrowNullReferenceException();
	}

	private void OnRuntimeRegistered(NetworkedGrabbable item)
	{
		int iVar1;
		ushort uVar2;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		bool bVar3;
		int iVar4;
		Wardraft_Network_Items_ItemNetwork___c__DisplayClass263_0_o *__this_00;
		System_Action_int__int__o *__this_01;
		VirtualInvokeData *pVVar5;
		MethodInfo *method_00;
		Wardraft_Network_Items_ItemNetwork_PendingHold_o *method_01;
		Wardraft_Network_Items_IItemTransport_c *pWVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Network_Items_IItemTransport_o *pWVar9;
		Wardraft_Network_Items_ItemNetwork_PendingHold_o WStack_60;
		Il2CppObject *pIStack_38;

		method_01 = &WStack_60;
		WStack_60.rot.z = 0.0;
		WStack_60.rot.w = 0.0;
		pIStack_38 = 0x0;
		WStack_60.left = false;
		WStack_60._9_3_ = 0;
		WStack_60.pos.x = 0.0;
		WStack_60.time = 0.0;
		WStack_60.sender = 0;
		WStack_60.rot.x = 0.0;
		WStack_60.rot.y = 0.0;
		WStack_60.pos.y = 0.0;
		WStack_60.pos.z = 0.0;
		__this_00 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_<>c__DisplayClass263_0_TypeInfo);
		Wardraft_Network_Items_ItemNetwork_<>c__DisplayClass263_0.ctor(__this_00);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			if ((item != null) && (this.runtime != null)) {
				bVar3 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item.itemId,&pIStack_38,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
				if (bVar3) {
					if (pIStack_38 == null) goto LAB_0278efc4;
					iVar1 = *(int *)&pIStack_38[1].monitor;
					item.lastActor = iVar1;
					if (this._Active_k__BackingField == false) {
						return;
					}
					__this_00.id = item.itemId;
					iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
					if (iVar1 == iVar4) {
						if (this.deferPending == false) {
							if (this.pendingSnapshots == null) goto LAB_0278efc4;
							System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.Remove(this.pendingSnapshots,__this_00.id,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_Remove__);
							if (this.pendingHolds == null) goto LAB_0278efc4;
							System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.Remove(this.pendingHolds,__this_00.id,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_Remove__);
						}
					}
					else {
						pWVar9 = this._Transport_k__BackingField;
						__this_01 = func_0x02600c80(System_Action<int,_int>_TypeInfo);
						System_Action<int,_int>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Network_Items_ItemNetwork_<>c__DisplayClass263_0_<OnRuntimeRegistered>b__0__,null);
						if (pWVar9 == null) goto LAB_0278efc4;
						pWVar6 = pWVar9.klass;
						uVar2._0_1_ = (pWVar6._2).rank;
						uVar2._1_1_ = (pWVar6._2).minimumAlignment;
						uVar7 = (ulong)uVar2;
						if (uVar7 != 0) {
							piVar8 = &((pWVar6._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar5 = pWVar6.vtable + (*piVar8 + 0xb);
									goto LAB_0278ef18;
								}
								uVar7 = uVar7 - 1;
								piVar8 = piVar8 + 4;
							} while (uVar7 != 0);
						}
						pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Network_Items_IItemTransport_TypeInfo,0xb);
		LAB_0278ef18:
						(*pVVar5.methodPtr)(pWVar9,__this_01,pVVar5.method);
					}
					if (this.pendingHolds == null) goto LAB_0278efc4;
					bVar3 = System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.TryGetValue(this.pendingHolds,__this_00.id,&WStack_60,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_TryGetValue__);
					if (bVar3) {
						position.y = WStack_60.pos.y;
						position.z = WStack_60.pos.z;
						position.x = WStack_60.pos.x;
						rotation.z = WStack_60.rot.z;
						rotation.w = WStack_60.rot.w;
						rotation.x = WStack_60.rot.x;
						rotation.y = WStack_60.rot.y;
						Wardraft_Network_Items_NetworkedGrabbable.SetHoldPose(item,WStack_60.sender,(bool)(WStack_60.left & 1),position,rotation);
						if (this.pendingHolds == null) goto LAB_0278efc4;
						method_01 =  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_Remove__;
						System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.Remove(this.pendingHolds,__this_00.id,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_Remove__);
					}
					Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,item,method_01);
					if (this.deferPending == false) {
						Wardraft_Network_Items_ItemNetwork.ApplyPendingSnapshot(this,item,method_01);
					}
				}
				return;
			}
		}
		LAB_0278efc4:
		ThrowNullReferenceException();
	}

	private void ApplyPendingSnapshot(NetworkedGrabbable item)
	{
		UnityEngine_Vector3_o p;
		UnityEngine_Quaternion_o q;
		int sender;
		byte flags;
		bool bVar1;
		MethodInfo *in_x6;
		Wardraft_Network_Items_GunNetState_o WStack_170;
		undefined1 auStack_130 [40];
		Wardraft_Network_Items_GunNetState_o WStack_108;
		Wardraft_Network_Items_ItemNetwork_PendingSnapshot_o WStack_d0;

		WStack_d0.gun.tubeRounds = 0;
		WStack_d0.gun.selector = 0;
		WStack_d0.gun.foregripPoint.z = 0.0;
		WStack_d0.gun.spent = false;
		WStack_d0.gun.hasTube = false;
		WStack_d0.gun._30_2_ = 0;
		WStack_d0.gun.loadout = 0;
		WStack_d0.gun._50_2_ = 0;
		WStack_d0.rounds = 0;
		WStack_d0.gun.hasRevolver = false;
		WStack_d0.gun._41_1_ = 0;
		WStack_d0.gun.revolver = 0;
		WStack_d0.gun.reserve = 0;
		WStack_d0.gun.chambered = false;
		WStack_d0.gun.slideLocked = false;
		WStack_d0.gun.slideHeld = false;
		WStack_d0.gun.foregripHeld = false;
		WStack_d0.gun.hasMag = false;
		WStack_d0.gun._5_3_ = 0;
		WStack_d0.q.z = 0.0;
		WStack_d0.q.w = 0.0;
		WStack_d0.gun.foregripPoint.x = 0.0;
		WStack_d0.gun.foregripPoint.y = 0.0;
		WStack_d0.gun.magId = 0;
		WStack_d0.gun.magRounds = 0;
		WStack_d0.flags = 0;
		WStack_d0._9_3_ = 0;
		WStack_d0.p.x = 0.0;
		WStack_d0.time = 0.0;
		WStack_d0.sender = 0;
		WStack_d0.q.x = 0.0;
		WStack_d0.q.y = 0.0;
		WStack_d0.p.y = 0.0;
		WStack_d0.p.z = 0.0;
		if ((item != null) && (this.pendingSnapshots != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.TryGetValue(this.pendingSnapshots,item.itemId,&WStack_d0,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_TryGetValue__);
			if (bVar1) {
				if (this.pendingSnapshots == null) goto LAB_0279b5b0;
				System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.Remove(this.pendingSnapshots,item.itemId,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_Remove__);
				sender = WStack_d0.sender;
				p.y = WStack_d0.p.y;
				p.z = WStack_d0.p.z;
				p.x = WStack_d0.p.x;
				q.z = WStack_d0.q.z;
				q.w = WStack_d0.q.w;
				q.x = WStack_d0.q.x;
				q.y = WStack_d0.q.y;
				flags = WStack_d0.flags;
				func_0x05699ae0(auStack_130,&WStack_d0,0x60);
				WStack_170.magId = WStack_108.magId;
				WStack_170.magRounds = WStack_108.magRounds;
				WStack_170.chambered = WStack_108.chambered;
				WStack_170.slideLocked = WStack_108.slideLocked;
				WStack_170.slideHeld = WStack_108.slideHeld;
				WStack_170.foregripHeld = WStack_108.foregripHeld;
				WStack_170.hasMag = WStack_108.hasMag;
				WStack_170._5_3_ = WStack_108._5_3_;
				WStack_170.foregripPoint.z = WStack_108.foregripPoint.z;
				WStack_170.spent = WStack_108.spent;
				WStack_170.hasTube = WStack_108.hasTube;
				WStack_170._30_2_ = WStack_108._30_2_;
				WStack_170.foregripPoint.x = WStack_108.foregripPoint.x;
				WStack_170.foregripPoint.y = WStack_108.foregripPoint.y;
				WStack_170.hasRevolver = WStack_108.hasRevolver;
				WStack_170._41_1_ = WStack_108._41_1_;
				WStack_170.revolver = WStack_108.revolver;
				WStack_170.reserve = WStack_108.reserve;
				WStack_170.tubeRounds = WStack_108.tubeRounds;
				WStack_170.selector = WStack_108.selector;
				WStack_170.loadout = WStack_108.loadout;
				WStack_170._50_2_ = WStack_108._50_2_;
				Wardraft_Network_Items_ItemNetwork.ApplySnapshotEntry(this,item,sender,flags,p,q,&WStack_170,WStack_d0.rounds,in_x6);
			}
			return;
		}
		LAB_0279b5b0:
		ThrowNullReferenceException();
	}

	private void WriteRecord(NetWriter w, NetworkedGrabbable item, ItemNetwork.RuntimeRecord record)
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Byte_array *pSVar5;
		Wardraft_Network_Items_NetworkedGun_o *x;
		Wardraft_Weapons_Gun_o *x_00;
		Wardraft_Weapons_MagazineWell_o *x_01;
		UnityEngine_Object_o *x_02;
		Wardraft_Weapons_Magazine_o *pWVar6;
		Wardraft_Network_Items_NetworkedMagazine_o *x_03;
		uint uVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o v;
		UnityEngine_Quaternion_o q;

		if (item != null) {
			x = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			x_00 = 0x0;
			if (bVar3) {
				if (item._Gun_k__BackingField == null) goto LAB_0279b3c0;
				x_00 = item._Gun_k__BackingField.gun;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
			pWVar6 = 0x0;
			if (bVar3) {
				if (x_00 == null) goto LAB_0279b3c0;
				x_01 = x_00.magazineWell;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
				pWVar6 = 0x0;
				if (bVar3) {
					if (x_00.magazineWell == null) goto LAB_0279b3c0;
					pWVar6 = x_00.magazineWell._Current_k__BackingField;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
			x_02 = 0x0;
			if (bVar3) {
				if (pWVar6 == null) goto LAB_0279b3c0;
				x_02 =  UnityEngine_Component.GetComponent<object>(pWVar6,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
			}
			if ((item._Grabbable_k__BackingField != null) && (record != null)) {
				bVar3 = item._Grabbable_k__BackingField.holdStill;
				uVar7 = (uint)bVar3;
				if (record.hasExpiry != false) {
					uVar7 = (uint)bVar3;
					if (this._Active_k__BackingField != false) {
						uVar7 = bVar3 | 2;
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar3) {
					if (x_00 == null) goto LAB_0279b3c0;
					if (x_00._HasRoundChambered_k__BackingField != false) {
						uVar7 = uVar7 | 4;
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x_02,null);
				x_03 = item._Mag_k__BackingField;
				uVar2 = uVar7 | 8;
				if (!bVar3) {
					uVar2 = uVar7;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x_03,null);
				uVar7 = uVar2 | 0x10;
				if (!bVar3) {
					uVar7 = uVar2;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_02 = 0x0;
				bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar3) {
					if (x_00 == null) goto LAB_0279b3c0;
					if (0 < x_00._SpareRounds_k__BackingField) {
						uVar7 = uVar7 | 0x20;
					}
				}
				if (w != null) {
					Wardraft_Network_Items_NetWriter.ItemId(w,item.itemId,method_02);
					Wardraft_Network_Items_NetWriter.Byte(w,(byte)record.prefab,method_02);
					Wardraft_Network_Items_NetWriter.Int(w,record.owner,method_02);
					iVar1 = record.tag;
					if (0xfffe < iVar1) {
						iVar1 = 0xffff;
					}
					Wardraft_Network_Items_NetWriter.UShort(w,(ushort)iVar1 & ((ushort)(iVar1 >> 0x1f) ^ 0xffff),method_02);
					Wardraft_Network_Items_NetWriter.Byte(w,(byte)uVar7,method_02);
					pUVar4 = UnityEngine_Component.get_transform(item);
					if (pUVar4 != null) {
						UVar8 = UnityEngine_Transform.get_position(pUVar4);
						v.x = UVar8.x - (this._WorldOrigin_k__BackingField).x;
						v.y = UVar8.y - (this._WorldOrigin_k__BackingField).y;
						v.z = UVar8.z - (this._WorldOrigin_k__BackingField).z;
						Wardraft_Network_Items_NetWriter.Vector3(w,v,method_00);
						pUVar4 = UnityEngine_Component.get_transform(item);
						if (pUVar4 != null) {
							q = UnityEngine_Transform.get_rotation(pUVar4);
							Wardraft_Network_Items_NetWriter.Rotation(w,q,method_01);
							if ((uVar7 >> 1 & 1) != 0) {
								Wardraft_Network_Items_NetWriter.Int(w,record.expiryMs,method_02);
							}
							if ((uVar7 >> 3 & 1) != 0) {
								if (x_02 == null) goto LAB_0279b3c0;
								Wardraft_Network_Items_NetWriter.ItemId(w,*(int *)&x_02[1].monitor,method_02);
							}
							if ((uVar7 >> 4 & 1) != 0) {
								if ((item._Mag_k__BackingField == null) || (pWVar6 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(item._Mag_k__BackingField), pWVar6 == null)) goto LAB_0279b3c0;
								iVar1 = pWVar6._Rounds_k__BackingField;
								if (0xfe < iVar1) {
									iVar1 = 0xff;
								}
								Wardraft_Network_Items_NetWriter.Byte(w,(byte)iVar1 & ((byte)(iVar1 >> 0x1f) ^ 0xff),method_02);
							}
							if ((uVar7 >> 5 & 1) == 0) {
								return;
							}
							if (x_00 != null) {
								uVar7 = x_00._SpareRounds_k__BackingField;
								if (0xfffe < (int)uVar7) {
									uVar7 = 0xffff;
								}
								uVar7 = uVar7 & ((int)uVar7 >> 0x1f ^ 0xffffffffU);
								Wardraft_Network_Items_NetWriter.Ensure(w,2,method_02);
								uVar2 = w._Length_k__BackingField;
								pSVar5 = w.buffer;
								w._Length_k__BackingField = uVar2 + 1;
								if (pSVar5 == null) {
		LAB_0278ccf0:
									ThrowNullReferenceException();
								}
								if (uVar2 < (uint)pSVar5.Length) {
									pSVar5[(int)uVar2] = (byte)uVar7;
									uVar2 = w._Length_k__BackingField;
									pSVar5 = w.buffer;
									w._Length_k__BackingField = uVar2 + 1;
									if (pSVar5 == null) goto LAB_0278ccf0;
									if (uVar2 < (uint)pSVar5.Length) {
										pSVar5[(int)uVar2] = (byte)(uVar7 >> 8);
										return;
									}
								}
								ThrowIndexOutOfRangeException();
							}
						}
					}
				}
			}
		}
		LAB_0279b3c0:
		ThrowNullReferenceException();
	}

	private void ReadSpawns(ref NetReader r, int sender)
	{
		System_Byte_array *pSVar1;

		pSVar1 = r.data;
		while( true ) {
			if (((int)pSVar1.Length <= r.position) || (r.failed != false)) break;
			Wardraft_Network_Items_ItemNetwork.ReadSpawn(this,r,sender,method);
			pSVar1 = r.data;
		}
		return;
	}

	private void ReadSpawn(ref NetReader r, int sender)
	{
		byte bVar1;
		byte bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		bool bVar7;
		int iVar8;
		int iVar9;
		int iVar10;
		int iVar11;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar12;
		System_Object_array *pSVar13;
		long lVar14;
		Il2CppObject *pIVar15;
		Wardraft_Weapons_Magazine_o *pWVar16;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		undefined8 uVar17;
		Wardraft_Network_Items_NetReader_o *extraout_x1;
		Wardraft_Network_Items_NetReader_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_09;
		MethodInfo *method_10;
		MethodInfo *pMVar18;
		MethodInfo *in_x5;
		uint rounds;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar19;
		System_Action_NetworkedGrabbable__o *pSVar20;
		System_String_o *pSVar21;
		Wardraft_Network_Items_NetworkedMagazine_o *pWVar22;
		Wardraft_Network_Items_NetworkedGun_o *x_00;
		Wardraft_Weapons_Gun_o *__this_00;
		Wardraft_Weapons_MagazineWell_o *pWVar23;
		uint uVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		int iStack_dc;
		int iStack_c4;
		uint uStack_c0;
		float fStack_bc;
		int iStack_b8;
		uint uStack_b4;
		int iStack_b0;
		float fStack_ac;
		long lStack_a8;

		pMVar18 = (ulong)(uint)sender;
		method_00 = r;
		lStack_a8 = 0;
		fStack_ac = 0.0;
		iVar8 = Wardraft_Network_Items_NetReader.ItemId(r,method_00);
		bVar1 = Wardraft_Network_Items_NetReader.Byte(r,method_01);
		iVar9 = Wardraft_Network_Items_NetReader.Int(r,method_02);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(r,method_03);
		bVar3 = Wardraft_Network_Items_NetReader.Byte(r,method_04);
		bVar4 = Wardraft_Network_Items_NetReader.Byte(r,method_05);
		UVar29 = Wardraft_Network_Items_NetReader.Vector3(r,method_06);
		fVar28 = (this._WorldOrigin_k__BackingField).x;
		fVar26 = (this._WorldOrigin_k__BackingField).y;
		fVar27 = (this._WorldOrigin_k__BackingField).z;
		rotation = Wardraft_Network_Items_NetReader.Rotation(r,method_07);
		iVar10 = 0;
		method_09 = method_08;
		if ((bVar4 >> 1 & 1) != 0) {
			iVar10 = Wardraft_Network_Items_NetReader.Int(r,method_08);
			method_09 = extraout_x1_00;
		}
		if ((bVar4 >> 3 & 1) == 0) {
			iStack_dc = 0;
			if ((bVar4 >> 4 & 1) == 0) goto LAB_0279b754;
		LAB_0279b734:
			bVar5 = Wardraft_Network_Items_NetReader.Byte(r,method_09);
			rounds = (uint)bVar5;
			method_09 = extraout_x1_01;
		}
		else {
			iStack_dc = Wardraft_Network_Items_NetReader.ItemId(r,method_09);
			method_09 = extraout_x1_02;
			if ((bVar4 >> 4 & 1) != 0) goto LAB_0279b734;
		LAB_0279b754:
			rounds = 0xffffffff;
		}
		if ((bVar4 >> 5 & 1) == 0) {
			uVar24 = 0;
		}
		else {
			bVar5 = Wardraft_Network_Items_NetReader.Byte(r,method_09);
			bVar6 = Wardraft_Network_Items_NetReader.Byte(r,method_10);
			uVar24 = (uint)CONCAT11(bVar6,bVar5);
		}
		if (r.failed != false) {
			return;
		}
		pWVar12 = Wardraft_Network_Items_ItemNetwork.Find(this,iVar8,pMVar18);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar18 = 0x0;
		bVar7 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (bVar7) {
			if (this.runtime == null) goto LAB_0279c228;
			pMVar18 = &lStack_a8;
			bVar7 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime,iVar8,(Il2CppObject **)pMVar18,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if (bVar7) {
				if (lStack_a8 == 0) goto LAB_0279c228;
				if (*(uint *)(lStack_a8 + 0x14) == (uint)bVar1) {
					iVar11 = sender;
					if (iVar9 != 0) {
						iVar11 = iVar9;
					}
					if (*(int *)(lStack_a8 + 0x18) == iVar11) goto LAB_0279bb54;
				}
				pWVar19 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
				iVar11 = pWVar19._IdCollisions_k__BackingField;
				if (cRam0000000005e0969f == '\0') {
					func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
					cRam0000000005e0969f = '\x01';
					pWVar19 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
				}
				pWVar19._IdCollisions_k__BackingField = iVar11 + 1;
				fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
				if (5.0 < fVar25 - this.lastCollisionLog) {
					fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
					this.lastCollisionLog = fVar25;
					pSVar13 = func_0x02600adc(object___TypeInfo,7);
					if (pSVar13 == null) goto LAB_0279c228;
					pSVar21 = this.Name;
					if ((pSVar21 != null) && (lVar14 = func_0x02600b70(pSVar21,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
					if ((int)pSVar13.Length == 0) goto LAB_0279c150;
					pSVar13[0] = pSVar21;
					func_0x026009b8(pSVar13.m_Items,pSVar21);
					iStack_b0 = iVar8;
					pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_b0);
					if ((pIVar15 != null) && (lVar14 = func_0x02600b70(pIVar15,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
					if ((uint)pSVar13.Length < 2) goto LAB_0279c150;
					pSVar13[1] = pIVar15;
					func_0x026009b8(pSVar13.m_Items + 1,pIVar15);
					if (lStack_a8 == 0) goto LAB_0279c228;
					uStack_b4 = *(uint *)(lStack_a8 + 0x14);
					pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_b4);
					if ((pIVar15 != null) && (lVar14 = func_0x02600b70(pIVar15,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
					if ((uint)pSVar13.Length < 3) goto LAB_0279c150;
					pSVar13[2] = pIVar15;
					func_0x026009b8(pSVar13.m_Items + 2,pIVar15);
					if (lStack_a8 == 0) goto LAB_0279c228;
					iStack_b8 = *(int *)(lStack_a8 + 0x18);
					pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_b8);
					if ((pIVar15 != null) && (lVar14 = func_0x02600b70(pIVar15,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
					if ((uint)pSVar13.Length < 4) goto LAB_0279c150;
					pSVar13[3] = pIVar15;
					func_0x026009b8(pSVar13.m_Items + 3,pIVar15);
					fStack_bc = (float)sender;
					pIVar15 = func_0x02600b74(int_TypeInfo,&fStack_bc);
					if ((pIVar15 != null) && (lVar14 = func_0x02600b70(pIVar15,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
					if ((uint)pSVar13.Length < 5) goto LAB_0279c150;
					pSVar13[4] = pIVar15;
					func_0x026009b8(pSVar13.m_Items + 4,pIVar15);
					uStack_c0 = (uint)bVar1;
					pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_c0);
					if ((pIVar15 != null) && (lVar14 = func_0x02600b70(pIVar15,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
					if ((uint)pSVar13.Length < 6) goto LAB_0279c150;
					pSVar13[5] = pIVar15;
					func_0x026009b8(pSVar13.m_Items + 5,pIVar15);
					iStack_c4 = iVar9;
					pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_c4);
					if ((pIVar15 != null) && (lVar14 = func_0x02600b70(pIVar15,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
					if ((uint)pSVar13.Length < 7) goto LAB_0279c150;
					pSVar13[6] = pIVar15;
					func_0x026009b8(pSVar13.m_Items + 6,pIVar15);
					pMVar18 = 0x0;
					pSVar21 = System_String.Format("[{0}] ITEM ID COLLISION id {1}: here prefab {2} owner {3}; actor {4} spawned prefab {5} owner {6} (not shown here).",pSVar13);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogError(pSVar21);
				}
			}
		}
		LAB_0279bb54:
		if (r.failed != false) {
			return;
		}
		pWVar12 = Wardraft_Network_Items_ItemNetwork.Find(this,iVar8,pMVar18);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar7 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (bVar7) {
			return;
		}
		if (this.tombstones == null) goto LAB_0279c228;
		iVar11 = System_Collections_Generic_Dictionary<int,_float>.get_Count(this.tombstones,  Method_System_Collections_Generic_Dictionary<int,_float>_get_Count__);
		if (0 < iVar11) {
			if (this.tombstones == null) goto LAB_0279c228;
			bVar7 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.tombstones,iVar8,&fStack_ac,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
			if (bVar7) {
				if (this.tombstones == null) goto LAB_0279c228;
				System_Collections_Generic_Dictionary<int,_float>.Remove(this.tombstones,iVar8,  Method_System_Collections_Generic_Dictionary<int,_float>_Remove__);
				fVar25 = UnityEngine_Time.get_realtimeSinceStartup();
				fVar25 = fVar25 - fStack_ac;
				if (fVar25 < 8.0) {
					pWVar19 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					iVar9 = pWVar19._GhostRecordsRefused_k__BackingField;
					if (cRam0000000005e096a1 == '\0') {
						func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
						cRam0000000005e096a1 = '\x01';
						pWVar19 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					}
					pWVar19._GhostRecordsRefused_k__BackingField = iVar9 + 1;
					pSVar13 = func_0x02600adc(object___TypeInfo,5);
					if (pSVar13 != null) {
						pSVar21 = this.Name;
						if ((pSVar21 != null) && (lVar14 = func_0x02600b70(pSVar21,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) {
		LAB_0279c154:
							uVar17 = func_0x02600cac();
							FUN_02600b5c(uVar17,0);
						}
						if ((int)pSVar13.Length != 0) {
							pSVar13[0] = pSVar21;
							func_0x026009b8(pSVar13.m_Items,pSVar21);
							iStack_b0 = iVar8;
							pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_b0);
							if ((pIVar15 != null) && (lVar14 = func_0x02600b70(pIVar15,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
							if (1 < (uint)pSVar13.Length) {
								pSVar13[1] = pIVar15;
								func_0x026009b8(pSVar13.m_Items + 1,pIVar15);
								uStack_b4 = (uint)bVar1;
								pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_b4);
								if ((pIVar15 != null) && (lVar14 = func_0x02600b70(pIVar15,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
								if (2 < (uint)pSVar13.Length) {
									pSVar13[2] = pIVar15;
									func_0x026009b8(pSVar13.m_Items + 2,pIVar15);
									iStack_b8 = sender;
									pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_b8);
									if ((pIVar15 != null) && (lVar14 = func_0x02600b70(pIVar15,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
									if (3 < (uint)pSVar13.Length) {
										pSVar13[3] = pIVar15;
										func_0x026009b8(pSVar13.m_Items + 3,pIVar15);
										fStack_bc = fVar25;
										pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_bc);
										if ((pIVar15 != null) && (lVar14 = func_0x02600b70(pIVar15,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0279c154;
										if (4 < (uint)pSVar13.Length) {
											pSVar13[4] = pIVar15;
											func_0x026009b8(pSVar13.m_Items + 4,pIVar15);
											pSVar21 = System_String.Format("[{0}] spawn record of id {1} (prefab {2}) from actor {3} arrived {4:F1} s after its despawn: not created.",pSVar13);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar21);
											return;
										}
									}
								}
							}
						}
		LAB_0279c150:
						ThrowIndexOutOfRangeException();
					}
					goto LAB_0279c228;
				}
			}
		}
		position.x = UVar29.x + fVar28;
		position.y = UVar29.y + fVar26;
		position.z = UVar29.z + fVar27;
		this.deferPending = true;
		iVar11 = sender;
		if (iVar9 != 0) {
			iVar11 = iVar9;
		}
		pWVar12 = Wardraft_Network_Items_ItemNetwork.CreateLocal(this,iVar8,(uint)bVar1,position,rotation,iVar11,(uint)CONCAT11(bVar3,bVar2),in_x5);
		this.deferPending = false;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Equality(pWVar12,null);
		if (bVar7) {
			return;
		}
		if ((this.runtime == null) || (pIVar15 = System_Collections_Generic_Dictionary<int,_object>.get_Item(this.runtime, iVar8, Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Item__), pIVar15 == null)) {
		LAB_0279c228:
			ThrowNullReferenceException();
		}
		*(int *)((long)&pIVar15[3].klass + 4) = sender;
		if ((bVar4 >> 1 & 1) != 0) {
			*(undefined1 *)&pIVar15[2].klass = 1;
			*(int *)((long)&pIVar15[2].klass + 4) = iVar10;
		}
		this._ApplyingSpawn_k__BackingField = true;
		pWVar22 = pWVar12._Mag_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(pWVar22,null);
		if ((-1 < (int)rounds) && (bVar7)) {
			pWVar16 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar12._Mag_k__BackingField);
			Wardraft_Weapons_Magazine.SetRounds(pWVar16,rounds);
		}
		x_00 = pWVar12._Gun_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar7) {
			__this_00 = pWVar12._Gun_k__BackingField.gun;
		}
		else {
			__this_00 = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar18 = 0x0;
		bVar7 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (!bVar7) goto LAB_0279c0a4;
		if (iStack_dc == 0) {
			x = 0x0;
		}
		else {
			x = Wardraft_Network_Items_ItemNetwork.Find(this,iStack_dc,pMVar18);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar7) {
			pWVar22 = x._Mag_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pWVar22,null);
			if (!bVar7) goto LAB_0279c084;
			pWVar23 = __this_00.magazineWell;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pWVar23,null);
			if (bVar7) {
				pWVar23 = __this_00.magazineWell;
				pWVar16 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(x._Mag_k__BackingField);
				Wardraft_Weapons_MagazineWell.InsertFromNetwork(pWVar23,pWVar16);
				Wardraft_Weapons_MagazineWell.FinishSeating(__this_00.magazineWell);
			}
		}
		else {
		LAB_0279c084:
		}
		pMVar18 = 0x0;
		Wardraft_Weapons_Gun.ApplyNetworkState(__this_00,(bool)(bVar4 >> 2 & 1),false,false);
		__this_00._SpareRounds_k__BackingField = uVar24;
		LAB_0279c0a4:
		bVar7 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar12._Grabbable_k__BackingField);
		if ((!bVar7) && (iVar8 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,pWVar12,pMVar18), iVar8 == 0))
		{
			pMVar18 = 0x0;
			Wardraft_Interaction_Grabbable.set_HoldStill(pWVar12._Grabbable_k__BackingField,(bool)(bVar4 & 1));
		}
		this._ApplyingSpawn_k__BackingField = false;
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,pWVar12,pMVar18);
		Wardraft_Network_Items_NetworkedGrabbable.SeedInterpolation(pWVar12);
		Wardraft_Network_Items_ItemNetwork.ApplyPendingSnapshot(this,pWVar12,pMVar18);
		pSVar20 = this.RuntimeItemSpawned;
		if (pSVar20 != null) {
			(*(code *)pSVar20.invoke_impl)(pSVar20.method_code,pWVar12,pSVar20.method);
		}
		return;
	}

	private void SendSpawnRecords(int target)
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		uint uVar4;
		Il2CppObject *record;
		bool bVar5;
		bool bVar6;
		byte bVar7;
		int iVar8;
		int iVar9;
		int iVar10;
		int iVar11;
		VirtualInvokeData *pVVar12;
		System_Collections_Generic_List_KeyValuePair_int__float___o *pSVar13;
		System_Collections_Generic_KeyValuePair_int__float__o SVar14;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		System_Byte_array *pSVar15;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar16;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		Wardraft_Network_Items_IItemTransport_c *pWVar17;
		System_Collections_Generic_KeyValuePair_int__float__array *pSVar18;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar19;
		ulong uVar20;
		int *piVar21;
		Wardraft_Network_Items_IItemTransport_o *pWVar22;
		Wardraft_Network_Items_NetWriter_o *__this_01;
		Wardraft_Network_Items_NetworkedMagazine_o *x;
		float value;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_a8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_90;

		SStack_90._dictionary = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._currentValue = 0x0;
		pWVar22 = this._Transport_k__BackingField;
		if (pWVar22 == null) goto LAB_027971fc;
		pWVar17 = pWVar22.klass;
		uVar2._0_1_ = (pWVar17._2).rank;
		uVar2._1_1_ = (pWVar17._2).minimumAlignment;
		uVar20 = (ulong)uVar2;
		if (uVar20 != 0) {
			piVar21 = &((pWVar17._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
					pVVar12 = pWVar17.vtable + (*piVar21 + 3);
					goto LAB_02796cdc;
				}
				uVar20 = uVar20 - 1;
				piVar21 = piVar21 + 4;
			} while (uVar20 != 0);
		}
		method = 0x3;
		pVVar12 = (VirtualInvokeData *)func_0x025e35b8(pWVar22);
		LAB_02796cdc:
		iVar8 = (*pVVar12.methodPtr)(pWVar22,pVVar12.method);
		if (iVar8 == 0) {
			bVar5 = false;
		}
		else {
			iVar9 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
			bVar5 = iVar8 == iVar9;
		}
		bVar1 = bVar5 & target != 0;
		value = UnityEngine_Time.get_realtimeSinceStartup();
		if (bVar1 != 0) {
			pSVar13 = this.recentAnswered;
			if (pSVar13 == null) goto LAB_027971fc;
			if ((0 < pSVar13._size) && (SVar14 = System_Collections_Generic_List<KeyValuePair<int,_float>>.get_Item(pSVar13,pSVar13._size + -1,  Method_System_Collections_Generic_List<KeyValuePair<int,_float>>_get_Item__), 15.0 < value - SVar14.value)) {
				pSVar13 = this.recentAnswered;
				if (pSVar13 == null) goto LAB_027971fc;
				pSVar13._size = 0;
				pSVar13._version = pSVar13._version + 1;
				if (this.onBehalfIds == null) goto LAB_027971fc;
				System_Collections_Generic_Dictionary<int,_float>.Clear(this.onBehalfIds,  Method_System_Collections_Generic_Dictionary<int,_float>_Clear__);
			}
			pSVar13 = this.recentAnswered;
			SStack_a8._dictionary = 0x0;
			method = Method_System_Collections_Generic_KeyValuePair<int,_float>__ctor__;
			System_Collections_Generic_KeyValuePair<int,_float>.ctor(&SStack_a8,target,value,  Method_System_Collections_Generic_KeyValuePair<int,_float>__ctor__);
			pMVar16 = Method_System_Collections_Generic_List<KeyValuePair<int,_float>>_Add__;
			if (pSVar13 == null) goto LAB_027971fc;
			pSVar18 = pSVar13._items;
			pSVar13._version = pSVar13._version + 1;
			if (pSVar18 == null) goto LAB_027971fc;
			uVar4 = pSVar13._size;
			if (uVar4 < (uint)pSVar18.Length) {
				pSVar13._size = uVar4 + 1;
				pSVar18[(int)uVar4] = (System_Collections_Generic_KeyValuePair_int__float__o)SStack_a8._dictionary;
			}
			else {
				method = *(MethodInfo **)(*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
				System_Collections_Generic_List<KeyValuePair<int,_float>>.AddWithResize(pSVar13,(System_Collections_Generic_KeyValuePair_int__float__o) SStack_a8._dictionary,method);
			}
		}
		__this_01 = this.recordWriter;
		if (__this_01 != null) {
			iVar9 = 0;
			__this_01._Length_k__BackingField = 0;
			while ((this.runtime != 0x0 && (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( this.runtime,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Values__), __this_00 != null))) {
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_a8,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_ItemNetwork_RuntimeRecord>_GetEnumerator__);
				SStack_90._index = SStack_a8._index;
				SStack_90._version = SStack_a8._version;
				SStack_90._dictionary = SStack_a8._dictionary;
				SStack_90._currentValue = SStack_a8._currentValue;
				while (bVar6 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ItemNetwork_RuntimeRecord>_MoveNext__), record = SStack_90._currentValue, bVar6) {
					iVar11 = *(int *)((long)SStack_90._currentValue + 0x18);
					iVar10 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_01);
					if (iVar11 != iVar10) {
						pWVar22 = this._Transport_k__BackingField;
						pWVar17 = pWVar22.klass;
						iVar11 = *(int *)((long)record + 0x18);
						uVar3._0_1_ = (pWVar17._2).rank;
						uVar3._1_1_ = (pWVar17._2).minimumAlignment;
						uVar20 = (ulong)uVar3;
						if (uVar20 != 0) {
							piVar21 = &((pWVar17._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar12 = pWVar17.vtable + (*piVar21 + 4);
									goto LAB_02796f24;
								}
								uVar20 = uVar20 - 1;
								piVar21 = piVar21 + 4;
							} while (uVar20 != 0);
						}
						pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pWVar22,Wardraft_Network_Items_IItemTransport_TypeInfo,4);
		LAB_02796f24:
						method = pVVar12.method;
						bVar7 = (*pVVar12.methodPtr)(pWVar22,iVar11);
						bVar7 = ~bVar7 & 1;
						pMVar16 = extraout_x1_00;
						if (bVar1 == 0) goto LAB_02796f40;
						goto LAB_02796f6c;
					}
					bVar7 = 0;
					pMVar16 = extraout_x1;
					if (bVar1 != 0) goto LAB_02796f6c;
		LAB_02796f40:
					iVar11 = *(int *)((long)record + 0x18);
					iVar10 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,pMVar16);
					if ((iVar11 == iVar10) || ((bVar5 != false || target != 0 && iVar8 == target) && bVar7 != 0)) {
		LAB_02796f6c:
						pSVar15 =  Wardraft_Network_Items_ItemNetwork.Find(this,*(int *)((long)record + 0x10),method);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar6 = UnityEngine_Object.op_Equality(pSVar15,null);
						if (!bVar6) {
							x = *(Wardraft_Network_Items_NetworkedMagazine_o **)(pSVar15.m_Items + 0x18);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method = 0x0;
							bVar6 = UnityEngine_Object.op_Inequality(x,null);
							if ((iVar9 != 0) != bVar6) {
								if ((bVar7 & bVar5) == 0) {
									if ((bVar1 != 0) && (iVar11 = *(int *)((long)record + 0x18), iVar10 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_02), iVar11 != iVar10)) {
										System_Collections_Generic_Dictionary<int,_float>.set_Item(this.onBehalfIds,*(int *)((long)record + 0x10),value,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
										pWVar19 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
										iVar11 = pWVar19._RecordsSentOnBehalf_k__BackingField;
										if (cRam0000000005e096a3 == '\0') {
											func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
											cRam0000000005e096a3 = '\x01';
											pWVar19 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
										}
										pWVar19._RecordsSentOnBehalf_k__BackingField = iVar11 + 1;
									}
								}
								else {
									iVar11 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_02);
									*(int *)((long)record + 0x18) = iVar11;
								}
								Wardraft_Network_Items_ItemNetwork.WriteRecord(this,__this_01,pSVar15, record,in_x4);
								method = pSVar15;
								if (0x153 < __this_01._Length_k__BackingField) {
									method =  Wardraft_Network_Items_NetWriter.ToArray(__this_01,method_03);
									in_x4 = (ulong)(uint)target;
									Wardraft_Network_Items_ItemNetwork.Send(this,0x9e,method,true,target,in_x5);
									__this_01._Length_k__BackingField = 0;
								}
							}
						}
					}
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ItemNetwork_RuntimeRecord>_Dispose__);
				iVar9 = iVar9 + 1;
				if (iVar9 == 2) {
					if (0 < __this_01._Length_k__BackingField) {
						pSVar15 = Wardraft_Network_Items_NetWriter.ToArray(__this_01,method_04);
						Wardraft_Network_Items_ItemNetwork.Send(this,0x9e,pSVar15,true,target,in_x5);
					}
					__this_01._Length_k__BackingField = 0;
					return;
				}
			}
		}
		LAB_027971fc:
		ThrowNullReferenceException();
	}

	public bool Despawn(NetworkedGrabbable item)
	{
		int iVar1;
		bool bVar2;
		MethodInfo *pMVar3;
		MethodInfo *pMVar4;
		Wardraft_Weapons_Gun_o *pWVar5;
		Wardraft_Network_Items_NetworkedGun_o *x;
		Wardraft_Network_Items_NetworkedGrabbable_o *item_00;
		Wardraft_Weapons_Magazine_o *x_00;
		int iVar6;
		Wardraft_Weapons_MagazineWell_o *x_01;
		Il2CppObject *pIStack_40;
		long lStack_38;

		pMVar3 = &pIStack_40;
		pIStack_40 = 0x0;
		lStack_38 = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(item,null);
		if (bVar2) {
			return false;
		}
		if ((item != null) && (this.runtime != null)) {
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(this.runtime, item.itemId,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__);
			if (!bVar2) {
				return false;
			}
			x = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if ((item._Gun_k__BackingField == null) || (pWVar5 = item._Gun_k__BackingField.gun, pWVar5 == null)) goto LAB_02796464;
				x_01 = pWVar5.magazineWell;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x_01,null);
				item_00 = 0x0;
				if (bVar2) {
					if (x_01 == null) goto LAB_02796464;
					x_00 = x_01._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
					item_00 = 0x0;
					if (bVar2) {
						if (x_01._Current_k__BackingField == null) goto LAB_02796464;
						item_00 =  UnityEngine_Component.GetComponent<object>(x_01._Current_k__BackingField,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(item_00,null);
				if (bVar2) {
					if ((item_00 == null) || (this.runtime == null)) goto LAB_02796464;
					pMVar4 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__;
					bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item_00.itemId,&pIStack_40,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
					if (bVar2) {
						if (pIStack_40 == null) goto LAB_02796464;
						iVar1 = item_00.itemId;
						iVar6 = *(int *)((long)&pIStack_40[1].klass + 4);
						Wardraft_Network_Items_ItemNetwork.DestroyLocal(this,item_00,pMVar3);
						Wardraft_Network_Items_ItemNetwork.SendDespawn(this,iVar1,iVar6,pMVar4);
					}
				}
			}
			if (this.runtime != null) {
				iVar1 = item.itemId;
				pMVar3 = &lStack_38;
				pMVar4 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__;
				bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, iVar1,(Il2CppObject **)pMVar3,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
				if (bVar2) {
					if (lStack_38 == 0) goto LAB_02796464;
					iVar6 = *(int *)(lStack_38 + 0x14);
				}
				else {
					iVar6 = -1;
				}
				Wardraft_Network_Items_ItemNetwork.DestroyLocal(this,item,pMVar3);
				Wardraft_Network_Items_ItemNetwork.SendDespawn(this,iVar1,iVar6,pMVar4);
				return true;
			}
		}
		LAB_02796464:
		ThrowNullReferenceException();
	}

	private void SendDespawn(int id, int prefab = -1)
	{
		byte v;
		undefined4 uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		uint uVar5;
		int iVar6;
		int iVar7;
		uint uVar8;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		System_Byte_array *payload;
		VirtualInvokeData *pVVar9;
		System_Collections_Generic_Dictionary_int__float__o *pSVar10;
		long *plVar11;
		MethodInfo *method_00;
		Il2CppClass *pIVar12;
		MethodInfo *method_01;
		long lVar13;
		MethodInfo *in_x5;
		uint uVar14;
		Wardraft_Network_Items_IItemTransport_c *pWVar15;
		System_Collections_Generic_IEqualityComparer_TKey__c *pSVar16;
		System_Int32_array *pSVar17;
		ulonglong uVar18;
		ulong uVar19;
		int *piVar20;
		int *piVar21;
		Wardraft_Network_Items_IItemTransport_o *pWVar22;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSVar23;
		uint uVar24;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar25;
		long lVar26;
		float fVar27;
		int iStack_64;

		method_01 = (ulong)(uint)prefab;
		if (this._Active_k__BackingField == false) {
			return;
		}
		__this_00 = this.spawnWriter;
		if (__this_00 == null) {
		LAB_0279c838:
			ThrowNullReferenceException();
		}
		__this_00._Length_k__BackingField = 0;
		Wardraft_Network_Items_NetWriter.ItemId(__this_00,id,method_01);
		if (this.spawnWriter == null) goto LAB_0279c838;
		iVar7 = prefab;
		if (0xfe < prefab) {
			iVar7 = -1;
		}
		v = (byte)iVar7;
		if (prefab < 0) {
			v = 0xff;
		}
		Wardraft_Network_Items_NetWriter.Byte(this.spawnWriter,v,method_01);
		if (this.spawnWriter == null) goto LAB_0279c838;
		payload = Wardraft_Network_Items_NetWriter.ToArray(this.spawnWriter,method_00);
		Wardraft_Network_Items_ItemNetwork.Send(this,0x9f,payload,true,0,in_x5);
		pWVar22 = this._Transport_k__BackingField;
		if (pWVar22 == null) goto LAB_0279c838;
		pWVar15 = pWVar22.klass;
		uVar2._0_1_ = (pWVar15._2).rank;
		uVar2._1_1_ = (pWVar15._2).minimumAlignment;
		uVar19 = (ulong)uVar2;
		if (uVar19 != 0) {
			piVar20 = &((pWVar15._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
					pVVar9 = pWVar15.vtable + (*piVar20 + 9);
					goto LAB_0279c80c;
				}
				uVar19 = uVar19 - 1;
				piVar20 = piVar20 + 4;
			} while (uVar19 != 0);
		}
		pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pWVar22,Wardraft_Network_Items_IItemTransport_TypeInfo,9);
		LAB_0279c80c:
		(*pVVar9.methodPtr)(pWVar22,id,0,pVVar9.method);
		fVar27 = UnityEngine_Time.get_realtimeSinceStartup();
		if (20.0 <= fVar27 - this.snapshotAskedAt) {
			return;
		}
		if (this.tombstones == null) {
		LAB_0279c91c:
			ThrowNullReferenceException();
		}
		iVar7 = System_Collections_Generic_Dictionary<int,_float>.get_Count(this.tombstones,  Method_System_Collections_Generic_Dictionary<int,_float>_get_Count__);
		if (0x200 < iVar7) {
			if (this.tombstones == null) goto LAB_0279c91c;
			System_Collections_Generic_Dictionary<int,_float>.Clear(this.tombstones,  Method_System_Collections_Generic_Dictionary<int,_float>_Clear__);
		}
		pSVar10 = this.tombstones;
		if (pSVar10 == null) goto LAB_0279c91c;
		lVar13 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__ + 0x20) + 0xc0) + 0x100);
		pSVar10._version = pSVar10._version + 1;
		iStack_64 = id;
		if (pSVar10._buckets == null) {
			FUN_042624b4(pSVar10,0,*(undefined8 *)(*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 0x10));
		}
		pSVar23 = pSVar10._comparer;
		pSVar25 = pSVar10._entries;
		if (pSVar23 == null) {
			uVar8 = FUN_04b4d098(&iStack_64, *(undefined8 *)(*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 0x178));
		}
		else {
			pIVar12 = *(Il2CppClass **)(*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 8);
			if (((pIVar12._2).field_0x6d & 1) == 0) {
				pIVar12 = func_0x025e34b4(pIVar12);
			}
			pSVar16 = pSVar23.klass;
			uVar3._0_1_ = (pSVar16._2).rank;
			uVar3._1_1_ = (pSVar16._2).minimumAlignment;
			uVar19 = (ulong)uVar3;
			if (uVar19 != 0) {
				piVar20 = &((pSVar16._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == pIVar12) {
						pVVar9 = pSVar16.vtable + (*piVar20 + 1);
						goto LAB_04262688;
					}
					uVar19 = uVar19 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar19 != 0);
			}
			pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pSVar23,pIVar12,1);
		LAB_04262688:
			uVar8 = (*pVVar9.methodPtr)(pSVar23,id,pVVar9.method);
		}
		pSVar17 = pSVar10._buckets;
		if (pSVar17 == null) goto LAB_042629dc;
		uVar24 = (uint)pSVar17.Length;
		uVar8 = uVar8 & 0x7fffffff;
		iVar7 = 0;
		if (uVar24 != 0) {
			iVar7 = (int)uVar8 / (int)uVar24;
		}
		uVar14 = uVar8 - iVar7 * uVar24;
		if (uVar14 < uVar24) {
			piVar20 = pSVar17.m_Items + uVar14;
			uVar24 = *piVar20 - 1;
			if (pSVar23 == null) {
				if (pSVar25 == null) goto LAB_042629dc;
				uVar18 = pSVar25.Length;
				uVar14 = (uint)uVar18;
				if (uVar24 < uVar14) {
					iVar7 = 0;
					do {
						uVar14 = (uint)uVar18;
						lVar26 = (long)(int)uVar24;
						if ((&pSVar25[0].hashCode)[(long)(int)uVar24 * 4] == uVar8) {
							plVar11 = (long *)func_0x030c64b0(*(undefined8 *) (*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 0x18));
							if ((uint)pSVar25.Length <= uVar24) goto LAB_042629d8;
							if (plVar11 == (long *)0x0) goto LAB_042629dc;
							uVar19 = (**(code **)(*plVar11 + 0x1b8)) (plVar11,*(undefined4 *)(&pSVar25[0].key + lVar26 * 2), iStack_64,*(undefined8 *)(*plVar11 + 0x1c0));
							if ((uVar19 & 1) != 0) {
								if (uVar24 < (uint)pSVar25.Length) goto LAB_04262994;
								goto LAB_042629d8;
							}
							uVar14 = (uint)pSVar25.Length;
						}
						if (uVar14 <= uVar24) goto LAB_042629d8;
						uVar24 = (&pSVar25[0].next)[lVar26 * 4];
						if ((int)uVar14 <= iVar7) {
							FUN_04b72008(0);
						}
						uVar18 = pSVar25.Length;
						iVar7 = iVar7 + 1;
						uVar14 = (uint)uVar18;
					} while (uVar24 < uVar14);
				}
			}
			else {
				if (pSVar25 == null) goto LAB_042629dc;
				uVar18 = pSVar25.Length;
				uVar14 = (uint)uVar18;
				if (uVar24 < uVar14) {
					iVar7 = 0;
					do {
						iVar6 = iStack_64;
						uVar14 = (uint)uVar18;
						lVar26 = (long)(int)uVar24;
						if ((&pSVar25[0].hashCode)[(long)(int)uVar24 * 4] == uVar8) {
							pIVar12 = *(Il2CppClass **)(*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 8);
							uVar1 = *(undefined4 *)(&pSVar25[0].key + lVar26 * 2);
							if (((pIVar12._2).field_0x6d & 1) == 0) {
								pIVar12 = func_0x025e34b4(pIVar12);
							}
							pSVar16 = pSVar23.klass;
							uVar4._0_1_ = (pSVar16._2).rank;
							uVar4._1_1_ = (pSVar16._2).minimumAlignment;
							uVar19 = (ulong)uVar4;
							if (uVar19 != 0) {
								piVar21 = &((pSVar16._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == pIVar12)
									{
										pVVar9 = pSVar16.vtable + *piVar21;
										goto LAB_04262764;
									}
									uVar19 = uVar19 - 1;
									piVar21 = piVar21 + 4;
								} while (uVar19 != 0);
							}
							pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pSVar23,pIVar12,0);
		LAB_04262764:
							uVar19 = (*pVVar9.methodPtr)(pSVar23,uVar1,iVar6,pVVar9.method);
							if ((uVar19 & 1) != 0) {
								if (uVar24 < (uint)pSVar25.Length) {
		LAB_04262994:
									*(float *)((long)&pSVar25[0].key + lVar26 * 0x10 + 4) = fVar27;
									return;
								}
								goto LAB_042629d8;
							}
							uVar14 = (uint)pSVar25.Length;
						}
						if (uVar14 <= uVar24) goto LAB_042629d8;
						uVar24 = (&pSVar25[0].next)[lVar26 * 4];
						if ((int)uVar14 <= iVar7) {
							FUN_04b72008(0);
						}
						uVar18 = pSVar25.Length;
						iVar7 = iVar7 + 1;
						uVar14 = (uint)uVar18;
					} while (uVar24 < uVar14);
				}
			}
			if (pSVar10._freeCount < 1) {
				uVar24 = pSVar10._count;
				if (uVar24 == uVar14) {
					FUN_04262d78(pSVar10,*(undefined8 *)(*(long *)(*(long *)(lVar13 + 0x20) + 0xc0) + 0x1a0));
					pSVar17 = pSVar10._buckets;
					pSVar10._count = uVar24 + 1;
					if (pSVar17 == null) goto LAB_042629dc;
					uVar14 = (uint)pSVar17.Length;
					iVar7 = 0;
					if (uVar14 != 0) {
						iVar7 = (int)uVar8 / (int)uVar14;
					}
					uVar5 = uVar8 - iVar7 * uVar14;
					if (uVar14 <= uVar5) goto LAB_042629d8;
					pSVar25 = pSVar10._entries;
					piVar20 = pSVar17.m_Items + uVar5;
				}
				else {
					pSVar25 = pSVar10._entries;
					pSVar10._count = uVar24 + 1;
				}
				if (pSVar25 == null) {
		LAB_042629dc:
					ThrowNullReferenceException();
				}
				if ((uint)pSVar25.Length <= uVar24) goto LAB_042629d8;
				lVar13 = (long)(int)uVar24;
			}
			else {
				pSVar10._freeCount = pSVar10._freeCount + -1;
				uVar24 = pSVar10._freeList;
				if ((uint)pSVar25.Length <= uVar24) goto LAB_042629d8;
				lVar13 = (long)(int)uVar24;
				pSVar10._freeList = (&pSVar25[0].next)[lVar13 * 4];
			}
			(&pSVar25[0].hashCode)[lVar13 * 4] = uVar8;
			(&pSVar25[0].next)[lVar13 * 4] = *piVar20 + -1;
			*(float *)((long)&pSVar25[0].key + lVar13 * 0x10 + 4) = fVar27;
			*(int *)(&pSVar25[0].key + lVar13 * 2) = iStack_64;
			*piVar20 = uVar24 + 1;
			return;
		}
		LAB_042629d8:
		ThrowIndexOutOfRangeException();
	}

	private void MarkGone(int id)
	{
		undefined4 uVar1;
		ushort uVar2;
		ushort uVar3;
		uint uVar4;
		int iVar5;
		int iVar6;
		uint uVar7;
		System_Collections_Generic_Dictionary_int__float__o *pSVar8;
		VirtualInvokeData *pVVar9;
		long *plVar10;
		Il2CppClass *pIVar11;
		long lVar12;
		uint uVar13;
		System_Collections_Generic_IEqualityComparer_TKey__c *pSVar14;
		System_Int32_array *pSVar15;
		ulonglong uVar16;
		ulong uVar17;
		int *piVar18;
		int *piVar19;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSVar20;
		uint uVar21;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar22;
		long lVar23;
		float fVar24;
		int iStack_64;

		fVar24 = UnityEngine_Time.get_realtimeSinceStartup();
		if (20.0 <= fVar24 - this.snapshotAskedAt) {
			return;
		}
		if (this.tombstones == null) {
		LAB_0279c91c:
			ThrowNullReferenceException();
		}
		iVar6 = System_Collections_Generic_Dictionary<int,_float>.get_Count(this.tombstones,  Method_System_Collections_Generic_Dictionary<int,_float>_get_Count__);
		if (0x200 < iVar6) {
			if (this.tombstones == null) goto LAB_0279c91c;
			System_Collections_Generic_Dictionary<int,_float>.Clear(this.tombstones,  Method_System_Collections_Generic_Dictionary<int,_float>_Clear__);
		}
		pSVar8 = this.tombstones;
		if (pSVar8 == null) goto LAB_0279c91c;
		lVar12 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__ + 0x20) + 0xc0) + 0x100);
		pSVar8._version = pSVar8._version + 1;
		iStack_64 = id;
		if (pSVar8._buckets == null) {
			FUN_042624b4(pSVar8,0,*(undefined8 *)(*(long *)(*(long *)(lVar12 + 0x20) + 0xc0) + 0x10));
		}
		pSVar20 = pSVar8._comparer;
		pSVar22 = pSVar8._entries;
		if (pSVar20 == null) {
			uVar7 = FUN_04b4d098(&iStack_64, *(undefined8 *)(*(long *)(*(long *)(lVar12 + 0x20) + 0xc0) + 0x178));
		}
		else {
			pIVar11 = *(Il2CppClass **)(*(long *)(*(long *)(lVar12 + 0x20) + 0xc0) + 8);
			if (((pIVar11._2).field_0x6d & 1) == 0) {
				pIVar11 = func_0x025e34b4(pIVar11);
			}
			pSVar14 = pSVar20.klass;
			uVar2._0_1_ = (pSVar14._2).rank;
			uVar2._1_1_ = (pSVar14._2).minimumAlignment;
			uVar17 = (ulong)uVar2;
			if (uVar17 != 0) {
				piVar18 = &((pSVar14._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == pIVar11) {
						pVVar9 = pSVar14.vtable + (*piVar18 + 1);
						goto LAB_04262688;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pSVar20,pIVar11,1);
		LAB_04262688:
			uVar7 = (*pVVar9.methodPtr)(pSVar20,id,pVVar9.method);
		}
		pSVar15 = pSVar8._buckets;
		if (pSVar15 == null) goto LAB_042629dc;
		uVar21 = (uint)pSVar15.Length;
		uVar7 = uVar7 & 0x7fffffff;
		iVar6 = 0;
		if (uVar21 != 0) {
			iVar6 = (int)uVar7 / (int)uVar21;
		}
		uVar13 = uVar7 - iVar6 * uVar21;
		if (uVar13 < uVar21) {
			piVar18 = pSVar15.m_Items + uVar13;
			uVar21 = *piVar18 - 1;
			if (pSVar20 == null) {
				if (pSVar22 == null) goto LAB_042629dc;
				uVar16 = pSVar22.Length;
				uVar13 = (uint)uVar16;
				if (uVar21 < uVar13) {
					iVar6 = 0;
					do {
						uVar13 = (uint)uVar16;
						lVar23 = (long)(int)uVar21;
						if ((&pSVar22[0].hashCode)[(long)(int)uVar21 * 4] == uVar7) {
							plVar10 = (long *)func_0x030c64b0(*(undefined8 *) (*(long *)(*(long *)(lVar12 + 0x20) + 0xc0) + 0x18));
							if ((uint)pSVar22.Length <= uVar21) goto LAB_042629d8;
							if (plVar10 == (long *)0x0) goto LAB_042629dc;
							uVar17 = (**(code **)(*plVar10 + 0x1b8)) (plVar10,*(undefined4 *)(&pSVar22[0].key + lVar23 * 2), iStack_64,*(undefined8 *)(*plVar10 + 0x1c0));
							if ((uVar17 & 1) != 0) {
								if (uVar21 < (uint)pSVar22.Length) goto LAB_04262994;
								goto LAB_042629d8;
							}
							uVar13 = (uint)pSVar22.Length;
						}
						if (uVar13 <= uVar21) goto LAB_042629d8;
						uVar21 = (&pSVar22[0].next)[lVar23 * 4];
						if ((int)uVar13 <= iVar6) {
							FUN_04b72008(0);
						}
						uVar16 = pSVar22.Length;
						iVar6 = iVar6 + 1;
						uVar13 = (uint)uVar16;
					} while (uVar21 < uVar13);
				}
			}
			else {
				if (pSVar22 == null) goto LAB_042629dc;
				uVar16 = pSVar22.Length;
				uVar13 = (uint)uVar16;
				if (uVar21 < uVar13) {
					iVar6 = 0;
					do {
						iVar5 = iStack_64;
						uVar13 = (uint)uVar16;
						lVar23 = (long)(int)uVar21;
						if ((&pSVar22[0].hashCode)[(long)(int)uVar21 * 4] == uVar7) {
							pIVar11 = *(Il2CppClass **)(*(long *)(*(long *)(lVar12 + 0x20) + 0xc0) + 8);
							uVar1 = *(undefined4 *)(&pSVar22[0].key + lVar23 * 2);
							if (((pIVar11._2).field_0x6d & 1) == 0) {
								pIVar11 = func_0x025e34b4(pIVar11);
							}
							pSVar14 = pSVar20.klass;
							uVar3._0_1_ = (pSVar14._2).rank;
							uVar3._1_1_ = (pSVar14._2).minimumAlignment;
							uVar17 = (ulong)uVar3;
							if (uVar17 != 0) {
								piVar19 = &((pSVar14._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == pIVar11)
									{
										pVVar9 = pSVar14.vtable + *piVar19;
										goto LAB_04262764;
									}
									uVar17 = uVar17 - 1;
									piVar19 = piVar19 + 4;
								} while (uVar17 != 0);
							}
							pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pSVar20,pIVar11,0);
		LAB_04262764:
							uVar17 = (*pVVar9.methodPtr)(pSVar20,uVar1,iVar5,pVVar9.method);
							if ((uVar17 & 1) != 0) {
								if (uVar21 < (uint)pSVar22.Length) {
		LAB_04262994:
									*(float *)((long)&pSVar22[0].key + lVar23 * 0x10 + 4) = fVar24;
									return;
								}
								goto LAB_042629d8;
							}
							uVar13 = (uint)pSVar22.Length;
						}
						if (uVar13 <= uVar21) goto LAB_042629d8;
						uVar21 = (&pSVar22[0].next)[lVar23 * 4];
						if ((int)uVar13 <= iVar6) {
							FUN_04b72008(0);
						}
						uVar16 = pSVar22.Length;
						iVar6 = iVar6 + 1;
						uVar13 = (uint)uVar16;
					} while (uVar21 < uVar13);
				}
			}
			if (pSVar8._freeCount < 1) {
				uVar21 = pSVar8._count;
				if (uVar21 == uVar13) {
					FUN_04262d78(pSVar8,*(undefined8 *)(*(long *)(*(long *)(lVar12 + 0x20) + 0xc0) + 0x1a0));
					pSVar15 = pSVar8._buckets;
					pSVar8._count = uVar21 + 1;
					if (pSVar15 == null) goto LAB_042629dc;
					uVar13 = (uint)pSVar15.Length;
					iVar6 = 0;
					if (uVar13 != 0) {
						iVar6 = (int)uVar7 / (int)uVar13;
					}
					uVar4 = uVar7 - iVar6 * uVar13;
					if (uVar13 <= uVar4) goto LAB_042629d8;
					pSVar22 = pSVar8._entries;
					piVar18 = pSVar15.m_Items + uVar4;
				}
				else {
					pSVar22 = pSVar8._entries;
					pSVar8._count = uVar21 + 1;
				}
				if (pSVar22 == null) {
		LAB_042629dc:
					ThrowNullReferenceException();
				}
				if ((uint)pSVar22.Length <= uVar21) goto LAB_042629d8;
				lVar12 = (long)(int)uVar21;
			}
			else {
				pSVar8._freeCount = pSVar8._freeCount + -1;
				uVar21 = pSVar8._freeList;
				if ((uint)pSVar22.Length <= uVar21) goto LAB_042629d8;
				lVar12 = (long)(int)uVar21;
				pSVar8._freeList = (&pSVar22[0].next)[lVar12 * 4];
			}
			(&pSVar22[0].hashCode)[lVar12 * 4] = uVar7;
			(&pSVar22[0].next)[lVar12 * 4] = *piVar18 + -1;
			*(float *)((long)&pSVar22[0].key + lVar12 * 0x10 + 4) = fVar24;
			*(int *)(&pSVar22[0].key + lVar12 * 2) = iStack_64;
			*piVar18 = uVar21 + 1;
			return;
		}
		LAB_042629d8:
		ThrowIndexOutOfRangeException();
	}

	private void ForwardDespawn(int id, int prefab, int sender)
	{
		byte v;
		bool bVar1;
		int iVar2;
		int iVar3;
		System_Collections_Generic_List_KeyValuePair_int__float___o *__this_00;
		System_Collections_Generic_KeyValuePair_int__float__o SVar4;
		Wardraft_Network_Items_NetWriter_o *__this_01;
		System_Byte_array *payload;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x5;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar5;
		int iVar6;
		float fVar7;
		float fStack_74;

		fStack_74 = 0.0;
		if (this.onBehalfIds != null) {
			iVar2 = System_Collections_Generic_Dictionary<int,_float>.get_Count(this.onBehalfIds,  Method_System_Collections_Generic_Dictionary<int,_float>_get_Count__);
			if (iVar2 == 0) {
				return;
			}
			if (this.onBehalfIds != null) {
				bVar1 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.onBehalfIds,id,&fStack_74,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
				if (!bVar1) {
					return;
				}
				if (this.onBehalfIds != null) {
					System_Collections_Generic_Dictionary<int,_float>.Remove(this.onBehalfIds,id,  Method_System_Collections_Generic_Dictionary<int,_float>_Remove__);
					fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
					if (15.0 < fVar7 - fStack_74) {
						return;
					}
					__this_00 = this.recentAnswered;
					if (__this_00 != null) {
						iVar2 = prefab;
						if (0xfe < prefab) {
							iVar2 = -1;
						}
						v = (byte)iVar2;
						iVar2 = 0;
						if (prefab < 0) {
							v = 0xff;
						}
						do {
							if (__this_00._size <= iVar2) {
								return;
							}
							SVar4 = System_Collections_Generic_List<KeyValuePair<int,_float>>.get_Item(__this_00,iVar2,  Method_System_Collections_Generic_List<KeyValuePair<int,_float>>_get_Item__);
							iVar6 = SVar4.key;
							if ((iVar6 != sender) && (iVar3 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00), iVar3 != iVar6)) {
								if (this.recentAnswered == null) break;
								method_02 = Method_System_Collections_Generic_List<KeyValuePair<int,_float>>_get_Item__;
								SVar4 = System_Collections_Generic_List<KeyValuePair<int,_float>>.get_Item(this.recentAnswered,iVar2,  Method_System_Collections_Generic_List<KeyValuePair<int,_float>>_get_Item__);
								if (fVar7 - SVar4.value <= 15.0) {
									__this_01 = this.spawnWriter;
									if (__this_01 == null) break;
									__this_01._Length_k__BackingField = 0;
									Wardraft_Network_Items_NetWriter.ItemId(__this_01,id,method_02);
									if (this.spawnWriter == null) break;
									Wardraft_Network_Items_NetWriter.Byte(this.spawnWriter,v,method_02);
									if (this.spawnWriter == null) break;
									payload = Wardraft_Network_Items_NetWriter.ToArray(this.spawnWriter,method_01);
									Wardraft_Network_Items_ItemNetwork.Send(this,0x9f,payload,true,iVar6,in_x5);
									pWVar5 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
									iVar6 = pWVar5._DespawnsForwarded_k__BackingField;
									if (cRam0000000005e096a5 == '\0') {
										func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
										cRam0000000005e096a5 = '\x01';
										pWVar5 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
									}
									pWVar5._DespawnsForwarded_k__BackingField = iVar6 + 1;
								}
							}
							__this_00 = this.recentAnswered;
							iVar2 = iVar2 + 1;
						} while (__this_00 != null);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_DespawnMismatches()
	{
		return Wardraft_Network_Items_ItemNetwork. _DespawnMismatches_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_DespawnMismatches(int value)
	{
		Wardraft_Network_Items_ItemNetwork._DespawnMismatches_k__BackingField = value;
		return;
	}

	private void ReadDespawn(ref NetReader r, int sender = 0)
	{
		byte bVar1;
		bool bVar2;
		int id;
		int iVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		UnityEngine_Transform_o *__this_00;
		System_Object_array *args;
		long lVar4;
		Il2CppObject *pIVar5;
		undefined8 uVar6;
		Wardraft_Network_Items_NetReader_o *extraout_x1;
		Wardraft_Network_Items_NetReader_o *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar7;
		MethodInfo *in_x4;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar8;
		System_String_o *pSVar9;
		UnityEngine_Vector3_o at;
		undefined4 uStack_74;
		undefined4 uStack_70;
		uint uStack_6c;
		int iStack_68;
		int iStack_64;
		long lStack_58;
		uint prefab;

		pMVar7 = (ulong)(uint)sender;
		method_00 = r;
		lStack_58 = 0;
		id = Wardraft_Network_Items_NetReader.ItemId(r,method_00);
		if (r.data == null) goto LAB_02797f80;
		if (r.position < (int)r.data.Length) {
			bVar1 = Wardraft_Network_Items_NetReader.Byte(r,method_01);
			prefab = (uint)bVar1;
		}
		else {
			prefab = 0xff;
		}
		if (r.failed != false) {
			return;
		}
		item = Wardraft_Network_Items_ItemNetwork.Find(this,id,pMVar7);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar7 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(item,null);
		if (bVar2) {
			if (this.runtime == null) goto LAB_02797f80;
			pMVar7 = &lStack_58;
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime,id, (Il2CppObject **)pMVar7,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if ((prefab != 0xff) && (bVar2)) {
				if (lStack_58 == 0) goto LAB_02797f80;
				if (*(uint *)(lStack_58 + 0x14) != prefab) {
					pWVar8 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					iVar3 = pWVar8._DespawnMismatches_k__BackingField;
					if (cRam0000000005e096a7 == '\0') {
						func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
						cRam0000000005e096a7 = '\x01';
						pWVar8 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					}
					pWVar8._DespawnMismatches_k__BackingField = iVar3 + 1;
					args = func_0x02600adc(object___TypeInfo,6);
					if (args != null) {
						pSVar9 = this.Name;
						if ((pSVar9 != null) && (lVar4 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar4 == 0))
						{
		LAB_02797f88:
							uVar6 = func_0x02600cac();
							FUN_02600b5c(uVar6,0);
						}
						if ((int)args.Length != 0) {
							args[0] = pSVar9;
							func_0x026009b8(args.m_Items,pSVar9);
							iStack_64 = id;
							pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_64);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02797f88;
							if (1 < (uint)args.Length) {
								args[1] = pIVar5;
								func_0x026009b8(args.m_Items + 1,pIVar5);
								iStack_68 = sender;
								pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_68);
								if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02797f88;
								if (2 < (uint)args.Length) {
									args[2] = pIVar5;
									func_0x026009b8(args.m_Items + 2,pIVar5);
									uStack_6c = prefab;
									pIVar5 = func_0x02600b74(int_TypeInfo,&uStack_6c);
									if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02797f88;
									if (3 < (uint)args.Length) {
										args[3] = pIVar5;
										func_0x026009b8(args.m_Items + 3,pIVar5);
										if (lStack_58 == 0) goto LAB_02797f80;
										uStack_70 = *(undefined4 *)(lStack_58 + 0x14);
										pIVar5 = func_0x02600b74(int_TypeInfo,&uStack_70);
										if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02797f88;
										if (4 < (uint)args.Length) {
											args[4] = pIVar5;
											func_0x026009b8(args.m_Items + 4,pIVar5);
											if (lStack_58 == 0) goto LAB_02797f80;
											uStack_74 = *(undefined4 *)(lStack_58 + 0x18);
											pIVar5 = func_0x02600b74(int_TypeInfo,&uStack_74);
											if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02797f88;
											if (5 < (uint)args.Length) {
												args[5] = pIVar5;
												func_0x026009b8(args.m_Items + 5,pIVar5);
												pSVar9 = System_String.Format("[{0}] despawn of id {1} from actor {2} names prefab {3}, here it is prefab {4} (owner {5}): ignored.",args);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.LogError(pSVar9);
												return;
											}
										}
									}
								}
							}
						}
						ThrowIndexOutOfRangeException();
					}
					goto LAB_02797f80;
				}
			}
		}
		Wardraft_Network_Items_ItemNetwork.MarkGone(this,id,pMVar7);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(item,null);
		if (bVar2) {
			if (this.runtime == null) goto LAB_02797f80;
			pMVar7 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__;
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(this.runtime,id,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__);
			if (bVar2) {
				iVar3 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(this,item,pMVar7);
				if (iVar3 != 900) {
		LAB_02797c68:
					Wardraft_Network_Items_ItemNetwork.DestroyLocal(this,item,pMVar7);
					Wardraft_Network_Items_ItemNetwork.ForwardDespawn(this,id,prefab,sender,in_x4);
					return;
				}
				if (item != null) {
					iVar3 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(item);
					if ((iVar3 != 0) && (bVar2 = Wardraft_Network_Items_NetworkedGrabbable.get_StowedByOther(item), !bVar2)) {
						__this_00 = UnityEngine_Component.get_transform(item);
						if (__this_00 == null) goto LAB_02797f80;
						at = UnityEngine_Transform.get_position(__this_00);
						if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_Items_NetworkedGrabbable.RaiseRemotePouchPutBack(at);
					}
					goto LAB_02797c68;
				}
				goto LAB_02797f80;
			}
		}
		if (this.runtime != null) {
			System_Collections_Generic_Dictionary<int,_object>.Remove(this.runtime,id,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_Remove__);
			if (this.pendingSnapshots != null) {
				System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.Remove(this.pendingSnapshots,id,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_Remove__);
				if (this.pendingHolds != null) {
					System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.Remove(this.pendingHolds,id,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_Remove__);
					return;
				}
			}
		}
		LAB_02797f80:
		ThrowNullReferenceException();
	}

	private void DestroyLocal(NetworkedGrabbable item)
	{
		int key;
		bool bVar1;
		Wardraft_Weapons_Magazine_o *pWVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Object_o *obj;
		MethodInfo *method_00;
		Wardraft_Weapons_Gun_o *pWVar3;
		System_Action_int__o *pSVar4;
		Wardraft_Interaction_Grabbable_o *__this_01;
		Wardraft_Network_Items_NetworkedMagazine_o *x;
		Wardraft_Weapons_MagazineWell_o *pWVar5;
		Wardraft_Network_Items_NetworkedGun_o *x_00;
		System_Collections_Generic_Dictionary_int__float__o *__this_02;
		float value;

		if (item != null) {
			key = item.itemId;
			this._ApplyingSpawn_k__BackingField = true;
			__this_01 = item._Grabbable_k__BackingField;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_01);
			if (bVar1) {
				item.suppressRelease = true;
				Wardraft_Interaction_Grabbable.ForceRelease(__this_01);
				item.suppressRelease = false;
			}
			x = item._Mag_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				pWVar2 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(item._Mag_k__BackingField);
				pWVar5 = pWVar2._InsertedInto_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
				if (bVar1) {
					pWVar2 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(item._Mag_k__BackingField);
					pWVar5 = pWVar2._InsertedInto_k__BackingField;
					Wardraft_Weapons_MagazineWell.Eject(pWVar5,UnityEngine_Vector3.zeroVector);
				}
			}
			x_00 = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				pWVar3 = item._Gun_k__BackingField.gun;
				pWVar5 = pWVar3.magazineWell;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
				if (bVar1) {
					pWVar3 = item._Gun_k__BackingField.gun;
					pWVar5 = pWVar3.magazineWell;
					pWVar2 = pWVar5._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
					if (bVar1) {
						pWVar3 = item._Gun_k__BackingField.gun;
						pWVar5 = pWVar3.magazineWell;
						Wardraft_Weapons_MagazineWell.Eject(pWVar5,UnityEngine_Vector3.zeroVector);
					}
				}
			}
			this._ApplyingSpawn_k__BackingField = false;
			Wardraft_Network_Items_ItemNetwork.Unregister(this,item,method_00);
			__this_02 = this.freedAt;
			value = UnityEngine_Time.get_time();
			if (__this_02 != null) {
				System_Collections_Generic_Dictionary<int,_float>.set_Item(__this_02,key,value,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
				if (this.runtime != null) {
					System_Collections_Generic_Dictionary<int,_object>.Remove(this.runtime,key,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_Remove__);
					if (this.pendingSnapshots != null) {
						System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.Remove(this.pendingSnapshots,key,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_Remove__);
						if (this.pendingHolds != null) {
							System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.Remove(this.pendingHolds,key,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_Remove__);
							__this_00 = UnityEngine_Component.get_gameObject(item);
							if (__this_00 != null) {
								UnityEngine_GameObject.SetActive(__this_00,false);
								obj =  UnityEngine_Component.get_gameObject(item);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								UnityEngine_Object.Destroy(obj);
								pSVar4 = this.RuntimeItemDespawned;
								if (pSVar4 != null) {
									(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,key,pSVar4.method);
									return;
								}
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void DestroyAllRuntimeItems()
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *collection;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		MethodInfo *method_00;
		System_Collections_Generic_List_KeyValuePair_int__int___o *pSVar2;
		System_Collections_Generic_List_KeyValuePair_int__float___o *pSVar3;
		System_Collections_Generic_List_int__o *__this_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		undefined1 auStack_70 [16];
		Il2CppObject *pIStack_60;

		auStack_70._0_8_ = 0x0;
		auStack_70._8_4_ = 0;
		auStack_70._12_4_ = 0;
		pIStack_60 = 0x0;
		__this_00 = this.scratchIds;
		if (__this_00 != null) {
			__this_00._size = 0;
			__this_00._version = __this_00._version + 1;
			if (this.runtime != null) {
				collection = System_Collections_Generic_Dictionary<int,_object>.get_Keys( this.runtime,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Keys__);
				method_00 = Method_System_Collections_Generic_List<int>_AddRange__;
				System_Collections_Generic_List<int>.AddRange(__this_00,collection, Method_System_Collections_Generic_List<int>_AddRange__);
				if (this.scratchIds != null) {
					System_Collections_Generic_List<int>.GetEnumerator(&SStack_88,this.scratchIds, Method_System_Collections_Generic_List<int>_GetEnumerator__);
					auStack_70._8_4_ = SStack_88._index;
					auStack_70._12_4_ = SStack_88._version;
					auStack_70._0_8_ = SStack_88._list;
					pIStack_60 = SStack_88._current;
					while (bVar1 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_70,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar1) {
						item = Wardraft_Network_Items_ItemNetwork.Find(this,(int)pIStack_60,method_00);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(item,null);
						if (bVar1) {
							Wardraft_Network_Items_ItemNetwork.DestroyLocal(this,item,method_00);
						}
					}
					System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_70,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
					if (this.runtime != null) {
						System_Collections_Generic_Dictionary<int,_object>.Clear(this.runtime,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_Clear__);
						if (this.pendingSnapshots != null) {
							System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.Clear(this.pendingSnapshots,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_Clear__);
							if (this.pendingHolds != null) {
								System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.Clear(this.pendingHolds,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_Clear__);
								if (this.outSpawns != null) {
									this.outSpawns._Length_k__BackingField = 0;
									pSVar2 = this.outHolders;
									if (pSVar2 != null) {
										pSVar2._size = 0;
										pSVar2._version = pSVar2._version + 1;
										if (this.tombstones != null) {
											System_Collections_Generic_Dictionary<int,_float>.Clear(this.tombstones,  Method_System_Collections_Generic_Dictionary<int,_float>_Clear__);
											if (this.onBehalfIds != null) {
												System_Collections_Generic_Dictionary<int,_float>.Clear(this.onBehalfIds,  Method_System_Collections_Generic_Dictionary<int,_float>_Clear__);
												pSVar3 = this.recentAnswered;
												if (pSVar3 !=  0x0) {
													pSVar3._size = 0;
													pSVar3._version = pSVar3._version + 1;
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
		ThrowNullReferenceException();
	}

	public void SetExpiry(NetworkedGrabbable item, float seconds)
	{
		int iVar1;
		ushort uVar2;
		Il2CppObject *pIVar3;
		Il2CppObject *pIVar4;
		bool bVar5;
		int iVar6;
		VirtualInvokeData *pVVar7;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		System_Byte_array *payload;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		Wardraft_Network_Items_IItemTransport_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Network_Items_IItemTransport_o *pWVar11;
		float fVar12;
		double dVar13;
		double dVar14;
		Il2CppObject *pIStack_50;
		double dStack_48;

		method_01 = &pIStack_50;
		pIStack_50 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(item,null);
		if (bVar5) {
			return;
		}
		if ((item == null) || (this.runtime == null)) goto LAB_0279ceac;
		bVar5 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item.itemId,&pIStack_50,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
		pIVar3 = pIStack_50;
		if (!bVar5) {
			return;
		}
		if (pIStack_50 == null) goto LAB_0279ceac;
		*(undefined1 *)&pIStack_50[2].klass = 1;
		fVar12 = UnityEngine_Time.get_time();
		pIVar4 = pIStack_50;
		*(float *)&pIVar3[2].monitor = fVar12 + seconds;
		if (this._Active_k__BackingField == false) {
			return;
		}
		pWVar11 = this._Transport_k__BackingField;
		if (pWVar11 == null) goto LAB_0279ceac;
		pWVar8 = pWVar11.klass;
		uVar2._0_1_ = (pWVar8._2).rank;
		uVar2._1_1_ = (pWVar8._2).minimumAlignment;
		uVar9 = (ulong)uVar2;
		if (uVar9 != 0) {
			piVar10 = &((pWVar8._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
					pVVar7 = pWVar8.vtable + (*piVar10 + 5);
					goto LAB_0279cd60;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		method_01 = 0x5;
		pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pWVar11);
		LAB_0279cd60:
		iVar6 = (*pVVar7.methodPtr)(pWVar11,pVVar7.method);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar14 = (double)(seconds * 1000.0);
		dVar13 = (double)func_0x05699b50(dVar14,&dStack_48);
		if (0.0 <= seconds * 1000.0) {
			if (dVar13 == 0.5) {
				dVar13 = 1.0;
				goto LAB_0279cdf8;
			}
			dStack_48 = (double)(long)(dVar14 + 0.5);
		}
		else if (dVar13 == -0.5) {
			dVar13 = -1.0;
		LAB_0279cdf8:
			if (((long)dStack_48 & 1U) != 0) {
				dStack_48 = dStack_48 + dVar13;
			}
		}
		else {
			dStack_48 = (double)(long)(dVar14 + -0.5);
		}
		if (pIVar4 != null) {
			iVar1 = -0x80000000;
			if (dStack_48 != INFINITY) {
				iVar1 = (int)dStack_48;
			}
			*(int *)((long)&pIVar4[2].klass + 4) = iVar1 + iVar6;
			__this_00 = this.spawnWriter;
			if (__this_00 != null) {
				__this_00._Length_k__BackingField = 0;
				Wardraft_Network_Items_NetWriter.ItemId(__this_00,item.itemId,method_01);
				if ((pIStack_50 != null) && (this.spawnWriter != null)) {
					Wardraft_Network_Items_NetWriter.Int(this.spawnWriter,*(int *)((long)&pIStack_50[2].klass + 4),method_01);
					if (this.spawnWriter != null) {
						payload = Wardraft_Network_Items_NetWriter.ToArray(this.spawnWriter,method_00);
						Wardraft_Network_Items_ItemNetwork.Send(this,0xa0,payload,true,0,in_x5);
						return;
					}
				}
			}
		}
		LAB_0279ceac:
		ThrowNullReferenceException();
	}

	private void ReadExpire(ref NetReader r)
	{
		bool bVar1;
		int key;
		int iVar2;
		Wardraft_Network_Items_NetReader_o *extraout_x1;
		Wardraft_Network_Items_NetReader_o *method_00;
		MethodInfo *method_01;
		Il2CppObject *pIStack_28;

		method_00 = r;
		pIStack_28 = 0x0;
		key = Wardraft_Network_Items_NetReader.ItemId(r,method_00);
		iVar2 = Wardraft_Network_Items_NetReader.Int(r,method_01);
		if (r.failed == false) {
			if (this.runtime == null) {
		LAB_02798034:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime,key, &pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_02798034;
				*(undefined1 *)&pIStack_28[2].klass = 1;
				*(int *)((long)&pIStack_28[2].klass + 4) = iVar2;
			}
		}
		return;
	}

	private void OnSomeoneGrabbed(NetworkedGrabbable item)
	{
		bool bVar1;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (bVar1) {
			return;
		}
		if ((item != null) && (this.runtime != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.runtime, item.itemId,&pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
			if (!bVar1) {
				return;
			}
			if (pIStack_28 != null) {
				*(undefined1 *)&pIStack_28[2].klass = 0;
				if (item._Grabbable_k__BackingField != null) {
					bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
					if (bVar1) {
						return;
					}
					if (item._Grabbable_k__BackingField != null) {
						Wardraft_Interaction_Grabbable.set_HoldStill(item._Grabbable_k__BackingField,false);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void TickExpiry()
	{
		ushort uVar1;
		ushort uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		uint uVar8;
		VirtualInvokeData *pVVar9;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Il2CppObject *pIVar10;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		System_Collections_Generic_List_int__o *pSVar11;
		System_Int32_array *pSVar12;
		Wardraft_Network_Items_IItemTransport_c *pWVar13;
		ulong uVar14;
		int *piVar15;
		Wardraft_Network_Items_IItemTransport_o *pWVar16;
		float now;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_1d8;
		undefined8 uStack_1b0;
		undefined8 uStack_1a8;
		undefined8 uStack_1a0;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_160;
		undefined1 auStack_140 [24];
		Il2CppObject *pIStack_128;
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined1 auStack_100 [16];
		Il2CppObject *pIStack_f0;
		undefined1 auStack_e0 [24];
		Il2CppObject *pIStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;

		uStack_70 = 0;
		auStack_100._0_8_ = 0x0;
		auStack_100._8_4_ = 0;
		auStack_100._12_4_ = 0;
		pIStack_f0 = 0x0;
		SStack_160._dictionary = 0x0;
		SStack_160._index = 0;
		SStack_160._version = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_a8 = 0;
		uStack_b0 = 0;
		uStack_98 = 0;
		uStack_a0 = 0;
		pIStack_c8 = 0x0;
		auStack_e0._16_8_ = 0x0;
		uStack_b8 = 0;
		uStack_c0._0_4_ = 0;
		uStack_c0._4_4_ = 0;
		auStack_e0._8_4_ = 0;
		auStack_e0._12_4_ = 0;
		auStack_e0._0_8_ = 0x0;
		uStack_118 = 0;
		uStack_120._0_4_ = 0;
		uStack_120._4_4_ = 0;
		uStack_108 = 0;
		uStack_110 = 0;
		auStack_140._8_4_ = 0;
		auStack_140._12_4_ = 0;
		auStack_140._0_8_ = 0x0;
		pIStack_128 = 0x0;
		auStack_140._16_8_ = 0x0;
		SStack_160._currentValue = 0x0;
		now = UnityEngine_Time.get_time();
		if (now < this.nextExpiryCheck) {
			return;
		}
		this.nextExpiryCheck = now + 0.25;
		if (this.pendingSnapshots == null) goto LAB_02790804;
		iVar6 = System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.get_Count(this.pendingSnapshots,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_get_Count__);
		if (iVar6 < 1) {
			if (this.pendingHolds == null) goto LAB_02790804;
			iVar6 = System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.get_Count(this.pendingHolds,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_get_Count__);
			if (0 < iVar6) goto LAB_0279019c;
		}
		else {
		LAB_0279019c:
			pSVar11 = this.scratchIds;
			if (pSVar11 == null) goto LAB_02790804;
			pSVar11._size = 0;
			pSVar11._version = pSVar11._version + 1;
			if (this.pendingSnapshots == null) goto LAB_02790804;
			System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.GetEnumerator(&SStack_1d8,this.pendingSnapshots,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_GetEnumerator__);
			in_x2 = 0x78;
			func_0x05699ae0(auStack_e0,&SStack_1d8);
			while (bVar5 = System_Collections_Generic_Dictionary_Enumerator<int,_ItemNetwork_PendingSnapshot>.MoveNext( auStack_e0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ItemNetwork_PendingSnapshot>_MoveNext__), pMVar4 = Method_System_Collections_Generic_List<int>_Add__, bVar5) {
				if (15.0 < now - (float)auStack_e0._20_4_) {
					pSVar11 = this.scratchIds;
					pSVar12 = pSVar11._items;
					pSVar11._version = pSVar11._version + 1;
					uVar8 = pSVar11._size;
					if (uVar8 < (uint)pSVar12.Length) {
						pSVar11._size = uVar8 + 1;
						pSVar12[(int)uVar8] = auStack_e0._16_4_;
					}
					else {
						in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<int>.AddWithResize(pSVar11,auStack_e0._16_4_,in_x2);
					}
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<int,_ItemNetwork_PendingSnapshot>.Dispose(auStack_e0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ItemNetwork_PendingSnapshot>_Dispose__);
			if (this.scratchIds == null) goto LAB_02790804;
			System_Collections_Generic_List<int>.GetEnumerator(&SStack_1d8,this.scratchIds, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_100._8_4_ = SStack_1d8._version;
			auStack_100._12_4_ = SStack_1d8._index;
			auStack_100._0_8_ = SStack_1d8._dictionary;
			pIStack_f0 = SStack_1d8._current.key;
			while (bVar5 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_100,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar5) {
				in_x2 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_Remove__;
				System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.Remove(this.pendingSnapshots,(int)pIStack_f0,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_Remove__);
			}
			System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_100,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
			pSVar11 = this.scratchIds;
			if (pSVar11 == null) goto LAB_02790804;
			pSVar11._size = 0;
			pSVar11._version = pSVar11._version + 1;
			if (this.pendingHolds == null) goto LAB_02790804;
			System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.GetEnumerator(&SStack_1d8,this.pendingHolds,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_GetEnumerator__);
			auStack_140._8_4_ = SStack_1d8._version;
			auStack_140._12_4_ = SStack_1d8._index;
			auStack_140._0_8_ = SStack_1d8._dictionary;
			pIStack_128 = SStack_1d8._current.value;
			auStack_140._16_8_ = SStack_1d8._current.key;
			uStack_118 = uStack_1b0;
			uStack_120._0_4_ = SStack_1d8._getEnumeratorRetType;
			uStack_120._4_4_ = SStack_1d8._36_4_;
			uStack_108 = uStack_1a0;
			uStack_110 = uStack_1a8;
			while (bVar5 = System_Collections_Generic_Dictionary_Enumerator<int,_ItemNetwork_PendingHold>.MoveNext( auStack_140,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ItemNetwork_PendingHold>_MoveNext__), pMVar4 = Method_System_Collections_Generic_List<int>_Add__, bVar5) {
				if (15.0 < now - (float)auStack_140._20_4_) {
					pSVar11 = this.scratchIds;
					pSVar12 = pSVar11._items;
					pSVar11._version = pSVar11._version + 1;
					uVar8 = pSVar11._size;
					if (uVar8 < (uint)pSVar12.Length) {
						pSVar11._size = uVar8 + 1;
						pSVar12[(int)uVar8] = auStack_140._16_4_;
					}
					else {
						in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<int>.AddWithResize(pSVar11,auStack_140._16_4_,in_x2);
					}
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<int,_ItemNetwork_PendingHold>.Dispose(auStack_140,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ItemNetwork_PendingHold>_Dispose__);
			if (this.scratchIds == null) goto LAB_02790804;
			System_Collections_Generic_List<int>.GetEnumerator(&SStack_1d8,this.scratchIds, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_100._8_4_ = SStack_1d8._version;
			auStack_100._12_4_ = SStack_1d8._index;
			auStack_100._0_8_ = SStack_1d8._dictionary;
			pIStack_f0 = SStack_1d8._current.key;
			while (bVar5 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_100,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar5) {
				in_x2 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_Remove__;
				System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.Remove(this.pendingHolds,(int)pIStack_f0,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_Remove__);
			}
			System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_100,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
		}
		if (this._Active_k__BackingField != false) {
			pWVar16 = this._Transport_k__BackingField;
			if (pWVar16 == null) goto LAB_02790804;
			pWVar13 = pWVar16.klass;
			uVar1._0_1_ = (pWVar13._2).rank;
			uVar1._1_1_ = (pWVar13._2).minimumAlignment;
			uVar14 = (ulong)uVar1;
			if (uVar14 != 0) {
				piVar15 = &((pWVar13._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
						pVVar9 = pWVar13.vtable + (*piVar15 + 3);
						goto LAB_027904ac;
					}
					uVar14 = uVar14 - 1;
					piVar15 = piVar15 + 4;
				} while (uVar14 != 0);
			}
			in_x2 = 0x3;
			pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pWVar16);
		LAB_027904ac:
			iVar6 = (*pVVar9.methodPtr)(pWVar16,pVVar9.method);
			iVar7 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
			if (iVar6 != iVar7) {
				return;
			}
		}
		if (this.runtime != null) {
			iVar6 = System_Collections_Generic_Dictionary<int,_object>.get_Count(this.runtime,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Count__);
			if (iVar6 == 0) {
				return;
			}
			if (this._Active_k__BackingField == false) {
				uVar8 = 0;
			}
			else {
				pWVar16 = this._Transport_k__BackingField;
				if (pWVar16 == null) goto LAB_02790804;
				pWVar13 = pWVar16.klass;
				uVar2._0_1_ = (pWVar13._2).rank;
				uVar2._1_1_ = (pWVar13._2).minimumAlignment;
				uVar14 = (ulong)uVar2;
				if (uVar14 != 0) {
					piVar15 = &((pWVar13._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
							pVVar9 = pWVar13.vtable + (*piVar15 + 5);
							goto LAB_02790558;
						}
						uVar14 = uVar14 - 1;
						piVar15 = piVar15 + 4;
					} while (uVar14 != 0);
				}
				in_x2 = 0x5;
				pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pWVar16);
		LAB_02790558:
				uVar8 = (*pVVar9.methodPtr)(pWVar16,pVVar9.method);
			}
			pSVar11 = this.scratchIds;
			if (pSVar11 != null) {
				pSVar11._size = 0;
				pSVar11._version = pSVar11._version + 1;
				if ((this.runtime != null) && (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( this.runtime,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Values__), __this_00 != null))
				{
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_1d8,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_ItemNetwork_RuntimeRecord>_GetEnumerator__);
					SStack_160._index = SStack_1d8._version;
					SStack_160._version = SStack_1d8._index;
					SStack_160._dictionary = SStack_1d8._dictionary;
					SStack_160._currentValue = SStack_1d8._current.key;
		LAB_027905d0:
					do {
						bVar5 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_160,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ItemNetwork_RuntimeRecord>_MoveNext__);
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						if (!bVar5) goto LAB_02790678;
						if (*(char *)&SStack_160._currentValue[2].klass != '\0') {
							if (this._Active_k__BackingField == false) {
								if (now < *(float *)&SStack_160._currentValue[2].monitor) goto LAB_027905d0;
							}
							else if (-1 < (int)(*(int *)((long)&SStack_160._currentValue[2].klass + 4) + ~uVar8)) goto LAB_027905d0;
							pSVar11 = this.scratchIds;
							iVar6 = *(int *)&SStack_160._currentValue[1].klass;
							pSVar12 = pSVar11._items;
							pSVar11._version = pSVar11._version + 1;
							uVar3 = pSVar11._size;
							if (uVar3 < (uint)pSVar12.Length) {
								pSVar11._size = uVar3 + 1;
								pSVar12[(int)uVar3] = iVar6;
							}
							else {
								in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70);
								System_Collections_Generic_List<int>.AddWithResize(pSVar11,iVar6,in_x2);
							}
						}
					} while( true );
				}
			}
		}
		LAB_02790804:
		ThrowNullReferenceException();
		LAB_02790678:
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_160,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ItemNetwork_RuntimeRecord>_Dispose__);
		if (this.scratchIds != null) {
			System_Collections_Generic_List<int>.GetEnumerator(&SStack_1d8,this.scratchIds, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_100._8_4_ = SStack_1d8._version;
			auStack_100._12_4_ = SStack_1d8._index;
			auStack_100._0_8_ = SStack_1d8._dictionary;
			pIStack_f0 = SStack_1d8._current.key;
			do {
				while( true ) {
					while( true ) {
						bVar5 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_100,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__);
						if (!bVar5) {
							System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_100,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
							Wardraft_Network_Items_ItemNetwork.TickLooseCleanup(this,now,method_01);
							return;
						}
						iVar6 = (int)pIStack_f0;
						item = Wardraft_Network_Items_ItemNetwork.Find(this,(int)pIStack_f0,in_x2);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x2 = 0x0;
						bVar5 = UnityEngine_Object.op_Equality(item,null);
						if (!bVar5) break;
						in_x2 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_Remove__;
						System_Collections_Generic_Dictionary<int,_object>.Remove(this.runtime,iVar6,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_Remove__);
					}
					bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
					if (!bVar5) break;
		LAB_02790760:
					in_x2 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Item__;
					pIVar10 = System_Collections_Generic_Dictionary<int,_object>.get_Item(this.runtime,iVar6, Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Item__);
					*(undefined1 *)&pIVar10[2].klass = 0;
				}
				if ((item._Grabbable_k__BackingField._IsAttached_k__BackingField != false) || ((this._Active_k__BackingField != false && (iVar7 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,item,in_x2), iVar7 != 0)))) goto LAB_02790760;
				Wardraft_Network_Items_ItemNetwork.Despawn(this,item,in_x2);
			} while( true );
		}
		goto LAB_02790804;
	}

	private void TickLooseCleanup(float now)
	{
		MethodInfo *pMVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		uint uVar4;
		int iVar5;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar6;
		Wardraft_Network_Items_NetworkedGrabbable_o *in_x2;
		uint uVar7;
		System_Collections_Generic_List_int__o *pSVar8;
		System_Func_ItemNetwork__NetworkedGrabbable__bool__o *pSVar9;
		System_Int32_array *pSVar10;
		System_Func_NetworkedGrabbable__int__float__o *pSVar11;
		Wardraft_Interaction_Grabbable_o *__this_01;
		float fVar12;
		float fVar13;
		float fVar14;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_c8;
		undefined1 auStack_b0 [16];
		undefined8 uStack_a0;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_90;

		SStack_90._dictionary = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._currentValue = 0x0;
		auStack_b0._0_8_ = 0x0;
		auStack_b0._8_4_ = 0;
		auStack_b0._12_4_ = 0;
		uStack_a0._0_4_ = 0;
		uStack_a0._4_4_ = 0;
		if (this._LooseLifetime_k__BackingField <= 0.0) {
			return;
		}
		pSVar8 = this.looseDue;
		fVar14 = this.lastLooseCheck;
		this.lastLooseCheck = now;
		if (pSVar8 != null) {
			pSVar8._size = 0;
			pSVar8._version = pSVar8._version + 1;
			if ((this.runtime != null) && (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( this.runtime,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_get_Values__), __this_00 != null)) {
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_c8,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_ItemNetwork_RuntimeRecord>_GetEnumerator__);
				SStack_90._index = SStack_c8._index;
				SStack_90._version = SStack_c8._version;
				SStack_90._dictionary = SStack_c8._dictionary;
				SStack_90._currentValue = SStack_c8._currentValue;
				while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ItemNetwork_RuntimeRecord>_MoveNext__), pIVar2 = SStack_90._currentValue, bVar3) {
					pWVar6 = Wardraft_Network_Items_ItemNetwork.Find(this,*(int *)&SStack_90._currentValue[1].klass,in_x2);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					in_x2 = 0x0;
					bVar3 = UnityEngine_Object.op_Equality(pWVar6,null);
					if (!bVar3) {
						__this_01 = pWVar6._Grabbable_k__BackingField;
						if ((*(int *)((long)&pIVar2[1].monitor + 4) == 0x385) && (pSVar9 = Wardraft_Network_Items_ItemNetwork.KnifeOrphaned, pSVar9 != null)) {
							in_x2 = pWVar6;
							uVar4 = (*(code *)pSVar9.invoke_impl)(pSVar9.method_code,this,pWVar6,pSVar9.method);
							uVar4 = uVar4 & 1;
						}
						else {
							uVar4 = 0;
						}
						if (((((__this_01.holdStill != false) || (bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_01), bVar3)) || (__this_01._IsAttached_k__BackingField != false)) || (__this_01._HeldElsewhere_k__BackingField != false)) || ((this._Active_k__BackingField != false && (iVar5 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(this,pWVar6,in_x2), iVar5 != 0)))) {
							uVar7 = 1;
						}
						else {
							uVar7 = uVar4 ^ 1;
							if (*(int *)((long)&pIVar2[1].monitor + 4) != 0x385) {
								uVar7 = 0;
							}
						}
						if ((uVar7 != 0 || 1.0 < now - fVar14) || (fVar13 = *(float *)((long)&pIVar2[2].monitor + 4), fVar13 <= 0.0)) {
		LAB_0279d1bc:
							*(float *)((long)&pIVar2[2].monitor + 4) = now;
						}
						else {
							fVar12 = 10.0;
							if (uVar4 == 0) {
								pSVar11 = this._LooseLifetimeFor_k__BackingField;
								if (pSVar11 == null) {
									fVar12 = this._LooseLifetime_k__BackingField;
								}
								else {
									in_x2 =  (ulong)*(uint *)((long)&pIVar2[1].monitor + 4);
									fVar12 = (float)(*(code *)pSVar11.invoke_impl) (pSVar11.method_code,pWVar6,in_x2,pSVar11.method);
								}
								if (fVar12 < 0.0) {
									fVar12 = this._LooseLifetime_k__BackingField;
								}
								if (fVar12 == INFINITY) goto LAB_0279d1bc;
								fVar13 = *(float *)((long)&pIVar2[2].monitor + 4);
							}
							pMVar1 = Method_System_Collections_Generic_List<int>_Add__;
							if (fVar12 < now - fVar13) {
								pSVar8 = this.looseDue;
								iVar5 = *(int *)&pIVar2[1].klass;
								pSVar10 = pSVar8._items;
								pSVar8._version = pSVar8._version + 1;
								uVar4 = pSVar8._size;
								if (uVar4 < (uint)pSVar10.Length) {
									pSVar8._size = uVar4 + 1;
									pSVar10[(int)uVar4] = iVar5;
								}
								else {
									in_x2 = *(Wardraft_Network_Items_NetworkedGrabbable_o **) (*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<int>.AddWithResize(pSVar8,iVar5,in_x2);
								}
							}
						}
					}
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ItemNetwork_RuntimeRecord>_Dispose__);
				if (this.looseDue != null) {
					System_Collections_Generic_List<int>.GetEnumerator(&SStack_c8,this.looseDue, Method_System_Collections_Generic_List<int>_GetEnumerator__);
					auStack_b0._8_4_ = SStack_c8._index;
					auStack_b0._12_4_ = SStack_c8._version;
					auStack_b0._0_8_ = SStack_c8._dictionary;
					uStack_a0 = SStack_c8._currentValue;
					while (bVar3 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_b0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar3) {
						pWVar6 = Wardraft_Network_Items_ItemNetwork.Find(this,(int)uStack_a0,in_x2);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x2 = 0x0;
						bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
						if (bVar3) {
							Wardraft_Network_Items_ItemNetwork.Despawn(this,pWVar6,in_x2);
						}
					}
					System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_b0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void BufferSnapshot(int id, int sender, byte flags, Vector3 p, Quaternion q, GunNetState gun, int rounds)
	{
		System_Collections_Generic_Dictionary_int__ItemNetwork_PendingSnapshot__o *__this_00;
		Wardraft_Network_Items_ItemNetwork_PendingSnapshot_o WStack_e0;

		__this_00 = this.pendingSnapshots;
		WStack_e0.time = UnityEngine_Time.get_time();
		WStack_e0.gun.loadout = gun.loadout;
		WStack_e0.gun._50_2_ = *(undefined2 *)&gun.field_0x32;
		WStack_e0.gun._24_8_ = *(undefined8 *)&(gun.foregripPoint).z;
		WStack_e0.gun.foregripPoint.x = (gun.foregripPoint).x;
		WStack_e0.gun.foregripPoint.y = (gun.foregripPoint).y;
		WStack_e0.gun.hasRevolver = gun.hasRevolver;
		WStack_e0.gun._41_1_ = gun.field_0x29;
		WStack_e0.gun.revolver = gun.revolver;
		WStack_e0.gun.reserve = gun.reserve;
		WStack_e0.gun.tubeRounds = gun.tubeRounds;
		WStack_e0.gun.selector = gun.selector;
		WStack_e0.gun.magId = gun.magId;
		WStack_e0.gun.magRounds = gun.magRounds;
		WStack_e0.gun.chambered = gun.chambered;
		WStack_e0.gun.slideLocked = gun.slideLocked;
		WStack_e0.gun.slideHeld = gun.slideHeld;
		WStack_e0.gun.foregripHeld = gun.foregripHeld;
		WStack_e0.gun.hasMag = gun.hasMag;
		WStack_e0.gun._5_3_ = *(undefined3 *)&gun.field_0x5;
		if (__this_00 != null)
		{
			WStack_e0._9_2_ = 0;
			WStack_e0._11_1_ = 0;
			WStack_e0.sender = sender;
			WStack_e0.flags = flags;
			WStack_e0.p.x = p.x;
			WStack_e0.p.y = p.y;
			WStack_e0.p.z = p.z;
			WStack_e0.q.x = q.x;
			WStack_e0.q.y = q.y;
			WStack_e0.q.z = q.z;
			WStack_e0.q.w = q.w;
			WStack_e0.rounds = rounds;
			System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>.set_Item(__this_00,id,&WStack_e0,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingSnapshot>_set_Item__);
			return;
		}
		ThrowNullReferenceException();
	}

	private void BufferHold(int id, int sender, bool left, Vector3 pos, Quaternion rot)
	{
		System_Collections_Generic_Dictionary_int__ItemNetwork_PendingHold__o *__this_00;
		Wardraft_Network_Items_ItemNetwork_PendingHold_o WStack_98;

		if (0x7fff < id) {
			__this_00 = this.pendingHolds;
			WStack_98.time = UnityEngine_Time.get_time();
			WStack_98._9_2_ = 0;
			WStack_98._11_1_ = 0;
			WStack_98.sender = sender;
			WStack_98.left = left;
			WStack_98.pos.x = pos.x;
			WStack_98.pos.y = pos.y;
			WStack_98.pos.z = pos.z;
			WStack_98.rot.x = rot.x;
			WStack_98.rot.y = rot.y;
			WStack_98.rot.z = rot.z;
			WStack_98.rot.w = rot.w;
			System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>.set_Item(__this_00,id,&WStack_98,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_PendingHold>_set_Item__);
		}
		return;
	}

	[CompilerGenerated]
	private void <Activate>b__73_0(int id, int value)
	{
		int iVar1;
		uint value_00;
		bool bVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		System_Object_array *args;
		long lVar5;
		Il2CppObject *pIVar6;
		undefined8 uVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar8;
		Wardraft_Network_Items_NetworkedGun_o *x;
		System_String_o *pSVar9;
		float now;
		int iStack_48;
		uint uStack_44;

		method_04 = (ulong)(uint)value;
		pMVar8 = 0x1;
		uStack_44 = 0;
		item = Wardraft_Network_Items_ItemNetwork.Find(this,id,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(item,null);
		if (bVar2) {
			return;
		}
		iVar1 = value >> 3;
		if ((value & 7U) == 0) {
		LAB_02793aec:
			if (item == null) goto LAB_02793de0;
		}
		else {
			iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_00);
			if (iVar4 != iVar1) {
		LAB_02793ae0:
				Wardraft_Network_Items_ItemNetwork.OnSomeoneGrabbed(this,item,pMVar8);
				goto LAB_02793aec;
			}
			if ((item == null) || (item._Grabbable_k__BackingField == null)) goto LAB_02793de0;
			bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
			if (bVar2) goto LAB_02793ae0;
		}
		bVar2 = false;
		if (item.hasDesired != false) {
			if (item.desired == value) {
				bVar2 = (value & 7U) != 0;
			}
			else {
				bVar2 = false;
			}
		}
		item.confirmed = value;
		item.casInFlight = false;
		item.hasConfirmed = true;
		item.releasedEarly = false;
		if (iVar1 != 0) {
			item.lastActor = iVar1;
		}
		now = UnityEngine_Time.get_time();
		Wardraft_Network_Items_ItemNetwork.Reconcile(this,item,now,pMVar8);
		if (((item.hasDesired == false) && (this._Active_k__BackingField != false)) && (iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(this,method_01), iVar1 == iVar4))
		{
			pMVar8 = &uStack_44;
			bVar3 = Wardraft_Network_Items_ItemNetwork.LocalExpected(this,item,(int *)pMVar8,method_04);
			value_00 = uStack_44;
			if ((uStack_44 != value) && (bVar3)) {
				this._OwnValueFixes_k__BackingField = this._OwnValueFixes_k__BackingField + 1;
				args = func_0x02600adc(object___TypeInfo,5);
				if (args == null) goto LAB_02793de0;
				pSVar9 = this.Name;
				if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_02793de8:
					uVar7 = func_0x02600cac();
					FUN_02600b5c(uVar7,0);
				}
				if ((int)args.Length == 0) {
		LAB_02793de4:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pSVar9;
				func_0x026009b8(args.m_Items,pSVar9);
				pSVar9 = UnityEngine_Object.get_name(item);
				if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 2) goto LAB_02793de4;
				args[1] = pSVar9;
				func_0x026009b8(args.m_Items + 1,pSVar9);
				iStack_48 = item.itemId;
				pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_48);
				if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 3) goto LAB_02793de4;
				args[2] = pIVar6;
				func_0x026009b8(args.m_Items + 2,pIVar6);
				pSVar9 = Wardraft_Network_Items_ItemNetwork.Describe(value,method_02);
				if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 4) goto LAB_02793de4;
				args[3] = pSVar9;
				func_0x026009b8(args.m_Items + 3,pSVar9);
				pSVar9 = Wardraft_Network_Items_ItemNetwork.Describe(value_00,method_03);
				if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 5) goto LAB_02793de4;
				args[4] = pSVar9;
				func_0x026009b8(args.m_Items + 4,pSVar9);
				pSVar9 = System_String.Format("[{0}] '{1}' (id {2}): our own older holder value {3} arrived while it is {4} here: claiming it again.",args);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar9);
				pMVar8 = (ulong)value_00;
				Wardraft_Network_Items_ItemNetwork.Want(this,item,value_00,method_04);
			}
		}
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(this,item,pMVar8);
		if (bVar2) {
			x = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (item._Gun_k__BackingField == null) {
		LAB_02793de0:
					ThrowNullReferenceException();
				}
				Wardraft_Network_Items_NetworkedGun.ForceSendState(item._Gun_k__BackingField);
			}
		}
		return;
	}
}

