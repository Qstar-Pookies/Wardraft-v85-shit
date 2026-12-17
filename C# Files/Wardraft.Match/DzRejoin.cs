// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public static class DzRejoin // TypeDefIndex: 495
{
	// Fields
	public const float FightSeconds = 10;
	[CompilerGenerated]
	private static string <LastReason>k__BackingField; // 0x0
	private static bool snapOk; // 0x8
	private static float snapLeftAt; // 0xC
	private static float snapTakenAt; // 0x10
	private static bool quiet; // 0x14

	// Properties
	public static float WindowSeconds { get; }
	public static string LastReason { get; set; }

	// Methods

	public static float get_WindowSeconds()
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;

		pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar1 != null) {
			return pWVar1.joinInProgressUntil;
		}
		ThrowNullReferenceException();
	}

	private static int Ms(float s)
	{
		int iVar1;
		double dVar2;
		double dVar3;
		double dStack_28;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar3 = (double)(s * 1000.0);
		dVar2 = (double)func_0x05699b50(dVar3,&dStack_28);
		if (0.0 <= s * 1000.0) {
			if (dVar2 != 0.5) {
				dStack_28 = (double)(long)(dVar3 + 0.5);
				goto LAB_027b1c2c;
			}
			dVar2 = 1.0;
		}
		else {
			if (dVar2 != -0.5) {
				dStack_28 = (double)(long)(dVar3 + -0.5);
				goto LAB_027b1c2c;
			}
			dVar2 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar2;
		}
		LAB_027b1c2c:
		iVar1 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar1 = (int)dStack_28;
		}
		return iVar1;
	}

	public static bool WindowOpen(int sinceStartMs)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Match_DeathmatchSettings_o *method_00;
		MethodInfo *extraout_x1;

		if (sinceStartMs < 0) {
			bVar1 = false;
		}
		else {
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo,method);
			}
			method_00 = Wardraft_Match_DeathmatchSettings.Get();
			iVar2 = Wardraft_Match_DzRejoin.Ms(method_00.joinInProgressUntil,method_00);
			bVar1 = sinceStartMs < iVar2;
		}
		return bVar1;
	}

	public static bool MayRejoin(bool startedIn, int sinceStartMs, int msSinceDamage)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Match_DzRejoin_c *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		method_01 = (ulong)(uint)sinceStartMs;
		if (startedIn) {
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_00;
			}
			bVar1 = Wardraft_Match_DzRejoin.WindowOpen(sinceStartMs,method_01);
			if (bVar1) {
				if (-1 < msSinceDamage) {
					method_00 = Wardraft_Match_DzRejoin_TypeInfo;
					if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					iVar2 = Wardraft_Match_DzRejoin.Ms(10.0,method_00);
					return iVar2 <= msSinceDamage;
				}
				return true;
			}
		}
		return false;
	}

	public static int RejoinHealth(int hpAtLeave, bool deadAtLeave, int maxHp)
	{
		if ((0 < hpAtLeave && !deadAtLeave) && hpAtLeave <= maxHp) {
			maxHp = hpAtLeave;
		}
		return maxHp;
	}

	public static float SecondsLeft(int sinceStartMs)
	{
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		MethodInfo *extraout_x1;
		float fVar2;

		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo,method);
		}
		pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar1 != null) {
			fVar2 = pWVar1.joinInProgressUntil + (float)sinceStartMs / -1000.0;
			if (fVar2 <= 0.0) {
				fVar2 = 0.0;
			}
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static string get_LastReason()
	{
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_DzRejoin._LastReason_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReason(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_DzRejoin_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo,method);
		}
		Wardraft_Match_DzRejoin._LastReason_k__BackingField = value;
		pWVar4 = Wardraft_Match_DzRejoin_TypeInfo.static_fields;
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

	public static bool LocalEligibleNow(out float secondsLeft)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Match_RosterEntry_o *pWVar5;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		System_String_o **ppSVar7;
		Wardraft_Match_MatchDirector_o *this;
		int iVar8;
		System_String_o **ppSVar9;
		Wardraft_Combat_CombatNetwork_o *pWVar10;
		float fVar11;
		double dVar12;
		Wardraft_Match_MatchPhase_c *pWVar13;
		float fVar14;
		double dVar15;
		Wardraft_Match_MatchPhase_c *pWStack_68;
		undefined8 uStack_60;
		byte bStack_58;
		undefined8 uStack_38;

		uStack_38 = 0;
		*secondsLeft = 0.0;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_02;
		}
		this = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo,method);
		}
		bVar3 = Wardraft_Match_DzRejoin.quiet;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (bVar3 == false) {
			if (bVar2) {
				ppSVar7 = &"no director";
				goto LAB_027b2154;
			}
			if (this == null) goto LAB_027b25b8;
			bVar3 = Wardraft_Match_MatchDirector.get_Running(this);
			if (bVar3) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone();
				if (!bVar3) {
					ppSVar7 = &"not a pub DRAFT ZONE";
					goto LAB_027b2154;
				}
				if (this._Phase_k__BackingField == 2) {
					bVar3 = Wardraft_Match_MatchDirector.get_LocalInMatch(this);
					if (bVar3) {
						ppSVar7 = &"";
					}
					else {
						ppSVar7 = &"not in the round";
					}
					goto LAB_027b2154;
				}
				pWStack_68 = Wardraft_Match_MatchPhase_TypeInfo;
				uStack_60 = 0xffffffffffffffff;
				bStack_58 = this._Phase_k__BackingField;
				pSVar6 = System_Enum.ToString(&pWStack_68);
				pSVar6 = System_String.Concat("phase ",pSVar6);
			}
			else {
				ppSVar7 = &"director stopped";
		LAB_027b2154:
				pSVar6 = *ppSVar7;
			}
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_DzRejoin._LastReason_k__BackingField = pSVar6;
			func_0x026009b8(Wardraft_Match_DzRejoin_TypeInfo.static_fields,pSVar6);
		}
		else {
			if (bVar2) {
				return false;
			}
			if (this == null) goto LAB_027b25b8;
			bVar3 = Wardraft_Match_MatchDirector.get_Running(this);
			if (!bVar3) {
				return false;
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone();
			if (!bVar3) {
				return false;
			}
			if (this._Phase_k__BackingField != 2) {
				return false;
			}
			bVar3 = Wardraft_Match_MatchDirector.get_LocalInMatch(this);
			if (!bVar3) {
				return false;
			}
		}
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Match_DzRejoin.quiet == false) {
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = Wardraft_Match_DzRejoin._LastReason_k__BackingField;
			if (pSVar6 == null) goto LAB_027b25b8;
			if (0 < pSVar6._stringLength) {
				return false;
			}
		}
		if (this == null) {
		LAB_027b25b8:
			ThrowNullReferenceException();
		}
		pWVar5 = Wardraft_Match_MatchDirector.get_LocalEntry(this);
		if ((pWVar5 == null) || (pWVar5.startedIn == false)) {
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Match_DzRejoin.quiet != false) {
				return false;
			}
			ppSVar7 = &"no roster entry";
			if (pWVar5 != null) {
				ppSVar7 = &"not in the field at the 3-2-1";
			}
			uVar1 = (Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished;
			pSVar6 = *ppSVar7;
			goto joined_r0x027b2338;
		}
		iVar4 = Wardraft_Match_MatchDirector.get_NowMs(this);
		iVar8 = this._MatchStartMs_k__BackingField;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = iVar4 - iVar8;
		pWVar10 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((pWVar10 == null) || (pWVar10._LastDamageTime_k__BackingField <= 0.0)) {
			iVar8 = -1;
		}
		else {
			fVar11 = UnityEngine_Time.get_time();
			fVar14 = pWVar10._LastDamageTime_k__BackingField;
			fVar11 = (fVar11 - fVar14) * 1000.0;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar15 = (double)fVar11;
			dVar12 = (double)func_0x05699b50(dVar15,&pWStack_68);
			if (0.0 <= fVar11) {
				if (dVar12 == 0.5) {
					dVar12 = 1.0;
					goto LAB_027b2400;
				}
				pWVar13 = (long)(dVar15 + 0.5);
			}
			else if (dVar12 == -0.5) {
				dVar12 = -1.0;
		LAB_027b2400:
				pWVar13 = pWStack_68;
				if (((long)(double)pWStack_68 & 1U) != 0) {
					pWVar13 = ((double)pWStack_68 + dVar12);
				}
			}
			else {
				pWVar13 = (long)(dVar15 + -0.5);
			}
			iVar8 = -0x80000000;
			if ((double)pWVar13 != INFINITY) {
				iVar8 = (int)(double)pWVar13;
			}
		}
		uStack_38 = CONCAT44(iVar8,(undefined4)uStack_38);
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Match_DzRejoin.MayRejoin(true,iVar4,iVar8,in_x3);
		method_00 = extraout_x1_03;
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo);
			method_00 = extraout_x1_04;
		}
		if (bVar3) {
			fVar11 = Wardraft_Match_DzRejoin.SecondsLeft(iVar4,method_00);
			*secondsLeft = fVar11;
			return true;
		}
		if (Wardraft_Match_DzRejoin.quiet != false) {
			return false;
		}
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_05;
		}
		bVar3 = Wardraft_Match_DzRejoin.WindowOpen(iVar4,method_00);
		if (bVar3) {
			ppSVar7 = &" ms ago)";
			ppSVar9 = &"in a fight (damage ";
			iVar8 = (int)&uStack_38 + 4;
		}
		else {
			ppSVar7 = &" s)";
			ppSVar9 = &"after 7:00 (";
			iVar8 = (int)&uStack_38;
			uStack_38 = CONCAT44(uStack_38._4_4_,iVar4 / 1000);
		}
		pSVar6 = System_Int32.ToString(iVar8);
		pSVar6 = System_String.Concat(*ppSVar9,pSVar6,*ppSVar7);
		uVar1 = (Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished;
		joined_r0x027b2338:
		if (uVar1 == 0) {
			func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo);
		}
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_DzRejoin._LastReason_k__BackingField = pSVar6;
		func_0x026009b8(Wardraft_Match_DzRejoin_TypeInfo.static_fields,pSVar6);
		return false;
	}

	public static void Snapshot()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Match_DzRejoin_c *pWVar3;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		float fVar4;
		float fVar5;
		float fStack_34;

		fStack_34 = 0.0;
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar1 = (Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished;
			Wardraft_Match_DzRejoin.quiet = true;
			in_x1 = extraout_x1_00;
			if (uVar1 == 0) {
				func_0x02600b6c();
				in_x1 = extraout_x1_01;
			}
		}
		else {
			Wardraft_Match_DzRejoin.quiet = true;
		}
		bVar2 = Wardraft_Match_DzRejoin.LocalEligibleNow(&fStack_34,in_x1);
		fVar5 = fStack_34;
		pWVar3 = Wardraft_Match_DzRejoin_TypeInfo;
		Wardraft_Match_DzRejoin.snapOk = bVar2;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Match_DzRejoin_TypeInfo;
		}
		pWVar3.static_fields.quiet = false;
		fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_DzRejoin.snapLeftAt = fVar5 + fVar4;
		fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
		Wardraft_Match_DzRejoin.snapTakenAt = fVar5;
		return;
	}

	public static bool RecordLocalOffer(string why)
	{
		Wardraft_CargoPlane_Destinations_c *pWVar1;
		bool bVar2;
		bool bVar3;
		System_String_o *pSVar4;
		System_String_array *values;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Match_DzRejoin_StaticFields *pWVar5;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar6;
		float fVar7;
		float fVar8;
		undefined8 uStack_48;

		uStack_48 = 0x0;
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		bVar2 = Wardraft_Match_DzRejoin.LocalEligibleNow((float *)((long)&uStack_48 + 4),method);
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = Wardraft_Match_DzRejoin._LastReason_k__BackingField;
		if (pSVar4 != null) {
			bVar3 = System_String.StartsWith(pSVar4,"in a fight");
			if (!bVar3) {
				if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = Wardraft_Match_DzRejoin._LastReason_k__BackingField;
				if (pSVar4 == null) goto LAB_027b2d8c;
				bVar3 = System_String.StartsWith(pSVar4,"after 7:00");
				if (!bVar3) {
					if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 = Wardraft_Match_DzRejoin._LastReason_k__BackingField;
					if (pSVar4 == null) goto LAB_027b2d8c;
					bVar3 = System_String.StartsWith(pSVar4,"phase ");
					if (!bVar3) {
						if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar4 = Wardraft_Match_DzRejoin._LastReason_k__BackingField;
						if (pSVar4 == null) goto LAB_027b2d8c;
						bVar3 = System_String.StartsWith(pSVar4,"not in the round");
						if (!bVar2 && !bVar3) {
							fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
							if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar5 = Wardraft_Match_DzRejoin_TypeInfo.static_fields;
							if (3.0 <= fVar7 - pWVar5.snapTakenAt) {
								bVar2 = false;
							}
							else {
								if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar5 = Wardraft_Match_DzRejoin_TypeInfo.static_fields;
								}
								bVar3 = pWVar5.snapOk;
								fVar8 = pWVar5.snapLeftAt;
								bVar2 = bVar3 != false;
								fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
								fVar8 = fVar8 - fVar7;
								if (fVar8 <= 0.0) {
									fVar8 = 0.0;
								}
								uStack_48 = CONCAT44(fVar8,(undefined4)uStack_48);
								pSVar4 = "";
								if (bVar3 == false) {
									fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
									if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar7 = fVar7 - Wardraft_Match_DzRejoin.snapTakenAt;
									uStack_48 = CONCAT44(uStack_48._4_4_,fVar7);
									pSVar4 = System_Single.ToString(fVar7,&uStack_48, "F1");
									pSVar4 = System_String.Concat("the last check (",pSVar4," s ago) said no");
								}
								if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Match_DzRejoin._LastReason_k__BackingField = pSVar4;
								func_0x026009b8(Wardraft_Match_DzRejoin_TypeInfo.static_fields,pSVar4);
							}
						}
					}
				}
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = Wardraft_CargoPlane_Destinations_TypeInfo;
			pWVar6 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			pWVar6.LastPubOffer = bVar2;
			if (bVar2 != false) {
				if ((pWVar1._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar6 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				}
				pWVar6.LastPubMode = 2;
				fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
				Wardraft_CargoPlane_Destinations.RejoinDeadline = fVar7 + uStack_48._4_4_;
			}
			values = func_0x02600adc(string___TypeInfo,5);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Match] Left the round (";
					func_0x026009b8(values.m_Items);
					if (1 < (uint)values.Length) {
						values[1] = why;
						func_0x026009b8(values.m_Items + 1,why);
						if (2 < (uint)values.Length) {
							values[2] = "): DRAFT ZONE rejoin ";
							fVar7 = (float)func_0x026009b8();
							if (bVar2 == false) {
								if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar4 = System_String.Concat("not allowed: ", Wardraft_Match_DzRejoin. _LastReason_k__BackingField);
							}
							else {
								pSVar4 = System_Single.ToString(fVar7,((long)&uStack_48 + 4), "F0");
								pSVar4 = System_String.Concat("OFFERED for ",pSVar4," s");
							}
							if (3 < (uint)values.Length) {
								values[3] = pSVar4;
								func_0x026009b8(values.m_Items + 3);
								if (4 < (uint)values.Length) {
									values[4] = ".";
									func_0x026009b8();
									pSVar4 = System_String.Concat(values);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar4);
									return bVar2;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_027b2d8c:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		Wardraft_Match_DzRejoin_StaticFields *pWVar1;

		Wardraft_Match_DzRejoin._LastReason_k__BackingField = "";
		func_0x026009b8(Wardraft_Match_DzRejoin_TypeInfo.static_fields,"");
		pWVar1 = Wardraft_Match_DzRejoin_TypeInfo.static_fields;
		pWVar1.snapLeftAt = -1.0;
		pWVar1.snapTakenAt = -100.0;
		return;
	}
}

