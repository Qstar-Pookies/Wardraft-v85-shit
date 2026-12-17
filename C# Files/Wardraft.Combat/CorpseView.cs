// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private enum CorpseView.Kind // TypeDefIndex: 1642
{
	// Fields
	public int value__; // 0x0
	public const CorpseView.Kind Torso = 0;
	public const CorpseView.Kind Neck = 1;
	public const CorpseView.Kind Shoulder = 2;
	public const CorpseView.Kind Elbow = 3;
	public const CorpseView.Kind Wrist = 4;
}

// Namespace: 
private struct CorpseView.Part // TypeDefIndex: 1643
{
	// Fields
	public Transform bone; // 0x0
	public Rigidbody body; // 0x8
	public Collider collider; // 0x10
	public int parent; // 0x18
	public CorpseView.Kind kind; // 0x1C
	public ArmIK arm; // 0x20
	public Vector3 axis; // 0x28
	public Vector3 secondary; // 0x34
	public Quaternion refRel; // 0x40
	public float lowX; // 0x50
	public float highX; // 0x54
	public float limY; // 0x58
	public float limZ; // 0x5C
	public float spring; // 0x60
	public float damper; // 0x64
	public Vector3 connectedAnchor; // 0x68
}

// Namespace: 
[CompilerGenerated]
private struct CorpseView.<>c__DisplayClass78_0 // TypeDefIndex: 1644
{
	// Fields
	public Dictionary<Transform, Matrix4x4> bind; // 0x0
	public Transform space; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class CorpseView.<PostStep>d__83 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1645
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CorpseView <>4__this; // 0x20
	private WaitForFixedUpdate <wait>5__2; // 0x28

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
		UnityEngine_WaitForFixedUpdate_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Combat_CorpseView_o *__this_01;

		__this_01 = this.__4__this;
		if (this.__1__state == 0) {
			this.__1__state = -1;
			__this_00 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
			UnityEngine_WaitForFixedUpdate.ctor(__this_00);
			this._wait_5__2 = __this_00;
			func_0x026009b8(&this._wait_5__2,__this_00);
			if (__this_01 != null) goto LAB_02be5fc8;
		}
		else {
			if (this.__1__state != 1) {
				return false;
			}
			this.__1__state = -1;
			if (__this_01 != null) {
				if ((__this_01.active != false) && (__this_01.frozen == false)) {
					Wardraft_Combat_CorpseView.ProjectLimits(__this_01,method);
					Wardraft_Combat_CorpseView.KeepOutOfWorld(__this_01,method_00);
					if (__this_01.skippedPairs == null) goto LAB_02be5ffc;
					if (0 < __this_01.skippedPairs._size) {
						Wardraft_Combat_CorpseView.RestoreSeparatedPairs(__this_01,method_01);
					}
				}
		LAB_02be5fc8:
				if (__this_01.active == false) {
					return false;
				}
				this.__2__current = this._wait_5__2;
				func_0x026009b8(&this.__2__current);
				this.__1__state = 1;
				return true;
			}
		}
		LAB_02be5ffc:
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Combat_CorpseView_<PostStep>d__83_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Combat
public class CorpseView : MonoBehaviour // TypeDefIndex: 1646
{
	// Fields
	public const int Layer = 14;
	public const float RelaxedCurl = 0.35;
	private const float TorsoMass = 14;
	private const float HeadMass = 4.5;
	private const float UpperMass = 2.8;
	private const float ForeMass = 1.7;
	private const float HandMass = 0.7;
	private Transform modelRoot; // 0x20
	private SkinnedMeshRenderer meshRenderer; // 0x28
	private readonly Dictionary<string, Transform> copyByPath; // 0x30
	[TupleElementNames(new[] { "live", "copy" })]
	private readonly List<ValueTuple<Transform, Transform>> bonePairs; // 0x38
	private readonly Dictionary<Transform, Vector3> buildLocalPos; // 0x40
	[TupleElementNames(new[] { "a", "b" })]
	private readonly List<ValueTuple<int, int>> freePairs; // 0x48
	[TupleElementNames(new[] { "a", "b" })]
	private readonly List<ValueTuple<int, int>> skippedPairs; // 0x50
	private CorpseView.Part[] parts; // 0x58
	private Transform liveRoot; // 0x60
	private float startTime; // 0x68
	private float lifetime; // 0x6C
	private Vector3 groundPos; // 0x70
	private bool active; // 0x7C
	private bool frozen; // 0x7D
	private static readonly List<CorpseView> all; // 0x0
	private static bool layersConfigured; // 0x8
	[CompilerGenerated]
	private PlayerCombatState <Owner>k__BackingField; // 0x80
	[CompilerGenerated]
	private static Action<CorpseView> Shown; // 0x10
	[CompilerGenerated]
	private static Action<CorpseView> Hidden; // 0x18
	private float headRadius; // 0x88
	private float torsoLength; // 0x8C
	private const float ContactOffset = 0.03;
	public const float ProjectAbove = 1;
	private int projections; // 0x90
	public const float SinkTolerance = 0.015;
	private int lifts; // 0x94
	private int blockedByWorld; // 0x98
	private int worldMask; // 0x9C
	private static readonly Collider[] worldHits; // 0x20
	private readonly Dictionary<Transform, Transform> mapCache; // 0xA0
	public static bool LegacyNoWarm; // 0x28
	public static int WarmCount; // 0x2C
	public static int ShowCount; // 0x30
	public static double WorstShowMs; // 0x38
	public static double WorstFirstShowMs; // 0x40
	public static double WorstRepeatShowMs; // 0x48
	public static string LastSlowShow; // 0x50
	private readonly Stopwatch showWatch; // 0xA8
	private bool everActivated; // 0xB0
	private bool warmedOnce; // 0xB1
	public static double LastWarmMs; // 0x58
	[CompilerGenerated]
	private static Action<CorpseView> Warming; // 0x60
	private float settleFrom; // 0xB4
	public const float MaxSettleSeconds = 4;
	private const float LimitContact = 5;
	public const float DampRate = 1.5;
	private static readonly Collider[] overlap; // 0x68
	private bool driven; // 0xB8
	private bool driveFinal; // 0xB9
	private int drivenSeq; // 0xBC
	private int driveCount; // 0xC0
	private float driveStart; // 0xC4
	private readonly Vector3[] fromP; // 0xC8
	private readonly Vector3[] toP; // 0xD0
	private readonly Quaternion[] fromQ; // 0xD8
	private readonly Quaternion[] toQ; // 0xE0
	[CompilerGenerated]
	private static int <LatePlaced>k__BackingField; // 0x70
	public const float FinalGlideMax = 0.25;
	[CompilerGenerated]
	private static int <FinalKeptLocal>k__BackingField; // 0x74
	[CompilerGenerated]
	private static float <LastFinalDiff>k__BackingField; // 0x78
	private bool pendingFinal; // 0xE8
	public const float FinalBlendSeconds = 0.5;
	public const float FinalWaitSeconds = 3;
	[CompilerGenerated]
	private static int <StreamIgnored>k__BackingField; // 0x7C
	[CompilerGenerated]
	private static int <FinalLocks>k__BackingField; // 0x80
	public const float SafetyHideSeconds = 10;
	public const float StreamSilentSeconds = 0.5;
	[CompilerGenerated]
	private static int <StreamReleases>k__BackingField; // 0x84

	// Properties
	public bool IsShowing { get; }
	public float Age { get; }
	public Transform BodyTransform { get; }
	public Vector3 GroundPoint { get; }
	public Rigidbody TorsoBody { get; }
	public Rigidbody HeadBody { get; }
	public int BodyCount { get; }
	public bool IsFrozen { get; }
	public int CollidingPairCount { get; }
	public int SkippedPairCount { get; }
	public PlayerCombatState Owner { get; set; }
	public SkinnedMeshRenderer BodyMesh { get; }
	public SphereCollider HeadCollider { get; }
	public Transform LiveRoot { get; }
	public static IReadOnlyList<CorpseView> All { get; }
	public bool IsBuilt { get; }
	public int Projections { get; }
	public int Lifts { get; }
	public int ProjectionsBlockedByWorld { get; }
	public bool IsDriven { get; }
	public bool IsLockedFinal { get; }
	public Vector3 TorsoPosition { get; }
	public static int LatePlaced { get; set; }
	public static int FinalKeptLocal { get; set; }
	public static float LastFinalDiff { get; set; }
	public static int StreamIgnored { get; set; }
	public static int FinalLocks { get; set; }
	public bool FinalPending { get; }
	public static int StreamReleases { get; set; }

	// Methods

	public bool get_IsShowing()
	{
		return this.active;
	}

	public float get_Age()
	{
		float fVar1;

		if (this.active == false) {
			fVar1 = 3.4028235e+38;
		}
		else {
			fVar1 = UnityEngine_Time.get_time();
			fVar1 = fVar1 - this.startTime;
		}
		return fVar1;
	}

	public Transform get_BodyTransform()
	{
		UnityEngine_Transform_o *pUVar1;
		Wardraft_Combat_CorpseView_Part_array *pWVar2;

		pWVar2 = this.parts;
		if (pWVar2 == null) {
			if (pcRam0000000005e1ad48 == (code *)0x0) {
				pcRam0000000005e1ad48 = (code *)func_0x026009d0(&UNK_0118d537 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
			}
			pUVar1 = (*pcRam0000000005e1ad48)(this);
			return pUVar1;
		}
		if ((int)pWVar2.Length != 0) {
			return pWVar2[0].bone;
		}
		ThrowIndexOutOfRangeException();
	}

	public Vector3 get_GroundPoint()
	{
		return this.groundPos;
	}

	public Rigidbody get_TorsoBody()
	{
		UnityEngine_Rigidbody_o *pUVar1;
		Wardraft_Combat_CorpseView_Part_array *pWVar2;

		pWVar2 = this.parts;
		if (pWVar2 == null) {
			pUVar1 = 0x0;
		}
		else {
			pUVar1 = pWVar2[0].body;
		}
		return pUVar1;
	}

	public Rigidbody get_HeadBody()
	{
		Wardraft_Combat_CorpseView_Part_array *pWVar1;

		pWVar1 = this.parts;
		if ((pWVar1 != null) && (1 < (int)pWVar1.Length)) {
			return pWVar1[1].body;
		}
		return 0x0;
	}

	public int get_BodyCount()
	{
		if (this.parts != null) {
			return (int)this.parts.Length;
		}
		return 0;
	}

	public bool get_IsFrozen()
	{
		return this.frozen;
	}

	public int get_CollidingPairCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if ((this.freePairs != null) && (this.skippedPairs != null)) {
			return this.freePairs._size - this.skippedPairs._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public int get_SkippedPairCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.skippedPairs != null) {
			return this.skippedPairs._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public static CorpseView Create(string name)
	{
		System_String_o *name_00;
		UnityEngine_GameObject_o *pUVar1;
		Wardraft_Combat_CorpseView_o *this;

		name_00 = System_String.Concat("Corpse_",name);
		pUVar1 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar1,name_00);
		if (((pUVar1 != null) && (this =  UnityEngine_GameObject.AddComponent<object>(pUVar1, Method_UnityEngine_GameObject_AddComponent<CorpseView>__), this != null)) && (pUVar1 = UnityEngine_Component.get_gameObject(this), pUVar1 != null)) {
			UnityEngine_GameObject.SetActive(pUVar1,false);
			return this;
		}
		ThrowNullReferenceException();
	}

	public static void ConfigureLayers()
	{
		Wardraft_Combat_CorpseView_StaticFields *pWVar1;
		int layer2;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Combat_CorpseView_TypeInfo.static_fields;
		if (pWVar1.layersConfigured == false) {
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar1 = Wardraft_Combat_CorpseView_TypeInfo.static_fields;
			}
			pWVar1.layersConfigured = true;
			layer2 = 0;
			do {
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.IgnoreLayerCollision(0xe,layer2,layer2 != 0 && layer2 != 0xe);
				layer2 = layer2 + 1;
			} while (layer2 != 0x20);
		}
		return;
	}

	private void OnDestroy()
	{
		int index;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		__this_00 =  Wardraft_Combat_CorpseView.all;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(__this_00._items,this,0,__this_00._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<CorpseView>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public PlayerCombatState get_Owner()
	{
		return this._Owner_k__BackingField;
	}

	[CompilerGenerated]
	public void set_Owner(PlayerCombatState value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_PlayerCombatState_o **ppWVar4;

		ppWVar4 = &this._Owner_k__BackingField;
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

	public SkinnedMeshRenderer get_BodyMesh()
	{
		return this.meshRenderer;
	}

	public SphereCollider get_HeadCollider()
	{
		byte bVar1;
		Wardraft_Combat_CorpseView_Part_array *pWVar2;
		UnityEngine_Collider_o *pUVar3;

		pWVar2 = this.parts;
		if (((pWVar2 != null) && (1 < (int)pWVar2.Length)) && (pUVar3 = pWVar2[1].collider, pUVar3 != null)) {
			bVar1 = (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment;
			if (bVar1 <= (pUVar3.klass._2).naturalAligment) {
				if ((pUVar3.klass._2).typeHierarchy[(ulong)bVar1 - 1] == UnityEngine_SphereCollider_TypeInfo) {
					return pUVar3;
				}
				return 0x0;
			}
		}
		return 0x0;
	}

	[CompilerGenerated]
	public static void add_Shown(Action<CorpseView> value)
	{
		System_Action_CorpseView__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_CorpseView__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_CorpseView__o *a;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		a = Wardraft_Combat_CorpseView.Shown;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<CorpseView>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<CorpseView>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_CorpseView.Shown,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Shown(Action<CorpseView> value)
	{
		System_Action_CorpseView__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_CorpseView__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_CorpseView__o *source;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		source = Wardraft_Combat_CorpseView.Shown;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<CorpseView>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<CorpseView>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_CorpseView.Shown,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void add_Hidden(Action<CorpseView> value)
	{
		System_Action_CorpseView__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_CorpseView__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_CorpseView__o *a;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		a = Wardraft_Combat_CorpseView.Hidden;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<CorpseView>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<CorpseView>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_CorpseView.Hidden,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Hidden(Action<CorpseView> value)
	{
		System_Action_CorpseView__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_CorpseView__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_CorpseView__o *source;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		source = Wardraft_Combat_CorpseView.Hidden;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<CorpseView>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<CorpseView>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_CorpseView.Hidden,lVar4, source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public Transform get_LiveRoot()
	{
		return this.liveRoot;
	}

	public void ShrinkHead(bool shrink)
	{
		float fVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		float fVar3;

		method_00 = (ulong)shrink;
		x = Wardraft_Combat_CorpseView.get_HeadCollider(this,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		fVar3 = this.headRadius;
		if (0.0 <= fVar3) {
			if (x == null) goto LAB_02bd7ee8;
		}
		else {
			if (x == null) {
		LAB_02bd7ee8:
				ThrowNullReferenceException();
			}
			fVar3 = UnityEngine_SphereCollider.get_radius(x);
			this.headRadius = fVar3;
		}
		fVar1 = fVar3 * 0.45;
		if (!shrink) {
			fVar1 = fVar3;
		}
		if (pcRam0000000005e1c708 == (code *)0x0) {
			pcRam0000000005e1c708 = (code *)func_0x026009d0(&UNK_0118f430 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701343315} */);
		}
		(*pcRam0000000005e1c708)(fVar1,x);
		return;
	}

	public static CorpseView OfHeadCollider(Collider c)
	{
		bool bVar1;
		System_Collections_Generic_List_object__o *this;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Combat_CorpseView_o *__this_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_68;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;

		SStack_50._list = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(c,null);
		__this_00 = 0x0;
		if (!bVar1) {
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this =  Wardraft_Combat_CorpseView.all;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_68,this,  Method_System_Collections_Generic_List<CorpseView>_GetEnumerator__);
			SStack_50._index = SStack_68._index;
			SStack_50._version = SStack_68._version;
			SStack_50._list = SStack_68._list;
			SStack_50._current = SStack_68._current;
			do {
				do {
					do {
						bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<CorpseView>_MoveNext__);
						__this_00 = SStack_50._current;
						if (!bVar1) {
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<CorpseView>_Dispose__);
							return 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
					} while (!bVar1);
				} while (*(bool *)((long)__this_00 + 0x7c) == false);
				x = Wardraft_Combat_CorpseView.get_HeadCollider(__this_00,method_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,c);
			} while (!bVar1);
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<CorpseView>_Dispose__);
		}
		return __this_00;
	}

	public static IReadOnlyList<CorpseView> get_All()
	{
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_Combat_CorpseView.all;
	}

	public bool get_IsBuilt()
	{
		return this.parts != 0x0;
	}

	public void Prebuild(SkinnedMeshRenderer source, PlayerModelRig rig)
	{
		UnityEngine_SkinnedMeshRenderer_o **ppUVar1;
		int parent;
		byte bVar2;
		byte bVar3;
		System_ValueTuple_object__object__o item;
		bool bVar4;
		Wardraft_Combat_CorpseView_c *method_00;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_Object_o *pUVar7;
		System_Object_array *pSVar8;
		System_String_o *pSVar9;
		System_String_o *b;
		System_ValueTuple_int__int__o *pSVar10;
		long *plVar11;
		long lVar12;
		System_Collections_Generic_List_CorpseView_Part__o *__this_00;
		Wardraft_Combat_CorpseView_o *__this_01;
		Wardraft_Combat_CorpseView_o *__this_02;
		UnityEngine_Transform_o *__this_03;
		Wardraft_Combat_CorpseView_o *__this_04;
		Wardraft_Combat_CorpseView_o *__this_05;
		Wardraft_Combat_CorpseView_o *__this_06;
		Wardraft_Combat_CorpseView_Part_array *pWVar13;
		System_Collections_Generic_List_object__o *pSVar14;
		undefined8 uVar15;
		MethodInfo *pMVar16;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		ulong uVar17;
		UnityEngine_Object_c *pUVar18;
		System_ValueTuple_Transform__Transform__array *pSVar19;
		UnityEngine_Vector3_StaticFields *pUVar20;
		System_ValueTuple_int__int__array *pSVar21;
		ulong uVar22;
		int iVar23;
		ulong uVar24;
		uint uVar25;
		Wardraft_Combat_CorpseView_Part_array **ppWVar26;
		UnityEngine_Transform_o **ppUVar27;
		long lVar28;
		UnityEngine_Transform_o **ppUVar29;
		Wardraft_Player_ArmIK_o *pWVar30;
		System_Collections_Generic_Dictionary_Transform__Vector3__o *__this_07;
		MethodInfo_35EF248 *pMVar31;
		uint uVar32;
		UnityEngine_Transform_o *pUVar33;
		UnityEngine_Transform_o *pUVar34;
		System_Collections_Generic_List_ValueTuple_int__int___o *__this_08;
		UnityEngine_Transform_o *pUVar35;
		System_Collections_Generic_List_ValueTuple_Transform__Transform___o *__this_09;
		UnityEngine_Collider_o *pUVar36;
		UnityEngine_Object_o *pUVar37;
		UnityEngine_Collider_o *pUVar38;
		long lVar39;
		undefined8 *puVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o UVar50;
		UnityEngine_Vector3_o UVar51;
		UnityEngine_Vector3_o worldFrom;
		Wardraft_Combat_CorpseView_Part_o WStack_428;
		Wardraft_Combat_CorpseView_Part_o WStack_3b0;
		Wardraft_Combat_CorpseView_Part_o WStack_338;
		Wardraft_Combat_CorpseView_Part_o WStack_2c0;
		Wardraft_Combat_CorpseView_Part_o WStack_248;
		undefined1 auStack_1d0 [8];
		UnityEngine_Transform_o *pUStack_1c8;
		UnityEngine_Object_o *pUStack_1c0;
		undefined1 auStack_1b0 [8];
		UnityEngine_Transform_o *pUStack_1a8;
		UnityEngine_Object_o *pUStack_1a0;
		UnityEngine_Transform_o *pUStack_198;
		undefined1 auStack_190 [120];
		undefined1 auStack_118 [120];

		if (this.parts != null) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(source,null);
		if (bVar4) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(rig,null);
		if (bVar4) {
			return;
		}
		pUStack_1a8 = 0x0;
		auStack_1b0._0_4_ = 0;
		auStack_1b0._4_4_ = 0;
		pUStack_198 = 0x0;
		pUStack_1a0 = 0x0;
		pUStack_1c8 = 0x0;
		auStack_1d0._0_4_ = 0;
		auStack_1d0._4_4_ = 0;
		pUStack_1c0 = 0x0;
		method_00 = Wardraft_Combat_CorpseView_TypeInfo;
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Combat_CorpseView.ConfigureLayers(method_00);
		if ((source == null) || (pUVar5 = UnityEngine_Component.get_transform(source), pUVar5 == null)) goto LAB_02bd9c18;
		pUVar5 = UnityEngine_Transform.get_parent(pUVar5);
		ppUVar27 = &this.liveRoot;
		*ppUVar27 = pUVar5;
		func_0x026009b8(ppUVar27,pUVar5);
		if (*ppUVar27 == null) goto LAB_02bd9c18;
		pUVar6 = UnityEngine_Component.get_gameObject(*ppUVar27);
		pUVar5 = UnityEngine_Component.get_transform(this);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pUVar7 =  UnityEngine_Object.Instantiate<object>(pUVar6,pUVar5,false, Method_UnityEngine_Object_Instantiate<GameObject>__);
		if (pUVar7 == null) goto LAB_02bd9c18;
		UnityEngine_Object.set_name(pUVar7,"RagdollModel");
		pUVar5 = UnityEngine_GameObject.get_transform(pUVar7);
		ppUVar29 = &this.modelRoot;
		*ppUVar29 = pUVar5;
		func_0x026009b8(ppUVar29,pUVar5);
		pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Component>__);
		if (pSVar8 == null) goto LAB_02bd9c18;
		ppUVar1 = &this.meshRenderer;
		if (0 < (int)pSVar8.Length) {
			uVar24 = 0;
			uVar17 = pSVar8.Length & 0xffffffff;
			do {
				if (uVar17 <= uVar24) goto LAB_02bd9c14;
				pUVar37 = pSVar8[uVar24];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pUVar37,null);
				if (!bVar4) {
					if (pUVar37 != null) {
						pUVar18 = pUVar37.klass;
						bVar2 = (pUVar18._2).naturalAligment;
						bVar3 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
						if ((bVar3 <= bVar2) && ((pUVar18._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_Transform_TypeInfo)) goto LAB_02bd8674;
						bVar3 = (UnityEngine_SkinnedMeshRenderer_TypeInfo._2).naturalAligment;
						if ((bVar3 <= bVar2) && ((pUVar18._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_SkinnedMeshRenderer_TypeInfo)) {
							pSVar9 = UnityEngine_Object.get_name(pUVar37);
							b = UnityEngine_Object.get_name(source);
							bVar4 = System_String.op_Equality(pSVar9,b);
							if (bVar4) {
								*ppUVar1 = pUVar37;
								func_0x026009b8(ppUVar1,pUVar37);
								goto LAB_02bd8674;
							}
						}
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar37);
				}
		LAB_02bd8674:
				uVar32 = (uint)pSVar8.Length;
				uVar17 = (ulong)uVar32;
				uVar24 = uVar24 + 1;
			} while ((long)uVar24 < (long)(int)uVar32);
		}
		pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
		if (pSVar8 == null) goto LAB_02bd9c18;
		if (0 < (int)pSVar8.Length) {
			uVar24 = 0;
			uVar17 = pSVar8.Length & 0xffffffff;
			do {
				if (uVar17 <= uVar24) goto LAB_02bd9c14;
				pUVar37 = pSVar8[uVar24];
				pUVar5 = *ppUVar29;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar37,pUVar5);
				if (bVar4) {
					if (pUVar37 == null) goto LAB_02bd9c18;
					pSVar9 = UnityEngine_Object.get_name(pUVar37);
					bVar4 = System_String.op_Equality(pSVar9,"Wound");
					if (bVar4) {
						pUVar37 =  UnityEngine_Component.get_gameObject(pUVar37);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(pUVar37);
					}
				}
				uVar32 = (uint)pSVar8.Length;
				uVar17 = (ulong)uVar32;
				uVar24 = uVar24 + 1;
			} while ((long)uVar24 < (long)(int)uVar32);
		}
		pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
		if (pSVar8 == null) goto LAB_02bd9c18;
		uVar32 = (uint)pSVar8.Length;
		if (0 < (int)uVar32) {
			uVar25 = 0;
			do {
				if (uVar32 <= uVar25) goto LAB_02bd9c14;
				if ((pSVar8[(int)uVar25] == null) || (pUVar6 = UnityEngine_Component.get_gameObject(pSVar8[(int)uVar25]), pUVar6 == null)) goto LAB_02bd9c18;
				UnityEngine_GameObject.set_layer(pUVar6,0xe);
				uVar32 = (uint)pSVar8.Length;
				uVar25 = uVar25 + 1;
			} while ((int)uVar25 < (int)uVar32);
		}
		pUVar7 = *ppUVar1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar4) {
			if (*ppUVar1 == null) goto LAB_02bd9c18;
			UnityEngine_Renderer.set_enabled(*ppUVar1,true);
			if (*ppUVar1 == null) goto LAB_02bd9c18;
			UnityEngine_Renderer.set_forceRenderingOff(*ppUVar1,false);
			if (*ppUVar1 == null) goto LAB_02bd9c18;
			UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(*ppUVar1,false);
			if (*ppUVar1 == null) goto LAB_02bd9c18;
			UnityEngine_Renderer.set_shadowCastingMode(*ppUVar1,0);
			if (*ppUVar1 == null) goto LAB_02bd9c18;
			UnityEngine_Renderer.set_receiveShadows(*ppUVar1,false);
			if ((*ppUVar1 == null) || (pUVar6 = UnityEngine_Component.get_gameObject(*ppUVar1), pUVar6 == null)) goto LAB_02bd9c18;
			UnityEngine_GameObject.SetActive(pUVar6,true);
		}
		if ((*ppUVar27 == null) || (pUVar5 =  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__, pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar27,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__), pSVar8 == null)) goto LAB_02bd9c18;
		uVar32 = (uint)pSVar8.Length;
		if (0 < (int)uVar32) {
			uVar25 = 0;
			do {
				if (uVar32 <= uVar25) goto LAB_02bd9c14;
				pUVar33 = pSVar8[(int)uVar25];
				if (pUVar33 == null) goto LAB_02bd9c18;
				pSVar9 = UnityEngine_Object.get_name(pUVar33);
				pUVar5 = 0x0;
				bVar4 = System_String.op_Equality(pSVar9,"Wound");
				if (!bVar4) {
					pUVar34 = *ppUVar27;
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Combat_CorpseView.PathOf(pUVar33,pUVar34,pUVar5);
					if (pSVar9 == null) goto LAB_02bd9c18;
					pUVar34 = *ppUVar29;
					if (pSVar9._stringLength != 0) {
						if (pUVar34 == null) goto LAB_02bd9c18;
						pUVar34 = UnityEngine_Transform.Find(pUVar34,pSVar9);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar5 = 0x0;
					bVar4 = UnityEngine_Object.op_Equality(pUVar34,null);
					if (!bVar4) {
						if (this.copyByPath == null) goto LAB_02bd9c18;
						System_Collections_Generic_Dictionary<object,_object>.set_Item(this.copyByPath, pSVar9,pUVar34,  Method_System_Collections_Generic_Dictionary<string,_Transform>_set_Item__);
						pUVar35 = *ppUVar27;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar5 = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar33,pUVar35);
						if (bVar4) {
							__this_09 = this.bonePairs;
							auStack_118._8_8_ = 0x0;
							auStack_118._0_4_ = 0;
							auStack_118._4_4_ = 0;
							System_ValueTuple<object,_object>.ctor(auStack_118,pUVar33, pUVar34, Method_System_ValueTuple<Transform,_Transform>__ctor__);
							pMVar16 = Method_System_Collections_Generic_List<ValueTuple<Transform,_Transform>>_Add__;
							if (__this_09 == null) goto LAB_02bd9c18;
							item.Item2 = auStack_118._8_8_;
							item.Item1 = auStack_118._0_8_;
							pSVar19 = __this_09._items;
							__this_09._version = __this_09._version + 1;
							if (pSVar19 == null) goto LAB_02bd9c18;
							uVar32 = __this_09._size;
							pUVar5 = auStack_118._8_8_;
							if (uVar32 < (uint)pSVar19.Length) {
								__this_09._size = uVar32 + 1;
								pSVar10 = (pSVar19.m_Items + (int)uVar32);
								pSVar10.Item1 = auStack_118._0_4_;
								pSVar10.Item2 = auStack_118._4_4_;
								pSVar19[(int)uVar32].Item2 = auStack_118._8_8_;
								func_0x026009b8(pSVar10,0);
							}
							else {
								System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_09,item, *(MethodInfo_3459F68 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
				}
				uVar32 = (uint)pSVar8.Length;
				uVar25 = uVar25 + 1;
			} while ((int)uVar25 < (int)uVar32);
		}
		plVar11 = (long *)func_0x02600adc(Wardraft_Player_ArmIK___TypeInfo,2);
		if ((rig == null) || (plVar11 == (long *)0x0)) goto LAB_02bd9c18;
		pWVar30 = rig.leftArm;
		if ((pWVar30 != null) && (lVar12 = func_0x02600b70(pWVar30,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) goto LAB_02bd9c34;
		if ((int)plVar11[3] == 0) goto LAB_02bd9c14;
		plVar11[4] = (long)pWVar30;
		func_0x026009b8(plVar11 + 4,pWVar30);
		pWVar30 = rig.rightArm;
		if ((pWVar30 != null) && (lVar12 = func_0x02600b70(pWVar30,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) goto LAB_02bd9c34;
		if (*(uint *)(plVar11 + 3) < 2) goto LAB_02bd9c14;
		plVar11[5] = (long)pWVar30;
		func_0x026009b8(plVar11 + 5,pWVar30);
		if (0 < (int)plVar11[3]) {
			uVar24 = 0;
			uVar17 = plVar11[3] & 0xffffffff;
			do {
				if (uVar17 <= uVar24) goto LAB_02bd9c14;
				lVar12 = plVar11[uVar24 + 4];
				if ((lVar12 != 0) && (*(char *)(lVar12 + 0xf4) != '\0')) {
					pUVar33 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,*(UnityEngine_Transform_o **)(lVar12 + 0x20), pUVar5);
					pUVar34 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,*(UnityEngine_Transform_o **)(lVar12 + 0x28), pUVar5);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar33,null);
					if (bVar4) {
						if (pUVar33 == null) goto LAB_02bd9c18;
						UnityEngine_Transform.set_localPosition(pUVar33,*(lVar12 + 0x84));
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar5 = 0x0;
					bVar4 = UnityEngine_Object.op_Inequality(pUVar34,null);
					if (bVar4) {
						if (pUVar34 == null) goto LAB_02bd9c18;
						UnityEngine_Transform.set_localPosition(pUVar34,*(lVar12 + 0x90));
					}
				}
				uVar17 = (ulong)*(uint *)(plVar11 + 3);
				uVar24 = uVar24 + 1;
			} while ((long)uVar24 < (long)(int)*(uint *)(plVar11 + 3));
		}
		if (this.bonePairs == null) goto LAB_02bd9c18;
		System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(auStack_118, this.bonePairs,  Method_System_Collections_Generic_List<ValueTuple<Transform,_Transform>>_GetEnumerator__);
		pUStack_1a8 = auStack_118._8_8_;
		auStack_1b0 = (undefined1  [8])auStack_118._0_8_;
		pUStack_198 = auStack_118._24_8_;
		pUStack_1a0 = auStack_118._16_8_;
		while (bVar4 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(auStack_1b0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Transform,_Transform>>_MoveNext__), pUVar33 = pUStack_198, bVar4) {
			__this_07 = this.buildLocalPos;
			UVar48 = UnityEngine_Transform.get_localPosition(pUStack_198);
			pUVar5 =  Method_System_Collections_Generic_Dictionary<Transform,_Vector3>_set_Item__;
			System_Collections_Generic_Dictionary<object,_Vector3>.set_Item(__this_07, pUVar33,UVar48,  Method_System_Collections_Generic_Dictionary<Transform,_Vector3>_set_Item__);
		}
		System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(auStack_1b0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Transform,_Transform>>_Dispose__);
		pUVar33 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,rig.torsoBone,pUVar5);
		pUVar34 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,rig.neckBone,pUVar5);
		pUVar5 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,rig.headBone,pUVar5);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar34,null);
		fVar43 = 0.25;
		if (bVar4) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar33,null);
			if (bVar4) {
				if (pUVar34 == null) goto LAB_02bd9c18;
				UVar48 = UnityEngine_Transform.get_position(pUVar34);
				if (pUVar33 == null) goto LAB_02bd9c18;
				UVar49 = UnityEngine_Transform.get_position(pUVar33);
				fVar46 = UVar48.x - UVar49.x;
				fVar44 = UVar48.y - UVar49.y;
				fVar43 = UVar48.z - UVar49.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar43 = SQRT(fVar43 * fVar43 + fVar46 * fVar46 + fVar44 * fVar44);
				if (fVar43 <= 0.05) {
					fVar43 = 0.05;
				}
			}
		}
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<CorpseView_Part>_TypeInfo);
		System_Collections_Generic_List<CorpseView_Part>.ctor(__this_00, Method_System_Collections_Generic_List<CorpseView_Part>__ctor__);
		if (pUVar34 == null) goto LAB_02bd9c18;
		UVar48 = UnityEngine_Transform.get_position(pUVar34);
		if (pUVar33 == null) goto LAB_02bd9c18;
		UVar49 = UnityEngine_Transform.get_position(pUVar33);
		UVar50 = UnityEngine_Transform.get_position(pUVar33);
		fVar44 = fVar43 * 0.415 + -0.006;
		UVar51 = UnityEngine_Transform.get_position(pUVar34);
		method_01 = 0x0;
		worldFrom.y = UVar50.y + fVar44 * ((UVar48.y - UVar49.y) / fVar43);
		worldFrom.x = UVar50.x + fVar44 * ((UVar48.x - UVar49.x) / fVar43);
		worldFrom.z = UVar50.z + fVar44 * ((UVar48.z - UVar49.z) / fVar43);
		Wardraft_Combat_CorpseView.MakePart(&WStack_248,__this_01,pUVar33,-1,14.0,worldFrom,UVar51,fVar43 * 0.415,0, 0x0,in_x5);
		pMVar16 = Method_System_Collections_Generic_List<CorpseView_Part>_Add__;
		if (__this_00 == null) goto LAB_02bd9c18;
		func_0x05699ae0(auStack_190,&WStack_248,0x78);
		lVar12 = *(long *)(__this_00 + 0x10);
		*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
		if (lVar12 == 0) goto LAB_02bd9c18;
		uVar32 = *(uint *)(__this_00 + 0x18);
		if (uVar32 < *(uint *)(lVar12 + 0x18)) {
			lVar12 = lVar12 + (long)(int)uVar32 * 0x78 + 0x20;
			*(uint *)(__this_00 + 0x18) = uVar32 + 1;
			func_0x05699ae0(lVar12,auStack_190,0x78);
			func_0x026009b8(lVar12,0);
		}
		else {
			pMVar31 = *(MethodInfo_35EF248 **)(*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
			func_0x05699ae0(auStack_118,auStack_190,0x78);
			System_Collections_Generic_List<CorpseView_Part>.AddWithResize(__this_00,auStack_118,pMVar31);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar4) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar5,pUVar34);
			if (!bVar4) goto LAB_02bd8ff0;
			if (pUVar5 == null) goto LAB_02bd9c18;
			UVar48 = UnityEngine_Transform.get_position(pUVar5);
			fVar44 = UVar48.x;
			pUVar5 = pUVar34;
		}
		else {
		LAB_02bd8ff0:
			UVar48 = UnityEngine_Transform.get_position(pUVar34);
			fVar44 = UVar48.x;
			pUVar5 = pUVar33;
		}
		UVar48 = UnityEngine_Transform.get_position(pUVar5);
		fVar44 = fVar44 - UVar48.x;
		fVar46 = 0.0 - UVar48.y;
		fVar45 = 0.0 - UVar48.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar41 = SQRT(fVar45 * fVar45 + fVar44 * fVar44 + fVar46 * fVar46);
		if (fVar41 <= 1e-05) {
			pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar44 = (pUVar20.zeroVector).x;
			fVar46 = (pUVar20.zeroVector).y;
			fVar45 = (pUVar20.zeroVector).z;
		}
		else {
			fVar44 = fVar44 / fVar41;
			fVar46 = fVar46 / fVar41;
			fVar45 = fVar45 / fVar41;
		}
		if (fVar44 * fVar44 + fVar46 * fVar46 + fVar45 * fVar45 < 0.5) {
			pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar44 = (pUVar20.upVector).x;
			fVar46 = (pUVar20.upVector).y;
			fVar45 = (pUVar20.upVector).z;
		}
		UVar48 = UnityEngine_Transform.get_position(pUVar34);
		fVar41 = fVar43 * 0.65;
		UVar49.z = fVar41 * fVar45 + UVar48.z;
		UVar49.y = fVar41 * fVar46 + UVar48.y;
		UVar49.x = fVar41 * fVar44 + UVar48.x;
		Wardraft_Combat_CorpseView.MakeSphere(&WStack_2c0,__this_02,pUVar34,0,4.5,UVar49,fVar43 * 0.43,method_01);
		pMVar16 = Method_System_Collections_Generic_List<CorpseView_Part>_Add__;
		func_0x05699ae0(auStack_190,&WStack_2c0,0x78);
		lVar12 = *(long *)(__this_00 + 0x10);
		*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
		if (lVar12 != 0) {
			uVar32 = *(uint *)(__this_00 + 0x18);
			if (uVar32 < *(uint *)(lVar12 + 0x18)) {
				lVar12 = lVar12 + (long)(int)uVar32 * 0x78 + 0x20;
				pMVar16 = 0x78;
				*(uint *)(__this_00 + 0x18) = uVar32 + 1;
				func_0x05699ae0(lVar12,auStack_190);
				func_0x026009b8(lVar12,0);
			}
			else {
				pMVar16 = *(MethodInfo **)(*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
				func_0x05699ae0(auStack_118,auStack_190,0x78);
				System_Collections_Generic_List<CorpseView_Part>.AddWithResize(__this_00,auStack_118, pMVar16);
			}
			plVar11 = (long *)func_0x02600adc(Wardraft_Player_ArmIK___TypeInfo,2);
			if (plVar11 != (long *)0x0) {
				pWVar30 = rig.leftArm;
				if ((pWVar30 != null) && (lVar12 = func_0x02600b70(pWVar30,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) {
		LAB_02bd9c34:
					uVar15 = func_0x02600cac();
					FUN_02600b5c(uVar15,0);
				}
				if ((int)plVar11[3] != 0) {
					plVar11[4] = (long)pWVar30;
					func_0x026009b8(plVar11 + 4,pWVar30);
					pWVar30 = rig.rightArm;
					if ((pWVar30 != null) && (lVar12 = func_0x02600b70(pWVar30,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) goto LAB_02bd9c34;
					if (1 < *(uint *)(plVar11 + 3)) {
						plVar11[5] = (long)pWVar30;
						func_0x026009b8(plVar11 + 5,pWVar30);
						lVar12 = plVar11[3];
						if (0 < (int)lVar12) {
							lVar28 = 0;
							fVar46 = fVar43 * 0.118;
							fVar44 = fVar43 * 0.49 - fVar46;
							do {
								if ((uint)lVar12 <= (uint)lVar28) goto LAB_02bd9c14;
								pWVar30 = plVar11[lVar28 + 4];
								if (pWVar30 == null) goto LAB_02bd9c18;
								pUVar5 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,pWVar30.upperArm,pMVar16);
								pUVar35 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,pWVar30.foreArm,pMVar16);
								__this_03 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,pWVar30.hand,pMVar16);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								pMVar16 = 0x0;
								bVar4 = UnityEngine_Object.op_Equality(pUVar5,null);
								if (!bVar4) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar16 = 0x0;
									bVar4 = UnityEngine_Object.op_Equality(pUVar35,null);
									if (!bVar4) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pMVar16 = 0x0;
										bVar4 = UnityEngine_Object.op_Equality(__this_03,null);
										if (!bVar4) {
											if (pUVar5 == null) goto LAB_02bd9c18;
											iVar23 = *(int *)(__this_00 + 0x18);
											UVar48 = UnityEngine_Transform.get_position(pUVar5);
											if (pUVar35 == null) goto LAB_02bd9c18;
											UVar49 = UnityEngine_Transform.get_position(pUVar35);
											Wardraft_Combat_CorpseView.MakePart(&WStack_338,__this_04,pUVar5,0,2.8,UVar48,UVar49,fVar43 * 0.17,2, pWVar30,in_x5);
											pMVar16 = Method_System_Collections_Generic_List<CorpseView_Part>_Add__;
											func_0x05699ae0(auStack_190,&WStack_338,0x78);
											lVar12 = *(long *)(__this_00 + 0x10);
											*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
											if (lVar12 == 0) goto LAB_02bd9c18;
											uVar32 = *(uint *)(__this_00 + 0x18);
											if (uVar32 < *(uint *)(lVar12 + 0x18)) {
												lVar12 = lVar12 + (long)(int)uVar32 * 0x78 + 0x20;
												*(uint *)(__this_00 + 0x18) = uVar32 + 1;
												func_0x05699ae0(lVar12,auStack_190,0x78);
												func_0x026009b8(lVar12,0);
											}
											else {
												pMVar31 = *(MethodInfo_35EF248 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
												func_0x05699ae0(auStack_118,auStack_190,0x78);
												System_Collections_Generic_List<CorpseView_Part>.AddWithResize(__this_00,auStack_118,pMVar31);
											}
											parent = *(int *)(__this_00 + 0x18);
											UVar48 = UnityEngine_Transform.get_position(pUVar35);
											if (__this_03 == null) goto LAB_02bd9c18;
											UVar49 = UnityEngine_Transform.get_position(__this_03);
											Wardraft_Combat_CorpseView.MakePart(&WStack_3b0,__this_05,pUVar35,iVar23,1.7,UVar48,UVar49,fVar43 * 0.15, 3,pWVar30,in_x5);
											pMVar16 = Method_System_Collections_Generic_List<CorpseView_Part>_Add__;
											func_0x05699ae0(auStack_190,&WStack_3b0,0x78);
											lVar12 = *(long *)(__this_00 + 0x10);
											*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
											if (lVar12 == 0) goto LAB_02bd9c18;
											uVar32 = *(uint *)(__this_00 + 0x18);
											if (uVar32 < *(uint *)(lVar12 + 0x18)) {
												lVar12 = lVar12 + (long)(int)uVar32 * 0x78 + 0x20;
												*(uint *)(__this_00 + 0x18) = uVar32 + 1;
												func_0x05699ae0(lVar12,auStack_190,0x78);
												func_0x026009b8(lVar12,0);
											}
											else {
												pMVar31 = *(MethodInfo_35EF248 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
												func_0x05699ae0(auStack_118,auStack_190,0x78);
												System_Collections_Generic_List<CorpseView_Part>.AddWithResize(__this_00,auStack_118,pMVar31);
											}
											pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
											UVar48 = UnityEngine_Transform.TransformDirection(__this_03,(pUVar20.upVector).x,(pUVar20.upVector).y, (pUVar20.upVector).z);
											fVar47 = UVar48.z;
											fVar41 = UVar48.y;
											fVar45 = UVar48.x;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar42 = SQRT(fVar47 * fVar47 + fVar45 * fVar45 + fVar41 * fVar41);
											if (fVar42 <= 1e-05) {
												pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar45 = (pUVar20.zeroVector).x;
												fVar41 = (pUVar20.zeroVector).y;
												fVar47 = (pUVar20.zeroVector).z;
											}
											else {
												fVar45 = fVar45 / fVar42;
												fVar41 = fVar41 / fVar42;
												fVar47 = fVar47 / fVar42;
											}
											UVar48 = UnityEngine_Transform.get_position(__this_03);
											UVar49 = UnityEngine_Transform.get_position(__this_03);
											UVar50.x = fVar44 * fVar45 + UVar49.x;
											UVar50.y = fVar44 * fVar41 + UVar49.y;
											UVar50.z = fVar44 * fVar47 + UVar49.z;
											method_01 = 0x4;
											UVar51.y = fVar46 * fVar41 + UVar48.y;
											UVar51.x = fVar46 * fVar45 + UVar48.x;
											UVar51.z = fVar46 * fVar47 + UVar48.z;
											Wardraft_Combat_CorpseView.MakePart(&WStack_428,__this_06,__this_03,parent,0.7,UVar51,UVar50,fVar46,4, pWVar30,in_x5);
											pMVar16 = Method_System_Collections_Generic_List<CorpseView_Part>_Add__;
											func_0x05699ae0(auStack_190,&WStack_428,0x78);
											lVar12 = *(long *)(__this_00 + 0x10);
											*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
											if (lVar12 == 0) goto LAB_02bd9c18;
											uVar32 = *(uint *)(__this_00 + 0x18);
											if (uVar32 < *(uint *)(lVar12 + 0x18)) {
												lVar12 = lVar12 + (long)(int)uVar32 * 0x78 + 0x20;
												pMVar16 = 0x78;
												*(uint *)(__this_00 + 0x18) = uVar32 + 1;
												func_0x05699ae0(lVar12,auStack_190);
												func_0x026009b8(lVar12,0);
											}
											else {
												pMVar16 = *(MethodInfo **)(*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
												func_0x05699ae0(auStack_118,auStack_190,0x78);
												System_Collections_Generic_List<CorpseView_Part>.AddWithResize(__this_00,auStack_118, pMVar16);
											}
										}
									}
								}
								lVar12 = plVar11[3];
								lVar28 = lVar28 + 1;
							} while ((int)lVar28 < (int)lVar12);
						}
						pWVar13 = System_Collections_Generic_List<CorpseView_Part>.ToArray(__this_00,  Method_System_Collections_Generic_List<CorpseView_Part>_ToArray__);
						ppWVar26 = &this.parts;
						*ppWVar26 = pWVar13;
						func_0x026009b8(ppWVar26,pWVar13);
						pWVar13 = *ppWVar26;
						this.torsoLength = fVar43;
						if (pWVar13 != null) {
							if (0 < (int)pWVar13.Length) {
								lVar12 = 0;
								uVar24 = 0;
								uVar17 = pWVar13.Length & 0xffffffff;
								iVar23 = 1;
								do {
									lVar28 = (long)iVar23;
									lVar39 = lVar12;
									if (lVar28 < (int)uVar17) {
										do {
											uVar32 = (uint)lVar28;
											if ((uint)uVar17 <= uVar32) goto LAB_02bd9c14;
											if (uVar24 == *(uint *)((long)&pWVar13[1].parent + lVar39)) {
												bVar4 = true;
											}
											else {
												if (uVar17 <= uVar24) goto LAB_02bd9c14;
												bVar4 = uVar32 == pWVar13[uVar24].parent;
											}
											if (uVar17 <= uVar24) goto LAB_02bd9c14;
											pUVar36 = pWVar13[uVar24].collider;
											pUVar38 = *(UnityEngine_Collider_o **) ((long)&pWVar13[1].collider + lVar39);
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											method_01 = 0x0;
											UnityEngine_Physics.IgnoreCollision(pUVar36,pUVar38,bVar4);
											if (!bVar4) {
												__this_08 = this.freePairs;
												auStack_118._0_4_ = 0;
												auStack_118._4_4_ = 0;
												method_01 = Method_System_ValueTuple<int,_int>__ctor__;
												System_ValueTuple<int,_int>.ctor(auStack_118,(int)uVar24,uVar32, Method_System_ValueTuple<int,_int>__ctor__);
												pMVar16 = Method_System_Collections_Generic_List<ValueTuple<int,_int>>_Add__;
												if (__this_08 == null) goto LAB_02bd9c18;
												pSVar21 = __this_08._items;
												__this_08._version = __this_08._version + 1;
												if (pSVar21 == null) goto LAB_02bd9c18;
												uVar32 = __this_08._size;
												if (uVar32 < (uint)pSVar21.Length) {
													__this_08._size = uVar32 + 1;
													pSVar21[(int)uVar32].Item1 = auStack_118._0_4_;
													pSVar21[(int)uVar32].Item2 = auStack_118._4_4_;
												}
												else {
													System_Collections_Generic_List<ValueTuple<int,_int>>.AddWithResize(__this_08,(System_ValueTuple_int__int__o)auStack_118._0_8_, *(MethodInfo_3444E90 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
												}
											}
											pWVar13 = *ppWVar26;
											if (pWVar13 == null) goto LAB_02bd9c18;
											uVar32 = (uint)pWVar13.Length;
											uVar17 = (ulong)uVar32;
											lVar28 = lVar28 + 1;
											lVar39 = lVar39 + 0x78;
										} while (lVar28 < (int)uVar32);
									}
									uVar32 = (uint)pWVar13.Length;
									uVar17 = (ulong)uVar32;
									uVar24 = uVar24 + 1;
									iVar23 = iVar23 + 1;
									lVar12 = lVar12 + 0x78;
								} while ((long)uVar24 < (long)(int)uVar32);
							}
							if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar14 =  Wardraft_Combat_CorpseView.all;
							if (pSVar14 != null) {
								System_Collections_Generic_List<object>.GetEnumerator(auStack_118,pSVar14,  Method_System_Collections_Generic_List<CorpseView>_GetEnumerator__);
								pUStack_1c8 = auStack_118._8_8_;
								auStack_1d0 = (undefined1  [8])auStack_118._0_8_;
								pUStack_1c0 = auStack_118._16_8_;
								while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext( auStack_1d0,  Method_System_Collections_Generic_List_Enumerator<CorpseView>_MoveNext__), pUVar7 = pUStack_1c0, bVar4) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
									if (bVar4) {
										if (pUVar7[3].m_CachedPtr != 0) {
											pWVar13 = *ppWVar26;
											if (0 < (int)pWVar13.Length) {
												uVar24 = 0;
												uVar17 = pWVar13.Length & 0xffffffff;
												do {
													lVar12 = pUVar7[3].m_CachedPtr;
													if (0 < (int)*(ulong *)(lVar12 + 0x18)) {
														pUVar36 = pWVar13[uVar24].collider;
														uVar17 = 0;
														uVar22 = *(ulong *)(lVar12 + 0x18) & 0xffffffff;
														puVar40 = (undefined8 *)(lVar12 + 0x30);
														do {
															pUVar38 = *puVar40;
															if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															method_01 = 0x0;
															UnityEngine_Physics.IgnoreCollision(pUVar36,pUVar38,true);
															uVar22 = (ulong)*(uint *)(lVar12 + 0x18);
															uVar17 = uVar17 + 1;
															puVar40 = puVar40 + 0xf;
														} while ((long)uVar17 < (long)(int)*(uint *)(lVar12 + 0x18));
													}
													uVar32 = (uint)pWVar13.Length;
													uVar17 = (ulong)uVar32;
													uVar24 = uVar24 + 1;
												} while ((long)uVar24 < (long)(int)uVar32);
											}
										}
									}
								}
								System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_1d0,  Method_System_Collections_Generic_List_Enumerator<CorpseView>_Dispose__);
								if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar16 = Method_System_Collections_Generic_List<CorpseView>_Add__;
								pSVar14 =  Wardraft_Combat_CorpseView.all;
								if (pSVar14 != null) {
									pSVar8 = pSVar14._items;
									pSVar14._version = pSVar14._version + 1;
									if (pSVar8 != null) {
										uVar32 = pSVar14._size;
										if (uVar32 < (uint)pSVar8.Length) {
											pSVar14._size = uVar32 + 1;
											pSVar8[(int)uVar32] = this;
											func_0x026009b8(pSVar8.m_Items + (int)uVar32,this);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar14,this, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
										}
										Wardraft_Combat_CorpseView.SetupJointFrames(this,pUVar33,pUVar34,method_01);
										Wardraft_Combat_CorpseView.SetKinematic(this,true,pUVar34);
										return;
									}
								}
							}
						}
						goto LAB_02bd9c18;
					}
				}
		LAB_02bd9c14:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02bd9c18:
		ThrowNullReferenceException();
	}

	private void Build(SkinnedMeshRenderer source, PlayerModelRig rig)
	{
		UnityEngine_SkinnedMeshRenderer_o **ppUVar1;
		int parent;
		byte bVar2;
		byte bVar3;
		System_ValueTuple_object__object__o item;
		bool bVar4;
		Wardraft_Combat_CorpseView_c *method_00;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_Object_o *pUVar7;
		System_Object_array *pSVar8;
		System_String_o *pSVar9;
		System_String_o *b;
		System_ValueTuple_int__int__o *pSVar10;
		long *plVar11;
		long lVar12;
		System_Collections_Generic_List_CorpseView_Part__o *__this_00;
		Wardraft_Combat_CorpseView_o *__this_01;
		Wardraft_Combat_CorpseView_o *__this_02;
		UnityEngine_Transform_o *__this_03;
		Wardraft_Combat_CorpseView_o *__this_04;
		Wardraft_Combat_CorpseView_o *__this_05;
		Wardraft_Combat_CorpseView_o *__this_06;
		Wardraft_Combat_CorpseView_Part_array *pWVar13;
		System_Collections_Generic_List_object__o *pSVar14;
		undefined8 uVar15;
		MethodInfo *pMVar16;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		ulong uVar17;
		UnityEngine_Object_c *pUVar18;
		System_ValueTuple_Transform__Transform__array *pSVar19;
		UnityEngine_Vector3_StaticFields *pUVar20;
		System_ValueTuple_int__int__array *pSVar21;
		ulong uVar22;
		int iVar23;
		ulong uVar24;
		uint uVar25;
		Wardraft_Combat_CorpseView_Part_array **ppWVar26;
		UnityEngine_Transform_o **ppUVar27;
		long lVar28;
		UnityEngine_Transform_o **ppUVar29;
		Wardraft_Player_ArmIK_o *pWVar30;
		System_Collections_Generic_Dictionary_Transform__Vector3__o *__this_07;
		MethodInfo_35EF248 *pMVar31;
		uint uVar32;
		UnityEngine_Transform_o *pUVar33;
		UnityEngine_Transform_o *pUVar34;
		System_Collections_Generic_List_ValueTuple_int__int___o *__this_08;
		UnityEngine_Transform_o *pUVar35;
		System_Collections_Generic_List_ValueTuple_Transform__Transform___o *__this_09;
		UnityEngine_Collider_o *pUVar36;
		UnityEngine_Object_o *pUVar37;
		UnityEngine_Collider_o *pUVar38;
		long lVar39;
		undefined8 *puVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o UVar50;
		UnityEngine_Vector3_o UVar51;
		UnityEngine_Vector3_o worldFrom;
		Wardraft_Combat_CorpseView_Part_o WStack_428;
		Wardraft_Combat_CorpseView_Part_o WStack_3b0;
		Wardraft_Combat_CorpseView_Part_o WStack_338;
		Wardraft_Combat_CorpseView_Part_o WStack_2c0;
		Wardraft_Combat_CorpseView_Part_o WStack_248;
		undefined1 auStack_1d0 [8];
		UnityEngine_Transform_o *pUStack_1c8;
		UnityEngine_Object_o *pUStack_1c0;
		undefined1 auStack_1b0 [8];
		UnityEngine_Transform_o *pUStack_1a8;
		UnityEngine_Object_o *pUStack_1a0;
		UnityEngine_Transform_o *pUStack_198;
		undefined1 auStack_190 [120];
		undefined1 auStack_118 [120];

		pUStack_1a8 = 0x0;
		auStack_1b0._0_4_ = 0;
		auStack_1b0._4_4_ = 0;
		pUStack_198 = 0x0;
		pUStack_1a0 = 0x0;
		pUStack_1c8 = 0x0;
		auStack_1d0._0_4_ = 0;
		auStack_1d0._4_4_ = 0;
		pUStack_1c0 = 0x0;
		method_00 = Wardraft_Combat_CorpseView_TypeInfo;
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Combat_CorpseView.ConfigureLayers(method_00);
		if ((source == null) || (pUVar5 = UnityEngine_Component.get_transform(source), pUVar5 == null)) goto LAB_02bd9c18;
		pUVar5 = UnityEngine_Transform.get_parent(pUVar5);
		ppUVar27 = &this.liveRoot;
		*ppUVar27 = pUVar5;
		func_0x026009b8(ppUVar27,pUVar5);
		if (*ppUVar27 == null) goto LAB_02bd9c18;
		pUVar6 = UnityEngine_Component.get_gameObject(*ppUVar27);
		pUVar5 = UnityEngine_Component.get_transform(this);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pUVar7 =  UnityEngine_Object.Instantiate<object>(pUVar6,pUVar5,false, Method_UnityEngine_Object_Instantiate<GameObject>__);
		if (pUVar7 == null) goto LAB_02bd9c18;
		UnityEngine_Object.set_name(pUVar7,"RagdollModel");
		pUVar5 = UnityEngine_GameObject.get_transform(pUVar7);
		ppUVar29 = &this.modelRoot;
		*ppUVar29 = pUVar5;
		func_0x026009b8(ppUVar29,pUVar5);
		pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Component>__);
		if (pSVar8 == null) goto LAB_02bd9c18;
		ppUVar1 = &this.meshRenderer;
		if (0 < (int)pSVar8.Length) {
			uVar24 = 0;
			uVar17 = pSVar8.Length & 0xffffffff;
			do {
				if (uVar17 <= uVar24) goto LAB_02bd9c14;
				pUVar37 = pSVar8[uVar24];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pUVar37,null);
				if (!bVar4) {
					if (pUVar37 != null) {
						pUVar18 = pUVar37.klass;
						bVar2 = (pUVar18._2).naturalAligment;
						bVar3 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
						if ((bVar3 <= bVar2) && ((pUVar18._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_Transform_TypeInfo)) goto LAB_02bd8674;
						bVar3 = (UnityEngine_SkinnedMeshRenderer_TypeInfo._2).naturalAligment;
						if ((bVar3 <= bVar2) && ((pUVar18._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_SkinnedMeshRenderer_TypeInfo)) {
							pSVar9 = UnityEngine_Object.get_name(pUVar37);
							b = UnityEngine_Object.get_name(source);
							bVar4 = System_String.op_Equality(pSVar9,b);
							if (bVar4) {
								*ppUVar1 = pUVar37;
								func_0x026009b8(ppUVar1,pUVar37);
								goto LAB_02bd8674;
							}
						}
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar37);
				}
		LAB_02bd8674:
				uVar32 = (uint)pSVar8.Length;
				uVar17 = (ulong)uVar32;
				uVar24 = uVar24 + 1;
			} while ((long)uVar24 < (long)(int)uVar32);
		}
		pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
		if (pSVar8 == null) goto LAB_02bd9c18;
		if (0 < (int)pSVar8.Length) {
			uVar24 = 0;
			uVar17 = pSVar8.Length & 0xffffffff;
			do {
				if (uVar17 <= uVar24) goto LAB_02bd9c14;
				pUVar37 = pSVar8[uVar24];
				pUVar5 = *ppUVar29;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar37,pUVar5);
				if (bVar4) {
					if (pUVar37 == null) goto LAB_02bd9c18;
					pSVar9 = UnityEngine_Object.get_name(pUVar37);
					bVar4 = System_String.op_Equality(pSVar9,"Wound");
					if (bVar4) {
						pUVar37 =  UnityEngine_Component.get_gameObject(pUVar37);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(pUVar37);
					}
				}
				uVar32 = (uint)pSVar8.Length;
				uVar17 = (ulong)uVar32;
				uVar24 = uVar24 + 1;
			} while ((long)uVar24 < (long)(int)uVar32);
		}
		pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
		if (pSVar8 == null) goto LAB_02bd9c18;
		uVar32 = (uint)pSVar8.Length;
		if (0 < (int)uVar32) {
			uVar25 = 0;
			do {
				if (uVar32 <= uVar25) goto LAB_02bd9c14;
				if ((pSVar8[(int)uVar25] == null) || (pUVar6 = UnityEngine_Component.get_gameObject(pSVar8[(int)uVar25]), pUVar6 == null)) goto LAB_02bd9c18;
				UnityEngine_GameObject.set_layer(pUVar6,0xe);
				uVar32 = (uint)pSVar8.Length;
				uVar25 = uVar25 + 1;
			} while ((int)uVar25 < (int)uVar32);
		}
		pUVar7 = *ppUVar1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar4) {
			if (*ppUVar1 == null) goto LAB_02bd9c18;
			UnityEngine_Renderer.set_enabled(*ppUVar1,true);
			if (*ppUVar1 == null) goto LAB_02bd9c18;
			UnityEngine_Renderer.set_forceRenderingOff(*ppUVar1,false);
			if (*ppUVar1 == null) goto LAB_02bd9c18;
			UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(*ppUVar1,false);
			if (*ppUVar1 == null) goto LAB_02bd9c18;
			UnityEngine_Renderer.set_shadowCastingMode(*ppUVar1,0);
			if (*ppUVar1 == null) goto LAB_02bd9c18;
			UnityEngine_Renderer.set_receiveShadows(*ppUVar1,false);
			if ((*ppUVar1 == null) || (pUVar6 = UnityEngine_Component.get_gameObject(*ppUVar1), pUVar6 == null)) goto LAB_02bd9c18;
			UnityEngine_GameObject.SetActive(pUVar6,true);
		}
		if ((*ppUVar27 == null) || (pUVar5 =  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__, pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar27,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__), pSVar8 == null)) goto LAB_02bd9c18;
		uVar32 = (uint)pSVar8.Length;
		if (0 < (int)uVar32) {
			uVar25 = 0;
			do {
				if (uVar32 <= uVar25) goto LAB_02bd9c14;
				pUVar33 = pSVar8[(int)uVar25];
				if (pUVar33 == null) goto LAB_02bd9c18;
				pSVar9 = UnityEngine_Object.get_name(pUVar33);
				pUVar5 = 0x0;
				bVar4 = System_String.op_Equality(pSVar9,"Wound");
				if (!bVar4) {
					pUVar34 = *ppUVar27;
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Combat_CorpseView.PathOf(pUVar33,pUVar34,pUVar5);
					if (pSVar9 == null) goto LAB_02bd9c18;
					pUVar34 = *ppUVar29;
					if (pSVar9._stringLength != 0) {
						if (pUVar34 == null) goto LAB_02bd9c18;
						pUVar34 = UnityEngine_Transform.Find(pUVar34,pSVar9);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar5 = 0x0;
					bVar4 = UnityEngine_Object.op_Equality(pUVar34,null);
					if (!bVar4) {
						if (this.copyByPath == null) goto LAB_02bd9c18;
						System_Collections_Generic_Dictionary<object,_object>.set_Item(this.copyByPath, pSVar9,pUVar34,  Method_System_Collections_Generic_Dictionary<string,_Transform>_set_Item__);
						pUVar35 = *ppUVar27;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar5 = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(pUVar33,pUVar35);
						if (bVar4) {
							__this_09 = this.bonePairs;
							auStack_118._8_8_ = 0x0;
							auStack_118._0_4_ = 0;
							auStack_118._4_4_ = 0;
							System_ValueTuple<object,_object>.ctor(auStack_118,pUVar33, pUVar34, Method_System_ValueTuple<Transform,_Transform>__ctor__);
							pMVar16 = Method_System_Collections_Generic_List<ValueTuple<Transform,_Transform>>_Add__;
							if (__this_09 == null) goto LAB_02bd9c18;
							item.Item2 = auStack_118._8_8_;
							item.Item1 = auStack_118._0_8_;
							pSVar19 = __this_09._items;
							__this_09._version = __this_09._version + 1;
							if (pSVar19 == null) goto LAB_02bd9c18;
							uVar32 = __this_09._size;
							pUVar5 = auStack_118._8_8_;
							if (uVar32 < (uint)pSVar19.Length) {
								__this_09._size = uVar32 + 1;
								pSVar10 = (pSVar19.m_Items + (int)uVar32);
								pSVar10.Item1 = auStack_118._0_4_;
								pSVar10.Item2 = auStack_118._4_4_;
								pSVar19[(int)uVar32].Item2 = auStack_118._8_8_;
								func_0x026009b8(pSVar10,0);
							}
							else {
								System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_09,item, *(MethodInfo_3459F68 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
				}
				uVar32 = (uint)pSVar8.Length;
				uVar25 = uVar25 + 1;
			} while ((int)uVar25 < (int)uVar32);
		}
		plVar11 = (long *)func_0x02600adc(Wardraft_Player_ArmIK___TypeInfo,2);
		if ((rig == null) || (plVar11 == (long *)0x0)) goto LAB_02bd9c18;
		pWVar30 = rig.leftArm;
		if ((pWVar30 != null) && (lVar12 = func_0x02600b70(pWVar30,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) goto LAB_02bd9c34;
		if ((int)plVar11[3] == 0) goto LAB_02bd9c14;
		plVar11[4] = (long)pWVar30;
		func_0x026009b8(plVar11 + 4,pWVar30);
		pWVar30 = rig.rightArm;
		if ((pWVar30 != null) && (lVar12 = func_0x02600b70(pWVar30,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) goto LAB_02bd9c34;
		if (*(uint *)(plVar11 + 3) < 2) goto LAB_02bd9c14;
		plVar11[5] = (long)pWVar30;
		func_0x026009b8(plVar11 + 5,pWVar30);
		if (0 < (int)plVar11[3]) {
			uVar24 = 0;
			uVar17 = plVar11[3] & 0xffffffff;
			do {
				if (uVar17 <= uVar24) goto LAB_02bd9c14;
				lVar12 = plVar11[uVar24 + 4];
				if ((lVar12 != 0) && (*(char *)(lVar12 + 0xf4) != '\0')) {
					pUVar33 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,*(UnityEngine_Transform_o **)(lVar12 + 0x20), pUVar5);
					pUVar34 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,*(UnityEngine_Transform_o **)(lVar12 + 0x28), pUVar5);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar33,null);
					if (bVar4) {
						if (pUVar33 == null) goto LAB_02bd9c18;
						UnityEngine_Transform.set_localPosition(pUVar33,*(lVar12 + 0x84));
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar5 = 0x0;
					bVar4 = UnityEngine_Object.op_Inequality(pUVar34,null);
					if (bVar4) {
						if (pUVar34 == null) goto LAB_02bd9c18;
						UnityEngine_Transform.set_localPosition(pUVar34,*(lVar12 + 0x90));
					}
				}
				uVar17 = (ulong)*(uint *)(plVar11 + 3);
				uVar24 = uVar24 + 1;
			} while ((long)uVar24 < (long)(int)*(uint *)(plVar11 + 3));
		}
		if (this.bonePairs == null) goto LAB_02bd9c18;
		System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(auStack_118, this.bonePairs,  Method_System_Collections_Generic_List<ValueTuple<Transform,_Transform>>_GetEnumerator__);
		pUStack_1a8 = auStack_118._8_8_;
		auStack_1b0 = (undefined1  [8])auStack_118._0_8_;
		pUStack_198 = auStack_118._24_8_;
		pUStack_1a0 = auStack_118._16_8_;
		while (bVar4 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(auStack_1b0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Transform,_Transform>>_MoveNext__), pUVar33 = pUStack_198, bVar4) {
			__this_07 = this.buildLocalPos;
			UVar48 = UnityEngine_Transform.get_localPosition(pUStack_198);
			pUVar5 =  Method_System_Collections_Generic_Dictionary<Transform,_Vector3>_set_Item__;
			System_Collections_Generic_Dictionary<object,_Vector3>.set_Item(__this_07, pUVar33,UVar48,  Method_System_Collections_Generic_Dictionary<Transform,_Vector3>_set_Item__);
		}
		System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(auStack_1b0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Transform,_Transform>>_Dispose__);
		pUVar33 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,rig.torsoBone,pUVar5);
		pUVar34 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,rig.neckBone,pUVar5);
		pUVar5 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,rig.headBone,pUVar5);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar34,null);
		fVar43 = 0.25;
		if (bVar4) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar33,null);
			if (bVar4) {
				if (pUVar34 == null) goto LAB_02bd9c18;
				UVar48 = UnityEngine_Transform.get_position(pUVar34);
				if (pUVar33 == null) goto LAB_02bd9c18;
				UVar49 = UnityEngine_Transform.get_position(pUVar33);
				fVar46 = UVar48.x - UVar49.x;
				fVar44 = UVar48.y - UVar49.y;
				fVar43 = UVar48.z - UVar49.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar43 = SQRT(fVar43 * fVar43 + fVar46 * fVar46 + fVar44 * fVar44);
				if (fVar43 <= 0.05) {
					fVar43 = 0.05;
				}
			}
		}
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<CorpseView_Part>_TypeInfo);
		System_Collections_Generic_List<CorpseView_Part>.ctor(__this_00, Method_System_Collections_Generic_List<CorpseView_Part>__ctor__);
		if (pUVar34 == null) goto LAB_02bd9c18;
		UVar48 = UnityEngine_Transform.get_position(pUVar34);
		if (pUVar33 == null) goto LAB_02bd9c18;
		UVar49 = UnityEngine_Transform.get_position(pUVar33);
		UVar50 = UnityEngine_Transform.get_position(pUVar33);
		fVar44 = fVar43 * 0.415 + -0.006;
		UVar51 = UnityEngine_Transform.get_position(pUVar34);
		method_01 = 0x0;
		worldFrom.y = UVar50.y + fVar44 * ((UVar48.y - UVar49.y) / fVar43);
		worldFrom.x = UVar50.x + fVar44 * ((UVar48.x - UVar49.x) / fVar43);
		worldFrom.z = UVar50.z + fVar44 * ((UVar48.z - UVar49.z) / fVar43);
		Wardraft_Combat_CorpseView.MakePart(&WStack_248,__this_01,pUVar33,-1,14.0,worldFrom,UVar51,fVar43 * 0.415,0, 0x0,in_x5);
		pMVar16 = Method_System_Collections_Generic_List<CorpseView_Part>_Add__;
		if (__this_00 == null) goto LAB_02bd9c18;
		func_0x05699ae0(auStack_190,&WStack_248,0x78);
		lVar12 = *(long *)(__this_00 + 0x10);
		*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
		if (lVar12 == 0) goto LAB_02bd9c18;
		uVar32 = *(uint *)(__this_00 + 0x18);
		if (uVar32 < *(uint *)(lVar12 + 0x18)) {
			lVar12 = lVar12 + (long)(int)uVar32 * 0x78 + 0x20;
			*(uint *)(__this_00 + 0x18) = uVar32 + 1;
			func_0x05699ae0(lVar12,auStack_190,0x78);
			func_0x026009b8(lVar12,0);
		}
		else {
			pMVar31 = *(MethodInfo_35EF248 **)(*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
			func_0x05699ae0(auStack_118,auStack_190,0x78);
			System_Collections_Generic_List<CorpseView_Part>.AddWithResize(__this_00,auStack_118,pMVar31);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar4) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar5,pUVar34);
			if (!bVar4) goto LAB_02bd8ff0;
			if (pUVar5 == null) goto LAB_02bd9c18;
			UVar48 = UnityEngine_Transform.get_position(pUVar5);
			fVar44 = UVar48.x;
			pUVar5 = pUVar34;
		}
		else {
		LAB_02bd8ff0:
			UVar48 = UnityEngine_Transform.get_position(pUVar34);
			fVar44 = UVar48.x;
			pUVar5 = pUVar33;
		}
		UVar48 = UnityEngine_Transform.get_position(pUVar5);
		fVar44 = fVar44 - UVar48.x;
		fVar46 = 0.0 - UVar48.y;
		fVar45 = 0.0 - UVar48.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar41 = SQRT(fVar45 * fVar45 + fVar44 * fVar44 + fVar46 * fVar46);
		if (fVar41 <= 1e-05) {
			pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar44 = (pUVar20.zeroVector).x;
			fVar46 = (pUVar20.zeroVector).y;
			fVar45 = (pUVar20.zeroVector).z;
		}
		else {
			fVar44 = fVar44 / fVar41;
			fVar46 = fVar46 / fVar41;
			fVar45 = fVar45 / fVar41;
		}
		if (fVar44 * fVar44 + fVar46 * fVar46 + fVar45 * fVar45 < 0.5) {
			pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar44 = (pUVar20.upVector).x;
			fVar46 = (pUVar20.upVector).y;
			fVar45 = (pUVar20.upVector).z;
		}
		UVar48 = UnityEngine_Transform.get_position(pUVar34);
		fVar41 = fVar43 * 0.65;
		UVar49.z = fVar41 * fVar45 + UVar48.z;
		UVar49.y = fVar41 * fVar46 + UVar48.y;
		UVar49.x = fVar41 * fVar44 + UVar48.x;
		Wardraft_Combat_CorpseView.MakeSphere(&WStack_2c0,__this_02,pUVar34,0,4.5,UVar49,fVar43 * 0.43,method_01);
		pMVar16 = Method_System_Collections_Generic_List<CorpseView_Part>_Add__;
		func_0x05699ae0(auStack_190,&WStack_2c0,0x78);
		lVar12 = *(long *)(__this_00 + 0x10);
		*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
		if (lVar12 != 0) {
			uVar32 = *(uint *)(__this_00 + 0x18);
			if (uVar32 < *(uint *)(lVar12 + 0x18)) {
				lVar12 = lVar12 + (long)(int)uVar32 * 0x78 + 0x20;
				pMVar16 = 0x78;
				*(uint *)(__this_00 + 0x18) = uVar32 + 1;
				func_0x05699ae0(lVar12,auStack_190);
				func_0x026009b8(lVar12,0);
			}
			else {
				pMVar16 = *(MethodInfo **)(*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
				func_0x05699ae0(auStack_118,auStack_190,0x78);
				System_Collections_Generic_List<CorpseView_Part>.AddWithResize(__this_00,auStack_118, pMVar16);
			}
			plVar11 = (long *)func_0x02600adc(Wardraft_Player_ArmIK___TypeInfo,2);
			if (plVar11 != (long *)0x0) {
				pWVar30 = rig.leftArm;
				if ((pWVar30 != null) && (lVar12 = func_0x02600b70(pWVar30,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) {
		LAB_02bd9c34:
					uVar15 = func_0x02600cac();
					FUN_02600b5c(uVar15,0);
				}
				if ((int)plVar11[3] != 0) {
					plVar11[4] = (long)pWVar30;
					func_0x026009b8(plVar11 + 4,pWVar30);
					pWVar30 = rig.rightArm;
					if ((pWVar30 != null) && (lVar12 = func_0x02600b70(pWVar30,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) goto LAB_02bd9c34;
					if (1 < *(uint *)(plVar11 + 3)) {
						plVar11[5] = (long)pWVar30;
						func_0x026009b8(plVar11 + 5,pWVar30);
						lVar12 = plVar11[3];
						if (0 < (int)lVar12) {
							lVar28 = 0;
							fVar46 = fVar43 * 0.118;
							fVar44 = fVar43 * 0.49 - fVar46;
							do {
								if ((uint)lVar12 <= (uint)lVar28) goto LAB_02bd9c14;
								pWVar30 = plVar11[lVar28 + 4];
								if (pWVar30 == null) goto LAB_02bd9c18;
								pUVar5 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,pWVar30.upperArm,pMVar16);
								pUVar35 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,pWVar30.foreArm,pMVar16);
								__this_03 = Wardraft_Combat_CorpseView.<Build>g__C_72_0(this,pWVar30.hand,pMVar16);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								pMVar16 = 0x0;
								bVar4 = UnityEngine_Object.op_Equality(pUVar5,null);
								if (!bVar4) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar16 = 0x0;
									bVar4 = UnityEngine_Object.op_Equality(pUVar35,null);
									if (!bVar4) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pMVar16 = 0x0;
										bVar4 = UnityEngine_Object.op_Equality(__this_03,null);
										if (!bVar4) {
											if (pUVar5 == null) goto LAB_02bd9c18;
											iVar23 = *(int *)(__this_00 + 0x18);
											UVar48 = UnityEngine_Transform.get_position(pUVar5);
											if (pUVar35 == null) goto LAB_02bd9c18;
											UVar49 = UnityEngine_Transform.get_position(pUVar35);
											Wardraft_Combat_CorpseView.MakePart(&WStack_338,__this_04,pUVar5,0,2.8,UVar48,UVar49,fVar43 * 0.17,2, pWVar30,in_x5);
											pMVar16 = Method_System_Collections_Generic_List<CorpseView_Part>_Add__;
											func_0x05699ae0(auStack_190,&WStack_338,0x78);
											lVar12 = *(long *)(__this_00 + 0x10);
											*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
											if (lVar12 == 0) goto LAB_02bd9c18;
											uVar32 = *(uint *)(__this_00 + 0x18);
											if (uVar32 < *(uint *)(lVar12 + 0x18)) {
												lVar12 = lVar12 + (long)(int)uVar32 * 0x78 + 0x20;
												*(uint *)(__this_00 + 0x18) = uVar32 + 1;
												func_0x05699ae0(lVar12,auStack_190,0x78);
												func_0x026009b8(lVar12,0);
											}
											else {
												pMVar31 = *(MethodInfo_35EF248 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
												func_0x05699ae0(auStack_118,auStack_190,0x78);
												System_Collections_Generic_List<CorpseView_Part>.AddWithResize(__this_00,auStack_118,pMVar31);
											}
											parent = *(int *)(__this_00 + 0x18);
											UVar48 = UnityEngine_Transform.get_position(pUVar35);
											if (__this_03 == null) goto LAB_02bd9c18;
											UVar49 = UnityEngine_Transform.get_position(__this_03);
											Wardraft_Combat_CorpseView.MakePart(&WStack_3b0,__this_05,pUVar35,iVar23,1.7,UVar48,UVar49,fVar43 * 0.15, 3,pWVar30,in_x5);
											pMVar16 = Method_System_Collections_Generic_List<CorpseView_Part>_Add__;
											func_0x05699ae0(auStack_190,&WStack_3b0,0x78);
											lVar12 = *(long *)(__this_00 + 0x10);
											*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
											if (lVar12 == 0) goto LAB_02bd9c18;
											uVar32 = *(uint *)(__this_00 + 0x18);
											if (uVar32 < *(uint *)(lVar12 + 0x18)) {
												lVar12 = lVar12 + (long)(int)uVar32 * 0x78 + 0x20;
												*(uint *)(__this_00 + 0x18) = uVar32 + 1;
												func_0x05699ae0(lVar12,auStack_190,0x78);
												func_0x026009b8(lVar12,0);
											}
											else {
												pMVar31 = *(MethodInfo_35EF248 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
												func_0x05699ae0(auStack_118,auStack_190,0x78);
												System_Collections_Generic_List<CorpseView_Part>.AddWithResize(__this_00,auStack_118,pMVar31);
											}
											pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
											UVar48 = UnityEngine_Transform.TransformDirection(__this_03,(pUVar20.upVector).x,(pUVar20.upVector).y, (pUVar20.upVector).z);
											fVar47 = UVar48.z;
											fVar41 = UVar48.y;
											fVar45 = UVar48.x;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar42 = SQRT(fVar47 * fVar47 + fVar45 * fVar45 + fVar41 * fVar41);
											if (fVar42 <= 1e-05) {
												pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar45 = (pUVar20.zeroVector).x;
												fVar41 = (pUVar20.zeroVector).y;
												fVar47 = (pUVar20.zeroVector).z;
											}
											else {
												fVar45 = fVar45 / fVar42;
												fVar41 = fVar41 / fVar42;
												fVar47 = fVar47 / fVar42;
											}
											UVar48 = UnityEngine_Transform.get_position(__this_03);
											UVar49 = UnityEngine_Transform.get_position(__this_03);
											UVar50.x = fVar44 * fVar45 + UVar49.x;
											UVar50.y = fVar44 * fVar41 + UVar49.y;
											UVar50.z = fVar44 * fVar47 + UVar49.z;
											method_01 = 0x4;
											UVar51.y = fVar46 * fVar41 + UVar48.y;
											UVar51.x = fVar46 * fVar45 + UVar48.x;
											UVar51.z = fVar46 * fVar47 + UVar48.z;
											Wardraft_Combat_CorpseView.MakePart(&WStack_428,__this_06,__this_03,parent,0.7,UVar51,UVar50,fVar46,4, pWVar30,in_x5);
											pMVar16 = Method_System_Collections_Generic_List<CorpseView_Part>_Add__;
											func_0x05699ae0(auStack_190,&WStack_428,0x78);
											lVar12 = *(long *)(__this_00 + 0x10);
											*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
											if (lVar12 == 0) goto LAB_02bd9c18;
											uVar32 = *(uint *)(__this_00 + 0x18);
											if (uVar32 < *(uint *)(lVar12 + 0x18)) {
												lVar12 = lVar12 + (long)(int)uVar32 * 0x78 + 0x20;
												pMVar16 = 0x78;
												*(uint *)(__this_00 + 0x18) = uVar32 + 1;
												func_0x05699ae0(lVar12,auStack_190);
												func_0x026009b8(lVar12,0);
											}
											else {
												pMVar16 = *(MethodInfo **)(*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70);
												func_0x05699ae0(auStack_118,auStack_190,0x78);
												System_Collections_Generic_List<CorpseView_Part>.AddWithResize(__this_00,auStack_118, pMVar16);
											}
										}
									}
								}
								lVar12 = plVar11[3];
								lVar28 = lVar28 + 1;
							} while ((int)lVar28 < (int)lVar12);
						}
						pWVar13 = System_Collections_Generic_List<CorpseView_Part>.ToArray(__this_00,  Method_System_Collections_Generic_List<CorpseView_Part>_ToArray__);
						ppWVar26 = &this.parts;
						*ppWVar26 = pWVar13;
						func_0x026009b8(ppWVar26,pWVar13);
						pWVar13 = *ppWVar26;
						this.torsoLength = fVar43;
						if (pWVar13 != null) {
							if (0 < (int)pWVar13.Length) {
								lVar12 = 0;
								uVar24 = 0;
								uVar17 = pWVar13.Length & 0xffffffff;
								iVar23 = 1;
								do {
									lVar28 = (long)iVar23;
									lVar39 = lVar12;
									if (lVar28 < (int)uVar17) {
										do {
											uVar32 = (uint)lVar28;
											if ((uint)uVar17 <= uVar32) goto LAB_02bd9c14;
											if (uVar24 == *(uint *)((long)&pWVar13[1].parent + lVar39)) {
												bVar4 = true;
											}
											else {
												if (uVar17 <= uVar24) goto LAB_02bd9c14;
												bVar4 = uVar32 == pWVar13[uVar24].parent;
											}
											if (uVar17 <= uVar24) goto LAB_02bd9c14;
											pUVar36 = pWVar13[uVar24].collider;
											pUVar38 = *(UnityEngine_Collider_o **) ((long)&pWVar13[1].collider + lVar39);
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											method_01 = 0x0;
											UnityEngine_Physics.IgnoreCollision(pUVar36,pUVar38,bVar4);
											if (!bVar4) {
												__this_08 = this.freePairs;
												auStack_118._0_4_ = 0;
												auStack_118._4_4_ = 0;
												method_01 = Method_System_ValueTuple<int,_int>__ctor__;
												System_ValueTuple<int,_int>.ctor(auStack_118,(int)uVar24,uVar32, Method_System_ValueTuple<int,_int>__ctor__);
												pMVar16 = Method_System_Collections_Generic_List<ValueTuple<int,_int>>_Add__;
												if (__this_08 == null) goto LAB_02bd9c18;
												pSVar21 = __this_08._items;
												__this_08._version = __this_08._version + 1;
												if (pSVar21 == null) goto LAB_02bd9c18;
												uVar32 = __this_08._size;
												if (uVar32 < (uint)pSVar21.Length) {
													__this_08._size = uVar32 + 1;
													pSVar21[(int)uVar32].Item1 = auStack_118._0_4_;
													pSVar21[(int)uVar32].Item2 = auStack_118._4_4_;
												}
												else {
													System_Collections_Generic_List<ValueTuple<int,_int>>.AddWithResize(__this_08,(System_ValueTuple_int__int__o)auStack_118._0_8_, *(MethodInfo_3444E90 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
												}
											}
											pWVar13 = *ppWVar26;
											if (pWVar13 == null) goto LAB_02bd9c18;
											uVar32 = (uint)pWVar13.Length;
											uVar17 = (ulong)uVar32;
											lVar28 = lVar28 + 1;
											lVar39 = lVar39 + 0x78;
										} while (lVar28 < (int)uVar32);
									}
									uVar32 = (uint)pWVar13.Length;
									uVar17 = (ulong)uVar32;
									uVar24 = uVar24 + 1;
									iVar23 = iVar23 + 1;
									lVar12 = lVar12 + 0x78;
								} while ((long)uVar24 < (long)(int)uVar32);
							}
							if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar14 =  Wardraft_Combat_CorpseView.all;
							if (pSVar14 != null) {
								System_Collections_Generic_List<object>.GetEnumerator(auStack_118,pSVar14,  Method_System_Collections_Generic_List<CorpseView>_GetEnumerator__);
								pUStack_1c8 = auStack_118._8_8_;
								auStack_1d0 = (undefined1  [8])auStack_118._0_8_;
								pUStack_1c0 = auStack_118._16_8_;
								while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext( auStack_1d0,  Method_System_Collections_Generic_List_Enumerator<CorpseView>_MoveNext__), pUVar7 = pUStack_1c0, bVar4) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
									if (bVar4) {
										if (pUVar7[3].m_CachedPtr != 0) {
											pWVar13 = *ppWVar26;
											if (0 < (int)pWVar13.Length) {
												uVar24 = 0;
												uVar17 = pWVar13.Length & 0xffffffff;
												do {
													lVar12 = pUVar7[3].m_CachedPtr;
													if (0 < (int)*(ulong *)(lVar12 + 0x18)) {
														pUVar36 = pWVar13[uVar24].collider;
														uVar17 = 0;
														uVar22 = *(ulong *)(lVar12 + 0x18) & 0xffffffff;
														puVar40 = (undefined8 *)(lVar12 + 0x30);
														do {
															pUVar38 = *puVar40;
															if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															method_01 = 0x0;
															UnityEngine_Physics.IgnoreCollision(pUVar36,pUVar38,true);
															uVar22 = (ulong)*(uint *)(lVar12 + 0x18);
															uVar17 = uVar17 + 1;
															puVar40 = puVar40 + 0xf;
														} while ((long)uVar17 < (long)(int)*(uint *)(lVar12 + 0x18));
													}
													uVar32 = (uint)pWVar13.Length;
													uVar17 = (ulong)uVar32;
													uVar24 = uVar24 + 1;
												} while ((long)uVar24 < (long)(int)uVar32);
											}
										}
									}
								}
								System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_1d0,  Method_System_Collections_Generic_List_Enumerator<CorpseView>_Dispose__);
								if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar16 = Method_System_Collections_Generic_List<CorpseView>_Add__;
								pSVar14 =  Wardraft_Combat_CorpseView.all;
								if (pSVar14 != null) {
									pSVar8 = pSVar14._items;
									pSVar14._version = pSVar14._version + 1;
									if (pSVar8 != null) {
										uVar32 = pSVar14._size;
										if (uVar32 < (uint)pSVar8.Length) {
											pSVar14._size = uVar32 + 1;
											pSVar8[(int)uVar32] = this;
											func_0x026009b8(pSVar8.m_Items + (int)uVar32,this);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar14,this, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
										}
										Wardraft_Combat_CorpseView.SetupJointFrames(this,pUVar33,pUVar34,method_01);
										Wardraft_Combat_CorpseView.SetKinematic(this,true,pUVar34);
										return;
									}
								}
							}
						}
						goto LAB_02bd9c18;
					}
				}
		LAB_02bd9c14:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02bd9c18:
		ThrowNullReferenceException();
	}

	private CorpseView.Part MakePart(Transform bone, int parent, float mass, Vector3 worldFrom, Vector3 worldTo, float radius, CorpseView.Kind kind, ArmIK arm)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_CapsuleCollider_o *__this_01;
		UnityEngine_Rigidbody_o *pUVar1;
		int iVar2;
		int extraout_w1;
		int extraout_w1_00;
		MethodInfo *method_00;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar7;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Transform_o *pUStack_120;
		UnityEngine_Rigidbody_o *pUStack_118;
		UnityEngine_CapsuleCollider_o *pUStack_110;
		undefined8 uStack_108;
		Wardraft_Player_ArmIK_o *pWStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		float fVar6;
		float fVar8;

		uStack_b0 = 0;
		uStack_c8 = 0;
		uStack_d0 = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		uStack_e8 = 0;
		uStack_f0 = 0;
		uStack_d8 = 0;
		uStack_e0 = 0;
		uStack_108 = 0;
		pUStack_110 = 0x0;
		uStack_f8 = 0;
		pWStack_100 = 0x0;
		pUStack_118 = 0x0;
		pUStack_120 = 0x0;
		if ((bone != null) && (__this_00 = UnityEngine_Component.get_gameObject(bone), __this_00 != null)) {
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<CapsuleCollider>__);
			UVar10 = UnityEngine_Transform.InverseTransformPoint(bone,worldFrom);
			fVar8 = UVar10.z;
			fVar6 = UVar10.y;
			fVar3 = UVar10.x;
			UVar10 = UnityEngine_Transform.InverseTransformPoint(bone,worldTo);
			fVar9 = UVar10.z;
			fVar7 = UVar10.y;
			fVar4 = UVar10.x;
			if ((ABS(fVar4 - fVar3) <= ABS(fVar7 - fVar6)) || (ABS(fVar4 - fVar3) <= ABS(fVar9 - fVar8))) {
				if (ABS(fVar7 - fVar6) <= ABS(fVar9 - fVar8)) {
					iVar2 = 2;
				}
				else {
					iVar2 = 1;
				}
			}
			else {
				iVar2 = 0;
			}
			if (__this_01 != null) {
				method_00 = 0x0;
				UnityEngine_CapsuleCollider.set_direction(__this_01,iVar2);
				UVar10 = UnityEngine_Transform.get_lossyScale(bone);
				fVar5 = UVar10.x;
				if (UVar10.x <= 0.0001) {
					fVar5 = 0.0001;
				}
				UnityEngine_CapsuleCollider.set_radius(__this_01,radius / fVar5);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar5 = UnityEngine_CapsuleCollider.get_radius(__this_01);
				UnityEngine_CapsuleCollider.set_height(__this_01, SQRT((fVar9 - fVar8) * (fVar9 - fVar8) + (fVar4 - fVar3) * (fVar4 - fVar3) + (fVar7 - fVar6) * (fVar7 - fVar6)) + fVar5 + fVar5);
				UVar10.x = (fVar3 + fVar4) * 0.5;
				UVar10.y = (fVar6 + fVar7) * 0.5;
				UVar10.z = (fVar8 + fVar9) * 0.5;
				UnityEngine_CapsuleCollider.set_center(__this_01,UVar10);
				UnityEngine_Collider.set_contactOffset(__this_01,0.03);
				iVar2 = extraout_w1;
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					iVar2 = extraout_w1_00;
				}
				pUVar1 = Wardraft_Combat_CorpseView.AddBody(bone,mass,iVar2,method_00);
				pUStack_110 = 0x0;
				pUStack_118 = 0x0;
				pWStack_100 = 0x0;
				uStack_108 = 0;
				uStack_f0 = 0;
				uStack_f8 = 0;
				uStack_e0 = 0;
				uStack_e8 = 0;
				uStack_d0 = 0;
				uStack_d8 = 0;
				uStack_c0 = 0;
				uStack_c8 = 0;
				uStack_b0 = 0;
				uStack_b8 = 0;
				pUStack_120 = bone;
				func_0x026009b8(&pUStack_120,bone);
				pUStack_118 = pUVar1;
				func_0x026009b8((ulong)&pUStack_120 | 8,pUVar1);
				pUStack_110 = __this_01;
				func_0x026009b8(&pUStack_110,__this_01);
				uStack_108 = CONCAT44(kind,parent);
				pWStack_100 = arm;
				func_0x026009b8(&pWStack_100,arm);
				func_0x05699ae0(__return_storage_ptr__,&pUStack_120,0x78);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private CorpseView.Part MakeSphere(Transform bone, int parent, float mass, Vector3 worldCenter, float radius)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_SphereCollider_o *__this_01;
		UnityEngine_Rigidbody_o *pUVar1;
		int extraout_w1;
		int extraout_w1_00;
		int kind;
		MethodInfo *method_00;
		float fVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Transform_o *pUStack_e8;
		UnityEngine_Rigidbody_o *pUStack_e0;
		UnityEngine_SphereCollider_o *pUStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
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

		method_00 = (ulong)(uint)parent;
		if ((bone != null) && (__this_00 = UnityEngine_Component.get_gameObject(bone), __this_00 != null)) {
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<SphereCollider>__);
			UVar3 = UnityEngine_Transform.InverseTransformPoint(bone,worldCenter);
			if (__this_01 != null) {
				UnityEngine_SphereCollider.set_center(__this_01,UVar3);
				UVar3 = UnityEngine_Transform.get_lossyScale(bone);
				fVar2 = UVar3.x;
				if (UVar3.x <= 0.0001) {
					fVar2 = 0.0001;
				}
				UnityEngine_SphereCollider.set_radius(__this_01,radius / fVar2);
				UnityEngine_Collider.set_contactOffset(__this_01,0.03);
				kind = extraout_w1;
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					kind = extraout_w1_00;
				}
				pUVar1 = Wardraft_Combat_CorpseView.AddBody(bone,mass,kind,method_00);
				pUStack_d8 = 0x0;
				pUStack_e0 = 0x0;
				uStack_c8 = 0;
				uStack_d0 = 0;
				uStack_b8 = 0;
				uStack_c0 = 0;
				uStack_a8 = 0;
				uStack_b0 = 0;
				uStack_98 = 0;
				uStack_a0 = 0;
				uStack_88 = 0;
				uStack_90 = 0;
				uStack_78 = 0;
				uStack_80 = 0;
				pUStack_e8 = bone;
				func_0x026009b8(&pUStack_e8,bone);
				pUStack_e0 = pUVar1;
				func_0x026009b8(&pUStack_e0,pUVar1);
				pUStack_d8 = __this_01;
				func_0x026009b8(&pUStack_d8,__this_01);
				uStack_d0 = CONCAT44(1,parent);
				func_0x05699ae0(__return_storage_ptr__,&pUStack_e8,0x78);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static Rigidbody AddBody(Transform bone, float mass, CorpseView.Kind kind)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Rigidbody_o *__this_00;

		if (((bone != null) && (this = UnityEngine_Component.get_gameObject(bone), this != null)) && (__this_00 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<Rigidbody>__), __this_00 != null)) {
			UnityEngine_Rigidbody.set_mass(__this_00,mass);
			UnityEngine_Rigidbody.set_drag(__this_00,0.02);
			UnityEngine_Rigidbody.set_angularDrag(__this_00,0.05);
			UnityEngine_Rigidbody.set_interpolation(__this_00,1);
			UnityEngine_Rigidbody.set_collisionDetectionMode(__this_00,3);
			UnityEngine_Rigidbody.set_solverIterations(__this_00,0x1e);
			UnityEngine_Rigidbody.set_solverVelocityIterations(__this_00,0xc);
			UnityEngine_Rigidbody.set_sleepThreshold(__this_00,0.08);
			UnityEngine_Rigidbody.set_maxAngularVelocity(__this_00,16.0);
			UnityEngine_Rigidbody.set_maxDepenetrationVelocity(__this_00,3.0);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void SetupJointFrames(Transform torso, Transform neck)
	{
		uint uVar1;
		int iVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar4;
		UnityEngine_Transform_array *pUVar5;
		UnityEngine_Mesh_o *__this_00;
		UnityEngine_Matrix4x4_array *pUVar6;
		ulong uVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		Wardraft_Combat_CorpseView_Part_array *pWVar9;
		uint uVar10;
		ulong uVar11;
		Wardraft_Combat_CorpseView_Part_array *pWVar12;
		Wardraft_Combat_CorpseView_Part_o *pWVar13;
		UnityEngine_Object_o *pUVar14;
		UnityEngine_Matrix4x4_o *__this_01;
		int *piVar15;
		UnityEngine_Transform_o *pUVar16;
		UnityEngine_Transform_o *pUVar17;
		UnityEngine_Transform_o *pUVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		double dVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		undefined8 in_d1;
		float fVar32;
		undefined8 in_d2;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		undefined8 uVar41;
		undefined8 uVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Quaternion_o UVar48;
		UnityEngine_Quaternion_o UVar49;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o toDirection;
		undefined8 uStack_1e0;
		undefined8 uStack_1d8;
		float fStack_1b0;
		float fStack_1ac;
		float fStack_19c;
		float fStack_15c;
		float fStack_158;
		float fStack_154;
		float fStack_13c;
		float fStack_138;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_f0;
		UnityEngine_Transform_o *pUStack_e8;
		UnityEngine_Matrix4x4_o UStack_e0;

		pUStack_e8 = 0x0;
		pSVar4 =  func_0x02600c80(System_Collections_Generic_Dictionary<Transform,_Matrix4x4>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_Matrix4x4>.ctor(pSVar4, Method_System_Collections_Generic_Dictionary<Transform,_Matrix4x4>__ctor__);
		pSStack_f0 = pSVar4;
		func_0x026009b8(&pSStack_f0,pSVar4);
		pUVar14 = this.meshRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
		fVar35 = (float)in_d2;
		fVar37 = (float)in_d1;
		if (bVar3) {
			if (this.meshRenderer == null) goto LAB_02bdbd44;
			pUVar14 =  UnityEngine_SkinnedMeshRenderer.get_sharedMesh(this.meshRenderer);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
			fVar35 = (float)in_d2;
			fVar37 = (float)in_d1;
			if (bVar3) {
				if (this.meshRenderer == null) goto LAB_02bdbd44;
				pUVar5 = UnityEngine_SkinnedMeshRenderer.get_bones(this.meshRenderer);
				if ((this.meshRenderer == null) || (__this_00 = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(this.meshRenderer), __this_00 == null)) goto LAB_02bdbd44;
				pUVar6 = UnityEngine_Mesh.get_bindposes(__this_00);
				fVar35 = (float)in_d2;
				fVar37 = (float)in_d1;
				if (pUVar5 == null) goto LAB_02bdbd44;
				if (0 < (int)pUVar5.Length) {
					uVar11 = 0;
					uVar7 = pUVar5.Length & 0xffffffff;
					__this_01 = pUVar6.m_Items;
					do {
						fVar35 = (float)in_d2;
						fVar37 = (float)in_d1;
						if (pUVar6 == null) goto LAB_02bdbd44;
						if ((long)(int)pUVar6.Length <= (long)uVar11) break;
						if (uVar7 <= uVar11) goto LAB_02bdbd78;
						pUVar17 = pUVar5[uVar11];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
						pSVar4 = pSStack_f0;
						if (bVar3) {
							if (((uint)pUVar5.Length <= uVar11) || ((uint)pUVar6.Length <= uVar11)) goto LAB_02bdbd78;
							pUVar17 = pUVar5[uVar11];
							UnityEngine_Matrix4x4.get_inverse(&UStack_e0,__this_01);
							if (pSVar4 == null) goto LAB_02bdbd44;
							in_d1 = UStack_e0._16_8_;
							in_d2 = UStack_e0._32_8_;
							System_Collections_Generic_Dictionary<object,_Matrix4x4>.set_Item(pSVar4,pUVar17,&UStack_e0,  Method_System_Collections_Generic_Dictionary<Transform,_Matrix4x4>_set_Item__);
						}
						fVar35 = (float)in_d2;
						fVar37 = (float)in_d1;
						uVar10 = (uint)pUVar5.Length;
						uVar7 = (ulong)uVar10;
						uVar11 = uVar11 + 1;
						__this_01 = __this_01 + 1;
					} while ((long)uVar11 < (long)(int)uVar10);
				}
			}
		}
		pUVar14 = this.meshRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (bVar3) {
			if (this.meshRenderer == null) goto LAB_02bdbd44;
			pUStack_e8 = UnityEngine_Component.get_transform(this.meshRenderer);
		}
		else {
			pUStack_e8 = this.modelRoot;
		}
		func_0x026009b8(&pUStack_e8);
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fStack_19c = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__Pos_78_1(neck,&pSStack_f0);
		fVar20 = fVar37;
		fVar38 = fVar35;
		fVar19 = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__Pos_78_1(torso,&pSStack_f0);
		fStack_19c = fStack_19c - fVar19;
		fVar37 = fVar37 - fVar20;
		fVar35 = fVar35 - fVar38;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar20 = SQRT(fVar35 * fVar35 + fStack_19c * fStack_19c + fVar37 * fVar37);
		if (fVar20 <= 1e-05) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_19c = (pUVar8.zeroVector).x;
			fVar37 = (pUVar8.zeroVector).y;
			fVar35 = (pUVar8.zeroVector).z;
		}
		else {
			fStack_19c = fStack_19c / fVar20;
			fVar37 = fVar37 / fVar20;
			fVar35 = fVar35 / fVar20;
		}
		pUVar17 = pUStack_e8;
		if ((this.modelRoot != null) && (UVar47 = UnityEngine_Transform.get_forward(this.modelRoot), pUVar17 != null)) {
			UVar47 = UnityEngine_Transform.InverseTransformDirection(pUVar17,UVar47);
			fVar19 = UVar47.z;
			fVar38 = UVar47.y;
			fVar20 = UVar47.x;
			fVar21 = fVar35 * fVar35 + fStack_19c * fStack_19c + fVar37 * fVar37;
			if (UnityEngine_Mathf.Epsilon <= fVar21) {
				fVar29 = fVar35 * fVar19 + fStack_19c * fVar20 + fVar37 * fVar38;
				fVar20 = fVar20 - (fStack_19c * fVar29) / fVar21;
				fVar38 = fVar38 - (fVar37 * fVar29) / fVar21;
				fVar19 = fVar19 - (fVar35 * fVar29) / fVar21;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar21 = SQRT(fVar19 * fVar19 + fVar20 * fVar20 + fVar38 * fVar38);
			if (fVar21 <= 1e-05) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar20 = (pUVar8.zeroVector).x;
				fVar38 = (pUVar8.zeroVector).y;
				fVar19 = (pUVar8.zeroVector).z;
			}
			else {
				fVar20 = fVar20 / fVar21;
				fVar38 = fVar38 / fVar21;
				fVar19 = fVar19 / fVar21;
			}
			if (fVar20 * fVar20 + fVar38 * fVar38 + fVar19 * fVar19 < 0.5) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar20 = (pUVar8.forwardVector).x;
				fVar38 = (pUVar8.forwardVector).y;
				fVar19 = (pUVar8.forwardVector).z;
			}
			fStack_1ac = fVar37 * fVar19 - fVar35 * fVar38;
			fStack_1b0 = fVar35 * fVar20 - fStack_19c * fVar19;
			fVar21 = fStack_19c * fVar38 - fVar37 * fVar20;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar29 = SQRT(fVar21 * fVar21 + fStack_1ac * fStack_1ac + fStack_1b0 * fStack_1b0);
			if (fVar29 <= 1e-05) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fStack_1ac = (pUVar8.zeroVector).x;
				fStack_1b0 = (pUVar8.zeroVector).y;
				fVar21 = (pUVar8.zeroVector).z;
			}
			else {
				fStack_1ac = fStack_1ac / fVar29;
				fStack_1b0 = fStack_1b0 / fVar29;
				fVar21 = fVar21 / fVar29;
			}
			pWVar12 = this.parts;
			if (pWVar12 != null) {
				uVar11 = (ulong)(uint)fVar35;
				fVar22 = -fVar37;
				uStack_1d8 = 0x3f4ccccd40c00000;
				uStack_1e0 = 0x41f0000042200000;
				uVar10 = 1;
				fVar29 = fVar19;
				fVar27 = fVar20 * 0.7;
				do {
					fVar31 = (float)uVar11;
					uVar11 = (ulong)(uint)fVar29;
					uVar1 = (uint)pWVar12.Length;
					if ((int)uVar1 <= (int)uVar10) {
						return;
					}
					if (uVar1 <= uVar10) goto LAB_02bdbd78;
					piVar15 = &pWVar12[(int)uVar10].parent;
					if (uVar1 <= (uint)*piVar15) goto LAB_02bdbd78;
					pUVar17 = pWVar12[*piVar15].bone;
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar49.x = Wardraft_Combat_CorpseView.<SetupJointFrames>g__R_78_0(pUVar17,&pSStack_f0);
					fVar36 = (float)uVar11;
					pWVar13 = pWVar12.m_Items + (int)uVar10;
					fVar29 = fVar27;
					fVar39 = fVar31;
					fVar23 = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__R_78_0(pWVar13.bone,&pSStack_f0);
					iVar2 = pWVar12[(int)uVar10].kind;
					if (iVar2 == 1) {
						fStack_158 = fStack_1b0;
						fStack_154 = fStack_1ac;
						fVar30 = 50.0;
						fStack_138 = fStack_19c;
						fVar32 = -50.0;
						uVar41 = uStack_1e0;
						uVar42 = uStack_1d8;
						fVar33 = fVar35;
						fStack_15c = fVar21;
						fStack_13c = fVar37;
					}
					else if (iVar2 == 3) {
						pWVar9 = this.parts;
						if (pWVar9 == null) break;
						uVar1 = (uint)pWVar9.Length;
						if ((uVar1 <= (uint)*piVar15) || (uVar1 <= uVar10 + 1)) {
		LAB_02bdbd78:
							ThrowIndexOutOfRangeException();
						}
						pUVar16 = pWVar9[*piVar15].bone;
						pUVar17 = pWVar9[(int)(uVar10 + 1)].bone;
						pUVar18 = pWVar13.bone;
						fStack_158 = fVar36;
						fStack_15c = fVar29;
						if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fStack_138 = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__Pos_78_1(pUVar18,&pSStack_f0);
						fVar33 = fStack_158;
						fVar30 = fStack_15c;
						fVar32 = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__Pos_78_1(pUVar16,&pSStack_f0);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fStack_138 = fStack_138 - fVar32;
						fStack_158 = fStack_158 - fVar33;
						fStack_15c = fStack_15c - fVar30;
						fVar32 = SQRT(fStack_15c * fStack_15c + fStack_138 * fStack_138 + fStack_158 * fStack_158);
						if (fVar32 <= 1e-05) {
							pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
							fStack_138 = (pUVar8.zeroVector).x;
							fVar34 = (pUVar8.zeroVector).y;
							fVar32 = (pUVar8.zeroVector).z;
						}
						else {
							fStack_138 = fStack_138 / fVar32;
							fVar34 = fStack_158 / fVar32;
							fVar32 = fStack_15c / fVar32;
						}
						fStack_154 = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__Pos_78_1(pUVar17,&pSStack_f0);
						fVar33 = fStack_158;
						fVar30 = fStack_15c;
						fVar25 = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__Pos_78_1(pWVar13.bone,&pSStack_f0);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fStack_154 = fStack_154 - fVar25;
						fStack_158 = fStack_158 - fVar33;
						fStack_15c = fStack_15c - fVar30;
						fVar33 = SQRT(fStack_15c * fStack_15c + fStack_154 * fStack_154 + fStack_158 * fStack_158);
						if (fVar33 <= 1e-05) {
							pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
							fStack_154 = (pUVar8.zeroVector).x;
							fStack_158 = (pUVar8.zeroVector).y;
							fStack_15c = (pUVar8.zeroVector).z;
						}
						else {
							fStack_154 = fStack_154 / fVar33;
							fStack_158 = fStack_158 / fVar33;
							fStack_15c = fStack_15c / fVar33;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar25 = fVar32 * fVar32 + fStack_138 * fStack_138 + fVar34 * fVar34;
						fVar33 = SQRT(fVar25 * (fStack_15c * fStack_15c + fStack_154 * fStack_154 + fStack_158 * fStack_158));
						fVar30 = 0.0;
						if (fVar33 < 1e-15) {
		LAB_02bdb864:
							fVar33 = fVar38;
							fVar24 = fVar20;
							fVar26 = fVar19;
							if (UnityEngine_Mathf.Epsilon <= fVar25) {
								fVar26 = fVar19 * fVar32 + fVar20 * fStack_138 + fVar38 * fVar34;
								fVar33 = fVar38 - (fVar34 * fVar26) / fVar25;
								fVar24 = fVar20 - (fStack_138 * fVar26) / fVar25;
								fVar26 = fVar19 - (fVar32 * fVar26) / fVar25;
							}
						}
						else {
							fVar33 = (fVar32 * fStack_15c + fStack_138 * fStack_154 + fVar34 * fStack_158) / fVar33;
							if (fVar33 < -1.0) {
								fVar33 = -1.0;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar28 = (double)FUN_05699c10((double)fVar33);
							fVar30 = (float)dVar28 * 57.29578;
							fVar33 = fStack_158;
							fVar24 = fStack_154;
							fVar26 = fStack_15c;
							if (fVar30 <= 8.0) goto LAB_02bdb864;
						}
						fVar25 = fVar34 * fVar26 - fVar32 * fVar33;
						fStack_13c = fVar32 * fVar24 - fStack_138 * fVar26;
						fVar33 = fStack_138 * fVar33 - fVar34 * fVar24;
						if (fVar25 * fVar25 + fStack_13c * fStack_13c + fVar33 * fVar33 < 1e-06) {
							fVar25 = fVar37 * fVar32 - fVar35 * fVar34;
							fStack_13c = fVar35 * fStack_138 - fStack_19c * fVar32;
							fVar33 = fStack_19c * fVar34 - fVar37 * fStack_138;
						}
						uVar11 = uVar11 & 0xffffffff;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar32 = SQRT(fVar33 * fVar33 + fVar25 * fVar25 + fStack_13c * fStack_13c);
						if (fVar32 <= 1e-05) {
							pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
							fStack_138 = (pUVar8.zeroVector).x;
							fStack_13c = (pUVar8.zeroVector).y;
							fVar33 = (pUVar8.zeroVector).z;
						}
						else {
							fStack_138 = fVar25 / fVar32;
							fStack_13c = fStack_13c / fVar32;
							fVar33 = fVar33 / fVar32;
						}
						fVar32 = -(145.0 - fVar30);
						uVar41 = 0x3f8000003f800000;
						uVar42 = 0x3e99999a40000000;
					}
					else {
						if (iVar2 == 2) {
							pWVar9 = this.parts;
							if (pWVar9 == null) break;
							if ((uint)pWVar9.Length <= uVar10 + 1) goto LAB_02bdbd78;
							pUVar17 = pWVar9[(int)(uVar10 + 1)].bone;
							fVar30 = fVar36;
							fVar32 = fVar29;
							if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar24 = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__Pos_78_1(pUVar17,&pSStack_f0);
							fVar33 = fVar30;
							fVar34 = fVar32;
							fVar25 = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__Pos_78_1(pWVar13.bone,&pSStack_f0);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar24 = fVar24 - fVar25;
							fVar30 = fVar30 - fVar33;
							fVar32 = fVar32 - fVar34;
							fVar33 = SQRT(fVar32 * fVar32 + fVar24 * fVar24 + fVar30 * fVar30);
							if (fVar33 <= 1e-05) {
								pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar24 = (pUVar8.zeroVector).x;
								fVar30 = (pUVar8.zeroVector).y;
								fVar32 = (pUVar8.zeroVector).z;
							}
							else {
								fVar24 = fVar24 / fVar33;
								fVar30 = fVar30 / fVar33;
								fVar32 = fVar32 / fVar33;
							}
							fVar33 = -1.0;
							if (0.0 <= fVar21 * fVar32 + fStack_1ac * fVar24 + fStack_1b0 * fVar30) {
								fVar33 = 1.0;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fStack_138 = fVar20 * 0.7 + (fStack_1ac * fVar33 * 0.5 - fStack_19c * 0.5);
							fStack_13c = fVar38 * 0.7 + (fStack_1b0 * fVar33 * 0.5 - fVar37 * 0.5);
							fVar33 = fVar19 * 0.7 + (fVar21 * fVar33 * 0.5 - fVar35 * 0.5);
							fVar34 = SQRT(fVar33 * fVar33 + fStack_138 * fStack_138 + fStack_13c * fStack_13c);
							if (fVar34 <= 1e-05) {
								pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
								fStack_138 = (pUVar8.zeroVector).x;
								fStack_13c = (pUVar8.zeroVector).y;
								fVar33 = (pUVar8.zeroVector).z;
							}
							else {
								fStack_138 = fStack_138 / fVar34;
								fStack_13c = fStack_13c / fVar34;
								fVar33 = fVar33 / fVar34;
							}
							UVar47.y = fVar30;
							UVar47.x = fVar24;
							UVar47.z = fVar32;
							toDirection.y = fStack_13c;
							toDirection.x = fStack_138;
							toDirection.z = fVar33;
							UVar48 = UnityEngine_Quaternion.FromToRotation(UVar47,toDirection);
							fVar25 = UVar48.w;
							fVar34 = UVar48.z;
							fVar32 = UVar48.y;
							fVar30 = UVar48.x;
							fVar24 = fVar33 * fVar33 + fStack_138 * fStack_138 + fStack_13c * fStack_13c;
							fStack_158 = fVar38;
							fStack_154 = fVar20;
							fStack_15c = fVar19;
							if (UnityEngine_Mathf.Epsilon <= fVar24) {
								fVar26 = fVar19 * fVar33 + fVar20 * fStack_138 + fVar38 * fStack_13c;
								fStack_154 = fVar20 - (fStack_138 * fVar26) / fVar24;
								fStack_158 = fVar38 - (fStack_13c * fVar26) / fVar24;
								fStack_15c = fVar19 - (fVar33 * fVar26) / fVar24;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar26 = SQRT(fStack_15c * fStack_15c + fStack_154 * fStack_154 + fStack_158 * fStack_158);
							if (fVar26 <= 1e-05) {
								pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
								fStack_154 = (pUVar8.zeroVector).x;
								fStack_158 = (pUVar8.zeroVector).y;
								fStack_15c = (pUVar8.zeroVector).z;
							}
							else {
								fStack_154 = fStack_154 / fVar26;
								fStack_158 = fStack_158 / fVar26;
								fStack_15c = fStack_15c / fVar26;
							}
							fVar40 = fVar36 * fVar30;
							fVar43 = fVar23 * fVar30;
							fVar26 = fVar23 * fVar34;
							fVar45 = fVar36 * fVar32;
							fVar44 = fVar23 * fVar32;
							fVar46 = fVar29 * fVar34;
							fVar23 = (fVar29 * fVar32 + fVar23 * fVar25 + fVar39 * fVar30) - fVar36 * fVar34;
							fVar36 = (fVar26 + fVar36 * fVar25 + fVar39 * fVar32) - fVar29 * fVar30;
							fVar29 = (fVar40 + fVar29 * fVar25 + fVar39 * fVar34) - fVar44;
							fVar39 = ((fVar39 * fVar25 - fVar43) - fVar45) - fVar46;
							if (0.5 <= fStack_154 * fStack_154 + fStack_158 * fStack_158 + fStack_15c * fStack_15c)
							{
								fVar30 = 60.0;
								fVar32 = -60.0;
								uVar11 = uVar11 & 0xffffffff;
								uVar41 = 0x42a0000042a00000;
								uVar42 = 0x3f19999a40800000;
								goto LAB_02bdba64;
							}
							fStack_158 = fVar37;
							fStack_15c = fVar35;
							fStack_154 = fStack_19c;
							if (UnityEngine_Mathf.Epsilon <= fVar24) {
								fVar30 = fVar35 * fVar33 + fStack_19c * fStack_138 + fVar37 * fStack_13c;
								fStack_154 = fStack_19c - (fStack_138 * fVar30) / fVar24;
								fStack_158 = fVar37 - (fStack_13c * fVar30) / fVar24;
								fStack_15c = fVar35 - (fVar33 * fVar30) / fVar24;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar30 = SQRT(fStack_15c * fStack_15c + fStack_154 * fStack_154 + fStack_158 * fStack_158);
							if (fVar30 <= 1e-05) {
								pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
								fStack_154 = (pUVar8.zeroVector).x;
								fStack_158 = (pUVar8.zeroVector).y;
								fStack_15c = (pUVar8.zeroVector).z;
							}
							else {
								fStack_154 = fStack_154 / fVar30;
								fStack_158 = fStack_158 / fVar30;
								fStack_15c = fStack_15c / fVar30;
							}
							uVar42 = 0x3f19999a40800000;
							uVar41 = 0x42a0000042a00000;
							fVar32 = -60.0;
							fVar30 = 60.0;
						}
						else {
							pWVar9 = this.parts;
							if (pWVar9 == null) break;
							if ((uint)pWVar9.Length <= (uint)*piVar15) goto LAB_02bdbd78;
							pUVar17 = pWVar9[*piVar15].bone;
							pUVar16 = pWVar13.bone;
							fStack_13c = fVar36;
							fVar33 = fVar29;
							if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fStack_138 = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__Pos_78_1(pUVar16,&pSStack_f0);
							fVar30 = fStack_13c;
							fVar32 = fVar33;
							fVar34 = (float)Wardraft_Combat_CorpseView.<SetupJointFrames>g__Pos_78_1(pUVar17,&pSStack_f0);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fStack_138 = fStack_138 - fVar34;
							fStack_13c = fStack_13c - fVar30;
							fVar33 = fVar33 - fVar32;
							fVar30 = SQRT(fVar33 * fVar33 + fStack_138 * fStack_138 + fStack_13c * fStack_13c);
							if (fVar30 <= 1e-05) {
								pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
								fStack_138 = (pUVar8.zeroVector).x;
								fStack_13c = (pUVar8.zeroVector).y;
								fVar33 = (pUVar8.zeroVector).z;
							}
							else {
								fStack_138 = fStack_138 / fVar30;
								fStack_13c = fStack_13c / fVar30;
								fVar33 = fVar33 / fVar30;
							}
							fVar24 = UnityEngine_Mathf.Epsilon;
							fVar25 = fVar33 * fVar33 + fStack_138 * fStack_138 + fStack_13c * fStack_13c;
							fVar30 = -fStack_19c;
							fVar32 = fVar22;
							fVar34 = -fVar35;
							if (fVar24 <= fVar25) {
								fVar34 = (fStack_13c * fVar22 - fStack_19c * fStack_138) - fVar35 * fVar33;
								fVar30 = -fStack_19c - (fStack_138 * fVar34) / fVar25;
								fVar32 = fVar22 - (fStack_13c * fVar34) / fVar25;
								fVar34 = -fVar35 - (fVar33 * fVar34) / fVar25;
							}
							if ((fVar30 * fVar30 + fVar32 * fVar32 + fVar34 * fVar34 < 0.0001) && (fVar30 = fVar20, fVar32 = fVar38, fVar34 = fVar19, fVar24 <= fVar25)) {
								fVar34 = fVar19 * fVar33 + fVar20 * fStack_138 + fVar38 * fStack_13c;
								fVar30 = fVar20 - (fStack_138 * fVar34) / fVar25;
								fVar32 = fVar38 - (fStack_13c * fVar34) / fVar25;
								fVar34 = fVar19 - (fVar33 * fVar34) / fVar25;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar25 = SQRT(fVar34 * fVar34 + fVar30 * fVar30 + fVar32 * fVar32);
							if (fVar25 <= 1e-05) {
								pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar30 = (pUVar8.zeroVector).x;
								fVar32 = (pUVar8.zeroVector).y;
								fVar34 = (pUVar8.zeroVector).z;
							}
							else {
								fVar30 = fVar30 / fVar25;
								fVar32 = fVar32 / fVar25;
								fVar34 = fVar34 / fVar25;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fStack_154 = fStack_13c * fVar34 - fVar33 * fVar32;
							fStack_158 = fVar33 * fVar30 - fStack_138 * fVar34;
							fStack_15c = fStack_138 * fVar32 - fStack_13c * fVar30;
							fVar34 = SQRT(fStack_15c * fStack_15c + fStack_154 * fStack_154 + fStack_158 * fStack_158);
							if (1e-05 < fVar34) {
								uVar42 = 0x3df5c28f3f4ccccd;
								uVar41 = 0x41f00000428c0000;
								fStack_154 = fStack_154 / fVar34;
								fStack_158 = fStack_158 / fVar34;
								fVar30 = 70.0;
								fVar32 = -70.0;
								fStack_15c = fStack_15c / fVar34;
							}
							else {
								uVar42 = 0x3df5c28f3f4ccccd;
								uVar41 = 0x41f00000428c0000;
								pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar32 = -70.0;
								fStack_154 = (pUVar8.zeroVector).x;
								fStack_158 = (pUVar8.zeroVector).y;
								fStack_15c = (pUVar8.zeroVector).z;
								fVar30 = 70.0;
							}
						}
						uVar11 = uVar11 & 0xffffffff;
					}
		LAB_02bdba64:
					pWVar12[(int)uVar10].lowX = fVar32;
					pWVar12[(int)uVar10].highX = fVar30;
					pWVar12[(int)uVar10].spring = (float)(int)uVar42;
					pWVar12[(int)uVar10].damper = (float)(int)((ulong)uVar42 >> 0x20);
					pWVar12[(int)uVar10].limY = (float)(int)uVar41;
					pWVar12[(int)uVar10].limZ = (float)(int)((ulong)uVar41 >> 0x20);
					UVar49.y = (undefined4)uVar11;
					UVar49.w = fVar31;
					UVar49.z = fVar27;
					UVar49 = UnityEngine_Quaternion.Inverse(UVar49);
					fVar32 = UVar49.w;
					fVar30 = UVar49.z;
					fVar31 = UVar49.y;
					fVar27 = UVar49.x;
					pWVar12[(int)uVar10].refRel.x = (fVar29 * fVar31 + fVar23 * fVar32 + fVar39 * fVar27) - fVar36 * fVar30;
					pWVar12[(int)uVar10].refRel.y = (fVar23 * fVar30 + fVar36 * fVar32 + fVar39 * fVar31) - fVar29 * fVar27;
					pWVar12[(int)uVar10].refRel.z = (fVar36 * fVar27 + fVar29 * fVar32 + fVar39 * fVar30) - fVar23 * fVar31;
					pWVar12[(int)uVar10].refRel.w = ((fVar39 * fVar32 - fVar23 * fVar27) - fVar36 * fVar31) - fVar29 * fVar30;
					UVar48.y = fVar36;
					UVar48.x = fVar23;
					UVar48.w = fVar39;
					UVar48.z = fVar29;
					UVar49 = UnityEngine_Quaternion.Inverse(UVar48);
					point.y = fStack_13c;
					point.x = fStack_138;
					point.z = fVar33;
					UVar47 = UnityEngine_Quaternion.op_Multiply(UVar49,point);
					fVar30 = UVar47.z;
					fVar31 = UVar47.y;
					fVar27 = UVar47.x;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar32 = SQRT(fVar30 * fVar30 + fVar27 * fVar27 + fVar31 * fVar31);
					if (fVar32 <= 1e-05) {
						pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar27 = (pUVar8.zeroVector).x;
						fVar31 = (pUVar8.zeroVector).y;
						fVar30 = (pUVar8.zeroVector).z;
					}
					else {
						fVar27 = fVar27 / fVar32;
						fVar31 = fVar31 / fVar32;
						fVar30 = fVar30 / fVar32;
					}
					pWVar12[(int)uVar10].axis.x = fVar27;
					pWVar12[(int)uVar10].axis.y = fVar31;
					pWVar12[(int)uVar10].axis.z = fVar30;
					rotation.y = fVar36;
					rotation.x = fVar23;
					rotation.w = fVar39;
					rotation.z = fVar29;
					UVar49 = UnityEngine_Quaternion.Inverse(rotation);
					fVar29 = fVar33 * fVar33 + fStack_13c * fStack_13c + fStack_138 * fStack_138;
					if (UnityEngine_Mathf.Epsilon <= fVar29) {
						fVar27 = fStack_15c * fVar33 + fStack_158 * fStack_13c + fStack_154 * fStack_138;
						fStack_154 = fStack_154 - (fStack_138 * fVar27) / fVar29;
						fStack_158 = fStack_158 - (fStack_13c * fVar27) / fVar29;
						fStack_15c = fStack_15c - (fVar33 * fVar27) / fVar29;
					}
					uVar11 = (ulong)(uint)UVar49.w;
					point_00.y = fStack_158;
					point_00.x = fStack_154;
					point_00.z = fStack_15c;
					UVar47 = UnityEngine_Quaternion.op_Multiply(UVar49,point_00);
					fVar27 = UVar47.z;
					fVar29 = UVar47.y;
					fVar31 = UVar47.x;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar39 = SQRT(fVar27 * fVar27 + fVar31 * fVar31 + fVar29 * fVar29);
					if (fVar39 <= 1e-05) {
						pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar31 = (pUVar8.zeroVector).x;
						fVar29 = (pUVar8.zeroVector).y;
						fVar27 = (pUVar8.zeroVector).z;
					}
					else {
						fVar31 = fVar31 / fVar39;
						fVar29 = fVar29 / fVar39;
						fVar27 = fVar27 / fVar39;
					}
					pWVar12[(int)uVar10].secondary.x = fVar31;
					pWVar12[(int)uVar10].secondary.y = fVar29;
					pWVar12[(int)uVar10].secondary.z = fVar27;
					pWVar12 = this.parts;
					uVar10 = uVar10 + 1;
				} while (pWVar12 != null);
			}
		}
		LAB_02bdbd44:
		ThrowNullReferenceException();
	}

	private void Angles(int i, Quaternion parentRot, Quaternion childRot, out float jx, out float swing, out float ay, out float az, out Quaternion J)
	{
		UnityEngine_Vector3_o *pUVar1;
		Wardraft_Combat_CorpseView_Part_array *pWVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		undefined4 uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		ulong uVar19;
		float fVar20;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o UVar21;

		fVar5 = childRot.w;
		fVar7 = childRot.z;
		fVar16 = childRot.y;
		fVar4 = childRot.x;
		pWVar2 = this.parts;
		fVar6 = pWVar2[i].axis.y;
		fVar3 = pWVar2[i].axis.z;
		fVar12 = pWVar2[i].secondary.y;
		fVar14 = pWVar2[i].secondary.z;
		pUVar1 = &pWVar2[i].secondary;
		fVar9 = pUVar1.x;
		fVar8 = pWVar2[i].axis.x;
		forward.x = fVar6 * fVar14 - fVar3 * fVar12;
		forward.y = fVar3 * fVar9 - fVar8 * fVar14;
		forward.z = fVar8 * fVar12 - fVar6 * fVar9;
		UVar21 = UnityEngine_Quaternion.LookRotation(forward,*pUVar1);
		J.x = UVar21.x;
		J.y = UVar21.y;
		J.z = UVar21.z;
		J.w = UVar21.w;
		UVar21 = UnityEngine_Quaternion.Inverse(pWVar2[i].refRel);
		fVar20 = UVar21.w;
		fVar14 = UVar21.z;
		fVar8 = UVar21.y;
		fVar3 = UVar21.x;
		UVar21 = UnityEngine_Quaternion.Inverse(parentRot);
		fVar17 = UVar21.w;
		fVar15 = UVar21.z;
		fVar9 = UVar21.y;
		fVar6 = UVar21.x;
		fVar12 = (fVar7 * fVar9 + fVar4 * fVar17 + fVar5 * fVar6) - fVar16 * fVar15;
		fVar10 = (fVar4 * fVar15 + fVar16 * fVar17 + fVar5 * fVar9) - fVar7 * fVar6;
		fVar13 = (fVar16 * fVar6 + fVar7 * fVar17 + fVar5 * fVar15) - fVar4 * fVar9;
		fVar4 = ((fVar5 * fVar17 - fVar4 * fVar6) - fVar16 * fVar9) - fVar7 * fVar15;
		fVar15 = (fVar8 * fVar13 + fVar20 * fVar12 + fVar3 * fVar4) - fVar14 * fVar10;
		fVar17 = (fVar14 * fVar12 + fVar20 * fVar10 + fVar8 * fVar4) - fVar3 * fVar13;
		fVar18 = (fVar3 * fVar10 + fVar20 * fVar13 + fVar14 * fVar4) - fVar8 * fVar12;
		fVar12 = ((fVar20 * fVar4 - fVar3 * fVar12) - fVar8 * fVar10) - fVar14 * fVar13;
		UVar21 = UnityEngine_Quaternion.Inverse(*J);
		fVar3 = UVar21.w;
		fVar5 = UVar21.z;
		fVar16 = UVar21.y;
		fVar4 = UVar21.x;
		fVar9 = J.x;
		fVar10 = J.y;
		fVar14 = J.z;
		fVar20 = J.w;
		fVar7 = (fVar16 * fVar18 + fVar3 * fVar15 + fVar4 * fVar12) - fVar5 * fVar17;
		fVar6 = (fVar5 * fVar15 + fVar3 * fVar17 + fVar16 * fVar12) - fVar4 * fVar18;
		fVar8 = (fVar4 * fVar17 + fVar3 * fVar18 + fVar5 * fVar12) - fVar16 * fVar15;
		fVar4 = ((fVar3 * fVar12 - fVar4 * fVar15) - fVar16 * fVar17) - fVar5 * fVar18;
		UVar21.x = (fVar14 * fVar6 + fVar9 * fVar4 + fVar20 * fVar7) - fVar10 * fVar8;
		UVar21.y = (fVar9 * fVar8 + fVar10 * fVar4 + fVar20 * fVar6) - fVar14 * fVar7;
		UVar21.z = (fVar10 * fVar7 + fVar14 * fVar4 + fVar20 * fVar8) - fVar9 * fVar6;
		UVar21.w = ((fVar20 * fVar4 - fVar9 * fVar7) - fVar10 * fVar6) - fVar14 * fVar8;
		uVar11 = 0;
		UVar21 = UnityEngine_Quaternion.Inverse(UVar21);
		fVar5 = UVar21.w;
		fVar7 = UVar21.z;
		fVar16 = UVar21.y;
		fVar4 = UVar21.x;
		uVar19 = CONCAT44(uVar11,fVar5);
		if (fVar5 < 0.0) {
			fVar4 = -fVar4;
			fVar16 = -fVar16;
			fVar7 = -fVar7;
			uVar19 = (ulong)(uint)-fVar5;
		}
		fVar5 = (float)func_0x05699b90(fVar4,uVar19);
		fVar5 = (fVar5 + fVar5) * 57.29578;
		*jx = fVar5;
		if (fVar5 <= 180.0) {
			if (-180.0 <= fVar5) goto LAB_02bdc554;
			fVar3 = 360.0;
		}
		else {
			fVar3 = -360.0;
		}
		fVar5 = fVar5 + fVar3;
		*jx = fVar5;
		LAB_02bdc554:
		UVar21 = UnityEngine_Quaternion.AngleAxis(fVar5,UnityEngine_Vector3.rightVector);
		UVar21 = UnityEngine_Quaternion.Inverse(UVar21);
		fVar9 = UVar21.w;
		fVar8 = UVar21.z;
		fVar6 = UVar21.y;
		fVar5 = UVar21.x;
		fVar14 = (float)uVar19;
		fVar12 = (fVar7 * fVar5 + fVar14 * fVar6 + fVar16 * fVar9) - fVar4 * fVar8;
		fVar3 = (fVar4 * fVar6 + fVar14 * fVar8 + fVar7 * fVar9) - fVar16 * fVar5;
		fVar7 = ((fVar14 * fVar9 - fVar4 * fVar5) - fVar16 * fVar6) - fVar7 * fVar8;
		fVar16 = -fVar3;
		fVar4 = -fVar12;
		if (0.0 <= fVar7) {
			fVar16 = fVar3;
			fVar4 = fVar12;
		}
		fVar3 = SQRT(fVar4 * fVar4 + fVar16 * fVar16);
		fVar5 = -fVar7;
		if (0.0 <= fVar7) {
			fVar5 = fVar7;
		}
		fVar7 = (float)func_0x05699b90(fVar3,fVar5);
		*swing = (fVar7 + fVar7) * 57.29578;
		if (fVar3 <= 1e-07) {
			*ay = 1.0;
			*az = 0.0;
			*swing = 0.0;
		}
		else {
			*ay = fVar4 / fVar3;
			*az = fVar16 / fVar3;
		}
		return;
	}

	private static float SwingLimit(float ay, float az, float limY, float limZ)
	{
		float fVar1;
		float fVar2;

		if (limY <= 0.1) {
			limY = 0.1;
		}
		fVar1 = (float)func_0x05699b60(limY * 0.017453292 * 0.25);
		if (limZ <= 0.1) {
			limZ = 0.1;
		}
		fVar2 = (float)func_0x05699b60(limZ * 0.017453292 * 0.25);
		fVar1 = SQRT((ay / fVar1) * (ay / fVar1) + (az / fVar2) * (az / fVar2));
		if (fVar1 <= 1e-06) {
			fVar1 = 1e-06;
		}
		fVar1 = (float)func_0x05699be0(1.0 / fVar1);
		return fVar1 * 4.0 * 57.29578;
	}

	private float Excess(int i, Quaternion parentRot, Quaternion childRot)
	{
		float ay;
		long lVar1;
		Wardraft_Combat_CorpseView_c *method_00;
		MethodInfo *in_x7;
		uint uVar2;
		long lVar3;
		float *pfVar4;
		Wardraft_Combat_CorpseView_Part_array *pWVar5;
		float fVar6;
		float fVar7;
		float limZ;
		float limY;
		float fVar8;
		UnityEngine_Quaternion_o UStack_80;
		float afStack_70 [4];

		afStack_70[0] = 0.0;
		afStack_70[1] = 0.0;
		afStack_70[2] = 0.0;
		afStack_70[3] = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_80.z = 0.0;
		UStack_80.w = 0.0;
		Wardraft_Combat_CorpseView.Angles(this,i,parentRot,childRot,afStack_70 + 3,afStack_70 + 2,afStack_70 + 1,afStack_70, &UStack_80,in_x7);
		pWVar5 = this.parts;
		if (pWVar5 != null) {
			if ((uint)i < (uint)pWVar5.Length) {
				lVar1 = func_0x02600adc(float___TypeInfo,3);
				if (lVar1 == 0) goto LAB_02bdc924;
				uVar2 = (uint)*(ulong *)(lVar1 + 0x18);
				if (1 < uVar2) {
					fVar6 = pWVar5[i].lowX - afStack_70[3];
					*(float *)(lVar1 + 0x24) = fVar6;
					if (uVar2 != 2) {
						fVar8 = *(float *)(lVar1 + 0x20);
						*(float *)(lVar1 + 0x28) = afStack_70[3] - pWVar5[i].highX;
						if (1 < (int)uVar2) {
							if (fVar6 <= fVar8) {
								fVar6 = fVar8;
							}
							fVar8 = fVar6;
							lVar3 = (*(ulong *)(lVar1 + 0x18) & 0xffffffff) - 2;
							if (lVar3 != 0) {
								pfVar4 = (float *)(lVar1 + 0x28);
								do {
									fVar6 = *pfVar4;
									if (*pfVar4 <= fVar8) {
										fVar6 = fVar8;
									}
									fVar8 = fVar6;
									lVar3 = lVar3 + -1;
									pfVar4 = pfVar4 + 1;
								} while (lVar3 != 0);
							}
						}
						ay = afStack_70[1];
						fVar7 = afStack_70[2];
						fVar6 = afStack_70[0];
						limY = pWVar5[i].limY;
						limZ = pWVar5[i].limZ;
						method_00 = Wardraft_Combat_CorpseView_TypeInfo;
						if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						fVar6 = Wardraft_Combat_CorpseView.SwingLimit(ay,fVar6,limY,limZ,method_00);
						fVar7 = fVar7 - fVar6;
						if (fVar7 <= 0.0) {
							fVar7 = 0.0;
						}
						if (fVar8 <= fVar7) {
							fVar8 = fVar7;
						}
						return fVar8;
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_02bdc924:
		ThrowNullReferenceException();
	}

	private void ClampToLimits()
	{
		undefined8 *puVar1;
		uint uVar2;
		uint uVar3;
		undefined1 auVar4 [12];
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Combat_CorpseView_c *method_00;
		MethodInfo *in_x7;
		uint i;
		long lVar6;
		Wardraft_Combat_CorpseView_Part_array *pWVar7;
		float fVar8;
		float fVar10;
		float fVar11;
		float fVar13;
		float fVar14;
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
		float fVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Quaternion_o UVar29;
		UnityEngine_Quaternion_o UVar30;
		UnityEngine_Quaternion_o value;
		UnityEngine_Quaternion_o UStack_b0;
		float afStack_a0 [4];
		float fVar9;
		float fVar12;
		float fVar15;

		afStack_a0[0] = 0.0;
		afStack_a0[1] = 0.0;
		afStack_a0[2] = 0.0;
		afStack_a0[3] = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.w = 0.0;
		pWVar7 = this.parts;
		if (pWVar7 != null) {
			lVar6 = 0x98;
			i = 1;
			do {
				uVar2 = (uint)pWVar7.Length;
				if ((int)uVar2 <= (int)i) {
					return;
				}
				pUVar5 = pWVar7[(int)uVar3].bone;
				if (pUVar5 == null) break;
				UVar29 = UnityEngine_Transform.get_rotation(pUVar5);
				fVar15 = UVar29.w;
				fVar12 = UVar29.z;
				fVar9 = UVar29.y;
				fVar21 = UVar29.x;
				pUVar5 = *(UnityEngine_Transform_o **)((long)pWVar7.m_Items + lVar6 + -0x20);
				if (pUVar5 == null) break;
				UVar30 = UnityEngine_Transform.get_rotation(pUVar5);
				Wardraft_Combat_CorpseView.Angles(this,i,UVar29,UVar30,afStack_a0 + 3,afStack_a0 + 2,afStack_a0 + 1,afStack_a0, &UStack_b0,in_x7);
				fVar8 = *(float *)((long)&pWVar7[0].axis.z + lVar6);
				fVar10 = *(float *)((long)&pWVar7[0].secondary.x + lVar6);
				fVar17 = afStack_a0[3];
				fVar13 = fVar8 + 1.0;
				fVar16 = fVar10 + -1.0;
				fVar8 = (fVar8 + fVar10) * 0.5;
				fVar14 = afStack_a0[0];
				fVar19 = afStack_a0[1];
				fVar10 = fVar8;
				if (fVar13 <= fVar16) {
					fVar10 = fVar16;
				}
				fVar25 = *(float *)((long)&pWVar7[0].secondary.y + lVar6);
				fVar24 = *(float *)((long)&pWVar7[0].secondary.z + lVar6);
				if (fVar13 <= fVar16) {
					fVar8 = fVar13;
				}
				if (afStack_a0[3] <= fVar10) {
					fVar10 = afStack_a0[3];
				}
				if (afStack_a0[3] < fVar8) {
					fVar10 = fVar8;
				}
				method_00 = Wardraft_Combat_CorpseView_TypeInfo;
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				fVar8 = Wardraft_Combat_CorpseView.SwingLimit(fVar19,fVar14,fVar25,fVar24,method_00);
				fVar8 = fVar8 + -1.0;
				if (fVar8 <= 0.0) {
					fVar8 = 0.0;
				}
				fVar13 = afStack_a0[2];
				if (fVar8 <= afStack_a0[2]) {
					fVar13 = fVar8;
				}
				if ((0.001 <= ABS(fVar10 - fVar17)) || (0.001 <= ABS(fVar13 - afStack_a0[2]))) {
					auVar4._4_4_ = fVar14;
					auVar4._0_4_ = fVar19;
					auVar4._8_4_ = 0;
					UVar29 = UnityEngine_Quaternion.AngleAxis(fVar13,(UnityEngine_Vector3_o)(auVar4 << 0x20));
					fVar17 = UVar29.w;
					fVar19 = UVar29.z;
					fVar14 = UVar29.y;
					fVar8 = UVar29.x;
					UVar29 = UnityEngine_Quaternion.AngleAxis(fVar10,UnityEngine_Vector3.rightVector);
					fVar24 = UStack_b0.w;
					fVar16 = UStack_b0.z;
					fVar13 = UStack_b0.y;
					fVar10 = UStack_b0.x;
					fVar18 = UVar29.w;
					fVar26 = UVar29.z;
					fVar11 = UVar29.y;
					fVar25 = UVar29.x;
					UVar29.y = UStack_b0.y;
					UVar29.x = UStack_b0.x;
					UVar29.z = UStack_b0.z;
					UVar29.w = UStack_b0.w;
					UVar30.x = (fVar14 * fVar26 + fVar17 * fVar25 + fVar8 * fVar18) - fVar19 * fVar11;
					UVar30.y = (fVar19 * fVar25 + fVar17 * fVar11 + fVar14 * fVar18) - fVar8 * fVar26;
					UVar30.z = (fVar8 * fVar11 + fVar17 * fVar26 + fVar19 * fVar18) - fVar14 * fVar25;
					UVar30.w = ((fVar17 * fVar18 - fVar8 * fVar25) - fVar14 * fVar11) - fVar19 * fVar26;
					UVar30 = UnityEngine_Quaternion.Inverse(UVar30);
					fVar26 = UVar30.w;
					fVar25 = UVar30.z;
					fVar19 = UVar30.y;
					fVar8 = UVar30.x;
					UVar29 = UnityEngine_Quaternion.Inverse(UVar29);
					fVar18 = UVar29.w;
					fVar11 = UVar29.z;
					fVar17 = UVar29.y;
					fVar14 = UVar29.x;
					puVar1 = (undefined8 *)((long)pWVar7.m_Items + lVar6 + -0x20);
					if (*puVar1 == null) break;
					fVar20 = (fVar13 * fVar25 + fVar24 * fVar8 + fVar10 * fVar26) - fVar16 * fVar19;
					fVar22 = (fVar16 * fVar8 + fVar24 * fVar19 + fVar13 * fVar26) - fVar10 * fVar25;
					fVar23 = (fVar10 * fVar19 + fVar24 * fVar25 + fVar16 * fVar26) - fVar13 * fVar8;
					fVar8 = ((fVar24 * fVar26 - fVar10 * fVar8) - fVar13 * fVar19) - fVar16 * fVar25;
					fVar25 = *(float *)(puVar1 + 8);
					fVar26 = *(float *)((long)puVar1 + 0x44);
					fVar27 = *(float *)(puVar1 + 9);
					fVar28 = *(float *)((long)puVar1 + 0x4c);
					fVar13 = (fVar11 * fVar22 + fVar14 * fVar8 + fVar18 * fVar20) - fVar17 * fVar23;
					fVar16 = (fVar14 * fVar23 + fVar17 * fVar8 + fVar18 * fVar22) - fVar11 * fVar20;
					fVar24 = (fVar17 * fVar20 + fVar11 * fVar8 + fVar18 * fVar23) - fVar14 * fVar22;
					fVar8 = ((fVar18 * fVar8 - fVar14 * fVar20) - fVar17 * fVar22) - fVar11 * fVar23;
					fVar10 = (fVar9 * fVar27 + fVar15 * fVar25 + fVar21 * fVar28) - fVar12 * fVar26;
					fVar14 = (fVar12 * fVar25 + fVar15 * fVar26 + fVar9 * fVar28) - fVar21 * fVar27;
					fVar19 = (fVar21 * fVar26 + fVar15 * fVar27 + fVar12 * fVar28) - fVar9 * fVar25;
					fVar21 = ((fVar15 * fVar28 - fVar21 * fVar25) - fVar9 * fVar26) - fVar12 * fVar27;
					value.w = ((fVar8 * fVar21 - fVar13 * fVar10) - fVar16 * fVar14) - fVar24 * fVar19;
					value.z = (fVar16 * fVar10 + fVar24 * fVar21 + fVar8 * fVar19) - fVar13 * fVar14;
					value.y = (fVar13 * fVar19 + fVar16 * fVar21 + fVar8 * fVar14) - fVar24 * fVar10;
					value.x = (fVar24 * fVar14 + fVar13 * fVar21 + fVar8 * fVar10) - fVar16 * fVar19;
					UnityEngine_Transform.set_rotation(*puVar1,value);
				}
				pWVar7 = this.parts;
				i = i + 1;
				lVar6 = lVar6 + 0x78;
			} while (pWVar7 != null);
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(CorpseView.<PostStep>d__83))]
	private IEnumerator PostStep()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Combat_CorpseView_<PostStep>d__83_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public int get_Projections()
	{
		return this.projections;
	}

	private void ProjectLimits()
	{
		uint uVar1;
		uint uVar2;
		undefined1 auVar3 [12];
		undefined8 uVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		bool bVar8;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_CorpseView_c *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *in_x7;
		uint i;
		Wardraft_Combat_CorpseView_Part_array *pWVar9;
		int *piVar10;
		long lVar11;
		ulong uVar12;
		UnityEngine_Rigidbody_o *__this_01;
		ulong uVar13;
		UnityEngine_Rigidbody_o *pUVar14;
		Wardraft_Combat_CorpseView_Part_array *pWVar15;
		long lVar16;
		UnityEngine_Rigidbody_o **ppUVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		UnityEngine_Vector3_o UVar45;
		UnityEngine_Vector3_o UVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Quaternion_o UVar48;
		UnityEngine_Quaternion_o UVar49;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Quaternion_o value_02;
		UnityEngine_Vector3_o point;
		UnityEngine_Quaternion_o UStack_c0;
		float afStack_b0 [2];
		float fStack_a8;
		float fStack_a4;
		float fVar28;

		afStack_b0[0] = 0.0;
		afStack_b0[1] = 0.0;
		_fStack_a8 = 0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.w = 0.0;
		pWVar15 = this.parts;
		if (pWVar15 != null) {
			lVar16 = 0xa0;
			i = 1;
			do {
				uVar2 = (uint)pWVar15.Length;
				if ((int)uVar2 <= (int)i) {
					return;
				}
				uVar12 = (ulong)(int)i;
				if (uVar2 <= i) {
		LAB_02bdd868:
					ThrowIndexOutOfRangeException();
				}
				piVar10 = &pWVar15[uVar12].parent;
				uVar1 = *piVar10;
				if (uVar2 <= uVar1) goto LAB_02bdd868;
				__this_01 = pWVar15[(int)uVar1].body;
				if (__this_01 == null) break;
				UVar45 = UnityEngine_Rigidbody.get_position(__this_01);
				UVar48 = UnityEngine_Rigidbody.get_rotation(__this_01);
				pWVar9 = this.parts;
				if (pWVar9 == null) break;
				uVar2 = *piVar10;
				if ((uint)pWVar9.Length <= uVar2) goto LAB_02bdd868;
				__this_00 = pWVar9[(int)uVar2].bone;
				if (__this_00 == null) break;
				fVar18 = pWVar15[uVar12].connectedAnchor.z;
				fVar39 = pWVar15[uVar12].connectedAnchor.x;
				fVar33 = pWVar15[uVar12].connectedAnchor.y;
				UVar46 = UnityEngine_Transform.get_lossyScale(__this_00);
				UVar47.x = fVar39 * UVar46.x;
				UVar47.y = fVar33 * UVar46.y;
				UVar47.z = fVar18 * UVar46.z;
				UVar46 = UnityEngine_Quaternion.op_Multiply(UVar48,UVar47);
				ppUVar17 = &pWVar15[uVar12].body;
				if (*ppUVar17 == null) break;
				UVar47 = UnityEngine_Rigidbody.get_position(*ppUVar17);
				fVar18 = (UVar45.x + UVar46.x) - UVar47.x;
				fVar33 = (UVar45.y + UVar46.y) - UVar47.y;
				fVar39 = (UVar45.z + UVar46.z) - UVar47.z;
				if (4.0000004e-06 < fVar39 * fVar39 + fVar18 * fVar18 + fVar33 * fVar33) {
					pWVar9 = this.parts;
					if (pWVar9 == null) break;
					lVar11 = 0;
					uVar13 = uVar12;
					while ((long)uVar13 < (long)(int)pWVar9.Length) {
						if (lVar11 == 0) {
		LAB_02bdd09c:
							if ((uint)pWVar9.Length <= uVar13) goto LAB_02bdd868;
							pUVar14 = *(UnityEngine_Rigidbody_o **)((long)pWVar9.m_Items + lVar11 + lVar16 + -0x20);
							if (pUVar14 == null) goto LAB_02bdd834;
							UVar45 = UnityEngine_Rigidbody.get_position(pUVar14);
							UVar46.x = fVar18 + UVar45.x;
							UVar46.y = fVar33 + UVar45.y;
							UVar46.z = fVar39 + UVar45.z;
							UnityEngine_Rigidbody.set_position(pUVar14,UVar46);
						}
						else {
							bVar8 = Wardraft_Combat_CorpseView.IsBelow(this,(int)uVar13,i,in_x3);
							if (bVar8) {
								pWVar9 = this.parts;
								if (pWVar9 != null) goto LAB_02bdd09c;
								goto LAB_02bdd834;
							}
						}
						pWVar9 = this.parts;
						uVar13 = uVar13 + 1;
						lVar11 = lVar11 + 0x78;
						if (pWVar9 == null) goto LAB_02bdd834;
					}
				}
				UVar48 = UnityEngine_Rigidbody.get_rotation(__this_01);
				fVar31 = UVar48.w;
				fVar39 = UVar48.z;
				fVar33 = UVar48.y;
				fVar18 = UVar48.x;
				if (*ppUVar17 == null) break;
				UVar49 = UnityEngine_Rigidbody.get_rotation(*ppUVar17);
				method_01 = &fStack_a4;
				in_x3 = &fStack_a8;
				Wardraft_Combat_CorpseView.Angles(this,i,UVar48,UVar49,(float *)method_01,(float *)in_x3,afStack_b0 + 1,afStack_b0, &UStack_c0,in_x7);
				fVar19 = pWVar15[uVar12].lowX;
				fVar21 = pWVar15[uVar12].highX;
				fVar30 = fStack_a4;
				if (fVar21 <= fVar19) {
					fVar19 = fVar21;
				}
				if (fStack_a4 <= fVar21) {
					fVar21 = fStack_a4;
				}
				if (fStack_a4 < fVar19) {
					fVar21 = fVar19;
				}
				fVar19 = 0.0;
				if (pWVar15[uVar12].kind != 3) {
					fVar19 = afStack_b0[0];
					fVar23 = afStack_b0[1];
					fVar35 = pWVar15[uVar12].limY;
					fVar34 = pWVar15[uVar12].limZ;
					method_00 = Wardraft_Combat_CorpseView_TypeInfo;
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					fVar19 = Wardraft_Combat_CorpseView.SwingLimit(fVar23,fVar19,fVar35,fVar34,method_00);
				}
				fVar23 = fStack_a8;
				if (fVar19 <= fStack_a8) {
					fVar23 = fVar19;
				}
				if ((1.0 <= ABS(fVar30 - fVar21)) || (1.0 <= fStack_a8 - fVar23)) {
					auVar3._4_4_ = afStack_b0[0];
					auVar3._0_4_ = afStack_b0[1];
					auVar3._8_4_ = 0;
					UVar48 = UnityEngine_Quaternion.AngleAxis(fVar23,(UnityEngine_Vector3_o)(auVar3 << 0x20));
					fVar34 = UVar48.w;
					fVar23 = UVar48.z;
					fVar19 = UVar48.y;
					fVar30 = UVar48.x;
					UVar48 = UnityEngine_Quaternion.AngleAxis(fVar21,UnityEngine_Vector3.rightVector);
					uVar6 = UStack_c0._8_8_;
					uVar4 = UStack_c0._0_8_;
					fVar26 = UVar48.w;
					fVar44 = UVar48.z;
					fVar22 = UVar48.y;
					fVar20 = UVar48.x;
					fVar41 = UStack_c0.z;
					fVar42 = UStack_c0.w;
					fVar21 = UStack_c0.x;
					fVar35 = UStack_c0.y;
					fVar37 = pWVar15[uVar12].refRel.x;
					fVar40 = pWVar15[uVar12].refRel.y;
					fVar36 = pWVar15[uVar12].refRel.z;
					fVar38 = pWVar15[uVar12].refRel.w;
					UVar48.x = (fVar19 * fVar44 + fVar34 * fVar20 + fVar30 * fVar26) - fVar23 * fVar22;
					UVar48.y = (fVar23 * fVar20 + fVar34 * fVar22 + fVar19 * fVar26) - fVar30 * fVar44;
					UVar48.w = ((fVar34 * fVar26 - fVar30 * fVar20) - fVar19 * fVar22) - fVar23 * fVar44;
					UVar48.z = (fVar30 * fVar22 + fVar34 * fVar44 + fVar23 * fVar26) - fVar19 * fVar20;
					UVar48 = UnityEngine_Quaternion.Inverse(UVar48);
					uVar7 = UStack_c0._8_8_;
					uVar5 = UStack_c0._0_8_;
					fVar27 = UVar48.w;
					fVar44 = UVar48.z;
					fVar34 = UVar48.y;
					fVar30 = UVar48.x;
					UStack_c0.z = (float)uVar6;
					UStack_c0.w = SUB84(uVar6,4);
					rotation.z = UStack_c0.z;
					rotation.w = UStack_c0.w;
					UStack_c0.x = (float)uVar4;
					UStack_c0.y = SUB84(uVar4,4);
					rotation.x = UStack_c0.x;
					rotation.y = UStack_c0.y;
					UStack_c0._0_8_ = uVar5;
					UStack_c0._8_8_ = uVar7;
					UVar48 = UnityEngine_Quaternion.Inverse(rotation);
					fVar28 = UVar48.w;
					fVar26 = UVar48.z;
					fVar20 = UVar48.y;
					fVar19 = UVar48.x;
					UVar48 = UnityEngine_Quaternion.Inverse(UVar49);
					fVar29 = UVar48.w;
					fVar24 = UVar48.z;
					fVar22 = UVar48.y;
					fVar23 = UVar48.x;
					if (*ppUVar17 == null) break;
					fVar32 = (fVar21 * fVar34 + fVar42 * fVar44 + fVar41 * fVar27) - fVar35 * fVar30;
					fVar43 = (fVar35 * fVar44 + fVar42 * fVar30 + fVar21 * fVar27) - fVar41 * fVar34;
					fVar25 = (fVar41 * fVar30 + fVar42 * fVar34 + fVar35 * fVar27) - fVar21 * fVar44;
					fVar21 = ((fVar42 * fVar27 - fVar21 * fVar30) - fVar35 * fVar34) - fVar41 * fVar44;
					fVar30 = (fVar33 * fVar36 + fVar31 * fVar37 + fVar18 * fVar38) - fVar39 * fVar40;
					fVar41 = (fVar18 * fVar40 + fVar31 * fVar36 + fVar39 * fVar38) - fVar33 * fVar37;
					fVar42 = ((fVar31 * fVar38 - fVar18 * fVar37) - fVar33 * fVar40) - fVar39 * fVar36;
					fVar35 = (fVar39 * fVar37 + fVar31 * fVar40 + fVar33 * fVar38) - fVar18 * fVar36;
					fVar33 = (fVar26 * fVar25 + fVar19 * fVar21 + fVar28 * fVar43) - fVar20 * fVar32;
					fVar34 = (fVar19 * fVar32 + fVar20 * fVar21 + fVar28 * fVar25) - fVar26 * fVar43;
					fVar44 = (fVar20 * fVar43 + fVar26 * fVar21 + fVar28 * fVar32) - fVar19 * fVar25;
					fVar18 = ((fVar28 * fVar21 - fVar19 * fVar43) - fVar20 * fVar25) - fVar26 * fVar32;
					fVar39 = (fVar35 * fVar44 + fVar42 * fVar33 + fVar30 * fVar18) - fVar41 * fVar34;
					fVar31 = (fVar41 * fVar33 + fVar42 * fVar34 + fVar35 * fVar18) - fVar30 * fVar44;
					fVar21 = (fVar30 * fVar34 + fVar42 * fVar44 + fVar41 * fVar18) - fVar35 * fVar33;
					fVar18 = ((fVar42 * fVar18 - fVar30 * fVar33) - fVar35 * fVar34) - fVar41 * fVar44;
					fVar33 = (fVar24 * fVar31 + fVar23 * fVar18 + fVar29 * fVar39) - fVar22 * fVar21;
					fVar30 = (fVar23 * fVar21 + fVar22 * fVar18 + fVar29 * fVar31) - fVar24 * fVar39;
					fVar19 = (fVar22 * fVar39 + fVar24 * fVar18 + fVar29 * fVar21) - fVar23 * fVar31;
					fVar18 = ((fVar29 * fVar18 - fVar23 * fVar39) - fVar22 * fVar31) - fVar24 * fVar21;
					UVar45 = UnityEngine_Rigidbody.get_position(*ppUVar17);
					UVar49.y = fVar30;
					UVar49.x = fVar33;
					UVar49.w = fVar18;
					UVar49.z = fVar19;
					bVar8 = Wardraft_Combat_CorpseView.TurnGoesIntoWorld(this,i,UVar45,UVar49,method_01);
					if (bVar8) {
						this.blockedByWorld = this.blockedByWorld + 1;
					}
					pWVar15 = this.parts;
					this.projections = this.projections + 1;
					if (pWVar15 == null) break;
					lVar11 = 0;
					while ((long)uVar12 < (long)(int)pWVar15.Length) {
						if (lVar11 == 0) {
		LAB_02bdd678:
							if ((uint)pWVar15.Length <= uVar12) goto LAB_02bdd868;
							pUVar14 = *(UnityEngine_Rigidbody_o **) ((long)pWVar15.m_Items + lVar11 + lVar16 + -0x20);
							if (pUVar14 == null) goto LAB_02bdd834;
							UVar46 = UnityEngine_Rigidbody.get_position(pUVar14);
							point.x = UVar46.x - UVar45.x;
							point.y = UVar46.y - UVar45.y;
							point.z = UVar46.z - UVar45.z;
							rotation_00.y = fVar30;
							rotation_00.x = fVar33;
							rotation_00.w = fVar18;
							rotation_00.z = fVar19;
							UVar46 = UnityEngine_Quaternion.op_Multiply(rotation_00,point);
							value.x = UVar45.x + UVar46.x;
							value.y = UVar45.y + UVar46.y;
							value.z = UVar45.z + UVar46.z;
							UnityEngine_Rigidbody.set_position(pUVar14,value);
							UVar48 = UnityEngine_Rigidbody.get_rotation(pUVar14);
							fVar23 = UVar48.w;
							fVar21 = UVar48.z;
							fVar31 = UVar48.y;
							fVar39 = UVar48.x;
							value_02.x = (fVar30 * fVar21 + fVar18 * fVar39 + fVar33 * fVar23) - fVar19 * fVar31;
							value_02.y = (fVar19 * fVar39 + fVar18 * fVar31 + fVar30 * fVar23) - fVar33 * fVar21;
							value_02.z = (fVar33 * fVar31 + fVar18 * fVar21 + fVar19 * fVar23) - fVar30 * fVar39;
							value_02.w = ((fVar18 * fVar23 - fVar33 * fVar39) - fVar30 * fVar31) - fVar19 * fVar21;
							UnityEngine_Rigidbody.set_rotation(pUVar14,value_02);
							if (lVar11 == 0) {
								UVar46 = UnityEngine_Rigidbody.get_worldCenterOfMass(pUVar14);
								UVar46 = UnityEngine_Rigidbody.GetPointVelocity(__this_01,UVar46);
								UVar47 = UnityEngine_Rigidbody.get_velocity(pUVar14);
								value_00.x = UVar46.x + (UVar47.x - UVar46.x) * 0.4;
								value_00.y = UVar46.y + (UVar47.y - UVar46.y) * 0.4;
								value_00.z = UVar46.z + (UVar47.z - UVar46.z) * 0.4;
								UnityEngine_Rigidbody.set_velocity(pUVar14,value_00);
								UVar46 = UnityEngine_Rigidbody.get_angularVelocity(__this_01);
								UVar47 = UnityEngine_Rigidbody.get_angularVelocity(pUVar14);
								value_01.x = UVar46.x + (UVar47.x - UVar46.x) * 0.4;
								value_01.y = UVar46.y + (UVar47.y - UVar46.y) * 0.4;
								value_01.z = UVar46.z + (UVar47.z - UVar46.z) * 0.4;
								UnityEngine_Rigidbody.set_angularVelocity(pUVar14,value_01);
							}
						}
						else {
							bVar8 = Wardraft_Combat_CorpseView.IsBelow(this,(int)uVar12,i,in_x3);
							if (bVar8) {
								pWVar15 = this.parts;
								if (pWVar15 != null) goto LAB_02bdd678;
								goto LAB_02bdd834;
							}
						}
						pWVar15 = this.parts;
						uVar12 = uVar12 + 1;
						lVar11 = lVar11 + 0x78;
						if (pWVar15 == null) goto LAB_02bdd834;
					}
				}
				else {
					pWVar15 = this.parts;
				}
				i = i + 1;
				lVar16 = lVar16 + 0x78;
			} while (pWVar15 != null);
		}
		LAB_02bdd834:
		ThrowNullReferenceException();
	}

	public int get_Lifts()
	{
		return this.lifts;
	}

	private void KeepOutOfWorld()
	{
		MethodInfo *in_x3;
		uint uVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		ulonglong uVar3;
		UnityEngine_Rigidbody_o *pUVar4;
		Wardraft_Combat_CorpseView_Part_array *pWVar5;
		UnityEngine_Collider_o *col;
		int iVar6;
		long lVar7;
		uint uVar8;
		UnityEngine_Rigidbody_o **ppUVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o rot;
		UnityEngine_Vector3_o UStack_a0;

		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		iVar6 = 0;
		while( true ) {
			pWVar5 = this.parts;
			if (pWVar5 == null) break;
			lVar7 = 0;
			uVar8 = 0;
			fVar11 = 0.0;
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar13 = (pUVar2.upVector).y;
			fVar14 = (pUVar2.upVector).z;
			fVar12 = (pUVar2.upVector).x;
			while( true ) {
				uVar3 = pWVar5.Length;
				uVar1 = (uint)uVar3;
				if ((int)uVar1 <= (int)uVar8) break;
				if (uVar1 <= uVar8) goto LAB_02bdddc4;
				pUVar4 = *(UnityEngine_Rigidbody_o **)((long)&pWVar5[0].body + lVar7);
				if (pUVar4 == null) goto LAB_02bdddc0;
				col = *(UnityEngine_Collider_o **)((long)&pWVar5[0].collider + lVar7);
				UVar15 = UnityEngine_Rigidbody.get_position(pUVar4);
				rot = UnityEngine_Rigidbody.get_rotation(pUVar4);
				fVar10 = Wardraft_Combat_CorpseView.WorldDepth(this,col,UVar15,rot,&UStack_a0,in_x3);
				if (fVar11 < fVar10) {
					fVar11 = fVar10;
					fVar13 = UStack_a0.y;
					fVar14 = UStack_a0.z;
					fVar12 = UStack_a0.x;
				}
				pWVar5 = this.parts;
				uVar8 = uVar8 + 1;
				lVar7 = lVar7 + 0x78;
				if (pWVar5 == null) goto LAB_02bdddc0;
			}
			if (fVar11 <= 0.015) {
				return;
			}
			this.lifts = this.lifts + 1;
			if (0 < (int)uVar1) {
				uVar8 = 0;
				ppUVar9 = &pWVar5[0].body;
				fVar11 = fVar11 + -0.003;
				do {
					if ((uint)uVar3 <= uVar8) {
		LAB_02bdddc4:
						ThrowIndexOutOfRangeException();
					}
					pUVar4 = *ppUVar9;
					if (pUVar4 == null) goto LAB_02bdddc0;
					UVar15 = UnityEngine_Rigidbody.get_position(pUVar4);
					value.x = fVar12 * fVar11 + UVar15.x;
					value.y = fVar13 * fVar11 + UVar15.y;
					value.z = fVar14 * fVar11 + UVar15.z;
					UnityEngine_Rigidbody.set_position(pUVar4,value);
					UVar15 = UnityEngine_Rigidbody.get_velocity(pUVar4);
					fVar10 = fVar14 * UVar15.z + fVar12 * UVar15.x + fVar13 * UVar15.y;
					if (fVar10 < 0.0) {
						UVar15 = UnityEngine_Rigidbody.get_velocity(pUVar4);
						value_00.x = UVar15.x - fVar12 * fVar10;
						value_00.y = UVar15.y - fVar13 * fVar10;
						value_00.z = UVar15.z - fVar14 * fVar10;
						UnityEngine_Rigidbody.set_velocity(pUVar4,value_00);
					}
					uVar1 = (uint)pWVar5.Length;
					uVar3 = (ulonglong)uVar1;
					uVar8 = uVar8 + 1;
					ppUVar9 = ppUVar9 + 0xf;
				} while ((int)uVar8 < (int)uVar1);
			}
			iVar6 = iVar6 + 1;
			if (iVar6 == 3) {
				return;
			}
		}
		LAB_02bdddc0:
		ThrowNullReferenceException();
	}

	public int get_ProjectionsBlockedByWorld()
	{
		return this.blockedByWorld;
	}

	private bool TurnGoesIntoWorld(int i, Vector3 pivot, Quaternion delta)
	{
		bool bVar1;
		MethodInfo *in_x3;
		Wardraft_Combat_CorpseView_Part_array *pWVar2;
		UnityEngine_Rigidbody_o *__this_00;
		UnityEngine_Collider_o *pUVar3;
		long lVar4;
		long lVar5;
		long lVar6;
		uint uVar7;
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
		UnityEngine_Vector3_o pos;
		UnityEngine_Quaternion_o UVar18;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o UStack_b0;

		fVar16 = delta.w;
		fVar15 = delta.z;
		fVar14 = delta.y;
		fVar12 = delta.x;
		pWVar2 = this.parts;
		if (pWVar2 != null) {
			lVar4 = 0;
			lVar5 = (long)i * 0x78;
			do {
				lVar6 = (long)(int)pWVar2.Length;
				if (lVar6 <= i + lVar4) goto LAB_02bddb2c;
				if (lVar4 == 0) {
		LAB_02bdd97c:
					uVar7 = i + (int)lVar4;
					if ((uint)pWVar2.Length <= uVar7) {
		LAB_02bddb64:
						ThrowIndexOutOfRangeException();
					}
					__this_00 = *(UnityEngine_Rigidbody_o **)((long)&pWVar2[0].body + lVar5);
					if (__this_00 == null) break;
					pUVar3 = *(UnityEngine_Collider_o **)((long)&pWVar2[0].collider + lVar5);
					UVar17 = UnityEngine_Rigidbody.get_position(__this_00);
					UVar18 = UnityEngine_Rigidbody.get_rotation(__this_00);
					UStack_b0.z = 0.0;
					UStack_b0.x = 0.0;
					UStack_b0.y = 0.0;
					fVar8 = Wardraft_Combat_CorpseView.WorldDepth(this,pUVar3,UVar17,UVar18,&UStack_b0,in_x3);
					pWVar2 = this.parts;
					if (pWVar2 == null) break;
					if ((uint)pWVar2.Length <= uVar7) goto LAB_02bddb64;
					pUVar3 = *(UnityEngine_Collider_o **)((long)&pWVar2[0].collider + lVar5);
					UVar17 = UnityEngine_Rigidbody.get_position(__this_00);
					point.x = UVar17.x - pivot.x;
					point.y = UVar17.y - pivot.y;
					point.z = UVar17.z - pivot.z;
					UVar17 = UnityEngine_Quaternion.op_Multiply(delta,point);
					UVar18 = UnityEngine_Rigidbody.get_rotation(__this_00);
					fVar13 = UVar18.w;
					fVar11 = UVar18.z;
					fVar10 = UVar18.y;
					fVar9 = UVar18.x;
					UVar18.x = (fVar14 * fVar11 + fVar16 * fVar9 + fVar12 * fVar13) - fVar15 * fVar10;
					UVar18.y = (fVar15 * fVar9 + fVar16 * fVar10 + fVar14 * fVar13) - fVar12 * fVar11;
					UVar18.z = (fVar12 * fVar10 + fVar16 * fVar11 + fVar15 * fVar13) - fVar14 * fVar9;
					UVar18.w = ((fVar16 * fVar13 - fVar12 * fVar9) - fVar14 * fVar10) - fVar15 * fVar11;
					UStack_b0.z = 0.0;
					UStack_b0.x = 0.0;
					UStack_b0.y = 0.0;
					pos.y = pivot.y + UVar17.y;
					pos.x = pivot.x + UVar17.x;
					pos.z = pivot.z + UVar17.z;
					fVar9 = Wardraft_Combat_CorpseView.WorldDepth(this,pUVar3,pos,UVar18,&UStack_b0,in_x3);
					if (fVar8 + 0.003 < fVar9) {
		LAB_02bddb2c:
						return i + lVar4 < lVar6;
					}
				}
				else {
					bVar1 = Wardraft_Combat_CorpseView.IsBelow(this,i + (int)lVar4,i,in_x3);
					if (bVar1) {
						pWVar2 = this.parts;
						if (pWVar2 != null) goto LAB_02bdd97c;
						break;
					}
				}
				pWVar2 = this.parts;
				lVar4 = lVar4 + 1;
				lVar5 = lVar5 + 0x78;
			} while (pWVar2 != null);
		}
		ThrowNullReferenceException();
	}

	private float WorldDepth(Collider col, Vector3 pos, Quaternion rot)
	{
		MethodInfo *in_x3;
		float fVar1;
		UnityEngine_Vector3_o UStack_20;

		UStack_20.z = 0.0;
		UStack_20.x = 0.0;
		UStack_20.y = 0.0;
		fVar1 = Wardraft_Combat_CorpseView.WorldDepth(this,col,pos,rot,&UStack_20,in_x3);
		return fVar1;
	}

	private float WorldDepth(Collider col, Vector3 pos, Quaternion rot, out Vector3 way)
	{
		undefined8 *puVar1;
		UnityEngine_SphereCollider_o *__this_00;
		byte bVar2;
		byte bVar3;
		bool bVar4;
		int iVar5;
		uint uVar6;
		UnityEngine_Transform_o *pUVar7;
		long lVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		UnityEngine_Collider_c *pUVar10;
		long lVar11;
		UnityEngine_Vector3_o *pUVar12;
		float *pfVar13;
		float *pfVar14;
		UnityEngine_Object_o *pUVar15;
		UnityEngine_Collider_array *pUVar16;
		ulong uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o point0;
		UnityEngine_Vector3_o worldPosition;
		UnityEngine_Vector3_o worldPosition_00;
		UnityEngine_Quaternion_o rotationB;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o point1;
		float fStack_b4;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		fStack_b4 = 0.0;
		pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar27 = (pUVar9.upVector).y;
		fVar23 = (pUVar9.upVector).z;
		way.x = (pUVar9.upVector).x;
		way.y = fVar27;
		way.z = fVar23;
		if ((col != null) && (pUVar7 = UnityEngine_Component.get_transform(col), pUVar7 != null)) {
			UVar29 = UnityEngine_Transform.get_lossyScale(pUVar7);
			fVar28 = UVar29.z;
			fVar23 = UVar29.y;
			fVar27 = UVar29.x;
			pUVar10 = col.klass;
			bVar2 = (pUVar10._2).naturalAligment;
			bVar3 = (UnityEngine_CapsuleCollider_TypeInfo._2).naturalAligment;
			if ((bVar2 < bVar3) || ((pUVar10._2).typeHierarchy[(ulong)bVar3 - 1] != UnityEngine_CapsuleCollider_TypeInfo)) {
				bVar3 = (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment;
				if (bVar2 < bVar3) {
					return 0.0;
				}
				__this_00 = col;
				if ((pUVar10._2).typeHierarchy[(ulong)bVar3 - 1] != UnityEngine_SphereCollider_TypeInfo) {
					__this_00 = 0x0;
				}
				if (__this_00 == null) {
					return 0.0;
				}
				fVar18 = UnityEngine_SphereCollider.get_radius(__this_00);
				lVar8 = func_0x02600adc(float___TypeInfo,3);
				if (lVar8 != 0) {
					uVar6 = (uint)*(ulong *)(lVar8 + 0x18);
					if (uVar6 != 0) {
						fVar19 = ABS(fVar27);
						*(float *)(lVar8 + 0x20) = fVar19;
						if (uVar6 != 1) {
							fVar24 = ABS(fVar23);
							*(float *)(lVar8 + 0x24) = fVar24;
							if (2 < uVar6) {
								*(float *)(lVar8 + 0x28) = ABS(fVar28);
								if (1 < (int)uVar6) {
									if (fVar24 <= fVar19) {
										fVar24 = fVar19;
									}
									fVar19 = fVar24;
									lVar11 = (*(ulong *)(lVar8 + 0x18) & 0xffffffff) - 2;
									if (lVar11 != 0) {
										pfVar13 = (float *)(lVar8 + 0x28);
										do {
											fVar24 = *pfVar13;
											if (*pfVar13 <= fVar19) {
												fVar24 = fVar19;
											}
											fVar19 = fVar24;
											lVar11 = lVar11 + -1;
											pfVar13 = pfVar13 + 1;
										} while (lVar11 != 0);
									}
								}
								fVar18 = fVar18 * fVar19;
								UVar29 = UnityEngine_SphereCollider.get_center(__this_00);
								point.x = fVar27 * UVar29.x;
								point.y = fVar23 * UVar29.y;
								point.z = fVar28 * UVar29.z;
								UVar29 = UnityEngine_Quaternion.op_Multiply(rot,point);
								fVar19 = pos.x + UVar29.x;
								fVar24 = pos.y + UVar29.y;
								fVar25 = pos.z + UVar29.z;
								fVar27 = fVar24;
								fVar23 = fVar19;
								fVar28 = fVar25;
								goto LAB_02bde258;
							}
						}
					}
					goto LAB_02bde5a4;
				}
			}
			else {
				iVar5 = UnityEngine_CapsuleCollider.get_direction(col);
				if (iVar5 == 0) {
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar12 = &pUVar9.rightVector;
					pfVar13 = &(pUVar9.rightVector).y;
					pfVar14 = &(pUVar9.rightVector).z;
				}
				else {
					iVar5 = UnityEngine_CapsuleCollider.get_direction(col);
					if (iVar5 == 1) {
						pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar12 = &pUVar9.upVector;
						pfVar13 = &(pUVar9.upVector).y;
						pfVar14 = &(pUVar9.upVector).z;
					}
					else {
						pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar12 = &pUVar9.forwardVector;
						pfVar13 = &(pUVar9.forwardVector).y;
						pfVar14 = &(pUVar9.forwardVector).z;
					}
				}
				fVar22 = pUVar12.x;
				fVar26 = *pfVar14;
				fVar21 = *pfVar13;
				lVar8 = func_0x02600adc(float___TypeInfo,3);
				if (lVar8 != 0) {
					uVar6 = (uint)*(ulong *)(lVar8 + 0x18);
					if (uVar6 != 0) {
						fVar19 = ABS(fVar27);
						*(float *)(lVar8 + 0x20) = fVar19;
						if (uVar6 != 1) {
							fVar18 = ABS(fVar23);
							*(float *)(lVar8 + 0x24) = fVar18;
							if (2 < uVar6) {
								*(float *)(lVar8 + 0x28) = ABS(fVar28);
								if (1 < (int)uVar6) {
									if (fVar18 <= fVar19) {
										fVar18 = fVar19;
									}
									fVar19 = fVar18;
									lVar11 = (*(ulong *)(lVar8 + 0x18) & 0xffffffff) - 2;
									if (lVar11 != 0) {
										pfVar13 = (float *)(lVar8 + 0x28);
										do {
											fVar18 = *pfVar13;
											if (*pfVar13 <= fVar19) {
												fVar18 = fVar19;
											}
											fVar19 = fVar18;
											lVar11 = lVar11 + -1;
											pfVar13 = pfVar13 + 1;
										} while (lVar11 != 0);
									}
								}
								fVar18 = UnityEngine_CapsuleCollider.get_radius(col);
								fVar18 = fVar19 * fVar18;
								fVar24 = UnityEngine_CapsuleCollider.get_height(col);
								fVar20 = fVar19 * fVar24 * 0.5 - fVar18;
								if (fVar20 <= 0.0) {
									fVar20 = 0.0;
								}
								UVar29 = UnityEngine_CapsuleCollider.get_center(col);
								point_00.x = fVar27 * UVar29.x;
								point_00.y = fVar23 * UVar29.y;
								point_00.z = fVar28 * UVar29.z;
								UVar29 = UnityEngine_Quaternion.op_Multiply(rot,point_00);
								fVar19 = pos.x + UVar29.x;
								fVar24 = pos.y + UVar29.y;
								fVar25 = pos.z + UVar29.z;
								UVar29.y = fVar21;
								UVar29.x = fVar22;
								UVar29.z = fVar26;
								UVar29 = UnityEngine_Quaternion.op_Multiply(rot,UVar29);
								fVar26 = UVar29.x * fVar20;
								fVar21 = UVar29.y * fVar20;
								fVar20 = UVar29.z * fVar20;
								fVar23 = fVar19 - fVar26;
								fVar27 = fVar24 - fVar21;
								fVar28 = fVar25 - fVar20;
								fVar19 = fVar19 + fVar26;
								fVar24 = fVar24 + fVar21;
								fVar25 = fVar25 + fVar20;
		LAB_02bde258:
								if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar5 = this.worldMask;
								pUVar16 = Wardraft_Combat_CorpseView.worldHits;
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								point0.y = fVar27;
								point0.x = fVar23;
								point0.z = fVar28;
								point1.y = fVar24;
								point1.x = fVar19;
								point1.z = fVar25;
								uVar6 = UnityEngine_Physics.OverlapCapsuleNonAlloc(point0,point1,fVar18,pUVar16,iVar5,1);
								if ((int)uVar6 < 1) {
									fVar26 = 0.0;
								}
								else {
									uVar17 = 0;
									fVar26 = 0.0;
									lVar8 = 0x20;
									do {
										if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar16 = Wardraft_Combat_CorpseView.worldHits;
										if (pUVar16 == null) goto LAB_02bde5a0;
										if ((uint)pUVar16.Length <= uVar17) goto LAB_02bde5a4;
										puVar1 = (undefined8 *)((long)pUVar16.m_Items + lVar8 + -0x20);
										pUVar15 = *puVar1;
										*puVar1 = 0;
										func_0x026009b8(puVar1,0);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar4 = UnityEngine_Object.op_Equality(pUVar15,null);
										if (!bVar4) {
											if (pUVar15 == null) goto LAB_02bde5a0;
											if (((pUVar15.klass._2).naturalAligment < (byte)UnityEngine_TerrainCollider_TypeInfo[0x130]) || ((pUVar15.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] != UnityEngine_TerrainCollider_TypeInfo)) {
												pUVar7 = UnityEngine_Component.get_transform(pUVar15);
												if (pUVar7 == null) goto LAB_02bde5a0;
												UVar29 = UnityEngine_Transform.get_position(pUVar7);
												pUVar7 = UnityEngine_Component.get_transform(pUVar15);
												if (pUVar7 == null) goto LAB_02bde5a0;
												rotationB = UnityEngine_Transform.get_rotation(pUVar7);
												if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar4 = UnityEngine_Physics.ComputePenetration(col,pos,rot,pUVar15,UVar29, rotationB,&UStack_b0,&fStack_b4);
												if ((bVar4) && (fVar26 < fStack_b4)) {
													way.z = UStack_b0.z;
													way.x = UStack_b0.x;
													way.y = UStack_b0.y;
													fVar26 = fStack_b4;
												}
											}
											else {
												pUVar15 =  UnityEngine_Component.GetComponent<object>(pUVar15,  Method_UnityEngine_Component_GetComponent<Terrain>__);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar4 = UnityEngine_Object.op_Equality(pUVar15,null);
												if (!bVar4) {
													if ((pUVar15 == null) || (pUVar7 = UnityEngine_Component.get_transform(pUVar15), pUVar7 == null)) goto LAB_02bde5a0;
													UVar29 = UnityEngine_Transform.get_position(pUVar7);
													worldPosition.y = fVar27;
													worldPosition.x = fVar23;
													worldPosition.z = fVar28;
													fVar21 = UnityEngine_Terrain.SampleHeight(pUVar15,worldPosition);
													worldPosition_00.y = fVar24;
													worldPosition_00.x = fVar19;
													worldPosition_00.z = fVar25;
													fVar22 = UnityEngine_Terrain.SampleHeight(pUVar15,worldPosition_00);
													fVar21 = (fVar21 + UVar29.y) - (fVar27 - fVar18);
													fVar22 = (UVar29.y + fVar22) - (fVar24 - fVar18);
													if (fVar21 <= fVar22) {
														fVar21 = fVar22;
													}
													if (fVar26 < fVar21) {
														pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
														fVar26 = (pUVar9.upVector).y;
														fVar22 = (pUVar9.upVector).z;
														way.x = (pUVar9.upVector).x;
														way.y = fVar26;
														way.z = fVar22;
														fVar26 = fVar21;
													}
												}
											}
										}
										uVar17 = uVar17 + 1;
										lVar8 = lVar8 + 8;
									} while (uVar6 != uVar17);
								}
								return fVar26;
							}
						}
					}
		LAB_02bde5a4:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_02bde5a0:
		ThrowNullReferenceException();
	}

	private bool IsBelow(int k, int ancestor)
	{
		uint uVar1;
		uint uVar2;
		byte bVar3;
		Wardraft_Combat_CorpseView_Part_array *pWVar4;

		pWVar4 = this.parts;
		uVar1 = (uint)pWVar4.Length;
		if ((uint)k < uVar1) {
			uVar2 = pWVar4[k].parent;
			bVar3 = (byte)(uVar2 >> 0x18);
			while( true ) {
				if ((uVar2 == ancestor) || ((int)uVar2 < 0)) {
					return (bool)((byte)~bVar3 >> 7);
				}
				if (uVar1 <= uVar2) break;
				uVar2 = pWVar4[uVar2].parent;
				bVar3 = (byte)(uVar2 >> 0x18);
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static string PathOf(Transform t, Transform root)
	{
		bool bVar1;
		System_String_o *str2;
		System_String_o *str0;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(t,root);
		if (bVar1) {
			return "";
		}
		if (t != null) {
			str2 = UnityEngine_Object.get_name(t);
			while( true ) {
				t = UnityEngine_Transform.get_parent(t);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(t,null);
				if (!bVar1) {
					return str2;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(t,root);
				if (!bVar1) {
					return str2;
				}
				if (t == null) break;
				str0 = UnityEngine_Object.get_name(t);
				str2 = System_String.Concat(str0,"/",str2);
			}
		}
		ThrowNullReferenceException();
	}

	public Transform MapBone(Transform liveBone)
	{
		bool bVar1;
		System_String_o *key;
		MethodInfo *method_00;
		UnityEngine_Transform_o *pUVar2;
		System_Collections_Generic_Dictionary_string__Transform__o *__this_00;
		UnityEngine_Transform_o *pUStack_40;
		UnityEngine_Transform_o *pUStack_38;

		pUStack_40 = 0x0;
		pUStack_38 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(live,null);
		if (!bVar1) {
			pUVar2 = this.liveRoot;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				if (this.mapCache != null)
				{
					method_00 = &pUStack_38;
					bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue( this.mapCache,live,(Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<Transform,_Transform>_TryGetValue__);
					pUVar2 = pUStack_38;
					if (bVar1) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
						if (bVar1) {
							return pUStack_38;
						}
					}
					__this_00 = this.copyByPath;
					pUVar2 = this.liveRoot;
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					key = Wardraft_Combat_CorpseView.PathOf(live,pUVar2,method_00);
					if (__this_00 != null) {
						bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(__this_00, key,(Il2CppObject **)&pUStack_40,  Method_System_Collections_Generic_Dictionary<string,_Transform>_TryGetValue__);
						pUVar2 = pUStack_40;
						if (!bVar1) {
							pUVar2 = 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
						if (!bVar1) {
							return pUVar2;
						}
						if (this.mapCache != null) {
							System_Collections_Generic_Dictionary<object,_object>.set_Item(this.mapCache, live,pUVar2,  Method_System_Collections_Generic_Dictionary<Transform,_Transform>_set_Item__);
							return pUVar2;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return 0x0;
	}

	public void Show(SkinnedMeshRenderer source, PlayerModelRig rig, Vector3 shotDirection, float seconds, int groundMask, Transform hitBone, Vector3 hitPoint, Vector3 bodyVelocity, bool blast = False)
	{
		uint uVar1;
		Wardraft_Combat_CorpseView_c *pWVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Material_array *value;
		System_Func_Transform__Transform__o *pSVar6;
		System_Math_c *method_00;
		Wardraft_Combat_CombatSettings_o *pWVar7;
		System_Collections_IEnumerator_o *routine;
		System_Object_array *args;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		System_String_o **ppSVar10;
		undefined8 uVar11;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *pMVar12;
		Wardraft_Interaction_HandPose_o *open;
		Wardraft_Combat_CorpseView_Part_array *pWVar13;
		UnityEngine_Vector3_StaticFields *pUVar14;
		System_Action_CorpseView__o *pSVar15;
		Wardraft_Combat_CorpseView_StaticFields *pWVar16;
		long lVar17;
		UnityEngine_Object_o *y;
		Wardraft_Player_FingerCurl_o *pWVar18;
		UnityEngine_Rigidbody_o *__this_01;
		UnityEngine_Object_o *pUVar19;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_Transform_o *pUVar20;
		uint uVar21;
		float fVar22;
		float fVar23;
		double dVar24;
		double dVar25;
		double dVar26;
		double dVar27;
		System_Collections_Generic_List_T__o *val2;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		double dVar37;
		float fVar38;
		float fVar39;
		UnityEngine_Vector3_o UVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o force;
		UnityEngine_Vector3_o origin;
		UnityEngine_Quaternion_o UVar42;
		UnityEngine_Vector3_o position;
		undefined1 auStack_160 [4];
		byte abStack_15c [4];
		double dStack_158;
		double dStack_150;
		double dStack_148;
		double dStack_140;
		double dStack_138;
		System_Collections_Generic_List_Enumerator_T__o SStack_130;
		UnityEngine_Transform_o *pUStack_118;
		UnityEngine_Vector3_o UStack_110;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		UnityEngine_Transform_o *pUStack_e8;
		System_TimeSpan_o SStack_d8;
		UnityEngine_RaycastHit_o UStack_d0;

		fVar30 = hitPoint.z;
		fVar29 = hitPoint.y;
		fVar31 = hitPoint.x;
		fVar22 = shotDirection.z;
		fVar32 = shotDirection.y;
		fVar35 = shotDirection.x;
		pMVar12 = (ulong)(uint)groundMask;
		SStack_d8._ticks = 0;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		SStack_100._index = 0;
		SStack_100._version = 0;
		SStack_100._list = 0x0;
		pUStack_e8 = 0x0;
		SStack_100._current = 0x0;
		UStack_110.z = 0.0;
		UStack_110.x = 0.0;
		UStack_110.y = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(source,null);
		if (bVar3) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(rig,null);
		if (bVar3) {
			return;
		}
		pWVar13 = this.parts;
		if (pWVar13 == null) {
			Wardraft_Combat_CorpseView.Build(this,source,rig,pMVar12);
			pWVar13 = this.parts;
			if (pWVar13 == null) {
				return;
			}
		}
		if (pWVar13.Length == 0) {
			return;
		}
		if (this.showWatch == null) goto LAB_02bdfae4;
		System_Diagnostics_Stopwatch.Restart(this.showWatch);
		bVar3 = this.everActivated;
		pUVar5 = UnityEngine_Component.get_transform(this);
		UVar40 = UnityEngine_Vector3.zeroVector;
		if (pUVar5 == null) goto LAB_02bdfae4;
		UnityEngine_Transform.SetPositionAndRotation(pUVar5,UVar40,UnityEngine_Quaternion.identityQuaternion);
		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 == null) goto LAB_02bdfae4;
		pMVar12 = 0x0;
		UnityEngine_GameObject.SetActive(__this_00,true);
		this.everActivated = true;
		if (this.showWatch == null) goto LAB_02bdfae4;
		SStack_d8 = System_Diagnostics_Stopwatch.get_Elapsed(this.showWatch);
		if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_TimeSpan_TypeInfo);
		}
		dVar24 = System_TimeSpan.get_TotalMilliseconds(&SStack_d8);
		Wardraft_Combat_CorpseView.SetKinematic(this,true,pMVar12);
		Wardraft_Combat_CorpseView.ClearJoints(this,method_01);
		if (this.liveRoot == null) goto LAB_02bdfae4;
		pUVar5 = this.modelRoot;
		UVar40 = UnityEngine_Transform.get_position(this.liveRoot);
		if ((this.liveRoot == null) || (UVar42 = UnityEngine_Transform.get_rotation(this.liveRoot), pUVar5 == null)) goto LAB_02bdfae4;
		UnityEngine_Transform.SetPositionAndRotation(pUVar5,UVar40,UVar42);
		pUVar5 = this.modelRoot;
		if (pUVar5 == null) goto LAB_02bdfae4;
		UnityEngine_Transform.set_localScale(pUVar5,UnityEngine_Vector3.oneVector);
		if (this.bonePairs == null) goto LAB_02bdfae4;
		System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(&SStack_130,this.bonePairs,  Method_System_Collections_Generic_List<ValueTuple<Transform,_Transform>>_GetEnumerator__);
		SStack_100._index = SStack_130._index;
		SStack_100._version = SStack_130._version;
		SStack_100._list = SStack_130._list;
		pUStack_e8 = pUStack_118;
		SStack_100._current = SStack_130._current;
		while (bVar4 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Transform,_Transform>>_MoveNext__), pUVar5 = pUStack_e8, pIVar8 = SStack_100._current, bVar4) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pIVar8,null);
			if (!bVar4) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pUVar5,null);
				if (!bVar4) {
					UVar42 = UnityEngine_Transform.get_localRotation(pIVar8);
					UnityEngine_Transform.set_localRotation(pUVar5,UVar42);
					bVar4 = System_Collections_Generic_Dictionary<object,_Vector3>.TryGetValue( this.buildLocalPos,pUVar5,&UStack_110,  Method_System_Collections_Generic_Dictionary<Transform,_Vector3>_TryGetValue__);
					if (bVar4) {
						UVar40.z = UStack_110.z;
						UVar40.x = UStack_110.x;
						UVar40.y = UStack_110.y;
						UnityEngine_Transform.set_localPosition(pUVar5,UVar40);
					}
				}
			}
		}
		System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<Transform,_Transform>>_Dispose__);
		if (rig == null) goto LAB_02bdfae4;
		pUVar5 = rig.torsoBone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar4) {
			pWVar13 = this.parts;
			if (pWVar13 == null) goto LAB_02bdfae4;
			if ((int)pWVar13.Length == 0) goto LAB_02bdfae8;
			pUVar20 = pWVar13[0].bone;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar20,null);
			if (bVar4) {
				pWVar13 = this.parts;
				if (pWVar13 == null) goto LAB_02bdfae4;
				if ((int)pWVar13.Length == 0) goto LAB_02bdfae8;
				if (pUVar5 == null) goto LAB_02bdfae4;
				pUVar20 = pWVar13[0].bone;
				UVar40 = UnityEngine_Transform.get_position(pUVar5);
				UVar42 = UnityEngine_Transform.get_rotation(pUVar5);
				if (pUVar20 == null) goto LAB_02bdfae4;
				UnityEngine_Transform.SetPositionAndRotation(pUVar20,UVar40,UVar42);
			}
		}
		pUVar19 = this.meshRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar19,null);
		if (bVar4) {
			if (source == null) goto LAB_02bdfae4;
			__this_02 = this.meshRenderer;
			value = UnityEngine_Renderer.get_sharedMaterials(source);
			if (__this_02 == null) goto LAB_02bdfae4;
			UnityEngine_Renderer.set_sharedMaterials(__this_02,value);
			if (this.meshRenderer == null) goto LAB_02bdfae4;
			bVar4 = UnityEngine_Renderer.get_enabled(this.meshRenderer);
			if (!bVar4) {
				if (this.meshRenderer == null) goto LAB_02bdfae4;
				UnityEngine_Renderer.set_enabled(this.meshRenderer,true);
			}
		}
		pWVar18 = rig.leftFingers;
		pSVar6 =  func_0x02600c80(System_Func<Transform,_Transform>_TypeInfo);
		System_Func<object,_object>.ctor(pSVar6,this, (longlong)Method_Wardraft_Combat_CorpseView_<Show>g__Map_106_0__, 0x0);
		if (pWVar18 == null) goto LAB_02bdfae4;
		Wardraft_Player_FingerCurl.PoseRelaxedCopy(pWVar18,pSVar6,rig.emptyOpenPose,rig.emptyFistPose,0.35);
		pWVar18 = rig.rightFingers;
		pSVar6 =  func_0x02600c80(System_Func<Transform,_Transform>_TypeInfo);
		System_Func<object,_object>.ctor(pSVar6,this, (longlong)Method_Wardraft_Combat_CorpseView_<Show>g__Map_106_0__, 0x0);
		if (pWVar18 == null) goto LAB_02bdfae4;
		open = rig.emptyOpenPose;
		Wardraft_Player_FingerCurl.PoseRelaxedCopy(pWVar18,pSVar6,open,rig.emptyFistPose,0.35);
		uVar1 = groundMask & 0xffffbfff;
		if ((groundMask & 0xffffbfffU) == 0) {
			uVar1 = 1;
		}
		this.worldMask = uVar1;
		Wardraft_Combat_CorpseView.ClampToLimits(this,method_02);
		Wardraft_Combat_CorpseView.UnfoldArmsOutOfWorld(this,this.worldMask,open);
		Wardraft_Combat_CorpseView.ClampToLimits(this,method_03);
		Wardraft_Combat_CorpseView.SeparateParts(this,method_04);
		Wardraft_Combat_CorpseView.LiftOutOfWorld(this,this.worldMask,open);
		if (this.showWatch == null) goto LAB_02bdfae4;
		SStack_d8 = System_Diagnostics_Stopwatch.get_Elapsed(this.showWatch);
		if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_TimeSpan_TypeInfo);
		}
		dVar25 = System_TimeSpan.get_TotalMilliseconds(&SStack_d8);
		Wardraft_Combat_CorpseView.MakeJoints(this,method_05);
		Wardraft_Combat_CorpseView.SetSelfCollisions(this,method_06);
		Wardraft_Combat_CorpseView.SetKinematic(this,false,open);
		if (this.showWatch == null) goto LAB_02bdfae4;
		SStack_d8 = System_Diagnostics_Stopwatch.get_Elapsed(this.showWatch);
		dVar26 = System_TimeSpan.get_TotalMilliseconds(&SStack_d8);
		fVar34 = fVar22 * fVar22 + fVar35 * fVar35 + fVar32 * fVar32;
		if (fVar34 <= 0.0001) {
			if (this.liveRoot == null) goto LAB_02bdfae4;
			UVar40 = UnityEngine_Transform.get_forward(this.liveRoot);
			fVar35 = -UVar40.x;
			fVar32 = -UVar40.y;
			fVar22 = -UVar40.z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = SQRT(fVar34);
			if (fVar34 <= 1e-05) {
				pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar35 = (pUVar14.zeroVector).x;
				fVar32 = (pUVar14.zeroVector).y;
				fVar22 = (pUVar14.zeroVector).z;
			}
			else {
				fVar35 = fVar35 / fVar34;
				fVar32 = fVar32 / fVar34;
				fVar22 = fVar22 / fVar34;
			}
		}
		pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar34 = (pUVar14.upVector).x;
		fVar39 = (pUVar14.upVector).y;
		fVar38 = (pUVar14.upVector).z;
		fVar23 = fVar38 * fVar38 + fVar34 * fVar34 + fVar39 * fVar39;
		fVar36 = fVar35;
		fVar33 = fVar32;
		fVar28 = fVar22;
		if (UnityEngine_Mathf.Epsilon <= fVar23) {
			fVar28 = fVar22 * fVar38 + fVar35 * fVar34 + fVar32 * fVar39;
			fVar36 = fVar35 - (fVar34 * fVar28) / fVar23;
			fVar33 = fVar32 - (fVar39 * fVar28) / fVar23;
			fVar28 = fVar22 - (fVar38 * fVar28) / fVar23;
		}
		if (fVar36 * fVar36 + fVar33 * fVar33 + fVar28 * fVar28 < 0.0001) {
			if (this.liveRoot == null) goto LAB_02bdfae4;
			UVar40 = UnityEngine_Transform.get_forward(this.liveRoot);
			fVar36 = -UVar40.x;
			fVar33 = -UVar40.y;
			fVar28 = -UVar40.z;
		}
		method_00 = System_Math_TypeInfo;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar34 = SQRT(fVar28 * fVar28 + fVar33 * fVar33 + fVar36 * fVar36);
		if (fVar34 <= 1e-05) {
			pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar36 = (pUVar14.zeroVector).x;
			fVar33 = (pUVar14.zeroVector).y;
			fVar28 = (pUVar14.zeroVector).z;
		}
		else {
			fVar36 = fVar36 / fVar34;
			fVar33 = fVar33 / fVar34;
			fVar28 = fVar28 / fVar34;
		}
		pWVar7 = Wardraft_Combat_CombatSettings.Get(method_00);
		fVar34 = bodyVelocity.z * bodyVelocity.z + bodyVelocity.x * bodyVelocity.x + bodyVelocity.y * bodyVelocity.y;
		if (144.0 < fVar34) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = SQRT(fVar34);
			bodyVelocity.x = (bodyVelocity.x / fVar34) * 12.0;
			bodyVelocity.y = (bodyVelocity.y / fVar34) * 12.0;
			bodyVelocity.z = (bodyVelocity.z / fVar34) * 12.0;
		}
		pWVar13 = this.parts;
		if (pWVar13 == null) goto LAB_02bdfae4;
		uVar1 = (uint)pWVar13.Length;
		if (0 < (int)uVar1) {
			uVar21 = 0;
			do {
				if (uVar1 <= uVar21) goto LAB_02bdfae8;
				if (pWVar7 == null) goto LAB_02bdfae4;
				__this_01 = pWVar13[(int)uVar21].body;
				fVar34 = pWVar7.ragdollPush;
				if (__this_01 == null) goto LAB_02bdfae4;
				pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
				UVar41.z = bodyVelocity.z + fVar28 * fVar34 + (pUVar14.upVector).z * 0.2;
				UVar41.y = bodyVelocity.y + fVar33 * fVar34 + (pUVar14.upVector).y * 0.2;
				UVar41.x = bodyVelocity.x + fVar36 * fVar34 + (pUVar14.upVector).x * 0.2;
				UnityEngine_Rigidbody.set_velocity(__this_01,UVar41);
				uVar1 = (uint)pWVar13.Length;
				uVar21 = uVar21 + 1;
			} while ((int)uVar21 < (int)uVar1);
		}
		if (blast) {
			pUVar19 = 0x0;
		}
		else {
			pUVar19 =  Wardraft_Combat_CorpseView.FindBody(this,hitBone,open);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar19,null);
		if (bVar4) {
			if (fVar30 * fVar30 + fVar31 * fVar31 + fVar29 * fVar29 < 9.9999994e-11) {
				if (pUVar19 == null) goto LAB_02bdfae4;
				UVar40 = UnityEngine_Rigidbody.get_worldCenterOfMass(pUVar19);
				fVar30 = UVar40.z;
				fVar29 = UVar40.y;
				fVar31 = UVar40.x;
			}
			pWVar13 = this.parts;
			if (pWVar13 == null) goto LAB_02bdfae4;
			if ((uint)pWVar13.Length < 2) goto LAB_02bdfae8;
			y = pWVar13[1].body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar19,y);
			if (pWVar7 == null) goto LAB_02bdfae4;
			if (bVar4) {
				if (pUVar19 == null) goto LAB_02bdfae4;
				fVar34 = pWVar7.ragdollHeadImpulse;
				fVar38 = UnityEngine_Rigidbody.get_mass(pUVar19);
				fVar39 = 6.0;
			}
			else {
				if (pUVar19 == null) goto LAB_02bdfae4;
				fVar34 = pWVar7.ragdollHitImpulse;
				fVar38 = UnityEngine_Rigidbody.get_mass(pUVar19);
				fVar39 = 3.0;
			}
			if (fVar38 * fVar39 <= fVar34) {
				fVar34 = fVar38 * fVar39;
			}
			force.z = fVar22 * fVar34;
			force.y = fVar32 * fVar34;
			force.x = fVar35 * fVar34;
			position.y = fVar29;
			position.x = fVar31;
			position.z = fVar30;
			UnityEngine_Rigidbody.AddForceAtPosition(pUVar19,force,position,1);
		}
		pWVar13 = this.parts;
		if (pWVar13 == null) goto LAB_02bdfae4;
		if ((int)pWVar13.Length == 0) goto LAB_02bdfae8;
		pUVar5 = pWVar13[0].bone;
		if (pUVar5 == null) goto LAB_02bdfae4;
		UVar40 = UnityEngine_Transform.get_position(pUVar5);
		pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar35 = (pUVar14.upVector).x;
		fVar22 = (pUVar14.upVector).y;
		fVar31 = (pUVar14.upVector).z;
		if (cRam0000000005e09130 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09130 = '\x01';
			pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		UVar41 = pUVar14.downVector;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		origin.y = UVar40.y + fVar22 * 0.5;
		origin.x = UVar40.x + fVar35 * 0.5;
		origin.z = UVar40.z + fVar31 * 0.5;
		bVar4 = UnityEngine_Physics.Raycast(origin,UVar41,&UStack_d0,30.0,groundMask,1);
		if (bVar4) {
			UVar40 = UnityEngine_RaycastHit.get_point(&UStack_d0);
			fVar31 = UVar40.z;
			fVar22 = UVar40.y;
			fVar35 = UVar40.x;
		}
		else {
			pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar35 = UVar40.x - (pUVar14.upVector).x;
			fVar31 = UVar40.z - (pUVar14.upVector).z;
			fVar22 = UVar40.y - (pUVar14.upVector).y;
		}
		(this.groundPos).x = fVar35;
		(this.groundPos).y = fVar22;
		(this.groundPos).z = fVar31;
		fVar35 = UnityEngine_Time.get_time();
		this.settleFrom = fVar35;
		this.startTime = fVar35;
		this.lifetime = seconds;
		this.driven = false;
		this.driveFinal = false;
		this.pendingFinal = false;
		this.blockedByWorld = 0;
		this.active = true;
		this.frozen = false;
		this.drivenSeq = -1;
		this.projections = 0;
		this.lifts = 0;
		UnityEngine_MonoBehaviour.StopAllCoroutines(this);
		routine = Wardraft_Combat_CorpseView.PostStep(this,method_07);
		pMVar12 = 0x0;
		UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
		Wardraft_Combat_CorpseView.ShrinkHead(this,false,pMVar12);
		if (this.showWatch == null) goto LAB_02bdfae4;
		SStack_d8 = System_Diagnostics_Stopwatch.get_Elapsed(this.showWatch);
		if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_TimeSpan_TypeInfo);
		}
		dVar27 = System_TimeSpan.get_TotalMilliseconds(&SStack_d8);
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar15 = Wardraft_Combat_CorpseView.Shown;
		if (pSVar15 != null) {
			(*(code *)pSVar15.invoke_impl)(pSVar15.method_code,this,pSVar15.method);
		}
		if (this.showWatch == null) goto LAB_02bdfae4;
		SStack_d8 = System_Diagnostics_Stopwatch.get_Elapsed(this.showWatch);
		if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_TimeSpan_TypeInfo);
		}
		val2 =  System_TimeSpan.get_TotalMilliseconds(&SStack_d8);
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar16 = Wardraft_Combat_CorpseView_TypeInfo.static_fields;
		dVar37 = pWVar16.WorstShowMs;
		pWVar16.ShowCount = pWVar16.ShowCount + 1;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar37 = System_Math.Max(dVar37,(double)val2);
		pWVar2 = Wardraft_Combat_CorpseView_TypeInfo;
		pWVar16 = Wardraft_Combat_CorpseView_TypeInfo.static_fields;
		pWVar16.WorstShowMs = dVar37;
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar16 = Wardraft_Combat_CorpseView_TypeInfo.static_fields;
			if (bVar3 != false) goto LAB_02bdf708;
		LAB_02bdf734:
			dVar37 = pWVar16.WorstFirstShowMs;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar17 = 0x40;
		}
		else {
			if (bVar3 == false) goto LAB_02bdf734;
		LAB_02bdf708:
			dVar37 = pWVar16.WorstRepeatShowMs;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar17 = 0x48;
		}
		dVar37 = System_Math.Max(dVar37,(double)val2);
		*(double *)((long)&Wardraft_Combat_CorpseView.all + lVar17) = dVar37;
		if ((double)val2 < 8.0) {
			return;
		}
		args = func_0x02600adc(object___TypeInfo,8);
		SStack_130._list = val2;
		pIVar8 = func_0x02600b74(double_TypeInfo,&SStack_130);
		if (args == null) {
		LAB_02bdfae4:
			ThrowNullReferenceException();
		}
		if ((pIVar8 != null) && (lVar17 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar17 == 0)) {
		LAB_02bdfaf8:
			uVar11 = func_0x02600cac();
			FUN_02600b5c(uVar11,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar8;
			func_0x026009b8(args.m_Items,pIVar8);
			dStack_138 = dVar24;
			pIVar8 = func_0x02600b74(double_TypeInfo,&dStack_138);
			if ((pIVar8 != null) && (lVar17 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02bdfaf8;
			if (1 < (uint)args.Length) {
				args[1] = pIVar8;
				func_0x026009b8(args.m_Items + 1,pIVar8);
				dStack_140 = dVar25 - dVar24;
				pIVar8 = func_0x02600b74(double_TypeInfo,&dStack_140);
				if ((pIVar8 != null) && (lVar17 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02bdfaf8;
				if (2 < (uint)args.Length) {
					args[2] = pIVar8;
					func_0x026009b8(args.m_Items + 2,pIVar8);
					dStack_148 = dVar26 - dVar25;
					pIVar8 = func_0x02600b74(double_TypeInfo,&dStack_148);
					if ((pIVar8 != null) && (lVar17 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02bdfaf8;
					if (3 < (uint)args.Length) {
						args[3] = pIVar8;
						func_0x026009b8(args.m_Items + 3,pIVar8);
						dStack_150 = dVar27 - dVar26;
						pIVar8 = func_0x02600b74(double_TypeInfo,&dStack_150);
						if ((pIVar8 != null) && (lVar17 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02bdfaf8;
						if (4 < (uint)args.Length) {
							args[4] = pIVar8;
							func_0x026009b8(args.m_Items + 4,pIVar8);
							dStack_158 = (double)val2 - dVar27;
							pIVar8 = func_0x02600b74(double_TypeInfo,&dStack_158);
							if ((pIVar8 != null) && (lVar17 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02bdfaf8;
							if (5 < (uint)args.Length) {
								args[5] = pIVar8;
								func_0x026009b8(args.m_Items + 5,pIVar8);
								abStack_15c[0] = bVar3 ^ 1;
								pIVar8 = func_0x02600b74(bool_TypeInfo,abStack_15c);
								if ((pIVar8 != null) && (lVar17 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02bdfaf8;
								if (6 < (uint)args.Length) {
									args[6] = pIVar8;
									func_0x026009b8(args.m_Items + 6,pIVar8);
									auStack_160[0] = this.warmedOnce;
									pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_160);
									if ((pIVar8 != null) && (lVar17 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02bdfaf8;
									if (7 < (uint)args.Length) {
										args[7] = pIVar8;
										func_0x026009b8(args.m_Items + 7,pIVar8);
										pSVar9 = System_String.Format("total={0:F1} activate={1:F1} pose={2:F1} joints={3:F1} push={4:F1} shownHandlers={5:F1} firstActivation={6} warmed={7}",args);
										if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo);
										}
										ppSVar10 = &Wardraft_Combat_CorpseView.LastSlowShow;
										*ppSVar10 = pSVar9;
										func_0x026009b8(ppSVar10,pSVar9);
										pSVar9 = UnityEngine_Object.get_name(this);
										pSVar9 = System_String.Concat("[Corpse] slow show ",pSVar9,": ", Wardraft_Combat_CorpseView. LastSlowShow);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.Log(pSVar9);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02bdfae8:
		ThrowIndexOutOfRangeException();
	}

	public void WarmActivate()
	{
		UnityEngine_Vector3_o position;
		bool bVar1;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		System_Diagnostics_Stopwatch_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		uint uVar5;
		System_Action_CorpseView__o *pSVar6;
		Wardraft_Combat_CorpseView_StaticFields *pWVar7;
		UnityEngine_Object_o *pUVar8;
		double dVar9;
		System_TimeSpan_o SStack_68;

		SStack_68._ticks = 0;
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		if (((Wardraft_Combat_CorpseView.LegacyNoWarm != false) || (this.parts == null)) || (this.everActivated != false)) {
			return;
		}
		pUVar3 = UnityEngine_Component.get_gameObject(this);
		if (pUVar3 != null) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar3);
			if (bVar1) {
				return;
			}
			if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = System_Diagnostics_Stopwatch.StartNew();
			pUVar8 = this.meshRenderer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (bVar1) {
				if (this.meshRenderer == null) goto LAB_02be23f8;
				bVar1 = UnityEngine_Renderer.get_forceRenderingOff(this.meshRenderer);
			}
			else {
				bVar1 = false;
			}
			pUVar8 = this.meshRenderer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (bVar2) {
				if (this.meshRenderer == null) goto LAB_02be23f8;
				method_00 = 0x0;
				UnityEngine_Renderer.set_forceRenderingOff(this.meshRenderer,true);
			}
			Wardraft_Combat_CorpseView.SetKinematic(this,true,method_00);
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				UnityEngine_Transform.SetPositionAndRotation(pUVar4,(UnityEngine_Vector3_o)ZEXT812(0xc4fa000000000000), UnityEngine_Quaternion.identityQuaternion);
				pUVar3 = UnityEngine_Component.get_gameObject(this);
				if (pUVar3 != null) {
					UnityEngine_GameObject.SetActive(pUVar3,true);
					pUVar3 = UnityEngine_Component.get_gameObject(this);
					if (pUVar3 != null) {
						UnityEngine_GameObject.SetActive(pUVar3,false);
						pUVar4 = UnityEngine_Component.get_transform(this);
						position = UnityEngine_Vector3.zeroVector;
						if (pUVar4 != null) {
							UnityEngine_Transform.SetPositionAndRotation(pUVar4,position, UnityEngine_Quaternion.identityQuaternion);
							pUVar8 = this.meshRenderer;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
							if (bVar2) {
								if (this.meshRenderer == null) goto LAB_02be23f8;
								UnityEngine_Renderer.set_forceRenderingOff(this.meshRenderer,bVar1);
							}
							this.everActivated = true;
							this.warmedOnce = true;
							uVar5 = (Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished;
							if (uVar5 == 0) {
								func_0x02600b6c();
								uVar5 = (Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished;
							}
							pWVar7 = Wardraft_Combat_CorpseView_TypeInfo.static_fields;
							pWVar7.WarmCount = pWVar7.WarmCount + 1;
							if (uVar5 == 0) {
								func_0x02600b6c();
								pWVar7 = Wardraft_Combat_CorpseView_TypeInfo.static_fields;
							}
							pSVar6 = pWVar7.Warming;
							if (pSVar6 != null) {
								(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,this,pSVar6.method);
							}
							if (__this_00 != null) {
								SStack_68 = System_Diagnostics_Stopwatch.get_Elapsed(__this_00);
								if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(System_TimeSpan_TypeInfo);
								}
								dVar9 = System_TimeSpan.get_TotalMilliseconds(&SStack_68);
								if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_CorpseView.LastWarmMs = dVar9;
								return;
							}
						}
					}
				}
			}
		}
		LAB_02be23f8:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static void add_Warming(Action<CorpseView> value)
	{
		System_Action_CorpseView__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_CorpseView__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_CorpseView__o *a;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		a = Wardraft_Combat_CorpseView.Warming;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<CorpseView>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<CorpseView>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_CorpseView.Warming,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Warming(Action<CorpseView> value)
	{
		System_Action_CorpseView__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_CorpseView__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_CorpseView__o *source;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		source = Wardraft_Combat_CorpseView.Warming;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<CorpseView>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<CorpseView>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_CorpseView.Warming,lVar4, source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public void Fling(Vector3 velocity)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *method_00;
		ulong uVar3;
		UnityEngine_Object_o *x;
		Wardraft_Combat_CorpseView_Part_array *pWVar4;
		ulong uVar5;
		UnityEngine_Rigidbody_o **ppUVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o value;

		if (((this.active != false) && (this.parts != null)) && (fVar7 = UnityEngine_Time.get_time(), fVar7 - this.startTime <= this.lifetime + -0.5)) {
			if ((this.driven != false) || (this.pendingFinal != false)) {
				this.driven = false;
				this.driveFinal = false;
				this.pendingFinal = false;
				this.frozen = true;
			}
			Wardraft_Combat_CorpseView.Wake(this,method_00);
			pWVar4 = this.parts;
			if (pWVar4 == null) {
		LAB_02be2764:
				ThrowNullReferenceException();
			}
			if (0 < (int)pWVar4.Length) {
				uVar5 = 0;
				uVar3 = pWVar4.Length & 0xffffffff;
				ppUVar6 = &pWVar4[0].body;
				do {
					x = *ppUVar6;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02be2764;
						UVar8 = UnityEngine_Rigidbody.get_velocity(x);
						value.x = velocity.x + UVar8.x;
						value.y = velocity.y + UVar8.y;
						value.z = velocity.z + UVar8.z;
						UnityEngine_Rigidbody.set_velocity(x,value);
					}
					uVar1 = (uint)pWVar4.Length;
					uVar3 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
					ppUVar6 = ppUVar6 + 0xf;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
		}
		return;
	}

	public bool Blast(Vector3 center, float radius, float speed, float up)
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *x;
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		ulong uVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		Wardraft_Combat_CorpseView_Part_array *pWVar6;
		ulong uVar7;
		UnityEngine_Rigidbody_o **ppUVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o value;

		if (this.active != false) {
			if (radius <= 0.0) {
				return false;
			}
			if (this.parts == null) {
				return false;
			}
			fVar9 = UnityEngine_Time.get_time();
			if (fVar9 - this.startTime <= this.lifetime + -0.5) {
				pWVar6 = this.parts;
				if (pWVar6 == null) {
		LAB_02be2bf8:
					ThrowNullReferenceException();
				}
				if (0 < (int)pWVar6.Length) {
					bVar2 = false;
					uVar7 = 0;
					uVar4 = pWVar6.Length & 0xffffffff;
					ppUVar8 = &pWVar6[0].body;
					do {
						__this_00 = ((ppUVar8 + -1)).bone;
						x = *ppUVar8;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar3) {
							if (__this_00 == null) goto LAB_02be2bf8;
							UVar16 = UnityEngine_Transform.get_position(__this_00);
							method_00 = extraout_x1;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_00 = extraout_x1_01;
							}
							fVar9 = UVar16.x - center.x;
							fVar12 = UVar16.y - center.y;
							fVar13 = UVar16.z - center.z;
							fVar14 = fVar13 * fVar13 + fVar9 * fVar9 + fVar12 * fVar12;
							fVar15 = SQRT(fVar14);
							fVar10 = fVar15 / radius;
							fVar11 = fVar10;
							if (1.0 < fVar10) {
								fVar11 = 1.0;
							}
							fVar11 = 1.0 - fVar11;
							if (fVar10 < 0.0) {
								fVar11 = 1.0;
							}
							if (0.0 < fVar11) {
								if (!bVar2) {
									if ((this.driven != false) || (this.pendingFinal != false)) {
										this.driven = false;
										this.driveFinal = false;
										this.pendingFinal = false;
										this.frozen = true;
									}
									Wardraft_Combat_CorpseView.Wake(this,method_00);
								}
								if (fVar14 <= 0.0001) {
									pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar9 = (pUVar5.upVector).x;
									fVar12 = (pUVar5.upVector).y;
									fVar13 = (pUVar5.upVector).z;
								}
								else {
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (1e-05 < fVar15) {
										fVar9 = fVar9 / fVar15;
										fVar12 = fVar12 / fVar15;
										fVar13 = fVar13 / fVar15;
									}
									else {
										pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar9 = (pUVar5.zeroVector).x;
										fVar12 = (pUVar5.zeroVector).y;
										fVar13 = (pUVar5.zeroVector).z;
									}
								}
								if (x == null) goto LAB_02be2bf8;
								UVar16 = UnityEngine_Rigidbody.get_velocity(x);
								pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar15 = (pUVar5.upVector).x;
								fVar14 = (pUVar5.upVector).y;
								fVar10 = (pUVar5.upVector).z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar9 = fVar9 + fVar15 * up;
								fVar12 = fVar12 + fVar14 * up;
								fVar13 = fVar13 + fVar10 * up;
								fVar10 = SQRT(fVar13 * fVar13 + fVar9 * fVar9 + fVar12 * fVar12);
								if (fVar10 <= 1e-05) {
									pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar9 = (pUVar5.zeroVector).x;
									fVar12 = (pUVar5.zeroVector).y;
									fVar13 = (pUVar5.zeroVector).z;
								}
								else {
									fVar9 = fVar9 / fVar10;
									fVar12 = fVar12 / fVar10;
									fVar13 = fVar13 / fVar10;
								}
								value.x = UVar16.x + fVar11 * fVar9 * speed;
								value.y = UVar16.y + fVar11 * fVar12 * speed;
								value.z = UVar16.z + fVar11 * fVar13 * speed;
								UnityEngine_Rigidbody.set_velocity(x,value);
								bVar2 = true;
							}
						}
						uVar1 = (uint)pWVar6.Length;
						uVar4 = (ulong)uVar1;
						uVar7 = uVar7 + 1;
						ppUVar8 = ppUVar8 + 0xf;
						if ((long)(int)uVar1 <= (long)uVar7) {
							return bVar2;
						}
					} while( true );
				}
			}
		}
		return false;
	}

	private void Wake()
	{
		MethodInfo *in_x2;
		float fVar1;

		if (this.frozen != false) {
			Wardraft_Combat_CorpseView.SetKinematic(this,false,in_x2);
			this.frozen = false;
		}
		fVar1 = UnityEngine_Time.get_time();
		this.settleFrom = fVar1;
		return;
	}

	private void Release()
	{
		if ((this.driven != false) || (this.pendingFinal != false)) {
			this.driven = false;
			this.driveFinal = false;
			this.pendingFinal = false;
			this.frozen = true;
		}
		return;
	}

	private Rigidbody FindBody(Transform liveBone)
	{
		UnityEngine_Rigidbody_o *pUVar1;
		uint uVar2;
		bool bVar3;
		UnityEngine_Transform_o *__this_00;
		ulong uVar4;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Combat_CorpseView_Part_array *pWVar6;
		ulong uVar7;
		UnityEngine_Rigidbody_o **ppUVar8;

		__this_00 = Wardraft_Combat_CorpseView.MapBone(this,liveBone,method);
		while( true ) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (!bVar3) break;
			pUVar5 = this.modelRoot;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(__this_00,pUVar5);
			if (!bVar3) break;
			pWVar6 = this.parts;
			if (pWVar6 == null) goto LAB_02be1fd0;
			if (0 < (int)pWVar6.Length) {
				uVar7 = 0;
				uVar4 = pWVar6.Length & 0xffffffff;
				ppUVar8 = &pWVar6[0].body;
				do {
					if (uVar4 <= uVar7) goto LAB_02be1fcc;
					pUVar5 = ((ppUVar8 + -1)).bone;
					pUVar1 = *ppUVar8;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar5,__this_00);
					if (bVar3) {
						return pUVar1;
					}
					uVar2 = (uint)pWVar6.Length;
					uVar4 = (ulong)uVar2;
					uVar7 = uVar7 + 1;
					ppUVar8 = ppUVar8 + 0xf;
				} while ((long)uVar7 < (long)(int)uVar2);
			}
			if (__this_00 == null) goto LAB_02be1fd0;
			__this_00 = UnityEngine_Transform.get_parent(__this_00);
		}
		pWVar6 = this.parts;
		if (pWVar6 != null) {
			if ((int)pWVar6.Length != 0) {
				return pWVar6[0].body;
			}
		LAB_02be1fcc:
			ThrowIndexOutOfRangeException();
		}
		LAB_02be1fd0:
		ThrowNullReferenceException();
	}

	private void MakeJoints()
	{
		UnityEngine_Rigidbody_o *value;
		uint uVar1;
		uint uVar2;
		int iVar3;
		uint uVar4;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_JointDrive_o value_02;
		UnityEngine_SoftJointLimit_o value_03;
		UnityEngine_SoftJointLimit_o value_04;
		UnityEngine_SoftJointLimit_o value_05;
		UnityEngine_SoftJointLimit_o value_06;
		bool bVar5;
		long lVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_GameObject_o *__this_00;
		Il2CppObject *__this_01;
		MethodInfo *method_00;
		Wardraft_Combat_CorpseView_Part_array *pWVar8;
		uint uVar9;
		UnityEngine_Transform_o *pUVar10;
		long lVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_JointDrive_o UStack_c8;
		UnityEngine_SoftJointLimitSpring_o UStack_b8;
		UnityEngine_SoftJointLimit_o UStack_b0;

		UStack_b0.m_ContactDistance = 0.0;
		UStack_b8.m_Spring = 0.0;
		UStack_b8.m_Damper = 0.0;
		UStack_b0.m_Limit = 0.0;
		UStack_b0.m_Bounciness = 0.0;
		UStack_c8.m_PositionSpring = 0.0;
		UStack_c8.m_PositionDamper = 0.0;
		UStack_c8.m_MaximumForce = 0.0;
		UStack_c8.m_UseAcceleration = 0;
		if (this.parts == null) {
		LAB_02be1a78:
			ThrowNullReferenceException();
		}
		uVar1 = (uint)this.parts.Length;
		lVar6 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,uVar1);
		if (0 < (int)uVar1) {
			uVar9 = 0;
			do {
				pWVar8 = this.parts;
				if (pWVar8 == null) goto LAB_02be1a78;
				if ((uint)pWVar8.Length <= uVar9) goto LAB_02be1a7c;
				lVar11 = (long)(int)uVar9;
				pUVar7 = pWVar8[lVar11].bone;
				if (pUVar7 == null) goto LAB_02be1a78;
				UVar21 = UnityEngine_Transform.get_rotation(pUVar7);
				if (lVar6 == 0) goto LAB_02be1a78;
				if (*(uint *)(lVar6 + 0x18) <= uVar9) goto LAB_02be1a7c;
				uVar9 = uVar9 + 1;
				lVar11 = lVar6 + lVar11 * 0x10;
				*(float *)(lVar11 + 0x20) = UVar21.x;
				*(float *)(lVar11 + 0x24) = UVar21.y;
				*(float *)(lVar11 + 0x28) = UVar21.z;
				*(float *)(lVar11 + 0x2c) = UVar21.w;
			} while (uVar1 != uVar9);
			bVar5 = 1 < (int)uVar1;
			if (1 < (int)uVar1) {
				uVar9 = 1;
				do {
					pWVar8 = this.parts;
					if (pWVar8 == null) goto LAB_02be1a78;
					uVar2 = (uint)pWVar8.Length;
					if (uVar2 <= uVar9) goto LAB_02be1a7c;
					uVar4 = pWVar8[(int)uVar9].parent;
					if (uVar2 <= uVar4) goto LAB_02be1a7c;
					pUVar7 = pWVar8[(int)uVar4].bone;
					if (pUVar7 == null) goto LAB_02be1a78;
					pUVar10 = pWVar8[(int)uVar9].bone;
					UVar21 = UnityEngine_Transform.get_rotation(pUVar7);
					fVar19 = UVar21.w;
					fVar18 = UVar21.z;
					fVar13 = UVar21.y;
					fVar12 = UVar21.x;
					pWVar8 = this.parts;
					if (pWVar8 == null) goto LAB_02be1a78;
					if ((uint)pWVar8.Length <= uVar9) goto LAB_02be1a7c;
					if (pUVar10 == null) goto LAB_02be1a78;
					fVar17 = pWVar8[(int)uVar9].refRel.z;
					fVar14 = pWVar8[(int)uVar9].refRel.w;
					fVar15 = pWVar8[(int)uVar9].refRel.x;
					fVar16 = pWVar8[(int)uVar9].refRel.y;
					UVar21.w = ((fVar19 * fVar14 - fVar12 * fVar15) - fVar13 * fVar16) - fVar18 * fVar17;
					UVar21.z = (fVar12 * fVar16 + fVar19 * fVar17 + fVar18 * fVar14) - fVar13 * fVar15;
					UVar21.y = (fVar18 * fVar15 + fVar19 * fVar16 + fVar13 * fVar14) - fVar12 * fVar17;
					UVar21.x = (fVar13 * fVar17 + fVar19 * fVar15 + fVar12 * fVar14) - fVar18 * fVar16;
					UnityEngine_Transform.set_rotation(pUVar10,UVar21);
					uVar9 = uVar9 + 1;
				} while (uVar1 != uVar9);
				goto LAB_02be1504;
			}
		}
		bVar5 = false;
		LAB_02be1504:
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		if (bVar5) {
			uVar9 = 1;
			do {
				pWVar8 = this.parts;
				if (pWVar8 == null) goto LAB_02be1a78;
				uVar2 = (uint)pWVar8.Length;
				if (uVar2 <= uVar9) goto LAB_02be1a7c;
				uVar4 = pWVar8[(int)uVar9].parent;
				if (uVar2 <= uVar4) goto LAB_02be1a7c;
				pUVar7 = pWVar8[(int)uVar9].bone;
				if (pUVar7 == null) goto LAB_02be1a78;
				fVar13 = pWVar8[(int)uVar9].limY;
				fVar12 = pWVar8[(int)uVar9].limZ;
				iVar3 = pWVar8[(int)uVar9].kind;
				value_00 = pWVar8[(int)uVar9].axis;
				value_01 = pWVar8[(int)uVar9].secondary;
				fVar18 = pWVar8[(int)uVar9].lowX;
				fVar19 = pWVar8[(int)uVar9].highX;
				pUVar10 = pWVar8[(int)uVar4].bone;
				value = pWVar8[(int)uVar4].body;
				__this_00 = UnityEngine_Component.get_gameObject(pUVar7);
				if ((__this_00 == null) || (__this_01 = UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<ConfigurableJoint>__), __this_01 == null)) goto LAB_02be1a78;
				UnityEngine_Joint.set_autoConfigureConnectedAnchor(__this_01,false);
				UnityEngine_Joint.set_connectedBody(__this_01,value);
				UnityEngine_Joint.set_anchor(__this_01, UnityEngine_Vector3.zeroVector);
				UVar20 = UnityEngine_Transform.get_position(pUVar7);
				if (pUVar10 == null) goto LAB_02be1a78;
				UVar20 = UnityEngine_Transform.InverseTransformPoint(pUVar10,UVar20);
				UnityEngine_Joint.set_connectedAnchor(__this_01,UVar20);
				pWVar8 = this.parts;
				if (pWVar8 == null) goto LAB_02be1a78;
				UVar20 = UnityEngine_Joint.get_connectedAnchor(__this_01);
				if ((uint)pWVar8.Length <= uVar9) goto LAB_02be1a7c;
				pWVar8[(int)uVar9].connectedAnchor.x = UVar20.x;
				pWVar8[(int)uVar9].connectedAnchor.y = UVar20.y;
				pWVar8[(int)uVar9].connectedAnchor.z = UVar20.z;
				UnityEngine_Joint.set_axis(__this_01,value_00);
				UnityEngine_ConfigurableJoint.set_secondaryAxis(__this_01,value_01);
				UnityEngine_ConfigurableJoint.set_zMotion(__this_01,0);
				UnityEngine_ConfigurableJoint.set_yMotion(__this_01,0);
				UnityEngine_ConfigurableJoint.set_xMotion(__this_01,0);
				UnityEngine_ConfigurableJoint.set_angularXMotion(__this_01,1);
				bVar5 = iVar3 != 3;
				UnityEngine_ConfigurableJoint.set_angularZMotion(__this_01,(uint)bVar5);
				method_00 = 0x0;
				UnityEngine_ConfigurableJoint.set_angularYMotion(__this_01,(uint)bVar5);
				fVar14 = fVar18;
				if (177.0 < fVar18) {
					fVar14 = 177.0;
				}
				if (fVar18 < -177.0) {
					fVar14 = -177.0;
				}
				UStack_b0.m_ContactDistance = 0.0;
				UStack_b0.m_Limit = 0.0;
				UStack_b0.m_Bounciness = 0.0;
				UnityEngine_SoftJointLimit.set_limit(&UStack_b0,fVar14);
				UnityEngine_SoftJointLimit.set_contactDistance(&UStack_b0,5.0);
				value_03.m_ContactDistance = UStack_b0.m_ContactDistance;
				value_03.m_Limit = UStack_b0.m_Limit;
				value_03.m_Bounciness = UStack_b0.m_Bounciness;
				UnityEngine_ConfigurableJoint.set_lowAngularXLimit(__this_01,value_03);
				fVar18 = fVar19;
				if (177.0 < fVar19) {
					fVar18 = 177.0;
				}
				if (fVar19 < -177.0) {
					fVar18 = -177.0;
				}
				UStack_b0.m_ContactDistance = 0.0;
				UStack_b0.m_Limit = 0.0;
				UStack_b0.m_Bounciness = 0.0;
				UnityEngine_SoftJointLimit.set_limit(&UStack_b0,fVar18);
				UnityEngine_SoftJointLimit.set_contactDistance(&UStack_b0,5.0);
				value_04.m_ContactDistance = UStack_b0.m_ContactDistance;
				value_04.m_Limit = UStack_b0.m_Limit;
				value_04.m_Bounciness = UStack_b0.m_Bounciness;
				UnityEngine_ConfigurableJoint.set_highAngularXLimit(__this_01,value_04);
				fVar18 = fVar13;
				if (177.0 < fVar13) {
					fVar18 = 177.0;
				}
				if (fVar13 < 0.0) {
					fVar18 = 0.0;
				}
				UStack_b0.m_ContactDistance = 0.0;
				UStack_b0.m_Limit = 0.0;
				UStack_b0.m_Bounciness = 0.0;
				UnityEngine_SoftJointLimit.set_limit(&UStack_b0,fVar18);
				UnityEngine_SoftJointLimit.set_contactDistance(&UStack_b0,5.0);
				value_05.m_ContactDistance = UStack_b0.m_ContactDistance;
				value_05.m_Limit = UStack_b0.m_Limit;
				value_05.m_Bounciness = UStack_b0.m_Bounciness;
				UnityEngine_ConfigurableJoint.set_angularYLimit(__this_01,value_05);
				UStack_b0.m_ContactDistance = 0.0;
				fVar13 = fVar12;
				if (177.0 < fVar12) {
					fVar13 = 177.0;
				}
				if (fVar12 < 0.0) {
					fVar13 = 0.0;
				}
				UStack_b0.m_Limit = 0.0;
				UStack_b0.m_Bounciness = 0.0;
				UnityEngine_SoftJointLimit.set_limit(&UStack_b0,fVar13);
				UnityEngine_SoftJointLimit.set_contactDistance(&UStack_b0,5.0);
				value_06.m_ContactDistance = UStack_b0.m_ContactDistance;
				value_06.m_Limit = UStack_b0.m_Limit;
				value_06.m_Bounciness = UStack_b0.m_Bounciness;
				UnityEngine_ConfigurableJoint.set_angularZLimit(__this_01,value_06);
				UStack_b8.m_Spring = 0.0;
				UStack_b8.m_Damper = 0.0;
				UnityEngine_SoftJointLimitSpring.set_spring(&UStack_b8,0.0);
				UnityEngine_SoftJointLimitSpring.set_damper(&UStack_b8,0.0);
				UnityEngine_ConfigurableJoint.set_angularXLimitSpring(__this_01,UStack_b8);
				UStack_b8.m_Spring = 0.0;
				UStack_b8.m_Damper = 0.0;
				UnityEngine_SoftJointLimitSpring.set_spring(&UStack_b8,0.0);
				UnityEngine_SoftJointLimitSpring.set_damper(&UStack_b8,0.0);
				UnityEngine_ConfigurableJoint.set_angularYZLimitSpring(__this_01,UStack_b8);
				fVar12 = Wardraft_Combat_CorpseView.JointInertia(this,uVar9,method_00);
				UnityEngine_ConfigurableJoint.set_rotationDriveMode(__this_01,1);
				UStack_c8.m_PositionSpring = 0.0;
				UStack_c8.m_PositionDamper = 0.0;
				UStack_c8.m_MaximumForce = 0.0;
				UStack_c8.m_UseAcceleration = 0;
				UnityEngine_JointDrive.set_positionSpring(&UStack_c8,0.0);
				UnityEngine_JointDrive.set_positionDamper(&UStack_c8,fVar12 * 1.5);
				UnityEngine_JointDrive.set_maximumForce(&UStack_c8,3.4028235e+38);
				value_02.m_MaximumForce = UStack_c8.m_MaximumForce;
				value_02.m_UseAcceleration = UStack_c8.m_UseAcceleration;
				value_02.m_PositionSpring = UStack_c8.m_PositionSpring;
				value_02.m_PositionDamper = UStack_c8.m_PositionDamper;
				UnityEngine_ConfigurableJoint.set_slerpDrive(__this_01,value_02);
				UnityEngine_ConfigurableJoint.set_targetRotation(__this_01, UnityEngine_Quaternion.identityQuaternion);
				UnityEngine_ConfigurableJoint.set_projectionMode(__this_01,1);
				UnityEngine_ConfigurableJoint.set_projectionDistance(__this_01,0.005);
				UnityEngine_ConfigurableJoint.set_projectionAngle(__this_01,3.0);
				UnityEngine_Joint.set_enablePreprocessing(__this_01,false);
				UnityEngine_Joint.set_massScale(__this_01,1.0);
				UnityEngine_Joint.set_connectedMassScale(__this_01,1.0);
				uVar9 = uVar9 + 1;
			} while (uVar1 != uVar9);
		}
		if (0 < (int)uVar1) {
			uVar9 = 0;
			do {
				pWVar8 = this.parts;
				if (pWVar8 == null) goto LAB_02be1a78;
				if ((uint)pWVar8.Length <= uVar9) {
		LAB_02be1a7c:
					ThrowIndexOutOfRangeException();
				}
				if (lVar6 == 0) goto LAB_02be1a78;
				if (*(uint *)(lVar6 + 0x18) <= uVar9) goto LAB_02be1a7c;
				pUVar7 = pWVar8[(int)uVar9].bone;
				if (pUVar7 == null) goto LAB_02be1a78;
				UnityEngine_Transform.set_rotation(pUVar7,*(lVar6 + (long)(int)uVar9 * 0x10 + 0x20));
				uVar9 = uVar9 + 1;
			} while (uVar1 != uVar9);
		}
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		return;
	}

	private float JointInertia(int i)
	{
		byte bVar1;
		byte bVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Rigidbody_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Wardraft_Combat_CorpseView_Part_array *pWVar5;
		UnityEngine_SphereCollider_c *pUVar6;
		UnityEngine_SphereCollider_o *__this_01;
		long lVar7;
		long lVar8;
		uint uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;

		pWVar5 = this.parts;
		if (pWVar5 != null) {
			if ((uint)pWVar5.Length <= (uint)i) {
		LAB_02be2f0c:
				ThrowIndexOutOfRangeException();
			}
			pUVar4 = pWVar5[i].bone;
			if (pUVar4 != null) {
				UVar17 = UnityEngine_Transform.get_position(pUVar4);
				pWVar5 = this.parts;
				if (pWVar5 != null) {
					lVar7 = 0;
					lVar8 = (long)i * 0x78;
					fVar16 = 0.0;
					do {
						if ((long)(int)pWVar5.Length <= i + lVar7) {
							return fVar16;
						}
						if (lVar7 == 0) {
		LAB_02be2d10:
							uVar9 = i + (int)lVar7;
							if ((uint)pWVar5.Length <= uVar9) goto LAB_02be2f0c;
							__this_00 = *(UnityEngine_Rigidbody_o **)((long)&pWVar5[0].body + lVar8);
							if (__this_00 == null) break;
							fVar10 = UnityEngine_Rigidbody.get_mass(__this_00);
							pWVar5 = this.parts;
							if (pWVar5 == null) break;
							if ((uint)pWVar5.Length <= uVar9) goto LAB_02be2f0c;
							__this_01 = *(UnityEngine_SphereCollider_o **) ((long)&pWVar5[0].collider + lVar8);
							fVar12 = 0.0;
							if (__this_01 != null) {
								pUVar6 = __this_01.klass;
								bVar1 = (pUVar6._2).naturalAligment;
								bVar2 = (UnityEngine_CapsuleCollider_TypeInfo._2).naturalAligment;
								if ((bVar1 < bVar2) || ((pUVar6._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_CapsuleCollider_TypeInfo)) {
									bVar2 = (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment;
									fVar12 = 0.0;
									if ((bVar2 <= bVar1) && ((pUVar6._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_SphereCollider_TypeInfo)) {
										fVar11 = UnityEngine_SphereCollider.get_radius(__this_01);
										fVar12 = UnityEngine_SphereCollider.get_radius(__this_01);
										fVar12 = fVar10 * 0.4 * fVar11 * fVar12;
									}
								}
								else {
									fVar12 = UnityEngine_CapsuleCollider.get_height(__this_01);
									fVar11 = UnityEngine_CapsuleCollider.get_height(__this_01);
									fVar13 = UnityEngine_CapsuleCollider.get_radius(__this_01);
									fVar14 = UnityEngine_CapsuleCollider.get_radius(__this_01);
									fVar12 = fVar10 * ((fVar12 * fVar11) / 12.0 + fVar13 * fVar14 * 0.25);
								}
							}
							pWVar5 = this.parts;
							if (pWVar5 == null) break;
							if ((uint)pWVar5.Length <= uVar9) goto LAB_02be2f0c;
							pUVar4 = *(UnityEngine_Transform_o **)((long)&pWVar5[0].bone + lVar8);
							if (pUVar4 == null) break;
							UVar18 = UnityEngine_Transform.get_lossyScale(pUVar4);
							fVar11 = UVar18.x;
							pWVar5 = this.parts;
							if (pWVar5 == null) break;
							method_00 = extraout_x1;
							if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(fVar11,UVar18.y,UVar18.z);
								method_00 = extraout_x1_00;
							}
							if ((uint)pWVar5.Length <= uVar9) goto LAB_02be2f0c;
							UVar18 = Wardraft_Combat_CorpseView.ColliderCenter( ((long)&pWVar5[0].bone + lVar8),method_00);
							fVar13 = UVar18.x - UVar17.x;
							fVar14 = UVar18.y - UVar17.y;
							fVar15 = UVar18.z - UVar17.z;
							fVar16 = fVar16 + fVar11 * fVar12 * fVar11 + fVar10 * (fVar15 * fVar15 + fVar13 * fVar13 + fVar14 * fVar14);
						}
						else {
							bVar3 = Wardraft_Combat_CorpseView.IsBelow(this,i + (int)lVar7,i,in_x3);
							if (bVar3) {
								pWVar5 = this.parts;
								if (pWVar5 != null) goto LAB_02be2d10;
								break;
							}
						}
						pWVar5 = this.parts;
						lVar7 = lVar7 + 1;
						lVar8 = lVar8 + 0x78;
					} while (pWVar5 != null);
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void SetSelfCollisions()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		undefined8 uVar5;
		System_Collections_Generic_List_ValueTuple_int__int___o *pSVar6;
		Wardraft_Combat_CorpseView_Part_array *pWVar7;
		System_ValueTuple_int__int__array *pSVar8;
		uint item2;
		uint item1;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Component_o *__this_01;
		UnityEngine_Vector3_o positionA;
		UnityEngine_Vector3_o positionB;
		UnityEngine_Quaternion_o rotationA;
		UnityEngine_Quaternion_o rotationB;
		undefined1 auVar9 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_f0;
		float fStack_d4;
		UnityEngine_Vector3_o UStack_d0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		auVar9._8_8_ = method;
		auVar9._0_8_ = this;
		uVar5 = auVar9._0_8_;
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		fStack_d4 = 0.0;
		pSVar6 = this.skippedPairs;
		if (pSVar6 != null) {
			pSVar6._size = 0;
			pSVar6._version = pSVar6._version + 1;
			uVar5 = 0;
			if (this.freePairs != null) {
				System_Collections_Generic_List<ValueTuple<int,_int>>.GetEnumerator(&SStack_f0,this.freePairs,  Method_System_Collections_Generic_List<ValueTuple<int,_int>>_GetEnumerator__);
				SStack_c0._index = SStack_f0._index;
				SStack_c0._version = SStack_f0._version;
				SStack_c0._list = SStack_f0._list;
				SStack_c0._current = SStack_f0._current;
				while( true ) {
					bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>_MoveNext__);
					if (!bVar3) {
						System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>_Dispose__);
						return;
					}
					pWVar7 = this.parts;
					uVar1 = (uint)pWVar7.Length;
					item1 = (uint)SStack_c0._current;
					item2 = (uint)((ulong)SStack_c0._current >> 0x20);
					__this_00 = pWVar7[(int)item1].collider;
					__this_01 =  pWVar7[(long)SStack_c0._current >> 0x20].collider;
					pUVar4 = UnityEngine_Component.get_transform(__this_00);
					positionA = UnityEngine_Transform.get_position(pUVar4);
					pUVar4 = UnityEngine_Component.get_transform(__this_00);
					rotationA = UnityEngine_Transform.get_rotation(pUVar4);
					if (__this_01 == null) break;
					pUVar4 = UnityEngine_Component.get_transform(__this_01);
					positionB = UnityEngine_Transform.get_position(pUVar4);
					pUVar4 = UnityEngine_Component.get_transform(__this_01);
					rotationB = UnityEngine_Transform.get_rotation(pUVar4);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Physics.ComputePenetration(__this_00,positionA,rotationA, __this_01,positionB,rotationB,&UStack_d0, &fStack_d4);
					UnityEngine_Physics.IgnoreCollision(__this_00,__this_01,bVar3);
					if (bVar3) {
						pSVar6 = this.skippedPairs;
						SStack_f0._list = 0x0;
						System_ValueTuple<int,_int>.ctor(&SStack_f0,item1,item2, Method_System_ValueTuple<int,_int>__ctor__);
						pMVar2 = Method_System_Collections_Generic_List<ValueTuple<int,_int>>_Add__;
						pSVar8 = pSVar6._items;
						pSVar6._version = pSVar6._version + 1;
						uVar1 = pSVar6._size;
						if (uVar1 < (uint)pSVar8.Length) {
							pSVar6._size = uVar1 + 1;
							pSVar8[(int)uVar1] = (System_ValueTuple_int__int__o)SStack_f0._list;
						}
						else {
							System_Collections_Generic_List<ValueTuple<int,_int>>.AddWithResize(pSVar6,(System_ValueTuple_int__int__o)SStack_f0._list, *(MethodInfo_3444E90 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(uVar5,auVar9._8_8_);
	}

	private void RestoreSeparatedPairs()
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_List_ValueTuple_int__int___o *__this_00;
		System_ValueTuple_int__int__o SVar3;
		UnityEngine_Rigidbody_o *pUVar4;
		Wardraft_Combat_CorpseView_Part_array *pWVar5;
		int index;
		UnityEngine_Collider_o *colliderB;
		UnityEngine_Collider_o *colliderA;
		uint uVar6;
		uint uVar7;
		long lVar8;
		UnityEngine_Vector3_o positionA;
		UnityEngine_Vector3_o positionB;
		UnityEngine_Quaternion_o rotationA;
		UnityEngine_Quaternion_o rotationB;
		float fStack_b4;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		fStack_b4 = 0.0;
		__this_00 = this.skippedPairs;
		if (__this_00 != null) {
			index = __this_00._size + -1;
			if (index < 0) {
				return;
			}
			do {
				SVar3 = System_Collections_Generic_List<ValueTuple<int,_int>>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<ValueTuple<int,_int>>_get_Item__);
				pWVar5 = this.parts;
				if (pWVar5 == null) break;
				uVar1 = (uint)pWVar5.Length;
				uVar6 = SVar3.Item1;
				if (uVar1 <= uVar6) {
		LAB_02be3288:
					ThrowIndexOutOfRangeException();
				}
				lVar8 = (long)SVar3 >> 0x20;
				uVar7 = SVar3.Item2;
				if (uVar1 <= uVar7) goto LAB_02be3288;
				pUVar4 = pWVar5[(int)uVar6].body;
				if (pUVar4 == null) break;
				colliderA = pWVar5[(int)uVar6].collider;
				colliderB = pWVar5[lVar8].collider;
				positionA = UnityEngine_Rigidbody.get_position(pUVar4);
				pWVar5 = this.parts;
				if (pWVar5 == null) break;
				if ((uint)pWVar5.Length <= uVar6) goto LAB_02be3288;
				pUVar4 = pWVar5[(int)uVar6].body;
				if (pUVar4 == null) break;
				rotationA = UnityEngine_Rigidbody.get_rotation(pUVar4);
				pWVar5 = this.parts;
				if (pWVar5 == null) break;
				if ((uint)pWVar5.Length <= uVar7) goto LAB_02be3288;
				pUVar4 = pWVar5[lVar8].body;
				if (pUVar4 == null) break;
				positionB = UnityEngine_Rigidbody.get_position(pUVar4);
				pWVar5 = this.parts;
				if (pWVar5 == null) break;
				if ((uint)pWVar5.Length <= uVar7) goto LAB_02be3288;
				pUVar4 = pWVar5[lVar8].body;
				if (pUVar4 == null) break;
				rotationB = UnityEngine_Rigidbody.get_rotation(pUVar4);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Physics.ComputePenetration(colliderA,positionA,rotationA,colliderB,positionB,rotationB,&UStack_b0, &fStack_b4);
				if (!bVar2) {
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Physics.IgnoreCollision(colliderA,colliderB,false);
					if (this.skippedPairs == null) break;
					System_Collections_Generic_List<ValueTuple<int,_int>>.RemoveAt(this.skippedPairs,index,  Method_System_Collections_Generic_List<ValueTuple<int,_int>>_RemoveAt__);
				}
				index = index + -1;
				if (index < 0) {
					return;
				}
				__this_00 = this.skippedPairs;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private void SeparateParts()
	{
		uint moved;
		float fVar1;
		float fVar2;
		Il2CppObject *pIVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		System_Collections_Generic_List_ValueTuple_int__int___o *__this_00;
		UnityEngine_Transform_o *pUVar8;
		uint uVar9;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_Vector3_o *pUVar10;
		MethodInfo *method_03;
		Wardraft_Combat_CorpseView_Part_array *pWVar11;
		Wardraft_Player_ArmIK_o *pWVar12;
		Wardraft_Player_ArmIK_o *pWVar13;
		uint uVar14;
		UnityEngine_Component_o *pUVar15;
		UnityEngine_Component_o *pUVar16;
		uint uVar17;
		long lVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o push;
		UnityEngine_Vector3_o push_00;
		UnityEngine_Vector3_o push_01;
		UnityEngine_Quaternion_o UVar23;
		UnityEngine_Quaternion_o UVar24;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		float fStack_e4;
		undefined1 auStack_e0 [12];
		float fStack_d4;
		UnityEngine_Vector3_o UStack_d0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		iVar7 = 0;
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		UStack_d0.z = 0.0;
		stack0xffffffffffffff28 = 0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		auStack_e0._0_4_ = 0.0;
		auStack_e0._4_4_ = 0.0;
		fStack_e4 = 0.0;
		do {
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			__this_00 = this.freePairs;
			if (iVar7 == 0x1e) {
				System_Collections_Generic_List<ValueTuple<int,_int>>.GetEnumerator(&SStack_100,__this_00,  Method_System_Collections_Generic_List<ValueTuple<int,_int>>_GetEnumerator__);
				SStack_c0._index = SStack_100._index;
				SStack_c0._version = SStack_100._version;
				SStack_c0._list = SStack_100._list;
				SStack_c0._current = SStack_100._current;
				while( true ) {
					bVar5 = System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>_MoveNext__);
					if (!bVar5) {
						System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>_Dispose__);
						Wardraft_Combat_CorpseView.ClampToLimits(this,method_01);
						return;
					}
					pWVar11 = this.parts;
					uVar9 = (uint)pWVar11.Length;
					uVar14 = (uint)SStack_c0._current;
					lVar18 = (long)SStack_c0._current >> 0x20;
					uVar17 = (uint)((ulong)SStack_c0._current >> 0x20);
					pUVar15 = pWVar11[(int)uVar14].collider;
					pUVar16 = pWVar11[lVar18].collider;
					pUVar8 = UnityEngine_Component.get_transform(pUVar15);
					UVar21 = UnityEngine_Transform.get_position(pUVar8);
					pUVar8 = UnityEngine_Component.get_transform(pUVar15);
					UVar23 = UnityEngine_Transform.get_rotation(pUVar8);
					if (pUVar16 == null) break;
					pUVar8 = UnityEngine_Component.get_transform(pUVar16);
					UVar22 = UnityEngine_Transform.get_position(pUVar8);
					pUVar8 = UnityEngine_Component.get_transform(pUVar16);
					UVar24 = UnityEngine_Transform.get_rotation(pUVar8);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar10 = auStack_e0;
					bVar5 = UnityEngine_Physics.ComputePenetration(pUVar15,UVar21,UVar23, pUVar16,UVar22,UVar24,pUVar10,&fStack_e4);
					if (bVar5) {
						pWVar11 = this.parts;
						if (pWVar11[(int)uVar14].arm != null) {
							iVar7 = Wardraft_Combat_CorpseView.ShoulderOf(this,uVar14,pUVar10);
							Wardraft_Combat_CorpseView.RestArm(this,iVar7,pUVar10);
							pWVar11 = this.parts;
						}
						if (pWVar11[lVar18].arm != null) {
							iVar7 = Wardraft_Combat_CorpseView.ShoulderOf(this,uVar17,pUVar10);
							Wardraft_Combat_CorpseView.RestArm(this,iVar7,pUVar10);
						}
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Physics.SyncTransforms();
					}
				}
				ThrowNullReferenceException();
			}
			System_Collections_Generic_List<ValueTuple<int,_int>>.GetEnumerator(&SStack_100,__this_00,  Method_System_Collections_Generic_List<ValueTuple<int,_int>>_GetEnumerator__);
			bVar5 = false;
			SStack_c0._index = SStack_100._index;
			SStack_c0._version = SStack_100._version;
			SStack_c0._list = SStack_100._list;
			SStack_c0._current = SStack_100._current;
			while (bVar4 = System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>_MoveNext__), pIVar3 = SStack_c0._current, bVar4) {
				pWVar11 = this.parts;
				uVar9 = (uint)pWVar11.Length;
				uVar14 = (uint)SStack_c0._current;
				lVar18 = (long)SStack_c0._current >> 0x20;
				uVar17 = (uint)((ulong)SStack_c0._current >> 0x20);
				pUVar15 = pWVar11[(int)uVar14].collider;
				pUVar16 = pWVar11[lVar18].collider;
				pUVar8 = UnityEngine_Component.get_transform(pUVar15);
				UVar21 = UnityEngine_Transform.get_position(pUVar8);
				pUVar8 = UnityEngine_Component.get_transform(pUVar15);
				UVar23 = UnityEngine_Transform.get_rotation(pUVar8);
				pUVar8 = UnityEngine_Component.get_transform(pUVar16);
				UVar22 = UnityEngine_Transform.get_position(pUVar8);
				pUVar8 = UnityEngine_Component.get_transform(pUVar16);
				UVar24 = UnityEngine_Transform.get_rotation(pUVar8);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar10 = &UStack_d0;
				method_03 = &fStack_d4;
				bVar4 = UnityEngine_Physics.ComputePenetration(pUVar15,UVar21,UVar23, pUVar16,UVar22,UVar24,pUVar10,(float *)method_03);
				if (bVar4) {
					pWVar11 = this.parts;
					uVar9 = (uint)pWVar11.Length;
					pWVar13 = pWVar11[(int)uVar14].arm;
					pWVar12 = pWVar11[lVar18].arm;
					if ((pWVar13 == null) || (pWVar12 == null)) {
						if (pWVar13 == null) {
							bVar5 = true;
							if (pWVar12 != null) {
								iVar6 = Wardraft_Combat_CorpseView.ShoulderOf(this,uVar17,pUVar10);
								bVar5 = true;
								fVar20 = fStack_d4 + 0.006;
								UVar21.x = -UStack_d0.x * fVar20;
								UVar21.z = fVar20 * -UStack_d0.z;
								UVar21.y = -UStack_d0.y * fVar20;
								Wardraft_Combat_CorpseView.TurnAbout(this,iVar6,uVar17,UVar21,method_03);
							}
						}
						else {
							iVar6 = Wardraft_Combat_CorpseView.ShoulderOf(this,uVar14,pUVar10);
							bVar5 = true;
							fVar20 = fStack_d4 + 0.006;
							UVar22.x = UStack_d0.x * fVar20;
							UVar22.y = UStack_d0.y * fVar20;
							UVar22.z = UStack_d0.z * fVar20;
							Wardraft_Combat_CorpseView.TurnAbout(this,iVar6,uVar14,UVar22,method_03);
						}
					}
					else if (pWVar13 == pWVar12) {
						moved = uVar14;
						if (pWVar11[(int)uVar14].kind <= pWVar11[lVar18].kind) {
							moved = uVar17;
						}
						fVar20 = UStack_d0.x;
						fVar1 = UStack_d0.y;
						fVar2 = UStack_d0.z;
						if (moved != uVar14) {
							fVar20 = -UStack_d0.x;
							fVar1 = -UStack_d0.y;
							fVar2 = -UStack_d0.z;
						}
						uVar9 = moved;
						if (pWVar11[(int)moved].kind == 4) {
							uVar9 = pWVar11[(int)moved].parent;
						}
						bVar5 = true;
						fVar19 = fStack_d4 + 0.006;
						push_01.x = fVar20 * fVar19;
						push_01.y = fVar1 * fVar19;
						push_01.z = fVar2 * fVar19;
						Wardraft_Combat_CorpseView.TurnAbout(this,uVar9,moved,push_01,method_03);
					}
					else {
						iVar6 = Wardraft_Combat_CorpseView.ShoulderOf(this,uVar14,pUVar10);
						fVar20 = fStack_d4 * 0.5 + 0.006;
						push.x = UStack_d0.x * fVar20;
						push.y = UStack_d0.y * fVar20;
						push.z = UStack_d0.z * fVar20;
						method_02 = ((ulong)pIVar3 & 0xffffffff);
						Wardraft_Combat_CorpseView.TurnAbout(this,iVar6,uVar14,push,method_03);
						iVar6 = Wardraft_Combat_CorpseView.ShoulderOf(this,uVar17,method_02);
						bVar5 = true;
						fVar20 = fStack_d4 * 0.5 + 0.006;
						push_00.x = -UStack_d0.x * fVar20;
						push_00.z = fVar20 * -UStack_d0.z;
						push_00.y = -UStack_d0.y * fVar20;
						Wardraft_Combat_CorpseView.TurnAbout(this,iVar6,uVar17,push_00,method_03);
					}
				}
			}
			System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>_Dispose__);
			Wardraft_Combat_CorpseView.ClampToLimits(this,method_00);
			if (!bVar5) {
				return;
			}
			iVar7 = iVar7 + 1;
		} while( true );
	}

	private int ShoulderOf(int i)
	{
		uint uVar1;
		ulong uVar2;
		Wardraft_Combat_CorpseView_Part_array *pWVar3;

		uVar2 = (ulong)(uint)i;
		if (0 < i) {
			pWVar3 = this.parts;
			do {
			} while ((pWVar3[uVar2].kind != 2) && (uVar1 = pWVar3[uVar2].parent, uVar2 = (ulong)uVar1, 0 < (int)uVar1));
		}
		return (int)uVar2;
	}

	private void TurnAbout(int pivotPart, int moved, Vector3 push)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Combat_CorpseView_Part_array *pWVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o fromDirection;
		UnityEngine_Vector3_o toDirection;

		pWVar1 = this.parts;
		if (pWVar1 != null) {
			if ((uint)pWVar1.Length <= (uint)pivotPart) {
		LAB_02be349c:
				ThrowIndexOutOfRangeException();
			}
			__this_00 = pWVar1[pivotPart].bone;
			if (__this_00 != null) {
				UVar2 = UnityEngine_Transform.get_position(__this_00);
				pWVar1 = this.parts;
				if (pWVar1 != null) {
					method_00 = extraout_x1;
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_00;
					}
					if ((uint)moved < (uint)pWVar1.Length) {
						UVar3 = Wardraft_Combat_CorpseView.ColliderCenter(pWVar1.m_Items + moved,method_00);
						fromDirection.x = UVar3.x - UVar2.x;
						fromDirection.y = UVar3.y - UVar2.y;
						fromDirection.z = UVar3.z - UVar2.z;
						if (1e-06 <= fromDirection.z * fromDirection.z + fromDirection.x * fromDirection.x + fromDirection.y * fromDirection.y) {
							toDirection.x = (push.x + UVar3.x) - UVar2.x;
							toDirection.y = (push.y + UVar3.y) - UVar2.y;
							toDirection.z = (push.z + UVar3.z) - UVar2.z;
							if (1e-06 <= toDirection.z * toDirection.z + toDirection.x * toDirection.x + toDirection.y * toDirection.y) {
								UnityEngine_Quaternion.FromToRotation(fromDirection,toDirection);
								UnityEngine_Transform.get_rotation(__this_00);
								if (pcRam0000000005e1b348 == (code *)0x0) {
									pcRam0000000005e1b348 = (code *)func_0x026009d0(&UNK_0118d6df /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b348)(__this_00,&stack0xffffffffffffffd0);
								return;
							}
						}
						return;
					}
					goto LAB_02be349c;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void RestArm(int shoulder)
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_CorpseView_Part_array *pWVar4;
		UnityEngine_Transform_o *__this_01;
		float fVar5;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Quaternion_o UVar13;
		float fVar6;
		float fVar7;
		float fVar8;

		if (shoulder < 1) {
			return;
		}
		pWVar4 = this.parts;
		if (pWVar4 != null) {
			iVar1 = shoulder + 2;
			if ((int)pWVar4.Length <= iVar1) {
				return;
			}
			if (0x7ffffffd < shoulder) {
				return;
			}
			do {
				uVar2 = (uint)pWVar4.Length;
				if (uVar2 <= (uint)shoulder) {
		LAB_02be3640:
					ThrowIndexOutOfRangeException();
				}
				uVar3 = pWVar4[shoulder].parent;
				if (uVar2 <= uVar3) goto LAB_02be3640;
				__this_00 = pWVar4[(int)uVar3].bone;
				if (__this_00 == null) break;
				__this_01 = pWVar4[shoulder].bone;
				UVar13 = UnityEngine_Transform.get_rotation(__this_00);
				fVar8 = UVar13.w;
				fVar7 = UVar13.z;
				fVar6 = UVar13.y;
				fVar5 = UVar13.x;
				pWVar4 = this.parts;
				if (pWVar4 == null) break;
				if ((uint)pWVar4.Length <= (uint)shoulder) goto LAB_02be3640;
				if (__this_01 == null) break;
				fVar12 = pWVar4[shoulder].refRel.z;
				fVar9 = pWVar4[shoulder].refRel.w;
				fVar10 = pWVar4[shoulder].refRel.x;
				fVar11 = pWVar4[shoulder].refRel.y;
				UVar13.w = ((fVar8 * fVar9 - fVar5 * fVar10) - fVar6 * fVar11) - fVar7 * fVar12;
				UVar13.z = (fVar5 * fVar11 + fVar8 * fVar12 + fVar7 * fVar9) - fVar6 * fVar10;
				UVar13.y = (fVar7 * fVar10 + fVar8 * fVar11 + fVar6 * fVar9) - fVar5 * fVar12;
				UVar13.x = (fVar6 * fVar12 + fVar8 * fVar10 + fVar5 * fVar9) - fVar7 * fVar11;
				UnityEngine_Transform.set_rotation(__this_01,UVar13);
				shoulder = shoulder + 1;
				if (iVar1 < shoulder) {
					return;
				}
				pWVar4 = this.parts;
			} while (pWVar4 != null);
		}
		ThrowNullReferenceException();
	}

	private void UnfoldArmsOutOfWorld(int mask)
	{
		float *pfVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		long lVar4;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		uint uVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		ulong uVar7;
		Wardraft_Combat_CorpseView_Part_array *pWVar8;
		ulong uVar9;
		int iVar10;
		ulong uVar11;
		int iVar12;
		float *pfVar13;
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
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_RaycastHit_o UStack_240;
		Wardraft_Combat_CorpseView_Part_o WStack_208;
		Wardraft_Combat_CorpseView_Part_o WStack_190;
		Wardraft_Combat_CorpseView_Part_o WStack_118;

		UStack_240.m_UV.y = 0.0;
		UStack_240.m_Collider = 0;
		UStack_240.m_UV.x = 0.0;
		UStack_240.m_Point.z = 0.0;
		UStack_240.m_Normal.x = 0.0;
		UStack_240.m_Point.x = 0.0;
		UStack_240.m_Point.y = 0.0;
		UStack_240.m_FaceID = 0;
		UStack_240.m_Distance = 0.0;
		UStack_240.m_Normal.y = 0.0;
		UStack_240.m_Normal.z = 0.0;
		pWVar8 = this.parts;
		if (pWVar8 != null) {
			uVar9 = 0;
			do {
				uVar11 = pWVar8.Length & 0xffffffff;
				iVar10 = (int)pWVar8.Length;
				if ((long)iVar10 <= (long)uVar9) {
					return;
				}
				if (uVar11 <= uVar9) goto LAB_02be0438;
				if (pWVar8[uVar9].kind == 2) {
					iVar12 = (int)(uVar9 + 2);
					if (iVar12 < iVar10) {
						func_0x05699ae0(&WStack_118,pWVar8.m_Items + uVar9,0x78);
						if ((uVar11 <= uVar9 + 1) || (func_0x05699ae0(&WStack_190,pWVar8.m_Items + (int)(uVar9 + 1),0x78), uVar11 <= uVar9 + 2)) goto LAB_02be0438;
						func_0x05699ae0(&WStack_208,pWVar8.m_Items + iVar12,0x78);
						bVar2 = Wardraft_Combat_CorpseView.ArmBlocked(this,&WStack_118,&WStack_190,&WStack_208,mask,in_x5);
						if (bVar2) {
							if (WStack_118.bone == null) break;
							UVar23 = UnityEngine_Transform.get_position(WStack_118.bone);
							pUVar3 = WStack_190.bone;
							if (WStack_190.bone == null) break;
							UVar24 = UnityEngine_Transform.get_position(WStack_190.bone);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar25 = UnityEngine_Transform.get_position(pUVar3);
							if (WStack_208.bone == null) break;
							UVar26 = UnityEngine_Transform.get_position(WStack_208.bone);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar8 = this.parts;
							if (pWVar8 == null) break;
							if ((int)pWVar8.Length == 0) {
		LAB_02be0438:
								ThrowIndexOutOfRangeException();
							}
							pUVar3 = pWVar8[0].bone;
							if (pUVar3 == null) break;
							fVar14 = this.torsoLength;
							UVar27 = UnityEngine_Transform.get_position(pUVar3);
							if (this.modelRoot == null) break;
							UVar28 = UnityEngine_Transform.get_up(this.modelRoot);
							fVar19 = UVar28.z;
							fVar18 = UVar28.y;
							fVar16 = UVar28.x;
							fVar22 = UVar23.y - UVar27.y;
							fVar21 = UVar23.x - UVar27.x;
							fVar15 = fVar19 * fVar19 + fVar16 * fVar16 + fVar18 * fVar18;
							fVar20 = UVar23.z - UVar27.z;
							if (UnityEngine_Mathf.Epsilon <= fVar15) {
								fVar17 = fVar20 * fVar19 + fVar21 * fVar16 + fVar22 * fVar18;
								fVar21 = fVar21 - (fVar16 * fVar17) / fVar15;
								fVar22 = fVar22 - (fVar18 * fVar17) / fVar15;
								fVar20 = fVar20 - (fVar19 * fVar17) / fVar15;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar16 = SQRT(fVar20 * fVar20 + fVar21 * fVar21 + fVar22 * fVar22);
							if (fVar16 <= 1e-05) {
								pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar21 = (pUVar6.zeroVector).x;
								fVar22 = (pUVar6.zeroVector).y;
								fVar20 = (pUVar6.zeroVector).z;
							}
							else {
								fVar21 = fVar21 / fVar16;
								fVar22 = fVar22 / fVar16;
								fVar20 = fVar20 / fVar16;
							}
							lVar4 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,6);
							if (this.modelRoot == null) break;
							UVar27 = UnityEngine_Transform.get_up(this.modelRoot);
							if (lVar4 == 0) break;
							if (*(int *)(lVar4 + 0x18) == 0) goto LAB_02be0438;
							*(float *)(lVar4 + 0x20) = -UVar27.x;
							*(float *)(lVar4 + 0x24) = -UVar27.y;
							*(float *)(lVar4 + 0x28) = -UVar27.z;
							if (this.modelRoot == null) break;
							UVar27 = UnityEngine_Transform.get_up(this.modelRoot);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar16 = fVar21 - UVar27.x;
							fVar18 = fVar22 - UVar27.y;
							fVar19 = fVar20 - UVar27.z;
							fVar15 = SQRT(fVar19 * fVar19 + fVar16 * fVar16 + fVar18 * fVar18);
							if (fVar15 <= 1e-05) {
								pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar16 = (pUVar6.zeroVector).x;
								fVar18 = (pUVar6.zeroVector).y;
								fVar19 = (pUVar6.zeroVector).z;
							}
							else {
								fVar16 = fVar16 / fVar15;
								fVar18 = fVar18 / fVar15;
								fVar19 = fVar19 / fVar15;
							}
							if (*(uint *)(lVar4 + 0x18) < 2) goto LAB_02be0438;
							*(float *)(lVar4 + 0x2c) = fVar16;
							*(float *)(lVar4 + 0x30) = fVar18;
							*(float *)(lVar4 + 0x34) = fVar19;
							if (this.modelRoot == null) break;
							UVar27 = UnityEngine_Transform.get_forward(this.modelRoot);
							if (*(uint *)(lVar4 + 0x18) < 3) goto LAB_02be0438;
							*(float *)(lVar4 + 0x38) = UVar27.x;
							*(float *)(lVar4 + 0x3c) = UVar27.y;
							*(float *)(lVar4 + 0x40) = UVar27.z;
							if (*(uint *)(lVar4 + 0x18) == 3) goto LAB_02be0438;
							*(float *)(lVar4 + 0x44) = fVar21;
							*(float *)(lVar4 + 0x48) = fVar22;
							*(float *)(lVar4 + 0x4c) = fVar20;
							if (this.modelRoot == null) break;
							UVar27 = UnityEngine_Transform.get_forward(this.modelRoot);
							if (*(uint *)(lVar4 + 0x18) < 5) goto LAB_02be0438;
							*(float *)(lVar4 + 0x50) = -UVar27.x;
							*(float *)(lVar4 + 0x54) = -UVar27.y;
							*(float *)(lVar4 + 0x58) = -UVar27.z;
							if (this.modelRoot == null) break;
							UVar27 = UnityEngine_Transform.get_up(this.modelRoot);
							uVar5 = (uint)*(ulong *)(lVar4 + 0x18);
							if (uVar5 < 6) goto LAB_02be0438;
							*(float *)(lVar4 + 0x5c) = UVar27.x;
							*(float *)(lVar4 + 0x60) = UVar27.y;
							*(float *)(lVar4 + 100) = UVar27.z;
							if (0 < (int)uVar5) {
								fVar19 = UVar23.z - UVar24.z;
								fVar15 = UVar25.x - UVar26.x;
								fVar16 = UVar23.x - UVar24.x;
								fVar18 = UVar23.y - UVar24.y;
								fVar21 = UVar25.y - UVar26.y;
								fVar20 = UVar25.z - UVar26.z;
								uVar11 = 0;
								uVar7 = *(ulong *)(lVar4 + 0x18) & 0xffffffff;
								pfVar13 = (float *)(lVar4 + 0x28);
								do {
									if (uVar7 <= uVar11) goto LAB_02be0438;
									pfVar1 = pfVar13 + -2;
									fVar17 = *pfVar13;
									fVar22 = this.torsoLength;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									method_00 = 0x1;
									UVar24.z = fVar17;
									UVar24.x = pfVar1[0];
									UVar24.y = pfVar1[1];
									bVar2 = UnityEngine_Physics.SphereCast(UVar23,fVar22 * 0.12,UVar24,&UStack_240, SQRT(fVar19 * fVar19 + fVar16 * fVar16 + fVar18 * fVar18) + SQRT(fVar20 * fVar20 + fVar15 * fVar15 + fVar21 * fVar21) + fVar14 * 0.62,mask,1);
									if (!bVar2) {
										UVar23.z = fVar17;
										UVar23.x = pfVar1[0];
										UVar23.y = pfVar1[1];
										Wardraft_Combat_CorpseView.Aim(this,&WStack_118,UVar23,method_00);
										UVar25.z = fVar17;
										UVar25.x = pfVar1[0];
										UVar25.y = pfVar1[1];
										Wardraft_Combat_CorpseView.Aim(this,&WStack_190,UVar25,method_00);
										UVar26.z = fVar17;
										UVar26.x = pfVar1[0];
										UVar26.y = pfVar1[1];
										Wardraft_Combat_CorpseView.Aim(this,&WStack_208,UVar26,method_00);
										break;
									}
									uVar7 = (ulong)*(uint *)(lVar4 + 0x18);
									uVar11 = uVar11 + 1;
									pfVar13 = pfVar13 + 3;
								} while ((long)uVar11 < (long)(int)*(uint *)(lVar4 + 0x18));
							}
						}
					}
				}
				pWVar8 = this.parts;
				uVar9 = uVar9 + 1;
			} while (pWVar8 != null);
		}
		ThrowNullReferenceException();
	}

	private bool ArmBlocked(in CorpseView.Part upper, in CorpseView.Part fore, in CorpseView.Part hand, int mask)
	{
		bool bVar1;
		byte bVar2;
		undefined4 uVar3;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Combat_CorpseView_Part_array *pWVar4;
		float fVar5;
		float fVar6;
		undefined8 unaff_d8;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o end;
		undefined8 uStack_38;

		uVar3 = (undefined4)((ulong)unaff_d8 >> 0x20);
		pWVar4 = this.parts;
		if (pWVar4 != null) {
			__this_00 = pWVar4[0].bone;
			if (__this_00 != null) {
				UVar7 = UnityEngine_Transform.get_position(__this_00);
				if (upper.bone != null) {
					UVar8 = UnityEngine_Transform.get_position(upper.bone);
					if (fore.bone != null) {
						UVar9 = UnityEngine_Transform.get_position(fore.bone);
						uStack_38 = CONCAT44(UVar9.x,(float)uStack_38);
						if (hand.bone != null) {
							UVar10 = UnityEngine_Transform.get_position(hand.bone);
							uStack_38 = CONCAT44(uStack_38._4_4_,UVar10.x);
							method_00 = extraout_x1;
							if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_00 = extraout_x1_00;
							}
							UVar11 = Wardraft_Combat_CorpseView.ColliderCenter(hand,method_00);
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Physics.Linecast(UVar7,UVar8,mask,1);
							if (!bVar1) {
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UVar7.y = UVar9.y;
								UVar7.x = (float)uStack_38._4_4_;
								UVar7.z = UVar9.z;
								bVar1 = UnityEngine_Physics.Linecast(UVar8,UVar7,mask,1);
								if (!bVar1) {
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UVar9.x = (float)uStack_38._4_4_;
									UVar8.y = UVar10.y;
									UVar8.x = (float)uStack_38;
									UVar8.z = UVar10.z;
									bVar1 = UnityEngine_Physics.Linecast(UVar9,UVar8,mask,1);
									if (!bVar1) {
										fVar6 = (float)uStack_38;
										fVar5 = UVar11.x - (float)uStack_38;
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UVar10.x = fVar6;
										end.y = UVar11.y + (UVar11.y - UVar10.y);
										end.x = UVar11.x + fVar5;
										end.z = UVar11.z + (UVar11.z - UVar10.z);
										bVar1 = UnityEngine_Physics.Linecast(UVar10,end,mask,1);
										if (!bVar1) {
											fVar6 = this.torsoLength;
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											uStack_38._4_4_ = uVar3;
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											uVar3 = FUN_054a8f40();
											uStack_38 = CONCAT44(uStack_38._4_4_,uVar3);
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (pcRam0000000005e1c3f0 == (code *)0x0) {
												pcRam0000000005e1c3f0 = (code *)func_0x026009d0(&UNK_0117ebba /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
											}
											bVar2 = (*pcRam0000000005e1c3f0) (fVar6 * 0.1,&uStack_38,&stack0xffffffffffffffb8,mask,1);
											return (bool)(bVar2 & 1);
										}
									}
								}
							}
							return true;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Aim(in CorpseView.Part p, Vector3 worldDir)
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Vector3_o fromDirection;

		fromDirection = Wardraft_Combat_CorpseView.BoneDirection(this,p,method);
		pUVar1 = p.bone;
		UnityEngine_Quaternion.FromToRotation(fromDirection,worldDir);
		if (p.bone != null) {
			UnityEngine_Transform.get_rotation(p.bone);
			if (pUVar1 != null) {
				if (pcRam0000000005e1b348 == (code *)0x0) {
					pcRam0000000005e1b348 = (code *)func_0x026009d0(&UNK_0118d6df /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b348)(pUVar1,&stack0xffffffffffffffd0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private Vector3 BoneDirection(in CorpseView.Part p)
	{
		byte bVar1;
		int iVar2;
		Wardraft_Combat_CorpseView_Part_o *extraout_x1;
		Wardraft_Combat_CorpseView_Part_o *extraout_x1_00;
		Wardraft_Combat_CorpseView_Part_o *method_00;
		UnityEngine_Vector3_o *pUVar3;
		float *pfVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		float *pfVar6;
		UnityEngine_CapsuleCollider_o *__this_00;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;

		method_00 = p;
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		UVar13 = Wardraft_Combat_CorpseView.ColliderCenter(p,method_00);
		if (p.bone != null) {
			UVar14 = UnityEngine_Transform.get_position(p.bone);
			__this_00 = p.collider;
			fVar7 = UVar13.x - UVar14.x;
			fVar11 = UVar13.y - UVar14.y;
			fVar9 = UVar13.z - UVar14.z;
			fVar8 = fVar7;
			fVar12 = fVar11;
			fVar10 = fVar9;
			if (__this_00 != null) {
				bVar1 = (UnityEngine_CapsuleCollider_TypeInfo._2).naturalAligment;
				if ((bVar1 <= (__this_00.klass._2).naturalAligment) && ((__this_00.klass._2).typeHierarchy[(ulong)bVar1 - 1] == UnityEngine_CapsuleCollider_TypeInfo)) {
					iVar2 = UnityEngine_CapsuleCollider.get_direction(__this_00);
					if (iVar2 == 0) {
						pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar3 = &pUVar5.rightVector;
						pfVar4 = &(pUVar5.rightVector).y;
						pfVar6 = &(pUVar5.rightVector).z;
					}
					else {
						iVar2 = UnityEngine_CapsuleCollider.get_direction(__this_00);
						if (iVar2 == 1) {
							pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
							pUVar3 = &pUVar5.upVector;
							pfVar4 = &(pUVar5.upVector).y;
							pfVar6 = &(pUVar5.upVector).z;
						}
						else {
							pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
							pUVar3 = &pUVar5.forwardVector;
							pfVar4 = &(pUVar5.forwardVector).y;
							pfVar6 = &(pUVar5.forwardVector).z;
						}
					}
					if (p.bone == null) goto LAB_02be3cc8;
					UVar13 = UnityEngine_Transform.TransformDirection(p.bone,pUVar3.x,*pfVar4,*pfVar6);
					fVar10 = UVar13.z;
					fVar12 = UVar13.y;
					fVar8 = UVar13.x;
					if (fVar9 * fVar10 + fVar7 * fVar8 + fVar11 * fVar12 < 0.0) {
						fVar8 = -fVar8;
						fVar12 = -fVar12;
						fVar10 = -fVar10;
					}
				}
			}
			fVar7 = fVar8 * fVar8 + fVar12 * fVar12 + fVar10 * fVar10;
			if (fVar7 <= 1e-08) {
				if (this.modelRoot == null) goto LAB_02be3cc8;
				UVar13 = UnityEngine_Transform.get_up(this.modelRoot);
				fVar10 = UVar13.z;
				fVar12 = UVar13.y;
				fVar8 = UVar13.x;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar7 = SQRT(fVar7);
				if (fVar7 <= 1e-05) {
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar8 = (pUVar5.zeroVector).x;
					fVar12 = (pUVar5.zeroVector).y;
					fVar10 = (pUVar5.zeroVector).z;
				}
				else {
					fVar8 = fVar8 / fVar7;
					fVar12 = fVar12 / fVar7;
					fVar10 = fVar10 / fVar7;
				}
			}
			UVar13.y = fVar12;
			UVar13.x = fVar8;
			UVar13.z = fVar10;
			return UVar13;
		}
		LAB_02be3cc8:
		ThrowNullReferenceException();
	}

	private static Vector3 ColliderCenter(in CorpseView.Part p)
	{
		byte bVar1;
		byte bVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_CapsuleCollider_o *this;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_CapsuleCollider_c *pUVar5;
		UnityEngine_Vector3_o UVar6;
		undefined8 uStack_40;
		float fStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		this = p.collider;
		if (this == null) {
		LAB_02be2fb0:
			pUVar4 = p.bone;
			if (pUVar4 != null) {
				fStack_28 = 0.0;
				fStack_30 = 0.0;
				fStack_2c = 0.0;
				if (pcRam0000000005e1b320 == (code *)0x0) {
					pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b320)(pUVar4,&fStack_30);
				UVar3.y = fStack_2c;
				UVar3.x = fStack_30;
				UVar3.z = fStack_28;
				return UVar3;
			}
		}
		else {
			pUVar5 = this.klass;
			bVar1 = (pUVar5._2).naturalAligment;
			bVar2 = (UnityEngine_CapsuleCollider_TypeInfo._2).naturalAligment;
			if ((bVar1 < bVar2) || ((pUVar5._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_CapsuleCollider_TypeInfo)) {
				bVar2 = (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment;
				if ((bVar1 < bVar2) || ((pUVar5._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_SphereCollider_TypeInfo)) goto LAB_02be2fb0;
				pUVar4 = p.bone;
				UVar6 = UnityEngine_SphereCollider.get_center(this);
				fStack_28 = UVar6.z;
				fStack_2c = UVar6.y;
				fStack_30 = UVar6.x;
			}
			else {
				pUVar4 = p.bone;
				UVar6 = UnityEngine_CapsuleCollider.get_center(this);
				fStack_28 = UVar6.z;
				fStack_2c = UVar6.y;
				fStack_30 = UVar6.x;
			}
			if (pUVar4 != null) {
				fStack_38 = 0.0;
				uStack_40 = 0;
				if (pcRam0000000005e1b3c0 == (code *)0x0) {
					pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b3c0)(pUVar4,&fStack_30,&uStack_40);
				UVar6.z = fStack_38;
				UVar6.x = (float)(undefined4)uStack_40;
				UVar6.y = (float)uStack_40._4_4_;
				return UVar6;
			}
		}
		ThrowNullReferenceException();
	}

	private void LiftOutOfWorld(int mask)
	{
		undefined8 *puVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		bool bVar6;
		uint uVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Combat_CorpseView_Part_array *pWVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		ulong uVar11;
		long lVar12;
		ulong uVar13;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Collider_array *pUVar14;
		UnityEngine_Object_o *pUVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o worldPosition;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Quaternion_o rotationB;
		int iStack_118;
		float fStack_f4;
		float fStack_f0;
		float fStack_ec;
		UnityEngine_Bounds_o UStack_d0;
		float fStack_b4;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		fStack_b4 = 0.0;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		iStack_118 = 0;
		while( true ) {
			pWVar9 = this.parts;
			if (pWVar9 == null) break;
			uVar13 = 0;
			pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_f0 = (pUVar10.zeroVector).z;
			fStack_ec = (pUVar10.zeroVector).y;
			fStack_f4 = (pUVar10.zeroVector).x;
			while (uVar7 = (uint)pWVar9.Length, (long)uVar13 < (long)(int)uVar7) {
				if (uVar7 <= uVar13) {
		LAB_02be12f8:
					ThrowIndexOutOfRangeException();
				}
				if ((uint)pWVar9[uVar13].kind < 2) {
					__this_00 = pWVar9[uVar13].collider;
					if (__this_00 == null) goto LAB_02be12f4;
					UnityEngine_Collider.get_bounds(&UStack_d0,__this_00);
					fVar5 = UStack_d0.m_Extents.y;
					fVar4 = UStack_d0.m_Center.z;
					fVar3 = UStack_d0.m_Center.y;
					fVar2 = UStack_d0.m_Center.x;
					UVar19.y = UStack_d0.m_Extents.y;
					UVar19.x = UStack_d0.m_Extents.x;
					UVar19.z = UStack_d0.m_Extents.z;
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar14 = Wardraft_Combat_CorpseView.overlap;
					UVar21 = UnityEngine_Quaternion.identityQuaternion;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar20.y = fVar3;
					UVar20.x = fVar2;
					UVar20.z = fVar4;
					uVar7 = UnityEngine_Physics.OverlapBoxNonAlloc(UVar20,UVar19,pUVar14,UVar21,mask,1);
					if (0 < (int)uVar7) {
						uVar11 = 0;
						lVar12 = 0x20;
		LAB_02be0f68:
						if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar14 = Wardraft_Combat_CorpseView.overlap;
						if (pUVar14 == null) goto LAB_02be12f4;
						if ((uint)pUVar14.Length <= uVar11) goto LAB_02be12f8;
						puVar1 = (undefined8 *)((long)pUVar14.m_Items + lVar12 + -0x20);
						pUVar15 = *puVar1;
						*puVar1 = 0;
						func_0x026009b8(puVar1,0);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Equality(pUVar15,null);
						if (!bVar6) {
							if (pUVar15 != null) {
								if (((byte)UnityEngine_TerrainCollider_TypeInfo[0x130] <= (pUVar15.klass._2).naturalAligment) && ((pUVar15.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] == UnityEngine_TerrainCollider_TypeInfo)) {
									pUVar15 =  UnityEngine_Component.GetComponent<object>(pUVar15,  Method_UnityEngine_Component_GetComponent<Terrain>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar6 = UnityEngine_Object.op_Equality(pUVar15,null);
									if (bVar6) goto LAB_02be1164;
									if (pUVar15 == null) goto LAB_02be12f4;
									worldPosition.y = fVar3;
									worldPosition.x = fVar2;
									worldPosition.z = fVar4;
									fVar16 = UnityEngine_Terrain.SampleHeight(pUVar15,worldPosition);
									pUVar8 = UnityEngine_Component.get_transform(pUVar15);
									if (pUVar8 == null) goto LAB_02be12f4;
									UVar19 = UnityEngine_Transform.get_position(pUVar8);
									fVar16 = fVar16 + UVar19.y;
									if ((fVar3 - fVar5 < fVar16) && (fVar16 = (fVar16 - (fVar3 - fVar5)) + 0.01, fStack_ec <= fVar16)) {
										fStack_ec = fVar16;
									}
									goto LAB_02be1164;
								}
							}
							pUVar8 = UnityEngine_Component.get_transform(__this_00);
							if (pUVar8 == null) goto LAB_02be12f4;
							UVar19 = UnityEngine_Transform.get_position(pUVar8);
							pUVar8 = UnityEngine_Component.get_transform(__this_00);
							if (((pUVar8 == null) || (UVar21 = UnityEngine_Transform.get_rotation(pUVar8), pUVar15 == null)) || (pUVar8 = UnityEngine_Component.get_transform(pUVar15), pUVar8 == null)) goto LAB_02be12f4;
							UVar20 = UnityEngine_Transform.get_position(pUVar8);
							pUVar8 = UnityEngine_Component.get_transform(pUVar15);
							if (pUVar8 == null) goto LAB_02be12f4;
							rotationB = UnityEngine_Transform.get_rotation(pUVar8);
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = UnityEngine_Physics.ComputePenetration(__this_00,UVar19,UVar21, pUVar15,UVar20,rotationB,&UStack_b0, &fStack_b4);
							if (bVar6) {
								fVar18 = fStack_b4 + 0.005;
								fVar16 = UStack_b0.x * fVar18;
								fVar17 = UStack_b0.y * fVar18;
								fVar18 = UStack_b0.z * fVar18;
								if (fStack_f0 * fStack_f0 + fStack_ec * fStack_ec + fStack_f4 * fStack_f4 < fVar18 * fVar18 + fVar16 * fVar16 + fVar17 * fVar17) {
									fStack_f4 = fVar16;
									fStack_f0 = fVar18;
									fStack_ec = fVar17;
								}
							}
						}
		LAB_02be1164:
						uVar11 = uVar11 + 1;
						lVar12 = lVar12 + 8;
						if (uVar7 == uVar11) goto LAB_02be1218;
						goto LAB_02be0f68;
					}
				}
		LAB_02be1218:
				uVar13 = uVar13 + 1;
				pWVar9 = this.parts;
				if (pWVar9 == null) goto LAB_02be12f4;
			}
			if (fStack_f0 * fStack_f0 + fStack_ec * fStack_ec + fStack_f4 * fStack_f4 < 1e-08) {
				return;
			}
			pUVar8 = this.modelRoot;
			if (pUVar8 == null) break;
			UVar19 = UnityEngine_Transform.get_position(pUVar8);
			value.x = fStack_f4 + UVar19.x;
			value.y = fStack_ec + UVar19.y;
			value.z = fStack_f0 + UVar19.z;
			UnityEngine_Transform.set_position(pUVar8,value);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			iStack_118 = iStack_118 + 1;
			if (iStack_118 == 4) {
				return;
			}
		}
		LAB_02be12f4:
		ThrowNullReferenceException();
	}

	private void ClearJoints()
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *x_00;
		Wardraft_Combat_CorpseView_Part_array *pWVar4;
		ulong uVar5;
		Wardraft_Combat_CorpseView_Part_o *pWVar6;

		pWVar4 = this.parts;
		if ((pWVar4 != null) && (0 < (int)pWVar4.Length)) {
			uVar5 = 0;
			uVar3 = pWVar4.Length & 0xffffffff;
			pWVar6 = pWVar4.m_Items;
			do {
				x_00 = pWVar6.bone;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
				x = 0x0;
				if (bVar2) {
					x =  UnityEngine_Component.GetComponent<object>(x_00, Method_UnityEngine_Component_GetComponent<Joint>__);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.DestroyImmediate(x);
				}
				uVar1 = (uint)pWVar4.Length;
				uVar3 = (ulong)uVar1;
				uVar5 = uVar5 + 1;
				pWVar6 = pWVar6 + 1;
			} while ((long)uVar5 < (long)(int)uVar1);
		}
		return;
	}

	private void SetKinematic(bool kinematic)
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Object_o *x;
		int value;
		Wardraft_Combat_CorpseView_Part_array *pWVar4;
		ulong uVar5;
		UnityEngine_Rigidbody_o **ppUVar6;

		pWVar4 = this.parts;
		if ((pWVar4 != null) && (0 < (int)pWVar4.Length)) {
			uVar5 = 0;
			uVar3 = pWVar4.Length & 0xffffffff;
			ppUVar6 = &pWVar4[0].body;
			do {
				x = *ppUVar6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if (kinematic) {
						bVar2 = UnityEngine_Rigidbody.get_isKinematic(x);
						if (!bVar2) {
							UnityEngine_Rigidbody.set_velocity(x, UnityEngine_Vector3.zeroVector);
							UnityEngine_Rigidbody.set_angularVelocity(x, UnityEngine_Vector3.zeroVector);
						}
						value = 0;
						bVar2 = true;
					}
					else {
						bVar2 = false;
						value = 1;
					}
					UnityEngine_Rigidbody.set_isKinematic(x,bVar2);
					UnityEngine_Rigidbody.set_interpolation(x,value);
				}
				uVar1 = (uint)pWVar4.Length;
				uVar3 = (ulong)uVar1;
				uVar5 = uVar5 + 1;
				ppUVar6 = ppUVar6 + 0xf;
			} while ((long)uVar5 < (long)(int)uVar1);
		}
		return;
	}

	public void Hide()
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		System_Action_CorpseView__o *pSVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		if (this.active != false) {
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
			}
			pSVar2 = Wardraft_Combat_CorpseView.Hidden;
			if (pSVar2 != null) {
				in_x2 = pSVar2.method;
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,this);
			}
		}
		this.active = false;
		this.driven = false;
		this.driveFinal = false;
		this.drivenSeq = -1;
		this.pendingFinal = false;
		Wardraft_Combat_CorpseView.SetKinematic(this,true,in_x2);
		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 != null) {
			UnityEngine_GameObject.SetActive(__this_00,false);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fStack_2c = (pUVar3.zeroVector).y;
				fStack_28 = (pUVar3.zeroVector).z;
				fStack_30 = (pUVar3.zeroVector).x;
				if (pcRam0000000005e1b328 == (code *)0x0) {
					pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b328)(pUVar1,&fStack_30);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Quaternion_o *pUVar2;
		undefined4 *puVar3;
		undefined4 *puVar4;
		int iVar5;
		bool bVar6;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		System_Action_CorpseView__o *pSVar7;
		Wardraft_Combat_CorpseView_Part_array *pWVar8;
		UnityEngine_Vector3_array *pUVar9;
		UnityEngine_Vector3_array *pUVar10;
		UnityEngine_Quaternion_array *pUVar11;
		UnityEngine_Quaternion_array *pUVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_Rigidbody_o *__this_02;
		long lVar14;
		uint uVar15;
		uint uVar16;
		long lVar17;
		long lVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		undefined8 uVar23;
		float fVar24;
		float fVar25;
		undefined8 uVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Quaternion_o UVar28;
		UnityEngine_Quaternion_o b;

		if (this.active != false) {
			fVar19 = UnityEngine_Time.get_time();
			fVar19 = fVar19 - this.startTime;
			if (this.driven == false) {
				if ((this.pendingFinal != false) && ((3.0 < fVar19 || (this.frozen != false)))) {
					Wardraft_Combat_CorpseView.StartFinalBlend(this,method_00);
				}
				fVar21 = UnityEngine_Time.get_time();
				if ((this.frozen == false) && (fVar21 = fVar21 - this.settleFrom, 1.5 < fVar21)) {
					pWVar8 = this.parts;
					if (pWVar8 == null) goto LAB_02be4398;
					uVar15 = (uint)pWVar8.Length;
					if (0 < (int)uVar15) {
						uVar16 = 0;
						do {
							if (uVar15 <= uVar16) goto LAB_02be439c;
							__this_02 = pWVar8[(int)uVar16].body;
							if (__this_02 == null) goto LAB_02be4398;
							UVar27 = UnityEngine_Rigidbody.get_velocity(__this_02);
							if ((0.01 < UVar27.z * UVar27.z + UVar27.x * UVar27.x + UVar27.y * UVar27.y) || (UVar27 = UnityEngine_Rigidbody.get_angularVelocity(__this_02), 0.05 < UVar27.z * UVar27.z + UVar27.x * UVar27.x + UVar27.y * UVar27.y)) {
								if (fVar21 <= 4.0) goto LAB_02be4338;
								break;
							}
							uVar15 = (uint)pWVar8.Length;
							uVar16 = uVar16 + 1;
						} while ((int)uVar16 < (int)uVar15);
					}
					Wardraft_Combat_CorpseView.SetKinematic(this,true,in_x2);
					this.frozen = true;
				}
			}
			else if (this.driveFinal == false) {
				fVar20 = UnityEngine_Time.get_time();
				pWVar8 = this.parts;
				fVar20 = fVar20 - this.driveStart;
				fVar20 = fVar20 + fVar20;
				fVar21 = fVar20;
				if (1.0 < fVar20) {
					fVar21 = 1.0;
				}
				if (fVar20 < 0.0) {
					fVar21 = 0.0;
				}
				if (pWVar8 != null) {
					fVar21 = fVar21 * fVar21 * (3.0 - (fVar21 + fVar21));
					lVar14 = 0;
					uVar15 = 0;
					lVar17 = 0x20;
					lVar18 = 0x2c;
					do {
						uVar16 = (uint)pWVar8.Length;
						if (((int)uVar16 <= (int)uVar15) || (this.driveCount <= (int)uVar15)) {
							fVar21 = UnityEngine_Time.get_time();
							if (fVar21 - this.driveStart < 0.5) goto LAB_02be4338;
							pWVar8 = this.parts;
							if (pWVar8 != null) {
								lVar14 = 0;
								lVar18 = 0;
								uVar15 = 0;
								lVar17 = 0x20;
								goto LAB_02be4194;
							}
							break;
						}
						if (uVar16 <= uVar15) goto LAB_02be439c;
						pUVar9 = this.fromP;
						if (pUVar9 == null) break;
						if ((uint)pUVar9.Length <= uVar15) goto LAB_02be439c;
						pUVar10 = this.toP;
						if (pUVar10 == null) break;
						if ((uint)pUVar10.Length <= uVar15) goto LAB_02be439c;
						pUVar11 = this.fromQ;
						if (pUVar11 == null) break;
						if ((uint)pUVar11.Length <= uVar15) goto LAB_02be439c;
						pUVar12 = this.toQ;
						if (pUVar12 == null) break;
						if ((uint)pUVar12.Length <= uVar15) goto LAB_02be439c;
						pUVar13 = *(UnityEngine_Transform_o **)((long)pWVar8.m_Items + lVar17 + -0x20);
						puVar3 = (undefined4 *) ((long)&(((pUVar11.m_Items + -2)).obj).klass + lVar18);
						puVar4 = (undefined4 *) ((long)&(((pUVar12.m_Items + -2)).obj).klass + lVar18);
						UVar28.z = puVar3[-1];
						UVar28.w = *puVar3;
						b.z = puVar4[-1];
						b.w = *puVar4;
						uVar23 = *(undefined8 *)((long)&pUVar9[0].x + lVar14);
						fVar20 = *(float *)((long)&pUVar9[0].z + lVar14);
						uVar26 = *(undefined8 *)((long)&pUVar10[0].x + lVar14);
						fVar25 = *(float *)((long)&pUVar10[0].z + lVar14);
						UVar28._0_8_ = *(undefined8 *)(puVar3 + -3);
						b._0_8_ = *(undefined8 *)(puVar4 + -3);
						UVar28 = UnityEngine_Quaternion.SlerpUnclamped(UVar28,b,fVar21);
						if (pUVar13 == null) break;
						fVar22 = (float)uVar23;
						fVar24 = (float)((ulong)uVar23 >> 0x20);
						UVar27.x = fVar22 + fVar21 * ((float)uVar26 - fVar22);
						UVar27.z = fVar20 + fVar21 * (fVar25 - fVar20);
						uVar15 = uVar15 + 1;
						lVar17 = lVar17 + 0x78;
						lVar18 = lVar18 + 0x10;
						lVar14 = lVar14 + 0xc;
						UVar27.y = fVar24 + fVar21 * ((float)((ulong)uVar26 >> 0x20) - fVar24);
						UnityEngine_Transform.SetPositionAndRotation(pUVar13,UVar27,UVar28);
						pWVar8 = this.parts;
					} while (pWVar8 != null);
				}
				goto LAB_02be4398;
			}
		LAB_02be4338:
			if (this.lifetime + 10.0 <= fVar19) {
				if (this.active != false) {
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = Wardraft_Combat_CorpseView.Hidden;
					if (pSVar7 != null) {
						in_x2 = pSVar7.method;
						(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,this);
					}
				}
				this.active = false;
				this.driven = false;
				this.driveFinal = false;
				this.drivenSeq = -1;
				this.pendingFinal = false;
				Wardraft_Combat_CorpseView.SetKinematic(this,true,in_x2);
				__this_00 = UnityEngine_Component.get_gameObject(this);
				if (__this_00 != null) {
					UnityEngine_GameObject.SetActive(__this_00,false);
					pUVar13 = UnityEngine_Component.get_transform(this);
					if (pUVar13 != null) {
						if (pcRam0000000005e1b328 == (code *)0x0) {
							pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
						}
						(*pcRam0000000005e1b328)(pUVar13,&stack0xffffffffffffffd0);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
		LAB_02be4194:
		do {
			uVar16 = (uint)pWVar8.Length;
			if (((int)uVar16 <= (int)uVar15) || (this.driveCount <= (int)uVar15)) {
				this.driveFinal = true;
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar5 = Wardraft_Combat_CorpseView._FinalLocks_k__BackingField;
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_CorpseView._FinalLocks_k__BackingField = iVar5 + 1;
				__this_01 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				in_x2 = 0x0;
				bVar6 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (!bVar6) goto LAB_02be4338;
				if (__this_01 != null) {
					Wardraft_Combat_Gore_GoreHeadView.SettleAtFinalPose(__this_01);
					goto LAB_02be4338;
				}
				break;
			}
			if (uVar16 <= uVar15) {
		LAB_02be439c:
				ThrowIndexOutOfRangeException();
			}
			pUVar9 = this.toP;
			if (pUVar9 == null) break;
			if ((uint)pUVar9.Length <= uVar15) goto LAB_02be439c;
			pUVar11 = this.toQ;
			if (pUVar11 == null) break;
			if ((uint)pUVar11.Length <= uVar15) goto LAB_02be439c;
			pUVar13 = *(UnityEngine_Transform_o **)((long)pWVar8.m_Items + lVar17 + -0x20);
			if (pUVar13 == null) break;
			pUVar1 = ((long)&pUVar9[0].x + lVar14);
			pUVar2 = ((long)&pUVar11[0].x + lVar18);
			uVar15 = uVar15 + 1;
			lVar17 = lVar17 + 0x78;
			lVar18 = lVar18 + 0x10;
			lVar14 = lVar14 + 0xc;
			UnityEngine_Transform.SetPositionAndRotation(pUVar13,*pUVar1,*pUVar2);
			pWVar8 = this.parts;
		} while (pWVar8 != null);
		LAB_02be4398:
		ThrowNullReferenceException();
	}

	public bool get_IsDriven()
	{
		return this.driven;
	}

	public bool get_IsLockedFinal()
	{
		if (this.driven != false) {
			return this.driveFinal != false;
		}
		return false;
	}

	public Vector3 get_TorsoPosition()
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Combat_CorpseView_Part_array *pWVar3;
		undefined8 uStack_30;
		float fStack_28;

		pWVar3 = this.parts;
		if (pWVar3 == null) {
			pUVar2 = UnityEngine_Component.get_transform(this);
		}
		else {
			pUVar2 = pWVar3[0].bone;
		}
		if (pUVar2 != null) {
			fStack_28 = 0.0;
			uStack_30 = 0;
			if (pcRam0000000005e1b320 == (code *)0x0) {
				pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b320)(pUVar2,&uStack_30);
			UVar1.z = fStack_28;
			UVar1.x = (float)(undefined4)uStack_30;
			UVar1.y = (float)uStack_30._4_4_;
			return UVar1;
		}
		ThrowNullReferenceException();
	}

	public int ReadPose(Vector3[] p, Quaternion[] q)
	{
		uint uVar1;
		uint uVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Combat_CorpseView_Part_array *pWVar4;
		uint uVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Quaternion_o UVar7;

		pWVar4 = this.parts;
		if (pWVar4 == null) {
			return 0;
		}
		if ((p != null) && (q != null)) {
			uVar5 = (uint)p.Length;
			uVar2 = (uint)q.Length;
			uVar1 = (uint)pWVar4.Length;
			if ((int)uVar2 <= (int)uVar5) {
				uVar5 = uVar2;
			}
			if ((int)uVar5 <= (int)uVar1) {
				uVar1 = uVar5;
			}
			if ((int)uVar1 < 1) {
				return uVar1;
			}
			uVar5 = 0;
			do {
				if ((uint)pWVar4.Length <= uVar5) {
		LAB_02be480c:
					ThrowIndexOutOfRangeException();
				}
				pUVar3 = pWVar4[(int)uVar5].bone;
				if (pUVar3 == null) break;
				UVar6 = UnityEngine_Transform.get_position(pUVar3);
				if ((uint)p.Length <= uVar5) goto LAB_02be480c;
				p[(int)uVar5].x = UVar6.x;
				p[(int)uVar5].y = UVar6.y;
				p[(int)uVar5].z = UVar6.z;
				pWVar4 = this.parts;
				if (pWVar4 == null) break;
				if ((uint)pWVar4.Length <= uVar5) goto LAB_02be480c;
				pUVar3 = pWVar4[(int)uVar5].bone;
				if (pUVar3 == null) break;
				UVar7 = UnityEngine_Transform.get_rotation(pUVar3);
				if ((uint)q.Length <= uVar5) goto LAB_02be480c;
				q[(int)uVar5].x = UVar7.x;
				q[(int)uVar5].y = UVar7.y;
				q[(int)uVar5].z = UVar7.z;
				q[(int)uVar5].w = UVar7.w;
				if (uVar1 == uVar5 + 1) {
					return uVar1;
				}
				pWVar4 = this.parts;
				uVar5 = uVar5 + 1;
			} while (pWVar4 != null);
		}
		ThrowNullReferenceException();
	}

	public bool DriveTo(Vector3[] p, Quaternion[] q, int n, int seq, bool final)
	{
		ulong uVar1;
		undefined8 *puVar2;
		int iVar3;
		UnityEngine_Quaternion_o *pUVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_array *extraout_x1;
		UnityEngine_Vector3_array *extraout_x1_00;
		UnityEngine_Vector3_array *method_00;
		bool bVar7;
		ulong uVar8;
		float *pfVar9;
		long lVar10;
		UnityEngine_Vector3_array *pUVar11;
		UnityEngine_Quaternion_array *pUVar12;
		float fVar13;

		method_00 = p;
		bVar7 = false;
		if (this.parts != null) {
			if (((this.active == false) || ((int)this.parts.Length != n)) || ((iVar3 = this.drivenSeq, -1 < iVar3 && ((iVar3 == seq || (30000 < (seq - iVar3 & 0xffffU))))))) {
				bVar7 = false;
			}
			else {
				this.drivenSeq = seq;
				if (final) {
					this.driveCount = n;
					if (0 < n) {
						if (p == null) {
		LAB_02be4a34:
							ThrowNullReferenceException();
						}
						pfVar9 = &p[0].z;
						lVar10 = 0x20;
						uVar8 = 0;
						do {
							if ((uint)p.Length <= uVar8) {
		LAB_02be4a30:
								ThrowIndexOutOfRangeException();
							}
							pUVar11 = this.toP;
							if (pUVar11 == null) goto LAB_02be4a34;
							if ((uint)pUVar11.Length <= uVar8) goto LAB_02be4a30;
							fVar13 = *pfVar9;
							puVar2 = (undefined8 *)((long)pUVar11.m_Items + lVar10 + -0x20);
							*puVar2 = *(undefined8 *)(pfVar9 + -2);
							*(float *)(puVar2 + 1) = fVar13;
							if (q == null) goto LAB_02be4a34;
							if ((uint)q.Length <= uVar8) goto LAB_02be4a30;
							pUVar12 = this.toQ;
							if (pUVar12 == null) goto LAB_02be4a34;
							if ((uint)pUVar12.Length <= uVar8) goto LAB_02be4a30;
							pUVar4 = q.m_Items + uVar8;
							fVar13 = pUVar4.w;
							fVar5 = pUVar4.x;
							fVar6 = pUVar4.y;
							uVar1 = uVar8 + 1;
							pfVar9 = pfVar9 + 3;
							lVar10 = lVar10 + 0xc;
							pUVar12[uVar8].z = pUVar4.z;
							pUVar12[uVar8].w = fVar13;
							pUVar12[uVar8].x = fVar5;
							pUVar12[uVar8].y = fVar6;
							uVar8 = uVar1;
						} while ((uint)n != uVar1);
					}
					this.pendingFinal = true;
					if (((this.driven != false) || (this.frozen != false)) || (fVar13 = UnityEngine_Time.get_time(), method_00 = extraout_x1_00, 3.0 < fVar13 - this.startTime)) {
						Wardraft_Combat_CorpseView.StartFinalBlend(this,method_00);
					}
					bVar7 = true;
				}
				else {
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar3 = Wardraft_Combat_CorpseView._StreamIgnored_k__BackingField;
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = false;
					Wardraft_Combat_CorpseView._StreamIgnored_k__BackingField = iVar3 + 1;
				}
			}
		}
		return bVar7;
	}

	private void StartFinalBlend()
	{
		float *pfVar1;
		float *pfVar2;
		int iVar3;
		Wardraft_Combat_CorpseView_c *pWVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *in_x2;
		Wardraft_Combat_CorpseView_Part_array *pWVar6;
		UnityEngine_Vector3_array *pUVar7;
		long lVar8;
		uint uVar9;
		long lVar10;
		long lVar11;
		UnityEngine_Vector3_array *pUVar12;
		UnityEngine_Quaternion_array *pUVar13;
		float fVar14;
		float fVar15;
		undefined8 uVar16;
		float fVar17;
		undefined8 uVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Quaternion_o UVar21;

		this.pendingFinal = false;
		if (this.driven == false) {
			Wardraft_Combat_CorpseView.SetKinematic(this,true,in_x2);
			this.driven = true;
			this.frozen = true;
		}
		if (this.driveCount < 1) {
			fVar14 = 0.0;
		}
		else {
			lVar8 = 0;
			uVar9 = 0;
			fVar14 = 0.0;
			lVar10 = 0x20;
			lVar11 = 0x20;
			do {
				pWVar6 = this.parts;
				if (pWVar6 == null) goto LAB_02be4694;
				if ((uint)pWVar6.Length <= uVar9) goto LAB_02be4698;
				pUVar5 = *(UnityEngine_Transform_o **)((long)pWVar6.m_Items + lVar11 + -0x20);
				if (pUVar5 == null) {
		LAB_02be4694:
					ThrowNullReferenceException();
				}
				pUVar12 = this.fromP;
				UVar20 = UnityEngine_Transform.get_position(pUVar5);
				if (pUVar12 == null) goto LAB_02be4694;
				if ((uint)pUVar12.Length <= uVar9) {
		LAB_02be4698:
					ThrowIndexOutOfRangeException();
				}
				pfVar1 = (float *)((long)pUVar12.m_Items + lVar10 + -0x20);
				*pfVar1 = UVar20.x;
				pfVar1[1] = UVar20.y;
				pfVar1[2] = UVar20.z;
				pWVar6 = this.parts;
				if (pWVar6 == null) goto LAB_02be4694;
				if ((uint)pWVar6.Length <= uVar9) goto LAB_02be4698;
				pUVar5 = *(UnityEngine_Transform_o **)((long)pWVar6.m_Items + lVar11 + -0x20);
				if (pUVar5 == null) goto LAB_02be4694;
				pUVar13 = this.fromQ;
				UVar21 = UnityEngine_Transform.get_rotation(pUVar5);
				if (pUVar13 == null) goto LAB_02be4694;
				if ((uint)pUVar13.Length <= uVar9) goto LAB_02be4698;
				*(float *)((long)&pUVar13[0].x + lVar8) = UVar21.x;
				*(float *)((long)&pUVar13[0].y + lVar8) = UVar21.y;
				*(float *)((long)&pUVar13[0].z + lVar8) = UVar21.z;
				*(float *)((long)&pUVar13[0].w + lVar8) = UVar21.w;
				pUVar12 = this.fromP;
				if (pUVar12 == null) goto LAB_02be4694;
				if ((uint)pUVar12.Length <= uVar9) goto LAB_02be4698;
				pUVar7 = this.toP;
				if (pUVar7 == null) goto LAB_02be4694;
				if ((uint)pUVar7.Length <= uVar9) goto LAB_02be4698;
				pfVar1 = (float *)((long)pUVar12.m_Items + lVar10 + -0x20);
				pfVar2 = (float *)((long)pUVar7.m_Items + lVar10 + -0x20);
				fVar17 = *pfVar1;
				uVar16 = *(undefined8 *)(pfVar1 + 1);
				fVar19 = *pfVar2;
				uVar18 = *(undefined8 *)(pfVar2 + 1);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar17 = fVar17 - fVar19;
				fVar19 = (float)uVar16 - (float)uVar18;
				fVar15 = (float)((ulong)uVar16 >> 0x20) - (float)((ulong)uVar18 >> 0x20);
				fVar17 = SQRT(fVar15 * fVar15 + fVar17 * fVar17 + fVar19 * fVar19);
				uVar9 = uVar9 + 1;
				lVar11 = lVar11 + 0x78;
				lVar10 = lVar10 + 0xc;
				if (fVar14 <= fVar17) {
					fVar14 = fVar17;
				}
				lVar8 = lVar8 + 0x10;
			} while ((int)uVar9 < this.driveCount);
		}
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Combat_CorpseView_TypeInfo;
		Wardraft_Combat_CorpseView._LastFinalDiff_k__BackingField = fVar14;
		if (fVar14 <= 0.25) {
			fVar14 = UnityEngine_Time.get_time();
			this.driveStart = fVar14;
			this.driveFinal = false;
		}
		else {
			this.driveFinal = true;
			if ((pWVar4._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_Combat_CorpseView._FinalKeptLocal_k__BackingField;
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_CorpseView._FinalKeptLocal_k__BackingField = iVar3 + 1;
		}
		return;
	}

	public bool PlaceAt(Vector3[] p, Quaternion[] q, int n, float ageSeconds)
	{
		int iVar1;
		float fVar2;
		bool bVar3;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_01;
		uint uVar4;
		UnityEngine_Vector3_o *pUVar5;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Quaternion_o *pUVar7;
		UnityEngine_Quaternion_array *pUVar8;
		Wardraft_Combat_CorpseView_Part_array *pWVar9;
		float fVar10;
		float fVar11;

		pUVar8 = q;
		if (((this.parts == null) || (this.active == false)) || ((int)this.parts.Length != n)) {
			bVar3 = false;
		}
		else {
			Wardraft_Combat_CorpseView.SetKinematic(this,true,pUVar8);
			UnityEngine_MonoBehaviour.StopAllCoroutines(this);
			this.driveCount = n;
			if (0 < n) {
				if (p == null) goto LAB_02be4d18;
				uVar4 = 0;
				do {
					if ((uint)p.Length <= uVar4) {
		LAB_02be4d14:
						ThrowIndexOutOfRangeException();
					}
					pUVar6 = this.toP;
					pUVar5 = p.m_Items + (int)uVar4;
					fVar10 = pUVar5.y;
					fVar11 = p[(int)uVar4].z;
					if (pUVar6 == null) goto LAB_02be4d18;
					if ((uint)pUVar6.Length <= uVar4) goto LAB_02be4d14;
					pUVar6[(int)uVar4].x = pUVar5.x;
					pUVar6[(int)uVar4].y = fVar10;
					pUVar6[(int)uVar4].z = fVar11;
					if (q == null) goto LAB_02be4d18;
					if ((uint)q.Length <= uVar4) goto LAB_02be4d14;
					pUVar8 = this.toQ;
					pUVar7 = q.m_Items + (int)uVar4;
					fVar10 = q[(int)uVar4].w;
					fVar11 = pUVar7.x;
					fVar2 = pUVar7.y;
					if (pUVar8 == null) goto LAB_02be4d18;
					if ((uint)pUVar8.Length <= uVar4) goto LAB_02be4d14;
					pUVar8[(int)uVar4].z = q[(int)uVar4].z;
					pUVar8[(int)uVar4].w = fVar10;
					pUVar8[(int)uVar4].x = fVar11;
					pUVar8[(int)uVar4].y = fVar2;
					pWVar9 = this.parts;
					if (pWVar9 == null) goto LAB_02be4d18;
					if ((((uint)pWVar9.Length <= uVar4) || ((uint)p.Length <= uVar4)) || ((uint)q.Length <= uVar4)) goto LAB_02be4d14;
					__this_00 = pWVar9[(int)uVar4].bone;
					if (__this_00 == null) goto LAB_02be4d18;
					UnityEngine_Transform.SetPositionAndRotation(__this_00,*pUVar5,*pUVar7);
					uVar4 = uVar4 + 1;
				} while (n != uVar4);
			}
			this.frozen = true;
			this.driven = true;
			this.driveFinal = true;
			this.pendingFinal = false;
			fVar10 = UnityEngine_Time.get_time();
			this.startTime = fVar10 - ageSeconds;
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Combat_CorpseView._LatePlaced_k__BackingField;
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_CorpseView._LatePlaced_k__BackingField = iVar1 + 1;
			__this_01 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar3) {
				if (__this_01 == null) {
		LAB_02be4d18:
					ThrowNullReferenceException();
				}
				Wardraft_Combat_Gore_GoreHeadView.SettleAtFinalPose(__this_01);
			}
			bVar3 = true;
		}
		return bVar3;
	}

	[CompilerGenerated]
	public static int get_LatePlaced()
	{
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CorpseView._LatePlaced_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LatePlaced(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		Wardraft_Combat_CorpseView._LatePlaced_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_FinalKeptLocal()
	{
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CorpseView._FinalKeptLocal_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_FinalKeptLocal(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		Wardraft_Combat_CorpseView._FinalKeptLocal_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static float get_LastFinalDiff()
	{
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CorpseView._LastFinalDiff_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastFinalDiff(float value)
	{
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_CorpseView._LastFinalDiff_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_StreamIgnored()
	{
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CorpseView._StreamIgnored_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_StreamIgnored(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		Wardraft_Combat_CorpseView._StreamIgnored_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_FinalLocks()
	{
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CorpseView._FinalLocks_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_FinalLocks(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		Wardraft_Combat_CorpseView._FinalLocks_k__BackingField = value;
		return;
	}

	public bool get_FinalPending()
	{
		if (this.pendingFinal != false) {
			return true;
		}
		if (this.driven != false) {
			return this.driveFinal == false;
		}
		return false;
	}

	[CompilerGenerated]
	public static int get_StreamReleases()
	{
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CorpseView._StreamReleases_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_StreamReleases(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
		}
		Wardraft_Combat_CorpseView._StreamReleases_k__BackingField = value;
		return;
	}

	public float MaxLimitExcess(out string worst)
	{
		UnityEngine_Object_o *__this_00;
		UnityEngine_Rigidbody_o *__this_01;
		uint uVar1;
		undefined4 uVar2;
		uint uVar3;
		UnityEngine_Rigidbody_o *__this_02;
		System_String_o *pSVar4;
		Wardraft_Combat_CorpseView_Part_array *pWVar5;
		uint i;
		long lVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Quaternion_o parentRot;
		UnityEngine_Quaternion_o childRot;
		Wardraft_Combat_CorpseView_Kind_c *pWStack_a8;
		undefined8 uStack_a0;
		undefined4 uStack_98;

		*worst = "";
		func_0x026009b8(worst,"");
		pWVar5 = this.parts;
		if (pWVar5 == null) {
			return 0.0;
		}
		lVar6 = 0;
		i = 1;
		fVar8 = 0.0;
		do {
			uVar1 = (uint)pWVar5.Length;
			if ((int)uVar1 <= (int)i) {
				return fVar8;
			}
			__this_02 = pWVar5[(int)uVar3].body;
			if (__this_02 == null) break;
			__this_00 = *(UnityEngine_Object_o **)((long)&pWVar5[1].bone + lVar6);
			__this_01 = *(UnityEngine_Rigidbody_o **)((long)&pWVar5[1].body + lVar6);
			uVar2 = *(undefined4 *)((long)&pWVar5[1].kind + lVar6);
			parentRot = UnityEngine_Rigidbody.get_rotation(__this_02);
			if (__this_01 == null) break;
			childRot = UnityEngine_Rigidbody.get_rotation(__this_01);
			fVar7 = Wardraft_Combat_CorpseView.Excess(this,i,parentRot,childRot,method);
			if (fVar8 < fVar7) {
				if (__this_00 == null) break;
				pSVar4 = UnityEngine_Object.get_name(__this_00);
				pWStack_a8 = Wardraft_Combat_CorpseView_Kind_TypeInfo;
				uStack_a0 = 0xffffffffffffffff;
				uStack_98 = uVar2;
				method = System_Enum.ToString(&pWStack_a8);
				pSVar4 = System_String.Concat(pSVar4," (",method, ")");
				*worst = pSVar4;
				func_0x026009b8(worst,pSVar4);
				fVar8 = fVar7;
			}
			pWVar5 = this.parts;
			i = i + 1;
			lVar6 = lVar6 + 0x78;
		} while (pWVar5 != null);
		ThrowNullReferenceException();
	}

	public float MaxSelfPenetration(out string pair)
	{
		uint uVar1;
		float fVar2;
		bool bVar3;
		UnityEngine_Rigidbody_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		System_String_o *pSVar6;
		System_String_o *str2;
		Wardraft_Combat_CorpseView_Part_array *pWVar7;
		UnityEngine_Collider_o *colliderB;
		UnityEngine_Collider_o *colliderA;
		uint uVar8;
		uint uVar9;
		long lVar10;
		float fVar11;
		UnityEngine_Vector3_o positionA;
		UnityEngine_Vector3_o positionB;
		UnityEngine_Quaternion_o rotationA;
		UnityEngine_Quaternion_o rotationB;
		System_Collections_Generic_List_Enumerator_T__o SStack_e8;
		undefined1 auStack_d0 [12];
		float fStack_c4;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		auStack_d0._0_4_ = 0.0;
		auStack_d0._4_4_ = 0.0;
		stack0xffffffffffffff38 = 0;
		*pair = "";
		func_0x026009b8(pair,"");
		if (this.parts == null) {
			fVar11 = 0.0;
		}
		else {
			System_Collections_Generic_List<ValueTuple<int,_int>>.GetEnumerator(&SStack_e8,this.freePairs,  Method_System_Collections_Generic_List<ValueTuple<int,_int>>_GetEnumerator__);
			SStack_c0._index = SStack_e8._index;
			SStack_c0._version = SStack_e8._version;
			SStack_c0._list = SStack_e8._list;
			SStack_c0._current = SStack_e8._current;
			fVar11 = 0.0;
			while (bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>_MoveNext__), bVar3) {
				pWVar7 = this.parts;
				uVar1 = (uint)pWVar7.Length;
				uVar8 = (uint)SStack_c0._current;
				lVar10 = (long)SStack_c0._current >> 0x20;
				uVar9 = (uint)((ulong)SStack_c0._current >> 0x20);
				pUVar4 = pWVar7[(int)uVar8].body;
				colliderA = pWVar7[(int)uVar8].collider;
				colliderB = pWVar7[lVar10].collider;
				positionA = UnityEngine_Rigidbody.get_position(pUVar4);
				pWVar7 = this.parts;
				pUVar4 = pWVar7[(int)uVar8].body;
				rotationA = UnityEngine_Rigidbody.get_rotation(pUVar4);
				pWVar7 = this.parts;
				pUVar4 = pWVar7[lVar10].body;
				positionB = UnityEngine_Rigidbody.get_position(pUVar4);
				pWVar7 = this.parts;
				pUVar4 = pWVar7[lVar10].body;
				rotationB = UnityEngine_Rigidbody.get_rotation(pUVar4);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Physics.ComputePenetration(colliderA,positionA,rotationA,colliderB,positionB,rotationB, auStack_d0,&fStack_c4);
				fVar2 = fStack_c4;
				if (bVar3 && fVar11 < fStack_c4) {
					pWVar7 = this.parts;
					pUVar5 = pWVar7[(int)uVar8].bone;
					pSVar6 = UnityEngine_Object.get_name(pUVar5);
					pWVar7 = this.parts;
					pUVar5 = pWVar7[lVar10].bone;
					str2 = UnityEngine_Object.get_name(pUVar5);
					pSVar6 = System_String.Concat(pSVar6," / ",str2);
					*pair = pSVar6;
					func_0x026009b8(pair);
					fVar11 = fVar2;
				}
			}
			System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_int>>_Dispose__);
		}
		return fVar11;
	}

	public float ElbowBend(bool left)
	{
		uint uVar1;
		UnityEngine_Rigidbody_o *pUVar2;
		MethodInfo *in_x7;
		Wardraft_Combat_CorpseView_Part_array *pWVar3;
		uint uVar4;
		int iVar5;
		ulong uVar6;
		long lVar7;
		UnityEngine_Quaternion_o parentRot;
		UnityEngine_Quaternion_o childRot;
		UnityEngine_Quaternion_o UStack_60;
		float afStack_50 [4];

		afStack_50[0] = 0.0;
		afStack_50[1] = 0.0;
		afStack_50[2] = 0.0;
		afStack_50[3] = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		UStack_60.z = 0.0;
		UStack_60.w = 0.0;
		pWVar3 = this.parts;
		if (pWVar3 != null) {
			uVar4 = (uint)pWVar3.Length;
			if (0 < (int)uVar4) {
				lVar7 = 0;
				uVar6 = 0;
				iVar5 = 0;
				do {
					if ((pWVar3.Length & 0xffffffff) <= uVar6) goto LAB_02be5974;
					if (*(int *)((long)&pWVar3[0].kind + lVar7) == 3) {
						if ((iVar5 != 0) != left) {
							uVar1 = *(uint *)((long)&pWVar3[0].parent + lVar7);
							if (uVar4 <= uVar1) goto LAB_02be5974;
							pUVar2 = pWVar3[(int)uVar1].body;
							if (pUVar2 != null) {
								parentRot = UnityEngine_Rigidbody.get_rotation(pUVar2);
								pWVar3 = this.parts;
								if (pWVar3 != null) {
									uVar4 = (uint)uVar6;
									if ((uint)pWVar3.Length <= uVar4) {
		LAB_02be5974:
										ThrowIndexOutOfRangeException();
									}
									pUVar2 = *(UnityEngine_Rigidbody_o **)((long)&pWVar3[0].body + lVar7);
									if (pUVar2 != null) {
										childRot = UnityEngine_Rigidbody.get_rotation(pUVar2);
										Wardraft_Combat_CorpseView.Angles(this,uVar4,parentRot,childRot,afStack_50 + 3,afStack_50 + 2, afStack_50 + 1,afStack_50,&UStack_60,in_x7);
										pWVar3 = this.parts;
										if (pWVar3 != null) {
											if (uVar4 < (uint)pWVar3.Length) {
												return *(float *)((long)&pWVar3[0].highX + lVar7) - afStack_50[3];
											}
											goto LAB_02be5974;
										}
									}
								}
							}
							ThrowNullReferenceException();
						}
						iVar5 = iVar5 + 1;
					}
					uVar6 = uVar6 + 1;
					lVar7 = lVar7 + 0x78;
				} while ((long)uVar6 < (long)(int)uVar4);
			}
		}
		return 0.0;
	}

	public bool IgnoresAll(CorpseView other)
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		ulong uVar4;
		UnityEngine_Collider_o *collider1;
		UnityEngine_Collider_o *collider2;
		Wardraft_Combat_CorpseView_Part_array *pWVar5;
		ulong uVar6;
		Wardraft_Combat_CorpseView_Part_array *pWVar7;
		UnityEngine_Collider_o **ppUVar8;

		if (this.parts != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(other,null);
			if (!bVar2) {
				if (other != null) {
					if (other.parts == null) {
						return false;
					}
					pWVar5 = this.parts;
					if (pWVar5 != null) {
						if ((int)pWVar5.Length < 1) {
							return true;
						}
						uVar6 = 0;
						uVar3 = pWVar5.Length & 0xffffffff;
						do {
							if (uVar3 <= uVar6) {
		LAB_02be5ae4:
								ThrowIndexOutOfRangeException();
							}
							pWVar7 = other.parts;
							if (pWVar7 == null) break;
							if (0 < (int)pWVar7.Length) {
								collider1 = pWVar5[uVar6].collider;
								uVar3 = 0;
								uVar4 = pWVar7.Length & 0xffffffff;
								ppUVar8 = &pWVar7[0].collider;
								do {
									if (uVar4 <= uVar3) goto LAB_02be5ae4;
									collider2 = *ppUVar8;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Physics.GetIgnoreCollision(collider1,collider2);
									if (!bVar2) {
										return false;
									}
									uVar1 = (uint)pWVar7.Length;
									uVar4 = (ulong)uVar1;
									uVar3 = uVar3 + 1;
									ppUVar8 = ppUVar8 + 0xf;
								} while ((long)uVar3 < (long)(int)uVar1);
							}
							uVar1 = (uint)pWVar5.Length;
							uVar3 = (ulong)uVar1;
							uVar6 = uVar6 + 1;
							if ((long)(int)uVar1 <= (long)uVar6) {
								return true;
							}
						} while( true );
					}
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_string__Transform__o *__this_00;
		System_Collections_Generic_List_ValueTuple_Transform__Transform___o *__this_01;
		System_Collections_Generic_Dictionary_Transform__Vector3__o *__this_02;
		System_Collections_Generic_List_ValueTuple_int__int___o *pSVar1;
		System_Collections_Generic_Dictionary_Transform__Transform__o *__this_03;
		System_Diagnostics_Stopwatch_o *__this_04;
		UnityEngine_Vector3_array *pUVar2;
		UnityEngine_Quaternion_array *pUVar3;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_Transform>_TypeInfo, method);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_Transform>__ctor__);
		this.copyByPath = __this_00;
		func_0x026009b8(&this.copyByPath,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<Transform,_Transform>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(__this_01,  Method_System_Collections_Generic_List<ValueTuple<Transform,_Transform>>__ctor__);
		this.bonePairs = __this_01;
		func_0x026009b8(&this.bonePairs,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_Dictionary<Transform,_Vector3>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_Vector3>.ctor(__this_02,  Method_System_Collections_Generic_Dictionary<Transform,_Vector3>__ctor__);
		this.buildLocalPos = __this_02;
		func_0x026009b8(&this.buildLocalPos,__this_02);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<int,_int>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<int,_int>>.ctor(pSVar1, Method_System_Collections_Generic_List<ValueTuple<int,_int>>__ctor__);
		this.freePairs = pSVar1;
		func_0x026009b8(&this.freePairs,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<int,_int>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<int,_int>>.ctor(pSVar1, Method_System_Collections_Generic_List<ValueTuple<int,_int>>__ctor__);
		this.skippedPairs = pSVar1;
		func_0x026009b8(&this.skippedPairs,pSVar1);
		this.worldMask = 1;
		this.headRadius = -1.0;
		this.torsoLength = 0.25;
		__this_03 =  func_0x02600c80(System_Collections_Generic_Dictionary<Transform,_Transform>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_03,  Method_System_Collections_Generic_Dictionary<Transform,_Transform>__ctor__);
		this.mapCache = __this_03;
		func_0x026009b8(&this.mapCache,__this_03);
		__this_04 =  func_0x02600c80(System_Diagnostics_Stopwatch_TypeInfo);
		System_Diagnostics_Stopwatch.ctor(__this_04);
		this.showWatch = __this_04;
		func_0x026009b8(&this.showWatch,__this_04);
		this.drivenSeq = -1;
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x10);
		this.fromP = pUVar2;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x10);
		this.toP = pUVar2;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,0x10);
		this.fromQ = pUVar3;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,0x10);
		this.toQ = pUVar3;
		func_0x026009b8();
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
		System_Collections_Generic_List_object__o *this;
		Wardraft_Combat_CorpseView_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<CorpseView>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<CorpseView>__ctor__);
		Wardraft_Combat_CorpseView.all = this;
		pWVar4 = Wardraft_Combat_CorpseView_TypeInfo.static_fields;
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
	private Transform <Build>g__C|72_0(Transform live)
	{
		bool bVar1;
		System_String_o *key;
		MethodInfo *method_00;
		UnityEngine_Transform_o *pUVar2;
		System_Collections_Generic_Dictionary_string__Transform__o *__this_00;
		UnityEngine_Transform_o *pUStack_28;

		pUStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(live,null);
		pUVar2 = 0x0;
		if (bVar1) {
			__this_00 = this.copyByPath;
			pUVar2 = this.liveRoot;
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			key = Wardraft_Combat_CorpseView.PathOf(live,pUVar2,method_00);
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(__this_00, key,(Il2CppObject **)&pUStack_28,  Method_System_Collections_Generic_Dictionary<string,_Transform>_TryGetValue__);
			pUVar2 = pUStack_28;
			if (!bVar1) {
				pUVar2 = 0x0;
			}
		}
		return pUVar2;
	}

	[CompilerGenerated]
	internal static Quaternion <SetupJointFrames>g__R|78_0(Transform t, ref CorpseView.<>c__DisplayClass78_0 )
	{
		bool bVar1;
		UnityEngine_Quaternion_o UVar2;
		UnityEngine_Quaternion_o UVar3;
		UnityEngine_Matrix4x4_o UStack_80;

		UStack_80.m22 = 0.0;
		UStack_80.m32 = 0.0;
		UStack_80.m02 = 0.0;
		UStack_80.m12 = 0.0;
		UStack_80.m23 = 0.0;
		UStack_80.m33 = 0.0;
		UStack_80.m03 = 0.0;
		UStack_80.m13 = 0.0;
		UStack_80.m20 = 0.0;
		UStack_80.m30 = 0.0;
		UStack_80.m00 = 0.0;
		UStack_80.m10 = 0.0;
		UStack_80.m21 = 0.0;
		UStack_80.m31 = 0.0;
		UStack_80.m01 = 0.0;
		UStack_80.m11 = 0.0;
		if (*param_2 != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_Matrix4x4>.TryGetValue(*param_2, param_1,&UStack_80,  Method_System_Collections_Generic_Dictionary<Transform,_Matrix4x4>_TryGetValue__);
			if (bVar1) {
				UVar2 = UnityEngine_Matrix4x4.get_rotation(&UStack_80);
				return UVar2.x;
			}
			if (param_2[1] != null) {
				UVar2 = UnityEngine_Transform.get_rotation(param_2[1]);
				UVar2 = UnityEngine_Quaternion.Inverse(UVar2);
				if (param_1 != null) {
					UVar3 = UnityEngine_Transform.get_rotation(param_1);
					return (UVar2.y * UVar3.z + UVar2.w * UVar3.x + UVar2.x * UVar3.w) - UVar2.z * UVar3.y;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector3 <SetupJointFrames>g__Pos|78_1(Transform t, ref CorpseView.<>c__DisplayClass78_0 )
	{
		bool bVar1;
		UnityEngine_Transform_o *this;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector4_o UVar3;
		UnityEngine_Matrix4x4_o UStack_60;

		UStack_60.m22 = 0.0;
		UStack_60.m32 = 0.0;
		UStack_60.m02 = 0.0;
		UStack_60.m12 = 0.0;
		UStack_60.m23 = 0.0;
		UStack_60.m33 = 0.0;
		UStack_60.m03 = 0.0;
		UStack_60.m13 = 0.0;
		UStack_60.m20 = 0.0;
		UStack_60.m30 = 0.0;
		UStack_60.m00 = 0.0;
		UStack_60.m10 = 0.0;
		UStack_60.m21 = 0.0;
		UStack_60.m31 = 0.0;
		UStack_60.m01 = 0.0;
		UStack_60.m11 = 0.0;
		if (*param_2 != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_Matrix4x4>.TryGetValue(*param_2, param_1,&UStack_60,  Method_System_Collections_Generic_Dictionary<Transform,_Matrix4x4>_TryGetValue__);
			if (bVar1) {
				UVar3 = UnityEngine_Matrix4x4.GetColumn(&UStack_60,3);
				return UVar3.x;
			}
			if (param_1 != null) {
				this = param_2[1];
				UVar2 = UnityEngine_Transform.get_position(param_1);
				if (this != null) {
					UVar2 = UnityEngine_Transform.InverseTransformPoint(this,UVar2);
					return UVar2.x;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private Transform <Show>g__Map|106_0(Transform live)
	{
		bool bVar1;
		System_String_o *key;
		MethodInfo *method_00;
		UnityEngine_Transform_o *pUVar2;
		System_Collections_Generic_Dictionary_string__Transform__o *__this_00;
		UnityEngine_Transform_o *pUStack_40;
		UnityEngine_Transform_o *pUStack_38;

		pUStack_40 = 0x0;
		pUStack_38 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(live,null);
		if (!bVar1) {
			pUVar2 = this.liveRoot;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				if (this.mapCache != null)
				{
					method_00 = &pUStack_38;
					bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue( this.mapCache,live,(Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<Transform,_Transform>_TryGetValue__);
					pUVar2 = pUStack_38;
					if (bVar1) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
						if (bVar1) {
							return pUStack_38;
						}
					}
					__this_00 = this.copyByPath;
					pUVar2 = this.liveRoot;
					if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					key = Wardraft_Combat_CorpseView.PathOf(live,pUVar2,method_00);
					if (__this_00 != null) {
						bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(__this_00, key,(Il2CppObject **)&pUStack_40,  Method_System_Collections_Generic_Dictionary<string,_Transform>_TryGetValue__);
						pUVar2 = pUStack_40;
						if (!bVar1) {
							pUVar2 = 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
						if (!bVar1) {
							return pUVar2;
						}
						if (this.mapCache != null) {
							System_Collections_Generic_Dictionary<object,_object>.set_Item(this.mapCache, live,pUVar2,  Method_System_Collections_Generic_Dictionary<Transform,_Transform>_set_Item__);
							return pUVar2;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return 0x0;
	}
}

