extends RefCounted
class_name CountryMapVisualState
## GDD §9.5 tiers + colours; pushback overlay is applied in WorldMap (not this enum).

enum InfiltrationTier {
	UNTOUCHED,
	SEEDED,
	GROWING,
	DOMINANT,
	CONTROLLED_HIGH,
}

const COLOUR_FILL := Color(0.101961, 0.12549, 0.188235, 0.92) # #1A2030
const COLOUR_BORDER_UNTOUCHED := Color(0.164706, 0.207843, 0.270588, 1.0) # #2A3545
## Seeded band: brighter than untouched, still below full ARIA (GDD “brightens”).
const COLOUR_BORDER_SEEDED := Color(0.22, 0.28, 0.36, 1.0)
const COLOUR_ARIA := Color(0.0, 1.0, 0.85098, 1.0) # #00FFD9
const COLOUR_ARIA_BRIGHT := Color(0.2, 1.0, 0.92, 1.0)
const COLOUR_DOT_ARIA := Color(0.0, 1.0, 0.85, 0.72)
const COLOUR_DOT_CONTROLLED := Color(0.607843, 0.349020, 0.713725, 0.72) # #9B59B6
const COLOUR_PUSHBACK := Color(0.905882, 0.298039, 0.235294, 1.0) # #E74C3C
const COLOUR_DOT_PUSHBACK := Color(0.905882, 0.298039, 0.235294, 0.72)
const COLOUR_FORMAL_REVIEW := Color("#F5A623")

const CELEBRATION_FILL_SEC := 0.6
const FORMAL_REVIEW_PULSE_SEC := 1.2


static func tier_from_infiltration_state(state: Dictionary) -> InfiltrationTier:
	var pct: float = float(state.get("controlled_pct", 0.0))
	var seeded: bool = bool(state.get("is_seeded", false))
	if pct <= 0.0 and not seeded:
		return InfiltrationTier.UNTOUCHED
	if pct <= 0.0 and seeded:
		return InfiltrationTier.SEEDED
	if pct <= 10.0:
		return InfiltrationTier.SEEDED
	if pct <= 50.0:
		return InfiltrationTier.GROWING
	if pct < 90.0:
		return InfiltrationTier.DOMINANT
	return InfiltrationTier.CONTROLLED_HIGH


static func pulse_period_seconds(tier: InfiltrationTier) -> float:
	match tier:
		InfiltrationTier.UNTOUCHED:
			return 0.0
		InfiltrationTier.SEEDED:
			return 3.0
		InfiltrationTier.GROWING:
			return 2.0
		InfiltrationTier.DOMINANT:
			return 1.0
		InfiltrationTier.CONTROLLED_HIGH:
			return 0.0
		_:
			return 0.0


static func base_border_colour(tier: InfiltrationTier) -> Color:
	match tier:
		InfiltrationTier.UNTOUCHED:
			return COLOUR_BORDER_UNTOUCHED
		InfiltrationTier.SEEDED:
			return COLOUR_BORDER_SEEDED
		InfiltrationTier.GROWING:
			return COLOUR_ARIA
		InfiltrationTier.DOMINANT:
			return COLOUR_ARIA_BRIGHT
		InfiltrationTier.CONTROLLED_HIGH:
			return COLOUR_ARIA
		_:
			return COLOUR_BORDER_UNTOUCHED


## Modulates alpha for pulsing tiers (§9.5). Steady tiers return `base` unchanged.
static func apply_pulse_to_border_colour(
	base: Color, tier: InfiltrationTier, pulse_accum_sec: float
) -> Color:
	var period: float = pulse_period_seconds(tier)
	if period <= 0.0001:
		if tier == InfiltrationTier.CONTROLLED_HIGH:
			var c := base
			c.a = 1.0
			return c
		return base
	var phase: float = fmod(pulse_accum_sec, period) / period
	var w: float = 0.5 + 0.5 * sin(TAU * phase)
	var out := base
	out.a = lerpf(0.35, 1.0, w)
	return out


## GDD §9.5 Formal Review border: shared phase, 1.2s sine alpha 0.35→1.0.
static func formal_review_border_colour(pulse_accum_sec: float) -> Color:
	var phase: float = fmod(pulse_accum_sec, FORMAL_REVIEW_PULSE_SEC) / FORMAL_REVIEW_PULSE_SEC
	var w: float = 0.5 + 0.5 * sin(TAU * phase)
	var c := COLOUR_FORMAL_REVIEW
	c.a = lerpf(0.35, 1.0, w)
	return c


static func ease_in_out(t: float) -> float:
	if t <= 0.0:
		return 0.0
	if t >= 1.0:
		return 1.0
	return t * t * (3.0 - 2.0 * t)
