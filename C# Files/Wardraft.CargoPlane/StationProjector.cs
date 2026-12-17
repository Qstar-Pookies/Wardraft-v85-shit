// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class StationProjector : MonoBehaviour // TypeDefIndex: 346
{
	// Fields
	public Transform ringA; // 0x20
	public Transform ringB; // 0x28
	public Renderer ringGlowA; // 0x30
	public Renderer ringGlowB; // 0x38
	public float ringSpeedA; // 0x40
	public float ringSpeedB; // 0x44
	public Renderer cone; // 0x48
	public ParticleSystem motes; // 0x50
	public Color ringColour; // 0x58
	[Tooltip("(v4) The console's blinking indicator LEDs (2 additive renderers, blinking out of step; always on, idle too).")]
	public Renderer[] blinkers; // 0x68
	public float[] blinkPeriods; // 0x70
	private int blinkState; // 0x78
	public float IdleBeam; // 0x7C
	[CompilerGenerated]
	private float <SpinMultiplier>k__BackingField; // 0x80
	[CompilerGenerated]
	private float <ConeAlpha>k__BackingField; // 0x84
	[CompilerGenerated]
	private float <RingGlow>k__BackingField; // 0x88
	private MaterialPropertyBlock mpb; // 0x90
	private static readonly int AlphaId; // 0x0
	private static readonly int TintId; // 0x4
	private float shownCone; // 0x98
	private float shownGlow; // 0x9C
	private const float BlendSeconds = 0.25;
	private const float IdleGlow = 0.18;
	private bool closing; // 0xA0
	private float blendLeft; // 0xA4
	private float fromSpin; // 0xA8
	private float fromCone; // 0xAC
	private float fromGlow; // 0xB0
	private static readonly Color LedOn; // 0x8
	private static readonly Color LedOff; // 0x18

	// Properties
	public float SpinMultiplier { get; set; }
	public float ConeAlpha { get; set; }
	public float RingGlow { get; set; }
	public bool Closing { get; }

	// Methods

	[CompilerGenerated]
	public float get_SpinMultiplier()
	{
		return this._SpinMultiplier_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SpinMultiplier(float value)
	{
		this._SpinMultiplier_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_ConeAlpha()
	{
		return this._ConeAlpha_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ConeAlpha(float value)
	{
		this._ConeAlpha_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_RingGlow()
	{
		return this._RingGlow_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RingGlow(float value)
	{
		this._RingGlow_k__BackingField = value;
		return;
	}

	private void Start()
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		Wardraft_CargoPlane_StationProjector_o *__this_00;
		UnityEngine_Renderer_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		UnityEngine_Object_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Color_o value;
		float fStack_34;

		pUVar2 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
		this.mpb = pUVar2;
		func_0x026009b8(&this.mpb,pUVar2);
		__this_00 = this;
		fStack_34 = 0.0;
		Wardraft_CargoPlane_StationProjector.Compute(__this_00,0.0,0.0,(float *)&stack0xffffffffffffffec,(float *)&stack0xffffffffffffffe8, &fStack_34,in_x4);
		fVar7 = this.blendLeft;
		fVar5 = 0.0;
		fVar6 = 0.0;
		if (0.0 < fVar7) {
			fVar5 = UnityEngine_Time.get_deltaTime();
			fVar7 = fVar7 - fVar5;
			if (fVar7 <= 0.0) {
				fVar7 = 0.0;
			}
			this.blendLeft = fVar7;
			fVar7 = fVar7 * -4.0 + 1.0;
			if (fVar7 < 0.0) {
				fVar7 = 0.0;
			}
			fVar6 = this.fromSpin + (0.0 - this.fromSpin) * fVar7;
			fVar5 = this.fromCone + (0.0 - this.fromCone) * fVar7;
			fStack_34 = this.fromGlow + fVar7 * (fStack_34 - this.fromGlow);
		}
		this.closing = false;
		if (fVar5 <= this.IdleBeam) {
			fVar5 = this.IdleBeam;
		}
		this._SpinMultiplier_k__BackingField = fVar6;
		this._ConeAlpha_k__BackingField = fVar5;
		this._RingGlow_k__BackingField = fStack_34;
		pUVar4 = this.motes;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.motes == null) {
		LAB_026f1e98:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_ParticleSystem.get_isPlaying(this.motes);
			if (bVar1) {
				if (this.motes == null) goto LAB_026f1e98;
				UnityEngine_ParticleSystem.Stop(this.motes,true,1);
			}
		}
		if (this.mpb != null) {
			pUVar4 = this.cone;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if ((bVar1) && (fVar5 = this._ConeAlpha_k__BackingField, 0.002 < ABS(fVar5 - this.shownCone))) {
				this.shownCone = fVar5;
				if (this.cone == null) goto LAB_026f22e0;
				UnityEngine_Renderer.set_enabled(this.cone,0.001 < fVar5);
				if (this.mpb == null) goto LAB_026f22e0;
				UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
				pUVar2 = this.mpb;
				if ((Wardraft_CargoPlane_StationProjector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar2 == null) goto LAB_026f22e0;
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar2,Wardraft_CargoPlane_StationProjector.AlphaId, this._ConeAlpha_k__BackingField);
				if (this.cone == null) goto LAB_026f22e0;
				UnityEngine_Renderer.SetPropertyBlock(this.cone,this.mpb);
			}
			if (0.002 < ABS(this._RingGlow_k__BackingField - this.shownGlow)) {
				this.shownGlow = this._RingGlow_k__BackingField;
				if (this.mpb != null) {
					UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
					pUVar2 = this.mpb;
					if ((Wardraft_CargoPlane_StationProjector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar2 != null) {
						fVar5 = this._RingGlow_k__BackingField * 0.5;
						value.a = fVar5 * (this.ringColour).a;
						value.b = fVar5 * (this.ringColour).b;
						value.g = fVar5 * (this.ringColour).g;
						value.r = fVar5 * (this.ringColour).r;
						UnityEngine_MaterialPropertyBlock.SetColor(pUVar2,Wardraft_CargoPlane_StationProjector.TintId, value);
						pUVar4 = this.ringGlowA;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
						if (bVar1) {
							if (this.ringGlowA == null) goto LAB_026f22e0;
							UnityEngine_Renderer.SetPropertyBlock(this.ringGlowA,this.mpb);
						}
						pUVar4 = this.ringGlowB;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
						if (!bVar1) {
							return;
						}
						pUVar3 = this.ringGlowB;
						if (pUVar3 != null) {
							pUVar2 = this.mpb;
							if (pcRam0000000005e1a1c0 == (code *)0x0) {
								pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam0000000005e1a1c0)(pUVar3,pUVar2);
							return;
						}
					}
				}
		LAB_026f22e0:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void Drive(float t, float scanGlow)
	{
		bool bVar1;
		Wardraft_CargoPlane_StationProjector_o *__this_00;
		UnityEngine_ParticleSystem_o *__this_01;
		UnityEngine_Renderer_o *pUVar2;
		MethodInfo *in_x4;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Color_o value;
		float fStack_34;

		__this_00 = this;
		fStack_34 = 0.0;
		Wardraft_CargoPlane_StationProjector.Compute(__this_00,t,scanGlow,(float *)&stack0xffffffffffffffec, (float *)&stack0xffffffffffffffe8,&fStack_34,in_x4);
		fVar7 = this.blendLeft;
		fVar5 = 0.0;
		fVar6 = 0.0;
		if (0.0 < fVar7) {
			fVar5 = UnityEngine_Time.get_deltaTime();
			fVar7 = fVar7 - fVar5;
			if (fVar7 <= 0.0) {
				fVar7 = 0.0;
			}
			this.blendLeft = fVar7;
			fVar7 = fVar7 * -4.0 + 1.0;
			if (fVar7 < 0.0) {
				fVar7 = 0.0;
			}
			fVar6 = this.fromSpin + (0.0 - this.fromSpin) * fVar7;
			fVar5 = this.fromCone + (0.0 - this.fromCone) * fVar7;
			fStack_34 = this.fromGlow + fVar7 * (fStack_34 - this.fromGlow);
		}
		this.closing = false;
		if (fVar5 <= this.IdleBeam) {
			fVar5 = this.IdleBeam;
		}
		this._SpinMultiplier_k__BackingField = fVar6;
		this._ConeAlpha_k__BackingField = fVar5;
		this._RingGlow_k__BackingField = fStack_34;
		pUVar3 = this.motes;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			__this_01 = this.motes;
			if (t <= 0.3) {
				if (__this_01 == null) goto LAB_026f1e98;
				bVar1 = UnityEngine_ParticleSystem.get_isPlaying(__this_01);
				if (bVar1) {
					if (this.motes == null) goto LAB_026f1e98;
					UnityEngine_ParticleSystem.Stop(this.motes,true,1);
				}
			}
			else {
				if (__this_01 == null) {
		LAB_026f1e98:
					ThrowNullReferenceException();
				}
				bVar1 = UnityEngine_ParticleSystem.get_isPlaying(__this_01);
				if (!bVar1) {
					if (this.motes == null) goto LAB_026f1e98;
					UnityEngine_ParticleSystem.Play(this.motes);
				}
			}
		}
		if (this.mpb != null) {
			pUVar3 = this.cone;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if ((bVar1) && (fVar5 = this._ConeAlpha_k__BackingField, 0.002 < ABS(fVar5 - this.shownCone))) {
				this.shownCone = fVar5;
				if (this.cone == null) goto LAB_026f22e0;
				UnityEngine_Renderer.set_enabled(this.cone,0.001 < fVar5);
				if (this.mpb == null) goto LAB_026f22e0;
				UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
				pUVar4 = this.mpb;
				if ((Wardraft_CargoPlane_StationProjector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar4 == null) goto LAB_026f22e0;
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar4,Wardraft_CargoPlane_StationProjector.AlphaId, this._ConeAlpha_k__BackingField);
				if (this.cone == null) goto LAB_026f22e0;
				UnityEngine_Renderer.SetPropertyBlock(this.cone,this.mpb);
			}
			if (0.002 < ABS(this._RingGlow_k__BackingField - this.shownGlow)) {
				this.shownGlow = this._RingGlow_k__BackingField;
				if (this.mpb != null) {
					UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
					pUVar4 = this.mpb;
					if ((Wardraft_CargoPlane_StationProjector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar4 != null) {
						fVar5 = this._RingGlow_k__BackingField * 0.5;
						value.a = fVar5 * (this.ringColour).a;
						value.b = fVar5 * (this.ringColour).b;
						value.g = fVar5 * (this.ringColour).g;
						value.r = fVar5 * (this.ringColour).r;
						UnityEngine_MaterialPropertyBlock.SetColor(pUVar4,Wardraft_CargoPlane_StationProjector.TintId, value);
						pUVar3 = this.ringGlowA;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (bVar1) {
							if (this.ringGlowA == null) goto LAB_026f22e0;
							UnityEngine_Renderer.SetPropertyBlock(this.ringGlowA,this.mpb);
						}
						pUVar3 = this.ringGlowB;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (!bVar1) {
							return;
						}
						pUVar2 = this.ringGlowB;
						if (pUVar2 != null) {
							pUVar4 = this.mpb;
							if (pcRam0000000005e1a1c0 == (code *)0x0) {
								pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam0000000005e1a1c0)(pUVar2,pUVar4);
							return;
						}
					}
				}
		LAB_026f22e0:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Compute(float t, float scanGlow, out float spin, out float cone, out float glow)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		fVar7 = t + -0.02;
		fVar2 = 1.0;
		fVar3 = fVar7 / 0.4;
		fVar6 = fVar3;
		if (1.0 < fVar3) {
			fVar6 = 1.0;
		}
		fVar4 = (fVar7 + -0.4) / 0.8;
		if (fVar3 < 0.0) {
			fVar6 = 0.0;
		}
		if (fVar6 <= 0.0) {
			fVar6 = 0.0;
		}
		bVar1 = fVar4 < 0.0;
		if (1.0 < fVar4) {
			fVar4 = 1.0;
		}
		if (bVar1) {
			fVar4 = 0.0;
		}
		if (fVar4 <= 0.0) {
			fVar4 = 0.0;
		}
		fVar5 = fVar6 * fVar6 * 3.0 - fVar6 * fVar6 * (fVar6 + fVar6);
		fVar3 = fVar4 * fVar4 * 3.0 - fVar4 * fVar4 * (fVar4 + fVar4);
		fVar3 = fVar3 + (1.0 - fVar3) * 0.0;
		fVar6 = fVar3;
		if (1.0 < fVar3) {
			fVar6 = 1.0;
		}
		fVar6 = fVar6 * -4.0 + 5.0;
		if (fVar3 < 0.0) {
			fVar6 = 5.0;
		}
		fVar6 = (fVar5 + (1.0 - fVar5) * 0.0) * fVar6;
		fVar4 = scanGlow * 0.6;
		if (scanGlow * 0.6 <= fVar6) {
			fVar4 = fVar6;
		}
		*spin = fVar4;
		if (t <= 0.0) {
			*cone = 0.0;
			fVar6 = 0.0;
		}
		else {
			fVar6 = 0.0;
			fVar4 = t / 0.22 + 0.15;
			if (0.0 <= fVar4) {
				fVar2 = 1.0;
				fVar6 = fVar4;
				if (1.0 < fVar4) {
					fVar6 = 1.0;
				}
				if ((0.0 < fVar6) && (fVar6 < 1.0)) {
					fVar2 = (float)func_0x05699af0(t * 61.0);
					fVar4 = (float)func_0x05699af0(t * 23.0);
					fVar2 = ABS(fVar2 * fVar4) * 0.45 + 0.55;
				}
			}
			*cone = fVar6 * fVar2;
			fVar2 = fVar7 / 0.3 + 0.25;
			fVar6 = 0.0;
			if ((0.0 <= fVar2) && (fVar6 = fVar2, 1.0 < fVar2)) {
				fVar6 = 1.0;
			}
		}
		fVar2 = scanGlow * 0.3 + 0.18;
		fVar6 = ((1.0 - fVar3) * 0.6 + 1.0) * fVar6;
		if (fVar2 <= fVar6) {
			fVar2 = fVar6;
		}
		*glow = fVar2;
		return;
	}

	public void DriveClose(float from, float ringsOut, float coneOut)
	{
		bool bVar1;
		UnityEngine_Renderer_o *pUVar2;
		Wardraft_CargoPlane_StationProjector_o *__this_00;
		MethodInfo *in_x4;
		UnityEngine_MaterialPropertyBlock_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Color_o value;
		float fStack_54;

		__this_00 = this;
		fStack_54 = 0.0;
		Wardraft_CargoPlane_StationProjector.Compute(__this_00,from,0.0,(float *)&stack0xffffffffffffffec,(float *)&stack0xffffffffffffffe8, &fStack_54,in_x4);
		fVar5 = 1.0;
		if (0.6 < ringsOut) {
			fVar5 = (float)func_0x05699af0(((1.0 - ringsOut) / 0.4) * 3.1415927);
			fVar5 = fVar5 * 0.8 + 1.0;
		}
		this._SpinMultiplier_k__BackingField = fVar5 * ringsOut * 0.0 * ringsOut;
		fVar6 = ringsOut;
		if (1.0 < ringsOut) {
			fVar6 = 1.0;
		}
		if (ringsOut < 0.0) {
			fVar6 = 0.0;
		}
		this._RingGlow_k__BackingField = fVar6 * (fVar5 * fStack_54 + -0.18) + 0.18;
		fVar5 = 0.0;
		if ((0.0 < coneOut) && (fVar5 = 0.0, coneOut < 0.98)) {
			fVar5 = UnityEngine_Time.get_time();
			fVar5 = (float)func_0x05699af0(fVar5 * 53.0);
			fVar6 = UnityEngine_Time.get_time();
			fVar6 = (float)func_0x05699af0(fVar6 * 17.0);
			fVar5 = ABS(fVar5 * fVar6) * 0.4 + 0.6 + -1.0;
		}
		fVar6 = (1.0 - coneOut) * 3.0;
		bVar1 = fVar6 < 0.0;
		if (1.0 < fVar6) {
			fVar6 = 1.0;
		}
		if (bVar1) {
			fVar6 = 0.0;
		}
		if (fVar6 <= 0.0) {
			fVar6 = 0.0;
		}
		this._ConeAlpha_k__BackingField = coneOut * 0.0 * (fVar6 * fVar5 + 1.0);
		pUVar4 = this.motes;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (this.motes == null) {
		LAB_026f2524:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_ParticleSystem.get_isPlaying(this.motes);
			if (bVar1) {
				if (this.motes == null) goto LAB_026f2524;
				UnityEngine_ParticleSystem.Stop(this.motes,true,1);
			}
		}
		this.closing = true;
		this.fromSpin = this._SpinMultiplier_k__BackingField;
		this.fromCone = this._ConeAlpha_k__BackingField;
		this.fromGlow = this._RingGlow_k__BackingField;
		this.blendLeft = 0.25;
		if (this.mpb != null) {
			pUVar4 = this.cone;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if ((bVar1) && (fVar5 = this._ConeAlpha_k__BackingField, 0.002 < ABS(fVar5 - this.shownCone))) {
				this.shownCone = fVar5;
				if (this.cone == null) goto LAB_026f22e0;
				UnityEngine_Renderer.set_enabled(this.cone,0.001 < fVar5);
				if (this.mpb == null) goto LAB_026f22e0;
				UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
				pUVar3 = this.mpb;
				if ((Wardraft_CargoPlane_StationProjector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar3 == null) goto LAB_026f22e0;
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar3,Wardraft_CargoPlane_StationProjector.AlphaId, this._ConeAlpha_k__BackingField);
				if (this.cone == null) goto LAB_026f22e0;
				UnityEngine_Renderer.SetPropertyBlock(this.cone,this.mpb);
			}
			if (0.002 < ABS(this._RingGlow_k__BackingField - this.shownGlow)) {
				this.shownGlow = this._RingGlow_k__BackingField;
				if (this.mpb != null) {
					UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
					pUVar3 = this.mpb;
					if ((Wardraft_CargoPlane_StationProjector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar3 != null) {
						fVar5 = this._RingGlow_k__BackingField * 0.5;
						value.a = fVar5 * (this.ringColour).a;
						value.b = fVar5 * (this.ringColour).b;
						value.g = fVar5 * (this.ringColour).g;
						value.r = fVar5 * (this.ringColour).r;
						UnityEngine_MaterialPropertyBlock.SetColor(pUVar3,Wardraft_CargoPlane_StationProjector.TintId, value);
						pUVar4 = this.ringGlowA;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
						if (bVar1) {
							if (this.ringGlowA == null) goto LAB_026f22e0;
							UnityEngine_Renderer.SetPropertyBlock(this.ringGlowA,this.mpb);
						}
						pUVar4 = this.ringGlowB;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
						if (!bVar1) {
							return;
						}
						pUVar2 = this.ringGlowB;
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
		LAB_026f22e0:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public bool get_Closing()
	{
		return this.closing;
	}

	private void Update()
	{
		undefined1 auVar1 [12];
		bool bVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Transform_o *pUVar3;
		float fVar4;

		fVar4 = UnityEngine_Time.get_deltaTime();
		Wardraft_CargoPlane_StationProjector.Blink(this,method_00);
		if (0.0 < this._SpinMultiplier_k__BackingField) {
			pUVar3 = this.ringA;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar2) {
				if (this.ringA == null) goto LAB_026f264c;
				UnityEngine_Transform.Rotate(this.ringA,0.0, fVar4 * this._SpinMultiplier_k__BackingField * this.ringSpeedA,0.0,1);
			}
			pUVar3 = this.ringB;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar2) {
				pUVar3 = this.ringB;
				if (pUVar3 != null) {
					auVar1._4_8_ = 0;
					auVar1._0_4_ = fVar4 * this._SpinMultiplier_k__BackingField * this.ringSpeedB * 0.017453292;
					UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
					UnityEngine_Transform.get_localRotation(pUVar3,method_01);
					if (pcRam0000000005e1b358 == (code *)0x0) {
						pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
					}
					(*pcRam0000000005e1b358)(pUVar3,&stack0xffffffffffffffd0);
					return;
				}
		LAB_026f264c:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Blink()
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		uint uVar5;
		bool bVar6;
		UnityEngine_Renderer_array *pUVar7;
		Wardraft_CargoPlane_StationProjector_StaticFields *pWVar8;
		uint uVar9;
		ulong uVar10;
		System_Single_array *pSVar11;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		int nameID;
		uint uVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Color_o value;

		if (((this.blinkers != null) && (this.blinkers.Length != 0)) && (this.mpb != null)) {
			fVar13 = UnityEngine_Time.get_time();
			pUVar7 = this.blinkers;
			if (pUVar7 == null) {
		LAB_026f290c:
				ThrowNullReferenceException();
			}
			uVar9 = (uint)pUVar7.Length;
			if ((long)((ulong)uVar9 << 0x20) < 1) {
				uVar12 = 0;
			}
			else {
				pSVar11 = this.blinkPeriods;
				uVar12 = 0;
				uVar10 = 0;
				do {
					fVar14 = 1.0;
					if ((pSVar11 != null) && (uVar5 = (uint)pSVar11.Length, (long)uVar10 < (long)(int)uVar5)) {
						if (uVar5 <= uVar10) goto LAB_026f2910;
						fVar14 = pSVar11[uVar10];
					}
					fVar16 = fVar13 + (float)(int)(uint)uVar10 * 0.37;
					fVar16 = fVar16 - fVar14 * (float)(int)(fVar16 / fVar14);
					fVar15 = fVar14;
					if (fVar16 <= fVar14) {
						fVar15 = fVar16;
					}
					if (fVar16 < 0.0) {
						fVar15 = 0.0;
					}
					uVar5 = 1 << (ulong)((uint)uVar10 & 0x1f);
					uVar10 = uVar10 + 1;
					if (fVar14 * 0.55 <= fVar15) {
						uVar5 = 0;
					}
					uVar12 = uVar5 | uVar12;
				} while ((long)uVar10 < (long)(int)uVar9);
			}
			if (uVar12 != this.blinkState) {
				if (0 < (int)uVar9) {
					uVar10 = 0;
					do {
						if (uVar9 <= uVar10) {
		LAB_026f2910:
							ThrowIndexOutOfRangeException();
						}
						x = pUVar7[uVar10];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar6) {
							uVar9 = 1 << (ulong)((uint)uVar10 & 0x1f);
							if (this.blinkState < 0) {
								bVar6 = (uVar9 & uVar12) != 0;
							}
							else {
								bVar6 = (uVar9 & uVar12) != 0;
								if (((this.blinkState & uVar9) == 0) != bVar6) goto LAB_026f28d4;
							}
							if (this.mpb == null) goto LAB_026f290c;
							UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
							__this_00 = this.mpb;
							if ((Wardraft_CargoPlane_StationProjector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar8 = Wardraft_CargoPlane_StationProjector_TypeInfo.static_fields;
								nameID = pWVar8.TintId;
								if ((Wardraft_CargoPlane_StationProjector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar8 = Wardraft_CargoPlane_StationProjector_TypeInfo.static_fields;
								}
							}
							else {
								pWVar8 = Wardraft_CargoPlane_StationProjector_TypeInfo.static_fields;
								nameID = pWVar8.TintId;
							}
							if (__this_00 == null) goto LAB_026f290c;
							lVar1 = 0x14;
							if (!bVar6) {
								lVar1 = 0x24;
							}
							lVar2 = 0x10;
							if (!bVar6) {
								lVar2 = 0x20;
							}
							lVar3 = 0xc;
							if (!bVar6) {
								lVar3 = 0x1c;
							}
							lVar4 = 8;
							if (!bVar6) {
								lVar4 = 0x18;
							}
							value.a = *(undefined4 *)((long)&pWVar8.AlphaId + lVar1);
							value.b = *(undefined4 *)((long)&pWVar8.AlphaId + lVar2);
							value.g = *(undefined4 *)((long)&pWVar8.AlphaId + lVar3);
							value.r = *(undefined4 *)((long)&pWVar8.AlphaId + lVar4);
							UnityEngine_MaterialPropertyBlock.SetColor(__this_00,nameID,value);
							pUVar7 = this.blinkers;
							if (pUVar7 == null) goto LAB_026f290c;
							if ((uint)pUVar7.Length <= uVar10) goto LAB_026f2910;
							if (pUVar7[uVar10] == null) goto LAB_026f290c;
							UnityEngine_Renderer.SetPropertyBlock(pUVar7[uVar10],this.mpb);
						}
		LAB_026f28d4:
						pUVar7 = this.blinkers;
						if (pUVar7 == null) goto LAB_026f290c;
						uVar9 = (uint)pUVar7.Length;
						uVar10 = uVar10 + 1;
					} while ((long)uVar10 < (long)(int)uVar9);
				}
				this.blinkState = uVar12;
			}
		}
		return;
	}

	private void Apply()
	{
		bool bVar1;
		UnityEngine_Renderer_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		float fVar5;
		UnityEngine_Color_o value;

		if (this.mpb != null) {
			pUVar3 = this.cone;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if ((bVar1) && (fVar5 = this._ConeAlpha_k__BackingField, 0.002 < ABS(fVar5 - this.shownCone))) {
				this.shownCone = fVar5;
				if (this.cone == null) goto LAB_026f22e0;
				UnityEngine_Renderer.set_enabled(this.cone,0.001 < fVar5);
				if (this.mpb == null) goto LAB_026f22e0;
				UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
				pUVar4 = this.mpb;
				if ((Wardraft_CargoPlane_StationProjector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar4 == null) goto LAB_026f22e0;
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar4,Wardraft_CargoPlane_StationProjector.AlphaId, this._ConeAlpha_k__BackingField);
				if (this.cone == null) goto LAB_026f22e0;
				UnityEngine_Renderer.SetPropertyBlock(this.cone,this.mpb);
			}
			if (0.002 < ABS(this._RingGlow_k__BackingField - this.shownGlow)) {
				this.shownGlow = this._RingGlow_k__BackingField;
				if (this.mpb != null) {
					UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
					pUVar4 = this.mpb;
					if ((Wardraft_CargoPlane_StationProjector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar4 != null) {
						fVar5 = this._RingGlow_k__BackingField * 0.5;
						value.a = fVar5 * (this.ringColour).a;
						value.b = fVar5 * (this.ringColour).b;
						value.g = fVar5 * (this.ringColour).g;
						value.r = fVar5 * (this.ringColour).r;
						UnityEngine_MaterialPropertyBlock.SetColor(pUVar4,Wardraft_CargoPlane_StationProjector.TintId, value);
						pUVar3 = this.ringGlowA;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (bVar1) {
							if (this.ringGlowA == null) goto LAB_026f22e0;
							UnityEngine_Renderer.SetPropertyBlock(this.ringGlowA,this.mpb);
						}
						pUVar3 = this.ringGlowB;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (!bVar1) {
							return;
						}
						pUVar2 = this.ringGlowB;
						if (pUVar2 != null) {
							pUVar4 = this.mpb;
							if (pcRam0000000005e1a1c0 == (code *)0x0) {
								pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam0000000005e1a1c0)(pUVar2,pUVar4);
							return;
						}
					}
				}
		LAB_026f22e0:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void .ctor()
	{
		int iVar1;
		System_Single_array *pSVar2;
		undefined8 uVar3;

		this.ringSpeedA = 14.0;
		this.ringSpeedB = -9.0;
		(this.ringColour).b = 0.95;
		(this.ringColour).a = 1.0;
		(this.ringColour).r = 0.3;
		(this.ringColour).g = 0.8;
		pSVar2 = func_0x02600adc(float___TypeInfo,2);
		if (pSVar2 != null) {
			iVar1 = (int)pSVar2.Length;
			if ((iVar1 != 0) && (pSVar2[0] = 1.3, iVar1 != 1)) {
				pSVar2[1] = 0.7;
				this.blinkPeriods = pSVar2;
				func_0x026009b8();
				uVar3 = NEON_fmov(0xbf800000,4);
				this.blinkState = -1;
				this._RingGlow_k__BackingField = -1.0;
				this.shownCone = (float)(int)uVar3;
				this.shownGlow = (float)(int)((ulong)uVar3 >> 0x20);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		Wardraft_CargoPlane_StationProjector_c *pWVar1;
		int iVar2;
		Wardraft_CargoPlane_StationProjector_StaticFields *pWVar3;

		iVar2 = UnityEngine_Shader.PropertyToID("_Alpha");
		Wardraft_CargoPlane_StationProjector.AlphaId = iVar2;
		iVar2 = UnityEngine_Shader.PropertyToID("_TintColor");
		pWVar1 = Wardraft_CargoPlane_StationProjector_TypeInfo;
		pWVar3 = Wardraft_CargoPlane_StationProjector_TypeInfo.static_fields;
		pWVar3.TintId = iVar2;
		(pWVar3.LedOn).b = 0.5;
		(pWVar3.LedOn).a = 1.0;
		(pWVar3.LedOn).r = 0.5;
		(pWVar3.LedOn).g = 0.5;
		pWVar3 = pWVar1.static_fields;
		(pWVar3.LedOff).b = 0.04;
		(pWVar3.LedOff).a = 1.0;
		(pWVar3.LedOff).r = 0.04;
		(pWVar3.LedOff).g = 0.04;
		return;
	}
}

