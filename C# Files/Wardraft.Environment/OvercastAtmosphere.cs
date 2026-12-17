// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Environment
[ExecuteAlways]
public class OvercastAtmosphere : MonoBehaviour // TypeDefIndex: 708
{
	// Fields
	[Header("Fog")]
	[Tooltip("Linear = exact start/end distances (easiest to tune). ExponentialSquared = density-based, softer.")]
	public FogMode fogMode; // 0x20
	public Color fogColor; // 0x24
	[Tooltip("Linear fog: distance (m) where fog starts. Lower = foggier close up.")]
	public float fogStart; // 0x34
	[Tooltip("Linear fog: distance (m) where fog is fully opaque. Lower = thicker fog.")]
	public float fogEnd; // 0x38
	[Tooltip("Exponential fog only: higher = thicker fog.")]
	public float fogDensity; // 0x3C
	[Header("Sky")]
	public Material skyMaterial; // 0x40
	public Color skyTopColor; // 0x48
	[Header("Ambient light (overcast = soft light from everywhere)")]
	public Color ambientSky; // 0x58
	public Color ambientEquator; // 0x68
	public Color ambientGround; // 0x78
	[Tooltip("Camera whose far clip plane follows the fog. Uses Camera.main if empty.")]
	[Header("Camera")]
	public Camera targetCamera; // 0x88
	public bool farClipFollowsFog; // 0x90
	[Tooltip("Extra meters past the fully-opaque fog distance.")]
	public float farClipMargin; // 0x94

	// Properties
	public float OpaqueFogDistance { get; }

	// Methods

	private void OnEnable()
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar2;
		float fVar3;
		float fVar4;

		UnityEngine_RenderSettings.set_fog(true);
		UnityEngine_RenderSettings.set_fogMode(this.fogMode);
		UnityEngine_RenderSettings.set_fogColor(this.fogColor);
		UnityEngine_RenderSettings.set_fogStartDistance(this.fogStart);
		UnityEngine_RenderSettings.set_fogEndDistance(this.fogEnd);
		UnityEngine_RenderSettings.set_fogDensity(this.fogDensity);
		x = this.skyMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			UnityEngine_RenderSettings.set_skybox(this.skyMaterial);
			if (this.skyMaterial == null) goto LAB_02887fd8;
			UnityEngine_Material.SetColor(this.skyMaterial,"_HorizonColor",this.fogColor);
			if (this.skyMaterial == null) goto LAB_02887fd8;
			UnityEngine_Material.SetColor(this.skyMaterial,"_TopColor",this.skyTopColor);
		}
		UnityEngine_RenderSettings.set_ambientMode(1);
		UnityEngine_RenderSettings.set_ambientSkyColor(this.ambientSky);
		UnityEngine_RenderSettings.set_ambientEquatorColor(this.ambientEquator);
		UnityEngine_RenderSettings.set_ambientGroundColor(this.ambientGround);
		pUVar2 = this.targetCamera;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = this.targetCamera;
		}
		else {
			pUVar2 = UnityEngine_Camera.get_main();
		}
		if (this.farClipFollowsFog == false) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (!bVar1) {
			return;
		}
		if (this.fogMode == 2) {
			fVar4 = this.fogDensity;
			fVar3 = 4.6;
		LAB_02887fb0:
			if (fVar4 <= 0.0001) {
				fVar4 = 0.0001;
			}
			fVar3 = fVar3 / fVar4;
		}
		else {
			if (this.fogMode != 1) {
				fVar4 = this.fogDensity;
				fVar3 = 2.146;
				goto LAB_02887fb0;
			}
			fVar3 = this.fogEnd;
		}
		if (pUVar2 != null) {
			fVar4 = this.farClipMargin;
			if (pcRam0000000005e19bc0 == (code *)0x0) {
				pcRam0000000005e19bc0 = (code *)func_0x026009d0(&UNK_01188601 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
			}
			(*pcRam0000000005e19bc0)(fVar3 + fVar4,pUVar2);
			return;
		}
		LAB_02887fd8:
		ThrowNullReferenceException();
	}

	private void OnValidate()
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar2;
		float fVar3;
		float fVar4;

		UnityEngine_RenderSettings.set_fog(true);
		UnityEngine_RenderSettings.set_fogMode(this.fogMode);
		UnityEngine_RenderSettings.set_fogColor(this.fogColor);
		UnityEngine_RenderSettings.set_fogStartDistance(this.fogStart);
		UnityEngine_RenderSettings.set_fogEndDistance(this.fogEnd);
		UnityEngine_RenderSettings.set_fogDensity(this.fogDensity);
		x = this.skyMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			UnityEngine_RenderSettings.set_skybox(this.skyMaterial);
			if (this.skyMaterial == null) goto LAB_02887fd8;
			UnityEngine_Material.SetColor(this.skyMaterial,"_HorizonColor",this.fogColor);
			if (this.skyMaterial == null) goto LAB_02887fd8;
			UnityEngine_Material.SetColor(this.skyMaterial,"_TopColor",this.skyTopColor);
		}
		UnityEngine_RenderSettings.set_ambientMode(1);
		UnityEngine_RenderSettings.set_ambientSkyColor(this.ambientSky);
		UnityEngine_RenderSettings.set_ambientEquatorColor(this.ambientEquator);
		UnityEngine_RenderSettings.set_ambientGroundColor(this.ambientGround);
		pUVar2 = this.targetCamera;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = this.targetCamera;
		}
		else {
			pUVar2 = UnityEngine_Camera.get_main();
		}
		if (this.farClipFollowsFog == false) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (!bVar1) {
			return;
		}
		if (this.fogMode == 2) {
			fVar4 = this.fogDensity;
			fVar3 = 4.6;
		LAB_02887fb0:
			if (fVar4 <= 0.0001) {
				fVar4 = 0.0001;
			}
			fVar3 = fVar3 / fVar4;
		}
		else {
			if (this.fogMode != 1) {
				fVar4 = this.fogDensity;
				fVar3 = 2.146;
				goto LAB_02887fb0;
			}
			fVar3 = this.fogEnd;
		}
		if (pUVar2 != null) {
			fVar4 = this.farClipMargin;
			if (pcRam0000000005e19bc0 == (code *)0x0) {
				pcRam0000000005e19bc0 = (code *)func_0x026009d0(&UNK_01188601 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
			}
			(*pcRam0000000005e19bc0)(fVar3 + fVar4,pUVar2);
			return;
		}
		LAB_02887fd8:
		ThrowNullReferenceException();
	}

	public float get_OpaqueFogDistance()
	{
		float fVar1;
		float fVar2;

		if (this.fogMode == 2) {
			fVar1 = this.fogDensity;
			fVar2 = 4.6;
		}
		else {
			if (this.fogMode == 1) {
				return this.fogEnd;
			}
			fVar1 = this.fogDensity;
			fVar2 = 2.146;
		}
		if (fVar1 <= 0.0001) {
			fVar1 = 0.0001;
		}
		return fVar2 / fVar1;
	}

	public void Apply()
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar2;
		float fVar3;
		float fVar4;

		UnityEngine_RenderSettings.set_fog(true);
		UnityEngine_RenderSettings.set_fogMode(this.fogMode);
		UnityEngine_RenderSettings.set_fogColor(this.fogColor);
		UnityEngine_RenderSettings.set_fogStartDistance(this.fogStart);
		UnityEngine_RenderSettings.set_fogEndDistance(this.fogEnd);
		UnityEngine_RenderSettings.set_fogDensity(this.fogDensity);
		x = this.skyMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			UnityEngine_RenderSettings.set_skybox(this.skyMaterial);
			if (this.skyMaterial == null) goto LAB_02887fd8;
			UnityEngine_Material.SetColor(this.skyMaterial,"_HorizonColor",this.fogColor);
			if (this.skyMaterial == null) goto LAB_02887fd8;
			UnityEngine_Material.SetColor(this.skyMaterial,"_TopColor",this.skyTopColor);
		}
		UnityEngine_RenderSettings.set_ambientMode(1);
		UnityEngine_RenderSettings.set_ambientSkyColor(this.ambientSky);
		UnityEngine_RenderSettings.set_ambientEquatorColor(this.ambientEquator);
		UnityEngine_RenderSettings.set_ambientGroundColor(this.ambientGround);
		pUVar2 = this.targetCamera;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = this.targetCamera;
		}
		else {
			pUVar2 = UnityEngine_Camera.get_main();
		}
		if (this.farClipFollowsFog == false) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (!bVar1) {
			return;
		}
		if (this.fogMode == 2) {
			fVar4 = this.fogDensity;
			fVar3 = 4.6;
		LAB_02887fb0:
			if (fVar4 <= 0.0001) {
				fVar4 = 0.0001;
			}
			fVar3 = fVar3 / fVar4;
		}
		else {
			if (this.fogMode != 1) {
				fVar4 = this.fogDensity;
				fVar3 = 2.146;
				goto LAB_02887fb0;
			}
			fVar3 = this.fogEnd;
		}
		if (pUVar2 != null) {
			fVar4 = this.farClipMargin;
			if (pcRam0000000005e19bc0 == (code *)0x0) {
				pcRam0000000005e19bc0 = (code *)func_0x026009d0(&UNK_01188601 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
			}
			(*pcRam0000000005e19bc0)(fVar3 + fVar4,pUVar2);
			return;
		}
		LAB_02887fd8:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		(this.fogColor).b = 0.7;
		(this.fogColor).a = 1.0;
		(this.fogColor).r = 0.62;
		(this.fogColor).g = 0.66;
		this.fogStart = 12.0;
		this.fogEnd = 130.0;
		(this.skyTopColor).b = 0.62;
		(this.skyTopColor).a = 1.0;
		(this.skyTopColor).r = 0.53;
		(this.skyTopColor).g = 0.57;
		this.fogDensity = 0.018;
		(this.ambientEquator).b = 0.58;
		(this.ambientEquator).a = 1.0;
		(this.ambientEquator).r = 0.5;
		(this.ambientEquator).g = 0.54;
		(this.ambientSky).b = 0.74;
		(this.ambientSky).a = 1.0;
		(this.ambientSky).r = 0.62;
		(this.ambientSky).g = 0.67;
		this.fogMode = 1;
		this.farClipFollowsFog = true;
		(this.ambientGround).b = 0.32;
		(this.ambientGround).a = 1.0;
		(this.ambientGround).r = 0.28;
		(this.ambientGround).g = 0.3;
		this.farClipMargin = 5.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

