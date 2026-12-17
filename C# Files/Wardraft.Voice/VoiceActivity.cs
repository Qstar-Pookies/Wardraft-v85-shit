// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Voice
public static class VoiceActivity // TypeDefIndex: 179
{
	// Fields
	public static float LocalLevel; // 0x0
	public const float TalkingLevel = 0.012;
	private static readonly List<VoiceSpeakerSetup> speakers; // 0x8
	private static readonly float[] buffer; // 0x10

	// Methods

	internal static void Add(VoiceSpeakerSetup s)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_VoiceSpeakerSetup__o *pSVar6;
		MethodInfo *extraout_x1;
		long lVar7;
		undefined8 *puVar8;

		if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceActivity_TypeInfo,method);
		}
		this =  Wardraft_Voice_VoiceActivity.speakers;
		if (this != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(this,s,  Method_System_Collections_Generic_List<VoiceSpeakerSetup>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<VoiceSpeakerSetup>_Add__;
			pSVar6 = Wardraft_Voice_VoiceActivity.speakers;
			if (pSVar6 != null) {
				lVar7 = *(long *)(pSVar6 + 0x10);
				*(int *)(pSVar6 + 0x1c) = *(int *)(pSVar6 + 0x1c) + 1;
				if (lVar7 != 0) {
					uVar2 = *(uint *)(pSVar6 + 0x18);
					if (uVar2 < *(uint *)(lVar7 + 0x18)) {
						*(uint *)(pSVar6 + 0x18) = uVar2 + 1;
						puVar8 = (undefined8 *)(lVar7 + (long)(int)uVar2 * 8 + 0x20);
						*puVar8 = s;
					}
					else {
						uVar2 = *(uint *)(pSVar6 + 0x18);
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						lVar7 = *(long *)(pSVar6 + 0x10);
						*(uint *)(pSVar6 + 0x18) = uVar2 + 1;
						puVar8 = (undefined8 *)(lVar7 + (long)(int)uVar2 * 8 + 0x20);
						*puVar8 = s;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)puVar8 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)puVar8 >> 0xc & 0x3f);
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

	internal static void Remove(VoiceSpeakerSetup s)
	{
		int index;
		System_Collections_Generic_List_object__o *this;
		MethodInfo *extraout_x1;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceActivity_TypeInfo,method);
		}
		this =  Wardraft_Voice_VoiceActivity.speakers;
		if (this != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(this._items,s,0,this._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<VoiceSpeakerSetup>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(this,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public static float Level(int actor)
	{
		float *pfVar1;
		uint uVar2;
		ulonglong uVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Voice_VoiceSpeakerSetup_o *this;
		Wardraft_Voice_VoiceActivity_c *pWVar6;
		MethodInfo *method_00;
		System_Collections_Generic_List_object__o *__this_00;
		System_Single_array *pSVar7;
		int index;
		UnityEngine_Object_o *x;
		ulong uVar8;
		float fVar9;
		float fVar10;

		if (actor < 1) {
			return 0.0;
		}
		index = 0;
		fVar9 = 0.0;
		while( true ) {
			if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 =  Wardraft_Voice_VoiceActivity.speakers;
			if (__this_00 == null) break;
			if (__this_00._size <= index) {
				return fVar9;
			}
			if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				__this_00 =  Wardraft_Voice_VoiceActivity.speakers;
				if (__this_00 == null) break;
			}
			this =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<VoiceSpeakerSetup>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(this,null);
			if (!bVar4) {
				if (this == null) break;
				iVar5 = Wardraft_Voice_VoiceSpeakerSetup.get_Actor(this,method_00);
				if (iVar5 == actor) {
					x = this.source;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar4) {
						if (x == null) break;
						bVar4 = UnityEngine_Behaviour.get_isActiveAndEnabled(x);
						if ((bVar4) && (bVar4 = UnityEngine_AudioSource.get_isPlaying(x), bVar4)) {
							if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_AudioSource.GetOutputData(x, Wardraft_Voice_VoiceActivity.buffer,0);
							uVar8 = 0;
							fVar10 = 0.0;
							pWVar6 = Wardraft_Voice_VoiceActivity_TypeInfo;
							while( true ) {
								if ((pWVar6._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar6 = Wardraft_Voice_VoiceActivity_TypeInfo;
								}
								pSVar7 = pWVar6.static_fields.buffer;
								if (pSVar7 == null) goto LAB_029be738;
								uVar3 = pSVar7.Length;
								if ((pWVar6._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar6 = Wardraft_Voice_VoiceActivity_TypeInfo;
								}
								pSVar7 = pWVar6.static_fields.buffer;
								if (pSVar7 == null) goto LAB_029be738;
								uVar2 = (uint)pSVar7.Length;
								if ((long)(int)uVar3 <= (long)uVar8) break;
								pfVar1 = pSVar7.m_Items + uVar8;
								uVar8 = uVar8 + 1;
								fVar10 = fVar10 + *pfVar1 * *pfVar1;
							}
							fVar10 = SQRT(fVar10 / (float)(int)uVar2);
							if (fVar9 <= fVar10) {
								fVar9 = fVar10;
							}
						}
					}
				}
			}
			index = index + 1;
		}
		LAB_029be738:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_VoiceSpeakerSetup__o **ppSVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<VoiceSpeakerSetup>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<VoiceSpeakerSetup>__ctor__);
		ppSVar4 = &Wardraft_Voice_VoiceActivity.speakers;
		*ppSVar4 = this;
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

