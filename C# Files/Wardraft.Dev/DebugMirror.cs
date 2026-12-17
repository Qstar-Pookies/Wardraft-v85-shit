// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Dev
[RequireComponent(typeof(MeshRenderer))]
[DefaultExecutionOrder(2000)]
public class DebugMirror : MonoBehaviour // TypeDefIndex: 899
{
	// Fields
	[Tooltip("Master switch.")]
	public bool mirrorEnabled; // 0x20
	[Tooltip("Also show in Development builds on the headset (never in release builds).")]
	public bool allowInDevelopmentBuilds; // 0x21
	[Tooltip("Texture height in pixels. Lower = cheaper.")]
	public int resolution; // 0x24
	[Tooltip("Stop rendering when the viewer is farther than this (meters).")]
	public float maxViewDistance; // 0x28
	private Camera mirrorCamera; // 0x30
	private RenderTexture texture; // 0x38
	private MeshRenderer quadRenderer; // 0x40
	private Material material; // 0x48

	// Methods

	private void Awake()
	{
		int width;
		int height;
		bool bVar1;
		UnityEngine_MeshRenderer_o *pUVar2;
		UnityEngine_Material_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_RenderTexture_o *__this_00;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Transform_o *parent;
		UnityEngine_Camera_o *pUVar6;
		MethodInfo *extraout_x1;
		UnityEngine_Camera_o **ppUVar7;
		UnityEngine_MeshRenderer_o **ppUVar8;
		UnityEngine_Material_o **ppUVar9;
		UnityEngine_RenderTexture_o **ppUVar10;
		double dVar11;
		double dVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		double dStack_48;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar1 = UnityEngine_Application.get_isEditor();
		if (bVar1) {
		LAB_0292a8ec:
			if (this.mirrorEnabled != false) {
				pUVar2 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
				ppUVar8 = &this.quadRenderer;
				*ppUVar8 = pUVar2;
				func_0x026009b8(ppUVar8,pUVar2);
				if (*ppUVar8 == null) goto LAB_0292abec;
				pUVar3 = UnityEngine_Renderer.get_material(*ppUVar8);
				ppUVar9 = &this.material;
				*ppUVar9 = pUVar3;
				func_0x026009b8(ppUVar9,pUVar3);
				pUVar4 = UnityEngine_Component.get_transform(this);
				if (pUVar4 == null) goto LAB_0292abec;
				UVar14 = UnityEngine_Transform.get_lossyScale(pUVar4);
				height = this.resolution;
				fVar13 = UVar14.y;
				if (UVar14.y <= 0.01) {
					fVar13 = 0.01;
				}
				if (height < 0x41) {
					height = 0x40;
				}
				fVar13 = ABS(UVar14.x / fVar13) * (float)height;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar12 = (double)fVar13;
				dVar11 = (double)func_0x05699b50(dVar12,&dStack_48);
				if (0.0 <= fVar13) {
					if (dVar11 == 0.5) {
						dVar11 = 1.0;
						goto LAB_0292aa30;
					}
					dStack_48 = (double)(long)(dVar12 + 0.5);
				}
				else if (dVar11 == -0.5) {
					dVar11 = -1.0;
		LAB_0292aa30:
					if (((long)dStack_48 & 1U) != 0) {
						dStack_48 = dStack_48 + dVar11;
					}
				}
				else {
					dStack_48 = (double)(long)(dVar12 + -0.5);
				}
				width = -0x80000000;
				if (dStack_48 != INFINITY) {
					width = (int)dStack_48;
				}
				if (width < 0x41) {
					width = 0x40;
				}
				__this_00 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
				UnityEngine_RenderTexture.ctor(__this_00,width,height,0x10);
				if (__this_00 != null) {
					UnityEngine_Object.set_name(__this_00,"DebugMirrorRT");
					ppUVar10 = &this.texture;
					*ppUVar10 = __this_00;
					func_0x026009b8(ppUVar10,__this_00);
					if (this.material != null) {
						UnityEngine_Material.set_mainTexture(this.material,*ppUVar10);
						if (*ppUVar9 != null) {
							UnityEngine_Material.set_mainTextureScale(*ppUVar9,(UnityEngine_Vector2_o)0x3f800000bf800000);
							if (*ppUVar9 != null) {
								UnityEngine_Material.set_mainTextureOffset(*ppUVar9,(UnityEngine_Vector2_o)0x3f800000);
								pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(pUVar5,"DebugMirrorCamera");
								if (pUVar5 != null) {
									pUVar4 = UnityEngine_GameObject.get_transform(pUVar5);
									parent = UnityEngine_Component.get_transform(this);
									if (pUVar4 != null) {
										UnityEngine_Transform.SetParent(pUVar4,parent,false);
										pUVar6 =  UnityEngine_GameObject.AddComponent<object>(pUVar5, Method_UnityEngine_GameObject_AddComponent<Camera>__);
										ppUVar7 = &this.mirrorCamera;
										*ppUVar7 = pUVar6;
										func_0x026009b8(ppUVar7,pUVar6);
										if (*ppUVar7 != null) {
											UnityEngine_Camera.set_stereoTargetEye(*ppUVar7,0);
											if (*ppUVar7 != null) {
												UnityEngine_Camera.set_targetTexture(*ppUVar7,*ppUVar10);
												pUVar6 = *ppUVar7;
												if (pUVar6 != null) {
													if (pcRam0000000005e1ad28 == (code *)0x0) {
														pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
													}
													(*pcRam0000000005e1ad28)(pUVar6,0);
													return;
												}
											}
										}
									}
								}
							}
						}
					}
				}
				goto LAB_0292abec;
			}
		}
		else if (this.allowInDevelopmentBuilds != false) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Debug.get_isDebugBuild();
			if (bVar1) goto LAB_0292a8ec;
		}
		pUVar5 = UnityEngine_Component.get_gameObject(this);
		if (pUVar5 != null) {
			if (pcRam0000000005e1ae08 == (code *)0x0) {
				pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
			}
			(*pcRam0000000005e1ae08)(pUVar5,0);
			return;
		}
		LAB_0292abec:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Camera_o *other;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Camera_o *pUVar5;
		float fVar6;
		float right;
		float fVar7;
		float left;
		float fVar8;
		float top;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o UVar17;
		UnityEngine_Matrix4x4_o UStack_130;
		UnityEngine_Matrix4x4_o UStack_f0;
		UnityEngine_Matrix4x4_o UStack_b0;

		other = UnityEngine_Camera.get_main();
		pUVar5 = this.mirrorCamera;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(other,null);
			if (!bVar1) {
				pUVar3 = UnityEngine_Component.get_transform(this);
				if (pUVar3 != null) {
					UVar14 = UnityEngine_Transform.get_position(pUVar3);
					pUVar3 = UnityEngine_Component.get_transform(this);
					if (pUVar3 != null) {
						UVar15 = UnityEngine_Transform.get_forward(pUVar3);
						fVar8 = UVar15.z;
						fVar6 = UVar15.x;
						if ((other != null) && (pUVar3 = UnityEngine_Component.get_transform(other), pUVar3 != null)) {
							fVar11 = -UVar15.y;
							UVar16 = UnityEngine_Transform.get_position(pUVar3);
							fVar10 = ((UVar16.y - UVar14.y) * fVar11 - fVar6 * (UVar16.x - UVar14.x)) - fVar8 * (UVar16.z - UVar14.z);
							if (fVar10 <= 0.01) {
								return;
							}
							if (this.maxViewDistance < fVar10) {
								return;
							}
							if (this.mirrorCamera != null) {
								pUVar3 = UnityEngine_Component.get_transform(this.mirrorCamera);
								pUVar4 = UnityEngine_Component.get_transform(this);
								if (pUVar4 != null) {
									UVar14 = UnityEngine_Transform.get_up(pUVar4);
									forward.y = fVar11;
									forward.x = -fVar6;
									forward.z = -fVar8;
									UVar17 = UnityEngine_Quaternion.LookRotation(forward,UVar14);
									if (pUVar3 != null) {
										fVar10 = fVar10 + fVar10;
										fVar12 = UVar16.x + fVar6 * fVar10;
										fVar13 = UVar16.y + UVar15.y * fVar10;
										fVar10 = UVar16.z + fVar8 * fVar10;
										UVar14.y = fVar13;
										UVar14.x = fVar12;
										UVar14.z = fVar10;
										UnityEngine_Transform.SetPositionAndRotation(pUVar3,UVar14,UVar17);
										pUVar4 = UnityEngine_Component.get_transform(this);
										if (pUVar4 != null) {
											UVar14 = UnityEngine_Transform.TransformPoint(pUVar4,-0.5,-0.5,0.0);
											UVar14 = UnityEngine_Transform.InverseTransformPoint(pUVar3,UVar14);
											top = UVar14.y;
											right = UVar14.x;
											pUVar4 = UnityEngine_Component.get_transform(this);
											if (pUVar4 != null) {
												UVar15 = UnityEngine_Transform.TransformPoint(pUVar4,0.5,0.5,0.0);
												UVar15 = UnityEngine_Transform.InverseTransformPoint(pUVar3,UVar15);
												fVar9 = UVar15.y;
												fVar7 = UVar15.x;
												left = right;
												if (fVar7 <= right) {
													left = fVar7;
												}
												if (right <= fVar7) {
													right = fVar7;
												}
												fVar7 = top;
												if (fVar9 <= top) {
													fVar7 = fVar9;
												}
												if (top <= fVar9) {
													top = fVar9;
												}
												if (this.mirrorCamera != null) {
													UnityEngine_Camera.CopyFrom(this.mirrorCamera,other);
													if (this.mirrorCamera != null) {
														UnityEngine_Camera.set_stereoTargetEye(this.mirrorCamera,0);
														if (this.mirrorCamera != null) {
															UnityEngine_Camera.set_targetTexture(this.mirrorCamera,this.texture);
															pUVar4 = UnityEngine_Component.get_transform(this);
															if (pUVar4 != null) {
																UVar15 = UnityEngine_Transform.get_up(pUVar4);
																UVar16.y = fVar11;
																UVar16.x = -fVar6;
																UVar16.z = -fVar8;
																UVar17 = UnityEngine_Quaternion.LookRotation(UVar16,UVar15);
																UVar15.y = fVar13;
																UVar15.x = fVar12;
																UVar15.z = fVar10;
																UnityEngine_Transform.SetPositionAndRotation(pUVar3,UVar15,UVar17);
																pUVar5 = this.mirrorCamera;
																iVar2 = UnityEngine_Camera.get_cullingMask(other);
																iVar2 = Wardraft_Player_FirstPersonVisibility.MirrorCullingMask(iVar2);
																if (pUVar5 != null) {
																	UnityEngine_Camera.set_cullingMask(pUVar5,iVar2);
																	if (this.mirrorCamera != null) {
																		fVar6 = UVar14.z;
																		if (UVar14.z <= 0.01) {
																			fVar6 = 0.01;
																		}
																		UnityEngine_Camera.set_nearClipPlane(this.mirrorCamera,fVar6);
																		pUVar5 = this.mirrorCamera;
																		fVar8 = UnityEngine_Camera.get_farClipPlane(other);
																		if (pUVar5 != null) {
																			UnityEngine_Camera.set_farClipPlane(pUVar5,fVar8);
																			pUVar5 = this.mirrorCamera;
																			fVar8 = UnityEngine_Camera.get_farClipPlane(other);
																			UnityEngine_Matrix4x4.Frustum(&UStack_f0,left,right,fVar7,top,fVar6,fVar8);
																			UStack_b0.m20 = UStack_f0.m20;
																			UStack_b0.m30 = UStack_f0.m30;
																			UStack_b0.m00 = UStack_f0.m00;
																			UStack_b0.m10 = UStack_f0.m10;
																			UStack_b0.m21 = UStack_f0.m21;
																			UStack_b0.m31 = UStack_f0.m31;
																			UStack_b0.m01 = UStack_f0.m01;
																			UStack_b0.m11 = UStack_f0.m11;
																			UStack_b0.m22 = UStack_f0.m22;
																			UStack_b0.m32 = UStack_f0.m32;
																			UStack_b0.m02 = UStack_f0.m02;
																			UStack_b0.m12 = UStack_f0.m12;
																			UStack_b0.m23 = UStack_f0.m23;
																			UStack_b0.m33 = UStack_f0.m33;
																			UStack_b0.m03 = UStack_f0.m03;
																			UStack_b0.m13 = UStack_f0.m13;
																			if (pUVar5 != null) {
																				UStack_130.m20 = UStack_f0.m20;
																				UStack_130.m30 = UStack_f0.m30;
																				UStack_130.m00 = UStack_f0.m00;
																				UStack_130.m10 = UStack_f0.m10;
																				UStack_130.m21 = UStack_f0.m21;
																				UStack_130.m31 = UStack_f0.m31;
																				UStack_130.m01 = UStack_f0.m01;
																				UStack_130.m11 = UStack_f0.m11;
																				UStack_130.m22 = UStack_f0.m22;
																				UStack_130.m32 = UStack_f0.m32;
																				UStack_130.m02 = UStack_f0.m02;
																				UStack_130.m12 = UStack_f0.m12;
																				UStack_130.m23 = UStack_f0.m23;
																				UStack_130.m33 = UStack_f0.m33;
																				UStack_130.m03 = UStack_f0.m03;
																				UStack_130.m13 = UStack_f0.m13;
																				UnityEngine_Camera.set_projectionMatrix(pUVar5,&UStack_130);
																				if (this.mirrorCamera != null) {
																					UnityEngine_Camera.Render(this.mirrorCamera);
																					return;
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
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Material_o *pUVar2;
		UnityEngine_RenderTexture_o *pUVar3;
		UnityEngine_Object_o *x;

		pUVar3 = this.texture;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			UnityEngine_RenderTexture.Release(this.texture);
			pUVar3 = this.texture;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar3);
		}
		x = this.material;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = this.material;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af70 == (code *)0x0) {
				pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af70)(0,pUVar2);
			return;
		}
		return;
	}

	public void .ctor()
	{
		this.mirrorEnabled = true;
		this.allowInDevelopmentBuilds = true;
		this.resolution = 0x200;
		this.maxViewDistance = 15.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

