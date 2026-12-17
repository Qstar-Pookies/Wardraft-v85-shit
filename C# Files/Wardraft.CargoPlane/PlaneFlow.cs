// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class PlaneFlow.<>c // TypeDefIndex: 287
{
	// Fields
	public static readonly PlaneFlow.<>c <>9; // 0x0
	public static Func<string> <>9__2_0; // 0x8
	public static Func<string> <>9__2_1; // 0x10
	public static Func<bool> <>9__35_4; // 0x18
	public static Func<bool> <>9__35_5; // 0x20
	public static Action <>9__42_1; // 0x28
	public static Func<bool> <>9__58_1; // 0x30
	public static Action <>9__58_4; // 0x38
	public static Action <>9__64_0; // 0x40
	public static Action <>9__64_1; // 0x48
	public static Action <>9__64_2; // 0x50
	public static Action <>9__64_3; // 0x58
	public static Action <>9__82_0; // 0x60

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_PlaneFlow___c_o *this;
		Wardraft_CargoPlane_PlaneFlow___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_CargoPlane_PlaneFlow_<>c.__9 = this;
		pWVar4 = Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo.static_fields;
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

	internal string <TickApps>b__2_0()
	{
		int iVar1;
		ushort uVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_IO_Stream_o *s;
		Wardraft_Match_MatchDirector_c *method_00;
		System_String_array *names;
		VirtualInvokeData *pVVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		bool bVar9;
		System_IO_Stream_c *pSVar10;
		ulong uVar11;
		int *piVar12;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		bVar9 = Wardraft_Match_MatchDirector.loadedKnown;
		func_0x02600a90();
		if (bVar9 == false) {
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_Loading_DeviceSetup.Text("dREaABVS9+7+/4/Kz8XP");
			s = func_0x02600c80(System_IO_FileStream_TypeInfo);
			method_01 = 0x3;
			System_IO_FileStream.ctor(s,pSVar4,3,1,3,1);
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			names = Wardraft_Match_MatchDirector.LoadedNames(method_00);
			pSVar4 = Wardraft_Match_MatchDirector.FindName(s,names,method_01);
			if (s != null) {
				pSVar10 = s.klass;
				uVar2._0_1_ = (pSVar10._2).rank;
				uVar2._1_1_ = (pSVar10._2).minimumAlignment;
				uVar11 = (ulong)uVar2;
				if (uVar11 != 0) {
					piVar12 = &((pSVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == System_IDisposable_TypeInfo) {
							pVVar5 = &(pSVar10.vtable)._0_Equals + *piVar12;
							goto LAB_027f21b8;
						}
						uVar11 = uVar11 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar11 != 0);
				}
				pVVar5 = (VirtualInvokeData *)func_0x025e35b8(s,System_IDisposable_TypeInfo,0);
		LAB_027f21b8:
				(*pVVar5.methodPtr)(s,pVVar5.method);
			}
			if (pSVar4 != null) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				func_0x02600a90();
				Wardraft_Match_MatchDirector.loadedKnown = true;
				if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = Wardraft_Loading_DeviceSetup.Text("Mw8CChUJ4e+y9M/Djp0=");
				pSVar3 = ")";
				pSVar8 = pSVar4;
				pSVar7 = ")";
				if (((((pSVar6 != null) && (pSVar6._stringLength != 0)) && (pSVar8 = pSVar6, pSVar4 != null)) && ((pSVar4._stringLength != 0 && (pSVar7 = pSVar4, ")" != null)))) && (")"._stringLength != 0)) {
					pSVar7 =  func_0x026167fc(pSVar4._stringLength + pSVar6._stringLength + ")"._stringLength);
					FUN_049b0c54(pSVar7,0,pSVar6);
					FUN_049b0c54(pSVar7,pSVar6._stringLength,pSVar4);
					FUN_049b0c54(pSVar7,pSVar4._stringLength + pSVar6._stringLength,pSVar3);
					return pSVar7;
				}
				if ((pSVar8 == null) || (pSVar8._stringLength == 0)) {
					bVar9 = true;
				}
				else {
					bVar9 = false;
				}
				if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
					pSVar7 = pSVar8;
					if (bVar9) {
						pSVar7 = string.Empty;
					}
				}
				else if (!bVar9) {
					iVar1 = pSVar8._stringLength;
					pSVar4 = func_0x026167fc(pSVar7._stringLength + iVar1);
					FUN_049b0c54(pSVar4,0,pSVar8);
					FUN_049b0c54(pSVar4,iVar1,pSVar7);
					pSVar7 = pSVar4;
				}
				return pSVar7;
			}
		}
		return 0x0;
	}

	internal string <TickApps>b__2_1()
	{
		uint uVar1;
		int port;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_o *str1;
		System_String_o *str2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		ulong uVar4;
		System_Int32_array *pSVar5;
		ulong uVar6;
		int aiStack_34 [3];

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
			method = extraout_x1_05;
		}
		aiStack_34[0] = 0;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		bVar2 = Wardraft_Audio_AudioRecovery.routeKnown;
		func_0x02600a90();
		if (bVar2 == false) {
			method_00 = extraout_x1_00;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			pSVar5 = Wardraft_Audio_AudioRecovery.Routes;
			if (0 < (int)pSVar5.Length) {
				uVar6 = 0;
				uVar4 = pSVar5.Length & 0xffffffff;
				do {
					port = pSVar5[uVar6];
					aiStack_34[0] = port;
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_02;
					}
					bVar2 = Wardraft_Audio_AudioRecovery.RouteAnswers(port,method_00);
					if (bVar2) {
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						func_0x02600a90();
						Wardraft_Audio_AudioRecovery.routeKnown = true;
						if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Loading_DeviceSetup.Text("KQ4FCgIV7eX1ucnUjtnVsL60traIitSUbCl8eH1EQBNKLjo7dg==");
						str1 = System_Int32.ToString((int)aiStack_34);
						str2 = Wardraft_Loading_DeviceSetup.Text("ekkdAR8L4fnh+MyHw9rY476+t7PP");
						pSVar3 = System_String.Concat(pSVar3,str1,str2);
						return pSVar3;
					}
					uVar1 = (uint)pSVar5.Length;
					uVar4 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
					method_00 = extraout_x1_03;
				} while ((long)uVar6 < (long)(int)uVar1);
			}
		}
		return 0x0;
	}

	internal bool <Awake>b__35_4()
	{
		int iVar1;
		Wardraft_CargoPlane_Destinations_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			method = extraout_x1_01;
		}
		method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		iVar1 = Wardraft_CargoPlane_Destinations.get_Current(method_00);
		return iVar1 != 2 && iVar1 != 4;
	}

	internal bool <Awake>b__35_5()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
		if (iVar2 == 3) {
			bVar1 = true;
		}
		else {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
			bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar2);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_Destinations.MatchPrivate != false;
			}
			else {
				bVar1 = false;
			}
		}
		return bVar1;
	}

	internal void <SeamlessRoutine>b__42_1()
	{
		bool bVar1;
		System_String_o *pSVar2;
		Wardraft_CargoPlane_Destinations_c *pWVar3;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_PlaneFlow_StaticFields *pWVar4;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		pSVar2 = Wardraft_CargoPlane_Destinations.get_PlaneLabel();
		bVar1 = System_String.op_Equality(pSVar2,Wardraft_CargoPlane_Destinations.SwitchLabel);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_CargoPlane_Destinations.SwitchLabel;
			if (pSVar2 == null) goto LAB_02cc390c;
			if (0 < pSVar2._stringLength) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo);
				}
				pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo;
				pWVar4 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
				pWVar4.LastSwitchLabelFrames = pWVar4.LastSwitchLabelFrames + 1;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
					pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo;
				}
				pWVar4.LastSwitchLabel = pWVar3.static_fields.SwitchLabel;
				func_0x026009b8(&pWVar4.LastSwitchLabel);
			}
		}
		if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_Loading_NetNotice.get_Current();
		bVar1 = System_String.IsNullOrEmpty(pSVar2);
		if (!bVar1) {
			if (pSVar2 == null) {
		LAB_02cc390c:
				ThrowNullReferenceException();
			}
			bVar1 = System_String.StartsWith(pSVar2,"JOINING");
			if ((bVar1) || (bVar1 = System_String.StartsWith(pSVar2,"LEAVING CODE"), bVar1)) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneFlow.LastSwitchNoticeFrames = Wardraft_CargoPlane_PlaneFlow.LastSwitchNoticeFrames + 1;
			}
		}
		return;
	}

	internal bool <JumpRoutine>b__58_1()
	{
		return true;
	}

	internal void <JumpRoutine>b__58_4()
	{
		MethodInfo *extraout_x1;
		GorillaLocomotion_Player_o *player;

		player = GorillaLocomotion_Player._instance;
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_LocomotionTeleport.SetFrozen(player,true);
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = true;
		return;
	}

	internal void <TravelRoutine>b__64_0()
	{
		Wardraft_CargoPlane_Destinations_c *pWVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_String_array *values;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		Wardraft_Match_DzRejoin_StaticFields *pWVar7;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar8;
		Wardraft_CargoPlane_PlaneFlow_StaticFields *pWVar9;
		float fVar10;
		float fVar11;
		undefined1 auStack_48 [4];
		float afStack_44 [5];

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
		}
		if (Wardraft_CargoPlane_PlaneFlow.SkipNextRejoinOffer != false) {
			fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
			if (fVar10 - pWVar9.SkipNextRejoinOfferAt < 30.0) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar9 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
				}
				pWVar9.SkipNextRejoinOffer = false;
				goto LAB_02cc3b70;
			}
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlow.SkipNextRejoinOffer = false;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
		if (iVar4 != 2) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar4 != 4) {
				return;
			}
		LAB_02cc3b70:
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.LastPubOffer = false;
			return;
		}
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = "leave";
		method_00 = 0x0;
		_auStack_48 = 0x0;
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		bVar2 = Wardraft_Match_DzRejoin.LocalEligibleNow((float *)(auStack_48 + 4),method_00);
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_Match_DzRejoin._LastReason_k__BackingField;
		if (pSVar5 != null) {
			bVar3 = System_String.StartsWith(pSVar5,"in a fight");
			if (!bVar3) {
				if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Match_DzRejoin._LastReason_k__BackingField;
				if (pSVar5 == null) goto LAB_027b2d8c;
				bVar3 = System_String.StartsWith(pSVar5,"after 7:00");
				if (!bVar3) {
					if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 = Wardraft_Match_DzRejoin._LastReason_k__BackingField;
					if (pSVar5 == null) goto LAB_027b2d8c;
					bVar3 = System_String.StartsWith(pSVar5,"phase ");
					if (!bVar3) {
						if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar5 = Wardraft_Match_DzRejoin._LastReason_k__BackingField;
						if (pSVar5 == null) goto LAB_027b2d8c;
						bVar3 = System_String.StartsWith(pSVar5,"not in the round");
						if (!bVar2 && !bVar3) {
							fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
							if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar7 = Wardraft_Match_DzRejoin_TypeInfo.static_fields;
							if (3.0 <= fVar10 - pWVar7.snapTakenAt) {
								bVar2 = false;
							}
							else {
								if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar7 = Wardraft_Match_DzRejoin_TypeInfo.static_fields;
								}
								bVar3 = pWVar7.snapOk;
								fVar11 = pWVar7.snapLeftAt;
								bVar2 = bVar3 != false;
								fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
								fVar11 = fVar11 - fVar10;
								if (fVar11 <= 0.0) {
									fVar11 = 0.0;
								}
								_auStack_48 = CONCAT44(fVar11,auStack_48);
								pSVar5 = "";
								if (bVar3 == false) {
									fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
									if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar10 = fVar10 - Wardraft_Match_DzRejoin.snapTakenAt;
									_auStack_48 = CONCAT44(afStack_44[0],fVar10);
									pSVar5 = System_Single.ToString(fVar10,auStack_48, "F1");
									pSVar5 = System_String.Concat("the last check (",pSVar5," s ago) said no");
								}
								if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Match_DzRejoin._LastReason_k__BackingField = pSVar5;
								func_0x026009b8(Wardraft_Match_DzRejoin_TypeInfo.static_fields,pSVar5);
							}
						}
					}
				}
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = Wardraft_CargoPlane_Destinations_TypeInfo;
			pWVar8 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			pWVar8.LastPubOffer = bVar2;
			if (bVar2 != false) {
				if ((pWVar1._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar8 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				}
				pWVar8.LastPubMode = 2;
				fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
				Wardraft_CargoPlane_Destinations.RejoinDeadline = fVar10 + afStack_44[0];
			}
			values = func_0x02600adc(string___TypeInfo,5);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Match] Left the round (";
					func_0x026009b8(values.m_Items);
					if (1 < (uint)values.Length) {
						values[1] = pSVar6;
						func_0x026009b8(values.m_Items + 1,pSVar6);
						if (2 < (uint)values.Length) {
							values[2] = "): DRAFT ZONE rejoin ";
							fVar10 = (float)func_0x026009b8();
							if (bVar2 == false) {
								if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar6 = System_String.Concat("not allowed: ", Wardraft_Match_DzRejoin. _LastReason_k__BackingField);
							}
							else {
								pSVar6 = System_Single.ToString(fVar10,(auStack_48 + 4), "F0");
								pSVar6 = System_String.Concat("OFFERED for ",pSVar6," s");
							}
							if (3 < (uint)values.Length) {
								values[3] = pSVar6;
								func_0x026009b8(values.m_Items + 3);
								if (4 < (uint)values.Length) {
									values[4] = ".";
									func_0x026009b8();
									pSVar6 = System_String.Concat(values);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar6);
									return;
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

	internal void <TravelRoutine>b__64_1()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Match_MatchDirector_o *__this_00;
		Wardraft_Combat_LocalPlayerLife_o *__this_01;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
		if (iVar2 == 2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar1) {
				if (__this_00 == null) {
		LAB_02cc3d74:
					ThrowNullReferenceException();
				}
				bVar1 = Wardraft_Match_MatchDirector.get_Running(__this_00);
				if (((bVar1) && (__this_00._Phase_k__BackingField == 2)) && (bVar1 = Wardraft_Match_MatchDirector.get_LocalInMatch(__this_00), bVar1)) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
					if (bVar1) {
						if (__this_01 == null) goto LAB_02cc3d74;
						bVar1 = Wardraft_Combat_LocalPlayerLife.get_IsDead(__this_01);
						if (!bVar1) {
							bVar1 = Wardraft_Combat_LocalPlayerLife.get_IsDead(__this_01);
							if (!bVar1) {
								Wardraft_Combat_LocalPlayerLife.DropEverything(__this_01,method_00);
							}
							return;
						}
					}
				}
			}
		}
		return;
	}

	internal void <TravelRoutine>b__64_2()
	{
		Wardraft_Combat_LocalPlayerLife_c *__this_00;
		bool bVar1;
		int iVar2;
		long lVar3;
		undefined8 *puVar4;
		System_Byte_array *payload;
		Wardraft_Combat_PlayerCombatState_o *__this_01;
		Wardraft_Combat_DeathCam_o *__this_02;
		Wardraft_Combat_CombatNetwork_o *pWVar5;
		MethodInfo *method_00;
		System_Action_o *pSVar6;
		UnityEngine_Coroutine_o *routine;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar7;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *in_x4;
		ulong uVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		Wardraft_Combat_LocalPlayerLife_o *__this_03;
		Wardraft_Network_Items_NetWriter_o *__this_04;
		ulong uVar10;
		float fVar11;
		double dVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o v;
		double dStack_58;

		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
			method = extraout_x1_05;
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
			method = extraout_x1_07;
		}
		__this_03 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_03,null);
		if (bVar1) {
			bVar1 = Wardraft_Combat_LocalPlayerLife.get_IsDead(__this_03);
			if (bVar1) {
				routine = __this_03.death;
				pMVar7 = 0x0;
				if (routine != null) {
					UnityEngine_MonoBehaviour.StopCoroutine(__this_03,routine);
					__this_03.death = 0x0;
					func_0x026009b8(&__this_03.death,0);
					pMVar7 = extraout_x1;
				}
				__this_03.needsSessionSpawn = false;
				__this_03.respawnToken = __this_03.respawnToken + 1;
				__this_02 = Wardraft_Combat_LocalPlayerLife.get_Cam(__this_03,pMVar7);
				if (__this_02 != null) {
					Wardraft_Combat_DeathCam.End(__this_02);
					Wardraft_Combat_LocalPlayerLife.HideDeathUi(__this_03,method_01);
					__this_03._Spectating_k__BackingField = false;
					pMVar7 = extraout_x1_00;
					if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar7 = extraout_x1_01;
					}
					if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar7 = extraout_x1_03;
					}
					__this_00 = Wardraft_Combat_LocalPlayerLife_TypeInfo;
					Wardraft_Combat_LocalPlayerLife._BlackHeld_k__BackingField = false;
					pWVar5 = Wardraft_Combat_LocalPlayerLife.get_Core(__this_00,pMVar7);
					if (pWVar5 == null) {
						return;
					}
					pWVar5 = Wardraft_Combat_LocalPlayerLife.get_Core(pWVar5,method_02);
					if (pWVar5 != null) {
						if (pWVar5._LocalDead_k__BackingField == false) {
							return;
						}
						pWVar5 = Wardraft_Combat_LocalPlayerLife.get_Core(pWVar5,method_03);
						if (pWVar5 != null) {
							pWVar5._LocalDead_k__BackingField = false;
							pWVar5._LocalKilledBy_k__BackingField = 0;
							pWVar5._LocalKilledSelf_k__BackingField = false;
							pWVar5.regenAccum = 0.0;
							pWVar5._LastDamageTime_k__BackingField = -1000.0;
							pWVar5._LocalHealth_k__BackingField = pWVar5.maxHealth;
							pWVar5._LocalProtectedUntil_k__BackingField = -1.0;
							if (pWVar5.writer != null) {
								Wardraft_Network_Items_NetWriter.Clear(pWVar5.writer);
								if (pWVar5.writer != null) {
									Wardraft_Network_Items_NetWriter.Byte(pWVar5.writer,(byte)pWVar5._LocalHealth_k__BackingField);
									__this_04 = pWVar5.writer;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									dVar12 = (double)func_0x05699b50(0,&dStack_58);
									if (dVar12 == 0.5) {
										if (((long)dStack_58 & 1U) != 0) {
											dStack_58 = dStack_58 + 1.0;
										}
									}
									else {
										dStack_58 = 0.0;
									}
									iVar2 = -0x80000000;
									if (dStack_58 != INFINITY) {
										iVar2 = (int)dStack_58;
									}
									if (0xfffe < iVar2) {
										iVar2 = 0xffff;
									}
									if (__this_04 != null) {
										Wardraft_Network_Items_NetWriter.UShort(__this_04,(ushort)iVar2 & ((ushort)(iVar2 >> 0x1f) ^ 0xffff));
										if (pWVar5.writer != null) {
											pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar11 = 0.0 - (pUVar9.zeroVector).x;
											fVar13 = 0.0 - (pUVar9.zeroVector).y;
											fVar14 = 0.0 - (pUVar9.zeroVector).z;
											fVar11 = fVar14 * fVar14 + fVar11 * fVar11 + fVar13 * fVar13;
											Wardraft_Network_Items_NetWriter.Bool(pWVar5.writer,9.9999994e-11 <= fVar11);
											if (9.9999994e-11 <= fVar11) {
												if (pWVar5.writer == null) goto LAB_02bcd490;
												v.z = 0.0 - (pWVar5._WorldOrigin_k__BackingField).z;
												v.y = 0.0 - (pWVar5._WorldOrigin_k__BackingField).y;
												v.x = 0.0 - (pWVar5._WorldOrigin_k__BackingField).x;
												Wardraft_Network_Items_NetWriter.Vector3(pWVar5.writer,v);
											}
											iVar2 = pWVar5._LocalLife_k__BackingField + 1;
											pWVar5._LocalLife_k__BackingField = iVar2;
											if (pWVar5.writer != null) {
												Wardraft_Network_Items_NetWriter.Int(pWVar5.writer,iVar2);
												if (pWVar5.writer != null) {
													payload = Wardraft_Network_Items_NetWriter.ToArray(pWVar5.writer);
													Wardraft_Combat_CombatNetwork.Send(pWVar5,0xa3,payload,0,in_x4);
													fVar11 = UnityEngine_Time.get_unscaledTime();
													pWVar5.nextHeartbeat = fVar11 + 4.0;
													iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar5,method_00);
													__this_01 = Wardraft_Combat_CombatNetwork.FindPlayer(pWVar5,iVar2,payload);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													bVar1 = UnityEngine_Object.op_Inequality(__this_01, 0x0);
													if (bVar1) {
														if (__this_01 == null) goto LAB_02bcd490;
														if (__this_01._IsLocal_k__BackingField != false) {
															Wardraft_Combat_PlayerCombatState.Respawn(__this_01,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
														}
													}
													pSVar6 = pWVar5.LocalRespawned;
													if (pSVar6 != null) {
														lVar3 = (*(pSVar6.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar6,(pSVar6.klass.vtable)._9_GetInvocationList. method);
														if (0 < (int)*(ulong *)(lVar3 + 0x18)) {
															uVar10 = 0;
															uVar8 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
															do {
																puVar4 = *(undefined8 **)(lVar3 + 0x20 + uVar10 * 8);
																if (*puVar4 != System_Action_TypeInfo) {
																	ThrowInvalidCastException();
																}
																(*(code *)puVar4[3])(puVar4[8],puVar4[5]);
																uVar8 = (ulong)*(uint *)(lVar3 + 0x18);
																uVar10 = uVar10 + 1;
															} while ((long)uVar10 < (long)(int)*(uint *)(lVar3 + 0x18));
														}
													}
													return;
												}
											}
										}
									}
								}
							}
		LAB_02bcd490:
							ThrowNullReferenceException();
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	internal void <TravelRoutine>b__64_3()
	{
		MethodInfo *extraout_x1;
		GorillaLocomotion_Player_o *player;

		player = GorillaLocomotion_Player._instance;
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_LocomotionTeleport.SetFrozen(player,true);
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = true;
		return;
	}

	internal void <HookGate>b__82_0()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_CargoPlane_PlaneFlow_o *x;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Destinations.NetFallbackOffline != false) {
				x.fallbackSeen = true;
				x.gateRetry = true;
				x.nextOnlineTry = 0.0;
				x.retryStep = 0;
			}
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<>c__DisplayClass42_0 // TypeDefIndex: 288
{
	// Fields
	public Destination dest; // 0x10
	public Task<bool> task; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <SeamlessRoutine>b__0()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Threading_Tasks_Task_bool__o *pSVar4;
		MethodInfo *extraout_x1;
		System_Func_Destination__Task_bool___o *pSVar5;
		System_Threading_Tasks_Task_bool__o **ppSVar6;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		pSVar5 = Wardraft_CargoPlane_Destinations.Switcher;
		if (pSVar5 != null) {
			pSVar4 =  (*(code *)pSVar5.invoke_impl)(pSVar5.method_code,this.dest,pSVar5.method);
			ppSVar6 = &this.task;
			*ppSVar6 = pSVar4;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppSVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppSVar6 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<>c__DisplayClass58_0 // TypeDefIndex: 289
{
	// Fields
	public bool diving; // 0x10
	public SkyDive dive; // 0x18
	public Vector3 velocity; // 0x20
	public TabletDevice tab; // 0x30
	public PartyMode mode; // 0x38
	public Destination dest; // 0x3C
	public PlaneFlow <>4__this; // 0x40
	public CloudFall cloud; // 0x48

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <JumpRoutine>b__0()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_SkyDive_o *x;

		x = this.dive;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = Wardraft_CargoPlane_SkyDive.Begin(this.dive,this.velocity);
		}
		else {
			bVar1 = false;
		}
		this.diving = bVar1;
		return;
	}

	internal void <JumpRoutine>b__2()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_CargoPlane_TabletDevice_o *__this_00;
		Wardraft_CargoPlane_TabletDock_o *x;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Object_o *x_00;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Quaternion_o UVar5;

		__this_00 = this.tab;
		x = __this_00.dock;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (__this_00.dock != null) {
			pUVar3 = __this_00.dock.slot;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (bVar1) {
				return;
			}
			if (__this_00.grab != null) {
				bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00.grab);
				if (bVar1) {
					if (__this_00.grab == null) goto LAB_026fd1cc;
					Wardraft_Interaction_Grabbable.ForceRelease(__this_00.grab);
				}
				if (__this_00.grab != null) {
					Wardraft_Interaction_Grabbable.set_HoldStill(__this_00.grab,false);
					if (__this_00.grab != null) {
						Wardraft_Interaction_Grabbable.set_HoldStill(__this_00.grab,true);
						if (__this_00.grab != null) {
							x_00 = __this_00.grab.body;
							pUVar3 = UnityEngine_Component.get_transform(__this_00);
							if ((__this_00.dock != null) && (pUVar2 = __this_00.dock.slot, pUVar2 != null)) {
								UVar4 = UnityEngine_Transform.get_position(pUVar2);
								if ((__this_00.dock != null) && ((pUVar2 = __this_00.dock.slot, pUVar2 != 0x0 && (UVar5 = UnityEngine_Transform.get_rotation(pUVar2), pUVar3 != null)))) {
									UnityEngine_Transform.SetPositionAndRotation(pUVar3,UVar4,UVar5);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
									if (bVar1) {
										if (((__this_00.dock == null) || (pUVar3 = __this_00.dock.slot, pUVar3 == null)) || (UVar4 = UnityEngine_Transform.get_position(pUVar3), x_00 == null)) goto LAB_026fd1cc;
										UnityEngine_Rigidbody.set_position(x_00,UVar4);
										if ((__this_00.dock == null) || (pUVar3 = __this_00.dock.slot, pUVar3 == null)) goto LAB_026fd1cc;
										UVar5 = UnityEngine_Transform.get_rotation(pUVar3);
										UnityEngine_Rigidbody.set_rotation(x_00,UVar5);
									}
									__this_00._Docked_k__BackingField = true;
									if (__this_00.dock != null) {
										Wardraft_CargoPlane_TabletDock.SetDocked(__this_00.dock,true);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_026fd1cc:
		ThrowNullReferenceException();
	}

	internal void <JumpRoutine>b__5()
	{
		byte bVar1;
		bool bVar2;
		undefined8 *puVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_String_o *value;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		System_String_o *pSVar7;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar8;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
			method = extraout_x1_02;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		bVar1 = this.mode;
		value = Wardraft_CargoPlane_Destinations.MatchSession;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party.Transport != null) && (bVar2 = System_String.IsNullOrEmpty(value), !bVar2)) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = System_String.op_Equality(value,Wardraft_CargoPlane_Party. _RecordedMatch_k__BackingField);
			if (!bVar2) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar8 = Wardraft_CargoPlane_Party.Transport;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				lVar4 = *(long *)pWVar8;
				pSVar7 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
				uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
				if (uVar5 != 0) {
					piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar6 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
							puVar3 = (undefined8 *)(lVar4 + (long)(*piVar6 + 7) * 0x10 + 0x138);
							goto LAB_02cb62fc;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				puVar3 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_CargoPlane_IPartyTransport_TypeInfo,7);
		LAB_02cb62fc:
				(*(code *)*puVar3)(pWVar8,pSVar7,value,bVar1,puVar3[1]);
				return;
			}
		}
		return;
	}

	internal void <JumpRoutine>b__3()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Combat_ScreenFx_o *__this_00;
		UnityEngine_AudioClip_o *pUVar3;
		Wardraft_CargoPlane_CloudFall_o *__this_01;
		Wardraft_CargoPlane_CloudFall_o *extraout_x0;
		Wardraft_CargoPlane_CloudFall_o *extraout_x0_00;
		Wardraft_CargoPlane_CloudFall_o *extraout_x0_01;
		System_String_o *destinationLine;
		UnityEngine_AudioClip_o *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_05;
		Wardraft_CargoPlane_SkyDive_o *pWVar4;
		Wardraft_CargoPlane_CloudFall_o *__this_02;
		UnityEngine_AudioClip_o *pUVar5;
		float fVar6;
		float fVar7;
		float value;
		float value_00;

		if (this.__4__this == null) goto LAB_02cc43e8;
		this.__4__this.jumpVisible = false;
		iVar2 = this.dest;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
		}
		destinationLine = Wardraft_CargoPlane_PlaneFlow.LineFor(iVar2);
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo);
		}
		Wardraft_Loading_LoadingScreen.Begin(destinationLine);
		if (this.diving == false) {
		LAB_02cc43b8:
			__this_02 = this.cloud;
			if (__this_02 == null) {
		LAB_02cc43e8:
				ThrowNullReferenceException();
			}
			fVar7 = 0.3;
			value = 0.0;
			value_00 = 1.0;
			pUVar5 = 0x0;
		}
		else {
			pWVar4 = this.dive;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
			if (!bVar1) goto LAB_02cc43b8;
			pWVar4 = this.dive;
			if (pWVar4 == null) goto LAB_02cc43e8;
			__this_02 = this.cloud;
			pUVar5 = pWVar4.windLoop;
			fVar7 = Wardraft_CargoPlane_SkyDive.get_WindVolume(pWVar4);
			if (this.dive == null) goto LAB_02cc43e8;
			value = Wardraft_CargoPlane_SkyDive.get_WindTime(this.dive);
			if ((this.dive == null) || (value_00 = Wardraft_CargoPlane_SkyDive.get_WindPitch(this.dive), __this_02 == null)) goto LAB_02cc43e8;
		}
		pUVar3 = pUVar5;
		Wardraft_CargoPlane_CloudFall.Build(__this_02,pUVar3);
		__this_02.active = true;
		__this_02.releasing = false;
		fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
		__this_02.begunAt = fVar6;
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_ScreenFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 == null) goto LAB_02cabc64;
			Wardraft_Combat_ScreenFx.SetFadeInstant(__this_00,1.0);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar1) {
			if (__this_02.wind == null) goto LAB_02cabc64;
			pUVar3 = UnityEngine_AudioSource.get_clip(__this_02.wind);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,pUVar5);
			if (bVar1) {
				if (__this_02.wind == null) goto LAB_02cabc64;
				UnityEngine_AudioSource.set_clip(__this_02.wind,pUVar5);
			}
		}
		if (__this_02.wind != null) {
			pUVar5 = UnityEngine_AudioSource.get_clip(__this_02.wind);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
			__this_01 = (ulong)bVar1;
			method_00 = extraout_x1_00;
			if (!bVar1) goto LAB_02cabc30;
			if ((__this_02.wind != null) && (pUVar5 = UnityEngine_AudioSource.get_clip(__this_02.wind), pUVar5 != null)) {
				iVar2 = UnityEngine_AudioClip.get_loadState(pUVar5);
				if (iVar2 != 2) {
					if ((__this_02.wind == null) || (pUVar5 = UnityEngine_AudioSource.get_clip(__this_02.wind), pUVar5 == null)) goto LAB_02cabc64;
					UnityEngine_AudioClip.LoadAudioData(pUVar5);
				}
				if (__this_02.wind != null) {
					if (fVar7 < 0.0) {
						fVar7 = 0.0;
					}
					UnityEngine_AudioSource.set_volume(__this_02.wind,fVar7);
					if (__this_02.wind != null) {
						UnityEngine_AudioSource.set_pitch(__this_02.wind,value_00);
						if (__this_02.wind != null) {
							bVar1 = UnityEngine_AudioSource.get_isPlaying(__this_02.wind);
							__this_01 = (ulong)bVar1;
							method_00 = extraout_x1_01;
							if (!bVar1) {
								if (__this_02.wind == null) goto LAB_02cabc64;
								UnityEngine_AudioSource.Play(__this_02.wind);
								__this_01 = extraout_x0;
								method_00 = extraout_x1_02;
							}
							if (0.0 < value) {
								if ((__this_02.wind == null) || (pUVar5 = UnityEngine_AudioSource.get_clip(__this_02.wind), pUVar5 == null)) goto LAB_02cabc64;
								fVar7 = UnityEngine_AudioClip.get_length(pUVar5);
								__this_01 = extraout_x0_00;
								method_00 = extraout_x1_03;
								if (value < fVar7) {
									if (__this_02.wind == null) goto LAB_02cabc64;
									UnityEngine_AudioSource.set_time(__this_02.wind,value);
									__this_01 = extraout_x0_01;
									method_00 = extraout_x1_04;
								}
							}
		LAB_02cabc30:
							__this_02.target = 0.32;
							__this_02.rate = 0.35;
							Wardraft_CargoPlane_CloudFall.MaskCamera(__this_01,method_00);
							if (pcRam0000000005e1ad28 == (code *)0x0) {
								pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
							}
							(*pcRam0000000005e1ad28)(__this_02,1);
							return;
						}
					}
				}
			}
		}
		LAB_02cabc64:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<>c__DisplayClass58_1 // TypeDefIndex: 290
{
	// Fields
	public Func<Destination, Task<bool>> switcher; // 0x10
	public PlaneFlow.<>c__DisplayClass58_0 CS$<>8__locals1; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<>c__DisplayClass58_2 // TypeDefIndex: 291
{
	// Fields
	public Task<string> soloFind; // 0x10
	public PlaneFlow.<>c__DisplayClass58_1 CS$<>8__locals2; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <JumpRoutine>b__6()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Threading_Tasks_Task_string__o *pSVar4;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_PlaneFlow___c__DisplayClass58_0_o *pWVar5;
		System_Func_Destination__int__Task_string___o *pSVar6;
		System_Threading_Tasks_Task_string__o **ppSVar7;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		if (((this.CS___8__locals2 != null) && (pWVar5 = this.CS___8__locals2.CS___8__locals1, pWVar5 != null)) && (pSVar6 = Wardraft_CargoPlane_Destinations.MatchFinder, pSVar6 != null)) {
			pSVar4 =  (**(code **)(pSVar6 + 0x18)) (*(undefined8 *)(pSVar6 + 0x40),pWVar5.dest,1,*(undefined8 *)(pSVar6 + 0x28));
			ppSVar7 = &this.soloFind;
			*ppSVar7 = pSVar4;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppSVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppSVar7 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<>c__DisplayClass58_3 // TypeDefIndex: 292
{
	// Fields
	public Task<bool> task; // 0x10
	public PlaneFlow.<>c__DisplayClass58_1 CS$<>8__locals3; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <JumpRoutine>b__7()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Threading_Tasks_Task_bool__o *pSVar4;
		Wardraft_CargoPlane_PlaneFlow___c__DisplayClass58_1_o *pWVar5;
		System_Func_Destination__Task_bool___o *pSVar6;
		System_Threading_Tasks_Task_bool__o **ppSVar7;

		pWVar5 = this.CS___8__locals3;
		if (((pWVar5 != null) && (pWVar5.CS___8__locals1 != null)) && (pSVar6 = pWVar5.switcher, pSVar6 != null)) {
			pSVar4 =  (*(code *)pSVar6.invoke_impl) (pSVar6.method_code,pWVar5.CS___8__locals1.dest,pSVar6.method);
			ppSVar7 = &this.task;
			*ppSVar7 = pSVar4;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppSVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppSVar7 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<>c__DisplayClass64_0 // TypeDefIndex: 293
{
	// Fields
	public Destination dest; // 0x10
	public Func<Destination, Task<bool>> switcher; // 0x18
	public Task<bool> task; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <TravelRoutine>b__4()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Threading_Tasks_Task_bool__o *pSVar4;
		System_Func_Destination__Task_bool___o *pSVar5;
		System_Threading_Tasks_Task_bool__o **ppSVar6;

		pSVar5 = this.switcher;
		if (pSVar5 != null) {
			pSVar4 =  (*(code *)pSVar5.invoke_impl)(pSVar5.method_code,this.dest,pSVar5.method);
			ppSVar6 = &this.task;
			*ppSVar6 = pSVar4;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppSVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppSVar6 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<>c__DisplayClass85_0 // TypeDefIndex: 294
{
	// Fields
	public Player loco; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Update>b__0()
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Object_o *x;
		Wardraft_Player_LocomotionTeleport_StaticFields *pWVar4;
		GorillaLocomotion_Player_o **ppGVar5;
		System_Collections_Generic_List_Vector3__o *__this_00;
		Wardraft_Combat_SpawnPoint_o *x_00;
		UnityEngine_Transform_o *pUVar6;
		MethodInfo *extraout_x1;
		undefined8 uVar7;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		UnityEngine_Vector3_StaticFields *pUVar8;
		GorillaLocomotion_Player_o *pGVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o headPosition;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo,method);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,Method_System_Collections_Generic_List<Vector3>__ctor__);
		if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x_00 = Wardraft_Combat_SpawnPoint.PickFarthest(__this_00);
		pGVar9 = this.loco;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pGVar9,null);
		if (bVar3) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar3) {
				if (x_00 == null) {
		LAB_02cc479c:
					ThrowNullReferenceException();
				}
				pGVar9 = this.loco;
				pUVar6 = UnityEngine_Component.get_transform(x_00);
				if (pUVar6 == null) goto LAB_02cc479c;
				UVar15 = UnityEngine_Transform.get_position(pUVar6);
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar12 = (pUVar8.upVector).x;
				fVar13 = (pUVar8.upVector).y;
				fVar14 = (pUVar8.upVector).z;
				pUVar6 = UnityEngine_Component.get_transform(x_00);
				if (pUVar6 == null) goto LAB_02cc479c;
				uVar10 = 0;
				uVar11 = 0;
				UVar16 = UnityEngine_Transform.get_eulerAngles(pUVar6);
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UVar16.x,CONCAT44(uVar10,UVar16.y),CONCAT44(uVar11,UVar16.z));
				}
				headPosition.y = UVar15.y + fVar13 * 1.5;
				headPosition.x = UVar15.x + fVar12 * 1.5;
				headPosition.z = UVar15.z + fVar14 * 1.5;
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar9,headPosition,UVar16.y);
			}
		}
		pGVar9 = this.loco;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pGVar9,null);
		if (!bVar3) {
			return;
		}
		pGVar9 = this.loco;
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pGVar9,null);
		if (bVar3) {
			return;
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Loading_PlayerReady.get_Frozen();
		if (bVar3) {
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Player_LocomotionTeleport_TypeInfo.static_fields;
			ppGVar5 = &pWVar4.deferredPlayer;
			*ppGVar5 = pGVar9;
			pWVar4._FreezeChanges_k__BackingField = iVar1 + 1;
			func_0x026009b8(ppGVar5,pGVar9);
			Wardraft_Player_LocomotionTeleport.deferredUnfreeze = true;
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Loading_PlayerReady.DeferredUnfreezes = Wardraft_Loading_PlayerReady.DeferredUnfreezes + 1;
			bVar3 = UnityEngine_Behaviour.get_enabled(pGVar9);
			if (!bVar3) {
				return;
			}
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = true;
		}
		else {
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pGVar9,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_LocomotionTeleport._FreezeChanges_k__BackingField;
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_LocomotionTeleport._FreezeChanges_k__BackingField = iVar1 + 1;
		if (pGVar9 == null) {
		LAB_02b9f8d8:
			ThrowNullReferenceException();
		}
		x =  UnityEngine_Component.GetComponent<object>(pGVar9, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if (bVar2) {
				if (x == null) goto LAB_02b9f8d8;
				bVar3 = UnityEngine_Rigidbody.get_isKinematic(x);
				if (!bVar3) {
					UnityEngine_Rigidbody.set_velocity(x, UnityEngine_Vector3.zeroVector);
					UnityEngine_Rigidbody.set_angularVelocity(x, UnityEngine_Vector3.zeroVector);
				}
				UnityEngine_Rigidbody.set_isKinematic(x,true);
			}
			uVar7 = 0;
		}
		else {
			method_00 = extraout_x1;
			if (bVar2) {
				if (x == null) goto LAB_02b9f8d8;
				UnityEngine_Rigidbody.set_isKinematic(x,false);
				UnityEngine_Rigidbody.set_velocity(x, UnityEngine_Vector3.zeroVector);
				UnityEngine_Rigidbody.set_angularVelocity(x, UnityEngine_Vector3.zeroVector);
				method_00 = extraout_x1_00;
			}
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			Wardraft_Player_LocomotionTeleport.ResetState(pGVar9,method_00);
			uVar7 = 1;
		}
		if (pcRam0000000005e1ad28 == (code *)0x0) {
			pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
		}
		(*pcRam0000000005e1ad28)(pGVar9,uVar7);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<HomeWhenFree>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 295
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PlaneFlow <>4__this; // 0x20
	private float <until>5__2; // 0x28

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
		bool bVar1;
		int iVar2;
		Wardraft_CargoPlane_PlaneFlow_o *pWVar3;
		float fVar4;

		pWVar3 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar4 + 30.0;
		}
		if (pWVar3 != null) {
			if ((pWVar3.travelling != false) && (fVar4 = UnityEngine_Time.get_realtimeSinceStartup(), fVar4 < this._until_5__2)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar2 == 3) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.PartyCode);
				if (bVar1) {
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PlaneFlow.Travel(0);
				}
			}
			return false;
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_PlaneFlow_<HomeWhenFree>d__37_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<JumpRoutine>d__58 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 296
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Vector3 velocity; // 0x20
	public PartyMode mode; // 0x2C
	public PlaneFlow <>4__this; // 0x30
	private PlaneFlow.<>c__DisplayClass58_2 <>8__1; // 0x38
	private PlaneFlow.<>c__DisplayClass58_1 <>8__2; // 0x40
	private PlaneFlow.<>c__DisplayClass58_3 <>8__3; // 0x48
	private PlaneFlow.<>c__DisplayClass58_0 <>8__4; // 0x50
	private float <jumpedAt>5__2; // 0x58
	private float <du>5__3; // 0x5C
	private float <fu>5__4; // 0x60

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
		bool bVar1;
		Wardraft_CargoPlane_CloudFall_o *pWVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar3;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;
		Wardraft_CargoPlane_SkyDive_o *__this_01;
		float fVar4;

		if ((4 < this.__1__state - 1U) && (this.__1__state != -3)) {
			return;
		}
		__this_00 = this.__4__this;
		this.__1__state = -1;
		if (__this_00 != null) {
			__this_00.travelling = false;
			__this_00.jumping = false;
			__this_00.jumpVisible = false;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			}
			Wardraft_CargoPlane_Destinations.ClearPubTarget();
			bVar1 = System_Delegate.op_Equality( Wardraft_Maps_MapBoundsGuard.ModeSuppressed, __this_00.boundsHook);
			if (bVar1) {
				Wardraft_Maps_MapBoundsGuard.ModeSuppressed = 0x0;
				func_0x026009b8(Wardraft_Maps_MapBoundsGuard_TypeInfo.static_fields,0);
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (!bVar1) {
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = false;
				return;
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar1) {
				if (__this_01 == null) goto LAB_02cc6d6c;
				if (__this_01._Active_k__BackingField != false) {
					Wardraft_CargoPlane_SkyDive.Abort(__this_01);
				}
			}
			Wardraft_CargoPlane_PlaneFlow.BeginWait(__this_00);
			if ((this.__8__4 != null) && (pWVar2 = this.__8__4.cloud, pWVar2 != null)) {
				if (pWVar2.active == false) {
					return;
				}
				pWVar2.releasing = true;
				pWVar2.target = 0.0;
				x = pWVar2.wind;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					fVar4 = UnityEngine_AudioSource.get_volume(pWVar2.wind);
				}
				else {
					fVar4 = 0.3;
				}
				if (fVar4 <= 0.05) {
					fVar4 = 0.05;
				}
				pWVar2.rate = fVar4 / 0.2;
				if (pWVar2.masked != false) {
					pWVar2.masked = false;
					pUVar3 = pWVar2.cam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
					if (!bVar1) {
						if (pWVar2.cam != null) {
							UnityEngine_Camera.set_cullingMask(pWVar2.cam,pWVar2.savedMask);
							if (pWVar2.cam != null) {
								UnityEngine_Camera.set_clearFlags(pWVar2.cam,pWVar2.savedClear);
								pUVar3 = pWVar2.cam;
								if (pUVar3 != null) {
									if (pcRam0000000005e19cd8 == (code *)0x0) {
										pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
									}
									(*pcRam0000000005e19cd8)(pUVar3,&stack0xffffffffffffffd0);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		LAB_02cc6d6c:
		ThrowNullReferenceException();
	}

	private bool MoveNext()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		byte bVar5;
		int iVar6;
		Wardraft_CargoPlane_CloudFall_o *pWVar7;
		System_Func_bool__o **ppSVar8;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		Wardraft_CargoPlane_PlaneFlow___c__DisplayClass58_3_o *pWVar9;
		System_Threading_Tasks_Task_bool__o **ppSVar10;
		System_Action_o *pSVar11;
		System_Collections_IEnumerator_o *pSVar12;
		System_Action_o **ppSVar13;
		System_Threading_Tasks_Task_bool__o *pSVar14;
		Il2CppObject *pIVar15;
		Il2CppObject *arg2;
		System_String_o *pSVar16;
		System_Threading_Tasks_Task_string__o *pSVar17;
		System_String_o **ppSVar18;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar19;
		System_String_array *values;
		System_Threading_Tasks_Task_string__o **ppSVar20;
		System_Object_array *args;
		Wardraft_Combat_ScreenFx_o *pWVar21;
		undefined8 uVar22;
		undefined8 extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_CargoPlane_PlaneFlow___c__DisplayClass58_2_o *pWVar23;
		Wardraft_CargoPlane_PlaneFlow___c__DisplayClass58_0_o *pWVar24;
		System_Collections_Generic_List_PartyMember__o *pSVar25;
		Wardraft_CargoPlane_Destinations_c *pWVar26;
		long lVar27;
		Wardraft_CargoPlane_PlaneFlow_o *pWVar28;
		Wardraft_CargoPlane_TabletDevice_o **ppWVar29;
		Wardraft_CargoPlane_TabletDevice_o *x;
		Wardraft_CargoPlane_PlaneFlow___c__DisplayClass58_1_o *pWVar30;
		System_Func_Destination__Task_bool___o **ppSVar31;
		System_String_o *pSVar32;
		Wardraft_CargoPlane_SkyDive_o *pWVar33;
		int iVar34;
		Wardraft_CargoPlane_CloudFall_o **ppWVar35;
		Wardraft_CargoPlane_SkyDive_o **ppWVar36;
		System_Func_bool__o *__this_00;
		Wardraft_CargoPlane_PlaneParty_o *__this_01;
		Wardraft_CargoPlane_PlaneFlow___c_o *pWVar37;
		float fVar38;
		undefined1 auVar39 [16];
		int iStack_94;
		undefined8 uStack_90;
		float fStack_88;
		undefined8 uStack_80;
		Wardraft_CargoPlane_PlaneFlow__JumpRoutine_d__58_o **ppWStack_78;
		Wardraft_CargoPlane_PartyMember_o *pWStack_70;
		System_String_o *pSStack_68;
		Wardraft_CargoPlane_PlaneFlow__JumpRoutine_d__58_o *pWStack_58;

		auVar39._8_8_ = method;
		auVar39._0_8_ = this;
		pWStack_58 = this;
		uVar22 = auVar39._8_8_;
		ppWStack_78 = &pWStack_58;
		pWStack_70 = 0x0;
		pSStack_68 = 0x0;
		uStack_80 = 0;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar28 = this.__4__this;
			pWVar24 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass58_0_TypeInfo);
			System_Object.ctor(pWVar24);
			pWStack_58.__8__4 = pWVar24;
			func_0x026009b8(&pWStack_58.__8__4,pWVar24);
			pWVar24 = pWStack_58.__8__4;
			fStack_88 = (pWStack_58.velocity).z;
			uStack_90._0_4_ = (pWStack_58.velocity).x;
			uStack_90._4_4_ = (pWStack_58.velocity).y;
			(pWVar24.velocity).z = fStack_88;
			(pWVar24.velocity).x = (float)(undefined4)uStack_90;
			(pWVar24.velocity).y = (float)uStack_90._4_4_;
			pWVar24 = pWStack_58.__8__4;
			pWVar24.mode = pWStack_58.mode;
			pWVar24.__4__this = pWStack_58.__4__this;
			func_0x026009b8();
			pWVar28.jumping = true;
			pWVar28.travelling = true;
			pWVar28.jumpVisible = true;
			pWVar24 = pWStack_58.__8__4;
			bVar5 = pWVar24.mode;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_CargoPlane_Destinations.MatchOf(bVar5);
			pWVar24.dest = iVar6;
			iStack_94 = pWStack_58.__8__4.dest;
			pIVar15 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_94);
			pSVar16 = System_String.Format("[Plane] JUMP -> {0}",pIVar15);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar16);
			pWVar24 = pWStack_58.__8__4;
			pWVar7 = Wardraft_CargoPlane_CloudFall.Ensure();
			ppWVar35 = &pWVar24.cloud;
			*ppWVar35 = pWVar7;
			func_0x026009b8(ppWVar35);
			pWVar24 = pWStack_58.__8__4;
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar36 = &pWVar24.dive;
			*ppWVar36 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
			func_0x026009b8(ppWVar36);
			pWVar24 = pWStack_58.__8__4;
			pWVar24.diving = false;
			pSVar11 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar11,pWVar24, (longlong) Method_Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass58_0_<JumpRoutine>b__0__);
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneFlow.Step("skydive",pSVar11);
			if (pWStack_58.__8__4.diving == false) {
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar21 = Wardraft_Combat_ScreenFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar21,null);
				if (bVar3) {
					Wardraft_Combat_ScreenFx.FadeTo(pWVar21,1.0,0.6);
				}
			}
			fVar38 = UnityEngine_Time.get_realtimeSinceStartup();
			pWStack_58._jumpedAt_5__2 = fVar38;
			if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo);
			}
			__this_00 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__58_1;
			if (__this_00 == null) {
				if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo);
				}
				pWVar37 = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
				__this_00 = func_0x02600c80(System_Func<bool>_TypeInfo);
				System_Func<bool>.ctor(__this_00,pWVar37, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<JumpRoutine>b__58_1__, 0x0);
				ppSVar8 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__58_1;
				*ppSVar8 = __this_00;
				func_0x026009b8(ppSVar8,__this_00);
			}
			ppSVar8 = &pWVar28.boundsHook;
			*ppSVar8 = __this_00;
			func_0x026009b8(ppSVar8,__this_00);
			Wardraft_Maps_MapBoundsGuard.ModeSuppressed = *ppSVar8;
			func_0x026009b8(Wardraft_Maps_MapBoundsGuard_TypeInfo.static_fields);
			pWVar24 = pWStack_58.__8__4;
			if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar29 = &pWVar24.tab;
			*ppWVar29 = Wardraft_CargoPlane_TabletDevice._Local_k__BackingField;
			func_0x026009b8(ppWVar29);
			x = pWStack_58.__8__4.tab;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				pWVar24 = pWStack_58.__8__4;
				pSVar11 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar11,pWVar24, (longlong) Method_Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass58_0_<JumpRoutine>b__2__);
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneFlow.Step("tablet to the dock",pSVar11);
			}
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			iVar6 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar6 == 3) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.JoinCode);
				if (!bVar3) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Destinations.PartyCode = Wardraft_CargoPlane_Destinations.JoinCode;
					func_0x026009b8();
				}
			}
			method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar3 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
			if (bVar3) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_CargoPlane_Party.get_Synced();
			}
			else {
				bVar3 = false;
			}
			bVar2 = bVar3 != false;
			if ((iVar6 != 3) || (bVar2)) goto code_r0x02cc5a6c;
			bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online();
			if (bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (!bVar2) goto code_r0x02cc5a68;
				if (__this_01.Members._size < 2) {
					pSVar16 = Wardraft_CargoPlane_PlaneParty.get_MatchSession(__this_01,method_01);
					bVar2 = System_String.IsNullOrEmpty(pSVar16);
					if (bVar2) goto code_r0x02cc5a68;
					bVar5 = Wardraft_CargoPlane_PlaneParty.get_MatchMode(__this_01,method_03);
					bVar2 = pWStack_58.__8__4.mode == bVar5;
				}
				else {
					bVar2 = true;
				}
			}
			else {
		code_r0x02cc5a68:
				bVar2 = false;
			}
		code_r0x02cc5a6c:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar4) {
				pSVar11 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar11,__this_01, (longlong)Method_Wardraft_CargoPlane_PlaneParty_ReportJump__);
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneFlow.Step("report jump",pSVar11);
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar18 = &Wardraft_CargoPlane_Destinations.MatchSession;
			*ppSVar18 = 0x0;
			func_0x026009b8(ppSVar18,0);
			pWVar26 = Wardraft_CargoPlane_Destinations_TypeInfo;
			Wardraft_CargoPlane_Destinations.MatchPrivate = iVar6 == 3;
			if (bVar3 == false) {
				if (bVar2) {
					iVar34 = __this_01.Members._size;
				}
				else {
					iVar34 = 1;
				}
			}
			else {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar25 = Wardraft_CargoPlane_Party.Members;
				iVar34 = pSVar25._size;
				pWVar26 = Wardraft_CargoPlane_Destinations_TypeInfo;
				if (iVar34 < 2) {
					iVar34 = 1;
				}
			}
			if ((pWVar26._2).cctor_finished == 0) {
				func_0x02600b6c(pWVar26);
				pWVar26 = Wardraft_CargoPlane_Destinations_TypeInfo;
			}
			pWVar26.static_fields.MatchPartySize = iVar34;
			pWStack_58.__1__state = -3;
			pWVar30 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass58_1_TypeInfo);
			System_Object.ctor(pWVar30);
			pWStack_58.__8__2 = pWVar30;
			func_0x026009b8(&pWStack_58.__8__2,pWVar30);
			pWStack_58.__8__2.CS___8__locals1 = pWStack_58.__8__4;
			func_0x026009b8();
			uVar1 = (Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished;
			if (iVar6 == 3) {
				if (uVar1 == 0) {
					func_0x02600b6c();
				}
				bVar2 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.PartyCode);
				uVar1 = (Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished;
				if (bVar2) {
					if (uVar1 == 0) {
						func_0x02600b6c();
					}
					lVar27 = 0x80;
				}
				else {
					if (uVar1 == 0) {
						func_0x02600b6c();
					}
					lVar27 = 0x18;
				}
				pWVar24 = pWStack_58.__8__2.CS___8__locals1;
				iVar6 = pWVar24.dest;
				pSVar16 = *(System_String_o **) (&(Wardraft_CargoPlane_Destinations.current).hasValue + lVar27);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar32 = Wardraft_CargoPlane_Destinations.CodeMatchName(pSVar16,iVar6);
				Wardraft_CargoPlane_Destinations.MatchSession = pSVar32;
				func_0x026009b8();
				if (bVar3 == false) {
					bVar2 = true;
				}
				else {
					pWVar24 = pWStack_58.__8__2.CS___8__locals1;
					bVar5 = pWVar24.mode;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_CargoPlane_Party.JoinableMatch(bVar5,&pSStack_68,&pWStack_70);
					pWVar24 = pWStack_58.__8__2.CS___8__locals1;
					pSVar11 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(pSVar11,pWVar24, (longlong) Method_Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass58_0_<JumpRoutine>b__5__);
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PlaneFlow.Step("note match",pSVar11);
					bVar2 = !bVar2;
				}
				args = func_0x02600adc(object___TypeInfo,6);
				args[0] = pSVar16;
				func_0x026009b8(args.m_Items,pSVar16);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar16 = Wardraft_CargoPlane_Destinations.MatchSession;
				args[1] = pSVar16;
				func_0x026009b8(args.m_Items + 1,pSVar16);
				pWVar24 = pWStack_58.__8__2.CS___8__locals1;
				uStack_90 = CONCAT71(uStack_90._1_7_,pWVar24.mode);
				pIVar15 = func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,&uStack_90);
				args[2] = pIVar15;
				func_0x026009b8(args.m_Items + 2,pIVar15);
				pSVar16 = "[Plane] Code '{0}' match: '{1}' ({2}, {3}, {4} in the party, channel {5}).";
				ppSVar18 = &"nobody in it yet";
				if (!bVar2) {
					ppSVar18 = &"running: joining it";
				}
				pSVar32 = *ppSVar18;
				args[3] = pSVar32;
				func_0x026009b8(args.m_Items + 3,pSVar32);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uStack_90 = CONCAT44(uStack_90._4_4_, Wardraft_CargoPlane_Destinations.MatchPartySize);
				pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_90);
				args[4] = pIVar15;
				func_0x026009b8(args.m_Items + 4,pIVar15);
				ppSVar18 = &"NOT synced";
				if (bVar3 != false) {
					ppSVar18 = &"synced";
				}
				pSVar32 = *ppSVar18;
				args[5] = pSVar32;
				func_0x026009b8(args.m_Items + 5,pSVar32);
				pSVar16 = System_String.Format(pSVar16,args);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar16);
			}
			else {
				if (uVar1 == 0) {
					func_0x02600b6c();
				}
				bVar3 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.PubTarget);
				if (!bVar3) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
					}
					pWVar24 = pWStack_58.__8__2.CS___8__locals1;
					pWVar19 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					if (pWVar19.PubTargetMode == pWVar24.mode) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
							pWVar19 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
						}
						pWVar19.MatchSession = pWVar19.PubTarget;
						func_0x026009b8();
						values = func_0x02600adc(string___TypeInfo,5);
						values[0] = "[Plane] Jump into the chosen pub '";
						func_0x026009b8();
						values[1] = Wardraft_CargoPlane_Destinations.PubTarget;
						func_0x026009b8();
						values[2] = "' (code ";
						func_0x026009b8();
						values[3] = Wardraft_CargoPlane_Destinations.PubTargetCode;
						func_0x026009b8();
						values[4] = ").";
						func_0x026009b8();
						pSVar16 = System_String.Concat(values);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.Log(pSVar16);
						break;
					}
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
				}
				if ((Wardraft_CargoPlane_Destinations.MatchFinder != null) && (bVar3 = Wardraft_CargoPlane_PlaneEvents.get_Online(), bVar3)) {
					pWVar23 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass58_2_TypeInfo);
					System_Object.ctor(pWVar23);
					pWStack_58.__8__1 = pWVar23;
					func_0x026009b8(&pWStack_58.__8__1,pWVar23);
					pWStack_58.__8__1.CS___8__locals2 = pWStack_58.__8__2;
					func_0x026009b8();
					ppSVar20 = &pWStack_58.__8__1.soloFind;
					*ppSVar20 = 0x0;
					func_0x026009b8(ppSVar20,0);
					pWVar23 = pWStack_58.__8__1;
					pSVar11 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(pSVar11,pWVar23, (longlong) Method_Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass58_2_<JumpRoutine>b__6__);
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PlaneFlow.Step("find match (freefall)",pSVar11);
					pWVar23 = pWStack_58.__8__1;
					pWVar24 = pWVar23.CS___8__locals2.CS___8__locals1;
					fVar38 = 1.2;
					if (pWVar24.diving != false) {
						fVar38 = 16.0;
					}
					pWStack_58._fu_5__4 = pWStack_58._jumpedAt_5__2 + fVar38;
					goto code_r0x02cc553c;
				}
			}
			break;
		case 1:
			pWVar23 = this.__8__1;
			this.__1__state = -3;
			if (pWVar23 == null) {
				ThrowNullReferenceException(auVar39._0_8_,uVar22);
			}
		code_r0x02cc553c:
			if (((pWVar23.soloFind != null) && (bVar3 = System_Threading_Tasks_Task.get_IsCompleted(pWVar23.soloFind), !bVar3)) && (fVar38 = UnityEngine_Time.get_realtimeSinceStartup(), fVar38 < pWStack_58._fu_5__4)) {
				pWVar30 = pWStack_58.__8__1.CS___8__locals2;
				pWVar24 = pWVar30.CS___8__locals1;
				if (pWVar24.diving == false) {
					if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar21 = Wardraft_Combat_ScreenFx.Get();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar21,null);
					if (!bVar3) {
						if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar21 = Wardraft_Combat_ScreenFx.Get();
						if (pWVar21.fade < 0.999) goto code_r0x02cc5878;
					}
				}
				else {
					pWVar33 = pWVar24.dive;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar33,null);
					if (!bVar3) {
						pWVar30 = pWStack_58.__8__1.CS___8__locals2;
						pWVar24 = pWVar30.CS___8__locals1;
						pWVar33 = pWVar24.dive;
						if (pWVar33._BlackReached_k__BackingField == false) {
		code_r0x02cc5878:
							pWStack_58.__2__current = 0x0;
							func_0x026009b8(&pWStack_58.__2__current,0);
							pWStack_58.__1__state = 1;
							return true;
						}
					}
				}
			}
			pSVar17 = pWStack_58.__8__1.soloFind;
			if ((pSVar17 != null) && (bVar3 = System_Threading_Tasks_Task.get_IsCompleted(pSVar17), bVar3)) {
				pSVar17 = pWStack_58.__8__1.soloFind;
				bVar3 = System_Threading_Tasks_Task.get_IsFaulted(pSVar17);
				if (!bVar3) {
					pSVar17 = pWStack_58.__8__1.soloFind;
					pSVar16 =  System_Threading_Tasks_Task<object>.get_Result(pSVar17,  Method_System_Threading_Tasks_Task<string>_get_Result__);
					bVar3 = System_String.IsNullOrEmpty(pSVar16);
					if (!bVar3) {
						pSVar17 = pWStack_58.__8__1.soloFind;
						pSVar16 =  System_Threading_Tasks_Task<object>.get_Result(pSVar17,  Method_System_Threading_Tasks_Task<string>_get_Result__);
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppSVar18 = &Wardraft_CargoPlane_Destinations.MatchSession;
						*ppSVar18 = pSVar16;
						func_0x026009b8(ppSVar18,pSVar16);
					}
				}
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.MatchSession);
			pSVar16 = "[Plane] Solo matchmaking during the fall: {0} after {1:F1} s.";
			pSVar32 = "none open / not done (the switch decides)";
			if (!bVar3) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar32 = System_String.Concat("'", Wardraft_CargoPlane_Destinations.MatchSession, "'");
			}
			fVar38 = UnityEngine_Time.get_realtimeSinceStartup();
			uStack_90 = CONCAT44(uStack_90._4_4_,fVar38 - pWStack_58._jumpedAt_5__2);
			pIVar15 = func_0x02600b74(float_TypeInfo,&uStack_90);
			pSVar16 = System_String.Format(pSVar16,pSVar32,pIVar15);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar16);
			pWStack_58.__8__1 = 0x0;
			func_0x026009b8(&pWStack_58.__8__1,0);
			break;
		case 2:
			this.__1__state = -3;
			goto code_r0x02cc625c;
		case 3:
			this.__1__state = -3;
			pSVar11 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar11,0x0, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_StripLocal__);
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneFlow.Step("strip",pSVar11);
			if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar16 = "freeze";
			pSVar11 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__58_4;
			if (pSVar11 == null) {
				if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar37 = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
				pSVar11 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar11,pWVar37, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<JumpRoutine>b__58_4__);
				ppSVar13 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__58_4;
				*ppSVar13 = pSVar11;
				func_0x026009b8(ppSVar13,pSVar11);
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneFlow.Step(pSVar16,pSVar11);
			pWStack_58.__2__current = 0x0;
			func_0x026009b8(&pWStack_58.__2__current,0);
			iVar6 = 4;
			goto code_r0x02cc6408;
		case 4:
			this.__1__state = -3;
			pWVar30 = this.__8__2;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar22 = extraout_x1;
			}
			if (pWVar30 == null) {
				ThrowNullReferenceException(Wardraft_CargoPlane_Destinations_TypeInfo,uVar22);
			}
			ppSVar31 = &pWVar30.switcher;
			*ppSVar31 = Wardraft_CargoPlane_Destinations.Switcher;
			func_0x026009b8(ppSVar31);
			pWVar30 = pWStack_58.__8__2;
			if (pWVar30.switcher != null) {
				pWVar9 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass58_3_TypeInfo);
				System_Object.ctor(pWVar9);
				pWStack_58.__8__3 = pWVar9;
				func_0x026009b8(&pWStack_58.__8__3,pWVar9);
				pWStack_58.__8__3.CS___8__locals3 = pWStack_58.__8__2;
				func_0x026009b8();
				ppSVar10 = &pWStack_58.__8__3.task;
				*ppSVar10 = 0x0;
				func_0x026009b8(ppSVar10,0);
				pWVar9 = pWStack_58.__8__3;
				pSVar11 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar11,pWVar9, (longlong) Method_Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass58_3_<JumpRoutine>b__7__);
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneFlow.Step("switch",pSVar11);
				pWVar9 = pWStack_58.__8__3;
				pWVar24 = pWVar9.CS___8__locals3.CS___8__locals1;
				pSVar14 = pWVar9.task;
				uStack_90 = CONCAT44(uStack_90._4_4_,pWVar24.dest);
				pIVar15 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&uStack_90);
				pSVar16 = System_String.Format("Jump to {0}",pIVar15);
				pSVar12 = Wardraft_CargoPlane_PlaneFlow.WaitForSwitch(pSVar14,pSVar16,null);
				pWStack_58.__2__current = pSVar12;
				func_0x026009b8();
				iVar6 = 5;
				goto code_r0x02cc6408;
			}
			iVar6 = pWVar30.CS___8__locals1.dest;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.set_Current(iVar6);
			bVar3 = true;
			goto code_r0x02cc56d8;
		case 5:
			this.__1__state = -3;
			if (this.__8__3 == null) {
				ThrowNullReferenceException(auVar39._0_8_,uVar22);
			}
			pSVar14 = this.__8__3.task;
			if ((pSVar14 == null) || (bVar3 = System_Threading_Tasks_Task.get_IsCompleted(pSVar14), !bVar3)) {
		code_r0x02cc562c:
				bVar3 = false;
			}
			else {
				pSVar14 = pWStack_58.__8__3.task;
				bVar3 = System_Threading_Tasks_Task.get_IsFaulted(pSVar14);
				if (bVar3) goto code_r0x02cc562c;
				pSVar14 = pWStack_58.__8__3.task;
				bVar3 = System_Threading_Tasks_Task<bool>.get_Result(pSVar14, Method_System_Threading_Tasks_Task<bool>_get_Result__);
			}
			pWStack_58.__8__3 = 0x0;
			func_0x026009b8(&pWStack_58.__8__3,0);
		code_r0x02cc56d8:
			pWVar24 = pWStack_58.__8__2.CS___8__locals1;
			uStack_90 = CONCAT44(uStack_90._4_4_,pWVar24.dest);
			pIVar15 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&uStack_90);
			pSVar16 = "[Plane] Jump to {0}: {1} (now {2}).";
			ppSVar18 = &"in the match, falling until placed";
			if (bVar3 == false) {
				ppSVar18 = &"FAILED (back to the plane)";
			}
			pSVar32 = *ppSVar18;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_CargoPlane_Destinations.get_Current();
			uStack_90 = CONCAT44(uStack_90._4_4_,iVar6);
			arg2 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&uStack_90);
			pSVar16 = System_String.Format(pSVar16,pIVar15,pSVar32,arg2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar16);
			pWStack_58.__8__2 = 0x0;
			func_0x026009b8(&pWStack_58.__8__2,0);
			Wardraft_CargoPlane_PlaneFlow_<JumpRoutine>d__58.<>m__Finally1(pWStack_58,method_02);
		LAB_02cc57c0:
			return false;
		default:
			goto LAB_02cc57c0;
		}
		pWVar24 = pWStack_58.__8__2.CS___8__locals1;
		fVar38 = 1.2;
		if (pWVar24.diving != false) {
			fVar38 = 16.0;
		}
		pWStack_58._du_5__3 = pWStack_58._jumpedAt_5__2 + fVar38;
		code_r0x02cc625c:
		fVar38 = UnityEngine_Time.get_realtimeSinceStartup();
		if (fVar38 < pWStack_58._du_5__3) {
			pWVar24 = pWStack_58.__8__2.CS___8__locals1;
			if (pWVar24.diving == false) {
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar21 = Wardraft_Combat_ScreenFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar21,null);
				if (!bVar3) {
					if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar21 = Wardraft_Combat_ScreenFx.Get();
					if (pWVar21.fade < 0.999) goto code_r0x02cc6368;
				}
			}
			else {
				pWVar33 = pWVar24.dive;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar33,null);
				if (!bVar3) {
					pWVar24 = pWStack_58.__8__2.CS___8__locals1;
					pWVar33 = pWVar24.dive;
					if (pWVar33._BlackReached_k__BackingField == false) {
		code_r0x02cc6368:
						pWStack_58.__2__current = 0x0;
						func_0x026009b8(&pWStack_58.__2__current,0);
						iVar6 = 2;
						goto code_r0x02cc6408;
					}
				}
			}
		}
		pWVar24 = pWStack_58.__8__2.CS___8__locals1;
		pSVar11 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar11,pWVar24, (longlong) Method_Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass58_0_<JumpRoutine>b__3__);
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlow.Step("hold the black",pSVar11);
		pWStack_58.__2__current = 0x0;
		func_0x026009b8(&pWStack_58.__2__current,0);
		iVar6 = 3;
		code_r0x02cc6408:
		pWStack_58.__1__state = iVar6;
		return true;
	}

	private void <>m__Finally1()
	{
		bool bVar1;
		Wardraft_CargoPlane_CloudFall_o *pWVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar3;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;
		Wardraft_CargoPlane_SkyDive_o *__this_01;
		float fVar4;

		__this_00 = this.__4__this;
		this.__1__state = -1;
		if (__this_00 != null) {
			__this_00.travelling = false;
			__this_00.jumping = false;
			__this_00.jumpVisible = false;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			}
			Wardraft_CargoPlane_Destinations.ClearPubTarget();
			bVar1 = System_Delegate.op_Equality( Wardraft_Maps_MapBoundsGuard.ModeSuppressed, __this_00.boundsHook);
			if (bVar1) {
				Wardraft_Maps_MapBoundsGuard.ModeSuppressed = 0x0;
				func_0x026009b8(Wardraft_Maps_MapBoundsGuard_TypeInfo.static_fields,0);
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (!bVar1) {
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = false;
				return;
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar1) {
				if (__this_01 == null) goto LAB_02cc6d6c;
				if (__this_01._Active_k__BackingField != false) {
					Wardraft_CargoPlane_SkyDive.Abort(__this_01);
				}
			}
			Wardraft_CargoPlane_PlaneFlow.BeginWait(__this_00);
			if ((this.__8__4 != null) && (pWVar2 = this.__8__4.cloud, pWVar2 != null)) {
				if (pWVar2.active == false) {
					return;
				}
				pWVar2.releasing = true;
				pWVar2.target = 0.0;
				x = pWVar2.wind;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					fVar4 = UnityEngine_AudioSource.get_volume(pWVar2.wind);
				}
				else {
					fVar4 = 0.3;
				}
				if (fVar4 <= 0.05) {
					fVar4 = 0.05;
				}
				pWVar2.rate = fVar4 / 0.2;
				if (pWVar2.masked != false) {
					pWVar2.masked = false;
					pUVar3 = pWVar2.cam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
					if (!bVar1) {
						if (pWVar2.cam != null) {
							UnityEngine_Camera.set_cullingMask(pWVar2.cam,pWVar2.savedMask);
							if (pWVar2.cam != null) {
								UnityEngine_Camera.set_clearFlags(pWVar2.cam,pWVar2.savedClear);
								pUVar3 = pWVar2.cam;
								if (pUVar3 != null) {
									if (pcRam0000000005e19cd8 == (code *)0x0) {
										pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
									}
									(*pcRam0000000005e19cd8)(pUVar3,&stack0xffffffffffffffd0);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		LAB_02cc6d6c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_PlaneFlow_<JumpRoutine>d__58_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<QuietOnlineTry>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 297
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PlaneFlow <>4__this; // 0x20
	public Destination target; // 0x28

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
		MethodInfo *extraout_x1;

		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		Wardraft_CargoPlane_Destinations.QuietSwitch = false;
		return;
	}

	private bool MoveNext()
	{
		System_Collections_IEnumerator_o *pSVar1;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;

		if (this.__1__state == 1) {
			this.__1__state = -3;
			Wardraft_CargoPlane_PlaneFlow_<QuietOnlineTry>d__84.<>m__Finally1(this,method);
		}
		else if (this.__1__state == 0) {
			this.__1__state = -1;
			__this_00 = this.__4__this;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.QuietSwitch = true;
			this.__1__state = -3;
			if (__this_00 != null) {
				pSVar1 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(__this_00,this.target,false);
				this.__2__current = pSVar1;
				func_0x026009b8();
				this.__1__state = 1;
				return true;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	private void <>m__Finally1()
	{
		MethodInfo *extraout_x1;

		this.__1__state = -1;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		Wardraft_CargoPlane_Destinations.QuietSwitch = false;
		return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_PlaneFlow_<QuietOnlineTry>d__84_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<SeamlessRoutine>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 298
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Destination dest; // 0x20
	public PlaneFlow <>4__this; // 0x28
	private PlaneFlow.<>c__DisplayClass42_0 <>8__1; // 0x30
	private string <hintLine>5__2; // 0x38
	private float <wait>5__3; // 0x40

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
		Wardraft_CargoPlane_PlaneFlow_o *pWVar1;
		float fVar2;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		pWVar1 = this.__4__this;
		this.__1__state = -1;
		if (pWVar1 != null) {
			pWVar1.travelling = false;
			pWVar1.seamless = false;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.SwitchLabel = "";
			func_0x026009b8();
			fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
			pWVar1.keepPlaceUntil = fVar2 + 4.0;
			return;
		}
		ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
	}

	private bool MoveNext()
	{
		Wardraft_CargoPlane_PlaneFlow__SeamlessRoutine_d__42_o *pWVar1;
		bool bVar2;
		int iVar3;
		Wardraft_CargoPlane_PlaneFlow___c__DisplayClass42_0_o *pWVar4;
		Wardraft_Combat_PlayerCombatState_o *x;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		System_Threading_Tasks_Task_bool__o **ppSVar7;
		System_Action_o *pSVar8;
		System_Action_o **ppSVar9;
		System_Collections_IEnumerator_o *pSVar10;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *method_01;
		System_String_o **ppSVar11;
		Wardraft_CargoPlane_PlaneFlow_StaticFields *pWVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		System_String_o *pSVar14;
		System_Threading_Tasks_Task_bool__o *pSVar15;
		Wardraft_CargoPlane_PlaneFlow_o *pWVar16;
		System_String_o *arg1;
		Il2CppObject **ppIVar17;
		Wardraft_CargoPlane_PlaneFlow___c_o *object;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		undefined1 auVar22 [16];
		int iStack_6c;
		int iStack_68;
		int aiStack_64 [3];
		Wardraft_CargoPlane_PlaneFlow__SeamlessRoutine_d__42_o **ppWStack_58;
		Wardraft_CargoPlane_PlaneFlow__SeamlessRoutine_d__42_o *pWStack_48;

		auVar22._8_8_ = method;
		auVar22._0_8_ = this;
		pWStack_48 = this;
		ppWStack_58 = &pWStack_48;
		aiStack_64[1] = 0;
		aiStack_64[2] = 0;
		iVar3 = this.__1__state;
		if (iVar3 == 2) {
			this.__1__state = -1;
			goto LAB_02cc735c;
		}
		if (iVar3 != 1) {
			if (iVar3 != 0) {
				return false;
			}
			this.__1__state = -1;
			pWVar16 = this.__4__this;
			pWVar4 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass42_0_TypeInfo);
			System_Object.ctor(pWVar4);
			pWStack_48.__8__1 = pWVar4;
			func_0x026009b8(&pWStack_48.__8__1,pWVar4);
			pWStack_48.__8__1.dest = pWStack_48.dest;
			pWStack_48._hintLine_5__2 = 0x0;
			func_0x026009b8(&pWStack_48._hintLine_5__2,0);
			if (pWStack_48.__8__1.dest == 3) {
				ppSVar11 = &"JOINING...";
			}
			else {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar3 = Wardraft_CargoPlane_Destinations.get_Current();
				ppSVar11 = &"LEAVING CODE...";
				if (iVar3 != 3) {
					ppSVar11 = &"CONNECTING...";
				}
			}
			pSVar14 = *ppSVar11;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar11 = &Wardraft_CargoPlane_Destinations.SwitchLabel;
			*ppSVar11 = pSVar14;
			func_0x026009b8(ppSVar11,pSVar14);
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneFlow.SeamlessSwitches = Wardraft_CargoPlane_PlaneFlow.SeamlessSwitches + 1;
			pWVar16.travelling = true;
			pWVar16.seamless = true;
			aiStack_64[0] = Wardraft_CargoPlane_Destinations.get_Current();
			pIVar5 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_64);
			iStack_68 = pWStack_48.__8__1.dest;
			pIVar6 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_68);
			pSVar14 = System_String.Format("[Plane] Seamless switch {0} -> {1}",pIVar5,pIVar6);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar14);
			pWStack_48.__1__state = -3;
			ppSVar7 = &pWStack_48.__8__1.task;
			*ppSVar7 = 0x0;
			func_0x026009b8(ppSVar7,0);
			pWVar4 = pWStack_48.__8__1;
			pSVar8 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar8,pWVar4, (longlong) Method_Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass42_0_<SeamlessRoutine>b__0__);
			Wardraft_CargoPlane_PlaneFlow.Step("switch",pSVar8);
			pWVar12 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
			pWVar12.LastSwitchLabelFrames = 0;
			pWVar12.LastSwitchNoticeFrames = 0;
			pWVar4 = pWStack_48.__8__1;
			pSVar15 = pWVar4.task;
			iStack_6c = pWVar4.dest;
			pIVar5 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_6c);
			pSVar14 = System_String.Format("Seamless switch to {0}",pIVar5);
			if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = pWStack_48;
			pSVar8 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__42_1;
			if (pSVar8 == null) {
				if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
				pSVar8 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar8,object, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<SeamlessRoutine>b__42_1__);
				ppSVar9 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__42_1;
				*ppSVar9 = pSVar8;
				func_0x026009b8(ppSVar9,pSVar8);
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_CargoPlane_PlaneFlow.WaitForSwitch(pSVar15,pSVar14,pSVar8);
			ppIVar17 = &pWVar1.__2__current;
			*ppIVar17 = pSVar10;
			func_0x026009b8(ppIVar17);
			pWStack_48.__1__state = 1;
			return true;
		}
		this.__1__state = -3;
		if (this.__8__1 == null) {
			ThrowNullReferenceException(auVar22._0_8_,auVar22._8_8_);
		}
		pSVar15 = this.__8__1.task;
		if ((pSVar15 == null) || (bVar2 = System_Threading_Tasks_Task.get_IsCompleted(pSVar15), !bVar2)) {
		LAB_02cc7264:
			bVar2 = false;
		}
		else {
			pSVar15 = pWStack_48.__8__1.task;
			bVar2 = System_Threading_Tasks_Task.get_IsFaulted(pSVar15);
			if (bVar2) goto LAB_02cc7264;
			pSVar15 = pWStack_48.__8__1.task;
			bVar2 = System_Threading_Tasks_Task<bool>.get_Result(pSVar15, Method_System_Threading_Tasks_Task<bool>_get_Result__);
		}
		aiStack_64[0] = pWStack_48.__8__1.dest;
		pIVar5 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_64);
		pSVar14 = "[Plane] Seamless switch to {0}: {1} (now {2}).";
		ppSVar11 = &"FAILED (back in the plane you were in)";
		if (bVar2 != false) {
			ppSVar11 = &"in the new plane";
		}
		arg1 = *ppSVar11;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		aiStack_64[0] = Wardraft_CargoPlane_Destinations.get_Current();
		pIVar6 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_64);
		pSVar14 = System_String.Format(pSVar14,pIVar5,arg1,pIVar6);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.Log(pSVar14);
		Wardraft_CargoPlane_PlaneFlow_<SeamlessRoutine>d__42.<>m__Finally1(pWStack_48,method_00);
		fVar18 = UnityEngine_Time.get_realtimeSinceStartup();
		pWStack_48._wait_5__3 = fVar18 + 3.0;
		LAB_02cc735c:
		fVar18 = UnityEngine_Time.get_realtimeSinceStartup();
		if (fVar18 < pWStack_48._wait_5__3) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (__this_01 == null) {
				x = 0x0;
			}
			else {
				iVar3 = Wardraft_Combat_CombatNetwork.get_LocalActor(__this_01);
				x = Wardraft_Combat_CombatNetwork.FindPlayer(__this_01,iVar3);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar2) {
				pWStack_48.__2__current = 0x0;
				func_0x026009b8(&pWStack_48.__2__current,0);
				pWStack_48.__1__state = 2;
				return true;
			}
			__this_00 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,method_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar2) {
				UVar21 = UnityEngine_Transform.get_position(__this_00);
				fVar19 = UVar21.z;
				fVar20 = UVar21.y;
				fVar18 = UVar21.x;
			}
			else {
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar18 = (pUVar13.zeroVector).x;
				fVar20 = (pUVar13.zeroVector).y;
				fVar19 = (pUVar13.zeroVector).z;
			}
			UVar21.y = fVar20;
			UVar21.x = fVar18;
			UVar21.z = fVar19;
			Wardraft_Combat_CombatNetwork.LocalRespawn(__this_01,0.0,UVar21);
		}
		if (pWStack_48._hintLine_5__2 != null) {
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar14 = Wardraft_Loading_NetNotice.get_Current();
			bVar2 = System_String.op_Equality(pSVar14,pWStack_48._hintLine_5__2);
			if (bVar2) {
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_NetNotice.Hide();
			}
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen.Complete();
		return false;
	}

	private void <>m__Finally1()
	{
		Wardraft_CargoPlane_PlaneFlow_o *pWVar1;
		float fVar2;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		pWVar1 = this.__4__this;
		this.__1__state = -1;
		if (pWVar1 != null) {
			pWVar1.travelling = false;
			pWVar1.seamless = false;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.SwitchLabel = "";
			func_0x026009b8();
			fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
			pWVar1.keepPlaceUntil = fVar2 + 4.0;
			return;
		}
		ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_PlaneFlow_<SeamlessRoutine>d__42_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<TravelRoutine>d__64 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 299
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Destination dest; // 0x20
	public PlaneFlow <>4__this; // 0x28
	private PlaneFlow.<>c__DisplayClass64_0 <>8__1; // 0x30
	private string <loadLine>5__2; // 0x38
	private ScreenFx <fx>5__3; // 0x40
	private float <until>5__4; // 0x48
	private int <f>5__5; // 0x4C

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
		uint uVar1;
		bool bVar2;
		Wardraft_CargoPlane_PlaneFlow_o *pWVar3;
		undefined1 auVar4 [16];

		auVar4._8_8_ = method;
		auVar4._0_8_ = this;
		uVar1 = this.__1__state + 3;
		if ((6 < uVar1) || ((1 << (ulong)(uVar1 & 0x1f) & 0x71U) == 0)) {
			return;
		}
		pWVar3 = this.__4__this;
		this.__1__state = -1;
		if (pWVar3 != null) {
			pWVar3.travelling = false;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (!bVar2) {
				pWVar3.waitingForPlace = false;
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = false;
			}
			return;
		}
		ThrowNullReferenceException(auVar4._0_8_,auVar4._8_8_);
	}

	private bool MoveNext()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		Wardraft_Combat_ScreenFx_o *pWVar3;
		System_Action_o *pSVar4;
		System_Collections_IEnumerator_o *pSVar5;
		System_Threading_Tasks_Task_bool__o *pSVar6;
		Il2CppObject *pIVar7;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		System_Action_o **ppSVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		int iVar11;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;
		Wardraft_CargoPlane_PlaneFlow___c__DisplayClass64_0_o *pWVar12;
		System_Func_Destination__Task_bool___o **ppSVar13;
		Wardraft_CargoPlane_PlaneFlow___c_o *pWVar14;
		System_String_o *arg1;
		float fVar15;
		undefined1 auVar16 [16];
		int iStack_60;
		int aiStack_5c [3];
		Wardraft_CargoPlane_PlaneFlow__TravelRoutine_d__64_o **ppWStack_50;
		Wardraft_CargoPlane_PlaneFlow__TravelRoutine_d__64_o *pWStack_48;

		auVar16._8_8_ = method;
		auVar16._0_8_ = this;
		pWStack_48 = this;
		ppWStack_50 = &pWStack_48;
		aiStack_5c[1] = 0;
		aiStack_5c[2] = 0;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar12 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass64_0_TypeInfo);
			System_Object.ctor(pWVar12);
			pWStack_48.__8__1 = pWVar12;
			func_0x026009b8(&pWStack_48.__8__1,pWVar12);
			pWStack_48.__8__1.dest = pWStack_48.dest;
			__this_00.travelling = true;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aiStack_5c[0] = Wardraft_CargoPlane_Destinations.get_Current();
			pIVar7 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_5c);
			iStack_60 = pWStack_48.__8__1.dest;
			pIVar8 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_60);
			pSVar9 = System_String.Format("[Plane] Trip {0} -> {1}",pIVar7,pIVar8);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar9);
			iVar11 = pWStack_48.__8__1.dest;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar9 = Wardraft_CargoPlane_PlaneFlow.LineFor(iVar11);
			pWStack_48._loadLine_5__2 = pSVar9;
			func_0x026009b8();
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_ScreenFx.Get();
			pWStack_48._fx_5__3 = pWVar3;
			func_0x026009b8();
			pWStack_48.__1__state = -3;
			pWVar3 = pWStack_48._fx_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (bVar2) {
				Wardraft_Combat_ScreenFx.FadeTo(pWStack_48._fx_5__3,1.0,0.45);
				fVar15 = UnityEngine_Time.get_unscaledTime();
				pWStack_48._until_5__4 = fVar15 + 0.45 + 0.05;
				pWStack_48._f_5__5 = 0;
		code_r0x02cc817c:
				fVar15 = UnityEngine_Time.get_unscaledTime();
				this = pWStack_48;
				if (fVar15 < pWStack_48._until_5__4) {
					pWStack_48.__2__current = 0x0;
					func_0x026009b8(&pWStack_48.__2__current,0);
					pWStack_48.__1__state = 1;
					return true;
				}
				goto code_r0x02cc81b4;
			}
			break;
		case 1:
			this.__1__state = -3;
			iVar11 = this._f_5__5 + 1;
			this._f_5__5 = iVar11;
			if (iVar11 < 300) goto code_r0x02cc817c;
		code_r0x02cc81b4:
			Wardraft_Combat_ScreenFx.SetFadeInstant(this._fx_5__3,1.0);
			break;
		case 2:
			this.__1__state = -3;
			if (this.__8__1 == null) {
				ThrowNullReferenceException(auVar16._0_8_,auVar16._8_8_);
			}
			iVar11 = this.__8__1.dest;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_Destinations.IsPlane(iVar11);
			if (bVar2) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Destinations.ClearPubState();
				Wardraft_CargoPlane_PlaneFlow.BeginWait(__this_00);
			}
			pWVar12 = pWStack_48.__8__1;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar13 = &pWVar12.switcher;
			*ppSVar13 = Wardraft_CargoPlane_Destinations.Switcher;
			func_0x026009b8(ppSVar13);
			pWVar12 = pWStack_48.__8__1;
			if (pWVar12.switcher == null) {
				iVar11 = pWVar12.dest;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Destinations.set_Current(iVar11);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning("[Plane] No network layer: destination set locally only.");
				goto code_r0x02cc857c;
			}
			pWVar12.task = 0x0;
			func_0x026009b8(&pWVar12.task,0);
			pWVar12 = pWStack_48.__8__1;
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,pWVar12, (longlong) Method_Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass64_0_<TravelRoutine>b__4__);
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneFlow.Step("switch",pSVar4);
			pWVar12 = pWStack_48.__8__1;
			pSVar6 = pWVar12.task;
			aiStack_5c[0] = pWVar12.dest;
			pIVar7 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_5c);
			pSVar9 = System_String.Format("Trip to {0}",pIVar7);
			pSVar5 = Wardraft_CargoPlane_PlaneFlow.WaitForSwitch(pSVar6,pSVar9,null);
			pWStack_48.__2__current = pSVar5;
			func_0x026009b8();
			iVar11 = 3;
			goto code_r0x02cc8524;
		case 3:
			this.__1__state = -3;
			if (this.__8__1 == null) {
				ThrowNullReferenceException(auVar16._0_8_,auVar16._8_8_);
			}
			pSVar6 = this.__8__1.task;
			if ((pSVar6 == null) || (bVar2 = System_Threading_Tasks_Task.get_IsCompleted(pSVar6), !bVar2)) {
		code_r0x02cc8090:
				bVar2 = false;
			}
			else {
				pSVar6 = pWStack_48.__8__1.task;
				bVar2 = System_Threading_Tasks_Task.get_IsFaulted(pSVar6);
				if (bVar2) goto code_r0x02cc8090;
				pSVar6 = pWStack_48.__8__1.task;
				bVar2 = System_Threading_Tasks_Task<bool>.get_Result(pSVar6, Method_System_Threading_Tasks_Task<bool>_get_Result__);
			}
			aiStack_5c[0] = pWStack_48.__8__1.dest;
			pIVar7 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_5c);
			pSVar9 = "[Plane] Trip to {0}: {1} (now {2}).";
			ppSVar1 = &"FAILED";
			if (bVar2 != false) {
				ppSVar1 = &"in the new session";
			}
			arg1 = *ppSVar1;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aiStack_5c[0] = Wardraft_CargoPlane_Destinations.get_Current();
			pIVar8 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,aiStack_5c);
			pSVar9 = System_String.Format(pSVar9,pIVar7,arg1,pIVar8);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar9);
		code_r0x02cc857c:
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane();
			method_00 = extraout_x1;
			if (bVar2) {
				if (__this_00.waitingForPlace == false) {
					Wardraft_CargoPlane_PlaneFlow.BeginWait(__this_00);
					method_00 = extraout_x1_00;
				}
			}
			Wardraft_CargoPlane_PlaneFlow_<TravelRoutine>d__64.<>m__Finally1(pWStack_48,method_00);
			return false;
		}
		pSVar9 = pWStack_48._loadLine_5__2;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen.Begin(pSVar9);
		if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar9 = "rejoin offer";
		pSVar4 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__64_0;
		if (pSVar4 == null) {
			if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,pWVar14, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<TravelRoutine>b__64_0__);
			ppSVar10 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__64_0;
			*ppSVar10 = pSVar4;
			func_0x026009b8(ppSVar10,pSVar4);
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlow.Step(pSVar9,pSVar4);
		if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar9 = "leave drops";
		pSVar4 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__64_1;
		if (pSVar4 == null) {
			if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,pWVar14, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<TravelRoutine>b__64_1__);
			ppSVar10 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__64_1;
			*ppSVar10 = pSVar4;
			func_0x026009b8(ppSVar10,pSVar4);
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlow.Step(pSVar9,pSVar4);
		if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar9 = "revive";
		pSVar4 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__64_2;
		if (pSVar4 == null) {
			if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,pWVar14, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<TravelRoutine>b__64_2__);
			ppSVar10 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__64_2;
			*ppSVar10 = pSVar4;
			func_0x026009b8(ppSVar10,pSVar4);
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlow.Step(pSVar9,pSVar4);
		pSVar4 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar4,0x0, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_ResetScreenEffects__);
		Wardraft_CargoPlane_PlaneFlow.Step("screen effects",pSVar4);
		pSVar4 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar4,0x0,(longlong)Method_Wardraft_CargoPlane_PlaneFlow_StripLocal__);
		Wardraft_CargoPlane_PlaneFlow.Step("strip",pSVar4);
		if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar9 = "freeze";
		pSVar4 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__64_3;
		if (pSVar4 == null) {
			if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,pWVar14, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<TravelRoutine>b__64_3__);
			ppSVar10 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__64_3;
			*ppSVar10 = pSVar4;
			func_0x026009b8(ppSVar10,pSVar4);
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlow.Step(pSVar9,pSVar4);
		pWStack_48.__2__current = 0x0;
		func_0x026009b8(&pWStack_48.__2__current,0);
		iVar11 = 2;
		code_r0x02cc8524:
		pWStack_48.__1__state = iVar11;
		return true;
	}

	private void <>m__Finally1()
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneFlow_o *pWVar2;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		pWVar2 = this.__4__this;
		this.__1__state = -1;
		if (pWVar2 != null) {
			pWVar2.travelling = false;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (!bVar1) {
				pWVar2.waitingForPlace = false;
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = false;
			}
			return;
		}
		ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_PlaneFlow_<TravelRoutine>d__64_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFlow.<WaitForSwitch>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 300
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Action eachFrame; // 0x20
	public string what; // 0x28
	public Task<bool> task; // 0x30
	private float <started>5__2; // 0x38
	private float <nextLog>5__3; // 0x3C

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
		bool bVar1;
		Il2CppObject *arg1;
		MethodInfo *extraout_x1;
		System_Action_o *pSVar2;
		System_String_o *pSVar3;
		float fVar4;
		float fStack_14;

		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			}
			fVar4 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
			this._started_5__2 = fVar4;
			this._nextLog_5__3 = fVar4 + 10.0;
		}
		if (this.task != null) {
			bVar1 = System_Threading_Tasks_Task.get_IsCompleted(this.task);
			if (bVar1) {
				return false;
			}
			pSVar2 = this.eachFrame;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar4 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
			if (this._nextLog_5__3 <= fVar4) {
				this._nextLog_5__3 = this._nextLog_5__3 + 10.0;
				pSVar3 = this.what;
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fStack_14 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
				fStack_14 = fStack_14 - this._started_5__2;
				arg1 = func_0x02600b74(float_TypeInfo,&fStack_14);
				pSVar3 = System_String.Format("[Plane] {0}: the switch is still running ({1:F0} s active).",pSVar3,arg1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_PlaneFlow_<WaitForSwitch>d__26_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.CargoPlane
[DefaultExecutionOrder(-150)]
public sealed class PlaneFlow : MonoBehaviour // TypeDefIndex: 301
{
	// Fields
	private readonly Random appRandom; // 0x20
	private float nextApps; // 0x28
	private bool appsMemory; // 0x2C
	private Task<string> appsJob; // 0x30
	[CompilerGenerated]
	private static PlaneFlow <Instance>k__BackingField; // 0x0
	private const float FadeOut = 0.45;
	private const float FadeIn = 0.6;
	private const float FailsafeAfterRunning = 4;
	private const float FailsafeHard = 30;
	private const float ActiveGapSeconds = 2;
	private static float activeLast; // 0x8
	private static float activeExcluded; // 0xC
	private static bool activePaused; // 0x10
	private bool travelling; // 0x38
	private bool waitingForPlace; // 0x39
	private bool outsideWarned; // 0x3A
	private float lastNoSpotLog; // 0x3C
	private float waitStartedAt; // 0x40
	private float planeRunningSince; // 0x44
	private int respawnsAtWait; // 0x48
	private bool jumpVisible; // 0x4C
	private bool seamless; // 0x4D
	private float keepPlaceUntil; // 0x50
	public static int SeamlessSwitches; // 0x14
	public static int LastSwitchLabelFrames; // 0x18
	public static int LastSwitchNoticeFrames; // 0x1C
	public static string LastSwitchLabel; // 0x20
	public static bool SkipNextRejoinOffer; // 0x28
	public static float SkipNextRejoinOfferAt; // 0x2C
	private bool jumping; // 0x54
	private Func<bool> boundsHook; // 0x58
	private static readonly int PlaneAlarmId; // 0x30
	private float nextOnlineTry; // 0x60
	private int retryStep; // 0x64
	private bool fallbackSeen; // 0x68
	[CompilerGenerated]
	private static int <OnlineRetries>k__BackingField; // 0x34
	public static bool AutoOnlineInEditor; // 0x38
	private bool gateRetry; // 0x69
	private const int MaxOnlineTries = 3;
	private static bool gateHooked; // 0x39
	private const bool IsBot = False;

	// Properties
	public static PlaneFlow Instance { get; set; }
	public static bool Busy { get; }
	public static float ActiveTime { get; }
	public static bool Jumping { get; }
	public static int OnlineRetries { get; set; }

	// Methods

	private static string[] AppTable()
	{
		System_String_o *pSVar1;
		System_String_array *pSVar2;
		undefined2 auStack_24 [2];

		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Loading_DeviceSetup.Text("DgkNTzke8efz64Dqx9LOoqO/veSJjoGXY3t9fnlXTVpUJDQgNSgICgAm7e7p5/3KxNTE0KW4uLqQx52emXdtenREE0BVSCgqIHkNDgkHHerk9OTwxdjY2rCkubCshIWdn31lbmVpQVkSWi8pOiczD0oBChDh//X2qO7R2tuCubKohYGOmMZnamZ6SHgAWFkcZDg+AEgUGw7dp/P28PrQ1NusraijvJaPm5huPGl0cUZNRFlNIiQ1NR4OERobpevm+9PMxtfTzoenuouezqWdd2l5fW0dQUFYKTAgNioGBBYI/eTu9fbd29PNo6+ytrSGhoGNjD1hYXhJUBBHXzEvOz8TYiMlLeX/8fGby93F3bepueOzlZ2Vj2Fh");
		if (pSVar1 != null) {
			auStack_24[0] = 10;
			pSVar2 = FUN_049b33e4(pSVar1,auStack_24,1,0x7fffffff,0);
			return pSVar2;
		}
		ThrowNullReferenceException();
	}

	public static string AppName(string pkg, string label)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_CargoPlane_PlaneFlow_c *method_00;
		System_String_array *pSVar3;
		System_String_array *pSVar4;
		System_String_array *pSVar5;
		ulong uVar6;
		uint uVar7;
		ulong uVar8;

		method_00 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar3 = Wardraft_CargoPlane_PlaneFlow.AppTable(method_00);
		if (pSVar3 != null) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar7 = 0;
				do {
					if (uVar1 <= uVar7) goto LAB_02cbde8c;
					if ((pSVar3[(int)uVar7] == null) || (pSVar4 = System_String.Split(pSVar3[(int)uVar7],0x3b,0), pSVar4 == null)) goto LAB_02cbde88;
					if ((uint)pSVar4.Length < 2) goto LAB_02cbde8c;
					if ((pSVar4[1] == null) || (pSVar5 = System_String.Split(pSVar4[1],0x7c,0), pSVar5 == null)) goto LAB_02cbde88;
					if (0 < (int)pSVar5.Length) {
						uVar8 = 0;
						uVar6 = pSVar5.Length & 0xffffffff;
						do {
							if (uVar6 <= uVar8) goto LAB_02cbde8c;
							if (pkg == null) goto LAB_02cbde88;
							bVar2 = System_String.Contains(pkg,pSVar5[uVar8]);
							if (bVar2) goto LAB_02cbde64;
							uVar1 = (uint)pSVar5.Length;
							uVar6 = (ulong)uVar1;
							uVar8 = uVar8 + 1;
						} while ((long)uVar8 < (long)(int)uVar1);
					}
					if ((uint)pSVar4.Length < 3) goto LAB_02cbde8c;
					if ((pSVar4[2] == null) || (pSVar5 = System_String.Split(pSVar4[2],0x7c,0), pSVar5 == null)) goto LAB_02cbde88;
					if (0 < (int)pSVar5.Length) {
						uVar8 = 0;
						uVar6 = pSVar5.Length & 0xffffffff;
						do {
							if (uVar6 <= uVar8) goto LAB_02cbde8c;
							if (label == null) goto LAB_02cbde88;
							bVar2 = System_String.Contains(label,pSVar5[uVar8]);
							if (bVar2) goto LAB_02cbde64;
							uVar1 = (uint)pSVar5.Length;
							uVar6 = (ulong)uVar1;
							uVar8 = uVar8 + 1;
						} while ((long)uVar8 < (long)(int)uVar1);
					}
					uVar1 = (uint)pSVar3.Length;
					uVar7 = uVar7 + 1;
				} while ((int)uVar7 < (int)uVar1);
			}
			return 0x0;
		}
		LAB_02cbde88:
		ThrowNullReferenceException();
		LAB_02cbde64:
		if ((int)pSVar4.Length != 0) {
			return pSVar4[0];
		}
		LAB_02cbde8c:
		ThrowIndexOutOfRangeException();
	}

	private void TickApps()
	{
		ulong *puVar1;
		ushort uVar2;
		char cVar3;
		double dVar4;
		bool bVar5;
		int iVar6;
		System_Func_string__o **ppSVar7;
		System_Random_o *pSVar8;
		VirtualInvokeData *pVVar9;
		System_Threading_Tasks_Task_TResult__o *pSVar10;
		Wardraft_Backend_IAccountService_c *pWVar11;
		ulong uVar12;
		int *piVar13;
		System_Func_string__o *pSVar14;
		Wardraft_Backend_IAccountService_o *pWVar15;
		Wardraft_CargoPlane_PlaneFlow___c_o *pWVar16;
		float fVar17;
		float fVar18;

		ppSVar7 = (System_Func_string__o **)&this.appsJob;
		if (*ppSVar7 == null) {
			fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
			fVar18 = this.nextApps;
			if (fVar18 < 0.0) {
				pSVar8 = this.appRandom;
				if (pSVar8 == null) goto LAB_02cbe304;
				dVar4 = (double)(*(pSVar8.klass.vtable)._8_NextDouble.methodPtr) (pSVar8,(pSVar8.klass.vtable)._8_NextDouble.method);
				fVar18 = fVar17 + 12.0 + (float)dVar4 * 30.0;
				this.nextApps = fVar18;
			}
			if (fVar18 <= fVar17) {
				pSVar8 = this.appRandom;
				if (pSVar8 == null) goto LAB_02cbe304;
				dVar4 = (double)(*(pSVar8.klass.vtable)._8_NextDouble.methodPtr) (pSVar8,(pSVar8.klass.vtable)._8_NextDouble.method);
				this.nextApps = fVar17 + 35.0 + (float)dVar4 * 90.0;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar15 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				bVar5 = UnityEngine_Debug.get_isDebugBuild();
				if ((pWVar15 != null) && (!bVar5)) {
					pWVar11 = pWVar15.klass;
					uVar2._0_1_ = (pWVar11._2).rank;
					uVar2._1_1_ = (pWVar11._2).minimumAlignment;
					uVar12 = (ulong)uVar2;
					if (uVar12 != 0) {
						piVar13 = &((pWVar11._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
								pVVar9 = pWVar11.vtable + (*piVar13 + 1);
								goto LAB_02cbe18c;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pWVar15,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02cbe18c:
					uVar12 = (*pVVar9.methodPtr)(pWVar15,pVVar9.method);
					if ((uVar12 & 1) != 0) {
						pSVar8 = this.appRandom;
						if (pSVar8 == null) goto LAB_02cbe304;
						iVar6 = (*(pSVar8.klass.vtable)._7_Next.methodPtr) (pSVar8,3,(pSVar8.klass.vtable)._7_Next.method);
						this.appsMemory = iVar6 == 0;
						if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (iVar6 == 0) {
							pSVar14 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__2_0;
							if (pSVar14 == null) {
								if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar16 = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
								pSVar14 = func_0x02600c80(System_Func<string>_TypeInfo);
								System_Func<object>.ctor(pSVar14,pWVar16, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<TickApps>b__2_0__, 0x0);
								ppSVar7 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__2_0;
								*ppSVar7 = pSVar14;
								goto code_r0x026009b8;
							}
						}
						else {
							pSVar14 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__2_1;
							if (pSVar14 == null) {
								if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar16 = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
								pSVar14 = func_0x02600c80(System_Func<string>_TypeInfo);
								System_Func<object>.ctor(pSVar14,pWVar16, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<TickApps>b__2_1__, 0x0);
								ppSVar7 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__2_1;
								*ppSVar7 = pSVar14;
								goto code_r0x026009b8;
							}
						}
						if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar10 = System_Threading_Tasks_Task.Run<object>(pSVar14,  Method_System_Threading_Tasks_Task_Run<string>__);
						*ppSVar7 = pSVar10;
						goto code_r0x026009b8;
					}
				}
			}
		}
		else {
			bVar5 = System_Threading_Tasks_Task.get_IsCompleted(*ppSVar7);
			if (bVar5) {
				if (*ppSVar7 == null) {
		LAB_02cbe304:
					ThrowNullReferenceException();
				}
				iVar6 = System_Threading_Tasks_Task.get_Status(*ppSVar7);
				if (iVar6 == 5) {
					if (*ppSVar7 == null) goto LAB_02cbe304;
					System_Threading_Tasks_Task<object>.get_Result(*ppSVar7, Method_System_Threading_Tasks_Task<string>_get_Result__);
					*ppSVar7 = 0x0;
				}
				else {
					*ppSVar7 = 0x0;
				}
		code_r0x026009b8:
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)ppSVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar5) {
							*puVar1 = *puVar1 | 1L << ((ulong)ppSVar7 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		return;
	}

	internal static void ReadApps(AndroidJavaObject act, List<string> list)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		uint uVar7;
		MethodInfo *pMVar8;
		bool bVar9;
		int iVar10;
		UnityEngine_AndroidJavaObject_o *this;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Object_array *pSVar11;
		long lVar12;
		UnityEngine_AndroidJavaObject_o *__this_01;
		UnityEngine_AndroidJavaObject_o *pUVar13;
		UnityEngine_AndroidJavaObject_o *__this_02;
		UnityEngine_AndroidJavaObject_o *__this_03;
		System_String_o *pSVar14;
		System_String_o *pSVar15;
		UnityEngine_AndroidJavaObject_o *__this_04;
		VirtualInvokeData *pVVar16;
		undefined8 uVar17;
		long lVar18;
		ulong uVar19;
		UnityEngine_AndroidJavaObject_c *pUVar20;
		System_String_array *pSVar21;
		ulong uVar22;
		int *piVar23;
		Il2CppObject *pIVar24;
		int iVar25;
		int iStack_68;
		undefined4 uStack_64;

		pMVar8 = Method_System_Array_Empty<object>__;
		lVar18 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
		if (lVar18 == 0) {
			func_0x025e3510(Method_System_Array_Empty<object>__);
			lVar18 = *(long *)(pMVar8 + 0x38);
		}
		lVar18 = *(long *)(lVar18 + 0x10);
		if ((*(byte *)(lVar18 + 0x135) & 1) == 0) {
			lVar18 = func_0x025e34b4();
		}
		if (*(int *)(lVar18 + 0xe0) == 0) {
			func_0x02600b6c();
		}
		lVar18 = *(long *)(*(long *)(pMVar8 + 0x38) + 0x10);
		if ((*(byte *)(lVar18 + 0x135) & 1) == 0) {
			lVar18 = func_0x025e34b4();
		}
		this =  UnityEngine_AndroidJavaObject.Call<object>(act,"getPackageManager", **(undefined8 **)(lVar18 + 0xb8),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
		__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(__this_00, Method_System_Collections_Generic_HashSet<string>__ctor__);
		lVar18 = func_0x02600adc(string___TypeInfo,2);
		*(System_String_o **)(lVar18 + 0x20) = "android.intent.category.LAUNCHER";
		func_0x026009b8();
		*(System_String_o **)(lVar18 + 0x28) = "com.oculus.intent.category.VR";
		func_0x026009b8();
		if (0 < (int)*(ulong *)(lVar18 + 0x18)) {
			uVar22 = 0;
			uVar19 = *(ulong *)(lVar18 + 0x18) & 0xffffffff;
			do {
				pIVar24 = *(Il2CppObject **)(lVar18 + uVar22 * 8 + 0x20);
				pSVar11 = func_0x02600adc(object___TypeInfo,1);
				if ("android.intent.action.MAIN" == null) {
					pSVar15 = 0x0;
				}
				else {
					lVar12 = func_0x02600b70("android.intent.action.MAIN",(((pSVar11.obj).klass)._1).element_class);
					pSVar15 = "android.intent.action.MAIN";
					if (lVar12 == 0) {
						uVar17 = func_0x02600cac();
						FUN_02600b5c(uVar17,0);
					}
				}
				pSVar11[0] = pSVar15;
				func_0x026009b8();
				__this_01 =  func_0x02600c80(UnityEngine_AndroidJavaObject_TypeInfo);
				UnityEngine_AndroidJavaObject.ctor(__this_01,"android.content.Intent",pSVar11);
				pSVar11 = func_0x02600adc(object___TypeInfo,1);
				pSVar11[0] = pIVar24;
				func_0x026009b8(pSVar11.m_Items,pIVar24);
				pUVar13 =  UnityEngine_AndroidJavaObject.Call<object>(__this_01,"addCategory",pSVar11,  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
				UnityEngine_AndroidJavaObject.Dispose(pUVar13);
				pSVar11 = func_0x02600adc(object___TypeInfo,2);
				lVar12 = func_0x02600b70(__this_01,(((pSVar11.obj).klass)._1).element_class);
				if (lVar12 == 0) {
					uVar17 = func_0x02600cac();
					FUN_02600b5c(uVar17,0);
				}
				pSVar11[0] = __this_01;
				func_0x026009b8();
				uStack_64 = 0;
				pIVar24 = func_0x02600b74(int_TypeInfo,&uStack_64);
				pSVar11[1] = pIVar24;
				func_0x026009b8(pSVar11.m_Items + 1,pIVar24);
				pUVar13 =  UnityEngine_AndroidJavaObject.Call<object>(this,"queryIntentActivities",pSVar11,  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
				pMVar8 = Method_System_Array_Empty<object>__;
				lVar12 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
				if (lVar12 == 0) {
					func_0x025e3510(Method_System_Array_Empty<object>__);
					lVar12 = *(long *)(pMVar8 + 0x38);
				}
				lVar12 = *(long *)(lVar12 + 0x10);
				if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
					lVar12 = func_0x025e34b4();
				}
				if (*(int *)(lVar12 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar12 = *(long *)(*(long *)(pMVar8 + 0x38) + 0x10);
				if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
					lVar12 = func_0x025e34b4();
				}
				iVar10 = UnityEngine_AndroidJavaObject.Call<int>(pUVar13,"size", **(undefined8 **)(lVar12 + 0xb8), Method_UnityEngine_AndroidJavaObject_Call<int>__);
				if (iVar10 < 1) {
		LAB_02cbf018:
					pUVar20 = pUVar13.klass;
					uVar4._0_1_ = (pUVar20._2).rank;
					uVar4._1_1_ = (pUVar20._2).minimumAlignment;
					uVar19 = (ulong)uVar4;
					if (uVar19 != 0) {
						piVar23 = &((pUVar20._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == System_IDisposable_TypeInfo) {
								pVVar16 = &(pUVar20.vtable)._0_Equals + *piVar23;
								goto LAB_02cbf06c;
							}
							uVar19 = uVar19 - 1;
							piVar23 = piVar23 + 4;
						} while (uVar19 != 0);
					}
					pVVar16 = (VirtualInvokeData *)func_0x025e35b8(pUVar13,System_IDisposable_TypeInfo,0);
		LAB_02cbf06c:
					(*pVVar16.methodPtr)(pUVar13,pVVar16.method);
				}
				else {
					iVar25 = 0;
					do {
						pSVar11 = func_0x02600adc(object___TypeInfo,1);
						iStack_68 = iVar25;
						pIVar24 = func_0x02600b74(int_TypeInfo,&iStack_68);
						pSVar11[0] = pIVar24;
						func_0x026009b8(pSVar11.m_Items,pIVar24);
						__this_02 =  UnityEngine_AndroidJavaObject.Call<object>(pUVar13,"get",pSVar11,  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
						__this_03 =  UnityEngine_AndroidJavaObject.Get<object>(__this_02,"activityInfo",  Method_UnityEngine_AndroidJavaObject_Get<AndroidJavaObject>__);
						pSVar14 =  UnityEngine_AndroidJavaObject.Get<object>(__this_03,"packageName",  Method_UnityEngine_AndroidJavaObject_Get<string>__);
						pSVar15 = "";
						if (pSVar14 != null) {
							pSVar15 = pSVar14;
						}
						pSVar15 = System_String.ToLowerInvariant(pSVar15);
						bVar9 = System_Collections_Generic_HashSet<object>.Add(__this_00,pSVar15,  Method_System_Collections_Generic_HashSet<string>_Add__);
						if (bVar9) {
							pSVar11 = func_0x02600adc(object___TypeInfo,1);
							lVar12 = func_0x02600b70(this,(((pSVar11.obj).klass)._1).element_class);
							if (lVar12 == 0) {
								uVar17 = func_0x02600cac();
								FUN_02600b5c(uVar17,0);
							}
							pSVar11[0] = this;
							func_0x026009b8();
							__this_04 =  UnityEngine_AndroidJavaObject.Call<object>(__this_02,"loadLabel",pSVar11,  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
							pMVar8 = Method_System_Array_Empty<object>__;
							pSVar14 = "";
							if (__this_04 != null) {
								lVar12 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
								if (lVar12 == 0) {
									func_0x025e3510(Method_System_Array_Empty<object>__);
									lVar12 = *(long *)(pMVar8 + 0x38);
								}
								lVar12 = *(long *)(lVar12 + 0x10);
								if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
									lVar12 = func_0x025e34b4();
								}
								if (*(int *)(lVar12 + 0xe0) == 0) {
									func_0x02600b6c();
								}
								lVar12 = *(long *)(*(long *)(pMVar8 + 0x38) + 0x10);
								if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
									lVar12 = func_0x025e34b4();
								}
								pSVar11 = **(undefined8 **)(lVar12 + 0xb8);
								pSVar14 =  UnityEngine_AndroidJavaObject.Call<object>(__this_04,"toString",pSVar11,  Method_UnityEngine_AndroidJavaObject_Call<string>__);
							}
							pSVar14 = System_String.ToLowerInvariant(pSVar14);
							if (__this_04 != null) {
								pUVar20 = __this_04.klass;
								uVar1._0_1_ = (pUVar20._2).rank;
								uVar1._1_1_ = (pUVar20._2).minimumAlignment;
								uVar19 = (ulong)uVar1;
								if (uVar19 != 0) {
									piVar23 = &((pUVar20._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == System_IDisposable_TypeInfo) {
											pVVar16 = &(pUVar20.vtable)._0_Equals + *piVar23;
											goto LAB_02cbeb10;
										}
										uVar19 = uVar19 - 1;
										piVar23 = piVar23 + 4;
									} while (uVar19 != 0);
								}
								pSVar11 = 0x0;
								pVVar16 = (VirtualInvokeData *)func_0x025e35b8(__this_04);
		LAB_02cbeb10:
								(*pVVar16.methodPtr)(__this_04,pVVar16.method);
							}
							if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar15 = Wardraft_CargoPlane_PlaneFlow.AppName(pSVar15,pSVar14,pSVar11);
							if (pSVar15 != null) {
								if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar14 = Wardraft_Loading_DeviceSetup.Text("ekkBAQUJ5ef+/MSO");
								pSVar15 = System_String.Concat(pSVar15,pSVar14);
								bVar9 = System_Collections_Generic_List<object>.Contains(list, pSVar15,  Method_System_Collections_Generic_List<string>_Contains__);
								pMVar8 = Method_System_Collections_Generic_List<string>_Add__;
								if (!bVar9) {
									pSVar21 = list._items;
									list._version = list._version + 1;
									uVar7 = list._size;
									if (uVar7 < (uint)pSVar21.Length) {
										list._size = uVar7 + 1;
										pSVar21[(int)uVar7] = pSVar15;
										func_0x026009b8(pSVar21.m_Items + (int)uVar7,pSVar15);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(list, pSVar15, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
							if (__this_03 != null) goto LAB_02cbec38;
						}
						else {
		LAB_02cbec38:
							pUVar20 = __this_03.klass;
							uVar2._0_1_ = (pUVar20._2).rank;
							uVar2._1_1_ = (pUVar20._2).minimumAlignment;
							uVar19 = (ulong)uVar2;
							if (uVar19 != 0) {
								piVar23 = &((pUVar20._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == System_IDisposable_TypeInfo) {
										pVVar16 = &(pUVar20.vtable)._0_Equals + *piVar23;
										goto LAB_02cbec8c;
									}
									uVar19 = uVar19 - 1;
									piVar23 = piVar23 + 4;
								} while (uVar19 != 0);
							}
							pVVar16 = (VirtualInvokeData *)func_0x025e35b8(__this_03,System_IDisposable_TypeInfo,0);
		LAB_02cbec8c:
							(*pVVar16.methodPtr)(__this_03,pVVar16.method);
						}
						if (__this_02 != null) {
							pUVar20 = __this_02.klass;
							uVar3._0_1_ = (pUVar20._2).rank;
							uVar3._1_1_ = (pUVar20._2).minimumAlignment;
							uVar19 = (ulong)uVar3;
							if (uVar19 != 0) {
								piVar23 = &((pUVar20._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == System_IDisposable_TypeInfo) {
										pVVar16 = &(pUVar20.vtable)._0_Equals + *piVar23;
										goto LAB_02cbefb8;
									}
									uVar19 = uVar19 - 1;
									piVar23 = piVar23 + 4;
								} while (uVar19 != 0);
							}
							pVVar16 = (VirtualInvokeData *)func_0x025e35b8(__this_02,System_IDisposable_TypeInfo,0);
		LAB_02cbefb8:
							(*pVVar16.methodPtr)(__this_02,pVVar16.method);
						}
						iVar25 = iVar25 + 1;
					} while (iVar25 != iVar10);
					if (pUVar13 != null) goto LAB_02cbf018;
				}
				if (__this_01 != null) {
					pUVar20 = __this_01.klass;
					uVar5._0_1_ = (pUVar20._2).rank;
					uVar5._1_1_ = (pUVar20._2).minimumAlignment;
					uVar19 = (ulong)uVar5;
					if (uVar19 != 0) {
						piVar23 = &((pUVar20._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == System_IDisposable_TypeInfo) {
								pVVar16 = &(pUVar20.vtable)._0_Equals + *piVar23;
								goto LAB_02cbf0e8;
							}
							uVar19 = uVar19 - 1;
							piVar23 = piVar23 + 4;
						} while (uVar19 != 0);
					}
					pVVar16 = (VirtualInvokeData *)func_0x025e35b8(__this_01,System_IDisposable_TypeInfo,0);
		LAB_02cbf0e8:
					(*pVVar16.methodPtr)(__this_01,pVVar16.method);
				}
				uVar19 = (ulong)*(uint *)(lVar18 + 0x18);
				uVar22 = uVar22 + 1;
			} while ((long)uVar22 < (long)(int)*(uint *)(lVar18 + 0x18));
		}
		if (this != null) {
			pUVar20 = this.klass;
			uVar6._0_1_ = (pUVar20._2).rank;
			uVar6._1_1_ = (pUVar20._2).minimumAlignment;
			uVar22 = (ulong)uVar6;
			if (uVar22 != 0) {
				piVar23 = &((pUVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == System_IDisposable_TypeInfo) {
						pVVar16 = &(pUVar20.vtable)._0_Equals + *piVar23;
						goto LAB_02cbf3c0;
					}
					uVar22 = uVar22 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar22 != 0);
			}
			pVVar16 = (VirtualInvokeData *)func_0x025e35b8(this,System_IDisposable_TypeInfo,0);
		LAB_02cbf3c0:
			(*pVVar16.methodPtr)(this,pVVar16.method);
		}
		return;
	}

	[CompilerGenerated]
	public static PlaneFlow get_Instance()
	{
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(PlaneFlow value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_PlaneFlow_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField = value;
		pWVar4 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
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

	public static bool get_Busy()
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneFlow_o *pWVar2;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
			bVar1 = pWVar2.travelling != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static float get_ActiveTime()
	{
		Wardraft_CargoPlane_PlaneFlow_c *method_00;
		float fVar1;

		fVar1 = UnityEngine_Time.get_realtimeSinceStartup();
		method_00 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlow.TickActive(fVar1,method_00);
		fVar1 = UnityEngine_Time.get_realtimeSinceStartup();
		return fVar1 - Wardraft_CargoPlane_PlaneFlow.activeExcluded;
	}

	private static void TickActive(float now)
	{
		Wardraft_CargoPlane_PlaneFlow_c *pWVar1;
		Wardraft_CargoPlane_PlaneFlow_StaticFields *pWVar2;
		float fVar3;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
		fVar3 = pWVar2.activeLast;
		pWVar1 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
		if (0.0 <= fVar3) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
				fVar3 = pWVar2.activeLast;
			}
			if ((pWVar2.activePaused != false) || (pWVar1 = Wardraft_CargoPlane_PlaneFlow_TypeInfo, 2.0 < now - fVar3)) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar2 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
				}
				pWVar1 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
				pWVar2.activeExcluded = (now - fVar3) + pWVar2.activeExcluded;
			}
		}
		if ((pWVar1._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar1 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
		}
		pWVar1.static_fields.activeLast = now;
		return;
	}

	private void OnApplicationPause(bool paused)
	{
		Wardraft_CargoPlane_PlaneFlow_c *method_00;
		float now;

		now = UnityEngine_Time.get_realtimeSinceStartup();
		method_00 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlow.TickActive(now,method_00);
		Wardraft_CargoPlane_PlaneFlow.activePaused = paused;
		return;
	}

	[IteratorStateMachine(typeof(PlaneFlow.<WaitForSwitch>d__26))]
	private static IEnumerator WaitForSwitch(Task<bool> task, string what, Action eachFrame)
	{
		Wardraft_CargoPlane_PlaneFlow__WaitForSwitch_d__26_o *this;

		this =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<WaitForSwitch>d__26_TypeInfo);
		Wardraft_CargoPlane_PlaneFlow_<WaitForSwitch>d__26.ctor(this,0);
		if (this != null) {
			this.task = task;
			func_0x026009b8(&this.task,task);
			this.what = what;
			func_0x026009b8(&this.what,what);
			this.eachFrame = eachFrame;
			func_0x026009b8(&this.eachFrame,eachFrame);
			return this;
		}
		ThrowNullReferenceException();
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Object_o *target;
		System_Type_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		long lVar6;
		longlong *plVar7;
		Wardraft_CargoPlane_PlaneFlow_o *x;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[PlaneFlow]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<PlaneFlow>__;
		plVar7 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<PlaneFlow>__ + 0x38);
		if (plVar7 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar7 = *(longlong **)(pMVar1 + 0x38);
			if (plVar7 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar7 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar7;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = System_Type.GetTypeFromHandle(handle);
		uVar4 = FUN_054637c4(target,pSVar3,0);
		lVar6 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
			lVar6 = func_0x025e34b4(lVar6);
		}
		lVar6 = func_0x02600b70(uVar4,lVar6);
		lVar8 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
			lVar8 = func_0x025e34b4(lVar8);
		}
		if ((lVar6 != 0) && (lVar5 = func_0x02600b70(lVar6,lVar8), lVar5 == 0)) {
			ThrowInvalidCastException(lVar6,lVar8);
		}
		return;
	}

	private void Awake()
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		System_Func_bool__o *pSVar6;
		System_Func_bool__o **ppSVar7;
		System_Action_o *__this_00;
		System_Action_object__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Action_string__o *a;
		Wardraft_CargoPlane_PlaneFlow___c_o *pWVar8;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField = this;
		func_0x026009b8(Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields,this);
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_PlaneFlow.PlaneAlarmId,0.0);
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_LocalPlayerLife.SessionSpawnFadeSeconds = 0.6;
		pSVar6 = func_0x02600c80(System_Func<bool>_TypeInfo);
		System_Func<bool>.ctor(pSVar6,this, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<Awake>b__35_0__, 0x0);
		ppSVar7 = &Wardraft_Combat_LocalPlayerLife.KeepPlaceOnSession;
		*ppSVar7 = pSVar6;
		func_0x026009b8(ppSVar7,pSVar6);
		pSVar6 = func_0x02600c80(System_Func<bool>_TypeInfo);
		System_Func<bool>.ctor(pSVar6,this, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<Awake>b__35_1__, 0x0);
		ppSVar7 = &Wardraft_Combat_LocalPlayerLife.SessionSpawnBlocked;
		*ppSVar7 = pSVar6;
		func_0x026009b8(ppSVar7,pSVar6);
		__this_00 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_OnMapChanged__);
		Wardraft_Maps_MapState.add_Changed(__this_00);
		pSVar6 = func_0x02600c80(System_Func<bool>_TypeInfo);
		System_Func<bool>.ctor(pSVar6,this, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<Awake>b__35_2__, 0x0);
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen.AddHold(pSVar6);
		pSVar6 = func_0x02600c80(System_Func<bool>_TypeInfo);
		System_Func<bool>.ctor(pSVar6,this, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<Awake>b__35_3__, 0x0);
		ppSVar7 = &Wardraft_Loading_LoadingScreen.GuardSuppressed;
		*ppSVar7 = pSVar6;
		func_0x026009b8(ppSVar7,pSVar6);
		if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__35_4;
		if (pSVar6 == null) {
			if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
			pSVar6 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar6,pWVar8, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<Awake>b__35_4__, 0x0);
			ppSVar7 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__35_4;
			*ppSVar7 = pSVar6;
			func_0x026009b8(ppSVar7,pSVar6);
		}
		Wardraft_Player_RemoteMovementSound.SilencedHere = pSVar6;
		func_0x026009b8(Wardraft_Player_RemoteMovementSound_TypeInfo.static_fields,pSVar6);
		if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_CargoPlane_PlaneFlow_<>c.__9__35_5;
		if (pSVar6 == null) {
			if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
			pSVar6 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar6,pWVar8, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<Awake>b__35_5__, 0x0);
			ppSVar7 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__35_5;
			*ppSVar7 = pSVar6;
			func_0x026009b8(ppSVar7,pSVar6);
		}
		ppSVar7 = &Wardraft_Voice_VoiceSpeakerSetup.PrivateLobby;
		*ppSVar7 = pSVar6;
		func_0x026009b8(ppSVar7,pSVar6);
		__this_01 = func_0x02600c80(System_Action<string>_TypeInfo);
		System_Action<object>.ctor(__this_01,this, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_OnCodeFull__,null);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		a = Wardraft_CargoPlane_Party.CodeFull;
		do {
			pSVar3 = System_Delegate.Combine(a,__this_01);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<string>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_CargoPlane_Party.CodeFull,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	private void OnCodeFull(string code)
	{
		bool bVar1;
		int iVar2;
		Wardraft_CargoPlane_Destinations_c *pWVar3;
		Wardraft_CargoPlane_Party_c *method_00;
		System_String_o *message;
		MethodInfo *method_01;
		System_Collections_IEnumerator_o *pSVar4;
		ulong uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		Wardraft_Maps_MapDefinition_o *pWVar8;
		float fVar9;

		pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		iVar2 = Wardraft_CargoPlane_Destinations.get_Current(pWVar3);
		if (iVar2 == 3) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.op_Inequality(Wardraft_CargoPlane_Destinations.JoinCode,code);
			if (!bVar1) {
				method_00 = Wardraft_CargoPlane_Party_TypeInfo;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_Party.get_Synced(method_00);
				if (!bVar1) {
					method_04 = 0x0;
					message = System_String.Concat("[Plane] Code '",code,"' is full: CODE FULL, back to your own plane.");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogWarning(message);
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Destinations.LastJoinError = 2;
					fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
					Wardraft_CargoPlane_Destinations.LastJoinErrorTime = fVar9;
					Wardraft_CargoPlane_Destinations.LeaveParty(method_01);
					if (this.travelling != false) {
						pSVar4 = Wardraft_CargoPlane_PlaneFlow.HomeWhenFree(this,method_02);
		UnityEngine_MonoBehaviour__StartCoroutine:
						if (pSVar4 == null) {
							func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
							uVar6 = func_0x02600c80();
							uVar7 = func_0x02600a20(&"routine is null");
							FUN_04b526d4(uVar6,uVar7,0);
						}
						else {
							if (pcRam0000000005e1aed0 == (code *)0x0) {
								pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
							}
							uVar5 = (*pcRam0000000005e1aed0)(this);
							if ((uVar5 & 1) != 0) {
								if (pcRam0000000005e1aee0 == (code *)0x0) {
									pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
								}
								(*pcRam0000000005e1aee0)(this,pSVar4);
								return;
							}
							func_0x02600a20(&System_ArgumentException_TypeInfo);
							uVar6 = func_0x02600c80();
							uVar7 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
							FUN_04aa56bc(uVar6,uVar7,0);
						}
						uVar7 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
						FUN_02600b5c(uVar6,uVar7);
					}
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					method_03 = 0x0;
					bVar1 = UnityEngine_Object.op_Equality(this,null);
					if (!bVar1) {
						if (this == null) {
		LAB_02cc02d4:
							ThrowNullReferenceException();
						}
						if (this.travelling == false) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (Wardraft_CargoPlane_Destinations.Switcher != null) {
								pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo;
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									pWVar3 = func_0x02600b6c();
								}
								iVar2 = Wardraft_CargoPlane_Destinations.get_Current(pWVar3);
								if (iVar2 == 0) {
									return;
								}
							}
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (Wardraft_CargoPlane_Destinations.Switcher != null) {
								pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo;
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									pWVar3 = func_0x02600b6c();
								}
								bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar3);
								if (bVar1) {
									if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar8 = Wardraft_Maps_MapState._Current_k__BackingField;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									method_03 = 0x0;
									bVar1 = UnityEngine_Object.op_Inequality(pWVar8,null);
									if (bVar1) {
										pWVar8 = Wardraft_Maps_MapState._Current_k__BackingField;
										if (pWVar8 == null) goto LAB_02cc02d4;
										if ((pWVar8.noDamage != false) && (this.waitingForPlace == false)) {
											pSVar4 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(this,0,false,method_04);
											goto UnityEngine_MonoBehaviour__StartCoroutine;
										}
									}
								}
							}
							pSVar4 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(this,0,method_03);
							goto UnityEngine_MonoBehaviour__StartCoroutine;
						}
					}
					return;
				}
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(PlaneFlow.<HomeWhenFree>d__37))]
	private IEnumerator HomeWhenFree()
	{
		Wardraft_CargoPlane_PlaneFlow__HomeWhenFree_d__37_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<HomeWhenFree>d__37_TypeInfo,method);
		Wardraft_CargoPlane_PlaneFlow_<HomeWhenFree>d__37.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	public static string LineFor(Destination dest)
	{
		System_String_o *pSVar1;
		bool bVar2;
		int iVar3;
		System_String_o *pSVar4;
		Wardraft_CargoPlane_Destinations_c *pWVar5;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		System_String_o **ppSVar7;
		System_String_o *pSVar8;
		System_String_o *pSVar9;

		if (dest == 4) {
		LAB_02cc0404:
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			}
			bVar2 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.PubTarget);
			if (bVar2) {
				ppSVar7 = &"DEPLOYING TO DEATHMATCH";
				if (dest != 4) {
					ppSVar7 = &"DEPLOYING TO DRAFT ZONE";
				}
				pSVar8 = *ppSVar7;
				pSVar4 = Wardraft_Maps_MapNames.get_Match();
				pSVar1 = "  -  ";
				pSVar6 = "  -  ";
				pSVar9 = pSVar4;
				if (((((pSVar8 != null) && (pSVar6 = "  -  ", pSVar8._stringLength != 0)) && (pSVar6 = pSVar8, "  -  " != null)) && (("  -  "._stringLength != 0 && (pSVar9 = "  -  ", pSVar4 != null)))) && (pSVar4._stringLength != 0)) {
					pSVar6 =  func_0x026167fc("  -  "._stringLength + pSVar8._stringLength + pSVar4._stringLength,"  -  ",pSVar4,0);
					FUN_049b0c54(pSVar6,0,pSVar8);
					FUN_049b0c54(pSVar6,pSVar8._stringLength,pSVar1);
					FUN_049b0c54(pSVar6,pSVar1._stringLength + pSVar8._stringLength,pSVar4);
					return pSVar6;
				}
		System_String__Concat:
				if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
					bVar2 = true;
				}
				else {
					bVar2 = false;
				}
				if ((pSVar9 == null) || (pSVar9._stringLength == 0)) {
					pSVar9 = pSVar6;
					if (bVar2) {
						pSVar9 = string.Empty;
					}
				}
				else if (!bVar2) {
					iVar3 = pSVar6._stringLength;
					pSVar4 = func_0x026167fc(pSVar9._stringLength + iVar3);
					FUN_049b0c54(pSVar4,0,pSVar6);
					FUN_049b0c54(pSVar4,iVar3,pSVar9);
					pSVar9 = pSVar4;
				}
				return pSVar9;
			}
			ppSVar7 = &"JOINING PUBLIC MATCH";
		}
		else {
			if (dest == 3) {
				pWVar5 = Wardraft_CargoPlane_Destinations_TypeInfo;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					pWVar5 =  func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
				}
				iVar3 = Wardraft_CargoPlane_Destinations.get_Current(pWVar5);
				if ((iVar3 != 4) && (iVar3 != 2)) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.JoinCode);
					if (bVar2) {
						ppSVar7 = &"JOINING CODE";
						goto LAB_02cc0504;
					}
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar6 = Wardraft_CargoPlane_Destinations.JoinCode;
					pSVar9 = System_String.ToUpperInvariant(pSVar6);
					pSVar4 = 0x0;
					pSVar6 = "JOINING CODE ";
					goto System_String__Concat;
				}
			}
			else {
				if (dest == 2) goto LAB_02cc0404;
				pWVar5 = Wardraft_CargoPlane_Destinations_TypeInfo;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					pWVar5 =  func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
				}
				iVar3 = Wardraft_CargoPlane_Destinations.get_Current(pWVar5);
				if ((iVar3 != 4) && (iVar3 != 2)) {
					pWVar5 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar5 = func_0x02600b6c();
					}
					iVar3 = Wardraft_CargoPlane_Destinations.get_Current(pWVar5);
					if (iVar3 == 3) {
						ppSVar7 = &"LEAVING CODE";
					}
					else {
						ppSVar7 = &"BOARDING THE PLANE";
					}
					goto LAB_02cc0504;
				}
			}
			ppSVar7 = &"RETURNING TO THE PLANE";
		}
		LAB_02cc0504:
		return *ppSVar7;
	}

	[IteratorStateMachine(typeof(PlaneFlow.<SeamlessRoutine>d__42))]
	private IEnumerator SeamlessRoutine(Destination dest, bool hint = True)
	{
		Wardraft_CargoPlane_PlaneFlow__SeamlessRoutine_d__42_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<SeamlessRoutine>d__42_TypeInfo);
		Wardraft_CargoPlane_PlaneFlow_<SeamlessRoutine>d__42.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.dest = dest;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	public static void TravelBackToPlane()
	{
		bool bVar1;
		int iVar2;
		int dest;
		System_Collections_IEnumerator_o *pSVar3;
		Wardraft_CargoPlane_Destinations_c *pWVar4;
		ulong uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_PlaneFlow_o *this;
		Wardraft_Maps_MapDefinition_o *pWVar8;

		pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		dest = Wardraft_CargoPlane_Destinations.ReturnDestination(pWVar4);
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo);
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (bVar1) {
			return;
		}
		if (this == null) {
		LAB_02cc02d4:
			ThrowNullReferenceException();
		}
		if (this.travelling != false) {
			return;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Destinations.Switcher != null) {
			pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current(pWVar4);
			if ((dest != 3) && (iVar2 == dest)) {
				return;
			}
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Destinations.Switcher != null) {
			pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar4);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((dest != 2) && (dest != 4)) {
					pWVar8 = Wardraft_Maps_MapState._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pWVar8,null);
					if (bVar1) {
						pWVar8 = Wardraft_Maps_MapState._Current_k__BackingField;
						if (pWVar8 == null) goto LAB_02cc02d4;
						if ((pWVar8.noDamage != false) && (this.waitingForPlace == false)) {
							pSVar3 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(this,dest,false,in_x3);
							goto LAB_02cc02a4;
						}
					}
				}
			}
		}
		pSVar3 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(this,dest,method_00);
		LAB_02cc02a4:
		if (pSVar3 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar6,uVar7,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar5 = (*pcRam0000000005e1aed0)(this);
			if ((uVar5 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar3);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar6,uVar7,0);
		}
		uVar7 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar6,uVar7);
	}

	public static void GoOnlineHome()
	{
		bool bVar1;
		Wardraft_CargoPlane_Destinations_c *method_00;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_PlaneFlow_o *this;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		Wardraft_CargoPlane_Destinations.ForceOffline = false;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar1) {
			if (this.travelling == false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(method_00);
					if (bVar1) {
						pSVar2 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(this,0,false,in_x3);
						if (pSVar2 == null) {
							func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
							uVar4 = func_0x02600c80();
							uVar5 = func_0x02600a20(&"routine is null");
							FUN_04b526d4(uVar4,uVar5,0);
						}
						else {
							if (pcRam0000000005e1aed0 == (code *)0x0) {
								pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
							}
							uVar3 = (*pcRam0000000005e1aed0)(this);
							if ((uVar3 & 1) != 0) {
								if (pcRam0000000005e1aee0 == (code *)0x0) {
									pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
								}
								(*pcRam0000000005e1aee0)(this,pSVar2);
								return;
							}
							func_0x02600a20(&System_ArgumentException_TypeInfo);
							uVar4 = func_0x02600c80();
							uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
							FUN_04aa56bc(uVar4,uVar5,0);
						}
						uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
						FUN_02600b5c(uVar4,uVar5);
					}
				}
			}
		}
		return;
	}

	public static void GoOfflineHome()
	{
		bool bVar1;
		Wardraft_CargoPlane_Destinations_c *pWVar2;
		MethodInfo *method_00;
		System_Collections_IEnumerator_o *pSVar3;
		ulong uVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_PlaneFlow_o *this;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar1) {
			if (this.travelling == false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar2 = func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar2);
					if (bVar1) {
						pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo;
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							pWVar2 = func_0x02600b6c();
						}
						Wardraft_CargoPlane_Destinations.LeaveParty(pWVar2);
						Wardraft_CargoPlane_Destinations.ForceOffline = true;
						Wardraft_CargoPlane_Destinations.ClearPubTarget(method_00);
						pSVar3 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(this,0,false,in_x3);
						if (pSVar3 == null) {
							func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
							uVar5 = func_0x02600c80();
							uVar6 = func_0x02600a20(&"routine is null");
							FUN_04b526d4(uVar5,uVar6,0);
						}
						else {
							if (pcRam0000000005e1aed0 == (code *)0x0) {
								pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
							}
							uVar4 = (*pcRam0000000005e1aed0)(this);
							if ((uVar4 & 1) != 0) {
								if (pcRam0000000005e1aee0 == (code *)0x0) {
									pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
								}
								(*pcRam0000000005e1aee0)(this,pSVar3);
								return;
							}
							func_0x02600a20(&System_ArgumentException_TypeInfo);
							uVar5 = func_0x02600c80();
							uVar6 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
							FUN_04aa56bc(uVar5,uVar6,0);
						}
						uVar6 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
						FUN_02600b5c(uVar5,uVar6);
					}
				}
			}
		}
		return;
	}

	public static bool get_Jumping()
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneFlow_o *pWVar2;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
			bVar1 = pWVar2.jumping != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static void Jump(PartyMode mode)
	{
		UnityEngine_Vector3_o velocity;
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		Wardraft_CargoPlane_PlaneFlow_o *this;

		velocity = UnityEngine_Vector3.zeroVector;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_01;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar1) {
			if (((this.travelling == false) && (mode != 0)) && (this.jumping == false)) {
				pSVar2 = Wardraft_CargoPlane_PlaneFlow.JumpRoutine(this,mode,velocity,method_00);
				if (pSVar2 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar4,uVar5,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar3 = (*pcRam0000000005e1aed0)(this);
					if ((uVar3 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(this,pSVar2);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar4,uVar5,0);
				}
				uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		return;
	}

	public static void Jump(PartyMode mode, Vector3 velocity)
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		Wardraft_CargoPlane_PlaneFlow_o *this;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			method = extraout_x1_02;
		}
		this = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar1) {
			if (((this.travelling == false) && (mode != 0)) && (this.jumping == false)) {
				pSVar2 = Wardraft_CargoPlane_PlaneFlow.JumpRoutine(this,mode,velocity,method_00);
				if (pSVar2 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar4,uVar5,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar3 = (*pcRam0000000005e1aed0)(this);
					if ((uVar3 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(this,pSVar2);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar4,uVar5,0);
				}
				uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(PlaneFlow.<JumpRoutine>d__58))]
	private IEnumerator JumpRoutine(PartyMode mode, Vector3 velocity)
	{
		Wardraft_CargoPlane_PlaneFlow__JumpRoutine_d__58_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<JumpRoutine>d__58_TypeInfo);
		Wardraft_CargoPlane_PlaneFlow_<JumpRoutine>d__58.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.mode = mode;
			(__this_00.velocity).x = velocity.x;
			(__this_00.velocity).y = velocity.y;
			(__this_00.velocity).z = velocity.z;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void OnMapChanged()
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneFlow_c *method_00;
		MethodInfo *extraout_x1;
		int iVar2;
		Wardraft_Maps_MapDefinition_o *pWVar3;
		Wardraft_Combat_LocalPlayerLife_o *x;

		pWVar3 = Wardraft_Maps_MapState._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = Wardraft_Maps_MapState._Current_k__BackingField;
			if (pWVar3 == null) goto LAB_02cc0e14;
			if (pWVar3.noDamage != false) {
				method_00 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneFlow.ResetScreenEffects(method_00);
			}
		}
		if (this.waitingForPlace != false) {
			pWVar3 = Wardraft_Maps_MapState._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (!bVar1) {
				pWVar3 = Wardraft_Maps_MapState._Current_k__BackingField;
				if (pWVar3 == null) {
		LAB_02cc0e14:
					ThrowNullReferenceException();
				}
				if (pWVar3.noDamage != false) {
					if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					x = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar1) {
						if (x == null) goto LAB_02cc0e14;
						iVar2 = x._Respawns_k__BackingField;
					}
					else {
						iVar2 = 0;
					}
					this.respawnsAtWait = iVar2;
				}
			}
		}
		return;
	}

	private void Start()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		System_Object_array *pSVar3;
		Wardraft_CargoPlane_Destinations_c *method_00;
		Wardraft_Combat_ScreenFx_o *__this_01;
		MethodInfo *extraout_x1;
		int iVar4;
		Wardraft_Combat_LocalPlayerLife_o *x;
		uint uVar5;
		float fVar6;

		method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane(method_00);
		if (!bVar2) {
			return;
		}
		this.waitingForPlace = true;
		fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
		this.waitStartedAt = fVar6;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen.Begin(null);
		this.planeRunningSince = -1.0;
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (x == null) goto LAB_02cc12d8;
			iVar4 = x._Respawns_k__BackingField;
		}
		else {
			iVar4 = 0;
		}
		this.respawnsAtWait = iVar4;
		this.outsideWarned = false;
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Combat_ScreenFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar2) {
			if (__this_01 == null) {
		LAB_02cc12d8:
				ThrowNullReferenceException();
			}
			Wardraft_Combat_ScreenFx.SetFadeInstant(__this_01,1.0);
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_ScreenFx.ResetAll();
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_PlaneFlow.PlaneAlarmId,0.0);
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (__this_00 != null) {
			Wardraft_Combat_CombatNetwork.ClearMatchState(__this_00);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<KillNotice>__);
		if (pSVar3 != null) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar5 = 0;
				do {
					if (uVar1 <= uVar5) goto LAB_02cc1014;
					if (pSVar3[(int)uVar5] == null) goto LAB_02cc1010;
					Wardraft_Combat_KillNotice.HideNow(pSVar3[(int)uVar5]);
					uVar1 = (uint)pSVar3.Length;
					uVar5 = uVar5 + 1;
				} while ((int)uVar5 < (int)uVar1);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<KillFeed>__);
			if (pSVar3 != null) {
				uVar1 = (uint)pSVar3.Length;
				if (0 < (int)uVar1) {
					uVar5 = 0;
					do {
						if (uVar1 <= uVar5) {
		LAB_02cc1014:
							ThrowIndexOutOfRangeException();
						}
						if (pSVar3[(int)uVar5] == null) goto LAB_02cc1010;
						Wardraft_Match_KillFeed.Clear(pSVar3[(int)uVar5]);
						uVar1 = (uint)pSVar3.Length;
						uVar5 = uVar5 + 1;
					} while ((int)uVar5 < (int)uVar1);
				}
				return;
			}
		}
		LAB_02cc1010:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Action_o *__this_00;
		Wardraft_CargoPlane_PlaneFlow_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_PlaneFlow_o *x;

		__this_00 = func_0x02600c80(System_Action_TypeInfo,method);
		System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_OnMapChanged__);
		Wardraft_Maps_MapState.remove_Changed(__this_00);
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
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

	public static bool MergeTrip(Destination dest)
	{
		bool bVar1;
		int iVar2;
		Wardraft_CargoPlane_Destinations_c *method_00;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		Wardraft_CargoPlane_PlaneFlow_o *this;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			method = extraout_x1_02;
		}
		this = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar1) {
			if ((this.travelling == false) && (this.jumping == false)) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((dest == 4) || (dest == 2)) {
						method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						iVar2 = Wardraft_CargoPlane_Destinations.get_Current(method_00);
						if (iVar2 == dest) {
							routine = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(this,dest,method_01);
							UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public static void Travel(Destination dest)
	{
		bool bVar1;
		int iVar2;
		Wardraft_CargoPlane_Destinations_c *pWVar3;
		System_Collections_IEnumerator_o *pSVar4;
		ulong uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_PlaneFlow_o *this;
		Wardraft_Maps_MapDefinition_o *pWVar8;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			method = extraout_x1_02;
		}
		this = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (bVar1) {
			return;
		}
		if (this == null) {
		LAB_02cc02d4:
			ThrowNullReferenceException();
		}
		if (this.travelling != false) {
			return;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Destinations.Switcher != null) {
			pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current(pWVar3);
			if ((dest != 3) && (iVar2 == dest)) {
				return;
			}
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Destinations.Switcher != null) {
			pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar3);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((dest != 2) && (dest != 4)) {
					pWVar8 = Wardraft_Maps_MapState._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pWVar8,null);
					if (bVar1) {
						pWVar8 = Wardraft_Maps_MapState._Current_k__BackingField;
						if (pWVar8 == null) goto LAB_02cc02d4;
						if ((pWVar8.noDamage != false) && (this.waitingForPlace == false)) {
							pSVar4 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(this,dest,false,in_x3);
							goto LAB_02cc02a4;
						}
					}
				}
			}
		}
		pSVar4 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(this,dest,method_00);
		LAB_02cc02a4:
		if (pSVar4 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar6,uVar7,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar5 = (*pcRam0000000005e1aed0)(this);
			if ((uVar5 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar4);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar6,uVar7,0);
		}
		uVar7 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar6,uVar7);
	}

	[IteratorStateMachine(typeof(PlaneFlow.<TravelRoutine>d__64))]
	private IEnumerator TravelRoutine(Destination dest)
	{
		Wardraft_CargoPlane_PlaneFlow__TravelRoutine_d__64_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<TravelRoutine>d__64_TypeInfo);
		Wardraft_CargoPlane_PlaneFlow_<TravelRoutine>d__64.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.dest = dest;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private static void Step(string what, Action a)
	{
		if (a != null) {
			(*(code *)a.invoke_impl)(a.method_code,a.method);
			return;
		}
		ThrowNullReferenceException();
	}

	private static void StripLocal()
	{
		uint uVar1;
		byte bVar2;
		Il2CppObject *pIVar3;
		bool bVar4;
		int iVar5;
		System_Collections_Generic_List_HandGrabber__o *this;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar6;
		System_Collections_Generic_List_object__o *__this_00;
		System_Object_array *pSVar7;
		System_Collections_Generic_List_Grabbable__o *__this_01;
		Wardraft_Weapons_GrenadeBelt_o *__this_02;
		Wardraft_Network_Items_ItemNetwork_o *__this_03;
		UnityEngine_Object_o *x;
		uint uVar8;
		System_Collections_Generic_List_Enumerator_T__o SStack_b8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		__this_03 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Interaction_HandGrabber.All;
		if (this != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,this,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			SStack_80._index = SStack_b8._index;
			SStack_80._version = SStack_b8._version;
			SStack_80._list = SStack_b8._list;
			SStack_80._current = SStack_b8._current;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), pIVar3 = SStack_80._current, bVar4) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pIVar3,null);
				if (!bVar4) {
					x = *(UnityEngine_Object_o **)((long)pIVar3 + 0x38);
					pWVar6 = 0x0;
					if (x != null) {
						bVar2 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
						if ((bVar2 <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_Component_TypeInfo)) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar4) {
								pWVar6 =  UnityEngine_Component.GetComponentInParent<object>(x,  Method_UnityEngine_Component_GetComponentInParent<NetworkedGrabbable>__);
								goto LAB_02cc1b50;
							}
						}
						pWVar6 = 0x0;
					}
		LAB_02cc1b50:
					Wardraft_Interaction_HandGrabber.DropHeld(pIVar3);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pWVar6,null);
					if ((((__this_03 != null) && (bVar4)) && (bVar4 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_03,pWVar6), bVar4)) && (iVar5 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(__this_03,pWVar6), iVar5 != 0x385)) {
						Wardraft_Network_Items_ItemNetwork.Despawn(__this_03,pWVar6);
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
			if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 =  Wardraft_Holster_GunSlots.Local;
			if ((__this_00 != null) && (pSVar7 = System_Collections_Generic_List<object>.ToArray(__this_00,  Method_System_Collections_Generic_List<GunSlots>_ToArray__), pSVar7 != null)) {
				uVar1 = (uint)pSVar7.Length;
				if (0 < (int)uVar1) {
					uVar8 = 0;
					do {
						if ((pSVar7[(int)uVar8] == null) || (__this_01 = Wardraft_Holster_GunSlots.DropAll(pSVar7[(int)uVar8]), __this_01 == null)) goto LAB_02cc1e10;
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,__this_01,  Method_System_Collections_Generic_List<Grabbable>_GetEnumerator__);
						SStack_a0._index = SStack_b8._index;
						SStack_a0._version = SStack_b8._version;
						SStack_a0._list = SStack_b8._list;
						SStack_a0._current = SStack_b8._current;
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<Grabbable>_MoveNext__), pIVar3 = SStack_a0._current, bVar4) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pIVar3,null);
							if (bVar4) {
								pWVar6 =  UnityEngine_Component.GetComponent<object>(pIVar3,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
							}
							else {
								pWVar6 = 0x0;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pWVar6,null);
							if (((__this_03 != null) && (bVar4)) && (bVar4 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_03,pWVar6), bVar4)) {
								Wardraft_Network_Items_ItemNetwork.Despawn(__this_03,pWVar6);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<Grabbable>_Dispose__);
						uVar1 = (uint)pSVar7.Length;
						uVar8 = uVar8 + 1;
					} while ((int)uVar8 < (int)uVar1);
				}
				if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_02 = Wardraft_Weapons_GrenadeBelt.get_Main();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(__this_02,null);
				if (bVar4) {
					if (__this_02 == null) goto LAB_02cc1e10;
					Wardraft_Weapons_GrenadeBelt.Refill(__this_02);
				}
				if (__this_03 != null) {
					Wardraft_Network_Items_ItemNetwork.FlushSpawns(__this_03);
				}
				return;
			}
		}
		LAB_02cc1e10:
		ThrowNullReferenceException();
	}

	private void BeginWait()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		System_Object_array *pSVar3;
		Wardraft_Combat_ScreenFx_o *__this_01;
		int iVar4;
		Wardraft_Combat_LocalPlayerLife_o *x;
		uint uVar5;
		float fVar6;

		this.waitingForPlace = true;
		fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
		this.waitStartedAt = fVar6;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen.Begin(null);
		this.planeRunningSince = -1.0;
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (x == null) goto LAB_02cc12d8;
			iVar4 = x._Respawns_k__BackingField;
		}
		else {
			iVar4 = 0;
		}
		this.respawnsAtWait = iVar4;
		this.outsideWarned = false;
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Combat_ScreenFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar2) {
			if (__this_01 == null) {
		LAB_02cc12d8:
				ThrowNullReferenceException();
			}
			Wardraft_Combat_ScreenFx.SetFadeInstant(__this_01,1.0);
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_ScreenFx.ResetAll();
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_PlaneFlow.PlaneAlarmId,0.0);
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (__this_00 != null) {
			Wardraft_Combat_CombatNetwork.ClearMatchState(__this_00);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<KillNotice>__);
		if (pSVar3 != null) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar5 = 0;
				do {
					if (uVar1 <= uVar5) goto LAB_02cc1014;
					if (pSVar3[(int)uVar5] == null) goto LAB_02cc1010;
					Wardraft_Combat_KillNotice.HideNow(pSVar3[(int)uVar5]);
					uVar1 = (uint)pSVar3.Length;
					uVar5 = uVar5 + 1;
				} while ((int)uVar5 < (int)uVar1);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<KillFeed>__);
			if (pSVar3 != null) {
				uVar1 = (uint)pSVar3.Length;
				if (0 < (int)uVar1) {
					uVar5 = 0;
					do {
						if (uVar1 <= uVar5) {
		LAB_02cc1014:
							ThrowIndexOutOfRangeException();
						}
						if (pSVar3[(int)uVar5] == null) goto LAB_02cc1010;
						Wardraft_Match_KillFeed.Clear(pSVar3[(int)uVar5]);
						uVar1 = (uint)pSVar3.Length;
						uVar5 = uVar5 + 1;
					} while ((int)uVar5 < (int)uVar1);
				}
				return;
			}
		}
		LAB_02cc1010:
		ThrowNullReferenceException();
	}

	private static void ResetScreenEffects()
	{
		uint uVar1;
		Wardraft_Combat_CombatNetwork_o *this;
		System_Object_array *pSVar2;
		uint uVar3;

		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_ScreenFx.ResetAll();
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_PlaneFlow.PlaneAlarmId,0.0);
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (this != null) {
			Wardraft_Combat_CombatNetwork.ClearMatchState(this);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<KillNotice>__);
		if (pSVar2 != null) {
			uVar1 = (uint)pSVar2.Length;
			if (0 < (int)uVar1) {
				uVar3 = 0;
				do {
					if (uVar1 <= uVar3) goto LAB_02cc1014;
					if (pSVar2[(int)uVar3] == null) goto LAB_02cc1010;
					Wardraft_Combat_KillNotice.HideNow(pSVar2[(int)uVar3]);
					uVar1 = (uint)pSVar2.Length;
					uVar3 = uVar3 + 1;
				} while ((int)uVar3 < (int)uVar1);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<KillFeed>__);
			if (pSVar2 != null) {
				uVar1 = (uint)pSVar2.Length;
				if (0 < (int)uVar1) {
					uVar3 = 0;
					do {
						if (uVar1 <= uVar3) {
		LAB_02cc1014:
							ThrowIndexOutOfRangeException();
						}
						if (pSVar2[(int)uVar3] == null) goto LAB_02cc1010;
						Wardraft_Match_KillFeed.Clear(pSVar2[(int)uVar3]);
						uVar1 = (uint)pSVar2.Length;
						uVar3 = uVar3 + 1;
					} while ((int)uVar3 < (int)uVar1);
				}
				return;
			}
		}
		LAB_02cc1010:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_OnlineRetries()
	{
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneFlow._OnlineRetries_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_OnlineRetries(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneFlow._OnlineRetries_k__BackingField = value;
		return;
	}

	private void TryBackOnline()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		byte bVar3;
		bool bVar4;
		int iVar5;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		Wardraft_CargoPlane_Destinations_c *pWVar6;
		System_Object_array *args;
		System_String_o *pSVar7;
		long lVar8;
		Il2CppObject *pIVar9;
		System_String_o *pSVar10;
		System_Collections_IEnumerator_o *routine;
		undefined8 uVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar12;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar13;
		int iVar14;
		Wardraft_CargoPlane_RampDoor_o *__this_00;
		Wardraft_CargoPlane_PlaneParty_o *__this_01;
		float fVar15;
		float fVar16;
		undefined4 uStack_48;
		int iStack_44;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		if (Wardraft_CargoPlane_Destinations.NetFallbackOffline == false) {
			this.retryStep = 0;
			this.fallbackSeen = false;
			this.gateRetry = false;
		}
		else {
			if (this.fallbackSeen == false) {
				this.fallbackSeen = true;
				this.retryStep = 0;
				fVar15 = UnityEngine_Time.get_realtimeSinceStartup();
				this.nextOnlineTry = fVar15 + 10.0;
			}
			if (2 < this.retryStep) {
				return;
			}
			if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Backend_OnlineGate.get_Allowed();
			if (!bVar2) {
				return;
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar2) {
				if (__this_00 == null) goto LAB_02cc2770;
				if (__this_00.open != false) {
					return;
				}
				bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(__this_00);
				if (bVar2) {
					return;
				}
			}
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
			method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				method_00 =  func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			iVar5 = Wardraft_CargoPlane_Destinations.get_Current(method_00);
			if (iVar5 != 3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (bVar2) {
					if (__this_01 == null) goto LAB_02cc2770;
					bVar3 = Wardraft_CargoPlane_PlaneParty.get_Mode(__this_01);
					if (bVar3 != 0) {
						return;
					}
				}
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField == 0) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar13 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				if (pWVar13.Connecting == false) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar13 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					}
					if (((pWVar13.ForceOffline == false) && (this.travelling == false)) && (this.jumping == false)) {
						if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Application.get_isEditor();
						if (bVar2) {
							if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (Wardraft_CargoPlane_PlaneFlow.AutoOnlineInEditor == false)
							{
								return;
							}
						}
						pWVar6 = Wardraft_CargoPlane_Destinations_TypeInfo;
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							pWVar6 = func_0x02600b6c();
						}
						iVar5 = Wardraft_CargoPlane_Destinations.get_Current(pWVar6);
						if (iVar5 == 3) {
							pMVar12 = extraout_x1_00;
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar12 = extraout_x1_01;
							}
							bVar2 = Wardraft_CargoPlane_Destinations.IsValidCode(Wardraft_CargoPlane_Destinations.JoinCode, pMVar12);
						}
						else {
							bVar2 = false;
						}
						pWVar6 = Wardraft_CargoPlane_Destinations_TypeInfo;
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							pWVar6 = func_0x02600b6c();
						}
						bVar4 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar6);
						if (bVar4) {
							pWVar6 = Wardraft_CargoPlane_Destinations_TypeInfo;
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								pWVar6 = func_0x02600b6c();
							}
							iVar5 = Wardraft_CargoPlane_Destinations.get_Current(pWVar6);
							if ((iVar5 == 0) || (bVar2 != false)) {
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (Wardraft_CargoPlane_Destinations.Switcher != null) {
									if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = Wardraft_Loading_LoadingScreen.get_Active();
									if ((!bVar4) && (fVar15 = UnityEngine_Time.get_realtimeSinceStartup(), this.nextOnlineTry <= fVar15)) {
										if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar5 = UnityEngine_Application.get_internetReachability();
										fVar15 = UnityEngine_Time.get_realtimeSinceStartup();
										if (iVar5 != 0) {
											iVar14 = this.retryStep;
											iVar5 = iVar14 + 1;
											if (3 < iVar14) {
												iVar14 = 4;
											}
											this.retryStep = iVar5;
											fVar16 = (float)func_0x05699c70(0x3f800000,iVar14);
											fVar16 = fVar16 * 20.0;
											if (180.0 < fVar16) {
												fVar16 = 180.0;
											}
											this.nextOnlineTry = fVar15 + fVar16;
											if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											iVar5 = Wardraft_CargoPlane_PlaneFlow. _OnlineRetries_k__BackingField;
											if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_CargoPlane_PlaneFlow. _OnlineRetries_k__BackingField = iVar5 + 1;
											iVar5 = 0;
											if (bVar2 != false) {
												iVar5 = 3;
											}
											args = func_0x02600adc(object___TypeInfo,4);
											pSVar10 = "[Plane] Offline {0} ({1}): trying to go back online (try {2}/{3}).";
											pSVar7 = "plane";
											if (bVar2 != false) {
												if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar7 = System_String.Concat("code plane '", Wardraft_CargoPlane_Destinations. JoinCode,"'");
											}
											if (args == null) {
		LAB_02cc2770:
												ThrowNullReferenceException();
											}
											if ((pSVar7 != null) && (lVar8 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) {
		LAB_02cc2778:
												uVar11 = func_0x02600cac();
												FUN_02600b5c(uVar11,0);
											}
											if ((int)args.Length != 0) {
												args[0] = pSVar7;
												func_0x026009b8(args.m_Items,pSVar7);
												ppSVar1 = &"network was unreachable";
												if (this.gateRetry != false) {
													ppSVar1 = &"the online gate just opened";
												}
												pSVar7 = *ppSVar1;
												if ((pSVar7 != null) && (lVar8 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02cc2778;
												if (1 < (uint)args.Length) {
													args[1] = pSVar7;
													func_0x026009b8(args.m_Items + 1,pSVar7);
													iStack_44 = this.retryStep;
													pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_44);
													if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02cc2778;
													if (2 < (uint)args.Length) {
														args[2] = pIVar9;
														func_0x026009b8(args.m_Items + 2,pIVar9);
														uStack_48 = 3;
														pIVar9 = func_0x02600b74(int_TypeInfo,&uStack_48);
														if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02cc2778;
														if (3 < (uint)args.Length) {
															args[3] = pIVar9;
															func_0x026009b8(args.m_Items + 3,pIVar9);
															pMVar12 = 0x0;
															pSVar10 = System_String.Format(pSVar10,args);
															if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(UnityEngine_Debug_TypeInfo);
															}
															UnityEngine_Debug.Log(pSVar10);
															this.gateRetry = false;
															routine = Wardraft_CargoPlane_PlaneFlow.QuietOnlineTry(this,iVar5,pMVar12);
															UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
															return;
														}
													}
												}
											}
											ThrowIndexOutOfRangeException();
										}
										this.nextOnlineTry = fVar15 + 5.0;
									}
								}
							}
						}
					}
				}
			}
		}
		return;
	}

	private static void HookGate()
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o **ppSVar4;
		Wardraft_CargoPlane_PlaneFlow_StaticFields *pWVar5;
		System_Action_o *this;
		System_Action_o *a;
		Wardraft_CargoPlane_PlaneFlow___c_o *object;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
		if (pWVar5.gateHooked != false) {
			return;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar5 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
		}
		pWVar5.gateHooked = true;
		if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_CargoPlane_PlaneFlow_<>c.__9__82_0;
		if (this == null) {
			if ((Wardraft_CargoPlane_PlaneFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_CargoPlane_PlaneFlow_<>c.__9;
			this = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(this,object, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c_<HookGate>b__82_0__);
			ppSVar4 = &Wardraft_CargoPlane_PlaneFlow_<>c.__9__82_0;
			*ppSVar4 = this;
			func_0x026009b8(ppSVar4,this);
		}
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		a = Wardraft_Backend_OnlineGate.Opened;
		do {
			pSVar2 = System_Delegate.Combine(a,this);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Backend_OnlineGate.Opened,pSVar2,a);
			bVar1 = a != pSVar3;
			a = pSVar3;
		} while (bVar1);
		return;
	}

	[IteratorStateMachine(typeof(PlaneFlow.<QuietOnlineTry>d__84))]
	private IEnumerator QuietOnlineTry(Destination target)
	{
		Wardraft_CargoPlane_PlaneFlow__QuietOnlineTry_d__84_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<QuietOnlineTry>d__84_TypeInfo);
		Wardraft_CargoPlane_PlaneFlow_<QuietOnlineTry>d__84.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.target = target;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		bool bVar2;
		Wardraft_CargoPlane_PlaneFlow___c__DisplayClass85_0_o *__this_00;
		Wardraft_CargoPlane_PlaneFlow_c *pWVar3;
		MethodInfo *method_00;
		Wardraft_Combat_LocalPlayerLife_c *method_01;
		UnityEngine_Transform_o *__this_01;
		System_String_o *str1;
		System_String_o *pSVar4;
		System_Collections_Generic_List_Vector3__o *__this_02;
		Wardraft_Combat_SpawnPoint_o *x;
		System_Action_o *__this_03;
		Wardraft_Combat_ScreenFx_o *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_00;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_01;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_02;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *in_x2;
		MethodInfo *method_04;
		Wardraft_Maps_MapState_StaticFields *pWVar6;
		Wardraft_Combat_LocalPlayerLife_o *__this_04;
		GorillaLocomotion_Player_o **ppGVar7;
		GorillaLocomotion_Player_o *pGVar8;
		byte bVar9;
		Wardraft_Maps_MapDefinition_o *pWVar10;
		char cVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		undefined8 uStack_80;
		float fStack_78;

		fStack_78 = 0.0;
		uStack_80 = 0;
		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass85_0_TypeInfo,method);
		Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass85_0.ctor(__this_00);
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		pWVar3 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlow.TickActive(fVar12,pWVar3);
		Wardraft_CargoPlane_PlaneFlow.HookGate(method_00);
		Wardraft_CargoPlane_PlaneFlow.TickApps(this,method_02);
		Wardraft_CargoPlane_PlaneFlow.TryBackOnline(this,method_03);
		if (this.waitingForPlace == false) {
			return;
		}
		if (__this_00 == null) goto LAB_02cc3340;
		ppGVar7 = &__this_00.loco;
		*ppGVar7 = GorillaLocomotion_Player._instance;
		func_0x026009b8(ppGVar7);
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_04 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		method_01 = Wardraft_Combat_LocalPlayerLife_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			method_01 =  func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(method_01);
		__ = extraout_x1_00;
		if (bVar1) {
			pWVar10 = Wardraft_Maps_MapState._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			in_x2 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
			__ = extraout_x1_01;
			if ((!bVar1) || (pWVar6 = Wardraft_Maps_MapState_TypeInfo.static_fields, pWVar6.Pending != false)) goto LAB_02cc2c44;
			if (cRam0000000005e09714 == '\0') {
				func_0x02600a0c(&Wardraft_Maps_MapState_TypeInfo);
				cRam0000000005e09714 = '\x01';
				pWVar6 = Wardraft_Maps_MapState_TypeInfo.static_fields;
				__ = extraout_x1_02;
			}
			if (pWVar6._Current_k__BackingField == null) goto LAB_02cc3340;
			cVar11 = pWVar6._Current_k__BackingField.noDamage;
		}
		else {
		LAB_02cc2c44:
			cVar11 = '\0';
		}
		__this_01 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,in_x2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar1) {
			pWVar10 = Wardraft_Maps_MapState._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (!bVar1) goto LAB_02cc2d30;
			pWVar10 = Wardraft_Maps_MapState._Current_k__BackingField;
			if ((pWVar10 == null) || (__this_01 == null)) goto LAB_02cc3340;
			UVar13 = UnityEngine_Transform.get_position(__this_01);
			bVar1 = Wardraft_Maps_PlayableArea.IsEscaped(&pWVar10.area,UVar13);
			bVar9 = ~bVar1 & 1;
		}
		else {
		LAB_02cc2d30:
			bVar9 = 0;
		}
		if (cVar11 != '\0') {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_04,null);
			if (bVar1) {
				if (__this_04 == null) goto LAB_02cc3340;
				bVar1 = this.respawnsAtWait < __this_04._Respawns_k__BackingField;
			}
			else {
				bVar1 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_04,null);
			if (bVar2) {
				if (__this_04 == null) goto LAB_02cc3340;
				if (((bVar9 == 0) && (this.respawnsAtWait < __this_04._Respawns_k__BackingField)) && (this.outsideWarned == false)) {
					this.outsideWarned = true;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
					pSVar4 = "[Plane] a spawn ran but the head is outside the plane (";
					str1 = "-";
					if (bVar1) {
						if (__this_01 == null) goto LAB_02cc3340;
						UVar13 = UnityEngine_Transform.get_position(__this_01);
						fStack_78 = UVar13.z;
						uStack_80 = UVar13._0_8_;
						str1 = func_0x029028d4(&uStack_80,0,0,0);
					}
					pSVar4 = System_String.Concat(pSVar4,str1,"): staying black, spawning again.");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogWarning(pSVar4);
					Wardraft_Combat_LocalPlayerLife.RequestSessionSpawn(__this_04);
					goto LAB_02cc2f78;
				}
			}
			if ((bVar1 & bVar9) != 0) {
				this.waitingForPlace = false;
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = false;
				pWVar3 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneFlow.ResetScreenEffects(pWVar3);
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_LoadingScreen.Complete();
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log("[Plane] Placed in the plane.");
				return;
			}
		}
		LAB_02cc2f78:
		pGVar8 = *ppGVar7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pGVar8,null);
		if (bVar1) {
			if (*ppGVar7 == null) goto LAB_02cc3340;
			bVar1 = UnityEngine_Behaviour.get_enabled(*ppGVar7);
			if (bVar1) {
				pGVar8 = *ppGVar7;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar8,true);
			}
		}
		if (cVar11 == '\0') {
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Combat_ScreenFx.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (bVar1) {
				if (pWVar5 == null) goto LAB_02cc3340;
				if (pWVar5.fade < 1.0) {
					Wardraft_Combat_ScreenFx.SetFadeInstant(pWVar5,1.0);
				}
			}
		}
		else if (this.planeRunningSince < 0.0) {
			fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
			this.planeRunningSince = fVar12;
		}
		if ((this.travelling == false) && (((0.0 <= this.planeRunningSince && (fVar12 = UnityEngine_Time.get_realtimeSinceStartup(), 4.0 < fVar12 - this.planeRunningSince)) || (fVar12 = UnityEngine_Time.get_realtimeSinceStartup(), 30.0 < fVar12 - this.waitStartedAt)))) {
			__this_02 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(__this_02, Method_System_Collections_Generic_List<Vector3>__ctor__);
			if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Combat_SpawnPoint.PickFarthest(__this_02);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
				if (5.0 < fVar12 - this.lastNoSpotLog) {
					fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
					this.lastNoSpotLog = fVar12;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning("[Plane] failsafe: no plane spawn point yet: staying black.");
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_04,null);
				if (bVar1) {
					if (__this_04 == null) {
		LAB_02cc3340:
						ThrowNullReferenceException();
					}
					Wardraft_Combat_LocalPlayerLife.RequestSessionSpawn(__this_04);
				}
			}
			else {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning("[Plane] failsafe: not placed in time, placing + fading in now");
				this.waitingForPlace = false;
				__this_03 = func_0x02600c80(System_Action_TypeInfo);
				method_04 = Method_Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass85_0_<Update>b__0__;
				System_Action.ctor(__this_03,__this_00, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_<>c__DisplayClass85_0_<Update>b__0__);
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneFlow.Step("failsafe: place",__this_03,method_04);
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = false;
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Combat_ScreenFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
				if (bVar1) {
					if (pWVar5 == null) goto LAB_02cc3340;
					Wardraft_Combat_ScreenFx.FadeTo(pWVar5,0.0,0.6);
				}
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_LoadingScreen.Complete();
			}
		}
		return;
	}

	public void .ctor()
	{
		uint uVar1;
		System_Random_o *__this_00;

		uVar1 = System_Environment.get_TickCount();
		__this_00 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_00,uVar1 ^ 0x51f3);
		this.appRandom = __this_00;
		func_0x026009b8(&this.appRandom,__this_00);
		this.nextApps = -1.0;
		this.planeRunningSince = -1.0;
		this.lastNoSpotLog = -100.0;
		this.waitStartedAt = -1.0;
		this.keepPlaceUntil = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;
		Wardraft_CargoPlane_PlaneFlow_StaticFields *pWVar2;

		pWVar2 = Wardraft_CargoPlane_PlaneFlow_TypeInfo.static_fields;
		pWVar2.activeLast = -1.0;
		pWVar2.LastSwitchLabel = "";
		func_0x026009b8();
		Wardraft_CargoPlane_PlaneFlow.SkipNextRejoinOfferAt = -999.0;
		iVar1 = UnityEngine_Shader.PropertyToID("_PlaneAlarm");
		Wardraft_CargoPlane_PlaneFlow.PlaneAlarmId = iVar1;
		return;
	}

	[CompilerGenerated]
	private bool <Awake>b__35_0()
	{
		bool bVar1;
		float fVar2;

		if (this.seamless == false) {
			fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
			bVar1 = fVar2 < this.keepPlaceUntil;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	[CompilerGenerated]
	private bool <Awake>b__35_1()
	{
		return this.travelling;
	}

	[CompilerGenerated]
	private bool <Awake>b__35_2()
	{
		if (((this.travelling != false) && (this.jumpVisible == false)) && (this.seamless == false)) {
			return true;
		}
		return this.waitingForPlace != false;
	}

	[CompilerGenerated]
	private bool <Awake>b__35_3()
	{
		bool bVar1;
		float fVar2;

		if (this.seamless == false) {
			fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
			bVar1 = fVar2 < this.keepPlaceUntil;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}
}

