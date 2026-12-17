// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct AttachmentStats.GunInfo // TypeDefIndex: 162
{
	// Fields
	public float mass; // 0x0
	public float length; // 0x4
	public int magRounds; // 0x8
	public int tube; // 0xC
	public bool rockIn; // 0x10
	public bool revolver; // 0x11
	public bool bolt; // 0x12
	public bool pump; // 0x13
	public bool chamberPlusOne; // 0x14
	public float seat; // 0x18
}

// Namespace: 
public enum AttachmentStats.Stat // TypeDefIndex: 163
{
	// Fields
	public int value__; // 0x0
	public const AttachmentStats.Stat Damage = 0;
	public const AttachmentStats.Stat FireRate = 1;
	public const AttachmentStats.Stat Range = 2;
	public const AttachmentStats.Stat Recoil = 3;
	public const AttachmentStats.Stat Handling = 4;
	public const AttachmentStats.Stat Reload = 5;
}

// Namespace: 
public struct AttachmentStats.Sheet // TypeDefIndex: 164
{
	// Fields
	public float[] value; // 0x0
	public float[] bar; // 0x8
	public string[] text; // 0x10
	public int mag; // 0x18
	public int reserve; // 0x1C
	public string magText; // 0x20
}

// Namespace: Wardraft.Weapons.Attachments
public static class AttachmentStats // TypeDefIndex: 165
{
	// Fields
	private static readonly Dictionary<long, GunData> cache; // 0x0
	public const int StatCount = 6;
	public static readonly string[] StatNames; // 0x8

	// Methods

	public static GunData Derive(GunData baseData, Loadout l)
	{
		Wardraft_Weapons_Attachments_Loadout_o l_00;
		bool bVar1;
		byte bVar2;
		Wardraft_Weapons_Attachments_Loadout_o WVar3;
		int iVar4;
		Wardraft_Weapons_GunData_o *this;
		System_String_o *pSVar5;
		Wardraft_Weapons_Attachments_GunSpec_o *__this_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar6;
		Wardraft_Weapons_GunData_o *pWVar7;
		System_String_o *str2;
		MethodInfo *method_00;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *__this_01;
		UnityEngine_AudioClip_array *pUVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar9;
		MethodInfo *pMVar10;
		MethodInfo *in_x3;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector2_o UVar21;
		UnityEngine_Vector2_o UVar22;
		float fVar23;
		Wardraft_Weapons_Attachments_AttachmentMods_o WStack_e0;
		Wardraft_Weapons_GunData_o *pWStack_98;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_58 [4];

		aWStack_58[0].code = l.code;
		pWStack_98 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(baseData,null);
		if (bVar1) {
			return 0x0;
		}
		if ((baseData == null) || (this = Wardraft_Weapons_GunData.get_Root(baseData), this == null)) goto LAB_028d40d8;
		pSVar5 = UnityEngine_Object.get_name(this);
		pMVar10 = extraout_x1;
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo);
			pMVar10 = extraout_x1_00;
		}
		__this_00 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar5,pMVar10);
		if (__this_00 != null) {
			aWStack_58[0] = Wardraft_Weapons_Attachments_GunSpec.Clean(__this_00,l,pMVar9);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
			}
			WVar3 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_58,4,0,in_x3);
			if (WVar3.code != 0) {
				aWStack_58[0] = WVar3;
				iVar4 = UnityEngine_Object.GetInstanceID(this);
				if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
				}
				pSVar6 =  Wardraft_Weapons_Attachments_AttachmentStats.cache;
				if (pSVar6 != null) {
					pMVar9 = &pWStack_98;
					bVar1 = System_Collections_Generic_Dictionary<long,_object>.TryGetValue(pSVar6,(long)CONCAT42(iVar4,WVar3.code),(Il2CppObject **)pMVar9,  Method_System_Collections_Generic_Dictionary<long,_GunData>_TryGetValue__);
					pWVar7 = pWStack_98;
					if (bVar1) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar9 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
						if (bVar1) {
							return pWStack_98;
						}
					}
					l_00.code = aWStack_58[0].code;
					if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_Attachments_AttachmentCatalog.Combined(&WStack_e0,__this_00,l_00,pMVar9);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar7 =  UnityEngine_Object.Instantiate<object>(this, Method_UnityEngine_Object_Instantiate<GunData>__);
					pWStack_98 = pWVar7;
					pSVar5 = UnityEngine_Object.get_name(this);
					str2 = System_UInt16.ToString((ushort)aWStack_58);
					pMVar9 = 0x0;
					pSVar5 = System_String.Concat(pSVar5,"@",str2);
					if ((pWVar7 != null) && (UnityEngine_Object.set_name(pWVar7,pSVar5), pWStack_98 != null)) {
						pMVar10 = 0x0;
						UnityEngine_Object.set_hideFlags(pWStack_98,0x34);
						if (pWStack_98 != null) {
							pWStack_98.attachmentBase = this;
							method_00 = func_0x026009b8(&pWStack_98.attachmentBase,this);
							if (pWStack_98 != null) {
								uVar17 = pWStack_98.recoilYawRandom;
								uVar18 = pWStack_98.recoilRollRandom;
								fVar11 = pWStack_98.recoilPitch;
								fVar16 = pWStack_98.recoilKickBack;
								fVar19 = pWStack_98.recoilRecoverySpeed;
								fVar20 = pWStack_98.pelletSpread;
								UVar21 = pWStack_98.muzzleFlashSize;
								fVar23 = pWStack_98.muzzleLightIntensity;
								pWStack_98.recoilYawRandom = (float)uVar17 * WStack_e0.yaw;
								pWStack_98.recoilRollRandom = (float)uVar18 * WStack_e0.yaw;
								UVar22.x = UVar21.x * WStack_e0.flash;
								UVar22.y = UVar21.y * WStack_e0.flash;
								pWStack_98.damageMultiplier = WStack_e0.damage;
								pWStack_98.aimInertia = WStack_e0.aimLag;
								pWStack_98.attachmentCode = aWStack_58[0].code;
								pWStack_98.recoilPitch = WStack_e0.pitch * fVar11;
								pWStack_98.recoilKickBack = WStack_e0.kickBack * fVar16;
								pWStack_98.recoilRecoverySpeed = WStack_e0.recovery * fVar19;
								pWStack_98.pelletSpread = WStack_e0.spread * fVar20;
								pWStack_98.muzzleFlashSize = UVar22;
								pWStack_98.muzzleLightIntensity = WStack_e0.flash * fVar23;
								if (((WStack_e0.suppressed & 1U) == 0) && (0.001 < ABS(WStack_e0.loud + -1.0))) {
									uVar12 = this.shotMinDistance;
									uVar14 = this.shotMaxDistance;
									pWStack_98.shotMinDistance = (float)uVar12 * WStack_e0.loud;
									pWStack_98.shotMaxDistance = (float)uVar14 * WStack_e0.loud;
									uVar13 = this.distantStart;
									uVar15 = this.distantFull;
									pWStack_98.distantStart = (float)uVar13 * WStack_e0.loud;
									pWStack_98.distantFull = (float)uVar15 * WStack_e0.loud;
								}
								if ((WStack_e0.suppressed & 1U) != 0) {
									__this_01 = Wardraft_Weapons_Attachments_AttachmentLibrary.Get(method_00);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									pMVar10 = 0x0;
									bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
									if (bVar1) {
										pSVar5 = UnityEngine_Object.get_name(this);
										if (__this_01 == null) goto LAB_028d40d8;
										pMVar10 = (ulong)(uint)__this_00.kind;
										pUVar8 = Wardraft_Weapons_Attachments_AttachmentLibrary.SuppressedFor(__this_01,pSVar5,__this_00.kind,pMVar9);
										if ((pUVar8 != null) && (pUVar8.Length != 0)) {
											if (pWStack_98 == null) goto LAB_028d40d8;
											pWStack_98.shotSounds = pUVar8;
											func_0x026009b8();
										}
									}
									if (pWStack_98 == null) goto LAB_028d40d8;
									fVar11 = *(float *)(&UNK_011575a0 /* constant table: float[] {0.9, 0.95, 1.80812} or int[] {1063675494, 1064514355, -2058971595, 1072132219} */ + (ulong)(__this_00.kind == 5) * 4);
									pWStack_98.distantShot = 0x0;
									pWStack_98.audibleRange = 18.0;
									pWStack_98.shotVolume = fVar11;
									pWStack_98.shotMinDistance = 1.5;
									pWStack_98.shotMaxDistance = 18.0;
									func_0x026009b8(&pWStack_98.distantShot,0);
									if (pWStack_98 == null) goto LAB_028d40d8;
									pWStack_98.tailSound = 0x0;
									func_0x026009b8(&pWStack_98.tailSound,0);
									if (pWStack_98 == null) goto LAB_028d40d8;
									pWStack_98.environmentTailVolume = this.environmentTailVolume * 0.25;
								}
								if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_58,0,pMVar10);
								if (bVar2 == 0xc) {
									if (pWStack_98 == null) goto LAB_028d40d8;
									pWStack_98.scopeStabilize = true;
									pWStack_98.scopeBeta = 0.08;
									pWStack_98.scopeDerivativeCutoff = 2.0;
									pWStack_98.scopeMinCutoff = 1.15;
									pWStack_98.scopeMinCutoffTwoHand = 0.65;
									pWStack_98.scopeMaxLagDegrees = 0.45;
								}
								if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar6 =  Wardraft_Weapons_Attachments_AttachmentStats.cache;
								if (pSVar6 != null) {
									System_Collections_Generic_Dictionary<long,_object>.set_Item(pSVar6,(long)CONCAT42(iVar4,WVar3.code),pWStack_98,  Method_System_Collections_Generic_Dictionary<long,_GunData>_set_Item__);
									return pWStack_98;
								}
							}
						}
					}
				}
		LAB_028d40d8:
				ThrowNullReferenceException();
			}
		}
		return this;
	}

	public static GunData FromName(GunData baseData, string name)
	{
		bool bVar1;
		int iVar2;
		System_String_o *s;
		MethodInfo *method_00;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_28 [2];
		ushort auStack_24 [2];

		auStack_24[0] = 0;
		if (name == null) {
			iVar2 = -1;
		}
		else {
			iVar2 = System_String.IndexOf(name,0x40);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(baseData,null);
		if ((-1 < iVar2) && (!bVar1)) {
			s = System_String.Substring(name,iVar2 + 1);
			method_00 = 0x0;
			bVar1 = System_UInt16.TryParse(s,auStack_24);
			if (bVar1) {
				aWStack_28[0].code = 0;
				Wardraft_Weapons_Attachments_Loadout.ctor(aWStack_28,auStack_24[0],method_00);
				if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				baseData = Wardraft_Weapons_Attachments_AttachmentStats.Derive(baseData,aWStack_28[0],method_00);
			}
		}
		return baseData;
	}

	public static AttachmentStats.GunInfo InfoOf(Gun gun)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		uint uVar6;
		Wardraft_Weapons_Revolver_o *x_00;
		Wardraft_Weapons_MagazineWell_o *pWVar7;
		float fVar8;
		float fVar9;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(gun,null);
		if (bVar2) {
			__return_storage_ptr__.mass = 0.0;
			__return_storage_ptr__.length = 0.0;
			__return_storage_ptr__.magRounds = 0;
			__return_storage_ptr__.tube = 0;
			*(undefined8 *)((long)&__return_storage_ptr__.tube + 1) = 0;
			fVar8 = 0.0;
		}
		else {
			if (gun == null) {
		LAB_028d44a0:
				ThrowNullReferenceException();
			}
			x =  UnityEngine_Component.GetComponent<object>(gun, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			fVar9 = 1.0;
			if (bVar2) {
				if (x == null) goto LAB_028d44a0;
				fVar9 = UnityEngine_Rigidbody.get_mass(x);
			}
			bVar2 = Wardraft_Weapons_Gun.get_IsBoltAction(gun);
			bVar3 = Wardraft_Weapons_Gun.get_IsPump(gun);
			x_00 = gun.revolver;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
			bVar5 = UnityEngine_Object.op_Inequality(gun.tube,null);
			if (bVar5) {
				if (gun.tube == null) goto LAB_028d44a0;
				uVar6 = gun.tube.capacity;
			}
			else {
				uVar6 = 0;
			}
			pWVar7 = gun.magazineWell;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar7,null);
			if (bVar5) {
				pWVar7 = gun.magazineWell;
				if (pWVar7 == null) goto LAB_028d44a0;
				bVar5 = pWVar7.rockIn;
				fVar8 = pWVar7.seatDuration;
			}
			else {
				bVar5 = false;
				fVar8 = 0.0;
			}
			uVar1 = 6;
			if (!bVar4) {
				uVar1 = uVar6 & ((int)uVar6 >> 0x1f ^ 0xffffffffU);
			}
			__return_storage_ptr__.tube = uVar6;
			__return_storage_ptr__.rockIn = bVar5;
			__return_storage_ptr__.mass = fVar9;
			__return_storage_ptr__.length = 0.0;
			__return_storage_ptr__.magRounds = uVar1;
			__return_storage_ptr__.revolver = bVar4;
			__return_storage_ptr__.bolt = bVar2;
			__return_storage_ptr__.pump = bVar3;
			__return_storage_ptr__.chamberPlusOne = uVar6 == 0 && !bVar4;
		}
		__return_storage_ptr__.seat = fVar8;
		__return_storage_ptr__.field_0x17 = 0;
		*(undefined2 *)&__return_storage_ptr__.field_0x15 = 0;
		return;
	}

	public static bool LowerIsBetter(AttachmentStats.Stat s)
	{
		return s == 3 || s == 5;
	}

	public static AttachmentStats.Sheet Compute(GunData baseData, AttachmentStats.GunInfo info, int magRounds, int reserveMags, Loadout l)
	{
		int iVar1;
		System_String_array *pSVar2;
		bool bVar3;
		Wardraft_Weapons_Attachments_Loadout_o l_00;
		int iVar4;
		Wardraft_Weapons_GunData_o *baseData_00;
		System_String_o *pSVar5;
		Wardraft_Weapons_Attachments_GunSpec_o *this;
		Wardraft_Weapons_GunData_o *data;
		System_String_o *str2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *pMVar6;
		System_String_o **ppSVar7;
		float fVar8;
		double dVar9;
		float fVar10;
		double dVar11;
		Wardraft_Weapons_Attachments_AttachmentMods_o WStack_138;
		int iStack_ec;
		System_Single_array *pSStack_e8;
		System_Single_array *pSStack_e0;
		System_String_array *pSStack_d8;
		undefined8 uStack_d0;
		System_String_o *pSStack_c8;
		float fStack_bc;
		undefined8 uStack_b8;
		System_Single_array *pSStack_b0;
		System_Single_array *pSStack_a8;
		System_String_array *pSStack_a0;
		undefined8 uStack_98;
		System_String_o *apSStack_90 [2];

		apSStack_90[0] = 0x0;
		uStack_b8 = 0;
		fStack_bc = 0.0;
		iStack_ec = 0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_d8 = 0x0;
		pSStack_e0 = 0x0;
		pSStack_c8 = 0x0;
		uStack_d0 = 0;
		pSStack_e8 = func_0x02600adc(float___TypeInfo,6);
		func_0x026009b8(&pSStack_e8,pSStack_e8);
		pSStack_e0 = func_0x02600adc(float___TypeInfo,6);
		func_0x026009b8(&pSStack_e0,pSStack_e0);
		pSStack_d8 = func_0x02600adc(string___TypeInfo,6);
		func_0x026009b8(&pSStack_d8);
		apSStack_90[0] = pSStack_c8;
		pSStack_a8 = pSStack_e0;
		pSStack_b0 = pSStack_e8;
		uStack_98 = uStack_d0;
		pSStack_a0 = pSStack_d8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar6 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(baseData,null);
		if (bVar3) goto LAB_028d4f3c;
		if ((baseData == null) || (baseData_00 = Wardraft_Weapons_GunData.get_Root(baseData), baseData_00 == null)) goto LAB_028d4f8c;
		pSVar5 = UnityEngine_Object.get_name(baseData_00);
		method_00 = extraout_x1;
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo);
			method_00 = extraout_x1_00;
		}
		this = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar5,method_00);
		if (this == null) {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			l_00.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
		}
		else {
			l_00 = Wardraft_Weapons_Attachments_GunSpec.Clean(this,l,pMVar6);
		}
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_Attachments_AttachmentCatalog.Combined(&WStack_138,this,l_00,pMVar6);
		if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		data = Wardraft_Weapons_Attachments_AttachmentStats.Derive(baseData_00,l_00,pMVar6);
		iVar4 = Wardraft_Combat_WeaponDamage.Compute(data,0,1,0.5);
		pSVar2 = pSStack_a0;
		uStack_b8._4_4_ = iVar4;
		if (data == null) goto LAB_028d4f8c;
		iVar1 = data.pelletsPerShot;
		uStack_b8._0_4_ = iVar1;
		if (iVar1 < 2) {
			uStack_b8._0_4_ = 1;
		}
		if (pSStack_b0 == null) goto LAB_028d4f8c;
		if ((int)pSStack_b0.Length == 0) goto LAB_028d4f90;
		pSStack_b0[0] = (float)((int)uStack_b8 * iVar4);
		fVar8 = (float)((int)uStack_b8 * iVar4) / 110.0;
		if (fVar8 < 0.0) {
			fVar8 = 0.0;
		}
		if (pSStack_a8 == null) goto LAB_028d4f8c;
		if ((int)pSStack_a8.Length == 0) goto LAB_028d4f90;
		pSStack_a8[0] = fVar8;
		if (iVar1 < 2) {
			pSVar5 = System_Int32.ToString((int)&uStack_b8 + 4);
		}
		else {
			pSVar5 = System_Int32.ToString((int)&uStack_b8);
			str2 = System_Int32.ToString((int)&uStack_b8 + 4);
			pSVar5 = System_String.Concat(pSVar5," x ",str2);
		}
		if (pSVar2 == null) goto LAB_028d4f8c;
		if ((int)pSVar2.Length == 0) goto LAB_028d4f90;
		pSVar2[0] = pSVar5;
		func_0x026009b8(pSVar2.m_Items);
		pSVar2 = pSStack_a0;
		if ((info.bolt & 1U) == 0) {
			fVar8 = data.roundsPerMinute;
		}
		else {
			fVar8 = 45.0;
		}
		if (pSStack_b0 == null) goto LAB_028d4f8c;
		if ((uint)pSStack_b0.Length < 2) goto LAB_028d4f90;
		pSStack_b0[1] = fVar8;
		fVar10 = fVar8 / 1300.0;
		if (fVar8 / 1300.0 < 0.0) {
			fVar10 = 0.0;
		}
		if (pSStack_a8 == null) goto LAB_028d4f8c;
		if ((uint)pSStack_a8.Length < 2) goto LAB_028d4f90;
		pSStack_a8[1] = fVar10;
		if ((info.bolt & 1U) == 0) {
			if ((info.pump & 1U) != 0) {
				ppSVar7 = &"PUMP";
				goto LAB_028d4978;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar11 = (double)fVar8;
			dVar9 = (double)func_0x05699b50(dVar11,&WStack_138);
			if (0.0 <= fVar8) {
				if (dVar9 == 0.5) {
					dVar9 = 1.0;
					goto LAB_028d4998;
				}
				dVar11 = (double)(long)(dVar11 + 0.5);
			}
			else if (dVar9 == -0.5) {
				dVar9 = -1.0;
		LAB_028d4998:
				dVar11 = (double)WStack_138._0_8_;
				if (((long)(double)WStack_138._0_8_ & 1U) != 0) {
					dVar11 = (double)WStack_138._0_8_ + dVar9;
				}
			}
			else {
				dVar11 = (double)(long)(dVar11 + -0.5);
			}
			iStack_ec = -0x80000000;
			if (dVar11 != INFINITY) {
				iStack_ec = (int)dVar11;
			}
			pSVar5 = System_Int32.ToString((int)&iStack_ec);
			pSVar5 = System_String.Concat(pSVar5," RPM");
		}
		else {
			ppSVar7 = &"BOLT";
		LAB_028d4978:
			pSVar5 = *ppSVar7;
		}
		if (pSVar2 == null) goto LAB_028d4f8c;
		if ((uint)pSVar2.Length < 2) goto LAB_028d4f90;
		pSVar2[1] = pSVar5;
		func_0x026009b8(pSVar2.m_Items + 1);
		pMVar6 = extraout_x1_01;
		if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar6 = extraout_x1_02;
		}
		fVar8 = Wardraft_Weapons_Attachments_AttachmentStats.EffectiveRange(data,pMVar6);
		pSVar2 = pSStack_a0;
		if (pSStack_b0 == null) goto LAB_028d4f8c;
		if ((uint)pSStack_b0.Length < 3) goto LAB_028d4f90;
		pSStack_b0[2] = fVar8;
		fVar10 = fVar8 / 45.0;
		if (fVar8 / 45.0 < 0.0) {
			fVar10 = 0.0;
		}
		if (pSStack_a8 == null) goto LAB_028d4f8c;
		if ((uint)pSStack_a8.Length < 3) goto LAB_028d4f90;
		pSStack_a8[2] = fVar10;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar11 = (double)fVar8;
		dVar9 = (double)func_0x05699b50(dVar11,&WStack_138);
		if (0.0 <= fVar8) {
			if (dVar9 == 0.5) {
				dVar9 = 1.0;
				goto LAB_028d4afc;
			}
			dVar11 = (double)(long)(dVar11 + 0.5);
		}
		else if (dVar9 == -0.5) {
			dVar9 = -1.0;
		LAB_028d4afc:
			dVar11 = (double)WStack_138._0_8_;
			if (((long)(double)WStack_138._0_8_ & 1U) != 0) {
				dVar11 = (double)WStack_138._0_8_ + dVar9;
			}
		}
		else {
			dVar11 = (double)(long)(dVar11 + -0.5);
		}
		iStack_ec = -0x80000000;
		if (dVar11 != INFINITY) {
			iStack_ec = (int)dVar11;
		}
		pSVar5 = System_Int32.ToString((int)&iStack_ec);
		pSVar5 = System_String.Concat(pSVar5," M");
		if (pSVar2 == null) goto LAB_028d4f8c;
		if ((uint)pSVar2.Length < 3) goto LAB_028d4f90;
		pSVar2[2] = pSVar5;
		func_0x026009b8(pSVar2.m_Items + 2,pSVar5);
		fVar8 = Wardraft_Weapons_Attachments_AttachmentStats.RecoilScore(data,method_01);
		if (pSStack_b0 == null) goto LAB_028d4f8c;
		if ((uint)pSStack_b0.Length < 4) goto LAB_028d4f90;
		pSStack_b0[3] = fVar8;
		fVar10 = fVar8 / 90.0;
		if (fVar10 < 0.0) {
			fVar10 = 0.0;
		}
		if (pSStack_a8 == null) goto LAB_028d4f8c;
		if ((uint)pSStack_a8.Length < 4) goto LAB_028d4f90;
		pSStack_a8[3] = fVar10;
		if (15.0 <= fVar8) {
			if (fVar8 < 35.0) {
				ppSVar7 = &"MEDIUM";
			}
			else if (60.0 <= fVar8) {
				ppSVar7 = &"VERY HIGH";
			}
			else {
				ppSVar7 = &"HIGH";
			}
		}
		else {
			ppSVar7 = &"LOW";
		}
		if (pSStack_a0 == null) goto LAB_028d4f8c;
		if ((uint)pSStack_a0.Length < 4) goto LAB_028d4f90;
		pSStack_a0[3] = *ppSVar7;
		func_0x026009b8();
		pSVar2 = pSStack_a0;
		fVar10 = (WStack_138.weight + info.mass) * -6.0 + 100.0 + WStack_138.aimLag * -800.0;
		fVar8 = fVar10;
		if (100.0 < fVar10) {
			fVar8 = 100.0;
		}
		if (fVar10 < 5.0) {
			fVar8 = 5.0;
		}
		if (pSStack_b0 == null) goto LAB_028d4f8c;
		if ((uint)pSStack_b0.Length < 5) goto LAB_028d4f90;
		pSStack_b0[4] = fVar8;
		if (pSStack_a8 == null) goto LAB_028d4f8c;
		if ((uint)pSStack_a8.Length < 5) goto LAB_028d4f90;
		pSStack_a8[4] = fVar8 / 100.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar11 = (double)fVar8;
		dVar9 = (double)func_0x05699b50(dVar11,&WStack_138);
		if (0.0 <= fVar8) {
			if (dVar9 == 0.5) {
				dVar9 = 1.0;
				goto LAB_028d4d58;
			}
			WStack_138._0_8_ = (long)(dVar11 + 0.5);
		}
		else if (dVar9 == -0.5) {
			dVar9 = -1.0;
		LAB_028d4d58:
			if (((long)(double)WStack_138._0_8_ & 1U) != 0) {
				WStack_138._0_8_ = (double)WStack_138._0_8_ + dVar9;
			}
		}
		else {
			WStack_138._0_8_ = (long)(dVar11 + -0.5);
		}
		iStack_ec = -0x80000000;
		if ((double)WStack_138._0_8_ != INFINITY) {
			iStack_ec = (int)(double)WStack_138._0_8_;
		}
		pSVar5 = System_Int32.ToString((int)&iStack_ec);
		if (pSVar2 != null) {
			if (4 < (uint)pSVar2.Length) {
				pSVar2[4] = pSVar5;
				func_0x026009b8(pSVar2.m_Items + 4,pSVar5);
				pSVar2 = pSStack_a0;
				if (info.tube < 1) {
					if ((info.revolver & 1U) == 0) {
						fVar8 = 0.0;
						if ((info.bolt & 1U) != 0) {
							fVar8 = 0.5;
						}
						fStack_bc = info.seat + *(float *)(&UNK_011570a8 /* constant table: float[] {2.2, 1.8} or int[] {1074580685, 1072064102, 25, 80} */ + (ulong)((info.rockIn & 1U) == 0) * 4) + fVar8;
					}
					else {
						fStack_bc = 3.6999998;
					}
				}
				else {
					fStack_bc = (float)info.tube * 0.5;
				}
				if (pSStack_b0 == null) goto LAB_028d4f8c;
				if (5 < (uint)pSStack_b0.Length) {
					pSStack_b0[5] = fStack_bc;
					fVar10 = fStack_bc / 6.0;
					fVar8 = fVar10;
					if (1.0 < fVar10) {
						fVar8 = 1.0;
					}
					if (fVar10 < 0.0) {
						fVar8 = 0.0;
					}
					if (pSStack_a8 == null) goto LAB_028d4f8c;
					if (5 < (uint)pSStack_a8.Length) {
						pSStack_a8[5] = fVar8;
						pSVar5 = System_Single.ToString(fVar8,&fStack_bc, "0.0");
						pSVar5 = System_String.Concat(pSVar5," S");
						if (pSVar2 == null) goto LAB_028d4f8c;
						if (5 < (uint)pSVar2.Length) {
							pSVar2[5] = pSVar5;
							func_0x026009b8(pSVar2.m_Items + 5,pSVar5);
							iVar4 = info.magRounds;
							if (info.magRounds < 1) {
								iVar4 = magRounds;
							}
							uStack_98 = CONCAT44(uStack_98._4_4_,iVar4);
							pSVar5 = System_Int32.ToString((int)&pSStack_b0 + 0x18);
							ppSVar7 = &"";
							if ((info.chamberPlusOne & 1U) != 0) {
								ppSVar7 = &"+1";
							}
							apSStack_90[0] = System_String.Concat(pSVar5,*ppSVar7);
							func_0x026009b8(apSStack_90);
							iVar1 = baseData_00.reserveRounds;
							if (baseData_00.reserveRounds < 1) {
								iVar1 = iVar4 * (reserveMags & (reserveMags >> 0x1f ^ 0xffffffffU));
							}
							uStack_98 = CONCAT44(iVar1,(undefined4)uStack_98);
		LAB_028d4f3c:
							__return_storage_ptr__.magText = apSStack_90[0];
							__return_storage_ptr__.bar = pSStack_a8;
							__return_storage_ptr__.value = pSStack_b0;
							__return_storage_ptr__.mag = (undefined4)uStack_98;
							__return_storage_ptr__.reserve = uStack_98._4_4_;
							__return_storage_ptr__.text = pSStack_a0;
							return;
						}
					}
				}
			}
		LAB_028d4f90:
			ThrowIndexOutOfRangeException();
		}
		LAB_028d4f8c:
		ThrowNullReferenceException();
	}

	public static float RecoilScore(GunData d)
	{
		Wardraft_Weapons_GunData_o *pWVar1;
		float fVar2;

		if ((d != null) && (pWVar1 = Wardraft_Weapons_GunData.get_Root(d), pWVar1 != null)) {
			fVar2 = pWVar1.recoilRecoverySpeed;
			if (pWVar1.recoilRecoverySpeed <= 0.1) {
				fVar2 = 0.1;
			}
			fVar2 = (float)func_0x05699ba0(fVar2 / d.recoilRecoverySpeed,0x3eb33333);
			return fVar2 * (d.recoilPitch + d.recoilYawRandom * 1.5 + d.recoilKickBack * 100.0);
		}
		ThrowNullReferenceException();
	}

	public static float EffectiveRange(GunData d)
	{
		long lVar1;
		bool bVar2;
		Wardraft_Combat_DamageProfile_o *this;
		Wardraft_Weapons_GunData_o *gun;
		Wardraft_Combat_DamageProfile_GunEntry_o *pWVar3;
		Wardraft_Combat_DamageProfile_RangeStep_array *pWVar4;
		ulong uVar5;
		int *piVar6;
		float fVar7;
		float fVar8;

		this = Wardraft_Combat_DamageProfile.get_Active();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar2) {
			if ((d == null) || (gun = Wardraft_Weapons_GunData.get_Root(d), this == null)) {
		LAB_028d50ec:
				ThrowNullReferenceException();
			}
			pWVar3 = Wardraft_Combat_DamageProfile.Find(this,gun);
			if (pWVar3 != null) {
				pWVar4 = pWVar3.steps;
				if ((pWVar4 != null) && (uVar5 = pWVar4.Length, uVar5 != 0)) {
					lVar1 = (uVar5 << 0x20) + -0x100000000;
					if (0 < (int)uVar5) {
						uVar5 = uVar5 & 0xffffffff;
						piVar6 = &pWVar4[0].damage;
						do {
							if ((float)*piVar6 <= (float)(*(int *)((long)&pWVar4[0].damage + (lVar1 >> 0x1d)) + pWVar4[0].damage) * 0.5) {
								return ((piVar6 + -1)).upTo;
							}
							uVar5 = uVar5 - 1;
							piVar6 = piVar6 + 2;
						} while (uVar5 != 0);
					}
					return pWVar4[lVar1 >> 0x20].upTo;
				}
				if (pWVar3.body <= pWVar3.minDamage) {
					return 60.0;
				}
				fVar7 = pWVar3.fullUntil;
				fVar8 = pWVar3.minAt;
				goto LAB_028d50c0;
			}
		}
		else if (d == null) goto LAB_028d50ec;
		fVar8 = d.falloffStart;
		fVar7 = d.falloffEnd;
		if (fVar7 <= fVar8) {
			return 60.0;
		}
		LAB_028d50c0:
		return (fVar7 + fVar8) * 0.5;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		Wardraft_Weapons_Attachments_AttachmentStats_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<long,_GunData>_TypeInfo);
		System_Collections_Generic_Dictionary<long,_object>.ctor(this, Method_System_Collections_Generic_Dictionary<long,_GunData>__ctor__);
		Wardraft_Weapons_Attachments_AttachmentStats.cache = this;
		pWVar4 = Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

