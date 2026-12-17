// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class MovementWatch.Watched // TypeDefIndex: 233
{
	// Fields
	public MovementTracker tracker; // 0x10
	public int key; // 0x18
	public int body; // 0x1C
	public bool keyKnown; // 0x20
	public readonly Queue<double> excuses; // 0x28
	public bool near; // 0x30
	public float ground; // 0x34
	public double nearAt; // 0x38
	public Vector3 lastHead; // 0x40
	public double seenAt; // 0x50
	public double stateExcusedAt; // 0x58
	public int confirmed; // 0x60
	[TupleElementNames(new[] { "kind", "value" })]
	public readonly List<ValueTuple<MoveKind, float>> pending; // 0x68
	public bool liveRefSet; // 0x70
	public Vector3 liveRefL; // 0x74
	public Vector3 liveRefR; // 0x80
	public bool poseRefSet; // 0x8C
	public Vector3 poseRefHead; // 0x90
	public Vector3 poseRefL; // 0x9C
	public Vector3 poseRefR; // 0xA8
	public Quaternion poseRefRotation; // 0xB4

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_Queue_double__o *__this_00;
		System_Collections_Generic_List_ValueTuple_MoveKind__float___o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Queue<double>_TypeInfo,method);
		System_Collections_Generic_Queue<double>.ctor(__this_00,Method_System_Collections_Generic_Queue<double>__ctor__);
		this.excuses = __this_00;
		func_0x026009b8(&this.excuses,__this_00);
		this.ground = INFINITY;
		this.nearAt = -1.79769313486232e+308;
		this.stateExcusedAt = -1.79769313486232e+308;
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<MoveKind,_float>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<Int32Enum,_float>>.ctor(__this_01,  Method_System_Collections_Generic_List<ValueTuple<MoveKind,_float>>__ctor__);
		this.pending = __this_01;
		func_0x026009b8(&this.pending,__this_01);
		return;
	}
}

// Namespace: Wardraft.Player
public sealed class MovementWatch : MonoBehaviour // TypeDefIndex: 234
{
	// Fields
	[CompilerGenerated]
	private static MovementWatch <Instance>k__BackingField; // 0x0
	public const float SurfaceReach = 2.2;
	public const float SurfaceBelow = 3;
	public const float CableReach = 2.5;
	public const float GroundSearch = 500;
	public const float BlastRadius = 13;
	public const float BlastGraceSeconds = 6;
	public const int MaxExcusesPerMinute = 12;
	public const double StateExcuseCarrySeconds = 3;
	private const float NearInterval = 0.1;
	private readonly Dictionary<int, MovementWatch.Watched> watched; // 0x20
	private readonly List<WatchedPlayer> remotes; // 0x28
	private readonly HashSet<Transform> playerRoots; // 0x30
	private readonly HashSet<string> reportedKeys; // 0x38
	private readonly HashSet<string> idSpoofSent; // 0x40
	private readonly Collider[] hits; // 0x48
	private readonly RaycastHit[] rayHits; // 0x50
	private readonly List<int> gone; // 0x58
	private MovementWatch.Watched self; // 0x60
	private int selfConfirmed; // 0x68
	private string session; // 0x70
	private string reportSession; // 0x78
	private int sessionStamp; // 0x80
	private int hostActor; // 0x84
	private bool isHost; // 0x88
	private double lastFrameAt; // 0x90
	private readonly Collider[] wideHits; // 0x98
	private DateTime lastFrameUtc; // 0xA0
	private const double AwaySeconds = 2;
	[CompilerGenerated]
	private static int <Restarts>k__BackingField; // 0x8
	private CombatNetwork hookedCombat; // 0xA8
	private int selfTeleports; // 0xB0
	[CompilerGenerated]
	private static int <Reports>k__BackingField; // 0xC
	[CompilerGenerated]
	private static int <IdSpoofReports>k__BackingField; // 0x10
	public const float LobbyViewRadius = 40;
	public const int RemoteSeverity = 1;
	public const string HostMark = " by=host";
	private static int standMask; // 0x14

	// Properties
	public static MovementWatch Instance { get; set; }
	public static int Restarts { get; set; }
	public static int Reports { get; set; }
	public static int IdSpoofReports { get; set; }
	private static double Now { get; }
	private static int StandMask { get; }

	// Methods

	[CompilerGenerated]
	public static MovementWatch get_Instance()
	{
		return Wardraft_Player_MovementWatch._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(MovementWatch value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_MovementWatch_StaticFields *pWVar4;

		Wardraft_Player_MovementWatch._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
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
	public static int get_Restarts()
	{
		return Wardraft_Player_MovementWatch._Restarts_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Restarts(int value)
	{
		Wardraft_Player_MovementWatch._Restarts_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Reports()
	{
		return Wardraft_Player_MovementWatch._Reports_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Reports(int value)
	{
		Wardraft_Player_MovementWatch._Reports_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_IdSpoofReports()
	{
		return Wardraft_Player_MovementWatch._IdSpoofReports_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_IdSpoofReports(int value)
	{
		Wardraft_Player_MovementWatch._IdSpoofReports_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Player_MovementWatch_StaticFields *pWVar4;
		Wardraft_Player_MovementWatch_o *pWVar5;

		pWVar5 = Wardraft_Player_MovementWatch._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[MovementWatch]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<MovementWatch>__);
			Wardraft_Player_MovementWatch._Instance_k__BackingField = pWVar5;
			pWVar4 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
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

	private static double get_Now()
	{
		double dVar1;

		if (pcRam0000000005e1b190 == (code *)0x0) {
			pcRam0000000005e1b190 = (code *)func_0x026009d0(&UNK_01181e9a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701669204} */);
		}
		dVar1 = (double)(*pcRam0000000005e1b190)();
		return dVar1;
	}

	private static bool RoundRunning()
	{
		bool bVar1;
		Wardraft_Match_MatchDirector_o *this;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			bVar1 = Wardraft_Match_MatchDirector.get_Running(this);
			if (bVar1) {
				return (this._Phase_k__BackingField & 0xfe) == 2;
			}
		}
		return false;
	}

	private void Update()
	{
		uint uVar1;
		UnityEngine_Vector3_o left;
		UnityEngine_Vector3_o right;
		float x;
		undefined8 uVar2;
		undefined8 uVar3;
		float y;
		float z;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		int iVar16;
		UnityEngine_Transform_o *pUVar17;
		bool bVar18;
		bool bVar19;
		bool updated;
		int iVar20;
		int iVar21;
		uint uVar22;
		System_String_o *pSVar23;
		System_DateTime_o d1;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		System_String_o *pSVar24;
		System_Collections_Generic_Dictionary_int__MovementWatch_Watched__o *__this_01;
		Wardraft_Player_MovementWatch_Watched_o *__this_02;
		Wardraft_Combat_PlayerCombatState_o *__this_03;
		Wardraft_Player_MovementWatch_o *__this_04;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar25;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_05;
		MethodInfo *pMVar26;
		Wardraft_Player_WatchedPlayer_o *p;
		UnityEngine_Transform_o *method_06;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		System_Func_string__o *pSVar27;
		System_Func_int__o *pSVar28;
		Wardraft_Player_MovementWatchHooks_StaticFields *pWVar29;
		System_Func_bool__o *pSVar30;
		System_Action_List_WatchedPlayer___o *pSVar31;
		Wardraft_Player_MovementWatch_StaticFields *pWVar32;
		System_ValueTuple_MoveKind__float__array *pSVar33;
		System_Collections_Generic_List_int__o *pSVar34;
		System_Int32_array *pSVar35;
		System_Collections_Generic_List_WatchedPlayer__o *pSVar36;
		System_DateTime_o d2;
		System_String_o **ppSVar37;
		System_Collections_Generic_List_ValueTuple_MoveKind__float___o *__this_05;
		Wardraft_Player_MovementTracker_o *pWVar38;
		Wardraft_Combat_CombatNetwork_o *core;
		double dVar39;
		float heightAboveGround;
		double dVar40;
		double dVar41;
		undefined1 auVar42 [16];
		UnityEngine_Vector3_o head;
		UnityEngine_Vector3_o head_00;
		UnityEngine_Vector3_o head_01;
		UnityEngine_Quaternion_o headRotation;
		Wardraft_Player_WatchedPlayer_o WStack_330;
		Wardraft_Player_WatchedPlayer_o WStack_2d0;
		Wardraft_Player_WatchedPlayer_o WStack_270;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o aSStack_210 [2];
		undefined1 auStack_1a0 [16];
		undefined8 uStack_190;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_180;
		Wardraft_Player_MovementWatch_Watched_o *pWStack_158;
		System_String_o *pSStack_150;
		System_String_o *pSStack_148;
		System_String_o *pSStack_140;
		System_Collections_Generic_List_Enumerator_T__o SStack_130;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		System_String_o *pSStack_e0;
		System_String_o *pSStack_d8;
		System_String_o *pSStack_d0;
		UnityEngine_Transform_o *pUStack_c8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_c0;
		System_TimeSpan_o SStack_a8;

		SStack_a8._ticks = 0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._dictionary = 0x0;
		SStack_c0._currentValue = 0x0;
		pSStack_148 = 0x0;
		pSStack_150 = 0x0;
		pSStack_140 = 0x0;
		pWStack_158 = 0x0;
		SStack_180._getEnumeratorRetType = 0;
		SStack_180._36_4_ = 0;
		pSStack_d8 = 0x0;
		pSStack_e0 = 0x0;
		pUStack_c8 = 0x0;
		pSStack_d0 = 0x0;
		uStack_f8 = 0;
		uStack_100 = 0;
		uStack_e8 = 0;
		uStack_f0 = 0;
		uStack_118 = 0;
		SStack_130._current = 0x0;
		uStack_108 = 0;
		uStack_110 = 0;
		SStack_130._index = 0;
		SStack_130._version = 0;
		SStack_130._list = 0x0;
		SStack_180._version = 0;
		SStack_180._index = 0;
		SStack_180._dictionary = 0x0;
		SStack_180._current.value = 0x0;
		SStack_180._current.key = 0x0;
		auStack_1a0._0_8_ = 0x0;
		auStack_1a0._8_4_ = 0;
		auStack_1a0._12_4_ = 0;
		uStack_190._0_4_ = 0;
		uStack_190._4_4_ = 0;
		pSVar27 = Wardraft_Player_MovementWatchHooks.SessionName;
		if (pSVar27 == null) {
			pSVar23 = 0x0;
		}
		else {
			pSVar23 =  (*(code *)pSVar27.invoke_impl)(pSVar27.method_code,pSVar27.method);
		}
		pSVar24 = "";
		if (pSVar23 != null) {
			pSVar24 = pSVar23;
		}
		pSVar28 = Wardraft_Player_MovementWatchHooks.SessionStamp;
		if (pSVar28 == null) {
			iVar20 = 0;
		}
		else {
			iVar20 = (*(code *)pSVar28.invoke_impl)(pSVar28.method_code,pSVar28.method);
		}
		dVar39 = UnityEngine_Time.get_realtimeSinceStartupAsDouble();
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		d1 = System_DateTime.get_UtcNow();
		dVar41 = this.lastFrameAt;
		dVar40 = 0.0;
		if (0.0 <= dVar41) {
			d2._dateData = (this.lastFrameUtc)._dateData;
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_a8 = System_DateTime.op_Subtraction(d1,d2);
			if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_TimeSpan_TypeInfo);
			}
			dVar40 = System_TimeSpan.get_TotalSeconds(&SStack_a8);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar40 = System_Math.Max(dVar39 - dVar41,dVar40);
		}
		ppSVar37 = &this.session;
		pSVar23 = *ppSVar37;
		this.lastFrameAt = dVar39;
		(this.lastFrameUtc)._dateData = d1._dateData;
		bVar18 = System_String.op_Inequality(pSVar24,pSVar23);
		if (((bVar18) || (2.0 <= dVar40)) || (iVar20 != this.sessionStamp)) {
			Wardraft_Player_MovementWatch.StartOver(this,method_00);
		}
		else if (0.5 < dVar40) {
			if ((this.watched == null) || (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( this.watched,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_get_Values__), __this_00 == null)) goto LAB_02ba2a90;
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator( aSStack_210,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_MovementWatch_Watched>_GetEnumerator__);
			SStack_c0._index = aSStack_210[0]._version;
			SStack_c0._version = aSStack_210[0]._index;
			SStack_c0._dictionary = aSStack_210[0]._dictionary;
			SStack_c0._currentValue = aSStack_210[0]._current.key;
			while (bVar18 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_MovementWatch_Watched>_MoveNext__), bVar18) {
				Wardraft_Player_MovementTracker.Restart(SStack_c0._currentValue[1].klass,dVar39,4.0, method_01);
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_MovementWatch_Watched>_Dispose__);
			if (this.self != null) {
				pWVar38 = this.self.tracker;
				if (pWVar38 == null) goto LAB_02ba2a90;
				Wardraft_Player_MovementTracker.Restart(pWVar38,dVar39,4.0,method_04);
			}
		}
		pWVar29 = Wardraft_Player_MovementWatchHooks_TypeInfo.static_fields;
		pSVar28 = pWVar29.HostActor;
		if (pSVar28 == null) {
			iVar21 = 0;
		}
		else {
			iVar21 = (*(code *)pSVar28.invoke_impl)(pSVar28.method_code,pSVar28.method);
			pWVar29 = Wardraft_Player_MovementWatchHooks_TypeInfo.static_fields;
		}
		pSVar30 = pWVar29.LocalIsHost;
		uVar22 = 0;
		if (pSVar30 != null) {
			uVar22 = (*(code *)pSVar30.invoke_impl)(pSVar30.method_code,pSVar30.method);
			uVar22 = uVar22 & 1;
		}
		pMVar26 = 0x0;
		bVar18 = System_String.op_Equality(pSVar24,*ppSVar37);
		if (((bVar18) && (iVar20 == this.sessionStamp)) && (((iVar21 != 0 && ((this.hostActor != 0 && (iVar21 != this.hostActor)))) || (this.isHost != (uVar22 != 0))))) {
			Wardraft_Player_MovementWatch.HostChanged(this,dVar39,method_02);
		}
		if (iVar21 == 0) {
			pMVar26 = 0x0;
			bVar18 = System_String.op_Inequality(pSVar24,*ppSVar37);
			if (bVar18) goto LAB_02ba1ed4;
		}
		else {
		LAB_02ba1ed4:
			this.hostActor = iVar21;
		}
		this.isHost = uVar22 != 0;
		this.session = pSVar24;
		func_0x026009b8(ppSVar37,pSVar24);
		this.sessionStamp = iVar20;
		if (pSVar24 == null) goto LAB_02ba2a90;
		if (0 < pSVar24._stringLength) {
			pMVar26 = 0x0;
			bVar18 = System_String.op_Inequality(pSVar24,this.reportSession);
			if (bVar18) {
				this.reportSession = pSVar24;
				func_0x026009b8(&this.reportSession,pSVar24);
				if (this.reportedKeys == null) goto LAB_02ba2a90;
				System_Collections_Generic_HashSet<object>.Clear(this.reportedKeys, Method_System_Collections_Generic_HashSet<string>_Clear__);
				if (this.idSpoofSent == null) goto LAB_02ba2a90;
				System_Collections_Generic_HashSet<object>.Clear(this.idSpoofSent, Method_System_Collections_Generic_HashSet<string>_Clear__);
				this.selfConfirmed = 0;
			}
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_MovementWatch.HookCombat(this,Wardraft_Combat_CombatNetwork._Main_k__BackingField, pMVar26);
		bVar18 = System_String.IsNullOrEmpty(this.session);
		if ((bVar18) || (pSVar31 = Wardraft_Player_MovementWatchHooks.CollectRemotes, pSVar31 == null)) {
			__this_01 = this.watched;
		joined_r0x02ba2160:
			if (__this_01 == null) {
		LAB_02ba2a90:
				ThrowNullReferenceException();
			}
			System_Collections_Generic_Dictionary<int,_object>.Clear(__this_01,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_Clear__);
			this.self = 0x0;
			func_0x026009b8(&this.self,0);
		}
		else {
			pSVar36 = this.remotes;
			if (pSVar36 == null) goto LAB_02ba2a90;
			iVar20 = pSVar36._size;
			pSVar36._size = 0;
			pSVar36._version = pSVar36._version + 1;
			if (0 < iVar20) {
				in_x3 = 0x0;
				System_Array.Clear(pSVar36._items,0,iVar20);
				pSVar31 = Wardraft_Player_MovementWatchHooks.CollectRemotes;
			}
			(*(code *)pSVar31.invoke_impl)(pSVar31.method_code,this.remotes,pSVar31.method);
			if (this.remotes == null) goto LAB_02ba2a90;
			System_Collections_Generic_List<WatchedPlayer>.GetEnumerator(aSStack_210,this.remotes,  Method_System_Collections_Generic_List<WatchedPlayer>_GetEnumerator__);
			pMVar26 = 0x70;
			func_0x05699ae0(&SStack_130,aSStack_210);
			while (bVar18 = System_Collections_Generic_List_Enumerator<WatchedPlayer>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_MoveNext__), pSVar23 = pSStack_d8, bVar18) {
				pSVar24 = Wardraft_Player_PlayerKeys.Verified(pSStack_e0,method_03);
				bVar18 = Wardraft_Player_PlayerKeys.KeyDiffers(pSVar24,pSVar23,pMVar26);
				if (bVar18) {
					pMVar26 = Method_System_Collections_Generic_HashSet<string>_Add__;
					bVar18 = System_Collections_Generic_HashSet<object>.Add(this.idSpoofSent, pSVar24,  Method_System_Collections_Generic_HashSet<string>_Add__);
					if (bVar18) {
						pWVar32 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
						iVar20 = pWVar32._IdSpoofReports_k__BackingField;
						if (cRam0000000005e0ae52 == '\0') {
							func_0x02600a0c(&Wardraft_Player_MovementWatch_TypeInfo);
							cRam0000000005e0ae52 = '\x01';
							pWVar32 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
						}
						pWVar32._IdSpoofReports_k__BackingField = iVar20 + 1;
						pSVar23 = Wardraft_Player_PlayerKeys.KeyDetails(pSVar24,pSVar23,*ppSVar37,in_x3);
						if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar26 = 0x2;
						in_x3 = 0x0;
						Wardraft_Hub_WardraftHubLink.Flag("id_spoof",pSVar23,2);
					}
				}
			}
			System_Collections_Generic_List_Enumerator<WatchedPlayer>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_Dispose__);
			pMVar26 = extraout_x1;
			if (Wardraft_Maps_MapState.Pending == false) {
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar18 = Wardraft_Loading_PlayerReady.get_Frozen();
				pMVar26 = extraout_x1_00;
				if (!bVar18) {
					bVar18 = Wardraft_Player_MovementWatch.RoundRunning((ulong)bVar18);
					if (bVar18) {
						dVar39 = UnityEngine_Time.get_realtimeSinceStartupAsDouble();
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (this.playerRoots != null) {
							core = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
							System_Collections_Generic_HashSet<object>.Clear(this.playerRoots,  Method_System_Collections_Generic_HashSet<Transform>_Clear__);
							if (this.remotes != null) {
								System_Collections_Generic_List<WatchedPlayer>.GetEnumerator(aSStack_210, this.remotes,  Method_System_Collections_Generic_List<WatchedPlayer>_GetEnumerator__);
								func_0x05699ae0(&SStack_130,aSStack_210,0x70);
								while (bVar18 = System_Collections_Generic_List_Enumerator<WatchedPlayer>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_MoveNext__), pUVar17 = pUStack_c8, bVar18) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar18 = UnityEngine_Object.op_Inequality(pUVar17,null);
									if (bVar18) {
										System_Collections_Generic_HashSet<object>.Add(this.playerRoots, pUVar17,  Method_System_Collections_Generic_HashSet<Transform>_Add__);
									}
								}
								System_Collections_Generic_List_Enumerator<WatchedPlayer>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_Dispose__);
								if (this.remotes != null) {
									System_Collections_Generic_List<WatchedPlayer>.GetEnumerator(aSStack_210, this.remotes,  Method_System_Collections_Generic_List<WatchedPlayer>_GetEnumerator__);
									p = 0x70;
									func_0x05699ae0(&SStack_130,aSStack_210);
									while (bVar18 = System_Collections_Generic_List_Enumerator<WatchedPlayer>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_MoveNext__), pUVar17 = pUStack_c8, uVar8 = uStack_100, uVar2 = uStack_118, bVar18) {
										fVar4 = uStack_110._4_4_;
										fVar5 = (float)uStack_108;
										iVar20 = (int)SStack_130._current;
										iVar21 = SStack_130._current._4_4_;
										x = (float)uStack_118;
										fVar6 = uStack_108._4_4_;
										fVar7 = (float)uStack_100;
										y = uStack_118._4_4_;
										z = (float)uStack_110;
										fVar12 = uStack_f8._4_4_;
										fVar10 = uStack_100._4_4_;
										fVar11 = (float)uStack_f8;
										fVar13 = (float)uStack_f0;
										fVar14 = uStack_f0._4_4_;
										pSStack_140 = pSStack_d0;
										fVar15 = (float)uStack_e8;
										pSStack_148 = pSStack_d8;
										pSStack_150 = pSStack_e0;
										iVar16 = uStack_e8._4_4_;
										if (0 < (int)SStack_130._current) {
											if (this.watched == null)
											{
												ThrowNullReferenceException();
											}
											pMVar26 = Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_TryGetValue__;
											bVar18 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( this.watched,(int)SStack_130._current, (Il2CppObject **)&pWStack_158,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_TryGetValue__);
											if (bVar18) {
												if (pWStack_158.body != iVar21) goto LAB_02ba2490;
											}
											else {
		LAB_02ba2490:
												auVar42 = func_0x02600c80(Wardraft_Player_MovementWatch_Watched_TypeInfo);
												__this_02 = auVar42._0_8_;
												Wardraft_Player_MovementWatch_Watched.ctor(__this_02,auVar42._8_8_);
												auVar42 = func_0x02600c80(Wardraft_Player_MovementTracker_TypeInfo);
												pWVar38 = auVar42._0_8_;
												Wardraft_Player_MovementTracker.ctor(pWVar38,dVar39,auVar42._8_8_);
												__this_02.tracker = pWVar38;
												func_0x026009b8(&__this_02.tracker,pWVar38);
												__this_02.body = iVar21;
												pWStack_158 = __this_02;
												pMVar26 = Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_set_Item__;
												System_Collections_Generic_Dictionary<int,_object>.set_Item( this.watched,iVar20,__this_02,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_set_Item__);
											}
											pWStack_158.seenAt = dVar39;
											(pWStack_158.lastHead).x = x;
											(pWStack_158.lastHead).y = y;
											(pWStack_158.lastHead).z = z;
											WStack_270.claimedPlayFabId = pSStack_148;
											WStack_270.photonUserId = pSStack_150;
											WStack_270.name = pSStack_140;
											WStack_270.actor = iVar20;
											WStack_270.body = iVar21;
											WStack_270.leftHand.x = fVar4;
											WStack_270.head.x = x;
											WStack_270.head.y = y;
											WStack_270.head.z = z;
											WStack_270.leftHand.y = fVar5;
											WStack_270.headRotation.x = fVar12;
											WStack_270.headRotation.y = fVar13;
											WStack_270.headRotation.z = fVar14;
											WStack_270.leftHand.z = fVar6;
											WStack_270.headRotation.w = fVar15;
											WStack_270.teleportKey = iVar16;
											WStack_270.root = pUVar17;
											WStack_270.rightHand.x = fVar7;
											WStack_270.rightHand.y = fVar10;
											WStack_270.rightHand.z = fVar11;
											Wardraft_Player_MovementWatch.TryPending(this,pWStack_158,&WStack_270,pMVar26);
											if (core == null) {
												__this_03 = 0x0;
											}
											else {
												__this_03 = Wardraft_Combat_CombatNetwork.FindPlayer(core,iVar20);
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											p = 0x0;
											bVar18 = UnityEngine_Object.op_Inequality(__this_03, 0x0);
											__this_04 = (ulong)bVar18;
											if (bVar18) {
												pMVar25 = extraout_x1_01;
												if (((__this_03._IsDead_k__BackingField == false) && (__this_03._Spectator_k__BackingField == false)) && (__this_03.arrivalHidden == false)) {
													bVar18 = Wardraft_Combat_PlayerCombatState.get_RemoteDiving(__this_03);
													__this_04 = (ulong)bVar18;
													pMVar25 = extraout_x1_02;
													if ((!bVar18) && (__this_03.excluded == false)) goto LAB_02ba2610;
												}
		LAB_02ba2624:
												bVar18 = false;
												pWStack_158.stateExcusedAt = dVar39;
											}
											else {
		LAB_02ba2610:
												uVar3 = uStack_118;
												head.z = z;
												uStack_118._0_4_ = (float)uVar2;
												uStack_118._4_4_ = SUB84(uVar2,4);
												head.x = (float)uStack_118;
												head.y = uStack_118._4_4_;
												uStack_118 = uVar3;
												bVar18 = Wardraft_Player_MovementWatch.AtLobbyView(head,__this_04);
												__this_04 = (ulong)bVar18;
												pMVar25 = extraout_x1_03;
												if (bVar18) goto LAB_02ba2624;
												bVar18 = true;
											}
											if (pWStack_158.keyKnown == false) {
												pWStack_158.keyKnown = true;
												pWStack_158.key = iVar16;
											}
											else if (iVar16 != pWStack_158.key) {
												pWStack_158.key = iVar16;
												bVar19 = 3.0 < dVar39 - pWStack_158.stateExcusedAt;
												p = (ulong)bVar19;
												Wardraft_Player_MovementWatch.Excuse(__this_04,pWStack_158,dVar39,bVar19,pMVar26);
												pMVar25 = extraout_x1_04;
											}
											if (bVar18) {
												head_00.z = z;
												uStack_118._0_4_ = (float)uVar2;
												uStack_118._4_4_ = SUB84(uVar2,4);
												head_00.x = (float)uStack_118;
												head_00.y = uStack_118._4_4_;
												method_06 = pUVar17;
												bVar18 = Wardraft_Player_MovementWatch.Near(this,pWStack_158,head_00,pUVar17,dVar39,pMVar26);
												uVar9 = uStack_100;
												uVar3 = uStack_118;
												left.y = fVar5;
												left.x = fVar4;
												left.z = fVar6;
												right.z = fVar11;
												uStack_100._0_4_ = (float)uVar8;
												uStack_100._4_4_ = SUB84(uVar8,4);
												right.x = (float)uStack_100;
												right.y = uStack_100._4_4_;
												head_01.z = z;
												uStack_118._0_4_ = (float)uVar2;
												uStack_118._4_4_ = SUB84(uVar2,4);
												head_01.x = (float)uStack_118;
												head_01.y = uStack_118._4_4_;
												headRotation.y = fVar13;
												headRotation.x = fVar12;
												headRotation.w = fVar15;
												headRotation.z = fVar14;
												uStack_118 = uVar3;
												uStack_100 = uVar9;
												bVar19 = Wardraft_Player_MovementWatch.LiveMark(pWStack_158,head_01,headRotation,left,right,method_05);
												p = (ulong)bVar19;
												pWVar38 = pWStack_158.tracker;
												heightAboveGround = pWStack_158.ground;
												WStack_2d0.claimedPlayFabId = pSStack_148;
												WStack_2d0.photonUserId = pSStack_150;
												WStack_2d0.name = pSStack_140;
												WStack_2d0.actor = iVar20;
												WStack_2d0.body = iVar21;
												WStack_2d0.head.z = z;
												WStack_2d0.leftHand.x = fVar4;
												WStack_2d0.head.x = x;
												WStack_2d0.head.y = y;
												WStack_2d0.headRotation.y = fVar13;
												WStack_2d0.headRotation.z = fVar14;
												WStack_2d0.headRotation.w = fVar15;
												WStack_2d0.leftHand.y = fVar5;
												WStack_2d0.leftHand.z = fVar6;
												WStack_2d0.teleportKey = iVar16;
												WStack_2d0.root = pUVar17;
												WStack_2d0.rightHand.x = fVar7;
												WStack_2d0.rightHand.y = fVar10;
												WStack_2d0.rightHand.z = fVar11;
												WStack_2d0.headRotation.x = fVar12;
												updated = Wardraft_Player_MovementWatch.Updated(pWStack_158,&WStack_2d0,method_06);
												pMVar26 = (ulong)updated;
												uVar22 = Wardraft_Player_MovementTracker.Step(pWVar38,dVar39,x,y,z,bVar18,heightAboveGround,bVar19, updated,in_x4);
												if (uVar22 != 0) {
													uVar1 = 1 << (ulong)(uVar22 & 0x1f);
													if ((pWStack_158.confirmed & uVar1) == 0) {
														pWStack_158.confirmed = pWStack_158.confirmed | uVar1;
														__this_05 = pWStack_158.pending;
														aSStack_210[0]._dictionary = 0x0;
														System_ValueTuple<Int32Enum,_float>.ctor(aSStack_210,uVar22, pWStack_158.tracker._LastValue_k__BackingField,  Method_System_ValueTuple<MoveKind,_float>__ctor__);
														pMVar25 = Method_System_Collections_Generic_List<ValueTuple<MoveKind,_float>>_Add__;
														if (__this_05 == null)
														{
															ThrowNullReferenceException();
														}
														pSVar33 = __this_05._items;
														__this_05._version = __this_05._version + 1;
														uVar22 = __this_05._size;
														if (uVar22 < (uint)pSVar33.Length) {
															__this_05._size = uVar22 + 1;
															*(System_Collections_Generic_Dictionary_TKey__TValue__o **) (pSVar33.m_Items + (int)uVar22) = aSStack_210[0]._dictionary;
														}
														else {
															System_Collections_Generic_List<ValueTuple<Int32Enum,_float>>.AddWithResize(__this_05, (System_ValueTuple_Int32Enum__float__o) aSStack_210[0]._dictionary, *(MethodInfo_3449F6C **) (*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
														}
														WStack_330.claimedPlayFabId = pSStack_148;
														WStack_330.photonUserId = pSStack_150;
														WStack_330.name = pSStack_140;
														WStack_330.actor = iVar20;
														WStack_330.body = iVar21;
														WStack_330.head.x = x;
														WStack_330.head.y = y;
														WStack_330.head.z = z;
														WStack_330.leftHand.x = fVar4;
														WStack_330.headRotation.y = fVar13;
														WStack_330.headRotation.z = fVar14;
														WStack_330.headRotation.w = fVar15;
														WStack_330.teleportKey = iVar16;
														WStack_330.leftHand.y = fVar5;
														WStack_330.leftHand.z = fVar6;
														WStack_330.root = pUVar17;
														WStack_330.rightHand.x = fVar7;
														WStack_330.rightHand.y = fVar10;
														WStack_330.rightHand.z = fVar11;
														WStack_330.headRotation.x = fVar12;
														p = &WStack_330;
														Wardraft_Player_MovementWatch.TryPending(this,pWStack_158,p,pMVar26);
													}
												}
											}
											else {
												pWVar38 = pWStack_158.tracker;
												pWVar38.landed = false;
												Wardraft_Player_MovementTracker.Restart(pWVar38,dVar39,4.0,pMVar25);
												pWStack_158.liveRefSet = false;
											}
										}
									}
									System_Collections_Generic_List_Enumerator<WatchedPlayer>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_Dispose__);
									pSVar34 = this.gone;
									if (pSVar34 != null) {
										pSVar34._size = 0;
										pSVar34._version = pSVar34._version + 1;
										if (this.watched != null) {
											System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(aSStack_210,  this.watched,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_GetEnumerator__);
											SStack_180._version = aSStack_210[0]._version;
											SStack_180._index = aSStack_210[0]._index;
											SStack_180._dictionary = aSStack_210[0]._dictionary;
											SStack_180._current.value = aSStack_210[0]._current.value;
											SStack_180._current.key = aSStack_210[0]._current.key;
											SStack_180._getEnumeratorRetType = aSStack_210[0]._getEnumeratorRetType;
											SStack_180._36_4_ = aSStack_210[0]._36_4_;
											while (bVar18 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_180,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_MovementWatch_Watched>_MoveNext__), pMVar26 = Method_System_Collections_Generic_List<int>_Add__, bVar18) {
												if (5.0 < dVar39 - (double)SStack_180._current.value[5].klass) {
													pSVar34 = this.gone;
													pSVar35 = pSVar34._items;
													pSVar34._version = pSVar34._version + 1;
													uVar22 = pSVar34._size;
													if (uVar22 < (uint)pSVar35.Length) {
														pSVar34._size = uVar22 + 1;
														pSVar35[(int)uVar22] = (int)SStack_180._current.key;
													}
													else {
														p = *(Wardraft_Player_WatchedPlayer_o **) (*(long *)(*(long *)(pMVar26 + 0x20) + 0xc0) + 0x70);
														System_Collections_Generic_List<int>.AddWithResize(pSVar34,(int)SStack_180._current.key,p);
													}
												}
											}
											System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_180,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_MovementWatch_Watched>_Dispose__);
											if (this.gone != null) {
												System_Collections_Generic_List<int>.GetEnumerator(aSStack_210, this.gone,  Method_System_Collections_Generic_List<int>_GetEnumerator__);
												auStack_1a0._8_4_ = aSStack_210[0]._version;
												auStack_1a0._12_4_ = aSStack_210[0]._index;
												auStack_1a0._0_8_ = aSStack_210[0]._dictionary;
												uStack_190 = aSStack_210[0]._current.key;
												while( true ) {
													bVar18 = System_Collections_Generic_List_Enumerator<int>.MoveNext( auStack_1a0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__);
													if (!bVar18) {
														System_Collections_Generic_List_Enumerator<int>.Dispose( auStack_1a0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
														Wardraft_Player_MovementWatch.WatchSelf(this,dVar39,core,p);
														return;
													}
													if (this.watched ==  0x0) break;
													p =  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_Remove__;
													System_Collections_Generic_Dictionary<int,_object>.Remove( this.watched,(int)uStack_190,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_Remove__);
												}
												ThrowNullReferenceException();
											}
										}
									}
								}
							}
						}
						goto LAB_02ba2a90;
					}
					__this_01 = this.watched;
					goto joined_r0x02ba2160;
				}
			}
			Wardraft_Player_MovementWatch.StartOver(this,pMVar26);
		}
		return;
	}

	private void WatchSelf(double now, CombatNetwork core)
	{
		ulong *puVar1;
		char cVar2;
		UnityEngine_Vector3_o right;
		Wardraft_Player_LocomotionTeleport_c *__this_00;
		bool bVar3;
		bool bVar4;
		int iVar5;
		uint uVar6;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Combat_PlayerCombatState_o *x;
		UnityEngine_Transform_o *pUVar7;
		long lVar8;
		Wardraft_Player_MovementTracker_o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_00;
		MethodInfo *method_01;
		float x_02;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		Wardraft_Player_MovementWatch_Watched_o *pWVar9;
		Wardraft_Player_MovementWatch_StaticFields *pWVar10;
		UnityEngine_Object_o *x_00;
		Wardraft_Player_MovementWatch_Watched_o **ppWVar11;
		GorillaLocomotion_Player_o *x_01;
		Wardraft_Player_MovementTracker_o **ppWVar12;
		float fVar14;
		float y;
		float fVar16;
		float z;
		float fVar18;
		UnityEngine_Vector3_o head;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Quaternion_o headRotation;
		undefined1 auVar20 [16];
		float fVar13;
		float fVar15;
		float fVar17;

		x_01 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x_01,null);
		if (bVar3) {
		LAB_02ba404c:
			ppWVar12 = (Wardraft_Player_MovementTracker_o **)&this.self;
			*ppWVar12 = 0x0;
			goto code_r0x026009b8;
		}
		if (x_01 == null) goto LAB_02ba46a0;
		x_00 = x_01.headCollider;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar3) goto LAB_02ba404c;
		ppWVar11 = &this.self;
		if (*ppWVar11 == null) {
			auVar20 = func_0x02600c80(Wardraft_Player_MovementWatch_Watched_TypeInfo);
			pWVar9 = auVar20._0_8_;
			Wardraft_Player_MovementWatch_Watched.ctor(pWVar9,auVar20._8_8_);
			auVar20 = func_0x02600c80(Wardraft_Player_MovementTracker_TypeInfo);
			Wardraft_Player_MovementTracker.ctor(auVar20._0_8_,now,auVar20._8_8_);
			if (pWVar9 == null) goto LAB_02ba46a0;
			ppWVar12 = &pWVar9.tracker;
			*ppWVar12 = auVar20._0_8_;
			goto code_r0x026009b8;
		}
		if ((x_01.headCollider == null) || (__this_01 = UnityEngine_Component.get_transform(x_01.headCollider), __this_01 == null)) goto LAB_02ba46a0;
		head = UnityEngine_Transform.get_position(__this_01);
		z = head.z;
		y = head.y;
		x_02 = head.x;
		pWVar9 = *ppWVar11;
		if (pWVar9 == null) goto LAB_02ba46a0;
		(pWVar9.lastHead).x = x_02;
		(pWVar9.lastHead).y = y;
		(pWVar9.lastHead).z = z;
		x = 0x0;
		if (core == null) {
		LAB_02ba41a8:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				if (x == null) goto LAB_02ba46a0;
				method_00 = extraout_x1_00;
				if (x._Spectator_k__BackingField != false) goto LAB_02ba4234;
			}
			if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Player_FocusGuard.get_Active();
			method_00 = extraout_x1_01;
			if (bVar3) goto LAB_02ba4234;
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Loading_PlayerReady.get_Frozen();
			method_00 = extraout_x1_02;
			if ((bVar3) || (bVar3 = Wardraft_Player_MovementWatch.AtLobbyView(head), method_00 = extraout_x1_03, bVar3)) goto LAB_02ba4234;
			bVar3 = true;
		}
		else {
			iVar5 = Wardraft_Combat_CombatNetwork.get_LocalActor(core);
			x = Wardraft_Combat_CombatNetwork.FindPlayer(core,iVar5);
			method_00 = extraout_x1;
			if (core._LocalDead_k__BackingField == false) goto LAB_02ba41a8;
		LAB_02ba4234:
			if (*ppWVar11 == null) goto LAB_02ba46a0;
			bVar3 = false;
			(*ppWVar11).stateExcusedAt = now;
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_04;
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_06;
		}
		__this_00 = Wardraft_Player_LocomotionTeleport_TypeInfo;
		iVar5 = Wardraft_Player_LocomotionTeleport._HeadTeleports_k__BackingField;
		if (iVar5 != this.selfTeleports) {
			pWVar9 = this.self;
			this.selfTeleports = iVar5;
			if (pWVar9 == null) goto LAB_02ba46a0;
			Wardraft_Player_MovementWatch.Excuse(__this_00,pWVar9,now, 3.0 < now - pWVar9.stateExcusedAt,in_x3);
			method_00 = extraout_x1_07;
		}
		pWVar9 = *ppWVar11;
		if (bVar3) {
			pUVar7 = UnityEngine_Component.get_transform(x_01);
			if (pUVar7 != null) {
				pUVar7 = UnityEngine_Transform.get_root(pUVar7);
				bVar3 = Wardraft_Player_MovementWatch.Near(this,pWVar9,head,pUVar7,now,in_x3);
				pUVar7 = x_01.leftHandTransform;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
				fVar17 = z;
				fVar13 = x_02;
				fVar15 = y;
				if (bVar4) {
					if (x_01.leftHandTransform == null) goto LAB_02ba46a0;
					UVar19 = UnityEngine_Transform.get_position(x_01.leftHandTransform);
					fVar17 = UVar19.z;
					fVar15 = UVar19.y;
					fVar13 = UVar19.x;
				}
				pUVar7 = x_01.rightHandTransform;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
				fVar18 = z;
				fVar14 = x_02;
				fVar16 = y;
				if (bVar4) {
					if (x_01.rightHandTransform == null) goto LAB_02ba46a0;
					UVar19 = UnityEngine_Transform.get_position(x_01.rightHandTransform);
					fVar18 = UVar19.z;
					fVar16 = UVar19.y;
					fVar14 = UVar19.x;
				}
				pWVar9 = *ppWVar11;
				headRotation = UnityEngine_Transform.get_rotation(__this_01);
				UVar19.y = fVar15;
				UVar19.x = fVar13;
				UVar19.z = fVar17;
				right.y = fVar16;
				right.x = fVar14;
				right.z = fVar18;
				bVar4 = Wardraft_Player_MovementWatch.LiveMark(pWVar9,head,headRotation,UVar19,right,method_01);
				pWVar9 = *ppWVar11;
				if ((pWVar9 != null) && (pWVar9.tracker != null)) {
					uVar6 = Wardraft_Player_MovementTracker.Step(pWVar9.tracker,now,x_02,y,z,bVar3,pWVar9.ground,bVar4,true,in_x4);
					if (uVar6 != 0) {
						uVar6 = 1 << (ulong)(uVar6 & 0x1f);
						if ((this.selfConfirmed & uVar6) == 0) {
							this.selfConfirmed = this.selfConfirmed | uVar6;
							pWVar10 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
							iVar5 = pWVar10._Reports_k__BackingField;
							if (cRam0000000005e0ae54 == '\0') {
								func_0x02600a0c(&Wardraft_Player_MovementWatch_TypeInfo);
								cRam0000000005e0ae54 = '\x01';
								pWVar10 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
							}
							pWVar10._Reports_k__BackingField = iVar5 + 1;
							lVar8 = func_0x02600adc(string___TypeInfo,6);
							if (lVar8 != 0) {
								ppWVar12 = (Wardraft_Player_MovementTracker_o **)(lVar8 + 0x20);
								*ppWVar12 = "kind=";
		code_r0x026009b8:
								if (iRam0000000006032b30 != 0) {
									puVar1 = (ulong *)(((ulong)ppWVar12 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
									do {
										cVar2 = '\x01';
										bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
										if (bVar3) {
											*puVar1 = *puVar1 | 1L << ((ulong)ppWVar12 >> 0xc & 0x3f);
											cVar2 = ExclusiveMonitorsStatus();
										}
									} while (cVar2 != '\0');
								}
								return;
							}
							goto LAB_02ba46a0;
						}
					}
					return;
				}
			}
		}
		else if ((pWVar9 != null) && (__this_02 = pWVar9.tracker, __this_02 != null)) {
			__this_02.landed = false;
			Wardraft_Player_MovementTracker.Restart(__this_02,now,4.0,method_00);
			if (*ppWVar11 != null) {
				(*ppWVar11).liveRefSet = false;
				return;
			}
		}
		LAB_02ba46a0:
		ThrowNullReferenceException();
	}

	private void StartOver()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Player_MovementWatch_StaticFields *pWVar5;
		Wardraft_Player_MovementWatch_Watched_o **ppWVar6;

		if (this.watched != null)
		{
			iVar4 = System_Collections_Generic_Dictionary<int,_object>.get_Count(this.watched,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_get_Count__);
			if ((0 < iVar4) || (this.self != null)) {
				pWVar5 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
				iVar4 = pWVar5._Restarts_k__BackingField;
				if (cRam0000000005e0ae56 == '\0') {
					func_0x02600a0c(&Wardraft_Player_MovementWatch_TypeInfo);
					cRam0000000005e0ae56 = '\x01';
					pWVar5 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
				}
				pWVar5._Restarts_k__BackingField = iVar4 + 1;
			}
			if (this.watched != null) {
				System_Collections_Generic_Dictionary<int,_object>.Clear(this.watched,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_Clear__);
				ppWVar6 = &this.self;
				*ppWVar6 = 0x0;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)ppWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)ppWVar6 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void HostChanged(double now)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		Wardraft_Player_MovementTracker_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Player_MovementWatch_StaticFields *pWVar4;
		void *pvVar5;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_68;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_50;

		SStack_50._dictionary = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._currentValue = 0x0;
		if (this.watched != null)
		{
			iVar3 = System_Collections_Generic_Dictionary<int,_object>.get_Count(this.watched,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_get_Count__);
			if ((0 < iVar3) || (this.self != null)) {
				pWVar4 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
				iVar3 = pWVar4._Restarts_k__BackingField;
				if (cRam0000000005e0ae56 == '\0') {
					func_0x02600a0c(&Wardraft_Player_MovementWatch_TypeInfo);
					cRam0000000005e0ae56 = '\x01';
					pWVar4 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
				}
				pWVar4._Restarts_k__BackingField = iVar3 + 1;
			}
			if ((this.watched != null) && (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( this.watched,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_get_Values__), __this_00 != null)) {
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_68,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_MovementWatch_Watched>_GetEnumerator__);
				SStack_50._index = SStack_68._index;
				SStack_50._version = SStack_68._version;
				SStack_50._dictionary = SStack_68._dictionary;
				SStack_50._currentValue = SStack_68._currentValue;
				while( true ) {
					bVar2 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_MovementWatch_Watched>_MoveNext__);
					pIVar1 = SStack_50._currentValue;
					if (!bVar2) break;
					Wardraft_Player_MovementTracker.Restart(SStack_50._currentValue[1].klass,now,6.0, method_00);
					pvVar5 = pIVar1[6].monitor;
					*(undefined4 *)&pIVar1[6].klass = 0;
					*(undefined4 *)((long)pvVar5 + 0x18) = 0;
					*(int *)((long)pvVar5 + 0x1c) = *(int *)((long)pvVar5 + 0x1c) + 1;
					*(undefined1 *)&pIVar1[7].klass = 0;
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_50,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_MovementWatch_Watched>_Dispose__);
				if (this.self != null) {
					__this_01 = this.self.tracker;
					if (__this_01 == null) goto LAB_02ba32dc;
					Wardraft_Player_MovementTracker.Restart(__this_01,now,6.0,method_01);
				}
				return;
			}
		}
		LAB_02ba32dc:
		ThrowNullReferenceException();
	}

	private void Excuse(MovementWatch.Watched w, double now, bool countsToBudget)
	{
		System_Collections_Generic_Queue_double__o *__this_00;
		Wardraft_Player_MovementTracker_o *__this_01;
		Wardraft_Player_MovementWatch_Watched_o *extraout_x1;
		Wardraft_Player_MovementWatch_Watched_o *extraout_x1_00;
		Wardraft_Player_MovementWatch_Watched_o *method_00;
		double dVar1;

		method_00 = w;
		if (countsToBudget) {
			if (w != null) {
				__this_00 = w.excuses;
				while (__this_00 != null) {
					if (__this_00._size < 1) {
		LAB_02ba3a60:
						if (0xb < __this_00._size) {
							return;
						}
						System_Collections_Generic_Queue<double>.Enqueue(__this_00,now, Method_System_Collections_Generic_Queue<double>_Enqueue__);
						method_00 = extraout_x1_00;
						goto LAB_02ba3a80;
					}
					dVar1 = System_Collections_Generic_Queue<double>.Peek(__this_00,  Method_System_Collections_Generic_Queue<double>_Peek__);
					__this_00 = w.excuses;
					if (now - dVar1 <= 60.0) {
						if (__this_00 != null) goto LAB_02ba3a60;
						break;
					}
					if (__this_00 == null) break;
					System_Collections_Generic_Queue<double>.Dequeue(__this_00, Method_System_Collections_Generic_Queue<double>_Dequeue__);
					__this_00 = w.excuses;
				}
			}
		}
		else {
		LAB_02ba3a80:
			if ((w != null) && (__this_01 = w.tracker, __this_01 != null)) {
				__this_01.landed = false;
				Wardraft_Player_MovementTracker.Restart(__this_01,now,4.0,method_00);
				w.liveRefSet = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static bool AtLobbyView(Vector3 head)
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *x;
		float fVar2;
		float fVar3;
		float fVar4;

		x = Wardraft_Match_DeathmatchSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			fVar2 = head.x - (x.lobbyEye).x;
			fVar3 = head.y - (x.lobbyEye).y;
			fVar4 = head.z - (x.lobbyEye).z;
			bVar1 = fVar2 * fVar2 + fVar3 * fVar3 + fVar4 * fVar4 < 1600.0;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private void TryPending(MovementWatch.Watched w, WatchedPlayer p)
	{
		System_String_o **ppSVar1;
		int iVar2;
		Il2CppObject *pIVar3;
		bool bVar4;
		System_String_o *str0;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		Wardraft_Player_MovementWatch_Watched_o *extraout_x1;
		Wardraft_Player_MovementWatch_Watched_o *method_00;
		MethodInfo *method_01;
		Wardraft_Player_MovementWatch_StaticFields *pWVar7;
		System_Collections_Generic_List_ValueTuple_MoveKind__float___o *pSVar8;
		int kind;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		int iStack_84;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		method_00 = w;
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		iStack_84 = 0;
		if ((w != null) && (w.pending != null)) {
			if (w.pending._size == 0) {
				return;
			}
			str0 = Wardraft_Player_PlayerKeys.Verified(p.photonUserId,method_00);
			if (str0 != null) {
				if (str0._stringLength == 0) {
					return;
				}
				if (w.pending != null) {
					System_Collections_Generic_List<ValueTuple<Int32Enum,_float>>.GetEnumerator(&SStack_a0,w.pending,  Method_System_Collections_Generic_List<ValueTuple<MoveKind,_float>>_GetEnumerator__);
					SStack_80._index = SStack_a0._index;
					SStack_80._version = SStack_a0._version;
					SStack_80._list = SStack_a0._list;
					SStack_80._current = SStack_a0._current;
					while (bVar4 = System_Collections_Generic_List_Enumerator<ValueTuple<Int32Enum,_float>>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<MoveKind,_float>>_MoveNext__), pIVar3 = SStack_80._current, bVar4) {
						__this_00 = this.reportedKeys;
						kind = (int)SStack_80._current;
						iStack_84 = kind;
						pSVar5 = System_Int32.ToString((int)&iStack_84);
						ppSVar1 = &"";
						if (this.isHost != false) {
							ppSVar1 = &" by=host";
						}
						method_01 = 0x0;
						pSVar5 = System_String.Concat(str0,"|",pSVar5,*ppSVar1);
						bVar4 = System_Collections_Generic_HashSet<object>.Add(__this_00,pSVar5,  Method_System_Collections_Generic_HashSet<string>_Add__);
						if (bVar4) {
							pWVar7 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
							iVar2 = pWVar7._Reports_k__BackingField;
							if (cRam0000000005e0ae54 == '\0') {
								func_0x02600a0c(&Wardraft_Player_MovementWatch_TypeInfo);
								cRam0000000005e0ae54 = '\x01';
								pWVar7 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
							}
							pWVar7._Reports_k__BackingField = iVar2 + 1;
							pSVar6 = Wardraft_Player_MovementWatch.Details(str0,p.name,kind,(float)((ulong)pIVar3 >> 0x20),this.session, method_01);
							pSVar5 = "movement";
							ppSVar1 = &"";
							if (this.isHost != false) {
								ppSVar1 = &" by=host";
							}
							pSVar6 = System_String.Concat(pSVar6,*ppSVar1);
							if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Hub_WardraftHubLink.Flag(pSVar5,pSVar6,1);
						}
					}
					System_Collections_Generic_List_Enumerator<ValueTuple<Int32Enum,_float>>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<MoveKind,_float>>_Dispose__);
					pSVar8 = w.pending;
					if (pSVar8 != null) {
						pSVar8._size = 0;
						pSVar8._version = pSVar8._version + 1;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static string Details(string playFabId, string name, MoveKind kind, float value, string match)
	{
		int iVar1;
		Il2CppClass *pIVar2;
		System_Array_o *this;
		System_String_o *pSVar3;
		Il2CppObject *pIVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		long lVar7;
		ulong uVar8;
		System_Array_o *pSVar9;
		int iVar10;
		ulong uVar11;
		int iVar12;

		this = func_0x02600adc(string___TypeInfo,10);
		if (*(int *)(this + 0x18) != 0) {
			*(System_String_o **)(this + 0x20) = "OFFENDER pf=";
			func_0x026009b8(this + 0x20);
			if (1 < *(uint *)(this + 0x18)) {
				*(System_String_o **)(this + 0x28) = playFabId;
				func_0x026009b8(this + 0x28,playFabId);
				if (2 < *(uint *)(this + 0x18)) {
					*(System_String_o **)(this + 0x30) = " name='";
					func_0x026009b8(this + 0x30);
					pSVar3 = Wardraft_Player_MovementWatch.CleanName(name,method_00);
					if (3 < *(uint *)(this + 0x18)) {
						*(System_String_o **)(this + 0x38) = pSVar3;
						func_0x026009b8(this + 0x38,pSVar3);
						if (4 < *(uint *)(this + 0x18)) {
							*(System_String_o **)(this + 0x40) = "' kind=";
							func_0x026009b8(this + 0x40);
							pSVar3 = Wardraft_Player_MovementWatch.KindText(kind,method_01);
							if (5 < *(uint *)(this + 0x18)) {
								*(System_String_o **)(this + 0x48) = pSVar3;
								func_0x026009b8(this + 0x48,pSVar3);
								if (6 < *(uint *)(this + 0x18)) {
									*(System_String_o **)(this + 0x50) = " value=";
									func_0x026009b8(this + 0x50);
									pSVar3 = Wardraft_Player_MovementWatch.ValueText(kind,value,method_02);
									if (7 < *(uint *)(this + 0x18)) {
										*(System_String_o **)(this + 0x58) = pSVar3;
										func_0x026009b8(this + 0x58,pSVar3);
										if (8 < *(uint *)(this + 0x18)) {
											*(System_String_o **)(this + 0x60) = " match=";
											func_0x026009b8(this + 0x60);
											if (9 < *(uint *)(this + 0x18)) {
												*(System_String_o **)(this + 0x68) = match;
												func_0x026009b8(this + 0x68,match);
												do {
													if (this == null) {
														func_0x02600a20(&System_ArgumentNullException_TypeInfo);
														uVar5 = func_0x02600c80();
														uVar6 = func_0x02600a20(&"values");
														FUN_04a9ebd0(uVar5,uVar6,0);
		LAB_049b1194:
														uVar6 = func_0x02600a20(&Method_System_String_Concat__);
														FUN_02600b5c(uVar5,uVar6);
													}
													uVar8 = *(ulong *)(this + 0x18);
													if ((int)uVar8 < 2) {
														if (uVar8 != 0) {
															if ((int)uVar8 == 0) {
		LAB_049b1140:
																ThrowIndexOutOfRangeException();
															}
															if (*(System_String_o **)(this + 0x20) != null) {
																return *(System_String_o **)(this + 0x20);
															}
														}
		LAB_049b1114:
														return string.Empty;
													}
													uVar11 = 0;
													uVar8 = uVar8 & 0xffffffff;
													pSVar9 = this + 0x20;
													do {
														if (*(long *)pSVar9 != 0) {
															uVar11 = uVar11 + (long)*(int *)(*(long *)pSVar9 + 0x10);
														}
														uVar8 = uVar8 - 1;
														pSVar9 = pSVar9 + 8;
													} while (uVar8 != 0);
													if (0x7fffffff < (long)uVar11) {
														func_0x02600a20(&System_OutOfMemoryException_TypeInfo);
														uVar5 = func_0x02600c80();
														FUN_04b72e8c(uVar5,0);
														goto LAB_049b1194;
													}
													iVar10 = (int)uVar11;
													if (iVar10 == 0) goto LAB_049b1114;
													pSVar3 = func_0x026167fc(uVar11 & 0xffffffff);
													if ((int)*(ulong *)(this + 0x18) < 1) {
														iVar12 = 0;
													}
													else {
														uVar8 = 0;
														iVar12 = 0;
														uVar11 = *(ulong *)(this + 0x18) & 0xffffffff;
														do {
															if (uVar11 <= uVar8) goto LAB_049b1140;
															lVar7 = *(long *)(this + 0x20 + uVar8 * 8);
															if ((lVar7 != 0) && (iVar1 = *(int *)(lVar7 + 0x10), iVar1 != 0)) {
																if (iVar10 - iVar12 < iVar1) {
																	iVar12 = -1;
																	break;
																}
																FUN_049b0c54(pSVar3,iVar12);
																uVar11 = (ulong)*(uint *)(this + 0x18);
																iVar12 = iVar1 + iVar12;
															}
															uVar8 = uVar8 + 1;
														} while ((long)uVar8 < (long)(int)uVar11);
													}
													if (iVar12 == iVar10) {
														return pSVar3;
													}
													pIVar4 = System_Array.Clone(this);
													pIVar2 = string___TypeInfo;
													if (pIVar4 == null) {
														this = 0x0;
													}
													else {
														this = func_0x02600b70(pIVar4,string___TypeInfo);
														if (this == null) {
															ThrowInvalidCastException(pIVar4,pIVar2);
														}
													}
												} while( true );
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
		ThrowIndexOutOfRangeException();
	}

	public static string KindText(MoveKind k)
	{
		System_String_o **ppSVar1;

		if (k - 1U < 4) {
			ppSVar1 = *(System_String_o ***)(&UNK_0569ff88 + (long)(int)(k - 1U) * 8);
		}
		else {
			ppSVar1 = &"none";
		}
		return *ppSVar1;
	}

	public static string ValueText(MoveKind k, float v)
	{
		System_Globalization_CultureInfo_o *method_00;
		System_String_o *pSVar1;
		MethodInfo *extraout_x1;
		System_String_o **ppSVar2;
		float this;
		double dVar3;
		double dVar4;
		int iStack_40;
		float fStack_3c;
		double dStack_38;

		fStack_3c = v;
		iStack_40 = 0;
		if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Globalization_CultureInfo_TypeInfo,method);
		}
		method_00 = System_Globalization_CultureInfo.get_InvariantCulture();
		pSVar1 = "0";
		switch(k) {
		case 1:
			pSVar1 = System_Single.ToString(this,&fStack_3c, "F1",method_00);
			ppSVar2 = &"s airborne";
			break;
		case 2:
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar4 = (double)v;
			dVar3 = (double)func_0x05699b50(dVar4,&dStack_38);
			if (0.0 <= v) {
				if (dVar3 == 0.5) {
					dVar3 = 1.0;
					goto code_r0x02ba494c;
				}
				dStack_38 = (double)(long)(dVar4 + 0.5);
			}
			else if (dVar3 == -0.5) {
				dVar3 = -1.0;
		code_r0x02ba494c:
				if (((long)dStack_38 & 1U) != 0) {
					dStack_38 = dStack_38 + dVar3;
				}
			}
			else {
				dStack_38 = (double)(long)(dVar4 + -0.5);
			}
			iStack_40 = -0x80000000;
			if (dStack_38 != INFINITY) {
				iStack_40 = (int)dStack_38;
			}
			pSVar1 = FUN_04b4d1e4(&iStack_40,method_00,0);
			ppSVar2 = &" m/s";
			break;
		case 3:
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar4 = (double)v;
			dVar3 = (double)func_0x05699b50(dVar4,&dStack_38);
			if (0.0 <= v) {
				if (dVar3 == 0.5) {
					dVar3 = 1.0;
					goto code_r0x02ba4974;
				}
				dStack_38 = (double)(long)(dVar4 + 0.5);
			}
			else if (dVar3 == -0.5) {
				dVar3 = -1.0;
		code_r0x02ba4974:
				if (((long)dStack_38 & 1U) != 0) {
					dStack_38 = dStack_38 + dVar3;
				}
			}
			else {
				dStack_38 = (double)(long)(dVar4 + -0.5);
			}
			iStack_40 = -0x80000000;
			if (dStack_38 != INFINITY) {
				iStack_40 = (int)dStack_38;
			}
			pSVar1 = FUN_04b4d1e4(&iStack_40,method_00,0);
			ppSVar2 = &" m";
			break;
		case 4:
			pSVar1 = System_Single.ToString(this,&fStack_3c, "F1",method_00);
			ppSVar2 = &"s hovering";
			break;
		default:
			goto LAB_02ba4a28;
		}
		pSVar1 = System_String.Concat(pSVar1,*ppSVar2);
		LAB_02ba4a28:
		return pSVar1;
	}

	public static bool IsPlayFabId(string s)
	{
		uint uVar1;
		bool bVar2;
		ushort uVar3;
		int index;

		bVar2 = false;
		if (s != null) {
			if (s._stringLength == 0x10) {
				index = 0;
				do {
					uVar3 = System_String.get_Chars(s,index);
					if (9 < (uVar3 - 0x30 & 0xffff)) {
						uVar1 = uVar3 - 0x41;
						if (0x25 < uVar1) {
							return false;
						}
						if ((1L << ((ulong)uVar1 & 0x3f) & 0x3f0000003fU) == 0) {
							return false;
						}
					}
					index = index + 1;
				} while (index < s._stringLength);
				bVar2 = true;
			}
			else {
				bVar2 = false;
			}
		}
		return bVar2;
	}

	public static string CleanName(string n)
	{
		bool bVar1;
		ushort value;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		System_String_o **ppSVar5;
		undefined8 uVar6;
		System_String_o *pSVar7;
		int iVar8;

		bVar1 = System_String.IsNullOrEmpty(n);
		if (bVar1) {
			return "";
		}
		if (n != null) {
			iVar8 = n._stringLength;
			this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(this,iVar8);
			if (0 < n._stringLength) {
				iVar8 = 0;
				do {
					value = System_String.get_Chars(n,iVar8);
					if ((((0x1f < value) && (value != 0x27)) && (value != 0x5c)) && (value != 0x7f)) {
						if (this == null) goto LAB_02ba4dc4;
						System_Text_StringBuilder.Append(this,value);
					}
					iVar8 = iVar8 + 1;
				} while (iVar8 < n._stringLength);
			}
			if (((this != null) && (pSVar2 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method), pSVar2 != null)) && (pSVar2 = System_String.Trim(pSVar2), pSVar2 != null)) {
				if (pSVar2._stringLength < 0x21) {
					return pSVar2;
				}
				iVar8 = pSVar2._stringLength;
				if (iVar8 < 0) {
					func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar3 = func_0x02600c80();
					uVar4 = func_0x02600a20(&"startIndex");
					ppSVar5 = &"startIndex cannot be larger than length of string.";
				}
				else {
					if (-1 < iVar8 + -0x20) {
						if (iVar8 == 0x20) {
							return pSVar2;
						}
						pSVar7 = func_0x026167fc(0x20);
						FUN_04b7d82c(&pSVar7._firstChar,&pSVar2._firstChar,0x40,0);
						return pSVar7;
					}
					func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar3 = func_0x02600c80();
					uVar4 = func_0x02600a20(&"length");
					ppSVar5 = &"Index and length must refer to a location within the string.";
				}
				uVar6 = func_0x02600a20(ppSVar5);
				FUN_04aa2428(uVar3,uVar4,uVar6,0);
				uVar4 = func_0x02600a20(&Method_System_String_Substring__);
				FUN_02600b5c(uVar3,uVar4);
			}
		}
		LAB_02ba4dc4:
		ThrowNullReferenceException();
	}

	public static Quaternion HeadYawInverse(Quaternion headRotation)
	{
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		UVar6 = UnityEngine_Quaternion.op_Multiply(headRotation,UnityEngine_Vector3.forwardVector);
		fVar3 = UVar6.z;
		fVar2 = UVar6.x;
		fVar5 = fVar3 * fVar3 + fVar2 * fVar2 + 0.0;
		if (fVar5 < 0.0001) {
			UVar6 = UnityEngine_Quaternion.op_Multiply(headRotation,UnityEngine_Vector3.upVector);
			fVar3 = UVar6.z;
			fVar2 = UVar6.x;
			fVar5 = fVar2 * fVar2 + 0.0 + fVar3 * fVar3;
		}
		if (fVar5 <= 1e-06) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar2 = (pUVar1.forwardVector).x;
			fVar4 = (pUVar1.forwardVector).y;
			fVar3 = (pUVar1.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar5 = SQRT(fVar5);
			if (fVar5 <= 1e-05) {
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar2 = (pUVar1.zeroVector).x;
				fVar4 = (pUVar1.zeroVector).y;
				fVar3 = (pUVar1.zeroVector).z;
			}
			else {
				fVar2 = fVar2 / fVar5;
				fVar4 = 0.0 / fVar5;
				fVar3 = fVar3 / fVar5;
			}
		}
		UVar6.y = fVar4;
		UVar6.x = fVar2;
		UVar6.z = fVar3;
		UnityEngine_Quaternion.LookRotation(UVar6,UnityEngine_Vector3.upVector);
		if (pcRam0000000005e1aae8 == (code *)0x0) {
			pcRam0000000005e1aae8 = (code *)func_0x026009d0(&UNK_0118503e /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
		}
		(*pcRam0000000005e1aae8)(&stack0xffffffffffffffe0,&stack0xffffffffffffffd0);
		return (UnityEngine_Quaternion_o)ZEXT816(0);
	}

	private static bool LiveMark(MovementWatch.Watched w, Vector3 head, Quaternion headRotation, Vector3 left, Vector3 right)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Quaternion_o rotation;

		rotation = Wardraft_Player_MovementWatch.HeadYawInverse(headRotation,w);
		UVar7.x = left.x - head.x;
		UVar7.y = left.y - head.y;
		UVar7.z = left.z - head.z;
		UVar7 = UnityEngine_Quaternion.op_Multiply(rotation,UVar7);
		fVar3 = UVar7.y;
		fVar2 = UVar7.x;
		UVar8.x = right.x - head.x;
		UVar8.y = right.y - head.y;
		UVar8.z = right.z - head.z;
		UVar8 = UnityEngine_Quaternion.op_Multiply(rotation,UVar8);
		bVar1 = w.liveRefSet;
		if (bVar1 == false) {
			w.liveRefSet = true;
			(w.liveRefL).x = fVar2;
			(w.liveRefL).y = fVar3;
		}
		else {
			fVar4 = fVar2 - (w.liveRefL).x;
			fVar5 = fVar3 - (w.liveRefL).y;
			fVar6 = UVar7.z - (w.liveRefL).z;
			if ((fVar4 * fVar4 + fVar5 * fVar5 + fVar6 * fVar6 < 0.000225) && (fVar4 = UVar8.x - (w.liveRefR).x, fVar5 = UVar8.y - (w.liveRefR).y, fVar6 = UVar8.z - (w.liveRefR).z, fVar4 * fVar4 + fVar5 * fVar5 + fVar6 * fVar6 < 0.000225))
			{
				return false;
			}
			(w.liveRefL).x = fVar2;
			(w.liveRefL).y = fVar3;
		}
		(w.liveRefL).z = UVar7.z;
		(w.liveRefR).x = UVar8.x;
		(w.liveRefR).y = UVar8.y;
		(w.liveRefR).z = UVar8.z;
		return bVar1 != false;
	}

	private static bool Updated(MovementWatch.Watched w, WatchedPlayer p)
	{
		bool bVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined1 auStack_1b0 [44];
		undefined8 uStack_184;
		undefined8 uStack_17c;
		undefined1 auStack_150 [32];
		undefined8 uStack_130;
		float fStack_128;
		undefined1 auStack_f0 [20];
		undefined8 uStack_dc;
		float fStack_d4;
		undefined1 auStack_90 [8];
		undefined8 uStack_88;
		float fStack_80;

		if (w != null) {
			if ((((w.poseRefSet == false) || (uVar7 = (p.head).y, uVar11 = (p.head).z, uVar17 = (w.poseRefHead).y, uVar20 = (w.poseRefHead).z, fVar4 = (p.head).x - (w.poseRefHead).x, 1.5999998e-07 <= fVar4 * fVar4 + ((float)uVar7 - (float)uVar17) * ((float)uVar7 - (float)uVar17) + ((float)uVar11 - (float)uVar20) * ((float)uVar11 - (float)uVar20))) || (uVar8 = (p.leftHand).y, uVar12 = (p.leftHand).z, uVar18 = (w.poseRefL).y, uVar21 = (w.poseRefL).z, fVar4 = (p.leftHand).x - (w.poseRefL).x, 1.5999998e-07 <= fVar4 * fVar4 + ((float)uVar8 - (float)uVar18) * ((float)uVar8 - (float)uVar18) + ((float)uVar12 - (float)uVar21) * ((float)uVar12 - (float)uVar21))) || ((uVar9 = (p.rightHand).y, uVar13 = (p.rightHand).z, uVar19 = (w.poseRefR).y, uVar22 = (w.poseRefR).z, fVar4 = (p.rightHand).x - (w.poseRefR).x, 1.5999998e-07 <= fVar4 * fVar4 + ((float)uVar9 - (float)uVar19) * ((float)uVar9 - (float)uVar19) + ((float)uVar13 - (float)uVar22) * ((float)uVar13 - (float)uVar22) || ((uVar2 = (p.headRotation).x, uVar3 = (p.headRotation).y, uVar5 = (w.poseRefRotation).x, uVar6 = (w.poseRefRotation).y, uVar10 = (p.headRotation).z, uVar14 = (p.headRotation).w, uVar15 = (w.poseRefRotation).z, uVar16 = (w.poseRefRotation).w, fVar4 = (float)NEON_fminnm(ABS((float)uVar14 * (float)uVar16 + (float)uVar10 * (float)uVar15 + (float)uVar2 * (float)uVar5 + (float)uVar3 * (float)uVar6), 0x3f800000), fVar4 <= 0.999999 && (fVar4 = (float)func_0x05699b20(), 0.1 <= (fVar4 + fVar4) * 57.29578)))))) {
				bVar1 = true;
				w.poseRefSet = true;
				func_0x05699ae0(auStack_90,p,0x60);
				(w.poseRefHead).x = (float)(undefined4)uStack_88;
				(w.poseRefHead).y = (float)uStack_88._4_4_;
				(w.poseRefHead).z = fStack_80;
				func_0x05699ae0(auStack_f0,p,0x60);
				(w.poseRefL).x = (float)(undefined4)uStack_dc;
				(w.poseRefL).y = (float)uStack_dc._4_4_;
				(w.poseRefL).z = fStack_d4;
				func_0x05699ae0(auStack_150,p,0x60);
				(w.poseRefR).x = (float)(undefined4)uStack_130;
				(w.poseRefR).y = (float)uStack_130._4_4_;
				(w.poseRefR).z = fStack_128;
				func_0x05699ae0(auStack_1b0,p,0x60);
				(w.poseRefRotation).z = (float)(undefined4)uStack_17c;
				(w.poseRefRotation).w = (float)uStack_17c._4_4_;
				(w.poseRefRotation).x = (float)(undefined4)uStack_184;
				(w.poseRefRotation).y = (float)uStack_184._4_4_;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	private bool Near(MovementWatch.Watched w, Vector3 head, Transform ownRoot, double now)
	{
		float *ground;
		bool bVar1;
		MethodInfo *method_00;

		if (w != null) {
			if (0.10000000149011612 <= now - w.nearAt) {
				ground = &w.ground;
				w.nearAt = now;
				method_00 = ground;
				bVar1 = Wardraft_Player_MovementWatch.ComputeNear(this,head,ownRoot,ground,method);
				w._near_ = bVar1;
				if (((!bVar1) && (4.0 <= *ground)) && (bVar1 = Wardraft_Player_MovementWatch.AnythingToStandOn(this,head,ownRoot,method_00), bVar1)) {
					*ground = 0.0;
				}
			}
			return w._near_;
		}
		ThrowNullReferenceException();
	}

	private bool ComputeNear(Vector3 head, Transform ownRoot, out float ground)
	{
		Il2CppObject *__this_00;
		bool bVar1;
		int iVar2;
		uint uVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Collider_o *c;
		System_Collections_Generic_List_object__o *__this_01;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *pMVar6;
		UnityEngine_Collider_array *pUVar7;
		GorillaLocomotion_Player_o *pGVar8;
		UnityEngine_RaycastHit_array *pUVar9;
		long lVar10;
		ulong uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		System_Collections_Generic_List_Enumerator_T__o aSStack_1a0 [4];
		System_Collections_Generic_List_Enumerator_T__o SStack_130;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		UnityEngine_Object_o *pUStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		float fStack_94;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		fStack_94 = 0.0;
		uStack_d8 = 0;
		uStack_e0 = 0;
		pUStack_c8 = 0x0;
		uStack_d0 = 0;
		uStack_f8 = 0;
		uStack_100 = 0;
		uStack_e8 = 0;
		uStack_f0 = 0;
		uStack_118 = 0;
		SStack_130._current = 0x0;
		uStack_108 = 0;
		uStack_110 = 0;
		SStack_130._index = 0;
		SStack_130._version = 0;
		SStack_130._list = 0x0;
		pGVar8 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pGVar8,null);
		if (bVar1) {
			if (pGVar8 == null) goto LAB_02ba56e0;
			iVar2 = UnityEngine_LayerMask.get_value(&pGVar8.locomotionEnabledLayers);
			if (iVar2 == 0) goto LAB_02ba518c;
			iVar2 = UnityEngine_LayerMask.get_value(&pGVar8.locomotionEnabledLayers);
		}
		else {
		LAB_02ba518c:
			iVar2 = 1;
		}
		*ground = INFINITY;
		pUVar9 = this.rayHits;
		UVar15 = UnityEngine_Vector3.downVector;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar6 = 0x0;
		uVar3 = UnityEngine_Physics.RaycastNonAlloc(head,UVar15,pUVar9,500.0,iVar2,1);
		if (0 < (int)uVar3) {
			uVar11 = 0;
			lVar10 = 0x20;
			do {
				pUVar9 = this.rayHits;
				if (pUVar9 == null) goto LAB_02ba56e0;
				if ((uint)pUVar9.Length <= uVar11) goto LAB_02ba56e4;
				pUVar4 =  UnityEngine_RaycastHit.get_collider(((long)pUVar9.m_Items + lVar10 + -0x20));
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar1) {
					pUVar9 = this.rayHits;
					if (pUVar9 == null) goto LAB_02ba56e0;
					if ((uint)pUVar9.Length <= uVar11) goto LAB_02ba56e4;
					c = UnityEngine_RaycastHit.get_collider(((long)pUVar9.m_Items + lVar10 + -0x20));
					bVar1 = Wardraft_Player_MovementWatch.IsPlayerCollider(this,c,ownRoot,pMVar6);
					if (!bVar1) {
						pUVar9 = this.rayHits;
						if (pUVar9 == null) goto LAB_02ba56e0;
						if ((uint)pUVar9.Length <= uVar11) goto LAB_02ba56e4;
						fVar12 = UnityEngine_RaycastHit.get_distance(((long)pUVar9.m_Items + lVar10 + -0x20));
						if (fVar12 < *ground) {
							pUVar9 = this.rayHits;
							if (pUVar9 == null) goto LAB_02ba56e0;
							if ((uint)pUVar9.Length <= uVar11) goto LAB_02ba56e4;
							fVar12 = UnityEngine_RaycastHit.get_distance(((long)pUVar9.m_Items + lVar10 + -0x20));
							*ground = fVar12;
						}
					}
				}
				uVar11 = uVar11 + 1;
				lVar10 = lVar10 + 0x2c;
			} while (uVar3 != uVar11);
		}
		if (3.0 < *ground) {
			pUVar7 = this.hits;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar6 = 0x0;
			uVar3 = UnityEngine_Physics.OverlapSphereNonAlloc(head,2.2,pUVar7,iVar2,1);
			if (0 < (int)uVar3) {
				uVar11 = 0;
				do {
					pUVar7 = this.hits;
					if (pUVar7 == null) goto LAB_02ba56e0;
					if ((uint)pUVar7.Length <= uVar11) {
		LAB_02ba56e4:
						ThrowIndexOutOfRangeException();
					}
					pUVar4 = pUVar7[uVar11];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (bVar1) {
						pUVar7 = this.hits;
						if (pUVar7 == null) goto LAB_02ba56e0;
						if ((uint)pUVar7.Length <= uVar11) goto LAB_02ba56e4;
						bVar1 = Wardraft_Player_MovementWatch.IsPlayerCollider(this,pUVar7[uVar11],ownRoot,pMVar6);
						if (!bVar1) {
							return true;
						}
					}
					uVar11 = uVar11 + 1;
				} while (uVar3 != uVar11);
			}
			if ((Wardraft_Maps_Zipline_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 =  Wardraft_Maps_Zipline.All;
			if (__this_01 == null) {
		LAB_02ba56e0:
				ThrowNullReferenceException();
			}
			System_Collections_Generic_List<object>.GetEnumerator(aSStack_1a0,__this_01, Method_System_Collections_Generic_List<Zipline>_GetEnumerator__);
			SStack_c0._index = aSStack_1a0[0]._index;
			SStack_c0._version = aSStack_1a0[0]._version;
			SStack_c0._list = aSStack_1a0[0]._list;
			SStack_c0._current = aSStack_1a0[0]._current;
			do {
				do {
					bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Zipline>_MoveNext__);
					__this_00 = SStack_c0._current;
					if (!bVar1) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Zipline>_Dispose__);
						if (this.remotes != null) {
							System_Collections_Generic_List<WatchedPlayer>.GetEnumerator(aSStack_1a0,this.remotes,  Method_System_Collections_Generic_List<WatchedPlayer>_GetEnumerator__);
							func_0x05699ae0(&SStack_130,aSStack_1a0,0x70);
							while (bVar1 = System_Collections_Generic_List_Enumerator<WatchedPlayer>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_MoveNext__), pUVar4 = pUStack_c8, bVar1) {
								fVar12 = (float)uStack_118;
								fVar13 = uStack_118._4_4_;
								fVar14 = (float)uStack_110;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(pUVar4,ownRoot);
								if ((bVar1) && (fVar12 = fVar12 - head.x, fVar13 = fVar13 - head.y, fVar14 = fVar14 - head.z, fVar12 * fVar12 + fVar13 * fVar13 + fVar14 * fVar14 <= 6.25)) {
									System_Collections_Generic_List_Enumerator<WatchedPlayer>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_Dispose__);
									return true;
								}
							}
							System_Collections_Generic_List_Enumerator<WatchedPlayer>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_Dispose__);
							pGVar8 = GorillaLocomotion_Player._instance;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pGVar8,null);
							if (!bVar1) {
								return false;
							}
							if (pGVar8 != null) {
								pUVar4 = pGVar8.headCollider;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
								if (!bVar1) {
									return false;
								}
								pUVar5 = UnityEngine_Component.get_transform(pGVar8);
								if (pUVar5 != null) {
									pUVar5 = UnityEngine_Transform.get_root(pUVar5);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar1 = UnityEngine_Object.op_Inequality(pUVar5,ownRoot);
									if (!bVar1) {
										return false;
									}
									if ((pGVar8.headCollider != null) && (pUVar5 = UnityEngine_Component.get_transform(pGVar8.headCollider), pUVar5 != null)) {
										UVar15 = UnityEngine_Transform.get_position(pUVar5);
										fVar12 = UVar15.x - head.x;
										fVar13 = UVar15.y - head.y;
										fVar14 = UVar15.z - head.z;
										if (6.25 < fVar14 * fVar14 + fVar12 * fVar12 + fVar13 * fVar13) {
											return false;
										}
										return true;
									}
								}
							}
						}
						goto LAB_02ba56e0;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
				} while (bVar1);
				Wardraft_Maps_Zipline.Closest(__this_00,head,&fStack_94);
			} while (2.5 < fStack_94);
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Zipline>_Dispose__);
		}
		return true;
	}

	private static int get_StandMask()
	{
		int iVar1;
		uint uVar2;
		System_String_array *layerNames;

		iVar1 = Wardraft_Player_MovementWatch.standMask;
		if (iVar1 != 0) {
			return iVar1;
		}
		layerNames = func_0x02600adc(string___TypeInfo,10);
		if ((int)layerNames.Length != 0) {
			layerNames[0] = "UI";
			func_0x026009b8(layerNames.m_Items);
			if (1 < (uint)layerNames.Length) {
				layerNames[1] = "Left Hand";
				func_0x026009b8(layerNames.m_Items + 1);
				if (2 < (uint)layerNames.Length) {
					layerNames[2] = "Right Hand";
					func_0x026009b8(layerNames.m_Items + 2);
					if (3 < (uint)layerNames.Length) {
						layerNames[3] = "Grabbable";
						func_0x026009b8(layerNames.m_Items + 3);
						if (4 < (uint)layerNames.Length) {
							layerNames[4] = "Debris";
							func_0x026009b8(layerNames.m_Items + 4);
							if (5 < (uint)layerNames.Length) {
								layerNames[5] = "FirstPersonOnly";
								func_0x026009b8(layerNames.m_Items + 5);
								if (6 < (uint)layerNames.Length) {
									layerNames[6] = "FirstPersonHidden";
									func_0x026009b8(layerNames.m_Items + 6);
									if (7 < (uint)layerNames.Length) {
										layerNames[7] = "Hitbox";
										func_0x026009b8(layerNames.m_Items + 7);
										if (8 < (uint)layerNames.Length) {
											layerNames[8] = "Ragdoll";
											func_0x026009b8(layerNames.m_Items + 8);
											if (9 < (uint)layerNames.Length) {
												layerNames[9] = "BoundaryBarrier";
												func_0x026009b8();
												uVar2 = UnityEngine_LayerMask.GetMask(layerNames);
												Wardraft_Player_MovementWatch.standMask = ~uVar2;
												return ~uVar2;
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
		ThrowIndexOutOfRangeException();
	}

	private bool AnythingToStandOn(Vector3 head, Transform ownRoot)
	{
		UnityEngine_Vector3_o direction;
		bool bVar1;
		bool bVar2;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		Wardraft_Player_MovementWatch_o *method_00;
		UnityEngine_Collider_o *c;
		MethodInfo *pMVar6;
		int iVar7;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Collider_array *pUVar8;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_RaycastHit_array *pUVar10;
		ulong uVar11;
		long lVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		System_Collections_Generic_List_Enumerator_T__o aSStack_170 [4];
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		UnityEngine_Object_o *pUStack_98;

		method_00 = this;
		uStack_a8 = 0;
		uStack_b0 = 0;
		pUStack_98 = 0x0;
		uStack_a0 = 0;
		uStack_c8 = 0;
		uStack_d0 = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		uStack_e8 = 0;
		SStack_100._current = 0x0;
		uStack_d8 = 0;
		uStack_e0 = 0;
		SStack_100._index = 0;
		SStack_100._version = 0;
		SStack_100._list = 0x0;
		x = GorillaLocomotion_Player._instance;
		uVar3 = Wardraft_Player_MovementWatch.get_StandMask(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_02ba59f8;
			uVar4 = UnityEngine_LayerMask.get_value(&x.locomotionEnabledLayers);
		}
		else {
			uVar4 = 0;
		}
		pUVar8 = this.wideHits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		pMVar6 = 0x0;
		uVar5 = UnityEngine_Physics.OverlapSphereNonAlloc(head,3.0,pUVar8,uVar4 | uVar3,1);
		pUVar8 = this.wideHits;
		if (pUVar8 != null) {
			if ((int)pUVar8.Length <= (int)uVar5) {
				return true;
			}
			if ((int)uVar5 < 1) {
		LAB_02ba59fc:
				pUVar10 = this.rayHits;
				direction = UnityEngine_Vector3.downVector;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar6 = 0x0;
				uVar3 = UnityEngine_Physics.RaycastNonAlloc(head,direction,pUVar10,4.0,uVar4 | uVar3,1);
				if (0 < (int)uVar3) {
					uVar11 = 0;
					lVar12 = 0x20;
					do {
						pUVar10 = this.rayHits;
						if (pUVar10 == null) goto LAB_02ba59f8;
						if ((uint)pUVar10.Length <= uVar11) {
		LAB_02ba5c20:
							ThrowIndexOutOfRangeException();
						}
						pUVar9 =  UnityEngine_RaycastHit.get_collider(((long)pUVar10.m_Items + lVar12 + -0x20));
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar9,null);
						if (bVar1) {
							pUVar10 = this.rayHits;
							if (pUVar10 == null) goto LAB_02ba59f8;
							if ((uint)pUVar10.Length <= uVar11) goto LAB_02ba5c20;
							c = UnityEngine_RaycastHit.get_collider(((long)pUVar10.m_Items + lVar12 + -0x20));
							bVar1 = Wardraft_Player_MovementWatch.IsPlayerCollider(this,c,ownRoot,pMVar6);
							if (!bVar1) {
								return true;
							}
						}
						uVar11 = uVar11 + 1;
						lVar12 = lVar12 + 0x2c;
					} while (uVar3 != uVar11);
				}
				if (this.remotes != null) {
					System_Collections_Generic_List<WatchedPlayer>.GetEnumerator(aSStack_170,this.remotes,  Method_System_Collections_Generic_List<WatchedPlayer>_GetEnumerator__);
					func_0x05699ae0(&SStack_100,aSStack_170,0x70);
					do {
						bVar1 = System_Collections_Generic_List_Enumerator<WatchedPlayer>.MoveNext(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_MoveNext__);
						pUVar9 = pUStack_98;
						if (!bVar1) {
							iVar7 = 0xe;
							goto LAB_02ba5bd4;
						}
						fVar13 = (float)uStack_e8;
						fVar14 = uStack_e8._4_4_;
						fVar15 = (float)uStack_e0;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar9,ownRoot);
					} while ((!bVar2) || (fVar13 = fVar13 - head.x, fVar14 = fVar14 - head.y, fVar15 = fVar15 - head.z, 9.0 < fVar13 * fVar13 + fVar14 * fVar14 + fVar15 * fVar15));
					iVar7 = 0xd;
		LAB_02ba5bd4:
					System_Collections_Generic_List_Enumerator<WatchedPlayer>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<WatchedPlayer>_Dispose__);
					return bVar1 && iVar7 == 0xd;
				}
			}
			else {
				uVar11 = 0;
				do {
					if ((uint)pUVar8.Length <= uVar11) goto LAB_02ba5c20;
					pUVar9 = pUVar8[uVar11];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar9,null);
					if (bVar1) {
						pUVar8 = this.wideHits;
						if (pUVar8 == null) break;
						if ((uint)pUVar8.Length <= uVar11) goto LAB_02ba5c20;
						bVar1 = Wardraft_Player_MovementWatch.IsPlayerCollider(this,pUVar8[uVar11],ownRoot,pMVar6);
						if (!bVar1) {
							return true;
						}
					}
					if ((ulong)uVar5 - 1 == uVar11) goto LAB_02ba59fc;
					pUVar8 = this.wideHits;
					uVar11 = uVar11 + 1;
				} while (pUVar8 != null);
			}
		}
		LAB_02ba59f8:
		ThrowNullReferenceException();
	}

	private bool IsPlayerCollider(Collider c, Transform ownRoot)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		UnityEngine_Transform_o *pUVar6;
		System_Collections_Generic_HashSet_Transform__o *pSVar7;
		VirtualInvokeData *pVVar8;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		Il2CppClass *pIVar9;
		System_Int32_array *pSVar10;
		ulonglong uVar11;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar12;
		ulong uVar13;
		int *piVar14;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar15;
		Il2CppObject *pIVar16;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar17;
		uint uVar18;
		int iVar19;

		if ((c != null) && (pUVar6 = UnityEngine_Component.get_transform(c), pUVar6 != null)) {
			pUVar6 = UnityEngine_Transform.get_root(pUVar6);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar6,ownRoot);
			pMVar3 = Method_System_Collections_Generic_HashSet<Transform>_Contains__;
			if (bVar4) {
				return true;
			}
			pSVar7 = this.playerRoots;
			if (pSVar7 != null) {
				if (pSVar7._buckets != null) {
					iVar5 = FUN_0469ccb8(pSVar7,pUVar6, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<Transform>_Contains__ + 0x20) + 0xc0) + 0xb0));
					pSVar10 = pSVar7._buckets;
					if (pSVar10 == null) {
		LAB_04698560:
						ThrowNullReferenceException();
					}
					uVar18 = (uint)pSVar10.Length;
					iVar19 = 0;
					if (uVar18 != 0) {
						iVar19 = iVar5 / (int)uVar18;
					}
					uVar2 = iVar5 - iVar19 * uVar18;
					if (uVar18 <= uVar2) {
		LAB_04698520:
						ThrowIndexOutOfRangeException();
					}
					uVar18 = pSVar10[(int)uVar2] - 1;
					if (-1 < (int)uVar18) {
						pSVar17 = pSVar7._slots;
						if (pSVar17 == null) goto LAB_04698560;
						uVar11 = pSVar17.Length;
						iVar19 = 0;
						do {
							if ((uint)uVar11 <= uVar18) goto LAB_04698520;
							if (pSVar17[uVar18].hashCode == iVar5) {
								pSVar15 = pSVar7._comparer;
								if (pSVar15 == null) goto LAB_04698560;
								pIVar9 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x20);
								pIVar16 = pSVar17[uVar18].value;
								if (((pIVar9._2).field_0x6d & 1) == 0) {
									pIVar9 = func_0x025e34b4(pIVar9);
								}
								pSVar12 = pSVar15.klass;
								uVar1._0_1_ = (pSVar12._2).rank;
								uVar1._1_1_ = (pSVar12._2).minimumAlignment;
								uVar13 = (ulong)uVar1;
								if (uVar13 != 0) {
									piVar14 = &((pSVar12._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == pIVar9)
										{
											pVVar8 = pSVar12.vtable + *piVar14;
											goto LAB_046984bc;
										}
										uVar13 = uVar13 - 1;
										piVar14 = piVar14 + 4;
									} while (uVar13 != 0);
								}
								pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pSVar15,pIVar9,0);
		LAB_046984bc:
								uVar13 = (*pVVar8.methodPtr)(pSVar15,pIVar16,pUVar6,pVVar8.method);
								if ((uVar13 & 1) != 0) {
									return true;
								}
								uVar11 = pSVar17.Length;
							}
							if ((int)(uint)uVar11 <= iVar19) {
								func_0x02600a20(&System_InvalidOperationException_TypeInfo);
								__this_00 = func_0x02600c80();
								message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
								System_InvalidOperationException.ctor(__this_00,message);
								FUN_02600b5c(__this_00,pMVar3);
							}
							if ((uint)uVar11 <= uVar18) goto LAB_04698520;
							uVar18 = pSVar17[uVar18].next;
							iVar19 = iVar19 + 1;
						} while (-1 < (int)uVar18);
					}
				}
				return false;
			}
		}
		ThrowNullReferenceException();
	}

	private void HookCombat(CombatNetwork net)
	{
		System_Action_ExplosionEvent__c *pSVar1;
		bool bVar2;
		System_Action_ExplosionEvent__o *pSVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_ExplosionEvent__o *pSVar6;
		Wardraft_Combat_CombatNetwork_o **ppWVar7;
		System_Action_ExplosionEvent__o *a;
		Wardraft_Combat_CombatNetwork_o *pWVar8;

		ppWVar7 = &this.hookedCombat;
		pWVar8 = *ppWVar7;
		if (net != pWVar8) {
			if (pWVar8 != null) {
				pSVar3 =  func_0x02600c80(System_Action<ExplosionEvent>_TypeInfo);
				System_Action<ExplosionEvent>.ctor(pSVar3,this, (longlong)Method_Wardraft_Player_MovementWatch_OnExploded__, 0x0);
				Wardraft_Combat_CombatNetwork.remove_Exploded(pWVar8,pSVar3);
			}
			*ppWVar7 = net;
			func_0x026009b8(ppWVar7,net);
			pWVar8 = *ppWVar7;
			if (pWVar8 != null) {
				pSVar3 =  func_0x02600c80(System_Action<ExplosionEvent>_TypeInfo);
				System_Action<ExplosionEvent>.ctor(pSVar3,this, (longlong)Method_Wardraft_Player_MovementWatch_OnExploded__, 0x0);
				a = pWVar8.Exploded;
				do {
					pSVar4 = System_Delegate.Combine(a,pSVar3);
					pSVar1 = System_Action<ExplosionEvent>_TypeInfo;
					if (pSVar4 == null) {
						lVar5 = 0;
					}
					else {
						lVar5 = func_0x02600b70(pSVar4,System_Action<ExplosionEvent>_TypeInfo);
						if (lVar5 == 0) {
							ThrowInvalidCastException(pSVar4,pSVar1);
						}
					}
					pSVar6 = func_0x025c3720(&pWVar8.Exploded,lVar5,a);
					bVar2 = a != pSVar6;
					a = pSVar6;
				} while (bVar2);
				return;
			}
		}
		return;
	}

	private void OnExploded(ExplosionEvent e)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Player_MovementWatch_Watched_o *pWVar2;
		float fVar3;
		double now;
		float fVar4;
		undefined4 uVar5;
		undefined8 uVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_78;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_60;

		SStack_60._dictionary = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._currentValue = 0x0;
		now = UnityEngine_Time.get_realtimeSinceStartupAsDouble();
		if ((this.watched != null) && (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( this.watched,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_get_Values__), __this_00 != null)) {
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_78,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_MovementWatch_Watched>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._dictionary = SStack_78._dictionary;
			SStack_60._currentValue = SStack_78._currentValue;
			while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_MovementWatch_Watched>_MoveNext__), bVar1) {
				uVar6 = *(undefined8 *)((long)&SStack_60._currentValue[4].klass + 4);
				uVar9 = (e.position).y;
				uVar11 = (e.position).z;
				fVar3 = *(float *)&SStack_60._currentValue[4].klass - (e.position).x;
				fVar4 = (float)uVar6 - (float)uVar9;
				fVar7 = (float)((ulong)uVar6 >> 0x20) - (float)uVar11;
				if (fVar3 * fVar3 + fVar4 * fVar4 + fVar7 * fVar7 <= 169.0) {
					Wardraft_Player_MovementTracker.Restart(SStack_60._currentValue[1].klass,now,6.0, method_00);
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_MovementWatch_Watched>_Dispose__);
			pWVar2 = this.self;
			if ((pWVar2 != null) && (uVar5 = (pWVar2.lastHead).y, uVar8 = (pWVar2.lastHead).z, uVar10 = (e.position).y, uVar12 = (e.position).z, fVar3 = (pWVar2.lastHead).x - (e.position).x, fVar3 * fVar3 + ((float)uVar5 - (float)uVar10) * ((float)uVar5 - (float)uVar10) + ((float)uVar8 - (float)uVar12) * ((float)uVar8 - (float)uVar12) <= 169.0)) {
				if (pWVar2.tracker == null) goto LAB_02ba61d4;
				Wardraft_Player_MovementTracker.Restart(pWVar2.tracker,now,6.0,method_01);
			}
			return;
		}
		LAB_02ba61d4:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_MovementWatch_StaticFields *pWVar4;
		MethodInfo *in_x2;
		Wardraft_Player_MovementWatch_o *x;

		Wardraft_Player_MovementWatch.HookCombat(this,0x0,in_x2);
		x = Wardraft_Player_MovementWatch._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			Wardraft_Player_MovementWatch._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_Player_MovementWatch_TypeInfo.static_fields;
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
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__MovementWatch_Watched__o *__this_00;
		System_Collections_Generic_List_WatchedPlayer__o *__this_01;
		System_Collections_Generic_HashSet_object__o *pSVar1;
		UnityEngine_Collider_array *pUVar2;
		UnityEngine_RaycastHit_array *pUVar3;
		System_Collections_Generic_List_int__o *__this_02;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_MovementWatch_Watched>__ctor__);
		this.watched = __this_00;
		func_0x026009b8(&this.watched,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<WatchedPlayer>_TypeInfo);
		System_Collections_Generic_List<WatchedPlayer>.ctor(__this_01, Method_System_Collections_Generic_List<WatchedPlayer>__ctor__);
		this.remotes = __this_01;
		func_0x026009b8(&this.remotes,__this_01);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_HashSet<Transform>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(pSVar1, Method_System_Collections_Generic_HashSet<Transform>__ctor__);
		this.playerRoots = pSVar1;
		func_0x026009b8(&this.playerRoots,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(pSVar1,Method_System_Collections_Generic_HashSet<string>__ctor__);
		this.reportedKeys = pSVar1;
		func_0x026009b8(&this.reportedKeys,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(pSVar1,Method_System_Collections_Generic_HashSet<string>__ctor__);
		this.idSpoofSent = pSVar1;
		func_0x026009b8(&this.idSpoofSent,pSVar1);
		pUVar2 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0x10);
		this.hits = pUVar2;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,0x10);
		this.rayHits = pUVar3;
		func_0x026009b8();
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_02,Method_System_Collections_Generic_List<int>__ctor__);
		this.gone = __this_02;
		func_0x026009b8(&this.gone,__this_02);
		this.session = "";
		func_0x026009b8();
		this.reportSession = "";
		func_0x026009b8();
		this.lastFrameAt = -1.0;
		pUVar2 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0x40);
		this.wideHits = pUVar2;
		func_0x026009b8();
		this.selfTeleports = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

