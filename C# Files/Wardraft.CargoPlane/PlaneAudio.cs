// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public class PlaneAudio : MonoBehaviour // TypeDefIndex: 281
{
	// Fields
	public AudioClip engineLoop; // 0x20
	public AudioClip humLoop; // 0x28
	public AudioClip windLoop; // 0x30
	public Transform windAt; // 0x38
	[Range(0, 1)]
	public float engineShut; // 0x40
	[Range(0, 1)]
	public float engineOpen; // 0x44
	[Range(0, 1)]
	public float hum; // 0x48
	[Range(0, 1)]
	public float humOpen; // 0x4C
	[Range(0, 1)]
	public float windOpen; // 0x50
	[Tooltip("Engine pitch rises a touch with the ramp open (less muffled).")]
	public float enginePitchOpen; // 0x54
	[Tooltip("Engine + hum low-pass with the ramp shut (Hz); opens to 22 kHz (no filtering) with the ramp open.")]
	public float muffledCutoff; // 0x58
	[Tooltip("Head distance to the opening (m): full roar inside nearDistance, the cabin's deep end at farDistance.")]
	[Header("Ramp open: by the distance to the opening (2026-11-14 part 3)")]
	public float nearDistance; // 0x5C
	[Header("Ramp open: by the distance to the opening (2026-11-14 part 3)")]
	[Tooltip("Head distance to the opening (m): full roar inside nearDistance, the cabin's deep end at farDistance.")]
	public float farDistance; // 0x60
	[Range(0, 1)]
	[Tooltip("Low rumble at the opening (the engine drone pitched down).")]
	public float rumbleOpen; // 0x64
	[Tooltip("Wind low-pass deep in the cabin (Hz); fully open (harsh) at the opening.")]
	public float windMuffledCutoff; // 0x68
	private AudioSource engine; // 0x70
	private AudioSource cabin; // 0x78
	private AudioSource wind; // 0x80
	private AudioSource rumble; // 0x88
	private AudioLowPassFilter engineLp; // 0x90
	private AudioLowPassFilter cabinLp; // 0x98
	private AudioLowPassFilter windLp; // 0xA0
	private float proximity; // 0xA8

	// Methods

	private void OnEnable()
	{
		System_String_o *pSVar1;
		bool bVar2;
		Wardraft_CargoPlane_PlaneAudio_o *pWVar3;
		UnityEngine_AudioSource_o *pUVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_AudioLowPassFilter_o *pUVar6;
		long lVar7;
		UnityEngine_AudioClip_o *pUVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_CargoPlane_PlaneAudio_o *pWVar9;
		MethodInfo *in_x4;
		ulong uVar10;
		UnityEngine_AudioSource_o **ppUVar11;
		Wardraft_CargoPlane_SkyDive_o *pWVar12;
		UnityEngine_Object_o *pUVar13;
		UnityEngine_AudioSource_o **ppUVar14;
		UnityEngine_AudioSource_o **ppUVar15;
		ulong uVar16;
		UnityEngine_Transform_o *pUVar17;
		UnityEngine_AudioSource_o **ppUVar18;
		UnityEngine_AudioLowPassFilter_o **ppUVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;

		ppUVar11 = &this.engine;
		pUVar13 = *ppUVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar2) {
			pWVar3 =  UnityEngine_Component.get_transform(this);
			pUVar4 = Wardraft_CargoPlane_PlaneAudio.Make(pWVar3,"EngineDrone",pWVar3, this.engineLoop,0.0,in_x4);
			this.engine = pUVar4;
			func_0x026009b8(ppUVar11,pUVar4);
		}
		ppUVar14 = &this.cabin;
		pUVar13 = *ppUVar14;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar2) {
			pWVar3 =  UnityEngine_Component.get_transform(this);
			pUVar4 = Wardraft_CargoPlane_PlaneAudio.Make(pWVar3,"CabinHum",pWVar3, this.humLoop,0.0,in_x4);
			this.cabin = pUVar4;
			func_0x026009b8(ppUVar14,pUVar4);
		}
		ppUVar15 = &this.wind;
		pUVar13 = *ppUVar15;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar2) {
			pUVar17 = this.windAt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar17,null);
			pSVar1 = "WindRoar";
			pWVar3 = (ulong)bVar2;
			if (bVar2) {
				pWVar9 = this.windAt;
			}
			else {
				pWVar3 =  UnityEngine_Component.get_transform(this);
				pWVar9 = pWVar3;
			}
			pUVar4 = Wardraft_CargoPlane_PlaneAudio.Make(pWVar3,pSVar1,pWVar9,this.windLoop,0.7,in_x4);
			this.wind = pUVar4;
			func_0x026009b8(ppUVar15,pUVar4);
			pUVar13 = this.wind;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (bVar2) {
				if (*ppUVar15 == null) goto LAB_02cb9f50;
				UnityEngine_AudioSource.set_minDistance(*ppUVar15,40.0);
				if (*ppUVar15 == null) goto LAB_02cb9f50;
				UnityEngine_AudioSource.set_maxDistance(*ppUVar15,60.0);
				if ((*ppUVar15 == null) || (pUVar5 = UnityEngine_Component.get_gameObject(*ppUVar15), pUVar5 == null)) goto LAB_02cb9f50;
				pUVar6 =  UnityEngine_GameObject.AddComponent<object>(pUVar5, Method_UnityEngine_GameObject_AddComponent<AudioLowPassFilter>__);
				this.windLp = pUVar6;
				func_0x026009b8();
			}
		}
		ppUVar18 = &this.rumble;
		pUVar13 = *ppUVar18;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar2) {
			pUVar17 = this.windAt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar17,null);
			pSVar1 = "RampRumble";
			pWVar3 = (ulong)bVar2;
			if (bVar2) {
				pWVar9 = this.windAt;
			}
			else {
				pWVar3 =  UnityEngine_Component.get_transform(this);
				pWVar9 = pWVar3;
			}
			pUVar4 = Wardraft_CargoPlane_PlaneAudio.Make(pWVar3,pSVar1,pWVar9,this.engineLoop,0.7,in_x4);
			this.rumble = pUVar4;
			func_0x026009b8(ppUVar18,pUVar4);
			pUVar13 = this.rumble;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (bVar2) {
				if (*ppUVar18 == null) goto LAB_02cb9f50;
				UnityEngine_AudioSource.set_minDistance(*ppUVar18,40.0);
				if (*ppUVar18 == null) goto LAB_02cb9f50;
				UnityEngine_AudioSource.set_maxDistance(*ppUVar18,60.0);
				if (*ppUVar18 == null) goto LAB_02cb9f50;
				UnityEngine_AudioSource.set_pitch(*ppUVar18,0.55);
			}
		}
		pUVar13 = *ppUVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar2) {
			ppUVar19 = &this.engineLp;
			pUVar13 = *ppUVar19;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
			if (bVar2) {
				if ((*ppUVar11 == null) || (pUVar5 = UnityEngine_Component.get_gameObject(*ppUVar11), pUVar5 == null)) goto LAB_02cb9f50;
				pUVar6 =  UnityEngine_GameObject.AddComponent<object>(pUVar5, Method_UnityEngine_GameObject_AddComponent<AudioLowPassFilter>__);
				*ppUVar19 = pUVar6;
				func_0x026009b8(ppUVar19,pUVar6);
			}
		}
		pUVar13 = *ppUVar14;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar2) {
			ppUVar19 = &this.cabinLp;
			pUVar13 = *ppUVar19;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
			if (bVar2) {
				if ((*ppUVar14 == null) || (pUVar5 = UnityEngine_Component.get_gameObject(*ppUVar14), pUVar5 == null)) goto LAB_02cb9f50;
				pUVar6 =  UnityEngine_GameObject.AddComponent<object>(pUVar5, Method_UnityEngine_GameObject_AddComponent<AudioLowPassFilter>__);
				*ppUVar19 = pUVar6;
				func_0x026009b8(ppUVar19,pUVar6);
			}
		}
		lVar7 = func_0x02600adc(UnityEngine_AudioSource___TypeInfo,4);
		if (lVar7 == 0) {
		LAB_02cb9f50:
			ThrowNullReferenceException();
		}
		if (*(int *)(lVar7 + 0x18) == 0) {
		LAB_02cb9f4c:
			ThrowIndexOutOfRangeException();
		}
		*(undefined8 *)(lVar7 + 0x20) = *ppUVar11;
		func_0x026009b8((undefined8 *)(lVar7 + 0x20));
		if (*(uint *)(lVar7 + 0x18) < 2) goto LAB_02cb9f4c;
		*(undefined8 *)(lVar7 + 0x28) = *ppUVar14;
		func_0x026009b8((undefined8 *)(lVar7 + 0x28));
		if (*(uint *)(lVar7 + 0x18) < 3) goto LAB_02cb9f4c;
		*(undefined8 *)(lVar7 + 0x30) = *ppUVar15;
		func_0x026009b8((undefined8 *)(lVar7 + 0x30));
		if (*(uint *)(lVar7 + 0x18) < 4) goto LAB_02cb9f4c;
		*(undefined8 *)(lVar7 + 0x38) = *ppUVar18;
		func_0x026009b8((undefined8 *)(lVar7 + 0x38));
		if (0 < (int)*(ulong *)(lVar7 + 0x18)) {
			uVar16 = 0;
			uVar10 = *(ulong *)(lVar7 + 0x18) & 0xffffffff;
			do {
				if (uVar10 <= uVar16) goto LAB_02cb9f4c;
				pUVar13 = *(UnityEngine_Object_o **)(lVar7 + 0x20 + uVar16 * 8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (bVar2) {
					if (pUVar13 == null) goto LAB_02cb9f50;
					pUVar8 = UnityEngine_AudioSource.get_clip(pUVar13);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
					if (bVar2) {
						pUVar8 = UnityEngine_AudioSource.get_clip(pUVar13);
						if (pUVar8 == null) goto LAB_02cb9f50;
						fVar20 = UnityEngine_AudioClip.get_length(pUVar8);
						fVar20 = UnityEngine_Random.Range(0.0,fVar20 * 0.9);
						UnityEngine_AudioSource.set_time(pUVar13,fVar20);
						UnityEngine_AudioSource.Play(pUVar13);
					}
				}
				uVar10 = (ulong)*(uint *)(lVar7 + 0x18);
				uVar16 = uVar16 + 1;
			} while ((long)uVar16 < (long)(int)*(uint *)(lVar7 + 0x18));
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar20 = Wardraft_CargoPlane_RampDoor.get_Openness();
		fVar21 = Wardraft_CargoPlane_PlaneAudio.Proximity(this,method_00);
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar12 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar12,null);
		fVar25 = 1.0;
		if (bVar2) {
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
			if (pWVar12 == null) goto LAB_02cba5c0;
			fVar25 = 1.0;
			if (pWVar12._Active_k__BackingField != false) {
				fVar25 = 0.0;
			}
		}
		fVar23 = fVar21;
		if (1.0 < fVar21) {
			fVar23 = 1.0;
		}
		fVar20 = fVar20 * fVar20 * (3.0 - (fVar20 + fVar20));
		pUVar13 = this.engine;
		if (fVar21 < 0.0) {
			fVar23 = 0.0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar24 = fVar20 * (fVar23 * 0.45 + 0.55);
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar2) {
			fVar22 = fVar24;
			if (fVar24 < 0.0) {
				fVar22 = 0.0;
			}
			if (this.engine == null) goto LAB_02cba5c0;
			UnityEngine_AudioSource.set_volume(this.engine, fVar25 * (this.engineShut + fVar22 * (this.engineOpen - this.engineShut)));
			if (this.engine == null) goto LAB_02cba5c0;
			UnityEngine_AudioSource.set_pitch(this.engine,fVar22 * (this.enginePitchOpen + -1.0) + 1.0);
		}
		pUVar13 = this.cabin;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar2) {
			if (this.cabin == null) goto LAB_02cba5c0;
			fVar22 = fVar20;
			if (fVar20 < 0.0) {
				fVar22 = 0.0;
			}
			UnityEngine_AudioSource.set_volume(this.cabin,fVar25 * (this.hum + fVar22 * (this.humOpen - this.hum)));
		}
		fVar22 = this.muffledCutoff;
		pUVar13 = this.engineLp;
		fVar24 = fVar24 * fVar24;
		if (1.0 < fVar24) {
			fVar24 = 1.0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar22 = fVar22 + fVar24 * (22000.0 - fVar22);
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar2) {
			if (this.engineLp == null) goto LAB_02cba5c0;
			UnityEngine_AudioLowPassFilter.set_cutoffFrequency(this.engineLp,fVar22);
		}
		pUVar13 = this.cabinLp;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar2) {
			if (this.cabinLp == null) goto LAB_02cba5c0;
			UnityEngine_AudioLowPassFilter.set_cutoffFrequency(this.cabinLp,fVar22);
		}
		pUVar13 = this.wind;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar2) {
			if (this.wind == null) goto LAB_02cba5c0;
			UnityEngine_AudioSource.set_volume(this.wind,(fVar23 * 0.82 + 0.18) * fVar20 * fVar25 * this.windOpen);
		}
		pUVar13 = this.windLp;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (bVar2) {
			if (this.windLp == null) goto LAB_02cba5c0;
			fVar21 = fVar21 * fVar21;
			if (1.0 < fVar21) {
				fVar21 = 1.0;
			}
			UnityEngine_AudioLowPassFilter.set_cutoffFrequency(this.windLp, this.windMuffledCutoff + fVar21 * (22000.0 - this.windMuffledCutoff));
		}
		pUVar13 = this.rumble;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
		if (!bVar2) {
			return;
		}
		pUVar4 = this.rumble;
		if (pUVar4 != null) {
			fVar21 = this.rumbleOpen;
			if (pcRam0000000005e19760 == (code *)0x0) {
				pcRam0000000005e19760 = (code *)func_0x026009d0(&UNK_0118a17a /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam0000000005e19760)((fVar23 * 0.75 + 0.25) * fVar20 * fVar25 * fVar21,pUVar4);
			return;
		}
		LAB_02cba5c0:
		ThrowNullReferenceException();
	}

	private float Proximity()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;

		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			pUVar2 = this.windAt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				if ((x != null) && (pUVar2 = UnityEngine_Component.get_transform(x), pUVar2 != null)) {
					UVar7 = UnityEngine_Transform.get_position(pUVar2);
					if (this.windAt != null) {
						UVar8 = UnityEngine_Transform.get_position(this.windAt);
						fVar6 = UVar7.x - UVar8.x;
						fVar5 = UVar7.y - UVar8.y;
						fVar4 = UVar7.z - UVar8.z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar4 = (SQRT(fVar4 * fVar4 + fVar6 * fVar6 + fVar5 * fVar5) - this.nearDistance) / (this.farDistance - this.nearDistance);
						bVar1 = fVar4 < 0.0;
						if (1.0 < fVar4) {
							fVar4 = 1.0;
						}
						fVar5 = this.proximity;
						fVar4 = 1.0 - fVar4;
						if (bVar1) {
							fVar4 = 1.0;
						}
						fVar6 = fVar4 * fVar4 * (3.0 - (fVar4 + fVar4));
						fVar4 = fVar6;
						if (0.0 <= fVar5) {
							fVar3 = UnityEngine_Time.get_deltaTime();
							fVar4 = fVar3 * 3.0;
							if (fVar6 - fVar5 < 0.0) {
								fVar4 = -(fVar3 * 3.0);
							}
							fVar4 = fVar5 + fVar4;
							if (ABS(fVar6 - fVar5) <= fVar3 * 3.0) {
								fVar4 = fVar6;
							}
						}
						this.proximity = fVar4;
						return fVar4;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return 0.0;
	}

	private AudioSource Make(string name, Transform at, AudioClip clip, float spatial)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_AudioSource_o *__this_02;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(clip,null);
		if (bVar1) {
			return 0x0;
		}
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if ((__this_00 != null) && (__this_01 = UnityEngine_GameObject.get_transform(__this_00), __this_01 != null)) {
			UnityEngine_Transform.SetParent(__this_01,at,false);
			__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			if (__this_02 != null) {
				UnityEngine_AudioSource.set_playOnAwake(__this_02,false);
				UnityEngine_AudioSource.set_loop(__this_02,true);
				UnityEngine_AudioSource.set_clip(__this_02,clip);
				UnityEngine_AudioSource.set_dopplerLevel(__this_02,0.0);
				UnityEngine_AudioSource.set_spatialBlend(__this_02,spatial);
				UnityEngine_AudioSource.set_rolloffMode(__this_02,1);
				UnityEngine_AudioSource.set_minDistance(__this_02,4.0);
				UnityEngine_AudioSource.set_maxDistance(__this_02,40.0);
				UnityEngine_AudioSource.set_spread(__this_02,120.0);
				UnityEngine_AudioSource.set_volume(__this_02,0.0);
				UnityEngine_AudioSource.set_priority(__this_02,0x28);
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(__this_02,6);
				return __this_02;
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_CargoPlane_SkyDive_o *pWVar3;
		UnityEngine_Object_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_RampDoor_TypeInfo,method);
		}
		fVar5 = Wardraft_CargoPlane_RampDoor.get_Openness();
		fVar6 = Wardraft_CargoPlane_PlaneAudio.Proximity(this,method_00);
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		fVar10 = 1.0;
		if (bVar1) {
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_CargoPlane_SkyDive._Main_k__BackingField;
			if (pWVar3 == null) goto LAB_02cba5c0;
			fVar10 = 1.0;
			if (pWVar3._Active_k__BackingField != false) {
				fVar10 = 0.0;
			}
		}
		fVar8 = fVar6;
		if (1.0 < fVar6) {
			fVar8 = 1.0;
		}
		fVar5 = fVar5 * fVar5 * (3.0 - (fVar5 + fVar5));
		pUVar4 = this.engine;
		if (fVar6 < 0.0) {
			fVar8 = 0.0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar9 = fVar5 * (fVar8 * 0.45 + 0.55);
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			fVar7 = fVar9;
			if (fVar9 < 0.0) {
				fVar7 = 0.0;
			}
			if (this.engine == null) goto LAB_02cba5c0;
			UnityEngine_AudioSource.set_volume(this.engine, fVar10 * (this.engineShut + fVar7 * (this.engineOpen - this.engineShut)));
			if (this.engine == null) goto LAB_02cba5c0;
			UnityEngine_AudioSource.set_pitch(this.engine,fVar7 * (this.enginePitchOpen + -1.0) + 1.0);
		}
		pUVar4 = this.cabin;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.cabin == null) goto LAB_02cba5c0;
			fVar7 = fVar5;
			if (fVar5 < 0.0) {
				fVar7 = 0.0;
			}
			UnityEngine_AudioSource.set_volume(this.cabin,fVar10 * (this.hum + fVar7 * (this.humOpen - this.hum)));
		}
		fVar7 = this.muffledCutoff;
		pUVar4 = this.engineLp;
		fVar9 = fVar9 * fVar9;
		if (1.0 < fVar9) {
			fVar9 = 1.0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar7 = fVar7 + fVar9 * (22000.0 - fVar7);
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.engineLp == null) goto LAB_02cba5c0;
			UnityEngine_AudioLowPassFilter.set_cutoffFrequency(this.engineLp,fVar7);
		}
		pUVar4 = this.cabinLp;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.cabinLp == null) goto LAB_02cba5c0;
			UnityEngine_AudioLowPassFilter.set_cutoffFrequency(this.cabinLp,fVar7);
		}
		pUVar4 = this.wind;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.wind == null) goto LAB_02cba5c0;
			UnityEngine_AudioSource.set_volume(this.wind,(fVar8 * 0.82 + 0.18) * fVar5 * fVar10 * this.windOpen);
		}
		pUVar4 = this.windLp;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.windLp == null) goto LAB_02cba5c0;
			fVar6 = fVar6 * fVar6;
			if (1.0 < fVar6) {
				fVar6 = 1.0;
			}
			UnityEngine_AudioLowPassFilter.set_cutoffFrequency(this.windLp, this.windMuffledCutoff + fVar6 * (22000.0 - this.windMuffledCutoff));
		}
		pUVar4 = this.rumble;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar1) {
			return;
		}
		pUVar2 = this.rumble;
		if (pUVar2 != null) {
			fVar6 = this.rumbleOpen;
			if (pcRam0000000005e19760 == (code *)0x0) {
				pcRam0000000005e19760 = (code *)func_0x026009d0(&UNK_0118a17a /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam0000000005e19760)((fVar8 * 0.75 + 0.25) * fVar5 * fVar10 * fVar6,pUVar2);
			return;
		}
		LAB_02cba5c0:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.hum = 0.16;
		this.humOpen = 0.32;
		this.engineShut = 0.27;
		this.engineOpen = 0.95;
		this.muffledCutoff = 750.0;
		this.nearDistance = 1.5;
		this.windOpen = 1.0;
		this.enginePitchOpen = 1.04;
		this.windMuffledCutoff = 900.0;
		this.farDistance = 11.0;
		this.rumbleOpen = 0.6;
		this.proximity = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

