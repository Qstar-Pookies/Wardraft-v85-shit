// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public struct GlowSprites.Glow // TypeDefIndex: 601
{
	// Fields
	public Vector3 position; // 0x0
	public float size; // 0xC
	public Color color; // 0x10
	public Vector3 normal; // 0x20
}

// Namespace: Wardraft.Maps
[RequireComponent(typeof(ParticleSystem))]
public class GlowSprites : MonoBehaviour // TypeDefIndex: 602
{
	// Fields
	public List<GlowSprites.Glow> glows; // 0x20

	// Methods

	private void Start()
	{
		int capacity;
		uint uVar1;
		MethodInfo *pMVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		bool bVar5;
		UnityEngine_ParticleSystem_o *__this_00;
		UnityEngine_Transform_o *pUVar6;
		System_Collections_Generic_List_Vector4__o *__this_01;
		ulong uVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Vector4_array *pUVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		ulong uVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector4_o item;
		undefined1 auStack_320 [144];
		System_Collections_Generic_List_Enumerator_T__o SStack_290;
		undefined8 uStack_278;
		ulong uStack_270;
		ulong uStack_268;
		undefined8 uStack_260;
		undefined8 uStack_258;
		undefined1 auStack_200 [16];
		undefined8 uStack_1f0;
		undefined8 uStack_1e8;
		undefined8 uStack_1e0;
		undefined8 uStack_1d8;
		undefined8 uStack_1d0;
		undefined8 uStack_1c8;
		UnityEngine_ParticleSystem_EmitParams_o UStack_1c0;

		func_0x05699bf0(&UStack_1c0.m_StartLifetimeSet,0,0x90);
		uStack_1d8 = 0;
		uStack_1e0 = 0;
		uStack_1c8 = 0;
		uStack_1d0 = 0;
		auStack_200._8_4_ = 0;
		auStack_200._12_4_ = 0;
		auStack_200._0_8_ = 0x0;
		uStack_1e8 = 0;
		uStack_1f0 = 0x0;
		__this_00 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<ParticleSystem>__);
		pUVar6 = UnityEngine_Component.get_transform(this);
		if (pUVar6 != null) {
			pUVar6 = UnityEngine_Transform.get_root(pUVar6);
			func_0x05699bf0(&UStack_1c0,0,0x90);
			UnityEngine_ParticleSystem_EmitParams.set_velocity(&UStack_1c0,UnityEngine_Vector3.zeroVector);
			UnityEngine_ParticleSystem_EmitParams.set_startLifetime(&UStack_1c0,1e+06);
			UnityEngine_ParticleSystem_EmitParams.set_applyShapeToPosition(&UStack_1c0,false);
			func_0x05699ae0(&UStack_1c0.m_StartLifetimeSet,&UStack_1c0,0x90);
			if (this.glows != null) {
				capacity = this.glows._size;
				__this_01 =  func_0x02600c80(System_Collections_Generic_List<Vector4>_TypeInfo);
				System_Collections_Generic_List<Vector4>.ctor(__this_01,capacity, Method_System_Collections_Generic_List<Vector4>__ctor__);
				if (this.glows != null) {
					System_Collections_Generic_List<GlowSprites_Glow>.GetEnumerator(&SStack_290,this.glows,  Method_System_Collections_Generic_List<GlowSprites_Glow>_GetEnumerator__);
					auStack_200._8_4_ = SStack_290._index;
					auStack_200._12_4_ = SStack_290._version;
					auStack_200._0_8_ = SStack_290._list;
					uStack_1e8 = uStack_278;
					uStack_1f0 = SStack_290._current;
					uStack_1d8 = uStack_268;
					uStack_1e0 = uStack_270;
					uStack_1c8 = uStack_258;
					uStack_1d0 = uStack_260;
					while (bVar5 = System_Collections_Generic_List_Enumerator<GlowSprites_Glow>.MoveNext(auStack_200,  Method_System_Collections_Generic_List_Enumerator<GlowSprites_Glow>_MoveNext__), bVar5) {
						uVar7 = uStack_1e0 & 0xffffffff;
						uVar3 = uStack_1e0._4_4_;
						uVar14 = uStack_1d8 & 0xffffffff;
						uVar4 = uStack_1d8._4_4_;
						fVar11 = (float)uStack_1d0;
						fVar13 = uStack_1d0._4_4_;
						fVar12 = (float)uStack_1c8;
						fVar10 = uStack_1e8._4_4_;
						UVar15 = UnityEngine_Transform.TransformPoint(pUVar6,(float)uStack_1f0,uStack_1f0._4_4_,(float)uStack_1e8);
						UnityEngine_ParticleSystem_EmitParams.set_position(&UStack_1c0.m_StartLifetimeSet, UVar15);
						UnityEngine_ParticleSystem_EmitParams.set_startSize(&UStack_1c0.m_StartLifetimeSet, fVar10);
						uVar7 = func_0x026bdcf4(uVar7,uVar3,uVar14,uVar4,0);
						UnityEngine_ParticleSystem_EmitParams.set_startColor(&UStack_1c0.m_StartLifetimeSet, (UnityEngine_Color32_o)(uVar7 & 0xffffffff));
						func_0x05699ae0(&SStack_290,&UStack_1c0.m_StartLifetimeSet,0x90);
						func_0x05699ae0(auStack_320,&SStack_290,0x90);
						UnityEngine_ParticleSystem.Emit(__this_00,auStack_320,1);
						if (fVar11 * fVar11 + fVar13 * fVar13 + fVar12 * fVar12 <= 0.01) {
		LAB_0283b704:
							pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar10 = (pUVar8.zeroVector).x;
							fVar11 = (pUVar8.zeroVector).y;
							fVar13 = (pUVar8.zeroVector).z;
						}
						else {
							UVar15 = UnityEngine_Transform.TransformDirection(pUVar6,fVar11,fVar13,fVar12);
							fVar13 = UVar15.z;
							fVar11 = UVar15.y;
							fVar10 = UVar15.x;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar12 = SQRT(fVar13 * fVar13 + fVar10 * fVar10 + fVar11 * fVar11);
							if (fVar12 <= 1e-05) {
								if (cRam0000000005e09062 == '\0') {
									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
									goto LAB_0283b700;
								}
								goto LAB_0283b704;
							}
							fVar10 = fVar10 / fVar12;
							fVar11 = fVar11 / fVar12;
							fVar13 = fVar13 / fVar12;
						}
						pMVar2 = Method_System_Collections_Generic_List<Vector4>_Add__;
						pUVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						uVar1 = __this_01._size;
						if (uVar1 < (uint)pUVar9.Length) {
							__this_01._size = uVar1 + 1;
							pUVar9[(int)uVar1].x = fVar10;
							pUVar9[(int)uVar1].y = fVar11;
							pUVar9[(int)uVar1].z = fVar13;
							pUVar9[(int)uVar1].w = 0.0;
						}
						else {
							item.y = fVar11;
							item.x = fVar10;
							item.z = fVar13;
							item.w = 0.0;
							System_Collections_Generic_List<Vector4>.AddWithResize(__this_01,item, *(MethodInfo_35CF4DC **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
					}
					System_Collections_Generic_List_Enumerator<GlowSprites_Glow>.Dispose(auStack_200,  Method_System_Collections_Generic_List_Enumerator<GlowSprites_Glow>_Dispose__);
					if (__this_00 != null) {
						UnityEngine_ParticleSystem.SetCustomParticleData(__this_00,__this_01,0);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_GlowSprites_Glow__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<GlowSprites_Glow>_TypeInfo,method);
		System_Collections_Generic_List<GlowSprites_Glow>.ctor(__this_00, Method_System_Collections_Generic_List<GlowSprites_Glow>__ctor__);
		this.glows = __this_00;
		func_0x026009b8(&this.glows,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

