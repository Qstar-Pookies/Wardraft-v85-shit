// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
public static class AudioMix // TypeDefIndex: 1912
{
	// Fields
	public const string MixerResource = "WardraftMixer";
	public static readonly string[] GroupNames; // 0x0
	private static AudioMixer mixer; // 0x8
	private static AudioMixerGroup[] groups; // 0x10
	private static bool loaded; // 0x18
	[TupleElementNames(new[] { "max", "normalized" })]
	private static readonly Dictionary<AnimationCurve, ValueTuple<float, AnimationCurve>> normalizedCache; // 0x20

	// Properties
	public static AudioMixer Mixer { get; }

	// Methods

	public static AudioMixer get_Mixer()
	{
		Wardraft_Audio_AudioMix_c *method_00;

		method_00 = Wardraft_Audio_AudioMix_TypeInfo;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.Load(method_00);
		return Wardraft_Audio_AudioMix.mixer;
	}

	private static void Load()
	{
		bool bVar1;
		UnityEngine_Audio_AudioMixer_o *pUVar2;
		UnityEngine_Audio_AudioMixerGroup_array *pUVar3;
		System_String_o *subPath;
		long lVar4;
		undefined8 uVar5;
		Wardraft_Audio_AudioMix_StaticFields *pWVar6;
		UnityEngine_Audio_AudioMixer_o **ppUVar7;
		System_String_array *pSVar8;
		UnityEngine_Audio_AudioMixerGroup_array **ppUVar9;
		UnityEngine_Object_o *x;
		long lVar10;
		ulong uVar11;
		UnityEngine_Audio_AudioMixerGroup_array *pUVar12;

		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Audio_AudioMix_TypeInfo.static_fields;
		if (pWVar6.loaded == false) {
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Audio_AudioMix_TypeInfo.static_fields;
			}
			pWVar6.loaded = true;
			pUVar2 =  UnityEngine_Resources.Load<object>("WardraftMixer", Method_UnityEngine_Resources_Load<AudioMixer>__);
			ppUVar7 = &Wardraft_Audio_AudioMix.mixer;
			*ppUVar7 = pUVar2;
			func_0x026009b8(ppUVar7,pUVar2);
			pSVar8 = Wardraft_Audio_AudioMix.GroupNames;
			if (pSVar8 == null) {
		LAB_02c792e8:
				ThrowNullReferenceException();
			}
			pUVar3 =  func_0x02600adc(UnityEngine_Audio_AudioMixerGroup_.TypeInfo,(int)pSVar8.Length);
			ppUVar9 = &Wardraft_Audio_AudioMix.groups;
			*ppUVar9 = pUVar3;
			func_0x026009b8(ppUVar9,pUVar3);
			x = Wardraft_Audio_AudioMix.mixer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				uVar11 = 0;
				while( true ) {
					if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Audio_AudioMix_TypeInfo.static_fields;
					if (pWVar6.GroupNames == null) goto LAB_02c792e8;
					if ((long)(int)pWVar6.GroupNames.Length <= (long)uVar11) {
						return;
					}
					if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar6 = Wardraft_Audio_AudioMix_TypeInfo.static_fields;
					}
					pSVar8 = pWVar6.GroupNames;
					if (pSVar8 == null) goto LAB_02c792e8;
					if ((uint)pSVar8.Length <= uVar11) break;
					pUVar2 = pWVar6.mixer;
					subPath = System_String.Concat("Master/",pSVar8[uVar11]);
					if (pUVar2 == null) goto LAB_02c792e8;
					pUVar3 = UnityEngine_Audio_AudioMixer.FindMatchingGroups(pUVar2,subPath);
					if ((pUVar3 == null) || (*(long *)(pUVar3 + 0x18) == 0)) {
						if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = Wardraft_Audio_AudioMix.GroupNames;
						if (pSVar8 == null) goto LAB_02c792e8;
						if ((uint)pSVar8.Length <= uVar11) break;
						pUVar2 = Wardraft_Audio_AudioMix.mixer;
						if (pUVar2 == null) goto LAB_02c792e8;
						pUVar3 = UnityEngine_Audio_AudioMixer.FindMatchingGroups(pUVar2,pSVar8[uVar11]);
					}
					if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar12 = Wardraft_Audio_AudioMix.groups;
					lVar10 = 0;
					if (pUVar3 != null) {
						if (*(long *)(pUVar3 + 0x18) == 0) {
							lVar10 = 0;
						}
						else {
							if ((int)*(long *)(pUVar3 + 0x18) == 0) break;
							lVar10 = *(long *)(pUVar3 + 0x20);
						}
					}
					if (pUVar12 == null) goto LAB_02c792e8;
					if ((lVar10 != 0) && (lVar4 = func_0x02600b70(lVar10,*(undefined8 *)(*(long *)pUVar12 + 0x40)), lVar4 == 0)) {
						uVar5 = func_0x02600cac();
						FUN_02600b5c(uVar5,0);
					}
					if (*(uint *)(pUVar12 + 0x18) <= (uint)uVar11) break;
					*(long *)(pUVar12 + ((long)(uVar11 << 0x20) >> 0x1d) + 0x20) = lVar10;
					func_0x026009b8(pUVar12 + ((long)(uVar11 << 0x20) >> 0x1d) + 0x20,lVar10);
					uVar11 = uVar11 + 1;
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return;
	}

	public static AudioMixerGroup Group(AudioChannel channel)
	{
		Wardraft_Audio_AudioMix_c *method_00;
		MethodInfo *extraout_x1;
		UnityEngine_Audio_AudioMixerGroup_o *pUVar1;
		UnityEngine_Audio_AudioMixerGroup_array *pUVar2;

		method_00 = Wardraft_Audio_AudioMix_TypeInfo;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Audio_AudioMix_TypeInfo,method);
		}
		Wardraft_Audio_AudioMix.Load(method_00);
		pUVar1 = 0x0;
		if (-1 < channel) {
			pUVar2 = Wardraft_Audio_AudioMix.groups;
			if (pUVar2 == null) {
				return 0x0;
			}
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pUVar2 = Wardraft_Audio_AudioMix.groups;
				if (pUVar2 == null) goto LAB_02c793cc;
			}
			if (channel < *(int *)(pUVar2 + 0x18)) {
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pUVar2 = Wardraft_Audio_AudioMix.groups;
					if (pUVar2 == null) {
		LAB_02c793cc:
						ThrowNullReferenceException();
					}
				}
				pUVar1 = *(UnityEngine_Audio_AudioMixerGroup_o **)(pUVar2 + (ulong)(uint)channel * 8 + 0x20);
			}
			else {
				pUVar1 = 0x0;
			}
		}
		return pUVar1;
	}

	public static void Route(AudioSource source, AudioChannel channel)
	{
		ushort uVar1;
		int iVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Audio_AudioMixerGroup_o *value;
		System_Collections_Generic_HashSet_AudioSource__o *pSVar5;
		VirtualInvokeData *pVVar6;
		Il2CppObject **ppIVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Il2CppClass *pIVar8;
		long lVar9;
		System_Int32_array *pSVar10;
		ulonglong uVar11;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar12;
		ulong uVar13;
		int *piVar14;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar15;
		Il2CppObject *pIVar16;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar17;
		uint uVar18;
		uint uVar19;
		int iVar20;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(source,null);
		if (bVar3) {
			return;
		}
		method_00 = extraout_x1;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		value = Wardraft_Audio_AudioMix.Group(channel,method_00);
		UnityEngine_AudioSource.set_outputAudioMixerGroup(source,value);
		UnityEngine_AudioSource.set_dopplerLevel(source,0.0);
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(source,null);
		if (!bVar3) {
			return;
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_Audio_AudioRecovery.tracked;
		lVar9 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<AudioSource>_Add__ + 0x20) + 0xc0) + 0xa8);
		if (pSVar5._buckets == null) {
			FUN_0469aa24(pSVar5,0,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x70));
		}
		iVar4 = FUN_0469ccb8(pSVar5,source, *(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0xb0));
		pSVar10 = pSVar5._buckets;
		if (pSVar10 == null) goto LAB_0469afcc;
		uVar19 = (uint)pSVar10.Length;
		iVar20 = 0;
		if (uVar19 != 0) {
			iVar20 = iVar4 / (int)uVar19;
		}
		uVar18 = iVar4 - iVar20 * uVar19;
		if (uVar18 < uVar19) {
			pSVar17 = pSVar5._slots;
			uVar19 = pSVar10[(int)uVar18] - 1;
			if (-1 < (int)uVar19) {
				if (pSVar17 == null) goto LAB_0469afcc;
				uVar11 = pSVar17.Length;
				iVar20 = 0;
				do {
					if ((uint)uVar11 <= uVar19) goto LAB_0469af8c;
					if (pSVar17[uVar19].hashCode == iVar4) {
						pSVar15 = pSVar5._comparer;
						if (pSVar15 == null) goto LAB_0469afcc;
						pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x20);
						pIVar16 = pSVar17[uVar19].value;
						if (((pIVar8._2).field_0x6d & 1) == 0) {
							pIVar8 = func_0x025e34b4(pIVar8);
						}
						pSVar12 = pSVar15.klass;
						uVar1._0_1_ = (pSVar12._2).rank;
						uVar1._1_1_ = (pSVar12._2).minimumAlignment;
						uVar13 = (ulong)uVar1;
						if (uVar13 != 0) {
							piVar14 = &((pSVar12._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == pIVar8) {
									pVVar6 = pSVar12.vtable + *piVar14;
									goto LAB_0469ae28;
								}
								uVar13 = uVar13 - 1;
								piVar14 = piVar14 + 4;
							} while (uVar13 != 0);
						}
						pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar15,pIVar8,0);
		LAB_0469ae28:
						uVar13 = (*pVVar6.methodPtr)(pSVar15,pIVar16,source,pVVar6.method);
						if ((uVar13 & 1) != 0) {
							return;
						}
						uVar11 = pSVar17.Length;
					}
					if ((int)(uint)uVar11 <= iVar20) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						this = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(this,message);
						FUN_02600b5c(this,lVar9);
					}
					if ((uint)uVar11 <= uVar19) goto LAB_0469af8c;
					uVar19 = pSVar17[uVar19].next;
					iVar20 = iVar20 + 1;
				} while (-1 < (int)uVar19);
			}
			uVar19 = pSVar5._freeList;
			if ((int)uVar19 < 0) {
				if (pSVar17 == null) goto LAB_0469afcc;
				uVar19 = pSVar5._lastIndex;
				if (uVar19 == (uint)pSVar17.Length) {
					FUN_0469aafc(pSVar5,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x1a8));
					if (pSVar5._buckets == null) goto LAB_0469afcc;
					uVar19 = pSVar5._lastIndex;
					pSVar17 = pSVar5._slots;
					iVar20 = (int)pSVar5._buckets.Length;
					pSVar5._lastIndex = uVar19 + 1;
					if (pSVar17 == null) goto LAB_0469afcc;
					iVar2 = 0;
					if (iVar20 != 0) {
						iVar2 = iVar4 / iVar20;
					}
					uVar18 = iVar4 - iVar2 * iVar20;
				}
				else {
					pSVar5._lastIndex = uVar19 + 1;
				}
			}
			else {
				if (pSVar17 == null) goto LAB_0469afcc;
				if ((uint)pSVar17.Length <= uVar19) goto LAB_0469af8c;
				pSVar5._freeList = pSVar17[uVar19].next;
			}
			if (uVar19 < (uint)pSVar17.Length) {
				ppIVar7 = &pSVar17[(int)uVar19].value;
				*ppIVar7 = source;
				pSVar17[(int)uVar19].hashCode = iVar4;
				func_0x026009b8(ppIVar7,source);
				pSVar10 = pSVar5._buckets;
				if (pSVar10 == null) {
		LAB_0469afcc:
					ThrowNullReferenceException();
				}
				if ((uVar18 < (uint)pSVar10.Length) && (uVar19 < (uint)pSVar17.Length)) {
					pSVar17[(int)uVar19].next = pSVar10[(int)uVar18] + -1;
					pSVar10[(int)uVar18] = uVar19 + 1;
					pSVar5._count = pSVar5._count + 1;
					pSVar5._version = pSVar5._version + 1;
					return;
				}
			}
		}
		LAB_0469af8c:
		ThrowIndexOutOfRangeException();
	}

	public static void ApplyRolloff(AudioSource source, AnimationCurve metersCurve)
	{
		System_ValueTuple_float__object__o value;
		undefined1 auVar1 [4];
		bool bVar2;
		int iVar3;
		int iVar4;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar5;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o *this;
		ulong uVar6;
		UnityEngine_Keyframe_o *__this_00;
		ulong uVar7;
		float item1;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Keyframe_o UStack_a0;
		UnityEngine_Keyframe_o UStack_80;
		undefined1 auStack_60 [4];
		float fStack_5c;
		UnityEngine_AnimationCurve_o *pUStack_58;

		auStack_60 = (undefined1  [4])0x0;
		fStack_5c = 0.0;
		pUStack_58 = 0x0;
		UStack_80.m_Time = 0.0;
		UStack_80.m_Value = 0.0;
		UStack_80.m_InTangent = 0.0;
		UStack_80.m_OutTangent = 0.0;
		UStack_80.m_OutWeight = 0.0;
		UStack_80.m_WeightedMode = 0;
		UStack_80.m_InWeight = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(source,null);
		if (metersCurve == null) {
			return;
		}
		if (bVar2) {
			return;
		}
		iVar3 = UnityEngine_AnimationCurve.get_length(metersCurve);
		if (iVar3 == 0) {
			return;
		}
		iVar3 = UnityEngine_AnimationCurve.get_length(metersCurve);
		UnityEngine_AnimationCurve.get_Item(&UStack_a0,metersCurve,iVar3 + -1);
		UStack_80.m_Time = UStack_a0.m_Time;
		UStack_80.m_Value = UStack_a0.m_Value;
		UStack_80.m_InWeight = UStack_a0.m_InWeight;
		UStack_80.m_OutWeight = UStack_a0.m_OutWeight;
		item1 = UnityEngine_Keyframe.get_time(&UStack_80);
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 =  Wardraft_Audio_AudioMix.normalizedCache;
		if (pSVar5 == null) goto LAB_02c79934;
		if (item1 <= 0.5) {
			item1 = 0.5;
		}
		bVar2 = System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.TryGetValue(pSVar5,metersCurve, auStack_60,  Method_System_Collections_Generic_Dictionary<AnimationCurve,_ValueTuple<float,_AnimationCurve>>_TryGetValue__);
		auVar1 = auStack_60;
		if (bVar2) {
			fVar9 = ABS((float)auVar1);
			if (fVar9 <= ABS(item1)) {
				fVar9 = ABS(item1);
			}
			fVar10 = UnityEngine_Mathf.Epsilon * 8.0;
			fVar8 = fVar9 * 1e-06;
			if (fVar9 * 1e-06 <= fVar10) {
				fVar8 = fVar10;
			}
			if (fVar8 <= ABS(item1 - (float)auVar1)) goto LAB_02c79784;
			if (pUStack_58 == null) goto LAB_02c79934;
			iVar3 = UnityEngine_AnimationCurve.get_length(pUStack_58);
			iVar4 = UnityEngine_AnimationCurve.get_length(metersCurve);
			if (iVar3 != iVar4) goto LAB_02c79784;
		}
		else {
		LAB_02c79784:
			keys = UnityEngine_AnimationCurve.get_keys(metersCurve);
			if (keys == null) goto LAB_02c79934;
			if (0 < (int)*(ulong *)(keys + 0x18)) {
				uVar7 = 0;
				uVar6 = *(ulong *)(keys + 0x18) & 0xffffffff;
				__this_00 = (keys + 0x20);
				do {
					if (uVar6 <= uVar7) {
		LAB_02c79930:
						ThrowIndexOutOfRangeException();
					}
					fVar9 = UnityEngine_Keyframe.get_time(__this_00);
					UnityEngine_Keyframe.set_time(__this_00,fVar9 / item1);
					if (*(uint *)(keys + 0x18) <= uVar7) goto LAB_02c79930;
					fVar9 = UnityEngine_Keyframe.get_inTangent(__this_00);
					UnityEngine_Keyframe.set_inTangent(__this_00,item1 * fVar9);
					if (*(uint *)(keys + 0x18) <= uVar7) goto LAB_02c79930;
					fVar9 = UnityEngine_Keyframe.get_outTangent(__this_00);
					UnityEngine_Keyframe.set_outTangent(__this_00,item1 * fVar9);
					uVar6 = (ulong)*(uint *)(keys + 0x18);
					uVar7 = uVar7 + 1;
					__this_00 = __this_00 + 1;
				} while ((long)uVar7 < (long)(int)*(uint *)(keys + 0x18));
			}
			this = func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
			UnityEngine_AnimationCurve.ctor(this,keys);
			UStack_a0.m_Time = 0.0;
			UStack_a0.m_Value = 0.0;
			UStack_a0.m_InTangent = 0.0;
			UStack_a0.m_OutTangent = 0.0;
			System_ValueTuple<float,_object>.ctor(&UStack_a0,item1,this, Method_System_ValueTuple<float,_AnimationCurve>__ctor__);
			pUStack_58 =  CONCAT44(UStack_a0.m_OutTangent,UStack_a0.m_InTangent);
			auStack_60 = UStack_a0.m_Time;
			fStack_5c = UStack_a0.m_Value;
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  Wardraft_Audio_AudioMix.normalizedCache;
			if (pSVar5 == null) goto LAB_02c79934;
			value._4_4_ = fStack_5c;
			value.Item1 = (float)auStack_60;
			value.Item2 = pUStack_58;
			System_Collections_Generic_Dictionary<object,_ValueTuple<float,_object>>.set_Item(pSVar5,metersCurve,value,  Method_System_Collections_Generic_Dictionary<AnimationCurve,_ValueTuple<float,_AnimationCurve>>_set_Item__);
		}
		if (source != null) {
			UnityEngine_AudioSource.set_spatialBlend(source,1.0);
			UnityEngine_AudioSource.set_rolloffMode(source,2);
			UnityEngine_AudioSource.set_minDistance(source,0.01);
			UnityEngine_AudioSource.set_maxDistance(source,item1);
			UnityEngine_AudioSource.SetCustomCurve(source,0,pUStack_58);
			return;
		}
		LAB_02c79934:
		ThrowNullReferenceException();
	}

	public static void ClearRolloffCache()
	{
		int length;
		System_Collections_Generic_Dictionary_AnimationCurve__ValueTuple_float__AnimationCurve___o *pSVar1;
		System_Array_o *array;

		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Audio_AudioMix.normalizedCache;
		if (pSVar1 != null) {
			length = *(int *)(pSVar1 + 0x20);
			if (0 < length) {
				array = *(System_Array_o **)(pSVar1 + 0x10);
				if (array == null) {
					ThrowNullReferenceException(0, Method_System_Collections_Generic_Dictionary<AnimationCurve,_ValueTuple<float,_AnimationCurve>>_Clear__);
				}
				System_Array.Clear(array,0,*(int *)(array + 0x18));
				*(undefined8 *)(pSVar1 + 0x20) = 0xffffffff00000000;
				*(undefined4 *)(pSVar1 + 0x28) = 0;
				System_Array.Clear(*(System_Array_o **)(pSVar1 + 0x18),0,length);
			}
			*(int *)(pSVar1 + 0x2c) = *(int *)(pSVar1 + 0x2c) + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	public static AnimationCurve Curve(Vector2[] points)
	{
		uint uVar1;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o *this;
		ulong uVar2;
		int index;
		ulong uVar3;
		UnityEngine_Keyframe_array *pUVar4;
		float *pfVar5;
		UnityEngine_Keyframe_o UStack_50;

		if (points != null) {
			keys =  func_0x02600adc(UnityEngine_Keyframe_.TypeInfo,(int)points.Length);
			if (0 < (int)points.Length) {
				uVar3 = 0;
				uVar2 = points.Length & 0xffffffff;
				pfVar5 = &points[0].y;
				pUVar4 = keys + 0x20;
				do {
					if (uVar2 <= uVar3) {
		LAB_02c79b04:
						ThrowIndexOutOfRangeException();
					}
					UStack_50.m_Time = 0.0;
					UStack_50.m_Value = 0.0;
					UStack_50.m_InTangent = 0.0;
					UStack_50.m_OutTangent = 0.0;
					UStack_50.m_OutWeight = 0.0;
					UStack_50.m_WeightedMode = 0;
					UStack_50.m_InWeight = 0.0;
					UnityEngine_Keyframe.ctor(&UStack_50,((pfVar5 + -1)).x,*pfVar5);
					if (keys == null) goto LAB_02c79b08;
					if (*(uint *)(keys + 0x18) <= uVar3) goto LAB_02c79b04;
					uVar3 = uVar3 + 1;
					pfVar5 = pfVar5 + 2;
					*(ulong *)(pUVar4 + 0x14) = CONCAT44(UStack_50.m_OutWeight,UStack_50.m_InWeight);
					*(ulong *)(pUVar4 + 0xc) = CONCAT44(UStack_50.m_WeightedMode,UStack_50.m_OutTangent);
					*(ulong *)(pUVar4 + 8) = CONCAT44(UStack_50.m_OutTangent,UStack_50.m_InTangent);
					*(undefined8 *)pUVar4 = UStack_50._0_8_;
					uVar1 = (uint)points.Length;
					uVar2 = (ulong)uVar1;
					pUVar4 = pUVar4 + 0x1c;
				} while ((long)uVar3 < (long)(int)uVar1);
			}
			this = func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
			UnityEngine_AnimationCurve.ctor(this,keys);
			if (keys != null) {
				if (0 < *(int *)(keys + 0x18)) {
					index = 0;
					do {
						if (this == null) goto LAB_02c79b08;
						UnityEngine_AnimationCurve.SmoothTangents(this,index,0.0);
						index = index + 1;
					} while (index < *(int *)(keys + 0x18));
				}
				return this;
			}
		}
		LAB_02c79b08:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		long lVar4;
		undefined8 *puVar5;

		lVar4 = func_0x02600adc(string___TypeInfo,7);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar5 = (undefined8 *)(lVar4 + 0x20);
				*puVar5 = "Guns";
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
}

