import json,sys
F=221/44100
def segs(env,thr,gap,mn=.05):
    out=[];st=None;q=0;n=int(gap/F)
    for i,e in enumerate(env):
        if e>thr:
            if st is None: st=i
            last=i
        elif st is not None and i-last>n: out.append([st,last+1]); st=None
    if st is not None: out.append([st,last+1])
    return [s for s in out if (s[1]-s[0])*F>mn]
if __name__=='__main__':
    env=json.load(open('julia/%s.env'%sys.argv[1]))
    s=sorted(env); print('median',s[len(s)//2],'p10',s[len(s)//10],'max',s[-1])
    for thr in (-50,-45,-40):
        for g in (.08,.12,.16,.2,.25,.3,.4): print(thr,g,len(segs(env,thr,g)))
