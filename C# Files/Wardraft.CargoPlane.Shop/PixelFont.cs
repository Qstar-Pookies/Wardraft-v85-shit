// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class PixelFont.Canvas // TypeDefIndex: 393
{
	// Fields
	public readonly int w; // 0x10
	public readonly int h; // 0x14
	private readonly Color32[] px; // 0x18

	// Methods

	public void .ctor(int w, int h, Color32 bg)
	{
		uint uVar1;
		UnityEngine_Color32_array *pUVar2;
		ulong uVar3;
		UnityEngine_Color32_array **ppUVar4;

		System_Object.ctor(this);
		this.w = w;
		this.h = h;
		pUVar2 = func_0x02600adc(UnityEngine_Color32___TypeInfo,h * w);
		ppUVar4 = &this.px;
		*ppUVar4 = pUVar2;
		func_0x026009b8(ppUVar4,pUVar2);
		pUVar2 = *ppUVar4;
		if (pUVar2 != null) {
			uVar3 = 0;
			do {
				uVar1 = (uint)pUVar2.Length;
				if ((long)(int)uVar1 <= (long)uVar3) {
					return;
				}
				(&pUVar2[0].rgba)[uVar3] = bg.rgba;
				pUVar2 = *ppUVar4;
				uVar3 = uVar3 + 1;
			} while (pUVar2 != null);
		}
		ThrowNullReferenceException();
	}

	public void Fill(int x, int y, int fw, int fh, Color32 c)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		uint uVar4;
		int iVar5;
		uint uVar6;
		int iVar7;
		int iVar8;
		uint uVar9;
		UnityEngine_Color32_array *pUVar10;

		iVar8 = this.h;
		iVar1 = fh + y;
		uVar3 = y & (y >> 0x1f ^ 0xffffffffU);
		iVar2 = iVar8;
		if (iVar1 <= iVar8) {
			iVar2 = iVar1;
		}
		if ((int)uVar3 < iVar2) {
			iVar7 = this.w;
			uVar4 = x & (x >> 0x1f ^ 0xffffffffU);
			iVar2 = fw + x;
			do {
				iVar5 = iVar7;
				if (iVar2 <= iVar7) {
					iVar5 = iVar2;
				}
				uVar9 = uVar4;
				if ((int)uVar4 < iVar5) {
					do {
						pUVar10 = this.px;
						uVar6 = uVar9 + uVar3 * iVar7;
						(&pUVar10[0].rgba)[(int)uVar6] = c.rgba;
						iVar7 = this.w;
						uVar9 = uVar9 + 1;
						iVar8 = iVar7;
						if (iVar2 <= iVar7) {
							iVar8 = iVar2;
						}
					} while ((int)uVar9 < iVar8);
					iVar8 = this.h;
				}
				uVar3 = uVar3 + 1;
				iVar5 = iVar8;
				if (iVar1 <= iVar8) {
					iVar5 = iVar1;
				}
			} while ((int)uVar3 < iVar5);
		}
		return;
	}

	public void Frame(int x, int y, int fw, int fh, int t, Color32 c)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		uint uVar4;
		int iVar5;
		uint uVar6;
		UnityEngine_Color32_o method_00;
		int iVar7;
		int iVar8;
		uint uVar9;
		UnityEngine_Color32_array *pUVar10;
		UnityEngine_Color32_o c_00;

		c_00 = (UnityEngine_Color32_o)((ulong)c & 0xffffffff);
		method_00 = c;
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.Fill(this,x,y,fw,t,c_00,c);
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.Fill(this,x,(fh + y) - t,fw,t,c_00,method_00);
		Wardraft_CargoPlane_Shop_PixelFont_Canvas.Fill(this,x,y,t,fh,c_00,method_00);
		uVar9 = (fw + x) - t;
		iVar8 = this.h;
		iVar1 = fh + y;
		uVar3 = y & (y >> 0x1f ^ 0xffffffffU);
		iVar2 = iVar8;
		if (iVar1 <= iVar8) {
			iVar2 = iVar1;
		}
		if ((int)uVar3 < iVar2) {
			iVar7 = this.w;
			uVar4 = uVar9 & ((int)uVar9 >> 0x1f ^ 0xffffffffU);
			iVar2 = t + uVar9;
			do {
				iVar5 = iVar7;
				if (iVar2 <= iVar7) {
					iVar5 = iVar2;
				}
				uVar9 = uVar4;
				if ((int)uVar4 < iVar5) {
					do {
						pUVar10 = this.px;
						uVar6 = uVar9 + uVar3 * iVar7;
						(&pUVar10[0].rgba)[(int)uVar6] = c.rgba;
						iVar7 = this.w;
						uVar9 = uVar9 + 1;
						iVar8 = iVar7;
						if (iVar2 <= iVar7) {
							iVar8 = iVar2;
						}
					} while ((int)uVar9 < iVar8);
					iVar8 = this.h;
				}
				uVar3 = uVar3 + 1;
				iVar5 = iVar8;
				if (iVar1 <= iVar8) {
					iVar5 = iVar1;
				}
			} while ((int)uVar3 < iVar5);
		}
		return;
	}

	public void Text(int x, int yTop, string s, int scale, Color32 c)
	{
		bool bVar1;
		ushort uVar2;
		Wardraft_CargoPlane_Shop_PixelFont_c *method_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		int index;
		System_String_array *pSStack_68;

		pSStack_68 = 0x0;
		method_00 = Wardraft_CargoPlane_Shop_PixelFont_TypeInfo;
		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_CargoPlane_Shop_PixelFont.Init(method_00);
		if (s != null) {
			if (0 < s._stringLength) {
				index = 0;
				do {
					uVar2 = System_String.get_Chars(s,index);
					if ((char_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(char_TypeInfo);
					}
					uVar2 = System_Char.ToUpperInvariant(uVar2);
					if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Shop_PixelFont_TypeInfo);
					}
					__this_00 =  Wardraft_CargoPlane_Shop_PixelFont.glyphs;
					if (__this_00 == null) goto LAB_02739968;
					bVar1 = System_Collections_Generic_Dictionary<char,_object>.TryGetValue(__this_00,uVar2,(Il2CppObject **)&pSStack_68,  Method_System_Collections_Generic_Dictionary<char,_string[]>_TryGetValue__);
					if (bVar1) {
						Wardraft_CargoPlane_Shop_PixelFont_Canvas.Glyph(this,x,yTop,pSStack_68,scale,(UnityEngine_Color32_o)((ulong)c & 0xffffffff), method);
					}
					index = index + 1;
					x = x + scale * 6;
				} while (index < s._stringLength);
			}
			return;
		}
		LAB_02739968:
		ThrowNullReferenceException();
	}

	public void TextCentered(int cxMid, int yTop, string s, int scale, Color32 c)
	{
		int iVar1;
		bool bVar2;
		ushort uVar3;
		Wardraft_CargoPlane_Shop_PixelFont_c *method_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		int iVar4;
		System_String_array *pSStack_68;

		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = (s._stringLength * 6 + -1) * scale;
		if (iVar4 < 0) {
			iVar4 = iVar4 + 1;
		}
		iVar1 = 0;
		if (s._stringLength != 0) {
			iVar1 = -(iVar4 >> 1);
		}
		iVar1 = iVar1 + cxMid;
		pSStack_68 = 0x0;
		method_00 = Wardraft_CargoPlane_Shop_PixelFont_TypeInfo;
		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_CargoPlane_Shop_PixelFont.Init(method_00);
		if (s != null) {
			if (0 < s._stringLength) {
				iVar4 = 0;
				do {
					uVar3 = System_String.get_Chars(s,iVar4);
					if ((char_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(char_TypeInfo);
					}
					uVar3 = System_Char.ToUpperInvariant(uVar3);
					if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Shop_PixelFont_TypeInfo);
					}
					__this_00 =  Wardraft_CargoPlane_Shop_PixelFont.glyphs;
					if (__this_00 == null) goto LAB_02739968;
					bVar2 = System_Collections_Generic_Dictionary<char,_object>.TryGetValue(__this_00,uVar3,(Il2CppObject **)&pSStack_68,  Method_System_Collections_Generic_Dictionary<char,_string[]>_TryGetValue__);
					if (bVar2) {
						Wardraft_CargoPlane_Shop_PixelFont_Canvas.Glyph(this,iVar1,yTop,pSStack_68,scale, (UnityEngine_Color32_o)((ulong)c & 0xffffffff),method);
					}
					iVar4 = iVar4 + 1;
					iVar1 = iVar1 + scale * 6;
				} while (iVar4 < s._stringLength);
			}
			return;
		}
		LAB_02739968:
		ThrowNullReferenceException();
	}

	public void Icon(int x, int yTop, bool waves, int scale, Color32 c)
	{
		ushort uVar1;
		System_String_o *__this_00;
		long lVar2;
		undefined8 uVar3;
		int index;
		int x_00;
		uint uVar4;

		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lVar2 = 0x10;
		if (!waves) {
			lVar2 = 8;
		}
		lVar2 = *(long *)((long)&Wardraft_CargoPlane_Shop_PixelFont.glyphs + lVar2);
		if (lVar2 == 0) {
		LAB_0273e4ec:
			ThrowNullReferenceException();
		}
		uVar3 = *(undefined8 *)(lVar2 + 0x18);
		if (0 < (int)uVar3) {
			uVar4 = 0;
			do {
				if ((uint)uVar3 <= uVar4) {
		LAB_0273e4f0:
					ThrowIndexOutOfRangeException();
				}
				index = 0;
				x_00 = x;
				while( true ) {
					__this_00 = *(System_String_o **)(lVar2 + (long)(int)uVar4 * 8 + 0x20);
					if (__this_00 == null) goto LAB_0273e4ec;
					if (__this_00._stringLength <= index) break;
					uVar1 = System_String.get_Chars(__this_00,index);
					if (uVar1 == 0x23) {
						Wardraft_CargoPlane_Shop_PixelFont_Canvas.Fill(this,x_00,yTop + ~uVar4 * scale,scale,scale, (UnityEngine_Color32_o)((ulong)c & 0xffffffff),method);
					}
					uVar3 = *(undefined8 *)(lVar2 + 0x18);
					index = index + 1;
					x_00 = x_00 + scale;
					if ((uint)uVar3 <= uVar4) goto LAB_0273e4f0;
				}
				uVar4 = uVar4 + 1;
			} while ((int)uVar4 < (int)uVar3);
		}
		return;
	}

	private void Glyph(int x, int yTop, string[] rows, int scale, Color32 c)
	{
		int x_00;
		ushort uVar1;
		System_String_o *__this_00;
		ulonglong uVar2;
		int index;
		uint uVar3;

		if (rows == null) {
		LAB_0273e4ec:
			ThrowNullReferenceException();
		}
		uVar2 = rows.Length;
		if (0 < (int)uVar2) {
			uVar3 = 0;
			do {
				if ((uint)uVar2 <= uVar3) {
		LAB_0273e4f0:
					ThrowIndexOutOfRangeException();
				}
				index = 0;
				x_00 = x;
				while( true ) {
					__this_00 = rows[(int)uVar3];
					if (__this_00 == null) goto LAB_0273e4ec;
					if (__this_00._stringLength <= index) break;
					uVar1 = System_String.get_Chars(__this_00,index);
					if (uVar1 == 0x23) {
						Wardraft_CargoPlane_Shop_PixelFont_Canvas.Fill(this,x_00,yTop + ~uVar3 * scale,scale,scale, (UnityEngine_Color32_o)((ulong)c & 0xffffffff),method);
					}
					uVar2 = rows.Length;
					index = index + 1;
					x_00 = x_00 + scale;
					if ((uint)uVar2 <= uVar3) goto LAB_0273e4f0;
				}
				uVar3 = uVar3 + 1;
			} while ((int)uVar3 < (int)uVar2);
		}
		return;
	}

	public void Image(int x, int y, int size, Color32[] src, int srcSize)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		uint uVar9;
		uint uVar10;
		int iVar11;
		uint uVar12;
		int iVar13;
		UnityEngine_Color32_array *pUVar14;
		int *piVar15;
		int iVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		undefined8 uVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		undefined8 uVar29;
		float fVar30;
		undefined8 uVar31;
		float fVar32;
		float fVar33;
		int iStack_a4;

		if (((src != null) && (iVar11 = srcSize + -1, 0 < srcSize)) && (0 < size)) {
			iVar13 = 0;
			iStack_a4 = y;
			do {
				fVar17 = (((float)iVar13 + 0.5) / (float)size) * (float)srcSize + -0.5;
				iVar7 = -0x80000000;
				if (fVar17 != INFINITY) {
					iVar7 = (int)fVar17;
				}
				iVar16 = iVar7;
				if (srcSize <= iVar7) {
					iVar16 = iVar11;
				}
				iVar4 = 0;
				if (-1 < iVar7) {
					iVar4 = iVar16;
				}
				fVar17 = fVar17 - (float)iVar4;
				iVar7 = iVar11;
				if (iVar4 + 1 < iVar11) {
					iVar7 = iVar4 + 1;
				}
				fVar18 = fVar17;
				if (1.0 < fVar17) {
					fVar18 = 1.0;
				}
				if (fVar17 < 0.0) {
					fVar18 = 0.0;
				}
				if (fVar18 <= 0.0) {
					fVar18 = 0.0;
				}
				iVar16 = 0;
				do {
					if (((-1 < (x + iVar16 | iVar13 + y)) && (x + iVar16 < this.w)) && (iVar13 + y < this.h)) {
						fVar17 = (((float)iVar16 + 0.5) / (float)size) * (float)srcSize + -0.5;
						iVar8 = -0x80000000;
						if (fVar17 != INFINITY) {
							iVar8 = (int)fVar17;
						}
						uVar10 = (uint)src.Length;
						iVar5 = iVar8;
						if (srcSize <= iVar8) {
							iVar5 = iVar11;
						}
						iVar6 = 0;
						if (-1 < iVar8) {
							iVar6 = iVar5;
						}
						fVar17 = fVar17 - (float)iVar6;
						uVar12 = iVar6 + iVar4 * srcSize;
						iVar8 = iVar11;
						if (iVar6 + 1 < iVar11) {
							iVar8 = iVar6 + 1;
						}
						fVar19 = fVar17;
						if (1.0 < fVar17) {
							fVar19 = 1.0;
						}
						if (fVar17 < 0.0) {
							fVar19 = 0.0;
						}
						if (((uVar10 <= uVar12) || (uVar1 = iVar8 + iVar4 * srcSize, uVar10 <= uVar1)) || ((uVar2 = iVar6 + iVar7 * srcSize, uVar10 <= uVar2 || (uVar3 = iVar8 + iVar7 * srcSize, uVar10 <= uVar3)))) {
		LAB_02739fc0:
							ThrowIndexOutOfRangeException();
						}
						pUVar14 = this.px;
						uVar10 = x + iVar16 + iStack_a4 * this.w;
						if ((uint)pUVar14.Length <= uVar10) goto LAB_02739fc0;
						uVar12 = (&src[0].rgba)[(int)uVar12];
						uVar1 = (&src[0].rgba)[(int)uVar1];
						uVar2 = (&src[0].rgba)[(int)uVar2];
						uVar3 = (&src[0].rgba)[(int)uVar3];
						piVar15 = &pUVar14[0].rgba + (int)uVar10;
						uVar9 = *piVar15;
						fVar17 = (float)(uVar12 >> 0x10 & 0xff) / 255.0;
						fVar20 = (float)(uVar12 >> 0x18) / 255.0;
						fVar26 = (float)(uVar2 >> 0x10 & 0xff) / 255.0;
						fVar27 = (float)(uVar2 >> 0x18) / 255.0;
						if (fVar19 <= 0.0) {
							fVar19 = 0.0;
						}
						fVar17 = fVar17 + fVar19 * ((float)(uVar1 >> 0x10 & 0xff) / 255.0 - fVar17);
						fVar20 = fVar20 + fVar19 * ((float)(uVar1 >> 0x18) / 255.0 - fVar20);
						uVar29 = NEON_ucvtf(CONCAT44(uVar2 >> 8,uVar2) & 0xff000000ff,4);
						uVar31 = NEON_ucvtf(CONCAT44(uVar3 >> 8,uVar3) & 0xff000000ff,4);
						fVar28 = (float)uVar29 / 255.0;
						fVar30 = (float)((ulong)uVar29 >> 0x20) / 255.0;
						fVar32 = (float)(uVar9 >> 0x10 & 0xff) / 255.0;
						fVar33 = (float)(uVar9 >> 0x18) / 255.0;
						uVar29 = NEON_ucvtf(CONCAT44(uVar12 >> 8,uVar12) & 0xff000000ff,4);
						uVar24 = NEON_ucvtf(CONCAT44(uVar1 >> 8,uVar1) & 0xff000000ff,4);
						fVar21 = (float)uVar29 / 255.0;
						fVar22 = (float)((ulong)uVar29 >> 0x20) / 255.0;
						fVar21 = fVar21 + ((float)uVar24 / 255.0 - fVar21) * fVar19;
						fVar22 = fVar22 + ((float)((ulong)uVar24 >> 0x20) / 255.0 - fVar22) * fVar19;
						uVar29 = NEON_ucvtf(CONCAT44(uVar9 >> 8,uVar9) & 0xff000000ff,4);
						fVar20 = fVar20 + fVar18 * ((fVar27 + fVar19 * ((float)(uVar3 >> 0x18) / 255.0 - fVar27)) - fVar20);
						fVar23 = (float)uVar29 / 255.0;
						fVar25 = (float)((ulong)uVar29 >> 0x20) / 255.0;
						fVar27 = fVar20;
						if (1.0 < fVar20) {
							fVar27 = 1.0;
						}
						if (fVar20 < 0.0) {
							fVar27 = 0.0;
						}
						uVar12 = func_0x026bdcf4(fVar23 + ((fVar21 + fVar18 * ((fVar28 + fVar19 * ((float)uVar31 / 255.0 - fVar28)) - fVar21)) - fVar23) * fVar27, fVar25 + ((fVar22 + fVar18 * ((fVar30 + fVar19 * ((float)((ulong) uVar31 >> 0x20) / 255.0 - fVar30)) - fVar22)) - fVar25) * fVar27, fVar32 + fVar27 * ((fVar17 + fVar18 * ((fVar26 + fVar19 * ((float)(uVar3 >> 0x10 & 0xff) / 255.0 - fVar26)) - fVar17)) - fVar32), fVar33 + fVar27 * (1.0 - fVar33),0);
						if ((uint)pUVar14.Length <= uVar10) goto LAB_02739fc0;
						*piVar15 = uVar12;
					}
					iVar16 = iVar16 + 1;
				} while (size != iVar16);
				iVar13 = iVar13 + 1;
				iStack_a4 = iStack_a4 + 1;
			} while (iVar13 != size);
		}
		return;
	}

	public void Scanlines(int every, byte darken)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		UnityEngine_Color32_array *pUVar9;

		iVar8 = this.h;
		if (0 < iVar8) {
			iVar7 = this.w;
			iVar6 = 0;
			do {
				if (0 < iVar7) {
					iVar8 = 0;
					do {
						pUVar9 = this.px;
						uVar2 = iVar8 + iVar6 * iVar7;
						uVar1 = (&pUVar9[0].rgba)[(int)uVar2];
						iVar8 = iVar8 + 1;
						uVar3 = (uVar1 & 0xff) - (uint)darken;
						uVar4 = (uVar1 >> 0x10 & 0xff) - (uint)darken;
						uVar5 = (uVar1 >> 8 & 0xff) - (uint)darken;
						(&pUVar9[0].rgba)[(int)uVar2] = uVar1 & 0xff000000 | (uVar4 & ((int)uVar4 >> 0x1f ^ 0xffffffffU) & 0xff) << 0x10 | uVar3 & ((int)uVar3 >> 0x1f ^ 0xffffffffU) & 0xff | (uVar5 & ((int)uVar5 >> 0x1f ^ 0xffffffffU) & 0xff) << 8;
						iVar7 = this.w;
					} while (iVar8 < iVar7);
					iVar8 = this.h;
				}
				iVar6 = iVar6 + every;
			} while (iVar6 < iVar8);
		}
		return;
	}

	public Texture2D ToTexture(string name, Texture2D reuse)
	{
		int height;
		bool bVar1;
		int iVar2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(reuse,null);
		if (bVar1) {
			if (reuse == null) goto LAB_0273a134;
			iVar2 = (*(reuse.klass.vtable)._4_get_width.methodPtr) (reuse,(reuse.klass.vtable)._4_get_width.method);
			if (iVar2 == this.w) {
				iVar2 = (*(reuse.klass.vtable)._6_get_height.methodPtr) (reuse,(reuse.klass.vtable)._6_get_height.method);
				if (iVar2 == this.h) goto LAB_0273a0b8;
			}
		}
		iVar2 = this.w;
		height = this.h;
		reuse = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(reuse,iVar2,height,4,true);
		if (reuse != null) {
			UnityEngine_Object.set_name(reuse,name);
		LAB_0273a0b8:
			UnityEngine_Texture.set_filterMode(reuse,2);
			UnityEngine_Texture.set_wrapMode(reuse,1);
			UnityEngine_Texture.set_anisoLevel(reuse,4);
			UnityEngine_Texture.set_mipMapBias(reuse,-0.3);
			UnityEngine_Texture2D.SetPixels32(reuse,this.px);
			UnityEngine_Texture2D.Apply(reuse,true,false);
			return reuse;
		}
		LAB_0273a134:
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.CargoPlane.Shop
public static class PixelFont // TypeDefIndex: 394
{
	// Fields
	public const int W = 5;
	public const int H = 7;
	public const int Advance = 6;
	private static Dictionary<char, string[]> glyphs; // 0x0
	private static readonly string[] Speaker; // 0x8
	private static readonly string[] SpeakerOn; // 0x10

	// Methods

	private static void Init()
	{
		undefined2 uVar1;
		uint uVar2;
		undefined2 uVar3;
		uint uVar4;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		System_String_array *pSVar5;
		long lVar6;
		System_Collections_Generic_Dictionary_char__string____o *pSVar7;
		undefined8 *puVar8;
		long lVar9;
		MethodInfo *in_x2;
		long lVar10;
		uint uVar11;
		long lVar12;
		undefined8 uVar13;
		long lVar14;
		ulong uVar15;
		int *piVar16;
		long *plVar17;
		uint uVar18;
		long lVar19;
		int *piVar20;
		int iVar21;
		undefined2 auStack_64 [2];

		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Shop_PixelFont.glyphs != null) {
			return;
		}
		this =  func_0x02600c80(System_Collections_Generic_Dictionary<char,_string[]>_TypeInfo);
		System_Collections_Generic_Dictionary<char,_object>.ctor(this, Method_System_Collections_Generic_Dictionary<char,_string[]>__ctor__);
		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Shop_PixelFont.glyphs = this;
		func_0x026009b8(Wardraft_CargoPlane_Shop_PixelFont_TypeInfo.static_fields,this);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) {
		LAB_0273dd98:
			ThrowNullReferenceException();
		}
		if ((int)pSVar5.Length == 0) {
		LAB_0273dd94:
			ThrowIndexOutOfRangeException();
		}
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#####";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#...#";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x41,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "####.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "####.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "####.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x42,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#....";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#....";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".###.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x43,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "####.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "####.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x44,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#####";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "####.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#....";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#####";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x45,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#####";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "####.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#....";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#....";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x46,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#.###";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".####";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x47,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#...#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#####";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#...#";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x48,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#####";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#####";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x49,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "..###";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#..#.";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#..#.";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".##..";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x4a,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#...#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#..#.";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#.#..";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "##...";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#.#..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#..#.";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#...#";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x4b,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#....";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#....";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#....";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#####";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x4c,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#...#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "##.##";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#.#.#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#.#.#";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#...#";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x4d,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#...#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "##..#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#.#.#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#..##";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#...#";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x4e,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".###.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x4f,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "####.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "####.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#....";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#....";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x50,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#.#.#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#..#.";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".##.#";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x51,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "####.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "####.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#.#..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#..#.";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#...#";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x52,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".####";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".###.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "....#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "....#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "####.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x53,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#####";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "..#..";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x54,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#...#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".###.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x55,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#...#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".#.#.";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "..#..";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x56,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#...#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#.#.#";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#.#.#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#.#.#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".#.#.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x57,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#...#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".#.#.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".#.#.";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#...#";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x58,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#...#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".#.#.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "..#..";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x59,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#####";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "....#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".#...";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#####";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x5a,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#..##";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#.#.#";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "##..#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".###.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x30,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "..#..";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = ".##..";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".###.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x31,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "....#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".#...";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#####";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x32,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "####.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "....#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "....#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".###.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "....#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "....#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "####.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x33,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "...#.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "..##.";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".#.#.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#..#.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#####";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "...#.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x34,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#####";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "####.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "....#";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "....#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".###.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x35,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "####.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".###.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x36,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "#####";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "....#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".#...";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".#...";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".#...";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x37,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".###.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".###.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x38,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".####";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "....#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "....#";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".###.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x39,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "..#..";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = ".####";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#.#..";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".###.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "..#.#";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "####.";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "..#..";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x24,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".....";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = ".....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".....";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".....";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".##..";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".##..";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x2e,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".....";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = ".....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".....";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".##..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".#...";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x2c,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".....";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#####";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".....";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x2b,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".....";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = ".....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#####";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".....";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".....";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x2d,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "....#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "....#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".#...";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#....";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x2f,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".....";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = ".##..";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".##..";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".....";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".##..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".##..";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".....";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x3a,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "..#..";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "..#..";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x21,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".###.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "#...#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "....#";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "..#..";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x3f,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".#...";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "....#";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".#...";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x3e,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "...#.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".#...";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "#....";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".#...";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "...#.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x3c,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "..#..";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".#...";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".....";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".....";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".....";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x27,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = "##..#";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = "##..#";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "...#.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = "..#..";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".#...";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = "#..##";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = "#..##";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x25,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".#.#.";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = ".#.#.";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = "#####";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".#.#.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = "#####";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".#.#.";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".#.#.";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x23,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".....";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = ".....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".....";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".....";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".....";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".....";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(0x20,pSVar5,in_x2);
		pSVar5 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar5 == null) goto LAB_0273dd98;
		if ((int)pSVar5.Length == 0) goto LAB_0273dd94;
		pSVar5[0] = ".....";
		func_0x026009b8(pSVar5.m_Items);
		if ((uint)pSVar5.Length < 2) goto LAB_0273dd94;
		pSVar5[1] = ".....";
		func_0x026009b8(pSVar5.m_Items + 1);
		if ((uint)pSVar5.Length < 3) goto LAB_0273dd94;
		pSVar5[2] = ".###.";
		func_0x026009b8(pSVar5.m_Items + 2);
		if ((uint)pSVar5.Length < 4) goto LAB_0273dd94;
		pSVar5[3] = ".###.";
		func_0x026009b8(pSVar5.m_Items + 3);
		if ((uint)pSVar5.Length < 5) goto LAB_0273dd94;
		pSVar5[4] = ".###.";
		func_0x026009b8(pSVar5.m_Items + 4);
		if ((uint)pSVar5.Length < 6) goto LAB_0273dd94;
		pSVar5[5] = ".....";
		func_0x026009b8(pSVar5.m_Items + 5);
		if ((uint)pSVar5.Length < 7) goto LAB_0273dd94;
		pSVar5[6] = ".....";
		func_0x026009b8();
		Wardraft_CargoPlane_Shop_PixelFont.<Init>g__G_4_0(1,pSVar5,in_x2);
		lVar6 = func_0x02600adc(string___TypeInfo,7);
		if (lVar6 == 0) goto LAB_0273dd98;
		if (*(int *)(lVar6 + 0x18) == 0) goto LAB_0273dd94;
		*(undefined8 *)(lVar6 + 0x20) = ".....";
		func_0x026009b8((undefined8 *)(lVar6 + 0x20));
		if (*(uint *)(lVar6 + 0x18) < 2) goto LAB_0273dd94;
		*(undefined8 *)(lVar6 + 0x28) = "....#";
		func_0x026009b8((undefined8 *)(lVar6 + 0x28));
		if (*(uint *)(lVar6 + 0x18) < 3) goto LAB_0273dd94;
		*(undefined8 *)(lVar6 + 0x30) = "...##";
		func_0x026009b8((undefined8 *)(lVar6 + 0x30));
		if (*(uint *)(lVar6 + 0x18) < 4) goto LAB_0273dd94;
		*(undefined8 *)(lVar6 + 0x38) = "#.##.";
		func_0x026009b8((undefined8 *)(lVar6 + 0x38));
		if (*(uint *)(lVar6 + 0x18) < 5) goto LAB_0273dd94;
		*(undefined8 *)(lVar6 + 0x40) = "###..";
		func_0x026009b8((undefined8 *)(lVar6 + 0x40));
		if (*(uint *)(lVar6 + 0x18) < 6) goto LAB_0273dd94;
		*(undefined8 *)(lVar6 + 0x48) = ".#...";
		func_0x026009b8((undefined8 *)(lVar6 + 0x48));
		if (*(uint *)(lVar6 + 0x18) < 7) goto LAB_0273dd94;
		*(System_String_o **)(lVar6 + 0x50) = ".....";
		func_0x026009b8();
		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = Wardraft_CargoPlane_Shop_PixelFont.glyphs;
		lVar10 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<char,_string[]>_set_Item__ + 0x20) + 0xc0) + 0x100);
		auStack_64[0] = 2;
		*(int *)(pSVar7 + 0x2c) = *(int *)(pSVar7 + 0x2c) + 1;
		if (*(long *)(pSVar7 + 0x10) == 0) {
			FUN_04202b50(pSVar7,0,*(undefined8 *)(*(long *)(*(long *)(lVar10 + 0x20) + 0xc0) + 0x10));
		}
		plVar17 = *(long **)(pSVar7 + 0x30);
		lVar19 = *(long *)(pSVar7 + 0x18);
		if (plVar17 == (long *)0x0) {
			if ((char_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar4 = FUN_04aab434(auStack_64, *(undefined8 *)(*(long *)(*(long *)(lVar10 + 0x20) + 0xc0) + 0x178));
		}
		else {
			lVar9 = *(long *)(*(long *)(*(long *)(lVar10 + 0x20) + 0xc0) + 8);
			if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
				lVar9 = func_0x025e34b4(lVar9);
			}
			lVar12 = *plVar17;
			uVar15 = (ulong)*(ushort *)(lVar12 + 0x12e);
			if (uVar15 != 0) {
				piVar20 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
				do {
					if (*(long *)(piVar20 + -2) == lVar9) {
						puVar8 = (undefined8 *)(lVar12 + (long)(*piVar20 + 1) * 0x10 + 0x138);
						goto LAB_04202d58;
					}
					uVar15 = uVar15 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar15 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar17,lVar9,1);
		LAB_04202d58:
			uVar4 = (*(code *)*puVar8)(plVar17,2,puVar8[1]);
		}
		lVar9 = *(long *)(pSVar7 + 0x10);
		if (lVar9 == 0) goto LAB_042030f4;
		uVar18 = *(uint *)(lVar9 + 0x18);
		uVar4 = uVar4 & 0x7fffffff;
		iVar21 = 0;
		if (uVar18 != 0) {
			iVar21 = (int)uVar4 / (int)uVar18;
		}
		uVar11 = uVar4 - iVar21 * uVar18;
		if (uVar11 < uVar18) {
			piVar20 = (int *)(lVar9 + (ulong)uVar11 * 4 + 0x20);
			uVar18 = *piVar20 - 1;
			if (plVar17 == (long *)0x0) {
				if (lVar19 == 0) goto LAB_042030f4;
				uVar13 = *(undefined8 *)(lVar19 + 0x18);
				uVar11 = (uint)uVar13;
				if (uVar18 < uVar11) {
					iVar21 = 0;
					do {
						uVar11 = (uint)uVar13;
						lVar9 = (long)(int)uVar18;
						if (*(uint *)(lVar19 + (long)(int)uVar18 * 0x18 + 0x20) == uVar4) {
							plVar17 = (long *)func_0x0328a53c(*(undefined8 *) (*(long *)(*(long *)(lVar10 + 0x20) + 0xc0) + 0x18));
							if (*(uint *)(lVar19 + 0x18) <= uVar18) goto LAB_042030f0;
							if (plVar17 == (long *)0x0) goto LAB_042030f4;
							uVar15 = (**(code **)(*plVar17 + 0x1b8)) (plVar17,*(undefined2 *)(lVar19 + lVar9 * 0x18 + 0x28),auStack_64[0], *(undefined8 *)(*plVar17 + 0x1c0));
							if ((uVar15 & 1) != 0) {
								if (*(uint *)(lVar19 + 0x18) <= uVar18) goto LAB_042030f0;
								plVar17 = (long *)(lVar19 + lVar9 * 0x18 + 0x30);
								*plVar17 = lVar6;
								goto LAB_042030ac;
							}
							uVar11 = *(uint *)(lVar19 + 0x18);
						}
						if (uVar11 <= uVar18) goto LAB_042030f0;
						uVar18 = *(uint *)(lVar19 + lVar9 * 0x18 + 0x24);
						if ((int)uVar11 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar13 = *(undefined8 *)(lVar19 + 0x18);
						iVar21 = iVar21 + 1;
						uVar11 = (uint)uVar13;
					} while (uVar18 < uVar11);
				}
			}
			else {
				if (lVar19 == 0) goto LAB_042030f4;
				uVar13 = *(undefined8 *)(lVar19 + 0x18);
				uVar11 = (uint)uVar13;
				if (uVar18 < uVar11) {
					iVar21 = 0;
					do {
						uVar3 = auStack_64[0];
						uVar11 = (uint)uVar13;
						lVar9 = (long)(int)uVar18;
						if (*(uint *)(lVar19 + (long)(int)uVar18 * 0x18 + 0x20) == uVar4) {
							lVar12 = *(long *)(*(long *)(*(long *)(lVar10 + 0x20) + 0xc0) + 8);
							uVar1 = *(undefined2 *)(lVar19 + lVar9 * 0x18 + 0x28);
							if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
								lVar12 = func_0x025e34b4(lVar12);
							}
							lVar14 = *plVar17;
							uVar15 = (ulong)*(ushort *)(lVar14 + 0x12e);
							if (uVar15 != 0) {
								piVar16 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
								do {
									if (*(long *)(piVar16 + -2) == lVar12) {
										puVar8 = (undefined8 *)(lVar14 + (long)*piVar16 * 0x10 + 0x138);
										goto LAB_04202e48;
									}
									uVar15 = uVar15 - 1;
									piVar16 = piVar16 + 4;
								} while (uVar15 != 0);
							}
							puVar8 = (undefined8 *)func_0x025e35b8(plVar17,lVar12,0);
		LAB_04202e48:
							uVar15 = (*(code *)*puVar8)(plVar17,uVar1,uVar3,puVar8[1]);
							if ((uVar15 & 1) != 0) {
								if (uVar18 < *(uint *)(lVar19 + 0x18)) {
									plVar17 = (long *)(lVar19 + lVar9 * 0x18 + 0x30);
									*plVar17 = lVar6;
		LAB_042030ac:
									func_0x026009b8(plVar17,lVar6);
									return;
								}
								goto LAB_042030f0;
							}
							uVar11 = *(uint *)(lVar19 + 0x18);
						}
						if (uVar11 <= uVar18) goto LAB_042030f0;
						uVar18 = *(uint *)(lVar19 + lVar9 * 0x18 + 0x24);
						if ((int)uVar11 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar13 = *(undefined8 *)(lVar19 + 0x18);
						iVar21 = iVar21 + 1;
						uVar11 = (uint)uVar13;
					} while (uVar18 < uVar11);
				}
			}
			if (*(int *)(pSVar7 + 0x28) < 1) {
				uVar18 = *(uint *)(pSVar7 + 0x20);
				if (uVar18 == uVar11) {
					FUN_04203494(pSVar7,*(undefined8 *)(*(long *)(*(long *)(lVar10 + 0x20) + 0xc0) + 0x1a0));
					lVar10 = *(long *)(pSVar7 + 0x10);
					*(uint *)(pSVar7 + 0x20) = uVar18 + 1;
					if (lVar10 == 0) goto LAB_042030f4;
					uVar11 = *(uint *)(lVar10 + 0x18);
					iVar21 = 0;
					if (uVar11 != 0) {
						iVar21 = (int)uVar4 / (int)uVar11;
					}
					uVar2 = uVar4 - iVar21 * uVar11;
					if (uVar11 <= uVar2) goto LAB_042030f0;
					lVar19 = *(long *)(pSVar7 + 0x18);
					piVar20 = (int *)(lVar10 + (ulong)uVar2 * 4 + 0x20);
				}
				else {
					lVar19 = *(long *)(pSVar7 + 0x18);
					*(uint *)(pSVar7 + 0x20) = uVar18 + 1;
				}
				if (lVar19 == 0) {
		LAB_042030f4:
					ThrowNullReferenceException();
				}
				if (*(uint *)(lVar19 + 0x18) <= uVar18) goto LAB_042030f0;
				lVar10 = (long)(int)uVar18;
			}
			else {
				*(int *)(pSVar7 + 0x28) = *(int *)(pSVar7 + 0x28) + -1;
				uVar18 = *(uint *)(pSVar7 + 0x24);
				if (*(uint *)(lVar19 + 0x18) <= uVar18) goto LAB_042030f0;
				lVar10 = (long)(int)uVar18;
				*(undefined4 *)(pSVar7 + 0x24) = *(undefined4 *)(lVar19 + lVar10 * 0x18 + 0x24);
			}
			lVar19 = lVar19 + lVar10 * 0x18;
			*(uint *)(lVar19 + 0x20) = uVar4;
			*(int *)(lVar19 + 0x24) = *piVar20 + -1;
			*(long *)(lVar19 + 0x30) = lVar6;
			*(undefined2 *)(lVar19 + 0x28) = auStack_64[0];
			func_0x026009b8((long *)(lVar19 + 0x30),lVar6);
			*piVar20 = uVar18 + 1;
			return;
		}
		LAB_042030f0:
		ThrowIndexOutOfRangeException();
	}

	public static void Blit(Color32[] px, int w, int h, int x, int yTop, string s, int scale, Color32 c)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		bool bVar4;
		ushort uVar5;
		Wardraft_CargoPlane_Shop_PixelFont_c *method_00;
		Il2CppClass *this;
		int iVar6;
		Il2CppObject *pIVar7;
		uint uVar8;
		void *pvVar9;
		ulong uVar10;
		uint uVar11;
		int index;
		int index_00;
		uint uVar12;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		uint uStack_7c;
		uint uStack_70;
		uint uStack_6c;
		Il2CppObject *pIStack_68;

		pIStack_68 = 0x0;
		method_00 = Wardraft_CargoPlane_Shop_PixelFont_TypeInfo;
		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_CargoPlane_Shop_PixelFont.Init(method_00);
		if (s == null) {
		LAB_0273e0f4:
			ThrowNullReferenceException();
		}
		if (0 < s._stringLength) {
			index = 0;
			uStack_7c = x + w * (yTop - scale);
			uStack_70 = x;
			do {
				uVar5 = System_String.get_Chars(s,index);
				if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Shop_PixelFont_TypeInfo);
				}
				__this_00 =  Wardraft_CargoPlane_Shop_PixelFont.glyphs;
				if ((char_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar5 = System_Char.ToUpperInvariant(uVar5);
				if (__this_00 == null) goto LAB_0273e0f4;
				bVar4 = System_Collections_Generic_Dictionary<char,_object>.TryGetValue(__this_00,uVar5,&pIStack_68,  Method_System_Collections_Generic_Dictionary<char,_string[]>_TryGetValue__);
				if (bVar4) {
					if (pIStack_68 == null) goto LAB_0273e0f4;
					pvVar9 = pIStack_68[1].monitor;
					if (0 < (int)pvVar9) {
						uVar8 = 0;
						uStack_6c = uStack_7c;
						pIVar7 = pIStack_68;
						do {
							if ((uint)pvVar9 <= uVar8) {
		LAB_0273e0f8:
								ThrowIndexOutOfRangeException();
							}
							index_00 = 0;
							uVar11 = uStack_70;
							uVar12 = uStack_6c;
							while( true ) {
								this = (&pIVar7[2].klass)[(int)uVar8];
								if (this == null) goto LAB_0273e0f4;
								if (*(int *)&(this._1).name <= index_00) break;
								uVar5 = System_String.get_Chars(this,index_00);
								if ((uVar5 == 0x23) && (0 < scale)) {
									iVar6 = 0;
									uVar1 = uVar12;
									do {
										uVar10 = (ulong)(uint)scale;
										uVar2 = uVar11;
										uVar3 = uVar1;
										if (yTop + ~uVar8 * scale + iVar6 < (uint)h) {
											do {
												if (uVar2 < (uint)w) {
													if (px == null) goto LAB_0273e0f4;
													if ((uint)px.Length <= uVar3) goto LAB_0273e0f8;
													(&px[0].rgba)[(int)uVar3] = c.rgba;
												}
												uVar10 = uVar10 - 1;
												uVar2 = uVar2 + 1;
												uVar3 = uVar3 + 1;
											} while (uVar10 != 0);
										}
										iVar6 = iVar6 + 1;
										uVar1 = uVar1 + w;
									} while (iVar6 != scale);
								}
								if (pIStack_68 == null) goto LAB_0273e0f4;
								index_00 = index_00 + 1;
								uVar11 = uVar11 + scale;
								uVar12 = uVar12 + scale;
								pIVar7 = pIStack_68;
								if (*(uint *)&pIStack_68[1].monitor <= uVar8) goto LAB_0273e0f8;
							}
							pvVar9 = pIVar7[1].monitor;
							uVar8 = uVar8 + 1;
							uStack_6c = uStack_6c - scale * w;
						} while ((int)uVar8 < (int)pvVar9);
					}
				}
				index = index + 1;
				uStack_70 = uStack_70 + scale * 6;
				uStack_7c = uStack_7c + scale * 6;
			} while (index < s._stringLength);
		}
		return;
	}

	public static int Measure(string s, int scale)
	{
		int iVar1;

		if (s != null) {
			iVar1 = 0;
			if (s._stringLength != 0) {
				iVar1 = (s._stringLength * 6 + -1) * scale;
			}
			return iVar1;
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		long lVar4;
		undefined8 *puVar5;

		lVar4 = func_0x02600adc(string___TypeInfo,7);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar5 = (undefined8 *)(lVar4 + 0x20);
				*puVar5 = "...#....";
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)puVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)puVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <Init>g__G|4_0(char c, string[] rows)
	{
		undefined2 uVar1;
		uint uVar2;
		ushort uVar3;
		uint uVar4;
		System_Collections_Generic_Dictionary_char__string____o *pSVar5;
		undefined8 *puVar6;
		long lVar7;
		long lVar8;
		uint uVar9;
		long lVar10;
		undefined8 uVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		long *plVar15;
		uint uVar16;
		long lVar17;
		int *piVar18;
		int iVar19;
		ushort auStack_64 [2];

		if ((Wardraft_CargoPlane_Shop_PixelFont_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_CargoPlane_Shop_PixelFont.glyphs;
		lVar8 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<char,_string[]>_set_Item__ + 0x20) + 0xc0) + 0x100);
		auStack_64[0] = c;
		*(int *)(pSVar5 + 0x2c) = *(int *)(pSVar5 + 0x2c) + 1;
		if (*(long *)(pSVar5 + 0x10) == 0) {
			FUN_04202b50(pSVar5,0,*(undefined8 *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x10));
		}
		plVar15 = *(long **)(pSVar5 + 0x30);
		lVar17 = *(long *)(pSVar5 + 0x18);
		if (plVar15 == (long *)0x0) {
			if ((char_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar4 = FUN_04aab434(auStack_64, *(undefined8 *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x178));
		}
		else {
			lVar7 = *(long *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 8);
			if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
				lVar7 = func_0x025e34b4(lVar7);
			}
			lVar10 = *plVar15;
			uVar13 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar13 != 0) {
				piVar18 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(long *)(piVar18 + -2) == lVar7) {
						puVar6 = (undefined8 *)(lVar10 + (long)(*piVar18 + 1) * 0x10 + 0x138);
						goto LAB_04202d58;
					}
					uVar13 = uVar13 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar13 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(plVar15,lVar7,1);
		LAB_04202d58:
			uVar4 = (*(code *)*puVar6)(plVar15,c,puVar6[1]);
		}
		lVar7 = *(long *)(pSVar5 + 0x10);
		if (lVar7 == 0) goto LAB_042030f4;
		uVar16 = *(uint *)(lVar7 + 0x18);
		uVar4 = uVar4 & 0x7fffffff;
		iVar19 = 0;
		if (uVar16 != 0) {
			iVar19 = (int)uVar4 / (int)uVar16;
		}
		uVar9 = uVar4 - iVar19 * uVar16;
		if (uVar9 < uVar16) {
			piVar18 = (int *)(lVar7 + (ulong)uVar9 * 4 + 0x20);
			uVar16 = *piVar18 - 1;
			if (plVar15 == (long *)0x0) {
				if (lVar17 == 0) goto LAB_042030f4;
				uVar11 = *(undefined8 *)(lVar17 + 0x18);
				uVar9 = (uint)uVar11;
				if (uVar16 < uVar9) {
					iVar19 = 0;
					do {
						uVar9 = (uint)uVar11;
						lVar7 = (long)(int)uVar16;
						if (*(uint *)(lVar17 + (long)(int)uVar16 * 0x18 + 0x20) == uVar4) {
							plVar15 = (long *)func_0x0328a53c(*(undefined8 *) (*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x18));
							if (*(uint *)(lVar17 + 0x18) <= uVar16) goto LAB_042030f0;
							if (plVar15 == (long *)0x0) goto LAB_042030f4;
							uVar13 = (**(code **)(*plVar15 + 0x1b8)) (plVar15,*(undefined2 *)(lVar17 + lVar7 * 0x18 + 0x28),auStack_64[0], *(undefined8 *)(*plVar15 + 0x1c0));
							if ((uVar13 & 1) != 0) {
								if (*(uint *)(lVar17 + 0x18) <= uVar16) goto LAB_042030f0;
								puVar6 = (undefined8 *)(lVar17 + lVar7 * 0x18 + 0x30);
								*puVar6 = rows;
								goto LAB_042030ac;
							}
							uVar9 = *(uint *)(lVar17 + 0x18);
						}
						if (uVar9 <= uVar16) goto LAB_042030f0;
						uVar16 = *(uint *)(lVar17 + lVar7 * 0x18 + 0x24);
						if ((int)uVar9 <= iVar19) {
							FUN_04b72008(0);
						}
						uVar11 = *(undefined8 *)(lVar17 + 0x18);
						iVar19 = iVar19 + 1;
						uVar9 = (uint)uVar11;
					} while (uVar16 < uVar9);
				}
			}
			else {
				if (lVar17 == 0) goto LAB_042030f4;
				uVar11 = *(undefined8 *)(lVar17 + 0x18);
				uVar9 = (uint)uVar11;
				if (uVar16 < uVar9) {
					iVar19 = 0;
					do {
						uVar3 = auStack_64[0];
						uVar9 = (uint)uVar11;
						lVar7 = (long)(int)uVar16;
						if (*(uint *)(lVar17 + (long)(int)uVar16 * 0x18 + 0x20) == uVar4) {
							lVar10 = *(long *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 8);
							uVar1 = *(undefined2 *)(lVar17 + lVar7 * 0x18 + 0x28);
							if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
								lVar10 = func_0x025e34b4(lVar10);
							}
							lVar12 = *plVar15;
							uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
							if (uVar13 != 0) {
								piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
								do {
									if (*(long *)(piVar14 + -2) == lVar10) {
										puVar6 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
										goto LAB_04202e48;
									}
									uVar13 = uVar13 - 1;
									piVar14 = piVar14 + 4;
								} while (uVar13 != 0);
							}
							puVar6 = (undefined8 *)func_0x025e35b8(plVar15,lVar10,0);
		LAB_04202e48:
							uVar13 = (*(code *)*puVar6)(plVar15,uVar1,uVar3,puVar6[1]);
							if ((uVar13 & 1) != 0) {
								if (uVar16 < *(uint *)(lVar17 + 0x18)) {
									puVar6 = (undefined8 *)(lVar17 + lVar7 * 0x18 + 0x30);
									*puVar6 = rows;
		LAB_042030ac:
									func_0x026009b8(puVar6,rows);
									return;
								}
								goto LAB_042030f0;
							}
							uVar9 = *(uint *)(lVar17 + 0x18);
						}
						if (uVar9 <= uVar16) goto LAB_042030f0;
						uVar16 = *(uint *)(lVar17 + lVar7 * 0x18 + 0x24);
						if ((int)uVar9 <= iVar19) {
							FUN_04b72008(0);
						}
						uVar11 = *(undefined8 *)(lVar17 + 0x18);
						iVar19 = iVar19 + 1;
						uVar9 = (uint)uVar11;
					} while (uVar16 < uVar9);
				}
			}
			if (*(int *)(pSVar5 + 0x28) < 1) {
				uVar16 = *(uint *)(pSVar5 + 0x20);
				if (uVar16 == uVar9) {
					FUN_04203494(pSVar5,*(undefined8 *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x1a0));
					lVar8 = *(long *)(pSVar5 + 0x10);
					*(uint *)(pSVar5 + 0x20) = uVar16 + 1;
					if (lVar8 == 0) goto LAB_042030f4;
					uVar9 = *(uint *)(lVar8 + 0x18);
					iVar19 = 0;
					if (uVar9 != 0) {
						iVar19 = (int)uVar4 / (int)uVar9;
					}
					uVar2 = uVar4 - iVar19 * uVar9;
					if (uVar9 <= uVar2) goto LAB_042030f0;
					lVar17 = *(long *)(pSVar5 + 0x18);
					piVar18 = (int *)(lVar8 + (ulong)uVar2 * 4 + 0x20);
				}
				else {
					lVar17 = *(long *)(pSVar5 + 0x18);
					*(uint *)(pSVar5 + 0x20) = uVar16 + 1;
				}
				if (lVar17 == 0) {
		LAB_042030f4:
					ThrowNullReferenceException();
				}
				if (*(uint *)(lVar17 + 0x18) <= uVar16) goto LAB_042030f0;
				lVar8 = (long)(int)uVar16;
			}
			else {
				*(int *)(pSVar5 + 0x28) = *(int *)(pSVar5 + 0x28) + -1;
				uVar16 = *(uint *)(pSVar5 + 0x24);
				if (*(uint *)(lVar17 + 0x18) <= uVar16) goto LAB_042030f0;
				lVar8 = (long)(int)uVar16;
				*(undefined4 *)(pSVar5 + 0x24) = *(undefined4 *)(lVar17 + lVar8 * 0x18 + 0x24);
			}
			lVar17 = lVar17 + lVar8 * 0x18;
			*(uint *)(lVar17 + 0x20) = uVar4;
			*(int *)(lVar17 + 0x24) = *piVar18 + -1;
			*(undefined8 *)(lVar17 + 0x30) = rows;
			*(ushort *)(lVar17 + 0x28) = auStack_64[0];
			func_0x026009b8((undefined8 *)(lVar17 + 0x30),rows);
			*piVar18 = uVar16 + 1;
			return;
		}
		LAB_042030f0:
		ThrowIndexOutOfRangeException();
	}
}

