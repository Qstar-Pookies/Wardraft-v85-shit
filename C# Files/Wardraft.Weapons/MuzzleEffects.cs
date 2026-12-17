// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class MuzzleEffects : MonoBehaviour // TypeDefIndex: 138
{
	// Fields
	[SerializeField]
	private Transform flash; // 0x20
	[SerializeField]
	private Light flashLight; // 0x28
	[SerializeField]
	private ParticleSystem smoke; // 0x30
	private float flashOffTime; // 0x38
	private float heat; // 0x3C
	private float smokeAccumulator; // 0x40
	private GunData lastData; // 0x48
	[CompilerGenerated]
	private int <Plays>k__BackingField; // 0x50
	public static int ExcludedLayers; // 0x0
	public static float MaxLightRange; // 0x4

	// Properties
	public Transform Flash { get; }
	public bool FlashShowing { get; }
	public int Plays { get; set; }

	// Methods

	public Transform get_Flash()
	{
		return this.flash;
	}

	public bool get_FlashShowing()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;

		x = this.flash;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.flash != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.flash), pUVar3 != null)) {
				if (pcRam0000000005e1ae10 == (code *)0x0) {
					pcRam0000000005e1ae10 = (code *)func_0x026009d0(&UNK_011614ed /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				uVar2 = (*pcRam0000000005e1ae10)(pUVar3);
				return (bool)uVar2;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	[CompilerGenerated]
	public int get_Plays()
	{
		return this._Plays_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Plays(int value)
	{
		this._Plays_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		uint uVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;
		UnityEngine_Light_o *pUVar4;

		x = this.flash;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if ((this.flash == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.flash), __this_00 == null)) goto LAB_028c52a4;
			UnityEngine_GameObject.SetActive(__this_00,false);
		}
		pUVar4 = this.flashLight;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar2) {
			return;
		}
		if (this.flashLight != null) {
			UnityEngine_Behaviour.set_enabled(this.flashLight,false);
			pUVar4 = this.flashLight;
			if (pUVar4 != null) {
				uVar3 = UnityEngine_Light.get_cullingMask(pUVar4);
				if ((Wardraft_Weapons_MuzzleEffects_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_MuzzleEffects_TypeInfo);
				}
				uVar1 = Wardraft_Weapons_MuzzleEffects.ExcludedLayers;
				if (pcRam0000000005e1a568 == (code *)0x0) {
					pcRam0000000005e1a568 = (code *)func_0x026009d0(&UNK_0116b1d8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1751607628} */);
				}
				(*pcRam0000000005e1a568)(pUVar4,uVar3 & (uVar1 ^ 0xffffffff));
				return;
			}
		}
		LAB_028c52a4:
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;
		UnityEngine_Light_o *x_00;

		x = this.flash;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.flash == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.flash), __this_00 == null)) goto LAB_028c5370;
			UnityEngine_GameObject.SetActive(__this_00,false);
		}
		x_00 = this.flashLight;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar1) {
			if (this.flashLight == null) {
		LAB_028c5370:
				ThrowNullReferenceException();
			}
			UnityEngine_Behaviour.set_enabled(this.flashLight,false);
		}
		this.heat = 0.0;
		return;
	}

	public void Play(GunData data)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Light_o *pUVar4;
		UnityEngine_Object_o *x;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o value_00;

		this.lastData = data;
		func_0x026009b8(&this.lastData,data);
		this._Plays_k__BackingField = this._Plays_k__BackingField + 1;
		pUVar3 = this.flash;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			if (data == null) goto LAB_028c5630;
			value.x = UnityEngine_Random.Range((data.muzzleFlashSize).x,(data.muzzleFlashSize).y);
			fVar5 = UnityEngine_Random.Range(0.8,1.3);
			if (this.flash == null) goto LAB_028c5630;
			value.z = value.x * fVar5;
			value.y = value.x;
			UnityEngine_Transform.set_localScale(this.flash,value);
			pUVar3 = this.flash;
			fVar5 = UnityEngine_Random.Range(0.0,360.0);
			auVar1._4_8_ = 0;
			auVar1._0_4_ = fVar5 * 0.017453292;
			value_00 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x40));
			if (pUVar3 == null) goto LAB_028c5630;
			UnityEngine_Transform.set_localRotation(pUVar3,value_00);
			if ((this.flash == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.flash), __this_00 == null)) goto LAB_028c5630;
			UnityEngine_GameObject.SetActive(__this_00,true);
		}
		pUVar4 = this.flashLight;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar2) {
			if (data == null) goto LAB_028c5630;
			fVar5 = data.muzzleLightIntensity;
			if (0.0 < fVar5) {
				pUVar4 = this.flashLight;
				fVar6 = UnityEngine_Random.Range(0.8,1.2);
				if (pUVar4 == null) goto LAB_028c5630;
				UnityEngine_Light.set_intensity(pUVar4,fVar5 * fVar6);
				pUVar4 = this.flashLight;
				if ((Wardraft_Weapons_MuzzleEffects_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar5 = data.muzzleLightRange;
				fVar6 = Wardraft_Weapons_MuzzleEffects.MaxLightRange;
				if (0.0 < fVar6) {
					if ((Wardraft_Weapons_MuzzleEffects_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						fVar6 = Wardraft_Weapons_MuzzleEffects.MaxLightRange;
					}
					if (fVar6 <= fVar5) {
						fVar5 = fVar6;
					}
				}
				if (pUVar4 == null) goto LAB_028c5630;
				UnityEngine_Light.set_range(pUVar4,fVar5);
				if (this.flashLight == null) goto LAB_028c5630;
				UnityEngine_Behaviour.set_enabled(this.flashLight,true);
			}
			fVar5 = UnityEngine_Time.get_time();
		}
		else {
			fVar5 = UnityEngine_Time.get_time();
			if (data == null) goto LAB_028c5630;
		}
		x = this.smoke;
		this.flashOffTime = fVar5 + data.muzzleFlashDuration;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if ((bVar2) && (0 < data.smokePerShot)) {
			if (this.smoke == null) {
		LAB_028c5630:
				ThrowNullReferenceException();
			}
			UnityEngine_ParticleSystem.Emit(this.smoke,data.smokePerShot);
		}
		fVar5 = (float)NEON_fminnm(this.heat + data.smokeHeatPerShot,0x3f800000);
		this.heat = fVar5;
		return;
	}

	private void Update()
	{
		int count;
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *x;
		UnityEngine_Light_o *x_00;
		Wardraft_Weapons_GunData_o *x_01;
		UnityEngine_Object_o *x_02;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		fVar3 = UnityEngine_Time.get_time();
		if (this.flashOffTime <= fVar3) {
			x = this.flash;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if ((this.flash == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.flash), pUVar2 == null)) goto LAB_028c5844;
				bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
				if (bVar1) {
					if ((this.flash == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.flash), pUVar2 == null)) goto LAB_028c5844;
					UnityEngine_GameObject.SetActive(pUVar2,false);
				}
			}
			x_00 = this.flashLight;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				if (this.flashLight == null) goto LAB_028c5844;
				bVar1 = UnityEngine_Behaviour.get_enabled(this.flashLight);
				if (bVar1) {
					if (this.flashLight == null) goto LAB_028c5844;
					UnityEngine_Behaviour.set_enabled(this.flashLight,false);
				}
			}
		}
		x_01 = this.lastData;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_01,null);
		if ((bVar1) || (fVar3 = this.heat, fVar3 <= 0.0)) {
			return;
		}
		if (this.lastData != null) {
			fVar5 = this.smokeAccumulator;
			fVar6 = this.lastData.smokeLingerRate;
			fVar4 = UnityEngine_Time.get_deltaTime();
			fVar5 = fVar5 + fVar3 * fVar6 * fVar4;
			count = -0x80000000;
			if (fVar5 != INFINITY) {
				count = (int)fVar5;
			}
			this.smokeAccumulator = fVar5;
			if (0 < count) {
				x_02 = this.smoke;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_02,null);
				if (bVar1) {
					if (this.smoke == null) goto LAB_028c5844;
					UnityEngine_ParticleSystem.Emit(this.smoke,count);
					this.smokeAccumulator = this.smokeAccumulator - (float)count;
				}
			}
			if (this.lastData != null) {
				fVar4 = this.heat;
				fVar5 = this.lastData.smokeCoolRate;
				fVar3 = UnityEngine_Time.get_deltaTime();
				fVar4 = fVar4 - fVar5 * fVar3;
				if (fVar4 <= 0.0) {
					fVar4 = 0.0;
				}
				this.heat = fVar4;
				return;
			}
		}
		LAB_028c5844:
		ThrowNullReferenceException();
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
		Wardraft_Weapons_MuzzleEffects_StaticFields *pWVar1;

		pWVar1 = Wardraft_Weapons_MuzzleEffects_TypeInfo.static_fields;
		pWVar1.ExcludedLayers = 0x6400;
		pWVar1.MaxLightRange = 0.0;
		return;
	}
}

