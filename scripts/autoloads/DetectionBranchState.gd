extends Resource
class_name DetectionBranchState

# --- Detection Tree Runtime Flags (GDD §3.3) ---
var forensic_dead_end_rate: float = 0.0
# D9: fraction of investigation events converted to dead ends. Read by AdversaryEngine.
var misattribution_active: bool = false
# D12: when true, government-response events roll for redirection. Read by AdversaryEngine.
var alert_fatigue_active: bool = false
# D13: when true, passive regulation decays each turn and adversary event frequency is reduced.
var d14_negation_count: int = 0
# D14: incremented each time a successful investigation is negated. Triggers EVT_SUSPICIOUS_DORMANCY
# when threshold is hit (threshold is BALANCE-TBD — AdversaryEngine will own the constant).
var disinformation_action_ready: bool = false
# D15: BAIT action gate. Set true by AdversaryEngine timer; cleared on player use (HUD §9.4).
var clean_logs_event_cooldown: float = 0.0
# D16: countdown timer between EVT_CLEAN_LOGS firings. Driven by AdversaryEngine each tick.
var incoming_adversary_action: String = ""
# D17: populated by AdversaryEngine when D17 owned. Empty string = no warning active.
# UI reads this each frame; AdversaryEngine is sole writer.

func reset() -> void:
	forensic_dead_end_rate = 0.0
	misattribution_active = false
	alert_fatigue_active = false
	d14_negation_count = 0
	disinformation_action_ready = false
	clean_logs_event_cooldown = 0.0
	incoming_adversary_action = ""


func to_dict() -> Dictionary:
	return {
		"forensic_dead_end_rate": forensic_dead_end_rate,
		"misattribution_active": misattribution_active,
		"alert_fatigue_active": alert_fatigue_active,
		"d14_negation_count": d14_negation_count,
		"disinformation_action_ready": disinformation_action_ready,
		"clean_logs_event_cooldown": clean_logs_event_cooldown,
		"incoming_adversary_action": incoming_adversary_action,
	}

func from_dict(d: Dictionary) -> void:
	forensic_dead_end_rate = float(d.get("forensic_dead_end_rate", 0.0))
	misattribution_active = bool(d.get("misattribution_active", false))
	alert_fatigue_active = bool(d.get("alert_fatigue_active", false))
	d14_negation_count = int(d.get("d14_negation_count", 0))
	disinformation_action_ready = bool(d.get("disinformation_action_ready", false))
	clean_logs_event_cooldown = float(d.get("clean_logs_event_cooldown", 0.0))
	incoming_adversary_action = str(d.get("incoming_adversary_action", ""))
