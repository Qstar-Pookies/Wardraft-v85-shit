// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class MapDefinition.SavedLook // TypeDefIndex: 608
{
	// Fields
	public bool fog; // 0x10
	public FogMode mode; // 0x14
	public Color color; // 0x18
	public float start; // 0x28
	public float end; // 0x2C
	public float density; // 0x30
	public bool hasAtmo; // 0x34
	public FogMode aMode; // 0x38
	public Color aColor; // 0x3C
	public Color aTop; // 0x4C
	public Color aSky; // 0x5C
	public Color aEq; // 0x6C
	public Color aGround; // 0x7C
	public float aStart; // 0x8C
	public float aEnd; // 0x90
	public float aDensity; // 0x94

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Maps
[DefaultExecutionOrder(-500)]
public class MapDefinition : MonoBehaviour // TypeDefIndex: 609
{
	// Fields
	[Tooltip("Shown in logs.")]
	public string mapName; // 0x20
	public PlayableArea area; // 0x28
	[Header("Rules")]
	[Tooltip("Every life starts with the spawn pistol (+ full mag) on the back slot instead of on the ground.")]
	public bool spawnGunInHolster; // 0x48
	[Tooltip("A gun lying un-held this long despawns (except on its own spawn spot). Other items keep the default.")]
	public float looseGunLifetime; // 0x4C
	[Tooltip("Respawn: random among this many best (farthest) spawn points. 1 = always the farthest.")]
	public int spawnVariety; // 0x50
	[Header("Look while this map is loaded: fog, sky, ambient (restored after)")]
	public bool overrideFog; // 0x54
	[Tooltip("2A (2026-11-09): ExponentialSquared = the refs' heavy blue-grey haze (Linear = the old blockout fog).")]
	public FogMode fogMode; // 0x58
	public Color fogColor; // 0x5C
	public float fogStart; // 0x6C
	public float fogEnd; // 0x70
	[Tooltip("Exponential(Squared) fog density. 0.017 = 50% fog at ~49 m, 99% at ~126 m (the far clip follows it).")]
	public float fogDensity; // 0x74
	[Tooltip("Overcast sky: the zenith colour (the horizon is always the fog colour).")]
	public Color skyTopColor; // 0x78
	[Tooltip("Ambient for anything outside the map's baked light probes (trilight).")]
	public Color ambientSky; // 0x88
	[Tooltip("Ambient for anything outside the map's baked light probes (trilight).")]
	public Color ambientEquator; // 0x98
	[Tooltip("Ambient for anything outside the map's baked light probes (trilight).")]
	public Color ambientGround; // 0xA8
	[Tooltip("Nobody can be hurt on this map (the main menu plane).")]
	[Header("Main menu rules (2026-11-13)")]
	public bool noDamage; // 0xB8
	[Tooltip("Every life starts with the spawn pistol (off in the main menu plane).")]
	public bool giveSpawnGun; // 0xB9
	[Tooltip("No grenades on this map.")]
	public bool noGrenades; // 0xBA
	private object savedFog; // 0xC0
	private bool fogSaved; // 0xC8
	private OvercastAtmosphere atmo; // 0xD0
	private ItemNetwork hookedItems; // 0xD8

	// Properties
	public static MapDefinition Current { get; }

	// Methods

	public static MapDefinition get_Current()
	{
		return Wardraft_Maps_MapState._Current_k__BackingField;
	}

	private void OnEnable()
	{
		bool bVar1;
		Wardraft_Environment_OvercastAtmosphere_o *pWVar2;
		Il2CppObject *pIVar3;
		System_Object_array *args;
		long lVar4;
		System_String_o *str1;
		Wardraft_Combat_LootDirector_o *__this_00;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x2;
		Wardraft_Combat_LocalPlayerLife_o *pWVar6;
		Wardraft_Environment_OvercastAtmosphere_o **ppWVar7;
		System_String_o *pSVar8;
		int iStack_38;
		int iStack_34;
		float fStack_28;
		float fStack_24;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar1 = UnityEngine_Application.get_isPlaying();
		if (!bVar1) {
			return;
		}
		if (this.overrideFog != false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<OvercastAtmosphere>__);
			ppWVar7 = &this.atmo;
			*ppWVar7 = pWVar2;
			func_0x026009b8(ppWVar7,pWVar2);
			pIVar3 = Wardraft_Maps_MapDefinition.ApplyLook(this,*ppWVar7,in_x2);
			this.savedFog = pIVar3;
			func_0x026009b8(&this.savedFog,pIVar3);
			this.fogSaved = true;
		}
		UnityEngine_LightProbes.TetrahedralizeAsync();
		Wardraft_Maps_MapState.SetCurrent(this,method_00);
		args = func_0x02600adc(object___TypeInfo,4);
		if (args == null) {
		LAB_0283cd40:
			ThrowNullReferenceException();
		}
		pSVar8 = this.mapName;
		if ((pSVar8 != null) && (lVar4 = func_0x02600b70(pSVar8,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_0283cd34:
			uVar5 = func_0x02600cac();
			FUN_02600b5c(uVar5,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pSVar8;
			func_0x026009b8(args.m_Items,pSVar8);
			fStack_24 = (this.area).size.x;
			pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_24);
			if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_0283cd34;
			if (1 < (uint)args.Length) {
				args[1] = pIVar3;
				func_0x026009b8(args.m_Items + 1,pIVar3);
				fStack_28 = (this.area).size.y;
				pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_28);
				if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_0283cd34;
				if (2 < (uint)args.Length) {
					args[2] = pIVar3;
					func_0x026009b8(args.m_Items + 2,pIVar3);
					iStack_34 = Wardraft_Maps_MapDefinition.SpawnCount(this,method_01);
					pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_34);
					if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_0283cd34;
					if (3 < (uint)args.Length) {
						args[3] = pIVar3;
						func_0x026009b8(args.m_Items + 3,pIVar3);
						pSVar8 = System_String.Format("[Map] {0} active: playable {1:F0} x {2:F0} m, {3} spawn points, ",args);
						iStack_38 = Wardraft_Maps_MapDefinition.LootCount(this,method_02);
						pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_38);
						str1 = System_String.Format("{0} gun spots.",pIVar3);
						pSVar8 = System_String.Concat(pSVar8,str1);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar8);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_00 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<LootDirector>__);
						bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar1) {
							if (__this_00 == null) goto LAB_0283cd40;
							Wardraft_Combat_LootDirector.ResetForMap(__this_00);
						}
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Combat_LocalPlayerLife. _Instance_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
						if (!bVar1) {
							return;
						}
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Combat_LocalPlayerLife. _Instance_k__BackingField;
						if (pWVar6 != null) {
							Wardraft_Combat_LocalPlayerLife.RequestSessionSpawn(pWVar6);
							return;
						}
						goto LAB_0283cd40;
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void OnDisable()
	{
		bool bVar1;
		System_Delegate_o *d2;
		System_Func_NetworkedGrabbable__int__float__o **ppSVar2;
		Wardraft_Maps_MapDefinition_o *pWVar3;
		Wardraft_Maps_MapDefinition_o **ppWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		System_Action_o *pSVar5;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar6;
		Wardraft_Environment_OvercastAtmosphere_o **ppWVar7;
		System_Func_NetworkedGrabbable__int__float__o *d1;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar1 = UnityEngine_Application.get_isPlaying();
		if (bVar1) {
			ppWVar6 = &this.hookedItems;
			if (*ppWVar6 != null) {
				d1 = (*ppWVar6)._LooseLifetimeFor_k__BackingField;
				d2 =  func_0x02600c80(System_Func<NetworkedGrabbable,_int,_float>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_int,_float>.ctor(d2,this, (longlong)Method_Wardraft_Maps_MapDefinition_LooseLifetimeFor__, 0x0);
				bVar1 = System_Delegate.op_Equality(d1,d2);
				if (bVar1) {
					ppSVar2 = &(*ppWVar6)._LooseLifetimeFor_k__BackingField;
					*ppSVar2 = 0x0;
					func_0x026009b8(ppSVar2,0);
				}
			}
			this.hookedItems = 0x0;
			pWVar3 = func_0x026009b8(ppWVar6,0);
			if (this.fogSaved != false) {
				ppWVar7 = &this.atmo;
				Wardraft_Maps_MapDefinition.RestoreLook(pWVar3,*ppWVar7,this.savedFog,in_x3);
				*ppWVar7 = 0x0;
				func_0x026009b8(ppWVar7,0);
				this.fogSaved = false;
			}
			UnityEngine_LightProbes.TetrahedralizeAsync();
			pWVar3 = Wardraft_Maps_MapState._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,this);
			if (!bVar1) {
				ppWVar4 = &Wardraft_Maps_MapState._Current_k__BackingField;
				*ppWVar4 = 0x0;
				func_0x026009b8(ppWVar4,0);
				pSVar5 = Wardraft_Maps_MapState.Changed;
				if (pSVar5 != null) {
					(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
					return;
				}
			}
			return;
		}
		return;
	}

	private object ApplyLook(OvercastAtmosphere a)
	{
		float fVar1;
		float fVar2;
		bool bVar3;
		int iVar4;
		Il2CppObject *__this_00;
		float fVar5;
		undefined8 uVar6;
		UnityEngine_Color_o UVar7;

		__this_00 = func_0x02600c80(Wardraft_Maps_MapDefinition_SavedLook_TypeInfo);
		System_Object.ctor(__this_00);
		bVar3 = UnityEngine_RenderSettings.get_fog();
		if (__this_00 != null) {
			*(bool *)&__this_00[1].klass = bVar3;
			iVar4 = UnityEngine_RenderSettings.get_fogMode();
			*(int *)((long)&__this_00[1].klass + 4) = iVar4;
			UVar7 = UnityEngine_RenderSettings.get_fogColor();
			*(float *)&__this_00[1].monitor = UVar7.r;
			*(float *)((long)&__this_00[1].monitor + 4) = UVar7.g;
			*(float *)&__this_00[2].klass = UVar7.b;
			*(float *)((long)&__this_00[2].klass + 4) = UVar7.a;
			fVar5 = UnityEngine_RenderSettings.get_fogStartDistance();
			*(float *)&__this_00[2].monitor = fVar5;
			fVar5 = UnityEngine_RenderSettings.get_fogEndDistance();
			*(float *)((long)&__this_00[2].monitor + 4) = fVar5;
			fVar5 = UnityEngine_RenderSettings.get_fogDensity();
			*(float *)&__this_00[3].klass = fVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(a,null);
			if (bVar3) {
				*(undefined1 *)((long)&__this_00[3].klass + 4) = 1;
				if (a == null) goto LAB_0283cf18;
				*(int *)&__this_00[3].monitor = a.fogMode;
				uVar6 = *(undefined8 *)&a.fogColor;
				*(undefined8 *)((long)&__this_00[4].klass + 4) = *(undefined8 *)&(a.fogColor).b;
				*(undefined8 *)((long)&__this_00[3].monitor + 4) = uVar6;
				*(undefined8 *)((long)&__this_00[8].monitor + 4) = *(undefined8 *)&a.fogStart;
				*(float *)((long)&__this_00[9].klass + 4) = a.fogDensity;
				uVar6 = *(undefined8 *)&a.skyTopColor;
				*(undefined8 *)((long)&__this_00[5].klass + 4) = *(undefined8 *)&(a.skyTopColor).b;
				*(undefined8 *)((long)&__this_00[4].monitor + 4) = uVar6;
				uVar6 = *(undefined8 *)&a.ambientSky;
				*(undefined8 *)((long)&__this_00[6].klass + 4) = *(undefined8 *)&(a.ambientSky).b;
				*(undefined8 *)((long)&__this_00[5].monitor + 4) = uVar6;
				uVar6 = *(undefined8 *)&a.ambientEquator;
				*(undefined8 *)((long)&__this_00[7].klass + 4) = *(undefined8 *)&(a.ambientEquator).b;
				*(undefined8 *)((long)&__this_00[6].monitor + 4) = uVar6;
				uVar6 = *(undefined8 *)&a.ambientGround;
				*(undefined8 *)((long)&__this_00[8].klass + 4) = *(undefined8 *)&(a.ambientGround).b;
				*(undefined8 *)((long)&__this_00[7].monitor + 4) = uVar6;
				a.fogMode = this.fogMode;
				fVar5 = (this.fogColor).a;
				fVar1 = (this.fogColor).r;
				fVar2 = (this.fogColor).g;
				(a.fogColor).b = (this.fogColor).b;
				(a.fogColor).a = fVar5;
				(a.fogColor).r = fVar1;
				(a.fogColor).g = fVar2;
				fVar5 = this.fogEnd;
				a.fogStart = this.fogStart;
				a.fogEnd = fVar5;
				a.fogDensity = this.fogDensity;
				fVar5 = (this.skyTopColor).a;
				fVar1 = (this.skyTopColor).r;
				fVar2 = (this.skyTopColor).g;
				(a.skyTopColor).b = (this.skyTopColor).b;
				(a.skyTopColor).a = fVar5;
				(a.skyTopColor).r = fVar1;
				(a.skyTopColor).g = fVar2;
				fVar5 = (this.ambientSky).a;
				fVar1 = (this.ambientSky).r;
				fVar2 = (this.ambientSky).g;
				(a.ambientSky).b = (this.ambientSky).b;
				(a.ambientSky).a = fVar5;
				(a.ambientSky).r = fVar1;
				(a.ambientSky).g = fVar2;
				fVar5 = (this.ambientEquator).a;
				fVar1 = (this.ambientEquator).r;
				fVar2 = (this.ambientEquator).g;
				(a.ambientEquator).b = (this.ambientEquator).b;
				(a.ambientEquator).a = fVar5;
				(a.ambientEquator).r = fVar1;
				(a.ambientEquator).g = fVar2;
				fVar5 = (this.ambientGround).a;
				fVar1 = (this.ambientGround).r;
				fVar2 = (this.ambientGround).g;
				(a.ambientGround).b = (this.ambientGround).b;
				(a.ambientGround).a = fVar5;
				(a.ambientGround).r = fVar1;
				(a.ambientGround).g = fVar2;
				Wardraft_Environment_OvercastAtmosphere.Apply(a);
			}
			UnityEngine_RenderSettings.set_fog(true);
			UnityEngine_RenderSettings.set_fogMode(this.fogMode);
			UnityEngine_RenderSettings.set_fogColor(this.fogColor);
			UnityEngine_RenderSettings.set_fogStartDistance(this.fogStart);
			UnityEngine_RenderSettings.set_fogEndDistance(this.fogEnd);
			UnityEngine_RenderSettings.set_fogDensity(this.fogDensity);
			return __this_00;
		}
		LAB_0283cf18:
		ThrowNullReferenceException();
	}

	private void RestoreLook(OvercastAtmosphere a, object saved)
	{
		bool bVar1;
		undefined4 uVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		if ((saved == null) || (saved.klass != Wardraft_Maps_MapDefinition_SavedLook_TypeInfo)) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(a,null);
		if (bVar1) {
			if (saved != null) {
				if (*(char *)((long)&saved[3].klass + 4) != '\0') {
					if (a == null) goto LAB_0283d368;
					a.fogMode = *(int *)&saved[3].monitor;
					uVar4 = *(undefined8 *)((long)&saved[4].klass + 4);
					uVar3 = *(undefined8 *)((long)&saved[3].monitor + 4);
					(a.fogColor).b = (float)(int)uVar4;
					(a.fogColor).a = (float)(int)((ulong)uVar4 >> 0x20);
					(a.fogColor).r = (float)(int)uVar3;
					(a.fogColor).g = (float)(int)((ulong)uVar3 >> 0x20);
					uVar3 = *(undefined8 *)((long)&saved[8].monitor + 4);
					a.fogStart = (float)(int)uVar3;
					a.fogEnd = (float)(int)((ulong)uVar3 >> 0x20);
					a.fogDensity = *(float *)((long)&saved[9].klass + 4);
					uVar4 = *(undefined8 *)((long)&saved[5].klass + 4);
					uVar3 = *(undefined8 *)((long)&saved[4].monitor + 4);
					(a.skyTopColor).b = (float)(int)uVar4;
					(a.skyTopColor).a = (float)(int)((ulong)uVar4 >> 0x20);
					(a.skyTopColor).r = (float)(int)uVar3;
					(a.skyTopColor).g = (float)(int)((ulong)uVar3 >> 0x20);
					uVar4 = *(undefined8 *)((long)&saved[6].klass + 4);
					uVar3 = *(undefined8 *)((long)&saved[5].monitor + 4);
					(a.ambientSky).b = (float)(int)uVar4;
					(a.ambientSky).a = (float)(int)((ulong)uVar4 >> 0x20);
					(a.ambientSky).r = (float)(int)uVar3;
					(a.ambientSky).g = (float)(int)((ulong)uVar3 >> 0x20);
					uVar4 = *(undefined8 *)((long)&saved[7].klass + 4);
					uVar3 = *(undefined8 *)((long)&saved[6].monitor + 4);
					(a.ambientEquator).b = (float)(int)uVar4;
					(a.ambientEquator).a = (float)(int)((ulong)uVar4 >> 0x20);
					(a.ambientEquator).r = (float)(int)uVar3;
					(a.ambientEquator).g = (float)(int)((ulong)uVar3 >> 0x20);
					uVar4 = *(undefined8 *)((long)&saved[8].klass + 4);
					uVar3 = *(undefined8 *)((long)&saved[7].monitor + 4);
					(a.ambientGround).b = (float)(int)uVar4;
					(a.ambientGround).a = (float)(int)((ulong)uVar4 >> 0x20);
					(a.ambientGround).r = (float)(int)uVar3;
					(a.ambientGround).g = (float)(int)((ulong)uVar3 >> 0x20);
					Wardraft_Environment_OvercastAtmosphere.Apply(a);
				}
		LAB_0283d30c:
				UnityEngine_RenderSettings.set_fog(*(bool *)&saved[1].klass);
				UnityEngine_RenderSettings.set_fogMode(*(int *)((long)&saved[1].klass + 4));
				UnityEngine_RenderSettings.set_fogColor(*&saved[1].monitor);
				UnityEngine_RenderSettings.set_fogStartDistance(*(float *)&saved[2].monitor);
				UnityEngine_RenderSettings.set_fogEndDistance(*(float *)((long)&saved[2].monitor + 4));
				uVar2 = *(undefined4 *)&saved[3].klass;
				if (pcRam0000000005e1a320 == (code *)0x0) {
					pcRam0000000005e1a320 = (code *)func_0x026009d0(&UNK_0117e54b /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a320)(uVar2);
				return;
			}
		}
		else if (saved != null) goto LAB_0283d30c;
		LAB_0283d368:
		ThrowNullReferenceException();
	}

	public object EditorApplyLook(OvercastAtmosphere a)
	{
		float fVar1;
		float fVar2;
		bool bVar3;
		int iVar4;
		Il2CppObject *__this_00;
		float fVar5;
		undefined8 uVar6;
		UnityEngine_Color_o UVar7;

		__this_00 = func_0x02600c80(Wardraft_Maps_MapDefinition_SavedLook_TypeInfo);
		System_Object.ctor(__this_00);
		bVar3 = UnityEngine_RenderSettings.get_fog();
		if (__this_00 != null) {
			*(bool *)&__this_00[1].klass = bVar3;
			iVar4 = UnityEngine_RenderSettings.get_fogMode();
			*(int *)((long)&__this_00[1].klass + 4) = iVar4;
			UVar7 = UnityEngine_RenderSettings.get_fogColor();
			*(float *)&__this_00[1].monitor = UVar7.r;
			*(float *)((long)&__this_00[1].monitor + 4) = UVar7.g;
			*(float *)&__this_00[2].klass = UVar7.b;
			*(float *)((long)&__this_00[2].klass + 4) = UVar7.a;
			fVar5 = UnityEngine_RenderSettings.get_fogStartDistance();
			*(float *)&__this_00[2].monitor = fVar5;
			fVar5 = UnityEngine_RenderSettings.get_fogEndDistance();
			*(float *)((long)&__this_00[2].monitor + 4) = fVar5;
			fVar5 = UnityEngine_RenderSettings.get_fogDensity();
			*(float *)&__this_00[3].klass = fVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(a,null);
			if (bVar3) {
				*(undefined1 *)((long)&__this_00[3].klass + 4) = 1;
				if (a == null) goto LAB_0283cf18;
				*(int *)&__this_00[3].monitor = a.fogMode;
				uVar6 = *(undefined8 *)&a.fogColor;
				*(undefined8 *)((long)&__this_00[4].klass + 4) = *(undefined8 *)&(a.fogColor).b;
				*(undefined8 *)((long)&__this_00[3].monitor + 4) = uVar6;
				*(undefined8 *)((long)&__this_00[8].monitor + 4) = *(undefined8 *)&a.fogStart;
				*(float *)((long)&__this_00[9].klass + 4) = a.fogDensity;
				uVar6 = *(undefined8 *)&a.skyTopColor;
				*(undefined8 *)((long)&__this_00[5].klass + 4) = *(undefined8 *)&(a.skyTopColor).b;
				*(undefined8 *)((long)&__this_00[4].monitor + 4) = uVar6;
				uVar6 = *(undefined8 *)&a.ambientSky;
				*(undefined8 *)((long)&__this_00[6].klass + 4) = *(undefined8 *)&(a.ambientSky).b;
				*(undefined8 *)((long)&__this_00[5].monitor + 4) = uVar6;
				uVar6 = *(undefined8 *)&a.ambientEquator;
				*(undefined8 *)((long)&__this_00[7].klass + 4) = *(undefined8 *)&(a.ambientEquator).b;
				*(undefined8 *)((long)&__this_00[6].monitor + 4) = uVar6;
				uVar6 = *(undefined8 *)&a.ambientGround;
				*(undefined8 *)((long)&__this_00[8].klass + 4) = *(undefined8 *)&(a.ambientGround).b;
				*(undefined8 *)((long)&__this_00[7].monitor + 4) = uVar6;
				a.fogMode = this.fogMode;
				fVar5 = (this.fogColor).a;
				fVar1 = (this.fogColor).r;
				fVar2 = (this.fogColor).g;
				(a.fogColor).b = (this.fogColor).b;
				(a.fogColor).a = fVar5;
				(a.fogColor).r = fVar1;
				(a.fogColor).g = fVar2;
				fVar5 = this.fogEnd;
				a.fogStart = this.fogStart;
				a.fogEnd = fVar5;
				a.fogDensity = this.fogDensity;
				fVar5 = (this.skyTopColor).a;
				fVar1 = (this.skyTopColor).r;
				fVar2 = (this.skyTopColor).g;
				(a.skyTopColor).b = (this.skyTopColor).b;
				(a.skyTopColor).a = fVar5;
				(a.skyTopColor).r = fVar1;
				(a.skyTopColor).g = fVar2;
				fVar5 = (this.ambientSky).a;
				fVar1 = (this.ambientSky).r;
				fVar2 = (this.ambientSky).g;
				(a.ambientSky).b = (this.ambientSky).b;
				(a.ambientSky).a = fVar5;
				(a.ambientSky).r = fVar1;
				(a.ambientSky).g = fVar2;
				fVar5 = (this.ambientEquator).a;
				fVar1 = (this.ambientEquator).r;
				fVar2 = (this.ambientEquator).g;
				(a.ambientEquator).b = (this.ambientEquator).b;
				(a.ambientEquator).a = fVar5;
				(a.ambientEquator).r = fVar1;
				(a.ambientEquator).g = fVar2;
				fVar5 = (this.ambientGround).a;
				fVar1 = (this.ambientGround).r;
				fVar2 = (this.ambientGround).g;
				(a.ambientGround).b = (this.ambientGround).b;
				(a.ambientGround).a = fVar5;
				(a.ambientGround).r = fVar1;
				(a.ambientGround).g = fVar2;
				Wardraft_Environment_OvercastAtmosphere.Apply(a);
			}
			UnityEngine_RenderSettings.set_fog(true);
			UnityEngine_RenderSettings.set_fogMode(this.fogMode);
			UnityEngine_RenderSettings.set_fogColor(this.fogColor);
			UnityEngine_RenderSettings.set_fogStartDistance(this.fogStart);
			UnityEngine_RenderSettings.set_fogEndDistance(this.fogEnd);
			UnityEngine_RenderSettings.set_fogDensity(this.fogDensity);
			return __this_00;
		}
		LAB_0283cf18:
		ThrowNullReferenceException();
	}

	public void EditorRestoreLook(OvercastAtmosphere a, object saved)
	{
		bool bVar1;
		undefined4 uVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		if ((saved == null) || (saved.klass != Wardraft_Maps_MapDefinition_SavedLook_TypeInfo)) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(a,null);
		if (bVar1) {
			if (saved != null) {
				if (*(char *)((long)&saved[3].klass + 4) != '\0') {
					if (a == null) goto LAB_0283d368;
					a.fogMode = *(int *)&saved[3].monitor;
					uVar4 = *(undefined8 *)((long)&saved[4].klass + 4);
					uVar3 = *(undefined8 *)((long)&saved[3].monitor + 4);
					(a.fogColor).b = (float)(int)uVar4;
					(a.fogColor).a = (float)(int)((ulong)uVar4 >> 0x20);
					(a.fogColor).r = (float)(int)uVar3;
					(a.fogColor).g = (float)(int)((ulong)uVar3 >> 0x20);
					uVar3 = *(undefined8 *)((long)&saved[8].monitor + 4);
					a.fogStart = (float)(int)uVar3;
					a.fogEnd = (float)(int)((ulong)uVar3 >> 0x20);
					a.fogDensity = *(float *)((long)&saved[9].klass + 4);
					uVar4 = *(undefined8 *)((long)&saved[5].klass + 4);
					uVar3 = *(undefined8 *)((long)&saved[4].monitor + 4);
					(a.skyTopColor).b = (float)(int)uVar4;
					(a.skyTopColor).a = (float)(int)((ulong)uVar4 >> 0x20);
					(a.skyTopColor).r = (float)(int)uVar3;
					(a.skyTopColor).g = (float)(int)((ulong)uVar3 >> 0x20);
					uVar4 = *(undefined8 *)((long)&saved[6].klass + 4);
					uVar3 = *(undefined8 *)((long)&saved[5].monitor + 4);
					(a.ambientSky).b = (float)(int)uVar4;
					(a.ambientSky).a = (float)(int)((ulong)uVar4 >> 0x20);
					(a.ambientSky).r = (float)(int)uVar3;
					(a.ambientSky).g = (float)(int)((ulong)uVar3 >> 0x20);
					uVar4 = *(undefined8 *)((long)&saved[7].klass + 4);
					uVar3 = *(undefined8 *)((long)&saved[6].monitor + 4);
					(a.ambientEquator).b = (float)(int)uVar4;
					(a.ambientEquator).a = (float)(int)((ulong)uVar4 >> 0x20);
					(a.ambientEquator).r = (float)(int)uVar3;
					(a.ambientEquator).g = (float)(int)((ulong)uVar3 >> 0x20);
					uVar4 = *(undefined8 *)((long)&saved[8].klass + 4);
					uVar3 = *(undefined8 *)((long)&saved[7].monitor + 4);
					(a.ambientGround).b = (float)(int)uVar4;
					(a.ambientGround).a = (float)(int)((ulong)uVar4 >> 0x20);
					(a.ambientGround).r = (float)(int)uVar3;
					(a.ambientGround).g = (float)(int)((ulong)uVar3 >> 0x20);
					Wardraft_Environment_OvercastAtmosphere.Apply(a);
				}
		LAB_0283d30c:
				UnityEngine_RenderSettings.set_fog(*(bool *)&saved[1].klass);
				UnityEngine_RenderSettings.set_fogMode(*(int *)((long)&saved[1].klass + 4));
				UnityEngine_RenderSettings.set_fogColor(*&saved[1].monitor);
				UnityEngine_RenderSettings.set_fogStartDistance(*(float *)&saved[2].monitor);
				UnityEngine_RenderSettings.set_fogEndDistance(*(float *)((long)&saved[2].monitor + 4));
				uVar2 = *(undefined4 *)&saved[3].klass;
				if (pcRam0000000005e1a320 == (code *)0x0) {
					pcRam0000000005e1a320 = (code *)func_0x026009d0(&UNK_0117e54b /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a320)(uVar2);
				return;
			}
		}
		else if (saved != null) goto LAB_0283d30c;
		LAB_0283d368:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Func_NetworkedGrabbable__int__float__o **ppSVar4;
		System_Delegate_o *d2;
		MethodInfo *extraout_x1;
		Wardraft_Network_Items_ItemNetwork_o *pWVar5;
		Wardraft_Network_Items_ItemNetwork_o *pWVar6;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar7;
		System_Func_NetworkedGrabbable__int__float__o *pSVar8;

		pWVar6 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		ppWVar7 = &this.hookedItems;
		pWVar5 = *ppWVar7;
		if (pWVar6 != pWVar5) {
			if (pWVar5 != null) {
				pSVar8 = pWVar5._LooseLifetimeFor_k__BackingField;
				d2 =  func_0x02600c80(System_Func<NetworkedGrabbable,_int,_float>_TypeInfo);
				System_Func<object,_int,_float>.ctor(d2,this, (longlong)Method_Wardraft_Maps_MapDefinition_LooseLifetimeFor__, 0x0);
				bVar3 = System_Delegate.op_Equality(pSVar8,d2);
				if (bVar3) {
					ppSVar4 = &(*ppWVar7)._LooseLifetimeFor_k__BackingField;
					*ppSVar4 = 0x0;
					goto code_r0x026009b8;
				}
			}
			*ppWVar7 = pWVar6;
			func_0x026009b8(ppWVar7,pWVar6);
		}
		if ((pWVar6 == null) || (ppSVar4 = &pWVar6._LooseLifetimeFor_k__BackingField, *ppSVar4 != null)) {
			return;
		}
		pSVar8 =  func_0x02600c80(System_Func<NetworkedGrabbable,_int,_float>_TypeInfo);
		System_Func<object,_int,_float>.ctor(pSVar8,this, (longlong)Method_Wardraft_Maps_MapDefinition_LooseLifetimeFor__, 0x0);
		*ppSVar4 = pSVar8;
		code_r0x026009b8:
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

	private float LooseLifetimeFor(NetworkedGrabbable item, int tag)
	{
		UnityEngine_Vector3_o spot;
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		Wardraft_Network_Items_ItemNetwork_o *pWVar2;
		Wardraft_Network_Items_NetworkedGun_o *x;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o UStack_40;

		UStack_40.z = 0.0;
		UStack_40.x = 0.0;
		UStack_40.y = 0.0;
		pWVar2 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		if (pWVar2 == null) {
			fVar4 = 120.0;
		}
		else {
			fVar4 = pWVar2._LooseLifetime_k__BackingField;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(item,null);
		if (bVar1) {
			if (item == null) {
		LAB_0283d764:
				ThrowNullReferenceException();
			}
			x = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if ((Wardraft_Combat_LootDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Combat_LootDirector.TryGetSpot(tag,&UStack_40);
				if (bVar1) {
					__this_00 = UnityEngine_Component.get_transform(item);
					if (__this_00 == null) goto LAB_0283d764;
					item_00 = UnityEngine_Transform.get_position(__this_00);
					spot.z = UStack_40.z;
					spot.x = UStack_40.x;
					spot.y = UStack_40.y;
					bVar1 = Wardraft_Maps_LootRules.OnSpot(item_00,spot,0.55,method_00);
				}
				else {
					bVar1 = false;
				}
				fVar4 = this.looseGunLifetime;
				goto LAB_0283d73c;
			}
		}
		bVar1 = false;
		LAB_0283d73c:
		fVar3 = INFINITY;
		if (bVar1 == false) {
			fVar3 = fVar4;
		}
		return fVar3;
	}

	private int SpawnCount()
	{
		System_Object_array *pSVar1;

		pSVar1 = UnityEngine_Component.GetComponentsInChildren<object>(this,  Method_UnityEngine_Component_GetComponentsInChildren<SpawnPoint>__);
		if (pSVar1 != null) {
			return (int)pSVar1.Length;
		}
		ThrowNullReferenceException();
	}

	private int LootCount()
	{
		System_Object_array *pSVar1;

		pSVar1 = UnityEngine_Component.GetComponentsInChildren<object>(this,  Method_UnityEngine_Component_GetComponentsInChildren<LootSpawnPoint>__);
		if (pSVar1 != null) {
			return (int)pSVar1.Length;
		}
		ThrowNullReferenceException();
	}

	private void OnDrawGizmos()
	{
		UnityEngine_Color_o value;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_20;
		float fStack_1c;
		float fStack_18;

		value.b = 0.2;
		value.a = 0.8;
		value.r = 1.0;
		value.g = 0.3;
		UnityEngine_Gizmos.set_color(value);
		fStack_2c = (this.area).ceiling;
		fStack_20 = (this.area).center.x;
		fStack_18 = (this.area).center.z;
		fStack_30 = (this.area).size.x;
		fStack_28 = (this.area).size.y;
		fStack_1c = (this.area).groundY + fStack_2c * 0.5;
		if (pcRam0000000005e19ec0 == (code *)0x0) {
			pcRam0000000005e19ec0 = (code *)func_0x026009d0(&UNK_01184d7e /* constant table: int[] {1953066581, 1735279993, 778399337, 1836738887} */);
		}
		(*pcRam0000000005e19ec0)(&fStack_20,&fStack_30);
		return;
	}

	public void .ctor()
	{
		this.mapName = "Winter";
		func_0x026009b8();
		(this.area).groundY = 0.0;
		(this.area).ceiling = 30.0;
		(this.area).size.x = 80.0;
		(this.area).size.y = 80.0;
		this.fogDensity = 0.017;
		(this.skyTopColor).r = 0.44;
		this.fogStart = 6.0;
		this.fogEnd = 130.0;
		(this.area).tolerance = 0.3;
		*(undefined8 *)&(this.skyTopColor).a = 0x3eeb851f3f800000;
		(this.skyTopColor).g = 0.51;
		(this.skyTopColor).b = 0.61;
		this.looseGunLifetime = 20.0;
		this.spawnVariety = 1;
		*(undefined8 *)&(this.ambientSky).a = 0x3ec7ae143f800000;
		(this.ambientSky).g = 0.51;
		(this.ambientSky).b = 0.59;
		this.fogMode = 3;
		*(undefined8 *)&(this.ambientEquator).a = 0x3e8f5c293f800000;
		(this.ambientEquator).g = 0.43;
		(this.ambientEquator).b = 0.5;
		(this.area).center.z = 0.0;
		(this.fogColor).b = 0.645;
		(this.fogColor).a = 1.0;
		(this.fogColor).r = 0.47;
		(this.fogColor).g = 0.54;
		(this.area).center.x = 0.0;
		(this.area).center.y = 0.0;
		this.spawnGunInHolster = true;
		this.overrideFog = true;
		(this.ambientGround).a = 1.0;
		(this.ambientGround).g = 0.3;
		(this.ambientGround).b = 0.34;
		this.giveSpawnGun = true;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

