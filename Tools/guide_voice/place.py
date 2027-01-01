# puts the cut sentences into the game: general ones first (pack a), then things, numbers and pets, letters and cars
import json,os,shutil
from cutw import PART,ch,h
D='bimi/Assets/Resources/GuideVoice'; os.makedirs(D,exist_ok=True); n=0; miss=[]
for r,p in zip(('r0','r1','r2','r3','r4','r5','r6','r7','r8'),'aabcdabbb'):
    for c in PART[r]:
        for k in ch[c]:
            f=f'julia/wav/{h(k)}.wav'
            if os.path.exists(f): shutil.copyfile(f,f'{D}/{p}_{h(k)}.wav'); n+=1
            else: miss.append(k)
print(n,'placed,',len(miss),'missing')
