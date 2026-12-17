// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class AchievementRecorder : MonoBehaviour // TypeDefIndex: 482
{
	// Fields
	public static float YukonSeconds; // 0x0
	public static Func<int, string> UidOfActor; // 0x8
	public static Func<bool> TestPublic; // 0x10
	public static Func<bool> TestOnYukon; // 0x18
	private static AchievementRecorder instance; // 0x20
	private MatchDirector hooked; // 0x20
	private CombatNetwork hookedCombat; // 0x28
	private string yukonKey; // 0x30
	private float yukonTime; // 0x38
	private static Nullable<bool> botClient; // 0x28

	// Properties
	public static bool IsBotClient { get; }
	public static float YukonTimer { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Match_AchievementRecorder_o **ppWVar4;
		Wardraft_Match_AchievementRecorder_o *pWVar5;

		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Match_AchievementRecorder.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[Achievements]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<AchievementRecorder>__);
			if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_AchievementRecorder_TypeInfo);
			}
			ppWVar4 = &Wardraft_Match_AchievementRecorder.instance;
			*ppWVar4 = pWVar5;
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
		ThrowNullReferenceException();
	}

	public static bool get_IsBotClient()
	{
		Wardraft_Match_AchievementRecorder_StaticFields *pWVar1;
		System_Nullable_bool__o aSStack_14 [2];

		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Match_AchievementRecorder_TypeInfo.static_fields;
		if ((pWVar1.botClient).hasValue != false) {
			if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar1 = Wardraft_Match_AchievementRecorder_TypeInfo.static_fields;
			}
			if ((pWVar1.botClient).hasValue == false) {
				FUN_04b71cf0(0,Method_System_Nullable<bool>_get_Value__);
			}
			return (pWVar1.botClient).value;
		}
		aSStack_14[0].hasValue = false;
		aSStack_14[0].value = false;
		System_Nullable<bool>.ctor(aSStack_14,false,Method_System_Nullable<bool>__ctor__);
		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_AchievementRecorder.botClient = aSStack_14[0];
		return false;
	}

	public static bool PublicMatch()
	{
		undefined1 uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		int d;
		MethodInfo *method_00;
		System_Func_bool__o *pSVar6;
		System_String_o *value;

		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Match_AchievementRecorder.TestPublic;
		if (pSVar6 != null) {
			if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar6 = Wardraft_Match_AchievementRecorder.TestPublic;
			}
			uVar1 = (*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
			return (bool)uVar1;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		d = Wardraft_CargoPlane_Destinations.get_Current();
		bVar2 = Wardraft_CargoPlane_Destinations.IsMatch(d);
		bVar5 = Wardraft_CargoPlane_Destinations.MatchPrivate;
		bVar3 = Wardraft_Match_MatchNet.get_Online();
		method_00 = (ulong)bVar3;
		value = Wardraft_CargoPlane_Destinations.CurrentPubCode;
		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c(Wardraft_Match_AchievementRecorder_TypeInfo);
		}
		bVar4 = Wardraft_Match_AchievementRecorder.get_IsBotClient(method_00);
		if (bVar3 && (bVar2 && bVar5 == false)) {
			bVar5 = System_String.IsNullOrEmpty(value);
			bVar5 = !bVar4 && !bVar5;
		}
		else {
			bVar5 = false;
		}
		return bVar5;
	}

	public static bool IsPublic(bool inMatch, bool privateMatch, bool online, string pubCode, bool botClient)
	{
		bool bVar1;

		if (((!privateMatch) && (inMatch)) && (online)) {
			bVar1 = System_String.IsNullOrEmpty(pubCode);
			return (bool)(~(bVar1 || botClient) & 1);
		}
		return false;
	}

	public static bool CountsHeadshot(bool headshot, bool playing, bool isPublic, bool ownVictim, bool leaverBody, bool botVictim, bool selfKill)
	{
		return (bool)(~((((((!headshot || !playing) || !isPublic) || ownVictim) || leaverBody) || botVictim) || selfKill) & 1);
	}

	public static bool YukonStep(ref string key, ref float time, string matchKey, bool eligible, bool playing, float dt, float need)
	{
		bool bVar1;
		float fVar2;
		float fVar3;

		if (!eligible) {
			*key = 0x0;
			func_0x026009b8(key,0);
			*time = 0.0;
			return false;
		}
		if (playing) {
			bVar1 = System_String.op_Inequality(matchKey,*key);
			if (bVar1) {
				*key = matchKey;
				func_0x026009b8(key,matchKey);
				fVar2 = 0.0;
			}
			else {
				fVar2 = *time;
				if (fVar2 < 0.0) {
					return false;
				}
			}
			fVar3 = (float)NEON_fminnm(dt,0x3e800000);
			*time = fVar3 + fVar2;
			if (need <= fVar3 + fVar2) {
				*time = -1.0;
				return true;
			}
		}
		return false;
	}

	public static bool OnYukon()
	{
		ushort *puVar1;
		ushort *puVar2;
		undefined1 uVar3;
		bool bVar4;
		System_String_o *pSVar5;
		long lVar6;
		undefined8 uVar7;
		ulong uVar8;
		ulong uVar9;
		long lVar10;
		System_Func_bool__o *pSVar11;
		Wardraft_Maps_MapDefinition_o *x;

		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 = Wardraft_Match_AchievementRecorder.TestOnYukon;
		if (pSVar11 == null) {
			x = Wardraft_Maps_MapState._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar4) {
				return false;
			}
			if (x != null) {
				pSVar5 = x.mapName;
				if (pSVar5 == "Winter") {
					return true;
				}
				if (pSVar5 == null) {
					return false;
				}
				if ("Winter" == null) {
					return false;
				}
				if (pSVar5._stringLength == "Winter"._stringLength) {
					puVar1 = &pSVar5._firstChar;
					puVar2 = &"Winter"._firstChar;
					lVar10 = (long)pSVar5._stringLength << 1;
					if (puVar1 != puVar2) {
						lVar6 = FUN_04b9ca54(0,0,lVar10,0);
						uVar7 = FUN_04b9ca60(lVar10,0);
						uVar8 = FUN_04b9ca6c(uVar7,0);
						if (7 < uVar8) {
							lVar10 = FUN_04b9ca80(uVar7,8,0);
							while( true ) {
								uVar8 = FUN_04b9ca6c(lVar10,0);
								uVar9 = FUN_04b9ca6c(lVar6,0);
								if (uVar8 <= uVar9) {
									return *(long *)((long)puVar1 + lVar10) == *(long *)((long)puVar2 + lVar10);
								}
								uVar8 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar6), *(undefined8 *)((long)puVar2 + lVar6),0);
								if ((uVar8 & 1) != 0) break;
								lVar6 = FUN_04b9ca78(lVar6,8,0);
							}
							return false;
						}
						uVar8 = FUN_04b9ca6c(uVar7,0);
						uVar9 = FUN_04b9ca6c(lVar6,0);
						if (uVar9 < uVar8) {
							do {
								bVar4 = *(char *)((long)puVar1 + lVar6) == *(char *)((long)puVar2 + lVar6);
								if (!bVar4) {
									return bVar4;
								}
								lVar6 = FUN_04b9ca78(lVar6,1,0);
								uVar8 = FUN_04b9ca6c(uVar7,0);
								uVar9 = FUN_04b9ca6c(lVar6,0);
							} while (uVar9 < uVar8);
							return bVar4;
						}
					}
					return true;
				}
				return false;
			}
		LAB_027a661c:
			ThrowNullReferenceException();
		}
		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pSVar11 = Wardraft_Match_AchievementRecorder.TestOnYukon;
			if (pSVar11 == null) goto LAB_027a661c;
		}
		uVar3 = (*(code *)pSVar11.invoke_impl)(pSVar11.method_code,pSVar11.method);
		return (bool)uVar3;
	}

	private static bool IsBotActor(int actor)
	{
		int iVar1;
		System_String_o *pSVar2;
		bool bVar3;
		System_String_o *value;
		undefined8 uVar4;
		undefined8 uVar5;
		long lVar6;
		ulong uVar7;
		long lVar8;
		ulong uVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Func_int__string__o *pSVar10;
		ushort *puVar11;
		ushort *puVar12;

		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_AchievementRecorder_TypeInfo,method);
			method = extraout_x1_00;
		}
		pSVar10 = Wardraft_Match_AchievementRecorder.UidOfActor;
		value = "";
		if (pSVar10 != null) {
			if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_AchievementRecorder_TypeInfo,method);
				pSVar10 = Wardraft_Match_AchievementRecorder.UidOfActor;
				if (pSVar10 == null) goto LAB_027a6718;
			}
			value =  (*(code *)pSVar10.invoke_impl)(pSVar10.method_code,actor,pSVar10.method);
		}
		bVar3 = System_String.IsNullOrEmpty(value);
		pSVar2 = "agent";
		if (bVar3) {
			return false;
		}
		if (value != null) {
			if (pSVar2 == null) {
				func_0x02600a20(&System_ArgumentNullException_TypeInfo);
				uVar4 = func_0x02600c80();
				uVar5 = func_0x02600a20(&"value");
				FUN_04a9ebd0(uVar4,uVar5,0);
				uVar5 = func_0x02600a20(&Method_System_String_StartsWith__);
				FUN_02600b5c(uVar4,uVar5);
			}
			if (value != pSVar2) {
				iVar1 = pSVar2._stringLength;
				if (iVar1 != 0) {
					if (iVar1 <= value._stringLength) {
						puVar12 = &value._firstChar;
						puVar11 = &pSVar2._firstChar;
						if (*puVar12 == *puVar11) {
							if (iVar1 == 1) {
								return true;
							}
							if (puVar12 != puVar11) {
								lVar6 = FUN_04b9ca54(0,0,(long)iVar1 << 1,0);
								uVar4 = FUN_04b9ca60((long)iVar1 << 1,0);
								uVar7 = FUN_04b9ca6c(uVar4,0);
								if (7 < uVar7) {
									lVar8 = FUN_04b9ca80(uVar4,8,0);
									while( true ) {
										uVar7 = FUN_04b9ca6c(lVar8,0);
										uVar9 = FUN_04b9ca6c(lVar6,0);
										if (uVar7 <= uVar9) {
											return *(long *)((long)puVar12 + lVar8) == *(long *)((long)puVar11 + lVar8);
										}
										uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar12 + lVar6), *(undefined8 *)((long)puVar11 + lVar6),0);
										if ((uVar7 & 1) != 0) break;
										lVar6 = FUN_04b9ca78(lVar6,8,0);
									}
									return false;
								}
								uVar7 = FUN_04b9ca6c(uVar4,0);
								uVar9 = FUN_04b9ca6c(lVar6,0);
								if (uVar9 < uVar7) {
									do {
										bVar3 = *(char *)((long)puVar12 + lVar6) == *(char *)((long)puVar11 + lVar6);
										if (!bVar3) {
											return bVar3;
										}
										lVar6 = FUN_04b9ca78(lVar6,1,0);
										uVar7 = FUN_04b9ca6c(uVar4,0);
										uVar9 = FUN_04b9ca6c(lVar6,0);
									} while (uVar9 < uVar7);
									return bVar3;
								}
							}
							return true;
						}
					}
					return false;
				}
			}
			return true;
		}
		LAB_027a6718:
		ThrowNullReferenceException();
	}

	private string MatchKey(MatchDirector d)
	{
		System_String_array *values;
		System_String_o *pSVar1;
		int iStack_24;

		values = func_0x02600adc(string___TypeInfo,5);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = Wardraft_CargoPlane_Destinations.CurrentPubCode;
				func_0x026009b8(values.m_Items);
				if (1 < (uint)values.Length) {
					values[1] = "/";
					func_0x026009b8();
					if (d == null) goto LAB_027a688c;
					iStack_24 = d._MatchId_k__BackingField;
					pSVar1 = System_Int32.ToString((int)&iStack_24);
					if (2 < (uint)values.Length) {
						values[2] = pSVar1;
						func_0x026009b8(values.m_Items + 2,pSVar1);
						if (3 < (uint)values.Length) {
							values[3] = "/";
							func_0x026009b8(values.m_Items + 3);
							iStack_24 = d._MatchStartMs_k__BackingField;
							pSVar1 = System_Int32.ToString((int)&iStack_24);
							if (4 < (uint)values.Length) {
								values[4] = pSVar1;
								func_0x026009b8();
								pSVar1 = System_String.Concat(values);
								return pSVar1;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_027a688c:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		uint uVar1;
		System_String_o *id;
		bool playing;
		bool bVar2;
		int iVar3;
		System_Action_T1__T2__o *pSVar4;
		System_Action_int__bool__o *pSVar5;
		Wardraft_Match_AchievementRecorder_c *pWVar6;
		System_String_o *pSVar7;
		Wardraft_Arsenal_Achievements_c *method_00;
		System_Collections_Generic_List_string__o *__this_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_String_o *extraout_x1_03;
		System_String_o *extraout_x1_04;
		System_String_o *pSVar8;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar9;
		MethodInfo *in_x5;
		System_String_array *pSVar10;
		Wardraft_Match_MatchDirector_o *d;
		Wardraft_Match_MatchDirector_o **ppWVar11;
		Wardraft_Combat_CombatNetwork_o **ppWVar12;
		Wardraft_Match_MatchDirector_o *pWVar13;
		Wardraft_Combat_CombatNetwork_o *pWVar14;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		float dt;
		undefined1 auStack_90 [48];
		System_String_o *pSStack_60;
		System_String_o *pSStack_58;
		System_String_o *pSStack_50;
		System_String_o *pSStack_48;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_02;
		}
		d = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		ppWVar11 = &this.hooked;
		pWVar13 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(d,pWVar13);
		if (bVar2) {
			pWVar13 = *ppWVar11;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar2) {
				pWVar13 = this.hooked;
				pSVar4 =  func_0x02600c80(System_Action<MatchPhase,_MatchPhase>_TypeInfo);
				System_Action<ByteEnum,_ByteEnum>.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_AchievementRecorder_OnPhase__, 0x0);
				if (pWVar13 == null) goto LAB_027a6b98;
				Wardraft_Match_MatchDirector.remove_PhaseChanged(pWVar13,pSVar4);
			}
			*ppWVar11 = d;
			func_0x026009b8(ppWVar11,d);
			pWVar13 = *ppWVar11;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar2) {
				pWVar13 = this.hooked;
				pSVar4 =  func_0x02600c80(System_Action<MatchPhase,_MatchPhase>_TypeInfo);
				System_Action<ByteEnum,_ByteEnum>.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_AchievementRecorder_OnPhase__, 0x0);
				if (pWVar13 == null) {
		LAB_027a6b98:
					ThrowNullReferenceException();
				}
				Wardraft_Match_MatchDirector.add_PhaseChanged(pWVar13,pSVar4);
			}
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar14 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		ppWVar12 = &this.hookedCombat;
		__this_01 = *ppWVar12;
		if (pWVar14 != __this_01) {
			if (__this_01 != null) {
				pSVar5 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
				System_Action<int,_bool>.ctor(pSVar5,this, (longlong)Method_Wardraft_Match_AchievementRecorder_OnKill__, 0x0);
				Wardraft_Combat_CombatNetwork.remove_KillConfirmed(__this_01,pSVar5);
			}
			*ppWVar12 = pWVar14;
			func_0x026009b8(ppWVar12,pWVar14);
			pWVar14 = *ppWVar12;
			if (pWVar14 != null) {
				pSVar5 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
				System_Action<int,_bool>.ctor(pSVar5,this, (longlong)Method_Wardraft_Match_AchievementRecorder_OnKill__, 0x0);
				Wardraft_Combat_CombatNetwork.add_KillConfirmed(pWVar14,pSVar5);
			}
		}
		dt = UnityEngine_Time.get_unscaledDeltaTime();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(d,null);
		if (bVar2) {
			pWVar6 = Wardraft_Match_AchievementRecorder_TypeInfo;
			if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
				pWVar6 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Match_AchievementRecorder.PublicMatch(pWVar6);
			if (!bVar2) goto LAB_027a6c8c;
			pWVar6 = Wardraft_Match_AchievementRecorder_TypeInfo;
			if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
				pWVar6 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Match_AchievementRecorder.OnYukon(pWVar6);
			if (!bVar2) goto LAB_027a6c8c;
			playing = (d._Phase_k__BackingField & 0xfe) == 2;
			pSVar7 = Wardraft_Match_AchievementRecorder.MatchKey((ulong)bVar2,d,pMVar9);
			bVar2 = true;
		}
		else {
		LAB_027a6c8c:
			playing = false;
			bVar2 = false;
			pSVar7 = 0x0;
		}
		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Match_AchievementRecorder.YukonStep(&this.yukonKey,&this.yukonTime,pSVar7,bVar2,playing,dt, Wardraft_Match_AchievementRecorder.YukonSeconds,in_x5);
		if (!bVar2) {
			return;
		}
		pSVar7 = this.yukonKey;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		id = "badge_yk";
		pSVar8 = pSVar7;
		pSStack_48 = 0x0;
		pSStack_50 = 0x0;
		pSStack_58 = 0x0;
		pSStack_60 = 0x0;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pSVar8 = extraout_x1_04;
		}
		Wardraft_Arsenal_Achievements.Find(auStack_90,id,pSVar8);
		pSStack_58 = auStack_90._8_8_;
		pSStack_60 = auStack_90._0_8_;
		pSVar8 = pSStack_60;
		pSStack_48 = auStack_90._24_8_;
		pSStack_50 = auStack_90._16_8_;
		pSStack_60._0_1_ = SUB81(auStack_90._0_8_,0);
		if (pSStack_60._0_1_ != false) {
			pSStack_60 = pSVar8;
			bVar2 = System_String.IsNullOrEmpty(pSVar7);
			if (!bVar2) {
				method_00 = Wardraft_Arsenal_Achievements_TypeInfo;
				if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				__this_00 = Wardraft_Arsenal_Achievements.Keys(method_00);
				pSVar7 = System_String.Concat(id,":",pSVar7);
				if (__this_00 == null) {
		LAB_02c85de4:
					ThrowNullReferenceException();
				}
				bVar2 = System_Collections_Generic_List<object>.Contains(__this_00, pSVar7,  Method_System_Collections_Generic_List<string>_Contains__);
				pMVar9 = Method_System_Collections_Generic_List<string>_Add__;
				if (bVar2) {
					return;
				}
				pSVar10 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar10 == null) goto LAB_02c85de4;
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar10.Length) {
					__this_00._size = uVar1 + 1;
					pSVar10[(int)uVar1] = pSVar7;
					func_0x026009b8(pSVar10.m_Items + (int)uVar1,pSVar7);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_00,pSVar7, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70));
				}
				iVar3 = __this_00._size;
				while (0x30 < iVar3) {
					System_Collections_Generic_List<object>.RemoveAt(__this_00,0, Method_System_Collections_Generic_List<string>_RemoveAt__);
					iVar3 = __this_00._size;
				}
				pSVar7 = System_String.Join("|", __this_00);
				UnityEngine_PlayerPrefs.SetString("wd_ach_keys",pSVar7);
			}
			System_Nullable<Achievements_Def>.get_Value(auStack_90, &pSStack_60, Method_System_Nullable<Achievements_Def>_get_Value__);
			pMVar9 = extraout_x1_05;
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar9 = extraout_x1_06;
			}
			iVar3 = Wardraft_Arsenal_Achievements.Progress(id,pMVar9);
			UnityEngine_PlayerPrefs.SetInt(auStack_90._32_8_,iVar3 + 1);
			UnityEngine_PlayerPrefs.Save();
			Wardraft_Arsenal_Achievements.Bump(method_01);
		}
		return;
	}

	private void OnDestroy()
	{
		System_Action_int__bool__c *pSVar1;
		bool bVar2;
		System_Action_T1__T2__o *__this_00;
		System_Action_int__bool__o *__this_01;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__bool__o *pSVar5;
		MethodInfo *extraout_x1;
		Wardraft_Match_MatchDirector_o *pWVar6;
		Wardraft_Combat_CombatNetwork_o *pWVar7;
		System_Action_int__bool__o *source;

		pWVar6 = this.hooked;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar2) {
			pWVar6 = this.hooked;
			__this_00 =  func_0x02600c80(System_Action<MatchPhase,_MatchPhase>_TypeInfo);
			System_Action<ByteEnum,_ByteEnum>.ctor(__this_00,this, (longlong)Method_Wardraft_Match_AchievementRecorder_OnPhase__, 0x0);
			Wardraft_Match_MatchDirector.remove_PhaseChanged(pWVar6,__this_00);
		}
		pWVar7 = this.hookedCombat;
		if (pWVar7 != null) {
			__this_01 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
			System_Action<int,_bool>.ctor(__this_01,this, (longlong)Method_Wardraft_Match_AchievementRecorder_OnKill__, 0x0);
			source = pWVar7.KillConfirmed;
			do {
				pSVar3 = System_Delegate.Remove(source,__this_01);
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
				pSVar5 = func_0x025c3720(&pWVar7.KillConfirmed,lVar4,source);
				bVar2 = source != pSVar5;
				source = pSVar5;
			} while (bVar2);
			return;
		}
		return;
	}

	private void OnKill(int victim, bool headshot)
	{
		Wardraft_Match_MatchDirector_o *d;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		bool bVar1;
		byte bVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		bool bVar7;
		Wardraft_Match_AchievementRecorder_c *method_00;
		System_String_array *values;
		System_String_o *pSVar8;
		MethodInfo *method_01;
		MethodInfo *method_02;
		int iStack_48;
		int iStack_44;

		iStack_44 = victim;
		iStack_48 = 0;
		if (headshot) {
			d = this.hooked;
			__this_00 = this.hookedCombat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(d,null);
			if ((0 < iStack_44) && (__this_00 != 0x0 && !bVar3)) {
				bVar3 = (__this_00._LastConfirmedKill_k__BackingField).self;
				bVar1 = (__this_00._LastConfirmedKill_k__BackingField).headshot;
				bVar2 = d._Phase_k__BackingField;
				method_00 = Wardraft_Match_AchievementRecorder_TypeInfo;
				if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar4 = Wardraft_Match_AchievementRecorder.PublicMatch(method_00);
				bVar5 = Wardraft_Combat_CombatNetwork.IsOwnActor(__this_00,iStack_44);
				method_02 = 0x0;
				bVar6 = Wardraft_Combat_CombatNetwork.HasLeaverBody(__this_00,iStack_44);
				bVar7 = Wardraft_Match_AchievementRecorder.IsBotActor(iStack_44,method_01);
				if (((bVar3 & 1U) == 0) && (((!bVar5 && (bVar1 & bVar2 == 2 & bVar4) == 1) && !bVar6) && !bVar7)) {
					values = func_0x02600adc(string___TypeInfo,5);
					pSVar8 = Wardraft_Match_AchievementRecorder.MatchKey(values,d,method_02);
					values[0] = pSVar8;
					func_0x026009b8();
					values[1] = "/k";
					func_0x026009b8();
					pSVar8 = System_Int32.ToString((int)&iStack_44);
					values[2] = pSVar8;
					func_0x026009b8();
					values[3] = "@";
					func_0x026009b8();
					iStack_48 = Wardraft_Match_MatchDirector.get_NowMs(d);
					pSVar8 = System_Int32.ToString((int)&iStack_48);
					values[4] = pSVar8;
					func_0x026009b8();
					pSVar8 = System_String.Concat(values);
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Arsenal_Achievements.Add("badge_hs",pSVar8);
				}
			}
		}
		return;
	}

	private void OnPhase(MatchPhase from, MatchPhase to)
	{
		int localUid;
		bool bVar1;
		Wardraft_Match_AchievementRecorder_c *method_00;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *ranked;
		System_Func_int__bool__o *__this_00;
		System_String_o *onceKey;
		MethodInfo *method_01;
		Wardraft_Match_MatchDirector_o *d;

		if ((from == 2) && ((byte)(to - 3) < 2)) {
			d = this.hooked;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(d,null);
			if (!bVar1) {
				method_00 = Wardraft_Match_AchievementRecorder_TypeInfo;
				if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar1 = Wardraft_Match_AchievementRecorder.PublicMatch(method_00);
				if (bVar1) {
					ranked = Wardraft_Match_MatchRoster.get_Ranked(d.Roster);
					localUid = d._LocalUid_k__BackingField;
					__this_00 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
					method_01 = 0x0;
					System_Func<int,_bool>.ctor(__this_00,0x0, (longlong)Method_Wardraft_Match_AchievementRecorder_IsBotActor__, 0x0);
					if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Match_AchievementRecorder.CountsAsWin(ranked,localUid,__this_00,method_01);
					if (bVar1) {
						onceKey = Wardraft_Match_AchievementRecorder.MatchKey(0x1,d,__this_00);
						if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Arsenal_Achievements.Add("badge_win",onceKey);
					}
				}
			}
		}
		return;
	}

	public static bool CountsAsWin(IReadOnlyList<RosterEntry> ranked, int localUid, Func<int, bool> isBot)
	{
		ushort uVar1;
		bool bVar2;
		uint uVar3;
		VirtualInvokeData *pVVar4;
		long *plVar5;
		undefined8 *puVar6;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar7;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		long lVar11;
		int iVar12;

		pSVar7 = ranked.klass;
		uVar1._0_1_ = (pSVar7._2).rank;
		uVar1._1_1_ = (pSVar7._2).minimumAlignment;
		uVar9 = (ulong)uVar1;
		if (uVar9 != 0) {
			piVar10 = &((pSVar7._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
					pVVar4 = pSVar7.vtable + *piVar10;
					goto LAB_027a7520;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		pVVar4 = (VirtualInvokeData *) func_0x025e35b8(ranked,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027a7520:
		plVar5 = (long *)(*pVVar4.methodPtr)(ranked,pVVar4.method);
		iVar12 = 0;
		lVar8 = 0;
		do {
			lVar11 = lVar8;
			lVar8 = *plVar5;
			uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
			if (uVar9 != 0) {
				piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar10 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar6 = (undefined8 *)(lVar8 + (long)*piVar10 * 0x10 + 0x138);
						goto LAB_027a75a0;
					}
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027a75a0:
			uVar9 = (*(code *)*puVar6)(plVar5,puVar6[1]);
			if ((uVar9 & 1) == 0) {
				if (plVar5 == (long *)0x0) goto LAB_027a76b4;
				lVar8 = *plVar5;
				uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
				if (uVar9 == 0) goto LAB_027a768c;
				piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
				break;
			}
			lVar8 = *plVar5;
			uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
			if (uVar9 != 0) {
				piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar10 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
						puVar6 = (undefined8 *)(lVar8 + (long)*piVar10 * 0x10 + 0x138);
						goto LAB_027a75fc;
					}
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
			puVar6 = (undefined8 *) func_0x025e35b8(plVar5,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027a75fc:
			lVar8 = (*(code *)*puVar6)(plVar5,puVar6[1]);
			if (isBot == null) {
				iVar12 = iVar12 + 1;
			}
			else {
				uVar3 = (*(code *)isBot.invoke_impl) (isBot.method_code,*(undefined4 *)(lVar8 + 0x14),isBot.method);
				iVar12 = iVar12 + (~uVar3 & 1);
			}
			if (*(int *)(lVar8 + 0x10) != localUid) {
				lVar8 = lVar11;
			}
		} while( true );
		while( true ) {
			uVar9 = uVar9 - 1;
			piVar10 = piVar10 + 4;
			if (uVar9 == 0) break;
			if (*(System_IDisposable_c **)(piVar10 + -2) == System_IDisposable_TypeInfo) {
				puVar6 = (undefined8 *)(lVar8 + (long)*piVar10 * 0x10 + 0x138);
				goto LAB_027a76a8;
			}
		}
		LAB_027a768c:
		puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_027a76a8:
		(*(code *)*puVar6)(plVar5,puVar6[1]);
		LAB_027a76b4:
		bVar2 = false;
		if ((lVar11 != 0) && (1 < iVar12)) {
			if ((*(char *)(lVar11 + 0x29) == '\0') && ((*(int *)(lVar11 + 0x20) < 1 && (*(int *)(lVar11 + 0x24) < 1)))) {
				bVar2 = false;
			}
			else {
				bVar2 = *(int *)(lVar11 + 0x34) == 1;
			}
		}
		return bVar2;
	}

	private void TickYukon(MatchDirector d, float dt)
	{
		uint uVar1;
		System_String_o *id;
		bool playing;
		bool bVar2;
		int iVar3;
		Wardraft_Match_AchievementRecorder_c *pWVar4;
		System_String_o *pSVar5;
		Wardraft_Arsenal_Achievements_c *method_00;
		System_Collections_Generic_List_string__o *__this_00;
		MethodInfo *method_01;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar7;
		MethodInfo *in_x5;
		System_String_array *pSVar8;
		undefined1 auStack_90 [48];
		System_String_o *pSStack_60;
		System_String_o *pSStack_58;
		System_String_o *pSStack_50;
		System_String_o *pSStack_48;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar7 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(d,null);
		if (bVar2) {
			pWVar4 = Wardraft_Match_AchievementRecorder_TypeInfo;
			if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Match_AchievementRecorder.PublicMatch(pWVar4);
			if (!bVar2) goto LAB_027a6c8c;
			pWVar4 = Wardraft_Match_AchievementRecorder_TypeInfo;
			if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Match_AchievementRecorder.OnYukon(pWVar4);
			if (!bVar2) goto LAB_027a6c8c;
			playing = (d._Phase_k__BackingField & 0xfe) == 2;
			pSVar5 = Wardraft_Match_AchievementRecorder.MatchKey((ulong)bVar2,d,pMVar7);
			bVar2 = true;
		}
		else {
		LAB_027a6c8c:
			playing = false;
			bVar2 = false;
			pSVar5 = 0x0;
		}
		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Match_AchievementRecorder.YukonStep(&this.yukonKey,&this.yukonTime,pSVar5,bVar2,playing,dt, Wardraft_Match_AchievementRecorder.YukonSeconds,in_x5);
		if (!bVar2) {
			return;
		}
		pSVar5 = this.yukonKey;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		id = "badge_yk";
		pSVar6 = pSVar5;
		pSStack_48 = 0x0;
		pSStack_50 = 0x0;
		pSStack_58 = 0x0;
		pSStack_60 = 0x0;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pSVar6 = extraout_x1_00;
		}
		Wardraft_Arsenal_Achievements.Find(auStack_90,id,pSVar6);
		pSStack_58 = auStack_90._8_8_;
		pSStack_60 = auStack_90._0_8_;
		pSVar6 = pSStack_60;
		pSStack_48 = auStack_90._24_8_;
		pSStack_50 = auStack_90._16_8_;
		pSStack_60._0_1_ = SUB81(auStack_90._0_8_,0);
		if (pSStack_60._0_1_ != false) {
			pSStack_60 = pSVar6;
			bVar2 = System_String.IsNullOrEmpty(pSVar5);
			if (!bVar2) {
				method_00 = Wardraft_Arsenal_Achievements_TypeInfo;
				if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				__this_00 = Wardraft_Arsenal_Achievements.Keys(method_00);
				pSVar5 = System_String.Concat(id,":",pSVar5);
				if (__this_00 == null) {
		LAB_02c85de4:
					ThrowNullReferenceException();
				}
				bVar2 = System_Collections_Generic_List<object>.Contains(__this_00, pSVar5,  Method_System_Collections_Generic_List<string>_Contains__);
				pMVar7 = Method_System_Collections_Generic_List<string>_Add__;
				if (bVar2) {
					return;
				}
				pSVar8 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar8 == null) goto LAB_02c85de4;
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar8.Length) {
					__this_00._size = uVar1 + 1;
					pSVar8[(int)uVar1] = pSVar5;
					func_0x026009b8(pSVar8.m_Items + (int)uVar1,pSVar5);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_00,pSVar5, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
				}
				iVar3 = __this_00._size;
				while (0x30 < iVar3) {
					System_Collections_Generic_List<object>.RemoveAt(__this_00,0, Method_System_Collections_Generic_List<string>_RemoveAt__);
					iVar3 = __this_00._size;
				}
				pSVar5 = System_String.Join("|", __this_00);
				UnityEngine_PlayerPrefs.SetString("wd_ach_keys",pSVar5);
			}
			System_Nullable<Achievements_Def>.get_Value(auStack_90, &pSStack_60, Method_System_Nullable<Achievements_Def>_get_Value__);
			pMVar7 = extraout_x1_01;
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar7 = extraout_x1_02;
			}
			iVar3 = Wardraft_Arsenal_Achievements.Progress(id,pMVar7);
			UnityEngine_PlayerPrefs.SetInt(auStack_90._32_8_,iVar3 + 1);
			UnityEngine_PlayerPrefs.Save();
			Wardraft_Arsenal_Achievements.Bump(method_01);
		}
		return;
	}

	public static float get_YukonTimer()
	{
		bool bVar1;
		Wardraft_Match_AchievementRecorder_o *pWVar2;
		float fVar3;

		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Match_AchievementRecorder.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		fVar3 = 0.0;
		if (bVar1) {
			if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Match_AchievementRecorder.instance;
			fVar3 = pWVar2.yukonTime;
		}
		return fVar3;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Match_AchievementRecorder.YukonSeconds = 120.0;
		return;
	}
}

