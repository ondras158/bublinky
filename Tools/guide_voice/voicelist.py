# Every sentence Bublinka can say, in Slovak: voicelist.py -> voice.json (list of sentences)
import re,glob,json,sys
EXTRA=['Pozeraj sa, ako sa píše!','Pozeraj sa!','Keď budeš chcieť, ťukni na Pokračovať.','Kde je čí tieň?','Pyramída!','Vedierko!','Topánky!','Kocky!','Tričko!','Hnedá!'] # said too, found by hand
R='bimi/Assets/Scripts/'; src={f.replace('\\','/')[len(R):]:open(f,encoding='utf-8-sig').read() for f in glob.glob(R+'**/*.cs',recursive=True)}
L=src['Shared/Lang.cs']; d={l.split('=',1)[0]:l.split('=',1)[1].strip() for l in L.split('const string SK = @"')[1].split('";')[0].split('\n') if '=' in l}
P=[(re.compile('^'+a.lstrip('^').rstrip('$')+'$'),b) for a,b in re.findall(r'P\(@"((?:[^"])*)",\s*"([^"]*)"',L)]
def full(s):
    if not s: return None
    if s in d: return d[s]
    if s[0].isupper() and s[0].lower()+s[1:] in d: r=d[s[0].lower()+s[1:]]; return r[0].upper()+r[1:]
    if len(s)>2 and s[-1] in '.!?':
        r=full(s[:-1])
        if r is not None: return r+s[-1]
    for p,to in P:
        m=p.match(s)
        if m:
            for i,g in enumerate(m.groups()): to=to.replace('{%d}'%(i+1),full(g) or g)
            return to
SP=lambda s: re.split(r'(?<=[.!?])\s+',s)
def T(s):
    s=s.strip()
    if s in d: return d[s]
    p=SP(s); return ' '.join(full(q) or q for q in p)
cz=[]; add=lambda *a: cz.extend(a); sk=[]
EM=r'"([^\x00-\x7f][^"]{0,4})"'; nm=set()
def names(f,pat): return list(dict.fromkeys(x if isinstance(x,str) else x[-1] for x in re.findall(pat,src[f])))
def block(f,key,end='};'): t=src[f]; i=t.index(key); return t[i:t.index(end,i)]
animals=re.findall(r'A\("[^"]+", "([^"]+)"',block('Shared/G.cs','AnimalDef[] ANIMALS =','\n        };')); kinds=list(dict.fromkeys(re.findall(r'name = "([^"]+)"',block('Shared/G.cs','KINDS ='))))
art=[v for k,v in re.findall(EM+r'\s*\]?\s*[,=]\s*"([^"]+)"',block('Shared/Shell.cs','ART_BY_EMOJI = '))]
pets=re.findall(r'n = "([^"]+)", g = "(\w)"',block('Shared/PetArt.cs','PETS ='))+re.findall(r'P\("[^"]+", "([^"]+)", "(\w)"',src['Games/Doctor.cs'])
NUM=["nula","jedna","dvě","tři","čtyři","pět","šest","sedm","osm","devět","deset","jedenáct","dvanáct","třináct","čtrnáct","patnáct"]; ACC=["červenou","žlutou","zelenou","modrou","růžovou","fialovou","oranžovou"]
# 1. whole sentences written in the games
for f,t in src.items():
    if not (f.startswith('Games/') or f in('Shared/G.cs','Shared/Shell.cs','Shared/TripArt.cs','Shared/BusArt.cs')) or f in('Games/Phone.cs',): continue
    t=re.sub(r'//[^\n]*','',t); t=re.sub(r'\bL\(".*?"\)','',t) if f=='Games/LetterGames.cs' else t
    for s in re.findall(r'"((?:[^"\\\n])*)"',t):
        if re.match(r'^[A-ZÁČĎÉĚÍŇÓŘŠŤÚŽ]',s) and s[-1] in '.!?' and len(s)>3 and not re.search(r'[{}_=;]',s) and re.search('[a-zá-ž]{2}',s): add(s)
# 2. names of things
for f in ('Shared/G.cs','Shared/PetArt.cs','Games/Animals.cs','Games/Cars.cs','Games/DrawLearnArt.cs','Games/Shadows.cs','Games/SortCakeGarden.cs','Games/Snowman.cs','Games/Dress.cs','Games/Music.cs','Games/Peek.cs','Games/DotsBath.cs','Games/PaintMemoryCount.cs','Games/ShadowsPuzzleWash.cs','Games/Brands.cs'):
    for s in re.findall(r'\b(?:n|name) = "([^"]+)"',src[f]): nm.add(s)
    for k,s in re.findall(EM+r', "([A-Za-zÁ-ž][^"]+)"',src[f]): nm.add(s)
nm|=set(art)|{n for n,g in pets}|set(re.findall(EM+r', "([^"]+)"',src['Games/Ride.cs'])and[b for a,b in re.findall(EM+r', "([^"]+)"',src['Games/Ride.cs'])])|set(re.findall(r'name = "([^"]+)"',src['Games/Ride.cs']))
nm|=set(re.findall(r'"([^"]+)"',block('Shared/ToonCar.cs','NAMES ='))); nm|={b for a,b in re.findall(r'\{ "(\w+)", "([^"]+)" \}',block('Shared/Shell.cs','GAME_NAMES ='))}
nm|={re.sub(r'^\w',lambda m:m[0].upper(),x) for x in kinds+NUM}; shapes=["kolečko","hvězdička","trojúhelník","čtvereček","srdíčko"]; nm|=set(shapes)|set(ACC and [])
EN=re.compile(r'(Twinkle|Mary|Row,|London|Wheels)')
for n in nm:
    if len(n)>1: add(n[0].upper()+n[1:]+'!')
# 3. put together
for x in kinds+shapes: add('Kde je '+x+'?','To je '+x+'.')
for x in ACC: add('Vybarvi '+x+'!','Příšerka chce '+x+'!','Namíchej '+x+'!')
mix=re.findall(r'P\("(\w)", "(\w)", "(\w)"',''); 
for a,b,c in (('žlutá','modrá','zelená'),('červená','žlutá','oranžová'),('červená','modrá','fialová'),('červená','bílá','růžová')): 
    for u,v in ((a,b),(b,a)): add(u.capitalize()+' a '+v+' je '+c+'!')
COMMON=re.findall(r'"([^"]+)"',block('Games/Brands.cs','COMMON ='))
brands=re.findall(r'\("([^"]+)", "([^"]+)"\)',block('Games/Brands.cs','BRANDS =','}.')); tts={}
for x,y in brands:
    sk+=[x+'!']+(['Kde je '+x+'?'] if x in COMMON else []); tts[('kde je '+x+'?').lower()]='Kde je '+y+'?'; tts[x.lower()]=y+'!'
sk+=['Nalep značku','Počúvaj:','Teraz zahráme','Krásne písmenko','Takto sa píše']
peek=set(re.findall(r'n = "([^"]+)"',src['Games/Peek.cs']))|{b for a,b in re.findall(EM+r', "([^"]+)"',src['Games/Peek.cs'])}
for x in set(animals)|peek|{'Kravička'}: add('Kde je '+x+'?')
for n in range(11): add('Kde je číslo '+NUM[n]+'?','To je číslo '+NUM[n]+'.')
for n in range(1,16): add('Teď '+NUM[n]+'.')
for n in range(3,8): add('Postav věž z %d kostek!'%n)
cg=src['Games/CountGames.cs']
for x in re.findall(r'few = "([^"]+)", place',cg): add('Spočítej '+x+'!')
for a,b,c in re.findall(r'one = "([^"]+)", few = "([^"]+)", many = "([^"]+)"',cg):
    for n in range(1,6): add('Dej mi %d %s!'%(n,a if n==1 else b if n<5 else c))
add('Zkus je spočítat.')
D=[(' má bouli na hlavě.'),(' má odřené koleno.'),(' má bolavé bříško.')]
for n,g in pets:
    add(n+' je '+{'f':'nemocná','n':'nemocné'}.get(g,'nemocný')+'.'); [add(n+x) for x in D]
for n,g in pets[:8]: add(n+' se '+{'f':'válela','n':'válelo'}.get(g,'válel')+' v blátě!')
for n,acc in re.findall(r'n = "([^"]+)", food = "[^"]*", acc = "([^"]+)"',src['Games/Animals.cs']): add(n+' má hlad.',n+' papá '+acc+'.')
for x in ('červená','modrá','žlutá','zelená'): add('Tahle krabice je '+x+'.')
sc=src['Games/SortCakeGarden.cs']; cats=block('Games/SortCakeGarden.cs','CATS =','\n        };')
for x in re.findall(r'\bn = "([^"]+)"',cats): add('Sem patří '+x+'.')
for a,x in re.findall(EM+r', "([^"]+)"',cats): add(x+' sem nepatří.')
songs=re.findall(r'name = "([^"]+)"',block('Games/Music.cs','SONGS =','\n        };'))
for x in songs: add(x+'!')
dl=src['Games/DrawLearnArt.cs']; accs=set(re.findall(r'acc = "([^"]+)"',dl+src['Games/DrawLearn.cs']))
for x in accs: add('Nakreslíme '+x+'.')
lt=re.findall(r'\n\s+\("(\w)", "([^"]+)", "',dl); print('drawn letters',len(lt),lt[:4])
for c,w in lt: add('Písmenko '+c+'.',c+' jako '+w+'!')
# letters: already in both languages
lg=src['Games/LetterGames.cs']; words=re.findall(r'\bA\("[^"]+", "([^"]+)", "',lg)
print('words',len(words),words[:5]); first=sorted({w[0].upper() for w in words})
for w in words: sk+=[w[0].upper()+' ako '+w+'!','Na čo sa začína '+w+'?']
for c in first: sk+=['Napíš písmenko %s!'%c,'Kde je písmenko %s?'%c,'Čo sa začína na %s?'%c,]
for c in 'AÁÄBCČDĎEÉFGHIÍJKLĽMNŇOÓÔPQRSŠTŤUÚVWXYÝZŽ': sk+=[c+'!']
sk+=['Ako sa voláš?','Zlož svoje meno!','A ešte raz!','Ahoj!','Áno!','Výborne!','Hurá!']
# cooking: "Medveď" + "a panda" + "si dajú pizzu!"
ck=src['Games/Cook.cs']
for n,g in pets[:8]+[('Tučňák','m'),('Opička','f'),('Lev','m')]: sk+=[T(n),'a '+T(n)]
dishes=set(re.findall(r'dishName = "([^"]+)"',ck)); print('dishes',dishes)
for x in dishes: q=T('Pejsek a Panda si dají '+x+'!'); sk+=[q[q.index('si dajú'):]]; q=T('Pejsek si dá '+x+'!'); sk+=[q[q.index('si dá'):]]
sent=[]
for s in cz: sent+=SP(T(s))
sent+=[q for s in sk for q in SP(s)]
key=lambda s: s.lower().rstrip('.!')
out={}
for s in sent:
    s=s.strip()
    if len(key(s))<1 or '{' in s or re.search('[\U0001F000-\U0001FFFF]',s) or 'blocks' in s.lower() or s.startswith(('Kde je čí','bucket','Bucket')) or s in('Rings!','Dinosaurus.'): continue
    out.setdefault(key(s),s)

LET=dict(zip('A B C Č D Ď E F G H I J K L Ľ M N Ň O P Q R S Š T Ť U V W X Y Z Ž Á Ä É Í Ó Ô Ú Ý'.split(),'A|Bé|Cé|Čé|Dé|Ďé|E|Ef|Gé|Há|I|Jé|Ká|El|Eľ|Em|En|Eň|O|Pé|Kvé|Er|Es|Eš|Té|Ťé|U|Vé|Dvojité vé|Iks|Ypsilon|Zet|Žet|Dlhé á|Široké e|Dlhé é|Dlhé í|Dlhé ó|Ô|Dlhé ú|Dlhé ypsilon'.split('|')))
G={'banán':'m','banány':'m','keksík':'m','keksíky':'m','jabĺčko':'n','jabĺčka':'n'}
def spoken(v):
    m=re.match(r'^Daj mi (\d) (.+)!$',v)
    if m:
        g=G.get(m[2],'f'); n=int(m[1]); w={1:{'m':'jeden','n':'jedno','f':'jednu'}[g],2:'dva' if g=='m' else 'dve',3:'tri',4:'štyri',5:'päť'}[n]; return 'Daj mi '+w+' '+m[2]+'!'
    v=re.sub(r'z (\d) kociek',lambda m:'z '+['troch','štyroch','piatich','šiestich','siedmich'][int(m[1])-3]+' kociek',v)
    v=re.sub(r'^(\w)( ako .*|[!.])$',lambda m:LET.get(m[1],m[1])+m[2],v); v=re.sub(r'^(Písmenko|Kde je písmenko|Napíš písmenko|Čo sa začína na) (\w)([.!?])$',lambda m:m[1]+' '+LET.get(m[2],m[2]).lower()+m[3],v); return v
out={k:spoken(tts.get(k,v)) for k,v in out.items()}
json.dump(out,open('voice.json','w',encoding='utf-8'),ensure_ascii=False,indent=0)
print(len(out),'sentences',sum(map(len,out.values())),'characters')
if len(sys.argv)>1: print('\n'.join(sorted(out.values())))
