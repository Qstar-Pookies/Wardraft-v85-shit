// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class AudioSelfTest.<>c // TypeDefIndex: 775
{
	// Fields
	public static readonly AudioSelfTest.<>c <>9; // 0x0
	public static Func<GunData, bool> <>9__20_0; // 0x8
	public static Func<AudioClip, bool> <>9__21_0; // 0x10
	public static Func<AudioClip, bool> <>9__21_1; // 0x18
	public static Func<KeyValuePair<AudioChannel, string>, bool> <>9__22_0; // 0x20
	public static Func<KeyValuePair<AudioChannel, string>, string> <>9__22_1; // 0x28
	public static Func<AudioSource, bool> <>9__22_2; // 0x30
	public static Func<AudioSource, bool> <>9__22_3; // 0x38
	public static Func<AudioSource, bool> <>9__22_4; // 0x40
	public static Func<AudioSource, bool> <>9__22_5; // 0x48
	public static Func<AudioSource, bool> <>9__22_6; // 0x50
	public static Func<GunData, bool> <>9__23_0; // 0x58
	public static Func<Collider, bool> <>9__25_1; // 0x60
	public static Func<Collider, bool> <>9__25_2; // 0x68
	public static Func<MapOpening, bool> <>9__29_0; // 0x70
	public static Func<MapOpening, bool> <>9__29_1; // 0x78
	public static Func<MapOpening, bool> <>9__29_2; // 0x80
	public static Func<MapOpening, bool> <>9__29_3; // 0x88
	public static Func<MapOpening, bool> <>9__29_4; // 0x90
	public static Func<MapOpening, bool> <>9__29_5; // 0x98
	public static Func<MapOpening, bool> <>9__29_7; // 0xA0
	public static Func<MapOpening, float> <>9__29_8; // 0xA8
	public static Func<AudioSource, string> <>9__30_0; // 0xB0
	public static Func<string, bool> <>9__30_1; // 0xB8
	public static Func<FieldInfo, string> <>9__30_2; // 0xC0
	public static Func<string, bool> <>9__30_3; // 0xC8
	public static Func<AudioClip, bool> <>9__31_5; // 0xD0
	public static Func<AudioClip, bool> <>9__31_6; // 0xD8
	public static Func<AudioClip, bool> <>9__31_7; // 0xE0
	[TupleElementNames(new[] { "c", "p" })]
	public static Func<ValueTuple<AudioClip, float>, float> <>9__31_1; // 0xE8
	[TupleElementNames(new[] { "c", "p" })]
	public static Func<ValueTuple<AudioClip, float>, float> <>9__31_2; // 0xF0
	[TupleElementNames(new[] { "c", "p" })]
	public static Func<ValueTuple<AudioClip, float>, AudioClip> <>9__31_3; // 0xF8
	[TupleElementNames(new[] { "c", "p" })]
	public static Func<ValueTuple<AudioClip, float>, AudioClip> <>9__31_4; // 0x100
	[TupleElementNames(new[] { "what", "s" })]
	public static Func<ValueTuple<string, SoundSet>, bool> <>9__38_1; // 0x108
	[TupleElementNames(new[] { "what", "s" })]
	public static Func<ValueTuple<string, SoundSet>, string> <>9__38_2; // 0x110
	public static Func<AudioClip, bool> <>9__38_4; // 0x118
	public static Func<AudioClip, string> <>9__38_5; // 0x120
	public static Func<Collider, bool> <>9__38_6; // 0x128
	public static Func<Collider, bool> <>9__38_7; // 0x130
	public static Func<string, bool> <>9__38_8; // 0x138
	public static Func<Collider, bool> <>9__38_9; // 0x140
	public static Func<Collider, bool> <>9__38_10; // 0x148
	public static Func<Collider, bool> <>9__38_11; // 0x150
	public static Func<AudioSource, bool> <>9__39_0; // 0x158
	public static Func<AudioSource, string> <>9__39_1; // 0x160

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_AudioSelfTest___c_o *this;
		Wardraft_Dev_AudioSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_AudioSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Guns>b__20_0(GunData d)
	{
		bool bVar1;
		byte bVar2;
		uint uVar3;
		System_String_o *__this_00;
		UnityEngine_AudioClip_o *pUVar4;

		if ((d == null) || (__this_00 = UnityEngine_Object.get_name(d), this = 0x0, __this_00 == null)) {
			ThrowNullReferenceException(this);
		}
		bVar1 = System_String.Contains(__this_00,"@");
		if ((bVar1) || (uVar3 = UnityEngine_Object.get_hideFlags(d), (uVar3 & 0x34) != 0)) {
			bVar1 = false;
		}
		else {
			pUVar4 = d.indoorTail;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar1) {
				pUVar4 = d.outdoorTail;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(pUVar4,0);
				return (bool)(~bVar2 & 1);
			}
			bVar1 = true;
		}
		return bVar1;
	}

	internal bool <Clips>b__21_0(AudioClip c)
	{
		byte bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = FUN_0546718c(c,0);
		return (bool)(~bVar1 & 1);
	}

	internal bool <Clips>b__21_1(AudioClip c)
	{
		byte bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (c == null) {
			bVar1 = 1;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = FUN_05467298(c);
			bVar1 = bVar1 ^ 1;
		}
		return (bool)(bVar1 & 1);
	}

	internal bool <Routing>b__22_0(KeyValuePair<AudioChannel, string> kv)
	{
		bool bVar1;
		byte bVar2;
		UnityEngine_Object_o *pUVar3;
		System_String_o *pSVar4;

		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar3 = Wardraft_Audio_AudioMix.Group(kv.key);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			return true;
		}
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar3 = Wardraft_Audio_AudioMix.Group(kv.key);
		if (pUVar3 != null) {
			pSVar4 = UnityEngine_Object.get_name(pUVar3);
			bVar2 = FUN_049b05dc(pSVar4,kv.value,0);
			return (bool)(~bVar2 & 1);
		}
		ThrowNullReferenceException();
	}

	internal string <Routing>b__22_1(KeyValuePair<AudioChannel, string> kv)
	{
		System_String_o *pSVar1;
		Wardraft_Audio_AudioChannel_c *pWStack_38;
		undefined8 uStack_30;
		int iStack_28;

		pWStack_38 = Wardraft_Audio_AudioChannel_TypeInfo;
		uStack_30 = 0xffffffffffffffff;
		iStack_28 = kv.key;
		pSVar1 = System_Enum.ToString(&pWStack_38);
		return pSVar1;
	}

	internal bool <Routing>b__22_2(AudioSource s)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (s == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(s);
		if (pSVar4 == "Speaker") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Speaker" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Speaker"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Speaker"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Routing>b__22_3(AudioSource s)
	{
		int iVar1;

		if (s != null) {
			iVar1 = UnityEngine_AudioSource.get_priority(s);
			return iVar1 == 0;
		}
		ThrowNullReferenceException();
	}

	internal bool <Routing>b__22_4(AudioSource s)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (s == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(s);
		if (pSVar4 == "Speaker") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Speaker" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Speaker"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Speaker"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Routing>b__22_5(AudioSource s)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		long lVar6;
		undefined8 uVar7;
		ulong uVar8;
		ulong uVar9;
		long lVar10;

		if (s != null) {
			pUVar4 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(s);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar3) {
				return true;
			}
			pUVar4 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(s);
			this = 0x0;
			if (pUVar4 != null) {
				pSVar5 = UnityEngine_Object.get_name(pUVar4);
				if (pSVar5 == "Voice") {
					return true;
				}
				if (pSVar5 == null) {
					return false;
				}
				if ("Voice" == null) {
					return false;
				}
				if (pSVar5._stringLength == "Voice"._stringLength) {
					puVar1 = &pSVar5._firstChar;
					puVar2 = &"Voice"._firstChar;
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
								bVar3 = *(char *)((long)puVar1 + lVar6) == *(char *)((long)puVar2 + lVar6);
								if (!bVar3) {
									return bVar3;
								}
								lVar6 = FUN_04b9ca78(lVar6,1,0);
								uVar8 = FUN_04b9ca6c(uVar7,0);
								uVar9 = FUN_04b9ca6c(lVar6,0);
							} while (uVar9 < uVar8);
							return bVar3;
						}
					}
					return true;
				}
				return false;
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <Routing>b__22_6(AudioSource s)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *pUVar3;
		System_String_o *a;

		if (s != null) {
			pUVar3 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(s);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar3 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(s);
				this = 0x0;
				if (pUVar3 == null) goto LAB_028de248;
				a = UnityEngine_Object.get_name(pUVar3);
				bVar1 = System_String.op_Equality(a,"Ambience");
				if (bVar1) {
					iVar2 = UnityEngine_AudioSource.get_priority(s);
					return 199 < iVar2;
				}
			}
			return false;
		}
		LAB_028de248:
		ThrowNullReferenceException(this);
	}

	internal bool <IndoorOutdoor>b__23_0(GunData d)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (d == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(d);
		if (pSVar4 == "MartenC5Data") {
			return true;
		}
		if (pSVar4 != null) {
			if ("MartenC5Data" == null) {
				return false;
			}
			if (pSVar4._stringLength != "MartenC5Data"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"MartenC5Data"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Taps>b__25_1(Collider c)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (c == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(c);
		if (pSVar4 == "Ground") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Ground" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Ground"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Ground"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Taps>b__25_2(Collider c)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Renderer_o *pUVar5;
		System_String_o *pSVar6;
		long lVar7;
		undefined8 uVar8;
		ulong uVar9;
		ulong uVar10;
		long lVar11;

		if (c != null) {
			pUVar4 =  UnityEngine_Component.GetComponent<object>(c,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar3) {
				return false;
			}
			pUVar5 =  UnityEngine_Component.GetComponent<object>(c,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
			this = 0x0;
			if (pUVar5 != null) {
				pUVar4 =  UnityEngine_Renderer.get_sharedMaterial(pUVar5);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (!bVar3) {
					return false;
				}
				pUVar5 =  UnityEngine_Component.GetComponent<object>(c,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
				this = 0x0;
				if (pUVar5 != null) {
					pUVar4 =  UnityEngine_Renderer.get_sharedMaterial(pUVar5);
					this = 0x0;
					if (pUVar4 != null) {
						pSVar6 = UnityEngine_Object.get_name(pUVar4);
						if (pSVar6 == "Mat_Tile") {
							return true;
						}
						if (pSVar6 == null) {
							return false;
						}
						if ("Mat_Tile" == null) {
							return false;
						}
						if (pSVar6._stringLength == "Mat_Tile"._stringLength) {
							puVar1 = &pSVar6._firstChar;
							puVar2 = &"Mat_Tile"._firstChar;
							lVar11 = (long)pSVar6._stringLength << 1;
							if (puVar1 != puVar2) {
								lVar7 = FUN_04b9ca54(0,0,lVar11,0);
								uVar8 = FUN_04b9ca60(lVar11,0);
								uVar9 = FUN_04b9ca6c(uVar8,0);
								if (7 < uVar9) {
									lVar11 = FUN_04b9ca80(uVar8,8,0);
									while( true ) {
										uVar9 = FUN_04b9ca6c(lVar11,0);
										uVar10 = FUN_04b9ca6c(lVar7,0);
										if (uVar9 <= uVar10) {
											return *(long *)((long)puVar1 + lVar11) == *(long *)((long)puVar2 + lVar11);
										}
										uVar9 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar7), *(undefined8 *)((long)puVar2 + lVar7),0);
										if ((uVar9 & 1) != 0) break;
										lVar7 = FUN_04b9ca78(lVar7,8,0);
									}
									return false;
								}
								uVar9 = FUN_04b9ca6c(uVar8,0);
								uVar10 = FUN_04b9ca6c(lVar7,0);
								if (uVar10 < uVar9) {
									do {
										bVar3 = *(char *)((long)puVar1 + lVar7) == *(char *)((long)puVar2 + lVar7);
										if (!bVar3) {
											return bVar3;
										}
										lVar7 = FUN_04b9ca78(lVar7,1,0);
										uVar9 = FUN_04b9ca6c(uVar8,0);
										uVar10 = FUN_04b9ca6c(lVar7,0);
									} while (uVar10 < uVar9);
									return bVar3;
								}
							}
							return true;
						}
						return false;
					}
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <Openings>b__29_0(MapOpening o)
	{
		if (o != null) {
			return o.isOpen;
		}
		ThrowNullReferenceException();
	}

	internal bool <Openings>b__29_1(MapOpening o)
	{
		if (o != null) {
			return o.kind == 0;
		}
		ThrowNullReferenceException();
	}

	internal bool <Openings>b__29_2(MapOpening o)
	{
		if (o != null) {
			return o.kind == 1;
		}
		ThrowNullReferenceException();
	}

	internal bool <Openings>b__29_3(MapOpening o)
	{
		bool bVar1;
		Il2CppObject *pIVar2;

		if (o != null) {
			if ((o.kind == 1) && (o.isOpen == false)) {
				pIVar2 = UnityEngine_Component.GetComponentInChildren<object>(o,true,  Method_UnityEngine_Component_GetComponentInChildren<BreakableGlass>__);
				bVar1 = false;
				if (pIVar2 != null) {
					bVar1 = *(char *)&pIVar2[3].monitor == '\0';
				}
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		ThrowNullReferenceException(this);
	}

	internal bool <Openings>b__29_4(MapOpening o)
	{
		bool bVar1;

		if (o != null) {
			if (o.kind == 1) {
				bVar1 = false;
			}
			else {
				bVar1 = o.isOpen != false;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <Openings>b__29_5(MapOpening o)
	{
		if (o != null) {
			return o.kind != 1;
		}
		ThrowNullReferenceException();
	}

	internal bool <Openings>b__29_7(MapOpening o)
	{
		if (o != null) {
			return o.kind == 0;
		}
		ThrowNullReferenceException();
	}

	internal float <Openings>b__29_8(MapOpening o)
	{
		UnityEngine_Transform_o *pUVar1;
		undefined8 uStack_30;
		undefined4 uStack_28;

		if ((o != null) && (pUVar1 = UnityEngine_Component.get_transform(o), this = 0x0, pUVar1 != null)) {
			uStack_28 = 0;
			uStack_30 = 0;
			if (pcRam0000000005e1b320 == (code *)0x0) {
				pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b320)(pUVar1,&uStack_30);
			return (float)uStack_30;
		}
		ThrowNullReferenceException(this);
	}

	internal string <NoAnimalsNoTowerLoop>b__30_0(AudioSource s)
	{
		System_String_o *pSVar1;

		if (s != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar1 = (*pcRam0000000005e1afe8)(s);
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <NoAnimalsNoTowerLoop>b__30_1(string n)
	{
		bool bVar1;
		byte extraout_var;

		if (n != null) {
			bVar1 = System_String.Contains(n,"Crow");
			if (((!bVar1) && (bVar1 = System_String.Contains(n,"Tower"), !bVar1)) && (bVar1 = System_String.Contains(n,"Bird"), !bVar1)) {
				FUN_049b5e44(n,"Animal",0,n._stringLength,4);
				return (bool)((byte)~extraout_var >> 7);
			}
			return true;
		}
		ThrowNullReferenceException(this);
	}

	internal string <NoAnimalsNoTowerLoop>b__30_2(FieldInfo f)
	{
		System_String_o *pSVar1;

		if (f != null) {
			pSVar1 =  (*(f.klass.vtable)._7_unknown.methodPtr)(f,(f.klass.vtable)._7_unknown.method);
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <NoAnimalsNoTowerLoop>b__30_3(string f)
	{
		bool bVar1;
		byte extraout_var;

		if (f != null) {
			bVar1 = System_String.Contains(f,"crow");
			if (bVar1) {
				return true;
			}
			FUN_049b5e44(f,"tower",0,f._stringLength,4);
			return (bool)((byte)~extraout_var >> 7);
		}
		ThrowNullReferenceException(this);
	}

	internal bool <OneImpactClip>b__31_5(AudioClip c)
	{
		byte bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = FUN_0546718c(c,0);
		return (bool)(~bVar1 & 1);
	}

	internal bool <OneImpactClip>b__31_6(AudioClip c)
	{
		byte bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = FUN_0546718c(c,0);
		return (bool)(~bVar1 & 1);
	}

	internal bool <OneImpactClip>b__31_7(AudioClip c)
	{
		byte bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = FUN_0546718c(c,0);
		return (bool)(~bVar1 & 1);
	}

	internal float <OneImpactClip>b__31_1(ValueTuple<AudioClip, float> h)
	{
		return h.Item2;
	}

	internal float <OneImpactClip>b__31_2(ValueTuple<AudioClip, float> h)
	{
		return h.Item2;
	}

	internal AudioClip <OneImpactClip>b__31_3(ValueTuple<AudioClip, float> h)
	{
		return h.Item1;
	}

	internal AudioClip <OneImpactClip>b__31_4(ValueTuple<AudioClip, float> h)
	{
		return h.Item1;
	}

	internal bool <SoftImpacts>b__38_1(ValueTuple<string, SoundSet> w)
	{
		bool bVar1;
		System_String_o *a;
		Wardraft_Audio_SoundSet_o *pWVar2;
		UnityEngine_AudioClip_array *pUVar3;
		UnityEngine_AudioClip_o *x;

		pWVar2 = w.Item2;
		if (((pWVar2 != null) && (pUVar3 = pWVar2.clips, pUVar3 != null)) && ((int)pUVar3.Length == 1)) {
			x = pUVar3[0];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				pUVar3 = pWVar2.clips;
				if (pUVar3 != null) {
					if (pUVar3[0] != null) {
						a = UnityEngine_Object.get_name(pUVar3[0]);
						bVar1 = System_String.op_Inequality(a,"Wood_HitTree");
						if (bVar1) {
							return true;
						}
						if (0.005 < ABS(pWVar2.pitchRandom + -0.08)) {
							return true;
						}
						if (pWVar2.volumeRandom <= 0.0) {
							return true;
						}
						return 0.2 < pWVar2.volumeRandom;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return true;
	}

	internal string <SoftImpacts>b__38_2(ValueTuple<string, SoundSet> w)
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		bool bVar7;

		pSVar6 = w.Item1;
		pSVar3 = pSVar6;
		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pSVar3 = extraout_x1_00;
		}
		pSVar2 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(w.Item2,pSVar3);
		pSVar3 = ": ";
		pSVar5 = ": ";
		pSVar4 = pSVar2;
		if (((((pSVar6 != null) && (pSVar6._stringLength != 0)) && (pSVar5 = pSVar6, ": " != null)) && ((": "._stringLength != 0 && (pSVar4 = ": ", pSVar2 != null)))) && (pSVar2._stringLength != 0)) {
			pSVar4 =  func_0x026167fc(": "._stringLength + pSVar6._stringLength + pSVar2._stringLength);
			FUN_049b0c54(pSVar4,0,pSVar6);
			FUN_049b0c54(pSVar4,pSVar6._stringLength,pSVar3);
			FUN_049b0c54(pSVar4,pSVar3._stringLength + pSVar6._stringLength,pSVar2);
			return pSVar4;
		}
		if ((pSVar5 == null) || (pSVar5._stringLength == 0)) {
			bVar7 = true;
		}
		else {
			bVar7 = false;
		}
		if ((pSVar4 == null) || (pSVar4._stringLength == 0)) {
			pSVar4 = pSVar5;
			if (bVar7) {
				pSVar4 = string.Empty;
			}
		}
		else if (!bVar7) {
			iVar1 = pSVar5._stringLength;
			pSVar3 = func_0x026167fc(pSVar4._stringLength + iVar1);
			FUN_049b0c54(pSVar3,0,pSVar5);
			FUN_049b0c54(pSVar3,iVar1,pSVar4);
			pSVar4 = pSVar3;
		}
		return pSVar4;
	}

	internal bool <SoftImpacts>b__38_4(AudioClip c)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(c,null);
		if (!bVar3) {
			return false;
		}
		pSVar4 = UnityEngine_Object.get_name(c);
		if (pSVar4 != "Fabric_Thump") {
			if (pSVar4 == null) {
				return false;
			}
			if ("Fabric_Thump" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Fabric_Thump"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Fabric_Thump"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return true;
	}

	internal string <SoftImpacts>b__38_5(AudioClip c)
	{
		bool bVar1;
		System_String_o *pSVar2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(c,null);
		if (bVar1) {
			if (c != null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pcRam0000000005e1afe8 == (code *)0x0) {
					pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
				}
				pSVar2 = (*pcRam0000000005e1afe8)(c);
				return pSVar2;
			}
			ThrowNullReferenceException();
		}
		return "null";
	}

	internal bool <SoftImpacts>b__38_6(Collider c)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (c == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(c);
		bVar3 = System_String.op_Equality(pSVar4,"Mattress");
		if (bVar3) {
			return true;
		}
		pSVar4 = UnityEngine_Object.get_name(c);
		if (pSVar4 != "Pillow") {
			if (pSVar4 == null) {
				return false;
			}
			if ("Pillow" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Pillow"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Pillow"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return true;
	}

	internal bool <SoftImpacts>b__38_7(Collider c)
	{
		int iVar1;

		iVar1 = Wardraft_Effects_ImpactSurface.Of(c,4);
		return iVar1 == 7;
	}

	internal bool <SoftImpacts>b__38_8(string w)
	{
		bool bVar1;

		if (w != null) {
			bVar1 = System_String.Contains(w,"Wood");
			return (bool)(~bVar1 & 1);
		}
		ThrowNullReferenceException(this);
	}

	internal bool <SoftImpacts>b__38_9(Collider c)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (c != null) {
			pSVar3 = UnityEngine_Object.get_name(c);
			pSVar1 = "Sandbag";
			this = 0x0;
			if (pSVar3 != null) {
				if ("Sandbag" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <SoftImpacts>b__38_10(Collider c)
	{
		int iVar1;

		iVar1 = Wardraft_Effects_ImpactSurface.Of(c,4);
		return iVar1 == 7;
	}

	internal bool <SoftImpacts>b__38_11(Collider c)
	{
		int iVar1;

		iVar1 = Wardraft_Effects_ImpactSurface.Of(c,4);
		return iVar1 != 7;
	}

	internal bool <DopplerOff>b__39_0(AudioSource a)
	{
		float fVar1;

		if (a != null) {
			fVar1 = UnityEngine_AudioSource.get_dopplerLevel(a);
			return fVar1 != 0.0;
		}
		ThrowNullReferenceException();
	}

	internal string <DopplerOff>b__39_1(AudioSource a)
	{
		System_String_o *pSVar1;

		if (a != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar1 = (*pcRam0000000005e1afe8)(a);
			return pSVar1;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class AudioSelfTest.<>c__DisplayClass25_0 // TypeDefIndex: 776
{
	// Fields
	public List<AudioClip> heard; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Taps>b__0(AudioSource s, SoundSet set)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		UnityEngine_AudioClip_o **ppUVar6;
		UnityEngine_AudioClip_o *pUVar7;
		UnityEngine_AudioClip_array *pUVar8;
		System_Collections_Generic_List_AudioClip__o *pSVar9;

		if (s != null) {
			pSVar9 = this.heard;
			pUVar7 = UnityEngine_AudioSource.get_clip(s);
			pMVar5 = Method_System_Collections_Generic_List<AudioClip>_Add__;
			if (pSVar9 != null) {
				pUVar8 = pSVar9._items;
				pSVar9._version = pSVar9._version + 1;
				if (pUVar8 != null) {
					uVar2 = pSVar9._size;
					if (uVar2 < (uint)pUVar8.Length) {
						pSVar9._size = uVar2 + 1;
						ppUVar6 = pUVar8.m_Items + (int)uVar2;
						*ppUVar6 = pUVar7;
					}
					else {
						uVar2 = pSVar9._size;
						FUN_03655e08(pSVar9,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pUVar8 = pSVar9._items;
						pSVar9._size = uVar2 + 1;
						ppUVar6 = pUVar8.m_Items + (int)uVar2;
						*ppUVar6 = pUVar7;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar4) {
								*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class AudioSelfTest.<>c__DisplayClass26_0 // TypeDefIndex: 777
{
	// Fields
	public int whizzes; // 0x10
	public FieldInfo fWhizzed; // 0x18
	public Bullet b; // 0x20
	public FieldInfo fSteps; // 0x28
	public Transform head; // 0x30
	public MethodInfo check; // 0x38

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Whiz>b__0(Vector3 pt, float d)
	{
		this.whizzes = this.whizzes + 1;
		return;
	}

	internal int <Whiz>g__Shoot|1(Vector3 offset, bool own)
	{
		int iVar1;
		Il2CppObject *pIVar2;
		System_Object_array *parameters;
		long lVar3;
		undefined8 uVar4;
		System_Reflection_FieldInfo_o *pSVar5;
		System_Reflection_MethodInfo_o *__this_00;
		Wardraft_Weapons_Bullet_o *pWVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		float fStack_a0;
		float fStack_9c;
		float fStack_98;
		float fStack_90;
		float fStack_8c;
		float fStack_88;

		pSVar5 = this.fWhizzed;
		pWVar6 = this.b;
		fStack_90 = (float)CONCAT31(fStack_90._1_3_,own);
		pIVar2 = func_0x02600b74(bool_TypeInfo,&fStack_90);
		if (pSVar5 != null) {
			System_Reflection_FieldInfo.SetValue(pSVar5,pWVar6,pIVar2);
			pSVar5 = this.fSteps;
			if (pSVar5 != null) {
				pWVar6 = this.b;
				fStack_90 = 1.4013e-45;
				pIVar2 = func_0x02600b74(int_TypeInfo,&fStack_90);
				System_Reflection_FieldInfo.SetValue(pSVar5,pWVar6,pIVar2);
			}
			if (this.head != null) {
				iVar1 = this.whizzes;
				UVar7 = UnityEngine_Transform.get_position(this.head);
				if (this.head != null) {
					UVar8 = UnityEngine_Transform.get_forward(this.head);
					if (this.head != null) {
						UVar9 = UnityEngine_Transform.get_forward(this.head);
						__this_00 = this.check;
						pWVar6 = this.b;
						parameters = func_0x02600adc(object___TypeInfo,2);
						fStack_90 = offset.x + (UVar7.x - UVar8.x * 6.0);
						fStack_8c = offset.y + (UVar7.y - UVar8.y * 6.0);
						fStack_88 = offset.z + (UVar7.z - UVar8.z * 6.0);
						pIVar2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_90);
						if (parameters != null) {
							if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((parameters.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_028df0ec:
								uVar4 = func_0x02600cac();
								FUN_02600b5c(uVar4,0);
							}
							if ((int)parameters.Length != 0) {
								parameters[0] = pIVar2;
								func_0x026009b8(parameters.m_Items,pIVar2);
								fStack_a0 = offset.x + UVar7.x + UVar9.x * 6.0;
								fStack_9c = offset.y + UVar7.y + UVar9.y * 6.0;
								fStack_98 = offset.z + UVar7.z + UVar9.z * 6.0;
								pIVar2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_a0);
								if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((parameters.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_028df0ec;
								if (1 < (uint)parameters.Length) {
									parameters[1] = pIVar2;
									func_0x026009b8(parameters.m_Items + 1,pIVar2);
									if (__this_00 != null) {
										System_Reflection_MethodBase.Invoke(__this_00,pWVar6, parameters);
										return this.whizzes - iVar1;
									}
									goto LAB_028df0e4;
								}
							}
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_028df0e4:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private struct AudioSelfTest.<>c__DisplayClass29_0 // TypeDefIndex: 778
{
	// Fields
	public WinterAmbience amb; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class AudioSelfTest.<>c__DisplayClass29_1 // TypeDefIndex: 779
{
	// Fields
	public MapOpening o; // 0x10
	public Vector3 deep; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Openings>b__9(MapOpening x)
	{
		bool bVar1;
		Wardraft_Maps_MapOpening_o *y;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		y = this.o;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,y);
		if (bVar1) {
			UVar5 = Wardraft_Maps_MapOpening.ClosestPoint(x,this.deep);
			fVar2 = (this.deep).x;
			fVar3 = (this.deep).y;
			fVar4 = (this.deep).z;
			fVar2 = UVar5.x - fVar2;
			fVar3 = UVar5.y - fVar3;
			fVar4 = UVar5.z - fVar4;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = SQRT(fVar2 * fVar2 + fVar3 * fVar3 + fVar4 * fVar4) < 4.5;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class AudioSelfTest.<>c__DisplayClass31_0 // TypeDefIndex: 780
{
	// Fields
	[TupleElementNames(new[] { "c", "p" })]
	public List<ValueTuple<AudioClip, float>> heard; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <OneImpactClip>b__0(AudioSource src, SoundSet set)
	{
		uint uVar1;
		System_ValueTuple_object__float__o item;
		MethodInfo *pMVar2;
		UnityEngine_AudioClip_o *item1;
		System_ValueTuple_AudioClip__float__array *pSVar3;
		System_Collections_Generic_List_ValueTuple_AudioClip__float___o *__this_00;
		float item2;
		System_ValueTuple_object__float__o SStack_40;

		if (src != null) {
			__this_00 = this.heard;
			item1 = UnityEngine_AudioSource.get_clip(src);
			item2 = UnityEngine_AudioSource.get_pitch(src);
			SStack_40.Item1 = 0x0;
			SStack_40.Item2 = 0.0;
			SStack_40._12_4_ = 0;
			System_ValueTuple<object,_float>.ctor(&SStack_40,item1,item2, Method_System_ValueTuple<AudioClip,_float>__ctor__);
			pMVar2 = Method_System_Collections_Generic_List<ValueTuple<AudioClip,_float>>_Add__;
			if (__this_00 != null) {
				item.Item2 = SStack_40.Item2;
				item._12_4_ = SStack_40._12_4_;
				item.Item1 = SStack_40.Item1;
				pSVar3 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar3 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar3.Length) {
						__this_00._size = uVar1 + 1;
						pSVar3[(int)uVar1].Item1 = SStack_40.Item1;
						pSVar3[(int)uVar1].Item2 = SStack_40.Item2;
						*(undefined4 *)&pSVar3[(int)uVar1].field_0xc = SStack_40._12_4_;
						func_0x026009b8(pSVar3.m_Items + (int)uVar1,0);
					}
					else {
						System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(__this_00,item, *(MethodInfo_346260C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class AudioSelfTest.<>c__DisplayClass34_0 // TypeDefIndex: 781
{
	// Fields
	public WinterAmbience amb; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <GeneratorHumsOnGenerators>b__0(AudioSource s)
	{
		byte bVar1;
		bool bVar2;
		UnityEngine_AudioClip_o *pUVar3;
		UnityEngine_AudioClip_o *pUVar4;

		if (s != null) {
			pUVar3 = UnityEngine_AudioSource.get_clip(s);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar2) {
				return false;
			}
			pUVar3 = UnityEngine_AudioSource.get_clip(s);
			if (this.amb != null) {
				pUVar4 = this.amb.generatorLoop;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar3 == 0x0 && pUVar4 == null) {
					bVar1 = 1;
				}
				else {
					if (pUVar4 == null) {
						pUVar4 = pUVar3;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					else {
						if (pUVar3 != null) {
							bVar1 = pUVar3 == pUVar4;
							goto LAB_05467224;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					bVar1 = FUN_05467298(pUVar4);
					bVar1 = bVar1 ^ 1;
				}
		LAB_05467224:
				return (bool)(bVar1 & 1);
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class AudioSelfTest.<>c__DisplayClass37_0 // TypeDefIndex: 782
{
	// Fields
	public float mx; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <AttackMs>b__0(float v)
	{
		return this.mx * 0.1 < v;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class AudioSelfTest.<>c__DisplayClass38_0 // TypeDefIndex: 783
{
	// Fields
	public List<AudioClip> heard; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <SoftImpacts>b__3(AudioSource s, SoundSet set)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		UnityEngine_AudioClip_o **ppUVar6;
		UnityEngine_AudioClip_o *pUVar7;
		UnityEngine_AudioClip_array *pUVar8;
		System_Collections_Generic_List_AudioClip__o *pSVar9;

		if (s != null) {
			pSVar9 = this.heard;
			pUVar7 = UnityEngine_AudioSource.get_clip(s);
			pMVar5 = Method_System_Collections_Generic_List<AudioClip>_Add__;
			if (pSVar9 != null) {
				pUVar8 = pSVar9._items;
				pSVar9._version = pSVar9._version + 1;
				if (pUVar8 != null) {
					uVar2 = pSVar9._size;
					if (uVar2 < (uint)pUVar8.Length) {
						pSVar9._size = uVar2 + 1;
						ppUVar6 = pUVar8.m_Items + (int)uVar2;
						*ppUVar6 = pUVar7;
					}
					else {
						uVar2 = pSVar9._size;
						FUN_03655e08(pSVar9,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pUVar8 = pSVar9._items;
						pSVar9._size = uVar2 + 1;
						ppUVar6 = pUVar8.m_Items + (int)uVar2;
						*ppUVar6 = pUVar7;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar4) {
								*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class AudioSelfTest.<>c__DisplayClass38_1 // TypeDefIndex: 784
{
	// Fields
	public MeshRenderer r; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <SoftImpacts>b__12(string n)
	{
		undefined1 uVar1;
		System_String_o *pSVar2;
		long *plVar3;
		undefined8 uVar4;
		undefined8 uVar5;

		if (n == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
			uVar4 = func_0x02600c80();
			uVar5 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar4,uVar5,0);
			uVar5 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar4,uVar5);
		}
		if (n == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar4 = func_0x02600c80();
			uVar5 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar4,uVar5,0);
			uVar5 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar4,uVar5);
		}
		if ((pSVar2 == n) || (n._stringLength == 0)) {
			return true;
		}
		if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		plVar3 = (long *)FUN_04b03eb8(0);
		if ((plVar3 != (long *)0x0) && (plVar3 = (long *)(**(code **)(*plVar3 + 0x1f8))(plVar3,*(undefined8 *)(*plVar3 + 0x200)), plVar3 != (long *)0x0)) {
			uVar1 = (**(code **)(*plVar3 + 0x1c8))(plVar3,pSVar2,n,0,*(undefined8 *)(*plVar3 + 0x1d0));
			return (bool)uVar1;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class AudioSelfTest.<Clips>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 785
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WinterAmbience amb; // 0x20
	public AudioSelfTest <>4__this; // 0x28
	private int <guns>5__2; // 0x30
	private List<AudioClip> <fresh>5__3; // 0x38
	private int <nulls>5__4; // 0x40
	private GameObject <go>5__5; // 0x48
	private AudioSource <src>5__6; // 0x50
	private int <played>5__7; // 0x58
	private int <stereo>5__8; // 0x5C
	private List<string> <bad>5__9; // 0x60
	private List.Enumerator<AudioClip> <>7__wrap9; // 0x68
	private AudioClip <c>5__11; // 0x80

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
		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		ushort uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		Wardraft_Dev_AudioSelfTest__Clips_d__21_o *pWVar5;
		bool bVar6;
		int iVar7;
		System_Collections_Generic_List_object__o *__this_00;
		Wardraft_Dev_AudioSelfTest_c *method_00;
		System_Collections_Generic_IEnumerable_GunData__o *pSVar8;
		VirtualInvokeData *pVVar9;
		long *plVar10;
		undefined8 *puVar11;
		long lVar12;
		Wardraft_Audio_SurfaceAudio_o *__this_01;
		System_Array_o *array;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar13;
		System_Func_AudioClip__bool__o **ppSVar14;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar15;
		System_Collections_Generic_List_AudioClip__o *pSVar16;
		UnityEngine_GameObject_o *__this_02;
		UnityEngine_AudioSource_o *pUVar17;
		System_Collections_Generic_List_string__o *pSVar18;
		Il2CppObject *pIVar19;
		Il2CppObject *arg2;
		System_String_o *pSVar20;
		System_Collections_Generic_IEnumerable_string__o *values;
		System_String_o *pSVar21;
		MethodInfo *extraout_x1;
		UnityEngine_AudioClip_o *pUVar22;
		UnityEngine_AudioClip_array *collection;
		System_Collections_Generic_IEnumerable_T__o *collection_00;
		Il2CppObject *pIVar23;
		MethodInfo *method_01;
		System_Object_array *pSVar24;
		System_String_array *pSVar25;
		System_Collections_Generic_IEnumerable_GunData__c *pSVar26;
		long lVar27;
		ulong uVar28;
		Wardraft_Dev_AudioSelfTest_o *__this_03;
		ulong uVar29;
		int *piVar30;
		UnityEngine_Object_o *pUVar31;
		System_Collections_Generic_List_AudioClip__o **ppSVar32;
		System_Func_AudioClip__bool__o *pSVar33;
		Wardraft_Dev_AudioSelfTest___c_o *pWVar34;
		float fVar35;
		int iStack_b4;
		int iStack_b0;
		int iStack_ac;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		System_Collections_Generic_List_T__o *apSStack_90 [2];
		UnityEngine_AudioClip_o *pUStack_80;
		undefined8 uStack_78;
		Wardraft_Dev_AudioSelfTest__Clips_d__21_o **ppWStack_70;
		Wardraft_Dev_AudioSelfTest__Clips_d__21_o *pWStack_68;

		pWStack_68 = this;
		ppWStack_70 = &pWStack_68;
		uStack_78 = 0;
		__this_03 = this.__4__this;
		if (this.__1__state != 1) {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<AudioClip>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<AudioClip>__ctor__);
			pMVar4 = Method_System_Collections_Generic_List<AudioClip>_Add__;
			pUVar22 = pWStack_68.amb.windLoop;
			pSVar24 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar3 = __this_00._size;
			if (uVar3 < (uint)pSVar24.Length) {
				__this_00._size = uVar3 + 1;
				pSVar24[(int)uVar3] = pUVar22;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(__this_00,pUVar22, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
			}
			pMVar4 = Method_System_Collections_Generic_List<AudioClip>_Add__;
			pUVar22 = pWStack_68.amb.indoorLoop;
			pSVar24 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar3 = __this_00._size;
			if (uVar3 < (uint)pSVar24.Length) {
				__this_00._size = uVar3 + 1;
				pSVar24[(int)uVar3] = pUVar22;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(__this_00,pUVar22, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
			}
			pMVar4 = Method_System_Collections_Generic_List<AudioClip>_Add__;
			pUVar22 = pWStack_68.amb.generatorLoop;
			pSVar24 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar3 = __this_00._size;
			if (uVar3 < (uint)pSVar24.Length) {
				__this_00._size = uVar3 + 1;
				pSVar24[(int)uVar3] = pUVar22;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(__this_00,pUVar22, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
			}
			pMVar4 = Method_System_Collections_Generic_List<AudioClip>_Add__;
			pUVar22 = pWStack_68.amb.buzzLoop;
			pSVar24 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar3 = __this_00._size;
			if (uVar3 < (uint)pSVar24.Length) {
				__this_00._size = uVar3 + 1;
				pSVar24[(int)uVar3] = pUVar22;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(__this_00,pUVar22, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
			}
			pMVar4 = Method_System_Collections_Generic_List<AudioClip>_Add__;
			pUVar22 = pWStack_68.amb.serverLoop;
			pSVar24 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar3 = __this_00._size;
			if (uVar3 < (uint)pSVar24.Length) {
				__this_00._size = uVar3 + 1;
				pSVar24[(int)uVar3] = pUVar22;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(__this_00,pUVar22, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
			}
			collection = pWStack_68.amb.gusts;
			if (collection == null) {
				collection = func_0x02600adc(UnityEngine_AudioClip___TypeInfo);
			}
			System_Collections_Generic_List<object>.AddRange(__this_00,collection, Method_System_Collections_Generic_List<AudioClip>_AddRange__);
			pWStack_68._guns_5__2 = 0;
			method_00 = Wardraft_Dev_AudioSelfTest_TypeInfo;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			pSVar8 = Wardraft_Dev_AudioSelfTest.Guns(method_00);
			pSVar26 = pSVar8.klass;
			uVar2._0_1_ = (pSVar26._2).rank;
			uVar2._1_1_ = (pSVar26._2).minimumAlignment;
			uVar29 = (ulong)uVar2;
			if (uVar29 != 0) {
				piVar30 = &((pSVar26._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar30 + -2)).interfaceType == System_Collections_Generic_IEnumerable<GunData>_TypeInfo) {
						pVVar9 = pSVar26.vtable + *piVar30;
						goto LAB_028dfb64;
					}
					uVar29 = uVar29 - 1;
					piVar30 = piVar30 + 4;
				} while (uVar29 != 0);
			}
			pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pSVar8,System_Collections_Generic_IEnumerable<GunData>_TypeInfo,0);
		LAB_028dfb64:
			plVar10 = (long *)(*pVVar9.methodPtr)(pSVar8,pVVar9.method);
			do {
				lVar27 = *plVar10;
				uVar29 = (ulong)*(ushort *)(lVar27 + 0x12e);
				if (uVar29 != 0) {
					piVar30 = (int *)(*(long *)(lVar27 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar30 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar11 = (undefined8 *)(lVar27 + (long)*piVar30 * 0x10 + 0x138);
							goto LAB_028dfbe4;
						}
						uVar29 = uVar29 - 1;
						piVar30 = piVar30 + 4;
					} while (uVar29 != 0);
				}
				puVar11 = (undefined8 *)func_0x025e35b8(plVar10,System_Collections_IEnumerator_TypeInfo,0);
		LAB_028dfbe4:
				uVar29 = (*(code *)*puVar11)(plVar10,puVar11[1]);
				if ((uVar29 & 1) == 0) {
					if (plVar10 == (long *)0x0) goto LAB_028dff1c;
					lVar27 = *plVar10;
					uVar29 = (ulong)*(ushort *)(lVar27 + 0x12e);
					if (uVar29 == 0) goto LAB_028dfef4;
					piVar30 = (int *)(*(long *)(lVar27 + 0xb0) + 8);
					goto LAB_028dfedc;
				}
				lVar27 = *plVar10;
				uVar29 = (ulong)*(ushort *)(lVar27 + 0x12e);
				if (uVar29 != 0) {
					piVar30 = (int *)(*(long *)(lVar27 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_GunData__c **)(piVar30 + -2) == System_Collections_Generic_IEnumerator<GunData>_TypeInfo) {
							puVar11 = (undefined8 *)(lVar27 + (long)*piVar30 * 0x10 + 0x138);
							goto LAB_028dfc40;
						}
						uVar29 = uVar29 - 1;
						piVar30 = piVar30 + 4;
					} while (uVar29 != 0);
				}
				puVar11 = (undefined8 *) func_0x025e35b8(plVar10,System_Collections_Generic_IEnumerator<GunData>_TypeInfo,0);
		LAB_028dfc40:
				lVar27 = (*(code *)*puVar11)(plVar10,puVar11[1]);
				pWStack_68._guns_5__2 = pWStack_68._guns_5__2 + 1;
				collection_00 = *(System_Collections_Generic_IEnumerable_T__o **)(lVar27 + 0x98);
				if (collection_00 == null) {
					collection_00 =  func_0x02600adc(UnityEngine_AudioClip___TypeInfo);
				}
				System_Collections_Generic_List<object>.AddRange(__this_00,collection_00, Method_System_Collections_Generic_List<AudioClip>_AddRange__);
				pMVar4 = Method_System_Collections_Generic_List<AudioClip>_Add__;
				pIVar23 = *(Il2CppObject **)(lVar27 + 0xc0);
				pSVar24 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				uVar3 = __this_00._size;
				if (uVar3 < (uint)pSVar24.Length) {
					__this_00._size = uVar3 + 1;
					pSVar24[(int)uVar3] = pIVar23;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_00,pIVar23, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
				pMVar4 = Method_System_Collections_Generic_List<AudioClip>_Add__;
				pIVar23 = *(Il2CppObject **)(lVar27 + 200);
				pSVar24 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				uVar3 = __this_00._size;
				if (uVar3 < (uint)pSVar24.Length) {
					__this_00._size = uVar3 + 1;
					pSVar24[(int)uVar3] = pIVar23;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_00,pIVar23, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
				pMVar4 = Method_System_Collections_Generic_List<AudioClip>_Add__;
				pIVar23 = *(Il2CppObject **)(lVar27 + 0xd8);
				pSVar24 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				uVar3 = __this_00._size;
				if (uVar3 < (uint)pSVar24.Length) {
					__this_00._size = uVar3 + 1;
					pSVar24[(int)uVar3] = pIVar23;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_00,pIVar23, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
				lVar12 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,3);
				*(undefined8 *)(lVar12 + 0x20) = *(undefined8 *)(lVar27 + 0x100);
				func_0x026009b8();
				*(undefined8 *)(lVar12 + 0x28) = *(undefined8 *)(lVar27 + 0x108);
				func_0x026009b8();
				*(undefined8 *)(lVar12 + 0x30) = *(undefined8 *)(lVar27 + 0x110);
				func_0x026009b8();
				if (0 < (int)*(ulong *)(lVar12 + 0x18)) {
					uVar29 = 0;
					uVar28 = *(ulong *)(lVar12 + 0x18) & 0xffffffff;
					do {
						pUVar31 = *(UnityEngine_Object_o **)(lVar12 + 0x20 + uVar29 * 8);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Inequality(pUVar31,null);
						pMVar4 = Method_System_Collections_Generic_List<AudioClip>_Add__;
						if (bVar6) {
							pSVar24 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							uVar3 = __this_00._size;
							if (uVar3 < (uint)pSVar24.Length) {
								__this_00._size = uVar3 + 1;
								pSVar24[(int)uVar3] = pUVar31;
								func_0x026009b8(pSVar24.m_Items + (int)uVar3,pUVar31);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(__this_00,pUVar31, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar28 = (ulong)*(uint *)(lVar12 + 0x18);
						uVar29 = uVar29 + 1;
					} while ((long)uVar29 < (long)(int)*(uint *)(lVar12 + 0x18));
				}
			} while( true );
		}
		this.__1__state = -3;
		if (this._src_5__6 == null) {
			ThrowNullReferenceException(0,method);
		}
		bVar6 = UnityEngine_AudioSource.get_isPlaying(this._src_5__6);
		if (bVar6) {
			fVar35 = UnityEngine_AudioClip.get_length(pWStack_68._c_5__11);
			if (fVar35 <= 0.05) goto LAB_028df85c;
			pWStack_68._played_5__7 = pWStack_68._played_5__7 + 1;
		}
		else {
		LAB_028df85c:
			pSVar18 = pWStack_68._bad_5__9;
			pSVar20 = UnityEngine_Object.get_name(pWStack_68._c_5__11);
			pMVar4 = Method_System_Collections_Generic_List<string>_Add__;
			pSVar25 = pSVar18._items;
			pSVar18._version = pSVar18._version + 1;
			uVar3 = pSVar18._size;
			if (uVar3 < (uint)pSVar25.Length) {
				pSVar18._size = uVar3 + 1;
				pSVar25[(int)uVar3] = pSVar20;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSVar18,pSVar20, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
			}
		}
		UnityEngine_AudioSource.Stop(pWStack_68._src_5__6);
		pWStack_68._c_5__11 = 0x0;
		func_0x026009b8(&pWStack_68._c_5__11,0);
		LAB_028e02b4:
		bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&pWStack_68.__7__wrap9,  Method_System_Collections_Generic_List_Enumerator<AudioClip>_MoveNext__);
		if (bVar6) {
			pWStack_68._c_5__11 = (pWStack_68.__7__wrap9)._current;
			func_0x026009b8();
			iVar7 = UnityEngine_AudioClip.get_loadState(pWStack_68._c_5__11);
			if (iVar7 != 2) {
				UnityEngine_AudioClip.LoadAudioData(pWStack_68._c_5__11);
			}
			iVar7 = UnityEngine_AudioClip.get_channels(pWStack_68._c_5__11);
			if (iVar7 != 1) {
				pWStack_68._stereo_5__8 = pWStack_68._stereo_5__8 + 1;
			}
			UnityEngine_AudioSource.set_clip(pWStack_68._src_5__6,pWStack_68._c_5__11);
			UnityEngine_AudioSource.Play(pWStack_68._src_5__6);
			pWStack_68.__2__current = 0x0;
			func_0x026009b8(&pWStack_68.__2__current,0);
			pWStack_68.__1__state = 1;
			return true;
		}
		Wardraft_Dev_AudioSelfTest_<Clips>d__21.<>m__Finally1(pWStack_68,method_01);
		(pWStack_68.__7__wrap9)._list = 0x0;
		(pWStack_68.__7__wrap9)._index = 0;
		(pWStack_68.__7__wrap9)._version = 0;
		(pWStack_68.__7__wrap9)._current = 0x0;
		pUVar31 = pWStack_68._go_5__5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(pUVar31);
		if (pWStack_68._nulls_5__4 == 0) {
			bVar6 = 9 < pWStack_68._guns_5__2;
		}
		else {
			bVar6 = false;
		}
		apSStack_90[0] =  CONCAT44(apSStack_90[0]._4_4_,pWStack_68._fresh_5__3._size);
		pIVar23 = func_0x02600b74(int_TypeInfo,apSStack_90);
		SStack_a8._list._0_4_ = pWStack_68._guns_5__2;
		pIVar19 = func_0x02600b74(int_TypeInfo,&SStack_a8);
		iStack_ac = pWStack_68._nulls_5__4;
		arg2 = func_0x02600b74(int_TypeInfo,&iStack_ac);
		pSVar20 = System_String.Format("A. {0} sounds assigned ({1} guns with tails / distant layers, {2} empty slots)",pIVar23,pIVar19,arg2);
		Wardraft_Dev_AudioSelfTest.Check(__this_03,bVar6,pSVar20,arg2);
		if (pWStack_68._fresh_5__3 != null) {
			iVar7 = pWStack_68._played_5__7;
			iVar1 = pWStack_68._fresh_5__3._size;
			iStack_b0 = iVar7;
			pIVar23 = func_0x02600b74(int_TypeInfo,&iStack_b0);
			iStack_b4 = pWStack_68._fresh_5__3._size;
			pIVar19 = func_0x02600b74(int_TypeInfo,&iStack_b4);
			pSVar20 = "A. every sound plays: {0} / {1} {2}";
			pSVar18 = pWStack_68._bad_5__9;
			if (pSVar18 != null) {
				pSVar21 = "";
				if (0 < pSVar18._size) {
					values =  System_Linq_Enumerable.Take<object>(pSVar18,6, Method_System_Linq_Enumerable_Take<string>__);
					pSVar21 = System_String.Join(", ",values);
					pSVar21 = System_String.Concat("(not: ",pSVar21,")");
				}
				pSVar20 = System_String.Format(pSVar20,pIVar23,pIVar19,pSVar21);
				Wardraft_Dev_AudioSelfTest.Check(__this_03,iVar7 == iVar1,pSVar20,pSVar21);
				iVar7 = pWStack_68._stereo_5__8;
				apSStack_90[0] = CONCAT44(apSStack_90[0]._4_4_,iVar7);
				pIVar23 = func_0x02600b74(int_TypeInfo,apSStack_90);
				pSVar20 = System_String.Format("A. every 3D sound is mono ({0} stereo)",pIVar23);
				Wardraft_Dev_AudioSelfTest.Check(__this_03,iVar7 == 0,pSVar20,pSVar21);
				return false;
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar29 = uVar29 - 1;
			piVar30 = piVar30 + 4;
			if (uVar29 == 0) break;
		LAB_028dfedc:
			if (*(System_IDisposable_c **)(piVar30 + -2) == System_IDisposable_TypeInfo) {
				puVar11 = (undefined8 *)(lVar27 + (long)*piVar30 * 0x10 + 0x138);
				goto LAB_028dff10;
			}
		}
		LAB_028dfef4:
		puVar11 = (undefined8 *)func_0x025e35b8(plVar10,System_IDisposable_TypeInfo,0);
		LAB_028dff10:
		(*(code *)*puVar11)(plVar10,puVar11[1]);
		LAB_028dff1c:
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Audio_SurfaceAudio.Get();
		array = func_0x02600adc(Wardraft_Effects_SurfaceType___TypeInfo,6);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_5907ADC3B77EDD20447033BA9E69817154016E7CD5B50E584B5209AB510E2537);
		if (0 < (int)*(ulong *)(array + 0x18)) {
			uVar29 = 0;
			uVar28 = *(ulong *)(array + 0x18) & 0xffffffff;
			do {
				iVar7 = *(int *)(array + uVar29 * 4 + 0x20);
				pWVar13 = Wardraft_Audio_SurfaceAudio.Find(__this_01,iVar7);
				System_Collections_Generic_List<object>.AddRange(__this_00,pWVar13.tap.clips, Method_System_Collections_Generic_List<AudioClip>_AddRange__);
				pWVar13 = Wardraft_Audio_SurfaceAudio.Find(__this_01,iVar7);
				System_Collections_Generic_List<object>.AddRange(__this_00,pWVar13.impact.clips, Method_System_Collections_Generic_List<AudioClip>_AddRange__);
				uVar28 = (ulong)*(uint *)(array + 0x18);
				uVar29 = uVar29 + 1;
			} while ((long)uVar29 < (long)(int)*(uint *)(array + 0x18));
		}
		if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = pWStack_68;
		pSVar33 = Wardraft_Dev_AudioSelfTest_<>c.__9__21_0;
		if (pSVar33 == null) {
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar34 = Wardraft_Dev_AudioSelfTest_<>c.__9;
			pSVar33 =  func_0x02600c80(System_Func<AudioClip,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar33,pWVar34, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Clips>b__21_0__, 0x0);
			ppSVar14 = &Wardraft_Dev_AudioSelfTest_<>c.__9__21_0;
			*ppSVar14 = pSVar33;
			func_0x026009b8(ppSVar14,pSVar33);
		}
		pSVar15 = System_Linq_Enumerable.Where<object>(__this_00, pSVar33, Method_System_Linq_Enumerable_Where<AudioClip>__);
		pSVar15 = System_Linq_Enumerable.Distinct<object>(pSVar15, Method_System_Linq_Enumerable_Distinct<AudioClip>__);
		pSVar16 =  System_Linq_Enumerable.ToList<object>(pSVar15, Method_System_Linq_Enumerable_ToList<AudioClip>__);
		ppSVar32 = &pWVar5._fresh_5__3;
		*ppSVar32 = pSVar16;
		func_0x026009b8(ppSVar32);
		if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = pWStack_68;
		pSVar33 = Wardraft_Dev_AudioSelfTest_<>c.__9__21_1;
		if (pSVar33 == null) {
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar34 = Wardraft_Dev_AudioSelfTest_<>c.__9;
			pSVar33 =  func_0x02600c80(System_Func<AudioClip,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar33,pWVar34, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Clips>b__21_1__, 0x0);
			ppSVar14 = &Wardraft_Dev_AudioSelfTest_<>c.__9__21_1;
			*ppSVar14 = pSVar33;
			func_0x026009b8(ppSVar14,pSVar33);
		}
		iVar7 = System_Linq_Enumerable.Count<object>(__this_00, pSVar33, Method_System_Linq_Enumerable_Count<AudioClip>__);
		pWVar5._nulls_5__4 = iVar7;
		__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_02,"[AudioTestPlayer]");
		pWStack_68._go_5__5 = __this_02;
		func_0x026009b8(&pWStack_68._go_5__5,__this_02);
		pUVar17 =  UnityEngine_GameObject.AddComponent<object>(pWStack_68._go_5__5,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
		pWStack_68._src_5__6 = pUVar17;
		func_0x026009b8();
		UnityEngine_AudioSource.set_volume(pWStack_68._src_5__6,0.001);
		UnityEngine_AudioSource.set_spatialBlend(pWStack_68._src_5__6,0.0);
		pWStack_68._played_5__7 = 0;
		pWStack_68._stereo_5__8 = 0;
		pSVar18 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar18, Method_System_Collections_Generic_List<string>__ctor__);
		pWStack_68._bad_5__9 = pSVar18;
		func_0x026009b8(&pWStack_68._bad_5__9,pSVar18);
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,pWStack_68._fresh_5__3, Method_System_Collections_Generic_List<AudioClip>_GetEnumerator__);
		apSStack_90[0] = CONCAT44(SStack_a8._list._4_4_,(int)SStack_a8._list);
		apSStack_90[1] = SStack_a8._8_8_;
		pUStack_80 = SStack_a8._current;
		(pWStack_68.__7__wrap9)._current = SStack_a8._current;
		(pWStack_68.__7__wrap9)._index = SStack_a8._index;
		(pWStack_68.__7__wrap9)._version = SStack_a8._version;
		(pWStack_68.__7__wrap9)._list = apSStack_90[0];
		func_0x026009b8(&pWStack_68.__7__wrap9,0);
		pWStack_68.__1__state = -3;
		goto LAB_028e02b4;
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioSelfTest_<Clips>d__21_System_Collections_IEnumerator_Reset__);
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
private sealed class AudioSelfTest.<DopplerOff>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 786
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioSelfTest <>4__this; // 0x20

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
		UnityEngine_Camera_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_Object_array *source;
		System_Collections_Generic_IEnumerable_TSource__o *source_00;
		System_Collections_Generic_IEnumerable_TResult__o *source_01;
		System_Collections_Generic_List_TSource__o *source_02;
		System_Object_array *args;
		Il2CppObject *pIVar1;
		long lVar2;
		System_Collections_Generic_IEnumerable_string__o *values;
		System_String_o *pSVar3;
		undefined8 uVar4;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar5;
		Wardraft_Dev_AudioSelfTest___c_StaticFields *pWVar6;
		Wardraft_Dev_AudioSelfTest_o *__this_02;
		System_Func_AudioSource__bool__o *__this_03;
		Wardraft_Dev_AudioSelfTest___c_o *pWVar7;
		System_Func_AudioSource__string__o *__this_04;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o position;
		undefined4 uStack_68;
		undefined4 uStack_64;
		undefined4 uStack_58;
		undefined4 uStack_54;

		if (this.__1__state != 1) {
			if (this.__1__state != 0) {
				return false;
			}
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		this.__1__state = -1;
		pSVar3 = "";
		__this_02 = this.__4__this;
		__this_00 = UnityEngine_Camera.get_main();
		if ((__this_00 != null) && (__this_01 = UnityEngine_Component.get_transform(__this_00), __this_01 != null)) {
			UVar11 = UnityEngine_Transform.get_position(__this_01);
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar8 = (pUVar5.forwardVector).x;
			fVar9 = (pUVar5.forwardVector).y;
			fVar10 = (pUVar5.forwardVector).z;
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			position.y = UVar11.y + fVar9;
			position.x = UVar11.x + fVar8;
			position.z = UVar11.z + fVar10;
			Wardraft_Audio_SurfaceAudio.PlayTap(3,position,3.0,false);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			source = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<AudioSource>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			__this_03 = Wardraft_Dev_AudioSelfTest_<>c.__9__39_0;
			if (__this_03 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				pWVar7 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				__this_03 =  func_0x02600c80(System_Func<AudioSource,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(__this_03,pWVar7, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<DopplerOff>b__39_0__, 0x0);
				pWVar6 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
				pWVar6.__9__39_0 = __this_03;
				func_0x026009b8(&pWVar6.__9__39_0,__this_03);
			}
			source_00 = System_Linq_Enumerable.Where<object>(source, __this_03, Method_System_Linq_Enumerable_Where<AudioSource>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			__this_04 = Wardraft_Dev_AudioSelfTest_<>c.__9__39_1;
			if (__this_04 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				pWVar7 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				__this_04 =  func_0x02600c80(System_Func<AudioSource,_string>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_object>.ctor(__this_04,pWVar7, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<DopplerOff>b__39_1__, 0x0);
				pWVar6 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
				pWVar6.__9__39_1 = __this_04;
				func_0x026009b8(&pWVar6.__9__39_1,__this_04);
			}
			source_01 = System_Linq_Enumerable.Select<object,_object>(source_00,__this_04,  Method_System_Linq_Enumerable_Select<AudioSource,_string>__);
			source_02 = System_Linq_Enumerable.ToList<object>(source_01, Method_System_Linq_Enumerable_ToList<string>__);
			args = func_0x02600adc(object___TypeInfo,6);
			uStack_54 = 0xbf800000;
			pIVar1 = func_0x02600b74(float_TypeInfo,&uStack_54);
			if (args != null) {
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_028e100c:
					uVar4 = func_0x02600cac();
					FUN_02600b5c(uVar4,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar1;
					func_0x026009b8(args.m_Items,pIVar1);
					uStack_58 = 0;
					pIVar1 = func_0x02600b74(int_TypeInfo,&uStack_58);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_028e100c;
					if (1 < (uint)args.Length) {
						args[1] = pIVar1;
						func_0x026009b8(args.m_Items + 1,pIVar1);
						if ((pSVar3 != null) && (lVar2 = func_0x02600b70(pSVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_028e100c;
						if (2 < (uint)args.Length) {
							args[2] = pSVar3;
							func_0x026009b8(args.m_Items + 2,pSVar3);
							if (source == null) goto LAB_028e1008;
							uStack_64 = (undefined4)source.Length;
							pIVar1 = func_0x02600b74(int_TypeInfo,&uStack_64);
							if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_028e100c;
							if ((uint)args.Length < 4) goto LAB_028e1004;
							args[3] = pIVar1;
							func_0x026009b8(args.m_Items + 3,pIVar1);
							if (source_02 == null) goto LAB_028e1008;
							uStack_68 = *(undefined4 *)(source_02 + 0x18);
							pIVar1 = func_0x02600b74(int_TypeInfo,&uStack_68);
							if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_028e100c;
							if (4 < (uint)args.Length) {
								args[4] = pIVar1;
								func_0x026009b8(args.m_Items + 4,pIVar1);
								values =  System_Linq_Enumerable.Take<object>(source_02,5, Method_System_Linq_Enumerable_Take<string>__);
								pSVar3 = System_String.Join(", ",values);
								if ((pSVar3 != null) && (lVar2 = func_0x02600b70(pSVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_028e100c;
								if (5 < (uint)args.Length) {
									args[5] = pSVar3;
									func_0x026009b8(args.m_Items + 5,pSVar3);
									pSVar3 = System_String.Format("K. doppler off: project Doppler Factor {0}, prefab sources with doppler {1} {2}, live sources {3} ({4} with doppler: {5})",args);
									if (__this_02 != null) {
										Wardraft_Dev_AudioSelfTest.Check(__this_02,false,pSVar3,in_x3);
										return false;
									}
									goto LAB_028e1008;
								}
							}
						}
					}
				}
		LAB_028e1004:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_028e1008:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioSelfTest_<DopplerOff>d__39_System_Collections_IEnumerator_Reset__);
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
private sealed class AudioSelfTest.<Firefight>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 787
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioSelfTest <>4__this; // 0x20
	[TupleElementNames(new[] { "a", "d", "next" })]
	private List<ValueTuple<GunAudio, GunData, float>> <guns>5__2; // 0x28
	private Vector3 <cam>5__3; // 0x30
	private int <maxVoices>5__4; // 0x3C
	private int <maxTails>5__5; // 0x40
	private int <maxDistant>5__6; // 0x44
	private int <maxShots>5__7; // 0x48
	private float <end>5__8; // 0x4C
	private float <nextCount>5__9; // 0x50
	private int <limit>5__10; // 0x54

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
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_Weapons_GunData_o *data;
		bool bVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		Wardraft_Dev_AudioSelfTest_c *method_00;
		System_Collections_Generic_IEnumerable_GunData__o *source;
		System_Collections_Generic_List_object__o *__this_00;
		System_Collections_Generic_List_ValueTuple_GunAudio__GunData__float___o *pSVar7;
		UnityEngine_Camera_o *__this_01;
		UnityEngine_Transform_o *pUVar8;
		System_Array_o *array;
		UnityEngine_GameObject_o *__this_02;
		Il2CppObject *pIVar9;
		Il2CppObject *item2;
		UnityEngine_Object_o *obj;
		System_Object_array *pSVar10;
		long lVar11;
		System_String_o *line;
		undefined8 uVar12;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		System_ValueTuple_GunAudio__GunData__float__array *pSVar13;
		Wardraft_Dev_AudioSelfTest_o *__this_03;
		UnityEngine_AudioSource_o *__this_04;
		uint uVar14;
		ulong uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o position;
		float fStack_14c;
		float afStack_148 [2];
		int aiStack_140 [3];
		undefined4 uStack_134;
		undefined1 auStack_130 [12];
		int iStack_124;
		UnityEngine_Component_o *pUStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined1 auStack_108 [16];
		UnityEngine_Component_o *pUStack_f8;
		undefined1 auStack_f0 [8];
		Wardraft_Weapons_GunData_o *pWStack_e8;
		UnityEngine_Component_o *pUStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined1 auStack_c0 [16];
		UnityEngine_Component_o *pUStack_b0;

		uStack_d0 = 0;
		pWStack_e8 = 0x0;
		auStack_f0 = (undefined1  [8])0x0;
		uStack_d8 = 0;
		pUStack_e0 = 0x0;
		iVar6 = this.__1__state;
		__this_03 = this.__4__this;
		if (iVar6 == 2) {
			this.__1__state = -1;
		}
		else {
			if (iVar6 != 1) {
				if (iVar6 != 0) {
					return false;
				}
				this.__1__state = -1;
				method_00 = Wardraft_Dev_AudioSelfTest_TypeInfo;
				if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
					method_00 =  func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
				}
				source = Wardraft_Dev_AudioSelfTest.Guns(method_00);
				__this_00 =  System_Linq_Enumerable.ToList<object>(source, Method_System_Linq_Enumerable_ToList<GunData>__);
				pSVar7 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<GunAudio,_GunData,_float>>_TypeInfo);
				System_Collections_Generic_List<ValueTuple<object,_object,_float>>.ctor(pSVar7,  Method_System_Collections_Generic_List<ValueTuple<GunAudio,_GunData,_float>>__ctor__);
				this._guns_5__2 = pSVar7;
				func_0x026009b8(&this._guns_5__2,pSVar7);
				__this_01 = UnityEngine_Camera.get_main();
				if ((__this_01 != null) && (pUVar8 = UnityEngine_Component.get_transform(__this_01), pUVar8 != null)) {
					UVar20 = UnityEngine_Transform.get_position(pUVar8);
					(this._cam_5__3).x = UVar20.x;
					(this._cam_5__3).y = UVar20.y;
					(this._cam_5__3).z = UVar20.z;
					array = func_0x02600adc(float___TypeInfo,6);
					System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_2E9541BF9FBD5E2AE8656182F342A5328A26EA328FF0EA714FF71ED9B0DB373C);
					if (array != null) {
						if (0 < *(int *)(array + 0x18)) {
							uVar15 = 0;
							do {
								__this_02 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(__this_02,"[FirefightGun]");
								if (__this_02 == null) goto LAB_028e1600;
								pUVar8 = UnityEngine_GameObject.get_transform(__this_02);
								if (*(uint *)(array + 0x18) <= uVar15) goto LAB_028e1c44;
								if (pUVar8 == null) goto LAB_028e1600;
								fVar17 = *(float *)(array + uVar15 * 4 + 0x20);
								fVar19 = (this._cam_5__3).z;
								iVar6 = (int)uVar15;
								func_0x05699b70((float)iVar6 * 60.0 * 0.017453292,afStack_148,&fStack_14c);
								UVar20.y = fVar17 * 0.0 + (this._cam_5__3).y;
								UVar20.z = afStack_148[0] * fVar17 + fVar19;
								UVar20.x = fStack_14c * fVar17 + (this._cam_5__3).x;
								UnityEngine_Transform.set_position(pUVar8,UVar20);
								pSVar7 = this._guns_5__2;
								pIVar9 = UnityEngine_GameObject.AddComponent<object>(__this_02,  Method_UnityEngine_GameObject_AddComponent<GunAudio>__);
								if (__this_00 == null) goto LAB_028e1600;
								iVar4 = __this_00._size;
								iVar5 = 0;
								if (iVar4 != 0) {
									iVar5 = iVar6 / iVar4;
								}
								item2 = System_Collections_Generic_List<object>.get_Item(__this_00,iVar6 - iVar5 * iVar4,  Method_System_Collections_Generic_List<GunData>_get_Item__);
								auStack_108._0_8_ = 0x0;
								auStack_108._8_8_ = 0x0;
								pUStack_f8 = 0x0;
								System_ValueTuple<object,_object,_float>.ctor(auStack_108,pIVar9,item2,0.0,  Method_System_ValueTuple<GunAudio,_GunData,_float>__ctor__);
								pMVar2 = Method_System_Collections_Generic_List<ValueTuple<GunAudio,_GunData,_float>>_Add__;
								if (pSVar7 == null) goto LAB_028e1600;
								auStack_c0._8_8_ = auStack_108._8_8_;
								auStack_c0._0_8_ = auStack_108._0_8_;
								pUStack_b0 = pUStack_f8;
								pSVar13 = pSVar7._items;
								pSVar7._version = pSVar7._version + 1;
								if (pSVar13 == null) goto LAB_028e1600;
								uVar1 = pSVar7._size;
								if (uVar1 < (uint)pSVar13.Length) {
									pSVar7._size = uVar1 + 1;
									*(UnityEngine_Component_o **)&pSVar13[(int)uVar1].Item3 = pUStack_f8;
									pSVar13[(int)uVar1].Item2 = auStack_108._8_8_;
									pSVar13[(int)uVar1].Item1 = auStack_108._0_8_;
									func_0x026009b8(pSVar13.m_Items + (int)uVar1,0);
								}
								else {
									stack0xfffffffffffffed8 = auStack_108._8_8_;
									auStack_130._0_8_ = auStack_108._0_8_;
									pUStack_120 = pUStack_f8;
									System_Collections_Generic_List<ValueTuple<object,_object,_float>>.AddWithResize(pSVar7, auStack_130, *(MethodInfo_3486278 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								uVar15 = uVar15 + 1;
							} while ((long)uVar15 < (long)*(int *)(array + 0x18));
						}
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						this.__1__state = 1;
						return true;
					}
				}
				goto LAB_028e1600;
			}
			this._maxDistant_5__6 = 0;
			this._maxShots_5__7 = 0;
			this.__1__state = -1;
			this._maxVoices_5__4 = 0;
			this._maxTails_5__5 = 0;
			fVar17 = UnityEngine_Time.get_time();
			this._end_5__8 = fVar17 + 4.0;
			this._nextCount_5__9 = 0.0;
			UnityEngine_AudioSettings.GetConfiguration(auStack_130);
			this._limit_5__10 = iStack_124;
		}
		fVar17 = UnityEngine_Time.get_time();
		pSVar7 = this._guns_5__2;
		if (fVar17 < this._end_5__8) {
			if (pSVar7 != null) {
				iVar6 = 0;
				do {
					if (pSVar7._size <= iVar6) {
						fVar17 = UnityEngine_Random.get_value();
						if (fVar17 < 0.08) {
							fVar17 = (this._cam_5__3).x;
							fVar19 = (this._cam_5__3).y;
							fVar18 = (this._cam_5__3).z;
							UVar20 = UnityEngine_Random.get_insideUnitSphere();
							if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							position.y = fVar19 + UVar20.y;
							position.x = fVar17 + UVar20.x;
							position.z = fVar18 + UVar20.z;
							Wardraft_Audio_SurfaceAudio.PlayTap(3,position,3.0,false);
						}
						fVar17 = UnityEngine_Time.get_time();
						if (fVar17 < this._nextCount_5__9) goto LAB_028e1934;
						fVar17 = UnityEngine_Time.get_time();
						this._nextCount_5__9 = fVar17 + 0.1;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar10 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<AudioSource>__);
						if (pSVar10 != null) {
							uVar1 = (uint)pSVar10.Length;
							if ((int)uVar1 < 1) {
								iVar6 = 0;
								goto LAB_028e18c8;
							}
							uVar14 = 0;
							iVar6 = 0;
							goto LAB_028e1778;
						}
						break;
					}
					System_Collections_Generic_List<ValueTuple<object,_object,_float>>.get_Item(auStack_130, pSVar7,iVar6,  Method_System_Collections_Generic_List<ValueTuple<GunAudio,_GunData,_float>>_get_Item__);
					data = stack0xfffffffffffffed8;
					uVar12 = auStack_130._0_8_;
					fVar17 = pUStack_120._0_4_;
					fVar19 = UnityEngine_Time.get_time();
					if (fVar17 <= fVar19) {
						if (uVar12 == null) break;
						Wardraft_Weapons_GunAudio.PlayShot(uVar12,data);
						pSVar7 = this._guns_5__2;
						fVar17 = UnityEngine_Time.get_time();
						auStack_c0._0_8_ = 0x0;
						auStack_c0._8_8_ = 0x0;
						pUStack_b0 = 0x0;
						System_ValueTuple<object,_object,_float>.ctor(auStack_c0,uVar12,data,fVar17 + 0.075,  Method_System_ValueTuple<GunAudio,_GunData,_float>__ctor__);
						if (pSVar7 ==  0x0) break;
						stack0xfffffffffffffed8 = auStack_c0._8_8_;
						auStack_130._0_8_ = auStack_c0._0_8_;
						pUStack_120 = pUStack_b0;
						System_Collections_Generic_List<ValueTuple<object,_object,_float>>.set_Item(pSVar7,iVar6, auStack_130,  Method_System_Collections_Generic_List<ValueTuple<GunAudio,_GunData,_float>>_set_Item__);
					}
					pSVar7 = this._guns_5__2;
					iVar6 = iVar6 + 1;
				} while (pSVar7 !=  0x0);
			}
		}
		else if (pSVar7 != null)
		{
			System_Collections_Generic_List<ValueTuple<object,_object,_float>>.GetEnumerator(auStack_130, pSVar7,  Method_System_Collections_Generic_List<ValueTuple<GunAudio,_GunData,_float>>_GetEnumerator__);
			pWStack_e8 = stack0xfffffffffffffed8;
			auStack_f0 = (undefined1  [8])auStack_130._0_8_;
			uStack_d8 = uStack_118;
			pUStack_e0 = pUStack_120;
			uStack_d0 = uStack_110;
			while( true ) {
				bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object,_float>>.MoveNext(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<GunAudio,_GunData,_float>>_MoveNext__);
				if (!bVar3) break;
				obj =  UnityEngine_Component.get_gameObject(pUStack_e0);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(obj);
			}
			System_Collections_Generic_List_Enumerator<ValueTuple<object,_object,_float>>.Dispose(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<GunAudio,_GunData,_float>>_Dispose__);
			if ((this._limit_5__10 < this._maxVoices_5__4) || (4 < this._maxTails_5__5)) {
				bVar3 = false;
			}
			else if (this._maxDistant_5__6 < 4) {
				bVar3 = this._maxShots_5__7 < 0xb;
			}
			else {
				bVar3 = false;
			}
			pSVar10 = func_0x02600adc(object___TypeInfo,8);
			auStack_130._0_4_ = this._maxVoices_5__4;
			pIVar9 = func_0x02600b74(int_TypeInfo,auStack_130);
			if (pSVar10 != null) {
				if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0))
				{
		LAB_028e1c4c:
					uVar12 = func_0x02600cac();
					FUN_02600b5c(uVar12,0);
				}
				if ((int)pSVar10.Length != 0) {
					pSVar10[0] = pIVar9;
					func_0x026009b8(pSVar10.m_Items,pIVar9);
					auStack_c0._0_4_ = this._limit_5__10;
					pIVar9 = func_0x02600b74(int_TypeInfo,auStack_c0);
					if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028e1c4c;
					if (1 < (uint)pSVar10.Length) {
						pSVar10[1] = pIVar9;
						func_0x026009b8(pSVar10.m_Items + 1,pIVar9);
						auStack_108._0_4_ = this._maxShots_5__7;
						pIVar9 = func_0x02600b74(int_TypeInfo,auStack_108);
						if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028e1c4c;
						if (2 < (uint)pSVar10.Length) {
							pSVar10[2] = pIVar9;
							func_0x026009b8(pSVar10.m_Items + 2,pIVar9);
							uStack_134 = 10;
							pIVar9 = func_0x02600b74(int_TypeInfo,&uStack_134);
							if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028e1c4c;
							if (3 < (uint)pSVar10.Length) {
								pSVar10[3] = pIVar9;
								func_0x026009b8(pSVar10.m_Items + 3,pIVar9);
								aiStack_140[2] = this._maxTails_5__5;
								pIVar9 = func_0x02600b74(int_TypeInfo,aiStack_140 + 2);
								if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028e1c4c;
								if (4 < (uint)pSVar10.Length) {
									pSVar10[4] = pIVar9;
									func_0x026009b8(pSVar10.m_Items + 4,pIVar9);
									aiStack_140[1] = 4;
									pIVar9 = func_0x02600b74(int_TypeInfo,aiStack_140 + 1);
									if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028e1c4c;
									if (5 < (uint)pSVar10.Length) {
										pSVar10[5] = pIVar9;
										func_0x026009b8(pSVar10.m_Items + 5,pIVar9);
										aiStack_140[0] = this._maxDistant_5__6;
										pIVar9 = func_0x02600b74(int_TypeInfo,aiStack_140);
										if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028e1c4c;
										if (6 < (uint)pSVar10.Length) {
											pSVar10[6] = pIVar9;
											func_0x026009b8(pSVar10.m_Items + 6,pIVar9);
											afStack_148[1] = 4.2039e-45;
											pIVar9 = func_0x02600b74(int_TypeInfo,afStack_148 + 1);
											if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028e1c4c;
											if (7 < (uint)pSVar10.Length) {
												pSVar10[7] = pIVar9;
												func_0x026009b8(pSVar10.m_Items + 7,pIVar9);
												line = System_String.Format("F. simulated firefight (6 guns at 800 rpm, 5-70 m, + taps + ambience, 4 s): at most {0} audible voices (limit {1} real voices); near shots {2} / {3}, tails {4} / {5}, distant {6} / {7}",pSVar10);
												if (__this_03 != null) {
													Wardraft_Dev_AudioSelfTest.Check(__this_03,bVar3,line,in_x3);
													return false;
												}
												goto LAB_028e1600;
											}
										}
									}
								}
							}
						}
					}
				}
		LAB_028e1c44:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_028e1600:
		ThrowNullReferenceException();
		LAB_028e1778:
		if (uVar1 <= uVar14) goto LAB_028e1c44;
		__this_04 = pSVar10[(int)uVar14];
		if (__this_04 == null) goto LAB_028e1600;
		bVar3 = UnityEngine_AudioSource.get_isPlaying(__this_04);
		if (((bVar3) && (fVar17 = UnityEngine_AudioSource.get_volume(__this_04), 0.001 <= fVar17)) && (bVar3 = UnityEngine_AudioSource.get_mute(__this_04), !bVar3)) {
			fVar17 = UnityEngine_AudioSource.get_spatialBlend(__this_04);
			if (0.5 < fVar17) {
				pUVar8 = UnityEngine_Component.get_transform(__this_04);
				if (pUVar8 == null) goto LAB_028e1600;
				UVar20 = UnityEngine_Transform.get_position(pUVar8);
				fVar17 = (this._cam_5__3).x;
				fVar19 = (this._cam_5__3).y;
				fVar18 = (this._cam_5__3).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar17 = UVar20.x - fVar17;
				fVar19 = UVar20.y - fVar19;
				fVar18 = UVar20.z - fVar18;
				fVar16 = UnityEngine_AudioSource.get_maxDistance(__this_04);
				if (fVar16 < SQRT(fVar17 * fVar17 + fVar19 * fVar19 + fVar18 * fVar18)) goto LAB_028e1860;
			}
			iVar6 = iVar6 + 1;
		}
		LAB_028e1860:
		uVar1 = (uint)pSVar10.Length;
		uVar14 = uVar14 + 1;
		if ((int)uVar1 <= (int)uVar14) {
		LAB_028e18c8:
			iVar5 = this._maxTails_5__5;
			iVar4 = this._maxVoices_5__4;
			if (this._maxVoices_5__4 <= iVar6) {
				iVar4 = iVar6;
			}
			this._maxVoices_5__4 = iVar4;
			if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = Wardraft_Weapons_GunAudio.get_ActiveEnvTails();
			iVar6 = this._maxDistant_5__6;
			if (iVar5 <= iVar4) {
				iVar5 = iVar4;
			}
			this._maxTails_5__5 = iVar5;
			iVar5 = Wardraft_Weapons_GunAudio.get_ActiveDistant();
			iVar4 = this._maxShots_5__7;
			if (iVar6 <= iVar5) {
				iVar6 = iVar5;
			}
			this._maxDistant_5__6 = iVar6;
			iVar6 = Wardraft_Weapons_GunAudio.get_ActiveShots();
			if (iVar4 <= iVar6) {
				iVar4 = iVar6;
			}
			this._maxShots_5__7 = iVar4;
		LAB_028e1934:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 2;
			return true;
		}
		goto LAB_028e1778;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioSelfTest_<Firefight>d__27_System_Collections_IEnumerator_Reset__);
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
private sealed class AudioSelfTest.<IndoorOutdoor>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 788
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MapDefinition map; // 0x20
	public WinterAmbience amb; // 0x28
	public AudioSelfTest <>4__this; // 0x30
	private Player <loco>5__2; // 0x38
	private MapBoundsGuard <guard>5__3; // 0x40
	private Vector3 <inside>5__4; // 0x48
	private Vector3 <outside>5__5; // 0x54
	private float <mid>5__6; // 0x60
	private GunData <data>5__7; // 0x68
	private GameObject <go>5__8; // 0x70
	private GunAudio <ga>5__9; // 0x78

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
		bool bVar2;
		Wardraft_Maps_MapDefinition_o *__this_00;
		System_Collections_IEnumerator_o *pSVar3;
		UnityEngine_AudioSource_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Camera_o *__this_01;
		Il2CppObject *pIVar6;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		Wardraft_Dev_AudioSelfTest_c *pWVar9;
		System_Collections_Generic_IEnumerable_GunData__o *pSVar10;
		System_Func_GunData__bool__o **ppSVar11;
		Wardraft_Weapons_GunData_o *pWVar12;
		UnityEngine_GameObject_o *__this_02;
		Il2CppObject *pIVar13;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar14;
		int iVar15;
		Wardraft_Maps_WinterAmbience_o *pWVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		Wardraft_Weapons_GunAudio_o *pWVar18;
		UnityEngine_Object_o *obj;
		Wardraft_Dev_AudioSelfTest_o *__this_03;
		Wardraft_Maps_MapBoundsGuard_o **ppWVar19;
		Wardraft_Maps_MapBoundsGuard_o *pWVar20;
		GorillaLocomotion_Player_o *pGVar21;
		System_Func_GunData__bool__o *__this_04;
		UnityEngine_GameObject_o **ppUVar22;
		Wardraft_Dev_AudioSelfTest___c_o *object;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined8 uVar25;
		undefined4 uVar26;
		float fVar27;
		undefined4 uVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		float fStack_74;
		float fStack_68;
		float fStack_64;

		if ((uint)this.__1__state < 5) {
			__this_03 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				this._loco_5__2 = GorillaLocomotion_Player._instance;
				func_0x026009b8(&this._loco_5__2);
				if (this.map != null) {
					pWVar20 =  UnityEngine_Component.GetComponent<object>(this.map,  Method_UnityEngine_Component_GetComponent<MapBoundsGuard>__);
					ppWVar19 = &this._guard_5__3;
					*ppWVar19 = pWVar20;
					func_0x026009b8(ppWVar19,pWVar20);
					pWVar20 = *ppWVar19;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar20,null);
					if (bVar2) {
						if (*ppWVar19 == null) goto code_r0x028e28a0;
						UnityEngine_Behaviour.set_enabled(*ppWVar19,false);
					}
					if ((this.map != null) && (pUVar5 = UnityEngine_Component.get_transform(this.map), pUVar5 != null)) {
						UVar31 = UnityEngine_Transform.TransformPoint(pUVar5,-6.0,1.6,26.0);
						__this_00 = this.map;
						(this._inside_5__4).x = UVar31.x;
						(this._inside_5__4).y = UVar31.y;
						(this._inside_5__4).z = UVar31.z;
						if ((__this_00 != null) && (pUVar5 = UnityEngine_Component.get_transform(__this_00), pUVar5 != null)) {
							UVar31 = UnityEngine_Transform.TransformPoint(pUVar5,0.0,1.6,0.0);
							(this._outside_5__5).x = UVar31.x;
							(this._outside_5__5).y = UVar31.y;
							(this._outside_5__5).z = UVar31.z;
							pGVar21 = this._loco_5__2;
							UVar31 = this._inside_5__4;
							if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar21,UVar31,0.0);
							pWVar9 = Wardraft_Dev_AudioSelfTest_TypeInfo;
							if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
								pWVar9 = func_0x02600b6c();
							}
							pSVar3 = Wardraft_Dev_AudioSelfTest.Wait(2.0,pWVar9);
							this.__2__current = pSVar3;
							func_0x026009b8(&this.__2__current,pSVar3);
							this.__1__state = 1;
							return true;
						}
					}
				}
		code_r0x028e28a0:
				ThrowNullReferenceException();
			case 1:
				pWVar16 = this.amb;
				this.__1__state = -1;
				if (pWVar16 == null) goto code_r0x028e28a0;
				if ((pWVar16._ListenerIndoors_k__BackingField == false) || (pWVar16.indoorAmount <= 0.95)) {
					bVar2 = false;
				}
				else {
					if (pWVar16.indoorBed == null) goto code_r0x028e28a0;
					fVar29 = UnityEngine_AudioSource.get_volume(pWVar16.indoorBed);
					if ((this.amb == null) || (pUVar4 = this.amb.outdoorBed, pUVar4 == null)) goto code_r0x028e28a0;
					fVar30 = UnityEngine_AudioSource.get_volume(pUVar4);
					pWVar16 = this.amb;
					bVar2 = fVar30 < fVar29;
					if (pWVar16 == null) goto code_r0x028e28a0;
				}
				fStack_64 = pWVar16.indoorAmount;
				pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_64);
				if ((this.amb == null) || (pUVar4 = this.amb.indoorBed, pUVar4 == null)) goto code_r0x028e28a0;
				fStack_68 = UnityEngine_AudioSource.get_volume(pUVar4);
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_68);
				if ((this.amb == null) || (pUVar4 = this.amb.outdoorBed, pUVar4 == null)) goto code_r0x028e28a0;
				fStack_74 = UnityEngine_AudioSource.get_volume(pUVar4);
				pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_74);
				pSVar8 = System_String.Format("C. inside Warehouse_1: indoor bed up (indoor {0:F2}, bed in {1:F2} / out {2:F2})",pIVar6,pIVar7,pIVar13);
				if (__this_03 == null) goto code_r0x028e28a0;
				Wardraft_Dev_AudioSelfTest.Check(__this_03,bVar2,pSVar8,pIVar13);
				pGVar21 = this._loco_5__2;
				UVar31 = this._outside_5__5;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar21,UVar31,0.0);
				if (this.amb == null) goto code_r0x028e28a0;
				fVar29 = this.amb.crossfade;
				pWVar9 = Wardraft_Dev_AudioSelfTest_TypeInfo;
				if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				pSVar3 = Wardraft_Dev_AudioSelfTest.Wait(fVar29 * 0.5,pWVar9);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar15 = 2;
				break;
			case 2:
				this.__1__state = -1;
				if (this.amb == null) goto code_r0x028e28a0;
				this._mid_5__6 = this.amb.indoorAmount;
				pWVar9 = Wardraft_Dev_AudioSelfTest_TypeInfo;
				if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar9 =  func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
				}
				pSVar3 = Wardraft_Dev_AudioSelfTest.Wait(2.0,pWVar9);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar15 = 3;
				break;
			case 3:
				pWVar16 = this.amb;
				this.__1__state = -1;
				if (pWVar16 == null) goto code_r0x028e28a0;
				if ((pWVar16._ListenerIndoors_k__BackingField != false) || (0.05 <= pWVar16.indoorAmount)) {
					bVar2 = false;
				}
				else {
					if (pWVar16.outdoorBed == null) goto code_r0x028e28a0;
					fVar29 = UnityEngine_AudioSource.get_volume(pWVar16.outdoorBed);
					if ((this.amb == null) || (pUVar4 = this.amb.indoorBed, pUVar4 == null)) goto code_r0x028e28a0;
					fVar30 = UnityEngine_AudioSource.get_volume(pUVar4);
					if (fVar29 <= fVar30) {
						bVar2 = false;
					}
					else if (this._mid_5__6 <= 0.15) {
						bVar2 = false;
					}
					else {
						bVar2 = this._mid_5__6 < 0.85;
					}
				}
				fStack_64 = this._mid_5__6;
				pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_64);
				if (this.amb == null) goto code_r0x028e28a0;
				fStack_68 = this.amb.indoorAmount;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_68);
				pMVar14 = 0x0;
				pSVar8 = System_String.Format("C. back outside: smooth crossfade to the wind bed (half-way {0:F2}, now {1:F2})",pIVar6,pIVar7);
				if (__this_03 == null) goto code_r0x028e28a0;
				Wardraft_Dev_AudioSelfTest.Check(__this_03,bVar2,pSVar8,pMVar14);
				pWVar20 = this._guard_5__3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar20,null);
				if (bVar2) {
					if (this._guard_5__3 == null) goto code_r0x028e28a0;
					UnityEngine_Behaviour.set_enabled(this._guard_5__3,true);
				}
				pWVar9 = Wardraft_Dev_AudioSelfTest_TypeInfo;
				if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_AudioSelfTest.Guns(pWVar9);
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				__this_04 = Wardraft_Dev_AudioSelfTest_<>c.__9__23_0;
				if (__this_04 == null) {
					if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
					}
					object = Wardraft_Dev_AudioSelfTest_<>c.__9;
					__this_04 =  func_0x02600c80(System_Func<GunData,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(__this_04,object, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<IndoorOutdoor>b__23_0__, 0x0);
					ppSVar11 = &Wardraft_Dev_AudioSelfTest_<>c.__9__23_0;
					*ppSVar11 = __this_04;
					func_0x026009b8(ppSVar11,__this_04);
				}
				pWVar12 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar10, __this_04,  Method_System_Linq_Enumerable_FirstOrDefault<GunData>__);
				if (pWVar12 == null) {
					pWVar9 = Wardraft_Dev_AudioSelfTest_TypeInfo;
					if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar9 = func_0x02600b6c();
					}
					pSVar10 = Wardraft_Dev_AudioSelfTest.Guns(pWVar9);
					pWVar12 =  System_Linq_Enumerable.First<object>(pSVar10, Method_System_Linq_Enumerable_First<GunData>__);
				}
				this._data_5__7 = pWVar12;
				func_0x026009b8();
				__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_02,"[TestGun]");
				ppUVar22 = &this._go_5__8;
				*ppUVar22 = __this_02;
				func_0x026009b8(ppUVar22,__this_02);
				if (*ppUVar22 == null) goto code_r0x028e28a0;
				pWVar18 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar22,  Method_UnityEngine_GameObject_AddComponent<GunAudio>__);
				this._ga_5__9 = pWVar18;
				func_0x026009b8();
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar15 = 4;
				break;
			case 4:
				this.__1__state = -1;
				if ((this._go_5__8 == null) || (pUVar5 = UnityEngine_GameObject.get_transform(this._go_5__8), pUVar5 == null)) goto code_r0x028e28a0;
				UnityEngine_Transform.set_position(pUVar5,this._inside_5__4);
				if (this._ga_5__9 == null) goto code_r0x028e28a0;
				Wardraft_Weapons_GunAudio.PlayShot(this._ga_5__9,this._data_5__7);
				if ((this._ga_5__9 == null) || (this._go_5__8 == null)) goto code_r0x028e28a0;
				bVar2 = this._ga_5__9._LastShotIndoors_k__BackingField;
				pUVar5 = UnityEngine_GameObject.get_transform(this._go_5__8);
				uVar26 = (this._outside_5__5).x;
				uVar28 = (this._outside_5__5).y;
				fVar29 = (this._outside_5__5).z;
				if (pUVar5 == null) goto code_r0x028e28a0;
				uVar25 = NEON_fmov(0x40400000,4);
				pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar23 = (pUVar17.rightVector).x;
				uVar24 = (pUVar17.rightVector).y;
				UVar31.z = fVar29 + (pUVar17.rightVector).z * 3.0;
				UVar31.x = (float)uVar26 + (float)uVar23 * (float)uVar25;
				UVar31.y = (float)uVar28 + (float)uVar24 * (float)((ulong)uVar25 >> 0x20);
				UnityEngine_Transform.set_position(pUVar5,UVar31);
				if (this._ga_5__9 == null) goto code_r0x028e28a0;
				Wardraft_Weapons_GunAudio.PlayShot(this._ga_5__9,this._data_5__7);
				pWVar18 = this._ga_5__9;
				if (pWVar18 == null) goto code_r0x028e28a0;
				bVar1 = pWVar18._LastShotIndoors_k__BackingField;
				fVar29 = pWVar18._LastDistantMix_k__BackingField;
				__this_01 = UnityEngine_Camera.get_main();
				if ((__this_01 == null) || (pUVar5 = UnityEngine_Component.get_transform(__this_01), pUVar5 == null)) goto code_r0x028e28a0;
				UVar31 = UnityEngine_Transform.get_position(pUVar5);
				if (this._go_5__8 == null) goto code_r0x028e28a0;
				pUVar5 = UnityEngine_GameObject.get_transform(this._go_5__8);
				if (pUVar5 == null) goto code_r0x028e28a0;
				pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
				value.z = UVar31.z + (pUVar17.forwardVector).z * 80.0;
				value.y = UVar31.y + (pUVar17.forwardVector).y * 80.0;
				value.x = UVar31.x + (pUVar17.forwardVector).x * 80.0;
				UnityEngine_Transform.set_position(pUVar5,value);
				if (this._ga_5__9 == null) goto code_r0x028e28a0;
				Wardraft_Weapons_GunAudio.PlayShot(this._ga_5__9,this._data_5__7);
				if ((this._ga_5__9 == null) || (this._go_5__8 == null)) goto code_r0x028e28a0;
				fVar30 = this._ga_5__9._LastDistantMix_k__BackingField;
				pUVar5 = UnityEngine_GameObject.get_transform(this._go_5__8);
				if (pUVar5 == null) goto code_r0x028e28a0;
				pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
				value_00.z = UVar31.z + (pUVar17.forwardVector).z * 47.0;
				value_00.y = UVar31.y + (pUVar17.forwardVector).y * 47.0;
				value_00.x = UVar31.x + (pUVar17.forwardVector).x * 47.0;
				UnityEngine_Transform.set_position(pUVar5,value_00);
				if (this._ga_5__9 == null) goto code_r0x028e28a0;
				Wardraft_Weapons_GunAudio.PlayShot(this._ga_5__9,this._data_5__7);
				if (this._ga_5__9 == null) goto code_r0x028e28a0;
				fVar27 = this._ga_5__9._LastDistantMix_k__BackingField;
				fStack_64 = (float)CONCAT31(fStack_64._1_3_,bVar2);
				pIVar6 = func_0x02600b74(bool_TypeInfo,&fStack_64);
				fStack_68 = (float)(CONCAT31(fStack_68._1_3_,bVar1) ^ 1);
				pIVar7 = func_0x02600b74(bool_TypeInfo,&fStack_68);
				pMVar14 = 0x0;
				pSVar8 = System_String.Format("C. a shot inside a building gets the indoor tail ({0}), outside the outdoor tail ({1})",pIVar6,pIVar7);
				if (__this_03 == null) goto code_r0x028e28a0;
				Wardraft_Dev_AudioSelfTest.Check(__this_03,bVar2 != false && bVar1 == false,pSVar8,pMVar14);
				bVar2 = false;
				if ((fVar29 < 0.01) && (0.99 < fVar30)) {
					if (fVar27 <= 0.2) {
						bVar2 = false;
					}
					else {
						bVar2 = fVar27 < 0.8;
					}
				}
				fStack_64 = fVar29;
				pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_64);
				fStack_68 = fVar27;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_68);
				fStack_74 = fVar30;
				pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_74);
				pSVar8 = System_String.Format("C. distant layer: 3 m {0:F2}, 47 m {1:F2} (crossfade), 80 m {2:F2} (only the far boom / crack)",pIVar6,pIVar7,pIVar13);
				if (__this_03 == null) goto code_r0x028e28a0;
				Wardraft_Dev_AudioSelfTest.Check(__this_03,bVar2,pSVar8,pIVar13);
				obj = this._go_5__8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(obj);
				goto LAB_028e2860;
			}
			this.__1__state = iVar15;
			bVar2 = true;
		}
		else {
		LAB_028e2860:
			bVar2 = false;
		}
		return bVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioSelfTest_<IndoorOutdoor>d__23_System_Collections_IEnumerator_Reset__);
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
private sealed class AudioSelfTest.<Openings>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 789
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WinterAmbience amb; // 0x20
	public MapDefinition map; // 0x28
	public AudioSelfTest <>4__this; // 0x30
	private AudioSelfTest.<>c__DisplayClass29_0 <>8__1; // 0x38
	private Player <loco>5__2; // 0x40
	private MapBoundsGuard <guard>5__3; // 0x48
	private MapOpening <door>5__4; // 0x50
	private Vector3 <inDir>5__5; // 0x58
	private Vector3 <c>5__6; // 0x64
	private List<string> <results>5__7; // 0x70
	private float <atDoor>5__8; // 0x78
	private float <at2>5__9; // 0x7C
	private float <at45>5__10; // 0x80
	private float <closed>5__11; // 0x84
	private float[] <>7__wrap11; // 0x88
	private int <>7__wrap12; // 0x90
	private float <d>5__14; // 0x94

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
		uint uVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		UnityEngine_AudioSource_o *pUVar9;
		MethodInfo *method_00;
		System_String_o *str1;
		Wardraft_Dev_AudioSelfTest_c *pWVar10;
		System_Collections_IEnumerator_o *pSVar11;
		System_Func_MapOpening__bool__o **ppSVar12;
		VirtualInvokeData *pVVar13;
		Wardraft_Maps_MapOpening_o **ppWVar14;
		Wardraft_Maps_MapDefinition_o *__this_00;
		System_Collections_Generic_IEnumerable_TSource__o *source;
		System_Func_MapOpening__float__o **ppSVar15;
		System_Linq_IOrderedEnumerable_TSource__o *pSVar16;
		undefined8 *puVar17;
		long *plVar18;
		UnityEngine_Transform_o *pUVar19;
		System_Func_object__bool__o *__this_01;
		System_Object_array *pSVar20;
		long lVar21;
		Il2CppObject *pIVar22;
		Il2CppObject *pIVar23;
		Il2CppObject *arg2;
		System_String_o *pSVar24;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar25;
		uint uVar26;
		Wardraft_Maps_WinterAmbience_o *pWVar27;
		Il2CppClass *pIVar28;
		UnityEngine_Vector3_StaticFields *pUVar29;
		System_String_array *pSVar30;
		ulong uVar31;
		System_Single_array *pSVar32;
		int *piVar33;
		GorillaLocomotion_Player_o *pGVar34;
		System_Collections_Generic_List_string__o *pSVar35;
		Wardraft_Maps_MapBoundsGuard_o *pWVar36;
		Wardraft_Maps_MapBoundsGuard_o **ppWVar37;
		Wardraft_Dev_AudioSelfTest___c__DisplayClass29_0_o *pWVar38;
		Wardraft_Maps_MapOpening_array *source_00;
		Wardraft_Maps_MapOpening_o *pWVar39;
		UnityEngine_AudioClip_o *pUVar40;
		System_Func_MapOpening__bool__o *pSVar41;
		Wardraft_Dev_AudioSelfTest___c_o *pWVar42;
		Wardraft_Dev_AudioSelfTest_o *__this_02;
		System_Func_MapOpening__float__o *__this_03;
		float fVar43;
		float fVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		undefined8 uVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		UnityEngine_Vector3_o UVar63;
		UnityEngine_Vector3_o UVar64;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o world;
		UnityEngine_Vector3_o world_00;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Vector3_o headPosition_00;
		UnityEngine_Quaternion_o rotation;
		int iStack_d4;
		int iStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		undefined8 uStack_c0;
		float fStack_b8;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;

		fStack_a8 = 0.0;
		fStack_b0 = 0.0;
		fStack_ac = 0.0;
		fStack_b8 = 0.0;
		uStack_c0 = 0;
		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			pWVar38 = &this.__8__1;
			pWVar38.amb = this.amb;
			this.__1__state = -1;
			func_0x026009b8(pWVar38);
			this._loco_5__2 = GorillaLocomotion_Player._instance;
			func_0x026009b8(&this._loco_5__2);
			if (this.map == null) goto code_r0x028e458c;
			pWVar36 =  UnityEngine_Component.GetComponent<object>(this.map,  Method_UnityEngine_Component_GetComponent<MapBoundsGuard>__);
			ppWVar37 = &this._guard_5__3;
			*ppWVar37 = pWVar36;
			func_0x026009b8(ppWVar37,pWVar36);
			pWVar36 = *ppWVar37;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar5) {
				if (*ppWVar37 == null) goto code_r0x028e458c;
				UnityEngine_Behaviour.set_enabled(*ppWVar37,false);
			}
			if (pWVar38.amb == null) goto code_r0x028e458c;
			pUVar40 = pWVar38.amb.indoorLoop;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar40,null);
			if (bVar5) {
				if ((pWVar38.amb == null) || (pUVar40 = pWVar38.amb.indoorLoop, pUVar40 == null)) goto code_r0x028e458c;
				pSVar24 = UnityEngine_Object.get_name(pUVar40);
				bVar5 = System_String.op_Equality(pSVar24,"Amb_RoomTone_Loop");
			}
			else {
				bVar5 = false;
			}
			if (pWVar38.amb == null) goto code_r0x028e458c;
			pUVar40 = pWVar38.amb.indoorLoop;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar40,null);
			pSVar24 = "H. indoor bed = room tone only, no wind in it (";
			str1 = "none";
			if (bVar4) {
				if ((pWVar38.amb == null) || (pUVar40 = pWVar38.amb.indoorLoop, pUVar40 == null)) goto code_r0x028e458c;
				str1 = UnityEngine_Object.get_name(pUVar40);
			}
			pMVar25 = 0x0;
			pSVar24 = System_String.Concat(pSVar24,str1,")");
			if (__this_02 == null) goto code_r0x028e458c;
			Wardraft_Dev_AudioSelfTest.Check(__this_02,bVar5,pSVar24,pMVar25);
			pWVar27 = pWVar38.amb;
			if (pWVar27 == null) goto code_r0x028e458c;
			fStack_c4 = pWVar27.windVolume;
			if (0.005 <= ABS(fStack_c4 + -0.24)) {
				bVar5 = false;
			}
			else {
				bVar5 = ABS(pWVar27.gustVolume + -0.2625) < 0.005;
			}
			pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			if (pWVar38.amb == null) goto code_r0x028e458c;
			fStack_c8 = pWVar38.amb.gustVolume;
			pIVar23 = func_0x02600b74(float_TypeInfo,&fStack_c8);
			pMVar25 = 0x0;
			pSVar24 = System_String.Format("H. wind / outdoor ambience lowered by 25% (wind {0:F3} = 0.75 x 0.32, gusts {1:F3} = 0.75 x 0.35)",pIVar22,pIVar23);
			Wardraft_Dev_AudioSelfTest.Check(__this_02,bVar5,pSVar24,pMVar25);
			if (pWVar38.amb == null) goto code_r0x028e458c;
			source_00 = pWVar38.amb.openings;
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar41 = Wardraft_Dev_AudioSelfTest_<>c.__9__29_0;
			if (pSVar41 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar42 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar41 =  func_0x02600c80(System_Func<MapOpening,_bool>_TypeInfo);
				pMVar25 = 0x0;
				System_Func<object,_bool>.ctor(pSVar41,pWVar42, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Openings>b__29_0__, 0x0);
				ppSVar12 = &Wardraft_Dev_AudioSelfTest_<>c.__9__29_0;
				*ppSVar12 = pSVar41;
				func_0x026009b8(ppSVar12,pSVar41);
			}
			System_Linq_Enumerable.Count<object>(source_00, pSVar41, Method_System_Linq_Enumerable_Count<MapOpening>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar41 = Wardraft_Dev_AudioSelfTest_<>c.__9__29_1;
			if (pSVar41 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar42 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar41 =  func_0x02600c80(System_Func<MapOpening,_bool>_TypeInfo);
				pMVar25 = 0x0;
				System_Func<object,_bool>.ctor(pSVar41,pWVar42, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Openings>b__29_1__, 0x0);
				ppSVar12 = &Wardraft_Dev_AudioSelfTest_<>c.__9__29_1;
				*ppSVar12 = pSVar41;
				func_0x026009b8(ppSVar12,pSVar41);
			}
			System_Linq_Enumerable.Count<object>(source_00, pSVar41, Method_System_Linq_Enumerable_Count<MapOpening>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar41 = Wardraft_Dev_AudioSelfTest_<>c.__9__29_2;
			if (pSVar41 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar42 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar41 =  func_0x02600c80(System_Func<MapOpening,_bool>_TypeInfo);
				pMVar25 = 0x0;
				System_Func<object,_bool>.ctor(pSVar41,pWVar42, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Openings>b__29_2__, 0x0);
				ppSVar12 = &Wardraft_Dev_AudioSelfTest_<>c.__9__29_2;
				*ppSVar12 = pSVar41;
				func_0x026009b8(ppSVar12,pSVar41);
			}
			iVar6 = System_Linq_Enumerable.Count<object>(source_00, pSVar41, Method_System_Linq_Enumerable_Count<MapOpening>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			pSVar41 = Wardraft_Dev_AudioSelfTest_<>c.__9__29_3;
			if (pSVar41 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				pWVar42 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar41 =  func_0x02600c80(System_Func<MapOpening,_bool>_TypeInfo);
				pMVar25 = 0x0;
				System_Func<object,_bool>.ctor(pSVar41,pWVar42, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Openings>b__29_3__, 0x0);
				ppSVar12 = &Wardraft_Dev_AudioSelfTest_<>c.__9__29_3;
				*ppSVar12 = pSVar41;
				func_0x026009b8(ppSVar12,pSVar41);
			}
			iVar7 = System_Linq_Enumerable.Count<object>(source_00, pSVar41, Method_System_Linq_Enumerable_Count<MapOpening>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			pSVar41 = Wardraft_Dev_AudioSelfTest_<>c.__9__29_4;
			if (pSVar41 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				pWVar42 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar41 =  func_0x02600c80(System_Func<MapOpening,_bool>_TypeInfo);
				pMVar25 = 0x0;
				System_Func<object,_bool>.ctor(pSVar41,pWVar42, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Openings>b__29_4__, 0x0);
				ppSVar12 = &Wardraft_Dev_AudioSelfTest_<>c.__9__29_4;
				*ppSVar12 = pSVar41;
				func_0x026009b8(ppSVar12,pSVar41);
			}
			fVar43 = (float)System_Linq_Enumerable.Count<object>(source_00, pSVar41,  Method_System_Linq_Enumerable_Count<MapOpening>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			pSVar41 = Wardraft_Dev_AudioSelfTest_<>c.__9__29_5;
			if (pSVar41 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				pWVar42 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar41 =  func_0x02600c80(System_Func<MapOpening,_bool>_TypeInfo);
				pMVar25 = 0x0;
				System_Func<object,_bool>.ctor(pSVar41,pWVar42, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Openings>b__29_5__, 0x0);
				ppSVar12 = &Wardraft_Dev_AudioSelfTest_<>c.__9__29_5;
				*ppSVar12 = pSVar41;
				func_0x026009b8(ppSVar12,pSVar41);
			}
			fVar60 = (float)System_Linq_Enumerable.Count<object>(source_00, pSVar41,  Method_System_Linq_Enumerable_Count<MapOpening>__);
			if (source_00 == null) goto code_r0x028e458c;
			pIVar28 = (source_00.obj).klass;
			uVar2._0_1_ = (pIVar28._2).rank;
			uVar2._1_1_ = (pIVar28._2).minimumAlignment;
			uVar31 = (ulong)uVar2;
			if (uVar31 != 0) {
				piVar33 = &((pIVar28._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<MapOpening>_TypeInfo) {
						pVVar13 = pIVar28.vtable + *piVar33;
						goto code_r0x028e3680;
					}
					uVar31 = uVar31 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar31 != 0);
			}
			pVVar13 = (VirtualInvokeData *) func_0x025e35b8(source_00, System_Collections_Generic_IReadOnlyCollection<MapOpening>_TypeInfo,0);
		code_r0x028e3680:
			iVar8 = (*pVVar13.methodPtr)(source_00,pVVar13.method);
			pSVar20 = func_0x02600adc(object___TypeInfo,5);
			pIVar28 = (source_00.obj).klass;
			uVar3._0_1_ = (pIVar28._2).rank;
			uVar3._1_1_ = (pIVar28._2).minimumAlignment;
			uVar31 = (ulong)uVar3;
			if (uVar31 != 0) {
				piVar33 = &((pIVar28._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<MapOpening>_TypeInfo) {
						pVVar13 = pIVar28.vtable + *piVar33;
						goto code_r0x028e372c;
					}
					uVar31 = uVar31 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar31 != 0);
			}
			pVVar13 = (VirtualInvokeData *) func_0x025e35b8(source_00, System_Collections_Generic_IReadOnlyCollection<MapOpening>_TypeInfo,0);
		code_r0x028e372c:
			fStack_c4 = (float)(*pVVar13.methodPtr)(source_00,pVVar13.method);
			pIVar22 = func_0x02600b74(int_TypeInfo,&fStack_c4);
			if (pSVar20 == null) goto code_r0x028e458c;
			if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0))
			{
		code_r0x028e45c0:
				uVar57 = func_0x02600cac();
				FUN_02600b5c(uVar57,0);
			}
			if ((int)pSVar20.Length == 0) goto code_r0x028e45bc;
			pSVar20[0] = pIVar22;
			func_0x026009b8(pSVar20.m_Items,pIVar22);
			fStack_c8 = fVar43;
			pIVar22 = func_0x02600b74(int_TypeInfo,&fStack_c8);
			if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x028e45c0;
			if ((uint)pSVar20.Length < 2) goto code_r0x028e45bc;
			pSVar20[1] = pIVar22;
			func_0x026009b8(pSVar20.m_Items + 1,pIVar22);
			fStack_cc = fVar60;
			pIVar22 = func_0x02600b74(int_TypeInfo,&fStack_cc);
			if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x028e45c0;
			if ((uint)pSVar20.Length < 3) goto code_r0x028e45bc;
			pSVar20[2] = pIVar22;
			func_0x026009b8(pSVar20.m_Items + 2,pIVar22);
			iStack_d0 = iVar7;
			pIVar22 = func_0x02600b74(int_TypeInfo,&iStack_d0);
			if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x028e45c0;
			if ((uint)pSVar20.Length < 4) goto code_r0x028e45bc;
			pSVar20[3] = pIVar22;
			func_0x026009b8(pSVar20.m_Items + 3,pIVar22);
			iStack_d4 = iVar6;
			pIVar22 = func_0x02600b74(int_TypeInfo,&iStack_d4);
			if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x028e45c0;
			if ((uint)pSVar20.Length < 5) goto code_r0x028e45bc;
			pSVar20[4] = pIVar22;
			func_0x026009b8(pSVar20.m_Items + 4,pIVar22);
			pSVar24 = System_String.Format("H. every opening has an IsOpen flag: {0} openings: {1}/{2} doorways + garages open, {3}/{4} glazed windows closed (intact glass)",pSVar20);
			Wardraft_Dev_AudioSelfTest.Check(__this_02,(0x32 < iVar8 && fVar43 == fVar60) && iVar7 == iVar6,pSVar24,pMVar25);
			ppWVar14 = &this._door_5__4;
			*ppWVar14 = 0x0;
			func_0x026009b8(ppWVar14,0);
			__this_00 = this.map;
			pUVar29 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar43 = (pUVar29.zeroVector).y;
			fVar60 = (pUVar29.zeroVector).z;
			(this._inDir_5__5).x = (pUVar29.zeroVector).x;
			(this._inDir_5__5).y = fVar43;
			(this._inDir_5__5).z = fVar60;
			if (__this_00 == null) goto code_r0x028e458c;
			UnityEngine_Component.GetComponentsInChildren<object>(__this_00,true, Method_UnityEngine_Component_GetComponentsInChildren<MapRoom>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar41 = Wardraft_Dev_AudioSelfTest_<>c.__9__29_7;
			if (pSVar41 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar42 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar41 =  func_0x02600c80(System_Func<MapOpening,_bool>_TypeInfo);
				pMVar25 = 0x0;
				System_Func<object,_bool>.ctor(pSVar41,pWVar42, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Openings>b__29_7__, 0x0);
				ppSVar12 = &Wardraft_Dev_AudioSelfTest_<>c.__9__29_7;
				*ppSVar12 = pSVar41;
				func_0x026009b8(ppSVar12,pSVar41);
			}
			source = System_Linq_Enumerable.Where<object>(source_00, pSVar41, Method_System_Linq_Enumerable_Where<MapOpening>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			__this_03 = Wardraft_Dev_AudioSelfTest_<>c.__9__29_8;
			if (__this_03 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				pWVar42 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				__this_03 =  func_0x02600c80(System_Func<MapOpening,_float>_TypeInfo);
				pMVar25 = 0x0;
				System_Func<object,_float>.ctor(__this_03,pWVar42, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Openings>b__29_8__, 0x0);
				ppSVar15 = &Wardraft_Dev_AudioSelfTest_<>c.__9__29_8;
				*ppSVar15 = __this_03;
				func_0x026009b8(ppSVar15,__this_03);
			}
			pSVar16 = System_Linq_Enumerable.OrderBy<object,_float>(source,__this_03,  Method_System_Linq_Enumerable_OrderBy<MapOpening,_float>__);
			if (pSVar16 == null) goto code_r0x028e458c;
			lVar21 = *(long *)pSVar16;
			uVar31 = (ulong)*(ushort *)(lVar21 + 0x12e);
			if (uVar31 != 0) {
				piVar33 = (int *)(*(long *)(lVar21 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerable_MapOpening__c **)(piVar33 + -2) == System_Collections_Generic_IEnumerable<MapOpening>_TypeInfo) {
						puVar17 = (undefined8 *)(lVar21 + (long)*piVar33 * 0x10 + 0x138);
						goto code_r0x028e3ae0;
					}
					uVar31 = uVar31 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar31 != 0);
			}
			puVar17 = (undefined8 *) func_0x025e35b8(pSVar16,System_Collections_Generic_IEnumerable<MapOpening>_TypeInfo,0);
		code_r0x028e3ae0:
			plVar18 = (long *)(*(code *)*puVar17)(pSVar16,puVar17[1]);
			uVar57 = NEON_fmov(0xc0900000,4);
			do {
				do {
					do {
						lVar21 = *plVar18;
						uVar31 = (ulong)*(ushort *)(lVar21 + 0x12e);
						if (uVar31 != 0) {
							piVar33 = (int *)(*(long *)(lVar21 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar33 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar17 = (undefined8 *)(lVar21 + (long)*piVar33 * 0x10 + 0x138);
									goto code_r0x028e3b84;
								}
								uVar31 = uVar31 - 1;
								piVar33 = piVar33 + 4;
							} while (uVar31 != 0);
						}
						puVar17 = (undefined8 *)func_0x025e35b8(plVar18,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x028e3b84:
						uVar31 = (*(code *)*puVar17)(plVar18,puVar17[1]);
						if ((uVar31 & 1) == 0) goto code_r0x028e3e70;
						pIVar22 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<>c__DisplayClass29_1_TypeInfo);
						System_Object.ctor(pIVar22);
						lVar21 = *plVar18;
						uVar31 = (ulong)*(ushort *)(lVar21 + 0x12e);
						if (uVar31 != 0) {
							piVar33 = (int *)(*(long *)(lVar21 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_MapOpening__c **)(piVar33 + -2) == System_Collections_Generic_IEnumerator<MapOpening>_TypeInfo) {
									puVar17 = (undefined8 *)(lVar21 + (long)*piVar33 * 0x10 + 0x138);
									goto code_r0x028e3bf4;
								}
								uVar31 = uVar31 - 1;
								piVar33 = piVar33 + 4;
							} while (uVar31 != 0);
						}
						puVar17 = (undefined8 *) func_0x025e35b8(plVar18, System_Collections_Generic_IEnumerator<MapOpening>_TypeInfo,0);
		code_r0x028e3bf4:
						pIVar28 = (*(code *)*puVar17)(plVar18,puVar17[1]);
						pIVar23 = pIVar22 + 1;
						pIVar23.klass = pIVar28;
						func_0x026009b8(pIVar23);
						pUVar19 = UnityEngine_Component.get_transform(pIVar23.klass);
						UVar63 = UnityEngine_Transform.get_position(pUVar19);
						pUVar19 = UnityEngine_Component.get_transform(pIVar23.klass);
						UVar64 = UnityEngine_Transform.get_forward(pUVar19);
						pUVar19 = UnityEngine_Component.get_transform(this.map);
						fVar43 = UVar63.x - UVar64.x * 1.5;
						fVar60 = UVar63.y - UVar64.y * 1.5;
						fVar61 = UVar63.z - UVar64.z * 1.5;
						position.y = fVar60;
						position.x = fVar43;
						position.z = fVar61;
						uVar55 = 0;
						uVar50 = 0;
						UVar63 = UnityEngine_Transform.InverseTransformPoint(pUVar19,position);
						pUVar29 = UnityEngine_Vector3_TypeInfo.static_fields;
						world.x = fVar43 + (pUVar29.upVector).x * 0.4;
						world.y = fVar60 + (pUVar29.upVector).y * 0.4;
						world.z = fVar61 + (pUVar29.upVector).z * 0.4;
						bVar5 = Wardraft_Audio_AudioEnvironment.IsIndoors(world);
					} while (!bVar5);
					pUVar19 = UnityEngine_Component.get_transform(pIVar23.klass);
					UVar63 = UnityEngine_Transform.get_position(pUVar19);
					pUVar19 = UnityEngine_Component.get_transform(pIVar23.klass);
					UVar64 = UnityEngine_Transform.get_forward(pUVar19);
					pUVar29 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar53 = (pUVar29.upVector).x;
					uVar56 = (pUVar29.upVector).y;
					world_00.x = UVar63.x + UVar64.x * (float)uVar57 + (float)uVar53 * 0.4;
					fVar43 = UVar63.y + UVar64.y * (float)((ulong)uVar57 >> 0x20) + (float)uVar56 * 0.4;
					world_00.z = UVar63.z + UVar64.z * -4.5 + (pUVar29.upVector).z * 0.4;
					pIVar22[1].monitor = (void *)CONCAT44(fVar43,world_00.x);
					*(float *)&pIVar22[2].klass = world_00.z;
					world_00.y = fVar43;
					bVar5 = Wardraft_Audio_AudioEnvironment.IsIndoors(world_00);
				} while (!bVar5);
				__this_01 =  func_0x02600c80(System_Func<MapOpening,_bool>_TypeInfo);
				pMVar25 = 0x0;
				System_Func<object,_bool>.ctor(__this_01,pIVar22, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c__DisplayClass29_1_<Openings>b__9__, 0x0);
				bVar5 = System_Linq_Enumerable.Any<object>(source_00, __this_01, Method_System_Linq_Enumerable_Any<MapOpening>__);
			} while (bVar5);
			*ppWVar14 = pIVar23.klass;
			func_0x026009b8(ppWVar14);
			pUVar19 = UnityEngine_Component.get_transform(pIVar23.klass);
			UVar63 = UnityEngine_Transform.get_forward(pUVar19);
			(this._inDir_5__5).x = -UVar63.x;
			(this._inDir_5__5).y = -UVar63.y;
			(this._inDir_5__5).z = -UVar63.z;
		code_r0x028e3e70:
			if (plVar18 != (long *)0x0) {
				lVar21 = *plVar18;
				uVar31 = (ulong)*(ushort *)(lVar21 + 0x12e);
				if (uVar31 != 0) {
					piVar33 = (int *)(*(long *)(lVar21 + 0xb0) + 8);
					do {
						if (*(System_IDisposable_c **)(piVar33 + -2) == System_IDisposable_TypeInfo) {
							puVar17 = (undefined8 *)(lVar21 + (long)*piVar33 * 0x10 + 0x138);
							goto code_r0x028e40cc;
						}
						uVar31 = uVar31 - 1;
						piVar33 = piVar33 + 4;
					} while (uVar31 != 0);
				}
				puVar17 = (undefined8 *)func_0x025e35b8(plVar18,System_IDisposable_TypeInfo,0);
		code_r0x028e40cc:
				(*(code *)*puVar17)(plVar18,puVar17[1]);
			}
			pWVar39 = *ppWVar14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(pWVar39,null);
			if (!bVar5) {
				if ((*ppWVar14 == null) || (pUVar19 = UnityEngine_Component.get_transform(*ppWVar14), pUVar19 == null)) goto code_r0x028e458c;
				UVar63 = UnityEngine_Transform.get_position(pUVar19);
				pWVar39 = this._door_5__4;
				(this._c_5__6).x = UVar63.x;
				(this._c_5__6).y = UVar63.y;
				(this._c_5__6).z = UVar63.z;
				if ((pWVar39 == null) || (pUVar19 = UnityEngine_Component.get_transform(pWVar39), pUVar19 == null)) goto code_r0x028e458c;
				UVar63 = UnityEngine_Transform.get_position(pUVar19);
				if (*ppWVar14 == null) goto code_r0x028e458c;
				(this._c_5__6).y = UVar63.y + (*ppWVar14).height * -0.5 + 1.6;
				pSVar35 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar35, Method_System_Collections_Generic_List<string>__ctor__);
				this._results_5__7 = pSVar35;
				func_0x026009b8(&this._results_5__7,pSVar35);
				this._atDoor_5__8 = 0.0;
				this._at2_5__9 = 0.0;
				this._at45_5__10 = 0.0;
				this._closed_5__11 = 0.0;
				fStack_a8 = 0.0;
				fStack_b0 = 0.0;
				fStack_ac = 0.0;
				pSVar32 = func_0x02600adc(float___TypeInfo,3);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar32, _Field_<PrivateImplementationDetails>_EE1B7C825A683258B8CE76FE006492C6D28528E25329E6B4910BA40B29E65C99);
				this.__7__wrap11 = pSVar32;
				func_0x026009b8(&this.__7__wrap11,pSVar32);
				uVar26 = 0;
				this.__7__wrap12 = 0;
				goto code_r0x028e4250;
			}
			Wardraft_Dev_AudioSelfTest.Check(__this_02,false,"H. no ground-floor doorway with a clear 4.5 m room behind it found",pMVar25);
			pWVar36 = *ppWVar37;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (!bVar5) {
				return false;
			}
			pWVar36 = *ppWVar37;
			break;
		case 1:
			this.__1__state = -1;
			pWVar38 = &this.__8__1;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
			}
			fVar43 = (float)Wardraft_Dev_AudioSelfTest.<Openings>g__Level_29_6(&fStack_b0,pWVar38);
			if (1.0 <= this._d_5__14) {
				if (3.0 <= this._d_5__14) {
					this._at45_5__10 = fVar43;
				}
				else {
					this._at2_5__9 = fVar43;
				}
			}
			else {
				this._atDoor_5__8 = fVar43;
			}
			pSVar35 = this._results_5__7;
			pSVar20 = func_0x02600adc(object___TypeInfo,4);
			fStack_c4 = this._d_5__14;
			pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			if (pSVar20 == null) goto code_r0x028e458c;
			if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x028e45c0;
			if ((int)pSVar20.Length == 0) goto code_r0x028e45bc;
			pSVar20[0] = pIVar22;
			func_0x026009b8(pSVar20.m_Items,pIVar22);
			fStack_c8 = fVar43;
			pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_c8);
			if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x028e45c0;
			if ((uint)pSVar20.Length < 2) goto code_r0x028e45bc;
			pSVar20[1] = pIVar22;
			func_0x026009b8(pSVar20.m_Items + 1,pIVar22);
			if ((pWVar38.amb == null) || (pUVar9 = pWVar38.amb.outdoorBed, pUVar9 == null)) goto code_r0x028e458c;
			fStack_cc = UnityEngine_AudioSource.get_volume(pUVar9);
			pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_cc);
			if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x028e45c0;
			if ((uint)pSVar20.Length < 3) goto code_r0x028e45bc;
			pSVar20[2] = pIVar22;
			func_0x026009b8(pSVar20.m_Items + 2,pIVar22);
			if (pWVar38.amb == null) goto code_r0x028e458c;
			iStack_d0 = CONCAT31(iStack_d0._1_3_,pWVar38.amb._ListenerIndoors_k__BackingField);
			pIVar22 = func_0x02600b74(bool_TypeInfo,&iStack_d0);
			if ((pIVar22 != null) && (lVar21 = func_0x02600b70(pIVar22,(((pSVar20.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x028e45c0;
			if ((uint)pSVar20.Length < 4) goto code_r0x028e45bc;
			pSVar20[3] = pIVar22;
			func_0x026009b8(pSVar20.m_Items + 3,pIVar22);
			pSVar24 = System_String.Format("{0:F1} m: wind {1:F3} (bed {2:F3}, indoors {3})",pSVar20);
			pMVar25 = Method_System_Collections_Generic_List<string>_Add__;
			if (pSVar35 == null) goto code_r0x028e458c;
			pSVar30 = pSVar35._items;
			pSVar35._version = pSVar35._version + 1;
			if (pSVar30 == null) goto code_r0x028e458c;
			uVar26 = pSVar35._size;
			if (uVar26 < (uint)pSVar30.Length) {
				pSVar35._size = uVar26 + 1;
				pSVar30[(int)uVar26] = pSVar24;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSVar35,pSVar24, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
			}
			uVar26 = this.__7__wrap12 + 1;
			this.__7__wrap12 = uVar26;
		code_r0x028e4250:
			pSVar32 = this.__7__wrap11;
			if (pSVar32 != null) {
				uVar1 = (uint)pSVar32.Length;
				if ((int)uVar26 < (int)uVar1) {
					if (uVar26 < uVar1) {
						fVar61 = (this._inDir_5__5).x;
						fVar44 = (this._inDir_5__5).y;
						fVar58 = pSVar32[(int)uVar26];
						fVar43 = (this._c_5__6).y;
						fVar60 = (this._c_5__6).z;
						fVar62 = (this._inDir_5__5).z;
						fVar59 = (this._c_5__6).x;
						pGVar34 = this._loco_5__2;
						forward.y = -fVar44;
						forward.x = -fVar61;
						this._d_5__14 = fVar58;
						forward.z = -fVar62;
						rotation = UnityEngine_Quaternion.LookRotation(forward);
						UVar63 = UnityEngine_Quaternion.Internal_ToEulerRad(rotation);
						euler.x = UVar63.x * 57.29578;
						euler.y = UVar63.y * 57.29578;
						euler.z = UVar63.z * 57.29578;
						uVar55 = 0;
						uVar50 = 0;
						UVar63 = UnityEngine_Quaternion.Internal_MakePositive(euler);
						if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UVar63.x,CONCAT44(uVar50,UVar63.y),CONCAT44(uVar55,UVar63.z));
						}
						headPosition.y = fVar43 + fVar58 * fVar44;
						headPosition.x = fVar59 + fVar58 * fVar61;
						headPosition.z = fVar60 + fVar58 * fVar62;
						Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar34,headPosition,UVar63.y);
						pWVar10 = Wardraft_Dev_AudioSelfTest_TypeInfo;
						if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
							pWVar10 = func_0x02600b6c();
						}
						pSVar11 = Wardraft_Dev_AudioSelfTest.Wait(2.2,pWVar10);
						this.__2__current = pSVar11;
						func_0x026009b8(&this.__2__current,pSVar11);
						this.__1__state = 1;
						return true;
					}
		code_r0x028e45bc:
					ThrowIndexOutOfRangeException();
				}
				this.__7__wrap11 = 0x0;
				func_0x026009b8(&this.__7__wrap11,0);
				uVar46 = (this._c_5__6).x;
				uVar48 = (this._c_5__6).y;
				uVar49 = (this._inDir_5__5).x;
				uVar51 = (this._inDir_5__5).y;
				fVar43 = (this._inDir_5__5).z;
				fVar60 = (this._c_5__6).z;
				pGVar34 = this._loco_5__2;
				headPosition_00.x = (float)uVar46 + (float)uVar49 * 0.6;
				headPosition_00.y = (float)uVar48 + (float)uVar51 * 0.6;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				headPosition_00.z = fVar60 + fVar43 * 0.6;
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar34,headPosition_00,0.0);
				if (this._door_5__4 != null) {
					Wardraft_Maps_MapOpening.SetOpen(this._door_5__4,false);
					pWVar10 = Wardraft_Dev_AudioSelfTest_TypeInfo;
					if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar10 = func_0x02600b6c();
					}
					pSVar11 = Wardraft_Dev_AudioSelfTest.Wait(2.2,pWVar10);
					this.__2__current = pSVar11;
					func_0x026009b8(&this.__2__current,pSVar11);
					iVar6 = 2;
		code_r0x028e4418:
					this.__1__state = iVar6;
					return true;
				}
			}
			goto code_r0x028e458c;
		case 2:
			this.__1__state = -1;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
			}
			fVar43 = (float)Wardraft_Dev_AudioSelfTest.<Openings>g__Level_29_6(&uStack_c0,&this.__8__1);
			this._closed_5__11 = fVar43;
			if (this._door_5__4 != null) {
				Wardraft_Maps_MapOpening.SetOpen(this._door_5__4,true);
				pSVar11 = Wardraft_Dev_AudioSelfTest.Wait(1.5,method_00);
				this.__2__current = pSVar11;
				func_0x026009b8(&this.__2__current,pSVar11);
				this.__1__state = 3;
				return true;
			}
			goto code_r0x028e458c;
		case 3:
			this.__1__state = -1;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
			}
			fVar44 = (float)Wardraft_Dev_AudioSelfTest.<Openings>g__Level_29_6(&fStack_b0,&this.__8__1);
			fVar61 = fStack_a8;
			fVar60 = fStack_ac;
			fVar43 = fStack_b0;
			if (this._door_5__4 == null) goto code_r0x028e458c;
			UVar63.y = fStack_ac;
			UVar63.x = fStack_b0;
			UVar63.z = fStack_a8;
			UVar63 = Wardraft_Maps_MapOpening.ClosestPoint(this._door_5__4,UVar63);
			fVar43 = UVar63.x - fVar43;
			fVar60 = UVar63.y - fVar60;
			fVar61 = UVar63.z - fVar61;
			uStack_c0 = CONCAT44(fVar60,fVar43);
			fStack_b8 = fVar61;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar27 = (this.__8__1).amb;
			if (pWVar27 == null) goto code_r0x028e458c;
			if ((this._atDoor_5__8 <= pWVar27.windVolume * 0.5) || (this._at2_5__9 <= 0.002)) {
				bVar5 = false;
			}
			else if (this._atDoor_5__8 * 0.6 <= this._at2_5__9) {
				bVar5 = false;
			}
			else {
				bVar5 = this._at45_5__10 < 0.002;
			}
			fStack_c4 = pWVar27.openingRange;
			pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			pSVar24 = System_String.Join("; ",  this._results_5__7);
			pMVar25 = 0x0;
			pSVar24 = System_String.Format("H. near an OPEN doorway the outside fades in (full at the opening, gone by {0} m): {1}",pIVar22,pSVar24);
			if (__this_02 == null) goto code_r0x028e458c;
			fVar43 = SQRT(fVar61 * fVar61 + fVar43 * fVar43 + fVar60 * fVar60);
			Wardraft_Dev_AudioSelfTest.Check(__this_02,bVar5,pSVar24,pMVar25);
			fStack_c8 = fVar43 * 100.0;
			pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_c8);
			pSVar24 = System_String.Format("H. the outside comes from the opening's direction (3D source on the opening, {0:F1} cm off its rectangle)",pIVar22);
			if (__this_02 == null) goto code_r0x028e458c;
			Wardraft_Dev_AudioSelfTest.Check(__this_02,fVar43 < 0.01,pSVar24,pMVar25);
			if (0.002 <= this._closed_5__11) {
				bVar5 = false;
			}
			else {
				pWVar27 = (this.__8__1).amb;
				if (pWVar27 == null) goto code_r0x028e458c;
				bVar5 = pWVar27.windVolume * 0.5 < fVar44;
			}
			fStack_c4 = this._closed_5__11;
			pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			fStack_c8 = fVar44;
			pIVar23 = func_0x02600b74(float_TypeInfo,&fStack_c8);
			pMVar25 = 0x0;
			pSVar24 = System_String.Format("H. IsOpen = false (the glass hook): nothing through it ({0:F3}); open again: back ({1:F3})",pIVar22,pIVar23);
			Wardraft_Dev_AudioSelfTest.Check(__this_02,bVar5,pSVar24,pMVar25);
			pGVar34 = this._loco_5__2;
			uVar45 = (this._c_5__6).x;
			uVar47 = (this._c_5__6).y;
			fVar43 = (this._c_5__6).z;
			uVar52 = (this._inDir_5__5).x;
			uVar54 = (this._inDir_5__5).y;
			fVar60 = (this._inDir_5__5).z;
			uVar57 = NEON_fmov(0x40900000,4);
			UVar64.x = (float)uVar45 + (float)uVar52 * (float)uVar57;
			UVar64.y = (float)uVar47 + (float)uVar54 * (float)((ulong)uVar57 >> 0x20);
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar64.z = fVar43 + fVar60 * 4.5;
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar34,UVar64,0.0);
			pWVar10 = Wardraft_Dev_AudioSelfTest_TypeInfo;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar10 = func_0x02600b6c();
			}
			pSVar11 = Wardraft_Dev_AudioSelfTest.Wait(2.2,pWVar10);
			this.__2__current = pSVar11;
			func_0x026009b8(&this.__2__current,pSVar11);
			iVar6 = 4;
			goto code_r0x028e4418;
		case 4:
			pWVar27 = (this.__8__1).amb;
			this.__1__state = -1;
			if (pWVar27 == null) goto code_r0x028e458c;
			if (pWVar27._ListenerIndoors_k__BackingField == false) {
		code_r0x028e3050:
				bVar5 = false;
			}
			else {
				if (pWVar27.outdoorBed == null) goto code_r0x028e458c;
				fVar43 = UnityEngine_AudioSource.get_volume(pWVar27.outdoorBed);
				if (0.002 <= fVar43) goto code_r0x028e3050;
				pWVar27 = (this.__8__1).amb;
				if (pWVar27 == null) goto code_r0x028e458c;
				fVar43 = Wardraft_Maps_WinterAmbience.get_OutsideLevel(pWVar27);
				if (0.004 <= fVar43) {
					bVar5 = false;
				}
				else {
					pWVar27 = (this.__8__1).amb;
					if ((pWVar27 == null) || (pUVar9 = pWVar27.indoorBed, pUVar9 == null)) goto code_r0x028e458c;
					fVar43 = UnityEngine_AudioSource.get_volume(pUVar9);
					bVar5 = 0.2 < fVar43;
				}
			}
			pWVar27 = (this.__8__1).amb;
			if ((pWVar27 == null) || (pUVar9 = pWVar27.outdoorBed, pUVar9 == null)) goto code_r0x028e458c;
			fStack_c4 = UnityEngine_AudioSource.get_volume(pUVar9);
			pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			pWVar27 = (this.__8__1).amb;
			if (pWVar27 == null) goto code_r0x028e458c;
			fVar43 = Wardraft_Maps_WinterAmbience.get_OutsideLevel(pWVar27);
			pWVar27 = (this.__8__1).amb;
			if ((pWVar27 == null) || (pUVar9 = pWVar27.outdoorBed, pUVar9 == null)) goto code_r0x028e458c;
			fStack_c8 = UnityEngine_AudioSource.get_volume(pUVar9);
			fStack_c8 = fVar43 - fStack_c8;
			pIVar23 = func_0x02600b74(float_TypeInfo,&fStack_c8);
			pWVar27 = (this.__8__1).amb;
			if ((pWVar27 == null) || (pUVar9 = pWVar27.indoorBed, pUVar9 == null)) goto code_r0x028e458c;
			fStack_cc = UnityEngine_AudioSource.get_volume(pUVar9);
			arg2 = func_0x02600b74(float_TypeInfo,&fStack_cc);
			pSVar24 = System_String.Format("H. inside away from openings: NO wind / outdoor ambience (outdoor bed {0:F3}, through openings {1:F3}), room tone {2:F2}",pIVar22,pIVar23,arg2);
			if (__this_02 == null) goto code_r0x028e458c;
			Wardraft_Dev_AudioSelfTest.Check(__this_02,bVar5,pSVar24,arg2);
			pWVar36 = this._guard_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (!bVar5) {
				return false;
			}
			pWVar36 = this._guard_5__3;
		}
		if (pWVar36 != null) {
			UnityEngine_Behaviour.set_enabled(pWVar36,true);
			return false;
		}
		code_r0x028e458c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioSelfTest_<Openings>d__29_System_Collections_IEnumerator_Reset__);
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
private sealed class AudioSelfTest.<RunAll>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 790
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioSelfTest <>4__this; // 0x20
	private MapDefinition <map>5__2; // 0x28
	private WinterAmbience <amb>5__3; // 0x30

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
		bool bVar2;
		Wardraft_Dev_AudioSelfTest_c *pWVar3;
		System_Text_StringBuilder_o *pSVar4;
		UnityEngine_Transform_o *pUVar5;
		System_Collections_IEnumerator_o *pSVar6;
		System_String_o *str1;
		System_String_o *pSVar7;
		Wardraft_Maps_MapDefinition_o *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Maps_WinterAmbience_o *pWVar8;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		MethodInfo *method_03;
		MethodInfo *in_x3;
		MethodInfo *pMVar9;
		int iVar10;
		GorillaLocomotion_Player_o *pGVar11;
		Wardraft_Dev_AudioSelfTest_o *__this_00;
		System_Text_StringBuilder_o **ppSVar12;
		Wardraft_Maps_MapDefinition_o **ppWVar13;
		Wardraft_Maps_WinterAmbience_o **ppWVar14;
		UnityEngine_Object_o *x;
		Wardraft_Maps_MapDefinition_o *pWVar15;
		float yaw;
		UnityEngine_Vector3_o UVar16;

		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Dev_AudioSelfTest_TypeInfo;
			Wardraft_Dev_AudioSelfTest._Running_k__BackingField = true;
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Dev_AudioSelfTest_TypeInfo;
			}
			pWVar3.static_fields._Failures_k__BackingField = 0;
			pSVar4 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar4,"[AudioSelfTest]\n");
			if (__this_00 != null) {
				ppSVar12 = &__this_00.log;
				*ppSVar12 = pSVar4;
				func_0x026009b8(ppSVar12,pSVar4);
				pSVar4 = *ppSVar12;
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = Wardraft_Dev_WinterMapSelfTest.EnsureWinter(pSVar4);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			pGVar11 = GorillaLocomotion_Player._instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pGVar11,null);
			if (bVar1) {
				if (pGVar11 == null) break;
				x = pGVar11.headCollider;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (__this_00 == null) break;
				__this_00.startHeadSet = bVar1;
				if (bVar1) {
					if ((pGVar11.headCollider == null) || (pUVar5 = UnityEngine_Component.get_transform(pGVar11.headCollider), pUVar5 == null)) break;
					UVar16 = UnityEngine_Transform.get_position(pUVar5);
					(__this_00.startHead).x = UVar16.x;
					(__this_00.startHead).y = UVar16.y;
					(__this_00.startHead).z = UVar16.z;
					if ((pGVar11.headCollider == null) || (pUVar5 = UnityEngine_Component.get_transform(pGVar11.headCollider), pUVar5 == null)) break;
					UVar16 = UnityEngine_Transform.get_eulerAngles(pUVar5);
					__this_00.startYaw = UVar16.y;
				}
			}
			else {
				if (__this_00 == null) break;
				__this_00.startHeadSet = false;
			}
			ppWVar13 = &this._map_5__2;
			*ppWVar13 = Wardraft_Maps_MapState._Current_k__BackingField;
			func_0x026009b8(ppWVar13);
			pWVar15 = *ppWVar13;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar15,null);
			pWVar8 = 0x0;
			if (bVar1) {
				if (*ppWVar13 == null) break;
				pWVar8 =  UnityEngine_Component.GetComponentInChildren<object>(*ppWVar13,true,  Method_UnityEngine_Component_GetComponentInChildren<WinterAmbience>__);
			}
			ppWVar14 = &this._amb_5__3;
			*ppWVar14 = pWVar8;
			func_0x026009b8(ppWVar14);
			pWVar15 = this._map_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar15,null);
			if (bVar1) {
				pWVar8 = *ppWVar14;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar8,null);
			}
			else {
				bVar1 = false;
			}
			pWVar8 = *ppWVar14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
			pSVar7 = "Map_Winter loaded with its ambience (";
			str1 = "none";
			if (bVar2) {
				if (*ppWVar14 == null) break;
				str1 = UnityEngine_Object.get_name(*ppWVar14);
			}
			pMVar9 = 0x0;
			pSVar7 = System_String.Concat(pSVar7,str1,")");
			Wardraft_Dev_AudioSelfTest.Check(__this_00,bVar1,pSVar7,pMVar9);
			pWVar8 = *ppWVar14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_03 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
			pMVar9 = extraout_x1_02;
			if (bVar1) {
		code_r0x028e4dbc:
				Wardraft_Dev_AudioSelfTest.Finish(__this_00,pMVar9);
				return false;
			}
			pSVar6 = Wardraft_Dev_AudioSelfTest.Clips(__this_00,this._amb_5__3,method_03);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			iVar10 = 2;
		code_r0x028e4dec:
			this.__1__state = iVar10;
			return true;
		case 2:
			this.__1__state = -1;
			if (__this_00 != null) {
				Wardraft_Dev_AudioSelfTest.Routing(__this_00,method);
				pSVar6 = Wardraft_Dev_AudioSelfTest.IndoorOutdoor(__this_00,this._map_5__2,this._amb_5__3,in_x3);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				iVar10 = 3;
				goto code_r0x028e4dec;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_00 != null) {
				Wardraft_Dev_AudioSelfTest.Taps(__this_00,this._map_5__2,in_x2);
				pSVar6 = Wardraft_Dev_AudioSelfTest.Whiz(__this_00,method_00);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				iVar10 = 4;
				goto code_r0x028e4dec;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar6 = Wardraft_Dev_AudioSelfTest.Firefight(__this_00,method,in_x2);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				iVar10 = 5;
				goto code_r0x028e4dec;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (__this_00 != null) {
				Wardraft_Dev_AudioSelfTest.Spatial(__this_00,method);
				pSVar6 = Wardraft_Dev_AudioSelfTest.Openings(__this_00,this._map_5__2,this._amb_5__3,in_x3);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				iVar10 = 6;
				goto code_r0x028e4dec;
			}
			break;
		case 6:
			this.__1__state = -1;
			if (__this_00 != null) {
				Wardraft_Dev_AudioSelfTest.NoAnimalsNoTowerLoop(__this_00,this._amb_5__3,in_x2);
				Wardraft_Dev_AudioSelfTest.OneImpactClip(__this_00,method_01);
				Wardraft_Dev_AudioSelfTest.SoftImpacts(__this_00,this._map_5__2,in_x2);
				Wardraft_Dev_AudioSelfTest.GeneratorHumsOnGenerators(__this_00,this._map_5__2,this._amb_5__3,in_x3);
				pSVar6 = Wardraft_Dev_AudioSelfTest.DopplerOff(__this_00,method_02);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				iVar10 = 7;
				goto code_r0x028e4dec;
			}
			break;
		case 7:
			this.__1__state = -1;
			pGVar11 = GorillaLocomotion_Player._instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pGVar11,null);
			pMVar9 = extraout_x1_00;
			if (bVar1) {
				if (__this_00 != null) {
					if (__this_00.startHeadSet != false) {
						UVar16 = __this_00.startHead;
						yaw = __this_00.startYaw;
						if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar11,UVar16,yaw);
						pMVar9 = extraout_x1_01;
					}
					goto code_r0x028e4dbc;
				}
			}
			else if (__this_00 != null) goto code_r0x028e4dbc;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioSelfTest_<RunAll>d__15_System_Collections_IEnumerator_Reset__);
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
private sealed class AudioSelfTest.<Wait>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 791
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float s; // 0x20
	private float <t>5__2; // 0x24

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
		float fVar1;

		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar1 = UnityEngine_Time.get_time();
			this._t_5__2 = fVar1 + this.s;
		}
		fVar1 = UnityEngine_Time.get_time();
		if (this._t_5__2 <= fVar1) {
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		this.__1__state = 1;
		return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioSelfTest_<Wait>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class AudioSelfTest.<Whiz>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 792
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private AudioSelfTest.<>c__DisplayClass26_0 <>8__1; // 0x20
	public AudioSelfTest <>4__this; // 0x28
	private Action<Vector3, float> <rec>5__2; // 0x30
	private GameObject <go>5__3; // 0x38
	private int <skippedBefore>5__4; // 0x40
	private int <near>5__5; // 0x44
	private int <near3>5__6; // 0x48
	private int <wide>5__7; // 0x4C
	private int <own>5__8; // 0x50
	private float <wait>5__9; // 0x54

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
		Il2CppType *handle;
		System_Action_Vector3__float__c *pSVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_Dev_AudioSelfTest___c__DisplayClass26_0_o *pWVar5;
		UnityEngine_Transform_o *pUVar6;
		System_Action_Vector3__float__o *pSVar7;
		System_Delegate_o *pSVar8;
		long lVar9;
		Wardraft_Combat_PlayerCombatState_o *x;
		System_Object_array *pSVar10;
		Il2CppObject *pIVar11;
		System_String_o *pSVar12;
		System_String_o *pSVar13;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Weapons_Bullet_o *pWVar14;
		System_Type_o *pSVar15;
		System_Reflection_FieldInfo_o *pSVar16;
		System_Reflection_MethodInfo_o *pSVar17;
		undefined8 uVar18;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *in_x2;
		UnityEngine_Vector3_o *pUVar19;
		UnityEngine_Vector3_o *in_x3;
		Wardraft_Dev_AudioSelfTest_o *__this_01;
		Wardraft_Dev_AudioSelfTest___c__DisplayClass26_0_o **ppWVar20;
		System_Reflection_MethodInfo_o **ppSVar21;
		UnityEngine_Transform_o **ppUVar22;
		System_Action_Vector3__float__o **ppSVar23;
		UnityEngine_GameObject_o **ppUVar24;
		Wardraft_Weapons_Bullet_o **ppWVar25;
		System_Reflection_FieldInfo_o **ppSVar26;
		Wardraft_Weapons_Bullet_StaticFields *pWVar27;
		Wardraft_Combat_PlayerHitboxes_o *x_00;
		UnityEngine_Object_o *obj;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o offset;
		UnityEngine_Vector3_o offset_00;
		UnityEngine_Vector3_o offset_01;
		UnityEngine_Vector3_o offset_02;
		UnityEngine_Vector3_o offset_03;
		UnityEngine_Vector3_o offset_04;
		float fStack_c8;
		int iStack_c4;
		int iStack_c0;
		int iStack_bc;
		int iStack_b8;
		float fStack_b4;
		UnityEngine_Vector3_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Vector3_o UStack_90;
		UnityEngine_Vector3_o UStack_80;

		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		fStack_b4 = 0.0;
		iVar3 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar3 == 2) {
			this.__1__state = -1;
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_PlayerCombatState_TypeInfo,method);
			}
			x = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			if (x == null) {
				if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x = Wardraft_Combat_PlayerCombatState._LastLocal_k__BackingField;
			}
		}
		else {
			if (iVar3 != 1) {
				if (iVar3 != 0) {
					return false;
				}
				this.__1__state = -1;
				pWVar5 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<>c__DisplayClass26_0_TypeInfo);
				System_Object.ctor(pWVar5);
				ppWVar20 = &this.__8__1;
				*ppWVar20 = pWVar5;
				func_0x026009b8(ppWVar20,pWVar5);
				pWVar5 = *ppWVar20;
				pUVar6 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,in_x2);
				if (pWVar5 != null) {
					ppUVar22 = &pWVar5.head;
					*ppUVar22 = pUVar6;
					func_0x026009b8(ppUVar22,pUVar6);
					pWVar5 = *ppWVar20;
					if (pWVar5 != null) {
						pWVar5.whizzes = 0;
						pSVar7 =  func_0x02600c80(System_Action<Vector3,_float>_TypeInfo);
						System_Action<Vector3,_float>.ctor(pSVar7,pWVar5, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c__DisplayClass26_0_<Whiz>b__0__, 0x0);
						ppSVar23 = &this._rec_5__2;
						*ppSVar23 = pSVar7;
						func_0x026009b8(ppSVar23,pSVar7);
						if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = System_Delegate.Combine( Wardraft_Weapons_Bullet.PassedLocalHead, *ppSVar23);
						pSVar1 = System_Action<Vector3,_float>_TypeInfo;
						pSVar7 = 0x0;
						if ((pSVar8 != null) && (pSVar7 =  func_0x02600b70(pSVar8,System_Action<Vector3,_float>_TypeInfo), pSVar7 == null)) {
							ThrowInvalidCastException(pSVar8,pSVar1);
						}
						Wardraft_Weapons_Bullet.PassedLocalHead = pSVar7;
						pSVar1 = System_Action<Vector3,_float>_TypeInfo;
						pWVar27 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
						if (pSVar8 == null) {
							lVar9 = 0;
						}
						else {
							lVar9 = func_0x02600b70(pSVar8,System_Action<Vector3,_float>_TypeInfo);
							if (lVar9 == 0) {
								ThrowInvalidCastException(pSVar8,pSVar1);
							}
						}
						func_0x026009b8(pWVar27,lVar9);
						__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(__this_00,"[TestBullet]");
						ppUVar24 = &this._go_5__3;
						*ppUVar24 = __this_00;
						func_0x026009b8(ppUVar24,__this_00);
						if (*ppUVar24 != null) {
							UnityEngine_GameObject.SetActive(*ppUVar24,false);
							if (*ppUVar24 != null) {
								pWVar5 = *ppWVar20;
								pWVar14 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar24,  Method_UnityEngine_GameObject_AddComponent<Bullet>__);
								if (pWVar5 != null) {
									ppWVar25 = &pWVar5.b;
									*ppWVar25 = pWVar14;
									func_0x026009b8(ppWVar25,pWVar14);
									handle = Wardraft_Weapons_Bullet_var;
									pWVar5 = *ppWVar20;
									if ((System_Type_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
									if ((pSVar15 != null) && (pSVar16 =  (*(pSVar15.klass.vtable)._87_unknown.methodPtr) (pSVar15,"whizzed",0x24, (pSVar15.klass.vtable)._87_unknown.method), pWVar5 != null)) {
										ppSVar26 = &pWVar5.fWhizzed;
										*ppSVar26 = pSVar16;
										func_0x026009b8(ppSVar26,pSVar16);
										pWVar5 = *ppWVar20;
										pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Weapons_Bullet_var);
										if ((pSVar15 != null) && (pSVar16 =  (*(pSVar15.klass.vtable)._87_unknown.methodPtr) (pSVar15,"steps",0x24, (pSVar15.klass.vtable)._87_unknown.method), pWVar5 != null)) {
											ppSVar26 = &pWVar5.fSteps;
											*ppSVar26 = pSVar16;
											func_0x026009b8(ppSVar26,pSVar16);
											pWVar5 = *ppWVar20;
											pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Weapons_Bullet_var);
											if ((pSVar15 != null) && (pSVar17 = System_Type.GetMethod(pSVar15,"CheckWhiz",0x24), pWVar5 != null)) {
												ppSVar21 = &pWVar5.check;
												*ppSVar21 = pSVar17;
												func_0x026009b8(ppSVar21,pSVar17);
												this.__2__current = 0x0;
												func_0x026009b8(&this.__2__current,0);
												this.__1__state = 1;
												return true;
											}
										}
									}
								}
							}
						}
					}
				}
				goto LAB_028e5c80;
			}
			this.__1__state = -1;
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo,method);
			}
			pWVar5 = this.__8__1;
			this._skippedBefore_5__4 = Wardraft_Weapons_Bullet.WhizSkippedHits;
			if ((pWVar5 == null) || (pWVar5.head == null)) goto LAB_028e5c80;
			UVar33 = UnityEngine_Transform.get_right(pWVar5.head);
			offset.x = UVar33.x * 1.2;
			offset.y = UVar33.y * 1.2;
			offset.z = UVar33.z * 1.2;
			iVar3 = Wardraft_Dev_AudioSelfTest_<>c__DisplayClass26_0.<Whiz>g__Shoot_1(pWVar5,offset,false,in_x2);
			pWVar5 = this.__8__1;
			this._near_5__5 = iVar3;
			if ((pWVar5 == null) || (pWVar5.head == null)) goto LAB_028e5c80;
			UVar33 = UnityEngine_Transform.get_right(pWVar5.head);
			offset_00.x = UVar33.x * 2.9;
			offset_00.y = UVar33.y * 2.9;
			offset_00.z = UVar33.z * 2.9;
			iVar3 = Wardraft_Dev_AudioSelfTest_<>c__DisplayClass26_0.<Whiz>g__Shoot_1(pWVar5,offset_00,false,in_x2);
			pWVar5 = this.__8__1;
			this._near3_5__6 = iVar3;
			if ((pWVar5 == null) || (pWVar5.head == null)) goto LAB_028e5c80;
			UVar33 = UnityEngine_Transform.get_right(pWVar5.head);
			offset_01.x = UVar33.x * 3.5;
			offset_01.y = UVar33.y * 3.5;
			offset_01.z = UVar33.z * 3.5;
			iVar3 = Wardraft_Dev_AudioSelfTest_<>c__DisplayClass26_0.<Whiz>g__Shoot_1(pWVar5,offset_01,false,in_x2);
			pWVar5 = this.__8__1;
			this._wide_5__7 = iVar3;
			if ((pWVar5 == null) || (pWVar5.head == null)) goto LAB_028e5c80;
			UVar33 = UnityEngine_Transform.get_right(pWVar5.head);
			offset_02.x = UVar33.x * 0.8;
			offset_02.y = UVar33.y * 0.8;
			offset_02.z = UVar33.z * 0.8;
			iVar3 = Wardraft_Dev_AudioSelfTest_<>c__DisplayClass26_0.<Whiz>g__Shoot_1(pWVar5,offset_02,true,in_x2);
			this._own_5__8 = iVar3;
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			if (x == null) {
				if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x = Wardraft_Combat_PlayerCombatState._LastLocal_k__BackingField;
			}
			fVar28 = UnityEngine_Time.get_time();
			this._wait_5__9 = fVar28 + 10.0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
		LAB_028e5428:
			fVar28 = UnityEngine_Time.get_time();
			if (fVar28 < this._wait_5__9) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
				return true;
			}
		}
		else {
			if (x == null) goto LAB_028e5c80;
			if (x._IsDead_k__BackingField != false) goto LAB_028e5428;
		}
		pSVar13 = "no live local body";
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) goto LAB_028e5548;
		if (x == null) goto LAB_028e5c80;
		if (x._IsDead_k__BackingField == false) {
			x_00 = x.hitboxes;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
			if (!bVar2) goto LAB_028e5548;
			if (x.hitboxes == null) goto LAB_028e5c80;
			pUVar19 = &UStack_80;
			bVar2 = Wardraft_Combat_PlayerHitboxes.GetPart(x.hitboxes,0,pUVar19,&UStack_90,&fStack_b4);
			if (bVar2) {
				pWVar5 = this.__8__1;
				if ((pWVar5 == null) || (pWVar5.head == null)) goto LAB_028e5c80;
				fVar28 = UStack_80.x;
				fVar29 = UStack_80.y;
				fVar31 = UStack_90.x;
				fVar32 = UStack_90.y;
				fVar30 = UStack_80.z + UStack_90.z;
				UVar33 = UnityEngine_Transform.get_position(pWVar5.head);
				offset_03.z = fVar30 * 0.5 - UVar33.z;
				offset_03.x = (fVar28 + fVar31) * 0.5 - UVar33.x;
				offset_03.y = (fVar29 + fVar32) * 0.5 - UVar33.y;
				iVar3 = Wardraft_Dev_AudioSelfTest_<>c__DisplayClass26_0.<Whiz>g__Shoot_1(pWVar5,offset_03,false,pUVar19);
			}
			else {
				iVar3 = -1;
			}
			if (x.hitboxes == null) goto LAB_028e5c80;
			pUVar19 = &UStack_a0;
			in_x3 = &UStack_b0;
			bVar2 = Wardraft_Combat_PlayerHitboxes.GetPart(x.hitboxes,1,pUVar19,in_x3,&fStack_b4);
			pSVar12 = "part 1";
			if (bVar2) {
				pWVar5 = this.__8__1;
				if ((pWVar5 == null) || (pWVar5.head == null)) goto LAB_028e5c80;
				fVar28 = UStack_a0.x;
				fVar29 = UStack_a0.y;
				fVar31 = UStack_b0.x;
				fVar32 = UStack_b0.y;
				fVar30 = UStack_a0.z + UStack_b0.z;
				UVar33 = UnityEngine_Transform.get_position(pWVar5.head);
				offset_04.z = fVar30 * 0.5 - UVar33.z;
				offset_04.x = (fVar28 + fVar31) * 0.5 - UVar33.x;
				offset_04.y = (fVar29 + fVar32) * 0.5 - UVar33.y;
				iVar4 = Wardraft_Dev_AudioSelfTest_<>c__DisplayClass26_0.<Whiz>g__Shoot_1(pWVar5,offset_04,false,pUVar19);
				pSVar13 = pSVar12;
			}
			else {
				iVar4 = -1;
			}
		}
		else {
		LAB_028e5548:
			iVar4 = -1;
			iVar3 = -1;
		}
		if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = System_Delegate.Remove( Wardraft_Weapons_Bullet.PassedLocalHead, this._rec_5__2);
		pSVar1 = System_Action<Vector3,_float>_TypeInfo;
		pSVar7 = 0x0;
		if ((pSVar8 != null) && (pSVar7 =  func_0x02600b70(pSVar8,System_Action<Vector3,_float>_TypeInfo), pSVar7 == null)) {
			ThrowInvalidCastException(pSVar8,pSVar1);
		}
		Wardraft_Weapons_Bullet.PassedLocalHead = pSVar7;
		pSVar1 = System_Action<Vector3,_float>_TypeInfo;
		pWVar27 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
		if (pSVar8 == null) {
			lVar9 = 0;
		}
		else {
			lVar9 = func_0x02600b70(pSVar8,System_Action<Vector3,_float>_TypeInfo);
			if (lVar9 == 0) {
				ThrowInvalidCastException(pSVar8,pSVar1);
			}
		}
		func_0x026009b8(pWVar27,lVar9);
		obj = this._go_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(obj);
		if ((this._near_5__5 == 1) && (this._near3_5__6 == 1)) {
			if (this._wide_5__7 == 0) {
				if (this._own_5__8 == 0) {
					if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = 2.99 <= Wardraft_Weapons_Bullet.WhizDistance;
				}
				else {
					bVar2 = false;
				}
			}
			else {
				bVar2 = false;
			}
		}
		else {
			bVar2 = false;
		}
		pSVar10 = func_0x02600adc(object___TypeInfo,5);
		iStack_b8 = this._near_5__5;
		pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_b8);
		if (pSVar10 == null) goto LAB_028e5c80;
		if ((pIVar11 != null) && (lVar9 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar9 == 0)) {
		LAB_028e5c88:
			uVar18 = func_0x02600cac();
			FUN_02600b5c(uVar18,0);
		}
		if ((int)pSVar10.Length != 0) {
			pSVar10[0] = pIVar11;
			func_0x026009b8(pSVar10.m_Items,pIVar11);
			iStack_bc = this._near3_5__6;
			pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_bc);
			if ((pIVar11 != null) && (lVar9 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028e5c88;
			if (1 < (uint)pSVar10.Length) {
				pSVar10[1] = pIVar11;
				func_0x026009b8(pSVar10.m_Items + 1,pIVar11);
				iStack_c0 = this._wide_5__7;
				pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_c0);
				if ((pIVar11 != null) && (lVar9 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028e5c88;
				if (2 < (uint)pSVar10.Length) {
					pSVar10[2] = pIVar11;
					func_0x026009b8(pSVar10.m_Items + 2,pIVar11);
					iStack_c4 = this._own_5__8;
					pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_c4);
					if ((pIVar11 != null) && (lVar9 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028e5c88;
					if (3 < (uint)pSVar10.Length) {
						pSVar10[3] = pIVar11;
						func_0x026009b8(pSVar10.m_Items + 3,pIVar11);
						if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fStack_c8 = Wardraft_Weapons_Bullet.WhizDistance;
						pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_c8);
						if ((pIVar11 != null) && (lVar9 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028e5c88;
						if (4 < (uint)pSVar10.Length) {
							pSVar10[4] = pIVar11;
							func_0x026009b8(pSVar10.m_Items + 4,pIVar11);
							pSVar12 = System_String.Format("E. whiz: another player's bullet 1.2 m from my head = {0}, 2.9 m = {1}, 3.5 m = {2}, my own bullet = {3} (radius {4} m)",pSVar10);
							if (__this_01 != null) {
								Wardraft_Dev_AudioSelfTest.Check(__this_01,bVar2,pSVar12,in_x3);
								if (iVar3 == 0 && iVar4 == 0) {
									if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = this._skippedBefore_5__4 < Wardraft_Weapons_Bullet.WhizSkippedHits;
								}
								else {
									bVar2 = false;
								}
								pSVar10 = func_0x02600adc(object___TypeInfo,4);
								iStack_b8 = iVar3;
								pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_b8);
								if (pSVar10 != null) {
									if ((pIVar11 != null) && (lVar9 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028e5c88;
									if ((int)pSVar10.Length != 0) {
										pSVar10[0] = pIVar11;
										func_0x026009b8(pSVar10.m_Items,pIVar11);
										if ((pSVar13 != null) && (lVar9 = func_0x02600b70(pSVar13,(((pSVar10.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028e5c88;
										if (1 < (uint)pSVar10.Length) {
											pSVar10[1] = pSVar13;
											func_0x026009b8(pSVar10.m_Items + 1,pSVar13);
											iStack_bc = iVar4;
											pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_bc);
											if ((pIVar11 != null) && (lVar9 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028e5c88;
											if (2 < (uint)pSVar10.Length) {
												pSVar10[2] = pIVar11;
												func_0x026009b8(pSVar10.m_Items + 2,pIVar11);
												if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												iStack_c0 = Wardraft_Weapons_Bullet.WhizSkippedHits - this._skippedBefore_5__4;
												pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_c0);
												if ((pIVar11 != null) && (lVar9 = func_0x02600b70(pIVar11,(((pSVar10.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028e5c88;
												if (3 < (uint)pSVar10.Length) {
													pSVar10[3] = pIVar11;
													func_0x026009b8(pSVar10.m_Items + 3,pIVar11);
													pSVar13 = System_String.Format("E. a bullet through my own body is a hit, not a near miss: no whiz (head {0}, torso '{1}' {2}, skipped {3})",pSVar10);
													if (__this_01 != null) {
														Wardraft_Dev_AudioSelfTest.Check(__this_01,bVar2,pSVar13,in_x3);
														return false;
													}
													goto LAB_028e5c80;
												}
											}
										}
									}
									goto LAB_028e5c84;
								}
							}
		LAB_028e5c80:
							ThrowNullReferenceException();
						}
					}
				}
			}
		}
		LAB_028e5c84:
		ThrowIndexOutOfRangeException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioSelfTest_<Whiz>d__26_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class AudioSelfTest : MonoBehaviour // TypeDefIndex: 793
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	private StringBuilder log; // 0x20
	private Vector3 startHead; // 0x28
	private float startYaw; // 0x34
	private bool startHeadSet; // 0x38
	public const string WoodClipName = "Wood_HitTree";
	private static readonly string[] SoftNames; // 0x18

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AudioSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AudioSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AudioSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_AudioSelfTest._LastReport_k__BackingField;
		*ppSVar4 = value;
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

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AudioSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AudioSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run")]
	public void Run()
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

		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_AudioSelfTest._Running_k__BackingField == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				pSVar2 = Wardraft_Dev_AudioSelfTest.RunAll(this,method_00);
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

	private void Check(bool ok, string line)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_String_o **ppSVar6;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar7;

		if (ok) {
			ppSVar6 = &"PASS ";
		}
		else {
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Dev_AudioSelfTest._Failures_k__BackingField;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_AudioSelfTest._Failures_k__BackingField = iVar1 + 1;
			ppSVar6 = &"FAIL ";
		}
		__this_00 = this.log;
		pSVar5 = System_String.Concat(*ppSVar6,line);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar7 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar7.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar7.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar7[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar7.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar7[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar7.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(AudioSelfTest.<RunAll>d__15))]
	private IEnumerator RunAll()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<RunAll>d__15_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish()
	{
		Il2CppObject *arg0;
		System_String_o *pSVar1;
		System_String_o **ppSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Text_StringBuilder_o *pSVar3;
		int iStack_34;

		pSVar3 = this.log;
		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		pSVar1 = "ALL CHECKS PASSED.";
		if (Wardraft_Dev_AudioSelfTest._Failures_k__BackingField != 0) {
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo,method);
			}
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_34 = Wardraft_Dev_AudioSelfTest._Failures_k__BackingField;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
			pSVar1 = System_String.Format("{0} CHECK(S) FAILED.",arg0);
		}
		if (pSVar3 != null) {
			System_Text_StringBuilder.AppendLine(pSVar3,pSVar1);
			pSVar3 = this.log;
			if (pSVar3 != null) {
				pSVar1 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar2 = &Wardraft_Dev_AudioSelfTest._LastReport_k__BackingField;
				*ppSVar2 = pSVar1;
				func_0x026009b8(ppSVar2,pSVar1);
				if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = Wardraft_Dev_AudioSelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar1);
				if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_AudioSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static IEnumerable<GunData> Guns()
	{
		byte bVar1;
		byte bVar2;
		MethodInfo *pMVar3;
		System_Object_array *pSVar4;
		System_Func_GunData__bool__o **ppSVar5;
		Il2CppClass *pIVar6;
		System_Collections_Generic_IEnumerable_GunData__o *pSVar7;
		long lVar8;
		System_String_o **ppSVar9;
		undefined8 uVar10;
		long lVar11;
		Il2CppClass *pIVar12;
		System_Func_GunData__bool__o *this;
		Wardraft_Dev_AudioSelfTest___c_o *object;

		pSVar4 = UnityEngine_Resources.FindObjectsOfTypeAll<object>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<GunData>__);
		if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
		}
		this = Wardraft_Dev_AudioSelfTest_<>c.__9__20_0;
		if (this == null) {
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			object = Wardraft_Dev_AudioSelfTest_<>c.__9;
			this = func_0x02600c80(System_Func<GunData,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(this,object, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Guns>b__20_0__, 0x0);
			ppSVar5 = &Wardraft_Dev_AudioSelfTest_<>c.__9__20_0;
			*ppSVar5 = this;
			func_0x026009b8(ppSVar5,this);
		}
		pMVar3 = Method_System_Linq_Enumerable_Where<GunData>__;
		if (*(long *)(Method_System_Linq_Enumerable_Where<GunData>__ + 0x38) == 0) {
			func_0x025e3510(Method_System_Linq_Enumerable_Where<GunData>__);
		}
		if (pSVar4 == null) {
			ppSVar9 = &"source";
		}
		else {
			if (this != null) {
				pIVar6 = *(Il2CppClass **)(*(long *)(pMVar3 + 0x38) + 0x10);
				if (((pIVar6._2).field_0x6d & 1) == 0) {
					pIVar6 = func_0x025e34b4();
				}
				pIVar12 = (pSVar4.obj).klass;
				bVar1 = (pIVar6._2).naturalAligment;
				bVar2 = (pIVar12._2).naturalAligment;
				if ((bVar1 <= bVar2) && ((pIVar12._2).typeHierarchy[(ulong)bVar1 - 1] == pIVar6)) {
					pIVar6 = *(Il2CppClass **)(*(long *)(pMVar3 + 0x38) + 0x10);
					if (((pIVar6._2).field_0x6d & 1) == 0) {
						pIVar6 = func_0x025e34b4(pIVar6);
						pIVar12 = (pSVar4.obj).klass;
						bVar2 = (pIVar12._2).naturalAligment;
					}
					bVar1 = (pIVar6._2).naturalAligment;
					if ((bVar1 <= bVar2) && ((pIVar12._2).typeHierarchy[(ulong)bVar1 - 1] == pIVar6)) {
						pIVar6 = *(Il2CppClass **)(*(long *)(pMVar3 + 0x38) + 0x10);
						if (((pIVar6._2).field_0x6d & 1) == 0) {
							pIVar6 = func_0x025e34b4(pIVar6);
							pIVar12 = (pSVar4.obj).klass;
							bVar2 = (pIVar12._2).naturalAligment;
						}
						bVar1 = (pIVar6._2).naturalAligment;
						if ((bVar1 <= bVar2) && ((pIVar12._2).typeHierarchy[(ulong)bVar1 - 1] == pIVar6)) {
							pSVar7 =  (*pIVar12.vtable[0xf].methodPtr)(pSVar4,this,pIVar12.vtable[0xf].method);
							return pSVar7;
						}
					}
		LAB_031832d4:
					ThrowInvalidCastException(pSVar4);
				}
				lVar11 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x20);
				if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
					lVar11 = func_0x025e34b4(lVar11);
				}
				lVar11 = func_0x02600b70(pSVar4,lVar11);
				if (lVar11 == 0) {
					pIVar6 = *(Il2CppClass **)(*(long *)(pMVar3 + 0x38) + 0x38);
					if (((pIVar6._2).field_0x6d & 1) == 0) {
						pIVar6 = func_0x025e34b4();
					}
					pIVar12 = (pSVar4.obj).klass;
					bVar1 = (pIVar6._2).naturalAligment;
					if (((pIVar12._2).naturalAligment < bVar1) || ((pIVar12._2).typeHierarchy[(ulong)bVar1 - 1] != pIVar6)) {
						if ((*(byte *)(*(long *)(*(long *)(pMVar3 + 0x38) + 0x50) + 0x135) & 1) == 0) {
							func_0x025e34b4();
						}
						pSVar7 = func_0x02600c80();
						FUN_03df9fa0(pSVar7,pSVar4,this,*(undefined8 *)(*(long *)(pMVar3 + 0x38) + 0x58));
					}
					else {
						if ((*(byte *)(*(long *)(*(long *)(pMVar3 + 0x38) + 0x40) + 0x135) & 1) == 0) {
							func_0x025e34b4();
						}
						pSVar7 = func_0x02600c80();
						pIVar6 = *(Il2CppClass **)(*(long *)(pMVar3 + 0x38) + 0x38);
						if (((pIVar6._2).field_0x6d & 1) == 0) {
							pIVar6 = func_0x025e34b4(pIVar6);
						}
						pIVar12 = (pSVar4.obj).klass;
						bVar1 = (pIVar6._2).naturalAligment;
						if (((pIVar12._2).naturalAligment < bVar1) || ((pIVar12._2).typeHierarchy[(ulong)bVar1 - 1] != pIVar6)) goto LAB_031832d4;
						FUN_03dfda44(pSVar7,pSVar4,this,*(undefined8 *)(*(long *)(pMVar3 + 0x38) + 0x48));
					}
				}
				else {
					if ((*(byte *)(*(long *)(*(long *)(pMVar3 + 0x38) + 0x28) + 0x135) & 1) == 0) {
						func_0x025e34b4();
					}
					pSVar7 = func_0x02600c80();
					lVar11 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x20);
					if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
						lVar11 = func_0x025e34b4(lVar11);
					}
					lVar8 = func_0x02600b70(pSVar4,lVar11);
					if (lVar8 == 0) {
						ThrowInvalidCastException(pSVar4,lVar11);
					}
					FUN_03df2fd0(pSVar7,lVar8,this,*(undefined8 *)(*(long *)(pMVar3 + 0x38) + 0x30));
				}
				return pSVar7;
			}
			ppSVar9 = &"predicate";
		}
		uVar10 = func_0x02600a20(ppSVar9);
		uVar10 = FUN_04e41aec(uVar10,0);
		FUN_02600b5c(uVar10,pMVar3);
	}

	[IteratorStateMachine(typeof(AudioSelfTest.<Clips>d__21))]
	private IEnumerator Clips(WinterAmbience amb)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<Clips>d__21_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_AudioSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = amb;
		func_0x026009b8(&__this_00[1].monitor,amb);
		return __this_00;
	}

	private void Routing()
	{
		int iVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		System_Func_KeyValuePair_AudioChannel__string___bool__o **ppSVar3;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar4;
		System_Func_KeyValuePair_AudioChannel__string___string__o **ppSVar5;
		System_Collections_Generic_IEnumerable_TResult__o *source;
		System_Collections_Generic_IEnumerable_string__o *values;
		System_String_o *pSVar6;
		UnityEngine_Object_o *pUVar7;
		System_Object_array *pSVar8;
		System_Func_AudioSource__bool__o **ppSVar9;
		System_Collections_Generic_List_object__o *__this_01;
		Il2CppObject *pIVar10;
		System_Collections_Generic_List_TSource__o *source_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Func_KeyValuePair_AudioChannel__string___bool__o *__this_02;
		System_Func_KeyValuePair_AudioChannel__string___string__o *__this_03;
		System_Func_AudioSource__bool__o *pSVar11;
		Wardraft_Dev_AudioSelfTest___c_o *pWVar12;
		undefined4 uStack_6c;
		undefined4 uStack_68;
		int iStack_64;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<AudioChannel,_string>_TypeInfo, method);
		System_Collections_Generic_Dictionary<Int32Enum,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<AudioChannel,_string>__ctor__);
		if (__this_00 != null) {
			System_Collections_Generic_Dictionary<Int32Enum,_object>.Add(__this_00,0,"Guns",  Method_System_Collections_Generic_Dictionary<AudioChannel,_string>_Add__);
			System_Collections_Generic_Dictionary<Int32Enum,_object>.Add(__this_00,4,"HeavyGuns",  Method_System_Collections_Generic_Dictionary<AudioChannel,_string>_Add__);
			System_Collections_Generic_Dictionary<Int32Enum,_object>.Add(__this_00,1,"Impacts",  Method_System_Collections_Generic_Dictionary<AudioChannel,_string>_Add__);
			System_Collections_Generic_Dictionary<Int32Enum,_object>.Add(__this_00,5,"Impacts",  Method_System_Collections_Generic_Dictionary<AudioChannel,_string>_Add__);
			System_Collections_Generic_Dictionary<Int32Enum,_object>.Add(__this_00,6,"Ambience",  Method_System_Collections_Generic_Dictionary<AudioChannel,_string>_Add__);
			System_Collections_Generic_Dictionary<Int32Enum,_object>.Add(__this_00,2,"UI",  Method_System_Collections_Generic_Dictionary<AudioChannel,_string>_Add__);
			System_Collections_Generic_Dictionary<Int32Enum,_object>.Add(__this_00,3,"Voice",  Method_System_Collections_Generic_Dictionary<AudioChannel,_string>_Add__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_02 = Wardraft_Dev_AudioSelfTest_<>c.__9__22_0;
			if (__this_02 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar12 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				__this_02 =  func_0x02600c80(System_Func<KeyValuePair<AudioChannel,_string>,_bool>_TypeInfo);
				System_Func<KeyValuePair<Int32Enum,_object>,_bool>.ctor(__this_02,pWVar12, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Routing>b__22_0__, 0x0);
				ppSVar3 = &Wardraft_Dev_AudioSelfTest_<>c.__9__22_0;
				*ppSVar3 = __this_02;
				func_0x026009b8(ppSVar3,__this_02);
			}
			pSVar4 = System_Linq_Enumerable.Where<KeyValuePair<Int32Enum,_object>>(__this_00, __this_02,  Method_System_Linq_Enumerable_Where<KeyValuePair<AudioChannel,_string>>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			__this_03 = Wardraft_Dev_AudioSelfTest_<>c.__9__22_1;
			if (__this_03 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				pWVar12 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				__this_03 =  func_0x02600c80(System_Func<KeyValuePair<AudioChannel,_string>,_string>_TypeInfo);
				System_Func<KeyValuePair<Int32Enum,_object>,_object>.ctor(__this_03,pWVar12, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Routing>b__22_1__, 0x0);
				ppSVar5 = &Wardraft_Dev_AudioSelfTest_<>c.__9__22_1;
				*ppSVar5 = __this_03;
				func_0x026009b8(ppSVar5,__this_03);
			}
			source = System_Linq_Enumerable.Select<KeyValuePair<Int32Enum,_object>,_object>(pSVar4,__this_03,  Method_System_Linq_Enumerable_Select<KeyValuePair<AudioChannel,_string>,_string>__);
			values =  System_Linq_Enumerable.ToList<object>(source, Method_System_Linq_Enumerable_ToList<string>__);
			if (values != null) {
				iVar1 = *(int *)&values[1].klass;
				pSVar6 = System_String.Join(", ",values);
				method_00 = 0x0;
				pSVar6 = System_String.Concat("B. mixer: Master > Guns (> HeavyGuns) / Impacts / Ambience / UI / Voice, every channel routed (",pSVar6," wrong)");
				Wardraft_Dev_AudioSelfTest.Check(this,iVar1 == 0,pSVar6,method_00);
				pUVar7 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar2) {
					if (pUVar7 == null) goto LAB_028d6d1c;
					pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<AudioSource>__);
					if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
					}
					pSVar11 = Wardraft_Dev_AudioSelfTest_<>c.__9__22_2;
					if (pSVar11 == null) {
						if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
						}
						pWVar12 = Wardraft_Dev_AudioSelfTest_<>c.__9;
						pSVar11 =  func_0x02600c80(System_Func<AudioSource,_bool>_TypeInfo);
						method_00 = 0x0;
						System_Func<object,_bool>.ctor(pSVar11,pWVar12, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Routing>b__22_2__, 0x0);
						ppSVar9 = &Wardraft_Dev_AudioSelfTest_<>c.__9__22_2;
						*ppSVar9 = pSVar11;
						func_0x026009b8(ppSVar9,pSVar11);
					}
					pSVar4 = System_Linq_Enumerable.Where<object>(pSVar8, pSVar11, Method_System_Linq_Enumerable_Where<AudioSource>__);
					__this_01 =  System_Linq_Enumerable.ToList<object>(pSVar4, Method_System_Linq_Enumerable_ToList<AudioSource>__);
				}
				else {
					__this_01 =  func_0x02600c80(System_Collections_Generic_List<AudioSource>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<AudioSource>__ctor__);
				}
				if (__this_01 != null) {
					iStack_64 = __this_01._size;
					if (iStack_64 < 1) {
						bVar2 = false;
					}
					else {
						if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Dev_AudioSelfTest_<>c.__9__22_3;
						if (pSVar11 == null) {
							if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar12 = Wardraft_Dev_AudioSelfTest_<>c.__9;
							pSVar11 =  func_0x02600c80(System_Func<AudioSource,_bool>_TypeInfo);
							method_00 = 0x0;
							System_Func<object,_bool>.ctor(pSVar11,pWVar12, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Routing>b__22_3__, 0x0);
							ppSVar9 = &Wardraft_Dev_AudioSelfTest_<>c.__9__22_3;
							*ppSVar9 = pSVar11;
							func_0x026009b8(ppSVar9,pSVar11);
						}
						bVar2 = System_Linq_Enumerable.All<object>(__this_01, pSVar11, Method_System_Linq_Enumerable_All<AudioSource>__);
						iStack_64 = __this_01._size;
					}
					pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_64);
					pSVar6 = System_String.Format("B. voice chat speaker = top priority 0 (never the voice dropped in a firefight) ({0} speakers)",pIVar10);
					if (this != null) {
						Wardraft_Dev_AudioSelfTest.Check(this,bVar2,pSVar6,method_00);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<AudioSource>__);
						if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
						}
						pSVar11 = Wardraft_Dev_AudioSelfTest_<>c.__9__22_4;
						if (pSVar11 == null) {
							if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
							}
							pWVar12 = Wardraft_Dev_AudioSelfTest_<>c.__9;
							pSVar11 =  func_0x02600c80(System_Func<AudioSource,_bool>_TypeInfo);
							method_00 = 0x0;
							System_Func<object,_bool>.ctor(pSVar11,pWVar12, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Routing>b__22_4__, 0x0);
							ppSVar9 = &Wardraft_Dev_AudioSelfTest_<>c.__9__22_4;
							*ppSVar9 = pSVar11;
							func_0x026009b8(ppSVar9,pSVar11);
						}
						pSVar4 = System_Linq_Enumerable.Where<object>(pSVar8, pSVar11,  Method_System_Linq_Enumerable_Where<AudioSource>__);
						source_00 = System_Linq_Enumerable.ToList<object>(pSVar4, Method_System_Linq_Enumerable_ToList<AudioSource>__);
						if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
						}
						pSVar11 = Wardraft_Dev_AudioSelfTest_<>c.__9__22_5;
						if (pSVar11 == null) {
							if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
							}
							pWVar12 = Wardraft_Dev_AudioSelfTest_<>c.__9;
							pSVar11 =  func_0x02600c80(System_Func<AudioSource,_bool>_TypeInfo);
							method_00 = 0x0;
							System_Func<object,_bool>.ctor(pSVar11,pWVar12, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Routing>b__22_5__, 0x0);
							ppSVar9 = &Wardraft_Dev_AudioSelfTest_<>c.__9__22_5;
							*ppSVar9 = pSVar11;
							func_0x026009b8(ppSVar9,pSVar11);
						}
						bVar2 = System_Linq_Enumerable.All<object>(source_00, pSVar11, Method_System_Linq_Enumerable_All<AudioSource>__);
						if (source_00 != null) {
							uStack_68 = *(undefined4 *)(source_00 + 0x18);
							pIVar10 = func_0x02600b74(int_TypeInfo,&uStack_68);
							pSVar6 = System_String.Format("B. live voice speakers route to Voice ({0})",pIVar10);
							Wardraft_Dev_AudioSelfTest.Check(this,bVar2,pSVar6,method_00);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar8 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<WinterAmbience>__);
							pUVar7 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar8,  Method_System_Linq_Enumerable_FirstOrDefault<WinterAmbience>__);
							bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (bVar2) {
								if (pUVar7 == null) goto LAB_028d6d1c;
								pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_Component_GetComponentsInChildren<AudioSource>__);
							}
							else {
								pSVar8 = func_0x02600adc(UnityEngine_AudioSource___TypeInfo,0);
							}
							if (pSVar8 != null) {
								if (pSVar8.Length == 0) {
									bVar2 = false;
									uStack_6c = 0;
								}
								else {
									if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar11 = Wardraft_Dev_AudioSelfTest_<>c.__9__22_6;
									if (pSVar11 == null) {
										if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar12 = Wardraft_Dev_AudioSelfTest_<>c.__9;
										pSVar11 =  func_0x02600c80(System_Func<AudioSource,_bool>_TypeInfo);
										method_00 = 0x0;
										System_Func<object,_bool>.ctor(pSVar11,pWVar12, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<Routing>b__22_6__, 0x0);
										ppSVar9 = &Wardraft_Dev_AudioSelfTest_<>c.__9__22_6;
										*ppSVar9 = pSVar11;
										func_0x026009b8(ppSVar9,pSVar11);
									}
									bVar2 = System_Linq_Enumerable.All<object>(pSVar8, pSVar11,  Method_System_Linq_Enumerable_All<AudioSource>__);
									uStack_6c = (undefined4)pSVar8.Length;
								}
								pIVar10 = func_0x02600b74(int_TypeInfo,&uStack_6c);
								pSVar6 = System_String.Format("B. ambience: {0} sources, all Ambience group, lowest priority (gives way first)",pIVar10);
								Wardraft_Dev_AudioSelfTest.Check(this,bVar2,pSVar6,method_00);
								return;
							}
						}
					}
				}
			}
		}
		LAB_028d6d1c:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(AudioSelfTest.<IndoorOutdoor>d__23))]
	private IEnumerator IndoorOutdoor(MapDefinition map, WinterAmbience amb)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<IndoorOutdoor>d__23_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		__this_00[1].monitor = map;
		func_0x026009b8(&__this_00[1].monitor,map);
		*(Wardraft_Maps_WinterAmbience_o **)&__this_00[1].field_0x10 = amb;
		func_0x026009b8(&__this_00[1].field_0x10,amb);
		return __this_00;
	}

	[IteratorStateMachine(typeof(AudioSelfTest.<Wait>d__24))]
	private static IEnumerator Wait(float s)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<Wait>d__24_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(float *)&this[1].monitor = s;
		return this;
	}

	private void Taps(MapDefinition map)
	{
		int iVar1;
		int type;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		Il2CppObject *pIVar7;
		Il2CppClass *pIVar8;
		System_Action_AudioSource__SoundSet__o *value;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_Camera_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		long lVar9;
		UnityEngine_Object_o *pUVar10;
		System_String_o *pSVar11;
		System_Func_Collider__bool__o **ppSVar12;
		UnityEngine_Object_o *x;
		System_String_array *values;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar13;
		ulong uVar14;
		System_Object_array *pSVar15;
		undefined8 *puVar16;
		ulong uVar17;
		System_Func_Collider__bool__o *pSVar18;
		Il2CppObject *pIVar19;
		Wardraft_Dev_AudioSelfTest___c_o *pWVar20;
		System_String_o *pSVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o position;
		int iStack_104;
		Wardraft_Effects_SurfaceType_c *pWStack_100;
		Il2CppObject *pIStack_f8;
		int iStack_f0;
		System_ValueTuple_Int32Enum__object__o SStack_e0;
		System_ValueTuple_Int32Enum__object__o SStack_d0;
		System_ValueTuple_Int32Enum__object__o SStack_c0;
		System_ValueTuple_Int32Enum__object__o SStack_b0;
		System_ValueTuple_Int32Enum__object__o SStack_a0;

		pIVar7 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<>c__DisplayClass25_0_TypeInfo);
		System_Object.ctor(pIVar7);
		pIVar8 = func_0x02600c80(System_Collections_Generic_List<AudioClip>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pIVar8, Method_System_Collections_Generic_List<AudioClip>__ctor__);
		if (pIVar7 != null) {
			pIVar19 = pIVar7 + 1;
			pIVar19.klass = pIVar8;
			func_0x026009b8(pIVar19,pIVar8);
			value =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo);
			System_Action<object,_object>.ctor(value,pIVar7, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c__DisplayClass25_0_<Taps>b__0__, 0x0);
			Wardraft_Audio_SfxPool.add_Played(value);
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<string>__ctor__);
			__this_01 = UnityEngine_Camera.get_main();
			if ((__this_01 != null) && (__this_02 = UnityEngine_Component.get_transform(__this_01), __this_02 != null)) {
				UVar25 = UnityEngine_Transform.get_position(__this_02);
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar24 = (pUVar13.forwardVector).x;
				fVar22 = (pUVar13.forwardVector).y;
				fVar23 = (pUVar13.forwardVector).z;
				lVar9 = func_0x02600adc(System_ValueTuple<SurfaceType,_string>___TypeInfo,6);
				pWStack_100 = 0x0;
				pIStack_f8 = 0x0;
				System_ValueTuple<Int32Enum,_object>.ctor(&pWStack_100,4, "Tap_Snow", Method_System_ValueTuple<SurfaceType,_string>__ctor__);
				if (lVar9 != 0) {
					if (*(int *)(lVar9 + 0x18) != 0) {
						*(Il2CppObject **)(lVar9 + 0x28) = pIStack_f8;
						*(Wardraft_Effects_SurfaceType_c **)(lVar9 + 0x20) = pWStack_100;
						func_0x026009b8(lVar9 + 0x28,0);
						SStack_a0.Item1 = 0;
						SStack_a0._4_4_ = 0;
						SStack_a0.Item2 = 0x0;
						System_ValueTuple<Int32Enum,_object>.ctor(&SStack_a0,3,"Tap_Metal", Method_System_ValueTuple<SurfaceType,_string>__ctor__);
						if (1 < *(uint *)(lVar9 + 0x18)) {
							*(Il2CppObject **)(lVar9 + 0x38) = SStack_a0.Item2;
							*(undefined8 *)(lVar9 + 0x30) = SStack_a0._0_8_;
							func_0x026009b8(lVar9 + 0x38,0);
							SStack_b0.Item1 = 0;
							SStack_b0._4_4_ = 0;
							SStack_b0.Item2 = 0x0;
							System_ValueTuple<Int32Enum,_object>.ctor(&SStack_b0,2,"Wood_HitTree", Method_System_ValueTuple<SurfaceType,_string>__ctor__);
							if (2 < *(uint *)(lVar9 + 0x18)) {
								*(Il2CppObject **)(lVar9 + 0x48) = SStack_b0.Item2;
								*(undefined8 *)(lVar9 + 0x40) = SStack_b0._0_8_;
								func_0x026009b8(lVar9 + 0x48,0);
								SStack_c0.Item1 = 0;
								SStack_c0._4_4_ = 0;
								SStack_c0.Item2 = 0x0;
								System_ValueTuple<Int32Enum,_object>.ctor(&SStack_c0,1,"Tap_Concrete", Method_System_ValueTuple<SurfaceType,_string>__ctor__);
								if (3 < *(uint *)(lVar9 + 0x18)) {
									*(Il2CppObject **)(lVar9 + 0x58) = SStack_c0.Item2;
									*(undefined8 *)(lVar9 + 0x50) = SStack_c0._0_8_;
									func_0x026009b8(lVar9 + 0x58,0);
									SStack_d0.Item1 = 0;
									SStack_d0._4_4_ = 0;
									SStack_d0.Item2 = 0x0;
									System_ValueTuple<Int32Enum,_object>.ctor(&SStack_d0,6,"Tap_Tile",  Method_System_ValueTuple<SurfaceType,_string>__ctor__);
									if (4 < *(uint *)(lVar9 + 0x18)) {
										*(Il2CppObject **)(lVar9 + 0x68) = SStack_d0.Item2;
										*(undefined8 *)(lVar9 + 0x60) = SStack_d0._0_8_;
										func_0x026009b8(lVar9 + 0x68,0);
										SStack_e0.Item1 = 0;
										SStack_e0._4_4_ = 0;
										SStack_e0.Item2 = 0x0;
										method_00 = Method_System_ValueTuple<SurfaceType,_string>__ctor__;
										System_ValueTuple<Int32Enum,_object>.ctor(&SStack_e0,7,"Tap_Fabric",  Method_System_ValueTuple<SurfaceType,_string>__ctor__);
										if (5 < *(uint *)(lVar9 + 0x18)) {
											fVar24 = UVar25.x + fVar24;
											fVar22 = UVar25.y + fVar22;
											fVar23 = UVar25.z + fVar23;
											*(Il2CppObject **)(lVar9 + 0x78) = SStack_e0.Item2;
											*(undefined8 *)(lVar9 + 0x70) = SStack_e0._0_8_;
											func_0x026009b8(lVar9 + 0x78,0);
											if ((int)*(ulong *)(lVar9 + 0x18) < 1) {
												iStack_104 = 0;
											}
											else {
												iStack_104 = 0;
												uVar17 = 0;
												uVar14 = *(ulong *)(lVar9 + 0x18) & 0xffffffff;
												puVar16 = (undefined8 *)(lVar9 + 0x28);
												do {
													if (uVar14 <= uVar17) goto LAB_028d7b18;
													pIVar8 = pIVar19.klass;
													if (pIVar8 == null) goto LAB_028d7b14;
													iVar6 = *(int *)&(pIVar8._1).namespaze;
													iVar1 = *(int *)((long)&(pIVar8._1).namespaze + 4);
													type = *(int *)(puVar16 + -1);
													pSVar21 = *puVar16;
													*(undefined4 *)&(pIVar8._1).namespaze = 0;
													*(int *)((long)&(pIVar8._1).namespaze + 4) = iVar1 + 1;
													if (0 < iVar6) {
														System_Array.Clear((pIVar8._1).name,0,iVar6);
													}
													if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UVar25.y = fVar22;
													UVar25.x = fVar24;
													UVar25.z = fVar23;
													Wardraft_Audio_SurfaceAudio.PlayTap(type,UVar25,3.0,false);
													pIVar8 = pIVar19.klass;
													if (pIVar8 == null) goto LAB_028d7b14;
													if (*(int *)&(pIVar8._1).namespaze == 1) {
														pUVar10 =  System_Collections_Generic_List<object>.get_Item(pIVar8,0, Method_System_Collections_Generic_List<AudioClip>_get_Item__);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
														if (bVar4) {
															if (((pIVar19.klass == null) || (pUVar10 =  System_Collections_Generic_List<object>.get_Item( pIVar19.klass,0, 

																										Method_System_Collections_Generic_List<AudioClip>_get_Item__), pUVar10 == null)) || (pSVar11 = UnityEngine_Object.get_name(pUVar10), pSVar11 == null)) goto LAB_028d7b14;
															bVar4 = System_String.StartsWith(pSVar11,pSVar21);
															iStack_104 = iStack_104 + (uint)bVar4;
														}
													}
													pWStack_100 =  CONCAT44(pWStack_100._4_4_,type);
													pIVar7 =  func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&pWStack_100);
													pSVar21 = "{0} -> {1}";
													pIVar8 = pIVar19.klass;
													if (pIVar8 == null) goto LAB_028d7b14;
													pSVar11 = "nothing";
													if (0 < *(int *)&(pIVar8._1).namespaze) {
														pUVar10 =  System_Collections_Generic_List<object>.get_Item(pIVar8,0, Method_System_Collections_Generic_List<AudioClip>_get_Item__);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
														pSVar11 = "nothing";
														if (bVar4) {
															if ((pIVar19.klass == null) || (pUVar10 =  System_Collections_Generic_List<object>.get_Item( pIVar19.klass,0, 

																										Method_System_Collections_Generic_List<AudioClip>_get_Item__), pUVar10 == null)) goto LAB_028d7b14;
															pSVar11 = UnityEngine_Object.get_name(pUVar10);
														}
													}
													method_00 = 0x0;
													pSVar21 = System_String.Format(pSVar21,pIVar7,pSVar11);
													pMVar3 = Method_System_Collections_Generic_List<string>_Add__;
													if (__this_00 == null) goto LAB_028d7b14;
													pSVar15 = __this_00._items;
													__this_00._version = __this_00._version + 1;
													if (pSVar15 == null) goto LAB_028d7b14;
													uVar2 = __this_00._size;
													if (uVar2 < (uint)pSVar15.Length) {
														__this_00._size = uVar2 + 1;
														pSVar15[(int)uVar2] = pSVar21;
														func_0x026009b8();
													}
													else {
														System_Collections_Generic_List<object>.AddWithResize(__this_00,pSVar21, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
													}
													uVar14 = (ulong)*(uint *)(lVar9 + 0x18);
													uVar17 = uVar17 + 1;
													puVar16 = puVar16 + 2;
												} while ((long)uVar17 < (long)(int)*(uint *)(lVar9 + 0x18));
											}
											pIVar8 = pIVar19.klass;
											if (pIVar8 != null) {
												iVar6 = *(int *)&(pIVar8._1).namespaze;
												iVar1 = *(int *)((long)&(pIVar8._1).namespaze + 4);
												*(undefined4 *)&(pIVar8._1).namespaze = 0;
												*(int *)((long)&(pIVar8._1).namespaze + 4) = iVar1 + 1;
												if (0 < iVar6) {
													method_00 = 0x0;
													System_Array.Clear((pIVar8._1).name,0,iVar6);
												}
												if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												position.y = fVar22;
												position.x = fVar24;
												position.z = fVar23;
												Wardraft_Audio_SurfaceAudio.PlayTap(4,position,0.05,false);
												if (pIVar19.klass != null) {
													iVar6 = *(int *)&(pIVar19.klass._1).namespaze;
													Wardraft_Audio_SfxPool.remove_Played(value);
													pSVar21 = System_String.Join(", ", __this_00);
													pSVar21 = System_String.Concat("D. hand taps pick the surface's sound: ",pSVar21);
													Wardraft_Dev_AudioSelfTest.Check(this,iStack_104 == 6,pSVar21,method_00);
													Wardraft_Dev_AudioSelfTest.Check(this,iVar6 == 0,"D. a hand resting / sliding slowly makes no sound (below the minimum tap speed)",method_00);
													if (map != null) {
														pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(map,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
														if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
														}
														pSVar18 = Wardraft_Dev_AudioSelfTest_<>c. __9__25_1;
														if (pSVar18 == null) {
															if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
															}
															pWVar20 = Wardraft_Dev_AudioSelfTest_<>c.__9;
															pSVar18 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
															method_00 = 0x0;
															System_Func<object,_bool>.ctor(pSVar18, pWVar20, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c_<Taps>b__25_1__, 0x0);
															ppSVar12 = &Wardraft_Dev_AudioSelfTest_<>c. __9__25_1;
															*ppSVar12 = pSVar18;
															func_0x026009b8(ppSVar12,pSVar18);
														}
														pUVar10 =  System_Linq_Enumerable.FirstOrDefault<object>( pSVar15,pSVar18,  Method_System_Linq_Enumerable_FirstOrDefault<Collider>__);
														if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
														}
														pSVar18 = Wardraft_Dev_AudioSelfTest_<>c. __9__25_2;
														if (pSVar18 == null) {
															if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
															}
															pWVar20 = Wardraft_Dev_AudioSelfTest_<>c.__9;
															pSVar18 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
															method_00 = 0x0;
															System_Func<object,_bool>.ctor(pSVar18, pWVar20, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c_<Taps>b__25_2__, 0x0);
															ppSVar12 = &Wardraft_Dev_AudioSelfTest_<>c. __9__25_2;
															*ppSVar12 = pSVar18;
															func_0x026009b8(ppSVar12,pSVar18);
														}
														x =  System_Linq_Enumerable.FirstOrDefault<object>( pSVar15,pSVar18,  Method_System_Linq_Enumerable_FirstOrDefault<Collider>__);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
														if ((bVar4) && (iVar6 = Wardraft_Effects_ImpactSurface.Of(pUVar10,4), iVar6 == 4)) {
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar4 = UnityEngine_Object.op_Inequality(x,null);
															if (bVar4) {
																iVar6 = Wardraft_Effects_ImpactSurface.Of(x,4);
																bVar4 = iVar6 == 6;
															}
															else {
																bVar4 = false;
															}
														}
														else {
															bVar4 = false;
														}
														values = func_0x02600adc(string___TypeInfo,6);
														if (values != null) {
															if ((int)values.Length != 0) {
																values[0] = "D. map surfaces: ground = ";
																func_0x026009b8();
																if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																bVar5 = UnityEngine_Object.op_Inequality(pUVar10,null);
																pSVar21 = "-";
																if (bVar5) {
																	iStack_f0 = Wardraft_Effects_ImpactSurface.Of(pUVar10,4);
																	pWStack_100 = Wardraft_Effects_SurfaceType_TypeInfo;
																	pIStack_f8 = 0xffffffffffffffff;
																	pSVar21 = System_Enum.ToString(&pWStack_100);
																}
																if (1 < (uint)values.Length) {
																	values[1] = pSVar21;
																	func_0x026009b8(values.m_Items + 1);
																	if (2 < (uint)values.Length) {
																		values[2] = ", a tiled floor (";
																		func_0x026009b8();
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		bVar5 = UnityEngine_Object.op_Inequality(x,null);
																		pSVar21 = "none";
																		if (bVar5) {
																			if (x == null) goto LAB_028d7b14;
																			pSVar21 = UnityEngine_Object.get_name(x);
																		}
																		if (3 < (uint)values.Length) {
																			values[3] = pSVar21;
																			func_0x026009b8(values.m_Items + 3);
																			if (4 < (uint)values.Length) {
																				values[4] = ") = ";
																				func_0x026009b8();
																				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				bVar5 = UnityEngine_Object.op_Inequality(x,null);
																				pSVar21 = "-";
																				if (bVar5) {
																					iStack_f0 = Wardraft_Effects_ImpactSurface.Of(x,4);
																					pWStack_100 = Wardraft_Effects_SurfaceType_TypeInfo;
																					pIStack_f8 = 0xffffffffffffffff;
																					pSVar21 = System_Enum.ToString(&pWStack_100);
																				}
																				if (5 < (uint)values.Length) {
																					values[5] = pSVar21;
																					func_0x026009b8();
																					pSVar21 = System_String.Concat(values);
																					if (this != null) {
																						Wardraft_Dev_AudioSelfTest.Check(this,bVar4,pSVar21,method_00);
																						return;
																					}
																					goto LAB_028d7b14;
																				}
																			}
																		}
																	}
																}
															}
															goto LAB_028d7b18;
														}
													}
												}
											}
											goto LAB_028d7b14;
										}
									}
								}
							}
						}
					}
		LAB_028d7b18:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_028d7b14:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(AudioSelfTest.<Whiz>d__26))]
	private IEnumerator Whiz()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<Whiz>d__26_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_AudioSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(AudioSelfTest.<Firefight>d__27))]
	private IEnumerator Firefight(MapDefinition map)
	{
		System_Collections_IEnumerator_o *__this_00;
		Wardraft_Maps_MapDefinition_o *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<Firefight>d__27_TypeInfo,map);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Spatial()
	{
		bool bVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		System_Object_array *pSVar5;
		UnityEngine_Object_o *pUVar6;
		System_Collections_Generic_IEnumerable_TSource__o *source;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_Transform_o *pUVar7;
		System_String_o *pSVar8;
		UnityEngine_Object_o *pUVar9;
		System_Object_array *pSVar10;
		long lVar11;
		Il2CppObject *pIVar12;
		Il2CppObject *arg1;
		System_String_o *line;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		ulong uVar14;
		float fVar15;
		ulong uVar16;
		float fVar17;
		float fVar18;
		float fStack_88;
		float fStack_84;
		float fStack_78;
		float fStack_74;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pSVar5 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<WinterAmbience>__);
		pUVar6 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar5,  Method_System_Linq_Enumerable_FirstOrDefault<WinterAmbience>__);
		bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar4) {
			source =  func_0x02600adc(UnityEngine_AudioSource___TypeInfo,3);
			if ((pUVar6 == null) || (source == null)) goto LAB_028d8464;
			if (*(int *)(source + 0x18) == 0) {
		LAB_028d8468:
				ThrowIndexOutOfRangeException();
			}
			*(void **)(source + 0x20) = pUVar6[6].monitor;
			func_0x026009b8(source + 0x20);
			if (*(uint *)(source + 0x18) < 2) goto LAB_028d8468;
			*(longlong *)(source + 0x28) = pUVar6[6].m_CachedPtr;
			func_0x026009b8(source + 0x28);
			if (*(uint *)(source + 0x18) < 3) goto LAB_028d8468;
			*(UnityEngine_Object_c **)(source + 0x30) = pUVar6[7].klass;
			func_0x026009b8();
		}
		else {
			source =  func_0x02600adc(UnityEngine_AudioSource___TypeInfo,0);
		}
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,Method_System_Collections_Generic_List<string>__ctor__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<AudioSource>__);
		if (pSVar5 != null) {
			if ((int)pSVar5.Length < 1) {
				fVar15 = 0.0;
				fStack_88 = 0.0;
			}
			else {
				fStack_88 = 0.0;
				fVar15 = 0.0;
				uVar16 = 0;
				uVar14 = pSVar5.Length & 0xffffffff;
				do {
					if (uVar14 <= uVar16) goto LAB_028d8468;
					pUVar6 = pSVar5[uVar16];
					bVar4 = System_Linq_Enumerable.Contains<object>(source,pUVar6,  Method_System_Linq_Enumerable_Contains<AudioSource>__);
					if (!bVar4) {
						if ((pUVar6 == null) || (pUVar7 = UnityEngine_Component.get_transform(pUVar6), pUVar7 == null)) goto LAB_028d8464;
						pUVar7 = UnityEngine_Transform.get_parent(pUVar7);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
						if (bVar4) {
							pUVar7 = UnityEngine_Component.get_transform(pUVar6);
							if ((pUVar7 == null) || (pUVar7 = UnityEngine_Transform.get_parent(pUVar7), pUVar7 == null)) goto LAB_028d8464;
							pSVar8 = UnityEngine_Object.get_name(pUVar7);
							bVar4 = System_String.op_Equality(pSVar8,"[SfxPool]");
							if ((bVar4) && (bVar4 = UnityEngine_AudioSource.get_isPlaying(pUVar6), !bVar4)) goto LAB_028d8398;
						}
						pUVar9 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(pUVar6);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
						if (bVar4) {
							pUVar9 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(pUVar6);
							if (pUVar9 == null) goto LAB_028d8464;
							pSVar8 = UnityEngine_Object.get_name(pUVar9);
							bVar4 = System_String.op_Equality(pSVar8,"UI");
							if (!bVar4) {
								pUVar9 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(pUVar6);
								if (pUVar9 == null) goto LAB_028d8464;
								pSVar8 = UnityEngine_Object.get_name(pUVar9);
								bVar4 = System_String.op_Equality(pSVar8,"Voice");
								if (!bVar4) goto LAB_028d8040;
							}
						}
						else {
		LAB_028d8040:
							pUVar9 =  UnityEngine_Component.GetComponentInParent<object>(pUVar6,  Method_UnityEngine_Component_GetComponentInParent<Camera>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
							if (!bVar4) {
								pUVar9 =  UnityEngine_Component.GetComponent<object>(pUVar6,  Method_UnityEngine_Component_GetComponent<LobbyMusic>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
								if (!bVar4) {
									fVar17 = UnityEngine_AudioSource.get_spatialBlend(pUVar6);
									if (0.999 <= fVar17) {
										bVar4 = true;
									}
									else {
										pUVar9 =  UnityEngine_Component.GetComponentInParent<object>(pUVar6,  Method_UnityEngine_Component_GetComponentInParent<GunAudio>__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
										if (bVar4) {
											fVar17 = UnityEngine_AudioSource.get_spatialBlend(pUVar6);
											bVar4 = 0.4 <= fVar17;
										}
										else {
											bVar4 = false;
										}
									}
									fVar17 = UnityEngine_AudioSource.get_maxDistance(pUVar6);
									fVar18 = UnityEngine_AudioSource.get_minDistance(pUVar6);
									if (fVar17 <= fVar18) {
										bVar1 = false;
									}
									else {
										fVar17 = UnityEngine_AudioSource.get_maxDistance(pUVar6);
										bVar1 = fVar17 <= 1000.0;
									}
									fVar15 = (float)((int)fVar15 + 1);
									if (!(bool)(bVar1 & bVar4)) {
										if (__this_00 == null) goto LAB_028d8464;
										fStack_88 = (float)((int)fStack_88 + 1);
										if (__this_00._size < 5) {
											pSVar10 = func_0x02600adc(object___TypeInfo,4);
											pSVar8 = UnityEngine_Object.get_name(pUVar6);
											if (pSVar10 == null) goto LAB_028d8464;
											if ((pSVar8 != null) && (lVar11 = func_0x02600b70(pSVar8,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) {
		LAB_028d846c:
												uVar13 = func_0x02600cac();
												FUN_02600b5c(uVar13,0);
											}
											if ((int)pSVar10.Length == 0) goto LAB_028d8468;
											pSVar10[0] = pSVar8;
											func_0x026009b8(pSVar10.m_Items,pSVar8);
											fStack_74 = UnityEngine_AudioSource.get_spatialBlend(pUVar6);
											pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_74);
											if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028d846c;
											if ((uint)pSVar10.Length < 2) goto LAB_028d8468;
											pSVar10[1] = pIVar12;
											func_0x026009b8(pSVar10.m_Items + 1,pIVar12);
											fStack_78 = UnityEngine_AudioSource.get_minDistance(pUVar6);
											pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_78);
											if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028d846c;
											if ((uint)pSVar10.Length < 3) goto LAB_028d8468;
											pSVar10[2] = pIVar12;
											func_0x026009b8(pSVar10.m_Items + 2,pIVar12);
											fStack_84 = UnityEngine_AudioSource.get_maxDistance(pUVar6);
											pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_84);
											if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028d846c;
											if ((uint)pSVar10.Length < 4) goto LAB_028d8468;
											pSVar10[3] = pIVar12;
											func_0x026009b8(pSVar10.m_Items + 3,pIVar12);
											pSVar8 = System_String.Format("{0} blend {1} {2}-{3}",pSVar10);
											pMVar3 = Method_System_Collections_Generic_List<string>_Add__;
											pSVar10 = __this_00._items;
											__this_00._version = __this_00._version + 1;
											if (pSVar10 == null) goto LAB_028d8464;
											uVar2 = __this_00._size;
											if (uVar2 < (uint)pSVar10.Length) {
												__this_00._size = uVar2 + 1;
												pSVar10[(int)uVar2] = pSVar8;
												func_0x026009b8();
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(__this_00,pSVar8, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
											}
										}
									}
								}
							}
						}
					}
		LAB_028d8398:
					uVar2 = (uint)pSVar5.Length;
					uVar14 = (ulong)uVar2;
					uVar16 = uVar16 + 1;
				} while ((long)uVar16 < (long)(int)uVar2);
			}
			fStack_74 = fVar15;
			pIVar12 = func_0x02600b74(int_TypeInfo,&fStack_74);
			fStack_78 = fStack_88;
			arg1 = func_0x02600b74(int_TypeInfo,&fStack_78);
			pSVar8 = System_String.Join("; ", __this_00);
			line = System_String.Format("G. {0} world sound sources, all 3D with a sane distance range ({1} not: {2}); built-in Unity 3D audio (no spatializer plugin in the project)",pIVar12,arg1,pSVar8);
			Wardraft_Dev_AudioSelfTest.Check(this,fStack_88 == 0.0,line,pSVar8);
			return;
		}
		LAB_028d8464:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(AudioSelfTest.<Openings>d__29))]
	private IEnumerator Openings(MapDefinition map, WinterAmbience amb)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<Openings>d__29_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		*(Wardraft_Maps_MapDefinition_o **)&__this_00[1].field_0x10 = map;
		func_0x026009b8(&__this_00[1].field_0x10,map);
		__this_00[1].monitor = amb;
		func_0x026009b8(&__this_00[1].monitor,amb);
		return __this_00;
	}

	private void NoAnimalsNoTowerLoop(WinterAmbience amb)
	{
		Il2CppType *handle;
		bool bVar1;
		bool bVar2;
		System_Object_array *source;
		System_Func_AudioSource__string__o **ppSVar3;
		System_Collections_Generic_IEnumerable_TResult__o *pSVar4;
		System_Collections_Generic_List_TSource__o *source_00;
		System_Func_string__bool__o **ppSVar5;
		System_Type_o *__this_00;
		System_Reflection_FieldInfo_array *source_01;
		System_Func_FieldInfo__string__o **ppSVar6;
		System_Collections_Generic_List_TSource__o *source_02;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *line;
		System_Func_AudioSource__string__o *__this_01;
		System_Func_string__bool__o *pSVar7;
		Wardraft_Dev_AudioSelfTest___c_o *pWVar8;
		System_Func_FieldInfo__string__o *__this_02;
		undefined4 uStack_64;
		undefined1 auStack_58 [4];
		undefined4 uStack_54;

		if (amb != null) {
			source = UnityEngine_Component.GetComponentsInChildren<object>(amb,true,  Method_UnityEngine_Component_GetComponentsInChildren<AudioSource>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			__this_01 = Wardraft_Dev_AudioSelfTest_<>c.__9__30_0;
			if (__this_01 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				pWVar8 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				__this_01 =  func_0x02600c80(System_Func<AudioSource,_string>_TypeInfo);
				System_Func<object,_object>.ctor(__this_01,pWVar8, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<NoAnimalsNoTowerLoop>b__30_0__, 0x0);
				ppSVar3 = &Wardraft_Dev_AudioSelfTest_<>c.__9__30_0;
				*ppSVar3 = __this_01;
				func_0x026009b8(ppSVar3,__this_01);
			}
			pSVar4 = System_Linq_Enumerable.Select<object,_object>(source, __this_01,  Method_System_Linq_Enumerable_Select<AudioSource,_string>__);
			source_00 = System_Linq_Enumerable.ToList<object>(pSVar4, Method_System_Linq_Enumerable_ToList<string>__);
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			pSVar7 = Wardraft_Dev_AudioSelfTest_<>c.__9__30_1;
			if (pSVar7 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				pWVar8 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar7 = func_0x02600c80(System_Func<string,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar7,pWVar8, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<NoAnimalsNoTowerLoop>b__30_1__, 0x0);
				ppSVar5 = &Wardraft_Dev_AudioSelfTest_<>c.__9__30_1;
				*ppSVar5 = pSVar7;
				func_0x026009b8(ppSVar5,pSVar7);
			}
			bVar1 = System_Linq_Enumerable.Any<object>(source_00, pSVar7, Method_System_Linq_Enumerable_Any<string>__);
			handle = Wardraft_Maps_WinterAmbience_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Type_TypeInfo);
			}
			__this_00 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (__this_00 != null) {
				source_01 = System_Type.GetFields(__this_00);
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				__this_02 = Wardraft_Dev_AudioSelfTest_<>c.__9__30_2;
				if (__this_02 == null) {
					if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
					}
					pWVar8 = Wardraft_Dev_AudioSelfTest_<>c.__9;
					__this_02 =  func_0x02600c80(System_Func<FieldInfo,_string>_TypeInfo);
					System_Func<object,_object>.ctor(__this_02,pWVar8, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<NoAnimalsNoTowerLoop>b__30_2__, 0x0);
					ppSVar6 = &Wardraft_Dev_AudioSelfTest_<>c.__9__30_2;
					*ppSVar6 = __this_02;
					func_0x026009b8(ppSVar6,__this_02);
				}
				pSVar4 = System_Linq_Enumerable.Select<object,_object>(source_01, __this_02,  Method_System_Linq_Enumerable_Select<FieldInfo,_string>__);
				source_02 = System_Linq_Enumerable.ToList<object>(pSVar4, Method_System_Linq_Enumerable_ToList<string>__);
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
				}
				pSVar7 = Wardraft_Dev_AudioSelfTest_<>c.__9__30_3;
				if (pSVar7 == null) {
					if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
					}
					pWVar8 = Wardraft_Dev_AudioSelfTest_<>c.__9;
					pSVar7 = func_0x02600c80(System_Func<string,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(pSVar7,pWVar8, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<NoAnimalsNoTowerLoop>b__30_3__, 0x0);
					ppSVar5 = &Wardraft_Dev_AudioSelfTest_<>c.__9__30_3;
					*ppSVar5 = pSVar7;
					func_0x026009b8(ppSVar5,pSVar7);
				}
				bVar2 = System_Linq_Enumerable.Any<object>(source_02, pSVar7, Method_System_Linq_Enumerable_Any<string>__);
				if (source_00 != null) {
					uStack_54 = *(undefined4 *)(source_00 + 0x18);
					arg0 = func_0x02600b74(int_TypeInfo,&uStack_54);
					auStack_58[0] = !bVar2;
					arg1 = func_0x02600b74(bool_TypeInfo,auStack_58);
					uStack_64 = 0;
					arg2 = func_0x02600b74(int_TypeInfo,&uStack_64);
					line = System_String.Format("I. no crows / animal sounds and no watchtower creak / flag loop (sources {0}: none of them; fields gone {1}; such clips in the project {2})",arg0,arg1,arg2);
					if (this != null) {
						Wardraft_Dev_AudioSelfTest.Check(this,(bool)(!bVar2 & (bVar1 ^ 0xffU)),line,arg2);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OneImpactClip()
	{
		bool bVar1;
		int value;
		int iVar2;
		Il2CppObject *pIVar3;
		Wardraft_Audio_SurfaceAudio_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		System_Array_o *array;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar4;
		long lVar5;
		System_Func_AudioClip__bool__o **ppSVar6;
		System_Object_array *pSVar7;
		Il2CppObject *pIVar8;
		long lVar9;
		Il2CppObject *pIVar10;
		long lVar11;
		System_String_o *pSVar12;
		UnityEngine_Object_o *x;
		System_Collections_Generic_IEnumerable_string__o *values;
		System_String_o *pSVar13;
		Il2CppClass *pIVar14;
		System_Action_AudioSource__SoundSet__o *value_00;
		UnityEngine_Camera_o *__this_02;
		UnityEngine_Transform_o *__this_03;
		System_Func_ValueTuple_AudioClip__float___float__o **ppSVar15;
		System_Func_ValueTuple_AudioClip__float___AudioClip__o **ppSVar16;
		System_Collections_Generic_IEnumerable_TResult__o *pSVar17;
		undefined8 uVar18;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar19;
		uint uVar20;
		ulong uVar21;
		ulong uVar22;
		long lVar23;
		UnityEngine_Vector3_StaticFields *pUVar24;
		Wardraft_Dev_AudioSelfTest___c_StaticFields *pWVar25;
		UnityEngine_Object_c *pUVar26;
		uint uVar27;
		ulong uVar28;
		Wardraft_Audio_SoundSet_o *pWVar29;
		long *plVar30;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar31;
		void *pvVar32;
		System_Func_ValueTuple_AudioClip__float___float__o *pSVar33;
		System_Func_ValueTuple_AudioClip__float___AudioClip__o *pSVar34;
		System_Nullable_float__o *pSVar35;
		System_Func_AudioClip__bool__o *pSVar36;
		Wardraft_Dev_AudioSelfTest___c_o *pWVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o position;
		System_ValueTuple_object__float__o SVar42;
		int iStack_d4;
		undefined1 auStack_b0 [8];
		Il2CppObject *pIStack_a8;
		undefined4 uStack_a0;
		System_ValueTuple_object__object__o SStack_90;
		float fStack_78;
		float fStack_74;

		pIVar3 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<>c__DisplayClass31_0_TypeInfo,method);
		System_Object.ctor(pIVar3);
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Audio_SurfaceAudio.Get();
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01,Method_System_Collections_Generic_List<string>__ctor__);
		array = func_0x02600adc(Wardraft_Effects_SurfaceType___TypeInfo,6);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_5907ADC3B77EDD20447033BA9E69817154016E7CD5B50E584B5209AB510E2537);
		if (array == null) goto LAB_028da12c;
		if (0 < (int)*(ulong *)(array + 0x18)) {
			uVar28 = 0;
			uVar21 = *(ulong *)(array + 0x18) & 0xffffffff;
			do {
				if (uVar21 <= uVar28) goto LAB_028da128;
				if (__this_00 == null) goto LAB_028da12c;
				iVar2 = *(int *)(array + uVar28 * 4 + 0x20);
				pWVar4 = Wardraft_Audio_SurfaceAudio.Find(__this_00,iVar2);
				lVar5 = func_0x02600adc(System_ValueTuple<string,_SoundSet>___TypeInfo,2);
				if (pWVar4 == null) goto LAB_028da12c;
				auStack_b0[0] = false;
				auStack_b0._1_3_ = 0;
				auStack_b0._4_4_ = 0.0;
				pIStack_a8 = 0x0;
				System_ValueTuple<object,_object>.ctor(auStack_b0, "tap",pWVar4.tap, Method_System_ValueTuple<string,_SoundSet>__ctor__);
				if (lVar5 == 0) goto LAB_028da12c;
				if (*(int *)(lVar5 + 0x18) == 0) goto LAB_028da128;
				pSVar35 = (lVar5 + 0x20);
				*(Il2CppObject **)(lVar5 + 0x28) = pIStack_a8;
				pSVar35.hasValue = (bool)auStack_b0[0];
				*(undefined3 *)&pSVar35.field_0x1 = auStack_b0._1_3_;
				pSVar35.value = (float)auStack_b0._4_4_;
				func_0x026009b8(pSVar35,0);
				SStack_90.Item1 = 0x0;
				SStack_90.Item2 = 0x0;
				System_ValueTuple<object,_object>.ctor(&SStack_90,"bullet",pWVar4.impact, Method_System_ValueTuple<string,_SoundSet>__ctor__);
				if (*(uint *)(lVar5 + 0x18) < 2) goto LAB_028da128;
				*(Il2CppObject **)(lVar5 + 0x38) = SStack_90.Item2;
				*(undefined8 *)(lVar5 + 0x30) = SStack_90.Item1;
				func_0x026009b8((undefined8 *)(lVar5 + 0x30),0);
				if (0 < (int)*(ulong *)(lVar5 + 0x18)) {
					uVar21 = 0;
					uVar22 = *(ulong *)(lVar5 + 0x18) & 0xffffffff;
					plVar30 = (long *)(lVar5 + 0x28);
					do {
						if (uVar22 <= uVar21) goto LAB_028da128;
						pIVar10 = plVar30[-1];
						lVar11 = *plVar30;
						if ((lVar11 == 0) || (pSVar31 = *(System_Collections_Generic_IEnumerable_TSource__o **)(lVar11 + 0x10), pSVar31 == null)) {
							fVar38 = 0.0;
		LAB_028d8ff0:
							pSVar7 = func_0x02600adc(object___TypeInfo,5);
							auStack_b0._0_4_ = iVar2;
							pIVar8 =  func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,auStack_b0);
							if (pSVar7 == null) goto LAB_028da12c;
							if ((pIVar8 != null) && (lVar9 = func_0x02600b70(pIVar8,(((pSVar7.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028da130;
							if ((int)pSVar7.Length == 0) goto LAB_028da128;
							pSVar7[0] = pIVar8;
							func_0x026009b8(pSVar7.m_Items,pIVar8);
							if ((pIVar10 != null) && (lVar9 = func_0x02600b70(pIVar10,(((pSVar7.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028da130;
							if ((uint)pSVar7.Length < 2) goto LAB_028da128;
							pSVar7[1] = pIVar10;
							func_0x026009b8(pSVar7.m_Items + 1,pIVar10);
							SStack_90.Item1 = CONCAT44(SStack_90.Item1._4_4_,fVar38);
							pIVar10 = func_0x02600b74(int_TypeInfo,&SStack_90);
							if ((pIVar10 != null) && (lVar9 = func_0x02600b70(pIVar10,(((pSVar7.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028da130;
							if ((uint)pSVar7.Length < 3) goto LAB_028da128;
							pSVar7[2] = pIVar10;
							func_0x026009b8(pSVar7.m_Items + 2,pIVar10);
							pSVar12 = "{0} {1}: {2} clips, pitch +-{3:F2}, vol -{4:F2}";
							if (lVar11 == 0) {
								auStack_b0[0] = false;
								auStack_b0._1_3_ = 0;
								auStack_b0._4_4_ = 0.0;
							}
							else {
								auStack_b0[0] = false;
								auStack_b0._1_3_ = 0;
								auStack_b0._4_4_ = 0.0;
								System_Nullable<float>.ctor(auStack_b0,*(float *)(lVar11 + 0x24), Method_System_Nullable<float>__ctor__);
							}
							pIVar10 = func_0x02600b74(System_Nullable<float>_TypeInfo,auStack_b0);
							if ((pIVar10 != null) && (lVar9 = func_0x02600b70(pIVar10,(((pSVar7.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_028da130;
							if ((uint)pSVar7.Length < 4) goto LAB_028da128;
							pSVar7[3] = pIVar10;
							func_0x026009b8(pSVar7.m_Items + 3,pIVar10);
							if (lVar11 == 0) {
								auStack_b0[0] = false;
								auStack_b0._1_3_ = 0;
								auStack_b0._4_4_ = 0.0;
							}
							else {
								auStack_b0[0] = false;
								auStack_b0._1_3_ = 0;
								auStack_b0._4_4_ = 0.0;
								System_Nullable<float>.ctor(auStack_b0,*(float *)(lVar11 + 0x1c), Method_System_Nullable<float>__ctor__);
							}
							pIVar10 = func_0x02600b74(System_Nullable<float>_TypeInfo,auStack_b0);
							if ((pIVar10 != null) && (lVar11 = func_0x02600b70(pIVar10,(((pSVar7.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_028da130;
							if ((uint)pSVar7.Length < 5) goto LAB_028da128;
							pSVar7[4] = pIVar10;
							func_0x026009b8(pSVar7.m_Items + 4,pIVar10);
							pSVar12 = System_String.Format(pSVar12,pSVar7);
							pMVar19 = Method_System_Collections_Generic_List<string>_Add__;
							if (__this_01 == null) goto LAB_028da12c;
							pSVar7 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pSVar7 == null) goto LAB_028da12c;
							uVar20 = __this_01._size;
							if (uVar20 < (uint)pSVar7.Length) {
								__this_01._size = uVar20 + 1;
								pSVar7[(int)uVar20] = pSVar12;
								func_0x026009b8();
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(__this_01,pSVar12, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
							}
						}
						else {
							if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar36 = Wardraft_Dev_AudioSelfTest_<>c.__9__31_5;
							if (pSVar36 == null) {
								if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar37 = Wardraft_Dev_AudioSelfTest_<>c.__9;
								pSVar36 =  func_0x02600c80(System_Func<AudioClip,_bool>_TypeInfo);
								System_Func<object,_bool>.ctor(pSVar36,pWVar37, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<OneImpactClip>b__31_5__, 0x0);
								ppSVar6 = &Wardraft_Dev_AudioSelfTest_<>c.__9__31_5;
								*ppSVar6 = pSVar36;
								func_0x026009b8(ppSVar6,pSVar36);
							}
							value = System_Linq_Enumerable.Count<object>(pSVar31,pSVar36,  Method_System_Linq_Enumerable_Count<AudioClip>__);
							auStack_b0[0] = false;
							auStack_b0._1_3_ = 0;
							auStack_b0._4_4_ = 0.0;
							System_Nullable<int>.ctor(auStack_b0,value, Method_System_Nullable<int>__ctor__);
							fVar38 = (float)auStack_b0._4_4_;
							if ((float)auStack_b0._4_4_ != 1.4013e-45) goto LAB_028d8ff0;
							if (0.005 < ABS(*(float *)(lVar11 + 0x24) + -0.08)) {
								fVar38 = 1.4013e-45;
								goto LAB_028d8ff0;
							}
							fVar38 = 1.4013e-45;
							if ((*(float *)(lVar11 + 0x1c) <= 0.0) || (0.2 < *(float *)(lVar11 + 0x1c))) goto LAB_028d8ff0;
						}
						uVar21 = uVar21 + 1;
						plVar30 = plVar30 + 2;
						uVar22 = (ulong)*(uint *)(lVar5 + 0x18);
					} while ((long)uVar21 < (long)(int)*(uint *)(lVar5 + 0x18));
				}
				uVar21 = (ulong)*(uint *)(array + 0x18);
				uVar28 = uVar28 + 1;
			} while ((long)uVar28 < (long)(int)*(uint *)(array + 0x18));
		}
		x =  UnityEngine_Resources.Load<object>("ItemImpactAudio", Method_UnityEngine_Resources_Load<ItemImpactAudio>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((x == null) || (pUVar26 = x[1].klass, pUVar26 == null)) goto LAB_028da12c;
			uVar20 = *(uint *)&(pUVar26._1).namespaze;
			if ((int)uVar20 < 1) goto LAB_028d98c0;
			uVar27 = 0;
			iStack_d4 = 0;
			do {
				if (uVar20 <= uVar27) goto LAB_028da128;
				pvVar32 = (&(pUVar26._1).byval_arg.data)[(int)uVar27];
				if (pvVar32 == (void *)0x0) goto LAB_028da12c;
				lVar5 = *(long *)((long)pvVar32 + 0x18);
				if ((lVar5 != 0) && (uVar20 = *(uint *)(lVar5 + 0x18), 0 < (int)uVar20)) {
					lVar11 = 0;
					do {
						if (uVar20 <= (uint)lVar11) goto LAB_028da128;
						lVar9 = *(long *)(lVar5 + 0x20 + lVar11 * 8);
						if (lVar9 == 0) goto LAB_028da12c;
						lVar23 = *(long *)(lVar9 + 0x18);
						if (lVar23 == 0) {
		LAB_028d9474:
							fVar38 = 0.0;
						}
						else {
							if (lVar23 == 0) goto LAB_028da12c;
							pSVar31 = *(System_Collections_Generic_IEnumerable_TSource__o **)(lVar23 + 0x10);
							if (pSVar31 == null) goto LAB_028d9474;
							if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar36 = Wardraft_Dev_AudioSelfTest_<>c.__9__31_6;
							if (pSVar36 == null) {
								if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar37 = Wardraft_Dev_AudioSelfTest_<>c.__9;
								pSVar36 =  func_0x02600c80(System_Func<AudioClip,_bool>_TypeInfo);
								System_Func<object,_bool>.ctor(pSVar36,pWVar37, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<OneImpactClip>b__31_6__, 0x0);
								ppSVar6 = &Wardraft_Dev_AudioSelfTest_<>c.__9__31_6;
								*ppSVar6 = pSVar36;
								func_0x026009b8(ppSVar6,pSVar36);
							}
							iVar2 = System_Linq_Enumerable.Count<object>(pSVar31,pSVar36,  Method_System_Linq_Enumerable_Count<AudioClip>__);
							auStack_b0[0] = false;
							auStack_b0._1_3_ = 0;
							auStack_b0._4_4_ = 0.0;
							System_Nullable<int>.ctor(auStack_b0,iVar2, Method_System_Nullable<int>__ctor__);
							fVar38 = auStack_b0._4_4_;
						}
						lVar23 = *(long *)(lVar9 + 0x20);
						if (lVar23 == 0) {
		LAB_028d9574:
							fVar39 = 0.0;
						}
						else {
							if (lVar23 == 0) goto LAB_028da12c;
							pSVar31 = *(System_Collections_Generic_IEnumerable_TSource__o **)(lVar23 + 0x10);
							if (pSVar31 == null) goto LAB_028d9574;
							if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar36 = Wardraft_Dev_AudioSelfTest_<>c.__9__31_7;
							if (pSVar36 == null) {
								if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar37 = Wardraft_Dev_AudioSelfTest_<>c.__9;
								pSVar36 =  func_0x02600c80(System_Func<AudioClip,_bool>_TypeInfo);
								System_Func<object,_bool>.ctor(pSVar36,pWVar37, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<OneImpactClip>b__31_7__, 0x0);
								ppSVar6 = &Wardraft_Dev_AudioSelfTest_<>c.__9__31_7;
								*ppSVar6 = pSVar36;
								func_0x026009b8(ppSVar6,pSVar36);
							}
							iVar2 = System_Linq_Enumerable.Count<object>(pSVar31,pSVar36,  Method_System_Linq_Enumerable_Count<AudioClip>__);
							auStack_b0[0] = false;
							auStack_b0._1_3_ = 0;
							auStack_b0._4_4_ = 0.0;
							System_Nullable<int>.ctor(auStack_b0,iVar2, Method_System_Nullable<int>__ctor__);
							fVar39 = auStack_b0._4_4_;
						}
						if (*(int *)(lVar9 + 0x10) - 10U < 3) {
		LAB_028d95cc:
							if ((int)fVar38 < 1) {
								auStack_b0._0_4_ = *(undefined4 *)((long)pvVar32 + 0x10);
								pIVar10 =  func_0x02600b74(Wardraft_Audio_ItemSoundType_TypeInfo,auStack_b0);
								SStack_90.Item1 = CONCAT44(SStack_90.Item1._4_4_,*(undefined4 *)(lVar9 + 0x10));
								pIVar8 =  func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&SStack_90);
								pSVar12 = System_String.Format("item {0}/{1}: no clip",pIVar10,pIVar8);
								if (__this_01 == null) goto LAB_028da12c;
								iVar2 = __this_01._version;
								pSVar7 = __this_01._items;
		LAB_028d9834:
								pMVar19 = Method_System_Collections_Generic_List<string>_Add__;
								__this_01._version = iVar2 + 1;
								if (pSVar7 == null) goto LAB_028da12c;
								uVar20 = __this_01._size;
								if (uVar20 < (uint)pSVar7.Length) {
									__this_01._size = uVar20 + 1;
									pSVar7[(int)uVar20] = pSVar12;
									func_0x026009b8();
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(__this_01,pSVar12, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
						else {
							auStack_b0 = (undefined1  [8])Wardraft_Audio_ItemSoundType_TypeInfo;
							pIStack_a8 = 0xffffffffffffffff;
							uStack_a0 = *(undefined4 *)((long)pvVar32 + 0x10);
							pSVar12 = System_Enum.ToString(auStack_b0);
							bVar1 = System_String.op_Equality(pSVar12,"Tablet");
							if (bVar1) goto LAB_028d95cc;
							iStack_d4 = iStack_d4 + 1;
							if ((1 < (int)fVar38) || (1 < (int)fVar39)) {
		LAB_028d9698:
								pSVar7 = func_0x02600adc(object___TypeInfo,4);
								auStack_b0._0_4_ = *(undefined4 *)((long)pvVar32 + 0x10);
								pIVar10 =  func_0x02600b74(Wardraft_Audio_ItemSoundType_TypeInfo,auStack_b0);
								if (pSVar7 != null) {
									if ((pIVar10 == null) || (lVar23 = func_0x02600b70(pIVar10,(((pSVar7.obj).klass)._1).element_class), lVar23 != 0)) {
										if ((int)pSVar7.Length != 0) {
											pSVar7[0] = pIVar10;
											func_0x026009b8(pSVar7.m_Items,pIVar10);
											SStack_90.Item1 =  CONCAT44(SStack_90.Item1._4_4_,*(undefined4 *)(lVar9 + 0x10));
											pIVar10 =  func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&SStack_90);
											if ((pIVar10 == null) || (lVar9 = func_0x02600b70(pIVar10,(((pSVar7.obj).klass)._1).element_class), lVar9 != 0)) {
												if (1 < (uint)pSVar7.Length) {
													pSVar7[1] = pIVar10;
													func_0x026009b8(pSVar7.m_Items + 1,pIVar10);
													fStack_74 = fVar38;
													pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_74);
													if ((pIVar10 == null) || (lVar9 = func_0x02600b70(pIVar10,(((pSVar7.obj).klass)._1). element_class), lVar9 != 0)) {
														if (2 < (uint)pSVar7.Length) {
															pSVar7[2] = pIVar10;
															func_0x026009b8(pSVar7.m_Items + 2,pIVar10);
															fStack_78 = fVar39;
															pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_78);
															if ((pIVar10 == null) || (lVar9 = func_0x02600b70(pIVar10,(((pSVar7.obj).klass)._1). element_class), lVar9 != 0)) {
																if (3 < (uint)pSVar7.Length) {
																	pSVar7[3] = pIVar10;
																	func_0x026009b8(pSVar7.m_Items + 3,pIVar10);
																	pSVar12 = System_String.Format("item {0}/{1}: {2} + {3} clips",pSVar7);
																	if (__this_01 != null) {
																		iVar2 = __this_01._version;
																		pSVar7 = __this_01._items;
																		goto LAB_028d9834;
																	}
																	goto LAB_028da12c;
																}
																goto LAB_028da128;
															}
															goto LAB_028da130;
														}
														goto LAB_028da128;
													}
													goto LAB_028da130;
												}
												goto LAB_028da128;
											}
											goto LAB_028da130;
										}
										goto LAB_028da128;
									}
									goto LAB_028da130;
								}
								goto LAB_028da12c;
							}
							if (fVar38 == 1.4013e-45) {
								if (*(long *)(lVar9 + 0x18) == 0) goto LAB_028da12c;
								if (0.005 < ABS(*(float *)(*(long *)(lVar9 + 0x18) + 0x24) + -0.08)) goto LAB_028d9698;
							}
						}
						uVar20 = *(uint *)(lVar5 + 0x18);
						lVar11 = lVar11 + 1;
					} while ((int)lVar11 < (int)uVar20);
				}
				uVar20 = *(uint *)&(pUVar26._1).namespaze;
				uVar27 = uVar27 + 1;
			} while ((int)uVar27 < (int)uVar20);
		}
		else {
		LAB_028d98c0:
			iStack_d4 = 0;
		}
		if (__this_01 == null) goto LAB_028da12c;
		iVar2 = __this_01._size;
		auStack_b0._0_4_ = iStack_d4;
		pIVar10 = func_0x02600b74(int_TypeInfo,auStack_b0);
		SStack_90.Item1 = CONCAT44(SStack_90.Item1._4_4_,__this_01._size);
		pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_90);
		values =  System_Linq_Enumerable.Take<object>(__this_01,5, Method_System_Linq_Enumerable_Take<string>__);
		pSVar12 = System_String.Join("; ",values);
		pSVar13 = System_String.Format("J. one clip per surface: bullet impacts + hand taps (5 surfaces) and item impacts ({0} item x surface cells), +-8% pitch ({1} not: {2})",pIVar10,pIVar8,pSVar12);
		if (this == null) goto LAB_028da12c;
		Wardraft_Dev_AudioSelfTest.Check(this,0 < iStack_d4 && iVar2 == 0,pSVar13,pSVar12);
		pIVar14 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<AudioClip,_float>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<object,_float>>.ctor(pIVar14,  Method_System_Collections_Generic_List<ValueTuple<AudioClip,_float>>__ctor__);
		if (pIVar3 == null) goto LAB_028da12c;
		pIVar10 = pIVar3 + 1;
		pIVar10.klass = pIVar14;
		func_0x026009b8(pIVar10,pIVar14);
		value_00 =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo);
		pMVar19 = 0x0;
		System_Action<object,_object>.ctor(value_00,pIVar3, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c__DisplayClass31_0_<OneImpactClip>b__0__,null);
		Wardraft_Audio_SfxPool.add_Played(value_00);
		__this_02 = UnityEngine_Camera.get_main();
		if ((__this_02 == null) || (__this_03 = UnityEngine_Component.get_transform(__this_02), __this_03 == null)) goto LAB_028da12c;
		UVar41 = UnityEngine_Transform.get_position(__this_03);
		pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar38 = (pUVar24.forwardVector).x;
		fVar39 = (pUVar24.forwardVector).y;
		fVar40 = (pUVar24.forwardVector).z;
		iVar2 = 0x18;
		do {
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			position.y = UVar41.y + fVar39;
			position.x = UVar41.x + fVar38;
			position.z = UVar41.z + fVar40;
			Wardraft_Audio_SurfaceAudio.PlayTap(1,position,3.0,false);
			iVar2 = iVar2 + -1;
		} while (iVar2 != 0);
		Wardraft_Audio_SfxPool.remove_Played(value_00);
		if (((__this_00 == null) || (pWVar4 = Wardraft_Audio_SurfaceAudio.Find(__this_00,1), pWVar4 == null)) || (pIVar14 = pIVar10.klass, pIVar14 == null)) goto LAB_028da12c;
		pWVar29 = pWVar4.tap;
		fVar38 = 0.0;
		if (*(int *)&(pIVar14._1).namespaze < 1) {
			fVar39 = 0.0;
		}
		else {
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar33 = Wardraft_Dev_AudioSelfTest_<>c.__9__31_1;
			if (pSVar33 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar37 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar33 =  func_0x02600c80(System_Func<ValueTuple<AudioClip,_float>,_float>_TypeInfo);
				pMVar19 = 0x0;
				System_Func<ValueTuple<object,_float>,_float>.ctor(pSVar33,pWVar37, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<OneImpactClip>b__31_1__, 0x0);
				ppSVar15 = &Wardraft_Dev_AudioSelfTest_<>c.__9__31_1;
				*ppSVar15 = pSVar33;
				func_0x026009b8(ppSVar15,pSVar33);
			}
			fVar39 = System_Linq_Enumerable.Min<ValueTuple<object,_float>>(pIVar14, pSVar33,  Method_System_Linq_Enumerable_Min<ValueTuple<AudioClip,_float>>__);
			pIVar14 = pIVar10.klass;
			if (pIVar14 == null) goto LAB_028da12c;
		}
		if (0 < *(int *)&(pIVar14._1).namespaze) {
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar33 = Wardraft_Dev_AudioSelfTest_<>c.__9__31_2;
			if (pSVar33 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar37 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar33 =  func_0x02600c80(System_Func<ValueTuple<AudioClip,_float>,_float>_TypeInfo);
				pMVar19 = 0x0;
				System_Func<ValueTuple<object,_float>,_float>.ctor(pSVar33,pWVar37, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<OneImpactClip>b__31_2__, 0x0);
				ppSVar15 = &Wardraft_Dev_AudioSelfTest_<>c.__9__31_2;
				*ppSVar15 = pSVar33;
				func_0x026009b8(ppSVar15,pSVar33);
			}
			fVar38 = System_Linq_Enumerable.Max<ValueTuple<object,_float>>(pIVar14, pSVar33,  Method_System_Linq_Enumerable_Max<ValueTuple<AudioClip,_float>>__);
			pIVar14 = pIVar10.klass;
			if (pIVar14 == null) goto LAB_028da12c;
		}
		if (*(int *)&(pIVar14._1).namespaze < 1) {
		LAB_028d9dcc:
			bVar1 = false;
		}
		else {
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar34 = Wardraft_Dev_AudioSelfTest_<>c.__9__31_3;
			if (pSVar34 == null) {
				if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar37 = Wardraft_Dev_AudioSelfTest_<>c.__9;
				pSVar34 =  func_0x02600c80(System_Func<ValueTuple<AudioClip,_float>,_AudioClip>_TypeInfo);
				pMVar19 = 0x0;
				System_Func<ValueTuple<object,_float>,_object>.ctor(pSVar34,pWVar37, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<OneImpactClip>b__31_3__, 0x0);
				ppSVar16 = &Wardraft_Dev_AudioSelfTest_<>c.__9__31_3;
				*ppSVar16 = pSVar34;
				func_0x026009b8(ppSVar16,pSVar34);
			}
			pSVar17 = System_Linq_Enumerable.Select<ValueTuple<object,_float>,_object>(pIVar14, pSVar34,  Method_System_Linq_Enumerable_Select<ValueTuple<AudioClip,_float>,_AudioClip>__);
			pSVar31 = System_Linq_Enumerable.Distinct<object>(pSVar17, Method_System_Linq_Enumerable_Distinct<AudioClip>__);
			iVar2 = System_Linq_Enumerable.Count<object>(pSVar31, Method_System_Linq_Enumerable_Count<AudioClip>__);
			if (iVar2 != 1) goto LAB_028d9dcc;
			if (pWVar29 == null) goto LAB_028da12c;
			if (pWVar29.pitch * 0.919 <= fVar39) {
				if (fVar38 <= pWVar29.pitch * 1.081) {
					bVar1 = 0.01 < fVar38 - fVar39;
				}
				else {
					bVar1 = false;
				}
			}
			else {
				bVar1 = false;
			}
		}
		pSVar7 = func_0x02600adc(object___TypeInfo,5);
		pIVar14 = pIVar10.klass;
		if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
		}
		pSVar12 = "J. 24 concrete taps: {0} clip ({1}), pitch {2:F3}-{3:F3} (+-8% of {4:F2})";
		pSVar34 = Wardraft_Dev_AudioSelfTest_<>c.__9__31_4;
		if (pSVar34 == null) {
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			pWVar37 = Wardraft_Dev_AudioSelfTest_<>c.__9;
			pSVar34 =  func_0x02600c80(System_Func<ValueTuple<AudioClip,_float>,_AudioClip>_TypeInfo);
			pMVar19 = 0x0;
			System_Func<ValueTuple<object,_float>,_object>.ctor(pSVar34,pWVar37, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<OneImpactClip>b__31_4__, 0x0);
			pWVar25 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
			pWVar25.__9__31_4 = pSVar34;
			func_0x026009b8(&pWVar25.__9__31_4,pSVar34);
		}
		pSVar17 = System_Linq_Enumerable.Select<ValueTuple<object,_float>,_object>(pIVar14, pSVar34,  Method_System_Linq_Enumerable_Select<ValueTuple<AudioClip,_float>,_AudioClip>__);
		pSVar31 = System_Linq_Enumerable.Distinct<object>(pSVar17, Method_System_Linq_Enumerable_Distinct<AudioClip>__);
		iVar2 = System_Linq_Enumerable.Count<object>(pSVar31,Method_System_Linq_Enumerable_Count<AudioClip>__);
		auStack_b0._0_4_ = iVar2;
		pIVar3 = func_0x02600b74(int_TypeInfo,auStack_b0);
		if (pSVar7 == null) goto LAB_028da12c;
		if ((pIVar3 != null) && (lVar5 = func_0x02600b70(pIVar3,(((pSVar7.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_028da130;
		if ((int)pSVar7.Length == 0) goto LAB_028da128;
		pSVar7[0] = pIVar3;
		func_0x026009b8(pSVar7.m_Items,pIVar3);
		pIVar14 = pIVar10.klass;
		if (pIVar14 == null) goto LAB_028da12c;
		pSVar13 = "-";
		if (0 < *(int *)&(pIVar14._1).namespaze) {
			SVar42 = System_Collections_Generic_List<ValueTuple<object,_float>>.get_Item(pIVar14,0,  Method_System_Collections_Generic_List<ValueTuple<AudioClip,_float>>_get_Item__);
			if (SVar42.Item1 == null) goto LAB_028da12c;
			pSVar13 = UnityEngine_Object.get_name(SVar42.Item1);
		}
		if ((pSVar13 != null) && (lVar5 = func_0x02600b70(pSVar13,(((pSVar7.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_028da130:
			uVar18 = func_0x02600cac();
			FUN_02600b5c(uVar18,0);
		}
		if (1 < (uint)pSVar7.Length) {
			pSVar7[1] = pSVar13;
			func_0x026009b8(pSVar7.m_Items + 1,pSVar13);
			auStack_b0._0_4_ = fVar39;
			pIVar3 = func_0x02600b74(float_TypeInfo,auStack_b0);
			if ((pIVar3 != null) && (lVar5 = func_0x02600b70(pIVar3,(((pSVar7.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_028da130;
			if (2 < (uint)pSVar7.Length) {
				pSVar7[2] = pIVar3;
				func_0x026009b8(pSVar7.m_Items + 2,pIVar3);
				SStack_90.Item1 = CONCAT44(SStack_90.Item1._4_4_,fVar38);
				pIVar3 = func_0x02600b74(float_TypeInfo,&SStack_90);
				if ((pIVar3 != null) && (lVar5 = func_0x02600b70(pIVar3,(((pSVar7.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_028da130;
				if (3 < (uint)pSVar7.Length) {
					pSVar7[3] = pIVar3;
					func_0x026009b8(pSVar7.m_Items + 3,pIVar3);
					if (pWVar29 != null) {
						fStack_74 = pWVar29.pitch;
						pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_74);
						if ((pIVar3 != null) && (lVar5 = func_0x02600b70(pIVar3,(((pSVar7.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_028da130;
						if ((uint)pSVar7.Length < 5) goto LAB_028da128;
						pSVar7[4] = pIVar3;
						func_0x026009b8(pSVar7.m_Items + 4,pIVar3);
						pSVar12 = System_String.Format(pSVar12,pSVar7);
						if (this != null) {
							Wardraft_Dev_AudioSelfTest.Check(this,bVar1,pSVar12,pMVar19);
							return;
						}
					}
		LAB_028da12c:
					ThrowNullReferenceException();
				}
			}
		}
		LAB_028da128:
		ThrowIndexOutOfRangeException();
	}

	private static Nullable<SurfaceType> Expected(string part, string mat)
	{
		bool bVar1;
		System_Nullable_SurfaceType__o SVar2;
		int value;
		System_Nullable_Int32Enum__o SStack_28;
		System_Nullable_SurfaceType__o SVar3;
		System_Nullable_SurfaceType__o SVar4;

		if (mat != null) {
			bVar1 = System_String.StartsWith(mat,"Mat_Fabric");
			if (bVar1) {
				if (part == null) goto LAB_028da270;
				bVar1 = System_String.StartsWith(part,"Cross");
				if (bVar1) {
					SVar4.hasValue = false;
					SVar4._1_3_ = 0;
					SVar4.value = 0;
					return SVar4;
				}
				value = 7;
			}
			else {
				bVar1 = System_String.StartsWith(mat,"Mat_Wood");
				if ((!bVar1) && (bVar1 = System_String.StartsWith(mat,"Mat_Planks"), !bVar1)) {
					SVar3.hasValue = false;
					SVar3._1_3_ = 0;
					SVar3.value = 0;
					return SVar3;
				}
				value = 2;
			}
			SStack_28.hasValue = false;
			SStack_28._1_3_ = 0;
			SStack_28.value = 0;
			System_Nullable<Int32Enum>.ctor(&SStack_28,value,Method_System_Nullable<SurfaceType>__ctor__);
			SVar2.hasValue = SStack_28.hasValue;
			SVar2._1_3_ = SStack_28._1_3_;
			SVar2.value = SStack_28.value;
			return SVar2;
		}
		LAB_028da270:
		ThrowNullReferenceException();
	}

	private void GeneratorHumsOnGenerators(MapDefinition map, WinterAmbience amb)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		bool bVar4;
		Il2CppObject *pIVar5;
		System_Object_array *pSVar6;
		System_Func_object__bool__o *__this_00;
		System_Collections_Generic_IEnumerable_TSource__o *source;
		System_Collections_Generic_List_object__o *__this_01;
		System_Collections_Generic_List_object__o *__this_02;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Renderer_o *__this_03;
		System_String_o *pSVar8;
		UnityEngine_Transform_o *__this_04;
		long lVar9;
		Il2CppObject *pIVar10;
		Il2CppObject *pIVar11;
		System_String_o *pSVar12;
		undefined8 uVar13;
		ulong uVar14;
		void *pvVar15;
		ulong uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		ulong uVar21;
		ulong uVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		UnityEngine_Vector3_o point;
		undefined1 auStack_d8 [8];
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		UnityEngine_Bounds_o UStack_c0;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		float fStack_74;

		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		UStack_c0.m_Center.x = 0.0;
		UStack_c0.m_Center.y = 0.0;
		UStack_c0.m_Center.z = 0.0;
		UStack_c0.m_Extents.x = 0.0;
		UStack_c0.m_Extents.y = 0.0;
		UStack_c0.m_Extents.z = 0.0;
		pIVar5 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<>c__DisplayClass34_0_TypeInfo);
		System_Object.ctor(pIVar5);
		if (pIVar5 == null) goto LAB_028dab30;
		pIVar11 = pIVar5 + 1;
		pIVar11.klass = amb;
		func_0x026009b8(pIVar11,amb);
		if (map == null) goto LAB_028dab30;
		pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(map,true,  Method_UnityEngine_Component_GetComponentsInChildren<AudioSource>__);
		__this_00 =  func_0x02600c80(System_Func<AudioSource,_bool>_TypeInfo);
		System_Func<object,_bool>.ctor(__this_00,pIVar5, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c__DisplayClass34_0_<GeneratorHumsOnGenerators>b__0__,null);
		source = System_Linq_Enumerable.Where<object>(pSVar6, __this_00, Method_System_Linq_Enumerable_Where<AudioSource>__);
		__this_01 =  System_Linq_Enumerable.ToList<object>(source, Method_System_Linq_Enumerable_ToList<AudioSource>__);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02,Method_System_Collections_Generic_List<string>__ctor__);
		if (__this_01 == null) goto LAB_028dab30;
		System_Collections_Generic_List<object>.GetEnumerator(auStack_d8,__this_01,  Method_System_Collections_Generic_List<AudioSource>_GetEnumerator__);
		SStack_a0._version = (int)fStack_cc;
		SStack_a0._index = (int)fStack_d0;
		SStack_a0._list = CONCAT44(auStack_d8._4_4_,auStack_d8._0_4_);
		SStack_a0._current = CONCAT44(fStack_c4,fStack_c8);
		while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<AudioSource>_MoveNext__), pIVar5 = SStack_a0._current, bVar3) {
			pUVar7 = UnityEngine_Component.get_transform(SStack_a0._current);
			pUVar7 = UnityEngine_Transform.get_parent(pUVar7);
			UStack_c0.m_Center.x = 0.0;
			UStack_c0.m_Center.y = 0.0;
			UStack_c0.m_Center.z = 0.0;
			UStack_c0.m_Extents.x = 0.0;
			UStack_c0.m_Extents.y = 0.0;
			UStack_c0.m_Extents.z = 0.0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar3) {
				pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar7,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
				if ((int)pSVar6.Length < 1) {
					bVar3 = false;
				}
				else {
					bVar3 = false;
					uVar16 = 0;
					uVar14 = pSVar6.Length & 0xffffffff;
					do {
						__this_03 = pSVar6[uVar16];
						if (bVar3) {
							UnityEngine_Renderer.get_bounds(auStack_d8,__this_03);
							fVar27 = fStack_d0 - fStack_c4;
							fVar25 = (float)auStack_d8._0_4_ - fStack_cc;
							fVar26 = (float)auStack_d8._4_4_ - fStack_c8;
							fVar28 = UStack_c0.m_Center.x - UStack_c0.m_Extents.x;
							fVar29 = UStack_c0.m_Center.y - UStack_c0.m_Extents.y;
							UStack_c0.m_Extents.x = UStack_c0.m_Center.x + UStack_c0.m_Extents.x;
							UStack_c0.m_Extents.y = UStack_c0.m_Center.y + UStack_c0.m_Extents.y;
							fVar17 = (float)auStack_d8._0_4_ + fStack_cc;
							fVar19 = (float)auStack_d8._4_4_ + fStack_c8;
							uVar14 = CONCAT44(fVar19,fVar17);
							fVar20 = fStack_d0 + fStack_c4;
							fVar18 = UStack_c0.m_Center.z - UStack_c0.m_Extents.z;
							if (fVar27 <= UStack_c0.m_Center.z - UStack_c0.m_Extents.z) {
								fVar18 = fVar27;
							}
							uVar21 = CONCAT44(fVar26,fVar25) ^ (CONCAT44(fVar26,fVar25) ^ CONCAT44(fVar29,fVar28)) & CONCAT44(-(uint)(fVar29 < fVar26),-(uint)(fVar28 < fVar25));
							uVar22 = CONCAT44(fVar26,fVar25) ^ (CONCAT44(fVar26,fVar25) ^ CONCAT44(UStack_c0.m_Extents.y,UStack_c0.m_Extents.x)) & CONCAT44(-(uint)(fVar26 < UStack_c0.m_Extents.y), -(uint)(fVar25 < UStack_c0.m_Extents.x));
							fVar25 = UStack_c0.m_Center.z + UStack_c0.m_Extents.z;
							if (UStack_c0.m_Center.z + UStack_c0.m_Extents.z <= fVar27) {
								fVar25 = fVar27;
							}
							fVar26 = (float)uVar21;
							fVar28 = (float)(uVar21 >> 0x20);
							fVar27 = ((float)uVar22 - fVar26) * 0.5;
							fVar29 = ((float)(uVar22 >> 0x20) - fVar28) * 0.5;
							fVar25 = (fVar25 - fVar18) * 0.5;
							fVar26 = fVar26 + fVar27;
							fVar28 = fVar28 + fVar29;
							fVar23 = fVar26 - fVar27;
							fVar24 = fVar28 - fVar29;
							uVar21 = CONCAT44(fVar24,fVar23);
							fVar27 = fVar27 + fVar26;
							fVar29 = fVar29 + fVar28;
							UStack_c0.m_Center.z = (fVar18 + fVar25) - fVar25;
							fVar25 = fVar25 + fVar18 + fVar25;
							uVar21 = uVar21 ^ (uVar21 ^ uVar14) & ~CONCAT44(-(uint)(fVar24 < fVar19),-(uint)(fVar23 < fVar17));
							uVar14 = uVar14 ^ (uVar14 ^ CONCAT44(fVar29,fVar27)) & CONCAT44(-(uint)(fVar19 < fVar29),-(uint)(fVar17 < fVar27));
							if (fVar20 <= UStack_c0.m_Center.z) {
								UStack_c0.m_Center.z = fVar20;
							}
							if (fVar25 <= fVar20) {
								fVar25 = fVar20;
							}
							fVar18 = (float)uVar21;
							fVar17 = (float)(uVar21 >> 0x20);
							UStack_c0.m_Extents.x = ((float)uVar14 - fVar18) * 0.5;
							UStack_c0.m_Extents.y = ((float)(uVar14 >> 0x20) - fVar17) * 0.5;
							UStack_c0.m_Extents.z = (fVar25 - UStack_c0.m_Center.z) * 0.5;
							UStack_c0.m_Center.x = fVar18 + UStack_c0.m_Extents.x;
							UStack_c0.m_Center.y = fVar17 + UStack_c0.m_Extents.y;
							UStack_c0.m_Center.z = UStack_c0.m_Center.z + UStack_c0.m_Extents.z;
						}
						else {
							UnityEngine_Renderer.get_bounds(auStack_d8,__this_03);
							UStack_c0.m_Center.y = (float)auStack_d8._4_4_;
							UStack_c0.m_Center.x = (float)auStack_d8._0_4_;
							bVar3 = true;
							UStack_c0.m_Center.z = fStack_d0;
							UStack_c0.m_Extents.x = fStack_cc;
							UStack_c0.m_Extents.y = fStack_c8;
							UStack_c0.m_Extents.z = fStack_c4;
						}
						uVar1 = (uint)pSVar6.Length;
						uVar14 = (ulong)uVar1;
						uVar16 = uVar16 + 1;
					} while ((long)uVar16 < (long)(int)uVar1);
				}
			}
			else {
				bVar3 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar7,null);
			if (bVar4) goto LAB_028da7b0;
			pSVar8 = UnityEngine_Object.get_name(pUVar7);
			bVar4 = System_String.op_Inequality(pSVar8,"Generator");
			if (bVar4 || (bool)(bVar3 ^ 1)) goto LAB_028da7b0;
			__this_04 = UnityEngine_Component.get_transform(pIVar5);
			point = UnityEngine_Transform.get_position(__this_04);
			bVar3 = UnityEngine_Bounds.Contains(&UStack_c0,point);
			if (((!bVar3) || (fVar18 = UnityEngine_AudioSource.get_spatialBlend(pIVar5), fVar18 < 1.0)) || (fVar18 = UnityEngine_AudioSource.get_dopplerLevel(pIVar5), fVar18 != 0.0)) {
		LAB_028da7b0:
				pSVar6 = func_0x02600adc(object___TypeInfo,4);
				pSVar8 = UnityEngine_Object.get_name(pIVar5);
				pSVar6[0] = pSVar8;
				func_0x026009b8(pSVar6.m_Items,pSVar8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				pSVar12 = "{0} under {1} blend {2} doppler {3}";
				pSVar8 = "-";
				if (bVar3) {
					pSVar8 = UnityEngine_Object.get_name(pUVar7);
				}
				pSVar6[1] = pSVar8;
				func_0x026009b8(pSVar6.m_Items + 1,pSVar8);
				auStack_d8._0_4_ = UnityEngine_AudioSource.get_spatialBlend(pIVar5);
				pIVar10 = func_0x02600b74(float_TypeInfo,auStack_d8);
				pSVar6[2] = pIVar10;
				func_0x026009b8(pSVar6.m_Items + 2,pIVar10);
				fStack_74 = UnityEngine_AudioSource.get_dopplerLevel(pIVar5);
				pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_74);
				pSVar6[3] = pIVar5;
				func_0x026009b8(pSVar6.m_Items + 3,pIVar5);
				pSVar8 = System_String.Format(pSVar12,pSVar6);
				pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar6 = __this_02._items;
				__this_02._version = __this_02._version + 1;
				uVar1 = __this_02._size;
				if (uVar1 < (uint)pSVar6.Length) {
					__this_02._size = uVar1 + 1;
					pSVar6[(int)uVar1] = pSVar8;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_02,pSVar8, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<AudioSource>_Dispose__);
		fVar18 = (float)__this_01._size;
		if ((int)fVar18 < 1) {
		LAB_028da9e8:
			bVar3 = false;
		}
		else {
			if (__this_02 == null) goto LAB_028dab30;
			if (__this_02._size != 0) goto LAB_028da9e8;
			if ((pIVar11.klass == null) || (pvVar15 = (pIVar11.klass._1).generic_class, pvVar15 == (void *)0x0)) goto LAB_028dab30;
			bVar3 = *(float *)((long)pvVar15 + 0x18) == fVar18;
		}
		auStack_d8._0_4_ = fVar18;
		pIVar5 = func_0x02600b74(int_TypeInfo,auStack_d8);
		if (__this_02 != null) {
			fStack_74 = (float)__this_02._size;
			pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_74);
			pSVar8 = System_String.Join("; ", __this_02);
			pSVar12 = System_String.Format("M. generator hums: {0}, each ON a visible generator (child, inside it), 3D, no doppler ({1} not: {2})",pIVar5,pIVar11,pSVar8);
			if (this != null) {
				Wardraft_Dev_AudioSelfTest.Check(this,bVar3,pSVar12,pSVar8);
				return;
			}
		}
		LAB_028dab30:
		ThrowNullReferenceException();
	}

	private static float LeadMs(AudioClip c)
	{
		float *pfVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		System_Single_array *data;
		MethodInfo *extraout_x1;
		ulong uVar6;
		ulong uVar7;
		ulong uVar8;
		float fVar9;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(c,null);
		if (!bVar2) {
			if (c == null) {
		LAB_028dae2c:
				ThrowNullReferenceException();
			}
			iVar3 = UnityEngine_AudioClip.get_loadState(c);
			if (iVar3 != 2) {
				UnityEngine_AudioClip.LoadAudioData(c);
			}
			iVar3 = UnityEngine_AudioClip.get_samples(c);
			iVar4 = UnityEngine_AudioClip.get_channels(c);
			data = func_0x02600adc(float___TypeInfo,iVar4 * iVar3);
			bVar2 = UnityEngine_AudioClip.GetData(c,data,0);
			if (bVar2) {
				if (data == null) goto LAB_028dae2c;
				uVar7 = data.Length;
				uVar6 = uVar7 & 0xffffffff;
				if ((long)(uVar7 << 0x20) < 1) {
					fVar9 = 0.0;
				}
				else {
					uVar8 = 0;
					fVar9 = 0.0;
					do {
						if (uVar6 <= uVar8) goto LAB_028dae28;
						pfVar1 = data.m_Items + uVar8;
						uVar8 = uVar8 + 1;
						if (fVar9 <= ABS(*pfVar1)) {
							fVar9 = ABS(*pfVar1);
						}
					} while ((long)(int)uVar7 != uVar8);
					fVar9 = fVar9 * 0.05;
				}
				if (0 < (int)uVar7) {
					uVar7 = 0;
					do {
						if (uVar6 == uVar7) {
		LAB_028dae28:
							ThrowIndexOutOfRangeException();
						}
						if (fVar9 < ABS(data[uVar7])) {
							iVar4 = UnityEngine_AudioClip.get_channels(c);
							iVar5 = UnityEngine_AudioClip.get_frequency(c);
							iVar3 = 0;
							if (iVar4 != 0) {
								iVar3 = (int)uVar7 / iVar4;
							}
							return ((float)iVar3 * 1000.0) / (float)iVar5;
						}
						uVar7 = uVar7 + 1;
					} while (uVar6 != uVar7);
				}
			}
		}
		return -1.0;
	}

	private static float AttackMs(AudioClip c)
	{
		long lVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		Il2CppObject *this;
		System_Single_array *data;
		System_Collections_Generic_List_float__o *__this_00;
		System_Predicate_float__o *__this_01;
		MethodInfo *extraout_x1;
		uint uVar9;
		System_Single_array *pSVar10;
		ulong uVar11;
		uint uVar12;
		uint uVar13;
		float fVar14;

		this =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<>c__DisplayClass37_0_TypeInfo,method);
		System_Object.ctor(this);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(c,null);
		if (bVar5) {
			return -1.0;
		}
		if (c != null) {
			iVar6 = UnityEngine_AudioClip.get_loadState(c);
			if (iVar6 != 2) {
				UnityEngine_AudioClip.LoadAudioData(c);
			}
			iVar6 = UnityEngine_AudioClip.get_samples(c);
			iVar7 = UnityEngine_AudioClip.get_channels(c);
			data = func_0x02600adc(float___TypeInfo,iVar7 * iVar6);
			bVar5 = UnityEngine_AudioClip.GetData(c,data,0);
			if (!bVar5) {
				return -1.0;
			}
			iVar6 = UnityEngine_AudioClip.get_frequency(c);
			uVar3 = iVar6 / 1000;
			if ((int)uVar3 < 2) {
				uVar3 = 1;
			}
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
			System_Collections_Generic_List<float>.ctor(__this_00,Method_System_Collections_Generic_List<float>__ctor__);
			if (data != null) {
				uVar9 = (uint)data.Length;
				if ((int)uVar3 <= (int)uVar9) {
					uVar12 = 0;
					iVar6 = 0;
					uVar13 = uVar3;
					do {
						pMVar4 = Method_System_Collections_Generic_List<float>_Add__;
						uVar2 = uVar12;
						if (uVar12 <= uVar9) {
							uVar2 = uVar9;
						}
						fVar14 = 0.0;
						uVar11 = (ulong)uVar3;
						uVar9 = uVar12;
						do {
							lVar1 = (long)(int)uVar9;
							uVar11 = uVar11 - 1;
							uVar9 = uVar9 + 1;
							fVar14 = fVar14 + data[lVar1] * data[lVar1];
						} while (uVar11 != 0);
						if (__this_00 == null) goto LAB_028db1b0;
						pSVar10 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar10 == null) goto LAB_028db1b0;
						uVar9 = __this_00._size;
						if (uVar9 < (uint)pSVar10.Length) {
							__this_00._size = uVar9 + 1;
							pSVar10[(int)uVar9] = SQRT(fVar14 / (float)(int)uVar3);
						}
						else {
							System_Collections_Generic_List<float>.AddWithResize(__this_00,SQRT(fVar14 / (float)(int)uVar3), *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						}
						uVar9 = (uint)data.Length;
						uVar13 = uVar13 + uVar3;
						iVar6 = iVar6 - uVar3;
						uVar12 = uVar12 + uVar3;
					} while ((int)uVar13 <= (int)uVar9);
				}
				if (__this_00 != null) {
					if (__this_00._size == 0) {
						return -1.0;
					}
					fVar14 = System_Linq_Enumerable.Max(__this_00);
					if (this != null) {
						*(float *)&this[1].klass = fVar14;
						iVar6 = System_Collections_Generic_List<float>.IndexOf(__this_00,fVar14,  Method_System_Collections_Generic_List<float>_IndexOf__);
						__this_01 = func_0x02600c80(System_Predicate<float>_TypeInfo);
						System_Predicate<float>.ctor(__this_01,this, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c__DisplayClass37_0_<AttackMs>b__0__, 0x0);
						iVar7 = System_Collections_Generic_List<float>.FindIndex(__this_00,__this_01,  Method_System_Collections_Generic_List<float>_FindIndex__);
						iVar8 = UnityEngine_AudioClip.get_frequency(c);
						return ((float)(int)((iVar6 - iVar7) * uVar3) * 1000.0) / (float)iVar8;
					}
				}
			}
		}
		LAB_028db1b0:
		ThrowNullReferenceException();
	}

	private void SoftImpacts(MapDefinition map)
	{
		uint uVar1;
		System_ValueTuple_object__object__o item;
		System_ValueTuple_object__object__o item_00;
		System_ValueTuple_object__object__o item_01;
		System_ValueTuple_object__object__o item_02;
		bool bVar2;
		bool bVar3;
		uint uVar4;
		int iVar5;
		int iVar6;
		Il2CppObject *pIVar7;
		Wardraft_Audio_SurfaceAudio_o *__this_00;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar8;
		System_String_o *pSVar9;
		System_String_array *pSVar10;
		long lVar11;
		System_Collections_Generic_List_object__o *pSVar12;
		System_String_o *a;
		System_String_o *pSVar13;
		Il2CppObject *pIVar14;
		Wardraft_Audio_ItemImpactAudio_o *__this_01;
		System_Array_o *pSVar15;
		Wardraft_Audio_ItemImpactAudio_ItemSounds_o *pWVar16;
		Wardraft_Audio_ItemImpactAudio_SurfaceSounds_o *pWVar17;
		System_Collections_Generic_List_T__o *__this_02;
		undefined8 uVar18;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar19;
		System_Collections_Generic_IEnumerable_string__o *pSVar20;
		Il2CppObject *arg1;
		Il2CppClass *pIVar21;
		System_Action_AudioSource__SoundSet__o *value;
		UnityEngine_Camera_o *__this_03;
		UnityEngine_Transform_o *pUVar22;
		System_Object_array *pSVar23;
		UnityEngine_Object_o *pUVar24;
		System_Func_object__bool__o *__this_04;
		System_Collections_Generic_List_TSource__o *pSVar25;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		UnityEngine_AudioClip_o *pUVar26;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *extraout_x1_22;
		MethodInfo *in_x3;
		MethodInfo *pMVar27;
		ulong uVar28;
		long lVar29;
		UnityEngine_AudioClip_array *pUVar30;
		ulong uVar31;
		System_Object_array *pSVar32;
		Wardraft_Dev_AudioSelfTest___c_StaticFields *pWVar33;
		UnityEngine_Vector3_StaticFields *pUVar34;
		ulong uVar35;
		System_Func_Collider__bool__o *pSVar36;
		Wardraft_Audio_SoundSet_o *pWVar37;
		System_Func_ValueTuple_string__SoundSet___bool__o *pSVar38;
		System_Func_AudioClip__bool__o *__this_05;
		System_Func_string__bool__o *__this_06;
		System_Func_ValueTuple_string__SoundSet___string__o *pSVar39;
		Wardraft_Dev_AudioSelfTest___c_o *pWVar40;
		System_Func_AudioClip__string__o *__this_07;
		UnityEngine_Collider_o *collider;
		float fVar41;
		float fVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		float fVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o position;
		undefined1 auVar49 [16];
		System_ValueTuple_Int32Enum__object__object__o SStack_158;
		System_ValueTuple_Int32Enum__object__object__o SStack_140;
		System_ValueTuple_Int32Enum__object__object__o SStack_128;
		System_ValueTuple_Int32Enum__object__object__o SStack_110;
		System_ValueTuple_Int32Enum__object__object__o SStack_f8;
		undefined8 uStack_e0;
		Il2CppObject *pIStack_d8;
		Il2CppObject *pIStack_d0;
		System_ValueTuple_Int32Enum__object__object__o SStack_c8;
		undefined8 uStack_b0;
		Il2CppObject *pIStack_a8;
		Il2CppObject *pIStack_a0;
		System_ValueTuple_Int32Enum__object__object__o SStack_90;
		System_Nullable_Int32Enum__o SStack_78;

		SStack_78.hasValue = false;
		SStack_78._1_3_ = 0;
		SStack_78.value = 0;
		pIVar7 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<>c__DisplayClass38_0_TypeInfo);
		System_Object.ctor(pIVar7);
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Audio_SurfaceAudio.Get();
		if ((__this_00 == null) || (pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,4), pWVar8 == null)) goto LAB_028dd7e4;
		pWVar37 = pWVar8.impact;
		pMVar27 = extraout_x1;
		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo);
			pMVar27 = extraout_x1_00;
		}
		pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
		bVar2 = System_String.op_Equality(pSVar9,"footstep_snow_002");
		if (bVar2) {
			pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,4);
			if (pWVar8 == null) goto LAB_028dd7e4;
			pWVar37 = pWVar8.tap;
			pMVar27 = extraout_x1_01;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo);
				pMVar27 = extraout_x1_02;
			}
			pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
			bVar2 = System_String.op_Equality(pSVar9,"Tap_Snow_01");
			if (!bVar2) goto LAB_028db8b0;
			pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,3);
			if (pWVar8 == null) goto LAB_028dd7e4;
			pWVar37 = pWVar8.impact;
			pMVar27 = extraout_x1_03;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo);
				pMVar27 = extraout_x1_04;
			}
			pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
			bVar2 = System_String.op_Equality(pSVar9,"Metal_Heavy_13");
			if (!bVar2) goto LAB_028db8b0;
			pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,3);
			if (pWVar8 == null) goto LAB_028dd7e4;
			pWVar37 = pWVar8.tap;
			pMVar27 = extraout_x1_05;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo);
				pMVar27 = extraout_x1_06;
			}
			pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
			bVar2 = System_String.op_Equality(pSVar9,"Tap_Metal_02");
			if (!bVar2) goto LAB_028db8b0;
			pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,5);
			if (pWVar8 == null) goto LAB_028dd7e4;
			pWVar37 = pWVar8.impact;
			pMVar27 = extraout_x1_07;
			if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo);
				pMVar27 = extraout_x1_08;
			}
			pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
			bVar2 = System_String.op_Equality(pSVar9,"Metal_Thin_12");
		}
		else {
		LAB_028db8b0:
			bVar2 = false;
		}
		pSVar10 = func_0x02600adc(string___TypeInfo,9);
		if (pSVar10 == null) goto LAB_028dd7e4;
		if ((int)pSVar10.Length == 0) goto LAB_028dd7e0;
		pSVar10[0] = "L. snow + metal impacts unchanged (snow ";
		func_0x026009b8();
		pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,4);
		if (pWVar8 == null) goto LAB_028dd7e4;
		pWVar37 = pWVar8.impact;
		pMVar27 = extraout_x1_09;
		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo);
			pMVar27 = extraout_x1_10;
		}
		pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
		if ((uint)pSVar10.Length < 2) {
		LAB_028dd7e0:
			ThrowIndexOutOfRangeException();
		}
		pSVar10[1] = pSVar9;
		func_0x026009b8(pSVar10.m_Items + 1,pSVar9);
		if ((uint)pSVar10.Length < 3) goto LAB_028dd7e0;
		pSVar10[2] = " / ";
		func_0x026009b8();
		pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,4);
		if (pWVar8 == null) goto LAB_028dd7e4;
		pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar8.tap,method_00);
		if ((uint)pSVar10.Length < 4) goto LAB_028dd7e0;
		pSVar10[3] = pSVar9;
		func_0x026009b8(pSVar10.m_Items + 3,pSVar9);
		if ((uint)pSVar10.Length < 5) goto LAB_028dd7e0;
		pSVar10[4] = ", metal ";
		func_0x026009b8();
		pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,3);
		if (pWVar8 == null) goto LAB_028dd7e4;
		pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar8.impact,method_01);
		if ((uint)pSVar10.Length < 6) goto LAB_028dd7e0;
		pSVar10[5] = pSVar9;
		func_0x026009b8(pSVar10.m_Items + 5,pSVar9);
		if ((uint)pSVar10.Length < 7) goto LAB_028dd7e0;
		pSVar10[6] = " / ";
		func_0x026009b8();
		pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,3);
		if (pWVar8 == null) goto LAB_028dd7e4;
		pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar8.tap,method_02);
		if ((uint)pSVar10.Length < 8) goto LAB_028dd7e0;
		pSVar10[7] = pSVar9;
		func_0x026009b8(pSVar10.m_Items + 7,pSVar9);
		if ((uint)pSVar10.Length < 9) goto LAB_028dd7e0;
		pSVar10[8] = ")";
		func_0x026009b8();
		pSVar9 = System_String.Concat(pSVar10);
		Wardraft_Dev_AudioSelfTest.Check(this,bVar2,pSVar9,in_x3);
		lVar11 = func_0x02600adc(System_ValueTuple<SurfaceType,_string,_string>___TypeInfo,5);
		SStack_90.Item1 = 0;
		SStack_90._4_4_ = 0;
		SStack_90.Item2 = 0x0;
		SStack_90.Item3 = 0x0;
		System_ValueTuple<Int32Enum,_object,_object>.ctor(&SStack_90,2,"Wood_HitTree", "Wood_HitTree", Method_System_ValueTuple<SurfaceType,_string,_string>__ctor__);
		if (lVar11 == 0) goto LAB_028dd7e4;
		uStack_b0 = CONCAT44(SStack_90._4_4_,SStack_90.Item1);
		pIStack_a8 = SStack_90.Item2;
		pIStack_a0 = SStack_90.Item3;
		if (*(int *)(lVar11 + 0x18) == 0) goto LAB_028dd7e0;
		*(Il2CppObject **)(lVar11 + 0x30) = SStack_90.Item3;
		*(Il2CppObject **)(lVar11 + 0x28) = SStack_90.Item2;
		*(undefined8 *)(lVar11 + 0x20) = uStack_b0;
		func_0x026009b8(lVar11 + 0x28,0);
		SStack_c8.Item1 = 0;
		SStack_c8._4_4_ = 0;
		SStack_c8.Item2 = 0x0;
		SStack_c8.Item3 = 0x0;
		System_ValueTuple<Int32Enum,_object,_object>.ctor(&SStack_c8,1,"Concrete_Soft", "Tap_Concrete_Soft", Method_System_ValueTuple<SurfaceType,_string,_string>__ctor__);
		uStack_e0 = CONCAT44(SStack_c8._4_4_,SStack_c8.Item1);
		pIStack_d0 = SStack_c8.Item3;
		pIStack_d8 = SStack_c8.Item2;
		if (*(uint *)(lVar11 + 0x18) < 2) goto LAB_028dd7e0;
		*(Il2CppObject **)(lVar11 + 0x48) = SStack_c8.Item3;
		*(Il2CppObject **)(lVar11 + 0x40) = SStack_c8.Item2;
		*(undefined8 *)(lVar11 + 0x38) = uStack_e0;
		func_0x026009b8(lVar11 + 0x40,0);
		SStack_f8.Item1 = 0;
		SStack_f8._4_4_ = 0;
		SStack_f8.Item2 = 0x0;
		SStack_f8.Item3 = 0x0;
		System_ValueTuple<Int32Enum,_object,_object>.ctor(&SStack_f8,6,"Tile_Soft", "Tap_Tile_Soft", Method_System_ValueTuple<SurfaceType,_string,_string>__ctor__);
		SStack_110.Item3 = SStack_f8.Item3;
		SStack_110.Item2 = SStack_f8.Item2;
		SStack_110.Item1 = SStack_f8.Item1;
		SStack_110._4_4_ = SStack_f8._4_4_;
		if (*(uint *)(lVar11 + 0x18) < 3) goto LAB_028dd7e0;
		*(Il2CppObject **)(lVar11 + 0x60) = SStack_f8.Item3;
		*(Il2CppObject **)(lVar11 + 0x58) = SStack_f8.Item2;
		*(undefined8 *)(lVar11 + 0x50) = SStack_f8._0_8_;
		func_0x026009b8(lVar11 + 0x58,0);
		SStack_128.Item1 = 0;
		SStack_128._4_4_ = 0;
		SStack_128.Item2 = 0x0;
		SStack_128.Item3 = 0x0;
		System_ValueTuple<Int32Enum,_object,_object>.ctor(&SStack_128,7,"Fabric_Thump", "Tap_Fabric", Method_System_ValueTuple<SurfaceType,_string,_string>__ctor__);
		SStack_140.Item3 = SStack_128.Item3;
		SStack_140.Item2 = SStack_128.Item2;
		SStack_140.Item1 = SStack_128.Item1;
		SStack_140._4_4_ = SStack_128._4_4_;
		if (*(uint *)(lVar11 + 0x18) < 4) goto LAB_028dd7e0;
		*(Il2CppObject **)(lVar11 + 0x78) = SStack_128.Item3;
		*(Il2CppObject **)(lVar11 + 0x70) = SStack_128.Item2;
		*(undefined8 *)(lVar11 + 0x68) = SStack_128._0_8_;
		func_0x026009b8(lVar11 + 0x70,0);
		SStack_158.Item1 = 0;
		SStack_158._4_4_ = 0;
		SStack_158.Item2 = 0x0;
		SStack_158.Item3 = 0x0;
		System_ValueTuple<Int32Enum,_object,_object>.ctor(&SStack_158,0,"Dirt_Soft",0x0, Method_System_ValueTuple<SurfaceType,_string,_string>__ctor__);
		if (*(uint *)(lVar11 + 0x18) < 5) goto LAB_028dd7e0;
		*(Il2CppObject **)(lVar11 + 0x90) = SStack_158.Item3;
		*(Il2CppObject **)(lVar11 + 0x88) = SStack_158.Item2;
		*(undefined8 *)(lVar11 + 0x80) = SStack_158._0_8_;
		func_0x026009b8(lVar11 + 0x88,0);
		pSVar12 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar12,Method_System_Collections_Generic_List<string>__ctor__);
		if ((int)*(ulong *)(lVar11 + 0x18) < 1) {
			iVar5 = 0;
			fVar42 = 99.0;
		}
		else {
			uVar35 = 0;
			iVar5 = 0;
			uVar28 = *(ulong *)(lVar11 + 0x18) & 0xffffffff;
			fVar42 = 99.0;
			do {
				if (uVar28 <= uVar35) goto LAB_028dd7e0;
				lVar29 = lVar11 + uVar35 * 0x18;
				fVar47 = *(float *)(lVar29 + 0x20);
				pSVar9 = *(System_String_o **)(lVar29 + 0x28);
				pSVar13 = *(System_String_o **)(lVar29 + 0x30);
				pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,(int)fVar47);
				if (pWVar8 == null) goto LAB_028dd7e4;
				if ((float)pWVar8.surface == fVar47) {
					pWVar37 = pWVar8.impact;
					pMVar27 = extraout_x1_11;
					if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar27 = extraout_x1_12;
					}
					a = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
					bVar2 = System_String.op_Equality(a,pSVar9);
					if (!bVar2) goto LAB_028dbdb0;
					if (pSVar13 == null) {
						uVar4 = 1;
					}
					else {
						pWVar37 = pWVar8.tap;
						pMVar27 = extraout_x1_13;
						if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar27 = extraout_x1_14;
						}
						pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
						bVar2 = System_String.op_Equality(pSVar9,pSVar13);
						uVar4 = (uint)bVar2;
					}
				}
				else {
		LAB_028dbdb0:
					uVar4 = 0;
				}
				lVar29 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,2);
				if ((pWVar8.impact == null) || (pUVar30 = pWVar8.impact.clips, pUVar30 == null)) goto LAB_028dd7e4;
				if ((int)pUVar30.Length == 0) goto LAB_028dd7e0;
				if (lVar29 == 0) goto LAB_028dd7e4;
				if (*(int *)(lVar29 + 0x18) == 0) goto LAB_028dd7e0;
				*(UnityEngine_AudioClip_o **)(lVar29 + 0x20) = pUVar30[0];
				func_0x026009b8();
				if (pSVar13 == null) {
					pUVar26 = 0x0;
				}
				else {
					if ((pWVar8.tap == null) || (pUVar30 = pWVar8.tap.clips, pUVar30 == null)) goto LAB_028dd7e4;
					if ((int)pUVar30.Length == 0) goto LAB_028dd7e0;
					pUVar26 = pUVar30[0];
				}
				if (*(uint *)(lVar29 + 0x18) < 2) goto LAB_028dd7e0;
				*(undefined8 *)(lVar29 + 0x28) = pUVar26;
				func_0x026009b8((undefined8 *)(lVar29 + 0x28));
				if (0 < (int)*(ulong *)(lVar29 + 0x18)) {
					uVar28 = 0;
					uVar31 = *(ulong *)(lVar29 + 0x18) & 0xffffffff;
					do {
						if (uVar31 <= uVar28) goto LAB_028dd7e0;
						pUVar26 = *(UnityEngine_AudioClip_o **)(lVar29 + 0x20 + uVar28 * 8);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar26,null);
						if ((fVar47 != 2.8026e-45) && (bVar2)) {
							pMVar27 = extraout_x1_15;
							if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar27 = extraout_x1_16;
							}
							fVar41 = Wardraft_Dev_AudioSelfTest.AttackMs(pUVar26,pMVar27);
							if (fVar41 <= fVar42) {
								fVar42 = fVar41;
							}
							if (fVar41 < 1.5) {
								uVar4 = 0;
							}
						}
						uVar31 = (ulong)*(uint *)(lVar29 + 0x18);
						uVar28 = uVar28 + 1;
					} while ((long)uVar28 < (long)(int)*(uint *)(lVar29 + 0x18));
				}
				SStack_90.Item1 = (int)fVar47;
				auVar49 = func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&SStack_90);
				pMVar27 = auVar49._8_8_;
				pWVar37 = pWVar8.impact;
				if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo);
					pMVar27 = extraout_x1_17;
				}
				pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
				pSVar13 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar8.tap,method_03);
				pSVar9 = System_String.Format("{0}: {1} / {2}",auVar49._0_8_,pSVar9, pSVar13);
				pMVar27 = Method_System_Collections_Generic_List<string>_Add__;
				if (pSVar12 == null) goto LAB_028dd7e4;
				pSVar32 = pSVar12._items;
				pSVar12._version = pSVar12._version + 1;
				if (pSVar32 == null) goto LAB_028dd7e4;
				uVar1 = pSVar12._size;
				if (uVar1 < (uint)pSVar32.Length) {
					pSVar12._size = uVar1 + 1;
					pSVar32[(int)uVar1] = pSVar9;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar12,pSVar9, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar27 + 0x20) + 0xc0) + 0x70));
				}
				uVar28 = (ulong)*(uint *)(lVar11 + 0x18);
				uVar35 = uVar35 + 1;
				iVar5 = iVar5 + uVar4;
			} while ((long)uVar35 < (long)(int)*(uint *)(lVar11 + 0x18));
		}
		SStack_90.Item1 = (int)fVar42;
		pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_90);
		pSVar9 = System_String.Join(", ", pSVar12);
		pMVar27 = 0x0;
		pSVar9 = System_String.Format("L. soft impacts (rounded attack >= 1.5 ms except the wood recording, worst {0:F1} ms): {1}",pIVar14,pSVar9);
		Wardraft_Dev_AudioSelfTest.Check(this,iVar5 == *(int *)(lVar11 + 0x18),pSVar9,pMVar27);
		__this_01 =  UnityEngine_Resources.Load<object>("ItemImpactAudio", Method_UnityEngine_Resources_Load<ItemImpactAudio>__);
		pSVar12 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar12,Method_System_Collections_Generic_List<string>__ctor__);
		pSVar15 = func_0x02600adc(Wardraft_Audio_ItemSoundType___TypeInfo,3);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar15, _Field_<PrivateImplementationDetails>_4636993D3E1DA4E9D6B8F87B79E8F7C6D018580D52661950EABC3845C5897A4D);
		if (pSVar15 == null) goto LAB_028dd7e4;
		if ((int)*(ulong *)(pSVar15 + 0x18) < 1) {
			iVar5 = 0;
		}
		else {
			iVar5 = 0;
			uVar35 = 0;
			uVar28 = *(ulong *)(pSVar15 + 0x18) & 0xffffffff;
			do {
				if (uVar28 <= uVar35) goto LAB_028dd7e0;
				if (__this_01 == null) goto LAB_028dd7e4;
				fVar42 = *(float *)(pSVar15 + uVar35 * 4 + 0x20);
				pWVar16 = Wardraft_Audio_ItemImpactAudio.Find(__this_01,(int)fVar42);
				if (pWVar16 == null) {
					pWVar17 = 0x0;
		code_r0x028dc1a8:
					bVar2 = true;
				}
				else {
					if (pWVar16 == null) goto LAB_028dd7e4;
					pWVar17 = Wardraft_Audio_ItemImpactAudio_ItemSounds.Find(pWVar16,7);
					if (pWVar17 == null) goto code_r0x028dc1a8;
					if (pWVar17.surface == 7) {
						pWVar37 = pWVar17.main;
						pMVar27 = extraout_x1_18;
						if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar27 = extraout_x1_19;
						}
						pSVar9 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
						bVar3 = System_String.op_Equality(pSVar9,"Fabric_Thump");
						bVar2 = false;
						iVar5 = iVar5 + (uint)bVar3;
					}
					else {
						bVar2 = false;
					}
				}
				SStack_90.Item1 = (int)fVar42;
				auVar49 = func_0x02600b74(Wardraft_Audio_ItemSoundType_TypeInfo,&SStack_90);
				pSVar9 = "{0} -> {1}";
				pMVar27 = auVar49._8_8_;
				pSVar13 = "-";
				if (!bVar2) {
					pWVar37 = pWVar17.main;
					if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar27 = extraout_x1_20;
					}
					pSVar13 = Wardraft_Dev_AudioSelfTest.<SoftImpacts>g__Name_38_0(pWVar37,pMVar27);
				}
				pSVar9 = System_String.Format(pSVar9,auVar49._0_8_,pSVar13);
				pMVar27 = Method_System_Collections_Generic_List<string>_Add__;
				if (pSVar12 == null) goto LAB_028dd7e4;
				pSVar32 = pSVar12._items;
				pSVar12._version = pSVar12._version + 1;
				if (pSVar32 == null) goto LAB_028dd7e4;
				uVar4 = pSVar12._size;
				if (uVar4 < (uint)pSVar32.Length) {
					pSVar12._size = uVar4 + 1;
					pSVar32[(int)uVar4] = pSVar9;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar12,pSVar9, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar27 + 0x20) + 0xc0) + 0x70));
				}
				uVar28 = (ulong)*(uint *)(pSVar15 + 0x18);
				uVar35 = uVar35 + 1;
			} while ((long)uVar35 < (long)(int)*(uint *)(pSVar15 + 0x18));
		}
		pSVar9 = System_String.Join(", ", pSVar12);
		pMVar27 = 0x0;
		pSVar9 = System_String.Concat("L. dropped / thrown items on fabric = the cushion thump (",pSVar9,")");
		Wardraft_Dev_AudioSelfTest.Check(this,iVar5 == 3,pSVar9,pMVar27);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_SoundSet>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(__this_02,  Method_System_Collections_Generic_List<ValueTuple<string,_SoundSet>>__ctor__);
		pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,2);
		if (pWVar8 == null) goto LAB_028dd7e4;
		SStack_90.Item1 = 0;
		SStack_90._4_4_ = 0;
		SStack_90.Item2 = 0x0;
		System_ValueTuple<object,_object>.ctor(&SStack_90,"hand",pWVar8.tap, Method_System_ValueTuple<string,_SoundSet>__ctor__);
		pMVar27 = Method_System_Collections_Generic_List<ValueTuple<string,_SoundSet>>_Add__;
		if (__this_02 == null) goto LAB_028dd7e4;
		item_00.Item1._4_4_ = SStack_90._4_4_;
		item_00.Item1._0_4_ = SStack_90.Item1;
		item_00.Item2 = SStack_90.Item2;
		pSVar32 = __this_02._items;
		__this_02._version = __this_02._version + 1;
		if (pSVar32 == null) goto LAB_028dd7e4;
		uVar4 = __this_02._size;
		if (uVar4 < (uint)pSVar32.Length) {
			__this_02._size = uVar4 + 1;
			pSVar32[(long)(int)uVar4 * 2] = CONCAT44(SStack_90._4_4_,SStack_90.Item1);
			pSVar32[(long)(int)uVar4 * 2 + 1] = SStack_90.Item2;
			func_0x026009b8(pSVar32.m_Items + (long)(int)uVar4 * 2,0);
		}
		else {
			System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_02,item_00, *(MethodInfo_3459F68 **)(*(long *)(*(long *)(pMVar27 + 0x20) + 0xc0) + 0x70));
		}
		pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,2);
		if (pWVar8 == null) goto LAB_028dd7e4;
		SStack_c8.Item1 = 0;
		SStack_c8._4_4_ = 0;
		SStack_c8.Item2 = 0x0;
		System_ValueTuple<object,_object>.ctor(&SStack_c8,"bullet",pWVar8.impact, Method_System_ValueTuple<string,_SoundSet>__ctor__);
		pMVar27 = Method_System_Collections_Generic_List<ValueTuple<string,_SoundSet>>_Add__;
		item.Item1._4_4_ = SStack_c8._4_4_;
		item.Item1._0_4_ = SStack_c8.Item1;
		item.Item2 = SStack_c8.Item2;
		pSVar32 = __this_02._items;
		__this_02._version = __this_02._version + 1;
		if (pSVar32 == null) goto LAB_028dd7e4;
		uVar4 = __this_02._size;
		if (uVar4 < (uint)pSVar32.Length) {
			__this_02._size = uVar4 + 1;
			pSVar32[(long)(int)uVar4 * 2] = CONCAT44(SStack_c8._4_4_,SStack_c8.Item1);
			pSVar32[(long)(int)uVar4 * 2 + 1] = SStack_c8.Item2;
			func_0x026009b8(pSVar32.m_Items + (long)(int)uVar4 * 2,0);
		}
		else {
			System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_02,item, *(MethodInfo_3459F68 **)(*(long *)(*(long *)(pMVar27 + 0x20) + 0xc0) + 0x70));
		}
		pSVar15 = func_0x02600adc(Wardraft_Audio_ItemSoundType___TypeInfo,3);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar15, _Field_<PrivateImplementationDetails>_4636993D3E1DA4E9D6B8F87B79E8F7C6D018580D52661950EABC3845C5897A4D);
		if (pSVar15 == null) goto LAB_028dd7e4;
		if (0 < (int)*(ulong *)(pSVar15 + 0x18)) {
			uVar35 = 0;
			uVar28 = *(ulong *)(pSVar15 + 0x18) & 0xffffffff;
			do {
				if (uVar28 <= uVar35) goto LAB_028dd7e0;
				if (__this_01 == null) goto LAB_028dd7e4;
				fVar42 = *(float *)(pSVar15 + uVar35 * 4 + 0x20);
				pWVar16 = Wardraft_Audio_ItemImpactAudio.Find(__this_01,(int)fVar42);
				if (pWVar16 == null) {
					pWVar17 = 0x0;
				}
				else {
					if (pWVar16 == null) goto LAB_028dd7e4;
					pWVar17 = Wardraft_Audio_ItemImpactAudio_ItemSounds.Find(pWVar16,2);
				}
				SStack_90.Item1 = (int)fVar42;
				pIVar14 = func_0x02600b74(Wardraft_Audio_ItemSoundType_TypeInfo,&SStack_90);
				pSVar9 = System_String.Format("{0}",pIVar14);
				if ((pWVar17 == null) || (pWVar17.surface != 2)) {
					pWVar37 = 0x0;
				}
				else {
					pWVar37 = pWVar17.main;
				}
				SStack_90.Item1 = 0;
				SStack_90._4_4_ = 0;
				SStack_90.Item2 = 0x0;
				System_ValueTuple<object,_object>.ctor(&SStack_90,pSVar9, pWVar37, Method_System_ValueTuple<string,_SoundSet>__ctor__);
				pMVar27 = Method_System_Collections_Generic_List<ValueTuple<string,_SoundSet>>_Add__;
				item_01.Item1._4_4_ = SStack_90._4_4_;
				item_01.Item1._0_4_ = SStack_90.Item1;
				item_01.Item2 = SStack_90.Item2;
				pSVar32 = __this_02._items;
				__this_02._version = __this_02._version + 1;
				if (pSVar32 == null) goto LAB_028dd7e4;
				uVar4 = __this_02._size;
				if (uVar4 < (uint)pSVar32.Length) {
					__this_02._size = uVar4 + 1;
					pSVar32[(long)(int)uVar4 * 2] = CONCAT44(SStack_90._4_4_,SStack_90.Item1);
					pSVar32[(long)(int)uVar4 * 2 + 1] = SStack_90.Item2;
					func_0x026009b8(pSVar32.m_Items + (long)(int)uVar4 * 2,0);
				}
				else {
					System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_02,item_01, *(MethodInfo_3459F68 **)(*(long *)(*(long *)(pMVar27 + 0x20) + 0xc0) + 0x70));
				}
				if (((pWVar17 != null) && (pWVar17.layer != null)) && (bVar2 = Wardraft_Audio_SoundSet.get_IsEmpty(pWVar17.layer), !bVar2)) {
					SStack_c8.Item1 = (int)fVar42;
					pIVar14 = func_0x02600b74(Wardraft_Audio_ItemSoundType_TypeInfo,&SStack_c8);
					pSVar9 = System_String.Format("{0} layer",pIVar14);
					SStack_90.Item1 = 0;
					SStack_90._4_4_ = 0;
					SStack_90.Item2 = 0x0;
					System_ValueTuple<object,_object>.ctor(&SStack_90,pSVar9, pWVar17.layer, Method_System_ValueTuple<string,_SoundSet>__ctor__);
					pMVar27 = Method_System_Collections_Generic_List<ValueTuple<string,_SoundSet>>_Add__;
					item_02.Item1._4_4_ = SStack_90._4_4_;
					item_02.Item1._0_4_ = SStack_90.Item1;
					item_02.Item2 = SStack_90.Item2;
					pSVar32 = __this_02._items;
					__this_02._version = __this_02._version + 1;
					if (pSVar32 == null) goto LAB_028dd7e4;
					uVar4 = __this_02._size;
					if (uVar4 < (uint)pSVar32.Length) {
						__this_02._size = uVar4 + 1;
						pSVar32[(long)(int)uVar4 * 2] = CONCAT44(SStack_90._4_4_,SStack_90.Item1);
						pSVar32[(long)(int)uVar4 * 2 + 1] = SStack_90.Item2;
						func_0x026009b8(pSVar32.m_Items + (long)(int)uVar4 * 2,0);
					}
					else {
						System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_02,item_02, *(MethodInfo_3459F68 **)(*(long *)(*(long *)(pMVar27 + 0x20) + 0xc0) + 0x70));
					}
				}
				uVar28 = (ulong)*(uint *)(pSVar15 + 0x18);
				uVar35 = uVar35 + 1;
			} while ((long)uVar35 < (long)(int)*(uint *)(pSVar15 + 0x18));
		}
		if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar38 = Wardraft_Dev_AudioSelfTest_<>c.__9__38_1;
		if (pSVar38 == null) {
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar40 = Wardraft_Dev_AudioSelfTest_<>c.__9;
			pSVar38 =  func_0x02600c80(System_Func<ValueTuple<string,_SoundSet>,_bool>_TypeInfo);
			FUN_04605dcc(pSVar38,pWVar40,Method_Wardraft_Dev_AudioSelfTest_<>c_<SoftImpacts>b__38_1__,0);
			pWVar33 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__38_1 = pSVar38;
			func_0x026009b8(&pWVar33.__9__38_1,pSVar38);
		}
		uVar18 = FUN_03182d40(__this_02,pSVar38, Method_System_Linq_Enumerable_Where<ValueTuple<string,_SoundSet>>__);
		if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
		}
		pSVar39 = Wardraft_Dev_AudioSelfTest_<>c.__9__38_2;
		if (pSVar39 == null) {
			if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
			}
			pWVar40 = Wardraft_Dev_AudioSelfTest_<>c.__9;
			pSVar39 =  func_0x02600c80(System_Func<ValueTuple<string,_SoundSet>,_string>_TypeInfo);
			FUN_04606204(pSVar39,pWVar40,Method_Wardraft_Dev_AudioSelfTest_<>c_<SoftImpacts>b__38_2__,0);
			pWVar33 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__38_2 = pSVar39;
			func_0x026009b8(&pWVar33.__9__38_2,pSVar39);
		}
		pSVar19 =  FUN_03173914(uVar18,pSVar39, Method_System_Linq_Enumerable_Select<ValueTuple<string,_SoundSet>,_string>__);
		pSVar20 =  System_Linq_Enumerable.ToList<object>(pSVar19,Method_System_Linq_Enumerable_ToList<string>__);
		pWVar8 = Wardraft_Audio_SurfaceAudio.Find(__this_00,2);
		if (((pWVar8 == null) || (pWVar8.impact == null)) || (pUVar30 = pWVar8.impact.clips, pUVar30 == null)) goto LAB_028dd7e4;
		if ((int)pUVar30.Length == 0) goto LAB_028dd7e0;
		pUVar26 = pUVar30[0];
		pMVar27 = extraout_x1_21;
		if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar27 = extraout_x1_22;
		}
		fVar42 = Wardraft_Dev_AudioSelfTest.LeadMs(pUVar26,pMVar27);
		if (pSVar20 == null) goto LAB_028dd7e4;
		fVar47 = *(float *)&pSVar20[1].klass;
		if (fVar47 == 0.0) {
			if (fVar42 < 0.0) {
				fVar47 = 0.0;
				goto code_r0x028dc860;
			}
			if (fVar42 <= 3.0) {
				if (pUVar26 == null) goto LAB_028dd7e4;
				iVar5 = UnityEngine_AudioClip.get_channels(pUVar26);
				SStack_90.Item1 = *(int *)&pSVar20[1].klass;
				bVar2 = iVar5 == 1;
			}
			else {
				SStack_90.Item1 = 0;
				bVar2 = false;
			}
		}
		else {
		code_r0x028dc860:
			bVar2 = false;
			SStack_90.Item1 = (int)fVar47;
		}
		pIVar14 = func_0x02600b74(int_TypeInfo,&SStack_90);
		pSVar9 = System_String.Join("; ",pSVar20);
		pSVar9 = System_String.Format("L. wood = {0} everywhere (hand, bullet, gun / mag / knife on wood; one clip, +-8% pitch; {1} not: {2}), ","Wood_HitTree",pIVar14, pSVar9);
		SStack_c8.Item1 = (int)fVar42;
		pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_c8);
		if (pUVar26 != null) {
			iVar5 = UnityEngine_AudioClip.get_channels(pUVar26);
			SStack_f8.Item1._0_1_ = iVar5 == 1;
			arg1 = func_0x02600b74(bool_TypeInfo,&SStack_f8);
			pMVar27 = 0x0;
			pSVar13 = System_String.Format("sound starts after {0:F1} ms, mono {1}",pIVar14,arg1);
			pSVar9 = System_String.Concat(pSVar9,pSVar13);
			if (this != null) {
				Wardraft_Dev_AudioSelfTest.Check(this,bVar2,pSVar9,pMVar27);
				pIVar21 = func_0x02600c80(System_Collections_Generic_List<AudioClip>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pIVar21, Method_System_Collections_Generic_List<AudioClip>__ctor__);
				if (pIVar7 != null) {
					pIVar14 = pIVar7 + 1;
					pIVar14.klass = pIVar21;
					func_0x026009b8(pIVar14,pIVar21);
					value =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo);
					pMVar27 = 0x0;
					System_Action<object,_object>.ctor(value,pIVar7, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c__DisplayClass38_0_<SoftImpacts>b__3__, 0x0);
					Wardraft_Audio_SfxPool.add_Played(value);
					__this_03 = UnityEngine_Camera.get_main();
					if ((__this_03 != null) && (pUVar22 = UnityEngine_Component.get_transform(__this_03), pUVar22 != null)) {
						UVar48 = UnityEngine_Transform.get_position(pUVar22);
						pUVar34 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar45 = (pUVar34.forwardVector).x;
						uVar46 = (pUVar34.forwardVector).y;
						fVar47 = (pUVar34.forwardVector).z;
						position.x = UVar48.x + (float)uVar45 + (float)uVar45;
						fVar42 = UVar48.y + (float)uVar46 + (float)uVar46;
						position.y = fVar42;
						fVar47 = UVar48.z + fVar47 + fVar47;
						if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						position.z = fVar47;
						Wardraft_Audio_SurfaceAudio.PlayImpact(7,position);
						uVar18 = NEON_fmov(0x40400000,4);
						pUVar34 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar43 = (pUVar34.rightVector).x;
						uVar44 = (pUVar34.rightVector).y;
						UVar48.x = position.x + (float)uVar43 * (float)uVar18;
						UVar48.z = fVar47 + (pUVar34.rightVector).z * 3.0;
						UVar48.y = fVar42 + (float)uVar44 * (float)((ulong)uVar18 >> 0x20);
						Wardraft_Audio_ItemImpactAudio.Play(1,7,UVar48,0.8);
						Wardraft_Audio_SfxPool.remove_Played(value);
						pIVar21 = pIVar14.klass;
						if (pIVar21 != null) {
							if (*(int *)&(pIVar21._1).namespaze < 2) {
								bVar2 = false;
							}
							else {
								if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								__this_05 = Wardraft_Dev_AudioSelfTest_<>c.__9__38_4;
								if (__this_05 == null) {
									if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar40 = Wardraft_Dev_AudioSelfTest_<>c.__9;
									__this_05 =  func_0x02600c80(System_Func<AudioClip,_bool>_TypeInfo);
									pMVar27 = 0x0;
									System_Func<object,_bool>.ctor(__this_05,pWVar40, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<SoftImpacts>b__38_4__, 0x0);
									pWVar33 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
									pWVar33.__9__38_4 = __this_05;
									func_0x026009b8(&pWVar33.__9__38_4,__this_05);
								}
								bVar2 = System_Linq_Enumerable.All<object>(pIVar21, __this_05,  Method_System_Linq_Enumerable_All<AudioClip>__);
								pIVar21 = pIVar14.klass;
							}
							if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar13 = "L. a bullet + a gun hitting fabric play: ";
							pSVar9 = ", ";
							__this_07 = Wardraft_Dev_AudioSelfTest_<>c.__9__38_5;
							if (__this_07 == null) {
								if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar40 = Wardraft_Dev_AudioSelfTest_<>c.__9;
								__this_07 =  func_0x02600c80(System_Func<AudioClip,_string>_TypeInfo);
								pMVar27 = 0x0;
								System_Func<object,_object>.ctor(__this_07,pWVar40, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<SoftImpacts>b__38_5__, 0x0);
								pWVar33 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
								pWVar33.__9__38_5 = __this_07;
								func_0x026009b8(&pWVar33.__9__38_5,__this_07);
							}
							pSVar20 =  System_Linq_Enumerable.Select<object,_object>(pIVar21, __this_07,  Method_System_Linq_Enumerable_Select<AudioClip,_string>__);
							pSVar9 = System_String.Join(pSVar9,pSVar20);
							pSVar9 = System_String.Concat(pSVar13,pSVar9);
							if (this != null) {
								Wardraft_Dev_AudioSelfTest.Check(this,bVar2,pSVar9,pMVar27);
								pSVar12 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
								System_Collections_Generic_List<object>.ctor(pSVar12, Method_System_Collections_Generic_List<string>__ctor__);
								if ((map != null) && (pSVar32 = UnityEngine_Component.GetComponentsInChildren<object>(map,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__), pSVar32 != null)) {
									if ((int)pSVar32.Length < 1) {
										fVar47 = 0.0;
										fVar42 = 0.0;
									}
									else {
										fVar47 = 0.0;
										fVar42 = 0.0;
										uVar35 = 0;
										do {
											pIVar7 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<>c__DisplayClass38_1_TypeInfo);
											System_Object.ctor(pIVar7);
											if ((uint)pSVar32.Length <= uVar35) goto LAB_028dd7e0;
											if (pIVar7 == null) goto LAB_028dd7e4;
											pIVar14 = pIVar7 + 1;
											pIVar14.klass = pSVar32[uVar35];
											func_0x026009b8(pIVar14);
											if ((pIVar14.klass == null) || (pSVar23 = UnityEngine_Component.GetComponents<object>(pIVar14.klass,  Method_UnityEngine_Component_GetComponents<Collider>__), pSVar23 == null)) goto LAB_028dd7e4;
											if (pSVar23.Length != 0) {
												if (pIVar14.klass == null) goto LAB_028dd7e4;
												pUVar24 =  UnityEngine_Renderer.get_sharedMaterial(pIVar14.klass);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												pMVar27 = 0x0;
												bVar2 = UnityEngine_Object.op_Equality(pUVar24,null);
												if (!bVar2) {
													if (pIVar14.klass == null) goto LAB_028dd7e4;
													pSVar9 = UnityEngine_Object.get_name(pIVar14.klass);
													if ((pIVar14.klass == null) || (pUVar24 =  UnityEngine_Renderer.get_sharedMaterial(pIVar14.klass), pUVar24 == null)) goto LAB_028dd7e4;
													pSVar13 = UnityEngine_Object.get_name(pUVar24);
													if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(Wardraft_Dev_AudioSelfTest_TypeInfo);
													}
													SStack_78 = (System_Nullable_Int32Enum__o) Wardraft_Dev_AudioSelfTest.Expected(pSVar9,pSVar13,pMVar27);
													if (((ulong)SStack_78 & 0xff) == 0) {
														if ((Wardraft_Dev_AudioSelfTest_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pSVar10 = Wardraft_Dev_AudioSelfTest.SoftNames;
														__this_04 =  func_0x02600c80(System_Func<string,_bool>_TypeInfo);
														System_Func<object,_bool>.ctor(__this_04,pIVar7, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c__DisplayClass38_1_<SoftImpacts>b__12__,null);
														bVar2 = System_Linq_Enumerable.Any<object>( pSVar10,__this_04,  Method_System_Linq_Enumerable_Any<string>__);
														if (bVar2) {
															System_Nullable<Int32Enum>.ctor(&SStack_78,7,  Method_System_Nullable<SurfaceType>__ctor__);
														}
														if (SStack_78.hasValue == false) goto code_r0x028dd170;
													}
													uVar4 = (uint)((ulong)SStack_78 >> 0x20 == 7 && ((ulong)SStack_78 & 0xff) != 0);
													fVar42 = (float)((int)fVar42 + (uVar4 ^ 1));
													fVar47 = (float)((int)fVar47 + uVar4);
													if (0 < (int)pSVar23.Length) {
														uVar28 = 0;
														uVar31 = pSVar23.Length & 0xffffffff;
														do {
															if (uVar31 <= uVar28) goto LAB_028dd7e0;
															collider = pSVar23[uVar28];
															iVar5 = Wardraft_Effects_ImpactSurface.Of(collider,4);
															iVar6 = System_Nullable<Int32Enum>.get_Value(&SStack_78,  Method_System_Nullable<SurfaceType>_get_Value__);
															if (iVar5 != iVar6) {
																pSVar23 = func_0x02600adc(object___TypeInfo,4);
																if ((pIVar14.klass == null) || (pUVar22 = UnityEngine_Component.get_transform(pIVar14.klass), pUVar22 == null)) goto LAB_028dd7e4;
																pUVar22 = UnityEngine_Transform.get_parent(pUVar22);
																pSVar9 = "{0}/{1} ({2}) = {3}";
																if (pUVar22 == null) {
																	if (pSVar23 == null) goto LAB_028dd7e4;
																	pSVar13 = 0x0;
																}
																else {
																	if ((pUVar22 == null) || (pSVar13 = UnityEngine_Object.get_name(pUVar22), pSVar23 == null)) goto LAB_028dd7e4;
																	if ((pSVar13 != null) && (lVar11 = func_0x02600b70(pSVar13,(((pSVar23.obj).klass)._1). element_class), lVar11 == 0)) goto code_r0x028dd7e8;
																}
																if ((int)pSVar23.Length == 0) goto LAB_028dd7e0;
																pSVar23[0] = pSVar13;
																func_0x026009b8(pSVar23.m_Items,pSVar13);
																if (pIVar14.klass == null) goto LAB_028dd7e4;
																pSVar13 = UnityEngine_Object.get_name(pIVar14.klass);
																if ((pSVar13 == null) || (lVar11 = func_0x02600b70(pSVar13,(((pSVar23.obj).klass)._1). element_class), lVar11 != 0)) {
																	if ((uint)pSVar23.Length < 2) goto LAB_028dd7e0;
																	pSVar23[1] = pSVar13;
																	func_0x026009b8(pSVar23.m_Items + 1,pSVar13);
																	if ((pIVar14.klass == null) || (pUVar24 =  UnityEngine_Renderer.get_sharedMaterial(pIVar14.klass), pUVar24 == null)) goto LAB_028dd7e4;
																	pSVar13 = UnityEngine_Object.get_name(pUVar24);
																	if ((pSVar13 == null) || (lVar11 = func_0x02600b70(pSVar13,(((pSVar23.obj).klass)._1). element_class), lVar11 != 0)) {
																		if ((uint)pSVar23.Length < 3) goto LAB_028dd7e0;
																		pSVar23[2] = pSVar13;
																		func_0x026009b8(pSVar23.m_Items + 2,pSVar13);
																		SStack_90.Item1 = Wardraft_Effects_ImpactSurface.Of(collider,4);
																		pIVar7 =  func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo, &SStack_90);
																		if ((pIVar7 == null) || (lVar11 = func_0x02600b70(pIVar7,(((pSVar23.obj).klass)._1). element_class), lVar11 != 0))
																		{
																			if ((uint)pSVar23.Length < 4) goto LAB_028dd7e0;
																			pSVar23[3] = pIVar7;
																			func_0x026009b8(pSVar23.m_Items + 3,pIVar7);
																			pSVar9 = System_String.Format(pSVar9,pSVar23);
																			pMVar27 = Method_System_Collections_Generic_List<string>_Add__;
																			if (pSVar12 == null) goto LAB_028dd7e4;
																			pSVar23 = pSVar12._items;
																			pSVar12._version = pSVar12._version + 1;
																			if (pSVar23 == null) goto LAB_028dd7e4;
																			uVar4 = pSVar12._size;
																			if (uVar4 < (uint)pSVar23.Length) {
																				pSVar12._size = uVar4 + 1;
																				pSVar23[(int)uVar4] = pSVar9;
																				func_0x026009b8();
																			}
																			else {
																				System_Collections_Generic_List<object>.AddWithResize(pSVar12,pSVar9, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar27 + 0x20) + 0xc0) + 0x70));
																			}
																			break;
																		}
																	}
																}
		code_r0x028dd7e8:
																uVar18 = func_0x02600cac();
																FUN_02600b5c(uVar18,0);
															}
															uVar4 = (uint)pSVar23.Length;
															uVar31 = (ulong)uVar4;
															uVar28 = uVar28 + 1;
														} while ((long)uVar28 < (long)(int)uVar4);
													}
												}
											}
		code_r0x028dd170:
											uVar35 = uVar35 + 1;
										} while ((long)uVar35 < (long)(int)pSVar32.Length);
									}
									pSVar32 = UnityEngine_Component.GetComponentsInChildren<object>(map,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
									if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
									}
									pSVar36 = Wardraft_Dev_AudioSelfTest_<>c.__9__38_6;
									if (pSVar36 == null) {
										if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
										}
										pWVar40 = Wardraft_Dev_AudioSelfTest_<>c.__9;
										pSVar36 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
										System_Func<object,_bool>.ctor(pSVar36,pWVar40, (longlong)Method_Wardraft_Dev_AudioSelfTest_<>c_<SoftImpacts>b__38_6__, 0x0);
										pWVar33 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
										pWVar33.__9__38_6 = pSVar36;
										func_0x026009b8(&pWVar33.__9__38_6,pSVar36);
									}
									pSVar19 = System_Linq_Enumerable.Where<object>(pSVar32, pSVar36,  Method_System_Linq_Enumerable_Where<Collider>__);
									pSVar25 = System_Linq_Enumerable.ToList<object>(pSVar19, Method_System_Linq_Enumerable_ToList<Collider>__);
									if ((int)fVar47 < 0x28) {
										bVar2 = false;
									}
									else {
										if (pSVar25 == null) goto LAB_028dd7e4;
										if (*(int *)(pSVar25 + 0x18) < 0x14) {
											bVar2 = false;
										}
										else {
											if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar36 = Wardraft_Dev_AudioSelfTest_<>c.__9__38_7;
											if (pSVar36 == null) {
												if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar40 = Wardraft_Dev_AudioSelfTest_<>c.__9;
												pSVar36 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
												System_Func<object,_bool>.ctor(pSVar36,pWVar40, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c_<SoftImpacts>b__38_7__, 0x0);
												pWVar33 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
												pWVar33.__9__38_7 = pSVar36;
												func_0x026009b8(&pWVar33.__9__38_7,pSVar36);
											}
											bVar2 = System_Linq_Enumerable.All<object>(pSVar25, pSVar36,  Method_System_Linq_Enumerable_All<Collider>__);
											if (bVar2) {
												if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												__this_06 = Wardraft_Dev_AudioSelfTest_<>c.__9__38_8;
												if (__this_06 == null) {
													if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pWVar40 = Wardraft_Dev_AudioSelfTest_<>c.__9;
													__this_06 =  func_0x02600c80(System_Func<string,_bool>_TypeInfo);
													System_Func<object,_bool>.ctor(__this_06,pWVar40, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c_<SoftImpacts>b__38_8__, 0x0);
													pWVar33 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
													pWVar33.__9__38_8 = __this_06;
													func_0x026009b8(&pWVar33.__9__38_8,__this_06);
												}
												bVar2 = System_Linq_Enumerable.Any<object>( pSVar12,__this_06,  Method_System_Linq_Enumerable_Any<string>__);
												bVar2 = !bVar2;
											}
											else {
												bVar2 = false;
											}
										}
									}
									SStack_90.Item1 = (int)fVar47;
									pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_90);
									if (pSVar25 != null) {
										SStack_c8.Item1 = *(int *)(pSVar25 + 0x18);
										pIVar14 = func_0x02600b74(int_TypeInfo,&SStack_c8);
										pMVar27 = 0x0;
										pSVar9 = System_String.Format("L. {0} soft parts (beds, mattresses, pillows, seats, canvas, cloth; {1} mattresses + pillows) resolve to Fabric",pIVar7,pIVar14);
										if (this != null) {
											Wardraft_Dev_AudioSelfTest.Check(this,bVar2,pSVar9,pMVar27);
											if ((int)fVar42 < 200) {
												bVar2 = false;
											}
											else {
												if (pSVar12 == null) goto LAB_028dd7e4;
												bVar2 = pSVar12._size == 0;
											}
											SStack_90.Item1 = (int)fVar42;
											pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_90);
											if (pSVar12 != null) {
												SStack_c8.Item1 = pSVar12._size;
												pIVar14 = func_0x02600b74(int_TypeInfo,&SStack_c8);
												pSVar20 =  System_Linq_Enumerable.Take<object>( pSVar12,5,  Method_System_Linq_Enumerable_Take<string>__);
												pSVar9 = System_String.Join("; ",pSVar20);
												pSVar13 = System_String.Format("L. {0} wood parts (towers, crates, pallets, desks, benches, wood floors...) resolve to Wood ({1} wrong: {2})",pIVar7,pIVar14, pSVar9);
												Wardraft_Dev_AudioSelfTest.Check(this,bVar2,pSVar13,pSVar9);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar32 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<Collider>__);
												if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
												}
												pSVar36 = Wardraft_Dev_AudioSelfTest_<>c.__9__38_9;
												if (pSVar36 == null) {
													if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
													}
													pWVar40 = Wardraft_Dev_AudioSelfTest_<>c.__9;
													pSVar36 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
													System_Func<object,_bool>.ctor(pSVar36,pWVar40, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c_<SoftImpacts>b__38_9__, 0x0);
													pWVar33 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
													pWVar33.__9__38_9 = pSVar36;
													func_0x026009b8(&pWVar33.__9__38_9,pSVar36);
												}
												pSVar19 = System_Linq_Enumerable.Where<object>( pSVar32,pSVar36,  Method_System_Linq_Enumerable_Where<Collider>__);
												pSVar25 = System_Linq_Enumerable.ToList<object>(pSVar19, Method_System_Linq_Enumerable_ToList<Collider>__);
												if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
												}
												pSVar36 = Wardraft_Dev_AudioSelfTest_<>c.__9__38_10;
												if (pSVar36 == null) {
													if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
													}
													pWVar40 = Wardraft_Dev_AudioSelfTest_<>c.__9;
													pSVar36 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
													System_Func<object,_bool>.ctor(pSVar36,pWVar40, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c_<SoftImpacts>b__38_10__, 0x0);
													pWVar33 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
													pWVar33.__9__38_10 = pSVar36;
													func_0x026009b8(&pWVar33.__9__38_10,pSVar36);
												}
												bVar2 = System_Linq_Enumerable.All<object>( pSVar25,pSVar36,  Method_System_Linq_Enumerable_All<Collider>__);
												if (pSVar25 != null) {
													SStack_90.Item1 = *(int *)(pSVar25 + 0x18);
													pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_90);
													if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
													}
													pSVar9 = "L. sandbags in the scenes: {0}, all Fabric ({1} not)";
													pSVar36 = Wardraft_Dev_AudioSelfTest_<>c.__9__38_11;
													if (pSVar36 == null) {
														if ((Wardraft_Dev_AudioSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(Wardraft_Dev_AudioSelfTest_<>c_TypeInfo);
														}
														pWVar40 = Wardraft_Dev_AudioSelfTest_<>c.__9;
														pSVar36 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
														System_Func<object,_bool>.ctor(pSVar36,pWVar40, (longlong) Method_Wardraft_Dev_AudioSelfTest_<>c_<SoftImpacts>b__38_11__, 0x0);
														pWVar33 = Wardraft_Dev_AudioSelfTest_<>c_TypeInfo.static_fields;
														pWVar33.__9__38_11 = pSVar36;
														func_0x026009b8(&pWVar33.__9__38_11,pSVar36);
													}
													SStack_90.Item1 = System_Linq_Enumerable.Count<object>(pSVar25,pSVar36,  Method_System_Linq_Enumerable_Count<Collider>__);
													pIVar14 = func_0x02600b74(int_TypeInfo,&SStack_90);
													pMVar27 = 0x0;
													pSVar9 = System_String.Format(pSVar9,pIVar7,pIVar14);
													Wardraft_Dev_AudioSelfTest.Check(this,bVar2,pSVar9,pMVar27);
													return;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_028dd7e4:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(AudioSelfTest.<DopplerOff>d__39))]
	private IEnumerator DopplerOff()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AudioSelfTest_<DopplerOff>d__39_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Dev_AudioSelfTest._LastReport_k__BackingField;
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

	[CompilerGenerated]
	internal static float <Openings>g__Level|29_6(out Vector3 srcPos, ref AudioSelfTest.<>c__DisplayClass29_0 )
	{
		UnityEngine_AudioSource_o *this;
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		float fVar2;
		UnityEngine_Vector3_o UVar3;

		if (((*param_2 != null) && (this = Wardraft_Maps_WinterAmbience.OpeningSource(*param_2,0), this != null)) && (__this_00 = UnityEngine_Component.get_transform(this), __this_00 != null)) {
			UVar3 = UnityEngine_Transform.get_position(__this_00);
			*param_1 = UVar3.x;
			param_1[1] = UVar3.y;
			param_1[2] = UVar3.z;
			if (*param_2 != null) {
				fVar1 = Wardraft_Maps_WinterAmbience.OpeningVolume(*param_2,0);
				if (*param_2 != null) {
					fVar2 = Wardraft_Maps_WinterAmbience.OpeningVolume(*param_2,1);
					return fVar1 + fVar2;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static string <SoftImpacts>g__Name|38_0(SoundSet s)
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		UnityEngine_AudioClip_array *pUVar3;
		UnityEngine_AudioClip_o *pUVar4;

		if (((s != null) && (pUVar3 = s.clips, pUVar3 != null)) && (pUVar3.Length != 0)) {
			if ((int)pUVar3.Length == 0) {
		LAB_028dd8bc:
				ThrowIndexOutOfRangeException();
			}
			pUVar4 = pUVar3[0];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				pUVar3 = s.clips;
				if (pUVar3 != null) {
					if ((int)pUVar3.Length == 0) goto LAB_028dd8bc;
					pUVar4 = pUVar3[0];
					if (pUVar4 != null) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pcRam0000000005e1afe8 == (code *)0x0) {
							pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
						}
						pSVar2 = (*pcRam0000000005e1afe8)(pUVar4);
						return pSVar2;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return "-";
	}
}

