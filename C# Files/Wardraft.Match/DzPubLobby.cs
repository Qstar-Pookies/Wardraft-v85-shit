// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public static class DzPubLobby // TypeDefIndex: 494
{
	// Fields
	public const float WindowSeconds = 60;
	public const float ReadyAfterSeconds = 30;
	public const int MinPlayersToReady = 2;
	public const float JoinMarginSeconds = 4;
	public const int StartPlayers = 4;
	public const bool StartWithPlayers = True;
	public const float LateJoinCutoffSeconds = 180;
	public const bool LateJoinEnabled = True;
	public const float TravelMarginSeconds = 30;
	public const float LateJoinListSeconds = 210;
	public static float TestWindow; // 0x0
	public static float TestReadyAfter; // 0x4

	// Properties
	public static float Window { get; }
	public static float ReadyAfter { get; }

	// Methods

	public static float get_Window()
	{
		float fVar1;

		if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar1 = Wardraft_Match_DzPubLobby.TestWindow;
		if (fVar1 <= 0.0) {
			fVar1 = 60.0;
		}
		else if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			fVar1 = Wardraft_Match_DzPubLobby.TestWindow;
		}
		return fVar1;
	}

	public static float get_ReadyAfter()
	{
		Wardraft_Match_DzPubLobby_StaticFields *pWVar1;
		float fVar2;

		if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar1 = Wardraft_Match_DzPubLobby_TypeInfo.static_fields;
			fVar2 = pWVar1.TestReadyAfter;
			if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar1 = Wardraft_Match_DzPubLobby_TypeInfo.static_fields;
			}
		}
		else {
			pWVar1 = Wardraft_Match_DzPubLobby_TypeInfo.static_fields;
			fVar2 = pWVar1.TestReadyAfter;
		}
		if (fVar2 <= 0.0) {
			fVar2 = 30.0;
			if (0.0 < pWVar1.TestWindow) {
				if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar2 = Wardraft_Match_DzPubLobby.TestWindow * 0.5;
			}
		}
		else {
			fVar2 = pWVar1.TestReadyAfter;
		}
		return fVar2;
	}

	public static bool ReadyAllowed(float elapsed, int players, int capacity)
	{
		bool bVar1;
		Wardraft_Match_DzPubLobby_c *method_00;
		float fVar2;

		if ((capacity < 1) || (players < capacity)) {
			method_00 = Wardraft_Match_DzPubLobby_TypeInfo;
			if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			fVar2 = Wardraft_Match_DzPubLobby.get_ReadyAfter(method_00);
			if (fVar2 <= elapsed) {
				bVar1 = 1 < players;
			}
			else {
				bVar1 = false;
			}
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	public static string BlockedReason(float elapsed, int players, int capacity)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Match_DzPubLobby_c *pWVar3;
		System_String_o *pSVar4;
		System_String_o *str3;
		float fVar5;
		uint uStack_24;

		if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Match_DzPubLobby.ReadyAllowed(elapsed,players,capacity,method);
		pSVar4 = "";
		if (!bVar2) {
			pWVar3 = Wardraft_Match_DzPubLobby_TypeInfo;
			if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			fVar5 = Wardraft_Match_DzPubLobby.get_ReadyAfter(pWVar3);
			if (fVar5 <= elapsed) {
				uStack_24 = 2;
				pSVar4 = System_Int32.ToString((int)&uStack_24);
				pSVar4 = System_String.Concat(pSVar4," PLAYERS NEEDED TO READY");
			}
			else {
				pWVar3 = Wardraft_Match_DzPubLobby_TypeInfo;
				if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				fVar5 = Wardraft_Match_DzPubLobby.get_ReadyAfter(pWVar3);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar1 = 0x80000000;
				if ((float)(int)(fVar5 - elapsed) != INFINITY) {
					uVar1 = (int)(fVar5 - elapsed);
				}
				uVar1 = uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU);
				uStack_24 = uVar1 / 0x3c;
				pSVar4 = System_Int32.ToString((int)&uStack_24);
				uStack_24 = uVar1 % 0x3c;
				str3 = System_Int32.ToString((int)&uStack_24,"00");
				pSVar4 = System_String.Concat("READY IN ",pSVar4,":",str3);
			}
		}
		return pSVar4;
	}

	public static bool ShouldCount(float elapsed, int players, int ready, int capacity)
	{
		bool bVar1;
		Wardraft_Match_DzPubLobby_c *pWVar2;
		float fVar3;

		pWVar2 = Wardraft_Match_DzPubLobby_TypeInfo;
		if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		fVar3 = Wardraft_Match_DzPubLobby.get_Window(pWVar2);
		if (fVar3 <= elapsed) {
			bVar1 = 0 < players;
		}
		else if (players < 4) {
			bVar1 = false;
			if ((1 < players) && (ready == players)) {
				if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((capacity < 1) || (players < capacity)) {
					pWVar2 = Wardraft_Match_DzPubLobby_TypeInfo;
					if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
						pWVar2 = func_0x02600b6c();
					}
					fVar3 = Wardraft_Match_DzPubLobby.get_ReadyAfter(pWVar2);
					if (fVar3 <= elapsed) {
						bVar1 = 1 < players;
					}
					else {
						bVar1 = false;
					}
				}
				else {
					bVar1 = true;
				}
				return bVar1;
			}
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	public static bool Joinable(float elapsed)
	{
		Wardraft_Match_DzPubLobby_c *method_00;
		float fVar1;

		method_00 = Wardraft_Match_DzPubLobby_TypeInfo;
		if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar1 = Wardraft_Match_DzPubLobby.get_Window(method_00);
		return elapsed < fVar1 + -4.0;
	}

	private static void .cctor()
	{
		Wardraft_Match_DzPubLobby_StaticFields WVar1;

		WVar1 = (Wardraft_Match_DzPubLobby_StaticFields)NEON_fmov(0xbf800000,4);
		*Wardraft_Match_DzPubLobby_TypeInfo.static_fields = WVar1;
		return;
	}
}

