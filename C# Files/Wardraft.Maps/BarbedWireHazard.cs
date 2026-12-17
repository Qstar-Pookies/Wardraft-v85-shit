// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class BarbedWireHazard : MonoBehaviour // TypeDefIndex: 563
{
	// Fields
	public const int Layer = 15;
	private readonly BarbedWireRules rules; // 0x20
	private static readonly Collider[] hits; // 0x0
	[CompilerGenerated]
	private int <Ticks>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <DamageDealt>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <LastPart>k__BackingField; // 0x30

	// Properties
	public int Ticks { get; set; }
	public int DamageDealt { get; set; }
	public string LastPart { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_Ticks()
	{
		return this._Ticks_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Ticks(int value)
	{
		this._Ticks_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_DamageDealt()
	{
		return this._DamageDealt_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DamageDealt(int value)
	{
		this._DamageDealt_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public string get_LastPart()
	{
		return this._LastPart_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastPart(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this._LastPart_k__BackingField;
		*ppSVar4 = value;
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

	private void Update()
	{
		System_String_o **ppSVar1;
		int damage;
		UnityEngine_Vector3_o point;
		bool bVar2;
		bool bVar3;
		int actor;
		uint uVar4;
		Wardraft_Maps_BarbedWireSettings_o *pWVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Combat_PlayerCombatState_o *x;
		MethodInfo *pMVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		int index;
		Wardraft_Maps_BarbedWireRules_o *pWVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		GorillaLocomotion_Player_o *x_00;
		UnityEngine_Component_o *__this_01;
		System_String_o **ppSVar10;
		Wardraft_Combat_PlayerHitboxes_o *__this_02;
		float fVar11;
		undefined8 in_d1;
		undefined4 uVar12;
		undefined8 in_d2;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o localNormal;
		UnityEngine_Vector3_o UStack_a0;

		uVar13 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar12 = (undefined4)((ulong)in_d1 >> 0x20);
		x_00 = GorillaLocomotion_Player._instance;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_01;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,null);
		if (((__this_00 == null) || (bVar2)) || (__this_00._LocalDead_k__BackingField != false)) {
			if (this.rules != null) {
				this.rules.lastTick = -INFINITY;
				return;
			}
			goto LAB_0281f000;
		}
		pWVar5 = Wardraft_Maps_BarbedWireSettings.Get();
		if ((pWVar5 == null) || (pWVar8 = this.rules, pWVar8 == null)) goto LAB_0281f000;
		pWVar8.Damage = pWVar5.damage;
		pWVar8.Interval = pWVar5.interval;
		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		if ((x_00 == null) || ((__this_01 = x_00.headCollider, __this_01 == 0x0 || (pUVar6 = UnityEngine_Component.get_transform(__this_01), pUVar6 == null)))) goto LAB_0281f000;
		UVar19 = UnityEngine_Transform.get_position(pUVar6);
		fVar11 = UnityEngine_SphereCollider.get_radius(__this_01);
		pUVar6 = UnityEngine_Component.get_transform(__this_01);
		if (pUVar6 == null) goto LAB_0281f000;
		UVar20 = UnityEngine_Transform.get_lossyScale(pUVar6);
		pMVar7 = extraout_x1_02;
		if ((Wardraft_Maps_BarbedWireHazard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UVar20.x,CONCAT44(uVar12,UVar20.y),CONCAT44(uVar13,UVar20.z));
			pMVar7 = extraout_x1_03;
		}
		bVar2 = Wardraft_Maps_BarbedWireHazard.Touch(UVar19,fVar11 * UVar20.x,&UStack_a0,pMVar7);
		if (bVar2) {
			ppSVar10 = &"right hand";
			index = 0;
			bVar3 = true;
			bVar2 = true;
		}
		else {
			pUVar6 = x_00.leftHandFollower;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar2) {
				if (x_00.leftHandFollower == null) goto LAB_0281f000;
				UVar19 = UnityEngine_Transform.get_position(x_00.leftHandFollower);
				fVar11 = pWVar5.handRadius;
				pMVar7 = extraout_x1_04;
				if ((Wardraft_Maps_BarbedWireHazard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_05;
				}
				bVar2 = Wardraft_Maps_BarbedWireHazard.Touch(UVar19,fVar11,&UStack_a0,pMVar7);
				if (bVar2) {
					ppSVar10 = &"left hand";
					bVar2 = false;
					index = 4;
					bVar3 = true;
					goto LAB_0281ec98;
				}
			}
			pUVar6 = x_00.rightHandFollower;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (!bVar2) {
				pWVar8 = this.rules;
				UnityEngine_Time.get_time();
				if (pWVar8 != null) {
					return;
				}
				goto LAB_0281f000;
			}
			if (x_00.rightHandFollower == null) goto LAB_0281f000;
			UVar19 = UnityEngine_Transform.get_position(x_00.rightHandFollower);
			fVar11 = pWVar5.handRadius;
			pMVar7 = extraout_x1_06;
			if ((Wardraft_Maps_BarbedWireHazard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar7 = extraout_x1_07;
			}
			bVar3 = Wardraft_Maps_BarbedWireHazard.Touch(UVar19,fVar11,&UStack_a0,pMVar7);
			ppSVar10 = &"right hand";
			bVar2 = false;
			index = 7;
			if (!bVar3) {
				index = -1;
			}
		}
		LAB_0281ec98:
		pWVar8 = this.rules;
		fVar11 = UnityEngine_Time.get_time();
		if (pWVar8 == null) {
		LAB_0281f000:
			ThrowNullReferenceException();
		}
		if ((bVar3 != false) && (pWVar8.Interval <= fVar11 - pWVar8.lastTick)) {
			damage = pWVar8.Damage;
			pWVar8.lastTick = fVar11;
			if (0 < damage) {
				ppSVar1 = &"head";
				if (!bVar2) {
					ppSVar1 = ppSVar10;
				}
				this._LastPart_k__BackingField = *ppSVar1;
				func_0x026009b8(&this._LastPart_k__BackingField);
				this._Ticks_k__BackingField = this._Ticks_k__BackingField + 1;
				pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar11 = (pUVar9.zeroVector).x;
				fVar14 = (pUVar9.zeroVector).y;
				fVar15 = (pUVar9.zeroVector).z;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				fVar16 = (pUVar9.upVector).x;
				fVar17 = (pUVar9.upVector).y;
				fVar18 = (pUVar9.upVector).z;
				actor = Wardraft_Combat_CombatNetwork.get_LocalActor(__this_00);
				x = Wardraft_Combat_CombatNetwork.FindPlayer(__this_00,actor);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
				__this_02 = 0x0;
				if (bVar3) {
					if (x == null) goto LAB_0281f000;
					__this_02 =  UnityEngine_Component.GetComponentInChildren<object>(x,true,  Method_UnityEngine_Component_GetComponentInChildren<PlayerHitboxes>__);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(__this_02,null);
				pUVar6 = 0x0;
				if (bVar3) {
					if (__this_02 == null) goto LAB_0281f000;
					pUVar6 = Wardraft_Combat_PlayerHitboxes.Bone(__this_02,index);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
				if (bVar3) {
					if (pUVar6 == null) goto LAB_0281f000;
					UVar19.z = UStack_a0.z;
					UVar19.x = UStack_a0.x;
					UVar19.y = UStack_a0.y;
					UVar19 = UnityEngine_Transform.InverseTransformPoint(pUVar6,UVar19);
					fVar15 = UVar19.z;
					fVar14 = UVar19.y;
					fVar11 = UVar19.x;
					fVar16 = fVar15 * fVar15 + fVar11 * fVar11 + fVar14 * fVar14;
					if (0.09 < fVar16) {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar16 = SQRT(fVar16);
						fVar11 = (fVar11 / fVar16) * 0.3;
						fVar14 = (fVar14 / fVar16) * 0.3;
						fVar15 = (fVar15 / fVar16) * 0.3;
					}
					UVar19 = UnityEngine_Transform.InverseTransformDirection(pUVar6,UnityEngine_Vector3.upVector);
					fVar18 = UVar19.z;
					fVar17 = UVar19.y;
					fVar16 = UVar19.x;
				}
				UVar20.y = fVar14;
				UVar20.x = fVar11;
				UVar20.z = fVar15;
				localNormal.y = fVar17;
				localNormal.x = fVar16;
				localNormal.z = fVar18;
				uVar4 = Wardraft_Combat_CombatNetwork.ApplyLocalDamage(__this_00,damage,0,bVar2,index,UVar20,localNormal, UnityEngine_Vector3.zeroVector,5,false, 0x0,false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
				pMVar7 = (ulong)uVar4;
				this._DamageDealt_k__BackingField = this._DamageDealt_k__BackingField + uVar4;
				if (0 < (int)uVar4) {
					point.z = UStack_a0.z;
					point.x = UStack_a0.x;
					point.y = UStack_a0.y;
					Wardraft_Maps_BarbedWireFx.Play(point,UnityEngine_Vector3.upVector,pMVar7);
				}
			}
		}
		return;
	}

	private static bool Touch(Vector3 center, float radius, ref Vector3 point)
	{
		bool bVar1;
		bool bVar2;
		uint uVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Collider_array *pUVar4;
		UnityEngine_Object_o *pUVar5;
		ulong uVar6;
		UnityEngine_Vector3_o UVar7;

		if ((Wardraft_Maps_BarbedWireHazard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_BarbedWireHazard_TypeInfo,method);
			method = extraout_x1_00;
		}
		pUVar4 = Wardraft_Maps_BarbedWireHazard.hits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		uVar3 = UnityEngine_Physics.OverlapSphereNonAlloc(center,radius,pUVar4,0x8000,2);
		if ((int)uVar3 < 1) {
			return false;
		}
		uVar6 = 0;
		bVar1 = true;
		do {
			if ((Wardraft_Maps_BarbedWireHazard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar4 = Wardraft_Maps_BarbedWireHazard.hits;
			if (pUVar4 == null) goto code_r0x0281f25c;
			if ((uint)pUVar4.Length <= uVar6) {
		code_r0x0281f260:
				ThrowIndexOutOfRangeException();
			}
			pUVar5 = pUVar4[uVar6];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				if ((Wardraft_Maps_BarbedWireHazard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Maps_BarbedWireHazard.hits;
				if (pUVar4 == null) goto code_r0x0281f25c;
				if ((uint)pUVar4.Length <= uVar6) goto code_r0x0281f260;
				if (pUVar4[uVar6] == null) {
		code_r0x0281f25c:
					ThrowNullReferenceException();
				}
				pUVar5 =  UnityEngine_Component.GetComponent<object>(pUVar4[uVar6],  Method_UnityEngine_Component_GetComponent<BarbedWireZone>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar2) {
					if ((Wardraft_Maps_BarbedWireHazard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar4 = Wardraft_Maps_BarbedWireHazard.hits;
					if (pUVar4 != null) {
						if ((uint)pUVar4.Length <= (uint)uVar6) goto code_r0x0281f260;
						if (pUVar4[uVar6] != null) {
							UVar7 = UnityEngine_Collider.ClosestPoint(pUVar4[uVar6],center);
							point.x = UVar7.x;
							point.y = UVar7.y;
							point.z = UVar7.z;
							return bVar1;
						}
					}
					goto code_r0x0281f25c;
				}
			}
			uVar6 = uVar6 + 1;
			bVar1 = uVar6 < uVar3;
			if (uVar3 == uVar6) {
				return bVar1;
			}
		} while( true );
	}

	public void .ctor()
	{
		Wardraft_Maps_BarbedWireRules_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Maps_BarbedWireRules_TypeInfo,method);
		__this_00.Damage = 10;
		__this_00.Interval = 0.5;
		__this_00.lastTick = -INFINITY;
		System_Object.ctor(__this_00);
		this.rules = __this_00;
		func_0x026009b8(&this.rules,__this_00);
		this._LastPart_k__BackingField = "";
		func_0x026009b8();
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
		Wardraft_Maps_BarbedWireHazard_StaticFields *pWVar5;

		pUVar4 = func_0x02600adc(UnityEngine_Collider___TypeInfo,8);
		Wardraft_Maps_BarbedWireHazard.hits = pUVar4;
		pWVar5 = Wardraft_Maps_BarbedWireHazard_TypeInfo.static_fields;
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

