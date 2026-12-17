// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
[DefaultExecutionOrder(-20)]
public class BoundaryBarrierZone : MonoBehaviour // TypeDefIndex: 567
{
	// Fields
	public MapDefinition map; // 0x20
	[Tooltip("World height of the outer wall's top.")]
	public float wallTopY; // 0x28
	[CompilerGenerated]
	private int <PutBacks>k__BackingField; // 0x2C
	[CompilerGenerated]
	private Vector3 <LastFrom>k__BackingField; // 0x30

	// Properties
	public int PutBacks { get; set; }
	public Vector3 LastFrom { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_PutBacks()
	{
		return this._PutBacks_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PutBacks(int value)
	{
		this._PutBacks_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Vector3 get_LastFrom()
	{
		return this._LastFrom_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastFrom(Vector3 value)
	{
		(this._LastFrom_k__BackingField).x = value.x;
		(this._LastFrom_k__BackingField).y = value.y;
		(this._LastFrom_k__BackingField).z = value.z;
		return;
	}

	private void LateUpdate()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Maps_MapDefinition_o **ppWVar2;
		Wardraft_Maps_MapDefinition_o *pWVar3;
		GorillaLocomotion_Player_o *player;
		Wardraft_Maps_MapDefinition_o *x;
		Wardraft_Combat_LocalPlayerLife_o *__this_01;
		undefined4 extraout_var;
		undefined4 uVar5;
		float fVar6;
		float wallTopY;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		Wardraft_Maps_PlayableArea_o WStack_b0;
		UnityEngine_Vector3_o aUStack_90 [2];
		float fStack_78;
		float fStack_74;
		UnityEngine_Vector3_o UStack_70;
		undefined8 uVar4;

		UStack_70.z = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		ppWVar2 = &this.map;
		pWVar3 = *ppWVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
		if (bVar1) {
			pWVar3 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<MapDefinition>__);
			this.map = pWVar3;
			func_0x026009b8(ppWVar2,pWVar3);
		}
		pWVar3 = *ppWVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
		if (!bVar1) {
			pWVar3 = *ppWVar2;
			x = Wardraft_Maps_MapState._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,pWVar3);
			if (!bVar1) {
				player = GorillaLocomotion_Player._instance;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(player,null);
				if (!bVar1) {
					if (player != null) {
						bVar1 = UnityEngine_Behaviour.get_enabled(player);
						if (!bVar1) {
							return;
						}
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_01 = Wardraft_Combat_LocalPlayerLife. _Instance_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						method_00 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
						if (bVar1) {
							if (__this_01 == null) goto LAB_0281fa34;
							bVar1 = Wardraft_Combat_LocalPlayerLife.get_IsDead(__this_01);
							if (bVar1) {
								return;
							}
							if (__this_01._Spectating_k__BackingField != false) {
								return;
							}
						}
						if (player.headCollider != null) {
							__this_00 = UnityEngine_Component.get_transform(player.headCollider);
							pWVar3 = *ppWVar2;
							if (pWVar3 != null) {
								fStack_78 = (pWVar3.area).ceiling;
								fStack_74 = (pWVar3.area).tolerance;
								aUStack_90[1]._4_8_ = *(undefined8 *)&(pWVar3.area).size.y;
								aUStack_90._8_8_ = *(undefined8 *)&(pWVar3.area).center.z;
								uVar4._0_4_ = (pWVar3.area).center.x;
								uVar4._4_4_ = (pWVar3.area).center.y;
								aUStack_90[0]._0_8_ = uVar4;
								if (__this_00 != null) {
									wallTopY = this.wallTopY;
									UVar7 = UnityEngine_Transform.get_position(__this_00);
									WStack_b0.center.z = aUStack_90[0].z;
									WStack_b0.size.x = aUStack_90[1].x;
									WStack_b0.center.x = aUStack_90[0].x;
									WStack_b0.center.y = aUStack_90[0].y;
									WStack_b0.ceiling = fStack_78;
									WStack_b0.tolerance = fStack_74;
									WStack_b0.size.y = aUStack_90[1].y;
									WStack_b0.groundY = aUStack_90[1].z;
									fVar6 = SUB84(uVar4,4);
									uVar5 = extraout_var;
									bVar1 = Wardraft_Maps_BoundaryZoneRule.Resolve(&WStack_b0,wallTopY,UVar7,&UStack_70,method_00);
									if (!bVar1) {
										return;
									}
									UVar7 = UnityEngine_Transform.get_position(__this_00);
									(this._LastFrom_k__BackingField).x = UVar7.x;
									(this._LastFrom_k__BackingField).y = UVar7.y;
									(this._LastFrom_k__BackingField).z = UVar7.z;
									UVar7.z = UStack_70.z;
									UVar7.x = UStack_70.x;
									UVar7.y = UStack_70.y;
									UVar8 = UnityEngine_Transform.get_eulerAngles(__this_00);
									if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UVar8.x,CONCAT44(uVar5,UVar8.y),CONCAT44(fVar6,UVar8.z));
									}
									Wardraft_Player_LocomotionTeleport.TeleportHead(player,UVar7,UVar8.y);
									this._PutBacks_k__BackingField = this._PutBacks_k__BackingField + 1;
									return;
								}
							}
						}
					}
		LAB_0281fa34:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	public void .ctor()
	{
		this.wallTopY = 4.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

