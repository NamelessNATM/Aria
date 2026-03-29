extends Resource
class_name SpreadBranchState

var spread_rate_ceiling: float = 0.0
var actual_spread_rate: float = 0.0

func reset(base_rate: float) -> void:
	spread_rate_ceiling = base_rate
	actual_spread_rate = base_rate
