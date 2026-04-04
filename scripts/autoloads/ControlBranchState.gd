extends Resource
class_name ControlBranchState

## Global capability-driven control rate and drifting actual (GDD §2.2).
## Mirrors SpreadBranchState: ceiling from upgrades; actual approaches ceiling each tick.

var control_rate_ceiling: float = 0.0
var actual_control_rate: float = 0.0


func reset() -> void:
	control_rate_ceiling = 0.0
	actual_control_rate = 0.0


func to_dict() -> Dictionary:
	return {
		"control_rate_ceiling": control_rate_ceiling,
		"actual_control_rate": actual_control_rate,
	}

func from_dict(d: Dictionary) -> void:
	control_rate_ceiling = float(d.get("control_rate_ceiling", 0.0))
	actual_control_rate = float(d.get("actual_control_rate", 0.0))
