// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct HandTapSounds.HandState // TypeDefIndex: 216
{
	// Fields
	public bool touching; // 0x0
	public bool init; // 0x1
	public Vector3 lastPos; // 0x4
	public float speed0; // 0x10
	public float speed1; // 0x14
	public float speed2; // 0x18
	public float nextTap; // 0x1C
}

// Namespace: Wardraft.Player
[DefaultExecutionOrder(960)]
public class HandTapSounds : MonoBehaviour // TypeDefIndex: 217
{
	// Fields
	[SerializeField]
	private PlayerModelRig rig; // 0x20
	[SerializeField]
	private FirstPersonVisibility visibility; // 0x28
	[SerializeField]
	[Tooltip("Remote hands count as touching this far outside the 5 cm hand sphere (m).")]
	private float remoteContactSkin; // 0x30
	[Header("Local haptics (the touching hand's controller)")]
	[Range(0, 1)]
	public float hapticMin; // 0x34
	[Range(0, 1)]
	public float hapticMax; // 0x38
	public float hapticDuration; // 0x3C
	[Tooltip("Contacts slower than this (m/s) give no haptic (a hand resting / jittering on the floor).")]
	public float hapticMinSpeed; // 0x40
	private HandTapSounds.HandState left; // 0x44
	private HandTapSounds.HandState right; // 0x64
	private static readonly Collider[] overlap; // 0x0
	private static HandTapSounds.HandState localLeft; // 0x8
	private static HandTapSounds.HandState localRight; // 0x28
	private static int lastLocalStepFrame; // 0x48
	private static HandTapSounds netLocal; // 0x50
	private bool isFallback; // 0x84
	[CompilerGenerated]
	private static HandTapSounds <Fallback>k__BackingField; // 0x58
	public static int FallbackTaps; // 0x60
	[CompilerGenerated]
	private bool <Muted>k__BackingField; // 0x85
	[CompilerGenerated]
	private static Action<bool, float> LocalHandContact; // 0x68
	public static int LocalLeftTaps; // 0x70
	public static int LocalRightTaps; // 0x74
	public static int LocalHaptics; // 0x78
	[CompilerGenerated]
	private static Action<bool, bool, SurfaceType, Collider> LocalTap; // 0x80
	private static readonly Vector3[] Probe; // 0x88

	// Properties
	public static HandTapSounds Fallback { get; set; }
	public static bool NetworkedLocalDriving { get; }
	public bool Muted { get; set; }
	private bool IsLocal { get; }

	// Methods

	[CompilerGenerated]
	public static HandTapSounds get_Fallback()
	{
		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_HandTapSounds._Fallback_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Fallback(HandTapSounds value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_HandTapSounds_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_Player_HandTapSounds._Fallback_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void InstallFallback()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		Wardraft_Player_HandTapSounds_o **ppWVar2;
		Wardraft_Player_HandTapSounds_o *pWVar3;

		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Player_HandTapSounds._Fallback_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[LocalHandTaps]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar3 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<HandTapSounds>__);
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo);
			}
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar2 = &Wardraft_Player_HandTapSounds._Fallback_k__BackingField;
			*ppWVar2 = pWVar3;
			func_0x026009b8(ppWVar2,pWVar3);
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Player_HandTapSounds._Fallback_k__BackingField;
			if (pWVar3 != null) {
				pWVar3.isFallback = true;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static bool get_NetworkedLocalDriving()
	{
		bool bVar1;
		Wardraft_Player_HandTapSounds_o *pWVar2;
		Wardraft_Player_PlayerModelRig_o *x;
		Wardraft_Player_FirstPersonVisibility_o *x_00;

		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_HandTapSounds.netLocal;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_HandTapSounds.netLocal;
		if (pWVar2 != null) {
			bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(pWVar2);
			if (!bVar1) {
				return false;
			}
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Player_HandTapSounds.netLocal;
			if (pWVar2 != null) {
				x = pWVar2.rig;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar1) {
					return false;
				}
				if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar2 = Wardraft_Player_HandTapSounds.netLocal;
				if (pWVar2 != null) {
					x_00 = pWVar2.visibility;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar1) {
						bVar1 = pWVar2.visibility._IsFirstPerson_k__BackingField != false;
					}
					else {
						bVar1 = false;
					}
					return bVar1;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public bool get_Muted()
	{
		return this._Muted_k__BackingField;
	}

	[CompilerGenerated]
	public void set_Muted(bool value)
	{
		this._Muted_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static void add_LocalHandContact(Action<bool, float> value)
	{
		System_Action_bool__float__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_bool__float__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_bool__float__o *a;

		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
		}
		a = Wardraft_Player_HandTapSounds.LocalHandContact;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<bool,_float>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<bool,_float>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Player_HandTapSounds. LocalHandContact,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_LocalHandContact(Action<bool, float> value)
	{
		System_Action_bool__float__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_bool__float__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_bool__float__o *source;

		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
		}
		source = Wardraft_Player_HandTapSounds.LocalHandContact;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<bool,_float>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<bool,_float>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Player_HandTapSounds. LocalHandContact,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	private void Reset()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_PlayerModelRig_o *pWVar4;
		Wardraft_Player_PlayerModelRig_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerModelRig>__);
		ppWVar5 = &this.rig;
		*ppWVar5 = pWVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Awake()
	{
		bool bVar1;
		uint uVar2;
		Wardraft_Audio_SurfaceAudio_c *pWVar3;
		Wardraft_Audio_SurfaceAudio_o *x;
		Wardraft_Audio_SoundSet_o *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		ulong uVar5;
		UnityEngine_AudioClip_o *__this_00;
		Wardraft_Audio_SoundSet_o *pWVar6;
		UnityEngine_AudioClip_array *pUVar7;
		ulong uVar8;
		Wardraft_Audio_SurfaceAudio_Entry_array *pWVar9;
		long lVar10;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar11;

		Wardraft_Audio_SfxPool.Prewarm();
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Audio_SurfaceAudio.preloaded == false) {
			pWVar3 = Wardraft_Audio_SurfaceAudio_TypeInfo;
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			x = Wardraft_Audio_SurfaceAudio.Get(pWVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				method_00 = extraout_x1;
				if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				pWVar3 = Wardraft_Audio_SurfaceAudio_TypeInfo;
				Wardraft_Audio_SurfaceAudio.preloaded = true;
				if (x == null) {
		LAB_02c83efc:
					ThrowNullReferenceException();
				}
				pWVar9 = x.surfaces;
				if ((pWVar9 != null) && (uVar2 = (uint)pWVar9.Length, 0 < (int)uVar2)) {
					lVar10 = 0;
					do {
						pWVar11 = pWVar9[lVar10];
						if (pWVar11 == null) goto LAB_02c83efc;
						pWVar6 = pWVar11.tap;
						if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_01;
						}
						Wardraft_Audio_SurfaceAudio.<PreloadAll>g__Load_11_0(pWVar6,method_00);
						Wardraft_Audio_SurfaceAudio.<PreloadAll>g__Load_11_0(pWVar11.impact,method_01);
						uVar2 = (uint)pWVar9.Length;
						lVar10 = lVar10 + 1;
						pWVar3 = Wardraft_Audio_SurfaceAudio_TypeInfo;
						method_00 = extraout_x1_02;
					} while ((int)lVar10 < (int)uVar2);
				}
				pWVar6 = x.fleshImpact;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = pWVar6;
				if (((pWVar6 != null) && (pUVar7 = pWVar6.clips, pUVar7 != null)) && (0 < (int)pUVar7.Length)) {
					uVar8 = 0;
					uVar5 = pUVar7.Length & 0xffffffff;
					do {
						if (uVar5 <= uVar8) {
							ThrowIndexOutOfRangeException(pWVar4);
						}
						__this_00 = pUVar7[uVar8];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
						pWVar4 = (ulong)bVar1;
						if (bVar1) {
							uVar2 = UnityEngine_AudioClip.get_loadState(__this_00);
							pWVar4 = (ulong)uVar2;
							if (uVar2 == 0) {
								bVar1 = UnityEngine_AudioClip.LoadAudioData(__this_00);
								pWVar4 = (ulong)bVar1;
							}
						}
						uVar2 = (uint)pUVar7.Length;
						uVar5 = (ulong)uVar2;
						uVar8 = uVar8 + 1;
					} while ((long)uVar8 < (long)(int)uVar2);
				}
				return;
			}
		}
		return;
	}

	private bool get_IsLocal()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Player_FirstPersonVisibility_o *x;

		x = this.visibility;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = this.visibility._IsFirstPerson_k__BackingField != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private void Update()
	{
		Wardraft_Player_HandTapSounds_HandState_o *s;
		bool bVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_Player_HandTapSounds_c *pWVar5;
		Wardraft_Player_HandTapSounds_o **ppWVar6;
		Wardraft_Audio_SurfaceAudio_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		GorillaLocomotion_Player_o *method_02;
		MethodInfo *in_x4;
		Wardraft_Player_HandTapSounds_StaticFields *pWVar8;
		System_Action_bool__bool__SurfaceType__Collider__o *pSVar9;
		Wardraft_Player_HandTapSounds_StaticFields *pWVar10;
		System_Action_bool__float__o *pSVar11;
		GorillaLocomotion_Player_o *loco;
		Wardraft_Player_PlayerModelRig_o *x_00;
		UnityEngine_Transform_o *__this_00;
		float fVar12;
		float fVar13;
		float fVar14;
		float radius;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o pos;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Collider_o *pUStack_90;
		int iStack_84;
		MethodInfo *pMVar7;

		loco = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(loco,null);
		if (bVar1) {
			return;
		}
		if (this.isFallback == false) {
			x_00 = this.rig;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x_00,null);
			if (bVar1) {
				return;
			}
			bVar1 = Wardraft_Player_HandTapSounds.get_IsLocal(this,method_00);
			if (!bVar1) {
				return;
			}
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar6 = &Wardraft_Player_HandTapSounds.netLocal;
			*ppWVar6 = this;
			func_0x026009b8(ppWVar6,this);
		}
		else {
			pWVar5 = Wardraft_Player_HandTapSounds_TypeInfo;
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				pWVar5 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Player_HandTapSounds.get_NetworkedLocalDriving(pWVar5);
			if (bVar1) {
				return;
			}
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Loading_PlayerReady.get_Frozen();
			if (bVar1) {
				return;
			}
		}
		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_Player_HandTapSounds.lastLocalStepFrame;
		iVar3 = UnityEngine_Time.get_frameCount();
		if (iVar4 == iVar3) {
			return;
		}
		iVar4 = UnityEngine_Time.get_frameCount();
		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo);
		}
		Wardraft_Player_HandTapSounds.lastLocalStepFrame = iVar4;
		fVar12 = UnityEngine_Time.get_deltaTime();
		Wardraft_Player_HandTapSounds.StepLocal(this,&Wardraft_Player_HandTapSounds.localLeft,true,loco, fVar12,in_x4);
		pWVar8 = Wardraft_Player_HandTapSounds_TypeInfo.static_fields;
		s = &pWVar8.localRight;
		method_01 = &pUStack_90;
		method_02 = loco;
		iStack_84 = 0;
		pUStack_90 = 0x0;
		if (loco != null) {
			__this_00 = loco.rightHandTransform;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar1) {
				if (__this_00 == null) goto LAB_02aafbfc;
				UVar16 = loco.rightHandOffset;
				UVar15 = UnityEngine_Transform.get_position(__this_00);
				rotation = UnityEngine_Transform.get_rotation(__this_00);
				UVar16 = UnityEngine_Quaternion.op_Multiply(rotation,UVar16);
				pMVar7 = extraout_x1_00;
				if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_01;
				}
				pos.y = UVar15.y + UVar16.y;
				pos.x = UVar15.x + UVar16.x;
				pos.z = UVar15.z + UVar16.z;
				Wardraft_Player_HandTapSounds.Track(s,pos,fVar12,pMVar7);
				bVar1 = loco.wasRightHandTouching;
				if ((((bVar1 != false) && (s.touching == false)) && (this._Muted_k__BackingField == false)) && (fVar12 = UnityEngine_Time.get_time(), (pWVar8.localRight).nextTap <= fVar12)) {
					UVar15 = loco.lastRightHandPosition;
					UVar16 = loco.lastRightHandPosition;
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar13 = (pWVar8.localRight).speed1;
					fVar14 = (pWVar8.localRight).speed2;
					fVar12 = (pWVar8.localRight).speed0;
					radius = loco.minimumRaycastDistance;
					if (fVar13 <= fVar14) {
						fVar13 = fVar14;
					}
					if (fVar12 <= fVar13) {
						fVar12 = fVar13;
					}
					iVar4 = UnityEngine_LayerMask.get_value(&loco.locomotionEnabledLayers);
					bVar2 = Wardraft_Player_HandTapSounds.TryContactSurface(UVar16,radius,0.01,iVar4,&iStack_84,&pUStack_90,method_02);
					iVar4 = iStack_84;
					pMVar7 = (ulong)bVar2;
					if (bVar2) {
						if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_01 = 0x0;
						bVar2 = Wardraft_Audio_SurfaceAudio.PlayTap(iVar4,UVar15,fVar12,false);
					}
					else {
						bVar2 = false;
					}
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Player_HandTapSounds.LocalTap;
					if (pSVar9 != null) {
						(*(code *)pSVar9.invoke_impl) (pSVar9.method_code,0,pMVar7,iStack_84,pUStack_90,pSVar9.method);
						method_01 = pMVar7;
					}
					if (bVar2 != false) {
						if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar5 = Wardraft_Player_HandTapSounds_TypeInfo;
						pWVar10 = Wardraft_Player_HandTapSounds_TypeInfo.static_fields;
						pWVar10.LocalRightTaps = pWVar10.LocalRightTaps + 1;
						if (this.isFallback != false) {
							if ((pWVar5._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar10 = Wardraft_Player_HandTapSounds_TypeInfo.static_fields;
							}
							pWVar10.FallbackTaps = pWVar10.FallbackTaps + 1;
						}
					}
					if (this.hapticMinSpeed <= fVar12) {
						Wardraft_Player_HandTapSounds.Haptic(this,false,fVar12,method_01);
					}
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					x = Wardraft_Audio_SurfaceAudio.Get();
					fVar13 = UnityEngine_Time.get_time();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02aafbfc;
						fVar14 = x.tapCooldown;
					}
					else {
						fVar14 = 0.12;
					}
					(pWVar8.localRight).nextTap = fVar13 + fVar14;
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar11 = Wardraft_Player_HandTapSounds.LocalHandContact;
					if (pSVar11 != null) {
						(*(code *)pSVar11.invoke_impl)(fVar12,pSVar11.method_code,0,pSVar11.method);
					}
				}
				s.touching = bVar1;
			}
			return;
		}
		LAB_02aafbfc:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		Wardraft_Player_HandTapSounds_HandState_o *s;
		bool bVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Audio_SurfaceAudio_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		GorillaLocomotion_Player_o *method_02;
		MethodInfo *in_x4;
		GorillaLocomotion_Player_o *loco;
		Wardraft_Player_PlayerModelRig_o *x_00;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o palm;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Collider_o *pUStack_88;
		int iStack_74;

		if (this.isFallback == false) {
			x_00 = this.rig;
			loco = GorillaLocomotion_Player._instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x_00,null);
			if (!bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(loco,null);
				if ((!bVar1) && (bVar1 = Wardraft_Player_HandTapSounds.get_IsLocal(this,method_00), !bVar1)) {
					fVar4 = UnityEngine_Time.get_deltaTime();
					Wardraft_Player_HandTapSounds.StepRemote(this,&this.left,true,loco,fVar4,in_x4);
					s = &this.right;
					method_02 = loco;
					iStack_74 = 0;
					pUStack_88 = 0x0;
					if (this.rig == null) {
		LAB_02ab008c:
						ThrowNullReferenceException();
					}
					__this_00 = Wardraft_Player_PlayerModelRig.HandController(this.rig,false);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar1) {
						if ((loco == null) || (__this_00 == null)) goto LAB_02ab008c;
						UVar11 = loco.rightHandOffset;
						UVar10 = UnityEngine_Transform.get_position(__this_00);
						rotation = UnityEngine_Transform.get_rotation(__this_00);
						UVar11 = UnityEngine_Quaternion.op_Multiply(rotation,UVar11);
						fVar6 = UVar10.x + UVar11.x;
						fVar7 = UVar10.y + UVar11.y;
						fVar8 = UVar10.z + UVar11.z;
						method_01 = extraout_x1_00;
						if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_01 = extraout_x1_01;
						}
						UVar11.y = fVar7;
						UVar11.x = fVar6;
						UVar11.z = fVar8;
						Wardraft_Player_HandTapSounds.Track(s,UVar11,fVar4,method_01);
						fVar4 = loco.minimumRaycastDistance;
						fVar9 = this.remoteContactSkin;
						iVar3 = UnityEngine_LayerMask.get_value(&loco.locomotionEnabledLayers);
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Physics_TypeInfo);
						}
						UVar10.y = fVar7;
						UVar10.x = fVar6;
						UVar10.z = fVar8;
						bVar1 = UnityEngine_Physics.CheckSphere(UVar10,fVar4 + fVar9,iVar3,1);
						if ((((bVar1) && (s.touching == false)) && (this._Muted_k__BackingField == false)) && (fVar4 = UnityEngine_Time.get_time(), (this.right).nextTap <= fVar4)) {
							fVar4 = loco.minimumRaycastDistance;
							fVar9 = this.remoteContactSkin;
							iVar3 = UnityEngine_LayerMask.get_value(&loco.locomotionEnabledLayers);
							if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo);
							}
							palm.y = fVar7;
							palm.x = fVar6;
							palm.z = fVar8;
							bVar2 = Wardraft_Player_HandTapSounds.TryContactSurface(palm,fVar4,fVar9 + 0.01,iVar3,&iStack_74,&pUStack_88, method_02);
							iVar3 = iStack_74;
							if (bVar2) {
								if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar4 = (this.right).speed1;
								fVar5 = (this.right).speed2;
								fVar9 = (this.right).speed0;
								if (fVar4 <= fVar5) {
									fVar4 = fVar5;
								}
								if (fVar9 <= fVar4) {
									fVar9 = fVar4;
								}
								if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								position.y = fVar7;
								position.x = fVar6;
								position.z = fVar8;
								Wardraft_Audio_SurfaceAudio.PlayTap(iVar3,position,fVar9,true);
							}
							if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							x = Wardraft_Audio_SurfaceAudio.Get();
							fVar4 = UnityEngine_Time.get_time();
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar2) {
								if (x == null) goto LAB_02ab008c;
								fVar6 = x.tapCooldown;
							}
							else {
								fVar6 = 0.12;
							}
							(this.right).nextTap = fVar4 + fVar6;
						}
						s.touching = bVar1;
					}
					return;
				}
			}
		}
		return;
	}

	private static void Track(ref HandTapSounds.HandState s, Vector3 pos, float dt)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		fVar4 = pos.z;
		fVar3 = pos.y;
		fVar1 = pos.x;
		if (s.init == false) {
			(s.lastPos).x = fVar1;
			(s.lastPos).y = fVar3;
			(s.lastPos).z = fVar4;
			s.init = true;
		}
		fVar2 = 0.0;
		if (0.0 < dt) {
			fVar2 = (s.lastPos).x;
			fVar5 = (s.lastPos).y;
			fVar6 = (s.lastPos).z;
			fVar2 = fVar1 - fVar2;
			fVar5 = fVar3 - fVar5;
			fVar6 = fVar4 - fVar6;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Math_TypeInfo,method);
			}
			fVar2 = SQRT(fVar6 * fVar6 + fVar2 * fVar2 + fVar5 * fVar5) / dt;
		}
		fVar6 = s.speed0;
		fVar5 = s.speed1;
		(s.lastPos).x = fVar1;
		(s.lastPos).y = fVar3;
		(s.lastPos).z = fVar4;
		s.speed0 = fVar2;
		s.speed1 = fVar6;
		s.speed2 = fVar5;
		return;
	}

	private static float Approach(in HandTapSounds.HandState s)
	{
		float fVar1;
		float fVar2;

		fVar1 = s.speed1;
		if (s.speed1 <= s.speed2) {
			fVar1 = s.speed2;
		}
		fVar2 = s.speed0;
		if (s.speed0 <= fVar1) {
			fVar2 = fVar1;
		}
		return fVar2;
	}

	private void StepLocal(ref HandTapSounds.HandState s, bool isLeft, Player loco, float dt)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		float speed;
		Wardraft_Player_HandTapSounds_c *pWVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		Wardraft_Audio_SurfaceAudio_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		GorillaLocomotion_Player_o *method_01;
		System_Action_bool__bool__SurfaceType__Collider__o *pSVar9;
		Wardraft_Player_HandTapSounds_StaticFields *pWVar10;
		System_Action_bool__float__o *pSVar11;
		UnityEngine_Transform_o *__this_00;
		float fVar12;
		float fVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float radius;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o pos;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Collider_o *pUStack_90;
		int iStack_84;
		MethodInfo *pMVar8;

		method_00 = &pUStack_90;
		method_01 = loco;
		iStack_84 = 0;
		pUStack_90 = 0x0;
		if (loco != null) {
			lVar1 = 0x48;
			if (!isLeft) {
				lVar1 = 0x40;
			}
			__this_00 = *(UnityEngine_Transform_o **)((long)&loco.klass + lVar1);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar5) {
				if (__this_00 == null) goto LAB_02aafbfc;
				lVar1 = 0xf0;
				if (!isLeft) {
					lVar1 = 0xe4;
				}
				lVar2 = 0xec;
				if (!isLeft) {
					lVar2 = 0xe0;
				}
				lVar3 = 0xe8;
				if (!isLeft) {
					lVar3 = 0xdc;
				}
				fVar13 = *(float *)((long)&loco.klass + lVar1);
				uVar14 = *(undefined4 *)((long)&loco.klass + lVar2);
				uVar15 = *(undefined4 *)((long)&loco.klass + lVar3);
				UVar16 = UnityEngine_Transform.get_position(__this_00);
				rotation = UnityEngine_Transform.get_rotation(__this_00);
				UVar17.y = (float)uVar14;
				UVar17.x = (float)uVar15;
				UVar17.z = fVar13;
				UVar17 = UnityEngine_Quaternion.op_Multiply(rotation,UVar17);
				pMVar8 = extraout_x1;
				if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar8 = extraout_x1_00;
				}
				pos.y = UVar16.y + UVar17.y;
				pos.x = UVar16.x + UVar17.x;
				pos.z = UVar16.z + UVar17.z;
				Wardraft_Player_HandTapSounds.Track(s,pos,dt,pMVar8);
				lVar1 = 0xf8;
				if (!isLeft) {
					lVar1 = 0xf9;
				}
				bVar5 = *(bool *)((long)&loco.klass + lVar1);
				if ((((bVar5 != false) && (s.touching == false)) && (this._Muted_k__BackingField == false)) && (fVar13 = UnityEngine_Time.get_time(), s.nextTap <= fVar13)) {
					lVar1 = 0x50;
					if (!isLeft) {
						lVar1 = 0x5c;
					}
					lVar2 = 0x54;
					if (!isLeft) {
						lVar2 = 0x60;
					}
					lVar3 = 0x58;
					if (!isLeft) {
						lVar3 = 100;
					}
					fVar13 = *(float *)((long)&loco.klass + lVar3);
					uVar14 = *(undefined4 *)((long)&loco.klass + lVar2);
					uVar15 = *(undefined4 *)((long)&loco.klass + lVar1);
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					radius = loco.minimumRaycastDistance;
					fVar12 = s.speed1;
					if (s.speed1 <= s.speed2) {
						fVar12 = s.speed2;
					}
					speed = s.speed0;
					if (s.speed0 <= fVar12) {
						speed = fVar12;
					}
					iVar7 = UnityEngine_LayerMask.get_value(&loco.locomotionEnabledLayers);
					UVar16.y = (float)uVar14;
					UVar16.x = (float)uVar15;
					UVar16.z = fVar13;
					bVar6 = Wardraft_Player_HandTapSounds.TryContactSurface(UVar16,radius,0.01,iVar7,&iStack_84,&pUStack_90,method_01);
					iVar7 = iStack_84;
					pMVar8 = (ulong)bVar6;
					if (bVar6) {
						if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						position.y = (float)uVar14;
						position.x = (float)uVar15;
						position.z = fVar13;
						bVar6 = Wardraft_Audio_SurfaceAudio.PlayTap(iVar7,position,speed,false);
					}
					else {
						bVar6 = false;
					}
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Player_HandTapSounds.LocalTap;
					if (pSVar9 != null) {
						(*(code *)pSVar9.invoke_impl) (pSVar9.method_code,isLeft,pMVar8,iStack_84,pUStack_90,pSVar9.method);
						method_00 = pMVar8;
					}
					if (bVar6 != false) {
						if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar4 = Wardraft_Player_HandTapSounds_TypeInfo;
						pWVar10 = Wardraft_Player_HandTapSounds_TypeInfo.static_fields;
						if (isLeft) {
							pWVar10.LocalLeftTaps = pWVar10.LocalLeftTaps + 1;
						}
						else {
							pWVar10.LocalRightTaps = pWVar10.LocalRightTaps + 1;
						}
						if (this.isFallback != false) {
							if ((pWVar4._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar10 = Wardraft_Player_HandTapSounds_TypeInfo.static_fields;
							}
							pWVar10.FallbackTaps = pWVar10.FallbackTaps + 1;
						}
					}
					if (this.hapticMinSpeed <= speed) {
						Wardraft_Player_HandTapSounds.Haptic(this,isLeft,speed,method_00);
					}
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					x = Wardraft_Audio_SurfaceAudio.Get();
					fVar13 = UnityEngine_Time.get_time();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar6) {
						if (x == null) goto LAB_02aafbfc;
						fVar12 = x.tapCooldown;
					}
					else {
						fVar12 = 0.12;
					}
					s.nextTap = fVar13 + fVar12;
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar11 = Wardraft_Player_HandTapSounds.LocalHandContact;
					if (pSVar11 != null) {
						(*(code *)pSVar11.invoke_impl)(speed,pSVar11.method_code,isLeft,pSVar11.method);
					}
				}
				s.touching = bVar5;
			}
			return;
		}
		LAB_02aafbfc:
		ThrowNullReferenceException();
	}

	private void StepRemote(ref HandTapSounds.HandState s, bool isLeft, Player loco, float dt)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Audio_SurfaceAudio_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		GorillaLocomotion_Player_o *method_01;
		float fVar7;
		undefined4 uVar8;
		float fVar9;
		undefined4 uVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o palm;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Collider_o *pUStack_88;
		int iStack_74;

		method_01 = loco;
		iStack_74 = 0;
		pUStack_88 = 0x0;
		if (this.rig != null) {
			__this_00 = Wardraft_Player_PlayerModelRig.HandController(this.rig,isLeft);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar4) {
				if ((loco == null) || (__this_00 == null)) goto LAB_02ab008c;
				lVar1 = 0xf0;
				if (!isLeft) {
					lVar1 = 0xe4;
				}
				lVar2 = 0xec;
				if (!isLeft) {
					lVar2 = 0xe0;
				}
				lVar3 = 0xe8;
				if (!isLeft) {
					lVar3 = 0xdc;
				}
				fVar7 = *(float *)((long)&loco.klass + lVar1);
				uVar8 = *(undefined4 *)((long)&loco.klass + lVar2);
				uVar10 = *(undefined4 *)((long)&loco.klass + lVar3);
				UVar14 = UnityEngine_Transform.get_position(__this_00);
				rotation = UnityEngine_Transform.get_rotation(__this_00);
				UVar15.y = (float)uVar8;
				UVar15.x = (float)uVar10;
				UVar15.z = fVar7;
				UVar15 = UnityEngine_Quaternion.op_Multiply(rotation,UVar15);
				fVar7 = UVar14.x + UVar15.x;
				fVar9 = UVar14.y + UVar15.y;
				fVar11 = UVar14.z + UVar15.z;
				method_00 = extraout_x1;
				if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				UVar14.y = fVar9;
				UVar14.x = fVar7;
				UVar14.z = fVar11;
				Wardraft_Player_HandTapSounds.Track(s,UVar14,dt,method_00);
				fVar12 = loco.minimumRaycastDistance;
				fVar13 = this.remoteContactSkin;
				iVar6 = UnityEngine_LayerMask.get_value(&loco.locomotionEnabledLayers);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				position.y = fVar9;
				position.x = fVar7;
				position.z = fVar11;
				bVar4 = UnityEngine_Physics.CheckSphere(position,fVar12 + fVar13,iVar6,1);
				if ((((bVar4) && (s.touching == false)) && (this._Muted_k__BackingField == false)) && (fVar12 = UnityEngine_Time.get_time(), s.nextTap <= fVar12)) {
					fVar12 = loco.minimumRaycastDistance;
					fVar13 = this.remoteContactSkin;
					iVar6 = UnityEngine_LayerMask.get_value(&loco.locomotionEnabledLayers);
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo);
					}
					palm.y = fVar9;
					palm.x = fVar7;
					palm.z = fVar11;
					bVar5 = Wardraft_Player_HandTapSounds.TryContactSurface(palm,fVar12,fVar13 + 0.01,iVar6,&iStack_74,&pUStack_88, method_01);
					iVar6 = iStack_74;
					if (bVar5) {
						if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar12 = s.speed1;
						if (s.speed1 <= s.speed2) {
							fVar12 = s.speed2;
						}
						fVar13 = s.speed0;
						if (s.speed0 <= fVar12) {
							fVar13 = fVar12;
						}
						if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						position_00.y = fVar9;
						position_00.x = fVar7;
						position_00.z = fVar11;
						Wardraft_Audio_SurfaceAudio.PlayTap(iVar6,position_00,fVar13,true);
					}
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					x = Wardraft_Audio_SurfaceAudio.Get();
					fVar7 = UnityEngine_Time.get_time();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar5) {
						if (x == null) goto LAB_02ab008c;
						fVar9 = x.tapCooldown;
					}
					else {
						fVar9 = 0.12;
					}
					s.nextTap = fVar7 + fVar9;
				}
				s.touching = bVar4;
			}
			return;
		}
		LAB_02ab008c:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static void add_LocalTap(Action<bool, bool, SurfaceType, Collider> value)
	{
		System_Action_bool__bool__SurfaceType__Collider__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_bool__bool__SurfaceType__Collider__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_bool__bool__SurfaceType__Collider__o *a;

		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
		}
		a = Wardraft_Player_HandTapSounds.LocalTap;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<bool,_bool,_SurfaceType,_Collider>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<bool,_bool,_SurfaceType,_Collider>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Player_HandTapSounds.LocalTap,lVar4, a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_LocalTap(Action<bool, bool, SurfaceType, Collider> value)
	{
		System_Action_bool__bool__SurfaceType__Collider__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_bool__bool__SurfaceType__Collider__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_bool__bool__SurfaceType__Collider__o *source;

		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
		}
		source = Wardraft_Player_HandTapSounds.LocalTap;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<bool,_bool,_SurfaceType,_Collider>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<bool,_bool,_SurfaceType,_Collider>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Player_HandTapSounds.LocalTap,lVar4, source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public static bool TryContactSurface(Vector3 palm, float radius, float skin, int mask, out SurfaceType surface, out Collider contact)
	{
		bool bVar1;
		uint uVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		ulong uVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Collider_array *pUVar6;
		float fVar7;
		float fVar8;

		*surface = 1;
		*contact = 0x0;
		func_0x026009b8(contact,0);
		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar6 = Wardraft_Player_HandTapSounds.overlap;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		uVar2 = UnityEngine_Physics.OverlapSphereNonAlloc(palm,radius + skin,pUVar6,mask,1);
		if (0 < (int)uVar2) {
			uVar4 = 0;
			fVar8 = 3.4028235e+38;
			method_00 = extraout_x1;
			do {
				if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				pUVar6 = Wardraft_Player_HandTapSounds.overlap;
				if (pUVar6 == null) goto LAB_02ab0408;
				if ((uint)pUVar6.Length <= uVar4) {
		LAB_02ab040c:
					ThrowIndexOutOfRangeException();
				}
				fVar7 = Wardraft_Player_HandTapSounds.DistanceTo(pUVar6[uVar4],palm,radius + skin,method_00);
				method_00 = extraout_x1_01;
				if (fVar7 < fVar8) {
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar6 = Wardraft_Player_HandTapSounds.overlap;
					if (pUVar6 == null) goto LAB_02ab0408;
					if ((uint)pUVar6.Length <= uVar4) goto LAB_02ab040c;
					*contact = pUVar6[uVar4];
					func_0x026009b8(contact);
					method_00 = extraout_x1_02;
					fVar8 = fVar7;
				}
				uVar4 = uVar4 + 1;
			} while (uVar2 != uVar4);
		}
		pUVar5 = *contact;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (bVar1) {
			return false;
		}
		if (*contact != null) {
			pUVar5 =  UnityEngine_Component.GetComponentInParent<object>(*contact,  Method_UnityEngine_Component_GetComponentInParent<ImpactSurface>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
			if (bVar1) {
				return false;
			}
			if (pUVar5 != null) {
				iVar3 = (*pUVar5.klass[1]._1.image)(palm.x,palm.y,palm.z,pUVar5,pUVar5.klass[1]._1.gc_desc);
				*surface = iVar3;
				return true;
			}
		}
		LAB_02ab0408:
		ThrowNullReferenceException();
	}

	private static float DistanceTo(Collider c, Vector3 p, float reach)
	{
		uint uVar1;
		UnityEngine_TerrainCollider_c UVar2;
		bool bVar3;
		UnityEngine_Collider_c *pUVar4;
		ulong uVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_TerrainCollider_c UVar7;
		UnityEngine_Vector3_array *pUVar8;
		ulong uVar9;
		float *pfVar10;
		undefined8 uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		undefined4 uVar18;
		undefined8 uVar17;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Ray_o UStack_120;
		UnityEngine_Ray_o UStack_108;
		UnityEngine_RaycastHit_o UStack_f0;
		UnityEngine_RaycastHit_o UStack_c0;

		fVar13 = p.z;
		fVar14 = p.y;
		fVar19 = p.x;
		UStack_c0.m_UV.y = 0.0;
		UStack_c0.m_Collider = 0;
		UStack_c0.m_UV.x = 0.0;
		UStack_c0.m_Point.z = 0.0;
		UStack_c0.m_Normal.x = 0.0;
		UStack_c0.m_Point.x = 0.0;
		UStack_c0.m_Point.y = 0.0;
		UStack_c0.m_FaceID = 0;
		UStack_c0.m_Distance = 0.0;
		UStack_c0.m_Normal.y = 0.0;
		UStack_c0.m_Normal.z = 0.0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		if (c != null) {
			pUVar4 = c.klass;
			UVar7 = (UnityEngine_TerrainCollider_c)(pUVar4._2).naturalAligment;
			UVar2 = (UnityEngine_TerrainCollider_c)(UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
			if (((((byte)UVar2 <= (byte)UVar7) && ((pUVar4._2).typeHierarchy[(ulong)(byte)UVar2 - 1] == UnityEngine_BoxCollider_TypeInfo)) || ((UVar2 = (UnityEngine_TerrainCollider_c) (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment, (byte)UVar2 <= (byte)UVar7 && ((pUVar4._2).typeHierarchy[(ulong)(byte)UVar2 - 1] == UnityEngine_SphereCollider_TypeInfo)))) || ((UVar2 = (UnityEngine_TerrainCollider_c) (UnityEngine_CapsuleCollider_TypeInfo._2).naturalAligment, (byte)UVar2 <= (byte)UVar7 && ((pUVar4._2).typeHierarchy[(ulong)(byte)UVar2 - 1] == UnityEngine_CapsuleCollider_TypeInfo)))) {
		LAB_02ab0a64:
				UVar25 = UnityEngine_Collider.ClosestPoint(c,p);
				fVar19 = UVar25.x - fVar19;
				fVar13 = UVar25.z - fVar13;
				fVar14 = UVar25.y - fVar14;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return SQRT(fVar13 * fVar13 + fVar19 * fVar19 + fVar14 * fVar14);
			}
			UVar2 = (UnityEngine_TerrainCollider_c)(UnityEngine_MeshCollider_TypeInfo._2).naturalAligment;
			if (((byte)UVar2 <= (byte)UVar7) && ((pUVar4._2).typeHierarchy[(ulong)(byte)UVar2 - 1] == UnityEngine_MeshCollider_TypeInfo)) {
				bVar3 = UnityEngine_MeshCollider.get_convex(c);
				if (bVar3) goto LAB_02ab0a64;
				pUVar4 = c.klass;
				UVar7 = (UnityEngine_TerrainCollider_c)(pUVar4._2).naturalAligment;
			}
			if (((byte)UnityEngine_TerrainCollider_TypeInfo[0x130] <= (byte)UVar7) && ((pUVar4._2).typeHierarchy[(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] == UnityEngine_TerrainCollider_TypeInfo)) {
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar16 = (pUVar6.upVector).x;
				uVar18 = (pUVar6.upVector).y;
				fVar15 = (pUVar6.upVector).z;
				if (cRam0000000005e09130 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09130 = '\x01';
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				uVar21 = (pUVar6.downVector).x;
				uVar23 = (pUVar6.downVector).y;
				fVar24 = (pUVar6.downVector).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar17._0_4_ = fVar19 + (float)uVar16;
				uVar17._4_4_ = fVar14 + (float)uVar18;
				UStack_108.m_Direction.z = SQRT(fVar24 * fVar24 + (float)uVar21 * (float)uVar21 + (float)uVar23 * (float)uVar23);
				if (UStack_108.m_Direction.z <= 1e-05) {
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					UStack_108.m_Direction.x = (pUVar6.zeroVector).x;
					UStack_108.m_Direction.y = (pUVar6.zeroVector).y;
					UStack_108.m_Direction.z = (pUVar6.zeroVector).z;
				}
				else {
					UStack_108.m_Direction.x = (float)uVar21 / UStack_108.m_Direction.z;
					UStack_108.m_Direction.y = (float)uVar23 / UStack_108.m_Direction.z;
					UStack_108.m_Direction.z = fVar24 / UStack_108.m_Direction.z;
				}
				UStack_108.m_Origin._0_8_ = uVar17;
				UStack_108.m_Origin.z = fVar13 + fVar15;
				bVar3 = UnityEngine_Collider.Raycast(c,&UStack_108,&UStack_c0,2.0);
				if (!bVar3) {
					return reach;
				}
				UVar25 = UnityEngine_RaycastHit.get_point(&UStack_c0);
				fVar14 = fVar14 - UVar25.y;
				if (0.0 < fVar14) {
					return fVar14;
				}
				return 0.0;
			}
		}
		if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar8 = Wardraft_Player_HandTapSounds.Probe;
		if (pUVar8 != null) {
			fVar15 = reach;
			if (0 < (int)pUVar8.Length) {
				uVar9 = 0;
				uVar5 = pUVar8.Length & 0xffffffff;
				pfVar10 = &pUVar8[0].z;
				do {
					uVar20 = ((pfVar10 + -2)).x;
					uVar22 = ((pfVar10 + -2)).y;
					fVar24 = *pfVar10;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar12 = SQRT(fVar24 * fVar24 + (float)uVar20 * (float)uVar20 + (float)uVar22 * (float)uVar22);
					if (fVar12 <= 1e-05) {
						pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar11._0_4_ = (pUVar6.zeroVector).x;
						uVar11._4_4_ = (pUVar6.zeroVector).y;
						fVar24 = (pUVar6.zeroVector).z;
					}
					else {
						uVar11._0_4_ = (float)uVar20 / fVar12;
						uVar11._4_4_ = (float)uVar22 / fVar12;
						fVar24 = fVar24 / fVar12;
					}
					if (c == null) goto LAB_02ab0e1c;
					UStack_120.m_Origin.x = fVar19;
					UStack_120.m_Origin.y = fVar14;
					UStack_120.m_Origin.z = fVar13;
					UStack_120.m_Direction._0_8_ = uVar11;
					UStack_120.m_Direction.z = fVar24;
					bVar3 = UnityEngine_Collider.Raycast(c,&UStack_120,&UStack_f0,reach);
					if ((bVar3) && (fVar24 = UnityEngine_RaycastHit.get_distance(&UStack_f0), fVar24 <= fVar15)) {
						fVar15 = fVar24;
					}
					uVar1 = (uint)pUVar8.Length;
					uVar5 = (ulong)uVar1;
					uVar9 = uVar9 + 1;
					pfVar10 = pfVar10 + 3;
				} while ((long)uVar9 < (long)(int)uVar1);
			}
			return fVar15;
		}
		LAB_02ab0e1c:
		ThrowNullReferenceException();
	}

	private void Haptic(bool isLeft, float speed)
	{
		Il2CppObject *__this_00;
		bool bVar1;
		Wardraft_Audio_SurfaceAudio_o *x;
		System_Collections_Generic_List_HandGrabber__o *__this_01;
		int iVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Audio_SurfaceAudio.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		fVar3 = 3.0;
		if (bVar1) {
			if (x == null) goto LAB_02ab0684;
			fVar3 = x.fullTapSpeed;
		}
		fVar5 = this.hapticMinSpeed;
		fVar4 = 0.0;
		if (fVar5 != fVar3) {
			fVar3 = (speed - fVar5) / (fVar3 - fVar5);
			fVar4 = 0.0;
			if ((0.0 <= fVar3) && (fVar4 = 1.0, fVar3 <= 1.0)) {
				fVar4 = fVar3;
			}
		}
		fVar3 = this.hapticMin;
		fVar5 = this.hapticMax;
		iVar2 = 4;
		if (!isLeft) {
			iVar2 = 5;
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Interaction_HandGrabber.All;
		if (__this_01 != null) {
			if (fVar4 <= 0.0) {
				fVar4 = 0.0;
			}
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_01,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._list = SStack_98._list;
			SStack_80._current = SStack_98._current;
			do {
				do {
					bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
					__this_00 = SStack_80._current;
					if (!bVar1) goto LAB_02ab0654;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				} while (!bVar1);
			} while (*(int *)((long)__this_00 + 0x20) != iVar2);
			Wardraft_Interaction_HandGrabber.Haptic(__this_00,fVar3 + fVar4 * (fVar5 - fVar3), this.hapticDuration);
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_HandTapSounds.LocalHaptics = Wardraft_Player_HandTapSounds.LocalHaptics + 1;
		LAB_02ab0654:
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
			return;
		}
		LAB_02ab0684:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.hapticMax = 0.22;
		this.hapticDuration = 0.025;
		this.remoteContactSkin = 0.012;
		this.hapticMin = 0.06;
		this.hapticMinSpeed = 0.2;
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
		UnityEngine_Collider_array *pUVar4;
		Wardraft_Player_HandTapSounds_StaticFields *pWVar5;

		pUVar4 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0x10);
		Wardraft_Player_HandTapSounds.overlap = pUVar4;
		pWVar5 = Wardraft_Player_HandTapSounds_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

