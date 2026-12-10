from pathlib import Path
import os, subprocess, sys, time

root = Path(__file__).parent
ffmpeg = next((root / 'recording-tools/imageio_ffmpeg/binaries').glob('*.exe'))
mode = sys.argv[1]
env = dict(os.environ)
if mode == 'smoke':
    command = [os.environ.get('CRYNXSOFT_CHECK_EXE', str(root / 'release/Crynxsoft_Windows_x64/Crynxsoft.exe'))]
    env.pop('DOTNET_ROOT', None)
    env.pop('DOTNET_ROOT_X64', None)
    env['PATH'] = os.environ['SystemRoot'] + '\\System32;' + os.environ['SystemRoot']
    duration = 4
    output = root / 'capture-test.mp4'
else:
    env['DOTNET_ROOT'] = str(root.parent / 'dotnet-sdk')
    command = [str(root / 'isolated-source/checks/bin/Release/net11.0/Crynxsoft.Checks.exe'),
               '--record-demo', str(root / 'verification/recording')]
    duration = 130
    output = root / 'Video.mp4'

with (root / f'verification/{mode}-game.txt').open('w', encoding='utf-8') as log:
    game = subprocess.Popen(command, cwd=root / 'verification', env=env, stdout=log, stderr=subprocess.STDOUT)
    try:
        time.sleep(2)
        for attempt in range(15):
            with (root / f'verification/{mode}-ffmpeg.txt').open('w', encoding='utf-8') as video_log:
                capture = subprocess.run([str(ffmpeg), '-hide_banner', '-y', '-f', 'gdigrab', '-draw_mouse', '0',
                    '-framerate', '30', '-i', 'title=Crynxsoft', '-t', str(duration), '-an', '-c:v', 'libx264',
                    '-preset', 'veryfast', '-crf', '20', '-vf', 'crop=1280:720:0:0', '-pix_fmt', 'yuv420p', '-movflags', '+faststart',
                    str(output)], stdout=video_log, stderr=subprocess.STDOUT)
            if capture.returncode == 0 or game.poll() is not None:
                break
            if "Can't find window" not in (root / f'verification/{mode}-ffmpeg.txt').read_text(encoding='utf-8'):
                break
            time.sleep(1)
        print('Capture exit:', capture.returncode, flush=True)
        if capture.returncode:
            print((root / f'verification/{mode}-ffmpeg.txt').read_text(encoding='utf-8')[-2500:])
            sys.exit(capture.returncode)
        if mode != 'smoke':
            game.wait(timeout=45)
            print('Game exit:', game.returncode, flush=True)
        print('Video:', output, output.stat().st_size, flush=True)
    finally:
        if game.poll() is None:
            game.terminate()
            game.wait(timeout=10)
