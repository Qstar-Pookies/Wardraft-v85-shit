// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[RequireComponent(typeof(Grabbable))]
public class Gun : MonoBehaviour // TypeDefIndex: 104
{
	// Fields
	[SerializeField]
	private GunData data; // 0x20
	[SerializeField]
	private Transform muzzle; // 0x28
	[SerializeField]
	private MagazineWell magazineWell; // 0x30
	[Tooltip("The slide (pistol) or charging handle (TEC-9) that gets racked.")]
	[SerializeField]
	private GunSlide slide; // 0x38
	[SerializeField]
	private GunAudio gunAudio; // 0x40
	[SerializeField]
	private GunRecoil recoil; // 0x48
	[Tooltip("Optional second-hand grip. Its hand gets haptics too.")]
	[SerializeField]
	private GunForegrip foregrip; // 0x50
	[SerializeField]
	private MuzzleEffects muzzleEffects; // 0x58
	[SerializeField]
	private CasingEjector casingEjector; // 0x60
	[SerializeField]
	[Tooltip("Optional fire-mode lever (moved by a thumbstick flick only with the FIRE SWITCH attachment; no safety).")]
	private FireSelector selector; // 0x68
	[SerializeField]
	[Tooltip("Optional tube magazine (shotguns). Used instead of the Magazine Well to feed the chamber.")]
	private TubeMagazine tube; // 0x70
	[Tooltip("Optional revolver cylinder: each trigger pull turns the next chamber under the hammer; A / X swings it out.")]
	[SerializeField]
	private Revolver revolver; // 0x78
	private const int MaxBulletsInFlight = 96;
	[CompilerGenerated]
	private bool <HasRoundChambered>k__BackingField; // 0x80
	[CompilerGenerated]
	private bool <HasSpentInChamber>k__BackingField; // 0x81
	[CompilerGenerated]
	private bool <FireSwitch>k__BackingField; // 0x82
	public const float ActionOpenAt = 0.15;
	public const float ActionClosedAt = 0.03;
	private bool actionOpen; // 0x83
	[CompilerGenerated]
	private bool <IsAuthority>k__BackingField; // 0x84
	[CompilerGenerated]
	private int <SpareRounds>k__BackingField; // 0x88
	[CompilerGenerated]
	private float <TriggerPull>k__BackingField; // 0x8C
	[CompilerGenerated]
	private Action<ShotInfo> Fired; // 0x90
	[CompilerGenerated]
	private Action DryFired; // 0x98
	[CompilerGenerated]
	private Action TailPlayed; // 0xA0
	[CompilerGenerated]
	private Action LiveRoundEjected; // 0xA8
	[CompilerGenerated]
	private Action SpentEjected; // 0xB0
	[CompilerGenerated]
	private Action ShotPlayed; // 0xB8
	[CompilerGenerated]
	private static Action<Gun> LocalShotFired; // 0x0
	private Grabbable grabbable; // 0xC0
	private bool triggerDown; // 0xC8
	private float nextShotTime; // 0xCC
	private int shotsThisPull; // 0xD0
	private ushort shotSequence; // 0xD4
	private int remoteBurstShots; // 0xD8
	private Transform sightRear; // 0xE0
	private Transform sightFront; // 0xE8
	[CompilerGenerated]
	private float <AimWeight>k__BackingField; // 0xF0
	public readonly SightEye.EyePick EyePick; // 0xF8
	[CompilerGenerated]
	private Transform <OpticRear>k__BackingField; // 0x100
	[CompilerGenerated]
	private Transform <OpticFront>k__BackingField; // 0x108
	[CompilerGenerated]
	private SightKind <OpticKind>k__BackingField; // 0x110
	[CompilerGenerated]
	private Transform <OpticReticle>k__BackingField; // 0x118
	private GunData baseData; // 0x120
	private ScopeView scopeView; // 0x128
	private bool scopeChecked; // 0x130
	public bool TestEyeAim; // 0x131
	private PhysicalCasingEjector physicalCasings; // 0x138
	private bool stuckWatchDown; // 0x140
	public static Func<Gun, string> StuckNetFields; // 0x8
	[CompilerGenerated]
	private static int <SelectorFlicksIgnored>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <SelectorFlicksNoSwitch>k__BackingField; // 0x14
	[CompilerGenerated]
	private static int <SelectorResets>k__BackingField; // 0x18
	private float lastRealShotAt; // 0x144
	private bool bodyHitPending; // 0x148
	private MuzzleBodyHit.Result bodyHit; // 0x150
	private ShotContext bodyHitShot; // 0x178
	public static Func<Gun, string> NetProblem; // 0x20
	public static Action<Gun> NetHeal; // 0x28
	public static bool NetSelfHeal; // 0x30
	[CompilerGenerated]
	private static int <FireRefusals>k__BackingField; // 0x34
	[CompilerGenerated]
	private static int <WallDroppedBodyHits>k__BackingField; // 0x38
	[CompilerGenerated]
	private static int <NetGhosts>k__BackingField; // 0x3C
	[CompilerGenerated]
	private static int <NetHeals>k__BackingField; // 0x40
	private float netWarnAt; // 0x1A0
	private int lastTubeRounds; // 0x1A4

	// Properties
	public bool HasRoundChambered { get; set; }
	public bool HasSpentInChamber { get; set; }
	public FireSelector Selector { get; }
	public TubeMagazine Tube { get; }
	public Revolver Revolver { get; }
	public bool IsPump { get; }
	public bool IsBoltAction { get; }
	public bool IsManualAction { get; }
	public FireMode CurrentFireMode { get; }
	public bool IsSafe { get; }
	public bool FireSwitch { get; set; }
	public bool ActionClosed { get; }
	public GunData Data { get; }
	public MagazineWell MagazineWell { get; }
	public GunSlide Slide { get; }
	public GunForegrip Foregrip { get; }
	public GunRecoil Recoil { get; }
	public Transform Muzzle { get; }
	public Vector3 BoreTip { get; }
	public Transform BoreTipTransform { get; }
	public bool SlideLockedBack { get; }
	public bool IsAuthority { get; set; }
	public int SpareRounds { get; set; }
	public float TriggerPull { get; set; }
	public HandGrabber Holder { get; }
	public float AimWeight { get; set; }
	public Transform OpticRear { get; set; }
	public Transform OpticFront { get; set; }
	public SightKind OpticKind { get; set; }
	public Transform OpticReticle { get; set; }
	public GunData BaseData { get; }
	private bool UsesEyeAim { get; }
	public PhysicalCasingEjector PhysicalCasings { get; }
	public static int SelectorFlicksIgnored { get; set; }
	public static int SelectorFlicksNoSwitch { get; set; }
	public static int SelectorResets { get; set; }
	public static int FireRefusals { get; set; }
	public static int WallDroppedBodyHits { get; set; }
	public static int NetGhosts { get; set; }
	public static int NetHeals { get; set; }
	private bool RemoteSounds { get; }
	public HandGrabber SupportHand { get; }

	// Methods

	[CompilerGenerated]
	public bool get_HasRoundChambered()
	{
		return this._HasRoundChambered_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HasRoundChambered(bool value)
	{
		this._HasRoundChambered_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_HasSpentInChamber()
	{
		return this._HasSpentInChamber_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HasSpentInChamber(bool value)
	{
		this._HasSpentInChamber_k__BackingField = value;
		return;
	}

	public FireSelector get_Selector()
	{
		return this.selector;
	}

	public TubeMagazine get_Tube()
	{
		return this.tube;
	}

	public Revolver get_Revolver()
	{
		return this.revolver;
	}

	public bool get_IsPump()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *x;

		x = this.data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = this.data.actionType == 1;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public bool get_IsBoltAction()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *x;

		x = this.data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = this.data.actionType == 2;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public bool get_IsManualAction()
	{
		bool bVar1;
		Wardraft_Weapons_GunData_o *x;

		bVar1 = Wardraft_Weapons_Gun.get_IsPump(this,method);
		if (bVar1) {
			return true;
		}
		x = this.data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = this.data.actionType == 2;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public FireMode get_CurrentFireMode()
	{
		bool bVar1;
		byte bVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Weapons_FireSelector_o *pWVar4;

		pWVar4 = this.selector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar1) {
			if (this.selector == null) goto LAB_026cf350;
			bVar2 = Wardraft_Weapons_FireSelector.get_Mode(this.selector,method_00);
			if (bVar2 == 2) {
				return 1;
			}
		}
		pWVar4 = this.selector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar1) {
			iVar3 = 0;
		}
		else {
			if (this.data == null) {
		LAB_026cf350:
				ThrowNullReferenceException();
			}
			iVar3 = this.data.fireMode;
		}
		return iVar3;
	}

	public bool get_IsSafe()
	{
		return false;
	}

	[CompilerGenerated]
	public bool get_FireSwitch()
	{
		return this._FireSwitch_k__BackingField;
	}

	[CompilerGenerated]
	public void set_FireSwitch(bool value)
	{
		this._FireSwitch_k__BackingField = value;
		return;
	}

	public bool get_ActionClosed()
	{
		Wardraft_Weapons_Gun.UpdateActionLatch(this,method);
		return this.actionOpen == false;
	}

	private void UpdateActionLatch()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Weapons_GunSlide_o *x;
		float fVar2;

		bVar1 = Wardraft_Weapons_Gun.get_IsPump(this,method);
		if ((bVar1) || (bVar1 = Wardraft_Weapons_Gun.get_IsBoltAction(this,method_00), bVar1)) {
			x = this.slide;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				fVar2 = Wardraft_Weapons_GunSlide.get_Offset01(this.slide);
				if (0.15 < fVar2) {
					bVar1 = true;
					goto LAB_026cf430;
				}
				if (0.03 < fVar2) {
					return;
				}
			}
		}
		bVar1 = false;
		LAB_026cf430:
		this.actionOpen = bVar1;
		return;
	}

	public GunData get_Data()
	{
		return this.data;
	}

	public MagazineWell get_MagazineWell()
	{
		return this.magazineWell;
	}

	public GunSlide get_Slide()
	{
		return this.slide;
	}

	public GunForegrip get_Foregrip()
	{
		return this.foregrip;
	}

	public GunRecoil get_Recoil()
	{
		return this.recoil;
	}

	public Transform get_Muzzle()
	{
		return this.muzzle;
	}

	public Vector3 get_BoreTip()
	{
		UnityEngine_Vector3_o UVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_MuzzleEffects_o *x;
		undefined8 uStack_30;
		float fStack_28;

		x = this.muzzleEffects;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (this.muzzleEffects == null) goto LAB_026cf4f8;
			pUVar3 = UnityEngine_Component.get_transform(this.muzzleEffects);
		}
		else {
			pUVar3 = this.muzzle;
		}
		if (pUVar3 != null) {
			fStack_28 = 0.0;
			uStack_30 = 0;
			if (pcRam0000000005e1b320 == (code *)0x0) {
				pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b320)(pUVar3,&uStack_30);
			UVar1.z = fStack_28;
			UVar1.x = (float)(undefined4)uStack_30;
			UVar1.y = (float)uStack_30._4_4_;
			return UVar1;
		}
		LAB_026cf4f8:
		ThrowNullReferenceException();
	}

	public Transform get_BoreTipTransform()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_MuzzleEffects_o *pWVar3;

		pWVar3 = this.muzzleEffects;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = this.muzzleEffects;
			if (pWVar3 != null) {
				if (pcRam0000000005e1ad48 == (code *)0x0) {
					pcRam0000000005e1ad48 = (code *)func_0x026009d0(&UNK_0118d537 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
				}
				pUVar2 = (*pcRam0000000005e1ad48)(pWVar3);
				return pUVar2;
			}
			ThrowNullReferenceException();
		}
		return this.muzzle;
	}

	public bool get_SlideLockedBack()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunSlide_o *x;

		x = this.slide;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = this.slide._IsLockedBack_k__BackingField != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	[CompilerGenerated]
	public bool get_IsAuthority()
	{
		return this._IsAuthority_k__BackingField;
	}

	[CompilerGenerated]
	public void set_IsAuthority(bool value)
	{
		this._IsAuthority_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_SpareRounds()
	{
		return this._SpareRounds_k__BackingField;
	}

	[CompilerGenerated]
	public void set_SpareRounds(int value)
	{
		this._SpareRounds_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_TriggerPull()
	{
		return this._TriggerPull_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TriggerPull(float value)
	{
		this._TriggerPull_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public void add_Fired(Action<ShotInfo> value)
	{
		System_Action_ShotInfo__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_ShotInfo__o *pSVar5;
		System_Action_ShotInfo__o *a;

		a = this.Fired;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<ShotInfo>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<ShotInfo>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Fired,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Fired(Action<ShotInfo> value)
	{
		System_Action_ShotInfo__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_ShotInfo__o *pSVar5;
		System_Action_ShotInfo__o *source;

		source = this.Fired;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<ShotInfo>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<ShotInfo>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Fired,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_DryFired(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.DryFired;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.DryFired,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_DryFired(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.DryFired;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.DryFired,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_TailPlayed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.TailPlayed;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.TailPlayed,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_TailPlayed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.TailPlayed;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.TailPlayed,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_LiveRoundEjected(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.LiveRoundEjected;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.LiveRoundEjected,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_LiveRoundEjected(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.LiveRoundEjected;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.LiveRoundEjected,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_SpentEjected(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.SpentEjected;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.SpentEjected,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_SpentEjected(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.SpentEjected;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.SpentEjected,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_ShotPlayed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.ShotPlayed;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.ShotPlayed,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_ShotPlayed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.ShotPlayed;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.ShotPlayed,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public static void add_LocalShotFired(Action<Gun> value)
	{
		System_Action_Gun__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Gun__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_Gun__o *a;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		a = Wardraft_Weapons_Gun.LocalShotFired;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Gun>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Gun>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(Wardraft_Weapons_Gun_TypeInfo.static_fields,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_LocalShotFired(Action<Gun> value)
	{
		System_Action_Gun__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Gun__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_Gun__o *source;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		source = Wardraft_Weapons_Gun.LocalShotFired;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Gun>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Gun>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(Wardraft_Weapons_Gun_TypeInfo.static_fields,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public HandGrabber get_Holder()
	{
		bool bVar1;
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *x;

		x = this.grabbable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pWVar2 = 0x0;
		if (bVar1) {
			pWVar2 = this.grabbable._Holder_k__BackingField;
		}
		return pWVar2;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_Grabbable_o *pWVar4;
		Wardraft_Interaction_Grabbable_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		ppWVar5 = &this.grabbable;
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

	public void GetAimRay(out Vector3 origin, out Vector3 direction)
	{
		float y;
		float z;
		float y_00;
		float z_00;
		byte k;
		bool bVar1;
		UnityEngine_Transform_o *y_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *pMVar2;
		MethodInfo *in_x5;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Weapons_MuzzleEffects_o *x;
		Wardraft_Weapons_ScopeView_o *x_00;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float in_s7;
		float fVar11;
		float fVar12;
		float fVar13;
		float t;
		float x_01;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o axis;
		float fStack_114;
		float fStack_110;
		float fStack_108;
		float fStack_104;
		float fStack_fc;
		float fStack_f8;
		float fStack_f4;
		UnityEngine_Vector3_o UStack_e8;
		UnityEngine_Vector3_o UStack_d8;
		float fStack_cc;
		UnityEngine_Transform_o *pUStack_c8;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;
		float fStack_58;
		byte abStack_54 [4];

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		pUStack_c8 = 0x0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		abStack_54[0] = 0;
		fStack_58 = 0.0;
		UStack_d8.x = 0.0;
		UStack_d8.y = 0.0;
		UStack_d8.z = 0.0;
		fStack_cc = 0.0;
		UStack_e8.z = 0.0;
		UStack_e8.x = 0.0;
		UStack_e8.y = 0.0;
		this._AimWeight_k__BackingField = 0.0;
		bVar1 = Wardraft_Weapons_Gun.SightLine(this,&UStack_b0,&UStack_c0,abStack_54,&pUStack_c8,in_x5);
		pUVar3 = this.muzzle;
		if (pUVar3 == null) goto LAB_026d0814;
		if (!bVar1) {
			UVar14 = UnityEngine_Transform.get_position(pUVar3);
			origin.x = UVar14.x;
			origin.y = UVar14.y;
			origin.z = UVar14.z;
			if (this.muzzle == null) goto LAB_026d0814;
			UVar14 = UnityEngine_Transform.get_forward(this.muzzle);
			fVar10 = UVar14.z;
			fVar8 = UVar14.y;
			fVar7 = UVar14.x;
		LAB_026d074c:
			direction.x = fVar7;
			direction.y = fVar8;
			direction.z = fVar10;
			return;
		}
		pUVar3 = UnityEngine_Transform.get_parent(pUVar3);
		y_01 = UnityEngine_Component.get_transform(this);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,y_01);
		if (bVar1) {
			if (this.muzzle == null) goto LAB_026d0814;
			UVar14 = UnityEngine_Transform.get_localPosition(this.muzzle);
			fVar10 = UVar14.z;
			fVar8 = UVar14.y;
			fVar7 = UVar14.x;
		}
		else {
			pUVar3 = UnityEngine_Component.get_transform(this);
			if ((this.muzzle == null) || (UVar14 = UnityEngine_Transform.get_position(this.muzzle), pUVar3 == null)) goto LAB_026d0814;
			UVar14 = UnityEngine_Transform.InverseTransformPoint(pUVar3,UVar14);
			fVar10 = UVar14.z;
			fVar8 = UVar14.y;
			fVar7 = UVar14.x;
		}
		z_00 = UStack_b0.z;
		z = UStack_c0.z;
		y = UStack_c0.y;
		fVar9 = UStack_c0.x;
		fVar6 = UStack_b0.x;
		y_00 = UStack_b0.y;
		UVar14.y = UStack_c0.y;
		UVar14.x = UStack_c0.x;
		UVar14.z = UStack_c0.z;
		x = this.muzzleEffects;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pMVar2 = extraout_x1;
		fVar13 = fVar7;
		fStack_108 = fVar10;
		fStack_104 = fVar8;
		if (bVar1) {
			if (this.muzzleEffects == null) goto LAB_026d0814;
			pUVar3 = UnityEngine_Component.get_transform(this.muzzleEffects);
			UVar15 = Wardraft_Weapons_Gun.LocalPoint(this,pUVar3,method_00);
			pMVar2 = extraout_x1_00;
			fVar13 = UVar15.x;
			fStack_108 = UVar15.z;
			fStack_104 = UVar15.y;
		}
		k = abStack_54[0];
		fVar5 = (fVar10 - z_00) * z + (fVar7 - fVar6) * fVar9 + (fVar8 - y_00) * y;
		fStack_f4 = fVar6 + fVar9 * fVar5;
		fStack_f8 = y_00 + y * fVar5;
		fStack_fc = z_00 + z * fVar5;
		fVar5 = fVar9;
		fVar12 = y;
		fVar11 = z;
		if (abStack_54[0] == 3) {
			x_00 = this.scopeView;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			t = 0.0;
			if (bVar1) {
				if (this.scopeView == null) goto LAB_026d0814;
				t = this.scopeView._AimWeight_k__BackingField;
			}
		}
		else {
			bVar1 = Wardraft_Weapons_Gun.get_UsesEyeAim(this,pMVar2);
			t = 0.0;
			if (bVar1) {
				Wardraft_Weapons_SightEye.ConeOf(k,&fStack_58,&fStack_cc);
				pUVar3 = pUStack_c8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar2 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				if (bVar1) {
					UVar15 = Wardraft_Weapons_Gun.LocalPoint(this,pUStack_c8,pMVar2);
					fStack_114 = UVar15.z;
					fStack_110 = UVar15.y;
					x_01 = UVar15.x;
				}
				else {
					x_01 = fVar6 + fVar9 * 0.1;
					fStack_110 = y_00 + y * 0.1;
					fStack_114 = z_00 + z * 0.1;
				}
				pUVar3 = UnityEngine_Component.get_transform(this);
				if (pUVar3 == null) goto LAB_026d0814;
				UVar15 = UnityEngine_Transform.TransformPoint(pUVar3,x_01,fStack_110,fStack_114);
				pUVar3 = UnityEngine_Component.get_transform(this);
				if (pUVar3 == null) goto LAB_026d0814;
				UVar16 = UnityEngine_Transform.TransformPoint(pUVar3,fVar6,y_00,z_00);
				pUVar3 = UnityEngine_Component.get_transform(this);
				if (pUVar3 == null) goto LAB_026d0814;
				axis = UnityEngine_Transform.TransformDirection(pUVar3,fVar9,y,z);
				t = Wardraft_Weapons_SightEye.Weight(UVar16,UVar15,axis,in_s7,fStack_58,&UStack_e8,&UStack_d8);
				if ((k != 2) && (0.0 < t)) {
					pUVar3 = UnityEngine_Component.get_transform(this);
					if (pUVar3 == null) goto LAB_026d0814;
					UVar15.z = UStack_d8.z;
					UVar15.x = UStack_d8.x;
					UVar15.y = UStack_d8.y;
					UVar15 = UnityEngine_Transform.InverseTransformDirection(pUVar3,UVar15);
					fVar11 = UVar15.z;
					fVar12 = UVar15.y;
					fVar5 = UVar15.x;
					UStack_e8._0_8_ = UVar15._0_8_;
					UStack_e8.z = fVar11;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar6 = SQRT(fVar11 * fVar11 + fVar5 * fVar5 + fVar12 * fVar12);
					if (fVar6 <= 1e-05) {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar5 = (pUVar4.zeroVector).x;
						fVar12 = (pUVar4.zeroVector).y;
						fVar11 = (pUVar4.zeroVector).z;
					}
					else {
						fVar5 = fVar5 / fVar6;
						fVar12 = fVar12 / fVar6;
						fVar11 = fVar11 / fVar6;
					}
					fVar7 = (fVar10 - fStack_114) * fVar11 + (fVar7 - x_01) * fVar5 + (fVar8 - fStack_110) * fVar12;
					fStack_f4 = x_01 + fVar5 * fVar7;
					fStack_f8 = fStack_110 + fVar12 * fVar7;
					fStack_fc = fStack_114 + fVar11 * fVar7;
				}
			}
		}
		this._AimWeight_k__BackingField = t;
		pUVar3 = UnityEngine_Component.get_transform(this);
		fVar7 = t;
		if (1.0 < t) {
			fVar7 = 1.0;
		}
		if (t < 0.0) {
			fVar7 = 0.0;
		}
		if (pUVar3 != null) {
			UVar15 = UnityEngine_Transform.TransformPoint(pUVar3,fVar13 + fVar7 * (fStack_f4 - fVar13), fStack_104 + fVar7 * (fStack_f8 - fStack_104), fStack_108 + fVar7 * (fStack_fc - fStack_108));
			origin.x = UVar15.x;
			origin.y = UVar15.y;
			origin.z = UVar15.z;
			pUVar3 = UnityEngine_Component.get_transform(this);
			fVar7 = fVar5;
			fVar8 = fVar12;
			fVar10 = fVar11;
			if ((t < 1.0) && (fVar7 = fVar9, fVar8 = y, fVar10 = z, 0.0 < t)) {
				UVar16.y = fVar12;
				UVar16.x = fVar5;
				UVar16.z = fVar11;
				UVar14 = UnityEngine_Vector3.Slerp(UVar14,UVar16,t);
				fVar7 = UVar14.x;
				fVar8 = UVar14.y;
				fVar10 = UVar14.z;
			}
			if (pUVar3 != null) {
				UVar14 = UnityEngine_Transform.TransformDirection(pUVar3,fVar7,fVar8,fVar10);
				fVar10 = UVar14.z;
				fVar8 = UVar14.y;
				fVar7 = UVar14.x;
				UStack_e8._0_8_ = UVar14._0_8_;
				UStack_e8.z = fVar10;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar9 = SQRT(fVar10 * fVar10 + fVar7 * fVar7 + fVar8 * fVar8);
				if (fVar9 <= 1e-05) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar7 = (pUVar4.zeroVector).x;
					fVar8 = (pUVar4.zeroVector).y;
					fVar10 = (pUVar4.zeroVector).z;
				}
				else {
					fVar7 = fVar7 / fVar9;
					fVar8 = fVar8 / fVar9;
					fVar10 = fVar10 / fVar9;
				}
				goto LAB_026d074c;
			}
		}
		LAB_026d0814:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public float get_AimWeight()
	{
		return this._AimWeight_k__BackingField;
	}

	[CompilerGenerated]
	private void set_AimWeight(float value)
	{
		this._AimWeight_k__BackingField = value;
		return;
	}

	public int UpdateAimEye()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		Wardraft_Weapons_SightEye_EyePick_o *__this_00;
		float x;
		float y;
		float z;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o axis;
		byte abStack_74 [4];
		UnityEngine_Vector3_o UStack_70;
		UnityEngine_Vector3_o UStack_60;
		UnityEngine_Transform_o *pUStack_18;

		UStack_60.z = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		UStack_70.z = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		pUStack_18 = 0x0;
		abStack_74[0] = 0;
		bVar1 = Wardraft_Weapons_Gun.SightLine(this,&UStack_60,&UStack_70,abStack_74,&pUStack_18,in_x5);
		pUVar3 = pUStack_18;
		if (bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				UVar4 = Wardraft_Weapons_Gun.LocalPoint(this,pUStack_18,method_00);
				z = UVar4.z;
				y = UVar4.y;
				x = UVar4.x;
			}
			else {
				x = UStack_60.x + UStack_70.x * 0.1;
				y = UStack_60.y + UStack_70.y * 0.1;
				z = UStack_60.z + UStack_70.z * 0.1;
			}
			__this_00 = this.EyePick;
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (pUVar3 != null) {
				UVar4 = UnityEngine_Transform.TransformPoint(pUVar3,UStack_60.x,UStack_60.y,UStack_60.z);
				pUVar3 = UnityEngine_Component.get_transform(this);
				if (pUVar3 != null) {
					point = UnityEngine_Transform.TransformPoint(pUVar3,x,y,z);
					pUVar3 = UnityEngine_Component.get_transform(this);
					if (pUVar3 != null) {
						axis = UnityEngine_Transform.TransformDirection(pUVar3,UStack_70.x,UStack_70.y,UStack_70.z);
						if (__this_00 != null) {
							iVar2 = Wardraft_Weapons_SightEye_EyePick.Update(__this_00,UVar4,point,axis);
							return iVar2;
						}
					}
				}
			}
		}
		else if (this.EyePick != null) {
			Wardraft_Weapons_SightEye_EyePick.Reset(this.EyePick);
			return -1;
		}
		ThrowNullReferenceException();
	}

	public bool SightLine(out Vector3 rearLocal, out Vector3 dirLocal, out SightKind kind, out Transform aimPoint)
	{
		UnityEngine_Transform_o **ppUVar1;
		bool bVar2;
		Wardraft_Weapons_ScopeView_o *pWVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *method_00;
		byte bVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		float fVar8;
		undefined4 uVar9;
		undefined4 uVar11;
		undefined8 uVar10;
		float fVar12;
		float fVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		UnityEngine_Vector3_o UVar18;

		pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar8 = (pUVar6.zeroVector).x;
		fVar12 = (pUVar6.zeroVector).y;
		fVar13 = (pUVar6.zeroVector).z;
		dirLocal.x = fVar8;
		dirLocal.y = fVar12;
		dirLocal.z = fVar13;
		rearLocal.x = fVar8;
		rearLocal.y = fVar12;
		rearLocal.z = fVar13;
		*kind = 0;
		*aimPoint = 0x0;
		func_0x026009b8(aimPoint,0);
		if (this.scopeChecked == false) {
			pWVar3 =  UnityEngine_Component.GetComponentInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentInChildren<ScopeView>__);
			this.scopeView = pWVar3;
			func_0x026009b8(&this.scopeView);
			this.scopeChecked = true;
		}
		pUVar7 = this._OpticRear_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar2) {
			pUVar7 = this._OpticFront_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar2) {
				UVar18 = Wardraft_Weapons_Gun.LocalPoint(this,this._OpticRear_k__BackingField,method_00);
				rearLocal.x = UVar18.x;
				rearLocal.y = UVar18.y;
				rearLocal.z = UVar18.z;
				UVar18 = Wardraft_Weapons_Gun.LocalPoint(this,this._OpticFront_k__BackingField,method_00);
				uVar14 = rearLocal.x;
				uVar16 = rearLocal.y;
				fVar8 = rearLocal.z;
				dirLocal.x = UVar18.x - (float)uVar14;
				dirLocal.y = UVar18.y - (float)uVar16;
				dirLocal.z = UVar18.z - fVar8;
				*kind = this._OpticKind_k__BackingField;
				pUVar7 = this._OpticReticle_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
				ppUVar1 = &this._OpticReticle_k__BackingField;
				if (!bVar2) {
					ppUVar1 = &this._OpticFront_k__BackingField;
				}
				pUVar7 = *ppUVar1;
				goto LAB_026d09dc;
			}
		}
		pUVar7 = this.sightRear;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (!bVar2) {
			return false;
		}
		pUVar7 = this.sightFront;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (!bVar2) {
			return false;
		}
		if (this.sightRear != null) {
			pUVar7 = UnityEngine_Transform.get_parent(this.sightRear);
			pUVar4 = UnityEngine_Component.get_transform(this);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar7,pUVar4);
			if (!bVar2) {
				return false;
			}
			if (this.sightFront != null) {
				pUVar7 = UnityEngine_Transform.get_parent(this.sightFront);
				pUVar4 = UnityEngine_Component.get_transform(this);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar7,pUVar4);
				if (!bVar2) {
					return false;
				}
				if (this.sightRear != null) {
					UVar18 = UnityEngine_Transform.get_localPosition(this.sightRear);
					rearLocal.x = UVar18.x;
					rearLocal.y = UVar18.y;
					rearLocal.z = UVar18.z;
					if (this.sightFront != null) {
						UVar18 = UnityEngine_Transform.get_localPosition(this.sightFront);
						uVar15 = rearLocal.x;
						uVar17 = rearLocal.y;
						fVar8 = rearLocal.z;
						dirLocal.x = UVar18.x - (float)uVar15;
						dirLocal.y = UVar18.y - (float)uVar17;
						dirLocal.z = UVar18.z - fVar8;
						pWVar3 = this.scopeView;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
						bVar5 = 3;
						if (!bVar2) {
							bVar5 = 0;
						}
						*kind = bVar5;
						pUVar7 = this.sightFront;
		LAB_026d09dc:
						*aimPoint = pUVar7;
						func_0x026009b8(aimPoint);
						fVar8 = dirLocal.x * dirLocal.x + dirLocal.y * dirLocal.y + dirLocal.z * dirLocal.z;
						if (fVar8 < 1e-08) {
							return false;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar8 = SQRT(fVar8);
						if (fVar8 <= 1e-05) {
							pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar10._0_4_ = (pUVar6.zeroVector).x;
							uVar10._4_4_ = (pUVar6.zeroVector).y;
							fVar8 = (pUVar6.zeroVector).z;
						}
						else {
							uVar9 = dirLocal.x;
							uVar11 = dirLocal.y;
							uVar10 = CONCAT44((float)uVar11 / fVar8,(float)uVar9 / fVar8);
							fVar8 = dirLocal.z / fVar8;
						}
						dirLocal.x = (float)(int)uVar10;
						dirLocal.y = (float)(int)((ulong)uVar10 >> 0x20);
						dirLocal.z = fVar8;
						return true;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public Vector3 LocalPoint(Transform t)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o point;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		if (bVar1) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar4 = (pUVar3.zeroVector).x;
			fVar5 = (pUVar3.zeroVector).y;
			fVar6 = (pUVar3.zeroVector).z;
		LAB_026d0e6c:
			UVar7.y = fVar5;
			UVar7.x = fVar4;
			UVar7.z = fVar6;
			return UVar7;
		}
		pUVar2 = UnityEngine_Component.get_transform(this);
		if (t != null) {
			bVar1 = UnityEngine_Transform.IsChildOf(t,pUVar2);
			if (bVar1) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar3.zeroVector).x;
				fVar5 = (pUVar3.zeroVector).y;
				fVar6 = (pUVar3.zeroVector).z;
				while( true ) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(t,null);
					if (!bVar1) goto LAB_026d0e6c;
					pUVar2 = UnityEngine_Component.get_transform(this);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(t,pUVar2);
					if (!bVar1) goto LAB_026d0e6c;
					if (t == null) break;
					UVar7 = UnityEngine_Transform.get_localPosition(t);
					rotation = UnityEngine_Transform.get_localRotation(t);
					UVar8 = UnityEngine_Transform.get_localScale(t);
					point.x = fVar4 * UVar8.x;
					point.y = fVar5 * UVar8.y;
					point.z = fVar6 * UVar8.z;
					UVar8 = UnityEngine_Quaternion.op_Multiply(rotation,point);
					fVar6 = UVar7.z + UVar8.z;
					fVar4 = UVar7.x + UVar8.x;
					fVar5 = UVar7.y + UVar8.y;
					t = UnityEngine_Transform.get_parent(t);
				}
			}
			else {
				pUVar2 = UnityEngine_Component.get_transform(this);
				UVar7 = UnityEngine_Transform.get_position(t);
				if (pUVar2 != null) {
					UVar7 = UnityEngine_Transform.InverseTransformPoint(pUVar2,UVar7);
					fVar6 = UVar7.z;
					fVar5 = UVar7.y;
					fVar4 = UVar7.x;
					goto LAB_026d0e6c;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public Transform get_OpticRear()
	{
		return this._OpticRear_k__BackingField;
	}

	[CompilerGenerated]
	public void set_OpticRear(Transform value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this._OpticRear_k__BackingField = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this._OpticRear_k__BackingField >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this._OpticRear_k__BackingField >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public Transform get_OpticFront()
	{
		return this._OpticFront_k__BackingField;
	}

	[CompilerGenerated]
	public void set_OpticFront(Transform value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this._OpticFront_k__BackingField = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this._OpticFront_k__BackingField >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this._OpticFront_k__BackingField >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public SightKind get_OpticKind()
	{
		return this._OpticKind_k__BackingField;
	}

	[CompilerGenerated]
	public void set_OpticKind(SightKind value)
	{
		this._OpticKind_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Transform get_OpticReticle()
	{
		return this._OpticReticle_k__BackingField;
	}

	[CompilerGenerated]
	public void set_OpticReticle(Transform value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this._OpticReticle_k__BackingField = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this._OpticReticle_k__BackingField >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this._OpticReticle_k__BackingField >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public GunData get_BaseData()
	{
		long lVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *x;

		x = this.baseData;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		lVar1 = 0x120;
		if (!bVar2) {
			lVar1 = 0x20;
		}
		return *(Wardraft_Weapons_GunData_o **)((long)&this.klass + lVar1);
	}

	public void SetEffectiveData(GunData effective)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_GunData_o **ppWVar4;
		Wardraft_Weapons_GunData_o *x;

		x = this.baseData;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppWVar4 = &this.baseData;
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
			this.baseData = this.data;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(effective,null);
			if (!bVar3) {
				effective = *ppWVar4;
			}
			ppWVar4 = &this.data;
			*ppWVar4 = effective;
		}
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

	public void RefreshSights()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;

		this.scopeChecked = false;
		this.scopeView = 0x0;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this.scopeView >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this.scopeView >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private bool get_UsesEyeAim()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		Wardraft_Interaction_Grabbable_o *x;

		if (this.TestEyeAim == false) {
			if (this._IsAuthority_k__BackingField != false) {
				x = this.grabbable;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (this.grabbable != null) {
						pWVar3 = this.grabbable._Holder_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = FUN_0546718c(pWVar3,0);
						return (bool)(~bVar2 & 1);
					}
					ThrowNullReferenceException();
				}
			}
			bVar1 = false;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	public PhysicalCasingEjector get_PhysicalCasings()
	{
		return this.physicalCasings;
	}

	private void OnEnable()
	{
		bool bVar1;
		System_Action_o *pSVar2;
		System_Action_Magazine__o *pSVar3;
		System_Action_bool__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Weapons_GunSlide_o *pWVar4;
		Wardraft_Weapons_MagazineWell_o *pWVar5;
		Wardraft_Weapons_FireSelector_o *pWVar6;
		Wardraft_Weapons_TubeMagazine_o *pWVar7;

		pWVar4 = this.slide;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar1) {
			pWVar4 = this.slide;
			pSVar2 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_Gun_OnSlidePulledBack__);
			if (pWVar4 == null) goto LAB_026d16c8;
			Wardraft_Weapons_GunSlide.add_PulledBack(pWVar4,pSVar2);
			pWVar4 = this.slide;
			pSVar2 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_Gun_OnSlideReturnedForward__);
			if (pWVar4 == null) goto LAB_026d16c8;
			Wardraft_Weapons_GunSlide.add_ReturnedForward(pWVar4,pSVar2);
		}
		pWVar5 = this.magazineWell;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar1) {
			pWVar5 = this.magazineWell;
			pSVar3 = func_0x02600c80(System_Action<Magazine>_TypeInfo);
			System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Gun_OnMagInserted__,null);
			if (pWVar5 == null) goto LAB_026d16c8;
			Wardraft_Weapons_MagazineWell.add_Inserted(pWVar5,pSVar3);
			pWVar5 = this.magazineWell;
			pSVar3 = func_0x02600c80(System_Action<Magazine>_TypeInfo);
			System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Gun_OnMagEjected__,null);
			if (pWVar5 == null) goto LAB_026d16c8;
			Wardraft_Weapons_MagazineWell.add_Ejected(pWVar5,pSVar3);
			pWVar5 = this.magazineWell;
			pSVar3 = func_0x02600c80(System_Action<Magazine>_TypeInfo);
			System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Gun_OnMagSeated__,null);
			if (pWVar5 == null) goto LAB_026d16c8;
			Wardraft_Weapons_MagazineWell.add_Seated(pWVar5,pSVar3);
		}
		pWVar6 = this.selector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar1) {
			pWVar6 = this.selector;
			__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
			method_00 = Method_Wardraft_Weapons_Gun_OnSelectorChanged__;
			System_Action<bool>.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_Gun_OnSelectorChanged__,null);
			if (pWVar6 == null) goto LAB_026d16c8;
			Wardraft_Weapons_FireSelector.add_Changed(pWVar6,__this_00,method_00);
		}
		pWVar7 = this.tube;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (!bVar1) {
			return;
		}
		pWVar7 = this.tube;
		pSVar3 = func_0x02600c80(System_Action<Magazine>_TypeInfo);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Gun_OnShellLoaded__,null);
		if (pWVar7 != null) {
			Wardraft_Weapons_TubeMagazine.add_ShellLoaded(pWVar7,pSVar3);
			pWVar7 = this.tube;
			pSVar2 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar2,this,(longlong)Method_Wardraft_Weapons_Gun_OnTubeChanged__);
			if (pWVar7 != null) {
				Wardraft_Weapons_TubeMagazine.add_RoundsChanged(pWVar7,pSVar2);
				if (this.tube != null) {
					this.lastTubeRounds = this.tube._Rounds_k__BackingField;
					return;
				}
			}
		}
		LAB_026d16c8:
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		bool bVar1;
		System_Action_o *pSVar2;
		System_Action_Magazine__o *pSVar3;
		System_Action_bool__o *__this_00;
		System_Delegate_o *pSVar4;
		System_Action_o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Weapons_GunSlide_o *pWVar6;
		Wardraft_Weapons_MagazineWell_o *pWVar7;
		Wardraft_Weapons_FireSelector_o *pWVar8;
		Wardraft_Weapons_TubeMagazine_o *pWVar9;
		System_Action_o **ppSVar10;
		System_Action_o *source;

		pWVar6 = this.slide;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar1) {
			pWVar6 = this.slide;
			pSVar2 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_Gun_OnSlidePulledBack__);
			if (pWVar6 == null) goto LAB_026d1a4c;
			Wardraft_Weapons_GunSlide.remove_PulledBack(pWVar6,pSVar2);
			pWVar6 = this.slide;
			pSVar2 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_Gun_OnSlideReturnedForward__);
			if (pWVar6 == null) goto LAB_026d1a4c;
			Wardraft_Weapons_GunSlide.remove_ReturnedForward(pWVar6,pSVar2);
		}
		pWVar7 = this.magazineWell;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar1) {
			pWVar7 = this.magazineWell;
			pSVar3 = func_0x02600c80(System_Action<Magazine>_TypeInfo);
			System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Gun_OnMagInserted__,null);
			if (pWVar7 == null) goto LAB_026d1a4c;
			Wardraft_Weapons_MagazineWell.remove_Inserted(pWVar7,pSVar3);
			pWVar7 = this.magazineWell;
			pSVar3 = func_0x02600c80(System_Action<Magazine>_TypeInfo);
			System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Gun_OnMagEjected__,null);
			if (pWVar7 == null) goto LAB_026d1a4c;
			Wardraft_Weapons_MagazineWell.remove_Ejected(pWVar7,pSVar3);
			pWVar7 = this.magazineWell;
			pSVar3 = func_0x02600c80(System_Action<Magazine>_TypeInfo);
			System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Gun_OnMagSeated__,null);
			if (pWVar7 == null) goto LAB_026d1a4c;
			Wardraft_Weapons_MagazineWell.remove_Seated(pWVar7,pSVar3);
		}
		pWVar8 = this.selector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if (bVar1) {
			pWVar8 = this.selector;
			__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
			method_00 = Method_Wardraft_Weapons_Gun_OnSelectorChanged__;
			System_Action<bool>.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_Gun_OnSelectorChanged__,null);
			if (pWVar8 == null) goto LAB_026d1a4c;
			Wardraft_Weapons_FireSelector.remove_Changed(pWVar8,__this_00,method_00);
		}
		pWVar9 = this.tube;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (!bVar1) {
			return;
		}
		pWVar9 = this.tube;
		pSVar3 = func_0x02600c80(System_Action<Magazine>_TypeInfo);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Gun_OnShellLoaded__,null);
		if (pWVar9 != null) {
			Wardraft_Weapons_TubeMagazine.remove_ShellLoaded(pWVar9,pSVar3);
			pWVar9 = this.tube;
			pSVar2 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar2,this,(longlong)Method_Wardraft_Weapons_Gun_OnTubeChanged__);
			if (pWVar9 != null) {
				ppSVar10 = &pWVar9.RoundsChanged;
				source = *ppSVar10;
				while ((pSVar4 = System_Delegate.Remove(source,pSVar2), pSVar4 == 0x0 || (pSVar4.klass == System_Action_TypeInfo))) {
					pSVar5 = func_0x025c3720(ppSVar10,pSVar4,source);
					bVar1 = source == pSVar5;
					source = pSVar5;
					if (bVar1) {
						return;
					}
				}
				ThrowInvalidCastException(pSVar4);
			}
		}
		LAB_026d1a4c:
		ThrowNullReferenceException();
	}

	private void Start()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Rigidbody_o *item;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *x;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar3;
		UnityEngine_Rigidbody_array *pUVar4;
		Wardraft_Weapons_Bullet_o *pWVar5;
		Wardraft_Weapons_CasingEjector_o *x_00;
		Wardraft_Weapons_PhysicalCasingEjector_o *pWVar6;
		System_Collections_Generic_List_Rigidbody__o *__this_00;
		Wardraft_Weapons_AmmoType_o *x_01;
		Wardraft_Weapons_Casing_o *x_02;

		if (this.data != null) {
			pWVar5 = this.data.bulletPrefab;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (bVar2) {
				if (this.data == null) goto LAB_026d1b94;
				pWVar5 = this.data.bulletPrefab;
				if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Effects_PrefabPool.Prewarm<object>(pWVar5,0x60,0x60, Method_Wardraft_Effects_PrefabPool_Prewarm<Bullet>__);
			}
			x_00 = this.casingEjector;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar3 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar2) {
				if (this.casingEjector == null) goto LAB_026d1b94;
				Wardraft_Weapons_CasingEjector.Prewarm(0x1,this.data,pMVar3);
			}
			pWVar6 = this.physicalCasings;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (!bVar2) {
				return;
			}
			pWVar6 = this.physicalCasings;
			if (pWVar6 != null) {
				x = this.data;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (bVar2) {
					return;
				}
				if (x != null) {
					x_01 = x.ammo;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x_01,null);
					if (bVar2) {
						return;
					}
					if (x.ammo != null) {
						x_02 = x.ammo.spentCasingPrefab;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x_02,null);
						if (bVar2) {
							return;
						}
						if (x.ammo != null) {
							pWVar6.visualSource = x.ammo.spentCasingPrefab;
							func_0x026009b8(&pWVar6.visualSource);
							__this_00 = pWVar6.pool;
							pMVar3 = extraout_x1_00;
							while ((__this_00 != 0x0 && (pWVar6.active != null))) {
								if (pWVar6.poolSize <= pWVar6.active._size + __this_00._size) {
									return;
								}
								item = Wardraft_Weapons_PhysicalCasingEjector.Create(pWVar6,pMVar3);
								pMVar3 = Method_System_Collections_Generic_List<Rigidbody>_Add__;
								pUVar4 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pUVar4 == null) break;
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pUVar4.Length) {
									__this_00._size = uVar1 + 1;
									pUVar4[(int)uVar1] = item;
									func_0x026009b8();
									pMVar3 = extraout_x1_01;
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(__this_00, item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
									pMVar3 = extraout_x1_02;
								}
								__this_00 = pWVar6.pool;
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		LAB_026d1b94:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_06;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_07;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_08;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_09;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_10;
		Wardraft_Interaction_HandGrabber_o *method_01;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar3;
		MethodInfo *pMVar4;
		Wardraft_Weapons_GunData_o *pWVar5;
		System_Action_o *pSVar6;
		Wardraft_Interaction_HandGrabber_o *hand;
		Wardraft_Weapons_MagazineWell_o *x;
		Wardraft_Weapons_Revolver_o *pWVar7;
		Wardraft_Weapons_GunSlide_o *pWVar8;
		Wardraft_Weapons_FireSelector_o *pWVar9;
		byte bVar10;
		float fVar11;
		bool abStack_34 [4];

		Wardraft_Weapons_Gun.UpdateActionLatch(this,method);
		if (this.grabbable == null) {
		LAB_026d1f88:
			ThrowNullReferenceException();
		}
		hand = this.grabbable._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(hand,null);
		if (bVar1) {
			if (this.triggerDown != false) {
				Wardraft_Weapons_Gun.EndTriggerPull(this,method_00);
			}
			this._TriggerPull_k__BackingField = 0.0;
			return;
		}
		if (hand == null) goto LAB_026d1f88;
		if (hand._PrimaryButtonPressedThisFrame_k__BackingField != false) {
			x = this.magazineWell;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.magazineWell == null) goto LAB_026d1f88;
				Wardraft_Weapons_MagazineWell.Eject(this.magazineWell,hand._Velocity_k__BackingField);
			}
			if (hand._PrimaryButtonPressedThisFrame_k__BackingField != false) {
				pWVar7 = this.revolver;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
				if ((bVar1) && (this._IsAuthority_k__BackingField != false)) {
					if (this.revolver == null) goto LAB_026d1f88;
					Wardraft_Weapons_Revolver.ToggleOpen(this.revolver);
				}
			}
		}
		if (hand._SecondaryButtonPressedThisFrame_k__BackingField != false) {
			pWVar8 = this.slide;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar8,null);
			if (bVar1) {
				if (this.slide == null) goto LAB_026d1f88;
				Wardraft_Weapons_GunSlide.ReleaseLock(this.slide);
			}
		}
		pWVar9 = this.selector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (bVar1) {
			if (this._FireSwitch_k__BackingField == false) {
				pMVar4 = extraout_x1_00;
				if (hand._StickFlickThisFrame_k__BackingField != 0) {
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_01;
					}
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_03;
					}
					iVar2 = Wardraft_Weapons_Gun. _SelectorFlicksNoSwitch_k__BackingField;
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_05;
					}
					Wardraft_Weapons_Gun._SelectorFlicksNoSwitch_k__BackingField = iVar2 + 1;
				}
				if (this._IsAuthority_k__BackingField != false) {
					pWVar9 = this.selector;
					if (pWVar9 == null) goto LAB_026d1f88;
					Wardraft_Weapons_FireSelector.Init(pWVar9,pMVar4);
					iVar2 = pWVar9._Index_k__BackingField;
					if (iVar2 != pWVar9._SpawnIndex_k__BackingField) {
						pWVar9._Index_k__BackingField = pWVar9._SpawnIndex_k__BackingField;
						pWVar9.leverBlend = 0.0;
						pWVar9.shownFrom = iVar2;
						if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar2 = Wardraft_Weapons_Gun._SelectorResets_k__BackingField;
						if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Weapons_Gun._SelectorResets_k__BackingField = iVar2 + 1;
					}
				}
			}
			else if (hand._StickFlickThisFrame_k__BackingField != 0) {
				if ((0.2 <= hand._TriggerValue_k__BackingField) || (fVar11 = UnityEngine_Time.get_time(), fVar11 < this.lastRealShotAt + 0.3)) {
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar2 = Wardraft_Weapons_Gun._SelectorFlicksIgnored_k__BackingField;
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_Gun._SelectorFlicksIgnored_k__BackingField = iVar2 + 1;
				}
				else {
					if (this.selector == null) goto LAB_026d1f88;
					Wardraft_Weapons_FireSelector.Step(this.selector,hand._StickFlickThisFrame_k__BackingField,pMVar3);
				}
			}
		}
		method_01 = hand;
		abStack_34[0] = false;
		if (hand == null) goto LAB_026d2314;
		fVar11 = hand._TriggerValue_k__BackingField;
		if ((fVar11 < 0.7) || (this.stuckWatchDown != false)) {
			if ((fVar11 <= 0.3) && (this.stuckWatchDown != false)) {
				this.stuckWatchDown = false;
			}
		}
		else {
			this.stuckWatchDown = true;
			if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar3 = 0x0;
			iVar2 = Wardraft_Weapons_GunStuckLog._Logged_k__BackingField;
			Wardraft_Weapons_GunStuckLog.Pull(this,hand);
			method_01 = extraout_x1_07;
			if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_09;
			}
			if (Wardraft_Weapons_GunStuckLog._Logged_k__BackingField != iVar2) {
				Wardraft_Weapons_Gun.LogStuckNet(this,method_01);
				method_01 = extraout_x1_10;
			}
		}
		pWVar5 = this.data;
		this._TriggerPull_k__BackingField = fVar11;
		if (this.triggerDown == false) {
			if (pWVar5 == null) goto LAB_026d2314;
			if (fVar11 < pWVar5.triggerPullThreshold) goto LAB_026d215c;
			bVar10 = 1;
			this.triggerDown = true;
			this.shotsThisPull = 0;
			Wardraft_Weapons_Gun.NetCheck(this,0x0,pMVar3);
			method_01 = extraout_x1_15;
		}
		else {
			if (pWVar5 == null) goto LAB_026d2314;
			if (fVar11 <= pWVar5.triggerResetThreshold) {
				Wardraft_Weapons_Gun.EndTriggerPull(this,method_01);
				method_01 = extraout_x1_11;
			}
		LAB_026d215c:
			bVar10 = 0;
		}
		Wardraft_Weapons_Gun.UpdateActionLatch(this,method_01);
		if (this.actionOpen != false) {
			return;
		}
		pWVar7 = this.revolver;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar4 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
		pMVar3 = extraout_x1_12;
		if (((bVar10 & bVar1) == 1) && (this._IsAuthority_k__BackingField != false)) {
			fVar11 = UnityEngine_Time.get_time();
			if (fVar11 < this.nextShotTime) {
				return;
			}
			if (this.revolver == null) goto LAB_026d2314;
			pMVar4 = 0x0;
			bVar1 = Wardraft_Weapons_Revolver.PullTrigger(this.revolver,abStack_34);
			if (!bVar1) {
				return;
			}
			this._HasRoundChambered_k__BackingField = abStack_34[0];
			pMVar3 = extraout_x1_13;
		}
		if (bVar10 == 0) {
			iVar2 = Wardraft_Weapons_Gun.get_CurrentFireMode(this,pMVar3);
			pMVar3 = extraout_x1_16;
			if (iVar2 == 0) {
				return;
			}
		}
		else {
			if (this._HasRoundChambered_k__BackingField == false) {
				pWVar8 = this.slide;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
				if (!bVar1) {
					if (this.slide == null) goto LAB_026d2314;
					if (this.slide._IsLockedBack_k__BackingField != false) {
						return;
					}
				}
				bVar1 = Wardraft_Weapons_Gun.get_IsPump(this,method_02);
				if ((bVar1) || (bVar1 = Wardraft_Weapons_Gun.get_IsBoltAction(this,method_03), bVar1)) {
					Wardraft_Interaction_HandGrabber.Haptic(hand,0.12,0.02);
				}
				if (this.gunAudio != null) {
					Wardraft_Weapons_GunAudio.PlayEmptyClick(this.gunAudio,this.data,false);
					pSVar6 = this.DryFired;
					if (pSVar6 == null) {
						return;
					}
					(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
					return;
				}
		LAB_026d2314:
				ThrowNullReferenceException();
			}
			iVar2 = Wardraft_Weapons_Gun.get_CurrentFireMode(this,pMVar3);
			pMVar3 = extraout_x1_14;
			if (iVar2 == 0) goto LAB_026d2244;
		}
		if (this.triggerDown == false) {
			return;
		}
		LAB_026d2244:
		bVar1 = Wardraft_Weapons_Gun.get_IsBoltAction(this,pMVar3);
		if ((bVar1) || (fVar11 = UnityEngine_Time.get_time(), this.nextShotTime <= fVar11)) {
			Wardraft_Weapons_Gun.TryFire(this,hand,pMVar4);
		}
		return;
	}

	private void LogStuckNet()
	{
		System_String_o *pSVar1;
		undefined8 *puVar2;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Func_Gun__string__o *pSVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		pSVar4 = Wardraft_Weapons_Gun.StuckNetFields;
		if (pSVar4 == null) {
			return;
		}
		pSVar1 =  (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,this,pSVar4.method);
		pSVar1 = System_String.Concat("[GunStuck] net ",pSVar1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar3 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar3 = extraout_x1_01;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar8 = UnityEngine_Debug.s_Logger;
		lVar5 = *(long *)pUVar8;
		uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
		if (uVar6 != 0) {
			piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar7 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar2 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
					goto LAB_05439808;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
		(*(code *)*puVar2)(pUVar8,2,pSVar1,puVar2[1]);
		return;
	}

	[CompilerGenerated]
	public static int get_SelectorFlicksIgnored()
	{
		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_Gun._SelectorFlicksIgnored_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SelectorFlicksIgnored(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		Wardraft_Weapons_Gun._SelectorFlicksIgnored_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_SelectorFlicksNoSwitch()
	{
		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_Gun._SelectorFlicksNoSwitch_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SelectorFlicksNoSwitch(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		Wardraft_Weapons_Gun._SelectorFlicksNoSwitch_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_SelectorResets()
	{
		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_Gun._SelectorResets_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SelectorResets(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		Wardraft_Weapons_Gun._SelectorResets_k__BackingField = value;
		return;
	}

	private void HandleTrigger(HandGrabber hand)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_00;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_01;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_02;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_03;
		Wardraft_Interaction_HandGrabber_o *method_00;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x1_07;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Weapons_GunData_o *pWVar4;
		System_Action_o *pSVar5;
		Wardraft_Weapons_Revolver_o *x;
		Wardraft_Weapons_GunSlide_o *x_00;
		byte bVar6;
		float fVar7;
		bool abStack_34 [4];

		method_00 = hand;
		abStack_34[0] = false;
		if (hand == null) goto LAB_026d2314;
		fVar7 = hand._TriggerValue_k__BackingField;
		if ((fVar7 < 0.7) || (this.stuckWatchDown != false)) {
			if ((fVar7 <= 0.3) && (this.stuckWatchDown != false)) {
				this.stuckWatchDown = false;
			}
		}
		else {
			this.stuckWatchDown = true;
			if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method = 0x0;
			iVar2 = Wardraft_Weapons_GunStuckLog._Logged_k__BackingField;
			Wardraft_Weapons_GunStuckLog.Pull(this,hand);
			method_00 = extraout_x1_00;
			if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_02;
			}
			if (Wardraft_Weapons_GunStuckLog._Logged_k__BackingField != iVar2) {
				Wardraft_Weapons_Gun.LogStuckNet(this,method_00);
				method_00 = extraout_x1_03;
			}
		}
		pWVar4 = this.data;
		this._TriggerPull_k__BackingField = fVar7;
		if (this.triggerDown == false) {
			if (pWVar4 == null) goto LAB_026d2314;
			if (fVar7 < pWVar4.triggerPullThreshold) goto LAB_026d215c;
			bVar6 = 1;
			this.triggerDown = true;
			this.shotsThisPull = 0;
			Wardraft_Weapons_Gun.NetCheck(this,0x0,method);
			method_00 = extraout_x1_08;
		}
		else {
			if (pWVar4 == null) goto LAB_026d2314;
			if (fVar7 <= pWVar4.triggerResetThreshold) {
				Wardraft_Weapons_Gun.EndTriggerPull(this,method_00);
				method_00 = extraout_x1_04;
			}
		LAB_026d215c:
			bVar6 = 0;
		}
		Wardraft_Weapons_Gun.UpdateActionLatch(this,method_00);
		if (this.actionOpen != false) {
			return;
		}
		x = this.revolver;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_03 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pMVar3 = extraout_x1_05;
		if (((bVar6 & bVar1) == 1) && (this._IsAuthority_k__BackingField != false)) {
			fVar7 = UnityEngine_Time.get_time();
			if (fVar7 < this.nextShotTime) {
				return;
			}
			if (this.revolver == null) goto LAB_026d2314;
			method_03 = 0x0;
			bVar1 = Wardraft_Weapons_Revolver.PullTrigger(this.revolver,abStack_34);
			if (!bVar1) {
				return;
			}
			this._HasRoundChambered_k__BackingField = abStack_34[0];
			pMVar3 = extraout_x1_06;
		}
		if (bVar6 == 0) {
			iVar2 = Wardraft_Weapons_Gun.get_CurrentFireMode(this,pMVar3);
			pMVar3 = extraout_x1_09;
			if (iVar2 == 0) {
				return;
			}
		}
		else {
			if (this._HasRoundChambered_k__BackingField == false) {
				x_00 = this.slide;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar1) {
					if (this.slide == null) goto LAB_026d2314;
					if (this.slide._IsLockedBack_k__BackingField != false) {
						return;
					}
				}
				bVar1 = Wardraft_Weapons_Gun.get_IsPump(this,method_01);
				if ((bVar1) || (bVar1 = Wardraft_Weapons_Gun.get_IsBoltAction(this,method_02), bVar1)) {
					Wardraft_Interaction_HandGrabber.Haptic(hand,0.12,0.02);
				}
				if (this.gunAudio != null) {
					Wardraft_Weapons_GunAudio.PlayEmptyClick(this.gunAudio,this.data,false);
					pSVar5 = this.DryFired;
					if (pSVar5 == null) {
						return;
					}
					(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
					return;
				}
		LAB_026d2314:
				ThrowNullReferenceException();
			}
			iVar2 = Wardraft_Weapons_Gun.get_CurrentFireMode(this,pMVar3);
			pMVar3 = extraout_x1_07;
			if (iVar2 == 0) goto LAB_026d2244;
		}
		if (this.triggerDown == false) {
			return;
		}
		LAB_026d2244:
		bVar1 = Wardraft_Weapons_Gun.get_IsBoltAction(this,pMVar3);
		if ((bVar1) || (fVar7 = UnityEngine_Time.get_time(), this.nextShotTime <= fVar7)) {
			Wardraft_Weapons_Gun.TryFire(this,hand,method_03);
		}
		return;
	}

	private void EndTriggerPull()
	{
		Wardraft_Weapons_GunData_o *data;
		System_Action_o *pSVar1;

		data = this.data;
		this.triggerDown = false;
		if (data != null) {
			if (data.tailMinShots <= this.shotsThisPull) {
				if (this.gunAudio == null) goto LAB_026d1fe4;
				Wardraft_Weapons_GunAudio.PlayTail(this.gunAudio,data);
				pSVar1 = this.TailPlayed;
				if (pSVar1 != null) {
					(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
				}
			}
			this.shotsThisPull = 0;
			return;
		}
		LAB_026d1fe4:
		ThrowNullReferenceException();
	}

	private void TryFire(HandGrabber hand)
	{
		Wardraft_Combat_MuzzleBodyHit_Result_o *pWVar1;
		Wardraft_Weapons_ShotContext_o *shot;
		int iVar2;
		int part;
		ushort uVar3;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o normal;
		bool bVar4;
		Wardraft_Combat_MuzzleBodyHit_c *pWVar5;
		VirtualInvokeData *pVVar6;
		undefined8 uVar7;
		Wardraft_Combat_MuzzleBodyHit_StaticFields *pWVar8;
		Wardraft_Combat_CombatNetwork_o *pWVar9;
		Wardraft_Combat_IHittable_c *pWVar10;
		undefined4 uVar11;
		undefined4 uVar13;
		ulong uVar12;
		int *piVar14;
		undefined8 *puVar15;
		Wardraft_Combat_Hitbox_o *pWVar16;
		Wardraft_Combat_IHittable_o *pWVar17;
		int iVar18;
		float fVar19;
		undefined8 uVar20;
		float fVar21;
		undefined8 uVar22;
		undefined8 uVar23;
		float fVar24;
		Wardraft_Combat_Hitbox_o *pWStack_130;
		undefined8 uStack_128;
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		float fStack_108;
		undefined4 uStack_104;
		undefined4 uStack_100;
		float fStack_fc;
		Wardraft_Weapons_GunData_o *pWStack_f8;
		undefined8 uStack_f0;
		Wardraft_Weapons_Gun_o *pWStack_e8;
		undefined8 uStack_e0;
		Wardraft_Combat_Hitbox_o *pWStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;

		this.bodyHitPending = false;
		Wardraft_Weapons_Gun.FireShot(this,hand,method);
		if (this.bodyHitPending == false) {
			return;
		}
		this.bodyHitPending = false;
		iVar2 = this.data.pelletsPerShot;
		fVar19 = (this.bodyHit).normal.x;
		fVar21 = (this.bodyHit).normal.y;
		fVar24 = (this.bodyHit).normal.z;
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		pWVar1 = &this.bodyHit;
		shot = &this.bodyHitShot;
		if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uStack_e0 = 0;
		pWStack_f8 = 0x0;
		uStack_100 = 0;
		fStack_fc = 0.0;
		pWStack_e8 = 0x0;
		uStack_f0 = 0;
		uStack_118 = 0;
		uStack_120 = 0;
		fStack_108 = 0.0;
		uStack_104 = 0;
		uStack_110 = 0;
		uStack_128 = 0;
		pWStack_130 = 0x0;
		if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar18 = Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField;
		if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Combat_MuzzleBodyHit_TypeInfo;
		Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField = iVar18 + 1;
		uVar7 = *(undefined8 *)&(this.bodyHit).normal.z;
		uVar20._0_4_ = (this.bodyHit).ownPart;
		uVar20._4_4_ = (this.bodyHit).point.x;
		pWVar16 = pWVar1.hitbox;
		uVar23._0_4_ = (this.bodyHit).normal.x;
		uVar23._4_4_ = (this.bodyHit).normal.y;
		uVar22._0_4_ = (this.bodyHit).point.y;
		uVar22._4_4_ = (this.bodyHit).point.z;
		pWStack_d0 = pWVar16;
		uStack_c8 = uVar20;
		uStack_c0 = uVar22;
		uStack_b8 = uVar23;
		uStack_b0 = uVar7;
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar5 = Wardraft_Combat_MuzzleBodyHit_TypeInfo;
		}
		pWVar8 = pWVar5.static_fields;
		*(undefined8 *)&(pWVar8._LastApplied_k__BackingField).normal.z = uStack_b0;
		(pWVar8._LastApplied_k__BackingField).ownPart = (undefined4)uStack_c8;
		(pWVar8._LastApplied_k__BackingField).point.x = (float)uStack_c8._4_4_;
		(pWVar8._LastApplied_k__BackingField).hitbox = pWStack_d0;
		(pWVar8._LastApplied_k__BackingField).normal.x = (float)(undefined4)uStack_b8;
		(pWVar8._LastApplied_k__BackingField).normal.y = (float)uStack_b8._4_4_;
		(pWVar8._LastApplied_k__BackingField).point.y = (float)(undefined4)uStack_c0;
		(pWVar8._LastApplied_k__BackingField).point.z = (float)uStack_c0._4_4_;
		func_0x026009b8(&pWVar5.static_fields._LastApplied_k__BackingField,0);
		if (0 < iVar2) {
			iVar18 = 0;
			puVar15 = (undefined8 *)((ulong)&pWStack_130 | 8);
			do {
				if ((this.bodyHit).ownPart < 0) {
					pWVar16 = pWVar1.hitbox;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pWVar16,null);
					if ((bVar4) && ((this.bodyHitShot).canDamage != false)) {
						pWVar16 = pWVar1.hitbox;
						if (pWVar16 == null) goto LAB_02c12d44;
						pWVar17 = pWVar16.owner;
						if (pWVar17 != null) {
							puVar15[7] = 0;
							puVar15[6] = 0;
							puVar15[9] = 0;
							puVar15[8] = 0;
							puVar15[3] = 0;
							puVar15[2] = 0;
							puVar15[5] = 0;
							puVar15[4] = 0;
							puVar15[1] = 0;
							*puVar15 = 0;
							pWStack_130 = pWVar16;
							func_0x026009b8(&pWStack_130);
							uVar7 = *(undefined8 *)&(this.bodyHit).point;
							*(float *)(puVar15 + 1) = (this.bodyHit).point.z;
							*puVar15 = uVar7;
							uStack_110 = CONCAT44(-fVar21,-fVar19);
							fStack_fc = (this.bodyHitShot).origin.z;
							uVar11 = (this.bodyHitShot).origin.x;
							uVar13 = (this.bodyHitShot).origin.y;
							pWStack_f8 = shot.data;
							fStack_108 = -fVar24;
							uStack_104 = uVar11;
							uStack_100 = uVar13;
							func_0x026009b8(&pWStack_f8);
							uStack_f0._0_6_ = CONCAT24((this.bodyHitShot).sequence,(undefined4)uStack_f0);
							pWStack_e8 = (this.bodyHitShot).gun;
							func_0x026009b8(&pWStack_e8);
							pWVar10 = pWVar17.klass;
							uVar3._0_1_ = (pWVar10._2).rank;
							uVar3._1_1_ = (pWVar10._2).minimumAlignment;
							uVar12 = (ulong)uVar3;
							if (uVar12 != 0) {
								piVar14 = &((pWVar10._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Combat_IHittable_TypeInfo) {
										pVVar6 = pWVar10.vtable + *piVar14;
										goto LAB_02c12cf8;
									}
									uVar12 = uVar12 - 1;
									piVar14 = piVar14 + 4;
								} while (uVar12 != 0);
							}
							pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar17,Wardraft_Combat_IHittable_TypeInfo,0);
		LAB_02c12cf8:
							(*pVVar6.methodPtr)(pWVar17,&pWStack_130,pVVar6.method);
						}
					}
				}
				else {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Combat_CombatNetwork._Main_k__BackingField == null) {
						return;
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar9 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
					if (pWVar9 == null) {
		LAB_02c12d44:
						ThrowNullReferenceException();
					}
					if (pWVar9._LocalDead_k__BackingField != false) {
						return;
					}
					part = (this.bodyHit).ownPart;
					point = (this.bodyHit).point;
					normal = (this.bodyHit).normal;
					if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_SelfHit.Report(part,point,normal,shot);
				}
				iVar18 = iVar18 + 1;
			} while (iVar18 != iVar2);
		}
		return;
	}

	[CompilerGenerated]
	public static int get_FireRefusals()
	{
		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_Gun._FireRefusals_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_FireRefusals(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		Wardraft_Weapons_Gun._FireRefusals_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_WallDroppedBodyHits()
	{
		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_Gun._WallDroppedBodyHits_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_WallDroppedBodyHits(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		Wardraft_Weapons_Gun._WallDroppedBodyHits_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_NetGhosts()
	{
		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_Gun._NetGhosts_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_NetGhosts(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		Wardraft_Weapons_Gun._NetGhosts_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_NetHeals()
	{
		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_Gun._NetHeals_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_NetHeals(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		Wardraft_Weapons_Gun._NetHeals_k__BackingField = value;
		return;
	}

	private void NetCheck(string refused)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_array *values;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		Wardraft_Weapons_Gun_StaticFields *pWVar6;
		long lVar7;
		System_Func_Gun__string__o *pSVar8;
		System_Action_Gun__o *pSVar9;
		Wardraft_Weapons_GunData_o *pWVar10;
		int iVar11;
		float fVar12;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Weapons_Gun_TypeInfo.static_fields;
		if (pWVar6.NetSelfHeal == false) {
			return;
		}
		pSVar5 = refused;
		if (refused == null) {
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Weapons_Gun_TypeInfo.static_fields;
			}
			pSVar8 = pWVar6.NetProblem;
			if (pSVar8 == null) {
				return;
			}
			pSVar5 =  (*(code *)pSVar8.invoke_impl)(pSVar8.method_code,this,pSVar8.method);
			if (pSVar5 == null) {
				return;
			}
		}
		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			if (refused != null) goto LAB_026d27a4;
		LAB_026d2860:
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar11 = Wardraft_Weapons_Gun._NetGhosts_k__BackingField;
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar7 = 0x3c;
		}
		else {
			if (refused == null) goto LAB_026d2860;
		LAB_026d27a4:
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar11 = Wardraft_Weapons_Gun._FireRefusals_k__BackingField;
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar7 = 0x34;
		}
		*(int *)((long)&Wardraft_Weapons_Gun.LocalShotFired + lVar7) = iVar11 + 1;
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		if (fVar12 - this.netWarnAt < 2.0) {
		LAB_026d2bf8:
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo);
			}
			pSVar9 = Wardraft_Weapons_Gun.NetHeal;
			if (pSVar9 != null) {
				(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,this,pSVar9.method);
			}
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo);
			}
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar11 = Wardraft_Weapons_Gun._NetHeals_k__BackingField;
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Gun._NetHeals_k__BackingField = iVar11 + 1;
			return;
		}
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		this.netWarnAt = fVar12;
		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = Wardraft_Weapons_Gun.StuckNetFields;
		if (pSVar8 == null) {
			pSVar3 = 0x0;
		}
		else {
			pSVar3 =  (*(code *)pSVar8.invoke_impl)(pSVar8.method_code,this,pSVar8.method);
		}
		values = func_0x02600adc(string___TypeInfo,8);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "[GunNet] ";
				func_0x026009b8(values.m_Items);
				ppSVar1 = &"GHOST";
				if (refused != null) {
					ppSVar1 = &"FIRE REFUSED";
				}
				if (1 < (uint)values.Length) {
					values[1] = *ppSVar1;
					func_0x026009b8(values.m_Items + 1);
					if (2 < (uint)values.Length) {
						values[2] = " gun=";
						func_0x026009b8();
						pWVar10 = this.data;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
						pWVar10 = this;
						if ((bVar2) && (pWVar10 = this.data, this.data == null)) goto LAB_026d2b04;
						pSVar4 = UnityEngine_Object.get_name(pWVar10);
						if (3 < (uint)values.Length) {
							values[3] = pSVar4;
							func_0x026009b8(values.m_Items + 3,pSVar4);
							if (4 < (uint)values.Length) {
								values[4] = " ";
								func_0x026009b8(values.m_Items + 4);
								if (5 < (uint)values.Length) {
									values[5] = pSVar5;
									func_0x026009b8(values.m_Items + 5,pSVar5);
									if (6 < (uint)values.Length) {
										values[6] = " | ";
										func_0x026009b8(values.m_Items + 6);
										if (7 < (uint)values.Length) {
											values[7] = pSVar3;
											func_0x026009b8(values.m_Items + 7,pSVar3);
											pSVar5 = System_String.Concat(values);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.LogWarning(pSVar5);
											goto LAB_026d2bf8;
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
		LAB_026d2b04:
		ThrowNullReferenceException();
	}

	public static string NetReport()
	{
		System_String_o **ppSVar1;
		byte bVar2;
		undefined4 uVar3;
		bool bVar4;
		bool bVar5;
		System_Text_StringBuilder_o *this;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		System_Object_array *pSVar6;
		long lVar7;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		undefined8 uVar10;
		UnityEngine_Object_o *pUVar11;
		System_Func_Gun__string__o *pSVar12;
		System_String_o *pSVar13;
		UnityEngine_Object_o *x;
		System_String_o *pSStack_e8;
		int iStack_c4;
		int iStack_c0;
		undefined1 auStack_bc [4];
		int iStack_b8;
		int iStack_b4;
		int iStack_b0;
		int iStack_ac;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		undefined4 uStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		uStack_88 = 0;
		this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(this);
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Interaction_HandGrabber.All;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			uVar3 = uStack_88;
			SStack_80._list =  CONCAT44(SStack_a8._list._4_4_,(int)SStack_a8._list);
			iStack_c4 = 0;
			iStack_c0 = 0;
			SStack_80._current = SStack_a8._current;
			SStack_80._index = SStack_a8._index;
			SStack_80._version = SStack_a8._version;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), pIVar8 = SStack_80._current, bVar4) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pIVar8,null);
				if (!bVar4) {
					if (pIVar8 == null) {
						uStack_88 = uVar3;
						ThrowNullReferenceException();
					}
					pUVar11 = (((long)pIVar8 + 0x30)).monitor;
					if (pUVar11 != null) {
						bVar2 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
						if ((bVar2 <= (pUVar11.klass._2).naturalAligment) && ((pUVar11.klass._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_Component_TypeInfo)) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Equality(pUVar11,null);
							if (!bVar4) {
								pUVar11 =  UnityEngine_Component.GetComponentInParent<object>(pUVar11,  Method_UnityEngine_Component_GetComponentInParent<Gun>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Equality(pUVar11,null);
								if (!bVar4) {
									iStack_c0 = iStack_c0 + 1;
									if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar12 = Wardraft_Weapons_Gun.NetProblem;
									if (pSVar12 == null) {
										pSStack_e8 = 0x0;
										bVar4 = true;
									}
									else {
										pSStack_e8 =  (*(code *)pSVar12.invoke_impl) (pSVar12.method_code,pUVar11,pSVar12.method);
										bVar4 = pSStack_e8 == 0x0;
										if (bVar4) {
											pSStack_e8 = 0x0;
										}
										else {
											iStack_c4 = iStack_c4 + 1;
										}
									}
									pSVar6 = func_0x02600adc(object___TypeInfo,4);
									pSVar9 = " {0}:{1} auth={2} net={3};";
									ppSVar1 = &"L";
									if (*(int *)&(((long)pIVar8 + 0x18)).monitor != 4) {
										ppSVar1 = &"R";
									}
									if (pSVar6 == null) {
										uStack_88 = uVar3;
										ThrowNullReferenceException();
									}
									pSVar13 = *ppSVar1;
									if ((pSVar13 != null) && (lVar7 = func_0x02600b70(pSVar13,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) {
										uStack_88 = uVar3;
										uVar10 = func_0x02600cac();
										FUN_02600b5c(uVar10,0);
									}
									if ((int)pSVar6.Length == 0) {
										uStack_88 = uVar3;
										ThrowIndexOutOfRangeException();
									}
									pSVar6[0] = pSVar13;
									func_0x026009b8(pSVar6.m_Items,pSVar13);
									if (pUVar11 == null) {
										uStack_88 = uVar3;
										ThrowNullReferenceException();
									}
									x = pUVar11[1].monitor;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar5 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar5) {
										if (pUVar11[1].monitor == null) {
											uStack_88 = uVar3;
											ThrowNullReferenceException();
										}
										pSVar13 = UnityEngine_Object.get_name(pUVar11[1].monitor);
									}
									else {
										pSVar13 = UnityEngine_Object.get_name(pUVar11);
									}
									if ((pSVar13 != null) && (lVar7 = func_0x02600b70(pSVar13,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) {
										uStack_88 = uVar3;
										uVar10 = func_0x02600cac();
										FUN_02600b5c(uVar10,0);
									}
									if ((uint)pSVar6.Length < 2) {
										uStack_88 = uVar3;
										ThrowIndexOutOfRangeException();
									}
									pSVar6[1] = pSVar13;
									func_0x026009b8(pSVar6.m_Items + 1,pSVar13);
									SStack_a8._list._0_4_ = CONCAT31(SStack_a8._list._1_3_,*(undefined1 *)((long)&pUVar11[5].monitor + 4));
									pIVar8 = func_0x02600b74(bool_TypeInfo,&SStack_a8);
									if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) {
										uStack_88 = uVar3;
										uVar10 = func_0x02600cac();
										FUN_02600b5c(uVar10,0);
									}
									if ((uint)pSVar6.Length < 3) {
										uStack_88 = uVar3;
										ThrowIndexOutOfRangeException();
									}
									pSVar6[2] = pIVar8;
									func_0x026009b8(pSVar6.m_Items + 2,pIVar8);
									pSVar13 = "ok";
									if (!bVar4) {
										pSVar13 = pSStack_e8;
									}
									if ((pSVar13 != null) && (lVar7 = func_0x02600b70(pSVar13,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) {
										uStack_88 = uVar3;
										uVar10 = func_0x02600cac();
										FUN_02600b5c(uVar10,0);
									}
									if ((uint)pSVar6.Length < 4) {
										uStack_88 = uVar3;
										ThrowIndexOutOfRangeException();
									}
									pSVar6[3] = pSVar13;
									func_0x026009b8(pSVar6.m_Items + 3,pSVar13);
									pSVar9 = System_String.Format(pSVar9,pSVar6);
									if (this == null) {
										uStack_88 = uVar3;
										ThrowNullReferenceException();
									}
									System_Text_StringBuilder.Append(this,pSVar9);
								}
							}
						}
					}
				}
			}
			uStack_88 = uVar3;
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
			pSVar6 = func_0x02600adc(object___TypeInfo,7);
			SStack_a8._list._0_4_ = iStack_c0;
			pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_a8);
			if (pSVar6 != null) {
				if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_026d474c:
					uVar10 = func_0x02600cac();
					FUN_02600b5c(uVar10,0);
				}
				if ((int)pSVar6.Length != 0) {
					pSVar6[0] = pIVar8;
					func_0x026009b8(pSVar6.m_Items,pIVar8);
					iStack_ac = iStack_c4;
					pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_ac);
					if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026d474c;
					if (1 < (uint)pSVar6.Length) {
						pSVar6[1] = pIVar8;
						func_0x026009b8(pSVar6.m_Items + 1,pIVar8);
						if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iStack_b0 = Wardraft_Weapons_Gun._FireRefusals_k__BackingField;
						pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_b0);
						if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026d474c;
						if (2 < (uint)pSVar6.Length) {
							pSVar6[2] = pIVar8;
							func_0x026009b8(pSVar6.m_Items + 2,pIVar8);
							if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iStack_b4 = Wardraft_Weapons_Gun._NetGhosts_k__BackingField;
							pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_b4);
							if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026d474c;
							if (3 < (uint)pSVar6.Length) {
								pSVar6[3] = pIVar8;
								func_0x026009b8(pSVar6.m_Items + 3,pIVar8);
								if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iStack_b8 = Wardraft_Weapons_Gun._NetHeals_k__BackingField;
								pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_b8);
								if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026d474c;
								if (4 < (uint)pSVar6.Length) {
									pSVar6[4] = pIVar8;
									func_0x026009b8(pSVar6.m_Items + 4,pIVar8);
									auStack_bc[0] = Wardraft_Weapons_Gun.NetSelfHeal;
									pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_bc);
									if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026d474c;
									if (5 < (uint)pSVar6.Length) {
										pSVar6[5] = pIVar8;
										func_0x026009b8(pSVar6.m_Items + 5,pIVar8);
										if ((this != null) && (lVar7 = func_0x02600b70(this,(((pSVar6.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_026d474c;
										if (6 < (uint)pSVar6.Length) {
											pSVar6[6] = this;
											func_0x026009b8(pSVar6.m_Items + 6,this);
											pSVar9 = System_String.Format("held={0} bad={1} refusals={2} ghosts={3} heals={4} selfheal={5} |{6}",pSVar6);
											return pSVar9;
										}
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		ThrowNullReferenceException();
	}

	private void FireShot(HandGrabber hand)
	{
		Wardraft_Combat_MuzzleBodyHit_Result_o *result;
		ushort uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_o *__this_00;
		Il2CppObject *pIVar7;
		VirtualInvokeData *pVVar8;
		Wardraft_Combat_PlayerCombatState_o *x_00;
		Wardraft_Interaction_HandGrabber_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar9;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		Il2CppClass *pIVar10;
		System_Action_Gun__o *pSVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		System_Action_o *pSVar13;
		Wardraft_Weapons_GunData_o *pWVar14;
		ulong uVar15;
		int *piVar16;
		Wardraft_Weapons_GunSlide_o *pWVar17;
		Wardraft_Weapons_MagazineWell_o *x_01;
		Wardraft_Weapons_Magazine_o *pWVar18;
		Wardraft_Weapons_GunRecoil_o *pWVar19;
		Wardraft_Weapons_MuzzleEffects_o *x_02;
		Wardraft_Weapons_Revolver_o *x_03;
		Wardraft_Weapons_CasingEjector_o *x_04;
		System_Action_ShotInfo__o *pSVar20;
		byte bVar21;
		Wardraft_Interaction_Grabbable_o *x_05;
		UnityEngine_Transform_o *pUVar22;
		Wardraft_Combat_PlayerHitboxes_o *ownBody;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o bulletDirection;
		UnityEngine_RaycastHit_o UStack_1d0;
		ushort uStack_1a0;
		undefined2 uStack_19e;
		float fStack_19c;
		float fStack_198;
		float fStack_194;
		undefined8 uStack_190;
		undefined8 uStack_188;
		undefined8 uStack_180;
		float fStack_178;
		float fStack_174;
		float fStack_170;
		undefined8 uStack_16c;
		Wardraft_Weapons_GunData_o *pWStack_160;
		Wardraft_Weapons_Gun_o *pWStack_158;
		ushort uStack_150;
		undefined2 uStack_14e;
		float fStack_14c;
		float fStack_148;
		float fStack_144;
		undefined8 uStack_140;
		bool abStack_134 [4];
		UnityEngine_RaycastHit_o UStack_130;
		UnityEngine_Vector3_o UStack_100;
		UnityEngine_Vector3_o UStack_f0;
		UnityEngine_Vector3_o aUStack_e0 [2];
		uint uStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		undefined8 uStack_ac;

		UStack_f0.z = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		UStack_100.z = 0.0;
		UStack_100.x = 0.0;
		UStack_100.y = 0.0;
		abStack_134[0] = false;
		uStack_140 = 0;
		UStack_130.m_UV.y = 0.0;
		UStack_130.m_Collider = 0;
		UStack_130.m_UV.x = 0.0;
		UStack_130.m_Point.z = 0.0;
		UStack_130.m_Normal.x = 0.0;
		UStack_130.m_Point.x = 0.0;
		UStack_130.m_Point.y = 0.0;
		UStack_130.m_FaceID = 0;
		UStack_130.m_Distance = 0.0;
		UStack_130.m_Normal.y = 0.0;
		UStack_130.m_Normal.z = 0.0;
		pWStack_158 = 0x0;
		pWStack_160 = 0x0;
		fStack_148 = 0.0;
		fStack_144 = 0.0;
		uStack_150 = 0;
		uStack_14e = 0;
		fStack_14c = 0.0;
		uStack_16c = 0;
		fStack_170 = 0.0;
		uStack_188 = 0;
		uStack_190._0_4_ = 0.0;
		uStack_190._4_4_ = 0.0;
		fStack_178 = 0.0;
		fStack_174 = 0.0;
		uStack_180 = 0;
		fStack_198 = 0.0;
		fStack_194 = 0.0;
		uStack_1a0 = 0;
		uStack_19e = 0;
		fStack_19c = 0.0;
		if (this._HasRoundChambered_k__BackingField == false) {
			return;
		}
		if (this._IsAuthority_k__BackingField == false) {
			Wardraft_Weapons_Gun.NetCheck(this,"not authority while held here",method);
			return;
		}
		if (this.data == null) goto LAB_026d3bac;
		fVar23 = this.data.roundsPerMinute;
		if (fVar23 <= 1.0) {
			fVar23 = 1.0;
		}
		fVar24 = UnityEngine_Time.get_time();
		fVar26 = this.nextShotTime;
		if (60.0 / fVar23 <= fVar24 - fVar26) {
			fVar26 = UnityEngine_Time.get_time();
		}
		this.nextShotTime = 60.0 / fVar23 + fVar26;
		fVar23 = UnityEngine_Time.get_time();
		this.lastRealShotAt = fVar23;
		this._HasRoundChambered_k__BackingField = false;
		this.shotsThisPull = this.shotsThisPull + 1;
		pWVar19 = this.recoil;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar19,null);
		if (bVar2) {
			if (this.recoil == null) goto LAB_026d3bac;
			Wardraft_Weapons_GunRecoil.ApplyStabilizedAim(this.recoil);
		}
		Wardraft_Weapons_Gun.GetAimRay(this,&UStack_f0,&UStack_100,in_x3);
		fVar26 = UStack_f0.z;
		fVar24 = UStack_f0.y;
		fVar23 = UStack_f0.x;
		UVar29.y = UStack_f0.y;
		UVar29.x = UStack_f0.x;
		UVar29.z = UStack_f0.z;
		bVar2 = Wardraft_Weapons_Gun.MuzzleIsClear(this,hand,UVar29,&UStack_130,abStack_134,in_x4);
		if ((abStack_134[0] & (bVar2 ^ 0xffU) & 1) != 0) {
			x = UnityEngine_RaycastHit.get_collider(&UStack_130);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				__this_00 = UnityEngine_RaycastHit.get_collider(&UStack_130);
				if (__this_00 == null) goto LAB_026d3bac;
				pIVar7 = UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<IShotReactive>__);
				fVar28 = UStack_100.z;
				fVar27 = UStack_100.y;
				fVar25 = UStack_100.x;
				if (pIVar7 != null) {
					pIVar10 = pIVar7.klass;
					uVar1._0_1_ = (pIVar10._2).rank;
					uVar1._1_1_ = (pIVar10._2).minimumAlignment;
					uVar15 = (ulong)uVar1;
					if (uVar15 != 0) {
						piVar16 = &((pIVar10._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == Wardraft_Effects_IShotReactive_TypeInfo) {
								pVVar8 = pIVar10.vtable + *piVar16;
								goto LAB_026d31a0;
							}
							uVar15 = uVar15 - 1;
							piVar16 = piVar16 + 4;
						} while (uVar15 != 0);
					}
					pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pIVar7,Wardraft_Effects_IShotReactive_TypeInfo,0);
		LAB_026d31a0:
					uVar15 = (*pVVar8.methodPtr)(fVar25,fVar27,fVar28,pIVar7,&UStack_130,1,pVVar8.method);
					if ((uVar15 & 1) != 0) {
						UVar30.y = fVar24;
						UVar30.x = fVar23;
						UVar30.z = fVar26;
						bVar2 = Wardraft_Weapons_Gun.MuzzleIsClear(this,hand,UVar30,&UStack_130,abStack_134,in_x4);
					}
				}
			}
		}
		uVar1 = this.shotSequence;
		this.shotSequence = uVar1 + 1;
		iVar5 = UnityEngine_Random.Range(0,0x10000);
		x_05 = this.grabbable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x_05,null);
		if (bVar3) {
			if (this.grabbable == null) goto LAB_026d3bac;
			pUVar22 = this.grabbable.snapPoint;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if (!bVar3) goto LAB_026d3274;
			if (this.grabbable == null) goto LAB_026d3bac;
			pUVar22 = this.grabbable.snapPoint;
		}
		else {
		LAB_026d3274:
			if (hand == null) goto LAB_026d3bac;
			pUVar22 = UnityEngine_Component.get_transform(hand);
		}
		if (pUVar22 == null) goto LAB_026d3bac;
		UVar29 = UnityEngine_Transform.get_position(pUVar22);
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x_00 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
		ownBody = 0x0;
		if (bVar3) {
			if (x_00 == null) goto LAB_026d3bac;
			if (x_00._IsDead_k__BackingField == false) {
				if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_SelfHit.Enabled != false) {
					ownBody = x_00.hitboxes;
					goto LAB_026d332c;
				}
			}
			ownBody = 0x0;
		}
		LAB_026d332c:
		if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar6 = Wardraft_Combat_MuzzleBodyHit.HoldingHandMask(this);
		UVar30 = Wardraft_Weapons_Gun.get_BoreTip(this,method_00);
		if (this.muzzle == null) goto LAB_026d3bac;
		UVar31 = UnityEngine_Transform.get_forward(this.muzzle);
		result = &this.bodyHit;
		bVar3 = Wardraft_Combat_MuzzleBodyHit.Find(UVar29,UVar30,UVar31,ownBody,iVar6,result);
		if (bVar3) {
		LAB_026d33b4:
			bVar3 = true;
		}
		else {
			if (this.muzzle == null) goto LAB_026d3bac;
			UVar31 = UnityEngine_Transform.get_position(this.muzzle);
			fVar25 = UVar30.x - UVar31.x;
			fVar27 = UVar30.y - UVar31.y;
			fVar28 = UVar30.z - UVar31.z;
			if (1e-06 < fVar28 * fVar28 + fVar25 * fVar25 + fVar27 * fVar27) {
				if (this.muzzle == null) goto LAB_026d3bac;
				UVar31 = UnityEngine_Transform.get_position(this.muzzle);
				if (this.muzzle == null) goto LAB_026d3bac;
				UVar32 = UnityEngine_Transform.get_forward(this.muzzle);
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Combat_MuzzleBodyHit.Find(UVar29,UVar31,UVar32,ownBody,iVar6,result);
				if (bVar3) goto LAB_026d33b4;
			}
			if (this.muzzle == null) goto LAB_026d3bac;
			UVar31 = UnityEngine_Transform.get_forward(this.muzzle);
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Combat_MuzzleBodyHit.OwnLineSafety(UVar29,UVar30,UVar31,ownBody,iVar6,result);
		}
		if (bVar2 == false && ((bVar3 ^ 0xffU) & 1) == 0) {
			UVar29 = (this.bodyHit).point;
			if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_Weapons_MuzzleCheck.ReachableFromShooter(UVar29,null);
			if (bVar4) goto LAB_026d3520;
			*(undefined8 *)&(this.bodyHit).normal.z = 0;
			(this.bodyHit).ownPart = 0;
			(this.bodyHit).point.x = 0.0;
			result.hitbox = 0x0;
			(this.bodyHit).normal.x = 0.0;
			(this.bodyHit).normal.y = 0.0;
			(this.bodyHit).point.y = 0.0;
			(this.bodyHit).point.z = 0.0;
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_Weapons_Gun._WallDroppedBodyHits_k__BackingField;
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Gun._WallDroppedBodyHits_k__BackingField = iVar6 + 1;
		LAB_026d366c:
			fVar26 = UStack_100.z;
			fVar24 = UStack_100.y;
			fVar23 = UStack_100.x;
			if (abStack_134[0] != false) {
				aUStack_e0[0].z = UStack_130.m_Point.z;
				aUStack_e0[1].x = UStack_130.m_Normal.x;
				aUStack_e0[0].x = UStack_130.m_Point.x;
				aUStack_e0[0].y = UStack_130.m_Point.y;
				uStack_c8 = UStack_130.m_FaceID;
				aUStack_e0[1].y = UStack_130.m_Normal.y;
				aUStack_e0[1].z = UStack_130.m_Normal.z;
				fStack_bc = UStack_130.m_UV.y;
				fStack_b8 = UStack_130.m_Collider;
				fStack_c4 = UStack_130.m_Distance;
				fStack_c0 = UStack_130.m_UV.x;
				if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UStack_1d0.m_Collider = (int)fStack_b8;
				UStack_1d0.m_UV.y = fStack_bc;
				UStack_1d0.m_Point.z = aUStack_e0[0].z;
				UStack_1d0.m_Normal.x = aUStack_e0[1].x;
				UStack_1d0.m_Point.x = aUStack_e0[0].x;
				UStack_1d0.m_Point.y = aUStack_e0[0].y;
				UStack_1d0.m_FaceID = uStack_c8;
				UStack_1d0.m_Normal.y = aUStack_e0[1].y;
				UStack_1d0.m_Normal.z = aUStack_e0[1].z;
				UStack_1d0.m_Distance = fStack_c4;
				UStack_1d0.m_UV.x = fStack_c0;
				bulletDirection.y = fVar24;
				bulletDirection.x = fVar23;
				bulletDirection.z = fVar26;
				Wardraft_Effects_ImpactManager.Spawn(&UStack_1d0,bulletDirection);
			}
			bVar21 = 1;
		}
		else {
		LAB_026d3520:
			if (bVar3 == false) {
				if (bVar2 == false) goto LAB_026d366c;
				UVar31.y = UStack_100.y;
				UVar31.x = UStack_100.x;
				UVar31.z = UStack_100.z;
				UVar32.y = fVar24;
				UVar32.x = fVar23;
				UVar32.z = fVar26;
				Wardraft_Weapons_Gun.SpawnShot(this,UVar32,UVar31,true,uVar1,(ushort)iVar5,in_x4);
				bVar21 = 0;
			}
			else {
				bVar21 = 1;
				this.bodyHitPending = true;
				uStack_140 = 0;
				fStack_148 = 0.0;
				fStack_144 = 0.0;
				uStack_150 = 0;
				uStack_14e = 0;
				fStack_14c = 0.0;
				pWStack_158 = 0x0;
				pWStack_160 = this.data;
				func_0x026009b8(&pWStack_160);
				pWStack_158 = this;
				func_0x026009b8((ulong)&pWStack_160 | 8,this);
				fStack_14c = UStack_f0.x;
				fStack_148 = UStack_f0.y;
				fStack_144 = UStack_f0.z;
				uStack_140 = CONCAT71(uStack_140._1_7_,1);
				*(undefined8 *)&(this.bodyHitShot).canDamage = uStack_140;
				(this.bodyHitShot).gun = pWStack_158;
				(this.bodyHitShot).data = pWStack_160;
				(this.bodyHitShot).origin.y = UStack_f0.y;
				(this.bodyHitShot).origin.z = UStack_f0.z;
				(this.bodyHitShot).sequence = uVar1;
				*(undefined2 *)&(this.bodyHitShot).field_0x12 = uStack_14e;
				(this.bodyHitShot).origin.x = UStack_f0.x;
				uStack_150 = uVar1;
				func_0x026009b8(&this.bodyHitShot,0);
				abStack_134[0] = false;
			}
		}
		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 = Wardraft_Weapons_Gun.LocalShotFired;
		if (pSVar11 != null) {
			(*(code *)pSVar11.invoke_impl)(pSVar11.method_code,this,pSVar11.method);
		}
		pSVar20 = this.Fired;
		if (pSVar20 != null) {
			uStack_19e = 0;
			fStack_19c = UStack_f0.x;
			fStack_198 = UStack_f0.y;
			uStack_190._4_4_ = UStack_100.y;
			uStack_190._0_4_ = UStack_100.x;
			fStack_194 = UStack_f0.z;
			uStack_16c = 0;
			fStack_170 = 0.0;
			fStack_178 = 0.0;
			fStack_174 = 0.0;
			uStack_180 = 0;
			uStack_188 = (ulong)CONCAT15(abStack_134[0] & bVar21,CONCAT14(bVar21,UStack_100.z));
			uStack_1a0 = uVar1;
			if (abStack_134[0] == false) {
				pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar23 = (pUVar12.zeroVector).x;
				fVar24 = (pUVar12.zeroVector).y;
				fStack_178 = (pUVar12.zeroVector).z;
			}
			else {
				UVar29 = UnityEngine_RaycastHit.get_point(&UStack_130);
				fStack_178 = UVar29.z;
				fVar24 = UVar29.y;
				fVar23 = UVar29.x;
			}
			uStack_180 = CONCAT44(fVar24,fVar23);
			if (abStack_134[0] == false) {
				pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
				fStack_174 = (pUVar12.zeroVector).x;
				fStack_170 = (pUVar12.zeroVector).y;
				fVar23 = (pUVar12.zeroVector).z;
			}
			else {
				UVar29 = UnityEngine_RaycastHit.get_normal(&UStack_130);
				fVar23 = UVar29.z;
				fStack_170 = UVar29.y;
				fStack_174 = UVar29.x;
			}
			uStack_16c._0_6_ = CONCAT24((ushort)iVar5,fVar23);
			aUStack_e0[1].x = fStack_194;
			aUStack_e0[0].z = fStack_198;
			aUStack_e0[0].x._2_2_ = uStack_19e;
			aUStack_e0[0].x._0_2_ = uStack_1a0;
			aUStack_e0[0].y = fStack_19c;
			uStack_c8 = (uint)uStack_188;
			fStack_c4 = (float)(uStack_188 >> 0x20);
			aUStack_e0[1].y = (float)uStack_190;
			aUStack_e0[1].z = uStack_190._4_4_;
			fStack_b8 = fStack_178;
			fStack_c0 = (float)uStack_180;
			fStack_bc = (float)((ulong)uStack_180 >> 0x20);
			uStack_ac = uStack_16c;
			fStack_b4 = fStack_174;
			fStack_b0 = fStack_170;
			(*(code *)pSVar20.invoke_impl)(pSVar20.method_code,aUStack_e0,pSVar20.method);
		}
		if (this.gunAudio == null) goto LAB_026d3bac;
		Wardraft_Weapons_GunAudio.PlayShot(this.gunAudio,this.data);
		x_02 = this.muzzleEffects;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_02,null);
		pMVar9 = extraout_x1;
		if (bVar2) {
			if (this.muzzleEffects == null) goto LAB_026d3bac;
			Wardraft_Weapons_MuzzleEffects.Play(this.muzzleEffects,this.data);
			pMVar9 = extraout_x1_00;
		}
		bVar2 = Wardraft_Weapons_Gun.get_IsPump(this,pMVar9);
		if ((bVar2) || (bVar2 = Wardraft_Weapons_Gun.get_IsBoltAction(this,method_01), bVar2)) {
			this._HasSpentInChamber_k__BackingField = true;
		}
		else {
			x_03 = this.revolver;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_03,null);
			if (bVar2) {
				if (this.revolver == null) goto LAB_026d3bac;
				Wardraft_Weapons_Revolver.MarkFired(this.revolver);
			}
			else {
				x_04 = this.casingEjector;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar9 = 0x0;
				bVar2 = UnityEngine_Object.op_Inequality(x_04,null);
				if (bVar2) {
					if ((hand == null) || (this.casingEjector == null)) goto LAB_026d3bac;
					Wardraft_Weapons_CasingEjector.EjectSpent(this.casingEjector,this.data,hand._Velocity_k__BackingField,pMVar9);
				}
			}
		}
		pSVar13 = this.ShotPlayed;
		if (pSVar13 != null) {
			(*(code *)pSVar13.invoke_impl)(pSVar13.method_code,pSVar13.method);
		}
		pWVar14 = this.data;
		if ((pWVar14 == null) || (hand == null)) goto LAB_026d3bac;
		Wardraft_Interaction_HandGrabber.Haptic(hand,pWVar14.shotHapticStrength,pWVar14.shotHapticDuration);
		__this_01 = Wardraft_Weapons_Gun.get_SupportHand(this,method_02);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar2) {
			pWVar14 = this.data;
			if ((pWVar14 == null) || (__this_01 == null)) goto LAB_026d3bac;
			Wardraft_Interaction_HandGrabber.Haptic(__this_01,pWVar14.supportHandHapticStrength,pWVar14.shotHapticDuration);
		}
		pWVar19 = this.recoil;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar19,null);
		pMVar9 = extraout_x1_01;
		if (bVar2) {
			if (this.recoil == null) goto LAB_026d3bac;
			Wardraft_Weapons_GunRecoil.Kick(this.recoil,this.data);
			pMVar9 = extraout_x1_02;
		}
		bVar2 = Wardraft_Weapons_Gun.get_IsPump(this,pMVar9);
		if (bVar2) {
			return;
		}
		bVar2 = Wardraft_Weapons_Gun.get_IsBoltAction(this,method_03);
		if (bVar2) {
			return;
		}
		pWVar17 = this.slide;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar17,null);
		pMVar9 = extraout_x1_03;
		if (bVar2) {
			if ((this.data == null) || (this.slide == null)) goto LAB_026d3bac;
			Wardraft_Weapons_GunSlide.Cycle(this.slide,this.data.actionCycleTime);
			pMVar9 = extraout_x1_04;
		}
		Wardraft_Weapons_Gun.ChamberFromMagazine(this,pMVar9);
		x_01 = this.magazineWell;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_01,null);
		if (bVar2) {
			if (this.magazineWell == null) goto LAB_026d3bac;
			pWVar18 = this.magazineWell._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar18,null);
			if (!bVar2) goto LAB_026d3a88;
			if ((this.magazineWell == null) || (pWVar18 = this.magazineWell._Current_k__BackingField, pWVar18 == null)) goto LAB_026d3bac;
			bVar2 = Wardraft_Weapons_Magazine.get_IsEmpty(pWVar18);
		}
		else {
		LAB_026d3a88:
			bVar2 = false;
		}
		if (this._HasRoundChambered_k__BackingField == false) {
			if (this.data == null) goto LAB_026d3bac;
			bVar21 = this.data.lockSlideOnEmpty;
		}
		else {
			bVar21 = 0;
		}
		if ((bVar21 & bVar2) != 0) {
			pWVar17 = this.slide;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar17,null);
			if (bVar2) {
				if (this.slide == null) goto LAB_026d3bac;
				Wardraft_Weapons_GunSlide.LockBack(this.slide);
			}
		}
		if (this._HasRoundChambered_k__BackingField == false) {
			pWVar14 = this.data;
			if (pWVar14 == null) {
		LAB_026d3bac:
				ThrowNullReferenceException();
			}
			if (pWVar14.tailMinShots <= this.shotsThisPull) {
				if (this.gunAudio == null) goto LAB_026d3bac;
				Wardraft_Weapons_GunAudio.PlayTail(this.gunAudio,pWVar14);
				pSVar13 = this.TailPlayed;
				if (pSVar13 != null) {
					(*(code *)pSVar13.invoke_impl)(pSVar13.method_code,pSVar13.method);
				}
				this.shotsThisPull = 0;
			}
		}
		return;
	}

	public void PlayRemoteShot(ShotInfo shot)
	{
		UnityEngine_Vector3_o bulletDirection;
		bool bVar1;
		Wardraft_Weapons_Gun_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar2;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		System_Action_o *pSVar3;
		Wardraft_Weapons_MuzzleEffects_o *x;
		Wardraft_Weapons_Revolver_o *x_00;
		Wardraft_Weapons_CasingEjector_o *pWVar4;
		Wardraft_Weapons_GunSlide_o *x_01;
		Wardraft_Weapons_GunRecoil_o *x_02;
		Wardraft_Weapons_GunData_o *data;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined8 uVar7;
		Wardraft_Weapons_ShotInfo_o WStack_160;
		UnityEngine_RaycastHit_o UStack_120;
		UnityEngine_Vector3_o aUStack_f0 [2];
		uint uStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		int iStack_c8;
		Wardraft_Weapons_ShotInfo_o WStack_c0;
		UnityEngine_RaycastHit_o UStack_80;

		__this_00 = this;
		UStack_80.m_UV.y = 0.0;
		UStack_80.m_Collider = 0;
		UStack_80.m_UV.x = 0.0;
		UStack_80.m_Point.z = 0.0;
		UStack_80.m_Normal.x = 0.0;
		UStack_80.m_Point.x = 0.0;
		UStack_80.m_Point.y = 0.0;
		UStack_80.m_FaceID = 0;
		UStack_80.m_Distance = 0.0;
		UStack_80.m_Normal.y = 0.0;
		UStack_80.m_Normal.z = 0.0;
		if ((shot.blocked & 1U) == 0) {
			WStack_c0._52_8_ = *(undefined8 *)&(shot.blockNormal).z;
			uVar5 = (shot.blockNormal).y;
			WStack_c0._24_8_ = *(undefined8 *)&(shot.direction).z;
			WStack_c0.direction.x = (shot.direction).x;
			WStack_c0.direction.y = (shot.direction).y;
			uVar7 = *(undefined8 *)&(shot.blockPoint).z;
			WStack_c0.blockPoint.x = (shot.blockPoint).x;
			WStack_c0.blockPoint.y = (shot.blockPoint).y;
			WStack_c0.origin.y = (shot.origin).y;
			WStack_c0.origin.z = (shot.origin).z;
			WStack_c0.sequence = shot.sequence;
			WStack_c0._2_2_ = *(undefined2 *)&shot.field_0x2;
			WStack_c0.origin.x = (shot.origin).x;
			WStack_c0.blockPoint.z = (float)uVar7;
			WStack_c0.blockNormal.x = (float)((ulong)uVar7 >> 0x20);
			WStack_c0.blockNormal.y = (float)uVar5;
			bVar1 = Wardraft_Weapons_Gun.RemoteShotPathBlocked(this,&WStack_c0,&UStack_80,in_x3);
			if (bVar1) {
				aUStack_f0[0].z = UStack_80.m_Point.z;
				aUStack_f0[1].x = UStack_80.m_Normal.x;
				aUStack_f0[0].x = UStack_80.m_Point.x;
				aUStack_f0[0].y = UStack_80.m_Point.y;
				uStack_d8 = UStack_80.m_FaceID;
				aUStack_f0[1].y = UStack_80.m_Normal.y;
				aUStack_f0[1].z = UStack_80.m_Normal.z;
				fStack_cc = UStack_80.m_UV.y;
				iStack_c8 = UStack_80.m_Collider;
				fStack_d4 = UStack_80.m_Distance;
				fStack_d0 = UStack_80.m_UV.x;
				bulletDirection = shot.direction;
				if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UStack_120.m_Point.z = aUStack_f0[0].z;
				UStack_120.m_Normal.x = aUStack_f0[1].x;
				UStack_120.m_Point.x = aUStack_f0[0].x;
				UStack_120.m_Point.y = aUStack_f0[0].y;
				UStack_120.m_FaceID = uStack_d8;
				UStack_120.m_Normal.y = aUStack_f0[1].y;
				UStack_120.m_Normal.z = aUStack_f0[1].z;
				UStack_120.m_UV.y = fStack_cc;
				UStack_120.m_Collider = iStack_c8;
				UStack_120.m_Distance = fStack_d4;
				UStack_120.m_UV.x = fStack_d0;
				Wardraft_Effects_ImpactManager.Spawn(&UStack_120,bulletDirection);
			}
			else {
				Wardraft_Weapons_Gun.SpawnShot(this,shot.origin,shot.direction,false,shot.sequence,shot.seed,in_x4);
			}
		}
		else if ((shot.hasBlockHit & 1U) != 0) {
			WStack_160._52_8_ = *(undefined8 *)&(shot.blockNormal).z;
			uVar6 = (shot.blockNormal).y;
			WStack_160._24_8_ = *(undefined8 *)&(shot.direction).z;
			WStack_160.direction.x = (shot.direction).x;
			WStack_160.direction.y = (shot.direction).y;
			uVar7 = *(undefined8 *)&(shot.blockPoint).z;
			WStack_160.blockPoint.x = (shot.blockPoint).x;
			WStack_160.blockPoint.y = (shot.blockPoint).y;
			WStack_160.origin.y = (shot.origin).y;
			WStack_160.origin.z = (shot.origin).z;
			WStack_160.sequence = shot.sequence;
			WStack_160._2_2_ = *(undefined2 *)&shot.field_0x2;
			WStack_160.origin.x = (shot.origin).x;
			WStack_160.blockPoint.z = (float)uVar7;
			WStack_160.blockNormal.x = (float)((ulong)uVar7 >> 0x20);
			WStack_160.blockNormal.y = (float)uVar6;
			Wardraft_Weapons_Gun.SpawnRemoteBlockImpact(__this_00,&WStack_160,method);
		}
		if (this.gunAudio != null) {
			Wardraft_Weapons_GunAudio.PlayShot(this.gunAudio,this.data);
			x = this.muzzleEffects;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			pMVar2 = extraout_x1;
			if (bVar1) {
				if (this.muzzleEffects == null) goto LAB_026d5340;
				Wardraft_Weapons_MuzzleEffects.Play(this.muzzleEffects,this.data);
				pMVar2 = extraout_x1_00;
			}
			bVar1 = Wardraft_Weapons_Gun.get_IsPump(this,pMVar2);
			if ((!bVar1) && (bVar1 = Wardraft_Weapons_Gun.get_IsBoltAction(this,method_00), !bVar1)) {
				x_00 = this.revolver;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x_00,null);
				if (bVar1) {
					pWVar4 = this.casingEjector;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar2 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
					if (bVar1) {
						pWVar4 = this.casingEjector;
						data = this.data;
						if (pWVar4 == null) goto LAB_026d5340;
						Wardraft_Weapons_CasingEjector.EjectSpent(pWVar4,data,UnityEngine_Vector3.zeroVector,pMVar2);
					}
				}
			}
			x_01 = this.slide;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
			if ((bVar1) && (bVar1 = Wardraft_Weapons_Gun.get_IsPump(this,method_01), !bVar1)) {
				bVar1 = Wardraft_Weapons_Gun.get_IsBoltAction(this,method_02);
				if (!bVar1) {
					if ((this.data == null) || (this.slide == null)) goto LAB_026d5340;
					Wardraft_Weapons_GunSlide.Cycle(this.slide,this.data.actionCycleTime);
				}
			}
			x_02 = this.recoil;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_02,null);
			if (bVar1) {
				if (this.recoil == null) goto LAB_026d5340;
				Wardraft_Weapons_GunRecoil.Kick(this.recoil,this.data);
			}
			pSVar3 = this.ShotPlayed;
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
			}
			this.remoteBurstShots = this.remoteBurstShots + 1;
			return;
		}
		LAB_026d5340:
		ThrowNullReferenceException();
	}

	public void PlayRemoteSpentEject()
	{
		uint uVar1;
		undefined4 uVar2;
		bool bVar3;
		Wardraft_Weapons_Casing_o *__this_00;
		System_Collections_Generic_List_Rigidbody__o *pSVar4;
		UnityEngine_Component_o *__this_01;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_GameObject_o *__this_02;
		Wardraft_Weapons_CasingClink_o *__this_03;
		int iVar6;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *pWVar7;
		MethodInfo *pMVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		UnityEngine_Rigidbody_array *pUVar10;
		Wardraft_Weapons_PhysicalCasingEjector_o *pWVar11;
		Wardraft_Weapons_CasingEjector_o *pWVar12;
		Wardraft_Weapons_AmmoType_o *pWVar13;
		UnityEngine_Transform_o *pUVar14;
		Wardraft_Weapons_Casing_o *pWVar15;
		UnityEngine_Object_o *x;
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
		UnityEngine_Quaternion_o UVar27;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector2_o UVar32;
		UnityEngine_Vector3_o startAngularVelocity;
		float fStack_38;

		pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar17 = (pUVar9.zeroVector).x;
		fVar19 = (pUVar9.zeroVector).y;
		uVar2 = (pUVar9.zeroVector).x;
		fVar20 = (pUVar9.zeroVector).z;
		pWVar11 = this.physicalCasings;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar11,null);
		if (!bVar3) {
			pWVar12 = this.casingEjector;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
			if (!bVar3) {
				return;
			}
			pWVar12 = this.casingEjector;
			if (pWVar12 != null) {
				pWVar7 = this.data;
				if (pWVar7 != null) {
					pWVar13 = pWVar7.ammo;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pWVar13,null);
					pWVar15 = 0x0;
					if (bVar3) {
						if (pWVar7.ammo == null) goto LAB_026c9d30;
						pWVar15 = pWVar7.ammo.spentCasingPrefab;
					}
					if (pWVar12 != null) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pWVar15,null);
						if (!bVar3) {
							pUVar14 = pWVar12.ejectionPort;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar14,null);
							if (!bVar3) {
								if (pWVar7 != null) {
									pWVar13 = pWVar7.ammo;
									UVar32 = UnityEngine_Random.get_insideUnitCircle();
									if (pWVar12.ejectionPort != null) {
										fVar18 = pWVar7.casingEjectSpread;
										UVar27 = UnityEngine_Transform.get_rotation(pWVar12.ejectionPort);
										fVar16 = UVar27.w;
										fVar24 = UVar27.z;
										fVar21 = UVar27.y;
										fVar17 = UVar27.x;
										UVar28.x = UVar32.x * fVar18 * 0.017453292;
										UVar28.y = UVar32.y * fVar18 * 0.017453292;
										UVar28.z = 0.0;
										UVar27 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar28);
										fVar22 = UVar27.w;
										fVar25 = UVar27.z;
										fVar26 = UVar27.y;
										fVar18 = UVar27.x;
										UVar27.y = (fVar24 * fVar18 + fVar16 * fVar26 + fVar21 * fVar22) - fVar17 * fVar25;
										UVar27.x = (fVar21 * fVar25 + fVar16 * fVar18 + fVar17 * fVar22) - fVar24 * fVar26;
										UVar27.w = ((fVar16 * fVar22 - fVar17 * fVar18) - fVar21 * fVar26) - fVar24 * fVar25;
										UVar27.z = (fVar17 * fVar26 + fVar16 * fVar25 + fVar24 * fVar22) - fVar21 * fVar18;
										UVar28 = UnityEngine_Quaternion.op_Multiply(UVar27,UnityEngine_Vector3. forwardVector);
										fVar18 = pWVar7.casingEjectSpeed;
										fVar17 = UnityEngine_Random.Range(1.0 - pWVar7.casingEjectSpeedRandom, pWVar7.casingEjectSpeedRandom + 1.0);
										x = pWVar12.gunBody;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar3 = UnityEngine_Object.op_Inequality(x,null);
										fStack_38 = (float)uVar2;
										if (bVar3) {
											if (pWVar12.gunBody == null) goto LAB_026ca1f4;
											bVar3 = UnityEngine_Rigidbody.get_isKinematic(pWVar12.gunBody);
											if (!bVar3) {
												if (pWVar12.gunBody == null) goto LAB_026ca1f4;
												UVar29 = UnityEngine_Rigidbody.get_velocity(pWVar12.gunBody);
												fVar20 = UVar29.z;
												fVar19 = UVar29.y;
												fStack_38 = UVar29.x;
											}
										}
										pUVar14 = UnityEngine_Component.get_transform(pWVar12);
										if (pUVar14 != null) {
											UVar29 = UnityEngine_Transform.get_forward(pUVar14);
											pUVar14 = UnityEngine_Component.get_transform(pWVar12);
											if (pUVar14 != null) {
												UVar30 = UnityEngine_Transform.get_up(pUVar14);
												UVar27 = UnityEngine_Quaternion.LookRotation(UVar29,UVar30);
												pUVar14 = UnityEngine_Component.get_transform(pWVar12);
												if (pUVar14 != null) {
													UVar29 = UnityEngine_Transform.get_up(pUVar14);
													fVar21 = UnityEngine_Random.Range(0.6,1.0);
													UVar30 = UnityEngine_Random.get_insideUnitSphere();
													if (pWVar12.ejectionPort != null) {
														fVar26 = pWVar7.casingEjectSpin;
														UVar31 = UnityEngine_Transform.get_position(pWVar12.ejectionPort);
														if (pWVar13 != null) {
															iVar6 = pWVar13.maxOnGround;
															if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															__this_00 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar15,UVar31,UVar27,iVar6, 

																										Method_Wardraft_Effects_PrefabPool_Spawn<Casing>__);
															fVar25 = pWVar13.airTime;
															fVar24 = pWVar13.vanishTime;
															pWVar15 = __this_00;
															if ((Wardraft_Weapons_CasingEjector_TypeInfo._2).cctor_finished == 0) {
																pWVar15 =  func_0x02600b6c(Wardraft_Weapons_CasingEjector_TypeInfo);
															}
															fVar16 = Wardraft_Weapons_CasingEjector.FloorBelow(UVar31,pWVar15);
															if (__this_00 != null) {
																fVar18 = fVar18 * fVar17;
																UVar31.y = UVar28.y * fVar18 * 1.0 + fVar19;
																startAngularVelocity.x = fVar26 * (UVar29.x * fVar21 + UVar30.x * 0.4) * 1.0;
																startAngularVelocity.y = fVar26 * (UVar29.y * fVar21 + UVar30.y * 0.4) * 1.0;
																startAngularVelocity.z = fVar26 * (UVar29.z * fVar21 + UVar30.z * 0.4) * 1.0;
																UVar31.z = UVar28.z * fVar18 * 1.0 + fVar20;
																UVar31.x = UVar28.x * fVar18 * 1.0 + fStack_38;
																Wardraft_Weapons_Casing.Launch(__this_00,UVar31,startAngularVelocity,fVar25,fVar24,fVar16, method_00);
																return;
															}
														}
													}
												}
											}
										}
									}
								}
		LAB_026ca1f4:
								ThrowNullReferenceException();
							}
						}
						return;
					}
				}
		LAB_026c9d30:
				ThrowNullReferenceException();
			}
		LAB_026d5970:
			ThrowNullReferenceException();
		}
		pWVar11 = this.physicalCasings;
		if (pWVar11 == null) goto LAB_026d5970;
		pWVar7 = this.data;
		pUVar14 = pWVar11.ejectionPort;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar14,null);
		if (bVar3) {
			return;
		}
		pWVar15 = pWVar11.visualSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(pWVar15,null);
		if (bVar3) {
			Wardraft_Weapons_PhysicalCasingEjector.Prewarm(pWVar11,pWVar7,pMVar8);
		}
		pWVar15 = pWVar11.visualSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar15,null);
		if (bVar3) {
			return;
		}
		pSVar4 = pWVar11.pool;
		if (pSVar4 == null) goto LAB_028c77e0;
		uVar1 = pSVar4._size - 1;
		if (pSVar4._size < 1) {
			pSVar4 = pWVar11.active;
			if (pSVar4 == null) goto LAB_028c77e0;
			if (pWVar11.poolSize <= pSVar4._size) {
				__this_01 =  System_Collections_Generic_List<object>.get_Item(pSVar4,0,  Method_System_Collections_Generic_List<Rigidbody>_get_Item__);
				pSVar4 = pWVar11.active;
				if (pSVar4 == null) goto LAB_028c77e0;
				iVar6 = 0;
				goto LAB_028c73f8;
			}
			__this_01 =  Wardraft_Weapons_PhysicalCasingEjector.Create(pWVar11,(ulong)uVar1);
		}
		else {
			__this_01 =  System_Collections_Generic_List<object>.get_Item(pSVar4,uVar1,  Method_System_Collections_Generic_List<Rigidbody>_get_Item__);
			pSVar4 = pWVar11.pool;
			if (pSVar4 == null) goto LAB_028c77e0;
			iVar6 = pSVar4._size + -1;
		LAB_028c73f8:
			System_Collections_Generic_List<object>.RemoveAt(pSVar4,iVar6, Method_System_Collections_Generic_List<Rigidbody>_RemoveAt__);
		}
		UVar32 = UnityEngine_Random.get_insideUnitCircle();
		if (pWVar11.ejectionPort != null) {
			fVar21 = pWVar11.ejectSpread;
			UVar27 = UnityEngine_Transform.get_rotation(pWVar11.ejectionPort);
			fVar22 = UVar27.w;
			fVar25 = UVar27.z;
			fVar26 = UVar27.y;
			fVar18 = UVar27.x;
			UVar29.x = UVar32.x * fVar21 * 0.017453292;
			UVar29.y = UVar32.y * fVar21 * 0.017453292;
			UVar29.z = 0.0;
			UVar27 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar29);
			fVar23 = UVar27.w;
			fVar16 = UVar27.z;
			fVar24 = UVar27.y;
			fVar21 = UVar27.x;
			rotation.y = (fVar25 * fVar21 + fVar22 * fVar24 + fVar26 * fVar23) - fVar18 * fVar16;
			rotation.x = (fVar26 * fVar16 + fVar22 * fVar21 + fVar18 * fVar23) - fVar25 * fVar24;
			rotation.w = ((fVar22 * fVar23 - fVar18 * fVar21) - fVar26 * fVar24) - fVar25 * fVar16;
			rotation.z = (fVar18 * fVar24 + fVar22 * fVar16 + fVar25 * fVar23) - fVar26 * fVar21;
			UVar28 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
			fVar21 = pWVar11.ejectSpeed;
			fVar18 = UnityEngine_Random.Range(1.0 - pWVar11.ejectSpeedRandom,pWVar11.ejectSpeedRandom + 1.0);
			if ((__this_01 != null) && (pUVar14 = UnityEngine_Component.get_transform(__this_01), pUVar14 != null)) {
				UnityEngine_Transform.SetParent(pUVar14,0x0,false);
				if (pWVar11.ejectionPort != null) {
					UVar29 = UnityEngine_Transform.get_position(pWVar11.ejectionPort);
					pUVar5 = UnityEngine_Component.get_transform(pWVar11);
					if (pUVar5 != null) {
						UVar30 = UnityEngine_Transform.get_forward(pUVar5);
						pUVar5 = UnityEngine_Component.get_transform(pWVar11);
						if (pUVar5 != null) {
							UVar31 = UnityEngine_Transform.get_up(pUVar5);
							UVar27 = UnityEngine_Quaternion.LookRotation(UVar30,UVar31);
							UnityEngine_Transform.SetPositionAndRotation(pUVar14,UVar29,UVar27);
							__this_02 = UnityEngine_Component.get_gameObject(__this_01);
							if (__this_02 != null) {
								fVar21 = fVar21 * fVar18;
								UnityEngine_GameObject.SetActive(__this_02,true);
								UnityEngine_Rigidbody.set_isKinematic(__this_01,false);
								UVar30.x = fVar17 + UVar28.x * fVar21;
								UVar30.y = fVar19 + UVar28.y * fVar21;
								UVar30.z = fVar20 + UVar28.z * fVar21;
								UnityEngine_Rigidbody.set_velocity(__this_01,UVar30);
								pUVar14 = UnityEngine_Component.get_transform(pWVar11);
								if (pUVar14 != null) {
									UVar28 = UnityEngine_Transform.get_up(pUVar14);
									fVar17 = UnityEngine_Random.Range(0.6,1.0);
									UVar29 = UnityEngine_Random.get_insideUnitSphere();
									fVar19 = pWVar11.ejectSpin;
									value.x = fVar19 * (UVar28.x * fVar17 + UVar29.x * 0.4);
									value.y = fVar19 * (UVar28.y * fVar17 + UVar29.y * 0.4);
									value.z = fVar19 * (UVar28.z * fVar17 + UVar29.z * 0.4);
									UnityEngine_Rigidbody.set_angularVelocity(__this_01,value);
									__this_03 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<CasingClink>__);
									fVar17 = UnityEngine_Time.get_time();
									if (__this_03 != null) {
										Wardraft_Weapons_CasingClink.Launch(__this_03,fVar17 + pWVar11.lifetime);
										pMVar8 = Method_System_Collections_Generic_List<Rigidbody>_Add__;
										pSVar4 = pWVar11.active;
										if (pSVar4 != null) {
											pUVar10 = pSVar4._items;
											pSVar4._version = pSVar4._version + 1;
											if (pUVar10 != null) {
												uVar1 = pSVar4._size;
												if (uVar1 < (uint)pUVar10.Length) {
													pSVar4._size = uVar1 + 1;
													pUVar10[(int)uVar1] = __this_01;
													func_0x026009b8(pUVar10.m_Items + (int)uVar1,__this_01);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar4, __this_01, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
												}
												pWVar11._Ejected_k__BackingField = pWVar11._Ejected_k__BackingField + 1;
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
		LAB_028c77e0:
		ThrowNullReferenceException();
	}

	private void EjectSpentCase(Vector3 velocity)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Weapons_Casing_o *__this_00;
		System_Collections_Generic_List_Rigidbody__o *pSVar3;
		UnityEngine_Component_o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_GameObject_o *__this_02;
		Wardraft_Weapons_CasingClink_o *__this_03;
		int iVar5;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *pWVar6;
		MethodInfo *pMVar7;
		UnityEngine_Rigidbody_array *pUVar8;
		Wardraft_Weapons_PhysicalCasingEjector_o *pWVar9;
		Wardraft_Weapons_CasingEjector_o *pWVar10;
		Wardraft_Weapons_AmmoType_o *pWVar11;
		UnityEngine_Transform_o *pUVar12;
		Wardraft_Weapons_Casing_o *pWVar13;
		UnityEngine_Object_o *x;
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
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar28;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector2_o UVar29;
		UnityEngine_Vector3_o startAngularVelocity;
		float fStack_38;

		fVar20 = velocity.z;
		fVar17 = velocity.y;
		fStack_38 = velocity.x;
		pWVar9 = this.physicalCasings;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (!bVar2) {
			pWVar10 = this.casingEjector;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (!bVar2) {
				return;
			}
			pWVar10 = this.casingEjector;
			if (pWVar10 != null) {
				pWVar6 = this.data;
				if (pWVar6 != null) {
					pWVar11 = pWVar6.ammo;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar11,null);
					pWVar13 = 0x0;
					if (bVar2) {
						if (pWVar6.ammo == null) goto LAB_026c9d30;
						pWVar13 = pWVar6.ammo.spentCasingPrefab;
					}
					if (pWVar10 != null) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(pWVar13,null);
						if (!bVar2) {
							pUVar12 = pWVar10.ejectionPort;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar12,null);
							if (!bVar2) {
								if (pWVar6 != null) {
									pWVar11 = pWVar6.ammo;
									UVar29 = UnityEngine_Random.get_insideUnitCircle();
									if (pWVar10.ejectionPort != null) {
										fVar18 = pWVar6.casingEjectSpread;
										UVar28 = UnityEngine_Transform.get_rotation(pWVar10.ejectionPort);
										fVar15 = UVar28.w;
										fVar21 = UVar28.z;
										fVar14 = UVar28.y;
										fVar16 = UVar28.x;
										UVar24.x = UVar29.x * fVar18 * 0.017453292;
										UVar24.y = UVar29.y * fVar18 * 0.017453292;
										UVar24.z = 0.0;
										UVar28 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar24);
										fVar19 = UVar28.w;
										fVar22 = UVar28.z;
										fVar23 = UVar28.y;
										fVar18 = UVar28.x;
										UVar28.y = (fVar21 * fVar18 + fVar15 * fVar23 + fVar14 * fVar19) - fVar16 * fVar22;
										UVar28.x = (fVar14 * fVar22 + fVar15 * fVar18 + fVar16 * fVar19) - fVar21 * fVar23;
										UVar28.w = ((fVar15 * fVar19 - fVar16 * fVar18) - fVar14 * fVar23) - fVar21 * fVar22;
										UVar28.z = (fVar16 * fVar23 + fVar15 * fVar22 + fVar21 * fVar19) - fVar14 * fVar18;
										UVar24 = UnityEngine_Quaternion.op_Multiply(UVar28,UnityEngine_Vector3. forwardVector);
										fVar18 = pWVar6.casingEjectSpeed;
										fVar16 = UnityEngine_Random.Range(1.0 - pWVar6.casingEjectSpeedRandom, pWVar6.casingEjectSpeedRandom + 1.0);
										x = pWVar10.gunBody;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Inequality(x,null);
										if (bVar2) {
											if (pWVar10.gunBody == null) goto LAB_026ca1f4;
											bVar2 = UnityEngine_Rigidbody.get_isKinematic(pWVar10.gunBody);
											if (!bVar2) {
												if (pWVar10.gunBody == null) goto LAB_026ca1f4;
												UVar25 = UnityEngine_Rigidbody.get_velocity(pWVar10.gunBody);
												fVar20 = UVar25.z;
												fVar17 = UVar25.y;
												fStack_38 = UVar25.x;
											}
										}
										pUVar12 = UnityEngine_Component.get_transform(pWVar10);
										if (pUVar12 != null) {
											UVar25 = UnityEngine_Transform.get_forward(pUVar12);
											pUVar12 = UnityEngine_Component.get_transform(pWVar10);
											if (pUVar12 != null) {
												UVar26 = UnityEngine_Transform.get_up(pUVar12);
												UVar28 = UnityEngine_Quaternion.LookRotation(UVar25,UVar26);
												pUVar12 = UnityEngine_Component.get_transform(pWVar10);
												if (pUVar12 != null) {
													UVar25 = UnityEngine_Transform.get_up(pUVar12);
													fVar14 = UnityEngine_Random.Range(0.6,1.0);
													UVar26 = UnityEngine_Random.get_insideUnitSphere();
													if (pWVar10.ejectionPort != null) {
														fVar23 = pWVar6.casingEjectSpin;
														UVar27 = UnityEngine_Transform.get_position(pWVar10.ejectionPort);
														if (pWVar11 != null) {
															iVar5 = pWVar11.maxOnGround;
															if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															__this_00 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar13,UVar27,UVar28,iVar5, 

																										Method_Wardraft_Effects_PrefabPool_Spawn<Casing>__);
															fVar22 = pWVar11.airTime;
															fVar21 = pWVar11.vanishTime;
															pWVar13 = __this_00;
															if ((Wardraft_Weapons_CasingEjector_TypeInfo._2).cctor_finished == 0) {
																pWVar13 =  func_0x02600b6c(Wardraft_Weapons_CasingEjector_TypeInfo);
															}
															fVar15 = Wardraft_Weapons_CasingEjector.FloorBelow(UVar27,pWVar13);
															if (__this_00 != null) {
																fVar18 = fVar18 * fVar16;
																UVar27.y = UVar24.y * fVar18 * 1.0 + fVar17;
																startAngularVelocity.x = fVar23 * (UVar25.x * fVar14 + UVar26.x * 0.4) * 1.0;
																startAngularVelocity.y = fVar23 * (UVar25.y * fVar14 + UVar26.y * 0.4) * 1.0;
																startAngularVelocity.z = fVar23 * (UVar25.z * fVar14 + UVar26.z * 0.4) * 1.0;
																UVar27.z = UVar24.z * fVar18 * 1.0 + fVar20;
																UVar27.x = UVar24.x * fVar18 * 1.0 + fStack_38;
																Wardraft_Weapons_Casing.Launch(__this_00,UVar27,startAngularVelocity,fVar22,fVar21,fVar15, method_00);
																return;
															}
														}
													}
												}
											}
										}
									}
								}
		LAB_026ca1f4:
								ThrowNullReferenceException();
							}
						}
						return;
					}
				}
		LAB_026c9d30:
				ThrowNullReferenceException();
			}
		LAB_026d5970:
			ThrowNullReferenceException();
		}
		pWVar9 = this.physicalCasings;
		if (pWVar9 == null) goto LAB_026d5970;
		pWVar6 = this.data;
		pUVar12 = pWVar9.ejectionPort;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar12,null);
		if (bVar2) {
			return;
		}
		pWVar13 = pWVar9.visualSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar7 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pWVar13,null);
		if (bVar2) {
			Wardraft_Weapons_PhysicalCasingEjector.Prewarm(pWVar9,pWVar6,pMVar7);
		}
		pWVar13 = pWVar9.visualSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar13,null);
		if (bVar2) {
			return;
		}
		pSVar3 = pWVar9.pool;
		if (pSVar3 == null) goto LAB_028c77e0;
		uVar1 = pSVar3._size - 1;
		if (pSVar3._size < 1) {
			pSVar3 = pWVar9.active;
			if (pSVar3 == null) goto LAB_028c77e0;
			if (pWVar9.poolSize <= pSVar3._size) {
				__this_01 =  System_Collections_Generic_List<object>.get_Item(pSVar3,0,  Method_System_Collections_Generic_List<Rigidbody>_get_Item__);
				pSVar3 = pWVar9.active;
				if (pSVar3 == null) goto LAB_028c77e0;
				iVar5 = 0;
				goto LAB_028c73f8;
			}
			__this_01 =  Wardraft_Weapons_PhysicalCasingEjector.Create(pWVar9,(ulong)uVar1);
		}
		else {
			__this_01 =  System_Collections_Generic_List<object>.get_Item(pSVar3,uVar1,  Method_System_Collections_Generic_List<Rigidbody>_get_Item__);
			pSVar3 = pWVar9.pool;
			if (pSVar3 == null) goto LAB_028c77e0;
			iVar5 = pSVar3._size + -1;
		LAB_028c73f8:
			System_Collections_Generic_List<object>.RemoveAt(pSVar3,iVar5, Method_System_Collections_Generic_List<Rigidbody>_RemoveAt__);
		}
		UVar29 = UnityEngine_Random.get_insideUnitCircle();
		if (pWVar9.ejectionPort != null) {
			fVar18 = pWVar9.ejectSpread;
			UVar28 = UnityEngine_Transform.get_rotation(pWVar9.ejectionPort);
			fVar15 = UVar28.w;
			fVar21 = UVar28.z;
			fVar14 = UVar28.y;
			fVar16 = UVar28.x;
			UVar25.x = UVar29.x * fVar18 * 0.017453292;
			UVar25.y = UVar29.y * fVar18 * 0.017453292;
			UVar25.z = 0.0;
			UVar28 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar25);
			fVar19 = UVar28.w;
			fVar22 = UVar28.z;
			fVar23 = UVar28.y;
			fVar18 = UVar28.x;
			rotation.y = (fVar21 * fVar18 + fVar15 * fVar23 + fVar14 * fVar19) - fVar16 * fVar22;
			rotation.x = (fVar14 * fVar22 + fVar15 * fVar18 + fVar16 * fVar19) - fVar21 * fVar23;
			rotation.w = ((fVar15 * fVar19 - fVar16 * fVar18) - fVar14 * fVar23) - fVar21 * fVar22;
			rotation.z = (fVar16 * fVar23 + fVar15 * fVar22 + fVar21 * fVar19) - fVar14 * fVar18;
			UVar24 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
			fVar18 = pWVar9.ejectSpeed;
			fVar16 = UnityEngine_Random.Range(1.0 - pWVar9.ejectSpeedRandom,pWVar9.ejectSpeedRandom + 1.0);
			if ((__this_01 != null) && (pUVar12 = UnityEngine_Component.get_transform(__this_01), pUVar12 != null)) {
				UnityEngine_Transform.SetParent(pUVar12,0x0,false);
				if (pWVar9.ejectionPort != null) {
					UVar25 = UnityEngine_Transform.get_position(pWVar9.ejectionPort);
					pUVar4 = UnityEngine_Component.get_transform(pWVar9);
					if (pUVar4 != null) {
						UVar26 = UnityEngine_Transform.get_forward(pUVar4);
						pUVar4 = UnityEngine_Component.get_transform(pWVar9);
						if (pUVar4 != null) {
							UVar27 = UnityEngine_Transform.get_up(pUVar4);
							UVar28 = UnityEngine_Quaternion.LookRotation(UVar26,UVar27);
							UnityEngine_Transform.SetPositionAndRotation(pUVar12,UVar25,UVar28);
							__this_02 = UnityEngine_Component.get_gameObject(__this_01);
							if (__this_02 != null) {
								fVar18 = fVar18 * fVar16;
								UnityEngine_GameObject.SetActive(__this_02,true);
								UnityEngine_Rigidbody.set_isKinematic(__this_01,false);
								UVar26.x = fStack_38 + UVar24.x * fVar18;
								UVar26.y = fVar17 + UVar24.y * fVar18;
								UVar26.z = fVar20 + UVar24.z * fVar18;
								UnityEngine_Rigidbody.set_velocity(__this_01,UVar26);
								pUVar12 = UnityEngine_Component.get_transform(pWVar9);
								if (pUVar12 != null) {
									UVar24 = UnityEngine_Transform.get_up(pUVar12);
									fVar17 = UnityEngine_Random.Range(0.6,1.0);
									UVar25 = UnityEngine_Random.get_insideUnitSphere();
									fVar20 = pWVar9.ejectSpin;
									value.x = fVar20 * (UVar24.x * fVar17 + UVar25.x * 0.4);
									value.y = fVar20 * (UVar24.y * fVar17 + UVar25.y * 0.4);
									value.z = fVar20 * (UVar24.z * fVar17 + UVar25.z * 0.4);
									UnityEngine_Rigidbody.set_angularVelocity(__this_01,value);
									__this_03 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<CasingClink>__);
									fVar17 = UnityEngine_Time.get_time();
									if (__this_03 != null) {
										Wardraft_Weapons_CasingClink.Launch(__this_03,fVar17 + pWVar9.lifetime);
										pMVar7 = Method_System_Collections_Generic_List<Rigidbody>_Add__;
										pSVar3 = pWVar9.active;
										if (pSVar3 != null) {
											pUVar8 = pSVar3._items;
											pSVar3._version = pSVar3._version + 1;
											if (pUVar8 != null) {
												uVar1 = pSVar3._size;
												if (uVar1 < (uint)pUVar8.Length) {
													pSVar3._size = uVar1 + 1;
													pUVar8[(int)uVar1] = __this_01;
													func_0x026009b8(pUVar8.m_Items + (int)uVar1,__this_01);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar3, __this_01, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
												}
												pWVar9._Ejected_k__BackingField = pWVar9._Ejected_k__BackingField + 1;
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
		LAB_028c77e0:
		ThrowNullReferenceException();
	}

	public void PlayRemoteTail()
	{
		Wardraft_Weapons_GunData_o *data;

		data = this.data;
		if (data != null) {
			if ((this.remoteBurstShots == 0) || (data.tailMinShots <= this.remoteBurstShots)) {
				if (this.gunAudio == null) goto LAB_026d59b4;
				Wardraft_Weapons_GunAudio.PlayTail(this.gunAudio,data);
			}
			this.remoteBurstShots = 0;
			return;
		}
		LAB_026d59b4:
		ThrowNullReferenceException();
	}

	public void PlayRemoteDryFire()
	{
		UnityEngine_AudioClip_array *pUVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		bool bVar5;
		uint uVar6;
		UnityEngine_AudioSource_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Weapons_GunSlide_o *x;
		Wardraft_Weapons_GunAudio_o *__this_01;
		Wardraft_Weapons_GunData_o *data;
		UnityEngine_AudioClip_o *clip;
		UnityEngine_AudioClip_o *x_00;
		float fVar7;
		float fVar8;
		float fVar9;
		float fStack_64;

		x = this.slide;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar4) {
			if (this.slide == null) goto LAB_026d5a60;
			if (this.slide._IsLockedBack_k__BackingField != false) {
				return;
			}
		}
		__this_01 = this.gunAudio;
		data = this.data;
		bVar4 = Wardraft_Weapons_Gun.get_RemoteSounds(this,method_00);
		if (__this_01 == null) {
		LAB_026d5a60:
			ThrowNullReferenceException();
		}
		method_02 = 0x0;
		fStack_64 = 0.0;
		if (data != null) {
			clip = data.emptyClickSound;
			pUVar1 = data.emptyClickVariations;
			if ((pUVar1 != null) && (pUVar1.Length != 0)) {
				uVar6 = UnityEngine_Random.Range(0,(int)pUVar1.Length);
				uVar2 = (uint)pUVar1.Length;
				if ((1 < (int)uVar2) && (uVar6 == __this_01.lastClickClip)) {
					iVar3 = 0;
					if (uVar2 != 0) {
						iVar3 = (int)(uVar6 + 1) / (int)uVar2;
					}
					uVar6 = (uVar6 + 1) - iVar3 * uVar2;
				}
				__this_01.lastClickClip = uVar6;
				if (uVar2 <= uVar6) {
		LAB_027c6f14:
					ThrowIndexOutOfRangeException();
				}
				x_00 = pUVar1[(int)uVar6];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar5) {
					if ((uint)pUVar1.Length <= uVar6) goto LAB_027c6f14;
					clip = pUVar1[(int)uVar6];
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01 = 0x0;
			bVar5 = UnityEngine_Object.op_Equality(clip,null);
			if (!bVar5) {
				Wardraft_Weapons_GunAudio.Configure(__this_01,data,method_01);
				__this_00 = Wardraft_Weapons_GunAudio.Mechanical(__this_01,bVar4,&fStack_64,method_02);
				fVar8 = data.emptyClickPitch;
				fVar7 = UnityEngine_Random.Range(-data.emptyClickPitchRandom,data.emptyClickPitchRandom);
				if (__this_00 == null) goto LAB_027c6f10;
				UnityEngine_AudioSource.set_pitch(__this_00,fVar8 + fVar7);
				Wardraft_Weapons_GunAudio.WakeOneShot(__this_01,__this_00,clip,method_02);
				fVar7 = fStack_64;
				fVar9 = data.emptyClickVolume;
				fVar8 = UnityEngine_Random.Range(0.0,data.emptyClickVolumeRandom);
				UnityEngine_AudioSource.PlayOneShot(__this_00,clip,fVar9 * fVar7 * (1.0 - fVar8));
			}
			return;
		}
		LAB_027c6f10:
		ThrowNullReferenceException();
	}

	private bool get_RemoteSounds()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar2;

		pWVar2 = this.grabbable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			pWVar2 = this.grabbable;
			if (pWVar2._HeldElsewhere_k__BackingField != false) {
				return true;
			}
			if (this._IsAuthority_k__BackingField == false) {
				bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar2);
				return !bVar1;
			}
		}
		return false;
	}

	public void PlayRemoteLiveRoundEject()
	{
		int maxCount;
		bool bVar1;
		Wardraft_Weapons_Casing_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_Casing_o *pWVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Weapons_GunData_o *pWVar4;
		Wardraft_Weapons_CasingEjector_o *pWVar5;
		Wardraft_Weapons_AmmoType_o *pWVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Object_o *x;
		float fVar8;
		float fVar9;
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
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Quaternion_o UVar22;
		UnityEngine_Vector3_o startAngularVelocity;
		UnityEngine_Vector2_o UVar23;
		float fStack_38;

		pWVar5 = this.casingEjector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (!bVar1) {
			return;
		}
		pWVar5 = this.casingEjector;
		pWVar4 = this.data;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar11 = (pUVar3.zeroVector).y;
		fVar13 = (pUVar3.zeroVector).z;
		fStack_38 = (pUVar3.zeroVector).x;
		if (pWVar4 != null) {
			pWVar6 = pWVar4.ammo;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
			pWVar2 = 0x0;
			if (bVar1) {
				if (pWVar4.ammo == null) goto LAB_026ca2b4;
				pWVar2 = pWVar4.ammo.liveRoundPrefab;
			}
			if (pWVar5 != null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
				if (!bVar1) {
					pUVar7 = pWVar5.ejectionPort;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar7,null);
					if (!bVar1) {
						if (pWVar4 != null) {
							pWVar6 = pWVar4.ammo;
							UVar23 = UnityEngine_Random.get_insideUnitCircle();
							if (pWVar5.ejectionPort != null) {
								fVar12 = pWVar4.casingEjectSpread;
								UVar22 = UnityEngine_Transform.get_rotation(pWVar5.ejectionPort);
								fVar10 = UVar22.w;
								fVar15 = UVar22.z;
								fVar9 = UVar22.y;
								fVar8 = UVar22.x;
								UVar18.x = UVar23.x * fVar12 * 0.017453292;
								UVar18.y = UVar23.y * fVar12 * 0.017453292;
								UVar18.z = 0.0;
								UVar22 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar18);
								fVar14 = UVar22.w;
								fVar16 = UVar22.z;
								fVar17 = UVar22.y;
								fVar12 = UVar22.x;
								UVar22.y = (fVar15 * fVar12 + fVar10 * fVar17 + fVar9 * fVar14) - fVar8 * fVar16;
								UVar22.x = (fVar9 * fVar16 + fVar10 * fVar12 + fVar8 * fVar14) - fVar15 * fVar17;
								UVar22.w = ((fVar10 * fVar14 - fVar8 * fVar12) - fVar9 * fVar17) - fVar15 * fVar16;
								UVar22.z = (fVar8 * fVar17 + fVar10 * fVar16 + fVar15 * fVar14) - fVar9 * fVar12;
								UVar18 = UnityEngine_Quaternion.op_Multiply(UVar22,UnityEngine_Vector3.forwardVector);
								fVar12 = pWVar4.casingEjectSpeed;
								fVar8 = UnityEngine_Random.Range(1.0 - pWVar4.casingEjectSpeedRandom, pWVar4.casingEjectSpeedRandom + 1.0);
								x = pWVar5.gunBody;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar1) {
									if (pWVar5.gunBody == null) goto LAB_026ca1f4;
									bVar1 = UnityEngine_Rigidbody.get_isKinematic(pWVar5.gunBody);
									if (!bVar1) {
										if (pWVar5.gunBody == null) goto LAB_026ca1f4;
										UVar19 = UnityEngine_Rigidbody.get_velocity(pWVar5.gunBody);
										fVar13 = UVar19.z;
										fVar11 = UVar19.y;
										fStack_38 = UVar19.x;
									}
								}
								pUVar7 = UnityEngine_Component.get_transform(pWVar5);
								if (pUVar7 != null) {
									UVar19 = UnityEngine_Transform.get_forward(pUVar7);
									pUVar7 = UnityEngine_Component.get_transform(pWVar5);
									if (pUVar7 != null) {
										UVar20 = UnityEngine_Transform.get_up(pUVar7);
										UVar22 = UnityEngine_Quaternion.LookRotation(UVar19,UVar20);
										pUVar7 = UnityEngine_Component.get_transform(pWVar5);
										if (pUVar7 != null) {
											UVar19 = UnityEngine_Transform.get_up(pUVar7);
											fVar9 = UnityEngine_Random.Range(0.6,1.0);
											UVar20 = UnityEngine_Random.get_insideUnitSphere();
											if (pWVar5.ejectionPort != null) {
												fVar17 = pWVar4.casingEjectSpin;
												UVar21 = UnityEngine_Transform.get_position(pWVar5.ejectionPort);
												if (pWVar6 != null) {
													maxCount = pWVar6.maxOnGround;
													if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													__this_00 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar2,UVar21,UVar22,maxCount,  Method_Wardraft_Effects_PrefabPool_Spawn<Casing>__);
													fVar16 = pWVar6.airTime;
													fVar15 = pWVar6.vanishTime;
													pWVar2 = __this_00;
													if ((Wardraft_Weapons_CasingEjector_TypeInfo._2).cctor_finished == 0) {
														pWVar2 =  func_0x02600b6c(Wardraft_Weapons_CasingEjector_TypeInfo);
													}
													fVar10 = Wardraft_Weapons_CasingEjector.FloorBelow(UVar21,pWVar2);
													if (__this_00 != null) {
														fVar12 = fVar12 * fVar8;
														UVar21.y = UVar18.y * fVar12 * 0.35 + fVar11;
														startAngularVelocity.x = fVar17 * (UVar19.x * fVar9 + UVar20.x * 0.4) * 0.35;
														startAngularVelocity.y = fVar17 * (UVar19.y * fVar9 + UVar20.y * 0.4) * 0.35;
														startAngularVelocity.z = fVar17 * (UVar19.z * fVar9 + UVar20.z * 0.4) * 0.35;
														UVar21.z = UVar18.z * fVar12 * 0.35 + fVar13;
														UVar21.x = UVar18.x * fVar12 * 0.35 + fStack_38;
														Wardraft_Weapons_Casing.Launch(__this_00,UVar21,startAngularVelocity,fVar16,fVar15,fVar10, method_00);
														return;
													}
												}
											}
										}
									}
								}
							}
						}
		LAB_026ca1f4:
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		LAB_026ca2b4:
		ThrowNullReferenceException();
	}

	public void ApplyNetworkState(bool chambered, bool slideLocked, bool spent = False)
	{
		bool bVar1;
		Wardraft_Interaction_HandGrabber_o *x;
		Wardraft_Weapons_GunSlide_o *pWVar2;

		this._HasRoundChambered_k__BackingField = chambered;
		this._HasSpentInChamber_k__BackingField = (bool)(spent & (chambered ^ 0xffU));
		pWVar2 = this.slide;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (!bVar1) {
			pWVar2 = this.slide;
			if (slideLocked) {
				if (pWVar2 == null) {
		LAB_026d5cb4:
					ThrowNullReferenceException();
				}
				if (pWVar2._IsLockedBack_k__BackingField == false) {
					x = pWVar2.hand;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if ((!bVar1) && (pWVar2.networkDriven == false)) {
						pWVar2.racked = false;
						pWVar2._IsLockedBack_k__BackingField = true;
						pWVar2.cycleTime = -1.0;
					}
					return;
				}
			}
			else {
				if (pWVar2 == null) goto LAB_026d5cb4;
				if (pWVar2._IsLockedBack_k__BackingField != false) {
					if (pWVar2._IsLockedBack_k__BackingField != false) {
						pWVar2._IsLockedBack_k__BackingField = false;
						pWVar2.racked = true;
					}
					return;
				}
			}
		}
		return;
	}

	private void SpawnRemoteBlockImpact(ShotInfo shot)
	{
		bool bVar1;
		int layerMask;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		float fVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o direction;
		undefined8 uStack_e0;
		UnityEngine_RaycastHit_o UStack_d0;
		UnityEngine_Vector3_o aUStack_a0 [2];
		uint uStack_88;
		float fStack_84;
		float fStack_80;
		float fStack_7c;
		int iStack_78;
		UnityEngine_RaycastHit_o UStack_70;

		UStack_70.m_UV.y = 0.0;
		UStack_70.m_Collider = 0;
		UStack_70.m_UV.x = 0.0;
		UStack_70.m_Point.z = 0.0;
		UStack_70.m_Normal.x = 0.0;
		UStack_70.m_Point.x = 0.0;
		UStack_70.m_Point.y = 0.0;
		UStack_70.m_FaceID = 0;
		UStack_70.m_Distance = 0.0;
		UStack_70.m_Normal.y = 0.0;
		UStack_70.m_Normal.z = 0.0;
		uVar7 = (shot.blockNormal).x;
		uVar8 = (shot.blockNormal).y;
		fVar9 = (shot.blockNormal).z;
		fVar10 = (float)uVar7 * (float)uVar7 + (float)uVar8 * (float)uVar8 + fVar9 * fVar9;
		if (fVar10 <= 0.01) {
			uVar4 = (shot.direction).x;
			uVar5 = (shot.direction).y;
			uStack_e0 = CONCAT44(-(float)uVar5,-(float)uVar4);
			fVar9 = -(shot.direction).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar10 = SQRT(fVar10);
			if (fVar10 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				uStack_e0._0_4_ = (pUVar3.zeroVector).x;
				uStack_e0._4_4_ = (pUVar3.zeroVector).y;
				fVar9 = (pUVar3.zeroVector).z;
			}
			else {
				uStack_e0 = CONCAT44((float)uVar8 / fVar10,(float)uVar7 / fVar10);
				fVar9 = fVar9 / fVar10;
			}
		}
		uVar11 = (shot.blockPoint).x;
		uVar12 = (shot.blockPoint).y;
		fVar10 = (shot.blockPoint).z;
		pWVar2 = Wardraft_Weapons_MuzzleCheckSettings.Get();
		if (pWVar2 != null) {
			fVar6 = (float)((ulong)uStack_e0 >> 0x20);
			UVar13.x = (float)uStack_e0 * 0.05 + (float)uVar11;
			UVar13.y = fVar6 * 0.05 + (float)uVar12;
			layerMask = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar2.worldLayers).m_Mask);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			UVar13.z = fVar9 * 0.05 + fVar10;
			direction.y = -fVar6;
			direction.x = -(float)uStack_e0;
			direction.z = -fVar9;
			bVar1 = UnityEngine_Physics.Raycast(UVar13,direction,&UStack_70,0.1,layerMask,1);
			if (bVar1) {
				aUStack_a0[0].z = UStack_70.m_Point.z;
				aUStack_a0[1].x = UStack_70.m_Normal.x;
				aUStack_a0[0].x = UStack_70.m_Point.x;
				aUStack_a0[0].y = UStack_70.m_Point.y;
				uStack_88 = UStack_70.m_FaceID;
				aUStack_a0[1].y = UStack_70.m_Normal.y;
				aUStack_a0[1].z = UStack_70.m_Normal.z;
				fStack_7c = UStack_70.m_UV.y;
				iStack_78 = UStack_70.m_Collider;
				fStack_84 = UStack_70.m_Distance;
				fStack_80 = UStack_70.m_UV.x;
				UVar13 = shot.direction;
				if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UStack_d0.m_Point.z = aUStack_a0[0].z;
				UStack_d0.m_Normal.x = aUStack_a0[1].x;
				UStack_d0.m_Point.x = aUStack_a0[0].x;
				UStack_d0.m_Point.y = aUStack_a0[0].y;
				UStack_d0.m_FaceID = uStack_88;
				UStack_d0.m_Normal.y = aUStack_a0[1].y;
				UStack_d0.m_Normal.z = aUStack_a0[1].z;
				UStack_d0.m_UV.y = fStack_7c;
				UStack_d0.m_Collider = iStack_78;
				UStack_d0.m_Distance = fStack_84;
				UStack_d0.m_UV.x = fStack_80;
				Wardraft_Effects_ImpactManager.Spawn(&UStack_d0,UVar13);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private bool MuzzleIsClear(HandGrabber hand, Vector3 shotStart, out RaycastHit blockHit, out bool hasBlockHit)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Weapons_MuzzleCheckSettings_o *settings;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		UnityEngine_RaycastHit_o *method_01;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o gripPosition;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Quaternion_o UVar11;
		float fStack_a0;
		float fStack_9c;

		__ = hand;
		method_01 = blockHit;
		pUVar3 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,method_01);
		if (this.grabbable != null) {
			pUVar4 = this.grabbable.snapPoint;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar2) {
				if (this.grabbable == null) goto LAB_026d4bc4;
				pUVar4 = this.grabbable.snapPoint;
			}
			else {
				if (hand == null) goto LAB_026d4bc4;
				pUVar4 = UnityEngine_Component.get_transform(hand);
			}
			if (pUVar4 != null) {
				gripPosition = UnityEngine_Transform.get_position(pUVar4);
				fVar8 = gripPosition.z;
				fVar6 = gripPosition.y;
				fVar5 = gripPosition.x;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
				if (bVar2) {
					if (pUVar3 == null) goto LAB_026d4bc4;
					UVar10 = UnityEngine_Transform.get_position(pUVar3);
					fVar8 = UVar10.z;
					fVar6 = UVar10.y;
					fVar5 = UVar10.x;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
				if (bVar2) {
					if (pUVar3 != null) {
						UVar11 = UnityEngine_Transform.get_rotation(pUVar3);
						fVar9 = UVar11.w;
						fStack_9c = UVar11.z;
						fVar7 = UVar11.y;
						fStack_a0 = UVar11.x;
						method_00 = extraout_x1_00;
						if (hand != null) goto LAB_026d4b08;
					}
				}
				else if ((hand != null) && (pUVar3 = UnityEngine_Component.get_transform(hand), pUVar3 != null)) {
					UVar11 = UnityEngine_Transform.get_rotation(pUVar3);
					fVar9 = UVar11.w;
					fStack_9c = UVar11.z;
					fVar7 = UVar11.y;
					fStack_a0 = UVar11.x;
					method_00 = extraout_x1_01;
		LAB_026d4b08:
					iVar1 = hand.handNode;
					UVar10 = Wardraft_Weapons_Gun.get_BoreTip(this,method_00);
					settings = Wardraft_Weapons_MuzzleCheckSettings.Get();
					if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Weapons_MuzzleCheck_TypeInfo);
					}
					headPosition.y = fVar6;
					headPosition.x = fVar5;
					headPosition.z = fVar8;
					UVar11.y = fVar7;
					UVar11.x = fStack_a0;
					UVar11.w = fVar9;
					UVar11.z = fStack_9c;
					bVar2 = Wardraft_Weapons_MuzzleCheck.Check(headPosition,UVar11,iVar1 == 5,gripPosition,UVar10,shotStart,settings, blockHit,hasBlockHit);
					return bVar2;
				}
			}
		}
		LAB_026d4bc4:
		ThrowNullReferenceException();
	}

	private bool RemoteShotPathBlocked(ShotInfo shot, out RaycastHit hit)
	{
		bool bVar1;
		byte bVar2;
		int mask;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Interaction_Grabbable_o *x;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		undefined8 in_d1;
		undefined4 uVar9;
		float fVar10;
		float fVar11;
		undefined8 in_d2;
		undefined4 uVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o b;

		uVar12 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar9 = (undefined4)((ulong)in_d1 >> 0x20);
		*(undefined8 *)&(hit.m_UV).y = 0;
		hit.m_Distance = 0.0;
		(hit.m_UV).x = 0.0;
		*(undefined8 *)&(hit.m_Point).z = 0;
		(hit.m_Point).x = 0.0;
		(hit.m_Point).y = 0.0;
		hit.m_FaceID = 0;
		hit.m_Distance = 0.0;
		(hit.m_Normal).y = 0.0;
		(hit.m_Normal).z = 0.0;
		x = this.grabbable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.grabbable == null) goto LAB_026d55b4;
			pUVar4 = this.grabbable.snapPoint;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar1) goto LAB_026d541c;
			if (this.grabbable == null) goto LAB_026d55b4;
			pUVar4 = this.grabbable.snapPoint;
		}
		else {
		LAB_026d541c:
			pUVar4 = UnityEngine_Component.get_transform(this);
		}
		if (pUVar4 != null) {
			UVar14 = UnityEngine_Transform.get_position(pUVar4);
			fVar10 = UVar14.z;
			fVar7 = UVar14.y;
			fVar5 = UVar14.x;
			fVar6 = (shot.origin).x - fVar5;
			fVar8 = (shot.origin).y - fVar7;
			fVar11 = (shot.origin).z - fVar10;
			if (2.25 < fVar6 * fVar6 + fVar8 * fVar8 + fVar11 * fVar11) {
				bVar1 = false;
			}
			else {
				pWVar3 = Wardraft_Weapons_MuzzleCheckSettings.Get();
				if (pWVar3 == null) goto LAB_026d55b4;
				mask = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar3.worldLayers).m_Mask);
				b = Wardraft_Weapons_Gun.get_BoreTip(this,method_00);
				if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Weapons_Gun.RayBetween(UVar14,b,mask,hit,method_01);
				if (!bVar1) {
					UVar14 = shot.origin;
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Weapons_Gun.RayBetween(b,UVar14,mask,hit,method_01);
					if (!bVar1) {
						fVar11 = (shot.origin).x;
						fVar6 = (shot.origin).y;
						fVar8 = (shot.origin).z;
						if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar11 = fVar11 - fVar5;
						fVar6 = fVar6 - fVar7;
						fVar8 = fVar8 - fVar10;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar13 = SQRT(fVar8 * fVar8 + fVar11 * fVar11 + fVar6 * fVar6);
						if (fVar13 < 1e-05) {
							*(undefined8 *)&(hit.m_UV).y = 0;
							hit.m_Distance = 0.0;
							(hit.m_UV).x = 0.0;
							*(undefined8 *)&(hit.m_Point).z = 0;
							(hit.m_Point).x = 0.0;
							(hit.m_Point).y = 0.0;
							hit.m_FaceID = 0;
							hit.m_Distance = 0.0;
							(hit.m_Normal).y = 0.0;
							(hit.m_Normal).z = 0.0;
							return false;
						}
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						FUN_054a8f40();
						bVar2 = FUN_054a96ec(fVar5,CONCAT44(uVar9,fVar7),CONCAT44(uVar12,fVar10),fVar11 / fVar13, fVar6 / fVar13,fVar8 / fVar13,fVar13,&stack0xffffffffffffff98,hit, mask,1);
						return (bool)(bVar2 & 1);
					}
				}
				bVar1 = true;
			}
			return bVar1;
		}
		LAB_026d55b4:
		ThrowNullReferenceException();
	}

	private static bool RayBetween(Vector3 a, Vector3 b, int mask, out RaycastHit hit)
	{
		byte bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		undefined4 auStack_68 [2];

		fVar3 = b.x - a.x;
		fVar4 = b.y - a.y;
		fVar5 = b.z - a.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar2 = SQRT(fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4);
		if (fVar2 < 1e-05) {
			*(undefined8 *)&(hit.m_UV).y = 0;
			hit.m_Distance = 0.0;
			(hit.m_UV).x = 0.0;
			*(undefined8 *)&(hit.m_Point).z = 0;
			(hit.m_Point).x = 0.0;
			(hit.m_Point).y = 0.0;
			hit.m_FaceID = 0;
			hit.m_Distance = 0.0;
			(hit.m_Normal).y = 0.0;
			(hit.m_Normal).z = 0.0;
			return false;
		}
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		auStack_68[0] = FUN_054a8f40();
		bVar1 = FUN_054a96ec(a.x,a.y,a.z,fVar3 / fVar2,fVar4 / fVar2,fVar5 / fVar2,fVar2,auStack_68,hit, mask,1);
		return (bool)(bVar1 & 1);
	}

	public HandGrabber get_SupportHand()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunForegrip_o *x;
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		Wardraft_Weapons_GunSlide_o *pWVar3;

		x = this.foregrip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.foregrip == null) goto LAB_026d4f00;
			pWVar2 = this.foregrip._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
			if (bVar1) {
				if (this.foregrip != null) {
					return this.foregrip._Holder_k__BackingField;
				}
				goto LAB_026d4f00;
			}
		}
		pWVar3 = this.slide;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pWVar2 = 0x0;
		if (bVar1) {
			pWVar3 = this.slide;
			if (pWVar3 == null) {
		LAB_026d4f00:
				ThrowNullReferenceException();
			}
			if (pWVar3.actsAsForegrip == false) {
				pWVar2 = 0x0;
			}
			else {
				pWVar2 = pWVar3.hand;
			}
		}
		return pWVar2;
	}

	private void SpawnShot(Vector3 origin, Vector3 direction, bool canDamage, ushort sequence, ushort seed)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		Wardraft_Weapons_GunData_o *pWVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		int iVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Quaternion_o rotation;
		uint uStack_34;

		fVar7 = direction.z;
		fVar5 = direction.y;
		fVar4 = direction.x;
		method_01 = (ulong)seed;
		pWVar1 = this.data;
		if (pWVar1 != null) {
			iVar3 = pWVar1.pelletsPerShot;
			if (iVar3 < 2) {
				iVar3 = 1;
			}
			else if (0.0 < pWVar1.pelletSpread) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar6 = SQRT(fVar7 * fVar7 + fVar4 * fVar4 + fVar5 * fVar5);
				if (fVar6 <= 1e-05) {
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar4 = (pUVar2.zeroVector).x;
					fVar5 = (pUVar2.zeroVector).y;
					fVar7 = (pUVar2.zeroVector).z;
				}
				else {
					fVar4 = fVar4 / fVar6;
					fVar5 = fVar5 / fVar6;
					fVar7 = fVar7 / fVar6;
				}
				UVar8.y = fVar5;
				UVar8.x = fVar4;
				UVar8.z = fVar7;
				rotation = UnityEngine_Quaternion.LookRotation(UVar8);
				uStack_34 = seed ^ 0x9e3779b9;
				method_00 = extraout_x1;
				while (this.data != null) {
					fVar4 = this.data.pelletSpread;
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_00;
					}
					UVar8 = Wardraft_Weapons_Gun.PelletDirection(&uStack_34,fVar4,method_00);
					UVar8 = UnityEngine_Quaternion.op_Multiply(rotation,UVar8);
					Wardraft_Weapons_Gun.SpawnBullet(this,origin,UVar8,canDamage,sequence,method_01);
					iVar3 = iVar3 + -1;
					method_00 = extraout_x1_01;
					if (iVar3 == 0) {
						return;
					}
				}
				goto LAB_026d4e08;
			}
			do {
				Wardraft_Weapons_Gun.SpawnBullet(this,origin,direction,canDamage,sequence,method_01);
				iVar3 = iVar3 + -1;
			} while (iVar3 != 0);
			return;
		}
		LAB_026d4e08:
		ThrowNullReferenceException();
	}

	public static Vector3 PelletDirection(ref uint state, float spread)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		float fStack_38;
		float fStack_34;

		if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Gun_TypeInfo,method);
		}
		uVar1 = *state ^ *state << 0xd;
		uVar1 = uVar1 ^ uVar1 >> 0x11;
		uVar1 = uVar1 ^ uVar1 << 5;
		uVar2 = uVar1 ^ uVar1 << 0xd;
		uVar2 = uVar2 ^ uVar2 >> 0x11;
		uVar2 = uVar2 ^ uVar2 << 5;
		*state = uVar2;
		fVar4 = (float)func_0x05699b60(spread * 0.017453292);
		fVar4 = fVar4 * SQRT((float)(uVar1 & 0xffffff) * 5.9604645e-08);
		fVar5 = (float)(uVar2 & 0xffffff) * 5.9604645e-08 * 3.1415927;
		func_0x05699b70(fVar5 + fVar5,&fStack_34,&fStack_38);
		fVar5 = fVar4 * fStack_38;
		fVar4 = fVar4 * fStack_34;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar6 = SQRT(fVar5 * fVar5 + fVar4 * fVar4 + 1.0);
		if (fVar6 <= 1e-05) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar5 = (pUVar3.zeroVector).x;
			fVar4 = (pUVar3.zeroVector).y;
			fVar6 = (pUVar3.zeroVector).z;
		}
		else {
			fVar5 = fVar5 / fVar6;
			fVar4 = fVar4 / fVar6;
			fVar6 = 1.0 / fVar6;
		}
		UVar7.y = fVar4;
		UVar7.x = fVar5;
		UVar7.z = fVar6;
		return UVar7;
	}

	private static float Next01(ref uint s)
	{
		uint uVar1;

		uVar1 = *s ^ *s << 0xd;
		uVar1 = uVar1 ^ uVar1 >> 0x11;
		uVar1 = uVar1 ^ uVar1 << 5;
		*s = uVar1;
		return (float)(uVar1 & 0xffffff) * 5.9604645e-08;
	}

	private void SpawnBullet(Vector3 origin, Vector3 direction, bool canDamage, ushort sequence)
	{
		UnityEngine_LayerMask_o mask;
		bool bVar1;
		Wardraft_Weapons_GunData_o *pWVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Weapons_Bullet_o *pWVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float lifetime;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o initialVelocity;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Weapons_ShotContext_o WStack_b0;

		fVar7 = direction.z;
		fVar6 = direction.y;
		fVar5 = direction.x;
		WStack_b0.canDamage = false;
		WStack_b0._33_7_ = 0;
		WStack_b0.gun = 0x0;
		WStack_b0.data = 0x0;
		WStack_b0.origin.y = 0.0;
		WStack_b0.origin.z = 0.0;
		WStack_b0.sequence = 0;
		WStack_b0._18_2_ = 0;
		WStack_b0.origin.x = 0.0;
		if (this.data != null) {
			pWVar4 = this.data.bulletPrefab;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar4,null);
			if ((bVar1) || (fVar8 = fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6, fVar8 < 1e-06)) {
				return;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = SQRT(fVar8);
			if (fVar8 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar5 = (pUVar3.zeroVector).x;
				fVar6 = (pUVar3.zeroVector).y;
				fVar7 = (pUVar3.zeroVector).z;
			}
			else {
				fVar5 = fVar5 / fVar8;
				fVar6 = fVar6 / fVar8;
				fVar7 = fVar7 / fVar8;
			}
			if (this.data != null) {
				pWVar4 = this.data.bulletPrefab;
				forward.y = fVar6;
				forward.x = fVar5;
				forward.z = fVar7;
				rotation = UnityEngine_Quaternion.LookRotation(forward);
				if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar4,origin,rotation,0x60, Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
				pWVar2 = this.data;
				if (pWVar2 != null) {
					fVar8 = pWVar2.bulletSpeed;
					lifetime = pWVar2.bulletLifetime;
					mask.m_Mask = (pWVar2.bulletHitMask).m_Mask;
					WStack_b0.canDamage = false;
					WStack_b0._33_7_ = 0;
					WStack_b0.origin.y = 0.0;
					WStack_b0.origin.z = 0.0;
					WStack_b0.sequence = 0;
					WStack_b0._18_2_ = 0;
					WStack_b0.origin.x = 0.0;
					WStack_b0.gun = 0x0;
					WStack_b0.data = pWVar2;
					func_0x026009b8(&WStack_b0);
					WStack_b0.gun = this;
					func_0x026009b8((ulong)&WStack_b0 | 8,this);
					WStack_b0.sequence = sequence;
					WStack_b0.origin.x = origin.x;
					WStack_b0.origin._4_8_ = origin._4_8_;
					WStack_b0.canDamage = canDamage;
					if (pWVar4 != null) {
						initialVelocity.z = fVar7 * fVar8;
						initialVelocity.y = fVar6 * fVar8;
						initialVelocity.x = fVar5 * fVar8;
						Wardraft_Weapons_Bullet.Launch(pWVar4,initialVelocity,lifetime,mask,&WStack_b0,method);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void FireTestBullet(GunData data, Vector3 origin, Vector3 direction, ushort sequence = 0)
	{
		UnityEngine_LayerMask_o mask;
		bool bVar1;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Weapons_Bullet_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float lifetime;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o initialVelocity;
		Wardraft_Weapons_ShotContext_o WStack_a0;

		fVar7 = direction.z;
		fVar5 = direction.y;
		fVar4 = direction.x;
		WStack_a0.canDamage = false;
		WStack_a0._33_7_ = 0;
		WStack_a0.gun = 0x0;
		WStack_a0.data = 0x0;
		WStack_a0.origin.y = 0.0;
		WStack_a0.origin.z = 0.0;
		WStack_a0.sequence = 0;
		WStack_a0._18_2_ = 0;
		WStack_a0.origin.x = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(data,null);
		if (!bVar1) {
			if (data == null) {
		LAB_026d6500:
				ThrowNullReferenceException();
			}
			pWVar3 = data.bulletPrefab;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (!bVar1) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar6 = SQRT(fVar7 * fVar7 + fVar4 * fVar4 + fVar5 * fVar5);
				if (fVar6 <= 1e-05) {
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar4 = (pUVar2.zeroVector).x;
					fVar5 = (pUVar2.zeroVector).y;
					fVar7 = (pUVar2.zeroVector).z;
				}
				else {
					fVar4 = fVar4 / fVar6;
					fVar5 = fVar5 / fVar6;
					fVar7 = fVar7 / fVar6;
				}
				pWVar3 = data.bulletPrefab;
				forward.y = fVar5;
				forward.x = fVar4;
				forward.z = fVar7;
				rotation = UnityEngine_Quaternion.LookRotation(forward);
				if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar3,origin,rotation,0x60, Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
				fVar6 = data.bulletSpeed;
				lifetime = data.bulletLifetime;
				mask.m_Mask = (data.bulletHitMask).m_Mask;
				WStack_a0.sequence = 0;
				WStack_a0._18_2_ = 0;
				WStack_a0.origin.x = 0.0;
				WStack_a0.gun = 0x0;
				WStack_a0.canDamage = false;
				WStack_a0._33_7_ = 0;
				WStack_a0.origin.y = 0.0;
				WStack_a0.origin.z = 0.0;
				WStack_a0.data = data;
				func_0x026009b8(&WStack_a0,data);
				WStack_a0.sequence = sequence;
				WStack_a0.origin.x = origin.x;
				WStack_a0.origin._4_8_ = origin._4_8_;
				WStack_a0.canDamage = true;
				if (pWVar3 == null) goto LAB_026d6500;
				initialVelocity.z = fVar7 * fVar6;
				initialVelocity.y = fVar5 * fVar6;
				initialVelocity.x = fVar4 * fVar6;
				Wardraft_Weapons_Bullet.Launch(pWVar3,initialVelocity,lifetime,mask,&WStack_a0,in_x3);
			}
		}
		return;
	}

	public void FireTestAimShot(ushort seed, ushort sequence = 0)
	{
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		Wardraft_Weapons_GunData_o *pWVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Weapons_GunRecoil_o *x;
		int iVar4;
		undefined8 unaff_x30;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		undefined8 unaff_d8;
		undefined8 unaff_d9;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UStack_50;
		undefined4 uStack_44;
		UnityEngine_Vector3_o UStack_40;
		uint uStack_34;

		method_01 = (ulong)seed;
		UStack_40.z = 0.0;
		UStack_40.x = 0.0;
		UStack_40.y = 0.0;
		UStack_50.z = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		x = this.recoil;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			Wardraft_Weapons_GunRecoil.ApplyStabilizedAim(this.recoil);
		}
		Wardraft_Weapons_Gun.GetAimRay(this,&UStack_40,&UStack_50,method);
		fVar8 = UStack_50.z;
		fVar6 = UStack_50.y;
		fVar5 = UStack_50.x;
		origin_00.y = UStack_40.y;
		origin_00.x = UStack_40.x;
		origin_00.z = UStack_40.z;
		origin.y = UStack_40.y;
		origin.x = UStack_40.x;
		origin.z = UStack_40.z;
		UVar9.y = UStack_50.y;
		UVar9.x = UStack_50.x;
		UVar9.z = UStack_50.z;
		UStack_50.x = (float)unaff_d9;
		UStack_50.y = (float)((ulong)unaff_d9 >> 0x20);
		UStack_50.z = (float)unaff_d8;
		uStack_44 = (undefined4)((ulong)unaff_d8 >> 0x20);
		UStack_40.x = (float)unaff_x30;
		UStack_40.y = (float)((ulong)unaff_x30 >> 0x20);
		pWVar2 = this.data;
		if (pWVar2 != null) {
			iVar4 = pWVar2.pelletsPerShot;
			if (iVar4 < 2) {
				iVar4 = 1;
			}
			else if (0.0 < pWVar2.pelletSpread) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar7 = SQRT(fVar8 * fVar8 + fVar5 * fVar5 + fVar6 * fVar6);
				if (fVar7 <= 1e-05) {
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar5 = (pUVar3.zeroVector).x;
					fVar6 = (pUVar3.zeroVector).y;
					fVar8 = (pUVar3.zeroVector).z;
				}
				else {
					fVar5 = fVar5 / fVar7;
					fVar6 = fVar6 / fVar7;
					fVar8 = fVar8 / fVar7;
				}
				forward.y = fVar6;
				forward.x = fVar5;
				forward.z = fVar8;
				rotation = UnityEngine_Quaternion.LookRotation(forward);
				uStack_34 = seed ^ 0x9e3779b9;
				method_00 = extraout_x1;
				while (this.data != null) {
					fVar5 = this.data.pelletSpread;
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_00;
					}
					UVar9 = Wardraft_Weapons_Gun.PelletDirection(&uStack_34,fVar5,method_00);
					UVar9 = UnityEngine_Quaternion.op_Multiply(rotation,UVar9);
					Wardraft_Weapons_Gun.SpawnBullet(this,origin_00,UVar9,true,sequence,method_01);
					iVar4 = iVar4 + -1;
					method_00 = extraout_x1_01;
					if (iVar4 == 0) {
						return;
					}
				}
				goto LAB_026d4e08;
			}
			do {
				Wardraft_Weapons_Gun.SpawnBullet(this,origin,UVar9,true,sequence,method_01);
				iVar4 = iVar4 + -1;
			} while (iVar4 != 0);
			return;
		}
		LAB_026d4e08:
		ThrowNullReferenceException();
	}

	private void OnSlidePulledBack()
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		System_Action_o *pSVar6;
		Wardraft_Weapons_GunData_o *data;
		Wardraft_Interaction_HandGrabber_o *pWVar7;
		Wardraft_Weapons_CasingEjector_o *x;
		Wardraft_Weapons_GunAudio_o *__this_00;
		UnityEngine_AudioClip_o *clip;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o holderVelocity;
		UnityEngine_Vector3_o velocity;

		data = this.data;
		if (data != null) {
			__this_00 = this.gunAudio;
			clip = data.slideBackSound;
			fVar8 = data.slideVolume;
			bVar3 = Wardraft_Weapons_Gun.get_RemoteSounds(this,method);
			if (__this_00 != null) {
				Wardraft_Weapons_GunAudio.PlayMechanical(__this_00,data,clip,fVar8,bVar3);
				if (this.slide != null) {
					pWVar7 = this.slide.hand;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pWVar7,null);
					if (bVar3) {
						if (((this.slide == null) || (this.data == null)) || (pWVar7 = this.slide.hand, pWVar7 == null)) goto LAB_026d680c;
						Wardraft_Interaction_HandGrabber.Haptic(pWVar7,this.data.rackHapticStrength,0.05);
					}
					if (this._IsAuthority_k__BackingField != false) {
						if (this.grabbable == null) goto LAB_026d680c;
						pWVar7 = this.grabbable._Holder_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar7,null);
						pMVar4 = extraout_x1_00;
						if (bVar3) {
							if ((this.grabbable == null) || (pWVar7 = this.grabbable._Holder_k__BackingField, pWVar7 == null)) goto LAB_026d680c;
							pUVar5 = (UnityEngine_Vector3_StaticFields *)&pWVar7._Velocity_k__BackingField;
							pUVar1 = &pWVar7._Velocity_k__BackingField;
							pUVar2 = &pWVar7._Velocity_k__BackingField;
						}
						else {
							pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
							pUVar1 = &pUVar5.zeroVector;
							pUVar2 = &pUVar5.zeroVector;
						}
						fVar8 = pUVar2.z;
						fVar9 = pUVar1.y;
						fVar10 = (pUVar5.zeroVector).x;
						if (this._HasRoundChambered_k__BackingField == false) {
							if (this._HasSpentInChamber_k__BackingField == false) {
								return;
							}
							this._HasSpentInChamber_k__BackingField = false;
							velocity.y = fVar9;
							velocity.x = fVar10;
							velocity.z = fVar8;
							Wardraft_Weapons_Gun.EjectSpentCase(this,velocity,pMVar4);
							pSVar6 = this.SpentEjected;
						}
						else {
							this._HasRoundChambered_k__BackingField = false;
							x = this.casingEjector;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar4 = 0x0;
							bVar3 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar3) {
								if (this.casingEjector == null) goto LAB_026d680c;
								holderVelocity.y = fVar9;
								holderVelocity.x = fVar10;
								holderVelocity.z = fVar8;
								Wardraft_Weapons_CasingEjector.EjectLive(this.casingEjector,this.data,holderVelocity,pMVar4);
							}
							pSVar6 = this.LiveRoundEjected;
						}
						if (pSVar6 != null) {
							(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
							return;
						}
					}
					return;
				}
			}
		}
		LAB_026d680c:
		ThrowNullReferenceException();
	}

	private void OnSlideReturnedForward()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_TubeMagazine_o *x;
		Wardraft_Weapons_MagazineWell_o *x_00;
		Wardraft_Weapons_Magazine_o *pWVar2;
		Wardraft_Weapons_GunData_o *data;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		Wardraft_Weapons_GunAudio_o *__this_00;
		UnityEngine_AudioClip_o *clip;
		float volume;

		data = this.data;
		if (data != null) {
			__this_00 = this.gunAudio;
			clip = data.slideForwardSound;
			volume = data.slideVolume;
			bVar1 = Wardraft_Weapons_Gun.get_RemoteSounds(this,method);
			if (__this_00 != null) {
				Wardraft_Weapons_GunAudio.PlayMechanical(__this_00,data,clip,volume,bVar1);
				if (this.grabbable != null) {
					pWVar3 = this.grabbable._Holder_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
					if (bVar1) {
						if (((this.grabbable == null) || (this.data == null)) || (pWVar3 = this.grabbable._Holder_k__BackingField, pWVar3 == null)) goto LAB_026d6924;
						Wardraft_Interaction_HandGrabber.Haptic(pWVar3,this.data.rackHapticStrength * 0.6,0.04);
					}
					if (this._IsAuthority_k__BackingField == false) {
						return;
					}
					if (this._HasRoundChambered_k__BackingField == false) {
						x = this.tube;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar1) {
							if (this.tube == null) goto LAB_026d5014;
							bVar1 = Wardraft_Weapons_TubeMagazine.TryTakeRound(this.tube);
							if (bVar1) {
								this._HasRoundChambered_k__BackingField = true;
								this._HasSpentInChamber_k__BackingField = false;
							}
						}
						else {
							x_00 = this.magazineWell;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Equality(x_00,null);
							if (!bVar1) {
								if (this.magazineWell == null) {
		LAB_026d5014:
									ThrowNullReferenceException();
								}
								pWVar2 = this.magazineWell._Current_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
								if (!bVar1) {
									if ((this.magazineWell == null) || (pWVar2 = this.magazineWell._Current_k__BackingField, pWVar2 == null)) goto LAB_026d5014;
									bVar1 = Wardraft_Weapons_Magazine.TryTakeRound(pWVar2);
									if (bVar1) {
										this._HasRoundChambered_k__BackingField = true;
									}
								}
							}
						}
					}
					return;
				}
			}
		}
		LAB_026d6924:
		ThrowNullReferenceException();
	}

	private void OnSelectorChanged(bool local)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		Wardraft_Loading_PlayerReady_c *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		Wardraft_Weapons_GunData_o *data;
		Wardraft_Weapons_GunAudio_o *__this_01;
		UnityEngine_AudioClip_o *clip;
		float fVar3;
		UnityEngine_XR_InputDevice_o UVar4;

		method_01 = (ulong)local;
		data = this.data;
		if (data != null) {
			__this_01 = this.gunAudio;
			clip = data.selectorSound;
			fVar3 = data.slideVolume;
			bVar1 = Wardraft_Weapons_Gun.get_RemoteSounds(this,method_01);
			if (__this_01 != null) {
				Wardraft_Weapons_GunAudio.PlayMechanical(__this_01,data,clip,fVar3 * 0.8,bVar1);
				if (!local) {
					return;
				}
				if (this.grabbable != null) {
					pWVar2 = this.grabbable._Holder_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
					if (!bVar1) {
						return;
					}
					if ((this.grabbable != null) && (pWVar2 = this.grabbable._Holder_k__BackingField, pWVar2 != null)) {
						method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
						if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
						if (bVar1) {
							if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
						}
						else {
							__this_00 = &pWVar2.device;
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (!bVar1) {
								UVar4 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(pWVar2.handNode);
								pWVar2.device = UVar4;
							}
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (bVar1) {
								UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,0.2,0.02);
							}
							pWVar2._HapticsSent_k__BackingField = pWVar2._HapticsSent_k__BackingField + 1;
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnShellLoaded(Magazine shell)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		Wardraft_Loading_PlayerReady_c *method_00;
		Wardraft_Weapons_Magazine_o *extraout_x1;
		Wardraft_Weapons_GunData_o *data;
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		Wardraft_Weapons_GunAudio_o *__this_01;
		UnityEngine_AudioClip_o *clip;
		float fVar3;
		UnityEngine_XR_InputDevice_o UVar4;

		data = this.data;
		if (data != null) {
			__this_01 = this.gunAudio;
			clip = data.shellInsertSound;
			fVar3 = data.magVolume;
			bVar1 = Wardraft_Weapons_Gun.get_RemoteSounds(this,shell);
			if (__this_01 != null) {
				Wardraft_Weapons_GunAudio.PlayMechanical(__this_01,data,clip,fVar3,bVar1);
				if (this.grabbable != null) {
					pWVar2 = this.grabbable._Holder_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
					if (!bVar1) {
						return;
					}
					if (((this.grabbable != null) && (this.data != null)) && (pWVar2 = this.grabbable._Holder_k__BackingField, pWVar2 != null)) {
						fVar3 = this.data.magInHapticStrength;
						method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
						if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
						if (bVar1) {
							if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
						}
						else {
							__this_00 = &pWVar2.device;
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (!bVar1) {
								UVar4 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(pWVar2.handNode);
								pWVar2.device = UVar4;
							}
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (bVar1) {
								UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,fVar3 * 0.7,0.04);
							}
							pWVar2._HapticsSent_k__BackingField = pWVar2._HapticsSent_k__BackingField + 1;
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnTubeChanged()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *data;
		int iVar2;
		Wardraft_Weapons_TubeMagazine_o *pWVar3;

		if (this._IsAuthority_k__BackingField == false) {
			pWVar3 = this.tube;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (bVar1) {
				if (this.tube == null) goto LAB_026d6c24;
				if (this.lastTubeRounds < this.tube._Rounds_k__BackingField) {
					data = this.data;
					if ((data == null) || (this.gunAudio == null)) goto LAB_026d6c24;
					Wardraft_Weapons_GunAudio.PlayMechanical(this.gunAudio,data,data.shellInsertSound,data.magVolume,true);
				}
			}
		}
		pWVar3 = this.tube;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if (this.tube == null) {
		LAB_026d6c24:
				ThrowNullReferenceException();
			}
			iVar2 = this.tube._Rounds_k__BackingField;
		}
		else {
			iVar2 = 0;
		}
		this.lastTubeRounds = iVar2;
		return;
	}

	public void DebugSetChambered(bool chambered)
	{
		this._HasRoundChambered_k__BackingField = chambered;
		if (chambered) {
			this._HasSpentInChamber_k__BackingField = false;
		}
		return;
	}

	private void OnMagInserted(Magazine mag)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		Wardraft_Loading_PlayerReady_c *method_00;
		Wardraft_Weapons_Magazine_o *extraout_x1;
		MethodInfo *method_01;
		Wardraft_Weapons_MagazineWell_o *x;
		Wardraft_Weapons_GunData_o *data;
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		Wardraft_Weapons_GunAudio_o *__this_01;
		UnityEngine_AudioClip_o *clip;
		float fVar3;
		UnityEngine_XR_InputDevice_o UVar4;

		x = this.magazineWell;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,mag);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.magazineWell == null) goto LAB_026d6d6c;
			if (this.magazineWell.rockIn != false) {
				return;
			}
		}
		data = this.data;
		if (data != null) {
			__this_01 = this.gunAudio;
			clip = data.magInSound;
			fVar3 = data.magVolume;
			bVar1 = Wardraft_Weapons_Gun.get_RemoteSounds(this,method_01);
			if (__this_01 != null) {
				Wardraft_Weapons_GunAudio.PlayMechanical(__this_01,data,clip,fVar3,bVar1);
				if (this.grabbable != null) {
					pWVar2 = this.grabbable._Holder_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
					if (!bVar1) {
						return;
					}
					if (((this.grabbable != null) && (this.data != null)) && (pWVar2 = this.grabbable._Holder_k__BackingField, pWVar2 != null)) {
						fVar3 = this.data.magInHapticStrength;
						method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
						if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
						if (bVar1) {
							if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
						}
						else {
							__this_00 = &pWVar2.device;
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (!bVar1) {
								UVar4 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(pWVar2.handNode);
								pWVar2.device = UVar4;
							}
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (bVar1) {
								UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,fVar3,0.05);
							}
							pWVar2._HapticsSent_k__BackingField = pWVar2._HapticsSent_k__BackingField + 1;
						}
						return;
					}
				}
			}
		}
		LAB_026d6d6c:
		ThrowNullReferenceException();
	}

	private void OnMagSeated(Magazine mag)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		Wardraft_Loading_PlayerReady_c *method_00;
		Wardraft_Weapons_Magazine_o *extraout_x1;
		Wardraft_Weapons_GunData_o *data;
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		Wardraft_Weapons_GunAudio_o *__this_01;
		UnityEngine_AudioClip_o *clip;
		float fVar3;
		UnityEngine_XR_InputDevice_o UVar4;

		data = this.data;
		if (data != null) {
			__this_01 = this.gunAudio;
			clip = data.magInSound;
			fVar3 = data.magVolume;
			bVar1 = Wardraft_Weapons_Gun.get_RemoteSounds(this,mag);
			if (__this_01 != null) {
				Wardraft_Weapons_GunAudio.PlayMechanical(__this_01,data,clip,fVar3,bVar1);
				if (this.grabbable != null) {
					pWVar2 = this.grabbable._Holder_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
					if (!bVar1) {
						return;
					}
					if (((this.grabbable != null) && (this.data != null)) && (pWVar2 = this.grabbable._Holder_k__BackingField, pWVar2 != null)) {
						fVar3 = this.data.magInHapticStrength;
						method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
						if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
						if (bVar1) {
							if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
						}
						else {
							__this_00 = &pWVar2.device;
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (!bVar1) {
								UVar4 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(pWVar2.handNode);
								pWVar2.device = UVar4;
							}
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (bVar1) {
								UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,fVar3,0.05);
							}
							pWVar2._HapticsSent_k__BackingField = pWVar2._HapticsSent_k__BackingField + 1;
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnMagEjected(Magazine mag)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		Wardraft_Loading_PlayerReady_c *method_00;
		Wardraft_Weapons_Magazine_o *extraout_x1;
		Wardraft_Weapons_GunData_o *data;
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		Wardraft_Weapons_GunAudio_o *__this_01;
		UnityEngine_AudioClip_o *clip;
		float fVar3;
		UnityEngine_XR_InputDevice_o UVar4;

		data = this.data;
		if (data != null) {
			__this_01 = this.gunAudio;
			clip = data.magOutSound;
			fVar3 = data.magVolume;
			bVar1 = Wardraft_Weapons_Gun.get_RemoteSounds(this,mag);
			if (__this_01 != null) {
				Wardraft_Weapons_GunAudio.PlayMechanical(__this_01,data,clip,fVar3,bVar1);
				if (this.grabbable != null) {
					pWVar2 = this.grabbable._Holder_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
					if (!bVar1) {
						return;
					}
					if (((this.grabbable != null) && (this.data != null)) && (pWVar2 = this.grabbable._Holder_k__BackingField, pWVar2 != null)) {
						fVar3 = this.data.magOutHapticStrength;
						method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
						if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
						if (bVar1) {
							if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
						}
						else {
							__this_00 = &pWVar2.device;
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (!bVar1) {
								UVar4 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(pWVar2.handNode);
								pWVar2.device = UVar4;
							}
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (bVar1) {
								UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,fVar3,0.04);
							}
							pWVar2._HapticsSent_k__BackingField = pWVar2._HapticsSent_k__BackingField + 1;
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void ChamberFromMagazine()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_TubeMagazine_o *x;
		Wardraft_Weapons_MagazineWell_o *x_00;
		Wardraft_Weapons_Magazine_o *pWVar2;

		if (this._HasRoundChambered_k__BackingField == false) {
			x = this.tube;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.tube == null) goto LAB_026d5014;
				bVar1 = Wardraft_Weapons_TubeMagazine.TryTakeRound(this.tube);
				if (bVar1) {
					this._HasRoundChambered_k__BackingField = true;
					this._HasSpentInChamber_k__BackingField = false;
				}
			}
			else {
				x_00 = this.magazineWell;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x_00,null);
				if (!bVar1) {
					if (this.magazineWell == null) {
		LAB_026d5014:
						ThrowNullReferenceException();
					}
					pWVar2 = this.magazineWell._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
					if (!bVar1) {
						if ((this.magazineWell == null) || (pWVar2 = this.magazineWell._Current_k__BackingField, pWVar2 == null)) goto LAB_026d5014;
						bVar1 = Wardraft_Weapons_Magazine.TryTakeRound(pWVar2);
						if (bVar1) {
							this._HasRoundChambered_k__BackingField = true;
						}
					}
				}
			}
		}
		return;
	}

	public void .ctor()
	{
		Wardraft_Weapons_SightEye_EyePick_o *__this_00;
		MethodInfo *extraout_x1;

		this._IsAuthority_k__BackingField = true;
		__this_00 =  func_0x02600c80(Wardraft_Weapons_SightEye_EyePick_TypeInfo,method);
		Wardraft_Weapons_SightEye_EyePick.ctor(__this_00);
		this.EyePick = __this_00;
		func_0x026009b8(&this.EyePick,__this_00);
		this._OpticKind_k__BackingField = 1;
		this.lastRealShotAt = -99.0;
		this.netWarnAt = -99.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Weapons_Gun.NetSelfHeal = true;
		return;
	}
}

