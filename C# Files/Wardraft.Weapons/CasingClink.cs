// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class CasingClink : MonoBehaviour // TypeDefIndex: 92
{
	// Fields
	internal PhysicalCasingEjector owner; // 0x20
	[CompilerGenerated]
	private float <ExpiresAt>k__BackingField; // 0x28
	private float last; // 0x2C

	// Properties
	public float ExpiresAt { get; set; }

	// Methods

	[CompilerGenerated]
	public float get_ExpiresAt()
	{
		return this._ExpiresAt_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ExpiresAt(float value)
	{
		this._ExpiresAt_k__BackingField = value;
		return;
	}

	public void Launch(float expiresAt)
	{
		this._ExpiresAt_k__BackingField = expiresAt;
		this.last = -1.0;
		return;
	}

	private void OnCollisionEnter(Collision c)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Weapons_PhysicalCasingEjector_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o at;
		UnityEngine_ContactPoint_o UStack_c0;
		UnityEngine_ContactPoint_o UStack_90;

		UStack_90.m_Impulse.x = 0.0;
		UStack_90.m_Impulse.y = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		UStack_90.m_OtherColliderInstanceID = 0;
		UStack_90.m_Separation = 0.0;
		UStack_90.m_Impulse.z = 0.0;
		UStack_90.m_ThisColliderInstanceID = 0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		pWVar3 = this.owner;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
		if (bVar1) {
			return;
		}
		fVar4 = UnityEngine_Time.get_time();
		if (this.owner != null) {
			if (fVar4 - this.last < this.owner.clinkCooldown) {
				return;
			}
			fVar4 = UnityEngine_Time.get_time();
			this.last = fVar4;
			if (c != null) {
				pWVar3 = this.owner;
				iVar2 = UnityEngine_Collision.get_contactCount(c);
				if (iVar2 < 1) {
					__this_00 = UnityEngine_Component.get_transform(this);
					if (__this_00 == null) goto LAB_026c9afc;
					UVar7 = UnityEngine_Transform.get_position(__this_00);
					fVar6 = UVar7.z;
					fVar5 = UVar7.y;
					fVar4 = UVar7.x;
				}
				else {
					UnityEngine_Collision.GetContact(&UStack_c0,c,0);
					UStack_90.m_Point.z = UStack_c0.m_Point.z;
					UStack_90.m_Normal.x = UStack_c0.m_Normal.x;
					UStack_90.m_Point.x = UStack_c0.m_Point.x;
					UStack_90.m_Point.y = UStack_c0.m_Point.y;
					UStack_90.m_Impulse.x = UStack_c0.m_Impulse.x;
					UStack_90.m_Impulse.y = UStack_c0.m_Impulse.y;
					UStack_90.m_Normal.y = UStack_c0.m_Normal.y;
					UStack_90.m_Normal.z = UStack_c0.m_Normal.z;
					UStack_90.m_OtherColliderInstanceID = UStack_c0.m_OtherColliderInstanceID;
					UStack_90.m_Separation = UStack_c0.m_Separation;
					UStack_90.m_Impulse.z = UStack_c0.m_Impulse.z;
					UStack_90.m_ThisColliderInstanceID = UStack_c0.m_ThisColliderInstanceID;
					UVar7 = UnityEngine_ContactPoint.get_point(&UStack_90);
					fVar6 = UVar7.z;
					fVar5 = UVar7.y;
					fVar4 = UVar7.x;
				}
				UVar7 = UnityEngine_Collision.get_relativeVelocity(c);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pWVar3 != null) {
					at.y = fVar5;
					at.x = fVar4;
					at.z = fVar6;
					Wardraft_Weapons_PhysicalCasingEjector.Clink(pWVar3,at,SQRT(UVar7.z * UVar7.z + UVar7.x * UVar7.x + UVar7.y * UVar7.y));
					return;
				}
			}
		}
		LAB_026c9afc:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.last = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

