// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class ArsenalPlatform : MonoBehaviour // TypeDefIndex: 263
{
	// Fields
	[Tooltip("Platform size (m): local X x local Z (the transform sits at its centre, on the deck).")]
	public Vector2 size; // 0x20
	[Tooltip("Height range (m, over the platform) in which the head counts: tall, so jumping on it still counts.")]
	public Vector2 heightRange; // 0x28
	[Tooltip("Seconds the head may be off before it counts as left (re-entering in time keeps it on).")]
	public float grace; // 0x30
	[Tooltip("The platform renderer (its LEDs flash through _Flash).")]
	public Renderer surface; // 0x38
	[CompilerGenerated]
	private static bool <LocalOnPlatform>k__BackingField; // 0x0
	[CompilerGenerated]
	private static Action Left; // 0x8
	private float offSince; // 0x40
	private float flashAt; // 0x44
	private float shownFlash; // 0x48
	private MaterialPropertyBlock mpb; // 0x50
	private static readonly int FlashId; // 0x10

	// Properties
	public static bool LocalOnPlatform { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_LocalOnPlatform()
	{
		if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_ArsenalPlatform. _LocalOnPlatform_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LocalOnPlatform(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_ArsenalPlatform_TypeInfo,method);
		}
		Wardraft_CargoPlane_ArsenalPlatform._LocalOnPlatform_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static void add_Left(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *a;

		if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_ArsenalPlatform_TypeInfo,method);
		}
		a = Wardraft_CargoPlane_ArsenalPlatform.Left;
		do {
			pSVar2 = System_Delegate.Combine(a,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_CargoPlane_ArsenalPlatform.Left, pSVar2,a);
			bVar1 = a != pSVar3;
			a = pSVar3;
		} while (bVar1);
		return;
	}

	[CompilerGenerated]
	public static void remove_Left(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *source;

		if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_ArsenalPlatform_TypeInfo,method);
		}
		source = Wardraft_CargoPlane_ArsenalPlatform.Left;
		do {
			pSVar2 = System_Delegate.Remove(source,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_CargoPlane_ArsenalPlatform.Left, pSVar2,source);
			bVar1 = source != pSVar3;
			source = pSVar3;
		} while (bVar1);
		return;
	}

	public bool Contains(Vector3 world)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o UVar2;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar2 = UnityEngine_Transform.InverseTransformPoint(__this_00,world);
			if ((((this.size).x * 0.5 < ABS(UVar2.x)) || ((this.size).y * 0.5 < ABS(UVar2.z))) || (UVar2.y < (this.heightRange).x)) {
				bVar1 = false;
			}
			else {
				bVar1 = UVar2.y <= (this.heightRange).y;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	public void Flash()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_unscaledTime();
		this.flashAt = fVar1;
		return;
	}

	private void Start()
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		UnityEngine_Renderer_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		pUVar2 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
		this.mpb = pUVar2;
		func_0x026009b8(&this.mpb,pUVar2);
		this.shownFlash = 0.0;
		x = this.surface;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar1) && (this.mpb != null)) {
			UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
			pUVar2 = this.mpb;
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar2 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar2,Wardraft_CargoPlane_ArsenalPlatform.FlashId,0.0);
				pUVar3 = this.surface;
				if (pUVar3 != null) {
					pUVar2 = this.mpb;
					if (pcRam0000000005e1a1c0 == (code *)0x0) {
						pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a1c0)(pUVar3,pUVar2);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void OnDisable()
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;

		if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_CargoPlane_ArsenalPlatform._LocalOnPlatform_k__BackingField != false) {
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_03;
			}
			Wardraft_CargoPlane_ArsenalPlatform.SetOn(false,method);
		}
		this.offSince = -1.0;
		return;
	}

	private void Update()
	{
		Wardraft_CargoPlane_ArsenalPlatform_c *pWVar1;
		bool bVar2;
		UnityEngine_Renderer_o *pUVar3;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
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
		MethodInfo *method_01;
		UnityEngine_Object_o *x_00;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o world;

		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			world = UnityEngine_Transform.get_position(__this_00);
			bVar2 = Wardraft_CargoPlane_ArsenalPlatform.Contains(this,world,method_00);
			fVar5 = UnityEngine_Time.get_unscaledTime();
			method_01 = extraout_x1;
			if (!bVar2) goto LAB_02cab3a4;
			this.offSince = -1.0;
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_00;
			}
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_02;
			}
			if (Wardraft_CargoPlane_ArsenalPlatform. _LocalOnPlatform_k__BackingField != false) goto LAB_02cab434;
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_03;
			}
			bVar2 = true;
		}
		else {
			fVar5 = UnityEngine_Time.get_unscaledTime();
			method_01 = extraout_x1_04;
		LAB_02cab3a4:
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_05;
			}
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_07;
			}
			pWVar1 = Wardraft_CargoPlane_ArsenalPlatform_TypeInfo;
			if (Wardraft_CargoPlane_ArsenalPlatform. _LocalOnPlatform_k__BackingField == false) goto LAB_02cab434;
			if (this.offSince < 0.0) {
				this.offSince = fVar5;
				goto LAB_02cab434;
			}
			if (fVar5 - this.offSince < this.grace) goto LAB_02cab434;
			this.offSince = -1.0;
			if ((pWVar1._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_08;
			}
			bVar2 = false;
		}
		Wardraft_CargoPlane_ArsenalPlatform.SetOn(bVar2,method_01);
		LAB_02cab434:
		fVar5 = fVar5 - this.flashAt;
		fVar6 = fVar5 / -0.35 + 1.0;
		if (fVar6 < 0.0) {
			fVar6 = 0.0;
		}
		fVar5 = (float)func_0x05699af0(fVar5 * 40.0);
		fVar6 = fVar6 * (ABS(fVar5) * 0.4 + 0.6);
		if (ABS(fVar6 - this.shownFlash) <= 0.003) {
			return;
		}
		this.shownFlash = fVar6;
		x_00 = this.surface;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,null);
		if ((!bVar2) && (this.mpb != null)) {
			UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
			pUVar4 = this.mpb;
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar4 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar4,Wardraft_CargoPlane_ArsenalPlatform.FlashId,fVar6);
				pUVar3 = this.surface;
				if (pUVar3 != null) {
					pUVar4 = this.mpb;
					if (pcRam0000000005e1a1c0 == (code *)0x0) {
						pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a1c0)(pUVar3,pUVar4);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void ApplyFlash(float f)
	{
		bool bVar1;
		UnityEngine_Renderer_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar3;

		this.shownFlash = f;
		x = this.surface;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar1) && (this.mpb != null)) {
			UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
			pUVar3 = this.mpb;
			if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar3 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar3,Wardraft_CargoPlane_ArsenalPlatform.FlashId,f);
				pUVar2 = this.surface;
				if (pUVar2 != null) {
					pUVar3 = this.mpb;
					if (pcRam0000000005e1a1c0 == (code *)0x0) {
						pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a1c0)(pUVar2,pUVar3);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private static void SetOn(bool on)
	{
		Wardraft_CargoPlane_ArsenalPlatform_c *pWVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_CargoPlane_ArsenalPlatform_StaticFields *pWVar2;
		System_Action_o *pSVar3;

		if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_ArsenalPlatform_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_ArsenalPlatform_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_ArsenalPlatform_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar1 = Wardraft_CargoPlane_ArsenalPlatform_TypeInfo;
		pWVar2 = Wardraft_CargoPlane_ArsenalPlatform_TypeInfo.static_fields;
		pWVar2._LocalOnPlatform_k__BackingField = on;
		if (!on) {
			if ((pWVar1._2).cctor_finished == 0) {
				func_0x02600b6c(pWVar1,method);
				pWVar2 = Wardraft_CargoPlane_ArsenalPlatform_TypeInfo.static_fields;
			}
			pSVar3 = pWVar2.Left;
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
			}
		}
		return;
	}

	public void .ctor()
	{
		this.grace = 0.5;
		(this.heightRange).x = -0.5;
		(this.heightRange).y = 4.0;
		(this.size).x = 2.16;
		(this.size).y = 3.5;
		this.offSince = -1.0;
		this.flashAt = -10.0;
		this.shownFlash = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_Flash");
		Wardraft_CargoPlane_ArsenalPlatform.FlashId = iVar1;
		return;
	}
}

