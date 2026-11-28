# PHASE 05 – Setup és Workflow alapcsomag

**Állapot:** folyamatban (2026-11-28) · **Előző:** P03 (a P04 kimarad, `D-046`) · **Következő:** P06 · **Repó:** `monolithdragon/nexyl-unity`, `main`

> A fejezeteket a P05-T10 (zárás) tölti ki. A T06 fejezete már most érvényes.

## T06 – Fájdalomnapló és Workflow-sorrend (U-01)

### Mi a fájdalomnapló, és miért kell
A fájdalomnapló a saját játék fejlesztése közben vezetett, rövid lista azokról a pillanatokról, amikor az editor időt vett el. A Nexyl dogfooding-szabálya (`D-004`) szerint egy funkció akkor épül meg, ha a saját munkában legalább háromszor hiányzott. A napló ezt teszi mérhetővé, és ebből dől el a Workflow-funkciók sorrendje. A P05 végén a S1 sikerkritériumot (`PROJECT_STATE.md` 2.) is ezzel mérjük.

### Átmeneti rangsor (`D-053` 2.)
A tulajdonos a fázis elején nem adott top 3 listát, és napló sem volt. Ezért a ROADMAP sorrendje érvényes:

| Hely | Funkció | Miért ide került |
|---|---|---|
| 1 | FR-WF-01 típusbiztos konstansok (tag, layer, sorting layer, jelenet) | Elírt string-azonosítók: futásidejű hiba fordítási hiba helyett |
| 2 | FR-WF-02 indítás a bootstrap jelenetből | Minden Play előtt jelenetváltás kézzel |
| 3 | FR-WF-03 jelenetváltó | Jelenetek keresése a Project ablakban |

A rangsort a két hét napló után újra kell számolni (P05-T09). Ha a napló más sorrendet ad, vagy egy opcionális funkciót (FR-WF-04…06) a top 3-ba emel, új döntés kell.

### Naplósablon
Másold a saját játék repójába (például `docs/pain-log.md`), és minden alkalommal írj egy sort. Elég 10 másodperc bejegyzésenként.

```markdown
| Dátum | Mit csináltam | Mi vett el időt | Becsült idő (perc) | Gyakoriság (naponta) | Nexyl-funkció, ha van |
|---|---|---|---|---|---|
| 2026-12-02 | Új ellenséget kötöttem be | Layer-nevet elírtam, csak futáskor derült ki | 10 | 1 | FR-WF-01 |
```

**Kiértékelés (két hét után):** a tételeket csoportosítsd funkció szerint, és add össze a perc × gyakoriság értéket. A legnagyobb három a top 3. Az S1 akkor teljesül, ha legalább 3 időrabló megszűnik vagy legalább a felére csökken.
