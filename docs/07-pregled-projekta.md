# Pregled projekta StudentHub

StudentHub je spletna aplikacija za študente in moderatorje. Frontend uporablja React, TypeScript in Vite, zaledje pa ASP.NET Core Minimal API. Podatki so v PostgreSQL, PDF datoteke v Supabase Storage, sprotno posodabljanje Q&A pa uporablja SignalR. Pri lokalnem zagonu smo uporabili Docker Compose za PostgreSQL. Vseh deset migracij baze se je uspešno izvedlo. Projektna datoteka zaledja cilja na .NET 10, čeprav README navaja .NET 9.

## Implementirane funkcionalnosti MVP

- Registracija, prijava, študentski profil in izbor aktivnih predmetov.
- Katalog fakultet, smeri in predmetov z brskanjem po letniku in semestru ter iskanjem po imenu predmeta.
- Nalaganje in prenos PDF gradiv, moderacijski pregled ter ocenjevanje z zvezdicami.
- Predmetna vprašanja in odgovori s sprotnim posodabljanjem prek SignalR.
- Predmetni in zbirni rokovnik za kolokvije, izpite in oddaje.
- Osebni tedenski urnik, uvoz terminov predmetov in primerjava skupnega prostega časa.

## Pregled petih uporabniških zgodb

Merila so povzeta iz [uporabniških zgodb](05-uporabniske-zgodbe.md).

| Zgodba | Ocena | Ugotovitve |
| --- | --- | --- |
| US-02 – Drevesna navigacija | Zadošča| Katalog omogoča brskanje po fakulteti, smeri, letniku in semestru. Iskanje se sproži po treh znakih. Pri lokalnem preizkusu je vnos `pro` vrnil predmet Osnove programiranja. |
| US-03 – Nalaganje študijskih gradiv | Zadošča | Po nastavitvi Supabase Storage je nalaganje PDF-ja z naslovom in opisom uspelo. Gradivo se je takoj prikazalo s statusom »Čakanje na pregled«, avtor pa ga je lahko izbrisal. |
| US-08 – Predmetni Q&A forum | Zadošča | Lokalno sta delovala Q&A in vnos komentarjev. Koda podpira neobvezno povezavo vprašanja z gradivom in sprotno pošiljanje novih odgovorov prek SignalR. |
| US-10 – Tedenski urnik | Zadošča | Lokalno smo dodali termin, ga videli v tedenskem pogledu in ga izbrisali. Obrazec je zavrnil termin od 10.00 do 8.00 s sporočilom »Ura do mora biti večja od ure od.« API podpira dodajanje in brisanje lastnih terminov, urejanje obstoječega termina pa manjka. |
| US-12 – Ocenjevanje in filtriranje gradiv | Zadošča | Po nastavitvi Supabase Storage smo naložili PDF, ga ocenili s štirimi zvezdicami in izbrisali. Vmesnik je prikazal povprečje 4,0 pri eni oceni. |