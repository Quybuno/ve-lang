extends SceneTree
var f := 0
var main
func _init():
	main = load("res://scenes/main.tscn").instantiate()
	root.add_child.call_deferred(main)
func key(k):
	var e := InputEventKey.new()
	e.physical_keycode = k
	e.keycode = k
	e.pressed = true
	Input.parse_input_event(e)
	var r := e.duplicate()
	r.pressed = false
	Input.parse_input_event(r)
func _process(_d):
	f += 1
	var mode := OS.get_environment("CHUP")
	if mode == "gio" and f == 60: key(KEY_E)
	if mode == "so" and f == 60: key(KEY_J)
	if f == 120:
		root.get_texture().get_image().save_png("/tmp/w/chup_%s.png" % mode)
		quit()
	return false
