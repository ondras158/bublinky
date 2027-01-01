# cuts recordings into sentences by the word times (julia/rN.words, rN.pcm, rN.env); checks that every sentence was really said
import json,sys,re,difflib,unicodedata,array,wave,os
F=221/44100; d=json.load(open('julia/voice.json',encoding='utf-8')); ch=json.load(open('julia/chunks.json',encoding='utf-8'))
PART={'r0':[0],'r1':[1,2,3],'r2':[4,5,6],'r3':[7,8,9],'r4':[10,11,12,13],'r5':[14],'r6':[15],'r7':[16],'r8':[17]}
def norm(s): return re.sub(r'\W+','',s.lower())
def bare(s): return ''.join(c for c in unicodedata.normalize('NFD',s) if not unicodedata.combining(c))
def h(k):
    x=2166136261
    for b in k.encode(): x=((x^b)*16777619)&0xffffffff
    return '%08x'%x
def run(r):
    ws=[w for w in json.load(open(f'julia/{r}.words',encoding='utf-8'))['words'] if w.get('type','word')=='word' and norm(w['text'])]
    env=json.load(open(f'julia/{r}.env')); ks=[k for c in PART[r] for k in ch[c]]
    want=[(i,norm(t)) for i,k in enumerate(ks) for t in d[k].split() if norm(t)]
    a=[bare(t) for _,t in want]; b=[bare(norm(w['text'])) for w in ws]
    m=difflib.SequenceMatcher(None,a,b,autojunk=False); hit={}; bad=set()
    for op,i1,i2,j1,j2 in m.get_opcodes():
        if op=='equal':
            for q in range(i2-i1): hit[i1+q]=j1+q
        else:
            for q in range(i1,i2): bad.add(want[q][0])
            # misheard words: share the times when the numbers are the same
            if i2-i1==j2-j1:
                for q in range(i2-i1): hit[i1+q]=j1+q
            elif i2>i1 and j2>j1: hit[i1]=j1; hit[i2-1]=j2-1
    sp={}
    for q,(i,_) in enumerate(want):
        if q in hit: w=ws[hit[q]]; s=sp.setdefault(i,[1e9,0,0]); s[2]=max(s[2],w['start']); s[0]=min(s[0],w['start']); s[1]=max(s[1],w['end'])
    said={}
    for q,(i,_) in enumerate(want): said.setdefault(i,[]).append(ws[hit[q]]['text'] if q in hit else '-')
    cut=[0]
    def quiet(x,y):
        lo=max(0,int(x/F)); hi=min(len(env),max(lo+4,int(y/F))); best=(-1e9,0)
        # middle of the longest quiet stretch
        i=lo; res=None
        while i<hi:
            if env[i]<-38:
                j=i
                while j<len(env) and env[j]<-38: j+=1
                i0=i
                while i0>0 and env[i0-1]<-38: i0-=1
                if res is None or j-i0>res[1]-res[0]: res=(i0,j)
                i=j
            i+=1
        return res
    out=[]; N=len(ks); gaps=[]
    for i in range(N-1):
        if i in sp and i+1 in sp: gaps.append(quiet(sp[i][2]+.13,sp[i+1][0]+.17))
        else: gaps.append(None)
    for i,k in enumerate(ks):
        g0=gaps[i-1] if i else (0,0); g1=gaps[i] if i<N-1 else (len(env),len(env))
        if i==0: 
            q=0
            while env[q]<-38: q+=1
            g0=(0,q)
        if i==N-1:
            q=len(env)
            while env[q-1]<-38: q-=1
            g1=(q,len(env))
        if not g0 or not g1: out.append((k,None,None,'no pause')); continue
        note=''
        if i in bad: note='heard: '+' '.join(said[i])
        if min(g0[1]-g0[0] if i else 99,g1[1]-g1[0] if i<N-1 else 99)*F<.07: note+=' short pause'
        out.append((k,g0,g1,note))
    if r=='r4' and 'a' in ks:
        from seg import segs   # the alphabet: one sound for each letter
        i0,i1=ks.index('a'),ks.index('ako sa voláš?'); A=out[i0][1][1]; B=out[i1][1][0]; g=[(A+x,A+y) for x,y in segs(env[A:B],-40,.12,.03)]
        assert len(g)==i1-i0
        for q in range(len(g)): out[i0+q]=(ks[i0+q],out[i0][1] if q==0 else (g[q-1][1],g[q][0]),out[i1][1] if q==len(g)-1 else (g[q][1],g[q+1][0]),'')
    return ks,out
def save(r,out,dst):
    pcm=array.array('h'); pcm.frombytes(open(f'julia/{r}.pcm','rb').read()); os.makedirs(dst,exist_ok=True); L={}
    for k,g0,g1,_ in out:
        if g0 is None: continue
        a=int(max(g0[1]*F-min(.05,(g0[1]-g0[0])*F*.45),0)*44100); b=int((g1[0]*F+min(.13,(g1[1]-g1[0])*F*.6))*44100); x=pcm[a:b]
        # even loudness: the loud tenth of the sentence to -15 dB, no clipping
        n=2205; r_=sorted((sum(v*v for v in x[i:i+n])/n)**.5 for i in range(0,max(1,len(x)-n),n)); top=r_[int(len(r_)*.8)] or 1; pk=max(max(x),-min(x)) or 1
        f=min(5200/top,31000/pk,3.5); fi=132; fo=1100
        y=array.array('h',(int(v*f*min(1,i/fi,(len(x)-1-i)/fo)) for i,v in enumerate(x)))
        w=wave.open(f'{dst}/{h(k)}.wav','wb'); w.setparams((1,2,44100,0,'NONE','')); w.writeframes(y.tobytes()); w.close(); L[k]=len(y)/44100
    return L
if __name__=='__main__':
    sys.stdout.reconfigure(encoding='utf-8')
    for r in sys.argv[1:]:
        ks,out=run(r); bad=[(k,n) for k,_,_,n in out if n]; print(r,len(ks),'sentences, to look at:',len(bad))
        for k,n in bad: print('   ',d[k],'|',n)
        L=save(r,out,'julia/wav'); print('   length',round(sum(L.values())),'s, longest',max(L,key=L.get),round(max(L.values()),1))
