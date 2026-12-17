// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class MusicSelfTest.Tap : MonoBehaviour // TypeDefIndex: 1284
{
	// Fields
	public readonly List<float> data; // 0x20
	public bool on; // 0x28

	// Methods

	private void OnAudioFilterRead(float[] d, int ch)
	{
		bool bVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_float__o *__this_00;
		System_Single_array *pSVar4;
		System_Collections_Generic_List_float__o *obj;
		uint uVar5;
		float item;
		bool abStack_34 [4];

		bVar1 = this.on;
		func_0x02600a90();
		if (bVar1 != false) {
			obj = this.data;
			abStack_34[0] = false;
			System_Threading_Monitor.Enter(obj,abStack_34);
			uVar2 = (uint)d.Length;
			if (0 < (int)uVar2) {
				uVar5 = 0;
				do {
					pMVar3 = Method_System_Collections_Generic_List<float>_Add__;
					__this_00 = this.data;
					item = d[(int)uVar5];
					pSVar4 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					uVar2 = __this_00._size;
					if (uVar2 < (uint)pSVar4.Length) {
						__this_00._size = uVar2 + 1;
						pSVar4[(int)uVar2] = item;
					}
					else {
						System_Collections_Generic_List<float>.AddWithResize(__this_00,item, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
					}
					uVar2 = (uint)d.Length;
					uVar5 = uVar5 + ch;
				} while ((int)uVar5 < (int)uVar2);
			}
			if (abStack_34[0] != false) {
				System_Threading_Monitor.Exit(obj);
			}
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_float__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo,method);
		System_Collections_Generic_List<float>.ctor(__this_00,96000, Method_System_Collections_Generic_List<float>__ctor__);
		this.data = __this_00;
		func_0x026009b8(&this.data,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MusicSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1285
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MusicSelfTest <>4__this; // 0x20
	private float <until>5__2; // 0x28
	private AudioSource <src>5__3; // 0x30
	private LobbyMusicSettings <s>5__4; // 0x38
	private float <music>5__5; // 0x40
	private float <t0>5__6; // 0x44
	private bool <wasOn>5__7; // 0x48
	private MusicSelfTest.Tap <tap>5__8; // 0x50
	private int <lastPos>5__9; // 0x58
	private bool <wrapped>5__10; // 0x5C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		Wardraft_Audio_LobbyMusicSettings_o *pWVar6;
		System_Collections_Generic_List_float__o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_AudioClip_o *pUVar7;
		UnityEngine_WaitForSecondsRealtime_o *__this_02;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		Il2CppObject *pIVar10;
		Il2CppObject *pIVar11;
		System_Text_StringBuilder_o *pSVar12;
		System_String_o *str0;
		System_String_o *pSVar13;
		MethodInfo *in_x3;
		MethodInfo *pMVar14;
		System_Single_array *pSVar15;
		Wardraft_Audio_LobbyMusic_StaticFields *pWVar16;
		Wardraft_Dev_MusicSelfTest_o *__this_03;
		int *piVar17;
		Wardraft_Audio_LobbyMusic_o *x;
		UnityEngine_AudioSource_o **ppUVar18;
		Wardraft_Dev_MusicSelfTest_Tap_o *pWVar19;
		UnityEngine_AudioSource_o *pUVar20;
		Wardraft_Audio_LobbyMusicSettings_o **ppWVar21;
		System_Collections_Generic_List_float__o *pSVar22;
		UnityEngine_Object_o *pUVar23;
		System_Collections_Generic_List_float__o *pSVar24;
		int iVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		undefined1 auVar29 [16];
		float fStack_bc;
		int iStack_b8;
		uint uStack_b4;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;
		float fStack_94;
		undefined1 auStack_90 [16];
		Il2CppObject *pIStack_80;
		float fStack_68;
		bool abStack_64 [4];

		auVar29._8_8_ = method;
		auVar29._0_8_ = this;
		abStack_64[0] = false;
		auStack_90._0_8_ = 0x0;
		auStack_90._8_4_ = 0;
		auStack_90._12_4_ = 0;
		pIStack_80 = 0x0;
		if (8 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_MusicSelfTest._Running_k__BackingField = true;
			if (__this_03 == null) goto code_r0x02a70b98;
			__this_03.fails = 0;
			pSVar12 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar12,"=== Lobby music self-test (polish_1121) ===\n");
			__this_03.r = pSVar12;
			func_0x026009b8(&__this_03.r,pSVar12);
			fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar26 + 60.0;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			goto code_r0x02a6f88c;
		case 3:
			this.__1__state = -1;
			goto code_r0x02a6ff5c;
		case 4:
			this.__1__state = -1;
			goto code_r0x02a700b0;
		case 5:
			this.__1__state = -1;
			goto code_r0x02a701f8;
		case 6:
			this.__1__state = -1;
			goto code_r0x02a702b0;
		case 7:
			pWVar19 = this._tap_5__8;
			this.__1__state = -1;
			if (pWVar19 == null) goto code_r0x02a70b98;
			func_0x02600a90(auVar29._0_8_,auVar29._8_8_);
			pWVar19.on = true;
			SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
			if (this._src_5__3 == null) goto code_r0x02a70b98;
			iVar4 = FUN_0542fbfc(this._src_5__3,0);
			this._lastPos_5__9 = iVar4;
			this._wrapped_5__10 = false;
			fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
			this._t0_5__6 = fVar26;
			goto code_r0x02a6fb38;
		case 8:
			this.__1__state = -1;
			SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
			if (this._src_5__3 == null) goto code_r0x02a70b98;
			iVar4 = FUN_0542fbfc(this._src_5__3,0);
			if (iVar4 < this._lastPos_5__9) {
				this._wrapped_5__10 = true;
			}
			this._lastPos_5__9 = iVar4;
		code_r0x02a6fb38:
			fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar26 - this._t0_5__6 < 0.9) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 8;
				goto code_r0x02a7044c;
			}
			pWVar19 = this._tap_5__8;
			SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
			if (pWVar19 == null) goto code_r0x02a70b98;
			func_0x02600a90();
			pWVar19.on = false;
			SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
			if (this._tap_5__8 == null) goto code_r0x02a70b98;
			pSVar22 = this._tap_5__8.data;
			abStack_64[0] = false;
			System_Threading_Monitor.Enter(pSVar22,abStack_64);
			pSVar24 = this._tap_5__8.data;
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
			FUN_03694048(__this_00,pSVar24,Method_System_Collections_Generic_List<float>__ctor__);
			if (abStack_64[0] != false) {
				System_Threading_Monitor.Exit(pSVar22);
			}
			pWVar19 = this._tap_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pWVar19);
			SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
			if (__this_00 == null) goto code_r0x02a70b98;
			iVar4 = __this_00._size;
			if (iVar4 < 1000) {
				SStack_b0._list._0_2_ = SUB42(iVar4,0);
				SStack_b0._list._2_2_ = (undefined2)((uint)iVar4 >> 0x10);
				pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_b0);
				pSVar9 = System_String.Format("C seam: too little audio captured ({0} samples)",pIVar8);
				SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
				if (__this_03 == null) goto code_r0x02a70b98;
				bVar2 = false;
			}
			else {
				pSVar22 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
				System_Collections_Generic_List<float>.ctor(pSVar22,iVar4, Method_System_Collections_Generic_List<float>__ctor__);
				if (1 < __this_00._size) {
					iVar4 = 1;
					do {
						fVar26 = System_Collections_Generic_List<float>.get_Item(__this_00,iVar4,  Method_System_Collections_Generic_List<float>_get_Item__);
						fVar27 = System_Collections_Generic_List<float>.get_Item(__this_00,iVar4 + -1,  Method_System_Collections_Generic_List<float>_get_Item__);
						pMVar14 = Method_System_Collections_Generic_List<float>_Add__;
						SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
						if (pSVar22 == null) goto code_r0x02a70b98;
						pSVar15 = pSVar22._items;
						pSVar22._version = pSVar22._version + 1;
						SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
						if (pSVar15 == null) goto code_r0x02a70b98;
						uVar1 = pSVar22._size;
						if (uVar1 < (uint)pSVar15.Length) {
							pSVar22._size = uVar1 + 1;
							pSVar15[(int)uVar1] = ABS(fVar26 - fVar27);
						}
						else {
							System_Collections_Generic_List<float>.AddWithResize(pSVar22,ABS(fVar26 - fVar27), *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
						}
						iVar4 = iVar4 + 1;
					} while (iVar4 < __this_00._size);
				}
				pSVar24 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
				FUN_03694048(pSVar24,pSVar22,Method_System_Collections_Generic_List<float>__ctor__);
				SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
				if (pSVar24 == null) goto code_r0x02a70b98;
				System_Collections_Generic_List<float>.Sort(pSVar24,Method_System_Collections_Generic_List<float>_Sort__);
				fVar26 = (float)pSVar24._size * 0.999;
				iVar4 = -0x80000000;
				if (fVar26 != INFINITY) {
					iVar4 = (int)fVar26;
				}
				fVar26 = System_Collections_Generic_List<float>.get_Item(pSVar24,iVar4,  Method_System_Collections_Generic_List<float>_get_Item__);
				fVar27 = System_Collections_Generic_List<float>.get_Item(pSVar24,pSVar24._size + -1,  Method_System_Collections_Generic_List<float>_get_Item__);
				System_Collections_Generic_List<float>.GetEnumerator(&SStack_b0,__this_00, Method_System_Collections_Generic_List<float>_GetEnumerator__);
				auStack_90._0_8_ = CONCAT44(SStack_b0._list._4_4_,CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_));
				auStack_90._8_4_ = SStack_b0._index;
				auStack_90._12_4_ = SStack_b0._version;
				pIStack_80 = SStack_b0._current;
				iVar25 = 0;
				iVar4 = 0;
				while (iVar5 = iVar4, bVar2 = System_Collections_Generic_List_Enumerator<float>.MoveNext(auStack_90,  Method_System_Collections_Generic_List_Enumerator<float>_MoveNext__), bVar2) {
					iVar4 = 0;
					if ((ABS(pIStack_80._0_4_) < 1e-06) && (iVar4 = iVar5 + 1, iVar25 <= iVar4)) {
						iVar25 = iVar5 + 1;
					}
				}
				System_Collections_Generic_List_Enumerator<float>.Dispose(auStack_90,  Method_System_Collections_Generic_List_Enumerator<float>_Dispose__);
				iVar4 = UnityEngine_AudioSettings.get_outputSampleRate();
				bVar2 = this._wrapped_5__10;
				SStack_b0._list._0_2_ = SUB42(this._lastPos_5__9,0);
				SStack_b0._list._2_2_ = (undefined2)((uint)this._lastPos_5__9 >> 0x10);
				pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_b0);
				pSVar9 = System_String.Format("C the play position wrapped at the end of the loop ({0} samples after)",pIVar8);
				SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
				if (__this_03 == null) goto code_r0x02a70b98;
				Wardraft_Dev_MusicSelfTest.Check(__this_03,bVar2 != false,pSVar9,in_x3);
				fStack_68 = fVar27;
				pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_68);
				fStack_94 = fVar26;
				pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_94);
				uStack_b4 = __this_00._size;
				pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_b4);
				pSVar9 = System_String.Format("C no click at the seam: biggest step {0:F4} vs the music's 99.9th pct step {1:F4} ({2} samples captured)",pIVar8,pIVar10,pIVar11);
				Wardraft_Dev_MusicSelfTest.Check(__this_03,fVar27 <= fVar26 * 3.0 + 0.0001,pSVar9,pIVar11);
				iStack_b8 = iVar25;
				pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_b8);
				fStack_bc = ((float)iVar25 * 1000.0) / (float)iVar4;
				pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_bc);
				in_x3 = 0x0;
				pSVar9 = System_String.Format("C no gap: longest silent run {0} samples ({1:F2} ms)",pIVar8,pIVar10);
				bVar2 = (float)iVar25 < (float)iVar4 * 0.002;
			}
			Wardraft_Dev_MusicSelfTest.Check(__this_03,bVar2,pSVar9,in_x3);
			pWVar16 = Wardraft_Audio_LobbyMusic_TypeInfo.static_fields;
			(pWVar16.TestWant).hasValue = false;
			(pWVar16.TestWant).value = false;
			goto code_r0x02a70634;
		}
		x = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
		code_r0x02a6f9e8:
			fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar26 < this._until_5__2) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
		else {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (!bVar2) goto code_r0x02a6f9e8;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Loading_LoadingScreen.get_Active();
			if (bVar2) goto code_r0x02a6f9e8;
		}
		pUVar20 = Wardraft_Audio_LobbyMusic.get_Source();
		ppUVar18 = &this._src_5__3;
		*ppUVar18 = pUVar20;
		func_0x026009b8(ppUVar18,pUVar20);
		pWVar6 = Wardraft_Audio_LobbyMusicSettings.Get();
		ppWVar21 = &this._s_5__4;
		*ppWVar21 = pWVar6;
		func_0x026009b8(ppWVar21,pWVar6);
		pUVar23 = *ppUVar18;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar23,null);
		if (!bVar2) {
			pWVar6 = *ppWVar21;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar6,null);
			if (!bVar2) {
				SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
				if (*ppWVar21 == null) goto code_r0x02a70b98;
				pUVar7 = (*ppWVar21).clip;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar7,null);
				if (!bVar2) {
					SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
					if ((*ppWVar21 == null) || (pUVar7 = (*ppWVar21).clip, SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_), pUVar7 == null)) goto code_r0x02a70b98;
					fVar26 = UnityEngine_AudioClip.get_length(pUVar7);
					SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
					if ((*ppWVar21 == null) || (pUVar7 = (*ppWVar21).clip, SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_), pUVar7 == null)) goto code_r0x02a70b98;
					fVar27 = UnityEngine_AudioClip.get_length(pUVar7);
					SStack_b0._list._0_2_ = SUB42(fVar27,0);
					SStack_b0._list._2_2_ = (undefined2)((uint)fVar27 >> 0x10);
					pIVar8 = func_0x02600b74(float_TypeInfo,&SStack_b0);
					pSVar9 = System_String.Format("A clip length {0:F2} s (the 113.7 s loop)",pIVar8);
					if (__this_03 == null) goto code_r0x02a70b98;
					Wardraft_Dev_MusicSelfTest.Check(__this_03,ABS(fVar26 + -113.68) < 0.1,pSVar9,in_x3);
					if (*ppUVar18 == null) goto code_r0x02a70b98;
					bVar2 = UnityEngine_AudioSource.get_loop(*ppUVar18);
					if (bVar2) {
						if (*ppUVar18 == null) goto code_r0x02a70b98;
						fVar26 = UnityEngine_AudioSource.get_spatialBlend(*ppUVar18);
						if (fVar26 != 0.0) goto code_r0x02a70968;
						if (*ppUVar18 == null) goto code_r0x02a70b98;
						fVar26 = UnityEngine_AudioSource.get_dopplerLevel(*ppUVar18);
						bVar2 = fVar26 == 0.0;
					}
					else {
		code_r0x02a70968:
						bVar2 = false;
					}
					if (*ppUVar18 != null) {
						bVar3 = UnityEngine_AudioSource.get_loop(*ppUVar18);
						fStack_94 = (float)CONCAT31(fStack_94._1_3_,bVar3);
						pIVar8 = func_0x02600b74(bool_TypeInfo,&fStack_94);
						if (*ppUVar18 == null) goto code_r0x02a70b98;
						fVar26 = UnityEngine_AudioSource.get_spatialBlend(*ppUVar18);
						SStack_b0._list._0_2_ = SUB42(fVar26,0);
						SStack_b0._list._2_2_ = (undefined2)((uint)fVar26 >> 0x10);
						pIVar10 = func_0x02600b74(float_TypeInfo,&SStack_b0);
						if (*ppUVar18 == null) goto code_r0x02a70b98;
						fStack_68 = UnityEngine_AudioSource.get_dopplerLevel(*ppUVar18);
						pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_68);
						pSVar9 = System_String.Format("A 2D + looping (loop {0}, spatial {1}, doppler {2})",pIVar8,pIVar10,pIVar11);
						Wardraft_Dev_MusicSelfTest.Check(__this_03,bVar2,pSVar9,pIVar11);
						if (*ppUVar18 == null) goto code_r0x02a70b98;
						pUVar23 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(*ppUVar18);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar23,null);
						if (bVar2) {
							if (*ppUVar18 == null) goto code_r0x02a70b98;
							pUVar23 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(*ppUVar18);
							if (pUVar23 == null) goto code_r0x02a70b98;
							pSVar9 = UnityEngine_Object.get_name(pUVar23);
							bVar2 = System_String.op_Equality(pSVar9,"Master");
						}
						else {
							bVar2 = false;
						}
						if (*ppUVar18 == null) goto code_r0x02a70b98;
						pUVar23 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(*ppUVar18);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar23,null);
						pSVar9 = "A routed to the mixer group '";
						pSVar13 = "none";
						if (bVar3) {
							if (*ppUVar18 == null) goto code_r0x02a70b98;
							pUVar23 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(*ppUVar18);
							if (pUVar23 == null) goto code_r0x02a70b98;
							pSVar13 = UnityEngine_Object.get_name(pUVar23);
						}
						pMVar14 = 0x0;
						pSVar9 = System_String.Concat(pSVar9,pSVar13,"' (the MASTER slider applies; never Guns / UI / Voice)");
						Wardraft_Dev_MusicSelfTest.Check(__this_03,bVar2,pSVar9,pMVar14);
						SStack_b0._list._0_1_ = false;
						SStack_b0._list._1_1_ = false;
						System_Nullable<bool>.ctor(&SStack_b0,true, Method_System_Nullable<bool>__ctor__);
						Wardraft_Audio_LobbyMusic.TestWant = SStack_b0._list._0_2_;
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar26 = Wardraft_CargoPlane_TabletSettings.get_Music();
						this._music_5__5 = fVar26;
						fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
						this._t0_5__6 = fVar26;
		code_r0x02a6f88c:
						fVar26 = Wardraft_Audio_LobbyMusic.get_Gain();
						if (fVar26 < 0.999) {
							fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
							SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
							if (this._s_5__4 == null) goto code_r0x02a70b98;
							if (fVar26 - this._t0_5__6 < this._s_5__4.fadeInSeconds + 2.0) {
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar4 = 2;
								goto code_r0x02a7044c;
							}
						}
						SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
						if (this._src_5__3 == null) goto code_r0x02a70b98;
						bVar2 = UnityEngine_AudioSource.get_isPlaying(this._src_5__3);
						if (bVar2) {
							SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
							if (this._src_5__3 == null) goto code_r0x02a70b98;
							fVar26 = UnityEngine_AudioSource.get_volume(this._src_5__3);
							SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
							if (this._s_5__4 == null) goto code_r0x02a70b98;
							bVar2 = ABS(fVar26 - this._s_5__4.baseVolume * this._music_5__5) < 0.01;
						}
						else {
							bVar2 = false;
						}
						SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
						if (this._src_5__3 == null) goto code_r0x02a70b98;
						fVar26 = UnityEngine_AudioSource.get_volume(this._src_5__3);
						SStack_b0._list._0_2_ = SUB42(fVar26,0);
						SStack_b0._list._2_2_ = (undefined2)((uint)fVar26 >> 0x10);
						pIVar8 = func_0x02600b74(float_TypeInfo,&SStack_b0);
						SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
						if (this._s_5__4 == null) goto code_r0x02a70b98;
						fStack_68 = this._s_5__4.baseVolume;
						pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_68);
						fStack_94 = this._music_5__5 * 100.0;
						pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_94);
						pSVar9 = System_String.Format("B plays in the plane: volume {0:F3} = base {1:F2} x MUSIC {2:F0} % (quiet bed)",pIVar8,pIVar10,pIVar11);
						SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
						if (__this_03 == null) goto code_r0x02a70b98;
						Wardraft_Dev_MusicSelfTest.Check(__this_03,bVar2,pSVar9,pIVar11);
						uStack_b4 = uStack_b4 & 0xffff0000;
						System_Nullable<bool>.ctor(&uStack_b4,false, Method_System_Nullable<bool>__ctor__);
						Wardraft_Audio_LobbyMusic.TestWant = uStack_b4._0_2_;
						fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
						this._t0_5__6 = fVar26;
		code_r0x02a6ff5c:
						SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
						if (this._src_5__3 == null) goto code_r0x02a70b98;
						bVar2 = UnityEngine_AudioSource.get_isPlaying(this._src_5__3);
						if (bVar2) {
							fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
							SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
							if (this._s_5__4 == null) goto code_r0x02a70b98;
							if (fVar26 - this._t0_5__6 < this._s_5__4.fadeOutSeconds + 2.0) {
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar4 = 3;
								goto code_r0x02a7044c;
							}
						}
						fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
						SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
						if (this._src_5__3 == null) goto code_r0x02a70b98;
						fVar27 = this._t0_5__6;
						bVar2 = UnityEngine_AudioSource.get_isPlaying(this._src_5__3);
						if (bVar2) {
							bVar2 = false;
						}
						else {
							SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
							if (this._src_5__3 == null) goto code_r0x02a70b98;
							fVar28 = UnityEngine_AudioSource.get_volume(this._src_5__3);
							bVar2 = fVar28 < 0.001;
						}
						SStack_b0._list._0_4_ = fVar26 - fVar27;
						pIVar8 = func_0x02600b74(float_TypeInfo,&SStack_b0);
						if (this._s_5__4 == null) goto code_r0x02a70b98;
						fStack_68 = this._s_5__4.fadeOutSeconds;
						pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_68);
						in_x3 = 0x0;
						pSVar9 = System_String.Format("B deploy (a trip / jump): faded out in {0:F2} s (fade {1:F1} s), paused (no decoding)",pIVar8,pIVar10);
						if (__this_03 == null) goto code_r0x02a70b98;
						Wardraft_Dev_MusicSelfTest.Check(__this_03,bVar2,pSVar9,in_x3);
						fStack_94 = (float)((uint)fStack_94 & 0xffff0000);
						System_Nullable<bool>.ctor(&fStack_94,true, Method_System_Nullable<bool>__ctor__);
						Wardraft_Audio_LobbyMusic.TestWant = fStack_94._0_2_;
						fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
						this._t0_5__6 = fVar26;
		code_r0x02a700b0:
						fVar26 = Wardraft_Audio_LobbyMusic.get_Gain();
						if (fVar26 < 0.999) {
							fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
							if (this._s_5__4 == null) goto code_r0x02a70b98;
							if (fVar26 - this._t0_5__6 < this._s_5__4.fadeInSeconds + 2.0) {
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar4 = 4;
								goto code_r0x02a7044c;
							}
						}
						if (this._src_5__3 == null) goto code_r0x02a70b98;
						bVar2 = UnityEngine_AudioSource.get_isPlaying(this._src_5__3);
						if (bVar2) {
							if (this._src_5__3 == null) goto code_r0x02a70b98;
							fVar26 = UnityEngine_AudioSource.get_volume(this._src_5__3);
							if (this._s_5__4 == null) goto code_r0x02a70b98;
							bVar2 = this._s_5__4.baseVolume * this._music_5__5 * 0.99 < fVar26;
						}
						else {
							bVar2 = false;
						}
						fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
						SStack_b0._list._0_4_ = fVar26 - this._t0_5__6;
						pIVar8 = func_0x02600b74(float_TypeInfo,&SStack_b0);
						pSVar9 = System_String.Format("B back in the plane: faded in in {0:F2} s",pIVar8);
						if (__this_03 == null) goto code_r0x02a70b98;
						Wardraft_Dev_MusicSelfTest.Check(__this_03,bVar2,pSVar9,in_x3);
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
						this._wasOn_5__7 = bVar2;
						Wardraft_CargoPlane_TabletSettings.set_MusicOn(false);
						fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
						this._t0_5__6 = fVar26;
		code_r0x02a701f8:
						if (this._src_5__3 == null) goto code_r0x02a70b98;
						bVar2 = UnityEngine_AudioSource.get_isPlaying(this._src_5__3);
						if (bVar2) {
							fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
							if (this._s_5__4 == null) goto code_r0x02a70b98;
							if (fVar26 - this._t0_5__6 < this._s_5__4.fadeOutSeconds + 2.0) {
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar4 = 5;
								goto code_r0x02a7044c;
							}
						}
						if (this._src_5__3 == null) goto code_r0x02a70b98;
						bVar2 = UnityEngine_AudioSource.get_isPlaying(this._src_5__3);
						if (__this_03 == null) goto code_r0x02a70b98;
						Wardraft_Dev_MusicSelfTest.Check(__this_03,(bool)(~bVar2 & 1),"B MUSIC: OFF on the tablet = silent",in_x3);
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_TabletSettings.set_MusicOn(true);
						fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
						this._t0_5__6 = fVar26;
		code_r0x02a702b0:
						fVar26 = Wardraft_Audio_LobbyMusic.get_Gain();
						if (fVar26 < 0.999) {
							fVar26 = UnityEngine_Time.get_realtimeSinceStartup();
							if (this._s_5__4 == null) goto code_r0x02a70b98;
							if (fVar26 - this._t0_5__6 < this._s_5__4.fadeInSeconds + 2.0) {
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar4 = 6;
								goto code_r0x02a7044c;
							}
						}
						if (this._src_5__3 != null) {
							bVar2 = UnityEngine_AudioSource.get_isPlaying(this._src_5__3);
							if (__this_03 != null) {
								Wardraft_Dev_MusicSelfTest.Check(__this_03,bVar2,"B MUSIC: ON again = playing",in_x3);
								bVar2 = this._wasOn_5__7;
								if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_CargoPlane_TabletSettings.set_MusicOn(bVar2 != false);
								if (this._src_5__3 != null) {
									__this_01 = UnityEngine_Component.get_gameObject(this._src_5__3);
									if (__this_01 != null) {
										pWVar19 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<MusicSelfTest_Tap>__);
										this._tap_5__8 = pWVar19;
										func_0x026009b8(&this._tap_5__8,pWVar19);
										if ((this._s_5__4 != null) && (pUVar7 = this._s_5__4.clip, pUVar7 != null)) {
											iVar4 = UnityEngine_AudioClip.get_samples(pUVar7);
											if ((this._s_5__4 != null) && (pUVar7 = this._s_5__4.clip, pUVar7 != null)) {
												pUVar20 = this._src_5__3;
												iVar5 = UnityEngine_AudioClip.get_frequency(pUVar7);
												iVar25 = -0x80000000;
												if ((float)iVar5 * 0.4 != INFINITY) {
													iVar25 = (int)((float)iVar5 * 0.4);
												}
												if (pUVar20 != null) {
													FUN_0542fc38(pUVar20,iVar4 - iVar25 & (iVar4 - iVar25 >> 0x1f ^ 0xffffffffU),0);
													__this_02 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
													UnityEngine_WaitForSecondsRealtime.ctor(__this_02,0.05);
													this.__2__current = __this_02;
													func_0x026009b8(&this.__2__current,__this_02);
													iVar4 = 7;
		code_r0x02a7044c:
													this.__1__state = iVar4;
													return true;
												}
											}
										}
									}
								}
							}
						}
					}
					goto code_r0x02a70b98;
				}
			}
		}
		SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
		if (__this_03 != null) {
			Wardraft_Dev_MusicSelfTest.Check(__this_03,false,"no LobbyMusic / clip",in_x3);
		code_r0x02a70634:
			pSVar12 = __this_03.r;
			SStack_b0._list._0_4_ = (float)CONCAT22(SStack_b0._list._2_2_,SStack_b0._list._0_2_);
			if (pSVar12 != null) {
				str0 =  (*(pSVar12.klass.vtable)._3_ToString.methodPtr) (pSVar12,(pSVar12.klass.vtable)._3_ToString.method);
				pSVar9 = "=== ";
				piVar17 = &__this_03.fails;
				pSVar13 = "PASS";
				if (*piVar17 != 0) {
					pSVar13 = System_Int32.ToString((int)piVar17);
					pSVar13 = System_String.Concat(pSVar13," FAIL");
				}
				pSVar9 = System_String.Concat(str0,pSVar9,pSVar13," ===\n");
				if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MusicSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_MusicSelfTest._LastReport_k__BackingField = pSVar9;
				func_0x026009b8(Wardraft_Dev_MusicSelfTest_TypeInfo.static_fields,pSVar9);
				iVar4 = *piVar17;
				if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_MusicSelfTest._Failures_k__BackingField = iVar4;
				System_IO_Directory.CreateDirectory("Logs");
				if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_IO_File.WriteAllText("Logs/music_selftest.txt", Wardraft_Dev_MusicSelfTest._LastReport_k__BackingField);
				if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = Wardraft_Dev_MusicSelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar9);
				if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_MusicSelfTest._Running_k__BackingField = false;
				return false;
			}
		}
		code_r0x02a70b98:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MusicSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class MusicSelfTest : MonoBehaviour // TypeDefIndex: 1286
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MusicSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MusicSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MusicSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MusicSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_MusicSelfTest_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MusicSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MusicSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MusicSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MusicSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MusicSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MusicSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.r;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_MusicSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_MusicSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_MusicSelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	[IteratorStateMachine(typeof(MusicSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MusicSelfTest_<Test>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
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
		Wardraft_Dev_MusicSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_MusicSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_MusicSelfTest_TypeInfo.static_fields;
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

