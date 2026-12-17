// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class DeathScreenSettings.GunName // TypeDefIndex: 1660
{
	// Fields
	[Tooltip("The gun's GunData asset name (e.g. PistolData).")]
	public string gunData; // 0x10
	[Tooltip("What the death screen / kill feed calls it.")]
	public string display; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
public class DeathScreenSettings.WeaponIcon // TypeDefIndex: 1661
{
	// Fields
	[Tooltip("GunData asset name (e.g. PistolData), or Knife / Grenade.")]
	public string key; // 0x10
	public Texture2D icon; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Combat
[CreateAssetMenu(menuName = "WARDRAFT/Death Screen Settings", fileName = "DeathScreenSettings")]
public class DeathScreenSettings : ScriptableObject // TypeDefIndex: 1662
{
	// Fields
	[Header("Death lines (2026-11-13): THE ONE wording of every death, used by the death screen AND the kill feed")]
	[Tooltip("{killer} / {victim} = names ({victim} = 'YOU' on your own death screen), {a_weapon} = 'a PISTOL' / 'an ...', {self} = themselves / yourself, {their} = their / your. Gun unknown: the ' with {a_weapon}' part is dropped.")]
	public string lineShot; // 0x18
	public string lineHeadshot; // 0x20
	public string lineKnife; // 0x28
	public string lineThrownKnife; // 0x30
	public string lineGrenade; // 0x38
	public string lineFire; // 0x40
	public string lineSelfShot; // 0x48
	public string lineSelfGrenade; // 0x50
	public string lineSelfFire; // 0x58
	public string lineCrushed; // 0x60
	public string lineSelfCrushed; // 0x68
	public string lineBarbedWire; // 0x70
	public string lineFall; // 0x78
	public string lineUnknown; // 0x80
	[Tooltip("What {victim} reads on your own death screen.")]
	public string youWord; // 0x88
	[Header("Death screen: what YOU see (ONE line; a headshot uses the gun line)")]
	[Header("OLD (unused since 2026-11-13: the death lines above replace them; kept for old tests)")]
	[Tooltip("Any gun kill (body or head). {a_weapon} = 'A PISTOL' / 'AN ...' (a / an picked by the gun name); gun unknown = the ' WITH {a_weapon}' part is dropped.")]
	public string deathGun; // 0x90
	public string deathKnife; // 0x98
	public string deathThrownKnife; // 0xA0
	public string deathGrenade; // 0xA8
	[Tooltip("Fire from someone else's grenade.")]
	public string deathFire; // 0xB0
	public string deathSelfShot; // 0xB8
	public string deathSelfGrenade; // 0xC0
	public string deathSelfFire; // 0xC8
	[Tooltip("Killer unknown / the world.")]
	public string deathUnknown; // 0xD0
	[Tooltip("Cut to death on the barbed wire of a map's outer wall.")]
	public string deathBarbedWire; // 0xD8
	[Tooltip("Death screen + kill notice lines are written fully in capitals (fits the stencil font).")]
	public bool upperCase; // 0xE0
	[Header("Kill feed (no UI uses it yet): other players' deaths ({killer} / {victim} = 'You' for yourself)")]
	public string feedShot; // 0xE8
	public string feedKnife; // 0xF0
	public string feedThrownKnife; // 0xF8
	public string feedGrenade; // 0x100
	public string feedFire; // 0x108
	public string feedSelfShot; // 0x110
	public string feedSelfGrenade; // 0x118
	public string feedSelfFire; // 0x120
	public string feedUnknown; // 0x128
	public string feedBarbedWire; // 0x130
	[Header("Crushed by a closing steel door (2026-11-11; credit = whoever pressed its button)")]
	public string deathCrushed; // 0x138
	public string deathSelfCrushed; // 0x140
	public string feedCrushed; // 0x148
	public string feedSelfCrushed; // 0x150
	public string killCrushed; // 0x158
	public string killPopupCrushed; // 0x160
	[Header("Gun names (by GunData asset; only ADD lines)")]
	public DeathScreenSettings.GunName[] gunNames; // 0x168
	[Header("Look")]
	[Tooltip("Clean bold sans-serif (Roboto Bold, TextMeshPro SDF, Apache 2.0; see CREDITS.md). Was a stencil font until 2026-11-07.")]
	public TMP_FontAsset font; // 0x170
	[Tooltip("The font's material with the OVERLAY shader (always readable, never hidden by a wall) + a soft shadow.")]
	public Material textMaterial; // 0x178
	[Tooltip("2026-11-13: titles (Barlow Condensed Bold) + its overlay material. Body text = font (Barlow Condensed SemiBold).")]
	public TMP_FontAsset titleFont; // 0x180
	public Material titleMaterial; // 0x188
	[Tooltip("Unlit overlay material for the red accent line and the dark backing plate (WARDRAFT/OverlayColor).")]
	public Material overlayMaterial; // 0x190
	public Color titleColor; // 0x198
	public Color subColor; // 0x1A8
	public Color accentColor; // 0x1B8
	public Color countdownColor; // 0x1C8
	[Tooltip("Dark plate behind the text (alpha 0 = none).")]
	public Color plateColor; // 0x1D8
	[Tooltip("Distance of the panel in front of your eyes (m).")]
	public float distance; // 0x1E8
	[Tooltip("Panel centre below eye level (m).")]
	public float dropBelowEyes; // 0x1EC
	[Tooltip("The panel only starts following when you look this far away from it (degrees)...")]
	public float followDeadZone; // 0x1F0
	[Tooltip("...and then follows at this rate (1/s; higher = snappier).")]
	public float followRate; // 0x1F4
	[Tooltip("Panel can tilt up / down at most this much (degrees).")]
	public float maxPitch; // 0x1F8
	[Tooltip("Width of the text block (m at 'distance').")]
	public float width; // 0x1FC
	[Tooltip("Font sizes (TextMeshPro world units).")]
	public float titleSize; // 0x200
	[Tooltip("Font sizes (TextMeshPro world units).")]
	public float titleMinSize; // 0x204
	[Tooltip("Font sizes (TextMeshPro world units).")]
	public float subSize; // 0x208
	[Tooltip("Font sizes (TextMeshPro world units).")]
	public float countdownSize; // 0x20C
	[Tooltip("Font sizes (TextMeshPro world units).")]
	public float labelSize; // 0x210
	public string countdownLabel; // 0x218
	[Header("Death screen panel (2026-11-07 redesign: frosted glass, see References/death_screen_reference.png)")]
	public string deathHeading; // 0x220
	[Tooltip("Small line at the bottom of the panel.")]
	public string deployingText; // 0x228
	[Tooltip("Small word inside the countdown ring.")]
	public string ringLabel; // 0x230
	[Tooltip("The cause line under the skull is written fully in capitals (off = as typed, e.g. 'Killed by NAME with GUN').")]
	public bool deathLineUpperCase; // 0x238
	[Tooltip("Player + gun names in the cause line are written in capitals.")]
	public bool deathNamesUpperCase; // 0x239
	[Tooltip("WARDRAFT/OverlayFrost material with the frost noise (_Frost 1): the glass plates.")]
	public Material frostMaterial; // 0x240
	[Tooltip("WARDRAFT/OverlayFrost material without frost (_Frost 0): borders, ring, icons (texture set per part).")]
	public Material uiMaterial; // 0x248
	[Tooltip("Panel size (m) + corner radius (m).")]
	public Vector2 panelSize; // 0x250
	public float panelCornerRadius; // 0x258
	[Tooltip("Glass tint: top / bottom of the panel (alpha = how see-through).")]
	public Color panelTop; // 0x25C
	[Tooltip("Glass tint: top / bottom of the panel (alpha = how see-through).")]
	public Color panelBottom; // 0x26C
	[Tooltip("Thin light border: top / bottom colour, width (m).")]
	public Color borderTop; // 0x27C
	[Tooltip("Thin light border: top / bottom colour, width (m).")]
	public Color borderBottom; // 0x28C
	public float borderWidth; // 0x29C
	[Tooltip("Countdown ring: drained part (track) / remaining part colour, radius, thickness (m).")]
	public Color ringTrackColor; // 0x2A0
	[Tooltip("Countdown ring: drained part (track) / remaining part colour, radius, thickness (m).")]
	public Color ringColor; // 0x2B0
	public float ringRadius; // 0x2C0
	public float ringThickness; // 0x2C4
	[Tooltip("Footer accent lines either side of 'Deploying...'.")]
	public Color footerLineColor; // 0x2C8
	[Tooltip("Text sizes (TextMeshPro world units) on the panel; skull size (m).")]
	public float headingSize; // 0x2D8
	[Tooltip("Text sizes (TextMeshPro world units) on the panel; skull size (m).")]
	public float causeSize; // 0x2DC
	[Tooltip("Text sizes (TextMeshPro world units) on the panel; skull size (m).")]
	public float ringLabelSize; // 0x2E0
	[Tooltip("Text sizes (TextMeshPro world units) on the panel; skull size (m).")]
	public float ringTimeSize; // 0x2E4
	[Tooltip("Text sizes (TextMeshPro world units) on the panel; skull size (m).")]
	public float footerSize; // 0x2E8
	[Tooltip("Text sizes (TextMeshPro world units) on the panel; skull size (m).")]
	public float panelSkullSize; // 0x2EC
	[Tooltip("WARDRAFT/Desaturate material (one grab + one quad, only drawn while dead).")]
	[Header("Grey world while dead")]
	public Material desaturateMaterial; // 0x2F0
	[Range(0, 1)]
	public float desaturation; // 0x2F8
	[Tooltip("Seconds to fade the colour out on death / back in on respawn.")]
	public float desaturateFadeIn; // 0x2FC
	[Tooltip("Seconds to fade the colour out on death / back in on respawn.")]
	public float desaturateFadeOut; // 0x300
	[Header("Countdown sounds")]
	[Tooltip("Low tick, once per second of the countdown.")]
	public SoundSet tick; // 0x308
	[Tooltip("Short whoosh when you respawn.")]
	public SoundSet respawnWhoosh; // 0x310
	[Tooltip("Fade to black at the end of the countdown / back in at the spawn (s).")]
	public float respawnFade; // 0x318
	[Tooltip("Closest / farthest the camera may be from the corpse (m). Hard limit: never more than maxDistance.")]
	[Header("Death cam (local only, orbits your corpse)")]
	public float minDistance; // 0x31C
	[Tooltip("Closest / farthest the camera may be from the corpse (m). Hard limit: never more than maxDistance.")]
	[Header("Death cam (local only, orbits your corpse)")]
	public float maxDistance; // 0x320
	[Tooltip("Never higher than this above the corpse (m).")]
	public float maxHeight; // 0x324
	[Tooltip("Orbit speed at full right-stick (degrees / s).")]
	public float orbitSpeed; // 0x328
	[Tooltip("Zoom speed at full left-stick (m / s).")]
	public float zoomSpeed; // 0x32C
	[Tooltip("How quickly the orbit / zoom follow the stick (s, smoothing).")]
	public float smoothTime; // 0x330
	[Tooltip("Stick dead zone.")]
	public float stickDeadZone; // 0x334
	[Tooltip("Camera keeps this far away from walls / floors / roofs (m; sphere cast radius).")]
	public float wallClearance; // 0x338
	[Tooltip("Camera start: this far back from where your head was (m) and this much higher, so your body is in view.")]
	public float startBack; // 0x33C
	[Tooltip("Camera start: this far back from where your head was (m) and this much higher, so your body is in view.")]
	public float startUp; // 0x340
	[Tooltip("Elevation limits of the orbit (degrees above the corpse).")]
	public float minElevation; // 0x344
	[Tooltip("Elevation limits of the orbit (degrees above the corpse).")]
	public float maxElevation; // 0x348
	[Header("Kill notice (when YOU kill someone; only you see it)")]
	[Tooltip("{victim} = the name of the player you killed, {a_weapon} = 'A PISTOL' / 'AN ...'.")]
	public string killGun; // 0x350
	public string killKnife; // 0x358
	public string killThrownKnife; // 0x360
	public string killGrenade; // 0x368
	[Tooltip("Fire from your grenade.")]
	public string killFire; // 0x370
	[Tooltip("Any other cause.")]
	public string killOther; // 0x378
	[Tooltip("Our own skull icon (white on transparent; Tools > WARDRAFT > Combat > Setup Kill Feedback).")]
	public Texture2D skullTexture; // 0x380
	[Tooltip("WARDRAFT/OverlayTexture material for the skull (always on top).")]
	public Material iconMaterial; // 0x388
	[Tooltip("Distance in front of you (m) and how far below your view centre (degrees).")]
	public float killNoticeDistance; // 0x390
	[Tooltip("Distance in front of you (m) and how far below your view centre (degrees).")]
	public float killNoticeBelow; // 0x394
	[Tooltip("Text size (TextMeshPro world units) / skull size (m) / row height (m).")]
	public float killNoticeTextSize; // 0x398
	[Tooltip("Text size (TextMeshPro world units) / skull size (m) / row height (m).")]
	public float killNoticeSkullSize; // 0x39C
	[Tooltip("Text size (TextMeshPro world units) / skull size (m) / row height (m).")]
	public float killNoticeRowSpacing; // 0x3A0
	[Tooltip("Widest a notice may be (skull + text, m). Longer lines shrink down to the min text size, then wrap to 2 lines.")]
	public float killNoticeMaxWidth; // 0x3A4
	[Tooltip("Widest a notice may be (skull + text, m). Longer lines shrink down to the min text size, then wrap to 2 lines.")]
	public float killNoticeMinTextSize; // 0x3A8
	[Tooltip("Pop in (s), stay (s), fade out (s).")]
	public float killNoticePop; // 0x3AC
	[Tooltip("Pop in (s), stay (s), fade out (s).")]
	public float killNoticeStay; // 0x3B0
	[Tooltip("Pop in (s), stay (s), fade out (s).")]
	public float killNoticeFade; // 0x3B4
	[Tooltip("Most notices on screen at once (quick kills stack, the oldest goes first).")]
	public int killNoticeMaxRows; // 0x3B8
	[Header("Kill popup (2026-11-07: ONE small frosted card, see References/kill_popup_reference.png)")]
	[Tooltip("Name line. {victim} = the killed player's name.")]
	public string killPopupName; // 0x3C0
	[Tooltip("Weapon line when it isn't a gun (a gun shows its name from 'Gun names').")]
	public string killPopupKnife; // 0x3C8
	[Tooltip("Weapon line when it isn't a gun (a gun shows its name from 'Gun names').")]
	public string killPopupThrownKnife; // 0x3D0
	[Tooltip("Weapon line when it isn't a gun (a gun shows its name from 'Gun names').")]
	public string killPopupGrenade; // 0x3D8
	[Tooltip("Weapon line when it isn't a gun (a gun shows its name from 'Gun names').")]
	public string killPopupFire; // 0x3E0
	[Tooltip("Multi-kill line above the name: 2, 3, 4 kills; 5 and more use killStreakMany ({n} = the count).")]
	public string[] killStreakNames; // 0x3E8
	public string killStreakMany; // 0x3F0
	[Tooltip("A kill within this many seconds of your previous one continues the streak (dying resets it).")]
	public float killStreakWindow; // 0x3F8
	[Tooltip("Flat white weapon silhouettes (Tools > WARDRAFT > Combat > Setup Death Screen + Kill Popup Look renders them).")]
	public DeathScreenSettings.WeaponIcon[] weaponIcons; // 0x400
	public Color popupTop; // 0x408
	public Color popupBottom; // 0x418
	public Color popupBorderTop; // 0x428
	public Color popupBorderBottom; // 0x438
	[Tooltip("Colour of the multi-kill line (muted amber).")]
	public Color streakColor; // 0x448
	[Tooltip("Text sizes (TextMeshPro units), skull size, weapon icon box (max height / max width, m), card padding (m).")]
	public float popupNameSize; // 0x458
	[Tooltip("Text sizes (TextMeshPro units), skull size, weapon icon box (max height / max width, m), card padding (m).")]
	public float popupStreakSize; // 0x45C
	[Tooltip("Text sizes (TextMeshPro units), skull size, weapon icon box (max height / max width, m), card padding (m).")]
	public float popupGunSize; // 0x460
	[Tooltip("Text sizes (TextMeshPro units), skull size, weapon icon box (max height / max width, m), card padding (m).")]
	public float popupSkullSize; // 0x464
	[Tooltip("Text sizes (TextMeshPro units), skull size, weapon icon box (max height / max width, m), card padding (m).")]
	public float popupIconHeight; // 0x468
	[Tooltip("Text sizes (TextMeshPro units), skull size, weapon icon box (max height / max width, m), card padding (m).")]
	public float popupIconMaxWidth; // 0x46C
	[Tooltip("Text sizes (TextMeshPro units), skull size, weapon icon box (max height / max width, m), card padding (m).")]
	public float popupPadding; // 0x470
	private static DeathScreenSettings cached; // 0x0

	// Properties
	public TMP_FontAsset TitleFont { get; }
	public Material TitleMaterial { get; }

	// Methods

	public TMP_FontAsset get_TitleFont()
	{
		long lVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		TMPro_TMP_FontAsset_o *x;

		x = this.titleFont;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		lVar1 = 0x180;
		if (!bVar2) {
			lVar1 = 0x170;
		}
		return *(TMPro_TMP_FontAsset_o **)((long)&this.klass + lVar1);
	}

	public Material get_TitleMaterial()
	{
		long lVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.titleMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		lVar1 = 0x188;
		if (!bVar2) {
			lVar1 = 0x178;
		}
		return *(UnityEngine_Material_o **)((long)&this.klass + lVar1);
	}

	public void Style(TextMeshPro t, bool title, int queue = 0)
	{
		bool bVar1;
		TMPro_TMP_FontAsset_o *value;
		UnityEngine_Object_o *x;
		UnityEngine_Renderer_o *__this_00;
		TMPro_TextMeshPro_o *extraout_x1;
		TMPro_TextMeshPro_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_Vector4_StaticFields *pUVar2;

		method_00 = t;
		if (title) {
			value = Wardraft_Combat_DeathScreenSettings.get_TitleFont(this,method_00);
			x =  Wardraft_Combat_DeathScreenSettings.get_TitleMaterial(this,method_01);
		}
		else {
			value = this.font;
			x = this.textMaterial;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(value,null);
		if (bVar1) {
			if (t == null) goto LAB_02becc70;
			TMPro_TMP_Text.set_font(t,value);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_02 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (0 < queue) {
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x =  Wardraft_Combat_FrostUi.Queued(x,queue,method_02);
			}
			if (t == null) goto LAB_02becc70;
			(*(t.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (t,x,(t.klass.vtable)._68_set_fontSharedMaterial.method);
		}
		else if (t == null) goto LAB_02becc70;
		TMPro_TMP_Text.set_enableWordWrapping(t,false);
		pUVar2 = UnityEngine_Vector4_TypeInfo.static_fields;
		(*(t.klass.vtable)._74_set_margin.methodPtr) ((pUVar2.zeroVector).x,(pUVar2.zeroVector).y,(pUVar2.zeroVector).z, (pUVar2.zeroVector).w,t,(t.klass.vtable)._74_set_margin.method);
		__this_00 =  UnityEngine_Component.GetComponent<object>(t,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
		if (__this_00 != null) {
			UnityEngine_Renderer.set_shadowCastingMode(__this_00,0);
			if (pcRam0000000005e1a210 == (code *)0x0) {
				pcRam0000000005e1a210 = (code *)func_0x026009d0(&UNK_01173152 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a210)(__this_00,0);
			return;
		}
		LAB_02becc70:
		ThrowNullReferenceException();
	}

	public Texture2D IconFor(string key)
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Texture2D_o *x;
		Wardraft_Combat_DeathScreenSettings_WeaponIcon_array *pWVar4;
		ulong uVar5;
		Wardraft_Combat_DeathScreenSettings_WeaponIcon_o *pWVar6;

		bVar2 = System_String.IsNullOrEmpty(key);
		if (((!bVar2) && (pWVar4 = this.weaponIcons, pWVar4 != null)) && (0 < (int)pWVar4.Length)) {
			uVar5 = 0;
			uVar3 = pWVar4.Length & 0xffffffff;
			do {
				pWVar6 = pWVar4[uVar5];
				if (pWVar6 != null) {
					x = pWVar6.icon;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if ((bVar2) && (bVar2 = System_String.Equals(pWVar6.key,key,5), bVar2))
					{
						return pWVar6.icon;
					}
				}
				uVar1 = (uint)pWVar4.Length;
				uVar3 = (ulong)uVar1;
				uVar5 = uVar5 + 1;
			} while ((long)uVar5 < (long)(int)uVar1);
		}
		return 0x0;
	}

	public string StreakLabel(int count)
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		System_String_o *newValue;
		System_String_o *pSVar4;
		System_String_array *pSVar5;
		int iStack_24;

		iStack_24 = count;
		pSVar4 = "";
		if (1 < count) {
			pSVar5 = this.killStreakNames;
			if (pSVar5 != null) {
				uVar1 = (uint)pSVar5.Length;
				uVar2 = count - 2;
				if ((int)uVar2 < (int)uVar1) {
					if (uVar1 <= uVar2) {
		LAB_02bed0cc:
						ThrowIndexOutOfRangeException();
					}
					bVar3 = System_String.IsNullOrEmpty(pSVar5[uVar2]);
					if (!bVar3) {
						pSVar5 = this.killStreakNames;
						if (pSVar5 != null) {
							if (uVar2 < (uint)pSVar5.Length) {
								return pSVar5[uVar2];
							}
							goto LAB_02bed0cc;
						}
						goto LAB_02bed0c8;
					}
				}
			}
			pSVar4 = "{n}X KILL";
			if (this.killStreakMany != null) {
				pSVar4 = this.killStreakMany;
			}
			newValue = System_Int32.ToString((int)&iStack_24);
			if (pSVar4 == null) {
		LAB_02bed0c8:
				ThrowNullReferenceException();
			}
			pSVar4 = System_String.Replace(pSVar4,"{n}",newValue);
		}
		return pSVar4;
	}

	public static DeathScreenSettings Get()
	{
		bool bVar1;
		Wardraft_Combat_DeathScreenSettings_o *pWVar2;

		pWVar2 = Wardraft_Combat_DeathScreenSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathScreenSettings",  Method_UnityEngine_Resources_Load<DeathScreenSettings>__);
			Wardraft_Combat_DeathScreenSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Combat_DeathScreenSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Combat_DeathScreenSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathScreenSettings>__);
				Wardraft_Combat_DeathScreenSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Combat_DeathScreenSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Combat_DeathScreenSettings.cached;
	}

	public string GunDisplayName(string gunData)
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		System_String_o *b;
		undefined8 uVar4;
		undefined8 uVar5;
		System_String_o **ppSVar6;
		undefined8 uVar7;
		System_String_o *pSVar8;
		ulong uVar9;
		Wardraft_Combat_DeathScreenSettings_GunName_array *pWVar10;
		ulong uVar11;
		Wardraft_Combat_DeathScreenSettings_GunName_o *pWVar12;

		bVar3 = System_String.IsNullOrEmpty(gunData);
		b = "";
		if (!bVar3) {
			b = Wardraft_Weapons_GunData.BaseName(gunData);
			pWVar10 = this.gunNames;
			if ((pWVar10 != null) && (0 < (int)pWVar10.Length)) {
				uVar11 = 0;
				uVar9 = pWVar10.Length & 0xffffffff;
				do {
					pWVar12 = pWVar10[uVar11];
					if (pWVar12 != null) {
						bVar3 = System_String.Equals(pWVar12.gunData,b,5);
						if (bVar3) {
							return pWVar12.display;
						}
						uVar9 = (ulong)(uint)pWVar10.Length;
					}
					uVar11 = uVar11 + 1;
				} while ((long)uVar11 < (long)(int)uVar9);
			}
			bVar3 = System_String.EndsWith(b,"Data");
			if (bVar3) {
				iVar2 = b._stringLength + -4;
				iVar1 = b._stringLength;
				if (iVar1 < 0) {
					func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"startIndex");
					ppSVar6 = &"startIndex cannot be larger than length of string.";
				}
				else if (iVar2 < 0) {
					func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"length");
					ppSVar6 = &"Length cannot be less than zero.";
				}
				else {
					if (-1 < iVar1 - iVar2) {
						if (iVar2 == 0) {
							b = string.Empty;
						}
						else if (iVar1 != iVar2) {
							pSVar8 = func_0x026167fc(iVar2);
							FUN_04b7d82c(&pSVar8._firstChar,&b._firstChar,iVar2 * 2,0);
							return pSVar8;
						}
						return b;
					}
					func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"length");
					ppSVar6 = &"Index and length must refer to a location within the string.";
				}
				uVar7 = func_0x02600a20(ppSVar6);
				FUN_04aa2428(uVar4,uVar5,uVar7,0);
				uVar5 = func_0x02600a20(&Method_System_String_Substring__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		return b;
	}

	public void .ctor()
	{
		Wardraft_Combat_DeathScreenSettings_GunName_array *pWVar1;
		Wardraft_Combat_DeathScreenSettings_GunName_o *pWVar2;
		long lVar3;
		Wardraft_Audio_SoundSet_o *pWVar4;
		System_String_array *pSVar5;
		Wardraft_Combat_DeathScreenSettings_WeaponIcon_array *pWVar6;
		undefined8 uVar7;

		this.lineShot = "{killer} shot {victim} with {a_weapon}";
		func_0x026009b8();
		this.lineHeadshot = "{killer} shot {victim} in the head with {a_weapon}";
		func_0x026009b8();
		this.lineKnife = "{killer} stabbed {victim} to death";
		func_0x026009b8();
		this.lineThrownKnife = "{killer} killed {victim} with a thrown knife";
		func_0x026009b8();
		this.lineGrenade = "{killer} blew {victim} up with a grenade";
		func_0x026009b8();
		this.lineFire = "{victim} burned to death from {killer}'s grenade";
		func_0x026009b8();
		this.lineSelfShot = "{victim} shot {self}";
		func_0x026009b8();
		this.lineSelfGrenade = "{victim} blew {self} up";
		func_0x026009b8();
		this.lineSelfFire = "{victim} burned to death";
		func_0x026009b8();
		this.lineCrushed = "{killer} crushed {victim} with a steel door";
		func_0x026009b8();
		this.lineSelfCrushed = "{victim} got crushed by a steel door";
		func_0x026009b8();
		this.lineBarbedWire = "{victim} bled out on the barbed wire";
		func_0x026009b8();
		this.lineFall = "{victim} fell to {their} death";
		func_0x026009b8();
		this.lineUnknown = "{victim} died";
		func_0x026009b8();
		this.youWord = "YOU";
		func_0x026009b8();
		this.deathGun = "{killer} KILLED YOU WITH {a_weapon}";
		func_0x026009b8();
		this.deathKnife = "{killer} STABBED YOU TO DEATH";
		func_0x026009b8();
		this.deathThrownKnife = "{killer} KILLED YOU WITH A THROWN KNIFE";
		func_0x026009b8();
		this.deathGrenade = "{killer} BLEW YOU UP";
		func_0x026009b8();
		this.deathFire = "YOU BURNED TO DEATH FROM {killer}'S GRENADE";
		func_0x026009b8();
		this.deathSelfShot = "YOU SHOT YOURSELF";
		func_0x026009b8();
		this.deathSelfGrenade = "YOU BLEW YOURSELF UP";
		func_0x026009b8();
		this.deathSelfFire = "YOU BURNED TO DEATH";
		func_0x026009b8();
		this.deathUnknown = "YOU DIED";
		func_0x026009b8();
		this.deathBarbedWire = "Barbed wire";
		func_0x026009b8();
		this.upperCase = true;
		this.feedShot = "{killer} killed {victim} with {a_weapon}";
		func_0x026009b8();
		this.feedKnife = "{killer} stabbed {victim}";
		func_0x026009b8();
		this.feedThrownKnife = "{killer} hit {victim} with a thrown knife";
		func_0x026009b8(&this.feedThrownKnife);
		this.feedGrenade = "{killer} blew up {victim}";
		func_0x026009b8(&this.feedGrenade);
		this.feedFire = "{victim} burned to death ({killer}'s grenade)";
		func_0x026009b8(&this.feedFire);
		this.feedSelfShot = "{victim} shot themselves";
		func_0x026009b8(&this.feedSelfShot);
		this.feedSelfGrenade = "{victim} blew themselves up";
		func_0x026009b8(&this.feedSelfGrenade);
		this.feedSelfFire = "{victim} burned to death";
		func_0x026009b8(&this.feedSelfFire);
		this.feedUnknown = "{victim} died";
		func_0x026009b8(&this.feedUnknown);
		this.feedBarbedWire = "{victim} died on the barbed wire";
		func_0x026009b8(&this.feedBarbedWire);
		this.deathCrushed = "CRUSHED BY {killer}";
		func_0x026009b8(&this.deathCrushed);
		this.deathSelfCrushed = "YOU CRUSHED YOURSELF";
		func_0x026009b8(&this.deathSelfCrushed);
		this.feedCrushed = "{victim}: Crushed by {killer}";
		func_0x026009b8(&this.feedCrushed);
		this.feedSelfCrushed = "{victim} got crushed by a door";
		func_0x026009b8(&this.feedSelfCrushed);
		this.killCrushed = "YOU CRUSHED {victim}";
		func_0x026009b8(&this.killCrushed);
		this.killPopupCrushed = "STEEL DOOR";
		func_0x026009b8(&this.killPopupCrushed);
		pWVar1 =  func_0x02600adc(Wardraft_Combat_DeathScreenSettings_GunName___TypeInfo,10);
		pWVar2 =  func_0x02600c80(Wardraft_Combat_DeathScreenSettings_GunName_TypeInfo);
		System_Object.ctor(pWVar2);
		if (pWVar2 != null) {
			pWVar2.gunData = "PistolData";
			func_0x026009b8();
			pWVar2.display = "OG PISTOL";
			func_0x026009b8();
			if (pWVar1 != null) {
				lVar3 = func_0x02600b70(pWVar2,(((pWVar1.obj).klass)._1).element_class);
				if (lVar3 == 0) {
		LAB_02bee480:
					uVar7 = func_0x02600cac();
					FUN_02600b5c(uVar7,0);
				}
				if ((int)pWVar1.Length == 0) {
		LAB_02bee47c:
					ThrowIndexOutOfRangeException();
				}
				pWVar1[0] = pWVar2;
				func_0x026009b8(pWVar1.m_Items,pWVar2);
				pWVar2 =  func_0x02600c80(Wardraft_Combat_DeathScreenSettings_GunName_TypeInfo);
				System_Object.ctor(pWVar2);
				if (pWVar2 != null) {
					pWVar2.gunData = "TEC9Data";
					func_0x026009b8();
					pWVar2.display = "TEC-9";
					func_0x026009b8();
					lVar3 = func_0x02600b70(pWVar2,(((pWVar1.obj).klass)._1).element_class);
					if (lVar3 == 0) goto LAB_02bee480;
					if ((uint)pWVar1.Length < 2) goto LAB_02bee47c;
					pWVar1[1] = pWVar2;
					func_0x026009b8(pWVar1.m_Items + 1,pWVar2);
					pWVar2 =  func_0x02600c80(Wardraft_Combat_DeathScreenSettings_GunName_TypeInfo);
					System_Object.ctor(pWVar2);
					if (pWVar2 != null) {
						pWVar2.gunData = "Harrow12Data";
						func_0x026009b8();
						pWVar2.display = "WREN 12";
						func_0x026009b8();
						lVar3 = func_0x02600b70(pWVar2,(((pWVar1.obj).klass)._1).element_class);
						if (lVar3 == 0) goto LAB_02bee480;
						if ((uint)pWVar1.Length < 3) goto LAB_02bee47c;
						pWVar1[2] = pWVar2;
						func_0x026009b8(pWVar1.m_Items + 2,pWVar2);
						pWVar2 =  func_0x02600c80(Wardraft_Combat_DeathScreenSettings_GunName_TypeInfo);
						System_Object.ctor(pWVar2);
						if (pWVar2 != null) {
							pWVar2.gunData = "MartenC5Data";
							func_0x026009b8();
							pWVar2.display = "C5";
							func_0x026009b8();
							lVar3 = func_0x02600b70(pWVar2,(((pWVar1.obj).klass)._1).element_class);
							if (lVar3 == 0) goto LAB_02bee480;
							if ((uint)pWVar1.Length < 4) goto LAB_02bee47c;
							pWVar1[3] = pWVar2;
							func_0x026009b8(pWVar1.m_Items + 3,pWVar2);
							pWVar2 =  func_0x02600c80(Wardraft_Combat_DeathScreenSettings_GunName_TypeInfo);
							System_Object.ctor(pWVar2);
							if (pWVar2 != null) {
								pWVar2.gunData = "Taiga39Data";
								func_0x026009b8();
								pWVar2.display = "JRACO";
								func_0x026009b8();
								lVar3 = func_0x02600b70(pWVar2,(((pWVar1.obj).klass)._1).element_class);
								if (lVar3 == 0) goto LAB_02bee480;
								if ((uint)pWVar1.Length < 5) goto LAB_02bee47c;
								pWVar1[4] = pWVar2;
								func_0x026009b8(pWVar1.m_Items + 4,pWVar2);
								pWVar2 =  func_0x02600c80(Wardraft_Combat_DeathScreenSettings_GunName_TypeInfo);
								System_Object.ctor(pWVar2);
								if (pWVar2 != null) {
									pWVar2.gunData = "StoatA2Data";
									func_0x026009b8();
									pWVar2.display = "18C";
									func_0x026009b8();
									lVar3 = func_0x02600b70(pWVar2,(((pWVar1.obj).klass)._1).element_class);
									if (lVar3 == 0) goto LAB_02bee480;
									if ((uint)pWVar1.Length < 6) goto LAB_02bee47c;
									pWVar1[5] = pWVar2;
									func_0x026009b8(pWVar1.m_Items + 5,pWVar2);
									pWVar2 =  func_0x02600c80(Wardraft_Combat_DeathScreenSettings_GunName_TypeInfo);
									System_Object.ctor(pWVar2);
									if (pWVar2 != null) {
										pWVar2.gunData = "WrenPDWData";
										func_0x026009b8();
										pWVar2.display = "PD7";
										func_0x026009b8();
										lVar3 = func_0x02600b70(pWVar2,(((pWVar1.obj).klass)._1).element_class);
										if (lVar3 == 0) goto LAB_02bee480;
										if ((uint)pWVar1.Length < 7) goto LAB_02bee47c;
										pWVar1[6] = pWVar2;
										func_0x026009b8(pWVar1.m_Items + 6,pWVar2);
										pWVar2 =  func_0x02600c80(Wardraft_Combat_DeathScreenSettings_GunName_TypeInfo);
										System_Object.ctor(pWVar2);
										if (pWVar2 != null) {
											pWVar2.gunData = "Hornet50Data";
											func_0x026009b8();
											pWVar2.display = "P60";
											func_0x026009b8();
											lVar3 = func_0x02600b70(pWVar2,(((pWVar1.obj).klass)._1).element_class);
											if (lVar3 == 0) goto LAB_02bee480;
											if ((uint)pWVar1.Length < 8) goto LAB_02bee47c;
											pWVar1[7] = pWVar2;
											func_0x026009b8(pWVar1.m_Items + 7,pWVar2);
											pWVar2 =  func_0x02600c80(Wardraft_Combat_DeathScreenSettings_GunName_TypeInfo);
											System_Object.ctor(pWVar2);
											if (pWVar2 != null) {
												pWVar2.gunData = "Osprey50Data";
												func_0x026009b8();
												pWVar2.display = "OSPREY 50";
												func_0x026009b8();
												lVar3 = func_0x02600b70(pWVar2,(((pWVar1.obj).klass)._1).element_class);
												if (lVar3 == 0) goto LAB_02bee480;
												if ((uint)pWVar1.Length < 9) goto LAB_02bee47c;
												pWVar1[8] = pWVar2;
												func_0x026009b8(pWVar1.m_Items + 8,pWVar2);
												pWVar2 =  func_0x02600c80(Wardraft_Combat_DeathScreenSettings_GunName_TypeInfo);
												System_Object.ctor(pWVar2);
												if (pWVar2 != null) {
													pWVar2.gunData = "BadgerData";
													func_0x026009b8();
													pWVar2.display = "REVOLVER";
													func_0x026009b8();
													lVar3 = func_0x02600b70(pWVar2,(((pWVar1.obj).klass)._1).element_class);
													if (lVar3 == 0) goto LAB_02bee480;
													if ((uint)pWVar1.Length < 10) goto LAB_02bee47c;
													pWVar1[9] = pWVar2;
													func_0x026009b8(pWVar1.m_Items + 9,pWVar2);
													this.gunNames = pWVar1;
													func_0x026009b8(&this.gunNames,pWVar1);
													(this.titleColor).b = 0.93;
													(this.titleColor).a = 1.0;
													(this.titleColor).r = 0.95;
													(this.titleColor).g = 0.95;
													(this.subColor).b = 0.82;
													(this.subColor).a = 1.0;
													(this.subColor).r = 0.78;
													(this.subColor).g = 0.8;
													(this.accentColor).b = 0.06;
													(this.accentColor).a = 1.0;
													(this.accentColor).r = 0.78;
													(this.accentColor).g = 0.08;
													(this.countdownColor).b = 0.93;
													(this.countdownColor).a = 1.0;
													(this.countdownColor).r = 0.95;
													(this.countdownColor).g = 0.95;
													(this.plateColor).b = 0.04;
													(this.plateColor).a = 0.38;
													(this.plateColor).r = 0.03;
													(this.plateColor).g = 0.035;
													this.followDeadZone = 12.0;
													this.followRate = 2.2;
													this.distance = 2.0;
													this.dropBelowEyes = 0.08;
													this.titleSize = 1.35;
													this.titleMinSize = 0.7;
													this.maxPitch = 30.0;
													this.width = 1.5;
													this.subSize = 0.75;
													this.countdownSize = 3.2;
													this.labelSize = 0.42;
													this.countdownLabel = "RESPAWN IN";
													func_0x026009b8(&this.countdownLabel);
													this.deathHeading = "YOU WERE ELIMINATED";
													func_0x026009b8(&this.deathHeading);
													this.deployingText = "Deploying back into the field";
													func_0x026009b8(&this.deployingText);
													this.ringLabel = "RESPAWN";
													func_0x026009b8(&this.ringLabel);
													this.deathNamesUpperCase = true;
													(this.panelSize).x = 0.98;
													(this.panelSize).y = 0.7;
													(this.panelTop).g = 0.16;
													(this.panelTop).b = 0.2;
													this.panelCornerRadius = 0.045;
													(this.panelTop).r = 0.13;
													(this.panelBottom).g = 0.05;
													(this.panelBottom).b = 0.07;
													*(undefined8 *)&(this.panelTop).a = 0x3d23d70a3f2e147b;
													(this.borderTop).g = 0.94;
													(this.borderTop).b = 1.0;
													*(undefined8 *)&(this.panelBottom).a = 0x3f6666663f4ccccd;
													(this.borderBottom).g = 0.86;
													(this.borderBottom).b = 0.92;
													*(undefined8 *)&(this.borderTop).a = 0x3f4ccccd3ed70a3d;
													this.ringRadius = 0.085;
													this.ringThickness = 0.0085;
													(this.ringColor).b = 1.0;
													(this.ringColor).a = 1.0;
													(this.footerLineColor).b = 1.0;
													(this.footerLineColor).a = 0.85;
													(this.footerLineColor).r = 0.52;
													(this.footerLineColor).g = 0.78;
													(this.ringTrackColor).r = 1.0;
													(this.ringTrackColor).g = 1.0;
													*(undefined8 *)&(this.borderBottom).a = 0x3b3780343e23d70a;
													(this.ringColor).r = 0.52;
													(this.ringColor).g = 0.78;
													(this.ringTrackColor).b = 1.0;
													(this.ringTrackColor).a = 0.13;
													this.ringLabelSize = 0.19;
													this.ringTimeSize = 0.56;
													this.headingSize = 0.72;
													this.causeSize = 0.36;
													this.footerSize = 0.22;
													this.panelSkullSize = 0.06;
													this.desaturation = 0.92;
													this.desaturateFadeIn = 0.8;
													this.desaturateFadeOut = 0.4;
													pWVar4 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
													Wardraft_Audio_SoundSet.ctor(pWVar4);
													if (pWVar4 != null) {
														pWVar4.pitchRandom = 0.0;
														pWVar4.volume = 0.5;
														pWVar4.volumeRandom = 0.0;
														this.tick = pWVar4;
														func_0x026009b8(&this.tick,pWVar4);
														pWVar4 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
														Wardraft_Audio_SoundSet.ctor(pWVar4);
														if (pWVar4 != null) {
															pWVar4.pitchRandom = 0.03;
															pWVar4.volume = 0.55;
															pWVar4.volumeRandom = 0.05;
															this.respawnWhoosh = pWVar4;
															func_0x026009b8(&this.respawnWhoosh,pWVar4);
															this.maxDistance = 3.0;
															this.maxHeight = 2.5;
															this.respawnFade = 0.3;
															this.minDistance = 0.75;
															this.smoothTime = 0.18;
															this.stickDeadZone = 0.15;
															this.orbitSpeed = 110.0;
															this.zoomSpeed = 1.6;
															this.startUp = 0.35;
															this.minElevation = 8.0;
															this.wallClearance = 0.2;
															this.startBack = 0.6;
															this.maxElevation = 72.0;
															this.killGun = "YOU KILLED {victim} WITH {a_weapon}";
															func_0x026009b8(&this.killGun);
															this.killKnife = "YOU STABBED {victim} TO DEATH";
															func_0x026009b8(&this.killKnife);
															this.killThrownKnife = "YOU KILLED {victim} WITH A THROWN KNIFE";
															func_0x026009b8(&this.killThrownKnife);
															this.killGrenade = "YOU BLEW UP {victim}";
															func_0x026009b8(&this.killGrenade);
															this.killFire = "{victim} BURNED TO DEATH FROM YOUR GRENADE";
															func_0x026009b8(&this.killFire);
															this.killOther = "YOU KILLED {victim}";
															func_0x026009b8(&this.killOther);
															this.killNoticeMaxRows = 4;
															this.killNoticeTextSize = 0.5;
															this.killNoticeSkullSize = 0.055;
															this.killNoticeDistance = 1.6;
															this.killNoticeBelow = 20.0;
															this.killNoticeMinTextSize = 0.36;
															this.killNoticePop = 0.12;
															this.killNoticeRowSpacing = 0.075;
															this.killNoticeMaxWidth = 0.95;
															this.killNoticeStay = 2.0;
															this.killNoticeFade = 0.35;
															this.killPopupName = "KILLED {victim}";
															func_0x026009b8(&this.killPopupName);
															this.killPopupKnife = "KNIFE";
															func_0x026009b8(&this.killPopupKnife);
															this.killPopupThrownKnife = "THROWN KNIFE";
															func_0x026009b8(&this.killPopupThrownKnife);
															this.killPopupGrenade = "GRENADE";
															func_0x026009b8(&this.killPopupGrenade);
															this.killPopupFire = "GRENADE";
															func_0x026009b8(&this.killPopupFire);
															pSVar5 = func_0x02600adc(string___TypeInfo,3);
															if (pSVar5 != null) {
																if ((int)pSVar5.Length != 0) {
																	pSVar5[0] = "DOUBLE KILL";
																	func_0x026009b8(pSVar5.m_Items);
																	if (1 < (uint)pSVar5.Length) {
																		pSVar5[1] = "TRIPLE KILL";
																		func_0x026009b8(pSVar5.m_Items + 1);
																		if (2 < (uint)pSVar5.Length) {
																			pSVar5[2] = "QUAD KILL";
																			func_0x026009b8();
																			this.killStreakNames = pSVar5;
																			func_0x026009b8(&this.killStreakNames,pSVar5);
																			this.killStreakMany = "{n}X KILL";
																			func_0x026009b8(&this.killStreakMany);
																			this.killStreakWindow = 4.0;
																			pWVar6 = func_0x02600adc(Wardraft_Combat_DeathScreenSettings_WeaponIcon___TypeInfo,0);
																			this.weaponIcons = pWVar6;
																			func_0x026009b8(&this.weaponIcons);
																			(this.popupTop).b = 0.2;
																			(this.popupTop).a = 0.4;
																			(this.popupTop).r = 0.15;
																			(this.popupTop).g = 0.17;
																			(this.popupBottom).b = 0.08;
																			(this.popupBottom).a = 0.5;
																			(this.popupBottom).r = 0.06;
																			(this.popupBottom).g = 0.07;
																			(this.popupBorderTop).b = 1.0;
																			(this.popupBorderTop).a = 0.3;
																			(this.popupBorderTop).r = 0.9;
																			(this.popupBorderTop).g = 0.94;
																			(this.popupBorderBottom).b = 0.92;
																			(this.popupBorderBottom).a = 0.1;
																			(this.popupBorderBottom).r = 0.8;
																			(this.popupBorderBottom).g = 0.86;
																			(this.streakColor).b = 0.3;
																			(this.streakColor).a = 1.0;
																			(this.streakColor).r = 0.95;
																			(this.streakColor).g = 0.66;
																			this.popupGunSize = 0.17;
																			this.popupSkullSize = 0.034;
																			this.popupNameSize = 0.3;
																			this.popupStreakSize = 0.21;
																			this.popupIconHeight = 0.02;
																			this.popupIconMaxWidth = 0.068;
																			this.popupPadding = 0.014;
																			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			System_Object.ctor(this);
																			if (pcRam0000000005e1af20 == (code *)0x0) {
																				pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
																			}
																			(*pcRam0000000005e1af20)(this);
																			return;
																		}
																	}
																}
																goto LAB_02bee47c;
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
		ThrowNullReferenceException();
	}
}

