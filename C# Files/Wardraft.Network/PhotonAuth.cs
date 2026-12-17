// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public static class PhotonAuth // TypeDefIndex: 452
{
	// Fields
	public static int Attached; // 0x0
	public static int Anonymous; // 0x4
	public static int Refusals; // 0x8
	public static string LastWhat; // 0x10
	public static string LastRefusal; // 0x18

	// Methods

	public static void RegisterApps(string fusionAppId, string voiceAppId)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		long lVar4;
		undefined8 *puVar5;

		lVar4 = func_0x02600adc(string___TypeInfo,2);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar5 = (undefined8 *)(lVar4 + 0x20);
				*puVar5 = fusionAppId;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)puVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)puVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static AuthenticationValues For(string appId, string what)
	{
		bool bVar1;
		System_String_o **ppSVar2;
		System_String_array *values;
		Wardraft_Network_PhotonAuth_StaticFields *pWVar3;
		Photon_Realtime_AuthenticationValues_o *this;
		System_String_o *pSVar4;

		if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar2 = &Wardraft_Network_PhotonAuth.LastWhat;
		*ppSVar2 = what;
		func_0x026009b8(ppSVar2,what);
		if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Backend_PhotonTickets.AuthOnFor(appId);
		pSVar4 = 0x0;
		if (bVar1) {
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_Backend_PhotonTickets.TokenFor(appId);
		}
		bVar1 = System_String.IsNullOrEmpty(pSVar4);
		if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_PhotonAuth_TypeInfo);
		}
		pWVar3 = Wardraft_Network_PhotonAuth_TypeInfo.static_fields;
		if (bVar1) {
			pWVar3.Anonymous = pWVar3.Anonymous + 1;
			pSVar4 = System_String.Concat("[Network] ",what,": no PlayFab token (anonymous connect)");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = 0x0;
		LAB_02785178:
			UnityEngine_Debug.Log(pSVar4);
			return this;
		}
		pWVar3.Attached = pWVar3.Attached + 1;
		this =  func_0x02600c80(Photon_Realtime_AuthenticationValues_TypeInfo);
		Photon_Realtime_AuthenticationValues.ctor(this);
		if (this != null) {
			this.authType = 0;
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			(*(this.klass.vtable)._7_AddAuthParameter.methodPtr) (this,"username", Wardraft_Backend_PhotonTickets._PlayFabId_k__BackingField, (this.klass.vtable)._7_AddAuthParameter.method);
			(*(this.klass.vtable)._7_AddAuthParameter.methodPtr) (this,"token",pSVar4, (this.klass.vtable)._7_AddAuthParameter.method);
			values = func_0x02600adc(string___TypeInfo,5);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Network] ";
					func_0x026009b8(values.m_Items);
					if (1 < (uint)values.Length) {
						values[1] = what;
						func_0x026009b8(values.m_Items + 1,what);
						if (2 < (uint)values.Length) {
							values[2] = ": PlayFab token attached (app ";
							func_0x026009b8(values.m_Items + 2);
							pSVar4 = Wardraft_Backend_PhotonTickets.Short(appId);
							if (3 < (uint)values.Length) {
								values[3] = pSVar4;
								func_0x026009b8(values.m_Items + 3,pSVar4);
								if (4 < (uint)values.Length) {
									values[4] = ")";
									func_0x026009b8();
									pSVar4 = System_String.Concat(values);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									goto LAB_02785178;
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

	public static void NoteRefusal(string what, string reason)
	{
		System_String_o *pSVar1;
		System_String_array *values;
		System_String_o **ppSVar2;

		if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Network_PhotonAuth.Refusals = Wardraft_Network_PhotonAuth.Refusals + 1;
		pSVar1 = System_String.Concat(what,": ",reason);
		ppSVar2 = &Wardraft_Network_PhotonAuth.LastRefusal;
		*ppSVar2 = pSVar1;
		func_0x026009b8(ppSVar2,pSVar1);
		values = func_0x02600adc(string___TypeInfo,5);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "[Network] ";
				func_0x026009b8(values.m_Items);
				if (1 < (uint)values.Length) {
					values[1] = what;
					func_0x026009b8(values.m_Items + 1,what);
					if (2 < (uint)values.Length) {
						values[2] = " REFUSED by Photon authentication (";
						func_0x026009b8(values.m_Items + 2);
						if (3 < (uint)values.Length) {
							values[3] = reason;
							func_0x026009b8(values.m_Items + 3,reason);
							if (4 < (uint)values.Length) {
								values[4] = "): asking PlayFab for a new token.";
								func_0x026009b8();
								pSVar1 = System_String.Concat(values);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar1);
								if ((Wardraft_Backend_PhotonTokenFetcher_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Backend_PhotonTokenFetcher.RefreshSoon();
								if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Network_ConnectReady.refused = true;
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static bool IsAuthRefusal(string reason)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		long lVar8;

		bVar3 = System_String.IsNullOrEmpty(reason);
		if (bVar3) {
			return false;
		}
		bVar3 = System_String.Contains(reason,"CustomAuthenticationFailed");
		if (((bVar3) || (bVar3 = System_String.Contains(reason,"InvalidAuthentication"), bVar3)) || (bVar3 = System_String.Contains(reason,"AuthenticationTicketExpired"), bVar3)) {
			return true;
		}
		if (reason == "InvalidAuthentication") {
			return true;
		}
		if (reason == null) {
			return false;
		}
		if ("InvalidAuthentication" == null) {
			return false;
		}
		if (reason._stringLength == "InvalidAuthentication"._stringLength) {
			puVar1 = &reason._firstChar;
			puVar2 = &"InvalidAuthentication"._firstChar;
			lVar8 = (long)reason._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar8,0);
				uVar5 = FUN_04b9ca60(lVar8,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar8 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar8,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar8) == *(long *)((long)puVar2 + lVar8);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Network_PhotonAuth.LastWhat;
		*ppSVar4 = "";
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

