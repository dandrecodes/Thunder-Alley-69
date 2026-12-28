# Run with Godot .NET from Game using --headless --script ../Tests/EnginePlayback.gd
extends SceneTree

var capture := AudioEffectCapture.new()
var bench: Control
var player: AudioStreamPlayer
var failed := false
var output_dir := ""

func _initialize() -> void:
    _run.call_deferred()

func check(ok: bool, message: String) -> void:
    if not ok:
        failed = true
        push_error(message)

func key(code: Key, down := true) -> void:
    var event := InputEventKey.new()
    event.keycode = code
    event.pressed = down
    Input.parse_input_event(event)

func tap(code: Key) -> void:
    key(code)
    key(code, false)

func hold_rev(down: bool) -> void:
    for node in bench.get_children():
        if node is Button and node.text.begins_with("Hold to rev"):
            var point: Vector2 = node.get_global_rect().get_center()
            var motion := InputEventMouseMotion.new()
            motion.position = point
            root.push_input(motion, true)
            var click := InputEventMouseButton.new()
            click.position = point
            click.button_index = MOUSE_BUTTON_LEFT
            click.pressed = down
            root.push_input(click, true)
            return
    check(false, "No throttle button")

func measure(label: String, duration: float, audible := true) -> float:
    capture.clear_buffer()
    await create_timer(duration).timeout
    var frames := capture.get_buffer(capture.get_frames_available())
    var energy := 0.0
    var peak := 0.0
    for frame in frames:
        energy += frame.length_squared()
        peak = maxf(peak, maxf(absf(frame.x), absf(frame.y)))
    var rms := sqrt(energy / max(1, frames.size() * 2))
    var skips: int = player.get_stream_playback().get_skips() if player.playing else 0
    print("%s   frames %d  rms %.5f  peak %.5f  skips %d" % [label, frames.size(), rms, peak, skips])
    check(frames.size() > 1000, label + " mixer capture was empty")
    check(peak < 1.0, label + " clipped")
    check(skips == 0, label + " playback underrun")
    check(rms > 0.001 if audible else rms < 0.00001, label + " unexpected audio level")
    if output_dir != "":
        await RenderingServer.frame_post_draw
        root.get_texture().get_image().save_png(output_dir.path_join(label + ".png"))
    return rms

func _run() -> void:
    for arg in OS.get_cmdline_user_args():
        if arg.begins_with("--photos="):
            output_dir = arg.trim_prefix("--photos=")
            DirAccess.make_dir_recursive_absolute(output_dir)
    print("Device ", AudioServer.get_driver_name(), " rate ", AudioServer.get_mix_rate(), " latency ", AudioServer.get_output_latency())
    capture.buffer_length = 3.0
    AudioServer.add_bus_effect(0, capture)
    AudioServer.set_bus_volume_db(0, -100.0) # Measure before the fader without playing on the user's speakers.
    bench = load("res://EngineBench.tscn").instantiate()
    root.add_child(bench)
    player = bench.get_node("EngineAudio")
    await create_timer(1.0).timeout
    if not player.playing:
        push_error("Engine player did not start")
        quit(1)
        return
    var idle := await measure("idle", .5)
    key(KEY_W)
    await create_timer(.4).timeout
    var rev := await measure("rev", .6)
    key(KEY_W, false)
    check(rev > idle * 1.25, "throttle did not raise the level")
    tap(KEY_C)
    await create_timer(.25).timeout
    await measure("engine-bay", .45)
    tap(KEY_C)
    await create_timer(.25).timeout
    await measure("cabin", .45)
    tap(KEY_C)
    tap(KEY_ENTER)
    await create_timer(1.1).timeout
    await measure("run", .55)
    tap(KEY_ENTER)
    tap(KEY_M)
    await create_timer(.35).timeout
    await measure("muted", .3, false)
    tap(KEY_M)
    await create_timer(.55).timeout
    await measure("resumed", .35)
    hold_rev(true)
    await create_timer(.4).timeout
    var pressed := await measure("mouse-rev", .6)
    hold_rev(false)
    check(pressed > idle * 1.25, "holding the throttle button did not raise the level")
    await create_timer(1.0).timeout
    var released := await measure("released", .3)
    check(released < pressed * .9, "releasing the throttle button did not lower the level")
    tap(KEY_E)
    await create_timer(.55).timeout
    await measure("swapped", .35)
    tap(KEY_B)
    tap(KEY_B)
    tap(KEY_B)
    await create_timer(.6).timeout
    await measure("modified", .4)
    tap(KEY_LEFT)
    await create_timer(.55).timeout
    await measure("new-car", .3)
    # Switch faster than a fresh engine can calibrate, then check the last selection.
    for i in range(5):
        tap(KEY_E if i % 2 == 0 else KEY_B)
        await create_timer(.035).timeout
    tap(KEY_M)
    await create_timer(.4).timeout
    await measure("muted-during-swap", .25, false)
    check(not player.playing, "engine worker still playing after mute")
    tap(KEY_M)
    await create_timer(.65).timeout
    await measure("quick-swaps", .4)
    bench.queue_free()
    await process_frame
    AudioServer.remove_bus_effect(0, AudioServer.get_bus_effect_count(0) - 1)
    capture = null
    await create_timer(.25).timeout
    print("Engine playback FAILED" if failed else "Engine playback passed")
    quit(1 if failed else 0)
