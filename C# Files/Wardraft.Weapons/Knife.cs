// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class Knife.<>c // TypeDefIndex: 126
{
	// Fields
	public static readonly Knife.<>c <>9; // 0x0

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_Knife___c_o *this;
		Wardraft_Weapons_Knife___c_StaticFields *pWVar4;

		this = func_0x02600c80(Wardraft_Weapons_Knife_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Weapons_Knife_<>c.__9 = this;
		pWVar4 = Wardraft_Weapons_Knife_<>c_TypeInfo.static_fields;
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

	internal Transform <.cctor>b__117_0(HandGrabber _)
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		UnityEngine_Transform_o *pUVar2;
		GorillaLocomotion_Player_o *x_00;
		UnityEngine_Object_o *x_01;

		pUVar2 = Wardraft_Weapons_LocalPlayerHead.Override;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,__);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = Wardraft_Weapons_LocalPlayerHead.Override;
		}
		else {
			x_00 = GorillaLocomotion_Player._instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				if (x_00 == null) goto LAB_027cb920;
				x_01 = x_00.headCollider;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
				if (bVar1) {
					x = x_00.headCollider;
					if (x == null) goto LAB_027cb920;
					goto LAB_027cb904;
				}
			}
			x = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			pUVar2 = 0x0;
			if (bVar1) {
				if (x != null) {
		LAB_027cb904:
					if (pcRam0000000005e1ad48 == (code *)0x0) {
						pcRam0000000005e1ad48 = (code *)func_0x026009d0(&UNK_0118d537 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
					}
					pUVar2 = (*pcRam0000000005e1ad48)(x);
					return pUVar2;
				}
		LAB_027cb920:
				ThrowNullReferenceException();
			}
		}
		return pUVar2;
	}

	internal Transform <.cctor>b__117_1(int actor)
	{
		bool bVar1;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		Wardraft_Combat_PlayerCombatState_o *x;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Player_PlayerModelRig_o *x_00;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_CombatNetwork._Main_k__BackingField == null) {
			x = 0x0;
		}
		else {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (__this_00 == null) goto LAB_027d7618;
			x = Wardraft_Combat_CombatNetwork.FindPlayer(__this_00,actor);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return 0x0;
		}
		if (x != null) {
			x_00 = x.rig;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				if (x.rig != null) {
					return x.rig.headTarget;
				}
				ThrowNullReferenceException();
			}
			if (pcRam0000000005e1ad48 == (code *)0x0) {
				pcRam0000000005e1ad48 = (code *)func_0x026009d0(&UNK_0118d537 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
			}
			pUVar2 = (*pcRam0000000005e1ad48)(x);
			return pUVar2;
		}
		LAB_027d7618:
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Weapons
[DefaultExecutionOrder(1150)]
[RequireComponent(typeof(Grabbable))]
public class Knife : MonoBehaviour, IOwnLanding // TypeDefIndex: 127
{
	// Fields
	[Tooltip("Where the edge starts (at the guard).")]
	[SerializeField]
	private Transform bladeBase; // 0x20
	[SerializeField]
	[Tooltip("The point.")]
	private Transform bladeTip; // 0x28
	public static Func<HandGrabber, Transform> HeadOf; // 0x0
	public static Func<int, Transform> RemoteHeadOf; // 0x8
	[CompilerGenerated]
	private Grabbable <Grabbable>k__BackingField; // 0x30
	[CompilerGenerated]
	private NetworkedGrabbable <Item>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <Hits>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <Whooshes>k__BackingField; // 0x44
	[CompilerGenerated]
	private float <LastSwingSpeed>k__BackingField; // 0x48
	[CompilerGenerated]
	private static int <AllHits>k__BackingField; // 0x10
	private const int Samples = 4;
	private static readonly Collider[] overlap; // 0x18
	private static readonly RaycastHit[] sweep; // 0x20
	private static readonly List<object> hitThisStep; // 0x28
	private HashSet<object> touching; // 0x50
	private HashSet<object> touchNow; // 0x58
	private readonly Vector3[] last; // 0x60
	private readonly Vector3[] now; // 0x68
	private readonly Vector3[] lastFixed; // 0x70
	private readonly Vector3[] nowFixed; // 0x78
	private bool hasLastFixed; // 0x80
	private readonly Dictionary<PlayerCombatState, float> lastHitTime; // 0x88
	private Vector3 lastHead; // 0x90
	private bool hasLast; // 0x9C
	private float smoothSpeed; // 0xA0
	private float lastWhoosh; // 0xA4
	private Rigidbody body; // 0xA8
	private int thrownBy; // 0xB0
	private KnifeBlood blood; // 0xB8
	private static PhysicMaterial material; // 0x30
	private float flightAngularDrag; // 0xC0
	private float flightDrag; // 0xC4
	private float groundUntil; // 0xC8
	private bool dugIn; // 0xCC
	[CompilerGenerated]
	private int <DigIns>k__BackingField; // 0xD0
	[CompilerGenerated]
	private int <WallBounces>k__BackingField; // 0xD4
	[CompilerGenerated]
	private int <BreakablesHit>k__BackingField; // 0xD8
	private Vector3 flightVelocity; // 0xDC
	private bool onGround; // 0xE8
	private float toppled; // 0xEC
	[CompilerGenerated]
	private int <Topples>k__BackingField; // 0xF0
	public static int HeadStabs; // 0x38
	public static int NeckSlices; // 0x3C
	private readonly Dictionary<CorpseView, float> corpseHitTime; // 0xF8
	[CompilerGenerated]
	private static int <LooseHeadStabs>k__BackingField; // 0x40
	private static float lastFleshTime; // 0x44
	private static Vector3 lastFleshPoint; // 0x48

	// Properties
	public Grabbable Grabbable { get; set; }
	public NetworkedGrabbable Item { get; set; }
	public Transform BladeBase { get; }
	public Transform BladeTip { get; }
	public int Hits { get; set; }
	public int Whooshes { get; set; }
	public float LastSwingSpeed { get; set; }
	public static int AllHits { get; set; }
	private static KnifeSettings S { get; }
	private static int HitboxMask { get; }
	public int DigIns { get; set; }
	public int WallBounces { get; set; }
	public int BreakablesHit { get; set; }
	public int Topples { get; set; }
	private bool SimulatedHere { get; }
	private static int WorldMask { get; }
	public static int LooseHeadStabs { get; set; }

	// Methods

	[CompilerGenerated]
	public Grabbable get_Grabbable()
	{
		return this._Grabbable_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Grabbable(Grabbable value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_Grabbable_o **ppWVar4;

		ppWVar4 = &this._Grabbable_k__BackingField;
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
	public NetworkedGrabbable get_Item()
	{
		return this._Item_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Item(NetworkedGrabbable value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar4;

		ppWVar4 = &this._Item_k__BackingField;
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

	public Transform get_BladeBase()
	{
		return this.bladeBase;
	}

	public Transform get_BladeTip()
	{
		return this.bladeTip;
	}

	[CompilerGenerated]
	public int get_Hits()
	{
		return this._Hits_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Hits(int value)
	{
		this._Hits_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Whooshes()
	{
		return this._Whooshes_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Whooshes(int value)
	{
		this._Whooshes_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_LastSwingSpeed()
	{
		return this._LastSwingSpeed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastSwingSpeed(float value)
	{
		this._LastSwingSpeed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_AllHits()
	{
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_Knife._AllHits_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_AllHits(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Knife_TypeInfo,method);
		}
		Wardraft_Weapons_Knife._AllHits_k__BackingField = value;
		return;
	}

	private static KnifeSettings get_S()
	{
		bool bVar1;
		Wardraft_Weapons_KnifeSettings_o *pWVar2;

		pWVar2 = Wardraft_Weapons_KnifeSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("KnifeSettings", Method_UnityEngine_Resources_Load<KnifeSettings>__);
			Wardraft_Weapons_KnifeSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Weapons_KnifeSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Weapons_KnifeSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<KnifeSettings>__);
				Wardraft_Weapons_KnifeSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Weapons_KnifeSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Weapons_KnifeSettings.cached;
	}

	private static int get_HitboxMask()
	{
		uint uVar1;

		if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar1 = Wardraft_Combat_Hitbox.get_Layer();
		return 1 << (ulong)(uVar1 & 0x1f);
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_KnifeBlood_o *pWVar4;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Weapons_KnifeBlood_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<KnifeBlood>__);
		if (pWVar4 == null) {
			__this_00 = UnityEngine_Component.get_gameObject(this);
			if (__this_00 == null) goto LAB_027d18b4;
			pWVar4 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<KnifeBlood>__);
		}
		if (this != null) {
			ppWVar5 = &this.blood;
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
		LAB_027d18b4:
		ThrowNullReferenceException();
	}

	private static PhysicMaterial Material()
	{
		bool bVar1;
		Wardraft_Weapons_KnifeSettings_o *pWVar2;
		UnityEngine_PhysicMaterial_o *this;
		UnityEngine_PhysicMaterial_o **ppUVar3;
		UnityEngine_Object_o *x;

		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Weapons_Knife.material;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Knife_TypeInfo);
		}
		if (!bVar1) {
			pWVar2 = Wardraft_Weapons_KnifeSettings.Get();
			this = func_0x02600c80(UnityEngine_PhysicMaterial_TypeInfo);
			UnityEngine_PhysicMaterial.ctor(this,"Knife (runtime)");
			UnityEngine_PhysicMaterial.set_bounciness(this,pWVar2.bounciness);
			UnityEngine_PhysicMaterial.set_dynamicFriction(this,pWVar2.dynamicFriction);
			UnityEngine_PhysicMaterial.set_staticFriction(this,pWVar2.staticFriction);
			UnityEngine_PhysicMaterial.set_bounceCombine(this,2);
			UnityEngine_PhysicMaterial.set_frictionCombine(this,3);
			ppUVar3 = &Wardraft_Weapons_Knife.material;
			*ppUVar3 = this;
			func_0x026009b8(ppUVar3,this);
		}
		return Wardraft_Weapons_Knife.material;
	}

	[CompilerGenerated]
	public int get_DigIns()
	{
		return this._DigIns_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DigIns(int value)
	{
		this._DigIns_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_WallBounces()
	{
		return this._WallBounces_k__BackingField;
	}

	[CompilerGenerated]
	private void set_WallBounces(int value)
	{
		this._WallBounces_k__BackingField = value;
		return;
	}

	private void OnCollisionEnter(Collision c)
	{
		UnityEngine_Vector3_o flightVelocity;
		bool bVar1;
		UnityEngine_Transform_o *item;
		MethodInfo *in_x3;
		UnityEngine_Rigidbody_o *body;
		bool abStack_44 [4];

		abStack_44[0] = false;
		if (-1 < this.thrownBy) {
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this._Grabbable_k__BackingField);
			if (!bVar1) {
				item = UnityEngine_Component.get_transform(this);
				body = this.body;
				flightVelocity = this.flightVelocity;
				if ((Wardraft_Weapons_ThrownBreak_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_ThrownBreak_TypeInfo);
				}
				in_x3 = 0x0;
				bVar1 = Wardraft_Weapons_ThrownBreak.TryBreak(c,item,body,flightVelocity,false,abStack_44);
				if ((bVar1) && (this._BreakablesHit_k__BackingField = this._BreakablesHit_k__BackingField + 1, abStack_44[0] != false)) {
					return;
				}
			}
		}
		Wardraft_Weapons_Knife.Ground(this,c,true,in_x3);
		return;
	}

	[CompilerGenerated]
	public int get_BreakablesHit()
	{
		return this._BreakablesHit_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BreakablesHit(int value)
	{
		this._BreakablesHit_k__BackingField = value;
		return;
	}

	private void OnCollisionStay(Collision c)
	{
		float *pfVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_KnifeSettings_o *pWVar5;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_Rigidbody_o *__this_01;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_ContactPoint_o UStack_e0;
		UnityEngine_ContactPoint_o UStack_b0;

		UStack_b0.m_Impulse.x = 0.0;
		UStack_b0.m_Impulse.y = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		UStack_b0.m_OtherColliderInstanceID = 0;
		UStack_b0.m_Separation = 0.0;
		UStack_b0.m_Impulse.z = 0.0;
		UStack_b0.m_ThisColliderInstanceID = 0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		if (this._Grabbable_k__BackingField != null) {
			bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(this._Grabbable_k__BackingField);
			if (bVar2) {
				return;
			}
			if (this._Grabbable_k__BackingField != null) {
				if (this._Grabbable_k__BackingField._IsAttached_k__BackingField != false) {
					return;
				}
				if (this.body != null) {
					bVar2 = UnityEngine_Rigidbody.get_isKinematic(this.body);
					if (bVar2) {
						return;
					}
					bVar2 = Wardraft_Weapons_Knife.get_SimulatedHere(this,method_00);
					if (!bVar2) {
						return;
					}
					if (c != null) {
						iVar3 = UnityEngine_Collision.get_contactCount(c);
						if (iVar3 == 0) {
							return;
						}
						__this_00 = UnityEngine_Collision.get_collider(c);
						if (__this_00 != null) {
							x =  UnityEngine_Component.GetComponentInParent<object>(__this_00,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar2) {
								return;
							}
							if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar5 = Wardraft_Weapons_KnifeSettings.Get();
							pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar7 = (pUVar6.zeroVector).x;
							fVar8 = (pUVar6.zeroVector).y;
							fVar9 = (pUVar6.zeroVector).z;
							iVar3 = UnityEngine_Collision.get_contactCount(c);
							if (0 < iVar3) {
								iVar3 = 0;
								do {
									UnityEngine_Collision.GetContact(&UStack_e0,c,iVar3);
									UStack_b0.m_Point.z = UStack_e0.m_Point.z;
									UStack_b0.m_Normal.x = UStack_e0.m_Normal.x;
									UStack_b0.m_Point.x = UStack_e0.m_Point.x;
									UStack_b0.m_Point.y = UStack_e0.m_Point.y;
									UStack_b0.m_Impulse.x = UStack_e0.m_Impulse.x;
									UStack_b0.m_Impulse.y = UStack_e0.m_Impulse.y;
									UStack_b0.m_Normal.y = UStack_e0.m_Normal.y;
									UStack_b0.m_Normal.z = UStack_e0.m_Normal.z;
									UStack_b0.m_OtherColliderInstanceID = UStack_e0.m_OtherColliderInstanceID;
									UStack_b0.m_Separation = UStack_e0.m_Separation;
									UStack_b0.m_Impulse.z = UStack_e0.m_Impulse.z;
									UStack_b0.m_ThisColliderInstanceID = UStack_e0.m_ThisColliderInstanceID;
									UVar10 = UnityEngine_ContactPoint.get_normal(&UStack_b0);
									fVar7 = fVar7 + UVar10.x;
									fVar8 = fVar8 + UVar10.y;
									fVar9 = fVar9 + UVar10.z;
									iVar3 = iVar3 + 1;
									iVar4 = UnityEngine_Collision.get_contactCount(c);
								} while (iVar3 < iVar4);
							}
							fVar7 = fVar7 * fVar7 + fVar8 * fVar8 + fVar9 * fVar9;
							if (fVar7 <= 1e-08) {
								fVar8 = (UnityEngine_Vector3.upVector).y;
							}
							else {
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar7 = SQRT(fVar7);
								if (fVar7 <= 1e-05) {
									fVar8 = (UnityEngine_Vector3.zeroVector).y;
								}
								else {
									fVar8 = fVar8 / fVar7;
								}
							}
							if (pWVar5 != null) {
								if (fVar8 < pWVar5.groundNormalUp) {
									return;
								}
								fVar7 = UnityEngine_Time.get_time();
								__this_01 = this.body;
								this.groundUntil = fVar7 + 0.25;
								this.onGround = true;
								if (__this_01 != null) {
									UVar10 = UnityEngine_Rigidbody.get_angularVelocity(__this_01);
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pfVar1 = &pWVar5.groundAngularDrag;
									if (SQRT(UVar10.z * UVar10.z + UVar10.x * UVar10.x + UVar10.y * UVar10.y) <= pWVar5.groundSpinDragAbove) {
										pfVar1 = &this.flightAngularDrag;
									}
									UnityEngine_Rigidbody.set_angularDrag(__this_01,*pfVar1);
									if (this.body != null) {
										UnityEngine_Rigidbody.set_drag(this.body,pWVar5.groundDrag);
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

	private void Ground(Collision c, bool enter)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		UnityEngine_Collider_o *pUVar5;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_KnifeSettings_o *pWVar6;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar7;
		float *pfVar8;
		UnityEngine_Rigidbody_o *pUVar9;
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
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_ContactPoint_o UStack_e0;
		UnityEngine_ContactPoint_o UStack_b0;

		UStack_b0.m_Impulse.x = 0.0;
		UStack_b0.m_Impulse.y = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		UStack_b0.m_OtherColliderInstanceID = 0;
		UStack_b0.m_Separation = 0.0;
		UStack_b0.m_Impulse.z = 0.0;
		UStack_b0.m_ThisColliderInstanceID = 0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		if (this._Grabbable_k__BackingField != null) {
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this._Grabbable_k__BackingField);
			if (bVar1) {
				return;
			}
			if (this._Grabbable_k__BackingField != null) {
				if (this._Grabbable_k__BackingField._IsAttached_k__BackingField != false) {
					return;
				}
				if (this.body != null) {
					bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
					if (bVar1) {
						return;
					}
					bVar1 = Wardraft_Weapons_Knife.get_SimulatedHere(this,method_00);
					if (!bVar1) {
						return;
					}
					if (c != null) {
						iVar2 = UnityEngine_Collision.get_contactCount(c);
						if (iVar2 == 0) {
							return;
						}
						pUVar5 = UnityEngine_Collision.get_collider(c);
						if (pUVar5 != null) {
							x =  UnityEngine_Component.GetComponentInParent<object>(pUVar5,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar1) {
								return;
							}
							if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar6 = Wardraft_Weapons_KnifeSettings.Get();
							pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar15 = (pUVar7.zeroVector).x;
							fVar16 = (pUVar7.zeroVector).y;
							fVar18 = (pUVar7.zeroVector).z;
							iVar2 = UnityEngine_Collision.get_contactCount(c);
							if (0 < iVar2) {
								iVar2 = 0;
								do {
									UnityEngine_Collision.GetContact(&UStack_e0,c,iVar2);
									UStack_b0.m_Point.z = UStack_e0.m_Point.z;
									UStack_b0.m_Normal.x = UStack_e0.m_Normal.x;
									UStack_b0.m_Point.x = UStack_e0.m_Point.x;
									UStack_b0.m_Point.y = UStack_e0.m_Point.y;
									UStack_b0.m_Impulse.x = UStack_e0.m_Impulse.x;
									UStack_b0.m_Impulse.y = UStack_e0.m_Impulse.y;
									UStack_b0.m_Normal.y = UStack_e0.m_Normal.y;
									UStack_b0.m_Normal.z = UStack_e0.m_Normal.z;
									UStack_b0.m_OtherColliderInstanceID = UStack_e0.m_OtherColliderInstanceID;
									UStack_b0.m_Separation = UStack_e0.m_Separation;
									UStack_b0.m_Impulse.z = UStack_e0.m_Impulse.z;
									UStack_b0.m_ThisColliderInstanceID = UStack_e0.m_ThisColliderInstanceID;
									UVar21 = UnityEngine_ContactPoint.get_normal(&UStack_b0);
									fVar15 = fVar15 + UVar21.x;
									fVar16 = fVar16 + UVar21.y;
									fVar18 = fVar18 + UVar21.z;
									iVar2 = iVar2 + 1;
									iVar3 = UnityEngine_Collision.get_contactCount(c);
								} while (iVar2 < iVar3);
							}
							fVar19 = fVar15 * fVar15 + fVar16 * fVar16 + fVar18 * fVar18;
							if (fVar19 <= 1e-08) {
								pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar15 = (pUVar7.upVector).x;
								fVar16 = (pUVar7.upVector).y;
								fVar18 = (pUVar7.upVector).z;
							}
							else {
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar19 = SQRT(fVar19);
								if (fVar19 <= 1e-05) {
									pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar15 = (pUVar7.zeroVector).x;
									fVar16 = (pUVar7.zeroVector).y;
									fVar18 = (pUVar7.zeroVector).z;
								}
								else {
									fVar15 = fVar15 / fVar19;
									fVar16 = fVar16 / fVar19;
									fVar18 = fVar18 / fVar19;
								}
							}
							if (pWVar6 != null) {
								if (fVar16 < pWVar6.groundNormalUp) {
									if (!enter) {
										return;
									}
									UVar21 = UnityEngine_Collision.get_relativeVelocity(c);
									if (this.body != null) {
										fVar19 = ABS(fVar18 * UVar21.z + fVar15 * UVar21.x + fVar16 * UVar21.y);
										UVar21 = UnityEngine_Rigidbody.get_velocity(this.body);
										if (fVar19 < pWVar6.wallBounceMinSpeed) {
											return;
										}
										fVar17 = fVar18 * UVar21.z + fVar15 * UVar21.x + fVar16 * UVar21.y;
										if (fVar19 * pWVar6.wallBounce <= fVar17) {
											return;
										}
										pUVar9 = this.body;
										if (pUVar9 != null) {
											UVar21 = UnityEngine_Rigidbody.get_velocity(pUVar9);
											fVar17 = fVar19 * pWVar6.wallBounce - fVar17;
											value.x = UVar21.x + fVar15 * fVar17;
											value.y = UVar21.y + fVar16 * fVar17;
											value.z = UVar21.z + fVar18 * fVar17;
											UnityEngine_Rigidbody.set_velocity(pUVar9,value);
											this._WallBounces_k__BackingField = this._WallBounces_k__BackingField + 1;
											return;
										}
									}
								}
								else {
									fVar19 = UnityEngine_Time.get_time();
									pUVar9 = this.body;
									this.groundUntil = fVar19 + 0.25;
									this.onGround = true;
									if (pUVar9 != null) {
										UVar21 = UnityEngine_Rigidbody.get_angularVelocity(pUVar9);
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pfVar8 = &pWVar6.groundAngularDrag;
										if (SQRT(UVar21.z * UVar21.z + UVar21.x * UVar21.x + UVar21.y * UVar21.y) <= pWVar6.groundSpinDragAbove) {
											pfVar8 = &this.flightAngularDrag;
										}
										UnityEngine_Rigidbody.set_angularDrag(pUVar9,*pfVar8);
										if (this.body != null) {
											UnityEngine_Rigidbody.set_drag(this.body,pWVar6.groundDrag);
											if (!enter) {
												return;
											}
											if (this.dugIn != false) {
												return;
											}
											this.dugIn = true;
											this._DigIns_k__BackingField = this._DigIns_k__BackingField + 1;
											pUVar5 = UnityEngine_Collision.get_collider(c);
											uVar4 = Wardraft_Effects_ImpactSurface.Of(pUVar5,4);
											if ((uVar4 | 4) == 4) {
												pfVar8 = &pWVar6.softGroundKeep;
											}
											else {
												pfVar8 = &pWVar6.hardGroundKeep;
											}
											if (this.body != null) {
												fVar20 = *pfVar8;
												UVar21 = UnityEngine_Rigidbody.get_velocity(this.body);
												fVar14 = UVar21.z;
												fVar17 = UVar21.y;
												fVar19 = UVar21.x;
												fVar10 = fVar18 * fVar18 + fVar15 * fVar15 + fVar16 * fVar16;
												fVar11 = fVar19;
												fVar13 = fVar17;
												fVar12 = fVar14;
												if (UnityEngine_Mathf.Epsilon <= fVar10) {
													fVar12 = fVar18 * fVar14 + fVar15 * fVar19 + fVar16 * fVar17;
													fVar11 = fVar19 - (fVar15 * fVar12) / fVar10;
													fVar13 = fVar17 - (fVar16 * fVar12) / fVar10;
													fVar12 = fVar14 - (fVar18 * fVar12) / fVar10;
												}
												if (this.body != null) {
													UVar21.z = fVar20 * fVar12 + (fVar14 - fVar12);
													UVar21.y = fVar20 * fVar13 + (fVar17 - fVar13);
													UVar21.x = fVar20 * fVar11 + (fVar19 - fVar11);
													UnityEngine_Rigidbody.set_velocity(this.body,UVar21);
													pUVar9 = this.body;
													if (pUVar9 != null) {
														UVar21 = UnityEngine_Rigidbody.get_angularVelocity(pUVar9);
														fVar15 = pWVar6.groundSpinKeep;
														value_00.x = UVar21.x * fVar15;
														value_00.y = UVar21.y * fVar15;
														value_00.z = UVar21.z * fVar15;
														UnityEngine_Rigidbody.set_angularVelocity(pUVar9,value_00);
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
		ThrowNullReferenceException();
	}

	private void RestoreFlight()
	{
		if (this.body != null) {
			UnityEngine_Rigidbody.set_angularDrag(this.body,this.flightAngularDrag);
			if (this.body != null) {
				UnityEngine_Rigidbody.set_drag(this.body,this.flightDrag);
				this.groundUntil = 0.0;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_Topples()
	{
		return this._Topples_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Topples(int value)
	{
		this._Topples_k__BackingField = value;
		return;
	}

	private void ToppleIfOnEdge()
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		bool bVar3;
		Wardraft_Weapons_KnifeSettings_o *pWVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_Vector3_o *pUVar7;
		UnityEngine_Rigidbody_o *__this_00;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;

		if (this.onGround == false) {
			return;
		}
		if (this._Grabbable_k__BackingField != null) {
			bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(this._Grabbable_k__BackingField);
			if (bVar3) {
				return;
			}
			if (this._Grabbable_k__BackingField != null) {
				if (this._Grabbable_k__BackingField._IsAttached_k__BackingField != false) {
					return;
				}
				if (this.body != null) {
					bVar3 = UnityEngine_Rigidbody.get_isKinematic(this.body);
					if (bVar3) {
						return;
					}
					bVar3 = Wardraft_Weapons_Knife.get_SimulatedHere(this,method_00);
					if (!bVar3) {
						return;
					}
					if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
					if (pWVar4 != null) {
						if (pWVar4.toppleSeconds <= this.toppled) {
							return;
						}
						if (this.body != null) {
							UVar12 = UnityEngine_Rigidbody.get_velocity(this.body);
							if (0.09 < UVar12.z * UVar12.z + UVar12.x * UVar12.x + UVar12.y * UVar12.y) {
								return;
							}
							if (this.body != null) {
								UVar12 = UnityEngine_Rigidbody.get_angularVelocity(this.body);
								if (1.0 < UVar12.z * UVar12.z + UVar12.x * UVar12.x + UVar12.y * UVar12.y) {
									return;
								}
								pUVar5 = UnityEngine_Component.get_transform(this);
								if (pUVar5 != null) {
									UVar12 = UnityEngine_Transform.get_right(pUVar5);
									pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar8 = UVar12.z * (pUVar6.upVector).z + UVar12.x * (pUVar6.upVector).x + UVar12.y * (pUVar6.upVector).y;
									if (0.6 < ABS(fVar8)) {
										return;
									}
									if (0.0 <= fVar8) {
										pUVar7 = &pUVar6.upVector;
										pUVar1 = &pUVar6.upVector;
										pUVar2 = &pUVar6.upVector;
									}
									else {
										if (cRam0000000005e09130 == '\0') {
											func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
											cRam0000000005e09130 = '\x01';
											pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
										}
										pUVar7 = &pUVar6.downVector;
										pUVar1 = &pUVar6.downVector;
										pUVar2 = &pUVar6.downVector;
									}
									fVar10 = pUVar2.z;
									fVar8 = pUVar1.y;
									fVar9 = pUVar7.x;
									pUVar5 = UnityEngine_Component.get_transform(this);
									if (pUVar5 != null) {
										UVar12 = UnityEngine_Transform.get_right(pUVar5);
										fVar11 = fVar10 * UVar12.y - fVar8 * UVar12.z;
										fVar10 = fVar9 * UVar12.z - fVar10 * UVar12.x;
										fVar9 = fVar8 * UVar12.x - fVar9 * UVar12.y;
										fVar8 = fVar9 * fVar9 + fVar11 * fVar11 + fVar10 * fVar10;
										if (fVar8 < 1e-06) {
											return;
										}
										if (this.body != null) {
											UnityEngine_Rigidbody.WakeUp(this.body);
											__this_00 = this.body;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar8 = SQRT(fVar8);
											if (fVar8 <= 1e-05) {
												pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar11 = (pUVar6.zeroVector).x;
												fVar10 = (pUVar6.zeroVector).y;
												fVar9 = (pUVar6.zeroVector).z;
											}
											else {
												fVar11 = fVar11 / fVar8;
												fVar10 = fVar10 / fVar8;
												fVar9 = fVar9 / fVar8;
											}
											if (__this_00 != null) {
												fVar8 = pWVar4.toppleAcceleration;
												UVar12.z = fVar9 * fVar8;
												UVar12.y = fVar10 * fVar8;
												UVar12.x = fVar11 * fVar8;
												UnityEngine_Rigidbody.AddTorque(__this_00,UVar12,5);
												fVar9 = this.toppled;
												fVar8 = UnityEngine_Time.get_fixedDeltaTime();
												this.toppled = fVar9 + fVar8;
												this._Topples_k__BackingField = this._Topples_k__BackingField + 1;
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
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Action_HandGrabber__o *pSVar3;
		System_Action_object__o *__this_00;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_HandGrabber__o *pSVar6;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		System_Action_HandGrabber__o **ppSVar8;

		pWVar7 = this._Grabbable_k__BackingField;
		pSVar3 =  func_0x02600c80(System_Action<HandGrabber>_TypeInfo,method);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Knife_OnGrabbed__,null);
		if (pWVar7 != null) {
			Wardraft_Interaction_Grabbable.add_Grabbed(pWVar7,pSVar3);
			pWVar7 = this._Grabbable_k__BackingField;
			__this_00 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
			System_Action<object>.ctor(__this_00,this,(longlong)Method_Wardraft_Weapons_Knife_OnReleased__,null);
			if (pWVar7 != null) {
				ppSVar8 = &pWVar7.Released;
				pSVar3 = *ppSVar8;
				do {
					pSVar4 = System_Delegate.Combine(pSVar3,__this_00);
					pSVar1 = System_Action<HandGrabber>_TypeInfo;
					if (pSVar4 == null) {
						lVar5 = 0;
					}
					else {
						lVar5 = func_0x02600b70(pSVar4,System_Action<HandGrabber>_TypeInfo);
						if (lVar5 == 0) {
							ThrowInvalidCastException(pSVar4,pSVar1);
						}
					}
					pSVar6 = func_0x025c3720(ppSVar8,lVar5,pSVar3);
					bVar2 = pSVar3 != pSVar6;
					pSVar3 = pSVar6;
				} while (bVar2);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Action_HandGrabber__o *pSVar3;
		System_Action_object__o *__this_00;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_HandGrabber__o *pSVar6;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		System_Action_HandGrabber__o **ppSVar8;

		pWVar7 = this._Grabbable_k__BackingField;
		pSVar3 =  func_0x02600c80(System_Action<HandGrabber>_TypeInfo,method);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Knife_OnGrabbed__,null);
		if (pWVar7 != null) {
			Wardraft_Interaction_Grabbable.remove_Grabbed(pWVar7,pSVar3);
			pWVar7 = this._Grabbable_k__BackingField;
			__this_00 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
			System_Action<object>.ctor(__this_00,this,(longlong)Method_Wardraft_Weapons_Knife_OnReleased__,null);
			if (pWVar7 != null) {
				ppSVar8 = &pWVar7.Released;
				pSVar3 = *ppSVar8;
				do {
					pSVar4 = System_Delegate.Remove(pSVar3,__this_00);
					pSVar1 = System_Action<HandGrabber>_TypeInfo;
					if (pSVar4 == null) {
						lVar5 = 0;
					}
					else {
						lVar5 = func_0x02600b70(pSVar4,System_Action<HandGrabber>_TypeInfo);
						if (lVar5 == 0) {
							ThrowInvalidCastException(pSVar4,pSVar1);
						}
					}
					pSVar6 = func_0x025c3720(ppSVar8,lVar5,pSVar3);
					bVar2 = pSVar3 != pSVar6;
					pSVar3 = pSVar6;
				} while (bVar2);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnGrabbed(HandGrabber hand)
	{
		System_Collections_Generic_HashSet_object__o *pSVar1;
		System_Int32_array *array;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;

		this.dugIn = false;
		Wardraft_Weapons_Knife.RestoreFlight(this,hand);
		this.onGround = false;
		this.toppled = 0.0;
		this.thrownBy = -1;
		this.hasLast = false;
		if (this.lastHitTime != null) {
			System_Collections_Generic_Dictionary<object,_float>.Clear(this.lastHitTime,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_Clear__);
			pSVar1 = this.touching;
			if (pSVar1 != null) {
				if (0 < pSVar1._lastIndex) {
					System_Array.Clear(pSVar1._slots,0,pSVar1._lastIndex);
					array = pSVar1._buckets;
					System_Array.Clear(array,0,(int)array.Length);
					pSVar1._count = 0;
					pSVar1._lastIndex = 0;
					pSVar1._freeList = -1;
				}
				pSVar1._version = pSVar1._version + 1;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnReleased(HandGrabber hand)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Weapons_KnifeSettings_o *pWVar3;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Rigidbody_o *pUVar4;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *method_00;
		UnityEngine_Vector3_StaticFields *pUVar5;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;

		method_00 = hand;
		this.dugIn = false;
		Wardraft_Weapons_Knife.RestoreFlight(this,method_00);
		this.onGround = false;
		this.toppled = 0.0;
		this.hasLast = false;
		if (this.lastHitTime == null) goto LAB_027d2d98;
		System_Collections_Generic_Dictionary<object,_float>.Clear(this.lastHitTime,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_Clear__);
		if (this.touching == null) goto LAB_027d2d98;
		System_Collections_Generic_HashSet<object>.Clear(this.touching, Method_System_Collections_Generic_HashSet<object>_Clear__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(hand,null);
		if (bVar1) {
		LAB_027d291c:
			this.thrownBy = -1;
			return;
		}
		if (this.body == null) goto LAB_027d2d98;
		bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
		if (bVar1) goto LAB_027d291c;
		x = this._Item_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this._Item_k__BackingField == null) goto LAB_027d2d98;
			__this_00 = this._Item_k__BackingField._Network_k__BackingField;
			iVar2 = 0;
			if (__this_00 != null) {
				if (__this_00._Active_k__BackingField == false) goto LAB_027d2998;
				iVar2 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_00);
			}
		}
		else {
		LAB_027d2998:
			iVar2 = 0;
		}
		this.thrownBy = iVar2;
		this.hasLastFixed = false;
		if (this.body != null) {
			UVar14 = UnityEngine_Rigidbody.get_velocity(this.body);
			fVar7 = UVar14.z;
			fVar9 = UVar14.y;
			fVar8 = UVar14.x;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
			if (pWVar3 != null) {
				fVar11 = SQRT(fVar7 * fVar7 + fVar8 * fVar8 + fVar9 * fVar9);
				if (fVar11 < pWVar3.minSpinThrowSpeed) {
					return;
				}
				__this_01 = UnityEngine_Component.get_transform(this);
				if (__this_01 != null) {
					UVar14 = UnityEngine_Transform.get_right(__this_01);
					if (this.bladeTip != null) {
						UVar15 = UnityEngine_Transform.get_position(this.bladeTip);
						if (this.body != null) {
							UVar16 = UnityEngine_Rigidbody.get_worldCenterOfMass(this.body);
							fVar13 = UVar15.y - UVar16.y;
							fVar10 = UVar15.z - UVar16.z;
							fVar12 = UVar15.x - UVar16.x;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar6 = SQRT(fVar10 * fVar10 + fVar12 * fVar12 + fVar13 * fVar13);
							if (fVar6 <= 1e-05) {
								pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar12 = (pUVar5.zeroVector).x;
								fVar13 = (pUVar5.zeroVector).y;
								fVar10 = (pUVar5.zeroVector).z;
							}
							else {
								fVar12 = fVar12 / fVar6;
								fVar13 = fVar13 / fVar6;
								fVar10 = fVar10 / fVar6;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (fVar11 <= 1e-05) {
								pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar8 = (pUVar5.zeroVector).x;
								fVar9 = (pUVar5.zeroVector).y;
								fVar7 = (pUVar5.zeroVector).z;
							}
							else {
								fVar8 = fVar8 / fVar11;
								fVar9 = fVar9 / fVar11;
								fVar7 = fVar7 / fVar11;
							}
							if ((0.2 <= ABS((UVar14.x * fVar13 - UVar14.y * fVar12) * fVar7 + (UVar14.y * fVar10 - UVar14.z * fVar13) * fVar8 + (UVar14.z * fVar12 - UVar14.x * fVar10) * fVar9)) || (hand != null)) {
								if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
								if ((((pWVar3 != null) && (pWVar3 = Wardraft_Weapons_KnifeSettings.Get(), pWVar3 != null)) && (pWVar3 = Wardraft_Weapons_KnifeSettings.Get(), pWVar3 != null)) && (pUVar4 = this.body, pUVar4 != null)) {
									if (pcRam0000000005e1c550 == (code *)0x0) {
										pcRam0000000005e1c550 = (code *)func_0x026009d0(&UNK_0115e51b /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */,0);
									}
									(*pcRam0000000005e1c550)(pUVar4,&stack0xffffffffffffffd0);
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_027d2d98:
		ThrowNullReferenceException();
	}

	private void Sample(Vector3[] into)
	{
		ulonglong uVar1;
		ulong uVar2;
		float *pfVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;

		if (this.bladeBase != null) {
			UVar6 = UnityEngine_Transform.get_position(this.bladeBase);
			if (this.bladeTip != null) {
				UVar7 = UnityEngine_Transform.get_position(this.bladeTip);
				if (into != null) {
					uVar1 = into.Length;
					uVar2 = 0;
					pfVar3 = &into[0].z;
					while( true ) {
						fVar4 = ((float)(int)uVar2 + 1.0) * 0.25;
						fVar5 = fVar4;
						if (1.0 < fVar4) {
							fVar5 = 1.0;
						}
						if (fVar4 < 0.0) {
							fVar5 = 0.0;
						}
						if ((uint)uVar1 <= uVar2) break;
						uVar2 = uVar2 + 1;
						((pfVar3 + -2)).x = UVar6.x + (UVar7.x - UVar6.x) * fVar5;
						pfVar3[-1] = UVar6.y + (UVar7.y - UVar6.y) * fVar5;
						*pfVar3 = UVar6.z + (UVar7.z - UVar6.z) * fVar5;
						pfVar3 = pfVar3 + 3;
						if (uVar2 == 4) {
							return;
						}
					}
					ThrowIndexOutOfRangeException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	private bool get_SimulatedHere()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar2;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar3;

		pWVar2 = this._Grabbable_k__BackingField;
		if (pWVar2 == null) {
		LAB_027d2234:
			ThrowNullReferenceException();
		}
		if ((pWVar2._SimulatePhysics_k__BackingField == false) || (pWVar2._HeldElsewhere_k__BackingField != false)) {
			bVar1 = false;
		}
		else {
			pWVar3 = this._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (!bVar1) {
				pWVar3 = this._Item_k__BackingField;
				if (pWVar3 == null) goto LAB_027d2234;
				if ((pWVar3._Network_k__BackingField != null) && (pWVar3._Network_k__BackingField._Active_k__BackingField != false)) {
					return pWVar3._IsMineCached_k__BackingField != false;
				}
			}
			bVar1 = true;
		}
		return bVar1;
	}

	private void LateUpdate()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_KnifeSettings_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x4;
		System_Func_HandGrabber__Transform__o *pSVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Vector3_array *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Interaction_HandGrabber_o *hand;
		System_Func_int__Transform__o *pSVar9;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar10;
		long lVar11;
		ulong uVar12;
		float fVar13;
		float fVar14;
		undefined4 uVar15;
		float fVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		float fVar20;
		float fVar21;
		undefined4 uVar22;
		undefined8 uVar23;
		float fVar24;
		undefined4 uVar25;
		float fVar26;
		float fVar27;
		undefined8 uVar28;
		float fVar29;
		undefined8 uVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;

		pUVar8 = this.bladeBase;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (bVar1) {
			return;
		}
		pUVar8 = this.bladeTip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (bVar1) {
			return;
		}
		fVar13 = UnityEngine_Time.get_deltaTime();
		if (fVar13 <= 0.0) {
			return;
		}
		Wardraft_Weapons_Knife.Sample(this,this.now,method_01);
		if (this._Grabbable_k__BackingField == null) goto LAB_027d36b8;
		hand = this._Grabbable_k__BackingField._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(hand,null);
		if (bVar1) {
			if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_Weapons_Knife.HeadOf;
			if (pSVar4 == null) goto LAB_027d36b8;
			pUVar8 =  (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,hand,pSVar4.method);
		}
		else {
			pWVar10 = this._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
			pUVar8 = 0x0;
			if (bVar1) {
				if (this._Item_k__BackingField == null) goto LAB_027d36b8;
				iVar2 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(this._Item_k__BackingField);
				if (iVar2 == 0) {
					pUVar8 = 0x0;
				}
				else {
					if (this._Item_k__BackingField == null) goto LAB_027d36b8;
					bVar1 = Wardraft_Network_Items_NetworkedGrabbable.get_StowedByOther(this._Item_k__BackingField);
					pUVar8 = 0x0;
					if (!bVar1) {
						if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (this._Item_k__BackingField == null) goto LAB_027d36b8;
						pSVar9 = Wardraft_Weapons_Knife.RemoteHeadOf;
						iVar2 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(this._Item_k__BackingField);
						if (pSVar9 == null) goto LAB_027d36b8;
						pUVar8 =  (*(code *)pSVar9.invoke_impl)(pSVar9.method_code,iVar2,pSVar9.method);
					}
				}
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar1) {
			if (pUVar8 == null) goto LAB_027d36b8;
			UVar32 = UnityEngine_Transform.get_position(pUVar8);
			fVar26 = UVar32.z;
			fVar14 = UVar32.y;
			fVar20 = UVar32.x;
		}
		else {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar20 = (pUVar5.zeroVector).x;
			fVar14 = (pUVar5.zeroVector).y;
			fVar26 = (pUVar5.zeroVector).z;
		}
		if (this.hasLast != false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(hand,null);
			if (!bVar1) {
		LAB_027d31dc:
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
				if (bVar1) {
					uVar15 = (this.lastHead).x;
					uVar18 = (this.lastHead).y;
					uVar23 = CONCAT44(fVar14 - (float)uVar18,fVar20 - (float)uVar15);
					fVar16 = fVar26 - (this.lastHead).z;
				}
				else {
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar23._0_4_ = (pUVar5.zeroVector).x;
					uVar23._4_4_ = (pUVar5.zeroVector).y;
					fVar16 = (pUVar5.zeroVector).z;
				}
				fVar24 = (float)((ulong)uVar23 >> 0x20);
				lVar11 = 0;
				uVar12 = 0;
				fVar27 = 0.0;
				do {
					pUVar6 = this.now;
					if (pUVar6 == null) goto LAB_027d36b8;
					if ((uint)pUVar6.Length <= uVar12) goto LAB_027d36bc;
					pUVar7 = this.last;
					if (pUVar7 == null) goto LAB_027d36b8;
					if ((uint)pUVar7.Length <= uVar12) goto LAB_027d36bc;
					fVar29 = *(float *)((long)&pUVar6[0].x + lVar11);
					uVar28 = *(undefined8 *)((long)&pUVar6[0].y + lVar11);
					fVar31 = *(float *)((long)&pUVar7[0].x + lVar11);
					uVar30 = *(undefined8 *)((long)&pUVar7[0].y + lVar11);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar29 = (fVar29 - fVar31) - (float)uVar23;
					fVar31 = ((float)uVar28 - (float)uVar30) - fVar24;
					fVar21 = ((float)((ulong)uVar28 >> 0x20) - (float)((ulong)uVar30 >> 0x20)) - fVar16;
					fVar29 = SQRT(fVar29 * fVar29 + fVar31 * fVar31 + fVar21 * fVar21) / fVar13;
					uVar12 = uVar12 + 1;
					if (fVar27 <= fVar29) {
						fVar27 = fVar29;
					}
					lVar11 = lVar11 + 0xc;
				} while (uVar12 != 4);
				fVar13 = (fVar27 + this.smoothSpeed) * 0.5;
				if (fVar27 <= fVar13) {
					fVar27 = fVar13;
				}
				this.smoothSpeed = fVar27;
				this._LastSwingSpeed_k__BackingField = fVar27;
				if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
				if (pWVar3 == null) goto LAB_027d36b8;
				if (pWVar3.whooshSpeed <= fVar27) {
					fVar13 = UnityEngine_Time.get_time();
					fVar27 = this.lastWhoosh;
					if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
					if (pWVar3 == null) goto LAB_027d36b8;
					if (pWVar3.whooshCooldown < fVar13 - fVar27) {
						fVar13 = UnityEngine_Time.get_time();
						this.lastWhoosh = fVar13;
						this._Whooshes_k__BackingField = this._Whooshes_k__BackingField + 1;
						if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
						if ((pWVar3 == null) || (this.bladeTip == null)) goto LAB_027d36b8;
						set = pWVar3.whoosh;
						UVar32 = UnityEngine_Transform.get_position(this.bladeTip);
						pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
						if (pWVar3 == null) goto LAB_027d36b8;
						fVar13 = pWVar3.whooshSpeed;
						pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
						if (pWVar3 == null) goto LAB_027d36b8;
						fVar29 = pWVar3.whooshSpeed * 2.5;
						fVar27 = 0.0;
						if ((fVar13 != fVar29) && (fVar13 = (this.smoothSpeed - fVar13) / (fVar29 - fVar13), fVar27 = 0.0, 0.0 <= fVar13)) {
							fVar27 = fVar13;
						}
						Wardraft_Audio_SfxPool.Play(set,UVar32,fVar27 * 0.6 + 0.4,1);
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(hand,null);
				if (bVar1) {
					fVar13 = this.smoothSpeed;
					if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
					if (pWVar3 == null) goto LAB_027d36b8;
					if (pWVar3.minSwingSpeed <= fVar13) {
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Physics.SyncTransforms();
						pUVar6 = this.now;
						if (pUVar6 == null) goto LAB_027d36b8;
						if ((uint)pUVar6.Length < 4) {
		LAB_027d36bc:
							ThrowIndexOutOfRangeException();
						}
						pUVar7 = this.last;
						if (pUVar7 == null) goto LAB_027d36b8;
						if ((uint)pUVar7.Length < 4) goto LAB_027d36bc;
						uVar17 = pUVar6[3].x;
						uVar19 = pUVar6[3].y;
						uVar22 = pUVar7[3].x;
						uVar25 = pUVar7[3].y;
						UVar32.x = ((float)uVar17 - (float)uVar22) - (float)uVar23;
						UVar32.z = (pUVar6[3].z - pUVar7[3].z) - fVar16;
						UVar32.y = ((float)uVar19 - (float)uVar25) - fVar24;
						Wardraft_Weapons_Knife.FindHits(this,pUVar7,pUVar6,UVar32,hand,in_x4);
						goto LAB_027d3654;
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(hand,null);
				if (bVar1) {
					if (this.touching == null) goto LAB_027d36b8;
					if (0 < this.touching._count) {
						Wardraft_Weapons_Knife.RefreshContact(this,method_00);
						goto LAB_027d3654;
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(hand,null);
				if (!bVar1) {
		LAB_027d3654:
					System_Array.Copy(this.now,this.last,4);
					(this.lastHead).z = fVar26;
					(this.lastHead).x = fVar20;
					(this.lastHead).y = fVar14;
					return;
				}
				if (this.touching != null) {
					System_Collections_Generic_HashSet<object>.Clear(this.touching, Method_System_Collections_Generic_HashSet<object>_Clear__);
					goto LAB_027d3654;
				}
				goto LAB_027d36b8;
			}
			pWVar10 = this._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar10,null);
			if (!bVar1) {
				if (this._Item_k__BackingField == null) goto LAB_027d36b8;
				iVar2 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(this._Item_k__BackingField);
				if (iVar2 != 0) {
					if (this._Item_k__BackingField == null) goto LAB_027d36b8;
					bVar1 = Wardraft_Network_Items_NetworkedGrabbable.get_StowedByOther(this._Item_k__BackingField);
					if (!bVar1) goto LAB_027d31dc;
				}
			}
		}
		System_Array.Copy(this.now,this.last,4);
		(this.lastHead).z = fVar26;
		(this.lastHead).x = fVar20;
		(this.lastHead).y = fVar14;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(hand,null);
		if (bVar1) {
			bVar1 = true;
		}
		else {
			pWVar10 = this._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar1) {
				if (this._Item_k__BackingField == null) goto LAB_027d36b8;
				iVar2 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(this._Item_k__BackingField);
				if (iVar2 == 0) {
					bVar1 = false;
				}
				else {
					if (this._Item_k__BackingField == null) goto LAB_027d36b8;
					bVar1 = Wardraft_Network_Items_NetworkedGrabbable.get_StowedByOther(this._Item_k__BackingField);
					bVar1 = !bVar1;
				}
			}
			else {
				bVar1 = false;
			}
			if (this == null) {
		LAB_027d36b8:
				ThrowNullReferenceException();
			}
		}
		this.hasLast = bVar1;
		this.smoothSpeed = 0.0;
		return;
	}

	private void FixedUpdate()
	{
		UnityEngine_Vector3_array *last;
		UnityEngine_Vector3_array *now;
		bool bVar1;
		Wardraft_Weapons_KnifeSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x4;
		UnityEngine_Transform_o *pUVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o motion;

		if ((0.0 < this.groundUntil) && (fVar4 = UnityEngine_Time.get_time(), method = method_00, this.groundUntil < fVar4)) {
			Wardraft_Weapons_Knife.RestoreFlight(this,method_00);
			method = extraout_x1_00;
		}
		Wardraft_Weapons_Knife.ToppleIfOnEdge(this,method);
		pUVar3 = this.bladeBase;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (!bVar1) {
			pUVar3 = this.bladeTip;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_02 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (bVar1) {
				return;
			}
			if (this.thrownBy < 0) {
				return;
			}
			if (this._Grabbable_k__BackingField == null) goto LAB_027d4104;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this._Grabbable_k__BackingField);
			if (!bVar1) {
				if (this._Grabbable_k__BackingField == null) goto LAB_027d4104;
				if (this._Grabbable_k__BackingField._IsAttached_k__BackingField == false) {
					if (this.body == null) goto LAB_027d4104;
					bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
					if ((!bVar1) && (bVar1 = Wardraft_Weapons_Knife.get_SimulatedHere(this,method_01), bVar1)) {
						Wardraft_Weapons_Knife.Sample(this,this.nowFixed,method_02);
						if (this.hasLastFixed == false) {
							System_Array.Copy(this.nowFixed, this.lastFixed,4);
							this.hasLastFixed = true;
							return;
						}
						if (this.body != null) {
							UVar5 = UnityEngine_Rigidbody.get_velocity(this.body);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar2 = Wardraft_Weapons_KnifeSettings.Get();
							if (pWVar2 != null) {
								if (pWVar2.minThrowSpeed <= SQRT(UVar5.z * UVar5.z + UVar5.x * UVar5.x + UVar5.y * UVar5.y)) {
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Physics.SyncTransforms();
									if (this.body == null) goto LAB_027d4104;
									last = this.lastFixed;
									now = this.nowFixed;
									UVar5 = UnityEngine_Rigidbody.get_velocity(this.body);
									fVar4 = UnityEngine_Time.get_fixedDeltaTime();
									motion.y = UVar5.y * fVar4;
									motion.z = UVar5.z * fVar4;
									motion.x = UVar5.x * fVar4;
									Wardraft_Weapons_Knife.FindHits(this,last,now,motion,0x0,in_x4);
								}
								System_Array.Copy(this.nowFixed, this.lastFixed,4);
								if (this.body != null) {
									UVar5 = UnityEngine_Rigidbody.get_velocity(this.body);
									(this.flightVelocity).x = UVar5.x;
									(this.flightVelocity).y = UVar5.y;
									(this.flightVelocity).z = UVar5.z;
									return;
								}
							}
						}
						goto LAB_027d4104;
					}
				}
			}
			if (-1 < this.thrownBy) {
				if (this._Grabbable_k__BackingField == null) {
		LAB_027d4104:
					ThrowNullReferenceException();
				}
				bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this._Grabbable_k__BackingField);
				if (!bVar1) {
					if (this.body == null) goto LAB_027d4104;
					bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
					if (!bVar1) {
						return;
					}
				}
				this.thrownBy = -1;
			}
		}
		return;
	}

	private void FindHits(Vector3[] last, Vector3[] now, Vector3 motion, HandGrabber hand)
	{
		ulong *puVar1;
		int length;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *pSVar4;
		System_Collections_Generic_HashSet_object__o **ppSVar5;

		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = Wardraft_Weapons_Knife.hitThisStep;
		if (pSVar4 != null) {
			length = pSVar4._size;
			pSVar4._size = 0;
			pSVar4._version = pSVar4._version + 1;
			if (0 < length) {
				System_Array.Clear(pSVar4._items,0,length);
			}
			if (this.touchNow != null) {
				System_Collections_Generic_HashSet<object>.Clear(this.touchNow, Method_System_Collections_Generic_HashSet<object>_Clear__);
				Wardraft_Weapons_Knife.FindHitsInner(this,last,now,motion,hand,method);
				ppSVar5 = &this.touching;
				*ppSVar5 = this.touchNow;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)ppSVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void RefreshContact()
	{
		ulong *puVar1;
		byte bVar2;
		char cVar3;
		bool bVar4;
		int iVar5;
		uint uVar6;
		Wardraft_Weapons_KnifeSettings_o *pWVar7;
		Wardraft_Combat_CorpseView_o *x;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_00;
		Il2CppObject *item;
		UnityEngine_Vector3_array *pUVar8;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar9;
		System_Collections_Generic_HashSet_object__o **ppSVar10;
		UnityEngine_Collider_array *pUVar11;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_Collider_o *c;
		System_Collections_Generic_List_object__o *__this_01;
		ulong uVar13;
		UnityEngine_Transform_o *__this_02;
		ulong uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float radius;
		UnityEngine_Vector3_o UVar18;

		ppSVar10 = &this.touchNow;
		if (*ppSVar10 != null) {
			System_Collections_Generic_HashSet<object>.Clear(*ppSVar10, Method_System_Collections_Generic_HashSet<object>_Clear__);
			if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Weapons_KnifeSettings.Get();
			if (pWVar7 != null) {
				radius = pWVar7.bladeHitRadius;
				uVar14 = 0;
				while (pUVar8 = this.now, pUVar8 != null) {
					if ((uint)pUVar8.Length <= uVar14) {
		LAB_027d3e30:
						ThrowIndexOutOfRangeException();
					}
					UVar18 = pUVar8[uVar14];
					if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar11 = Wardraft_Weapons_Knife.overlap;
					iVar5 = Wardraft_Weapons_Knife.get_HitboxMask(Wardraft_Weapons_Knife_TypeInfo);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					uVar6 = UnityEngine_Physics.OverlapSphereNonAlloc(UVar18,radius,pUVar11,iVar5,2);
					if (0 < (int)uVar6) {
						uVar13 = 0;
						do {
							if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar11 = Wardraft_Weapons_Knife.overlap;
							if (pUVar11 == null) goto LAB_027d3e2c;
							if ((uint)pUVar11.Length <= uVar13) goto LAB_027d3e30;
							pUVar12 = pUVar11[uVar13];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
							pUVar12 = 0x0;
							if (bVar4) {
								if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar11 = Wardraft_Weapons_Knife.overlap;
								if (pUVar11 == null) goto LAB_027d3e2c;
								if ((uint)pUVar11.Length <= uVar13) goto LAB_027d3e30;
								if (pUVar11[uVar13] == null) goto LAB_027d3e2c;
								pUVar12 =  UnityEngine_Component.GetComponent<object>(pUVar11[uVar13],  Method_UnityEngine_Component_GetComponent<Hitbox>__);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
							if (bVar4) {
								if (pUVar12 == null) goto LAB_027d3e2c;
								item = pUVar12[1].m_CachedPtr;
								if (item != null) {
									bVar2 = (Wardraft_Combat_PlayerCombatState_TypeInfo._2).naturalAligment;
									if ((bVar2 <= (item.klass._2).naturalAligment) && ((item.klass._2).typeHierarchy[(ulong)bVar2 - 1] == Wardraft_Combat_PlayerCombatState_TypeInfo)) {
										if (*ppSVar10 == null) goto LAB_027d3e2c;
										System_Collections_Generic_HashSet<object>.Add(*ppSVar10,item,  Method_System_Collections_Generic_HashSet<object>_Add__);
									}
								}
							}
							uVar13 = uVar13 + 1;
						} while (uVar6 != uVar13);
					}
					pUVar8 = this.now;
					if (pUVar8 == null) break;
					if ((uint)pUVar8.Length <= uVar14) goto LAB_027d3e30;
					UVar18 = pUVar8[uVar14];
					if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar11 = Wardraft_Weapons_Knife.overlap;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					uVar6 = UnityEngine_Physics.OverlapSphereNonAlloc(UVar18,radius,pUVar11,0x4000,1);
					if (0 < (int)uVar6) {
						uVar13 = 0;
						do {
							if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar11 = Wardraft_Weapons_Knife.overlap;
							if (pUVar11 == null) goto LAB_027d3e2c;
							if ((uint)pUVar11.Length <= uVar13) goto LAB_027d3e30;
							c = pUVar11[uVar13];
							if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							x = Wardraft_Combat_CorpseView.OfHeadCollider(c);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar4 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar4) {
								if (*ppSVar10 == null) goto LAB_027d3e2c;
								System_Collections_Generic_HashSet<object>.Add(*ppSVar10,x,  Method_System_Collections_Generic_HashSet<object>_Add__);
							}
							uVar13 = uVar13 + 1;
						} while (uVar6 != uVar13);
					}
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_01 =  Wardraft_Combat_Gore_GoreHeadView.Active;
					if (__this_01 == null) break;
					if (0 < __this_01._size) {
						iVar5 = 0;
						do {
							__this_00 =  System_Collections_Generic_List<object>.get_Item(__this_01,iVar5,  Method_System_Collections_Generic_List<GoreHeadView>_get_Item__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar4 = UnityEngine_Object.op_Inequality(__this_00,null);
							__this_02 = 0x0;
							if (bVar4) {
								if (__this_00 == null) goto LAB_027d3e2c;
								pUVar12 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(__this_00);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
								__this_02 = 0x0;
								if (bVar4) {
									__this_02 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(__this_00);
								}
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(__this_02,null);
							if (bVar4) {
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (__this_02 == null) goto LAB_027d3e2c;
								pWVar9 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
								UVar18 = UnityEngine_Transform.TransformPoint(__this_02,(pWVar9.Center).x,(pWVar9.Center).y,(pWVar9.Center).z);
								pUVar8 = this.now;
								if (pUVar8 == null) goto LAB_027d3e2c;
								if ((uint)pUVar8.Length <= uVar14) goto LAB_027d3e30;
								fVar15 = UVar18.x - pUVar8[uVar14].x;
								fVar16 = UVar18.y - pUVar8[uVar14].y;
								fVar17 = UVar18.z - pUVar8[uVar14].z;
								if (fVar15 * fVar15 + fVar16 * fVar16 + fVar17 * fVar17 <= (radius + 0.095) * (radius + 0.095)) {
									if (*ppSVar10 == null) goto LAB_027d3e2c;
									System_Collections_Generic_HashSet<object>.Add(*ppSVar10,__this_00,  Method_System_Collections_Generic_HashSet<object>_Add__);
								}
							}
							iVar5 = iVar5 + 1;
						} while (iVar5 < __this_01._size);
					}
					uVar14 = uVar14 + 1;
					if (uVar14 == 4) {
						ppSVar10 = &this.touching;
						*ppSVar10 = this.touchNow;
						if (iRam0000000006032b30 != 0) {
							puVar1 = (ulong *)(((ulong)ppSVar10 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
							do {
								cVar3 = '\x01';
								bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
								if (bVar4) {
									*puVar1 = *puVar1 | 1L << ((ulong)ppSVar10 >> 0xc & 0x3f);
									cVar3 = ExclusiveMonitorsStatus();
								}
							} while (cVar3 != '\0');
						}
						return;
					}
				}
			}
		}
		LAB_027d3e2c:
		ThrowNullReferenceException();
	}

	public bool InContactWith(object o)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		int iVar4;
		System_Collections_Generic_HashSet_object__o *pSVar5;
		VirtualInvokeData *pVVar6;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		Il2CppClass *pIVar7;
		System_Int32_array *pSVar8;
		ulonglong uVar9;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar10;
		ulong uVar11;
		int *piVar12;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar13;
		Il2CppObject *pIVar14;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar15;
		uint uVar16;
		int iVar17;

		pMVar3 = Method_System_Collections_Generic_HashSet<object>_Contains__;
		pSVar5 = this.touching;
		if (pSVar5._buckets != null) {
			iVar4 = FUN_0469ccb8(pSVar5,o,*(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<object>_Contains__ + 0x20) + 0xc0) + 0xb0));
			pSVar8 = pSVar5._buckets;
			if (pSVar8 == null) {
		LAB_04698560:
				ThrowNullReferenceException();
			}
			uVar16 = (uint)pSVar8.Length;
			iVar17 = 0;
			if (uVar16 != 0) {
				iVar17 = iVar4 / (int)uVar16;
			}
			uVar2 = iVar4 - iVar17 * uVar16;
			if (uVar16 <= uVar2) {
		LAB_04698520:
				ThrowIndexOutOfRangeException();
			}
			uVar16 = pSVar8[(int)uVar2] - 1;
			if (-1 < (int)uVar16) {
				pSVar15 = pSVar5._slots;
				if (pSVar15 == null) goto LAB_04698560;
				uVar9 = pSVar15.Length;
				iVar17 = 0;
				do {
					if ((uint)uVar9 <= uVar16) goto LAB_04698520;
					if (pSVar15[uVar16].hashCode == iVar4) {
						pSVar13 = pSVar5._comparer;
						if (pSVar13 == null) goto LAB_04698560;
						pIVar7 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x20);
						pIVar14 = pSVar15[uVar16].value;
						if (((pIVar7._2).field_0x6d & 1) == 0) {
							pIVar7 = func_0x025e34b4(pIVar7);
						}
						pSVar10 = pSVar13.klass;
						uVar1._0_1_ = (pSVar10._2).rank;
						uVar1._1_1_ = (pSVar10._2).minimumAlignment;
						uVar11 = (ulong)uVar1;
						if (uVar11 != 0) {
							piVar12 = &((pSVar10._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == pIVar7) {
									pVVar6 = pSVar10.vtable + *piVar12;
									goto LAB_046984bc;
								}
								uVar11 = uVar11 - 1;
								piVar12 = piVar12 + 4;
							} while (uVar11 != 0);
						}
						pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar13,pIVar7,0);
		LAB_046984bc:
						uVar11 = (*pVVar6.methodPtr)(pSVar13,pIVar14,o,pVVar6.method);
						if ((uVar11 & 1) != 0) {
							return true;
						}
						uVar9 = pSVar15.Length;
					}
					if ((int)(uint)uVar9 <= iVar17) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						__this_00 = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(__this_00,message);
						FUN_02600b5c(__this_00,pMVar3);
					}
					if ((uint)uVar9 <= uVar16) goto LAB_04698520;
					uVar16 = pSVar15[uVar16].next;
					iVar17 = iVar17 + 1;
				} while (-1 < (int)uVar16);
			}
		}
		return false;
	}

	private void FindHitsInner(Vector3[] last, Vector3[] now, Vector3 motion, HandGrabber hand)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		uint uVar4;
		Wardraft_Weapons_KnifeSettings_o *pWVar5;
		UnityEngine_Collider_o *pUVar6;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar7;
		VirtualInvokeData *pVVar8;
		Wardraft_Interaction_HandGrabber_o *method_00;
		MethodInfo *pMVar9;
		UnityEngine_Vector3_o *pUVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		Il2CppClass *pIVar12;
		ulong uVar13;
		int *piVar14;
		float *pfVar15;
		long lVar16;
		ulong uVar17;
		float *pfVar18;
		UnityEngine_RaycastHit_array *pUVar19;
		UnityEngine_Collider_array *pUVar20;
		ulong uVar21;
		ulong uVar22;
		UnityEngine_Vector3_o *pUVar23;
		float fVar24;
		float radius;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		undefined4 uVar29;
		float fVar30;
		float fVar31;
		ulong uVar32;
		undefined4 uVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		UnityEngine_Vector3_o UVar39;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o direction_00;

		fVar30 = motion.z;
		fVar28 = motion.y;
		fVar24 = motion.x;
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Weapons_KnifeSettings.Get();
		if ((pWVar5 != null) && (now != null)) {
			radius = pWVar5.bladeHitRadius;
			fVar25 = fVar30 * fVar30 + fVar24 * fVar24 + fVar28 * fVar28;
			fVar26 = SQRT(fVar25);
			uVar22 = 0;
			do {
				if ((uint)now.Length <= uVar22) {
		LAB_027d4b0c:
					ThrowIndexOutOfRangeException();
				}
				pUVar23 = now.m_Items + uVar22;
				fVar34 = pUVar23.x;
				pfVar15 = &now[uVar22].y;
				fVar36 = *pfVar15;
				pfVar18 = &now[uVar22].z;
				fVar35 = *pfVar18;
				if (last == null) break;
				if ((uint)last.Length <= uVar22) goto LAB_027d4b0c;
				pUVar10 = last.m_Items + uVar22;
				fVar27 = pUVar10.x;
				fVar37 = last[uVar22].y;
				fVar38 = last[uVar22].z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar34 = fVar34 - fVar27;
				fVar36 = fVar36 - fVar37;
				fVar35 = fVar35 - fVar38;
				fVar27 = SQRT(fVar34 * fVar34 + fVar36 * fVar36 + fVar35 * fVar35);
				if (0.0001 < fVar27) {
					if ((uint)last.Length <= uVar22) goto LAB_027d4b0c;
					UVar39 = *pUVar10;
					if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar19 = Wardraft_Weapons_Knife.sweep;
					iVar3 = Wardraft_Weapons_Knife.get_HitboxMask(Wardraft_Weapons_Knife_TypeInfo);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					direction.x = fVar34 / fVar27;
					direction.y = fVar36 / fVar27;
					direction.z = fVar35 / fVar27;
					pMVar9 = 0x0;
					uVar4 = UnityEngine_Physics.SphereCastNonAlloc(UVar39,radius,direction,pUVar19,fVar27,iVar3,2);
					if (0 < (int)uVar4) {
						uVar21 = 0;
						lVar16 = 0x20;
						do {
							if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar19 = Wardraft_Weapons_Knife.sweep;
							if (pUVar19 == null) goto LAB_027d4b10;
							if ((uint)pUVar19.Length <= uVar21) goto LAB_027d4b0c;
							pUVar6 = UnityEngine_RaycastHit.get_collider( ((long)pUVar19.m_Items + lVar16 + -0x20));
							pUVar19 = Wardraft_Weapons_Knife.sweep;
							if (pUVar19 == null) goto LAB_027d4b10;
							if ((uint)pUVar19.Length <= uVar21) goto LAB_027d4b0c;
							UVar39 = UnityEngine_RaycastHit.get_point( ((long)pUVar19.m_Items + lVar16 + -0x20));
							if (UVar39.z * UVar39.z + UVar39.x * UVar39.x + UVar39.y * UVar39.y <= 0.0) {
		LAB_027d44b0:
								if ((uint)now.Length <= uVar22) goto LAB_027d4b0c;
								fVar37 = pUVar23.x;
								fVar38 = *pfVar15;
								fVar31 = *pfVar18;
							}
							else {
								if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar19 = Wardraft_Weapons_Knife.sweep;
								if (pUVar19 == null) goto LAB_027d4b10;
								if ((uint)pUVar19.Length <= uVar21) goto LAB_027d4b0c;
								fVar37 = UnityEngine_RaycastHit.get_distance( ((long)pUVar19.m_Items + lVar16 + -0x20));
								if (fVar37 <= 0.0) goto LAB_027d44b0;
								if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar19 = Wardraft_Weapons_Knife.sweep;
								if (pUVar19 == null) goto LAB_027d4b10;
								if ((uint)pUVar19.Length <= uVar21) goto LAB_027d4b0c;
								UVar39 = UnityEngine_RaycastHit.get_point( ((long)pUVar19.m_Items + lVar16 + -0x20));
								fVar31 = UVar39.z;
								fVar38 = UVar39.y;
								fVar37 = UVar39.x;
							}
							if (this == null) goto LAB_027d4b10;
							UVar39.y = fVar38;
							UVar39.x = fVar37;
							UVar39.z = fVar31;
							Wardraft_Weapons_Knife.Consider(this,pUVar6,UVar39,motion,hand,pMVar9);
							uVar21 = uVar21 + 1;
							lVar16 = lVar16 + 0x2c;
						} while (uVar4 != uVar21);
					}
				}
				if ((uint)now.Length <= uVar22) goto LAB_027d4b0c;
				UVar39 = *pUVar23;
				if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar20 = Wardraft_Weapons_Knife.overlap;
				iVar3 = Wardraft_Weapons_Knife.get_HitboxMask(Wardraft_Weapons_Knife_TypeInfo);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				pMVar9 = 0x0;
				uVar4 = UnityEngine_Physics.OverlapSphereNonAlloc(UVar39,radius,pUVar20,iVar3,2);
				if (0 < (int)uVar4) {
					uVar21 = 0;
					do {
						if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar20 = Wardraft_Weapons_Knife.overlap;
						if (pUVar20 == null) goto LAB_027d4b10;
						if (((uint)pUVar20.Length <= uVar21) || ((uint)now.Length <= uVar22)) goto LAB_027d4b0c;
						Wardraft_Weapons_Knife.Consider(this,pUVar20[uVar21],*pUVar23,motion,hand,pMVar9);
						uVar21 = uVar21 + 1;
					} while (uVar4 != uVar21);
				}
				if ((uint)now.Length <= uVar22) goto LAB_027d4b0c;
				UVar39 = *pUVar23;
				if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar20 = Wardraft_Weapons_Knife.overlap;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				method_00 = 0x1;
				pMVar9 = 0x0;
				uVar4 = UnityEngine_Physics.OverlapSphereNonAlloc(UVar39,radius,pUVar20,0x4000,1);
				if (0 < (int)uVar4) {
					uVar21 = 0;
					do {
						if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar20 = Wardraft_Weapons_Knife.overlap;
						if (pUVar20 == null) goto LAB_027d4b10;
						if (((uint)pUVar20.Length <= uVar21) || ((uint)now.Length <= uVar22)) goto LAB_027d4b0c;
						method_00 = hand;
						Wardraft_Weapons_Knife.ConsiderCorpse(this,pUVar20[uVar21],*pUVar23,motion,hand,pMVar9);
						uVar21 = uVar21 + 1;
					} while (uVar4 != uVar21);
				}
				if ((uint)now.Length <= uVar22) goto LAB_027d4b0c;
				Wardraft_Weapons_Knife.ConsiderLooseHeads(this,*pUVar23,radius,motion,hand,method_00);
				if (0.0001 < fVar27) {
					if ((uint)last.Length <= uVar22) goto LAB_027d4b0c;
					UVar39 = *pUVar10;
					if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar19 = Wardraft_Weapons_Knife.sweep;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					direction_00.x = fVar34 / fVar27;
					direction_00.y = fVar36 / fVar27;
					direction_00.z = fVar35 / fVar27;
					uVar32 = 0;
					uVar21 = 0;
					uVar4 = UnityEngine_Physics.SphereCastNonAlloc(UVar39,radius,direction_00,pUVar19,fVar27,1,1);
					if (0 < (int)uVar4) {
						uVar17 = 0;
						do {
							if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar19 = Wardraft_Weapons_Knife.sweep;
							if (pUVar19 == null) goto LAB_027d4b10;
							if ((uint)pUVar19.Length <= uVar17) goto LAB_027d4b0c;
							x =  UnityEngine_RaycastHit.get_collider(pUVar19.m_Items + uVar17);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar2) {
								if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar19 = Wardraft_Weapons_Knife.sweep;
								if (pUVar19 == null) goto LAB_027d4b10;
								if ((uint)pUVar19.Length <= uVar17) goto LAB_027d4b0c;
								pUVar6 = UnityEngine_RaycastHit.get_collider(pUVar19.m_Items + uVar17);
								if (pUVar6 == null) goto LAB_027d4b10;
								pIVar7 = UnityEngine_Component.GetComponent<object>(pUVar6,  Method_UnityEngine_Component_GetComponent<IMeleeBreakable>__);
								uVar33 = (undefined4)(uVar32 >> 0x20);
								uVar29 = (undefined4)(uVar21 >> 0x20);
								if (pIVar7 != null) {
									if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar19 = Wardraft_Weapons_Knife.sweep;
									if (pUVar19 == null) goto LAB_027d4b10;
									if ((uint)pUVar19.Length <= uVar17) goto LAB_027d4b0c;
									fVar34 = UnityEngine_RaycastHit.get_distance(pUVar19.m_Items + uVar17);
									if (fVar34 <= 0.0) {
										if ((uint)now.Length <= uVar22) goto LAB_027d4b0c;
										fVar34 = pUVar23.x;
										uVar21 = (ulong)(uint)*pfVar15;
										uVar32 = (ulong)(uint)*pfVar18;
									}
									else {
										if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar19 = Wardraft_Weapons_Knife.sweep;
										if (pUVar19 == null) goto LAB_027d4b10;
										if ((uint)pUVar19.Length <= uVar17) goto LAB_027d4b0c;
										UVar39 = UnityEngine_RaycastHit.get_point(pUVar19.m_Items + uVar17);
										uVar32 = CONCAT44(uVar33,UVar39.z);
										uVar21 = CONCAT44(uVar29,UVar39.y);
										fVar34 = UVar39.x;
									}
									fVar36 = direction_00.x;
									fVar35 = direction_00.y;
									fVar27 = direction_00.z;
									if (1e-08 < fVar25) {
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar36 = fVar24 / fVar26;
										fVar35 = fVar28 / fVar26;
										fVar27 = fVar30 / fVar26;
										if (fVar26 <= 1e-05) {
											pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar36 = (pUVar11.zeroVector).x;
											fVar35 = (pUVar11.zeroVector).y;
											fVar27 = (pUVar11.zeroVector).z;
										}
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Equality(hand,null);
									pIVar12 = pIVar7.klass;
									uVar1._0_1_ = (pIVar12._2).rank;
									uVar1._1_1_ = (pIVar12._2).minimumAlignment;
									uVar13 = (ulong)uVar1;
									if (uVar13 != 0) {
										piVar14 = &((pIVar12._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Effects_IMeleeBreakable_TypeInfo) {
												pVVar8 = pIVar12.vtable + *piVar14;
												goto LAB_027d4a7c;
											}
											uVar13 = uVar13 - 1;
											piVar14 = piVar14 + 4;
										} while (uVar13 != 0);
									}
									pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pIVar7,Wardraft_Effects_IMeleeBreakable_TypeInfo,0);
		LAB_027d4a7c:
									(*pVVar8.methodPtr) (fVar34,uVar21,uVar32,fVar36,fVar35,fVar27,pIVar7,bVar2,pVVar8.method);
									this._BreakablesHit_k__BackingField = this._BreakablesHit_k__BackingField + 1;
								}
							}
							uVar17 = uVar17 + 1;
						} while (uVar17 != uVar4);
					}
				}
				uVar22 = uVar22 + 1;
				if (uVar22 == 4) {
					return;
				}
			} while( true );
		}
		LAB_027d4b10:
		ThrowNullReferenceException();
	}

	private static int get_WorldMask()
	{
		return 1;
	}

	private void Consider(Collider c, Vector3 point, Vector3 motion, HandGrabber hand)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		byte bVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *pSVar3;
		Wardraft_Combat_Gore_GoreHit_o gore;
		Wardraft_Combat_Gore_GoreFx_o *__this_01;
		Wardraft_Weapons_KnifeSettings_o *pWVar4;
		Wardraft_Loading_PlayerReady_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar5;
		MethodInfo *in_x4;
		uint uVar6;
		System_Object_array *pSVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		Wardraft_Weapons_Knife_StaticFields *pWVar9;
		Wardraft_Combat_Hitbox_o *hitbox;
		Wardraft_Weapons_KnifeBlood_o *x;
		Wardraft_Combat_PlayerCombatState_o *__this_02;
		System_Collections_Generic_Dictionary_PlayerCombatState__float__o *__this_03;
		Wardraft_Combat_CombatNetwork_o *__this_04;
		int iVar10;
		Wardraft_Network_Items_NetworkedGrabbable_o *x_00;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o normal;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o worldDir;
		UnityEngine_XR_InputDevice_o UVar19;
		float fStack_b0;
		float fStack_a8;
		float fStack_a4;

		fVar12 = motion.z;
		fStack_a8 = motion.y;
		fStack_a4 = motion.x;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(c,null);
		hitbox = 0x0;
		if (bVar2) {
			if (c == null) goto LAB_027d5640;
			hitbox =  UnityEngine_Component.GetComponent<object>(c, Method_UnityEngine_Component_GetComponent<Hitbox>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(hitbox,null);
		__this_02 = 0x0;
		if (bVar2) {
			if (hitbox == null) goto LAB_027d5640;
			__this_02 = hitbox.owner;
			if (__this_02 != null) {
				bVar1 = (Wardraft_Combat_PlayerCombatState_TypeInfo._2).naturalAligment;
				if (bVar1 <= ((__this_02.klass)._2).naturalAligment) {
					if (((__this_02.klass)._2).typeHierarchy[(ulong)bVar1 - 1] != Wardraft_Combat_PlayerCombatState_TypeInfo) {
						__this_02 = 0x0;
					}
					goto LAB_027d4d04;
				}
			}
			__this_02 = 0x0;
		}
		LAB_027d4d04:
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_02,null);
		if (bVar2) {
			return;
		}
		if (__this_02 == null) goto LAB_027d5640;
		if (__this_02._IsLocal_k__BackingField != false) {
			return;
		}
		if (__this_02._IsDead_k__BackingField != false) {
			return;
		}
		bVar2 = Wardraft_Combat_PlayerCombatState.get_IsProtected(__this_02);
		if (bVar2) {
			return;
		}
		if (__this_02._Network_k__BackingField == null) {
			return;
		}
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Weapons_Knife.hitThisStep;
		if (pSVar3 == null) goto LAB_027d5640;
		bVar2 = System_Collections_Generic_List<object>.Contains(pSVar3,__this_02, Method_System_Collections_Generic_List<object>_Contains__);
		if (bVar2) {
			return;
		}
		if (this.touchNow == null) goto LAB_027d5640;
		System_Collections_Generic_HashSet<object>.Add(this.touchNow,__this_02, Method_System_Collections_Generic_HashSet<object>_Add__);
		if (this.touching == null) goto LAB_027d5640;
		bVar2 = System_Collections_Generic_HashSet<object>.Contains(this.touching,__this_02,  Method_System_Collections_Generic_HashSet<object>_Contains__);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar5 = Method_System_Collections_Generic_List<object>_Add__;
		pSVar3 = Wardraft_Weapons_Knife.hitThisStep;
		if (pSVar3 == null) goto LAB_027d5640;
		pSVar7 = pSVar3._items;
		pSVar3._version = pSVar3._version + 1;
		if (pSVar7 == null) goto LAB_027d5640;
		uVar6 = pSVar3._size;
		if (uVar6 < (uint)pSVar7.Length) {
			pSVar3._size = uVar6 + 1;
			pSVar7[(int)uVar6] = __this_02;
			func_0x026009b8(pSVar7.m_Items + (int)uVar6,__this_02);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar3,__this_02, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
		}
		__this_03 = this.lastHitTime;
		fVar11 = UnityEngine_Time.get_time();
		if (__this_03 == null) goto LAB_027d5640;
		System_Collections_Generic_Dictionary<object,_float>.set_Item(__this_03, __this_02,fVar11,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_set_Item__);
		this._Hits_k__BackingField = this._Hits_k__BackingField + 1;
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar10 = Wardraft_Weapons_Knife._AllHits_k__BackingField;
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_Knife._AllHits_k__BackingField = iVar10 + 1;
		fVar11 = fVar12 * fVar12 + fStack_a4 * fStack_a4 + fStack_a8 * fStack_a8;
		if (fVar11 <= 1e-08) {
			if (this.bladeTip == null) goto LAB_027d5640;
			UVar17 = UnityEngine_Transform.get_position(this.bladeTip);
			if (this.bladeBase == null) goto LAB_027d5640;
			UVar18 = UnityEngine_Transform.get_position(this.bladeBase);
			fStack_a4 = UVar17.x - UVar18.x;
			fStack_a8 = UVar17.y - UVar18.y;
			fVar12 = UVar17.z - UVar18.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar11 = SQRT(fVar12 * fVar12 + fStack_a4 * fStack_a4 + fStack_a8 * fStack_a8);
			if (fVar11 <= 1e-05) goto LAB_027d5038;
			fStack_a4 = fStack_a4 / fVar11;
			fStack_a8 = fStack_a8 / fVar11;
			fVar12 = fVar12 / fVar11;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar11 = SQRT(fVar11);
			if (fVar11 <= 1e-05) {
		LAB_027d5038:
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fStack_a4 = (pUVar8.zeroVector).x;
				fStack_a8 = (pUVar8.zeroVector).y;
				fVar12 = (pUVar8.zeroVector).z;
			}
			else {
				fStack_a4 = fStack_a4 / fVar11;
				fStack_a8 = fStack_a8 / fVar11;
				fVar12 = fVar12 / fVar11;
			}
		}
		if (this.bladeTip != null) {
			UVar17 = UnityEngine_Transform.get_position(this.bladeTip);
			if (this.bladeBase != null) {
				UVar18 = UnityEngine_Transform.get_position(this.bladeBase);
				fStack_b0 = UVar17.x - UVar18.x;
				fVar16 = UVar17.y - UVar18.y;
				fVar11 = UVar17.z - UVar18.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar13 = SQRT(fVar11 * fVar11 + fStack_b0 * fStack_b0 + fVar16 * fVar16);
				if (fVar13 <= 1e-05) {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fStack_b0 = (pUVar8.zeroVector).x;
					fVar16 = (pUVar8.zeroVector).y;
					fVar11 = (pUVar8.zeroVector).z;
				}
				else {
					fStack_b0 = fStack_b0 / fVar13;
					fVar16 = fVar16 / fVar13;
					fVar11 = fVar11 / fVar13;
				}
				if (hitbox != null) {
					UVar17.y = fStack_a8;
					UVar17.x = fStack_a4;
					UVar17.z = fVar12;
					gore = Wardraft_Weapons_Knife.GoreOf(this,__this_02,hitbox.zone == 1,point,UVar17,motion,hand,in_x4);
					__this_04 = __this_02._Network_k__BackingField;
					x_00 = this._Item_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar2) {
						if (this._Item_k__BackingField == null) goto LAB_027d5640;
						iVar10 = this._Item_k__BackingField.itemId;
					}
					else {
						iVar10 = 0;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(hand,null);
					if (__this_04 != null) {
						fVar11 = fVar12 * fVar11 + fStack_a4 * fStack_b0 + fStack_a8 * fVar16;
						UVar18.y = point.y - fStack_a8 * 0.3;
						UVar18.x = point.x - fStack_a4 * 0.3;
						UVar18.z = point.z - fVar12 * 0.3;
						normal.y = -fStack_a8;
						normal.x = -fStack_a4;
						normal.z = -fVar12;
						Wardraft_Combat_CombatNetwork.ReportMelee(__this_04,__this_02,hitbox,point,normal,UVar18,iVar10,bVar2,gore,0.6 < fVar11);
						pMVar5 = extraout_x1;
						if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar5 = extraout_x1_00;
						}
						Wardraft_Weapons_Knife.PlayFlesh(point,0.6 < fVar11,pMVar5);
						if ((hitbox.zone == 1) && (bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_Active(), bVar2)) {
							if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = Wardraft_Combat_Gore_GoreFx.get_Exists();
							if (bVar2) {
								if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								__this_01 = Wardraft_Combat_Gore_GoreFx.instance;
								if (__this_01 == null) goto LAB_027d5640;
								dir.y = -fStack_a8;
								dir.x = -fStack_a4;
								dir.z = -fVar12;
								Wardraft_Combat_Gore_GoreFx.Burst(__this_01,point,dir,0.55,0,1,__this_02._Actor_k__BackingField);
							}
						}
						uVar6 = (Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished;
						if (uVar6 == 0) {
							func_0x02600b6c();
							uVar6 = (Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished;
						}
						pWVar9 = Wardraft_Weapons_Knife_TypeInfo.static_fields;
						bVar1 = hitbox.zone;
						iVar10 = pWVar9.HeadStabs;
						if (uVar6 == 0) {
							func_0x02600b6c();
							pWVar9 = Wardraft_Weapons_Knife_TypeInfo.static_fields;
						}
						pWVar9.HeadStabs = iVar10 + (uint)(bVar1 == 1);
						x = this.blood;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar5 = 0x0;
							bVar2 = UnityEngine_Object.op_Inequality(hand,null);
							if ((bVar2) && (bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_Active(), bVar2))
							{
								if (this.bladeTip == null) goto LAB_027d5640;
								UVar17 = UnityEngine_Transform.get_position(this.bladeTip);
								if (this.bladeBase == null) goto LAB_027d5640;
								UVar18 = UnityEngine_Transform.get_position(this.bladeBase);
								fVar16 = UVar17.x - UVar18.x;
								fVar13 = UVar17.y - UVar18.y;
								fVar15 = UVar17.z - UVar18.z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar14 = SQRT(fVar15 * fVar15 + fVar16 * fVar16 + fVar13 * fVar13);
								if (fVar14 <= 1e-05) {
									pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar16 = (pUVar8.zeroVector).x;
									fVar13 = (pUVar8.zeroVector).y;
									fVar15 = (pUVar8.zeroVector).z;
								}
								else {
									fVar16 = fVar16 / fVar14;
									fVar13 = fVar13 / fVar14;
									fVar15 = fVar15 / fVar14;
								}
								if (this.bladeTip == null) goto LAB_027d5640;
								UVar17 = UnityEngine_Transform.get_position(this.bladeTip);
								if (this.blood == null) goto LAB_027d5640;
								worldDir.y = fStack_a8;
								worldDir.x = fStack_a4;
								worldDir.z = fVar12;
								Wardraft_Weapons_KnifeBlood.Stain(this.blood,point,worldDir,0.6 < fVar11, fVar15 * (UVar17.z - point.z) + fVar16 * (UVar17.x - point.x) + fVar13 * (UVar17.y - point.y) + 0.02,pMVar5);
							}
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(hand,null);
						if (!bVar2) {
							return;
						}
						if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
						if (pWVar4 != null) {
							fVar12 = pWVar4.hitAmplitude;
							pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
							if ((pWVar4 != null) && (hand != null)) {
								fVar11 = pWVar4.hitDuration;
								method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
								if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								bVar2 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
								if (bVar2) {
									if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
								}
								else {
									__this_00 = &hand.device;
									bVar2 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
									if (!bVar2) {
										UVar19 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(hand.handNode);
										hand.device = UVar19;
									}
									bVar2 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
									if (bVar2) {
										UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,fVar12,fVar11);
									}
									hand._HapticsSent_k__BackingField = hand._HapticsSent_k__BackingField + 1;
								}
								return;
							}
						}
					}
				}
			}
		}
		LAB_027d5640:
		ThrowNullReferenceException();
	}

	private GoreHit GoreOf(PlayerCombatState victim, bool headZone, Vector3 point, Vector3 dir, Vector3 motion, HandGrabber hand)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		Wardraft_Combat_Gore_GoreHit_o WVar9;
		Wardraft_Combat_Gore_GoreHit_o WVar11;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar12;
		Wardraft_Combat_Gore_GoreHit_o WVar13;
		ulong uVar14;
		MethodInfo *method_00;
		undefined8 uVar15;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		UnityEngine_Vector3_StaticFields *pUVar16;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Combat_PlayerHitboxes_o *x;
		float fVar17;
		double extraout_d0;
		double dVar18;
		float fVar20;
		float fVar21;
		double dVar22;
		float fVar23;
		float fVar24;
		int iVar25;
		float fVar26;
		float fVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o direction;
		float fStack_88;
		float fStack_84;
		Wardraft_Combat_Gore_GoreHit_o WVar10;
		UnityEngine_Vector3_o position_00;
		float fVar19;

		UVar30.z = point.z;
		UVar30.y = point.y;
		fStack_84 = point.x;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(victim,null);
		__this_00 = 0x0;
		if (bVar2) {
			if (victim == null) goto LAB_027d6ae0;
			x = victim.hitboxes;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			__this_00 = 0x0;
			if (bVar2) {
				if (victim.hitboxes == null) goto LAB_027d6ae0;
				__this_00 = Wardraft_Combat_PlayerHitboxes.Bone(victim.hitboxes,0);
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar2) {
			WVar10.kind = 0;
			WVar10.energy = 0;
			WVar10.px = 0;
			WVar10.py = 0;
			WVar10.pz = 0;
			WVar10.dx = 0;
			WVar10.dy = 0;
			WVar10.dz = 0;
			return WVar10;
		}
		if (this.bladeTip == null) {
		LAB_027d6ae0:
			ThrowNullReferenceException();
		}
		fStack_88 = dir.y;
		UVar28 = UnityEngine_Transform.get_position(this.bladeTip);
		if (this.bladeBase == null) goto LAB_027d6ae0;
		UVar29 = UnityEngine_Transform.get_position(this.bladeBase);
		fVar23 = UVar28.x - UVar29.x;
		fVar21 = UVar28.y - UVar29.y;
		fVar20 = UVar28.z - UVar29.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar17 = SQRT(fVar20 * fVar20 + fVar23 * fVar23 + fVar21 * fVar21);
		if (fVar17 <= 1e-05) {
			pUVar16 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar23 = (pUVar16.zeroVector).x;
			fVar21 = (pUVar16.zeroVector).y;
			fVar20 = (pUVar16.zeroVector).z;
		}
		else {
			fVar23 = fVar23 / fVar17;
			fVar21 = fVar21 / fVar17;
			fVar20 = fVar20 / fVar17;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(hand,null);
		if (bVar2) {
			fVar17 = this.smoothSpeed;
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar28.y = fVar21;
			UVar28.x = fVar23;
			UVar28.z = fVar20;
			UVar30.x = fStack_84;
			bVar2 = Wardraft_Combat_Gore_GoreSystem.IsNeckSlice(victim,UVar30,motion,fVar17,UVar28);
			if (!bVar2) goto LAB_027d6a4c;
			if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			direction.y = fStack_88;
			direction.x = dir.x;
			Wardraft_Weapons_Knife.NeckSlices = Wardraft_Weapons_Knife.NeckSlices + 1;
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar20 = fStack_84;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
			if (bVar2) {
				WVar13.kind = 0;
				WVar13.energy = 0;
				WVar13.px = 0;
				WVar13.py = 0;
				WVar13.pz = 0;
				WVar13.dx = 0;
				WVar13.dy = 0;
				WVar13.dz = 0;
				return WVar13;
			}
			position_00.y = UVar30.y;
			position_00.x = fVar20;
			position_00.z = UVar30.z;
			UVar30 = UnityEngine_Transform.InverseTransformPoint(__this_00,position_00);
			fVar19 = UVar30.z;
			fVar17 = UVar30.y;
			fVar23 = UVar30.x;
			direction.z = dir.z;
			UVar30 = UnityEngine_Transform.InverseTransformDirection(__this_00,direction);
			fVar24 = UVar30.z;
			fVar26 = UVar30.y;
			fVar21 = UVar30.x;
			uVar14 = 3;
			fVar20 = 255.0;
		}
		else {
		LAB_027d6a4c:
			UVar29.y = fStack_88;
			UVar29.x = dir.x;
			if (!headZone) {
				WVar9.kind = 0;
				WVar9.energy = 0;
				WVar9.px = 0;
				WVar9.py = 0;
				WVar9.pz = 0;
				WVar9.dx = 0;
				WVar9.dy = 0;
				WVar9.dz = 0;
				return WVar9;
			}
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar20 = fStack_84;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
			if (bVar2) {
				WVar11.kind = 0;
				WVar11.energy = 0;
				WVar11.px = 0;
				WVar11.py = 0;
				WVar11.pz = 0;
				WVar11.dx = 0;
				WVar11.dy = 0;
				WVar11.dz = 0;
				return WVar11;
			}
			pWVar12 = Wardraft_Combat_Gore_GoreSettings.Get();
			iVar25 = pWVar12.stabEnergy;
			position.y = UVar30.y;
			position.x = fVar20;
			position.z = UVar30.z;
			UVar30 = UnityEngine_Transform.InverseTransformPoint(__this_00,position);
			fVar19 = UVar30.z;
			fVar17 = UVar30.y;
			fVar23 = UVar30.x;
			UVar29.z = dir.z;
			UVar30 = UnityEngine_Transform.InverseTransformDirection(__this_00,UVar29);
			fVar24 = UVar30.z;
			fVar26 = UVar30.y;
			fVar21 = UVar30.x;
			fVar20 = (float)iVar25;
			uVar14 = 2;
		}
		uVar15 = 0;
		fVar27 = fVar24 * fVar24 + fVar21 * fVar21 + fVar26 * fVar26;
		if (fVar27 <= 1e-08) {
			pUVar16 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar21 = (pUVar16.forwardVector).x;
			fVar26 = (pUVar16.forwardVector).y;
			fVar24 = (pUVar16.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar15 = extraout_x1_00;
			}
			fVar27 = SQRT(fVar27);
			if (fVar27 <= 1e-05) {
				pUVar16 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar21 = (pUVar16.zeroVector).x;
				fVar26 = (pUVar16.zeroVector).y;
				fVar24 = (pUVar16.zeroVector).z;
			}
			else {
				fVar21 = fVar21 / fVar27;
				fVar26 = fVar26 / fVar27;
				fVar24 = fVar24 / fVar27;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar22 = (double)fVar20;
		method_00 = func_0x05699b50(dVar22,&fStack_88);
		if (0.0 <= fVar20) {
			if (extraout_d0 != 0.5) {
				dVar22 = (double)(long)(dVar22 + 0.5);
				goto LAB_02c4a4f0;
			}
			dVar18 = 1.0;
		}
		else {
			if (extraout_d0 != -0.5) {
				dVar22 = (double)(long)(dVar22 + -0.5);
				goto LAB_02c4a4f0;
			}
			dVar18 = -1.0;
		}
		dVar22 = (double)CONCAT44(fStack_84,fStack_88);
		if (((long)dVar22 & 1U) != 0) {
			dVar22 = dVar22 + dVar18;
		}
		LAB_02c4a4f0:
		uVar1 = 0x80000000;
		if (dVar22 != INFINITY) {
			uVar1 = (int)dVar22;
		}
		if (0xfe < (int)uVar1) {
			uVar1 = 0xff;
		}
		bVar3 = Wardraft_Combat_Gore_GoreHit.Q(fVar23 / 0.002,method_00);
		bVar4 = Wardraft_Combat_Gore_GoreHit.Q(fVar17 / 0.002,(ulong)bVar3);
		bVar5 = Wardraft_Combat_Gore_GoreHit.Q(fVar19 / 0.002,(ulong)bVar4);
		bVar6 = Wardraft_Combat_Gore_GoreHit.Q(fVar21 * 127.0,(ulong)bVar5);
		bVar7 = Wardraft_Combat_Gore_GoreHit.Q(fVar26 * 127.0,(ulong)bVar6);
		bVar8 = Wardraft_Combat_Gore_GoreHit.Q(fVar24 * 127.0,(ulong)bVar7);
		return (Wardraft_Combat_Gore_GoreHit_o) (uVar14 | (long)(ulong)bVar3 << 0x10 | (long)(ulong)bVar4 << 0x18 | (long)(ulong)bVar5 << 0x20 | (long)(ulong)bVar6 << 0x28 | (long)(ulong)bVar7 << 0x30 | (ulong)bVar8 << 0x38 | (ulong)((uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU) & 0xff) << 8));
	}

	private void ConsiderCorpse(Collider c, Vector3 point, Vector3 motion, HandGrabber hand)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Combat_CorpseView_o *__this_00;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_01;
		UnityEngine_Object_o *x;
		System_Collections_Generic_List_object__o *pSVar3;
		Wardraft_Weapons_KnifeSettings_o *pWVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar6;
		System_Object_array *pSVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		Wardraft_Combat_PlayerCombatState_o *owner;
		System_Collections_Generic_Dictionary_CorpseView__float__o *__this_02;
		Wardraft_Combat_PlayerHitboxes_o *x_00;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		Wardraft_Combat_Gore_GoreHit_o WStack_88;

		fVar10 = motion.z;
		fVar11 = motion.y;
		fVar12 = motion.x;
		WStack_88.kind = 0;
		WStack_88.energy = 0;
		WStack_88.px = 0;
		WStack_88.py = 0;
		WStack_88.pz = 0;
		WStack_88.dx = 0;
		WStack_88.dy = 0;
		WStack_88.dz = 0;
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_CorpseView.OfHeadCollider(c);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		owner = 0x0;
		if (bVar2) {
			if (__this_00 == null) goto LAB_027d5c6c;
			owner = __this_00._Owner_k__BackingField;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(owner,null);
		if (bVar2) {
			return;
		}
		if (owner == null) goto LAB_027d5c6c;
		if (owner._IsLocal_k__BackingField != false) {
			return;
		}
		if (owner._Network_k__BackingField == null) {
			return;
		}
		if (owner._IsDead_k__BackingField == false) {
			return;
		}
		if (__this_00 == null) goto LAB_027d5c6c;
		__this_01 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar2) {
			if (__this_01 == null) goto LAB_027d5c6c;
			x =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(__this_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				return;
			}
		}
		if (this.touchNow == null) goto LAB_027d5c6c;
		System_Collections_Generic_HashSet<object>.Add(this.touchNow,__this_00, Method_System_Collections_Generic_HashSet<object>_Add__);
		if (this.touching == null) goto LAB_027d5c6c;
		bVar2 = System_Collections_Generic_HashSet<object>.Contains(this.touching,__this_00,  Method_System_Collections_Generic_HashSet<object>_Contains__);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Weapons_Knife.hitThisStep;
		if (pSVar3 == null) goto LAB_027d5c6c;
		bVar2 = System_Collections_Generic_List<object>.Contains(pSVar3,__this_00, Method_System_Collections_Generic_List<object>_Contains__);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar6 = Method_System_Collections_Generic_List<object>_Add__;
		pSVar3 = Wardraft_Weapons_Knife.hitThisStep;
		if (pSVar3 == null) goto LAB_027d5c6c;
		pSVar7 = pSVar3._items;
		pSVar3._version = pSVar3._version + 1;
		if (pSVar7 == null) goto LAB_027d5c6c;
		uVar1 = pSVar3._size;
		if (uVar1 < (uint)pSVar7.Length) {
			pSVar3._size = uVar1 + 1;
			pSVar7[(int)uVar1] = __this_00;
			func_0x026009b8(pSVar7.m_Items + (int)uVar1,__this_00);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar3,__this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
		}
		__this_02 = this.corpseHitTime;
		fVar9 = UnityEngine_Time.get_time();
		if (__this_02 == null) goto LAB_027d5c6c;
		System_Collections_Generic_Dictionary<object,_float>.set_Item(__this_02, __this_00,fVar9,  Method_System_Collections_Generic_Dictionary<CorpseView,_float>_set_Item__);
		x_00 = owner.hitboxes;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		pUVar5 = 0x0;
		if (bVar2) {
			if (owner.hitboxes == null) goto LAB_027d5c6c;
			pUVar5 = Wardraft_Combat_PlayerHitboxes.Bone(owner.hitboxes,0);
		}
		pUVar5 = Wardraft_Combat_CorpseView.MapBone(__this_00,pUVar5);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (bVar2) {
			return;
		}
		fVar9 = fVar10 * fVar10 + fVar12 * fVar12 + fVar11 * fVar11;
		if (fVar9 <= 1e-08) {
			if (this.bladeTip == null) goto LAB_027d5c6c;
			UVar13 = UnityEngine_Transform.get_position(this.bladeTip);
			if (this.bladeBase == null) goto LAB_027d5c6c;
			UVar14 = UnityEngine_Transform.get_position(this.bladeBase);
			fVar11 = UVar13.y - UVar14.y;
			fVar10 = UVar13.z - UVar14.z;
			fVar12 = UVar13.x - UVar14.x;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(fVar10 * fVar10 + fVar12 * fVar12 + fVar11 * fVar11);
			if (1e-05 < fVar9) {
				fVar12 = fVar12 / fVar9;
				goto LAB_027d5b30;
			}
		LAB_027d5b3c:
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar12 = (pUVar8.zeroVector).x;
			fVar11 = (pUVar8.zeroVector).y;
			fVar10 = (pUVar8.zeroVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(fVar9);
			if (fVar9 <= 1e-05) goto LAB_027d5b3c;
			fVar12 = fVar12 / fVar9;
		LAB_027d5b30:
			fVar11 = fVar11 / fVar9;
			fVar10 = fVar10 / fVar9;
		}
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar13.y = fVar11;
		UVar13.x = fVar12;
		UVar13.z = fVar10;
		WStack_88 = Wardraft_Combat_Gore_GoreSystem.StabHit(pUVar5,point,UVar13);
		if (owner._Network_k__BackingField != null) {
			Wardraft_Combat_CombatNetwork.ReportCorpseHit(owner._Network_k__BackingField,owner,&WStack_88,point,true);
			pMVar6 = extraout_x1;
			if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar6 = extraout_x1_00;
			}
			Wardraft_Weapons_Knife.PlayFlesh(point,true,pMVar6);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(hand,null);
			if (!bVar2) {
				return;
			}
			if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
			if (pWVar4 != null) {
				fVar12 = pWVar4.hitAmplitude;
				pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
				if ((pWVar4 != null) && (hand != null)) {
					Wardraft_Interaction_HandGrabber.Haptic(hand,fVar12,pWVar4.hitDuration);
					return;
				}
			}
		}
		LAB_027d5c6c:
		ThrowNullReferenceException();
	}

	private void ConsiderLooseHeads(Vector3 point, float r, Vector3 motion, HandGrabber hand)
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_00;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Transform_o *__this_01;
		System_Collections_Generic_List_object__o *pSVar5;
		Wardraft_Combat_Gore_GoreFx_o *__this_02;
		Wardraft_Weapons_KnifeSettings_o *pWVar6;
		MethodInfo *pMVar7;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar8;
		System_Object_array *pSVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		System_Collections_Generic_List_object__o *__this_03;
		int index;
		Wardraft_Weapons_KnifeBlood_o *pWVar11;
		Wardraft_Combat_PlayerCombatState_o *owner;
		System_Collections_Generic_Dictionary_CorpseView__float__o *__this_04;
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
		UnityEngine_Vector3_o UVar24;
		float fStack_c8;
		float fStack_c4;
		Wardraft_Combat_Gore_GoreHit_o WStack_a8;

		fVar19 = motion.z;
		fVar18 = motion.y;
		fVar17 = motion.x;
		WStack_a8.kind = 0;
		WStack_a8.energy = 0;
		WStack_a8.px = 0;
		WStack_a8.py = 0;
		WStack_a8.pz = 0;
		WStack_a8.dx = 0;
		WStack_a8.dy = 0;
		WStack_a8.dz = 0;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_03 =  Wardraft_Combat_Gore_GoreHeadView.Active;
		if (__this_03 == null) {
		LAB_027d6710:
			ThrowNullReferenceException();
		}
		if (0 < __this_03._size) {
			fVar20 = fVar19 * fVar19 + fVar17 * fVar17 + fVar18 * fVar18;
			fVar21 = SQRT(fVar20);
			index = 0;
			do {
				__this_00 =  System_Collections_Generic_List<object>.get_Item(__this_03,index,  Method_System_Collections_Generic_List<GoreHeadView>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
				if (!bVar3) {
					if (__this_00 == null) goto LAB_027d6710;
					pUVar4 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(__this_00);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
					if (!bVar3) {
						__this_01 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(__this_00);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Equality(__this_01,null);
						if (!bVar3) {
							if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (__this_01 == null) goto LAB_027d6710;
							pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
							UVar22 = UnityEngine_Transform.TransformPoint(__this_01,(pWVar8.Center).x,(pWVar8.Center).y,(pWVar8.Center).z);
							fVar12 = UVar22.x - point.x;
							fVar13 = UVar22.y - point.y;
							fVar14 = UVar22.z - point.z;
							if (fVar14 * fVar14 + fVar12 * fVar12 + fVar13 * fVar13 <= (r + 0.095) * (r + 0.095)) {
								pUVar4 =  UnityEngine_Component.GetComponentInParent<object>(__this_00,  Method_UnityEngine_Component_GetComponentInParent<CorpseView>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
								owner = 0x0;
								if (bVar3) {
									if (pUVar4 == null) goto LAB_027d6710;
									owner = pUVar4[5].monitor;
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Equality(owner,null);
								if (!bVar3) {
									if (owner == null) goto LAB_027d6710;
									if (((owner._IsLocal_k__BackingField == false) && (owner._Network_k__BackingField != null)) && (owner._IsDead_k__BackingField != false)) {
										if (this.touchNow == null) goto LAB_027d6710;
										System_Collections_Generic_HashSet<object>.Add(this.touchNow,__this_00,  Method_System_Collections_Generic_HashSet<object>_Add__);
										if (this.touching == null) goto LAB_027d6710;
										bVar3 = System_Collections_Generic_HashSet<object>.Contains(this.touching,__this_00,  Method_System_Collections_Generic_HashSet<object>_Contains__);
										if (!bVar3) {
											if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar5 = Wardraft_Weapons_Knife.hitThisStep;
											if (pSVar5 == null) goto LAB_027d6710;
											bVar3 = System_Collections_Generic_List<object>.Contains(pSVar5,__this_00,  Method_System_Collections_Generic_List<object>_Contains__);
											if (!bVar3) {
												if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pMVar7 = Method_System_Collections_Generic_List<object>_Add__;
												pSVar5 = Wardraft_Weapons_Knife.hitThisStep;
												if (pSVar5 == null) goto LAB_027d6710;
												pSVar9 = pSVar5._items;
												pSVar5._version = pSVar5._version + 1;
												if (pSVar9 == null) goto LAB_027d6710;
												uVar2 = pSVar5._size;
												if (uVar2 < (uint)pSVar9.Length) {
													pSVar5._size = uVar2 + 1;
													pSVar9[(int)uVar2] = __this_00;
													func_0x026009b8(pSVar9.m_Items + (int)uVar2,__this_00);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar5,__this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
												}
												__this_04 = this.corpseHitTime;
												fVar12 = UnityEngine_Time.get_time();
												if (__this_04 == null) goto LAB_027d6710;
												System_Collections_Generic_Dictionary<object,_float>.set_Item(__this_04,pUVar4,fVar12,  Method_System_Collections_Generic_Dictionary<CorpseView,_float>_set_Item__);
												if (fVar20 <= 1e-08) {
													if (this.bladeTip == null) goto LAB_027d6710;
													UVar22 = UnityEngine_Transform.get_position(this.bladeTip);
													if (this.bladeBase == null) goto LAB_027d6710;
													UVar23 = UnityEngine_Transform.get_position(this.bladeBase);
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													fVar12 = UVar22.x - UVar23.x;
													fStack_c8 = UVar22.z - UVar23.z;
													fStack_c4 = UVar22.y - UVar23.y;
													fVar13 = SQRT(fStack_c8 * fStack_c8 + fVar12 * fVar12 + fStack_c4 * fStack_c4);
													if (fVar13 <= 1e-05) goto joined_r0x027d65bc;
													fVar12 = fVar12 / fVar13;
													fStack_c4 = fStack_c4 / fVar13;
													fStack_c8 = fStack_c8 / fVar13;
												}
												else {
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													fStack_c8 = fVar19 / fVar21;
													fStack_c4 = fVar18 / fVar21;
													fVar12 = fVar17 / fVar21;
													if (fVar21 <= 1e-05) {
		joined_r0x027d65bc:
														pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
														fVar12 = (pUVar10.zeroVector).x;
														fStack_c4 = (pUVar10.zeroVector).y;
														fStack_c8 = (pUVar10.zeroVector).z;
													}
												}
												if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												UVar22.y = fStack_c4;
												UVar22.x = fVar12;
												UVar22.z = fStack_c8;
												WStack_a8 = Wardraft_Combat_Gore_GoreSystem.StabHit(__this_01,point,UVar22);
												if (owner._Network_k__BackingField == null) goto LAB_027d6710;
												Wardraft_Combat_CombatNetwork.ReportCorpseHit(owner._Network_k__BackingField,owner,&WStack_a8,point);
												bVar3 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
												if (bVar3) {
													if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar3 = Wardraft_Combat_Gore_GoreFx.get_Exists();
													if (bVar3) {
														if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														__this_02 = Wardraft_Combat_Gore_GoreFx.instance;
														if (__this_02 == null) goto LAB_027d6710;
														UVar23.z = -fStack_c8;
														UVar23.y = -fStack_c4;
														UVar23.x = -fVar12;
														Wardraft_Combat_Gore_GoreFx.Burst(__this_02,point,UVar23,0.55,0,1,owner._Actor_k__BackingField);
													}
												}
												if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												iVar1 = Wardraft_Weapons_Knife. _LooseHeadStabs_k__BackingField;
												if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_Weapons_Knife. _LooseHeadStabs_k__BackingField = iVar1 + 1;
												pWVar11 = this.blood;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar3 = UnityEngine_Object.op_Inequality(pWVar11,null);
												if (bVar3) {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar7 = 0x0;
													bVar3 = UnityEngine_Object.op_Inequality(hand,null);
													if ((bVar3) && (bVar3 = Wardraft_Arsenal_GorePackEntitlement.get_Active(), bVar3)) {
														if (this.bladeTip == null) goto LAB_027d6710;
														pWVar11 = this.blood;
														UVar22 = UnityEngine_Transform.get_position(this.bladeTip);
														if (this.bladeTip == null) goto LAB_027d6710;
														UVar23 = UnityEngine_Transform.get_position(this.bladeTip);
														if (this.bladeBase == null) goto LAB_027d6710;
														UVar24 = UnityEngine_Transform.get_position(this.bladeBase);
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														fVar13 = UVar23.x - UVar24.x;
														fVar15 = UVar23.z - UVar24.z;
														fVar14 = UVar23.y - UVar24.y;
														fVar16 = SQRT(fVar15 * fVar15 + fVar13 * fVar13 + fVar14 * fVar14);
														if (fVar16 <= 1e-05) {
															pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
															fVar13 = (pUVar10.zeroVector).x;
															fVar14 = (pUVar10.zeroVector).y;
															fVar15 = (pUVar10.zeroVector).z;
														}
														else {
															fVar13 = fVar13 / fVar16;
															fVar14 = fVar14 / fVar16;
															fVar15 = fVar15 / fVar16;
														}
														if (pWVar11 == null) goto LAB_027d6710;
														UVar24.y = fStack_c4;
														UVar24.x = fVar12;
														UVar24.z = fStack_c8;
														Wardraft_Weapons_KnifeBlood.Stain(pWVar11,point,UVar24,true, (UVar22.z - point.z) * fVar15 + (UVar22.x - point.x) * fVar13 + (UVar22.y - point.y) * fVar14 + 0.02,pMVar7);
													}
												}
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar3 = UnityEngine_Object.op_Inequality(hand,null);
												if (bVar3) {
													if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pWVar6 = Wardraft_Weapons_KnifeSettings.Get();
													if (pWVar6 == null) goto LAB_027d6710;
													fVar12 = pWVar6.hitAmplitude;
													pWVar6 = Wardraft_Weapons_KnifeSettings.Get();
													if ((pWVar6 == null) || (hand == null)) goto LAB_027d6710;
													Wardraft_Interaction_HandGrabber.Haptic(hand,fVar12,pWVar6.hitDuration);
												}
											}
										}
									}
								}
							}
						}
					}
				}
				index = index + 1;
			} while (index < __this_03._size);
		}
		return;
	}

	[CompilerGenerated]
	public static int get_LooseHeadStabs()
	{
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_Knife._LooseHeadStabs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LooseHeadStabs(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Knife_TypeInfo,method);
		}
		Wardraft_Weapons_Knife._LooseHeadStabs_k__BackingField = value;
		return;
	}

	private static void PlayFlesh(Vector3 point, bool stab)
	{
		long lVar1;
		Wardraft_Weapons_Knife_c *pWVar2;
		bool bVar3;
		Wardraft_Weapons_KnifeSettings_o *pWVar4;
		Wardraft_Audio_SoundSet_o *set;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		Wardraft_Weapons_Knife_StaticFields *pWVar5;
		System_Action_AudioSource__SoundSet__o *pSVar6;
		float fVar7;

		fVar7 = UnityEngine_Time.get_time();
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Weapons_Knife_TypeInfo;
		pWVar5 = Wardraft_Weapons_Knife_TypeInfo.static_fields;
		pWVar5.lastFleshTime = fVar7;
		(pWVar5.lastFleshPoint).x = point.x;
		(pWVar5.lastFleshPoint).y = point.y;
		(pWVar5.lastFleshPoint).z = point.z;
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
		if (pWVar4 != null) {
			lVar1 = 0xf0;
			if (!stab) {
				lVar1 = 0xe8;
			}
			set = *(Wardraft_Audio_SoundSet_o **)((long)&pWVar4.klass + lVar1);
			method_00 = 0x0;
			x = Wardraft_Audio_SfxPool.Prepare(set,point,1.0,1,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (bVar3) {
				return;
			}
			if (x != null) {
				fVar7 = UnityEngine_AudioSource.get_pitch(x);
				UnityEngine_AudioSource.set_pitch(x,fVar7 * 1.0);
				UnityEngine_AudioSource.set_rolloffMode(x,0);
				if (set != null) {
					UnityEngine_AudioSource.set_minDistance(x,set.minDistance);
					UnityEngine_AudioSource.set_maxDistance(x,set.maxDistance);
					UnityEngine_AudioSource.Play(x);
					pSVar6 = Wardraft_Audio_SfxPool.Played;
					if (pSVar6 == null) {
						return;
					}
					(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,x,set,pSVar6.method);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private static void PlayFleshFromNetwork(Vector3 point)
	{
		Wardraft_Weapons_Knife_c *pWVar1;
		bool bVar2;
		Wardraft_Weapons_KnifeSettings_o *pWVar3;
		Wardraft_Audio_SoundSet_o *set;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		Wardraft_Weapons_Knife_StaticFields *pWVar4;
		System_Action_AudioSource__SoundSet__o *pSVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar6 = UnityEngine_Time.get_time();
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Weapons_Knife_TypeInfo.static_fields;
		if (fVar6 - pWVar4.lastFleshTime < 0.6) {
			if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Weapons_Knife_TypeInfo.static_fields;
			}
			fVar6 = (pWVar4.lastFleshPoint).x;
			fVar7 = (pWVar4.lastFleshPoint).y;
			fVar8 = (pWVar4.lastFleshPoint).z;
			fVar6 = point.x - fVar6;
			fVar7 = point.y - fVar7;
			fVar8 = point.z - fVar8;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (SQRT(fVar8 * fVar8 + fVar6 * fVar6 + fVar7 * fVar7) < 1.5) {
				return;
			}
		}
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar6 = UnityEngine_Time.get_time();
		if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Weapons_Knife_TypeInfo;
		pWVar4 = Wardraft_Weapons_Knife_TypeInfo.static_fields;
		pWVar4.lastFleshTime = fVar6;
		(pWVar4.lastFleshPoint).x = point.x;
		(pWVar4.lastFleshPoint).y = point.y;
		(pWVar4.lastFleshPoint).z = point.z;
		if ((pWVar1._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
		if (pWVar3 != null) {
			set = pWVar3.slash;
			method_00 = 0x0;
			x = Wardraft_Audio_SfxPool.Prepare(set,point,1.0,1,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				return;
			}
			if (x != null) {
				fVar6 = UnityEngine_AudioSource.get_pitch(x);
				UnityEngine_AudioSource.set_pitch(x,fVar6 * 1.0);
				UnityEngine_AudioSource.set_rolloffMode(x,0);
				if (set != null) {
					UnityEngine_AudioSource.set_minDistance(x,set.minDistance);
					UnityEngine_AudioSource.set_maxDistance(x,set.maxDistance);
					UnityEngine_AudioSource.Play(x);
					pSVar5 = Wardraft_Audio_SfxPool.Played;
					if (pSVar5 == null) {
						return;
					}
					(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,x,set,pSVar5.method);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_HashSet_object__o *pSVar1;
		UnityEngine_Vector3_array *pUVar2;
		System_Collections_Generic_Dictionary_PlayerCombatState__float__o *__this_00;
		System_Collections_Generic_Dictionary_CorpseView__float__o *__this_01;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02600c80(System_Collections_Generic_HashSet<object>_TypeInfo,method);
		System_Collections_Generic_HashSet<object>.ctor(pSVar1,Method_System_Collections_Generic_HashSet<object>__ctor__);
		this.touching = pSVar1;
		func_0x026009b8(&this.touching,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_HashSet<object>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(pSVar1,Method_System_Collections_Generic_HashSet<object>__ctor__);
		this.touchNow = pSVar1;
		func_0x026009b8(&this.touchNow,pSVar1);
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
		this.last = pUVar2;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
		this.now = pUVar2;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
		this.lastFixed = pUVar2;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
		this.nowFixed = pUVar2;
		func_0x026009b8();
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<PlayerCombatState,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_float>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>__ctor__);
		this.lastHitTime = __this_00;
		func_0x026009b8(&this.lastHitTime,__this_00);
		this.lastWhoosh = -10.0;
		this.thrownBy = -1;
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<CorpseView,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_float>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<CorpseView,_float>__ctor__);
		this.corpseHitTime = __this_01;
		func_0x026009b8(&this.corpseHitTime,__this_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		System_Func_HandGrabber__Transform__o *this;
		System_Func_int__Transform__o *__this_00;
		System_Func_int__Transform__o **ppSVar1;
		UnityEngine_Collider_array *pUVar2;
		UnityEngine_RaycastHit_array *pUVar3;
		System_Collections_Generic_List_object__o *__this_01;
		System_Collections_Generic_List_object__o **ppSVar4;
		UnityEngine_Collider_array **ppUVar5;
		UnityEngine_RaycastHit_array **ppUVar6;
		Wardraft_Weapons_Knife___c_o *pWVar7;

		if ((Wardraft_Weapons_Knife_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Weapons_Knife_<>c.__9;
		this =  func_0x02600c80(System_Func<HandGrabber,_Transform>_TypeInfo);
		System_Func<object,_object>.ctor(this,pWVar7, (longlong)Method_Wardraft_Weapons_Knife_<>c_<_cctor>b__117_0__, 0x0);
		Wardraft_Weapons_Knife.HeadOf = this;
		func_0x026009b8(Wardraft_Weapons_Knife_TypeInfo.static_fields,this);
		pWVar7 = Wardraft_Weapons_Knife_<>c.__9;
		__this_00 = func_0x02600c80(System_Func<int,_Transform>_TypeInfo);
		System_Func<int,_object>.ctor(__this_00,pWVar7, (longlong)Method_Wardraft_Weapons_Knife_<>c_<_cctor>b__117_1__, 0x0);
		ppSVar1 = &Wardraft_Weapons_Knife.RemoteHeadOf;
		*ppSVar1 = __this_00;
		func_0x026009b8(ppSVar1,__this_00);
		pUVar2 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0x10);
		ppUVar5 = &Wardraft_Weapons_Knife.overlap;
		*ppUVar5 = pUVar2;
		func_0x026009b8(ppUVar5,pUVar2);
		pUVar3 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,0x10);
		ppUVar6 = &Wardraft_Weapons_Knife.sweep;
		*ppUVar6 = pUVar3;
		func_0x026009b8(ppUVar6,pUVar3);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<object>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01,Method_System_Collections_Generic_List<object>__ctor__);
		ppSVar4 = &Wardraft_Weapons_Knife.hitThisStep;
		*ppSVar4 = __this_01;
		func_0x026009b8(ppSVar4,__this_01);
		Wardraft_Weapons_Knife.lastFleshTime = -10.0;
		return;
	}
}

