extends Resource
class_name ControlBranchState

## Global capability-driven control rate and drifting actual (GDD §2.2).
## Mirrors SpreadBranchState: ceiling from upgrades; actual approaches ceiling each tick.

var control_rate_ceiling: float = 0.0
var actual_control_rate: float = 0.0


func reset() -> void:
	control_rate_ceiling = 0.0
	actual_control_rate = 0.0
