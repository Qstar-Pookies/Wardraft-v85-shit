// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum Revolver.Chamber // TypeDefIndex: 143
{
	// Fields
	public byte value__; // 0x0
	public const Revolver.Chamber Empty = 0;
	public const Revolver.Chamber Loaded = 1;
	public const Revolver.Chamber Spent = 2;
}

// Namespace: Wardraft.Weapons
[DefaultMember("Item")]
public class Revolver : MonoBehaviour // TypeDefIndex: 144
{
	// Fields
	public const int Chambers = 6;
	[SerializeField]
	private Gun gun; // 0x20
	[Tooltip("Crane (yoke) + cylinder: swings out about its own local Z axis (pivot = the crane hinge).")]
	[SerializeField]
	private Transform crane; // 0x28
	[Tooltip("Swing-out angle (deg) about the crane's Z axis (sign = side: + = toward the gun's left for this model).")]
	[SerializeField]
	private float openAngle; // 0x30
	[SerializeField]
	private float swingSpeed; // 0x34
	[Tooltip("The cylinder (turns about its own local Z axis, pivot = its centre).")]
	[SerializeField]
	private Transform cylinder; // 0x38
	[SerializeField]
	[Tooltip("Degrees per chamber step (sign = turning direction).")]
	private float chamberStep; // 0x40
	[SerializeField]
	[Tooltip("Visible round + spent case of each chamber (children of the cylinder), index = chamber.")]
	private GameObject[] liveRounds; // 0x48
	[SerializeField]
	private GameObject[] spentCases; // 0x50
	[Tooltip("The rear mouth of each chamber (children of the cylinder): rounds brought here go in.")]
	[SerializeField]
	private Transform[] mouths; // 0x58
	[SerializeField]
	private MagazineType acceptedType; // 0x60
	[SerializeField]
	private float loadDistance; // 0x68
	[SerializeField]
	private float loadDuration; // 0x6C
	[Tooltip("Optional hammer: cocks back with the trigger, falls on the shot.")]
	[SerializeField]
	private Transform hammer; // 0x70
	[SerializeField]
	private float hammerCockAngle; // 0x78
	[Tooltip("Gun roll speed (rad/s) about the barrel, the way the cylinder swings out, that throws it shut.")]
	[SerializeField]
	[Header("Gestures")]
	private float flickCloseSpeed; // 0x7C
	[Tooltip("Other hand speed (m/s) across the open cylinder that spins it.")]
	[SerializeField]
	private float spinHandSpeed; // 0x80
	[SerializeField]
	private float spinReach; // 0x84
	[Tooltip("Muzzle-up tilt (dot with world up) that dumps the spent cases.")]
	[SerializeField]
	private float dumpTilt; // 0x88
	[SerializeField]
	[Header("Sounds")]
	private AudioClip openSound; // 0x90
	[SerializeField]
	private AudioClip closeSound; // 0x98
	[SerializeField]
	private AudioClip spinClick; // 0xA0
	[SerializeField]
	private AudioClip insertSound; // 0xA8
	[SerializeField]
	private AudioClip dumpSound; // 0xB0
	[Range(0, 1)]
	[SerializeField]
	private float volume; // 0xB8
	private readonly Revolver.Chamber[] chambers; // 0xC0
	[CompilerGenerated]
	private int <Current>k__BackingField; // 0xC8
	[CompilerGenerated]
	private bool <IsOpen>k__BackingField; // 0xCC
	[CompilerGenerated]
	private Action StateChanged; // 0xD0
	[CompilerGenerated]
	private Action<Magazine> RoundLoaded; // 0xD8
	[CompilerGenerated]
	private Action Spun; // 0xE0
	public Func<Magazine, bool> ConsumeRound; // 0xE8
	private Grabbable grabbable; // 0xF0
	private GunAudio gunAudio; // 0xF8
	private float craneAngle; // 0x100
	private float cylAngle; // 0x104
	private float spinSpeed; // 0x108
	private int spinTarget; // 0x10C
	private float spinClickAcc; // 0x110
	private Magazine loading; // 0x118
	private int loadingChamber; // 0x120
	private float loadTimer; // 0x124
	private Vector3 loadStartPos; // 0x128
	private Quaternion loadStartRot; // 0x134
	private Quaternion craneRest; // 0x144
	private Quaternion cylRest; // 0x154
	private Quaternion hammerRest; // 0x164
	private float hammerFall; // 0x174
	private Quaternion lastGunRot; // 0x178
	private bool hasLastRot; // 0x188

	// Properties
	public int Current { get; set; }
	public bool IsOpen { get; set; }
	public bool Spinning { get; }
	public Revolver.Chamber Item { get; }
	public MagazineType AcceptedType { get; }
	public int LoadedCount { get; }
	public bool LocalControl { get; }

	// Methods

	[CompilerGenerated]
	public int get_Current()
	{
		return this._Current_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Current(int value)
	{
		this._Current_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_IsOpen()
	{
		return this._IsOpen_k__BackingField;
	}

	[CompilerGenerated]
	private void set_IsOpen(bool value)
	{
		this._IsOpen_k__BackingField = value;
		return;
	}

	public bool get_Spinning()
	{
		return 0.0 < this.spinSpeed;
	}

	public Revolver.Chamber get_Item(int i)
	{
		uint uVar1;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar2;

		pWVar2 = this.chambers;
		uVar1 = (int)(char)((char)i + ((char)((ulong)((long)i * 0x2aaaaaab) >> 0x20) - (char)((long)i * 0x2aaaaaab >> 0x3f)) * -6 + '\x06') % 6;
		if ((uVar1 & 0xff) < (uint)pWVar2.Length) {
			return pWVar2[(byte)uVar1];
		}
		ThrowIndexOutOfRangeException();
	}

	public MagazineType get_AcceptedType()
	{
		return this.acceptedType;
	}

	public int get_LoadedCount()
	{
		uint uVar1;
		int iVar2;
		ulong uVar3;
		long lVar4;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar5;
		byte *pbVar6;

		pWVar5 = this.chambers;
		uVar1 = (uint)pWVar5.Length;
		uVar3 = (ulong)uVar1;
		if ((long)(uVar3 << 0x20) < 1) {
			iVar2 = 0;
		}
		else {
			iVar2 = 0;
			lVar4 = (long)(int)uVar1;
			pbVar6 = pWVar5.m_Items;
			do {
				lVar4 = lVar4 + -1;
				uVar3 = uVar3 - 1;
				if (*pbVar6 == 1) {
					iVar2 = iVar2 + 1;
				}
				pbVar6 = pbVar6 + 1;
			} while (lVar4 != 0);
		}
		return iVar2;
	}

	[CompilerGenerated]
	public void add_StateChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.StateChanged;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.StateChanged,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_StateChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.StateChanged;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.StateChanged,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_RoundLoaded(Action<Magazine> value)
	{
		System_Action_Magazine__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Magazine__o *pSVar5;
		System_Action_Magazine__o *a;

		a = this.RoundLoaded;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Magazine>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Magazine>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.RoundLoaded,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_RoundLoaded(Action<Magazine> value)
	{
		System_Action_Magazine__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Magazine__o *pSVar5;
		System_Action_Magazine__o *source;

		source = this.RoundLoaded;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Magazine>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Magazine>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.RoundLoaded,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_Spun(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.Spun;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.Spun,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_Spun(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.Spun;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.Spun,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	public bool get_LocalControl()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_Gun_o *x;

		x = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			bVar1 = true;
		}
		else {
			bVar1 = this.gun._IsAuthority_k__BackingField != false;
		}
		return bVar1;
	}

	private void Awake()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Interaction_Grabbable_o *pWVar3;
		Wardraft_Weapons_GunAudio_o *pWVar4;
		MethodInfo *extraout_x1;
		UnityEngine_GameObject_array *pUVar5;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Object_o *pUVar8;
		Wardraft_Weapons_Gun_o *pWVar9;
		ulong uVar10;
		UnityEngine_Quaternion_o UVar11;

		pWVar9 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar9,null);
		if (bVar2) {
			pWVar9 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Gun>__);
			this.gun = pWVar9;
			func_0x026009b8(&this.gun,pWVar9);
		}
		pWVar3 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		this.grabbable = pWVar3;
		func_0x026009b8();
		pWVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<GunAudio>__);
		this.gunAudio = pWVar4;
		func_0x026009b8(&this.gunAudio,pWVar4);
		pUVar7 = this.crane;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar2) {
			if (this.crane == null) goto LAB_028c8a8c;
			UVar11 = UnityEngine_Transform.get_localRotation(this.crane);
			(this.craneRest).x = UVar11.x;
			(this.craneRest).y = UVar11.y;
			(this.craneRest).z = UVar11.z;
			(this.craneRest).w = UVar11.w;
		}
		pUVar7 = this.cylinder;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar2) {
			if (this.cylinder == null) goto LAB_028c8a8c;
			UVar11 = UnityEngine_Transform.get_localRotation(this.cylinder);
			(this.cylRest).x = UVar11.x;
			(this.cylRest).y = UVar11.y;
			(this.cylRest).z = UVar11.z;
			(this.cylRest).w = UVar11.w;
		}
		pUVar7 = this.hammer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar2) {
			if (this.hammer == null) {
		LAB_028c8a8c:
				ThrowNullReferenceException();
			}
			UVar11 = UnityEngine_Transform.get_localRotation(this.hammer);
			(this.hammerRest).x = UVar11.x;
			(this.hammerRest).y = UVar11.y;
			(this.hammerRest).z = UVar11.z;
			(this.hammerRest).w = UVar11.w;
		}
		uVar10 = 0;
		do {
			pUVar5 = this.liveRounds;
			if (pUVar5 == null) goto LAB_028c8c10;
			uVar1 = (uint)pUVar5.Length;
			if ((long)uVar10 < (long)(int)uVar1) {
				if (uVar1 <= uVar10) goto LAB_028c8c14;
				pUVar8 = pUVar5[uVar10];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
				if (bVar2) {
					pUVar5 = this.liveRounds;
					if (pUVar5 == null) goto LAB_028c8c10;
					if ((uint)pUVar5.Length <= uVar10) goto LAB_028c8c14;
					pWVar6 = this.chambers;
					if (pWVar6 == null) goto LAB_028c8c10;
					if ((uint)pWVar6.Length <= uVar10) goto LAB_028c8c14;
					if (pUVar5[uVar10] == null) goto LAB_028c8c10;
					UnityEngine_GameObject.SetActive(pUVar5[uVar10],pWVar6[uVar10] == 1);
				}
			}
			pUVar5 = this.spentCases;
			if (pUVar5 == null) goto LAB_028c8c10;
			uVar1 = (uint)pUVar5.Length;
			if ((long)uVar10 < (long)(int)uVar1) {
				if (uVar1 <= uVar10) goto LAB_028c8c14;
				pUVar8 = pUVar5[uVar10];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
				if (bVar2) {
					pUVar5 = this.spentCases;
					if (pUVar5 == null) {
		LAB_028c8c10:
						ThrowNullReferenceException();
					}
					if ((uint)pUVar5.Length <= uVar10) {
		LAB_028c8c14:
						ThrowIndexOutOfRangeException();
					}
					pWVar6 = this.chambers;
					if (pWVar6 == null) goto LAB_028c8c10;
					if ((uint)pWVar6.Length <= uVar10) goto LAB_028c8c14;
					if (pUVar5[uVar10] == null) goto LAB_028c8c10;
					UnityEngine_GameObject.SetActive(pUVar5[uVar10],pWVar6[uVar10] == 2);
				}
			}
			uVar10 = uVar10 + 1;
			if (uVar10 == 6) {
				return;
			}
		} while( true );
	}

	public void ToggleOpen()
	{
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		System_Action_o *pSVar1;

		if (this._IsOpen_k__BackingField == false) {
			if (this._IsOpen_k__BackingField == false) {
				this._IsOpen_k__BackingField = true;
				Wardraft_Weapons_Revolver.Play(this,this.openSound,false,in_x3);
				Wardraft_Weapons_Revolver.Haptic(this,0.35,0.04,method_01);
				pSVar1 = this.StateChanged;
				if (pSVar1 != null) {
					(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
					return;
				}
			}
			return;
		}
		if (this._IsOpen_k__BackingField != false) {
			this._IsOpen_k__BackingField = false;
			this.spinSpeed = 0.0;
			Wardraft_Weapons_Revolver.Play(this,this.closeSound,false,in_x3);
			Wardraft_Weapons_Revolver.Haptic(this,0.5,0.05,method_00);
			pSVar1 = this.StateChanged;
			if (pSVar1 != null) {
				(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
				return;
			}
		}
		return;
	}

	public void Open(bool local)
	{
		MethodInfo *method_00;
		MethodInfo *in_x3;
		System_Action_o *pSVar1;

		if (this._IsOpen_k__BackingField == false) {
			this._IsOpen_k__BackingField = true;
			Wardraft_Weapons_Revolver.Play(this,this.openSound,(bool)(~local & 1),in_x3);
			if ((~local & 1U) == 0) {
				Wardraft_Weapons_Revolver.Haptic(this,0.35,0.04,method_00);
				pSVar1 = this.StateChanged;
				if (pSVar1 != null) {
					(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
					return;
				}
			}
		}
		return;
	}

	public void Close(bool local)
	{
		MethodInfo *method_00;
		MethodInfo *in_x3;
		System_Action_o *pSVar1;

		if (this._IsOpen_k__BackingField != false) {
			this._IsOpen_k__BackingField = false;
			this.spinSpeed = 0.0;
			Wardraft_Weapons_Revolver.Play(this,this.closeSound,(bool)(~local & 1),in_x3);
			if ((~local & 1U) == 0) {
				Wardraft_Weapons_Revolver.Haptic(this,0.5,0.05,method_00);
				pSVar1 = this.StateChanged;
				if (pSVar1 != null) {
					(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
					return;
				}
			}
		}
		return;
	}

	public bool PullTrigger(out bool loaded)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar3;
		System_Action_o *pSVar4;

		*loaded = false;
		bVar2 = false;
		if (this._IsOpen_k__BackingField == false) {
			if (0.0 < this.spinSpeed) {
				bVar2 = false;
			}
			else {
				pWVar3 = this.chambers;
				uVar1 = (this._Current_k__BackingField + 1) % 6;
				this._Current_k__BackingField = uVar1;
				bVar2 = pWVar3[(int)uVar1] == 1;
				*loaded = bVar2;
				if (!bVar2) {
					this.hammerFall = 1.0;
				}
				pSVar4 = this.StateChanged;
				if (pSVar4 != null) {
					(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
				}
				bVar2 = true;
			}
		}
		return bVar2;
	}

	public void MarkFired()
	{
		Wardraft_Weapons_Revolver_Chamber_array *pWVar1;
		System_Action_o *pSVar2;

		pWVar1 = this.chambers;
		if ((uint)this._Current_k__BackingField < (uint)pWVar1.Length) {
			pWVar1[this._Current_k__BackingField] = 2;
			this.hammerFall = 1.0;
			Wardraft_Weapons_Revolver.RefreshRounds(this,method);
			pSVar2 = this.StateChanged;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
				return;
			}
			return;
		}
		ThrowIndexOutOfRangeException();
	}

	public ushort PackState()
	{
		byte *pbVar1;
		uint uVar2;
		uint uVar3;
		ulong uVar4;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar5;

		pWVar5 = this.chambers;
		uVar3 = 0;
		uVar4 = 0;
		uVar2 = 0;
		do {
			pbVar1 = pWVar5.m_Items + uVar4;
			uVar4 = uVar4 + 1;
			uVar2 = (*pbVar1 & 3) << (ulong)(uVar3 & 0x1f) | uVar2;
			uVar3 = uVar3 + 2;
		} while (uVar4 != 6);
		return (ushort)((this._Current_k__BackingField & 7U) << 0xc) | (ushort)uVar2 | (ushort)this._IsOpen_k__BackingField << 0xf;
	}

	public void ApplyState(ushort v, bool effects)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		MethodInfo *extraout_x1;
		UnityEngine_AudioClip_o *clip;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		UnityEngine_GameObject_array *pUVar6;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar7;
		ulong uVar8;
		uint uVar9;
		long lVar10;
		byte *pbVar11;
		UnityEngine_Object_o *pUVar12;
		float fVar13;

		iVar2 = Wardraft_Weapons_Revolver.get_LoadedCount(this,(ulong)v);
		pWVar7 = this.chambers;
		if (pWVar7 != null) {
			uVar9 = (uint)pWVar7.Length;
			uVar8 = (ulong)uVar9;
			if ((long)(uVar8 << 0x20) < 1) {
				iVar4 = 0;
			}
			else {
				iVar4 = 0;
				lVar10 = (long)(int)uVar9;
				pbVar11 = pWVar7.m_Items;
				do {
					if (uVar8 == 0) goto LAB_028c924c;
					lVar10 = lVar10 + -1;
					uVar8 = uVar8 - 1;
					if (*pbVar11 == 2) {
						iVar4 = iVar4 + 1;
					}
					pbVar11 = pbVar11 + 1;
				} while (lVar10 != 0);
			}
			uVar9 = 0;
			uVar8 = 0;
			do {
				if ((uint)pWVar7.Length <= uVar8) goto LAB_028c924c;
				pWVar7[uVar8] = (byte)(v >> (ulong)(uVar9 & 0x1f)) & 3;
				if (uVar8 == 5) {
					bVar1 = this._IsOpen_k__BackingField;
					uVar9 = v >> 0xc & 7;
					if (4 < uVar9) {
						uVar9 = 5;
					}
					this._Current_k__BackingField = uVar9;
					pMVar5 = extraout_x1;
					if ((ushort)bVar1 == v >> 0xf) {
						if (effects) {
		LAB_028c9168:
							iVar3 = Wardraft_Weapons_Revolver.get_LoadedCount(this,pMVar5);
							pMVar5 = extraout_x1_00;
							if (iVar2 < iVar3) {
								Wardraft_Weapons_Revolver.Play(this,this.insertSound,true,method);
								pMVar5 = extraout_x1_01;
							}
						}
					}
					else {
						if ((short)v < 0) {
							if (bVar1 == 0) {
								clip = this.openSound;
								this._IsOpen_k__BackingField = true;
								goto LAB_028c9198;
							}
						}
						else if (bVar1 != false) {
							clip = this.closeSound;
							this._IsOpen_k__BackingField = false;
							this.spinSpeed = 0.0;
		LAB_028c9198:
							Wardraft_Weapons_Revolver.Play(this,clip,true,method);
							pMVar5 = extraout_x1_02;
						}
						if (effects) goto LAB_028c9168;
						fVar13 = 0.0;
						if ((short)v < 0) {
							fVar13 = this.openAngle;
						}
						this.craneAngle = fVar13;
					}
					pWVar7 = this.chambers;
					if (pWVar7 != null) {
						uVar9 = (uint)pWVar7.Length;
						uVar8 = (ulong)uVar9;
						if (0 < (long)(uVar8 << 0x20)) {
							iVar3 = 0;
							lVar10 = (long)(int)uVar9;
							pbVar11 = pWVar7.m_Items;
							goto LAB_028c91dc;
						}
						iVar3 = 0;
						goto LAB_028c9200;
					}
					break;
				}
				pWVar7 = this.chambers;
				uVar8 = uVar8 + 1;
				uVar9 = uVar9 + 2;
			} while (pWVar7 != null);
		}
		ThrowNullReferenceException();
		while( true ) {
			lVar10 = lVar10 + -1;
			uVar8 = uVar8 - 1;
			if (*pbVar11 == 2) {
				iVar3 = iVar3 + 1;
			}
			pbVar11 = pbVar11 + 1;
			if (lVar10 == 0) break;
		LAB_028c91dc:
			if (uVar8 == 0) {
		LAB_028c924c:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_028c9200:
		if (((iVar3 < iVar4) && (effects)) && (iVar4 = Wardraft_Weapons_Revolver.get_LoadedCount(this,pMVar5), iVar4 == iVar2)) {
			Wardraft_Weapons_Revolver.Play(this,this.dumpSound,true,method);
		}
		if (-1 < this.spinTarget) {
			this.spinSpeed = 0.0;
		}
		uVar8 = 0;
		do {
			pUVar6 = this.liveRounds;
			if (pUVar6 == null) goto LAB_028c8c10;
			uVar9 = (uint)pUVar6.Length;
			if ((long)uVar8 < (long)(int)uVar9) {
				if (uVar9 <= uVar8) goto LAB_028c8c14;
				pUVar12 = pUVar6[uVar8];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar1) {
					pUVar6 = this.liveRounds;
					if (pUVar6 == null) goto LAB_028c8c10;
					if ((uint)pUVar6.Length <= uVar8) goto LAB_028c8c14;
					pWVar7 = this.chambers;
					if (pWVar7 == null) goto LAB_028c8c10;
					if ((uint)pWVar7.Length <= uVar8) goto LAB_028c8c14;
					if (pUVar6[uVar8] == null) goto LAB_028c8c10;
					UnityEngine_GameObject.SetActive(pUVar6[uVar8],pWVar7[uVar8] == 1);
				}
			}
			pUVar6 = this.spentCases;
			if (pUVar6 == null) goto LAB_028c8c10;
			uVar9 = (uint)pUVar6.Length;
			if ((long)uVar8 < (long)(int)uVar9) {
				if (uVar9 <= uVar8) goto LAB_028c8c14;
				pUVar12 = pUVar6[uVar8];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar12,null);
				if (bVar1) {
					pUVar6 = this.spentCases;
					if (pUVar6 == null) {
		LAB_028c8c10:
						ThrowNullReferenceException();
					}
					if ((uint)pUVar6.Length <= uVar8) {
		LAB_028c8c14:
						ThrowIndexOutOfRangeException();
					}
					pWVar7 = this.chambers;
					if (pWVar7 == null) goto LAB_028c8c10;
					if ((uint)pWVar7.Length <= uVar8) goto LAB_028c8c14;
					if (pUVar6[uVar8] == null) goto LAB_028c8c10;
					UnityEngine_GameObject.SetActive(pUVar6[uVar8],pWVar7[uVar8] == 2);
				}
			}
			uVar8 = uVar8 + 1;
			if (uVar8 == 6) {
				return;
			}
		} while( true );
	}

	public void PlayRemoteSpin()
	{
		this.spinSpeed = 1400.0;
		this.spinTarget = -1;
		return;
	}

	public void SetAll(Revolver.Chamber c)
	{
		ulong uVar1;
		ulong uVar2;
		System_Action_o *pSVar3;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar4;

		uVar2 = 0;
		while( true ) {
			pWVar4 = this.chambers;
			if ((uint)pWVar4.Length <= uVar2) break;
			uVar1 = uVar2 + 1;
			pWVar4[uVar2] = c;
			uVar2 = uVar1;
			if (uVar1 == 6) {
				Wardraft_Weapons_Revolver.RefreshRounds(this,(ulong)c);
				pSVar3 = this.StateChanged;
				if (pSVar3 != null) {
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
					return;
				}
				return;
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public void SetChamber(int i, Revolver.Chamber c)
	{
		uint uVar1;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar2;
		System_Action_o *pSVar3;

		pWVar2 = this.chambers;
		uVar1 = (int)(char)((char)i + ((char)((ulong)((long)i * 0x2aaaaaab) >> 0x20) - (char)((long)i * 0x2aaaaaab >> 0x3f)) * -6 + '\x06') % 6;
		if ((uVar1 & 0xff) < (uint)pWVar2.Length) {
			pWVar2[(byte)uVar1] = c;
			Wardraft_Weapons_Revolver.RefreshRounds(this,(ulong)(uint)i);
			pSVar3 = this.StateChanged;
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
				return;
			}
			return;
		}
		ThrowIndexOutOfRangeException();
	}

	public void SetCurrent(int i)
	{
		int iVar1;
		System_Action_o *pSVar2;

		iVar1 = i % 6 + 6;
		pSVar2 = this.StateChanged;
		this._Current_k__BackingField = iVar1 + ((int)(char)iVar1 / 6) * -6 & 0xff;
		if (pSVar2 != null) {
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			return;
		}
		return;
	}

	private void Update()
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Weapons_Magazine_o *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar6;
		MethodInfo *in_x3;
		System_Action_o *pSVar7;
		Wardraft_Interaction_Grabbable_o *x;
		Wardraft_Interaction_HandGrabber_o *hand;
		UnityEngine_AudioClip_o *clip;
		Wardraft_Weapons_Gun_o *x_00;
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
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o euler;

		x = this.grabbable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		hand = 0x0;
		if (bVar3) {
			if (this.grabbable == null) goto LAB_028c9560;
			hand = this.grabbable._Holder_k__BackingField;
		}
		bVar3 = Wardraft_Weapons_Revolver.get_LocalControl(this,method_00);
		if (bVar3) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar6 = 0x0;
			bVar3 = UnityEngine_Object.op_Inequality(hand,null);
			if (bVar3) {
				if (this.grabbable == null) goto LAB_028c9560;
				if ((this.grabbable._IsStowed_k__BackingField == false) && (this._IsOpen_k__BackingField != false)) {
					Wardraft_Weapons_Revolver.DetectFlickClose(this,hand,pMVar6);
					Wardraft_Weapons_Revolver.DetectSpin(this,hand,pMVar6);
					Wardraft_Weapons_Revolver.DetectDump(this,hand,pMVar6);
					if (this._IsOpen_k__BackingField != false) {
						pWVar5 = this.loading;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar6 = 0x0;
						bVar3 = UnityEngine_Object.op_Equality(pWVar5,null);
						if ((bVar3) && (this.spinSpeed <= 0.0)) {
							Wardraft_Weapons_Revolver.FindRoundToLoad(this,hand,pMVar6);
						}
					}
				}
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(hand,null);
		this.hasLastRot = bVar3;
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 == null) {
		LAB_028c9560:
			ThrowNullReferenceException();
		}
		UVar17 = UnityEngine_Transform.get_rotation(pUVar4);
		pWVar5 = this.loading;
		(this.lastGunRot).x = UVar17.x;
		(this.lastGunRot).y = UVar17.y;
		(this.lastGunRot).z = UVar17.z;
		(this.lastGunRot).w = UVar17.w;
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			Wardraft_Weapons_Revolver.AnimateLoad(this,method_01);
		}
		fVar8 = UnityEngine_Time.get_deltaTime();
		if (this._IsOpen_k__BackingField == false) {
			fVar9 = 0.0;
		}
		else {
			fVar9 = this.openAngle;
		}
		fVar11 = this.craneAngle;
		pUVar4 = this.crane;
		fVar12 = fVar8 * this.swingSpeed;
		fVar10 = fVar12;
		if (fVar9 - fVar11 < 0.0) {
			fVar10 = -(fVar8 * this.swingSpeed);
		}
		fVar10 = fVar11 + fVar10;
		if (ABS(fVar9 - fVar11) <= fVar12) {
			fVar10 = fVar9;
		}
		this.craneAngle = fVar10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
		pMVar6 = extraout_x1_00;
		if (bVar3) {
			pUVar4 = this.crane;
			fVar14 = (this.craneRest).x;
			fVar15 = (this.craneRest).y;
			fVar13 = (this.craneRest).z;
			fVar16 = (this.craneRest).w;
			auVar1._4_8_ = 0;
			auVar1._0_4_ = this.craneAngle * 0.017453292;
			UVar17 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x40));
			fVar12 = UVar17.w;
			fVar11 = UVar17.z;
			fVar10 = UVar17.y;
			fVar9 = UVar17.x;
			if (pUVar4 == null) goto LAB_028caca0;
			UVar17.w = ((fVar16 * fVar12 - fVar14 * fVar9) - fVar15 * fVar10) - fVar13 * fVar11;
			UVar17.z = (fVar14 * fVar10 + fVar16 * fVar11 + fVar13 * fVar12) - fVar15 * fVar9;
			UVar17.y = (fVar13 * fVar9 + fVar16 * fVar10 + fVar15 * fVar12) - fVar14 * fVar11;
			UVar17.x = (fVar15 * fVar11 + fVar16 * fVar9 + fVar14 * fVar12) - fVar13 * fVar10;
			UnityEngine_Transform.set_localRotation(pUVar4,UVar17);
			pMVar6 = extraout_x1_01;
		}
		fVar9 = this.spinSpeed;
		if (fVar9 <= 0.0) {
			fVar10 = this.cylAngle;
			fVar9 = this.chamberStep * (float)this._Current_k__BackingField;
			fVar11 = fVar9 - fVar10;
			fVar11 = fVar11 + (float)(int)(fVar11 / 360.0) * -360.0;
			if (fVar11 < 0.0) {
				fVar11 = 0.0;
			}
			fVar12 = fVar11 + -360.0;
			if (fVar11 <= 180.0) {
				fVar12 = fVar11;
			}
			fVar11 = fVar8 * 720.0;
			if ((fVar12 <= -(fVar8 * 720.0)) || (fVar11 <= fVar12)) {
				fVar12 = fVar10 + fVar12;
				fVar9 = fVar11;
				if (fVar12 - fVar10 < 0.0) {
					fVar9 = -(fVar8 * 720.0);
				}
				fVar9 = fVar10 + fVar9;
				if (ABS(fVar12 - fVar10) <= fVar11) {
					fVar9 = fVar12;
				}
			}
			this.cylAngle = fVar9;
		}
		else {
			fVar11 = fVar8 * fVar9 + this.spinClickAcc;
			fVar10 = fVar8 * fVar9;
			if (this.chamberStep < 0.0) {
				fVar10 = -(fVar8 * fVar9);
			}
			this.cylAngle = this.cylAngle + fVar10;
			this.spinClickAcc = fVar11;
			if (60.0 <= fVar11) {
				clip = this.spinClick;
				this.spinClickAcc = fVar11 + -60.0;
				bVar3 = Wardraft_Weapons_Revolver.get_LocalControl(this,pMVar6);
				Wardraft_Weapons_Revolver.Play(this,clip,(bool)(~bVar3 & 1),in_x3);
				fVar9 = this.spinSpeed;
				pMVar6 = extraout_x1_02;
			}
			fVar9 = fVar9 + fVar8 * -1400.0;
			if (fVar9 <= 0.0) {
				fVar9 = 0.0;
			}
			this.spinSpeed = fVar9;
			if (((fVar9 < 120.0) && (this.spinSpeed = 0.0, -1 < this.spinTarget)) && (bVar3 = Wardraft_Weapons_Revolver.get_LocalControl(this,pMVar6), bVar3)) {
				pSVar7 = this.StateChanged;
				this._Current_k__BackingField = this.spinTarget;
				if (pSVar7 != null) {
					(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pSVar7.method);
				}
			}
		}
		pUVar4 = this.cylinder;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar3) {
			pUVar4 = this.cylinder;
			fVar14 = (this.cylRest).x;
			fVar15 = (this.cylRest).y;
			fVar13 = (this.cylRest).z;
			fVar16 = (this.cylRest).w;
			auVar2._4_8_ = 0;
			auVar2._0_4_ = this.cylAngle * 0.017453292;
			UVar17 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x40));
			fVar12 = UVar17.w;
			fVar11 = UVar17.z;
			fVar10 = UVar17.y;
			fVar9 = UVar17.x;
			if (pUVar4 == null) goto LAB_028caca0;
			value.w = ((fVar16 * fVar12 - fVar14 * fVar9) - fVar15 * fVar10) - fVar13 * fVar11;
			value.z = (fVar14 * fVar10 + fVar16 * fVar11 + fVar13 * fVar12) - fVar15 * fVar9;
			value.y = (fVar13 * fVar9 + fVar16 * fVar10 + fVar15 * fVar12) - fVar14 * fVar11;
			value.x = (fVar15 * fVar11 + fVar16 * fVar9 + fVar14 * fVar12) - fVar13 * fVar10;
			UnityEngine_Transform.set_localRotation(pUVar4,value);
		}
		pUVar4 = this.hammer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar3) {
			return;
		}
		x_00 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
		if (!bVar3) {
			return;
		}
		fVar11 = this.hammerFall;
		fVar9 = 0.0;
		fVar10 = fVar8 * 8.0;
		if (0.0 - fVar11 < 0.0) {
			fVar10 = -(fVar8 * 8.0);
		}
		fVar10 = fVar11 + fVar10;
		if (ABS(0.0 - fVar11) <= fVar8 * 8.0) {
			fVar10 = 0.0;
		}
		this.hammerFall = fVar10;
		if (this._IsOpen_k__BackingField == false) {
			if (this.gun == null) goto LAB_028caca0;
			fVar8 = this.gun._TriggerPull_k__BackingField / 0.9;
			fVar9 = fVar8;
			if (1.0 < fVar8) {
				fVar9 = 1.0;
			}
			if (fVar8 < 0.0) {
				fVar9 = 0.0;
			}
			fVar9 = (1.0 - fVar10) * fVar9;
		}
		pUVar4 = this.hammer;
		euler.x = fVar9 * this.hammerCockAngle * 0.017453292;
		euler.y = 0.0;
		euler.z = 0.0;
		UnityEngine_Quaternion.Internal_FromEulerRad(euler);
		if (pUVar4 != null) {
			if (pcRam0000000005e1b358 == (code *)0x0) {
				pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b358)(pUVar4,&stack0xffffffffffffffd0);
			return;
		}
		LAB_028caca0:
		ThrowNullReferenceException();
	}

	private void DetectFlickClose(HandGrabber hand)
	{
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		System_Action_o *pSVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		if (hand != null) {
			fVar3 = (hand._AngularVelocity_k__BackingField).x;
			fVar4 = (hand._AngularVelocity_k__BackingField).y;
			fVar2 = (hand._AngularVelocity_k__BackingField).z;
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 != null) {
				UVar5 = UnityEngine_Transform.get_forward(__this_00);
				fVar2 = fVar2 * UVar5.z + fVar3 * UVar5.x + fVar4 * UVar5.y;
				if (this.openAngle < 0.0) {
					fVar2 = -fVar2;
				}
				if ((this.flickCloseSpeed <= fVar2) && (ABS(this.openAngle) * 0.8 <= this.craneAngle)) {
					if (this._IsOpen_k__BackingField != false) {
						this._IsOpen_k__BackingField = false;
						this.spinSpeed = 0.0;
						Wardraft_Weapons_Revolver.Play(this,this.closeSound,false,in_x3);
						Wardraft_Weapons_Revolver.Haptic(this,0.5,0.05,method_00);
						pSVar1 = this.StateChanged;
						if (pSVar1 != null) {
							(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
							return;
						}
					}
					return;
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void DetectSpin(HandGrabber gunHand)
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		Il2CppObject *__this_00;
		bool bVar3;
		System_Collections_Generic_List_HandGrabber__o *__this_01;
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
		MethodInfo *pMVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Transform_o *pUVar6;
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
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		pUVar6 = this.cylinder;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
		if ((bVar3) || (0.0 < this.spinSpeed)) {
			return;
		}
		if (this.cylinder != null) {
			UVar22 = UnityEngine_Transform.get_position(this.cylinder);
			if (this.cylinder != null) {
				UVar23 = UnityEngine_Transform.get_forward(this.cylinder);
				fVar13 = UVar23.z;
				fVar11 = UVar23.y;
				fVar7 = UVar23.x;
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 = Wardraft_Interaction_HandGrabber.All;
				if (__this_01 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,__this_01,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
					fVar8 = fVar13 * fVar13 + fVar7 * fVar7 + fVar11 * fVar11;
					SStack_c0._index = SStack_d8._index;
					SStack_c0._version = SStack_d8._version;
					SStack_c0._list = SStack_d8._list;
					SStack_c0._current = SStack_d8._current;
					do {
						do {
							do {
								do {
									do {
										bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
										__this_00 = SStack_c0._current;
										if (!bVar3) goto LAB_028c9bb8;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
									} while (bVar3);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(__this_00,gunHand);
								} while (bVar3);
							} while (*(Wardraft_Interaction_IHandInteractable_o **)((long)__this_00 + 0x38) != null);
							pUVar6 = UnityEngine_Component.get_transform(__this_00);
							UVar23 = UnityEngine_Transform.get_position(pUVar6);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar20 = UVar23.x - UVar22.x;
							fVar21 = UVar23.y - UVar22.y;
							fVar14 = UVar23.z - UVar22.z;
						} while (this.spinReach < SQRT(fVar14 * fVar14 + fVar20 * fVar20 + fVar21 * fVar21));
						fVar17 = (((long)__this_00 + 0x5c)).x;
						fVar18 = (((long)__this_00 + 0x5c)).y;
						fVar9 = (((long)__this_00 + 0x5c)).z;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(gunHand,null);
						pMVar4 = extraout_x1;
						if (bVar3) {
							pUVar5 = (UnityEngine_Vector3_StaticFields *)&gunHand._Velocity_k__BackingField;
							pUVar1 = &gunHand._Velocity_k__BackingField;
							pUVar2 = &gunHand._Velocity_k__BackingField;
						}
						else {
							pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
							pUVar1 = &pUVar5.zeroVector;
							pUVar2 = &pUVar5.zeroVector;
						}
						fVar19 = pUVar2.z;
						fVar15 = pUVar1.y;
						fVar16 = (pUVar5.zeroVector).x;
						fVar10 = UnityEngine_Mathf.Epsilon;
						if (fVar10 <= fVar8) {
							fVar12 = fVar13 * fVar14 + fVar7 * fVar20 + fVar11 * fVar21;
							fVar20 = fVar20 - (fVar7 * fVar12) / fVar8;
							fVar21 = fVar21 - (fVar11 * fVar12) / fVar8;
							fVar14 = fVar14 - (fVar13 * fVar12) / fVar8;
						}
						fVar17 = fVar17 - fVar16;
						fVar18 = fVar18 - fVar15;
						fVar9 = fVar9 - fVar19;
						if (fVar10 <= fVar8) {
							fVar15 = fVar13 * fVar9 + fVar11 * fVar18 + fVar7 * fVar17;
							fVar17 = fVar17 - (fVar7 * fVar15) / fVar8;
							fVar18 = fVar18 - (fVar11 * fVar15) / fVar8;
							fVar9 = fVar9 - (fVar13 * fVar15) / fVar8;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_03;
						}
						fVar15 = SQRT(fVar14 * fVar14 + fVar20 * fVar20 + fVar21 * fVar21);
						if (fVar15 <= 1e-05) {
							pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar20 = (pUVar5.zeroVector).x;
							fVar21 = (pUVar5.zeroVector).y;
							fVar14 = (pUVar5.zeroVector).z;
						}
						else {
							fVar20 = fVar20 / fVar15;
							fVar21 = fVar21 / fVar15;
							fVar14 = fVar14 / fVar15;
						}
						fVar15 = fVar14 * fVar14 + fVar20 * fVar20 + fVar21 * fVar21;
						if (UnityEngine_Mathf.Epsilon <= fVar15) {
							fVar16 = fVar9 * fVar14 + fVar17 * fVar20 + fVar18 * fVar21;
							fVar17 = fVar17 - (fVar20 * fVar16) / fVar15;
							fVar18 = fVar18 - (fVar21 * fVar16) / fVar15;
							fVar9 = fVar9 - (fVar14 * fVar16) / fVar15;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_07;
						}
						fVar14 = SQRT(fVar17 * fVar17 + fVar18 * fVar18 + fVar9 * fVar9);
					} while (fVar14 < this.spinHandSpeed);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_09;
					}
					fVar14 = fVar14 * 900.0;
					if (fVar14 < 900.0) {
						fVar14 = 900.0;
					}
					Wardraft_Weapons_Revolver.StartSpin(this,fVar14,pMVar4);
					Wardraft_Interaction_HandGrabber.Haptic(__this_00,0.3,0.05);
		LAB_028c9bb8:
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void StartSpin(float speed)
	{
		int iVar1;
		System_Action_o *pSVar2;

		this.spinSpeed = speed;
		iVar1 = UnityEngine_Random.Range(0,6);
		pSVar2 = this.Spun;
		this.spinTarget = iVar1;
		if (pSVar2 != null) {
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			return;
		}
		return;
	}

	private void DetectDump(HandGrabber hand)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Weapons_CasingEjector_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar2;
		ulong uVar3;
		System_Action_o *pSVar4;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar5;
		Wardraft_Weapons_Gun_o *x;
		int iVar6;
		UnityEngine_Vector3_o UVar7;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 == null) {
		LAB_028c9ee4:
			ThrowNullReferenceException();
		}
		UVar7 = UnityEngine_Transform.get_forward(__this_00);
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		if (this.dumpTilt <= UVar7.z * (pUVar2.upVector).z + UVar7.x * (pUVar2.upVector).x + UVar7.y * (pUVar2.upVector).y) {
			uVar3 = 0;
			iVar6 = 0;
			do {
				pWVar5 = this.chambers;
				if (pWVar5 == null) goto LAB_028c9ee4;
				if (pWVar5[uVar3] == 2) {
					iVar6 = iVar6 + 1;
					pWVar5[uVar3] = 0;
				}
				uVar3 = uVar3 + 1;
			} while (uVar3 != 6);
			if (iVar6 != 0) {
				__this_01 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<CasingEjector>__);
				if (0 < iVar6) {
					do {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
						if (!bVar1) break;
						x = this.gun;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (!bVar1) break;
						if (((this.gun == null) || (hand == null)) || (__this_01 == null)) goto LAB_028c9ee4;
						Wardraft_Weapons_CasingEjector.EjectSpent(__this_01,this.gun.data,hand._Velocity_k__BackingField);
						iVar6 = iVar6 + -1;
					} while (iVar6 != 0);
				}
				Wardraft_Weapons_Revolver.Play(this,this.dumpSound,false,in_x3);
				Wardraft_Weapons_Revolver.RefreshRounds(this,method_00);
				pSVar4 = this.StateChanged;
				if (pSVar4 != null) {
					(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
					return;
				}
			}
		}
		return;
	}

	private void FindRoundToLoad(HandGrabber gunHand)
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		Wardraft_Weapons_Magazine_o *__this_00;
		System_Collections_Generic_List_Magazine__c *pSVar6;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar7;
		UnityEngine_Transform_array *pUVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Weapons_Magazine_o *x;
		System_Collections_Generic_List_Magazine__o *pSVar11;
		int iVar12;
		UnityEngine_Object_o *x_00;
		Wardraft_Weapons_MagazineWell_o *x_01;
		Wardraft_Interaction_HandGrabber_o *pWVar13;
		UnityEngine_Transform_o *pUVar14;
		UnityEngine_Object_o *y;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Quaternion_o UVar21;
		uint uStack_94;

		fVar18 = this.loadDistance;
		if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Weapons_Magazine_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 = Wardraft_Weapons_Magazine.all;
		if (pSVar11 == null) {
		LAB_028ca3d4:
			ThrowNullReferenceException();
		}
		uStack_94 = 0xffffffff;
		x = 0x0;
		iVar12 = 0;
		do {
			pSVar6 = pSVar11.klass;
			uVar1._0_1_ = (pSVar6._2).rank;
			uVar1._1_1_ = (pSVar6._2).minimumAlignment;
			uVar9 = (ulong)uVar1;
			if (uVar9 != 0) {
				piVar10 = &((pSVar6._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<Magazine>_TypeInfo) {
						pVVar5 = &(pSVar6.vtable)._0_Equals + *piVar10;
						goto LAB_028ca03c;
					}
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar11, System_Collections_Generic_IReadOnlyCollection<Magazine>_TypeInfo,0);
		LAB_028ca03c:
			iVar4 = (*pVVar5.methodPtr)(pSVar11,pVVar5.method);
			if (iVar4 <= iVar12) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					if ((x == null) || (x._Grabbable_k__BackingField == null)) goto LAB_028ca3d4;
					pWVar13 = x._Grabbable_k__BackingField._Holder_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pWVar13,null);
					if (bVar3) {
						if (pWVar13 == null) goto LAB_028ca3d4;
						Wardraft_Interaction_HandGrabber.Haptic(pWVar13,0.25,0.03);
					}
					pUVar8 = this.mouths;
					if (pUVar8 == null) goto LAB_028ca3d4;
					if ((uint)pUVar8.Length <= uStack_94) {
		LAB_028ca3d8:
						ThrowIndexOutOfRangeException();
					}
					if (x._Grabbable_k__BackingField == null) goto LAB_028ca3d4;
					Wardraft_Interaction_Grabbable.AttachTo(x._Grabbable_k__BackingField,pUVar8[(int)uStack_94],true);
					this.loading = x;
					func_0x026009b8(&this.loading,x);
					this.loadingChamber = uStack_94;
					this.loadTimer = 0.0;
					pUVar14 = UnityEngine_Component.get_transform(x);
					if (pUVar14 == null) goto LAB_028ca3d4;
					UVar19 = UnityEngine_Transform.get_localPosition(pUVar14);
					(this.loadStartPos).x = UVar19.x;
					(this.loadStartPos).y = UVar19.y;
					(this.loadStartPos).z = UVar19.z;
					pUVar14 = UnityEngine_Component.get_transform(x);
					if (pUVar14 == null) goto LAB_028ca3d4;
					UVar21 = UnityEngine_Transform.get_localRotation(pUVar14);
					(this.loadStartRot).x = UVar21.x;
					(this.loadStartRot).y = UVar21.y;
					(this.loadStartRot).z = UVar21.z;
					(this.loadStartRot).w = UVar21.w;
				}
				return;
			}
			pSVar6 = pSVar11.klass;
			uVar2._0_1_ = (pSVar6._2).rank;
			uVar2._1_1_ = (pSVar6._2).minimumAlignment;
			uVar9 = (ulong)uVar2;
			if (uVar9 != 0) {
				piVar10 = &((pSVar6._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<Magazine>_TypeInfo) {
						pVVar5 = &(pSVar6.vtable)._0_Equals + *piVar10;
						goto LAB_028ca09c;
					}
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar11,System_Collections_Generic_IReadOnlyList<Magazine>_TypeInfo,0);
		LAB_028ca09c:
			__this_00 = (*pVVar5.methodPtr)(pSVar11,iVar12,pVVar5.method);
			if (__this_00 == null) goto LAB_028ca3d4;
			x_00 = __this_00.type;
			y = this.acceptedType;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_00,y);
			if (!bVar3) {
				x_01 = __this_00._InsertedInto_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
				if ((!bVar3) && (bVar3 = Wardraft_Weapons_Magazine.get_IsEmpty(__this_00), !bVar3)) {
					if (__this_00._Grabbable_k__BackingField == null) goto LAB_028ca3d4;
					bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00._Grabbable_k__BackingField);
					if (bVar3) {
						if (__this_00._Grabbable_k__BackingField == null) goto LAB_028ca3d4;
						pWVar13 = __this_00._Grabbable_k__BackingField._Holder_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pWVar13,gunHand);
						if (!bVar3) {
							uVar9 = 0;
							do {
								pWVar7 = this.chambers;
								if (pWVar7 == null) goto LAB_028ca3d4;
								if ((uint)pWVar7.Length <= uVar9) goto LAB_028ca3d8;
								if (pWVar7[uVar9] == 0) {
									pUVar8 = this.mouths;
									if (pUVar8 == null) goto LAB_028ca3d4;
									if ((uint)pUVar8.Length <= uVar9) goto LAB_028ca3d8;
									pUVar14 = pUVar8[uVar9];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(pUVar14,null);
									if (!bVar3) {
										pUVar14 = UnityEngine_Component.get_transform(__this_00);
										if (pUVar14 == null) goto LAB_028ca3d4;
										UVar19 = UnityEngine_Transform.get_position(pUVar14);
										pUVar8 = this.mouths;
										if (pUVar8 == null) goto LAB_028ca3d4;
										if ((uint)pUVar8.Length <= uVar9) goto LAB_028ca3d8;
										if (pUVar8[uVar9] == null) goto LAB_028ca3d4;
										UVar20 = UnityEngine_Transform.get_position(pUVar8[uVar9]);
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar15 = UVar19.x - UVar20.x;
										fVar16 = UVar19.y - UVar20.y;
										fVar17 = UVar19.z - UVar20.z;
										fVar15 = SQRT(fVar17 * fVar17 + fVar15 * fVar15 + fVar16 * fVar16);
										if (fVar15 <= fVar18) {
											uStack_94 = (uint)uVar9;
											x = __this_00;
											fVar18 = fVar15;
										}
									}
								}
								uVar9 = uVar9 + 1;
							} while (uVar9 != 6);
						}
					}
				}
			}
			iVar12 = iVar12 + 1;
		} while( true );
	}

	private void AnimateLoad()
	{
		Wardraft_Weapons_Magazine_o **ppWVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		ulong uVar4;
		UnityEngine_GameObject_o *pUVar5;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar6;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar7;
		System_Action_Magazine__o *pSVar8;
		System_Action_o *pSVar9;
		System_Func_Magazine__bool__o *pSVar10;
		Wardraft_Weapons_Magazine_o *pWVar11;
		float fVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar18;

		fVar15 = this.loadTimer;
		fVar12 = UnityEngine_Time.get_deltaTime();
		fVar15 = fVar15 + fVar12;
		this.loadTimer = fVar15;
		fVar12 = 1.0;
		if (0.0 < this.loadDuration) {
			fVar15 = fVar15 / this.loadDuration;
			fVar12 = 0.0;
			if ((0.0 <= fVar15) && (fVar12 = fVar15, 1.0 < fVar15)) {
				fVar12 = 1.0;
			}
		}
		pWVar11 = this.loading;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
		if (bVar2) {
			return;
		}
		ppWVar1 = &this.loading;
		if (*ppWVar1 != null) {
			pUVar3 = UnityEngine_Component.get_transform(*ppWVar1);
			uVar16 = (this.loadStartPos).x;
			uVar17 = (this.loadStartPos).y;
			fVar15 = (this.loadStartPos).z;
			if (pUVar3 != null) {
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar13 = (pUVar6.forwardVector).x;
				uVar14 = (pUVar6.forwardVector).y;
				value.z = fVar15 + fVar12 * ((pUVar6.forwardVector).z * 0.02 - fVar15);
				value.x = (float)uVar16 + ((float)uVar13 * 0.02 - (float)uVar16) * fVar12;
				value.y = (float)uVar17 + ((float)uVar14 * 0.02 - (float)uVar17) * fVar12;
				UnityEngine_Transform.set_localPosition(pUVar3,value);
				if (*ppWVar1 != null) {
					pUVar3 = UnityEngine_Component.get_transform(*ppWVar1);
					UVar18 = this.loadStartRot;
					UVar18 = UnityEngine_Quaternion.Slerp(UVar18,UnityEngine_Quaternion. identityQuaternion,fVar12);
					if (pUVar3 != null) {
						UnityEngine_Transform.set_localRotation(pUVar3,UVar18);
						if (fVar12 < 1.0) {
							return;
						}
						pWVar11 = *ppWVar1;
						*ppWVar1 = 0x0;
						func_0x026009b8(ppWVar1,0);
						if (pWVar11 != null) {
							Wardraft_Weapons_Magazine.SetRounds(pWVar11,0);
							pWVar7 = this.chambers;
							if (pWVar7 != null) {
								pWVar7[this.loadingChamber] = 1;
								Wardraft_Weapons_Revolver.Play(this,this.insertSound,false,in_x3);
								Wardraft_Weapons_Revolver.RefreshRounds(this,method_00);
								pSVar8 = this.RoundLoaded;
								if (pSVar8 != null) {
									(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pWVar11,pSVar8.method);
								}
								pSVar9 = this.StateChanged;
								if (pSVar9 != null) {
									(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,pSVar9.method);
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pWVar11,null);
								if (!bVar2) {
									return;
								}
								pSVar10 = this.ConsumeRound;
								if ((pSVar10 != null) && (uVar4 = (*(code *)pSVar10.invoke_impl) (pSVar10.method_code,pWVar11,pSVar10.method), (uVar4 & 1) != 0)) {
									return;
								}
								pUVar5 = UnityEngine_Component.get_gameObject(pWVar11);
								if (pUVar5 != null) {
									UnityEngine_GameObject.SetActive(pUVar5,false);
									pUVar5 = UnityEngine_Component.get_gameObject(pWVar11);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pcRam0000000005e1af70 == (code *)0x0) {
										pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
									}
									(*pcRam0000000005e1af70)(0,pUVar5);
									return;
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void AnimateVisuals()
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		System_Action_o *pSVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_AudioClip_o *clip;
		Wardraft_Weapons_Gun_o *x;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o UVar15;
		UnityEngine_Quaternion_o value;

		fVar6 = UnityEngine_Time.get_deltaTime();
		if (this._IsOpen_k__BackingField == false) {
			fVar7 = 0.0;
		}
		else {
			fVar7 = this.openAngle;
		}
		fVar9 = this.craneAngle;
		pUVar5 = this.crane;
		fVar10 = fVar6 * this.swingSpeed;
		fVar8 = fVar10;
		if (fVar7 - fVar9 < 0.0) {
			fVar8 = -(fVar6 * this.swingSpeed);
		}
		fVar8 = fVar9 + fVar8;
		if (ABS(fVar7 - fVar9) <= fVar10) {
			fVar8 = fVar7;
		}
		this.craneAngle = fVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
		method_00 = extraout_x1;
		if (bVar3) {
			pUVar5 = this.crane;
			fVar12 = (this.craneRest).x;
			fVar13 = (this.craneRest).y;
			fVar11 = (this.craneRest).z;
			fVar14 = (this.craneRest).w;
			auVar1._4_8_ = 0;
			auVar1._0_4_ = this.craneAngle * 0.017453292;
			UVar15 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x40));
			fVar10 = UVar15.w;
			fVar9 = UVar15.z;
			fVar8 = UVar15.y;
			fVar7 = UVar15.x;
			if (pUVar5 == null) goto LAB_028caca0;
			UVar15.w = ((fVar14 * fVar10 - fVar12 * fVar7) - fVar13 * fVar8) - fVar11 * fVar9;
			UVar15.z = (fVar12 * fVar8 + fVar14 * fVar9 + fVar11 * fVar10) - fVar13 * fVar7;
			UVar15.y = (fVar11 * fVar7 + fVar14 * fVar8 + fVar13 * fVar10) - fVar12 * fVar9;
			UVar15.x = (fVar13 * fVar9 + fVar14 * fVar7 + fVar12 * fVar10) - fVar11 * fVar8;
			UnityEngine_Transform.set_localRotation(pUVar5,UVar15);
			method_00 = extraout_x1_00;
		}
		fVar7 = this.spinSpeed;
		if (fVar7 <= 0.0) {
			fVar8 = this.cylAngle;
			fVar7 = this.chamberStep * (float)this._Current_k__BackingField;
			fVar9 = fVar7 - fVar8;
			fVar9 = fVar9 + (float)(int)(fVar9 / 360.0) * -360.0;
			if (fVar9 < 0.0) {
				fVar9 = 0.0;
			}
			fVar10 = fVar9 + -360.0;
			if (fVar9 <= 180.0) {
				fVar10 = fVar9;
			}
			fVar9 = fVar6 * 720.0;
			if ((fVar10 <= -(fVar6 * 720.0)) || (fVar9 <= fVar10)) {
				fVar10 = fVar8 + fVar10;
				fVar7 = fVar9;
				if (fVar10 - fVar8 < 0.0) {
					fVar7 = -(fVar6 * 720.0);
				}
				fVar7 = fVar8 + fVar7;
				if (ABS(fVar10 - fVar8) <= fVar9) {
					fVar7 = fVar10;
				}
			}
			this.cylAngle = fVar7;
		}
		else {
			fVar9 = fVar6 * fVar7 + this.spinClickAcc;
			fVar8 = fVar6 * fVar7;
			if (this.chamberStep < 0.0) {
				fVar8 = -(fVar6 * fVar7);
			}
			this.cylAngle = this.cylAngle + fVar8;
			this.spinClickAcc = fVar9;
			if (60.0 <= fVar9) {
				clip = this.spinClick;
				this.spinClickAcc = fVar9 + -60.0;
				bVar3 = Wardraft_Weapons_Revolver.get_LocalControl(this,method_00);
				Wardraft_Weapons_Revolver.Play(this,clip,(bool)(~bVar3 & 1),in_x3);
				fVar7 = this.spinSpeed;
				method_00 = extraout_x1_01;
			}
			fVar7 = fVar7 + fVar6 * -1400.0;
			if (fVar7 <= 0.0) {
				fVar7 = 0.0;
			}
			this.spinSpeed = fVar7;
			if (((fVar7 < 120.0) && (this.spinSpeed = 0.0, -1 < this.spinTarget)) && (bVar3 = Wardraft_Weapons_Revolver.get_LocalControl(this,method_00), bVar3)) {
				pSVar4 = this.StateChanged;
				this._Current_k__BackingField = this.spinTarget;
				if (pSVar4 != null) {
					(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
				}
			}
		}
		pUVar5 = this.cylinder;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar3) {
			pUVar5 = this.cylinder;
			fVar12 = (this.cylRest).x;
			fVar13 = (this.cylRest).y;
			fVar11 = (this.cylRest).z;
			fVar14 = (this.cylRest).w;
			auVar2._4_8_ = 0;
			auVar2._0_4_ = this.cylAngle * 0.017453292;
			UVar15 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x40));
			fVar10 = UVar15.w;
			fVar9 = UVar15.z;
			fVar8 = UVar15.y;
			fVar7 = UVar15.x;
			if (pUVar5 == null) goto LAB_028caca0;
			value.w = ((fVar14 * fVar10 - fVar12 * fVar7) - fVar13 * fVar8) - fVar11 * fVar9;
			value.z = (fVar12 * fVar8 + fVar14 * fVar9 + fVar11 * fVar10) - fVar13 * fVar7;
			value.y = (fVar11 * fVar7 + fVar14 * fVar8 + fVar13 * fVar10) - fVar12 * fVar9;
			value.x = (fVar13 * fVar9 + fVar14 * fVar7 + fVar12 * fVar10) - fVar11 * fVar8;
			UnityEngine_Transform.set_localRotation(pUVar5,value);
		}
		pUVar5 = this.hammer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (!bVar3) {
			return;
		}
		x = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar3) {
			return;
		}
		fVar9 = this.hammerFall;
		fVar7 = 0.0;
		fVar8 = fVar6 * 8.0;
		if (0.0 - fVar9 < 0.0) {
			fVar8 = -(fVar6 * 8.0);
		}
		fVar8 = fVar9 + fVar8;
		if (ABS(0.0 - fVar9) <= fVar6 * 8.0) {
			fVar8 = 0.0;
		}
		this.hammerFall = fVar8;
		if (this._IsOpen_k__BackingField == false) {
			if (this.gun == null) goto LAB_028caca0;
			fVar6 = this.gun._TriggerPull_k__BackingField / 0.9;
			fVar7 = fVar6;
			if (1.0 < fVar6) {
				fVar7 = 1.0;
			}
			if (fVar6 < 0.0) {
				fVar7 = 0.0;
			}
			fVar7 = (1.0 - fVar8) * fVar7;
		}
		pUVar5 = this.hammer;
		euler.x = fVar7 * this.hammerCockAngle * 0.017453292;
		euler.y = 0.0;
		euler.z = 0.0;
		UnityEngine_Quaternion.Internal_FromEulerRad(euler);
		if (pUVar5 != null) {
			if (pcRam0000000005e1b358 == (code *)0x0) {
				pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b358)(pUVar5,&stack0xffffffffffffffd0);
			return;
		}
		LAB_028caca0:
		ThrowNullReferenceException();
	}

	private void RefreshRounds()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_array *pUVar3;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar4;
		UnityEngine_Object_o *pUVar5;
		ulong uVar6;

		uVar6 = 0;
		do {
			pUVar3 = this.liveRounds;
			if (pUVar3 == null) goto LAB_028c8c10;
			uVar1 = (uint)pUVar3.Length;
			if ((long)uVar6 < (long)(int)uVar1) {
				if (uVar1 <= uVar6) goto LAB_028c8c14;
				pUVar5 = pUVar3[uVar6];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar2) {
					pUVar3 = this.liveRounds;
					if (pUVar3 == null) goto LAB_028c8c10;
					if ((uint)pUVar3.Length <= uVar6) goto LAB_028c8c14;
					pWVar4 = this.chambers;
					if (pWVar4 == null) goto LAB_028c8c10;
					if ((uint)pWVar4.Length <= uVar6) goto LAB_028c8c14;
					if (pUVar3[uVar6] == null) goto LAB_028c8c10;
					UnityEngine_GameObject.SetActive(pUVar3[uVar6],pWVar4[uVar6] == 1);
				}
			}
			pUVar3 = this.spentCases;
			if (pUVar3 == null) goto LAB_028c8c10;
			uVar1 = (uint)pUVar3.Length;
			if ((long)uVar6 < (long)(int)uVar1) {
				if (uVar1 <= uVar6) goto LAB_028c8c14;
				pUVar5 = pUVar3[uVar6];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar2) {
					pUVar3 = this.spentCases;
					if (pUVar3 == null) {
		LAB_028c8c10:
						ThrowNullReferenceException();
					}
					if ((uint)pUVar3.Length <= uVar6) {
		LAB_028c8c14:
						ThrowIndexOutOfRangeException();
					}
					pWVar4 = this.chambers;
					if (pWVar4 == null) goto LAB_028c8c10;
					if ((uint)pWVar4.Length <= uVar6) goto LAB_028c8c14;
					if (pUVar3[uVar6] == null) goto LAB_028c8c10;
					UnityEngine_GameObject.SetActive(pUVar3[uVar6],pWVar4[uVar6] == 2);
				}
			}
			uVar6 = uVar6 + 1;
			if (uVar6 == 6) {
				return;
			}
		} while( true );
	}

	private void Play(AudioClip clip, bool remote)
	{
		bool bVar1;
		UnityEngine_AudioSource_o *__this_00;
		Wardraft_Weapons_GunData_o *data;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Weapons_GunAudio_o *pWVar2;
		Wardraft_Weapons_Gun_o *x;
		float fVar3;
		float fVar4;
		float fStack_44;

		method_01 = (ulong)remote;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(clip,null);
		if (!bVar1) {
			pWVar2 = this.gunAudio;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (!bVar1) {
				x = this.gun;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if ((this.gun != null) && (pWVar2 = this.gunAudio, pWVar2 != null)) {
						fVar4 = this.volume;
						data = this.gun.data;
						fStack_44 = 0.0;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar1 = UnityEngine_Object.op_Equality(clip,null);
						if (!bVar1) {
							Wardraft_Weapons_GunAudio.Configure(pWVar2,data,method_00);
							__this_00 = Wardraft_Weapons_GunAudio.Mechanical(pWVar2,remote,&fStack_44,method_01);
							fVar3 = UnityEngine_Random.Range(-0.03,0.03);
							UnityEngine_AudioSource.set_pitch(__this_00,fVar3 + 1.0);
							Wardraft_Weapons_GunAudio.WakeOneShot(pWVar2,__this_00,clip,method_01);
							UnityEngine_AudioSource.PlayOneShot(__this_00,clip,fStack_44 * fVar4);
						}
						return;
					}
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void Haptic(float s, float d)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		Wardraft_Loading_PlayerReady_c *method_00;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *x;
		Wardraft_Interaction_HandGrabber_o *x_00;
		UnityEngine_XR_InputDevice_o UVar2;

		x = this.grabbable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		x_00 = 0x0;
		if (bVar1) {
			if (this.grabbable == null) goto LAB_028c8ee8;
			x_00 = this.grabbable._Holder_k__BackingField;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		if (!bVar1) {
			return;
		}
		if (x_00 != null) {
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
				__this_00 = &x_00.device;
				bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
				if (!bVar1) {
					UVar2 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(x_00.handNode);
					x_00.device = UVar2;
				}
				bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
				if (bVar1) {
					UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,s,d);
				}
				x_00._HapticsSent_k__BackingField = x_00._HapticsSent_k__BackingField + 1;
			}
			return;
		}
		LAB_028c8ee8:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		UnityEngine_GameObject_array *pUVar1;
		UnityEngine_Transform_array *pUVar2;
		Wardraft_Weapons_Revolver_Chamber_array *pWVar3;

		this.chamberStep = -60.0;
		this.openAngle = 80.0;
		this.swingSpeed = 900.0;
		pUVar1 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,6);
		this.liveRounds = pUVar1;
		func_0x026009b8();
		pUVar1 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,6);
		this.spentCases = pUVar1;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Transform___TypeInfo,6);
		this.mouths = pUVar2;
		func_0x026009b8();
		this.dumpTilt = 0.6;
		this.loadDistance = 0.03;
		this.loadDuration = 0.09;
		this.spinHandSpeed = 1.0;
		this.spinReach = 0.07;
		this.hammerCockAngle = -38.0;
		this.flickCloseSpeed = 5.0;
		this.volume = 0.9;
		pWVar3 =  func_0x02600adc(Wardraft_Weapons_Revolver_Chamber___TypeInfo,6);
		this.chambers = pWVar3;
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

