// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct CombatNetwork.PendingLateCorpse // TypeDefIndex: 1625
{
	// Fields
	public Vector3[] p; // 0x0
	public Quaternion[] q; // 0x8
	public int n; // 0x10
	public float age; // 0x14
	public float at; // 0x18
}

// Namespace: 
private struct CombatNetwork.ShotMemo // TypeDefIndex: 1626
{
	// Fields
	public ushort seq; // 0x0
	public Gun gun; // 0x8
	public float time; // 0x10
}

// Namespace: 
private struct CombatNetwork.RateBucket // TypeDefIndex: 1627
{
	// Fields
	public float tokens; // 0x0
	public float time; // 0x4
	public int lastSeq; // 0x8
}

// Namespace: 
private struct CombatNetwork.PendingHeadRest // TypeDefIndex: 1628
{
	// Fields
	public Vector3 p; // 0x0
	public Quaternion q; // 0xC
	public float at; // 0x1C
}

// Namespace: 
private sealed class CombatNetwork.Body // TypeDefIndex: 1629
{
	// Fields
	public PlayerCombatState p; // 0x10
	public int actor; // 0x18
	public int hp; // 0x1C
	public int leftMs; // 0x20
	public int expireMs; // 0x24
	public int lastAttacker; // 0x28
	public int lastDamageMs; // 0x2C
	public string lastWeapon; // 0x30
	public string uid; // 0x38
	public string name; // 0x40
	public bool done; // 0x48
	public float doneAt; // 0x4C

	// Methods

	public void .ctor()
	{
		this.lastWeapon = "";
		func_0x026009b8();
		this.uid = "";
		func_0x026009b8();
		this.name = "";
		func_0x026009b8();
		return;
	}
}

// Namespace: Wardraft.Combat
public sealed class CombatNetwork // TypeDefIndex: 1630
{
	// Fields
	public const float StreamHz = 10;
	[CompilerGenerated]
	private int <CorpsePosesSent>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <CorpsePosesApplied>k__BackingField; // 0x14
	[TupleElementNames(new[] { "torso", "head" })]
	public readonly Dictionary<int, ValueTuple<Vector3, Vector3>> FinalSent; // 0x18
	[TupleElementNames(new[] { "torso", "head" })]
	public readonly Dictionary<int, ValueTuple<Vector3, Vector3>> FinalLocked; // 0x20
	private CorpseView streamCorpse; // 0x28
	private float nextCorpseSend; // 0x30
	private ushort corpseSeq; // 0x34
	private bool finalSent; // 0x36
	private static Vector3[] poseP; // 0x0
	private static Quaternion[] poseQ; // 0x8
	public static bool LateCorpseFix; // 0x10
	private readonly List<int> corpseNewcomers; // 0x38
	private readonly Dictionary<int, CombatNetwork.PendingLateCorpse> pendingLateCorpses; // 0x40
	private const float PendingLateCorpseSeconds = 10;
	[CompilerGenerated]
	private int <LateCorpsesSent>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <LateCorpsesShown>k__BackingField; // 0x4C
	[CompilerGenerated]
	private static CombatNetwork <Main>k__BackingField; // 0x18
	public static Func<bool> LocalDamageBlocked; // 0x20
	public static Func<bool> MeleeBlocked; // 0x28
	public readonly string Name; // 0x50
	[CompilerGenerated]
	private readonly ICombatTransport <Transport>k__BackingField; // 0x58
	private readonly List<int> ownActors; // 0x60
	private string ownActorsSession; // 0x68
	public static Func<int, string> UidOfActor; // 0x30
	public static Func<string> LocalUid; // 0x38
	public static int OldActorRefusals; // 0x40
	[CompilerGenerated]
	private Vector3 <WorldOrigin>k__BackingField; // 0x70
	public Func<int, GunData> GunLookup; // 0x80
	private ItemNetwork items; // 0x88
	[CompilerGenerated]
	private int <LocalHealth>k__BackingField; // 0x90
	[CompilerGenerated]
	private bool <LocalDead>k__BackingField; // 0x94
	[CompilerGenerated]
	private int <LocalKilledBy>k__BackingField; // 0x98
	[CompilerGenerated]
	private DamageCause <LocalDeathCause>k__BackingField; // 0x9C
	[CompilerGenerated]
	private bool <LocalKilledSelf>k__BackingField; // 0x9D
	[CompilerGenerated]
	private KillInfo <LocalLastDeath>k__BackingField; // 0xA0
	public readonly MatchStats Stats; // 0xC0
	[CompilerGenerated]
	private Action<KillInfo> PlayerKilled; // 0xC8
	[CompilerGenerated]
	private float <LocalProtectedUntil>k__BackingField; // 0xD0
	public Func<Vector3> LocalVelocity; // 0xD8
	public const float MaxDeathVelocity = 12;
	[CompilerGenerated]
	private float <LastDamageTime>k__BackingField; // 0xE0
	[CompilerGenerated]
	private Action<LocalDamage> LocalDamaged; // 0xE8
	[CompilerGenerated]
	private Action<int> LocalDied; // 0xF0
	[CompilerGenerated]
	private Action LocalRespawned; // 0xF8
	[CompilerGenerated]
	private Action<int, int, bool> LocalHealed; // 0x100
	[CompilerGenerated]
	private Action<int, bool> KillConfirmed; // 0x108
	[CompilerGenerated]
	private KillInfo <LastConfirmedKill>k__BackingField; // 0x110
	[CompilerGenerated]
	private Action<HitZone, Gun> HitLanded; // 0x130
	[CompilerGenerated]
	private Action<Vector3, HitZone, Gun> HitPointLanded; // 0x138
	[CompilerGenerated]
	private static Action<Vector3, HitZone, Gun> AnyHitLanded; // 0x48
	[CompilerGenerated]
	private static int <LastLandedFrame>k__BackingField; // 0x50
	public static CombatNetwork TestLandedOnly; // 0x58
	[CompilerGenerated]
	private Action<Vector3, HitZone, Gun> HitConfirmed; // 0x140
	[CompilerGenerated]
	private int <MessagesSent>k__BackingField; // 0x148
	[CompilerGenerated]
	private int <HitsSent>k__BackingField; // 0x14C
	[CompilerGenerated]
	private int <HitsBroadcastFallback>k__BackingField; // 0x150
	[CompilerGenerated]
	private int <HitsConfirmed>k__BackingField; // 0x154
	[CompilerGenerated]
	private int <KillsConfirmed>k__BackingField; // 0x158
	[CompilerGenerated]
	private int <HandlerErrors>k__BackingField; // 0x15C
	[CompilerGenerated]
	private int <HealsSent>k__BackingField; // 0x160
	private readonly Dictionary<int, PlayerCombatState> players; // 0x168
	private readonly NetWriter writer; // 0x170
	private bool wasOnline; // 0x178
	private int maxHealth; // 0x17C
	private Gun lastHitGun; // 0x180
	private ushort lastHitSequence; // 0x188
	private float lastHitTime; // 0x18C
	[TupleElementNames(new[] { "hp", "dead", "killer", "protection", "mask", "time" })]
	private readonly Dictionary<int, ValueTuple<int, bool, int, float, ulong, float>> earlyStates; // 0x190
	[CompilerGenerated]
	private int <EarlyStatesApplied>k__BackingField; // 0x198
	private readonly CombatNetwork.ShotMemo[] shotMemo; // 0x1A0
	private int shotMemoNext; // 0x1A8
	private ushort meleeSeq; // 0x1AC
	public static bool PredictKills; // 0x60
	public static bool SendKillPredicted; // 0x61
	public static bool ObserveKillPredicted; // 0x62
	[CompilerGenerated]
	private int <KillPredictedIgnored>k__BackingField; // 0x1B0
	[CompilerGenerated]
	private int <RefusalsSent>k__BackingField; // 0x1B4
	[CompilerGenerated]
	private int <RefusalsReceived>k__BackingField; // 0x1B8
	[CompilerGenerated]
	private int <PredictedDeaths>k__BackingField; // 0x1BC
	[CompilerGenerated]
	private int <MeleeHits>k__BackingField; // 0x1C0
	[CompilerGenerated]
	private int <SelfHits>k__BackingField; // 0x1C4
	[CompilerGenerated]
	private int <DamageApplied>k__BackingField; // 0x1C8
	[CompilerGenerated]
	private int <HitsIgnored>k__BackingField; // 0x1CC
	private float regenAccum; // 0x1D0
	[CompilerGenerated]
	private Action<int, int> SiphonTriggered; // 0x1D8
	[CompilerGenerated]
	private int <Siphons>k__BackingField; // 0x1E0
	[CompilerGenerated]
	private int <HitsRejected>k__BackingField; // 0x1E4
	[CompilerGenerated]
	private string <LastRejectReason>k__BackingField; // 0x1E8
	public static bool HitSanityChecks; // 0x63
	public static bool TestRejectHits; // 0x64
	public static bool LegacySanity; // 0x65
	[CompilerGenerated]
	private int <BulletHitsReceived>k__BackingField; // 0x1F0
	private static readonly float[] SeenAgo; // 0x68
	private readonly Dictionary<int, CombatNetwork.RateBucket> rate; // 0x1F8
	private static readonly RaycastHit[] losHits; // 0x70
	public const string KnifeSlashWeapon = "slash";
	[TupleElementNames(new[] { "seq", "time" })]
	private readonly Dictionary<int, ValueTuple<int, float>> confirmedShots; // 0x200
	private const float SameShotSeconds = 0.75;
	private double lastExplosionMs; // 0x208
	[CompilerGenerated]
	private Action<int> KillPredictionRetracted; // 0x210
	[CompilerGenerated]
	private int <KillsRetracted>k__BackingField; // 0x218
	[CompilerGenerated]
	private Action<int, bool> KillPredictedLocal; // 0x220
	[CompilerGenerated]
	private KillInfo <LastPredictedKill>k__BackingField; // 0x228
	[CompilerGenerated]
	private int <KillsPredicted>k__BackingField; // 0x248
	private readonly Dictionary<int, float> predictedFeedback; // 0x250
	private const float PredictedFeedbackSeconds = 4;
	[CompilerGenerated]
	private int <LocalLife>k__BackingField; // 0x258
	public const float HeartbeatSeconds = 4;
	private float nextHeartbeat; // 0x25C
	private readonly Dictionary<int, int> remoteLife; // 0x260
	[CompilerGenerated]
	private static int <HeartbeatRevives>k__BackingField; // 0x78
	[CompilerGenerated]
	private static int <HeartbeatDeaths>k__BackingField; // 0x7C
	[CompilerGenerated]
	private static int <EarlyRespawnsKept>k__BackingField; // 0x80
	public static bool LegacyNoHeartbeat; // 0x84
	private readonly Dictionary<int, int> sameLifeAliveBeats; // 0x268
	public static int SameLifeRevives; // 0x88
	[CompilerGenerated]
	private Action<ExplosionEvent> Exploded; // 0x270
	[CompilerGenerated]
	private Action<int> RemoteGrenadeArmed; // 0x278
	[CompilerGenerated]
	private Action<int, int, float> RemoteGrenadeFuse; // 0x280
	private readonly Dictionary<int, float> explodedAt; // 0x288
	[CompilerGenerated]
	private int <ExplosionsSeen>k__BackingField; // 0x290
	[CompilerGenerated]
	private int <CorpseHitsSent>k__BackingField; // 0x294
	[CompilerGenerated]
	private int <CorpseHitsReceived>k__BackingField; // 0x298
	private const byte HeadRestTag = 164;
	[CompilerGenerated]
	private int <HeadRestsSent>k__BackingField; // 0x29C
	[CompilerGenerated]
	private int <HeadRestsApplied>k__BackingField; // 0x2A0
	private readonly Dictionary<int, CombatNetwork.PendingHeadRest> pendingHeadRest; // 0x2A8
	private const float HeadRestKeepSeconds = 20;
	public const float FightSeconds = 10;
	public const float BodySeconds = 10;
	public static Func<bool> LeaverAuthority; // 0x90
	public static Func<int> SharedNowMs; // 0x98
	public static Func<bool> LeaverBodiesAllowed; // 0xA0
	[CompilerGenerated]
	private Action<int> LeaverBodyGone; // 0x2B0
	[CompilerGenerated]
	private int <LeaverBodiesMade>k__BackingField; // 0x2B8
	[CompilerGenerated]
	private int <LeaverKills>k__BackingField; // 0x2BC
	[CompilerGenerated]
	private int <LeaverVanished>k__BackingField; // 0x2C0
	private readonly Dictionary<int, CombatNetwork.Body> bodies; // 0x2C8
	private readonly List<int> bodyScratch; // 0x2D0
	public static Func<string, int, bool> UidPresent; // 0xA8
	public static bool LeaverLayoutFix; // 0xB0
	[CompilerGenerated]
	private int <BlastKillsClaimed>k__BackingField; // 0x2D8
	public const float KnifeMaxFromAttacker = 8;
	public const float KnifeMaxToVictim = 8;
	public const float ExplosionMaxFromThrower = 150;
	[CompilerGenerated]
	private int <ImplausibleCount>k__BackingField; // 0x2DC
	private readonly Dictionary<int, float> implausibleLogAt; // 0x2E0
	public readonly GrenadeLedger Grenades; // 0x2E8
	public static Func<CombatNetwork, int, GrenadeLedger.Copy> GrenadeLookup; // 0xB8
	[CompilerGenerated]
	private int <GrenadesRefused>k__BackingField; // 0x2F0
	[CompilerGenerated]
	private int <GrenadeFlags>k__BackingField; // 0x2F4
	private readonly HashSet<string> grenadeFlagged; // 0x2F8
	private ItemNetwork hookedItems; // 0x300
	private int hitchFrame; // 0x308
	public const string GrenadeFlagType = "grenade_limit";
	public const int GrenadeFlagSeverity = 2;

	// Properties
	public int CorpsePosesSent { get; set; }
	public int CorpsePosesApplied { get; set; }
	public int LateCorpsesSent { get; set; }
	public int LateCorpsesShown { get; set; }
	public static CombatNetwork Main { get; set; }
	public static bool MeleeAllowed { get; }
	public ICombatTransport Transport { get; }
	public bool Online { get; }
	public int LocalActor { get; }
	private string SessionId { get; }
	public Vector3 WorldOrigin { get; set; }
	public ItemNetwork Items { get; set; }
	public int LocalHealth { get; set; }
	public bool LocalDead { get; set; }
	public int LocalKilledBy { get; set; }
	public DamageCause LocalDeathCause { get; set; }
	public bool LocalKilledSelf { get; set; }
	public KillInfo LocalLastDeath { get; set; }
	public float LocalProtectedUntil { get; set; }
	public bool LocalProtected { get; }
	public float LastDamageTime { get; set; }
	public KillInfo LastConfirmedKill { get; set; }
	public static int LastLandedFrame { get; set; }
	public int MessagesSent { get; set; }
	public int HitsSent { get; set; }
	public int HitsBroadcastFallback { get; set; }
	public int HitsConfirmed { get; set; }
	public int KillsConfirmed { get; set; }
	public int HandlerErrors { get; set; }
	public int HealsSent { get; set; }
	public int EarlyStatesApplied { get; set; }
	public Dictionary.ValueCollection<int, PlayerCombatState> Players { get; }
	public int KillPredictedIgnored { get; set; }
	public int RefusalsSent { get; set; }
	public int RefusalsReceived { get; set; }
	public int PredictedDeaths { get; set; }
	public int MeleeHits { get; set; }
	public int SelfHits { get; set; }
	public int DamageApplied { get; set; }
	public int HitsIgnored { get; set; }
	public int Siphons { get; set; }
	public int HitsRejected { get; set; }
	public string LastRejectReason { get; set; }
	private float MaxOriginFromShooter { get; }
	public int BulletHitsReceived { get; set; }
	private float RateBurst { get; }
	private float RateSlack { get; }
	public int KillsRetracted { get; set; }
	public KillInfo LastPredictedKill { get; set; }
	public int KillsPredicted { get; set; }
	public int LocalLife { get; set; }
	public static int HeartbeatRevives { get; set; }
	public static int HeartbeatDeaths { get; set; }
	public static int EarlyRespawnsKept { get; set; }
	public int ExplosionsSeen { get; set; }
	public int CorpseHitsSent { get; set; }
	public int CorpseHitsReceived { get; set; }
	public int HeadRestsSent { get; set; }
	public int HeadRestsApplied { get; set; }
	public int LeaverBodiesMade { get; set; }
	public int LeaverKills { get; set; }
	public int LeaverVanished { get; set; }
	private bool IsLeaverAuthority { get; }
	public int LeaverBodyCount { get; }
	public int BlastKillsClaimed { get; set; }
	public string RoomInstanceId { get; }
	public int ImplausibleCount { get; set; }
	public int GrenadesRefused { get; set; }
	public int GrenadeFlags { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_CorpsePosesSent()
	{
		return this._CorpsePosesSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CorpsePosesSent(int value)
	{
		this._CorpsePosesSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_CorpsePosesApplied()
	{
		return this._CorpsePosesApplied_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CorpsePosesApplied(int value)
	{
		this._CorpsePosesApplied_k__BackingField = value;
		return;
	}

	private void TickCorpseStream()
	{
		bool bVar1;
		int actor;
		Wardraft_Combat_PlayerCombatState_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		MethodInfo *in_x4;
		System_Collections_Generic_List_int__o *pSVar2;
		Wardraft_Combat_CorpseView_o *__this_00;
		Wardraft_Combat_CorpseView_o *y;
		System_Collections_Generic_List_Enumerator_T__o SStack_68;
		undefined1 auStack_50 [16];
		Il2CppObject *pIStack_40;

		auStack_50._0_8_ = 0x0;
		auStack_50._8_4_ = 0;
		auStack_50._12_4_ = 0;
		pIStack_40 = 0x0;
		bVar1 = Wardraft_Combat_CombatNetwork.get_Online(this,method);
		if (bVar1) {
			actor = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
			x = Wardraft_Combat_CombatNetwork.FindPlayer(this,actor,in_x2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			__this_00 = 0x0;
			if (bVar1) {
				if (x == null) goto LAB_02bc3740;
				if (x._IsLocal_k__BackingField == false) {
					__this_00 = 0x0;
				}
				else {
					__this_00 = x.corpse;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar1) {
				if (__this_00 != null) {
					if ((__this_00.active == false) || (bVar1 = Wardraft_Combat_CorpseView.get_IsBuilt(__this_00), !bVar1)) goto LAB_02bc36e8;
					y = this.streamCorpse;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_00,y);
					if (bVar1) {
						this.streamCorpse = __this_00;
						func_0x026009b8(&this.streamCorpse,__this_00);
						this.finalSent = false;
						this.nextCorpseSend = 0.0;
						this.corpseSeq = 0;
					}
					if (__this_00.frozen == false) {
						this.finalSent = false;
						return;
					}
					if (this.finalSent != false) {
						return;
					}
					this.finalSent = true;
					Wardraft_Combat_CombatNetwork.SendCorpsePose(this,__this_00,true,0,in_x4);
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Combat_CombatNetwork.LateCorpseFix != false) {
						if (this.corpseNewcomers == null) goto LAB_02bc3740;
						System_Collections_Generic_List<int>.GetEnumerator(&SStack_68,this.corpseNewcomers,  Method_System_Collections_Generic_List<int>_GetEnumerator__);
						auStack_50._8_4_ = SStack_68._index;
						auStack_50._12_4_ = SStack_68._version;
						auStack_50._0_8_ = SStack_68._list;
						pIStack_40 = SStack_68._current;
						while (bVar1 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_50,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar1) {
							Wardraft_Combat_CombatNetwork.SendCorpsePose(this,__this_00,true,(int)pIStack_40,in_x4);
						}
						System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_50,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
					}
					pSVar2 = this.corpseNewcomers;
					if (pSVar2 != null) {
						pSVar2._size = 0;
						pSVar2._version = pSVar2._version + 1;
						return;
					}
				}
		LAB_02bc3740:
				ThrowNullReferenceException();
			}
		}
		LAB_02bc36e8:
		this.streamCorpse = 0x0;
		func_0x026009b8(&this.streamCorpse,0);
		return;
	}

	private void SendCorpseToNewcomer(int target)
	{
		uint uVar1;
		bool bVar2;
		int actor;
		Wardraft_Combat_PlayerCombatState_o *x;
		System_Collections_Generic_List_int__o *pSVar3;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		System_Int32_array *pSVar5;
		Wardraft_Combat_CorpseView_o *__this_00;

		pMVar4 = (ulong)(uint)target;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_00;
		}
		if (((Wardraft_Combat_CombatNetwork.LateCorpseFix != false) && (bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,pMVar4), bVar2)) && (this._LocalDead_k__BackingField != false)) {
			actor = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
			x = Wardraft_Combat_CombatNetwork.FindPlayer(this,actor,method);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			__this_00 = 0x0;
			if (bVar2) {
				if (x == null) goto LAB_02bc4034;
				if (x._IsLocal_k__BackingField == false) {
					__this_00 = 0x0;
				}
				else {
					__this_00 = x.corpse;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar2) {
				if (__this_00 == null) {
		LAB_02bc4034:
					ThrowNullReferenceException();
				}
				if ((__this_00.active != false) && (bVar2 = Wardraft_Combat_CorpseView.get_IsBuilt(__this_00), bVar2)) {
					if (__this_00.frozen == false) {
						if (this.corpseNewcomers != null) {
							bVar2 = System_Collections_Generic_List<int>.Contains(this.corpseNewcomers,target,  Method_System_Collections_Generic_List<int>_Contains__);
							pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
							if (bVar2) {
								return;
							}
							pSVar3 = this.corpseNewcomers;
							if (pSVar3 != null) {
								pSVar5 = pSVar3._items;
								pSVar3._version = pSVar3._version + 1;
								if (pSVar5 != null) {
									uVar1 = pSVar3._size;
									if (uVar1 < (uint)pSVar5.Length) {
										pSVar3._size = uVar1 + 1;
										pSVar5[(int)uVar1] = target;
										return;
									}
									uVar1 = pSVar3._size;
									FUN_035f38b4(pSVar3,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
									pSVar5 = pSVar3._items;
									pSVar3._size = uVar1 + 1;
									if (pSVar5 != null) {
										pSVar5[(int)uVar1] = target;
										return;
									}
									ThrowNullReferenceException();
								}
							}
						}
						goto LAB_02bc4034;
					}
					Wardraft_Combat_CombatNetwork.SendCorpsePose(this,__this_00,true,target,in_x4);
					this._LateCorpsesSent_k__BackingField = this._LateCorpsesSent_k__BackingField + 1;
				}
			}
		}
		return;
	}

	private void TickPendingLateCorpses()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		float actor;
		UnityEngine_Vector3_array *p;
		float n;
		bool bVar3;
		int iVar4;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Quaternion_array *in_x2;
		UnityEngine_Quaternion_array *q;
		char cVar5;
		System_Int32_array *pSVar6;
		System_Collections_Generic_List_int__o *__this_01;
		System_Collections_Generic_Dictionary_int__ValueTuple_Vector3__Vector3___o *__this_02;
		Wardraft_Combat_CorpseView_o *x;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o item2;
		undefined1 auStack_148 [8];
		void *pvStack_140;
		Il2CppObject *pIStack_138;
		undefined1 auStack_130 [48];
		UnityEngine_Quaternion_o UStack_100;
		undefined1 auStack_f0 [8];
		undefined8 uStack_e8;
		Il2CppObject *apIStack_e0 [2];
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Il2CppObject *pIStack_c0;
		UnityEngine_Vector3_array *pUStack_b8;
		UnityEngine_Quaternion_array *pUStack_b0;
		undefined8 uStack_a8;
		UnityEngine_Quaternion_o UStack_a0;

		auStack_f0 = (undefined1  [8])0x0;
		uStack_e8._0_4_ = 0;
		uStack_e8._4_4_ = 0;
		uStack_a8._0_4_ = 0.0;
		uStack_a8._4_4_ = 0.0;
		pUStack_b0 = 0x0;
		UStack_a0.z = 0.0;
		UStack_a0.w = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		pUStack_b8 = 0x0;
		pIStack_c0 = 0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		auStack_d0 = (undefined1  [8])0x0;
		apIStack_e0[0] = 0x0;
		Wardraft_Combat_CombatNetwork.TickHeadRest(this,method);
		if (this.pendingLateCorpses != null) {
			iVar4 = System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>.get_Count(this.pendingLateCorpses,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>_get_Count__);
			if (iVar4 != 0) {
				if (this.pendingLateCorpses == null) goto LAB_02bc4570;
				System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>.GetEnumerator(auStack_130, this.pendingLateCorpses,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>_GetEnumerator__);
				__this_01 = 0x0;
				uStack_c8 = (void *)auStack_130._8_8_;
				auStack_d0 = (undefined1  [8])auStack_130._0_8_;
				pUStack_b8 = auStack_130._24_8_;
				pIStack_c0 = auStack_130._16_8_;
				uStack_a8._0_4_ = (float)auStack_130._40_4_;
				uStack_a8._4_4_ = (float)auStack_130._44_4_;
				pUStack_b0 = auStack_130._32_8_;
				UStack_a0.z = UStack_100.z;
				UStack_a0.w = UStack_100.w;
				UStack_a0.x = UStack_100.x;
				UStack_a0.y = UStack_100.y;
				while (bVar3 = System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>.MoveNext( auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>_MoveNext__), q = pUStack_b0, p = pUStack_b8, bVar3) {
					actor = pIStack_c0._0_4_;
					n = (float)uStack_a8;
					fVar8 = uStack_a8._4_4_;
					fVar9 = UStack_a0.x;
					fVar7 = UnityEngine_Time.get_time();
					__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,(int)actor,in_x2);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					in_x2 = 0x0;
					bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar3) {
						x = __this_00.corpse;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x2 = 0x0;
						bVar3 = UnityEngine_Object.op_Inequality(x,null);
						if (!bVar3) goto LAB_02bc4280;
						cVar5 = __this_00.corpse.active;
					}
					else {
		LAB_02bc4280:
						cVar5 = '\0';
					}
					fVar7 = fVar7 - fVar9;
					if ((10.0 < fVar7) || (cVar5 != '\0')) {
		LAB_02bc4420:
						if (__this_01 == null) {
							__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
							System_Collections_Generic_List<int>.ctor(__this_01, Method_System_Collections_Generic_List<int>__ctor__);
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar6 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						uVar1 = __this_01._size;
						if (uVar1 < (uint)pSVar6.Length) goto LAB_02bc4474;
						in_x2 = *(UnityEngine_Quaternion_array **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<int>.AddWithResize(__this_01,(int)actor,in_x2);
					}
					else {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x2 = 0x0;
						bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar3) {
							if ((3.0 < fVar7) && (__this_00._IsDead_k__BackingField == false)) goto LAB_02bc4420;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x2 = 0x0;
						bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar3) {
							if ((__this_00._IsDead_k__BackingField != false) && (bVar3 = Wardraft_Combat_PlayerCombatState.ShowLateCorpse(__this_00,p,q,(int)n,fVar8 + fVar7), in_x2 = q, bVar3)) {
								this._LateCorpsesShown_k__BackingField = this._LateCorpsesShown_k__BackingField + 1;
								uVar1 = (uint)p.Length;
								fVar8 = p[0].x;
								fVar9 = p[0].y;
								fVar7 = p[0].z;
								__this_02 = this.FinalLocked;
								if (1 < (int)n) {
									fVar8 = p[1].x;
									fVar9 = p[1].y;
									fVar7 = p[1].z;
								}
								auStack_148 = (undefined1  [8])0x0;
								pvStack_140 = (void *)0x0;
								pIStack_138 = 0x0;
								item2.y = fVar9;
								item2.x = fVar8;
								item2.z = fVar7;
								System_ValueTuple<Vector3,_Vector3>.ctor(auStack_148,p[0],item2, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
								if (__this_02 == null)
								{
									ThrowNullReferenceException();
								}
								auStack_130._8_8_ = pvStack_140;
								auStack_130._0_8_ = auStack_148;
								auStack_130._16_8_ = pIStack_138;
								in_x2 = auStack_130;
								System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>.set_Item(__this_02,(int)actor,in_x2,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>_set_Item__);
								if (__this_01 == null) {
									__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
									System_Collections_Generic_List<int>.ctor(__this_01, Method_System_Collections_Generic_List<int>__ctor__);
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar6 = __this_01._items;
								__this_01._version = __this_01._version + 1;
								uVar1 = __this_01._size;
								if (uVar1 < (uint)pSVar6.Length) {
		LAB_02bc4474:
									__this_01._size = uVar1 + 1;
									pSVar6[(int)uVar1] = (int)actor;
								}
								else {
									in_x2 = *(UnityEngine_Quaternion_array **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<int>.AddWithResize(__this_01,(int)actor,in_x2);
								}
							}
						}
					}
				}
				System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>.Dispose(auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>_Dispose__);
				if (__this_01 != null) {
					System_Collections_Generic_List<int>.GetEnumerator(auStack_148,__this_01, Method_System_Collections_Generic_List<int>_GetEnumerator__);
					uStack_e8 = pvStack_140;
					auStack_f0 = auStack_148;
					apIStack_e0[0] = pIStack_138;
					while (bVar3 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar3) {
						if (this.pendingLateCorpses == null)
						{
							ThrowNullReferenceException();
						}
						System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>.Remove(this.pendingLateCorpses,(int)apIStack_e0[0]._0_4_,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>_Remove__);
					}
					System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
				}
			}
			return;
		}
		LAB_02bc4570:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_LateCorpsesSent()
	{
		return this._LateCorpsesSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LateCorpsesSent(int value)
	{
		this._LateCorpsesSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_LateCorpsesShown()
	{
		return this._LateCorpsesShown_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LateCorpsesShown(int value)
	{
		this._LateCorpsesShown_k__BackingField = value;
		return;
	}

	private void SendCorpsePose(CorpseView c, bool final, int target = 0)
	{
		ushort v;
		undefined8 *puVar1;
		uint uVar2;
		UnityEngine_Vector3_o *pUVar3;
		UnityEngine_Vector3_o *pUVar4;
		bool bVar5;
		uint uVar6;
		int iVar7;
		System_Byte_array *payload;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_array *pUVar8;
		UnityEngine_Quaternion_array *pUVar9;
		UnityEngine_Vector3_o *pUVar10;
		System_Collections_Generic_Dictionary_int__ValueTuple_Vector3__Vector3___o *__this_01;
		Wardraft_Network_Items_NetWriter_o *pWVar11;
		ulong uVar12;
		long lVar13;
		long lVar14;
		float fVar15;
		double dVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar21;
		undefined8 uVar20;
		undefined4 uVar22;
		undefined4 uVar23;
		double dVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o v_00;
		UnityEngine_Vector3_o item2;
		double adStack_b8 [3];
		System_ValueTuple_Vector3__Vector3__o SStack_a0;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (c == null) goto LAB_02bc3e30;
		uVar6 = Wardraft_Combat_CorpseView.ReadPose(c,Wardraft_Combat_CombatNetwork.poseP, Wardraft_Combat_CombatNetwork.poseQ);
		if ((int)uVar6 < 1) {
			return;
		}
		if (this.writer == null) goto LAB_02bc3e30;
		Wardraft_Network_Items_NetWriter.Clear(this.writer);
		if (this.writer == null) goto LAB_02bc3e30;
		Wardraft_Network_Items_NetWriter.Byte(this.writer,final | (byte)(uVar6 << 1));
		v = this.corpseSeq + 1;
		this.corpseSeq = v;
		if (this.writer == null) goto LAB_02bc3e30;
		Wardraft_Network_Items_NetWriter.UShort(this.writer,v);
		pWVar11 = this.writer;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar8 = Wardraft_Combat_CombatNetwork.poseP;
		if (pUVar8 == null) goto LAB_02bc3e30;
		if ((int)pUVar8.Length == 0) goto LAB_02bc3e34;
		if (pWVar11 == null) goto LAB_02bc3e30;
		uVar19 = pUVar8[0].x;
		uVar21 = pUVar8[0].y;
		uVar22 = (this._WorldOrigin_k__BackingField).x;
		uVar23 = (this._WorldOrigin_k__BackingField).y;
		UVar25.z = pUVar8[0].z - (this._WorldOrigin_k__BackingField).z;
		UVar25.x = (float)uVar19 - (float)uVar22;
		UVar25.y = (float)uVar21 - (float)uVar23;
		Wardraft_Network_Items_NetWriter.Vector3(pWVar11,UVar25);
		pUVar9 = Wardraft_Combat_CombatNetwork.poseQ;
		if (pUVar9 == null) goto LAB_02bc3e30;
		if ((int)pUVar9.Length == 0) goto LAB_02bc3e34;
		if (this.writer == null) goto LAB_02bc3e30;
		Wardraft_Network_Items_NetWriter.Rotation(this.writer,pUVar9[0]);
		pWVar11 = this.writer;
		if (1 < (int)uVar6) {
			uVar12 = 1;
			lVar13 = 0x2c;
			lVar14 = 0x30;
			do {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar8 = Wardraft_Combat_CombatNetwork.poseP;
				if (pUVar8 == null) goto LAB_02bc3e30;
				if ((uint)pUVar8.Length <= uVar12) goto LAB_02bc3e34;
				if (pWVar11 == null) goto LAB_02bc3e30;
				puVar1 = (undefined8 *)((long)pUVar8.m_Items + lVar13 + -0x20);
				uVar17 = pUVar8[0].x;
				uVar18 = pUVar8[0].y;
				uVar20 = *puVar1;
				v_00.z = *(float *)(puVar1 + 1) - pUVar8[0].z;
				v_00.x = (float)uVar20 - (float)uVar17;
				v_00.y = (float)((ulong)uVar20 >> 0x20) - (float)uVar18;
				Wardraft_Network_Items_NetWriter.SmallVector(pWVar11,v_00);
				pUVar9 = Wardraft_Combat_CombatNetwork.poseQ;
				if (pUVar9 == null) goto LAB_02bc3e30;
				if ((uint)pUVar9.Length <= uVar12) goto LAB_02bc3e34;
				if (this.writer == null) goto LAB_02bc3e30;
				Wardraft_Network_Items_NetWriter.Rotation(this.writer, * ((long)&(((pUVar9.m_Items + -2)).obj).klass + lVar14));
				pWVar11 = this.writer;
				uVar12 = uVar12 + 1;
				lVar13 = lVar13 + 0xc;
				lVar14 = lVar14 + 0x10;
			} while (uVar6 != uVar12);
		}
		fVar15 = Wardraft_Combat_CorpseView.get_Age(c);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar24 = (double)(fVar15 * 10.0);
		dVar16 = (double)func_0x05699b50(dVar24,&SStack_a0);
		if (0.0 <= fVar15 * 10.0) {
			if (dVar16 == 0.5) {
				dVar16 = 1.0;
				goto LAB_02bc3c10;
			}
			dVar24 = (double)(long)(dVar24 + 0.5);
		}
		else if (dVar16 == -0.5) {
			dVar16 = -1.0;
		LAB_02bc3c10:
			dVar24 = (double)SStack_a0.Item1._0_8_;
			if (((long)(double)SStack_a0.Item1._0_8_ & 1U) != 0) {
				dVar24 = (double)SStack_a0.Item1._0_8_ + dVar16;
			}
		}
		else {
			dVar24 = (double)(long)(dVar24 + -0.5);
		}
		iVar7 = -0x80000000;
		if (dVar24 != INFINITY) {
			iVar7 = (int)dVar24;
		}
		if (0xfffe < iVar7) {
			iVar7 = 0xffff;
		}
		if (pWVar11 != null) {
			method_01 = 0x0;
			Wardraft_Network_Items_NetWriter.UShort(pWVar11,(ushort)iVar7 & ((ushort)(iVar7 >> 0x1f) ^ 0xffff));
			Wardraft_Combat_CombatNetwork.WriteHeadRest(this,c,method_01);
			if (this.writer != null) {
				payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
				Wardraft_Combat_CombatNetwork.Send(this,0xd6,payload,target,method);
				this._CorpsePosesSent_k__BackingField = this._CorpsePosesSent_k__BackingField + 1;
				if (target != 0) {
					return;
				}
				if (!final) {
					return;
				}
				__this_01 = this.FinalSent;
				iVar7 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
				}
				pUVar8 = Wardraft_Combat_CombatNetwork.poseP;
				if (pUVar8 != null) {
					if ((int)pUVar8.Length == 0) {
		LAB_02bc3e34:
						ThrowIndexOutOfRangeException();
					}
					UVar25 = pUVar8[0];
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
						pUVar8 = Wardraft_Combat_CombatNetwork.poseP;
						if (pUVar8 == null) goto LAB_02bc3e30;
					}
					uVar2 = (uint)pUVar8.Length;
					if ((int)uVar6 < 2) {
						if (uVar2 == 0) goto LAB_02bc3e34;
						pUVar10 = pUVar8.m_Items;
						pUVar3 = pUVar8.m_Items;
						pUVar4 = pUVar8.m_Items;
					}
					else {
						if (uVar2 < 2) goto LAB_02bc3e34;
						pUVar10 = pUVar8.m_Items + 1;
						pUVar3 = pUVar8.m_Items + 1;
						pUVar4 = pUVar8.m_Items + 1;
					}
					item2.x = pUVar10.x;
					item2.z = pUVar4.z;
					item2.y = pUVar3.y;
					adStack_b8[0] = 0.0;
					adStack_b8[1] = 0.0;
					adStack_b8[2] = 0.0;
					System_ValueTuple<Vector3,_Vector3>.ctor(adStack_b8,UVar25,item2, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
					if (__this_01 != null) {
						SStack_a0._8_8_ = adStack_b8[1];
						SStack_a0.Item1._0_8_ = adStack_b8[0];
						SStack_a0.Item2._4_8_ = adStack_b8[2];
						System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>.set_Item(__this_01,iVar7,&SStack_a0,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>_set_Item__);
						__this_00 =  UnityEngine_Component.GetComponent<object>(c,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar5 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar5) {
							if (__this_00 == null) goto LAB_02bc3e30;
							Wardraft_Combat_Gore_GoreHeadView.SettleAtFinalPose(__this_00);
						}
						return;
					}
				}
			}
		}
		LAB_02bc3e30:
		ThrowNullReferenceException();
	}

	private void OnCorpsePose(int sender, byte[] payload)
	{
		undefined8 *puVar1;
		float *pfVar2;
		uint uVar3;
		uint uVar4;
		long lVar5;
		UnityEngine_Vector3_o *pUVar6;
		UnityEngine_Vector3_o *pUVar7;
		byte bVar8;
		bool bVar9;
		ushort uVar10;
		ushort uVar11;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		MethodInfo *method_00;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar12;
		UnityEngine_Vector3_o *pUVar13;
		UnityEngine_Quaternion_array *pUVar14;
		System_Collections_Generic_Dictionary_int__ValueTuple_Vector3__Vector3___o *__this_01;
		ulong uVar15;
		UnityEngine_Vector3_array *pUVar16;
		long lVar17;
		Wardraft_Combat_CorpseView_o *__this_02;
		long lVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		float fVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Quaternion_o UVar25;
		UnityEngine_Vector3_o item2;
		UnityEngine_Vector3_array *pUStack_110;
		UnityEngine_Quaternion_array *pUStack_108;
		undefined8 uStack_100;
		UnityEngine_Quaternion_array *pUStack_f8;
		Wardraft_Network_Items_NetReader_o WStack_f0;
		undefined1 auStack_e0 [24];
		UnityEngine_Quaternion_array *pUStack_c8;
		UnityEngine_Vector3_array *pUStack_c0;
		UnityEngine_Quaternion_array *pUStack_b8;
		UnityEngine_Vector3_array *pUStack_b0;
		UnityEngine_Vector3_array *pUStack_a0;
		UnityEngine_Quaternion_array *pUStack_98;
		long lStack_88;

		method_00 = (ulong)(uint)sender;
		lVar5 = tpidr_el0;
		lStack_88 = *(long *)(lVar5 + 0x28);
		WStack_f0.data = 0x0;
		WStack_f0.position = 0;
		WStack_f0.failed = false;
		WStack_f0._13_3_ = 0;
		pUStack_a0 = 0x0;
		pUStack_98 = 0x0;
		pUStack_108 = 0x0;
		pUStack_110 = 0x0;
		pUStack_f8 = 0x0;
		uStack_100 = 0x0;
		Wardraft_Network_Items_NetReader.ctor(&WStack_f0,payload);
		bVar8 = Wardraft_Network_Items_NetReader.Byte(&WStack_f0);
		uVar4 = (uint)(bVar8 >> 1);
		uVar10 = Wardraft_Network_Items_NetReader.UShort(&WStack_f0);
		if (uVar4 == 0) goto LAB_02bc51e8;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar16 = Wardraft_Combat_CombatNetwork.poseP;
		if (pUVar16 == null) goto LAB_02bc55e8;
		if ((int)pUVar16.Length < (int)uVar4) goto LAB_02bc51e8;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pUVar16 = Wardraft_Combat_CombatNetwork.poseP;
		}
		UVar24 = Wardraft_Network_Items_NetReader.Vector3(&WStack_f0);
		if (pUVar16 == null) goto LAB_02bc55e8;
		if ((int)pUVar16.Length == 0) goto LAB_02bc55e4;
		uVar19 = (this._WorldOrigin_k__BackingField).x;
		uVar20 = (this._WorldOrigin_k__BackingField).y;
		fVar21 = (this._WorldOrigin_k__BackingField).z;
		pUVar16[0].x = UVar24.x + (float)uVar19;
		pUVar16[0].y = UVar24.y + (float)uVar20;
		pUVar16[0].z = UVar24.z + fVar21;
		pUVar14 = Wardraft_Combat_CombatNetwork.poseQ;
		UVar25 = Wardraft_Network_Items_NetReader.Rotation(&WStack_f0);
		if (pUVar14 == null) goto LAB_02bc55e8;
		if ((int)pUVar14.Length == 0) goto LAB_02bc55e4;
		pUVar14[0].x = UVar25.x;
		pUVar14[0].y = UVar25.y;
		pUVar14[0].z = UVar25.z;
		pUVar14[0].w = UVar25.w;
		if (3 < bVar8) {
			uVar15 = 1;
			lVar17 = 0x2c;
			uVar3 = uVar4;
			if (uVar4 < 3) {
				uVar3 = 2;
			}
			lVar18 = 0x30;
			do {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar16 = Wardraft_Combat_CombatNetwork.poseP;
				if (pUVar16 == null) goto LAB_02bc55e8;
				if ((int)pUVar16.Length == 0) goto LAB_02bc55e4;
				uVar22 = pUVar16[0].x;
				uVar23 = pUVar16[0].y;
				fVar21 = pUVar16[0].z;
				UVar24 = Wardraft_Network_Items_NetReader.SmallVector(&WStack_f0);
				if ((uint)pUVar16.Length <= uVar15) goto LAB_02bc55e4;
				puVar1 = (undefined8 *)((long)pUVar16.m_Items + lVar17 + -0x20);
				*puVar1 = CONCAT44((float)uVar23 + UVar24.y,(float)uVar22 + UVar24.x);
				*(float *)(puVar1 + 1) = fVar21 + UVar24.z;
				pUVar14 = Wardraft_Combat_CombatNetwork.poseQ;
				UVar25 = Wardraft_Network_Items_NetReader.Rotation(&WStack_f0);
				if (pUVar14 == null) goto LAB_02bc55e8;
				if ((uint)pUVar14.Length <= uVar15) goto LAB_02bc55e4;
				uVar15 = uVar15 + 1;
				pfVar2 = (float *)((long)&(((pUVar14.m_Items + -2)).obj). klass + lVar18);
				lVar17 = lVar17 + 0xc;
				lVar18 = lVar18 + 0x10;
				*pfVar2 = UVar25.x;
				pfVar2[1] = UVar25.y;
				pfVar2[2] = UVar25.z;
				pfVar2[3] = UVar25.w;
			} while (uVar3 != uVar15);
		}
		if (WStack_f0.failed != false) goto LAB_02bc51e8;
		bVar9 = Wardraft_Network_Items_NetReader.get_HasMore(&WStack_f0);
		fVar21 = 0.0;
		if (bVar9) {
			uVar11 = Wardraft_Network_Items_NetReader.UShort(&WStack_f0);
			fVar21 = (float)uVar11 / 10.0;
		}
		if (WStack_f0.failed != false) goto LAB_02bc51e8;
		Wardraft_Combat_CombatNetwork.ReadHeadRest(this,&WStack_f0,sender,method);
		__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,sender,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar9 = UnityEngine_Object.op_Inequality(__this_00,null);
		__this_02 = 0x0;
		if (bVar9) {
			if (__this_00 == null) goto LAB_02bc55e8;
			__this_02 = __this_00.corpse;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = UnityEngine_Object.op_Equality(__this_02,null);
		if (bVar9) {
		LAB_02bc5320:
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork.LateCorpseFix & bVar8) != 0) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar9) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (__this_00 == null) goto LAB_02bc55e8;
					bVar9 = Wardraft_Combat_PlayerCombatState.ShowLateCorpse(__this_00,Wardraft_Combat_CombatNetwork.poseP, Wardraft_Combat_CombatNetwork.poseQ,uVar4,fVar21);
					if (bVar9) {
						this._LateCorpsesShown_k__BackingField = this._LateCorpsesShown_k__BackingField + 1;
						__this_01 = this.FinalLocked;
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar12 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
						goto LAB_02bc53cc;
					}
				}
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork.LateCorpseFix & bVar8) != 0) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Equality(__this_00,null);
				if (!bVar9) {
					if (__this_00 == null) goto LAB_02bc55e8;
					if (__this_00._IsDead_k__BackingField != false) goto LAB_02bc51e8;
				}
				pUStack_108 = 0x0;
				pUStack_110 = 0x0;
				pUStack_f8 = 0x0;
				uStack_100 = 0x0;
				pUStack_110 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,uVar4);
				func_0x026009b8(&pUStack_110,pUStack_110);
				pUStack_108 =  func_0x02600adc(UnityEngine_Quaternion___TypeInfo,uVar4);
				func_0x026009b8((ulong)&pUStack_110 | 8);
				uStack_100 = CONCAT44(fVar21,uVar4);
				fVar21 = UnityEngine_Time.get_time();
				pUVar14 = pUStack_108;
				pUVar16 = pUStack_110;
				pUStack_f8 = CONCAT44(pUStack_f8._4_4_,fVar21);
				pUStack_98 = pUStack_f8;
				pUStack_a0 = uStack_100;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_Array.Copy( Wardraft_Combat_CombatNetwork.poseP, pUVar16,uVar4);
				System_Array.Copy( Wardraft_Combat_CombatNetwork.poseQ, pUVar14,uVar4);
				pUStack_b8 = pUStack_98;
				pUStack_c0 = pUStack_a0;
				if (this.pendingLateCorpses == null) goto LAB_02bc55e8;
				auStack_e0._0_8_ = pUVar16;
				auStack_e0._8_8_ = pUVar14;
				pUStack_c8 = pUStack_98;
				auStack_e0._16_8_ = pUStack_a0;
				System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>.set_Item(this.pendingLateCorpses,sender, auStack_e0,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>_set_Item__);
			}
		LAB_02bc51e8:
			if (*(long *)(lVar5 + 0x28) == lStack_88) {
				return;
			}
			FUN_05699c00();
		}
		if (__this_02 == null) goto LAB_02bc55e8;
		if (__this_02.active == false) goto LAB_02bc5320;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = Wardraft_Combat_CorpseView.DriveTo(__this_02,Wardraft_Combat_CombatNetwork.poseP, Wardraft_Combat_CombatNetwork.poseQ,uVar4,(uint)uVar10,(bool)(bVar8 & 1));
		if ((!bVar9) || (this._CorpsePosesApplied_k__BackingField = this._CorpsePosesApplied_k__BackingField + 1, (bVar8 & 1) == 0)) goto LAB_02bc51e8;
		__this_01 = this.FinalLocked;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar12 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
		LAB_02bc53cc:
		pUVar16 = pWVar12.poseP;
		if (pUVar16 != null) {
			if ((int)pUVar16.Length == 0) {
		LAB_02bc55e4:
				ThrowIndexOutOfRangeException();
			}
			UVar24 = pUVar16[0];
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pUVar16 = Wardraft_Combat_CombatNetwork.poseP;
				if (pUVar16 == null) goto LAB_02bc55e8;
			}
			uVar4 = (uint)pUVar16.Length;
			if (bVar8 < 4) {
				if (uVar4 == 0) goto LAB_02bc55e4;
				pUVar13 = pUVar16.m_Items;
				pUVar6 = pUVar16.m_Items;
				pUVar7 = pUVar16.m_Items;
			}
			else {
				if (uVar4 < 2) goto LAB_02bc55e4;
				pUVar13 = pUVar16.m_Items + 1;
				pUVar6 = pUVar16.m_Items + 1;
				pUVar7 = pUVar16.m_Items + 1;
			}
			item2.z = pUVar7.z;
			item2.y = pUVar6.y;
			item2.x = pUVar13.x;
			pUStack_c0 = 0x0;
			pUStack_b8 = 0x0;
			pUStack_b0 = 0x0;
			System_ValueTuple<Vector3,_Vector3>.ctor(&pUStack_c0,UVar24,item2, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
			if (__this_01 != null) {
				auStack_e0._8_8_ = pUStack_b8;
				auStack_e0._0_8_ = pUStack_c0;
				auStack_e0._16_8_ = pUStack_b0;
				System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>.set_Item(__this_01,sender,auStack_e0,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>_set_Item__);
				goto LAB_02bc51e8;
			}
		}
		LAB_02bc55e8:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static CombatNetwork get_Main()
	{
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatNetwork._Main_k__BackingField;
	}

	[CompilerGenerated]
	public static void set_Main(CombatNetwork value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_Combat_CombatNetwork._Main_k__BackingField;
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

	public static bool get_MeleeAllowed()
	{
		byte bVar1;
		System_Func_bool__o *pSVar2;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_Combat_CombatNetwork.MeleeBlocked;
		if (pSVar2 == null) {
			bVar1 = 1;
		}
		else {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar2 = Wardraft_Combat_CombatNetwork.MeleeBlocked;
			}
			bVar1 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			bVar1 = bVar1 ^ 1;
		}
		return (bool)(bVar1 & 1);
	}

	[CompilerGenerated]
	public ICombatTransport get_Transport()
	{
		return this._Transport_k__BackingField;
	}

	public bool get_Online()
	{
		ushort uVar1;
		undefined1 uVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Combat_ICombatTransport_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Combat_ICombatTransport_o *pWVar7;

		pWVar7 = this._Transport_k__BackingField;
		if (pWVar7 == null) {
			return false;
		}
		pWVar4 = pWVar7.klass;
		uVar1._0_1_ = (pWVar4._2).rank;
		uVar1._1_1_ = (pWVar4._2).minimumAlignment;
		uVar5 = (ulong)uVar1;
		if (uVar5 != 0) {
			piVar6 = &((pWVar4._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
					pVVar3 = pWVar4.vtable + *piVar6;
					goto LAB_02bc3854;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pVVar3 = (VirtualInvokeData *)func_0x025e35b8(pWVar7,Wardraft_Combat_ICombatTransport_TypeInfo,0);
		LAB_02bc3854:
		uVar2 = (*pVVar3.methodPtr)(pWVar7,pVVar3.method);
		return (bool)uVar2;
	}

	public int get_LocalActor()
	{
		ushort uVar1;
		int iVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Combat_ICombatTransport_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Combat_ICombatTransport_o *pWVar7;

		pWVar7 = this._Transport_k__BackingField;
		if (pWVar7 == null) {
			return 0;
		}
		pWVar4 = pWVar7.klass;
		uVar1._0_1_ = (pWVar4._2).rank;
		uVar1._1_1_ = (pWVar4._2).minimumAlignment;
		uVar5 = (ulong)uVar1;
		if (uVar5 != 0) {
			piVar6 = &((pWVar4._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
					pVVar3 = pWVar4.vtable + (*piVar6 + 1);
					goto LAB_02bc2f9c;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pVVar3 = (VirtualInvokeData *)func_0x025e35b8(pWVar7,Wardraft_Combat_ICombatTransport_TypeInfo,1);
		LAB_02bc2f9c:
		iVar2 = (*pVVar3.methodPtr)(pWVar7,pVVar3.method);
		return iVar2;
	}

	private string get_SessionId()
	{
		long *plVar1;
		undefined8 *puVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;

		plVar1 = (long *)func_0x02600b70(this._Transport_k__BackingField, Wardraft_Combat_ICombatSessionId_TypeInfo);
		pSVar4 = "";
		if (plVar1 != (long *)0x0) {
			lVar5 = *plVar1;
			uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
			if (uVar6 != 0) {
				piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
				do {
					if (*(Wardraft_Combat_ICombatSessionId_c **)(piVar7 + -2) == Wardraft_Combat_ICombatSessionId_TypeInfo) {
						puVar2 = (undefined8 *)(lVar5 + (long)*piVar7 * 0x10 + 0x138);
						goto LAB_02bc5930;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			puVar2 = (undefined8 *)func_0x025e35b8(plVar1,Wardraft_Combat_ICombatSessionId_TypeInfo,0);
		LAB_02bc5930:
			pSVar3 = (*(code *)*puVar2)(plVar1,puVar2[1]);
			pSVar4 = "";
			if (pSVar3 != null) {
				pSVar4 = pSVar3;
			}
		}
		return pSVar4;
	}

	private void TrackOwnActor()
	{
		uint uVar1;
		bool bVar2;
		int item;
		System_String_o *a;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_int__o *pSVar4;
		System_Int32_array *pSVar5;
		System_String_o **ppSVar6;

		a = Wardraft_Combat_CombatNetwork.get_SessionId(this,method);
		ppSVar6 = &this.ownActorsSession;
		bVar2 = System_String.op_Inequality(a,*ppSVar6);
		pMVar3 = extraout_x1_00;
		if (bVar2) {
			pSVar4 = this.ownActors;
			if (pSVar4 == null) goto LAB_02bc5a80;
			pSVar4._size = 0;
			pSVar4._version = pSVar4._version + 1;
			*ppSVar6 = a;
			func_0x026009b8(ppSVar6,a);
			pMVar3 = extraout_x1_01;
		}
		item = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar3);
		if (item < 1) {
			return;
		}
		if (this.ownActors != null) {
			bVar2 = System_Collections_Generic_List<int>.Contains(this.ownActors,item, Method_System_Collections_Generic_List<int>_Contains__);
			pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
			if (bVar2) {
				return;
			}
			pSVar4 = this.ownActors;
			if (pSVar4 != null) {
				pSVar5 = pSVar4._items;
				pSVar4._version = pSVar4._version + 1;
				if (pSVar5 != null) {
					uVar1 = pSVar4._size;
					if (uVar1 < (uint)pSVar5.Length) {
						pSVar4._size = uVar1 + 1;
						pSVar5[(int)uVar1] = item;
						return;
					}
					uVar1 = pSVar4._size;
					FUN_035f38b4(pSVar4,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pSVar5 = pSVar4._items;
					pSVar4._size = uVar1 + 1;
					if (pSVar5 != null) {
						pSVar5[(int)uVar1] = item;
						return;
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_02bc5a80:
		ThrowNullReferenceException();
	}

	public bool IsOwnActor(int actor)
	{
		bool bVar1;
		int iVar2;
		System_String_o *value;
		System_String_o *value_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		System_Func_int__string__o *pSVar3;
		System_Func_string__o *pSVar4;

		method_00 = (ulong)(uint)actor;
		if (actor == 0) {
		LAB_02bc5b70:
			bVar1 = false;
		}
		else {
			Wardraft_Combat_CombatNetwork.TrackOwnActor(this,method_00);
			iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_01);
			if (iVar2 != actor) {
				if (this.ownActors == null) {
		LAB_02bc5c44:
					ThrowNullReferenceException();
				}
				bVar1 = System_Collections_Generic_List<int>.Contains(this.ownActors,actor,  Method_System_Collections_Generic_List<int>_Contains__);
				if (!bVar1) goto LAB_02bc5b70;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
				}
				pSVar3 = Wardraft_Combat_CombatNetwork.UidOfActor;
				if (pSVar3 == null) {
					value = 0x0;
				}
				else {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
						pSVar3 = Wardraft_Combat_CombatNetwork.UidOfActor;
						if (pSVar3 == null) goto LAB_02bc5c44;
					}
					value =  (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,actor,pSVar3.method);
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
				}
				pSVar4 = Wardraft_Combat_CombatNetwork.LocalUid;
				if (pSVar4 == null) {
					value_00 = 0x0;
				}
				else {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
						pSVar4 = Wardraft_Combat_CombatNetwork.LocalUid;
						if (pSVar4 == null) goto LAB_02bc5c44;
					}
					value_00 =  (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
				}
				bVar1 = System_String.IsNullOrEmpty(value);
				if (((!bVar1) && (bVar1 = System_String.IsNullOrEmpty(value_00), !bVar1)) && (bVar1 = System_String.op_Inequality(value,value_00), bVar1)) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
					}
					Wardraft_Combat_CombatNetwork.OldActorRefusals = Wardraft_Combat_CombatNetwork.OldActorRefusals + 1;
					return false;
				}
			}
			bVar1 = true;
		}
		return bVar1;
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

	public ItemNetwork get_Items()
	{
		Wardraft_Network_Items_ItemNetwork_o *pWVar1;

		pWVar1 = this.items;
		if (pWVar1 == null) {
			pWVar1 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		}
		return pWVar1;
	}

	public void set_Items(ItemNetwork value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar4;

		ppWVar4 = &this.items;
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
	public int get_LocalHealth()
	{
		return this._LocalHealth_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LocalHealth(int value)
	{
		this._LocalHealth_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_LocalDead()
	{
		return this._LocalDead_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LocalDead(bool value)
	{
		this._LocalDead_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_LocalKilledBy()
	{
		return this._LocalKilledBy_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LocalKilledBy(int value)
	{
		this._LocalKilledBy_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public DamageCause get_LocalDeathCause()
	{
		return this._LocalDeathCause_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LocalDeathCause(DamageCause value)
	{
		this._LocalDeathCause_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_LocalKilledSelf()
	{
		return this._LocalKilledSelf_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LocalKilledSelf(bool value)
	{
		this._LocalKilledSelf_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public KillInfo get_LocalLastDeath()
	{
		bool bVar1;
		undefined7 uVar2;
		bool bVar3;
		bool bVar4;
		undefined1 uVar5;
		float fVar6;
		int iVar7;
		int iVar8;
		System_String_o *pSVar9;

		bVar3 = (this._LocalLastDeath_k__BackingField).self;
		bVar4 = (this._LocalLastDeath_k__BackingField).headshot;
		uVar5 = (this._LocalLastDeath_k__BackingField).field_0xb;
		fVar6 = (this._LocalLastDeath_k__BackingField).time;
		iVar7 = (this._LocalLastDeath_k__BackingField).victim;
		iVar8 = (this._LocalLastDeath_k__BackingField).killer;
		bVar1 = (this._LocalLastDeath_k__BackingField).thrown;
		uVar2 = *(undefined7 *)&(this._LocalLastDeath_k__BackingField).field_0x19;
		pSVar9 = (this._LocalLastDeath_k__BackingField).weapon;
		__return_storage_ptr__.cause = (this._LocalLastDeath_k__BackingField).cause;
		__return_storage_ptr__.self = bVar3;
		__return_storage_ptr__.headshot = bVar4;
		__return_storage_ptr__.field_0xb = uVar5;
		__return_storage_ptr__.time = fVar6;
		__return_storage_ptr__.victim = iVar7;
		__return_storage_ptr__.killer = iVar8;
		__return_storage_ptr__.thrown = bVar1;
		*(undefined7 *)&__return_storage_ptr__.field_0x19 = uVar2;
		__return_storage_ptr__.weapon = pSVar9;
		return;
	}

	[CompilerGenerated]
	private void set_LocalLastDeath(KillInfo value)
	{
		System_String_o **ppSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined7 uVar5;
		bool bVar6;
		bool bVar7;
		undefined1 uVar8;
		float fVar9;
		int iVar10;
		int iVar11;
		System_String_o *pSVar12;

		bVar6 = value.self;
		bVar7 = value.headshot;
		uVar8 = value.field_0xb;
		fVar9 = value.time;
		iVar10 = value.victim;
		iVar11 = value.killer;
		bVar4 = value.thrown;
		uVar5 = *(undefined7 *)&value.field_0x19;
		pSVar12 = value.weapon;
		ppSVar1 = &(this._LocalLastDeath_k__BackingField).weapon;
		(this._LocalLastDeath_k__BackingField).cause = value.cause;
		(this._LocalLastDeath_k__BackingField).self = bVar6;
		(this._LocalLastDeath_k__BackingField).headshot = bVar7;
		(this._LocalLastDeath_k__BackingField).field_0xb = uVar8;
		(this._LocalLastDeath_k__BackingField).time = fVar9;
		(this._LocalLastDeath_k__BackingField).victim = iVar10;
		(this._LocalLastDeath_k__BackingField).killer = iVar11;
		(this._LocalLastDeath_k__BackingField).thrown = bVar4;
		*(undefined7 *)&(this._LocalLastDeath_k__BackingField).field_0x19 = uVar5;
		(this._LocalLastDeath_k__BackingField).weapon = pSVar12;
		if (iRam0000000006032b30 != 0) {
			puVar2 = (ulong *)(((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar3 = '\x01';
				bVar4 = (bool)ExclusiveMonitorPass(puVar2,0x10);
				if (bVar4) {
					*puVar2 = *puVar2 | 1L << ((ulong)ppSVar1 >> 0xc & 0x3f);
					cVar3 = ExclusiveMonitorsStatus();
				}
			} while (cVar3 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public void add_PlayerKilled(Action<KillInfo> value)
	{
		System_Action_KillInfo__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_KillInfo__o *pSVar5;
		System_Action_KillInfo__o *a;

		a = this.PlayerKilled;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<KillInfo>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<KillInfo>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.PlayerKilled,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_PlayerKilled(Action<KillInfo> value)
	{
		System_Action_KillInfo__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_KillInfo__o *pSVar5;
		System_Action_KillInfo__o *source;

		source = this.PlayerKilled;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<KillInfo>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<KillInfo>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.PlayerKilled,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public float get_LocalProtectedUntil()
	{
		return this._LocalProtectedUntil_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LocalProtectedUntil(float value)
	{
		this._LocalProtectedUntil_k__BackingField = value;
		return;
	}

	public bool get_LocalProtected()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_time();
		return fVar1 < this._LocalProtectedUntil_k__BackingField;
	}

	[CompilerGenerated]
	public float get_LastDamageTime()
	{
		return this._LastDamageTime_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastDamageTime(float value)
	{
		this._LastDamageTime_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public void add_LocalDamaged(Action<LocalDamage> value)
	{
		System_Action_LocalDamage__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_LocalDamage__o *pSVar5;
		System_Action_LocalDamage__o *a;

		a = this.LocalDamaged;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<LocalDamage>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<LocalDamage>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.LocalDamaged,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_LocalDamaged(Action<LocalDamage> value)
	{
		System_Action_LocalDamage__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_LocalDamage__o *pSVar5;
		System_Action_LocalDamage__o *source;

		source = this.LocalDamaged;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<LocalDamage>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<LocalDamage>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.LocalDamaged,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_LocalDied(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = this.LocalDied;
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
			pSVar5 = func_0x025c3720(&this.LocalDied,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_LocalDied(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = this.LocalDied;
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
			pSVar5 = func_0x025c3720(&this.LocalDied,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_LocalRespawned(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.LocalRespawned;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.LocalRespawned,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_LocalRespawned(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.LocalRespawned;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.LocalRespawned,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_LocalHealed(Action<int, int, bool> value)
	{
		System_Action_int__int__bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__int__bool__o *pSVar5;
		System_Action_int__int__bool__o *a;

		a = this.LocalHealed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int,_int,_bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_int,_bool>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.LocalHealed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_LocalHealed(Action<int, int, bool> value)
	{
		System_Action_int__int__bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__int__bool__o *pSVar5;
		System_Action_int__int__bool__o *source;

		source = this.LocalHealed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int,_int,_bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_int,_bool>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.LocalHealed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_KillConfirmed(Action<int, bool> value)
	{
		System_Action_int__bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__bool__o *pSVar5;
		System_Action_int__bool__o *a;

		a = this.KillConfirmed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int,_bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_bool>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.KillConfirmed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_KillConfirmed(Action<int, bool> value)
	{
		System_Action_int__bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__bool__o *pSVar5;
		System_Action_int__bool__o *source;

		source = this.KillConfirmed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int,_bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_bool>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.KillConfirmed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public KillInfo get_LastConfirmedKill()
	{
		bool bVar1;
		undefined7 uVar2;
		bool bVar3;
		bool bVar4;
		undefined1 uVar5;
		float fVar6;
		int iVar7;
		int iVar8;
		System_String_o *pSVar9;

		bVar3 = (this._LastConfirmedKill_k__BackingField).self;
		bVar4 = (this._LastConfirmedKill_k__BackingField).headshot;
		uVar5 = (this._LastConfirmedKill_k__BackingField).field_0xb;
		fVar6 = (this._LastConfirmedKill_k__BackingField).time;
		iVar7 = (this._LastConfirmedKill_k__BackingField).victim;
		iVar8 = (this._LastConfirmedKill_k__BackingField).killer;
		bVar1 = (this._LastConfirmedKill_k__BackingField).thrown;
		uVar2 = *(undefined7 *)&(this._LastConfirmedKill_k__BackingField).field_0x19;
		pSVar9 = (this._LastConfirmedKill_k__BackingField).weapon;
		__return_storage_ptr__.cause = (this._LastConfirmedKill_k__BackingField).cause;
		__return_storage_ptr__.self = bVar3;
		__return_storage_ptr__.headshot = bVar4;
		__return_storage_ptr__.field_0xb = uVar5;
		__return_storage_ptr__.time = fVar6;
		__return_storage_ptr__.victim = iVar7;
		__return_storage_ptr__.killer = iVar8;
		__return_storage_ptr__.thrown = bVar1;
		*(undefined7 *)&__return_storage_ptr__.field_0x19 = uVar2;
		__return_storage_ptr__.weapon = pSVar9;
		return;
	}

	[CompilerGenerated]
	private void set_LastConfirmedKill(KillInfo value)
	{
		System_String_o **ppSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined7 uVar5;
		bool bVar6;
		bool bVar7;
		undefined1 uVar8;
		float fVar9;
		int iVar10;
		int iVar11;
		System_String_o *pSVar12;

		bVar6 = value.self;
		bVar7 = value.headshot;
		uVar8 = value.field_0xb;
		fVar9 = value.time;
		iVar10 = value.victim;
		iVar11 = value.killer;
		bVar4 = value.thrown;
		uVar5 = *(undefined7 *)&value.field_0x19;
		pSVar12 = value.weapon;
		ppSVar1 = &(this._LastConfirmedKill_k__BackingField).weapon;
		(this._LastConfirmedKill_k__BackingField).cause = value.cause;
		(this._LastConfirmedKill_k__BackingField).self = bVar6;
		(this._LastConfirmedKill_k__BackingField).headshot = bVar7;
		(this._LastConfirmedKill_k__BackingField).field_0xb = uVar8;
		(this._LastConfirmedKill_k__BackingField).time = fVar9;
		(this._LastConfirmedKill_k__BackingField).victim = iVar10;
		(this._LastConfirmedKill_k__BackingField).killer = iVar11;
		(this._LastConfirmedKill_k__BackingField).thrown = bVar4;
		*(undefined7 *)&(this._LastConfirmedKill_k__BackingField).field_0x19 = uVar5;
		(this._LastConfirmedKill_k__BackingField).weapon = pSVar12;
		if (iRam0000000006032b30 != 0) {
			puVar2 = (ulong *)(((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar3 = '\x01';
				bVar4 = (bool)ExclusiveMonitorPass(puVar2,0x10);
				if (bVar4) {
					*puVar2 = *puVar2 | 1L << ((ulong)ppSVar1 >> 0xc & 0x3f);
					cVar3 = ExclusiveMonitorsStatus();
				}
			} while (cVar3 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public void add_HitLanded(Action<HitZone, Gun> value)
	{
		System_Action_HitZone__Gun__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HitZone__Gun__o *pSVar5;
		System_Action_HitZone__Gun__o *a;

		a = this.HitLanded;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<HitZone,_Gun>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HitZone,_Gun>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.HitLanded,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_HitLanded(Action<HitZone, Gun> value)
	{
		System_Action_HitZone__Gun__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HitZone__Gun__o *pSVar5;
		System_Action_HitZone__Gun__o *source;

		source = this.HitLanded;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<HitZone,_Gun>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HitZone,_Gun>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.HitLanded,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_HitPointLanded(Action<Vector3, HitZone, Gun> value)
	{
		System_Action_Vector3__HitZone__Gun__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Vector3__HitZone__Gun__o *pSVar5;
		System_Action_Vector3__HitZone__Gun__o *a;

		a = this.HitPointLanded;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Vector3,_HitZone,_Gun>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.HitPointLanded,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_HitPointLanded(Action<Vector3, HitZone, Gun> value)
	{
		System_Action_Vector3__HitZone__Gun__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Vector3__HitZone__Gun__o *pSVar5;
		System_Action_Vector3__HitZone__Gun__o *source;

		source = this.HitPointLanded;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Vector3,_HitZone,_Gun>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.HitPointLanded,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void add_AnyHitLanded(Action<Vector3, HitZone, Gun> value)
	{
		System_Action_Vector3__HitZone__Gun__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Vector3__HitZone__Gun__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_Vector3__HitZone__Gun__o *a;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		a = Wardraft_Combat_CombatNetwork.AnyHitLanded;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Vector3,_HitZone,_Gun>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_CombatNetwork.AnyHitLanded, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_AnyHitLanded(Action<Vector3, HitZone, Gun> value)
	{
		System_Action_Vector3__HitZone__Gun__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Vector3__HitZone__Gun__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_Vector3__HitZone__Gun__o *source;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		source = Wardraft_Combat_CombatNetwork.AnyHitLanded;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Vector3,_HitZone,_Gun>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_CombatNetwork.AnyHitLanded, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static int get_LastLandedFrame()
	{
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatNetwork._LastLandedFrame_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastLandedFrame(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		Wardraft_Combat_CombatNetwork._LastLandedFrame_k__BackingField = value;
		return;
	}

	private void RaiseLanded(Vector3 point, HitZone zone, Gun gun)
	{
		System_Action_Vector3__HitZone__Gun__c *pSVar1;
		int iVar2;
		Wardraft_Combat_CombatNetwork_c *pWVar3;
		System_Action_Vector3__HitZone__Gun__o *pSVar4;
		long lVar5;
		long lVar6;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar7;
		ulong uVar8;
		long lVar9;
		ulong uVar10;

		iVar2 = UnityEngine_Time.get_frameCount();
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Combat_CombatNetwork_TypeInfo;
		pWVar7 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
		pWVar7._LastLandedFrame_k__BackingField = iVar2;
		if (pWVar7.AnyHitLanded != null) {
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar7 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
				pWVar3 = Wardraft_Combat_CombatNetwork_TypeInfo;
			}
			if (pWVar7.TestLandedOnly != null) {
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
					pWVar3 = Wardraft_Combat_CombatNetwork_TypeInfo;
				}
				if (this != pWVar7.TestLandedOnly) {
					return;
				}
			}
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Combat_CombatNetwork_TypeInfo;
			}
			pSVar4 = pWVar3.static_fields.AnyHitLanded;
			if ((pSVar4 == null) || (lVar5 = (*(pSVar4.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar4,(pSVar4.klass.vtable)._9_GetInvocationList.method), lVar5 == 0))
			{
				ThrowNullReferenceException();
			}
			if (0 < (int)*(ulong *)(lVar5 + 0x18)) {
				uVar10 = 0;
				uVar8 = *(ulong *)(lVar5 + 0x18) & 0xffffffff;
				do {
					pSVar1 = System_Action<Vector3,_HitZone,_Gun>_TypeInfo;
					lVar9 = *(long *)(lVar5 + 0x20 + uVar10 * 8);
					lVar6 = func_0x02600b70(lVar9,System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
					if (lVar6 == 0) {
						ThrowInvalidCastException(lVar9,pSVar1);
					}
					(**(code **)(lVar6 + 0x18)) (point.x,point.y,point.z,*(undefined8 *)(lVar6 + 0x40),zone,gun, *(undefined8 *)(lVar6 + 0x28));
					uVar8 = (ulong)*(uint *)(lVar5 + 0x18);
					uVar10 = uVar10 + 1;
				} while ((long)uVar10 < (long)(int)*(uint *)(lVar5 + 0x18));
			}
		}
		return;
	}

	[CompilerGenerated]
	public void add_HitConfirmed(Action<Vector3, HitZone, Gun> value)
	{
		System_Action_Vector3__HitZone__Gun__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Vector3__HitZone__Gun__o *pSVar5;
		System_Action_Vector3__HitZone__Gun__o *a;

		a = this.HitConfirmed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Vector3,_HitZone,_Gun>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.HitConfirmed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_HitConfirmed(Action<Vector3, HitZone, Gun> value)
	{
		System_Action_Vector3__HitZone__Gun__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Vector3__HitZone__Gun__o *pSVar5;
		System_Action_Vector3__HitZone__Gun__o *source;

		source = this.HitConfirmed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Vector3,_HitZone,_Gun>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.HitConfirmed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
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
	public int get_HitsSent()
	{
		return this._HitsSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HitsSent(int value)
	{
		this._HitsSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_HitsBroadcastFallback()
	{
		return this._HitsBroadcastFallback_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HitsBroadcastFallback(int value)
	{
		this._HitsBroadcastFallback_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_HitsConfirmed()
	{
		return this._HitsConfirmed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HitsConfirmed(int value)
	{
		this._HitsConfirmed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_KillsConfirmed()
	{
		return this._KillsConfirmed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_KillsConfirmed(int value)
	{
		this._KillsConfirmed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_HandlerErrors()
	{
		return this._HandlerErrors_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HandlerErrors(int value)
	{
		this._HandlerErrors_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_HealsSent()
	{
		return this._HealsSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HealsSent(int value)
	{
		this._HealsSent_k__BackingField = value;
		return;
	}

	public void .ctor(ICombatTransport transport, string name = "CombatNetwork")
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_int__ValueTuple_Vector3__Vector3___o *__this_00;
		System_Collections_Generic_Dictionary_int__ValueTuple_Vector3__Vector3___o **ppSVar4;
		Wardraft_Combat_ICombatTransport_o *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>_TypeInfo,transport);
		System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>__ctor__);
		ppSVar4 = &this.FinalSent;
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

	private static GunData DefaultGunLookup(int itemId)
	{
		bool bVar1;
		Wardraft_Network_Items_ItemNetwork_o *this;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Weapons_GunData_o *pWVar2;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_Gun_o *pWVar3;
		Wardraft_Network_Items_NetworkedGun_o *x_00;

		if (itemId < 1) {
		LAB_02bc6f40:
			x = 0x0;
		}
		else {
			this = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			if (this == null) goto LAB_02bc6f40;
			x = Wardraft_Network_Items_ItemNetwork.Find(this,itemId);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pWVar2 = 0x0;
		if (bVar1) {
			if (x == null) {
		LAB_02bc6fc4:
				ThrowNullReferenceException();
			}
			x_00 = x._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			pWVar2 = 0x0;
			if (bVar1) {
				if ((x._Gun_k__BackingField == null) || (pWVar3 = x._Gun_k__BackingField.gun, pWVar3 == null)) goto LAB_02bc6fc4;
				pWVar2 = pWVar3.data;
			}
		}
		return pWVar2;
	}

	private void Raise<T>(Action<T> e, T a)
	{
		// compiled for CombatNetwork.Raise<int>
		long lVar1;
		long lVar2;
		ulong uVar3;
		long lVar4;
		long lVar5;
		ulong uVar6;

		if (*(long *)(method + 0x38) == 0) {
			func_0x025e3510(method);
		}
		if (e != null) {
			lVar1 = (*(e.klass.vtable)._9_GetInvocationList.methodPtr) (e,(e.klass.vtable)._9_GetInvocationList.method);
			if (0 < (int)*(ulong *)(lVar1 + 0x18)) {
				uVar6 = 0;
				uVar3 = *(ulong *)(lVar1 + 0x18) & 0xffffffff;
				do {
					lVar4 = *(long *)(lVar1 + 0x20 + uVar6 * 8);
					lVar5 = **(long **)(method + 0x38);
					if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
						lVar5 = func_0x025e34b4(lVar5);
					}
					lVar2 = func_0x02600b70(lVar4,lVar5);
					if (lVar2 == 0) {
						ThrowInvalidCastException(lVar4,lVar5);
					}
					lVar5 = **(long **)(method + 0x38);
					if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
						lVar5 = func_0x025e34b4(lVar5);
					}
					lVar2 = func_0x02600b70(lVar4,lVar5);
					if (lVar2 == 0) {
						ThrowInvalidCastException(lVar4,lVar5);
					}
					(**(code **)(lVar2 + 0x18))(*(undefined8 *)(lVar2 + 0x40),a,*(undefined8 *)(lVar2 + 0x28));
					uVar3 = (ulong)*(uint *)(lVar1 + 0x18);
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)*(uint *)(lVar1 + 0x18));
			}
		}
		return;
	}

	private void Raise<T1, T2>(Action<T1, T2> e, T1 a, T2 b)
	{
		// compiled for CombatNetwork.Raise<ByteEnum, object>
		long lVar1;
		long lVar2;
		ulong uVar3;
		long lVar4;
		long lVar5;
		ulong uVar6;

		if (*(long *)(method + 0x38) == 0) {
			func_0x025e3510(method);
		}
		if (e != null) {
			lVar1 = (*(e.klass.vtable)._9_GetInvocationList.methodPtr) (e,(e.klass.vtable)._9_GetInvocationList.method);
			if (0 < (int)*(ulong *)(lVar1 + 0x18)) {
				uVar6 = 0;
				uVar3 = *(ulong *)(lVar1 + 0x18) & 0xffffffff;
				do {
					lVar4 = *(long *)(lVar1 + 0x20 + uVar6 * 8);
					lVar5 = **(long **)(method + 0x38);
					if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
						lVar5 = func_0x025e34b4(lVar5);
					}
					lVar2 = func_0x02600b70(lVar4,lVar5);
					if (lVar2 == 0) {
						ThrowInvalidCastException(lVar4,lVar5);
					}
					lVar5 = **(long **)(method + 0x38);
					if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
						lVar5 = func_0x025e34b4(lVar5);
					}
					lVar2 = func_0x02600b70(lVar4,lVar5);
					if (lVar2 == 0) {
						ThrowInvalidCastException(lVar4,lVar5);
					}
					(**(code **)(lVar2 + 0x18))(*(undefined8 *)(lVar2 + 0x40),a,b,*(undefined8 *)(lVar2 + 0x28));
					uVar3 = (ulong)*(uint *)(lVar1 + 0x18);
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)*(uint *)(lVar1 + 0x18));
			}
		}
		return;
	}

	private void Raise<T1, T2, T3>(Action<T1, T2, T3> e, T1 a, T2 b, T3 c)
	{
		// compiled for CombatNetwork.Raise<int, int, bool>
		long lVar1;
		long lVar2;
		ulong uVar3;
		long lVar4;
		long lVar5;
		ulong uVar6;

		if (*(long *)(method + 0x38) == 0) {
			func_0x025e3510(method,e,a,b);
		}
		if (e != null) {
			lVar1 = (*(e.klass.vtable)._9_GetInvocationList.methodPtr) (e,(e.klass.vtable)._9_GetInvocationList.method);
			if (0 < (int)*(ulong *)(lVar1 + 0x18)) {
				uVar6 = 0;
				uVar3 = *(ulong *)(lVar1 + 0x18) & 0xffffffff;
				do {
					lVar4 = *(long *)(lVar1 + 0x20 + uVar6 * 8);
					lVar5 = **(long **)(method + 0x38);
					if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
						lVar5 = func_0x025e34b4(lVar5);
					}
					lVar2 = func_0x02600b70(lVar4,lVar5);
					if (lVar2 == 0) {
						ThrowInvalidCastException(lVar4,lVar5);
					}
					lVar5 = **(long **)(method + 0x38);
					if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
						lVar5 = func_0x025e34b4(lVar5);
					}
					lVar2 = func_0x02600b70(lVar4,lVar5);
					if (lVar2 == 0) {
						ThrowInvalidCastException(lVar4,lVar5);
					}
					(**(code **)(lVar2 + 0x18)) (*(undefined8 *)(lVar2 + 0x40),a,b,c,*(undefined8 *)(lVar2 + 0x28));
					uVar3 = (ulong)*(uint *)(lVar1 + 0x18);
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)*(uint *)(lVar1 + 0x18));
			}
		}
		return;
	}

	private void Raise(Action e)
	{
		long lVar1;
		undefined8 *puVar2;
		ulong uVar3;
		ulong uVar4;

		if (e != null) {
			lVar1 = (*(e.klass.vtable)._9_GetInvocationList.methodPtr) (e,(e.klass.vtable)._9_GetInvocationList.method);
			if (0 < (int)*(ulong *)(lVar1 + 0x18)) {
				uVar4 = 0;
				uVar3 = *(ulong *)(lVar1 + 0x18) & 0xffffffff;
				do {
					puVar2 = *(undefined8 **)(lVar1 + 0x20 + uVar4 * 8);
					if (*puVar2 != System_Action_TypeInfo) {
						ThrowInvalidCastException();
					}
					(*(code *)puVar2[3])(puVar2[8],puVar2[5]);
					uVar3 = (ulong)*(uint *)(lVar1 + 0x18);
					uVar4 = uVar4 + 1;
				} while ((long)uVar4 < (long)(int)*(uint *)(lVar1 + 0x18));
			}
		}
		return;
	}

	[CompilerGenerated]
	public int get_EarlyStatesApplied()
	{
		return this._EarlyStatesApplied_k__BackingField;
	}

	[CompilerGenerated]
	private void set_EarlyStatesApplied(int value)
	{
		this._EarlyStatesApplied_k__BackingField = value;
		return;
	}

	public void Register(PlayerCombatState player)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		System_ValueTuple_int__bool__int__float__ulong__float__o SStack_50;

		SStack_50.Item3 = 0;
		SStack_50.Item4 = 0.0;
		SStack_50.Item1 = 0;
		SStack_50.Item2 = false;
		SStack_50._5_3_ = 0;
		SStack_50.Item6 = 0.0;
		SStack_50._28_4_ = 0;
		SStack_50.Item5 = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(player,null);
		if (!bVar1) {
			if ((player == null) || (this.players == null))
			{
		LAB_02bc730c:
				ThrowNullReferenceException();
			}
			System_Collections_Generic_Dictionary<int,_object>.set_Item(this.players, player._Actor_k__BackingField,player,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_set_Item__);
			if (player._IsLocal_k__BackingField == false) {
				if (this.earlyStates == null) goto LAB_02bc730c;
				bVar1 = System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.TryGetValue(this.earlyStates,player._Actor_k__BackingField,&SStack_50,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_TryGetValue__);
				if (bVar1) {
					if (this.earlyStates == null) goto LAB_02bc730c;
					System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.Remove(this.earlyStates,player._Actor_k__BackingField,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_Remove__);
					fVar2 = UnityEngine_Time.get_time();
					if (fVar2 - SStack_50.Item6 < 30.0) {
						fVar2 = SStack_50.Item4;
						fVar3 = UnityEngine_Time.get_time();
						fVar2 = fVar2 - (fVar3 - SStack_50.Item6);
						if (fVar2 <= 0.0) {
							fVar2 = 0.0;
						}
						Wardraft_Combat_PlayerCombatState.ApplyState(player,SStack_50.Item1,(bool)(SStack_50.Item2 & 1),SStack_50.Item3,fVar2, SStack_50.Item5);
						this._EarlyStatesApplied_k__BackingField = this._EarlyStatesApplied_k__BackingField + 1;
					}
				}
			}
			else {
				Wardraft_Combat_PlayerCombatState.SyncFromLocal(player,this);
			}
		}
		return;
	}

	public void Unregister(PlayerCombatState player)
	{
		UnityEngine_Object_o *x;
		bool bVar1;
		UnityEngine_Object_o *pUStack_28;

		pUStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(player,null);
		if (bVar1) {
			if ((player == null) || (this.players == null))
			{
		LAB_02bc7408:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.players, player._Actor_k__BackingField,(Il2CppObject **)&pUStack_28,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_TryGetValue__);
			x = pUStack_28;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,player);
				if (bVar1) {
					if (this.players == null) goto LAB_02bc7408;
					System_Collections_Generic_Dictionary<int,_object>.Remove(this.players, player._Actor_k__BackingField,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_Remove__);
				}
			}
		}
		return;
	}

	public PlayerCombatState FindPlayer(int actor)
	{
		Wardraft_Combat_PlayerCombatState_o *x;
		bool bVar1;
		Wardraft_Combat_PlayerCombatState_o *pWStack_28;

		pWStack_28 = 0x0;
		bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.players,actor, (Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_TryGetValue__);
		x = pWStack_28;
		if (bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				pWStack_28 = 0x0;
			}
		}
		else {
			pWStack_28 = 0x0;
		}
		return pWStack_28;
	}

	public Dictionary.ValueCollection<int, PlayerCombatState> get_Players()
	{
		MethodInfo *pMVar1;
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *pSVar2;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSVar3;
		MethodInfo *extraout_x1;

		pMVar1 = Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Values__;
		pSVar2 = this.players;
		if (pSVar2 != null) {
			pSVar3 = pSVar2._values;
			if (pSVar3 == null) {
				if ((*(byte *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Values__ + 0x20) + 0xc0) + 0xe0) + 0x135) & 1) == 0) {
					func_0x025e34b4();
				}
				pSVar3 =  func_0x02600c80();
				FUN_03c2efc8(pSVar3,pSVar2,*(undefined8 *)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0xe8));
				pSVar2._values = pSVar3;
				func_0x026009b8(&pSVar2._values,pSVar3);
				pSVar3 = pSVar2._values;
			}
			return pSVar3;
		}
		ThrowNullReferenceException(0,method);
	}

	public string PlayerName(int actor)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Combat_PlayerNames_c *pWVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_Dictionary_int__object__o *pSVar5;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Combat_PlayerNames_StaticFields *pWVar6;
		System_Func_int__string__o *pSVar7;
		System_String_o *pSStack_40;
		System_String_o *apSStack_38 [2];
		int iStack_24;

		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		iStack_24 = actor;
		pSStack_40 = 0x0;
		apSStack_38[0] = 0x0;
		if (actor < 1) {
			return "PLAYER";
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		bVar2 = Wardraft_Combat_PlayerNames.IsLocal(actor,method_00);
		if (bVar2) {
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			pSVar4 = Wardraft_Combat_PlayerNames.get_LocalSaved(pWVar3);
			if (pSVar4 != null) {
				pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				pSVar4 = Wardraft_Combat_PlayerNames.get_LocalSaved(pWVar3);
				return pSVar4;
			}
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_PlayerNames.cacheVersion;
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_PlayerNames_TypeInfo.static_fields;
		pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
		if (iVar1 != pWVar6._Version_k__BackingField) {
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_PlayerNames_TypeInfo.static_fields;
			}
			if (pWVar6.cache == null) goto LAB_02c1b568;
			System_Collections_Generic_Dictionary<int,_object>.Clear(pWVar6.cache,  Method_System_Collections_Generic_Dictionary<int,_string>_Clear__);
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
			Wardraft_Combat_PlayerNames.cacheVersion = Wardraft_Combat_PlayerNames._Version_k__BackingField;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
		}
		pSVar5 = pWVar3.static_fields.cache;
		if (pSVar5 != null) {
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,actor,(Il2CppObject **)apSStack_38,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
			if (bVar2) {
				return apSStack_38[0];
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Combat_PlayerNames.Custom;
			if (pSVar7 == null) {
				pSVar4 = 0x0;
			}
			else {
				pSVar4 =  (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,iStack_24,pSVar7.method);
			}
			apSStack_38[0] = Wardraft_Player_NameRules.Display(pSVar4);
			if (apSStack_38[0] == null) {
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 =  Wardraft_Combat_PlayerNames.departed;
				if (pSVar5 == null) goto LAB_02c1b568;
				bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,iStack_24,(Il2CppObject **)&pSStack_40,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
				if (bVar2) {
					apSStack_38[0] = Wardraft_Player_NameRules.Display(pSStack_40);
				}
				if (apSStack_38[0] == null) {
					if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 =  Wardraft_Combat_PlayerNames.fallback;
					if (pSVar5 == null) goto LAB_02c1b568;
					bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,iStack_24,(Il2CppObject **)apSStack_38,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
					if (!bVar2) {
						pSVar4 = System_Int32.ToString((int)&iStack_24);
						apSStack_38[0] = System_String.Concat("PLAYER ",pSVar4);
						if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo);
						}
						pSVar5 =  Wardraft_Combat_PlayerNames.fallback;
						if (pSVar5 == null) goto LAB_02c1b568;
						System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar5,iStack_24,apSStack_38[0],  Method_System_Collections_Generic_Dictionary<int,_string>_set_Item__);
					}
				}
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  Wardraft_Combat_PlayerNames.cache;
			if (pSVar5 != null) {
				System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar5,iStack_24,apSStack_38[0],  Method_System_Collections_Generic_Dictionary<int,_string>_set_Item__);
				return apSStack_38[0];
			}
		}
		LAB_02c1b568:
		ThrowNullReferenceException();
	}

	public void Tick()
	{
		uint uVar1;
		UnityEngine_Vector3_array *p;
		float n;
		bool bVar2;
		int iVar3;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar4;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_03;
		UnityEngine_Quaternion_array *q;
		UnityEngine_Quaternion_array *in_x2;
		MethodInfo *in_x4;
		char cVar5;
		System_Int32_array *pSVar6;
		long lVar7;
		System_Collections_Generic_List_int__o *__this_01;
		System_Collections_Generic_Dictionary_int__ValueTuple_Vector3__Vector3___o *__this_02;
		Wardraft_Combat_CorpseView_o *x;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o item2;
		undefined1 auStack_148 [8];
		void *pvStack_140;
		Il2CppObject *pIStack_138;
		undefined1 auStack_130 [48];
		UnityEngine_Quaternion_o UStack_100;
		undefined1 auStack_f0 [8];
		undefined8 uStack_e8;
		Il2CppObject *apIStack_e0 [2];
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Il2CppObject *pIStack_c0;
		UnityEngine_Vector3_array *pUStack_b8;
		UnityEngine_Quaternion_array *pUStack_b0;
		undefined8 uStack_a8;
		UnityEngine_Quaternion_o UStack_a0;

		bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method);
		pMVar4 = extraout_x1_01;
		if ((this.wasOnline != bVar2) && (this.wasOnline = bVar2, bVar2)) {
			this._LocalDead_k__BackingField = false;
			this._LocalHealth_k__BackingField = this.maxHealth;
			this._LastDamageTime_k__BackingField = -1000.0;
			if (this.Stats == null) {
		LAB_02bc760c:
				ThrowNullReferenceException();
			}
			Wardraft_Combat_MatchStats.Clear(this.Stats);
			if (this.confirmedShots == null) goto LAB_02bc760c;
			System_Collections_Generic_Dictionary<int,_ValueTuple<int,_float>>.Clear(this.confirmedShots,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_float>>_Clear__);
			if (this.earlyStates == null) goto LAB_02bc760c;
			System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.Clear(this.earlyStates,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_Clear__);
			if (this.remoteLife == null) goto LAB_02bc760c;
			System_Collections_Generic_Dictionary<int,_int>.Clear(this.remoteLife, Method_System_Collections_Generic_Dictionary<int,_int>_Clear__);
			if (this.Grenades == null) goto LAB_02bc760c;
			Wardraft_Combat_GrenadeLedger.Reset(this.Grenades);
			this._LocalLife_k__BackingField = 1;
			fVar10 = UnityEngine_Time.get_unscaledTime();
			this.nextHeartbeat = fVar10 + 4.0;
			Wardraft_Combat_CombatNetwork.ClearLeaverBodies(this,method_00);
			pMVar4 = Method_System_Array_Empty<byte>__;
			lVar7 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
			if (lVar7 == 0) {
				func_0x025e3510(Method_System_Array_Empty<byte>__);
				lVar7 = *(long *)(pMVar4 + 0x38);
			}
			lVar7 = *(long *)(lVar7 + 0x10);
			if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
				lVar7 = func_0x025e34b4();
			}
			if (*(int *)(lVar7 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar7 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
			if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
				lVar7 = func_0x025e34b4();
			}
			in_x2 = **(undefined8 **)(lVar7 + 0xb8);
			Wardraft_Combat_CombatNetwork.Send(this,0xa5,in_x2,0,in_x4);
			pMVar4 = extraout_x1_02;
		}
		Wardraft_Combat_CombatNetwork.HookItems(this,pMVar4);
		Wardraft_Combat_CombatNetwork.TickRegen(this,method_01);
		Wardraft_Combat_CombatNetwork.TickHeartbeat(this,method_02);
		Wardraft_Combat_CombatNetwork.TickLeavers(this,method_03);
		Wardraft_Combat_CombatNetwork.TickCorpseStream(this,method_04);
		pMVar4 = extraout_x1_03;
		auStack_f0 = (undefined1  [8])0x0;
		uStack_e8._0_4_ = 0;
		uStack_e8._4_4_ = 0;
		uStack_a8._0_4_ = 0.0;
		uStack_a8._4_4_ = 0.0;
		pUStack_b0 = 0x0;
		UStack_a0.z = 0.0;
		UStack_a0.w = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		pUStack_b8 = 0x0;
		pIStack_c0 = 0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		auStack_d0 = (undefined1  [8])0x0;
		apIStack_e0[0] = 0x0;
		Wardraft_Combat_CombatNetwork.TickHeadRest(this,pMVar4);
		if (this.pendingLateCorpses != null) {
			iVar3 = System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>.get_Count(this.pendingLateCorpses,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>_get_Count__);
			if (iVar3 != 0) {
				if (this.pendingLateCorpses == null) goto LAB_02bc4570;
				System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>.GetEnumerator(auStack_130, this.pendingLateCorpses,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>_GetEnumerator__);
				__this_01 = 0x0;
				uStack_c8 = (void *)auStack_130._8_8_;
				auStack_d0 = (undefined1  [8])auStack_130._0_8_;
				pUStack_b8 = auStack_130._24_8_;
				pIStack_c0 = auStack_130._16_8_;
				uStack_a8._0_4_ = (float)auStack_130._40_4_;
				uStack_a8._4_4_ = (float)auStack_130._44_4_;
				pUStack_b0 = auStack_130._32_8_;
				UStack_a0.z = UStack_100.z;
				UStack_a0.w = UStack_100.w;
				UStack_a0.x = UStack_100.x;
				UStack_a0.y = UStack_100.y;
				while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>.MoveNext( auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>_MoveNext__), q = pUStack_b0, p = pUStack_b8, bVar2) {
					fVar10 = pIStack_c0._0_4_;
					n = (float)uStack_a8;
					fVar9 = uStack_a8._4_4_;
					fVar11 = UStack_a0.x;
					fVar8 = UnityEngine_Time.get_time();
					__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,(int)fVar10,in_x2);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					in_x2 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar2) {
						x = __this_00.corpse;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x2 = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (!bVar2) goto LAB_02bc4280;
						cVar5 = __this_00.corpse.active;
					}
					else {
		LAB_02bc4280:
						cVar5 = '\0';
					}
					fVar8 = fVar8 - fVar11;
					if ((10.0 < fVar8) || (cVar5 != '\0')) {
		LAB_02bc4420:
						if (__this_01 == null) {
							__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
							System_Collections_Generic_List<int>.ctor(__this_01, Method_System_Collections_Generic_List<int>__ctor__);
						}
						pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar6 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						uVar1 = __this_01._size;
						if (uVar1 < (uint)pSVar6.Length) goto LAB_02bc4474;
						in_x2 = *(UnityEngine_Quaternion_array **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<int>.AddWithResize(__this_01,(int)fVar10,in_x2);
					}
					else {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x2 = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar2) {
							if ((3.0 < fVar8) && (__this_00._IsDead_k__BackingField == false)) goto LAB_02bc4420;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x2 = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar2) {
							if ((__this_00._IsDead_k__BackingField != false) && (bVar2 = Wardraft_Combat_PlayerCombatState.ShowLateCorpse(__this_00,p,q,(int)n,fVar9 + fVar8), in_x2 = q, bVar2)) {
								this._LateCorpsesShown_k__BackingField = this._LateCorpsesShown_k__BackingField + 1;
								uVar1 = (uint)p.Length;
								fVar9 = p[0].x;
								fVar11 = p[0].y;
								fVar8 = p[0].z;
								__this_02 = this.FinalLocked;
								if (1 < (int)n) {
									fVar9 = p[1].x;
									fVar11 = p[1].y;
									fVar8 = p[1].z;
								}
								auStack_148 = (undefined1  [8])0x0;
								pvStack_140 = (void *)0x0;
								pIStack_138 = 0x0;
								item2.y = fVar11;
								item2.x = fVar9;
								item2.z = fVar8;
								System_ValueTuple<Vector3,_Vector3>.ctor(auStack_148,p[0],item2, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
								if (__this_02 == null)
								{
									ThrowNullReferenceException();
								}
								auStack_130._8_8_ = pvStack_140;
								auStack_130._0_8_ = auStack_148;
								auStack_130._16_8_ = pIStack_138;
								in_x2 = auStack_130;
								System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>.set_Item(__this_02,(int)fVar10,in_x2,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Vector3>>_set_Item__);
								if (__this_01 == null) {
									__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
									System_Collections_Generic_List<int>.ctor(__this_01, Method_System_Collections_Generic_List<int>__ctor__);
								}
								pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar6 = __this_01._items;
								__this_01._version = __this_01._version + 1;
								uVar1 = __this_01._size;
								if (uVar1 < (uint)pSVar6.Length) {
		LAB_02bc4474:
									__this_01._size = uVar1 + 1;
									pSVar6[(int)uVar1] = (int)fVar10;
								}
								else {
									in_x2 = *(UnityEngine_Quaternion_array **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<int>.AddWithResize(__this_01,(int)fVar10,in_x2);
								}
							}
						}
					}
				}
				System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>.Dispose(auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingLateCorpse>_Dispose__);
				if (__this_01 != null) {
					System_Collections_Generic_List<int>.GetEnumerator(auStack_148,__this_01, Method_System_Collections_Generic_List<int>_GetEnumerator__);
					uStack_e8 = pvStack_140;
					auStack_f0 = auStack_148;
					apIStack_e0[0] = pIStack_138;
					while (bVar2 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar2) {
						if (this.pendingLateCorpses == null)
						{
							ThrowNullReferenceException();
						}
						System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>.Remove(this.pendingLateCorpses,(int)apIStack_e0[0]._0_4_,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingLateCorpse>_Remove__);
					}
					System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
				}
			}
			return;
		}
		LAB_02bc4570:
		ThrowNullReferenceException();
	}

	private void Send(CombatMessage kind, byte[] payload, int target = 0)
	{
		ushort uVar1;
		bool bVar2;
		VirtualInvokeData *pVVar3;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Combat_ICombatTransport_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Combat_ICombatTransport_o *pWVar8;

		pMVar4 = (ulong)kind;
		method_00 = pMVar4;
		bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method_00);
		if (bVar2) {
			pWVar8 = this._Transport_k__BackingField;
			pWVar5 = pWVar8.klass;
			uVar1._0_1_ = (pWVar5._2).rank;
			uVar1._1_1_ = (pWVar5._2).minimumAlignment;
			uVar6 = (ulong)uVar1;
			if (uVar6 != 0) {
				piVar7 = &((pWVar5._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
						pVVar3 = pWVar5.vtable + (*piVar7 + 3);
						goto LAB_02bc4f08;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
			(*pVVar3.methodPtr)(pWVar8,pMVar4,payload,target,pVVar3.method);
			this._MessagesSent_k__BackingField = this._MessagesSent_k__BackingField + 1;
		}
		return;
	}

	private void RememberShot(ushort seq, Gun gun)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		int iVar4;
		Wardraft_Combat_CombatNetwork_ShotMemo_array *pWVar5;
		float fVar6;
		ulong uStack_38;
		Wardraft_Weapons_Gun_o *pWStack_30;
		undefined8 uStack_28;

		pWVar5 = this.shotMemo;
		uVar3 = this.shotMemoNext;
		uStack_38 = (ulong)seq;
		uStack_28 = 0;
		pWStack_30 = gun;
		func_0x026009b8(&pWStack_30,gun);
		fVar6 = UnityEngine_Time.get_time();
		uStack_28 = CONCAT44(uStack_28._4_4_,fVar6);
		if (pWVar5 != null) {
			*(undefined8 *)&pWVar5[(int)uVar3].time = uStack_28;
			pWVar5[(int)uVar3].gun = pWStack_30;
			*(ulong *)(pWVar5.m_Items + (int)uVar3) = uStack_38;
			func_0x026009b8(&pWVar5[(int)uVar3].gun,0);
			if (this.shotMemo != null) {
				iVar2 = (int)this.shotMemo.Length;
				iVar1 = this.shotMemoNext + 1;
				iVar4 = 0;
				if (iVar2 != 0) {
					iVar4 = iVar1 / iVar2;
				}
				this.shotMemoNext = iVar1 - iVar4 * iVar2;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private Gun GunOfShot(ushort seq)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Combat_CombatNetwork_ShotMemo_array *pWVar3;
		UnityEngine_Object_o *x;
		long lVar4;
		ulong uVar5;
		float fVar6;

		fVar6 = UnityEngine_Time.get_time();
		pWVar3 = this.shotMemo;
		if (pWVar3 != null) {
			lVar4 = 0;
			uVar5 = 0;
			do {
				uVar1 = (uint)pWVar3.Length;
				if ((long)(int)uVar1 <= (long)uVar5) {
					return 0x0;
				}
				if (uVar1 <= uVar5) {
		LAB_02bc85dc:
					ThrowIndexOutOfRangeException();
				}
				if (*(ushort *)((long)&pWVar3[0].seq + lVar4) == seq) {
					x = *(UnityEngine_Object_o **)((long)&pWVar3[0].gun + lVar4);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					pWVar3 = this.shotMemo;
					if (bVar2) {
						if (pWVar3 == null) break;
						if ((uint)pWVar3.Length <= uVar5) goto LAB_02bc85dc;
						if (fVar6 - *(float *)((long)&pWVar3[0].time + lVar4) < 5.0) {
							return *(Wardraft_Weapons_Gun_o **)((long)&pWVar3[0].gun + lVar4);
						}
					}
				}
				uVar5 = uVar5 + 1;
				lVar4 = lVar4 + 0x18;
			} while (pWVar3 != null);
		}
		ThrowNullReferenceException();
	}

	public void ReportHit(PlayerCombatState victim, in BulletHit hit, int gunItemId)
	{
		int bone;
		bool bVar1;
		bool bVar2;
		byte zone;
		int damage;
		int attacker;
		ulong uVar3;
		System_String_o *weapon;
		System_Object_array *args;
		long lVar4;
		Il2CppObject *pIVar5;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Combat_PlayerCombatState_o *victim_00;
		MethodInfo *method_02;
		System_String_o *method_03;
		System_Func_bool__o *pSVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		Wardraft_Weapons_Gun_o *pWVar10;
		Wardraft_Combat_PlayerHitboxes_o *x;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Weapons_Gun_o *pWVar11;
		Wardraft_Weapons_GunData_o *pWVar12;
		System_String_o *pSVar13;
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
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o localNormal;
		MethodInfo *in_stack_fffffffffffffeb8;
		int iStack_114;
		int iStack_110;
		int iStack_10c;
		ushort auStack_108 [2];
		int iStack_104;
		Wardraft_Combat_BulletHit_o WStack_100;
		Wardraft_Combat_Gore_GoreHit_o WStack_a8;

		method_03 = (ulong)(uint)gunItemId;
		WStack_100.graze = false;
		WStack_100.throughLimb = false;
		WStack_100._82_6_ = 0;
		WStack_a8.kind = 0;
		WStack_a8.energy = 0;
		WStack_a8.px = 0;
		WStack_a8.py = 0;
		WStack_a8.pz = 0;
		WStack_a8.dx = 0;
		WStack_a8.dy = 0;
		WStack_a8.dz = 0;
		WStack_100.gun = 0x0;
		WStack_100.origin.y = 0.0;
		WStack_100.origin.z = 0.0;
		WStack_100.shooterGun = 0x0;
		WStack_100.gunItemId = 0;
		WStack_100.sequence = 0;
		WStack_100._70_2_ = 0;
		WStack_100.normal.y = 0.0;
		WStack_100.normal.z = 0.0;
		WStack_100.point.z = 0.0;
		WStack_100.normal.x = 0.0;
		WStack_100.direction.z = 0.0;
		WStack_100.origin.x = 0.0;
		WStack_100.direction.x = 0.0;
		WStack_100.direction.y = 0.0;
		WStack_100.point.x = 0.0;
		WStack_100.point.y = 0.0;
		WStack_100.hitbox = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(victim,null);
		if (bVar1) {
			return;
		}
		if (victim == null) goto LAB_02bc8e8c;
		if (victim._IsLocal_k__BackingField != false) {
			return;
		}
		if (victim._IsDead_k__BackingField != false) {
			return;
		}
		bVar1 = Wardraft_Combat_PlayerCombatState.get_IsProtected(victim);
		if (bVar1) {
			return;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
		if (pSVar8 != null) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar8 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
				if (pSVar8 == null) goto LAB_02bc8e8c;
			}
			uVar3 = (*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
			if ((uVar3 & 1) != 0) {
				return;
			}
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Loading_PlayerReady.get_Frozen();
		if (bVar1) {
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Loading_PlayerReady.RefusedDamage = Wardraft_Loading_PlayerReady.RefusedDamage + 1;
			return;
		}
		pWVar10 = hit.shooterGun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar1) {
			pWVar10 = hit.shooterGun;
			pWVar11 = this.lastHitGun;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar10,pWVar11);
			if ((!bVar1) || (hit.sequence != this.lastHitSequence)) goto LAB_02bc8858;
			fVar14 = UnityEngine_Time.get_time();
			bVar1 = fVar14 - this.lastHitTime < 0.5;
		}
		else {
		LAB_02bc8858:
			bVar1 = false;
		}
		this.lastHitGun = hit.shooterGun;
		func_0x026009b8(&this.lastHitGun);
		this.lastHitSequence = hit.sequence;
		fVar14 = UnityEngine_Time.get_time();
		this.lastHitTime = fVar14;
		x = victim.hitboxes;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		__this_00 = 0x0;
		if (bVar2) {
			if ((hit.hitbox == null) || (victim.hitboxes == null)) goto LAB_02bc8e8c;
			__this_00 = Wardraft_Combat_PlayerHitboxes.Bone(victim.hitboxes,hit.hitbox.boneIndex);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			if (__this_00 == null) goto LAB_02bc8e8c;
			UVar26 = UnityEngine_Transform.InverseTransformPoint(__this_00,hit.point);
			fVar18 = UVar26.z;
			fVar16 = UVar26.y;
			fVar14 = UVar26.x;
		}
		else {
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar14 = (pUVar9.zeroVector).x;
			fVar16 = (pUVar9.zeroVector).y;
			fVar18 = (pUVar9.zeroVector).z;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			if (__this_00 == null) goto LAB_02bc8e8c;
			UVar26 = UnityEngine_Transform.InverseTransformDirection(__this_00,hit.normal);
			fVar20 = UVar26.z;
			fVar21 = UVar26.y;
			fVar24 = UVar26.x;
		}
		else {
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar24 = (pUVar9.upVector).x;
			fVar21 = (pUVar9.upVector).y;
			fVar20 = (pUVar9.upVector).z;
		}
		func_0x05699ae0(&WStack_100,hit,0x58);
		damage = Wardraft_Combat_BulletHit.get_Damage(&WStack_100);
		func_0x05699ae0(&WStack_100,hit,0x58);
		zone = Wardraft_Combat_BulletHit.get_Zone(&WStack_100);
		if (hit.hitbox == null) {
		LAB_02bc8e8c:
			ThrowNullReferenceException();
		}
		bone = hit.hitbox.boneIndex;
		pWVar12 = hit.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar12,null);
		weapon = "";
		if (bVar2) {
			if (hit.gun == null) goto LAB_02bc8e8c;
			weapon = UnityEngine_Object.get_name(hit.gun);
		}
		WStack_a8.kind = 0;
		WStack_a8.energy = 0;
		WStack_a8.px = 0;
		WStack_a8.py = 0;
		WStack_a8.pz = 0;
		WStack_a8.dx = 0;
		WStack_a8.dy = 0;
		WStack_a8.dz = 0;
		if ((zone == 1) && (!bVar1)) {
			fVar15 = (hit.point).x;
			fVar17 = (hit.point).y;
			fVar19 = (hit.point).z;
			UVar26 = hit.point;
			pWVar12 = hit.gun;
			UVar27 = hit.direction;
			fVar22 = (hit.origin).x;
			fVar25 = (hit.origin).y;
			fVar23 = (hit.origin).z;
			fVar22 = fVar22 - fVar15;
			fVar25 = fVar25 - fVar17;
			fVar23 = fVar23 - fVar19;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WStack_a8 = Wardraft_Combat_Gore_GoreSystem.BulletHit(victim,UVar26,UVar27,pWVar12, SQRT(fVar23 * fVar23 + fVar22 * fVar22 + fVar25 * fVar25));
		}
		bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_a8);
		pMVar7 = extraout_x1;
		if (bVar2) {
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreSystem.Predict(victim,&WStack_a8);
			pMVar7 = extraout_x1_00;
		}
		bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,pMVar7);
		if (bVar2) {
			UVar26.y = fVar16;
			UVar26.x = fVar14;
			UVar26.z = fVar18;
			UVar27.y = fVar21;
			UVar27.x = fVar24;
			UVar27.z = fVar20;
			method_03 = weapon;
			Wardraft_Combat_CombatNetwork.SendHit(this,victim,gunItemId,weapon,hit.sequence,zone,damage,bone,UVar26,UVar27, hit.origin,0,false,WStack_a8,in_stack_fffffffffffffeb8);
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_KillChainLog.get_Enabled();
			if (bVar2) {
				args = func_0x02600adc(object___TypeInfo,6);
				if (args == null) goto LAB_02bc8e8c;
				pSVar13 = this.Name;
				if ((pSVar13 != null) && (lVar4 = func_0x02600b70(pSVar13,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_02bc8e94:
					uVar6 = func_0x02600cac();
					FUN_02600b5c(uVar6,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pSVar13;
					func_0x026009b8(args.m_Items,pSVar13);
					iStack_104 = victim._Actor_k__BackingField;
					pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_104);
					if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02bc8e94;
					if (1 < (uint)args.Length) {
						args[1] = pIVar5;
						func_0x026009b8(args.m_Items + 1,pIVar5);
						auStack_108[0] = hit.sequence;
						pIVar5 = func_0x02600b74(ushort_TypeInfo,auStack_108);
						if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02bc8e94;
						if (2 < (uint)args.Length) {
							args[2] = pIVar5;
							func_0x026009b8(args.m_Items + 2,pIVar5);
							iStack_10c = damage;
							pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_10c);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02bc8e94;
							if (3 < (uint)args.Length) {
								args[3] = pIVar5;
								func_0x026009b8(args.m_Items + 3,pIVar5);
								iStack_110 = victim._Health_k__BackingField;
								pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_110);
								if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02bc8e94;
								if (4 < (uint)args.Length) {
									args[4] = pIVar5;
									func_0x026009b8(args.m_Items + 4,pIVar5);
									iStack_114 = Wardraft_Combat_PlayerCombatState.get_PredictedHealth(victim);
									iStack_114 = iStack_114 - damage;
									pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_114);
									if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02bc8e94;
									if (5 < (uint)args.Length) {
										args[5] = pIVar5;
										func_0x026009b8(args.m_Items + 5,pIVar5);
										pSVar13 = System_String.Format("net={0} victim={1} seq={2} dmg={3} knownHp={4} predictedHp={5}",args);
										if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
										}
										Wardraft_Combat_KillChainLog.Log("hit-sent",pSVar13);
										goto LAB_02bc8e58;
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02bc8e58:
		Wardraft_Combat_CombatNetwork.RememberShot(this,hit.sequence,hit.shooterGun,method_03);
		pWVar10 = 0x0;
		Wardraft_Combat_PlayerCombatState.LocalPreviewHit(victim,hit);
		if (bVar1) {
			bVar1 = Wardraft_Combat_CombatNetwork.get_Online(this,method_00);
			if (!bVar1) {
				return;
			}
		}
		else {
			Wardraft_Combat_CombatNetwork.Raise<ByteEnum,_object>(this,this.HitLanded,zone, hit.shooterGun, Method_Wardraft_Combat_CombatNetwork_Raise<HitZone,_Gun>__);
			pWVar11 = hit.shooterGun;
			pMVar7 = Method_Wardraft_Combat_CombatNetwork_Raise<Vector3,_HitZone,_Gun>__;
			Wardraft_Combat_CombatNetwork.Raise<Vector3,_ByteEnum,_object>(this,this.HitPointLanded,hit.point,zone, pWVar11,  Method_Wardraft_Combat_CombatNetwork_Raise<Vector3,_HitZone,_Gun>__);
			pWVar10 = hit.shooterGun;
			Wardraft_Combat_CombatNetwork.RaiseLanded(this,hit.point,zone,pWVar10,pWVar11);
			bVar1 = Wardraft_Combat_CombatNetwork.get_Online(this,method_01);
			if (!bVar1) {
				Wardraft_Combat_CombatNetwork.ConfirmHitHere(this,victim_00,zone,hit.point,hit.shooterGun,pMVar7);
				return;
			}
		}
		bVar1 = Wardraft_Combat_CombatNetwork.LeaverHitAppliedHere(this,victim._Actor_k__BackingField,pWVar10);
		if (!bVar1) {
			attacker = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_02);
			localPos.y = fVar16;
			localPos.x = fVar14;
			localPos.z = fVar18;
			localNormal.y = fVar21;
			localNormal.x = fVar24;
			localNormal.z = fVar20;
			Wardraft_Combat_CombatNetwork.PredictKill(this,victim,attacker,zone,bone,localPos,localNormal,hit.direction,damage,0,weapon, false,true,0,in_stack_fffffffffffffeb8);
		}
		return;
	}

	private void SendHit(PlayerCombatState victim, int itemId, string weapon, ushort seq, HitZone zone, int damage, int bone, Vector3 localPos, Vector3 localNormal, Vector3 origin, DamageCause cause, bool thrown, GoreHit gore)
	{
		System_String_o *s;
		ushort uVar1;
		bool bVar2;
		int iVar3;
		System_Byte_array *payload;
		VirtualInvokeData *pVVar4;
		Wardraft_Combat_PlayerCombatState_o *extraout_x1;
		Wardraft_Combat_PlayerCombatState_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Combat_ICombatTransport_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Combat_ICombatTransport_o *pWVar8;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		double dVar9;
		UnityEngine_Vector3_o v;
		MethodInfo *in_stack_ffffffffffffff48;

		method_03 = (ulong)seq;
		method_00 = victim;
		Wardraft_Combat_CombatNetwork.TrackOwnActor(this,method_00);
		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.writer);
			__this_00 = this.writer;
			iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_01);
			if (((__this_00 != null) && (Wardraft_Network_Items_NetWriter.Int(__this_00,iVar3), victim != null)) && (this.writer != null)) {
				Wardraft_Network_Items_NetWriter.Int(this.writer,victim._Actor_k__BackingField);
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.ItemId(this.writer,itemId);
					if (this.writer != null) {
						s = "";
						if (weapon != null) {
							s = weapon;
						}
						Wardraft_Network_Items_NetWriter.ShortString(this.writer,s);
						if (this.writer != null) {
							Wardraft_Network_Items_NetWriter.UShort(this.writer,seq);
							if (this.writer != null) {
								Wardraft_Network_Items_NetWriter.Byte(this.writer,zone);
								iVar3 = damage;
								if (0xfe < damage) {
									iVar3 = 0xff;
								}
								if (this.writer != null) {
									Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)iVar3 & ((byte)(iVar3 >> 0x1f) ^ 0xff));
									if (this.writer != null) {
										Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)bone);
										if (this.writer != null) {
											Wardraft_Network_Items_NetWriter.SmallVector(this.writer,localPos);
											if (this.writer != null) {
												Wardraft_Network_Items_NetWriter.Direction(this.writer,localNormal);
												if (this.writer != null) {
													v.z = origin.z - (this._WorldOrigin_k__BackingField).z;
													v.y = origin.y - (this._WorldOrigin_k__BackingField).y;
													v.x = origin.x - (this._WorldOrigin_k__BackingField).x;
													Wardraft_Network_Items_NetWriter.Vector3(this.writer,v);
													if (this.writer != null) {
														Wardraft_Network_Items_NetWriter.Byte(this.writer,cause);
														if (this.writer != null) {
															Wardraft_Network_Items_NetWriter.Bool(this.writer,thrown);
															bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&gore);
															if (bVar2) {
																Wardraft_Combat_Gore_GoreHit.Write(&gore,this.writer);
															}
															if (this.writer != null) {
																payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
																Wardraft_Combat_PlayerCombatState.NoteHitSent(victim,(uint)seq,damage);
																pWVar8 = this._Transport_k__BackingField;
																if (pWVar8 != null) {
																	pWVar5 = pWVar8.klass;
																	iVar3 = victim._Actor_k__BackingField;
																	uVar1._0_1_ = (pWVar5._2).rank;
																	uVar1._1_1_ = (pWVar5._2).minimumAlignment;
																	uVar6 = (ulong)uVar1;
																	if (uVar6 != 0) {
																		piVar7 = &((pWVar5._1).interfaceOffsets).offset;
																		do {
																			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)). interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
																				pVVar4 = pWVar5.vtable + (*piVar7 + 2);
																				goto LAB_02bc934c;
																			}
																			uVar6 = uVar6 - 1;
																			piVar7 = piVar7 + 4;
																		} while (uVar6 != 0);
																	}
																	pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar8, Wardraft_Combat_ICombatTransport_TypeInfo,2);
		LAB_02bc934c:
																	uVar6 = (*pVVar4.methodPtr)(pWVar8,iVar3,pVVar4.method);
																	if ((uVar6 & 1) == 0) {
																		this._HitsBroadcastFallback_k__BackingField = this._HitsBroadcastFallback_k__BackingField + 1;
																		Wardraft_Combat_CombatNetwork.Send(this,0xa1,payload,0,method_03);
																		this._HitsSent_k__BackingField = this._HitsSent_k__BackingField + 1;
																		if (this.bodies == null) goto LAB_02bc9488;
																		bVar2 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(this.bodies,victim._Actor_k__BackingField,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_ContainsKey__);
																		if (bVar2) {
																			iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_02);
																			Wardraft_Combat_CombatNetwork.TryLeaverHit(this,iVar3,victim._Actor_k__BackingField,weapon, itemId,seq,zone,bone,localPos,localNormal,origin, cause,thrown,gore,in_stack_ffffffffffffff48);
																		}
																	}
																	else {
																		if (this == null) goto LAB_02bc9488;
																		Wardraft_Combat_CombatNetwork.Send(this,0xa1,payload,victim._Actor_k__BackingField, method_03);
																		this._HitsSent_k__BackingField = this._HitsSent_k__BackingField + 1;
																	}
																	if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0)
																	{
																		func_0x02600b6c();
																	}
																	dVar9 = Wardraft_Combat_KillChainLog.get_NowMs();
																	victim._LastHitSentMs_k__BackingField = dVar9;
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
					}
				}
			}
		}
		LAB_02bc9488:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_KillPredictedIgnored()
	{
		return this._KillPredictedIgnored_k__BackingField;
	}

	[CompilerGenerated]
	private void set_KillPredictedIgnored(int value)
	{
		this._KillPredictedIgnored_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_RefusalsSent()
	{
		return this._RefusalsSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RefusalsSent(int value)
	{
		this._RefusalsSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_RefusalsReceived()
	{
		return this._RefusalsReceived_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RefusalsReceived(int value)
	{
		this._RefusalsReceived_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_PredictedDeaths()
	{
		return this._PredictedDeaths_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PredictedDeaths(int value)
	{
		this._PredictedDeaths_k__BackingField = value;
		return;
	}

	public bool PredictKill(PlayerCombatState victim, int attacker, HitZone zone, int bone, Vector3 localPos, Vector3 localNormal, Vector3 direction, int damage, DamageCause cause, string weapon, bool thrown, bool tellOthers, WoundMarks.Kind woundKind = 0)
	{
		undefined8 uVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		System_Object_array *args;
		long lVar5;
		Il2CppObject *pIVar6;
		System_String_o *str0;
		System_String_o *pSVar7;
		System_Byte_array *payload;
		undefined8 uVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		UnityEngine_Vector3_StaticFields *pUVar9;
		ulonglong mask;
		MethodInfo *pMVar10;
		Wardraft_Network_Items_NetWriter_o *pWVar11;
		System_Collections_Generic_Dictionary_int__float__o *__this_00;
		System_String_o *pSVar12;
		float fVar13;
		float fVar14;
		double dVar15;
		float fVar16;
		UnityEngine_Vector3_o v;
		byte abStack_f8 [4];
		int iStack_f4;
		void *apvStack_f0 [2];
		System_String_o *pSStack_e0;
		undefined8 uStack_d8;
		Wardraft_Combat_Gore_GoreHit_o WStack_d0;
		undefined1 auStack_c8 [20];
		float fStack_b4;
		System_String_o *pSStack_b0;
		undefined8 uStack_a8;

		pMVar10 = (ulong)(uint)attacker;
		WStack_d0.kind = 0;
		WStack_d0.energy = 0;
		WStack_d0.px = 0;
		WStack_d0.py = 0;
		WStack_d0.pz = 0;
		WStack_d0.dx = 0;
		WStack_d0.dy = 0;
		WStack_d0.dz = 0;
		auStack_c8._0_8_ = 0x0;
		auStack_c8._16_4_ = 0;
		fStack_b4._0_2_ = 0;
		fStack_b4._2_2_ = 0;
		auStack_c8._8_8_ = (void *)0x0;
		uStack_a8 = 0;
		pSStack_b0 = 0x0;
		if (woundKind == 0) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			woundKind = Wardraft_Combat_CombatNetwork.WoundKindOf(cause,weapon,pMVar10);
		}
		pMVar10 = (ulong)woundKind;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_CombatNetwork.PredictKills != false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(victim,null);
			if (!bVar2) {
				if (victim == null) goto LAB_02bc9e8c;
				if ((victim._IsLocal_k__BackingField == false) && (victim._IsDead_k__BackingField == false))
				{
					bVar2 = Wardraft_Combat_PlayerCombatState.get_IsProtected(victim);
					if (damage < 1) {
						return false;
					}
					if (bVar2) {
						return false;
					}
					iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
					if (cause != 2 && iVar3 == attacker) {
						bVar2 = Wardraft_Combat_PlayerCombatState.AddPendingDamage(victim,damage);
						if (!bVar2) {
							return false;
						}
					}
					else {
						iVar4 = Wardraft_Combat_PlayerCombatState.get_PredictedHealth(victim);
						if (0 < iVar4 - damage) {
							return false;
						}
					}
					Wardraft_Combat_PlayerCombatState.PredictDeath(victim,attacker,bone,localPos,localNormal,direction,cause,woundKind);
					this._PredictedDeaths_k__BackingField = this._PredictedDeaths_k__BackingField + 1;
					if (cause != 2 && iVar3 == attacker) {
						auStack_c8._16_4_ = 0;
						fStack_b4._0_2_ = 0;
						fStack_b4._2_2_ = 0;
						uStack_a8 = 0;
						pSStack_b0 = 0x0;
						auStack_c8._12_4_ = 0;
						auStack_c8._8_4_ = victim._Actor_k__BackingField;
						iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_01);
						uVar8 = stack0xffffffffffffff48;
						auStack_c8._12_4_ = iVar3;
						auStack_c8[0x10] = cause;
						uVar1 = stack0xffffffffffffff48;
						stack0xffffffffffffff4b = SUB85(uVar8,3);
						auStack_c8._16_2_ = (undefined2)uVar1;
						auStack_c8[0x12] = zone == 1;
						fVar13 = UnityEngine_Time.get_time();
						fStack_b4 = fVar13;
						pSVar12 = "";
						if (weapon != null) {
							pSVar12 = weapon;
						}
						pSStack_b0 = Wardraft_Weapons_GunData.BaseName(pSVar12);
						func_0x026009b8(&pSStack_b0,pSStack_b0);
						uStack_a8 = CONCAT71(uStack_a8._1_7_,thrown);
						apvStack_f0[1] = (void *)stack0xffffffffffffff48;
						apvStack_f0[0] = (void *)auStack_c8._8_8_;
						uStack_d8 = uStack_a8;
						pSStack_e0 = pSStack_b0;
						*(undefined8 *)&(this._LastPredictedKill_k__BackingField).cause = stack0xffffffffffffff48;
						(this._LastPredictedKill_k__BackingField).victim = auStack_c8._8_4_;
						(this._LastPredictedKill_k__BackingField).killer = auStack_c8._12_4_;
						*(undefined8 *)&(this._LastPredictedKill_k__BackingField).thrown = uStack_a8;
						(this._LastPredictedKill_k__BackingField).weapon = pSStack_b0;
						func_0x026009b8(&(this._LastPredictedKill_k__BackingField).weapon,0);
						__this_00 = this.predictedFeedback;
						iVar3 = victim._Actor_k__BackingField;
						fVar13 = UnityEngine_Time.get_time();
						if (__this_00 == null) goto LAB_02bc9e8c;
						System_Collections_Generic_Dictionary<int,_float>.set_Item(__this_00,iVar3,fVar13,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
						this._KillsPredicted_k__BackingField = this._KillsPredicted_k__BackingField + 1;
						pMVar10 = Method_Wardraft_Combat_CombatNetwork_Raise<int,_bool>__;
						Wardraft_Combat_CombatNetwork.Raise<int,_bool>(this,this.KillPredictedLocal, victim._Actor_k__BackingField,zone == 1, Method_Wardraft_Combat_CombatNetwork_Raise<int,_bool>__);
						if (zone == 1) {
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (Wardraft_Combat_CombatNetwork._Main_k__BackingField == this) {
								iVar3 = victim._Actor_k__BackingField;
								if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_Gore_GoreSystem.OnLocalHeadKill(iVar3);
							}
						}
					}
					if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Combat_KillChainLog.get_Enabled();
					method_02 = extraout_x1;
					if (bVar2) {
						args = func_0x02600adc(object___TypeInfo,4);
						if (args == null) goto LAB_02bc9e8c;
						pSVar12 = this.Name;
						if ((pSVar12 != null) && (lVar5 = func_0x02600b70(pSVar12,(((args.obj).klass)._1).element_class), lVar5 == 0))
						{
		LAB_02bc9e94:
							uVar8 = func_0x02600cac();
							FUN_02600b5c(uVar8,0);
						}
						if ((int)args.Length == 0) {
		LAB_02bc9e90:
							ThrowIndexOutOfRangeException();
						}
						args[0] = pSVar12;
						func_0x026009b8(args.m_Items,pSVar12);
						apvStack_f0[0] = (void *)CONCAT44(apvStack_f0[0]._4_4_,victim._Actor_k__BackingField);
						pIVar6 = func_0x02600b74(int_TypeInfo,apvStack_f0);
						if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02bc9e94;
						if ((uint)args.Length < 2) goto LAB_02bc9e90;
						args[1] = pIVar6;
						func_0x026009b8(args.m_Items + 1,pIVar6);
						iStack_f4 = attacker;
						pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_f4);
						if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02bc9e94;
						if ((uint)args.Length < 3) goto LAB_02bc9e90;
						args[2] = pIVar6;
						func_0x026009b8(args.m_Items + 2,pIVar6);
						abStack_f8[0] = cause;
						pIVar6 = func_0x02600b74(Wardraft_Combat_DamageCause_TypeInfo,abStack_f8);
						if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02bc9e94;
						if ((uint)args.Length < 4) goto LAB_02bc9e90;
						args[3] = pIVar6;
						func_0x026009b8(args.m_Items + 3,pIVar6);
						str0 = System_String.Format("net={0} victim={1} attacker={2} cause={3} (shown now, ",args);
						pSVar12 = "death-predicted";
						pSVar7 = "-";
						if (0.0 < victim._LastHitSentMs_k__BackingField) {
							if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar15 = Wardraft_Combat_KillChainLog.get_NowMs();
							auStack_c8._0_8_ = dVar15 - victim._LastHitSentMs_k__BackingField;
							pSVar7 = System_Double.ToString((double)auStack_c8._0_8_,auStack_c8, "F0");
						}
						pSVar7 = System_String.Concat(str0,pSVar7," ms after the hit was sent)");
						if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
						}
						Wardraft_Combat_KillChainLog.Log(pSVar12,pSVar7);
						method_02 = extraout_x1_00;
					}
					if ((tellOthers) && (bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method_02), bVar2)) {
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_Combat_CombatNetwork.SendKillPredicted != false) {
							if (this.writer != null) {
								Wardraft_Network_Items_NetWriter.Clear(this.writer);
								if (this.writer != null) {
									Wardraft_Network_Items_NetWriter.Int(this.writer,victim._Actor_k__BackingField);
									if (this.writer != null) {
										Wardraft_Network_Items_NetWriter.Byte(this.writer,zone);
										if (this.writer != null) {
											Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)bone);
											if (this.writer != null) {
												Wardraft_Network_Items_NetWriter.SmallVector(this.writer,localPos);
												if (this.writer != null) {
													Wardraft_Network_Items_NetWriter.Direction(this.writer,localNormal);
													if (this.writer != null) {
														fVar13 = direction.z * direction.z + direction.x * direction.x + direction.y * direction.y;
														Wardraft_Network_Items_NetWriter.Bool(this.writer,0.01 < fVar13);
														if (0.01 < fVar13) {
															pWVar11 = this.writer;
															if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															fVar13 = SQRT(fVar13);
															if (fVar13 <= 1e-05) {
																pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
																fVar14 = (pUVar9.zeroVector).x;
																fVar16 = (pUVar9.zeroVector).y;
																fVar13 = (pUVar9.zeroVector).z;
															}
															else {
																fVar14 = direction.x / fVar13;
																fVar16 = direction.y / fVar13;
																fVar13 = direction.z / fVar13;
															}
															if (pWVar11 == null) goto LAB_02bc9e8c;
															v.y = fVar16;
															v.x = fVar14;
															v.z = fVar13;
															Wardraft_Network_Items_NetWriter.Direction(pWVar11,v);
														}
														if (this.writer != null) {
															Wardraft_Network_Items_NetWriter.Byte(this.writer,cause);
															if (this.writer != null) {
																Wardraft_Network_Items_NetWriter.Byte(this.writer,woundKind);
																mask = victim._HeadMask_k__BackingField;
																if (mask != 0) {
																	pWVar11 = this.writer;
																	if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	Wardraft_Combat_Gore_HeadGore.WriteMask(pWVar11,mask);
																	WStack_d0 = victim._LastGore_k__BackingField;
																	Wardraft_Combat_Gore_GoreHit.Write(&WStack_d0,this.writer);
																}
																if (this.writer != null) {
																	payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
																	Wardraft_Combat_CombatNetwork.Send(this,0xaa,payload,0,pMVar10);
																	return true;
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
		LAB_02bc9e8c:
							ThrowNullReferenceException();
						}
					}
					return true;
				}
			}
		}
		return false;
	}

	private void ReadKillPredicted(ref NetReader r, int shooter)
	{
		byte zone;
		byte bVar1;
		bool bVar2;
		byte cause;
		byte woundKind;
		int actor;
		int iVar3;
		ulonglong authoritative;
		Wardraft_Combat_PlayerCombatState_o *p;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar4;
		System_String_o *pSVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		UnityEngine_Vector3_o UVar9;
		MethodInfo *in_stack_ffffffffffffff38;
		int iStack_b0;
		int iStack_ac;
		Wardraft_Combat_Gore_GoreHit_o WStack_a8;

		method_01 = (ulong)(uint)shooter;
		WStack_a8.kind = 0;
		WStack_a8.energy = 0;
		WStack_a8.px = 0;
		WStack_a8.py = 0;
		WStack_a8.pz = 0;
		WStack_a8.dx = 0;
		WStack_a8.dy = 0;
		WStack_a8.dz = 0;
		actor = Wardraft_Network_Items_NetReader.Int(r);
		zone = Wardraft_Network_Items_NetReader.Byte(r);
		bVar1 = Wardraft_Network_Items_NetReader.Byte(r);
		localPos = Wardraft_Network_Items_NetReader.SmallVector(r);
		localNormal = Wardraft_Network_Items_NetReader.Direction(r);
		bVar2 = Wardraft_Network_Items_NetReader.Bool(r);
		if (bVar2) {
			UVar9 = Wardraft_Network_Items_NetReader.Direction(r);
			fVar6 = UVar9.z;
			fVar8 = UVar9.y;
			fVar7 = UVar9.x;
		}
		else {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar7 = (pUVar4.zeroVector).x;
			fVar8 = (pUVar4.zeroVector).y;
			fVar6 = (pUVar4.zeroVector).z;
		}
		cause = Wardraft_Network_Items_NetReader.Byte(r);
		woundKind = Wardraft_Network_Items_NetReader.Byte(r);
		WStack_a8.kind = 0;
		WStack_a8.energy = 0;
		WStack_a8.px = 0;
		WStack_a8.py = 0;
		WStack_a8.pz = 0;
		WStack_a8.dx = 0;
		WStack_a8.dy = 0;
		WStack_a8.dz = 0;
		bVar2 = Wardraft_Network_Items_NetReader.get_HasMore(r);
		if (bVar2) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			authoritative = Wardraft_Combat_Gore_HeadGore.ReadMask(r);
			WStack_a8 = Wardraft_Combat_Gore_GoreHit.Read(r);
			method_00 = extraout_x1_00;
		}
		else {
			authoritative = 0xffffffffffffffff;
			method_00 = extraout_x1;
		}
		if ((r.failed == false) && (iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00), actor != iVar3)) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_CombatNetwork.ObserveKillPredicted == false) {
				this._KillPredictedIgnored_k__BackingField = this._KillPredictedIgnored_k__BackingField + 1;
			}
			else {
				p = Wardraft_Combat_CombatNetwork.FindPlayer(this,actor,method_01);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(p,null);
				if (!bVar2) {
					if (p._IsDead_k__BackingField == false) {
						if (0 < (long)authoritative) {
							p.HeadMaskBeforePrediction = p._HeadMask_k__BackingField;
							if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Combat_Gore_GoreSystem.Apply(p,&WStack_a8,authoritative,true);
						}
						if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_Combat_KillChainLog.get_Enabled();
						if (bVar2) {
							pSVar5 = this.Name;
							iStack_ac = actor;
							arg1 = func_0x02600b74(int_TypeInfo,&iStack_ac);
							iStack_b0 = shooter;
							arg2 = func_0x02600b74(int_TypeInfo,&iStack_b0);
							pSVar5 = System_String.Format("net={0} victim={1} shooter={2}",pSVar5,arg1,arg2);
							if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
							}
							Wardraft_Combat_KillChainLog.Log("killpredicted-recv",pSVar5);
						}
						UVar9.y = fVar8;
						UVar9.x = fVar7;
						UVar9.z = fVar6;
						Wardraft_Combat_CombatNetwork.PredictKill(this,p,shooter,zone,(uint)bVar1,localPos,localNormal,UVar9,0x3fffffff,cause, "",false,false,woundKind,in_stack_ffffffffffffff38);
					}
				}
			}
		}
		return;
	}

	public void ReportMelee(PlayerCombatState victim, Hitbox hitbox, Vector3 point, Vector3 normal, Vector3 origin, int knifeItemId, bool thrown = False, GoreHit gore, bool stab = True)
	{
		ushort uVar1;
		System_String_o **ppSVar2;
		int damage;
		int iVar3;
		byte zone;
		UnityEngine_Vector3_o direction;
		bool bVar4;
		int attacker;
		Wardraft_Combat_CombatNetwork_c *method_00;
		ulong uVar5;
		Wardraft_Weapons_KnifeSettings_o *pWVar6;
		System_Object_array *args;
		long lVar7;
		Il2CppObject *pIVar8;
		undefined8 uVar9;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Combat_PlayerCombatState_o *victim_00;
		MethodInfo *pMVar10;
		System_String_o *weapon;
		MethodInfo *method_03;
		byte woundKind;
		System_Func_bool__o *pSVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		Wardraft_Combat_PlayerHitboxes_o *x;
		UnityEngine_Transform_o *__this_00;
		System_String_o *pSVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localPos_00;
		UnityEngine_Vector3_o localNormal;
		UnityEngine_Vector3_o localNormal_00;
		MethodInfo *in_stack_fffffffffffffef8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		int iStack_b4;
		int iStack_b0;
		int iStack_ac;
		Wardraft_Combat_Gore_GoreHit_o WStack_a8;

		WStack_a8 = gore;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(victim,null);
		if (bVar4) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(hitbox,null);
		if (bVar4) {
			return;
		}
		if (victim == null) {
		LAB_02bcb5f4:
			ThrowNullReferenceException();
		}
		if (victim._IsLocal_k__BackingField != false) {
			return;
		}
		if (victim._IsDead_k__BackingField != false) {
			return;
		}
		bVar4 = Wardraft_Combat_PlayerCombatState.get_IsProtected(victim);
		if (bVar4) {
			return;
		}
		method_00 = Wardraft_Combat_CombatNetwork_TypeInfo;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar4 = Wardraft_Combat_CombatNetwork.get_MeleeAllowed(method_00);
		if (!bVar4) {
			return;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
		if (pSVar11 != null) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar11 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
				if (pSVar11 == null) goto LAB_02bcb5f4;
			}
			uVar5 = (*(code *)pSVar11.invoke_impl)(pSVar11.method_code,pSVar11.method);
			if ((uVar5 & 1) != 0) {
				return;
			}
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = Wardraft_Loading_PlayerReady.get_Frozen();
		if (bVar4) {
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Loading_PlayerReady.RefusedDamage = Wardraft_Loading_PlayerReady.RefusedDamage + 1;
			return;
		}
		this._MeleeHits_k__BackingField = this._MeleeHits_k__BackingField + 1;
		x = victim.hitboxes;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		__this_00 = 0x0;
		if (bVar4) {
			if ((hitbox == null) || (victim.hitboxes == null)) goto LAB_02bcb5f4;
			__this_00 = Wardraft_Combat_PlayerHitboxes.Bone(victim.hitboxes,hitbox.boneIndex);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar4) {
			if (__this_00 == null) goto LAB_02bcb5f4;
			UVar20 = UnityEngine_Transform.InverseTransformPoint(__this_00,point);
			fStack_c8 = UVar20.z;
			fStack_c4 = UVar20.y;
			fStack_c0 = UVar20.x;
		}
		else {
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_c0 = (pUVar12.zeroVector).x;
			fStack_c4 = (pUVar12.zeroVector).y;
			fStack_c8 = (pUVar12.zeroVector).z;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar4) {
			if (__this_00 == null) goto LAB_02bcb5f4;
			UVar20 = UnityEngine_Transform.InverseTransformDirection(__this_00,normal);
			fStack_d4 = UVar20.z;
			fStack_d0 = UVar20.y;
			fStack_cc = UVar20.x;
		}
		else {
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_cc = (pUVar12.upVector).x;
			fStack_d0 = (pUVar12.upVector).y;
			fStack_d4 = (pUVar12.upVector).z;
		}
		uVar1 = this.meleeSeq + 1;
		this.meleeSeq = uVar1;
		pWVar6 = Wardraft_Weapons_KnifeSettings.Get();
		if (pWVar6 == null) goto LAB_02bcb5f4;
		damage = pWVar6.damage;
		bVar4 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_a8);
		if (bVar4) {
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreSystem.Predict(victim,&WStack_a8);
		}
		fVar14 = point.x - origin.x;
		fVar16 = point.y - origin.y;
		fVar18 = point.z - origin.z;
		iVar3 = hitbox.boneIndex;
		fVar19 = fVar18 * fVar18 + fVar14 * fVar14 + fVar16 * fVar16;
		if (fVar19 <= 1e-06) {
			fVar15 = -normal.x;
			fVar17 = -normal.y;
			fVar19 = -normal.z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = SQRT(fVar19);
			if (fVar19 <= 1e-05) {
				pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar15 = (pUVar12.zeroVector).x;
				fVar17 = (pUVar12.zeroVector).y;
				fVar19 = (pUVar12.zeroVector).z;
			}
			else {
				fVar15 = fVar14 / fVar19;
				fVar17 = fVar16 / fVar19;
				fVar19 = fVar18 / fVar19;
			}
		}
		pMVar10 = 0x0;
		UVar20.y = fVar17;
		UVar20.x = fVar15;
		UVar20.z = fVar19;
		Wardraft_Combat_PlayerCombatState.LocalPreviewMelee(victim,iVar3,point,normal,UVar20,stab);
		uVar1 = uVar1 | 0x8000;
		bVar4 = Wardraft_Combat_CombatNetwork.get_Online(this,method_01);
		if (bVar4) {
			if (hitbox == null) goto LAB_02bcb5f4;
			ppSVar2 = &"";
			if (!stab) {
				ppSVar2 = &"slash";
			}
			weapon = *ppSVar2;
			localPos.y = fStack_c4;
			localPos.x = fStack_c0;
			localPos.z = fStack_c8;
			localNormal.y = fStack_d0;
			localNormal.x = fStack_cc;
			localNormal.z = fStack_d4;
			Wardraft_Combat_CombatNetwork.SendHit(this,victim,knifeItemId,weapon,uVar1,hitbox.zone,damage,hitbox.boneIndex,localPos,localNormal,origin,1,thrown,WStack_a8,in_stack_fffffffffffffef8);
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_Combat_KillChainLog.get_Enabled();
			if (bVar4) {
				args = func_0x02600adc(object___TypeInfo,4);
				if (args == null) goto LAB_02bcb5f4;
				pSVar13 = this.Name;
				if ((pSVar13 != null) && (lVar7 = func_0x02600b70(pSVar13,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_02bcb604:
					uVar9 = func_0x02600cac();
					FUN_02600b5c(uVar9,0);
				}
				if ((int)args.Length == 0) {
		LAB_02bcb600:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pSVar13;
				func_0x026009b8(args.m_Items,pSVar13);
				iStack_ac = victim._Actor_k__BackingField;
				pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_ac);
				if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02bcb604;
				if ((uint)args.Length < 2) goto LAB_02bcb600;
				args[1] = pIVar8;
				func_0x026009b8(args.m_Items + 1,pIVar8);
				iStack_b0 = damage;
				pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_b0);
				if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02bcb604;
				if ((uint)args.Length < 3) goto LAB_02bcb600;
				args[2] = pIVar8;
				func_0x026009b8(args.m_Items + 2,pIVar8);
				iStack_b4 = victim._Health_k__BackingField;
				pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_b4);
				if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02bcb604;
				if ((uint)args.Length < 4) goto LAB_02bcb600;
				args[3] = pIVar8;
				func_0x026009b8(args.m_Items + 3,pIVar8);
				pSVar13 = System_String.Format("net={0} victim={1} knife dmg={2} knownHp={3}",args);
				if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
				}
				Wardraft_Combat_KillChainLog.Log("hit-sent",pSVar13);
			}
			Wardraft_Combat_CombatNetwork.RememberShot(this,uVar1,0x0,weapon);
		}
		else {
			Wardraft_Combat_CombatNetwork.RememberShot(this,uVar1,0x0,pMVar10);
			if (hitbox == null) goto LAB_02bcb5f4;
		}
		Wardraft_Combat_CombatNetwork.Raise<ByteEnum,_object>(this,this.HitLanded,hitbox.zone,0x0, Method_Wardraft_Combat_CombatNetwork_Raise<HitZone,_Gun>__);
		method_03 = 0x0;
		pMVar10 = Method_Wardraft_Combat_CombatNetwork_Raise<Vector3,_HitZone,_Gun>__;
		Wardraft_Combat_CombatNetwork.Raise<Vector3,_ByteEnum,_object>(this,this.HitPointLanded,point,hitbox.zone, 0x0,  Method_Wardraft_Combat_CombatNetwork_Raise<Vector3,_HitZone,_Gun>__);
		Wardraft_Combat_CombatNetwork.RaiseLanded(this,point,hitbox.zone,0x0,method_03);
		bVar4 = Wardraft_Combat_CombatNetwork.get_Online(this,method_02);
		if (!bVar4) {
			Wardraft_Combat_CombatNetwork.ConfirmHitHere(this,victim_00,hitbox.zone,point,0x0,pMVar10);
			return;
		}
		attacker = Wardraft_Combat_CombatNetwork.get_LocalActor(this,victim_00);
		zone = hitbox.zone;
		iVar3 = hitbox.boneIndex;
		fVar19 = fVar18 * fVar18 + fVar14 * fVar14 + fVar16 * fVar16;
		if (0.0001 < fVar19) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = SQRT(fVar19);
			if (1e-05 < fVar19) {
				fVar14 = fVar14 / fVar19;
				fVar16 = fVar16 / fVar19;
				fVar18 = fVar18 / fVar19;
				goto LAB_02bcb564;
			}
		}
		pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar14 = (pUVar12.zeroVector).x;
		fVar16 = (pUVar12.zeroVector).y;
		fVar18 = (pUVar12.zeroVector).z;
		LAB_02bcb564:
		woundKind = 5;
		if (!stab) {
			woundKind = 6;
		}
		direction.y = fVar16;
		direction.x = fVar14;
		direction.z = fVar18;
		localPos_00.y = fStack_c4;
		localPos_00.x = fStack_c0;
		localPos_00.z = fStack_c8;
		localNormal_00.y = fStack_d0;
		localNormal_00.x = fStack_cc;
		localNormal_00.z = fStack_d4;
		Wardraft_Combat_CombatNetwork.PredictKill(this,victim,attacker,zone,iVar3,localPos_00,localNormal_00,direction,damage,1, "",thrown,true,woundKind,in_stack_fffffffffffffef8);
		return;
	}

	[CompilerGenerated]
	public int get_MeleeHits()
	{
		return this._MeleeHits_k__BackingField;
	}

	[CompilerGenerated]
	private void set_MeleeHits(int value)
	{
		this._MeleeHits_k__BackingField = value;
		return;
	}

	private void ConfirmHitHere(PlayerCombatState victim, HitZone zone, Vector3 point, Gun gun)
	{
		MethodInfo *pMVar1;
		long lVar2;
		long lVar3;
		System_Action_Vector3__HitZone__Gun__o *pSVar4;
		ulong uVar5;
		long lVar6;
		long lVar7;
		ulong uVar8;

		pSVar4 = this.HitConfirmed;
		this._HitsConfirmed_k__BackingField = this._HitsConfirmed_k__BackingField + 1;
		pMVar1 = Method_Wardraft_Combat_CombatNetwork_Raise<Vector3,_HitZone,_Gun>__;
		if (*(long *)(Method_Wardraft_Combat_CombatNetwork_Raise<Vector3,_HitZone,_Gun>__ + 0x38) == 0) {
			func_0x025e3510(Method_Wardraft_Combat_CombatNetwork_Raise<Vector3,_HitZone,_Gun>__);
		}
		if (pSVar4 != null) {
			lVar2 = (*(pSVar4.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar4,(pSVar4.klass.vtable)._9_GetInvocationList.method);
			if (0 < (int)*(ulong *)(lVar2 + 0x18)) {
				uVar8 = 0;
				uVar5 = *(ulong *)(lVar2 + 0x18) & 0xffffffff;
				do {
					lVar6 = *(long *)(lVar2 + 0x20 + uVar8 * 8);
					lVar7 = **(long **)(pMVar1 + 0x38);
					if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
						lVar7 = func_0x025e34b4(lVar7);
					}
					lVar3 = func_0x02600b70(lVar6,lVar7);
					if (lVar3 == 0) {
						ThrowInvalidCastException(lVar6,lVar7);
					}
					lVar7 = **(long **)(pMVar1 + 0x38);
					if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
						lVar7 = func_0x025e34b4(lVar7);
					}
					lVar3 = func_0x02600b70(lVar6,lVar7);
					if (lVar3 == 0) {
						ThrowInvalidCastException(lVar6,lVar7);
					}
					(**(code **)(lVar3 + 0x18)) (point.x,point.y,point.z,*(undefined8 *)(lVar3 + 0x40),zone,gun, *(undefined8 *)(lVar3 + 0x28));
					uVar5 = (ulong)*(uint *)(lVar2 + 0x18);
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)*(uint *)(lVar2 + 0x18));
			}
		}
		return;
	}

	public int ApplySelfHit(HitZone zone, int bone, Vector3 point, Vector3 normal, Vector3 origin, GunData data)
	{
		bool bVar1;
		int iVar2;
		int attacker;
		Wardraft_Combat_PlayerCombatState_o *victim;
		Wardraft_Combat_Gore_GoreHit_o gore;
		Wardraft_Weapons_GunData_o *__this_00;
		System_String_o *weapon;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Combat_PlayerHitboxes_o *x;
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
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		MethodInfo *in_stack_ffffffffffffff38;
		float fStack_b4;
		float fStack_b0;
		float fStack_a0;

		fVar7 = point.z;
		fVar6 = point.y;
		fVar5 = point.x;
		method_00 = (ulong)(uint)bone;
		pMVar3 = (ulong)zone;
		iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar3);
		victim = Wardraft_Combat_CombatNetwork.FindPlayer(this,iVar2,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(victim,null);
		__this_01 = 0x0;
		if (bVar1) {
			if (victim == null) goto LAB_02bcbd9c;
			x = victim.hitboxes;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			__this_01 = 0x0;
			if (bVar1) {
				if (victim.hitboxes == null) goto LAB_02bcbd9c;
				__this_01 = Wardraft_Combat_PlayerHitboxes.Bone(victim.hitboxes,bone);
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar1) {
			if (__this_01 == null) goto LAB_02bcbd9c;
			UVar15 = UnityEngine_Transform.InverseTransformPoint(__this_01,point);
			fStack_a0 = UVar15.z;
			fVar10 = UVar15.y;
			fVar12 = UVar15.x;
		}
		else {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_a0 = (pUVar4.zeroVector).z;
			fVar12 = (pUVar4.zeroVector).x;
			fVar10 = (pUVar4.zeroVector).y;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar1) {
			if (__this_01 == null) goto LAB_02bcbd9c;
			UVar15 = UnityEngine_Transform.InverseTransformDirection(__this_01,normal);
			fVar13 = UVar15.z;
			fVar9 = UVar15.y;
			fVar14 = UVar15.x;
		}
		else {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar14 = (pUVar4.upVector).x;
			fVar9 = (pUVar4.upVector).y;
			fVar13 = (pUVar4.upVector).z;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(data,null);
		if (bVar1) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_Combat_WeaponDamage.Compute(data,zone,bone, SQRT((origin.z - fVar7) * (origin.z - fVar7) + (origin.x - fVar5) * (origin.x - fVar5) + (origin.y - fVar6) * (origin.y - fVar6)));
		}
		else {
			iVar2 = 0x19;
		}
		if ((zone == 1) && (iVar2 <= this._LocalHealth_k__BackingField)) {
			iVar2 = this._LocalHealth_k__BackingField;
		}
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_SurfaceAudio.PlayFleshImpact(point);
		gore.kind = 0;
		gore.energy = 0;
		gore.px = 0;
		gore.py = 0;
		gore.pz = 0;
		gore.dx = 0;
		gore.dy = 0;
		gore.dz = 0;
		this._SelfHits_k__BackingField = this._SelfHits_k__BackingField + 1;
		pMVar3 = extraout_x1_00;
		if (zone == 1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(victim,null);
			gore.kind = 0;
			gore.energy = 0;
			gore.px = 0;
			gore.py = 0;
			gore.pz = 0;
			gore.dx = 0;
			gore.dy = 0;
			gore.dz = 0;
			pMVar3 = extraout_x1_01;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(data,null);
				gore.kind = 0;
				gore.energy = 0;
				gore.px = 0;
				gore.py = 0;
				gore.pz = 0;
				gore.dx = 0;
				gore.dy = 0;
				gore.dz = 0;
				pMVar3 = extraout_x1_02;
				if (bVar1) {
					fStack_b0 = fVar5 - origin.x;
					fStack_b4 = fVar6 - origin.y;
					fVar8 = fVar7 - origin.z;
					fVar11 = fVar8 * fVar8 + fStack_b0 * fStack_b0 + fStack_b4 * fStack_b4;
					if (fVar11 <= 1e-06) {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						fStack_b0 = (pUVar4.forwardVector).x;
						fStack_b4 = (pUVar4.forwardVector).y;
						fVar8 = (pUVar4.forwardVector).z;
					}
					else {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar11 = SQRT(fVar11);
						if (fVar11 <= 1e-05) {
							pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
							fStack_b0 = (pUVar4.zeroVector).x;
							fStack_b4 = (pUVar4.zeroVector).y;
							fVar8 = (pUVar4.zeroVector).z;
						}
						else {
							fStack_b0 = fStack_b0 / fVar11;
							fStack_b4 = fStack_b4 / fVar11;
							fVar8 = fVar8 / fVar11;
						}
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar15.y = fStack_b4;
					UVar15.x = fStack_b0;
					UVar15.z = fVar8;
					gore = Wardraft_Combat_Gore_GoreSystem.BulletHit(victim,point,UVar15,data, SQRT((origin.z - fVar7) * (origin.z - fVar7) + (origin.x - fVar5) * (origin.x - fVar5) + (origin.y - fVar6) * (origin.y - fVar6)));
					pMVar3 = extraout_x1_03;
				}
			}
		}
		attacker = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar3);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(data,null);
		weapon = "";
		if (bVar1) {
			if ((data == null) || (__this_00 = Wardraft_Weapons_GunData.get_Root(data), __this_00 == null)) {
		LAB_02bcbd9c:
				ThrowNullReferenceException();
			}
			weapon = UnityEngine_Object.get_name(__this_00);
		}
		localPos.y = fVar10;
		localPos.x = fVar12;
		localPos.z = fStack_a0;
		localNormal.y = fVar9;
		localNormal.x = fVar14;
		localNormal.z = fVar13;
		iVar2 = Wardraft_Combat_CombatNetwork.ApplyLocalDamage(this,iVar2,attacker,zone,bone,localPos,localNormal,origin,0,true,weapon,false,0,gore,in_stack_ffffffffffffff38);
		return iVar2;
	}

	[CompilerGenerated]
	public int get_SelfHits()
	{
		return this._SelfHits_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SelfHits(int value)
	{
		this._SelfHits_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_DamageApplied()
	{
		return this._DamageApplied_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DamageApplied(int value)
	{
		this._DamageApplied_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_HitsIgnored()
	{
		return this._HitsIgnored_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HitsIgnored(int value)
	{
		this._HitsIgnored_k__BackingField = value;
		return;
	}

	public int ApplyLocalDamage(int damage, int attacker, HitZone zone, int bone, Vector3 localPos, Vector3 localNormal, Vector3 origin, DamageCause cause = 0, bool self = False, string weapon, bool thrown = False, ushort shotSeq = 0, GoreHit gore)
	{
		System_String_o *a;
		int iVar1;
		int iVar2;
		UnityEngine_Vector3_o shotDirection;
		UnityEngine_Vector3_o bodyVelocity;
		bool bVar3;
		byte woundKind;
		int iVar4;
		ulong uVar5;
		Wardraft_Combat_PlayerCombatState_o *p;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		System_Byte_array *payload;
		System_Object_array *args;
		long lVar6;
		Il2CppObject *pIVar7;
		undefined8 uVar8;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar9;
		MethodInfo *method_01;
		MethodInfo *pMVar10;
		Wardraft_Combat_LocalDamage_o *a_00;
		MethodInfo *method_02;
		System_Func_bool__o *pSVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		System_Func_Vector3__o *pSVar13;
		System_Action_T__o *e;
		Wardraft_Network_Items_NetWriter_o *w;
		System_String_o *pSVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o v;
		float fStack_1bc;
		float fStack_1b8;
		float fStack_1b4;
		float fStack_198;
		float fStack_194;
		float fStack_190;
		ulonglong uStack_188;
		Wardraft_Combat_KillInfo_o WStack_180;
		byte abStack_15c [4];
		undefined1 auStack_158 [4];
		int aiStack_154 [3];
		undefined4 uStack_148;
		Wardraft_Combat_LocalDamage_o WStack_140;
		Wardraft_Combat_KillInfo_o WStack_110;
		Wardraft_Combat_KillInfo_o WStack_f0;
		Wardraft_Combat_LocalDamage_o WStack_d0;

		fVar16 = localPos.z;
		method_02 = (ulong)(uint)bone;
		pMVar10 = (ulong)(uint)attacker;
		WStack_140.weapon = 0x0;
		WStack_f0.cause = 0;
		WStack_f0.self = false;
		WStack_f0.headshot = false;
		WStack_f0._11_1_ = 0;
		WStack_f0.time = 0.0;
		WStack_f0.victim = 0;
		WStack_f0.killer = 0;
		WStack_f0.thrown = false;
		WStack_f0._25_7_ = 0;
		WStack_f0.weapon = 0x0;
		WStack_110.cause = 0;
		WStack_110.self = false;
		WStack_110.headshot = false;
		WStack_110._11_1_ = 0;
		WStack_110.time = 0.0;
		WStack_110.victim = 0;
		WStack_110.killer = 0;
		WStack_110.thrown = false;
		WStack_110._25_7_ = 0;
		WStack_110.weapon = 0x0;
		WStack_140.healthAfter = 0;
		WStack_140.zone = 0;
		WStack_140.killed = false;
		WStack_140.cause = 0;
		WStack_140.self = false;
		WStack_140.damage = 0;
		WStack_140.attacker = 0;
		WStack_140.origin.z = 0.0;
		WStack_140._28_4_ = 0;
		WStack_140.origin.x = 0.0;
		WStack_140.origin.y = 0.0;
		uStack_148 = 0;
		if (((this._LocalDead_k__BackingField != false) || (fVar15 = UnityEngine_Time.get_time(), damage < 1)) || (fVar15 < this._LocalProtectedUntil_k__BackingField)) {
		LAB_02bcbef8:
			this._HitsIgnored_k__BackingField = this._HitsIgnored_k__BackingField + 1;
			return 0;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
		if (pSVar11 != null) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar11 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
				if (pSVar11 == null) goto LAB_02bccb0c;
			}
			uVar5 = (*(code *)pSVar11.invoke_impl)(pSVar11.method_code,pSVar11.method);
			if ((uVar5 & 1) != 0) goto LAB_02bcbef8;
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Loading_PlayerReady.get_Frozen();
		if (bVar3) {
			this._HitsIgnored_k__BackingField = this._HitsIgnored_k__BackingField + 1;
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo);
			}
			Wardraft_Loading_PlayerReady.RefusedDamage = Wardraft_Loading_PlayerReady.RefusedDamage + 1;
			return 0;
		}
		iVar1 = this._LocalHealth_k__BackingField;
		this._LocalHealth_k__BackingField = iVar1 - damage & (iVar1 - damage >> 0x1f ^ 0xffffffffU);
		fVar15 = UnityEngine_Time.get_time();
		iVar2 = this._LocalHealth_k__BackingField;
		this._LastDamageTime_k__BackingField = fVar15;
		this.regenAccum = 0.0;
		this._DamageApplied_k__BackingField = (this._DamageApplied_k__BackingField + iVar1) - iVar2;
		pMVar9 = method_00;
		if (self) {
			attacker = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
			pMVar9 = extraout_x1;
		}
		WStack_110.cause = 0;
		WStack_110.self = false;
		WStack_110.headshot = false;
		WStack_110._11_1_ = 0;
		WStack_110.time = 0.0;
		WStack_110.victim = 0;
		WStack_110.killer = 0;
		WStack_110.thrown = false;
		WStack_110._25_7_ = 0;
		WStack_110.weapon = 0x0;
		a = "";
		if (weapon != null) {
			a = weapon;
		}
		WStack_110.victim = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar9);
		uVar8 = WStack_110._8_8_;
		WStack_110.killer = attacker;
		WStack_110.self = self;
		WStack_110.cause = cause;
		WStack_110._11_5_ = SUB85(uVar8,3);
		WStack_110.headshot = zone == 1;
		fVar15 = UnityEngine_Time.get_time();
		WStack_110.time = fVar15;
		WStack_110.weapon = a;
		func_0x026009b8(&WStack_110.weapon,a);
		WStack_110.thrown = thrown;
		WStack_f0.cause = WStack_110.cause;
		WStack_f0.self = WStack_110.self;
		WStack_f0.headshot = WStack_110.headshot;
		WStack_f0._11_1_ = WStack_110._11_1_;
		WStack_f0.time = WStack_110.time;
		WStack_f0.victim = WStack_110.victim;
		WStack_f0.killer = WStack_110.killer;
		WStack_f0.thrown = thrown;
		WStack_f0._25_7_ = WStack_110._25_7_;
		WStack_f0.weapon = WStack_110.weapon;
		pMVar9 = extraout_x1_00;
		if (iVar2 < 1) {
			this._LocalKilledBy_k__BackingField = attacker;
			this._LocalDeathCause_k__BackingField = cause;
			this._LocalKilledSelf_k__BackingField = self;
			this._LocalDead_k__BackingField = true;
			(this._LocalLastDeath_k__BackingField).cause = WStack_110.cause;
			(this._LocalLastDeath_k__BackingField).self = WStack_110.self;
			(this._LocalLastDeath_k__BackingField).headshot = WStack_110.headshot;
			(this._LocalLastDeath_k__BackingField).field_0xb = WStack_110._11_1_;
			(this._LocalLastDeath_k__BackingField).time = WStack_110.time;
			(this._LocalLastDeath_k__BackingField).victim = WStack_110.victim;
			(this._LocalLastDeath_k__BackingField).killer = WStack_110.killer;
			(this._LocalLastDeath_k__BackingField).thrown = thrown;
			*(undefined7 *)&(this._LocalLastDeath_k__BackingField).field_0x19 = WStack_110._25_7_;
			(this._LocalLastDeath_k__BackingField).weapon = WStack_110.weapon;
			func_0x026009b8(&(this._LocalLastDeath_k__BackingField).weapon,0);
			pMVar9 = extraout_x1_01;
		}
		iVar4 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar9);
		p = Wardraft_Combat_CombatNetwork.FindPlayer(this,iVar4,pMVar10);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(p,null);
		uStack_188 = 0;
		if (bVar3) {
			if (p == null) goto LAB_02bccb0c;
			uStack_188 = p._HeadMask_k__BackingField;
		}
		bVar3 = Wardraft_Combat_Gore_GoreHit.get_Valid(&gore);
		if (bVar3) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(p,null);
			if (bVar3) {
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_02 = 0x0;
				uStack_188 = Wardraft_Combat_Gore_GoreSystem.Apply(p,&gore,-1,true);
			}
		}
		if (cause == 1) {
			bVar3 = System_String.op_Equality(a,"slash");
		}
		else {
			if (cause == 2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(p,null);
				if (bVar3) {
					Wardraft_Combat_Gore_HalfFace.OnLocalFaceOff(p,iVar2 < 1);
					uStack_188 = p._HeadMask_k__BackingField;
				}
			}
			bVar3 = false;
		}
		if (bVar3 == false && 0 < iVar2) {
		LAB_02bcc2f8:
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_190 = (pUVar12.zeroVector).x;
			fStack_194 = (pUVar12.zeroVector).y;
			fStack_198 = (pUVar12.zeroVector).z;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(p,null);
			if (!bVar3) goto LAB_02bcc2f8;
			if (p == null) goto LAB_02bccb0c;
			UVar17 = Wardraft_Combat_PlayerCombatState.ShotDirection(p,origin,bone,localPos);
			fStack_198 = UVar17.z;
			fStack_194 = UVar17.y;
			fStack_190 = UVar17.x;
			fVar16 = fStack_198;
		}
		pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
		fStack_1b4 = (pUVar12.zeroVector).x;
		fStack_1b8 = (pUVar12.zeroVector).y;
		fStack_1bc = (pUVar12.zeroVector).z;
		if ((iVar2 < 1) && (pSVar13 = this.LocalVelocity, pSVar13 != null)) {
			fStack_1b8 = fStack_1b4;
			fStack_1b4 = (float)(*(code *)pSVar13.invoke_impl)(pSVar13.method_code,pSVar13.method);
			fVar15 = fVar16 * fVar16 + fStack_1b4 * fStack_1b4 + fStack_1b8 * fStack_1b8;
			fStack_1bc = fVar16;
			if (144.0 < fVar15) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar15 = SQRT(fVar15);
				fStack_1b4 = (fStack_1b4 / fVar15) * 12.0;
				fStack_1b8 = (fStack_1b8 / fVar15) * 12.0;
				fStack_1bc = (fVar16 / fVar15) * 12.0;
			}
		}
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Clear(this.writer);
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)this._LocalHealth_k__BackingField);
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Int(this.writer,attacker);
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.UShort(this.writer,shotSeq);
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Byte(this.writer,zone);
		iVar4 = iVar1 - this._LocalHealth_k__BackingField;
		if (0xfe < iVar4) {
			iVar4 = 0xff;
		}
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)iVar4 & ((byte)(iVar4 >> 0x1f) ^ 0xff));
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)bone);
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.SmallVector(this.writer,localPos);
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Direction(this.writer,localNormal);
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Bool(this.writer,iVar2 < 1);
		if (this.writer == null) goto LAB_02bccb0c;
		fVar16 = fStack_198 * fStack_198 + fStack_190 * fStack_190 + fStack_194 * fStack_194;
		Wardraft_Network_Items_NetWriter.Bool(this.writer,0.01 < fVar16);
		if (0.01 < fVar16) {
			if (this.writer == null) goto LAB_02bccb0c;
			UVar17.y = fStack_194;
			UVar17.x = fStack_190;
			UVar17.z = fStack_198;
			Wardraft_Network_Items_NetWriter.Direction(this.writer,UVar17);
		}
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Byte(this.writer,cause);
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Bool(this.writer,self);
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.ShortString(this.writer,a);
		if (this.writer == null) goto LAB_02bccb0c;
		Wardraft_Network_Items_NetWriter.Bool(this.writer,thrown);
		if (iVar2 < 1) {
			if (this.writer == null) goto LAB_02bccb0c;
			v.y = fStack_1b8;
			v.x = fStack_1b4;
			v.z = fStack_1bc;
			Wardraft_Network_Items_NetWriter.Velocity(this.writer,v);
		}
		if ((uStack_188 != 0) || (bVar3 = Wardraft_Combat_Gore_GoreHit.get_Valid(&gore), bVar3)) {
			w = this.writer;
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_HeadGore.WriteMask(w,uStack_188);
			Wardraft_Combat_Gore_GoreHit.Write(&gore,this.writer);
		}
		if (iVar2 < 1) {
			__this_00 = this.items;
			if (__this_00 == null) {
				__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
				if (__this_00 == null) goto LAB_02bcc5bc;
			}
			Wardraft_Network_Items_ItemNetwork.FlushSpawns(__this_00);
		}
		LAB_02bcc5bc:
		if (this.writer == null) {
		LAB_02bccb0c:
			ThrowNullReferenceException();
		}
		payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
		Wardraft_Combat_CombatNetwork.Send(this,0xa2,payload,0,method_02);
		bVar3 = Wardraft_Combat_CombatNetwork.get_Online(this,method_01);
		if (bVar3) {
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Combat_KillChainLog.get_Enabled();
			if (bVar3) {
				args = func_0x02600adc(object___TypeInfo,5);
				if (args == null) goto LAB_02bccb0c;
				pSVar14 = this.Name;
				if ((pSVar14 != null) && (lVar6 = func_0x02600b70(pSVar14,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		LAB_02bccb14:
					uVar8 = func_0x02600cac();
					FUN_02600b5c(uVar8,0);
				}
				if ((int)args.Length == 0) {
		LAB_02bccb10:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pSVar14;
				func_0x026009b8(args.m_Items,pSVar14);
				WStack_d0.damage = attacker;
				pIVar7 = func_0x02600b74(int_TypeInfo,&WStack_d0);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bccb14;
				if ((uint)args.Length < 2) goto LAB_02bccb10;
				args[1] = pIVar7;
				func_0x026009b8(args.m_Items + 1,pIVar7);
				aiStack_154[0] = this._LocalHealth_k__BackingField;
				pIVar7 = func_0x02600b74(int_TypeInfo,aiStack_154);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bccb14;
				if ((uint)args.Length < 3) goto LAB_02bccb10;
				args[2] = pIVar7;
				func_0x026009b8(args.m_Items + 2,pIVar7);
				auStack_158[0] = iVar2 < 1;
				pIVar7 = func_0x02600b74(bool_TypeInfo,auStack_158);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bccb14;
				if ((uint)args.Length < 4) goto LAB_02bccb10;
				args[3] = pIVar7;
				func_0x026009b8(args.m_Items + 3,pIVar7);
				abStack_15c[0] = cause;
				pIVar7 = func_0x02600b74(Wardraft_Combat_DamageCause_TypeInfo,abStack_15c);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bccb14;
				if ((uint)args.Length < 5) goto LAB_02bccb10;
				args[4] = pIVar7;
				func_0x026009b8(args.m_Items + 4,pIVar7);
				pSVar14 = System_String.Format("net={0} attacker={1} hp={2} killed={3} cause={4}",args);
				if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
				}
				Wardraft_Combat_KillChainLog.Log("damaged-sent",pSVar14);
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar10 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(p,null);
		if (bVar3) {
			if (p == null) goto LAB_02bccb0c;
			if (p._IsLocal_k__BackingField != false) {
				iVar4 = this._LocalHealth_k__BackingField;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				woundKind = Wardraft_Combat_CombatNetwork.WoundKindOf(cause,a,pMVar10);
				shotDirection.y = fStack_194;
				shotDirection.x = fStack_190;
				shotDirection.z = fStack_198;
				bodyVelocity.y = fStack_1b8;
				bodyVelocity.x = fStack_1b4;
				bodyVelocity.z = fStack_1bc;
				Wardraft_Combat_PlayerCombatState.ApplyDamaged(p,iVar4,attacker,zone,bone,localPos,localNormal,iVar2 < 1,shotDirection,cause, bodyVelocity,woundKind);
			}
		}
		e = this.LocalDamaged;
		WStack_140._8_7_ = (uint7)(iVar2 < 1) << 0x28;
		WStack_140.origin._0_8_ = origin._0_8_;
		WStack_140.self = self;
		WStack_140._8_6_ = (uint6)CONCAT31(WStack_140._13_3_,zone) << 0x20;
		WStack_140._28_4_ = 0;
		WStack_140.origin.z = origin.z;
		WStack_140.cause = cause;
		WStack_140.healthAfter = this._LocalHealth_k__BackingField;
		WStack_140.attacker = attacker;
		WStack_140.damage = iVar1 - this._LocalHealth_k__BackingField;
		WStack_140.weapon = a;
		func_0x026009b8(&WStack_140.weapon,a);
		a_00 = &WStack_d0;
		WStack_d0.healthAfter = WStack_140.healthAfter;
		WStack_d0.zone = WStack_140.zone;
		WStack_d0.killed = WStack_140.killed;
		WStack_d0.cause = WStack_140.cause;
		WStack_d0.self = WStack_140.self;
		WStack_d0.damage = WStack_140.damage;
		WStack_d0.attacker = WStack_140.attacker;
		WStack_d0.origin.z = WStack_140.origin.z;
		WStack_d0._28_4_ = WStack_140._28_4_;
		WStack_d0.origin.x = WStack_140.origin.x;
		WStack_d0.origin.y = WStack_140.origin.y;
		WStack_d0.weapon = WStack_140.weapon;
		Wardraft_Combat_CombatNetwork.Raise<LocalDamage>(this,e,a_00, Method_Wardraft_Combat_CombatNetwork_Raise<LocalDamage>__);
		if (iVar2 < 1) {
			WStack_180.cause = WStack_f0.cause;
			WStack_180.self = WStack_f0.self;
			WStack_180.headshot = WStack_f0.headshot;
			WStack_180._11_1_ = WStack_f0._11_1_;
			WStack_180.time = WStack_f0.time;
			WStack_180.victim = WStack_f0.victim;
			WStack_180.killer = WStack_f0.killer;
			WStack_180.thrown = WStack_f0.thrown;
			WStack_180._25_7_ = WStack_f0._25_7_;
			WStack_180.weapon = WStack_f0.weapon;
			Wardraft_Combat_CombatNetwork.RecordKill(this,&WStack_180,a_00);
			Wardraft_Combat_CombatNetwork.Raise<int>(this,this.LocalDied,attacker, Method_Wardraft_Combat_CombatNetwork_Raise<int>__);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_CombatNetwork._Main_k__BackingField == this) {
				if (zone == 1) {
					if ((byte)(cause - 5) < 2) goto LAB_02bccb00;
				}
				else if (((byte)(cause - 5) < 2) || (gore.kind != 3)) goto LAB_02bccb00;
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreSystem.OnLocalHeadDeath();
			}
		}
		LAB_02bccb00:
		return iVar1 - this._LocalHealth_k__BackingField;
	}

	public void LocalRespawn(float protection, Vector3 spawnHead)
	{
		bool bVar1;
		int iVar2;
		long lVar3;
		undefined8 *puVar4;
		System_Byte_array *payload;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		MethodInfo *method_00;
		System_Action_o *pSVar5;
		MethodInfo *in_x4;
		ulong uVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_Network_Items_NetWriter_o *__this_01;
		ulong uVar8;
		float fVar9;
		double dVar10;
		float fVar11;
		float fVar12;
		double dVar13;
		UnityEngine_Vector3_o v;
		double dStack_58;

		fVar9 = -1.0;
		this._LocalDead_k__BackingField = false;
		this._LocalKilledBy_k__BackingField = 0;
		this._LocalKilledSelf_k__BackingField = false;
		this.regenAccum = 0.0;
		this._LastDamageTime_k__BackingField = -1000.0;
		this._LocalHealth_k__BackingField = this.maxHealth;
		if (0.0 < protection) {
			fVar9 = UnityEngine_Time.get_time();
			fVar9 = fVar9 + protection;
		}
		this._LocalProtectedUntil_k__BackingField = fVar9;
		if (this.writer == null) goto LAB_02bcd490;
		Wardraft_Network_Items_NetWriter.Clear(this.writer);
		if (this.writer == null) goto LAB_02bcd490;
		Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)this._LocalHealth_k__BackingField);
		__this_01 = this.writer;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar13 = (double)(protection * 1000.0);
		dVar10 = (double)func_0x05699b50(dVar13,&dStack_58);
		if (0.0 <= protection * 1000.0) {
			if (dVar10 == 0.5) {
				dVar10 = 1.0;
				goto LAB_02bcd2a0;
			}
			dStack_58 = (double)(long)(dVar13 + 0.5);
		}
		else if (dVar10 == -0.5) {
			dVar10 = -1.0;
		LAB_02bcd2a0:
			if (((long)dStack_58 & 1U) != 0) {
				dStack_58 = dStack_58 + dVar10;
			}
		}
		else {
			dStack_58 = (double)(long)(dVar13 + -0.5);
		}
		iVar2 = -0x80000000;
		if (dStack_58 != INFINITY) {
			iVar2 = (int)dStack_58;
		}
		if (0xfffe < iVar2) {
			iVar2 = 0xffff;
		}
		if (__this_01 != null) {
			Wardraft_Network_Items_NetWriter.UShort(__this_01,(ushort)iVar2 & ((ushort)(iVar2 >> 0x1f) ^ 0xffff));
			if (this.writer != null) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar9 = spawnHead.x - (pUVar7.zeroVector).x;
				fVar11 = spawnHead.y - (pUVar7.zeroVector).y;
				fVar12 = spawnHead.z - (pUVar7.zeroVector).z;
				fVar9 = fVar12 * fVar12 + fVar9 * fVar9 + fVar11 * fVar11;
				Wardraft_Network_Items_NetWriter.Bool(this.writer,9.9999994e-11 <= fVar9);
				if (9.9999994e-11 <= fVar9) {
					if (this.writer == null) goto LAB_02bcd490;
					v.z = spawnHead.z - (this._WorldOrigin_k__BackingField).z;
					v.y = spawnHead.y - (this._WorldOrigin_k__BackingField).y;
					v.x = spawnHead.x - (this._WorldOrigin_k__BackingField).x;
					Wardraft_Network_Items_NetWriter.Vector3(this.writer,v);
				}
				iVar2 = this._LocalLife_k__BackingField + 1;
				this._LocalLife_k__BackingField = iVar2;
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Int(this.writer,iVar2);
					if (this.writer != null) {
						payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
						Wardraft_Combat_CombatNetwork.Send(this,0xa3,payload,0,in_x4);
						fVar9 = UnityEngine_Time.get_unscaledTime();
						this.nextHeartbeat = fVar9 + 4.0;
						iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
						__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,iVar2,payload);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar1) {
							if (__this_00 == null) goto LAB_02bcd490;
							if (__this_00._IsLocal_k__BackingField != false) {
								Wardraft_Combat_PlayerCombatState.Respawn(__this_00,protection,false,(UnityEngine_Vector3_o)ZEXT412(0));
							}
						}
						pSVar5 = this.LocalRespawned;
						if (pSVar5 != null) {
							lVar3 = (*(pSVar5.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar5,(pSVar5.klass.vtable)._9_GetInvocationList.method);
							if (0 < (int)*(ulong *)(lVar3 + 0x18)) {
								uVar8 = 0;
								uVar6 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
								do {
									puVar4 = *(undefined8 **)(lVar3 + 0x20 + uVar8 * 8);
									if (*puVar4 != System_Action_TypeInfo) {
										ThrowInvalidCastException();
									}
									(*(code *)puVar4[3])(puVar4[8],puVar4[5]);
									uVar6 = (ulong)*(uint *)(lVar3 + 0x18);
									uVar8 = uVar8 + 1;
								} while ((long)uVar8 < (long)(int)*(uint *)(lVar3 + 0x18));
							}
						}
						return;
					}
				}
			}
		}
		LAB_02bcd490:
		ThrowNullReferenceException();
	}

	public void EndLocalProtection()
	{
		ushort uVar1;
		bool bVar2;
		int actor;
		VirtualInvokeData *pVVar3;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *pMVar4;
		MethodInfo *in_x2;
		undefined8 uVar5;
		Wardraft_Combat_ICombatTransport_c *pWVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Combat_ICombatTransport_o *pWVar10;
		float fVar11;

		fVar11 = UnityEngine_Time.get_time();
		if (this._LocalProtectedUntil_k__BackingField <= fVar11) {
			return;
		}
		this._LocalProtectedUntil_k__BackingField = -1.0;
		actor = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
		__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,actor,in_x2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			if (__this_00._IsLocal_k__BackingField != false) {
				Wardraft_Combat_PlayerCombatState.EndProtection(__this_00);
			}
		}
		pMVar4 = Method_System_Array_Empty<byte>__;
		lVar7 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
		if (lVar7 == 0) {
			func_0x025e3510(Method_System_Array_Empty<byte>__);
			lVar7 = *(long *)(pMVar4 + 0x38);
		}
		lVar7 = *(long *)(lVar7 + 0x10);
		if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
			lVar7 = func_0x025e34b4();
		}
		if (*(int *)(lVar7 + 0xe0) == 0) {
			func_0x02600b6c();
		}
		lVar7 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
		if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
			lVar7 = func_0x025e34b4();
		}
		pMVar4 = 0xa4;
		uVar5 = **(undefined8 **)(lVar7 + 0xb8);
		bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,pMVar4);
		if (bVar2) {
			pWVar10 = this._Transport_k__BackingField;
			pWVar6 = pWVar10.klass;
			uVar1._0_1_ = (pWVar6._2).rank;
			uVar1._1_1_ = (pWVar6._2).minimumAlignment;
			uVar8 = (ulong)uVar1;
			if (uVar8 != 0) {
				piVar9 = &((pWVar6._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
						pVVar3 = pWVar6.vtable + (*piVar9 + 3);
						goto LAB_02bc4f08;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
			(*pVVar3.methodPtr)(pWVar10,0xa4,uVar5,0,pVVar3.method);
			this._MessagesSent_k__BackingField = this._MessagesSent_k__BackingField + 1;
		}
		return;
	}

	public void ClearMatchState()
	{
		MethodInfo *pMVar1;
		Il2CppObject *__this_00;
		bool bVar2;
		int actor;
		Wardraft_Combat_PlayerCombatState_o *__this_01;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *in_x4;
		long lVar3;
		float fVar4;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_78;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_60;

		SStack_60._dictionary = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._currentValue = 0x0;
		fVar4 = this._LocalProtectedUntil_k__BackingField;
		this._LocalProtectedUntil_k__BackingField = -1.0;
		actor = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method);
		__this_01 = Wardraft_Combat_CombatNetwork.FindPlayer(this,actor,in_x2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar2) {
			if (__this_01 == null) goto LAB_02bcd89c;
			if (__this_01._IsLocal_k__BackingField != false) {
				Wardraft_Combat_PlayerCombatState.ClearMatchEffects(__this_01);
			}
		}
		if ((this.players != null) && (__this_02 = System_Collections_Generic_Dictionary<int,_object>.get_Values(this.players, Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Values__), __this_02 != null)) {
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_78,__this_02,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._dictionary = SStack_78._dictionary;
			SStack_60._currentValue = SStack_78._currentValue;
			while( true ) {
				do {
					bVar2 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__);
					__this_00 = SStack_60._currentValue;
					if (!bVar2) {
						System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
						pMVar1 = Method_System_Array_Empty<byte>__;
						if (0.0 < fVar4) {
							lVar3 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
							if (lVar3 == 0) {
								func_0x025e3510(Method_System_Array_Empty<byte>__);
								lVar3 = *(long *)(pMVar1 + 0x38);
							}
							lVar3 = *(long *)(lVar3 + 0x10);
							if ((*(byte *)(lVar3 + 0x135) & 1) == 0) {
								lVar3 = func_0x025e34b4();
							}
							if (*(int *)(lVar3 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar3 = *(long *)(*(long *)(pMVar1 + 0x38) + 0x10);
							if ((*(byte *)(lVar3 + 0x135) & 1) == 0) {
								lVar3 = func_0x025e34b4();
							}
							Wardraft_Combat_CombatNetwork.Send(this,0xa4,**(undefined8 **)(lVar3 + 0xb8),0,in_x4);
						}
						return;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
				} while (!bVar2);
				if (__this_00 == null) break;
				if (*(bool *)((long)__this_00 + 0x54) == false) {
					Wardraft_Combat_PlayerCombatState.ClearMatchEffects(__this_00);
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02bcd89c:
		ThrowNullReferenceException();
	}

	public static int ChunkTop(int hp, int chunk, int max)
	{
		int iVar1;
		int iVar2;

		if (hp < 1) {
			iVar2 = 0;
		}
		else {
			iVar2 = max;
			if (0 < chunk) {
				iVar1 = 0;
				if (chunk != 0) {
					iVar1 = (hp + chunk + -1) / chunk;
				}
				iVar2 = iVar1 * chunk;
				if (max <= iVar1 * chunk) {
					iVar2 = max;
				}
			}
		}
		return iVar2;
	}

	private void TickRegen()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Combat_CombatSettings_o *pWVar7;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		System_Byte_array *payload;
		long lVar8;
		long lVar9;
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1;
		System_Action_int__int__bool__o *pSVar11;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		uint uVar12;
		ulong uVar13;
		int iVar14;
		long lVar15;
		long lVar16;
		ulong uVar17;
		float fVar18;
		float fVar19;

		if (((this._LocalDead_k__BackingField != false) || (this._LocalHealth_k__BackingField < 1)) || (this.maxHealth <= this._LocalHealth_k__BackingField)) {
		LAB_02bc799c:
			this.regenAccum = 0.0;
			return;
		}
		pWVar7 = Wardraft_Combat_CombatSettings.Get();
		iVar1 = this._LocalHealth_k__BackingField;
		iVar6 = pWVar7.healthChunk;
		iVar2 = this.maxHealth;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (iVar1 < 1) {
			iVar14 = 0;
		}
		else {
			iVar14 = iVar2;
			if (0 < iVar6) {
				iVar3 = 0;
				if (iVar6 != 0) {
					iVar3 = (iVar1 + iVar6 + -1) / iVar6;
				}
				iVar14 = iVar3 * iVar6;
				if (iVar2 <= iVar3 * iVar6) {
					iVar14 = iVar2;
				}
			}
		}
		if ((iVar14 <= this._LocalHealth_k__BackingField) || (fVar18 = UnityEngine_Time.get_time(), fVar18 - this._LastDamageTime_k__BackingField < pWVar7.regenDelay)) goto LAB_02bc799c;
		fVar19 = this.regenAccum;
		fVar18 = UnityEngine_Time.get_deltaTime();
		fVar19 = fVar19 + fVar18;
		this.regenAccum = fVar19;
		fVar18 = pWVar7.regenInterval;
		if (pWVar7.regenInterval <= 0.02) {
			fVar18 = 0.02;
		}
		if (fVar19 < fVar18) {
			return;
		}
		uVar12 = 0;
		do {
			if (iVar14 <= (int)(this._LocalHealth_k__BackingField + uVar12)) break;
			fVar19 = fVar19 - fVar18;
			this.regenAccum = fVar19;
			iVar1 = pWVar7.regenAmount;
			if (iVar1 < 2) {
				iVar1 = 1;
			}
			uVar12 = iVar1 + uVar12;
		} while (fVar18 <= fVar19);
		if ((int)uVar12 < 1) {
			return;
		}
		uVar4 = iVar14 - this._LocalHealth_k__BackingField;
		if ((int)uVar4 <= (int)uVar12) {
			uVar12 = uVar4;
		}
		pMVar10 = (ulong)uVar12;
		method_00 = 0x0;
		if (((int)uVar12 < 1) || (this._LocalDead_k__BackingField != false)) {
			return;
		}
		iVar1 = this._LocalHealth_k__BackingField + uVar12;
		iVar6 = this.maxHealth;
		if (iVar1 <= this.maxHealth) {
			iVar6 = iVar1;
		}
		iVar1 = iVar6 - this._LocalHealth_k__BackingField;
		this._LocalHealth_k__BackingField = iVar6;
		if (iVar1 < 1) {
			return;
		}
		iVar6 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar10);
		__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,iVar6,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar5) {
			if (__this_00 == null) goto LAB_02bcdad4;
			if (__this_00._IsLocal_k__BackingField != false) {
				Wardraft_Combat_PlayerCombatState.SetHealth(__this_00,this._LocalHealth_k__BackingField);
			}
		}
		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.writer);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)this._LocalHealth_k__BackingField);
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Bool(this.writer,false);
					if (this.writer != null) {
						payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
						Wardraft_Combat_CombatNetwork.Send(this,0xb3,payload,0,in_x4);
						pSVar11 = this.LocalHealed;
						iVar6 = this._LocalHealth_k__BackingField;
						this._HealsSent_k__BackingField = this._HealsSent_k__BackingField + 1;
						pMVar10 = Method_Wardraft_Combat_CombatNetwork_Raise<int,_int,_bool>__;
						if (*(long *)(Method_Wardraft_Combat_CombatNetwork_Raise<int,_int,_bool>__ + 0x38) == 0) {
							func_0x025e3510(Method_Wardraft_Combat_CombatNetwork_Raise<int,_int,_bool>__,pSVar11, iVar1,iVar6);
						}
						if (pSVar11 != null) {
							lVar8 = (*(pSVar11.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar11,(pSVar11.klass.vtable)._9_GetInvocationList.method);
							if (0 < (int)*(ulong *)(lVar8 + 0x18)) {
								uVar17 = 0;
								uVar13 = *(ulong *)(lVar8 + 0x18) & 0xffffffff;
								do {
									lVar15 = *(long *)(lVar8 + 0x20 + uVar17 * 8);
									lVar16 = **(long **)(pMVar10 + 0x38);
									if ((*(byte *)(lVar16 + 0x135) & 1) == 0) {
										lVar16 = func_0x025e34b4(lVar16);
									}
									lVar9 = func_0x02600b70(lVar15,lVar16);
									if (lVar9 == 0) {
										ThrowInvalidCastException(lVar15,lVar16);
									}
									lVar16 = **(long **)(pMVar10 + 0x38);
									if ((*(byte *)(lVar16 + 0x135) & 1) == 0) {
										lVar16 = func_0x025e34b4(lVar16);
									}
									lVar9 = func_0x02600b70(lVar15,lVar16);
									if (lVar9 == 0) {
										ThrowInvalidCastException(lVar15,lVar16);
									}
									(**(code **)(lVar9 + 0x18)) (*(undefined8 *)(lVar9 + 0x40),iVar1,iVar6,0,*(undefined8 *)(lVar9 + 0x28));
									uVar13 = (ulong)*(uint *)(lVar8 + 0x18);
									uVar17 = uVar17 + 1;
								} while ((long)uVar17 < (long)(int)*(uint *)(lVar8 + 0x18));
							}
						}
						return;
					}
				}
			}
		}
		LAB_02bcdad4:
		ThrowNullReferenceException();
	}

	private void Heal(int amount, bool siphon)
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		System_Byte_array *payload;
		long lVar4;
		long lVar5;
		MethodInfo *pMVar6;
		MethodInfo *extraout_x1;
		System_Action_int__int__bool__o *pSVar7;
		MethodInfo *pMVar8;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		ulong uVar9;
		long lVar10;
		long lVar11;
		ulong uVar12;

		pMVar8 = (ulong)siphon;
		pMVar6 = (ulong)(uint)amount;
		method_00 = pMVar8;
		if ((amount < 1) || (this._LocalDead_k__BackingField != false)) {
			return;
		}
		iVar1 = this._LocalHealth_k__BackingField + amount;
		iVar3 = this.maxHealth;
		if (iVar1 <= this.maxHealth) {
			iVar3 = iVar1;
		}
		iVar1 = iVar3 - this._LocalHealth_k__BackingField;
		this._LocalHealth_k__BackingField = iVar3;
		if (iVar1 < 1) {
			return;
		}
		iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar6);
		__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,iVar3,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			if (__this_00 == null) goto LAB_02bcdad4;
			if (__this_00._IsLocal_k__BackingField != false) {
				Wardraft_Combat_PlayerCombatState.SetHealth(__this_00,this._LocalHealth_k__BackingField);
			}
		}
		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.writer);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)this._LocalHealth_k__BackingField);
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Bool(this.writer,siphon);
					if (this.writer != null) {
						payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
						Wardraft_Combat_CombatNetwork.Send(this,0xb3,payload,0,in_x4);
						pSVar7 = this.LocalHealed;
						iVar3 = this._LocalHealth_k__BackingField;
						this._HealsSent_k__BackingField = this._HealsSent_k__BackingField + 1;
						pMVar6 = Method_Wardraft_Combat_CombatNetwork_Raise<int,_int,_bool>__;
						if (*(long *)(Method_Wardraft_Combat_CombatNetwork_Raise<int,_int,_bool>__ + 0x38) == 0) {
							func_0x025e3510(Method_Wardraft_Combat_CombatNetwork_Raise<int,_int,_bool>__,pSVar7, iVar1,iVar3);
						}
						if (pSVar7 != null) {
							lVar4 = (*(pSVar7.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar7,(pSVar7.klass.vtable)._9_GetInvocationList.method);
							if (0 < (int)*(ulong *)(lVar4 + 0x18)) {
								uVar12 = 0;
								uVar9 = *(ulong *)(lVar4 + 0x18) & 0xffffffff;
								do {
									lVar10 = *(long *)(lVar4 + 0x20 + uVar12 * 8);
									lVar11 = **(long **)(pMVar6 + 0x38);
									if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
										lVar11 = func_0x025e34b4(lVar11);
									}
									lVar5 = func_0x02600b70(lVar10,lVar11);
									if (lVar5 == 0) {
										ThrowInvalidCastException(lVar10,lVar11);
									}
									lVar11 = **(long **)(pMVar6 + 0x38);
									if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
										lVar11 = func_0x025e34b4(lVar11);
									}
									lVar5 = func_0x02600b70(lVar10,lVar11);
									if (lVar5 == 0) {
										ThrowInvalidCastException(lVar10,lVar11);
									}
									(**(code **)(lVar5 + 0x18)) (*(undefined8 *)(lVar5 + 0x40),iVar1,iVar3,pMVar8, *(undefined8 *)(lVar5 + 0x28));
									uVar9 = (ulong)*(uint *)(lVar4 + 0x18);
									uVar12 = uVar12 + 1;
								} while ((long)uVar12 < (long)(int)*(uint *)(lVar4 + 0x18));
							}
						}
						return;
					}
				}
			}
		}
		LAB_02bcdad4:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public void add_SiphonTriggered(Action<int, int> value)
	{
		System_Action_int__int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__int__o *pSVar5;
		System_Action_int__int__o *a;

		a = this.SiphonTriggered;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int,_int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.SiphonTriggered,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_SiphonTriggered(Action<int, int> value)
	{
		System_Action_int__int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__int__o *pSVar5;
		System_Action_int__int__o *source;

		source = this.SiphonTriggered;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int,_int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.SiphonTriggered,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public void RestoreLocalHealth(int hp)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		System_Byte_array *payload;
		Il2CppObject *arg0;
		System_String_o *message;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		int iStack_24;

		method_00 = (ulong)(uint)hp;
		if (this._LocalDead_k__BackingField != false) {
			return;
		}
		iVar2 = this.maxHealth;
		if (hp <= this.maxHealth) {
			iVar2 = hp;
		}
		if (hp < 1) {
			iVar2 = 1;
		}
		if (iVar2 == this._LocalHealth_k__BackingField) {
			return;
		}
		this._LocalHealth_k__BackingField = iVar2;
		iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
		__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,iVar2,method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 == null) goto LAB_02bcddf8;
			if (__this_00._IsLocal_k__BackingField != false) {
				Wardraft_Combat_PlayerCombatState.SetHealth(__this_00,this._LocalHealth_k__BackingField);
			}
		}
		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.writer);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)this._LocalHealth_k__BackingField);
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Bool(this.writer,false);
					if (this.writer != null) {
						payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
						Wardraft_Combat_CombatNetwork.Send(this,0xb3,payload,0,in_x4);
						iStack_24 = this._LocalHealth_k__BackingField;
						arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
						message = System_String.Format("[Combat] Health restored to {0} (DRAFT ZONE rejoin).",arg0);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(message);
						return;
					}
				}
			}
		}
		LAB_02bcddf8:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_Siphons()
	{
		return this._Siphons_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Siphons(int value)
	{
		this._Siphons_k__BackingField = value;
		return;
	}

	public void DebugSetLastDamage(float secondsAgo)
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_time();
		this._LastDamageTime_k__BackingField = fVar1 - secondsAgo;
		return;
	}

	public void OnMessage(CombatMessage kind, int sender, byte[] payload)
	{
		bool bVar1;
		byte bVar2;
		bool bVar3;
		ushort uVar4;
		int iVar5;
		Wardraft_Combat_PlayerCombatState_o *pWVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar7;
		System_Byte_array *method_01;
		UnityEngine_Vector3_StaticFields *pUVar8;
		System_Collections_Generic_Dictionary_int__ValueTuple_int__bool__int__float__ulong__float___o *__this_00;
		Wardraft_Combat_GrenadeLedger_o *__this_01;
		float respawnDelay;
		double now;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		System_ValueTuple_int__bool__int__float__ulong__float__o SStack_d0;
		bool abStack_a4 [4];
		Wardraft_Network_Items_NetReader_o WStack_a0;
		System_ValueTuple_int__bool__int__float__ulong__float__o SStack_90;

		pMVar7 = (ulong)kind;
		method_01 = payload;
		WStack_a0.data = 0x0;
		WStack_a0.position = 0;
		WStack_a0.failed = false;
		WStack_a0._13_3_ = 0;
		abStack_a4[0] = false;
		bVar1 = Wardraft_Combat_CombatNetwork.get_Online(this,pMVar7);
		if ((bVar1) && (iVar5 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00), iVar5 != sender)) {
			pMVar7 = 0x0;
			Wardraft_Network_Items_NetReader.ctor(&WStack_a0,payload);
			switch(kind) {
			case 0xa1:
				Wardraft_Combat_CombatNetwork.ReadHit(this,&WStack_a0,sender,method_01);
				break;
			case 0xa2:
				Wardraft_Combat_CombatNetwork.ReadDamaged(this,&WStack_a0,sender,method_01);
				break;
			case 0xa3:
				bVar2 = Wardraft_Network_Items_NetReader.Byte(&WStack_a0);
				uVar4 = Wardraft_Network_Items_NetReader.UShort(&WStack_a0);
				bVar1 = Wardraft_Network_Items_NetReader.Bool(&WStack_a0);
				if (bVar1) {
					UVar12 = Wardraft_Network_Items_NetReader.Vector3(&WStack_a0);
					fVar9 = UVar12.x + (this._WorldOrigin_k__BackingField).x;
					fVar10 = UVar12.y + (this._WorldOrigin_k__BackingField).y;
					fVar11 = UVar12.z + (this._WorldOrigin_k__BackingField).z;
				}
				else {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar9 = (pUVar8.zeroVector).x;
					fVar10 = (pUVar8.zeroVector).y;
					fVar11 = (pUVar8.zeroVector).z;
				}
				bVar3 = Wardraft_Network_Items_NetReader.get_HasMore(&WStack_a0);
				if (bVar3) {
					iVar5 = Wardraft_Network_Items_NetReader.Int(&WStack_a0);
					pMVar7 = extraout_x1_01;
				}
				else {
					iVar5 = 0;
					pMVar7 = extraout_x1_00;
				}
				if (WStack_a0.failed == false) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar7 = extraout_x1_02;
					}
					if ((Wardraft_Combat_CombatNetwork.LegacyNoHeartbeat != false) || (bVar3 = Wardraft_Combat_CombatNetwork.StaleLife(this,sender,iVar5,abStack_a4,method), pMVar7 = extraout_x1_03, !bVar3)) {
						__this_01 = this.Grenades;
						now = Wardraft_Combat_CombatNetwork.LedgerNow(this,pMVar7);
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						respawnDelay = Wardraft_Combat_LocalPlayerLife.get_RespawnDelay();
						if (__this_01 == null) {
		code_r0x02bce3a0:
							ThrowNullReferenceException();
						}
						pMVar7 = 0x0;
						Wardraft_Combat_GrenadeLedger.Respawned(__this_01,sender,now,respawnDelay);
						pWVar6 = Wardraft_Combat_CombatNetwork.FindPlayer(this,sender,pMVar7);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
						if (bVar3) {
							if (pWVar6 == null) goto code_r0x02bce3a0;
							Wardraft_Combat_PlayerCombatState.SetHealth(pWVar6,(uint)bVar2);
							UVar12.y = fVar10;
							UVar12.x = fVar9;
							UVar12.z = fVar11;
							Wardraft_Combat_PlayerCombatState.Respawn(pWVar6,(float)uVar4 / 1000.0,bVar1,UVar12);
						}
						else {
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (Wardraft_Combat_CombatNetwork.LegacyNoHeartbeat == false) {
								__this_00 = this.earlyStates;
								fVar9 = UnityEngine_Time.get_time();
								SStack_d0.Item3 = 0;
								SStack_d0.Item4 = 0.0;
								SStack_d0.Item1 = 0;
								SStack_d0.Item2 = false;
								SStack_d0._5_3_ = 0;
								SStack_d0.Item6 = 0.0;
								SStack_d0._28_4_ = 0;
								SStack_d0.Item5 = 0;
								System_ValueTuple<int,_bool,_int,_float,_ulong,_float>.ctor(&SStack_d0,(uint)bVar2,false,0,(float)uVar4 / 1000.0,0,fVar9,  Method_System_ValueTuple<int,_bool,_int,_float,_ulong,_float>__ctor__);
								if (__this_00 == null) goto code_r0x02bce3a0;
								SStack_90.Item3 = SStack_d0.Item3;
								SStack_90.Item4 = SStack_d0.Item4;
								SStack_90.Item1 = SStack_d0.Item1;
								SStack_90.Item2 = SStack_d0.Item2;
								SStack_90._5_3_ = SStack_d0._5_3_;
								SStack_90.Item6 = SStack_d0.Item6;
								SStack_90._28_4_ = SStack_d0._28_4_;
								SStack_90.Item5 = SStack_d0.Item5;
								System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.set_Item(__this_00,sender,&SStack_90,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_set_Item__);
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar5 = Wardraft_Combat_CombatNetwork. _EarlyRespawnsKept_k__BackingField;
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_CombatNetwork. _EarlyRespawnsKept_k__BackingField = iVar5 + 1;
							}
						}
					}
				}
				break;
			case 0xa4:
				pWVar6 = Wardraft_Combat_CombatNetwork.FindPlayer(this,sender,pMVar7);
				if (pWVar6 != null) {
					Wardraft_Combat_PlayerCombatState.EndProtection(pWVar6);
				}
				break;
			case 0xa5:
				Wardraft_Combat_CombatNetwork.SendState(this,sender,pMVar7);
				Wardraft_Combat_CombatNetwork.SendCorpseToNewcomer(this,sender,pMVar7);
				break;
			case 0xa6:
				Wardraft_Combat_CombatNetwork.ReadState(this,&WStack_a0,sender,method_01);
				break;
			case 0xa7:
				Wardraft_Combat_CombatNetwork.ReadExplosion(this,&WStack_a0,sender,method_01);
				break;
			case 0xa8:
				Wardraft_Combat_CombatNetwork.ReadGrenadeArmed(this,&WStack_a0,(int)pMVar7,method_01);
				break;
			case 0xa9:
				Wardraft_Combat_CombatNetwork.ReadGrenadeFuse(this,&WStack_a0,sender,method_01);
				break;
			case 0xaa:
				Wardraft_Combat_CombatNetwork.ReadKillPredicted(this,&WStack_a0,sender,method_01);
				break;
			case 0xab:
			case 0xac:
			case 0xad:
			case 0xae:
			case 0xaf:
			case 0xb0:
			case 0xb1:
			case 0xb2:
				break;
			case 0xb3:
				bVar2 = Wardraft_Network_Items_NetReader.Byte(&WStack_a0);
				Wardraft_Network_Items_NetReader.Bool(&WStack_a0);
				pWVar6 = Wardraft_Combat_CombatNetwork.FindPlayer(this,sender,pMVar7);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
				if ((bVar1) && (WStack_a0.failed == false)) {
					if (pWVar6 == null) goto code_r0x02bce3a0;
					if (pWVar6._IsDead_k__BackingField == false) {
						Wardraft_Combat_PlayerCombatState.SetHealth(pWVar6,(uint)bVar2);
					}
				}
				break;
			default:
				if (kind == 0xd4) {
					Wardraft_Combat_CombatNetwork.ReadCorpseHit(this,&WStack_a0,(int)pMVar7,method_01);
				}
				else if (kind == 0xd6) {
					Wardraft_Combat_CombatNetwork.OnCorpsePose(this,sender,payload,method_01);
				}
			}
		}
		return;
	}

	private void ReadHit(ref NetReader r, int sender)
	{
		System_String_o **ppSVar1;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		byte zone;
		byte bVar2;
		byte bVar3;
		bool bVar4;
		bool bVar5;
		ushort seq;
		int attacker;
		int iVar6;
		int gunId;
		int iVar7;
		uint damage;
		System_String_o *pSVar8;
		Wardraft_Combat_Gore_GoreHit_o gore;
		Il2CppObject *pIVar9;
		Il2CppObject *arg2;
		System_Object_array *pSVar10;
		long lVar11;
		Wardraft_Combat_CombatNetwork_c *method_00;
		Wardraft_Weapons_GunData_o *data;
		Wardraft_Weapons_GunData_o *pWVar12;
		Wardraft_Weapons_GunData_o *__this_00;
		System_String_o *pSVar13;
		Wardraft_Combat_PlayerCombatState_o *pWVar14;
		Wardraft_Weapons_KnifeSettings_o *pWVar15;
		undefined8 uVar16;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar17;
		MethodInfo *in_x4;
		undefined1 auVar18 [8];
		MethodInfo *in_x5;
		MethodInfo *in_x6;
		System_Func_int__GunData__o *pSVar19;
		System_String_o *pSVar20;
		UnityEngine_Transform_o *pUVar21;
		Wardraft_Combat_PlayerHitboxes_o *pWVar22;
		System_Action_Vector3__o *pSVar23;
		float x;
		float fVar24;
		float fVar25;
		float y;
		float fVar26;
		undefined8 in_d1;
		undefined4 uVar27;
		float z;
		float fVar28;
		undefined4 uVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o origin_02;
		System_Nullable_Vector3__o hitPoint;
		MethodInfo *in_stack_fffffffffffffef8;
		undefined1 auStack_c8 [8];
		MethodInfo *pMStack_c0;
		undefined1 auStack_b4 [4];
		undefined1 auStack_b0 [4];
		byte abStack_ac [4];
		ushort auStack_a8 [2];
		int iStack_a4;
		uint bone;

		uVar27 = (undefined4)((ulong)in_d1 >> 0x20);
		attacker = Wardraft_Network_Items_NetReader.Int(r);
		iVar6 = Wardraft_Network_Items_NetReader.Int(r);
		gunId = Wardraft_Network_Items_NetReader.ItemId(r);
		pSVar8 = Wardraft_Network_Items_NetReader.ShortString(r);
		seq = Wardraft_Network_Items_NetReader.UShort(r);
		zone = Wardraft_Network_Items_NetReader.Byte(r);
		bVar2 = Wardraft_Network_Items_NetReader.Byte(r);
		bVar3 = Wardraft_Network_Items_NetReader.Byte(r);
		bone = (uint)bVar3;
		localPos = Wardraft_Network_Items_NetReader.SmallVector(r);
		z = localPos.z;
		y = localPos.y;
		x = localPos.x;
		localNormal = Wardraft_Network_Items_NetReader.Direction(r);
		UVar33 = Wardraft_Network_Items_NetReader.Vector3(r);
		fVar31 = (this._WorldOrigin_k__BackingField).x;
		fVar32 = (this._WorldOrigin_k__BackingField).y;
		fVar30 = (this._WorldOrigin_k__BackingField).z;
		bVar3 = Wardraft_Network_Items_NetReader.Byte(r);
		bVar4 = Wardraft_Network_Items_NetReader.Bool(r);
		bVar5 = Wardraft_Network_Items_NetReader.get_HasMore(r);
		gore.kind = 0;
		gore.energy = 0;
		gore.px = 0;
		gore.py = 0;
		gore.pz = 0;
		gore.dx = 0;
		gore.dy = 0;
		gore.dz = 0;
		pMVar17 = extraout_x1;
		if (bVar5) {
			gore = Wardraft_Combat_Gore_GoreHit.Read(r);
			pMVar17 = extraout_x1_00;
		}
		if (r.failed != false) {
			return;
		}
		fVar31 = UVar33.x + fVar31;
		fVar32 = UVar33.y + fVar32;
		fVar30 = UVar33.z + fVar30;
		iVar7 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar17);
		if (attacker < 1) {
			attacker = sender;
		}
		if (iVar6 != iVar7) {
			UVar33.y = fVar32;
			UVar33.x = fVar31;
			UVar33.z = fVar30;
			Wardraft_Combat_CombatNetwork.TryLeaverHit(this,attacker,iVar6,pSVar8,gunId,seq,zone,bone,localPos,localNormal,UVar33,bVar3, bVar4,gore,in_stack_fffffffffffffef8);
			return;
		}
		if ((0 < sender) && (attacker != sender)) {
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = Wardraft_Combat_KillChainLog.get_Enabled();
			if (bVar5) {
				pSVar20 = this.Name;
				auStack_c8._0_4_ = attacker;
				pIVar9 = func_0x02600b74(int_TypeInfo,auStack_c8);
				iStack_a4 = sender;
				arg2 = func_0x02600b74(int_TypeInfo,&iStack_a4);
				in_x4 = 0x0;
				pSVar20 = System_String.Format("net={0} msgAttacker={1} sender={2}",pSVar20,pIVar9,arg2);
				if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
				}
				Wardraft_Combat_KillChainLog.Log("hit-sender-mismatch",pSVar20);
			}
		}
		if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = Wardraft_Combat_KillChainLog.get_Enabled();
		if (bVar5) {
			pSVar10 = func_0x02600adc(object___TypeInfo,7);
			if (pSVar10 == null) goto LAB_02bcf320;
			pSVar20 = this.Name;
			if ((pSVar20 != null) && (lVar11 = func_0x02600b70(pSVar20,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02bcf314;
			if ((int)pSVar10.Length == 0) goto LAB_02bcf310;
			pSVar10[0] = pSVar20;
			func_0x026009b8(pSVar10.m_Items,pSVar20);
			auStack_c8._0_4_ = attacker;
			pIVar9 = func_0x02600b74(int_TypeInfo,auStack_c8);
			if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02bcf314;
			if ((uint)pSVar10.Length < 2) goto LAB_02bcf310;
			pSVar10[1] = pIVar9;
			func_0x026009b8(pSVar10.m_Items + 1,pIVar9);
			auStack_a8[0] = seq;
			pIVar9 = func_0x02600b74(ushort_TypeInfo,auStack_a8);
			if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02bcf314;
			if ((uint)pSVar10.Length < 3) goto LAB_02bcf310;
			pSVar10[2] = pIVar9;
			func_0x026009b8(pSVar10.m_Items + 2,pIVar9);
			abStack_ac[0] = bVar3;
			pIVar9 = func_0x02600b74(Wardraft_Combat_DamageCause_TypeInfo,abStack_ac);
			if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02bcf314;
			if ((uint)pSVar10.Length < 4) goto LAB_02bcf310;
			pSVar10[3] = pIVar9;
			func_0x026009b8(pSVar10.m_Items + 3,pIVar9);
			iStack_a4 = this._LocalHealth_k__BackingField;
			pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_a4);
			if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02bcf314;
			if ((uint)pSVar10.Length < 5) goto LAB_02bcf310;
			pSVar10[4] = pIVar9;
			func_0x026009b8(pSVar10.m_Items + 4,pIVar9);
			auStack_b0[0] = this._LocalDead_k__BackingField;
			pIVar9 = func_0x02600b74(bool_TypeInfo,auStack_b0);
			if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02bcf314;
			if ((uint)pSVar10.Length < 6) goto LAB_02bcf310;
			pSVar10[5] = pIVar9;
			func_0x026009b8(pSVar10.m_Items + 5,pIVar9);
			fVar24 = UnityEngine_Time.get_time();
			auStack_b4[0] = fVar24 < this._LocalProtectedUntil_k__BackingField;
			pIVar9 = func_0x02600b74(bool_TypeInfo,auStack_b4);
			if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02bcf314;
			if ((uint)pSVar10.Length < 7) goto LAB_02bcf310;
			pSVar10[6] = pIVar9;
			func_0x026009b8(pSVar10.m_Items + 6,pIVar9);
			pSVar20 = System_String.Format("net={0} attacker={1} seq={2} cause={3} hpBefore={4} dead={5} protected={6}",pSVar10);
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
			}
			Wardraft_Combat_KillChainLog.Log("hit-recv",pSVar20);
		}
		if (bVar3 == 1) {
			method_00 = Wardraft_Combat_CombatNetwork_TypeInfo;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar5 = Wardraft_Combat_CombatNetwork.get_MeleeAllowed(method_00);
			if (bVar5) {
				pMVar17 = (ulong)bVar4;
				pSVar13 = (ulong)bone;
				origin_01.y = fVar32;
				origin_01.x = fVar31;
				origin_01.z = fVar30;
				pSVar20 = Wardraft_Combat_CombatNetwork.ImplausibleMelee(this,attacker,origin_01,bone,localPos,bVar4,in_x4);
				if (pSVar20 == null) {
					if ((this._LocalDead_k__BackingField == false) && (fVar24 = UnityEngine_Time.get_time(), this._LocalProtectedUntil_k__BackingField <= fVar24)) {
						iVar6 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_01);
						pWVar14 = Wardraft_Combat_CombatNetwork.FindPlayer(this,iVar6,pSVar13);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar5 = UnityEngine_Object.op_Inequality(pWVar14,null);
						pUVar21 = 0x0;
						if (bVar5) {
							if (pWVar14 == null) goto LAB_02bcf320;
							pWVar22 = pWVar14.hitboxes;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Inequality(pWVar22,null);
							pUVar21 = 0x0;
							if (bVar5) {
								if (pWVar14.hitboxes == null) goto LAB_02bcf320;
								pUVar21 = Wardraft_Combat_PlayerHitboxes.Bone(pWVar14.hitboxes,bone);
							}
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Inequality(pUVar21,null);
						if (bVar5) {
							if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar23 = Wardraft_Combat_PlayerCombatState.KnifeHitSound;
							if (pSVar23 != null) {
								uVar29 = 0;
								UVar33 = UnityEngine_Transform.TransformPoint(pUVar21,x,y,z);
								(*(code *)pSVar23.invoke_impl) (UVar33.x,CONCAT44(uVar27,UVar33.y),CONCAT44(uVar29,UVar33.z), pSVar23.method_code,pSVar23.method);
							}
						}
					}
					pWVar15 = Wardraft_Weapons_KnifeSettings.Get();
					if (pWVar15 == null) goto LAB_02bcf320;
					iVar6 = pWVar15.damage;
					bVar5 = System_String.op_Equality(pSVar8,"slash");
					ppSVar1 = &"slash";
					if (!bVar5) {
						ppSVar1 = &"";
					}
					in_x5 = 0x1;
					origin.y = fVar32;
					origin.x = fVar31;
					origin.z = fVar30;
					iVar6 = Wardraft_Combat_CombatNetwork.ApplyLocalDamage(this,iVar6,attacker,zone,bone,localPos,localNormal,origin,1,false, *ppSVar1,bVar4,seq,gore,in_stack_fffffffffffffef8);
					if (iVar6 != 0) {
						return;
					}
				}
				else {
					this._LastRejectReason_k__BackingField = pSVar20;
					this._HitsRejected_k__BackingField = this._HitsRejected_k__BackingField + 1;
					func_0x026009b8(&this._LastRejectReason_k__BackingField);
					Wardraft_Combat_CombatNetwork.NoteImplausible(this,attacker,pSVar13,pMVar17);
				}
			}
			else {
				this._HitsIgnored_k__BackingField = this._HitsIgnored_k__BackingField + 1;
			}
			bVar2 = 1;
			goto LAB_02bcef94;
		}
		if (bVar3 == 7) {
			this._HitsIgnored_k__BackingField = this._HitsIgnored_k__BackingField + 1;
			return;
		}
		data = Wardraft_Combat_GunDataIndex.Find(pSVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_02 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(data,null);
		pMVar17 = extraout_x1_01;
		if ((bVar4) && (pSVar19 = this.GunLookup, pSVar19 != null)) {
			pWVar12 =  (*(code *)pSVar19.invoke_impl)(pSVar19.method_code,gunId,pSVar19.method);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			method_02 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(pWVar12,null);
			pMVar17 = extraout_x1_02;
			if (bVar4) {
				bVar4 = System_String.IsNullOrEmpty(pSVar8);
				pMVar17 = extraout_x1_03;
				if (!bVar4) {
					if (pWVar12 == null) goto LAB_02bcf320;
					pSVar20 = UnityEngine_Object.get_name(pWVar12);
					method_02 = 0x0;
					bVar4 = System_String.op_Equality(pSVar20,pSVar8);
					pMVar17 = extraout_x1_04;
					if (!bVar4) {
						__this_00 = Wardraft_Weapons_GunData.get_Root(pWVar12);
						if (__this_00 == null) goto LAB_02bcf320;
						pSVar20 = UnityEngine_Object.get_name(__this_00);
						pSVar13 = Wardraft_Weapons_GunData.BaseName(pSVar8);
						method_02 = 0x0;
						bVar4 = System_String.op_Equality(pSVar20,pSVar13);
						pMVar17 = extraout_x1_05;
						if (!bVar4) goto LAB_02bceb90;
					}
				}
				data = pWVar12;
			}
		}
		LAB_02bceb90:
		iVar6 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar17);
		pWVar14 = Wardraft_Combat_CombatNetwork.FindPlayer(this,iVar6,method_02);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pWVar14,null);
		pUVar21 = 0x0;
		if (bVar4) {
			if (pWVar14 == null) goto LAB_02bcf320;
			pWVar22 = pWVar14.hitboxes;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar22,null);
			pUVar21 = 0x0;
			if (bVar4) {
				if (pWVar14.hitboxes == null) goto LAB_02bcf320;
				pUVar21 = Wardraft_Combat_PlayerHitboxes.Bone(pWVar14.hitboxes,bone);
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar21,null);
		fVar24 = 0.0;
		if ((bVar4) && (fVar25 = fVar31 - (this._WorldOrigin_k__BackingField).x, fVar26 = fVar32 - (this._WorldOrigin_k__BackingField).y, fVar28 = fVar30 - (this._WorldOrigin_k__BackingField).z, fVar24 = 0.0, 9.9999994e-11 <= fVar28 * fVar28 + fVar25 * fVar25 + fVar26 * fVar26)) {
			if (pUVar21 == null) goto LAB_02bcf320;
			UVar33 = UnityEngine_Transform.TransformPoint(pUVar21,x,y,z);
			fVar26 = fVar31 - UVar33.x;
			fVar25 = fVar32 - UVar33.y;
			fVar24 = fVar30 - UVar33.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar24 = SQRT(fVar24 * fVar24 + fVar26 * fVar26 + fVar25 * fVar25);
		}
		this._BulletHitsReceived_k__BackingField = this._BulletHitsReceived_k__BackingField + 1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar21,null);
		auVar18[0] = false;
		auVar18._1_3_ = 0;
		auVar18._4_4_ = 0.0;
		in_x5 = 0x0;
		if (bVar4) {
			if (pUVar21 == null) goto LAB_02bcf320;
			UVar33 = UnityEngine_Transform.TransformPoint(pUVar21,x,y,z);
			auStack_c8[0] = false;
			auStack_c8._1_3_ = 0;
			auStack_c8._4_4_ = 0.0;
			pMStack_c0 = 0x0;
			System_Nullable<Vector3>.ctor(auStack_c8,UVar33, Method_System_Nullable<Vector3>__ctor__);
			auVar18 = auStack_c8;
			in_x5 = pMStack_c0;
		}
		pMVar17 = (ulong)seq;
		origin_02.y = fVar32;
		origin_02.x = fVar31;
		origin_02.z = fVar30;
		hitPoint.value._4_8_ = in_x5;
		hitPoint.hasValue = auVar18[0];
		hitPoint._1_3_ = auVar18._1_3_;
		hitPoint.value.x = auVar18._4_4_;
		pWVar12 = data;
		pSVar20 = Wardraft_Combat_CombatNetwork.ImplausibleHit(this,attacker,data,seq,origin_02,hitPoint,in_x6);
		if (pSVar20 == null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = 0x0;
			bVar4 = UnityEngine_Object.op_Equality(data,null);
			if (bVar4) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
				}
				if ((Wardraft_Combat_CombatNetwork.HitSanityChecks != false) && (pSVar20 = "unknown weapon", "unknown weapon" != null)) goto LAB_02bcedb4;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
			}
			if ((Wardraft_Combat_CombatNetwork.TestRejectHits != false) && (pSVar20 = "test: every hit rejected", "test: every hit rejected" != null)) goto LAB_02bcedb4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(data,null);
			if (bVar4) {
				damage = Wardraft_Combat_WeaponDamage.Compute(data,zone,bone,fVar24);
			}
			else {
				damage = (uint)bVar2;
				if (this.maxHealth <= (int)(uint)bVar2) {
					damage = this.maxHealth;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(data,null);
			if (bVar4) {
				if (data == null) goto LAB_02bcf320;
				pSVar8 = UnityEngine_Object.get_name(data);
			}
			pSVar8 = Wardraft_Weapons_GunData.BaseName(pSVar8);
			if (zone != 1) {
				gore.kind = 0;
				gore.energy = 0;
				gore.px = 0;
				gore.py = 0;
				gore.pz = 0;
				gore.dx = 0;
				gore.dy = 0;
				gore.dz = 0;
			}
			in_x5 = 0x0;
			origin_00.y = fVar32;
			origin_00.x = fVar31;
			origin_00.z = fVar30;
			iVar6 = Wardraft_Combat_CombatNetwork.ApplyLocalDamage(this,damage,attacker,zone,bone,localPos,localNormal,origin_00,0,false, pSVar8,false,seq,gore,in_stack_fffffffffffffef8);
			if (iVar6 != 0) {
				return;
			}
		}
		else {
		LAB_02bcedb4:
			this._LastRejectReason_k__BackingField = pSVar20;
			this._HitsRejected_k__BackingField = this._HitsRejected_k__BackingField + 1;
			func_0x026009b8(&this._LastRejectReason_k__BackingField,pSVar20);
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_Combat_KillChainLog.get_Enabled();
			if (bVar4) {
				pSVar10 = func_0x02600adc(object___TypeInfo,4);
				if (pSVar10 == null) {
		LAB_02bcf320:
					ThrowNullReferenceException();
				}
				pSVar8 = this.Name;
				if ((pSVar8 != null) && (lVar11 = func_0x02600b70(pSVar8,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0))
				{
		LAB_02bcf314:
					uVar16 = func_0x02600cac();
					FUN_02600b5c(uVar16,0);
				}
				if ((int)pSVar10.Length == 0) {
		LAB_02bcf310:
					ThrowIndexOutOfRangeException();
				}
				pSVar10[0] = pSVar8;
				func_0x026009b8(pSVar10.m_Items,pSVar8);
				auStack_c8._0_4_ = attacker;
				pIVar9 = func_0x02600b74(int_TypeInfo,auStack_c8);
				if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02bcf314;
				if ((uint)pSVar10.Length < 2) goto LAB_02bcf310;
				pSVar10[1] = pIVar9;
				func_0x026009b8(pSVar10.m_Items + 1,pIVar9);
				iStack_a4 = CONCAT22(iStack_a4._2_2_,seq);
				pIVar9 = func_0x02600b74(ushort_TypeInfo,&iStack_a4);
				if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02bcf314;
				if ((uint)pSVar10.Length < 3) goto LAB_02bcf310;
				pSVar10[2] = pIVar9;
				func_0x026009b8(pSVar10.m_Items + 2,pIVar9);
				lVar11 = func_0x02600b70(pSVar20,(((pSVar10.obj).klass)._1).element_class);
				if (lVar11 == 0) goto LAB_02bcf314;
				if ((uint)pSVar10.Length < 4) goto LAB_02bcf310;
				pSVar10[3] = pSVar20;
				func_0x026009b8(pSVar10.m_Items + 3,pSVar20);
				pSVar8 = System_String.Format("net={0} attacker={1} seq={2} why={3}",pSVar10);
				if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
				}
				pWVar12 = 0x0;
				Wardraft_Combat_KillChainLog.Log("hit-rejected",pSVar8);
			}
			Wardraft_Combat_CombatNetwork.NoteImplausible(this,attacker,pWVar12,pMVar17);
		}
		bVar2 = 0;
		LAB_02bcef94:
		Wardraft_Combat_CombatNetwork.AnswerRefused(this,attacker,seq,zone,bVar2,in_x5);
		return;
	}

	internal void AnswerRefused(int attacker, ushort seq, HitZone zone, DamageCause cause)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		VirtualInvokeData *pVVar4;
		System_Byte_array *payload;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Combat_ICombatTransport_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Network_Items_NetWriter_o *pWVar8;
		Wardraft_Combat_ICombatTransport_o *pWVar9;

		method_02 = (ulong)cause;
		method_00 = (ulong)(uint)attacker;
		bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method_00);
		if ((((0 < attacker) && (bVar2)) && (iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_01), iVar3 != attacker)) && (pWVar9 = this._Transport_k__BackingField, pWVar9 != null)) {
			pWVar5 = pWVar9.klass;
			uVar1._0_1_ = (pWVar5._2).rank;
			uVar1._1_1_ = (pWVar5._2).minimumAlignment;
			uVar6 = (ulong)uVar1;
			if (uVar6 != 0) {
				piVar7 = &((pWVar5._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
						pVVar4 = pWVar5.vtable + (*piVar7 + 2);
						goto LAB_02bd1464;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Combat_ICombatTransport_TypeInfo,2);
		LAB_02bd1464:
			uVar6 = (*pVVar4.methodPtr)(pWVar9,attacker,pVVar4.method);
			if ((uVar6 & 1) != 0) {
				if (this.writer != null) {
					Wardraft_Network_Items_NetWriter.Clear(this.writer);
					iVar3 = this._LocalHealth_k__BackingField;
					if (0xfe < iVar3) {
						iVar3 = 0xff;
					}
					if (this.writer != null) {
						Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)iVar3 & ((byte)(iVar3 >> 0x1f) ^ 0xff));
						if (this.writer != null) {
							Wardraft_Network_Items_NetWriter.Int(this.writer,attacker);
							if (this.writer != null) {
								Wardraft_Network_Items_NetWriter.UShort(this.writer,seq);
								if (this.writer != null) {
									Wardraft_Network_Items_NetWriter.Byte(this.writer,zone);
									if (this.writer != null) {
										Wardraft_Network_Items_NetWriter.Byte(this.writer,0);
										if (this.writer != null) {
											Wardraft_Network_Items_NetWriter.Byte(this.writer,0xff);
											pWVar8 = this.writer;
											if (pWVar8 != null) {
												Wardraft_Network_Items_NetWriter.SmallVector(pWVar8,UnityEngine_Vector3.zeroVector);
												pWVar8 = this.writer;
												if (pWVar8 != null) {
													Wardraft_Network_Items_NetWriter.Direction(pWVar8,UnityEngine_Vector3.upVector);
													if (this.writer != null) {
														Wardraft_Network_Items_NetWriter.Bool(this.writer,false);
														if (this.writer != null) {
															Wardraft_Network_Items_NetWriter.Bool(this.writer,false);
															if (this.writer != null) {
																Wardraft_Network_Items_NetWriter.Byte(this.writer,cause);
																if (this.writer != null) {
																	Wardraft_Network_Items_NetWriter.Bool(this.writer,false);
																	if (this.writer != null) {
																		Wardraft_Network_Items_NetWriter.ShortString(this.writer,"");
																		if (this.writer != null) {
																			Wardraft_Network_Items_NetWriter.Bool(this.writer,false);
																			if (this.writer != null)
																			{
																				payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
																				Wardraft_Combat_CombatNetwork.Send(this,0xa2,payload,attacker,method_02);
																				this._RefusalsSent_k__BackingField = this._RefusalsSent_k__BackingField + 1;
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
								}
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	[CompilerGenerated]
	public int get_HitsRejected()
	{
		return this._HitsRejected_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HitsRejected(int value)
	{
		this._HitsRejected_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public string get_LastRejectReason()
	{
		return this._LastRejectReason_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastRejectReason(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this._LastRejectReason_k__BackingField = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this._LastRejectReason_k__BackingField >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this._LastRejectReason_k__BackingField >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private float get_MaxOriginFromShooter()
	{
		MethodInfo *extraout_x1;
		float fVar1;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		fVar1 = 8.0;
		if (Wardraft_Combat_CombatNetwork.LegacySanity != false) {
			fVar1 = 6.0;
		}
		return fVar1;
	}

	[CompilerGenerated]
	public int get_BulletHitsReceived()
	{
		return this._BulletHitsReceived_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BulletHitsReceived(int value)
	{
		this._BulletHitsReceived_k__BackingField = value;
		return;
	}

	private float get_RateBurst()
	{
		MethodInfo *extraout_x1;
		float fVar1;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		fVar1 = 8.0;
		if (Wardraft_Combat_CombatNetwork.LegacySanity != false) {
			fVar1 = 4.0;
		}
		return fVar1;
	}

	private float get_RateSlack()
	{
		MethodInfo *extraout_x1;
		float fVar1;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		fVar1 = 2.0;
		if (Wardraft_Combat_CombatNetwork.LegacySanity != false) {
			fVar1 = 1.5;
		}
		return fVar1;
	}

	private string ImplausibleHit(int attacker, GunData data, ushort seq, Vector3 origin, Nullable<Vector3> hitPoint)
	{
		ushort uVar1;
		bool bVar2;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		VirtualInvokeData *pVVar3;
		UnityEngine_Transform_o *pUVar4;
		undefined8 extraout_x0;
		Il2CppObject *arg0;
		System_String_o *pSVar5;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		Wardraft_Combat_CombatNetwork_c *pWVar6;
		System_String_o *pSVar7;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 uVar8;
		undefined8 extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Weapons_GunData_o *method_02;
		MethodInfo *method_03;
		System_String_o **ppSVar9;
		Wardraft_Combat_ICombatTransport_c *pWVar10;
		System_Single_array *pSVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		ulong uVar13;
		int *piVar14;
		ulong uVar15;
		Wardraft_Combat_ICombatTransport_o *pWVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		undefined1 auVar25 [16];
		UnityEngine_Vector3_o point;
		Wardraft_Combat_CombatNetwork_RateBucket_o value;
		Wardraft_Combat_CombatNetwork_RateBucket_o value_00;
		UnityEngine_Vector3_o UStack_d0;
		Wardraft_Combat_CombatNetwork_RateBucket_o WStack_c0;
		System_Nullable_Vector3__o SStack_b0;
		float fStack_54;

		SStack_b0.value._4_8_ = hitPoint.value._4_8_;
		uVar15 = hitPoint._0_8_;
		fVar23 = origin.z;
		fVar21 = origin.y;
		fVar18 = origin.x;
		method_03 = (ulong)seq;
		method_02 = data;
		SStack_b0._0_8_ = uVar15;
		WStack_c0.lastSeq = 0;
		WStack_c0.tokens = 0.0;
		WStack_c0.time = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_CombatNetwork.HitSanityChecks == false) {
			return 0x0;
		}
		fVar17 = fVar18 - (this._WorldOrigin_k__BackingField).x;
		fVar20 = fVar21 - (this._WorldOrigin_k__BackingField).y;
		fVar22 = fVar23 - (this._WorldOrigin_k__BackingField).z;
		if (fVar22 * fVar22 + fVar17 * fVar17 + fVar20 * fVar20 < 9.9999994e-11) {
			ppSVar9 = &"no shot origin";
		LAB_02bd1e24:
			return *ppSVar9;
		}
		__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,attacker,method_02);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
		if ((bVar2) && (pWVar16 = this._Transport_k__BackingField, pWVar16 != null)) {
			pWVar10 = pWVar16.klass;
			uVar1._0_1_ = (pWVar10._2).rank;
			uVar1._1_1_ = (pWVar10._2).minimumAlignment;
			uVar13 = (ulong)uVar1;
			if (uVar13 != 0) {
				piVar14 = &((pWVar10._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
						pVVar3 = pWVar10.vtable + (*piVar14 + 2);
						goto LAB_02bd1ecc;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar16,Wardraft_Combat_ICombatTransport_TypeInfo,2);
		LAB_02bd1ecc:
			uVar13 = (*pVVar3.methodPtr)(pWVar16,attacker,pVVar3.method);
			if ((uVar13 & 1) == 0) {
				ppSVar9 = &"shooter not in this room";
				goto LAB_02bd1e24;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			if (__this_00 == null) goto LAB_02bd24a8;
			pUVar4 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if ((bVar2) && (__this_00._IsDead_k__BackingField == false)) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_CombatNetwork.LegacySanity == false) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar17 = Wardraft_Combat_CombatNetwork.ShotTravelSeconds(data,origin,hitPoint,method_03);
					pSVar11 = Wardraft_Combat_CombatNetwork.SeenAgo;
					if (pSVar11 == null) goto LAB_02bd24a8;
					if ((int)pSVar11.Length == 0) {
		LAB_02bd24ac:
						ThrowIndexOutOfRangeException();
					}
					fVar17 = Wardraft_Combat_PlayerCombatState.HeadDistanceWithin(__this_00,origin, fVar17 + *(float *)((long)pSVar11.m_Items + ((long)((pSVar11.Length << 0x20) + -0x100000000) >> 0x1e)));
					auVar25._8_8_ = extraout_x1_01;
					auVar25._0_8_ = extraout_x0;
				}
				else {
					pUVar4 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
					if (pUVar4 == null) goto LAB_02bd24a8;
					UVar24 = UnityEngine_Transform.get_position(pUVar4);
					uVar8 = extraout_x1;
					auVar25._8_8_ = uVar8;
					auVar25._0_8_ = System_Math_TypeInfo;
					fVar22 = fVar18 - UVar24.x;
					fVar20 = fVar23 - UVar24.z;
					fVar17 = fVar21 - UVar24.y;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						auVar25 = func_0x02600b6c();
					}
					fVar17 = SQRT(fVar20 * fVar20 + fVar22 * fVar22 + fVar17 * fVar17);
				}
				fVar20 = Wardraft_Combat_CombatNetwork.get_MaxOriginFromShooter(auVar25._0_8_,auVar25._8_8_);
				if (fVar20 < fVar17) {
					fStack_54 = fVar17;
					arg0 = func_0x02600b74(float_TypeInfo,&fStack_54);
					pSVar5 = System_String.Format("origin {0:F1} m from the shooter",arg0);
					return pSVar5;
				}
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(data,null);
		if (((uVar15 & 0xff) != 0) && (bVar2)) {
			if (data == null) goto LAB_02bd24a8;
			fVar17 = data.bulletSpeed * data.bulletLifetime * 1.2 + 5.0;
			UVar24 = System_Nullable<Vector3>.get_Value(&SStack_b0,Method_System_Nullable<Vector3>_get_Value__);
			fVar18 = UVar24.x - fVar18;
			fVar21 = UVar24.y - fVar21;
			fVar23 = UVar24.z - fVar23;
			if (fVar17 * fVar17 < fVar23 * fVar23 + fVar18 * fVar18 + fVar21 * fVar21) {
				ppSVar9 = &"out of range";
				goto LAB_02bd1e24;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(data,null);
		fVar18 = 20.0;
		if (bVar2) {
			if (data == null) goto LAB_02bd24a8;
			fVar18 = data.roundsPerMinute / 60.0;
			if (fVar18 <= 0.5) {
				fVar18 = 0.5;
			}
		}
		if (this.rate != null)
		{
			System_Collections_Generic_Dictionary<int,_CombatNetwork_RateBucket>.TryGetValue(this.rate,attacker,&WStack_c0,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_RateBucket>_TryGetValue__);
			fVar17 = UnityEngine_Time.get_time();
			fVar20 = Wardraft_Combat_CombatNetwork.get_RateBurst(__this_01,method_00);
			fVar21 = WStack_c0.time;
			fVar23 = fVar20;
			if (WStack_c0.time != 0.0) {
				fVar22 = WStack_c0.tokens;
				fVar19 = Wardraft_Combat_CombatNetwork.get_RateSlack(__this_02,method_01);
				fVar22 = fVar22 + fVar18 * (fVar17 - fVar21) * fVar19;
				if (fVar22 <= fVar20) {
					fVar23 = fVar22;
				}
			}
			WStack_c0.time = fVar17;
			WStack_c0.tokens = fVar23;
			if ((fVar20 <= fVar23) || (WStack_c0.lastSeq != (uint)seq)) {
				if (fVar23 < 1.0) {
					if (this.rate != null) {
						value.lastSeq = WStack_c0.lastSeq;
						value.tokens = fVar23;
						value.time = fVar17;
						System_Collections_Generic_Dictionary<int,_CombatNetwork_RateBucket>.set_Item(this.rate,attacker,value,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_RateBucket>_set_Item__);
						ppSVar9 = &"faster than the gun fires";
						goto LAB_02bd1e24;
					}
					goto LAB_02bd24a8;
				}
				WStack_c0.tokens = fVar23 + -1.0;
				WStack_c0.lastSeq = (uint)seq;
			}
			if (this.rate != null) {
				value_00.lastSeq = WStack_c0.lastSeq;
				value_00.tokens = WStack_c0.tokens;
				value_00.time = WStack_c0.time;
				System_Collections_Generic_Dictionary<int,_CombatNetwork_RateBucket>.set_Item(this.rate,attacker,value_00,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_RateBucket>_set_Item__);
				if (SStack_b0.hasValue == false) {
					return 0x0;
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_CombatNetwork.LegacySanity != false) {
					UVar24 = System_Nullable<Vector3>.get_Value(&SStack_b0, Method_System_Nullable<Vector3>_get_Value__);
					pWVar6 = Wardraft_Combat_CombatNetwork_TypeInfo;
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					pSVar5 = Wardraft_Combat_CombatNetwork.BlockedLine(origin,UVar24,pWVar6);
					return pSVar5;
				}
				uVar15 = 0;
				pSVar5 = 0x0;
				while( true ) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar11 = Wardraft_Combat_CombatNetwork.SeenAgo;
					if (pSVar11 == null) break;
					if ((long)(int)pSVar11.Length <= (long)uVar15) {
						return pSVar5;
					}
					pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
					UStack_d0.x = (pUVar12.zeroVector).x;
					UStack_d0.y = (pUVar12.zeroVector).y;
					UStack_d0.z = (pUVar12.zeroVector).z;
					if (uVar15 == 0) {
		LAB_02bd2404:
						UVar24 = System_Nullable<Vector3>.get_Value(&SStack_b0, Method_System_Nullable<Vector3>_get_Value__);
						fVar23 = UStack_d0.z;
						fVar18 = UStack_d0.x;
						fVar21 = UStack_d0.y;
						pWVar6 = Wardraft_Combat_CombatNetwork_TypeInfo;
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							pWVar6 = func_0x02600b6c();
						}
						point.x = UVar24.x + fVar18;
						point.y = UVar24.y + fVar21;
						point.z = UVar24.z + fVar23;
						pSVar7 = Wardraft_Combat_CombatNetwork.BlockedLine(origin,point,pWVar6);
						if (pSVar7 == null) {
							return 0x0;
						}
						if (pSVar5 != null) {
							pSVar7 = pSVar5;
						}
					}
					else {
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Combat_CombatNetwork.SeenAgo;
						if (pSVar11 == null) break;
						if ((uint)pSVar11.Length <= uVar15) goto LAB_02bd24ac;
						fVar18 = pSVar11[uVar15];
						if ((Wardraft_Combat_OwnPathHistory_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_Combat_OwnPathHistory.TryOffset(fVar18,&UStack_d0);
						if (!bVar2) {
							return pSVar5;
						}
						pSVar7 = pSVar5;
						if (0.0025 <= UStack_d0.x * UStack_d0.x + UStack_d0.y * UStack_d0.y + UStack_d0.z * UStack_d0.z) goto LAB_02bd2404;
					}
					uVar15 = uVar15 + 1;
					pSVar5 = pSVar7;
				}
			}
		}
		LAB_02bd24a8:
		ThrowNullReferenceException();
	}

	private static float ShotTravelSeconds(GunData data, Vector3 origin, Nullable<Vector3> hitPoint)
	{
		bool bVar1;
		ulong uVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		System_Nullable_Vector3__o SStack_70;

		SStack_70.value._4_8_ = hitPoint.value._4_8_;
		uVar2 = hitPoint._0_8_;
		SStack_70._0_8_ = uVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(data,null);
		fVar3 = 0.0;
		if ((!bVar1) && ((uVar2 & 0xff) != 0)) {
			if (0.0 < data.bulletSpeed) {
				UVar7 = System_Nullable<Vector3>.get_Value(&SStack_70, Method_System_Nullable<Vector3>_get_Value__);
				fVar6 = origin.x - UVar7.x;
				fVar5 = origin.y - UVar7.y;
				fVar3 = origin.z - UVar7.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar4 = data.bulletLifetime;
				if (fVar4 <= 0.0) {
					fVar4 = 0.0;
				}
				fVar3 = SQRT(fVar3 * fVar3 + fVar6 * fVar6 + fVar5 * fVar5) / data.bulletSpeed;
				if (fVar4 <= fVar3) {
					fVar3 = fVar4;
				}
			}
		}
		return fVar3;
	}

	private static string BlockedLine(Vector3 origin, Vector3 point)
	{
		System_String_o *pSVar1;
		bool bVar2;
		int iVar3;
		uint uVar4;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar5;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *pUVar6;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		System_String_o *pSVar9;
		System_String_o *pSVar10;
		System_String_o *pSVar11;
		UnityEngine_RaycastHit_array *pUVar12;
		ulong uVar13;
		long lVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o direction;

		fVar16 = point.x - origin.x;
		fVar15 = point.y - origin.y;
		fVar18 = point.z - origin.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar17 = SQRT(fVar18 * fVar18 + fVar16 * fVar16 + fVar15 * fVar15);
		if (1.2 < fVar17) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar12 = Wardraft_Combat_CombatNetwork.losHits;
			pWVar5 = Wardraft_Weapons_MuzzleCheckSettings.Get();
			if (pWVar5 == null) {
		LAB_02bd2b6c:
				ThrowNullReferenceException();
			}
			iVar3 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar5.worldLayers).m_Mask);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			direction.y = fVar15 / fVar17;
			direction.x = fVar16 / fVar17;
			direction.z = fVar18 / fVar17;
			uVar4 = UnityEngine_Physics.RaycastNonAlloc(origin,direction,pUVar12,fVar17 + -0.5,iVar3,1);
			if (0 < (int)uVar4) {
				uVar13 = 0;
				lVar14 = 0x20;
				do {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar12 = Wardraft_Combat_CombatNetwork.losHits;
					if (pUVar12 == null) goto LAB_02bd2b6c;
					if ((uint)pUVar12.Length <= uVar13) {
		LAB_02bd2b70:
						ThrowIndexOutOfRangeException();
					}
					x =  UnityEngine_RaycastHit.get_collider(((long)pUVar12.m_Items + lVar14 + -0x20));
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar2) {
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar12 = Wardraft_Combat_CombatNetwork.losHits;
						if (pUVar12 == null) goto LAB_02bd2b6c;
						if ((uint)pUVar12.Length <= uVar13) goto LAB_02bd2b70;
						fVar15 = UnityEngine_RaycastHit.get_distance(((long)pUVar12.m_Items + lVar14 + -0x20));
						if (0.5 <= fVar15) {
							if (x == null) goto LAB_02bd2b6c;
							pUVar6 =  UnityEngine_Collider.get_attachedRigidbody(x);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
							if ((!bVar2) && (pIVar7 = UnityEngine_Component.GetComponentInParent<object>(x,  Method_UnityEngine_Component_GetComponentInParent<IShotReactive>__), pIVar7 == null)) {
								pUVar6 =  UnityEngine_Component.GetComponentInParent<object>(x,  Method_UnityEngine_Component_GetComponentInParent<RollDoor>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
								if (!bVar2) {
									if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar12 = Wardraft_Combat_CombatNetwork.losHits;
									if (pUVar12 == null) goto LAB_02bd2b6c;
									if ((uint)pUVar12.Length <= uVar13) goto LAB_02bd2b70;
									fVar15 = UnityEngine_RaycastHit.get_distance( ((long)pUVar12.m_Items + lVar14 + -0x20));
									if (2.0 <= fVar17 - fVar15) {
										pSVar8 = UnityEngine_Object.get_name(x);
										pSVar1 = "no line of sight (";
										pSVar9 = ")";
										pSVar11 = pSVar8;
										pSVar10 = ")";
										if ((((("no line of sight (" != null) && ("no line of sight ("._stringLength != 0)) && (pSVar11 = "no line of sight (", pSVar8 != null)) && ((pSVar8._stringLength != 0 && (pSVar10 = pSVar8, ")" != null)))) && (")"._stringLength != 0)) {
											pSVar10 =  func_0x026167fc(pSVar8._stringLength + "no line of sight ("._stringLength + ")"._stringLength);
											FUN_049b0c54(pSVar10,0,pSVar1);
											FUN_049b0c54(pSVar10,pSVar1._stringLength,pSVar8);
											FUN_049b0c54(pSVar10,pSVar8._stringLength + pSVar1._stringLength,pSVar9);
											return pSVar10;
										}
										if ((pSVar11 == null) || (pSVar11._stringLength == 0)) {
											bVar2 = true;
										}
										else {
											bVar2 = false;
										}
										if ((pSVar10 == null) || (pSVar10._stringLength == 0)) {
											pSVar10 = pSVar11;
											if (bVar2) {
												pSVar10 = string.Empty;
											}
										}
										else if (!bVar2) {
											iVar3 = pSVar11._stringLength;
											pSVar9 = func_0x026167fc(pSVar10._stringLength + iVar3);
											FUN_049b0c54(pSVar9,0,pSVar11);
											FUN_049b0c54(pSVar9,iVar3,pSVar10);
											pSVar10 = pSVar9;
										}
										return pSVar10;
									}
								}
							}
						}
					}
					uVar13 = uVar13 + 1;
					lVar14 = lVar14 + 0x2c;
				} while (uVar4 != uVar13);
			}
		}
		return 0x0;
	}

	private static WoundMarks.Kind WoundKindOf(DamageCause cause, string weapon)
	{
		bool bVar1;
		Wardraft_Weapons_GunData_o *x;
		System_String_o *this;
		byte bVar2;

		if (cause == 0) {
			bVar1 = System_String.IsNullOrEmpty(weapon);
			if (!bVar1) {
				x = Wardraft_Combat_GunDataIndex.Find(weapon);
				if ((Wardraft_Combat_WoundMarks_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_WoundMarks_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (bVar1) {
					bVar2 = 0;
				}
				else {
					if (x == null) {
		LAB_02c23cd0:
						ThrowNullReferenceException();
					}
					if (x.pelletsPerShot < 2) {
						this = UnityEngine_Object.get_name(x);
						if (this == null) goto LAB_02c23cd0;
						bVar1 = System_String.StartsWith(this,"Osprey50");
						if ((bVar1) || (bVar1 = System_String.StartsWith(this,"Badger"), bVar1)) {
							bVar2 = 3;
						}
						else {
							bVar1 = System_String.StartsWith(this,"Pistol");
							if (bVar1) {
								bVar2 = 1;
							}
							else {
								bVar1 = System_String.StartsWith(this,"TEC9");
								bVar2 = 1;
								if ((!bVar1) && (bVar1 = System_String.StartsWith(this,"StoatA2"), !bVar1)) {
									bVar2 = 2;
								}
							}
						}
					}
					else {
						bVar2 = 4;
					}
				}
				return bVar2;
			}
		}
		else {
			if (cause == 7) {
				return 5;
			}
			if (cause == 1) {
				bVar1 = System_String.op_Equality(weapon,"slash");
				if (!bVar1) {
					return 5;
				}
				return 6;
			}
		}
		return 0;
	}

	private void ReadDamaged(ref NetReader r, int victim)
	{
		int iVar1;
		UnityEngine_Vector3_o bodyVelocity;
		byte bVar2;
		byte zone;
		byte bVar3;
		byte bVar4;
		bool bVar5;
		bool bVar6;
		byte cause;
		bool bVar7;
		bool bVar8;
		bool bVar9;
		ushort seq;
		uint actor;
		uint seq_00;
		uint uVar10;
		System_String_o *weapon;
		ulonglong authoritative;
		Wardraft_Combat_PlayerCombatState_o *pWVar11;
		System_String_array *values;
		System_Object_array *args;
		long lVar12;
		Il2CppObject *pIVar13;
		System_String_o *pSVar14;
		Wardraft_Weapons_Gun_o *c;
		Wardraft_Combat_CombatSettings_o *pWVar15;
		undefined8 uVar16;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *pMVar17;
		System_ValueTuple_int__float__o method_01;
		UnityEngine_Vector3_StaticFields *pUVar18;
		Wardraft_Combat_GrenadeLedger_o *__this_00;
		System_Action_T1__T2__T3__o *e;
		System_String_o *pSVar19;
		Wardraft_Combat_PlayerHitboxes_o *x;
		UnityEngine_Transform_o *pUVar20;
		System_Collections_Generic_Dictionary_int__ValueTuple_int__float___o *__this_01;
		float fVar21;
		void *pvVar22;
		double dVar23;
		float fVar24;
		float fVar25;
		System_String_c *pSVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o localNormal;
		UnityEngine_Vector3_o UVar34;
		Wardraft_Combat_KillInfo_o WStack_150;
		System_ValueTuple_int__float__o SStack_128;
		undefined1 auStack_11c [4];
		byte abStack_118 [4];
		uint uStack_114;
		Wardraft_Combat_KillInfo_o WStack_110;
		System_ValueTuple_int__float__o SStack_e8;
		undefined1 auStack_e0 [16];
		Wardraft_Combat_KillInfo_o WStack_d0;
		Wardraft_Combat_Gore_GoreHit_o WStack_a8;

		pMVar17 = (ulong)(uint)victim;
		WStack_a8.kind = 0;
		WStack_a8.energy = 0;
		WStack_a8.px = 0;
		WStack_a8.py = 0;
		WStack_a8.pz = 0;
		WStack_a8.dx = 0;
		WStack_a8.dy = 0;
		WStack_a8.dz = 0;
		auStack_e0._0_8_ = 0x0;
		auStack_e0._8_8_ = (void *)0x0;
		SStack_e8.Item1 = 0;
		SStack_e8.Item2 = 0.0;
		WStack_d0.cause = 0;
		WStack_d0.self = false;
		WStack_d0.headshot = false;
		WStack_d0._11_1_ = 0;
		WStack_d0.time = 0.0;
		WStack_d0.victim = 0;
		WStack_d0.killer = 0;
		WStack_d0.thrown = false;
		WStack_d0._25_7_ = 0;
		WStack_d0.weapon = 0x0;
		WStack_110.cause = 0;
		WStack_110.self = false;
		WStack_110.headshot = false;
		WStack_110._11_1_ = 0;
		WStack_110.time = 0.0;
		WStack_110.victim = 0;
		WStack_110.killer = 0;
		WStack_110.thrown = false;
		WStack_110._25_7_ = 0;
		WStack_110.weapon = 0x0;
		bVar2 = Wardraft_Network_Items_NetReader.Byte(r);
		actor = Wardraft_Network_Items_NetReader.Int(r);
		seq = Wardraft_Network_Items_NetReader.UShort(r);
		seq_00 = (uint)seq;
		zone = Wardraft_Network_Items_NetReader.Byte(r);
		uVar10 = (uint)zone;
		bVar3 = Wardraft_Network_Items_NetReader.Byte(r);
		bVar4 = Wardraft_Network_Items_NetReader.Byte(r);
		UVar33 = Wardraft_Network_Items_NetReader.SmallVector(r);
		localNormal = Wardraft_Network_Items_NetReader.Direction(r);
		bVar5 = Wardraft_Network_Items_NetReader.Bool(r);
		bVar6 = Wardraft_Network_Items_NetReader.Bool(r);
		if (bVar6) {
			UVar34 = Wardraft_Network_Items_NetReader.Direction(r);
			fVar28 = UVar34.z;
			fVar32 = UVar34.y;
			fVar21 = UVar34.x;
		}
		else {
			pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar21 = (pUVar18.zeroVector).x;
			fVar32 = (pUVar18.zeroVector).y;
			fVar28 = (pUVar18.zeroVector).z;
		}
		cause = Wardraft_Network_Items_NetReader.Byte(r);
		bVar6 = Wardraft_Network_Items_NetReader.Bool(r);
		weapon = Wardraft_Network_Items_NetReader.ShortString(r);
		bVar7 = Wardraft_Network_Items_NetReader.Bool(r);
		if (bVar5) {
			UVar34 = Wardraft_Network_Items_NetReader.Velocity(r);
			fVar24 = UVar34.z;
			fVar30 = UVar34.y;
			fVar29 = UVar34.x;
		}
		else {
			pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar29 = (pUVar18.zeroVector).x;
			fVar30 = (pUVar18.zeroVector).y;
			fVar24 = (pUVar18.zeroVector).z;
		}
		WStack_a8.kind = 0;
		WStack_a8.energy = 0;
		WStack_a8.px = 0;
		WStack_a8.py = 0;
		WStack_a8.pz = 0;
		WStack_a8.dx = 0;
		WStack_a8.dy = 0;
		WStack_a8.dz = 0;
		bVar8 = Wardraft_Network_Items_NetReader.get_HasMore(r);
		if (bVar8) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			authoritative = Wardraft_Combat_Gore_HeadGore.ReadMask(r);
			WStack_a8 = Wardraft_Combat_Gore_GoreHit.Read(r);
		}
		else {
			authoritative = 0xffffffffffffffff;
		}
		if (r.failed == false) {
			if (bVar3 == 0 && !bVar5) {
				this._RefusalsReceived_k__BackingField = this._RefusalsReceived_k__BackingField + 1;
				pWVar11 = Wardraft_Combat_CombatNetwork.FindPlayer(this,victim,pMVar17);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pMVar17 = 0x0;
				bVar5 = UnityEngine_Object.op_Inequality(pWVar11,null);
				if (!bVar5) {
					return;
				}
				bVar5 = Wardraft_Combat_CombatNetwork.IsOwnActor(this,actor,pMVar17);
				if (!bVar5) {
					return;
				}
				if (bVar6) {
					return;
				}
				if (pWVar11 != null) {
					Wardraft_Combat_PlayerCombatState.OnHitRefused(pWVar11,seq_00,(uint)bVar2,cause < 2);
					return;
				}
				ThrowNullReferenceException();
			}
			pWVar11 = Wardraft_Combat_CombatNetwork.FindPlayer(this,victim,pMVar17);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar8 = UnityEngine_Object.op_Inequality(pWVar11,null);
			if ((-1 < (long)authoritative) && (bVar8)) {
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreSystem.Apply(pWVar11,&WStack_a8,authoritative,true);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar8 = UnityEngine_Object.op_Inequality(pWVar11,null);
			pMVar17 = extraout_x1;
			if (bVar5 && bVar8) {
				if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = Wardraft_Combat_KillChainLog.get_Enabled();
				pMVar17 = extraout_x1_00;
				if (bVar8) {
					if (pWVar11 == null) goto LAB_02bd0198;
					pSVar26 = 0xbff0000000000000;
					pvVar22 = (void *)0xbff0000000000000;
					if (0.0 < pWVar11._LastHitSentMs_k__BackingField) {
						bVar8 = Wardraft_Combat_CombatNetwork.IsOwnActor(this,actor,method_00);
						pvVar22 = (void *)0xbff0000000000000;
						if (bVar8) {
							if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar23 = Wardraft_Combat_KillChainLog.get_NowMs();
							pvVar22 = (void *)(dVar23 - pWVar11._LastHitSentMs_k__BackingField);
						}
					}
					auStack_e0._8_8_ = pvVar22;
					if ((cause == 2) && (0.0 < this.lastExplosionMs)) {
						if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar23 = Wardraft_Combat_KillChainLog.get_NowMs();
						pSVar26 = (dVar23 - this.lastExplosionMs);
					}
					auStack_e0._0_8_ = pSVar26;
					values = func_0x02600adc(string___TypeInfo,6);
					args = func_0x02600adc(object___TypeInfo,5);
					if (args == null) goto LAB_02bd0198;
					pSVar19 = this.Name;
					if ((pSVar19 != null) && (lVar12 = func_0x02600b70(pSVar19,(((args.obj).klass)._1).element_class), lVar12 == 0))
					{
		LAB_02bd01a0:
						uVar16 = func_0x02600cac();
						FUN_02600b5c(uVar16,0);
					}
					if ((int)args.Length == 0) goto LAB_02bd019c;
					args[0] = pSVar19;
					func_0x026009b8(args.m_Items,pSVar19);
					SStack_128.Item1 = victim;
					pIVar13 = func_0x02600b74(int_TypeInfo,&SStack_128);
					if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02bd01a0;
					if ((uint)args.Length < 2) goto LAB_02bd019c;
					args[1] = pIVar13;
					func_0x026009b8(args.m_Items + 1,pIVar13);
					uStack_114 = actor;
					pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_114);
					if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02bd01a0;
					if ((uint)args.Length < 3) goto LAB_02bd019c;
					args[2] = pIVar13;
					func_0x026009b8(args.m_Items + 2,pIVar13);
					abStack_118[0] = cause;
					pIVar13 = func_0x02600b74(Wardraft_Combat_DamageCause_TypeInfo,abStack_118);
					if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02bd01a0;
					if ((uint)args.Length < 4) goto LAB_02bd019c;
					args[3] = pIVar13;
					func_0x026009b8(args.m_Items + 3,pIVar13);
					auStack_11c[0] = pWVar11._PredictedDead_k__BackingField;
					pIVar13 = func_0x02600b74(bool_TypeInfo,auStack_11c);
					if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02bd01a0;
					if ((uint)args.Length < 5) goto LAB_02bd019c;
					args[4] = pIVar13;
					func_0x026009b8(args.m_Items + 4,pIVar13);
					pSVar19 = System_String.Format("net={0} victim={1} attacker={2} cause={3} alreadyShown={4} ",args);
					if (values == null) goto LAB_02bd0198;
					if ((int)values.Length == 0) {
		LAB_02bd019c:
						ThrowIndexOutOfRangeException();
					}
					values[0] = pSVar19;
					func_0x026009b8(values.m_Items,pSVar19);
					if ((uint)values.Length < 2) goto LAB_02bd019c;
					values[1] = "sinceKillingHitSent=";
					func_0x026009b8();
					pSVar19 = "death-recv";
					pSVar14 = "-";
					if (0.0 <= (double)auStack_e0._8_8_) {
						pSVar14 = System_Double.ToString((double)auStack_e0._8_8_,(auStack_e0 + 8), "F0");
					}
					if ((uint)values.Length < 3) goto LAB_02bd019c;
					values[2] = pSVar14;
					func_0x026009b8(values.m_Items + 2);
					if ((uint)values.Length < 4) goto LAB_02bd019c;
					values[3] = "ms sinceBlastSeen=";
					func_0x026009b8();
					pSVar14 = "-";
					if (0.0 <= (double)auStack_e0._0_8_) {
						pSVar14 = System_Double.ToString((double)auStack_e0._0_8_,auStack_e0, "F0");
					}
					if ((uint)values.Length < 5) goto LAB_02bd019c;
					values[4] = pSVar14;
					func_0x026009b8(values.m_Items + 4);
					if ((uint)values.Length < 6) goto LAB_02bd019c;
					values[5] = "ms";
					func_0x026009b8();
					pSVar14 = System_String.Concat(values);
					if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
					}
					method_00 = 0x0;
					Wardraft_Combat_KillChainLog.Log(pSVar19,pSVar14);
					pMVar17 = extraout_x1_01;
				}
			}
			if (bVar5) {
				__this_00 = this.Grenades;
				dVar23 = Wardraft_Combat_CombatNetwork.LedgerNow(this,pMVar17);
				if (__this_00 == null) goto LAB_02bd0198;
				method_00 = 0x0;
				Wardraft_Combat_GrenadeLedger.Died(__this_00,victim,dVar23);
			}
			bVar8 = Wardraft_Combat_CombatNetwork.IsOwnActor(this,actor,method_00);
			pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar25 = (pUVar18.zeroVector).x;
			fVar27 = (pUVar18.zeroVector).y;
			fVar31 = (pUVar18.zeroVector).z;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01.Item1 = 0;
			method_01.Item2 = 0.0;
			bVar9 = UnityEngine_Object.op_Inequality(pWVar11,null);
			if (bVar9) {
				if ((1 < cause) || (bVar6 || !bVar8)) {
					if (pWVar11 == null) goto LAB_02bd0198;
				}
				else {
					if (pWVar11 == null) goto LAB_02bd0198;
					Wardraft_Combat_PlayerCombatState.HitAnswered(pWVar11,seq_00);
				}
				x = pWVar11.hitboxes;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Inequality(x,null);
				pUVar20 = 0x0;
				if (bVar9) {
					if (pWVar11.hitboxes == null) goto LAB_02bd0198;
					pUVar20 = Wardraft_Combat_PlayerHitboxes.Bone(pWVar11.hitboxes,(uint)bVar4);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar17 = 0x0;
				bVar9 = UnityEngine_Object.op_Inequality(pUVar20,null);
				if (bVar9) {
					if (pUVar20 == null) goto LAB_02bd0198;
					UVar34 = UnityEngine_Transform.TransformPoint(pUVar20,UVar33.x,UVar33.y,UVar33.z);
					fVar31 = UVar34.z;
					fVar27 = UVar34.y;
					fVar25 = UVar34.x;
				}
				else {
					pUVar20 = Wardraft_Combat_PlayerCombatState.get_Head(pWVar11);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pMVar17 = 0x0;
					bVar9 = UnityEngine_Object.op_Inequality(pUVar20,null);
					if (bVar9) {
						pUVar20 = Wardraft_Combat_PlayerCombatState.get_Head(pWVar11);
					}
					else {
						pUVar20 = UnityEngine_Component.get_transform(pWVar11);
					}
					if (pUVar20 == null) goto LAB_02bd0198;
					UVar34 = UnityEngine_Transform.get_position(pUVar20);
					fVar31 = UVar34.z;
					fVar27 = UVar34.y;
					fVar25 = UVar34.x;
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Combat_CombatNetwork.WoundKindOf(cause,weapon,pMVar17);
				method_01.Item2 = 0.0;
				method_01.Item1 = actor;
				UVar34.y = fVar32;
				UVar34.x = fVar21;
				UVar34.z = fVar28;
				bodyVelocity.y = fVar30;
				bodyVelocity.x = fVar29;
				bodyVelocity.z = fVar24;
				Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar11,(uint)bVar2,actor,zone,(uint)bVar4,UVar33,localNormal,bVar5,UVar34,cause, bodyVelocity,bVar3);
			}
			if ((cause & 0xfe) != 2 && (!bVar6 && bVar8)) {
				fVar21 = UnityEngine_Time.get_time();
				if (this.confirmedShots == null) goto LAB_02bd0198;
				bVar9 = System_Collections_Generic_Dictionary<int,_ValueTuple<int,_float>>.TryGetValue(this.confirmedShots,victim,&SStack_e8,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_float>>_TryGetValue__);
				if ((bVar9) && (SStack_e8.Item1 == seq_00)) {
					bVar9 = 0.75 < fVar21 - SStack_e8.Item2;
				}
				else {
					bVar9 = true;
				}
				__this_01 = this.confirmedShots;
				SStack_128.Item1 = 0;
				SStack_128.Item2 = 0.0;
				System_ValueTuple<int,_float>.ctor(&SStack_128,seq_00,fVar21, Method_System_ValueTuple<int,_float>__ctor__);
				if (__this_01 == null) goto LAB_02bd0198;
				method_01 = SStack_128;
				System_Collections_Generic_Dictionary<int,_ValueTuple<int,_float>>.set_Item(__this_01,victim,SStack_128,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_float>>_set_Item__);
				if (bVar9) {
					e = this.HitConfirmed;
					this._HitsConfirmed_k__BackingField = this._HitsConfirmed_k__BackingField + 1;
					c = Wardraft_Combat_CombatNetwork.GunOfShot(this,seq,method_01);
					method_01.Item2 = 0.0;
					method_01.Item1 = uVar10;
					UVar33.y = fVar27;
					UVar33.x = fVar25;
					UVar33.z = fVar31;
					Wardraft_Combat_CombatNetwork.Raise<Vector3,_ByteEnum,_object>(this,e,UVar33,zone,c,  Method_Wardraft_Combat_CombatNetwork_Raise<Vector3,_HitZone,_Gun>__);
				}
			}
			if (bVar5) {
				WStack_110.thrown = false;
				WStack_110._25_7_ = 0;
				WStack_110.weapon = 0x0;
				WStack_110.killer = victim;
				if (!bVar6) {
					WStack_110.killer = actor;
				}
				WStack_110.victim = victim;
				WStack_110.self = bVar6;
				WStack_110.cause = cause;
				WStack_110.headshot = uVar10 == 1;
				WStack_110._11_5_ = 0;
				fVar21 = UnityEngine_Time.get_time();
				WStack_110.time = fVar21;
				WStack_110.weapon = weapon;
				func_0x026009b8(&WStack_110.weapon);
				WStack_150._25_7_ = WStack_110._25_7_;
				WStack_150.thrown = bVar7;
				WStack_d0.cause = WStack_110.cause;
				WStack_d0.self = WStack_110.self;
				WStack_d0.headshot = WStack_110.headshot;
				WStack_d0._11_1_ = WStack_110._11_1_;
				WStack_d0.time = WStack_110.time;
				WStack_d0.victim = WStack_110.victim;
				WStack_d0.killer = WStack_110.killer;
				WStack_d0.weapon = WStack_110.weapon;
				WStack_150.cause = WStack_110.cause;
				WStack_150.self = WStack_110.self;
				WStack_150.headshot = WStack_110.headshot;
				WStack_150._11_1_ = WStack_110._11_1_;
				WStack_150.time = WStack_110.time;
				WStack_150.victim = WStack_110.victim;
				WStack_150.killer = WStack_110.killer;
				WStack_150.weapon = WStack_110.weapon;
				WStack_110._24_8_ = WStack_150._24_8_;
				WStack_d0._24_8_ = WStack_150._24_8_;
				Wardraft_Combat_CombatNetwork.RecordKill(this,&WStack_150,method_01);
				if (!bVar6 && bVar8) {
					(this._LastConfirmedKill_k__BackingField).cause = WStack_d0.cause;
					(this._LastConfirmedKill_k__BackingField).self = WStack_d0.self;
					(this._LastConfirmedKill_k__BackingField).headshot = WStack_d0.headshot;
					(this._LastConfirmedKill_k__BackingField).field_0xb = WStack_d0._11_1_;
					(this._LastConfirmedKill_k__BackingField).time = WStack_d0.time;
					(this._LastConfirmedKill_k__BackingField).victim = WStack_d0.victim;
					(this._LastConfirmedKill_k__BackingField).killer = WStack_d0.killer;
					(this._LastConfirmedKill_k__BackingField).thrown = WStack_d0.thrown;
					*(undefined7 *)&(this._LastConfirmedKill_k__BackingField).field_0x19 = WStack_d0._25_7_;
					(this._LastConfirmedKill_k__BackingField).weapon = WStack_d0.weapon;
					func_0x026009b8(&(this._LastConfirmedKill_k__BackingField).weapon,0);
					this._KillsConfirmed_k__BackingField = this._KillsConfirmed_k__BackingField + 1;
					if (uVar10 == 1) {
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_Combat_CombatNetwork._Main_k__BackingField == this) {
							if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Combat_Gore_GoreSystem.OnLocalHeadKill(victim);
						}
					}
					pMVar17 = (ulong)(uVar10 == 1);
					Wardraft_Combat_CombatNetwork.Raise<int,_bool>(this,this.KillConfirmed,victim,uVar10 == 1, Method_Wardraft_Combat_CombatNetwork_Raise<int,_bool>__);
					if (this._LocalDead_k__BackingField == false) {
						iVar1 = this._LocalHealth_k__BackingField;
						this._Siphons_k__BackingField = this._Siphons_k__BackingField + 1;
						pWVar15 = Wardraft_Combat_CombatSettings.Get();
						if (pWVar15 == null) {
		LAB_02bd0198:
							ThrowNullReferenceException();
						}
						Wardraft_Combat_CombatNetwork.Heal(this,pWVar15.siphonAmount,true,pMVar17);
						Wardraft_Combat_CombatNetwork.Raise<int,_int>(this,this.SiphonTriggered, this._LocalHealth_k__BackingField - iVar1, this._LocalHealth_k__BackingField, Method_Wardraft_Combat_CombatNetwork_Raise<int,_int>__);
					}
				}
			}
		}
		return;
	}

	internal void MarkExplosionSeen(bool fromHere)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		undefined4 uVar3;
		System_String_o *pSVar4;
		Wardraft_Combat_KillChainLog_c *method_00;
		System_Object_array *args;
		long lVar5;
		Il2CppObject *pIVar6;
		undefined8 uVar7;
		MethodInfo *method_01;
		System_Func_int__o *pSVar8;
		System_String_o *pSVar9;
		double dVar10;
		int iStack_40;
		undefined4 uStack_3c;
		double dStack_38;

		if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar10 = Wardraft_Combat_KillChainLog.get_NowMs();
		this.lastExplosionMs = dVar10;
		bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method_01);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Combat_KillChainLog.get_Enabled();
		if (!bVar2) {
			return;
		}
		ppSVar1 = &"explode";
		if (!fromHere) {
			ppSVar1 = &"explosion-recv";
		}
		pSVar9 = *ppSVar1;
		pSVar4 = System_String.Concat("net=",this.Name);
		if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
		}
		method_00 = Wardraft_Combat_KillChainLog_TypeInfo;
		if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar2 = Wardraft_Combat_KillChainLog.get_Enabled(method_00);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = Wardraft_Combat_KillChainLog.SharedClockMs;
		if (pSVar8 == null) {
			uVar3 = 0xffffffff;
		}
		else {
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar8 = Wardraft_Combat_KillChainLog.SharedClockMs;
				if (pSVar8 == null) goto LAB_02c028b4;
			}
			uVar3 = (*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
		}
		args = func_0x02600adc(object___TypeInfo,5);
		if (args == null) {
		LAB_02c028b4:
			ThrowNullReferenceException();
		}
		if ((pSVar9 != null) && (lVar5 = func_0x02600b70(pSVar9,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_02c028a8:
			uVar7 = func_0x02600cac();
			FUN_02600b5c(uVar7,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pSVar9;
			func_0x026009b8(args.m_Items,pSVar9);
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dStack_38 = UnityEngine_Time.get_realtimeSinceStartupAsDouble();
			dStack_38 = dStack_38 * 1000.0;
			pIVar6 = func_0x02600b74(double_TypeInfo,&dStack_38);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02c028a8;
			if (1 < (uint)args.Length) {
				args[1] = pIVar6;
				func_0x026009b8(args.m_Items + 1,pIVar6);
				uStack_3c = uVar3;
				pIVar6 = func_0x02600b74(int_TypeInfo,&uStack_3c);
				if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02c028a8;
				if (2 < (uint)args.Length) {
					args[2] = pIVar6;
					func_0x026009b8(args.m_Items + 2,pIVar6);
					iStack_40 = UnityEngine_Time.get_frameCount();
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_40);
					if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02c028a8;
					if (3 < (uint)args.Length) {
						args[3] = pIVar6;
						func_0x026009b8(args.m_Items + 3,pIVar6);
						if ((pSVar4 != null) && (lVar5 = func_0x02600b70(pSVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02c028a8;
						if (4 < (uint)args.Length) {
							args[4] = pSVar4;
							func_0x026009b8(args.m_Items + 4,pSVar4);
							pSVar4 = System_String.Format("[KillChain] {0} rt={1:F0} shared={2} frame={3} {4}",args);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar4);
							return;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	internal void PredictionCancelled(int actor)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		long lVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		ulong uVar6;
		long lVar7;
		long lVar8;
		ulong uVar9;

		bVar2 = System_Collections_Generic_Dictionary<int,_float>.Remove(this.predictedFeedback,actor,  Method_System_Collections_Generic_Dictionary<int,_float>_Remove__);
		if (!bVar2) {
			return;
		}
		pSVar5 = this.KillPredictionRetracted;
		this._KillsRetracted_k__BackingField = this._KillsRetracted_k__BackingField + 1;
		pMVar1 = Method_Wardraft_Combat_CombatNetwork_Raise<int>__;
		if (*(long *)(Method_Wardraft_Combat_CombatNetwork_Raise<int>__ + 0x38) == 0) {
			func_0x025e3510(Method_Wardraft_Combat_CombatNetwork_Raise<int>__);
		}
		if (pSVar5 != null) {
			lVar3 = (*(pSVar5.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar5,(pSVar5.klass.vtable)._9_GetInvocationList.method);
			if (0 < (int)*(ulong *)(lVar3 + 0x18)) {
				uVar9 = 0;
				uVar6 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
				do {
					lVar7 = *(long *)(lVar3 + 0x20 + uVar9 * 8);
					lVar8 = **(long **)(pMVar1 + 0x38);
					if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
						lVar8 = func_0x025e34b4(lVar8);
					}
					lVar4 = func_0x02600b70(lVar7,lVar8);
					if (lVar4 == 0) {
						ThrowInvalidCastException(lVar7,lVar8);
					}
					lVar8 = **(long **)(pMVar1 + 0x38);
					if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
						lVar8 = func_0x025e34b4(lVar8);
					}
					lVar4 = func_0x02600b70(lVar7,lVar8);
					if (lVar4 == 0) {
						ThrowInvalidCastException(lVar7,lVar8);
					}
					(**(code **)(lVar4 + 0x18)) (*(undefined8 *)(lVar4 + 0x40),actor,*(undefined8 *)(lVar4 + 0x28));
					uVar6 = (ulong)*(uint *)(lVar3 + 0x18);
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)*(uint *)(lVar3 + 0x18));
			}
		}
		return;
	}

	[CompilerGenerated]
	public void add_KillPredictionRetracted(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = this.KillPredictionRetracted;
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
			pSVar5 = func_0x025c3720(&this.KillPredictionRetracted,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_KillPredictionRetracted(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = this.KillPredictionRetracted;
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
			pSVar5 = func_0x025c3720(&this.KillPredictionRetracted,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public int get_KillsRetracted()
	{
		return this._KillsRetracted_k__BackingField;
	}

	[CompilerGenerated]
	private void set_KillsRetracted(int value)
	{
		this._KillsRetracted_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public void add_KillPredictedLocal(Action<int, bool> value)
	{
		System_Action_int__bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__bool__o *pSVar5;
		System_Action_int__bool__o *a;

		a = this.KillPredictedLocal;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int,_bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_bool>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.KillPredictedLocal,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_KillPredictedLocal(Action<int, bool> value)
	{
		System_Action_int__bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__bool__o *pSVar5;
		System_Action_int__bool__o *source;

		source = this.KillPredictedLocal;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int,_bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_bool>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.KillPredictedLocal,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public KillInfo get_LastPredictedKill()
	{
		bool bVar1;
		undefined7 uVar2;
		bool bVar3;
		bool bVar4;
		undefined1 uVar5;
		float fVar6;
		int iVar7;
		int iVar8;
		System_String_o *pSVar9;

		bVar3 = (this._LastPredictedKill_k__BackingField).self;
		bVar4 = (this._LastPredictedKill_k__BackingField).headshot;
		uVar5 = (this._LastPredictedKill_k__BackingField).field_0xb;
		fVar6 = (this._LastPredictedKill_k__BackingField).time;
		iVar7 = (this._LastPredictedKill_k__BackingField).victim;
		iVar8 = (this._LastPredictedKill_k__BackingField).killer;
		bVar1 = (this._LastPredictedKill_k__BackingField).thrown;
		uVar2 = *(undefined7 *)&(this._LastPredictedKill_k__BackingField).field_0x19;
		pSVar9 = (this._LastPredictedKill_k__BackingField).weapon;
		__return_storage_ptr__.cause = (this._LastPredictedKill_k__BackingField).cause;
		__return_storage_ptr__.self = bVar3;
		__return_storage_ptr__.headshot = bVar4;
		__return_storage_ptr__.field_0xb = uVar5;
		__return_storage_ptr__.time = fVar6;
		__return_storage_ptr__.victim = iVar7;
		__return_storage_ptr__.killer = iVar8;
		__return_storage_ptr__.thrown = bVar1;
		*(undefined7 *)&__return_storage_ptr__.field_0x19 = uVar2;
		__return_storage_ptr__.weapon = pSVar9;
		return;
	}

	[CompilerGenerated]
	private void set_LastPredictedKill(KillInfo value)
	{
		System_String_o **ppSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined7 uVar5;
		bool bVar6;
		bool bVar7;
		undefined1 uVar8;
		float fVar9;
		int iVar10;
		int iVar11;
		System_String_o *pSVar12;

		bVar6 = value.self;
		bVar7 = value.headshot;
		uVar8 = value.field_0xb;
		fVar9 = value.time;
		iVar10 = value.victim;
		iVar11 = value.killer;
		bVar4 = value.thrown;
		uVar5 = *(undefined7 *)&value.field_0x19;
		pSVar12 = value.weapon;
		ppSVar1 = &(this._LastPredictedKill_k__BackingField).weapon;
		(this._LastPredictedKill_k__BackingField).cause = value.cause;
		(this._LastPredictedKill_k__BackingField).self = bVar6;
		(this._LastPredictedKill_k__BackingField).headshot = bVar7;
		(this._LastPredictedKill_k__BackingField).field_0xb = uVar8;
		(this._LastPredictedKill_k__BackingField).time = fVar9;
		(this._LastPredictedKill_k__BackingField).victim = iVar10;
		(this._LastPredictedKill_k__BackingField).killer = iVar11;
		(this._LastPredictedKill_k__BackingField).thrown = bVar4;
		*(undefined7 *)&(this._LastPredictedKill_k__BackingField).field_0x19 = uVar5;
		(this._LastPredictedKill_k__BackingField).weapon = pSVar12;
		if (iRam0000000006032b30 != 0) {
			puVar2 = (ulong *)(((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar3 = '\x01';
				bVar4 = (bool)ExclusiveMonitorPass(puVar2,0x10);
				if (bVar4) {
					*puVar2 = *puVar2 | 1L << ((ulong)ppSVar1 >> 0xc & 0x3f);
					cVar3 = ExclusiveMonitorsStatus();
				}
			} while (cVar3 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public int get_KillsPredicted()
	{
		return this._KillsPredicted_k__BackingField;
	}

	[CompilerGenerated]
	private void set_KillsPredicted(int value)
	{
		this._KillsPredicted_k__BackingField = value;
		return;
	}

	public bool ConsumePredictedFeedback(int victim)
	{
		bool bVar1;
		float fVar2;
		float fStack_24;

		fStack_24 = 0.0;
		if (this.predictedFeedback != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.predictedFeedback,victim,&fStack_24,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
			if (bVar1) {
				if (this.predictedFeedback == null) goto LAB_02bc2264;
				System_Collections_Generic_Dictionary<int,_float>.Remove(this.predictedFeedback,victim,  Method_System_Collections_Generic_Dictionary<int,_float>_Remove__);
				fVar2 = UnityEngine_Time.get_time();
				bVar1 = fVar2 - fStack_24 < 4.0;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		LAB_02bc2264:
		ThrowNullReferenceException();
	}

	private void RecordKill(KillInfo k)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		Wardraft_Combat_KillInfo_o WStack_90;
		Wardraft_Combat_KillInfo_o WStack_70;
		Wardraft_Combat_KillInfo_o WStack_50;

		if ((k.self & 1U) != 0) {
			if (((k.headshot & 1U) == 0) || (k.cause != 0)) {
				__this_00 = 0x0;
			}
			else {
				__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,k.victim,method);
				if ((k.self & 1U) == 0) goto LAB_02bcd068;
			}
			if (((k.headshot & 1U) != 0) && (k.cause == 0)) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
				if (!bVar1) {
					if (__this_00 == null) goto LAB_02bcd0cc;
					if (__this_00._HeadMask_k__BackingField != 0) goto LAB_02bcd068;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar1) {
					if (__this_00 == null) goto LAB_02bcd0cc;
					pUVar2 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
					if (!bVar1) goto LAB_02bccfe4;
					pUVar2 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
		joined_r0x02bcd018:
					if (pUVar2 == null) goto LAB_02bcd0cc;
					UVar7 = UnityEngine_Transform.get_position(pUVar2);
					fVar6 = UVar7.z;
					fVar5 = UVar7.y;
					fVar4 = UVar7.x;
				}
				else {
		LAB_02bccfe4:
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar1) {
						if (__this_00 == null) goto LAB_02bcd0cc;
						pUVar2 = UnityEngine_Component.get_transform(__this_00);
						goto joined_r0x02bcd018;
					}
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar4 = (pUVar3.zeroVector).x;
					fVar5 = (pUVar3.zeroVector).y;
					fVar6 = (pUVar3.zeroVector).z;
				}
				UVar7.y = fVar5;
				UVar7.x = fVar4;
				UVar7.z = fVar6;
				Wardraft_Audio_GoreAudio.PlaySelfHeadshot(UVar7);
			}
		}
		LAB_02bcd068:
		WStack_90.cause = k.cause;
		WStack_90.self = k.self;
		WStack_90.headshot = k.headshot;
		WStack_90._11_1_ = k.field_0xb;
		WStack_90.time = k.time;
		WStack_90.victim = k.victim;
		WStack_90.killer = k.killer;
		WStack_90.thrown = k.thrown;
		WStack_90._25_7_ = *(undefined7 *)&k.field_0x19;
		WStack_90.weapon = k.weapon;
		WStack_70._0_8_ = WStack_90._0_8_;
		WStack_70._8_8_ = WStack_90._8_8_;
		WStack_70.weapon = WStack_90.weapon;
		WStack_70._24_8_ = WStack_90._24_8_;
		if (this.Stats != null) {
			Wardraft_Combat_MatchStats.Record(this.Stats,&WStack_90);
			WStack_50.cause = k.cause;
			WStack_50.self = k.self;
			WStack_50.headshot = k.headshot;
			WStack_50._11_1_ = k.field_0xb;
			WStack_50.time = k.time;
			WStack_50.victim = k.victim;
			WStack_50.killer = k.killer;
			WStack_50.thrown = k.thrown;
			WStack_50._25_7_ = *(undefined7 *)&k.field_0x19;
			WStack_50.weapon = k.weapon;
			Wardraft_Combat_CombatNetwork.Raise<KillInfo>(this,this.PlayerKilled,&WStack_50, Method_Wardraft_Combat_CombatNetwork_Raise<KillInfo>__);
			return;
		}
		LAB_02bcd0cc:
		ThrowNullReferenceException();
	}

	public string Describe(KillInfo k)
	{
		int localActor;
		System_Func_int__string__o *nameOf;
		System_String_o *pSVar1;
		Wardraft_Combat_KillInfo_o *extraout_x1;
		Wardraft_Combat_KillInfo_o *method_00;
		Wardraft_Combat_KillInfo_o WStack_50;

		method_00 = k;
		WStack_50.cause = k.cause;
		WStack_50.self = k.self;
		WStack_50.headshot = k.headshot;
		WStack_50._11_1_ = k.field_0xb;
		WStack_50.time = k.time;
		WStack_50.victim = k.victim;
		WStack_50.killer = k.killer;
		WStack_50.thrown = k.thrown;
		WStack_50._25_7_ = *(undefined7 *)&k.field_0x19;
		WStack_50.weapon = k.weapon;
		localActor = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
		nameOf = func_0x02600c80(System_Func<int,_string>_TypeInfo);
		System_Func<int,_object>.ctor(nameOf,this, (longlong)Method_Wardraft_Combat_CombatNetwork_<Describe>b__326_0__, 0x0);
		pSVar1 = Wardraft_Combat_MatchStats.Describe(&WStack_50,localActor,nameOf);
		return pSVar1;
	}

	private void SendState(int target)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		VirtualInvokeData *pVVar4;
		Wardraft_Combat_PlayerCombatState_o *x;
		System_Byte_array *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *pMVar6;
		Wardraft_Combat_ICombatTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Network_Items_NetWriter_o *pWVar10;
		Wardraft_Combat_ICombatTransport_o *pWVar11;
		ulonglong mask;
		float fVar12;
		double dVar13;
		float fVar14;
		double dVar15;
		double dStack_48;

		if (this.writer == null) goto LAB_02bd0764;
		Wardraft_Network_Items_NetWriter.Clear(this.writer);
		if (this.writer == null) goto LAB_02bd0764;
		Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)this._LocalHealth_k__BackingField);
		if (this.writer == null) goto LAB_02bd0764;
		Wardraft_Network_Items_NetWriter.Bool(this.writer,this._LocalDead_k__BackingField);
		if (this.writer == null) goto LAB_02bd0764;
		Wardraft_Network_Items_NetWriter.Int(this.writer,this._LocalKilledBy_k__BackingField);
		pWVar10 = this.writer;
		fVar14 = this._LocalProtectedUntil_k__BackingField;
		fVar12 = UnityEngine_Time.get_time();
		fVar14 = fVar14 - fVar12;
		if (fVar14 <= 0.0) {
			fVar14 = 0.0;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar15 = (double)(fVar14 * 1000.0);
		dVar13 = (double)func_0x05699b50(dVar15,&dStack_48);
		if (0.0 <= fVar14 * 1000.0) {
			if (dVar13 == 0.5) {
				dVar13 = 1.0;
				goto LAB_02bd0628;
			}
			dStack_48 = (double)(long)(dVar15 + 0.5);
		}
		else if (dVar13 == -0.5) {
			dVar13 = -1.0;
		LAB_02bd0628:
			if (((long)dStack_48 & 1U) != 0) {
				dStack_48 = dStack_48 + dVar13;
			}
		}
		else {
			dStack_48 = (double)(long)(dVar15 + -0.5);
		}
		iVar3 = -0x80000000;
		if (dStack_48 != INFINITY) {
			iVar3 = (int)dStack_48;
		}
		if (0xfffe < iVar3) {
			iVar3 = 0xffff;
		}
		if (pWVar10 != null) {
			pMVar6 = 0x0;
			Wardraft_Network_Items_NetWriter.UShort(pWVar10,(ushort)iVar3 & ((ushort)(iVar3 >> 0x1f) ^ 0xffff));
			iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
			x = Wardraft_Combat_CombatNetwork.FindPlayer(this,iVar3,pMVar6);
			pWVar10 = this.writer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			mask = 0;
			if (bVar2) {
				if (this._LocalDead_k__BackingField == false) {
					mask = 0;
				}
				else {
					if (x == null) goto LAB_02bd0764;
					mask = x._HeadMask_k__BackingField;
				}
			}
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_HeadGore.WriteMask(pWVar10,mask);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Int(this.writer,this._LocalLife_k__BackingField);
				if (this.writer != null) {
					pSVar5 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
					pMVar6 = 0xa6;
					bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,pMVar6);
					if (bVar2) {
						pWVar11 = this._Transport_k__BackingField;
						pWVar7 = pWVar11.klass;
						uVar1._0_1_ = (pWVar7._2).rank;
						uVar1._1_1_ = (pWVar7._2).minimumAlignment;
						uVar8 = (ulong)uVar1;
						if (uVar8 != 0) {
							piVar9 = &((pWVar7._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
									pVVar4 = pWVar7.vtable + (*piVar9 + 3);
									goto LAB_02bc4f08;
								}
								uVar8 = uVar8 - 1;
								piVar9 = piVar9 + 4;
							} while (uVar8 != 0);
						}
						pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
						(*pVVar4.methodPtr)(pWVar11,0xa6,pSVar5,target,pVVar4.method);
						this._MessagesSent_k__BackingField = this._MessagesSent_k__BackingField + 1;
					}
					return;
				}
			}
		}
		LAB_02bd0764:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_LocalLife()
	{
		return this._LocalLife_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LocalLife(int value)
	{
		this._LocalLife_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_HeartbeatRevives()
	{
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatNetwork._HeartbeatRevives_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_HeartbeatRevives(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		Wardraft_Combat_CombatNetwork._HeartbeatRevives_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_HeartbeatDeaths()
	{
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatNetwork._HeartbeatDeaths_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_HeartbeatDeaths(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		Wardraft_Combat_CombatNetwork._HeartbeatDeaths_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_EarlyRespawnsKept()
	{
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatNetwork._EarlyRespawnsKept_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_EarlyRespawnsKept(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		Wardraft_Combat_CombatNetwork._EarlyRespawnsKept_k__BackingField = value;
		return;
	}

	private void TickHeartbeat()
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		VirtualInvokeData *pVVar4;
		Wardraft_Combat_PlayerCombatState_o *x;
		System_Byte_array *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *pMVar6;
		Wardraft_Combat_ICombatTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Network_Items_NetWriter_o *pWVar10;
		Wardraft_Combat_ICombatTransport_o *pWVar11;
		ulonglong mask;
		float fVar12;
		double dVar13;
		float fVar14;
		double dVar15;
		double dStack_48;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_01;
		}
		if (((Wardraft_Combat_CombatNetwork.LegacyNoHeartbeat != false) || (bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method), !bVar2)) || (fVar12 = UnityEngine_Time.get_unscaledTime(), fVar12 < this.nextHeartbeat)) {
			return;
		}
		fVar12 = UnityEngine_Time.get_unscaledTime();
		this.nextHeartbeat = fVar12 + 4.0;
		if (this.writer == null) goto LAB_02bd0764;
		Wardraft_Network_Items_NetWriter.Clear(this.writer);
		if (this.writer == null) goto LAB_02bd0764;
		Wardraft_Network_Items_NetWriter.Byte(this.writer,(byte)this._LocalHealth_k__BackingField);
		if (this.writer == null) goto LAB_02bd0764;
		Wardraft_Network_Items_NetWriter.Bool(this.writer,this._LocalDead_k__BackingField);
		if (this.writer == null) goto LAB_02bd0764;
		Wardraft_Network_Items_NetWriter.Int(this.writer,this._LocalKilledBy_k__BackingField);
		pWVar10 = this.writer;
		fVar14 = this._LocalProtectedUntil_k__BackingField;
		fVar12 = UnityEngine_Time.get_time();
		fVar14 = fVar14 - fVar12;
		if (fVar14 <= 0.0) {
			fVar14 = 0.0;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar15 = (double)(fVar14 * 1000.0);
		dVar13 = (double)func_0x05699b50(dVar15,&dStack_48);
		if (0.0 <= fVar14 * 1000.0) {
			if (dVar13 == 0.5) {
				dVar13 = 1.0;
				goto LAB_02bd0628;
			}
			dStack_48 = (double)(long)(dVar15 + 0.5);
		}
		else if (dVar13 == -0.5) {
			dVar13 = -1.0;
		LAB_02bd0628:
			if (((long)dStack_48 & 1U) != 0) {
				dStack_48 = dStack_48 + dVar13;
			}
		}
		else {
			dStack_48 = (double)(long)(dVar15 + -0.5);
		}
		iVar3 = -0x80000000;
		if (dStack_48 != INFINITY) {
			iVar3 = (int)dStack_48;
		}
		if (0xfffe < iVar3) {
			iVar3 = 0xffff;
		}
		if (pWVar10 != null) {
			pMVar6 = 0x0;
			Wardraft_Network_Items_NetWriter.UShort(pWVar10,(ushort)iVar3 & ((ushort)(iVar3 >> 0x1f) ^ 0xffff));
			iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_00);
			x = Wardraft_Combat_CombatNetwork.FindPlayer(this,iVar3,pMVar6);
			pWVar10 = this.writer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			mask = 0;
			if (bVar2) {
				if (this._LocalDead_k__BackingField == false) {
					mask = 0;
				}
				else {
					if (x == null) goto LAB_02bd0764;
					mask = x._HeadMask_k__BackingField;
				}
			}
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_HeadGore.WriteMask(pWVar10,mask);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Int(this.writer,this._LocalLife_k__BackingField);
				if (this.writer != null) {
					pSVar5 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
					pMVar6 = 0xa6;
					bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,pMVar6);
					if (bVar2) {
						pWVar11 = this._Transport_k__BackingField;
						pWVar7 = pWVar11.klass;
						uVar1._0_1_ = (pWVar7._2).rank;
						uVar1._1_1_ = (pWVar7._2).minimumAlignment;
						uVar8 = (ulong)uVar1;
						if (uVar8 != 0) {
							piVar9 = &((pWVar7._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
									pVVar4 = pWVar7.vtable + (*piVar9 + 3);
									goto LAB_02bc4f08;
								}
								uVar8 = uVar8 - 1;
								piVar9 = piVar9 + 4;
							} while (uVar8 != 0);
						}
						pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
						(*pVVar4.methodPtr)(pWVar11,0xa6,pSVar5,0,pVVar4.method);
						this._MessagesSent_k__BackingField = this._MessagesSent_k__BackingField + 1;
					}
					return;
				}
			}
		}
		LAB_02bd0764:
		ThrowNullReferenceException();
	}

	private bool StaleLife(int actor, int life, out bool newer)
	{
		bool bVar1;
		int iStack_34;

		iStack_34 = 0;
		*newer = false;
		if (life < 1) {
			return false;
		}
		if (this.remoteLife != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.remoteLife,actor,&iStack_34,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
			if (bVar1) {
				if (life < iStack_34) {
					return true;
				}
				bVar1 = iStack_34 < life;
			}
			else {
				bVar1 = true;
			}
			*newer = bVar1;
			if (this.remoteLife != null) {
				System_Collections_Generic_Dictionary<int,_int>.set_Item(this.remoteLife,actor,life,  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
				return false;
			}
		}
		ThrowNullReferenceException();
	}

	private void ReadState(ref NetReader r, int sender)
	{
		int iVar1;
		byte bVar2;
		bool item2;
		bool bVar3;
		bool bVar4;
		ushort uVar5;
		int iVar6;
		uint uVar7;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		Il2CppObject *pIVar8;
		Il2CppObject *pIVar9;
		System_String_o *pSVar10;
		int life;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		System_String_o **ppSVar11;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar12;
		System_Collections_Generic_Dictionary_int__ValueTuple_int__bool__int__float__ulong__float___o *__this_01;
		MethodInfo *method_01;
		ulonglong headMask;
		float item6;
		float protection;
		System_ValueTuple_int__bool__int__float__ulong__float__o SStack_b0;
		System_ValueTuple_int__bool__int__float__ulong__float__o SStack_90;
		int iStack_58;
		bool abStack_54 [4];

		method_00 = (ulong)(uint)sender;
		abStack_54[0] = false;
		iStack_58 = 0;
		bVar2 = Wardraft_Network_Items_NetReader.Byte(r);
		item2 = Wardraft_Network_Items_NetReader.Bool(r);
		iVar6 = Wardraft_Network_Items_NetReader.Int(r);
		uVar5 = Wardraft_Network_Items_NetReader.UShort(r);
		bVar3 = Wardraft_Network_Items_NetReader.get_HasMore(r);
		headMask = 0;
		if (bVar3) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			headMask = Wardraft_Combat_Gore_HeadGore.ReadMask(r);
		}
		bVar3 = Wardraft_Network_Items_NetReader.get_HasMore(r);
		if (bVar3) {
			uVar7 = Wardraft_Network_Items_NetReader.Int(r);
			method_01 = (ulong)uVar7;
		}
		else {
			method_01 = 0x0;
		}
		if (r.failed != false) {
			return;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		protection = (float)uVar5 / 1000.0;
		if (Wardraft_Combat_CombatNetwork.LegacyNoHeartbeat == false) {
			if (this.remoteLife == null) goto LAB_02bd138c;
			bVar3 = System_Collections_Generic_Dictionary<int,_int>.ContainsKey(this.remoteLife,sender,  Method_System_Collections_Generic_Dictionary<int,_int>_ContainsKey__);
			life = (int)method_01;
			bVar4 = Wardraft_Combat_CombatNetwork.StaleLife(this,sender,life,abStack_54,in_x4);
			if (bVar4) {
				return;
			}
			__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,sender,method_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar4) {
				if (life < 1 || !bVar3) goto LAB_02bd0e88;
				if (item2) {
					if (__this_00 == null) goto LAB_02bd138c;
					if (__this_00._IsDead_k__BackingField == false) {
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Combat_CombatNetwork. _HeartbeatDeaths_k__BackingField;
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_CombatNetwork._HeartbeatDeaths_k__BackingField = iVar1 + 1;
						SStack_90.Item1 = sender;
						pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_90);
						SStack_b0.Item1 = life;
						pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_b0);
						pSVar10 = System_String.Format("[Combat] player {0} is dead (life {1}) but was shown alive here: death missed, applied.",pIVar8,pIVar9);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.LogWarning(pSVar10);
						Wardraft_Combat_PlayerCombatState.ApplyState(__this_00,(uint)bVar2,true,iVar6,protection,headMask);
					}
				}
				else {
					if (__this_00 == null) goto LAB_02bd138c;
					if (__this_00._IsDead_k__BackingField == false) {
						Wardraft_Combat_PlayerCombatState.SetHealth(__this_00,(uint)bVar2);
					}
					else if (abStack_54[0] == false) {
						if (__this_00._PredictedDead_k__BackingField == false) {
							if (this.sameLifeAliveBeats == null) goto LAB_02bd138c;
							System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.sameLifeAliveBeats,sender,&iStack_58,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
							iStack_58 = iStack_58 + 1;
							if (1 < iStack_58) {
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar6 = Wardraft_Combat_CombatNetwork. _HeartbeatRevives_k__BackingField;
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar12 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
								pWVar12._HeartbeatRevives_k__BackingField = iVar6 + 1;
								pWVar12.SameLifeRevives = pWVar12.SameLifeRevives + 1;
								SStack_90.Item1 = sender;
								pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_90);
								SStack_b0.Item1 = life;
								pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_b0);
								ppSVar11 = &"[Combat] player {0} is alive on the same life {1} (2 heartbeats) but was shown dead here: shown again.";
								goto LAB_02bd11a8;
							}
							if (this.sameLifeAliveBeats == null) goto LAB_02bd138c;
							System_Collections_Generic_Dictionary<int,_int>.set_Item(this.sameLifeAliveBeats,sender,iStack_58,  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
						}
					}
					else {
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar6 = Wardraft_Combat_CombatNetwork. _HeartbeatRevives_k__BackingField;
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_CombatNetwork._HeartbeatRevives_k__BackingField = iVar6 + 1;
						SStack_90.Item1 = sender;
						pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_90);
						SStack_b0.Item1 = life;
						pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_b0);
						ppSVar11 = &"[Combat] player {0} is alive (life {1}) but was shown dead here: respawn missed, shown again.";
		LAB_02bd11a8:
						pSVar10 = System_String.Format(*ppSVar11,pIVar8,pIVar9);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.LogWarning(pSVar10);
						Wardraft_Combat_PlayerCombatState.ApplyState(__this_00,(uint)bVar2,false,0,protection,0);
						if (this.sameLifeAliveBeats == null) goto LAB_02bd138c;
						System_Collections_Generic_Dictionary<int,_int>.Remove(this.sameLifeAliveBeats,sender,  Method_System_Collections_Generic_Dictionary<int,_int>_Remove__);
					}
					if (__this_00._IsDead_k__BackingField != false) {
						return;
					}
				}
				if (this.sameLifeAliveBeats != null) {
					System_Collections_Generic_Dictionary<int,_int>.Remove(this.sameLifeAliveBeats,sender,  Method_System_Collections_Generic_Dictionary<int,_int>_Remove__);
					return;
				}
				goto LAB_02bd138c;
			}
		}
		else {
			__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,sender,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar3) {
		LAB_02bd0e88:
				if (__this_00 != null) {
					Wardraft_Combat_PlayerCombatState.ApplyState(__this_00,(uint)bVar2,item2,iVar6,protection,headMask);
					return;
				}
				goto LAB_02bd138c;
			}
		}
		__this_01 = this.earlyStates;
		item6 = UnityEngine_Time.get_time();
		SStack_b0.Item3 = 0;
		SStack_b0.Item4 = 0.0;
		SStack_b0.Item1 = 0;
		SStack_b0.Item2 = false;
		SStack_b0._5_3_ = 0;
		SStack_b0.Item6 = 0.0;
		SStack_b0._28_4_ = 0;
		SStack_b0.Item5 = 0;
		System_ValueTuple<int,_bool,_int,_float,_ulong,_float>.ctor(&SStack_b0,(uint)bVar2,item2,iVar6,protection,headMask,item6,  Method_System_ValueTuple<int,_bool,_int,_float,_ulong,_float>__ctor__);
		if (__this_01 != null) {
			SStack_90.Item3 = SStack_b0.Item3;
			SStack_90.Item4 = SStack_b0.Item4;
			SStack_90.Item1 = SStack_b0.Item1;
			SStack_90.Item2 = SStack_b0.Item2;
			SStack_90._5_3_ = SStack_b0._5_3_;
			SStack_90.Item6 = SStack_b0.Item6;
			SStack_90._28_4_ = SStack_b0._28_4_;
			SStack_90.Item5 = SStack_b0.Item5;
			System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.set_Item(__this_01,sender,&SStack_90,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_set_Item__);
			return;
		}
		LAB_02bd138c:
		ThrowNullReferenceException();
	}

	public void DebugDamageLocal(int damage)
	{
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		MethodInfo *in_stack_ffffffffffffff98;

		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		localPos = pUVar2.zeroVector;
		if (cRam0000000005e09133 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09133 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			bVar1 = cRam0000000005e09062 == '\0';
		}
		else {
			bVar1 = false;
		}
		localNormal = pUVar2.forwardVector;
		if (bVar1) {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09062 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		Wardraft_Combat_CombatNetwork.ApplyLocalDamage(this,damage,0,0,1,localPos,localNormal,pUVar2.zeroVector,0,false, 0x0,false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0, in_stack_ffffffffffffff98);
		return;
	}

	[CompilerGenerated]
	public void add_Exploded(Action<ExplosionEvent> value)
	{
		System_Action_ExplosionEvent__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_ExplosionEvent__o *pSVar5;
		System_Action_ExplosionEvent__o *a;

		a = this.Exploded;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<ExplosionEvent>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<ExplosionEvent>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Exploded,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Exploded(Action<ExplosionEvent> value)
	{
		System_Action_ExplosionEvent__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_ExplosionEvent__o *pSVar5;
		System_Action_ExplosionEvent__o *source;

		source = this.Exploded;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<ExplosionEvent>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<ExplosionEvent>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Exploded,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_RemoteGrenadeArmed(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = this.RemoteGrenadeArmed;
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
			pSVar5 = func_0x025c3720(&this.RemoteGrenadeArmed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_RemoteGrenadeArmed(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = this.RemoteGrenadeArmed;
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
			pSVar5 = func_0x025c3720(&this.RemoteGrenadeArmed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_RemoteGrenadeFuse(Action<int, int, float> value)
	{
		System_Action_int__int__float__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__int__float__o *pSVar5;
		System_Action_int__int__float__o *a;

		a = this.RemoteGrenadeFuse;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int,_int,_float>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_int,_float>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.RemoteGrenadeFuse,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_RemoteGrenadeFuse(Action<int, int, float> value)
	{
		System_Action_int__int__float__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__int__float__o *pSVar5;
		System_Action_int__int__float__o *source;

		source = this.RemoteGrenadeFuse;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int,_int,_float>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int,_int,_float>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.RemoteGrenadeFuse,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public int get_ExplosionsSeen()
	{
		return this._ExplosionsSeen_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ExplosionsSeen(int value)
	{
		this._ExplosionsSeen_k__BackingField = value;
		return;
	}

	public void Explode(Vector3 position, int thrower, int itemId)
	{
		bool bVar1;
		System_Byte_array *payload;
		MethodInfo *in_x4;
		System_Action_ExplosionEvent__o *pSVar2;
		UnityEngine_Vector3_o v;
		float fStack_58;
		float fStack_54;
		float fStack_50;
		int iStack_4c;
		int iStack_48;
		undefined1 uStack_44;
		undefined2 uStack_43;
		undefined1 uStack_41;

		bVar1 = Wardraft_Combat_CombatNetwork.MarkExploded(this,itemId,(ulong)(uint)itemId);
		if (!bVar1) {
			return;
		}
		if (this.Grenades != null) {
			Wardraft_Combat_GrenadeLedger.NoteOwn(this.Grenades,itemId);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Clear(this.writer);
				if (this.writer != null) {
					v.z = position.z - (this._WorldOrigin_k__BackingField).z;
					v.y = position.y - (this._WorldOrigin_k__BackingField).y;
					v.x = position.x - (this._WorldOrigin_k__BackingField).x;
					Wardraft_Network_Items_NetWriter.Vector3(this.writer,v);
					if (this.writer != null) {
						Wardraft_Network_Items_NetWriter.Int(this.writer,thrower);
						if (this.writer != null) {
							Wardraft_Network_Items_NetWriter.ItemId(this.writer,itemId);
							if (this.writer != null) {
								payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
								Wardraft_Combat_CombatNetwork.Send(this,0xa7,payload,0,in_x4);
								this._ExplosionsSeen_k__BackingField = this._ExplosionsSeen_k__BackingField + 1;
								Wardraft_Combat_CombatNetwork.MarkExplosionSeen(this,true,payload);
								pSVar2 = this.Exploded;
								if (pSVar2 == null) {
									return;
								}
								uStack_44 = 1;
								uStack_43 = 0;
								uStack_41 = 0;
								fStack_58 = position.x;
								fStack_54 = position.y;
								fStack_50 = position.z;
								iStack_4c = thrower;
								iStack_48 = itemId;
								(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,&fStack_58,pSVar2.method);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private bool MarkExploded(int itemId)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_int__o *__this_00;
		System_Int32_array *pSVar5;
		float value;
		undefined1 auStack_a0 [32];
		undefined1 auStack_80 [16];
		undefined8 uStack_70;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		Il2CppObject *pIStack_48;
		float fStack_24;

		fStack_24 = 0.0;
		auStack_80._0_8_ = 0x0;
		auStack_80._8_4_ = 0;
		auStack_80._12_4_ = 0;
		uStack_58._0_4_ = 0;
		uStack_58._4_4_ = 0;
		pSStack_60 = 0x0;
		pIStack_48 = 0x0;
		uStack_50 = 0x0;
		uStack_70._0_4_ = 0;
		uStack_70._4_4_ = 0;
		if (itemId < 1) {
			return true;
		}
		value = UnityEngine_Time.get_time();
		if (this.explodedAt != null) {
			bVar3 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.explodedAt,itemId,&fStack_24,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
			if ((bVar3) && (value - fStack_24 < 10.0)) {
				return false;
			}
			if (this.explodedAt != null) {
				System_Collections_Generic_Dictionary<int,_float>.set_Item(this.explodedAt,itemId,value,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
				if (this.explodedAt != null) {
					iVar4 = System_Collections_Generic_Dictionary<int,_float>.get_Count(this.explodedAt,  Method_System_Collections_Generic_Dictionary<int,_float>_get_Count__);
					if (iVar4 < 0x21) {
						return true;
					}
					__this_00 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
					System_Collections_Generic_List<int>.ctor(__this_00, Method_System_Collections_Generic_List<int>__ctor__);
					if (this.explodedAt != null) {
						System_Collections_Generic_Dictionary<int,_float>.GetEnumerator(auStack_a0, this.explodedAt,  Method_System_Collections_Generic_Dictionary<int,_float>_GetEnumerator__);
						uStack_58._0_4_ = auStack_a0._8_4_;
						uStack_58._4_4_ = auStack_a0._12_4_;
						pSStack_60 = auStack_a0._0_8_;
						pIStack_48 = auStack_a0._24_8_;
						uStack_50 = auStack_a0._16_8_;
						while (bVar3 = System_Collections_Generic_Dictionary_Enumerator<int,_float>.MoveNext(&pSStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_float>_MoveNext__), pMVar2 = Method_System_Collections_Generic_List<int>_Add__, bVar3) {
							if (10.0 < value - uStack_50._4_4_) {
								pSVar5 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar5.Length) {
									__this_00._size = uVar1 + 1;
									pSVar5[(int)uVar1] = (int)uStack_50;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,(int)uStack_50, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
						System_Collections_Generic_Dictionary_Enumerator<int,_float>.Dispose(&pSStack_60, Method_System_Collections_Generic_Dictionary_Enumerator<int,_float>_Dispose__);
						if (__this_00 != null) {
							System_Collections_Generic_List<int>.GetEnumerator(auStack_a0,__this_00,  Method_System_Collections_Generic_List<int>_GetEnumerator__);
							auStack_80._8_8_ = auStack_a0._8_8_;
							auStack_80._0_8_ = auStack_a0._0_8_;
							uStack_70 = auStack_a0._16_8_;
							while( true ) {
								bVar3 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_80,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__);
								if (!bVar3) {
									System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_80,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
									return true;
								}
								if (this.explodedAt == null) break;
								System_Collections_Generic_Dictionary<int,_float>.Remove(this.explodedAt,(int)uStack_70,  Method_System_Collections_Generic_Dictionary<int,_float>_Remove__);
							}
							ThrowNullReferenceException();
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool HasExploded(int itemId)
	{
		bool bVar1;
		float fVar2;
		float fStack_24;

		fStack_24 = 0.0;
		if (0 < itemId) {
			bVar1 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.explodedAt,itemId,&fStack_24,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
			if (bVar1) {
				fVar2 = UnityEngine_Time.get_time();
				return fVar2 - fStack_24 < 10.0;
			}
		}
		return false;
	}

	public void SendGrenadeArmed(int itemId)
	{
		ushort uVar1;
		bool bVar2;
		VirtualInvokeData *pVVar3;
		System_Byte_array *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Combat_ICombatTransport_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Combat_ICombatTransport_o *pWVar8;

		if (this.writer != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.writer);
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.ItemId(this.writer,itemId);
				if (this.writer != null) {
					pSVar4 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
					method_00 = 0xa8;
					bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method_00);
					if (bVar2) {
						pWVar8 = this._Transport_k__BackingField;
						pWVar5 = pWVar8.klass;
						uVar1._0_1_ = (pWVar5._2).rank;
						uVar1._1_1_ = (pWVar5._2).minimumAlignment;
						uVar6 = (ulong)uVar1;
						if (uVar6 != 0) {
							piVar7 = &((pWVar5._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
									pVVar3 = pWVar5.vtable + (*piVar7 + 3);
									goto LAB_02bc4f08;
								}
								uVar6 = uVar6 - 1;
								piVar7 = piVar7 + 4;
							} while (uVar6 != 0);
						}
						pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
						(*pVVar3.methodPtr)(pWVar8,0xa8,pSVar4,0,pVVar3.method);
						this._MessagesSent_k__BackingField = this._MessagesSent_k__BackingField + 1;
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void SendGrenadeFuse(int itemId, float secondsLeft)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		VirtualInvokeData *pVVar4;
		System_Byte_array *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Combat_ICombatTransport_c *pWVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		Wardraft_Combat_ICombatTransport_o *pWVar9;
		double dVar10;
		double dVar11;
		double dStack_38;

		if (this.writer == null) goto LAB_02bd3d88;
		Wardraft_Network_Items_NetWriter.Clear(this.writer);
		if (this.writer == null) goto LAB_02bd3d88;
		Wardraft_Network_Items_NetWriter.ItemId(this.writer,itemId);
		__this_00 = this.writer;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar11 = (double)(secondsLeft * 1000.0);
		dVar10 = (double)func_0x05699b50(dVar11,&dStack_38);
		if (0.0 <= secondsLeft * 1000.0) {
			if (dVar10 == 0.5) {
				dVar10 = 1.0;
				goto LAB_02bd3cf4;
			}
			dStack_38 = (double)(long)(dVar11 + 0.5);
		}
		else if (dVar10 == -0.5) {
			dVar10 = -1.0;
		LAB_02bd3cf4:
			if (((long)dStack_38 & 1U) != 0) {
				dStack_38 = dStack_38 + dVar10;
			}
		}
		else {
			dStack_38 = (double)(long)(dVar11 + -0.5);
		}
		iVar1 = -0x80000000;
		if (dStack_38 != INFINITY) {
			iVar1 = (int)dStack_38;
		}
		if (0xfffe < iVar1) {
			iVar1 = 0xffff;
		}
		if (__this_00 != null) {
			Wardraft_Network_Items_NetWriter.UShort(__this_00,(ushort)iVar1 & ((ushort)(iVar1 >> 0x1f) ^ 0xffff));
			if (this.writer != null) {
				pSVar5 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
				method_00 = 0xa9;
				bVar3 = Wardraft_Combat_CombatNetwork.get_Online(this,method_00);
				if (bVar3) {
					pWVar9 = this._Transport_k__BackingField;
					pWVar6 = pWVar9.klass;
					uVar2._0_1_ = (pWVar6._2).rank;
					uVar2._1_1_ = (pWVar6._2).minimumAlignment;
					uVar7 = (ulong)uVar2;
					if (uVar7 != 0) {
						piVar8 = &((pWVar6._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
								pVVar4 = pWVar6.vtable + (*piVar8 + 3);
								goto LAB_02bc4f08;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
					(*pVVar4.methodPtr)(pWVar9,0xa9,pSVar5,0,pVVar4.method);
					this._MessagesSent_k__BackingField = this._MessagesSent_k__BackingField + 1;
				}
				return;
			}
		}
		LAB_02bd3d88:
		ThrowNullReferenceException();
	}

	private void ReadExplosion(ref NetReader r, int sender)
	{
		bool bVar1;
		int thrower;
		uint itemId;
		System_String_o *pSVar2;
		int key;
		MethodInfo *method_00;
		System_Action_ExplosionEvent__o *pSVar3;
		MethodInfo *method_01;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		float fStack_78;
		float fStack_74;
		float fStack_70;
		int iStack_6c;
		uint uStack_68;
		undefined1 uStack_64;
		undefined2 uStack_63;
		undefined1 uStack_61;
		float fStack_24;

		method_00 = (ulong)(uint)sender;
		UVar7 = Wardraft_Network_Items_NetReader.Vector3(r);
		fVar4 = (this._WorldOrigin_k__BackingField).x;
		fVar5 = (this._WorldOrigin_k__BackingField).y;
		fVar6 = (this._WorldOrigin_k__BackingField).z;
		thrower = Wardraft_Network_Items_NetReader.Int(r);
		itemId = Wardraft_Network_Items_NetReader.ItemId(r);
		if (r.failed != false) {
			return;
		}
		fVar4 = UVar7.x + fVar4;
		fVar5 = UVar7.y + fVar5;
		fVar6 = UVar7.z + fVar6;
		method_01 = (ulong)itemId;
		UVar7.y = fVar5;
		UVar7.x = fVar4;
		UVar7.z = fVar6;
		pSVar2 = Wardraft_Combat_CombatNetwork.ImplausibleExplosion(this,UVar7,thrower,method_00);
		key = thrower;
		if (pSVar2 == null) {
			bVar1 = Wardraft_Combat_CombatNetwork.MarkExploded(this,itemId,method_00);
			if (!bVar1) {
				return;
			}
			pSVar2 = Wardraft_Combat_CombatNetwork.GrenadeRefused(this,sender,itemId,method);
			key = sender;
			if (pSVar2 == null) {
				this._ExplosionsSeen_k__BackingField = this._ExplosionsSeen_k__BackingField + 1;
				Wardraft_Combat_CombatNetwork.MarkExplosionSeen(this,false,method_01);
				pSVar3 = this.Exploded;
				if (pSVar3 == null) {
					return;
				}
				uStack_64 = 0;
				uStack_63 = 0;
				uStack_61 = 0;
				fStack_78 = fVar4;
				fStack_74 = fVar5;
				fStack_70 = fVar6;
				iStack_6c = thrower;
				uStack_68 = itemId;
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,&fStack_78,pSVar3.method);
				return;
			}
		}
		fStack_24 = 0.0;
		this._ImplausibleCount_k__BackingField = this._ImplausibleCount_k__BackingField + 1;
		fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
		if (this.implausibleLogAt != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.implausibleLogAt,key,&fStack_24,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
			if ((!bVar1) || (5.0 <= fVar4 - fStack_24)) {
				if (this.implausibleLogAt == null) goto LAB_02bd1c98;
				System_Collections_Generic_Dictionary<int,_float>.set_Item(this.implausibleLogAt,key,fVar4,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
			}
			return;
		}
		LAB_02bd1c98:
		ThrowNullReferenceException();
	}

	private void ReadGrenadeArmed(ref NetReader r, int sender)
	{
		int iVar1;
		System_Action_int__o *pSVar2;

		iVar1 = Wardraft_Network_Items_NetReader.ItemId(r);
		if ((r.failed == false) && (pSVar2 = this.RemoteGrenadeArmed, pSVar2 != null)) {
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,iVar1,pSVar2.method);
			return;
		}
		return;
	}

	private void ReadGrenadeFuse(ref NetReader r, int sender)
	{
		ushort uVar1;
		int id;
		System_Action_int__int__float__o *pSVar2;

		id = Wardraft_Network_Items_NetReader.ItemId(r);
		uVar1 = Wardraft_Network_Items_NetReader.UShort(r);
		if (r.failed == false) {
			Wardraft_Combat_GrenadeLedger.NoteFuse(this.Grenades,id,sender);
			pSVar2 = this.RemoteGrenadeFuse;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl) ((float)uVar1 / 1000.0,pSVar2.method_code,id,sender,pSVar2.method);
				return;
			}
		}
		return;
	}

	[CompilerGenerated]
	public int get_CorpseHitsSent()
	{
		return this._CorpseHitsSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CorpseHitsSent(int value)
	{
		this._CorpseHitsSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_CorpseHitsReceived()
	{
		return this._CorpseHitsReceived_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CorpseHitsReceived(int value)
	{
		this._CorpseHitsReceived_k__BackingField = value;
		return;
	}

	public void ReportCorpseHit(PlayerCombatState owner, in GoreHit gore, Vector3 at)
	{
		bool bVar1;
		ulonglong mask;
		System_Byte_array *payload;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetWriter_o *w;
		ulonglong uVar2;
		Wardraft_Combat_Gore_GoreHit_o WStack_58;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(owner,null);
		if (!bVar1) {
			if (owner == null) {
		LAB_02bd4460:
				ThrowNullReferenceException();
			}
			if (owner._IsDead_k__BackingField != false) {
				WStack_58 = *gore;
				bVar1 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_58);
				if (bVar1) {
					uVar2 = owner._HeadMask_k__BackingField;
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					mask = Wardraft_Combat_Gore_GoreSystem.Apply(owner,gore,-1,true);
					if (mask == uVar2) {
						Wardraft_Audio_GoreAudio.PlayCorpseHit(at);
					}
					this._CorpseHitsSent_k__BackingField = this._CorpseHitsSent_k__BackingField + 1;
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_Gore_GoreSystem.CorpseHitsSent = Wardraft_Combat_Gore_GoreSystem.CorpseHitsSent + 1;
					if (this.writer != null) {
						Wardraft_Network_Items_NetWriter.Clear(this.writer);
						if (this.writer != null) {
							Wardraft_Network_Items_NetWriter.Int(this.writer,owner._Actor_k__BackingField);
							w = this.writer;
							if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Combat_Gore_HeadGore.WriteMask(w,mask);
							WStack_58 = *gore;
							Wardraft_Combat_Gore_GoreHit.Write(&WStack_58,this.writer);
							if (this.writer != null) {
								payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
								Wardraft_Combat_CombatNetwork.Send(this,0xd4,payload,0,method_00);
								return;
							}
						}
					}
					goto LAB_02bd4460;
				}
			}
		}
		return;
	}

	public void ReportCorpseHit(PlayerCombatState owner, in GoreHit gore, Vector3 at, bool react)
	{
		bool bVar1;
		ulonglong mask;
		System_Byte_array *payload;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetWriter_o *w;
		ulonglong uVar2;
		Wardraft_Combat_Gore_GoreHit_o WStack_58;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(owner,null);
		if (!bVar1) {
			if (owner == null) {
		LAB_02bd4460:
				ThrowNullReferenceException();
			}
			if (owner._IsDead_k__BackingField != false) {
				WStack_58 = *gore;
				bVar1 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_58);
				if (bVar1) {
					uVar2 = owner._HeadMask_k__BackingField;
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					mask = Wardraft_Combat_Gore_GoreSystem.Apply(owner,gore,-1,true);
					if ((mask == uVar2) && (Wardraft_Audio_GoreAudio.PlayCorpseHit(at), react)) {
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Gore_GoreSystem.CorpseHitReaction(owner,gore,at);
					}
					this._CorpseHitsSent_k__BackingField = this._CorpseHitsSent_k__BackingField + 1;
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_Gore_GoreSystem.CorpseHitsSent = Wardraft_Combat_Gore_GoreSystem.CorpseHitsSent + 1;
					if (this.writer != null) {
						Wardraft_Network_Items_NetWriter.Clear(this.writer);
						if (this.writer != null) {
							Wardraft_Network_Items_NetWriter.Int(this.writer,owner._Actor_k__BackingField);
							w = this.writer;
							if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Combat_Gore_HeadGore.WriteMask(w,mask);
							WStack_58 = *gore;
							Wardraft_Combat_Gore_GoreHit.Write(&WStack_58,this.writer);
							if (this.writer != null) {
								payload = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
								Wardraft_Combat_CombatNetwork.Send(this,0xd4,payload,0,method_00);
								return;
							}
						}
					}
					goto LAB_02bd4460;
				}
			}
		}
		return;
	}

	private void ReadCorpseHit(ref NetReader r, int sender)
	{
		Wardraft_Combat_Gore_GoreSystem_c *pWVar1;
		bool bVar2;
		int actor;
		ulonglong uVar3;
		Wardraft_Combat_PlayerCombatState_o *p;
		MethodInfo *method_00;
		ulonglong uVar4;
		Wardraft_Combat_CorpseView_o *pWVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Combat_PlayerHitboxes_o *x;
		UnityEngine_Vector3_o at;
		Wardraft_Combat_Gore_GoreHit_o WStack_38;

		method_00 = (ulong)(uint)sender;
		actor = Wardraft_Network_Items_NetReader.Int(r);
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
		}
		uVar3 = Wardraft_Combat_Gore_HeadGore.ReadMask(r);
		WStack_38 = Wardraft_Combat_Gore_GoreHit.Read(r);
		if (r.failed == false) {
			p = Wardraft_Combat_CombatNetwork.FindPlayer(this,actor,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(p,null);
			if (bVar2) {
				return;
			}
			this._CorpseHitsReceived_k__BackingField = this._CorpseHitsReceived_k__BackingField + 1;
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = Wardraft_Combat_Gore_GoreSystem_TypeInfo;
			Wardraft_Combat_Gore_GoreSystem.CorpseHitsReceived = Wardraft_Combat_Gore_GoreSystem.CorpseHitsReceived + 1;
			if (p == null) goto LAB_02bd0c44;
			if (p._IsDead_k__BackingField == false) {
				return;
			}
			uVar4 = p._HeadMask_k__BackingField;
			if ((pWVar1._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar3 = Wardraft_Combat_Gore_GoreSystem.Apply(p,&WStack_38,uVar3,true);
			if (uVar3 != uVar4) {
				return;
			}
			pWVar5 = p.corpse;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
			pUVar6 = 0x0;
			if (bVar2) {
				if (p.corpse == null) goto LAB_02bd0c44;
				if (p.corpse.active == false) {
					pUVar6 = 0x0;
				}
				else {
					x = p.hitboxes;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					pUVar6 = 0x0;
					if (bVar2) {
						if (p.hitboxes == null) goto LAB_02bd0c44;
						pWVar5 = p.corpse;
						pUVar6 = Wardraft_Combat_PlayerHitboxes.Bone(p.hitboxes,0);
						if (pWVar5 == null) goto LAB_02bd0c44;
						pUVar6 = Wardraft_Combat_CorpseView.MapBone(pWVar5,pUVar6);
					}
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (!bVar2) {
				pUVar6 = UnityEngine_Component.get_transform(p);
			}
			if (pUVar6 == null) {
		LAB_02bd0c44:
				ThrowNullReferenceException();
			}
			at = UnityEngine_Transform.get_position(pUVar6);
			Wardraft_Audio_GoreAudio.PlayCorpseHit(at);
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreSystem.CorpseHitReaction(p,&WStack_38);
		}
		return;
	}

	[CompilerGenerated]
	public int get_HeadRestsSent()
	{
		return this._HeadRestsSent_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HeadRestsSent(int value)
	{
		this._HeadRestsSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_HeadRestsApplied()
	{
		return this._HeadRestsApplied_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HeadRestsApplied(int value)
	{
		this._HeadRestsApplied_k__BackingField = value;
		return;
	}

	private void WriteHeadRest(CorpseView c)
	{
		UnityEngine_Quaternion_o q;
		bool bVar1;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_00;
		undefined4 uVar2;
		undefined4 uVar3;
		UnityEngine_Vector3_o v;
		UnityEngine_Quaternion_o UStack_50;
		UnityEngine_Vector3_o UStack_40;

		UStack_40.z = 0.0;
		UStack_50.z = 0.0;
		UStack_50.w = 0.0;
		UStack_40.x = 0.0;
		UStack_40.y = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(c,null);
		__this_00 = 0x0;
		if (bVar1) {
			if (c == null) goto LAB_02bc4e5c;
			__this_00 =  UnityEngine_Component.GetComponent<object>(c,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar1) {
			return;
		}
		if (__this_00 != null) {
			bVar1 = Wardraft_Combat_Gore_GoreHeadView.TryGetRestPose(__this_00,&UStack_40,&UStack_50);
			if (!bVar1) {
				return;
			}
			if (this.writer != null) {
				Wardraft_Network_Items_NetWriter.Byte(this.writer,0xa4);
				if (this.writer != null) {
					uVar2 = (this._WorldOrigin_k__BackingField).x;
					uVar3 = (this._WorldOrigin_k__BackingField).y;
					v.z = UStack_40.z - (this._WorldOrigin_k__BackingField).z;
					v.x = UStack_40.x - (float)uVar2;
					v.y = UStack_40.y - (float)uVar3;
					Wardraft_Network_Items_NetWriter.Vector3(this.writer,v);
					if (this.writer != null) {
						q.z = UStack_50.z;
						q.w = UStack_50.w;
						q.x = UStack_50.x;
						q.y = UStack_50.y;
						Wardraft_Network_Items_NetWriter.Rotation(this.writer,q);
						this._HeadRestsSent_k__BackingField = this._HeadRestsSent_k__BackingField + 1;
						return;
					}
				}
			}
		}
		LAB_02bc4e5c:
		ThrowNullReferenceException();
	}

	private void ReadHeadRest(ref NetReader r, int sender)
	{
		bool bVar1;
		byte bVar2;
		System_Collections_Generic_Dictionary_int__CombatNetwork_PendingHeadRest__o *__this_00;
		undefined4 uVar3;
		undefined4 uVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Quaternion_o UVar7;
		Wardraft_Combat_CombatNetwork_PendingHeadRest_o WStack_80;

		bVar1 = Wardraft_Network_Items_NetReader.get_HasMore(r);
		if (((bVar1) && (bVar2 = Wardraft_Network_Items_NetReader.Byte(r), bVar2 == 0xa4)) && (r.failed == false)) {
			UVar6 = Wardraft_Network_Items_NetReader.Vector3(r);
			uVar3 = (this._WorldOrigin_k__BackingField).x;
			uVar4 = (this._WorldOrigin_k__BackingField).y;
			fVar5 = (this._WorldOrigin_k__BackingField).z;
			UVar7 = Wardraft_Network_Items_NetReader.Rotation(r);
			WStack_80.q.w = UVar7.w;
			WStack_80.q.z = UVar7.z;
			WStack_80.q.y = UVar7.y;
			WStack_80.q.x = UVar7.x;
			if (r.failed == false) {
				__this_00 = this.pendingHeadRest;
				WStack_80.at = UnityEngine_Time.get_time();
				WStack_80.p.z = UVar6.z + fVar5;
				WStack_80.p.x = UVar6.x + (float)uVar3;
				WStack_80.p.y = UVar6.y + (float)uVar4;
				System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingHeadRest>.set_Item(__this_00,sender,&WStack_80,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingHeadRest>_set_Item__);
			}
		}
		return;
	}

	private void TickHeadRest()
	{
		uint uVar1;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		MethodInfo *pMVar2;
		undefined4 item;
		float fVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Combat_PlayerCombatState_o *x;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_00;
		UnityEngine_Object_o *x_00;
		MethodInfo *in_x2;
		System_Int32_array *pSVar6;
		System_Collections_Generic_List_int__o *__this_01;
		Wardraft_Combat_CorpseView_o *x_01;
		float fVar7;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_138;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined1 auStack_100 [16];
		undefined8 uStack_f0;
		undefined1 auStack_e0 [20];
		undefined4 uStack_cc;
		Il2CppObject *pIStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;

		uStack_b0 = 0;
		auStack_100._0_8_ = 0x0;
		auStack_100._8_4_ = 0;
		auStack_100._12_4_ = 0;
		pIStack_c8 = 0x0;
		auStack_e0._16_4_ = 0;
		uStack_cc = 0.0;
		uStack_b8 = 0;
		uStack_c0._0_4_ = 0;
		uStack_c0._4_4_ = 0;
		auStack_e0._8_4_ = 0;
		auStack_e0._12_4_ = 0;
		auStack_e0._0_8_ = 0x0;
		uStack_f0._0_4_ = 0;
		uStack_f0._4_4_ = 0;
		if (this.pendingHeadRest != null) {
			iVar5 = System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingHeadRest>.get_Count(this.pendingHeadRest,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingHeadRest>_get_Count__);
			if (iVar5 != 0) {
				if (this.pendingHeadRest == null) goto LAB_02bc4b94;
				System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingHeadRest>.GetEnumerator(&SStack_138,this.pendingHeadRest,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingHeadRest>_GetEnumerator__);
				__this_01 = 0x0;
				auStack_e0._8_4_ = SStack_138._version;
				auStack_e0._12_4_ = SStack_138._index;
				auStack_e0._0_8_ = SStack_138._dictionary;
				pIStack_c8 = SStack_138._current.value;
				auStack_e0._16_4_ = SUB84(SStack_138._current.key,0);
				uStack_cc = (float)((ulong)SStack_138._current.key >> 0x20);
				uStack_b8 = uStack_110;
				uStack_c0._0_4_ = SStack_138._getEnumeratorRetType;
				uStack_c0._4_4_ = SStack_138._36_4_;
				uStack_b0 = uStack_108;
				while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingHeadRest>.MoveNext( auStack_e0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingHeadRest>_MoveNext__), item = auStack_e0._16_4_, bVar4) {
					position._4_8_ = pIStack_c8;
					position.x = uStack_cc;
					rotation.z = (float)(undefined4)uStack_b8;
					rotation.w = (float)uStack_b8._4_4_;
					rotation.x = (float)(int)uStack_c0;
					rotation.y = (float)uStack_c0._4_4_;
					fVar3 = (float)uStack_b0;
					fVar7 = UnityEngine_Time.get_time();
					if (20.0 < fVar7 - fVar3) {
						if (__this_01 == null) {
							__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
							System_Collections_Generic_List<int>.ctor(__this_01, Method_System_Collections_Generic_List<int>__ctor__);
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar6 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						uVar1 = __this_01._size;
						if (uVar1 < (uint)pSVar6.Length) goto LAB_02bc4a98;
						in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<int>.AddWithResize(__this_01,item,in_x2);
					}
					else {
						x = Wardraft_Combat_CombatNetwork.FindPlayer(this,item,in_x2);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar4) {
							x_01 = x.corpse;
						}
						else {
							x_01 = 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(x_01,null);
						if (bVar4) {
							__this_00 =  UnityEngine_Component.GetComponent<object>(x_01,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
						}
						else {
							__this_00 = 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x2 = 0x0;
						bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
						if (!bVar4) {
							x_00 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(__this_00);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							in_x2 = 0x0;
							bVar4 = UnityEngine_Object.op_Equality(x_00,null);
							if ((!bVar4) && (__this_00.flying == false)) {
								bVar4 = Wardraft_Combat_Gore_GoreHeadView.ApplyRestPose(__this_00,position,rotation);
								if (bVar4) {
									this._HeadRestsApplied_k__BackingField = this._HeadRestsApplied_k__BackingField + 1;
								}
								if (__this_01 == null) {
									__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
									System_Collections_Generic_List<int>.ctor(__this_01, Method_System_Collections_Generic_List<int>__ctor__);
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar6 = __this_01._items;
								__this_01._version = __this_01._version + 1;
								uVar1 = __this_01._size;
								if (uVar1 < (uint)pSVar6.Length) {
		LAB_02bc4a98:
									__this_01._size = uVar1 + 1;
									pSVar6[(int)uVar1] = item;
								}
								else {
									in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<int>.AddWithResize(__this_01,item,in_x2);
								}
							}
						}
					}
				}
				System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingHeadRest>.Dispose(auStack_e0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_PendingHeadRest>_Dispose__);
				if (__this_01 != null) {
					System_Collections_Generic_List<int>.GetEnumerator(&SStack_138,__this_01, Method_System_Collections_Generic_List<int>_GetEnumerator__);
					auStack_100._8_4_ = SStack_138._version;
					auStack_100._12_4_ = SStack_138._index;
					auStack_100._0_8_ = SStack_138._dictionary;
					uStack_f0 = SStack_138._current.key;
					while (bVar4 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_100,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar4) {
						System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingHeadRest>.Remove(this.pendingHeadRest,(int)uStack_f0,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_PendingHeadRest>_Remove__);
					}
					System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_100,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
				}
			}
			return;
		}
		LAB_02bc4b94:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public void add_LeaverBodyGone(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *a;

		a = this.LeaverBodyGone;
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
			pSVar5 = func_0x025c3720(&this.LeaverBodyGone,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_LeaverBodyGone(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *source;

		source = this.LeaverBodyGone;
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
			pSVar5 = func_0x025c3720(&this.LeaverBodyGone,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public int get_LeaverBodiesMade()
	{
		return this._LeaverBodiesMade_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LeaverBodiesMade(int value)
	{
		this._LeaverBodiesMade_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_LeaverKills()
	{
		return this._LeaverKills_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LeaverKills(int value)
	{
		this._LeaverKills_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_LeaverVanished()
	{
		return this._LeaverVanished_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LeaverVanished(int value)
	{
		this._LeaverVanished_k__BackingField = value;
		return;
	}

	private static int NowShared()
	{
		int iVar1;
		System_Func_int__o *pSVar2;
		float fVar3;
		double dVar4;
		double dVar5;
		double dStack_18;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_Combat_CombatNetwork.SharedNowMs;
		if (pSVar2 != null) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar2 = Wardraft_Combat_CombatNetwork.SharedNowMs;
			}
			iVar1 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			return iVar1;
		}
		fVar3 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)(fVar3 * 1000.0);
		dVar4 = (double)func_0x05699b50(dVar5,&dStack_18);
		if (0.0 <= fVar3 * 1000.0) {
			if (dVar4 != 0.5) {
				dStack_18 = (double)(long)(dVar5 + 0.5);
				goto LAB_02bd4764;
			}
			dVar4 = 1.0;
		}
		else {
			if (dVar4 != -0.5) {
				dStack_18 = (double)(long)(dVar5 + -0.5);
				goto LAB_02bd4764;
			}
			dVar4 = -1.0;
		}
		if (((long)dStack_18 & 1U) != 0) {
			dStack_18 = dStack_18 + dVar4;
		}
		LAB_02bd4764:
		iVar1 = -0x80000000;
		if (dStack_18 != INFINITY) {
			iVar1 = (int)dStack_18;
		}
		return iVar1;
	}

	private bool get_IsLeaverAuthority()
	{
		undefined1 uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Func_bool__o *pSVar3;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		pSVar3 = Wardraft_Combat_CombatNetwork.LeaverAuthority;
		if (pSVar3 != null) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar3 = Wardraft_Combat_CombatNetwork.LeaverAuthority;
			}
			uVar1 = (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
			return (bool)uVar1;
		}
		bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method);
		return (bool)(~bVar2 & 1);
	}

	public bool HasLeaverBody(int actor)
	{
		bool bVar1;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if (this.bodies != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.bodies,actor, &pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_TryGetValue__);
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_02bd48c0;
				bVar1 = *(char *)&pIStack_28[4].monitor == '\0';
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		LAB_02bd48c0:
		ThrowNullReferenceException();
	}

	public int get_LeaverBodyCount()
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		int iVar2;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_38;

		SStack_38._dictionary = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._currentValue = 0x0;
		if ((this.bodies != null) && (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values(this.bodies,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_get_Values__), __this_00 != null)) {
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_38,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_CombatNetwork_Body>_GetEnumerator__);
			iVar2 = 0;
			while( true ) {
				bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_CombatNetwork_Body>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_38,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_CombatNetwork_Body>_Dispose__);
					return iVar2;
				}
				if (SStack_38._currentValue == null) break;
				iVar2 = iVar2 + (*(byte *)&SStack_38._currentValue[4].monitor ^ 1);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public static bool InFight(in LeaveSnapshot s, int nowMs)
	{
		return s.fightUntilMs != 0 && 0 < s.fightUntilMs - nowMs;
	}

	public bool OnRemotePlayerGone(PlayerCombatState p, LeaveSnapshot s)
	{
		int iVar1;
		System_String_o *format;
		bool bVar2;
		byte bVar3;
		int iVar4;
		Wardraft_Combat_CombatNetwork_c *method_00;
		System_Object_array *args;
		Il2CppObject *pIVar5;
		long lVar6;
		System_String_array *values;
		ulong uVar7;
		Wardraft_Combat_CombatNetwork_Body_o *__this_00;
		undefined8 uVar8;
		MethodInfo *method_01;
		System_Func_string__int__bool__o *pSVar9;
		System_Func_bool__o *pSVar10;
		System_String_o *pSVar11;
		double dVar12;
		double dVar13;
		int iStack_8c;
		byte abStack_88 [4];
		undefined1 auStack_84 [4];
		undefined1 auStack_80 [4];
		float fStack_7c;
		undefined1 auStack_78 [4];
		float fStack_74;
		int iStack_68;
		undefined4 uStack_64;

		fStack_74 = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(p,null);
		if (bVar2) {
			return false;
		}
		if (p == null) {
		LAB_02bd5304:
			ThrowNullReferenceException();
		}
		if (p._IsLocal_k__BackingField != false) {
			return false;
		}
		bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method_01);
		if (!bVar2) {
			return false;
		}
		method_00 = Wardraft_Combat_CombatNetwork_TypeInfo;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar4 = Wardraft_Combat_CombatNetwork.NowShared(method_00);
		pSVar10 = Wardraft_Combat_CombatNetwork.LeaverBodiesAllowed;
		if (pSVar10 == null) {
			bVar3 = 1;
		}
		else {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
				pSVar10 = Wardraft_Combat_CombatNetwork.LeaverBodiesAllowed;
				if (pSVar10 == null) goto LAB_02bd5304;
			}
			bVar3 = (*(code *)pSVar10.invoke_impl)(pSVar10.method_code,pSVar10.method);
			bVar3 = bVar3 & 1;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
		}
		iVar1 = s.fightUntilMs;
		args = func_0x02600adc(object___TypeInfo,9);
		iStack_68 = p._Actor_k__BackingField;
		pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_68);
		if (args == null) goto LAB_02bd5304;
		if ((pIVar5 == null) || (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 != 0)) {
			if ((int)args.Length == 0) goto LAB_02bd5300;
			args[0] = pIVar5;
			func_0x026009b8(args.m_Items,pIVar5);
			pSVar11 = s.name;
			if ((pSVar11 != null) && (lVar6 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bd5308;
			if ((uint)args.Length < 2) goto LAB_02bd5300;
			args[1] = pSVar11;
			func_0x026009b8(args.m_Items + 1,pSVar11);
			auStack_78[0] = iVar1 != 0 && 0 < iVar1 - iVar4;
			pIVar5 = func_0x02600b74(bool_TypeInfo,auStack_78);
			if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bd5308;
			if ((uint)args.Length < 3) goto LAB_02bd5300;
			args[2] = pIVar5;
			func_0x026009b8(args.m_Items + 2,pIVar5);
			fStack_7c = (float)(s.fightUntilMs - iVar4) / 1000.0;
			pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_7c);
			if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bd5308;
			if ((uint)args.Length < 4) goto LAB_02bd5300;
			args[3] = pIVar5;
			func_0x026009b8(args.m_Items + 3,pIVar5);
			auStack_80[0] = p._IsDead_k__BackingField;
			pIVar5 = func_0x02600b74(bool_TypeInfo,auStack_80);
			if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bd5308;
			if ((uint)args.Length < 5) goto LAB_02bd5300;
			args[4] = pIVar5;
			func_0x026009b8(args.m_Items + 4,pIVar5);
			auStack_84[0] = p._Spectator_k__BackingField;
			pIVar5 = func_0x02600b74(bool_TypeInfo,auStack_84);
			if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bd5308;
			if ((uint)args.Length < 6) goto LAB_02bd5300;
			args[5] = pIVar5;
			func_0x026009b8(args.m_Items + 5,pIVar5);
			abStack_88[0] = bVar3;
			pIVar5 = func_0x02600b74(bool_TypeInfo,abStack_88);
			if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bd5308;
			if ((uint)args.Length < 7) goto LAB_02bd5300;
			args[6] = pIVar5;
			func_0x026009b8(args.m_Items + 6,pIVar5);
			iStack_8c = p._Health_k__BackingField;
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_8c);
			if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02bd5308;
			if ((uint)args.Length < 8) goto LAB_02bd5300;
			args[7] = pIVar5;
			func_0x026009b8(args.m_Items + 7,pIVar5);
			format = "[Leaver] actor {0} ('{1}') left: in a fight {2} (window {3:F1} s), dead {4}, spectator {5}, match on {6}, hp {7}, last enemy damage {8}.";
			pSVar11 = "none";
			if (0 < s.lastAttacker) {
				values = func_0x02600adc(string___TypeInfo,5);
				if (values == null) goto LAB_02bd5304;
				if ((int)values.Length == 0) goto LAB_02bd5300;
				values[0] = "by ";
				func_0x026009b8(values.m_Items);
				pSVar11 = System_Int32.ToString((int)s + 4);
				if ((uint)values.Length < 2) goto LAB_02bd5300;
				values[1] = pSVar11;
				func_0x026009b8(values.m_Items + 1,pSVar11);
				if ((uint)values.Length < 3) goto LAB_02bd5300;
				values[2] = " ";
				func_0x026009b8(values.m_Items + 2);
				fStack_74 = (float)(iVar4 - s.lastDamageMs) / 1000.0;
				pSVar11 = System_Single.ToString(fStack_74,&fStack_74);
				if ((uint)values.Length < 4) goto LAB_02bd5300;
				values[3] = pSVar11;
				func_0x026009b8(values.m_Items + 3,pSVar11);
				if ((uint)values.Length < 5) goto LAB_02bd5300;
				values[4] = " s ago";
				func_0x026009b8();
				pSVar11 = System_String.Concat(values);
			}
			if ((pSVar11 == null) || (lVar6 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar6 != 0)) {
				if ((uint)args.Length < 9) {
		LAB_02bd5300:
					ThrowIndexOutOfRangeException();
				}
				args[8] = pSVar11;
				func_0x026009b8(args.m_Items + 8,pSVar11);
				pSVar11 = System_String.Format(format,args);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar11);
				if (bVar3 == 0) {
					return false;
				}
				if (iVar1 == 0 || iVar1 - iVar4 < 1) {
					return false;
				}
				if (((p._IsDead_k__BackingField != false) || (p._Spectator_k__BackingField != false)) || (p._Health_k__BackingField < 1)) {
					return false;
				}
				bVar2 = System_String.IsNullOrEmpty(s.uid);
				if (!bVar2) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Combat_CombatNetwork.UidPresent;
					if (pSVar9 != null) {
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pSVar9 = Wardraft_Combat_CombatNetwork.UidPresent;
							if (pSVar9 == null) goto LAB_02bd5304;
						}
						uVar7 = (*(code *)pSVar9.invoke_impl) (pSVar9.method_code,s.uid,p._Actor_k__BackingField,pSVar9.method);
						if ((uVar7 & 1) != 0) {
							return false;
						}
					}
				}
				__this_00 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_Body_TypeInfo);
				Wardraft_Combat_CombatNetwork_Body.ctor(__this_00);
				if (__this_00 != null) {
					__this_00.p = p;
					func_0x026009b8(&__this_00.p,p);
					__this_00.actor = p._Actor_k__BackingField;
					__this_00.hp = p._Health_k__BackingField;
					__this_00.leftMs = iVar4;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar12 = (double)func_0x05699b50(0x40c3880000000000,&iStack_68);
					dVar13 = 10000.0;
					if (dVar12 == 0.5) {
						dVar13 = (double)CONCAT44(uStack_64,iStack_68);
						if (((long)dVar13 & 1U) != 0) {
							dVar13 = dVar13 + 1.0;
						}
					}
					iVar1 = -0x80000000;
					if (dVar13 != INFINITY) {
						iVar1 = (int)dVar13;
					}
					__this_00.expireMs = iVar1 + iVar4;
					__this_00.lastAttacker = s.lastAttacker;
					__this_00.lastDamageMs = s.lastDamageMs;
					pSVar11 = "";
					if (s.lastWeapon != null) {
						pSVar11 = s.lastWeapon;
					}
					__this_00.lastWeapon = pSVar11;
					func_0x026009b8();
					pSVar11 = "";
					if (s.uid != null) {
						pSVar11 = s.uid;
					}
					__this_00.uid = pSVar11;
					func_0x026009b8();
					pSVar11 = "";
					if (s.name != null) {
						pSVar11 = s.name;
					}
					__this_00.name = pSVar11;
					func_0x026009b8();
					if (this.bodies != null) {
						System_Collections_Generic_Dictionary<int,_object>.set_Item(this.bodies, p._Actor_k__BackingField,__this_00,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_set_Item__);
						this._LeaverBodiesMade_k__BackingField = this._LeaverBodiesMade_k__BackingField + 1;
						bVar2 = System_String.IsNullOrEmpty(__this_00.name);
						if (!bVar2) {
							iVar4 = __this_00.actor;
							pSVar11 = __this_00.name;
							if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Combat_PlayerNames.Remember(iVar4,pSVar11);
						}
						Wardraft_Combat_PlayerCombatState.FreezeAsLeaverBody(p);
						return true;
					}
				}
				goto LAB_02bd5304;
			}
		}
		LAB_02bd5308:
		uVar8 = func_0x02600cac();
		FUN_02600b5c(uVar8,0);
	}

	public void ClearLeaverBodies()
	{
		Il2CppObject *b;
		bool bVar1;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		MethodInfo *method_00;
		Wardraft_Combat_PlayerCombatState_o *x;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_88;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_70;

		SStack_70._dictionary = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._currentValue = 0x0;
		if ((this.bodies != null) && (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values(this.bodies,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_get_Values__), __this_00 != null)) {
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_88,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_CombatNetwork_Body>_GetEnumerator__);
			SStack_70._index = SStack_88._index;
			SStack_70._version = SStack_88._version;
			SStack_70._dictionary = SStack_88._dictionary;
			SStack_70._currentValue = SStack_88._currentValue;
			while( true ) {
				bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_CombatNetwork_Body>_MoveNext__);
				b = SStack_70._currentValue;
				if (!bVar1) break;
				x = *(Wardraft_Combat_PlayerCombatState_o **)((long)SStack_70._currentValue + 0x10);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					Wardraft_Combat_CombatNetwork.DestroyBody(0x1,b, method_00);
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_70,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_CombatNetwork_Body>_Dispose__);
			if (this.bodies != null) {
				System_Collections_Generic_Dictionary<int,_object>.Clear(this.bodies,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_Clear__);
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_PlayerNames.ForgetDeparted();
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void DestroyBody(CombatNetwork.Body b)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Object_o *obj;
		Wardraft_Combat_PlayerCombatState_o **ppWVar5;
		Wardraft_Combat_PlayerCombatState_o *pWVar6;

		if (b != null) {
			ppWVar5 = &b.p;
			pWVar6 = *ppWVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar6,null);
			if (bVar3) {
				return;
			}
			this = 0x0;
			if (*ppWVar5 != null) {
				pUVar4 = UnityEngine_Component.get_transform(*ppWVar5);
				this = 0x0;
				if (pUVar4 != null) {
					pUVar4 = UnityEngine_Transform.get_parent(pUVar4);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
					this = (ulong)bVar3;
					pWVar6 = *ppWVar5;
					if (pWVar6 != null) {
						if (!bVar3) {
		LAB_02bd5494:
							obj =  UnityEngine_Component.get_gameObject(pWVar6);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							UnityEngine_Object.Destroy(obj);
							*ppWVar5 = 0x0;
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
						pUVar4 = UnityEngine_Component.get_transform(pWVar6);
						this = 0x0;
						if (pUVar4 != null) {
							pWVar6 =  UnityEngine_Transform.get_parent(pUVar4);
							this = 0x0;
							if (pWVar6 != null) goto LAB_02bd5494;
						}
					}
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	private bool LeaverHitAppliedHere(int actor)
	{
		ushort uVar1;
		bool bVar2;
		byte bVar3;
		VirtualInvokeData *pVVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Combat_ICombatTransport_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Combat_ICombatTransport_o *pWVar8;

		method_00 = (ulong)(uint)actor;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		bVar3 = 0;
		if (Wardraft_Combat_CombatNetwork.LeaverLayoutFix != false) {
			bVar2 = Wardraft_Combat_CombatNetwork.get_IsLeaverAuthority(this,method_00);
			if (bVar2) {
				if (this.bodies == null)
				{
		LAB_02bc95bc:
					ThrowNullReferenceException();
				}
				bVar2 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(this.bodies, actor, Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_ContainsKey__);
				if (bVar2) {
					pWVar8 = this._Transport_k__BackingField;
					if (pWVar8 != null) {
						pWVar5 = pWVar8.klass;
						uVar1._0_1_ = (pWVar5._2).rank;
						uVar1._1_1_ = (pWVar5._2).minimumAlignment;
						uVar6 = (ulong)uVar1;
						if (uVar6 != 0) {
							piVar7 = &((pWVar5._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
									pVVar4 = pWVar5.vtable + (*piVar7 + 2);
									goto LAB_02bc9594;
								}
								uVar6 = uVar6 - 1;
								piVar7 = piVar7 + 4;
							} while (uVar6 != 0);
						}
						pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Combat_ICombatTransport_TypeInfo,2);
		LAB_02bc9594:
						bVar3 = (*pVVar4.methodPtr)(pWVar8,(ulong)(uint)actor,pVVar4.method);
						bVar3 = bVar3 ^ 1;
						goto LAB_02bc95a8;
					}
					goto LAB_02bc95bc;
				}
			}
			bVar3 = 0;
		}
		LAB_02bc95a8:
		return (bool)(bVar3 & 1);
	}

	private bool TryLeaverHit(int attacker, int victimActor, string weaponName, int gunId, ushort seq, HitZone zone, int bone, Vector3 localPos, Vector3 localNormal, Vector3 origin, DamageCause cause, bool thrown, GoreHit gore)
	{
		Wardraft_Combat_Gore_GoreHit_o gore_00;
		int iVar1;
		uint uVar2;
		Wardraft_Combat_CombatNetwork_Body_o *pWVar3;
		bool bVar4;
		int iVar5;
		ulong uVar6;
		Wardraft_Weapons_KnifeSettings_o *pWVar7;
		Wardraft_Weapons_GunData_o *data;
		System_String_o *weapon;
		Wardraft_Combat_CombatNetwork_c *method_00;
		MethodInfo *method_01;
		System_Func_bool__o *pSVar8;
		System_Func_int__GunData__o *pSVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		Wardraft_Combat_PlayerCombatState_o *pWVar11;
		Wardraft_Combat_PlayerHitboxes_o *pWVar12;
		UnityEngine_Transform_o *pUVar13;
		ulonglong headMask;
		byte cause_00;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		MethodInfo *in_stack_ffffffffffffff38;
		float fStack_b8;
		Wardraft_Combat_CombatNetwork_Body_o *pWStack_a8;

		pWStack_a8 = 0x0;
		if (this.bodies == null) {
		LAB_02bca728:
			ThrowNullReferenceException();
		}
		bVar4 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.bodies, victimActor,(Il2CppObject **)&pWStack_a8,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_TryGetValue__);
		if (bVar4) {
			if (pWStack_a8 == null) goto LAB_02bca728;
			if (pWStack_a8.done == false) {
				pWVar11 = pWStack_a8.p;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar11,null);
				if (!bVar4) {
					bVar4 = Wardraft_Combat_CombatNetwork.get_IsLeaverAuthority(this,method_01);
					if (bVar4) {
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = Wardraft_Combat_CombatNetwork.LeaverBodiesAllowed;
						if (pSVar8 != null) {
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pSVar8 = Wardraft_Combat_CombatNetwork.LeaverBodiesAllowed;
								if (pSVar8 == null) goto LAB_02bca728;
							}
							uVar6 = (*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
							if ((uVar6 & 1) == 0) {
								return true;
							}
						}
						weapon = "";
						if (cause == 1) {
							pWVar7 = Wardraft_Weapons_KnifeSettings.Get();
							if (pWVar7 == null) goto LAB_02bca728;
							iVar5 = pWVar7.damage;
							cause_00 = 1;
						}
						else {
							data = Wardraft_Combat_GunDataIndex.Find(weaponName);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar4 = UnityEngine_Object.op_Equality(data,null);
							if ((bVar4) && (pSVar9 = this.GunLookup, pSVar9 != null)) {
								data =  (*(code *)pSVar9.invoke_impl)(pSVar9.method_code,gunId,pSVar9.method);
							}
							if ((pWStack_a8 == null) || (pWStack_a8.p == null)) goto LAB_02bca728;
							pWVar12 = pWStack_a8.p.hitboxes;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pWVar12,null);
							pUVar13 = 0x0;
							if (bVar4) {
								if (((pWStack_a8 == null) || (pWStack_a8.p == null)) || (pWVar12 = pWStack_a8.p.hitboxes, pWVar12 == null)) goto LAB_02bca728;
								pUVar13 = Wardraft_Combat_PlayerHitboxes.Bone(pWVar12,bone);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar13,null);
							fVar15 = 0.0;
							if (bVar4) {
								if (pUVar13 == null) goto LAB_02bca728;
								UVar17 = UnityEngine_Transform.TransformPoint(pUVar13,localPos.x,localPos.y,localPos.z);
								fVar16 = origin.x - UVar17.x;
								fVar14 = origin.y - UVar17.y;
								fVar15 = origin.z - UVar17.z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar15 = SQRT(fVar15 * fVar15 + fVar16 * fVar16 + fVar14 * fVar14);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(data,null);
							if (bVar4) {
								iVar5 = Wardraft_Combat_WeaponDamage.Compute(data,zone,bone,fVar15);
							}
							else {
								iVar5 = 0;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(data,null);
							if (bVar4) {
								if (data == null) goto LAB_02bca728;
								weaponName = UnityEngine_Object.get_name(data);
							}
							weapon = Wardraft_Weapons_GunData.BaseName(weaponName);
							cause_00 = 0;
						}
						pWVar3 = pWStack_a8;
						if (0 < iVar5) {
							if (pWStack_a8 != null) {
								iVar1 = pWStack_a8.hp;
								pWStack_a8.lastAttacker = attacker;
								uVar2 = iVar1 - iVar5;
								uVar2 = uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU);
								pWStack_a8.hp = uVar2;
								method_00 = Wardraft_Combat_CombatNetwork_TypeInfo;
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								iVar5 = Wardraft_Combat_CombatNetwork.NowShared(method_00);
								pWVar3.lastDamageMs = iVar5;
								if (pWStack_a8 != null) {
									pWStack_a8.lastWeapon = weapon;
									func_0x026009b8(&pWStack_a8.lastWeapon,weapon);
									pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
									fStack_b8 = (pUVar10.zeroVector).x;
									fVar16 = (pUVar10.zeroVector).y;
									fVar15 = (pUVar10.zeroVector).z;
									if ((int)uVar2 < 1) {
										if ((pWStack_a8 == null) || (pWStack_a8.p == null)) goto LAB_02bca728;
										pWVar12 = pWStack_a8.p.hitboxes;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar4 = UnityEngine_Object.op_Inequality(pWVar12,null);
										pUVar13 = 0x0;
										if (bVar4) {
											if (((pWStack_a8 == null) || (pWStack_a8.p == null)) || (pWVar12 = pWStack_a8.p.hitboxes, pWVar12 == null)) goto LAB_02bca728;
											pUVar13 = Wardraft_Combat_PlayerHitboxes.Bone(pWVar12,bone);
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar4 = UnityEngine_Object.op_Inequality(pUVar13,null);
										if (bVar4) {
											if (pUVar13 == null) goto LAB_02bca728;
											UVar17 = UnityEngine_Transform.TransformPoint(pUVar13,localPos.x,localPos.y,localPos.z);
											fStack_b8 = UVar17.x - origin.x;
											fVar16 = UVar17.y - origin.y;
											fVar15 = UVar17.z - origin.z;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar14 = SQRT(fVar15 * fVar15 + fStack_b8 * fStack_b8 + fVar16 * fVar16);
											if (fVar14 <= 1e-05) {
												pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
												fStack_b8 = (pUVar10.zeroVector).x;
												fVar16 = (pUVar10.zeroVector).y;
												fVar15 = (pUVar10.zeroVector).z;
											}
											else {
												fStack_b8 = fStack_b8 / fVar14;
												fVar16 = fVar16 / fVar14;
												fVar15 = fVar15 / fVar14;
											}
										}
									}
									if ((pWStack_a8 != null) && (pWStack_a8.p != null)) {
										headMask = pWStack_a8.p._HeadMask_k__BackingField;
										if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if (((zone == 1) && (Wardraft_Combat_CombatNetwork.LeaverLayoutFix != false)) && (bVar4 = Wardraft_Combat_Gore_GoreHit.get_Valid(&gore), bVar4)) {
											if (pWStack_a8 == null) goto LAB_02bca728;
											pWVar11 = pWStack_a8.p;
											if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											headMask = Wardraft_Combat_Gore_GoreSystem.Apply(pWVar11,&gore,-1,true);
										}
										if (pWStack_a8 != null) {
											gore_00 = gore;
											if (zone != 1) {
												gore_00.kind = 0;
												gore_00.energy = 0;
												gore_00.px = 0;
												gore_00.py = 0;
												gore_00.pz = 0;
												gore_00.dx = 0;
												gore_00.dy = 0;
												gore_00.dz = 0;
											}
											UVar17.y = fVar16;
											UVar17.x = fStack_b8;
											UVar17.z = fVar15;
											Wardraft_Combat_CombatNetwork.SendLeaverDamaged(this,pWStack_a8,attacker,seq,zone,iVar1 - pWStack_a8.hp,bone, localPos,localNormal,(int)uVar2 < 1,UVar17,cause_00,weapon,thrown, headMask,gore_00,in_stack_ffffffffffffff38);
											return true;
										}
									}
								}
							}
							goto LAB_02bca728;
						}
					}
					return true;
				}
			}
		}
		return false;
	}

	private void SendLeaverDamaged(CombatNetwork.Body b, int attacker, ushort seq, HitZone zone, int dealt, int bone, Vector3 localPos, Vector3 localNormal, bool killed, Vector3 shotDir, DamageCause cause, string weapon, bool thrown, ulong headMask = 0, GoreHit gore)
	{
		Wardraft_Network_Items_NetWriter_o **ppWVar1;
		System_String_o *s;
		bool bVar2;
		System_Byte_array *data;
		long *plVar3;
		undefined8 *puVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Network_Items_NetWriter_o *pWVar8;
		float fVar9;
		Wardraft_Network_Items_NetReader_o WStack_90;

		WStack_90.data = 0x0;
		WStack_90.position = 0;
		WStack_90.failed = false;
		WStack_90._13_3_ = 0;
		if ((this.writer == null) || (Wardraft_Network_Items_NetWriter.Clear(this.writer), b == null)) goto LAB_02bd5918;
		ppWVar1 = &this.writer;
		if (*ppWVar1 == null) goto LAB_02bd5918;
		Wardraft_Network_Items_NetWriter.Int(*ppWVar1,b.actor);
		if (*ppWVar1 == null) goto LAB_02bd5918;
		Wardraft_Network_Items_NetWriter.Byte(*ppWVar1,(byte)b.hp);
		if (*ppWVar1 == null) goto LAB_02bd5918;
		Wardraft_Network_Items_NetWriter.Int(*ppWVar1,attacker);
		if (*ppWVar1 == null) goto LAB_02bd5918;
		Wardraft_Network_Items_NetWriter.UShort(*ppWVar1,seq);
		if (*ppWVar1 == null) goto LAB_02bd5918;
		Wardraft_Network_Items_NetWriter.Byte(*ppWVar1,zone);
		if (0xfe < dealt) {
			dealt = 0xff;
		}
		if (*ppWVar1 == null) goto LAB_02bd5918;
		Wardraft_Network_Items_NetWriter.Byte(*ppWVar1,(byte)dealt & ((byte)(dealt >> 0x1f) ^ 0xff));
		if (*ppWVar1 == null) goto LAB_02bd5918;
		Wardraft_Network_Items_NetWriter.Byte(*ppWVar1,(byte)bone);
		if (*ppWVar1 == null) goto LAB_02bd5918;
		Wardraft_Network_Items_NetWriter.SmallVector(*ppWVar1,localPos);
		if (*ppWVar1 == null) goto LAB_02bd5918;
		Wardraft_Network_Items_NetWriter.Direction(*ppWVar1,localNormal);
		if (*ppWVar1 == null) goto LAB_02bd5918;
		Wardraft_Network_Items_NetWriter.Bool(*ppWVar1,killed);
		if (killed) {
		LAB_02bd56ac:
			if (*ppWVar1 == null) goto LAB_02bd5918;
			fVar9 = shotDir.z * shotDir.z + shotDir.x * shotDir.x + shotDir.y * shotDir.y;
			Wardraft_Network_Items_NetWriter.Bool(*ppWVar1,0.01 < fVar9);
			if (0.01 < fVar9) {
				if (*ppWVar1 == null) goto LAB_02bd5918;
				Wardraft_Network_Items_NetWriter.Direction(*ppWVar1,shotDir);
			}
		}
		else {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_CombatNetwork.LeaverLayoutFix != false) goto LAB_02bd56ac;
		}
		if (*ppWVar1 != null) {
			Wardraft_Network_Items_NetWriter.Byte(*ppWVar1,cause);
			if (*ppWVar1 != null) {
				Wardraft_Network_Items_NetWriter.Bool(*ppWVar1,false);
				if (*ppWVar1 != null) {
					s = "";
					if (weapon != null) {
						s = weapon;
					}
					Wardraft_Network_Items_NetWriter.ShortString(*ppWVar1,s);
					if (*ppWVar1 != null) {
						Wardraft_Network_Items_NetWriter.Bool(*ppWVar1,thrown);
						if (killed) {
							pWVar8 = *ppWVar1;
							if (pWVar8 == null) goto LAB_02bd5918;
							Wardraft_Network_Items_NetWriter.Velocity(pWVar8,UnityEngine_Vector3.zeroVector);
						}
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_CombatNetwork.LeaverLayoutFix != false) && ((headMask != 0 || (bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&gore), bVar2)))) {
							pWVar8 = *ppWVar1;
							if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Combat_Gore_HeadGore.WriteMask(pWVar8,headMask);
							Wardraft_Combat_Gore_GoreHit.Write(&gore,*ppWVar1);
						}
						if (*ppWVar1 != null) {
							data = Wardraft_Network_Items_NetWriter.ToArray(*ppWVar1);
							bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method_00);
							if ((bVar2) && (plVar3 = (long *)func_0x02600b70(this._Transport_k__BackingField, Wardraft_Combat_ILeaverTransport_TypeInfo), plVar3 != (long *)0x0)) {
								lVar5 = *plVar3;
								uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
								if (uVar6 != 0) {
									piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
									do {
										if (*(Wardraft_Combat_ILeaverTransport_c **)(piVar7 + -2) == Wardraft_Combat_ILeaverTransport_TypeInfo) {
											puVar4 = (undefined8 *)(lVar5 + (long)*piVar7 * 0x10 + 0x138);
											goto LAB_02bd58c0;
										}
										uVar6 = uVar6 - 1;
										piVar7 = piVar7 + 4;
									} while (uVar6 != 0);
								}
								puVar4 = (undefined8 *) func_0x025e35b8(plVar3,Wardraft_Combat_ILeaverTransport_TypeInfo,0);
		LAB_02bd58c0:
								(*(code *)*puVar4)(plVar3,0xd2,data,puVar4[1]);
							}
							method_01 = 0x0;
							Wardraft_Network_Items_NetReader.ctor(&WStack_90,data);
							Wardraft_Combat_CombatNetwork.ReadLeaverDamaged(this,&WStack_90,method_01);
							return;
						}
					}
				}
			}
		}
		LAB_02bd5918:
		ThrowNullReferenceException();
	}

	private void SendLeaverGone(CombatNetwork.Body b)
	{
		int key;
		bool bVar1;
		System_Byte_array *pSVar2;
		long *plVar3;
		undefined8 *puVar4;
		MethodInfo *method_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;

		if (((this.writer != null) && (Wardraft_Network_Items_NetWriter.Clear(this.writer), b != null)) && (this.writer != null)) {
			Wardraft_Network_Items_NetWriter.Int(this.writer,b.actor);
			if (this.writer != null) {
				pSVar2 = Wardraft_Network_Items_NetWriter.ToArray(this.writer);
				bVar1 = Wardraft_Combat_CombatNetwork.get_Online(this,method_00);
				if ((bVar1) && (plVar3 = (long *)func_0x02600b70(this._Transport_k__BackingField, Wardraft_Combat_ILeaverTransport_TypeInfo), plVar3 != (long *)0x0)) {
					lVar5 = *plVar3;
					uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
					if (uVar6 != 0) {
						piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
						do {
							if (*(Wardraft_Combat_ILeaverTransport_c **)(piVar7 + -2) == Wardraft_Combat_ILeaverTransport_TypeInfo) {
								puVar4 = (undefined8 *)(lVar5 + (long)*piVar7 * 0x10 + 0x138);
								goto LAB_02bd5b70;
							}
							uVar6 = uVar6 - 1;
							piVar7 = piVar7 + 4;
						} while (uVar6 != 0);
					}
					puVar4 = (undefined8 *)func_0x025e35b8(plVar3,Wardraft_Combat_ILeaverTransport_TypeInfo,0);
		LAB_02bd5b70:
					(*(code *)*puVar4)(plVar3,0xd3,pSVar2,puVar4[1]);
				}
				key = b.actor;
				if ((this.bodies != null) && (bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( this.bodies,key,(Il2CppObject **)&stack0xffffffffffffffd8,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_TryGetValue__), !bVar1)) {
					return;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public void OnLeaverMessage(CombatLeaverMessage kind, int sender, byte[] payload)
	{
		int iVar1;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetReader_o WStack_40;

		WStack_40.position = 0;
		WStack_40.failed = false;
		WStack_40._13_3_ = 0;
		WStack_40.data = 0x0;
		iVar1 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,(ulong)kind);
		if (iVar1 != sender) {
			method_00 = 0x0;
			Wardraft_Network_Items_NetReader.ctor(&WStack_40,payload);
			if (kind == 0xd3) {
				iVar1 = Wardraft_Network_Items_NetReader.Int(&WStack_40);
				if (WStack_40.failed == false) {
					Wardraft_Combat_CombatNetwork.OnLeaverGone(this,iVar1,method_00);
				}
			}
			else if (kind == 0xd2) {
				Wardraft_Combat_CombatNetwork.ReadLeaverDamaged(this,&WStack_40,method_00);
			}
		}
		return;
	}

	private void ReadLeaverDamaged(ref NetReader r)
	{
		Wardraft_Network_Items_NetReader_o r_00;
		long lVar1;
		bool bVar2;
		int key;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Object_o *x;
		float fVar3;
		long lStack_38;

		lStack_38 = 0;
		key = Wardraft_Network_Items_NetReader.Int(r);
		if (r.failed == false) {
			if (this.bodies == null) {
		LAB_02bd5a88:
				ThrowNullReferenceException();
			}
			method_00 = &lStack_38;
			method_01 = Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_TryGetValue__;
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.bodies,key, (Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_TryGetValue__);
			if (bVar2) {
				if (lStack_38 == 0) goto LAB_02bd5a88;
				if (*(char *)(lStack_38 + 0x48) != '\0') {
					return;
				}
			}
			r_00 = *r;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_CombatNetwork.PeekKilled(r_00,method_00);
			lVar1 = lStack_38;
			if ((bVar2) && (lStack_38 != 0)) {
				*(undefined1 *)(lStack_38 + 0x48) = 1;
				fVar3 = UnityEngine_Time.get_time();
				*(float *)(lVar1 + 0x4c) = fVar3;
				this._LeaverKills_k__BackingField = this._LeaverKills_k__BackingField + 1;
			}
			Wardraft_Combat_CombatNetwork.ReadDamaged(this,r,key,method_01);
			if (lStack_38 != 0) {
				x = *(UnityEngine_Object_o **)(lStack_38 + 0x10);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if ((lStack_38 == 0) || (*(long *)(lStack_38 + 0x10) == 0)) goto LAB_02bd5a88;
					*(undefined4 *)(lStack_38 + 0x1c) = *(undefined4 *)(*(long *)(lStack_38 + 0x10) + 0x58);
				}
			}
		}
		return;
	}

	private static bool PeekKilled(NetReader r)
	{
		bool bVar1;
		Wardraft_Network_Items_NetReader_o WStack_20;

		WStack_20._8_8_ = r._8_8_;
		WStack_20.data = r.data;
		Wardraft_Network_Items_NetReader.Byte(&WStack_20);
		Wardraft_Network_Items_NetReader.Int(&WStack_20);
		Wardraft_Network_Items_NetReader.UShort(&WStack_20);
		Wardraft_Network_Items_NetReader.Byte(&WStack_20);
		Wardraft_Network_Items_NetReader.Byte(&WStack_20);
		Wardraft_Network_Items_NetReader.Byte(&WStack_20);
		Wardraft_Network_Items_NetReader.SmallVector(&WStack_20);
		Wardraft_Network_Items_NetReader.Direction(&WStack_20);
		if (WStack_20.failed == false) {
			bVar1 = Wardraft_Network_Items_NetReader.Bool(&WStack_20);
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private void OnLeaverGone(int actor)
	{
		Wardraft_Combat_CombatNetwork_Body_o *pWVar1;
		bool bVar2;
		Il2CppObject *arg0;
		System_String_o *message;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		MethodInfo *method_00;
		System_Action_int__o *pSVar3;
		float fVar4;
		int iStack_2c;
		Wardraft_Combat_CombatNetwork_Body_o *pWStack_28;

		pWStack_28 = 0x0;
		if (this.bodies != null) {
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.bodies,actor, (Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_TryGetValue__);
			pWVar1 = pWStack_28;
			if (bVar2) {
				if (pWStack_28 == null) goto LAB_02bd5ce4;
				if (pWStack_28.done == false) {
					pWStack_28.done = true;
					fVar4 = UnityEngine_Time.get_time();
					pWVar1.doneAt = fVar4;
					this._LeaverVanished_k__BackingField = this._LeaverVanished_k__BackingField + 1;
					iStack_2c = actor;
					arg0 = func_0x02600b74(int_TypeInfo,&iStack_2c);
					method_00 = 0x0;
					message = System_String.Format("[Leaver] body of actor {0} gone (nobody to credit).",arg0);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(message);
					Wardraft_Combat_CombatNetwork.DestroyBody(__this_00,pWStack_28,method_00);
					pSVar3 = this.LeaverBodyGone;
					if (pSVar3 != null) {
						(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,actor,pSVar3.method);
					}
				}
			}
			return;
		}
		LAB_02bd5ce4:
		ThrowNullReferenceException();
	}

	private void TickLeavers()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		bool bVar5;
		int iVar6;
		uint uVar7;
		Wardraft_Combat_CombatNetwork_c *method_00;
		Wardraft_Combat_CombatNetwork_Body_o *b;
		Wardraft_Combat_CombatSettings_o *pWVar8;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		Il2CppObject *arg0;
		System_String_o *pSVar9;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		System_String_o *pSVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar11;
		MethodInfo *method_01;
		System_Collections_Generic_List_int__o *pSVar12;
		System_Int32_array *pSVar13;
		UnityEngine_Vector3_StaticFields *pUVar14;
		System_Func_bool__o *pSVar15;
		char cVar16;
		Wardraft_Combat_PlayerCombatState_o *x;
		float fVar17;
		double dVar18;
		double dVar19;
		float fVar20;
		MethodInfo *in_stack_fffffffffffffed8;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_118;
		undefined1 auStack_f0 [16];
		undefined8 uStack_e0;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_d0;

		SStack_d0._getEnumeratorRetType = 0;
		SStack_d0._36_4_ = 0;
		auStack_f0._0_8_ = 0x0;
		auStack_f0._8_4_ = 0;
		auStack_f0._12_4_ = 0;
		SStack_d0._version = 0;
		SStack_d0._index = 0;
		SStack_d0._dictionary = 0x0;
		SStack_d0._current.value = 0x0;
		SStack_d0._current.key = 0x0;
		uStack_e0._0_4_ = 0;
		uStack_e0._4_4_ = 0;
		if (this.bodies != null) {
			iVar6 = System_Collections_Generic_Dictionary<int,_object>.get_Count(this.bodies,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_get_Count__);
			if (iVar6 == 0) {
				return;
			}
			method_00 = Wardraft_Combat_CombatNetwork_TypeInfo;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar6 = Wardraft_Combat_CombatNetwork.NowShared(method_00);
			pSVar12 = this.bodyScratch;
			if (pSVar12 != null) {
				pSVar12._size = 0;
				pSVar12._version = pSVar12._version + 1;
				if (this.bodies != null)
				{
					System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_118, this.bodies,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_GetEnumerator__);
					SStack_d0._dictionary =  CONCAT44(SStack_118._dictionary._4_4_,(int)SStack_118._dictionary);
					SStack_d0._version = SStack_118._version;
					SStack_d0._index = SStack_118._index;
					SStack_d0._current.value = SStack_118._current.value;
					SStack_d0._current.key = SStack_118._current.key;
					SStack_d0._getEnumeratorRetType = SStack_118._getEnumeratorRetType;
					SStack_d0._36_4_ = SStack_118._36_4_;
					while (bVar5 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_Body>_MoveNext__), pMVar11 = Method_System_Collections_Generic_List<int>_Add__, bVar5) {
						pSVar12 = this.bodyScratch;
						pSVar13 = pSVar12._items;
						pSVar12._version = pSVar12._version + 1;
						uVar7 = pSVar12._size;
						if (uVar7 < (uint)pSVar13.Length) {
							pSVar12._size = uVar7 + 1;
							pSVar13[(int)uVar7] = (int)SStack_d0._current.key;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(pSVar12,(int)SStack_d0._current.key, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
						}
					}
					System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_CombatNetwork_Body>_Dispose__);
					if (this.bodyScratch != null) {
						System_Collections_Generic_List<int>.GetEnumerator(&SStack_118, this.bodyScratch,  Method_System_Collections_Generic_List<int>_GetEnumerator__);
						uStack_e0 = SStack_118._current.key;
						auStack_f0._8_4_ = SStack_118._version;
						auStack_f0._12_4_ = SStack_118._index;
						do {
							while( true ) {
								do {
									while( true ) {
										bVar5 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_f0, Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__);
										if (!bVar5) {
											System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
											return;
										}
										iVar3 = (int)uStack_e0;
										b =  System_Collections_Generic_Dictionary<int,_object>.get_Item( this.bodies,(int)uStack_e0,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_get_Item__);
										x = b.p;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										method_01 = 0x0;
										bVar5 = UnityEngine_Object.op_Equality(x,null);
										pMVar11 = extraout_x1;
										if ((bVar5) && (b.done == false)) {
											b.done = true;
											fVar17 = UnityEngine_Time.get_time();
											b.doneAt = fVar17;
											pMVar11 = extraout_x1_00;
										}
										if (b.done == false) break;
										pWVar8 = Wardraft_Combat_CombatSettings.Get();
										fVar20 = pWVar8.respawnDelay;
										fVar17 = UnityEngine_Time.get_time();
										if (fVar20 + 3.0 < fVar17 - b.doneAt) {
											Wardraft_Combat_CombatNetwork.DestroyBody(__this_00,b,method_01);
											System_Collections_Generic_Dictionary<int,_object>.Remove( this.bodies,iVar3,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_Remove__);
										}
									}
								} while (iVar6 - b.expireMs < 0);
								bVar5 = Wardraft_Combat_CombatNetwork.get_IsLeaverAuthority(this,pMVar11);
								if (bVar5) break;
								if (6000 < iVar6 - b.expireMs) {
									b.done = true;
									fVar17 = UnityEngine_Time.get_time();
									b.doneAt = fVar17;
									Wardraft_Combat_CombatNetwork.DestroyBody(__this_01,b,method_01);
								}
							}
							iVar4 = b.lastAttacker;
							if ((iVar4 < 1) || (iVar4 == b.actor)) {
		LAB_02bc7ff0:
								uVar7 = 0;
							}
							else {
								iVar4 = b.leftMs;
								iVar2 = b.lastDamageMs;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								dVar18 = (double)func_0x05699b50(0x40c3880000000000,&SStack_118);
								dVar19 = 10000.0;
								if (dVar18 == 0.5) {
									dVar19 = (double)CONCAT44(SStack_118._dictionary._4_4_,(int)SStack_118._dictionary);
									if (((long)dVar19 & 1U) != 0) {
										dVar19 = dVar19 + 1.0;
									}
								}
								iVar1 = -0x7ffffe0c;
								if (dVar19 != INFINITY) {
									iVar1 = (int)dVar19 + 500;
								}
								if (iVar1 < iVar4 - iVar2) goto LAB_02bc7ff0;
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar15 = Wardraft_Combat_CombatNetwork.LeaverBodiesAllowed;
								if (pSVar15 == null) {
									uVar7 = 1;
								}
								else {
									if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pSVar15 = Wardraft_Combat_CombatNetwork. LeaverBodiesAllowed;
									}
									uVar7 = (*(code *)pSVar15.invoke_impl)(pSVar15.method_code,pSVar15.method);
									uVar7 = uVar7 & 1;
								}
							}
							SStack_118._dictionary._0_4_ = iVar3;
							arg0 = func_0x02600b74(int_TypeInfo,&SStack_118);
							pSVar10 = "[Leaver] body of actor {0}: 10 s up, {1}.";
							pSVar9 = "nobody to credit: gone";
							if (uVar7 != 0) {
								pSVar9 = System_Int32.ToString((int)&b.lastAttacker);
								pSVar9 = System_String.Concat("kill to the last attacker ",pSVar9);
							}
							pSVar10 = System_String.Format(pSVar10,arg0,pSVar9);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.Log(pSVar10);
							if (uVar7 == 0) {
								Wardraft_Combat_CombatNetwork.SendLeaverGone(this,b,pSVar9);
							}
							else {
								iVar3 = b.lastAttacker;
								iVar4 = b.hp;
								pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
								localPos = pUVar14.zeroVector;
								if (cRam0000000005e09137 == '\0') {
									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
									cRam0000000005e09137 = '\x01';
									pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
									cVar16 = cRam0000000005e09062;
								}
								else {
									cVar16 = '\x01';
								}
								localNormal = pUVar14.upVector;
								if (cVar16 == '\0') {
									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
									cRam0000000005e09062 = '\x01';
									pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
								}
								Wardraft_Combat_CombatNetwork.SendLeaverDamaged(this,b,iVar3,0,0,iVar4,0,localPos,localNormal,true,pUVar14.zeroVector,0, b.lastWeapon,false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0, in_stack_fffffffffffffed8);
							}
						} while( true );
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_BlastKillsClaimed()
	{
		return this._BlastKillsClaimed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BlastKillsClaimed(int value)
	{
		this._BlastKillsClaimed_k__BackingField = value;
		return;
	}

	public void ClaimBlastKillFeedback(PlayerCombatState victim)
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		ulong uVar4;
		Il2CppObject *arg1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Func_bool__o *pSVar5;
		System_String_o *pSVar6;
		System_Collections_Generic_Dictionary_int__float__o *__this_00;
		float fVar7;
		undefined8 uStack_50;
		undefined8 uStack_48;
		System_String_o *pSStack_40;
		ulong uStack_38;
		int iStack_24;

		uStack_38 = 0;
		pSStack_40 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(victim,null);
		if (!bVar2) {
			if (victim == null) goto LAB_02bd61ec;
			if (((victim._IsLocal_k__BackingField == false) && (victim._PredictedDead_k__BackingField != false)) && (bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this,method_00), bVar2)) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
				if (pSVar5 != null) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar5 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
						if (pSVar5 == null) goto LAB_02bd61ec;
					}
					uVar4 = (*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
					if ((uVar4 & 1) != 0) {
						return;
					}
				}
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Loading_PlayerReady.get_Frozen();
				if (!bVar2) {
					if (this.predictedFeedback == null)
					{
		LAB_02bd61ec:
						ThrowNullReferenceException();
					}
					bVar2 = System_Collections_Generic_Dictionary<int,_float>.ContainsKey(this.predictedFeedback,victim._Actor_k__BackingField,  Method_System_Collections_Generic_Dictionary<int,_float>_ContainsKey__);
					if (!bVar2) {
						uStack_38 = 0;
						pSStack_40 = 0x0;
						iVar1 = victim._Actor_k__BackingField;
						iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method_01);
						fVar7 = UnityEngine_Time.get_time();
						pSStack_40 = "";
						func_0x026009b8(&pSStack_40);
						uStack_38 = uStack_38 & 0xffffffffffffff00;
						uStack_48._0_1_ = (undefined1)2;
						uStack_48._1_1_ = (undefined1)(2 >> 8);
						uStack_48._2_1_ = (undefined1)(2 >> 0x10);
						uStack_48._3_1_ = (undefined1)(2 >> 0x18);
						(this._LastPredictedKill_k__BackingField).cause = (undefined1)uStack_48;
						(this._LastPredictedKill_k__BackingField).self = (bool)uStack_48._1_1_;
						(this._LastPredictedKill_k__BackingField).headshot = (bool)uStack_48._2_1_;
						(this._LastPredictedKill_k__BackingField).field_0xb = uStack_48._3_1_;
						(this._LastPredictedKill_k__BackingField).time = fVar7;
						(this._LastPredictedKill_k__BackingField).victim = iVar1;
						(this._LastPredictedKill_k__BackingField).killer = iVar3;
						*(ulong *)&(this._LastPredictedKill_k__BackingField).thrown = uStack_38;
						(this._LastPredictedKill_k__BackingField).weapon = pSStack_40;
						func_0x026009b8(&(this._LastPredictedKill_k__BackingField).weapon,0);
						__this_00 = this.predictedFeedback;
						iVar1 = victim._Actor_k__BackingField;
						fVar7 = UnityEngine_Time.get_time();
						if (__this_00 == null) goto LAB_02bd61ec;
						System_Collections_Generic_Dictionary<int,_float>.set_Item(__this_00,iVar1,fVar7,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
						this._KillsPredicted_k__BackingField = this._KillsPredicted_k__BackingField + 1;
						this._BlastKillsClaimed_k__BackingField = this._BlastKillsClaimed_k__BackingField + 1;
						Wardraft_Combat_CombatNetwork.Raise<int,_bool>(this,this.KillPredictedLocal, victim._Actor_k__BackingField,false, Method_Wardraft_Combat_CombatNetwork_Raise<int,_bool>__);
						if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_Combat_KillChainLog.get_Enabled();
						if (bVar2) {
							pSVar6 = this.Name;
							iStack_24 = victim._Actor_k__BackingField;
							arg1 = func_0x02600b74(int_TypeInfo,&iStack_24);
							pSVar6 = System_String.Format("net={0} victim={1} (thrower feedback on the blast frame)",pSVar6,arg1);
							if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
							}
							Wardraft_Combat_KillChainLog.Log("blast-kill-claimed",pSVar6);
						}
					}
				}
			}
		}
		return;
	}

	public string get_RoomInstanceId()
	{
		long *plVar1;
		undefined8 *puVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;

		plVar1 = (long *)func_0x02600b70(this._Transport_k__BackingField, Wardraft_Combat_ICombatSessionId_TypeInfo);
		pSVar4 = "";
		if (plVar1 != (long *)0x0) {
			lVar5 = *plVar1;
			uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
			if (uVar6 != 0) {
				piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
				do {
					if (*(Wardraft_Combat_ICombatSessionId_c **)(piVar7 + -2) == Wardraft_Combat_ICombatSessionId_TypeInfo) {
						puVar2 = (undefined8 *)(lVar5 + (long)*piVar7 * 0x10 + 0x138);
						goto LAB_02bc5930;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			puVar2 = (undefined8 *)func_0x025e35b8(plVar1,Wardraft_Combat_ICombatSessionId_TypeInfo,0);
		LAB_02bc5930:
			pSVar3 = (*(code *)*puVar2)(plVar1,puVar2[1]);
			pSVar4 = "";
			if (pSVar3 != null) {
				pSVar4 = pSVar3;
			}
		}
		return pSVar4;
	}

	[CompilerGenerated]
	public int get_ImplausibleCount()
	{
		return this._ImplausibleCount_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ImplausibleCount(int value)
	{
		this._ImplausibleCount_k__BackingField = value;
		return;
	}

	private string ImplausibleMelee(int attacker, Vector3 origin, int bone, Vector3 localPos, bool thrown)
	{
		ushort uVar1;
		bool bVar2;
		int actor;
		Wardraft_Combat_PlayerCombatState_o *pWVar3;
		VirtualInvokeData *pVVar4;
		UnityEngine_Transform_o *pUVar5;
		Il2CppObject *arg0;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar7;
		MethodInfo *method_00;
		Wardraft_Combat_ICombatTransport_c *pWVar8;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar9;
		System_Single_array *pSVar10;
		System_String_o **ppSVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Combat_PlayerHitboxes_o *x;
		Wardraft_Combat_ICombatTransport_o *pWVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		float fStack_88;
		float fStack_84;

		fVar18 = origin.z;
		fVar19 = origin.y;
		fVar20 = origin.x;
		pMVar7 = (ulong)(uint)bone;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork.HitSanityChecks != true || thrown) || (fVar15 = fVar20 - (this._WorldOrigin_k__BackingField).x, fVar16 = fVar19 - (this._WorldOrigin_k__BackingField).y, fVar17 = fVar18 - (this._WorldOrigin_k__BackingField).z, fVar17 * fVar17 + fVar15 * fVar15 + fVar16 * fVar16 < 9.9999994e-11)) {
			return 0x0;
		}
		pWVar3 = Wardraft_Combat_CombatNetwork.FindPlayer(this,attacker,pMVar7);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar3,null);
		if ((bVar2) && (pWVar14 = this._Transport_k__BackingField, pWVar14 != null)) {
			pWVar8 = pWVar14.klass;
			uVar1._0_1_ = (pWVar8._2).rank;
			uVar1._1_1_ = (pWVar8._2).minimumAlignment;
			uVar12 = (ulong)uVar1;
			if (uVar12 != 0) {
				piVar13 = &((pWVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
						pVVar4 = pWVar8.vtable + (*piVar13 + 2);
						goto LAB_02bd1854;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Combat_ICombatTransport_TypeInfo,2);
		LAB_02bd1854:
			uVar12 = (*pVVar4.methodPtr)(pWVar14,attacker,pVVar4.method);
			if ((uVar12 & 1) == 0) {
				return "knife from a player not in this room";
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pMVar7 = extraout_x1;
		if (bVar2) {
			if (pWVar3 == null) goto LAB_02bd1bcc;
			pUVar5 = Wardraft_Combat_PlayerCombatState.get_Head(pWVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			pMVar7 = extraout_x1_00;
			if ((bVar2) && (pWVar3._IsDead_k__BackingField == false)) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
				if (pWVar9.LegacySanity == false) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar9 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
					}
					pSVar10 = pWVar9.SeenAgo;
					if (pSVar10 == null) goto LAB_02bd1bcc;
					fVar15 = Wardraft_Combat_PlayerCombatState.HeadDistanceWithin(pWVar3,origin, *(float *)((long)pSVar10.m_Items + ((long)((pSVar10.Length << 0x20) + -0x100000000) >> 0x1e)));
					pMVar7 = extraout_x1_04;
				}
				else {
					pUVar5 = Wardraft_Combat_PlayerCombatState.get_Head(pWVar3);
					if (pUVar5 == null) goto LAB_02bd1bcc;
					UVar21 = UnityEngine_Transform.get_position(pUVar5);
					pMVar7 = extraout_x1_01;
					fVar16 = fVar20 - UVar21.x;
					fVar17 = fVar19 - UVar21.y;
					fVar15 = fVar18 - UVar21.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar7 = extraout_x1_03;
					}
					fVar15 = SQRT(fVar15 * fVar15 + fVar16 * fVar16 + fVar17 * fVar17);
				}
				if (8.0 < fVar15) {
					fStack_84 = fVar15;
					arg0 = func_0x02600b74(float_TypeInfo,&fStack_84);
					ppSVar11 = &"knife {0:F1} m from its attacker";
					goto LAB_02bd1bb4;
				}
			}
		}
		actor = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar7);
		pWVar3 = Wardraft_Combat_CombatNetwork.FindPlayer(this,actor,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pUVar5 = 0x0;
		if (bVar2) {
			if (pWVar3 == null) goto LAB_02bd1bcc;
			x = pWVar3.hitboxes;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			pUVar5 = 0x0;
			if (bVar2) {
				if (pWVar3.hitboxes == null) goto LAB_02bd1bcc;
				pUVar5 = Wardraft_Combat_PlayerHitboxes.Bone(pWVar3.hitboxes,bone);
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (!bVar2) {
			return 0x0;
		}
		if (pUVar5 != null) {
			UVar21 = UnityEngine_Transform.TransformPoint(pUVar5,localPos.x,localPos.y,localPos.z);
			fVar15 = fVar20 - UVar21.x;
			fVar16 = fVar19 - UVar21.y;
			fVar17 = fVar18 - UVar21.z;
			if (fVar17 * fVar17 + fVar15 * fVar15 + fVar16 * fVar16 <= 64.0) {
				return 0x0;
			}
			UVar21 = UnityEngine_Transform.TransformPoint(pUVar5,localPos.x,localPos.y,localPos.z);
			fVar20 = fVar20 - UVar21.x;
			fVar19 = fVar19 - UVar21.y;
			fVar18 = fVar18 - UVar21.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_88 = SQRT(fVar18 * fVar18 + fVar20 * fVar20 + fVar19 * fVar19);
			arg0 = func_0x02600b74(float_TypeInfo,&fStack_88);
			ppSVar11 = &"knife {0:F1} m from where it hit";
		LAB_02bd1bb4:
			pSVar6 = System_String.Format(*ppSVar11,arg0);
			return pSVar6;
		}
		LAB_02bd1bcc:
		ThrowNullReferenceException();
	}

	private string ImplausibleExplosion(Vector3 position, int thrower)
	{
		bool bVar1;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		System_String_o *pSVar2;
		UnityEngine_Transform_o *pUVar3;
		Il2CppObject *arg0;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		float fStack_24;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_CombatNetwork.HitSanityChecks == false) {
			pSVar2 = 0x0;
		}
		else {
			__this_00 = Wardraft_Combat_CombatNetwork.FindPlayer(this,thrower,method);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
			pSVar2 = 0x0;
			if (bVar1) {
				if (__this_00 == null) {
		LAB_02bd3fd4:
					ThrowNullReferenceException();
				}
				pUVar3 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				pSVar2 = 0x0;
				if (bVar1) {
					pUVar3 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
					if (pUVar3 == null) goto LAB_02bd3fd4;
					UVar7 = UnityEngine_Transform.get_position(pUVar3);
					fVar4 = position.x - UVar7.x;
					fVar5 = position.y - UVar7.y;
					fVar6 = position.z - UVar7.z;
					pSVar2 = 0x0;
					if (22500.0 < fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5) {
						pUVar3 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
						if (pUVar3 == null) goto LAB_02bd3fd4;
						UVar7 = UnityEngine_Transform.get_position(pUVar3);
						fVar6 = position.x - UVar7.x;
						fVar5 = position.y - UVar7.y;
						fVar4 = position.z - UVar7.z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fStack_24 = SQRT(fVar4 * fVar4 + fVar6 * fVar6 + fVar5 * fVar5);
						arg0 = func_0x02600b74(float_TypeInfo,&fStack_24);
						pSVar2 = System_String.Format("explosion {0:F0} m from its thrower",arg0);
					}
				}
			}
		}
		return pSVar2;
	}

	[CompilerGenerated]
	public int get_GrenadesRefused()
	{
		return this._GrenadesRefused_k__BackingField;
	}

	[CompilerGenerated]
	private void set_GrenadesRefused(int value)
	{
		this._GrenadesRefused_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_GrenadeFlags()
	{
		return this._GrenadeFlags_k__BackingField;
	}

	[CompilerGenerated]
	private void set_GrenadeFlags(int value)
	{
		this._GrenadeFlags_k__BackingField = value;
		return;
	}

	private double LedgerNow()
	{
		int iVar1;
		int iVar2;
		float fVar3;
		double dVar4;

		dVar4 = UnityEngine_Time.get_realtimeSinceStartupAsDouble();
		iVar2 = this.hitchFrame;
		iVar1 = UnityEngine_Time.get_frameCount();
		if (iVar2 != iVar1) {
			iVar2 = UnityEngine_Time.get_frameCount();
			this.hitchFrame = iVar2;
			fVar3 = UnityEngine_Time.get_unscaledDeltaTime();
			if (0.5 < fVar3) {
				this.Grenades.LastHitchAt = dVar4;
			}
		}
		return dVar4;
	}

	private void HookItems()
	{
		Wardraft_Network_Items_ItemNetwork_o **ppWVar1;
		System_Action_NetworkedGrabbable__c *pSVar2;
		bool bVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_NetworkedGrabbable__o *pSVar6;
		System_Action_NetworkedGrabbable__o *pSVar7;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_NetworkedGrabbable__o **ppSVar8;
		Wardraft_Network_Items_ItemNetwork_o *pWVar9;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;

		pWVar9 = this.items;
		if (pWVar9 == null) {
			pWVar9 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		}
		__this_01 = this.hookedItems;
		if (pWVar9 != __this_01) {
			ppWVar1 = &this.hookedItems;
			if (__this_01 != null) {
				pSVar7 =  func_0x02600c80(System_Action<NetworkedGrabbable>_TypeInfo);
				System_Action<object>.ctor(pSVar7,this, (longlong)Method_Wardraft_Combat_CombatNetwork_OnRuntimeItemSpawned__, 0x0);
				Wardraft_Network_Items_ItemNetwork.remove_RuntimeItemSpawned(__this_01,pSVar7);
			}
			*ppWVar1 = pWVar9;
			func_0x026009b8(ppWVar1,pWVar9);
			pWVar9 = *ppWVar1;
			if (pWVar9 != null) {
				__this_00 =  func_0x02600c80(System_Action<NetworkedGrabbable>_TypeInfo);
				System_Action<object>.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_CombatNetwork_OnRuntimeItemSpawned__, 0x0);
				ppSVar8 = &pWVar9.RuntimeItemSpawned;
				pSVar7 = *ppSVar8;
				do {
					pSVar4 = System_Delegate.Combine(pSVar7,__this_00);
					pSVar2 = System_Action<NetworkedGrabbable>_TypeInfo;
					if (pSVar4 == null) {
						lVar5 = 0;
					}
					else {
						lVar5 = func_0x02600b70(pSVar4,System_Action<NetworkedGrabbable>_TypeInfo);
						if (lVar5 == 0) {
							ThrowInvalidCastException(pSVar4,pSVar2);
						}
					}
					pSVar6 = func_0x025c3720(ppSVar8,lVar5,pSVar7);
					bVar3 = pSVar7 != pSVar6;
					pSVar7 = pSVar6;
				} while (bVar3);
				return;
			}
		}
		return;
	}

	private void OnRuntimeItemSpawned(NetworkedGrabbable item)
	{
		undefined4 uVar1;
		ushort uVar2;
		ushort uVar3;
		uint uVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		int iVar9;
		int iVar10;
		uint uVar11;
		Wardraft_Combat_GrenadeLedger_Spawner_o *pWVar12;
		Il2CppObject *__this_00;
		VirtualInvokeData *pVVar13;
		long *plVar14;
		Il2CppObject **ppIVar15;
		Wardraft_Network_Items_NetworkedGrabbable_o *extraout_x1;
		Wardraft_Network_Items_NetworkedGrabbable_o *method_00;
		MethodInfo *method_01;
		Il2CppClass *pIVar16;
		MethodInfo *method_02;
		long lVar17;
		uint uVar18;
		System_Collections_Generic_IEqualityComparer_TKey__c *pSVar19;
		System_Int32_array *pSVar20;
		ulonglong uVar21;
		ulong uVar22;
		int *piVar23;
		int *piVar24;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		System_Collections_Generic_Dictionary_int__GrenadeLedger_Fact__o *pSVar25;
		Wardraft_Combat_GrenadeLedger_o *__this_02;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSVar26;
		uint uVar27;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar28;
		double now;
		int iStack_64;

		method_00 = item;
		__this_01 = this.hookedItems;
		bVar5 = Wardraft_Combat_CombatNetwork.get_Online(this,method_00);
		if (!bVar5) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(item,null);
		if (__this_01 == null) {
			return;
		}
		if (bVar5) {
			return;
		}
		iVar7 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(__this_01,item);
		if (iVar7 != 0x386) {
			return;
		}
		if (item == null) {
		LAB_02bd6350:
			ThrowNullReferenceException();
		}
		iVar7 = item.itemId;
		__this_02 = this.Grenades;
		iVar8 = Wardraft_Network_Items_ItemNetwork.SpawnerOfId(iVar7);
		iVar9 = Wardraft_Network_Items_ItemNetwork.RuntimeSender(__this_01,item);
		iVar10 = Wardraft_Weapons_GrenadeRules.PerLife();
		bVar5 = Wardraft_Network_Items_ItemNetwork.get_InJoinWindow(__this_01);
		now = Wardraft_Combat_CombatNetwork.LedgerNow(this,method_01);
		if (__this_02 == null) goto LAB_02bd6350;
		if ((iVar7 < 1) || (iVar8 < 1)) {
			return;
		}
		if (__this_02.facts == null) {
		LAB_02bf96b0:
			ThrowNullReferenceException();
		}
		method_02 = Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>_ContainsKey__;
		bVar6 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(__this_02.facts,iVar7,  Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>_ContainsKey__);
		if (bVar6) {
			return;
		}
		if (iVar9 == iVar8) {
			pWVar12 = Wardraft_Combat_GrenadeLedger.Get(__this_02,iVar8,now,method_02);
			pSVar25 = __this_02.facts;
			__this_00 = func_0x02600c80(Wardraft_Combat_GrenadeLedger_Fact_TypeInfo);
			System_Object.ctor(__this_00);
			if ((__this_00 == null) || (*(int *)&__this_00[1].klass = iVar8, pWVar12 == null)) goto LAB_02bf96b0;
			*(int *)((long)&__this_00[1].klass + 4) = pWVar12.budget;
			*(int *)&__this_00[1].monitor = iVar10;
			*(bool *)((long)&__this_00[1].monitor + 4) = pWVar12.dead;
		}
		else {
			if (!bVar5) {
				return;
			}
			pSVar25 = __this_02.facts;
			__this_00 = func_0x02600c80(Wardraft_Combat_GrenadeLedger_Fact_TypeInfo);
			System_Object.ctor(__this_00);
			if (__this_00 == null) goto LAB_02bf96b0;
			*(int *)&__this_00[1].klass = iVar8;
			*(undefined1 *)((long)&__this_00[1].monitor + 6) = 1;
		}
		if (pSVar25 == null) goto LAB_02bf96b0;
		lVar17 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_GrenadeLedger_Fact>_set_Item__ + 0x20) + 0xc0) + 0x100);
		pSVar25._version = pSVar25._version + 1;
		iStack_64 = iVar7;
		if (pSVar25._buckets == null) {
			FUN_042590fc(pSVar25,0,*(undefined8 *)(*(long *)(*(long *)(lVar17 + 0x20) + 0xc0) + 0x10));
		}
		pSVar26 = pSVar25._comparer;
		pSVar28 = pSVar25._entries;
		if (pSVar26 == null) {
			uVar11 = FUN_04b4d098(&iStack_64, *(undefined8 *)(*(long *)(*(long *)(lVar17 + 0x20) + 0xc0) + 0x178));
		}
		else {
			pIVar16 = *(Il2CppClass **)(*(long *)(*(long *)(lVar17 + 0x20) + 0xc0) + 8);
			if (((pIVar16._2).field_0x6d & 1) == 0) {
				pIVar16 = func_0x025e34b4(pIVar16);
			}
			pSVar19 = pSVar26.klass;
			uVar2._0_1_ = (pSVar19._2).rank;
			uVar2._1_1_ = (pSVar19._2).minimumAlignment;
			uVar22 = (ulong)uVar2;
			if (uVar22 != 0) {
				piVar23 = &((pSVar19._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == pIVar16) {
						pVVar13 = pSVar19.vtable + (*piVar23 + 1);
						goto LAB_042592cc;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar13 = (VirtualInvokeData *)func_0x025e35b8(pSVar26,pIVar16,1);
		LAB_042592cc:
			uVar11 = (*pVVar13.methodPtr)(pSVar26,iVar7,pVVar13.method);
		}
		pSVar20 = pSVar25._buckets;
		if (pSVar20 == null) goto LAB_04259668;
		uVar27 = (uint)pSVar20.Length;
		uVar11 = uVar11 & 0x7fffffff;
		iVar7 = 0;
		if (uVar27 != 0) {
			iVar7 = (int)uVar11 / (int)uVar27;
		}
		uVar18 = uVar11 - iVar7 * uVar27;
		if (uVar27 <= uVar18) {
		LAB_04259664:
			ThrowIndexOutOfRangeException();
		}
		piVar23 = pSVar20.m_Items + uVar18;
		uVar27 = *piVar23 - 1;
		if (pSVar26 == null) {
			if (pSVar28 == null) goto LAB_04259668;
			uVar21 = pSVar28.Length;
			uVar18 = (uint)uVar21;
			if (uVar27 < uVar18) {
				iVar7 = 0;
				do {
					uVar18 = (uint)uVar21;
					if (pSVar28[(int)uVar27].hashCode == uVar11) {
						plVar14 = (long *)func_0x030c64b0(*(undefined8 *) (*(long *)(*(long *)(lVar17 + 0x20) + 0xc0) + 0x18));
						if ((uint)pSVar28.Length <= uVar27) goto LAB_04259664;
						if (plVar14 == (long *)0x0) goto LAB_04259668;
						uVar22 = (**(code **)(*plVar14 + 0x1b8)) (plVar14,*(undefined4 *)&pSVar28[(int)uVar27].key,iStack_64, *(undefined8 *)(*plVar14 + 0x1c0));
						if ((uVar22 & 1) != 0) {
							if ((uint)pSVar28.Length <= uVar27) goto LAB_04259664;
							ppIVar15 = &pSVar28[(int)uVar27].value;
							*ppIVar15 = __this_00;
							goto LAB_04259620;
						}
						uVar18 = (uint)pSVar28.Length;
					}
					if (uVar18 <= uVar27) goto LAB_04259664;
					uVar27 = pSVar28[(int)uVar27].next;
					if ((int)uVar18 <= iVar7) {
						FUN_04b72008(0);
					}
					uVar21 = pSVar28.Length;
					iVar7 = iVar7 + 1;
					uVar18 = (uint)uVar21;
				} while (uVar27 < uVar18);
			}
		}
		else {
			if (pSVar28 == null) goto LAB_04259668;
			uVar21 = pSVar28.Length;
			uVar18 = (uint)uVar21;
			if (uVar27 < uVar18) {
				iVar7 = 0;
				do {
					iVar8 = iStack_64;
					uVar18 = (uint)uVar21;
					if (pSVar28[(int)uVar27].hashCode == uVar11) {
						pIVar16 = *(Il2CppClass **)(*(long *)(*(long *)(lVar17 + 0x20) + 0xc0) + 8);
						uVar1 = *(undefined4 *)&pSVar28[(int)uVar27].key;
						if (((pIVar16._2).field_0x6d & 1) == 0) {
							pIVar16 = func_0x025e34b4(pIVar16);
						}
						pSVar19 = pSVar26.klass;
						uVar3._0_1_ = (pSVar19._2).rank;
						uVar3._1_1_ = (pSVar19._2).minimumAlignment;
						uVar22 = (ulong)uVar3;
						if (uVar22 != 0) {
							piVar24 = &((pSVar19._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar24 + -2)).interfaceType == pIVar16) {
									pVVar13 = pSVar19.vtable + *piVar24;
									goto LAB_042593bc;
								}
								uVar22 = uVar22 - 1;
								piVar24 = piVar24 + 4;
							} while (uVar22 != 0);
						}
						pVVar13 = (VirtualInvokeData *)func_0x025e35b8(pSVar26,pIVar16,0);
		LAB_042593bc:
						uVar22 = (*pVVar13.methodPtr)(pSVar26,uVar1,iVar8,pVVar13.method);
						if ((uVar22 & 1) != 0) {
							if (uVar27 < (uint)pSVar28.Length) {
								ppIVar15 = &pSVar28[(int)uVar27].value;
								*ppIVar15 = __this_00;
		LAB_04259620:
								func_0x026009b8(ppIVar15,__this_00);
								return;
							}
							goto LAB_04259664;
						}
						uVar18 = (uint)pSVar28.Length;
					}
					if (uVar18 <= uVar27) goto LAB_04259664;
					uVar27 = pSVar28[(int)uVar27].next;
					if ((int)uVar18 <= iVar7) {
						FUN_04b72008(0);
					}
					uVar21 = pSVar28.Length;
					iVar7 = iVar7 + 1;
					uVar18 = (uint)uVar21;
				} while (uVar27 < uVar18);
			}
		}
		if (pSVar25._freeCount < 1) {
			uVar27 = pSVar25._count;
			if (uVar27 == uVar18) {
				FUN_04259a04(pSVar25,*(undefined8 *)(*(long *)(*(long *)(lVar17 + 0x20) + 0xc0) + 0x1a0));
				pSVar20 = pSVar25._buckets;
				pSVar25._count = uVar27 + 1;
				if (pSVar20 == null) goto LAB_04259668;
				uVar18 = (uint)pSVar20.Length;
				iVar7 = 0;
				if (uVar18 != 0) {
					iVar7 = (int)uVar11 / (int)uVar18;
				}
				uVar4 = uVar11 - iVar7 * uVar18;
				if (uVar18 <= uVar4) goto LAB_04259664;
				pSVar28 = pSVar25._entries;
				piVar23 = pSVar20.m_Items + uVar4;
			}
			else {
				pSVar28 = pSVar25._entries;
				pSVar25._count = uVar27 + 1;
			}
			if (pSVar28 == null) {
		LAB_04259668:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar28.Length <= uVar27) goto LAB_04259664;
			lVar17 = (long)(int)uVar27;
		}
		else {
			pSVar25._freeCount = pSVar25._freeCount + -1;
			uVar27 = pSVar25._freeList;
			if ((uint)pSVar28.Length <= uVar27) goto LAB_04259664;
			lVar17 = (long)(int)uVar27;
			pSVar25._freeList = pSVar28[lVar17].next;
		}
		pSVar28[lVar17].hashCode = uVar11;
		pSVar28[lVar17].next = *piVar23 + -1;
		ppIVar15 = &pSVar28[lVar17].value;
		*ppIVar15 = __this_00;
		*(int *)&pSVar28[lVar17].key = iStack_64;
		func_0x026009b8(ppIVar15,__this_00);
		*piVar23 = uVar27 + 1;
		return;
	}

	private string GrenadeRefused(int sender, int id)
	{
		int iVar1;
		undefined1 auVar2 [16];
		System_String_o *pSVar3;
		bool bVar4;
		uint localActor;
		System_Func_int__bool__o *__this_00;
		System_String_o *kind;
		System_String_o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		ulong extraout_x1_01;
		ulong extraout_x1_02;
		ulong uVar6;
		MethodInfo *extraout_x1_03;
		System_Func_CombatNetwork__int__GrenadeLedger_Copy__o *pSVar7;
		ulong uVar8;
		undefined8 uVar9;
		Wardraft_Combat_GrenadeLedger_o *__this_01;
		MethodInfo *pMVar10;
		Wardraft_Network_Items_ItemNetwork_o *__this_02;
		undefined1 auVar11 [16];
		Wardraft_Combat_GrenadeLedger_Copy_o copy;

		pMVar10 = (ulong)(uint)sender;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar10 = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork.HitSanityChecks != false) && (bVar4 = Wardraft_Combat_CombatNetwork.get_Online(this,pMVar10), bVar4)) {
			uVar6 = extraout_x1_01;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar6 = extraout_x1_02;
			}
			uVar8 = 0;
			if (id < 1) {
				auVar2._8_8_ = 0;
				auVar2._0_8_ = uVar6;
				auVar11 = auVar2 << 0x40;
			}
			else {
				auVar11._8_8_ = 0;
				auVar11._0_8_ = uVar6;
				auVar11 = auVar11 << 0x40;
				pSVar7 = Wardraft_Combat_CombatNetwork.GrenadeLookup;
				if (pSVar7 != null) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar7 = Wardraft_Combat_CombatNetwork.GrenadeLookup;
						if (pSVar7 == null) goto LAB_02bd421c;
					}
					auVar11 = (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,this,id,pSVar7.method);
					uVar8 = auVar11._8_8_ & 0xffffffff;
				}
			}
			pMVar10 = auVar11._8_8_;
			uVar9 = auVar11._0_8_;
			__this_02 = this.items;
			if (__this_02 == null) {
				__this_02 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			}
			__this_01 = this.Grenades;
			localActor = Wardraft_Combat_CombatNetwork.get_LocalActor(this,pMVar10);
			pMVar10 = (ulong)localActor;
			__this_00 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
			System_Func<int,_bool>.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_CombatNetwork_<GrenadeRefused>b__479_0__, 0x0);
			if (__this_02 == null) {
				bVar4 = false;
			}
			else {
				bVar4 = Wardraft_Network_Items_ItemNetwork.get_InJoinWindow(__this_02);
			}
			if (__this_01 == null) {
		LAB_02bd421c:
				ThrowNullReferenceException();
			}
			copy.authority = (int)uVar8;
			copy.found = (bool)(char)uVar9;
			copy.live = (bool)(char)((ulong)uVar9 >> 8);
			copy._2_2_ = (short)((ulong)uVar9 >> 0x10);
			copy.runner = (int)((ulong)uVar9 >> 0x20);
			kind = Wardraft_Combat_GrenadeLedger.Check(__this_01,id,sender,localActor,copy,__this_00,bVar4);
			if (kind != null) {
				this._GrenadesRefused_k__BackingField = this._GrenadesRefused_k__BackingField + 1;
				Wardraft_Combat_CombatNetwork.FlagGrenade(this,sender,kind,pMVar10);
				pSVar3 = "grenade ";
				if ((pSVar3 == null) || (pSVar3._stringLength == 0)) {
					bVar4 = true;
				}
				else {
					bVar4 = false;
				}
				if ((kind == null) || (kind._stringLength == 0)) {
					kind = pSVar3;
					if (bVar4) {
						kind = string.Empty;
					}
				}
				else if (!bVar4) {
					iVar1 = pSVar3._stringLength;
					pSVar5 = func_0x026167fc(kind._stringLength + iVar1);
					FUN_049b0c54(pSVar5,0,pSVar3);
					FUN_049b0c54(pSVar5,iVar1,kind);
					kind = pSVar5;
				}
				return kind;
			}
		}
		return 0x0;
	}

	private void FlagGrenade(int sender, string kind)
	{
		System_String_o *match;
		int iVar1;
		bool bVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_String_o *pSVar3;
		System_String_array *values;
		System_String_o *pSVar4;
		MethodInfo *in_x4;
		System_Collections_Generic_Queue_WardraftHubLink_PendingFlag__o *pSVar5;
		System_Func_int__string__o *pSVar6;
		System_Func_string__o *pSVar7;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_String_o *pSStack_68;
		System_String_o *pSStack_60;
		undefined8 uStack_58;

		pSVar6 = Wardraft_Backend_PlayerReports.PlayFabIdOfActor;
		if (pSVar6 == null) {
			pSVar3 = 0x0;
		}
		else {
			pSVar3 =  (*(code *)pSVar6.invoke_impl)(pSVar6.method_code,sender,pSVar6.method);
		}
		pSVar4 = "";
		if (pSVar3 != null) {
			pSVar4 = pSVar3;
		}
		pSVar7 = Wardraft_Player_MovementWatchHooks.SessionName;
		if (pSVar7 == null) {
			pSVar3 = 0x0;
		}
		else {
			pSVar3 = (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pSVar7.method);
		}
		match = "";
		if (pSVar3 != null) {
			match = pSVar3;
		}
		if (pSVar4 != null) {
			if (pSVar4._stringLength == 0) {
				return;
			}
			__this_00 = this.grenadeFlagged;
			values = func_0x02600adc(string___TypeInfo,5);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = match;
					func_0x026009b8(values.m_Items,match);
					if (1 < (uint)values.Length) {
						values[1] = "|";
						func_0x026009b8(values.m_Items + 1);
						if (2 < (uint)values.Length) {
							values[2] = pSVar4;
							func_0x026009b8(values.m_Items + 2,pSVar4);
							if (3 < (uint)values.Length) {
								values[3] = "|";
								func_0x026009b8(values.m_Items + 3);
								if (4 < (uint)values.Length) {
									values[4] = kind;
									func_0x026009b8(values.m_Items + 4,kind);
									pSVar3 = System_String.Concat(values);
									if (__this_00 == null) goto LAB_02bd665c;
									bVar2 = System_Collections_Generic_HashSet<object>.Add(__this_00,pSVar3,  Method_System_Collections_Generic_HashSet<string>_Add__);
									if (!bVar2) {
										return;
									}
									this._GrenadeFlags_k__BackingField = this._GrenadeFlags_k__BackingField + 1;
									iVar1 = this._GrenadesRefused_k__BackingField;
									if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar3 = Wardraft_Combat_CombatNetwork.GrenadeDetails(pSVar4,kind,iVar1,match,in_x4);
									if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo);
									}
									pSVar4 = "grenade_limit";
									if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar5 = Wardraft_Hub_WardraftHubLink.pendingFlags;
									if (pSVar5 == null) {
		LAB_0287909c:
										ThrowNullReferenceException();
									}
									iVar1 = *(int *)(pSVar5 + 0x20);
									if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (iVar1 < 0x1e) {
										pSVar5 = Wardraft_Hub_WardraftHubLink.pendingFlags;
										pSStack_60 = 0x0;
										uStack_58 = 0;
										pSStack_68 = pSVar4;
										func_0x026009b8(&pSStack_68,pSVar4);
										pSStack_60 = pSVar3;
										func_0x026009b8(&pSStack_60,pSVar3);
										uStack_58 = CONCAT44(uStack_58._4_4_,2);
										if (pSVar5 ==  0x0) goto LAB_0287909c;
										System_Collections_Generic_Queue<WardraftHubLink_PendingFlag>.Enqueue(pSVar5, &stack0xffffffffffffffb0,  Method_System_Collections_Generic_Queue<WardraftHubLink_PendingFlag>_Enqueue__);
										Wardraft_Hub_WardraftHubLink_LinkRunner.Ensure(method_00);
										Wardraft_Hub_WardraftHubLink.PumpFlags(method_01);
									}
									else {
										if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar1 = Wardraft_Hub_WardraftHubLink. _FlagsDropped_k__BackingField;
										if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Hub_WardraftHubLink. _FlagsDropped_k__BackingField = iVar1 + 1;
										pSVar3 = System_String.Concat("[Hub] flag dropped (queue full): ",pSVar4," ",pSVar3);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.LogWarning(pSVar3);
									}
									return;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02bd665c:
		ThrowNullReferenceException();
	}

	public static string GrenadeDetails(string playFabId, string kind, int refused, string match)
	{
		System_String_array *values;
		System_String_o *pSVar1;
		int iStack_34;

		iStack_34 = refused;
		values = func_0x02600adc(string___TypeInfo,8);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "OFFENDER pf=";
				func_0x026009b8(values.m_Items);
				if (1 < (uint)values.Length) {
					values[1] = playFabId;
					func_0x026009b8(values.m_Items + 1,playFabId);
					if (2 < (uint)values.Length) {
						values[2] = " kind=";
						func_0x026009b8(values.m_Items + 2);
						if (3 < (uint)values.Length) {
							values[3] = kind;
							func_0x026009b8(values.m_Items + 3,kind);
							if (4 < (uint)values.Length) {
								values[4] = " n=";
								func_0x026009b8(values.m_Items + 4);
								pSVar1 = System_Int32.ToString((int)&iStack_34);
								if (5 < (uint)values.Length) {
									values[5] = pSVar1;
									func_0x026009b8(values.m_Items + 5,pSVar1);
									if (6 < (uint)values.Length) {
										values[6] = " match=";
										func_0x026009b8(values.m_Items + 6);
										if (7 < (uint)values.Length) {
											values[7] = match;
											func_0x026009b8(values.m_Items + 7,match);
											pSVar1 = System_String.Concat(values);
											return pSVar1;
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
		ThrowNullReferenceException();
	}

	private void NoteImplausible(int attacker, string why)
	{
		bool bVar1;
		float value;
		float fStack_24;

		fStack_24 = 0.0;
		this._ImplausibleCount_k__BackingField = this._ImplausibleCount_k__BackingField + 1;
		value = UnityEngine_Time.get_realtimeSinceStartup();
		if (this.implausibleLogAt == null) {
		LAB_02bd1c98:
			ThrowNullReferenceException();
		}
		bVar1 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.implausibleLogAt,attacker,&fStack_24,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
		if ((!bVar1) || (5.0 <= value - fStack_24)) {
			if (this.implausibleLogAt == null) goto LAB_02bd1c98;
			System_Collections_Generic_Dictionary<int,_float>.set_Item(this.implausibleLogAt,attacker,value,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
		}
		return;
	}

	private static void .cctor()
	{
		UnityEngine_Vector3_array *pUVar1;
		UnityEngine_Quaternion_array *pUVar2;
		System_Single_array *array;
		System_Single_array **ppSVar3;
		UnityEngine_RaycastHit_array *pUVar4;
		UnityEngine_Quaternion_array **ppUVar5;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar6;
		UnityEngine_RaycastHit_array **ppUVar7;

		pUVar1 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x10);
		Wardraft_Combat_CombatNetwork.poseP = pUVar1;
		func_0x026009b8(Wardraft_Combat_CombatNetwork_TypeInfo.static_fields,pUVar1);
		pUVar2 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,0x10);
		ppUVar5 = &Wardraft_Combat_CombatNetwork.poseQ;
		*ppUVar5 = pUVar2;
		func_0x026009b8(ppUVar5,pUVar2);
		pWVar6 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
		pWVar6.LateCorpseFix = true;
		pWVar6._LastLandedFrame_k__BackingField = -1;
		pWVar6.PredictKills = true;
		pWVar6.SendKillPredicted = false;
		pWVar6.ObserveKillPredicted = false;
		pWVar6.HitSanityChecks = true;
		array = func_0x02600adc(float___TypeInfo,6);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_40BEA80FCDAACEB7A28CF47A5F95B86C3830762C7F4156E65258E4C252263D30);
		ppSVar3 = &Wardraft_Combat_CombatNetwork.SeenAgo;
		*ppSVar3 = array;
		func_0x026009b8(ppSVar3,array);
		pUVar4 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,8);
		ppUVar7 = &Wardraft_Combat_CombatNetwork.losHits;
		*ppUVar7 = pUVar4;
		func_0x026009b8(ppUVar7,pUVar4);
		Wardraft_Combat_CombatNetwork.LeaverLayoutFix = true;
		return;
	}

	[CompilerGenerated]
	private string <Describe>b__326_0(int a)
	{
		bool bVar1;
		System_String_o *pSVar2;
		int iStack_14;

		iStack_14 = a;
		pSVar2 = Wardraft_Combat_CombatNetwork.PlayerName(this,a,method);
		bVar1 = System_String.IsNullOrEmpty(pSVar2);
		if (bVar1) {
			pSVar2 = System_Int32.ToString((int)&iStack_14);
			pSVar2 = System_String.Concat("Player ",pSVar2);
		}
		return pSVar2;
	}

	[CompilerGenerated]
	private bool <GrenadeRefused>b__479_0(int a)
	{
		ushort uVar1;
		undefined1 uVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Combat_ICombatTransport_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Combat_ICombatTransport_o *pWVar7;

		pWVar7 = this._Transport_k__BackingField;
		if (pWVar7 == null) {
			return true;
		}
		pWVar4 = pWVar7.klass;
		uVar1._0_1_ = (pWVar4._2).rank;
		uVar1._1_1_ = (pWVar4._2).minimumAlignment;
		uVar5 = (ulong)uVar1;
		if (uVar5 != 0) {
			piVar6 = &((pWVar4._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
					pVVar3 = pWVar4.vtable + (*piVar6 + 2);
					goto LAB_02bd6b80;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pVVar3 = (VirtualInvokeData *)func_0x025e35b8(pWVar7,Wardraft_Combat_ICombatTransport_TypeInfo,2);
		LAB_02bd6b80:
		uVar2 = (*pVVar3.methodPtr)(pWVar7,a,pVVar3.method);
		return (bool)uVar2;
	}
}

