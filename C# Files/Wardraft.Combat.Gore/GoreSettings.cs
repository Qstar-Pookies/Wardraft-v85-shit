// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public struct GoreSettings.GunFactor // TypeDefIndex: 1736
{
	// Fields
	public string gun; // 0x0
	public float factor; // 0x8
}

// Namespace: Wardraft.Combat.Gore
[CreateAssetMenu(menuName = "WARDRAFT/Gore Settings", fileName = "GoreSettings")]
public class GoreSettings : ScriptableObject // TypeDefIndex: 1737
{
	// Fields
	[Tooltip("A region scoring this much is torn open (DAMAGED: bone / brain showing).")]
	[Header("Region scores (energy units)")]
	public int damagedScore; // 0x18
	[Tooltip("A region scoring this much is blown off (GONE). Two damaged hits also make it gone.")]
	public int goneScore; // 0x1C
	[Tooltip("Bullet energy that takes the WHOLE head (every region gone).")]
	public int wholeHeadEnergy; // 0x20
	[Tooltip("Below this a hit never opens anything (a scratch).")]
	public int minEnergyForAnyGore; // 0x24
	[Tooltip("% of the energy the ENTRY side gets (the exit side blows out more).")]
	public int entryWeightPct; // 0x28
	[Tooltip("(v39, the gore_v3 references) A bullet ENTRY is a small torn hole (region DAMAGED) below this energy; at / above it the entry region is blown off too (close shotgun, .50).")]
	public int entryGoneEnergy; // 0x2C
	[Tooltip("% of the energy the EXIT side gets.")]
	public int exitWeightPct; // 0x30
	[Range(0, 1)]
	[Tooltip("How far a hit reaches round the head: 0 = only the region straight on, 0.6 = a neighbour at 90 deg gets ~14%.")]
	public float spread; // 0x34
	[Tooltip("(gore_1119b) The EXIT cone widens with energy: spread + this at exitSpreadTo energy (a rifle opens the back of the skull).")]
	public float exitSpreadBoost; // 0x38
	public float exitSpreadFrom; // 0x3C
	public float exitSpreadTo; // 0x40
	[Header("Guns")]
	[Tooltip("Distance (m) under which a gun hits harder (muzzle blast, full velocity).")]
	public float closeRange; // 0x44
	[Tooltip("At 0 m the energy is x (1 + this).")]
	public float closeBoost; // 0x48
	[Tooltip("Per gun (GunData ROOT name, e.g. PistolData) gore factor; unlisted = defaultGunFactor.")]
	public GoreSettings.GunFactor[] gunFactors; // 0x50
	public float defaultGunFactor; // 0x58
	[Tooltip("A shotgun shot (all its pellets = one gore input) takes the WHOLE head only at / above this energy (~2.5 m with the WREN 12); below it the pellets make a cluster of entry holes.")]
	[Header("(splash_preview_1201 part 3) Shotgun pellets (GoreKind.Pellet)")]
	public int pelletWholeHeadEnergy; // 0x5C
	[Tooltip("Energy at which the pellet cluster is at its widest (pelletConeFar).")]
	public int pelletFarEnergy; // 0x60
	[Tooltip("Half-angle (deg, round the entry) of the pellet cluster: near (just under the whole-head energy) .. far.")]
	public float pelletConeNear; // 0x64
	[Tooltip("Half-angle (deg, round the entry) of the pellet cluster: near (just under the whole-head energy) .. far.")]
	public float pelletConeFar; // 0x68
	[Tooltip("The pattern's centre region is blown off (GONE) at / above this energy (a tight pattern), else torn.")]
	public int pelletCoreGoneEnergy; // 0x6C
	[Tooltip("A pellet or two come out the back (the exit region torn) at / above this energy.")]
	public int pelletExitEnergy; // 0x70
	[Tooltip("Point blank (whole head): the ENTRY side is blown open like a blast face (the side facing the shooter); this is the blast-cone energy used for it (view only).")]
	public int pelletEntryBlastEnergy; // 0x74
	[Header("Knife")]
	[Tooltip("A stab's energy (opens the stabbed region; a second stab can take it).")]
	public int stabEnergy; // 0x78
	[Tooltip("Blade speed SIDEWAYS through the neck (m/s) for a decapitation (a poke never counts).")]
	public float neckSliceSpeed; // 0x7C
	[Range(0, 1)]
	[Tooltip("The blade must move this much ACROSS its own length (0..1: |dot(motion, blade)| below 1 - this).")]
	public float neckSliceSideways; // 0x80
	[Tooltip("The blade point within this distance (m) of the neck line counts as the neck.")]
	public float neckRadius; // 0x84
	[Header("Explosions")]
	public float blastInnerRadius; // 0x88
	public float blastOuterRadius; // 0x8C
	public int blastMaxEnergy; // 0x90
	public int blastMinEnergy; // 0x94
	public int blastWholeHeadEnergy; // 0x98
	[Header("Effects (pooled, hard caps)")]
	[Tooltip("Gore bursts playing at once (the oldest is recycled).")]
	public int maxBursts; // 0x9C
	public int maxGibs; // 0xA0
	public int maxDecals; // 0xA4
	public int maxBleeders; // 0xA8
	[Tooltip("Gib chunks per broken region (gone = the max, damaged = the min).")]
	public Vector2Int gibsPerRegion; // 0xAC
	public float gibSpeed; // 0xB4
	public float gibLifetime; // 0xB8
	[Tooltip("Decals: splats this far behind the victim along the shot (m).")]
	public float splatterReach; // 0xBC
	public Vector2 splatSize; // 0xC0
	public float decalLifetime; // 0xC8
	[Tooltip("Bleeding: pulsing spurt for this long, then a drip for dripSeconds.")]
	public float spurtSeconds; // 0xCC
	public float dripSeconds; // 0xD0
	[Tooltip("Decapitation: the neck spurts longer and harder.")]
	public float neckSpurtSeconds; // 0xD4
	[Header("(fixes_1122) Crazier: all pooled, hard caps")]
	[Tooltip("Gibs (skull / brain / mask chunks) thrown by ONE burst at most.")]
	public int maxGibsPerBurst; // 0xD8
	[Tooltip("BULLET energy from which the exit side throws the huge spray out of the back (big guns: OSPREY, shotgun, magnum / rifles up close) + more splatter, farther.")]
	public int bigSprayEnergy; // 0xDC
	[Tooltip("The big spray's splatter reaches this much farther.")]
	public float bigSprayReach; // 0xE0
	[Tooltip("Particles in the big back spray.")]
	public int bigSprayDrops; // 0xE4
	[Tooltip("The blood pool under a corpse's head wound grows for this long (s), easing out.")]
	public float poolGrowSeconds; // 0xE8
	[Tooltip("Final pool size (m) under an open head / under the neck stump.")]
	public float poolHeadSize; // 0xEC
	[Tooltip("Final pool size (m) under an open head / under the neck stump.")]
	public float poolNeckSize; // 0xF0
	[Tooltip("Brain bits stuck to the torn edges (all bodies together; the oldest is reused).")]
	public int maxStuckBits; // 0xF4
	public int stuckBitsPerBurst; // 0xF8
	[Tooltip("Drips per second after the spurt (it was 3).")]
	public float dripRate; // 0xFC
	[Header("Victim")]
	public float victimFlashStrength; // 0x100
	public float victimFlashSeconds; // 0x104
	[Tooltip("The victim's own corpse shows its gore this long after the death (behind the red flash, never first person).")]
	public float ownGoreDelay; // 0x108
	private static GoreSettings cached; // 0x0

	// Methods

	public float FactorFor(string gunRootName)
	{
		undefined8 uVar1;
		uint uVar2;
		bool bVar3;
		ulong uVar4;
		Wardraft_Combat_Gore_GoreSettings_GunFactor_array *pWVar5;
		ulong uVar6;
		float *pfVar7;

		if ((this.gunFactors != null) && (bVar3 = System_String.IsNullOrEmpty(gunRootName), !bVar3)) {
			pWVar5 = this.gunFactors;
			if (0 < (int)pWVar5.Length) {
				uVar6 = 0;
				uVar4 = pWVar5.Length & 0xffffffff;
				pfVar7 = &pWVar5[0].factor;
				do {
					uVar1 = *(undefined8 *)pfVar7;
					bVar3 = System_String.op_Equality(((pfVar7 + -2)).gun, gunRootName);
					if (bVar3) {
						return (float)uVar1;
					}
					uVar2 = (uint)pWVar5.Length;
					uVar4 = (ulong)uVar2;
					uVar6 = uVar6 + 1;
					pfVar7 = pfVar7 + 4;
				} while ((long)uVar6 < (long)(int)uVar2);
			}
		}
		return this.defaultGunFactor;
	}

	public static GoreSettings Get()
	{
		bool bVar1;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar2;

		pWVar2 = Wardraft_Combat_Gore_GoreSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("GoreSettings", Method_UnityEngine_Resources_Load<GoreSettings>__);
			Wardraft_Combat_Gore_GoreSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Combat_Gore_GoreSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Combat_Gore_GoreSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<GoreSettings>__);
				Wardraft_Combat_Gore_GoreSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Combat_Gore_GoreSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Combat_Gore_GoreSettings.cached;
	}

	public void .ctor()
	{
		Wardraft_Combat_Gore_GoreSettings_GunFactor_array *pWVar1;
		System_String_o *pSStack_40;
		undefined8 uStack_38;

		this.exitWeightPct = 100;
		this.wholeHeadEnergy = 0x96;
		this.minEnergyForAnyGore = 8;
		this.damagedScore = 0x10;
		this.goneScore = 0x34;
		this.entryWeightPct = 0x37;
		this.entryGoneEnergy = 100;
		this.exitSpreadFrom = 30.0;
		this.exitSpreadTo = 120.0;
		this.spread = 0.45;
		this.exitSpreadBoost = 0.45;
		this.closeRange = 5.0;
		this.closeBoost = 0.7;
		pWVar1 =  func_0x02600adc(Wardraft_Combat_Gore_GoreSettings_GunFactor___TypeInfo,5);
		pSStack_40 = "Harrow12Data";
		uStack_38 = 0;
		func_0x026009b8(&pSStack_40);
		uStack_38 = CONCAT44(uStack_38._4_4_,0x404ccccd);
		if (pWVar1 != null) {
			if ((int)pWVar1.Length != 0) {
				*(undefined8 *)&pWVar1[0].factor = uStack_38;
				pWVar1[0].gun = pSStack_40;
				func_0x026009b8(pWVar1.m_Items,0);
				pSStack_40 = "Osprey50Data";
				uStack_38 = 0;
				func_0x026009b8(&pSStack_40);
				uStack_38 = CONCAT44(uStack_38._4_4_,0x3fa00000);
				if (1 < (uint)pWVar1.Length) {
					*(undefined8 *)&pWVar1[1].factor = uStack_38;
					pWVar1[1].gun = pSStack_40;
					func_0x026009b8(pWVar1.m_Items + 1,0);
					pSStack_40 = "BadgerData";
					uStack_38 = 0;
					func_0x026009b8(&pSStack_40);
					uStack_38 = CONCAT44(uStack_38._4_4_,0x3f8ccccd);
					if (2 < (uint)pWVar1.Length) {
						*(undefined8 *)&pWVar1[2].factor = uStack_38;
						pWVar1[2].gun = pSStack_40;
						func_0x026009b8(pWVar1.m_Items + 2,0);
						pSStack_40 = "MartenC5Data";
						uStack_38 = 0;
						func_0x026009b8(&pSStack_40);
						uStack_38 = CONCAT44(uStack_38._4_4_,0x3f866666);
						if (3 < (uint)pWVar1.Length) {
							*(undefined8 *)&pWVar1[3].factor = uStack_38;
							pWVar1[3].gun = pSStack_40;
							func_0x026009b8(pWVar1.m_Items + 3,0);
							pSStack_40 = "Hornet50Data";
							uStack_38 = 0;
							func_0x026009b8(&pSStack_40);
							uStack_38 = CONCAT44(uStack_38._4_4_,0x3f8ccccd);
							if (4 < (uint)pWVar1.Length) {
								*(undefined8 *)&pWVar1[4].factor = uStack_38;
								pWVar1[4].gun = pSStack_40;
								func_0x026009b8(pWVar1.m_Items + 4,0);
								this.gunFactors = pWVar1;
								func_0x026009b8(&this.gunFactors,pWVar1);
								this.pelletWholeHeadEnergy = 200;
								this.pelletFarEnergy = 100;
								this.pelletConeNear = 34.0;
								this.pelletConeFar = 66.0;
								this.pelletEntryBlastEnergy = 0x8c;
								this.stabEnergy = 0x28;
								this.pelletCoreGoneEnergy = 0xbe;
								this.pelletExitEnergy = 0x82;
								this.neckRadius = 0.075;
								this.blastInnerRadius = 2.0;
								this.neckSliceSpeed = 2.2;
								this.neckSliceSideways = 0.55;
								this.gibSpeed = 3.2;
								this.gibLifetime = 12.0;
								this.defaultGunFactor = 1.0;
								(this.splatSize).x = 0.12;
								(this.splatSize).y = 0.55;
								this.blastOuterRadius = 7.0;
								this.dripSeconds = 4.0;
								this.neckSpurtSeconds = 4.5;
								this.decalLifetime = 25.0;
								this.spurtSeconds = 2.6;
								this.maxBleeders = 6;
								this.maxGibsPerBurst = 0x10;
								this.bigSprayEnergy = 0x37;
								(this.gibsPerRegion).m_X = 2;
								(this.gibsPerRegion).m_Y = 5;
								this.poolGrowSeconds = 16.0;
								this.poolHeadSize = 0.75;
								this.splatterReach = 3.0;
								this.maxStuckBits = 0xc;
								this.stuckBitsPerBurst = 3;
								this.bigSprayReach = 1.6;
								this.bigSprayDrops = 200;
								this.blastWholeHeadEnergy = 0xa0;
								this.maxBursts = 3;
								this.blastMaxEnergy = 200;
								this.blastMinEnergy = 0x12;
								this.maxGibs = 0x18;
								this.maxDecals = 0x30;
								this.poolNeckSize = 1.3;
								this.victimFlashSeconds = 1.1;
								this.ownGoreDelay = 0.45;
								this.dripRate = 9.0;
								this.victimFlashStrength = 0.9;
								UnityEngine_ScriptableObject.ctor(this);
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

