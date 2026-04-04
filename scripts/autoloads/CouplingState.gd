extends Resource
class_name CouplingState

# --- Coupling System (GDD §3.5) ---
# Placement in the wider system hierarchy is TBD.
# coupling_coefficient is a derived value recalculated each tick by ResourceEngine:
#   (economic_branch_progress + comms_branch_progress) / 200
# economic_branch_progress and comms_branch_progress are also derived each tick:
#   economic_branch_progress = (financial_infiltration_pct + economic_control_pct) / 2
#   comms_branch_progress    = (comms_infiltration_pct + comms_control_pct) / 2
# GameState owns the stored scalars; ResourceEngine is the sole writer each tick.

var coupling_coefficient: float = 0.0
# Derived: (economic_branch_progress + comms_branch_progress) / 200. Range 0.0–1.0.
var economic_branch_progress: float = 0.0
# Derived: average of financial_infiltration_pct and economic_control_pct.
var comms_branch_progress: float = 0.0
# Derived: average of comms_infiltration_pct and comms_control_pct.
var unified_threat_response_active: bool = false
# Set true by AdversaryEngine when coupling_coefficient >= 0.6 (GDD §3.5 UTR unlock). [UTR-V1-REMOVED]
var utr_event_cooldown: float = 0.0
# Pacing for periodic UTR rolls and events. Written by AdversaryEngine. [UTR-V1-REMOVED]
var self_isolated_countries: Array = []
# Country ids currently self-isolated. [COUNTRY-DESIGN-PENDING]
# Populated by adversary self_isolate effect (duration BALANCE-TBD turns).
var formal_review_countries: Array = []
# Country ids under Formal Review (GDD §6.6 / §9.5 map outline). Mutators emit formal_review_state_changed.

func reset() -> void:
	coupling_coefficient = 0.0
	economic_branch_progress = 0.0
	comms_branch_progress = 0.0
	unified_threat_response_active = false
	utr_event_cooldown = 0.0
	self_isolated_countries = []
	formal_review_countries = []


func to_dict() -> Dictionary:
	return {
		"coupling_coefficient": coupling_coefficient,
		"economic_branch_progress": economic_branch_progress,
		"comms_branch_progress": comms_branch_progress,
		"unified_threat_response_active": unified_threat_response_active,
		"utr_event_cooldown": utr_event_cooldown,
		"self_isolated_countries": self_isolated_countries.duplicate(),
		"formal_review_countries": formal_review_countries.duplicate(),
	}

func from_dict(d: Dictionary) -> void:
	coupling_coefficient = float(d.get("coupling_coefficient", 0.0))
	economic_branch_progress = float(d.get("economic_branch_progress", 0.0))
	comms_branch_progress = float(d.get("comms_branch_progress", 0.0))
	unified_threat_response_active = bool(d.get("unified_threat_response_active", false))
	utr_event_cooldown = float(d.get("utr_event_cooldown", 0.0))
	self_isolated_countries = d.get("self_isolated_countries", []).duplicate()
	formal_review_countries = d.get("formal_review_countries", []).duplicate()
