extends Resource
class_name AdversaryRuntimeState

# --- Adversary Runtime State (GDD §4.3) ---
var adversary_actions_taken: Dictionary = {}
# Schema: country_id → Array[String] (action ids fired at least once for that country).
# Updated by AdversaryEngine when an action fires. Used for one-shot tracking.
var adversary_random_bonuses: Dictionary = {}
# Schema: "action_id:country_id" → float (accumulated bonus).
# +0.01 on failed condition_random when random_increase_flag is true. Reset to 0 on fire.
var adversary_disabled: Dictionary = {}
# Schema: country_id → bool.
# Set true by AdversaryEngine when IC collapse fires disable_adversary effect (§4.3).
# Countries with true are excluded from per-country tick evaluation.

func reset() -> void:
	adversary_actions_taken = {}
	adversary_random_bonuses = {}
	adversary_disabled = {}
