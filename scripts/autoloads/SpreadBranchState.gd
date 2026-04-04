extends Resource
class_name SpreadBranchState

var spread_rate_ceiling: float = 0.0
var actual_spread_rate: float = 0.0

func reset(base_rate: float) -> void:
	spread_rate_ceiling = base_rate
	actual_spread_rate = base_rate


func to_dict() -> Dictionary:
	return {
		"spread_rate_ceiling": spread_rate_ceiling,
		"actual_spread_rate": actual_spread_rate,
	}

func from_dict(d: Dictionary) -> void:
	spread_rate_ceiling = float(d.get("spread_rate_ceiling", 0.0))
	actual_spread_rate = float(d.get("actual_spread_rate", 0.0))
