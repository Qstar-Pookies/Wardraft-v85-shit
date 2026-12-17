// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public struct DamageProfile.RangeStep // TypeDefIndex: 1651
{
	// Fields
	[Tooltip("This damage applies up to (and including) this distance (m). The last step covers everything beyond.")]
	public float upTo; // 0x0
	public int damage; // 0x4
}

// Namespace: 
[Serializable]
public class DamageProfile.GunEntry // TypeDefIndex: 1652
{
	// Fields
	[Tooltip("Name shown in reports (Pistol, Tec-9, ...).")]
	public string label; // 0x10
	public GunData gun; // 0x18
	[Tooltip("Torso damage at close range.")]
	public int body; // 0x20
	[Tooltip("Full damage up to this distance (m)...")]
	public float fullUntil; // 0x24
	[Tooltip("...dropping in a straight line to Min Damage at this distance (m), flat beyond.")]
	public float minAt; // 0x28
	public int minDamage; // 0x2C
	[Tooltip("Limb / hand multiplier for this gun (-1 = the profile's default).")]
	public float limbMultiplier; // 0x30
	[Tooltip("0 = a headshot kills. > 0 = head damage is this x the body damage at that distance (shotgun pellets).")]
	public float headMultiplier; // 0x34
	[Tooltip("Optional step table (shotgun pellets). Empty = the linear falloff above.")]
	public DamageProfile.RangeStep[] steps; // 0x38

	// Methods

	public void .ctor()
	{
		Wardraft_Combat_DamageProfile_RangeStep_array *pWVar1;

		this.body = 0x19;
		this.fullUntil = 10.0;
		this.minAt = 20.0;
		this.minDamage = 0x19;
		this.limbMultiplier = -1.0;
		pWVar1 =  func_0x02600adc(Wardraft_Combat_DamageProfile_RangeStep___TypeInfo,0);
		this.steps = pWVar1;
		func_0x026009b8();
		return;
	}
}

// Namespace: 
public enum DamageProfile.Part // TypeDefIndex: 1653
{
	// Fields
	public int value__; // 0x0
	public const DamageProfile.Part Head = 0;
	public const DamageProfile.Part Torso = 1;
	public const DamageProfile.Part Limb = 2;
}

// Namespace: Wardraft.Combat
[CreateAssetMenu(menuName = "WARDRAFT/Damage Profile", fileName = "DamageProfile")]
public class DamageProfile : ScriptableObject // TypeDefIndex: 1654
{
	// Fields
	[Tooltip("Player health in this mode.")]
	public int maxHealth; // 0x18
	[Tooltip("Upper arms, forearms and hands take this x the torso damage (unless the gun says otherwise).")]
	[Range(0, 1)]
	public float limbMultiplier; // 0x1C
	public List<DamageProfile.GunEntry> guns; // 0x20
	private static DamageProfile active; // 0x0
	private static bool loaded; // 0x8

	// Properties
	public static DamageProfile Active { get; set; }

	// Methods

	public static DamageProfile get_Active()
	{
		bool bVar1;
		Wardraft_Combat_DamageProfile_o *pWVar2;

		pWVar2 = Wardraft_Combat_DamageProfile.active;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if ((bVar1) && (Wardraft_Combat_DamageProfile.loaded == false)) {
			Wardraft_Combat_DamageProfile.loaded = true;
			pWVar2 =  UnityEngine_Resources.Load<object>("DamageProfiles/Siege", Method_UnityEngine_Resources_Load<DamageProfile>__);
			Wardraft_Combat_DamageProfile.active = pWVar2;
			func_0x026009b8(Wardraft_Combat_DamageProfile_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Combat_DamageProfile.active;
	}

	public static void set_Active(DamageProfile value)
	{
		bool bVar1;

		Wardraft_Combat_DamageProfile.active = value;
		func_0x026009b8(Wardraft_Combat_DamageProfile_TypeInfo.static_fields,value);
		Wardraft_Combat_DamageProfile.loaded = true;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(value,null);
		if (bVar1) {
			Wardraft_Combat_DamageProfile.loaded = false;
		}
		return;
	}

	public DamageProfile.GunEntry Find(GunData gun)
	{
		bool bVar1;
		Wardraft_Weapons_GunData_o *y;
		Il2CppObject *pIVar2;
		System_String_o *a;
		System_String_o *b;
		System_Collections_Generic_List_DamageProfile_GunEntry__o *pSVar3;
		Wardraft_Combat_DamageProfile_GunEntry_array *pWVar4;
		uint index;
		UnityEngine_Object_o *pUVar5;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(gun,null);
		if (bVar1) {
			return 0x0;
		}
		if (gun != null) {
			y = Wardraft_Weapons_GunData.get_Root(gun);
			pSVar3 = this.guns;
			if (pSVar3 != null) {
				index = 0;
				do {
					if (pSVar3._size <= (int)index) {
						return 0x0;
					}
					pIVar2 = System_Collections_Generic_List<object>.get_Item(pSVar3,index,  Method_System_Collections_Generic_List<DamageProfile_GunEntry>_get_Item__);
					if (pIVar2 != null) {
						if ((this.guns == null) || (pIVar2 = System_Collections_Generic_List<object>.get_Item(this.guns,index,  Method_System_Collections_Generic_List<DamageProfile_GunEntry>_get_Item__), pIVar2 == null)) break;
						pUVar5 = pIVar2[1].monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Equality(pUVar5,y);
						if (bVar1) {
		LAB_02be6970:
							pSVar3 = this.guns;
							if (pSVar3 != null) {
								if ((uint)pSVar3._size <= index) {
									FUN_04b71db8(0,index, Method_System_Collections_Generic_List<DamageProfile_GunEntry>_get_Item__);
								}
								pWVar4 = pSVar3._items;
								if (pWVar4 != null) {
									if (index < (uint)pWVar4.Length) {
										return pWVar4[(int)index];
									}
									ThrowIndexOutOfRangeException();
								}
								ThrowNullReferenceException();
							}
							break;
						}
						if ((this.guns == null) || (pIVar2 = System_Collections_Generic_List<object>.get_Item(this.guns,index,  Method_System_Collections_Generic_List<DamageProfile_GunEntry>_get_Item__), pIVar2 == null)) break;
						pUVar5 = pIVar2[1].monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
						if (bVar1) {
							if ((((this.guns == null) || (pIVar2 = System_Collections_Generic_List<object>.get_Item(this.guns, index, Method_System_Collections_Generic_List<DamageProfile_GunEntry>_get_Item__), pIVar2 == null)) || (pIVar2[1].monitor == null)) || (a = UnityEngine_Object.get_name(pIVar2[1].monitor), y == null)) break;
							b = UnityEngine_Object.get_name(y);
							bVar1 = System_String.op_Equality(a,b);
							if (bVar1) goto LAB_02be6970;
						}
					}
					pSVar3 = this.guns;
					index = index + 1;
				} while (pSVar3 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public static int BodyAt(DamageProfile.GunEntry e, float distance)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Combat_DamageProfile_RangeStep_array *pWVar1;
		ulong uVar2;
		ulong uVar3;
		int *piVar4;
		double dVar5;
		float fVar6;
		int iVar7;
		int iVar8;

		pWVar1 = e.steps;
		if ((pWVar1 == null) || (uVar2 = pWVar1.Length, uVar2 == 0)) {
			fVar6 = e.fullUntil;
			if (distance <= fVar6) {
				iVar7 = e.body;
			}
			else {
				if (fVar6 < e.minAt) {
					iVar8 = e.body;
					fVar6 = (distance - fVar6) / (e.minAt - fVar6);
					iVar7 = e.minDamage;
					if (fVar6 < 0.0) {
						fVar6 = 0.0;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(System_Math_TypeInfo,method);
						method = extraout_x1_00;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(System_Math_TypeInfo,method);
					}
					dVar5 = System_Math.Round((double)(fVar6 * ((float)iVar7 - (float)iVar8) + (float)iVar8),0, 1);
					iVar7 = -0x80000000;
					if (dVar5 != INFINITY) {
						iVar7 = (int)dVar5;
					}
					return iVar7;
				}
				iVar7 = e.minDamage;
			}
		}
		else {
			if (0 < (int)uVar2) {
				uVar3 = uVar2 & 0xffffffff;
				piVar4 = &pWVar1[0].damage;
				do {
					if (distance <= ((piVar4 + -1)).upTo) {
						return *piVar4;
					}
					uVar3 = uVar3 - 1;
					piVar4 = piVar4 + 2;
				} while (uVar3 != 0);
			}
			iVar7 = *(int *)((long)&pWVar1[0].damage + ((long)((uVar2 << 0x20) + -0x100000000) >> 0x1d));
		}
		return iVar7;
	}

	public int DamageOf(DamageProfile.GunEntry e, DamageProfile.Part part, float distance)
	{
		int iVar1;
		float *pfVar2;
		uint uVar3;
		float fVar4;
		double dVar5;

		uVar3 = Wardraft_Combat_DamageProfile.BodyAt(e,distance,e);
		if (part == 2) {
			if (e == null) {
		LAB_02be6bb4:
				ThrowNullReferenceException();
			}
			pfVar2 = &this.limbMultiplier;
			if (0.0 <= e.limbMultiplier) {
				pfVar2 = &e.limbMultiplier;
			}
			uVar3 = Wardraft_Combat_DamageProfile.Round(*pfVar2 * (float)(int)uVar3,(ulong)uVar3);
			if ((int)uVar3 < 2) {
				uVar3 = 1;
			}
		}
		else if (part == 0) {
			if (e == null) goto LAB_02be6bb4;
			fVar4 = e.headMultiplier;
			if (0.0 < fVar4) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar5 = System_Math.Round((double)(fVar4 * (float)(int)uVar3),0,1);
				iVar1 = -0x80000000;
				if (dVar5 != INFINITY) {
					iVar1 = (int)dVar5;
				}
				return iVar1;
			}
			uVar3 = this.maxHealth;
		}
		return uVar3;
	}

	private static int Round(float v)
	{
		int iVar1;
		double dVar2;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar2 = System_Math.Round((double)v,0,1);
		iVar1 = -0x80000000;
		if (dVar2 != INFINITY) {
			iVar1 = (int)dVar2;
		}
		return iVar1;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_DamageProfile_GunEntry__o *__this_00;
		MethodInfo *extraout_x1;

		this.maxHealth = 100;
		this.limbMultiplier = 0.75;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<DamageProfile_GunEntry>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<DamageProfile_GunEntry>__ctor__);
		this.guns = __this_00;
		func_0x026009b8(&this.guns,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Object.ctor(this);
		if (pcRam0000000005e1af20 == (code *)0x0) {
			pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam0000000005e1af20)(this);
		return;
	}
}

