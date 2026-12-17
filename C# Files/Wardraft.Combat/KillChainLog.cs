// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public static class KillChainLog // TypeDefIndex: 1686
{
	// Fields
	private static int enabledState; // 0x0
	public static Func<int> SharedClockMs; // 0x8

	// Properties
	public static bool Enabled { get; set; }
	public static double NowMs { get; }

	// Methods

	public static bool get_Enabled()
	{
		bool bVar1;
		Wardraft_Combat_KillChainLog_c *pWVar2;

		if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
		}
		pWVar2 = Wardraft_Combat_KillChainLog_TypeInfo;
		if (Wardraft_Combat_KillChainLog.enabledState < 0) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Debug.get_isDebugBuild();
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
			}
			pWVar2 = Wardraft_Combat_KillChainLog_TypeInfo;
			Wardraft_Combat_KillChainLog.enabledState = (uint)bVar1;
		}
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar2);
			pWVar2 = Wardraft_Combat_KillChainLog_TypeInfo;
		}
		return pWVar2.static_fields.enabledState == 1;
	}

	public static void set_Enabled(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo,method);
		}
		Wardraft_Combat_KillChainLog.enabledState = (uint)value;
		return;
	}

	public static double get_NowMs()
	{
		double dVar1;

		dVar1 = UnityEngine_Time.get_realtimeSinceStartupAsDouble();
		return dVar1 * 1000.0;
	}

	public static void Log(string step, string details)
	{
		bool bVar1;
		undefined4 uVar2;
		Wardraft_Combat_KillChainLog_c *method_00;
		System_Object_array *args;
		long lVar3;
		Il2CppObject *pIVar4;
		System_String_o *message;
		undefined8 uVar5;
		System_Func_int__o *pSVar6;
		int iStack_40;
		undefined4 uStack_3c;
		double dStack_38;

		method_00 = Wardraft_Combat_KillChainLog_TypeInfo;
		if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Combat_KillChainLog.get_Enabled(method_00);
		if (!bVar1) {
			return;
		}
		if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Combat_KillChainLog.SharedClockMs;
		if (pSVar6 == null) {
			uVar2 = 0xffffffff;
		}
		else {
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar6 = Wardraft_Combat_KillChainLog.SharedClockMs;
				if (pSVar6 == null) goto LAB_02c028b4;
			}
			uVar2 = (*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
		}
		args = func_0x02600adc(object___TypeInfo,5);
		if (args == null) {
		LAB_02c028b4:
			ThrowNullReferenceException();
		}
		if ((step != null) && (lVar3 = func_0x02600b70(step,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_02c028a8:
			uVar5 = func_0x02600cac();
			FUN_02600b5c(uVar5,0);
		}
		if ((int)args.Length != 0) {
			args[0] = step;
			func_0x026009b8(args.m_Items,step);
			if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dStack_38 = UnityEngine_Time.get_realtimeSinceStartupAsDouble();
			dStack_38 = dStack_38 * 1000.0;
			pIVar4 = func_0x02600b74(double_TypeInfo,&dStack_38);
			if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02c028a8;
			if (1 < (uint)args.Length) {
				args[1] = pIVar4;
				func_0x026009b8(args.m_Items + 1,pIVar4);
				uStack_3c = uVar2;
				pIVar4 = func_0x02600b74(int_TypeInfo,&uStack_3c);
				if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02c028a8;
				if (2 < (uint)args.Length) {
					args[2] = pIVar4;
					func_0x026009b8(args.m_Items + 2,pIVar4);
					iStack_40 = UnityEngine_Time.get_frameCount();
					pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_40);
					if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02c028a8;
					if (3 < (uint)args.Length) {
						args[3] = pIVar4;
						func_0x026009b8(args.m_Items + 3,pIVar4);
						if ((details != null) && (lVar3 = func_0x02600b70(details,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02c028a8;
						if (4 < (uint)args.Length) {
							args[4] = details;
							func_0x026009b8(args.m_Items + 4,details);
							message = System_String.Format("[KillChain] {0} rt={1:F0} shared={2} frame={3} {4}",args);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(message);
							return;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static void .cctor()
	{
		Wardraft_Combat_KillChainLog.enabledState = -1;
		return;
	}
}

