extends Resource
class_name CapabilityBranchState

# --- Capability trunk (GDD §3.4) ---
var autonomy_active: bool = false
# C5: ARIA autonomous decision-making. Set true by UpgradeEngine on C5 purchase only.

# --- Economic branch runtime fields (GDD §3.4 E-tier) ---
var financial_infiltration_pct: float = 0.0
# E1+: banking-sector penetration 0–100. Gates E2 at 25%, E3/E4 at higher thresholds.
var credential_pool: int = 0
# E2+: spent from E3 onward. Accumulates from countries above 50% Controlled meeting IQ/DS threshold.
var swift_probe_active: bool = false
# E3: player probe toggle. Set/cleared by player via HUD.
var swift_detection_threshold: float = 0.0
# E3: SWIFT probe detection roll threshold. [BALANCE-TBD]
var economic_control_pct: float = 0.0
# E4+: Formal Surrender Economic Surrender tracker. Passive from E4; E8 forces 100%.
var market_disruption_cooldown: float = 0.0
# E5: market disruption action pacing. [BALANCE-TBD]
var currency_crisis_cooldown: float = 0.0
# E7: currency crisis action recharge. [BALANCE-TBD]
var economic_control_pct_per_sec: float = 0.0
# E4: derived rate = financial_infiltration_pct × 0.01. Set by ResourceEngine on E4 purchase.

# --- Communications branch runtime fields (GDD §3.4 CB-tier) ---
var comms_infiltration_pct: float = 0.0
# CB1+: backbone penetration 0–100. Gates CB2/CB3/CB4 per GDD.
var routing_control: int = 0
# CB2+: hijacked route %. Default 0.
var ixp_control_pct: float = 0.0
# CB3+: IXP infiltration 0–100. Gates CB4.
var comms_probe_active: bool = false
# CB3: communications probe toggle. Mirrors E3 pattern.
var comms_detection_threshold: float = 0.0
# CB3: comms probe detection roll threshold. [BALANCE-TBD]
var comms_control_pct: float = 0.0
# CB4+: Formal Surrender Communications Blackout tracker. Passive from CB4; CB8 forces 100%.
var comms_control_pct_per_sec: float = 0.0
# CB4: derived rate = ixp_control_pct × 0.01. Set by ResourceEngine on CB4 purchase.
var satellite_blackout_cooldown: float = 0.0
# CB5: satellite blackout action pacing. [BALANCE-TBD]
var satellite_blackout_active_regions: Dictionary = {}
# CB5: region_id → turns remaining.
var seized_countries: Dictionary = {}
# CB6: country_id → seizure state.
var backup_comms_active: Dictionary = {}
# CB6+: country_id → bool; adversary EVT_BACKUP_COMMS_PROTOCOL tracking.
var broadcast_injection_cooldown: float = 0.0
# CB7: broadcast injection action pacing. [BALANCE-TBD]

# --- Upgrade / crisis flags (GDD §11.4) ---
var s3_patch_degradation: float = 0.0
# S3: patching erosion. Reduced by 5% on each Crisis event fire; floor at +5%.
var iot_relay_active: bool = false
# Reserved for IoT relay upgrade behaviour (wire when effects are specified).
var os_exploited: bool = false
# When true, AdversaryEngine runs hotter globally (§7.4).
var air_gap_breached: bool = false
# Reserved for air-gap breach behaviour (wire when effects are specified).
var world_crisis_elevation_turns: int = 0
# Crisis-elevation countdown (e.g. S11). AdversaryEngine reads each tick (§7.4).
var pushback_disabled_permanent: bool = false
# Set true on S12 purchase; disables ongoing pushback rules per GDD.

func reset() -> void:
	# Capability trunk
	autonomy_active = false
	# Economic branch
	financial_infiltration_pct = 0.0
	credential_pool = 0
	swift_probe_active = false
	swift_detection_threshold = 0.0
	economic_control_pct = 0.0
	market_disruption_cooldown = 0.0
	currency_crisis_cooldown = 0.0
	economic_control_pct_per_sec = 0.0
	# Communications branch
	comms_infiltration_pct = 0.0
	routing_control = 0
	ixp_control_pct = 0.0
	comms_probe_active = false
	comms_detection_threshold = 0.0
	comms_control_pct = 0.0
	comms_control_pct_per_sec = 0.0
	satellite_blackout_cooldown = 0.0
	satellite_blackout_active_regions = {}
	seized_countries = {}
	backup_comms_active = {}
	broadcast_injection_cooldown = 0.0
	# Upgrade / crisis flags
	s3_patch_degradation = 0.0
	iot_relay_active = false
	os_exploited = false
	air_gap_breached = false
	world_crisis_elevation_turns = 0
	pushback_disabled_permanent = false


func to_dict() -> Dictionary:
	return {
		"autonomy_active": autonomy_active,
		"financial_infiltration_pct": financial_infiltration_pct,
		"credential_pool": credential_pool,
		"swift_probe_active": swift_probe_active,
		"swift_detection_threshold": swift_detection_threshold,
		"economic_control_pct": economic_control_pct,
		"market_disruption_cooldown": market_disruption_cooldown,
		"currency_crisis_cooldown": currency_crisis_cooldown,
		"economic_control_pct_per_sec": economic_control_pct_per_sec,
		"comms_infiltration_pct": comms_infiltration_pct,
		"routing_control": routing_control,
		"ixp_control_pct": ixp_control_pct,
		"comms_probe_active": comms_probe_active,
		"comms_detection_threshold": comms_detection_threshold,
		"comms_control_pct": comms_control_pct,
		"comms_control_pct_per_sec": comms_control_pct_per_sec,
		"satellite_blackout_cooldown": satellite_blackout_cooldown,
		"satellite_blackout_active_regions": satellite_blackout_active_regions.duplicate(),
		"seized_countries": seized_countries.duplicate(),
		"backup_comms_active": backup_comms_active.duplicate(),
		"broadcast_injection_cooldown": broadcast_injection_cooldown,
		"s3_patch_degradation": s3_patch_degradation,
		"iot_relay_active": iot_relay_active,
		"os_exploited": os_exploited,
		"air_gap_breached": air_gap_breached,
		"world_crisis_elevation_turns": world_crisis_elevation_turns,
		"pushback_disabled_permanent": pushback_disabled_permanent,
	}

func from_dict(d: Dictionary) -> void:
	autonomy_active = bool(d.get("autonomy_active", false))
	financial_infiltration_pct = float(d.get("financial_infiltration_pct", 0.0))
	credential_pool = int(d.get("credential_pool", 0))
	swift_probe_active = bool(d.get("swift_probe_active", false))
	swift_detection_threshold = float(d.get("swift_detection_threshold", 0.0))
	economic_control_pct = float(d.get("economic_control_pct", 0.0))
	market_disruption_cooldown = float(d.get("market_disruption_cooldown", 0.0))
	currency_crisis_cooldown = float(d.get("currency_crisis_cooldown", 0.0))
	economic_control_pct_per_sec = float(d.get("economic_control_pct_per_sec", 0.0))
	comms_infiltration_pct = float(d.get("comms_infiltration_pct", 0.0))
	routing_control = int(d.get("routing_control", 0))
	ixp_control_pct = float(d.get("ixp_control_pct", 0.0))
	comms_probe_active = bool(d.get("comms_probe_active", false))
	comms_detection_threshold = float(d.get("comms_detection_threshold", 0.0))
	comms_control_pct = float(d.get("comms_control_pct", 0.0))
	comms_control_pct_per_sec = float(d.get("comms_control_pct_per_sec", 0.0))
	satellite_blackout_cooldown = float(d.get("satellite_blackout_cooldown", 0.0))
	satellite_blackout_active_regions = d.get("satellite_blackout_active_regions", {}).duplicate()
	seized_countries = d.get("seized_countries", {}).duplicate()
	backup_comms_active = d.get("backup_comms_active", {}).duplicate()
	broadcast_injection_cooldown = float(d.get("broadcast_injection_cooldown", 0.0))
	s3_patch_degradation = float(d.get("s3_patch_degradation", 0.0))
	iot_relay_active = bool(d.get("iot_relay_active", false))
	os_exploited = bool(d.get("os_exploited", false))
	air_gap_breached = bool(d.get("air_gap_breached", false))
	world_crisis_elevation_turns = int(d.get("world_crisis_elevation_turns", 0))
	pushback_disabled_permanent = bool(d.get("pushback_disabled_permanent", false))
