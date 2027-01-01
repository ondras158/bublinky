using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Display language. The game's own texts (and the keys of saved progress) are Czech; Slovak is the main language
    /// and is applied when a text is shown. Whole texts are looked up first, then sentence by sentence, then by pattern
    /// ("Kde je {x}?"), so sentences put together from words are translated too.</summary>
    public static class Lang
    {
        const string PREF = "bublinky-lang";
        public static bool sk = true;
        public static string Code => sk ? "SK" : "CZ";

        public static void Init() { sk = PlayerPrefs.GetString(PREF, "sk") != "cs"; }
        public static void Toggle() { sk = !sk; PlayerPrefs.SetString(PREF, sk ? "sk" : "cs"); PlayerPrefs.Save(); }

        static Dictionary<string, string> dict;
        static readonly Dictionary<string, string> cache = new Dictionary<string, string>();
        static readonly HashSet<string> done = new HashSet<string>(); // our own results: never translate them again
        static readonly Regex SENTENCE = new Regex(@"(?<=[.!?])\s+", RegexOptions.CultureInvariant);

        public static string T(string s)
        {
            if (!sk || s == null || s.Length < 2) return s;
            if (cache.TryGetValue(s, out var r)) return r;
            if (done.Contains(s)) return s;
            if (cache.Count > 3000) { cache.Clear(); done.Clear(); }
            string core = s.Trim();
            if (dict == null) Load();
            if (!dict.TryGetValue(core, out r))
            {
                // split first: a pattern must only ever see one sentence
                var parts = SENTENCE.Split(core);
                if (parts.Length > 1) { for (int i = 0; i < parts.Length; i++) parts[i] = Full(parts[i]) ?? parts[i]; r = string.Join(" ", parts); }
                else r = Full(core) ?? core;
            }
            if (core.Length != s.Length) r = s.Replace(core, r);
            cache[s] = r; done.Add(r);
            return r;
        }

        static string Word(string s) => Full(s) ?? s;

        static string Full(string s)
        {
            if (dict == null) Load();
            if (s.Length == 0) return null;
            if (dict.TryGetValue(s, out var r)) return r;
            if (char.IsUpper(s[0]) && dict.TryGetValue(char.ToLowerInvariant(s[0]) + s.Substring(1), out r)) return char.ToUpperInvariant(r[0]) + r.Substring(1);
            char last = s[s.Length - 1];
            if (s.Length > 2 && (last == '.' || last == '!' || last == '?')) { r = Full(s.Substring(0, s.Length - 1)); if (r != null) return r + last; }
            foreach (var (re, to) in PATTERNS)
            {
                var m = re.Match(s); if (!m.Success) continue;
                r = to; for (int g = 1; g < m.Groups.Count; g++) r = r.Replace("{" + g + "}", Word(m.Groups[g].Value));
                return r;
            }
            return null;
        }

        static (Regex, string) P(string re, string to) => (new Regex("^" + re + "$", RegexOptions.CultureInvariant), to);
        static readonly (Regex, string)[] PATTERNS =
        {
            P(@"(.+) a (.+) si dají (.+)", "{1} a {2} si dajú {3}"),
            P(@"(.+) si dá (.+)", "{1} si dá {2}"),
            P(@"(.+) se válel v blátě", "{1} sa váľal v blate"),
            P(@"(.+) se válela v blátě", "{1} sa váľala v blate"),
            P(@"(.+) se válelo v blátě", "{1} sa váľalo v blate"),
            P(@"(.+) má bouli na hlavě", "{1} má na hlave hrču"),
            P(@"(.+) má odřené koleno", "{1} má odreté koleno"),
            P(@"(.+) má bolavé bříško", "{1} má boľavé bruško"),
            P(@"(.+) je nemocný", "{1} je chorý"),
            P(@"(.+) je nemocná", "{1} je chorá"),
            P(@"(.+) je nemocné", "{1} je choré"),
            P(@"Namíchej (.+)", "Namiešaj {1}"),
            P(@"Vybarvi (.+)", "Vyfarbi {1}"),
            P(@"Příšerka chce (.+)", "Príšerka chce {1}"),
            P(@"(\S+) a (\S+) je (\S+)", "{1} a {2} je {3}"),
            P(@"Kde je číslo (.+)", "Kde je číslo {1}"),
            P(@"To je číslo (.+)", "To je číslo {1}"),
            P(@"Kde je (.+)", "Kde je {1}"),
            P(@"To je (.+)", "To je {1}"),
            P(@"Nalep značku (.+)", "Nalep značku {1}"),
            P(@"Ano, (.+)", "Áno, {1}"),
            P(@"Teď zahrajeme (.+)", "Teraz zahráme {1}"),
            P(@"Teď (.+)", "Teraz {1}"),
            P(@"Kolik je tu (.+)", "Koľko je tu {1}"),
            P(@"Spočítej (.+)", "Spočítaj {1}"),
            P(@"Dej mi (.+)", "Daj mi {1}"),
            P(@"Postav věž z (.+)", "Postav vežu z {1}"),
            P(@"(\d+) (\S+)", "{1} {2}"),
            P(@"(.+) má hlad", "{1} má hlad"),
            P(@"(.+) papá (.+)", "{1} papá {2}"),
            P(@"Nakreslíme (.+)", "Nakreslíme {1}"),
            P(@"Písmenko (.+)", "Písmenko {1}"),
            P(@"Krásné písmenko (.+)", "Krásne písmenko {1}"),
            P(@"Takhle se píše (.+)", "Takto sa píše {1}"),
            P(@"(.+) jako (.+)", "{1} ako {2}"),
            P(@"Tahle krabice je (.+)", "Táto krabica je {1}"),
            P(@"(.+) sem nepatří", "{1} sem nepatrí"),
            P(@"Sem patří (.+)", "Sem patrí {1}"),
            P(@"(.+) dort", "{1} torta"),
            P(@"Poslouchej: (.+)", "Počúvaj: {1}"),
        };

        static void Load()
        {
            dict = new Dictionary<string, string>();
            foreach (var line in SK.Split('\n'))
            {
                var l = line.Trim(); int i = l.IndexOf('=');
                if (i > 0) dict[l.Substring(0, i)] = l.Substring(i + 1);
            }
        }

        // Czech=Slovak, one per line. A capitalized or punctuated form is found through the plain one.
        const string SK = @"
Vaření=Varenie
Pizza=Pizza
Cukrárna=Cukráreň
Zmrzlina=Zmrzlina
Burger=Burger
Polévka=Polievka
Kouzelná kuchyně=Čarovná kuchyňa
Co budeme vařit?=Čo budeme variť?
pizzu=pizzu
dortík=tortu
palačinky=palacinky
zmrzlinu=zmrzlinu
nanuk=nanuk
hamburger=hamburger
polévku=polievku
lektvar=čarovný nápoj
Dej všechno do mísy!=Daj všetko do misky!
Zamíchej těsto!=Zamiešaj cesto!
Míchej, míchej!=Miešaj, miešaj!
Rozválej těsto!=Rozvaľkaj cesto!
Jeď prstem po čáře!=Choď prstom po čiare!
Namaž omáčku!=Natri omáčku!
Oloupej bramboru!=Ošúp zemiak!
Oloupej mrkev!=Ošúp mrkvu!
Oloupej okurku!=Ošúp uhorku!
Krájej! Ťukej na čáru.=Krájaj! Ťukaj na čiaru.
Ozdob pizzu!=Ozdob pizzu!
Ozdob dort!=Ozdob tortu!
Ozdob palačinky!=Ozdob palacinky!
Ozdob zmrzlinu!=Ozdob zmrzlinu!
Ozdob nanuk!=Ozdob nanuk!
Co dáme do polévky?=Čo dáme do polievky?
Chytej plamínky, ať se to upeče!=Chytaj plamienky, nech sa to upečie!
Chytej vločky, ať to zmrzne!=Chytaj vločky, nech to zamrzne!
Praskej bublinky, ať jsou hranolky zlaté!=Praskaj bublinky, nech sú hranolky zlaté!
Chytej plamínky, ať se to uvaří!=Chytaj plamienky, nech sa to uvarí!
Hoď ovoce do mixéru!=Hoď ovocie do mixéra!
Podrž tlačítko a mixuj!=Podrž tlačidlo a mixuj!
Podrž prst a naplň formičku!=Podrž prst a naplň formičku!
Dej tři kopečky do kornoutu!=Daj tri kopčeky do kornútka!
Hoď to do hrnce!=Hoď to do hrnca!
Zamíchej polévku!=Zamiešaj polievku!
Čáry máry! Zamíchej lektvar.=Čáry-máry! Zamiešaj čarovný nápoj.
Vyber dvě barvy!=Vyber dve farby!
Teď přidej kouzlo!=Teraz pridaj kúzlo!
Ťukni a nalij těsto na pánev!=Ťukni a nalej cesto na panvicu!
Ťukni a dej maso na pánev!=Ťukni a daj mäso na panvicu!
Teď to otoč! Ťukni.=Teraz to otoč! Ťukni.
Jakou polevu?=Akú polevu?
Slož hamburger!=Zlož hamburger!
Dobrou chuť! Nakrm hosta.=Dobrú chuť! Nakŕm hosťa.
Dobrou chuť! Nakrm hosty.=Dobrú chuť! Nakŕm hostí.
Dej mu ochutnat!=Daj mu ochutnať!
Páni! To je kouzlo!=Páni! To je kúzlo!
Mňam! To byla dobrota!=Mňam! To bola dobrota!
Jablíčko=Jabĺčko
Bonbon=Cukrík
Sušenka=Sušienka
Jahoda=Jahoda
Třešně=Čerešne
Med=Med
Mrkev=Mrkva
Hvězdička=Hviezdička
Balónek=Balónik
Banán=Banán
Veselá jízda=Veselá jazda
Kam pojedeme?=Kam pôjdeme?
Vyber si auto!=Vyber si auto!
Drž prst a jeď!=Drž prst a jazdi!
Juchú!=Juchú!
Hop!=Hop!
Hurá, jsme v cíli!=Hurá, sme v cieli!
Kde je čí stín?=Kde je čí tieň?
Louka=Lúka
Sladká země=Sladká krajina
Moře=More
Závodní auto=Pretekárske auto
Velká kola=Veľké kolesá
Zmrzlinové auto=Zmrzlinové auto
Kreslení=Kreslenie
Malování=Maľovanie
Autíčka=Autíčka
Značky aut=Značky áut
Lehké značky=Ľahké značky
Zvířátka=Zvieratká
Krmení=Kŕmenie
Pexeso=Pexeso
Kuk!=Kuk!
Koupání=Kúpanie
Myčka=Umyváreň
MYČKA=UMYVÁREŇ
Sněhulák=Snehuliak
Dort=Torta
Zahrádka=Záhradka
Oblékání=Obliekanie
Doktor=Doktor
Míchání=Miešanie
Vybarvi=Vyfarbi
Příšerka=Príšerka
Co si zahrajeme s barvami?=Čo si zahráme s farbami?
červenou=červenú
žlutou=žltú
zelenou=zelenú
modrou=modrú
růžovou=ružovú
fialovou=fialovú
oranžovou=oranžovú
Zamíchej to!=Zamiešaj to!
Mňam!=Mňam!
Děkuju!=Ďakujem!
Krk!=Grg!
Maluj prstem!=Maľuj prstom!
Barvičky=Farbičky
Uklízení=Upratovanie
Třídění=Triedenie
Počítání=Počítanie
Stíny=Tiene
Skládačka=Skladačka
Spoj tečky=Spoj bodky
Pro děti do 5 let. Nedá se prohrát. Za dokončené hry dítě sbírá nálepky. Domečkem vlevo nahoře se vrátíte do menu. Zvuk, hudba a nový papír fungují jen=Pre deti do 5 rokov. Nedá sa prehrať. Za dokončené hry dieťa zbiera nálepky. Domčekom vľavo hore sa vrátite do menu. Zvuk, hudba a nový papier fungujú len
po podržení.=po podržaní.
Zavřít=Zavrieť
Pro rodiče=Pre rodičov
Změnit jazyk na češtinu?=Zmeniť jazyk na češtinu?
Pro potvrzení vypočítejte příklad:=Na potvrdenie vypočítajte príklad:
Špatně, zkuste jiný příklad.=Nesprávne, skúste iný príklad.
Zrušit=Zrušiť
Za každou dokončenou hru přibude nová nálepka.=Za každú dokončenú hru pribudne nová nálepka.
Tahle hra ještě není hotová=Táto hra ešte nie je hotová
Do menu: ťukněte na domeček=Do menu: ťuknite na domček
Podržte pro nový papír=Podržte pre nový papier
Podržte: zvuky=Podržte: zvuky
Podržte: hudba=Podržte: hudba
Zvuky zapnuto=Zvuky zapnuté
Zvuky vypnuto=Zvuky vypnuté
Hudba zapnuto=Hudba zapnutá
Hudba vypnuto=Hudba vypnutá
POLICIE=POLÍCIA

Ano=Áno
Výborně=Výborne
Hurá=Hurá
Hotovo=Hotovo
Děkuju=Ďakujem
Mňam=Mňam
nula=nula
jedna=jeden
dvě=dva
tři=tri
čtyři=štyri
pět=päť
šest=šesť
sedm=sedem
osm=osem
devět=deväť
deset=desať
jedenáct=jedenásť
dvanáct=dvanásť
třináct=trinásť
čtrnáct=štrnásť
patnáct=pätnásť
červená=červená
oranžová=oranžová
žlutá=žltá
zelená=zelená
modrá=modrá
fialová=fialová
růžová=ružová
hnědá=hnedá
bílá=biela
duha=dúha
duhu=dúhu
kolečko=krúžok
hvězdička=hviezdička
trojúhelník=trojuholník
čtvereček=štvorček
srdíčko=srdiečko

Kravička=Kravička
Bú=Mú
Dává nám mléko.=Dáva nám mlieko.
Prasátko=Prasiatko
Chro chro=Kroch kroch
Rádo se válí v blátě.=Rado sa váľa v blate.
Ovečka=Ovečka
Má teplou vlnu.=Má teplú vlnu.
Kozička=Kozička
Má malou bradku.=Má malú briadku.
Slepička=Sliepočka
Kokodák=Kotkodák
Snáší vajíčka.=Znáša vajíčka.
Koník=Koník
Umí rychle běhat.=Vie rýchlo behať.
Pejsek=Psík
pejsek=psík
Haf haf=Hav hav
Hlídá domeček.=Stráži domček.
Kočička=Mačička
Chytá myšky.=Chytá myšky.
Kachnička=Kačička
Kvák kvák=Kač kač
Ráda plave na rybníku.=Rada pláva na rybníku.
Králíček=Králiček
Má dlouhé uši.=Má dlhé uši.
Sova=Sova
V noci nespí, hlídá les.=V noci nespí, stráži les.
Medvěd=Medveď
Má rád sladký med.=Má rád sladký med.
Ježek=Ježko
Má na zádech bodlinky.=Má na chrbte pichliače.
Veverka=Veverička
Schovává si oříšky.=Schováva si oriešky.
Liška=Líška
Má huňatý ocásek.=Má huňatý chvostík.
Vlk=Vlk
Vyje na měsíc.=Zavýja na mesiac.
Včelka=Včielka
Dělá sladký med.=Robí sladký med.
Myška=Myška
Má ráda sýr.=Má rada syr.
Slon=Slon
Má dlouhý chobot.=Má dlhý chobot.
Lev=Lev
Je král zvířat.=Je kráľ zvierat.
Opička=Opička
Ráda jí banány.=Rada je banány.
Žirafa=Žirafa
Má nejdelší krk.=Má najdlhší krk.
Má černobílé pruhy.=Má čiernobiele pruhy.
Tygr=Tiger
Má oranžové pruhy.=Má oranžové pruhy.
Hroch=Hroch
Rád se koupe ve vodě.=Rád sa kúpe vo vode.
Krokodýl=Krokodíl
Má velkou tlamu.=Má veľkú tlamu.
Rybička=Rybička
Dýchá pod vodou.=Dýcha pod vodou.
Žabka=Žabka
Skáče do vody.=Skáče do vody.
Chobotnice=Chobotnica
Má osm chapadel.=Má osem chápadiel.
Velryba=Veľryba
Je největší zvíře na světě.=Je najväčšie zviera na svete.
Želva=Korytnačka
Nosí domeček na zádech.=Nosí domček na chrbte.
Krab=Krab
Chodí bokem.=Chodí bokom.
Tučňák=Tučniak
Neumí létat, ale krásně plave.=Nevie lietať, ale krásne pláva.
Delfín=Delfín
Rád skáče nad vlny.=Rád skáče nad vlny.
Zajíček=Zajačik
Medvídek=Macko
Motýlek=Motýlik
Beruška=Lienka
Kuřátko=Kuriatko
Ptáček=Vtáčik
Dinosaurus=Dinosaurus
Na statku=Na farme
V lese=V lese
U vody=Pri vode

Co papá=Čo papá
Ne, to nepapá.=Nie, to nepapá.
kost=kosť
mlíčko=mliečko
mrkvičku=mrkvičku
banán=banán
sýr=syr
kukuřici=kukuricu
trávu=trávu
oříšek=oriešok
rybičku=rybičku
kytičku=kvietok

Hasiči=Hasiči
Sanitka=Sanitka
Policie=Polícia
Hú hú hú=Hú hú hú
Motorka=Motorka
Náklaďák=Nákladiak
Letadlo=Lietadlo
Vrtulník=Vrtuľník
Znáš všechna auta!=Poznáš všetky autá!

Drak=Šarkan
Domeček=Domček
Zmrzlina=Zmrzlina
Loďka=Loďka
Hříbek=Hríbik
Deštník=Dáždnik
Stromeček=Stromček
Jablko=Jablko
Sluníčko=Slniečko
Spoj tečky podle čísel.=Spoj bodky podľa čísel.
Začni jedničkou!=Začni jednotkou!
Umyjeme ho mýdlem.=Umyjeme ho mydlom.
Umyjeme ji mýdlem.=Umyjeme ju mydlom.
Samá pěna!=Samá pena!
Teď ji spláchneme sprchou.=Teraz ju spláchneme sprchou.
A teď vysušíme kožíšek fénem.=A teraz vysušíme kožúšok fénom.
Děkuju za koupel!=Ďakujem za kúpeľ!

Obrázky=Obrázky
Písmenka=Písmenká
Vyber si písmenko!=Vyber si písmenko!
Vyber si zvířátko!=Vyber si zvieratko!
Vyber si, co budeme kreslit!=Vyber si, čo budeme kresliť!
Dívej se, jak se píše!=Pozeraj sa, ako sa píše!
Dívej se!=Pozeraj sa!
Ještě jednu čáru.=Ešte jednu čiaru.
Další čára.=Ďalšia čiara.
Teď si to vybarvi!=Teraz si to vyfarbi!
Vyber barvu a ťukni do obrázku.=Vyber farbu a ťukni do obrázka.
Děkuju, jsem krásně barevný!=Ďakujem, som krásne farebný!
To je krásně vybarvené!=To je krásne vyfarbené!
Až budeš chtít, ťukni na Pokračovat.=Keď budeš chcieť, ťukni na Pokračovať.
Až budeš chtít kreslit, ťukni na Pokračovat.=Keď budeš chcieť kresliť, ťukni na Pokračovať.
Pokračovat ▶=Pokračovať ▶
Další ▶=Ďalej ▶
Kouzelná hůlka vrátí původní barvy.=Čarovná palička vráti pôvodné farby.
Teď ty!=Teraz ty!
Začni u zelené tečky a jeď podle šipky.=Začni pri zelenej bodke a choď podľa šípky.
Začni u zelené tečky.=Začni pri zelenej bodke.

sluníčko=slniečko
domeček=domček
hvězdičku=hviezdičku
strom=strom
autíčko=autíčko
balónek=balónik
sněhuláka=snehuliaka
raketu=raketu
hříbek=hríbik
motýlka=motýlika
pejska=psíka
kočičku=mačičku
zajíčka=zajačika
prasátko=prasiatko
medvídka=macka
ptáčka=vtáčika
želvu=korytnačku
žabku=žabku
myšku=myšku
kuřátko=kuriatko
slona=slona
lva=leva
žirafu=žirafu
kravičku=kravičku
berušku=lienku
sovu=sovu
koníka=koníka
opičku=opičku
tygra=tigra
pandu=pandu
lišku=líšku
ježka=ježka
dinosaura=dinosaura
Kytička=Kvietok

Teď paprsky.=Teraz lúče.
Nejdřív nakreslíme kolečko.=Najprv nakreslíme krúžok.
A úsměv!=A úsmev!
Nejdřív čtverec.=Najprv štvorec.
Pak střechu.=Potom strechu.
A dveře.=A dvere.
Nakreslíme kvítek.=Nakreslíme kvietok.
Prostředek.=Stred.
Stonek.=Stonka.
A lísteček.=A lístoček.
Nahoru, dolů, nahoru, dolů.=Hore, dole, hore, dole.
Korunu stromu.=Korunu stromu.
A kmen.=A kmeň.
Nejdřív auto.=Najprv auto.
Kolo.=Koleso.
A druhé kolo.=A druhé koleso.
Velký balónek.=Veľký balónik.
A provázek.=A šnúrka.
Velká koule.=Veľká guľa.
Malá koule.=Malá guľa.
Červený oblouk.=Červený oblúk.
Žlutý oblouk.=Žltý oblúk.
Modrý oblouk.=Modrý oblúk.
Nejdřív raketu.=Najprv raketu.
Křidélko.=Krídelko.
Druhé křidélko.=Druhé krídelko.
A oheň!=A oheň!
Klobouček.=Klobúčik.
Nožička.=Nožička.
Levé křídlo.=Ľavé krídlo.
Pravé křídlo.=Pravé krídlo.
Tělíčko.=Telíčko.
Tykadla.=Tykadlá.
Hlavička.=Hlavička.
Ouško.=Uško.
Druhé ouško.=Druhé uško.
Čumáček.=Ňufáčik.
Fousky.=Fúziky.
Dlouhé ouško.=Dlhé uško.
Rypáček.=Rypáčik.
Kulaté tělíčko.=Guľaté telíčko.
Zobáček.=Zobáčik.
Nožičky.=Nožičky.
Ocásek.=Chvostík.
Krunýř.=Pancier.
Široká hlava.=Široká hlava.
Očička.=Očká.
Kulaté ouško.=Guľaté uško.
Kulaté kuřátko.=Guľaté kuriatko.
Velké ucho.=Veľké ucho.
Druhé ucho.=Druhé ucho.
Dlouhý chobot.=Dlhý chobot.
Velká hříva.=Veľká hriva.
Ouška.=Ušká.
Dlouhý krk.=Dlhý krk.
Růžky.=Rožky.
Čumák.=Ňufák.
Kulatá beruška.=Guľatá lienka.
Čára uprostřed.=Čiara uprostred.
Velké oko.=Veľké oko.
Druhé oko.=Druhé oko.
Dlouhá hlavička.=Dlhá hlavička.
Hříva.=Hriva.
Obličej.=Tvár.
Černá ouška.=Čierne ušká.
Skvrnka kolem oka.=Škvrnka okolo oka.
Druhá skvrnka.=Druhá škvrnka.
Bodlinky.=Pichliače.
Velké tělíčko.=Veľké telíčko.
Dlouhý krk a hlava.=Dlhý krk a hlava.

citron=citrón
dort=darček
ementál=ementál
fotbal=futbal
hruška=hruška
ibišek=ibištek
kočka=koník

Óda na radost=Óda na radosť
♪ Óda na radost=♪ Óda na radosť
Rolničky=Rolničky
Stupnice=Stupnica
♪ Stupnice=♪ Stupnica
Xylofon=Xylofón
Klavír=Klavír
Zvonky=Zvončeky
Kytara=Gitara
Bubny=Bubny
Velký buben=Veľký bubon
Malý buben=Malý bubon
Činel=Činel
Tamburína=Tamburína
Ťukej na hvězdičku a zahraj písničku!=Ťukaj na hviezdičku a zahraj pesničku!
Ťukej na hvězdičku.=Ťukaj na hviezdičku.

Všechny dvojice jsou nalezené.=Všetky dvojice sú nájdené.
Co budeme počítat?=Čo budeme počítať?
Spočítej=Spočítaj
Nakrm=Nakŕm
Čísla=Čísla
Věž=Veža
Kolik jich je?=Koľko ich je?
jablíčko=jabĺčko
jablíčka=jabĺčka
jahodu=jahodu
jahody=jahody
mrkvičky=mrkvičky
mrkviček=mrkvičiek
banány=banány
sušenku=keksík
sušenky=keksíky
hrušku=hrušku
hrušky=hrušky
kuřátka=kuriatka
rybičky=rybičky
autíčka=autíčka
hvězdičky=hviezdičky
balónky=balóniky
tučňáky=tučniaky
kytičky=kvietky
želvičky=korytnačky
včelky=včielky
žabky=žabky
kostek=kociek
Čí je to stín?=Čí je to tieň?
Najdi stíny!=Nájdi tiene!
oblečení=oblečenie
moře=more
Tričko=Tričko
Čepice=Čiapka
Boty=Topánky
Šála=Šál
Kraťasy=Kraťasy
Mašle=Mašľa
Už to bude!=Už to bude!
jablíček=jabĺčok
hrušek=hrušiek
jahod=jahôd
banánů=banánov
kuřátek=kuriatok
rybiček=rybičiek
hvězdiček=hviezdičiek
balónků=balónikov
autíček=autíčok
berušek=lienok
kytiček=kvietkov
sušenek=keksíkov
Zkus je spočítat.=Skús ich spočítať.

Kde je můj stín?=Kde je môj tieň?
To není můj stín.=To nie je môj tieň.
Poskládej obrázek!=Poskladaj obrázok!
Teď to opláchneme sprchou.=Teraz to opláchneme sprchou.
A teď vyleštit!=A teraz vyleštiť!
Auto je čisté a blýská se!=Auto je čisté a leskne sa!
Auto je celé od bláta.=Auto je celé od blata.
Umyjeme ho houbičkou!=Umyjeme ho hubkou!

Postavíme sněhuláka!=Postavíme snehuliaka!
Ťukni a ulepíme kouli.=Ťukni a ulepíme guľu.
Já jsem sněhulák.=Ja som snehuliak.
Děkuju, že jsi mě postavil!=Ďakujem, že si ma postavil!
Sněhulák potřebuje nos, klobouk, šálu a koště.=Snehuliak potrebuje nos, klobúk, šál a metlu.
Jedna koule!=Jedna guľa!
Druhá koule!=Druhá guľa!
mrkev=mrkva
klobouk=klobúk
šála=šál
koště=metla
Venku prší!=Vonku prší!
Co si oblečeme?=Čo si oblečieme?
pláštěnka=pláštenka
bunda=bunda
čepice=čiapka
holínky=gumáky
Venku sněží a je zima, brrr!=Vonku sneží a je zima, brrr!
zimní boty=zimné topánky
Svítí sluníčko a je horko!=Svieti slniečko a je horúco!
Co si vezmeme?=Čo si vezmeme?
brýle=okuliare
kraťasy=kraťasy
Hurá, jdeme skákat do louží!=Hurá, ideme skákať do mlák!
Teď mi je teploučko.=Teraz mi je teplučko.
Jdeme bobovat!=Ideme bobovať!
Jupí, jdeme na sluníčko!=Jupí, ideme na slniečko!
To se teď nehodí.=To sa teraz nehodí.

teploměr=teplomer
lék=liek
náplast=náplasť
pusinka=pusinka
Poslechneme srdíčko!=Vypočujeme si srdiečko!
Teď změříme teplotu.=Teraz zmeriame teplotu.
Pomůže lék.=Pomôže liek.
Má horečku!=Má horúčku!
Mňam, sladký sirup.=Mňam, sladký sirup.
A teď náplast na bolavé koleno.=A teraz náplasť na boľavé koleno.
Ještě pusinku na zahojení!=Ešte pusinku na zahojenie!
Děkuju, už je mi dobře!=Ďakujem, už mi je dobre!
Sem to nepatří.=Sem to nepatrí.
Zkus to tam, kde to svítí.=Skús to tam, kde to svieti.

jídlo=jedlo
zvířátka=zvieratká
doprava=doprava
hračky=hračky
Chleba=Chlieb
Brokolice=Brokolica
Kolo=Bicykel
Míč=Lopta
Kostky=Kocky
Pyramida=Pyramída
Kyblík=Vedierko
Barvy=Farby
Ukliď hračky do krabic podle barvy.=Uprac hračky do krabíc podľa farby.
Roztřiď věci do správných krabic.=Roztrieď veci do správnych krabíc.
Všechno je uklizené.=Všetko je upratané.
Čokoládový=Čokoládová
Vanilkový=Vanilková
Jahodový=Jahodová
Upečeme dort!=Upečieme tortu!
Jaký bude?=Aká bude?
A jakou polevu?=A akú polevu?
Teď dort ozdobíme!=Teraz tortu ozdobíme!
Sfoukni svíčky!=Sfúkni sviečky!
Ťukni na plamínky.=Ťukni na plamienky.
Hodně štěstí!=Veľa šťastia!
Slunečnice=Slnečnica
Rajče=Paradajka
Kukuřice=Kukurica
Tulipán=Tulipán
Zasadíme semínka!=Zasadíme semienka!
Ťukni na každý dolík.=Ťukni na každú jamku.
Teď zalij!=Teraz polievaj!
Jezdi prstem nad záhonkem.=Jazdi prstom nad záhonom.
Sluníčko svítí a všechno roste!=Slniečko svieti a všetko rastie!
Teď sklidíme úrodu.=Teraz pozbierame úrodu.
Košík je plný.=Košík je plný.
Telefon=Telefón
Stavba=Stavba
Jeřáb=Žeriav
Bourání=Búranie
Kostky=Kocky
Raketa=Raketa
Obkresli=Obkresli
Dílna=Dielňa
Silnice=Cesta
Bagr=Bager
Co budeme stavět?=Čo budeme stavať?
Školní autobus=Školský autobus
Do školy=Do školy
Písnička=Pesnička
Autobusová dílna=Autobusová dielňa
Co podnikneme s autobusem?=Čo podnikneme s autobusom?
Podrž prst a jedeme!=Podrž prst a ideme!
Zastávka! Ťukni na dveře.=Zastávka! Ťukni na dvere.
Červená. Počkáme.=Červená. Počkáme.
Kačenky! Zatrub jim.=Kačičky! Zatrúb im.
Jsme ve škole! Ťukni na dveře.=Sme v škole! Ťukni na dvere.
Nastupujeme!=Nastupujeme!
Prší! Zapni stěrače.=Prší! Zapni stierače.
Už neprší. Podívej, duha!=Už neprší. Pozri, dúha!
Zelená! Jedeme.=Zelená! Ideme.
Děkujeme, kačenky!=Ďakujeme, kačičky!
Jedeme do školy! Podrž prst.=Ideme do školy! Podrž prst.
Jedeme do zoo! Podrž prst.=Ideme do zoo! Podrž prst.
Jedeme na hřiště! Podrž prst.=Ideme na ihrisko! Podrž prst.
Jedeme k moři! Podrž prst.=Ideme k moru! Podrž prst.
Jsme v zoo! Ťukni na dveře.=Sme v zoo! Ťukni na dvere.
Jsme na hřišti! Ťukni na dveře.=Sme na ihrisku! Ťukni na dvere.
Jsme u moře! Ťukni na dveře.=Sme pri mori! Ťukni na dvere.
Hurá za zvířátky!=Hurá za zvieratkami!
Hurá na hřiště!=Hurá na ihrisko!
Hurá do vody!=Hurá do vody!
Všichni jedou! Hurá!=Všetci sa vezú! Hurá!
Slepička s kuřátky! Zatrub jim.=Sliepočka s kuriatkami! Zatrúb im.
Ovečky! Zatrub jim.=Ovečky! Zatrúb im.
Ježečci! Zatrub jim.=Ježkovia! Zatrúb im.
Prasátka! Zatrub jim.=Prasiatka! Zatrúb im.
Děkujeme!=Ďakujeme!
Balónky! Praskni je.=Balóny! Praskni ich.
Paráda! Jedeme dál.=Paráda! Ideme ďalej.
Listí na cestě! Ťukej.=Lístie na ceste! Ťukaj.
Sníh na cestě! Ťukej.=Sneh na ceste! Ťukaj.
Krabice na cestě! Ťukej.=Škatule na ceste! Ťukaj.
Hotovo! Cesta je volná.=Hotovo! Cesta je voľná.
Sněží! Zapni stěrače.=Sneží! Zapni stierače.
Už nesněží. Jedeme dál!=Už nesneží. Ideme ďalej!
Tunel! Rozsviť světla.=Tunel! Rozsvieť svetlá.
Tunel! Jedeme skrz.=Tunel! Prejdeme cezeň.
Je večer. Rozsviť světla!=Je večer. Rozsvieť svetlá!
Šplouch!=Čľup!
Všichni jedou! Hurá do školy!=Všetci sa vezú! Hurá do školy!
Jedeme dál!=Ideme ďalej!
Jedna!=Jeden!
Dvě!=Dva!
Tři!=Tri!
Čtyři!=Štyri!
Pět!=Päť!
Zvoní! Hurá do školy!=Zvoní! Hurá do školy!
Kola se točí dokola!=Kolesá sa točia dokola!
Dveře: otevřít, zavřít!=Dvere: otvoriť, zatvoriť!
Stěrače: šup, šup, šup!=Stierače: šup, šup, šup!
Klakson dělá tú tú tú!=Klaksón robí tú tú tú!
Světla blikají: blik, blik!=Svetlá blikajú: blik, blik!
Zvířátka skáčou: hop, hop!=Zvieratká skáču: hop, hop!
Ťukej na autobus!=Ťukaj na autobus!
A teď celá písnička!=A teraz celá pesnička!
Co ještě umí autobus?=Čo ešte vie autobus?
Autobus je špinavý. Umyjeme ho!=Autobus je špinavý. Umyjeme ho!
Nafoukneme pneumatiky! Ťukej na pumpu.=Nafúkame pneumatiky! Ťukaj na pumpu.
Natankujeme! Dej hadici k nádrži.=Natankujeme! Daj hadicu k nádrži.
Jakou bude mít barvu?=Akú bude mať farbu?
Nalepíme samolepky!=Nalepíme nálepky!
Hotovo! Ťukni, ať vyjede.=Hotovo! Ťukni, nech vyrazí.
Krásně čistý!=Krásne čistý!
Šťastnou cestu!=Šťastnú cestu!
Dej okna na místo.=Daj okná na miesto.
Zbourej starý dům!=Zbúraj starý dom!
Postav nový!=Postav nový!
Slož stavbu z kostek.=Zlož stavbu z kociek.
Postav raketu!=Postav raketu!
Jeď prstem po čáře.=Choď prstom po čiare.
Řež pilkou!=Píl pílkou!
Zatluč hřebíky!=Zatlč klince!
Natři boudu!=Natri búdu!
Oprav cestu!=Oprav cestu!
Naber písek!=Naber piesok!
Hruška=Hruška
koruna=koruna
Nálepky=Nálepky
Hrát si s nálepkami=Hrať sa s nálepkami
Napiš=Napíš
Najdi=Nájdi
Čím začíná?=Čím sa začína?
Moje jméno=Moje meno
Co uděláme s písmenky?=Čo urobíme s písmenkami?
Nalep nálepky do obrázku!=Nalep nálepky do obrázka!
Teď na ni ťukni a ožije!=Teraz na ňu ťukni a ožije!
Houbička=Hríbik
Borůvka=Čučoriedka
Třešničky=Čerešničky
Palma=Palma
Kaktus=Kaktus
Bambus=Bambus
Lízátko=Lízanka
lízátko=lízanka
Bonbón=Cukrík
bonbón=cukrík
Cukrová hůl=Cukrová palička
cukrová hůl=cukrová palička
Sladká zahrádka!=Sladká záhradka!
To je obr!=To je obor!
Táhni!=Ťahaj!
Ještě!=Ešte!
Kdo se tu schoval?=Kto sa tu schoval?
Postavíme písečného panáka!=Postavíme panáka z piesku!
Ťukni a uděláme kouli.=Ťukni a urobíme guľu.
Já jsem písečný panák!=Ja som panák z piesku!
Kdo mi sedí pod kloboukem?=Kto mi sedí pod klobúkom?
Teď ho vystrojíme!=Teraz ho vystrojíme!
Co mu dáme?=Čo mu dáme?
jahoda=jahoda
přilba=prilba
kuchařská čepice=kuchárska čiapka
mašle=mašľa
mušle=mušľa
zmrzlina=zmrzlina
vesta=vesta
drak=šarkan
Jdeme na stavbu!=Ideme na stavbu!
Máme oslavu!=Máme oslavu!
Venku fouká vítr!=Vonku fúka vietor!
Hurá, jdeme stavět!=Hurá, ideme stavať!
Hurá, jdeme slavit!=Hurá, ideme oslavovať!
Hurá, pouštíme draka!=Hurá, púšťame šarkana!
Buch, buch!=Buch, buch!
Přiložíme led!=Priložíme ľad!
Umyjeme ho!=Umyjeme ho!
Poslechneme ho!=Vypočujeme si ho!
Uf, to chladí!=Uf, to chladí!
Teď náplast.=Teraz náplasť.
Teď lízátko.=Teraz lízanka.
Krásně čisté!=Krásne čisté!
Kručí tam!=Škvŕka tam!
Změříme teplotu.=Zmeriame teplotu.
Nemá horečku.=Nemá horúčku.
Bříško už nebolí!=Bruško už nebolí!
Koala=Koala
Obchod=Obchod
Co dnes koupíme?=Čo dnes kúpime?
Ovoce=Ovocie
Potraviny=Potraviny
Hračky=Hračky
Oblečení=Oblečenie
Dobrý den!=Dobrý deň!
Prosím jablko!=Prosím si jablko!
Prosím banán!=Prosím si banán!
Prosím hrušku!=Prosím si hrušku!
Prosím jahodu!=Prosím si jahodu!
Prosím třešničky!=Prosím si čerešničky!
Prosím rajčátko!=Prosím si paradajku!
Prosím mrkev!=Prosím si mrkvu!
Prosím brokolici!=Prosím si brokolicu!
Prosím kukuřici!=Prosím si kukuricu!
Prosím chleba!=Prosím si chlieb!
Prosím mléko!=Prosím si mlieko!
Prosím sýr!=Prosím si syr!
Prosím med!=Prosím si med!
Prosím sušenku!=Prosím si keksík!
Prosím bonbón!=Prosím si cukrík!
Prosím lízátko!=Prosím si lízanku!
Prosím mýdlo!=Prosím si mydlo!
Prosím míč!=Prosím si loptu!
Prosím balónek!=Prosím si balónik!
Prosím draka!=Prosím si šarkana!
Prosím raketu!=Prosím si raketu!
Prosím traktor!=Prosím si traktor!
Prosím letadlo!=Prosím si lietadlo!
Prosím kostky!=Prosím si kocky!
Prosím kolo!=Prosím si bicykel!
Prosím čepici!=Prosím si čiapku!
Prosím šálu!=Prosím si šál!
Prosím brýle!=Prosím si okuliare!
Prosím klobouk!=Prosím si klobúk!
Prosím deštník!=Prosím si dáždnik!
Prosím tričko!=Prosím si tričko!
Prosím boty!=Prosím si topánky!
Prosím holínky!=Prosím si gumáky!
Zkus něco jiného.=Skús niečo iné.
Košík je plný!=Košík je plný!
Teď to pípni!=Teraz to pípni!
Teď zaplatíme.=Teraz zaplatíme.
Ťukni na minci!=Ťukni na mincu!
Děkuju za nákup!=Ďakujem za nákup!
Na shledanou!=Dovidenia!
Záchranáři=Záchranári
Komu pomůžeme?=Komu pomôžeme?
Hoří! Rychle, hasiči!=Horí! Rýchlo, hasiči!
Hoří!=Horí!
Rychle, hasiči!=Rýchlo, hasiči!
Hoří další domeček!=Horí ďalší domček!
Podrž prst a stříkej!=Podrž prst a striekaj!
Oheň zhasl!=Oheň zhasol!
Děkujeme, hasiči!=Ďakujeme, hasiči!
Kočička neumí slézt ze stromu!=Mačička nevie zliezť zo stromu!
Veverka neumí slézt ze stromu!=Veverička nevie zliezť zo stromu!
Kuřátko neumí slézt ze stromu!=Kuriatko nevie zliezť zo stromu!
Koala neumí slézt ze stromu!=Koala nevie zliezť zo stromu!
Dovez auto ke stromu!=Dovez auto k stromu!
Vytáhni žebřík nahoru!=Vytiahni rebrík hore!
Je dole, hurá!=Je dole, hurá!
Zvířátka chtějí přejít přes cestu.=Zvieratká chcú prejsť cez cestu.
Ťukni na policistu a zastav auta!=Ťukni na policajta a zastav autá!
Auta stojí.=Autá stoja.
Přecházejí.=Prechádzajú.
Cesta je volná, auta můžou jet!=Cesta je voľná, autá môžu ísť!
Děkujeme, policisto!=Ďakujeme, pán policajt!
Nalož pacienta do sanitky!=Nalož pacienta do sanitky!
Jeď prstem po cestě!=Choď prstom po ceste!
Jsme v nemocnici!=Sme v nemocnici!
Nalep náplast.=Nalep náplasť.
Už nic nebolí!=Už nič nebolí!
Zachránili jsme všechny!=Zachránili sme všetkých!
";
    }
}
