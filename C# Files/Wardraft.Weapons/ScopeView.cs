// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[DefaultExecutionOrder(30010)]
public class ScopeView : MonoBehaviour // TypeDefIndex: 146
{
	// Fields
	[SerializeField]
	private Gun gun; // 0x20
	[SerializeField]
	private Renderer eyepiece; // 0x28
	[SerializeField]
	private OpticZero zero; // 0x30
	[SerializeField]
	private float lensRadius; // 0x38
	[SerializeField]
	[Tooltip("Real magnification (4-6x).")]
	private float magnification; // 0x3C
	[SerializeField]
	private int textureSize; // 0x40
	[Tooltip("Nothing nearer than this renders (past the muzzle).")]
	[SerializeField]
	private float nearClip; // 0x44
	[Tooltip("Eye box: on while the head is up to this far BEHIND the eyepiece (generous eye relief)...")]
	[SerializeField]
	private float eyeReliefMax; // 0x48
	[Tooltip("...and up to this far from the scope's axis (the centre eye sits ~32 mm beside the eye that looks in).")]
	[SerializeField]
	private float eyeBoxRadius; // 0x4C
	[SerializeField]
	[Tooltip("...and the head looks along the scope within this angle (deg).")]
	private float eyeBoxAngle; // 0x50
	[SerializeField]
	[Tooltip("Off only when the eye is this much further out than the on limits (no flicker on the edge).")]
	private float hysteresis; // 0x54
	[SerializeField]
	[Tooltip("The FIXED zoom is computed for an eye this far behind the eyepiece (the picture never breathes with the head).")]
	private float nominalEyeRelief; // 0x58
	[Tooltip("1.5x: picture shows while the head is up to this far behind the eyepiece...")]
	[SerializeField]
	private float showReliefMax; // 0x5C
	[SerializeField]
	[Tooltip("...up to this far off the scope axis (m)...")]
	private float showRadius; // 0x60
	[Tooltip("...and looking along the scope within this angle (deg).")]
	[SerializeField]
	private float showAngle; // 0x64
	[Tooltip("1.5x: picture fade in / out time (s).")]
	[SerializeField]
	private float fadeSeconds; // 0x68
	[CompilerGenerated]
	private float <PictureFade>k__BackingField; // 0x6C
	private bool nearOn; // 0x70
	private static readonly int FadeBlockId; // 0x0
	[CompilerGenerated]
	private float <AimWeight>k__BackingField; // 0x74
	public const float AimBlendSeconds = 0.12;
	public static bool InstantWeightForTests; // 0x4
	private static readonly int AxisId; // 0x8
	private static readonly int CentreId; // 0xC
	private Camera cam; // 0x78
	private RenderTexture rt; // 0x80
	private Grabbable grabbable; // 0x88
	private MaterialPropertyBlock block; // 0x90
	private static readonly int MainTexId; // 0x10
	private static readonly int ActiveId; // 0x14
	private static readonly int AimEyeId; // 0x18
	private static readonly int OtherEyeId; // 0x1C
	public readonly SightEye.EyePick EyePick; // 0x98
	[CompilerGenerated]
	private int <AimEyeIndex>k__BackingField; // 0xA0
	public static Transform TestEye; // 0x20
	public static ScopeView TestOnly; // 0x28
	[CompilerGenerated]
	private bool <Active>k__BackingField; // 0xA4
	[CompilerGenerated]
	private bool <AtEye>k__BackingField; // 0xA5
	[Tooltip("Fog through the scope as if everything were this fraction of its real distance away (1 = the true fog; 0.3 = 100 m looks like 30 m).")]
	public static float ScopeFogDistance; // 0x30
	public static float Scope15FogDistance; // 0x34
	public static float ScopeGain; // 0x38
	private static readonly int FogClearId; // 0x3C
	private static readonly int ScopeGainId; // 0x40
	public static Action<Camera> BeginScopeRender; // 0x48
	public static Action<Camera> EndScopeRender; // 0x50
	private bool loggedTrees; // 0xA6
	[CompilerGenerated]
	private int <RenderedFrames>k__BackingField; // 0xA8
	[CompilerGenerated]
	private static Action<Camera> ScopeRendering; // 0x58
	[CompilerGenerated]
	private static Action<Camera> ScopeRendered; // 0x60
	private static Camera sharedCam; // 0x68
	private static RenderTexture sharedRt; // 0x70
	public const float ScopeLodBiasScale = 2;
	public const int SharedTextureSize = 512;
	public const int ScopeMsaa = 4;
	private static RenderTexture sharedMsaa; // 0x78
	[CompilerGenerated]
	private float <LastNearClip>k__BackingField; // 0xAC
	[CompilerGenerated]
	private bool <LastBlind>k__BackingField; // 0xB0
	[CompilerGenerated]
	private int <BlindFrames>k__BackingField; // 0xB4
	public const float WallNearMargin = 0.01;
	public const float MinWallNear = 0.02;
	private float smoothedRelief; // 0xB8
	public const float MinRelief = 0.035;

	// Properties
	public bool GreyWhenAway { get; }
	public float PictureFade { get; set; }
	public float AimWeight { get; set; }
	public int AimEyeIndex { get; set; }
	public bool Active { get; set; }
	public bool AtEye { get; set; }
	public Camera ScopeCamera { get; }
	public float Magnification { get; }
	private float FogDistance { get; }
	public int RenderedFrames { get; set; }
	public float LastNearClip { get; set; }
	public bool LastBlind { get; set; }
	public int BlindFrames { get; set; }
	public float LastRelief { get; }
	public float LensRadius { get; }

	// Methods

	public bool get_GreyWhenAway()
	{
		return this.magnification < 3.0;
	}

	[CompilerGenerated]
	public float get_PictureFade()
	{
		return this._PictureFade_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PictureFade(float value)
	{
		this._PictureFade_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_AimWeight()
	{
		return this._AimWeight_k__BackingField;
	}

	[CompilerGenerated]
	private void set_AimWeight(float value)
	{
		this._AimWeight_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_AimEyeIndex()
	{
		return this._AimEyeIndex_k__BackingField;
	}

	[CompilerGenerated]
	private void set_AimEyeIndex(int value)
	{
		this._AimEyeIndex_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_Active()
	{
		return this._Active_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Active(bool value)
	{
		this._Active_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_AtEye()
	{
		return this._AtEye_k__BackingField;
	}

	[CompilerGenerated]
	private void set_AtEye(bool value)
	{
		this._AtEye_k__BackingField = value;
		return;
	}

	public Camera get_ScopeCamera()
	{
		return this.cam;
	}

	public float get_Magnification()
	{
		return this.magnification;
	}

	public void Setup(Gun g, Renderer lens, OpticZero z, float radius)
	{
		this.gun = g;
		func_0x026009b8();
		this.eyepiece = lens;
		func_0x026009b8(&this.eyepiece,lens);
		this.zero = z;
		func_0x026009b8(&this.zero,z);
		this.lensRadius = radius;
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_Gun_o **ppWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar5;
		Wardraft_Weapons_Gun_o *pWVar6;

		ppWVar4 = &this.gun;
		pWVar6 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar3) {
			pWVar6 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<Gun>__);
			this.gun = pWVar6;
		}
		else {
			pWVar6 = *ppWVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
			pWVar5 = 0x0;
			if (bVar3) {
				pWVar5 =  UnityEngine_Component.GetComponent<object>(*ppWVar4,  Method_UnityEngine_Component_GetComponent<Grabbable>__);
			}
			ppWVar4 = (Wardraft_Weapons_Gun_o **)&this.grabbable;
			*ppWVar4 = pWVar5;
		}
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

	private void OnDisable()
	{
		MethodInfo *in_x3;

		Wardraft_Weapons_ScopeView.SetActive(this,false,0x0,in_x3);
		this._AimWeight_k__BackingField = 0.0;
		this._AtEye_k__BackingField = false;
		return;
	}

	private float get_FogDistance()
	{
		long lVar1;
		MethodInfo *extraout_x1;
		float fVar2;

		fVar2 = this.magnification;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo,method);
		}
		lVar1 = 0x34;
		if (3.0 <= fVar2) {
			lVar1 = 0x30;
		}
		return *(float *)((long)&Wardraft_Weapons_ScopeView.FadeBlockId + lVar1);
	}

	[CompilerGenerated]
	public int get_RenderedFrames()
	{
		return this._RenderedFrames_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RenderedFrames(int value)
	{
		this._RenderedFrames_k__BackingField = value;
		return;
	}

	private static void ApplyWorldLook(Camera c)
	{
		UnityEngine_Color_o value;
		UnityEngine_Camera_o *head;
		UnityEngine_Color_o UStack_28;
		int aiStack_18 [2];

		UStack_28.b = 0.0;
		UStack_28.a = 0.0;
		aiStack_18[0] = 0;
		aiStack_18[1] = 0;
		UStack_28.r = 0.0;
		UStack_28.g = 0.0;
		head = UnityEngine_Camera.get_main();
		Wardraft_CargoPlane_CloudFall.HeadLook(head,aiStack_18 + 1,aiStack_18,&UStack_28);
		if (c != null) {
			UnityEngine_Camera.set_cullingMask(c,aiStack_18[1] & 0xffffefff);
			UnityEngine_Camera.set_clearFlags(c,aiStack_18[0]);
			value.b = UStack_28.b;
			value.a = UStack_28.a;
			value.r = UStack_28.r;
			value.g = UStack_28.g;
			UnityEngine_Camera.set_backgroundColor(c,value);
			return;
		}
		ThrowNullReferenceException();
	}

	private void RenderScope(Camera c)
	{
		System_String_o **ppSVar1;
		int nameID;
		Wardraft_Weapons_ScopeView_c *method_00;
		Il2CppObject *arg0;
		System_String_o *message;
		UnityEngine_Camera_o *extraout_x1;
		UnityEngine_Camera_o *extraout_x1_00;
		UnityEngine_Camera_o *method_01;
		MethodInfo *method_02;
		System_Action_Camera__o *pSVar2;
		float fVar3;
		float fVar4;
		undefined8 uStack_90;
		float *pfStack_88;
		undefined8 *puStack_80;
		undefined8 *puStack_78;
		UnityEngine_Camera_o **ppUStack_70;
		undefined8 *puStack_68;
		undefined8 *puStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		undefined8 uStack_48;
		undefined8 uStack_40;
		float fStack_34;
		UnityEngine_Camera_o *pUStack_28;

		method_01 = c;
		pUStack_28 = c;
		uStack_48 = 0;
		uStack_40 = 0;
		uStack_58 = 0;
		uStack_50 = 0;
		this._RenderedFrames_k__BackingField = this._RenderedFrames_k__BackingField + 1;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_01 = extraout_x1_00;
		}
		Wardraft_Weapons_ScopeView.ApplyWorldLook(c,method_01);
		nameID = Wardraft_Weapons_ScopeView.FogClearId;
		fVar3 = Wardraft_Weapons_ScopeView.get_FogDistance(this,method_02);
		fVar4 = fVar3;
		if (1.0 < fVar3) {
			fVar4 = 1.0;
		}
		fVar4 = 1.0 - fVar4;
		if (fVar3 < 0.0) {
			fVar4 = 1.0;
		}
		UnityEngine_Shader.SetGlobalFloat(nameID,fVar4);
		UnityEngine_Shader.SetGlobalFloat(Wardraft_Weapons_ScopeView.ScopeGainId, Wardraft_Weapons_ScopeView.ScopeGain);
		fStack_34 = UnityEngine_QualitySettings.get_lodBias();
		UnityEngine_QualitySettings.set_lodBias(fStack_34 + fStack_34);
		pfStack_88 = &fStack_34;
		puStack_80 = &uStack_40;
		puStack_78 = &uStack_48;
		ppUStack_70 = &pUStack_28;
		puStack_68 = &uStack_50;
		uStack_90 = 0;
		puStack_60 = &uStack_58;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo);
		}
		pSVar2 = Wardraft_Weapons_ScopeView.BeginScopeRender;
		if (pSVar2 != null) {
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pUStack_28,pSVar2.method);
		}
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo);
		}
		pSVar2 = Wardraft_Weapons_ScopeView.ScopeRendering;
		if (pSVar2 != null) {
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pUStack_28,pSVar2.method);
		}
		if (pUStack_28 != null) {
			UnityEngine_Camera.Render(pUStack_28);
			method_00 = Wardraft_Weapons_ScopeView_TypeInfo;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			Wardraft_Weapons_ScopeView.Resolve(method_00);
			func_0x02290c08(&uStack_90);
			if (this.loggedTrees == false) {
				this.loggedTrees = true;
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uStack_90 = CONCAT44(uStack_90._4_4_, Wardraft_Weapons_ScopeView.ScopeFogDistance);
				arg0 = func_0x02600b74(float_TypeInfo,&uStack_90);
				ppSVar1 = &"off";
				if (Wardraft_Weapons_ScopeView.BeginScopeRender != null) {
					ppSVar1 = &"on";
				}
				message = System_String.Format("[Scope] clear view: fog x{0:F2} distance, full trees hook {1}",arg0,*ppSVar1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(message);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static void add_ScopeRendering(Action<Camera> value)
	{
		System_Action_Camera__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Camera__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_Camera__o *a;

		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo,method);
		}
		a = Wardraft_Weapons_ScopeView.ScopeRendering;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Camera>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Camera>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Weapons_ScopeView.ScopeRendering, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_ScopeRendering(Action<Camera> value)
	{
		System_Action_Camera__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Camera__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_Camera__o *source;

		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo,method);
		}
		source = Wardraft_Weapons_ScopeView.ScopeRendering;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Camera>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Camera>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Weapons_ScopeView.ScopeRendering, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void add_ScopeRendered(Action<Camera> value)
	{
		System_Action_Camera__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Camera__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_Camera__o *a;

		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo,method);
		}
		a = Wardraft_Weapons_ScopeView.ScopeRendered;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Camera>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Camera>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Weapons_ScopeView.ScopeRendered, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_ScopeRendered(Action<Camera> value)
	{
		System_Action_Camera__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Camera__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_Camera__o *source;

		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo,method);
		}
		source = Wardraft_Weapons_ScopeView.ScopeRendered;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Camera>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Camera>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Weapons_ScopeView.ScopeRendered, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public static void Prewarm(Transform from, int size = 320)
	{
		bool bVar1;
		Wardraft_Weapons_ScopeView_c *eye;
		UnityEngine_Camera_o *pUVar2;
		UnityEngine_Transform_o *this;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Weapons_ScopeView_StaticFields *pWVar3;
		System_Action_Camera__o *pSVar4;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;

		eye = Wardraft_Weapons_ScopeView_TypeInfo;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			eye = func_0x02600b6c();
		}
		Wardraft_Weapons_ScopeView.EnsureShared(eye,size,method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(from,null);
		if (bVar1) {
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar2 = Wardraft_Weapons_ScopeView.sharedCam;
			if ((pUVar2 == null) || (this = UnityEngine_Component.get_transform(pUVar2), from == null)) goto LAB_028cc498;
			position = UnityEngine_Transform.get_position(from);
			rotation = UnityEngine_Transform.get_rotation(from);
			if (this == null) goto LAB_028cc498;
			UnityEngine_Transform.SetPositionAndRotation(this,position,rotation);
		}
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar2 = Wardraft_Weapons_ScopeView.sharedCam;
		if (pUVar2 != null) {
			UnityEngine_Camera.set_fieldOfView(pUVar2,4.0);
			Wardraft_Weapons_ScopeView.ApplyWorldLook(Wardraft_Weapons_ScopeView.sharedCam,method_01);
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo);
			}
			pWVar3 = Wardraft_Weapons_ScopeView_TypeInfo.static_fields;
			pSVar4 = pWVar3.ScopeRendering;
			if (pSVar4 != null) {
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo);
					pWVar3 = Wardraft_Weapons_ScopeView_TypeInfo.static_fields;
				}
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pWVar3.sharedCam,pSVar4.method);
			}
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo);
			}
			pUVar2 = Wardraft_Weapons_ScopeView.sharedCam;
			UnityEngine_Camera.Render(pUVar2);
			Wardraft_Weapons_ScopeView.Resolve(method_00);
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Weapons_ScopeView_TypeInfo.static_fields;
			pSVar4 = pWVar3.ScopeRendered;
			if (pSVar4 != null) {
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Weapons_ScopeView_TypeInfo.static_fields;
				}
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pWVar3.sharedCam,pSVar4.method);
			}
			return;
		}
		LAB_028cc498:
		ThrowNullReferenceException();
	}

	private static void Resolve()
	{
		UnityEngine_RenderTexture_o *dest;
		UnityEngine_Texture_o *source;
		bool bVar1;
		UnityEngine_RenderTexture_o *pUVar2;

		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar2 = Wardraft_Weapons_ScopeView.sharedMsaa;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (!bVar1) {
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar2 = Wardraft_Weapons_ScopeView.sharedRt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				pUVar2 = UnityEngine_RenderTexture.get_active();
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo);
				}
				dest = Wardraft_Weapons_ScopeView.sharedRt;
				source =  Wardraft_Weapons_ScopeView.sharedMsaa;
				if ((UnityEngine_Graphics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Graphics.Blit(source,dest);
				if (pcRam0000000005e1a938 == (code *)0x0) {
					pcRam0000000005e1a938 = (code *)func_0x026009d0(&UNK_01167c7a /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a938)(pUVar2);
				return;
			}
		}
		return;
	}

	private static void EnsureShared(Transform eye, int size)
	{
		bool bVar1;
		UnityEngine_RenderTexture_o **ppUVar2;
		UnityEngine_Texture_o *this;
		UnityEngine_Object_o *__this_00;
		UnityEngine_Camera_o **ppUVar3;
		MethodInfo *method_00;
		UnityEngine_Camera_o *pUVar4;
		UnityEngine_RenderTexture_o *pUVar5;

		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Weapons_ScopeView.sharedCam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar5 = Wardraft_Weapons_ScopeView.sharedRt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar1) {
				return;
			}
		}
		if (size < 0x201) {
			size = 0x200;
		}
		pUVar5 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
		UnityEngine_RenderTexture.ctor(pUVar5,size,size,0,7);
		if (pUVar5 != null) {
			UnityEngine_Object.set_name(pUVar5,"ScopeView");
			UnityEngine_RenderTexture.set_antiAliasing(pUVar5,1);
			UnityEngine_RenderTexture.set_useMipMap(pUVar5,true);
			UnityEngine_RenderTexture.set_autoGenerateMips(pUVar5,true);
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar2 = &Wardraft_Weapons_ScopeView.sharedRt;
			*ppUVar2 = pUVar5;
			func_0x026009b8(ppUVar2,pUVar5);
			this = Wardraft_Weapons_ScopeView.sharedRt;
			if (this != null) {
				UnityEngine_Texture.set_filterMode(this,2);
				pUVar5 = Wardraft_Weapons_ScopeView.sharedRt;
				if (pUVar5 != null) {
					UnityEngine_RenderTexture.Create(pUVar5);
					pUVar5 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
					UnityEngine_RenderTexture.ctor(pUVar5,size,size,0x18,7);
					if (pUVar5 != null) {
						UnityEngine_Object.set_name(pUVar5,"ScopeViewMsaa");
						UnityEngine_RenderTexture.set_antiAliasing(pUVar5,4);
						UnityEngine_RenderTexture.set_useMipMap(pUVar5,false);
						ppUVar2 = &Wardraft_Weapons_ScopeView.sharedMsaa;
						*ppUVar2 = pUVar5;
						func_0x026009b8(ppUVar2,pUVar5);
						pUVar5 = Wardraft_Weapons_ScopeView.sharedMsaa;
						if (pUVar5 != null) {
							UnityEngine_RenderTexture.Create(pUVar5);
							__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(__this_00,"[ScopeCamera]");
							if (__this_00 != null) {
								UnityEngine_Object.set_hideFlags(__this_00,0x34);
								if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Application.get_isPlaying();
								if (bVar1) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.DontDestroyOnLoad(__this_00);
								}
								pUVar4 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
								if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo);
								}
								ppUVar3 = &Wardraft_Weapons_ScopeView.sharedCam;
								*ppUVar3 = pUVar4;
								func_0x026009b8(ppUVar3,pUVar4);
								pUVar4 = Wardraft_Weapons_ScopeView.sharedCam;
								if (pUVar4 != null) {
									UnityEngine_Camera.set_targetTexture(pUVar4,Wardraft_Weapons_ScopeView.sharedMsaa);
									pUVar4 = Wardraft_Weapons_ScopeView.sharedCam;
									if (pUVar4 != null) {
										UnityEngine_Camera.set_stereoTargetEye(pUVar4,0);
										pUVar4 = Wardraft_Weapons_ScopeView.sharedCam;
										if (pUVar4 != null) {
											UnityEngine_Camera.set_farClipPlane(pUVar4,1200.0);
											pUVar4 = Wardraft_Weapons_ScopeView.sharedCam;
											if (pUVar4 != null) {
												UnityEngine_Camera.set_allowMSAA(pUVar4,true);
												pUVar4 = Wardraft_Weapons_ScopeView.sharedCam;
												if (pUVar4 != null) {
													UnityEngine_Camera.set_allowHDR(pUVar4,false);
													pUVar4 = Wardraft_Weapons_ScopeView.sharedCam;
													if (pUVar4 != null) {
														UnityEngine_Camera.set_useOcclusionCulling(pUVar4,false);
														Wardraft_Weapons_ScopeView.ApplyWorldLook(Wardraft_Weapons_ScopeView.sharedCam, method_00);
														pUVar4 = Wardraft_Weapons_ScopeView.sharedCam;
														if (pUVar4 != null) {
															if (pcRam0000000005e1ad28 == (code *)0x0) {
																pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
															}
															(*pcRam0000000005e1ad28)(pUVar4,0);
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
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		UnityEngine_Object_o *obj;
		MethodInfo *extraout_x1;
		UnityEngine_Camera_o *pUVar2;
		UnityEngine_RenderTexture_o *pUVar3;
		UnityEngine_Camera_o *y;
		UnityEngine_RenderTexture_o *y_00;

		pUVar2 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = this.cam;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			y = Wardraft_Weapons_ScopeView.sharedCam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,y);
			if (bVar1) {
				if (this.cam == null) goto LAB_028ccb34;
				obj =  UnityEngine_Component.get_gameObject(this.cam);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(obj);
			}
		}
		pUVar3 = this.rt;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar3 = this.rt;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			y_00 = Wardraft_Weapons_ScopeView.sharedRt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,y_00);
			if (bVar1) {
				if (this.rt != null) {
					UnityEngine_RenderTexture.Release(this.rt);
					pUVar3 = this.rt;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pcRam0000000005e1af70 == (code *)0x0) {
						pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
					}
					(*pcRam0000000005e1af70)(0,pUVar3);
					return;
				}
		LAB_028ccb34:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void LateUpdate()
	{
		UnityEngine_Vector3_o axis;
		bool bVar1;
		UnityEngine_Vector4_o *pUVar2;
		UnityEngine_Vector4_o *pUVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_MaterialPropertyBlock_o *pUVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *pMVar10;
		MethodInfo *in_x3;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar11;
		UnityEngine_Vector4_StaticFields *pUVar12;
		Wardraft_Weapons_SightEye_EyePick_o *pWVar13;
		UnityEngine_Transform_o *pUVar14;
		UnityEngine_Transform_o *pUVar15;
		Wardraft_Weapons_ScopeView_o *pWVar16;
		Wardraft_Interaction_Grabbable_o *x;
		Wardraft_Interaction_HandGrabber_o *x_00;
		UnityEngine_Object_o *pUVar17;
		Wardraft_Weapons_Gun_o *pWVar18;
		UnityEngine_MaterialPropertyBlock_o **ppUVar19;
		UnityEngine_Camera_o *pUVar20;
		float fVar21;
		double dVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector4_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o axis_00;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o rear;
		UnityEngine_Vector3_o point;
		UnityEngine_Transform_o *pUStack_b8;
		UnityEngine_Vector3_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;
		MethodInfo aMStack_48 [4];
		float fStack_44;

		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.z = 0.0;
		pUStack_b8 = 0x0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		fStack_44 = 0.0;
		aMStack_48[0] = (MethodInfo)0x0;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo,method);
			method = extraout_x1_00;
		}
		pUVar14 = Wardraft_Weapons_ScopeView.TestEye;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (bVar4) {
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar14 = Wardraft_Weapons_ScopeView.TestEye;
		}
		else {
			pUVar20 = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar20,null);
			pUVar14 = 0x0;
			if (bVar4) {
				pUVar20 = UnityEngine_Camera.get_main();
				if (pUVar20 == null) goto LAB_028cda54;
				pUVar14 = UnityEngine_Component.get_transform(pUVar20);
			}
		}
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar15 = Wardraft_Weapons_ScopeView.TestEye;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar15,null);
		if (bVar4) {
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Weapons_ScopeView.TestOnly;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar16,null);
			if (!bVar4) {
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar16 = Wardraft_Weapons_ScopeView.TestOnly;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar16,this);
				if (!bVar4) goto LAB_028ccd4c;
			}
			bVar4 = true;
		}
		else {
		LAB_028ccd4c:
			x = this.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar4) {
				if (this.grabbable == null) goto LAB_028cda54;
				bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
				if (bVar4) {
					if (this.grabbable == null) goto LAB_028cda54;
					x_00 = this.grabbable._Holder_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
					goto LAB_028ccdc0;
				}
			}
			bVar4 = false;
		}
		LAB_028ccdc0:
		pUVar17 = this.eyepiece;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
		pWVar16 = this;
		if (((bVar5) && (pWVar16 = this.eyepiece, this.eyepiece == null)) || (pUVar15 = UnityEngine_Component.get_transform(pWVar16), pUVar15 == null)) goto LAB_028cda54;
		UVar37 = UnityEngine_Transform.get_position(pUVar15);
		fVar27 = UVar37.z;
		fVar36 = UVar37.y;
		fVar29 = UVar37.x;
		pWVar18 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar18,null);
		pWVar18 = this;
		if (((bVar5) && (pWVar18 = this.gun, this.gun == null)) || (pUVar15 = UnityEngine_Component.get_transform(pWVar18), pUVar15 == null)) goto LAB_028cda54;
		axis_00 = UnityEngine_Transform.get_forward(pUVar15);
		fVar34 = axis_00.z;
		fVar32 = axis_00.y;
		fVar31 = axis_00.x;
		if (bVar4 == false) {
			bVar4 = false;
			bVar1 = false;
			bVar5 = false;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
			if (bVar5) {
				pUVar17 = this.eyepiece;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
				if (bVar5) {
					if (pUVar14 == null) goto LAB_028cda54;
					UVar38 = UnityEngine_Transform.get_position(pUVar14);
					fVar28 = UVar38.x - fVar29;
					fVar30 = UVar38.y - fVar36;
					fVar35 = UVar38.z - fVar27;
					fVar33 = fVar34 * fVar35 + fVar31 * fVar28 + fVar32 * fVar30;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar28 = fVar28 - fVar31 * fVar33;
					fVar30 = fVar30 - fVar32 * fVar33;
					UVar38 = UnityEngine_Transform.get_forward(pUVar14);
					fVar25 = UVar38.z;
					fVar23 = UVar38.y;
					fVar26 = UVar38.x;
					fVar35 = fVar35 - fVar34 * fVar33;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar24 = SQRT((fVar34 * fVar34 + fVar31 * fVar31 + fVar32 * fVar32) * (fVar25 * fVar25 + fVar26 * fVar26 + fVar23 * fVar23));
					fVar21 = 0.0;
					if (1e-15 <= fVar24) {
						fVar24 = (fVar34 * fVar25 + fVar31 * fVar26 + fVar32 * fVar23) / fVar24;
						if (fVar24 < -1.0) {
							fVar24 = -1.0;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar22 = (double)FUN_05699c10((double)fVar24);
						fVar21 = (float)dVar22 * 57.29578;
					}
					fVar33 = -fVar33;
					if (this._AtEye_k__BackingField == false) {
						fVar26 = 1.0;
					}
					else {
						fVar26 = this.hysteresis;
					}
					fVar28 = SQRT(fVar35 * fVar35 + fVar28 * fVar28 + fVar30 * fVar30);
					if (((fVar33 <= fVar26 * -0.02) || (fVar26 * this.eyeReliefMax <= fVar33)) || (fVar26 * this.eyeBoxRadius <= fVar28)) {
						fVar30 = 1.0;
						if (this.nearOn != false) {
							fVar30 = 1.25;
						}
					}
					else {
						fVar30 = 1.0;
						if (this.nearOn != false) {
							fVar30 = 1.25;
						}
						if (fVar21 < fVar26 * this.eyeBoxAngle) {
							bVar1 = true;
							bVar5 = true;
							goto LAB_028cd1c8;
						}
					}
					if ((fVar33 <= fVar30 * -0.03) || (fVar30 * this.showReliefMax <= fVar33)) {
						bVar1 = false;
						bVar5 = false;
					}
					else {
						bVar1 = false;
						if (fVar30 * this.showRadius <= fVar28) {
							bVar5 = false;
						}
						else {
							bVar5 = fVar21 < fVar30 * this.showAngle;
						}
					}
					goto LAB_028cd1c8;
				}
			}
			bVar5 = false;
			bVar1 = false;
			bVar4 = true;
		}
		LAB_028cd1c8:
		this.nearOn = bVar5;
		this._AtEye_k__BackingField = bVar1;
		if (bVar4 == false) {
		LAB_028cd2d4:
			this._PictureFade_k__BackingField = 0.0;
			Wardraft_Weapons_ScopeView.SetActive(this,false,pUVar14,in_x3);
		LAB_028cd2e8:
			bVar4 = false;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar14,null);
			if (!bVar4) goto LAB_028cd2d4;
			pUVar17 = this.eyepiece;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar17,null);
			if (!bVar4) goto LAB_028cd2d4;
			if (this.magnification < 3.0) {
				fVar28 = this._PictureFade_k__BackingField;
				fVar33 = 1.0;
				if (bVar5 == false) {
					fVar33 = 0.0;
				}
				fVar35 = UnityEngine_Time.get_deltaTime();
				fVar30 = this.fadeSeconds;
				if (this.fadeSeconds <= 0.01) {
					fVar30 = 0.01;
				}
				fVar35 = fVar35 / fVar30;
				fVar30 = fVar35;
				if (fVar33 - fVar28 < 0.0) {
					fVar30 = -fVar35;
				}
				fVar30 = fVar28 + fVar30;
				if (ABS(fVar33 - fVar28) <= fVar35) {
					fVar30 = fVar33;
				}
				this._PictureFade_k__BackingField = fVar30;
				Wardraft_Weapons_ScopeView.SetActive(this,0.0 < fVar30,pUVar14,in_x3);
				if (0.0 < fVar30) goto LAB_028cd9b0;
				goto LAB_028cd2e8;
			}
			this._PictureFade_k__BackingField = 1.0;
			Wardraft_Weapons_ScopeView.SetActive(this,true,pUVar14,in_x3);
		LAB_028cd9b0:
			ppUVar19 = &this.block;
			if (*ppUVar19 == null) {
				pUVar9 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
				UnityEngine_MaterialPropertyBlock.ctor(pUVar9);
				*ppUVar19 = pUVar9;
				func_0x026009b8(ppUVar19,pUVar9);
			}
			if (this.eyepiece == null) goto LAB_028cda54;
			UnityEngine_Renderer.GetPropertyBlock(this.eyepiece,*ppUVar19);
			pUVar9 = *ppUVar19;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar9 == null) goto LAB_028cda54;
			UnityEngine_MaterialPropertyBlock.SetFloat(pUVar9,Wardraft_Weapons_ScopeView.FadeBlockId, this._PictureFade_k__BackingField);
			if (this.eyepiece == null) goto LAB_028cda54;
			UnityEngine_Renderer.SetPropertyBlock(this.eyepiece,*ppUVar19);
			bVar4 = true;
		}
		fVar33 = UnityEngine_Time.get_deltaTime();
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar15 = Wardraft_Weapons_ScopeView.TestEye;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar15,null);
		if (bVar5) {
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Weapons_ScopeView.InstantWeightForTests == false) goto LAB_028cd370;
			fVar35 = 1.0;
			if (!bVar1) {
				fVar35 = 0.0;
			}
		}
		else {
		LAB_028cd370:
			fVar28 = this._AimWeight_k__BackingField;
			fVar30 = 1.0;
			if (!bVar1) {
				fVar30 = 0.0;
			}
			fVar33 = fVar33 / 0.12;
			fVar35 = fVar33;
			if (fVar30 - fVar28 < 0.0) {
				fVar35 = -fVar33;
			}
			fVar35 = fVar28 + fVar35;
			if (ABS(fVar30 - fVar28) <= fVar33) {
				fVar35 = fVar30;
			}
		}
		this._AimWeight_k__BackingField = fVar35;
		if (bVar1) {
			if (!bVar4) {
				return;
			}
		}
		else {
			this._AimEyeIndex_k__BackingField = -1;
			if (!bVar4) {
				return;
			}
			if ((3.0 <= this.magnification) && (iVar6 = UnityEngine_Time.get_frameCount(), 0x55555554 < iVar6 * -0x55555555 + 0x2aaaaaaaU)) {
				return;
			}
		}
		if (this.gun != null) {
			pUVar15 = UnityEngine_Component.get_transform(this.gun);
			if (this.gun != null) {
				method_01 = aMStack_48;
				bVar4 = Wardraft_Weapons_Gun.SightLine(this.gun,&UStack_a0,&UStack_b0,(byte *)method_01,&pUStack_b8);
				if (bVar4) {
					if (pUVar15 == null) goto LAB_028cda54;
					UVar38 = UnityEngine_Transform.TransformDirection(pUVar15,UStack_b0.x,UStack_b0.y,UStack_b0.z);
					fVar34 = UVar38.z;
					fVar32 = UVar38.y;
					fVar31 = UVar38.x;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar33 = SQRT(fVar34 * fVar34 + fVar31 * fVar31 + fVar32 * fVar32);
					if (fVar33 <= 1e-05) {
						pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar31 = (pUVar11.zeroVector).x;
						fVar32 = (pUVar11.zeroVector).y;
						fVar34 = (pUVar11.zeroVector).z;
					}
					else {
						fVar31 = fVar31 / fVar33;
						fVar32 = fVar32 / fVar33;
						fVar34 = fVar34 / fVar33;
					}
					UVar38 = UnityEngine_Transform.TransformPoint(pUVar15,UStack_a0.x,UStack_a0.y,UStack_a0.z);
					fVar27 = fVar34 * (fVar27 - UVar38.z) + fVar31 * (fVar29 - UVar38.x) + fVar32 * (fVar36 - UVar38.y);
					fVar29 = UVar38.x + fVar31 * fVar27;
					fVar36 = UVar38.y + fVar32 * fVar27;
					fVar27 = UVar38.z + fVar34 * fVar27;
				}
				if ((this.cam != null) && (pUVar8 = UnityEngine_Component.get_transform(this.cam), pUVar8 != null)) {
					UVar38.y = fVar36;
					UVar38.x = fVar29;
					UVar38.z = fVar27;
					UnityEngine_Transform.set_position(pUVar8,UVar38);
					if ((this.cam != null) && (pUVar8 = UnityEngine_Component.get_transform(this.cam), pUVar15 != null)) {
						UVar38 = UnityEngine_Transform.get_up(pUVar15);
						forward.y = fVar32;
						forward.x = fVar31;
						forward.z = fVar34;
						value = UnityEngine_Quaternion.LookRotation(forward,UVar38);
						if (pUVar8 != null) {
							UnityEngine_Transform.set_rotation(pUVar8,value);
							ppUVar19 = &this.block;
							if (*ppUVar19 == null) {
								pUVar9 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
								UnityEngine_MaterialPropertyBlock.ctor(pUVar9);
								*ppUVar19 = pUVar9;
								func_0x026009b8(ppUVar19,pUVar9);
							}
							if (this.eyepiece != null) {
								UnityEngine_Renderer.GetPropertyBlock(this.eyepiece,*ppUVar19);
								pUVar9 = *ppUVar19;
								if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar9 != null) {
									value_00.y = fVar32;
									value_00.x = fVar31;
									value_00.w = 1.0;
									value_00.z = fVar34;
									UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,Wardraft_Weapons_ScopeView.AxisId, value_00);
									if (this.block != null) {
										value_01.w = this.lensRadius;
										value_01.y = fVar36;
										value_01.x = fVar29;
										value_01.z = fVar27;
										UnityEngine_MaterialPropertyBlock.SetVector(this.block, Wardraft_Weapons_ScopeView.CentreId,value_01);
										if (this.EyePick != null) {
											point.z = fVar27 + fVar34 * 0.1;
											point.y = fVar36 + fVar32 * 0.1;
											point.x = fVar29 + fVar31 * 0.1;
											axis.y = fVar32;
											axis.x = fVar31;
											axis.z = fVar34;
											rear.y = fVar36;
											rear.x = fVar29;
											rear.z = fVar27;
											iVar7 = Wardraft_Weapons_SightEye_EyePick.Update(this.EyePick,rear,point,axis,method_00);
											this._AimEyeIndex_k__BackingField = iVar7;
											pUVar9 = this.block;
											iVar6 = Wardraft_Weapons_ScopeView.AimEyeId;
											if (iVar7 < 0) {
												pUVar12 = UnityEngine_Vector4_TypeInfo.static_fields;
												fVar31 = (pUVar12.zeroVector).w;
												pUVar2 = &pUVar12.zeroVector;
												pUVar3 = &pUVar12.zeroVector;
											}
											else {
												pWVar13 = this.EyePick;
												if (pWVar13 == null) goto LAB_028cda54;
												pUVar12 = (UnityEngine_Vector4_StaticFields *) &pWVar13._AimEye_k__BackingField;
												pUVar2 = &pWVar13._AimEye_k__BackingField;
												pUVar3 = &pWVar13._AimEye_k__BackingField;
												fVar31 = 1.0;
											}
											if (pUVar9 != null) {
												value_02.x = (pUVar12.zeroVector).x;
												value_02.y = pUVar2.y;
												value_02.z = pUVar3.z;
												value_02.w = fVar31;
												UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,iVar6,value_02);
												pUVar9 = *ppUVar19;
												if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												iVar6 = Wardraft_Weapons_ScopeView.OtherEyeId;
												if (iVar7 < 0) {
													pUVar12 = UnityEngine_Vector4_TypeInfo.static_fields;
													fVar31 = (pUVar12.zeroVector).w;
													pUVar2 = &pUVar12.zeroVector;
													pUVar3 = &pUVar12.zeroVector;
												}
												else {
													pWVar13 = this.EyePick;
													if (pWVar13 == null) goto LAB_028cda54;
													pUVar12 = (UnityEngine_Vector4_StaticFields *) &pWVar13._OtherEye_k__BackingField;
													pUVar2 = &pWVar13._OtherEye_k__BackingField;
													pUVar3 = &pWVar13._OtherEye_k__BackingField;
													fVar31 = 1.0;
												}
												if (pUVar9 != null) {
													value_03.x = (pUVar12.zeroVector).x;
													value_03.y = pUVar2.y;
													value_03.z = pUVar3.z;
													value_03.w = fVar31;
													UnityEngine_MaterialPropertyBlock.SetVector(pUVar9,iVar6,value_03);
													if (this.eyepiece != null) {
														pMVar10 = 0x0;
														UnityEngine_Renderer.SetPropertyBlock(this.eyepiece,this.block);
														fVar31 = Wardraft_Weapons_ScopeView.MeasuredRelief(this,pUVar14,UVar37,axis_00,pMVar10);
														pUVar20 = this.cam;
														if (fVar31 <= 0.035) {
															fVar31 = 0.035;
														}
														fVar31 = (float)func_0x05699be0(this.lensRadius / fVar31);
														if (pUVar20 != null) {
															fVar32 = ((fVar31 + fVar31) * 57.29578) / this.magnification;
															fVar31 = fVar32;
															if (40.0 < fVar32) {
																fVar31 = 40.0;
															}
															if (fVar32 < 0.5) {
																fVar31 = 0.5;
															}
															UnityEngine_Camera.set_fieldOfView(pUVar20,fVar31);
															fStack_44 = this.nearClip;
															if (this.cam != null) {
																pUVar15 = UnityEngine_Component.get_transform(this.cam);
																if (this.cam != null) {
																	fVar31 = UnityEngine_Camera.get_fieldOfView(this.cam);
																	if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	pMVar10 = &fStack_44;
																	UVar37.y = fVar36;
																	UVar37.x = fVar29;
																	UVar37.z = fVar27;
																	bVar4 = Wardraft_Weapons_ScopeView.WallClip(pUVar14,UVar37,pUVar15,fVar31,(float *)pMVar10, method_01);
																	this._LastBlind_k__BackingField = bVar4;
																	this._LastNearClip_k__BackingField = fStack_44;
																	if (this.cam != null) {
																		UnityEngine_Camera.set_nearClipPlane(this.cam,fStack_44);
																		if (bVar4) {
																			Wardraft_Weapons_ScopeView.RenderBlind(this,this.cam,pMVar10);
																		}
																		else {
																			Wardraft_Weapons_ScopeView.RenderScope(this,this.cam,pMVar10);
																		}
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
						}
					}
				}
			}
		}
		LAB_028cda54:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public float get_LastNearClip()
	{
		return this._LastNearClip_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastNearClip(float value)
	{
		this._LastNearClip_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_LastBlind()
	{
		return this._LastBlind_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastBlind(bool value)
	{
		this._LastBlind_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_BlindFrames()
	{
		return this._BlindFrames_k__BackingField;
	}

	[CompilerGenerated]
	private void set_BlindFrames(int value)
	{
		this._BlindFrames_k__BackingField = value;
		return;
	}

	public static bool WallClip(Transform eye, Vector3 lens, Transform view, float fovDegrees, ref float near)
	{
		bool bVar1;
		int layerMask;
		UnityEngine_Transform_o *method_00;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Vector3_o dir_01;

		method_00 = eye;
		pWVar2 = Wardraft_Weapons_MuzzleCheckSettings.Get(method_00);
		if (pWVar2 != null) {
			layerMask = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar2.worldLayers).m_Mask);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(eye,null);
			if (bVar1) {
				if (eye == null) goto LAB_028ce638;
				UVar13 = UnityEngine_Transform.get_position(eye);
				fVar7 = lens.z - UVar13.z;
				fVar4 = lens.x - UVar13.x;
				fVar5 = lens.y - UVar13.y;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar10 = SQRT(fVar7 * fVar7 + fVar4 * fVar4 + fVar5 * fVar5);
				if (0.0001 < fVar10) {
					UVar13 = UnityEngine_Transform.get_position(eye);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UVar14.y = fVar5 / fVar10;
					UVar14.x = fVar4 / fVar10;
					UVar14.z = fVar7 / fVar10;
					bVar1 = UnityEngine_Physics.Raycast(UVar13,UVar14,fVar10,layerMask,1);
					if (bVar1) {
						return true;
					}
				}
			}
			fVar4 = fovDegrees * 0.5 * 0.017453292;
			if (fovDegrees < 0.1) {
				fVar4 = 0.0008726646;
			}
			fVar4 = (float)func_0x05699b60(0x432a0000,fVar4);
			if (view != null) {
				UVar13 = UnityEngine_Transform.get_forward(view);
				UVar14 = UnityEngine_Transform.get_right(view);
				fVar5 = fVar4 * UVar14.x;
				fVar3 = fVar4 * UVar14.y;
				fVar10 = fVar4 * UVar14.z;
				UVar14 = UnityEngine_Transform.get_up(view);
				fVar11 = *_near_;
				fVar7 = fVar4 * UVar14.x;
				fVar6 = fVar4 * UVar14.y;
				fVar4 = fVar4 * UVar14.z;
				method_01 = extraout_x1;
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_01 = extraout_x1_00;
				}
				fVar11 = Wardraft_Weapons_ScopeView.NearestDepth(lens,UVar13,fVar11,layerMask,method_01);
				fVar12 = UVar13.x + fVar5;
				fVar8 = UVar13.y + fVar3;
				dir.x = fVar12 + fVar7;
				dir.y = fVar8 + fVar6;
				fVar9 = UVar13.z + fVar10;
				dir.z = fVar9 + fVar4;
				fVar11 = Wardraft_Weapons_ScopeView.NearestDepth(lens,dir,fVar11,layerMask,method_02);
				dir_00.x = fVar12 - fVar7;
				dir_00.y = fVar8 - fVar6;
				dir_00.z = fVar9 - fVar4;
				fVar11 = Wardraft_Weapons_ScopeView.NearestDepth(lens,dir_00,fVar11,layerMask,method_03);
				fVar5 = UVar13.x - fVar5;
				fVar3 = UVar13.y - fVar3;
				dir_01.x = fVar5 + fVar7;
				dir_01.y = fVar3 + fVar6;
				fVar10 = UVar13.z - fVar10;
				dir_01.z = fVar10 + fVar4;
				fVar11 = Wardraft_Weapons_ScopeView.NearestDepth(lens,dir_01,fVar11,layerMask,method_04);
				UVar13.x = fVar5 - fVar7;
				UVar13.y = fVar3 - fVar6;
				UVar13.z = fVar10 - fVar4;
				fVar4 = Wardraft_Weapons_ScopeView.NearestDepth(lens,UVar13,fVar11,layerMask,method_05);
				if (fVar4 < *_near_) {
					fVar5 = fVar4 + -0.01;
					if (fVar4 + -0.01 <= 0.02) {
						fVar5 = 0.02;
					}
					*_near_ = fVar5;
				}
				return false;
			}
		}
		LAB_028ce638:
		ThrowNullReferenceException();
	}

	private static float NearestDepth(Vector3 from, Vector3 dir, float best, int mask)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o direction;
		UnityEngine_RaycastHit_o UStack_90;

		fVar4 = dir.z;
		fVar3 = dir.y;
		fVar2 = dir.x;
		UStack_90.m_UV.y = 0.0;
		UStack_90.m_Collider = 0;
		UStack_90.m_UV.x = 0.0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		UStack_90.m_FaceID = 0;
		UStack_90.m_Distance = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar5 = SQRT(fVar4 * fVar4 + fVar2 * fVar2 + fVar3 * fVar3);
		if (1e-06 <= fVar5) {
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			direction.y = fVar3 / fVar5;
			direction.x = fVar2 / fVar5;
			direction.z = fVar4 / fVar5;
			bVar1 = UnityEngine_Physics.Raycast(from,direction,&UStack_90,fVar5 * best,mask,1);
			if (bVar1) {
				fVar2 = UnityEngine_RaycastHit.get_distance(&UStack_90);
				if (fVar2 / fVar5 <= best) {
					best = fVar2 / fVar5;
				}
			}
		}
		return best;
	}

	private void RenderBlind(Camera c)
	{
		UnityEngine_Texture_o *source;
		bool bVar1;
		UnityEngine_RenderTexture_o *pUVar2;
		UnityEngine_RenderTexture_o *pUVar3;

		this._BlindFrames_k__BackingField = this._BlindFrames_k__BackingField + 1;
		pUVar2 = UnityEngine_RenderTexture.get_active();
		pUVar3 = UnityEngine_Camera.get_targetTexture(c);
		UnityEngine_RenderTexture.set_active(pUVar3);
		UnityEngine_GL.Clear(true,true,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
		UnityEngine_RenderTexture.set_active(pUVar2);
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar2 = Wardraft_Weapons_ScopeView.sharedMsaa;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (!bVar1) {
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar2 = Wardraft_Weapons_ScopeView.sharedRt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				pUVar2 = UnityEngine_RenderTexture.get_active();
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo);
				}
				pUVar3 = Wardraft_Weapons_ScopeView.sharedRt;
				source =  Wardraft_Weapons_ScopeView.sharedMsaa;
				if ((UnityEngine_Graphics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Graphics.Blit(source,pUVar3);
				if (pcRam0000000005e1a938 == (code *)0x0) {
					pcRam0000000005e1a938 = (code *)func_0x026009d0(&UNK_01167c7a /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a938)(pUVar2);
				return;
			}
		}
		return;
	}

	private float MeasuredRelief(Transform eye, Vector3 lensPos, Vector3 axis)
	{
		bool bVar1;
		UnityEngine_Transform_o *x;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(eye,null);
		if (bVar1) {
			UVar5 = UnityEngine_Transform.get_position(eye);
			fVar2 = -(axis.z * (UVar5.z - lensPos.z) + axis.x * (UVar5.x - lensPos.x) + axis.y * (UVar5.y - lensPos.y));
		}
		else {
			fVar2 = this.nominalEyeRelief;
		}
		fVar3 = this.eyeReliefMax * this.hysteresis;
		if (fVar2 <= fVar3) {
			fVar3 = fVar2;
		}
		if (fVar2 < 0.035) {
			fVar3 = 0.035;
		}
		if (0.0 <= this.smoothedRelief) {
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Weapons_ScopeView.TestEye;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				fVar4 = this.smoothedRelief;
				fVar2 = UnityEngine_Time.get_deltaTime();
				fVar2 = (float)func_0x05699b80(fVar2 / -0.06);
				fVar2 = 1.0 - fVar2;
				if (fVar2 < 0.0) {
					fVar2 = 0.0;
				}
				fVar3 = fVar4 + (fVar3 - fVar4) * fVar2;
			}
		}
		this.smoothedRelief = fVar3;
		return fVar3;
	}

	public float FovFor(float relief)
	{
		float fVar1;
		float fVar2;

		if (relief <= 0.035) {
			relief = 0.035;
		}
		fVar1 = (float)func_0x05699be0(this.lensRadius / relief);
		fVar2 = ((fVar1 + fVar1) * 57.29578) / this.magnification;
		fVar1 = fVar2;
		if (40.0 < fVar2) {
			fVar1 = 40.0;
		}
		if (fVar2 < 0.5) {
			fVar1 = 0.5;
		}
		return fVar1;
	}

	public float get_LastRelief()
	{
		return this.smoothedRelief;
	}

	public float get_LensRadius()
	{
		return this.lensRadius;
	}

	private void SetActive(bool on, Transform eye)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_Object_array *args;
		long lVar3;
		System_String_o *str2;
		Il2CppObject *pIVar4;
		UnityEngine_Material_o *pUVar5;
		UnityEngine_Shader_o *__this_00;
		System_String_o *pSVar6;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		undefined8 uVar8;
		UnityEngine_Transform_o *eye_00;
		MethodInfo *method_00;
		UnityEngine_Camera_o *pUVar9;
		UnityEngine_MaterialPropertyBlock_o **ppUVar10;
		System_String_o *pSVar11;
		UnityEngine_RenderTexture_o *pUVar12;
		UnityEngine_Object_o *pUVar13;
		float value;
		undefined1 auStack_48 [4];
		undefined4 uStack_44;

		uStack_44 = 0;
		if (!on) {
			this.smoothedRelief = -1.0;
		}
		if ((this._Active_k__BackingField != false) == on) {
			pUVar9 = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
			if (bVar2) {
				return;
			}
			if (!on) {
				return;
			}
		}
		this._Active_k__BackingField = on;
		if (on) {
			pUVar9 = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pUVar9,null);
			if (bVar2) {
				Wardraft_Weapons_ScopeView.Create(this,eye_00,method_00);
			}
		}
		pUVar9 = this.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (bVar2) {
			if (this.cam == null) goto LAB_028cb934;
			UnityEngine_Behaviour.set_enabled(this.cam,false);
		}
		args = func_0x02600adc(object___TypeInfo,4);
		pSVar6 = "[Scope] {0} (rt {1}, camera {2}, lens shader {3})";
		ppSVar1 = &"ON";
		if (!on) {
			ppSVar1 = &"off";
		}
		if (args == null) goto LAB_028cb934;
		pSVar11 = *ppSVar1;
		if ((pSVar11 != null) && (lVar3 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_028cb93c:
			uVar8 = func_0x02600cac();
			FUN_02600b5c(uVar8,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pSVar11;
			func_0x026009b8(args.m_Items,pSVar11);
			pUVar12 = this.rt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
			pSVar11 = "none";
			if (bVar2) {
				pUVar12 = this.rt;
				if (pUVar12 == null) goto LAB_028cb934;
				uStack_44 = (*(pUVar12.klass.vtable)._4_get_width.methodPtr) (pUVar12,(pUVar12.klass.vtable)._4_get_width.method);
				pSVar11 = System_Int32.ToString((int)&uStack_44);
				pUVar12 = this.rt;
				if (pUVar12 == null) goto LAB_028cb934;
				uStack_44 = (*(pUVar12.klass.vtable)._6_get_height.methodPtr) (pUVar12,(pUVar12.klass.vtable)._6_get_height.method);
				str2 = System_Int32.ToString((int)&uStack_44);
				pSVar11 = System_String.Concat(pSVar11,"x",str2);
			}
			if ((pSVar11 != null) && (lVar3 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_028cb93c;
			if ((uint)args.Length < 2) goto LAB_028cb938;
			args[1] = pSVar11;
			func_0x026009b8(args.m_Items + 1,pSVar11);
			pUVar9 = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
			if (bVar2) {
				if (this.cam == null) goto LAB_028cb934;
				auStack_48[0] = UnityEngine_Behaviour.get_enabled(this.cam);
			}
			else {
				auStack_48[0] = false;
			}
			pIVar4 = func_0x02600b74(bool_TypeInfo,auStack_48);
			if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_028cb93c;
			if ((uint)args.Length < 3) goto LAB_028cb938;
			args[2] = pIVar4;
			func_0x026009b8(args.m_Items + 2,pIVar4);
			pUVar13 = this.eyepiece;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
			pSVar11 = "none";
			if (bVar2) {
				if (((this.eyepiece == null) || (pUVar5 = UnityEngine_Renderer.get_sharedMaterial(this.eyepiece), pUVar5 == null)) || (pUVar13 =  UnityEngine_Material.get_shader(pUVar5), pUVar13 == null)) goto LAB_028cb934;
				pSVar11 = UnityEngine_Object.get_name(pUVar13);
				if (((this.eyepiece == null) || (pUVar5 = UnityEngine_Renderer.get_sharedMaterial(this.eyepiece), pUVar5 == null)) || (__this_00 = UnityEngine_Material.get_shader(pUVar5), __this_00 == null)) goto LAB_028cb934;
				bVar2 = UnityEngine_Shader.get_isSupported(__this_00);
				ppSVar1 = &" supported";
				if (!bVar2) {
					ppSVar1 = &" NOT SUPPORTED";
				}
				pSVar11 = System_String.Concat(pSVar11,*ppSVar1);
			}
			if ((pSVar11 != null) && (lVar3 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_028cb93c;
			if (3 < (uint)args.Length) {
				args[3] = pSVar11;
				func_0x026009b8(args.m_Items + 3,pSVar11);
				pSVar6 = System_String.Format(pSVar6,args);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar6);
				pUVar13 = this.eyepiece;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
				if (bVar2) {
					return;
				}
				ppUVar10 = &this.block;
				if (*ppUVar10 == null) {
					pUVar7 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
					UnityEngine_MaterialPropertyBlock.ctor(pUVar7);
					*ppUVar10 = pUVar7;
					func_0x026009b8(ppUVar10,pUVar7);
				}
				if (this.eyepiece != null) {
					UnityEngine_Renderer.GetPropertyBlock(this.eyepiece,*ppUVar10);
					pUVar7 = *ppUVar10;
					if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar7 != null) {
						value = 1.0;
						if (!on) {
							value = 0.0;
						}
						UnityEngine_MaterialPropertyBlock.SetFloat(pUVar7,Wardraft_Weapons_ScopeView.ActiveId,value);
						pUVar12 = this.rt;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (bVar2) {
							pUVar7 = *ppUVar10;
							if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pUVar7 == null) goto LAB_028cb934;
							UnityEngine_MaterialPropertyBlock.SetTexture(pUVar7,Wardraft_Weapons_ScopeView.MainTexId, this.rt);
						}
						if (this.eyepiece != null) {
							UnityEngine_Renderer.SetPropertyBlock(this.eyepiece,*ppUVar10);
							return;
						}
					}
				}
		LAB_028cb934:
				ThrowNullReferenceException();
			}
		}
		LAB_028cb938:
		ThrowIndexOutOfRangeException();
	}

	private void Create(Transform eye)
	{
		int size;
		Wardraft_Weapons_ScopeView_c *eye_00;
		UnityEngine_Camera_o *pUVar1;
		UnityEngine_Transform_o *extraout_x1;
		UnityEngine_Camera_o **ppUVar2;

		size = this.textureSize;
		eye_00 = Wardraft_Weapons_ScopeView_TypeInfo;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			eye_00 =  func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo,eye);
		}
		Wardraft_Weapons_ScopeView.EnsureShared(eye_00,size,method);
		ppUVar2 = &this.cam;
		*ppUVar2 = Wardraft_Weapons_ScopeView.sharedCam;
		func_0x026009b8(ppUVar2);
		this.rt = Wardraft_Weapons_ScopeView.sharedRt;
		func_0x026009b8();
		if (*ppUVar2 != null) {
			UnityEngine_Camera.set_nearClipPlane(*ppUVar2,this.nearClip);
			pUVar1 = this.cam;
			if (pUVar1 != null) {
				if (pcRam0000000005e1ad28 == (code *)0x0) {
					pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				(*pcRam0000000005e1ad28)(pUVar1,0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		Wardraft_Weapons_SightEye_EyePick_o *__this_00;
		MethodInfo *extraout_x1;

		this.textureSize = 0x140;
		this.lensRadius = 0.0108;
		this.magnification = 5.0;
		this.eyeBoxRadius = 0.065;
		this.eyeBoxAngle = 40.0;
		this.nearClip = 1.35;
		this.eyeReliefMax = 0.24;
		this.showReliefMax = 0.42;
		this.showRadius = 0.13;
		this.hysteresis = 1.3;
		this.nominalEyeRelief = 0.07;
		this.showAngle = 58.0;
		this.fadeSeconds = 0.2;
		__this_00 =  func_0x02600c80(Wardraft_Weapons_SightEye_EyePick_TypeInfo,method);
		__this_00._Eye_k__BackingField = -1;
		__this_00._Angle_k__BackingField = 180.0;
		System_Object.ctor(__this_00);
		this.EyePick = __this_00;
		func_0x026009b8(&this.EyePick,__this_00);
		this._AimEyeIndex_k__BackingField = -1;
		this.smoothedRelief = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;
		Wardraft_Weapons_ScopeView_StaticFields *pWVar2;

		iVar1 = UnityEngine_Shader.PropertyToID("_Active");
		pWVar2 = Wardraft_Weapons_ScopeView_TypeInfo.static_fields;
		pWVar2.FadeBlockId = iVar1;
		pWVar2.InstantWeightForTests = true;
		iVar1 = UnityEngine_Shader.PropertyToID("_ScopeAxis");
		Wardraft_Weapons_ScopeView.AxisId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_ScopeCentre");
		Wardraft_Weapons_ScopeView.CentreId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_MainTex");
		Wardraft_Weapons_ScopeView.MainTexId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Active");
		Wardraft_Weapons_ScopeView.ActiveId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_AimEye");
		Wardraft_Weapons_ScopeView.AimEyeId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_OtherEye");
		pWVar2 = Wardraft_Weapons_ScopeView_TypeInfo.static_fields;
		pWVar2.OtherEyeId = iVar1;
		pWVar2.ScopeFogDistance = 0.3;
		pWVar2.Scope15FogDistance = 0.3;
		pWVar2.ScopeGain = 1.6;
		iVar1 = UnityEngine_Shader.PropertyToID("_WD_FogClear");
		Wardraft_Weapons_ScopeView.FogClearId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_WD_ScopeGain");
		Wardraft_Weapons_ScopeView.ScopeGainId = iVar1;
		return;
	}
}

