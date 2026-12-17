// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class TabletDock : MonoBehaviour // TypeDefIndex: 357
{
	// Fields
	public Transform slot; // 0x20
	public Renderer chargeLight; // 0x28
	public MeshRenderer pad; // 0x30
	public float padRadius; // 0x38
	public AudioClip dockClip; // 0x40
	public float fingertipRadius; // 0x48
	private MaterialPropertyBlock mpb; // 0x50
	private bool armed; // 0x58
	private float lastPress; // 0x5C
	private float shownNear; // 0x60
	private SoundSet dockSet; // 0x68
	private static readonly int OnId; // 0x0
	private static readonly int NearId; // 0x4
	private static readonly int PressId; // 0x8
	private SoundSet undockSet; // 0x70
	public static int Undocks; // 0xC

	// Methods

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_MaterialPropertyBlock_o **ppUVar4;

		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		ppUVar4 = &this.mpb;
		*ppUVar4 = __this_00;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void SetDocked(bool docked)
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		UnityEngine_Renderer_o *pUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o **ppUVar4;
		float value;

		x = this.chargeLight;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		ppUVar4 = &this.mpb;
		if (*ppUVar4 == null) {
			pUVar2 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
			*ppUVar4 = pUVar2;
			func_0x026009b8(ppUVar4,pUVar2);
		}
		if (this.chargeLight != null) {
			UnityEngine_Renderer.GetPropertyBlock(this.chargeLight,*ppUVar4);
			pUVar2 = *ppUVar4;
			if ((Wardraft_CargoPlane_TabletDock_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar2 != null) {
				value = 1.0;
				if (!docked) {
					value = 0.15;
				}
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar2,Wardraft_CargoPlane_TabletDock.OnId,value);
				pUVar3 = this.chargeLight;
				if (pUVar3 != null) {
					pUVar2 = *ppUVar4;
					if (pcRam0000000005e1a1c0 == (code *)0x0) {
						pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a1c0)(pUVar3,pUVar2);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void PlayDock()
	{
		bool bVar1;
		Wardraft_Audio_SoundSet_o *pWVar2;
		UnityEngine_AudioClip_array *pUVar3;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Action_AudioSource__SoundSet__o *pSVar4;
		UnityEngine_AudioClip_o *x_00;
		UnityEngine_Transform_o *x_01;
		Wardraft_Audio_SoundSet_o **ppWVar5;
		float fVar6;
		UnityEngine_Vector3_o position;

		x_00 = this.dockClip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar1) {
			return;
		}
		x_01 = this.slot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_01,null);
		if (bVar1) {
			return;
		}
		ppWVar5 = &this.dockSet;
		if (*ppWVar5 == null) {
			pWVar2 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			Wardraft_Audio_SoundSet.ctor(pWVar2);
			pUVar3 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
			if (pUVar3 == null) goto LAB_02701184;
			pUVar3[0] = this.dockClip;
			func_0x026009b8();
			if (pWVar2 == null) goto LAB_02701184;
			pWVar2.clips = pUVar3;
			func_0x026009b8(&pWVar2.clips,pUVar3);
			pWVar2.volume = 0.8;
			pWVar2.minDistance = 0.6;
			pWVar2.maxDistance = 12.0;
			pWVar2.pitch = 1.0;
			pWVar2.pitchRandom = 0.05;
			*ppWVar5 = pWVar2;
			func_0x026009b8(ppWVar5,pWVar2);
		}
		if (this.slot != null) {
			pWVar2 = *ppWVar5;
			position = UnityEngine_Transform.get_position(this.slot);
			method_00 = 0x0;
			x = Wardraft_Audio_SfxPool.Prepare(pWVar2,position,1.0,5,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				return;
			}
			if (x != null) {
				fVar6 = UnityEngine_AudioSource.get_pitch(x);
				UnityEngine_AudioSource.set_pitch(x,fVar6 * 1.0);
				UnityEngine_AudioSource.set_rolloffMode(x,0);
				if (pWVar2 != null) {
					UnityEngine_AudioSource.set_minDistance(x,pWVar2.minDistance);
					UnityEngine_AudioSource.set_maxDistance(x,pWVar2.maxDistance);
					UnityEngine_AudioSource.Play(x);
					pSVar4 = Wardraft_Audio_SfxPool.Played;
					if (pSVar4 == null) {
						return;
					}
					(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,x,pWVar2,pSVar4.method);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02701184:
		ThrowNullReferenceException();
	}

	public void PlayUndock()
	{
		bool bVar1;
		Wardraft_Audio_SoundSet_o *pWVar2;
		UnityEngine_AudioClip_array *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_AudioClip_o *x;
		UnityEngine_Transform_o *x_00;
		Wardraft_Audio_SoundSet_o **ppWVar4;
		UnityEngine_Vector3_o position;

		x = this.dockClip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			x_00 = this.slot;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x_00,null);
			if (bVar1) {
				return;
			}
			ppWVar4 = &this.undockSet;
			if (*ppWVar4 == null) {
				pWVar2 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
				Wardraft_Audio_SoundSet.ctor(pWVar2);
				pUVar3 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
				if (pUVar3 == null) goto LAB_02701330;
				pUVar3[0] = this.dockClip;
				func_0x026009b8();
				if (pWVar2 == null) goto LAB_02701330;
				pWVar2.clips = pUVar3;
				func_0x026009b8(&pWVar2.clips,pUVar3);
				pWVar2.volume = 0.5;
				pWVar2.minDistance = 0.6;
				pWVar2.maxDistance = 12.0;
				pWVar2.pitch = 1.32;
				pWVar2.pitchRandom = 0.04;
				*ppWVar4 = pWVar2;
				func_0x026009b8(ppWVar4,pWVar2);
			}
			if (this.slot == null) {
		LAB_02701330:
				ThrowNullReferenceException();
			}
			pWVar2 = *ppWVar4;
			position = UnityEngine_Transform.get_position(this.slot);
			Wardraft_Audio_SfxPool.Play(pWVar2,position,1.0,5);
			if ((Wardraft_CargoPlane_TabletDock_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_TabletDock.Undocks = Wardraft_CargoPlane_TabletDock.Undocks + 1;
		}
		return;
	}

	private void Update()
	{
		bool bVar1;
		UnityEngine_MeshRenderer_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;
		GorillaLocomotion_Player_o *loco;
		UnityEngine_MaterialPropertyBlock_o *pUVar3;
		Wardraft_Combat_CombatNetwork_o *pWVar4;
		float value;

		x = this.pad;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			loco = GorillaLocomotion_Player._instance;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(loco,null);
			value = 0.0;
			if ((bVar1) && ((pWVar4 == 0x0 || (value = 0.0, pWVar4._LocalDead_k__BackingField == false)))) {
				value = Wardraft_CargoPlane_TabletDock.Scan(this,loco,method_00);
			}
			if ((0.03 < ABS(value - this.shownNear)) || ((value == 0.0 && (this.shownNear != 0.0)))) {
				this.shownNear = value;
				if (this.pad != null) {
					UnityEngine_Renderer.GetPropertyBlock(this.pad,this.mpb);
					pUVar3 = this.mpb;
					if ((Wardraft_CargoPlane_TabletDock_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar3 != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(pUVar3,Wardraft_CargoPlane_TabletDock.NearId,value);
						pUVar2 = this.pad;
						if (pUVar2 != null) {
							pUVar3 = this.mpb;
							if (pcRam0000000005e1a1c0 == (code *)0x0) {
								pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam0000000005e1a1c0)(pUVar2,pUVar3);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private float Scan(Player loco)
	{
		bool left;
		byte bVar1;
		Il2CppObject *__this_00;
		bool bVar2;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Player_PlayerModelRig_o *__this_02;
		Wardraft_Player_FingerCurl_o *pWVar3;
		System_Collections_Generic_List_HandGrabber__o *__this_03;
		ulonglong uVar4;
		UnityEngine_MaterialPropertyBlock_o *__this_04;
		Wardraft_CargoPlane_TabletDevice_o *__this_05;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_array *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		int iVar8;
		int iVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		if ((this.pad == null) || (__this_01 = UnityEngine_Component.get_transform(this.pad), __this_01 == null)) goto LAB_02701c50;
		position = UnityEngine_Transform.get_position(__this_01);
		if (loco == null) goto LAB_02701c50;
		pUVar5 = loco.leftHandFollower;
		pUVar7 = loco.rightHandFollower;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (bVar2) {
		LAB_02701698:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar7,null);
			if (!bVar2) {
				if (pUVar7 == null) goto LAB_02701c50;
				UVar18 = UnityEngine_Transform.get_position(pUVar7);
				fVar10 = UVar18.x - position.x;
				fVar11 = UVar18.y - position.y;
				fVar12 = UVar18.z - position.z;
				if (fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11 <= 0.36) goto LAB_0270170c;
			}
			this.armed = true;
			fVar10 = 0.0;
		}
		else {
			if (pUVar5 == null) goto LAB_02701c50;
			UVar18 = UnityEngine_Transform.get_position(pUVar5);
			fVar10 = UVar18.x - position.x;
			fVar11 = UVar18.y - position.y;
			fVar12 = UVar18.z - position.z;
			if (0.36 < fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11) goto LAB_02701698;
		LAB_0270170c:
			if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_02 = Wardraft_CargoPlane_PlaneButton.LocalRig();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(__this_02,null);
			fVar10 = 0.0;
			if (!bVar2) {
				if (__this_02 == null) goto LAB_02701c50;
				fVar11 = 3.4028235e+38;
				iVar9 = 0;
				iVar8 = -1;
				fVar10 = 0.0;
				bVar1 = 0;
				bVar2 = true;
				do {
					left = bVar2;
					pWVar3 = Wardraft_Player_PlayerModelRig.Fingers(__this_02,left);
					if (((pWVar3 != null) && (pUVar6 = pWVar3.index, pUVar6 != null)) && (uVar4 = pUVar6.Length, uVar4 != 0)) {
						pUVar5 = *(UnityEngine_Transform_o **) ((long)pUVar6.m_Items + ((long)((uVar4 << 0x20) + -0x100000000) >> 0x1d));
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
						if (!bVar2) {
							if ((int)pUVar6.Length < 2) {
								pUVar7 = 0x0;
							}
							else {
								pUVar7 = *(UnityEngine_Transform_o **) ((long)pUVar6.m_Items + ((long)((pUVar6.Length << 0x20) + -0x200000000) >> 0x1d));
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (pUVar5 == null) goto LAB_02701c50;
							UVar18 = UnityEngine_Transform.get_position(pUVar5);
							fVar17 = UVar18.z;
							fVar16 = UVar18.y;
							fVar12 = UVar18.x;
							if (bVar2) {
								UVar18 = UnityEngine_Transform.get_position(pUVar5);
								if (pUVar7 == null) goto LAB_02701c50;
								UVar19 = UnityEngine_Transform.get_position(pUVar7);
								fVar12 = fVar12 + (UVar18.x - UVar19.x) * 0.85;
								fVar16 = fVar16 + (UVar18.y - UVar19.y) * 0.85;
								fVar17 = fVar17 + (UVar18.z - UVar19.z) * 0.85;
							}
							UVar18.y = fVar16;
							UVar18.x = fVar12;
							UVar18.z = fVar17;
							UVar18 = UnityEngine_Transform.InverseTransformPoint(__this_01,UVar18);
							fVar17 = UVar18.z;
							fVar16 = SQRT(UVar18.x * UVar18.x + UVar18.y * UVar18.y);
							fVar12 = -fVar17;
							if (0.02 <= fVar17) {
								fVar13 = this.padRadius;
							}
							else {
								fVar13 = this.padRadius;
								fVar14 = fVar12;
								if (fVar12 <= 0.0) {
									fVar14 = 0.0;
								}
								fVar15 = fVar16 - fVar13;
								if (fVar15 <= 0.0) {
									fVar15 = 0.0;
								}
								fVar14 = (fVar14 + fVar15) / -0.12 + 1.0;
								if (fVar14 < 0.0) {
									fVar14 = 0.0;
								}
								if (fVar10 <= fVar14) {
									fVar10 = fVar14;
								}
							}
							if (((fVar17 <= 0.02) && (fVar16 <= fVar13 + 0.004)) && (bVar1 = bVar1 | fVar12 < this.fingertipRadius + 0.012, fVar12 < fVar11)) {
								fVar11 = fVar12;
								iVar8 = iVar9;
							}
						}
					}
					iVar9 = 1;
					bVar2 = false;
				} while (left);
				if (((this.armed != false) && (-0.008 < fVar11)) && ((fVar11 <= this.fingertipRadius + 0.003 && (fVar11 = UnityEngine_Time.get_unscaledTime(), 0.6 < fVar11 - this.lastPress)))) {
					this.armed = false;
					fVar11 = UnityEngine_Time.get_unscaledTime();
					this.lastPress = fVar11;
					Wardraft_Audio_UiSounds.PlayTabletTap(position,1.0);
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_03 = Wardraft_Interaction_HandGrabber.All;
					if (__this_03 == null) {
		LAB_02701c50:
						ThrowNullReferenceException();
					}
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,__this_03,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
					SStack_c0._index = SStack_d8._index;
					SStack_c0._version = SStack_d8._version;
					SStack_c0._list = SStack_d8._list;
					SStack_c0._current = SStack_d8._current;
					do {
						do {
							bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
							__this_00 = SStack_c0._current;
							if (!bVar2) goto LAB_02701af4;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
						} while (!bVar2);
					} while ((iVar8 == 0) == (*(int *)((long)__this_00 + 0x20) != 4));
					Wardraft_Interaction_HandGrabber.Haptic(__this_00,0.22,0.018);
		LAB_02701af4:
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
					if (this.pad == null) goto LAB_02701c50;
					UnityEngine_Renderer.GetPropertyBlock(this.pad,this.mpb);
					__this_04 = this.mpb;
					if ((Wardraft_CargoPlane_TabletDock_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar8 = Wardraft_CargoPlane_TabletDock.PressId;
					fVar11 = UnityEngine_Time.get_timeSinceLevelLoad();
					if (__this_04 == null) goto LAB_02701c50;
					UnityEngine_MaterialPropertyBlock.SetFloat(__this_04,iVar8,fVar11);
					if (this.pad == null) goto LAB_02701c50;
					UnityEngine_Renderer.SetPropertyBlock(this.pad,this.mpb);
					if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_05 = Wardraft_CargoPlane_TabletDevice._Local_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(__this_05,null);
					if (bVar2) {
						if (__this_05 == null) goto LAB_02701c50;
						Wardraft_CargoPlane_TabletDevice.Recall(__this_05);
					}
				}
				if ((this.armed == false) && ((bool)(bVar1 ^ 1))) {
					this.armed = true;
				}
			}
		}
		return fVar10;
	}

	public void .ctor()
	{
		this.padRadius = 0.024;
		this.fingertipRadius = 0.0085;
		this.armed = true;
		this.lastPress = -10.0;
		this.shownNear = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_On");
		Wardraft_CargoPlane_TabletDock.OnId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Near");
		Wardraft_CargoPlane_TabletDock.NearId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_PressT");
		Wardraft_CargoPlane_TabletDock.PressId = iVar1;
		return;
	}
}

