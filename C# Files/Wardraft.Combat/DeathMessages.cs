// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum DeathMessages.Kind // TypeDefIndex: 1657
{
	// Fields
	public int value__; // 0x0
	public const DeathMessages.Kind Shot = 0;
	public const DeathMessages.Kind Knife = 1;
	public const DeathMessages.Kind ThrownKnife = 2;
	public const DeathMessages.Kind Grenade = 3;
	public const DeathMessages.Kind Fire = 4;
	public const DeathMessages.Kind SelfShot = 5;
	public const DeathMessages.Kind SelfGrenade = 6;
	public const DeathMessages.Kind SelfFire = 7;
	public const DeathMessages.Kind Unknown = 8;
	public const DeathMessages.Kind BarbedWire = 9;
	public const DeathMessages.Kind Crushed = 10;
	public const DeathMessages.Kind SelfCrushed = 11;
	public const DeathMessages.Kind Headshot = 12;
	public const DeathMessages.Kind Fall = 13;
}

// Namespace: Wardraft.Combat
public static class DeathMessages // TypeDefIndex: 1658
{
	// Fields
	private static readonly Regex WithWeapon; // 0x0

	// Methods

	public static DeathMessages.Kind Classify(KillInfo k)
	{
		byte bVar1;
		int iVar2;

		bVar1 = k.cause;
		if (bVar1 == 4) {
			return 0xd;
		}
		if (bVar1 == 5) {
			return 9;
		}
		if (bVar1 == 6) {
			if ((((k.self & 1U) == 0) && (k.killer != 0)) && (k.killer != k.victim)) {
				return 10;
			}
			return 0xb;
		}
		if ((k.self & 1U) != 0) {
		LAB_02be8a24:
			if (bVar1 == 2) {
				return 6;
			}
			iVar2 = 7;
			if (bVar1 != 3) {
				iVar2 = 5;
			}
			return iVar2;
		}
		if (k.killer != 0) {
			if (k.killer == k.victim) goto LAB_02be8a24;
			switch(bVar1) {
			case 0:
				return -(k.headshot & 1) & 0xc;
			case 1:
				if ((k.thrown & 1U) == 0) {
					return 1;
				}
				return 2;
			case 2:
				return 3;
			case 3:
				return 4;
			}
		}
		return 8;
	}

	public static string Sentence(KillInfo k, bool victimIsYou, Func<int, string> nameOf, DeathScreenSettings s)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		System_String_o *this;
		System_String_o *__this_00;
		System_String_o *pSVar5;
		System_Text_RegularExpressions_Regex_o *__this_01;
		System_String_o *pSVar6;
		ulong uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Func_int__string__o *method_00;
		MethodInfo *pMVar8;
		uint uVar9;
		System_String_o **ppSVar10;
		long lVar11;
		System_String_o *pSVar12;
		Wardraft_Combat_KillInfo_o WStack_90;
		Wardraft_Combat_KillInfo_o WStack_70;

		pMVar8 = (ulong)victimIsYou;
		method_00 = nameOf;
		WStack_70.cause = k.cause;
		WStack_70.self = k.self;
		WStack_70.headshot = k.headshot;
		WStack_70._11_1_ = k.field_0xb;
		WStack_70.time = k.time;
		WStack_70.victim = k.victim;
		WStack_70.killer = k.killer;
		WStack_70.thrown = k.thrown;
		WStack_70._25_7_ = *(undefined7 *)&k.field_0x19;
		WStack_70.weapon = k.weapon;
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar8 = extraout_x1_00;
		}
		WStack_90.cause = WStack_70.cause;
		WStack_90.self = WStack_70.self;
		WStack_90.headshot = WStack_70.headshot;
		WStack_90._11_1_ = WStack_70._11_1_;
		WStack_90.time = WStack_70.time;
		WStack_90.victim = WStack_70.victim;
		WStack_90.killer = WStack_70.killer;
		WStack_90.thrown = WStack_70.thrown;
		WStack_90._25_7_ = WStack_70._25_7_;
		WStack_90.weapon = WStack_70.weapon;
		iVar4 = Wardraft_Combat_DeathMessages.Classify(&WStack_90,pMVar8);
		switch(iVar4) {
		case 0:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineShot;
			break;
		case 1:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineKnife;
			break;
		case 2:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineThrownKnife;
			break;
		case 3:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineGrenade;
			break;
		case 4:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineFire;
			break;
		case 5:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineSelfShot;
			break;
		case 6:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineSelfGrenade;
			break;
		case 7:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineSelfFire;
			break;
		default:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineUnknown;
			break;
		case 9:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineBarbedWire;
			break;
		case 10:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineCrushed;
			break;
		case 0xb:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineSelfCrushed;
			break;
		case 0xc:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineHeadshot;
			break;
		case 0xd:
			if (s == null) goto LAB_02be8df8;
			ppSVar10 = &s.lineFall;
		}
		pSVar12 = *ppSVar10;
		bVar3 = System_String.IsNullOrEmpty(pSVar12);
		iVar4 = k.killer;
		pSVar5 = "{victim} died";
		if (!bVar3) {
			pSVar5 = pSVar12;
		}
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
		}
		pSVar12 = Wardraft_Combat_DeathMessages.Name(iVar4,nameOf,method_00);
		pMVar8 = 0x0;
		this = Wardraft_Combat_DeathScreenSettings.GunDisplayName(s,k.weapon);
		if (victimIsYou) {
			bVar3 = System_String.IsNullOrEmpty(s.youWord);
			__this_00 = "YOU";
			if (!bVar3) {
				__this_00 = s.youWord;
			}
		}
		else {
			iVar4 = k.victim;
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Combat_DeathMessages.Name(iVar4,nameOf,pMVar8);
		}
		if (s.deathNamesUpperCase != false) {
			if ((pSVar12 == null) || (pSVar12 = System_String.ToUpperInvariant(pSVar12), this == null)) goto LAB_02be8df8;
			this = System_String.ToUpperInvariant(this);
			if (!victimIsYou) {
				if (__this_00 == null) goto LAB_02be8df8;
				__this_00 = System_String.ToUpperInvariant(__this_00);
			}
		}
		if (pSVar5 == null) {
		LAB_02be8df8:
			ThrowNullReferenceException();
		}
		ppSVar10 = &"yourself";
		if (!victimIsYou) {
			ppSVar10 = &"themselves";
		}
		pSVar5 = System_String.Replace(pSVar5,"{self}",*ppSVar10);
		if (pSVar5 == null) goto LAB_02be8df8;
		ppSVar10 = &"your";
		if (!victimIsYou) {
			ppSVar10 = &"their";
		}
		pSVar5 = System_String.Replace(pSVar5,"{their}",*ppSVar10);
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
		}
		bVar3 = System_String.IsNullOrEmpty(pSVar5);
		if (bVar3) {
			return "";
		}
		bVar3 = System_String.IsNullOrEmpty(this);
		if (bVar3) {
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Combat_DeathMessages.WithWeapon;
			if (__this_01 == null) goto LAB_02be90b8;
			pSVar5 = System_Text_RegularExpressions_Regex.Replace(__this_01,pSVar5,"");
		}
		bVar3 = System_String.IsNullOrEmpty(this);
		pSVar6 = "";
		if (!bVar3) {
			pMVar8 = extraout_x1_01;
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar8 = extraout_x1_02;
			}
			pSVar6 = Wardraft_Combat_DeathMessages.Article(this,pMVar8);
			pSVar6 = System_String.Concat(pSVar6," ",this);
		}
		if ((((pSVar5 != null) && (pSVar5 = System_String.Replace(pSVar5,"{killer}",pSVar12), pSVar5 != null)) && (pSVar5 = System_String.Replace(pSVar5,"{victim}",__this_00), pSVar5 != null)) && ((pSVar5 = System_String.Replace(pSVar5,"{a_weapon}",pSVar6), pSVar5 != 0x0 && (pSVar5 = System_String.Replace(pSVar5,"{weapon}",this), pSVar5 != null)))) {
			if (pSVar5._stringLength < 1) {
				iVar4 = 0;
			}
			else {
				lVar11 = 0;
				uVar7 = (ulong)(uint)pSVar5._stringLength;
				do {
					if ((int)uVar7 <= lVar11) {
						FUN_04b70cdc(0);
					}
					uVar2 = (&pSVar5._firstChar)[lVar11];
					if ((char_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar7 = FUN_04aa8d24(uVar2,0);
					if ((uVar7 & 1) == 0) break;
					uVar7 = (ulong)pSVar5._stringLength;
					lVar11 = lVar11 + 1;
				} while (lVar11 < (long)uVar7);
				iVar4 = (int)lVar11;
			}
			uVar9 = pSVar5._stringLength;
			do {
				uVar9 = uVar9 - 1;
				if ((int)uVar9 < iVar4) break;
				if ((long)pSVar5._stringLength <= (long)(ulong)uVar9) {
					FUN_04b70cdc(0);
				}
				uVar2 = (&pSVar5._firstChar)[(int)uVar9];
				if ((char_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar7 = FUN_04aa8d24(uVar2,0);
			} while ((uVar7 & 1) != 0);
			iVar1 = (uVar9 - iVar4) + 1;
			if (iVar1 != pSVar5._stringLength) {
				if (iVar1 != 0) {
					pSVar12 = func_0x026167fc(iVar1);
					FUN_04b7d82c(&pSVar12._firstChar,&pSVar5._firstChar + iVar4,iVar1 * 2,0);
					return pSVar12;
				}
				pSVar5 = string.Empty;
			}
			return pSVar5;
		}
		LAB_02be90b8:
		ThrowNullReferenceException();
	}

	public static string ForVictim(KillInfo k, Func<int, string> nameOf, DeathScreenSettings s)
	{
		System_String_o *pSVar1;
		System_Globalization_CultureInfo_o *pSVar2;
		long *plVar3;
		MethodInfo *in_x4;
		Wardraft_Combat_KillInfo_o WStack_70;
		Wardraft_Combat_KillInfo_o WStack_50;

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
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WStack_70.cause = WStack_50.cause;
		WStack_70.self = WStack_50.self;
		WStack_70.headshot = WStack_50.headshot;
		WStack_70._11_1_ = WStack_50._11_1_;
		WStack_70.time = WStack_50.time;
		WStack_70.victim = WStack_50.victim;
		WStack_70.killer = WStack_50.killer;
		WStack_70.thrown = WStack_50.thrown;
		WStack_70._25_7_ = WStack_50._25_7_;
		WStack_70.weapon = WStack_50.weapon;
		pSVar1 = Wardraft_Combat_DeathMessages.Sentence(&WStack_70,true,nameOf,s,in_x4);
		if (s != null) {
			if (s.deathLineUpperCase == false) {
				return pSVar1;
			}
			if (pSVar1 != null) {
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = System_Globalization_CultureInfo.get_InvariantCulture();
				if (pSVar2 != null) {
					plVar3 = (long *)(**(code **)(*(long *)pSVar2 + 0x1d8)) (pSVar2,*(undefined8 *)(*(long *)pSVar2 + 0x1e0));
					if (plVar3 != (long *)0x0) {
						pSVar1 =  (**(code **)(*plVar3 + 0x1e8))(plVar3,pSVar1,*(undefined8 *)(*plVar3 + 0x1f0));
						return pSVar1;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public static string PopupWeapon(KillInfo k, DeathScreenSettings s, out string iconKey)
	{
		System_String_o **ppSVar1;
		char cVar2;
		bool bVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Globalization_CultureInfo_o *pSVar6;
		long *plVar7;
		Wardraft_Combat_DeathScreenSettings_o *extraout_x1;
		Wardraft_Combat_DeathScreenSettings_o *extraout_x1_00;
		Wardraft_Combat_DeathScreenSettings_o *method_00;
		Wardraft_Combat_KillInfo_o WStack_70;
		Wardraft_Combat_KillInfo_o WStack_50;

		method_00 = s;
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
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		WStack_70.cause = WStack_50.cause;
		WStack_70.self = WStack_50.self;
		WStack_70.headshot = WStack_50.headshot;
		WStack_70._11_1_ = WStack_50._11_1_;
		WStack_70.time = WStack_50.time;
		WStack_70.victim = WStack_50.victim;
		WStack_70.killer = WStack_50.killer;
		WStack_70.thrown = WStack_50.thrown;
		WStack_70._25_7_ = WStack_50._25_7_;
		WStack_70.weapon = WStack_50.weapon;
		iVar4 = Wardraft_Combat_DeathMessages.Classify(&WStack_70,method_00);
		switch(iVar4) {
		case 1:
			*iconKey = "Knife";
			func_0x026009b8(iconKey,"Knife");
			if (s != null) {
				return s.killPopupKnife;
			}
			break;
		case 2:
			*iconKey = "Knife";
			func_0x026009b8(iconKey,"Knife");
			if (s != null) {
				return s.killPopupThrownKnife;
			}
			break;
		case 3:
			*iconKey = "Grenade";
			func_0x026009b8(iconKey,"Grenade");
			if (s != null) {
				return s.killPopupGrenade;
			}
			break;
		case 4:
			*iconKey = "Grenade";
			func_0x026009b8(iconKey,"Grenade");
			if (s != null) {
				return s.killPopupFire;
			}
			break;
		default:
			if (iVar4 == 10) {
				*iconKey = "";
				func_0x026009b8(iconKey,"");
				if (s == null) break;
				bVar3 = System_String.IsNullOrEmpty(s.killPopupCrushed);
				cVar2 = s.upperCase;
				ppSVar1 = &"STEEL DOOR";
				if (!bVar3) {
					ppSVar1 = &s.killPopupCrushed;
				}
				pSVar5 = *ppSVar1;
			}
			else {
				pSVar5 = "";
				if (k.weapon != null) {
					pSVar5 = k.weapon;
				}
				*iconKey = pSVar5;
				func_0x026009b8(iconKey);
				if (s == null) break;
				pSVar5 = Wardraft_Combat_DeathScreenSettings.GunDisplayName(s,k.weapon);
				cVar2 = s.upperCase;
			}
			if (cVar2 == '\0') {
				return pSVar5;
			}
			if (pSVar5 != null) {
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = System_Globalization_CultureInfo.get_InvariantCulture();
				if ((pSVar6 != null) && (plVar7 = (long *)(**(code **)(*(long *)pSVar6 + 0x1d8)) (pSVar6,*(undefined8 *)(*(long *)pSVar6 + 0x1e0)), plVar7 != (long *)0x0)) {
					pSVar5 =  (**(code **)(*plVar7 + 0x1e8))(plVar7,pSVar5,*(undefined8 *)(*plVar7 + 0x1f0));
					return pSVar5;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public static string PopupName(string victimName, DeathScreenSettings s)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_Globalization_CultureInfo_o *pSVar4;
		long *plVar5;

		if (s != null) {
			bVar2 = System_String.IsNullOrEmpty(s.killPopupName);
			ppSVar1 = &"KILLED {victim}";
			if (!bVar2) {
				ppSVar1 = &s.killPopupName;
			}
			if (*ppSVar1 != null) {
				pSVar3 = "";
				if (victimName != null) {
					pSVar3 = victimName;
				}
				pSVar3 = System_String.Replace(*ppSVar1,"{victim}",pSVar3);
				if (pSVar3 != null) {
					pSVar3 = System_String.Trim(pSVar3);
					if (s.upperCase == false) {
						return pSVar3;
					}
					if (pSVar3 != null) {
						if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar4 = System_Globalization_CultureInfo.get_InvariantCulture();
						if (pSVar4 != null) {
							plVar5 = (long *)(**(code **)(*(long *)pSVar4 + 0x1d8)) (pSVar4,*(undefined8 *)(*(long *)pSVar4 + 0x1e0));
							if (plVar5 != (long *)0x0) {
								pSVar3 =  (**(code **)(*plVar5 + 0x1e8)) (plVar5,pSVar3,*(undefined8 *)(*plVar5 + 0x1f0));
								return pSVar3;
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static string ForKiller(KillInfo k, string victimName, DeathScreenSettings s)
	{
		System_String_o *killer;
		bool bVar1;
		int iVar2;
		System_String_o *weapon;
		System_String_o *pSVar3;
		System_Globalization_CultureInfo_o *pSVar4;
		long *plVar5;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		MethodInfo *in_x4;
		System_String_o **ppSVar6;
		System_String_o *pSVar7;
		Wardraft_Combat_KillInfo_o WStack_80;
		Wardraft_Combat_KillInfo_o WStack_60;

		pSVar3 = victimName;
		if ((k.self & 1U) == 0) {
			WStack_60.cause = k.cause;
			WStack_60.self = k.self;
			WStack_60.headshot = k.headshot;
			WStack_60._11_1_ = k.field_0xb;
			WStack_60.time = k.time;
			WStack_60.victim = k.victim;
			WStack_60.killer = k.killer;
			WStack_60.thrown = k.thrown;
			WStack_60._25_7_ = *(undefined7 *)&k.field_0x19;
			WStack_60.weapon = k.weapon;
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar3 = extraout_x1_00;
			}
			WStack_80.cause = WStack_60.cause;
			WStack_80.self = WStack_60.self;
			WStack_80.headshot = WStack_60.headshot;
			WStack_80._11_1_ = WStack_60._11_1_;
			WStack_80.time = WStack_60.time;
			WStack_80.victim = WStack_60.victim;
			WStack_80.killer = WStack_60.killer;
			WStack_80.thrown = WStack_60.thrown;
			WStack_80._25_7_ = WStack_60._25_7_;
			WStack_80.weapon = WStack_60.weapon;
			iVar2 = Wardraft_Combat_DeathMessages.Classify(&WStack_80,pSVar3);
			switch(iVar2) {
			case 0:
			case 0xc:
				if (s == null) goto LAB_02be965c;
				ppSVar6 = &s.killGun;
				break;
			case 1:
				if (s == null) goto LAB_02be965c;
				ppSVar6 = &s.killKnife;
				break;
			case 2:
				if (s == null) goto LAB_02be965c;
				ppSVar6 = &s.killThrownKnife;
				break;
			case 3:
				if (s == null) goto LAB_02be965c;
				ppSVar6 = &s.killGrenade;
				break;
			case 4:
				if (s == null) goto LAB_02be965c;
				ppSVar6 = &s.killFire;
				break;
			default:
				goto LAB_02be9548;
			case 10:
				if (s == null) goto LAB_02be965c;
				bVar1 = System_String.IsNullOrEmpty(s.killCrushed);
				ppSVar6 = &"YOU CRUSHED {victim}";
				if (!bVar1) {
					ppSVar6 = &s.killCrushed;
				}
			}
		}
		else {
		LAB_02be9548:
			if (s == null) goto LAB_02be965c;
			ppSVar6 = &s.killOther;
		}
		pSVar7 = *ppSVar6;
		bVar1 = System_String.IsNullOrEmpty(pSVar7);
		killer = "";
		pSVar3 = "YOU KILLED {victim}";
		if (!bVar1) {
			pSVar3 = pSVar7;
		}
		pSVar7 = "";
		if (victimName != null) {
			pSVar7 = victimName;
		}
		weapon = Wardraft_Combat_DeathScreenSettings.GunDisplayName(s,k.weapon);
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
		}
		pSVar3 = Wardraft_Combat_DeathMessages.Fill(pSVar3,killer,pSVar7,weapon,in_x4);
		if (s.upperCase == false) {
			return pSVar3;
		}
		if (pSVar3 != null) {
			if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = System_Globalization_CultureInfo.get_InvariantCulture();
			if ((pSVar4 != null) && (plVar5 = (long *)(**(code **)(*(long *)pSVar4 + 0x1d8)) (pSVar4,*(undefined8 *)(*(long *)pSVar4 + 0x1e0)), plVar5 != (long *)0x0)) {
				pSVar3 =  (**(code **)(*plVar5 + 0x1e8))(plVar5,pSVar3,*(undefined8 *)(*plVar5 + 0x1f0));
				return pSVar3;
			}
			ThrowNullReferenceException();
		}
		LAB_02be965c:
		ThrowNullReferenceException();
	}

	public static string Feed(KillInfo k, int localActor, Func<int, string> nameOf, DeathScreenSettings s)
	{
		System_String_o *pSVar1;
		Wardraft_Combat_DeathScreenSettings_o *method_00;
		Wardraft_Combat_KillInfo_o WStack_90;
		Wardraft_Combat_KillInfo_o WStack_70;
		Wardraft_Combat_KillInfo_o WStack_50;

		method_00 = s;
		if (k.victim == localActor) {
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
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WStack_70.cause = WStack_50.cause;
			WStack_70.self = WStack_50.self;
			WStack_70.headshot = WStack_50.headshot;
			WStack_70._11_1_ = WStack_50._11_1_;
			WStack_70.time = WStack_50.time;
			WStack_70.victim = WStack_50.victim;
			WStack_70.killer = WStack_50.killer;
			WStack_70.thrown = WStack_50.thrown;
			WStack_70._25_7_ = WStack_50._25_7_;
			WStack_70.weapon = WStack_50.weapon;
			pSVar1 = Wardraft_Combat_DeathMessages.ForVictim(&WStack_70,nameOf,s,method_00);
		}
		else {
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
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WStack_90.cause = WStack_50.cause;
			WStack_90.self = WStack_50.self;
			WStack_90.headshot = WStack_50.headshot;
			WStack_90._11_1_ = WStack_50._11_1_;
			WStack_90.time = WStack_50.time;
			WStack_90.victim = WStack_50.victim;
			WStack_90.killer = WStack_50.killer;
			WStack_90.thrown = WStack_50.thrown;
			WStack_90._25_7_ = WStack_50._25_7_;
			WStack_90.weapon = WStack_50.weapon;
			pSVar1 = Wardraft_Combat_DeathMessages.Sentence(&WStack_90,false,nameOf,s,method);
		}
		return pSVar1;
	}

	public static string Article(string word)
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		ushort uVar4;
		System_String_o **ppSVar5;

		bVar3 = System_String.IsNullOrEmpty(word);
		if (!bVar3) {
			uVar4 = System_String.get_Chars(word,0);
			if ((char_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(char_TypeInfo);
			}
			uVar4 = System_Char.ToUpperInvariant(uVar4);
			if (((uVar4 == 0x38) || (bVar3 = System_String.StartsWith(word,"11"), bVar3)) || (bVar3 = System_String.StartsWith(word,"18"), bVar3)) {
				ppSVar5 = &"an";
				goto LAB_02be9768;
			}
			uVar1 = uVar4 - 0x41 >> 1 & 0x7fff;
			uVar2 = (uVar4 - 0x41) * 0x8000;
			if ((uVar1 | uVar2 & 0xffff) < 0xb) {
				ppSVar5 = *(System_String_o ***) (&UNK_0569ffc8 + (long)(short)((ushort)uVar1 | (ushort)uVar2) * 8);
				goto LAB_02be9768;
			}
		}
		ppSVar5 = &"a";
		LAB_02be9768:
		return *ppSVar5;
	}

	private static string Name(int actor, Func<int, string> nameOf)
	{
		bool bVar1;
		System_String_o *pSVar2;
		int iStack_24;

		iStack_24 = actor;
		pSVar2 = "";
		if ((nameOf != null) && (actor != 0)) {
			pSVar2 =  (*(code *)nameOf.invoke_impl)(nameOf.method_code,actor,nameOf.method);
		}
		bVar1 = System_String.IsNullOrEmpty(pSVar2);
		if ((bVar1) && (pSVar2 = "", actor != 0)) {
			pSVar2 = System_Int32.ToString((int)&iStack_24);
			pSVar2 = System_String.Concat("Player ",pSVar2);
		}
		return pSVar2;
	}

	private static string Fill(string format, string killer, string victim, string weapon)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		System_Text_RegularExpressions_Regex_o *this;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		ulong uVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		uint uVar7;
		int iVar8;
		long lVar9;

		bVar3 = System_String.IsNullOrEmpty(format);
		if (bVar3) {
			return "";
		}
		bVar3 = System_String.IsNullOrEmpty(weapon);
		if (bVar3) {
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Combat_DeathMessages.WithWeapon;
			if (this == null) goto LAB_02be90b8;
			format = System_Text_RegularExpressions_Regex.Replace(this,format,"");
		}
		bVar3 = System_String.IsNullOrEmpty(weapon);
		pSVar5 = "";
		if (!bVar3) {
			method_00 = extraout_x1;
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			pSVar5 = Wardraft_Combat_DeathMessages.Article(weapon,method_00);
			pSVar5 = System_String.Concat(pSVar5," ",weapon);
		}
		if ((((format != null) && (pSVar4 = System_String.Replace(format,"{killer}",killer), pSVar4 != null)) && (pSVar4 = System_String.Replace(pSVar4,"{victim}",victim), pSVar4 != null)) && ((pSVar5 = System_String.Replace(pSVar4,"{a_weapon}",pSVar5), pSVar5 != 0x0 && (pSVar5 = System_String.Replace(pSVar5,"{weapon}",weapon), pSVar5 != null)))) {
			if (pSVar5._stringLength < 1) {
				iVar8 = 0;
			}
			else {
				lVar9 = 0;
				uVar6 = (ulong)(uint)pSVar5._stringLength;
				do {
					if ((int)uVar6 <= lVar9) {
						FUN_04b70cdc(0);
					}
					uVar2 = (&pSVar5._firstChar)[lVar9];
					if ((char_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar6 = FUN_04aa8d24(uVar2,0);
					if ((uVar6 & 1) == 0) break;
					uVar6 = (ulong)pSVar5._stringLength;
					lVar9 = lVar9 + 1;
				} while (lVar9 < (long)uVar6);
				iVar8 = (int)lVar9;
			}
			uVar7 = pSVar5._stringLength;
			do {
				uVar7 = uVar7 - 1;
				if ((int)uVar7 < iVar8) break;
				if ((long)pSVar5._stringLength <= (long)(ulong)uVar7) {
					FUN_04b70cdc(0);
				}
				uVar2 = (&pSVar5._firstChar)[(int)uVar7];
				if ((char_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar6 = FUN_04aa8d24(uVar2,0);
			} while ((uVar6 & 1) != 0);
			iVar1 = (uVar7 - iVar8) + 1;
			if (iVar1 != pSVar5._stringLength) {
				if (iVar1 != 0) {
					pSVar4 = func_0x026167fc(iVar1);
					if (pSVar4 != null) {
						FUN_04b7d82c(&pSVar4._firstChar,&pSVar5._firstChar + iVar8,iVar1 * 2,0);
						return pSVar4;
					}
					ThrowNullReferenceException();
				}
				pSVar5 = string.Empty;
			}
			return pSVar5;
		}
		LAB_02be90b8:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Text_RegularExpressions_Regex_o *this;
		Wardraft_Combat_DeathMessages_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Text_RegularExpressions_Regex_TypeInfo);
		System_Text_RegularExpressions_Regex.ctor(this,"\\s+with\\s+\\{(a_)?weapon\\}",0x201);
		Wardraft_Combat_DeathMessages.WithWeapon = this;
		pWVar4 = Wardraft_Combat_DeathMessages_TypeInfo.static_fields;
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
}

