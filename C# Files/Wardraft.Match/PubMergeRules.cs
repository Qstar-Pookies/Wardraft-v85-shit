// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum PubMergeRules.Row // TypeDefIndex: 540
{
	// Fields
	public int value__; // 0x0
	public const PubMergeRules.Row None = 0;
	public const PubMergeRules.Row Fresh = 1;
	public const PubMergeRules.Row MidRound = 2;
	public const PubMergeRules.Row Lobby = 3;
	public const PubMergeRules.Row Results = 4;
}

// Namespace: Wardraft.Match
public static class PubMergeRules // TypeDefIndex: 541
{
	// Fields
	public const bool RoundEndEnabled = True;
	public const bool FreshEnabled = True;
	public const int RoundEndMaxRoom = 9;
	public const int RoundEndCapacity = 10;
	public const int FreshMaxRoom = 2;
	public const float FreshWindowSeconds = 30;
	public const float NoRepeatSeconds = 120;
	public const float RoundEndDecideAfterSeconds = 2.5;
	public const float MinResultsLeftSeconds = 8;
	public const int FreshOrderId = -1;
	public const int MidRoundMaxRoom = 3;
	public const float MidRoundMinLeftSeconds = 120;
	public static readonly float[] EvaluateAt; // 0x0

	// Methods

	public static int CapOf(int targetMax)
	{
		if (8 < targetMax - 1U) {
			targetMax = 10;
		}
		return targetMax;
	}

	public static PubMergeRules.Row MayMove(bool deathmatch, MatchPhase phase, int myCount, float secondsInRoom, float secondsLeft, bool dzLobbyOpen, bool freshOn, bool roomOn, out string why)
	{
		System_String_o *format;
		Il2CppObject *pIVar1;
		System_String_o *pSVar2;
		Il2CppObject *arg1;
		System_String_o **ppSVar3;
		undefined4 uStack_48;
		float fStack_44;

		*why = 0x0;
		func_0x026009b8(why,0);
		format = "{0} {1}{2}: no row lets it move";
		if (myCount - 1U < 9) {
			if (((myCount < 3) && (secondsInRoom < 30.0)) && (freshOn)) {
				if (phase == 0 && dzLobbyOpen) {
					return 1;
				}
				if (deathmatch) {
					return 1;
				}
			}
			if (!roomOn) {
				pSVar2 = "merges off";
				if (freshOn) {
		LAB_028083d4:
					ppSVar3 = &"DEATHMATCH";
					if (!deathmatch) {
						ppSVar3 = &"DRAFT ZONE";
					}
					pSVar2 = *ppSVar3;
					fStack_44 = (float)CONCAT31(fStack_44._1_3_,phase);
					pIVar1 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,&fStack_44);
					ppSVar3 = &"";
					if (!deathmatch && !dzLobbyOpen) {
						ppSVar3 = &" (closed)";
					}
					pSVar2 = System_String.Format(format,pSVar2,pIVar1,*ppSVar3);
				}
				*why = pSVar2;
				goto LAB_02808478;
			}
			if (phase == 4) {
				if (8.0 <= secondsLeft) {
					return 4;
				}
				fStack_44 = secondsLeft;
				pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_44);
				ppSVar3 = &"only {0:F0} s of results left";
				goto LAB_028083b0;
			}
			if (((phase == 0) && (!deathmatch)) && (dzLobbyOpen)) {
				return 3;
			}
			if (((phase & 0xfe) != 2) || (!deathmatch)) goto LAB_028083d4;
			if (myCount < 4) {
				if (120.0 <= secondsLeft) {
					return 2;
				}
				fStack_44 = secondsLeft;
				pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_44);
				uStack_48 = 0x42f00000;
				arg1 = func_0x02600b74(float_TypeInfo,&uStack_48);
				ppSVar3 = &"{0:F0} s left of the round (< {1:F0}): waits for its results";
			}
			else {
				fStack_44 = (float)myCount;
				pIVar1 = func_0x02600b74(int_TypeInfo,&fStack_44);
				uStack_48 = 3;
				arg1 = func_0x02600b74(int_TypeInfo,&uStack_48);
				ppSVar3 = &"{0} players mid-round (> {1})";
			}
			pSVar2 = System_String.Format(*ppSVar3,pIVar1,arg1);
		}
		else {
			fStack_44 = (float)myCount;
			pIVar1 = func_0x02600b74(int_TypeInfo,&fStack_44);
			ppSVar3 = &"{0} players (a full room never moves)";
		LAB_028083b0:
			pSVar2 = System_String.Format(*ppSVar3,pIVar1);
		}
		*why = pSVar2;
		LAB_02808478:
		func_0x026009b8(why,pSVar2);
		return 0;
	}

	public static bool TargetOk(bool deathmatch, int phase, int joinable)
	{
		if ((-1 < joinable) && (!deathmatch)) {
			return phase == 4 || phase == 0 && 0 < joinable;
		}
		return (bool)((byte)~(byte)((uint)joinable >> 0x18) >> 7);
	}

	public static bool ListedMayMove(bool deathmatch, int phase, int count, int joinable)
	{
		bool bVar1;

		bVar1 = false;
		if ((count - 1U < 9) && (-1 < joinable)) {
			if (phase == 4) {
				return true;
			}
			if (deathmatch) {
				return count < 4;
			}
			bVar1 = phase == 0 && 0 < joinable;
		}
		return bVar1;
	}

	public static int JoinableValue(bool moving, bool joinable)
	{
		uint uVar1;

		uVar1 = (uint)joinable;
		if (moving) {
			uVar1 = 0xffffffff;
		}
		return uVar1;
	}

	public static bool MayMoveInto(string mine, int myCount, string target, int targetCount, int targetMax)
	{
		bool bVar1;
		int iVar2;

		bVar1 = System_String.IsNullOrEmpty(mine);
		if ((!bVar1) && (bVar1 = System_String.IsNullOrEmpty(target), !bVar1)) {
			bVar1 = System_String.op_Equality(mine,target);
			if (targetCount < 1) {
				return false;
			}
			if (myCount < 1) {
				return false;
			}
			if (bVar1) {
				return false;
			}
			if ((targetMax < 1) || (targetCount + myCount <= targetMax)) {
				if (myCount < targetCount) {
					return true;
				}
				if (targetCount == myCount) {
					iVar2 = System_String.CompareOrdinal(mine,target);
					return SUB41((uint)iVar2 >> 0x1f,0);
				}
			}
		}
		return false;
	}

	public static bool Better(string a, int aCount, string b, int bCount)
	{
		int iVar1;

		if (b == null) {
			return true;
		}
		if (aCount == bCount) {
			iVar1 = System_String.CompareOrdinal(a,b);
			return SUB41((uint)iVar1 >> 0x1f,0);
		}
		return bCount < aCount;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Single_array *array;
		Wardraft_Match_PubMergeRules_StaticFields *pWVar4;

		array = func_0x02600adc(float___TypeInfo,7);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_745DC6179BDC55A97B0AE7C2A44AECE1D1AEE2FFB70482A111010CF092F5E78A);
		Wardraft_Match_PubMergeRules.EvaluateAt = array;
		pWVar4 = Wardraft_Match_PubMergeRules_TypeInfo.static_fields;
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

