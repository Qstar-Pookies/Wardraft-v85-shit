// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
[Serializable]
public class SoundSet // TypeDefIndex: 1928
{
	// Fields
	public AudioClip[] clips; // 0x10
	[Range(0, 1)]
	public float volume; // 0x18
	[Tooltip("Random volume drop (0.2 = up to 20% quieter).")]
	[Range(0, 0.6)]
	public float volumeRandom; // 0x1C
	[Range(0.5, 2)]
	public float pitch; // 0x20
	[Range(0, 0.4)]
	[Tooltip("Random pitch change (+/-). 0.08 = +/-8%.")]
	public float pitchRandom; // 0x24
	[Tooltip("3D: full volume within this distance (m)...")]
	public float minDistance; // 0x28
	[Tooltip("...and silent past this distance (m).")]
	public float maxDistance; // 0x2C
	private int last; // 0x30

	// Properties
	public bool IsEmpty { get; }

	// Methods

	public bool get_IsEmpty()
	{
		if (this.clips != null) {
			return (int)this.clips.Length == 0;
		}
		return true;
	}

	public AudioClip Pick()
	{
		uint uVar1;
		int iVar2;
		uint uVar3;
		UnityEngine_AudioClip_o *pUVar4;
		UnityEngine_AudioClip_array *pUVar5;

		if ((this.clips == null) || (iVar2 = (int)this.clips.Length, iVar2 == 0)) {
			pUVar4 = 0x0;
		}
		else {
			uVar3 = UnityEngine_Random.Range(0,iVar2);
			pUVar5 = this.clips;
			uVar1 = (uint)pUVar5.Length;
			if ((1 < (int)uVar1) && (uVar3 == this.last)) {
				iVar2 = 0;
				if (uVar1 != 0) {
					iVar2 = (int)(uVar3 + 1) / (int)uVar1;
				}
				uVar3 = (uVar3 + 1) - iVar2 * uVar1;
			}
			this.last = uVar3;
			pUVar4 = pUVar5[(int)uVar3];
		}
		return pUVar4;
	}

	public float RandomVolume(float scale = 1)
	{
		float fVar1;
		float fVar2;

		fVar2 = this.volume;
		fVar1 = UnityEngine_Random.Range(0.0,this.volumeRandom);
		return fVar2 * scale * (1.0 - fVar1);
	}

	public float RandomPitch()
	{
		float fVar1;
		float fVar2;

		fVar2 = this.pitch;
		fVar1 = UnityEngine_Random.Range(-this.pitchRandom,this.pitchRandom);
		return fVar2 * (fVar1 + 1.0);
	}

	public void .ctor()
	{
		this.pitch = 1.0;
		this.pitchRandom = 0.08;
		this.volume = 0.3;
		this.volumeRandom = 0.2;
		this.minDistance = 0.5;
		this.maxDistance = 12.0;
		this.last = -1;
		return;
	}
}

