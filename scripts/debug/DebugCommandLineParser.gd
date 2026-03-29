class_name DebugCommandLineParser
extends RefCounted
## Splits a command line on whitespace. No quote handling in v1.


static func tokenise(line: String) -> PackedStringArray:
	var stripped: String = line.strip_edges()
	if stripped.is_empty():
		return PackedStringArray()
	return stripped.split(" ", false)
