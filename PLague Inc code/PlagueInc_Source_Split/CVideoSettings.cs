// Extracted from Monolith
public class CVideoSettings
{
	public int windowWidth;

	public int windowHeight;

	public EWindowedType windowMode;

	public EAntiAliasing msaaLevel = EAntiAliasing.AA_2;

	public ETargetFPS targetFps = ETargetFPS.FPS_30;

	public AnisotropicFiltering anisotropicFiltering;

	public EVSync vSync;

	public EState dynamicEffects = EState.On;

	public EState particleEffects = EState.On;

	public EState playVideo = EState.On;
}
