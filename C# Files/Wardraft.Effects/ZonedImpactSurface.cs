// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
public class ZonedImpactSurface : ImpactSurface // TypeDefIndex: 733
{
	// Fields
	[Tooltip("Local-space boxes (centre, size) of the other material.")]
	public Bounds[] zones; // 0x28
	public SurfaceType zoneType; // 0x30

	// Methods

	public override SurfaceType TypeAt(Vector3 worldPoint)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		ulong uVar3;
		int *piVar4;
		UnityEngine_Bounds_array *pUVar5;
		ulong uVar6;
		UnityEngine_Bounds_o *pUVar7;
		UnityEngine_Vector3_o point;
		UnityEngine_Bounds_o UStack_60;

		UStack_60.m_Center.x = 0.0;
		UStack_60.m_Center.y = 0.0;
		UStack_60.m_Center.z = 0.0;
		UStack_60.m_Extents.x = 0.0;
		UStack_60.m_Extents.y = 0.0;
		UStack_60.m_Extents.z = 0.0;
		if ((this.zones != null) && (this.zones.Length != 0)) {
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 != null) {
				point = UnityEngine_Transform.InverseTransformPoint(__this_00,worldPoint);
				pUVar5 = this.zones;
				if (pUVar5 != null) {
					if (0 < (int)pUVar5.Length) {
						uVar6 = 0;
						uVar3 = pUVar5.Length & 0xffffffff;
						pUVar7 = pUVar5.m_Items;
						do {
							UStack_60._8_8_ = *(undefined8 *)&(pUVar7.m_Center).z;
							UStack_60.m_Center.x = (pUVar7.m_Center).x;
							UStack_60.m_Center.y = (pUVar7.m_Center).y;
							UStack_60.m_Extents.y = (pUVar7.m_Extents).y;
							UStack_60.m_Extents.z = (pUVar7.m_Extents).z;
							bVar2 = UnityEngine_Bounds.Contains(&UStack_60,point);
							if (bVar2) {
								piVar4 = &this.zoneType;
								goto LAB_028951bc;
							}
							uVar1 = (uint)pUVar5.Length;
							uVar3 = (ulong)uVar1;
							uVar6 = uVar6 + 1;
							pUVar7 = pUVar7 + 1;
						} while ((long)uVar6 < (long)(int)uVar1);
					}
					goto LAB_028951b8;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_028951b8:
		piVar4 = &this.type;
		LAB_028951bc:
		return *piVar4;
	}

	public void .ctor()
	{
		UnityEngine_Bounds_array *pUVar1;

		pUVar1 = func_0x02600adc(UnityEngine_Bounds___TypeInfo,0);
		this.zones = pUVar1;
		func_0x026009b8();
		this.zoneType = 3;
		this.type = 1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

