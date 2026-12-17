// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Backend
public static class EntitlementGate // TypeDefIndex: 1789
{
	// Methods

	public static bool ShouldQuit(EntitlementAnswer answer, bool storeBuild)
	{
		return answer == 1 && storeBuild;
	}

	public static EntitlementAnswer Classify(bool answered, bool entitled, bool explicitNo)
	{
		int iVar1;

		if ((answered) && (entitled)) {
			return 0;
		}
		iVar1 = 1;
		if (!answered || !explicitNo) {
			iVar1 = 2;
		}
		return iVar1;
	}

	public static bool SaysNotEntitled(string error)
	{
		bool bVar1;
		byte extraout_var;
		System_String_o *this;

		bVar1 = System_String.IsNullOrEmpty(error);
		if (!bVar1) {
			bVar1 = System_String.Contains(this,"network");
			if ((((!bVar1) && (bVar1 = System_String.Contains(this,"timeout"), !bVar1)) && (bVar1 = System_String.Contains(this,"timed out"), !bVar1)) && ((((bVar1 = System_String.Contains(this,"connect"), !bVar1 && (bVar1 = System_String.Contains(this,"offline"), !bVar1)) && ((bVar1 = System_String.Contains(this,"error"), !bVar1 && ((bVar1 = System_String.Contains(this,"exception"), !bVar1 && (bVar1 = System_String.Contains(this,"unavailable"), !bVar1)))))) && (bVar1 = System_String.Contains(this,"failed"), !bVar1)))) {
				bVar1 = System_String.Contains(this,"not entitled");
				if (((!bVar1) && (bVar1 = System_String.Contains(this,"no entitlement"), !bVar1)) && (bVar1 = System_String.Contains(this,"does not own"), !bVar1)) {
					FUN_049b5e44(this,"doesn't own",0,this._stringLength,4);
					return (bool)((byte)~extraout_var >> 7);
				}
				return true;
			}
		}
		return false;
	}
}

