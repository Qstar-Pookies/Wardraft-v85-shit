// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private enum LoadingCompositorLayer.State // TypeDefIndex: 651
{
	// Fields
	public int value__; // 0x0
	public const LoadingCompositorLayer.State Idle = 0;
	public const LoadingCompositorLayer.State WaitId = 1;
	public const LoadingCompositorLayer.State Ready = 2;
	public const LoadingCompositorLayer.State Failed = 3;
}

// Namespace: 
private struct LoadingCompositorLayer.Sizei // TypeDefIndex: 652
{
	// Fields
	public int w; // 0x0
	public int h; // 0x4
}

// Namespace: 
private struct LoadingCompositorLayer.Vector3f // TypeDefIndex: 653
{
	// Fields
	public float x; // 0x0
	public float y; // 0x4
	public float z; // 0x8
}

// Namespace: 
private struct LoadingCompositorLayer.Posef // TypeDefIndex: 654
{
	// Fields
	public float ox; // 0x0
	public float oy; // 0x4
	public float oz; // 0x8
	public float ow; // 0xC
	public float px; // 0x10
	public float py; // 0x14
	public float pz; // 0x18
}

// Namespace: 
private static class LoadingCompositorLayer.Native // TypeDefIndex: 655
{
	// Fields
	private const string Lib = "OVRPlugin";

	// Methods

	public static extern int CalculateLayerDesc(int shape, int layout, ref LoadingCompositorLayer.Sizei textureSize, int mipLevels, int sampleCount, int format, int layerFlags, IntPtr layerDesc)
	{
		int iVar1;
		undefined *puStack_80;
		undefined8 uStack_78;
		undefined *puStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined4 uStack_58;
		undefined1 uStack_54;

		if (pcRam0000000005e09bc0 == (code *)0x0) {
			puStack_80 = &UNK_0115f1b8 /* constant table: int[] {1347573327, 1768387948, 1701511278, 1818586738} */;
			uStack_78 = 9;
			puStack_70 = &UNK_01182990 /* constant table: int[] {1886549615, 1818313567, 1634497891, 1632396660} */;
			uStack_68 = 0x17;
			uStack_58 = 0x28;
			uStack_60 = 0x200000001;
			uStack_54 = 0;
			pcRam0000000005e09bc0 = (code *)func_0x026010c4(&puStack_80,layout,textureSize,mipLevels,sampleCount,format, layerFlags);
		}
		iVar1 = (*pcRam0000000005e09bc0) (shape,layout,textureSize,mipLevels,sampleCount,format,layerFlags,layerDesc);
		return iVar1;
	}

	public static extern int EnqueueSetupLayer2(IntPtr desc, int compositionDepth, IntPtr layerId)
	{
		int iVar1;
		undefined *puStack_60;
		undefined8 uStack_58;
		undefined *puStack_50;
		undefined8 uStack_48;
		undefined8 uStack_40;
		undefined4 uStack_38;
		undefined1 uStack_34;

		if (pcRam0000000005e09bc8 == (code *)0x0) {
			puStack_60 = &UNK_0115f1b8 /* constant table: int[] {1347573327, 1768387948, 1701511278, 1818586738} */;
			uStack_58 = 9;
			puStack_50 = &UNK_0115be3a /* constant table: int[] {1886549615, 1903052127, 1702192501, 1970562387} */;
			uStack_48 = 0x17;
			uStack_38 = 0x14;
			uStack_40 = 0x200000001;
			uStack_34 = 0;
			pcRam0000000005e09bc8 = (code *)func_0x026010c4(&puStack_60);
		}
		iVar1 = (*pcRam0000000005e09bc8)(desc,compositionDepth,layerId);
		return iVar1;
	}

	public static extern int GetLayerTextureStageCount(int layerId, ref int count)
	{
		int iVar1;
		undefined *puStack_50;
		undefined8 uStack_48;
		undefined *puStack_40;
		undefined8 uStack_38;
		undefined8 uStack_30;
		undefined4 uStack_28;
		undefined1 uStack_24;

		if (pcRam0000000005e09bd0 == (code *)0x0) {
			puStack_50 = &UNK_0115f1b8 /* constant table: int[] {1347573327, 1768387948, 1701511278, 1818586738} */;
			uStack_48 = 9;
			puStack_40 = &UNK_01179070 /* constant table: int[] {1886549615, 1952794463, 1702453580, 2019906674} */;
			uStack_38 = 0x1e;
			uStack_28 = 0xc;
			uStack_30 = 0x200000001;
			uStack_24 = 0;
			pcRam0000000005e09bd0 = (code *)func_0x026010c4(&puStack_50);
		}
		iVar1 = (*pcRam0000000005e09bd0)(layerId,count);
		return iVar1;
	}

	public static extern int GetLayerTexture2(int layerId, int stage, int eye, ref IntPtr tex, ref IntPtr depthTex)
	{
		int iVar1;
		undefined *puStack_70;
		undefined8 uStack_68;
		undefined *puStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		undefined4 uStack_48;
		undefined1 uStack_44;

		if (pcRam0000000005e09bd8 == (code *)0x0) {
			puStack_70 = &UNK_0115f1b8 /* constant table: int[] {1347573327, 1768387948, 1701511278, 1818586738} */;
			uStack_68 = 9;
			puStack_60 = &UNK_0118e1e3 /* constant table: int[] {1886549615, 1952794463, 1702453580, 2019906674} */;
			uStack_58 = 0x15;
			uStack_48 = 0x1c;
			uStack_50 = 0x200000001;
			uStack_44 = 0;
			pcRam0000000005e09bd8 = (code *)func_0x026010c4(&puStack_70,stage,eye);
		}
		iVar1 = (*pcRam0000000005e09bd8)(layerId,stage,eye,tex,depthTex);
		return iVar1;
	}

	public static extern int Submit(uint flags, IntPtr left, IntPtr right, int layerId, int frameIndex, ref LoadingCompositorLayer.Posef pose, ref LoadingCompositorLayer.Vector3f scale, int layerIndex)
	{
		int iVar1;
		undefined *puStack_80;
		undefined8 uStack_78;
		undefined *puStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined4 uStack_58;
		undefined1 uStack_54;

		if (pcRam0000000005e09be0 == (code *)0x0) {
			puStack_80 = &UNK_0115f1b8 /* constant table: int[] {1347573327, 1768387948, 1701511278, 1818586738} */;
			uStack_78 = 9;
			puStack_70 = &UNK_01170d82 /* constant table: int[] {1886549615, 1903052127, 1702192501, 1835169107} */;
			uStack_68 = 0x17;
			uStack_58 = 0x30;
			uStack_60 = 0x200000001;
			uStack_54 = 0;
			pcRam0000000005e09be0 = (code *)func_0x026010c4(&puStack_80,left,right,layerId,frameIndex,pose,scale,layerIndex);
		}
		iVar1 = (*pcRam0000000005e09be0)(flags,left,right,layerId,frameIndex,pose,scale,layerIndex);
		return iVar1;
	}
}

// Namespace: Wardraft.Loading
public sealed class LoadingCompositorLayer // TypeDefIndex: 656
{
	// Fields
	public const int Up = 4;
	public static int Submits; // 0x0
	public static int LastSubmitFrame; // 0x4
	public static string Status; // 0x8
	private LoadingCompositorLayer.State state; // 0x10
	private int[] idBox; // 0x18
	private GCHandle idHandle; // 0x20
	private IntPtr descBuf; // 0x28
	private float setupAt; // 0x30
	private int stageCount; // 0x34
	private Texture2D[] stages; // 0x38
	private RenderTexture rt; // 0x40
	private readonly int w; // 0x48
	private readonly int h; // 0x4C
	private static int flipFlag; // 0x10
	private static int disabledFlag; // 0x14
	private bool rtFilled; // 0x50
	private const uint OnTop = 1;
	private const uint NoDepth = 4;

	// Properties
	public static bool LiveThisFrame { get; }
	public bool Ready { get; }
	public bool Failed { get; }
	private static bool FlipY { get; }
	private static bool Disabled { get; }
	public static bool Supported { get; }

	// Methods

	public static bool get_LiveThisFrame()
	{
		int iVar1;
		int iVar2;

		if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Loading_LoadingCompositorLayer.LastSubmitFrame;
		iVar2 = UnityEngine_Time.get_frameCount();
		return iVar1 == iVar2;
	}

	public void .ctor(int canvasW, int canvasH)
	{
		System_Int32_array *pSVar1;

		pSVar1 = func_0x02600adc(int___TypeInfo,1);
		this.idBox = pSVar1;
		func_0x026009b8();
		this.descBuf = 0;
		System_Object.ctor(this);
		this.w = canvasW << 2;
		this.h = canvasH << 2;
		return;
	}

	public bool get_Ready()
	{
		return this.state == 2;
	}

	public bool get_Failed()
	{
		return this.state == 3;
	}

	private static bool get_FlipY()
	{
		bool bVar1;
		System_String_o *a;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Loading_LoadingCompositorLayer_c *pWVar2;

		if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingCompositorLayer_TypeInfo);
			in_x1 = extraout_x1_00;
		}
		pWVar2 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo;
		if (Wardraft_Loading_LoadingCompositorLayer.flipFlag < 0) {
			if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_LoadingCompositorLayer_TypeInfo);
				in_x1 = extraout_x1_01;
			}
			a = Wardraft_Loading_LoadingCompositorLayer.Extra("wd_ovlflip",in_x1);
			bVar1 = System_String.op_Equality(a,"0");
			if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_LoadingCompositorLayer_TypeInfo);
			}
			pWVar2 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo;
			Wardraft_Loading_LoadingCompositorLayer.flipFlag = ~(uint)bVar1 & 1;
		}
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar2);
			pWVar2 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo;
		}
		return pWVar2.static_fields.flipFlag == 1;
	}

	private static bool get_Disabled()
	{
		bool bVar1;
		System_String_o *a;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Loading_LoadingCompositorLayer_c *pWVar2;

		if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingCompositorLayer_TypeInfo);
			in_x1 = extraout_x1_00;
		}
		pWVar2 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo;
		if (Wardraft_Loading_LoadingCompositorLayer.disabledFlag < 0) {
			if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_LoadingCompositorLayer_TypeInfo);
				in_x1 = extraout_x1_01;
			}
			a = Wardraft_Loading_LoadingCompositorLayer.Extra("wd_ovl",in_x1);
			bVar1 = System_String.op_Equality(a,"1");
			if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_LoadingCompositorLayer_TypeInfo);
			}
			pWVar2 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo;
			Wardraft_Loading_LoadingCompositorLayer.disabledFlag = ~(uint)bVar1 & 1;
		}
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar2);
			pWVar2 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo;
		}
		return pWVar2.static_fields.disabledFlag == 1;
	}

	public static bool get_Supported()
	{
		bool bVar1;
		undefined1 uVar2;
		Wardraft_Loading_LoadingCompositorLayer_c *method_00;

		method_00 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo;
		if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Loading_LoadingCompositorLayer.get_Disabled(method_00);
		if (bVar1) {
			return false;
		}
		if (pcRam0000000005e1e838 == (code *)0x0) {
			pcRam0000000005e1e838 = (code *)func_0x026009d0(&UNK_01187c04 /* constant table: int[] {1953066581, 1735279993, 778399337, 1479430744} */);
		}
		uVar2 = (*pcRam0000000005e1e838)();
		return (bool)uVar2;
	}

	public bool Tick(Texture canvas, bool canvasChanged, Vector3 localPos, Quaternion localRot, Vector2 sizeMeters)
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		int frameIndex;
		Wardraft_Loading_LoadingCompositorLayer_c *pWVar4;
		longlong left;
		System_String_o *pSVar5;
		MethodInfo *method_00;
		MethodInfo *pMVar6;
		uint uVar7;
		System_Int32_array *pSVar8;
		Wardraft_Loading_LoadingCompositorLayer_StaticFields *pWVar9;
		UnityEngine_Texture2D_array *pUVar10;
		UnityEngine_RenderTexture_o *dest;
		UnityEngine_Texture_o *dst;
		UnityEngine_Texture_o *src;
		float fVar11;
		MethodInfo *in_stack_ffffffffffffff50;
		int iStack_a4;
		UnityEngine_Vector2_o UStack_a0;
		float fStack_98;
		Wardraft_Loading_LoadingCompositorLayer_Posef_o WStack_90;

		WStack_90.ox = 0.0;
		WStack_90.oy = 0.0;
		WStack_90.oz = 0.0;
		WStack_90.ow = 0.0;
		WStack_90.pz = 0.0;
		WStack_90.px = 0.0;
		WStack_90.py = 0.0;
		fStack_98 = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		iStack_a4 = 0;
		if (this.state == 3) {
			return false;
		}
		pWVar4 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo;
		if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Loading_LoadingCompositorLayer.get_Supported(pWVar4);
		if (!bVar3) {
			return false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar6 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(canvas,null);
		if (bVar3) {
			return false;
		}
		if (this.state == 1) {
			pSVar8 = this.idBox;
			if (pSVar8[0] < 1) {
				fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar11 - this.setupAt <= 3.0) {
					return false;
				}
				Wardraft_Loading_LoadingCompositorLayer.Fail(this,"no layer id after 3 s",pMVar6);
				return false;
			}
			Wardraft_Loading_LoadingCompositorLayer.GetTextures(this,method_00);
			if (this.state != 2) {
				return false;
			}
		}
		else {
			if (this.state == 0) {
				Wardraft_Loading_LoadingCompositorLayer.Setup(this,method_00);
				return false;
			}
			if ((!canvasChanged) && (this.rtFilled != false)) goto LAB_02856c48;
		}
		pWVar4 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo;
		if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Loading_LoadingCompositorLayer.get_FlipY(pWVar4);
		dest = this.rt;
		uVar7 = (UnityEngine_Graphics_TypeInfo._2).cctor_finished;
		if (bVar3) {
			if (uVar7 == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Graphics.Blit(canvas,dest,(UnityEngine_Vector2_o)0xbf8000003f800000, (UnityEngine_Vector2_o)0x3f80000000000000);
		}
		else {
			if (uVar7 == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Graphics.Blit(canvas,dest);
		}
		this.rtFilled = true;
		LAB_02856c48:
		frameIndex = UnityEngine_Time.get_frameCount();
		iVar1 = this.stageCount;
		if (iVar1 < 1) {
			uVar7 = 0;
		}
		else {
			iVar2 = 0;
			if (iVar1 != 0) {
				iVar2 = frameIndex / iVar1;
			}
			uVar7 = frameIndex - iVar2 * iVar1;
		}
		pUVar10 = this.stages;
		src = this.rt;
		dst = pUVar10[(int)uVar7];
		if ((UnityEngine_Graphics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Graphics.CopyTexture(src,0,0,dst,0,0);
		WStack_90.pz = -localPos.z;
		WStack_90._8_8_ = localRot._8_8_;
		WStack_90._16_8_ = localPos._0_8_;
		WStack_90.oy = -localRot.y;
		WStack_90.ox = -localRot.x;
		UStack_a0 = sizeMeters;
		fStack_98 = 1.0;
		if (canvas != null) {
			left = UnityEngine_Texture.GetNativeTexturePtr(canvas);
			pSVar8 = this.idBox;
			if ((int)pSVar8.Length != 0) {
				iStack_a4 = Wardraft_Loading_LoadingCompositorLayer_Native.Submit(5,left,0,pSVar8[0],frameIndex,&WStack_90, &UStack_a0,0, in_stack_ffffffffffffff50);
				if (iStack_a4 < 0) {
					pSVar5 = System_Int32.ToString((int)&iStack_a4);
					pMVar6 = 0x0;
					pSVar5 = System_String.Concat("submit ",pSVar5);
					Wardraft_Loading_LoadingCompositorLayer.Fail(this,pSVar5,pMVar6);
					return false;
				}
				if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo.static_fields;
				pWVar9.Submits = pWVar9.Submits + 1;
				pWVar9.LastSubmitFrame = frameIndex;
				return true;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private void Setup()
	{
		longlong lVar1;
		System_Int32_array *value;
		System_Runtime_InteropServices_GCHandle_o SVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar4;
		System_String_o **ppSVar5;
		uint ofs;
		longlong desc;
		float fVar6;
		MethodInfo *in_stack_ffffffffffffffc0;
		int iStack_34;
		Wardraft_Loading_LoadingCompositorLayer_Sizei_o WStack_28;

		iStack_34 = 0;
		if ((System_Runtime_InteropServices_Marshal_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Runtime_InteropServices_Marshal_TypeInfo,method);
		}
		lVar1 = System_Runtime_InteropServices_Marshal.AllocHGlobal(0x200);
		ofs = 0;
		this.descBuf = lVar1;
		while( true ) {
			if ((System_Runtime_InteropServices_Marshal_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_Runtime_InteropServices_Marshal.WriteInt32(lVar1,ofs,0);
			if (0x1fb < ofs) break;
			lVar1 = this.descBuf;
			ofs = ofs + 4;
		}
		WStack_28.w = this.w;
		WStack_28.h = this.h;
		pMVar4 = 0x1;
		iStack_34 = Wardraft_Loading_LoadingCompositorLayer_Native.CalculateLayerDesc(0,1,&WStack_28,1,1,1,0,this.descBuf,in_stack_ffffffffffffffc0);
		if (iStack_34 < 0) {
			pSVar3 = System_Int32.ToString((int)&iStack_34);
			ppSVar5 = &"CalculateLayerDesc ";
		}
		else {
			value = this.idBox;
			value[0] = 0;
			SVar2 = System_Runtime_InteropServices_GCHandle.Alloc(&value.obj,3);
			(this.idHandle).handle = SVar2.handle;
			desc = this.descBuf;
			lVar1 = System_Runtime_InteropServices_GCHandle.AddrOfPinnedObject(&this.idHandle);
			iStack_34 = Wardraft_Loading_LoadingCompositorLayer_Native.EnqueueSetupLayer2(desc,0,lVar1,pMVar4);
			if (-1 < iStack_34) {
				this.state = 1;
				fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
				this.setupAt = fVar6;
				if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_LoadingCompositorLayer.Status = "setting up";
				func_0x026009b8();
				return;
			}
			pSVar3 = System_Int32.ToString((int)&iStack_34);
			ppSVar5 = &"EnqueueSetupLayer2 ";
		}
		pMVar4 = 0x0;
		pSVar3 = System_String.Concat(*ppSVar5,pSVar3);
		Wardraft_Loading_LoadingCompositorLayer.Fail(this,pSVar3,pMVar4);
		return;
	}

	private void GetTextures()
	{
		int width;
		int height;
		uint uVar1;
		bool bVar2;
		UnityEngine_Texture2D_array *pUVar3;
		UnityEngine_Texture2D_o *pUVar4;
		System_String_o *pSVar5;
		UnityEngine_Texture_o *__this_00;
		System_Object_array *args;
		Il2CppObject *pIVar6;
		System_String_o *str3;
		undefined8 uVar7;
		MethodInfo *in_x2;
		System_String_o *str2;
		MethodInfo *in_x5;
		System_Int32_array *pSVar8;
		System_String_o **ppSVar9;
		System_String_o **ppSVar10;
		UnityEngine_Texture2D_array **ppUVar11;
		UnityEngine_RenderTexture_o **ppUVar12;
		long lVar13;
		int iStack_60;
		int iStack_5c;
		int iStack_58;
		int iStack_54;
		longlong lStack_50;
		MethodInfo *pMStack_48;
		uint uStack_3c;
		int iStack_38;
		int iStack_34;

		iStack_38 = 0;
		iStack_34 = 0;
		uStack_3c = 0;
		lStack_50 = 0;
		pMStack_48 = 0x0;
		pSVar8 = this.idBox;
		if (pSVar8 != null) {
			if ((int)pSVar8.Length == 0) goto LAB_028577e0;
			iStack_38 = Wardraft_Loading_LoadingCompositorLayer_Native.GetLayerTextureStageCount(pSVar8[0],&iStack_34,in_x2);
			if ((iStack_38 < 0) || (iStack_34 < 1)) {
				pSVar5 = System_Int32.ToString((int)&iStack_38);
				str3 = System_Int32.ToString((int)&iStack_34);
				ppSVar9 = &"stage count ";
				ppSVar10 = &" / ";
		LAB_028577a0:
				str2 = *ppSVar10;
				pSVar5 = System_String.Concat(*ppSVar9,pSVar5,str2,str3);
				Wardraft_Loading_LoadingCompositorLayer.Fail(this,pSVar5,str2);
				return;
			}
			this.stageCount = iStack_34;
			pUVar3 = func_0x02600adc(UnityEngine_Texture2D___TypeInfo);
			ppUVar11 = &this.stages;
			*ppUVar11 = pUVar3;
			func_0x026009b8(ppUVar11,pUVar3);
			uStack_3c = 0;
			if (0 < iStack_34) {
				do {
					lStack_50 = 0;
					pMStack_48 = 0x0;
					pSVar8 = this.idBox;
					if (pSVar8 == null) goto LAB_028577dc;
					if ((int)pSVar8.Length == 0) goto LAB_028577e0;
					iStack_38 = Wardraft_Loading_LoadingCompositorLayer_Native.GetLayerTexture2(pSVar8[0],uStack_3c,0,(longlong *)&pMStack_48,&lStack_50, in_x5);
					if ((iStack_38 < 0) || (bVar2 = System_IntPtr.op_Equality((longlong)pMStack_48,0), uVar1 = uStack_3c, bVar2)) {
						pSVar5 = System_Int32.ToString((int)&uStack_3c);
						str3 = System_Int32.ToString((int)&iStack_38);
						ppSVar9 = &"texture ";
						ppSVar10 = &": ";
						goto LAB_028577a0;
					}
					pUVar3 = this.stages;
					lVar13 = (long)(int)uStack_3c;
					in_x5 = pMStack_48;
					pUVar4 = UnityEngine_Texture2D.CreateExternalTexture(this.w,this.h,4,false,false,(longlong)pMStack_48);
					if (pUVar3 == null) goto LAB_028577dc;
					if ((uint)pUVar3.Length <= uVar1) goto LAB_028577e0;
					pUVar3[lVar13] = pUVar4;
					func_0x026009b8();
					pUVar3 = *ppUVar11;
					if (pUVar3 == null) goto LAB_028577dc;
					if ((uint)pUVar3.Length <= uStack_3c) goto LAB_028577e0;
					pUVar4 = pUVar3[(int)uStack_3c];
					pSVar5 = System_Int32.ToString((int)&uStack_3c);
					pSVar5 = System_String.Concat("LoadingLayer",pSVar5);
					if (pUVar4 == null) goto LAB_028577dc;
					UnityEngine_Object.set_name(pUVar4,pSVar5);
					uStack_3c = uStack_3c + 1;
				} while ((int)uStack_3c < iStack_34);
			}
			width = this.w;
			height = this.h;
			__this_00 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
			UnityEngine_RenderTexture.ctor(__this_00,width,height,0,0,2);
			if (__this_00 != null) {
				UnityEngine_Object.set_name(__this_00,"LoadingLayerRT");
				UnityEngine_Texture.set_filterMode(__this_00,0);
				UnityEngine_RenderTexture.set_useMipMap(__this_00,false);
				UnityEngine_RenderTexture.set_autoGenerateMips(__this_00,false);
				ppUVar12 = &this.rt;
				*ppUVar12 = __this_00;
				func_0x026009b8(ppUVar12,__this_00);
				if (*ppUVar12 != null) {
					UnityEngine_RenderTexture.Create(*ppUVar12);
					this.state = 2;
					args = func_0x02600adc(object___TypeInfo,4);
					pSVar8 = this.idBox;
					if (pSVar8 != null) {
						if ((int)pSVar8.Length == 0) goto LAB_028577e0;
						iStack_54 = pSVar8[0];
						pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_54);
						if (args != null) {
							if ((pIVar6 != null) && (lVar13 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar13 == 0)) {
		LAB_028577e4:
								uVar7 = func_0x02600cac();
								FUN_02600b5c(uVar7,0);
							}
							if ((int)args.Length != 0) {
								args[0] = pIVar6;
								func_0x026009b8(args.m_Items,pIVar6);
								iStack_58 = iStack_34;
								pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_58);
								if ((pIVar6 != null) && (lVar13 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_028577e4;
								if (1 < (uint)args.Length) {
									args[1] = pIVar6;
									func_0x026009b8(args.m_Items + 1,pIVar6);
									iStack_5c = this.w;
									pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_5c);
									if ((pIVar6 != null) && (lVar13 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_028577e4;
									if (2 < (uint)args.Length) {
										args[2] = pIVar6;
										func_0x026009b8(args.m_Items + 2,pIVar6);
										iStack_60 = this.h;
										pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_60);
										if ((pIVar6 != null) && (lVar13 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_028577e4;
										if (3 < (uint)args.Length) {
											args[3] = pIVar6;
											func_0x026009b8(args.m_Items + 3,pIVar6);
											pSVar5 = System_String.Format("ready: layer {0}, {1} stages, {2} x {3}",args);
											if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0)
											{
												func_0x02600b6c(Wardraft_Loading_LoadingCompositorLayer_TypeInfo);
											}
											ppSVar9 = &Wardraft_Loading_LoadingCompositorLayer. Status;
											*ppSVar9 = pSVar5;
											func_0x026009b8(ppSVar9,pSVar5);
											pSVar5 = System_String.Concat("[Loading] compositor layer ", Wardraft_Loading_LoadingCompositorLayer_TypeInfo. static_fields.Status);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar5);
											return;
										}
									}
								}
							}
		LAB_028577e0:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_028577dc:
		ThrowNullReferenceException();
	}

	private void Fail(string why)
	{
		System_String_o *pSVar1;
		System_String_o **ppSVar2;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;

		this.state = 3;
		pSVar1 = System_String.Concat("FAILED: ",why);
		if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingCompositorLayer_TypeInfo);
		}
		ppSVar2 = &Wardraft_Loading_LoadingCompositorLayer.Status;
		*ppSVar2 = pSVar1;
		func_0x026009b8(ppSVar2,pSVar1);
		pSVar1 = System_String.Concat("[Loading] compositor layer ", Wardraft_Loading_LoadingCompositorLayer.Status, " (the eye-buffer quad is used)");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar4 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar8 = UnityEngine_Debug.s_Logger;
		lVar5 = *(long *)pUVar8;
		uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
		if (uVar6 != 0) {
			piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar7 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
					goto LAB_05439808;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
		(*(code *)*puVar3)(pUVar8,2,pSVar1,puVar3[1]);
		return;
	}

	private static string Extra(string key)
	{
		System_String_o *pSVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		MethodInfo *pMVar5;
		UnityEngine_AndroidJavaObject_o *this;
		UnityEngine_AndroidJavaObject_o *__this_00;
		UnityEngine_AndroidJavaObject_o *__this_01;
		System_Object_array *args;
		System_String_o *pSVar6;
		VirtualInvokeData *pVVar7;
		undefined8 uVar8;
		MethodInfo *extraout_x1;
		long lVar9;
		UnityEngine_AndroidJavaObject_c *pUVar10;
		ulong uVar11;
		int *piVar12;

		this =  func_0x02600c80(UnityEngine_AndroidJavaClass_TypeInfo,method);
		UnityEngine_AndroidJavaClass.ctor(this,"com.unity3d.player.UnityPlayer");
		__this_00 =  UnityEngine_AndroidJavaObject.GetStatic<object>(this,"currentActivity",  Method_UnityEngine_AndroidJavaObject_GetStatic<AndroidJavaObject>__);
		pMVar5 = Method_System_Array_Empty<object>__;
		lVar9 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
		if (lVar9 == 0) {
			func_0x025e3510(Method_System_Array_Empty<object>__);
			lVar9 = *(long *)(pMVar5 + 0x38);
		}
		lVar9 = *(long *)(lVar9 + 0x10);
		if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
			lVar9 = func_0x025e34b4();
		}
		if (*(int *)(lVar9 + 0xe0) == 0) {
			func_0x02600b6c();
		}
		lVar9 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
		if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
			lVar9 = func_0x025e34b4();
		}
		__this_01 =  UnityEngine_AndroidJavaObject.Call<object>(__this_00,"getIntent", **(undefined8 **)(lVar9 + 0xb8),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
		args = func_0x02600adc(object___TypeInfo,1);
		args[0] = key;
		func_0x026009b8(args.m_Items,key);
		pSVar6 =  UnityEngine_AndroidJavaObject.Call<object>(__this_01,"getStringExtra",args, Method_UnityEngine_AndroidJavaObject_Call<string>__);
		pSVar1 = "";
		if (pSVar6 != null) {
			pSVar1 = pSVar6;
		}
		pUVar10 = __this_01.klass;
		uVar2._0_1_ = (pUVar10._2).rank;
		uVar2._1_1_ = (pUVar10._2).minimumAlignment;
		uVar11 = (ulong)uVar2;
		if (uVar11 != 0) {
			piVar12 = &((pUVar10._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == System_IDisposable_TypeInfo) {
					pVVar7 = &(pUVar10.vtable)._0_Equals + *piVar12;
					goto LAB_028564f8;
				}
				uVar11 = uVar11 - 1;
				piVar12 = piVar12 + 4;
			} while (uVar11 != 0);
		}
		pVVar7 = (VirtualInvokeData *)func_0x025e35b8(__this_01,System_IDisposable_TypeInfo,0);
		LAB_028564f8:
		(*pVVar7.methodPtr)(__this_01,pVVar7.method);
		if (__this_00 != null) {
			pUVar10 = __this_00.klass;
			uVar3._0_1_ = (pUVar10._2).rank;
			uVar3._1_1_ = (pUVar10._2).minimumAlignment;
			uVar11 = (ulong)uVar3;
			if (uVar11 != 0) {
				piVar12 = &((pUVar10._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == System_IDisposable_TypeInfo) {
						pVVar7 = &(pUVar10.vtable)._0_Equals + *piVar12;
						goto LAB_02856568;
					}
					uVar11 = uVar11 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar11 != 0);
			}
			pVVar7 = (VirtualInvokeData *)func_0x025e35b8(__this_00,System_IDisposable_TypeInfo,0);
		LAB_02856568:
			(*pVVar7.methodPtr)(__this_00,pVVar7.method);
		}
		if (this != null) {
			pUVar10 = this.klass;
			uVar4._0_1_ = (pUVar10._2).rank;
			uVar4._1_1_ = (pUVar10._2).minimumAlignment;
			uVar11 = (ulong)uVar4;
			if (uVar11 != 0) {
				piVar12 = &((pUVar10._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == System_IDisposable_TypeInfo) {
						pVVar7 = &(pUVar10.vtable)._0_Equals + *piVar12;
						goto LAB_0285678c;
					}
					uVar11 = uVar11 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar11 != 0);
			}
			pVVar7 = (VirtualInvokeData *)func_0x025e35b8(this,System_IDisposable_TypeInfo,0);
		LAB_0285678c:
			(*pVVar7.methodPtr)(this,pVVar7.method);
		}
		return pSVar1;
	}

	private static void .cctor()
	{
		Wardraft_Loading_LoadingCompositorLayer_StaticFields *pWVar1;

		pWVar1 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo.static_fields;
		pWVar1.LastSubmitFrame = -1;
		pWVar1.Status = "off";
		func_0x026009b8();
		pWVar1 = Wardraft_Loading_LoadingCompositorLayer_TypeInfo.static_fields;
		pWVar1.flipFlag = -1;
		pWVar1.disabledFlag = -1;
		return;
	}
}

