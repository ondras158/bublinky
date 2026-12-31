# decodes julia/pNN.mp3 to 16-bit mono 44100 (pNN.pcm) with loudness per 5 ms (pNN.env), in a hidden muted browser
import sys,os,json,threading,subprocess,tempfile,shutil,time
from http.server import ThreadingHTTPServer,SimpleHTTPRequestHandler
D=os.path.abspath('julia'); names=sys.argv[1:]; done=threading.Event()
PAGE='''<script>(async()=>{for(const n of %s){const b=await(await fetch(n+'.mp3')).arrayBuffer(),a=await new OfflineAudioContext(1,1,44100).decodeAudioData(b);
const L=a.length,o=new Int16Array(L),f=new Float32Array(L);for(let c=0;c<a.numberOfChannels;c++){const d=a.getChannelData(c);for(let i=0;i<L;i++)f[i]+=d[i]/a.numberOfChannels}
const e=[];let s=0,k=0;for(let i=0;i<L;i++){o[i]=Math.max(-32768,Math.min(32767,f[i]*32767));s+=f[i]*f[i];if(++k==220.5*1||k==221){e.push(+(10*Math.log10(s/k+1e-10)).toFixed(1));s=k=0}}
await fetch(n+'.pcm',{method:'POST',body:o});await fetch(n+'.env',{method:'POST',body:JSON.stringify(e)})}await fetch('end',{method:'POST',body:'1'})})()</script>'''%json.dumps(names)
class H(SimpleHTTPRequestHandler):
    def __init__(s,*a): super().__init__(*a,directory=D)
    def log_message(s,*a): pass
    def do_GET(s):
        if s.path=='/x.html': b=PAGE.encode(); s.send_response(200); s.send_header('Content-Type','text/html'); s.end_headers(); s.wfile.write(b)
        else: super().do_GET()
    def do_POST(s):
        b=s.rfile.read(int(s.headers['Content-Length'])); n=os.path.basename(s.path)
        if n=='end': done.set()
        else: open(os.path.join(D,n),'wb').write(b)
        s.send_response(200); s.send_header('Content-Length','0'); s.end_headers()
v=ThreadingHTTPServer(('127.0.0.1',8773),H); threading.Thread(target=v.serve_forever,daemon=True).start()
t=tempfile.mkdtemp(); c=subprocess.Popen([r"C:\Program Files\Google\Chrome\Application\chrome.exe","--headless=new","--mute-audio","--user-data-dir="+t,"http://127.0.0.1:8773/x.html"],creationflags=0x4000)
print('decoded',done.wait(100)); subprocess.run(["taskkill","/T","/F","/PID",str(c.pid)],capture_output=True); time.sleep(1); shutil.rmtree(t,ignore_errors=True)
